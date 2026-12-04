# People

The people of the city, drawn from one model in eight directions.

- `Model/` (logic only, compiled by the tests): `Body.cs` the three bodies (man, woman, child), the joints of every pose and the eight headings; `Character.cs` one person's body, skin and hair; `Figure.cs` the solids a figure is built from; `Dressing.cs` what is worn.
- `Painters/`: `WorldArt.Figures.cs` turns a figure to its heading, draws it with the ray tracer of the city (`Shared/Gfx/WorldRay.cs`) and keeps the picture.

World numbers are pixels of the city: a tile is 24, a door 18 high, a man about 14. Try changes with `tools/dev/figures.ps1`.
