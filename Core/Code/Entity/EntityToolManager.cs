using Godot;
using RegionDefender.Core.Code.Common;
using RegionDefender.Core.Code.Equipment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RegionDefender.Core.Code.Entity
{
    public class EntityToolManager
    {
        public EntityToolManager(List<BasicTool> tools)
        {
            Tools = tools;
        }
        public void SwapSlotTo(int slotCount)
        {

        }

        public List<BasicTool> Tools { get; private set; }
    }
}
