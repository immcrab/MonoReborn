using MonoSandbox;
using MonoSandbox.Behaviours;
using UnityEngine;

public class C4Manager : MonoBehaviour
{
	public bool primaryDown;

	public bool canPlace;

	public bool editMode;

	public bool IsMine;

	public float multiplier = 4f;

	public GameObject Explosive;

	public GameObject C4Model;

	public GameObject Mine;

	public GameObject ExplodeModel;

	public GameObject itemsFolder = null;

	private bool _isMine;

	public void Start()
	{
		itemsFolder = ((Component)this).gameObject;
	}

	public void DrawCursor()
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected Obj, but got Unknown
		if ((Object)(object)Explosive != (Object)null)
		{
			Object.Destroy((Object)(object)Explosive);
		}
		Explosive = Object.Instantiate<GameObject>(IsMine ? Mine : C4Model);
		Explosive.transform.localScale = (IsMine ? (Vector3.one * 1f) : (Vector3.one * 1.4f));
		Explosive.GetComponent<Renderer>().material = new Material(RefCache.Selection);
		Object.Destroy((Object)(object)Explosive.GetComponent<Collider>());
	}

	public void Update()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		RaycastHit hit = RefCache.Hit;
		if ((Object)(object)Explosive != (Object)null)
		{
			if (IsMine != _isMine)
			{
				_isMine = IsMine;
				DrawCursor();
			}
			Explosive.transform.position = hit.point;
			if (RefCache.HitExists && IsMine)
			{
				Explosive.transform.up = hit.normal;
			}
			else if (RefCache.HitExists && !IsMine)
			{
				Explosive.transform.forward = hit.normal;
			}
			Explosive.GetComponent<Renderer>().material.color = new Color(0.392f, 0.722f, 0.82f, 115f / 255f);
			primaryDown = Inputs.RightPrimary;
			if (primaryDown && RefCache.HitExists)
			{
				if (canPlace && !IsMine)
				{
					GameObject val = Object.Instantiate<GameObject>(C4Model);
					Object.Destroy((Object)(object)val.GetComponent<MeshCollider>());
					val.AddComponent<BoxCollider>();
					val.transform.SetParent(itemsFolder.transform, false);
					val.transform.position = hit.point;
					val.transform.forward = hit.normal;
					val.transform.localScale = Vector3.one * 1.4f;
					BombDetonate bombDetonate = val.AddComponent<BombDetonate>();
					bombDetonate.ExplosionOBJ = ExplodeModel;
					bombDetonate.multiplier = multiplier;
				}
				else if (canPlace && IsMine)
				{
					GameObject val2 = Object.Instantiate<GameObject>(Mine);
					val2.transform.SetParent(itemsFolder.transform, false);
					val2.transform.position = hit.point;
					val2.transform.up = hit.normal;
					val2.transform.localScale = Vector3.one;
					MineDetonate mineDetonate = val2.AddComponent<MineDetonate>();
					mineDetonate.Explosion = ExplodeModel;
					mineDetonate.Multiplier = multiplier;
				}
				HapticManager.Haptic(HapticManager.HapticType.Create);
				canPlace = false;
			}
			else if (RefCache.HitExists)
			{
				canPlace = true;
			}
		}
		else if (editMode)
		{
			DrawCursor();
		}
		else if ((Object)(object)Explosive != (Object)null)
		{
			Object.Destroy((Object)(object)Explosive.gameObject);
		}
		if (!editMode && (bool)((Object)(object)Explosive))
		{
			Object.Destroy((Object)(object)Explosive.gameObject);
		}
	}
}
