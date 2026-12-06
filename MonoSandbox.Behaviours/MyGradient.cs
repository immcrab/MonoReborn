using System.Collections.Generic;
using UnityEngine;

namespace MonoSandbox.Behaviours;

public class MyGradient
{
	private readonly List<MyGradientKey> _keys;

	public int Count => _keys.Count;

	public MyGradientKey this[int index]
	{
		get
		{
			return _keys[index];
		}
		set
		{
			_keys[index] = value;
			sortKeys();
		}
	}

	public MyGradient()
	{
		_keys = new List<MyGradientKey>();
	}

	public void AddKey(float t, Color color)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		AddKey(new MyGradientKey(t, color));
	}

	public void AddKey(MyGradientKey key)
	{
		_keys.Add(key);
		sortKeys();
	}

	public void InsertKey(int index, float t, Color color)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		InsertKey(index, new MyGradientKey(t, color));
	}

	public void InsertKey(int index, MyGradientKey key)
	{
		_keys.Insert(index, key);
		sortKeys();
	}

	public void RemoveKey(int index)
	{
		_keys.RemoveAt(index);
		sortKeys();
	}

	public void RemoveInRange(float min, float max)
	{
		for (int num = _keys.Count - 1; num >= 0; num--)
		{
			if (_keys[num].t >= min && _keys[num].t <= max)
			{
				_keys.RemoveAt(num);
			}
		}
		sortKeys();
	}

	public void Clear()
	{
		_keys.Clear();
	}

	private void sortKeys()
	{
		_keys.Sort((MyGradientKey a, MyGradientKey b) => a.t.CompareTo(b.t));
	}

	private (int l, int r) getNeighborKeys(float t)
	{
		int num = Count - 1;
		for (int i = 0; i <= num; i++)
		{
			if (_keys[i].t >= t)
			{
				if (i == 0)
				{
					return (l: -1, r: i);
				}
				return (l: i - 1, r: i);
			}
		}
		return (l: num, r: -1);
	}

	public Color Evaluate(float t)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		if (Count == 0)
		{
			return new Color(0f, 0f, 0f, 0f);
		}
		var (num, num2) = getNeighborKeys(t);
		if (num < 0)
		{
			return _keys[num2].Color;
		}
		if (num2 < 0)
		{
			return _keys[num].Color;
		}
		return Color.Lerp(_keys[num].Color, _keys[num2].Color, Mathf.InverseLerp(_keys[num].t, _keys[num2].t, t));
	}
}
