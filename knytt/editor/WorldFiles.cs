using Godot;
using System.Collections.Generic;
using YKnyttLib;

// Where the level's files are, for KnyttCheck: in the level, or in the game's data. Answers are kept, so ask a new
// one when files may have changed
public class WorldFiles : KnyttFiles
{
    private readonly KnyttWorld world;
    private readonly Dictionary<string, bool> in_level = new Dictionary<string, bool>();
    private readonly Dictionary<string, bool> in_game = new Dictionary<string, bool>();
    private readonly Dictionary<string, (int, int)?> sizes = new Dictionary<string, (int, int)?>();
    private readonly Dictionary<string, int> clear_tiles = new Dictionary<string, int>();

    public WorldFiles(KnyttWorld world)
    {
        this.world = world;
    }

    public bool level(string path)
    {
        if (!in_level.ContainsKey(path)) { in_level[path] = world.worldFileExists(path); }
        return in_level[path];
    }

    public bool game(string path)
    {
        if (!in_game.ContainsKey(path)) { in_game[path] = ResourceLoader.Exists($"res://knytt/data/{path}"); }
        return in_game[path];
    }

    public (int width, int height)? size(string path)
    {
        if (!sizes.ContainsKey(path)) { sizes[path] = KnyttCheck.pngSize(world.getWorldData(path)); }
        return sizes[path];
    }

    public int clearTiles(string path)
    {
        if (!clear_tiles.ContainsKey(path)) { clear_tiles[path] = countClearTiles(world.getWorldData(path)); }
        return clear_tiles[path];
    }

    private static int countClearTiles(byte[] data)
    {
        var image = new Image();
        if (data == null || image.LoadPngFromBuffer(data) != Error.Ok || image.DetectAlpha() == Image.AlphaMode.None) { return 0; }
        image.Lock();
        int count = KnyttCheck.clearTiles(image.GetWidth(), image.GetHeight(), (x, y) => (int)(image.GetPixel(x, y).a * 255));
        image.Unlock();
        return count;
    }
}
