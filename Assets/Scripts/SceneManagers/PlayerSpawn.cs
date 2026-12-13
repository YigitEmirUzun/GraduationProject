using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;

public class PlayerSpawn : MonoBehaviour
{
    private GameObject playerSpawnPoint;
    private GameObject player;

    private void Awake()
    {
        player = GameObject.Find("Player");
        if (player == null) { Debug.Log("oyuncu bulunamadý!"); }

        playerSpawnPoint = GameObject.Find(SceneTransition.spawnPoint);
        if (playerSpawnPoint == null) { playerSpawnPoint = GameObject.Find("RoomSpawnPoint"); }

        Debug.Log(SceneTransition.spawnPoint);

        player.GetComponent<Rigidbody>().position = playerSpawnPoint.transform.position;
    }

}