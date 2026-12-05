using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class WaveManager : MonoBehaviour
{
	[SerializeField] private List<EnemyBase> enemiesToSpawn = new List<EnemyBase>();
	private List<EnemyBase> affordableEnemies = new List<EnemyBase>();

	private Player player;
	private const string PLAYER = "Player";

	[SerializeField] Transform bottomRightBound;
	[SerializeField] Transform topLeftBound;

	[Header("Initial Spawn")]
	[SerializeField] private float initialSpawnBudget;

	[Header("Wave 1")]
	[SerializeField] private float wave1Budget;
	[SerializeField] private float wave1SpawnRate;
	[SerializeField] private float wave1StatScalar;
	private Coroutine wave1Routine;

	[Header("Wave 2")]
	[SerializeField] private float wave2Budget;
	[SerializeField] private float wave2SpawnRate;
	[SerializeField] private float wave2StatScalar;
	private Coroutine wave2Routine;

	[Header("Wave 3")]
	[SerializeField] private float wave3Budget;
	[SerializeField] private float wave3SpawnRate;
	[SerializeField] private float wave3StatScalar;
	private Coroutine wave3Routine;

	private float currBudget;
	int aliveEnemies = 0;
	public int CurrentWave { get; private set; }
	public bool FinishedSpawning { get; private set; }

	private void Start()
	{
		player = GameObject.FindWithTag(PLAYER).GetComponent<Player>();
		InitialWave();
		StartCoroutine(RunWaves());
		FinishedSpawning = false;
	}

	private void InitialWave()
	{
		CurrentWave = 1;
		currBudget = initialSpawnBudget;
		FindAffordableEnemies();

		while (currBudget > 0)
		{
			FindAffordableEnemies();
			if (affordableEnemies.Count == 0) break;
			SpawnEnemies();
		}
	}

	private IEnumerator RunWaves()
	{
		yield return StartCoroutine(WaveRoutine(wave1Budget, wave1SpawnRate, wave1StatScalar));
		yield return new WaitUntil(() => aliveEnemies <= 0);
		yield return new WaitForSeconds(1f);
		CurrentWave = 2;
		yield return StartCoroutine(WaveRoutine(wave2Budget, wave2SpawnRate, wave2StatScalar));
		yield return new WaitUntil(() => aliveEnemies <= 0);
		yield return new WaitForSeconds(1f);
		CurrentWave = 3;
		yield return StartCoroutine(WaveRoutine(wave3Budget, wave3SpawnRate, wave3StatScalar));
		yield return new WaitUntil(() => aliveEnemies <= 0);
		Debug.Log("waves cleared");
		if (GlobalVariables.level2Unlocked)
		{
			GlobalVariables.level3Unlocked = true;
		}
		if (!GlobalVariables.level2Unlocked)
		{
			GlobalVariables.level2Unlocked = true;
		}
		yield return new WaitForSeconds(3f);
		// put up like a timer on screen that says stage complete! going to main menu in x seconds or something
		SceneManager.LoadScene("MainMenu");
	}

	private IEnumerator WaveRoutine(float budget, float spawnRate, float statScalar)
	{
		FinishedSpawning = false;
		currBudget = budget;
		while (currBudget > 0)
		{
			FindAffordableEnemies();
			if (affordableEnemies.Count == 0) break;
			yield return new WaitForSeconds(spawnRate);
			SpawnEnemies(statScalar);
		}
		FinishedSpawning = true;
	}

	private void SpawnEnemies(float statScalar = 1f)
	{
		if (affordableEnemies.Count == 0 || player == null) return;

		int randEnemyIndex = Random.Range(0, affordableEnemies.Count);
		EnemyBase enemyToSpawn = affordableEnemies[randEnemyIndex];

		float spawnDistFromPlayer = Random.Range(15f, 25f);
		float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
		Vector2 randomDir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
		Vector2 potentialSpawnPoint = (Vector2)player.transform.position + randomDir * spawnDistFromPlayer;
		float boundOffset = 1f;
		float x = Mathf.Clamp(potentialSpawnPoint.x, topLeftBound.position.x + boundOffset, bottomRightBound.position.x - boundOffset);
		float y = Mathf.Clamp(potentialSpawnPoint.y, bottomRightBound.position.y + boundOffset, topLeftBound.position.y - boundOffset);
		Vector2 spawnPoint = new Vector2(x, y);
		EnemyBase enemy = Instantiate(enemyToSpawn, spawnPoint, Quaternion.identity);
		currBudget -= enemy.GetCost();
		aliveEnemies++;
		if (enemy.GetCost() <= 0) return;
	}

	public void FindAffordableEnemies()
	{
		affordableEnemies.Clear();
		foreach (EnemyBase enemy in enemiesToSpawn)
		{
			if (enemy.GetCost() <= currBudget)
			{
				affordableEnemies.Add(enemy);
			}
		}
	}

	public void EnemyKilled()
	{
		aliveEnemies--;
	}

	public int GetAliveEnemies()
	{
		return aliveEnemies;
	}

}
