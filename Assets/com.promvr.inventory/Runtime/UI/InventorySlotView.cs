using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _Core.Inventory.UI
{

    /// <summary>Displays one inventory stack and forwards click requests.</summary>
    public sealed class InventorySlotView : MonoBehaviour
    {
        [SerializeField] private Button _button;
        [SerializeField] private TMP_Text _label;
        [SerializeField] private Image _icon;
        [SerializeField] private TMP_Text _capacityLabel;

        private Action _onClick;

        /// <summary>Displays the specified stack and configures the slot's click action.</summary>
        /// <param name="stack">The stack to display. Must contain a valid item.</param>
        /// <param name="onClick">The action invoked when the populated slot is clicked.</param>
        /// <exception cref="ArgumentNullException">Thrown when the stack is null or has no item.</exception>
        public void Bind(InventoryStack stack, Action onClick)
        {
            if (stack == null || !stack.Item)
                throw new ArgumentNullException(nameof(stack));

            if (_label)
                _label.text = stack.DisplayName;

            if (_icon)
            {
                _icon.sprite = stack.Icon;
                _icon.enabled = stack.Icon;
            }

            if (_capacityLabel)
            {
                bool showCapacity = stack.MaxStackSize > 1;
                _capacityLabel.gameObject.SetActive(showCapacity);
                if (showCapacity)
                    _capacityLabel.text = $"{stack.Count} / {stack.MaxStackSize}";
            }

            _onClick = onClick;
            SetButtonState(true);
        }

        /// <summary>Clears the slot visuals and disables its button.</summary>
        public void BindEmpty()
        {
            if (_label)
                _label.text = string.Empty;
            if (_icon)
            {
                _icon.sprite = null;
                _icon.enabled = false;
            }
            if (_capacityLabel)
            {
                _capacityLabel.text = string.Empty;
                _capacityLabel.gameObject.SetActive(false);
            }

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