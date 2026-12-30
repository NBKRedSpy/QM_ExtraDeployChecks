using System;
using HarmonyLib;
using MGSC;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace QM_ExtraDeployChecks
{
    public class ScrollableConfirmDialogWindow : MonoBehaviour
    {
        private CommonButton _yesButton;
        private CommonButton _noButton;
        private TextMeshProUGUI _caption;
        private ScrollRect _scrollRect;
        private RectTransform _backgroundRect;
        private RectTransform _windowRect;
        private float _baseCaptionHeight;
        private float _baseBackgroundHeight;
        private float _baseWindowHeight;
        private Vector2 _viewportSize;
        private Action<ConfirmDialogWindow.Option> _onOptionSelected;

        public static void Show(string message, Action<ConfirmDialogWindow.Option> onOptionSelected)
        {
            var views = SingletonMonoBehaviour<UI>.Instance._instantiatedViews;
            if (!views.TryGetValue(typeof(ScrollableConfirmDialogWindow), out var view))
            {
                view = Create();
                views.Add(typeof(ScrollableConfirmDialogWindow), view);
            }

            var dialog = (ScrollableConfirmDialogWindow)view;
            dialog.Configure(message, onOptionSelected);
            UI.Chain<ScrollableConfirmDialogWindow>().Show();
        }

        private static ScrollableConfirmDialogWindow Create()
        {
            var template = UI.Get<ConfirmDialogWindow>();
            var staging = new GameObject("ScrollableConfirmDialogStaging");
            staging.SetActive(false);
            var copy = Instantiate(template.gameObject, staging.transform);
            copy.SetActive(false);
            copy.transform.SetParent(UI.ScreenRoot, false);
            Destroy(staging);
            copy.name = nameof(ScrollableConfirmDialogWindow);

            var original = copy.GetComponent<ConfirmDialogWindow>();
            var yesButton = original._yesButton;
            var noButton = original._noButton;
            var caption = original._caption;
            // Remove the original before activation so its button handlers are never registered.
            DestroyImmediate(original);

            var dialog = copy.AddComponent<ScrollableConfirmDialogWindow>();
            dialog._yesButton = yesButton;
            dialog._noButton = noButton;
            dialog._caption = caption;
            dialog.CreateScrollArea();
            yesButton.OnClick += dialog.YesButtonOnClick;
            noButton.OnClick += dialog.NoButtonOnClick;
            return dialog;
        }

        private void CreateScrollArea()
        {
            var textRect = _caption.rectTransform;
            var parent = textRect.parent;
            _backgroundRect = (RectTransform)parent;
            _windowRect = (RectTransform)parent.parent;
            _baseCaptionHeight = textRect.rect.height;
            _baseBackgroundHeight = _backgroundRect.rect.height;
            _baseWindowHeight = _windowRect.rect.height;
            int siblingIndex = textRect.GetSiblingIndex();
            var root = new GameObject("ScrollableCaption", typeof(RectTransform), typeof(ScrollRect));
            root.layer = textRect.gameObject.layer;
            var rootRect = (RectTransform)root.transform;
            rootRect.SetParent(parent, false);
            rootRect.SetSiblingIndex(siblingIndex);
            rootRect.anchorMin = textRect.anchorMin;
            rootRect.anchorMax = textRect.anchorMax;
            rootRect.pivot = textRect.pivot;
            rootRect.sizeDelta = textRect.sizeDelta;
            rootRect.anchoredPosition3D = textRect.anchoredPosition3D;
            rootRect.localRotation = textRect.localRotation;
            rootRect.localScale = textRect.localScale;

            var viewport = new GameObject("Viewport", typeof(RectTransform), typeof(Image), typeof(RectMask2D));
            viewport.layer = root.layer;
            var viewportRect = (RectTransform)viewport.transform;
            viewportRect.SetParent(rootRect, false);
            viewportRect.anchorMin = Vector2.zero;
            viewportRect.anchorMax = Vector2.one;
            viewportRect.offsetMin = Vector2.zero;
            viewportRect.offsetMax = new Vector2(-10f, 0f);
            viewport.GetComponent<Image>().color = Color.clear;

            textRect.SetParent(viewportRect, false);
            textRect.anchorMin = new Vector2(0f, 1f);
            textRect.anchorMax = new Vector2(1f, 1f);
            textRect.pivot = new Vector2(0.5f, 1f);
            textRect.anchoredPosition = Vector2.zero;
            textRect.sizeDelta = Vector2.zero;
            textRect.localScale = Vector3.one;
            textRect.localRotation = Quaternion.identity;
            _caption.textWrappingMode = TextWrappingModes.Normal;
            _caption.overflowMode = TextOverflowModes.Overflow;

            var bar = new GameObject("Scrollbar", typeof(RectTransform), typeof(Image), typeof(Scrollbar));
            bar.layer = root.layer;
            var barRect = (RectTransform)bar.transform;
            barRect.SetParent(rootRect, false);
            barRect.anchorMin = new Vector2(1f, 0f);
            barRect.anchorMax = Vector2.one;
            barRect.pivot = new Vector2(1f, 0.5f);
            barRect.sizeDelta = new Vector2(6f, 0f);
            barRect.anchoredPosition = Vector2.zero;
            bar.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0.15f);

            var handle = new GameObject("Handle", typeof(RectTransform), typeof(Image));
            handle.layer = root.layer;
            var handleRect = (RectTransform)handle.transform;
            handleRect.SetParent(barRect, false);
            handleRect.anchorMin = Vector2.zero;
            handleRect.anchorMax = Vector2.one;
            handleRect.offsetMin = Vector2.zero;
            handleRect.offsetMax = Vector2.zero;
            var handleImage = handle.GetComponent<Image>();
            handleImage.color = new Color(1f, 1f, 1f, 0.7f);
            var scrollbar = bar.GetComponent<Scrollbar>();
            scrollbar.handleRect = handleRect;
            scrollbar.targetGraphic = handleImage;
            scrollbar.direction = Scrollbar.Direction.BottomToTop;

            _scrollRect = root.GetComponent<ScrollRect>();
            _scrollRect.viewport = viewportRect;
            _scrollRect.content = textRect;
            _scrollRect.horizontal = false;
            _scrollRect.movementType = ScrollRect.MovementType.Clamped;
            _scrollRect.scrollSensitivity = Data.Global.MouseScrollSensitivity;
            _scrollRect.verticalScrollbar = scrollbar;
            _scrollRect.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;
        }

        private void Configure(string message, Action<ConfirmDialogWindow.Option> onOptionSelected)
        {
            _caption.text = message.ColorFirstLetter(Colors.Yellow);
            Localization.ActualizeFontAndSize(_caption, TextContext.LongText);
            const string sampleLines = "Ag\nAg\nAg\nAg\nAg\nAg\nAg\nAg\nAg\nAg";
            float minimumHeight = _caption.GetPreferredValues(sampleLines).y;
            float extraHeight = Mathf.Max(0f, minimumHeight - _baseCaptionHeight);
            _windowRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, _baseWindowHeight + extraHeight);
            _backgroundRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, _baseBackgroundHeight + extraHeight);
            _yesButton.ChangeLabel("ui.dialog.yes");
            _noButton.ChangeLabel("ui.dialog.no_option");
            _onOptionSelected = onOptionSelected;
            _viewportSize = Vector2.zero;
            _scrollRect.StopMovement();
        }

        private void OnEnable()
        {
            SingletonMonoBehaviour<TooltipFactory>.Instance.HideTooltip();
            SingletonMonoBehaviour<TooltipFactory>.Instance.HideSimpleTextTooltip();
            UI.Navigation.Select(_yesButton);
            Canvas.ForceUpdateCanvases();
            ResizeContent();
            _scrollRect.verticalNormalizedPosition = 1f;
        }

        private void OnDisable()
        {
            _onOptionSelected = null;
        }

        private void LateUpdate()
        {
            if (_viewportSize != _scrollRect.viewport.rect.size)
            {
                ResizeContent();
            }

            var activeViews = UI.GetActiveViews();
            var input = SingletonMonoBehaviour<InputController>.Instance;
            float scrollRange = _scrollRect.content.rect.height - _scrollRect.viewport.rect.height;
            if (activeViews.Count > 0 && activeViews[0] == this &&
                input.Mode != InputController.InputMode.KeyboardAndMouse && scrollRange > 2f)
            {
                float scroll = input.GetAxis("UI", "Scroll", out var pressedCount).y;
                if (scroll != 0f)
                {
                    float speed = Data.Global.ScrollAbsSpeed;
                    if (input.IsKey("UI_FastScroll", null, raw: true))
                    {
                        speed *= Data.Global.FastScrollMult;
                    }
                    _scrollRect.verticalNormalizedPosition = Mathf.Clamp01(
                        _scrollRect.verticalNormalizedPosition + Mathf.Sign(scroll) * Time.deltaTime * speed / scrollRange);
                }
            }
        }

        private void ResizeContent()
        {
            _viewportSize = _scrollRect.viewport.rect.size;
            if (_viewportSize.x <= 0f || _viewportSize.y <= 0f)
            {
                return;
            }

            float height = _caption.GetPreferredValues(_viewportSize.x, 0f).y;
            _caption.rectTransform.SetSizeWithCurrentAnchors(
                RectTransform.Axis.Vertical, Mathf.Max(_viewportSize.y, height));
        }

        private void YesButtonOnClick(CommonButton button, int clickCount)
        {
            SelectOption(ConfirmDialogWindow.Option.Yes);
        }

        private void NoButtonOnClick(CommonButton button, int clickCount)
        {
            SelectOption(ConfirmDialogWindow.Option.No);
        }

        private void SelectOption(ConfirmDialogWindow.Option option)
        {
            var callback = _onOptionSelected;
            UI.Hide<ScrollableConfirmDialogWindow>();
            callback?.Invoke(option);
        }

        [HarmonyPatch(typeof(UI), nameof(UI.ReleaseViews))]
        private static class ReleaseViewsPatch
        {
            private static void Prefix(UI __instance)
            {
                var views = __instance._instantiatedViews;
                if (views.TryGetValue(typeof(ScrollableConfirmDialogWindow), out var view))
                {
                    // This runtime-created view has no prefab entry in the game's TypeCache.
                    views.Remove(typeof(ScrollableConfirmDialogWindow));
                    Destroy(((ScrollableConfirmDialogWindow)view).gameObject);
                }
            }
        }
    }
}
