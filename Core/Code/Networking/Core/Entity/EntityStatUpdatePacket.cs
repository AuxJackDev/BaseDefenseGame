using LiteNetLib.Utils;

using RegionDefender.Core.Code.Enums.EntityStatus;

namespace RegionDefender.Core.Code.Networking.Core.Entity
{
    public class EntityStatUpdatePacket : GamePacket
    {
        public uint NetId { get; set; } = 0;
        public EntityStatType StatType { get; set; } = EntityStatType.HEALTH;
        public bool IsCurrentValue { get; set; } = true;
        public float Value { get; set; } = 0.7f;

        public override void Serialize( NetDataWriter writer )
        {
            writer.Put( NetId );
            writer.Put( (byte)StatType );
            writer.Put( IsCurrentValue );
            writer.Put( Value );
        }
        public override void Deserialize( NetDataReader reader )
        {
            NetId = reader.GetUInt( );
            StatType = (EntityStatType)reader.GetByte( );
            IsCurrentValue = reader.GetBool( );
            Value = reader.GetFloat( );
        }
    }
}
