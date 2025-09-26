using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoreRoomSys.Models
{
    public class RoomStates
    {
        public int RoomNo { get; set; }
        public int TState { get; set; }  //0 低温  1  正常  2 高温
        public int HState { get; set; } //0 干燥  1 正常  2 潮湿
        public int State { get; set; }  //1 正常  2 温度异常   3 湿度异常  4 温湿度异常
    }
}
