using LiteNetLib.Utils;

namespace FirstContact.Core.Code.Networking.Core
{
    public class SetupClientPacket : SimpleGamePacket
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
