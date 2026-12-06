using GorillaLocomotion;
using UnityEngine;

public class Explode : MonoBehaviour
{
	public GameObject Explosion;

	public float Multiplier;

	private bool Exploding = true;

	public void ExplodeObject()
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		if (!Exploding)
		{
			return;
		}
		Exploding = false;
		((Component)this).gameObject.GetComponent<AudioSource>().Play();
		((Component)this).gameObject.GetComponent<Renderer>().enabled = false;
		((Collider)((Component)this).gameObject.GetComponent<BoxCollider>()).enabled = false;
		GameObject val = Object.Instantiate<GameObject>(Explosion);
		val.transform.SetParent(((Component)this).transform);
		val.transform.localPosition = Vector3.zero;
		val.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);
		Collider[] array = Physics.OverlapSphere(((Component)this).transform.position, 6f);
		Collider[] array2 = array;
		foreach (Collider val2 in array2)
		{
			Rigidbody component = ((Component)val2).GetComponent<Rigidbody>();
			if (component != null)
			{
				component.AddExplosionForce(1500f * Multiplier, ((Component)this).transform.position, 8f);
			}
			((Component)val2).GetComponent<BombDetonate>()?.Explode();
			((Component)val2).GetComponent<MineDetonate>()?.Explode();
			((Component)val2).GetComponent<Explode>()?.ExplodeObject();
		}
		Rigidbody component2 = ((Component)GTPlayer.Instance).GetComponent<Rigidbody>();
		component2.AddExplosionForce(2500f * Multiplier * Mathf.Sqrt(component2.mass), ((Component)this).transform.position, 5f + 0.75f * Multiplier);
		((MonoBehaviour)this).Invoke("Destroy", 3f);
	}

	private void Delete()
	{
		Object.Destroy((Object)(object)((Component)this).gameObject);
	}
}
