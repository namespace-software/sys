# PromVR Inventory

**PromVR Inventory** — модульная система хранения предметов для Unity. Ядро не привязано к конкретному VR-фреймворку: взаимодействие с руками и физическими объектами выполняется через `IInventoryRigAdapter`.

## Возможности

- Хранение предметов в слотах с ограниченной вместимостью.
- Объединение предметов в стеки с настраиваемым максимальным размером.
- Данные предмета через inline-поля или общий `InventoryItemDefinition`.
- Добавление предмета из руки и извлечение одной единицы из стека.
- Автоматическое помещение физических предметов в инвентарь при попадании в триггер.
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

## Интеграция с Radial Menu

Интеграция отображает содержимое инвентаря в заранее созданных секторах Radial Menu. Иконки предметов передаются в сектора автоматически, а название выбранного предмета отображается в центральном TMP-тексте меню.

### Настройка Radial Menu

1. Установите пакет **PromVR Radial Menu** отдельно от Inventory.
2. Создайте нужное количество объектов с компонентом `RadialMenuSectorView` и разместите их в меню.
3. В каждом `RadialMenuSectorView` назначьте дочерний компонент **Image** в поле **Icon**. Именно в него будет подставляться иконка предмета из инвентаря.
4. При необходимости назначьте поле **Title** для отображения названия непосредственно в секторе. Если название должно быть только в центре меню, это поле можно оставить пустым.
5. На компоненте `RadialMenu` отключите **Auto Generate Sectors** и добавьте созданные сектора в список **Sector Views** в нужном порядке.
6. Создайте в центре меню объект TextMeshPro (обычный или TextMeshProUGUI) и назначьте его в поле **Selected Item Title** компонента `RadialMenu`.

### Настройка Inventory

1. Добавьте `InventoryRadialMenuPresenter` на объект сцены.
2. Назначьте ссылки на **Inventory Service** и **Radial Menu**.
3. При открытии меню presenter передаст в него предметы из инвентаря: название, количество в стеке и иконку.
4. При наведении или выборе сектора центральный TMP-текст Radial Menu покажет название соответствующего предмета.

Сектора не создаются и не удаляются интеграцией: используются только объекты из списка **Sector Views**. Пустые сектора остаются на месте. Если предметов в инвентаре больше, чем подготовлено секторов, лишние предметы не будут отображены.


## Помещение предметов через триггер

Добавьте `InventoryStorageTrigger` на объект с Collider и включите у Collider параметр **Is Trigger**. Назначьте в компоненте ссылку на `InventoryService`.

Когда объект с компонентом `InventoryItem` входит в область триггера, система пытается сохранить его в инвентаре. Компонент предмета может находиться на самом объекте коллайдера или на одном из его родителей.

- Если в инвентаре уже есть стек с таким же `Item Id`, предмет добавляется в этот стек.
- Если подходящего стека нет, создаётся новый.
- После успешного сохранения объект деактивируется или уничтожается, если его данные добавлены в существующий стек.
- Если вместимости недостаточно или предмет некорректен, он остаётся в сцене.
- Для физического взаимодействия хотя бы один из объектов столкновения должен иметь Rigidbody.

Этот триггер предназначен для помещения предметов в инвентарь из мира. Для сохранения предмета, удерживаемого в руке, используйте `TryStoreHeldItem` или `TryStoreItem`.

## Архитектура

### Core

- **InventoryService** — управляет стеками, проверяет возможность хранения и выполняет добавление/извлечение.
- **InventoryItem** — компонент предмета в мире: ID, имя, иконка, размер стека и количество.
- **InventoryItemDefinition** — ScriptableObject с повторно используемыми данными предмета.
- **InventoryStack** — стек предметов внутри инвентаря.
- **InventoryHand** — идентификатор левой или правой руки.
- **IInventoryRigAdapter** — интерфейс операций с руками и захватом предметов.
- **InventoryStorageTrigger** — сохраняет предметы, попадающие в триггерную область.

### UI

- **InventoryView** — отображает содержимое сервиса и управляет слотами.
- **InventorySlotView** — показывает стек и вызывает извлечение при нажатии.
- **InventoryPanel** — открывает, закрывает и переключает видимость панели.
- **InventoryTrigger** — открывает панель при входе объекта с тегом Player в триггер и закрывает при выходе.

### Дополнительные интеграции

Исходники находятся в `Runtime/Integrations~`. Unity игнорирует папки с суффиксом `~`, поэтому эти скрипты не компилируются автоматически и не ломают базовый пакет при отсутствии сторонних зависимостей.

- **HurricaneVR/HVRInventoryRigAdapter.cs** — адаптер для HVRHandGrabber.
- **ScenarioSystem/InventoryCondition.cs** — условие сценария, ожидающее предмет с заданным ID.
- **RadialMenu/InventoryRadialMenuPresenter.cs** — связывает инвентарь с PromVR Radial Menu.

Для использования интеграций скопируйте нужные исходники из `Runtime/Integrations~` в обычную Runtime-папку проекта после установки соответствующих зависимостей.


## Работа с предметами

У каждого предмета должен быть уникальный `Item Id`. Предметы с одинаковым ID могут объединяться в один стек.

- `TryStoreHeldItem(InventoryHand hand)` — сохранить предмет из указанной руки.
- `TryStoreItem(InventoryItem item)` — сохранить конкретный удерживаемый предмет.
- `TryStoreWorldItem(InventoryItem item)` — сохранить предмет из мира без обращения к VR-адаптеру.
- `CanStoreItem(InventoryItem item)` — проверить возможность хранения.
- `TryRetrieveItem(InventoryStack stack)` — извлечь одну единицу из стека.

При извлечении сервис сначала проверяет предпочтительную руку, затем вторую. Если обе руки заняты, операция завершается без изменения инвентаря.

## API

### InventoryService

Свойства: `Items`, `Capacity`, `RemainingSlots`, `HasFreeSlots`.

Методы: `HasItem`, `GetItemCount`, `CanStoreItem`, `TryGetHeldItem`, `TryStoreHeldItem`, `TryStoreItem`, `TryStoreWorldItem`, `TryRetrieveItem`.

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
│   ├── InventoryStorageTrigger.cs
│   └── Integrations~/
├── Samples~/
│   └── Basic Inventory/
├── package.json
├── README.md
└── CHANGELOG.md
```
