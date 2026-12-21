using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;
using UnityEngine.SceneManagement;
public class GameManager : MonoBehaviour
{
    public bool online = false;
    public Upgrade upgrade;
    public ShopManager shopManager;
    public AdsManager adsManager;

    public GameObject playCam;
    public GameObject menuCam;
    public bool play = false;
    private bool isGamePaused = false;
    private bool leaderboardDirty;
    private int cachedCoins = -1;
    private int cachedDiamonds = -1;
    private int cachedScore = -1;
    private int cachedHighScore = -1;
    private int cachedLastScore = -1;
    private int cachedCoinCollects = -1;
    private int cachedTotalPlay = -1;

    private bool leaderboardSyncRunning;

    public GameObject ScorePanel;
    public GameObject highScoreScreen;
    public GameObject[] itemTimer; // 0--Shield, 1--Magnet, 2--Gun, 3--Extra
    public GameObject[] hearts;
    public GameObject[] Smokes1;
    public GameObject[] Smokes2;
    public Image[] optionButtons;
    public GameObject[] optionsPanel;
    public GameObject prefabExplosion;
    public GameObject prefabShieldHit;
    public GameObject bonus;
    public GameObject ChallengePopUp;
    public Transform bonusSpawn;
    public GameObject StartPlayBtn;
    public GameObject MainMenu;
    public GameObject controlMenu;
    public GameObject menuBack;
    public GameObject shopObj;
    public GameObject cams;
    public GameObject playScreen;
    public Text challengeTxt;
    public Text TitleChallengeTxt;
    public TMP_Text[] currentScoreText;
    public Text highScoreText;
    public TMP_Text[] highScoreText1;
    public TMP_Text pauseHighScoreText;
    public TMP_Text lastScoreText;
    public TMP_Text[] coinsText;
    public TMP_Text[] diamondsText;
    public TMP_Text[] coinCollect;
    public TMP_Text totalPlay;

    public GameObject RetryMenu;
    public Button RetryAD;
    public Button RetryDiamond;
    public GameObject RetryDiamondPanel;
    public GameObject no_Internet_Panel;
    public ComboZone[] comboZone;

    public int score = 0;
    private int playerLife = 3;
    private const int maxLife = 3;
    private float nextTime = 0.0f;
    private bool isInvincible = false;
    private bool isDead = false;
    private float interval = 0.1f;
    // Preserve the old progression for EnemySpawner and ChunkLoader.
    private int worldProgress;
    private int survivalTicks;

    public void AwardPoliceBonus(bool truck, int combo)
    {
        if (!play || startMenu || isDead || isGamePaused) return;
        int multiplier = Mathf.Max(1, combo);
        worldProgress += 6 * multiplier;
        IncreaseScore((truck ? 10 : 5) * Mathf.Min(5, multiplier));
    }
    private bool startMenu = true;
    private bool shield = false;
    private Slider shieldSlider;
    private bool isHighScore = false;
    private GameObject canvas;
    public GameObject[] player;
    private EnemySpawner enemySpawner;
    private AudioSource[] audioSources;

    public TMP_Text doubleRewardCoinText;
    public TMP_Text doubleRewardScoreText;
    public GameObject doubleRewardScreen;
    public Button doubleRewardBtn;

    void Start()
    {

        PlayerPrefs.SetInt("CoinCollects", 0);
        Time.timeScale = 1f;
        StartPlayBtn.SetActive(false);
        Invoke("ActiveStartPlayBtn", 1f);
        playCam.SetActive(false);
        menuCam.SetActive(true);

        play = false;

        audioSources = GetComponents<AudioSource>();
        RetryMenu.SetActive(false);
        playScreen.SetActive(false);
        canvas = GameObject.FindGameObjectWithTag("Canvas");
        enemySpawner = GetComponent<EnemySpawner>();
        nextTime = interval;
    }

    public void ActiveStartPlayBtn()
    {
        StartPlayBtn.SetActive(true);
    }

