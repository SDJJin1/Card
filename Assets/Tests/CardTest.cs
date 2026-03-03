using NUnit.Framework;
using Solitaire.Models;
using UnityEngine;
using Zenject;

namespace Solitaire.Tests
{
    /// <summary>
    /// 卡牌模型单元测试：验证Card类的各种功能和行为。
    /// 继承自ZenjectUnitTestFixture，支持依赖注入的单元测试。
    /// </summary>
    [TestFixture]
    public class CardTest : ZenjectUnitTestFixture
    {
        /// <summary>
        /// 公共安装方法：在每个测试用例运行前设置依赖注入容器。
        /// 绑定Card和Pile为单例，并注入到测试类中。
        /// </summary>
        [SetUp]
        public void CommonInstall()
        {
            Container.Bind<Card>().AsSingle();
            Container.Bind<Pile>().AsSingle();
            Container.Inject(this);
        }

        // 通过依赖注入获取测试对象
        [Inject]
        private readonly Card _card;

        [Inject]
        private readonly Pile _pile;

        /// <summary>
        /// 测试：验证卡牌创建时是否正确初始化所有响应式属性
        /// 确保IsFaceUp、Position、Order、Alpha、IsVisible和IsInteractable都不为null
        /// </summary>
        [Test]
        public void Should_InitReactiveProperties_When_Created()
        {
            Assert.That(_card.IsFaceUp != null);
            Assert.That(_card.Position != null);
            Assert.That(_card.Order != null);
            Assert.That(_card.Alpha != null);
            Assert.That(_card.IsVisible != null);
            Assert.That(_card.IsInteractable != null);
        }

        /// <summary>
        /// 测试：验证当卡牌被分配到牌堆时，IsInPile属性是否正确
        /// 设置卡牌的Pile属性后，IsInPile应返回true
        /// </summary>
        [Test]
        public void Should_BeInPile_When_PileIsNotNull()
        {
            _card.Pile = _pile;

            Assert.That(_card.IsInPile);
        }

        /// <summary>
        /// 测试：验证卡牌在牌堆底部时的行为
        /// 将卡牌添加为牌堆的第一张牌，然后添加另一张牌，验证第一张牌处于底部
        /// </summary>
        [Test]
        public void Should_BeOnBottom_When_ItIsFirstCardOfAPile()
        {
            _pile.AddCard(_card);
            _pile.AddCard(new Card());

            Assert.That(_card.IsOnBottom);
        }

        /// <summary>
        /// 测试：验证卡牌在牌堆顶部时的行为
        /// 先添加一张新卡牌，然后将测试卡牌添加到牌堆，验证测试卡牌处于顶部
        /// </summary>
        [Test]
        public void Should_BeOnTop_When_ItIsLastCardOfAPile()
        {
            _pile.AddCard(new Card());
            _pile.AddCard(_card);

            Assert.That(_card.IsOnTop);
        }

        /// <summary>
        /// 测试：验证卡牌在弃牌堆顶部且正面朝上时可移动
        /// 将弃牌堆初始化为TopThree排列方式，添加两张卡牌，将顶部卡牌翻转为正面
        /// 验证卡牌可移动
        /// </summary>
        [Test]
        public void Should_BeMovable_When_ItIsFacingUpOnTopOfTheWastePile()
        {
            _pile.Init(Pile.PileType.Waste, Pile.CardArrangement.TopThree, Vector3.zero);
            _pile.AddCard(new Card());
            _pile.AddCard(_card);
            _card.Flip();

            Assert.That(_card.IsMoveable);
        }

        /// <summary>
        /// 测试：验证卡牌在桌面牌堆中且正面朝上时可移动
        /// 将桌面牌堆初始化为Waterfall排列方式，添加测试卡牌并翻转为正面，再添加一张卡牌
        /// 验证卡牌可移动
        /// </summary>
        [Test]
        public void Should_BeMovable_When_ItIsFacingUpAndNotInTheWastePile()
        {
            _pile.Init(Pile.PileType.Tableau, Pile.CardArrangement.Waterfall, Vector3.zero);
            _pile.AddCard(_card);
            _pile.AddCard(new Card());
            _card.Flip();

            Assert.That(_card.IsMoveable);
        }

