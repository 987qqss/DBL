namespace 数据模型层.Entity
{
    public class OperationLog
    {
        public string OperatorName { get; set; } = string.Empty;
        public string OperationContent { get; set; }= string.Empty;
        public DateTime OperationDate { get; set; }
    }
}
