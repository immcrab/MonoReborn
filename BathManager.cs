using MonoSandbox.Behaviours;
using UnityEngine;

public class BathManager : PlacementHandling
{
	public GameObject Bath;

	public override GameObject CursorRef
	{
		get
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			GameObject val = GameObject.CreatePrimitive((PrimitiveType)3);
			val.transform.localScale = new Vector3(0.4f, 1f, 0.4f);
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
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		base.Activated(hitInfo);
		GameObject val = Object.Instantiate<GameObject>(Bath);
		Rigidbody val2 = val.AddComponent<Rigidbody>();
		val.layer = 8;
		((Object)val).name = ((Object)val).name + "MonoObject";
		val.transform.SetParent(SandboxContainer.transform, false);
		val2.useGravity = true;
		val2.mass = 8f;
		val.transform.forward = hitInfo.normal;
		val.transform.position = hitInfo.point + val.transform.forward / 4f;
		val.transform.localScale = new Vector3(20f, 20f, 20f);
	}
}
