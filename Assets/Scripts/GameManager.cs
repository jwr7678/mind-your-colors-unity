using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System;
/*
    Created: 2020
    Description: Game manager for shared resources and level flow.
*/
public class GameManager : MonoBehaviour
{
    //Use nested class for better level organization
    [System.Serializable]
    public class Level{
        [SerializeField]
        public string levelName;
        [SerializeField]
        public int spawnLimitCount;
    }

    #region GM Singleton
    public static GameManager gameManager;
    private void Awake(){
        if(gameManager != null){
            Debug.LogWarning("More than one instance of the game manager object was found!");
        } else{
            gameManager = this;
            DontDestroyOnLoad(gameManager);
        }
    } //end Awake()
    #endregion

    /* PUBLIC VARIABLES */

    [Header("GENERAL SETTING")]
    public string gameTitle = "Game Template";
    public string gameCredits = "Archived student prototype";
    public string copyrightDate = "Copyright " + thisDay;

    [Space(10)]
    public TMP_Text titleDisplay;
    public TMP_Text creditsText;
    public TMP_Text copyrightText;

    [Header("GAME SETTINGS")]
    [Tooltip("Select the GameObject that represents the player.")]
    public GameObject player;
    //public int defaultScore = 0;
    //public int defaultPlayerLives = 3;

    [Tooltip("Can the level be beat by a certain score?")]
    public bool canBeatLevel = false; //can the level be beat by a certain score
    public int beatLevelScore = 10;

    [HideInInspector]public enum gameStates { Playing, Death, GameOver, BeatLevel, InMenu};
    [HideInInspector]public gameStates gameState = gameStates.Playing;
    [HideInInspector]public bool gameIsOver = false;
    [HideInInspector]public bool playerIsDead = false;

    public static int score; //Number of capsules that can be spawned
    public static int playerLives; //Number of capsules existing


    [Header("UI Settings")]

    public GameObject MainMenuCanvas; //main menu canvas object
    public GameObject HUDCanvas; //HUD canvas object
    public GameObject EndScreenCanvas; //EndScreen Canvas Object
    public GameObject FooterCanvas; //Footer Canvas object
    public GameObject RoundLostCanvas; //Footer Canvas object
    public GameObject RoundWonCanvas;
    public GameObject HelpCanvas;

    [Space(10)]
    public string scoreTitleText = "Can Spawn"; //Text for scoring
    public TMP_Text scoreTitle;
    public TMP_Text scoreValue;

    [Space(10)]
    public string playerLivesTitleText = "Color Capsules"; //text for playerLivesTitleText
    public TMP_Text playerLivesTitle;
    public TMP_Text playerLivesValue;


    [Space(10)]
    public TMP_Text gameOverDisplay;
    public string gameOver = "Game Over";

    [Space(10)]
    public TMP_Text roundLostDisplay;
    public string roundOver = "Level Lost";

    [Space(10)]
    public TMP_Text roundWonDisplay;
    public string roundWon = "Level Won";
    public TMP_Text roundWonMessageDisplay;



    [Space(10)]
    public TMP_Text endMessageDisplay;
    public string loseMessage = "You loss, but try again!";
    public string winMessage = "You won.  Congrats!";


    //AUDIO SETTINGS
    [Header("AUDIO SETTINGS")]
    public AudioSource backgroundMusicAudio;
    public AudioClip beatLevelSFX;
    public AudioClip gameOverSFX;
    public bool backgroundMusicOver;


    //LEVEL SETTINGS - Manage level
    [Header("LEVEL SETTINGS")]


    [SerializeField]
    private Level[] levelsList;
    // public string firstLevel = "Level1";
    // public string nextLevel = "Level2";
    public Level currentLevel; //The current level loaded
    public Level levelToLoad; //The next level to load
    public int startLevel = 0;

    //[HideInInspector]
    public bool hasReachedLevelGoal;

    /* PRIVATE VARIABLES */
    private bool gameStarted = false; //test if game has started
    private static bool replay = false; //test if level is preplayed
    private static string thisDay = System.DateTime.Now.ToString("yyyy"); //year date as string
    private int currentLevelIndex;
    private bool beatLevelAudioPlaying;

    // Start is called before the first frame update
    void Start()
    {
        HideAllMenus();
        currentLevelIndex = startLevel;
        levelToLoad = levelsList[currentLevelIndex];
        //PlayGame();
        MainMenuCanvas.gameObject.SetActive(true);
        backgroundMusicAudio.enabled = false;
    }

    public void MainMenu(){
        //score = defaultScore;
        //playerLives = defaultPlayerLives;
        titleDisplay.text = gameTitle;
        copyrightText.text = copyrightDate;
        creditsText.text = gameCredits;
        if(MainMenuCanvas)
            MainMenuCanvas.SetActive(true);
        if(FooterCanvas)
            FooterCanvas.SetActive(true);

    }

    public void PlayGame(){
        HideAllMenus();
        backgroundMusicAudio.enabled = true;
        if(HUDCanvas) HUDCanvas.SetActive(true);


        gameStarted = true;
        gameState = gameStates.Playing;
        playerIsDead = false;
        hasReachedLevelGoal = false;
        beatLevelAudioPlaying = false;
        SceneManager.LoadScene(levelToLoad.levelName, LoadSceneMode.Additive);
        currentLevel = levelToLoad;
        score = currentLevel.spawnLimitCount;
        playerLives = 0;
        if(scoreTitle && scoreValue){
            scoreTitle.text = scoreTitleText;
            scoreValue.text = score.ToString();
        }
        if(playerLivesTitle && playerLivesValue){
            playerLivesTitle.text = playerLivesTitleText;
            playerLivesValue.text = playerLives.ToString();
        }

    }

