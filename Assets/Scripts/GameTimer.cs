using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEditor.UIElements;

public class GameTimer : MonoBehaviour
{
    public TMP_Text timerText;
    public TMP_Text winText;

    float time;
    float best;
    bool running = true;
    string bestKey;

    void Start()
    {
        bestKey = "BestTime_"+SceneManager.GetActiveScene().name;
        best = PlayerPrefs.GetFloat(bestKey,0f);
        winText.gameObject.SetActive(false);
    }
    void Update()
    {
        var k = Keyboard.current;
        if(k == null ) return;
        if(k.escapeKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene("LevelSelect");
            return;
        }
        if(!running)
        {
            if(k.rKey.wasPressedThisFrame)
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            if(k.nKey.wasPressedThisFrame)
                LoadNextLevel();
            return;
        }
        time +=Time.deltaTime;
        timerText.text = time.ToString("F2");
    }
    public void Finish()
    {
        if(!running) return;
        running = false;

        FreezePlayer();
        UnlockNextLevel();
        if(best <= 0f|| time<best)
        {best = time;
        PlayerPrefs.SetFloat(bestKey,best);
        PlayerPrefs.Save();
        }
        string nextHint = HasNextLevel()? "N - next level" : "N - back to levels";
        winText.text = "YOU WIN\nTime: "+time.ToString("F2") + "\nBest: "+best.ToString("F2")+"\n\nR - restart\n"+ nextHint+ "\nEsc - level select";
        winText.gameObject.SetActive(true);
    }
    void FreezePlayer()
    {
        PlayerMovement player = FindFirstObjectByType<PlayerMovement>();
        if(player == null) return;
        GrappleGun grapple = player.GetComponent<GrappleGun>();
        if(grapple != null)
        {
            grapple.StopGrapple();
            grapple.enabled = false;
        }
        player.enabled = false;
        Rigidbody rb = player.GetComponent<Rigidbody>();
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.isKinematic = true;
    }
    bool HasNextLevel()
    {
        return SceneManager.GetActiveScene().buildIndex + 1< SceneManager.sceneCountInBuildSettings;
    }

    void LoadNextLevel()
    {
        if(HasNextLevel())
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex+1);
        else
            SceneManager.LoadScene("LevelSelect");
    }
    void UnlockNextLevel()
    {
        if(!HasNextLevel()) return;
        int nextIndex = SceneManager.GetActiveScene().buildIndex+1;
        string nextPath = SceneUtility.GetScenePathByBuildIndex(nextIndex);
        string nextName = System.IO.Path.GetFileNameWithoutExtension(nextPath);
        PlayerPrefs.SetInt("Unlocked_"+nextName,1);
        PlayerPrefs.Save();
    }

}