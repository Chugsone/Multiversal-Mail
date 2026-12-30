using NUnit.Framework.Constraints;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;

public class GameManager : MonoBehaviour
{
    [Header("Game Setup")]
    public bool on = true;
    private bool isAlreadOn = false;

    public bool tileFlash = true;
    public bool clamShellMode;

    [SerializeField] private int numRounds = 5;
    [SerializeField] private int numRows = 4;
    [SerializeField] private int numCols = 4;
    private int numTiles;
    private Tile[] tile;
    public bool gameCompleted {  get; private set; }
    public UnityEvent onGameComplete;

    [Header("Game Objects")]
    [SerializeField] private Tile tilePrefab;
    [SerializeField] private Transform gameArea;
    [SerializeField] private GameObject clamShellImage;
    [SerializeField] private GameObject playButton;
    [Header("Audio & Timing Setup")]
    [SerializeField] private float duration = 0.3f; 
    [SerializeField] private AudioSource audioSource;

    enum GameMode
    {
        None,
        Menu,
        Listening,
        Playing
    }

    private GameMode gameMode = GameMode.None;

    private List<int> levelTiles;
    private int curentIndex;

    private void Start()
    {
        numTiles = numRows * numCols;
        tile = new Tile[numTiles];

        if (!clamShellMode)
        {
            for (int row = 0; row < numRows; row++)
            {
                for (int col = 0; col < numCols; col++)
                {
                    int index = (row * numCols) + col;

                    tile[index] = Instantiate(tilePrefab, gameArea);

                    Color tileColor = Color.HSVToRGB((float)index / numTiles, 0.3f, 1f);
                    tile[index].Init(this, index, tileColor);

                    float rowStart = (numRows / 2f) - 0.5f;
                    float colStart = (-numCols / 2f) + 0.5f;
                    tile[index].transform.localPosition = new Vector3(colStart + col, rowStart - row, 0f);
                }
            }
        }
        else
        {
            for (int row = 0; row < numRows; row++)
            {
                for (int col = 0; col < numCols; col++)
                {
                    int index = (row * numCols) + col;

                    tile[index] = Instantiate(tilePrefab, gameArea);

                    Color tileColor;
                    if (index == 8)
                    {
                        tileColor = Color.HSVToRGB((float)index / numTiles, 0.17f, 1f);
                    }
                    else
                    {
                        tileColor = Color.HSVToRGB((float)index / numTiles, 0.3f, 1f);
                    }

                    tile[index].Init(this, index, tileColor);

                    #region hell. 
                    if (index == 0)
                    {
                        tile[index].transform.localPosition = new Vector3(20.75f, -2.85f, 0f);
                    }
                    else if (index == 1)
                    {
                        tile[index].transform.localPosition = new Vector3(36.47f, -4.1f, 0f);
                    }
                    else if (index == 2)
                    {
                        tile[index].transform.localPosition = new Vector3(51.04f, -4.3f, 0f);
                    }
                    else if (index == 3)
                    {
                        tile[index].transform.localPosition = new Vector3(13.87f, -20.14f, 0f);
                    }
                    else if (index == 4)
                    {
                        tile[index].transform.localPosition = new Vector3(36.5f, -21.6f, 0f);
                    }
                    else if (index == 5)
                    {
                        tile[index].transform.localPosition = new Vector3(57.46f, -21.3f, 0f);
                    }
                    else if (index == 6)
                    {
                        tile[index].transform.localPosition = new Vector3(7f, -39f, 0f);
                    }
                    else if (index == 7)
                    {
                        tile[index].transform.localPosition = new Vector3(36.81f, -41.1f, 0f);
                    }
                    else if (index == 8)
                    {
                        tile[index].transform.localPosition = new Vector3(64.12f, -40.5f, 0f);
                    }
                    #endregion 
                    // why do i always do this to myself
                }
            }
        }

        if (on)
        {
            gameMode = GameMode.Menu;
            StartCoroutine(MenuTileAnimation());
        }
        else
        {
            gameMode = GameMode.None;

            if (gameArea != null)
            {
                gameArea.gameObject.SetActive(false);
            }


            if (clamShellImage != null)
            {
                clamShellImage.SetActive(false);
            }

            if (playButton != null)
            {
                playButton.SetActive(true);
            }
        }

    }

    private void Update()
    {
        if (on && !isAlreadOn)
        {
            OnOff();
        }
        else if (!on && isAlreadOn)
        {
            OnOff();
        }

        isAlreadOn = on;
    }

