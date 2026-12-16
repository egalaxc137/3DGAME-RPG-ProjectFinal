using Unity.Cinemachine;
using UnityEngine;

[RequireComponent(typeof(CinemachineOrbitalFollow))]
public class CameraZoomController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerInputReader input;

    [Header("Zoom Settings")]
    [SerializeField] private float zoomStep = 0.6f;
    [SerializeField] private float minDistance = 2f;
    [SerializeField] private float maxDistance = 10f;
    [SerializeField] private float zoomSmoothing = 8f;

    private CinemachineOrbitalFollow _orbital;
    private float _targetDistance;

    private void Awake()
    {
        _orbital = GetComponent<CinemachineOrbitalFollow>();
        _targetDistance = _orbital.RadialAxis.Value;
    }

    private void Update()
    {
        if (input == null)
        {
            return;
        }

        float scroll = input.ZoomInput;

        if (Mathf.Abs(scroll) > 0.01f)
        {
            _targetDistance -= Mathf.Sign(scroll) * zoomStep;
            _targetDistance = Mathf.Clamp(_targetDistance, minDistance, maxDistance);
        }

        _orbital.RadialAxis.Value = Mathf.Lerp(
            _orbital.RadialAxis.Value, _targetDistance, Time.deltaTime * zoomSmoothing);
    }
}
