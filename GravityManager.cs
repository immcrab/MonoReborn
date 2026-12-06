using MonoSandbox;
using MonoSandbox.Behaviours;
using UnityEngine;

public class GravityManager : MonoBehaviour
{
	private bool primaryDown;

	private bool canPlace;

	public bool editMode = false;

	private GameObject Cursor = null;

	private void Update()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Expected Obj, but got Unknown
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		RaycastHit hit = RefCache.Hit;
		if ((Object)(object)Cursor != (Object)null)
		{
			bool flag = ((Object)((Component)hit.transform).gameObject).name.Contains("MonoObject") && (Object)(object)hit.collider != (Object)null && (Object)(object)hit.collider.attachedRigidbody != (Object)null;
			Cursor.GetComponent<Renderer>().material.color = (flag ? new Color(0.392f, 0.722f, 0.82f, 115f / 255f) : new Color(0.8314f, 0.2471f, 0.1569f, 115f / 255f));
			Cursor.transform.position = hit.point;
			primaryDown = Inputs.RightPrimary;
			if (primaryDown)
			{
				if (canPlace && ((Object)((Component)hit.transform).gameObject).name.Contains("MonoObject") && (Object)(object)hit.collider != (Object)null && (Object)(object)hit.collider.attachedRigidbody != (Object)null)
				{
					Rigidbody attachedRigidbody = hit.collider.attachedRigidbody;
					attachedRigidbody.useGravity = !attachedRigidbody.useGravity;
					HapticManager.Haptic(HapticManager.HapticType.Create);
					canPlace = false;
				}
			}
			else
			{
				canPlace = true;
			}
		}
		else if (editMode)
		{
			Cursor = GameObject.CreatePrimitive((PrimitiveType)0);
			Cursor.transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
			Cursor.GetComponent<Renderer>().material = new Material(RefCache.Selection);
			Object.Destroy((Object)(object)Cursor.GetComponent<SphereCollider>());
		}
		else if ((bool)((Object)(object)Cursor))
		{
			Object.Destroy((Object)(object)Cursor.gameObject);
		}
		if (!editMode && (bool)((Object)(object)Cursor))
		{
			Object.Destroy((Object)(object)Cursor.gameObject);
		}
	}
}
