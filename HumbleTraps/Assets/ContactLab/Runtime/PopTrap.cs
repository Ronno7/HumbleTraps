using UnityEngine;

namespace ContactLab
{
    [RequireComponent(typeof(BoxCollider), typeof(Rigidbody))]
    public sealed class PopTrap : MonoBehaviour
    {
        [SerializeField, Min(1)] private int damage = 15;
        [SerializeField] private Material spentColor;
        private bool spent;

        private void OnTriggerEnter(Collider other)
        {
            ApplyContact(other.GetComponentInParent<IDamageable>());
        }

        public void ApplyContact(IDamageable target)
        {
            if (spent || target == null)
                return;

            spent = true;
            if (spentColor != null)
                GetComponent<Renderer>().sharedMaterial = spentColor;
            target.TakeDamage(damage);
        }
    }
}
