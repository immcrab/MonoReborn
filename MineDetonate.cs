using System.Threading.Tasks;
using GorillaLocomotion;
using UnityEngine;

public class MineDetonate : MonoBehaviour
{
	public float Multiplier = 4f;

	public float Radius = 10f;

	public GameObject Explosion;

	private bool _canExplode = true;

	public void OnCollisionEnter(Collision collision)
	{
		if ((Object)(object)collision.collider != (Object)null && (Object)(object)collision.collider.attachedRigidbody != (Object)null)
		{
			Explode();
		}
	}

	public async void Explode()
	{
		if (!_canExplode)
		{
			return;
		}
		_canExplode = false;
		((Component)((Component)this).transform.GetChild(0)).GetComponent<AudioSource>().Play();
		await Task.Delay(Mathf.RoundToInt(((Component)((Component)this).transform.GetChild(0)).GetComponent<AudioSource>().clip.length * 750f));
		((Component)this).gameObject.GetComponent<AudioSource>().Play();
		((Component)this).gameObject.GetComponent<Renderer>().enabled = false;
		((Collider)((Component)this).gameObject.GetComponent<BoxCollider>()).enabled = false;
		GameObject ExplodeOBJ = Object.Instantiate<GameObject>(Explosion);
		ExplodeOBJ.transform.SetParent(((Component)this).transform);
		ExplodeOBJ.transform.localPosition = Vector3.zero;
		ExplodeOBJ.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);
		Collider[] colliders = Physics.OverlapSphere(((Component)this).transform.position, Radius);
		Collider[] array = colliders;
		foreach (Collider nearyby in array)
		{
			Rigidbody rig = ((Component)nearyby).GetComponent<Rigidbody>();
			if (rig != null)
			{
				rig.AddExplosionForce(2500f * Multiplier, ((Component)this).transform.position, 8f);
			}
		}
		Collider[] bombs = Physics.OverlapSphere(((Component)this).transform.position, Radius);
		Collider[] array2 = bombs;
		foreach (Collider nearyby2 in array2)
		{
			((Component)nearyby2).GetComponent<BombDetonate>()?.Explode();
			((Component)nearyby2).GetComponent<MineDetonate>()?.Explode();
			((Component)nearyby2).GetComponent<Explode>()?.ExplodeObject();
		}
		Rigidbody PlayerRigidbody = ((Component)GTPlayer.Instance).GetComponent<Rigidbody>();
		PlayerRigidbody.AddExplosionForce(2500f * Multiplier * Mathf.Sqrt(PlayerRigidbody.mass), ((Component)this).transform.position, 5f + 0.75f * Multiplier);
		Object.Destroy((Object)(object)((Component)this).gameObject, 3f);
	}
}
