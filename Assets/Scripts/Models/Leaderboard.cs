using System;
using System.Collections.Generic;
using System.Linq;
using Solitaire.Helpers;
using Solitaire.Services;
using UniRx;

namespace Solitaire.Models
{
    /// <summary>
    /// 排行榜管理器：管理游戏高分记录，支持添加、保存、加载和显示排行榜数据。
    /// 继承自DisposableEntity，自动管理响应式集合的生命周期。
    /// 实现IComparer<Leaderboard.Item>接口，用于排序排行榜条目。
    /// </summary>
    public class Leaderboard : DisposableEntity, IComparer<Leaderboard.Item>
    {
        // 常量定义
        private const string StorageKey = "Leaderboard";  // 存储键名，用于持久化保存
        private const int MaxCount = 9;                   // 排行榜最大显示条目数
        
        
        // 依赖注入：游戏状态，用于控制弹窗关闭时的状态恢复
        private readonly GameState _gameState;
        
        // 依赖注入：游戏弹窗状态，用于控制排行榜弹窗的显示和隐藏
        private readonly GamePopup _gamePopup;
        
        // 依赖注入：存储服务，用于排行榜数据的持久化读写
        private readonly IStorageService _storageService;

        /// <summary>
        /// 构造函数：初始化排行榜，设置响应式集合和关闭命令
        /// </summary>
        /// <param name="gameState">游戏状态实例</param>
        /// <param name="gamePopup">游戏弹窗状态实例</param>
        /// <param name="storageService">存储服务实例</param>
        public Leaderboard(GameState gameState, GamePopup gamePopup, IStorageService storageService)
        {
            _gameState = gameState;
            _gamePopup = gamePopup;
            _storageService = storageService;

            // 初始化响应式集合，用于存储排行榜条目
            Items = new ReactiveCollection<Item>();
            
            // 关闭命令：仅在排行榜弹窗打开时可用
            CloseCommand = new ReactiveCommand(
                gamePopup.State.Select(s => s == Game.Popup.Leaderboard)
            );
            CloseCommand.Subscribe(_ => Close()).AddTo(this);
        }

        // 公共属性
        public ReactiveCollection<Item> Items { get; }  // 响应式排行榜条目集合
        public ReactiveCommand CloseCommand { get; }     // 关闭排行榜弹窗的命令

        /// <summary>
        /// 比较两个排行榜条目：按分数降序排序，分数相同时按日期升序排序
        /// </summary>
        /// <param name="x">第一个条目</param>
        /// <param name="y">第二个条目</param>
        /// <returns>比较结果</returns>
        public int Compare(Item x, Item y)
        {
            return x.CompareTo(y);
        }

        /// <summary>
        /// 添加新条目到排行榜：自动排序并限制最大条目数
        /// </summary>
        /// <param name="leaderboardItem">要添加的新条目</param>
        public void Add(Item leaderboardItem)
        {
            // 将新条目添加到原始列表
            var originalList = Items.ToList();
            originalList.Add(leaderboardItem);

            // 对列表进行排序（降序）并取前MaxCount个条目
            var orderedList = originalList.OrderByDescending(x => x, this).Take(MaxCount).ToList();

            // 更新排行榜显示
            if (orderedList != null)
                UpdateLeaderboard(orderedList);
        }

        /// <summary>
        /// 保存排行榜数据到持久化存储
        /// </summary>
        public void Save()
        {
            var leaderboard = new Data { Items = Items.ToList() };

            // 使用存储服务将数据保存到设备
            _storageService.Save(StorageKey, leaderboard);
        }

        /// <summary>
        /// 从持久化存储加载排行榜数据
        /// </summary>
        public void Load()
        {
            // 使用存储服务从设备加载数据
            var leaderboard = _storageService.Load<Data>(StorageKey);

            // 如果加载成功，更新排行榜显示
            if (leaderboard != null)
                UpdateLeaderboard(leaderboard.Items);
        }

        /// <summary>
        /// 更新排行榜显示：用新的条目列表替换当前列表
        /// </summary>
        /// <param name="items">新的排行榜条目列表</param>
        private void UpdateLeaderboard(IList<Item> items)
        {
            // 错误处理：确保传入的列表不为空
            if (items == null)
                return;

            // 清空当前的响应式集合
            Items.Clear();

            // 逐个添加新条目到响应式集合
            for (var i = 0; i < items.Count; i++)
                Items.Add(items[i]);
        }

        /// <summary>
        /// 关闭排行榜弹窗：根据当前游戏状态决定恢复游戏还是保持当前状态
        /// </summary>
        private void Close()
        {
            if (_gameState.State.Value == Game.State.Paused)
            {
                // 如果游戏处于暂停状态，则恢复游戏并关闭弹窗
                _gameState.State.Value = Game.State.Playing;
                _gamePopup.State.Value = Game.Popup.None;
            }
            else
            {
                // 如果游戏未暂停（如在主界面），则仅关闭弹窗
                _gamePopup.State.Value = Game.Popup.None;
            }
        }

        /// <summary>
        /// 排行榜条目类：表示一条高分记录
        /// </summary>
        [Serializable]
        public class Item : IComparable<Item>
        {
            public int Points;     // 分数
            public string Date;    // 日期字符串，格式为"HH:mm MM/dd/yyyy"

            /// <summary>
            /// 比较当前条目与另一条目：用于排序
            /// </summary>
            /// <param name="other">另一条目</param>
            /// <returns>比较结果</returns>
            public int CompareTo(Item other)
            {
                // 首先按分数比较
                var comparePoints = Points.CompareTo(other.Points);

                if (comparePoints == 0)
                    // 分数相同时按日期比较
                    return Date.CompareTo(other.Date);

                return comparePoints;
            }
        }

        /// <summary>
        /// 排行榜数据类：用于序列化/反序列化排行榜数据
        /// </summary>
        [Serializable]
        public class Data
        {
            public List<Item> Items;  // 排行榜条目列表
        }
    }
}
