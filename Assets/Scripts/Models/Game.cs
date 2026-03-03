using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using Solitaire.Commands;
using Solitaire.Helpers;
using Solitaire.Services;
using UniRx;
using Zenject;
using Random = UnityEngine.Random;

namespace Solitaire.Models
{
    /// <summary>
    /// 游戏核心控制器：管理整个纸牌游戏的流程、状态、规则和用户交互。
    /// 继承自DisposableEntity，统一管理订阅资源的生命周期。
    /// 负责初始化游戏、处理卡牌移动、检测胜利条件等核心逻辑。
    /// </summary>
    public class Game : DisposableEntity
    {
        /// <summary>
        /// 弹窗类型枚举：定义游戏中可能出现的各种弹窗状态
        /// </summary>
        public enum Popup
        {
            None,          // 无弹窗
            Match,         // 匹配弹窗
            Options,       // 选项弹窗
            Leaderboard    // 排行榜弹窗
        }

        /// <summary>
        /// 游戏状态枚举：定义游戏的不同阶段
        /// </summary>
        public enum State
        {
            Home,     // 主菜单/开始界面
            Dealing,  // 发牌中
            Playing,  // 游戏中
            Paused,   // 暂停中
            Win       // 胜利状态
        }

        // 依赖注入：音频服务，用于播放游戏音效
        [Inject]
        private readonly IAudioService _audioService;

        // 依赖注入：卡牌配置，包含动画持续时间等设置
        [Inject]
        private readonly Card.Config _cardConfig;

        // 依赖注入：卡牌生成器，用于创建和管理卡牌实例
        [Inject]
        private readonly ICardSpawner _cardSpawner;

        // 依赖注入：命令服务，用于管理命令的执行和撤销
        [Inject]
        private readonly ICommandService _commandService;

        // 依赖注入：抽牌命令工厂，用于创建抽牌命令实例
        [Inject]
        private readonly DrawCardCommand.Factory _drawCardCommandFactory;

        // 依赖注入：游戏弹窗状态管理
        [Inject]
        private readonly GamePopup _gamePopup;

        // 依赖注入：游戏状态管理
        [Inject]
        private readonly GameState _gameState;

        // 依赖注入：提示服务，用于提供游戏提示
        [Inject]
        private readonly IHintService _hintService;

        // 依赖注入：排行榜管理
        [Inject]
        private readonly Leaderboard _leaderboard;

        // 依赖注入：移动卡牌命令工厂，用于创建移动卡牌命令实例
        [Inject]
        private readonly MoveCardCommand.Factory _moveCardCommandFactory;

        // 依赖注入：移动计数服务，用于记录游戏移动次数
        [Inject]
        private readonly IMovesService _movesService;

        // 依赖注入：分数服务，用于管理游戏得分
        [Inject]
        private readonly IPointsService _pointsService;

        // 依赖注入：重新填充发牌堆命令工厂，用于创建重新填充命令实例
        [Inject]
        private readonly RefillStockCommand.Factory _refillStockCommandFactory;

        /// <summary>
        /// 构造函数：初始化游戏状态和命令
        /// </summary>
        public Game()
        {
            // 响应式属性：标记游戏是否已经开始
            HasStarted = new BoolReactiveProperty(false);

            // 重新开始命令：点击后执行Restart方法
            RestartCommand = new ReactiveCommand();
            RestartCommand.Subscribe(_ => Restart()).AddTo(this);

            // 新游戏命令：点击后执行NewMatch方法
            NewMatchCommand = new ReactiveCommand();
            NewMatchCommand.Subscribe(_ => NewMatch()).AddTo(this);

            // 继续游戏命令：只在游戏已开始时可用，点击后执行Continue方法
            ContinueCommand = new ReactiveCommand(HasStarted);
            ContinueCommand.Subscribe(_ => Continue()).AddTo(this);
        }

        // 公共属性
        public BoolReactiveProperty HasStarted { get; }          // 游戏是否已开始
        public ReactiveCommand RestartCommand { get; }           // 重新开始命令
        public ReactiveCommand NewMatchCommand { get; }          // 新游戏命令
        public ReactiveCommand ContinueCommand { get; }          // 继续游戏命令

