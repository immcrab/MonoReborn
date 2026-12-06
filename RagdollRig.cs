using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Rebuilds a ragdoll's physics on an original model. The prefab's own bodies, joints and colliders are removed
/// and replaced with fresh bodies that live outside the skeleton; each frame the skeleton's bones copy their poses.
/// Keeping the bodies out of the bone hierarchy means nothing that touches the bones can pin the torso in place.
/// </summary>
public class RagdollRig : MonoBehaviour
{
	private Transform[] _bones;

	private Transform[] _bodies;

	public static GameObject Build(GameObject model, Transform container)
	{
		var root = new GameObject(model.name);
		root.transform.SetParent(container, false);
		model.transform.SetParent(root.transform, true);

		Rigidbody[] sources = model.GetComponentsInChildren<Rigidbody>(true);
		var bodyFor = new Dictionary<Rigidbody, Rigidbody>();
		var bones = new Transform[sources.Length];
		var bodies = new Transform[sources.Length];

		// One new body per original body, posed and scaled like its bone so the copied colliders keep their shape.
		for (int i = 0; i < sources.Length; i++)
		{
			Rigidbody source = sources[i];
			Transform bone = source.transform;
			var proxy = new GameObject(bone.name) { layer = 8 };
			proxy.transform.SetParent(root.transform, false);
			proxy.transform.SetPositionAndRotation(bone.position, bone.rotation);
			proxy.transform.localScale = bone.lossyScale;
			foreach (Collider collider in bone.GetComponents<Collider>())
				CopyCollider(collider, proxy);

			Rigidbody body = proxy.AddComponent<Rigidbody>();
			body.mass = source.mass;
			body.linearDamping = source.linearDamping;
			body.angularDamping = source.angularDamping;
			body.interpolation = RigidbodyInterpolation.Interpolate;
			body.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;

			bodyFor[source] = body;
			bones[i] = bone;
			bodies[i] = proxy.transform;
		}

		// Recreate the original joints between the new bodies, with the original axes and limits.
		foreach (Rigidbody source in sources)
		{
			CharacterJoint original = source.GetComponent<CharacterJoint>();
			if (original == null || original.connectedBody == null || !bodyFor.TryGetValue(original.connectedBody, out Rigidbody parent))
				continue;
			CharacterJoint joint = bodyFor[source].gameObject.AddComponent<CharacterJoint>();
			joint.connectedBody = parent;
			joint.anchor = original.anchor;
			joint.axis = original.axis;
			joint.swingAxis = original.swingAxis;
			joint.autoConfigureConnectedAnchor = true;
			joint.twistLimitSpring = original.twistLimitSpring;
			joint.lowTwistLimit = original.lowTwistLimit;
			joint.highTwistLimit = original.highTwistLimit;
			joint.swingLimitSpring = original.swingLimitSpring;
			joint.swing1Limit = original.swing1Limit;
			joint.swing2Limit = original.swing2Limit;
			joint.enablePreprocessing = false;
			joint.enableProjection = true;
		}

		// Strip the prefab's physics so only the new bodies simulate.
		foreach (Joint joint in model.GetComponentsInChildren<Joint>(true))
			DestroyImmediate(joint);
		foreach (Rigidbody body in model.GetComponentsInChildren<Rigidbody>(true))
			DestroyImmediate(body);
		foreach (Collider collider in model.GetComponentsInChildren<Collider>(true))
			DestroyImmediate(collider);

		// Skin relative to the model's own (never moving) transform instead of the torso bone. In VR the mesh drawn
		// relative to a moving root bone kept the torso where it spawned while the limbs fell away.
		foreach (SkinnedMeshRenderer skin in model.GetComponentsInChildren<SkinnedMeshRenderer>(true))
		{
			skin.rootBone = skin.transform;
			skin.updateWhenOffscreen = true;
		}

		// A small random tumble so the ragdoll never lands balanced on its feet; at headset physics rates the
		// joints are stiff enough to hold a standing pose for a while before toppling.
		if (sources.Length > 0)
		{
			Rigidbody torso = bodyFor[sources[0]];
			Vector2 tilt = Random.insideUnitCircle.normalized * 4f;
			torso.angularVelocity = new Vector3(tilt.x, 0f, tilt.y);
		}

		RagdollRig rig = root.AddComponent<RagdollRig>();
		rig._bones = bones;
		rig._bodies = bodies;
		return root;
	}

	private static void CopyCollider(Collider source, GameObject target)
	{
		switch (source)
		{
			case BoxCollider box:
			{
				BoxCollider copy = target.AddComponent<BoxCollider>();
				copy.center = box.center;
				copy.size = box.size;
				break;
			}
			case SphereCollider sphere:
			{
				SphereCollider copy = target.AddComponent<SphereCollider>();
				copy.center = sphere.center;
				copy.radius = sphere.radius;
				break;
			}
			case CapsuleCollider capsule:
			{
				CapsuleCollider copy = target.AddComponent<CapsuleCollider>();
				copy.center = capsule.center;
				copy.radius = capsule.radius;
				copy.height = capsule.height;
				copy.direction = capsule.direction;
				break;
			}
		}
	}

	private void LateUpdate()
	{
		// Bones are in hierarchy order, so parents are posed before their children.
		for (int i = 0; i < _bones.Length; i++)
		{
			if (_bones[i] != null && _bodies[i] != null)
				_bones[i].SetPositionAndRotation(_bodies[i].position, _bodies[i].rotation);
		}
	}
}
