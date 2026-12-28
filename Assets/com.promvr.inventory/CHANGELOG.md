# История изменений

## [Unreleased]

### Добавлено

- Добавлена опциональная интеграция `InventoryRadialMenuPresenter` для отображения стеков инвентаря в PromVR Radial Menu.
- Добавлено автоматическое обновление пунктов радиального меню при изменении инвентаря.
- Добавлено извлечение одного предмета из выбранного стека.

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
