# src/City/Light

The light engine's rules: how bright a light is at a place (`LightMath`: soft round, forward cone, pixel area; steps or smooth; flicker; when it is on). Lights belong to assets (`AssetLight`, defaults in `src/City/Assets/AssetLights.cs`, edited in the asset manager). Radii are on the ground in pixels (a tile is 24); a light on the screen is a flattened circle like everything on the ground. The drawing (light stamps, cache, where each asset's lights go) is in `src/City/Render/WorldLight.cs`. Logic only (compiled by the tests).
