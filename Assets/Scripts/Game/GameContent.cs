using System;

namespace BestJam.Game
{
    /// <summary>
    /// All game text lives here, separate from the runtime logic.
    /// IDs match the design document.
    /// </summary>
    public static class GameContent
    {
        public static readonly string[] MainTopicIds = { "relationship", "alibi", "last" };

        public static readonly CharacterDefinition[] Characters =
        {
            new CharacterDefinition
            {
                Id = "gleb",
                Name = "Глеб Рудин",
                Role = "Брат Виктора",
                Motive = "Наследство",
                Alibi = "Библиотека",
                Testimony = "Ссора из-за наследства. Ушёл в библиотеку.",
                InitialLine = "Да, мы с Виктором поругались. И что? Вы думаете, каждый, кто с кем-то поссорился, сразу убийца?",
                RelatedClueIds = new string[0]
            },
            new CharacterDefinition
            {
                Id = "elena",
                Name = "Елена Рудина",
                Role = "Жена Виктора",
                Motive = "Развод",
                Alibi = "Зимний сад",
                Testimony = "С Виктором почти не разговаривала. Ушла в зимний сад.",
                InitialLine = "Виктор был не самым приятным человеком. Но это не значит, что я хотела его смерти.",
                RelatedClueIds = new[] { "CL_10" }
            },
            new CharacterDefinition
            {
                Id = "pavel",
                Name = "Павел Серов",
                Role = "Деловой партнёр",
                Motive = "Долг",
                Alibi = "Ушёл до 20:30",
                Testimony = "Пил чай в кабинете, обсуждал деньги. Ушёл до половины девятого.",
                InitialLine = "Я был у него, да. Но это было задолго до того, как всё произошло. Мы обсуждали деньги.",
                RelatedClueIds = new[] { "CL_03", "CL_11" }
            },
            new CharacterDefinition
            {
                Id = "nina",
                Name = "Нина Белова",
                Role = "Домработница",
                Motive = "Финансовые махинации",
                Alibi = "Кухня",
                Testimony = "Говорит, что не брала ключ и не входила в кабинет. Упоминает перебои с электричеством.",
                InitialLine = "Господин Виктор был очень занят в последние дни. Я старалась не беспокоить его без необходимости.",
                RelatedClueIds = new[] { "CL_01", "CL_02", "CL_05", "CL_06", "CL_07", "CL_08", "CL_09" }
            }
        };

        public static readonly CharacterTopic[] GlebTopics =
        {
            new CharacterTopic
            {
                Id = "relationship",
                Label = "Отношения с Виктором",
                Speaker = "Глеб",
                Lines = new[]
                {
                    "Он всегда считал, что может распоряжаться моей жизнью.",
                    "Деньги, наследство, советы — всё должно было быть по его правилам.",
                    "Я годами ждал, когда он наконец перестанет решать за меня.",
                    "Но я хотел не его смерти. Я хотел, чтобы он просто замолчал."
                }
            },
            new CharacterTopic
            {
                Id = "alibi",
                Label = "Где вы были вечером?",
                Speaker = "Глеб",
                Lines = new[]
                {
                    "Я был в библиотеке. После разговора с ним мне не хотелось никого видеть.",
                    "Сел в кресло, не включал свет. Просто слушал, как дом скрипит.",
                    "Никто не заходил. И я никуда не выходил."
                }
            },
            new CharacterTopic
            {
                Id = "last",
                Label = "Последняя встреча с Виктором",
                Speaker = "Глеб",
                Lines = new[]
                {
                    "Последний раз — в кабинете. Мы поругались из-за наследства.",
                    "Он сказал, что я ничего не получу. Что я не заслужил.",
                    "Я хлопнул дверью и ушёл. Это всё. Живым я его больше не видел."
                }
            },
            new CharacterTopic
            {
                Id = "library",
                Label = "Что вы делали в библиотеке?",
                Speaker = "Глеб",
                UnlockFrom = new[] { "elena:alibi", "nina:alibi" },
                Lines = new[]
                {
                    "Читал. Или делал вид, что читал. Свет не включал, чтобы не привлекать внимания.",
                    "В детстве мы с Виктором прятались там от отца. Смешно, да? Взрослые возвращаются в те же углы.",
                    "Я слышал шаги наверху. Один раз. Потом всё стихло.",
                    "В коридоре мигнула камера. Я подумал, что дом следит за мной."
                }
            },
            new CharacterTopic
            {
                Id = "inheritance",
                Label = "Наследство",
                Speaker = "Глеб",
                UnlockFrom = new[] { "elena:marriage", "nina:relationship" },
                Lines = new[]
                {
                    "Отец оставил всё Виктору. Мне — старую библиотеку и долги.",
                    "Виктор обещал пересмотреть завещание. Каждый год обещал.",
                    "Я не убил бы его из-за денег. Я бы просто ждал, пока он умрёт сам.",
                    "Павел должен Виктору. Больше, чем может вернуть."
                }
            }
        };

