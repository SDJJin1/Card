using System;
using System.Collections.Generic;
using NSubstitute;
using NUnit.Framework;
using Solitaire.Models;
using Solitaire.Services;
using Zenject;

namespace Solitaire.Tests
{
    /// <summary>
    /// 排行榜单元测试：验证Leaderboard类的各项功能和行为。
    /// 继承自ZenjectUnitTestFixture，支持依赖注入的单元测试。
    /// 使用NSubstitute模拟存储服务，隔离测试环境。
    /// </summary>
    [TestFixture]
    public class LeaderboardTest : ZenjectUnitTestFixture
    {
        /// <summary>
        /// 公共安装方法：在每个测试用例运行前设置依赖注入容器。
        /// 绑定Leaderboard、GameState、GamePopup为单例，并使用NSubstitute模拟IStorageService。
        /// 将测试类中的字段注入绑定实例。
        /// </summary>
        [SetUp]
        public void CommonInstall()
        {
            Container.Bind<Leaderboard>().AsSingle();
            Container.Bind<GameState>().AsSingle();
            Container.Bind<GamePopup>().AsSingle();
            Container.Bind<IStorageService>().FromSubstitute(); // 使用模拟的存储服务
            Container.Inject(this);
        }

        // 通过依赖注入获取测试对象
        [Inject]
        readonly Leaderboard _leaderboard;      // 排行榜实例

        [Inject]
        readonly GameState _gameState;          // 游戏状态实例

        [Inject]
        readonly GamePopup _gamePopup;          // 游戏弹窗状态实例

        [Inject]
        readonly IStorageService _storageService; // 模拟的存储服务实例

        // 测试数据：模拟的排行榜数据，包含3个条目，按分数降序排列
        readonly Leaderboard.Data _testLeaderboard =
            new()
            {
                Items = new List<Leaderboard.Item>()
                {
                    new Leaderboard.Item()
                    {
                        Points = 1230,  // 最高分
                        Date = DateTime.Now.AddDays(-2).ToString("HH:mm, MM/dd/yyyy")
                    },
                    new Leaderboard.Item()
                    {
                        Points = 150,   // 中等分数
                        Date = DateTime.Now.AddDays(-1).ToString("HH:mm, MM/dd/yyyy")
                    },
                    new Leaderboard.Item()
                    {
                        Points = 90,    // 最低分
                        Date = DateTime.Now.ToString("HH:mm, MM/dd/yyyy")
                    },
                }
            };

        /// <summary>
        /// 测试：验证排行榜创建时是否正确初始化Items列表
        /// 确保Items列表不为null，以便后续添加条目
        /// </summary>
        [Test]
        public void Should_InitializeItems_When_Created()
        {
            Assert.That(_leaderboard.Items != null);
        }

        /// <summary>
        /// 测试：验证排行榜创建时是否正确初始化CloseCommand
        /// 确保CloseCommand不为null，且初始状态下不可执行（弹窗未打开）
        /// </summary>
        [Test]
        public void Should_InitializeCloseCommand_When_Created()
        {
            Assert.That(_leaderboard.CloseCommand != null);
            Assert.That(_leaderboard.CloseCommand.CanExecute.Value == false);
        }

        /// <summary>
        /// 测试：验证当弹窗状态为Leaderboard时，CloseCommand应变为可执行
        /// 测试命令的可用性条件绑定是否正确
        /// </summary>
        [Test]
        public void Should_BeAbleToExecuteCloseCommand_When_PopupStateIsLeaderboard()
        {
            _gamePopup.State.Value = Game.Popup.Leaderboard;

            Assert.That(_leaderboard.CloseCommand.CanExecute.Value == true);
        }

        /// <summary>
        /// 测试：验证在游戏暂停状态下执行关闭命令的行为
        /// 应关闭排行榜弹窗并将游戏状态恢复为Playing
        /// 这是排行榜在游戏内暂停时被打开的场景
        /// </summary>
        [Test]
        public void Should_ClosePopupAndContinuePlaying_When_ExecutingCloseInPausedAppState()
        {
            _gamePopup.State.Value = Game.Popup.Leaderboard;
            _gameState.State.Value = Game.State.Paused;

            _leaderboard.CloseCommand.Execute();

            Assert.That(_gamePopup.State.Value == Game.Popup.None);
            Assert.That(_gameState.State.Value == Game.State.Playing);
        }

