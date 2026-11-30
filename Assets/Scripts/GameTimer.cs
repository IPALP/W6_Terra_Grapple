using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;
public class GameTimer : MonoBehaviour
{
    public TMP_Text timerText;
    public TMP_Text winText;

    float time;
    float best;
    bool running = true;

    void Start()
    {
        best = PlayerPrefs.GetFloat("BestTime", 0f);
        winText.gameObject.SetActive(false);
    }

    void Update()
    {
        if(!running)
        {
            if(Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            return;
        }
        time +=Time.deltaTime;
        timerText.text = time.ToString("F2");
    }
    public void Finish()
    {
        if(!running) return;
        running = false;

        if(best <= 0f || time<best)
        {
            best = time;
            PlayerPrefs.SetFloat("BestTime", best);
            PlayerPrefs.Save();
        }

        winText.text = "YOU WIN\nTime: " + time.ToString("F2")+"\nBest: "+ best.ToString("F2") + "\nPress R to restart";
        winText.gameObject.SetActive(true);
    }
}
