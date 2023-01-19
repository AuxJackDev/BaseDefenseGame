using System;
using System.Collections.Generic;

using RegionDefender.Core.Code.Common;
using RegionDefender.Core.Code.Entity;
using RegionDefender.Core.Code.Enums;
using RegionDefender.Core.Code.Networking;

using Godot;

using LiteNetLib;
using LiteNetLib.Utils;

using RegionDefender.Core.Code.Mapping.Maps;
using RegionDefender.Core.Code.Registers;

using GameManager = RegionDefender.Core.Code.Autoloads.GameManager;

namespace RegionDefender.Core.Code.States
{
    public abstract partial class GameState : NodeLoadable
    {
        
        protected override void PreLoad( )
        {
            GameManager = GetNode<GameManager>( "/root/GameManager" );
        }
        protected override void Load( )
        {
            _netManager = new NetManager( _netListener )
            {
                IPv6Mode = IPv6Mode.Disabled,
            };
            
            MapRoot = GetParent(  ).GetNode<GameMap>( "Map" );
            SetBorderActive( true );
        }

        protected override void Unload( )
        {
            foreach (KeyValuePair<uint,Node> pair in _spawnedNodes)
            {
                RemoveChild( pair.Value );
                pair.Value.Free(  );
            }
            base.Unload( );
        }

        public override void _Process( double delta )
        {
            base._Process( delta );
            _netManager.PollEvents(  );
        }

        protected NetDataWriter WritePacketSerial( GamePacket packet )
        {
            _netWriterCached.Reset( );
            _netWriterCached.Put( (byte)GameManager.Registry.Packets.GetPacketType( packet ) );
            packet.Serialize( _netWriterCached );
            return _netWriterCached;
        }

        /// <summary>
        /// Spawns a entity in the game-world. If no `presetNetId` is given, a random one is assigned
        /// </summary>
        /// <param name="entityType"></param>
        /// <param name="presetNetId"></param>
        /// <returns></returns>
        protected IGameEntity SpawnEntity( EntityType entityType, uint presetNetId = 0 )
        {
            uint spawnedNetId = presetNetId;

            if ( spawnedNetId == 0 )
                spawnedNetId = GameManager.GenerateNetId( );

            while ( _spawnedEntities.ContainsKey( spawnedNetId ) )
            {
                spawnedNetId = GameManager.GenerateNetId( );
            }

            string resPath = GameManager.Registry.Entities.GetEntityResPath( entityType );

            if ( string.IsNullOrEmpty( resPath ) )
                throw new Exception( $"Invalid resPath of '{resPath}' was given." );

            Node spawnedNode = GameManager.Registry.Scenes.GetInstance<Node>( resPath );

            if ( spawnedNode == null )
                throw new Exception( "Null spawnedNode!" );
            
            if ( spawnedNode is not IGameEntity gameEntity )
                throw new Exception( $"Spawned EntityType.{entityType.ToString()} doesnt inherit IGameEntity!" );

            gameEntity.NetId = spawnedNetId;

            _spawnedEntities.Add( spawnedNetId, gameEntity );

            AddChild( spawnedNode );

            return gameEntity;
        }
        protected TEntity SpawnEntity<TEntity>( EntityType entityType, uint presetNetId = 0 ) where TEntity : IGameEntity
        {
            return (TEntity)SpawnEntity( entityType, presetNetId );
        }
        public void DestroyEntity( IGameEntity gameEntity )
        {
            _spawnedEntities.Remove( gameEntity.NetId );
            Node tarNode = (Node)gameEntity;
            RemoveChild( tarNode );
            tarNode.QueueFree(  );
        }

        public void SetBorderActive( bool isActive )
        {
            if ( _borderSocketNode != null )
            {
                MapRoot.RemoveChild( _borderSocketNode );
                _borderSocketNode = null;
            }
            if ( isActive )
            {
                _borderSocketNode = GameManager.Registry.Scenes.GetInstance<Node3D>( Registry.ScenePathTable[ "border_wall" ] );
                MapRoot.AddChild( _borderSocketNode );
            }
        }

        public virtual void AddNotification( string text )
        {
            
        }
        

        public GameManager GameManager { get; protected set; }
        
        protected readonly Dictionary<uint, Node> _spawnedNodes = new Dictionary<uint, Node>( );
        protected readonly Dictionary<uint, IGameEntity> _spawnedEntities = new Dictionary<uint, IGameEntity>( );

        protected const string NetworkKey = "FCNetKey";

        private Node3D _borderSocketNode;
        public GameMap MapRoot { get; protected set; }

        readonly private NetDataWriter _netWriterCached = new NetDataWriter( );
        protected readonly EventBasedNetListener _netListener = new EventBasedNetListener( );
        protected NetManager _netManager;
    }
}
