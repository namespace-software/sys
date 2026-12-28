# PromVR Inventory

**PromVR Inventory** — модульная система хранения предметов для Unity. Ядро не привязано к конкретному VR-фреймворку: взаимодействие с руками и физическими объектами выполняется через `IInventoryRigAdapter`.

## Возможности

- Хранение предметов в слотах с ограниченной вместимостью.
- Объединение предметов в стеки с настраиваемым максимальным размером.
- Данные предмета через inline-поля или общий `InventoryItemDefinition`.
- Добавление предмета из руки и извлечение одной единицы из стека.
- Выбор предпочтительной руки и автоматическое использование второй свободной руки.
- События изменения инвентаря, добавления и извлечения предметов.
- UI с заранее размещёнными слотами или генерацией слотов из префаба.
- Отделение логики хранения от VR-рига через `IInventoryRigAdapter`.

## Требования

- Unity 6.0 или новее.
- Unity UI (uGUI).
- TextMeshPro.

Интеграция с Hurricane VR требует установленного Hurricane VR. Интеграция со Scenario System требует исходной Scenario System и Odin Inspector.

## Установка

В Package Manager выберите **Add package from git URL**:

```text
https://github.com/namespace-software/sys.git?path=/Assets/com.promvr.inventory#feature/vr-inventory
```

Или добавьте в `Packages/manifest.json`:

```json
{
  "dependencies": {
    "com.promvr.inventory": "https://github.com/namespace-software/sys.git?path=/Assets/com.promvr.inventory#feature/vr-inventory"
  }
}
```

Для стабильной установки используйте Git-тег релиза вместо имени ветки.

## Быстрый старт

1. Добавьте `InventoryService` на объект игрока.
2. Реализуйте `IInventoryRigAdapter` для используемого рига и назначьте компонент в поле **Rig Adapter Component**.
3. Укажите вместимость и предпочтительную руку.
4. Добавьте `InventoryItem` на каждый предмет, который можно хранить.
5. Заполните `Item Id`, имя, иконку и максимальный размер стека. Общие данные можно вынести в `InventoryItemDefinition`.
6. Для UI создайте панель с `InventoryView`, назначьте сервис, контейнер слотов и кнопки хранения из левой/правой руки.
7. Добавьте `InventorySlotView` на префаб слота и назначьте Button, TMP_Text и Image.

В Package Manager доступен sample **Basic Inventory** с префабом слота и примером `InventoryItemDefinition`.

## Архитектура

### Core

- **InventoryService** — управляет стеками, проверяет возможность хранения и выполняет добавление/извлечение.
- **InventoryItem** — компонент предмета в мире: ID, имя, иконка, размер стека и количество.
- **InventoryItemDefinition** — ScriptableObject с повторно используемыми данными предмета.
- **InventoryStack** — стек предметов внутри инвентаря.
- **InventoryHand** — идентификатор левой или правой руки.
- **IInventoryRigAdapter** — интерфейс операций с руками и захватом предметов.

### UI

- **InventoryView** — отображает содержимое сервиса и управляет слотами.
- **InventorySlotView** — показывает стек и вызывает извлечение при нажатии.
- **InventoryPanel** — открывает, закрывает и переключает видимость панели.
- **InventoryTrigger** — открывает панель при входе объекта с тегом Player в триггер и закрывает при выходе.

### Дополнительные интеграции

Исходники находятся в `Runtime/Integrations~`. Unity игнорирует папки с суффиксом `~`, поэтому эти скрипты не компилируются автоматически и не ломают базовый пакет при отсутствии сторонних зависимостей.

- **HurricaneVR/HVRInventoryRigAdapter.cs** — адаптер для HVRHandGrabber.
- **ScenarioSystem/InventoryCondition.cs** — условие сценария, ожидающее предмет с заданным ID.
- **RadialMenu/InventoryRadialMenuPresenter.cs** — связывает инвентарь с PromVR Radial Menu: отображает стеки с иконками и количеством, извлекает один предмет при выборе пункта.

Для использования интеграции скопируйте нужный исходник из `Runtime/Integrations~` в обычную Runtime-папку проекта после установки соответствующих зависимостей. Для HVR нужен namespace HurricaneVR; для Scenario System — Odin Inspector и исходники Scenario System. Для Radial Menu установите пакет PromVR Radial Menu и убедитесь, что его namespace — `_Core.UI.RadialMenu`.

#### Подключение Radial Menu

1. Установите и настройте PromVR Radial Menu.
2. Добавьте `InventoryRadialMenuPresenter` на объект сцены.
3. Назначьте ссылки на `InventoryService` и `RadialMenu`.
4. Вызывайте `Open()` или `Toggle()` у presenter из вашего input-контроллера.

Presenter автоматически подписывается на `InventoryService.OnChanged` и обновляет пункты меню. Название пункта содержит количество, если максимальный размер стека больше одного. При выборе пункта извлекается одна единица из соответствующего стека. Меню закрывается только после успешного извлечения, если включён параметр **Close After Successful Retrieval**.

## Работа с предметами

У каждого предмета должен быть уникальный `Item Id`. Предметы с одинаковым ID могут объединяться в один стек.

Данные можно хранить непосредственно на `InventoryItem` или вынести в `InventoryItemDefinition`, если несколько префабов используют общие параметры.

- `TryStoreHeldItem(InventoryHand hand)` — сохранить предмет из указанной руки.
- `TryStoreItem(InventoryItem item)` — сохранить конкретный удерживаемый предмет.
- `CanStoreItem(InventoryItem item)` — проверить возможность хранения.
- `TryRetrieveItem(InventoryStack stack)` — извлечь одну единицу из стека.

При извлечении сервис сначала проверяет предпочтительную руку, затем вторую. Если обе руки заняты, операция завершается без изменения инвентаря.

## API

### InventoryService

Свойства: `Items`, `Capacity`, `RemainingSlots`, `HasFreeSlots`.

Методы: `HasItem`, `GetItemCount`, `CanStoreItem`, `TryGetHeldItem`, `TryStoreHeldItem`, `TryStoreItem`, `TryRetrieveItem`.

События: `OnItemAdded`, `OnItemRemoved`, `OnChanged`.

### InventoryItem

Свойства: `ItemId`, `DisplayName`, `Icon`, `MaxStackSize`, `Amount`. Метод: `SetAmount(int amount)`.

### IInventoryRigAdapter

Для подключения другого рига реализуйте методы `TryGetHeldItem`, `IsHandAvailable`, `TryRelease` и `TryGrab`.

## Структура

```text
com.promvr.inventory/
├── Runtime/
│   ├── Core/
│   ├── UI/
│   ├── InventoryTrigger.cs
│   └── Integrations~/
│       ├── HurricaneVR/
│       ├── RadialMenu/
│       └── ScenarioSystem/
├── Samples~/
│   └── Basic Inventory/
├── package.json
├── README.md
└── CHANGELOG.md
```

Пакет отвечает за хранение, стеки и базовое UI. Физический захват зависит от реализации `IInventoryRigAdapter`; ядро не управляет конкретными контроллерами, жестами или визуальным оформлением UI.
