using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;

public class PlayerController : MonoBehaviour
{
    [Header("REFERENCES")] 
    [SerializeField] private Transform _orientationTransform;
    private Rigidbody _lopirigidbody;
    private float _horizonalInput, _verticalInput;
    private Vector3 _movementDirection;
    [Header("MOVEMENT SETTINGS")]
    [SerializeField] private float _movementSpeed;
    [Header("JUMP SETTINGS")]
    [SerializeField] private KeyCode _jumpKey;
    [SerializeField] private float _jumpForce;
    [SerializeField] private float _jumpCoolDown;
    [SerializeField] private bool _canJumping;

    [Header("GroundCheck Settings")]
    [SerializeField] private float _playerHeigh;
    [SerializeField] private LayerMask _groundLayer;

    private void Awake()
    {

        _lopirigidbody = GetComponent<Rigidbody>();
        _lopirigidbody.freezeRotation = true;
    }

    private void Update()
    {
        SetInputs();
    }

    private void FixedUpdate()
    {
        SetPlayerMovement(); 
    }


    private void SetInputs()
    {
        _horizonalInput = Input.GetAxisRaw("Horizontal");
        _verticalInput = Input.GetAxisRaw("Vertical");
        if(Input.GetKey(_jumpKey) && _canJumping && IsGrounded())
        {
            _canJumping = false;
            setPlayerJumping();
            Invoke(nameof(ResetJumping), _jumpCoolDown);
        }
    }

    private void SetPlayerMovement()
    {
        _movementDirection = _orientationTransform.forward * _verticalInput + _orientationTransform.right * _horizonalInput;
        _lopirigidbody.AddForce(_movementDirection.normalized* _movementSpeed, ForceMode.Force);
    }

    private void setPlayerJumping()
    {
        _lopirigidbody.linearVelocity = new Vector3(_lopirigidbody.linearVelocity.x, 0f, _lopirigidbody.linearVelocity.z);
        _lopirigidbody.AddForce(transform.up * _jumpForce, ForceMode.Impulse);
    }

    private void ResetJumping()
    {
        _canJumping = true;
    }

    private bool IsGrounded()
    {
        return Physics.Raycast(transform.position, Vector3.down, _playerHeigh * 0.5f + 0.2f, _groundLayer);
    }
}
