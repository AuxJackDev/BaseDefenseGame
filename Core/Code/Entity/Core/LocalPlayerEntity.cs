using RegionDefender.Core.Code.Entity.Core;
using RegionDefender.Core.Code.Enums.EntityStatus;
using RegionDefender.Core.Code.Networking.Core.Entity;
using RegionDefender.Core.Code.States;

using Godot;

using ClientState = RegionDefender.Core.Code.States.ClientState;

namespace RegionDefender.Core.Code.Entity.Core
{
    public partial class LocalPlayerEntity : PlayerEntity
    {
        public override void _Ready( )
        {
            base._Ready( );
            NeckNode = GetNode<Node3D>( "Neck" );
            CameraNode = NeckNode.GetNode<Camera3D>( "Camera3D" );
            MenuSocketNode = GetNode<Node3D>( "MenuSocket" );
            
            Input.MouseMode = Input.MouseModeEnum.Captured;
        }

        public override void _Process( double delta )
        {
            base._Process( delta );

            if ( Input.IsActionJustPressed( "ui_cancel" ) )
            {
                IsPaused = !IsPaused;
                if ( IsPaused )
                {
                    Input.MouseMode = Input.MouseModeEnum.Visible;
                    
                    PackedScene menuScene = ResourceLoader.Load<PackedScene>( PauseMenuMainPath );
                    currentMenuRootNode = menuScene.Instantiate<Control>( );
                    MenuSocketNode.AddChild( currentMenuRootNode );
                }
                else
                {
                    Input.MouseMode = Input.MouseModeEnum.Captured;
                    if ( currentMenuRootNode != null )
                    {
                        MenuSocketNode.RemoveChild( currentMenuRootNode );
                        currentMenuRootNode.QueueFree(  );
                    }
                }
            }
            
            MoveDirection &= ~EntityMoveDirection.Forward;
            MoveDirection &= ~EntityMoveDirection.Backward;
            MoveDirection &= ~EntityMoveDirection.Left;
            MoveDirection &= ~EntityMoveDirection.Right;

            if ( !IsPaused )
            {
                if ( Input.IsActionPressed( "move_forward" ) )
                    MoveDirection |= EntityMoveDirection.Forward;
                if ( Input.IsActionPressed( "move_backward" ) )
                    MoveDirection |= EntityMoveDirection.Backward;
                if ( Input.IsActionPressed( "move_left" ) )
                    MoveDirection |= EntityMoveDirection.Left;
                if ( Input.IsActionPressed( "move_right" ) )
                    MoveDirection |= EntityMoveDirection.Right;
            }

            if ( GameManager.GameState is not ClientState clientState || IsPaused )
                return;
            
            if ( Input.IsActionJustPressed( "jump" ) )
            {
                State |= EntityState.Jump;
                
                clientState.SendPacketReliable( new EntityStatePacket(  )
                {
                    NetId = NetId,
                    State = State,
                });
            }
            if ( Input.IsActionJustPressed( "sprint" ) )
            {
                State |= EntityState.Sprint;
                
                clientState.SendPacketReliable( new EntityStatePacket(  )
                {
                    NetId = NetId,
                    State = State,
                });
            }
            else if ( Input.IsActionJustReleased( "sprint" ) )
            {
                State &= ~EntityState.Sprint;
                clientState.SendPacketReliable( new EntityStatePacket(  )
                {
                    NetId = NetId,
                    State = State,
                });
            }
        }

        public override void OnSync( bool forceFull = false )
        {
            base.OnSync( forceFull );
        }

        public override void _UnhandledInput( InputEvent @event )
        {
            if ( @event is InputEventMouseMotion eventMouseMotion )
            {
                if ( IsPaused )
                    return;

                float sensMultiplier = GameManager.UserConfig.MouseSensitivity;
                
                RotateY( -eventMouseMotion.Relative.x * 0.01f * sensMultiplier );
                CameraNode.RotateX( -eventMouseMotion.Relative.y * 0.01f * sensMultiplier );
                
                Vector3 rot = CameraNode.Rotation;
                rot.x = Mathf.Clamp( CameraNode.Rotation.x, Mathf.DegToRad( -90 ), Mathf.DegToRad( 90 ) );
                CameraNode.Rotation = rot;
            }
        }

        public Node3D NeckNode { get; set; }
        public Camera3D CameraNode { get; set; }

        public bool IsPaused { get; protected set; } = false;

        public Node3D MenuSocketNode { get; protected set; }

        private Control currentMenuRootNode = null;
        
        private const string PauseMenuMainPath = "res://Core/Scenes/UI/PauseMenuMain.tscn";
    }
}
