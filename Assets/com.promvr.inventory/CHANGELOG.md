# История изменений

## [Unreleased]

### Добавлено

- Добавлен компонент `RadialMenuIconPosition` для расчёта положения иконок в заранее созданных секторах Radial Menu.
- Добавлена кнопка **Calculate Icon Position** в Inspector для применения рассчитанной позиции в Edit Mode.
- Добавлены параметры радиального смещения за пределы сектора и дополнительного углового смещения.
- Добавлена документация по настройке интеграции с Radial Menu: иконки в секторах и название выбранного предмета в центральном TMP-тексте.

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
