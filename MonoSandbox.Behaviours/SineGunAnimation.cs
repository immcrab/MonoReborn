using System;
using GorillaExtensions;
using UnityEngine;

namespace MonoSandbox.Behaviours;

public class SineGunAnimation : MonoBehaviour
{
	public float Efficiency = 1.2f;

	public float Speed = 12f;

	public bool UseX;

	private bool _playing;

	private Vector3 _origin;

	private float _time;

	private float _scale;

	public void Start()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		Quaternion localRotation = ((Component)this).transform.localRotation;
		_origin = localRotation.eulerAngles;
	}

	public void Play()
	{
		_playing = true;
		_time = 0f;
	}

	public void Update()
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		if (_playing)
		{
			_time += Time.deltaTime * Speed / 1.1f;
			_scale = Mathf.Sin(_time);
			((Component)this).transform.localEulerAngles = (UseX ? GTExt.WithX(_origin, _origin.x - Speed * Mathf.Abs(1f - _scale)) : GTExt.WithZ(_origin, _origin.z - Speed * Mathf.Abs(1f - _scale)));
			if (_time >= MathF.PI / 2f)
			{
				((Component)this).transform.localEulerAngles = _origin;
				_playing = false;
			}
		}
	}
}
