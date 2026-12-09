# BestJam — «Последний гость»: UI и игровой шаблон

> В проект также встроена игра «Последний гость». Её запуск, слоты под ассеты и
> правила контента описаны в `GAME_README.md`.

Шаблон главного меню, паузы, настроек, загрузки и переключения сцен.
UI сделан на **UI Toolkit (UIDocument)**, ввод — на **Input System**.
Шрифты: **PT Mono** для текста и **PT Serif Bold** для заголовков (SDF, кириллица).
Масштабирование — целочисленное.

## Быстрый старт

1. Открой `Assets/Scenes/Bootstrap.unity`.
2. Нажми Play.
3. Дальше `Bootstrap` загрузит `MainMenu`, кнопка «Играть» загрузит `Gameplay`.

`Bootstrap` уже стоит первым в Build Settings. Не удаляй объект `App Root` из
`Bootstrap`: он помечен `DontDestroyOnLoad` и держит UI, настройки, звук и загрузку сцен.

## Структура

```
Assets/
  Scenes/
    Bootstrap.unity      — постоянный AppRoot + UIDocument
    MainMenu.unity       — пустая сцена с камерой (визуал даёт UI)
    Gameplay.unity       — сцена-заготовка для игры
  Scripts/
    Core/
      AppRoot.cs         — жизненный цикл, пауза, переключение сцен
      AppSettings.cs     — PlayerPrefs, громкость, VSync, render scale
      AudioService.cs    — музыка / SFX
    UI/
      AppUI.cs           — один UIDocument, экраны, шрифты и целочисленный масштаб
      UIScreen.cs        — база для экранов
      MainMenuScreen.cs
      PauseScreen.cs
      SettingsScreen.cs
      HudScreen.cs
      LoadingScreen.cs
  UI/
    App.uxml
    PanelSettings.asset
    Screens/*.uxml
    Styles/Theme.uss
    Styles/DefaultTheme.tss
    Textures/*.png
    Fonts/PTMono-Regular.ttf
    Fonts/PTSerif-Bold.ttf
  Editor/
    BestJamTemplateSetup.cs
```

## Как это работает

- Все экраны создаются **один раз** при старте и переключаются через
  `display: flex / none`. Никаких `Instantiate` на каждый клик.
- Один `PanelSettings` на всё приложение. `AppUI` каждый кадр проверяет только
  изменение размера экрана и ставит `PanelSettings.scale` в целое число
  (360 px по высоте — базовая высота). Благодаря этому пиксели не мылятся.
- Шрифт генерируется в рантайме из TTF: маленький raster-атлас 512×512,
  `FilterMode.Point`, без SDF. Это сильно дешевле, чем SDF-атлас 1024×1024.
- Пауза: `Player/Pause` в `InputSystem_Actions.inputactions`
  (Esc, P, gamepad Start) + кнопка «II» в HUD для телефона.
- В `Gameplay` нет Global Volume и постобработки. Камера без HDR/MSAA/shadows.

## Настройки

`Settings.uxml` содержит:

- общая громкость (`AudioListener.volume`);
- музыка и звуки (через `AudioService`);
- полный экран (только desktop);
- VSync;
- render scale 50–100 % (применяется к URP-ассету; на мобильных по умолчанию 80 %).

## WebGL

Шаблон должен работать и в WebGL:

- сцены грузятся через `SceneManager.LoadSceneAsync`, WebGL это поддерживает;
- UI Toolkit и Input System работают в браузере;
- кнопки «Выйти» автоматически скрываются в WebGL (страница не может закрыть себя);
- `Screen.fullScreen` не трогается в WebGL — полноэкранный режим остаётся за браузером;
- для WebGL уже выбран quality level `Mobile` (`ProjectSettings → Quality`), поэтому
  используются облегчённые настройки URP.

При сборке WebGL:

1. `File → Build Profiles → WebGL → Switch Platform`.
2. Добавь `Bootstrap`, `MainMenu`, `Gameplay` в Build Settings (они уже там).
3. Compression: `Brotli` для itch.io или `Disabled` для локального теста.
4. Если нужен запуск аудио только после клика — это нормальное ограничение браузеров.

## Оптимизация под Android

В `Assets/Settings/Mobile_RPAsset.asset` скрипт настройки выключил:

- HDR;
- MSAA;
- main/additional shadows;
- soft shadows;
- additional lights;
- Global Volume (постобработку);
- render scale оставил 0.8, upscaling — Nearest-Neighbor.

В `QualitySettings` профиль `Mobile` (Android) получил `shadows = Disable`,
`shadowDistance = 0`, `antiAliasing = 0`, `pixelLightCount = 0`.

Если понадобится вернуть тени/постобработку — включай точечно и проверяй
на реальном устройстве через Profiler. Для пиксельной 2D-игры они обычно не нужны.

## Как добавить свой экран

1. Создай `Assets/UI/Screens/MyScreen.uxml` (+ при необходимости `.uss`).
2. Создай класс `MyScreen : UIScreen` по образцу `PauseScreen`.
3. Добавь поле `VisualTreeAsset myScreenTemplate` в `AppUI`, создай экран в
   `Initialize`, добавь `Root` в `appRoot` и метод `ShowMyScreen()`.
4. Если экран нужен в паузе/меню — подпишись на его события в `AppUI` и `AppRoot`.

## Как заменить сцену игры

- Открой `Gameplay.unity` и строй игру там.
- Если сцена называется иначе, поменяй `gameplaySceneName` у `AppRoot`
  и добавь сцену в Build Settings.
- Запуск игры: `AppRoot.Instance.StartGame()`.
- Возврат в меню: `AppRoot.Instance.RequestMainMenu()`.
- Пауза из своего кода: `AppRoot.Instance.Pause()` / `Resume()` / `TogglePause()`.

## Шрифт

`PTMono-Regular.ttf` — основной моноширинный шрифт (детектив/печатная машинка).
`PTSerif-Bold.ttf` — заголовки (классическая детективная обложка).
Оба шрифта распространяются по SIL Open Font License 1.1, тексты лицензий лежат рядом.
Если захочешь другой шрифт — положи TTF в `Assets/UI/Fonts`, замени ссылки в `AppUI`
и в `BestJamTemplateSetup`.

## Тесты

Правила тестирования лежат в `AGENTS.md`: только Unity Editor, без сборок игрока
(билд — крайний случай), много проверок за один запуск, скриншоты и полная тишина.

Один прогон PlayMode-тестов:

```powershell
Unity.exe -batchmode -projectPath <путь_к_проекту> `
  -runTests -testPlatform PlayMode `
  -testResults TestArtifacts/playmode.xml `
  -logFile TestArtifacts/playmode.log
```

Тесты покрывают:

- загрузку Bootstrap → MainMenu;
- шрифты PT Mono/PT Serif и целочисленный масштаб;
- настройки из меню и из паузы;
- Gameplay → пауза (Time.timeScale = 0) → resume → возврат в меню;
- наличие действия `Player/Pause` и его биндов (Esc / gamepad Start);
- клэмпы громкости, render scale и VSync.

Скриншоты складываются в `TestArtifacts/Screenshots/` и не коммитятся.

## Пересоздать сцены/текстуры

Меню `BestJam → Template → Create Scenes and UI`.
Существующие сцены скрипт не перезаписывает.
