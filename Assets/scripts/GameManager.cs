using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEditor;

public class GameManager : MonoBehaviour
{
    public TextMeshProUGUI scoreText;

    [Header("Death Screen")]
    public GameObject deathScreen;
    public TextMeshProUGUI finalScoreText;
    public GameObject[] gameplayUI;   // score sign, combo text, etc.

    private int score;
    private bool isDead;

    private Blade blade;
    private Spawner spawner;

    private void Awake()
    {
        blade = FindFirstObjectByType<Blade>();
        spawner = FindAnyObjectByType<Spawner>();
    }

    private void Start()
    {
        NewGame();
    }

    private void NewGame()
    {
        isDead = false;
        Time.timeScale = 1f;

        score = 0;
        scoreText.text = score.ToString();

        if (deathScreen != null) deathScreen.SetActive(false);
        foreach (GameObject ui in gameplayUI)
            if (ui != null) ui.SetActive(true);

        if (ComboMultiplier.Instance != null)
            ComboMultiplier.Instance.ResetCombo();
    }

    public int increaseScore(Vector3 slicePosition, int basePoints = 1)
    {
        if (isDead) return 1;

        int multiplier = ComboMultiplier.Instance != null
            ? ComboMultiplier.Instance.RegisterSlice(slicePosition)
            : 1;

        score += basePoints * multiplier;
        scoreText.text = score.ToString();

        return multiplier;
    }

    public void explode()
    {
        if (isDead) return;   // stops a second bomb triggering it twice
        isDead = true;

        blade.enabled = false;
        spawner.enabled = false;

        foreach (GameObject ui in gameplayUI)
            if (ui != null) ui.SetActive(false);

        if (finalScoreText != null)
            finalScoreText.text = "Score: " + score;

        deathScreen.SetActive(true);
    }
    
    public void LoadMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Menu");   // change to your scene's name
    }

    // Hook this up to the Restart button's OnClick
    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}

/*using UnityEngine;
using TMPro;

using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public TextMeshProUGUI scoreText;

    private int score;

    private Blade blade;
    private Spawner spawner;

    private void Awake()
    {
        blade = FindFirstObjectByType<Blade>();
        spawner = FindAnyObjectByType<Spawner>();
    }

    private void Start()
    {
        NewGame();
    }

    private void NewGame()
    {
        score = 0;
        scoreText.text = score.ToString(); 
        
        if (ComboMultiplier.Instance != null)
            ComboMultiplier.Instance.ResetCombo();
    }
    public int increaseScore(Vector3 slicePosition, int basePoints = 1)
    {
        int multiplier = ComboMultiplier.Instance != null
            ? ComboMultiplier.Instance.RegisterSlice(slicePosition)
            : 1;
 
        score += basePoints * multiplier;
        scoreText.text = score.ToString();

        return multiplier; 
    }

   // public void increaseScore()
   // {
       // score++;
       // scoreText.text = score.ToString();
        
   // }

    public void explode()
    {
        blade.enabled = false;
        spawner.enabled = false;
    }

}
*/
