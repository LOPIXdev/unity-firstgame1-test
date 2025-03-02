using UnityEngine;

public class CharacterVisualRotation : MonoBehaviour
{
    [SerializeField] private Transform _visualTransform;  // Karakterin Modeli
    [SerializeField] private Transform _characterRoot;   // Karakterin Ana Boþ Nesnesi
    [SerializeField] private float _rotationSpeed = 10f;

    private void Update()
    {
        float horizontalInput = Input.GetAxisRaw("Horizontal");
        float verticalInput = Input.GetAxisRaw("Vertical");

        if (horizontalInput != 0 || verticalInput != 0)
        {
            // Hareket yönünü belirle (Z ekseni ileriye bakýyor)
            Vector3 moveDirection = new Vector3(horizontalInput, 0f, verticalInput).normalized;

            // **Sadece Modeli (Visual) Döndür, Root'u Deðil!**
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            _visualTransform.rotation = Quaternion.Slerp(_visualTransform.rotation, targetRotation, Time.deltaTime * _rotationSpeed);
        }
    }
}
