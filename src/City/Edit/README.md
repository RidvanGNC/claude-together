# src/City/Edit

Editing the city: moving, turning, deleting, copying, replacing and placing buildings, trees and small things on the lots. `EditRules` says whether a thing may stand where it is (inside the map, on ground it may stand on, not over another building, door free); `EditSession` makes every change a reversible `EditChange` (undo and redo restore the exact state and order), refuses what the rules refuse and saves the map file. No drawing, no window (compiled by the tests); the tools and the pixel toolbar are in `src/Office/View/FloorView.CityEdit.cs`.
