using FirstContact.Core.Code.Common;
using FirstContact.Core.Code.Entity.Core;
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
            // ---- PACKETS ----
            Registry.Packets.Register<HelloPacket>( PacketType.Hello );
            Registry.Packets.Register<AuthMePacket>( PacketType.AuthMe );
            Registry.Packets.Register<HeartbeatPacket>( PacketType.Heartbeat );
            Registry.Packets.Register<SetupClientPacket>( PacketType.SetupClient );
            
            // Entity Related Packets
            Registry.Packets.Register<SpawnEntityPacket>( PacketType.SpawnEntity );
            Registry.Packets.Register<DestroyEntityPacket>( PacketType.DestroyEntity );
            Registry.Packets.Register<EntityMoveDirectionPacket>( PacketType.EntityMoveDirection );
            Registry.Packets.Register<EntityTeleportPacket>( PacketType.EntityTeleport );
            Registry.Packets.Register<EntityRotatePacket>( PacketType.EntityRotate );
            Registry.Packets.Register<EntityStatePacket>( PacketType.EntityState );
            
            
            // ---- ENTITIES ----
            // Local Player
            Registry.Scenes.Register( "res://Core/Scenes/Entity/Core/LocalPlayerEntity.tscn" );
            Registry.Entities.Register<LocalPlayerEntity>( EntityType.LocalPlayer,"res://Core/Scenes/Entity/Core/LocalPlayerEntity.tscn"  );
            
            // Player
            Registry.Scenes.Register( "res://Core/Scenes/Entity/Core/PlayerEntity.tscn" );
            Registry.Entities.Register<PlayerEntity>( EntityType.Player, "res://Core/Scenes/Entity/Core/PlayerEntity.tscn" );
        }
        
        protected override void OnEnable( )
        {
            base.OnEnable( );
            if ( OS.HasFeature( "server" ) )
            {
                IsServer = true;
            }
            RegisterDefaults(  );
            
            Viewport root = GetTree( ).Root;
            _currentSceneRoot = root.GetChild( root.GetChildCount( ) - 1 );

            if ( !_currentSceneRoot.Name.ToString( ).Equals( "Splash_Environment" ) )
            {
                return;
            }
            
            if ( IsServer )
            {
                GotoScene( ServerEnvScenePath, true );
            }
            else
            {
                GotoScene( ClientEnvScenePath, true );
            }
            
        }
        protected override void OnDisable( )
        {
            
            base.OnDisable( );
        }

        protected void GotoScene( string fullPath, bool isEnvChange = false )
        {
            CallDeferred( nameof(DeferredGotoScene), fullPath, isEnvChange );
        }
        private void DeferredGotoScene( string fullPath, bool isEnvChange = false )
        {
            // It is now safe to remove the current scene
            _currentSceneRoot.Free();

            // Load a new scene.
            PackedScene nextScene = (PackedScene)GD.Load(fullPath);

            // Instance the new scene.
            _currentSceneRoot = nextScene.Instantiate();

            // Add it to the active scene, as child of root.
            GetTree().Root.AddChild(_currentSceneRoot);

            // Optionally, to make it compatible with the SceneTree.change_scene_to_file() API.
            GetTree().CurrentScene = _currentSceneRoot;

            if ( isEnvChange )
            {
                GameState = _currentSceneRoot.GetNode<GameState>( "GameState" );
            }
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

        private Node _currentSceneRoot;
        
        public Registry Registry { get; } = new Registry( );

        public bool IsServer { get; protected set; } = false;
        
        public GameState GameState { get; protected set; }

        readonly private string ServerEnvScenePath = "res://Core/Scenes/Server_Environment.tscn";
        readonly private string ClientEnvScenePath = "res://Core/Scenes/Client_Environment.scn";
    }
}
