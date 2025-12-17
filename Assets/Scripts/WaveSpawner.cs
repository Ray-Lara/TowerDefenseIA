using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using TMPro;

public class WaveSpawner : MonoBehaviour
{
    [Header("Configuração Básica")]
    public GameObject orcPrefab;
    public Transform spawnPoint;
    public Transform targetPoint;
    
    [Header("Interface (UI)")]
    public Button startWaveButton;
    public TextMeshProUGUI waveText;

    [Header("Configuração das Ondas")]
    public int totalWaves = 5;
    public int enemiesCount = 5;
    public float timeBetweenEnemies = 1f;
    
    private int currentWaveIndex = 0;
    private PlacementManager placementManager;
    private bool isWaveActive = false;
    private PathVisualizer pathVisualizer;

    void Start()
    {
        placementManager = FindFirstObjectByType<PlacementManager>();
        pathVisualizer = FindFirstObjectByType<PathVisualizer>();
        
        if (startWaveButton != null)
        {
            startWaveButton.onClick.AddListener(OnButtonPress);
        }

        UpdateWaveUI();
    }

    void Update()
    {
        if (isWaveActive)
        {
            if (GameObject.FindGameObjectsWithTag("Enemy").Length == 0)
            {
                EndWave();
            }
        }
    }

    void OnButtonPress()
    {
        if (!isWaveActive && currentWaveIndex < totalWaves)
        {
            StartCoroutine(SpawnWave());
        }
    }

    IEnumerator SpawnWave()
    {
        isWaveActive = true;
        startWaveButton.interactable = false;
        if (pathVisualizer != null) pathVisualizer.SetActive(false);
        currentWaveIndex++;
        
        UpdateWaveUI();

        for (int i = 0; i < enemiesCount; i++)
        {
            SpawnEnemy();
            yield return new WaitForSeconds(timeBetweenEnemies);
        }
    }

    void EndWave()
    {
        isWaveActive = false;

        if (currentWaveIndex >= totalWaves)
        {
            Victory();
            return;
        }

        if (pathVisualizer != null) pathVisualizer.SetActive(true);

        enemiesCount += 3; 
        
        if (timeBetweenEnemies > 0.3f) timeBetweenEnemies -= 0.1f;

        placementManager.AddTowers(3);

        startWaveButton.interactable = true;
    }

    void SpawnEnemy()
    {
        GameObject newOrc = Instantiate(orcPrefab, spawnPoint.position, Quaternion.identity);
        newOrc.tag = "Enemy";
        
        Unit unitScript = newOrc.GetComponent<Unit>();
        if (unitScript != null)
        {
            unitScript.target = targetPoint;
        }
        
        EnemyHealth hp = newOrc.GetComponent<EnemyHealth>();
        if (hp != null)
        {
            hp.maxHealth += (currentWaveIndex - 1) * 2; 
        }
    }

    void Victory()
    {
        waveText.text = "VITÓRIA!";
        waveText.color = Color.yellow;
    }

    void UpdateWaveUI()
    {
        if (waveText != null)
        {
            waveText.text = "Onda: " + currentWaveIndex + " / " + totalWaves;
        }
    }
}