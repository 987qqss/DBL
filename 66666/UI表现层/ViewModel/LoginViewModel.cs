using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Windows;
using 储能集装箱电池仓数据监测系统.Interface;
using 数据模型层.Entity;

namespace 储能集装箱电池仓数据监测系统.ViewModel
{
    public partial class LoginViewModel:ObservableObject
    {
        private readonly ISQLiteService _sqlService;

        public LoginViewModel(ISQLiteService sql)
        {
            _sqlService = sql;
        }

        [ObservableProperty]
        private string accountType;

        [ObservableProperty]
        private string account;

        [ObservableProperty]
        private string password;

        [RelayCommand]
        public void Login()
        {
            if (string.IsNullOrWhiteSpace(Account) || string.IsNullOrWhiteSpace(Password))
            {
                MessageBox.Show("用户名和密码不能为空！");
                return;
            }

            switch (AccountType)
            {
                case "管理员":
                    User admin = new User () { UserName = Account, Password = Password ,Type = UserType.Admin};
                    _sqlService.Login(admin);
                    
                    break;

                case "操作员":
                    User user = new User() { UserName = Account, Password = Password };
                     _sqlService.Login(user);
                    break;

                case null:
                    MessageBox.Show("请选择账户类型！");
                    return;
            }
          
        }
        [RelayCommand]
        public void Regist()
        {
            if (string.IsNullOrWhiteSpace(Account) || string.IsNullOrWhiteSpace(Password))
            {
                MessageBox.Show("用户名和密码不能为空！");
                return;
            }

            if (AccountType == "管理员")
            {
                User admin = new User() { UserName = Account, Password = Password ,Type = UserType.Admin};
                _sqlService.Regist(admin);
            }
            else if (AccountType == "操作员")
            {
                User user = new User() { UserName = Account, Password = Password ,Type = UserType.Operator};
                _sqlService.Regist(user);
            }
            else
            {
                MessageBox.Show("请选择账户类型！");
            }
        }
    }
}

