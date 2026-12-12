using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChange : MonoBehaviour
{
    public void PlayGame() {
        SceneManager.LoadScene("Scenes/SampleScene");

    }
    public void HowToPlay() {
        SceneManager.LoadScene("Scenes/Tutorial");
    }
    public void ReturnToMain() {
        SceneManager.LoadScene("Scenes/mainMenu");
    }
    public void Credits() {
        SceneManager.LoadScene("Scenes/Credits");
    }

}
