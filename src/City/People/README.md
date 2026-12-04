# People

The people of the city, drawn from one model in eight directions.

- `Model/` (logic only, compiled by the tests): `Body.cs` the three bodies (man, woman, child), the joints of every pose and the eight headings; `Character.cs` one person's body, skin and hair; `Figure.cs` the solids a figure is built from; `Wardrobe.cs` the twelve categories of clothes and the colours; `Dressing.cs` how clothes colour the body and which solids they add; `Outfitter.cs` the creation engine (a person from a number, dressed for a place); `CharacterStore.cs` the characters the user saved; `Casting.cs` who plays whom in the city, the rooms and the new places. The window is `src/App/CharacterManagerForm.cs`.
- `Painters/`: `WorldArt.Figures.cs` turns a figure to its heading, draws it with the ray tracer of the city (`Shared/Gfx/WorldRay.cs`) and keeps the picture.

World numbers are pixels of the city: a tile is 24, a door 18 high, a man about 14. Try changes with `tools/dev/figures.ps1` and `tools/dev/charui.ps1`.
