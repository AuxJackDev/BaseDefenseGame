using System;
using System.Collections.Generic;

using RegionDefender.Core.Code.Entity;
using RegionDefender.Core.Code.Enums;

using Godot;

namespace RegionDefender.Core.Code.Registers
{
    public class EntityRegistry
    {
        public void Register<TEntity>( EntityType entityType, string resPath ) where TEntity : IGameEntity
        {
            if ( entityType == EntityType.Unknown )
                throw new Exception( "Unable to register entity with type Unknown!" );
            if ( _entEntires.ContainsKey( entityType ) )
                throw new Exception( $"Tried to EntityRegister twice with EntityType.{entityType}" );

            _resEntries.Add( entityType, resPath );
            _entEntires.Add( entityType, typeof(TEntity) );
        }
        public string GetEntityResPath( EntityType entityType )
        {
            if ( _resEntries.TryGetValue( entityType, out string result ) )
            {
                return result;
            }

            throw new Exception( $"Invlaid EntityType given." );
        }
        public EntityType GetEntityTypeFromEntity<TEntity>( ) where TEntity : Node3D
        {
            EntityType entType = EntityType.Unknown;
            foreach (KeyValuePair<EntityType,Type> pair in _entEntires)
            {
                if ( pair.Value == typeof(TEntity) )
                {
                    entType = pair.Key;
                    break;
                }
            }
            return entType;
        }
        public EntityType GetEntityType( IGameEntity gameEntity )
        {
            EntityType entityType = EntityType.Unknown;
            foreach (KeyValuePair<EntityType,Type> pair in _entEntires)
            {
                if ( pair.Value == gameEntity.GetType( ) )
                {
                    entityType = pair.Key;
                    break;
                }
            }

            return entityType;
        }

        readonly private Dictionary<EntityType, Type> _entEntires = new Dictionary<EntityType, Type>( );
        readonly private Dictionary<EntityType, string> _resEntries = new Dictionary<EntityType, string>( );
    }
}
