using Solitaire.Models;
using UnityEngine;
using Zenject;

namespace Solitaire.Installers
{
    /// <summary>
    /// 游戏配置安装器：使用Zenject框架将ScriptableObject配置对象绑定到依赖注入容器。
    /// 继承自ScriptableObjectInstaller，允许通过Unity编辑器创建和配置。
    /// 用于集中管理游戏、卡牌和音频的配置数据。
    /// </summary>
    [CreateAssetMenu(fileName = "GameConfigInstaller", menuName = "Installers/GameConfigInstaller")]
    public class GameConfigInstaller : ScriptableObjectInstaller<GameConfigInstaller>
    {
        // 游戏配置：包含游戏规则、得分设置等
        [SerializeField]
        private Game.Config _game;

        // 卡牌配置：包含卡牌外观、尺寸等设置
        [SerializeField]
        private Card.Config _card;

        // 音频配置：包含音效、背景音乐等设置
        [SerializeField]
        private Audio.Config _audio;

        /// <summary>
        /// 安装绑定：将配置对象注册到Zenject容器中
        /// 使用BindInstances方法将序列化字段直接绑定为单例实例
        /// </summary>
        public override void InstallBindings()
        {
            // 绑定配置对象为容器中的单例，以便在其他类中通过依赖注入使用
            Container.BindInstances(_game);
            Container.BindInstances(_card);
            Container.BindInstances(_audio);
        }
    }
}