        public static readonly CharacterTopic[] ElenaTopics =
        {
            new CharacterTopic
            {
                Id = "relationship",
                Label = "Отношения с Виктором",
                Speaker = "Елена",
                Lines = new[]
                {
                    "Последнее время мы почти не разговаривали. Каждый жил своей жизнью.",
                    "Виктор был занят бумагами и своими людьми. Я была занята собой.",
                    "Наверное, со стороны это выглядит холодно. Но брак давно стал привычкой."
                }
            },
            new CharacterTopic
            {
                Id = "alibi",
                Label = "Где вы были вечером?",
                Speaker = "Елена",
                Lines = new[]
                {
                    "После разговора я ушла в зимний сад. Мне нужно было побыть одной.",
                    "Там прохладно и тихо. Я стояла у окна и думала, стоит ли мне вообще оставаться в этом доме.",
                    "Я вернулась, когда услышала голоса. И тогда всё уже было... так, как вы видите."
                }
            },
            new CharacterTopic
            {
                Id = "last",
                Label = "Последняя встреча с Виктором",
                Speaker = "Елена",
                Lines = new[]
                {
                    "Перед ужином. Мы сказали друг другу пару слов — и всё.",
                    "Он спросил, где я была. Я ответила, что это его не касается.",
                    "Возможно, я была слишком резка. Но он давно перестал быть мне близким."
                }
            },
            new CharacterTopic
            {
                Id = "marriage",
                Label = "Ваш брак",
                Speaker = "Елена",
                UnlockFrom = new[] { "nina:relationship", "gleb:relationship" },
                Lines = new[]
                {
                    "Мы поженились, потому что так было удобно. Его бизнес, мой статус...",
                    "Последние два года мы спали в разных комнатах. Это не секрет для прислуги.",
                    "Я не ревновала. Я просто устала быть частью его дома.",
                    "Глеб ждал, что Виктор перепишет завещание. Он говорил об этом слишком часто."
                }
            },
            new CharacterTopic
            {
                Id = "phone",
                Label = "Телефон",
                Speaker = "Елена",
                UnlockFrom = new[] { "pavel:tea", "gleb:last" },
                Lines = new[]
                {
                    "Мой телефон? Он всё время был со мной. Я не люблю, когда его трогают.",
                    "Там личные сообщения. Если вы читали — вы уже знаете больше, чем следует.",
                    "Я писала не любовнику. Я писала адвокату. Хотела развод."
                }
            }
        };

        public static readonly CharacterTopic[] PavelTopics =
        {
            new CharacterTopic
            {
                Id = "relationship",
                Label = "Отношения с Виктором",
                Speaker = "Павел",
                Lines = new[]
                {
                    "Мы работали вместе. Иногда возникали разногласия, ничего необычного.",
                    "Виктор любил нажимать. Я старался не спорить при людях.",
                    "В тот вечер мы говорили о деньгах. Это был не первый такой разговор."
                }
            },
            new CharacterTopic
            {
                Id = "alibi",
                Label = "Где вы были вечером?",
                Speaker = "Павел",
                Lines = new[]
                {
                    "Я ушёл до половины девятого. После этого в кабинет не возвращался.",
                    "Вышел через прихожую, попрощался с Ниной. Она может подтвердить.",
                    "Домой ехал медленно. Голова была занята совсем другим.",
                    "Когда я уходил, Нина шла к кабинету с ключом. Я не придал этому значения."
                }
            },
            new CharacterTopic
            {
                Id = "last",
                Label = "Последняя встреча с Виктором",
                Speaker = "Павел",
                Lines = new[]
                {
                    "Я был у него около восьми. Мы обсуждали деньги. Потом я ушёл.",
                    "Он был недоволен. Сказал, что я тяну слишком долго.",
                    "Я обещал вернуть. Он не поверил. Наверное, правильно не поверил."
                }
            },
            new CharacterTopic
            {
                Id = "debt",
                Label = "Долг",
                Speaker = "Павел",
                UnlockFrom = new[] { "gleb:inheritance", "elena:last" },
                Lines = new[]
                {
                    "Да, я должен. Больше, чем хотелось бы.",
                    "Виктор знал. Он любил напоминать об этом при людях.",
                    "Я приносил деньги. Он брал. Но не говорил, сколько осталось."
                }
            },
            new CharacterTopic
            {
                Id = "tea",
                Label = "Чай в кабинете",
                Speaker = "Павел",
                UnlockFrom = new[] { "nina:last" },
                Lines = new[]
                {
                    "Он предложил чай. Я согласился, чтобы не выглядеть врагом.",
                    "Чашка стояла на столе, когда я уходил. Я не пил до дна.",
                    "Если на ней мои отпечатки — это ничего не значит. Я был там до убийства.",
                    "Елена всё время смотрела в телефон, пока мы говорили."
                }
            }
        };

