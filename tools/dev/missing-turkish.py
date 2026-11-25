# Lists the texts passed to Loc.T in the given files (default: the asset code and its command line) that have no Turkish entry in src/Localization.cs.
# Usage: python tools/dev/missing-turkish.py [file ...]
import re, glob, sys

src = open('src/Localization.cs', encoding='utf-8').read()
keys = set(re.findall(r'\{ "((?:[^"\\]|\\.)*)", "', src))
files = sys.argv[1:] or glob.glob('src/City/Assets/*.cs') + ['src/Cli.Assets.cs']
found = []
for f in files:
    t = open(f, encoding='utf-8').read()
    for m in re.finditer(r'Loc\.T\("((?:[^"\\]|\\.)*)"', t):
        s = m.group(1)
        if s not in keys and s not in found:
            found.append(s)
print(len(found))
for s in found:
    print(s)
