using UnityEngine;

public class CharacterVisualRotation : MonoBehaviour
{
    [SerializeField] private Transform _visualTransform; // Karakterin görsel kýsmý (Model)
    [SerializeField] private float _rotationSpeed = 10f; // Dönüþ hýzýný belirler

    private void Update()
    {
        float horizontalInput = Input.GetAxisRaw("Horizontal");
        float verticalInput = Input.GetAxisRaw("Vertical");

        if (horizontalInput != 0 || verticalInput != 0)
        {
            // Yön vektörünü belirle
            Vector3 moveDirection = new Vector3(horizontalInput, 0f, verticalInput).normalized;

            // Modelin olduðu yerde dönmesini saðla
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            _visualTransform.rotation = Quaternion.Slerp(_visualTransform.rotation, targetRotation, Time.deltaTime * _rotationSpeed);
        }
    }
}
