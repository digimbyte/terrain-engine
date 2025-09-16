using UnityEngine;
using UnityEngine.UI;

/**
 * File: MPJoystick.cs
 * Author: Chris Danielson of (monkeyprism.com)
 * 
// USED TO BE: Joystick.js taken from Penelope iPhone Tutorial
//
// Joystick creates a movable joystick (via GUITexture) that 
// handles touch input, taps, and phases. Dead zones can control
// where the joystick input gets picked up and can be normalized.
//
// Optionally, you can enable the touchPad property from the editor
// to treat this Joystick as a TouchPad. A TouchPad allows the finger
// to touch down at any point and it tracks the movement relatively 
// without moving the graphic
*/

[RequireComponent(typeof(Image))]
public class MPJoystick : MonoBehaviour
{
    class Boundary
    {
        public Vector2 min = Vector2.zero;
        public Vector2 max = Vector2.zero;
    }

    private static MPJoystick[] joysticks;					// A static collection of all joysticks
    private static bool enumeratedJoysticks = false;
    private static float tapTimeDelta = 0.3f;				// Time allowed between taps

    public bool touchPad;
    public Vector2 position = Vector2.zero;
    public Rect touchZone;
    public Vector2 deadZone = Vector2.zero;						// Control when position is output
    public bool normalize = false; 							// Normalize output after the dead-zone?
    public int tapCount;
    public bool KeyDown = false;

    private int lastFingerId = -1;								// Finger last used for this joystick
    private float tapTimeWindow;							// How much time there is left for a tap to occur
    private Vector2 fingerDownPos;
    //private float fingerDownTime;
    //private float firstDeltaTime = 0.5f;

    private Image gui;
    private Canvas canvas;
    private Rect defaultRect;								// Default position / extents of the joystick graphic (in screen space)
    private Boundary guiBoundary = new Boundary();			// Boundary for joystick graphic (screen space)
    private Vector2 guiTouchOffset;						// Half size of the joystick image (screen space)
    private Vector2 guiCenter;							// Center of joystick (screen space)

    void Start()
    {
        gui = GetComponent<Image>();
        canvas = GetComponentInParent<Canvas>();

        // Compute the screen-space rect of the joystick image
        defaultRect = GetImageScreenRect();

        if (touchPad)
        {
            // If a sprite has been assigned, then use the rect from the image as our touchZone
            if (gui != null && gui.sprite != null)
                touchZone = defaultRect;
        }
        else
        {
            guiTouchOffset.x = defaultRect.width * 0.5f;
            guiTouchOffset.y = defaultRect.height * 0.5f;

            // Cache the center of the GUI, since it doesn't change
            guiCenter.x = defaultRect.x + guiTouchOffset.x;
            guiCenter.y = defaultRect.y + guiTouchOffset.y;

            // Build the GUI boundary (in screen space)
            guiBoundary.min.x = defaultRect.x - guiTouchOffset.x;
            guiBoundary.max.x = defaultRect.x + guiTouchOffset.x;
            guiBoundary.min.y = defaultRect.y - guiTouchOffset.y;
            guiBoundary.max.y = defaultRect.y + guiTouchOffset.y;
        }
    }

    private Rect GetImageScreenRect()
    {
        if (gui == null)
            return new Rect(0, 0, 0, 0);

        var rt = gui.rectTransform;
        Vector3[] corners = new Vector3[4];
        rt.GetWorldCorners(corners);

        if (canvas == null)
            canvas = gui.GetComponentInParent<Canvas>();

        Camera cam = (canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay) ? canvas.worldCamera : null;
        Vector2 min = RectTransformUtility.WorldToScreenPoint(cam, corners[0]);
        Vector2 max = RectTransformUtility.WorldToScreenPoint(cam, corners[2]);
        return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
    }

    private bool IsPointerOverGui(Vector2 screenPos)
    {
        if (gui == null)
            return false;
        if (canvas == null)
            canvas = gui.GetComponentInParent<Canvas>();
        Camera cam = (canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay) ? canvas.worldCamera : null;
        return RectTransformUtility.RectangleContainsScreenPoint(gui.rectTransform, screenPos, cam);
    }

    public Vector2 getGUICenter()
    {
        return guiCenter;
    }

    void Disable()
    {
        gameObject.SetActive(false);
        //enumeratedJoysticks = false;	
    }

