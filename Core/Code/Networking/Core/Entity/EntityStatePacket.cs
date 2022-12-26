using RegionDefender.Core.Code.Enums.EntityStatus;

using LiteNetLib.Utils;

namespace RegionDefender.Core.Code.Networking.Core.Entity
{
    public class EntityStatePacket : GamePacket
    {
        public uint NetId { get; set; } = 0;
        public EntityState State { get; set; } = EntityState.None;

        public override void Serialize( NetDataWriter writer )
        {
            writer.Put( NetId );
            writer.Put( (byte)State );
        }
        public override void Deserialize( NetDataReader reader )
        {
            NetId = reader.GetUInt( );
            State = (EntityState)reader.GetByte( );
        }
    }
}
