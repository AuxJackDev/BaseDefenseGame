using System;

using Godot;

using LiteNetLib.Utils;

namespace RegionDefender.Core.Code.Networking.Core.Entity
{
    public class EntityRotatePacket : GamePacket
    {
        public uint NetId { get; set; }
        public Vector3 Rotation { get; set; }
        public DateTime Time { get; set; }

        public override void Serialize( NetDataWriter writer )
        {
            writer.Put( NetId );
            writer.Put( Rotation );
            writer.Put( Time );
        }
        public override void Deserialize( NetDataReader reader )
        {
            NetId = reader.GetUInt( );
            Rotation = reader.GetVector3( );
            Time = reader.GetTime( );
        }
    }
}
