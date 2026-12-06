using UnityEngine;
using UnityEngine.Events;

public class LevelManager : MonoBehaviour{
    [SerializeField] private float[] _levelDistances; 
    public static UnityEvent LevelUpEvent = new UnityEvent();
    public static UnityEvent OnGameFinished = new UnityEvent();
    private static int _currentLevel = 0;
    private static LevelManager _instance;

    private void Start(){
        if (_instance == null)
            _instance = this;
        else
            enabled = false;

        for (int i = 1; i < _levelDistances.Length; i++)
            if (_levelDistances[i] < _levelDistances[i-1])
                Debug.LogError("illegal levelDistances value: every level must be longer then the previous one");
    }

    private static void LevelUp(){
        _currentLevel++;
        if (_currentLevel == _instance._levelDistances.Length)
            OnGameFinished?.Invoke();
        else
            LevelUpEvent?.Invoke();
    }

    public static int getLevel(){
        return _currentLevel;
    }

    private void Update(){
        if (Ship.getDistance() > _levelDistances[_currentLevel])
            LevelUp();
    }
}