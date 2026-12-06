using UnityEngine;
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
