// FridgeBuilder (Editor only): one click builds the M1 fridge with a hinged door.
// Menu: Tools > Build M1 Fridge. Needs CabinetDoor.cs in the project.
// Creates: open box, hinge, door, handle (XR Simple Interactable + CabinetDoor), locked food inside.
// OnOpened is wired to: play a sound + unlock the food. You wire StepReporter.Report yourself.

using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public static class FridgeBuilder
{
    [MenuItem("Tools/Build M1 Fridge")]
    static void Build()
    {
        // Fridge root, placed where the Scene view is looking. Front of the fridge faces -Z.
        var root = new GameObject("Fridge");
        Undo.RegisterCreatedObjectUndo(root, "Build M1 Fridge");
        if (SceneView.lastActiveSceneView != null)
        {
            Vector3 p = SceneView.lastActiveSceneView.pivot;
            root.transform.position = new Vector3(p.x, 0f, p.z);
        }

        // Body: open box (0.8 wide, 1.2 tall, 0.6 deep), front left open.
        Cube("Back",   root.transform, new Vector3(0f, 0.6f, 0.28f),    new Vector3(0.8f, 1.2f, 0.04f));
        Cube("Left",   root.transform, new Vector3(-0.38f, 0.6f, 0f),   new Vector3(0.04f, 1.2f, 0.6f));
        Cube("Right",  root.transform, new Vector3(0.38f, 0.6f, 0f),    new Vector3(0.04f, 1.2f, 0.6f));
        Cube("Top",    root.transform, new Vector3(0f, 1.18f, 0f),      new Vector3(0.8f, 0.04f, 0.6f));
        Cube("Bottom", root.transform, new Vector3(0f, 0.02f, 0f),      new Vector3(0.8f, 0.04f, 0.6f));

        // Hinge at the left edge of the opening. Door swings around this.
        var hinge = new GameObject("DoorHinge");
        hinge.transform.SetParent(root.transform, false);
        hinge.transform.localPosition = new Vector3(-0.4f, 0.6f, -0.3f);

        // Door (empty parent so the handle doesn't inherit the door's squashed scale).
        var door = new GameObject("Door");
        door.transform.SetParent(hinge.transform, false);
        door.transform.localPosition = new Vector3(0.4f, 0f, -0.025f);
        Cube("DoorMesh", door.transform, Vector3.zero, new Vector3(0.8f, 1.2f, 0.05f));

        // Handle: this is what the player grabs.
        var handle = Cube("DoorHandle", door.transform, new Vector3(0.3f, 0f, -0.05f), new Vector3(0.04f, 0.3f, 0.04f));
        handle.AddComponent<XRSimpleInteractable>();
        var cabinet = handle.AddComponent<CabinetDoor>();
        var so = new SerializedObject(cabinet);
        so.FindProperty("hinge").objectReferenceValue = hinge.transform;
        so.ApplyModifiedPropertiesWithoutUndo();

        // Creak sound (assign a clip on the AudioSource afterwards).
        var audio = handle.AddComponent<AudioSource>();
        audio.playOnAwake = false;
        audio.spatialBlend = 1f;

        // Food inside the fridge, locked until the door opens.
        var food = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        food.name = "Food";
        food.transform.SetParent(root.transform, false);
        food.transform.localPosition = new Vector3(0f, 0.1f, 0f);
        food.transform.localScale = Vector3.one * 0.12f;
        var foodGrab = food.AddComponent<XRGrabInteractable>();
        foodGrab.enabled = false;

        // OnOpened -> play creak, unlock food.
        UnityEventTools.AddVoidPersistentListener(cabinet.OnOpened, audio.Play);
        var setEnabled = (UnityAction<bool>)System.Delegate.CreateDelegate(
            typeof(UnityAction<bool>), foodGrab, typeof(Behaviour).GetProperty("enabled").GetSetMethod());
        UnityEventTools.AddBoolPersistentListener(cabinet.OnOpened, setEnabled, true);

        EditorSceneManager.MarkSceneDirty(root.scene);
        Selection.activeGameObject = root;
    }

    static GameObject Cube(string name, Transform parent, Vector3 pos, Vector3 scale)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        go.transform.localScale = scale;
        return go;
    }
}
