using DG.Tweening;
using UnityEngine;

[CreateAssetMenu(fileName = "ThrowBallUlt", menuName = "Ults/ThrowBallUlti")]
public class ThrowBallUlt : Ults
{
    public GameObject circle;

    public override void Activate(GameObject player, PlayerComponents playerComponents)
    {
        Vector2 moveInput = playerComponents.playerController.moveInput;
        base.Activate(player, playerComponents);
        
        GameObject newCircle = Instantiate(circle, player.transform.position, player.transform.rotation);
        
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
        newCircle.transform.DOMove(targetPos, 1.99f);
        newCircle.transform.DOScale(10, 1f).SetEase(Ease.OutQuad);

    }
}
