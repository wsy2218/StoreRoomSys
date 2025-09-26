using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoreRoomSys.Models
{
    //库房信息类
    public class StoreRoomInfo
    {
        public int StRoomNo { get; set; }
        public int StoreNo { get; set; }
        public string StRoomName { get; set; }
        public int RoomState { get; set; }
        public byte SlaveId { get; set; }
        public ushort TAddr { get; set; }
        public ushort HAddr { get; set; }
    }
}
