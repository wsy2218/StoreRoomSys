using Newtonsoft.Json;
using StoreRoomSys.Models;
using StoreRoomSys.Utils;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Xml;


namespace StoreRoomSys.ViewModels
{
    public class MainViewModels : ViewModelBase
    {
        System.Timers.Timer timeTimer;
        System.Timers.Timer readTimer;
        List<SlaveInfo> slaves;//从站列表
        List<AlarmSetInfo> alarmSets;//检测条件列表
        SerialPort port = null;//串口对象
        IModbusMaster master = null;//主站对象
        Dictionary<int, THDataInfo> dicDatas = new Dictionary<int, THDataInfo>();//实时集合
        Dictionary<int, RoomStates> dicCheckDatas = new Dictionary<int, RoomStates>();//检测结果集合
        bool isFirst = true;//标识是否第一次采集完成
        CancellationTokenSource cancelSource = new CancellationTokenSource();//线程取消
        public MainViewModels()
        {
            CurDateTime = DateTime.Now.ToString("yyyy-MM-dd    HH:mm:ss");
            InitTimers();
            LoadStoreList();
            LoadStoreRooms();
            LoadSlaveList();
            LoadAlarmSets();
            //通信初始化
            InitCommunication();
            StatisticsData();
            LoadStoreRoomDataList();

            //命令初始化
            InitCommands();
        }

        //定时器初始化
        private void InitTimers()
        {
            timeTimer = new System.Timers.Timer();
            timeTimer.AutoReset = true;
            timeTimer.Interval = 1000;
            timeTimer.Elapsed += TimeTimer_Elapsed;
            timeTimer.Start();
            readTimer = new System.Timers.Timer();
            readTimer.AutoReset = true;
            readTimer.Interval = 1000;
            readTimer.Elapsed += ReadTimer_Elapsed;
        }

        private void TimeTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            CurDateTime = DateTime.Now.ToString("yyyy-MM-dd    HH:mm:ss");
        }

        private void StatisticsData()
        {
            if (StatisticsItems == null)
                StatisticsItems = new ObservableCollection<StatisticsItem>();
            else
                StatisticsItems.Clear();
            //数据统计
            int totalCount = StoreRooms.Count;
            int normalCount = StoreRooms.Where(r => r.RoomState == 1).Count();//正常的库房数
            int t_count = StoreRooms.Where(r => r.RoomState == 2).Count();//温度异常的库房数
            int h_count = StoreRooms.Where(r => r.RoomState == 3).Count();//湿度异常的库房数
            int th_count = StoreRooms.Where(r => r.RoomState == 4).Count();//温湿度异常的库房数
            StatisticsItems.Add(new StatisticsItem()
            {
                ItemNote = "库房总数(间)",
                ItemValue = totalCount,
                ItemState = 0
            });
            StatisticsItems.Add(new StatisticsItem()
            {
                ItemNote = "正常状态(间)",
                ItemValue = normalCount,
                ItemState = 1
            });
            StatisticsItems.Add(new StatisticsItem()
            {
                ItemNote = "温度异常(间)",
                ItemValue = t_count,
                ItemState = 2
            });
            StatisticsItems.Add(new StatisticsItem()
            {
                ItemNote = "湿度异常(间)",
                ItemValue = h_count,
                ItemState = 3
            });
            StatisticsItems.Add(new StatisticsItem()
            {
                ItemNote = "温湿度异常(间)",
                ItemValue = th_count,
                ItemState = 4
            });
        }

        //加载仓库列表
        private void LoadStoreList()
        {
            StoreList = new List<StoreInfo>();
            string path = "files/Stores.json";
            if (File.Exists(path))
            {
                string json = File.ReadAllText(path);
                if (json != null && json.Length > 0)
                {
                    StoreList = JsonConvert.DeserializeObject<List<StoreInfo>>(json);
                }
            }
            if (StoreList.Count > 0)
                SelStore = StoreList[0];
        }

        //加载库房列表
        private void LoadStoreRooms()
        {
            StoreRooms = new List<StoreRoomInfo>();
            string path = "files/StoreRooms.json";
            if (File.Exists(path))
            {
                string json = File.ReadAllText(path);
                if (json != null && json.Length > 0)
                {
                    StoreRooms = JsonConvert.DeserializeObject<List<StoreRoomInfo>>(json);
                }
            }
        }

