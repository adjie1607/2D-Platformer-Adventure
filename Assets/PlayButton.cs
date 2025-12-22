using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayButton : MonoBehaviour
{
    public Text pointsText;

    public void Setup(int score){
        gameObject.SetActive(true);
        pointsText.text = score.ToString() + "POINTS";
    }
    public  void RestartButton(){
        SceneManager.LoadScene("Asteroids");
    }
}
