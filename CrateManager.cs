using MonoSandbox.Behaviours;
using UnityEngine;

public class CrateManager : PlacementHandling
{
	public GameObject Crate;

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
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		base.Activated(hitInfo);
		GameObject val = Object.Instantiate<GameObject>(Crate);
		Rigidbody val2 = val.AddComponent<Rigidbody>();
		GameObject val3 = new GameObject();
		val3.AddComponent<BoxCollider>();
		val.layer = 8;
		((Object)val).name = ((Object)val).name + "MonoObject";
		val3.layer = 0;
		val3.transform.SetParent(val.transform, false);
		val.transform.SetParent(SandboxContainer.transform, false);
		val2.useGravity = true;
		val2.mass = 2.5f;
		val.transform.forward = hitInfo.normal;
		val.transform.position = hitInfo.point + val.transform.forward / 4f;
	}
}
