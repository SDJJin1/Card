using System.Collections.Generic;
using DG.Tweening;
using Solitaire.Models;
using UnityEngine;

namespace Solitaire.Services
{
    /// <summary>
    /// Unity音频服务：管理游戏中的背景音乐和音效播放，支持音量控制和淡入淡出效果。
    /// 实现IAudioService接口，提供统一的音频播放服务。
    /// 使用AudioClip字典管理音频资源，通过名称快速查找对应的音频剪辑。
    /// 背景音乐支持淡入淡出切换，音效通过AudioSource.PlayClipAtPoint播放。
    /// 注意：此实现使用简单的AudioSource.PlayClipAtPoint播放音效，性能有优化空间。
    /// </summary>
    public class AudioService : IAudioService
    {
        // 常量定义
        private const float FadeDuration = 2.0f; // 音乐淡入淡出的持续时间（秒）
        
        // 音频资源管理
        private readonly Dictionary<string, AudioClip> _audioMap; // 音频剪辑字典，按键名索引
        
        // 组件引用
        private Transform _camTransform; // 主相机Transform缓存，用于音效播放位置
        private AudioSource _music;      // 背景音乐专用的AudioSource组件
        
        // 动画控制
        private Tweener _tweenFadeIn;  // 淡入动画的Tweener实例
        private Tweener _tweenFadeOut; // 淡出动画的Tweener实例
        
        // 音量控制
        private float _volumeMusic = 1f; // 背景音乐音量乘数
        private float _volumeSfx = 1f;   // 音效音量乘数

        /// <summary>
        /// 构造函数：从音频配置加载所有音频剪辑到字典中
        /// 初始化音频剪辑字典，便于通过名称快速查找音频资源
        /// </summary>
        /// <param name="audioConfig">音频配置，包含所有音频剪辑的列表</param>
        public AudioService(Audio.Config audioConfig)
        {
            _audioMap = new Dictionary<string, AudioClip>(audioConfig.AudioClips.Count);

            // 将音频剪辑列表转换为字典，以剪辑名称为键
            for (var i = 0; i < audioConfig.AudioClips.Count; i++)
            {
                var clip = audioConfig.AudioClips[i];
                _audioMap.Add(clip.name, clip);
            }
        }

        /// <summary>
        /// 设置全局音量：同时设置背景音乐和音效的音量乘数
        /// 音量范围0.0-1.0，0.0表示静音
        /// </summary>
        /// <param name="volume">全局音量值（0.0-1.0）</param>
        public void SetVolume(float volume)
        {
            _volumeSfx = volume;
            _volumeMusic = volume;
        }

        /// <summary>
        /// 播放音效：在相机位置播放指定的音效剪辑
        /// 使用AudioSource.PlayClipAtPoint方法，简单但性能较差（每次创建和销毁AudioSource）
        /// 适合音效较少或简单的游戏，对于复杂游戏建议使用音频池优化
        /// </summary>
        /// <param name="key">音效剪辑的名称，对应音频配置中的音频剪辑名称</param>
        /// <param name="volume">相对音量（0.0-1.0），会与全局音效音量相乘</param>
        public void PlaySfx(string key, float volume)
        {
            // 根据键名从字典中获取音频剪辑
            if (!_audioMap.TryGetValue(key, out var clip))
            {
                Debug.LogWarning($"Couldn't find '{key}' AudioClip.");
                return;
            }

            // 缓存主相机Transform，避免重复查找
            if (_camTransform == null)
                _camTransform = Camera.main.transform;

            // 计算最终音量：全局音效音量 × 相对音量
            var vol = _volumeSfx * volume;

            // 如果音量为0或负数，不播放音效
            if (vol <= 0f)
                return;

            // 在相机位置播放音效
            // 注意：这是一个简单但性能较差的实现，每次调用都会创建和销毁AudioSource
            // 更专业的做法是使用音频混音器、总线和对象池
            AudioSource.PlayClipAtPoint(clip, _camTransform.position, vol);
        }

        /// <summary>
        /// 播放背景音乐：创建或重用AudioSource播放循环音乐，支持淡入效果
        /// 背景音乐使用独立的AudioSource，支持淡入淡出和循环播放
        /// </summary>
        /// <param name="key">背景音乐剪辑的名称</param>
        /// <param name="volume">相对音量（0.0-1.0），会与全局音乐音量相乘</param>
        public void PlayMusic(string key, float volume)
        {
            // 根据键名从字典中获取音频剪辑
            if (!_audioMap.TryGetValue(key, out var clip))
            {
                Debug.LogWarning($"Couldn't find '{key}' AudioClip.");
                return;
            }

            // 计算最终音量：全局音乐音量 × 相对音量
            var vol = _volumeMusic * volume;

            // 如果音量为0或负数，不播放音乐
            if (vol <= 0f)
                return;

            // 首次播放时创建背景音乐的AudioSource
            if (_music == null)
            {
                var go = new GameObject("Music");
                _music = go.AddComponent<AudioSource>();
                _music.spatialBlend = 0;      // 2D音效
                _music.volume = 0;            // 初始音量为0，准备淡入
                _music.loop = true;           // 循环播放
                _music.volume = 0f;           // 再次确保初始音量为0
                _music.clip = clip;           // 设置音频剪辑
                _music.Play();                // 开始播放（但音量为0）
            }
            else
            {
                // 重用现有的AudioSource，更新音频剪辑
                _music.clip = clip;
            }

            // 停止可能的淡出动画
            _tweenFadeOut?.Pause();

            // 执行淡入动画
            if (_tweenFadeIn == null)
            {
                // 首次创建淡入动画
                _tweenFadeIn = _music
                    .DOFade(vol, FadeDuration)           // 淡入到目标音量
                    .SetEase(Ease.InQuad)                // 使用缓入二次曲线
                    .SetAutoKill(false)                  // 不自动销毁，可重复使用
                    .OnRewind(() => _music.Play());      // 动画回退时重新播放音乐
            }
            else
            {
                // 重用现有的Tweener，重启动画
                _tweenFadeIn.Restart();
            }
        }

        /// <summary>
        /// 停止背景音乐：执行淡出效果并在完成后停止播放
        /// 使用淡出效果平滑过渡，避免音乐突然停止带来的突兀感
        /// </summary>
        public void StopMusic()
        {
            // 错误处理：确保音乐AudioSource存在
            if (_music == null)
                return;

            // 停止可能的淡入动画
            _tweenFadeIn?.Pause();

            // 执行淡出动画
            if (_tweenFadeOut == null)
            {
                // 首次创建淡出动画
                _tweenFadeOut = _music
                    .DOFade(0f, FadeDuration)           // 淡出到静音
                    .SetEase(Ease.OutQuad)              // 使用缓出二次曲线
                    .SetAutoKill(false)                 // 不自动销毁，可重复使用
                    .OnComplete(() => _music.Stop());   // 动画完成后停止播放
            }
            else
            {
                // 重用现有的Tweener，重启动画
                _tweenFadeOut.Restart();
            }
        }
    }
}