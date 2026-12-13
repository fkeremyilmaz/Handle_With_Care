using UnityEngine;
using TMPro;
public class IUnderstandButton : MonoBehaviour
{
    public GameObject pressPlayButtonText;
    public GameObject howtoplay;
    int presses = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Press()
    {
        ++presses;
        if (presses == 1)
        {
            pressPlayButtonText.GetComponent<TextMeshProUGUI>().text = "Just kidding\r\n\r\n You control a crank in the sky. Move the crate up and down and try to survive everything. Good luck!\r\n\r\nAlso press space, q or e in game to see what happens.";
            pressPlayButtonText.GetComponent<TextMeshProUGUI>().fontSize = 18;
        }
        else if (presses == 2)
        {
            presses = 0;
            pressPlayButtonText.GetComponent<TextMeshProUGUI>().fontSize = 24;
            pressPlayButtonText.GetComponent<TextMeshProUGUI>().text = "By pressing the \"Play\" button.\n\n";
            howtoplay.SetActive(false);
        }


    }
}
