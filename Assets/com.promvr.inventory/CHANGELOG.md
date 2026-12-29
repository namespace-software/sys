# История изменений

## [Unreleased]

### Изменено

- Интеграция с Radial Menu использует заранее созданные сектора и обновляет только их содержимое.

### Добавлено

- Добавлен `InventoryStorageTrigger` для автоматического помещения предметов в инвентарь при входе в триггерную область.
- Добавлен метод `InventoryService.TryStoreWorldItem` для сохранения предметов из мира без обращения к VR-адаптеру.
- Обновлена документация по работе с триггерами и API.

## [1.0.0] — Первый релиз

### Добавлено

- Добавлено ядро инвентаря: InventoryService, InventoryItem, InventoryItemDefinition, InventoryStack и InventoryHand.
- Добавлен интерфейс IInventoryRigAdapter для отвязки логики хранения от VR-фреймворка.
- Добавлены UI-компоненты InventoryView, InventorySlotView и InventoryPanel.
- Добавлен InventoryTrigger для управления видимостью панели через триггер.
- Добавлен дополнительный адаптер Hurricane VR.
- Добавлена интеграция InventoryCondition для Scenario System.
- Добавлены sample-ассеты: префаб UI-слота и InventoryItemDefinition.
- Добавлена документация по установке, архитектуре и API.
