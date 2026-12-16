using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _Core.Inventory.UI
{
    /// <summary>
    /// Displays an occupied or empty inventory slot and handles item retrieval.
    /// </summary>
    public sealed class InventorySlotView : MonoBehaviour
    {
        [SerializeField] private Button _button;
        [SerializeField] private TMP_Text _label;
        [SerializeField] private Image _icon;
        [SerializeField] private GameObject _emptySlotVisual;

        private Action _onClick;

        public void Bind(InventoryItem item, Action onClick)
        {
            if (!item)
                throw new ArgumentNullException(nameof(item));

            if (_label)
                _label.text = item.DisplayName;

            if (_icon)
            {
                _icon.sprite = item.Icon;
                _icon.enabled = item.Icon;
            }

            if (_emptySlotVisual)
                _emptySlotVisual.SetActive(false);

            _onClick = onClick;
            SetButtonState(true);
        }

        public void BindEmpty()
        {
            if (_label)
                _label.text = string.Empty;

            if (_icon)
            {
                _icon.sprite = null;
                _icon.enabled = false;
            }

            if (_emptySlotVisual)
                _emptySlotVisual.SetActive(true);

            _onClick = null;
            SetButtonState(false);
        }

        private void SetButtonState(bool interactable)
        {
            if (!_button)
                return;

            _button.onClick.RemoveListener(HandleClick);
            if (interactable)
                _button.onClick.AddListener(HandleClick);

            _button.interactable = interactable;
        }

        private void OnDestroy()
        {
            if (_button)
                _button.onClick.RemoveListener(HandleClick);
        }

        private void HandleClick()
        {
            _onClick?.Invoke();
        }
    }
}
