using Beholder.Assets.Scripts.Enums;
using Beholder.Assets.Scripts.Models;
using Godot;

namespace Beholder.Assets.Scripts.Wares;

public partial class Box : Ware
{
    public override bool OnPickup(MinionType minionType)
    {
        return true;
    }

    public override bool OnDropOff(DropOff dropOff)
    {
        return true;
    }
}