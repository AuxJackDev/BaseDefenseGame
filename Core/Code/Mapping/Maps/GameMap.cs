using System.Collections.Generic;

using RegionDefender.Core.Code.Autoloads;
using RegionDefender.Core.Code.Common;
using RegionDefender.Core.Code.Entity.Core;
using RegionDefender.Core.Code.Enums;
using RegionDefender.Core.Code.Exceptions;
using RegionDefender.Core.Code.Networking;
using RegionDefender.Core.Code.Networking.Core.Mapping;
using RegionDefender.Core.Code.Networking.Core.UI;
using RegionDefender.Core.Code.States;

namespace RegionDefender.Core.Code.Mapping.Maps
{
    public partial class GameMap : NodeLoadable
    {
        protected override void Load( )
        {
            GameManager = GetNode<GameManager>( "/root/GameManager" );
            if ( !GameManager.IsServer )
            {
                GameManager.Registry.Packets.GetPacketCached( PacketType.BorderStatus ).PacketEvent += OnBorderStatusPacket;
            }
        }
        protected override void Unload( )
        {
            if ( !GameManager.IsServer )
            {
                GameManager.Registry.Packets.GetPacketCached( PacketType.BorderStatus ).PacketEvent -= OnBorderStatusPacket;
            }
        }

        public virtual void Setup( )
        {
            SetBorderActive( true );
        }
        
        public virtual void UpdateClient( uint netId )
        {
            if ( !GameManager.IsServer )
                return;

            ServerState serverState = (ServerState)GameManager.GameState;
            
            // Map State Stuff
            serverState.SendPacketReliable( new BorderStatusPacket(  )
            {
                Enabled = BorderActive,
            }, netId);
        }
        public virtual void SetBorderActive( bool isActive = true )
        {
            BorderActive = isActive;
            if ( GameManager.IsServer )
            {
                ServerState serverState = (ServerState)GameManager.GameState;
                serverState.SetBorderActive( isActive );
                
                serverState.SendGlobalPacketReliable( new BorderStatusPacket(  )
                {
                    Enabled = isActive,
                });
                serverState.SendGlobalPacketReliable( new NotificationPacket(  )
                {
                    Message = $"Border { (isActive ? "ENABLED" : "DISABLED") }",
                });
            }
            else
            {
                ClientState clientState = (ClientState)GameManager.GameState;
                clientState.SetBorderActive( isActive );
            }
        }
        
        private void OnBorderStatusPacket( object source, GamePacketEventArgs e )
        {
            if ( e.Packet is not BorderStatusPacket packet )
                throw new PacketTypeException( );

            SetBorderActive( packet.Enabled );
        }

        protected GameManager GameManager { get; private set; }

        public bool BorderActive { get; private set; } = false;
    }
}
