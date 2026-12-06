using System.Collections.Generic;
using MonoSandbox;
using MonoSandbox.Behaviours;
using UnityEngine;

public class BalloonManager : MonoBehaviour
{
	public List<GameObject> objectList = new List<GameObject>();

	public float balloonPower = 2f;

	public float maxSpeed = 1.5f;

	public bool primaryDown;

	public bool editMode;

	public bool canPlace;

	public GameObject Cursor;

	public GameObject itemsFolder;

	public GameObject Balloon;

	public void Start()
	{
		itemsFolder = ((Component)this).gameObject;
	}

	public void Update()
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected Obj, but got Unknown
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Expected Obj, but got Unknown
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Expected Obj, but got Unknown
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		if (editMode)
		{
			if (!(bool)((Object)(object)Cursor))
			{
				Cursor = GameObject.CreatePrimitive((PrimitiveType)0);
				Cursor.transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
				Cursor.GetComponent<Renderer>().material = new Material(RefCache.Selection);
				Object.Destroy((Object)(object)Cursor.GetComponent<SphereCollider>());
			}
			RaycastHit hit = RefCache.Hit;
			Cursor.transform.position = hit.point;
			bool flag = (Object)(object)hit.collider != (Object)null && (Object)(object)hit.collider.attachedRigidbody != (Object)null && ((Object)((Component)hit.transform).gameObject).name.Contains("MonoObject");
			Cursor.GetComponent<Renderer>().material.color = (flag ? new Color(0.392f, 0.722f, 0.82f, 115f / 255f) : new Color(0.8314f, 0.2471f, 0.1569f, 115f / 255f));
			primaryDown = Inputs.RightPrimary;
			if (primaryDown)
			{
				if (!(canPlace & flag) || !RefCache.HitExists)
				{
					return;
				}
				foreach (Transform item in hit.transform)
				{
					Transform val = item;
					if (((Object)val).name.Contains("Balloon MonoObject"))
					{
						return;
					}
				}
				GameObject val2 = Object.Instantiate<GameObject>(Balloon);
				val2.layer = 8;
				((Object)val2).name = "Balloon MonoObject";
				objectList.Add(val2);
				val2.transform.parent = itemsFolder.transform;
				val2.transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);
				val2.transform.position = hit.point + Vector3.up * 0.3f + Cursor.transform.forward / 3f;
				Balloon balloon = val2.AddComponent<Balloon>();
				LineRenderer val3 = val2.gameObject.AddComponent<LineRenderer>();
				((Renderer)val3).material = new Material(Shader.Find("Sprites/Default"));
				val3.startColor = Color.white;
				val3.endColor = Color.white;
				val3.startWidth = 0.012f;
				val3.endWidth = 0.012f;
				val3.positionCount = 2;
				SpringLine springLine = val2.AddComponent<SpringLine>();
				springLine.makeLine = false;
				springLine.lineRenderer = val3;
				springLine.pointone = ((Component)val2.transform.GetChild(0)).gameObject;
				springLine.pointtwo = ((Component)hit.transform).gameObject;
				SpringJoint val4 = val2.AddComponent<SpringJoint>();
				val4.maxDistance = 0f;
				val4.spring = 20f;
				val4.damper = 10f;
				((Joint)val4).connectedBody = hit.collider.attachedRigidbody;
				balloon.power = balloonPower;
				val2.GetComponent<Rigidbody>().constraints = (RigidbodyConstraints)112;
				HapticManager.Haptic(HapticManager.HapticType.Create);
				canPlace = false;
			}
			else
			{
				canPlace = true;
			}
		}
		else if ((Object)(object)Cursor != (Object)null)
		{
			Object.Destroy((Object)(object)Cursor);
		}
	}
}
