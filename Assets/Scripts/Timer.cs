using UnityEngine;
using TMPro;
public class Timer : MonoBehaviour
{
   public static Timer Instance;
   public TextMeshProUGUI timerText; 
   public float roundduration = 90f;  
   float timeremaining;
   bool roundactive = false;
   void Awake() => Instance = this;
   void Start() => StartRound();
   public void StartRound()
   {
   roundactive = true;
   timeremaining = roundduration;
   Score.Instance.CheckAndSaveHighScore();
   TargetSpawner.Instance.ClearTargets();
   TargetSpawner.Instance.SpawnAllTargets();
   }
   public void EndRound()
   { 
      if (!roundactive) return;
      roundactive = false;
      TargetSpawner.Instance.ClearTargets();
      Score.Instance.CheckAndSaveHighScore();
      StartRound();
   }
   void Update()
   {
      if (!roundactive) return;
      timeremaining -= Time.deltaTime;
      timerText.text="Time: " + Mathf.Round(timeremaining);

      if (timeremaining <= 0) EndRound(); 
   }
}