        public static readonly CharacterTopic[] NinaTopics =
        {
            new CharacterTopic
            {
                Id = "relationship",
                Label = "Отношения с Виктором",
                Speaker = "Нина",
                Lines = new[]
                {
                    "Я работала в доме не первый год. Старалась не мешать хозяину.",
                    "Господин Виктор был требовательным, но не жестоким.",
                    "Я знала, где что лежит. Это часть моей работы.",
                    "Я пришла в этот дом после того, как мой муж ушёл. Здесь я хотя бы знала, что делать.",
                    "Госпожа Елена в последнее время ночевала в зимнем саду."
                }
            },
            new CharacterTopic
            {
                Id = "alibi",
                Label = "Где вы были вечером?",
                Speaker = "Нина",
                Lines = new[]
                {
                    "Около половины восьмого. После этого я находилась на кухне.",
                    "Готовила чай, разбирала полотенца. Обычные дела.",
                    "Наверх я не поднималась. И в кабинет не заходила.",
                    "Но наверху кто-то ходил. Я решила, что это хозяин."
                }
            },
            new CharacterTopic
            {
                Id = "last",
                Label = "Последняя встреча с Виктором",
                Speaker = "Нина",
                Lines = new[]
                {
                    "Последний раз видела его в кабинете. Он был занят.",
                    "Попросила разрешения войти, но он сказал, что позже.",
                    "Больше я его живым не видела.",
                    "Я принесла чай хозяину и Павлу. Чашка Павла осталась на столе."
                }
            },
            new CharacterTopic
            {
                Id = "keys",
                Label = "Ключ от кабинета",
                Speaker = "Нина",
                UnlockFrom = new[] { "pavel:last" },
                Lines = new[]
                {
                    "Ключ от кабинета весь вечер был у хозяина. Я не брала его.",
                    "У меня есть ключи от кухни и хозяйственной зоны. Не от кабинета.",
                    "Если кто-то и входил, то не с моим ключом."
                }
            },
            new CharacterTopic
            {
                Id = "cameras",
                Label = "Камеры в доме",
                Speaker = "Нина",
                UnlockFrom = new[] { "gleb:library", "pavel:alibi" },
                Lines = new[]
                {
                    "В доме иногда бывают перебои с электричеством.",
                    "Возможно, поэтому запись прервалась.",
                    "Я не разбираюсь в камерах. Это не моя работа."
                }
            }
        };