    public void EndGame()
    {
        if (!startMenu)
        {
            play = false;
            audioSources[1].Stop();
            startMenu = true;
            StartPlayBtn.SetActive(true);

            MainMenu.SetActive(false);
            controlMenu.SetActive(true);
            menuBack.SetActive(false);
            shopObj.SetActive(true);
            cams.SetActive(false);

            playScreen.SetActive(false);
            playCam.SetActive(false);
            menuCam.SetActive(true);

            if (isHighScore)
            {
                isHighScore = false;
                doubleRewardScoreText.text = "High Score: " + PlayerPrefs.GetInt("HighScore");
                // highScoreScreen.SetActive(true);

            }
            else
            {
                doubleRewardScoreText.text = "Last Score: " + PlayerPrefs.GetInt("LastScore");
                // highScoreScreen.SetActive(false);
            }
            GamePause(false);
            PlayerPrefs.Save();
            if (leaderboardDirty || PlayerPrefs.GetInt("LeaderboardPending", 0) == 1)
                SyncLeaderboardScore();
            adsManager.LoadBanner();


            // to laad add every 6th play but stop for now
            //if (PlayerPrefs.GetInt("TotalPlay", 0) % 6 == 0)
            //{
            //    adsManager.InterstitialADWatch();
            //}
        }
    }

    // leaderboad
    private async void SyncLeaderboardScore()
    {
        if (PlayerPrefs.GetInt("LeaderboardJoined", 0) != 1)
            return;

        if (leaderboardSyncRunning || !online ||
            string.IsNullOrWhiteSpace(
                PlayerPrefs.GetString("Name", "")))
            return;

        leaderboardSyncRunning = true;

        int submittedScore = UnityLeaderboardService.BestScore;

        try
        {
            await UnityLeaderboardService.SyncProfileAsync();

            if (submittedScore == UnityLeaderboardService.BestScore)
            {
                leaderboardDirty = false;
                PlayerPrefs.SetInt("LeaderboardPending", 0);
                PlayerPrefs.Save();
            }
        }
        catch (System.Exception exception)
        {
            Debug.LogWarning(
                "Leaderboard sync pending: " + exception.Message
            );
        }
        finally
        {
            leaderboardSyncRunning = false;
        }
    }

    public void ChangeColor()
    {
        PlayerBtnSound();
        // MeshRenderer playerMesh = player[PlayerPrefs.GetInt("CurrentPlayer")].GetComponentInChildren<MeshRenderer>();
        // playerMesh.material.color = new Color(Random.Range(0f, 1f), Random.Range(0f, 1f), Random.Range(0f, 1f), 1f);
    }

    public bool SetShield()
    {
        //Return if shield was changed or not
        bool ret = !shield;
        shield = true;
        if (!PlayerPrefs.HasKey("ShieldTimer"))
        {
            PlayerPrefs.SetFloat("ShieldTimer", upgrade.shieldDuration[PlayerPrefs.GetInt("shieldLevel") - 1]);
        }

        itemTimer[0].SetActive(true);
        shieldSlider = itemTimer[0].GetComponentInChildren<Slider>();
        shieldSlider.maxValue = PlayerPrefs.GetFloat("ShieldTimer");
        shieldSlider.value = shieldSlider.maxValue;

        return ret;
    }

    void ShieldTimer()
    {
        shield = false;
        if (upgrade.blast[PlayerPrefs.GetInt("shieldLevel") - 1])
        {
            //Blast....
        }
        itemTimer[0].SetActive(false);
    }

    public void StartGame()
    {
        if (startMenu && Time.time > 1f)
        {

            adsManager.DestroyBanner();
            GamePause(false);
            nextTime = Time.time + interval;
            PlayerPrefs.SetInt("DoubleRewardClaimed", 0);
            score = 0;
            play = true;
            playCam.gameObject.SetActive(true);
            menuCam.SetActive(false);
            audioSources[1].Play();
            startMenu = false;
            StartPlayBtn.SetActive(false);
            MainMenu.SetActive(false);
            controlMenu.SetActive(false);
            playScreen.SetActive(true);
            PlayerPrefs.SetInt("CoinCollects", 0);
            shopManager.OnOpenMenu();
            if (!PlayerPrefs.HasKey("TotalPlay"))
            {
                PlayerPrefs.SetInt("TotalPlay", 0);

            }
            PlayerPrefs.SetInt("TotalPlay", PlayerPrefs.GetInt("TotalPlay") + 1);

            menuBack.SetActive(true);
            shopObj.SetActive(false);
            cams.SetActive(true);
        }
    }

    public bool IsShield()
    {
        return shield;
    }

