using System;

using LiteNetLib.Utils;

namespace RegionDefender.Core.Code.Networking.Core
{
    public class HeartbeatPacket : GamePacket
    {
        public ushort Validator { get; set; }
        public DateTime Time { get; set; }

        public override void Serialize( NetDataWriter writer )
        {
            writer.Put( Validator );
            writer.Put( Time );
        }
        public override void Deserialize( NetDataReader reader )
        {
            Validator = reader.GetUShort( );
            Time = reader.GetTime(  );
        }
    }
}
