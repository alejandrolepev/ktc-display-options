using System;
#if !IL2CPP
using System.Reflection;
#endif
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace KtcDisplayOptions
{
    public class OptionsRows
    {
        private const float ScreenMargin = 6f;

        private readonly Menu _menu;
        private readonly RectTransform _overlay;
        private readonly RectTransform _panel;
        private readonly RectTransform _list;
        private readonly float _panelHeight;
        private readonly int _originalRows;
        private readonly Toggle _vsync;
        private readonly LocalizedText _vsyncLabel;
        private readonly LocalizedText _vsyncValue;
        private readonly LocalizedText _limitLabel;
        private readonly Text _limitValue;
        private readonly Color _limitColor;
        private readonly Button _lower;
        private readonly Button _higher;
        private string _language;

        public OptionsRows(Menu menu, Action<bool> setVSync, Action<int> stepLimit)
        {
            _menu = menu;
            _overlay = OptionsPanel(menu).GetComponent<RectTransform>();
            _panel = _overlay.Find("Options Panel").GetComponent<RectTransform>();
            _list = _panel.Find("Options").GetComponent<RectTransform>();
            _panelHeight = _panel.sizeDelta.y;
            _originalRows = _list.childCount;

            Toggle fullScreen = _list.Find("Full Screen").GetComponent<Toggle>();
            Toggle tutorials = _list.Find("Tutorials").GetComponent<Toggle>();
            Transform zoom = _list.Find("Zoom");

            GameObject vsyncRow = UnityEngine.Object.Instantiate(fullScreen.gameObject, _list, false);
            GameObject limitRow = UnityEngine.Object.Instantiate(zoom.gameObject, _list, false);
            try
            {
                vsyncRow.name = "KTC VSync";
                limitRow.name = "KTC FPS Limit";
                vsyncRow.transform.SetSiblingIndex(fullScreen.transform.GetSiblingIndex() + 1);
                limitRow.transform.SetSiblingIndex(vsyncRow.transform.GetSiblingIndex() + 1);

                _vsync = vsyncRow.GetComponent<Toggle>();
                _vsync.onValueChanged = new Toggle.ToggleEvent();
                _vsync.onValueChanged.AddListener(ToUnity(enabled => { PlaySound(); setVSync(enabled); }));
                _vsyncLabel = vsyncRow.transform.Find("Label").GetComponent<LocalizedText>();
                _vsyncValue = vsyncRow.transform.Find("ToggleControls/Current").GetComponent<LocalizedText>();

                Transform controls = limitRow.transform.Find("ZoomControls");
                _limitLabel = limitRow.transform.Find("Label").GetComponent<LocalizedText>();
                _limitValue = controls.Find("Current").GetComponent<Text>();
                _limitColor = _limitValue.color;
                _lower = controls.Find("Button Left").GetComponent<Button>();
                _higher = controls.Find("Button Right").GetComponent<Button>();
                _lower.onClick = new Button.ButtonClickedEvent();
                _lower.onClick.AddListener(ToUnity(() => { PlaySound(); stepLimit(-1); }));
                _higher.onClick = new Button.ButtonClickedEvent();
                _higher.onClick.AddListener(ToUnity(() => { PlaySound(); stepLimit(1); }));
            }
            catch
            {
                UnityEngine.Object.Destroy(vsyncRow);
                UnityEngine.Object.Destroy(limitRow);
                throw;
            }

            Link(fullScreen, null, _vsync);
            Link(_vsync, fullScreen, _lower);
            Link(_lower, _vsync, tutorials);
            Link(_higher, _vsync, tutorials);
            Link(tutorials, _lower, null);
        }

        public bool IsVisible => _overlay != null && _overlay.gameObject.activeInHierarchy;

        public bool BelongsTo(Menu menu)
        {
            return _menu == menu && _vsync != null;
        }

        public void Refresh(bool vsync, int limit, int maximum)
        {
            Resize();
            Translate();
            _vsync.SetIsOnWithoutNotify(vsync);
            _vsyncValue.SetKey(vsync ? "menuToggleOn" : "menuToggleOff");
            _lower.interactable = !vsync;
            _higher.interactable = !vsync;
            _limitValue.text = limit.ToString();
            _limitValue.color = vsync ? new Color(_limitColor.r, _limitColor.g, _limitColor.b, 0.35f) : _limitColor;
        }

        private static UnityAction ToUnity(Action action)
        {
#if IL2CPP
            return action;
#else
            return new UnityAction(action);
#endif
        }

        private static UnityAction<bool> ToUnity(Action<bool> action)
        {
#if IL2CPP
            return action;
#else
            return new UnityAction<bool>(action);
#endif
        }

        private static CanvasGroup OptionsPanel(Menu menu)
        {
#if IL2CPP
            return menu.optionsPanel;
#else
            FieldInfo field = typeof(Menu).GetField("optionsPanel", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
            return (CanvasGroup)field.GetValue(menu);
#endif
        }

        private void Resize()
        {
            float wanted = _panelHeight * (_originalRows + 2f) / _originalRows;
            float height = Mathf.Max(_panelHeight, Mathf.Min(wanted, _overlay.rect.height - 2f * ScreenMargin));
            if (!Mathf.Approximately(_panel.sizeDelta.y, height))
            {
                _panel.sizeDelta = new Vector2(_panel.sizeDelta.x, height);
            }
        }

        private void Translate()
        {
            Texts texts = Language.current;
            if (texts.languageName == _language)
            {
                return;
            }
            _language = texts.languageName;
            _vsyncLabel.SetText("VSYNC", true);
            _limitLabel.SetText(Labels.FpsLimit(texts), true);
        }

        private void PlaySound()
        {
            _menu.buttonPressSound.Play();
        }

        private static void Link(Selectable item, Selectable up, Selectable down)
        {
            Navigation navigation = item.navigation;
            if (up != null)
            {
                navigation.selectOnUp = up;
            }
            if (down != null)
            {
                navigation.selectOnDown = down;
            }
            item.navigation = navigation;
        }
    }
}
