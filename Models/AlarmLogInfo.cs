using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoreRoomSys.Models
{
    //异常记录信息类
    public class AlarmLogInfo
    {
        public int LogId { get; set; }
        public DateTime AlarmTime { get; set; }
        public string RoomName { get; set; }
        public string LogMsg { get; set; }
        public bool IsAlarm { get; set; }
    }
}
