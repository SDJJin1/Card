using System;
using Solitaire.Models;
using Solitaire.Services;
using Zenject;

namespace Solitaire.Commands
{
    /// <summary>
    /// 重新填充发牌堆命令：将弃牌堆中的所有牌翻转回背面并移回发牌堆。
    /// 实现命令模式，支持执行与撤销，并根据游戏模式处理分数扣减。
    /// 同时实现Zenject内存池接口以提高对象重用性能。
    /// </summary>
    public class RefillStockCommand : ICommand, IDisposable, IPoolable<Pile, Pile, IMemoryPool>
    {
        // 依赖注入：音频服务，用于播放重新填充音效
        [Inject]
        private readonly IAudioService _audioService;

        // 依赖注入：游戏配置，包含重新填充操作的分数规则
        [Inject]
        private readonly Game.Config _gameConfig;

        // 依赖注入：游戏选项，用于判断当前抽牌模式
        [Inject]
        private readonly Options _options;

        // 依赖注入：分数服务，用于更新游戏得分
        [Inject]
        private readonly IPointsService _pointsService;

        // 发牌堆（目标牌堆，弃牌堆的牌将移到此堆）
        private Pile _pileStock;
        // 弃牌堆（源牌堆，从此堆取牌）
        private Pile _pileWaste;
        // 在执行操作前保存的分数，用于撤销时恢复（单张抽牌模式下）
        private int _points;
        // Zenject内存池引用（用于对象回收）
        private IMemoryPool _pool;

        /// <summary>
        /// 执行重新填充发牌堆操作
        /// </summary>
        public void Execute()
        {
            // 循环处理弃牌堆中的所有牌，直到弃牌堆为空
            Card topCard;
            while ((topCard = _pileWaste.TopCard()) != null)
            {
                // 将牌翻转回背面
                topCard.Flip();
                // 将牌添加到发牌堆
                _pileStock.AddCard(topCard);
            }

            // 如果当前不是"抽三张"模式，则在重新填充时扣除分数
            if (!_options.DrawThree.Value)
            {
                // 保存当前分数，用于撤销时恢复
                _points = _pointsService.Points.Value;
                // 根据游戏配置扣除重新填充的分数
                _pointsService.Add(_gameConfig.PointsRecycleWaste);
            }

            // 播放重新填充的音效（音量50%）
            _audioService.PlaySfx(Audio.SfxDraw, 0.5f);
        }

        /// <summary>
        /// 撤销重新填充发牌堆操作：将发牌堆中的所有牌翻转回正面并移回弃牌堆
        /// </summary>
        public void Undo()
        {
            // 循环处理发牌堆中的所有牌，直到发牌堆为空
            Card topCard;
            while ((topCard = _pileStock.TopCard()) != null)
            {
                // 将牌翻转回正面
                topCard.Flip();
                // 将牌添加到弃牌堆
                _pileWaste.AddCard(topCard);
            }

            // 如果当前不是"抽三张"模式，则恢复执行前的分数
            if (!_options.DrawThree.Value)
                _pointsService.Set(_points);

            // 播放重新填充的音效（与执行时一致）
            _audioService.PlaySfx(Audio.SfxDraw, 0.5f);
        }

        /// <summary>
        /// 释放命令对象，将其归还给内存池
        /// </summary>
        public void Dispose()
        {
            _pool.Despawn(this);
        }

        /// <summary>
        /// 对象从内存池中取出时被回收后调用，清理引用
        /// </summary>
        public void OnDespawned()
        {
            _pileStock = null;
            _pileWaste = null;
            _pool = null;
        }

        /// <summary>
        /// 对象从内存池中生成时调用，初始化命令所需数据
        /// </summary>
        /// <param name="pileStock">发牌堆</param>
        /// <param name="pileWaste">弃牌堆</param>
        /// <param name="pool">所属内存池</param>
        public void OnSpawned(Pile pileStock, Pile pileWaste, IMemoryPool pool)
        {
            _pileStock = pileStock;
            _pileWaste = pileWaste;
            _pool = pool;
            _points = 0;
        }

        /// <summary>
        /// Zenject工厂类占位符，用于创建RefillStockCommand实例
        /// </summary>
        public class Factory : PlaceholderFactory<Pile, Pile, RefillStockCommand> { }
    }
}
