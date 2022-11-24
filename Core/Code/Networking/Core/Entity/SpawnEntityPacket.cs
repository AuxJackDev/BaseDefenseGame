using System;

using FirstContact.Core.Code.Enums;

using LiteNetLib.Utils;

namespace FirstContact.Core.Code.Networking.Core.Entity
{
    public class SpawnEntityPacket : SimpleGamePacket
    {
        public uint NetId { get; set; }
        public EntityType EntityType { get; set; }

        public override void Serialize( NetDataWriter writer )
        {
            writer.Put( NetId );
            writer.Put( (byte)EntityType );
        }
        public override void Deserialize( NetDataReader reader )
        {
            NetId = reader.GetUInt( );
            EntityType = (EntityType)reader.GetByte( );
        }
    }
}
