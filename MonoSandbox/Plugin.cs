using System;
using System.Reflection;
using BepInEx;
using GorillaLocomotion;
using HarmonyLib;
using MonoSandbox.Behaviours.UI;
using UnityEngine;
using UnityEngine.UI;
using Utilla;
using Utilla.Attributes;

namespace MonoSandbox;

[BepInPlugin("monosandbox", "MonoSandbox", "1.2.4")]
[BepInDependency("org.legoandmars.gorillatag.utilla", BepInDependency.DependencyFlags.HardDependency)]
[ModdedGamemode]
public class Plugin : BaseUnityPlugin
{
	public static bool InRoom;

	private bool _initialized;

	private LayerMask _layerMask;

	private AssetBundle _bundle;

	public GameObject _list;

	public GameObject _itemsContainer;

	public AudioClip _pageOpen;

	public AudioClip _itemOpen;

	private SandboxMenu _listManager;

	private BoxManager boxManager;

	private GravityManager gravityManager;

	private SphereManager sphereManager;

	private BeanManager beanManager;

	private CrateManager crateManager;

	private BathManager bathManager;

	private CouchManager couchManager;

	private RagdollManager ragdollManager;

	private AirStrikeManager airstrikeManager;

	private SpringManager springManager;

	private WeldManager weldManager;

	private FreezeManager freezeManager;

	private PhysGunManager physGunManager;

	private ThrusterManager thrusterManager;

	private C4Manager C4Control;

	private BalloonManager balloonManager;

	private WeaponManager weaponManager;

	private HammerManager hammerManager;

	private GrenadeManager grenadeManager;

	public void OnEnable()
	{
		if (_initialized)
		{
			ragdollManager.IsEditing = false;
			springManager.editMode = false;
			weaponManager.editMode = false;
			thrusterManager.editMode = false;
			C4Control.editMode = false;
			boxManager.IsEditing = false;
			sphereManager.IsEditing = false;
			beanManager.IsEditing = false;
			crateManager.IsEditing = false;
			weldManager.editMode = false;
			bathManager.IsEditing = false;
			balloonManager.editMode = false;
			freezeManager.editMode = false;
			physGunManager.editMode = false;
			gravityManager.editMode = false;
			airstrikeManager.editMode = false;
			couchManager.IsEditing = false;
			hammerManager.editMode = false;
			grenadeManager.editMode = false;
		}
	}

	public void OnDisable()
	{
		if (_initialized)
		{
			ragdollManager.IsEditing = false;
			springManager.editMode = false;
			weaponManager.editMode = false;
			thrusterManager.editMode = false;
			C4Control.editMode = false;
			boxManager.IsEditing = false;
			sphereManager.IsEditing = false;
			beanManager.IsEditing = false;
			crateManager.IsEditing = false;
			weldManager.editMode = false;
			bathManager.IsEditing = false;
			balloonManager.editMode = false;
			freezeManager.editMode = false;
			physGunManager.editMode = false;
			gravityManager.editMode = false;
			airstrikeManager.editMode = false;
			couchManager.IsEditing = false;
			hammerManager.editMode = false;
			grenadeManager.editMode = false;
		}
		GameObject list = _list;
		if (list != null)
		{
			list.SetActive(((Behaviour)this).enabled);
		}
	}

	public Plugin()
	{
		Events.GameInitialized += (sender, args) => OnGameInitialized();
		new Harmony("monosandbox").PatchAll(typeof(Plugin).Assembly);
	}

