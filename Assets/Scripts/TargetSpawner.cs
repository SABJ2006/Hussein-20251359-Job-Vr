using UnityEngine;
public class TargetSpawner : MonoBehaviour
{
    public static TargetSpawner Instance;
    public GameObject staticTargetPrefab;
    public GameObject movingTargetPrefab;
    public GameObject movingPenaltyTargetPrefab;
    public GameObject PenaltyTargetPrefab;
    public Transform[] spawnPoints;
    private int activeTargetCount;
    void Awake() => Instance = this;
    public void SpawnAllTargets()
    {
        activeTargetCount = 0;

        foreach (Transform point in spawnPoints)
        {
            int randomNumber = Random.Range(0, 10);
            GameObject prefab;
            bool isPenalty = false;

            if (randomNumber == 0)
            {
                prefab = PenaltyTargetPrefab;
                isPenalty = true;
            }
            else if (randomNumber == 1)
            {
                prefab = movingPenaltyTargetPrefab;
                isPenalty = true;
            }
            else if (randomNumber <= 4)
                prefab = movingTargetPrefab;
            else
                prefab = staticTargetPrefab;

            Instantiate(prefab, point.position, point.rotation, transform);

            if (!isPenalty)
                activeTargetCount++;
        }
    }
    public void TargetDestroyed(bool isPenalty)
    {
        if (!isPenalty)
        {
            activeTargetCount--;
            Debug.Log("Target destroyed, remaining: " + activeTargetCount);

            if (activeTargetCount <= 0)
                Timer.Instance.EndRound();
        }
    }

    public void ClearTargets()
    {
        foreach (Transform child in transform)
            Destroy(child.gameObject);
    }
}