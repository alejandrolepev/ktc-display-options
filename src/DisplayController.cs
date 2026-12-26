using BepInEx.Configuration;
using BepInEx.Logging;
using Coatsink.Common;
using UnityEngine;

namespace KtcDisplayOptions
{
    public class DisplayController
    {
        private readonly ManualLogSource _log;
        private readonly ConfigEntry<bool> _vsync;
        private readonly ConfigEntry<int> _limit;
        private int _maximum = FrameRate.Minimum;
        private OptionsRows _rows;
        private bool _failed;
        private bool _macSync;
        private float _nextCheck;

        public DisplayController(ConfigFile config, ManualLogSource log)
        {
            _log = log;
            _vsync = config.Bind("Display", "VSync", true, "Synchronize the game with the refresh rate of the monitor. While on, the FPS limit is not used.");
            _limit = config.Bind("Display", "FpsLimit", FrameRate.Unlimited, "Highest frame rate while VSync is off, from 60 up. 0 follows the maximum of the monitor.");
            RefreshDisplay();
            _log.LogInfo($"Ready. The monitor allows up to {_maximum} fps.");
        }

        public void Update()
        {
            if (Time.unscaledTime >= _nextCheck)
            {
                _nextCheck = Time.unscaledTime + 1f;
                RefreshDisplay();
            }
            Apply();
            Menu menu = SingletonMonoBehaviour<Menu>.Inst;
            if (menu == null || _failed)
            {
                return;
            }

            if (_rows == null || !_rows.BelongsTo(menu))
            {
                try
                {
                    _rows = new OptionsRows(menu, SetVSync, StepLimit);
                }
                catch (System.Exception error)
                {
                    _failed = true;
                    _log.LogError($"The options could not be added to the menu. Use the settings file instead. {error}");
                    return;
                }
            }

            if (_rows.IsVisible)
            {
                _rows.Refresh(_vsync.Value, FrameRate.Closest(_limit.Value, _maximum), _maximum);
            }
        }

        private void RefreshDisplay()
        {
            _maximum = FrameRate.MonitorMaximum();
            _macSync = MacDisplay.SetSync(_vsync.Value);
        }

        private void SetVSync(bool enabled)
        {
            _vsync.Value = enabled;
            _nextCheck = 0f;
        }

        private void StepLimit(int direction)
        {
            _limit.Value = FrameRate.Next(_limit.Value, direction, _maximum);
        }

        private void Apply()
        {
            int count = _vsync.Value && !_macSync ? 1 : 0;
            int limit = _vsync.Value ? (_macSync ? _maximum : -1) : FrameRate.Closest(_limit.Value, _maximum);
            if (QualitySettings.vSyncCount != count)
            {
                QualitySettings.vSyncCount = count;
            }
            if (Application.targetFrameRate != limit)
            {
                Application.targetFrameRate = limit;
            }
        }
    }
}
