
using System.Text.Json;
using System.Text.Json.Serialization;



namespace 储能集装箱电池仓数据监测系统.Service
{
    using System;
    using 储能集装箱电池仓数据监测系统.Interface;
    using 基础设施层.Interface;

    /// <summary>
    /// JSON 序列化服务类（基于 System.Text.Json）
    /// </summary>
    public  class JsonHelper:IJsonSerializer
    {
        // 默认序列化选项，兼顾健壮性与可读性
        public  readonly JsonSerializerOptions DefaultOptions;

        public JsonHelper()
        {
            DefaultOptions = new JsonSerializerOptions
            {
                // 大小写不敏感，适配不同命名风格
                PropertyNameCaseInsensitive = true,
                // 序列化时忽略 null 值，减小数据量
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                // 允许 JSON 中包含注释
                ReadCommentHandling = JsonCommentHandling.Skip,
                // 允许从字符串中读取数字（如 "123" → 123）
                NumberHandling = JsonNumberHandling.AllowReadingFromString,
                // 格式化输出，便于调试
                WriteIndented = true,
                // 将枚举序列化为字符串而非数字，可读性更好
                Converters = { new JsonStringEnumConverter() }
            };

#if NET8_0_OR_GREATER
            // .NET 8+ 支持忽略 JSON 中多余的字段，提高容错
            DefaultOptions.UnmappedMemberHandling = JsonUnmappedMemberHandling.Skip;
#endif
        }

        /// <summary>
        /// 将对象序列化为 JSON 字符串
        /// </summary>
        public  string Serialize<T>(T value, JsonSerializerOptions? options = null)
        {
            return JsonSerializer.Serialize(value, options ?? DefaultOptions);
        }

        /// <summary>
        /// 将 JSON 字符串反序列化为指定类型的对象
        /// </summary>
        public  T? Deserialize<T>(string json, JsonSerializerOptions? options = null)
        {
            return JsonSerializer.Deserialize<T>(json, options ?? DefaultOptions);
        }

        /// <summary>
        /// 尝试反序列化，失败时不会抛出异常
        /// </summary>
        public bool TryDeserialize<T>(string json, out T? result, JsonSerializerOptions? options = null)
        {
            try
            {
                result = Deserialize<T>(json, options);
                return true;
            }
            catch (JsonException)
            {
                result = default;
                return false;
            }
        }

        /// <summary>
        /// 将对象序列化并写入文件（同步）
        /// </summary>
        public  void SaveToFile<T>(T value, string filePath, JsonSerializerOptions? options = null)
        {
            //这里会根据传入的文件路径字符串获取到文件的目录路径，也就是文件所在文件夹的路径
            string? directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                //这个方法会根据字符串路径创建所有不存在的文件夹，确保文件被创建
                Directory.CreateDirectory(directory);
            }

            string json = Serialize(value, options);
            File.WriteAllText(filePath, json);//按照路径写入文件
        }

        /// <summary>
        /// 从文件读取并反序列化为对象（同步）
        /// </summary>
        public  T? LoadFromFile<T>(string filePath, JsonSerializerOptions? options = null)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"JSON 文件未找到: {filePath}");

            string json = File.ReadAllText(filePath);
            return Deserialize<T>(json, options);
        }

        /// <summary>
        /// 尝试从文件反序列化，文件不存在或格式错误时返回 false
        /// </summary>
        public  bool TryLoadFromFile<T>(string filePath, out T? result, JsonSerializerOptions? options = null)
        {
            result = default;
            try
            {
                if (!File.Exists(filePath)) return false;
                string json = File.ReadAllText(filePath);
                return TryDeserialize(json, out result, options);
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 将对象序列化并写入文件（异步）
        /// </summary>
        public  async Task SaveToFileAsync<T>(T value, string filePath, JsonSerializerOptions? options = null)
        {
            string? directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            string json = Serialize(value, options);
            await File.WriteAllTextAsync(filePath, json);
        }

        /// <summary>
        /// 从文件读取并反序列化为对象（异步）
        /// </summary>
        public  async Task<T?> LoadFromFileAsync<T>(string filePath, JsonSerializerOptions? options = null)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"JSON 文件未找到: {filePath}");

            string json = await File.ReadAllTextAsync(filePath);
            return Deserialize<T>(json, options);
        }

        /// <summary>
        /// 尝试从文件反序列化（异步），失败返回 false
        /// </summary>
        //public  async Task<bool> TryLoadFromFileAsync<T>(string filePath, out T? result, JsonSerializerOptions? options = null)
        //{
        //    result = default;
        //    try
        //    {
        //        if (!File.Exists(filePath)) return false;
        //        string json = await File.ReadAllTextAsync(filePath);
        //        return TryDeserialize(json, out result, options);
        //    }
        //    catch
        //    {
        //        return false;
        //    }
        //}
    }
}
