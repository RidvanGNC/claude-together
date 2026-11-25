// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
// Entry point of the floor and city tests on Windows (tools/dev/floorcheck.ps1): runs FloorTests.Run (which includes the city tests of UpperTests).
using System;
static class FloorCheck
{
    static int bad, total;
    static int Main()
    {
        FloorTests.Run(delegate(bool ok, string name) { total++; if (!ok) { Console.WriteLine("FAIL " + name); bad++; } });
        Console.WriteLine(bad == 0 ? "ALL PASS (" + total + " checks)" : "FAILURES: " + bad + " of " + total);
        return bad == 0 ? 0 : 1;
    }
}
