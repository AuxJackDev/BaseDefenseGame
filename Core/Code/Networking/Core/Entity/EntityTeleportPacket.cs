using System;

using Godot;

using LiteNetLib.Utils;

namespace RegionDefender.Core.Code.Networking.Core.Entity
{
    public class EntityTeleportPacket : GamePacket
    {
        public uint NetId { get; set; }
        public Vector3 Position { get; set; }
        public Vector3 Velocity { get; set; } = Vector3.Zero;
        public DateTime Time { get; set; }

        public override void Serialize( NetDataWriter writer )
        {
            writer.Put( NetId );
            writer.Put( Position );
            writer.Put( Velocity );
            writer.Put( Time );
        }
        public override void Deserialize( NetDataReader reader )
        {
            NetId = reader.GetUInt( );
            Position = reader.GetVector3( );
            Velocity = reader.GetVector3( );
            Time = reader.GetTime( );
        }
    }
}