        //加载从站列表
        private void LoadSlaveList()
        {
            slaves = new List<SlaveInfo>();
            string path = "files/XSlaves.xml";
            if (File.Exists(path))
            {
                XmlDocument doc = new XmlDocument();
                doc.Load(path);
                XmlElement rootNode = doc.DocumentElement;//根元素
                if (rootNode != null)
                {
                    foreach (XmlNode node in rootNode.ChildNodes)
                    {
                        SlaveInfo slave = new SlaveInfo();
                        slave.SlaveId = node.SelectSingleNode("SlaveId").InnerText.GetByte();
                        slave.FunctionCode = node.SelectSingleNode("FunctionCode").InnerText.GetByte();
                        slave.StartAddr = node.SelectSingleNode("StartAddress").InnerText.GetUshort();
                        slave.Count = node.SelectSingleNode("Count").InnerText.GetUshort();
                        slaves.Add(slave);
                    }
                }
            }
        }


        //加载检测条件列表
        private void LoadAlarmSets()
        {
            alarmSets = new List<AlarmSetInfo>();
            string path = "files/AlarmSets.json";
            if (File.Exists(path))
            {
                string json = File.ReadAllText(path);
                if (json != null && json.Length > 0)
                {
                    alarmSets = JsonConvert.DeserializeObject<List<AlarmSetInfo>>(json);
                }
            }
        }


        //加载当前仓库的库房数据列表
        private void LoadStoreRoomDataList()
        {
            if (CurTHDataList == null)
                CurTHDataList = new ObservableCollection<THDataInfo>();
            CurTHDataList.Clear();
            var curRooms = StoreRooms.Where(r => r.StoreNo == SelStore.StoreNo).ToList();//筛选当前仓库的库房列表
            if (curRooms.Count > 0)
            {
                curRooms.ForEach(r =>
                {
                    CurTHDataList.Add(new THDataInfo()
                    {
                        StRoomNo = r.StRoomNo,
                        StRoomName = r.StRoomName,
                        State = 1,
                        Temperature = 0,
                        Humidity = 0
                    });
                });
            }
        }

        //命令初始化
        private void InitCommands()
        {
            SelectStoreCmd = new RelayCommand(o =>
            {
                if (SelStore != null)
                {
                    //加载当前仓库的库房列表
                    LoadStoreRoomDataList();
                    //加载当前库房列表的实时数据
                    LoadCurStoreData();
                }
            });

            ExitCmd = new RelayCommand(o =>
            {
                if (ShowQuestion("退出系统", "你确定要退出系统吗？") == MessageBoxResult.OK)
                {
                    //关闭串口，并处理相关对象。。。。
                    if (port != null && port.IsOpen)
                    {
                        readTimer.Stop();
                        port.Close();
                        //线程取消
                        cancelSource.Cancel();
                        master.Dispose();
                        timeTimer.Stop();
                    }
                    //退出应用程序
                    Application.Current.Shutdown();
                }
            });
        }

        // 通信初始化
        private void InitCommunication()
        {
            if (port == null)
            {
                string path = "files/Communicate.txt";
                string portName = "";
                int baudRate = 0;
                Parity parity = Parity.None;
                int dataBits = 0;
                StopBits stopBits = StopBits.None;
                if (File.Exists(path))
                {
                    //读取串口连接设置
                    string connStr = File.ReadAllText(path);
                    if (!string.IsNullOrEmpty(connStr))
                    {
                        string[] arr = connStr.Split(';');
                        portName = arr[0];
                        baudRate = arr[1].GetInt();
                        dataBits = arr[2].GetInt();
                        stopBits = Enum.Parse<StopBits>(arr[3]);
                        parity = Enum.Parse<Parity>(arr[4]);
                        //创建串口对象
                        port = new SerialPort(portName, baudRate, parity, dataBits, stopBits);
                    }
                    else
                    {
                        ShowError("通信初始化", "没有通信设置信息！");
                        return;
                    }
                }
                else
                {
                    ShowError("通信初始化", "没有进行通信设置！");
                    return;
                }

            }
            if (port != null)
            {
                try
                {
                    //打开串口连接
                    port.Open();
                    if (port.IsOpen)
                    {
                        //创建主站对象、采集定时启动
                        master = ModbusSerialMaster.CreateRtu(port);
                        readTimer.Start();
                        //if(master!=null)
                        //{
                        //    ShowInfo("","通信初始化完成！");
                        //}
                    }
                }
                catch (Exception ex)
                {
                    ShowError("通信初始化", "串口通信连接出现异常！");
                    return;
                }
            }

        }