        // 游戏牌堆引用
        public Pile PileStock { get; private set; }               // 发牌堆
        public Pile PileWaste { get; private set; }               // 弃牌堆
        public IList<Pile> PileFoundations { get; private set; }  // 基础牌堆列表（4个）
        public IList<Pile> PileTableaus { get; private set; }     // 桌面牌堆列表（7个）
        public IList<Card> Cards { get; private set; }            // 所有卡牌列表（52张）

        /// <summary>
        /// 初始化游戏：设置牌堆引用并生成卡牌
        /// </summary>
        /// <param name="pileStock">发牌堆</param>
        /// <param name="pileWaste">弃牌堆</param>
        /// <param name="pileFoundations">基础牌堆列表</param>
        /// <param name="pileTableaus">桌面牌堆列表</param>
        public void Init(
            Pile pileStock,
            Pile pileWaste,
            IList<Pile> pileFoundations,
            IList<Pile> pileTableaus
        )
        {
            PileStock = pileStock;
            PileWaste = pileWaste;
            PileFoundations = pileFoundations;
            PileTableaus = pileTableaus;

            SpawnCards();        // 生成所有卡牌
            LoadLeaderboard();   // 加载排行榜数据
        }

        /// <summary>
        /// 重新填充发牌堆：当发牌堆为空时，将弃牌堆的所有牌翻转并移回发牌堆
        /// </summary>
        public void RefillStock()
        {
            // 条件检查：发牌堆必须为空且弃牌堆必须有牌
            if (PileStock.HasCards || !PileWaste.HasCards)
            {
                PlayErrorSfx();  // 播放错误音效
                return;
            }

            // 创建并执行重新填充命令，记录移动次数
            var command = _refillStockCommandFactory.Create(PileStock, PileWaste);
            command.Execute();
            _commandService.Add(command);
            _movesService.Increment();
        }

        /// <summary>
        /// 移动卡牌：将指定卡牌移动到目标牌堆（如果目标为null则尝试查找有效移动）
        /// </summary>
        /// <param name="card">要移动的卡牌</param>
        /// <param name="pile">目标牌堆（如果为null则使用提示服务查找）</param>
        public void MoveCard(Card card, Pile pile)
        {
            if (card == null)
                return;

            // 如果未指定目标牌堆，则使用提示服务查找有效移动
            if (pile == null)
                pile = _hintService.FindValidMove(card);

            // 如果找不到有效移动，播放错误音效并返回
            if (pile == null)
            {
                PlayErrorSfx();
                return;
            }

            // 创建并执行移动卡牌命令，记录移动次数
            var command = _moveCardCommandFactory.Create(card, card.Pile, pile);
            command.Execute();
            _commandService.Add(command);
            _movesService.Increment();
        }

        /// <summary>
        /// 抽取卡牌：从发牌堆抽取指定数量的牌到弃牌堆
        /// </summary>
        public void DrawCard()
        {
            // 创建并执行抽牌命令，记录移动次数
            var command = _drawCardCommandFactory.Create(PileStock, PileWaste);
            command.Execute();
            _commandService.Add(command);
            _movesService.Increment();
        }

        /// <summary>
        /// 播放错误音效：当用户操作无效时调用
        /// </summary>
        public void PlayErrorSfx()
        {
            _audioService.PlaySfx(Audio.SfxError, 0.5f);
        }


        /// <summary>
        /// 检测胜利条件：检查是否满足游戏胜利的所有条件
        /// </summary>
        public void DetectWinCondition()
        {
            // 条件1：所有桌面牌堆的卡牌必须全部翻面（正面朝上）
            for (var i = 0; i < PileTableaus.Count; i++)
            {
                var pileTableau = PileTableaus[i];

                for (var j = 0; j < pileTableau.Cards.Count; j++)
                    if (!pileTableau.Cards[j].IsFaceUp.Value)
                        return;
            }

            // 条件2：发牌堆和弃牌堆必须为空
            if (PileStock.HasCards || PileWaste.HasCards)
                return;

            // 满足所有胜利条件，开始胜利流程
            WinAsync().Forget();
        }

