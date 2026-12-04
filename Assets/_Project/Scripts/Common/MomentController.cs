// MomentController: runs the step list for one moment. Interactables call StepDone(index) through events.

// A step only counts if it is the current one; too early = wrong action; after the last step onComplete fires.

// ResetMoment reloads the scene.
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
public class MomentController : MonoBehaviour
{
    [System.Serializable]
    public class Step
    {
        public string name;
        public UnityEvent onDone;
    }

    [SerializeField] Step[] steps;
    [SerializeField] UnityEvent onWrongAction, onComplete;
    int current;

    public void StepDone(int index)
    {    
        if (index < current) return;                             
        if (index > current) { onWrongAction.Invoke(); return; }  
        steps[current].onDone.Invoke();
        if (++current >= steps.Length) onComplete.Invoke();
   Debug.Log($"StepDone({index}), current = {current}"); }

    public void WrongAction() => onWrongAction.Invoke();

    public void ResetMoment() => SceneManager.LoadScene(gameObject.scene.buildIndex);
    

}