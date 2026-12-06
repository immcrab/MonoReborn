using System.Collections.Generic;
using MonoSandbox;
using MonoSandbox.Behaviours;
using UnityEngine;

public class SpringManager : MonoBehaviour
{
	public List<GameObject> objectList = new List<GameObject>();

	public bool primaryDown;

	public bool canPlace;

	public bool editMode;

	public bool BasePlaced;

	public RaycastHit baseHit;

	public SpringJoint joint;

	public GameObject Cursor;

	public void Update()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Expected Obj, but got Unknown
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		RaycastHit hit = RefCache.Hit;
		if ((Object)(object)Cursor != (Object)null)
		{
			Cursor.transform.position = hit.point;
			bool flag = ((Object)((Component)hit.transform).gameObject).name.Contains("MonoObject");
			Cursor.GetComponent<Renderer>().material.color = (flag ? new Color(0.392f, 0.722f, 0.82f, 115f / 255f) : new Color(0.8314f, 0.2471f, 0.1569f, 115f / 255f));
			primaryDown = Inputs.RightPrimary;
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
		void PlaceJoint(RaycastHit val)
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Expected Obj, but got Unknown
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Expected Obj, but got Unknown
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Expected Obj, but got Unknown
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			if (!BasePlaced)
			{
				baseHit = val;
				BasePlaced = true;
			}
			else
			{
				foreach (Transform item in baseHit.transform)
				{
					Transform val2 = item;
					if (((Object)val2).name.Contains("MSJoint"))
					{
						return;
					}
				}
				GameObject val3 = new GameObject();
				((Object)val3).name = "MSJoint MonoObject";
				val3.transform.SetParent(baseHit.transform, false);
				objectList.Add(val3);
				FixedJoint val4 = val3.AddComponent<FixedJoint>();
				((Joint)val4).connectedBody = ((Component)baseHit.transform).GetComponent<Rigidbody>();
				joint = ((Component)val3.transform).gameObject.AddComponent<SpringJoint>();
				joint.minDistance = Vector3.Distance(baseHit.transform.position, val.transform.position) - 1f;
				joint.damper = 30f;
				joint.spring = 10f;
				((Joint)joint).massScale = 12f;
				((Joint)joint).autoConfigureConnectedAnchor = false;
				((Joint)joint).connectedBody = ((Component)val.transform).GetComponent<Rigidbody>();
				LineRenderer val5 = val3.gameObject.AddComponent<LineRenderer>();
				((Renderer)val5).material = new Material(Shader.Find("Sprites/Default"));
				val5.startColor = Color.white;
				val5.endColor = Color.white;
				val5.startWidth = 0.012f;
				val5.endWidth = 0.012f;
				val5.positionCount = 2;
				SpringLine springLine = val3.AddComponent<SpringLine>();
				springLine.makeLine = false;
				springLine.lineRenderer = val5;
				springLine.pointone = val3;
				springLine.pointtwo = ((Component)val.transform).gameObject;
				HapticManager.Haptic(HapticManager.HapticType.Create);
				BasePlaced = false;
			}
		}
	}
}
