using System;

using RegionDefender.Core.Code.Enums.EntityStatus;

using LiteNetLib.Utils;

namespace RegionDefender.Core.Code.Networking.Core.Entity
{
    public class EntityMoveDirectionPacket : GamePacket
    {
        public uint NetId { get; set; }
        public EntityMoveDirection MoveDirection { get; set; }
        public DateTime Time { get; set; }

        public override void Serialize( NetDataWriter writer )
        {
            writer.Put( NetId );
            writer.Put( (byte)MoveDirection );
            writer.Put( Time );
        }
        public override void Deserialize( NetDataReader reader )
        {
            NetId = reader.GetUInt( );
            MoveDirection = (EntityMoveDirection)reader.GetByte( );
            Time = reader.GetTime( );
        }
    }
}
