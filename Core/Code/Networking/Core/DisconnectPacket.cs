using LiteNetLib.Utils;

namespace RegionDefender.Core.Code.Networking.Core
{
    public class DisconnectPacket : GamePacket
    {
        public string Reason { get; set; }

        public override void Serialize( NetDataWriter writer )
        {
            writer.Put( Reason );
        }
        public override void Deserialize( NetDataReader reader )
        {
            Reason = reader.GetString( );
        }
    }
}
