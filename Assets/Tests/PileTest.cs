using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Solitaire.Models;
using UnityEngine;
using Zenject;

namespace Solitaire.Tests
{
    /// <summary>
    /// 牌堆单元测试：验证Pile类的各项功能和行为。
    /// 继承自ZenjectUnitTestFixture，支持依赖注入的单元测试。
    /// 测试牌堆的初始化、卡牌管理、规则验证、布局计算等功能。
    /// </summary>
    [TestFixture]
    public class PileTest : ZenjectUnitTestFixture
    {
        /// <summary>
        /// 公共安装方法：在每个测试用例运行前设置依赖注入容器。
        /// 绑定Pile和Card为单例，并注入到测试类中。
        /// </summary>
        [SetUp]
        public void CommonInstall()
        {
            Container.Bind<Pile>().AsSingle();
            Container.Bind<Card>().AsSingle();
            Container.Inject(this);
        }

        // 通过依赖注入获取测试对象
        [Inject]
        readonly Pile _pile; // 待测试的牌堆实例

        [Inject]
        readonly Card _card; // 用于测试的卡牌实例

        /// <summary>
        /// 测试：验证牌堆创建时是否正确初始化Cards列表
        /// 确保Cards列表不为null且初始为空
        /// </summary>
        [Test]
        public void Should_InitCards_When_Created()
        {
            Assert.That(_pile.Cards != null && _pile.Cards.Count == 0);
        }

        /// <summary>
        /// 测试：验证HasCards属性在牌堆有卡牌时返回true
        /// 添加一张卡牌后，HasCards应返回true
        /// </summary>
        [Test]
        public void Should_HaveCards_When_CardCountIsGreaterThanZero()
        {
            _pile.AddCard(new Card());

            Assert.That(_pile.HasCards);
        }

        /// <summary>
        /// 测试：验证IsStock属性在牌堆类型为Stock时返回true
        /// 初始化牌堆为Stock类型，验证IsStock属性
        /// </summary>
        [Test]
        public void Should_BeStock_When_TypeIsStock()
        {
            _pile.Init(Pile.PileType.Stock, Pile.CardArrangement.Stack, Vector3.zero);

            Assert.That(_pile.IsStock);
        }

        /// <summary>
        /// 测试：验证IsWaste属性在牌堆类型为Waste时返回true
        /// 初始化牌堆为Waste类型，验证IsWaste属性
        /// </summary>
        [Test]
        public void Should_BeWaste_When_TypeIsWaste()
        {
            _pile.Init(Pile.PileType.Waste, Pile.CardArrangement.TopThree, Vector3.zero);

            Assert.That(_pile.IsWaste);
        }

        /// <summary>
        /// 测试：验证IsTableau属性在牌堆类型为Tableau时返回true
        /// 初始化牌堆为Tableau类型，验证IsTableau属性
        /// </summary>
        [Test]
        public void Should_BeTableau_When_TypeIsTableau()
        {
            _pile.Init(Pile.PileType.Tableau, Pile.CardArrangement.Waterfall, Vector3.zero);

            Assert.That(_pile.IsTableau);
        }

        /// <summary>
        /// 测试：验证IsFoundation属性在牌堆类型为Foundation时返回true
        /// 初始化牌堆为Foundation类型，验证IsFoundation属性
        /// </summary>
        [Test]
        public void Should_BeFoundation_When_TypeIsFoundation()
        {
            _pile.Init(Pile.PileType.Foundation, Pile.CardArrangement.Stack, Vector3.zero);

            Assert.That(_pile.IsFoundation);
        }

        /// <summary>
        /// 测试：验证牌堆初始化是否正确设置类型、排列方式和位置
        /// 使用指定的参数初始化牌堆，验证所有属性值
        /// </summary>
        [Test]
        public void Should_SetCorrectValues_When_Initialized()
        {
            Pile.PileType type = Pile.PileType.Stock;
            Pile.CardArrangement arrangement = Pile.CardArrangement.Stack;
            Vector3 position = Vector3.zero;

            _pile.Init(type, arrangement, position);

            Assert.That(_pile.Type == type);
            Assert.That(_pile.Arrangement == arrangement);
            Assert.That(_pile.Position == position);
        }

