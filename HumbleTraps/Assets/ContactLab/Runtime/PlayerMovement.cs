using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace ContactLab
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerMovement : MonoBehaviour
    {
        [SerializeField] private float speed = 4f;
        private CharacterController controller;
        private InputAction move;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            move = InputSystem.actions.FindAction("Player/Move", true);
        }

        private void Update()
        {
            if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
            {
                SceneManager.LoadScene(gameObject.scene.buildIndex);
                return;
            }

            Vector2 input = move.ReadValue<Vector2>();
            controller.SimpleMove(new Vector3(input.x, 0f, input.y) * speed);
        }
    }
}