    void Update()
    {
        if (online && no_Internet_Panel != null && no_Internet_Panel.activeSelf)
            no_Internet_Panel.SetActive(false);

        if (play && !isDead && !isGamePaused && Time.time >= nextTime)
        {
            worldProgress++;
            if (++survivalTicks >= 5)
            {
                survivalTicks = 0;
                IncreaseScore();
            }
            nextTime = Time.time + interval;
        }

        if (shield)
        {
            shieldSlider.value -= Time.deltaTime;
            if (shieldSlider.value <= 0f)
                ShieldTimer();
        }
    }

    private void LateUpdate()
    {
        RefreshUI();

        bool canDouble = online && !play && cachedCoinCollects > 0 &&
            PlayerPrefs.GetInt("DoubleRewardClaimed", 0) == 0 &&
            adsManager != null && adsManager.IsRewardedReady;

        if (doubleRewardBtn.interactable != canDouble)
            doubleRewardBtn.interactable = canDouble;
    }

    public bool IsDead()
    {
        return isDead;
    }

    public int IncreaseCoins(int nb = 1)
    {
        if (nb <= 0) return PlayerPrefs.GetInt("Coins", 0);
        PlayerPrefs.SetInt("CoinCollects", PlayerPrefs.GetInt("CoinCollects", 0) + nb);
        PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins", 0) + nb);
        return PlayerPrefs.GetInt("Coins", 0);
    }

    public bool GetStartMenu()
    {
        return startMenu;
    }

    public int IncreaseScore(int nb = 1)
    {
        if (startMenu || isDead)
            return score;

        if (nb > 1)
        {
            GameObject bonusText = Instantiate(bonus, bonusSpawn);
            bonusText.transform.SetParent(canvas.transform);
            bonusText.GetComponent<Text>().text = "+" + nb;
            Destroy(bonusText, 1f);
        }

        score += nb;

        PlayerPrefs.SetInt("LastScore", score);

        if (PlayerPrefs.HasKey("HighScore"))
        {
            if (PlayerPrefs.GetInt("HighScore") < score)
            {
                isHighScore = true;
                PlayerPrefs.SetInt("HighScore", score);
                leaderboardDirty = true;
                PlayerPrefs.SetInt("LeaderboardPending", 1);
            }
        }
        else
        {
            PlayerPrefs.SetInt("HighScore", score);
            leaderboardDirty = true;
            PlayerPrefs.SetInt("LeaderboardPending", 1);
        }
        return score;
    }

    public void PlayerBtnSound()
    {
        audioSources[4].Play();
    }

    // Legacy accessor used by the spawner and biome selector only.
    // The displayed and submitted score is the public score field.
    public int GetScore()
    {
        return worldProgress;
    }

    public void PlayExplosion()
    {
        audioSources[2].Play();
    }

    public int DecreaseLife(int nb = 1)
    {
        if (isInvincible || isDead || nb <= 0)
            return playerLife;

        playCam.GetComponent<Animation>().Play();
        if (shield)
        {
            Instantiate(prefabShieldHit, player[PlayerPrefs.GetInt("CurrentPlayer")].transform.position, Quaternion.identity);
            shield = false;
            if (upgrade.blast[PlayerPrefs.GetInt("shieldLevel") - 1])
            {
                //Blast....
            }
            itemTimer[0].SetActive(false);
            StartCoroutine("InvincibleTimer");
            return playerLife;
        }

        audioSources[3].Play();
        playerLife = Mathf.Max(0, playerLife - nb);

        if (playerLife > 0)
        {
            StartCoroutine("InvincibleTimer");
        }
        else
        {
            isDead = true;
            player[PlayerPrefs.GetInt("CurrentPlayer")].SetActive(false);
            player[PlayerPrefs.GetInt("CurrentPlayer")].transform.rotation = Quaternion.identity;
            comboZone[PlayerPrefs.GetInt("CurrentPlayer")].ResetCombo();
            GameObject expl = Instantiate(prefabExplosion, player[PlayerPrefs.GetInt("CurrentPlayer")].transform.position, Quaternion.identity);
            PlayExplosion();
            Destroy(expl, 3f);
            RetryMenu.SetActive(true);

        }

        UpdateHearts();
        return playerLife;
    }

