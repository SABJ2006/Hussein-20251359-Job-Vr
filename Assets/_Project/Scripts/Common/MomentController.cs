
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