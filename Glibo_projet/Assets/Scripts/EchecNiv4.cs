using UnityEngine;
using UnityEngine.SceneManagement;

public class EchecNiv4 : MonoBehaviour
{
    public string echec = "EchecNiv4"; 

    public void ChangeLaScene()
    {
        SceneManager.LoadScene(echec);
    }
}