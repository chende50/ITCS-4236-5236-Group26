using TMPro;
using UnityEngine;

public class TimerUI : MonoBehaviour
{
	[SerializeField] private TextMeshProUGUI textBox;
	[SerializeField] private WaveManager waveManager;
	private Player player;
	private const string PLAYER = "Player";
	private float startTime;

	private void Start()
	{
		player = GameObject.FindWithTag(PLAYER).GetComponent<Player>();
		startTime = player.GetTime();
		Debug.Log(startTime);
		textBox.text = "Survived for: 0s";
	}

	private void Update()
	{
		// add in a timer when enemies left in wave is 0, too lazy to do rn
		if (waveManager.FinishedSpawning)
		{
			textBox.text = "Survived for: " + Mathf.RoundToInt(player.GetTime() - startTime).ToString() + "s\n";
			textBox.text += "Enemies Left In Wave " + waveManager.CurrentWave + ": " + Mathf.RoundToInt(waveManager.GetAliveEnemies()).ToString() + "\n";
		}
		else if (!waveManager.FinishedSpawning)
		{
			textBox.text = "Survived for: " + Mathf.RoundToInt(player.GetTime() - startTime).ToString() + "s\n";
		}

	}
}
