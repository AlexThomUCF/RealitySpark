using UnityEngine;
using UnityEngine.InputSystem;


public class TestShooting : MonoBehaviour
{
    [SerializeField] private Transform[] firePoints;
    [SerializeField] private float shootForce;
    [SerializeField] private GameObject bulletPrefab;

    [SerializeField] private Transform targetPosition;
    [SerializeField] private float bulletCurveSpeed;

    public CubeState cubeStates;


    private InputAction shootAction;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        shootAction = InputSystem.actions.FindAction("Attack");
        shootAction.started += OnAttackButtonPressed;
    }

    private void OnAttackButtonPressed(InputAction.CallbackContext _)
    {

        // Shoot();
        Hound();
        Debug.Log("Shoot!");

    }

    private void Shoot()
    {
        for (int i = 0; i < firePoints.Length; i++)
        {
            GameObject newBullet = Instantiate(bulletPrefab, firePoints[i].position, firePoints[i].rotation);
            if(newBullet.TryGetComponent(out Rigidbody rb))
                 rb.AddForce(shootForce * firePoints[i].forward * Time.fixedDeltaTime, ForceMode.Impulse);
        }
        
    }

    



    private void Hound()
    {
        cubeStates.triggerStates = CubeState.TriggerStates.Hound;

        for (int i = 0; i < firePoints.Length; i++)
        {
            GameObject newBullet = Instantiate(bulletPrefab, firePoints[i].position, firePoints[i].rotation);
            if (newBullet.TryGetComponent(out Rigidbody rb))
                rb.AddForce(shootForce * firePoints[i].forward * Time.fixedDeltaTime, ForceMode.Impulse);

            Vector3 changeInPosition = targetPosition.position - firePoints[i].position;
            float time = changeInPosition.magnitude / bulletCurveSpeed;
            rb.angularVelocity = changeInPosition / Mathf.Max(time, Time.fixedDeltaTime);
            Debug.Log(rb);

        }
    }

    private void OnDestroy()
    {
        shootAction.started -= OnAttackButtonPressed;
    }
}