    IEnumerator InvincibleTimer()
    {
        isInvincible = true;
        MeshRenderer playerMesh = player[PlayerPrefs.GetInt("CurrentPlayer")].GetComponentInChildren<MeshRenderer>();
        playerMesh.material.color = new Color(playerMesh.material.color.r, playerMesh.material.color.g, playerMesh.material.color.b, 0.5f);
        yield return new WaitForSeconds(0.2F);
        playerMesh.material.color = new Color(playerMesh.material.color.r, playerMesh.material.color.g, playerMesh.material.color.b, 1f);
        yield return new WaitForSeconds(0.2F);
        playerMesh.material.color = new Color(playerMesh.material.color.r, playerMesh.material.color.g, playerMesh.material.color.b, 0.5f);
        yield return new WaitForSeconds(0.2F);
        playerMesh.material.color = new Color(playerMesh.material.color.r, playerMesh.material.color.g, playerMesh.material.color.b, 1f);
        yield return new WaitForSeconds(0.2F);
        playerMesh.material.color = new Color(playerMesh.material.color.r, playerMesh.material.color.g, playerMesh.material.color.b, 0.5f);
        yield return new WaitForSeconds(0.2F);
        playerMesh.material.color = new Color(playerMesh.material.color.r, playerMesh.material.color.g, playerMesh.material.color.b, 1f);

        isInvincible = false;
    }

    public int IncreaseLife(int nb = 1)
    {
        playerLife += nb;

        if (playerLife > maxLife)
            playerLife = maxLife;

        UpdateHearts();
        return playerLife;
    }
    public bool IncreasePlayerLife(int nb = 1)
    {
        bool g = true;
        if (playerLife < maxLife)
        {
            playerLife += nb;
            g = true;
        }
        else
        {
            playerLife = maxLife;
            g = false;
        }
        UpdateHearts();
        return g;
    }

    public void Reset()
    {
        GamePause(false);
        PlayerBtnSound();
        RetryMenu.SetActive(false);
        player[PlayerPrefs.GetInt("CurrentPlayer")].SetActive(true);
        playerLife = maxLife;
        if (!startMenu) PlayerPrefs.SetInt("LastScore", score);
        worldProgress = 0;
        survivalTicks = 0;
        score = 0;
        enemySpawner.DestroyEnemies();
        GetComponent<ChunkLoader>().ResetChunks();
        UpdateHearts();
        isDead = false;
        EndGame();
    }

    public void SecondChance(int num)
    {
        if (!isDead) return;
        if (num == 0)
        {
            if (online && adsManager != null && adsManager.IsRewardedReady)
                adsManager.ShowRewarded(2);
            else
            {
                adsManager?.LoadRewarded();
                RetryDiamondPanel.SetActive(true);
            }
        }
        else if (num == 1)
        {
            int diamonds = PlayerPrefs.GetInt("Diamonds", 0);
            if (diamonds <= 0) return;
            PlayerPrefs.SetInt("Diamonds", diamonds - 1);
            PlayerPrefs.Save();
            ReLife();
        }
    }

    public void ReLife()
    {
        if (!isDead) return;
        GamePause(false);
        nextTime = Time.time + interval;
        PlayerBtnSound();
        RetryMenu.SetActive(false);
        player[PlayerPrefs.GetInt("CurrentPlayer")].SetActive(true);
        StartCoroutine(InvincibleTimer());
        playerLife = maxLife;
        UpdateHearts();
        isDead = false;
    }

    public int GetLife()
    {
        return playerLife;
    }

    void UpdateHearts()
    {
        if (playerLife == 0)
        {
            hearts[0].SetActive(false);
            hearts[1].SetActive(false);
            hearts[2].SetActive(false);
            foreach (var smoke1 in Smokes1)
            {
                smoke1.SetActive(false);

            }
            foreach (var smoke2 in Smokes2)
            {
                smoke2.SetActive(false);

            }

        }
        else if (playerLife == 1)
        {
            hearts[0].SetActive(true);
            hearts[1].SetActive(false);
            hearts[2].SetActive(false);
            foreach (var smoke1 in Smokes1)
            {
                smoke1.SetActive(false);

            }
            foreach (var smoke2 in Smokes2)
            {
                smoke2.SetActive(true);

            }
        }
        else if (playerLife == 2)
        {
            hearts[0].SetActive(true);
            hearts[1].SetActive(true);
            hearts[2].SetActive(false);
            foreach (var smoke1 in Smokes1)
            {
                smoke1.SetActive(true);

            }
            foreach (var smoke2 in Smokes2)
            {
                smoke2.SetActive(false);

            }
        }
        else
        {
            hearts[0].SetActive(true);
            hearts[1].SetActive(true);
            hearts[2].SetActive(true);
            foreach (var smoke1 in Smokes1)
            {
                smoke1.SetActive(false);

            }
            foreach (var smoke2 in Smokes2)
            {
                smoke2.SetActive(false);

            }
        }
    }

