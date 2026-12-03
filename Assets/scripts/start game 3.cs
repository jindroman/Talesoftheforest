using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NewMonoBehaviourScript : MonoBehaviour
{
    [SerializeField] private TMP_Text statusLabel;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void loadscene(){
        SceneManager.LoadScene("Game");
    }
    public void quitgame(){
        Application.Quit();
    }
    public void opensettings(){
        SceneManager.LoadScene("Settings");
    }
}