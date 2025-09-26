using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoreRoomSys.ViewModels
{

    //统计项
    public class StatisticsItem : ViewModelBase
    {
        private string itemNote;
        //统计描述
        public string ItemNote
        {
            get { return itemNote; }
            set
            {
                itemNote = value;
            }
        }

        private int itemValue;
        //统计项值
        public int ItemValue
        {
            get { return itemValue; }
            set
            {
                itemValue = value;
                OnPropertyChanged();
            }
        }

        private int itemState;
        //状态：0 1  2  3  4
        public int ItemState
        {
            get { return itemState; }
            set
            {
                itemState = value;
            }
        }


    }
}
