using UnityEngine;

public class FlowerEnemy : EnemyBase
{   


    private float fireCountdown = 0f;

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();
        if (playerTransform == null) return;

        float distanceToPlayer = Vector2.Distance(transform.position, playerTransform.position);

        if (distanceToPlayer <= range)
        {
            animator.SetBool("isShooting", true);

            if (fireCountdown <= 0f)
            {
                ShootAtPlayer();
                fireCountdown = fireRate;

            }
        } else
        {
            animator.SetBool("isShooting", false);
        }


        if (fireCountdown > 0f)
        {
            // Decrease the countdown timer
            fireCountdown -= Time.deltaTime;
        }

        // Flips based on where the players X is in comparison to the flower enemy's X position
        spriteRenderer.flipX = playerTransform.position.x > transform.position.x;
    }

}
