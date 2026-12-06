using MonoSandbox;
using GorillaLocomotion;
using UnityEngine;

public class BombDetonate : MonoBehaviour
{
	private bool secButtonDown;

	private bool primaryDown;

	private bool canExplode = true;

	public bool useDefault = true;

	public float multiplier = 4f;

	public float Radius = 10f;

	public GameObject ExplosionOBJ;

	private void Update()
	{
		secButtonDown = Inputs.RightSecondary;
		primaryDown = Inputs.RightPrimary;
		if (secButtonDown && canExplode)
		{
			Explode();
		}
	}

	public void Explode()
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		if (!canExplode)
		{
			return;
		}
		canExplode = false;
		((Component)this).gameObject.GetComponent<AudioSource>().Play();
		((Component)this).gameObject.GetComponent<Renderer>().enabled = false;
		((Collider)((Component)this).gameObject.GetComponent<BoxCollider>()).enabled = false;
		GameObject val = Object.Instantiate<GameObject>(ExplosionOBJ);
		val.transform.SetParent(((Component)this).transform);
		val.transform.localPosition = Vector3.zero;
		val.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);
		Collider[] array = Physics.OverlapSphere(((Component)this).transform.position, Radius);
		Collider[] array2 = array;
		foreach (Collider val2 in array2)
		{
			Rigidbody component = ((Component)val2).GetComponent<Rigidbody>();
			if (component != null)
			{
				component.AddExplosionForce(1500f * multiplier, ((Component)this).transform.position, 8f);
			}
		}
		Collider[] array3 = Physics.OverlapSphere(((Component)this).transform.position, Radius);
		Collider[] array4 = array3;
		foreach (Collider val3 in array4)
		{
			((Component)val3).GetComponent<BombDetonate>()?.Explode();
			((Component)val3).GetComponent<MineDetonate>()?.Explode();
			((Component)val3).GetComponent<Explode>()?.ExplodeObject();
		}
		Rigidbody component2 = ((Component)GTPlayer.Instance).GetComponent<Rigidbody>();
		component2.AddExplosionForce(1500f * multiplier * Mathf.Sqrt(component2.mass), ((Component)this).transform.position, 5f + 0.75f * multiplier);
		((MonoBehaviour)this).Invoke("Delete", 3f);
	}

	private void Delete()
	{
		Object.Destroy((Object)(object)((Component)this).gameObject);
	}
}
