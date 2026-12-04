using UnityEngine;

namespace ContactLab
{
    [RequireComponent(typeof(BoxCollider), typeof(Rigidbody))]
    public sealed class RewindTrap : MonoBehaviour
    {
        public Transform startMark;

        private void OnTriggerEnter(Collider other)
        {
            ReturnPlayer(other.GetComponentInParent<CharacterController>());
        }

        public void ReturnPlayer(CharacterController player)
        {
            if (player == null || startMark == null)
                return;

            player.enabled = false;
            player.transform.position = startMark.position;
            player.enabled = true;
        }
    }
}
