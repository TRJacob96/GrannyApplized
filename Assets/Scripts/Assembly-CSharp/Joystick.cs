using System;
using UnityEngine;

// Referenced only as a field type by other unused legacy controllers (SidescrollControl, FPSControllerNEW,
// FirstPersonControl, CameraRelativeControl, PlayerRelativeControl); nothing in any scene or prefab places an
// actual Joystick component (confirmed by GUID search), so the on-screen touch joystick this once drew with
// GUITexture was never wired up either. GUITexture was removed from Unity, so the drawing code that used it
// is stripped here; .position, .tapCount, .Disable() and .IsFingerDown() keep working as before.
[Serializable]
public class Joystick : MonoBehaviour
{
	private static Joystick[] joysticks;

	private static bool enumeratedJoysticks;

	private static float tapTimeDelta;

	public bool touchPad;

	public Rect touchZone;

	public Vector2 deadZone;

	public bool normalize;

	public Vector2 position;

	public int tapCount;

	private int lastFingerId;

	private float tapTimeWindow;

	private Vector2 fingerDownPos;

	private float fingerDownTime;

	private float firstDeltaTime;

	private Rect defaultRect;

	private Boundary guiBoundary;

	private Vector2 guiTouchOffset;

	private Vector2 guiCenter;

	public bool havestopped;

	public GameObject footstepScriptHolder;

	public GameObject JoystickBase;

	public GameObject joystickCircle;

	public Joystick()
	{
		deadZone = Vector2.zero;
		lastFingerId = -1;
		firstDeltaTime = 0.5f;
		guiBoundary = new Boundary();
	}

	static Joystick()
	{
		tapTimeDelta = 0.3f;
	}

	public virtual void Start()
	{
		footstepScriptHolder = GameObject.Find("Main Camera");
		defaultRect.x += base.transform.position.x * (float)Screen.width;
		defaultRect.y += base.transform.position.y * (float)Screen.height;
		float x = 0f;
		Vector3 vector = base.transform.position;
		vector.x = x;
		base.transform.position = vector;
		float y = 0f;
		Vector3 vector2 = base.transform.position;
		vector2.y = y;
		base.transform.position = vector2;
		defaultRect.width = 0.13f * (float)Screen.width;
		defaultRect.height = defaultRect.width;
		defaultRect.x = 0.09f * (float)Screen.width;
		defaultRect.y = 0.13f * (float)Screen.height;
		float width = 0.13f * (float)Screen.width;
		pixelInset.width = width;
		joystickRing.pixelInset = pixelInset;
		float width2 = defaultRect.width;
		Rect pixelInset2 = joystickRing.pixelInset;
		pixelInset2.height = width2;
		joystickRing.pixelInset = pixelInset2;
		float x2 = 0.09f * (float)Screen.width;
		Rect pixelInset3 = joystickRing.pixelInset;
		pixelInset3.x = x2;
	}

	public virtual void Disable()
	{
		base.gameObject.SetActive(false);
		enumeratedJoysticks = false;
	}

	public virtual void ResetJoystick()
	{
		if (!havestopped)
		{
			havestopped = true;
			((Footsteps)footstepScriptHolder.GetComponent(typeof(Footsteps))).stopwalk();
		}
		lastFingerId = -1;
		position = Vector2.zero;
		fingerDownPos = Vector2.zero;
	}

	public virtual bool IsFingerDown()
	{
		return lastFingerId != -1;
	}

	public virtual void LatchedFinger(int fingerId)
	{
		if (lastFingerId == fingerId)
		{
			ResetJoystick();
		}
	}

	public virtual void Update()
	{
		if (!enumeratedJoysticks)
		{
			joysticks = (Joystick[])UnityEngine.Object.FindObjectsOfType(typeof(Joystick));
			enumeratedJoysticks = true;
		}
		int touchCount = Input.touchCount;
		if (tapTimeWindow > 0f)
		{
			tapTimeWindow -= Time.deltaTime;
			((Footsteps)footstepScriptHolder.GetComponent(typeof(Footsteps))).walk();
			havestopped = false;
		}
		else
		{
			tapCount = 0;
		}
		if (touchCount == 0)
		{
			ResetJoystick();
		}
		else
		{
			for (int i = 0; i < touchCount; i++)
			{
				Touch touch = Input.GetTouch(i);
				Vector2 vector = touch.position - guiTouchOffset;
				bool flag = touchPad && touchZone.Contains(touch.position);
				if (flag && (lastFingerId == -1 || lastFingerId != touch.fingerId))
				{
					if (touchPad)
					{
						lastFingerId = touch.fingerId;
						fingerDownPos = touch.position;
						fingerDownTime = Time.time;
					}
					lastFingerId = touch.fingerId;
					if (tapTimeWindow > 0f)
					{
						tapCount++;
					}
					else
					{
						tapCount = 1;
						tapTimeWindow = tapTimeDelta;
					}
					Joystick[] array = joysticks;
					foreach (Joystick joystick in array)
					{
						if (joystick != this)
						{
							joystick.LatchedFinger(touch.fingerId);
						}
					}
				}
				if (lastFingerId == touch.fingerId)
				{
					if (touch.tapCount > tapCount)
					{
						tapCount = touch.tapCount;
					}
					if (touchPad)
					{
						position.x = Mathf.Clamp((touch.position.x - fingerDownPos.x) / (touchZone.width / 2f), -1f, 1f);
						position.y = Mathf.Clamp((touch.position.y - fingerDownPos.y) / (touchZone.height / 2f), -1f, 1f);
					}
					else
					{
						((Footsteps)footstepScriptHolder.GetComponent(typeof(Footsteps))).walk();
					}
					if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
					{
						ResetJoystick();
					}
				}
			}
		}
		float num = Mathf.Abs(position.x);
		float num2 = Mathf.Abs(position.y);
		if (num < deadZone.x)
		{
			position.x = 0f;
		}
		else if (normalize)
		{
			position.x = Mathf.Sign(position.x) * (num - deadZone.x) / (1f - deadZone.x);
		}
		if (num2 < deadZone.y)
		{
			position.y = 0f;
		}
		else if (normalize)
		{
			position.y = Mathf.Sign(position.y) * (num2 - deadZone.y) / (1f - deadZone.y);
		}
	}
}
