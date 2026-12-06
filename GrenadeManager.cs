using System;
using System.Collections;
using GorillaLocomotion;
using MonoSandbox;
using UnityEngine;

public class GrenadeManager : MonoBehaviour
{
	public enum GrenadeState
	{
		Idle,
		Activated,
		Cooldown
	}

	public bool editMode;

	public GameObject Grenade;

	public GameObject Holdable;

	public GameObject Explode;

	public GameObject Ring;

	public GameObject Folder;

	private GrenadeState state;

	private IEnumerator routine;

	private GorillaVelocityEstimator _velEstimator;

	private float grip;

	public void Start()
	{
		Folder = ((Component)this).gameObject;
	}

	public void Update()
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		if (editMode && (Object)(object)Holdable == (Object)null)
		{
			Holdable = Object.Instantiate<GameObject>(Grenade);
			Holdable.transform.localPosition = new Vector3(-0.028f, 0.0138f, 0.0027f);
			Holdable.transform.localScale = new Vector3(-1f, 1f, 1f) * 1.1f;
			Holdable.transform.eulerAngles = new Vector3(152.336f, 84.623f, -101.461f);
			Holdable.transform.SetParent(RefCache.RHand.transform, false);
			Ring = ((Component)Holdable.transform.GetChild(0)).gameObject;
			_velEstimator = Holdable.AddComponent<GorillaVelocityEstimator>();
		}
		else if (!editMode && (Object)(object)Holdable != (Object)null)
		{
			Object.Destroy((Object)(object)Holdable);
			state = GrenadeState.Idle;
			if (routine != null)
			{
				((MonoBehaviour)this).StopCoroutine(routine);
				((IDisposable)routine).Dispose();
				routine = null;
			}
		}
		if (editMode)
		{
			grip = Inputs.RightGrip;
			if (state == GrenadeState.Idle && grip > 0.66f)
			{
				state = GrenadeState.Activated;
				Ring.transform.SetParent((Transform)null, true);
				Ring.GetComponent<AudioSource>().Play();
				Rigidbody val = Ring.AddComponent<Rigidbody>();
				val.collisionDetectionMode = (CollisionDetectionMode)2;
				val.interpolation = (RigidbodyInterpolation)1;
				val.linearVelocity = _velEstimator.linearVelocity + ((Collider)GTPlayer.Instance.bodyCollider).attachedRigidbody.linearVelocity;
				routine = Explosion();
				((MonoBehaviour)this).StartCoroutine(routine);
			}
			else if (state == GrenadeState.Activated && grip < 0.3f)
			{
				Holdable.transform.SetParent((Transform)null, true);
				Rigidbody val2 = Holdable.AddComponent<Rigidbody>();
				val2.collisionDetectionMode = (CollisionDetectionMode)2;
				val2.interpolation = (RigidbodyInterpolation)1;
				val2.linearVelocity = _velEstimator.linearVelocity * 1.6f;
				val2.angularVelocity = _velEstimator.angularVelocity;
			}
		}
	}

	public void OnDisable()
	{
		if (routine != null)
		{
			((MonoBehaviour)this).StopCoroutine(routine);
		}
	}

	public IEnumerator Explosion()
	{
		yield return (object)new WaitForSeconds(5f);
		state = GrenadeState.Cooldown;
		Holdable.GetComponent<AudioSource>().Play();
		Holdable.GetComponent<Renderer>().enabled = false;
		GameObject ExplodeOBJ = Object.Instantiate<GameObject>(Explode);
		ExplodeOBJ.transform.SetParent(((Component)this).transform);
		ExplodeOBJ.transform.localPosition = Holdable.transform.position;
		ExplodeOBJ.transform.localScale = new Vector3(0.12f, 0.12f, 0.12f);
		Collider[] colliders = Physics.OverlapSphere(Holdable.transform.position, 10f);
		Collider[] array = colliders;
		foreach (Collider nearyby in array)
		{
			Rigidbody rig = ((Component)nearyby).GetComponent<Rigidbody>();
			if (rig != null)
			{
				rig.AddExplosionForce(7500f, Holdable.transform.position, 8f);
			}
			((Component)nearyby).GetComponent<BombDetonate>()?.Explode();
			((Component)nearyby).GetComponent<MineDetonate>()?.Explode();
			((Component)nearyby).GetComponent<Explode>()?.ExplodeObject();
		}
		Rigidbody PlayerRigidbody = ((Component)GTPlayer.Instance).GetComponent<Rigidbody>();
		PlayerRigidbody.AddExplosionForce(12500f * Mathf.Sqrt(PlayerRigidbody.mass), Holdable.transform.position, 8.75f);
		yield return (object)new WaitForSeconds(3f);
		state = GrenadeState.Idle;
		Object.Destroy((Object)(object)Holdable);
		Holdable = null;
	}
}
