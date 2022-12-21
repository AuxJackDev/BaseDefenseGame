using FirstContact.Core.Code.Enums.EntityStatus;

using Godot;

namespace FirstContact.Core.Code.Entity.Core
{
    public partial class LocalPlayerEntity : PlayerEntity
    {
        public override void _Ready( )
        {
            base._Ready( );
            NeckNode = GetNode<Node3D>( "Neck" );
            CameraNode = NeckNode.GetNode<Camera3D>( "Camera3D" );
        }

        public override void _Process( double delta )
        {
            base._Process( delta );

            MoveDirection &= ~EntityMoveDirection.Forward;
            MoveDirection &= ~EntityMoveDirection.Backward;
            MoveDirection &= ~EntityMoveDirection.Left;
            MoveDirection &= ~EntityMoveDirection.Right;
            
            if ( Input.IsActionPressed( "move_forward" ) )
                MoveDirection |= EntityMoveDirection.Forward;
            if ( Input.IsActionPressed( "move_backward" ) )
                MoveDirection |= EntityMoveDirection.Backward;
            if ( Input.IsActionPressed( "move_left" ) )
                MoveDirection |= EntityMoveDirection.Left;
            if ( Input.IsActionPressed( "move_right" ) )
                MoveDirection |= EntityMoveDirection.Right;
        }

        public override void OnSync( )
        {
            base.OnSync( );
        }

        public override void _UnhandledInput( InputEvent @event )
        {
            if ( @event is InputEventMouseMotion eventMouseMotion )
            {
                RotateY( -eventMouseMotion.Relative.x * 0.01f );
                CameraNode.RotateX( -eventMouseMotion.Relative.y * 0.01f );
                
                Vector3 rot = CameraNode.Rotation;
                rot.x = Mathf.Clamp( CameraNode.Rotation.x, Mathf.DegToRad( -90 ), Mathf.DegToRad( 90 ) );
                CameraNode.Rotation = rot;
            }
        }

        public Node3D NeckNode { get; set; }
        public Camera3D CameraNode { get; set; }
    }
}
