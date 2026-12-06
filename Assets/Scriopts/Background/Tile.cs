using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tile : MonoBehaviour
{
    private GameObject[] _stars;
    
    public void SpawnStars(GameObject starPrefab, int count){
        _stars = new GameObject[count];
    	for (int i = 0; i < count; i++){
    	    _stars[i] = Instantiate(starPrefab, transform);
    	}
    }
    
    public void SetStars(float _x, float _y){
        foreach (var star in _stars){
            star.transform.position = transform.position + new Vector3(Random.Range(-(_x/2), _x/2), 0, Random.Range(-(_y/2), _y/2));
            star.transform.eulerAngles = new Vector3(Random.Range(0, 360), Random.Range(0, 360), Random.Range(0, 360));
        }
    }
}
