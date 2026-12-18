using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private Rigidbody rb;
    public GameObject targetGameobject;
    public CubeState cubeStates;

    public GameObject cubeTemp;

    public Transform targetTransform;

    public void Start()
    {
        rb = GetComponent<Rigidbody>();
        targetGameobject = GameObject.FindWithTag("Dummy");

        targetTransform = targetGameobject.transform;

        cubeTemp = GameObject.FindWithTag("Asteroid");

        cubeStates = cubeTemp.GetComponent<CubeState>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Asteroid"))
            return;
       // Destroy(gameObject);
    }

    private void Update()
    {
        if (cubeStates.triggerStates == CubeState.TriggerStates.Hound)
        {
            rb.MovePosition(targetTransform.position);
            Debug.Log("Going to target");
        }
    }
}
