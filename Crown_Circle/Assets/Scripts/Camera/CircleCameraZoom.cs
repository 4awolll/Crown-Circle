using UnityEngine;

public class CircleCameraZoom : MonoBehaviour
{
    [Header("참조")]
    [SerializeField] private Camera targetCamera;
    [SerializeField] private Transform circleTransform;

    [Header("줌 비율 설정")]
    [SerializeField] private float baseOrthoSize = 5f;       // 기본 크기일 때 카메라 사이즈
    [SerializeField] private float sizePerRadius = 0.8f;    // Circle 크기가 1 늘 때마다 더해질 줌 크기
    [SerializeField] private float minOrthoSize = 4f;       // 최소 줌(가까이)
    [SerializeField] private float maxOrthoSize = 15f;      // 최대 줌(멀리)
    [SerializeField] private float smoothSpeed = 6f;        // 보간 속도
     
    private void Awake()
    {
        if (targetCamera == null)
        {
            targetCamera = Camera.main;
        }
    }

    private void LateUpdate()
    {
        if (targetCamera == null || !targetCamera.orthographic || circleTransform == null) return;

        float currentRadius = circleTransform.localScale.x;

        float desiredSize = Mathf.Clamp(
            baseOrthoSize + currentRadius * sizePerRadius,
            minOrthoSize,
            maxOrthoSize
        );

        targetCamera.orthographicSize = Mathf.Lerp(
            targetCamera.orthographicSize,
            desiredSize,
            smoothSpeed * Time.deltaTime
        );
    }

    // Circle 스크립트에서 직접 크기 값을 넘겨주고 싶을 때 호출
    public void SetCircleRadius(float radius)
    {
        if (targetCamera == null || !targetCamera.orthographic) return;

        float desiredSize = Mathf.Clamp(
            baseOrthoSize + radius * sizePerRadius,
            minOrthoSize,
            maxOrthoSize
        );

        targetCamera.orthographicSize = Mathf.Lerp(
            targetCamera.orthographicSize,
            desiredSize,
            smoothSpeed * Time.deltaTime
        );
    }
}