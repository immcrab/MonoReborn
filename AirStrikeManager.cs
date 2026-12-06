using MonoSandbox;
using MonoSandbox.Behaviours;
using UnityEngine;

public class AirStrikeManager : MonoBehaviour
{
	public bool primaryDown;

	public bool canPlace;

	public bool editMode;

	public GameObject Cursor;

	public GameObject AirStrikeModel;

	public GameObject CursorModel;

	public GameObject ExplodeModel;

	private GameObject itemsFolder = null;

	public void Start()
	{
		itemsFolder = ((Component)this).gameObject;
	}

	public void Update()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		RaycastHit hit = RefCache.Hit;
		if ((Object)(object)Cursor != (Object)null)
		{
			Cursor.transform.position = hit.point;
			Cursor.transform.forward = hit.normal;
			primaryDown = Inputs.RightPrimary;
			if (primaryDown)
			{
				if (canPlace)
				{
					GameObject val = Object.Instantiate<GameObject>(AirStrikeModel);
					val.transform.SetParent(itemsFolder.transform, false);
					val.transform.position = hit.point + new Vector3(0f, 80f, 0f);
					val.transform.localScale = new Vector3(50f, 50f, 50f);
					Airstrike airstrike = val.AddComponent<Airstrike>();
					airstrike.StrikeLocation = hit.point;
					airstrike.ExplosionOBJ = ExplodeModel;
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
			Cursor = Object.Instantiate<GameObject>(CursorModel);
			Cursor.transform.localScale = new Vector3(20f, 20f, 20f);
		}
		else if ((bool)((Object)(object)Cursor))
		{
			Object.Destroy((Object)(object)Cursor.gameObject);
		}
		if (!editMode && (bool)((Object)(object)Cursor))
		{
			Object.Destroy((Object)(object)Cursor.gameObject);
		}
	}
}