        /// <summary>
        /// 测试：验证牌堆重置是否清空所有卡牌
        /// 添加一张卡牌后重置牌堆，验证HasCards返回false
        /// </summary>
        [Test]
        public void Should_ClearCards_When_Reseted()
        {
            _pile.AddCard(new Card());

            _pile.Reset();

            Assert.That(_pile.HasCards == false);
        }

        /// <summary>
        /// 测试：验证BottomCard方法在牌堆有卡牌时返回第一张卡牌
        /// 先添加测试卡牌，再添加另一张卡牌，验证BottomCard返回测试卡牌
        /// </summary>
        [Test]
        public void Should_ReturnFirstCard_When_BottomCardIsRequestedAndHasCards()
        {
            _pile.AddCard(_card);
            _pile.AddCard(new Card());

            var card = _pile.BottomCard();

            Assert.That(card == _card);
        }

        /// <summary>
        /// 测试：验证BottomCard方法在牌堆为空时返回null
        /// 空牌堆调用BottomCard应返回null
        /// </summary>
        [Test]
        public void Should_ReturnNull_When_BottomCardIsRequestedAndHasNoCards()
        {
            var card = _pile.BottomCard();

            Assert.That(card == null);
        }

        /// <summary>
        /// 测试：验证TopCard方法在牌堆有卡牌时返回最后一张卡牌
        /// 先添加另一张卡牌，再添加测试卡牌，验证TopCard返回测试卡牌
        /// </summary>
        [Test]
        public void Should_ReturnLastCard_When_TopCardIsRequestedAndHasCards()
        {
            _pile.AddCard(new Card());
            _pile.AddCard(_card);

            var card = _pile.TopCard();

            Assert.That(card == _card);
        }

        /// <summary>
        /// 测试：验证TopCard方法在牌堆为空时返回null
        /// 空牌堆调用TopCard应返回null
        /// </summary>
        [Test]
        public void Should_ReturnNull_When_TopCardIsRequestedAndHasNoCards()
        {
            var card = _pile.TopCard();

            Assert.That(card == null);
        }

        /// <summary>
        /// 测试：验证在错误条件下向牌堆添加卡牌返回false
        /// 测试所有牌堆类型，使用一张普通卡牌（黑桃2）测试
        /// 在未满足特定条件时，所有牌堆类型都应拒绝添加此卡牌
        /// </summary>
        /// <param name="type">牌堆类型参数化测试</param>
        [Test]
        [TestCase(Pile.PileType.Stock)]
        [TestCase(Pile.PileType.Waste)]
        [TestCase(Pile.PileType.Foundation)]
        [TestCase(Pile.PileType.Tableau)]
        public void Should_ReturnFalse_When_TryingToAddCardToTheWrongPileOrConditionsAreNotMet(
            Pile.PileType type
        )
        {
            _card.Init(Card.Suits.Spade, Card.Types.Two);
            _pile.Init(type, Pile.CardArrangement.Stack, Vector3.zero);

            bool result = _pile.CanAddCard(_card);

            Assert.That(result == false);
        }

        /// <summary>
        /// 测试：验证可以向空的基础牌堆添加Ace
        /// 基础牌堆规则：空牌堆只能添加Ace
        /// </summary>
        [Test]
        public void Should_ReturnTrue_When_TryingToAddAnAceToAnEmptyFoundationPile()
        {
            _card.Init(Card.Suits.Spade, Card.Types.Ace);
            _pile.Init(Pile.PileType.Foundation, Pile.CardArrangement.Stack, Vector3.zero);

            bool result = _pile.CanAddCard(_card);

            Assert.That(result == true);
        }

        /// <summary>
        /// 测试：验证可以向基础牌堆添加同花色且点数更高的卡牌
        /// 基础牌堆规则：只能添加同花色且点数递增1的卡牌
        /// 先添加黑桃A，然后测试是否可以添加黑桃2
        /// </summary>
        [Test]
        public void Should_ReturnTrue_When_TryingToAddATopCardOfTheSameSuitAndHigherTypeToAFoundationPile()
        {
            var card1 = new Card();
            card1.Init(Card.Suits.Spade, Card.Types.Ace);

            var pileFoundation = new Pile();
            pileFoundation.Init(Pile.PileType.Foundation, Pile.CardArrangement.Stack, Vector3.zero);
            pileFoundation.AddCard(card1);

            var card2 = new Card();
            card2.Init(Card.Suits.Spade, Card.Types.Two);

            var pileTableau = new Pile();
            pileTableau.Init(Pile.PileType.Tableau, Pile.CardArrangement.Waterfall, Vector3.zero);
            pileTableau.AddCard(card2);

            bool result = pileFoundation.CanAddCard(card2);

            Assert.That(result == true);
        }

