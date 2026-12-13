using UnityEngine;

[CreateAssetMenu(menuName = "RoomRewards/HealReward")]
public class HealReward : RoomRewards
{
    public float healPercent;
    public override void Choose(RewardManager manager)
    {
        manager.HealPlayer(healPercent);
    }
}
