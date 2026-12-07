using UnityEngine;

public class Zombie : MonoBehaviour
{
    public Animator anim;
    public GameObject zombie;
    public bool Spawning;
    public float spawnAtTime;

    //Int variable to say which location we are occupying
    public int occupiedLocation;

    private ZombieSpawner spawner;
    private bool isStanding;
    private bool isDead;

    public int damage = 2;
    private Health playerHealth;

    //We need some variables:
    //A min shoot delay
    public float minShootDelay = .5f;

    //A max shoot delay
    public float maxShootDelay = 2f;
    //A current shoot delay
    public float currentShootDelay = 0f;

    //A timer which keeps tracks of how much time has passed since the last shot
    private float timer;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = GetComponent<Animator>();
        spawner = FindAnyObjectByType<ZombieSpawner>();
        playerHealth = FindAnyObjectByType<Health>();

        //The current shoot delay should be a random number between the min and max shoot delay
        currentShootDelay = PickShootDelay();

    }

    //A random shoot delay. The spawner makes it shorter as the score climbs
    private float PickShootDelay()
    {
        float delay = Random.Range(minShootDelay, maxShootDelay);
        if (spawner != null)
        {
            delay *= spawner.ShootDelayMultiplier;
        }
        return delay;
    }

    // Update is called once per frame
    void Update()
    {
        if (isDead) return;
        //Stop shooting once the player is dead
        if (playerHealth != null && playerHealth.IsDead) return;

        //Increase the shoot timer in seconds
        timer += Time.deltaTime;
        //If the shoot timer is greater than the current shoot delay
        if (timer >= currentShootDelay)
        {

            //Then we will tell the Animator to set the 'Shoot' trigger
            //Randomise the current shoot delay again
            anim.SetTrigger("Shoot");

            currentShootDelay = PickShootDelay();

            //Reset the timer to zero
            timer = 0f;
        }        
    }

    public void SetStandingTrue()
    {
        isStanding = true;
    }

    public void SetStandingFalse()
    {
        isStanding = false;
    }

    // Called by the player's AnimationManager when a shot lands on this zombie.
    // Returns true if the shot killed it. A zombie that is still rising, or is
    // already dying, cannot be killed (or scored) again.
    public bool TryKill()
    {
        if (!isStanding || isDead)
        {
            return false;
        }

        isDead = true;
        Die();
        return true;
    }

    private void Die()
    {
        anim.Play("ZombieDeath");

        // TODO: 1) find score manager 2) increment score
        ScoreManager.instance.IncreaseScoreByOne();

        Destroy(transform.parent.gameObject, 0.5f);
    }

    // The grave stays taken until the dead zombie has gone,
    // so a new zombie cannot rise on top of one that is still falling.
    private void OnDestroy()
    {
        if (spawner == null) return;

        //Talk to the zombie spawner and tell it the location is no longer occupied
        spawner.locations[occupiedLocation].occupiedLocations = false;
    }

    // called during the shooting animation
    public void ShootPlayer()
    {
        if (isDead) return;

        //Check if the player is idling
        GameObject player = GameObject.FindWithTag("Player");
        // early return (only available in a void method) => stop doing anything
        if (player == null) 
        {
            // do nothing and stop here
            return; 
        }

        Animator playerAnimator = player.GetComponent<Animator>();
        AnimatorStateInfo currentStateInfo = playerAnimator.GetCurrentAnimatorStateInfo(0);
        bool playerIsInIdleState = currentStateInfo.IsName("Base Layer.JangIdle");
        // ! or != means "NOT" equal 
        if (!playerIsInIdleState)
        {
            //If they are not idling, we take damage
            Health health = player.GetComponent<Health>();
            health.TakeDamage(damage);
            
        }

    }

}
