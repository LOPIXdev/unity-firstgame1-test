using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("Player Settings")]
    [SerializeField] private Transform player;  // Karakterin transform'u
    [SerializeField] private float rotationSpeed = 10f; // Kameranýn dönüþ hýzý
    [SerializeField] private Vector3 offset = new Vector3(0f, 5f, -10f); // Kameranýn karaktere olan mesafesi

    private float yaw = 0f; // Kameranýn yatay dönüþü (yaw)

    private void Update()
    {
        // Yön tuþlarýndan alýnan inputlarý
        float horizontalInput = Input.GetAxis("Horizontal");  // A ve D tuþlarý
        float verticalInput = Input.GetAxis("Vertical");      // W ve S tuþlarý

        // Kameranýn etrafýnda döndürülmesini saðla
        yaw += horizontalInput * rotationSpeed * Time.deltaTime;

        // Kamera dönüþünü sabitlemek
        if (verticalInput != 0)
        {
            // Eðer ileri veya geri hareket ediliyorsa, kamerayý döndürme
            // sadece yatayda dönme iþlemi yapýlacak.
        }
    }

    private void LateUpdate()
    {
        // Kameranýn karakteri takip etmesini saðla
        FollowPlayer();
    }

    private void FollowPlayer()
    {
        // Kameranýn, karakterin etrafýnda dönmesi
        transform.position = player.position + offset;

        // Kamera, karakterin bulunduðu yöne doðru bakacak þekilde döndürülür
        transform.rotation = Quaternion.Euler(0f, yaw, 0f);
    }
}
