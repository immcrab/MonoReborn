using GorillaTag;
using MonoSandbox.Behaviours;
using UnityEngine;

public class RagdollManager : PlacementHandling
{
	public bool UseGorilla;

	public GameObject Gorilla;

	public GameObject Body;

	public override GameObject CursorRef
	{
		get
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			GameObject val = GameObject.CreatePrimitive((PrimitiveType)2);
			val.transform.localScale = new Vector3(0.4f, 0.3f, 0.4f);
			Object.Destroy((Object)(object)val.GetComponent<Collider>());
			return val;
		}
	}

	public void Start()
	{
		Offset = 4.5f;
	}

	public override void DrawCursor(RaycastHit hitInfo)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		base.DrawCursor(hitInfo);
		Cursor.transform.position = hitInfo.point + Vector3.up * 0.15f;
	}

	public override void Activated(RaycastHit hitInfo)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Expected Obj, but got Unknown
		base.Activated(hitInfo);
		if (UseGorilla)
		{
			GameObject val = Object.Instantiate<GameObject>(Gorilla);
			((Object)val).name = ((Object)val).name + "MonoObject_Ragdoll";
			val.transform.SetParent(SandboxContainer.transform, false);
			Transform[] componentsInChildren = ((Component)val.transform.GetChild(1)).GetComponentsInChildren<Transform>();
			foreach (Transform val2 in componentsInChildren)
			{
				((Component)val2).gameObject.layer = 8;
				((Object)val2).name = ((Object)val2).name + "MonoObject";
			}
			val.transform.position = hitInfo.point + new Vector3(0f, 0.45f, 0f);
			GTColor.HSVRanges val3 = new GTColor.HSVRanges(0f, 1f, 0.8f, 0.6f, 1f, 1f);
			Material material = new Material(((Renderer)((Component)val.transform.GetChild(0)).GetComponent<SkinnedMeshRenderer>()).material)
			{
				color = GTColor.RandomHSV(val3)
			};
			((Renderer)val.GetComponentInChildren<SkinnedMeshRenderer>()).material = material;
			RagdollRig.Build(val, SandboxContainer.transform);
		}
		else
		{
			GameObject val4 = Object.Instantiate<GameObject>(Body);
			((Object)val4).name = ((Object)val4).name + "MonoObject_Ragdoll";
			val4.transform.SetParent(SandboxContainer.transform, false);
			Transform[] componentsInChildren2 = ((Component)val4.transform.GetChild(0)).GetComponentsInChildren<Transform>();
			foreach (Transform val5 in componentsInChildren2)
			{
				((Component)val5).gameObject.layer = 8;
				((Object)val5).name = ((Object)val5).name + "MonoObject";
			}
			val4.transform.position = hitInfo.point + new Vector3(0f, 0.6f, 0f);
			val4.transform.localScale = new Vector3(0.4f, 0.4f, 0.5f);
			((Component)val4.transform.GetChild(1)).GetComponent<Renderer>().material.color = Color.grey;
			RagdollRig.Build(val4, SandboxContainer.transform);
		}
	}
}
