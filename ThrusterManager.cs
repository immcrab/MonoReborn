using System.Collections.Generic;
using MonoSandbox;
using MonoSandbox.Behaviours;
using UnityEngine;

public class ThrusterManager : MonoBehaviour
{
	public List<GameObject> objectList = new List<GameObject>();

	public bool primaryDown;

	public bool canPlace;

	public bool editMode;

	public float multiplier = 4f;

	public GameObject Cursor;

	public GameObject itemsFolder;

	public GameObject ThrusterModel;

	public GameObject ThrustParticles;

	public void Start()
	{
		itemsFolder = ((Component)this).gameObject;
	}

	public void Update()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Expected Obj, but got Unknown
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		RaycastHit hit = RefCache.Hit;
		if ((Object)(object)Cursor != (Object)null)
		{
			bool flag = (Object)(object)hit.collider != (Object)null && (Object)(object)hit.collider.attachedRigidbody != (Object)null && ((Object)((Component)hit.transform).gameObject).name.Contains("MonoObject");
			Cursor.GetComponent<Renderer>().material.color = (flag ? new Color(0.392f, 0.722f, 0.82f, 115f / 255f) : new Color(0.8314f, 0.2471f, 0.1569f, 115f / 255f));
			Cursor.transform.position = hit.point;
			Cursor.transform.forward = -hit.normal;
			primaryDown = Inputs.RightPrimary;
			if (primaryDown)
			{
				if (canPlace & flag)
				{
					GameObject val = Object.Instantiate<GameObject>(ThrusterModel);
					val.transform.localScale = new Vector3(10f, 10f, 10f);
					val.transform.SetParent(((Component)hit.collider).transform, true);
					val.transform.position = hit.point;
					((Object)val).name = "Thruster MonoObject";
					objectList.Add(val);
					ThrusterControls thrusterControls = val.AddComponent<ThrusterControls>();
					thrusterControls.rb = hit.collider.attachedRigidbody;
					thrusterControls.multiplier = multiplier;
					thrusterControls.particle = Object.Instantiate<GameObject>(ThrustParticles);
					val.GetComponent<Renderer>().material.color = Color.black;
					val.transform.forward = -hit.normal;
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
			Cursor = Object.Instantiate<GameObject>(ThrusterModel);
			Cursor.transform.localScale = new Vector3(10f, 10f, 10f);
			Cursor.GetComponent<Renderer>().material = new Material(RefCache.Selection);
		}
		else if ((Object)(object)Cursor != (Object)null)
		{
			Object.Destroy((Object)(object)Cursor.gameObject);
		}
		if (!editMode && (Object)(object)Cursor != (Object)null)
		{
			Object.Destroy((Object)(object)Cursor.gameObject);
		}
	}
}
