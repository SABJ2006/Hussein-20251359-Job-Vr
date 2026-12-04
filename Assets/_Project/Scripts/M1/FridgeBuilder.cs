// FridgeBuilder (Editor only): one click builds the M1 fridge with a SLIDING door.
// Menu: Tools > Build M1 Fridge. Needs SlideDoor.cs in the project.
// Creates: open box, sliding door (grab + slide), locked food inside.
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

        // Body: open box (0.8 wide, 1.2 tall, 0.6 deep). Only the bottom keeps a collider (food rests on it),
        // so the player can't get stuck on the walls.
        Cube("Back",   root.transform, new Vector3(0f, 0.6f, 0.28f),  new Vector3(0.8f, 1.2f, 0.04f), false);
        Cube("Left",   root.transform, new Vector3(-0.38f, 0.6f, 0f), new Vector3(0.04f, 1.2f, 0.6f), false);
        Cube("Right",  root.transform, new Vector3(0.38f, 0.6f, 0f),  new Vector3(0.04f, 1.2f, 0.6f), false);
        Cube("Top",    root.transform, new Vector3(0f, 1.18f, 0f),    new Vector3(0.8f, 0.04f, 0.6f), false);
        Cube("Bottom", root.transform, new Vector3(0f, 0.02f, 0f),    new Vector3(0.8f, 0.04f, 0.6f), true);

        // Door: slides sideways (+X) in front of the opening. The collider on DoorMesh is what you grab.
        var door = new GameObject("Door");
        door.transform.SetParent(root.transform, false);
        door.transform.localPosition = new Vector3(0f, 0.6f, -0.325f);
        Cube("DoorMesh", door.transform, Vector3.zero, new Vector3(0.8f, 1.2f, 0.05f), true);
        Cube("DoorHandle", door.transform, new Vector3(0.3f, 0f, -0.05f), new Vector3(0.04f, 0.3f, 0.04f), false);

        var slide = door.AddComponent<SlideDoor>();   // adds XR Grab Interactable + Rigidbody by itself

        // Creak sound (assign a clip on the AudioSource afterwards).
        var audio = door.AddComponent<AudioSource>();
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
        UnityEventTools.AddVoidPersistentListener(slide.OnOpened, audio.Play);
        var setEnabled = (UnityAction<bool>)System.Delegate.CreateDelegate(
            typeof(UnityAction<bool>), foodGrab, typeof(Behaviour).GetProperty("enabled").GetSetMethod());
        UnityEventTools.AddBoolPersistentListener(slide.OnOpened, setEnabled, true);

        EditorSceneManager.MarkSceneDirty(root.scene);
        Selection.activeGameObject = root;
    }

    static GameObject Cube(string name, Transform parent, Vector3 pos, Vector3 scale, bool keepCollider)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        go.transform.localScale = scale;
        if (!keepCollider) Object.DestroyImmediate(go.GetComponent<Collider>());
        return go;
    }
}
