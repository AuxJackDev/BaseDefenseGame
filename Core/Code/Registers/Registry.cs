using RegionDefender.Core.Code.Registers;

namespace RegionDefender.Core.Code.Registers
{
    public class Registry
    {
        public PacketRegistry Packets { get; } = new PacketRegistry( );
        public EntityRegistry Entities { get; } = new EntityRegistry( );
        public SceneRegistry Scenes { get; } = new SceneRegistry( );
    }
}
