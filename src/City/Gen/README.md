# src/City/Gen

The map as data. `MapGenerator` turns the seeded rules of the city (`CityMap`, `City`) into a `MapModel` once: the ground of every tile, the junctions of the streets and the light poles that belong to them. `MapValidator` checks the model against rules (a pole stands inside the map on ground a pole can stand on, junctions lie on the road, they do not overlap ...). The renderer and the traffic read the model; nothing derives a junction or a pole again while drawing. Logic only (compiled by the tests).