        public static readonly EvidenceResponse[] EvidenceResponses =
        {
            Response("gleb", "CL_01", "Глеб", "Кровь? У служебной двери? Я туда не подходил."),
            Response("gleb", "CL_02", "Глеб", "Это... это слишком далеко зашло. Я не хочу на это смотреть."),
            Response("gleb", "CL_03", "Глеб", "Чашка? Павел вечно оставлял её где попало."),
            Response("gleb", "CL_04", "Глеб", "Здесь что-то стояло. Виктор не любил пустые места на столе."),
            Response("gleb", "CL_05", "Глеб", "Записка? Он и мне писал — коротко и по делу."),
            Response("gleb", "CL_06", "Глеб", "Счета? Это не мои бумаги."),
            Response("gleb", "CL_07", "Глеб", "Камеры? В доме нет... — он осекается. — Откуда вы это взяли?"),
            Response("gleb", "CL_08", "Глеб", "Ключ? Я не брал ключ от его кабинета."),
            Response("gleb", "CL_09", "Глеб", "Статуэтка. Она всегда стояла у него на столе. Всегда."),
            Response("gleb", "CL_10", "Глеб", "Телефон Елены? Я не читаю чужие сообщения."),
            Response("gleb", "CL_11", "Глеб", "Долг Павла? Он вечно путался в деньгах."),
            Response("gleb", "CL_12", "Глеб", "Чехол? Я туда не заглядывал."),

            Response("elena", "CL_01", "Елена", "Кровь... Боже. Я думала, это просто ссора."),
            Response("elena", "CL_02", "Елена", "Не показывайте мне это. Пожалуйста."),
            Response("elena", "CL_03", "Елена", "Виктор пил чай вечерами. Это ничего не значит."),
            Response("elena", "CL_04", "Елена", "На этом месте стояла лошадь. Он её очень любил."),
            Response("elena", "CL_05", "Елена", "Записка Нине? Он писал ей чаще, чем мне."),
            Response("elena", "CL_06", "Елена", "Финансы? Я никогда не занималась его счетами."),
            Response("elena", "CL_07", "Елена", "Камеры? В этом доме?.. Я не знала."),
            Response("elena", "CL_08", "Елена", "Ключ от кабинета. Кто-то входил без нас."),
            Response("elena", "CL_09", "Елена", "Эта статуэтка... Её могли взять только свои."),
            Response("elena", "CL_10", "Елена", "Это моё личное. Вы не должны были это читать."),
            Response("elena", "CL_11", "Елена", "Павел должен ему? Это его проблемы."),
            Response("elena", "CL_12", "Елена", "Чехол в подсобке? Я туда не заходила."),

            Response("pavel", "CL_01", "Павел", "Кровь? Господи. Я... я не видел."),
            Response("pavel", "CL_02", "Павел", "Я не могу на это смотреть. Это же... человек."),
            Response("pavel", "CL_03", "Павел", "Да, чашка моя. Я пил чай. Это не преступление."),
            Response("pavel", "CL_04", "Павел", "Пустое место? Не знаю, что там было."),
            Response("pavel", "CL_05", "Павел", "Записка? Виктор всегда писал коротко."),
            Response("pavel", "CL_06", "Павел", "Это не мои счета. Я не бухгалтер."),
            Response("pavel", "CL_07", "Павел", "Камеры? Я не знал, что они работают. — Он нервно сглатывает."),
            Response("pavel", "CL_08", "Павел", "Ключ? Мне не нужен был его кабинет."),
            Response("pavel", "CL_09", "Павел", "Статуэтка? Я её не трогал."),
            Response("pavel", "CL_10", "Павел", "Телефон Елены? Я не имею к этому отношения."),
            Response("pavel", "CL_11", "Павел", "Расписка... Это старая история. Я собирался вернуть."),
            Response("pavel", "CL_12", "Павел", "Что под чехлом? Я не смотрел. Честно."),

            Response("nina", "CL_01", "Нина", "Кровь? Я не видела. Я была на кухне."),
            Response("nina", "CL_02", "Нина", "Он... он не должен был здесь оказаться. — Она замолкает."),
            Response("nina", "CL_03", "Нина", "Чашка Павла. Он часто пил в кабинете."),
            Response("nina", "CL_04", "Нина", "Здесь стояла статуэтка. Хозяин любил её."),
            Response("nina", "CL_05", "Нина", "Записка мне? Он просил документы. Я не успела."),
            Response("nina", "CL_06", "Нина", "Это обычные счета. Я не понимаю, что вы ищете."),
            Response("nina", "CL_07", "Нина", "Перебои с электричеством. Я же говорила."),
            Response("nina", "CL_08", "Нина", "Ключ... возможно, я брала его раньше. Но не входила."),
            Response("nina", "CL_09", "Нина", "Я не трогала статуэтку. — Её голос чуть дрогнул."),
            Response("nina", "CL_10", "Нина", "Телефон Елены? Это не моё."),
            Response("nina", "CL_11", "Нина", "Долг Павла? Я не знала."),
            Response("nina", "CL_12", "Нина", "Не трогайте чехол. Там... ничего важного. — Она слишком быстро это сказала.")
        };

        public static readonly ClueDefinition[] Clues =
        {
            Clue("CL_01", "След крови у служебной двери", "Тонкий тёмно-красный след у порога. Ведёт в подсобку.", "office", true),
            Clue("CL_02", "Тело в подсобке", "Мужчина за вешалами. Пульса нет. Травма в затылочной области.", "storage", true),
            Clue("CL_03", "Чашка чая", "На чашке отпечатки Павла. Признаков отравления нет.", "office", true),
            Clue("CL_04", "Пустое место на столе", "Чистый участок на пыльной столешнице. Здесь стоял тяжёлый предмет.", "office", true),
            Clue("CL_05", "Записка Виктора", "«Нина. К 21:00 принеси оригиналы счетов. Я проверил суммы. Нам нужно поговорить. Без отговорок».", "office", true),
            Clue("CL_06", "Финансовые документы", "Повторные платежи, несовпадение сумм, инициалы «Н. Б.».", "office", true),
            Clue("CL_07", "Журнал видеонаблюдения", "Камера коридора отключена вручную с 20:49 до 21:06. Остальные камеры работали.", "hallway", true),
            Clue("CL_08", "Журнал ключей", "Ключ от кабинета выдан Н. Б. в 20:47 и возвращён в 21:08.", "hallway", true),
            Clue("CL_09", "Бронзовая статуэтка", "Статуэтка в форме лошади. На основании следы очистки, в углублении — кровь.", "kitchen", true),
            Clue("CL_10", "Телефон Елены", "«Ты обещал всё исправить. Я больше не собираюсь ждать».", "living", false),
            Clue("CL_11", "Долговая расписка Павла", "Крупная сумма, которую Павел должен вернуть Виктору.", "living", false),
            Clue("CL_12", "Крупный предмет под чехлом", "Плотный чехол в глубине подсобки. Форму разобрать не удалось.", "storage", false)
        };

