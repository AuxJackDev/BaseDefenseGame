using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RegionDefender.Core.Code.Equipment
{
    public class BasicWeapon : BasicTool
    {
        /// <summary>
        /// Returns if action was successfull
        /// </summary>
        public virtual bool PrimaryReload()
        {
            return false;
        }
        /// <summary>
        /// Returns if action was successfull
        /// </summary>
        public virtual bool SecondaryReload()
        {
            return false;
        }
        /// <summary>
        /// Returns if action was successfull
        /// </summary>
        public virtual bool AttachmentToggle()
        {
            return false;
        }
    }
}
