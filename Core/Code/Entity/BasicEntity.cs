using System;

using FirstContact.Core.Code.Autoloads;
using FirstContact.Core.Code.Enums;
using FirstContact.Core.Code.Enums.EntityStatus;
using FirstContact.Core.Code.Exceptions;
using FirstContact.Core.Code.Networking;
using FirstContact.Core.Code.Networking.Core.Entity;
using FirstContact.Core.Code.States;

using Godot;

namespace FirstContact.Core.Code.Entity
{
    public partial class BasicEntity : CharacterBody3D, IGameEntity
    {
        protected BasicEntity( )
        {
            Stats = new EntityStats( );
        }
        public override void _EnterTree( )
        {
            GameManager = GetNode<GameManager>( "/root/GameManager" );

            if ( GameManager.IsServer )
            {
                Stats.OnSyncCooldownSeconds = 0.15f;
            }
        }
        public override void _Ready( )
        {
            base._Ready( );
            GameManager.Registry.Packets.GetPacketCached( PacketType.EntityMoveDirection ).PacketEvent += OnEntityMoveDirectionPacket;
            GameManager.Registry.Packets.GetPacketCached( PacketType.EntityTeleport ).PacketEvent += OnEntityTeleportPacket;
            GameManager.Registry.Packets.GetPacketCached( PacketType.EntityRotate ).PacketEvent += OnEntityRotatePacket;
        }


        // Get the gravity from the project settings to be synced with RigidBody nodes.
        readonly private float _gravity = ProjectSettings.GetSetting("physics/3d/default_gravity").AsSingle();

        public override void _Process( double delta )
        {
            base._Process( delta );
            if ( _currentOnSyncCooldown > 0f )
            {
                _currentOnSyncCooldown -= (float)delta;
                if ( _currentOnSyncCooldown <= 0f )
                {
                    OnSync(  );
                    _currentOnSyncCooldown = Stats.OnSyncCooldownSeconds;
                }
            }
            
        }

        public override void _PhysicsProcess(double delta)
        {
            Vector3 velocity = Velocity;
            
            // Add the gravity.
            if (!IsOnFloor())
                velocity.y -= _gravity * (float)delta;

            // Handle Jump.
            if (Input.IsActionJustPressed("jump") && IsOnFloor())
                velocity.y = Stats.JumpImpulse;

            // Get the input direction and handle the movement/deceleration.
            // As good practice, you should replace UI actions with custom gameplay actions.
            //Vector2 inputDir = Input.GetVector("move_left", "move_right", "move_forward", "move_backward");
            //Vector3 direction = (Transform.basis * new Vector3(inputDir.x, 0, inputDir.y)).Normalized();

            Vector3 direction = Vector3.Zero;

            if ( MoveDirection.HasFlag( EntityMoveDirection.Forward ) )
                direction -= new Vector3( 0, 0, 1 );
            else if ( MoveDirection.HasFlag( EntityMoveDirection.Backward ) )
                direction += new Vector3( 0, 0, 1 );
            if ( MoveDirection.HasFlag( EntityMoveDirection.Left ) )
                direction -= new Vector3( 1, 0, 0 );
            if ( MoveDirection.HasFlag( EntityMoveDirection.Right ) )
                direction += new Vector3( 1, 0, 0 );

            direction = direction.Rotated( Vector3.Up, GlobalTransform.basis.GetEuler( ).y ).Normalized( );
            
            if (direction != Vector3.Zero)
            {
                velocity.x = direction.x * Stats.BaseMovementSpeed;
                velocity.z = direction.z * Stats.BaseMovementSpeed;
            }
            else
            {
                velocity.x = Mathf.MoveToward(Velocity.x, 0, Stats.BaseMovementSpeed);
                velocity.z = Mathf.MoveToward(Velocity.z, 0, Stats.BaseMovementSpeed);
            }

            Velocity = velocity;
            MoveAndSlide();
        }

        public virtual void OnSync( )
        {
            if ( GameManager.IsServer )
            {
                ServerState serverState = (ServerState)GameManager.GameState;
                
                serverState.SendGlobalPacketReliable( new EntityTeleportPacket(  )
                {
                    NetId = NetId,
                    Position = GlobalPosition,
                    Time = DateTime.UtcNow,
                });
            }
            else
            {
                ClientState clientState = (ClientState)GameManager.GameState;
                
                // Rotate
                clientState.SendPacketReliable( new EntityRotatePacket(  )
                {
                    NetId = NetId,
                    Rotation = GlobalTransform.basis.GetEuler( EulerOrder.Xyz ),
                    Time = DateTime.UtcNow,
                });
                
                // Move Direction
                clientState.SendPacketReliable( new EntityMoveDirectionPacket(  )
                {
                    MoveDirection = MoveDirection,
                    NetId = NetId,
                    Time = DateTime.UtcNow,
                });
            }
        }

        public void ForceTeleportTo( Vector3 position )
        {
            Transform3D bufferTransform = GlobalTransform;
            bufferTransform.origin = position;
            GlobalTransform = bufferTransform;
        }
        
        private void OnEntityRotatePacket( object source, GamePacketEventArgs e )
        {
            if ( e.Packet is not EntityRotatePacket packet )
                throw new PacketTypeException( );

            if ( GameManager.IsServer )
            {
                if ( e.SourceNetId != NetId || packet.NetId != NetId )
                    return;

                GlobalRotation = packet.Rotation;
            }
        }
        private void OnEntityTeleportPacket( object source, GamePacketEventArgs e )
        {
            if ( e.Packet is not EntityTeleportPacket packet )
                throw new PacketTypeException( );

            if ( !GameManager.IsServer )
            {
                if ( e.SourceNetId != 0 || packet.NetId != NetId )
                    return;

                ForceTeleportTo( packet.Position );
            }
        }
        private void OnEntityMoveDirectionPacket( object source, GamePacketEventArgs e )
        {
            if ( e.Packet is not EntityMoveDirectionPacket packet )
                throw new PacketTypeException( );

            if ( GameManager.IsServer )
            {
                if ( e.SourceNetId != NetId || packet.NetId != NetId )
                    return;
                if ( _lastUpdateMoveDirectionTime > packet.Time )
                    return;

                _lastUpdateMoveDirectionTime = packet.Time;
                MoveDirection = packet.MoveDirection;
            }
            else
            {
                if ( e.SourceNetId != 0 || packet.NetId != NetId )
                    return;
                if ( _lastUpdateMoveDirectionTime > packet.Time )
                    return;

                _lastUpdateMoveDirectionTime = packet.Time;
                MoveDirection = packet.MoveDirection;
            }
        }

        public EntityMoveDirection MoveDirection { get; set; } = EntityMoveDirection.None;
        public EntityStats Stats { get; protected set; }
        public uint NetId { get; set; }

        private DateTime _lastUpdateMoveDirectionTime = DateTime.UtcNow;
        private float _currentOnSyncCooldown = 1f;        
        public GameManager GameManager { get; protected set; }
    }
}
