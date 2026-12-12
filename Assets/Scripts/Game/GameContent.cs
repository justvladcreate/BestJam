using System;
using System.Collections.Generic;

namespace BestJam.Game
{
    /// <summary>
    /// All game text lives here, separate from runtime logic.
    /// Canon: GDD v2.8, appendix M is the source of truth.
    /// </summary>
    public static class GameContent
    {
        public static readonly string[] MainTopicIds = { "relationship", "alibi", "last" };

        public const string StorageDoorTopicId = "door";
        public const string NinaMotherTopicId = "mother";

        public static readonly CharacterDefinition[] Characters =
        {
            new CharacterDefinition
            {
                Id = "gleb",
                Name = "Глеб Рудин",
                Role = "Брат Виктора",
                Motive = "Наследство",
                Alibi = "Библиотека",
                Testimony = "Говорит, что был в библиотеке и слышал ссору. Наследство отрицать не стал.",
                InitialLines = new[]
                {
                    "Да, мы с Виктором поругались. И что? Вы думаете, каждый, кто с кем-то поссорился, сразу убийца?",
                    "Я не выходил из библиотеки. Слышал голоса, но не пошёл. Теперь жалею.",
                    "Я потерял запонку. Где — не помню. Это ничего не значит."
                },
                RelatedClueIds = new[] { "CL_12" }
            },
            new CharacterDefinition
            {
                Id = "elena",
                Name = "Елена Рудина",
                Role = "Жена Виктора",
                Motive = "Развод, деньги, наследство",
                Alibi = "Зимний сад до 21:10",
                Testimony = "Говорит, что была в зимнем саду до 21:10. Отрицает, что брала мастер-ключ.",
                InitialLines = new[]
                {
                    "Виктор был не самым приятным человеком. Но это не значит, что я хотела его смерти.",
                    "Мы не вызывали полицию. Если вы здесь, значит, что-то случилось.",
                    "Вы всё ещё смотрите на меня как на вдову. А я — нет. Я жена, которая слишком долго улыбалась."
                },
                RelatedClueIds = new[] { "CL_05", "CL_06", "CL_07", "CL_08", "CL_10", "CL_13", "CL_14" }
            },
            new CharacterDefinition
            {
                Id = "pavel",
                Name = "Павел Серов",
                Role = "Деловой партнёр",
                Motive = "Долг",
                Alibi = "Ушёл около 20:10",
                Testimony = "Говорит, что ушёл около 20:10. Признаёт долг. Елена просила подтвердить её алиби.",
                InitialLines = new[]
                {
                    "Я был у него, да. Но это было задолго до того, как всё произошло. Мы обсуждали деньги.",
                    "Я не должен быть здесь. Мне нужно уйти. У меня семья.",
                    "Елена просила меня подтвердить, что она была в саду. Я согласился. Не спрашивайте зачем."
                },
                RelatedClueIds = new[] { "CL_03", "CL_10", "CL_11" }
            },
            new CharacterDefinition
            {
                Id = "nina",
                Name = "Нина Белова",
                Role = "Домработница",
                // Public dossier text must not spoil the late parentage reveal.
                Motive = "Отношения с хозяином — подробности не установлены",
                Alibi = "Кухня",
                Testimony = "Говорит, что была на кухне. Ключ от кабинета брала, вернула в 21:08. Скрыла, что поднималась наверх.",
                InitialLines = new[]
                {
                    "Господин Виктор был очень занят в последние дни. Я старалась не беспокоить его.",
                    "В доме был ещё один ключ. Я не хотела в это лезть. Но вы уже всё равно копаете."
                },
                RelatedClueIds = new[] { "CL_05", "CL_08", "CL_09" }
            }
        };