        public static readonly LocationDefinition[] Locations =
        {
            new LocationDefinition
            {
                Id = "yard",
                Title = "Загородный дом",
                Subtitle = "Адрес из записки",
                BackgroundId = "BG_01",
                CharacterIds = new string[0],
                Hotspots = new HotspotDefinition[0]
            },
            new LocationDefinition
            {
                Id = "hallway",
                Title = "Прихожая",
                Subtitle = "Вход, ключи, служебная зона",
                BackgroundId = "BG_02",
                CharacterIds = new string[0],
                Hotspots = new[]
                {
                    Hotspot("hall_keys", "Журнал ключей", "CL_08", null, "Вы", "Ключ от кабинета выдан Н. Б. в 20:47. Возвращён в 21:08.").WithSfx("SFX_12"),
                    Hotspot("hall_camera", "Журнал видеонаблюдения", "CL_07", null, "Вы", "Камера коридора отключена вручную с 20:49 до 21:06. Остальные работали.").WithSfx("SFX_13")
                }
            },
            new LocationDefinition
            {
                Id = "office",
                Title = "Кабинет Виктора",
                Subtitle = "Стол, бумаги, служебная дверь",
                BackgroundId = "BG_03",
                CharacterIds = new string[0],
                Hotspots = new[]
                {
                    Hotspot("office_cup", "Чашка на столе", "CL_03", null, "Вы", "На чашке — отпечатки Павла. Следов отравления нет.").WithSfx("SFX_10"),
                    Hotspot("office_desk", "Пустое место на столе", "CL_04", null, "Вы", "На пыльной поверхности — чистый прямоугольник. Здесь стоял тяжёлый предмет.").WithSfx("SFX_08"),
                    Hotspot("office_note", "Бумаги на столе", "CL_05", null, "Вы", "Под бумагами — записка Нине. Почерк Виктора.").WithSfx("SFX_08"),
                    Hotspot("office_finances", "Шкаф с документами", "CL_06", null, "Вы", "Повторные платежи. Несовпадение сумм. Инициалы «Н. Б.».").WithSfx("SFX_11"),
                    Hotspot("office_blood", "След крови у двери", "CL_01", null, "Вы", "Тонкий след крови тянется к служебной двери.").WithSfx("SFX_17"),
                    Hotspot("office_door", "Служебная дверь", null, "storage", "Вы", "Вы открываете дверь в подсобку.")
                }
            },
            new LocationDefinition
            {
                Id = "living",
                Title = "Гостиная",
                Subtitle = "Глеб, Елена, Павел",
                BackgroundId = "BG_04",
                CharacterIds = new[] { "gleb", "elena", "pavel" },
                Hotspots = new[]
                {
                    Hotspot("living_phone", "Телефон Елены", "CL_10", null, "Вы", "Сообщение: «Ты обещал всё исправить. Я больше не собираюсь ждать».").WithSfx("SFX_14"),
                    Hotspot("living_debt", "Бумаги на столике", "CL_11", null, "Вы", "Долговая расписка Павла на крупную сумму.").WithSfx("SFX_08")
                }
            },
            new LocationDefinition
            {
                Id = "kitchen",
                Title = "Кухня и хозяйственный коридор",
                Subtitle = "Нина, хозяйственный шкаф",
                BackgroundId = "BG_05",
                CharacterIds = new[] { "nina" },
                Hotspots = new[]
                {
                    Hotspot("kitchen_cupboard", "Хозяйственный шкаф", "CL_09", null, "Вы", "Под бельём — бронзовая статуэтка в форме лошади. На основании следы очистки и кровь.").WithSfx("SFX_15")
                }
            },
            new LocationDefinition
            {
                Id = "storage",
                Title = "Подсобка",
                Subtitle = "Закрытая комната за служебной дверью",
                BackgroundId = "BG_06_A",
                BackgroundIdAfterBodyFound = "BG_06_B",
                CharacterIds = new string[0],
                Hotspots = new[]
                {
                    Hotspot("storage_hangers", "Передвижные вешала", null, null, "Вы", "Вы отодвигаете чехлы. За вешалами кто-то лежит.").WithBodyReveal().WithSfx("SFX_06"),
                    Hotspot("storage_body", "Тело за вешалами", "CL_02", null, "Вы", "Мужчина лежит на полу. Пульса нет. Травма в затылочной области.").WithBodyRequired().WithSfx("SFX_07"),
                    Hotspot("storage_mannequin", "Чехол в глубине", "CL_12", null, "Вы", "Плотный чехол. Под ним угадывается крупный предмет. Сдвигать чехол вы не стали.").WithSfx("SFX_08")
                }
            },
            new LocationDefinition
            {
                Id = "set",
                Title = "Съёмочная площадка",
                Subtitle = "Только финал",
                BackgroundId = "BG_03_R",
                CharacterIds = new string[0],
                Hotspots = new HotspotDefinition[0]
            }
        };

