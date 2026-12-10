# Промпты: персонажи v2

Общий стиль для всех портретов:

> Cinematic noir character portrait, 35mm film still, muted warm brown and brass palette,
> deep soft shadows, practical lamp light, shallow depth of field, realistic skin texture,
> quiet psychological tension, head-and-shoulders, centered, looking slightly off-camera,
> plain dark brown background, no text, no logo, no watermark, no props in frame.

Технически:

- Формат: квадрат 1024×1024 (или 1536×1536), лицо в верхней трети.
- Фон: тёмно-коричневый/графитовый, без интерьера, чтобы портрет работал в UI.
- Свет: тёплый ключевой сбоку, холодный контровой.
- Одежда: тёмная, без ярких логотипов и мелких принтов.
- Один и тот же персонаж во всех эмоциях: сохранять лицо, причёску, одежду,
  возраст, освещение. Использовать референс первого портрета.
- Эмоции менять только мимикой и посадкой головы, не менять внешность.

Минимум: 2 эмоции на персонажа. Желательно: 3–4.

---

## CH_01 — Глеб Князев / «Глеб Рудин»

**Реальность:** 41 год, младший брат Андрея. Разорённый музыкант, должник,
человек с обаянием и слабостью. Носит мятый тёмный пиджак, рубашку без
галстука, на пальце — старое кольцо. Усталые глаза, трёхдневная щетина.

**Роль в фильме:** обиженный брат, который требует наследство. Играет
театрально, громко, с пафосом.

**Эмоции:**

1. `gleb.neutral` — сдержанная обида, взгляд в сторону.
2. `gleb.angry` — вспышка, сжатые челюсти, подбородок вперёд.
3. `gleb.scared` — страх, глаза расширены, губы сжаты.
4. `gleb.broken` — сломленность, взгляд в пол, руки у лица.

**English prompts:**

- neutral:
  `Cinematic noir portrait of a 41-year-old Eastern European man, disgraced younger brother, tired handsome face, three-day stubble, dark messy hair, rumpled charcoal blazer over a dark shirt, old silver ring, guarded resentful expression, looking slightly away from camera, warm side lamp light, dark brown background, 35mm film still, realistic skin, no text`
- angry:
  `Same man, same wardrobe and lighting, sudden anger, clenched jaw, nostrils flared, eyebrows lowered, chin forward, eyes fixed on camera, tense shoulders, cinematic noir portrait, realistic, no text`
- scared:
  `Same man, same wardrobe, fear, wide eyes, parted lips, sweat on temple, shoulders raised, looking past camera as if hearing something, warm side light, dark background, cinematic, no text`
- broken:
  `Same man, same wardrobe, broken expression, eyes down, hand covering mouth, slumped posture, exhausted, warm lamp light, deep shadow, cinematic noir, no text`

---

## CH_02 — Елена Князева / «Елена Рудина»

**Реальность:** 38 лет, вторая жена Андрея, бывшая актриса. Красивая,
собранная, усталая. Тёмные волосы убраны, тёмно-зелёное платье, тонкие
украшения. Улыбка — инструмент, а не эмоция.

**Роль в фильме:** холодная жена, которая не любит мужа и ждёт развода.
Играет сдержанно, почти без эмоций, чтобы её не заподозрили.

**Эмоции:**

1. `elena.neutral` — вежливая маска, лёгкая улыбка, глаза холодные.
2. `elena.cold` — маска слетает, тяжёлый прямой взгляд, плотно сжатые губы.
3. `elena.shaken` — страх/ярость, слёзы в глазах, но подбородок поднят.
4. `elena.triumphant` — тихое торжество, полуулыбка, взгляд сверху вниз.

**English prompts:**

- neutral:
  `Cinematic noir portrait of a 38-year-old elegant Eastern European woman, former actress, dark hair pulled back, dark green silk dress, small gold earrings, polite social mask, faint smile that does not reach her eyes, looking slightly off-camera, warm practical lamp light, dark brown background, 35mm film still, realistic skin, no text`
