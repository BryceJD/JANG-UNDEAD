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
        // Update still runs while the game is paused (only timers stop),
        // so input has to be ignored here or clicks on the pause menu would fire the gun.
        if (PauseHandler.IsPaused) return;
        if (reloading) return;
        if (health != null && health.IsDead) return;

        timeSinceLastShot += Time.deltaTime;

        // Stand up
        // Only when crouched: a trigger stays set until the animator uses it, so a
        // stand-up pressed while already standing would wait and play after the next crouch.
        if (Input.GetButtonDown("Stand Up Action") && crouching)
        {
            animator.ResetTrigger("TriggerCrouch");
            animator.SetTrigger("TriggerStandUp");
            crouching = false;
        }

        // Crouch
        // Only when standing: a crouch left waiting would pull Jang back into cover on the
        // next stand-up while "crouching" is still false, letting him shoot without being hit.
        else if (Input.GetButtonDown("Crouch Action") && !crouching)
        {
            animator.ResetTrigger("TriggerStandUp");
            animator.ResetTrigger("TriggerShoot");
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

        // Start Reload: when the gun is empty, or early when the player presses R
        if (ammunition.IsEmpty() || Input.GetKeyDown(KeyCode.R))
        {
            StartReload();
        }

    }

    // Jang ducks into cover and reloads. Does nothing if the gun is already full
    // or a reload is already under way.
    private void StartReload()
    {
        if (reloading || ammunition.IsFull()) return;

        // Only when standing: a crouch trigger set while already crouched would wait
        // and pull Jang back down after his next stand-up.
        if (!crouching)
        {
            animator.SetTrigger("TriggerCrouch");
            animator.ResetTrigger("TriggerStandUp");
        }

        reloading = true;
        crouching = true;

        StartCoroutine(Reload());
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

