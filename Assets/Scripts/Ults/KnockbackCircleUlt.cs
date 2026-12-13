using DG.Tweening;
using UnityEngine;

[CreateAssetMenu(fileName = "KnockbackCircleUlt", menuName = "Ults/KnockbackCircleUlti")]
public class KnockbackCircleUlt : Ults
{
    public GameObject circle;
    public override void Activate(GameObject player, PlayerComponents playerComponents)
    {
        playerComponents.playerAttack.canAttack = false;
        playerComponents.playerController.canMove = false;
        GameObject newCircle = Instantiate(circle, player.transform.position, Quaternion.identity);
        newCircle.GetComponent<AttackHitbox>().Initialize(this.damage, this.knockback, false);
        
        newCircle.transform.DOScale(10,0.08f).SetEase(Ease.OutQuad).OnComplete(() => {
            playerComponents.playerAttack.canAttack = true;
            playerComponents.playerController.canMove = true;
            Destroy(newCircle);
        });

    }
}