        /// <summary>
        /// 尝试显示提示：显示下一步可能的移动
        /// </summary>
        public async UniTask TryShowHintAsync()
        {
            // 尝试从提示服务获取提示
            var hint = _hintService.GetHint();

            if (hint == null)
                return;

            // 创建提示卡牌及其上方所有卡牌的副本（用于动画显示）
            var pile = hint.Pile;
            var cardsToCopy = hint.Card.Pile.SplitAt(hint.Card);
            var copies = _cardSpawner.MakeCopies(cardsToCopy);

            // 初始化副本的位置和渲染顺序，但不添加到牌堆中
            for (var i = 0; i < copies.Count; i++)
            {
                var copy = copies[i];
                var index = pile.Cards.Count + i;
                copy.Card.Order.Value = index;

                // 计算位置（基于牌堆的布局规则）
                var count = pile.Cards.Count + 1 + i;
                var prevCard =
                    i > 0
                        ? copies[i - 1].Card
                        : pile.HasCards
                            ? pile.Cards[index - 1]
                            : null;
                copy.Card.Position.Value = pile.CalculateCardPosition(index, count, prevCard);
            }

            _audioService.PlaySfx(Audio.SfxHint, 0.5f);

            // 等待动画完成
            var delayMs = (int)(_cardConfig.AnimationDuration * 1000) + 50;
            await UniTask.Delay(delayMs);

            // 销毁所有副本
            for (var i = 0; i < copies.Count; i++)
                _cardSpawner.Despawn(copies[i]);

            await UniTask.Delay(delayMs);
        }

        /// <summary>
        /// 重置游戏状态：将所有牌堆、卡牌和服务恢复到初始状态
        /// </summary>
        private void Reset()
        {
            // 重置所有牌堆
            PileStock.Reset();
            PileWaste.Reset();

            for (var i = 0; i < PileFoundations.Count; i++)
                PileFoundations[i].Reset();

            for (var i = 0; i < PileTableaus.Count; i++)
                PileTableaus[i].Reset();

            // 重置所有卡牌
            for (var i = 0; i < Cards.Count; i++)
                Cards[i].Reset(PileStock.Position);

            // 重置服务
            _movesService.Reset();
            _pointsService.Reset();
            _commandService.Reset();

            // 更新游戏状态
            HasStarted.Value = true;
            _gamePopup.State.Value = Popup.None;
        }

        /// <summary>
        /// 洗牌：使用Fisher-Yates算法随机打乱卡牌顺序
        /// </summary>
        private void ShuffleCards()
        {
            // 注释中提到了另一种洗牌方法（按GUID排序），但实际使用Fisher-Yates算法

            // Fisher-Yates洗牌算法
            for (var i = Cards.Count - 1; i > 0; i--)
            {
                var n = Random.Range(0, i + 1);
                var temp = Cards[i];
                Cards[i] = Cards[n];
                Cards[n] = temp;
            }
        }

        /// <summary>
        /// 发牌流程：按纸牌游戏规则将牌发到桌面牌堆
        /// </summary>
        private async UniTask DealAsync()
        {
            // 切换到发牌状态
            _gameState.State.Value = State.Dealing;
            var delayMs = (int)(_cardConfig.AnimationDuration * 1000) + 50;

            // 播放洗牌音效并等待
            _audioService.PlaySfx(Audio.SfxShuffle, 0.5f);
            await UniTask.Delay(delayMs);

            // 将所有卡牌添加到发牌堆
            PileStock.AddCards(Cards);

            // 播放发牌音效并等待
            _audioService.PlaySfx(Audio.SfxDeal, 1.0f);
            await UniTask.Delay(delayMs);

            // 按纸牌游戏规则发牌到桌面牌堆：第i个牌堆放i+1张牌，最后一张翻面
            for (var i = 0; i < PileTableaus.Count; i++)
            for (var j = 0; j < i + 1; j++)
            {
                var topCard = PileStock.TopCard();
                PileTableaus[i].AddCard(topCard);

                if (j == i)
                    topCard.Flip();

                await UniTask.DelayFrame(3);  // 每张牌之间短暂延迟，形成动画效果
            }

            // 切换到游戏状态
            _gameState.State.Value = State.Playing;
        }

