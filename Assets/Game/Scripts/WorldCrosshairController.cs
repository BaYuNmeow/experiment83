using UnityEngine;

public class WorldCrosshairController : MonoBehaviour
{
    [SerializeField] private RectTransform _crosshairUI;
    [SerializeField] private Camera _aimCamera;
    [SerializeField] private float _maxDistance = 20f;
    [SerializeField] private float _crosshairOffsetMultiplier = 0.01f;
    [SerializeField] private LayerMask _raycastMask = ~0;
    
    void Start()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        Vector3 screenCenter = new Vector3(Screen.width / 2, Screen.height / 2, 0);
        Ray ray = _aimCamera.ScreenPointToRay(screenCenter);

        Vector3 targetPos;
        if (Physics.Raycast(ray, out RaycastHit hit, _maxDistance, _raycastMask))
        {
            targetPos = hit.point + hit.normal * _crosshairOffsetMultiplier;
            _crosshairUI.rotation = Quaternion.LookRotation(hit.normal);
            Debug.DrawLine(hit.point, hit.point + hit.normal * 2, Color.green);
        }
        else
        {
            targetPos = ray.GetPoint(_maxDistance);
            _crosshairUI.forward = _aimCamera.transform.forward;
        }
        
        _crosshairUI.position = targetPos;
    }
}
