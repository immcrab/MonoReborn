using GorillaLocomotion;
using UnityEngine;

namespace MonoSandbox.Behaviours;

public class Enemy : MonoBehaviour
{
	public float Health = 20f;

	public float Defence = 2f;

	private bool _isAttacking;

	public void Update()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		((Component)this).transform.LookAt(((Component)GorillaTagger.Instance.headCollider).transform.position);
		if (Vector3.Distance(((Component)this).transform.position, ((Component)GorillaTagger.Instance.headCollider).transform.position) > 1.5f)
		{
			((Component)this).transform.position = Vector3.MoveTowards(((Component)this).transform.position, ((Component)GorillaTagger.Instance.headCollider).transform.position, 4f * Time.deltaTime);
			_isAttacking = false;
		}
		else if (!_isAttacking)
		{
			_isAttacking = true;
			((Component)this).GetComponent<AudioSource>().Play();
			Rigidbody component = ((Component)GTPlayer.Instance).GetComponent<Rigidbody>();
			component.AddExplosionForce(9000f * Mathf.Sqrt(component.mass), ((Component)this).transform.position, 12.3f);
		}
		if (Health <= 0f)
		{
			Object.Destroy((Object)(object)((Component)this).gameObject);
		}
	}

	public void Damage(float damage, float criticalChance, float criticalMultiplier)
	{
		if ((float)Random.Range(1, 100) < criticalChance)
		{
			Health = Mathf.Clamp(Health - (damage * criticalMultiplier + (float)Random.Range(-2, 2)) / Defence, 0f, float.PositiveInfinity);
		}
		else
		{
			Health = Mathf.Clamp(Health - (damage + (float)Random.Range(-4, 4)) / Defence, 0f, float.PositiveInfinity);
		}
	}
}
