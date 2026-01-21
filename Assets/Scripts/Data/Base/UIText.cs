using System.Collections.Generic;
using Assets.Scripts.AbilitySystem.Base;
using Assets.Scripts.AbilitySystem.StatTypes;
using Assets.Scripts.BuffSystem.Base;
using YG;

namespace Assets.Scripts.Data.Base
{
    public static class UIText
    {
        private const string Russian = "ru";
        private const string English = "en";
        private const string Turkish = "tr";

        private static Dictionary<AbilityType, string> _abilityName;
        private static Dictionary<BuffType, string> _buffName;
        private static Dictionary<BuffType, string> _buffStatDescription;
        private static Dictionary<FloatStatType, string> _floatStatName;
        private static Dictionary<IntStatType, string> _intStatName;
        private static Dictionary<BoolStatType, string> _boolStatName;

        static UIText()
        {
            switch (YG2.envir.language)
            {
                case Russian:
                    FillRu();
                    break;
                case English:
                    FillEn();
                    break;
                case Turkish:
                    FillTr();
                    break;
                default:
                    FillEn();
                    break;
            }
        }

        public static string LevelMax { get; private set; }

        public static string LevelCut { get; private set; }

        public static string Level { get; private set; }

        public static string Play { get; private set; }

        public static string Shop { get; private set; }

        public static string Upgrade { get; private set; }

        public static string Leaderboard { get; private set; }

        public static string Earned { get; private set; }

        public static string YourTime { get; private set; }

        public static string Minutes { get; private set; }

        public static string Continue { get; private set; }

        public static string MenuText { get; private set; }

        public static string PersonalBest { get; private set; }

        public static string Tip { get; private set; }

        public static string Leaders { get; private set; }

        public static string ChoseAbility { get; private set; }

        public static string Reroll { get; internal set; }

        public static string TakeAll { get; internal set; }

        public static IReadOnlyDictionary<AbilityType, string> AbilityName => _abilityName;

        public static IReadOnlyDictionary<BuffType, string> BuffName => _buffName;

        public static IReadOnlyDictionary<BuffType, string> BuffStatDescription => _buffStatDescription;

        public static IReadOnlyDictionary<FloatStatType, string> FloatStatName => _floatStatName;

        public static IReadOnlyDictionary<IntStatType, string> IntStatName => _intStatName;

        public static IReadOnlyDictionary<BoolStatType, string> BoolStatName => _boolStatName;

        private static void FillRu()
        {
            LevelMax = "Макс";
            LevelCut = "Ур";
            Level = "Уровень";
            Play = "Играть";
            Shop = "Магазин";
            Upgrade = "Улучшить";
            Leaderboard = "Таблица лидеров";
            Earned = "Заработано";
            YourTime = "Ваше время";
            Minutes = "Минут";
            Continue = "Продолжить";
            MenuText = "Меню";
            PersonalBest = "Личный рекорд";
            Leaders = "Лидеры";
            ChoseAbility = "Выберите способность";
            Tip = "Нанесите достаточно урона, чтобы разблокировать стартовую способность";
            Reroll = "Обновить";
            TakeAll = "Взять все";

            _abilityName = new()
            {
                [AbilityType.SwordStrike] = "Удар мечом",
                [AbilityType.GhostSwords] = "Призрачные мечи",
                [AbilityType.HolyGround] = "Святая земля",
                [AbilityType.MidasHand] = "Рука Мидаса",
                [AbilityType.Bombard] = "Бомбарда",
                [AbilityType.BlackHole] = "Черная дыра",
                [AbilityType.StoneSpikes] = "Каменные иглы",
                [AbilityType.IceStaff] = "Ледяной посох",
                [AbilityType.Shuriken] = "Сюрикен",
                [AbilityType.Fireball] = "Огненный шар",
                [AbilityType.WindFlow] = "Поток ветра",
            };

            _buffName = new()
            {
                [BuffType.HealthBuff] = "Усиление Здоровья",
                [BuffType.RegenerationBuff] = "Усиление Регенерации",
                [BuffType.DamageBuff] = "Усиление Урона",
                [BuffType.CooldownBuff] = "Усиление Перезарядки",
                [BuffType.SpeedBuff] = "Усиление Скорости",
                [BuffType.ExtractionBuff] = "Усиление Добычи",
                [BuffType.KnowledgeBuff] = "Усиление Знания",
                [BuffType.CollectionBuff] = "Усиление Сбора",
                [BuffType.ArmorBuff] = "Усиление Брони",
            };

            _buffStatDescription = new()
            {
                [BuffType.HealthBuff] = "Здоровье",
                [BuffType.RegenerationBuff] = "Регенерация",
                [BuffType.DamageBuff] = "Урон способностей",
                [BuffType.CooldownBuff] = "Перезарядка способностей",
                [BuffType.SpeedBuff] = "Скорость движения",
                [BuffType.ExtractionBuff] = "Получаемое золото",
                [BuffType.KnowledgeBuff] = "Получаемый опыт",
                [BuffType.CollectionBuff] = "Радиус сбора",
                [BuffType.ArmorBuff] = "Сопротивление урону",
            };

            _floatStatName = new()
            {
                [FloatStatType.Cooldown] = "Перезарядка",
                [FloatStatType.Damage] = "Урон",
                [FloatStatType.HealthPercent] = "Процент от здоровья",
                [FloatStatType.PullForce] = "Сила притяжения",
                [FloatStatType.Range] = "Дальность",
                [FloatStatType.ThrowDistance] = "Дистанция броска",
                [FloatStatType.GoldPercent] = "Процент золота",
            };

            _intStatName = new()
            {
                [IntStatType.ProjectilesCount] = "Количество снарядов",
                [IntStatType.BouncesQuantity] = "Количество отскоков",
                [IntStatType.TargetsCount] = "Количество целей",
            };

            _boolStatName = new()
            {
                [BoolStatType.IsPiercing] = "Пронзание",
            };
        }

