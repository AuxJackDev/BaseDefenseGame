using FirstContact.Core.Code.Common;

namespace FirstContact.Core.Code.Entity
{
    public interface IGameEntity : INetObject
    {
        public EntityStats Stats { get; }
    }
}