        public static readonly ContradictionDefinition[] Contradictions =
        {
            new ContradictionDefinition
            {
                Id = "key",
                Title = "Ключ от кабинета",
                Claim = "Нина: «Ключ весь вечер был у хозяина. Я его не брала».",
                Fact = "Журнал ключей: выдача Н. Б. в 20:47, возврат в 21:08.",
                RequiresClueId = "CL_08",
                RequiresCharacterId = "nina",
                RequiresTopicId = "keys"
            },
            new ContradictionDefinition
            {
                Id = "camera",
                Title = "Камера",
                Claim = "Нина: «Возможно, перебои с электричеством».",
                Fact = "Отключена только камера коридора. Вручную. С 20:49 до 21:06.",
                RequiresClueId = "CL_07",
                RequiresCharacterId = "nina",
                RequiresTopicId = "cameras"
            },
            new ContradictionDefinition
            {
                Id = "alibi",
                Title = "Алиби",
                Claim = "Нина: «После половины восьмого была на кухне».",
                Fact = "Выдача ключа и отключение камеры совпадают со временем убийства.",
                RequiresClueId = "CL_08",
                RequiresSecondClueId = "CL_07",
                RequiresCharacterId = "nina",
                RequiresTopicId = "last"
            }
        };

        public const string CaseIntroTitle = "ПОСЛЕДНИЙ ГОСТЬ";
        public const string CaseIntroBody =
            "Ночной вызов — не лучший способ закончить вечер. Но я привык.\n\n" +
            "Адрес из записки: загородный дом на окраине. Семнадцать... или всё-таки семьдесят один? " +
            "Я проверяю номер ещё раз. Всё сходится. Почему тогда такое чувство, что я здесь лишний?\n\n" +
            "Дверь не заперта. Хозяин либо ждёт гостей, либо уже не может её закрыть.";

        public static readonly DialogueLine[] IntroLines =
        {
            new DialogueLine("Вы", "Дождь кончился, но асфальт ещё блестит. Я выключаю фары и ещё минуту сижу в машине."),
            new DialogueLine("Вы", "Мне сорок три. Я до сих пор не научился спать по ночам и всё ещё верю, что успею до того, как станет поздно."),
            new DialogueLine("Вы", "В бардачке — старый жетон и половина бутерброда. Ужин опять не задался."),
            new DialogueLine("Вы", "Ладно. Дом ждёт. А я всегда захожу первым.")
        };

        public static readonly DialogueLine[] AssistantLines =
        {
            new DialogueLine("Ассистент", "Добрый вечер. Хозяин в кабинете. Он просил не задерживаться."),
            new DialogueLine("Детектив", "Я по делу. Насколько всё серьёзно?"),
            new DialogueLine("Ассистент", "Не знаю. Он не выходил уже больше часа.", null, "neutral")
        };

        public static readonly DialogueLine[] OfficeArrivalLines =
        {
            new DialogueLine("Вы", "В кабинете пахнет чаем и старой бумагой. Так пахнут дома, где слишком долго молчали."),
            new DialogueLine("Вы", "Настольная лампа горит. Кресло отодвинуто, будто хозяин встал на полуслове."),
            new DialogueLine("Вы", "Я касаюсь стола — тепло. Здесь кто-то был совсем недавно."),
            new DialogueLine("Вы", "У служебной двери — тонкий след крови. Вот и первая ниточка.")
        };

