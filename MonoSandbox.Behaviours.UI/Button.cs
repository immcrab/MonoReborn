using System;
using GorillaExtensions;
using UnityEngine;

namespace MonoSandbox.Behaviours.UI;

public class Button : MonoBehaviour
{
	public SandboxMenu _list;

	public GameObject _text;

	public int _buttonIndex;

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
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		_active = (_list._currentPage == 0 && _list.objectButtons[_buttonIndex]) || (_list._currentPage == 1 && _list.weaponButtons[_buttonIndex]) || (_list._currentPage == 2 && _list.toolButtons[_buttonIndex]) || (_list._currentPage == 3 && _list.utilButtons[_buttonIndex]) || (_list._currentPage == 4 && _list.funButtons[_buttonIndex]);
		((Component)this).gameObject.GetComponent<Renderer>().material.color = (Color32)(_active ? new Color32((byte)71, (byte)121, (byte)196, byte.MaxValue) : new Color32((byte)215, (byte)225, (byte)239, byte.MaxValue));
		_btnScale = ((Component)this).transform.localScale;
		_txtScale = _text.transform.localScale;
	}

	public void Update()
	{
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		bool flag = (_list._currentPage == 0 && _list.objectButtons[_buttonIndex]) || (_list._currentPage == 1 && _list.weaponButtons[_buttonIndex]) || (_list._currentPage == 2 && _list.toolButtons[_buttonIndex]) || (_list._currentPage == 3 && _list.utilButtons[_buttonIndex]) || (_list._currentPage == 4 && _list.funButtons[_buttonIndex]);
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
		if (((Component)other).TryGetComponent<GorillaTriggerColliderHandIndicator>(out val) && !val.isLeftHand && Time.time > _lastTime + 0.25f)
		{
			_lastTime = Time.time;
			GorillaTagger.Instance.StartVibration(val.isLeftHand, GorillaTagger.Instance.tapHapticStrength / 2f, GorillaTagger.Instance.tapHapticDuration);
			bool[] array = _list.GetArray();
			_list.Clear();
			_list.PlayAudio(item: true);
			if (!array[_buttonIndex])
			{
				array = _list.GetArray();
				array[_buttonIndex] = true;
				_list.SetArray(array);
			}
		}
	}
}
