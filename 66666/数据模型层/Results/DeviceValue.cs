using System;
using System.Collections.Generic;
using System.Text;

namespace 数据模型层.Results
{
    public class DeviceValue
    {
        public string Name { get; set; }

        public object Value { get; set; }

        public DateTime TimeStamp { get; set; }

        public bool Quality { get; set; }
    }
}
