using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform playerTransform;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void LateUpdate()
    {
        //transform.position = new Vector3(playerTransform.position.x, playerTransform.position.y, transform.position.z);
        float ypos = Mathf.Clamp(playerTransform.position.y, 2f, 3.2f);
        transform.position= Vector3.Lerp(transform.position, new Vector3(playerTransform.position.x, ypos, transform.position.z), 5*Time.deltaTime);
    }
}
