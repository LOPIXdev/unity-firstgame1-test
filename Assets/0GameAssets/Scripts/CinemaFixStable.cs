using UnityEngine;
using Unity.Cinemachine;

public class FixedRotationCamera : MonoBehaviour
{
    private CinemachineCamera vcam;
    public Vector3 fixedRotation = new Vector3(10, 0, 0);  // Sabit rotasyon ayarla (10 derece yukarý bakýyor)

    void Start()
    {
        vcam = GetComponent<CinemachineCamera>();

        if (vcam != null)
        {
            vcam.transform.rotation = Quaternion.Euler(fixedRotation);
        }
    }
}
