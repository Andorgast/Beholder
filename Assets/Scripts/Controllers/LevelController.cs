using System.Collections.Generic;
using System.Linq;
using Beholder.Assets.Scripts.Models;
using Godot;

namespace Beholder.Assets.Scripts.Controllers;

public partial class LevelController : Node2D
{
    [Export] public DropOff[] DropOffs;
    [Export] public PackedScene NextLevel;
    private Dictionary<string, bool> DropOffsFilled = new();

    public override void _Ready()
    {
        foreach (DropOff dropOff in DropOffs)
        {
            DropOffsFilled.Add(dropOff.Name, false);
            dropOff.Complete += DropOffFilled;
        }
    }

    private void DropOffFilled(string nodeName)
    {
        GD.Print($"-----DEPOSIT COMPLETED FOR {nodeName}-----");
        DropOffsFilled[nodeName] = true;
        if(!DropOffsFilled.Values.Contains(false)) GD.Print("---LEVEL COMPLETE---");
    }
}