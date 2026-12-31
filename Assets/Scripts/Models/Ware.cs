using Beholder.Assets.Scripts.Enums;
using Godot;

namespace Beholder.Assets.Scripts.Models;

public abstract partial class Ware : Area2D
{
    [Export] public WareType WareType { get; private set; }
    public abstract bool OnPickup(MinionType minionType);
    public abstract bool OnDropOff(DropOff dropOff);

    public override void _Ready()
    {
        AddToGroup("Ware", true);
    }
}