using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.AbilitySystem.Abilities;
using Assets.Scripts.Core;
using Assets.Scripts.Data.Base;
using Assets.Scripts.LootSystem;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Scripts.AbilitySystem.Base
{
    public class AbilityFactory
    {
        private readonly Dictionary<AbilityType, AbilityConfig> _configs;
        private readonly Dictionary<AbilityType, Func<Ability>> _createFunctions;
        private readonly Transform _hero;
        private readonly Transform _heroCenter;
        private readonly Dictionary<AbilityType, int> _abilityUnlockLevel;
        private readonly LootSpawner _lootSpawner;
        private readonly Animator _animator;
        private readonly ITimeService _timeService;
        private readonly BattleMetrics _battleMetrics;

        public AbilityFactory(
            AbilityConfig[] configs,
            Transform hero,
            Transform heroCenter,
            Dictionary<AbilityType, int> abilityUnlockLevel,
            BattleMetrics battleMetrics,
            LootSpawner lootSpawner,
            Animator animator,
            ITimeService timeService)
        {
            _configs = configs.ThrowIfNullOrEmpty().ToDictionary(config => config.Type);
            _hero = hero.ThrowIfNull();
            _heroCenter = heroCenter.ThrowIfNull();
            _abilityUnlockLevel = abilityUnlockLevel.ThrowIfNull();
            _lootSpawner = lootSpawner.ThrowIfNull();
            _animator = animator.ThrowIfNull();
            _timeService = timeService.ThrowIfNull();
            _battleMetrics = battleMetrics.ThrowIfNull();

            _createFunctions = new()
            {
                [AbilityType.SwordStrike] = CreateSwordStrike,
                [AbilityType.GhostSwords] = CreateGhostSwords,
                [AbilityType.HolyGround] = CreateHolyGround,
                [AbilityType.MidasHand] = CreateMidasHand,
                [AbilityType.Bombard] = CreateBombard,
                [AbilityType.BlackHole] = CreateBlackHole,
                [AbilityType.StoneSpikes] = CreateStoneSpikes,
                [AbilityType.IceStaff] = CreateIceStaff,
                [AbilityType.Shuriken] = CreateShuriken,
                [AbilityType.Fireball] = CreateFireball,
                [AbilityType.WindFlow] = CreateWindFlow,
            };
        }

        public Ability Create(AbilityType abilityType)
        {
            return _createFunctions[abilityType].Invoke();

            switch (abilityType)
            {
                case AbilityType.SwordStrike:
                    return new SwordStrike(_configs[AbilityType.SwordStrike], _abilityUnlockLevel, _heroCenter, _animator, _battleMetrics);
                case AbilityType.GhostSwords:
                    break;
                case AbilityType.HolyGround:
                    break;
                case AbilityType.MidasHand:
                    break;
                case AbilityType.Bombard:
                    break;
                case AbilityType.BlackHole:
                    break;
                case AbilityType.StoneSpikes:
                    break;
                case AbilityType.IceStaff:
                    break;
                case AbilityType.Shuriken:
                    break;
                case AbilityType.Fireball:
                    break;
                case AbilityType.WindFlow:
                    break;
                default:
                    break;
            }
        }

        private SwordStrike CreateSwordStrike()
        {
            return new SwordStrike(_configs[AbilityType.SwordStrike], _abilityUnlockLevel, _heroCenter, _animator, _battleMetrics);
        }

        private Ability CreateGhostSwords()
        {
            return new GhostSwords(_configs[AbilityType.GhostSwords], _abilityUnlockLevel, _heroCenter, _battleMetrics);
        }

        private Ability CreateHolyGround()
        {
            return new HolyGround(_configs[AbilityType.HolyGround], _abilityUnlockLevel, _hero, _timeService, _battleMetrics);
        }

        private Ability CreateMidasHand()
        {
            return new MidasHand(_configs[AbilityType.MidasHand], _abilityUnlockLevel, _heroCenter, _lootSpawner, _battleMetrics);
        }

        private Ability CreateBombard()
        {
            return new Bombard(_configs[AbilityType.Bombard], _abilityUnlockLevel, _heroCenter, _battleMetrics);
        }

        private Ability CreateBlackHole()
        {
            return new BlackHole(_configs[AbilityType.BlackHole], _abilityUnlockLevel, _heroCenter, _timeService, _battleMetrics);
        }

        private Ability CreateStoneSpikes()
        {
            return new StoneSpikes(_configs[AbilityType.StoneSpikes], _abilityUnlockLevel, _hero, _battleMetrics);
        }

        private Ability CreateIceStaff()
        {
            return new IceStaff(_configs[AbilityType.IceStaff], _abilityUnlockLevel, _heroCenter, _battleMetrics);
        }

        private Ability CreateShuriken()
        {
            return new Shuriken(_configs[AbilityType.Shuriken], _abilityUnlockLevel, _heroCenter, _timeService, _battleMetrics);
        }

        private Ability CreateFireball()
        {
            return new Fireball(_configs[AbilityType.Fireball], _abilityUnlockLevel, _heroCenter, _timeService, _battleMetrics);
        }

        private Ability CreateWindFlow()
        {
            return new WindFlow(_configs[AbilityType.WindFlow], _abilityUnlockLevel, _hero, _battleMetrics);
        }
    }
}