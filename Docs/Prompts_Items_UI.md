# Промпты: предметы и UI v2

## 1. Иконки UI

Стиль:

> Minimal cinematic brass line icon, 1.5–2 px stroke, warm brass color
> (#C9A45C), transparent background, centered, 128×128, slightly worn,
> no text, no fill, no shadow, consistent set.

Набор:

1. `UI_JOURNAL` — закрытая книга с закладкой.
2. `UI_INSPECT` — лупа.
3. `UI_PEOPLE` — силуэт человека.
4. `UI_PAUSE` — две вертикальные полосы.
5. `UI_VERDICT` — судейский молоток или печать.
6. `UI_CLUE` — лупа над листом.
7. `UI_CLOSE` — крестик.
8. `UI_SOUND` — динамик.
9. `UI_SETTINGS` — шестерёнка.
10. `UI_SCRIPT` — страница с загнутым углом.

English prompt (общий):

`Minimal cinematic brass line icon set, warm brass strokes, transparent background, 128x128 each, consistent stroke width, worn metal texture, no text, no fill, no shadow, UI icons for a detective visual novel`

---

## 2. UI-текстуры

- `UI_PAPER` — старая бумага, лёгкие пятна, без текста.
- `UI_BRASS` — латунная пластина с царапинами.
- `UI_WOOD` — тёмное дерево.
- `UI_SLATE` — поверхность хлопушки.
- `UI_VIGNETTE` — мягкая тёмная виньетка для оверлеев.

Prompts:

`Seamless old cream paper texture with faint stains and fibers, no text, top-down, soft light, 1024x1024`

`Seamless dark walnut wood texture, subtle grain, warm brown, no text, top-down, 1024x1024`

`Seamless worn brass metal texture with fine scratches and patina, warm gold, no text, 1024x1024`

---

## 3. Хлопушка

`Film clapperboard, dark wood and brass hinges, Cyrillic film title "ПОСЛЕДНИЙ ГОСТЬ", scene number "12", take "3", director "МАРК", warm set light, cinematic close-up, square, realistic, no logos`

Если генератор не выдаёт кириллицу — сделать без текста, текст наложить в UI.

---

## 4. Обложка для itch.io

Размер: 630×500 (минимум), лучше 1260×1000.

`Cinematic noir key art for a detective visual novel, an old Russian country house at night, warm lit windows, a lone detective in a dark coat seen from behind, four suspect silhouettes in the lit doorway, a film clapperboard on the ground, rain, brass and deep brown palette, moody, no text, no logos`

---

## 5. Capsule / баннер

1920×1080:

`Cinematic noir banner, old country house interior, film set lights, a heavy wooden desk with a teacup, a bronze horse statue, scattered script pages, warm brass light, deep shadows, space for title on the left, no text, no logos`

---

## 6. Главное меню

Использовать BG_01 (дом снаружи). Если нужен отдельный кадр:

`Cinematic noir main menu background, old Russian country house at night after rain, warm windows, wet gravel, bare trees, low fog, deep blue sky, subtle film grain, 16:9, no people, no text`

---

## 7. Иконки эмоций (опционально)

Если появятся эмоции в UI, использовать маленькие пиктограммы:

- спокойствие — горизонтальная черта;
- напряжение — две короткие диагонали;
- страх — треугольник;
- гнев — молния.

Стиль тот же, латунь, 64×64.
