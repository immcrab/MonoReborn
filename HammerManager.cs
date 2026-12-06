using MonoSandbox;
using MonoSandbox.Behaviours;
using UnityEngine;

public class HammerManager : MonoBehaviour
{
	public bool editMode;

	private float lastTime;

	public GameObject asset;

	public GameObject holdable;

	public GameObject point;

	private AudioSource _hammerSource;

	private GorillaVelocityEstimator _velEstimator;

	public void Update()
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		if (editMode && (Object)(object)holdable == (Object)null)
		{
			holdable = Object.Instantiate<GameObject>(asset);
			holdable.transform.eulerAngles = new Vector3(0f, 90f, -90f);
			holdable.transform.localScale = new Vector3(-1f, 1f, 1f);
			holdable.transform.localPosition = new Vector3(-0.03f, 0.02f, 0.035f);
			holdable.transform.SetParent(RefCache.RHand.transform, false);
			point = ((Component)holdable.transform.GetChild(0)).gameObject;
			_hammerSource = holdable.GetComponent<AudioSource>();
			_velEstimator = point.AddComponent<GorillaVelocityEstimator>();
		}
		else if (!editMode && (Object)(object)holdable != (Object)null)
		{
			Object.Destroy((Object)(object)holdable);
		}
		else
		{
			if (!editMode || !((Object)(object)holdable != (Object)null) || !(Time.time > lastTime + 0.25f))
			{
				return;
			}
			Vector3 angularVelocity = _velEstimator.angularVelocity;
			if (!(angularVelocity.magnitude > 4f))
			{
				return;
			}
			Collider[] array = Physics.OverlapSphere(point.transform.position, 0.07f);
			Collider[] array2 = array;
			foreach (Collider val in array2)
			{
				Rigidbody componentInParent = ((Component)val).GetComponentInParent<Rigidbody>();
				if ((bool)((Object)(object)componentInParent) && ((Object)val).name.Contains("MonoObject"))
				{
					lastTime = Time.time;
					angularVelocity = _velEstimator.angularVelocity;
					componentInParent.AddExplosionForce(1800f * Mathf.Clamp(angularVelocity.magnitude * 1.8f, 1.25f, 3f), Vector3.Lerp(((Component)val).transform.position, holdable.transform.position, 0.4f), 10f);
					HapticManager.Haptic(HapticManager.HapticType.Use);
					AudioSource hammerSource = _hammerSource;
					angularVelocity = _velEstimator.angularVelocity;
					hammerSource.pitch = Mathf.Clamp(angularVelocity.magnitude / 20f, 0.9f, 1f);
					_hammerSource.Play();
					((Component)componentInParent).GetComponent<BombDetonate>()?.Explode();
					((Component)componentInParent).GetComponent<Explode>()?.ExplodeObject();
				}
			}
		}
	}
}
