using UnityEngine;

public class BoneSphere : MonoBehaviour
{
	[Header("Bones")]
	public GameObject root = null;

	public GameObject x = null;

	public GameObject x2 = null;

	public GameObject y = null;

	public GameObject y2 = null;

	public GameObject z = null;

	public GameObject z2 = null;

	[Header("Spring Joint Settings")]
	[Tooltip("Strength of spring")]
	public float Spring = 800f;

	[Tooltip("Higher the value the faster the spring oscillation stops")]
	public float Damper = 0.2f;

	[Header("Other Settings")]
	public Softbody.ColliderShape Shape = Softbody.ColliderShape.Sphere;

	public float ColliderSize = 0.002f;

	public float RigidbodyMass = 0.5f;

	public bool ViewLines = true;

	private void Start()
	{
		root = ((Component)((Component)this).transform.GetChild(0).GetChild(0)).gameObject;
		x = ((Component)((Component)this).transform.GetChild(0).GetChild(1)).gameObject;
		x2 = ((Component)((Component)this).transform.GetChild(0).GetChild(2)).gameObject;
		y = ((Component)((Component)this).transform.GetChild(0).GetChild(3)).gameObject;
		y2 = ((Component)((Component)this).transform.GetChild(0).GetChild(4)).gameObject;
		z = ((Component)((Component)this).transform.GetChild(0).GetChild(5)).gameObject;
		z2 = ((Component)((Component)this).transform.GetChild(0).GetChild(6)).gameObject;
		Softbody.Init(Shape, ColliderSize, RigidbodyMass, Spring, Damper, (RigidbodyConstraints)112);
		Softbody.AddCollider(ref root, Softbody.ColliderShape.Sphere, 0.005f, 10f);
		Softbody.AddCollider(ref x);
		Softbody.AddCollider(ref x2);
		Softbody.AddCollider(ref y);
		Softbody.AddCollider(ref y2);
		Softbody.AddCollider(ref z);
		Softbody.AddCollider(ref z2);
		Softbody.AddSpring(ref x, ref root);
		Softbody.AddSpring(ref x2, ref root);
		Softbody.AddSpring(ref y, ref root);
		Softbody.AddSpring(ref y2, ref root);
		Softbody.AddSpring(ref z, ref root);
		Softbody.AddSpring(ref z2, ref root);
	}
}
