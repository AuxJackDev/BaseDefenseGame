using Godot;

using LiteNetLib;

using RegionDefender.Core.Code.Enums.EntityStatus;
using RegionDefender.Core.Code.Networking.Core.Entity;
using RegionDefender.Core.Code.Networking.Core.UI;
using RegionDefender.Core.Code.States;

namespace RegionDefender.Core.Code.Entity.Core
{
    public partial class PlayerEntity : BasicEntity
    {
        public override void _Process( double delta )
        {
            base._Process( delta );

            if ( !GameManager.IsServer )
                return;
            
            if ( !Stats.Dead && GlobalPosition.y <= -10f )
            {
                Kill( );
            }
            if ( Stats.Dead && respawnTime > 0 )
            {
                respawnTime -= (float)delta;
                if ( respawnTime <= 0 )
                {
                    Revive(  );
                }
            }
        }

        /// <summary>
        /// Call after "killing" this entity to revive it OR after its first spawn to set it up
        /// </summary>
        public void Revive( )
        {
            Stats.Dead = false;
            Vector3 spawnPos = new Vector3( 0, 10f, 10f );
            ForceTeleportTo( spawnPos, true );

            
            if ( !GameManager.IsServer )
                return;
            ServerState serverState = (ServerState)GameManager.GameState;

            State &= ~ EntityState.Frozen;
            
            serverState.SendPacketReliable( new EntityStatePacket(  )
            {
                NetId = NetId,
                State = State,
            }, NetId);
            
            ShowNotification( "REVIVAL!" );
        }
        public void Kill( )
        {
            respawnTime = MaxRespawnTime;
            Stats.Dead = true;
            ShowNotification( "You died." );
            
            if ( !GameManager.IsServer )
                return;
            ServerState serverState = (ServerState)GameManager.GameState;

            State |= EntityState.Frozen;
            
            serverState.SendPacketReliable( new EntityStatePacket(  )
            {
                NetId = NetId,
                State = State,
            }, NetId);
        }

        public void ShowNotification( string msg )
        {
            if ( !GameManager.IsServer )
                return;
            ServerState serverState = (ServerState)GameManager.GameState;
            
            serverState.SendPacketReliable( new NotificationPacket( )
            {
                Message = msg,
            }, NetId );
        }
        
        private float respawnTime = 0f;
        private const float MaxRespawnTime = 5f;
        
        public string Username { get; set; } = "NULL";
    }
}
