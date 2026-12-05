using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
	public GameObject Level1Unlocked;
	public GameObject Level2Unlocked;
	public GameObject Level2Locked;
	public GameObject Level3Unlocked;
	public GameObject Level3Locked;

	public void LoadScene(string sceneName)
	{
		Time.timeScale = 1f;
		SceneManager.LoadScene(sceneName);
	}

	private void Update()
	{
		if (GlobalVariables.level2Unlocked)
		{
			Level2Unlocked.SetActive(true);
			Level2Locked.SetActive(false);
		}
		if (GlobalVariables.level3Unlocked)
		{
			Level3Unlocked.SetActive(true);
			Level3Locked.SetActive(false);
		}
	}
}
