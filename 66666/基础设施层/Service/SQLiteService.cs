
using 储能集装箱电池仓数据监测系统.Interface;
using 基础设施层.Service;
using 数据模型层.Entity;
using 数据模型层.Static;

namespace 储能集装箱电池仓数据监测系统.Service
{
    public class SQLiteService:ISQLiteService
    {
        public void Login(User _user)
        {
            try
            {
                using var context = new DbDataContext();
                var user = context.DbUsers.FirstOrDefault(u => u.UserName == _user.UserName && u.Password == _user.Password && u.Type == _user.Type);
                if (user == null)
                {
                    //MessageBox.Show("用户名或密码错误，请重新输入！");
                }
                else
                {
                    //MessageBox.Show("登录成功！");
                    UserSession.CurrentUser = user;
                }
            }
            catch (Exception ex)
            {
                string errorMsg = $"登录失败：{ex.Message}\n\n";
                //MessageBox.Show(errorMsg);
            }
        }

        public void Regist(User _user)
        {
            try
            {
                using var context = new DbDataContext();
                var existingUser = context.DbUsers.FirstOrDefault(u => u.UserName == _user.UserName);

                if (existingUser != null)
                {
                    //MessageBox.Show("该用户名已存在，请使用其他用户名！");
                }
                context.DbUsers.Add(_user);
                context.SaveChanges();
               //MessageBox.Show("用户注册成功！");
            }
            catch (Exception ex)
            {
               
                //MessageBox.Show(errorMsg);
            }
        }


    }
}
