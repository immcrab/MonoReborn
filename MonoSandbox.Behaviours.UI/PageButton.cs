using System;
using GorillaExtensions;
using UnityEngine;

namespace MonoSandbox.Behaviours.UI;

public class PageButton : MonoBehaviour
{
	public SandboxMenu _list;

	public GameObject _text;

	public int _pageIndex;

	private Vector3 _btnScale;

	private Vector3 _txtScale;

	private Color _flipColour;

	private bool _flipping;

	private bool _active;

	private float _scale = 1f;

	private float _sine;

	private float _time;

	private float _lastTime;

	public void Start()
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		_active = _list._currentPage == _pageIndex;
		((Component)this).gameObject.GetComponent<Renderer>().material.color = (Color32)(_active ? new Color32((byte)71, (byte)121, (byte)196, byte.MaxValue) : new Color32((byte)215, (byte)225, (byte)239, byte.MaxValue));
		_btnScale = ((Component)this).transform.localScale;
		_txtScale = _text.transform.localScale;
	}

	public void Update()
	{
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		bool flag = _list._currentPage == _pageIndex;
		if (_active != flag)
		{
			_active = flag;
			_flipping = true;
			_time = -MathF.PI / 2f;
			_flipColour = (Color32)(flag ? new Color32((byte)71, (byte)121, (byte)196, byte.MaxValue) : new Color32((byte)215, (byte)225, (byte)239, byte.MaxValue));
		}
		if (_flipping)
		{
			_time += Time.deltaTime * 18f;
			_sine = Mathf.Sin(_time);
			_scale = Mathf.Abs(_sine);
			if (_time > 0f)
			{
				((Component)this).gameObject.GetComponent<Renderer>().material.color = _flipColour;
			}
			if (_time >= MathF.PI / 2f)
			{
				_scale = 1f;
				_flipping = false;
			}
		}
		((Component)this).transform.localScale = GTExt.WithY(_btnScale, _btnScale.y * _scale);
		_text.transform.localScale = GTExt.WithY(_txtScale, _txtScale.y * _scale);
	}

	public void OnTriggerEnter(Collider other)
	{
		GorillaTriggerColliderHandIndicator val = default;
		if (((Component)other).TryGetComponent<GorillaTriggerColliderHandIndicator>(out val) && !val.isLeftHand && Time.time > _lastTime + 0.4f)
		{
			_lastTime = Time.time;
			GorillaTagger.Instance.StartVibration(val.isLeftHand, GorillaTagger.Instance.tapHapticStrength / 2f, GorillaTagger.Instance.tapHapticDuration);
			if (_list._currentPage != _pageIndex)
			{
				_list._currentPage = _pageIndex;
				_list.Clear();
				_list.PlayAudio(item: false);
			}
		}
	}
}
