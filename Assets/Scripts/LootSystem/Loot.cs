using UnityEngine;

namespace Assets.Scripts.LootSystem
{
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(SphereCollider))]
    public class Loot : MonoBehaviour
    {
        [field: SerializeField][field: Min(1)] public int Value { get; private set; } = 1;

        [field: SerializeField] public LootType Type { get; private set; }

        public Rigidbody Rigidbody { get; private set; }

        private void Awake()
        {
            Rigidbody = GetComponent<Rigidbody>();
        }

        private void OnDisable()
        {
            Rigidbody.velocity = Vector3.zero;
        }
    }
}
