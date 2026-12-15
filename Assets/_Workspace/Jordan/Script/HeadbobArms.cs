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

    private Transform cameraTransform;
    private Transform playerTransform;

    private Vector3 initialLocalPosition;
    private Quaternion initialLocalRotation;

    private Vector3 previousCameraPosition;
    private Quaternion previousCameraRotation;
    private float previousPlayerYaw;

    private void Start()
    {
        cameraTransform = transform.parent;

        if (cameraTransform == null)
        {
            enabled = false;
            return;
        }
        
        playerTransform = cameraTransform.parent;

        if (playerTransform == null)
        {
            enabled = false;
            return;
        }

        initialLocalPosition = transform.localPosition;
        initialLocalRotation = transform.localRotation;

        previousCameraPosition = cameraTransform.localPosition;
        previousCameraRotation = cameraTransform.localRotation;
        previousPlayerYaw = playerTransform.eulerAngles.y;
    }

    private void LateUpdate()
    {
        if (cameraTransform == null || playerTransform == null)
            return;

        float dt = Mathf.Max(Time.deltaTime, 0.0001f);
        
        Vector3 cameraDelta = cameraTransform.localPosition - previousCameraPosition;

        Vector3 targetPosition = initialLocalPosition + new Vector3(-cameraDelta.x * horizontalResponse * positionAmount, -cameraDelta.y * verticalResponse * positionAmount, 0f);
        
        Vector3 currentCameraEuler = cameraTransform.localEulerAngles;
        Vector3 previousCameraEuler = previousCameraRotation.eulerAngles;

        float deltaX = Mathf.DeltaAngle(previousCameraEuler.x, currentCameraEuler.x);

        float deltaZ = Mathf.DeltaAngle(previousCameraEuler.z, currentCameraEuler.z);
        
        float deltaY = Mathf.DeltaAngle(previousPlayerYaw, playerTransform.eulerAngles.y);
        
        Quaternion localTargetRotation = initialLocalRotation * Quaternion.Euler(-deltaX * rotationAmount, 0f, -deltaZ * rotationAmount);
        
        Quaternion worldYawOffset = Quaternion.AngleAxis(-deltaY * rotationAmount, Vector3.up);
        
        Quaternion targetWorldRotation = worldYawOffset * cameraTransform.rotation * localTargetRotation;

        Quaternion targetLocalRotation = Quaternion.Inverse(cameraTransform.rotation) * targetWorldRotation;

        float positionBlend = 1f - Mathf.Exp(-positionSmoothness * dt);

        float rotationBlend = 1f - Mathf.Exp(-rotationSmoothness * dt);

        transform.localPosition = Vector3.Lerp(transform.localPosition, targetPosition, positionBlend);

        transform.localRotation = Quaternion.Slerp(transform.localRotation, targetLocalRotation, rotationBlend);
        
        previousCameraPosition = cameraTransform.localPosition;
        previousCameraRotation = cameraTransform.localRotation;
        previousPlayerYaw = playerTransform.eulerAngles.y;
    }
}
