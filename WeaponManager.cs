using GorillaLocomotion;
using MonoSandbox;
using MonoSandbox.Behaviours;
using UnityEngine;

public class WeaponManager : MonoBehaviour
{
	public float weaponForce = 4f;

	private float trigger;

	private float lastShot;

	private readonly float weaponMult = 2f;

	private bool canFire = true;

	public bool rightHanded = true;

	public bool editMode;

	public bool primary;

	public bool secondary;

	public int currentWeapon = 0;

	private int holdingWeapon = 100;

	private MyGradient colourGradient;

	private float colourTimestamp;

	public GameObject MelonCannonModel;

	public GameObject MelonModel;

	public GameObject MelonExplodeModel;

	public GameObject RevolverModel;

	public GameObject ShotgunModel;

	public GameObject SniperModel;

	public GameObject LaserGunModel;

	public GameObject ToolGunModel;

	public GameObject BananaGunModel;

	public GameObject HitPointParticle;

	public GameObject AssultRiffle;

	public GameObject LaserExplode;

	public GameObject HeldWeapon;

	public GameObject rightHand;

	public GameObject leftHand;

	public GameObject muzzleFlash;

	public GameObject laserFX;

	public GameObject itemsFolder = null;

	private void Start()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		colourGradient = new MyGradient();
		colourGradient.AddKey(0f, Color.red);
		colourGradient.AddKey(1f, Color.Lerp(Color.red, Color.yellow, 0.5f));
		colourGradient.AddKey(2f, Color.yellow);
		colourGradient.AddKey(3f, Color.green);
		colourGradient.AddKey(4f, Color.blue);
		colourGradient.AddKey(5f, Color.magenta);
		colourGradient.AddKey(6f, Color.white);
		colourGradient.AddKey(7f, Color.black);
	}

	private void Update()
	{
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_0583: Unknown result type (might be due to invalid IL or missing references)
		//IL_0588: Unknown result type (might be due to invalid IL or missing references)
		//IL_0593: Unknown result type (might be due to invalid IL or missing references)
		//IL_059d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0601: Unknown result type (might be due to invalid IL or missing references)
		//IL_0617: Unknown result type (might be due to invalid IL or missing references)
		//IL_0628: Unknown result type (might be due to invalid IL or missing references)
		//IL_064e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0662: Unknown result type (might be due to invalid IL or missing references)
		//IL_0683: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Unknown result type (might be due to invalid IL or missing references)
		//IL_033a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0360: Unknown result type (might be due to invalid IL or missing references)
		//IL_0374: Unknown result type (might be due to invalid IL or missing references)
		//IL_0395: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0981: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_09cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_074a: Unknown result type (might be due to invalid IL or missing references)
		//IL_074f: Unknown result type (might be due to invalid IL or missing references)
		//IL_075a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0764: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_07de: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0815: Unknown result type (might be due to invalid IL or missing references)
		//IL_0829: Unknown result type (might be due to invalid IL or missing references)
		//IL_084a: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0484: Unknown result type (might be due to invalid IL or missing references)
		//IL_049a: Unknown result type (might be due to invalid IL or missing references)
		//IL_049f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a92: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a97: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ade: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b15: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b29: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_087c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ecc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c59: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c5e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c69: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c73: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ca5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cb6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d15: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d2f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0511: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d8b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f40: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e18: Unknown result type (might be due to invalid IL or missing references)
		trigger = Inputs.RightTrigger;
		primary = Inputs.RightPrimary;
		secondary = Inputs.RightSecondary;
		if ((Object)(object)itemsFolder == (Object)null)
		{
			itemsFolder = ((Component)this).gameObject;
		}
		if ((Object)(object)rightHand == (Object)null || (Object)(object)leftHand == (Object)null)
		{
			rightHand = RefCache.RHand;
			leftHand = RefCache.LHand;
		}
		if (editMode && holdingWeapon != currentWeapon)
		{
			Object.Destroy((Object)(object)HeldWeapon);
			WeaponStuff(currentWeapon);
		}
		if (editMode && trigger > 0.5f)
		{
			if (canFire)
			{
				if (Time.time > lastShot + 0.5f)
				{
					if (holdingWeapon == 0)
					{
						lastShot = Time.time;
						HeldWeapon.GetComponent<AudioSource>().PlayOneShot(HeldWeapon.GetComponent<AudioSource>().clip);
						((Component)HeldWeapon.transform).GetComponentInChildren<ParticleSystem>().Play();
						HeldWeapon.GetComponent<SineGunAnimation>().Play();
						RaycastHit val = default;
						Physics.Raycast(HeldWeapon.transform.GetChild(0).position, HeldWeapon.transform.GetChild(0).forward, out val, 1000f, (int)(GTPlayer.Instance.locomotionEnabledLayers));
						GameObject val2 = Object.Instantiate<GameObject>(HitPointParticle);
						val2.transform.position = val.point;
						val2.transform.forward = val.normal;
						val2.transform.localScale = new Vector3(0.6f, 0.6f, 0.6f);
						Rigidbody component = ((Component)val.transform).GetComponent<Rigidbody>();
						if (component != null)
						{
							component.AddExplosionForce(600f * weaponForce * weaponMult, val.point, 3f);
						}
						((Component)val.transform).GetComponent<BombDetonate>()?.Explode();
						((Component)val.transform).GetComponent<Explode>()?.ExplodeObject();
						Object.Destroy((Object)(object)val2, 3f);
						HapticManager.Haptic(HapticManager.HapticType.Use);
						canFire = false;
					}
					if (holdingWeapon == 5)
					{
						lastShot = Time.time;
						HeldWeapon.GetComponent<AudioSource>().PlayOneShot(HeldWeapon.GetComponent<AudioSource>().clip);
						((Component)HeldWeapon.transform).GetComponentInChildren<ParticleSystem>().Play();
						HeldWeapon.GetComponent<SineGunAnimation>().Play();
						RaycastHit val3 = default;
						Physics.Raycast(HeldWeapon.transform.GetChild(0).position, -HeldWeapon.transform.GetChild(0).up, out val3, 1000f, (int)(GTPlayer.Instance.locomotionEnabledLayers));
						GameObject val4 = Object.Instantiate<GameObject>(HitPointParticle);
						val4.transform.position = val3.point;
						val4.transform.forward = val3.normal;
						val4.transform.localScale = new Vector3(0.6f, 0.6f, 0.6f);
						Rigidbody component2 = ((Component)val3.transform).GetComponent<Rigidbody>();
						if (component2 != null)
						{
							component2.AddExplosionForce(650f * weaponForce * weaponMult, val3.point, 3f);
						}
						((Component)val3.transform).GetComponent<BombDetonate>()?.Explode();
						((Component)val3.transform).GetComponent<Explode>()?.ExplodeObject();
						Object.Destroy((Object)(object)val4, 3f);
						HapticManager.Haptic(HapticManager.HapticType.Use);
						canFire = false;
					}
					if (holdingWeapon == 6)
					{
						lastShot = Time.time;
						HeldWeapon.GetComponent<AudioSource>().PlayOneShot(HeldWeapon.GetComponent<AudioSource>().clip);
						HeldWeapon.GetComponent<SineGunAnimation>().Play();
						RaycastHit val5 = default;
						Physics.Raycast(HeldWeapon.transform.GetChild(6).position, -HeldWeapon.transform.GetChild(6).right, out val5, 1000f, (int)(GTPlayer.Instance.locomotionEnabledLayers));
						if (((Object)val5.transform).name.Contains("MonoObject") && (Object)(object)((Component)val5.transform).GetComponent<Renderer>() != (Object)null)
						{
							((Component)val5.transform).GetComponent<Renderer>().material.color = colourGradient.Evaluate(colourTimestamp);
						}
						HapticManager.Haptic(HapticManager.HapticType.Use);
						canFire = false;
					}
				}
				if (Time.time > lastShot + 0.75f)
				{
					if (holdingWeapon == 7)
					{
						lastShot = Time.time;
						((Component)GTPlayer.Instance).GetComponent<Rigidbody>().AddForce(-HeldWeapon.transform.GetChild(0).forward * weaponForce * 2200f);
						HeldWeapon.GetComponent<AudioSource>().PlayOneShot(HeldWeapon.GetComponent<AudioSource>().clip);
						((Component)HeldWeapon.transform).GetComponentInChildren<ParticleSystem>().Play();
						HeldWeapon.GetComponent<SineGunAnimation>().Play();
						RaycastHit val6 = default;
						Physics.Raycast(HeldWeapon.transform.GetChild(0).position, HeldWeapon.transform.GetChild(0).forward, out val6, 1000f, (int)(GTPlayer.Instance.locomotionEnabledLayers));
						GameObject val7 = Object.Instantiate<GameObject>(HitPointParticle);
						val7.transform.position = val6.point;
						val7.transform.forward = val6.normal;
						val7.transform.localScale = new Vector3(0.8f, 0.8f, 0.8f);
						Rigidbody component3 = ((Component)val6.transform).GetComponent<Rigidbody>();
						if (component3 != null)
						{
							component3.AddExplosionForce(900f * weaponForce * weaponMult, val6.point, 4f);
						}
						((Component)val6.transform).GetComponent<BombDetonate>()?.Explode();
						((Component)val6.transform).GetComponent<Explode>()?.ExplodeObject();
						Object.Destroy((Object)(object)val7, 3f);
						HapticManager.Haptic(HapticManager.HapticType.Use);
						canFire = false;
					}
					if (holdingWeapon == 1)
					{
						lastShot = Time.time;
						((Component)GTPlayer.Instance).GetComponent<Rigidbody>().AddForce(-HeldWeapon.transform.GetChild(0).forward * weaponForce * 2200f);
						HeldWeapon.GetComponent<AudioSource>().PlayOneShot(HeldWeapon.GetComponent<AudioSource>().clip);
						((Component)HeldWeapon.transform).GetComponentInChildren<ParticleSystem>().Play();
						HeldWeapon.GetComponent<SineGunAnimation>().Play();
						RaycastHit val8 = default;
						Physics.Raycast(HeldWeapon.transform.GetChild(0).position, HeldWeapon.transform.GetChild(0).forward, out val8, 1000f, (int)(GTPlayer.Instance.locomotionEnabledLayers));
						GameObject val9 = Object.Instantiate<GameObject>(HitPointParticle);
						val9.transform.position = val8.point;
						val9.transform.forward = val8.normal;
						val9.transform.localScale = new Vector3(0.8f, 0.8f, 0.8f);
						Rigidbody component4 = ((Component)val8.transform).GetComponent<Rigidbody>();
						if (component4 != null)
						{
							component4.AddExplosionForce(900f * weaponForce * weaponMult, val8.point, 4f);
						}
						((Component)val8.transform).GetComponent<BombDetonate>()?.Explode();
						((Component)val8.transform).GetComponent<Explode>()?.ExplodeObject();
						Object.Destroy((Object)(object)val9, 3f);
						HapticManager.Haptic(HapticManager.HapticType.Use);
						canFire = false;
					}
				}
				if (Time.time > lastShot + 1.25f)
				{
					if (holdingWeapon == 2)
					{
						lastShot = Time.time;
						HeldWeapon.GetComponent<AudioSource>().PlayOneShot(HeldWeapon.GetComponent<AudioSource>().clip);
						((Component)HeldWeapon.transform).GetComponentInChildren<ParticleSystem>().Play();
						HeldWeapon.GetComponent<SineGunAnimation>().Play();
						GameObject val10 = Object.Instantiate<GameObject>(MelonModel);
						val10.transform.position = HeldWeapon.transform.GetChild(1).position;
						((Component)val10.transform).GetComponent<Rigidbody>().AddForce(rightHand.transform.up * 2500f);
						((Component)val10.transform).GetComponent<Rigidbody>().angularVelocity = rightHand.transform.up * 100f;
						Bullet bullet = val10.AddComponent<Bullet>();
						bullet.gunIndex = 2;
						bullet.melonExplode = MelonExplodeModel;
						HapticManager.Haptic(HapticManager.HapticType.Use);
						canFire = false;
					}
					if (holdingWeapon == 3)
					{
						lastShot = Time.time;
						HeldWeapon.GetComponent<AudioSource>().PlayOneShot(HeldWeapon.GetComponent<AudioSource>().clip);
						((Component)HeldWeapon.transform).GetComponentInChildren<ParticleSystem>().Play();
						HeldWeapon.GetComponent<SineGunAnimation>().Play();
						((Component)GTPlayer.Instance).GetComponent<Rigidbody>().AddForce(-HeldWeapon.transform.GetChild(0).forward * weaponForce * 4500f);
						RaycastHit val11 = default;
						Physics.Raycast(HeldWeapon.transform.GetChild(0).position, HeldWeapon.transform.GetChild(0).forward, out val11, 1000f, (int)(GTPlayer.Instance.locomotionEnabledLayers));
						GameObject val12 = Object.Instantiate<GameObject>(HitPointParticle);
						val12.transform.position = val11.point;
						val12.transform.forward = val11.normal;
						val12.transform.localScale = new Vector3(0.8f, 0.8f, 0.8f);
						Rigidbody component5 = ((Component)val11.transform).GetComponent<Rigidbody>();
						if (component5 != null)
						{
							component5.AddExplosionForce(1000f * weaponForce * weaponMult, val11.point, 4f);
						}
						((Component)val11.transform).GetComponent<BombDetonate>()?.Explode();
						((Component)val11.transform).GetComponent<Explode>()?.ExplodeObject();
						Object.Destroy((Object)(object)val12, 3f);
						HapticManager.Haptic(HapticManager.HapticType.Use);
						canFire = false;
					}
					if (holdingWeapon == 4)
					{
						lastShot = Time.time;
						HeldWeapon.GetComponent<AudioSource>().PlayOneShot(HeldWeapon.GetComponent<AudioSource>().clip);
						((Component)HeldWeapon.transform).GetComponentInChildren<ParticleSystem>().Play();
						HeldWeapon.GetComponent<SineGunAnimation>().Play();
						((Component)GTPlayer.Instance).GetComponent<Rigidbody>().AddForce(-HeldWeapon.transform.GetChild(0).forward * weaponForce * 4500f);
						RaycastHit val13 = default;
						Physics.Raycast(HeldWeapon.transform.GetChild(0).position, HeldWeapon.transform.GetChild(0).forward, out val13, 1000f, (int)(GTPlayer.Instance.locomotionEnabledLayers));
						GameObject val14 = Object.Instantiate<GameObject>(LaserExplode);
						val14.transform.SetParent(itemsFolder.transform);
						val14.transform.localPosition = val13.point;
						val14.transform.localScale = new Vector3(0.15f, 0.15f, 0.15f);
						Object.Destroy((Object)(object)val14, 3f);
						Collider[] array = Physics.OverlapSphere(val13.point, 24f);
						Collider[] array2 = array;
						foreach (Collider val15 in array2)
						{
							Rigidbody component6 = ((Component)val15).GetComponent<Rigidbody>();
							if (component6 != null)
							{
								component6.AddExplosionForce(10000f, val13.point, 8f);
							}
						}
						Collider[] array3 = Physics.OverlapSphere(val13.point, 24f);
						Collider[] array4 = array3;
						foreach (Collider val16 in array4)
						{
							((Component)val16).GetComponent<BombDetonate>()?.Explode();
							((Component)val16).GetComponent<MineDetonate>()?.Explode();
							((Component)val16).GetComponent<Explode>()?.ExplodeObject();
						}
						Rigidbody component7 = ((Component)GTPlayer.Instance).GetComponent<Rigidbody>();
						component7.AddExplosionForce(10000f * Mathf.Sqrt(component7.mass), val13.point, 8f);
						HapticManager.Haptic(HapticManager.HapticType.Use);
						canFire = false;
					}
				}
			}
		}
		else
		{
			canFire = true;
		}
		if (editMode && holdingWeapon == 6)
		{
			if (primary && !secondary)
			{
				colourTimestamp = Mathf.Clamp(colourTimestamp + Time.deltaTime * 1.8f, 0f, 7f);
				((Component)HeldWeapon.transform.GetChild(0)).GetComponent<Renderer>().material.color = colourGradient.Evaluate(colourTimestamp);
			}
			else if (!primary && secondary)
			{
				colourTimestamp = Mathf.Clamp(colourTimestamp - Time.deltaTime * 1.8f, 0f, 7f);
				((Component)HeldWeapon.transform.GetChild(0)).GetComponent<Renderer>().material.color = colourGradient.Evaluate(colourTimestamp);
			}
		}
		if (!editMode && (Object)(object)HeldWeapon != (Object)null)
		{
			Object.Destroy((Object)(object)HeldWeapon);
			HeldWeapon = null;
			holdingWeapon = 100;
		}
	}

	private void WeaponStuff(int index)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0411: Unknown result type (might be due to invalid IL or missing references)
		//IL_0494: Unknown result type (might be due to invalid IL or missing references)
		//IL_049b: Expected Obj, but got Unknown
		//IL_04ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_04eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0510: Unknown result type (might be due to invalid IL or missing references)
		//IL_0535: Unknown result type (might be due to invalid IL or missing references)
		//IL_055a: Unknown result type (might be due to invalid IL or missing references)
		//IL_061d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0642: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cc: Unknown result type (might be due to invalid IL or missing references)
		switch (index)
		{
		case 0:
			holdingWeapon = 0;
			HeldWeapon = Object.Instantiate<GameObject>(RevolverModel);
			HeldWeapon.transform.eulerAngles = new Vector3(0f, 90f, -90f);
			HeldWeapon.transform.localPosition = new Vector3(-0.02f, 0f, 0.035f);
			if (rightHanded)
			{
				HeldWeapon.transform.SetParent(rightHand.transform, false);
			}
			HeldWeapon.AddComponent<SineGunAnimation>().Efficiency = 1.5f;
			break;
		case 1:
			holdingWeapon = 1;
			HeldWeapon = Object.Instantiate<GameObject>(ShotgunModel);
			HeldWeapon.transform.eulerAngles = new Vector3(0f, 90f, -90f);
			HeldWeapon.transform.localPosition = new Vector3(-0.02f, 0f, 0.035f);
			if (rightHanded)
			{
				HeldWeapon.transform.SetParent(rightHand.transform, false);
			}
			HeldWeapon.AddComponent<SineGunAnimation>().Efficiency = 1.3f;
			break;
		case 2:
			holdingWeapon = 2;
			HeldWeapon = Object.Instantiate<GameObject>(MelonCannonModel);
			HeldWeapon.transform.eulerAngles = new Vector3(0f, 90f, -90f);
			HeldWeapon.transform.localPosition = new Vector3(-0.025f, 0.25f, -0.1f);
			if (rightHanded)
			{
				HeldWeapon.transform.SetParent(rightHand.transform, false);
			}
			HeldWeapon.AddComponent<SineGunAnimation>().Efficiency = 1.8f;
			break;
		case 3:
			holdingWeapon = 3;
			HeldWeapon = Object.Instantiate<GameObject>(SniperModel);
			HeldWeapon.transform.eulerAngles = new Vector3(0f, 90f, -90f);
			HeldWeapon.transform.localPosition = new Vector3(-0.02f, 0f, 0.035f);
			if (rightHanded)
			{
				HeldWeapon.transform.SetParent(rightHand.transform, false);
			}
			HeldWeapon.AddComponent<SineGunAnimation>().Efficiency = 1.3f;
			break;
		case 4:
			holdingWeapon = 4;
			HeldWeapon = Object.Instantiate<GameObject>(LaserGunModel);
			HeldWeapon.transform.eulerAngles = new Vector3(0f, 90f, -90f);
			HeldWeapon.transform.localPosition = new Vector3(-0.02f, 0f, 0.035f);
			if (rightHanded)
			{
				HeldWeapon.transform.SetParent(rightHand.transform, false);
			}
			HeldWeapon.AddComponent<SineGunAnimation>().Efficiency = 1.3f;
			break;
		case 5:
		{
			holdingWeapon = 5;
			HeldWeapon = Object.Instantiate<GameObject>(BananaGunModel);
			HeldWeapon.transform.eulerAngles = new Vector3(0f, 0f, 180f);
			HeldWeapon.transform.localScale = new Vector3(45f, 45f, 45f);
			HeldWeapon.transform.localPosition = new Vector3(-0.04f, 0.085f, -0.055f);
			if (rightHanded)
			{
				HeldWeapon.transform.SetParent(rightHand.transform, false);
			}
			SineGunAnimation sineGunAnimation = HeldWeapon.AddComponent<SineGunAnimation>();
			sineGunAnimation.Efficiency = 1.5f;
			sineGunAnimation.UseX = true;
			break;
		}
		case 6:
		{
			holdingWeapon = 6;
			HeldWeapon = Object.Instantiate<GameObject>(ToolGunModel);
			GameObject val = new GameObject();
			val.transform.SetParent(HeldWeapon.transform, false);
			val.transform.localPosition = new Vector3(-0.265f, 0.1f, 0f);
			val.transform.localEulerAngles = new Vector3(0f, -90f, 0f);
			HeldWeapon.transform.eulerAngles = new Vector3(0f, 90f, -90f);
			HeldWeapon.transform.localScale = new Vector3(1f, 1f, 1f);
			HeldWeapon.transform.localPosition = new Vector3(-0.03f, 0.02f, 0.035f);
			if (rightHanded)
			{
				HeldWeapon.transform.SetParent(rightHand.transform, false);
			}
			HeldWeapon.AddComponent<SineGunAnimation>().Efficiency = 0.5f;
			((Component)HeldWeapon.transform.GetChild(0)).GetComponent<Renderer>().material.color = colourGradient.Evaluate(colourTimestamp);
			break;
		}
		case 7:
			holdingWeapon = 7;
			HeldWeapon = Object.Instantiate<GameObject>(AssultRiffle);
			HeldWeapon.transform.eulerAngles = new Vector3(0f, 90f, -90f);
			HeldWeapon.transform.localPosition = new Vector3(-0.02f, 0.048f, 0.021f);
			HeldWeapon.transform.SetParent(rightHand.transform, false);
			HeldWeapon.AddComponent<SineGunAnimation>();
			break;
		}
	}
}
