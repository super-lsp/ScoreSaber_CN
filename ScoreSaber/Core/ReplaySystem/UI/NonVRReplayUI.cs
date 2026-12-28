using ScoreSaber.Core.ReplaySystem.Data;
using ScoreSaber.Core.ReplaySystem.Playback;
using System.Linq;
using UnityEngine;
using Zenject;

namespace ScoreSaber.Core.ReplaySystem.UI
{
    internal class NonVRReplayUI : MonoBehaviour
    {
        [Inject] private readonly AudioTimeSyncController _audioTimeSyncController = null;
        [Inject] private readonly PosePlayer _posePlayer = null;
        [Inject] private readonly SaberManager _saberManager = null;
        [Inject] private readonly ReplayFile _file = null;

        private GUIStyle _headerStyle;

        private int _currentPosition = 0;
        const int _offset = 16;
        const int _headerOffset = 20;
        private float _initialTimeScale;

        private int _fps;
        private string _leftSaberSpeed;
        private string _rightSaberSpeed;

        protected void Start() {

            _headerStyle = new GUIStyle();
            _headerStyle.fontSize = 16;
            _headerStyle.normal.textColor = Color.white;
            _initialTimeScale = _file.noteKeyframes.FirstOrDefault().TimeSyncTimescale;
            _posePlayer.DidUpdatePose += PosePlayer_DidUpdatePose;
        }

        protected void OnDestroy() {

            _posePlayer.DidUpdatePose -= PosePlayer_DidUpdatePose;
        }

        private void PosePlayer_DidUpdatePose(VRPoseGroup pose) {

            _fps = pose.FPS;
            _leftSaberSpeed = $"{_saberManager.leftSaber.movementDataForLogic.bladeSpeed * (_initialTimeScale / _audioTimeSyncController.timeScale):0.0} m/s";
            _rightSaberSpeed = $"{ _saberManager.rightSaber.movementDataForLogic.bladeSpeed * (_initialTimeScale / _audioTimeSyncController.timeScale):0.0} m/s";
        }

        protected void OnGUI() {

            if (!Plugin.Settings.hideReplayUI) {
                _currentPosition = 0;
                DrawLabel("回放控制 -", header: true);
                DrawLabel("暂停：空格");
                DrawLabel("跳转：1-9");
                DrawLabel("提高时间倍率：+");
                DrawLabel("降低时间倍率：-");
                DrawLabel("隐藏光剑：H");
                DrawLabel("隐藏桌面回放界面：C");
                DrawLabel("回放状态 -", header: true);
                DrawLabel($"当前歌曲时间：{string.Format("{0}:{1:00}", (int)_audioTimeSyncController.songTime / 60, _audioTimeSyncController.songTime % 60f)}");
                DrawLabel($"当前时间倍率：{_audioTimeSyncController.timeScale:P0}");
                DrawLabel($"玩家帧率：{_fps}");
                DrawLabel($"左剑速度：{_leftSaberSpeed}");
                DrawLabel($"右剑速度：{_rightSaberSpeed}");
            }
        }

        protected void Update() {

            if (Input.GetKeyDown(KeyCode.C)) {
                Plugin.Settings.hideReplayUI = !Plugin.Settings.hideReplayUI;
            }
        }

        private void DrawLabel(string text, bool header = false) {

            if (header) {
                _currentPosition += _headerOffset;
                GUI.Label(new Rect(10, _currentPosition, 300, 20), text, _headerStyle);
            } else {
                _currentPosition += _offset;
                GUI.Label(new Rect(10, _currentPosition, 300, 20), text);
            }
        }
    }
}
