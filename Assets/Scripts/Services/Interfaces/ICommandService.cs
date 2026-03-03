using Solitaire.Commands;
using UniRx;

namespace Solitaire.Services
{
    /// <summary>
    /// 命令服务接口：定义游戏命令的管理操作，支持命令的添加、撤销和重置。
    /// 此接口为命令系统提供抽象层，用于管理游戏操作的执行历史和撤销功能。
    /// 具体的命令服务实现应注入到此接口，以实现游戏逻辑与命令管理的解耦。
    /// </summary>
    public interface ICommandService
    {
        /// <summary>
        /// 是否可以撤销：响应式属性，表示当前是否存在可以撤销的命令。
        /// 此属性可用于UI绑定，例如启用或禁用撤销按钮。
        /// </summary>
        BoolReactiveProperty CanUndo { get; }

        /// <summary>
        /// 添加命令：将执行过的命令添加到命令历史中。
        /// 通常在执行游戏操作（如移动卡牌、抽牌）后调用，用于记录操作以便后续撤销。
        /// </summary>
        /// <param name="command">要添加的命令实例</param>
        void Add(ICommand command);

        /// <summary>
        /// 重置命令服务：清空命令历史，重置到初始状态。
        /// 通常在开始新游戏、重新开始游戏或重置游戏状态时调用。
        /// </summary>
        void Reset();

        /// <summary>
        /// 撤销命令：执行最近一次添加的相反操作，并移除该命令。
        /// 如果命令历史为空，则不应执行任何操作。撤销后更新CanUndo属性。
        /// </summary>
        void Undo();
    }
}