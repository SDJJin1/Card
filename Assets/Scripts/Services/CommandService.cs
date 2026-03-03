using System.Collections.Generic;
using Solitaire.Commands;
using UniRx;

namespace Solitaire.Services
{
    /// <summary>
    /// 命令服务：管理游戏命令的撤销栈，支持添加、撤销和重置命令。
    /// 实现ICommandService接口，用于维护游戏操作的历史记录，提供撤销功能。
    /// 使用栈数据结构存储命令，后进先出（LIFO），确保撤销顺序与执行顺序相反。
    /// </summary>
    public class CommandService : ICommandService
    {
        // 命令栈：存储所有已执行且尚未撤销的命令，用于支持撤销操作
        private readonly Stack<ICommand> _commands = new();

        // 响应式属性：表示当前是否可以执行撤销操作（栈非空时可用）
        public BoolReactiveProperty CanUndo { get; } = new();

        /// <summary>
        /// 添加命令：将已执行的命令推入命令栈，并更新CanUndo状态。
        /// 命令必须实现ICommand接口（包含Execute和Undo方法）。
        /// 空命令会被忽略，不添加到栈中。
        /// </summary>
        /// <param name="command">要添加的命令实例</param>
        public void Add(ICommand command)
        {
            if (command == null)
                return;

            _commands.Push(command);
            CanUndo.Value = _commands.Count > 0;
        }

        /// <summary>
        /// 撤销命令：从命令栈中弹出最近添加的命令并执行其Undo操作。
        /// 如果命令栈为空，则不会执行任何操作。
        /// 撤销后更新CanUndo状态。
        /// </summary>
        public void Undo()
        {
            if (_commands.Count > 0)
            {
                _commands.Pop().Undo();
                CanUndo.Value = _commands.Count > 0;
            }
        }

        /// <summary>
        /// 重置命令服务：清空命令栈并将CanUndo状态设为false。
        /// 通常在开始新游戏或重置游戏状态时调用，以清除历史记录。
        /// </summary>
        public void Reset()
        {
            _commands.Clear();
            CanUndo.Value = false;
        }
    }
}