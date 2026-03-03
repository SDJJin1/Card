using System;
using Solitaire.Models;
using Solitaire.Services;
using Zenject;

namespace Solitaire.Commands
{
    /// <summary>
    /// 移动牌命令：将一张牌（可能连带其下方的牌堆）从一个牌堆移动到另一个牌堆。
    /// 实现命令模式，支持执行与撤销，并处理移动过程中的计分和翻牌逻辑。
    /// 同时实现Zenject内存池接口以提高对象重用性能。
    /// </summary>
    public class MoveCardCommand : ICommand, IDisposable, IPoolable<Card, Pile, Pile, IMemoryPool>
    {
        // 依赖注入：音频服务，用于播放移动牌的音效
        [Inject]
        private readonly IAudioService _audioService;

        // 依赖注入：游戏配置，包含各类移动操作的得分规则
        [Inject]
        private readonly Game.Config _gameConfig;

        // 依赖注入：分数服务，用于更新游戏得分
        [Inject]
        private readonly IPointsService _pointsService;

        // 要移动的牌（移动操作的起始牌）
        private Card _card;
        // 源牌堆（牌从该牌堆移出）
        private Pile _pileSource;
        // 目标牌堆（牌移动到该牌堆）
        private Pile _pileTarget;
        // Zenject内存池引用（用于对象回收）
        private IMemoryPool _pool;

        // 标记在执行移动操作时，是否翻转了源牌堆（Tableau）的顶部牌（用于撤销时恢复）
        private bool _wasTopCardFlipped;
        

        /// <summary>
        /// 执行移动牌操作
        /// </summary>
        public void Execute()
        {
            // 判断是移动单张牌还是多张牌（从源牌堆的指定牌开始及其下方的所有牌）
            if (_pileSource.TopCard() == _card)
            {
                // 单张牌：直接将牌添加到目标牌堆
                _pileTarget.AddCard(_card);
            }
            else
            {
                // 多张牌：从源牌堆中分离出从指定牌开始的所有牌，然后移动到目标牌堆
                var cards = _pileSource.SplitAt(_card);
                _pileSource.RemoveCards(cards);
                _pileTarget.AddCards(cards);
            }

            // 计分逻辑：根据移动的源牌堆和目标牌堆类型给予相应分数
            if (_pileSource.IsWaste)
            {
                if (_pileTarget.IsTableau)
                    _pointsService.Add(_gameConfig.PointsWasteToTableau);
                else if (_pileTarget.IsFoundation)
                    _pointsService.Add(_gameConfig.PointsWasteToFoundation);
            }
            else if (_pileSource.IsTableau && _pileTarget.IsFoundation)
            {
                _pointsService.Add(_gameConfig.PointsTableauToFoundation);
            }
            else if (_pileSource.IsFoundation && _pileTarget.IsTableau)
            {
                _pointsService.Add(_gameConfig.PointsFoundationToTableau);
            }

            // 播放移动牌的音效（音量50%）
            _audioService.PlaySfx(Audio.SfxDraw, 0.5f);

            // 如果源牌堆是Tableau且移动后顶部牌是背面朝上，则将其翻转并给予翻牌分数
            var cardBelow = _pileSource.TopCard();

            if (_pileSource.IsTableau && cardBelow != null && !cardBelow.IsFaceUp.Value)
            {
                cardBelow.Flip();
                _wasTopCardFlipped = true;
                _pointsService.Add(_gameConfig.PointsTurnOverTableauCard);
            }
        }

        /// <summary>
        /// 撤销移动牌操作：将牌移回源牌堆，并恢复可能的分数和翻牌状态
        /// </summary>
        public void Undo()
        {
            // 如果执行时翻转了源牌堆的顶部牌，则在撤销时将其翻回背面并扣除相应分数
            var cardTop = _pileSource.TopCard();

            if (
                _pileSource.IsTableau
                && _wasTopCardFlipped
                && cardTop != null
                && cardTop.IsFaceUp.Value
            )
            {
                cardTop.Flip();
                _pointsService.Add(-_gameConfig.PointsTurnOverTableauCard);
            }

            // 撤销计分：扣除执行时获得的分数（通过添加负数实现）
            if (_pileSource.IsWaste)
            {
                if (_pileTarget.IsTableau)
                    _pointsService.Add(-_gameConfig.PointsWasteToTableau);
                else if (_pileTarget.IsFoundation)
                    _pointsService.Add(-_gameConfig.PointsWasteToFoundation);
            }
            else if (_pileSource.IsTableau && _pileTarget.IsFoundation)
            {
                _pointsService.Add(-_gameConfig.PointsTableauToFoundation);
            }
            else if (_pileSource.IsFoundation && _pileTarget.IsTableau)
            {
                _pointsService.Add(-_gameConfig.PointsFoundationToTableau);
            }

            // 播放移动牌的音效（与执行时一致）
            _audioService.PlaySfx(Audio.SfxDraw, 0.5f);

            // 将牌移回源牌堆（同样需要判断是单张牌还是多张牌）
            if (_pileTarget.TopCard() == _card)
            {
                // 单张牌：将牌移回源牌堆
                _pileSource.AddCard(_card);
            }
            else
            {
                // 多张牌：从目标牌堆分离出从指定牌开始的所有牌，然后移回源牌堆
                var cards = _pileTarget.SplitAt(_card);
                _pileTarget.RemoveCards(cards);
                _pileSource.AddCards(cards);
            }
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
            _card = null;
            _pileSource = null;
            _pileTarget = null;
            _pool = null;
        }

        /// <summary>
        /// 对象从内存池中生成时调用，初始化命令所需数据
        /// </summary>
        /// <param name="card">要移动的牌</param>
        /// <param name="pileSource">源牌堆</param>
        /// <param name="pileTarget">目标牌堆</param>
        /// <param name="pool">所属内存池</param>
        public void OnSpawned(Card card, Pile pileSource, Pile pileTarget, IMemoryPool pool)
        {
            _card = card;
            _pileSource = pileSource;
            _pileTarget = pileTarget;
            _pool = pool;
            _wasTopCardFlipped = false;
        }

        /// <summary>
        /// Zenject工厂类占位符，用于创建MoveCardCommand实例
        /// </summary>
        public class Factory : PlaceholderFactory<Card, Pile, Pile, MoveCardCommand> { }
    }
}
