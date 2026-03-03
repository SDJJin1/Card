using System;
using System.Collections.Generic;
using UnityEngine;

namespace Solitaire.Models
{
    /// <summary>
    /// 音频模型：定义音频剪辑的名称常量及配置类。
    /// 用于统一管理游戏中的音频资源标识符和配置数据。
    /// </summary>
    public static class Audio
    {
        // 音频剪辑常量：用于在代码中引用特定的音频资源
        public const string Music = "Music";         // 背景音乐
        public const string SfxShuffle = "Shuffle"; // 洗牌音效
        public const string SfxDeal = "Deal";       // 发牌音效
        public const string SfxDraw = "Draw";       // 抽牌音效
        public const string SfxHint = "Hint";       // 提示音效
        public const string SfxClick = "Click";     // 点击音效
        public const string SfxError = "Error";     // 错误音效

        /// <summary>
        /// 音频配置类：用于在编辑器中配置音频剪辑列表。
        /// 通过ScriptableObject实例化，可在游戏安装器中绑定到Zenject容器。
        /// </summary>
        [Serializable]
        public class Config
        {
            /// <summary>
            /// 音频剪辑列表：按需存放游戏中使用的所有音频剪辑。
            /// 在编辑器中通过拖拽方式配置，运行时通过音频服务按名称调用。
            /// </summary>
            public List<AudioClip> AudioClips;
        }
    }
}