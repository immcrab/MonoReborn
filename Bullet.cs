using MonoSandbox.Behaviours;
using UnityEngine;

public class Bullet : MonoBehaviour
{
	public int gunIndex;

	private bool hasCollided;

	public float bulletSpeed = 10f;

	public GameObject melonExplode;

	private GameObject exploded;

	private void Update()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (gunIndex == 0)
		{
			((Component)this).gameObject.transform.Translate(-((Component)this).transform.right * Time.deltaTime * bulletSpeed);
		}
	}

	private void OnCollisionEnter(Collision other)
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Expected Obj, but got Unknown
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		if (hasCollided)
		{
			return;
		}
		hasCollided = true;
		if (gunIndex == 2)
		{
			((Component)other.transform).GetComponent<Enemy>()?.Damage(2f, 5f, 3f);
			((Component)this).gameObject.SetActive(false);
			exploded = Object.Instantiate<GameObject>(melonExplode);
			exploded.transform.position = ((Component)this).transform.position;
			foreach (Transform item in exploded.transform)
			{
				Transform val = item;
				((Component)val).GetComponent<Rigidbody>().linearVelocity = (val.position - ((Component)this).transform.position) * 50f;
				((Component)val).gameObject.AddComponent<SineScaleOut>().Delay = 2f;
			}
			((MonoBehaviour)this).Invoke("DestroyMelon", 4.5f);
		}
		if (gunIndex != 0)
		{
			return;
		}
		((Component)other.transform).GetComponent<Enemy>()?.Damage(2f, 5f, 3f);
		Collider[] array = Physics.OverlapSphere(((Component)this).transform.position, 0.5f);
		Collider[] array2 = array;
		foreach (Collider val2 in array2)
		{
			Rigidbody component = ((Component)val2).GetComponent<Rigidbody>();
			if ((Object)(object)component != (Object)null && component.useGravity)
			{
				component.AddExplosionForce(150f, ((Component)this).transform.position, 1f);
			}
		}
		Object.Destroy((Object)(object)((Component)this).gameObject);
	}

	private void DestroyMelon()
	{
		Object.Destroy((Object)(object)exploded);
		Object.Destroy((Object)(object)((Component)this).gameObject);
	}
}
