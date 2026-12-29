# PromVR Inventory

**PromVR Inventory** — модульная система хранения предметов для Unity. Ядро не зависит от конкретного VR-фреймворка: операции с руками и захватом предметов выполняются через интерфейс `IInventoryRigAdapter`.

## Возможности

- Хранение предметов в слотах с ограниченной вместимостью.
- Объединение одинаковых предметов в стеки с настраиваемым максимальным размером.
- Данные предмета через поля компонента или общий `InventoryItemDefinition`.
- Сохранение предметов из рук и непосредственно из мира.
- Извлечение одной единицы из стека в свободную руку.
- События добавления, извлечения и изменения содержимого инвентаря.
- UI с заранее размещёнными слотами или генерацией слотов из префаба.
- Отдельные Samples для интеграции с Hurricane VR и PromVR Radial Menu.

## Требования

- Unity 6.0 или новее.
- Unity UI (uGUI).
- TextMeshPro.

Интеграции Hurricane VR и PromVR Radial Menu требуют соответствующих пакетов и импортируются отдельно через Samples.

## Установка

В Unity Package Manager выберите **Add package from git URL**:

```text
https://github.com/namespace-software/sys.git?path=/Assets/com.promvr.inventory#feature/vr-inventory
```

Или добавьте зависимость в `Packages/manifest.json`:

```json
{
  "dependencies": {
    "com.promvr.inventory": "https://github.com/namespace-software/sys.git?path=/Assets/com.promvr.inventory#feature/vr-inventory"
  }
}
```

Для стабильной установки используйте Git-тег релиза вместо имени ветки.

## Samples

После установки пакета откройте **Window → Package Management → Package Manager**, выберите **PromVR Inventory** и импортируйте нужный sample.

| Sample | Назначение |
|---|---|
| **Basic Inventory** | Пример определения предмета, UI-слота и демонстрационной сцены. |
| **Hurricane VR Integration** | Адаптер для `HVRHandGrabber`. Перед импортом установите Hurricane VR. |
| **Radial Menu Integration** | Presenter и позиционирование иконок. Перед импортом установите PromVR Radial Menu. |

## Быстрый старт

1. Добавьте `InventoryService` на объект игрока.
2. Реализуйте `IInventoryRigAdapter` для своего рига и назначьте компонент в поле **Rig Adapter Component**.
3. Укажите вместимость инвентаря и предпочтительную руку.
4. Добавьте `InventoryItem` на каждый предмет, который можно хранить.
5. Заполните `Item Id`, имя, иконку и максимальный размер стека. Для повторного использования данных создайте `InventoryItemDefinition`.
6. Добавьте `InventoryView`, назначьте сервис, контейнер слотов и кнопки сохранения предметов из левой и правой рук.
7. Добавьте `InventorySlotView` на префаб слота и назначьте Button, TMP_Text и Image.

У каждого предмета должен быть непустой `Item Id`. Предметы с одинаковым ID могут объединяться в один стек.

## Core

| Тип | Назначение |
|---|---|
| `InventoryService` | Управляет вместимостью, стеками, сохранением и извлечением предметов. |
| `InventoryItem` | Компонент предмета в мире: ID, имя, иконка, размер стека и количество. |
| `InventoryItemDefinition` | ScriptableObject с повторно используемыми данными предмета. |
| `InventoryStack` | Стек предметов одного типа. |
| `InventoryHand` | Идентификатор левой или правой руки. |
| `IInventoryRigAdapter` | Контракт для подключения операций захвата и отпускания предметов к ригу. |

### Подключение собственного рига

Реализуйте `IInventoryRigAdapter` и назначьте компонент в `InventoryService`. Адаптер должен поддерживать получение удерживаемого предмета, проверку доступности руки, отпускание и захват предмета.

## UI

- **InventoryView** — отображает содержимое сервиса и обновляет слоты.
- **InventorySlotView** — отображает стек и вызывает переданное действие при нажатии.
- **InventoryPanel** — открывает, закрывает и переключает видимость панели.
- **InventoryTrigger** — открывает панель при входе объекта с тегом `Player` в триггер и закрывает при выходе.

