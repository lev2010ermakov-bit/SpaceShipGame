using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Background : MonoBehaviour
{
    [SerializeField] private Camera _camera;
    [SerializeField] private Color[] _levelColors;
    [SerializeField] private GameObject _starPrefab;
    [SerializeField] private int _starCount;
    [SerializeField] private float _tileWidth, _tileHeight; 
    private Transform[] _tilesT;
    private Tile[] _tiles;
    private static Background _instance;
    
    private void Start(){
        if (_instance == null)
            _instance = this;
        else
            enabled = false;

    	_tiles = new Tile[transform.childCount];
    	_tilesT = new Transform[transform.childCount];
        for (int i=0; i < transform.childCount; i++){
            _tilesT[i] = transform.GetChild(i);
            _tiles[i] = transform.GetChild(i).gameObject.GetComponent<Tile>();
        }
        foreach (var t in _tiles){
            t.SpawnStars(_starPrefab, _starCount/2);
            t.SetStars(_tileWidth, _tileHeight);
        }
        for (int i = 0; i < _tilesT.Length; i++)
            _tilesT[i].position = transform.position + Vector3.forward * _tileHeight * i;
    }

    private void OnEnable(){
        LevelManager.LevelUpEvent.AddListener(OnLevelUP);
    }

    public void OnLevelUP(){
        _camera.backgroundColor = _levelColors[LevelManager.getLevel()];
    }
    
    private void Update(){
        _moveTiles();
    }
    
    private void _moveTiles(){
        for (int i = 0; i < _tilesT.Length; i++){
            _tilesT[i].position -= Vector3.forward * Ship.getSpeed() * Time.deltaTime;
            if (_tilesT[i].position.z <= -_tileHeight * (_tilesT.Length -1)){
                _tilesT[i].position = transform.position + Vector3.forward * _tileHeight;
                _tiles[i].SetStars(_tileWidth, _tileHeight);
            }
        }
    }
}
