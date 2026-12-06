using GorillaLocomotion;
using UnityEngine;

public class Airstrike : MonoBehaviour
{
	public Vector3 StrikeLocation;

	public GameObject ExplosionOBJ;

	private bool canExplode = true;

	public static float speed = 20f;

	public void Update()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		float num = speed * Time.deltaTime;
		Transform transform = ((Component)this).transform;
		Vector3 position = (((Component)this).transform.position = Vector3.MoveTowards(((Component)this).transform.position, StrikeLocation, num));
		transform.position = position;
		if (Vector3.Distance(((Component)this).transform.position, StrikeLocation) < 0.5f && canExplode)
		{
			Explode();
			canExplode = false;
		}
	}

	public void Explode()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected Obj, but got Unknown
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		((Component)this).gameObject.GetComponent<AudioSource>().minDistance = 15f;
		((Component)this).gameObject.GetComponent<AudioSource>().Play();
		((Component)this).gameObject.GetComponent<Renderer>().enabled = false;
		foreach (Transform item in ((Component)this).transform)
		{
			Transform val = item;
			Object.Destroy((Object)(object)((Component)val).gameObject);
		}
		GameObject val2 = Object.Instantiate<GameObject>(ExplosionOBJ);
		val2.transform.SetParent(((Component)this).transform);
		val2.transform.localPosition = Vector3.zero;
		val2.transform.localScale = Vector3.one * 0.3f;
		Collider[] array = Physics.OverlapSphere(((Component)this).transform.position, 10f);
		Collider[] array2 = array;
		foreach (Collider val3 in array2)
		{
			((Component)val3).GetComponent<BombDetonate>()?.Explode();
			((Component)val3).GetComponent<MineDetonate>()?.Explode();
			((Component)val3).GetComponent<Explode>()?.ExplodeObject();
			Rigidbody component = ((Component)val3).GetComponent<Rigidbody>();
			if ((Object)(object)component != (Object)null && component.useGravity)
			{
				component.AddExplosionForce(14400f, ((Component)this).transform.position, 80f, 0.5f, (ForceMode)0);
			}
		}
		Rigidbody component2 = ((Component)GTPlayer.Instance).GetComponent<Rigidbody>();
		component2.AddExplosionForce(14400f * Mathf.Sqrt(component2.mass), ((Component)this).transform.position, 80f, 0.5f, (ForceMode)0);
		((MonoBehaviour)this).Invoke("Finish", 2f);
	}

	private void Finish()
	{
		Object.Destroy((Object)(object)((Component)this).gameObject);
	}
}
