using System.Net;
using System.Net.Sockets;

using FirstContact.Core.Code.Enums;
using FirstContact.Core.Code.Exceptions;
using FirstContact.Core.Code.Networking;
using FirstContact.Core.Code.Networking.Core;
using FirstContact.Core.Code.Networking.Core.Entity;

using Godot;

using LiteNetLib;

namespace FirstContact.Core.Code.States
{
    public partial class ClientState : GameState
    {
        
        protected override void OnEnable( )
        {
            base.OnEnable( );
            _netManager.Start( );
            _netManager.Connect( "127.0.0.1", 5223, NetworkKey );
            
            //_netListener.EVENT
            _netListener.NetworkReceiveEvent += OnNetReceived;
            _netListener.PeerConnectedEvent += OnPeerConnected;
            _netListener.PeerDisconnectedEvent += OnPeerDisconnect;
            _netListener.NetworkErrorEvent += OnNetError;

            GameManager.Registry.Packets.GetPacketCached( PacketType.Hello ).PacketEvent += OnHelloPacket;
            GameManager.Registry.Packets.GetPacketCached( PacketType.SpawnEntity ).PacketEvent += OnSpawnEntityPacket;
        }
        
        private void OnSpawnEntityPacket( object source, GamePacketEventArgs e )
        {
            if ( e.Packet is not SpawnEntityPacket packet )
                throw new PacketTypeException( );

            SpawnEntity( packet.EntityType, packet.NetId );
        }
        private void OnHelloPacket( object source, GamePacketEventArgs e )
        {
            if ( e.Packet is not HelloPacket packet )
                throw new PacketTypeException( );
            
            // When the server says its ready(HELLO), try to authorize
            // using credentials
            SendPacketReliable( new AuthMePacket(  )
            {
                Username = "NULL",
                Token = "123456789",
            });
        }
        private void OnNetReceived( NetPeer peer, NetPacketReader reader, byte channel, DeliveryMethod deliveryMethod )
        {
            PacketType packetType = (PacketType)reader.GetByte( );
            GameManager.Registry.Packets.TriggerHandler( packetType, reader, 0 );
        }
        private void OnPeerConnected( NetPeer peer )
        {
            _serverPeer = peer;

            GD.Print( "Connected to server." );
        }
        private void OnPeerDisconnect( NetPeer peer, DisconnectInfo disconnectInfo )
        {
            GD.Print( "Lost connection to server." );
        }
        private void OnNetError( IPEndPoint endpoint, SocketError socketError )
        {
            GD.Print( $"SocketError.{socketError}" );
        }

        public void SendPacketReliable( GamePacket packet )
        {
            _serverPeer?.Send( WritePacketSerial( packet ), DeliveryMethod.ReliableUnordered );
        }

        protected override void OnDisable( )
        {
            _netManager.Stop( );
            base.OnDisable( );
        }

        private NetPeer _serverPeer;
    }
}
