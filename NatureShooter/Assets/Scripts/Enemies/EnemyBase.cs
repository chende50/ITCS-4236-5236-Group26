using UnityEngine;

public class EnemyBase : MonoBehaviour
{

	protected Player player;
	protected Transform playerTransform;
	protected const string PLAYER = "Player";

	private Transform bottomRightBound;
	private Transform topLeftBound;

	[Header("Basic Attributes")]
	[SerializeField] protected int score;
	[SerializeField] protected float health;
	[SerializeField] protected float cost;

	[Header("Projectile Attributes")]
	[SerializeField] protected GameObject projectilePrefab;
	[SerializeField] protected float projectileSpeed = 5f;
	[SerializeField] protected float range = 5f;
	[SerializeField] protected float fireRate = 2f;
	[SerializeField] protected float damage = 1f;

	protected float moveSpeed;
	[Header("Movement Attributes")]
	[SerializeField] protected Vector2 moveSpeedRange;

	protected Rigidbody2D rb;
	private int hitTracker = 0;
	private WaveManager waveManager;
	protected SpriteRenderer spriteRenderer;
	protected Animator animator;

	protected virtual void Start()
	{
		player = GameObject.FindWithTag(PLAYER).GetComponent<Player>();
		topLeftBound = GameObject.FindWithTag("TopLeftBound").GetComponent<Transform>();
		bottomRightBound = GameObject.FindWithTag("BottomRightBound").GetComponent<Transform>();
		waveManager = GameObject.FindWithTag("WaveManager").GetComponent<WaveManager>();
		spriteRenderer = GetComponentInChildren<SpriteRenderer>();
		animator = GetComponentInChildren<Animator>();

		if (player != null)
		{
			playerTransform = player.transform;
		}
		rb = GetComponent<Rigidbody2D>();
	}

	protected virtual void Death()
	{
		int oldScore = score;
		score = score - (score / 10 * hitTracker);
		Debug.Log(score);
		player.AddScore(score);
		waveManager.EnemyKilled();
		Destroy(this.gameObject);
	}

	public void HitPlayer()
	{
		hitTracker++;
	}

	protected virtual void Update()
	{
		if (health <= 0)
		{
			Death();
		}
		float clampOffset = 1f;
		float x = Mathf.Clamp(transform.position.x, topLeftBound.position.x + clampOffset, bottomRightBound.position.x - clampOffset);
		float y = Mathf.Clamp(transform.position.y, bottomRightBound.position.y + clampOffset, topLeftBound.position.y - clampOffset);
		transform.position = new Vector3(x, y, transform.position.z);

        if (rb.linearVelocity.x > 0.01f)
        {
            spriteRenderer.flipX = true;
        }
        else if (rb.linearVelocity.x < -0.01f)
        {
            spriteRenderer.flipX = false;
        }
    }

	public virtual void TakeDamage(float damage)
	{
		health -= damage;
	}

	protected virtual void ShootAtPlayer()
	{
		if ((playerTransform.position - transform.position).magnitude > range) { return; }
		if (projectilePrefab == null || playerTransform == null) return;

		Vector2 baseDirection = ((Vector2)playerTransform.position - (Vector2)transform.position).normalized;

		float spreadAngle = Random.Range(-30f, 30f);
		Vector2 direction = Quaternion.Euler(0f, 0f, spreadAngle) * baseDirection;

		GameObject projectile = Instantiate(projectilePrefab, transform.position, Quaternion.identity);

		BasicBullet projectileScript = projectile.AddComponent<BasicBullet>();
		projectileScript.Constructor(baseDirection, projectileSpeed, range, damage, this);
	}

	protected virtual void RotateEnemy()
	{
		Vector2 dirToTarget = GetDirToTarget();
		transform.up = dirToTarget;
	}

	protected void MoveEnemy()
	{
		Vector2 dirToTarget = GetDirToTarget();

		rb.linearVelocity = dirToTarget * moveSpeed;
	}

	protected void StopEnemy()
	{
		if (rb != null)
		{
			rb.linearVelocity = Vector2.zero;
		}
	}

	protected void runKinematicArrive()
	{
		RotateEnemy();
		MoveEnemy();
	}

	protected Vector2 GetDirToTarget()
	{
		Vector2 distToTarget = player.transform.position - transform.position;
		//Normalize vector to only use direction
		Vector2 dirToTarget = distToTarget.normalized;
		return dirToTarget;
	}

	protected Vector3 GetDirToTargetVector3()
	{
		Vector2 dirToTarget = GetDirToTarget();

		transform.up = dirToTarget;

		Vector3 dirToTarget3 = new Vector3(dirToTarget.x, dirToTarget.y, 0);
		return dirToTarget3;
	}

	public float GetCost()
	{
		return cost;
	}
}