    public void clickOptionBtn(int num)
    {
        foreach (var item in optionButtons)
        {
            item.color = new Color(0.9f, 0.9f, 0.9f);
        }
        foreach (var item in optionsPanel)
        {
            item.SetActive(false);
        }
        optionButtons[num].color = new Color(1f, 1f, 1f);
        optionsPanel[num].SetActive(true);
    }

    public void SceneReload()
    {
        GamePause(false);
        PlayerPrefs.Save();
        SceneManager.LoadScene("Game");
    }


    public void GamePause(bool pause)
    {
        isGamePaused = pause;
        Time.timeScale = pause ? 0f : 1f;
    }

    public void TimmerUpdate()
    {
        // Shield is updated in Update(); avoid double decrement.
        itemTimer[1].GetComponentInChildren<Slider>().value -= Time.deltaTime;
        itemTimer[2].GetComponentInChildren<Slider>().value -= Time.deltaTime;
        itemTimer[3].GetComponentInChildren<Slider>().value -= Time.deltaTime;

    }

    ///////////
    ///Sytem To Back in shop
    /// <summary>
    /// Sytem To Back in shop
    /// </summary>
    /// 
    int index = 0;
    public GameObject menu;
    public void OpenShop(int indexx)
    {
        // index = 0 MainMenu
        // index = 1 Menu
        index = indexx;
    }
    public void BackShop()
    {
        shopManager.OnOpenMenu();

        if (index == 0)
        {
            MainMenu.SetActive(true);
            cams.SetActive(true);
            shopObj.SetActive(false);
            menu.SetActive(false);
            index = 0;
        }
        else if (index == 1)
        {
            MainMenu.SetActive(false);
            cams.SetActive(false);
            shopObj.SetActive(true);
            menu.SetActive(true);
            index = 0;
        }
    }

    public void DoubleReward()
    {
        if (play || !online || adsManager == null ||
            PlayerPrefs.GetInt("DoubleRewardClaimed", 0) == 1 ||
            PlayerPrefs.GetInt("CoinCollects", 0) <= 0)
            return;
        adsManager.ShowRewarded(4);
    }

    private void RefreshUI()
    {
        int coins = PlayerPrefs.GetInt("Coins", 0);
        int diamonds = PlayerPrefs.GetInt("Diamonds", 0);
        int highScore = PlayerPrefs.GetInt("HighScore", 0);
        int lastScore = PlayerPrefs.GetInt("LastScore", 0);
        int collected = PlayerPrefs.GetInt("CoinCollects", 0);
        int total = PlayerPrefs.GetInt("TotalPlay", 0);

        int currentScore = play ? score : lastScore;

        if (cachedCoins != coins)
        {
            cachedCoins = coins;
            string value = coins.ToString();

            foreach (var text in coinsText)
                if (text != null)
                    text.text = value;
        }

        if (cachedDiamonds != diamonds)
        {
            cachedDiamonds = diamonds;
            string value = diamonds.ToString();

            foreach (var text in diamondsText)
                if (text != null)
                    text.text = value;

            RetryDiamond.interactable = diamonds > 0;
        }

        if (cachedScore != currentScore)
        {
            cachedScore = currentScore;
            string value = currentScore.ToString();

            foreach (var text in currentScoreText)
                if (text != null)
                    text.text = value;
        }

        if (cachedHighScore != highScore)
        {
            cachedHighScore = highScore;

            string value = highScore.ToString();

            ScorePanel.SetActive(highScore > 0);
            highScoreText.text = value;

            foreach (var text in highScoreText1)
                if (text != null)
                    text.text = value;

            pauseHighScoreText.text =
                "Highest Score: " + value;
        }

        if (cachedLastScore != lastScore)
        {
            cachedLastScore = lastScore;

            lastScoreText.text =
                "Last Score: " + lastScore;
        }

        if (cachedCoinCollects != collected)
        {
            cachedCoinCollects = collected;
            string value = collected.ToString();

            doubleRewardCoinText.text = value;

            foreach (var text in coinCollect)
                if (text != null)
                    text.text = value;
        }

        if (cachedTotalPlay != total)
        {
            cachedTotalPlay = total;
            totalPlay.text = total.ToString();
        }
    }

}