        //定时采集与加载
        private void ReadTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            ReadAndLoadDatas();
        }

        private void ReadAndLoadDatas()
        {
            Task.Run(async () =>
            {
                //读取与存储
                foreach (SlaveInfo slave in slaves)
                {
                    if (slave.FunctionCode == 4)
                    {
                        List<StoreRoomInfo> rooms = StoreRooms.Where(r => r.SlaveId == slave.SlaveId).ToList();
                        ushort[] uDatas = await master.ReadInputRegistersAsync(slave.SlaveId, slave.StartAddr, slave.Count);
                        if (uDatas.Length > 0)
                        {
                            foreach (StoreRoomInfo room in rooms)
                            {
                                int roomNo = room.StRoomNo;//库房编号
                                ushort tAddr = room.TAddr;//存储温度的寄存器地址
                                ushort hAddr = room.HAddr;//存储湿度的寄存器地址
                                ushort utData = uDatas[tAddr];//温度的整数值
                                decimal tVal = (decimal)utData / 10;//温度值
                                ushort uhData = uDatas[hAddr];//湿度值
                                decimal hVal = uhData;
                                //信息封装
                                THDataInfo thData = new THDataInfo()
                                {
                                    StRoomNo = roomNo,
                                    StRoomName = room.StRoomName,
                                    Temperature = tVal,
                                    Humidity = hVal
                                };
                                //存储
                                if (dicDatas.ContainsKey(roomNo))
                                    dicDatas[roomNo] = thData;
                                else
                                    dicDatas.Add(roomNo, thData);
                            }
                        }
                    }
                }

                //初始化检测、启动实时检测线程
                if (isFirst)
                {
                    isFirst = false;//不再是第一次采集
                    //初始化检测
                    InitAlarmList();
                    //启动实时检测线程
                    StartAlarmCheck();
                }

                //呈现处理
                LoadCurStoreData();
            });
        }


        private void LoadCurStoreData()
        {
            foreach (var data in CurTHDataList)
            {
                int roomNo = data.StRoomNo;
                var curData = dicDatas[roomNo];//当前库房的实时数据
                data.Temperature = curData.Temperature;
                data.Humidity = curData.Humidity;
                //加载当前库房的状态
                if (dicCheckDatas.ContainsKey(roomNo))
                {
                    data.State = dicCheckDatas[roomNo].State;
                }
            }
        }

        //初始化检测处理
        //数据集合：第一次采集完成的实时数据
        //检测方式：检测条件----对应仓库的检测条件值----各个库房的温度、湿度的正常状态----状态合并----库房状态封装----异常情况生成异常记录-----重新统计
        private void InitAlarmList()
        {
            var datas = dicDatas;
            foreach (var set in alarmSets)
            {
                int storeNo = set.StoreNo;
                var rooms = StoreRooms.Where(r => r.StoreNo == storeNo).ToList();
                foreach (var room in rooms)
                {
                    int roomNo = room.StRoomNo;
                    THDataInfo data = datas[roomNo];//当前库房的数据
                    decimal temperVal = data.Temperature;
                    decimal humidity = data.Humidity;
                    //检测
                    int state = -1;//总状态
                    int tstate = -1, hstate = -1;//温度状态、湿度状态
                    string msg = "";//异常消息
                                    //1.温度检测
                    if (temperVal < set.LTValue)
                    {
                        tstate = 0;
                        msg = "低温异常;";
                    }
                    else if (temperVal > set.HTValue)
                    {
                        tstate = 2;
                        msg = "高温异常;";
                    }
                    else
                    {
                        tstate = 1;
                    }
                    //2.湿度检测
                    if (humidity < set.LHValue)
                    {
                        hstate = 0;
                        msg += "过于干燥";
                    }
                    else if (humidity > set.HHValue)
                    {
                        hstate = 2;
                        msg += "过于潮湿";
                    }
                    else
                        hstate = 1;

                    //状态合并
                    if (tstate == 1 && hstate == 1)
                        state = 1;
                    else if (tstate != 1 && hstate == 1)
                        state = 2;
                    else if (tstate == 1 && hstate != 1)
                        state = 3;
                    else if (tstate != 1 && hstate != 1)
                        state = 4;

                    //库房检测状态封装
                    RoomStates roomState = new RoomStates()
                    {
                        RoomNo = roomNo,
                        TState = tstate,
                        HState = hstate,
                        State = state
                    };
                    dicCheckDatas.Add(roomNo, roomState);
                    if (state != 1)
                    {
                        //生成异常记录
                        AddAlarmLog(state, msg, data.StRoomName);
                        //更新库房状态
                        StoreRooms.Find(r => r.StRoomNo == roomNo).RoomState = state;
                    }
                }
            }

            Application.Current.Dispatcher.Invoke(() =>
            {
                StatisticsData();
            });
        }

        //实时检测启动：另开一个子线程执行----反复执行
        //检测方式：与初始化检测类似——区别：检测状态的同时，与上次的检测结果作比对-----更新上次的检测结果
        private void StartAlarmCheck()
        {
            CancellationToken tk = cancelSource.Token;
            Task.Run(() => {
                while (true)
                {
                    if (tk.IsCancellationRequested)
                        break;
                    var datas = dicDatas;
                    foreach (var set in alarmSets)
                    {
                        int storeNo = set.StoreNo;
                        var rooms = StoreRooms.Where(r => r.StoreNo == storeNo).ToList();
                        foreach (var room in rooms)
                        {
                            int roomNo = room.StRoomNo;
                            THDataInfo data = datas[roomNo];//当前库房的数据
                            decimal temperVal = data.Temperature;
                            decimal humidity = data.Humidity;
                            RoomStates oldStates = dicCheckDatas[roomNo];//上次的检测结果
                            //检测
                            int state = -1;//总状态
                            int tstate = -1, hstate = -1;//温度状态、湿度状态
                            string msg = "";//异常消息
                                            //1.温度检测
                            if (temperVal < set.LTValue && oldStates.TState != 0)
                            {
                                tstate = 0;
                                msg = "低温异常;";
                            }
                            else if (temperVal >= set.LTValue && temperVal <= set.HTValue && oldStates.TState != 1)
                            {
                                tstate = 1;
                                msg = "温度恢复正常";
                            }
                            else if (temperVal > set.HTValue && oldStates.TState != 2)
                            {
                                tstate = 2;
                                msg = "高温异常;";
                            }
                            else
                                tstate = oldStates.TState;

                            //湿度检测
                            if (humidity < set.LHValue && oldStates.HState != 0)
                            {
                                hstate = 0;
                                msg += "过于干燥";
                            }
                            else if (humidity >= set.LHValue && humidity <= set.HHValue && oldStates.HState != 1)
                            {
                                hstate = 1;
                                msg += "湿度恢复正常";
                            }
                            else if (humidity > set.HHValue && oldStates.HState != 2)
                            {
                                hstate = 2;
                                msg += "过于潮湿";
                            }
                            else
                                hstate = oldStates.HState;

                            //状态合并
                            if (tstate == 1 && hstate == 1)
                                state = 1;
                            else if (tstate != 1 && hstate == 1)
                                state = 2;
                            else if (tstate == 1 && hstate != 1)
                                state = 3;
                            else if (tstate != 1 && hstate != 1)
                                state = 4;

                            if (state != oldStates.State && msg.Length > 0)
                            {
                                Application.Current.Dispatcher.Invoke(() =>
                                {
                                    AddAlarmLog(state, msg, room.StRoomName);
                                });
                            }

                            dicCheckDatas[roomNo].TState = tstate;
                            dicCheckDatas[roomNo].HState = hstate;
                            dicCheckDatas[roomNo].State = state;

                            //更新库房状态
                            room.RoomState = state;
                        }
                    }
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        StatisticsData();
                    });
                    Thread.Sleep(1000);
                }
            }, tk);
        }

        int firstId = 0;
        //生成异常记录
        private void AddAlarmLog(int state, string msg, string roomName)
        {
            AlarmLogInfo logInfo = new AlarmLogInfo();
            logInfo.LogId = firstId++;
            logInfo.RoomName = roomName;
            logInfo.LogMsg = msg;
            logInfo.IsAlarm = state == 1 ? false : true;
            logInfo.AlarmTime = DateTime.Now;
            if (AlarmLogList == null)
                AlarmLogList = new ObservableCollection<AlarmLogInfo>();
            AlarmLogList.Add(logInfo);
        }

        //private void LoadAlarmLogList()
        //{
        //    AlarmLogList = new ObservableCollection<AlarmLogInfo>();
        //    AlarmLogList.Add(new AlarmLogInfo() { LogId = 1, AlarmTime = DateTime.Parse("2024-05-15 15:40:30"), RoomName = "库房1-101", IsAlarm = true, LogMsg = "高温异常" });
        //    AlarmLogList.Add(new AlarmLogInfo() { LogId = 2, AlarmTime = DateTime.Parse("2024-05-15 15:40:30"), RoomName = "库房1-103", IsAlarm = true, LogMsg = "高温异常" });
        //    AlarmLogList.Add(new AlarmLogInfo() { LogId = 3, AlarmTime = DateTime.Parse("2024-05-15 15:40:30"), RoomName = "库房1-105", IsAlarm = true, LogMsg = "低温异常" });
        //    AlarmLogList.Add(new AlarmLogInfo() { LogId = 4, AlarmTime = DateTime.Parse("2024-05-15 15:40:30"), RoomName = "库房2-101", IsAlarm = true, LogMsg = "低湿度异常" });
        //    AlarmLogList.Add(new AlarmLogInfo() { LogId = 5, AlarmTime = DateTime.Parse("2024-05-15 15:40:30"), RoomName = "库房4-101", IsAlarm = true, LogMsg = "高温异常" });
        //    AlarmLogList.Add(new AlarmLogInfo() { LogId = 6, AlarmTime = DateTime.Parse("2024-05-15 15:40:30"), RoomName = "库房5-101", IsAlarm = true, LogMsg = "高温异常" });
        //    AlarmLogList.Add(new AlarmLogInfo() { LogId = 7, AlarmTime = DateTime.Parse("2024-05-15 15:40:30"), RoomName = "库房1-101", IsAlarm = false, LogMsg = "温度恢复正常" });
        //    AlarmLogList.Add(new AlarmLogInfo() { LogId = 8, AlarmTime = DateTime.Parse("2024-05-15 15:40:30"), RoomName = "库房2-101", IsAlarm = false, LogMsg = "湿度恢复正常" });
        //}


        private string curDateTime;
        //当前时间
        public string CurDateTime
        {
            get { return curDateTime; }
            set
            {
                curDateTime = value;
                OnPropertyChanged();
            }
        }

        private ObservableCollection<StatisticsItem> statisticsItems;
        //统计列表
        public ObservableCollection<StatisticsItem> StatisticsItems
        {
            get { return statisticsItems; }
            set { statisticsItems = value; }
        }

        //仓库列表
        public List<StoreInfo> StoreList { get; set; }
        private StoreInfo selStore;
        //选择的仓库
        public StoreInfo SelStore
        {
            get { return selStore; }
            set { selStore = value; OnPropertyChanged(); }
        }

        //库房列表
        public List<StoreRoomInfo> StoreRooms { get; set; }

        private ObservableCollection<THDataInfo> curTHDataList;
        //温湿度列表
        public ObservableCollection<THDataInfo> CurTHDataList
        {
            get { return curTHDataList; }
            set { curTHDataList = value; }
        }

        private ObservableCollection<AlarmLogInfo> alarmLogList;
        //异常记录
        public ObservableCollection<AlarmLogInfo> AlarmLogList
        {
            get { return alarmLogList; }
            set
            {
                alarmLogList = value;
                OnPropertyChanged();
            }
        }

        #region 命令
        //退出系统命令
        public ICommand ExitCmd { get; set; }
        //选择仓库命令
        public ICommand SelectStoreCmd { get; set; }
        #endregion




    }
}
