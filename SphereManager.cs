using MonoSandbox;
using MonoSandbox.Behaviours;
using UnityEngine;

public class SphereManager : PlacementHandling
{
	public bool IsEnemy;

	public bool IsSoftbody;

	public GameObject Softbody;

	public GameObject Entity;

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
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected Obj, but got Unknown
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Expected Obj, but got Unknown
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		base.Activated(hitInfo);
		if (!IsSoftbody && !IsEnemy)
		{
			GameObject val = GameObject.CreatePrimitive((PrimitiveType)0);
			Rigidbody val2 = val.AddComponent<Rigidbody>();
			GameObject val3 = new GameObject();
			val3.AddComponent<SphereCollider>();
			val.layer = 8;
			((Object)val).name = ((Object)val).name + "MonoObject";
			val3.layer = 0;
			val3.transform.SetParent(val.transform, false);
			val.transform.SetParent(SandboxContainer.transform, false);
			val2.useGravity = true;
			val2.mass = 3.5f;
			val.transform.forward = hitInfo.normal;
			val.transform.position = hitInfo.point + val.transform.forward / 4f;
			val.GetComponent<Renderer>().material = RefCache.Default;
			val.transform.localScale = new Vector3(0.4f, 0.4f, 0.4f);
		}
		else if (IsSoftbody && !IsEnemy)
		{
			GameObject val4 = Object.Instantiate<GameObject>(Softbody);
			val4.layer = 8;
			((Object)val4).name = ((Object)val4).name + "MonoObject";
			val4.transform.SetParent(SandboxContainer.transform, false);
			foreach (Transform componentInChild in ((Component)val4.transform.GetChild(0)).GetComponentInChildren<Transform>())
			{
				Transform val5 = componentInChild;
				((Object)val5).name = ((Object)val5).name + "MonoObject";
			}
			val4.transform.forward = hitInfo.normal;
			val4.transform.position = hitInfo.point + val4.transform.forward / 4f;
			((Component)val4.transform.GetChild(1)).GetComponent<Renderer>().material = RefCache.Default;
			val4.transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);
			val4.AddComponent<BoneSphere>();
		}
		else if (!IsSoftbody && IsEnemy)
		{
			GameObject val6 = Object.Instantiate<GameObject>(Entity);
			((Object)val6).name = "MonoObject";
			val6.AddComponent<SphereCollider>();
			Enemy enemy = val6.AddComponent<Enemy>();
			enemy.Health = 40f;
			enemy.Defence = 1.75f;
			val6.transform.SetParent(SandboxContainer.transform, false);
			val6.transform.position = hitInfo.point + Vector3.up / 2f;
		}
	}
}
