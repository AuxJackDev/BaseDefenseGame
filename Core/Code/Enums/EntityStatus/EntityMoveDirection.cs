using System;

namespace RegionDefender.Core.Code.Enums.EntityStatus
{
    [Flags]
    public enum EntityMoveDirection : byte
    {
        None = 0,
        
        Forward = 1,
        Backward = 2,
        Left = 4,
        Right = 8,
    }
}
