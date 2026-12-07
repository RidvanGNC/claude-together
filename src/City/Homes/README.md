# Homes

The furnishings of flats and of the entrances of blocks. The rooms themselves are laid out in `src/City/Interiors/Model/HomeInterior*.cs`.

- `Model/` (logic only): `HomeScale` (16 pixels to a metre; people are drawn twice as large in homes), `HomePiece` (size in centimetres, parts, places of use) and
  `HomePieces.<Group>.cs`, one file for each group. `HomePieces.Put` turns a piece to face any of four ways.
- `Painters/`: `WorldArt.HomeKit.cs` (the brush: a painter works in centimetres in the frame of the piece), `WorldArt.Pieces.<Group>.cs` (one for each group, with what
  hangs on the far walls for it), `WorldArt.HomeFloors.cs`, `WorldArt.HomeWalls.cs`, `WorldArt.HomeWindows.cs`, `WorldArt.Home.cs` (the style that joins them) and
  `WorldArt.HomePreview.cs`.

Look at the art with `tools/dev/homekit.ps1` (a sheet of one piece in every shape and direction with people on it, or a whole flat or entrance).

Rules: a piece is made of parts that never overlap, so that somebody sitting or lying is sorted between them; nothing taller than a window sill stands before a window;
water, flames and screens show only while in use.
