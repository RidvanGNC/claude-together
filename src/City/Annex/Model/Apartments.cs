// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>One design of a block of flats: its plan (outside and inside are drawn from it), how it looks and what it is called.</summary>
    sealed class ApartmentDesign
    {
        public int Id;
        public string Name = "";
        public int Style;                       // 0 plaster, 1 brick with a pitched roof, 2 tall with a glass lobby, 3 dark residence with a roof garden
        public BuildingPlan Plan;
        public int UnitCount;                   // how many flats it has (0: two on each floor, a block)
        public bool IsVilla { get { return Style >= 10; } }
        public int Units { get { return UnitCount > 0 ? UnitCount : Plan.Floors * 2; } }
    }

    /// <summary>
    /// The blocks of flats of the map of homes (docs/rework/10): four designs built on the same family of plans (a stair and a lift in the middle, one flat each side) in
    /// different heights and looks. A flat is a unit of the plan: <c>unit = floor * 2 + side</c>. The number of a flat inside the program is <c>design * 100 + unit</c>.
    /// </summary>
    static class Apartments
    {
        static ApartmentDesign[] all;

        public static ApartmentDesign[] All
        {
            get
            {
                if (all == null)
                {
                    all = new ApartmentDesign[]
                    {
                        Make(0, "Plaster block", 5, 0),
                        Make(1, "Brick terrace", 4, 1),
                        Make(2, "Tower block", 9, 2),
                        Make(3, "Garden residence", 6, 3)
                    };
                }
                return all;
            }
        }

        static ApartmentDesign Make(int id, string name, int floors, int style)
        {
            ApartmentDesign d = new ApartmentDesign();
            d.Id = id; d.Name = name; d.Style = style;
            d.Plan = BuildingPlan.Block(floors);
            d.Plan.Name = name;
            d.Plan.FloorHeight = style == 2 ? 30 : 34;
            // the way in from the street: the door of the stair on the ground floor
            int stair = d.Plan.RoomsOn(0).Find(delegate(int r) { return d.Plan.Rooms[r].Kind == PlanRoomKind.Stair; });
            d.Plan.AddDoor(0, stair, -1, 7, PlanFace.PlusJ);
            return d;
        }

        public const int VillaBase = 4;

        /// <summary>The detached houses of the gated sites (designs 4, 5 and 6): one flat each, the front door in the right wall.</summary>
        public static ApartmentDesign[] Villas
        {
            get
            {
                if (villas == null)
                {
                    villas = new ApartmentDesign[3];
                    for (int k = 0; k < 3; k++)
                    {
                        ApartmentDesign d = new ApartmentDesign();
                        d.Id = VillaBase + k; d.Style = 10 + k; d.UnitCount = 1;
                        d.Name = k == 0 ? "Modern villa" : (k == 1 ? "Classic villa" : "White villa");
                        d.Plan = BuildingPlan.Villa();
                        d.Plan.Name = d.Name; d.Plan.FloorHeight = 40;
                        villas[k] = d;
                    }
                }
                return villas;
            }
        }
        static ApartmentDesign[] villas;

        public static ApartmentDesign Get(int id)
        {
            if (id >= VillaBase) return Villas[Math.Min(Villas.Length - 1, id - VillaBase)];
            return All[Math.Max(0, Math.Min(All.Length - 1, id))];
        }

        public static int Key(int design, int unit) { return design * 100 + unit; }
        public static int DesignOf(int key) { return key / 100; }
        public static int UnitOf(int key) { return key % 100; }

        /// <summary>How many people live in a flat (by its number): a single, a couple, a family of four, an old person.</summary>
        public static int Residents(int key) { int[] n = { 1, 2, 4, 1 }; return n[(key * 7 + key / 3) % 4]; }
    }
}
