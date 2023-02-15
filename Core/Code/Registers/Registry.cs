using System.Collections.Generic;

using RegionDefender.Core.Code.Registers;

namespace RegionDefender.Core.Code.Registers
{
    public class Registry
    {
        public PacketRegistry Packets { get; } = new PacketRegistry( );
        public EntityRegistry Entities { get; } = new EntityRegistry( );
        public SceneRegistry Scenes { get; } = new SceneRegistry( );

        public readonly static Dictionary<string, string> ScenePathTable = new Dictionary<string, string>( )
        {
            { "border_wall", "res://Core/Scenes/Maps/Core/GameBorderWall.tscn" },
            { "local_player_entity", "res://Core/Scenes/Entity/Core/LocalPlayerEntity.tscn" },
            { "player_entity", "res://Core/Scenes/Entity/Core/PlayerEntity.tscn" },
        };
    }
}
