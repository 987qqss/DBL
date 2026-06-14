namespace 数据模型层.Results
{
    public class Alarm //报警类
    {
        public string DevicePoint { get; set; }//报警点位名称
        public string AlarmMessage { get; set; }//报警信息
        public AlarmType AlarmType { get; set; }//报警类型
        public DateTime AlarmTime { get; set; }//报警时间

    }

    public enum AlarmType
    {
        Level1, //一级报警
        Level2,
        Level3,
    }
}
