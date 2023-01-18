using Godot;

using RegionDefender.Core.Code.Common;

namespace RegionDefender.Core.Code.Entity
{
    public interface IGameEntity : INetObject
    {
        public EntityStats Stats { get; }
    }
}
