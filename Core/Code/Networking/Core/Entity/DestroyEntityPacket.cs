using System;

using LiteNetLib.Utils;

namespace RegionDefender.Core.Code.Networking.Core.Entity
{
    public class DestroyEntityPacket : GamePacket
    {
        public uint NetId { get; set; }

        public override void Serialize( NetDataWriter writer )
        {
            writer.Put( NetId );
        }
        public override void Deserialize( NetDataReader reader )
        {
            NetId = reader.GetUInt( );
        }
    }
}
