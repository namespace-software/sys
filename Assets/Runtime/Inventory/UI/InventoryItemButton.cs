using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _Core.Inventory.UI
{
    /// <summary>
    /// Displays one inventory item and invokes its retrieval action when clicked.
    /// </summary>
    public sealed class InventoryItemButton : MonoBehaviour
    {
        [SerializeField] private Button _button;
        [SerializeField] private TMP_Text _label;
        [SerializeField] private Image _icon;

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

            _onClick = onClick;
            if (_button)
            {
                _button.onClick.RemoveListener(HandleClick);
                _button.onClick.AddListener(HandleClick);
            }
        }

        private void OnDestroy()
        {
            if (_button)
                _button.onClick.RemoveListener(HandleClick);
        }

        private void HandleClick() => _onClick?.Invoke();
    }
}
