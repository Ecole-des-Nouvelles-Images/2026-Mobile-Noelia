
using UnityEngine;

public class HeadbobArms : MonoBehaviour
{
    [Header("Position Lag")]
    [SerializeField, Min(0f)] private float positionSmoothness = 5f;
    [SerializeField, Min(0f)] private float positionAmount = 1.5f;

    [Header("Rotation Lag")]
    [SerializeField, Min(0f)] private float rotationSmoothness = 5f;
    [SerializeField, Min(0f)] private float rotationAmount = 4f;

    [Header("Head Bob Response")]
    [SerializeField] private float verticalResponse = 1.5f;
    [SerializeField] private float horizontalResponse = 1.5f;

    private Transform _cameraTransform;
    private Transform _playerTransform;

    private Vector3 _initialLocalPosition;
    private Quaternion _initialLocalRotation;

    private Vector3 _previousCameraPosition;
    private Quaternion _previousCameraRotation;
    private float _previousPlayerYaw;

    private void Start()
    {
        InitializeReferences();

        if (_cameraTransform == null || _playerTransform == null)
        {
            enabled = false; return;
        }
        InitializeInitialValues();
    }

    private void LateUpdate()
    {
        if (_cameraTransform == null || _playerTransform == null)
            return;

        UpdateArmPosition();
        UpdateArmRotation();
        SavePreviousValues();
    }

    // Récupère les références nécessaires au fonctionnement du script.
    private void InitializeReferences()
    {
        _cameraTransform = transform.parent;

        if (_cameraTransform != null)
            _playerTransform = _cameraTransform.parent;
    }

    // Mémorise les positions et rotations initiales.
    private void InitializeInitialValues()
    {
        _initialLocalPosition = transform.localPosition;
        _initialLocalRotation = transform.localRotation;

        _previousCameraPosition = _cameraTransform.localPosition;
        _previousCameraRotation = _cameraTransform.localRotation;
        _previousPlayerYaw = _playerTransform.eulerAngles.y;
    }

    // Calcule et applique le décalage de position des bras.
    private void UpdateArmPosition()
    {
        float dt = Mathf.Max(Time.deltaTime, 0.0001f);

        Vector3 cameraDelta = _cameraTransform.localPosition - _previousCameraPosition;
        Vector3 targetPosition = _initialLocalPosition + new Vector3(-cameraDelta.x * horizontalResponse * positionAmount, -cameraDelta.y * verticalResponse * positionAmount, 0f);
        
        float positionBlend = 1f - Mathf.Exp(-positionSmoothness * dt);

        transform.localPosition = Vector3.Lerp(transform.localPosition, targetPosition, positionBlend);
    }

    // Calcule et applique le décalage de rotation des bras.
    private void UpdateArmRotation()
    {
        Vector3 currentCameraEuler = _cameraTransform.localEulerAngles;
        Vector3 previousCameraEuler = _previousCameraRotation.eulerAngles;

        float deltaX = Mathf.DeltaAngle(previousCameraEuler.x, currentCameraEuler.x);
        float deltaZ = Mathf.DeltaAngle(previousCameraEuler.z, currentCameraEuler.z);
        float deltaY = Mathf.DeltaAngle(_previousPlayerYaw, _playerTransform.eulerAngles.y);

        Quaternion localTargetRotation = _initialLocalRotation * Quaternion.Euler(-deltaX * rotationAmount, 0f, -deltaZ * rotationAmount);
        Quaternion worldYawOffset = Quaternion.AngleAxis(-deltaY * rotationAmount, Vector3.up);
        Quaternion targetWorldRotation = worldYawOffset * _cameraTransform.rotation * localTargetRotation;
        Quaternion targetLocalRotation = Quaternion.Inverse(_cameraTransform.rotation) * targetWorldRotation;

        float dt = Mathf.Max(Time.deltaTime, 0.0001f);
        float rotationBlend = 1f - Mathf.Exp(-rotationSmoothness * dt);

        transform.localRotation = Quaternion.Slerp(transform.localRotation, targetLocalRotation, rotationBlend);
    }

    // Enregistre les valeurs actuelles pour le calcul de la prochaine frame.
    private void SavePreviousValues()
    {
        _previousCameraPosition = _cameraTransform.localPosition;
        _previousCameraRotation = _cameraTransform.localRotation;
        _previousPlayerYaw = _playerTransform.eulerAngles.y;
    }
}