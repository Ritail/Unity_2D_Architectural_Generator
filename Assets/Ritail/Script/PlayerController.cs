using UnityEngine;

namespace Unity2DArchitecturalGenerator
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private float _moveSpeed = 2.0f;

        private Rigidbody2D _rb;
        private Vector2 _movement;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
        }

        private void Update()
        {
            float moveX = 0f;
            float moveY = 0f;

            if (Input.GetKey(KeyCode.A)) moveX = -1f;
            if (Input.GetKey(KeyCode.D)) moveX = 1f;
            if (Input.GetKey(KeyCode.W)) moveY = 1f;
            if (Input.GetKey(KeyCode.S)) moveY = -1f;

            _movement = new Vector2(moveX, moveY).normalized;
        }

        private void FixedUpdate()
        {
            _rb.linearVelocity = _movement * _moveSpeed;
        }
    }
}
