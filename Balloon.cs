using System;
using UnityEngine;

public class Balloon : MonoBehaviour
{
	public float power;

	public float maxSpeed;

	private void Start()
	{
		maxSpeed = Mathf.Clamp(0.2f + power * 0.4f, -5f, 5f);
	}

	private void FixedUpdate()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		Vector3 linearVelocity = ((Component)this).gameObject.GetComponent<Rigidbody>().linearVelocity;
		Vector3 normalized = linearVelocity.normalized;
		normalized *= maxSpeed;
		((Component)this).gameObject.GetComponent<Rigidbody>().linearVelocity = normalized;
		((Component)this).gameObject.GetComponent<Rigidbody>().AddForce(0f, 0f - Physics.gravity.y + (float)Math.Pow(3.0, 4.0) + power, 0f);
	}
}
