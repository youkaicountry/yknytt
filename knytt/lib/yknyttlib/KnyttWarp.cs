using IniParser.Model;
using System;
using System.Linq;

namespace YKnyttLib
{
    public class KnyttWarp
    {
        // TODO: These should be structs with flag info

        public KnyttPoint WarpUp { get; private set; }
        public KnyttPoint WarpDown { get; private set; }
        public KnyttPoint WarpLeft { get; private set; }
        public KnyttPoint WarpRight { get; private set; }

        public bool LoadedWarp { get; private set; }

        public KnyttArea Area { get; }

        public KnyttWarp(KnyttArea area)
        {
            Area = area;
            WarpUp = KnyttPoint.Zero;
            WarpDown = KnyttPoint.Zero;
            WarpLeft = KnyttPoint.Zero;
            WarpRight = KnyttPoint.Zero;
            LoadedWarp = false;
        }

        public void loadWarpData()
        {
            if (LoadedWarp) { return; }
            LoadedWarp = true;

            var data = Area.ExtraData;
            WarpUp = getINIWarp(data, "U");
            WarpDown = getINIWarp(data, "D");
            WarpLeft = getINIWarp(data, "L");
            WarpRight = getINIWarp(data, "R");
        }

        // The screen a warp lands on: leaving here U, D, L or R, or "" for a flag warp (from here). Null: no warp
        public static KnyttPoint? landing(KnyttPoint here, string dir, string warp_x, string warp_y)
        {
            int? x = KnyttUtil.parseIniInt(warp_x), y = KnyttUtil.parseIniInt(warp_y);
            if (x == null && y == null) { return null; }
            var step = dir == "U" ? new KnyttPoint(0, -1) : dir == "D" ? new KnyttPoint(0, 1) :
                       dir == "L" ? new KnyttPoint(-1, 0) : dir == "R" ? new KnyttPoint(1, 0) : KnyttPoint.Zero;
            return here + step + new KnyttPoint(x ?? 0, y ?? 0);
        }

        public KnyttPoint getWarpCoords(KnyttPoint new_area, KnyttPoint current_area)
        {
            if (new_area.x < current_area.x) { return WarpLeft; }
            if (new_area.x > current_area.x) { return WarpRight; }
            if (new_area.y > current_area.y) { return WarpDown; }
            if (new_area.y < current_area.y) { return WarpUp; }
            throw (new SystemException("Invalid warp!"));
        }

        private KnyttPoint getINIWarp(KeyDataCollection data, string dir)
        {
            return new KnyttPoint(getDirWarp(data, "X", dir), getDirWarp(data, "Y", dir));
        }

        private int getDirWarp(KeyDataCollection data, string axis, string dir)
        {
            string key = string.Format("Warp{0}({1})", axis, dir);
            if (!data.ContainsKey(key)) { return 0; }
            return KnyttUtil.parseIniInt(data[key]) ?? 0;
        }
    }
}
