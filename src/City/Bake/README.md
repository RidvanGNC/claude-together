# src/City/Bake

The map in a file. `MapFile` writes a `MapModel` (ground, lots with their buildings, trees and props, junctions with poles, the land outside with its tunnels) as one binary file with a header and a checksum, and reads it back; `MapStore` keeps one file per seed in `%APPDATA%/claude-together/maps/` and makes the map (and the file) when there is none or when the file is damaged or from other rules. The file is what the program runs from: nothing of the map is worked out again while the program runs. Logic only (compiled by the tests).
