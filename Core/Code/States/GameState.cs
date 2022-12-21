using System;
using System.Collections.Generic;

using FirstContact.Core.Code.Autoloads;
using FirstContact.Core.Code.Common;
using FirstContact.Core.Code.Entity;
using FirstContact.Core.Code.Entity.Core;
using FirstContact.Core.Code.Enums;
using FirstContact.Core.Code.Networking;

using Godot;

using LiteNetLib;
using LiteNetLib.Utils;

namespace FirstContact.Core.Code.States
{
    public abstract partial class GameState : NodeLoadable
    {
        
        protected override void OnEnable( )
        {
            base.OnEnable( );
            GameManager = GetNode<GameManager>( "/root/GameManager" );

            _netManager = new NetManager( _netListener )
            {
                IPv6Mode = IPv6Mode.Disabled,
            };
        }

        protected override void OnDisable( )
        {
            foreach (KeyValuePair<uint,Node> pair in _spawnedNodes)
            {
                RemoveChild( pair.Value );
                pair.Value.Free(  );
            }
            base.OnDisable( );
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
        

        public GameManager GameManager { get; protected set; }
        
        protected readonly Dictionary<uint, Node> _spawnedNodes = new Dictionary<uint, Node>( );
        protected readonly Dictionary<uint, IGameEntity> _spawnedEntities = new Dictionary<uint, IGameEntity>( );

        protected const string NetworkKey = "FCNetKey";

        readonly private NetDataWriter _netWriterCached = new NetDataWriter( );
        protected readonly EventBasedNetListener _netListener = new EventBasedNetListener( );
        protected NetManager _netManager;
    }
}
