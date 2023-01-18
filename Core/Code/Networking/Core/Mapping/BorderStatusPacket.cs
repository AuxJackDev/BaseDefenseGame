using LiteNetLib.Utils;

namespace RegionDefender.Core.Code.Networking.Core.Mapping
{
    public class BorderStatusPacket : GamePacket
    {
        public bool Enabled { get; set; } = true;

        public override void Serialize( NetDataWriter writer )
        {
            writer.Put( Enabled );
        }
        public override void Deserialize( NetDataReader reader )
        {
            Enabled = reader.GetBool( );
        }
    }
}
