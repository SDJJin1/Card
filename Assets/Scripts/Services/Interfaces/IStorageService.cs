namespace Solitaire.Services
{
    /// <summary>
    /// 存储服务接口：提供基本的数据保存和加载功能。
    /// 此接口为数据持久化提供抽象层，允许在不同的存储方案（如PlayerPrefs、文件系统、云存储等）之间切换。
    /// 具体的存储服务实现应注入到此接口，以实现游戏逻辑与数据持久化的解耦。
    /// 注意：存储的数据类型必须可序列化，以便在不同平台上进行保存和加载。
    /// </summary>
    public interface IStorageService
    {
        /// <summary>
        /// 保存对象到设备：将指定类型的对象序列化并保存到持久化存储中。
        /// 使用键值对的方式存储，每个对象对应一个唯一的键，用于后续加载时识别。
        /// 通常用于保存游戏设置、排行榜数据、游戏进度等。
        /// </summary>
        /// <typeparam name="T">要保存的对象的类型，必须可序列化</typeparam>
        /// <param name="key">对象的键，用于在加载时识别对应的数据</param>
        /// <param name="obj">要保存的对象，如果为null，则可能会清除该键对应的数据</param>
        void Save<T>(string key, T obj);

        /// <summary>
        /// 从设备加载对象：根据指定的键从持久化存储中加载并反序列化对象。
        /// 如果指定键不存在或数据损坏，则返回默认值（对于引用类型为null，值类型为默认值）。
        /// 通常用于加载之前保存的游戏设置、排行榜数据、游戏进度等。
        /// </summary>
        /// <typeparam name="T">要加载的对象的类型，必须与保存时的类型一致</typeparam>
        /// <param name="key">对象的键，用于识别要加载的数据</param>
        /// <returns>加载的对象，如果加载失败则返回默认值</returns>
        T Load<T>(string key);
    }
}