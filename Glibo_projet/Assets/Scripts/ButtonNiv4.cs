using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonNiv4 : MonoBehaviour
{
    public string niv4 = "Niveau4"; 

    public void ChangeLaScene()
    {
        SceneManager.LoadScene(niv4);
    }
}