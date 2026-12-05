using System.Collections;
using UnityEngine;

public class AdultEnemy : EnemyBase
{

	//range of area around the bully that determines if the target has been reached
	[SerializeField] protected float radiusOfSatisfaction = 1f;
	[SerializeField] protected float attackDuration;
	[SerializeField] protected float visionRange;

	private enum States
	{
		Idling,
		Chasing,
		Attacking
	}

	private States state;
	private States prevState;

	private void SetState(States newState)
	{
		prevState = state;
		state = newState;
		Debug.Log(state);
	}

	protected override void Start()
	{
		base.Start();
		SetState(States.Chasing);

		range = Random.Range(20, 25);
		fireRate = Random.Range(1, 4);
		attackDuration = .5f;
		visionRange = range * 1.5f;
		moveSpeed = Random.Range(moveSpeedRange.x, moveSpeedRange.y);

	}

	protected void FixedUpdate()
	{
		switch (state)
		{
			case (States.Idling):
				IdlingBehavior();
				break;
			case (States.Chasing):
				ChasingBehavior();
				break;
			case (States.Attacking):
				AttackingBehavior();
				break;
		}

        if (rb.linearVelocity.x == 0f && rb.linearVelocity.y == 0f)
        {
            animator.speed = 0f;
            animator.Play("adultwalk", 0, 1 / 5);

        }
        else
        {
            animator.speed = 1f;
        }
    }

	protected override void ShootAtPlayer()
	{
		if ((playerTransform.position - transform.position).magnitude > range) { return; }
		if (projectilePrefab == null || playerTransform == null) return;

		Vector2 baseDirection = ((Vector2)playerTransform.position - (Vector2)transform.position).normalized;

		int shootMod = Random.Range(1, 5);
		Vector2 angleRange = Vector2.zero;
		if (shootMod == 1)
		{
			angleRange = new Vector2(-30f, 30f);
		}
		else if (shootMod == 2)
		{
			angleRange = new Vector2(60f, 120f);
		}
		else if (shootMod == 3)
		{
			angleRange = new Vector2(150f, 210f);
		}
		else if (shootMod == 4)
		{
			angleRange = new Vector2(240f, 300f);
		}
		float spreadAngle = Random.Range(angleRange.x, angleRange.y);
		Vector2 direction = Quaternion.Euler(0f, 0f, spreadAngle) * baseDirection;

		GameObject projectile = Instantiate(projectilePrefab, transform.position, Quaternion.identity);

		BasicBullet projectileScript = projectile.AddComponent<BasicBullet>();
		projectileScript.Constructor(direction, projectileSpeed, range, damage, this);

	}

	private void IdlingBehavior()
	{

		if (wanderRoutine == null) wanderRoutine = StartCoroutine(WanderRoutine());

		Vector2 distToTarget = player.transform.position - transform.position;
		if (distToTarget.magnitude < visionRange)
		{
			if (wanderRoutine != null)
			{
				StopCoroutine(wanderRoutine);
				wanderRoutine = null;
			}
			StopEnemy();
			SetState(States.Chasing);
		}
	}

	private Coroutine wanderRoutine;
	private IEnumerator WanderRoutine()
	{
		yield return new WaitForSeconds(1f);
		Vector2 currDir = Vector2.right;
		while (true)
		{
			rb.linearVelocity = currDir * moveSpeed * .75f;

			yield return new WaitForSeconds(1);
			StopEnemy();
			yield return new WaitForSeconds(.5f);
			currDir = -currDir;
		}
	}

	// Chasing -> Idling
	// ✅ Chasing -> Attacking
	private void ChasingBehavior()
	{
		//Points from this bully to the player
		Vector2 distToTarget = player.transform.position - transform.position;
		// Chasing -> Attacking
		if (distToTarget.magnitude <= range - 10)
		{
			SetState(States.Attacking);
			return;
		}
		if (distToTarget.magnitude > visionRange)
		{
			SetState(States.Idling);
		}
		runKinematicArrive();


	}

	private void ShootPlayer()
	{
		if ((playerTransform.position - transform.position).magnitude > range) { return; }
		if (projectilePrefab == null || playerTransform == null) return;

		Vector2 direction = (playerTransform.position - transform.position).normalized;


		// each punch has to alternate (punch count modulo)
		// each punch has to SetActive(false) after attackduration seconds (maybe just repurpose attack time temp entirely? i don't think it's necessary after this)
		// punch timer has to wait attackduration until starting the next attack

	}

	private IEnumerator AttackTimeTEMP()
	{
		yield return new WaitForSeconds(attackDuration / 5);
		ShootAtPlayer();
		yield return new WaitForSeconds(attackDuration / 5);
		ShootAtPlayer();
		yield return new WaitForSeconds(attackDuration / 5);
		ShootAtPlayer();
		yield return new WaitForSeconds(attackDuration / 5);
		ShootAtPlayer();
		yield return new WaitForSeconds(attackDuration / 5);
		ShootAtPlayer();
		// 	yield return new WaitForSeconds(attackDuration / 2);
		// 	ShootAtPlayer();
		// 	yield return new WaitForSeconds(attackDuration / 2);
		// 	SetState(States.Chasing);
		SetState(States.Chasing);
		StopCoroutine(attackTimerCoroutine);
		attackTimerCoroutine = null;
	}

	private Coroutine attackTimerCoroutine;
	private void AttackingBehavior()
	{
		StopEnemy();
		if (attackTimerCoroutine == null)
		{
			Debug.Log("attack timer coroutine started");
			attackTimerCoroutine = StartCoroutine(AttackTimeTEMP());
		}
		RotateEnemy();
	}

	public float GetDamage()
	{
		return damage;
	}
}
