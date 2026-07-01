using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class CameraController : MonoBehaviour
{
    private Camera mainCamera;
    private BoxCollider2D bounds;
    private float minX, maxX, minY, maxY;
    [SerializeField] private float zoomSpeed = 0.1f;
    [SerializeField] private float buttonZoomSpeed = 1f;
    [SerializeField] private float maxZoomIn = 4f;
    [SerializeField] private float maxZoomOut = 10f;
    [SerializeField] private float panSpeed = 0.3f;

    private float prevTouchDeltaMag;

    void Start()
    {
        mainCamera = Camera.main;
        bounds = GetComponent<BoxCollider2D>();

        Vector3 cameraPosition = mainCamera.transform.position;
        float cameraHeight = 2f * mainCamera.orthographicSize;
        float cameraWidth = cameraHeight * mainCamera.aspect;

        bounds.size = new Vector2(cameraWidth, cameraHeight);
        bounds.offset = cameraPosition;

        bounds.enabled = false;
    }

    void Update()
    {
        if (Input.touchCount == 2)
        {
            Touch touchZero = Input.GetTouch(0);
            Touch touchOne = Input.GetTouch(1);

            Vector2 touchZeroPos = touchZero.position;
            Vector2 touchOnePos = touchOne.position;

            if (touchZero.phase == TouchPhase.Began || touchOne.phase == TouchPhase.Began)
            {
                prevTouchDeltaMag = (touchZeroPos - touchOnePos).magnitude;
            }
            else if (touchZero.phase == TouchPhase.Moved && touchOne.phase == TouchPhase.Moved)
            {
                Vector2 currTouchPos = (touchZeroPos + touchOnePos) / 2;
                float currTouchDeltaMag = (touchZeroPos - touchOnePos).magnitude;

                float deltaMagnitudeDiff = prevTouchDeltaMag - currTouchDeltaMag;
                mainCamera.orthographicSize += deltaMagnitudeDiff * zoomSpeed;

                mainCamera.orthographicSize = Mathf.Clamp(mainCamera.orthographicSize, maxZoomIn, maxZoomOut);

                prevTouchDeltaMag = currTouchDeltaMag;

                UpdateBounds();
            }
        }
    }

    void LateUpdate()
    {
        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Moved)
        {
            if (EventSystem.current.IsPointerOverGameObject(Input.GetTouch(0).fingerId))
            {
                return;
            }
            updateDeltaPosition();
        }
    }

    void updateDeltaPosition()
    {
        Vector2 touchDeltaPosition = Input.GetTouch(0).deltaPosition;
        touchDeltaPosition *= panSpeed;

        Vector3 newPos = mainCamera.transform.position;
        newPos.x = Mathf.Clamp(newPos.x - touchDeltaPosition.x * Time.deltaTime, minX, maxX);
        newPos.y = Mathf.Clamp(newPos.y - touchDeltaPosition.y * Time.deltaTime, minY, maxY);

        mainCamera.transform.position = newPos;
    }

    private void UpdateBounds()
    {
        bounds.enabled = true;

        // Obtém os limites do box collider em coordenadas de mundo
        Vector3 minBounds = bounds.bounds.min;
        Vector3 maxBounds = bounds.bounds.max;

        // Calcula a posição mínima e máxima da câmera com base nos limites do box collider
        minX = minBounds.x + mainCamera.orthographicSize * mainCamera.aspect;
        maxX = maxBounds.x - mainCamera.orthographicSize * mainCamera.aspect;
        minY = minBounds.y + mainCamera.orthographicSize;
        maxY = maxBounds.y - mainCamera.orthographicSize;

        bounds.enabled = false;
    }

    public void ZoomIn()
    {
        mainCamera.orthographicSize = Mathf.Clamp(mainCamera.orthographicSize - buttonZoomSpeed, maxZoomIn, maxZoomOut);
        UpdateBounds();
        updateDeltaPosition();
    }

    public void ZoomOut()
    {
        mainCamera.orthographicSize = Mathf.Clamp(mainCamera.orthographicSize + buttonZoomSpeed, maxZoomIn, maxZoomOut);
        UpdateBounds();
        updateDeltaPosition();
    }

}