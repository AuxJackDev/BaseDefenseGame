using System;

using LiteNetLib.Utils;

namespace FirstContact.Core.Code.Networking
{
    public partial class SimpleGamePacket : GamePacket
    {
        public override void TriggerHandler( NetDataReader reader, uint srcNetId )
        {
            Deserialize( reader );
            Event?.Invoke( this, new GamePacketEventArgs( this, srcNetId ) );
        }

        public event OnPacketEvent Event;
        
        public override void Serialize( NetDataWriter writer )
        {
            throw new NotImplementedException( );
        }
        public override void Deserialize( NetDataReader reader )
        {
            throw new NotImplementedException( );
        }
    }
}
