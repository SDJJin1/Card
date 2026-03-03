namespace Solitaire.Commands
{
    /// <summary>
    /// 命令接口：定义命令模式中的基本操作。
    /// 所有具体命令都应实现此接口，以支持执行与撤销功能。
    /// </summary>
    public interface ICommand
    {
        /// <summary>
        /// 执行命令操作
        /// </summary>
        void Execute();

        /// <summary>
        /// 撤销命令操作，恢复到执行前的状态
        /// </summary>
        void Undo();
    }
}
