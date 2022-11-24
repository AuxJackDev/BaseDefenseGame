using Godot;

namespace FirstContact.Core.Code.Entity.Core
{
    public partial class PlayerEntity : CharacterBody3D, IGameEntity
    {
        
        public EntityStats Stats { get; protected set; }
        public uint NetId { get; set; }
    }
}
