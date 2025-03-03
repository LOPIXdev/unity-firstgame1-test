using UnityEngine;

public class CharacterVisualRotation : MonoBehaviour
{
    [SerializeField] private Transform _visualTransform;  // Karakterin Modeli
    [SerializeField] private Transform _characterRoot;   // Karakterin Ana Boþ Nesnesi
    [SerializeField] private Transform _cameraTransform; // Kameranýn Transform'u
    [SerializeField] private float _rotationSpeed = 10f;

    private Quaternion _initialCameraRotation; // Kameranýn baþlangýç rotasyonu

    private void Start()
    {
        _initialCameraRotation = _cameraTransform.rotation; // Kameranýn ilk rotasyonunu kaydet
    }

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

        // **Kamerayý sabit tut (Dönüþleri engelle)**
        _cameraTransform.rotation = _initialCameraRotation;
        Camera.main.transform.rotation = Quaternion.Euler(10, 0, 0); // Kamerayý sabit bir açýda tut

    }
}