        public static readonly DialogueLine[] DiscoveryLines =
        {
            new DialogueLine("Вы", "Я открываю служебную дверь. Внутри тесно и пахнет пылью."),
            new DialogueLine("Вы", "Передвижные вешала с чехлами. За ними — тишина."),
            new DialogueLine("Вы", "Я отодвигаю чехлы. На полу лежит мужчина."),
            new DialogueLine("Вы", "Пульса нет. Затылок... удар был сильный."),
            new DialogueLine("Вы", "Он не должен был здесь оказаться. И я точно не должен был найти его первым.")
        };

        public static string ThoughtForLocation(string locationId)
        {
            switch (locationId)
            {
                case "hallway": return "Пахнет старым деревом и чужим домом. Я здесь не гость.";
                case "office": return "Кабинет хозяина. Слишком много бумаг и слишком мало ответов.";
                case "living": return "Трое людей, которые слишком старательно делают вид, что ничего не случилось.";
                case "kitchen": return "Кухня. Здесь всегда пахнет чужими тайнами.";
                case "storage": return "Подсобка. Место, куда не ходят гости.";
                default: return null;
            }
        }

        public static readonly DialogueLine[] EndingCorrectLines =
        {
            new DialogueLine("Детектив", "Нина. Виктор нашёл махинации со счетами и назначил вам встречу."),
            new DialogueLine("Детектив", "В 20:47 вы взяли ключ. В 20:49 камера коридора уже была отключена вручную."),
            new DialogueLine("Детектив", "Статуэтка исчезла со стола и нашлась в хозяйственном шкафу. Ваше алиби не сходится."),
            new DialogueLine("Нина", "Я... я не хотела. Он собирался всё рассказать.", "nina", "scared"),
            new DialogueLine("ГОЛОС", "СТОП! СТОП-СТОП-СТОП! ВОТ ЭТО БЫЛО ХОРОШО!"),
            new DialogueLine("Режиссёр", "Это было мощно. Просто мощно.", "director", "smiling"),
            new DialogueLine("Детектив", "Не подходите к телу. Это Андрей Князев. Он мёртв. Это не манекен."),
            new DialogueLine("Режиссёр", "Подождите... Андрей должен был уехать. Манекен должен был оставаться под чехлом...", "director", "serious"),
            new DialogueLine("Нина", "Но я же заперла эту дверь...", "nina", "confused"),
            new DialogueLine("Детектив", "Какую дверь?")
        };

        public static readonly string CorrectEndingPostscript =
            "После прибытия полиции смерть Андрея Князева была признана настоящим убийством. " +
            "Нина Белова задержана. Финансовые документы подтвердили махинации с бюджетом фильма. " +
            "Детектив действительно прибыл по ошибочному адресу. Дело раскрыто.";

        public static readonly string WrongEndingPostscript =
            "Следствие по делу о смерти Андрея Князева не установило виновного. " +
            "Участники съёмочной группы были допрошены, но доказательств оказалось недостаточно. " +
            "Производство фильма позднее завершили. Настоящий убийца так и не был найден. Дело осталось нераскрытым.";

        public static readonly string[] AllBackgroundIds =
        {
            "BG_01", "BG_02", "BG_03", "BG_03_R", "BG_04", "BG_05", "BG_06_A", "BG_06_B"
        };

        public static readonly string[] AllPortraitIds =
        {
            "gleb.neutral", "gleb.angry",
            "elena.neutral", "elena.worried",
            "pavel.neutral", "pavel.nervous",
            "nina.neutral", "nina.confused", "nina.scared",
            "detective.neutral", "detective.surprised",
            "body.covered",
            "director.smiling", "director.serious"
        };

        public static readonly string[] AllUiIds =
        {
            "UI_01", "UI_02", "UI_03", "UI_04", "UI_05",
            "UI_06", "UI_07", "UI_08", "UI_09", "UI_10"
        };

        public static readonly string[] AllMusicIds =
        {
            "MUS_01", "MUS_02", "MUS_03", "MUS_04", "MUS_05", "MUS_06"
        };

        public static readonly string[] AllAmbienceIds =
        {
            "AMB_01", "AMB_02", "AMB_03", "AMB_04", "AMB_05", "AMB_06", "AMB_07"
        };

        public static readonly string[] AllSfxIds =
        {
            "SFX_01", "SFX_02", "SFX_03", "SFX_04", "SFX_05", "SFX_06",
            "SFX_07", "SFX_08", "SFX_09", "SFX_10", "SFX_11", "SFX_12",
            "SFX_13", "SFX_14", "SFX_15", "SFX_16", "SFX_17", "SFX_18",
            "SFX_21", "SFX_22", "SFX_23"
        };

        public static readonly string[] AllVoiceIds =
        {
            "VO_01", "VO_02", "VO_03"
        };

