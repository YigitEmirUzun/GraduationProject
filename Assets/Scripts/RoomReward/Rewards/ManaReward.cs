using UnityEngine;

[CreateAssetMenu(menuName = "RoomRewards/ManaReward")]
public class ManaReward : RoomRewards
{
    public float manaPercent;
    public override void Choose(RewardManager manager)
    {
        manager.RestorePlayerMana(manaPercent);
    }
}
