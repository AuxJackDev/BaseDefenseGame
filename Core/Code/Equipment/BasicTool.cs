using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RegionDefender.Core.Code.Equipment
{
    public class BasicTool
    {
        /// <summary>
        /// Returns if action was successfull
        /// </summary>
        public virtual bool PrimaryUse()
        {
            return false;
        }
        /// <summary>
        /// Returns if action was successfull
        /// </summary>
        public virtual bool SecondaryUse()
        {
            return false;
        }
    }
}
