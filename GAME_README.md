# «Последний гость» — игровая часть

Короткая детективная новелла по дизайн-документу. Реализованы локации, осмотр
предметов, улики, допросы, журнал, противоречия, обвинение и две концовки.

## Запуск

1. Открой `Assets/Scenes/Bootstrap.unity`.
2. Play → «Играть».

Управление:

- верхняя панель — переходы между локациями;
- «Осмотреть» — интерактивные точки;
- «Персонажи» — допрос;
- «Журнал» — улики, показания, противоречия, подозреваемые;
- «II» — пауза;
- «Вынести вердикт» — после тела, четырёх допросов и четырёх ключевых улик.

## Структура ассетов

```
Assets/Game/
  Art/
    Backgrounds/   BG_01_exterior.jpeg ... BG_06_B_storage_body.jpeg
    Characters/    CH_01_gleb_neutral.png ... CH_07_director_neutral.png
    Clues/         CL_01_blood_trace.jpeg ... CL_12_mannequin.png
    Source/        исходные JPEG (не используются в игре напрямую)
  Audio/
    Music/         MUS_01 ... MUS_06
    Ambience/      AMB_01 ... AMB_07
    Sfx/           SFX_01 ... SFX_23 (кроме отсутствующих SFX_19/20)
    Voice/         VO_01 ... VO_03
  Resources/
    GameAssets.asset
    GameAudioLibrary.asset
```

Все ссылки уже расставлены. При замене файла сохраняй имя и ID — Unity
подхватит новый спрайт/клип автоматически.

### Фоны

| ID | Файл |
|---|---|
| BG_01 | `BG_01_exterior.jpeg` |
| BG_02 | `BG_02_hall.jpeg` |
| BG_03 | `BG_03_study.jpeg` |
| BG_03_R | `BG_03_R_set.jpeg` |
| BG_04 | `BG_04_living.jpeg` |
| BG_05 | `BG_05_kitchen.jpeg` |
| BG_06_A | `BG_06_A_storage.jpeg` |
| BG_06_B | `BG_06_B_storage_body.jpeg` |

### Персонажи

Портреты обрезаны в единые квадратные кропы по лицу (512×512) и используются
как фото в диалоговом окне и списке персонажей.

`CH_01_gleb_neutral`, `CH_02_elena_neutral`, `CH_03_pavel_neutral`,
`CH_04_nina_neutral`, `CH_07_director_neutral`.

### Улики

`CL_01` кровь, `CL_02` тело, `CL_03` чашка, `CL_04` пустое место, `CL_05`
записка, `CL_06` финансы, `CL_07` камеры, `CL_08` ключи, `CL_09` статуэтка,
`CL_10` телефон (иконка-плейсхолдер), `CL_11` расписка, `CL_12` чехол.

### Звук

`MUS_01–06`, `AMB_01–07`, `SFX_01–18/21–23`, `VO_01–03` разложены по папкам и
привязаны к `GameAudioLibrary.asset`. SFX_19/20 заменены остановкой музыки и
голосом режиссёра `VO_02`.

## Где править логику и текст

- `Assets/Scripts/Game/GameContent.cs` — все тексты, локации, улики, темы
  допросов, ответы на улики, противоречия и концовки.
- `Assets/Scripts/Game/GameSession.cs` — поток игры, аудио-события, допросы,
  журнал, обвинение.
- `Assets/Scripts/Game/GameScreen.cs` — UI игры.
- `Assets/UI/Screens/Game.uxml` / `Game.uss` — разметка и стили.

ID улик соответствуют дизайн-документу v1.1: `CL_01` кровь, `CL_02` тело,
`CL_03` чашка, `CL_04` пустое место, `CL_05` записка, `CL_06` финансы,
`CL_07` камеры, `CL_08` ключи, `CL_09` статуэтка, `CL_10` телефон,
`CL_11` расписка, `CL_12` чехол.

## Перегенерация

Меню `BestJam → Template → Create Scenes and UI`:
- обновляет 9-slice текстуры;
- пересобирает прозрачные портреты и кропы улик;
- заполняет `GameAssets` и `GameAudioLibrary`;
- пересобирает сцены и ссылки в `Bootstrap`.

## Тесты

11 PlayMode-тестов, один прогон:

```powershell
Unity.exe -batchmode -projectPath <project> `
  -runTests -testPlatform PlayMode `
  -testResults TestArtifacts/playmode.xml `
  -logFile TestArtifacts/playmode.log
```

Покрыты меню, настройки, пауза, вступление, обнаружение тела, диалоговые темы,
журнал, обвинение, обе концовки, наличие всех фонов/портретов/обязательных улик
и всех аудиоклипов. Скриншоты: `TestArtifacts/Screenshots/` (git-ignored).
