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
- Интеграции с Hurricane VR и PromVR Radial Menu.

## Требования

- Unity 6.0 или новее.
- Unity UI (uGUI).
- TextMeshPro.
- PromVR Radial Menu — устанавливается как обязательная зависимость пакета.
- Hurricane VR — требуется для использования VR-адаптера и sample-сцены.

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

PromVR Radial Menu указан в `package.json` как обязательная UPM-зависимость версии `1.0.0`. Убедитесь, что пакет доступен Package Manager через используемый источник пакетов.

Для стабильной установки используйте Git-тег релиза вместо имени ветки.

## Sample

После установки пакета откройте **Window → Package Management → Package Manager**, выберите **PromVR Inventory** и импортируйте **Inventory VR Demo**.

Sample объединяет демонстрационные ассеты, сцену и интеграционный код:
- `HVRInventoryRigAdapter` — связывает `InventoryService` с левым и правым `HVRHandGrabber`.
- `InventoryRadialMenuPresenter` — отображает содержимое инвентаря в заранее созданных секторах Radial Menu.
- `RadialMenuIconPosition` — рассчитывает положение иконки внутри сектора; кнопка **Calculate Icon Position** доступна в Inspector.

Перед импортом sample установите Hurricane VR. PromVR Radial Menu устанавливается как зависимость PromVR Inventory.

В сцене назначьте `HVRInventoryRigAdapter` на объект VR-рига, укажите в нём левые и правые `HVRHandGrabber`, а затем назначьте адаптер в поле **Rig Adapter Component** компонента `InventoryService`. Для кругового меню добавьте `InventoryRadialMenuPresenter`, назначьте `InventoryService`, `RadialMenu` и центральный TMP_Text в поле **Item Title**.

Создайте нужное количество секторов `RadialMenuSectorView` и добавьте их в список **Sector Views** компонента `RadialMenu`. Назначьте Image в поле **Icon** каждого сектора. Интеграция использует заранее созданные сектора и не создаёт/не удаляет их. Если предметов меньше, чем секторов, оставшиеся сектора будут пустыми; лишние предметы не отображаются.

Параметр **Radial Position** задаёт радиальное смещение: `0` — внутренний край, `0.5` — середина, `1` — внешний край. Значения за пределами диапазона `0–1` размещают иконку за границами сектора. **Angle Offset** задаёт дополнительное угловое смещение в градусах.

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

## Структура пакета

```text
com.promvr.inventory/
├── Runtime/
│   ├── Core/
│   ├── Triggers/
│   └── UI/
│       └── Triggers/
├── Samples~/
│   └── Inventory VR Demo/
│       ├── Editor/
│       ├── Runtime/
│       └── Scenes/
├── package.json
├── README.md
└── CHANGELOG.md
```
