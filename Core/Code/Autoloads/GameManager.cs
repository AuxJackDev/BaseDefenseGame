using System.IO;

using RegionDefender.Core.Code.Common;
using RegionDefender.Core.Code.Data;
using RegionDefender.Core.Code.Entity.Core;
using RegionDefender.Core.Code.Enums;
using RegionDefender.Core.Code.Networking.Core;
using RegionDefender.Core.Code.Networking.Core.Entity;
using RegionDefender.Core.Code.Registers;
using RegionDefender.Core.Code.States;

using Godot;

using Newtonsoft.Json;

using RegionDefender.Core.Code.Networking.Core.Mapping;
using RegionDefender.Core.Code.Networking.Core.UI;

using GameState = RegionDefender.Core.Code.States.GameState;
using LocalPlayerEntity = RegionDefender.Core.Code.Entity.Core.LocalPlayerEntity;

namespace RegionDefender.Core.Code.Autoloads
{
    public partial class GameManager : NodeLoadable
    {
        private const string ConfigFileName = "UserConfig.json";
        
        /// <summary>
        /// Register the common(server & client) registry entries
        /// </summary>
        private void RegisterDefaults( )
        {
            // ---- PACKETS ----
            Registry.Packets.Register<HelloPacket>( PacketType.Hello );
            Registry.Packets.Register<AuthMePacket>( PacketType.AuthMe );
            Registry.Packets.Register<HeartbeatPacket>( PacketType.Heartbeat );
            Registry.Packets.Register<SetupClientPacket>( PacketType.SetupClient );
            Registry.Packets.Register<DisconnectPacket>( PacketType.Disconnect );
            
            // Entity Related Packets
            Registry.Packets.Register<SpawnEntityPacket>( PacketType.SpawnEntity );
            Registry.Packets.Register<DestroyEntityPacket>( PacketType.DestroyEntity );
            Registry.Packets.Register<EntityMoveDirectionPacket>( PacketType.EntityMoveDirection );
            Registry.Packets.Register<EntityTeleportPacket>( PacketType.EntityTeleport );
            Registry.Packets.Register<EntityRotatePacket>( PacketType.EntityRotate );
            Registry.Packets.Register<EntityStatePacket>( PacketType.EntityState );
            
            // MAPPING Related Packets
            Registry.Packets.Register<BorderStatusPacket>( PacketType.BorderStatus );
            
            // UI Related Packets
            Registry.Packets.Register<NotificationPacket>( PacketType.Notification );
            


            // ---- SCENES ----
            Registry.Scenes.Register( Registry.ScenePathTable["border_wall"] );
            
            // ---- ENTITIES ----
            // Local Player
            Registry.Scenes.Register( Registry.ScenePathTable["local_player_entity"] );
            Registry.Entities.Register<LocalPlayerEntity>( EntityType.LocalPlayer, Registry.ScenePathTable["local_player_entity"] );
            
            // Player
            Registry.Scenes.Register( Registry.ScenePathTable["player_entity"] );
            Registry.Entities.Register<PlayerEntity>( EntityType.Player, Registry.ScenePathTable["player_entity"]);
        }
        
        /// <summary>
        /// Called when this node is loaded by the engine
        /// </summary>
        protected override void Load( )
        {
            base.Load( );
            if ( OS.HasFeature( "server" ) )
            {
                IsServer = true;
            }
            // The following line is to force the game into server mode
            // for testing in the editor
            //IsServer = true;
            
            RegisterDefaults(  );

            LoadConfigData( );
            UserConfig.Username = UserConfig.Username;
            SaveConfigData( UserConfig );
            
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
                GotoScene( ClientMainMenuScenePath, false );
            }
            
        }
        /// <summary>
        /// Saves the given UserConfigData to the preset ConfigFileName and sets the cached UserConfig to it.
        /// </summary>
        public void SaveConfigData( UserConfigData config )
        {
            using StreamWriter sw = new StreamWriter( $"./{ConfigFileName}" );
            using JsonTextWriter tw = new JsonTextWriter( sw );
            tw.Formatting = Formatting.Indented;
            _jsonSerializer.Serialize( tw, config );
            tw.Flush(  );
            
            UserConfig = config;
        }
        /// <summary>
        /// Loads config data if it can (exists and is valid data) into UserConfig value
        /// </summary>
        private void LoadConfigData( )
        {
            if ( File.Exists( $"./{ConfigFileName}" ) )
            {
                using StreamReader sr = new StreamReader( $"./{ConfigFileName}" );
                using JsonTextReader tr = new JsonTextReader( sr );
                UserConfig = _jsonSerializer.Deserialize<UserConfigData>( tr ) ?? new UserConfigData( );
            }
        }
        /// <summary>
        /// Called when this node is removed by the engine
        /// </summary>
        protected override void Unload( )
        {
            
            base.Unload( );
        }
        /// <summary>
        /// Calls GotoScene as deferred via the DeferredGotoScene() method
        /// </summary>
        public void GotoScene( string fullPath, bool isEnvChange = false )
        {
            CallDeferred( nameof(DeferredGotoScene), fullPath, isEnvChange );
        }
        /// <summary>
        /// Changes the scene to the given scene path. If isEnvChange then set our GameState node reference. If not, clear it.
        /// </summary>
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
            else
            {
                GameState = null;
            }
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
        private JsonSerializer _jsonSerializer = new JsonSerializer( );
        
        public Registry Registry { get; } = new Registry( );

        public bool IsServer { get; protected set; } = false;
        
        public GameState GameState { get; protected set; }

        public UserConfigData UserConfig { get; protected set; } = new UserConfigData( );

        public const string ServerEnvScenePath = "res://Core/Scenes/Server_Environment.tscn";
        public const string ClientEnvScenePath = "res://Core/Scenes/Client_Environment.scn";
        public const string ClientMainMenuScenePath = "res://Core/Scenes/UI/MainMenuUI/Client_MainMenu.tscn";
    }
}
