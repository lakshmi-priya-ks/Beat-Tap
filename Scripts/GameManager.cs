using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public int score = 0;
    public int combo = 0;

    public TMP_Text scoreText;
    public TMP_Text comboText;
    public TMP_Text resultText;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        UpdateUI();
        resultText.gameObject.SetActive(false);
    }

    public void Hit()
    {
        score += 100;
        combo++;

        resultText.gameObject.SetActive(true);
        resultText.text = "Perfect!";

        UpdateUI();

        CancelInvoke(nameof(HideResult));
        Invoke(nameof(HideResult), 0.5f);
    }

    public void Miss()
    {
        combo = 0;

        resultText.gameObject.SetActive(true);
        resultText.text = "Miss!";

        UpdateUI();

        CancelInvoke(nameof(HideResult));
        Invoke(nameof(HideResult), 0.5f);
    }

    void HideResult()
    {
        resultText.gameObject.SetActive(false);
    }

    void UpdateUI()
    {
        scoreText.text = "Score: " + score;
        comboText.text = "Combo: " + combo;
    }
}