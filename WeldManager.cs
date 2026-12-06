using MonoSandbox;
using MonoSandbox.Behaviours;
using UnityEngine;

public class WeldManager : MonoBehaviour
{
	public bool primaryDown;

	public bool canPlace;

	public bool editMode;

	public bool BasePlaced;

	public GameObject baseHit;

	public GameObject Cursor;

	private void Update()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Expected Obj, but got Unknown
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		RaycastHit hit = RefCache.Hit;
		if ((Object)(object)Cursor != (Object)null)
		{
			Cursor.transform.position = hit.point;
			primaryDown = Inputs.RightPrimary;
			bool flag = ((Object)((Component)hit.transform).gameObject).name.Contains("MonoObject") && (Object)(object)hit.collider != (Object)null && (Object)(object)hit.collider.attachedRigidbody != (Object)null;
			Cursor.GetComponent<Renderer>().material.color = (flag ? new Color(0.392f, 0.722f, 0.82f, 115f / 255f) : new Color(0.8314f, 0.2471f, 0.1569f, 115f / 255f));
			if (primaryDown)
			{
				if ((canPlace & flag) && RefCache.HitExists)
				{
					PlaceJoint(hit);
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

	private void PlaceJoint(RaycastHit hit)
	{
		if (!BasePlaced)
		{
			baseHit = ((Component)hit.transform).gameObject;
			BasePlaced = true;
			return;
		}
		if (((Object)baseHit).GetInstanceID() != ((Object)((Component)hit.transform).gameObject).GetInstanceID())
		{
			FixedJoint val = ((Component)hit.transform).gameObject.AddComponent<FixedJoint>();
			((Joint)val).connectedBody = hit.collider.attachedRigidbody;
			((Joint)val).autoConfigureConnectedAnchor = true;
		}
		BasePlaced = false;
	}
}
