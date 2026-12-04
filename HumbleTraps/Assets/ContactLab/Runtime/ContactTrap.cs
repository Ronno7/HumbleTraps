using UnityEngine;

namespace ContactLab
{
    [RequireComponent(typeof(BoxCollider), typeof(Rigidbody))]
    public sealed class ContactTrap : MonoBehaviour
    {
        [SerializeField, Min(1)] private int damage = 25;

        private void OnTriggerEnter(Collider other)
        {
            ApplyContact(other.GetComponentInParent<IDamageable>());
        }

        public void ApplyContact(IDamageable target)
        {
            target?.TakeDamage(damage);
        }
    }
}