    private void OnOff()
    {
        if (on)
        {
            Debug.Log("blunk");

            if (gameArea != null)
            {
                gameArea.gameObject.SetActive(true);
            }


            if (clamShellImage != null)
            {
                clamShellImage.SetActive(true);
            }

            if (playButton != null)
            {
                playButton.SetActive(true);
            }

            gameMode = GameMode.Menu;
            StartCoroutine(MenuTileAnimation());
        }
        else
        {
            if(gameMode != GameMode.Menu) // you cant exit or turn it off after you start
            {
                on = true;
                return;
            }

            Debug.Log("klunk");

            StopAllCoroutines();

            gameMode = GameMode.None;

            if (gameArea != null)
            {
                gameArea.gameObject.SetActive(false);
            }


            if (clamShellImage != null)
            {
                clamShellImage.SetActive(false);
            }

            if (playButton != null)
            {
                playButton.SetActive(true);
            }
        }
    }

    private IEnumerator MenuTileAnimation() 
    {
        while (gameMode == GameMode.Menu)
        {
            if (tileFlash)
            {
                StartCoroutine(FlashTile(UnityEngine.Random.Range(0, numTiles)));
            }
            else
            {
                StartCoroutine(PlayTileAnimation(UnityEngine.Random.Range(0, numTiles)));
            }

            yield return new WaitForSeconds(duration);
        }
    }

    private IEnumerator FlashTile(int index)
    {
        tile[index].TurnOn();
        yield return new WaitForSeconds(duration);
        tile[index].TurnOff();
    }

    private IEnumerator PlayTileAnimation(int index)
    {
        tile[index].PlayAnimation();
        yield return new WaitForSeconds(duration *1.2f);
    }

    public async Task PlayLightAndTone(int index)
    {
        if (gameMode == GameMode.Playing)
        {
            if (tileFlash)
            {
                StartCoroutine(FlashTile(index));
            }
            else
            {
                StartCoroutine(PlayTileAnimation(index));
            }

            if (index == levelTiles[curentIndex])
            {
                PlayTone(index);
                curentIndex++;
                if (curentIndex == levelTiles.Count)
                {
                    if (levelTiles.Count - 2 >= numRounds) 
                    {
                        Debug.Log("Sequence Completed! Hiding game board.");

                        await Awaitable.WaitForSecondsAsync(.8f);

                        gameMode = GameMode.None;

                        if (gameArea != null)
                        {
                            gameArea.gameObject.SetActive(false); 
                        }


                        if (clamShellImage != null)
                        {
                            clamShellImage.SetActive(false);
                        }

                        if (playButton != null)
                        {
                            playButton.SetActive(true); 
                        }

                        Grab grab = FindAnyObjectByType<Grab>();

                        if (grab != null)
                        {
                            grab.EnterExitGame();

                            grab.inGame = false;
                        }

                        gameCompleted = true;

                        onGameComplete?.Invoke();
                    }
                    else
                    {
                        levelTiles.Add(UnityEngine.Random.Range(0, numTiles));
                        StartCoroutine(PlaySequence());
                    }
                }
            }
            else
            {
                Debug.Log("you failed");
                //Debug.Log($"you got to level {levelTiles.Count - 2}");
                gameMode = GameMode.Menu;
                StartCoroutine(MenuTileAnimation());
                playButton.SetActive(true);
                PlayErrorTone();
            }
        }
    }



private void PlayErrorTone()
    {
        audioSource.pitch = 0.05f;
        double currentTime = AudioSettings.dspTime;
        audioSource.PlayScheduled(currentTime);
        audioSource.SetScheduledEndTime(currentTime + 3 * duration);
    }

    private void PlayTone(int index)
    {
        if (numTiles > 1)
        {
            audioSource.pitch = Mathf.Lerp(0.5f, 2.0f, (float)index / (numTiles - 1f));
        }

        double currentTime = AudioSettings.dspTime;
        audioSource.PlayScheduled(currentTime);
        audioSource.SetScheduledEndTime(currentTime + duration);
    }

    public void Play()
    {
        playButton.SetActive(false);

        StopCoroutine(MenuTileAnimation());

        levelTiles = new()
        {
            UnityEngine.Random.Range(0, numTiles),
            UnityEngine.Random.Range(0, numTiles),
            UnityEngine.Random.Range(0, numTiles)
        };

        StartCoroutine(PlaySequence());
    }

    private IEnumerator PlaySequence()
    {
        gameMode = GameMode.Listening;

        yield return new WaitForSeconds(2f);

        foreach (int index in levelTiles)
        {
            PlayTone(index);
            if (tileFlash)
            {
                yield return FlashTile(index);
            }
            else
            {
                yield return PlayTileAnimation(index);
            }
            yield return new WaitForSeconds(duration);
        }
        curentIndex = 0;
        gameMode = GameMode.Playing;
    }














































































































































































































































    private int jigglephysics;

    private void FixedUpdate()  //blake did ts
    {
        jigglephysics = 100;
    }

}
