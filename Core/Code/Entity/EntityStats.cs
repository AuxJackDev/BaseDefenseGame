using Godot;

namespace RegionDefender.Core.Code.Entity
{
    public class EntityStats
    {
        public bool Dead { get; set; } = false;
        
        public float Health { get; set; } = 100f;

        public float BaseMovementSpeed { get; set; } = 4.0f;
        public float SprintSpeedMultiplier { get; set; } = 2.0f;
        public float JumpImpulse { get; set; } = 4.5f;

        public float OnSyncCooldownSeconds { get; set; } = 0.033f;
    }
}
