using System;

using RegionDefender.Core.Code.Autoloads;
using RegionDefender.Core.Code.Entity;
using RegionDefender.Core.Code.Entity.Core;
using RegionDefender.Core.Code.Enums;
using RegionDefender.Core.Code.Enums.EntityStatus;
using RegionDefender.Core.Code.Exceptions;
using RegionDefender.Core.Code.Networking;
using RegionDefender.Core.Code.Networking.Core.Entity;
using RegionDefender.Core.Code.States;

using Godot;

using LiteNetLib;

using ClientState = RegionDefender.Core.Code.States.ClientState;
using GameManager = RegionDefender.Core.Code.Autoloads.GameManager;
using ServerState = RegionDefender.Core.Code.States.ServerState;

namespace RegionDefender.Core.Code.Entity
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
                Stats.OnSyncCooldownSeconds = 0.1f;
            }
        }
        public override void _Ready( )
        {
            base._Ready( );
            GameManager.Registry.Packets.GetPacketCached( PacketType.EntityMoveDirection ).PacketEvent += OnEntityMoveDirectionPacket;
            GameManager.Registry.Packets.GetPacketCached( PacketType.EntityTeleport ).PacketEvent += OnEntityTeleportPacket;
            GameManager.Registry.Packets.GetPacketCached( PacketType.EntityRotate ).PacketEvent += OnEntityRotatePacket;
            GameManager.Registry.Packets.GetPacketCached( PacketType.EntityState ).PacketEvent += OnEntityState;
        }
        public override void _ExitTree( )
        {
            base._ExitTree( );
            
            GameManager.Registry.Packets.GetPacketCached( PacketType.EntityMoveDirection ).PacketEvent -= OnEntityMoveDirectionPacket;
            GameManager.Registry.Packets.GetPacketCached( PacketType.EntityTeleport ).PacketEvent -= OnEntityTeleportPacket;
            GameManager.Registry.Packets.GetPacketCached( PacketType.EntityRotate ).PacketEvent -= OnEntityRotatePacket;
            GameManager.Registry.Packets.GetPacketCached( PacketType.EntityState ).PacketEvent -= OnEntityState;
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


            if ( State.HasFlag( EntityState.Jump ) && IsOnFloor(  ) )
            {
                // Remove the jump state from the state var
                State &= ~EntityState.Jump;
                
                // Apply the physics to jump
                Vector3 vel = Velocity;
                vel.y = Stats.JumpImpulse;
                Velocity = vel;
            }
            
        }

        public override void _PhysicsProcess(double delta)
        {
            Vector3 velocity = Velocity;
            
            // Add the gravity.
            if (!IsOnFloor())
                velocity.y -= _gravity * (float)delta;

            bool isSprinting = State.HasFlag( EntityState.Sprint );

            Vector3 direction = Vector3.Zero;
            // Changes direction based on the MoveDirection flags that are set
            if ( MoveDirection.HasFlag( EntityMoveDirection.Forward ) )
                direction -= new Vector3( 0, 0, 1 );
            else if ( MoveDirection.HasFlag( EntityMoveDirection.Backward ) )
                direction += new Vector3( 0, 0, 1 );
            if ( MoveDirection.HasFlag( EntityMoveDirection.Left ) )
                direction -= new Vector3( 1, 0, 0 );
            if ( MoveDirection.HasFlag( EntityMoveDirection.Right ) )
                direction += new Vector3( 1, 0, 0 );

            direction = direction.Rotated( Vector3.Up, GlobalTransform.basis.GetEuler( ).y ).Normalized( );

            float speed = Stats.BaseMovementSpeed * ( isSprinting ? Stats.SprintSpeedMultiplier : 1f );
            
            if (direction != Vector3.Zero)
            {
                velocity.x = direction.x * speed;
                velocity.z = direction.z * speed;
            }
            else
            {
                velocity.x = Mathf.MoveToward(Velocity.x, 0, speed);
                velocity.z = Mathf.MoveToward(Velocity.z, 0, speed);
            }

            if ( State.HasFlag( EntityState.Frozen ) )
            {
                velocity.x = Mathf.MoveToward(Velocity.x, 0, speed);
                velocity.z = Mathf.MoveToward(Velocity.z, 0, speed);
                velocity.y = 0f;
            }
            Velocity = velocity;
            MoveAndSlide();
        }

        public virtual void OnSync( bool forceFull = false )
        {
            if ( GameManager.IsServer )
            {
                ServerState serverState = (ServerState)GameManager.GameState;

                bool teleportTimerFired = false;
                // Check that the timer has elapsed 5+ seconds AND we arnt forcing a sync.
                if ( ( DateTime.UtcNow - _lastOverrideClientTeleportTime ).TotalSeconds >=  5f )
                {
                    teleportTimerFired = true;
                    _lastOverrideClientTeleportTime = DateTime.UtcNow;
                }
                
                // This code below confused me when I came back to it a few weeks into the project.
                // Turns out its suppose to update everyone every OnSync, but skip the
                // player that owns this Entity so we arnt constantly telling him where he should be
                // and fighting the controller. Instead, we tell him every 5 seconds.
                NetPeer toSkip = null;
                PlayerEntity foundPlayer = null;
                if ( this is PlayerEntity playerEntity )
                {
                    foundPlayer = playerEntity;
                    if ( !teleportTimerFired )
                    {
                        toSkip = serverState.GetPeerFromEntity( playerEntity );
                    }
                }
                if ( forceFull )
                    toSkip = null;
                
                serverState.SendGlobalPacketReliable( new EntityStatePacket(  )
                {
                    NetId = NetId,
                    State = State,
                });

                serverState.SendGlobalPacketReliable( new EntityTeleportPacket(  )
                {
                    NetId = NetId,
                    Position = GlobalPosition,
                    Velocity = Velocity,
                    Time = DateTime.UtcNow,
                }, toSkip);
                
                serverState.SendGlobalPacketReliable( new EntityRotatePacket(  )
                {
                    NetId = NetId,
                    Rotation = GlobalRotation,
                    Time = DateTime.UtcNow,
                }, serverState.GetPeerFromEntity( foundPlayer ));
            }
            else
            {
                ClientState clientState = (ClientState)GameManager.GameState;
                
                // Rotate
                clientState.SendPacketReliable( new EntityRotatePacket(  )
                {
                    NetId = NetId,
                    Rotation = GlobalRotation,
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

        public void ForceTeleportTo( Vector3 position, bool sync = false )
        {
            Transform3D bufferTransform = GlobalTransform;
            bufferTransform.origin = position;
            GlobalTransform = bufferTransform;

            if ( sync )
            {
                OnSync( true );
            }
        }
        
        private void OnEntityState( object source, GamePacketEventArgs e )
        {
            if ( e.Packet is not EntityStatePacket packet )
                throw new PacketTypeException( );

            /*
            if ( GameManager.IsServer )
            {
                if ( e.SourceNetId != NetId || packet.NetId != NetId )
                    return;

                State = packet.State;
            }
            else
            {
                if ( e.SourceNetId != 0 || packet.NetId != NetId )
                    return;
                State = packet.State;
            }*/
            // For some reason the exact same code was written twice.
            // I commented out the more messy one on 1/18/23 but...???
            
            if ( packet.NetId != NetId || ( GameManager.IsServer && e.SourceNetId != NetId ) || ( !GameManager.IsServer && e.SourceNetId != 0 ) )
                return;
            State = packet.State;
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
            else
            {
                if ( e.SourceNetId != 0 || packet.NetId != NetId )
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
                if ( _lastTeleportUpdateTime > packet.Time )
                    return;
                
                ForceTeleportTo( packet.Position );
                Velocity = packet.Velocity;

                _lastTeleportUpdateTime = packet.Time;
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
        public EntityState State { get; set; } = EntityState.None;
        public EntityStats Stats { get; protected set; }
        public uint NetId { get; set; }

        private DateTime _lastUpdateMoveDirectionTime = DateTime.UtcNow;
        private DateTime _lastTeleportUpdateTime = DateTime.UtcNow;

        private DateTime _lastOverrideClientTeleportTime = DateTime.UtcNow;
        
        private float _currentOnSyncCooldown = 1f;
        public GameManager GameManager { get; protected set; }
    }
}
