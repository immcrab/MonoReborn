using MonoSandbox;
using MonoSandbox.Behaviours;
using UnityEngine;

public class ThrusterControls : MonoBehaviour
{
	public Rigidbody rb;

	public GameObject particle;

	private float gripDown;

	public float multiplier = 4f;

	private void Start()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		particle.transform.SetParent(((Component)this).transform, false);
		particle.transform.localEulerAngles = new Vector3(180f, 0f, 0f);
		particle.transform.localPosition = new Vector3(0f, 0f, -0.014f);
		particle.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
	}

	private void Update()
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		gripDown = Inputs.RightGrip;
		if (gripDown > 0.3f)
		{
			if (!particle.GetComponent<AudioSource>().isPlaying)
			{
				particle.GetComponent<ParticleSystem>().Play(true);
				particle.GetComponent<AudioSource>().Play();
			}
			HapticManager.Haptic(HapticManager.HapticType.Constant);
			rb.AddForceAtPosition(((Component)this).transform.forward * 10f * multiplier, ((Component)this).transform.position);
		}
		else if (particle.GetComponent<ParticleSystem>().isPlaying)
		{
			particle.GetComponent<ParticleSystem>().Stop(true);
			particle.GetComponent<AudioSource>().Stop();
		}
	}
}
