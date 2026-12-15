using UnityEngine;

public class HeadBob : MonoBehaviour
{   
    [Header("Speed Response")]
    [SerializeField] private float _referenceSpeed = 10f;
    [SerializeField] private float _headBobSpeedMultiplier = 1f;
    
    [Header("Head Bob Parameters")]
    [SerializeField] private float _bobFrequency = 8f;
    [SerializeField] private float _bobVerticalAmount = 0.035f;
    [SerializeField] private float _bobHorizontalAmount = 0.02f;
    [SerializeField] private float _bobSmoothness = 8f;
    
    private PlayerProgression _playerProgression;

    private Vector3 _initialPosition;
    private float _bobTimer;

    private void Awake()
    {
        _playerProgression = GetComponentInParent<PlayerProgression>();

        _initialPosition = transform.localPosition;
    }

    private void LateUpdate()
    {
        UpdateHeadBob();
    }

    private void UpdateHeadBob()
    {
        if (_playerProgression == null)
            return;

        float currentSpeed = _playerProgression.ActualSpeed;

        Vector3 targetPosition = _initialPosition;

        if (currentSpeed > 0.1f)
        {
            float speedRatio = currentSpeed / _referenceSpeed;

            float finalFrequency = _bobFrequency * speedRatio * _headBobSpeedMultiplier;

            _bobTimer += Time.deltaTime * finalFrequency;
            
            targetPosition.y += Mathf.Sin(_bobTimer * 2f) * _bobVerticalAmount;
            
            targetPosition.x += Mathf.Cos(_bobTimer) * _bobHorizontalAmount;
        }
        else
        {
            _bobTimer = 0f;
        }
        
        float blend = 1f - Mathf.Exp(-_bobSmoothness * Time.deltaTime);

        transform.localPosition = Vector3.Lerp(transform.localPosition, targetPosition, blend);
    }
}