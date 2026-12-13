using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RunManager : MonoBehaviour
{
    public List<string> biome1Scenes;

    public float maxRoomCount;
    public float minRoomCount;

    public float roomCount;
    float currentRoomCount;

    float currentBiome = 1;
    private void Awake()
    {
        roomCount = Random.Range(minRoomCount,maxRoomCount);
        currentRoomCount = 0;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void LoadRandomScene()
    {
        if(currentRoomCount != roomCount)
        {
            int randomNumber = Random.Range(0, biome1Scenes.Count);
            string sceneName = biome1Scenes[randomNumber];
            biome1Scenes.RemoveAt(randomNumber);
            StartCoroutine(SceneChangeRoutine(sceneName));
        }
    }

    public IEnumerator SceneChangeRoutine(string sceneName)
    {
        yield return new WaitForSeconds(1);
        SceneManager.LoadScene(sceneName);
    }
}
