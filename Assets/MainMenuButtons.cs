using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuButtons : MonoBehaviour
{
    public int function; //0 = scene change, 1 = open game object, 2 = close game object, 3 = exit game
    public string sceneName;
    public GameObject targetObject;
    public void Press()
    {
        switch(function)
        {
            case 0: SceneManager.LoadScene(sceneName); break;
            case 1: targetObject.SetActive(true); break;
            case 2: targetObject.SetActive(false); break;
            case 3: Application.Quit(); break;
        }
    }
}