        private static void FillEn()
        {
            LevelMax = "Max";
            LevelCut = "Lvl";
            Level = "Level";
            Play = "Play";
            Shop = "Shop";
            Upgrade = "Upgrade";
            Leaderboard = "Leaderboard";
            Earned = "Earned";
            YourTime = "Your time";
            Minutes = "Minutes";
            Continue = "Continue";
            MenuText = "Menu";
            PersonalBest = "Personal best";
            Leaders = "Leaders";
            ChoseAbility = "Choose ability";
            Tip = "Deal enough damage to unlock the starting ability";
            Reroll = "Reroll";
            TakeAll = "Take All";

            _abilityName = new()
            {
                [AbilityType.SwordStrike] = "Sword strike",
                [AbilityType.GhostSwords] = "Ghost swords",
                [AbilityType.HolyGround] = "Holy ground",
                [AbilityType.MidasHand] = "Midas Hand",
                [AbilityType.Bombard] = "Bombard",
                [AbilityType.BlackHole] = "Black hole",
                [AbilityType.StoneSpikes] = "Stone spikes",
                [AbilityType.IceStaff] = "Ice staff",
                [AbilityType.Shuriken] = "Shuriken",
                [AbilityType.Fireball] = "Fireball",
                [AbilityType.WindFlow] = "Wind Flow",
            };

            _buffName = new()
            {
                [BuffType.HealthBuff] = "Health Boost",
                [BuffType.RegenerationBuff] = "Regeneration Boost",
                [BuffType.DamageBuff] = "Damage Boost",
                [BuffType.CooldownBuff] = "Cooldown Boost",
                [BuffType.SpeedBuff] = "Speed Boost",
                [BuffType.ExtractionBuff] = "Extraction Boost",
                [BuffType.KnowledgeBuff] = "Knowledge Boost",
                [BuffType.CollectionBuff] = "Collection Boost",
                [BuffType.ArmorBuff] = "Armor Boost",
            };

            _buffStatDescription = new()
            {
                [BuffType.HealthBuff] = "Health",
                [BuffType.RegenerationBuff] = "Regeneration",
                [BuffType.DamageBuff] = "Ability damage",
                [BuffType.CooldownBuff] = "Ability cooldown",
                [BuffType.SpeedBuff] = "Movement speed",
                [BuffType.ExtractionBuff] = "Gold received",
                [BuffType.KnowledgeBuff] = "Experience received",
                [BuffType.CollectionBuff] = "Collection radius",
                [BuffType.ArmorBuff] = "Damage resistance",
            };

            _floatStatName = new()
            {
                [FloatStatType.Cooldown] = "Cooldown",
                [FloatStatType.Damage] = "Damage",
                [FloatStatType.HealthPercent] = "Percent from health",
                [FloatStatType.PullForce] = "Pull force",
                [FloatStatType.Range] = "Range",
                [FloatStatType.ThrowDistance] = "Throw distance",
                [FloatStatType.GoldPercent] = "Extra gold percent",
            };

            _intStatName = new()
            {
                [IntStatType.ProjectilesCount] = "Projectiles count",
                [IntStatType.BouncesQuantity] = "Bounces quantity",
                [IntStatType.TargetsCount] = "targets count",
            };

            _boolStatName = new()
            {
                [BoolStatType.IsPiercing] = "Piercing",
            };
        }

