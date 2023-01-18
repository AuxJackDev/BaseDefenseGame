using LiteNetLib.Utils;

namespace RegionDefender.Core.Code.Networking.Core.UI
{
    public class NotificationPacket : GamePacket
    {
        public string Message { get; set; }

        public override void Serialize( NetDataWriter writer )
        {
            writer.Put( Message );
        }
        public override void Deserialize( NetDataReader reader )
        {
            Message = reader.GetString( );
        }
    }
}
