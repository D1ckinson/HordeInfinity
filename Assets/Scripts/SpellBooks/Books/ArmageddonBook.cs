using Assets.Scripts.CharactersLogic.GeneralLogic;
using Assets.Scripts.CharactersLogic.HeroLogic;
using Assets.Scripts.SpellBooks.Base;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Scripts.SpellBooks.Books
{
    public class ArmageddonBook : SpellBook
    {
        private const int MaxTargetsCount = 70;

        private readonly Collider[] _enemy = new Collider[MaxTargetsCount];

        [SerializeField][Min(1f)] private float _damage = 1000f;
        [SerializeField][Min(1f)] private float _range = 100f;
        [SerializeField] private LayerMask _layerMask;
        [SerializeField] private ParticleSystem _effectPrefab;

        private ParticleSystem _effect;

        private void Awake()
        {
            _effect = _effectPrefab.Instantiate(false);
        }

        protected override void Apply(HeroComponents hero)
        {
            _effect.SetActive(true);
            _effect.PlayIn(hero.transform.position);

            int count = Physics.OverlapSphereNonAlloc(hero.transform.position, _range, _enemy, _layerMask);

            for (int i = Constants.Zero; i < count; i++)
            {
                if (_enemy[i].TryGetComponent(out Health health))
                {
                    health.TakeDamage(_damage);
                }
            }

            this.SetActive(false);
        }
    }
}
