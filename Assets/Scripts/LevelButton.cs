using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

[RequireComponent(typeof(Button))]
public class LevelButton : MonoBehaviour
{
    public string sceneName = "Level1";
    public string displayName = "Level 1";
    public TMP_Text label;
    public bool unlockedByDefault = false;

    void Start()
    {
        Button button = GetComponent<Button>();
        bool unlocked = unlockedByDefault || PlayerPrefs.GetInt("Unlocked_" + sceneName, 0) == 1;

        if(!unlocked)
        {
            label.text = displayName + "\nLocked";
            button.interactable = false;
            return;
        }

        float best = PlayerPrefs.GetFloat("BestTime_"+ sceneName, 0f);
        label.text = displayName + "\n" + (best > 0f ? "Best: " + best.ToString("F2") : "--");
        button.onClick.AddListener(() => SceneManager.LoadScene(sceneName));
    }
}