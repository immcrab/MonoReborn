using UnityEngine;

public class SpringLine : MonoBehaviour
{
	public GameObject pointone;

	public GameObject pointtwo;

	public bool makeLine = false;

	public LineRenderer lineRenderer = null;

	private void Update()
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected Obj, but got Unknown
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)lineRenderer == (Object)null && makeLine)
		{
			lineRenderer = pointone.gameObject.AddComponent<LineRenderer>();
			((Renderer)lineRenderer).material = new Material(Shader.Find("Sprites/Default"));
			lineRenderer.startColor = Color.grey;
			lineRenderer.endColor = Color.grey;
			lineRenderer.startWidth = 0.02f;
			lineRenderer.endWidth = 0.02f;
			lineRenderer.positionCount = 1;
			lineRenderer.SetPosition(0, pointone.transform.position);
		}
		else if (makeLine)
		{
			lineRenderer.SetPosition(0, pointone.transform.position);
			if ((Object)(object)pointtwo != (Object)null)
			{
				if (lineRenderer.positionCount == 1)
				{
					lineRenderer.positionCount = 2;
				}
				lineRenderer.SetPosition(1, pointtwo.transform.position);
			}
		}
		lineRenderer.SetPosition(0, pointone.transform.position);
		lineRenderer.SetPosition(1, pointtwo.transform.position);
	}
}
