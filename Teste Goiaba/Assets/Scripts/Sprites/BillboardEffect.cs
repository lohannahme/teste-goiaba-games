using UnityEngine;

public class BillboardEffect : MonoBehaviour
{
    private Transform _cameraTransform;
    void Start()
    {
        GetCamera();
    }

    // Update is called once per frame
    void Update()
    {
        UpdateGameObjectRotation();
    }

    private void GetCamera()
    {
        _cameraTransform = Camera.main.transform;
    }

    private void UpdateGameObjectRotation()
    {
        //transform.LookAt(_cameraTransform);
        //transform.rotation = Quaternion.Euler(0, transform.rotation.eulerAngles.y, 0);
        transform.rotation = Quaternion.Euler(-_cameraTransform.rotation.eulerAngles.x, transform.rotation.eulerAngles.y, 0);
    }
}
