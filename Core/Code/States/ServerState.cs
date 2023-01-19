using System;
using System.Collections.Generic;
using System.Linq;

using RegionDefender.Core.Code.Entity;
using RegionDefender.Core.Code.Entity.Core;
using RegionDefender.Core.Code.Enums;
using RegionDefender.Core.Code.Exceptions;
using RegionDefender.Core.Code.Networking;
using RegionDefender.Core.Code.Networking.Core;
using RegionDefender.Core.Code.Networking.Core.Entity;
using RegionDefender.Core.Code.States;

using Godot;

using LiteNetLib;

namespace RegionDefender.Core.Code.States
{
    public partial class ServerState : GameState
    {
        private const int MaxPlayerCount = 10;
        
        protected override void Load( )
        {
            base.Load( );

            _netManager.Start( 5223 );

            _netListener.NetworkReceiveEvent += OnNetReceived;
            _netListener.ConnectionRequestEvent += OnNetConnectionRequested;
            _netListener.PeerConnectedEvent += OnPeerConnected;
            _netListener.PeerDisconnectedEvent += OnPeerDisconnected;
            
            GameManager.Registry.Packets.GetPacketCached( PacketType.AuthMe ).PacketEvent += OnAuthMePacket;
        }
        protected override void Unload( )
        {
            _netListener.NetworkReceiveEvent -= OnNetReceived;
            _netListener.ConnectionRequestEvent -= OnNetConnectionRequested;
            _netListener.PeerConnectedEvent -= OnPeerConnected;
            _netListener.PeerDisconnectedEvent -= OnPeerDisconnected;
            
            GameManager.Registry.Packets.GetPacketCached( PacketType.AuthMe ).PacketEvent -= OnAuthMePacket;
            
            _netManager.Stop( );
            base.Unload( );
        }

        public override void _Process( double delta )
        {
            base._Process( delta );
            
            // Alright, so I couldn't figure out a "good" way to handle
            // the race condition where the server is ready before the map
            // and therefore couldn't do setup. So my solution was
            // to do a timer that calls the Setup function after 3 seconds.
            // This was done on 01/28/2023 so we'll see how well it holds up.
            if ( setupMapWaitTimer > 0f )
            {
                setupMapWaitTimer -= (float)delta;
            }
            else if(setupMapWaitTimer > -49f)
            {
                MapRoot.Setup( );
                setupMapWaitTimer = -50f;
            }
        }

        private void OnAuthMePacket( object source, GamePacketEventArgs e )
        {
            if ( e.Packet is not AuthMePacket packet )
                throw new PacketTypeException( );
            
            // TODO: Check the clients credentials.
            
            // Assume client passed for debug purposes...
            PlayerEntity playerEntity = SpawnEntity<PlayerEntity>( EntityType.Player, e.SourceNetId );
            _playerEntities.Add( playerEntity.NetId, playerEntity );
            
            playerEntity.Username = packet.Username;

            SendPacketReliable( new SetupClientPacket( )
            {
                ClientNetId = playerEntity.NetId,
            }, playerEntity );
            
            // Cache the peer since we grab it multiple times...
            NetPeer playerPeer = GetPeerFromEntity( playerEntity );
            
            // Tell everyone except this client to spawn a new PlayerEntity with this clients NetId.
            // This client needs to spawn a LocalPlayerEntity, not a PlayerEntity. So we have to send that separately
            SendGlobalPacketReliable( new SpawnEntityPacket(  )
            {
                EntityType = EntityType.Player,
                NetId = playerEntity.NetId,
            }, playerPeer);
            
            SendPacketReliable( new SpawnEntityPacket(  )
            {
                EntityType = EntityType.LocalPlayer,
                NetId = playerEntity.NetId,
            }, playerPeer);
            foreach (KeyValuePair<uint,PlayerEntity> pair in _playerEntities)
            {
                SendPacketReliable( new SpawnEntityPacket(  )
                {
                    EntityType = EntityType.Player,
                    NetId = pair.Key,
                }, playerPeer);
            }
            
            MapRoot.UpdateClient( playerEntity.NetId );

            playerEntity.ForceTeleportTo( new Vector3( 0f, 10f, 5f ), true );
            playerEntity.Revive(  );
            
            GD.Print( $"User joined with name of '{playerEntity.Username}'!" );
        }
        
