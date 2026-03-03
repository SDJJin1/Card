using System;
using System.Collections.Generic;
using Solitaire.Models;
using Solitaire.Services;
using Zenject;

namespace Solitaire.Commands
{
    /// <summary>
    /// 抽牌命令：从发牌堆（Stock）抽取指定数量（1张或3张）的牌到弃牌堆（Waste）。
    /// 实现命令模式，支持执行（Execute）与撤销（Undo）。
    /// 同时实现Zenject内存池接口，以提高对象重用性能。
    /// </summary>
    public class DrawCardCommand : ICommand, IDisposable, IPoolable<Pile, Pile, IMemoryPool>
    {
        // 依赖注入：音频服务，用于播放抽牌音效
        [Inject]
        private readonly IAudioService _audioService;

        // 存储本次命令涉及到的所有牌（用于撤销时恢复）
        private readonly List<Card> _cards = new(3);

        // 依赖注入：游戏选项，用于判断抽牌数量是1张还是3张
        [Inject]
        private readonly Options _options;
        
        // 发牌堆（牌源）
        private Pile _pileStock;
        // 弃牌堆（目标牌堆）
        private Pile _pileWaste;
        // Zenject内存池引用（用于对象回收）
        private IMemoryPool _pool;

        /// <summary>
        /// 执行抽牌操作
        /// </summary>
        public void Execute()
        {
            // 根据游戏选项决定抽牌数量（1张或3张）
            var count = _options.DrawThree.Value ? 3 : 1;

            // 循环抽取指定数量的牌
            for (var i = 0; i < count; i++)
            {
                // 从发牌堆获取最上面一张牌
                var card = _pileStock.TopCard();

                // 如果发牌堆已空，则终止抽牌
                if (card == null)
                    break;

                // 将牌面翻转（从背面变为正面）
                card.Flip();
                // 将牌添加到弃牌堆
                _pileWaste.AddCard(card);
                // 记录此牌，用于可能的撤销操作
                _cards.Add(card);
            }

            // 播放抽牌音效（音量50%）
            _audioService.PlaySfx(Audio.SfxDraw, 0.5f);
        }

        /// <summary>
        /// 撤销抽牌操作：将本次抽出的牌从弃牌堆移回发牌堆并翻转回背面
        /// </summary>
        public void Undo()
        {
            // 注意：必须按抽牌相反的顺序放回（后进先出）
            for (var i = _cards.Count - 1; i >= 0; i--)
            {
                var card = _cards[i];
                // 将牌翻转回背面
                card.Flip();
                // 将牌放回发牌堆
                _pileStock.AddCard(card);
                // 从记录列表中移除
                _cards.RemoveAt(i);
            }

            // 播放抽牌音效（与执行时一致）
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
            // 清空之前的牌记录，准备存储新的操作记录
            _cards.Clear();
        }

        /// <summary>
        /// Zenject工厂类占位符，用于创建DrawCardCommand实例
        /// </summary>
        public class Factory : PlaceholderFactory<Pile, Pile, DrawCardCommand> { }
    }
}
