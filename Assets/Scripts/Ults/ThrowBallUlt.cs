using DG.Tweening;
using UnityEngine;

[CreateAssetMenu(fileName = "ThrowBallUlt", menuName = "Ults/ThrowBallUlti")]
public class ThrowBallUlt : Ults
{
    public GameObject circle;

    public override void Activate(GameObject player, PlayerComponents playerComponents)
    {
        CameraFollow camera = GameObject.FindAnyObjectByType<CameraFollow>();
        camera.hasCameraShaken = false;
        camera.ShakeCamera(0.15f, 0.3f, 1, 20, 0.6f);
        
        Vector2 moveInput = playerComponents.playerController.moveInput.normalized;
        base.Activate(player, playerComponents);

        Vector3 positions = new Vector3(player.transform.position.x, 2.5f, player.transform.position.z);
        
        GameObject newCircle = Instantiate(circle, positions, player.transform.rotation);
        
        newCircle.GetComponent<AttackHitbox>().Initialize(this.damage, this.knockback, false);

        Vector3 targetPos = Vector2.right;
        if(playerComponents.playerController.moveInput != Vector2.zero)
        {
            Vector3 dir = newCircle.transform.right * moveInput.x + newCircle.transform.forward * moveInput.y;
            targetPos = newCircle.transform.position + dir * 30f;
        }
        else
        {
            if(playerComponents.playerController.sprite.transform.localScale.x == 1)
            {
                targetPos = newCircle.transform.position + (newCircle.transform.right * 30);
            }
            else { targetPos = newCircle.transform.position - (newCircle.transform.right * 30); }
        }
        targetPos = targetPos + Vector3.up * 3;
        newCircle.transform.DOMove(targetPos, 0.7f);
        newCircle.transform.DOScale(6, 1f).SetEase(Ease.OutQuad);

    }
}
