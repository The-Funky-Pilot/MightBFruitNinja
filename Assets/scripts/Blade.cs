using UnityEngine;

public class Blade : MonoBehaviour
{
    private Collider bladeCollider;
    private Camera mainCamera;
    private bool slicing = true;
    public Vector3 direction {get; private set;}
    public float sliceForce = 5f;
    public float minSliceVeloctiy = 0.01f;

    private void Awake()
    {
        mainCamera = Camera.main;
        bladeCollider = GetComponent<Collider>();

    }


    /*private void OnEnable()
    {
        StartSlicing();
    }

    private void OnDisable()
    {
        StopSlicing();
    }
*/
    private void Update()
    {

        if (slicing == true)
        {
            StartSlicing();
        }

       /* if (Input.GetMouseButtonDown(0))
        {
            StartSlicing();
        }
        else if (Input.GetMouseButtonUp(0))
        {
            StopSlicing();
        }
        else if (slicing)
        {
            ContinueSlicing();
        }*/
    }

    private void StartSlicing()
    {

        Vector3 newPosition = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        newPosition.z = 0;

        transform.position = newPosition;

        slicing = true;
        bladeCollider.enabled = true;
    }

    private void StopSlicing()
    {
        slicing = false;
        bladeCollider.enabled = false;
    }

    private void ContinueSlicing()
    {
        Vector3 newPosition = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        newPosition.z = 0;

        direction = newPosition - transform.position;

        float velocity = direction.magnitude / Time.deltaTime;
        bladeCollider.enabled = velocity > minSliceVeloctiy;

        transform.position = newPosition;
    }

}
