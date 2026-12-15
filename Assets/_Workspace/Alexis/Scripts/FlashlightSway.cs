using UnityEngine;

public class FlashlightSway : MonoBehaviour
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
        // La lampe doit être enfant direct de la caméra.
        cameraTransform = transform.parent;

        if (cameraTransform == null)
        {
            Debug.LogError(
                "FlashlightSway : aucun parent caméra trouvé.", this);
            enabled = false;
            return;
        }

        // Le joueur est supposé être parent de la caméra.
        playerTransform = cameraTransform.parent;

        if (playerTransform == null)
        {
            Debug.LogError(
                "FlashlightSway : aucun parent joueur trouvé.", this);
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

        // Déplacement de la caméra : récupère le head bob.
        Vector3 cameraDelta =
            cameraTransform.localPosition - previousCameraPosition;

        Vector3 targetPosition = initialLocalPosition + new Vector3(
            -cameraDelta.x * horizontalResponse * positionAmount,
            -cameraDelta.y * verticalResponse * positionAmount,
            0f
        );

        // Variation de la rotation verticale de la caméra.
        Vector3 currentCameraEuler = cameraTransform.localEulerAngles;
        Vector3 previousCameraEuler = previousCameraRotation.eulerAngles;

        float deltaX = Mathf.DeltaAngle(
            previousCameraEuler.x,
            currentCameraEuler.x
        );

        float deltaZ = Mathf.DeltaAngle(
            previousCameraEuler.z,
            currentCameraEuler.z
        );

        // Variation de la rotation horizontale du joueur.
        float deltaY = Mathf.DeltaAngle(
            previousPlayerYaw,
            playerTransform.eulerAngles.y
        );

        // Retard vertical et latéral en rotation locale.
        Quaternion localTargetRotation =
            initialLocalRotation * Quaternion.Euler(
                -deltaX * rotationAmount,
                0f,
                -deltaZ * rotationAmount
            );

        // Retard horizontal autour du Y GLOBAL de Unity.
        Quaternion worldYawOffset = Quaternion.AngleAxis(
            -deltaY * rotationAmount,
            Vector3.up
        );

        // Conversion de la cible monde vers l'espace local de la caméra.
        Quaternion targetWorldRotation =
            worldYawOffset *
            cameraTransform.rotation *
            localTargetRotation;

        Quaternion targetLocalRotation =
            Quaternion.Inverse(cameraTransform.rotation) *
            targetWorldRotation;

        float positionBlend =
            1f - Mathf.Exp(-positionSmoothness * dt);

        float rotationBlend =
            1f - Mathf.Exp(-rotationSmoothness * dt);

        transform.localPosition = Vector3.Lerp(
            transform.localPosition,
            targetPosition,
            positionBlend
        );

        transform.localRotation = Quaternion.Slerp(
            transform.localRotation,
            targetLocalRotation,
            rotationBlend
        );

        // Mémorise les valeurs pour la prochaine frame.
        previousCameraPosition = cameraTransform.localPosition;
        previousCameraRotation = cameraTransform.localRotation;
        previousPlayerYaw = playerTransform.eulerAngles.y;
    }
}