Для `InventoryView` доступны два режима:
- **Preconfigured** — использует заранее размещённые в контейнере `InventorySlotView`.
- **GenerateFromPrefab** — создаёт слоты из назначенного префаба в соответствии с вместимостью инвентаря.

## Триггеры

### InventoryStorageTrigger

Добавьте `InventoryStorageTrigger` на объект с Collider и включённым **Is Trigger**, затем назначьте `InventoryService`.

Когда объект с `InventoryItem` входит в область триггера, сервис пытается сохранить его без обращения к VR-адаптеру. Компонент предмета может находиться на самом объекте коллайдера или на одном из родителей. Для физического взаимодействия хотя бы один из объектов столкновения должен иметь Rigidbody.

Если предмет нельзя сохранить целиком, он остаётся в сцене.

### InventoryTrigger

Добавьте `InventoryTrigger` на триггерную область и назначьте `InventoryPanel`. Объекты с тегом `Player` будут открывать панель при входе и закрывать её при выходе.

## Работа с предметами

Основные методы `InventoryService`:

| Метод | Назначение |
|---|---|
| `HasItem(string itemId)` | Проверяет наличие предмета с указанным ID. |
| `GetItemCount(string itemId)` | Возвращает суммарное количество единиц предмета. |
| `CanStoreItem(InventoryItem item)` | Проверяет, помещается ли предмет целиком. |
| `TryGetHeldItem(InventoryHand hand, out InventoryItem item)` | Получает предмет из указанной руки. |
| `TryStoreHeldItem(InventoryHand hand)` | Сохраняет предмет из указанной руки. |
| `TryStoreItem(InventoryItem item)` | Находит руку с указанным предметом, отпускает и сохраняет его. |
| `TryStoreWorldItem(InventoryItem item)` | Сохраняет предмет из мира без VR-адаптера. |
| `TryRetrieveItem(InventoryStack stack)` | Извлекает одну единицу из стека в свободную руку. |

При извлечении сначала проверяется предпочтительная рука, затем вторая. Если обе руки заняты, операция завершается без изменения инвентаря.

События `OnItemAdded`, `OnItemRemoved` и `OnChanged` позволяют подписаться на изменение содержимого.

## Интеграция с Hurricane VR

1. Установите Hurricane VR.
2. Импортируйте sample **Hurricane VR Integration**.
3. Добавьте `HVRInventoryRigAdapter` на объект рига.
4. Назначьте левые и правые `HVRHandGrabber`.
5. Укажите этот компонент в поле **Rig Adapter Component** у `InventoryService`.

## Интеграция с PromVR Radial Menu

1. Установите пакет **PromVR Radial Menu**.
2. Импортируйте sample **Radial Menu Integration**.
3. Создайте нужное количество секторов `RadialMenuSectorView` и добавьте их в список **Sector Views** компонента `RadialMenu`.
4. Назначьте Image в поле **Icon** каждого сектора.
5. В поле **Item Title** компонента `InventoryRadialMenuPresenter` назначьте центральный TMP_Text для отображения названия выбранного предмета.
6. Добавьте `InventoryRadialMenuPresenter` и назначьте `InventoryService` и `RadialMenu`.
7. Для автоматического размещения иконок добавьте `RadialMenuIconPosition` и нажмите **Calculate Icon Position** в Inspector.

Интеграция использует только заранее созданные сектора: она не создаёт и не удаляет их. Если предметов меньше, чем секторов, оставшиеся сектора будут пустыми. Если предметов больше, чем подготовлено секторов, лишние предметы не отображаются.

Параметр **Radial Position** задаёт радиальное смещение: `0` — внутренний край, `0.5` — середина, `1` — внешний край. Значения за пределами диапазона `0–1` размещают иконку за границами сектора. **Angle Offset** задаёт дополнительное угловое смещение в градусах.

## Структура пакета

```text
com.promvr.inventory/
├── Runtime/
│   ├── Core/
│   ├── Triggers/
│   └── UI/
│       └── Triggers/
├── Samples~/
│   ├── Basic Inventory/
│   ├── Hurricane VR Integration/
│   │   └── Runtime/
│   └── Radial Menu Integration/
│       ├── Editor/
│       └── Runtime/
├── package.json
├── README.md
└── CHANGELOG.md
```
