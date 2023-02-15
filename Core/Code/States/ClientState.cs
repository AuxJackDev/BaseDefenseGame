using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;

using RegionDefender.Core.Code.Enums;
using RegionDefender.Core.Code.Exceptions;
using RegionDefender.Core.Code.Networking;
using RegionDefender.Core.Code.Networking.Core;
using RegionDefender.Core.Code.Networking.Core.Entity;

using Godot;

using LiteNetLib;

using RegionDefender.Core.Code.Networking.Core.UI;

namespace RegionDefender.Core.Code.States
{
    public partial class ClientState : RegionDefender.Core.Code.States.GameState
    {
        protected override void Load( )
        {
            base.Load( );
            _netManager.Start( );
            _netManager.Connect( "venomcode.dev", 8778, NetworkKey );
            
            //_netListener.EVENT
            _netListener.NetworkReceiveEvent += OnNetReceived;
            _netListener.PeerConnectedEvent += OnPeerConnected;
            _netListener.PeerDisconnectedEvent += OnPeerDisconnect;
            _netListener.NetworkErrorEvent += OnNetError;

            GameManager.Registry.Packets.GetPacketCached( PacketType.Hello ).PacketEvent += OnHelloPacket;
            GameManager.Registry.Packets.GetPacketCached( PacketType.SpawnEntity ).PacketEvent += OnSpawnEntityPacket;
            GameManager.Registry.Packets.GetPacketCached( PacketType.Notification ).PacketEvent += OnNotificationPacket;

            NotificationsLabelNode = GetNode<Label>( "%NotificationsLabel" );
            NotificationsLabelNode.Text = "";
        }
        protected override void Unload( )
        {
            _netListener.NetworkReceiveEvent -= OnNetReceived;
            _netListener.PeerConnectedEvent -= OnPeerConnected;
            _netListener.PeerDisconnectedEvent -= OnPeerDisconnect;
            _netListener.NetworkErrorEvent -= OnNetError;

            GameManager.Registry.Packets.GetPacketCached( PacketType.Hello ).PacketEvent -= OnHelloPacket;
            GameManager.Registry.Packets.GetPacketCached( PacketType.SpawnEntity ).PacketEvent -= OnSpawnEntityPacket;
            GameManager.Registry.Packets.GetPacketCached( PacketType.Notification ).PacketEvent -= OnNotificationPacket;
            
            _netManager.Stop( );
            base.Unload( );
        }

        public override void _Process( double delta )
        {
            base._Process( delta );

            string buff = "";
            List<NotificationEntry> tmpList = new List<NotificationEntry>( );
            foreach (NotificationEntry entry in _notificationsList)
            {
                entry.SecondsRemaining -= (float)delta;
                if ( entry.SecondsRemaining > 0 )
                {
                    tmpList.Add( entry );
                    buff += $"{entry.Text}\n";
                }
            }
            NotificationsLabelNode.Text = buff;
        }

        private void OnNotificationPacket( object source, GamePacketEventArgs e )
        {
            if( e.Packet is not NotificationPacket packet )
                throw new PacketTypeException(  );

            AddNotification( packet.Message );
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

            string usrName = GameManager.UserConfig.Username;
            
            // When the server says its ready(HELLO), try to authorize
            // using credentials
            SendPacketReliable( new AuthMePacket(  )
            {
                Username = usrName,
                Token = "NULL",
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


        public override void AddNotification( string text )
        {
            _notificationsList.Add( new NotificationEntry(  )
            {
                Text = text,
            });
        }

        public Label NotificationsLabelNode { get; protected set; }

        private List<NotificationEntry> _notificationsList = new List<NotificationEntry>( );

        private NetPeer _serverPeer;

        private class NotificationEntry
        {
            public string Text { get; set; } = "NULL";
            public float SecondsRemaining { get; set; } = 4f;
        }
    }
}
