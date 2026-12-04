using UnityEngine;
using UnityEngine.UI;

namespace ContactLab
{
    public sealed class PlayerHealth : MonoBehaviour, IDamageable
    {
        [SerializeField] private Text healthLabel;
        public int Current { get; private set; } = 100;

        private void Start() => ShowHealth();

        public void TakeDamage(int amount)
        {
            Current = Mathf.Max(0, Current - Mathf.Max(0, amount));
            ShowHealth();
        }

        private void ShowHealth()
        {
            if (healthLabel != null)
                healthLabel.text = "Health: " + Current;
        }
    }
}
