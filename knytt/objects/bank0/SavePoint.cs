using Godot;
using System.Collections.Generic;
using System.Linq;
using YKnyttLib;

public class SavePoint : GDKnyttBaseObject
{
    HashSet<Juni> junis;
    AnimatedSprite animation;

    private static KnyttPoint[] forbidden_objects =
    {
        new KnyttPoint(1, 1), new KnyttPoint(1, 2), new KnyttPoint(1, 5), new KnyttPoint(1, 10), 
        new KnyttPoint(1, 12), new KnyttPoint(1, 14), new KnyttPoint(1, 19), new KnyttPoint(1, 22), 
        new KnyttPoint(6, 5), new KnyttPoint(6, 10), new KnyttPoint(6, 14), new KnyttPoint(14, 19), 
        new KnyttPoint(13, 8), new KnyttPoint(13, 9), new KnyttPoint(13, 11), new KnyttPoint(13, 12),
        new KnyttPoint(16, 3), new KnyttPoint(16, 6), new KnyttPoint(16, 7), new KnyttPoint(16, 8), 
        new KnyttPoint(16, 9), new KnyttPoint(16, 10), new KnyttPoint(16, 11), new KnyttPoint(16, 12), 
    };

    public override void _Ready()
    {
        foreach (var layer in GDArea.Area.ObjectLayers)
        {
            var object_here = layer.getObjectID(Coords.x, Coords.y);
            if (forbidden_objects.Contains(object_here)) { QueueFree(); Deleted = true; return; }
        }
        
        junis = new HashSet<Juni>();
        animation = GetNode<AnimatedSprite>("AnimatedSprite");
        animation.Play("Idle");
    }

    public override void _PhysicsProcess(float delta)
    {
        if (Deleted || junis.Count == 0 || animation.Animation.Equals("Save")) { return; }
        foreach (var juni in junis)
        {
            if (juni.juniInput.DownHeld) { save(juni); }
        }
    }

    private async void save(Juni juni)
    {
        GDArea.GDWorld.Game.saveGame(juni.GDArea.Area.Position, Coords, true);
        juni.playSound("save");
        animation.Play("Save");
        await ToSignal(animation, "animation_finished");
        animation.Play("Idle");
    }

    public void _on_Area2D_body_entered(Node body)
    {
        if (!(body is Juni)) { return; }
        junis.Add((Juni)body);
    }

    public void _on_Area2D_body_exited(Node body)
    {
        if (!(body is Juni)) { return; }
        junis.Remove((Juni)body);
    }
}
