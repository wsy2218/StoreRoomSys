using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoreRoomSys.ViewModels
{
    //库房温湿信息类
    public class THDataInfo : ViewModelBase
    {
        public int StRoomNo { get; set; }
        public string StRoomName { get; set; }
        private int state;
        //库房状态
        public int State
        {
            get { return state; }
            set
            {
                state = value;
                OnPropertyChanged();
            }
        }

        private decimal temperature;
        //温度值
        public decimal Temperature
        {
            get { return temperature; }
            set
            {
                temperature = value;
                OnPropertyChanged();
            }
        }

        private decimal humidity;
        //湿度值
        public decimal Humidity
        {
            get { return humidity; }
            set
            {
                humidity = value;
                OnPropertyChanged();
            }
        }
    }
}
