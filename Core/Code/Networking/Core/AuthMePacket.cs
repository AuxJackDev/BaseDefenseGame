using LiteNetLib.Utils;

namespace FirstContact.Core.Code.Networking.Core
{
    public class AuthMePacket : SimpleGamePacket
    {
        public string Username { get; set; }
        public string Token { get; set; }

        public override void Serialize( NetDataWriter writer )
        {
            writer.Put( Username );
            writer.Put( Token );
        }
        public override void Deserialize( NetDataReader reader )
        {
            Username = reader.GetString( );
            Token = reader.GetString( );
        }
    }
}
