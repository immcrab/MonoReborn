using MonoSandbox;
using MonoSandbox.Behaviours;
using UnityEngine;

public class BeanManager : PlacementHandling
{
	public bool IsBarrel;

	public bool IsWheel;

	public GameObject Barrel;

	public GameObject Explosion;

	public override GameObject CursorRef
	{
		get
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			GameObject val = GameObject.CreatePrimitive((PrimitiveType)0);
			val.transform.localScale = new Vector3(0.4f, 0.4f, 0.4f);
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
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		base.DrawCursor(hitInfo);
		Cursor.transform.position = hitInfo.point + Cursor.transform.up / 4.5f;
		Cursor.transform.up = hitInfo.normal;
	}

	public override void Activated(RaycastHit hitInfo)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected Obj, but got Unknown
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Expected Obj, but got Unknown
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0346: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_037e: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Expected Obj, but got Unknown
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		base.Activated(hitInfo);
		if (IsBarrel)
		{
			GameObject val = Object.Instantiate<GameObject>(Barrel);
			val.AddComponent<BoxCollider>().size = new Vector3(0.025f, 0.025f, 0.025f);
			Rigidbody val2 = val.AddComponent<Rigidbody>();
			GameObject val3 = new GameObject();
			val3.AddComponent<BoxCollider>().size = new Vector3(0.025f, 0.025f, 0.025f);
			Explode explode = val.AddComponent<Explode>();
			explode.Multiplier = 4f;
			explode.Explosion = Explosion;
			val.layer = 8;
			((Object)val).name = ((Object)val).name + "MonoObject";
			val3.layer = 0;
			val3.transform.SetParent(val.transform, false);
			val.transform.SetParent(SandboxContainer.transform, false);
			val2.useGravity = true;
			val2.mass = 3.5f;
			val.transform.up = hitInfo.normal;
			val.transform.position = hitInfo.point + val.transform.up / 2.5f;
			val.transform.localScale = new Vector3(15f, 15f, 15f);
		}
		else if (IsWheel)
		{
			GameObject val4 = GameObject.CreatePrimitive((PrimitiveType)2);
			val4.transform.localScale = new Vector3(0.3f, 0.05f, 0.3f);
			Rigidbody val5 = val4.AddComponent<Rigidbody>();
			GameObject val6 = new GameObject();
			val6.AddComponent<BoxCollider>();
			val4.layer = 8;
			((Object)val4).name = ((Object)val4).name + "MonoObject";
			val6.layer = 0;
			val6.transform.SetParent(val4.transform, false);
			val4.transform.SetParent(SandboxContainer.transform, false);
			val5.useGravity = true;
			val5.mass = 3.5f;
			val4.transform.up = hitInfo.normal;
			val4.transform.position = hitInfo.point + val4.transform.up / 2.5f;
			val4.GetComponent<Renderer>().material = RefCache.Default;
		}
		else
		{
			GameObject val7 = GameObject.CreatePrimitive((PrimitiveType)1);
			Rigidbody val8 = val7.AddComponent<Rigidbody>();
			GameObject val9 = new GameObject();
			val9.AddComponent<CapsuleCollider>().height = 2f;
			val7.layer = 8;
			((Object)val7).name = ((Object)val7).name + "MonoObject";
			val9.layer = 0;
			val9.transform.SetParent(val7.transform, false);
			val7.transform.SetParent(SandboxContainer.transform, false);
			val8.useGravity = true;
			val8.mass = 3.5f;
			val7.transform.up = hitInfo.normal;
			val7.transform.position = hitInfo.point + val7.transform.up / 2.5f;
			val7.GetComponent<Renderer>().material = RefCache.Default;
			val7.transform.localScale = new Vector3(0.4f, 0.4f, 0.4f);
		}
	}
}
