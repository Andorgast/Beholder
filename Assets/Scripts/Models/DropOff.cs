using Beholder.Assets.Scripts.Enums;
using Godot;
using Godot.Collections;

namespace Beholder.Assets.Scripts.Models;

public partial class DropOff : Area2D
{
    [Export] public Array<WareType> NeededWares = [];
    public Array<WareType> DepositedWares = [];
    public bool CompleteBool = false;
    public event System.Action<string> Complete;

    public bool DepositWare(Ware ware)
    {
        if (CompleteBool) return false;
        DepositedWares.Add(ware.WareType);
        CheckIfComplete();
        return true;
    }

    private void CheckIfComplete()
    {
        foreach (WareType wareType in NeededWares) if (!DepositedWares.Contains(wareType)) return;
        CompleteBool = true;
        Complete?.Invoke(Name);
    }
    
    public override void _Ready()
    {
        AddToGroup("DropOff", true);
    }
}