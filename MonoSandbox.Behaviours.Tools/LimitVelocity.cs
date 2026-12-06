using UnityEngine;

namespace MonoSandbox.Behaviours.Tools;

public class LimitVelocity : MonoBehaviour
{
	public float maxSpeed = 3f;

	private Rigidbody rb = null;

	private void Start()
	{
		rb = ((Component)this).GetComponent<Rigidbody>();
	}

	private void FixedUpdate()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)rb == (Object)null)
		{
			rb = ((Component)this).GetComponent<Rigidbody>();
		}
		((Component)this).gameObject.GetComponent<Rigidbody>().linearVelocity = Vector3.ClampMagnitude(rb.linearVelocity, maxSpeed);
	}
}
