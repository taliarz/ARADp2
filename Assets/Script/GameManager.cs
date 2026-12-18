using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [SerializeField] private Transform arCamera;      // the Main Camera under Camera Offset
    [SerializeField] private GameObject gameRoot;     // holds the game, starts inactive
    [SerializeField] private GameObject startPanel;   // screen UI with Start button, starts inactive
    [SerializeField] private float distanceInFront = 1.5f;
    [SerializeField] private GameObject endPanel;      // end screen, starts inactive
    [SerializeField] private TMP_Text finalScoreText;  // text inside the end screen

    [SerializeField] private TMP_Text highScoreText;   // shown on the start screen and end screen
    [SerializeField] private GameObject titlePanel;       // shown when the app opens
    [SerializeField] private TMP_Text titleHighScoreText; // high score on the title screen
    [SerializeField] private TMP_Text dodgedText;  // HUD shown during play
    [SerializeField] private GameObject healthPanel;  // parent that holds the heart images
    [SerializeField] private Image[] heartImages;     // one Image per heart, left to right
    [SerializeField] private Sprite heartSprite;      // your heart image // hearts HUD shown during play
    [SerializeField] private AudioSource sfxSource;  // on the GameManager object
    [SerializeField] private AudioClip dodgeClip;
    [SerializeField] private AudioClip hitClip;
    private const int MaxHealth = 3;
    public Vector3 PlayerPosition => arCamera.position;
    public int HighScore { get; private set; }

    public bool IsPlaying { get; private set; }
    public Vector3 StartPosition { get; private set; }
    public Quaternion StartRotation { get; private set; }

    // Called by PrefabCreator when the poster is detected
    public void ShowGame()
    {
        titlePanel.SetActive(false);
        PlaceGameInFront(arCamera.position, arCamera.rotation);
        gameRoot.SetActive(true);
        startPanel.SetActive(true);
        UpdateHighScoreText();
    }

    // Connected to the Start button's OnClick
    public void OnStartPressed()
    {
        StartPosition = arCamera.position;
        StartRotation = arCamera.rotation;

        Health = 3;
        Score = 0;

        PlaceGameInFront(StartPosition, StartRotation);

        startPanel.SetActive(false);
        UpdateDodgedText();
        UpdateHealthText();
        IsPlaying = true;
        Debug.Log("Game started. Start height: " + StartPosition.y);
    }



    // How far the phone has moved from the start pose:
    // x = left/right, y = up/down, z = towards/away from the game.
    // Uses yaw only, so tilting the phone doesn't count as dodging.
    public Vector3 GetOffsetFromStart()
    {
        Quaternion yaw = Quaternion.Euler(0f, StartRotation.eulerAngles.y, 0f);
        return Quaternion.Inverse(yaw) * (arCamera.position - StartPosition);
    }

    private void PlaceGameInFront(Vector3 origin, Quaternion facing)
    {
        Quaternion yaw = Quaternion.Euler(0f, facing.eulerAngles.y, 0f);
        Vector3 forward = yaw * Vector3.forward;

        gameRoot.transform.position = origin + forward * distanceInFront;
        gameRoot.transform.rotation = Quaternion.LookRotation(-forward, Vector3.up);
    }

    public int Health { get; private set; } = 3;
    public int Score { get; private set; }

    public void TakeHit()
    {
        if (!IsPlaying) return;

        Health--;
        PlaySound(hitClip);
        UpdateHealthText();
        Debug.Log("Hit! Health: " + Health);

        if (Health <= 0)
        {
            EndGame();
        }
    }

    public void AddDodge()
    {
        if (!IsPlaying) return;

        Score++;
        PlaySound(dodgeClip);
        UpdateDodgedText();
        Debug.Log("Dodged! Score: " + Score);
    }

    private void EndGame()
    {
        IsPlaying = false;
        ClearBlocks();
        UpdateHealthText(false);
        UpdateDodgedText(false);

        bool newHighScore = Score > 0 && Score > HighScore;
        if (newHighScore)
        {
            HighScore = Score;
            PlayerPrefs.SetInt("HighScore", HighScore);
            PlayerPrefs.Save();
        }

        string message = newHighScore ? "New high score!" : (Score > 0 ? "Good job!" : "Keep trying!");
        finalScoreText.text = message + "\nScore: " + Score;
        endPanel.SetActive(true);
        UpdateHighScoreText();
    }

    // Connected to the Restart button's OnClick
    public void Restart()
    {
        ClearBlocks();
        endPanel.SetActive(false);
        startPanel.SetActive(true);
        UpdateHighScoreText();
    }

    private void ClearBlocks()
    {
        foreach (Block block in FindObjectsByType<Block>(FindObjectsSortMode.None))
        {
            Destroy(block.gameObject);
        }
    }

    private void Awake()
    {
        HighScore = PlayerPrefs.GetInt("HighScore", 0);
        titlePanel.SetActive(true);
        UpdateHighScoreText();
    }

    private void UpdateHighScoreText()
    {
        string text = "High Score: " + HighScore;
        if (highScoreText != null) highScoreText.text = text;
        if (titleHighScoreText != null) titleHighScoreText.text = text;
    }

    private void UpdateDodgedText(bool visible = true)
    {
        if (dodgedText == null) return;

        dodgedText.gameObject.SetActive(visible);
        dodgedText.text = "Dodged: " + Score;
    }


    private void UpdateHealthText(bool visible = true)
    {
        if (healthPanel != null) healthPanel.SetActive(visible);
        if (!visible) return;

        for (int i = 0; i < heartImages.Length; i++)
        {
            if (heartImages[i] == null) continue;

            heartImages[i].sprite = heartSprite;
            // Remaining hearts are solid, lost hearts are faded
            heartImages[i].color = i < Health ? Color.white : new Color(1f, 1f, 1f, 0.2f);
        }
    }

    private void PlaySound(AudioClip clip)
    {
        if (sfxSource != null && clip != null)
            sfxSource.PlayOneShot(clip);
    }

}