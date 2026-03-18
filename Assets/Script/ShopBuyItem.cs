using UnityEngine;

public class ShopBuyItem : MonoBehaviour
{

    Player PI;
    private void Start()
    {
        PI = Player.Instance;
    }
    public void BuyHealth()
    {
        if (!PI.Pay(50)) return;
        PI.Heal(10);
        AudioManager.Instance.PlaySfX("buy");
    }

    public void BuyGrenade()
    {
        if (!PI.Pay(20)) return;
        PI.AddGrenade();
        AudioManager.Instance.PlaySfX("buy");
    }
}
