using UnityEngine;

namespace Local.VS_Game
{
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private float _speed = 5f;
        [SerializeField] private float _deadzone = 0.1f;

        private Rigidbody2D _rb;
        private Animator _animator;
        private Vector2 _movementInput;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _animator = GetComponent<Animator>();
        }

        private void Update()
        {
            // Get input for movement
            float horizontalInput = Input.GetAxisRaw("Horizontal");
            float verticalInput = Input.GetAxisRaw("Vertical");

            _movementInput = new Vector2(horizontalInput, verticalInput);

            // Normalize input for smooth movement
            if (_movementInput.magnitude < _deadzone)
            {
                _movementInput = Vector2.zero;
            }
            else
            {
                _movementInput.Normalize();
            }

            // Handle rotation based on horizontal input
            Rotate(horizontalInput);
        }

        private void FixedUpdate()
        {
            Move(_movementInput);
        }

        private void Move(Vector2 direction)
        {
            if (direction != Vector2.zero)
            {
                _animator.SetBool("IsWalking", true);
                _rb.velocity = direction * _speed;
            }
            else
            {
                _rb.velocity = Vector2.zero;
                _animator.SetBool("IsWalking", false);
            }
        }

        private void Rotate(float horizontalInput)
        {
            if (horizontalInput > 0) 
            {
                transform.rotation = Quaternion.Euler(0, 0, 0); 
            }
            else if (horizontalInput < 0) 
            {
                transform.rotation = Quaternion.Euler(0, 180, 0); 
            }
        }
    }
}