        /// <summary>
        /// 测试：验证卡牌在发牌堆顶部且背面朝上时可抽取
        /// 将发牌堆初始化为Stack排列方式，添加一张新卡牌，然后添加测试卡牌
        /// 验证卡牌可抽取（背面朝上且在发牌堆顶部）
        /// </summary>
        [Test]
        public void Should_BeDrawable_When_ItIsFacingDownOnTopOfTheStockPile()
        {
            _pile.Init(Pile.PileType.Stock, Pile.CardArrangement.Stack, Vector3.zero);
            _pile.AddCard(new Card());
            _pile.AddCard(_card);

            Assert.That(_card.IsDrawable);
        }

        /// <summary>
        /// 测试：验证卡牌初始化是否正确设置花色和点数
        /// 使用指定花色和点数初始化卡牌，然后验证属性值
        /// </summary>
        [Test]
        public void Should_SetSuitAndType_When_Initialized()
        {
            var suit = Card.Suits.Spade;
            var type = Card.Types.Ace;

            _card.Init(suit, type);

            Assert.That(_card.Suit == suit);
            Assert.That(_card.Type == type);
        }

        /// <summary>
        /// 测试：验证卡牌重置是否将状态属性恢复为默认值
        /// 重置卡牌到指定位置，验证所有状态属性被正确重置
        /// 注意：花色和点数在重置后保持不变
        /// </summary>
        [Test]
        public void Should_SetDefaultValues_When_Reseted()
        {
            var position = Vector3.zero;

            _card.Reset(position);

            Assert.That(_card.Pile == null);
            Assert.That(_card.IsFaceUp.Value == false);
            Assert.That(_card.Position.Value == position);
            Assert.That(_card.Order.Value == 0);
            Assert.That(_card.Alpha.Value == 1f);
            Assert.That(_card.IsVisible.Value);
            Assert.That(_card.IsInteractable.Value);
            Assert.That(_card.DragOrigin == Vector3.zero);
            Assert.That(_card.DragOffset == Vector3.zero);
            Assert.That(_card.OrderToRestore == 0);
            Assert.That(_card.IsDragged == false);
        }

        /// <summary>
        /// 测试：验证卡牌重置不会改变花色和点数
        /// 初始化卡牌后重置，验证花色和点数保持不变
        /// </summary>
        [Test]
        public void Should_NotChangeSuitAndType_When_Reseted()
        {
            var suit = Card.Suits.Spade;
            var type = Card.Types.Ace;

            _card.Init(suit, type);
            _card.Reset(Vector3.zero);

            Assert.That(_card.Suit == suit);
            Assert.That(_card.Type == type);
        }

        /// <summary>
        /// 测试：验证卡牌翻转是否切换正反面状态
        /// 记录当前正反面状态，翻转后验证状态已改变
        /// </summary>
        [Test]
        public void Should_ChangeFacing_When_Flipped()
        {
            var isFaceUp = _card.IsFaceUp.Value;

            _card.Flip();

            Assert.That(_card.IsFaceUp.Value != isFaceUp);
        }

        /// <summary>
        /// 测试：验证ToString方法是否返回正确的格式
        /// 验证ToString返回"花色 点数"的格式
        /// </summary>
        [Test]
        public void Should_ReturnCorrectString_When_SuitAndTypeAreSet()
        {
            var expected = $"{_card.Suit} {_card.Type}";

            var result = _card.ToString();

            Assert.That(result == expected);
        }

        /// <summary>
        /// 测试：验证GetValue方法根据点数返回正确的牌值
        /// 使用TestCase参数化测试覆盖所有点数类型
        /// 2-10返回对应数字，J、Q、K返回10，A返回11
        /// </summary>
        [Test]
        [TestCase(Card.Types.Two, 2)]
        [TestCase(Card.Types.Three, 3)]
        [TestCase(Card.Types.Four, 4)]
        [TestCase(Card.Types.Five, 5)]
        [TestCase(Card.Types.Six, 6)]
        [TestCase(Card.Types.Seven, 7)]
        [TestCase(Card.Types.Eight, 8)]
        [TestCase(Card.Types.Nine, 9)]
        [TestCase(Card.Types.Ten, 10)]
        [TestCase(Card.Types.Jack, 10)]
        [TestCase(Card.Types.Queen, 10)]
        [TestCase(Card.Types.King, 10)]
        [TestCase(Card.Types.Ace, 11)]
        public void Should_ReturnCorrectValue_When_TypeIsSet(Card.Types type, int expected)
        {
            _card.Init(Card.Suits.Spade, type);

            var value = _card.GetValue();

            Assert.That(value == expected);
        }
    }
}