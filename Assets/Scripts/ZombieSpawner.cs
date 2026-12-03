using System.Collections.Generic;
using UnityEngine;

[System.Serializable]

//Custom data set which stores the poition and rotation the zombie should have
public class ZombieLocation
{
    //Variable which stores the zombies position
    public Transform zombiePosition;
    //Variable which stores the zombies scale
    public Vector3 zombieScale;

    //A bool which says if this location is occupied
    public bool occupiedLocations;
}
public class ZombieSpawner : MonoBehaviour
{
    public GameObject zombie;
    public float minRespawnTime;
    public float maxRespawnTime;

    [Header("Difficulty ramp")]
    //The score at which the game is as hard as it gets
    public int scoreForMaxDifficulty = 50;
    //The respawn times used once the score reaches scoreForMaxDifficulty
    //(minRespawnTime and maxRespawnTime above are the times at the start of a run)
    public float minRespawnTimeAtMaxDifficulty = 0.5f;
    public float maxRespawnTimeAtMaxDifficulty = 2f;
    //What each zombie's shoot delay is multiplied by at max difficulty (1 = no change, 0.5 = twice as fast)
    public float shootDelayMultiplierAtMaxDifficulty = 0.5f;

    private Health playerHealth;

    //Variable for our current respawn time
    private float currentRespawnTime = 2f;
    //Variale for a timer, which will count up later
    private float timer;

    public ZombieLocation[] locations;

    //A list of available locations
    public List<ZombieLocation> availableLocationsList;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerHealth = FindAnyObjectByType<Health>();

        //Picking a random number between min and max respawn time
        currentRespawnTime = PickRespawnTime();
        //assign this to our current respawn time variable

    }

    //How far along the difficulty ramp we are: 0 at the start, 1 at max difficulty
    public float DifficultyProgress
    {
        get
        {
            int score = ScoreManager.instance != null ? ScoreManager.instance.CurrentScore : 0;
            return DifficultyRamp.Progress(score, scoreForMaxDifficulty);
        }
    }

    //Zombies multiply their shoot delay by this, so they fire more often as the score climbs
    public float ShootDelayMultiplier
    {
        get { return DifficultyRamp.Scale(1f, shootDelayMultiplierAtMaxDifficulty, DifficultyProgress); }
    }

    //A random respawn time, from a range that shrinks as the score climbs
    private float PickRespawnTime()
    {
        float progress = DifficultyProgress;
        float min = DifficultyRamp.Scale(minRespawnTime, minRespawnTimeAtMaxDifficulty, progress);
        float max = DifficultyRamp.Scale(maxRespawnTime, maxRespawnTimeAtMaxDifficulty, progress);
        return Random.Range(min, max);
    }

    // Update is called once per frame
    void Update()
    {
        //No new zombies once the player is dead
        if (playerHealth != null && playerHealth.IsDead) return;

        //increase our timer variable in seconds
        timer += Time.deltaTime;
        //When the timer is greater than the current spawn time
        if (timer > currentRespawnTime)
        {

            //Clear the availableLocationsList so we have a blank list
            availableLocationsList.Clear();
            //Check each location, and if it is not occupied, we add it to the available locations list
            foreach (ZombieLocation location in locations)
            {
                if (location.occupiedLocations == false)
                {
                    availableLocationsList.Add(location);
                }
            }

            //Hint: you will need to use a loop - either for or foreach

            //If the length of available locations list is greater than zero
            if (availableLocationsList.Count > 0)
            {
                GameObject newZombie = Instantiate(zombie);

                //Run the below code BUT instead of picking a random location from the locations array
                //We pick a random location from the availableLocations list

                //Pick a random zombie location from our array of zombie locations
                //To do this, we need to:
                //Pick a random number between 0 and the number of items we have in the locations array
                int locationIndex = Random.Range(0, availableLocationsList.Count);

                //We want to make the occupied bool true for this location
                availableLocationsList[locationIndex].occupiedLocations = true;

                Vector3 newPosition = availableLocationsList[locationIndex].zombiePosition.position;
                newPosition.z -= 1f;

                newZombie.transform.position = newPosition;

                newZombie.transform.localScale = availableLocationsList[locationIndex].zombieScale;
                //Set the position of our new zombie to our location position

                //Set the scale of our new zombie to our location scale

                //We get the Zombie component from the new Zombie
                //We access its occupied location int
                //We then use System.Array.IndexOf -
                //This allows us to specify an array, and specify an object (in this case, ZombieLocation)
                //And calculates the index that object has in the array
                //We use availableLocationsList[locationIndex] as the object because
                //This is the Zombie location we have chosen from the availableLocationsList
                ZombieLocation selectedLocation = availableLocationsList[locationIndex];
                int indexOfSelectedLocation = System.Array.IndexOf(locations, selectedLocation);

                newZombie.GetComponentInChildren<Zombie>().occupiedLocation = indexOfSelectedLocation;
            }
            currentRespawnTime = PickRespawnTime();
            timer = 0;


        }

    }
}