        private static void FillTr()
        {
            LevelMax = "Maks";
            LevelCut = "Sev";
            Level = "Seviye";
            Play = "Oyna";
            Shop = "Dükkan";
            Upgrade = "Yükselt";
            Leaderboard = "Lider tablosu";
            Earned = "Kazanılan";
            YourTime = "Süreniz";
            Minutes = "Dakika";
            Continue = "Devam et";
            MenuText = "Menü";
            PersonalBest = "Kişisel rekor";
            Leaders = "Liderler";
            ChoseAbility = "Yeteneği seçin";
            Tip = "Başlangıç yeteneğini açmak için yeterli hasar verin";
            Reroll = "Yeniden Seç";
            TakeAll = "Hepsini Al";

            _buffName = new()
            {
                [BuffType.HealthBuff] = "Sağlık Güçlendirme",
                [BuffType.RegenerationBuff] = "Yenilenme Güçlendirme",
                [BuffType.DamageBuff] = "Hasar Güçlendirme",
                [BuffType.CooldownBuff] = "Bekleme Süresi Güçlendirme",
                [BuffType.SpeedBuff] = "Hız Güçlendirme",
                [BuffType.ExtractionBuff] = "Çıkarma Güçlendirme",
                [BuffType.KnowledgeBuff] = "Bilgi Güçlendirme",
                [BuffType.CollectionBuff] = "Toplama Güçlendirme",
                [BuffType.ArmorBuff] = "Zırh Güçlendirme",
            };

            _buffStatDescription = new()
            {
                [BuffType.HealthBuff] = "Sağlık",
                [BuffType.RegenerationBuff] = "Yenilenme",
                [BuffType.DamageBuff] = "Yetenek hasarı",
                [BuffType.CooldownBuff] = "Yetenek bekleme süresi",
                [BuffType.SpeedBuff] = "Hareket hızı",
                [BuffType.ExtractionBuff] = "Alınan altın",
                [BuffType.KnowledgeBuff] = "Alınan deneyim",
                [BuffType.CollectionBuff] = "Toplama yarıçapı",
                [BuffType.ArmorBuff] = "Hasar direnci",
            };


            _abilityName = new()
            {
                [AbilityType.SwordStrike] = "Kılıç darbesi",
                [AbilityType.GhostSwords] = "Hayalet kılıçlar",
                [AbilityType.HolyGround] = "Kutsal zemin",
                [AbilityType.MidasHand] = "Midas'ın eli",
                [AbilityType.Bombard] = "Bombardıman",
                [AbilityType.BlackHole] = "Kara delik",
                [AbilityType.StoneSpikes] = "Taş dikenler",
                [AbilityType.IceStaff] = "Buz asası",
                [AbilityType.Shuriken] = "Şuriken",
                [AbilityType.Fireball] = "Ateş topu",
                [AbilityType.WindFlow] = "Rüzgar akışı",
            };

            _floatStatName = new()
            {
                [FloatStatType.Cooldown] = "Bekleme süresi",
                [FloatStatType.Damage] = "Hasar",
                [FloatStatType.HealthPercent] = "Sağlık yüzdesi",
                [FloatStatType.PullForce] = "Çekme gücü",
                [FloatStatType.Range] = "Menzil",
                [FloatStatType.ThrowDistance] = "Atış mesafesi",
                [FloatStatType.GoldPercent] = "Ekstra altın yüzdesi",
            };

            _intStatName = new()
            {
                [IntStatType.ProjectilesCount] = "Mermi sayısı",
                [IntStatType.BouncesQuantity] = "Sekme sayısı",
                [IntStatType.TargetsCount] = "Hedef sayısı",
            };

            _boolStatName = new()
            {
                [BoolStatType.IsPiercing] = "Kazığa geçme",
            };
        }
    }
}