        private void OnNetReceived( NetPeer peer, NetPacketReader reader, byte channel, DeliveryMethod deliveryMethod )
        {
            PacketType packetType = (PacketType)reader.GetByte( );

            uint sourceNetId = GetNetIdFromPeer(peer);
            
            GameManager.Registry.Packets.TriggerHandler( packetType, reader, sourceNetId );
        }
        private void OnNetConnectionRequested( ConnectionRequest request )
        {
            if ( _playerPeers.Count < MaxPlayerCount )
            {
                request.AcceptIfKey( NetworkKey );
                return;
            }
            request.Reject( );
        }
        private void OnPeerConnected( NetPeer peer )
        {
            uint clientNetId = GameManager.GenerateNetId( );
            _playerPeers.Add( peer, clientNetId );

            SendPacketReliable( new HelloPacket( ), clientNetId );
        }
        private void OnPeerDisconnected( NetPeer peer, DisconnectInfo disconnectInfo )
        {
            GD.Print( $"Player Disconnected." );
            IGameEntity netEnt = GetEntityFromPeer( peer );
            if ( netEnt == null )
                return;

            uint entNetId = netEnt.NetId;
            
            _playerEntities.Remove( netEnt.NetId );
            _playerPeers.Remove( peer );

            DestroyEntity( netEnt );
            
            SendGlobalPacketReliable( new DestroyEntityPacket(  )
            {
                NetId = entNetId,
            });
        }

        public IGameEntity GetEntityFromNetId( uint netId )
        {
            return _spawnedEntities[ netId ];
        }
        public IGameEntity GetEntityFromPeer( NetPeer peer )
        {
            return GetEntityFromNetId(_playerPeers[ peer ]);
        }
        public NetPeer GetPeerFromEntity( IGameEntity gameEntity )
        {
            if ( gameEntity == null )
                return null;
            
            return _playerPeers.First( x => x.Value == gameEntity.NetId ).Key;
        }
        public NetPeer GetPeerFromNetId( uint netId )
        {
            if ( netId == 0 )
                return null;

            return _playerPeers.First( x => x.Value == netId ).Key;
        }
        public uint GetNetIdFromPeer( NetPeer peer )
        {
            return _playerPeers[ peer ];
        }

        public void SendPacketReliable( GamePacket packet, uint netId )
        {
            SendPacketReliable( packet, GetPeerFromNetId( netId ) );
        }
        public void SendPacketReliable( GamePacket packet, IGameEntity gameEntity )
        {
            SendPacketReliable( packet, GetPeerFromEntity( gameEntity ) );
        }
        public void SendPacketReliable( GamePacket packet, NetPeer peer )
        {
            peer.Send( WritePacketSerial( packet ), DeliveryMethod.ReliableUnordered );
        }
        /// <summary>
        /// Sends given packet to ALL PlayerEntity in _playerEntities
        /// </summary>
        /// <param name="packet"></param>
        /// <param name="peerToSkip">Peer to not send message to. Defaults to none(NULL)</param>
        public void SendGlobalPacketReliable( GamePacket packet, NetPeer peerToSkip = null )
        {
            foreach (KeyValuePair<NetPeer,uint> pair in _playerPeers)
            {
                if ( pair.Key == peerToSkip )
                    continue;
                SendPacketReliable( packet, pair.Key );
            }
        }


        protected readonly Dictionary<uint, PlayerEntity> _playerEntities = new Dictionary<uint, PlayerEntity>( );
        protected readonly Dictionary<NetPeer, uint> _playerPeers = new Dictionary<NetPeer, uint>( );

        private float setupMapWaitTimer = 3f;
    }
}
