using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public PlayerHealthScript PHS;
    public Image HPFillBar;

    private void Awake()
    {
        PHS = FindAnyObjectByType<PlayerHealthScript>();
    }

    private void Update()
    {
        HPFillBar.fillAmount = (float)(PHS.playerhealth) / (float)(PHS.maxPlayerhealth);
    }
}
