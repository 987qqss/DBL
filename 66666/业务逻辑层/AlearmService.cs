
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using 数据模型层.Results;
using 数据模型层.Static;


namespace 储能集装箱电池仓数据监测系统.Service
{
    public static class AlearmService
    {
        public static ObservableCollection<Alarm> AlarmLogs { get; } = new ObservableCollection<Alarm>();

        public static void JudgeAlarm()
        {
            if (PointTable.Temp1.Value > 30)
            {
                if(!PointTable.Temp1.IsAlarm)
                {
                    PointTable.Temp1.IsAlarm = true;
                    Alarm alarm = new Alarm()
                    {
                        DevicePoint = PointTable.Temp1.Name,
                        AlarmMessage = "1号电池仓温度超过设定阈值",
                        AlarmType = AlarmType.Level1,
                        AlarmTime = DateTime.Now
                    };
                    AlarmLogs.Add(alarm);
                }
            }
            else
            {
                PointTable.Temp1.IsAlarm = false;
                // 从集合中找到要删除的报警记录
                var existingAlarm = AlarmLogs.FirstOrDefault(a => a.DevicePoint == PointTable.Temp1.Name);
                //FirstOrDefault方法的参数是一个委托，所以可以直接传入匿名函数作为参数
                if (existingAlarm != null)
                {
                    AlarmLogs.Remove(existingAlarm);
                }
            }


            if (PointTable.Humidity1.Value > 70)
            {
                if (!PointTable.Humidity1.IsAlarm)
                {
                    PointTable.Humidity1.IsAlarm = true;
                    Alarm alarm = new Alarm()
                    {
                        DevicePoint = PointTable.Humidity1.Name,
                        AlarmMessage = "1号电池仓湿度超过设定阈值",
                        AlarmType = AlarmType.Level1,
                        AlarmTime = DateTime.Now
                    };
                    AlarmLogs.Add(alarm);
                }
            }
            else
            {
                PointTable.Humidity1.IsAlarm = false;
                // 从集合中找到要删除的报警记录
                var existingAlarm = AlarmLogs.FirstOrDefault(a => a.DevicePoint == PointTable.Humidity1.Name);
                //FirstOrDefault方法的参数是一个委托，所以可以直接传入匿名函数作为参数
                if (existingAlarm != null)
                {
                    AlarmLogs.Remove(existingAlarm);
                }
            }

            if(PointTable.WaterSensor1.Value)
            {
                if (!PointTable.WaterSensor1.IsAlarm)
                {
                    PointTable.WaterSensor1.IsAlarm = true;
                    Alarm alarm = new Alarm()
                    {
                        DevicePoint = PointTable.WaterSensor1.Name,
                        AlarmMessage = "1号电池仓水浸报警",
                        AlarmType = AlarmType.Level1,
                        AlarmTime = DateTime.Now
                    };
                    AlarmLogs.Add(alarm);
                }
            }
            else
            {
                PointTable.WaterSensor1.IsAlarm = false;
                // 从集合中找到要删除的报警记录
                var existingAlarm = AlarmLogs.FirstOrDefault(a => a.DevicePoint == PointTable.WaterSensor1.Name);
                //FirstOrDefault方法的参数是一个委托，所以可以直接传入匿名函数作为参数
                if (existingAlarm != null)
                {
                    AlarmLogs.Remove(existingAlarm);
                }
            }

            if (PointTable.LiquidTemperature.Value > 40)
            {
                if (!PointTable.LiquidTemperature.IsAlarm)
                {
                    PointTable.LiquidTemperature.IsAlarm = true;
                    Alarm alarm = new Alarm()
                    {
                        DevicePoint = PointTable.LiquidTemperature.Name,
                        AlarmMessage = "液体温度超过设定阈值",
                        AlarmType = AlarmType.Level1,
                        AlarmTime = DateTime.Now
                    };
                    AlarmLogs.Add(alarm);
                }
            }
            else
            {
                PointTable.LiquidTemperature.IsAlarm = false;
                // 从集合中找到要删除的报警记录
                var existingAlarm = AlarmLogs.FirstOrDefault(a => a.DevicePoint == PointTable.LiquidTemperature.Name);
                //FirstOrDefault方法的参数是一个委托，所以可以直接传入匿名函数作为参数
                if (existingAlarm != null)
                {
                    AlarmLogs.Remove(existingAlarm);
                }
            }

            if (PointTable.FireSystemState.Value)
            {
                if (!PointTable.FireSystemState.IsAlarm)
                {
                    PointTable.FireSystemState.IsAlarm = true;
                    var alarm = new Alarm()
                    {
                        DevicePoint = PointTable.FireSystemState.Name,
                        AlarmMessage = "消防报警",
                        AlarmType = AlarmType.Level1,
                        AlarmTime = DateTime.Now
                    };
                    AlarmLogs.Add(alarm);
                }
            }
            else
            {
                PointTable.FireSystemState.IsAlarm = false;
                // 从集合中找到要删除的报警记录
                var existingAlarm = AlarmLogs.FirstOrDefault(a => a.DevicePoint == PointTable.FireSystemState.Name);
                //FirstOrDefault方法的参数是一个委托，所以可以直接传入匿名函数作为参数
                if (existingAlarm != null)
                {
                    AlarmLogs.Remove(existingAlarm);
                }
            }

            if (PointTable.SmokeAlarm.Value)
            {
                if (!PointTable.SmokeAlarm.IsAlarm)
                {
                    PointTable.SmokeAlarm.IsAlarm = true;
                    var alarm = new Alarm()
                    {
                        DevicePoint = PointTable.SmokeAlarm.Name,
                        AlarmMessage = "烟雾报警",
                        AlarmType = AlarmType.Level1,
                        AlarmTime = DateTime.Now
                    };
                    AlarmLogs.Add(alarm);
                }
            }
            else
            {
                PointTable.SmokeAlarm.IsAlarm = false;
                // 从集合中找到要删除的报警记录
                var existingAlarm = AlarmLogs.FirstOrDefault(a => a.DevicePoint == PointTable.SmokeAlarm.Name);
                //FirstOrDefault方法的参数是一个委托，所以可以直接传入匿名函数作为参数
                if (existingAlarm != null)
                {
                    AlarmLogs.Remove(existingAlarm);
                }
            }




        }
    }
}
