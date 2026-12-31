using Beholder.Assets.Scripts.Models;
using Godot;

namespace Beholder.Assets.Scripts.Enums.Minions;

public partial class Thrall : Minion
{
    [Export] public CharacterBody2D CharacterBody2D;
    [Export] public NavigationAgent2D NavAgent;
    [Export] public Timer Timer;

    protected override void Setup()
    {
        Timer.Timeout += UpdatePath;
    }

    protected override void OnLook()
    {
        Timer.Start();
        Moving = true;
    }

    protected override void Move()
    {
        Vector2 direction = ToLocal(NavAgent.GetNextPathPosition()).Normalized();
        CharacterBody2D.Velocity = direction * 300;
        CharacterBody2D.MoveAndSlide();
    }
    
    private void UpdatePath()
    {
        NavAgent.TargetPosition = GetGlobalMousePosition();
    }
}