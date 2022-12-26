using LiteNetLib.Utils;

namespace RegionDefender.Core.Code.Networking.Core
{
    public class SetupClientPacket : GamePacket
    {
        public uint ClientNetId { get; set; }
        public override void Serialize( NetDataWriter writer )
        {
            writer.Put( ClientNetId );
        }
        public override void Deserialize( NetDataReader reader )
        {
            ClientNetId = reader.GetUInt( );
        }
    }
}