        public static CharacterDefinition GetCharacter(string id)
        {
            for (int i = 0; i < Characters.Length; i++)
            {
                if (Characters[i].Id == id)
                {
                    return Characters[i];
                }
            }

            return null;
        }

        public static ClueDefinition GetClue(string id)
        {
            for (int i = 0; i < Clues.Length; i++)
            {
                if (Clues[i].Id == id)
                {
                    return Clues[i];
                }
            }

            return null;
        }

        public static LocationDefinition GetLocation(string id)
        {
            for (int i = 0; i < Locations.Length; i++)
            {
                if (Locations[i].Id == id)
                {
                    return Locations[i];
                }
            }

            return null;
        }

        public static CharacterTopic[] GetTopics(string characterId)
        {
            switch (characterId)
            {
                case "gleb": return GlebTopics;
                case "elena": return ElenaTopics;
                case "pavel": return PavelTopics;
                case "nina": return NinaTopics;
                default: return new CharacterTopic[0];
            }
        }

        public static bool IsTopicAvailable(GameState state, CharacterTopic topic)
        {
            if (topic == null)
            {
                return false;
            }

            if (topic.UnlockFrom == null || topic.UnlockFrom.Length == 0)
            {
                return true;
            }

            if (state == null)
            {
                return false;
            }

            for (int i = 0; i < topic.UnlockFrom.Length; i++)
            {
                string source = topic.UnlockFrom[i];
                if (string.IsNullOrEmpty(source))
                {
                    continue;
                }

                int separator = source.IndexOf(':');
                if (separator <= 0 || separator >= source.Length - 1)
                {
                    continue;
                }

                string characterId = source.Substring(0, separator);
                string topicId = source.Substring(separator + 1);
                if (state.HasTopic(characterId, topicId))
                {
                    return true;
                }
            }

            return false;
        }

        public static EvidenceResponse GetEvidenceResponse(string characterId, string clueId)
        {
            for (int i = 0; i < EvidenceResponses.Length; i++)
            {
                EvidenceResponse response = EvidenceResponses[i];
                if (response.CharacterId == characterId && response.ClueId == clueId)
                {
                    return response;
                }
            }

            return null;
        }

        public static bool AreMainTopicsAsked(GameState state, string characterId)
        {
            for (int i = 0; i < MainTopicIds.Length; i++)
            {
                if (!state.HasTopic(characterId, MainTopicIds[i]))
                {
                    return false;
                }
            }

            return true;
        }

        public static DialogueLine[] BuildWrongEnding(CharacterDefinition accused)
        {
            string name = accused != null ? accused.Name : "подозреваемый";
            string denial = accused != null && accused.Id == "elena" ? "Я не убивала его." : "Я не убивал его.";

            return new[]
            {
                new DialogueLine("Детектив", name + ". Вы убили Виктора Рудина."),
                new DialogueLine(name, denial),
                new DialogueLine("ГОЛОС", "СТОП! СТОП! Отлично, ребята!"),
                new DialogueLine("Режиссёр", "Это было мощно. Просто мощно.", "director", "smiling"),
                new DialogueLine("Детектив", "Я настоящий следователь. Человек в подсобке мёртв."),
                new DialogueLine("Режиссёр", "Это реквизит. Андрей закончил смену и уехал.", "director", "serious"),
                new DialogueLine("Детектив", "Никто не выйдет. Настоящий убийца всё ещё здесь."),
                new DialogueLine("Режиссёр", "Так... Значит, реальный убийца кто-то среди нас?", "director", "smiling"),
                new DialogueLine("", "Смех. Взгляд переводится на Нину. Она спокойно смотрит на происходящее."),
                new DialogueLine("", "Чёрный экран.")
            };
        }

        private static ClueDefinition Clue(string id, string title, string description, string locationId, bool mandatory)
        {
            return new ClueDefinition
            {
                Id = id,
                Title = title,
                Description = description,
                LocationId = locationId,
                Mandatory = mandatory
            };
        }

        private static HotspotDefinition Hotspot(
            string id,
            string title,
            string clueId,
            string targetLocationId,
            string speaker,
            params string[] lines)
        {
            return new HotspotDefinition
            {
                Id = id,
                Title = title,
                ClueId = clueId,
                TargetLocationId = targetLocationId,
                Speaker = speaker,
                Lines = lines,
                RequiresBodyFound = false
            };
        }

        private static EvidenceResponse Response(string characterId, string clueId, string speaker, params string[] lines)
        {
            return new EvidenceResponse
            {
                CharacterId = characterId,
                ClueId = clueId,
                Speaker = speaker,
                Lines = lines
            };
        }
    }
}