    private void ResetJoystick()
    {
        lastFingerId = -1;
        position = Vector2.zero;
        fingerDownPos = Vector2.zero;
    }

    public bool IsFingerDown()
    {
        return (lastFingerId != -1);
    }

    public bool IsKeyDown()
    {
        if (IsFingerDown())
        {
            if (!KeyDown)
            {
                KeyDown = true;
                return true;
            }
        }
        else
        {
            KeyDown = false;
        }

        return false;
    }

    public void LatchedFinger(int fingerId)
    {
        // If another joystick has latched this finger, then we must release it
        if (lastFingerId == fingerId)
            ResetJoystick();
    }

    void Update()
    {
        if (!enumeratedJoysticks)
        {
            // Collect all joysticks in the game, so we can relay finger latching messages
            joysticks = (MPJoystick[])FindObjectsOfType(typeof(MPJoystick));
            enumeratedJoysticks = true;
        }

        int count = Input.touchCount;

        if (tapTimeWindow > 0)
            tapTimeWindow -= Time.deltaTime;
        else
            tapCount = 0;

        if (count == 0)
            ResetJoystick();
        else
        {
            for (int i = 0; i < count; i++)
            {
                Touch touch = Input.GetTouch(i);
                Vector2 guiTouchPos = touch.position - guiTouchOffset;

                bool shouldLatchFinger = false;
                if (touchPad)
                {
                    if (touchZone.Contains(touch.position))
                        shouldLatchFinger = true;
                }
                else if (IsPointerOverGui(touch.position))
                {
                    shouldLatchFinger = true;
                }

                // Latch the finger if this is a new touch
                if (shouldLatchFinger && (lastFingerId == -1 || lastFingerId != touch.fingerId))
                {

                    if (touchPad)
                    {
                        //gui.color.a = 0.15;
                        lastFingerId = touch.fingerId;
                        //fingerDownPos = touch.position;
                        //fingerDownTime = Time.time;
                    }

                    lastFingerId = touch.fingerId;

                    // Accumulate taps if it is within the time window
                    if (tapTimeWindow > 0)
                        tapCount++;
                    else
                    {
                        tapCount = 1;
                        tapTimeWindow = tapTimeDelta;
                    }

                    // Tell other joysticks we've latched this finger
                    //for (  j : Joystick in joysticks )
                    foreach (MPJoystick j in joysticks)
                    {
                        if (j != this)
                            j.LatchedFinger(touch.fingerId);
                    }
                }

                if (lastFingerId == touch.fingerId)
                {
                    // Override the tap count with what the iPhone SDK reports if it is greater
                    // This is a workaround, since the iPhone SDK does not currently track taps
                    // for multiple touches
                    if (touch.tapCount > tapCount)
                        tapCount = touch.tapCount;

                    if (touchPad)
                    {
                        // For a touchpad, let's just set the position directly based on distance from initial touchdown
                        position.x = Mathf.Clamp((touch.position.x - fingerDownPos.x) / (touchZone.width / 2), -1, 1);
                        position.y = Mathf.Clamp((touch.position.y - fingerDownPos.y) / (touchZone.height / 2), -1, 1);
                    }
                    else
                    {
                        // Compute joystick position based on touch position relative to the GUI center (no moving of the image)
                        Vector2 delta = touch.position - guiCenter;
                        position.x = Mathf.Clamp(delta.x / guiTouchOffset.x, -1, 1);
                        position.y = Mathf.Clamp(delta.y / guiTouchOffset.y, -1, 1);
                    }

                    if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                        ResetJoystick();
                }
            }
        }

        // For non-touchPad mode, position is computed directly from touch deltas while latched.

        // Adjust for dead zone	
        var absoluteX = Mathf.Abs(position.x);
        var absoluteY = Mathf.Abs(position.y);

        if (absoluteX < deadZone.x)
        {
            // Report the joystick as being at the center if it is within the dead zone
            position.x = 0;
        }
        else if (normalize)
        {
            // Rescale the output after taking the dead zone into account
            position.x = Mathf.Sign(position.x) * (absoluteX - deadZone.x) / (1 - deadZone.x);
        }

        if (absoluteY < deadZone.y)
        {
            // Report the joystick as being at the center if it is within the dead zone
            position.y = 0;
        }
        else if (normalize)
        {
            // Rescale the output after taking the dead zone into account
            position.y = Mathf.Sign(position.y) * (absoluteY - deadZone.y) / (1 - deadZone.y);
        }

    }

}