using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Backtomenu : MonoBehaviour
{
    [SerializeField] private TMP_Text statusLabel;

    public void backtomenu(){
        SceneManager.LoadScene("Menu");
    }
}
