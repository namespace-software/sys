# PromVR Radial Menu

**PromVR Radial Menu** — модульный UPM-пакет для создания кругового меню на базе Unity UI (uGUI). Пакет не зависит от конкретной игровой системы и подходит для выбора инструментов, действий, режимов и других элементов интерфейса.

## Возможности

- Круговое меню с настраиваемым угловым диапазоном: полный круг или частичная дуга.
- Настраиваемые внутренний и внешний радиусы.
- Равномерное распределение элементов по дуге.
- Линейный зазор между секторами с одинаковой шириной у внутреннего и внешнего края.
- Генерация и синхронизация секторов в Unity Editor.
- Сохранение созданных экземпляров и ручной настройки дочерних RectTransform.
- Наведение, выбор и подтверждение через Unity EventSystem.
- Стандартные переходы Selectable и настройка цветов через Inspector.
- Отображение названия выбранного сектора в центральном TMP Text.
- C# events и UnityEvents для интеграции с пользовательской логикой.

## Требования

- Unity 6.0 или новее.
- Unity UI (uGUI).
- TextMeshPro.

Зависимости устанавливаются через Package Manager автоматически.

## Установка

### Через Git URL

В Package Manager выберите **Add package from git URL** и укажите:

```text
https://github.com/namespace-software/sys.git?path=/Assets/Runtime/UI/RadialMenu#feature/radial-menu
```

Или добавьте зависимость в Packages/manifest.json:

```json
{
  "dependencies": {
    "com.promvr.radial-menu": "https://github.com/namespace-software/sys.git?path=/Assets/Runtime/UI/RadialMenu#feature/radial-menu"
  }
}
```

Для стабильного использования рекомендуется указывать Git-тег релиза вместо имени ветки.

## Быстрый старт

1. Создайте UI-объект с компонентом RadialMenu.
2. Назначьте Menu Rect или оставьте поле пустым — тогда будет использован RectTransform самого объекта.
3. При необходимости добавьте в центр меню TMP Text и назначьте его в поле Selected Item Title.
4. Назначьте префаб сектора в поле Sector Prefab. В качестве основы можно использовать Sector.prefab из пакета.
5. Добавьте элементы в список Items.
6. Оставьте включённым Auto Generate Sectors.
7. Нажмите **Generate Sectors** в Inspector компонента RadialMenu.
8. При необходимости раскройте __GeneratedSectors и настройте расположение иконки и заголовка внутри каждого сектора.
9. Убедитесь, что в сцене есть EventSystem, а на Canvas — GraphicRaycaster.

Пример заполнения меню из кода:

```csharp
using System.Collections.Generic;
using _Core.UI.RadialMenu;
using UnityEngine;

public sealed class RadialMenuExample : MonoBehaviour
{
    [SerializeField] private RadialMenu _menu;
    [SerializeField] private Sprite _firstIcon;
    [SerializeField] private Sprite _secondIcon;

    private void Start()
    {
        _menu.SetItems(new List<RadialMenuItemData>
        {
            new RadialMenuItemData("First", _firstIcon),
            new RadialMenuItemData("Second", _secondIcon)
        });

        _menu.ItemSelected += HandleItemSelected;
    }

    private void OnDestroy()
    {
        if (_menu != null)
            _menu.ItemSelected -= HandleItemSelected;
    }

    private void HandleItemSelected(RadialMenuItemData item)
    {
        Debug.Log($"Selected: {item.Title}");
    }
}
```

Открытие меню:

```csharp
_menu.Open();
```

## Настройка геометрии

Параметры находятся в секции Sector Layout компонента RadialMenu.

| Параметр | Описание |
| --- | --- |
| Start Angle | Начальный угол меню. 0° направлен вверх. |
| Arc Angle | Общий угловой диапазон меню, от 0° до 360°. |
| Clockwise | Направление распределения секторов. |
| Inner Radius | Радиус внутренней границы кольца. |
| Outer Radius | Радиус внешней границы кольца. |
| Sector Gap | Линейная ширина промежутка между соседними секторами в единицах Canvas. |

Угловой диапазон делится поровну между элементами. Sector Gap задаёт линейную ширину зазора, поэтому видимый промежуток не расширяется к внешнему краю кольца.

Геометрия сектора строится компонентом RadialMenuSectorGraphic. Он также фильтрует raycast, чтобы клики проходили только по видимой части сектора.

## Генерация секторов в Editor

У компонента RadialMenu есть три команды:

- **Generate Sectors** — создаёт или удаляет экземпляры так, чтобы их количество совпадало с количеством элементов. Существующие экземпляры по возможности сохраняются.
- **Refresh Sectors** — обновляет данные и геометрию, не меняя RectTransform дочерних иконок и заголовков.
- **Clear Generated Sectors** — удаляет только контейнер и экземпляры, созданные этим меню.

Сгенерированные объекты находятся в дочернем контейнере __GeneratedSectors и сохраняются в сцене. Изменения префаба сектора не требуются.

Если автоматическая генерация отключена, назначьте заранее размещённые RadialMenuSectorView в список Sector Views.

## Визуальные состояния

RadialMenuSectorView наследуется от Unity Selectable. Цветовые переходы настраиваются стандартными средствами Unity в Inspector:

- Transition — например, Color Tint.
- Target Graphic — компонент RadialMenuSectorGraphic.
- Normal Color, Highlighted Color, Pressed Color, Selected Color, Disabled Color.
- Fade Duration.

Логически выбранный сектор использует встроенное состояние Selected. При наведении и нажатии сохраняется приоритет стандартных состояний Unity.

## API

### RadialMenu

- SetItems(IReadOnlyList<RadialMenuItemData> items) — заменить набор элементов, пропуская пустые записи.
- GenerateSectors() — синхронизировать созданные сектора с количеством элементов.
- RefreshSectors() — обновить привязку данных и геометрию.
- ClearGeneratedSectors() — удалить сгенерированные сектора.
- GetItem(int index) — получить элемент по индексу.
- SelectItem(int index) / SelectItem(RadialMenuItemData item) — выбрать элемент.
- ConfirmSelection() — подтвердить текущий выбор.
- Open(), Close(), Toggle() — управлять видимостью.

Свойства состояния: SelectedIndex, SelectedItem, Items, SectorViews, IsOpen.

События: SelectionChanged, ItemSelected, а также UnityEvents OnSelectionChanged и OnItemSelected. Поле Selected Item Title автоматически показывает название сектора при наведении/выборе и очищается при сбросе выбора.

### RadialMenuSectorView

- Bind(data, menu, index) — привязать данные и меню.
- Unbind() — снять привязку.
- SetContent(title, icon) — изменить отображаемое содержимое.
- SetSelected(bool selected) — изменить состояние выбора.

### RadialMenuSectorGraphic

- SetSector(...) — настроить геометрию сектора.
- InnerRadius, OuterRadius, StartAngle, SweepAngle, Clockwise, Gap — параметры геометрии.

## Структура

```text
RadialMenu/
├── Editor/
│   └── RadialMenuEditor.cs
├── RadialMenu.cs
├── RadialMenuItemData.cs
├── RadialMenuSectorGraphic.cs
├── RadialMenuSectorView.cs
├── Sector.prefab
├── package.json
├── README.md
└── CHANGELOG.md
```

## Ограничения

Пакет предоставляет UI и события выбора, но не содержит логики инвентаря, экипировки или выполнения игровых действий. Такая логика реализуется в проекте-потребителе через события меню.
