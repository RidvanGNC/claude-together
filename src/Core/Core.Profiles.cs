// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace ClaudeTogether
{
    static partial class Core
    {
        /// <summary>Folders and files that every account shares through links into the shared store.</summary>
        static readonly string[] SharedDirs = { "projects", "commands", "agents", "skills", "plugins", "hooks", "output-styles", "todos", "plans", "session-env", "file-history" };
        static readonly string[] SharedFiles = { "settings.json", "CLAUDE.md", "keybindings.json" };

        /// <summary>Per-machine items that are not copied into new profiles.</summary>
        static readonly string[] SkipCopy = { "ide", "debug", "shell-snapshots", "statsig", "telemetry", "sessions" };

        /// <summary>Disposable Chromium folders skipped when copying Claude Desktop data.</summary>
        static readonly string[] DesktopSkip = { "Cache", "Code Cache", "GPUCache", "DawnGraphiteCache", "DawnWebGPUCache", "vm_bundles", "Crashpad", "logs" };

        static readonly string[] SessionDirs = { "claude-code-sessions", "local-agent-mode-sessions" };

        static void RemoveOAuth(string jsonPath, Action<string> log)
        {
            if (!File.Exists(jsonPath)) return;
            try
            {
                var json = Json();
                Dictionary<string, object> root = json.DeserializeObject(File.ReadAllText(jsonPath)) as Dictionary<string, object>;
                if (root != null && root.ContainsKey("oauthAccount"))
                {
                    root.Remove("oauthAccount");
                    File.WriteAllText(jsonPath, json.Serialize(root), new UTF8Encoding(false));
                }
            }
            catch (Exception ex) { Log("Could not edit " + jsonPath + ": " + ex.Message); }
        }

        static void MakeJunction(string link, string dest, string item)
        {
            string output;
            if (!Run("cmd.exe", "/c mklink /J \"" + link + "\" \"" + dest + "\"", 20000, out output))
                throw new InvalidOperationException(Loc.T("Could not create link for {0}: {1}", item, output.Trim()));
        }

        /// <summary>Replaces an item in a profile with a link to the shared store. Existing content is merged first and kept aside.</summary>
        static void LinkShared(string profile, string item, bool isDir, string stamp, Action<string> log)
        {
            LinkShared(profile, Paths.Store, item, isDir, stamp, log);
        }

        static void LinkShared(string profile, string store, string item, bool isDir, string stamp, Action<string> log)
        {
            string link = Path.Combine(profile, item);
            string dest = Path.Combine(store, item);
            if (isDir ? !Directory.Exists(dest) : !File.Exists(dest)) return;

            bool exists = isDir ? Directory.Exists(link) : File.Exists(link);
            if (exists)
            {
                if (IsLink(link)) return;
                if (!isDir && SameFile(link, dest)) File.Delete(link);
                else
                {
                    if (isDir) CopyTree(link, dest, null, log);
                    else if (File.GetLastWriteTimeUtc(link) > File.GetLastWriteTimeUtc(dest)) File.Copy(link, dest, true);
                    string aside = link + ".pre-share-" + stamp;
                    if (isDir) Directory.Move(link, aside); else File.Move(link, aside);
                    log(Loc.T("  {0}: previous copy set aside as {1}", item, Path.GetFileName(aside)));
                }
            }

            if (isDir)
            {
                MakeJunction(link, dest, item);
                log(Loc.T("  {0} (folder link)", item));
                return;
            }

            string method = "symlink";
            bool ok = false;
            try { ok = Win.CreateSymbolicLink(link, dest, 2); } catch (Exception) { }
            if (!ok)
            {
                method = "hardlink";
                try { ok = Win.CreateHardLink(link, dest, IntPtr.Zero); } catch (Exception) { }
            }
            if (!ok)
            {
                File.Copy(dest, link, true);
                log(Loc.T("  {0} could not be shared and was copied instead (enable Windows Developer Mode and run Distribute again).", item));
            }
            else log("  " + item + " (" + method + ")");
        }

        /// <summary>Creates a profile folder (optionally seeded from ~/.claude) and links the shared items into it.</summary>
        static void InitProfile(string name, string target, bool fromSource, bool keepCreds, Action<string> log)
        {
            string stamp = Stamp();
            string targetJson = Path.Combine(target, ".claude.json");

            if (!Directory.Exists(target))
            {
                log(Loc.T("Creating profile: {0}", name));
                Directory.CreateDirectory(target);
                if (fromSource)
                {
                    if (Directory.Exists(Paths.SrcDir))
                    {
                        foreach (string p in Directory.GetFileSystemEntries(Paths.SrcDir))
                        {
                            string c = Path.GetFileName(p);
                            if (SharedDirs.Contains(c) || SharedFiles.Contains(c) || SkipCopy.Contains(c)) continue;
                            if (c == ".credentials.json" && !keepCreds) continue;
                            string dst = Path.Combine(target, c);
                            if (Directory.Exists(p)) CopyTree(p, dst, null, log); else File.Copy(p, dst, true);
                        }
                    }
                    if (File.Exists(Paths.SrcJson)) File.Copy(Paths.SrcJson, targetJson, true);
                    if (!keepCreds) RemoveOAuth(targetJson, log);
                }
            }
            else log(Loc.T("Profile exists: {0} (checking shared links)", name));

            foreach (string d in SharedDirs) LinkShared(target, d, true, stamp, log);
            foreach (string f in SharedFiles) LinkShared(target, f, false, stamp, log);
        }

        static string UniqueAside(string path, string stamp)
        {
            string name = path + ".pre-share-" + stamp;
            for (int n = 2; Directory.Exists(name) || File.Exists(name); n++) name = path + ".pre-share-" + stamp + "-" + n;
            return name;
        }

        /// <summary>
        /// Makes the default Claude Code folder (~/.claude) use the shared store too. A Claude that is started
        /// outside My Little Agent Universe has no CLAUDE_CONFIG_DIR and writes its chats there; without this link the
        /// accounts could not find them ("not found on disk"). Each folder is merged first with only the files the
        /// store lacks (nothing is overwritten) and the old folder is kept aside, never deleted.
        /// Does nothing before the first setup, for folders that are already links, and while Claude Desktop runs
        /// (its files may be in use). A folder that cannot be moved is left alone and retried next time.
        /// Returns the number of folders linked now.
        /// </summary>
        public static int EnsureDefaultShared(Action<string> log)
        {
            if (PendingDefault().Count == 0 || DesktopProcs().Count > 0) return 0;
            return LinkDefaultFolders(log);
        }

        /// <summary>Shared folders that exist in the store but are not yet linked from ~/.claude.</summary>
        static List<string> PendingDefault()
        {
            return SharedDirs.Where(d => Directory.Exists(Path.Combine(Paths.Store, d)) && !IsLink(Path.Combine(Paths.SrcDir, d))).ToList();
        }

        /// <summary>The work of <see cref="EnsureDefaultShared"/>, without the check for a running Claude Desktop.</summary>
        public static int LinkDefaultFolders(Action<string> log)
        {
            List<string> pending = PendingDefault();
            if (pending.Count == 0) return 0;

            log(Loc.T("The default Claude Code folder (.claude) now uses the shared folder too:"));
            string stamp = Stamp();
            int done = 0;
            foreach (string item in pending)
            {
                string link = Path.Combine(Paths.SrcDir, item);
                string dest = Path.Combine(Paths.Store, item);
                try
                {
                    if (Directory.Exists(link))
                    {
                        if (CopyMissing(link, dest, log) > 0)
                            throw new IOException(Loc.T("Some files could not be copied; {0} was left as it is.", item));
                        string aside = UniqueAside(link, stamp);
                        Directory.Move(link, aside);
                        try { MakeJunction(link, dest, item); }
                        catch (Exception) { Directory.Move(aside, link); throw; }
                        log(Loc.T("  {0}: previous copy set aside as {1}", item, Path.GetFileName(aside)));
                    }
                    else
                    {
                        Directory.CreateDirectory(Paths.SrcDir);
                        MakeJunction(link, dest, item);
                    }
                    log(Loc.T("  {0} (folder link)", item));
                    done++;
                }
                catch (Exception ex) { Log("Default folder not linked (" + item + "): " + ex.Message); }
            }
            return done;
        }

        /// <summary>Copies the current Claude data to backup folders. Nothing is moved or deleted.</summary>
        public static string Backup(Action<string> log)
        {
            string stamp = Stamp();
            string root = Path.Combine(Paths.Home, "claude-backup-" + stamp);
            Directory.CreateDirectory(root);
            bool any = false;

            if (Directory.Exists(Paths.SrcDir))
            {
                log(Loc.T("Copying Claude Code data (.claude)..."));
                CopyTree(Paths.SrcDir, Path.Combine(root, ".claude"), null, log);
                any = true;
            }
            if (File.Exists(Paths.SrcJson))
            {
                File.Copy(Paths.SrcJson, Path.Combine(root, ".claude.json"), true);
                any = true;
            }
            if (Directory.Exists(Paths.DefaultData))
            {
                string dst = Paths.DefaultData + ".backup-" + stamp;
                log(Loc.T("Copying Claude Desktop data (caches excluded)..."));
                CopyTree(Paths.DefaultData, dst, DesktopSkip, log);
                log("  " + dst);
                any = true;
            }
            if (!any) log(Loc.T("No existing data found to back up; you can continue."));
            log(Loc.T("Backup folder: {0}", root));
            return root;
        }

        /// <summary>Builds the shared store and one linked profile per account. Safe to run repeatedly.</summary>
        public static void Distribute(Config cfg, Action<string> log)
        {
            log(Loc.T("Preparing shared folder: {0}", Paths.Store));
            Directory.CreateDirectory(Paths.Store);
            foreach (string d in SharedDirs)
            {
                string s = Path.Combine(Paths.SrcDir, d);
                string t = Path.Combine(Paths.Store, d);
                if (Directory.Exists(s) && !IsLink(s)) CopyTree(s, t, null, log); else Directory.CreateDirectory(t);
            }
            foreach (string f in SharedFiles)
            {
                string s = Path.Combine(Paths.SrcDir, f);
                string t = Path.Combine(Paths.Store, f);
                if (File.Exists(s) && !File.Exists(t)) File.Copy(s, t);
            }
            int n = 0;
            foreach (Account a in cfg.Accounts)
            {
                if (a.IsClaude) InitProfile(a.Name, HomeDir(a), n++ < 2, a.Primary, log);
                else InitAgentHome(a, log);
            }
            EnsureDefaultShared(log);
            log(Loc.T("Distribution complete."));
        }

        public static void AddAccount(Config cfg, string name, Action<string> log)
        {
            AddAccount(cfg, name, Providers.Claude, log);
        }

        /// <summary>
        /// Adds an account of an agent. Its home folder is made in AGENT_BASE (CLAUDE_BASE or CHATGPT_BASE) with the shared items linked
        /// in. The name must be free for every agent, because the office knows its workers by name.
        /// </summary>
        public static void AddAccount(Config cfg, string name, string provider, Action<string> log)
        {
            string err = ValidateName(name);
            if (err != null) throw new InvalidOperationException(err);
            name = name.Trim();
            if (Find(cfg, name) != null) throw new InvalidOperationException(Loc.T("This name is already in use."));
            if (!Providers.Known(provider)) throw new InvalidOperationException(Loc.T("Unknown agent: {0}", provider));

            Account a = new Account { Name = name, Provider = provider, Dir = Providers.NewHome(provider, name) };
            if (a.IsClaude)
            {
                a.Desktop = Account.SecondaryMode;
                Directory.CreateDirectory(Paths.Store);
                foreach (string d in SharedDirs) Directory.CreateDirectory(Path.Combine(Paths.Store, d));
                InitProfile(name, a.Dir, false, false, log);
            }
            else
            {
                a.Desktop = Account.NoDesktop;
                InitAgentHome(a, log);
            }
            cfg.Accounts.Add(a);
            Save(cfg);
        }

        /// <summary>Removes an account from the list only. Its folders and sign-in data stay on disk.</summary>
        public static void RemoveAccount(Config cfg, string name)
        {
            cfg.Accounts.RemoveAll(a => a.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            Save(cfg);
        }
    }
}
