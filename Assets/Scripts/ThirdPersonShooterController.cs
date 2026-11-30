using UnityEngine;
using Unity.Cinemachine;
using StarterAssets;
public class ThirdPersonShooterController : MonoBehaviour
{
    public CinemachineCamera aimCamera;
    public LayerMask aimLayerMask = new LayerMask();
    public Transform debugTransform;
    Camera mainCamera;
    private StarterAssetsInputs starterAssetsInput;
    private ThirdPersonController thirdPersonController;


    void Awake()
    {
        starterAssetsInput = GetComponent<StarterAssetsInputs>();
        thirdPersonController = GetComponent<ThirdPersonController>();
        mainCamera = Camera.main;
    }

    void Update()
    {
        Vector3 mouseWorldPosition = Vector3.zero;
        Vector2 screenCenterPoint = new Vector2(Screen.width / 2f, Screen.height / 2f);
        Ray ray = mainCamera.ScreenPointToRay(screenCenterPoint);
        if(Physics.Raycast(ray, out RaycastHit raycastHit, Mathf.Infinity, aimLayerMask))
        {
            debugTransform.position = raycastHit.point;
            mouseWorldPosition = raycastHit.point;
        }
        else
        {
            debugTransform.position = ray.GetPoint(100f);
            mouseWorldPosition = ray.GetPoint(100f);
        }

        if (starterAssetsInput.aim)
        {
            aimCamera.Priority = 20;
            thirdPersonController.RotateOnMove = false;
            Vector3 worldAimTarget = mouseWorldPosition;
            worldAimTarget.y = transform.position.y;
            Vector3 aimDirection = (worldAimTarget - transform.position).normalized;
            transform.forward = Vector3.Lerp(transform.forward, aimDirection, Time.deltaTime * 20f);
        }
        else
        {
            aimCamera.Priority = 0;
            thirdPersonController.RotateOnMove = true;
        }

    }
}
