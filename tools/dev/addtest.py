# Registers a test file (tests/<Name>.cs with a static class <Name> that has Run(Action<bool, string>)) in run.sh, floorcheck.ps1 and FloorTests.cs.
# Usage: python tools/dev/addtest.py HomeTests
import sys, re, io
name = sys.argv[1]
def edit(path, old, new, after=True):
    s = io.open(path, encoding='utf-8').read()
    if name in s and path.endswith(('run.sh', 'floorcheck.ps1')) and ('tests/%s.cs' % name in s or 'tests\\%s.cs' % name in s): return
    if path.endswith('FloorTests.cs') and (name + '.Run(Check)') in s: return
    assert old in s, (path, old)
    s = s.replace(old, new, 1)
    io.open(path, 'w', encoding='utf-8', newline='').write(s)
edit('tests/run.sh', 'tests/SheetTests.cs', 'tests/SheetTests.cs tests/%s.cs' % name)
edit('tools/dev/floorcheck.ps1', 'tests\\SheetTests.cs', 'tests\\SheetTests.cs tests\\%s.cs' % name)
edit('tests/FloorTests.cs', '        InteriorTests.Run(Check);', '        InteriorTests.Run(Check);\n        %s.Run(Check);' % name)
