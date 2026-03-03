using UnityEngine;

namespace Solitaire.Services
{
    /// <summary>
    /// 存储服务：使用Unity的PlayerPrefs实现数据持久化，支持对象的序列化与反序列化。
    /// 实现IStorageService接口，提供基于键值对的数据保存和加载功能。
    /// 使用JsonUtility进行JSON序列化，适合保存简单的数据结构。
    /// 注意：PlayerPrefs适用于存储少量数据，对于大量数据或复杂结构建议使用其他方案。
    /// </summary>
    public class StorageService : IStorageService
    {
        /// <summary>
        /// 保存对象：将指定对象序列化为JSON并保存到PlayerPrefs。
        /// 对象必须可序列化（标记为[Serializable]或为Unity支持的类型）。
        /// 如果键为空或对象为空，则不会执行保存操作。
        /// </summary>
        /// <typeparam name="T">要保存的对象类型，必须可序列化</typeparam>
        /// <param name="key">用于标识数据的唯一键</param>
        /// <param name="obj">要保存的对象</param>
        public void Save<T>(string key, T obj)
        {
            // 错误处理：确保键不为空且对象不为空
            if (string.IsNullOrEmpty(key) || obj == null)
                return;

            // 将对象序列化为JSON字符串
            var json = JsonUtility.ToJson(obj);

            // 保存JSON字符串到PlayerPrefs并立即写入磁盘
            PlayerPrefs.SetString(key, json);
            PlayerPrefs.Save();
        }

        /// <summary>
        /// 加载对象：从PlayerPrefs读取JSON字符串并反序列化为指定类型的对象。
        /// 如果键不存在或数据损坏，则返回类型的默认值（对于引用类型为null，值类型为默认值）。
        /// </summary>
        /// <typeparam name="T">要加载的对象类型，必须与保存时的类型一致</typeparam>
        /// <param name="key">用于标识数据的唯一键</param>
        /// <returns>反序列化后的对象，如果加载失败则返回默认值</returns>
        public T Load<T>(string key)
        {
            // 错误处理：确保键不为空
            if (string.IsNullOrEmpty(key))
                return default;

            // 从PlayerPrefs读取JSON字符串
            var json = PlayerPrefs.GetString(key);

            // 将JSON字符串反序列化为对象
            return JsonUtility.FromJson<T>(json);
        }
    }
}