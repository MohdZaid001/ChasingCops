using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RankingManager : MonoBehaviour
{
    public ScoreManager scoreManager;

    public GameObject playerRankingView;
    public TMP_Text[] playerName;

    [Header("Sign in")]
    public GameObject playerSigninPanel;
    public TMP_InputField playerNameIP;
    public Button viewRankingsBtn;

    [Header("Update Name")]
    public GameObject playerUpdatePanel;
    public TMP_InputField playerUpdateName;
    public Button UpdateBtn;

    private TMP_Text updateButtonText;

    private void Awake()
    {
        updateButtonText =
            UpdateBtn.GetComponentInChildren<TMP_Text>();

        playerNameIP.characterLimit = 20;
        playerUpdateName.characterLimit = 20;
    }

    private void OnEnable()
    {
        playerNameIP.onValueChanged.AddListener(
            ValidateName);

        playerUpdateName.onValueChanged.AddListener(
            ValidateUpdateName);

        RefreshPlayerName();

        ValidateName(playerNameIP.text);
        ValidateUpdateName(playerUpdateName.text);

        if (string.IsNullOrWhiteSpace(
            PlayerPrefs.GetString("Name", "")))
        {
            playerSigninPanel.SetActive(true);
            playerRankingView.SetActive(false);
        }
    }

    private void OnDisable()
    {
        playerNameIP.onValueChanged.RemoveListener(
            ValidateName);

        playerUpdateName.onValueChanged.RemoveListener(
            ValidateUpdateName);
    }

    private bool IsValidName(string value)
    {
        return NameModeration.IsAllowed(value);
    }

    private void ValidateName(string value)
    {
        viewRankingsBtn.interactable =
            IsValidName(value);
    }

    private void ValidateUpdateName(string value)
    {
        string name = value.Trim();

        bool unchanged =
            string.IsNullOrEmpty(name) ||
            name == PlayerPrefs.GetString("Name", "");

        if (updateButtonText != null)
        {
            updateButtonText.text =
                unchanged ? "Back" : "Update";
        }

        UpdateBtn.interactable =
            unchanged || IsValidName(name);
    }

    private void RefreshPlayerName()
    {
        string name = PlayerPrefs.GetString(
            "Name", "Guest");

        foreach (TMP_Text text in playerName)
        {
            if (text != null)
                text.text = name;
        }
    }

    public void OnClickViewRankings()
    {
        string name = playerNameIP.text.Trim();

        if (!IsValidName(name))
            return;

        PlayerPrefs.SetString("Name", name);
        PlayerPrefs.Save();
        PlayerPrefs.SetInt("LeaderboardJoined", 1);
        PlayerPrefs.Save();

        RefreshPlayerName();

        playerSigninPanel.SetActive(false);
        playerRankingView.SetActive(true);

        scoreManager.SubmitScore();
    }

    public void OpenUpdateNamePanel()
    {
        playerUpdateName.text =
            PlayerPrefs.GetString("Name", "");

        playerSigninPanel.SetActive(false);
        playerUpdatePanel.SetActive(true);

        ValidateUpdateName(playerUpdateName.text);
    }

    public void OnClickUpdate()
    {
        string name = playerUpdateName.text.Trim();

        string oldName =
            PlayerPrefs.GetString("Name", "");

        if (!string.IsNullOrEmpty(name) &&
            name != oldName)
        {
            if (!IsValidName(name))
                return;

            PlayerPrefs.SetString("Name", name);
            PlayerPrefs.Save();

            RefreshPlayerName();

            scoreManager.SubmitScore();
        }

        playerSigninPanel.SetActive(false);
        playerUpdatePanel.SetActive(false);
    }

    public void OpenRanking()
    {
        bool joined =
            PlayerPrefs.GetInt("LeaderboardJoined", 0) == 1;

        string playerName =
            PlayerPrefs.GetString("Name", "");

        if (!joined || string.IsNullOrWhiteSpace(playerName))
        {
            playerSigninPanel.SetActive(true);
            playerRankingView.SetActive(false);
            return;
        }

        playerSigninPanel.SetActive(false);
        playerRankingView.SetActive(true);

        scoreManager.SubmitScore();
    }
}