using System.Collections;
using System.Diagnostics;
using Unity.VisualScripting;
using UnityEngine;

public class Player : MonoBehaviour
{

	[Header("References")]
	[SerializeField] private GameInput gameInput;
	[SerializeField] private Transform gunHoldPosition;
	[SerializeField] private GameObject startWeapon;
	[SerializeField] private HealthUI HealthUI;
	private Rigidbody2D rb;
	[SerializeField] private SpriteRenderer playerSprite;
	private Animator playerAnimator;

    [Header("Player Statistics")]
	[SerializeField] private float acceleration;
	[SerializeField] private float targetSpeed;
	[SerializeField] public float playerHealth;

	private Camera mainCam;
	private GameObject currWeapon;

	public Canvas pauseMenu;
	private bool pauseOn = false;

	private float score;
	private float targetScore;
	public float scoreMult = 1.0f;
	[SerializeField] float comboTimer = 3f;

	private float startTime;
	private float currentTime;
	private Vector2 inputVector;

	private Transform topLeftBound;
	private Transform bottomRightBound;

	private void Start()
	{
		rb = GetComponent<Rigidbody2D>();
		currWeapon = Instantiate(startWeapon, gunHoldPosition);
        currWeapon.transform.localPosition = new Vector3(1f, 0f, 0f);
        mainCam = Camera.main;
		gameInput.OnShootAction += GameInput_OnShootAction;
		startTime = Time.timeSinceLevelLoad;
		HealthUI.SetMaxHealth(100f);

		playerAnimator = GetComponentInChildren<Animator>();
;
		topLeftBound = GameObject.FindWithTag("TopLeftBound").GetComponent<Transform>();
		bottomRightBound = GameObject.FindWithTag("BottomRightBound").GetComponent<Transform>();
	}

	private void GameInput_OnShootAction(object sender, System.EventArgs e)
	{
		if (pauseOn) return;
		Shoot();
		//currentTime = 0f;
	}

	private void OnDisable()
	{
		gameInput.OnShootAction -= GameInput_OnShootAction;
	}

	private void Update()
	{

		UnityEngine.Debug.Log(rb.linearVelocity);

		if (Input.GetKeyDown(KeyCode.Escape))
		{
			TogglePause();
		}

		if (pauseOn) return;

		inputVector = gameInput.GetMovementVectorNormalized();
		UpdateTimer();

		if (rb.linearVelocity.x > 0.01f)
		{
			playerSprite.flipX = true;
		}
		else if (rb.linearVelocity.x < -0.01f)
		{
			playerSprite.flipX = false;
		}

		if(rb.linearVelocity.x == 0f && rb.linearVelocity.y == 0f)
		{
			playerAnimator.speed = 0f;
			playerAnimator.Play("walkfrontanimation", 0, 1/3 );

		} else
		{
			playerAnimator.speed = 1f;
		}

		// If player hp is 0 go back to main menu
		if (playerHealth <= 0f)
		{
			UnityEngine.Debug.Log("Player is dead");
			UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
        }
    }

	public void TogglePause()
	{
		pauseOn = !pauseOn;
		pauseMenu.gameObject.SetActive(pauseOn);
		Time.timeScale = pauseOn ? 0f : 1f;
	}

	private void FixedUpdate()
	{
		HandleMovement();
		HandleRotation();

		float clampOffset = 1f;
		float x = Mathf.Clamp(transform.position.x, topLeftBound.position.x + clampOffset, bottomRightBound.position.x - clampOffset);
		float y = Mathf.Clamp(transform.position.y, bottomRightBound.position.y + clampOffset, topLeftBound.position.y - clampOffset);
		transform.position = new Vector3(x, y, transform.position.z);
	}

	private void HandleMovement()
	{
		Vector2 targetVelocity = inputVector * targetSpeed;

		rb.linearVelocity = Vector2.MoveTowards(rb.linearVelocity, targetVelocity, acceleration * Time.fixedDeltaTime);
	}

	private void HandleRotation()
	{
		//Vector3 mousePosition = gameInput.GetMouseWorldPosition();
		//Vector2 mouseDirectionNormalized = (mousePosition - transform.position).normalized;
		//transform.up = mouseDirectionNormalized;

		Vector3 mousePosition = gameInput.GetMouseWorldPosition();
        Vector2 direction = mousePosition - transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        gunHoldPosition.rotation = Quaternion.Euler(0f, 0f, angle);
        SpriteRenderer gunSpriteRenderer = currWeapon.GetComponentInChildren<SpriteRenderer>();

        if (gunSpriteRenderer != null)
        {
            gunSpriteRenderer.flipY = (angle > 90f || angle < -90f);
        }
    }

	private void Shoot()
	{
		BasicGun basicGunScript = currWeapon.GetComponent<BasicGun>();
		if (basicGunScript == null) { UnityEngine.Debug.Log("No weapon script"); return; }
		GameObject bulletPrefab = basicGunScript.GetWeaponSO().GetBulletPrefab();
		if (bulletPrefab == null) { UnityEngine.Debug.Log("No bullet"); return; }
		WeaponSO weaponSO = basicGunScript.GetWeaponSO();
        Vector3 mousePosition = gameInput.GetMouseWorldPosition();
		Vector2 mouseDirectionNormalized = (mousePosition - transform.position).normalized;

        GameObject projectile = Instantiate(bulletPrefab, basicGunScript.GetBulletPoint().position, basicGunScript.GetBulletPoint().rotation);

		BasicBullet projectileScript = projectile.AddComponent<BasicBullet>();
		projectileScript.Constructor(mouseDirectionNormalized, weaponSO.GetProjectileSpeed(), weaponSO.GetRange(), weaponSO.GetDamage());

	}

	public void TakeDamage(float damage)
	{
		playerHealth -= damage;

		playerHealth = Mathf.Clamp(playerHealth, 0f, 100f);
		HealthUI.SetHealth(playerHealth);
	}

	private IEnumerator ComboRoutine(float duration)
	{
		yield return new WaitForSeconds(duration);
		scoreMult = 1.0f;
	}

	private Coroutine comboRoutine;
	public void AddScore(int amount)
	{
		if (comboRoutine != null) { StopCoroutine(comboRoutine); }
		float duration = 2f;
		scoreMult += .1f;
		targetScore += amount * scoreMult;
		if (scoreAnimationRoutine != null)
		{
			StopCoroutine(scoreAnimationRoutine);
		}
		comboRoutine = StartCoroutine(ComboRoutine(comboTimer));
		scoreAnimationRoutine = StartCoroutine(ScoreAnimationRoutine(amount, duration));
	}

	private Coroutine scoreAnimationRoutine;
	[SerializeField] private AnimationCurve scoreAnimationCurve;
	private IEnumerator ScoreAnimationRoutine(int amount, float animationTime)
	{
		float elapsed = 0f;
		float duration = animationTime;
		float startScore = score;
		float endScore = targetScore;
		while (elapsed < duration)
		{
			elapsed += Time.deltaTime;
			float t = Mathf.Clamp01(elapsed / duration);
			float curveT = scoreAnimationCurve.Evaluate(t);
			score = Mathf.RoundToInt(Mathf.Lerp(startScore, endScore, curveT));
			yield return null;
		}
		score = endScore;
		scoreAnimationRoutine = null;
	}

	public float GetScore()
	{
		return score;
	}

	private void UpdateTimer()
	{
		currentTime = Time.timeSinceLevelLoad;
	}

	public float GetTime()
	{
		return currentTime;
	}
}
