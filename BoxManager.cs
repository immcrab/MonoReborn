using MonoSandbox;
using MonoSandbox.Behaviours;
using UnityEngine;

public class BoxManager : PlacementHandling
{
	public bool IsPlane;

	public override GameObject CursorRef
	{
		get
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			GameObject val = GameObject.CreatePrimitive((PrimitiveType)3);
			val.transform.localScale = new Vector3(0.4f, 0.4f, 0.4f);
			Object.Destroy((Object)(object)val.GetComponent<Collider>());
			return val;
		}
	}

	public override void DrawCursor(RaycastHit hitInfo)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		base.DrawCursor(hitInfo);
		Cursor.transform.position = hitInfo.point + Cursor.transform.forward / 4f;
		Cursor.transform.forward = hitInfo.normal;
	}

	public override void Activated(RaycastHit hitInfo)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Expected Obj, but got Unknown
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected Obj, but got Unknown
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		base.Activated(hitInfo);
		if (!IsPlane)
		{
			GameObject val = GameObject.CreatePrimitive((PrimitiveType)3);
			GameObject val2 = new GameObject();
			val2.AddComponent<BoxCollider>();
			val.layer = 8;
			((Object)val).name = ((Object)val).name + "MonoObject";
			val2.layer = 0;
			val2.transform.SetParent(val.transform, false);
			val.transform.SetParent(SandboxContainer.transform, false);
			Rigidbody val3 = val.AddComponent<Rigidbody>();
			val3.useGravity = true;
			val3.mass = 2.5f;
			val.transform.forward = hitInfo.normal;
			val.transform.position = hitInfo.point + val.transform.forward / 4f;
			val.GetComponent<Renderer>().material = RefCache.Default;
			val.transform.localScale = new Vector3(0.4f, 0.4f, 0.4f);
		}
		else
		{
			GameObject val4 = GameObject.CreatePrimitive((PrimitiveType)3);
			GameObject val5 = new GameObject();
			val5.AddComponent<BoxCollider>();
			val4.layer = 8;
			((Object)val4).name = ((Object)val4).name + "MonoObject";
			val5.layer = 0;
			val5.transform.SetParent(val4.transform, false);
			val4.transform.SetParent(SandboxContainer.transform, false);
			Rigidbody val6 = val4.AddComponent<Rigidbody>();
			val6.useGravity = true;
			val6.mass = 2.5f;
			val4.transform.forward = hitInfo.normal;
			val4.transform.position = hitInfo.point + val4.transform.forward / 4f;
			val4.GetComponent<Renderer>().material = RefCache.Default;
			val4.transform.localScale = new Vector3(0.6f, 0.6f, 0.1f);
		}
	}

	public void LateUpdate()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)Cursor != (Object)null)
		{
			Cursor.transform.localScale = (IsPlane ? new Vector3(0.6f, 0.6f, 0.1f) : new Vector3(0.4f, 0.4f, 0.4f));
		}
	}
}
