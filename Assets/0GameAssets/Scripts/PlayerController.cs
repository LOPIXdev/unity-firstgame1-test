using System.Runtime.InteropServices;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.EventSystems;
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
    [SerializeField] private KeyCode _movementKey;
    [Header("JUMP SETTINGS")]
    [SerializeField] private KeyCode _jumpKey;
    [SerializeField] private float _jumpForce;
    [SerializeField] private float _jumpCoolDown;
    [SerializeField] private float _airMultipler;
    [SerializeField] private float _airDrag;
    [SerializeField] private bool _canJumping;
    [Header("Sliding Settings")]
    [SerializeField] private KeyCode _slideKey;
    [SerializeField] private float _slideMultiplier;
    [SerializeField] private float _groundDrag;
    [SerializeField] private float _slideDrag;

    private StateController _stateController;

    [Header("GroundCheck Settings")]
    [SerializeField] private float _playerHeigh;
    [SerializeField] private LayerMask _groundLayer;
    private bool _isSliding;

    private void Awake()
    {
        _stateController = GetComponent<StateController>();
        _lopirigidbody = GetComponent<Rigidbody>();
        _lopirigidbody.freezeRotation = true;
    }

    private void Update()
    {
        SetInputs();
        SetStates();
        SetPlayerDrag();
        LimitPlayerSpeed();
    }

    private void FixedUpdate()
    {
        SetPlayerMovement();

    }


    private void SetInputs()
    {
        _horizonalInput = Input.GetAxisRaw("Horizontal");
        _verticalInput = Input.GetAxisRaw("Vertical");

        if(Input.GetKeyDown(_slideKey))
        {
            _isSliding = true;
        }
        else if (Input.GetKeyDown(_movementKey))
        {
            _isSliding = false;
        }
        else if(Input.GetKey(_jumpKey) && _canJumping && IsGrounded()) 
        {
            _canJumping = false;
            setPlayerJumping();
            Invoke(nameof(ResetJumping), _jumpCoolDown);
        }
    }

    private void SetStates()
    {
        var movementDirection =  GetMovementDirection();
        var isGrounded = IsGrounded();
        var isSliding = IsSliding();
        var currentState = _stateController.GetCurrentState();

        var newstate = currentState switch
        {
            _ when movementDirection == Vector3.zero && isGrounded && !isSliding => PlayerState.Idle,
            _ when movementDirection != Vector3.zero && isGrounded && !isSliding => PlayerState.Move,
            _ when movementDirection != Vector3.zero && isGrounded && isSliding => PlayerState.Slide,
            _ when movementDirection == Vector3.zero && isGrounded && isSliding => PlayerState.SlideIdle,
            _ when _canJumping && !isGrounded => PlayerState.Jump,
            _ => currentState
        };

        if (newstate != currentState)
        {
            _stateController.ChangeState(newstate);
        }
       // Debug.Log(newstate);
    }

    private void SetPlayerMovement()
    {
        _movementDirection = _orientationTransform.forward * _verticalInput + _orientationTransform.right * _horizonalInput;
        float forceMultiplier = _stateController.GetCurrentState() switch
        {
            PlayerState.Move => 1f,
            PlayerState.Slide => _slideMultiplier,
            PlayerState.Jump => _airMultipler,
            _ => 1f

        };
        _lopirigidbody.AddForce(_movementDirection.normalized * _movementSpeed * forceMultiplier, ForceMode.Force);




    }

    private void setPlayerJumping()
    {
        _lopirigidbody.linearVelocity = new Vector3(_lopirigidbody.linearVelocity.x, 0f, _lopirigidbody.linearVelocity.z);
        _lopirigidbody.AddForce(transform.up * _jumpForce, ForceMode.Impulse);
    }

    private void SetPlayerDrag()
    {
        _lopirigidbody.linearDamping = _stateController.GetCurrentState() switch
        {
            PlayerState.Move => _groundDrag,
            PlayerState.Slide => _slideDrag,
            PlayerState.Jump => _airDrag,
            _ => _lopirigidbody.linearDamping
        };
    }

    private void LimitPlayerSpeed()
    {
        Vector3 flatValocity = new Vector3(_lopirigidbody.linearVelocity.x, 0f, _lopirigidbody.linearVelocity.z);
        if(flatValocity.magnitude > _movementSpeed )
        {
            Vector3 limitedVelocity = flatValocity.normalized * _movementSpeed;
            _lopirigidbody.linearVelocity = new Vector3(limitedVelocity.x, _lopirigidbody.linearVelocity.y, limitedVelocity.z);
        }
    }

    private void ResetJumping()
    {
        _canJumping = true;
    }

    private bool IsGrounded()
    {
        return Physics.Raycast(transform.position, Vector3.down, _playerHeigh * 0.5f + 0.2f, _groundLayer);
    }

    private Vector3 GetMovementDirection()
    {
        return _movementDirection.normalized;
    }

    private bool IsSliding ()
    {
        return _isSliding;
    }
}

