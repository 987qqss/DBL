using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace 基础设施层.Interface
{
    public interface IJsonSerializer
    {
        string Serialize<T>(T value, JsonSerializerOptions? options = null);
        T? Deserialize<T>(string json, JsonSerializerOptions? options = null);
        bool TryDeserialize<T>(string json, out T? result, JsonSerializerOptions? options = null);
        void SaveToFile<T>(T value, string filePath, JsonSerializerOptions? options = null);
        T? LoadFromFile<T>(string filePath, JsonSerializerOptions? options = null);
        Task SaveToFileAsync<T>(T value, string filePath, JsonSerializerOptions? options = null);
        Task<T?> LoadFromFileAsync<T>(string filePath, JsonSerializerOptions? options = null);
    }
}
