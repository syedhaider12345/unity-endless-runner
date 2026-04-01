using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;   

public class GameManager : MonoBehaviour
{
    public GameObject Obstacle;
    public Transform spawnpoint;
    int score = 0;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI gameoverText;
    public GameObject playButton;
    public GameObject player;
    public GameObject gameOverPanel;
    public bool gameOver = false;

    public int poolSize = 10;
    private List<GameObject> obstaclePool = new List<GameObject>();


    void Start()
    {
        for (int i = 0; i < poolSize; i++)
        {
            GameObject obj = Instantiate(Obstacle);      // Creating pool 
            obj.SetActive(false);
            obstaclePool.Add(obj);
        }
    }

    void Update()
    {

    }

    /*
    IEnumerator SpawnObstacles()
    { 
        while (true)
        {
            float waitTime = Random.Range(0.5f,2f);
            yield return new WaitForSeconds(waitTime);

            Instantiate(Obstacle, spawnpoint.position, Quaternion.identity);
        }
    }
    */

    // NEW SPAWN USING OBJECT POOLING
    IEnumerator SpawnObstacles()       //coroutine
    {
        while (true)
        {
            yield return new WaitForSeconds(2f);

            GameObject obj = GetObstacleFromPool(); //calling 0bj 

            if (obj != null)
            {
                obj.transform.position = spawnpoint.position;
                obj.SetActive(true);
            }
        }
    }

                                                         
    GameObject GetObstacleFromPool()
    {
        for (int i = 0; i < obstaclePool.Count; i++)    // Get inactive obstacle from pool
        {
            if (!obstaclePool[i].activeInHierarchy)
            {
                return obstaclePool[i];
            }
        }
        return null;
    }


    void ScoreUp()
    {
        score++;
        scoreText.text = score.ToString();
    }

    public void GameStart()
    { 
        player.SetActive(true);
        playButton.SetActive(false);
        Time.timeScale= 1f;

        StartCoroutine("SpawnObstacles");
        InvokeRepeating("ScoreUp", 2f, 1f);
    }

    public void GameOver()
    {
        gameOver = true;
        Time.timeScale = 0f;   // freeze game
        gameOverPanel.SetActive(true);  
        gameoverText.text= "GAME OVER\nScore : " + score;
        gameoverText.gameObject.SetActive(true);
    
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
