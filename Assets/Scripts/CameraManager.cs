using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class CameraManager : MonoBehaviour
{
    public static CameraManager Instance { get; private set; }
    [SerializeField] private CinemachineVirtualCamera mainCamera;
    [SerializeField] private Tilemap tilemap;
    private bool dragCameraIsActive;
    private Vector2 lastMousePosition;
    private float cameraZoomSpeed;

    private void Start()
    {
        cameraZoomSpeed = 10f;
    }
    private void Awake()
    {
        Instance = this;
    }

    private void Update()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        
        if (scroll > 0f && mainCamera.m_Lens.OrthographicSize>0)
        {
            mainCamera.m_Lens.OrthographicSize -= scroll * cameraZoomSpeed;
        }
        else if (scroll < 0f)
        {
            mainCamera.m_Lens.OrthographicSize -= scroll * cameraZoomSpeed;
        }

        if (Input.GetMouseButtonDown(1))
        {
            dragCameraIsActive = true;
            lastMousePosition = Input.mousePosition;
        }

        if (Input.GetMouseButtonUp(1))
        {
            dragCameraIsActive = false;
        }
        if (dragCameraIsActive)
        {
            BoundsInt bounds = tilemap.cellBounds;
            Vector2 mouseMovementDelta = (Vector2)Input.mousePosition - lastMousePosition;
            Vector3 newPosition = transform.position + new Vector3(-mouseMovementDelta.x, -mouseMovementDelta.y) * Time.deltaTime;
            
            newPosition.x = Mathf.Clamp(newPosition.x, bounds.xMin, bounds.xMax);
            newPosition.y = Mathf.Clamp(newPosition.y, bounds.yMin, bounds.yMax);

            transform.position = newPosition;
            lastMousePosition = Input.mousePosition;
        }
    }
    public void LocateCenter()
    {
        BoundsInt bounds = tilemap.cellBounds;
        Vector3 center = bounds.center;
        transform.position = new Vector3(center.x, center.y+3, transform.position.z);
    }

    
}