        /// <summary>
        /// 胜利流程：自动将所有桌面牌堆的卡牌移动到基础牌堆
        /// </summary>
        private async UniTask WinAsync()
        {
            // 切换到胜利状态
            _gameState.State.Value = State.Win;
            HasStarted.Value = false;

            int cardsInTableaus;

            // 循环直到所有桌面牌堆为空
            do
            {
                cardsInTableaus = 0;

                // 检查每个桌面牌堆
                for (var i = 0; i < PileTableaus.Count; i++)
                {
                    var pileTableau = PileTableaus[i];
                    var topCard = pileTableau.TopCard();
                    cardsInTableaus += pileTableau.Cards.Count;

                    // 跳过空牌堆
                    if (topCard == null)
                        continue;

                    // 检查卡牌是否可以移动到基础牌堆
                    var pileFoundation = _hintService.CheckPilesForMove(PileFoundations, topCard);

                    if (pileFoundation == null)
                        continue;

                    // 移动卡牌到基础牌堆
                    MoveCard(topCard, pileFoundation);
                    await UniTask.DelayFrame(3);  // 每张牌之间短暂延迟
                }
            } while (cardsInTableaus > 0);

            // 添加分数并保存到排行榜
            AddPointsAndSaveLeaderboard();
        }

        /// <summary>
        /// 重新开始：重置游戏并重新发牌（不洗牌）
        /// </summary>
        private void Restart()
        {
            Reset();
            DealAsync().Forget();
        }

        /// <summary>
        /// 新游戏：重置游戏、洗牌并重新发牌
        /// </summary>
        private void NewMatch()
        {
            Reset();
            ShuffleCards();
            DealAsync().Forget();
        }

        /// <summary>
        /// 继续游戏：从暂停状态恢复游戏
        /// </summary>
        private void Continue()
        {
            _gameState.State.Value = State.Playing;
            _gamePopup.State.Value = Popup.None;
        }

        /// <summary>
        /// 生成所有卡牌：通过卡牌生成器创建一副完整的52张牌
        /// </summary>
        private void SpawnCards()
        {
            _cardSpawner.SpawnAll();
            Cards = _cardSpawner.Cards.Select(c => c.Card).ToList();
        }

        /// <summary>
        /// 添加分数并保存排行榜：将当前分数和日期保存到排行榜
        /// </summary>
        private void AddPointsAndSaveLeaderboard()
        {
            var item = new Leaderboard.Item
            {
                Points = _pointsService.Points.Value,
                Date = DateTime.Now.ToString("HH:mm MM/dd/yyyy")
            };

            _leaderboard.Add(item);
            _leaderboard.Save();
        }

        /// <summary>
        /// 加载排行榜：从持久化存储中加载排行榜数据
        /// </summary>
        private void LoadLeaderboard()
        {
            _leaderboard.Load();
        }

        /// <summary>
        /// 游戏配置类：通过ScriptableObject在编辑器中配置游戏得分规则
        /// </summary>
        [Serializable]
        public class Config
        {
            public int PointsWasteToTableau = 5;           // 从弃牌堆移动到桌面牌堆的得分
            public int PointsWasteToFoundation = 10;       // 从弃牌堆移动到基础牌堆的得分
            public int PointsTableauToFoundation = 10;     // 从桌面牌堆移动到基础牌堆的得分
            public int PointsTurnOverTableauCard = 5;      // 翻开桌面牌堆卡牌的得分
            public int PointsFoundationToTableau = -15;    // 从基础牌堆移动到桌面牌堆的扣分
            public int PointsRecycleWaste = -100;          // 重新填充发牌堆的扣分
        }
    }
}
