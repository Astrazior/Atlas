# Atlas — какие файлы за что отвечают

## Главное окно

### `Systems/AtlasMapUISystem.cs`

Подключает интерфейс Atlas к полноэкранной карте Terraria. Обновляет и рисует мод, обрабатывает наведение и клики по самой карте.

### `UI/States/AtlasMapUIState.cs`

Собирает интерфейс: главную кнопку, окно и вкладки. Здесь задаются их положение, открытие и закрытие.

### `UI/Panels/AtlasNavigationPanel.cs`

Содержимое главного окна. Решает, какой список показать: NPC, точки смерти или будущую новую механику.

### `UI/AtlasMapCategory.cs`

Список доступных вкладок главного окна.

## Кнопки и строки

### `UI/Controls/AtlasBareIconButton.cs`

Кнопка-иконка без рамки и слота. Используется для компаса, мусорки и крестика.

### `UI/Controls/AtlasCategoryTabButton.cs`

Вкладка над окном: внешний вид, активное состояние, наведение и клик.

### `UI/Controls/AtlasNpcRow.cs`

Одна строка NPC в списке. Показывает портрет и имя, переводит карту к NPC.

### `UI/Controls/AtlasDeathPointRow.cs`

Строка точки смерти. Показывает координаты и время, переводит карту к точке и вызывает удаление.

## Окна и подсказки

### `UI/Panels/AtlasDeathDeleteConfirmation.cs`

Окно подтверждения удаления точки смерти.

### `UI/Tooltips/AtlasNpcTooltip.cs`

Большая подсказка NPC с портретом, биомом, расстоянием, характеристиками и домом.

### `UI/Tooltips/AtlasPaperTooltip.cs`

Обычная небольшая бумажная подсказка для кнопок и строк.

## Стили

### `UI/Styling/AtlasTheme.cs`

Все цвета интерфейса: бронза, бумага, вкладки и текст.

### `UI/Rendering/AtlasPanelRenderer.cs`

Рисует формы интерфейса: панели, рамки, объём, градиенты и тени.

## Логика NPC

### `Data/Models/AtlasNpcInfo.cs`

Хранит готовую информацию для подсказки NPC.

### `Data/Resolvers/AtlasNpcInfoResolver.cs`

Находит и рассчитывает информацию NPC: биом, расстояние, дом, статус и характеристики.

### `UI/Controllers/AtlasMapFocusController.cs`

Перемещает карту к указанной мировой точке.

### `UI/Controllers/AtlasNativeMapNpcHoverResolver.cs`

Определяет, на какого NPC наведён курсор на самой карте.

### `UI/Controllers/AtlasNativeDeathMarkerHoverResolver.cs`

Определяет наведение на нативный маркер смерти.

## Тексты и картинки

### `Localization/ru-RU_Mods.Atlas.hjson`

Русские названия и подсказки.

### `Localization/en-US_Mods.Atlas.hjson`

Английские названия и подсказки.

### `Assets/UI/`

Иконки и другие текстуры интерфейса Atlas.

---

# Куда добавлять новую механику

Например, поиск дома, кровати, сундука или другой точки.

1. **Поиск объекта:** новый файл в `Data/Resolvers/`.
2. **Данные результата:** при необходимости новый файл в `Data/Models/`.
3. **Строка или кнопка:** новый файл в `UI/Controls/`.
4. **Новая вкладка:** добавить значение в `AtlasMapCategory`, кнопку в `AtlasMapUIState` и содержимое в `AtlasNavigationPanel`.
5. **Перемещение карты:** использовать `AtlasMapFocusController`.
6. **Цвета:** добавлять только в `AtlasTheme`.
7. **Форма панели или рамки:** менять в `AtlasPanelRenderer`.
8. **Тексты:** добавлять сразу в оба файла `Localization`.

Для поиска назначенного дома NPC нужен отдельный resolver в `Data/Resolvers`, который берёт `homeTileX` и `homeTileY`. Для точки кровати игрока нужен resolver, который получает `SpawnX` и `SpawnY`. Интерфейс должен получать уже готовые координаты и только показывать их или переводить к ним карту.