- cold:
  `Same woman, same wardrobe and lighting, mask gone, cold direct stare, lips pressed thin, eyebrows slightly raised, controlled anger, cinematic noir, realistic, no text`
- shaken:
  `Same woman, same wardrobe, composure cracking, glassy eyes, one tear, raised chin, trembling jaw, fear mixed with defiance, warm side light, deep shadows, cinematic, no text`
- triumphant:
  `Same woman, same wardrobe, quiet triumph, subtle half-smile, chin lifted, eyes looking down at the viewer, unsettling calm, cinematic noir portrait, no text`

---

## CH_03 — Павел Серов / «Павел Серов»

**Реальность:** 45 лет, продюсер фильма, разорённый партнёр Андрея.
Полноватый, уставший, в мятом костюме, галстук ослаблен. Постоянно
проверяет телефон, потеет, шутит невпопад.

**Роль в фильме:** деловой партнёр, который должен денег. Играет нервного,
суетливого, виноватого.

**Эмоции:**

1. `pavel.neutral` — нервная улыбка, взгляд в сторону.
2. `pavel.panic` — паника, глаза бегают, платок у лба.
3. `pavel.desperate` — мольба/отчаяние, руки раскрыты.
4. `pavel.angry` — злость, впервые искренняя.

**English prompts:**

- neutral:
  `Cinematic noir portrait of a 45-year-old Eastern European man, film producer, heavy build, thinning hair, rumpled dark suit, loosened tie, nervous half-smile, eyes darting to the side, faint sweat on forehead, warm lamp light, dark background, 35mm film still, no text`
- panic:
  `Same man, same wardrobe, panic, wide eyes, hand pressing a handkerchief to his forehead, mouth open, shoulders hunched, looking toward an exit, cinematic noir, realistic, no text`
- desperate:
  `Same man, same wardrobe, desperate pleading, hands open, eyebrows raised, eyes wet, loosened tie, warm side light, deep shadow, cinematic, no text`
- angry:
  `Same man, same wardrobe, genuine anger, flushed face, clenched fists, eyebrows lowered, leaning forward, cinematic noir portrait, no text`

---

## CH_04 — Нина Белова / «Нина Белова»

**Реальность:** 34 года, внебрачная дочь Андрея, домработница. Сдержанная,
аккуратная, с сильными руками и усталыми глазами. Тёмная униформа, фартук,
волосы собраны. Взгляд внимательный, оценивающий.

**Роль в фильме:** идеальная прислуга, которая знает дом и хранит секреты.
Играет ровно, почти без эмоций.

**Эмоции:**

1. `nina.neutral` — формальная вежливость, глаза чуть в сторону.
2. `nina.cold` — холодная ярость, прямой взгляд.
3. `nina.tearful` — слёзы, но лицо остаётся собранным.
4. `nina.scared` — страх, взгляд в сторону двери.

**English prompts:**

- neutral:
  `Cinematic noir portrait of a 34-year-old Eastern European woman, housekeeper, dark hair pulled back, plain dark uniform and apron, strong hands, formal restrained expression, eyes slightly averted, warm lamp light, dark brown background, 35mm film still, realistic skin, no text`
- cold:
  `Same woman, same wardrobe, cold fury, direct stare, lips pressed, chin lowered, quiet threat, cinematic noir portrait, no text`
- tearful:
  `Same woman, same wardrobe, tears on cheeks, face still composed, jaw tight, eyes looking at camera, warm side light, deep shadow, cinematic, no text`
- scared:
  `Same woman, same uniform, fear, eyes fixed on a door off-camera, hand gripping the apron, shoulders tense, dark hallway light, cinematic noir, no text`

---

## CH_05 — Андрей Князев / «Виктор Рудин»

