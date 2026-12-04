// StepReporter: put on an interactable. Report() tells the MomentController which step was just done.

using UnityEngine;
public class StepReporter : MonoBehaviour
{
    [SerializeField] MomentController controller;
    [SerializeField] int stepIndex;

    public void Report() => controller.StepDone(stepIndex);
}