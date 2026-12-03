
using UnityEngine;
public class StepReporter : MonoBehaviour
{
    [SerializeField] MomentController controller;
    [SerializeField] int stepIndex;

    public void Report() => controller.StepDone(stepIndex);
}