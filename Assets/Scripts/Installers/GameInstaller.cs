using DG.Tweening;
using Solitaire.Commands;
using Solitaire.Models;
using Solitaire.Presenters;
using Solitaire.Services;
using UnityEngine;
using Zenject;

namespace Solitaire.Installers
{
    /// <summary>
    /// 游戏核心安装器：配置Zenject依赖注入容器的所有核心绑定。
    /// 继承自MonoInstaller，作为场景中的MonoBehaviour组件运行。
    /// 负责初始化应用程序设置和注册游戏的所有服务和组件。
    /// </summary>
    public class GameInstaller : MonoInstaller
    {
        // 卡牌预制体：用于从对象池实例化卡牌视图
        [SerializeField]
        private GameObject _cardPrefab;

        /// <summary>
        /// Awake生命周期：在依赖注入绑定前执行初始化设置
        /// </summary>
        private void Awake()
        {
            // 应用程序初始化设置
            Application.targetFrameRate = 60;             // 设置目标帧率为60FPS
            Screen.sleepTimeout = SleepTimeout.NeverSleep; // 防止屏幕休眠
            DOTween.Init();                               // 初始化DOTween动画系统
        }

        /// <summary>
        /// 安装绑定：配置Zenject容器的所有依赖绑定
        /// 这是Zenject框架的核心方法，在容器启动时自动调用
        /// </summary>
        public override void InstallBindings()
        {
            InstallServices();    // 安装游戏服务
            InstallGame();        // 安装游戏模型和状态
            InstallPiles();       // 安装牌堆相关绑定
            InstallCards();       // 安装卡牌相关绑定
            InstallCommands();    // 安装命令系统绑定
        }

        /// <summary>
        /// 安装游戏服务：绑定所有游戏服务为单例
        /// 服务是游戏的核心逻辑处理组件
        /// </summary>
        private void InstallServices()
        {
            Container.BindInterfacesAndSelfTo<CommandService>().AsSingle();        // 命令管理服务
            Container.BindInterfacesAndSelfTo<DragAndDropHandler>().AsSingle();    // 拖放处理服务
            Container.BindInterfacesAndSelfTo<MovesService>().AsSingle();           // 移动计数服务
            Container.BindInterfacesAndSelfTo<PointsService>().AsSingle();          // 分数管理服务
            Container.BindInterfacesAndSelfTo<HintService>().AsSingle();            // 提示系统服务
            Container.BindInterfacesAndSelfTo<OrientationService>().AsSingle();     // 屏幕方向服务
            Container.BindInterfacesAndSelfTo<AudioService>().AsSingle();           // 音频播放服务
            Container.BindInterfacesAndSelfTo<AdService>().AsSingle();              // 广告管理服务
            Container.BindInterfacesAndSelfTo<StorageService>().AsSingle();         // 数据存储服务
        }

        /// <summary>
        /// 安装游戏核心模型和状态：绑定游戏的核心数据模型
        /// 这些模型管理游戏的状态、配置和用户交互
        /// </summary>
        private void InstallGame()
        {
            Container.Bind<Game>().AsSingle();                // 游戏主控制器
            Container.Bind<GameState>().AsSingle();           // 游戏状态管理
            Container.Bind<GamePopup>().AsSingle();           // 弹窗管理
            Container.Bind<GameControls>().AsSingle();        // 游戏控制管理
            Container.Bind<OrientationState>().AsSingle();   // 屏幕方向状态
            Container.Bind<Options>().AsSingle();             // 游戏选项设置
            Container.Bind<Leaderboard>().AsSingle();         // 排行榜管理
        }

        /// <summary>
        /// 安装牌堆相关绑定：配置牌堆的创建方式
        /// 每次请求Pile时创建新实例
        /// </summary>
        private void InstallPiles()
        {
            Container.Bind<Pile>().AsTransient();  // 牌堆模型，每次注入时创建新实例
        }

        /// <summary>
        /// 安装卡牌相关绑定：配置卡牌模型、生成器和对象池
        /// 使用对象池优化卡牌的创建和销毁性能
        /// </summary>
        private void InstallCards()
        {
            Container.Bind<Card>().AsTransient();  // 卡牌模型，每次注入时创建新实例
            Container.BindInterfacesAndSelfTo<CardSpawner>().AsSingle();  // 卡牌生成器
            
            // 配置CardPresenter的对象池工厂
            Container
                .BindFactory<Card.Suits, Card.Types, CardPresenter, CardPresenter.Factory>()
                .FromMonoPoolableMemoryPool(x =>
                    x.WithInitialSize(52)  // 初始池大小为一副牌的数量
                        .FromComponentInNewPrefab(_cardPrefab)  // 从预制体创建实例
                        .UnderTransformGroup("CardPool")  // 在场景中创建CardPool分组管理
                );
        }

        /// <summary>
        /// 安装命令系统绑定：配置所有命令类型的对象池
        /// 使用内存池优化命令对象的创建性能
        /// </summary>
        private void InstallCommands()
        {
            // 抽牌命令工厂：从对象池获取实例，初始256个，按需倍增
            Container
                .BindFactory<Pile, Pile, DrawCardCommand, DrawCardCommand.Factory>()
                .FromPoolableMemoryPool(x => x.WithInitialSize(256).ExpandByDoubling());
            
            // 移动卡牌命令工厂：从对象池获取实例，初始256个，按需倍增
            Container
                .BindFactory<Card, Pile, Pile, MoveCardCommand, MoveCardCommand.Factory>()
                .FromPoolableMemoryPool(x => x.WithInitialSize(256).ExpandByDoubling());
            
            // 重新填充发牌堆命令工厂：从对象池获取实例，初始16个，按需倍增
            Container
                .BindFactory<Pile, Pile, RefillStockCommand, RefillStockCommand.Factory>()
                .FromPoolableMemoryPool(x => x.WithInitialSize(16).ExpandByDoubling());
        }
    }
}