**Реальность:** 64 года, актёр и продюсер, хозяин дома. Харизматичный тиран.
Седые волосы, дорогой тёмный костюм, перстень, трость. Улыбка человека,
который привык, что ему аплодируют.

**Роль в фильме:** Виктор Рудин, хозяин дома. В кадре — властный, усталый,
опасный.

**Эмоции:**

1. `andrei.neutral` — светская улыбка, оценивающий взгляд.
2. `andrei.angry` — холодная ярость, трость в руке.
3. `andrei.smiling` — обаятельный хищник, улыбка.

**English prompts:**

- neutral:
  `Cinematic noir portrait of a 64-year-old Eastern European man, famous actor and patriarch, silver hair, expensive dark suit, gold signet ring, walking cane, polite predatory smile, assessing eyes, warm lamp light, dark study background, 35mm film still, no text`
- angry:
  `Same man, same wardrobe, cold fury, eyes narrowed, hand gripping the cane, jaw set, cinematic noir, no text`
- smiling:
  `Same man, same wardrobe, charming predator smile, relaxed posture, eyes calculating, warm side light, deep shadow, cinematic, no text`

---

## CH_06 — Марк, режиссёр

**Реальность:** 50 лет, режиссёр фильма, автор сценария. Худой, нервный,
в чёрном свитере и с наушниками на шее. Умный, манипулятивный, усталый.

**Эмоции:**

1. `mark.neutral` — раздражение, взгляд на монитор.
2. `mark.angry` — крик, вены на шее.
3. `mark.scared` — страх, бледность, наушники в руке.

**English prompts:**

- neutral:
  `Cinematic noir portrait of a 50-year-old film director, thin, intense, black turtleneck, headphones around his neck, tired irritated expression, looking at an off-screen monitor, warm practical light, dark set background, 35mm film still, no text`
- angry:
  `Same man, same wardrobe, shouting, veins in neck, hand raised, furious, cinematic noir, no text`
- scared:
  `Same man, same wardrobe, pale and frightened, headphones clenched in hand, eyes wide, dark set light, cinematic, no text`

---

## CH_07 — Ассистент

**Реальность:** 28 лет, 1-й ассистент режиссёра. Энергичный, вежливый,
немного комичный. В тёмной одежде, с планшетом и рацией.

**Эмоции:**

1. `assistant.neutral` — дежурная улыбка.
2. `assistant.worried` — тревога, рация в руке.

**English prompts:**

- neutral:
  `Cinematic noir portrait of a 28-year-old film assistant, short hair, dark practical clothes, lanyard and walkie-talkie, polite professional smile, tablet in hand, warm set light, dark background, 35mm film still, no text`
- worried:
  `Same person, same wardrobe, worried expression, walkie-talkie raised, eyes wide, dark set light, cinematic, no text`

---

## CH_08 — Детектив

**Реальность:** 43 года, бывший актёр, теперь детектив. Усталый, внимательный,
в тёмном пальто. Не любит сцены и людей, которые играют.

**Эмоции:**

1. `detective.neutral` — спокойный, тяжёлый взгляд.
2. `detective.thoughtful` — задумчивость, взгляд в сторону.
3. `detective.surprised` — сдержанное удивление.

**English prompts:**

- neutral:
  `Cinematic noir portrait of a 43-year-old detective, former actor, tired intelligent face, dark coat, faint stubble, calm heavy gaze, standing in a dark hallway, warm lamp light, 35mm film still, no text`
- thoughtful:
  `Same man, same wardrobe, thoughtful expression, eyes narrowed, looking off-camera, hand near chin, cinematic noir, no text`
- surprised:
  `Same man, same wardrobe, restrained surprise, eyebrows slightly raised, lips parted, dark set light, cinematic, no text`

---

## Тело / жертва

Отдельный портрет не нужен. Для улики CL_02 использовать кадр тела в подсобке
(см. `Prompts_Clues.md`), без графической крови и без лица крупным планом.
