using DG.Tweening;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class RoomTranslator : MonoBehaviour, IInteractable
{
    
    public bool isOpen = false;
    [SerializeField]private GameObject magicBall;
    public GameObject buttonSprite;
    public Image fadeUI;

    private RunManager runManager;
    private PlayerComponents playerComponents;
    private CameraFollow mainCam;

    void Start()
    {
        runManager = FindAnyObjectByType<RunManager>();
        fadeUI = GameObject.Find("FadeUI").GetComponent<Image>();
        mainCam = FindAnyObjectByType<CameraFollow>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Interact()
    {
        if (isOpen)
        {
            StartCoroutine(LoadSceneRoutine());
        }
        else
        {
            magicBall.transform.DOShakePosition(0.2f,0.1f,30);
        }
    }

    IEnumerator LoadSceneRoutine()
    {
        playerComponents = FindAnyObjectByType<PlayerComponents>();
        buttonSprite.SetActive(false);
        playerComponents.playerController.canMove = false;
        playerComponents.playerController.rb.linearVelocity = Vector3.zero;
        playerComponents.playerAnimations.currentState = PlayerAnimations.PlayerState.Idle;
        playerComponents.playerController.enabled = false;
        magicBall.transform.DOMoveY(magicBall.transform.position.y + 20,1);
        magicBall.transform.DOShakePosition(1, 0.2f, 40);
        yield return new WaitForSeconds(1);
        magicBall.transform.DOScale(new Vector3(20,20,20),0.3f).OnComplete(() => 
        {   magicBall.transform.DOScale(new Vector3(20, 90, 20), 0.3f);
            mainCam.ShakeCamera(0, 0, 1f, 40, 0.4f);
        });
        yield return new WaitForSeconds(0.6f);
        fadeUI.DOFade(1f, 0.1f);
        playerComponents.playerController.enabled = true;
        playerComponents.playerController.canMove = true;
        runManager.LoadRandomScene();

    }
}
