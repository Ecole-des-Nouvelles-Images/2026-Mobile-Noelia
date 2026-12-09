using UnityEngine;
using UnityEngine.InputSystem;

public class GyroscopeController : MonoBehaviour
{
    [Header("Gyroscope")]
    [SerializeField] private float _gyroSensitivity = 30f;

    [Header("Inclinaison")]
    [SerializeField] private Transform _visual;
    [SerializeField] private float _maxRotation = 25f;
    [SerializeField] private float _rotationSpeed = 8f;

    private Quaternion _initialRotation;
    private float _targetRotation;

    private void Start()
    {
        _initialRotation = _visual.localRotation;

        if (GravitySensor.current != null)
        {
            InputSystem.EnableDevice(GravitySensor.current);
        }
    }

    private void Update()
    {
        if (GravitySensor.current == null)
            return;

        Vector3 gravity = GravitySensor.current.gravity.ReadValue();

        _targetRotation = gravity.x * _gyroSensitivity;

        _targetRotation = Mathf.Clamp(
            _targetRotation,
            -_maxRotation,
            _maxRotation
        );

        Quaternion targetRotation = _initialRotation *
                                    Quaternion.Euler(0f, 0f, -_targetRotation);

        _visual.localRotation = Quaternion.Lerp(
            _visual.localRotation,
            targetRotation,
            Time.deltaTime * _rotationSpeed
        );
    }
}