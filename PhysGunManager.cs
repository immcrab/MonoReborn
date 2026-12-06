using MonoSandbox;
using UnityEngine;
using UnityEngine.XR;

public class PhysGunManager : MonoBehaviour
{
	private float trigger;

	private bool primary;

	private bool canFreeze;

	private bool shooting;

	public bool editMode;

	public bool inRoom;

	private Vector2 joystick;

	private FixedJoint joint;

	private GameObject BasePoint;

	private GameObject Cursor;

	private GameObject itemsFolder;

	private GameObject rightHand;

	private void Start()
	{
		itemsFolder = ((Component)this).gameObject;
		rightHand = RefCache.RHand;
	}

	private void Update()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected Obj, but got Unknown
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Expected Obj, but got Unknown
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0482: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_034d: Invalid comparison between Unknown and I4
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_041f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0429: Unknown result type (might be due to invalid IL or missing references)
		RaycastHit hit = RefCache.Hit;
		if ((Object)(object)itemsFolder == (Object)null)
		{
			itemsFolder = ((Component)this).gameObject;
			rightHand = RefCache.RHand;
		}
		if (editMode)
		{
			if ((Object)(object)Cursor == (Object)null)
			{
				Cursor = GameObject.CreatePrimitive((PrimitiveType)0);
				Cursor.transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
				Cursor.GetComponent<Renderer>().material = new Material(RefCache.Selection);
				Object.Destroy((Object)(object)Cursor.GetComponent<SphereCollider>());
			}
			Cursor.transform.position = hit.point;
			trigger = Inputs.RightTrigger;
			primary = Inputs.RightPrimary;
			joystick = ControllerInputPoller.Primary2DAxis((XRNode)5);
			Cursor.GetComponent<Renderer>().material.color = (((Object)(object)hit.collider != (Object)null && (Object)(object)hit.collider.attachedRigidbody != (Object)null && ((Object)((Component)hit.transform).gameObject).name.Contains("MonoObject")) ? new Color(0f, 1f, 1f, 115f / 255f) : new Color(1f, 0f, 0f, 115f / 255f));
			if ((Object)(object)BasePoint == (Object)null)
			{
				BasePoint = Object.Instantiate<GameObject>(new GameObject());
				BasePoint.transform.SetParent(rightHand.transform, false);
				joint = BasePoint.AddComponent<FixedJoint>();
				((Joint)joint).autoConfigureConnectedAnchor = true;
			}
			if ((Object)(object)BasePoint.GetComponent<Rigidbody>() != (Object)null && BasePoint.GetComponent<Rigidbody>().useGravity)
			{
				BasePoint.GetComponent<Rigidbody>().constraints = (RigidbodyConstraints)126;
				BasePoint.GetComponent<Rigidbody>().useGravity = false;
			}
			if (trigger > 0.6f)
			{
				Cursor.GetComponent<Renderer>().enabled = false;
				if ((Object)(object)hit.collider != (Object)null && (Object)(object)hit.collider.attachedRigidbody != (Object)null && ((Object)((Component)hit.transform).gameObject).name.Contains("MonoObject") && !shooting)
				{
					if ((Object)(object)hit.rigidbody != (Object)null)
					{
						((Joint)joint).connectedBody = hit.collider.attachedRigidbody;
						((Joint)joint).connectedBody.constraints = (RigidbodyConstraints)0;
						((Joint)joint).connectedMassScale = 1f;
					}
					shooting = true;
				}
				if (primary)
				{
					if (canFreeze && (Object)(object)((Joint)joint).connectedBody != (Object)null)
					{
						if ((int)((Component)((Joint)joint).connectedBody).GetComponent<Rigidbody>().constraints == 0)
						{
							((Component)((Joint)joint).connectedBody).GetComponent<Rigidbody>().constraints = (RigidbodyConstraints)126;
						}
						else
						{
							((Joint)joint).connectedBody.constraints = (RigidbodyConstraints)0;
						}
						canFreeze = false;
					}
				}
				else
				{
					canFreeze = true;
				}
				if (joystick.y > 0.1f || joystick.y < -0.1f)
				{
					BasePoint.transform.localPosition = new Vector3(BasePoint.transform.localPosition.x, BasePoint.transform.localPosition.y + 1f * Time.deltaTime * joystick.y, BasePoint.transform.localPosition.z);
				}
			}
			else
			{
				Cursor.GetComponent<Renderer>().enabled = true;
				shooting = false;
				if ((Object)(object)((Joint)joint).connectedBody != (Object)null)
				{
					((Joint)joint).connectedBody = null;
					BasePoint.transform.localPosition = Vector3.zero;
				}
			}
		}
		else if ((Object)(object)Cursor != (Object)null)
		{
			Object.Destroy((Object)(object)Cursor);
			((Joint)joint).connectedBody = null;
		}
	}

	private void Leave()
	{
	}
}
