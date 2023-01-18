using Godot;

using RegionDefender.Core.Code.Autoloads;
using RegionDefender.Core.Code.Entity.Core;
using RegionDefender.Core.Code.States;

namespace RegionDefender.Core.Code.Mapping.Triggers;

public partial class BorderToggleTrigger : Area3D
{
    public override void _Ready( )
    {
        GameManager = GetNode<GameManager>( "/root/GameManager" );
    }

    private void OnBodyEntered( Node3D body )
    {
        if ( !GameManager.IsServer )
            return;
        if ( body is not PlayerEntity playerEntity )
            return;

        ServerState serverState = (ServerState)GameManager.GameState;

        serverState.MapRoot.SetBorderActive( !serverState.MapRoot.BorderActive );
    }

    protected GameManager GameManager { get; private set; }
}