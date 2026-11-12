using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace CatsDice.Presentation.UI
{
    /// <summary>
    /// The title screen: the game's name, the tagline and the menu. New Run is live; the Daily, Court, Codex, Store and
    /// Settings buttons are drawn but wait for their screens in PR 6.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class TitleScreen : MonoBehaviour
    {
        #region Constants

        private const string HiddenClass = "hidden";

        private static readonly IReadOnlyDictionary<string, string> s_menuKeys = new Dictionary<string, string>
        {
            ["daily"] = UiKeys.TitleDaily,
            ["court"] = UiKeys.TitleCourt,
            ["codex"] = UiKeys.TitleCodex,
            ["store"] = UiKeys.TitleStore,
            ["settings"] = UiKeys.TitleSettings,
        };

        #endregion

        #region Serialized Fields

        [SerializeField]
        private UIDocument _document = null!;

        #endregion

        #region Fields

        private readonly List<LocalizedLabel> _labels = new List<LocalizedLabel>();
        private VisualElement? _root;
        private Button _play = null!;
        private Label _loading = null!;
        private Action? _unsubscribePlay;

        #endregion

        #region Properties

        /// <summary>The document's root once bound, for tests that look at the screen.</summary>
        public VisualElement? Root => _root;

        /// <summary>True while New Run can be tapped.</summary>
        public bool IsReady { get; private set; }

        #endregion

        #region Events

        /// <summary>New Run.</summary>
        public event Action? PlayTapped;

        #endregion

        #region Public Methods

        /// <summary>Opens or closes the menu: closed while booting and while a run starts.</summary>
        /// <param name="ready">Whether New Run can be tapped.</param>
        public void SetReady(bool ready)
        {
            EnsureBound();
            IsReady = ready;
            _play.SetEnabled(ready);
            _loading.EnableInClassList(HiddenClass, ready);
        }

        /// <summary>Shows or hides the whole screen; hidden while a run is on screen.</summary>
        /// <param name="visible">Whether the screen shows.</param>
        public void SetVisible(bool visible)
        {
            EnsureBound();
            _root!.EnableInClassList(HiddenClass, !visible);
        }

        #endregion

        #region Private Methods

        private void Awake()
        {
            if (_document == null)
            {
                _document = GetComponent<UIDocument>();
            }
        }

        private void OnEnable()
        {
            if (_document.rootVisualElement != null)
            {
                EnsureBound();
            }
        }

        private void OnDisable()
        {
            _unsubscribePlay?.Invoke();
            _unsubscribePlay = null;
            foreach (LocalizedLabel label in _labels)
            {
                label.Dispose();
            }

            _labels.Clear();
            _root = null;
        }

        private void EnsureBound()
        {
            if (_root != null)
            {
                return;
            }

            VisualElement? root = _document.rootVisualElement;
            _root = root ?? throw new InvalidOperationException("The title document has no root yet; enable its UIDocument first.");
            Bind(_root);
        }

        private void Bind(VisualElement root)
        {
            Track(root.Q<TextElement>("game-title"), UiKeys.TitleName);
            Track(root.Q<TextElement>("tagline"), UiKeys.TitleTagline);
            _play = root.Q<Button>("play");
            Track(_play, UiKeys.TitlePlay);
            Button play = _play;
            Action onPlay = () => PlayTapped?.Invoke();
            play.clicked += onPlay;
            _unsubscribePlay = () => play.clicked -= onPlay;
            foreach (KeyValuePair<string, string> entry in s_menuKeys)
            {
                Button button = root.Q<Button>(entry.Key);
                Track(button, entry.Value);
                button.SetEnabled(false);
            }

            _loading = root.Q<Label>("loading");
            Track(_loading, UiKeys.CommonLoading);
            SetReady(IsReady);
        }

        private void Track(TextElement element, string key)
        {
            var label = new LocalizedLabel(element);
            label.Set(key);
            _labels.Add(label);
        }

        #endregion
    }
}
