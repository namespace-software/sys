using System.Collections;
using _Core._ScenarioSystem.Component.Condition;
using Sirenix.OdinInspector;
using UnityEngine;

namespace _Core.Inventory.Integrations.ScenarioSystem
{
    /// <summary>
    /// Completes when an item with the configured ID is present in the inventory.
    /// </summary>
    public sealed class InventoryCondition : ConditionBase
    {
        [BoxGroup("Inventory"), PropertyOrder(100)]
        [SerializeField] private InventoryService _inventory;

        [BoxGroup("Inventory"), PropertyOrder(101)]
        [SerializeField] private string _itemId;

        private bool _isSatisfied;

        public override void SetupCondition()
        {
            if (!_inventory)
            {
                Debug.LogError("InventoryCondition: InventoryService is not assigned.");
                return;
            }

            _isSatisfied = _inventory.HasItem(_itemId);
            _inventory.OnItemAdded += HandleItemAdded;

            // ConditionBase assigns State.Init only after SetupCondition returns.
            if (_isSatisfied)
                CoroutineRunner.RunCoroutine(ResolveAfterInitialization(), _inventory.gameObject);
        }

        public override void CheckCondition()
        {
            // ConditionBase sets State.Init after SetupCondition, so resolve here rather than during setup.
            if (State == _ScenarioSystem.Component.State.Init && _isSatisfied)
                Resolve();
        }

        public override void DisableCondition()
        {
            if (_inventory)
                _inventory.OnItemAdded -= HandleItemAdded;

            base.DisableCondition();
        }

        private IEnumerator ResolveAfterInitialization()
        {
            yield return null;
            if (State == _ScenarioSystem.Component.State.Init && _isSatisfied)
                Resolve();
        }

        private void HandleItemAdded(InventoryItem item)
        {
            if (!item || item.ItemId != _itemId)
                return;

            _isSatisfied = true;
            if (State == _ScenarioSystem.Component.State.Init)
                Resolve();
        }

        private void Resolve()
        {
            State = _ScenarioSystem.Component.State.Success;
            DisableCondition();
            OnConditionResolved?.Invoke();
            OnResolved?.Invoke(this, true);
        }
    }
}
