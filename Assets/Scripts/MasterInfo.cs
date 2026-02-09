using UnityEngine;
using TMPro;

public class MasterInfo : MonoBehaviour
{
    public static int coinCount = 0;
    [SerializeField] GameObject coinDisplay;
    public static int distanceRun;
    [SerializeField] int internalDistance;
    [SerializeField] GameObject runDisplay;


    private void Update()
    {
        internalDistance = distanceRun;
        coinDisplay.GetComponent<TMPro.TMP_Text>().text = "COINS: " + coinCount;
        runDisplay.GetComponent<TMPro.TMP_Text>().text = "DISTANCE: " + distanceRun;

    }
}
