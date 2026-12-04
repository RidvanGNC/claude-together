# src/City/Assets

The assets of the city: what a thing is (category, kind, views, footprint, lights, tags), the rules every asset must meet, and the registry that keeps them. Logic only (compiled by the tests).

- `AssetTypes.cs` – `AssetDef` and its parts (`AssetView`, `AssetFootprint`, `AssetLight`) with a plain-JSON form.
- `AssetCategories.cs` – the category tree (a category and its sub-groups); it can be extended from the manager.
- `AssetValidator.cs` – the one set of rules (required views, ranges, names). The window and the command line both go through it, so nothing can be saved that breaks them.
- `AssetRegistry.cs` – all assets: the built-in ones (from code) and the user's changes and additions (`%APPDATA%/claude-together/assets/city.json` and the PNG files beside it). Save, delete, restore, search, categories.
- `AssetBuiltins.cs` – the assets that already existed as numbered kinds in the painters (props, trees, cars, buildings, ground ...), registered with their names, categories and sizes.
- `AssetInteriors.cs` – the catalogue of what stands in the rooms one can walk into (`interior/...`): names, sizes taken from the room plans. Painted in code; they can be looked at, not changed.

Built-in assets that still lack the two views (+i and +j) are marked *legacy*: they are listed as incomplete, and they cannot be saved again until they are complete.
