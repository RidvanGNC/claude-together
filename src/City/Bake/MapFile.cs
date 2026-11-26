// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace ClaudeTogether
{
    /// <summary>
    /// The binary file of a map: a header (magic, format version, the version of the rules that made it, the seed), then the ground (run-length coded), the lots with their buildings,
    /// trees and props, the junctions with their poles, the land outside with its tunnels, and a checksum of everything. Reading never throws: a damaged, truncated or foreign file
    /// gives null with the reason.
    /// </summary>
    static class MapFile
    {
        const uint Magic = 0x5550414D;                 // "MAPU"
        public const int FormatVersion = 1;

        // ---------- writing ----------

        public static byte[] Write(MapModel m, IList<CityLot> lots)
        {
            using (MemoryStream ms = new MemoryStream())
            using (BinaryWriter w = new BinaryWriter(ms, Encoding.UTF8))
            {
                w.Write(Magic); w.Write(FormatVersion); w.Write(MapGenerator.RulesVersion); w.Write(m.Seed);
                w.Write(m.I0); w.Write(m.I1); w.Write(m.J0); w.Write(m.J1);
                // the ground: runs of the same value
                int n = m.Cells.Length, k = 0;
                List<int> runs = new List<int>();
                while (k < n) { int e = k; while (e < n && m.Cells[e] == m.Cells[k] && e - k < 60000) e++; runs.Add((int)m.Cells[k]); runs.Add(e - k); k = e; }
                w.Write(runs.Count / 2);
                for (int r = 0; r < runs.Count; r += 2) { w.Write((byte)runs[r]); w.Write((ushort)runs[r + 1]); }
                // the lots
                w.Write(lots.Count);
                foreach (CityLot l in lots)
                {
                    w.Write(l.Bi); w.Write(l.Bj); w.Write((byte)l.Kind); w.Write(l.A); w.Write(l.B);
                    for (int x = 0; x < 5; x++) for (int y = 0; y < 5; y++) w.Write((byte)l.Tiles[x, y]);
                    w.Write(l.Buildings.Count);
                    foreach (CityBuilding b in l.Buildings)
                    {
                        w.Write(b.I0); w.Write(b.J0); w.Write(b.W); w.Write(b.D); w.Write(b.Floors); w.Write(b.FloorH); w.Write(b.Kind); w.Write(b.Z0);
                        w.Write(b.Wall); w.Write(b.Roof); w.Write(b.Trim); w.Write(b.RidgeAlongI); w.Write(b.Seed); w.Write(b.Name ?? ""); w.Write(b.DoorI);
                    }
                    w.Write(l.Trees.Count);
                    foreach (CityTree t in l.Trees) { w.Write(t.I); w.Write(t.J); w.Write(t.Kind); w.Write(t.Seed); }
                    w.Write(l.Props.Count);
                    foreach (CityProp p in l.Props) { w.Write(p.I); w.Write(p.J); w.Write(p.Kind); w.Write(p.Seed); }
                }
                // the junctions
                w.Write(m.Junctions.Count);
                foreach (MapJunction j in m.Junctions)
                {
                    w.Write(j.M); w.Write(j.K); w.Write(j.I0); w.Write(j.I1); w.Write(j.J0); w.Write(j.J1); w.Write(j.CarAlongI); w.Write(j.CarAlongJ);
                    w.Write(j.Poles.Count);
                    foreach (MapPole p in j.Poles) { w.Write(p.I); w.Write(p.J); w.Write(p.Corner); }
                }
                // the land outside
                TerrainModel t0 = m.Terrain;
                w.Write(t0.Seed); w.Write(t0.I0); w.Write(t0.J0); w.Write(t0.Wide); w.Write(t0.High);
                byte[] data = new byte[t0.Data.Length * 2];
                Buffer.BlockCopy(t0.Data, 0, data, 0, data.Length);
                w.Write(data.Length); w.Write(data);
                w.Write(t0.Mouths.Count);
                foreach (TunnelMouth o in t0.Mouths) { w.Write(o.Edge); w.Write(o.A0); w.Write(o.A1); w.Write(o.Kind); }
                w.Flush();
                byte[] body = ms.ToArray();
                byte[] all = new byte[body.Length + 4];
                Buffer.BlockCopy(body, 0, all, 0, body.Length);
                uint crc = Crc(body);
                all[body.Length] = (byte)crc; all[body.Length + 1] = (byte)(crc >> 8); all[body.Length + 2] = (byte)(crc >> 16); all[body.Length + 3] = (byte)(crc >> 24);
                return all;
            }
        }

        // ---------- reading ----------

        /// <summary>Reads a map. Null (with the reason) when the file is not a map of this format and these rules, or is damaged.</summary>
        public static MapModel Read(byte[] bytes, int seed, out List<CityLot> lots, out string why)
        {
            lots = null; why = "";
            try
            {
                if (bytes == null || bytes.Length < 40) { why = "too short"; return null; }
                uint want = (uint)(bytes[bytes.Length - 4] | (bytes[bytes.Length - 3] << 8) | (bytes[bytes.Length - 2] << 16) | (bytes[bytes.Length - 1] << 24));
                byte[] body = new byte[bytes.Length - 4];
                Buffer.BlockCopy(bytes, 0, body, 0, body.Length);
                if (Crc(body) != want) { why = "checksum"; return null; }
                using (MemoryStream ms = new MemoryStream(body))
                using (BinaryReader r = new BinaryReader(ms, Encoding.UTF8))
                {
                    if (r.ReadUInt32() != Magic) { why = "not a map file"; return null; }
                    int format = r.ReadInt32(), rules = r.ReadInt32(), fileSeed = r.ReadInt32();
                    if (format != FormatVersion) { why = "format " + format; return null; }
                    if (rules != MapGenerator.RulesVersion) { why = "rules " + rules; return null; }
                    if (fileSeed != seed) { why = "seed"; return null; }
                    MapModel m = new MapModel();
                    m.Seed = seed; m.Stamp = CityMap.Stamp;
                    m.I0 = r.ReadInt32(); m.I1 = r.ReadInt32(); m.J0 = r.ReadInt32(); m.J1 = r.ReadInt32();
                    long cells = (long)(m.I1 - m.I0) * (m.J1 - m.J0);
                    if (cells <= 0 || cells > 4000000) { why = "size"; return null; }
                    m.Cells = new Ground[cells];
                    int runs = r.ReadInt32(), at = 0;
                    for (int k = 0; k < runs; k++) { Ground g = (Ground)r.ReadByte(); int len = r.ReadUInt16(); if (at + len > cells) { why = "ground"; return null; } for (int q = 0; q < len; q++) m.Cells[at++] = g; }
                    if (at != cells) { why = "ground"; return null; }
                    int lotCount = r.ReadInt32();
                    if (lotCount < 0 || lotCount > 100000) { why = "lots"; return null; }
                    lots = new List<CityLot>();
                    for (int k = 0; k < lotCount; k++)
                    {
                        CityLot l = new CityLot();
                        l.Bi = r.ReadInt32(); l.Bj = r.ReadInt32(); l.Kind = (LotKind)r.ReadByte(); l.A = r.ReadInt32(); l.B = r.ReadInt32();
                        for (int x = 0; x < 5; x++) for (int y = 0; y < 5; y++) l.Tiles[x, y] = (Ground)r.ReadByte();
                        int nb = r.ReadInt32();
                        for (int q = 0; q < nb; q++)
                        {
                            CityBuilding b = new CityBuilding();
                            b.I0 = r.ReadDouble(); b.J0 = r.ReadDouble(); b.W = r.ReadDouble(); b.D = r.ReadDouble(); b.Floors = r.ReadInt32(); b.FloorH = r.ReadDouble(); b.Kind = r.ReadInt32(); b.Z0 = r.ReadDouble();
                            b.Wall = r.ReadInt32(); b.Roof = r.ReadInt32(); b.Trim = r.ReadInt32(); b.RidgeAlongI = r.ReadBoolean(); b.Seed = r.ReadInt32(); string name = r.ReadString(); b.Name = name.Length == 0 ? null : name; b.DoorI = r.ReadDouble();
                            l.Buildings.Add(b);
                        }
                        int nt = r.ReadInt32();
                        for (int q = 0; q < nt; q++) { CityTree t = new CityTree(); t.I = r.ReadDouble(); t.J = r.ReadDouble(); t.Kind = r.ReadInt32(); t.Seed = r.ReadInt32(); l.Trees.Add(t); }
                        int np = r.ReadInt32();
                        for (int q = 0; q < np; q++) { CityProp p = new CityProp(); p.I = r.ReadDouble(); p.J = r.ReadDouble(); p.Kind = r.ReadInt32(); p.Seed = r.ReadInt32(); l.Props.Add(p); }
                        lots.Add(l);
                    }
                    int jc = r.ReadInt32();
                    for (int k = 0; k < jc; k++)
                    {
                        MapJunction j = new MapJunction();
                        j.M = r.ReadInt32(); j.K = r.ReadInt32(); j.I0 = r.ReadDouble(); j.I1 = r.ReadDouble(); j.J0 = r.ReadDouble(); j.J1 = r.ReadDouble(); j.CarAlongI = r.ReadBoolean(); j.CarAlongJ = r.ReadBoolean();
                        int pc = r.ReadInt32();
                        for (int q = 0; q < pc; q++) { MapPole p = new MapPole(); p.I = r.ReadDouble(); p.J = r.ReadDouble(); p.Corner = r.ReadInt32(); j.Poles.Add(p); }
                        m.Junctions.Add(j);
                    }
                    TerrainModel t0 = new TerrainModel();
                    t0.Seed = r.ReadInt32(); t0.I0 = r.ReadInt32(); t0.J0 = r.ReadInt32(); t0.Wide = r.ReadInt32(); t0.High = r.ReadInt32();
                    int dl = r.ReadInt32();
                    if (dl != (long)t0.Wide * t0.High * 2 || dl < 0 || dl > 40000000) { why = "land"; return null; }
                    byte[] data = r.ReadBytes(dl);
                    if (data.Length != dl) { why = "land"; return null; }
                    t0.Data = new short[t0.Wide * t0.High];
                    Buffer.BlockCopy(data, 0, t0.Data, 0, dl);
                    int mc = r.ReadInt32();
                    for (int k = 0; k < mc; k++) { TunnelMouth o = new TunnelMouth(); o.Edge = r.ReadInt32(); o.A0 = r.ReadDouble(); o.A1 = r.ReadDouble(); o.Kind = r.ReadInt32(); t0.Mouths.Add(o); }
                    m.Terrain = t0;
                    if (ms.Position != ms.Length) { why = "extra bytes"; return null; }
                    return m;
                }
            }
            catch (Exception e) { why = e.GetType().Name; lots = null; return null; }
        }

        static uint[] table;

        public static uint Crc(byte[] data)
        {
            if (table == null)
            {
                uint[] t = new uint[256];
                for (uint i = 0; i < 256; i++) { uint c = i; for (int k = 0; k < 8; k++) c = (c & 1) != 0 ? 0xEDB88320u ^ (c >> 1) : c >> 1; t[i] = c; }
                table = t;
            }
            uint crc = 0xFFFFFFFFu;
            foreach (byte b in data) crc = table[(crc ^ b) & 0xFF] ^ (crc >> 8);
            return ~crc;
        }
    }

    /// <summary>One map file per seed in the maps folder; makes the map (and the file) when there is none, or when it is damaged or from other rules.</summary>
    static class MapStore
    {
        public static string Folder { get { return Paths.MapsDir; } }
        public static string FileOf(int seed) { return Path.Combine(Folder, seed + ".map"); }

        /// <summary>Tries to read the map of a seed from its file. Null when there is no usable file.</summary>
        public static MapModel Load(int seed, out List<CityLot> lots, out string why)
        {
            lots = null; why = "no file";
            string path = FileOf(seed);
            try { if (!File.Exists(path)) return null; return MapFile.Read(File.ReadAllBytes(path), seed, out lots, out why); }
            catch (Exception e) { why = e.GetType().Name; return null; }
        }

        /// <summary>Puts the file of a seed aside (it is never deleted): the map is made again from the rules the next time. Returns the new name, or null when there was no file.</summary>
        public static string MoveAside(int seed)
        {
            string path = FileOf(seed);
            try
            {
                if (!File.Exists(path)) return null;
                string aside = path + ".old-" + DateTime.Now.ToString("yyyyMMdd-HHmmss");
                int n = 1; string name = aside;
                while (File.Exists(name)) name = aside + "-" + (n++);
                File.Move(path, name);
                return name;
            }
            catch (Exception) { return null; }
        }

        /// <summary>Writes the map of a seed (a temporary file first, then it replaces the old one). False when it could not be written (the program goes on without the file).</summary>
        public static bool Save(MapModel m, IList<CityLot> lots)
        {
            try
            {
                Directory.CreateDirectory(Folder);
                string path = FileOf(m.Seed), tmp = path + ".tmp";
                File.WriteAllBytes(tmp, MapFile.Write(m, lots));
                if (File.Exists(path)) File.Replace(tmp, path, null); else File.Move(tmp, path);
                return true;
            }
            catch (Exception) { return false; }
        }
    }
}
