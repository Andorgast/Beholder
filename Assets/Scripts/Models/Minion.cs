using Godot;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Beholder.Assets.Scripts.Enums;

namespace Beholder.Assets.Scripts.Models;
public abstract partial class Minion : Node2D
{
    [Export] public MinionType MinionTypes { get; private set; }
    [Export] public int Space = -1;
    [Export] public Area2D Area2D;
    [Export] public bool Moving;
    public List<Ware> Carrying = [];
    
    protected abstract void OnLook();
    protected abstract void Move();
    protected abstract void Setup();
    
    private void AreaEntering(Area2D newArea)
    {
        if (newArea.IsInGroup("Eye")) OnLook();
        else if (newArea.IsInGroup("Ware"))
        {
            Ware ware = newArea as Ware;
            if(ware == null)
            {
                GD.PrintErr("somehow you haven't assigned a ware to this ware object");
                return;
            }
            if(ware.OnPickup(MinionTypes) && Space != 0)
            {
                Space--;
                Carrying.Add(ware);
                ware.Free();
            }
        }
        else if (newArea.IsInGroup("DropOff"))
        {
            DropOff dropOff = newArea as DropOff;
            if(dropOff == null)
            {
                GD.PrintErr("somehow you haven't assigned a dropoff to this dropoff object");
                return;
            }
            if(Carrying.Count > 0) foreach (Ware ware in Carrying) if (ware.OnDropOff(dropOff) && dropOff.DepositWare(ware)) Space++;
        }
    }

    public override void _Process(double delta)
    {
        if (Moving) Move();
    }

    public override void _Ready()
    {
        Setup();
        Area2D.AreaEntered += AreaEntering;
        AddToGroup("Minion", true);
    }
}
