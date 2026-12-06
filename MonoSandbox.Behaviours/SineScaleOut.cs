using System;
using UnityEngine;

namespace MonoSandbox.Behaviours;

public class SineScaleOut : MonoBehaviour
{
	public float Delay = 0f;

	public float Speed = 6f;

	private bool _playing;

	private Vector3 _origin;

	private float _time;

	private float _scale;

	public void Start()
	{
		if (Delay > 0f)
		{
			((MonoBehaviour)this).Invoke("Play", Delay);
		}
		else
		{
			Play();
		}
	}

	public void Play()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		_playing = true;
		_time = -MathF.PI / 2f;
		_origin = ((Component)this).transform.localScale;
	}

	public void Update()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (_playing)
		{
			_time += Time.deltaTime * Speed;
			_scale = Mathf.Sin(_time);
			((Component)this).transform.localScale = _origin * Mathf.Abs(_scale);
			if (_time >= 0f)
			{
				Object.Destroy((Object)(object)((Component)this).gameObject);
			}
		}
	}
}
