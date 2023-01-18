using System;

namespace RegionDefender.Core.Code.Enums.EntityStatus
{
    [Flags]
    public enum EntityState : byte
    {
        None = 0,
        
        Jump = 1,
        Sprint = 2,
        
        Frozen = 4,
    }
}
