using NUnit.Framework.Constraints;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

public class GameManager : MonoBehaviour
{
    [Header("Game Setup")]
    public bool tileFlash = true;
    [SerializeField] private int numRows = 4;
    [SerializeField] private int numCols = 4;
    private int numTiles;
    private Tile[] tile;

    [Header("Game Objects")]
    [SerializeField] private Tile tilePrefab;
    [SerializeField] private Transform gameArea;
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

        for (int row = 0; row < numRows; row++)
        {
            for (int col = 0; col < numCols; col++)
            {
                int index = (row * numCols) + col;

                tile[index] = Instantiate(tilePrefab, gameArea);

                Color tileColor = Color.HSVToRGB((float)index / numTiles, 0.8f, 0.9f);
                tile[index].Init(this, index, tileColor);

                float rowStart = (numRows / 2f) - 0.5f;
                float colStart = (-numCols / 2f) + 0.5f;
                tile[index].transform.localPosition = new Vector3(colStart + col, rowStart - row, 0f);
            }
        }

        gameMode = GameMode.Menu;
        StartCoroutine(MenuTileAnimation());
    }

    private IEnumerator MenuTileAnimation() 
    {
        while (gameMode == GameMode.Menu)
        {
            StartCoroutine(FlashTile(UnityEngine.Random.Range(0, numTiles)));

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
        yield return null;
    }

    public void PlayLightAndTone(int index)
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
                    if (levelTiles.Count >= 5)
                    {
                        Debug.Log("Sequence Completed! Hiding game board.");
                        gameMode = GameMode.None;

                        if (gameArea != null)
                        {
                            gameArea.gameObject.SetActive(false); 
                        }

                        if (playButton != null)
                        {
                            playButton.SetActive(true); 
                        }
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
                Debug.Log($"you got to level {levelTiles.Count - 2}");
                gameMode = GameMode.Menu;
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

    private void Update()
    {
        jigglephysics = 100;
    }

}