	public void OnGameInitialized()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		_layerMask = GTPlayer.Instance.locomotionEnabledLayers;
		_layerMask = (LayerMask)((int)_layerMask | 0x100);
		_itemsContainer = Object.Instantiate<GameObject>(new GameObject());
		_itemsContainer.transform.position = Vector3.zero;
		((Object)_itemsContainer).name = "ItemFolderMono";
		RefCache.SandboxContainer = _itemsContainer;
		_bundle = AssetBundle.LoadFromStream(Assembly.GetExecutingAssembly().GetManifestResourceStream("MonoSandbox.Assets.sandboxbundle"));
		RefCache.Default = _bundle.LoadAsset<Material>("Default");
		RefCache.Selection = _bundle.LoadAsset<Material>("Selection");
		RefCache.PageSelection = _bundle.LoadAsset<AudioClip>("Step1");
		RefCache.ItemSelection = _bundle.LoadAsset<AudioClip>("Step2");
		C4Control = _itemsContainer.AddComponent<C4Manager>();
		C4Control.C4Model = _bundle.LoadAsset<GameObject>("C4_Weapon");
		C4Control.Mine = _bundle.LoadAsset<GameObject>("Mine_02");
		C4Control.ExplodeModel = _bundle.LoadAsset<GameObject>("Explosion");
		boxManager = _itemsContainer.AddComponent<BoxManager>();
		sphereManager = _itemsContainer.AddComponent<SphereManager>();
		sphereManager.Softbody = _bundle.LoadAsset<GameObject>("BoneSphere");
		sphereManager.Entity = _bundle.LoadAsset<GameObject>("Demon");
		beanManager = _itemsContainer.AddComponent<BeanManager>();
		beanManager.Explosion = _bundle.LoadAsset<GameObject>("Explosion");
		beanManager.Barrel = _bundle.LoadAsset<GameObject>("Barrel");
		gravityManager = _itemsContainer.AddComponent<GravityManager>();
		couchManager = _itemsContainer.AddComponent<CouchManager>();
		couchManager.Couch = _bundle.LoadAsset<GameObject>("Couch");
		crateManager = _itemsContainer.AddComponent<CrateManager>();
		crateManager.Crate = _bundle.LoadAsset<GameObject>("Crate");
		bathManager = _itemsContainer.AddComponent<BathManager>();
		bathManager.Bath = _bundle.LoadAsset<GameObject>("Bath");
		springManager = _itemsContainer.AddComponent<SpringManager>();
		ragdollManager = _itemsContainer.AddComponent<RagdollManager>();
		airstrikeManager = _itemsContainer.AddComponent<AirStrikeManager>();
		airstrikeManager.ExplodeModel = _bundle.LoadAsset<GameObject>("Explosion");
		airstrikeManager.CursorModel = _bundle.LoadAsset<GameObject>("Cursor");
		airstrikeManager.AirStrikeModel = _bundle.LoadAsset<GameObject>("Missile");
		thrusterManager = _itemsContainer.AddComponent<ThrusterManager>();
		thrusterManager.ThrusterModel = _bundle.LoadAsset<GameObject>("Thruster 1");
		thrusterManager.ThrustParticles = _bundle.LoadAsset<GameObject>("Thruster 2");
		weaponManager = _itemsContainer.AddComponent<WeaponManager>();
		weaponManager.ShotgunModel = _bundle.LoadAsset<GameObject>("Shotgun");
		weaponManager.ToolGunModel = _bundle.LoadAsset<GameObject>("ToolGun");
		weaponManager.RevolverModel = _bundle.LoadAsset<GameObject>("Pistol");
		weaponManager.SniperModel = _bundle.LoadAsset<GameObject>("SniperRifle");
		weaponManager.BananaGunModel = _bundle.LoadAsset<GameObject>("Banan");
		weaponManager.LaserGunModel = _bundle.LoadAsset<GameObject>("LaserGun");
		weaponManager.MelonCannonModel = _bundle.LoadAsset<GameObject>("Cannon");
		weaponManager.MelonModel = _bundle.LoadAsset<GameObject>("Melon");
		weaponManager.MelonExplodeModel = _bundle.LoadAsset<GameObject>("MelonExplode");
		weaponManager.HitPointParticle = _bundle.LoadAsset<GameObject>("HitPoint");
		weaponManager.AssultRiffle = _bundle.LoadAsset<GameObject>("AssaultRifle");
		weaponManager.LaserExplode = _bundle.LoadAsset<GameObject>("Explosion 2");
		weldManager = _itemsContainer.AddComponent<WeldManager>();
		freezeManager = _itemsContainer.AddComponent<FreezeManager>();
		balloonManager = _itemsContainer.AddComponent<BalloonManager>();
		balloonManager.Balloon = _bundle.LoadAsset<GameObject>("Balloon");
		ragdollManager.Body = _bundle.LoadAsset<GameObject>("Body");
		ragdollManager.Gorilla = _bundle.LoadAsset<GameObject>("GorillaBody");
		physGunManager = _itemsContainer.AddComponent<PhysGunManager>();
		hammerManager = _itemsContainer.AddComponent<HammerManager>();
		hammerManager.asset = _bundle.LoadAsset<GameObject>("Hammer_Weapon");
		grenadeManager = _itemsContainer.AddComponent<GrenadeManager>();
		grenadeManager.Grenade = _bundle.LoadAsset<GameObject>("Grenade");
		grenadeManager.Explode = _bundle.LoadAsset<GameObject>("Explosion");
		_initialized = true;
		_list = Object.Instantiate<GameObject>(_bundle.LoadAsset<GameObject>("List"));
		_listManager = _list.AddComponent<SandboxMenu>();
		_listManager._text = _bundle.LoadAsset<GameObject>("Temp");
		((Object)_list).name = "List";
		_list.SetActive(false);
		((Component)_list.transform.GetChild(0).GetChild(0).GetChild(1)).GetComponent<Text>().text = "1.2.4";
		if (_initialized)
		{
			ragdollManager.IsEditing = false;
			springManager.editMode = false;
			weaponManager.editMode = false;
			thrusterManager.editMode = false;
			C4Control.editMode = false;
			boxManager.IsEditing = false;
			sphereManager.IsEditing = false;
			beanManager.IsEditing = false;
			crateManager.IsEditing = false;
			weldManager.editMode = false;
			bathManager.IsEditing = false;
			balloonManager.editMode = false;
			freezeManager.editMode = false;
			physGunManager.editMode = false;
			gravityManager.editMode = false;
			airstrikeManager.editMode = false;
			couchManager.IsEditing = false;
			hammerManager.editMode = false;
			grenadeManager.editMode = false;
		}
	}

	[ModdedGamemodeJoin]
	public void OnJoin()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected Obj, but got Unknown
		InRoom = true;
		foreach (Transform item in _itemsContainer.transform)
		{
			Transform val = item;
			((Component)val).gameObject.SetActive(true);
		}
	}

	[ModdedGamemodeLeave]
	public void OnLeave()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected Obj, but got Unknown
		InRoom = false;
		foreach (Transform item in _itemsContainer.transform)
		{
			Transform val = item;
			((Component)val).gameObject.SetActive(false);
		}
		_list.SetActive(false);
	}

	public void Update()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0534: Unknown result type (might be due to invalid IL or missing references)
		//IL_053b: Expected Obj, but got Unknown
		if ((Object)(object)GTPlayer.Instance != (Object)null)
		{
			RefCache.HitExists = Physics.Raycast(GTPlayer.Instance.RightHand.controllerTransform.position, GTPlayer.Instance.RightHand.controllerTransform.forward, out RefCache.Hit, 2000f, (int)_layerMask);
		}
		if (InRoom && ((Behaviour)this).enabled && _initialized)
		{
			bool pressed = Inputs.LeftGrip;
			if (_list.activeInHierarchy)
			{
				boxManager.IsEditing = _listManager.objectButtons[0] || _listManager.objectButtons[7];
				boxManager.IsPlane = _listManager.objectButtons[7];
				sphereManager.IsEditing = _listManager.objectButtons[1] || _listManager.objectButtons[11] || _listManager.funButtons[0];
				sphereManager.IsSoftbody = _listManager.objectButtons[11];
				sphereManager.IsEnemy = _listManager.funButtons[0];
				beanManager.IsEditing = _listManager.objectButtons[2] || _listManager.objectButtons[4] || _listManager.objectButtons[5];
				beanManager.IsBarrel = _listManager.objectButtons[4];
				beanManager.IsWheel = _listManager.objectButtons[5];
				ragdollManager.IsEditing = _listManager.objectButtons[8] || _listManager.objectButtons[9];
				ragdollManager.UseGorilla = _listManager.objectButtons[9];
				crateManager.IsEditing = _listManager.objectButtons[3];
				couchManager.IsEditing = _listManager.objectButtons[6];
				bathManager.IsEditing = _listManager.objectButtons[10];
				weaponManager.editMode = _listManager.weaponButtons[0] || _listManager.weaponButtons[1] || _listManager.weaponButtons[2] || _listManager.weaponButtons[4] || _listManager.weaponButtons[3] || _listManager.weaponButtons[7] || _listManager.weaponButtons[8] || _listManager.toolButtons[4];
				C4Control.editMode = _listManager.weaponButtons[5] || _listManager.weaponButtons[9];
				C4Control.IsMine = _listManager.weaponButtons[9];
				airstrikeManager.editMode = _listManager.weaponButtons[6];
				hammerManager.editMode = _listManager.weaponButtons[11];
				grenadeManager.editMode = _listManager.weaponButtons[10];
				if (_listManager.weaponButtons[0])
				{
					weaponManager.currentWeapon = 0;
				}
				else if (_listManager.weaponButtons[1])
				{
					weaponManager.currentWeapon = 1;
				}
				else if (_listManager.weaponButtons[4])
				{
					weaponManager.currentWeapon = 2;
				}
				else if (_listManager.weaponButtons[3])
				{
					weaponManager.currentWeapon = 3;
				}
				else if (_listManager.weaponButtons[7])
				{
					weaponManager.currentWeapon = 4;
				}
				else if (_listManager.weaponButtons[8])
				{
					weaponManager.currentWeapon = 5;
				}
				else if (_listManager.toolButtons[4])
				{
					weaponManager.currentWeapon = 6;
				}
				else if (_listManager.weaponButtons[2])
				{
					weaponManager.currentWeapon = 7;
				}
				weldManager.editMode = _listManager.toolButtons[0];
				thrusterManager.editMode = _listManager.toolButtons[1];
				springManager.editMode = _listManager.toolButtons[2];
				physGunManager.editMode = _listManager.toolButtons[3];
				freezeManager.editMode = _listManager.toolButtons[5];
				gravityManager.editMode = _listManager.toolButtons[6];
				balloonManager.editMode = _listManager.toolButtons[7];
				if (_listManager.utilButtons[0])
				{
					foreach (Transform item in _itemsContainer.transform)
					{
						Transform val = item;
						Object.Destroy((Object)(object)((Component)val).gameObject);
					}
				}
				if (_listManager.utilButtons[1] && thrusterManager.objectList.Count > 0)
				{
					foreach (GameObject @object in thrusterManager.objectList)
					{
						if (!((Object)(object)@object == (Object)null))
						{
							Object.Destroy((Object)(object)@object);
						}
					}
					thrusterManager.objectList.Clear();
				}
				if (_listManager.utilButtons[2] && springManager.objectList.Count > 0)
				{
					foreach (GameObject object2 in springManager.objectList)
					{
						if (!((Object)(object)object2 == (Object)null))
						{
							Object.Destroy((Object)(object)object2);
						}
					}
					springManager.objectList.Clear();
				}
				if (_listManager.utilButtons[3] && balloonManager.objectList.Count > 0)
				{
					foreach (GameObject object3 in balloonManager.objectList)
					{
						if (!((Object)(object)object3 == (Object)null))
						{
							Object.Destroy((Object)(object)object3);
						}
					}
					balloonManager.objectList.Clear();
				}
			}
			if (_list.activeSelf != pressed)
			{
				_list.SetActive(pressed);
			}
		}
		else
		{
			if ((Object)(object)_list != (Object)null && _list.activeSelf)
			{
				_list.SetActive(false);
			}
			if (_initialized)
			{
				ragdollManager.IsEditing = false;
				springManager.editMode = false;
				weaponManager.editMode = false;
				thrusterManager.editMode = false;
				C4Control.editMode = false;
				boxManager.IsEditing = false;
				sphereManager.IsEditing = false;
				beanManager.IsEditing = false;
				crateManager.IsEditing = false;
				weldManager.editMode = false;
				bathManager.IsEditing = false;
				balloonManager.editMode = false;
				freezeManager.editMode = false;
				physGunManager.editMode = false;
				gravityManager.editMode = false;
				airstrikeManager.editMode = false;
				couchManager.IsEditing = false;
				hammerManager.editMode = false;
				grenadeManager.editMode = false;
			}
		}
	}
}
