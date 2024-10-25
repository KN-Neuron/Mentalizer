using System.Collections;
using UnityEngine;

namespace Local.VS_Game
{
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private float _speed = 5f;
        [SerializeField] private float _deadzone = 0.1f;

        private Rigidbody2D _rb;
        private Vector2 _movementInput;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
        }

        private void Update()
        {
            float horizontalInput = Input.GetAxisRaw("Horizontal");
            float verticalInput = Input.GetAxisRaw("Vertical");

            _movementInput = new Vector2(horizontalInput, verticalInput);

            if (_movementInput.magnitude < _deadzone)
            {
                _movementInput = Vector2.zero;
            }
            else
            {
                _movementInput.Normalize();
            }
        }

        private void FixedUpdate()
        {
            Move(_movementInput);
        }

        private void Move(Vector2 direction)
        {
            if (direction != Vector2.zero)
            {
                _rb.velocity = direction * _speed;
            }
            else
            {
                _rb.velocity = Vector2.zero;
            }
        }
    }
}
