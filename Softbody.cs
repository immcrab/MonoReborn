using UnityEngine;

public static class Softbody
{
	public enum ColliderShape
	{
		Box,
		Sphere
	}

	public static ColliderShape Shape;

	public static float ColliderSize;

	public static float RigidbodyMass;

	public static float Spring;

	public static float Damper;

	public static RigidbodyConstraints Constraints;

	public static void Init(ColliderShape shape, float collidersize, float rigidbodymass, float spring, float damper, RigidbodyConstraints constraints)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Shape = shape;
		ColliderSize = collidersize;
		RigidbodyMass = rigidbodymass;
		Spring = spring;
		Damper = damper;
		Constraints = constraints;
	}

	public static Rigidbody AddCollider(ref GameObject go)
	{
		return AddCollider(ref go, Shape, ColliderSize, RigidbodyMass);
	}

	public static SpringJoint AddSpring(ref GameObject go1, ref GameObject go2)
	{
		return AddSpring(ref go1, ref go2, Spring, Damper);
	}

	public static Rigidbody AddCollider(ref GameObject go, ColliderShape shape, float size, float mass)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		switch (shape)
		{
		case ColliderShape.Box:
		{
			BoxCollider val2 = go.AddComponent<BoxCollider>();
			val2.size = new Vector3(size, size, size);
			break;
		}
		case ColliderShape.Sphere:
		{
			SphereCollider val = go.AddComponent<SphereCollider>();
			val.radius = size;
			break;
		}
		}
		Rigidbody val3 = go.AddComponent<Rigidbody>();
		val3.mass = mass;
		val3.linearDamping = 0f;
		val3.angularDamping = 10f;
		val3.constraints = Constraints;
		return val3;
	}

	public static SpringJoint AddSpring(ref GameObject go1, ref GameObject go2, float spring, float damper)
	{
		SpringJoint val = go1.AddComponent<SpringJoint>();
		((Joint)val).connectedBody = go2.GetComponent<Rigidbody>();
		val.spring = spring;
		val.damper = damper;
		return val;
	}
}
