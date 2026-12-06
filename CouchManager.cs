using MonoSandbox.Behaviours;
using UnityEngine;

public class CouchManager : PlacementHandling
{
	public GameObject Couch;

	public override GameObject CursorRef
	{
		get
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			GameObject val = GameObject.CreatePrimitive((PrimitiveType)3);
			val.transform.localScale = new Vector3(1.25f, 0.6f, 0.55f);
			Object.Destroy((Object)(object)val.GetComponent<Collider>());
			return val;
		}
	}

	public override void DrawCursor(RaycastHit hitInfo)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		base.DrawCursor(hitInfo);
		Cursor.transform.position = hitInfo.point + Vector3.up * 0.4f;
	}

	public override void Activated(RaycastHit hitInfo)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		base.Activated(hitInfo);
		GameObject val = Object.Instantiate<GameObject>(Couch);
		Rigidbody val2 = val.AddComponent<Rigidbody>();
		val.layer = 8;
		val.AddComponent<BoxCollider>();
		((Object)val).name = ((Object)val).name + "MonoObject";
		val.transform.SetParent(SandboxContainer.transform, false);
		val2.useGravity = true;
		val2.mass = 8f;
		val.transform.position = hitInfo.point + Vector3.up * 0.4f;
		val.transform.localScale = new Vector3(100f, 100f, 100f);
	}
}
