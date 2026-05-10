using UnityEngine;

public class ProgressView : MonoBehaviour
{
    [SerializeField] private Transform _mainCameraTransform;

    void LateUpdate()
    {
        // «аставл€ем UI смотреть в ту же сторону, что и камера
        transform.LookAt(transform.position + _mainCameraTransform.rotation * Vector3.forward,
                         _mainCameraTransform.rotation * Vector3.up);
    }
}
