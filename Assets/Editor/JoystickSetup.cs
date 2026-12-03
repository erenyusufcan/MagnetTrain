using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.OnScreen;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

// Editor-only setup helper. Joystick behaviour comes from Unity's OnScreenStick.
public static class JoystickSetup
{
    [MenuItem("Tools/Joystick/Set Up On-Screen Stick")]
    public static void Create()
    {
        if (EditorApplication.isPlaying) return;
        var canvases = Object.FindObjectsOfType<Canvas>();
        if (canvases.Length != 1)
        {
            Debug.LogError("Joystick setup expects exactly one Canvas.");
            return;
        }
        var canvas = canvases[0];
        if (canvas.transform.Find("JoystickBase") != null)
        {
            Debug.LogWarning("JoystickBase already exists. No duplicate created.");
            return;
        }
        var eventSystem = Object.FindObjectOfType<EventSystem>();
        if (eventSystem == null || eventSystem.GetComponent<InputSystemUIInputModule>() == null)
        {
            Debug.LogError("An EventSystem with InputSystemUIInputModule is required.");
            return;
        }
        var circle = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
        if (circle == null)
        {
            Debug.LogError("Unity built-in circle sprite was not found.");
            return;
        }

        Undo.SetCurrentGroupName("Set up on-screen joystick");
        var root = new GameObject("JoystickBase", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        Undo.RegisterCreatedObjectUndo(root, "Create joystick");
        root.transform.SetParent(canvas.transform, false);
        var rect = root.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = Vector2.zero;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(180, 220);
        rect.sizeDelta = new Vector2(240, 240);
        var background = root.GetComponent<Image>();
        background.sprite = circle;
        background.color = new Color(0.12f, 0.18f, 0.25f, 0.6f);
        background.raycastTarget = false;

        var handle = new GameObject("JoystickHandle", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        Undo.RegisterCreatedObjectUndo(handle, "Create joystick handle");
        handle.transform.SetParent(root.transform, false);
        var handleRect = handle.GetComponent<RectTransform>();
        handleRect.anchorMin = handleRect.anchorMax = new Vector2(0.5f, 0.5f);
        handleRect.pivot = new Vector2(0.5f, 0.5f);
        handleRect.anchoredPosition = Vector2.zero;
        handleRect.sizeDelta = new Vector2(110, 110);
        var handleImage = handle.GetComponent<Image>();
        handleImage.sprite = circle;
        handleImage.color = new Color(0.82f, 0.94f, 1f, 0.95f);
        handleImage.raycastTarget = true;
        var stick = Undo.AddComponent<OnScreenStick>(handle);
        stick.controlPath = "<Gamepad>/leftStick";
        stick.movementRange = 65;
        stick.behaviour = OnScreenStick.Behaviour.RelativePositionWithStaticOrigin;
        stick.useIsolatedInputActions = true;

        Selection.activeGameObject = handle;
        EditorSceneManager.MarkSceneDirty(canvas.gameObject.scene);
        EditorSceneManager.SaveScene(canvas.gameObject.scene);
        Debug.Log("JOYSTICK_SETUP_OK: base 240, handle 110, range 65, path <Gamepad>/leftStick.");
    }

}
