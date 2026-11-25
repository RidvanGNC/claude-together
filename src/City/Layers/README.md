# src/City/Layers

The rules of the picture: which layer each kind of thing is drawn in, how it is sorted against the others, and the sorter itself. Logic only (compiled by the tests).

- `RenderLayer.cs` – the layers (backdrop, decal, world, overlay) and `LayerTable`, the table that says for every `ItemKind` its layer, its tie-break bias, its default footprint and its screen margin. It is built once when the program starts; nothing asks for rules while drawing.
- `Box3.cs` – the footprint and height of a thing in tiles (i, j) and pixels (z).
- `SortItem.cs` – what the sorter needs to know about one thing to draw (kind, box, rectangle on the screen).
- `DepthSorter.cs` – orders the things of the world layer so that what is behind is drawn first: two things that overlap on the screen are compared by their boxes (separated along i, along j or in height), the pairs make a graph, and the graph is sorted topologically (a cycle is broken at the thing with the smallest key).
