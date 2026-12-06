using UnityEngine;

namespace MonoSandbox.Behaviours;

public class PlacementHandling : MonoBehaviour
{
	public float Offset = 4f;

	public bool IsEditing;

	public bool IsActivated;

	public bool Placed;

	public GameObject Cursor;

	public GameObject SandboxContainer;

	public virtual GameObject CursorRef { get; }

	public virtual void Activated(RaycastHit hitInfo)
	{
		HapticManager.Haptic(HapticManager.HapticType.Create);
	}

	public virtual void DrawCursor(RaycastHit hitInfo)
	{
	}

	private void Start()
	{
		SandboxContainer = RefCache.SandboxContainer;
	}

	private void Update()
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected Obj, but got Unknown
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		if (!(bool)((Object)(object)SandboxContainer))
		{
			SandboxContainer = RefCache.SandboxContainer;
		}
		if (IsEditing && !(bool)((Object)(object)Cursor))
		{
			Cursor = CursorRef;
			Cursor.GetComponent<Renderer>().material = new Material(RefCache.Selection);
		}
		else if (!IsEditing && (bool)((Object)(object)Cursor))
		{
			Object.Destroy((Object)(object)Cursor);
		}
		RaycastHit hit = RefCache.Hit;
		if (IsEditing && (bool)((Object)(object)Cursor))
		{
			if (Cursor.activeSelf != RefCache.HitExists)
			{
				Cursor.SetActive(RefCache.HitExists);
			}
			Cursor.GetComponent<Renderer>().material.color = new Color(0.392f, 0.722f, 0.82f, 115f / 255f);
			if (RefCache.HitExists)
			{
				DrawCursor(hit);
			}
			IsActivated = Inputs.RightPrimary;
			if (IsActivated && !Placed)
			{
				Placed = true;
				Activated(hit);
			}
			else if (!IsActivated && Placed)
			{
				Placed = false;
			}
		}
	}
}
