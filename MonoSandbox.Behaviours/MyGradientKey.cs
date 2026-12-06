using System.Runtime.CompilerServices;
using UnityEngine;

namespace MonoSandbox.Behaviours;

public struct MyGradientKey
{
	public float t { get; set; }

	public Color Color
	{
		[CompilerGenerated]
		readonly get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public MyGradientKey(float t, Color color)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		this.t = t;
		Color = color;
	}
}
