using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoreRoomSys.Models
{

    //报警设置信息类
    public class AlarmSetInfo
    {
        //仓库编号
        public int StoreNo { get; set; }
        //温度低值
        public decimal LTValue { get; set; }
        //温度高值
        public decimal HTValue { get; set; }
        //湿度低值
        public decimal LHValue { get; set; }
        //湿度高值
        public decimal HHValue { get; set; }
    }
}
