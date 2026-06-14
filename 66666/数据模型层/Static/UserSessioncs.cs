using System;
using System.Collections.Generic;
using System.Text;
using 数据模型层.Entity;

namespace 数据模型层.Static
{
    public static class UserSession//创建全局用户会话类，用于暴露给ViewModel获取用户是否登录，是否为管理员的消息
    {
        // 当前登录用户
        public static User CurrentUser { get; set; }//创建全局引用类型，静态引用类型默认为NULL

        // 是否已登录
        public static bool IsLogin
            => CurrentUser != null;

        // 是否管理员
        public static bool IsAdmin
            => CurrentUser?.Type == UserType.Admin;
    }
}
