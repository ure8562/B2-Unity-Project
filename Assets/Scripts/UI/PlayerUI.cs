using UnityEngine;
using UnityEngine.UI;

public class PlayerUI : MonoBehaviour
{
    public Slider hpSlider;
    private Player player;

    void Start()
    {
        player = FindFirstObjectByType<Player>();
        if (player != null)
        {
            hpSlider.maxValue = player.maxHP;
            hpSlider.value = player.maxHP;
        }
    }

    void Update()
    {
        if (player != null)
            hpSlider.value = player.CurrentHP;
    }
}
