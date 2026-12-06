using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AsteroidManager : MonoBehaviour
{
    [SerializeField] GameObject[] _asteroidPrefabs;
    [SerializeField] Vector2 _startVelocity;
    [SerializeField] Vector2 _variency;
    [SerializeField] int _level;
    [SerializeField] float _spawnbounds;
    [SerializeField] int _maxAsteroidCount;

    private GameObject[] _asteroids;

    private void Start(){
        _asteroids = new GameObject[_maxAsteroidCount];
        for (int i = 0; i < _asteroids.Length; i++){
            _asteroids[i] = Instantiate(_asteroidPrefabs[Random.Range(0, _asteroidPrefabs.Length)], transform);
            _asteroids[i].transform.position = transform.position + Vector3.right * Random.Range(-_spawnbounds/2, _spawnbounds/2);
        }
    }
    
}
