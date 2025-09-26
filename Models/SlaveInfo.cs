using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoreRoomSys.Models
{
    public class SlaveInfo
    {
        public byte SlaveId { get; set; }
        public byte FunctionCode { get; set; }
        public ushort StartAddr { get; set; }
        public ushort Count { get; set; }
    }
}
