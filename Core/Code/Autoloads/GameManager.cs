using FirstContact.Core.Code.Common;
using FirstContact.Core.Code.Enums;
using FirstContact.Core.Code.Networking.Core;
using FirstContact.Core.Code.Networking.Core.Entity;
using FirstContact.Core.Code.Registers;
using FirstContact.Core.Code.States;

using Godot;

namespace FirstContact.Core.Code.Autoloads
{
    public partial class GameManager : NodeLoadable
    {
        private void RegisterDefaults( )
        {
            Registry.Packets.Register<HelloPacket>( PacketType.Hello );
            Registry.Packets.Register<AuthMePacket>( PacketType.AuthMe );
            Registry.Packets.Register<HeartbeatPacket>( PacketType.Heartbeat );
            Registry.Packets.Register<SetupClientPacket>( PacketType.SetupClient );
            
            // Entity
            Registry.Packets.Register<SpawnEntityPacket>( PacketType.SpawnEntity );
            Registry.Packets.Register<DestroyEntityPacket>( PacketType.DestroyEntity );
        }
        
        protected override void OnEnable( )
        {
            base.OnEnable( );
            if ( OS.HasFeature( "server" ) )
            {
                IsServer = true;
            }
            RegisterDefaults(  );

            if ( IsServer )
            {
                GameState = new ServerState( );
            }
            else
            {
                GameState = new ClientState( );
            }
            
        }
        protected override void OnDisable( )
        {
            
            base.OnDisable( );
        }

        public void DebugLog( string msg )
        {
            
        }

        /// <summary>
        /// Generates a random NetId with 0 reserved as null, and 1 reserved as server
        /// </summary>
        /// <returns></returns>
        public uint GenerateNetId( )
        {
            return ( GD.Randi( ) % ( uint.MaxValue - 2 ) ) + 2;
        }

        public Registry Registry { get; } = new Registry( );

        public bool IsServer { get; protected set; } = false;
        
        public GameState GameState { get; protected set; }
    }
}
