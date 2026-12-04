# src/City/Annex

The map of new places: a map of its own beside the city (opened from the header in the street), where the clock tower with its square, the shuttle station, four factories of different make and a military zone are tried out. It is not part of the city's map file and nothing in it is edited or walked to by the workers.

- `Model/` (logic only, compiled by the tests): `AnnexMap` (44 x 44 tiles, two roads that cross, every standing thing with its box, the ground), `AnnexShow` (everything that moves, as pure functions of the seconds of the day: the launch every five minutes, the clock and its strikes, the pigeons, the traffic, the helicopter, the radar, the truck at the gate, the squad, the forklift, the boxes on the belt) and `AnnexPeople` (the ways people walk).
- `Painters/` (drawing, part of `WorldArt`): `WorldArt.Annex.cs` (view, ground, order of drawing, signs), `AnnexSquare`, `AnnexStation`, `AnnexWorks`, `AnnexBase`.

Rules: no flags and no portraits in the military zone (the user's decision, as in the police station).