        /// <summary>
        /// 测试：验证可以向空的桌面牌堆添加King
        /// 桌面牌堆规则：空牌堆只能添加King
        /// </summary>
        [Test]
        public void Should_ReturnTrue_When_TryingToAddAKingToAnEmptyTableauPile()
        {
            _card.Init(Card.Suits.Spade, Card.Types.King);
            _pile.Init(Pile.PileType.Tableau, Pile.CardArrangement.Waterfall, Vector3.zero);

            bool result = _pile.CanAddCard(_card);

            Assert.That(result == true);
        }

        /// <summary>
        /// 测试：验证可以向桌面牌堆添加颜色相反且点数更低的卡牌
        /// 桌面牌堆规则：只能添加颜色相反且点数递减1的卡牌
        /// 参数化测试所有黑色花色（黑桃、梅花）和红色花色（方块、红心）的组合
        /// </summary>
        /// <param name="suitBlack">黑色花色（黑桃或梅花）</param>
        /// <param name="suitRed">红色花色（方块或红心）</param>
        [Test]
        [TestCase(Card.Suits.Spade, Card.Suits.Diamond)]
        [TestCase(Card.Suits.Spade, Card.Suits.Heart)]
        [TestCase(Card.Suits.Club, Card.Suits.Diamond)]
        [TestCase(Card.Suits.Club, Card.Suits.Heart)]
        public void Should_ReturnTrue_When_TryingToAddACardOfTheOppositeColorAndLowerTypeToATableauPile(
            Card.Suits suitBlack,
            Card.Suits suitRed
        )
        {
            var card = new Card();
            card.Init(suitBlack, Card.Types.King);

            _pile.Init(Pile.PileType.Tableau, Pile.CardArrangement.Waterfall, Vector3.zero);
            _pile.AddCard(card);

            _card.Init(suitRed, Card.Types.Queen);

            bool result = _pile.CanAddCard(_card);

            Assert.That(result == true);
        }

        /// <summary>
        /// 测试：验证向牌堆添加null卡牌时不会影响牌堆
        /// 添加null卡牌后，牌堆应保持为空
        /// </summary>
        [Test]
        public void Should_NotAddCard_When_AddingNull()
        {
            _pile.AddCard(null);

            Assert.That(_pile.HasCards == false);
        }

        /// <summary>
        /// 测试：验证添加卡牌时会将其从原牌堆中移除
        /// 先将卡牌添加到另一个牌堆，然后添加到测试牌堆，验证原牌堆不再包含此卡牌
        /// </summary>
        [Test]
        public void Should_RemoveCardFromOtherPile_When_AddingCard()
        {
            var pile = new Pile();
            pile.AddCard(_card);

            _pile.AddCard(_card);

            Assert.That(pile.HasCards == false);
        }

        /// <summary>
        /// 测试：验证添加卡牌后牌堆包含该卡牌且卡牌的Pile属性正确设置
        /// 添加卡牌后，验证牌堆有卡牌且卡牌的Pile指向该牌堆
        /// </summary>
        [Test]
        public void Should_AddCardAndSetPile_When_AddingCard()
        {
            _pile.AddCard(_card);

            Assert.That(_pile.HasCards == true);
            Assert.That(_card.Pile == _pile);
        }

        /// <summary>
        /// 测试：验证添加卡牌时正确设置渲染顺序（Order属性）
        /// 按顺序添加3张卡牌，验证每张卡牌的Order属性与添加顺序一致
        /// </summary>
        [Test]
        public void Should_SetOrder_When_AddingCard()
        {
            _pile.Init(Pile.PileType.Foundation, Pile.CardArrangement.Stack, Vector3.zero);

            for (int i = 0; i < 3; i++)
            {
                _pile.AddCard(new Card());
            }

            for (int i = 0; i < 3; i++)
            {
                Assert.That(_pile.Cards[i].Order.Value == i);
            }
        }

