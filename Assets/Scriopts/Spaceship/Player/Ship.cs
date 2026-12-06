using UnityEngine;

public class Ship : MonoBehaviour
{
    [SerializeField] private ShipConfig _config;
    [SerializeField] private float _dexterity;
    [SerializeField] private float _leanSmoothness;
    [SerializeField] private Vector3 _pointerOffset;
    [SerializeField] private float _cameraDistance;
    [SerializeField] private Camera _camera;
    [SerializeField] private int _maxAngle;

    private Vector3 _lastPos;
    private static float _distance;
    private static float _speed;

    private static Ship _instance;

    private void Start(){
        if (_instance == null)
            _instance = this;
        else
            enabled = false;
        _lastPos = transform.position;
        _speed = _config.ShipSpeedAtLevels[LevelManager.getLevel()];
    }

    private void OnEnable(){
        LevelManager.LevelUpEvent.AddListener(OnLevelUp);
    }

    private void OnDisable(){
        LevelManager.LevelUpEvent.RemoveListener(OnLevelUp);
    }
    
    private void Update(){
        Vector3 worldVelocity = (transform.position - _lastPos) / Time.deltaTime;
        Vector3 localVelocity = _camera.transform.InverseTransformDirection(worldVelocity);
        _lastPos = transform.position;

        // 4. Calculate target tilt angles (Negative Z rolls right when moving right; Negative X pitches up when moving up)
        float targetRoll = Mathf.Clamp(-localVelocity.x * 3f, -_maxAngle, _maxAngle);

        // 5. Smoothly apply the rotation relative to the camera's forward direction
        Quaternion targetRotation = _camera.transform.rotation * Quaternion.Euler(-90, 0f, targetRoll);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, _leanSmoothness * Time.deltaTime);

        Vector3 pointerPos = Input.mousePosition;
        pointerPos.z = _cameraDistance;
        if (_getMouseButton(0)){
            Vector3 targetPos = Vector3.Lerp(transform.position, _camera.ScreenToWorldPoint(pointerPos) + _pointerOffset, _dexterity * Time.deltaTime);
            transform.position = targetPos;
        }
        _distance += _speed * Time.deltaTime;
    }

    public void OnLevelUp(){
        _speed = _config.ShipSpeedAtLevels[LevelManager.getLevel()];
    }

    public static float getDistance(){
        return _distance;
    }

    public static float getSpeed(){
        return _speed;
    }

    private bool _getMouseButton(int butt){
        return Input.GetMouseButton(butt);
    }
}
