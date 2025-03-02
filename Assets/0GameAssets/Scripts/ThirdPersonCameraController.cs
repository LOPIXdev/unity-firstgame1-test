using Unity.VisualScripting;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

public class ThirdPersonCameraController : MonoBehaviour
{
    [SerializeField] private Transform _playerTransform;
    [SerializeField] private Transform _oriantationTransform;
    [SerializeField] private Transform _playerVisualTransfrom;
    [SerializeField] private float _rotationSpeed;

    private void Update()
    {
        Vector3 viewDirection = _playerTransform.position - new Vector3 (transform.position.x, _playerTransform.position.y, transform.position.z);
        _oriantationTransform.forward = viewDirection.normalized;

        float horizontalInput = Input.GetAxisRaw("Horizontal");
        float verticalInput = Input.GetAxisRaw("Vertiacl");

        Vector3 inputDirection = _oriantationTransform.forward * verticalInput + _oriantationTransform.right * horizontalInput;
        if (inputDirection != Vector3.zero)
        {
            _playerVisualTransfrom.forward = Vector3.Slerp(_playerVisualTransfrom.forward, inputDirection.normalized, Time.deltaTime * _rotationSpeed);
        }
    }
}