        /// <summary>
        /// 测试：验证在主界面状态下执行关闭命令的行为
        /// 应仅关闭排行榜弹窗，游戏状态保持Home不变
        /// 这是排行榜从主界面被打开的场景
        /// </summary>
        [Test]
        public void Should_ClosePopup_When_ExecutingCloseInHomeAppState()
        {
            _gamePopup.State.Value = Game.Popup.Leaderboard;
            _gameState.State.Value = Game.State.Home;

            _leaderboard.CloseCommand.Execute();

            Assert.That(_gamePopup.State.Value == Game.Popup.None);
            Assert.That(_gameState.State.Value == Game.State.Home);
        }

        /// <summary>
        /// 测试：验证添加新条目时排行榜是否正确排序
        /// 倒序添加测试数据，验证排行榜自动按分数降序排列
        /// 使用CollectionAssert.AreEqual比较两个列表的元素顺序
        /// </summary>
        [Test]
        public void Should_OrderItems_When_NewItemAdded()
        {
            for (int i = _testLeaderboard.Items.Count - 1; i >= 0; i--)
            {
                _leaderboard.Add(_testLeaderboard.Items[i]);
            }

            CollectionAssert.AreEqual(_testLeaderboard.Items, _leaderboard.Items);
        }

        /// <summary>
        /// 测试：验证Compare方法比较两个排行榜条目的结果
        /// 测试三种情况：第一个分数大于第二个、第一个小于第二个、两个相等
        /// Compare方法实现了IComparer<Leaderboard.Item>接口
        /// </summary>
        [Test]
        public void Should_ReturnCorrectValue_When_ComparingTwoItems()
        {
            int firstBiggerThanSecond = _leaderboard.Compare(
                _testLeaderboard.Items[0],  // 1230分
                _testLeaderboard.Items[1]   // 150分
            );
            int firstSmallerThanSecond = _leaderboard.Compare(
                _testLeaderboard.Items[1],  // 150分
                _testLeaderboard.Items[0]   // 1230分
            );
            int firstEqualsSecond = _leaderboard.Compare(
                _testLeaderboard.Items[0],  // 1230分
                _testLeaderboard.Items[0]   // 1230分
            );

            Assert.That(firstBiggerThanSecond == 1);   // 正数表示第一个大于第二个
            Assert.That(firstSmallerThanSecond == -1); // 负数表示第一个小于第二个
            Assert.That(firstEqualsSecond == 0);       // 0表示相等
        }

        /// <summary>
        /// 测试：验证保存排行榜时是否调用存储服务的Save方法
        /// 使用NSubstitute的Received方法验证方法调用
        /// 不验证具体参数，只验证调用行为
        /// </summary>
        [Test]
        public void Should_CallStorageService_When_Saved()
        {
            _leaderboard.Save();

            _storageService.Received().Save(Arg.Any<string>(), Arg.Any<Leaderboard.Data>());
        }

        /// <summary>
        /// 测试：验证加载排行榜时是否调用存储服务的Load方法
        /// 使用NSubstitute的Received方法验证方法调用
        /// 不验证具体参数，只验证调用行为
        /// </summary>
        [Test]
        public void Should_CallStorageService_WhenLoaded()
        {
            _leaderboard.Load();

            _storageService.Received().Load<Leaderboard.Data>(Arg.Any<string>());
        }

        /// <summary>
        /// 测试：验证加载空数据时排行榜条目不更新
        /// 模拟存储服务返回null，验证排行榜条目数量保持不变
        /// 确保对空数据的鲁棒性处理
        /// </summary>
        [Test]
        public void Should_NotUpdateItems_When_LoadingNullData()
        {
            int count = _leaderboard.Items.Count;
            _storageService
                .Load<Leaderboard.Data>(Arg.Any<string>())
                .Returns(default(Leaderboard.Data)); // 返回null

            _leaderboard.Load();

            Assert.That(_leaderboard.Items.Count == count);
        }

        /// <summary>
        /// 测试：验证加载有效数据时排行榜条目正确更新
        /// 模拟存储服务返回测试数据，验证排行榜条目与测试数据一致
        /// 使用CollectionAssert.AreEqual比较两个列表的内容
        /// </summary>
        [Test]
        public void Should_UpdateItems_When_LoadingData()
        {
            _storageService.Load<Leaderboard.Data>(Arg.Any<string>()).Returns(_testLeaderboard);

            _leaderboard.Load();

            CollectionAssert.AreEqual(_testLeaderboard.Items, _leaderboard.Items);
        }
    }
}