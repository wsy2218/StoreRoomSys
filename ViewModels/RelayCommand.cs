using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace StoreRoomSys.ViewModels
{
    public class RelayCommand : ICommand
    {
        public event EventHandler CanExecuteChanged;

        private Action<object> executeActions;//要执行的操作

        private Func<object, bool> canExecuteFunc;//是否可以执行的委托

        //通过执行的操作、是否可执行的委托实例化命令
        public RelayCommand(Action<object> execute, Func<object, bool> canExecute)
        {
            executeActions = execute;
            canExecuteFunc = canExecute;
        }
        //通过执行的操作实例化命令
        public RelayCommand(Action<object> execute) : this(execute, null)
        {

        }

        //是否能做
        public bool CanExecute(object parameter)
        {
            if (canExecuteFunc != null)
                return canExecuteFunc(parameter);
            return true;
        }

        //做什么
        public void Execute(object parameter)
        {
            if (executeActions == null)
                return;
            executeActions(parameter);
        }
    }
}
