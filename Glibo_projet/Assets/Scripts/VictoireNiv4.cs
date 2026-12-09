using UnityEngine;
using UnityEngine.SceneManagement;

public class VictoireNiv4 : MonoBehaviour
{
    public string succes = "SuccesNiv4"; 

    public void ChangeLaScene()
    {
        SceneManager.LoadScene(succes);
    }
}