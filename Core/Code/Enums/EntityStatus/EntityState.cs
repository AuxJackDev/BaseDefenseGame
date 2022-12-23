using System;

namespace FirstContact.Core.Code.Enums.EntityStatus
{
    [Flags]
    public enum EntityState : byte
    {
        None = 0,
        
        Jump = 1,
        Sprint = 2,
    }
}
