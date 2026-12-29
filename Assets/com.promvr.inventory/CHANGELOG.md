# История изменений

## [Unreleased]

### Добавлено

- PromVR Radial Menu добавлен в обязательные зависимости пакета.
- Объединены демонстрационная сцена и интеграции Hurricane VR / Radial Menu в один sample **Inventory VR Demo**.

### Изменено

- Вместо трёх отдельных Samples теперь доступен один общий sample.
- Обновлены README и метаданные пакета с учётом единой демонстрации и обязательной зависимости Radial Menu.
- Интеграционный код Hurricane VR и Radial Menu размещён рядом в одном sample.

## [1.0.0] — Первый релиз

### Добавлено

- Добавлено ядро инвентаря: InventoryService, InventoryItem, InventoryItemDefinition, InventoryStack и InventoryHand.
- Добавлен интерфейс IInventoryRigAdapter для отвязки логики хранения от VR-фреймворка.
- Добавлены UI-компоненты InventoryView, InventorySlotView и InventoryPanel.
- Добавлен InventoryTrigger для управления видимостью панели через триггер.
- Добавлен дополнительный адаптер Hurricane VR.
- Добавлена интеграция Radial Menu: отображение предметов в заранее созданных секторах и позиционирование иконок.
- Добавлен InventoryStorageTrigger для автоматического помещения предметов из мира в инвентарь.
- Добавлены sample-ассеты и документация по установке, архитектуре и API.