        /// <summary>
        /// 测试：验证添加卡牌时正确更新卡牌位置
        /// 设置卡牌初始位置为(0,0,0)，添加到位置为(0,1,0)的牌堆，验证位置已更新
        /// </summary>
        [Test]
        public void Should_SetPosition_When_AddingCard()
        {
            _card.Position.Value = Vector3.zero;
            _pile.Init(Pile.PileType.Foundation, Pile.CardArrangement.Stack, Vector3.up);
            _pile.AddCard(_card);

            Assert.That(_card.Position.Value != Vector3.zero);
        }

        /// <summary>
        /// 测试：验证Stack排列方式下添加卡牌时正确设置倒数第三张卡牌的可见性和交互性
        /// 添加3张卡牌，验证第一张（倒数第三张）不可见且不可交互，第二、三张可见且可交互
        /// </summary>
        [Test]
        public void Should_SetVisibilityOfThirdCardFromTop_When_AddingCardWithStackArrangement()
        {
            _pile.Init(Pile.PileType.Stock, Pile.CardArrangement.Stack, Vector3.up);

            for (int i = 0; i < 3; i++)
            {
                _pile.AddCard(new Card());
            }

            for (int i = 1; i <= 3; i++)
            {
                var card = _pile.Cards[^i]; // 使用C# 8的索引语法：^1表示最后一个元素
                Assert.That(card.IsVisible.Value == i < 3);
                Assert.That(card.IsInteractable.Value == i < 3);
            }
        }

        /// <summary>
        /// 测试：验证TopThree排列方式下添加卡牌时正确设置倒数第七张卡牌的可见性和交互性
        /// 添加7张卡牌，验证第一张（倒数第七张）不可见且不可交互，其他卡牌可见且可交互
        /// </summary>
        [Test]
        public void Should_SetVisibilityOfSeventhCardFromTop_When_AddingCardWithTopThreeArrangement()
        {
            _pile.Init(Pile.PileType.Waste, Pile.CardArrangement.TopThree, Vector3.up);

            for (int i = 0; i < 7; i++)
            {
                _pile.AddCard(new Card());
            }

            for (int i = 1; i <= 7; i++)
            {
                var card = _pile.Cards[^i];
                Assert.That(card.IsVisible.Value == i < 7);
                Assert.That(card.IsInteractable.Value == i < 7);
            }
        }

        /// <summary>
        /// 测试：验证移除null卡牌时不会影响牌堆
        /// 先添加一张卡牌，然后移除null，验证卡牌仍在牌堆中
        /// </summary>
        [Test]
        public void Should_KeepCard_When_RemovingNull()
        {
            _pile.AddCard(_card);

            _pile.RemoveCard(null);

            Assert.That(_card.Pile == _pile);
        }

        /// <summary>
        /// 测试：验证移除卡牌时牌堆不再包含该卡牌且卡牌的Pile属性被清除
        /// 添加卡牌后移除，验证牌堆为空且卡牌不在任何牌堆中
        /// </summary>
        [Test]
        public void Should_RemoveCardAndSetPile_When_RemovingCard()
        {
            _pile.AddCard(_card);

            _pile.RemoveCard(_card);

            Assert.That(_pile.HasCards == false);
            Assert.That(_card.IsInPile == false);
        }

        /// <summary>
        /// 测试：验证Stack排列方式下移除顶部卡牌后正确设置倒数第二张卡牌的可见性和交互性
        /// 添加3张卡牌后移除顶部卡牌，验证剩余2张卡牌都可见且可交互
        /// </summary>
        [Test]
        public void Should_SetVisibilityOfSecondCardFromTop_When_RemovingCardWithStackArrangement()
        {
            _pile.Init(Pile.PileType.Stock, Pile.CardArrangement.Stack, Vector3.up);

            for (int i = 0; i < 3; i++)
            {
                _pile.AddCard(new Card());
            }

            _pile.RemoveCard(_pile.TopCard());

            for (int i = 1; i <= 2; i++)
            {
                var card = _pile.Cards[^i];
                Assert.That(card.IsVisible.Value == true);
                Assert.That(card.IsInteractable.Value == true);
            }
        }

        /// <summary>
        /// 测试：验证TopThree排列方式下移除顶部卡牌后正确设置倒数第四张卡牌的可见性和交互性
        /// 添加4张卡牌后移除顶部卡牌，验证剩余3张卡牌都可见且可交互
        /// </summary>
        [Test]
        public void Should_SetVisibilityOfForthCardFromTop_When_RemovingCardWithTopThreeArrangement()
        {
            _pile.Init(Pile.PileType.Waste, Pile.CardArrangement.TopThree, Vector3.up);

            for (int i = 0; i < 4; i++)
            {
                _pile.AddCard(new Card());
            }

            _pile.RemoveCard(_pile.TopCard());

            for (int i = 1; i <= 3; i++)
            {
                var card = _pile.Cards[^i];
                Assert.That(card.IsVisible.Value == true);
                Assert.That(card.IsInteractable.Value == true);
            }
        }