        public static readonly CharacterTopic[] GlebTopics =
        {
            new CharacterTopic
            {
                Id = "relationship",
                Label = "Отношения с Виктором",
                Speaker = "Глеб",
                IsBaseTopic = true,
                Summary = "Глеб ждал, что Виктор перепишет завещание. Говорит, что ненавидел брата, но не убивал.",
                Lines = new[]
                {
                    "Он всегда считал, что может распоряжаться моей жизнью.",
                    "Деньги, наследство, советы — всё должно было быть по его правилам.",
                    "Я годами ждал, когда он наконец перестанет решать за меня.",
                    "Но я хотел не его смерти. Я хотел, чтобы он просто замолчал.",
                    "Павел крутился вокруг Виктора. Спросите его, кто кому должен."
                },
                CodaStage1 = "Не смотрите на меня так. Я не вру.",
                CodaStage2 = "В тот вечер я слышал, как Елена сказала Виктору: «Ты сам меня довёл». Потом была тишина.",
                Coda2MinStage = CharacterStage.Cornered,
                Coda2RequiredContradictionId = "gleb_corridor",
                Coda2RequiredClueId = "CL_02",
                GrantedFactIds = new[] { "gleb_relationship_known" }
            },
            new CharacterTopic
            {
                Id = "alibi",
                Label = "Где вы были вечером?",
                Speaker = "Глеб",
                IsBaseTopic = true,
                ClaimId = "gleb_alibi",
                Summary = "Говорит, что весь вечер был в библиотеке и не выходил из неё.",
                Lines = new[]
                {
                    "Я был в библиотеке. После разговора с ним мне не хотелось никого видеть.",
                    "Сел в кресло, не включал свет. Просто слушал, как дом скрипит.",
                    "Никто не заходил. И я никуда не выходил."
                },
                CodaStage1 = "Я был в библиотеке. Но я слышал не только ссору.",
                CodaStage2 = "Я видел, как Елена выходила из подсобки. Я не подошёл.",
                Coda2MinStage = CharacterStage.Cornered,
                Coda2RequiredContradictionId = "gleb_corridor",
                Coda2RequiredTopicId = "nina:note",
                Coda2RequiredClueId = "CL_02",
                GrantedFactIds = new[] { "gleb_alibi_library" }
            },
            new CharacterTopic
            {
                Id = "last",
                Label = "Последняя встреча с Виктором",
                Speaker = "Глеб",
                IsBaseTopic = true,
                Summary = "Последний раз говорил с Виктором в кабинете. Тот сказал, что он ничего не получит.",
                Lines = new[]
                {
                    "Последний раз — в кабинете. Мы поругались из-за наследства.",
                    "Он сказал, что я ничего не получу. Что я не заслужил.",
                    "Я хлопнул дверью и ушёл. Это всё. Живым я его больше не видел."
                },
                GrantedFactIds = new[] { "gleb_last_saw_victim" }
            },
            new CharacterTopic
            {
                Id = "library",
                Label = "Что вы делали в библиотеке?",
                Speaker = "Глеб",
                UnlockFrom = new[] { "elena:alibi", "nina:alibi" },
                UnlockHint = "Елена и Нина упоминали шаги наверху.",
                Summary = "Сидел в темноте. Слышал шаги наверху. Видел, как мигнула камера в коридоре.",
                Lines = new[]
                {
                    "Читал. Или делал вид, что читал. Свет не включал, чтобы не привлекать внимания.",
                    "В детстве мы с Виктором прятались там от отца. Смешно, да? Взрослые возвращаются в те же углы.",
                    "Я слышал шаги наверху. Один раз. Потом всё стихло.",
                    "В коридоре мигнула камера. Я подумал, что дом следит за мной."
                },
                GrantedFactIds = new[] { "gleb_heard_steps", "gleb_saw_camera" }
            },
            new CharacterTopic
            {
                Id = "inheritance",
                Label = "Наследство",
                Speaker = "Глеб",
                UnlockFrom = new[] { "elena:marriage", "nina:relationship" },
                UnlockHint = "Разговор зашёл о семье и деньгах.",
                Summary = "Отец оставил всё Виктору. Глеб остался с библиотекой и долгами. Знает, что Павел должен Виктору.",
                Lines = new[]
                {
                    "Отец оставил всё Виктору. Мне — старую библиотеку и долги.",
                    "Виктор обещал пересмотреть завещание. Каждый год обещал.",
                    "Я не убил бы его из-за денег. Я бы просто ждал, пока он умрёт сам.",
                    "Павел должен Виктору. Больше, чем может вернуть."
                },
                GrantedFactIds = new[] { "gleb_inheritance_known", "pavel_debt_hint" }
            },
            new CharacterTopic
            {
                Id = "storage",
                Label = "Что вы делали в подсобке?",
                Speaker = "Глеб",
                RequiresClueId = "CL_12",
                UnlockHint = "На манекене нашли запонку с его монограммой.",
                Summary = "Признаёт, что днём был в подсобке. Запонку потерял там. Вечером, по его словам, не выходил из библиотеки.",
                Lines = new[]
                {
                    "Я заходил туда днём. Искал коробки со старыми бумагами.",
                    "Запонка? Значит, потерял там. Вечером я не возвращался.",
                    "Не смотрите на меня так. Я не прятал там ничего."
                },
                GrantedFactIds = new[] { "gleb_storage_day" }
            },
            new CharacterTopic
            {
                Id = "corridor",
                Label = "Коридор у подсобки",
                Speaker = "Глеб",
                UnlockFrom = new[] { "nina:note" },
                UnlockHint = "Нина встретила Глеба у служебного коридора. Спросите Глеба, куда он шёл.",
                IsOptional = true,
                Summary = "Признаёт, что выходил к служебному коридору, но отрицает вход в подсобку.",
                ClaimId = "gleb_corridor_admission",
                CorrectionClaimId = "gleb_corridor_admission",
                CorrectedClaimId = "gleb_alibi",
                EstablishesContradictionId = "gleb_corridor",
                EstablishesRequiresClaimId = "gleb_alibi",
                DialogueLines = new[]
                {
                    Line("Детектив", "Нина говорит, что встретила вас у служебного коридора около девяти."),
                    Line("Глеб", "Я выходил к коридору. Но в подсобку не заходил."),
                    Line("Глеб", "Я не хотел, чтобы вы решили, что это я. Поэтому молчал.")
                }
            },
            new CharacterTopic
            {
                Id = "about_nina_mother",
                Label = "Мать Нины и Виктор",
                Speaker = "Глеб",
                UnlockFrom = new[] { "nina:mother" },
                UnlockHint = "Нина рассказала о матери и её работе в доме. Спросите Глеба, что он помнит.",
                IsOptional = true,
                Summary = "Удивляется, что у Виктора могли быть обязательства перед матерью Нины, но не подтверждает родство.",
                GrantedFactIds = new[] { "gleb_knew_nina_mother" },
                DialogueLines = new[]
                {
                    Line("Детектив", "Вы знали, что у Нины были особые отношения с Виктором?"),
                    Line("Глеб", "Мать Нины работала здесь. Виктор держал её при себе. Но чтобы дочь... Нет. Он бы не стал скрывать."),
                    Line("Глеб", "Я думал, он просто жалеет дочь своей прислуги. Теперь не уверен.")
                }
            },
            new CharacterTopic
            {
                Id = "about_finance",
                Label = "Счета Виктора",
                Speaker = "Глеб",
                UnlockFrom = new[] { "elena:finance" },
                UnlockHint = "Елена объяснила переводы семейными расходами. Спросите Глеба, что он знает о счетах.",
                IsOptional = true,
                Summary = "Говорит, что Елена распоряжалась деньгами, а Виктор в последний год начал проверять счета.",
                GrantedFactIds = new[] { "gleb_knew_elena_finances" },
                DialogueLines = new[]
                {
                    Line("Детектив", "Елена говорит, что переводы на счёт Е.Р. — семейные расходы. Вы что-то об этом знаете?"),
                    Line("Глеб", "Елена всегда распоряжалась деньгами. Виктор позволял. Но в последний год он стал проверять счета."),
                    Line("Глеб", "Он говорил, что собирается всё пересчитать. Я не спрашивал, что именно.")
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
                IsBaseTopic = true,
                Summary = "Говорит, что брак давно стал привычкой. Виктор был занят бумагами и собой.",
                Lines = new[]
                {
                    "Последнее время мы почти не разговаривали. Каждый жил своей жизнью.",
                    "Виктор был занят бумагами и своими людьми. Я была занята собой.",
                    "Наверное, со стороны это выглядит холодно. Но брак давно стал привычкой."
                },
                CodaStage1 = "Не нужно меня жалеть. Я не вдова из его истории.",
                CodaStage2 = "Он хотел меня стереть. Я просто оказалась быстрее.",
                Coda2MinStage = CharacterStage.Cornered,
                Coda2RequiredTopicId = "finance",
                Coda2RequiredContradictionId = "elena_key",
                Coda2RequiredClueId = "CL_02",
                GrantedFactIds = new[] { "elena_relationship_known" }
            },
            new CharacterTopic
            {
                Id = "alibi",
                Label = "Где вы были вечером?",
                Speaker = "Елена",
                IsBaseTopic = true,
                ClaimId = "elena_alibi",
                Summary = "Утверждает, что была в зимнем саду до 21:10. Больше ничего не добавляет.",
                Lines = new[]
                {
                    "После разговора я ушла в зимний сад. Мне нужно было побыть одной.",
                    "Там прохладно и тихо. Я стояла у окна и думала, стоит ли мне вообще оставаться в этом доме.",
                    "Я была в саду до десяти минут десятого. Потом вернулась в дом. Больше мне добавить нечего."
                },
                GrantedFactIds = new[] { "elena_garden_alibi" }
            },
            new CharacterTopic
            {
                Id = "last",
                Label = "Последняя встреча с Виктором",
                Speaker = "Елена",
                IsBaseTopic = true,
                Summary = "Последний раз говорила с Виктором перед ужином. Они поссорились.",
                Lines = new[]
                {
                    "Перед ужином. Мы сказали друг другу пару слов — и всё.",
                    "Он спросил, где я была. Я ответила, что это его не касается.",
                    "Возможно, я была слишком резка. Но он давно перестал быть мне близким."
                },
                GrantedFactIds = new[] { "elena_last_quarrel" }
            },
            new CharacterTopic
            {
                Id = "marriage",
                Label = "Ваш брак",
                Speaker = "Елена",
                UnlockFrom = new[] { "nina:relationship", "gleb:relationship" },
                UnlockHint = "Нина и Глеб говорили о жизни в этом доме.",
                Summary = "Брак был удобством. Последние два года они спали в разных комнатах.",
                Lines = new[]
                {
                    "Мы поженились, потому что так было удобно. Его бизнес, мой статус...",
                    "Последние два года мы спали в разных комнатах. Это не секрет для прислуги.",
                    "Я не ревновала. Я просто устала быть частью его дома.",
                    "Глеб ждал, что Виктор перепишет завещание. Он говорил об этом слишком часто.",
                    "Нина прожила в этом доме дольше меня. Спросите, что она видела."
                },
                GrantedFactIds = new[] { "elena_marriage_known" }
            },
            new CharacterTopic
            {
                Id = "phone",
                Label = "Телефон",
                Speaker = "Елена",
                UnlockFrom = new[] { "pavel:tea" },
                UnlockHint = "Павел упомянул, что Елена всё время смотрела в телефон.",
                RequiresClueId = "CL_10",
                RequiredFactIds = new[] { "elena_initials_confirmed" },
                Summary = "Телефон всегда при ней. Писала адвокату о разводе.",
                Lines = new[]
                {
                    "Мой телефон? Он всё время был со мной. Я не люблю, когда его трогают.",
                    "Там личные сообщения. Если вы читали — вы уже знаете больше, чем следует.",
                    "Я писала не любовнику. Я писала адвокату. Хотела развод."
                },
                GrantedFactIds = new[] { "elena_phone_known" }
            },
            new CharacterTopic
            {
                Id = "note",
                Label = "Записка Нине",
                Speaker = "Елена",
                RequiresClueId = "CL_05",
                RequiredFactIds = new[] { "nina_note_received" },
                UnlockHint = "Нина подтвердила, что получила записку и поднялась в кабинет.",
                ClaimId = "elena_note_denial",
                Summary = "Отрицает, что писала записку Нине.",
                Lines = new[]
                {
                    "Записку Нине? Я не писала ей записку.",
                    "Почерк? Вы не эксперт. И это не моя бумага.",
                    "В этом доме полно бумаг. Не приписывайте мне чужие слова."
                },
                GrantedFactIds = new[] { "elena_note_denied" }
            },
            new CharacterTopic
            {
                Id = "initials",
                Label = "Инициалы Е.Р.",
                Speaker = "Елена",
                UnlockFrom = new[] { "elena:relationship" },
                RequiredAnyClueIds = new[] { "CL_06", "CL_07", "CL_08", "CL_13" },
                UnlockHint = "В документах встречаются инициалы Е.Р. Спросите Елену, её ли это инициалы.",
                IsOptional = true,
                Summary = "Подтверждает, что Е.Р. — её инициалы. Это устанавливает только принадлежность инициалов.",
                DialogueLines = new[]
                {
                    Line("Детектив", "В записях указаны инициалы Е.Р. Это ваши инициалы?"),
                    Line("Елена", "Да. Е.Р. — это я. Я подписываю хозяйственные бумаги.")
                },
                GrantedFactIds = new[] { "elena_initials_confirmed" }
            },
            new CharacterTopic
            {
                Id = "finance",
                Label = "Переводы Е.Р.",
                Speaker = "Елена",
                UnlockFrom = new[] { "elena:relationship" },
                RequiresClueId = "CL_06",
                RequiredFactIds = new[] { "elena_initials_confirmed" },
                UnlockHint = "Инициалы Е.Р. подтверждены. Спросите Елену о регулярных переводах.",
                IsOptional = true,
                Summary = "Подтверждает переводы, объясняет их семейными и бракоразводными договорённостями.",
                DialogueLines = new[]
                {
                    Line("Детектив", "В документах есть регулярные переводы на счёт Е.Р. Вы можете объяснить, что это за деньги?"),
                    Line("Елена", "Е.Р. — это я. Эти переводы не были тайными. Мой муж переводил деньги на мой счёт как часть семейных расходов."),
                    Line("Елена", "Когда мы заговорили о разводе, мы обсуждали, что останется мне и что будет с домом. Это были наши договорённости, а не кража."),
                    Line("Елена", "Теперь он собирался всё изменить — в том числе распределение имущества. Но наличие денег на моём счёте не делает меня убийцей.")
                },
                GrantedFactIds = new[] { "elena_finance_known" }
            },
            new CharacterTopic
            {
                Id = StorageDoorTopicId,
                Label = "Попросить мастер-ключ",
                Speaker = "Елена",
                HiddenUntilUnlocked = true,
                IsOptional = true,
                EffectId = "open_storage",
                UnlockHint = "У Елены мастер-ключ от служебной двери. Попросите его.",
                Summary = "Елена нехотя признаёт, что ключ у неё, и отдаёт его детективу. Служебная дверь открыта.",
                EstablishesContradictionId = "elena_key",
                EstablishesRequiresClaimId = "elena_key_denial",
                DialogueLines = new[]
                {
                    Line("Детектив", "Вы сказали, что не брали мастер-ключ. Но он мне нужен — след ведёт в подсобку."),
                    Line("Елена", "Я сказала, что не брала. Я не сказала, что его у меня нет."),
                    Line("Елена", "Он в моей сумочке. Возьмите. И не путайте мою вежливость с признанием.")
                }
            },
            new CharacterTopic
            {
                Id = "key",
                Label = "Мастер-ключ",
                Speaker = "Елена",
                RequiresClueId = "CL_08",
                RequiredFactIds = new[] { "elena_initials_confirmed" },
                UnlockHint = "В журнале мастер-ключ записан за Е.Р. Спросите Елену о мастер-ключе.",
                IsOptional = true,
                Summary = "Отрицает, что брала мастер-ключ. Запись журнала остаётся зарегистрированной выдачей.",
                ClaimId = "elena_key_denial",
                DialogueLines = new[]
                {
                    Line("Детектив", "В журнале мастер-ключ служебной подсобки записан за Е.Р. в 20:39. Вы брали его?"),
                    Line("Елена", "Мастер-ключ? Я не брала его."),
                    Line("Елена", "Инициалы в журнале не означают, что ключ был в моих руках.")
                }
            },
            new CharacterTopic
            {
                Id = "camera",
                Label = "Камера и аккаунт",
                Speaker = "Елена",
                RequiresClueId = "CL_07",
                RequiredFactIds = new[] { "elena_initials_confirmed" },
                UnlockFrom = new[] { "gleb:library", "nina:cameras" },
                UnlockHint = "Журнал видеонаблюдения фиксирует отключение камеры через аккаунт Е.Р. Спросите Елену об аккаунте.",
                IsOptional = true,
                Summary = "Отрицает физическое использование аккаунта. Журнал фиксирует аккаунт, не человека у панели.",
                ClaimId = "elena_camera_denial",
                CodaStage2 = "Камера? Я не трогала камеру. Это всё Нина.",
                Coda2MinStage = CharacterStage.Initial,
                DialogueLines = new[]
                {
                    Line("Детектив", "В журнале камер указано, что камера коридора отключена через ваш аккаунт."),
                    Line("Елена", "Мой аккаунт? Значит, кто-то воспользовался планшетом. Он мог лежать в общей комнате."),
                    Line("Елена", "Я не обязана объяснять, кто и что отключал.")
                }
            },
            new CharacterTopic
            {
                Id = "about_nina_mother",
                Label = "О чём говорила Нина?",
                Speaker = "Елена",
                UnlockFrom = new[] { "nina:mother" },
                UnlockHint = "Нина рассказала об обязательствах хозяина перед её матерью. Спросите Елену, знала ли она об этом.",
                IsOptional = true,
                Summary = "Отказывается обсуждать прошлое мужа и отношения Нины с хозяином. Подозрительное уклонение.",
                ClaimId = "elena_dismisses_nina",
                DialogueLines = new[]
                {
                    Line("Детектив", "Нина говорила, что у хозяина были обязательства перед её матерью. Вы знали об этом?"),
                    Line("Елена", "Нина — прислуга. Всё, что было между ней и моим мужем, меня не касается."),
                    Line("Елена", "Я не обсуждаю прошлое мужа. И вам не советую.")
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
                IsBaseTopic = true,
                Summary = "Работал с Виктором. В тот вечер они говорили о деньгах.",
                Lines = new[]
                {
                    "Мы работали вместе. Иногда возникали разногласия, ничего необычного.",
                    "Виктор любил нажимать. Я старался не спорить при людях.",
                    "В тот вечер мы говорили о деньгах. Это был не первый такой разговор."
                },
                CodaStage1 = "Давайте закончим. Я не хочу участвовать в этом.",
                CodaStage2 = "Елена сказала, что это ненадолго. Что я должен просто подтвердить, что она была в саду. Я согласился.",
                Coda2MinStage = CharacterStage.Challenged,
                Coda2RequiredTopicId = "call",
                GrantedFactIds = new[] { "pavel_relationship_known" }
            },
            new CharacterTopic
            {
                Id = "alibi",
                Label = "Где вы были вечером?",
                Speaker = "Павел",
                IsBaseTopic = true,
                ClaimId = "pavel_call_denial",
                Summary = "Ушёл около 20:10. Елена позже просила подтвердить, что она была в саду.",
                Lines = new[]
                {
                    "Я ушёл до половины девятого. После этого в кабинет не возвращался.",
                    "Вышел через прихожую, попрощался с Ниной. Она может подтвердить.",
                    "Домой ехал медленно. Голова была занята совсем другим.",
                    "Елена мне не звонила. Мы не созванивались.",
                    "Когда я уходил, Нина шла к кабинету с ключом. Я не придал этому значения."
                },
                CodaStage1 = "Я ушёл в 20:10. Я не хочу в это лезть.",
                CodaStage2 = "Потом я был с Еленой. Она просила соврать.",
                Coda2MinStage = CharacterStage.Challenged,
                Coda2RequiredTopicId = "elena",
                GrantedFactIds = new[] { "pavel_alibi_left_2010" }
            },
            new CharacterTopic
            {
                Id = "last",
                Label = "Последняя встреча с Виктором",
                Speaker = "Павел",
                IsBaseTopic = true,
                Summary = "Был у Виктора около 20:00. Тот требовал вернуть долг.",
                Lines = new[]
                {
                    "Я был у него около восьми. Мы обсуждали деньги. Потом я ушёл.",
                    "Он был недоволен. Сказал, что я тяну слишком долго.",
                    "Я обещал вернуть. Он не поверил. Наверное, правильно не поверил."
                },
                GrantedFactIds = new[] { "pavel_last_visit_2000" }
            },
            new CharacterTopic
            {
                Id = "debt",
                Label = "Долг",
                Speaker = "Павел",
                UnlockFrom = new[] { "gleb:relationship", "gleb:inheritance" },
                ForbiddenFactIds = new[] { "pavel_debt_confronted" },
                UnlockHint = "Глеб сказал, что Павел должен Виктору. Спросите Павла о сумме.",
                ClaimId = "pavel_debt_minimized",
                Summary = "Признаёт долг, но говорит, что почти всё вернул.",
                Lines = new[]
                {
                    "Да, я должен. Но почти всё вернул. Осталась мелочь.",
                    "Виктор знал. Он любил напоминать об этом при людях.",
                    "Я приносил деньги. Он брал. Но не говорил, сколько осталось.",
                    "Глеб ждал, что Виктор умрёт. Спросите, где он был в тот вечер."
                },
                GrantedFactIds = new[] { "pavel_debt_known" }
            },
            new CharacterTopic
            {
                Id = "tea",
                Label = "Чай в кабинете",
                Speaker = "Павел",
                UnlockFrom = new[] { "nina:last" },
                UnlockHint = "Нина сказала, что носила чай в кабинет.",
                Summary = "Пил чай в кабинете около 20:00. Елена всё время смотрела в телефон.",
                Lines = new[]
                {
                    "Он предложил чай. Я согласился, чтобы не выглядеть врагом.",
                    "Чашка стояла на столе, когда я уходил. Я не пил до дна.",
                    "Если чашка моя — это ничего не значит. Я был там до убийства.",
                    "Елена всё время смотрела в телефон, пока мы говорили."
                },
                GrantedFactIds = new[] { "pavel_tea_known" }
            },
            new CharacterTopic
            {
                Id = "elena",
                Label = "Что вас связывает с Еленой?",
                Speaker = "Павел",
                UnlockFrom = new[] { "pavel:relationship", "pavel:alibi" },
                UnlockHint = "Павел сам сказал, что Елена просила его подтвердить её алиби. Спросите, что их связывает.",
                IsOptional = true,
                Summary = "Отрицает роман. Признаёт, что Елена просила его подтвердить её алиби.",
                Lines = new[]
                {
                    "Мы не любовники, если вы об этом.",
                    "Она просила подтвердить, что была в саду. Я согласился. Не знаю зачем.",
                    "Она казалась спокойной. Слишком спокойной."
                },
                GrantedFactIds = new[] { "pavel_elena_asked_alibi" }
            },
            new CharacterTopic
            {
                Id = "call",
                Label = "Звонок Елены",
                Speaker = "Павел",
                RequiresClueId = "CL_14",
                ForbiddenFactIds = new[] { "pavel_call_confronted" },
                UnlockHint = "В журнале вызовов есть запись на номер П.С. Спросите Павла о звонке Елены.",
                IsOptional = true,
                Summary = "Сначала отрицает ночной звонок Елены. Показанный журнал вызовов ломает отрицание.",
                Lines = new[]
                {
                    "Звонок? Я не помню такого.",
                    "Может, это была ошибка. Или не мой номер.",
                    "Я не обязан отвечать за чужие звонки."
                },
                GrantedFactIds = new[] { "pavel_call_known" }
            },
            new CharacterTopic
            {
                Id = "call_after",
                Label = "Зачем вы соврали?",
                Speaker = "Павел",
                RequiredFactIds = new[] { "pavel_call_confronted" },
                UnlockHint = "Павел признал, что Елена просила его подтвердить алиби. Спросите, зачем он согласился.",
                IsOptional = true,
                Summary = "Признаёт, что Елена давила на него долгом и обещала помочь с Виктором за ложное алиби.",
                GrantedFactIds = new[] { "pavel_call_reason_known" },
                DialogueLines = new[]
                {
                    Line("Детектив", "Зачем вы согласились ей помочь?"),
                    Line("Павел", "Она знала про долг. Сказала, что если я подтвержу сад, она поможет с Виктором."),
                    Line("Павел", "Я не поверил ей. Но мне нужна была отсрочка."),
                    Line("Павел", "Я не знал, что всё закончится так.")
                }
            },
            new CharacterTopic
            {
                Id = "about_nina_mother",
                Label = "Нина и её мать",
                Speaker = "Павел",
                UnlockFrom = new[] { "nina:mother" },
                UnlockHint = "Нина рассказала о матери. Спросите Павла, замечал ли он что-нибудь.",
                IsOptional = true,
                Summary = "Замечал, что Виктор говорил с Ниной резче, чем с другими, но не знает подробностей.",
                GrantedFactIds = new[] { "pavel_noticed_nina" },
                DialogueLines = new[]
                {
                    Line("Детектив", "Вы замечали, как Виктор относился к Нине и её матери?"),
                    Line("Павел", "Нина всегда была тихой. Виктор иногда говорил с ней резче, чем с другими. Я не лез."),
                    Line("Павел", "Я думал, это просто прислуга. А теперь вы спрашиваете — и я уже не уверен.")
                }
            },
            new CharacterTopic
            {
                Id = "about_finance",
                Label = "Деньги Елены",
                Speaker = "Павел",
                UnlockFrom = new[] { "elena:finance" },
                UnlockHint = "Елена объяснила переводы. Спросите Павла, получал ли он деньги от неё.",
                IsOptional = true,
                Summary = "Отрицает, что получал деньги от Елены; подтверждает только долг Виктору.",
                GrantedFactIds = new[] { "pavel_denies_elena_payments" },
                DialogueLines = new[]
                {
                    Line("Детектив", "Вы получали деньги от Елены?"),
                    Line("Павел", "Нет. Я должен Виктору, но Елена мне не платила."),
                    Line("Павел", "Если она кому и платила, то не мне.")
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
                IsBaseTopic = true,
                Summary = "Работает в доме много лет. О прошлом говорит уклончиво.",
                Lines = new[]
                {
                    "Я работаю в этом доме много лет. Моя мать тоже здесь работала.",
                    "Для всех я здесь просто домработница. Так было всегда.",
                    "Он был не только хозяином. Но я не хочу об этом говорить.",
                    "Госпожа Елена в последнее время ночевала в зимнем саду.",
                    "Она хотела развода. Спросите, зачем ей было оставаться здесь."
                },
                CodaStage1 = "Я не хочу в этом участвовать.",
                CodaStage2 = "Он всегда напоминал мне, где моё место.",
                Coda2MinStage = CharacterStage.Challenged,
                GrantedFactIds = new[] { "nina_relationship_known" }
            },
            new CharacterTopic
            {
                Id = "alibi",
                Label = "Где вы были вечером?",
                Speaker = "Нина",
                IsBaseTopic = true,
                ClaimId = "nina_alibi",
                Summary = "Говорит, что была на кухне и не поднималась наверх.",
                Lines = new[]
                {
                    "Около половины восьмого. После этого я находилась на кухне.",
                    "Готовила чай, разбирала полотенца. Обычные дела.",
                    "Наверх я не поднималась. По крайней мере, в тот вечер.",
                    "Но наверху кто-то ходил. Я решила, что это хозяин."
                },
                GrantedFactIds = new[] { "nina_kitchen_alibi" }
            },
            new CharacterTopic
            {
                Id = "last",
                Label = "Последняя встреча с Виктором",
                Speaker = "Нина",
                IsBaseTopic = true,
                Summary = "Принесла чай Виктору и Павлу. Больше Виктора живым не видела.",
                Lines = new[]
                {
                    "Последний раз видела его в кабинете. Он был занят.",
                    "Попросила разрешения войти, но он сказал, что позже.",
                    "Больше я его живым не видела.",
                    "Я принесла чай хозяину и Павлу. Чашка Павла осталась на столе."
                },
                GrantedFactIds = new[] { "nina_last_saw_victim" }
            },
            new CharacterTopic
            {
                Id = "keys",
                Label = "Ключ от кабинета",
                Speaker = "Нина",
                UnlockFrom = new[] { "nina:relationship", "nina:alibi", "pavel:alibi" },
                UnlockHint = "Нина обмолвилась, что в доме был ещё один ключ. Спросите её, что она делала с ключом от кабинета.",
                ClaimId = "nina_key_denial",
                CorrectionClaimId = "nina_key_admission",
                CorrectedClaimId = "nina_key_denial",
                Summary = "Сначала отрицала, что брала ключ. Потом признала: брала, вернула в 21:08.",
                Lines = new[]
                {
                    "Ключ от кабинета весь вечер был у хозяина. Я не брала его.",
                    "Почему вы так смотрите?.. Хорошо. Ключ был у меня.",
                    "Я хотела поговорить с ним. Вернула в 21:08."
                },
                CodaStage1 = "Я не убивала.",
                CodaStage2 = "Он уже был мёртв. Она была там.",
                Coda2MinStage = CharacterStage.Cornered,
                Coda2RequiredContradictionId = "nina_key",
                Coda2RequiredTopicId = "nina:note",
                Coda2RequiredClueId = "CL_02",
                GrantedFactIds = new[] { "nina_key_taken" }
            },
            new CharacterTopic
            {
                Id = "cameras",
                Label = "Камеры в доме",
                Speaker = "Нина",
                UnlockFrom = new[] { "gleb:library", "pavel:alibi" },
                UnlockHint = "Глеб и Павел упоминали камеры в доме.",
                Summary = "Говорит, что в доме бывают перебои с электричеством.",
                Lines = new[]
                {
                    "В доме иногда бывают перебои с электричеством.",
                    "Возможно, поэтому запись прервалась.",
                    "Я не разбираюсь в камерах. Это не моя работа."
                },
                GrantedFactIds = new[] { "nina_camera_deflection" }
            },
            new CharacterTopic
            {
                Id = "note",
                Label = "Записка под дверью",
                Speaker = "Нина",
                RequiresClueId = "CL_05",
                UnlockHint = "Записка вызвала Нину в кабинет на 21:00.",
                Summary = "Сначала скрыла, что поднималась. Потом призналась: нашла записку под дверью, поднялась в кабинет в 21:00, оставила записку на столе. Встретила Глеба у служебного коридора.",
                Lines = new[]
                {
                    "Откуда у вас эта записка?.. Я не хотела про неё говорить.",
                    "Я нашла её под дверью кухни. Там было время — девять.",
                    "Я поднялась. Дверь была приоткрыта, внутри никого.",
                    "Я оставила записку на столе и ушла. Не хотела, чтобы её нашли у меня.",
                    "Навстречу мне шёл Глеб. Из служебного коридора."
                },
                GrantedFactIds = new[] { "nina_note_received" }
            },
            new CharacterTopic
            {
                Id = NinaMotherTopicId,
                Label = "Ваша мать и хозяин",
                Speaker = "Нина",
                HiddenUntilUnlocked = true,
                IsOptional = true,
                UnlockHint = "Нина уже рассказала о матери, ключе и записке. Можно спросить, что связывало её с хозяином.",
                Summary = "Говорит о многолетней личной обиде и обязательствах хозяина перед её матерью. Точное родство не подтверждает.",
                DialogueLines = new[]
                {
                    Line("Детектив", "Вы сказали, что ваша мать тоже работала здесь. Что связывало её с хозяином?"),
                    Line("Нина", "У хозяина были обязательства перед моей матерью. О подробностях я не хочу говорить."),
                    Line("Нина", "Для всех я здесь просто домработница. Так было всегда."),
                    Line("Нина", "Госпожа Елена смотрит на меня иначе. Она что-то знает.")
                },
                GrantedFactIds = new[] { "nina_mother_known" }
            },
            new CharacterTopic
            {
                Id = "confirm_pavel",
                Label = "Павел у выхода",
                Speaker = "Нина",
                UnlockFrom = new[] { "pavel:alibi" },
                UnlockHint = "Павел говорит, что попрощался с вами у выхода. Спросите, помните ли вы это.",
                IsOptional = true,
                Summary = "Подтверждает, что Павел ушёл через прихожую до девяти. Точное время и возвращение другим входом не подтверждает.",
                GrantedFactIds = new[] { "nina_confirms_pavel_left_via_hallway_before_2100" },
                DialogueLines = new[]
                {
                    Line("Детектив", "Павел говорит, что ушёл около 20:10 и попрощался с вами у выхода. Вы помните?"),
                    Line("Нина", "Он ушёл до девяти. Я проводила его к прихожей."),
                    Line("Нина", "Через мою прихожую он не возвращался.")
                }
            }
        };

        public static readonly EvidenceResponse[] EvidenceResponses =
        {
            Response("gleb", "CL_01", "Глеб", "Кровь? Я не подходил к служебной двери."),
            StagedResponse("gleb", "CL_02", 2, "Глеб", "Я не могу смотреть на него. Это слишком."),
            Response("gleb", "CL_02", "Глеб", "Я не могу смотреть на него."),
            Response("gleb", "CL_03", "Глеб", "Чашка Павла. Он сидел здесь до меня."),
            Response("gleb", "CL_04", "Глеб", "Статуэтка? Она всегда стояла на столе. Виктор ею гордился."),
            Response("gleb", "CL_05", "Глеб", "Записка Нине? Виктор вечно что-то писал ей."),
            Response("gleb", "CL_06", "Глеб", "Счета? Я в них не разбираюсь."),
            Response("gleb", "CL_07", "Глеб", "Камеры... Я видел, как одна мигнула. Думал, показалось."),
            Response("gleb", "CL_08", "Глеб", "Ключи? У меня нет ключа от его кабинета."),
            Response("gleb", "CL_09", "Глеб", "Это его лошадь. Он никому не давал её трогать."),
            Response("gleb", "CL_10", "Глеб", "Телефон Елены? Я не читаю чужие сообщения."),
            Response("gleb", "CL_11", "Глеб", "Долг Павла. Он вечно путался в деньгах."),
            new EvidenceResponse
            {
                CharacterId = "gleb",
                ClueId = "CL_12",
                Speaker = "Глеб",
                UnlocksTopicId = "storage",
                GrantsFactId = "gleb_storage_confronted",
                Lines = new[]
                {
                    "Запонка... Значит, вы нашли её там.",
                    "Я был в подсобке днём. Искал бумаги. Вечером не возвращался.",
                    "Не смотрите так. Я не прятал тело."
                }
            },
            Response("gleb", "CL_13", "Глеб", "Домовая книга. Елена ведёт её с тех пор, как пришла в дом."),
            Response("gleb", "CL_14", "Глеб", "Звонки? Я не звонил. Я вообще не знал, что он мёртв."),

            StagedResponse("elena", "CL_01", 2, "Елена", "Кровь... Я думала, это просто ссора."),
            Response("elena", "CL_01", "Елена", "Кровь... Я думала, это просто ссора."),
            Response("elena", "CL_02", "Елена", "Не показывайте мне это. Пожалуйста."),
            Response("elena", "CL_03", "Елена", "Виктор пил чай вечерами. Павел тоже."),
            Response("elena", "CL_04", "Елена", "На этом месте стояла лошадь. Он её любил."),
            ClaimResponse("elena", "CL_05", "elena_note_denial", "Елена", "Записка? Это не мой почерк."),
            Response("elena", "CL_06", "Елена", "Финансы? Я не занималась его счетами."),
            new EvidenceResponse
            {
                CharacterId = "elena",
                ClueId = "CL_07",
                Speaker = "Елена",
                ClaimId = "elena_camera_denial",
                GrantsFactId = "elena_camera_account_admitted",
                Lines = new[]
                {
                    "Аккаунт мой. Да.",
                    "Но я не отключала камеру. Планшет лежал в гостиной. Его мог взять кто угодно.",
                    "Вы хотите повесить на меня и это?"
                }
            },
            StagedClaimResponse("elena", "CL_08", 2, "elena_key_denial", "Елена", "Я уже сказала: мастер-ключ не у меня. Если вы не верите — это ваша проблема."),
            ClaimResponse("elena", "CL_08", "elena_key_denial", "Елена", "Мастер-ключ? Я не брала его."),
            Response("elena", "CL_09", "Елена", "Статуэтка... Её могли взять только свои."),
            UnlockResponse("elena", "CL_10", "Елена", "phone", "Вы читали мои сообщения. Это личное."),
            Response("elena", "CL_11", "Елена", "Павел должен. Это его проблемы."),
            Response("elena", "CL_12", "Елена", "Манекен в подсобке? Я туда не заходила."),
            Response("elena", "CL_13", "Елена", "Домовая книга. Я подписываю страницы. Это мои записи."),
            Response("elena", "CL_14", "Елена", "Я звонила адвокату. Это не преступление."),

            Response("pavel", "CL_01", "Павел", "Кровь? Я не видел."),
            Response("pavel", "CL_02", "Павел", "Я не могу... Это же человек."),
            UnlockResponse("pavel", "CL_03", "Павел", "tea", "Да, чашка моя. Я пил чай в кабинете. Я уже говорил."),
            Response("pavel", "CL_04", "Павел", "Пустое место? Не знаю, что там было."),
            Response("pavel", "CL_05", "Павел", "Записка? Виктор всегда писал коротко."),
            Response("pavel", "CL_06", "Павел", "Это не мои счета."),
            Response("pavel", "CL_07", "Павел", "Камеры? Я не знал, что они работают."),
            Response("pavel", "CL_08", "Павел", "Ключ? Мне не нужен был его кабинет."),
            Response("pavel", "CL_09", "Павел", "Статуэтка? Я её не трогал."),
            UnlockResponse("pavel", "CL_10", "Павел", "elena", "Телефон Елены? Мы... просто знакомы."),
            new EvidenceResponse
            {
                CharacterId = "pavel",
                ClueId = "CL_11",
                Speaker = "Павел",
                ClaimId = "pavel_debt_minimized",
                GrantsFactId = "pavel_debt_confronted",
                Lines = new[]
                {
                    "Двести сорок... Вы всё-таки посчитали.",
                    "Я врал. Не «почти всё». Я не вернул почти ничего.",
                    "Он давил каждый день. Говорил, что заберёт дом. Но я не убивал его."
                }
            },
            Response("pavel", "CL_12", "Павел", "Манекен? Я не трогал его."),
            Response("pavel", "CL_13", "Павел", "Домовая книга? Елена всё записывает."),
            new EvidenceResponse
            {
                CharacterId = "pavel",
                ClueId = "CL_14",
                Speaker = "Павел",
                ClaimId = "pavel_call_denial",
                GrantsFactId = "pavel_call_confronted",
                Lines = new[]
                {
                    "Звонок... Да. Она звонила.",
                    "Просила подтвердить, что была в саду. Сказала, что иначе всё будет выглядеть хуже, чем есть.",
                    "Я согласился. Я не знал, что он уже мёртв."
                }
            },

            Response("nina", "CL_01", "Нина", "Кровь? Я не видела."),
            Response("nina", "CL_02", "Нина", "Он... он не должен был здесь оказаться."),
            Response("nina", "CL_03", "Нина", "Чашка Павла. Он пил чай с хозяином."),
            Response("nina", "CL_04", "Нина", "Здесь стояла статуэтка. Хозяин любил её."),
            Response("nina", "CL_05", "Нина", "Записка? Я нашла её под дверью кухни."),
            Response("nina", "CL_06", "Нина", "Счета? Я не понимаю, что вы ищете."),
            Response("nina", "CL_07", "Нина", "Перебои с электричеством. Я же говорила."),
            new EvidenceResponse
            {
                CharacterId = "nina",
                ClueId = "CL_08",
                Speaker = "Нина",
                ClaimId = "nina_key_denial",
                GrantsFactId = "nina_key_confronted",
                UnlocksTopicId = "keys",
                Lines = new[]
                {
                    "Ключ... Вы нашли журнал.",
                    "Да. Я брала его. В 20:47. Вернула в 21:08.",
                    "Я не хотела, чтобы вы решили, что я была в кабинете, когда его убили."
                }
            },
            StagedResponse("nina", "CL_09", 2, "Нина", "Я не прятала статуэтку. Он сам её убрал."),
            Response("nina", "CL_09", "Нина", "Я не трогала статуэтку."),
            Response("nina", "CL_10", "Нина", "Телефон Елены? Это не моё."),
            Response("nina", "CL_11", "Нина", "Долг Павла? Я не знала."),
            Response("nina", "CL_12", "Нина", "Манекен? Я не трогала его."),
            Response("nina", "CL_13", "Нина", "Домовую книгу ведёт госпожа Елена."),
            Response("nina", "CL_14", "Нина", "Я не звонила.")
        };

        public static readonly ClueDefinition[] Clues =
        {
            Clue("CL_01", "След у служебной двери", "У порога служебной двери небольшой тёмно-красный след. Источник следа не установлен.", "office", true, SourceType.PhysicalObservation, "trace_at_service_door"),
            Clue("CL_02", "Тело в подсобке", "В большом транспортном чехле для манекена, за передвижными вешалами, лежит мужчина; пульс отсутствует, видна травма затылка.", "storage", true, SourceType.PhysicalObservation, "body_in_storage", "body_head_trauma"),
            Clue("CL_03", "Чашка чая", "Чашка с остывшим чаем на столе; на краю след от губ.", "office", true, SourceType.PhysicalObservation, "cup_on_desk", "cup_lip_mark"),
            Clue("CL_04", "Пустое место на столе", "На пыльной столешнице чистый участок с широким основанием; предмет недавно переместили.", "office", true, SourceType.PhysicalObservation, "missing_item_outline"),
            Clue("CL_05", "Записка с счетами", "«Нина. К 21:00 принеси оригиналы счетов. Я проверил суммы. Нам нужно поговорить». Подписи нет; почерк не идентифицирован.", "office", true, SourceType.Document, "note_to_nina_2100", "note_no_signature"),
            Clue("CL_06", "Финансовые документы", "Регулярные переводы со счёта Виктора на счёт с инициалами Е.Р. за последние полгода.", "office", true, SourceType.Document, "transfers_to_er"),
            Clue("CL_07", "Журнал видеонаблюдения", "Камера коридора отключена вручную 20:49–21:06; использована учётная запись Е.Р.", "hallway", true, SourceType.Log, "camera_off_2049_2106", "camera_account_er"),
            Clue("CL_08", "Журнал ключей", "Мастер-ключ служебной подсобки — Е.Р., 20:39; отметки о возврате нет. Отдельный ключ кабинета — Н.Б., 20:47–21:08.", "hallway", true, SourceType.Log, "master_key_er_2039", "office_key_nb_2047_2108", "master_key_not_returned"),
            Clue("CL_09", "Бронзовая статуэтка", "Бронзовая лошадь в хозяйственном шкафу; на основании стёрта пыль, в углублении тёмное пятно.", "kitchen", true, SourceType.PhysicalObservation, "statue_in_nina_cupboard", "statue_dark_stain"),
            Clue("CL_10", "Телефон на скамье", "Телефон на скамье; на экране сообщение: «После вечера я всё получу». Видны недавние контакты с адвокатом.", "garden", false, SourceType.PhysicalObservation, "phone_message_after_evening", "phone_lawyer_contacts"),
            Clue("CL_11", "Долговая расписка", "Непогашенный остаток на дату составления: 240 000 рублей. Срок возврата — текущий месяц. Подпись — «П. С.».", "library", false, SourceType.Document, "promissory_note_240k", "promissory_note_due"),
            Clue("CL_12", "Манекен в костюме Виктора", "Манекен в костюме Виктора стоит перед вешалами; на манжете запонка с монограммой «Г. Р.».", "storage", true, SourceType.PhysicalObservation, "mannequin_in_victor_suit", "cufflink_gr"),
            Clue("CL_13", "Домовая книга", "Хозяйственные записи, внизу страниц подписи «Е. Р.».", "living", true, SourceType.Document, "house_book_er_signatures"),
            Clue("CL_14", "Журнал вызовов", "20:58 — звонок адвокату. 21:02 — исходящий вызов на номер «П. С.»; соединение установлено; длительность 0:48.", "hallway", false, SourceType.Log, "call_lawyer_2058", "call_pavel_2102_connected_48s")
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
                    Hotspot("hall_keys", "Журнал ключей", "CL_08", null, "Вы", "Мастер-ключ выдан Е. Р. в 20:39 и не возвращён. Ключ Нины — 20:47–21:08.").WithSfx("SFX_12"),
                    Hotspot("hall_camera", "Журнал видеонаблюдения", "CL_07", null, "Вы", "Камера коридора отключена вручную. В системе — аккаунт «Е. Р.». С 20:49 до 21:06.").WithSfx("SFX_27"),
                    Hotspot("hall_calls", "Журнал вызовов", "CL_14", null, "Вы", "20:58 — адвокату. 21:02 — на номер «П. С.», соединение установлено.").WithSfx("SFX_14")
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
                    Hotspot("office_cup", "Чашка на столе", "CL_03", null, "Вы", "На краю чашки — след от губ. Чай давно остыл.").WithSfx("SFX_10"),
                    Hotspot("office_desk", "Пустое место на столе", "CL_04", null, "Вы", "На пыльной поверхности — чистый прямоугольник. Здесь стоял тяжёлый предмет.").WithSfx("SFX_08"),
                    Hotspot("office_note", "Бумаги на столе", "CL_05", null, "Вы", "Под бумагами — записка с счетами. Подписи нет.").WithSfx("SFX_08"),
                    Hotspot("office_finances", "Шкаф с документами", "CL_06", null, "Вы", "Крупные переводы со счёта Виктора на счёт «Е. Р.». Последние полгода.").WithSfx("SFX_11"),
                    Hotspot("office_blood", "След у двери", "CL_01", null, "Вы", "Тонкий тёмно-красный след тянется к служебной двери.").WithSfx("SFX_17"),
                    new HotspotDefinition
                    {
                        Id = "office_door",
                        Title = "Служебная дверь",
                        Speaker = "Вы",
                        Lines = new[] { "Дверь заперта. Замок служебный — нужен мастер-ключ." },
                        IsServiceDoor = true,
                        SfxId = "SFX_31"
                    }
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
                    Hotspot("living_album", "Семейный альбом", null, null, "Вы", "Виктор, Елена, Глеб. На фотографиях все улыбаются слишком ровно.").WithSfx("SFX_08"),
                    Hotspot("living_book", "Домовая книга", "CL_13", null, "Вы", "Хозяйственные записи. Внизу страниц — подпись «Е. Р.».").WithSfx("SFX_09")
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
                    Hotspot("kitchen_cupboard", "Хозяйственный шкаф", "CL_09", null, "Вы", "Под бельём — бронзовая статуэтка в форме лошади. На основании стёрта пыль, в углублении — тёмное пятно.").WithSfx("SFX_15")
                }
            },
            new LocationDefinition
            {
                Id = "library",
                Title = "Библиотека",
                Subtitle = "Кресло, книги, стакан виски",
                BackgroundId = "BG_07",
                CharacterIds = new string[0],
                Hotspots = new[]
                {
                    Hotspot("library_glass", "Стакан на столике", null, null, "Вы", "На дне стакана — виски. Пахнет дымом и старой бумагой.").WithSfx("SFX_30"),
                    Hotspot("library_debt", "Книга с закладкой", "CL_11", null, "Вы", "Между страницами — долговая расписка. Подпись — «П. С.». Непогашенный остаток указан на дату.").WithSfx("SFX_08")
                }
            },
            new LocationDefinition
            {
                Id = "garden",
                Title = "Зимний сад",
                Subtitle = "Стекло, растения, холод",
                BackgroundId = "BG_08",
                CharacterIds = new string[0],
                Hotspots = new[]
                {
                    Hotspot("garden_butt", "Окурок на полу", null, null, "Вы", "Свежий окурок. Кто-то был здесь совсем недавно.").WithSfx("SFX_08"),
                    Hotspot("garden_phone", "Телефон на скамье", "CL_10", null, "Вы", "Телефон. На экране — сообщение адвокату.").WithSfx("SFX_32")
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
                    new HotspotDefinition
                    {
                        Id = "storage_mannequin",
                        Title = "Манекен перед вешалами",
                        Speaker = "Вы",
                        ClueId = "CL_12",
                        Lines = new[] { "Манекен в костюме Виктора стоит перед вешалами. На манжете — запонка с монограммой «Г. Р.»." },
                        HideAfterInspected = true,
                        SfxId = "SFX_08"
                    },
                    new HotspotDefinition
                    {
                        Id = "storage_hangers",
                        Title = "Передвижные вешала",
                        Speaker = "Вы",
                        Lines = new[] { "Вы отодвигаете вешала. За ними — большой застёгнутый транспортный чехол." },
                        HiddenUntilInspectedHotspotId = "storage_mannequin",
                        HideAfterInspected = true,
                        SfxId = "SFX_06"
                    },
                    new HotspotDefinition
                    {
                        Id = "storage_cover",
                        Title = "Транспортный чехол",
                        Speaker = "Вы",
                        Lines = new[] { "Вы расстёгиваете чехол. Внутри лежит человек." },
                        RevealsBody = true,
                        HiddenUntilInspectedHotspotId = "storage_hangers",
                        HideAfterInspected = true,
                        RequiresInspectedHotspotId = "storage_hangers",
                        SfxId = "SFX_06"
                    },
                    new HotspotDefinition
                    {
                        Id = "storage_body",
                        Title = "Тело в чехле",
                        Speaker = "Вы",
                        Lines = new[] { "Мужчина лежит в чехле. Пульса нет. Травма в затылочной области." },
                        RequiresBodyFound = true,
                        SfxId = "SFX_07"
                    }
                }
            },
            new LocationDefinition
            {
                Id = "set",
                Title = "Гостиная",
                Subtitle = "Там, где всё закончится",
                BackgroundId = "BG_03_R",
                CharacterIds = new string[0],
                Hotspots = new HotspotDefinition[0]
            }
        };

        public static readonly ContradictionDefinition[] Contradictions =
        {
            new ContradictionDefinition
            {
                Id = "gleb_corridor",
                Title = "Глеб у служебного коридора",
                JournalTitle = "Глеб у служебного коридора",
                Kind = ContradictionKind.Strict,
                DependenceGroupId = "gleb_corridor",
                SourceType = SourceType.WitnessTestimony,
                ClaimCharacterId = "gleb",
                ClaimTopicId = "alibi",
                ClaimId = "gleb_alibi",
                Claim = "Глеб: «Я не выходил из библиотеки вечером».",
                ClaimText = "Глеб: «Я не выходил из библиотеки вечером».",
                Fact = "Нина: «Около 21:00 я встретила его у служебного коридора».",
                FactText = "Нина: «Около 21:00 я встретила его у служебного коридора».",
                EstablishOnSecondTestimony = true,
                SecondCharacterId = "nina",
                SecondTopicId = "note"
            },
            new ContradictionDefinition
            {
                Id = "nina_key",
                Title = "Ключ Нины",
                JournalTitle = "Ключ Нины",
                Kind = ContradictionKind.Strict,
                DependenceGroupId = "nina_visit_2100",
                SourceType = SourceType.Document,
                ClaimCharacterId = "nina",
                ClaimTopicId = "keys",
                ClaimId = "nina_key_denial",
                Claim = "Нина: «Ключ от кабинета весь вечер был у хозяина».",
                ClaimText = "Нина: «Ключ от кабинета весь вечер был у хозяина».",
                FactClueId = "CL_08",
                Fact = "Журнал ключей: ключ кабинета выдан Н.Б. в 20:47 и возвращён в 21:08.",
                FactText = "Журнал ключей: ключ кабинета выдан Н.Б. в 20:47 и возвращён в 21:08.",
                PresentationCharacterId = "nina",
                PresentationClueId = "CL_08",
                PresentationCreatesClaim = true,
                EstablishOnTopicAsked = true
            },
            new ContradictionDefinition
            {
                Id = "nina_note",
                Title = "Нина поднималась наверх",
                JournalTitle = "Нина поднималась наверх",
                Kind = ContradictionKind.Strict,
                DependenceGroupId = "nina_visit_2100",
                SourceType = SourceType.WitnessTestimony,
                ClaimCharacterId = "nina",
                ClaimTopicId = "alibi",
                ClaimId = "nina_alibi",
                Claim = "Нина: «Я не поднималась наверх».",
                ClaimText = "Нина: «Я не поднималась наверх».",
                Fact = "Нина: «Я поднялась в кабинет около 21:00 по записке».",
                FactText = "Нина: «Я поднялась в кабинет около 21:00 по записке».",
                EstablishOnSecondTestimony = true,
                SecondCharacterId = "nina",
                SecondTopicId = "note",
                PresentationCharacterId = "nina",
                PresentationClueId = "CL_05"
            },
            new ContradictionDefinition
            {
                Id = "pavel_debt",
                Title = "Долг Павла",
                JournalTitle = "Долг Павла",
                Kind = ContradictionKind.Strict,
                DependenceGroupId = "pavel_debt",
                SourceType = SourceType.Document,
                ClaimCharacterId = "pavel",
                ClaimTopicId = "debt",
                ClaimId = "pavel_debt_minimized",
                Claim = "Павел: «Почти всё вернул. Осталась мелочь».",
                ClaimText = "Павел: «Почти всё вернул. Осталась мелочь».",
                FactClueId = "CL_11",
                Fact = "Расписка: непогашенный остаток на дату — 240 000 рублей.",
                FactText = "Расписка: непогашенный остаток на дату — 240 000 рублей.",
                PresentationCharacterId = "pavel",
                PresentationClueId = "CL_11",
                PresentationCreatesClaim = true
            },
            new ContradictionDefinition
            {
                Id = "pavel_call",
                Title = "Звонок Павлу",
                JournalTitle = "Звонок Павлу",
                Kind = ContradictionKind.Strict,
                DependenceGroupId = "pavel_call",
                SourceType = SourceType.Log,
                ClaimCharacterId = "pavel",
                ClaimTopicId = "alibi",
                ClaimId = "pavel_call_denial",
                Claim = "Павел: «Елена мне не звонила».",
                ClaimText = "Павел: «Елена мне не звонила».",
                FactClueId = "CL_14",
                Fact = "Журнал вызовов: 21:02 — соединение с номером П.С., длительность 0:48.",
                FactText = "Журнал вызовов: 21:02 — соединение с номером П.С., длительность 0:48.",
                PresentationCharacterId = "pavel",
                PresentationClueId = "CL_14",
                PresentationCreatesClaim = true
            },
            new ContradictionDefinition
            {
                Id = "elena_key",
                Title = "Мастер-ключ Елены",
                JournalTitle = "Мастер-ключ Елены",
                Kind = ContradictionKind.Strict,
                DependenceGroupId = "elena_access",
                SourceType = SourceType.Document,
                ClaimCharacterId = "elena",
                ClaimId = "elena_key_denial",
                Claim = "Елена: «Я не брала мастер-ключ».",
                ClaimText = "Елена: «Я не брала мастер-ключ».",
                FactClueId = "CL_08",
                Fact = "Журнал ключей: мастер-ключ служебной подсобки выдан Е.Р. в 20:39, отметки о возврате нет; Елена подтвердила, что Е.Р. — её инициалы.",
                FactText = "Журнал ключей: мастер-ключ служебной подсобки выдан Е.Р. в 20:39, отметки о возврате нет; Елена подтвердила, что Е.Р. — её инициалы.",
                PresentationCharacterId = "elena",
                PresentationClueId = "CL_08",
                PresentationCreatesClaim = true,
                RequiredFactIds = new[] { "elena_initials_confirmed" }
            },
            new ContradictionDefinition
            {
                Id = "elena_camera",
                Title = "Камера и аккаунт Е.Р.",
                JournalTitle = "Камера и аккаунт Е.Р.",
                Kind = ContradictionKind.Hypothesis,
                DependenceGroupId = "elena_access",
                SourceType = SourceType.Log,
                ClaimCharacterId = "elena",
                ClaimId = "elena_camera_denial",
                Claim = "Елена: «Я не входила в систему».",
                ClaimText = "Елена: «Я не входила в систему».",
                FactClueId = "CL_07",
                Fact = "Журнал камер: отключение прошло через аккаунт Е.Р.; физический пользователь не установлен.",
                FactText = "Журнал камер: отключение прошло через аккаунт Е.Р.; физический пользователь не установлен.",
                PresentationCharacterId = "elena",
                PresentationClueId = "CL_07",
                RequiredFactIds = new[] { "elena_initials_confirmed" }
            },
            new ContradictionDefinition
            {
                Id = "elena_note",
                Title = "Автор записки",
                JournalTitle = "Автор записки",
                Kind = ContradictionKind.Hypothesis,
                DependenceGroupId = "elena_note",
                SourceType = SourceType.Document,
                ClaimCharacterId = "elena",
                ClaimTopicId = "note",
                ClaimId = "elena_note_denial",
                Claim = "Елена: «Я не писала записку Нине».",
                ClaimText = "Елена: «Я не писала записку Нине».",
                FactClueId = "CL_05",
                RequiresSecondClueId = "CL_13",
                Fact = "Почерк записки визуально похож на подписи Е.Р. в домовой книге; экспертизы нет.",
                FactText = "Почерк записки визуально похож на подписи Е.Р. в домовой книге; экспертизы нет.",
                PresentationCharacterId = "elena",
                PresentationClueId = "CL_13"
            }
        };

        public const string CaseIntroTitle = "ПОСЛЕДНИЙ ГОСТЬ";
        public const string CaseIntroBody =
            "В 21:12 в полицию поступил звонок.\n\n" +
            "На Заречной улице, в загородном доме, найден мёртвым мужчина. " +
            "Диспетчер продиктовал адрес: Заречная, семьдесят один. Вы записали: семнадцать.\n\n" +
            "Внутри четверо: брат, жена, деловой партнёр и домработница. " +
            "Имени не называют. Вы едете туда. Вы не знаете ни дома, ни хозяина.";

        public static readonly DialogueLine[] IntroLines =
        {
            new DialogueLine("Вы", "Дождь кончился, но асфальт ещё блестит. Я выключаю фары и ещё минуту сижу в машине."),
            new DialogueLine("Вы", "Рация шипела. Семнадцать или семьдесят один? Я записал семнадцать."),
            new DialogueLine("Вы", "Мне сорок три. Я до сих пор не научился спать по ночам."),
            new DialogueLine("Вы", "Ладно. Дом ждёт. А я всегда захожу первым.")
        };

        public static readonly DialogueLine[] LivingSceneLines =
        {
            new DialogueLine("Глеб", "Он обещал переписать завещание. Каждый год обещал.", null, "angry"),
            new DialogueLine("Елена", "Не начинай. Не при гостях.", "elena", "cold"),
            new DialogueLine("Павел", "Мы ничего не трогали. Всё осталось как было.", "pavel", "panic"),
            new DialogueLine("Елена", "Вы наконец-то. Мы уже думали, вы не приедете.", "elena", "neutral"),
            new DialogueLine("Детектив", "Я по поводу звонка.", "detective", "thoughtful"),
            new DialogueLine("Глеб", "Звонка?", "gleb", "scared"),
            new DialogueLine("Елена", "Глеб. Не сейчас.", "elena", "cold"),
            new DialogueLine("Вы", "В комнате повисла пауза. Они ждали кого-то другого.", "detective", "thoughtful")
        };

        public static readonly DialogueLine[] DiscoveryLines =
        {
            new DialogueLine("Вы", "Я расстёгиваю транспортный чехол. Внутри лежит человек.", "detective", "surprised"),
            new DialogueLine("Вы", "Пульса нет. Затылок... удар был сильный.", "detective", "thoughtful"),
            new DialogueLine("Вы", "В подсобке стоит манекен в костюме Виктора. Он был здесь до того, как сюда положили тело.", "detective", "thoughtful"),
            new DialogueLine("Вы", "Я зову остальных. Через минуту в дверях стоят все четверо.", "detective", "neutral"),
            new DialogueLine("Елена", "Нет. Это не... этого не может быть.", "elena", "shaken"),
            new DialogueLine("Глеб", "Он же... он же не должен был...", "gleb", "scared"),
            new DialogueLine("Елена", "Глеб. Молчи.", "elena", "cold"),
            new DialogueLine("Павел", "Я не смотрел. Я ничего не трогал.", "pavel", "panic"),
            new DialogueLine("Нина", "Нет... Нет, пожалуйста...", "nina", "tearful"),
            new DialogueLine("Вы", "Нина не смотрит на меня. Она смотрит на лицо мужчины. На секунду в её лице нет ни страха, ни злости — только боль, которую она пытается скрыть.", "detective", "thoughtful"),
            new DialogueLine("Вы", "Никто не подошёл. Никто не спросил, жив ли он.", "detective", "thoughtful"),
            new DialogueLine("Вы", "Я достаю рацию. Руки немного дрожат.", "detective", "thoughtful"),
            new DialogueLine("РАЦИЯ", "Единица, вызов был с Заречной, 71. У вас записан 17."),
            new DialogueLine("Детектив", "Я на Заречной, 17. В доме тело. Нужна группа.", "detective", "neutral"),
            new DialogueLine("РАЦИЯ", "Понял. Наряд направлен на 17."),
            new DialogueLine("Вы", "Они все так напугались. Слишком сильно — или слишком вовремя.", "detective", "thoughtful")
        };

        public static string ThoughtForLocation(string locationId)
        {
            switch (locationId)
            {
                case "hallway": return "Пахнет старым деревом и чужим домом. Я здесь не гость.";
                case "office": return "Кабинет хозяина. Слишком много бумаг и слишком мало ответов.";
                case "living": return "Трое людей, которые слишком старательно делают вид, что ничего не случилось.";
                case "kitchen": return "Кухня. Здесь всегда пахнет чужими тайнами.";
                case "library": return "Библиотека. Здесь Глеб прятался от всего дома.";
                case "garden": return "Зимний сад. Холодно, тихо и слишком удобно для чужих разговоров.";
                case "storage": return "Подсобка. Место, куда не ходят гости.";
                default: return null;
            }
        }

        public static readonly string[] AllBackgroundIds =
        {
            "BG_01", "BG_02", "BG_03", "BG_03_R", "BG_04", "BG_05", "BG_06_A", "BG_06_B", "BG_07", "BG_08"
        };

        public static readonly string[] AllPortraitIds =
        {
            "gleb.neutral", "gleb.angry", "gleb.scared", "gleb.broken",
            "elena.neutral", "elena.angry", "elena.cold", "elena.shaken", "elena.triumphant",
            "pavel.neutral", "pavel.panic", "pavel.desperate", "pavel.angry",
            "nina.neutral", "nina.cold", "nina.tearful", "nina.scared",
            "andrei.neutral", "andrei.angry", "andrei.smiling",
            "director.neutral", "director.serious", "director.angry", "director.scared",
            "assistant.neutral", "assistant.worried",
            "detective.neutral", "detective.thoughtful", "detective.surprised"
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
            "AMB_01", "AMB_02", "AMB_03", "AMB_04", "AMB_05", "AMB_06", "AMB_07", "AMB_08", "AMB_09"
        };

        public static readonly string[] AllSfxIds =
        {
            "SFX_01", "SFX_02", "SFX_03", "SFX_04", "SFX_05", "SFX_06",
            "SFX_07", "SFX_08", "SFX_09", "SFX_10", "SFX_11", "SFX_12",
            "SFX_13", "SFX_14", "SFX_15", "SFX_16", "SFX_17", "SFX_18",
            "SFX_21", "SFX_22", "SFX_23", "SFX_25", "SFX_26", "SFX_27",
            "SFX_29", "SFX_30", "SFX_31", "SFX_32", "SFX_33", "SFX_34",
            "SFX_35"
        };

        public static readonly string[] AllVoiceIds =
        {
            "VO_01", "VO_02", "VO_03"
        };

        static GameContent()
        {
            ConfigureJournal();
            ConfigureContradictionShorts();
        }

        private static void ConfigureContradictionShorts()
        {
            for (int i = 0; i < Contradictions.Length; i++)
            {
                ContradictionDefinition contradiction = Contradictions[i];
                switch (contradiction.Id)
                {
                    case "gleb_corridor":
                        contradiction.JournalShort = "«Не выходил из библиотеки» → Нина видела у коридора";
                        break;
                    case "nina_key":
                        contradiction.JournalShort = "«Не брала ключ» → ключ кабинета выдан ей";
                        break;
                    case "nina_note":
                        contradiction.JournalShort = "«Не поднималась» → пришла по записке в 21:00";
                        break;
                    case "pavel_debt":
                        contradiction.JournalShort = "«Осталась мелочь» → остаток 240 000";
                        break;
                    case "pavel_call":
                        contradiction.JournalShort = "«Елена не звонила» → звонок 21:02, 0:48";
                        break;
                    case "elena_key":
                        contradiction.JournalShort = "«Не брала мастер-ключ» → выдан Е.Р. в 20:39";
                        break;
                    default:
                        contradiction.JournalShort = null;
                        break;
                }
            }
        }

        private static void ConfigureJournal()
        {
            ApplyJournal(GlebTopics);
            ApplyJournal(ElenaTopics);
            ApplyJournal(PavelTopics);
            ApplyJournal(NinaTopics);

            SetHint("gleb", "library", "Нина упомянула, что наверху кто-то ходил. Спросите Глеба, что он слышал.");
            CharacterTopic glebLibrary = GetTopic("gleb", "library");
            if (glebLibrary != null)
            {
                glebLibrary.UnlockFrom = new[] { "nina:alibi" };
            }

            SetHint("gleb", "storage", "На манжете манекена — запонка с монограммой Г.Р. Спросите Глеба о подсобке.");
            SetHint("nina", "keys", "Нина обмолвилась, что в доме был ещё один ключ. Спросите её, что она делала с ключом от кабинета.");
            CharacterTopic ninaKeys = GetTopic("nina", "keys");
            if (ninaKeys != null)
            {
                ninaKeys.UnlockFrom = new[] { "nina:relationship", "nina:alibi", "pavel:alibi" };
            }

            SetHint("nina", "note", "Вы сказали, что не поднимались наверх. Спросите Нину о записке.");
            CharacterTopic ninaNote = GetTopic("nina", "note");
            if (ninaNote != null)
            {
                ninaNote.UnlockFrom = new[] { "nina:alibi" };
            }

            SetHint("nina", "cameras", "Глеб сказал, что в коридоре мигнула камера. Спросите Нину о перебоях в записи.");
            CharacterTopic ninaCameras = GetTopic("nina", "cameras");
            if (ninaCameras != null)
            {
                ninaCameras.UnlockFrom = new[] { "gleb:library" };
            }

            SetHint("elena", "phone", "Павел упомянул, что Елена смотрела в телефон. Осмотрите телефон и спросите её.");
            CharacterTopic elenaPhone = GetTopic("elena", "phone");
            if (elenaPhone != null)
            {
                elenaPhone.RequiredFactIds = null;
            }

            SetHint("elena", "note", "Нина рассказала о записке. Спросите Елену, знает ли она, кто её написал.");
            SetHint("elena", "initials", "В документах встречаются инициалы Е.Р. Спросите Елену, её ли это инициалы.");
            SetHint("elena", "finance", "Инициалы Е.Р. подтверждены. Спросите Елену о регулярных переводах.");
            SetHint("elena", "key", "В журнале мастер-ключ записан за Е.Р. Спросите Елену о мастер-ключе.");
            SetHint("elena", "camera", "Журнал видеонаблюдения фиксирует отключение камеры через аккаунт Е.Р. Спросите Елену об аккаунте.");
            SetHint("elena", "about_nina_mother", "Нина рассказала об обязательствах хозяина перед её матерью. Спросите Елену, знала ли она об этом.");
            SetHint("gleb", "about_nina_mother", "Нина рассказала о матери и её работе в доме. Спросите Глеба, что он помнит.");
            SetHint("pavel", "about_nina_mother", "Нина рассказала о матери. Спросите Павла, замечал ли он что-нибудь.");
            SetHint("nina", "confirm_pavel", "Павел говорит, что попрощался с вами у выхода. Спросите, помните ли вы это.");
            SetHint("gleb", "corridor", "Нина встретила Глеба у служебного коридора. Спросите Глеба, куда он шёл.");
            SetHint("gleb", "about_finance", "Елена объяснила переводы семейными расходами. Спросите Глеба, что он знает о счетах.");
            SetHint("pavel", "about_finance", "Елена объяснила переводы. Спросите Павла, получал ли он деньги от неё.");
            SetHint("pavel", "debt", "Глеб упомянул долг Павла. Спросите Павла о сумме.");
            SetHint("pavel", "tea", "Нина упомянула чай в кабинете. Спросите Павла, пил ли он из этой чашки.");
            SetHint("pavel", "elena", "Павел сам сказал, что Елена просила его подтвердить её алиби. Спросите, что их связывает.");
            SetHint("pavel", "call", "В журнале вызовов есть запись на номер П.С. Спросите Павла о звонке Елены.");

            CharacterTopic alibi = GetTopic("elena", "alibi");
            if (alibi != null)
            {
                alibi.DialogueLines = new[]
                {
                    Line("Елена", "После разговора я ушла в зимний сад. Мне нужно было побыть одной."),
                    Line("Елена", "Там прохладно и тихо. Я стояла у окна и думала, стоит ли мне вообще оставаться в этом доме."),
                    Line("Елена", "Я была в саду до десяти минут десятого. Потом вернулась в дом. Больше мне добавить нечего."),
                    Line("Елена", "До того, как вы вошли в подсобку, я не знала, что вы там найдёте.", requiredFactIds: new[] { "body_found" })
                };
            }
        }

        private static void ApplyJournal(CharacterTopic[] topics)
        {
            for (int i = 0; i < topics.Length; i++)
            {
                CharacterTopic topic = topics[i];
                topic.JournalTag = "ПОКАЗАНИЕ";
                topic.JournalType = "УТВЕРЖДЕНИЕ";
                topic.JournalSource = "СО СЛОВ";
                topic.JournalImportant = true;

                switch (topic.Id)
                {
                    case "relationship":
                        topic.JournalTag = "ОТНОШЕНИЯ";
                        break;
                    case "alibi":
                        topic.JournalTag = "АЛИБИ";
                        break;
                    case "last":
                        topic.JournalTag = "ВСТРЕЧА";
                        topic.JournalImportant = false;
                        break;
                    case "library":
                        topic.JournalTag = "МАРШРУТ";
                        break;
                    case "inheritance":
                    case "marriage":
                        topic.JournalTag = "МОТИВ";
                        break;
                    case "storage":
                    case "corridor":
                        topic.JournalTag = topic.Id == "corridor" ? "КОРИДОР" : "ПОДСОБКА";
                        topic.JournalType = "ПРИЗНАНИЕ";
                        break;
                    case "phone":
                        topic.JournalTag = "ТЕЛЕФОН";
                        break;
                    case "note":
                        topic.JournalTag = "ЗАПИСКА";
                        topic.JournalType = "ОТРИЦАНИЕ";
                        break;
                    case "initials":
                        topic.JournalTag = "ИНИЦИАЛЫ";
                        topic.JournalType = "УТОЧНЕНИЕ";
                        topic.JournalSource = "ПО ДОКУМЕНТУ";
                        break;
                    case "finance":
                        topic.JournalTag = "ФИНАНСЫ";
                        topic.JournalSource = "ПО ДОКУМЕНТУ";
                        break;
                    case "key":
                        topic.JournalTag = "КЛЮЧ";
                        topic.JournalType = "ОТРИЦАНИЕ";
                        topic.JournalSource = "ПО ДОКУМЕНТУ";
                        break;
                    case "camera":
                        topic.JournalTag = "КАМЕРА";
                        topic.JournalType = "ОТРИЦАНИЕ";
                        topic.JournalSource = "ПО ДОКУМЕНТУ";
                        break;
                    case "door":
                        topic.JournalTag = "ДОСТУП";
                        topic.JournalType = "УТОЧНЕНИЕ";
                        topic.JournalImportant = false;
                        break;
                    case "debt":
                        topic.JournalTag = "ДОЛГ";
                        break;
                    case "tea":
                        topic.JournalTag = "ЧАЙ";
                        break;
                    case "elena":
                        topic.JournalTag = "ЕЛЕНА";
                        topic.JournalType = "ОТРИЦАНИЕ";
                        break;
                    case "call":
                        topic.JournalTag = "ЗВОНОК";
                        topic.JournalType = "ОТРИЦАНИЕ";
                        break;
                    case "call_after":
                        topic.JournalTag = "ЗВОНОК";
                        topic.JournalType = "ПРИЗНАНИЕ";
                        break;
                    case "keys":
                        topic.JournalTag = "КЛЮЧ";
                        topic.JournalType = "ПРИЗНАНИЕ";
                        break;
                    case "cameras":
                        topic.JournalTag = "КАМЕРА";
                        topic.JournalType = "УКЛОНЕНИЕ";
                        break;
                    case "mother":
                        topic.JournalTag = "МАТЬ";
                        break;
                    case "confirm_pavel":
                        topic.JournalTag = "АЛИБИ ПАВЛА";
                        topic.JournalType = "ПОДТВЕРЖДЕНИЕ";
                        break;
                    case "about_nina_mother":
                        topic.JournalTag = "МАТЬ НИНЫ";
                        topic.JournalType = topic.Speaker == "Елена" ? "ОТРИЦАНИЕ" : "УТВЕРЖДЕНИЕ";
                        break;
                    case "about_finance":
                        topic.JournalTag = "ФИНАНСЫ";
                        break;
                }

                topic.JournalShort = ShortValue(topic);
            }
        }

        private static string ShortValue(CharacterTopic topic)
        {
            switch (topic.Id)
            {
                case "relationship":
                    if (topic.Speaker == "Глеб") return "наследство, обида";
                    if (topic.Speaker == "Елена") return "брак — привычка";
                    if (topic.Speaker == "Павел") return "работали вместе";
                    return "мать работала в доме";
                case "alibi":
                    if (topic.Speaker == "Глеб") return "библиотека";
                    if (topic.Speaker == "Елена") return "зимний сад до 21:10";
                    if (topic.Speaker == "Павел") return "ушёл в 20:10";
                    return "кухня";
                case "last":
                    if (topic.Speaker == "Глеб") return "ссора из-за наследства";
                    if (topic.Speaker == "Елена") return "ссора перед ужином";
                    if (topic.Speaker == "Павел") return "долг, разговор о деньгах";
                    return "принесла чай";
                case "library": return "слышал шаги, камера";
                case "inheritance": return "наследство, долги";
                case "storage": return "был днём, потерял запонку";
                case "corridor": return "выходил к коридору";
                case "about_nina_mother":
                    if (topic.Speaker == "Елена") return "не обсуждает прошлое";
                    if (topic.Speaker == "Глеб") return "не знал о дочери";
                    return "замечал резкость";
                case "about_finance":
                    return topic.Speaker == "Глеб" ? "Елена распоряжалась деньгами" : "денег от Елены не получал";
                case "marriage": return "развод, разные комнаты";
                case "phone": return "адвокат, развод";
                case "note":
                    return topic.Speaker == "Нина" ? "записка, 21:00" : "отрицает записку";
                case "initials": return "Е.Р. — Елена";
                case "finance": return "переводы — семейные расходы";
                case "key": return "отрицает мастер-ключ";
                case "camera": return "аккаунт мог быть общим";
                case "door": return "отдаёт мастер-ключ";
                case "debt": return "почти всё вернул";
                case "tea": return "пил чай в кабинете";
                case "elena": return "просила подтвердить алиби";
                case "call": return "не помнит звонок";
                case "call_after": return "Елена давила долгом";
                case "keys": return "брала ключ кабинета";
                case "cameras": return "перебои с электричеством";
                case "mother": return "обязательства хозяина";
                case "confirm_pavel": return "ушёл до девяти";
                default: return topic.Summary;
            }
        }

        private static void SetHint(string characterId, string topicId, string hint)
        {
            CharacterTopic topic = GetTopic(characterId, topicId);
            if (topic != null)
            {
                topic.UnlockHint = hint;
            }
        }

        private static DialogueLineDefinition Line(
            string speaker,
            string text,
            string[] requiredFactIds = null,
            string[] forbiddenFactIds = null,
            string[] requiredClueIds = null,
            string claimId = null,
            string lineType = null,
            bool isImportant = true)
        {
            return new DialogueLineDefinition
            {
                Speaker = speaker,
                Text = text,
                RequiredFactIds = requiredFactIds,
                ForbiddenFactIds = forbiddenFactIds,
                RequiredClueIds = requiredClueIds,
                ClaimId = claimId,
                LineType = lineType,
                IsImportant = isImportant
            };
        }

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

        public static bool IsHotspotVisible(GameState state, LocationDefinition location, HotspotDefinition hotspot)
        {
            if (state == null || location == null || hotspot == null)
            {
                return false;
            }

            if (hotspot.RequiresBodyFound && !state.BodyFound)
            {
                return false;
            }

            if (hotspot.RevealsBody && state.BodyFound)
            {
                return false;
            }

            if (hotspot.HideAfterInspected && state.HasInspected(location.Id, hotspot.Id))
            {
                return false;
            }

            if (!string.IsNullOrEmpty(hotspot.HiddenUntilInspectedHotspotId) &&
                !state.HasInspected(location.Id, hotspot.HiddenUntilInspectedHotspotId))
            {
                return false;
            }

            if (state.BodyPhase < hotspot.RequiredBodyState)
            {
                return false;
            }

            if (!string.IsNullOrEmpty(hotspot.RequiresClueId) && !state.HasClue(hotspot.RequiresClueId))
            {
                return false;
            }

            if (hotspot.RequiredFactIds != null)
            {
                for (int i = 0; i < hotspot.RequiredFactIds.Length; i++)
                {
                    if (!state.HasFact(hotspot.RequiredFactIds[i]))
                    {
                        return false;
                    }
                }
            }

            return true;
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

        public static CharacterTopic GetTopic(string characterId, string topicId)
        {
            CharacterTopic[] topics = GetTopics(characterId);
            for (int i = 0; i < topics.Length; i++)
            {
                if (topics[i].Id == topicId)
                {
                    return topics[i];
                }
            }

            return null;
        }

        public static bool CanOpenStorage(GameState state)
        {
            return state != null &&
                   !state.ServiceDoorOpened &&
                   state.HasClue("CL_01") &&
                   state.HasInspected("office", "office_door") &&
                   state.FullInterviewCount >= 3;
        }

        public static bool CanRequestStorageKey(GameState state)
        {
            return CanOpenStorage(state) &&
                   state.HasTopic("elena", "key");
        }

        public static bool IsTopicAvailable(GameState state, string characterId, CharacterTopic topic)
        {
            if (topic == null || state == null)
            {
                return false;
            }

            // GDD M5: the player may ask Elena about the door from Act I;
            // she refuses until the three Act I conditions are met.
            if (characterId == "elena" && topic.Id == StorageDoorTopicId)
            {
                return CanRequestStorageKey(state);
            }

            // GDD M9: late Nina topic, after body, relationship, note, keys and Challenged.
            if (topic.Id == NinaMotherTopicId)
            {
                return state.BodyPhase == BodyState.BodyFound &&
                       state.HasTopic("nina", "relationship") &&
                       state.HasTopic("nina", "note") &&
                       state.HasTopic("nina", "keys") &&
                       state.GetCharacterStage("nina") >= CharacterStage.Challenged;
            }

            if (state.HasUnlockedTopic(characterId, topic.Id))
            {
                return true;
            }

            if (topic.HiddenUntilUnlocked)
            {
                return false;
            }

            if (state.CurrentAct < topic.MinAct)
            {
                return false;
            }

            if (state.BodyPhase < topic.MinBodyState)
            {
                return false;
            }

            if (state.GetCharacterStage(characterId) < topic.MinStage)
            {
                return false;
            }

            if (!string.IsNullOrEmpty(topic.RequiresClueId) && !state.HasClue(topic.RequiresClueId))
            {
                return false;
            }

            if (topic.RequiredAnyClueIds != null && topic.RequiredAnyClueIds.Length > 0)
            {
                bool anyClue = false;
                for (int i = 0; i < topic.RequiredAnyClueIds.Length; i++)
                {
                    if (state.HasClue(topic.RequiredAnyClueIds[i]))
                    {
                        anyClue = true;
                        break;
                    }
                }

                if (!anyClue)
                {
                    return false;
                }
            }

            if (topic.RequiredFactIds != null)
            {
                for (int i = 0; i < topic.RequiredFactIds.Length; i++)
                {
                    if (!state.HasFact(topic.RequiredFactIds[i]))
                    {
                        return false;
                    }
                }
            }

            if (topic.ForbiddenFactIds != null)
            {
                for (int i = 0; i < topic.ForbiddenFactIds.Length; i++)
                {
                    if (state.HasFact(topic.ForbiddenFactIds[i]))
                    {
                        return false;
                    }
                }
            }

            if (topic.UnlockFrom == null || topic.UnlockFrom.Length == 0)
            {
                return true;
            }

            for (int i = 0; i < topic.UnlockFrom.Length; i++)
            {
                if (HasTopicRef(state, topic.UnlockFrom[i]))
                {
                    return true;
                }
            }

            return false;
        }

        public static bool HasTopicRef(GameState state, string reference)
        {
            return HasTopicRef(state, null, reference);
        }

        public static bool HasTopicRef(GameState state, string ownerCharacterId, string reference)
        {
            if (state == null || string.IsNullOrEmpty(reference))
            {
                return false;
            }

            if (reference.StartsWith("fact:", StringComparison.Ordinal))
            {
                return state.HasFact(reference.Substring(5));
            }

            if (reference.StartsWith("clue:", StringComparison.Ordinal))
            {
                return state.HasClue(reference.Substring(5));
            }

            int separator = reference.IndexOf(':');
            if (separator <= 0 || separator >= reference.Length - 1)
            {
                return !string.IsNullOrEmpty(ownerCharacterId) && state.HasTopic(ownerCharacterId, reference);
            }

            return state.HasTopic(reference.Substring(0, separator), reference.Substring(separator + 1));
        }

        public static EvidenceResponse GetEvidenceResponse(string characterId, string clueId)
        {
            return GetEvidenceResponse(characterId, clueId, CharacterStage.Initial);
        }

        public static EvidenceResponse GetEvidenceResponse(string characterId, string clueId, int stage)
        {
            return GetEvidenceResponse(characterId, clueId, (CharacterStage)stage);
        }

        public static EvidenceResponse GetEvidenceResponse(string characterId, string clueId, CharacterStage stage)
        {
            EvidenceResponse best = null;
            EvidenceResponse fallback = null;

            for (int i = 0; i < EvidenceResponses.Length; i++)
            {
                EvidenceResponse response = EvidenceResponses[i];
                if (response.CharacterId != characterId || response.ClueId != clueId)
                {
                    continue;
                }

                if (fallback == null)
                {
                    fallback = response;
                }

                if (response.Stage <= (int)stage && (best == null || response.Stage > best.Stage))
                {
                    best = response;
                }
            }

            return best ?? fallback;
        }

        public static bool AreMainTopicsAsked(GameState state, string characterId)
        {
            if (state == null)
            {
                return false;
            }

            for (int i = 0; i < MainTopicIds.Length; i++)
            {
                if (!state.HasTopic(characterId, MainTopicIds[i]))
                {
                    return false;
                }
            }

            return true;
        }

        public static CharacterTopic[] GetTopicsForDossier(string characterId)
        {
            return GetTopics(characterId);
        }

        public static bool IsContradictionCandidate(GameState state, ContradictionDefinition contradiction)
        {
            if (state == null || contradiction == null)
            {
                return false;
            }

            if (contradiction.RequiresBodyFound && state.BodyPhase != BodyState.BodyFound)
            {
                return false;
            }

            if (!string.IsNullOrEmpty(contradiction.RequiresClueId) && !state.HasClue(contradiction.RequiresClueId))
            {
                return false;
            }

            if (!string.IsNullOrEmpty(contradiction.RequiresSecondClueId) && !state.HasClue(contradiction.RequiresSecondClueId))
            {
                return false;
            }

            if (!string.IsNullOrEmpty(contradiction.FactClueId) && !state.HasClue(contradiction.FactClueId))
            {
                return false;
            }

            if (!string.IsNullOrEmpty(contradiction.PresentationClueId) && !state.HasClue(contradiction.PresentationClueId))
            {
                return false;
            }

            if (!string.IsNullOrEmpty(contradiction.ClaimCharacterId) &&
                !string.IsNullOrEmpty(contradiction.ClaimTopicId) &&
                !state.HasTopic(contradiction.ClaimCharacterId, contradiction.ClaimTopicId))
            {
                return false;
            }

            if (!string.IsNullOrEmpty(contradiction.ClaimId) &&
                !state.HasClaim(contradiction.ClaimCharacterId, contradiction.ClaimId))
            {
                return false;
            }

            if (!string.IsNullOrEmpty(contradiction.SecondCharacterId) &&
                !string.IsNullOrEmpty(contradiction.SecondTopicId) &&
                !state.HasTopic(contradiction.SecondCharacterId, contradiction.SecondTopicId))
            {
                return false;
            }

            if (!string.IsNullOrEmpty(contradiction.RequiresSecondCharacterId) &&
                !string.IsNullOrEmpty(contradiction.RequiresSecondTopicId) &&
                !state.HasTopic(contradiction.RequiresSecondCharacterId, contradiction.RequiresSecondTopicId))
            {
                return false;
            }

            if (contradiction.RequiredFactIds != null)
            {
                for (int i = 0; i < contradiction.RequiredFactIds.Length; i++)
                {
                    if (!state.HasFact(contradiction.RequiredFactIds[i]))
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        public static bool IsContradictionAvailable(GameState state, ContradictionDefinition contradiction)
        {
            return state != null && contradiction != null && state.HasEstablishedContradiction(contradiction.Id);
        }

        public static int CountAvailableContradictions(GameState state)
        {
            return CountEstablishedContradictions(state);
        }

        public static int CountEstablishedContradictions(GameState state)
        {
            if (state == null)
            {
                return 0;
            }

            int count = 0;
            for (int i = 0; i < Contradictions.Length; i++)
            {
                ContradictionDefinition contradiction = Contradictions[i];
                if (contradiction.Kind == ContradictionKind.Strict &&
                    state.HasEstablishedContradiction(contradiction.Id))
                {
                    count++;
                }
            }

            return count;
        }

        public static int CountEstablishedGroups(GameState state)
        {
            if (state == null)
            {
                return 0;
            }

            var groups = new HashSet<string>();
            for (int i = 0; i < Contradictions.Length; i++)
            {
                ContradictionDefinition contradiction = Contradictions[i];
                if (contradiction.Kind != ContradictionKind.Strict ||
                    !state.HasEstablishedContradiction(contradiction.Id))
                {
                    continue;
                }

                groups.Add(string.IsNullOrEmpty(contradiction.DependenceGroupId)
                    ? contradiction.Id
                    : contradiction.DependenceGroupId);
            }

            return groups.Count;
        }

        public static bool HasTwoSourceTypes(GameState state)
        {
            if (state == null)
            {
                return false;
            }

            var types = new HashSet<SourceType>();
            for (int i = 0; i < Contradictions.Length; i++)
            {
                ContradictionDefinition contradiction = Contradictions[i];
                if (contradiction.Kind == ContradictionKind.Strict &&
                    state.HasEstablishedContradiction(contradiction.Id))
                {
                    types.Add(contradiction.SourceType);
                }
            }

            return types.Count >= 2;
        }

        public static bool CanAccuse(GameState state)
        {
            return state != null &&
                   state.BodyFound &&
                   state.FullInterviewCount >= 3 &&
                   state.HasFullInterview("elena") &&
                   CountEstablishedContradictions(state) >= 2 &&
                   CountEstablishedGroups(state) >= 2 &&
                   HasTwoSourceTypes(state);
        }

        public static bool CanPlayCoda2(GameState state, string characterId, CharacterTopic topic)
        {
            if (state == null || topic == null || string.IsNullOrEmpty(topic.CodaStage2))
            {
                return false;
            }

            if (state.GetCharacterStage(characterId) < topic.Coda2MinStage)
            {
                return false;
            }

            if (!string.IsNullOrEmpty(topic.Coda2RequiredContradictionId) &&
                !state.HasEstablishedContradiction(topic.Coda2RequiredContradictionId))
            {
                return false;
            }

            if (!string.IsNullOrEmpty(topic.Coda2RequiredTopicId) &&
                !HasTopicRef(state, characterId, topic.Coda2RequiredTopicId))
            {
                return false;
            }

            if (!string.IsNullOrEmpty(topic.Coda2RequiredClueId) &&
                !state.HasClue(topic.Coda2RequiredClueId))
            {
                return false;
            }

            if (!string.IsNullOrEmpty(topic.Coda2RequiredFactId) &&
                !state.HasFact(topic.Coda2RequiredFactId))
            {
                return false;
            }

            return true;
        }

        public static string GetTopicCoda(GameState state, string characterId, CharacterTopic topic)
        {
            if (state == null || topic == null)
            {
                return null;
            }

            CharacterStage stage = state.GetCharacterStage(characterId);
            if (CanPlayCoda2(state, characterId, topic))
            {
                return topic.CodaStage2;
            }

            if (stage >= CharacterStage.Initial)
            {
                return topic.CodaStage1;
            }

            return null;
        }

        public static string GetClueDescription(GameState state, ClueDefinition clue)
        {
            if (clue == null)
            {
                return string.Empty;
            }

            if (state == null)
            {
                return clue.Description;
            }

            string note = null;
            switch (clue.Id)
            {
                case "CL_03":
                    if (state.HasFact("pavel_tea_known"))
                    {
                        note = "Павел сообщил: он пил из этой чашки около 20:00 и ушёл примерно в 20:10.";
                    }
                    break;
                case "CL_05":
                    if (state.HasFact("nina_note_received"))
                    {
                        note = "Нина подтвердила: она получила записку и поднялась в кабинет около 21:00.";
                    }
                    break;
                case "CL_06":
                    if (state.HasFact("elena_finance_known"))
                    {
                        note = "Елена подтвердила: счёт Е.Р. принадлежит ей; переводы объяснены семейными и бракоразводными договорённостями.";
                    }
                    break;
                case "CL_07":
                    if (state.HasFact("elena_initials_confirmed"))
                    {
                        note = "Е.Р. — инициалы Елены. Запись фиксирует аккаунт, но не физическое лицо у панели.";
                    }
                    break;
                case "CL_08":
                    if (state.HasFact("elena_initials_confirmed"))
                    {
                        note = "Е.Р. — Елена. Отдельный ключ кабинета записан за Н.Б. — Ниной.";
                    }
                    if (state.HasFact("nina_key_taken"))
                    {
                        note = (note == null ? string.Empty : note + "\n") +
                               "Нина подтвердила: она брала ключ кабинета и вернула его в 21:08.";
                    }
                    break;
                case "CL_09":
                    if (state.HasFact("nina_relationship_known"))
                    {
                        note = "Нина отрицает, что брала статуэтку. Шкаф хозяйственный, не личное хранилище.";
                    }
                    break;
                case "CL_10":
                    if (state.HasFact("elena_phone_known"))
                    {
                        note = "Елена подтвердила, что телефон её; сообщение связано с разводом и имуществом.";
                    }
                    break;
                case "CL_12":
                    if (state.HasFact("gleb_storage_day"))
                    {
                        note = "Глеб признал: днём он был в подсобке и потерял запонку.";
                    }
                    break;
                case "CL_13":
                    if (state.HasFact("elena_initials_confirmed"))
                    {
                        note = "Подписи Е.Р. принадлежат Елене; визуальное сходство с запиской не является экспертизой.";
                    }
                    break;
                case "CL_14":
                    if (state.HasFact("pavel_call_known"))
                    {
                        note = "Павел признал звонок в 21:02 и просьбу подтвердить алиби Елены.";
                    }
                    break;
            }

            return string.IsNullOrEmpty(note) ? clue.Description : clue.Description + "\n\n" + note;
        }

        public static string GetDossierMotive(GameState state, CharacterDefinition character)
        {
            if (state == null || character == null)
            {
                return "Пока не установлено.";
            }

            switch (character.Id)
            {
                case "gleb":
                    if (state.HasFact("gleb_inheritance_known") || state.HasTopic("gleb", "relationship"))
                    {
                        return "Наследство: ждал пересмотра завещания — со слов Глеба.";
                    }
                    break;
                case "elena":
                    if (state.HasFact("elena_finance_known"))
                    {
                        return "Развод, деньги и наследство. Переводы на счёт Е.Р. — по документам и словам Елены.";
                    }
                    if (state.HasFact("elena_phone_known") || state.HasTopic("elena", "phone"))
                    {
                        return "Развод — со слов Елены; финансовые мотивы проверяются по документам.";
                    }
                    break;
                case "pavel":
                    if (state.HasClue("CL_11") || state.HasTopic("pavel", "debt"))
                    {
                        return "Крупный долг Виктору — по расписке и словам Павла.";
                    }
                    break;
                case "nina":
                    if (state.HasFact("nina_mother_known"))
                    {
                        return "Многолетняя личная обида на хозяина; подробности не установлены.";
                    }
                    return "Отношения с хозяином — подробности не установлены.";
            }

            return "Пока не установлено.";
        }

        public static string GetDossierAlibi(GameState state, CharacterDefinition character)
        {
            if (state == null || character == null)
            {
                return "Пока не установлено.";
            }

            if (!state.HasTopic(character.Id, "alibi"))
            {
                return "Пока не установлено.";
            }

            switch (character.Id)
            {
                case "gleb": return "Утверждает, что был в библиотеке и не выходил.";
                case "elena": return "Утверждает, что была в зимнем саду до 21:10.";
                case "pavel": return "Утверждает, что ушёл около 20:10.";
                case "nina": return "Утверждает, что была на кухне и не поднималась наверх.";
                default: return character.Alibi;
            }
        }

        public static string GetDossierStatus(GameState state, CharacterDefinition character)
        {
            if (state == null || character == null)
            {
                return "НЕ ДОПРОШЕН";
            }

            if (state.HasFullInterview(character.Id))
            {
                return "ДОПРОШЕН";
            }

            return state.HasTalkedTo(character.Id) ? "ДОПРОС НАЧАТ" : "НЕ ДОПРОШЕН";
        }

        public static DialogueLine[] BuildCorrectEnding(GameState state)
        {
            var lines = new List<DialogueLine>();
            lines.Add(new DialogueLine("Детектив",
                "Елена. Ваша версия не объясняет всё, что я обнаружил. Я не буду выдавать один предмет за доказательство. Я покажу, как сходятся доступ, время, ваши слова и чужие показания.",
                "detective", "thoughtful"));

            if (state == null || state.HasClue("CL_08"))
            {
                lines.Add(new DialogueLine("Детектив",
                    "В журнале мастер-ключ служебной подсобки записан за Е.Р. в 20:39, отметки о возврате нет. Это отдельный ключ от ключа Нины, который открывает кабинет.",
                    "detective", "thoughtful"));
            }

            if (state == null || (state.HasClue("CL_07") && state.HasFact("elena_initials_confirmed")))
            {
                lines.Add(new DialogueLine("Детектив",
                    "В 20:49 камера коридора отключилась через аккаунт Е.Р. и оставалась выключенной до 21:06. Это не доказывает, кто нажал кнопку, но совпадает с периодом, когда кто-то мог пройти незамеченным.",
                    "detective", "thoughtful"));
            }

            if (state == null || state.HasClue("CL_14"))
            {
                lines.Add(new DialogueLine("Детектив",
                    "В 20:58 вы позвонили адвокату. В 21:02 — Павлу. Это раньше, чем я нашёл тело.",
                    "detective", "thoughtful"));
            }

            if (state == null || (state.HasClue("CL_10") && state.HasFact("elena_phone_known")))
            {
                lines.Add(new DialogueLine("Детектив",
                    "На телефоне было сообщение адвокату: «После вечера я всё получу». Это не признание, но это ваш финансовый мотив.",
                    "detective", "thoughtful"));
            }

            if (state == null || (state.HasClue("CL_06") && state.HasFact("elena_finance_known")))
            {
                lines.Add(new DialogueLine("Детектив",
                    "Переводы на счёт Е.Р. существовали регулярно. Вы объяснили их семейными и бракоразводными договорённостями; сумма и время совпадают с конфликтом вокруг развода и наследства.",
                    "detective", "thoughtful"));
            }

            if (state == null || (state.HasClue("CL_05") && state.HasFact("nina_note_received")))
            {
                string noteLine = "Нина получила записку и поднялась к кабинету около девяти.";
                if (state == null || state.HasClue("CL_13"))
                {
                    noteLine += " Подпись в домовой книге визуально похожа на почерк записки; это повод спросить, кто её отправил.";
                }

                lines.Add(new DialogueLine("Детектив", noteLine, "detective", "thoughtful"));
            }

            if (state == null || state.HasClue("CL_09"))
            {
                lines.Add(new DialogueLine("Детектив",
                    "Статуэтку нашли в хозяйственном шкафу Нины. На основании тёмное пятно, но я не буду называть его кровью без экспертизы. Расположение шкафа не доказывает, кто положил предмет.",
                    "detective", "thoughtful"));
            }

            if (state == null || (state.HasTopic("nina", "note") && state.HasEstablishedContradiction("gleb_corridor")))
            {
                lines.Add(new DialogueLine("Детектив",
                    "Глеб сказал, что видел, как вы выходили из подсобки. Нина встретила его у служебного коридора около девяти. Оба скрывали свой маршрут, но их слова сходятся на вашем.",
                    "detective", "thoughtful"));
            }

            if (state == null || state.HasFact("nina_note_received"))
            {
                lines.Add(new DialogueLine("Детектив",
                    "Нина получила записку, поднялась в кабинет и вернула ключ в 21:08. Её ключ открывал кабинет, а не подсобку.",
                    "detective", "thoughtful"));
            }

            if (state == null || state.HasClue("CL_09"))
            {
                lines.Add(new DialogueLine("Елена", "Это её шкаф. Её ключ. Вы ничего не докажете.", "elena", "cold"));
            }

            string keyLine;
            if (state != null && state.HasFact("master_key_handed_to_detective"))
            {
                keyLine = "Вы взяли мастер-ключ в 20:39 и отдали его мне только после того, как я попросил. В 20:50 он был у вас.";
            }
            else if (state != null && state.HasClue("CL_08") && state.HasFact("elena_initials_confirmed"))
            {
                keyLine = "У Нины был ключ от кабинета. Но служебная дверь открывается только мастер-ключом. В журнале он записан за вами.";
            }
            else if (state != null && (state.HasTopic("nina", "keys") || state.HasClue("CL_08")))
            {
                keyLine = "У Нины был ключ от кабинета. Но служебная дверь открывается только мастер-ключом.";
            }
            else
            {
                keyLine = "Служебная дверь открывается только мастер-ключом.";
            }

            lines.Add(new DialogueLine("Детектив", keyLine, "detective", "thoughtful"));
            lines.Add(new DialogueLine("Елена",
                "Виктор хотел изменить всё — наш брак, деньги, наследство. Вы можете назвать это мотивом. Но мотив не доказывает, что я убила его.",
                "elena", "cold"));
            lines.Add(new DialogueLine("Детектив", "Поэтому вы решили, что он исчезнет первым.", "detective", "neutral"));

            lines.Add(new DialogueLine("Марк", "СТОП! СНЯТО! Всем оставаться на местах!", "director", "serious"));
            lines.Add(new DialogueLine("Детектив", "Не двигайтесь. Что здесь происходит?", "detective", "surprised"));
            lines.Add(new DialogueLine("Марк", "Андрей! Андрей, вставай! Это уже не смешно!", "director", "scared"));
            lines.Add(new DialogueLine("Детектив", "Он не встанет.", "detective", "thoughtful"));
            lines.Add(new DialogueLine("Марк", "Манекен должен был быть в чехле! Кто положил туда Андрея?!", "director", "angry"));
            lines.Add(new DialogueLine("Елена", "Манекен стоял в подсобке. В чехле лежал Андрей.", "elena", "cold"));
            lines.Add(new DialogueLine("Детектив",
                "Значит, тело в чехле должно было быть манекеном. А оказалось настоящим.",
                "detective", "surprised"));
            lines.Add(new DialogueLine("Елена", "Его настоящее имя — Андрей Князев. Виктор — имя его персонажа в фильме.", "elena", "cold"));
            lines.Add(new DialogueLine("Елена", "Андрей был моим мужем. И я играла его жену.", "elena", "cold"));
            lines.Add(new DialogueLine("Нина",
                "В фильме я была только домработницей. Но на самом деле я была его дочерью. Андрей был моим отцом. Я думала, что никто этого не знал. Он никогда не признавал меня перед другими.",
                "nina", "tearful"));
            lines.Add(new DialogueLine("Елена", "Я знала. Я всегда знала, кто ты.", "elena", "cold"));
            lines.Add(new DialogueLine("Детектив",
                "Значит, часть происходившего была фильмом. Но родство Нины с Андреем — не сценарий. Это правда.",
                "detective", "thoughtful"));
            lines.Add(new DialogueLine("Детектив", "Камеры. Свет. Люди за кадром. Весь дом — площадка.", "detective", "surprised"));
            lines.Add(new DialogueLine("Елена",
                "Вы всё ещё играете, детектив. А я — нет. Кто-то должен был доиграть до конца.",
                "elena", "triumphant"));
            lines.Add(new DialogueLine("Марк", "Свет! Не снимайте это. Выключите камеру!", "director", "angry"));
            lines.Add(new DialogueLine("Детектив", "Слишком поздно. Это уже не сценарий.", "detective", "neutral"));
            lines.Add(new DialogueLine("Детектив", "Андрей Князев мёртв. По-настоящему.", "detective", "neutral"));
            lines.Add(new DialogueLine("РАЦИЯ", "Единица, уточнение по вашему выезду: вызов поступил с Заречной, 71. У вас записан 17."));
            lines.Add(new DialogueLine("Детектив", "Я на Заречной, 17. Я приехал не в тот дом.", "detective", "thoughtful"));
            lines.Add(new DialogueLine("Марк", "Вы не консультант?", "director", "scared"));
            lines.Add(new DialogueLine("Детектив", "Я детектив. И у вас труп.", "detective", "neutral"));
            lines.Add(new DialogueLine("", "Свет на площадке гаснет. В тишине слышно, как подъезжает полиция."));
            return lines.ToArray();
        }

        public static DialogueLine[] BuildWrongEnding(GameState state, CharacterDefinition accused)
        {
            string id = accused != null ? accused.Id : string.Empty;
            string name = accused != null ? accused.Name : "подозреваемый";
            bool female = id == "nina" || id == "elena";
            string denial = female ? "Я не убивала его." : "Я не убивал его.";
            string expression = id == "gleb"
                ? "angry"
                : id == "elena"
                    ? "cold"
                    : id == "pavel"
                        ? "panic"
                        : "tearful";

            var lines = new List<DialogueLine>
            {
                new DialogueLine("Детектив", name + ". Вы убили Виктора Рудина.", "detective", "thoughtful"),
                new DialogueLine(name, denial, accused != null ? accused.Id : null, expression)
            };

            switch (id)
            {
                case "gleb":
                    if (state == null || state.HasTopic("gleb", "inheritance") || state.HasTopic("gleb", "relationship"))
                    {
                        lines.Add(new DialogueLine("Детектив",
                            "Вы ждали наследство. Вы поссорились с братом.",
                            "detective", "neutral"));
                    }
                    if (state == null || state.HasClue("CL_12"))
                    {
                        lines.Add(new DialogueLine("Детектив",
                            "Ваша запонка осталась на манекене в подсобке.",
                            "detective", "neutral"));
                    }
                    lines.Add(new DialogueLine("Глеб", "Запонку я потерял днём. Я был в подсобке, но не вечером.", "gleb", "angry"));
                    if (state == null || state.HasTopic("nina", "note"))
                    {
                        lines.Add(new DialogueLine("Детектив",
                            "Вы сказали, что не выходили из библиотеки. Нина видела вас у служебного коридора.",
                            "detective", "neutral"));
                    }
                    lines.Add(new DialogueLine("Глеб", "Нина могла ошибиться. Я не убивал.", "gleb", "angry"));
                    lines.Add(new DialogueLine("",
                        "Версия объясняла наследство и ложь об алиби, но не связывала Глеба с телом в момент смерти."));
                    break;
                case "pavel":
                    if (state == null || state.HasClue("CL_11") || state.HasTopic("pavel", "debt"))
                    {
                        lines.Add(new DialogueLine("Детектив",
                            "Вы должны Виктору. Документ показывает крупный непогашенный остаток.",
                            "detective", "neutral"));
                    }
                    if (state == null || state.HasClue("CL_03") || state.HasTopic("pavel", "tea"))
                    {
                        lines.Add(new DialogueLine("Детектив",
                            "Вы были в кабинете и пили чай. Но это было до предполагаемого времени смерти.",
                            "detective", "neutral"));
                    }
                    if (state == null || state.HasClue("CL_14"))
                    {
                        lines.Add(new DialogueLine("Детектив",
                            "Вы скрыли звонок Елены в 21:02.",
                            "detective", "neutral"));
                    }
                    lines.Add(new DialogueLine("Павел", "Долг — не приговор. Звонок был её, не мой.", "pavel", "panic"));
                    lines.Add(new DialogueLine("",
                        "Долг и скрытый разговор делали версию возможной, но найденные материалы не ставили Павла в подсобку в нужное время."));
                    break;
                case "nina":
                    if (state == null || state.HasTopic("nina", "relationship") || state.HasTopic("nina", "mother"))
                    {
                        lines.Add(new DialogueLine("Детектив",
                            "У вас был личный мотив. Вы годами оставались в положении домработницы.",
                            "detective", "neutral"));
                    }
                    if (state == null || state.HasClue("CL_08") || state.HasTopic("nina", "keys"))
                    {
                        lines.Add(new DialogueLine("Детектив",
                            "Вы взяли ключ от кабинета и скрыли, что поднимались наверх.",
                            "detective", "neutral"));
                    }
                    if (state == null || state.HasClue("CL_09"))
                    {
                        lines.Add(new DialogueLine("Детектив",
                            "Статуэтка с тёмным пятном найдена в хозяйственном шкафу.",
                            "detective", "neutral"));
                    }
                    lines.Add(new DialogueLine("Нина", "Ключ я вернула. Статуэтку мне подбросили. Я поднялась, но не входила.", "nina", "tearful"));
                    lines.Add(new DialogueLine("",
                        "Найденные факты складывались в удобную версию, но не объясняли, кто ещё мог войти в подсобку."));
                    break;
                default:
                    lines.Add(new DialogueLine("Детектив", "Улики указывают на вас. Я не вижу другой версии.", "detective", "neutral"));
                    lines.Add(new DialogueLine(name, "Вы ошибаетесь. Это не я.", accused != null ? accused.Id : null, expression));
                    break;
            }

            lines.Add(new DialogueLine("Детектив", "Тогда объясните мне, почему вы лгали.", "detective", "neutral"));
            lines.Add(new DialogueLine(name, "Вы ошибаетесь. Это не я.", accused != null ? accused.Id : null, expression));
            lines.Add(new DialogueLine("", "Ответа нет. В комнате становится слишком тихо."));
            lines.Add(new DialogueLine("", "Вы арестовали не того. Настоящий убийца остался в доме."));
            lines.Add(new DialogueLine("", "Чёрный экран."));
            return lines.ToArray();
        }

        public static string BuildCorrectPostscript(GameState state)
        {
            return "Елена Князева задержана. Смерть Андрея Князева признана убийством. " +
                   "Производство фильма «Последний гость» остановлено. " +
                   "Нина Белова дала показания. Выяснилось, что она действительно работала домработницей в доме Андрея и была его внебрачной дочерью. " +
                   "В фильме она появлялась только как домработница; сценарий не содержал линии о её родстве с Виктором. " +
                   "О биологическом родстве знали Андрей, Нина и Елена. Елена знала о родстве и намеренно направила подозрение на Нину. " +
                   "Елена была женой Андрея и играла жену Виктора. " +
                   "Исполнители ролей Глеба и Павла были допрошены и отпущены после дачи показаний; их реальные имена и биографии не раскрываются. " +
                   "Марк передал материалы производства следствию. " +
                   "Нина сама решает, оставаться ли ей в доме. " +
                   "Вызов поступил с Заречной, 71; детектив записал 17. Дело об убийстве в доме 17 раскрыто.";
        }

        public static string BuildWrongPostscript(GameState state)
        {
            return "Обвинение против выбранного подозреваемого не подтвердилось. " +
                   "Следствие не смогло установить, кто убил Виктора Рудина. " +
                   "Ваше решение закрыло эту линию расследования, но не ответило на главный вопрос. " +
                   "Дело осталось нераскрытым. Настоящий убийца не найден.";
        }

        private static ClueDefinition Clue(
            string id,
            string title,
            string description,
            string locationId,
            bool mandatory,
            SourceType sourceType,
            params string[] rawFactIds)
        {
            return new ClueDefinition
            {
                Id = id,
                Title = title,
                Description = description,
                LocationId = locationId,
                Mandatory = mandatory,
                SourceType = sourceType,
                RawFactIds = rawFactIds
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
                Lines = lines,
                Stage = 0
            };
        }

        private static EvidenceResponse UnlockResponse(
            string characterId,
            string clueId,
            string speaker,
            string unlockTopicId,
            params string[] lines)
        {
            return new EvidenceResponse
            {
                CharacterId = characterId,
                ClueId = clueId,
                Speaker = speaker,
                Lines = lines,
                Stage = 0,
                UnlocksTopicId = unlockTopicId
            };
        }

        private static EvidenceResponse UnlockClaimResponse(
            string characterId,
            string clueId,
            string claimId,
            string speaker,
            string unlockTopicId,
            params string[] lines)
        {
            return new EvidenceResponse
            {
                CharacterId = characterId,
                ClueId = clueId,
                Speaker = speaker,
                Lines = lines,
                Stage = 0,
                UnlocksTopicId = unlockTopicId,
                ClaimId = claimId
            };
        }

        private static EvidenceResponse ClaimResponse(
            string characterId,
            string clueId,
            string claimId,
            string speaker,
            params string[] lines)
        {
            return new EvidenceResponse
            {
                CharacterId = characterId,
                ClueId = clueId,
                Speaker = speaker,
                Lines = lines,
                Stage = 0,
                ClaimId = claimId
            };
        }

        private static EvidenceResponse StagedClaimResponse(
            string characterId,
            string clueId,
            int stage,
            string claimId,
            string speaker,
            params string[] lines)
        {
            return new EvidenceResponse
            {
                CharacterId = characterId,
                ClueId = clueId,
                Speaker = speaker,
                Lines = lines,
                Stage = stage,
                ClaimId = claimId
            };
        }

        private static EvidenceResponse StagedResponse(
            string characterId,
            string clueId,
            int stage,
            string speaker,
            params string[] lines)
        {
            return new EvidenceResponse
            {
                CharacterId = characterId,
                ClueId = clueId,
                Speaker = speaker,
                Lines = lines,
                Stage = stage
            };
        }
    }
}
