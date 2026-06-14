using System;
using System.Collections.Generic;
using System.Text;

namespace 数据模型层.Entity
{
    public static class S7PointTable
    {
        // =========================
        // 电池仓温湿度
        // =========================

        public static S7Point<float> Temp1 = new()
        {
            Name = "电池仓1温度",
            S7Address = "DB100.DBD0",
            Unit = "℃",
            Description = "电池仓1实时温度"
        };

        public static S7Point<float> Humidity1 = new()
        {
            Name = "电池仓1湿度",
            S7Address = "DB100.DBD4",
            Unit = "%",
            Description = "电池仓1实时湿度"
        };

        public static S7Point<float> Temp2 = new()
        {
            Name = "电池仓2温度",
            S7Address = "DB100.DBD8",
            Unit = "℃"
        };

        public static S7Point<float> Humidity2 = new()
        {
            Name = "电池仓2湿度",
            S7Address = "DB100.DBD12",
            Unit = "%"
        };


        // =========================
        // 水浸传感器
        // =========================

        public static S7Point<bool> WaterSensor1 = new()
        {
            Name = "水浸传感器1",
            S7Address = "DB100.DBX20.0",
            Description = "0正常 1报警"
        };

        public static S7Point<bool> WaterSensor2 = new()
        {
            Name = "水浸传感器2",
            S7Address = "DB100.DBX20.1"
        };

        // =========================
        // 熔断器
        // =========================

        public static S7Point<bool> Fuse1 = new()
        {
            Name = "熔断器1",
            S7Address = "DB100.DBX21.0"
        };

        public static S7Point<bool> Fuse2 = new()
        {
            Name = "熔断器2",
            S7Address = "DB100.DBX21.1"
        };

        public static S7Point<bool> Fuse3 = new()
        {
            Name = "熔断器3",
            S7Address = "DB100.DBX21.2"
        };

        // =========================
        // 空调 / 除湿机
        // =========================

        public static S7Point<bool> AirConditioner = new()
        {
            Name = "工业空调",
            S7Address = "DB100.DBX30.0"
        };

        public static S7Point<bool> Dehumidifier1 = new()
        {
            Name = "1号除湿机",
            S7Address = "DB100.DBX30.1"
        };

        public static S7Point<bool> Dehumidifier2 = new()
        {
            Name = "2号除湿机",
            S7Address = "DB100.DBX30.2"
        };

        public static S7Point<bool> Dehumidifier3 = new()
        {
            Name = "3号除湿机",
            S7Address = "DB100.DBX30.3"
        };

        // =========================
        // 液冷系统
        // =========================

        public static S7Point<float> LiquidTemperature = new()
        {
            Name = "液体温度",
            S7Address = "DB100.DBD40",
            Unit = "℃"
        };

        public static S7Point<float> LiquidSetCoolTemp = new()
        {
            Name = "制冷设定",
            S7Address = "DB100.DBD44",
            Unit = "℃"
        };

        public static S7Point<float> LiquidSetHeatTemp = new()
        {
            Name = "制热设定",
            S7Address = "DB100.DBD48",
            Unit = "℃"
        };

        // =========================
        // 消防系统
        // =========================

        public static S7Point<bool> FireSystemState = new()
        {
            Name = "火警状态",
            S7Address = "DB100.DBX60.0"
        };

        public static S7Point<bool> SmokeAlarm = new()
        {
            Name = "烟感状态",
            S7Address = "DB100.DBX60.1"
        };


        public static List<object> AllPoints = new()
    {
        Temp1,
        Humidity1,
        Temp2,
        Humidity2,

        WaterSensor1,
        WaterSensor2,

        Fuse1,
        Fuse2,
        Fuse3,

        AirConditioner,
        Dehumidifier1,
        Dehumidifier2,
        Dehumidifier3,

        LiquidTemperature,
        LiquidSetCoolTemp,
        LiquidSetHeatTemp,

        FireSystemState,
        SmokeAlarm
    };
    }
}

 
