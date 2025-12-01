using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public int collectiblesNumber;
    public TextMeshProUGUI collectiblesNumberText;
    public TextMeshProUGUI collectiblesNumberTotalText;

    void Start()
    {
        collectiblesNumber = 0;
        collectiblesNumberText.text = collectiblesNumber.ToString();
        collectiblesNumberTotalText.text = transform.childCount.ToString();
    }

    public void AddCollectible()
    {
        collectiblesNumber++;
        collectiblesNumberText.text = collectiblesNumber.ToString();
    }
}
