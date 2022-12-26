using System;

namespace RegionDefender.Core.Code.Networking
{
    public class GamePacketEventArgs : EventArgs
    {
        public GamePacketEventArgs( GamePacket packet, uint sourceNetId )
        {
            Packet = packet;
            SourceNetId = sourceNetId;
        }
        
        public GamePacket Packet { get; set; }
        public uint SourceNetId { get; set; }
    }
}