        /// <summary>
        /// 测试：验证批量添加卡牌功能
        /// 先添加一张卡牌，再批量添加3张卡牌，验证牌堆包含所有卡牌
        /// </summary>
        [Test]
        public void Should_ContainTheCards_When_AddingThem()
        {
            var cards = new List<Card>();

            for (int i = 0; i < 3; i++)
            {
                cards.Add(new Card());
            }

            _pile.AddCard(new Card());
            _pile.AddCards(cards);

            CollectionAssert.IsSupersetOf(_pile.Cards, cards);
        }

        /// <summary>
        /// 测试：验证批量移除卡牌功能
        /// 先添加一张卡牌，再批量添加3张卡牌，然后批量移除这3张卡牌，验证牌堆不包含这些卡牌
        /// </summary>
        [Test]
        public void Should_NotContainTheCards_When_RemovingThem()
        {
            var cards = new List<Card>();

            for (int i = 0; i < 3; i++)
            {
                cards.Add(new Card());
            }

            _pile.AddCard(new Card());
            _pile.AddCards(cards);

            _pile.RemoveCards(cards);

            CollectionAssert.DoesNotContain(_pile.Cards, cards);
        }

        /// <summary>
        /// 测试：验证SplitAt方法正确返回从指定卡牌开始的所有后续卡牌
        /// 添加3张卡牌，从第二张卡牌处分割，验证返回的列表包含第二张和第三张卡牌
        /// </summary>
        [Test]
        public void Should_ReturnAllFollowingCards_When_SplittingAtACard()
        {
            int indexToSplitAt = 1;
            var cards = new List<Card>();

            for (int i = 0; i < 3; i++)
            {
                cards.Add(new Card());
            }

            _pile.AddCards(cards);

            var split = _pile.SplitAt(cards[indexToSplitAt]);

            CollectionAssert.AreEqual(split, _pile.Cards.Skip(indexToSplitAt));
        }

        /// <summary>
        /// 测试：验证UpdatePosition方法正确更新牌堆中所有卡牌的位置
        /// 添加3张卡牌后更新牌堆位置，验证所有卡牌的位置已更新（不再为初始位置）
        /// </summary>
        [Test]
        public void Should_ChangePositionOfAllCards_When_UpdatingPosition()
        {
            var cards = new List<Card>();

            for (int i = 0; i < 3; i++)
            {
                cards.Add(new Card());
            }

            _pile.AddCards(cards);
            _pile.UpdatePosition(Vector3.up);

            foreach (Card card in _pile.Cards)
            {
                Assert.That(card.Position.Value != Vector3.zero);
            }
        }

        /// <summary>
        /// 测试：验证Stack排列方式下的卡牌位置计算
        /// 计算不同索引下卡牌的位置，验证与预期公式结果一致
        /// Stack排列：卡牌在Z轴方向堆叠，位置 = 牌堆位置 + (索引+1) * 深度偏移 * Vector3.back
        /// </summary>
        [Test]
        public void Should_ReturnCorrectValue_When_CalculatingPositionForStackArrangement()
        {
            _pile.Init(Pile.PileType.Waste, Pile.CardArrangement.Stack, Vector3.zero);

            for (int i = 0; i < 3; i++)
            {
                Vector3 result = _pile.CalculateCardPosition(i, 0, null);
                Vector3 expected = _pile.Position + _pile.OffsetDepth * (i + 1) * Vector3.back;
                Assert.That(result == expected);
            }
        }

        /// <summary>
        /// 测试：验证ToString方法返回牌堆类型的字符串表示
        /// 初始化牌堆为Waste类型，验证ToString返回"Waste"
        /// </summary>
        [Test]
        public void Should_ReturnCorrectString_When_TypeIsSet()
        {
            _pile.Init(Pile.PileType.Waste, Pile.CardArrangement.Stack, Vector3.zero);
            string expected = $"{_pile.Type}";

            string result = _pile.ToString();

            Assert.That(result == expected);
        }
    }
}