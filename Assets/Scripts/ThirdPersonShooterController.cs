using UnityEngine;
using Unity.Cinemachine;
using StarterAssets;
using Unity.VisualScripting;
using UnityEngine.Animations.Rigging;
public class ThirdPersonShooterController : MonoBehaviour
{
    public CinemachineCamera aimCamera;
    public LayerMask aimLayerMask = new LayerMask();
    public Transform debugTransform;
    public Transform bulletProjectilePrefab;
    public Transform bulletSpawnPoint;
    public ParticleSystem muzzleFlashFX;
    Camera mainCamera;
    StarterAssetsInputs starterAssetsInput;
    ThirdPersonController thirdPersonController;
    Vector3 mouseWorldPosition;
    Animator playerAnimator;
    RigBuilder rigBuilder;

    void Awake()
    {
        starterAssetsInput = GetComponent<StarterAssetsInputs>();
        thirdPersonController = GetComponent<ThirdPersonController>();
        playerAnimator = GetComponent<Animator>();
        mainCamera = Camera.main;
        mouseWorldPosition = Vector3.zero;
        rigBuilder = GetComponent<RigBuilder>();
        rigBuilder.enabled = false;
    }

    void Update()
    {
        if (starterAssetsInput.aim)
        {
            rigBuilder.enabled = true;
            aimCamera.Priority = 20;
            thirdPersonController.RotateOnMove = false;
            playerAnimator.SetLayerWeight(1, Mathf.Lerp(playerAnimator.GetLayerWeight(1), 1f, Time.deltaTime * 10f));
            //Getting the mouse position in the world for bulet target guidance
            //Mathf.Lerp(playerAnimator.GetLayerWeight(1), 1f, Time.deltaTime * 10f)
            MouseWorldPosition();
            debugTransform.gameObject.SetActive(true);
            PlayerRotation();
            if(starterAssetsInput.shoot)
            {
                ShootProjectile();
            }
        }
        else
        {
            rigBuilder.enabled = false;
            aimCamera.Priority = 0;
            thirdPersonController.RotateOnMove = true;
            playerAnimator.SetLayerWeight(1, Mathf.Lerp(playerAnimator.GetLayerWeight(1), 0f, Time.deltaTime * 10f));
            debugTransform.gameObject.SetActive(false);
        }

    }

    void MouseWorldPosition()
    {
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
    }

    void PlayerRotation()
    {
        Vector3 worldAimTarget = mouseWorldPosition;
        worldAimTarget.y = transform.position.y;
        Vector3 aimDirection = (worldAimTarget - transform.position).normalized;
        transform.forward = Vector3.Lerp(transform.forward, aimDirection, Time.deltaTime * 20f);
    }

    void ShootProjectile()
    {
        Vector3 aimDirection = (mouseWorldPosition - bulletSpawnPoint.position).normalized;
        Instantiate(bulletProjectilePrefab, bulletSpawnPoint.position, Quaternion.LookRotation(aimDirection, Vector3.up));
        if(muzzleFlashFX != null)
        {
            muzzleFlashFX.Play();
        }
        starterAssetsInput.shoot = false;
    }
}
