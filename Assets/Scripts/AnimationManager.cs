using System.Collections;
using UnityEngine;

public class AnimationManager : MonoBehaviour

{
    private Animator animator;
    public bool reloading;
    public bool crouching;
    public AudioSource rechamber;
    [SerializeField] private Ammunition ammunition;
    private Health health;
    private Camera mainCamera;
    private float timeSinceLastShot = 0f;
    public float fireRate = 0.5f; // Adjust as needed

    void Start()
    {
        animator = GetComponent<Animator>();
        health = GetComponent<Health>();
        mainCamera = Camera.main;
        crouching = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (reloading) return;
        if (health != null && health.IsDead) return;

        timeSinceLastShot += Time.deltaTime;

        // Stand up
        if (Input.GetButtonDown("Stand Up Action"))
        {
            animator.SetTrigger("TriggerStandUp");
            crouching = false;
        }

        // Crouch
        if (Input.GetButtonDown("Crouch Action"))
        {
            animator.SetTrigger("TriggerCrouch");
            crouching = true;
        }

        // SHOOT
        if (Input.GetButtonDown("ShootMouse") && !crouching && !reloading && timeSinceLastShot >= fireRate)
        {
            if (!ammunition.IsEmpty())
            {
                animator.SetTrigger("TriggerShoot");
                ammunition.ReduceByOne();
                timeSinceLastShot = 0f; // reset cooldown
                HitZombieUnderCursor();
            }
        }

        // Start Reload
        if (ammunition.IsEmpty())
        {
            animator.SetTrigger("TriggerCrouch");
            animator.ResetTrigger("TriggerStandUp");

            reloading = true;
            crouching = true;

            StartCoroutine(Reload());
        }

    }

    // A zombie only dies when a shot was actually fired at it, so the fire rate
    // and the ammo count apply to kills as well as to the gun animation.
    private void HitZombieUnderCursor()
    {
        if (mainCamera == null) return;

        Vector2 aimPoint = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        foreach (Collider2D hit in Physics2D.OverlapPointAll(aimPoint))
        {
            Zombie zombie = hit.GetComponent<Zombie>();
            if (zombie != null && zombie.TryKill())
            {
                return;
            }
        }
    }

    //Coroutine which handles reloading - let's call this Reload
    private IEnumerator Reload()
    {
        yield return new WaitForSeconds(1);
        rechamber.Play();
        yield return new WaitForSeconds(2);

        reloading = false;

        ammunition.Reload();

    }
    

}