    public void QuitGame(){
        Application.Quit();
    }
    public void ResetLevel()
    {
        playerIsDead = false;
        //SceneManager.UnloadSceneAsync(currentLevel.levelName);
        PlayGame();
    }
    public void HideAllMenus(){
        MainMenuCanvas.SetActive(false);
        HUDCanvas.SetActive(false);
        EndScreenCanvas.SetActive(false);
        FooterCanvas.SetActive(false);
        RoundLostCanvas.SetActive(false);
        RoundWonCanvas.SetActive(false);
        HelpCanvas.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKey("escape")) QuitGame();
        if(Input.GetKeyDown(KeyCode.H)){
            if(HelpCanvas.activeSelf){
                HelpCanvas.SetActive(false);

            } else{
                HelpCanvas.SetActive(true);
            }
        }
        // if(Input.GetKey("p")){
        //     if(playerIsDead){
        //         Console.WriteLine("Player is dead");
        //     } else{
        //         Console.WriteLine("Player is not dead");
        //     }
        // }

        if(scoreValue) scoreValue.text = score.ToString();

        if(playerLivesValue) playerLivesValue.text = playerLives.ToString();

        switch(gameState){
            case gameStates.Playing:
            if(Input.GetKey(KeyCode.R)){
                SceneManager.UnloadSceneAsync(currentLevel.levelName);
                ResetLevel();
            }
                if(playerIsDead){
                    SceneManager.UnloadSceneAsync(currentLevel.levelName);
                    Cursor.lockState = CursorLockMode.None;
                    Cursor.visible = true;
                    RoundLostCanvas.SetActive(true);
                    gameState = gameStates.InMenu;
                    // if(playerLives > 0){
                    //     playerLives--;
                    //     ResetLevel();

                    // } else{
                    //     gameState = gameStates.Death;

                    // }
                }
                // if(canBeatLevel && score > beatLevelScore){
                //     gameState = gameStates.BeatLevel;
                // }
                if(hasReachedLevelGoal){
                    print("has registered");
                    gameState = gameStates.BeatLevel;
                }

                break;
            case gameStates.Death:
                if(backgroundMusicAudio != null)
                {
                    backgroundMusicAudio.volume -= 0.01f;
                    if(backgroundMusicAudio.volume <= 0.0f)
                    {
                        backgroundMusicOver = true;
                    }
                }
                if(backgroundMusicAudio == null || backgroundMusicOver){
                    AudioSource.PlayClipAtPoint(gameOverSFX, gameObject.transform.position);
                    endMessageDisplay.text = loseMessage;
                    gameState = gameStates.GameOver;
                }
                break;
            case gameStates.BeatLevel:
                if(backgroundMusicAudio != null)
                {
                    backgroundMusicAudio.volume -= 0.01f;
                    if (backgroundMusicAudio.volume <= 0)
                    {
                        backgroundMusicOver = true;
                    }

                }
                if(backgroundMusicAudio == null || backgroundMusicOver)
                    {
                        if(!beatLevelAudioPlaying){
                            AudioSource.PlayClipAtPoint(beatLevelSFX, gameObject.transform.position);
                            beatLevelAudioPlaying = true;
                        }

                        //int currentLevelIndex = SceneManager.GetActiveScene().buildIndex;
                        currentLevelIndex++;
                        print(currentLevelIndex);
                        // if(SceneManager.GetSceneAt(currentLevelIndex + 1) != null)
                        // {
                        //     StartNextLevel();
                        // }
                        if(currentLevelIndex < levelsList.Length){
                            gameState = gameStates.InMenu;
                            ShowLevelWonScreen();
                            //StartNextLevel();
                        }
                        else
                        {
                            endMessageDisplay.text = winMessage;
                            gameState = gameStates.GameOver;
                        }
                    }
                break;

            case gameStates.GameOver:
                SceneManager.UnloadSceneAsync(currentLevel.levelName);
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                if(player) player.SetActive(false);
                HideAllMenus();
                if(EndScreenCanvas) EndScreenCanvas.gameObject.SetActive(true);
                if(FooterCanvas) FooterCanvas.gameObject.SetActive(true);
                gameState = gameStates.InMenu;
                break;
            case gameStates.InMenu:

                break;
            default:
                break;
        }

    }

    public void ShowLevelWonScreen(){
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SceneManager.UnloadSceneAsync(currentLevel.levelName);
        RoundWonCanvas.SetActive(true);
        roundWonMessageDisplay.text = "You've completed level " + currentLevelIndex.ToString() + "/" + levelsList.Length.ToString();
    }




    public void RestartGame(){
        score = 0;
        playerLives = 0;
        // SceneManager.UnloadSceneAsync(currentLevel.levelName);
        levelToLoad = levelsList[startLevel];
        PlayGame();
    }

    public void StartNextLevel()
    {
        backgroundMusicOver = false;
        backgroundMusicAudio.volume = 0.1f;

        //playerLives = defaultPlayerLives;
        // SceneManager.UnloadSceneAsync(currentLevel.levelName);
        levelToLoad = levelsList[currentLevelIndex];
        PlayGame();

    }

    public void AddColorCapsule(){
        playerLives++;
    }

    public void RemoveColorCapsule(){

        playerLives--;
        if(playerLives <= 0){
            playerIsDead = true;
        }
    }

    public void PlayerDied(){

        playerLives = 0;
        playerIsDead = true;
    }

    public void SpendSpawn(){
        score--;
    }

    public int getRemainingSpawnCount(){
        return score;
    }
}
