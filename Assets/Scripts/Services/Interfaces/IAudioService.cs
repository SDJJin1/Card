namespace Solitaire.Services
{
    /// <summary>
    /// 音频服务接口：定义游戏音频的播放和控制操作。
    /// 此接口为音频系统提供抽象层，允许在不同的音频实现（如Unity Audio、FMOD等）之间切换。
    /// 具体的音频服务实现应注入到此接口，以实现游戏逻辑与音频播放的解耦。
    /// </summary>
    public interface IAudioService
    {
        /// <summary>
        /// 播放背景音乐：循环播放指定的音乐剪辑。
        /// 通常用于游戏主界面、游戏进行中等场景的背景音乐。
        /// </summary>
        /// <param name="key">音乐剪辑的标识符，对应Audio模型中的常量（如Audio.Music）</param>
        /// <param name="volume">播放音量（0.0到1.0）</param>
        void PlayMusic(string key, float volume);

        /// <summary>
        /// 播放音效：一次性播放指定的音效剪辑。
        /// 用于游戏交互反馈，如点击按钮、移动卡牌、错误提示等。
        /// </summary>
        /// <param name="key">音效剪辑的标识符，对应Audio模型中的常量（如Audio.SfxClick）</param>
        /// <param name="volume">播放音量（0.0到1.0）</param>
        void PlaySfx(string key, float volume);

        /// <summary>
        /// 设置音频音量：调整所有音频（包括背景音乐和音效）的全局音量。
        /// 通常用于游戏选项中的音量调节，或根据游戏状态静音。
        /// </summary>
        /// <param name="volume">目标音量（0.0到1.0，0.0为静音）</param>
        void SetVolume(float volume);

        /// <summary>
        /// 停止背景音乐：停止当前正在播放的背景音乐。
        /// 通常在游戏暂停、返回主界面或切换场景时调用。
        /// </summary>
        void StopMusic();
    }
}
