using System;
using UnityEngine;
using UnityEngine.UI;

namespace MonoSandbox.Behaviours.UI;

public class SandboxMenu : MonoBehaviour
{
	public GameObject _menu;

	public GameObject _text;

	public GameObject _objParent;

	public GameObject _toolParent;

	public GameObject _utilsParent;

	public GameObject _weaponsParent;

	public GameObject _funParent;

	public GameObject _sideBtnParent;

	public GameObject _sender;

	public int _currentPage;

	public bool[] objectButtons = new bool[12];

	public bool[] weaponButtons = new bool[12];

	public bool[] toolButtons = new bool[8];

	public bool[] utilButtons = new bool[4];

	public bool[] funButtons = new bool[1];

	public string[] objectNames = new string[12]
	{
		"Box", "Sphere", "Bean", "Crate", "Barrel", "Wheel", "Couch", "Plane", "Body", "Gorilla",
		"Bathtub", "Soft Sphere"
	};

	public string[] weaponNames = new string[12]
	{
		"Revolver", "Shotgun", "Rifle", "Sniper", "Melon Cannon", "C4", "Airstrike", "Laser Gun", "Banana Gun", "Mine",
		"Grenade", "Hammer"
	};

	public string[] toolNames = new string[8] { "Weld", "Thruster", "Spring", "Gravity Gun", "Colourize", "Freeze", "Toggle Gravity", "Balloon" };

	public string[] utilNames = new string[4] { "Remove All", "Remove Thrusters", "Remove Springs", "Remove Balloons" };

	public string[] funNames = new string[1] { "Entity" };

	private Canvas _canvas;

	private AudioSource _audioSource;

	public void Start()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected Obj, but got Unknown
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected Obj, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected Obj, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected Obj, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected Obj, but got Unknown
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected Obj, but got Unknown
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		_menu = ((Component)((Component)this).transform.GetChild(1)).gameObject;
		_canvas = ((Component)_menu.transform.GetChild(0)).gameObject.GetComponent<Canvas>();
		_objParent = new GameObject();
		_weaponsParent = new GameObject();
		_toolParent = new GameObject();
		_utilsParent = new GameObject();
		_funParent = new GameObject();
		_sideBtnParent = new GameObject();
		((Object)_sideBtnParent).name = "SideButtons";
		_sideBtnParent.transform.SetParent(_menu.transform, false);
		AddPage(objectNames, "Objects", 4, _objParent, 0);
		AddPage(weaponNames, "Weapons", 4, _weaponsParent, 1);
		AddPage(toolNames, "Tools", 4, _toolParent, 2);
		AddPage(utilNames, "Utils", 4, _utilsParent, 3);
		AddPage(funNames, "Fun", 4, _funParent, 4);
		((Component)this).transform.SetParent(RefCache.LHand.transform, false);
		((Component)this).transform.localPosition = new Vector3(0f, 0.14f, 0.075f);
		((Component)this).transform.localScale = Vector3.one * 0.5f;
		((Component)this).transform.localEulerAngles = new Vector3(0f, 90f, -5f);
		_audioSource = ((Component)this).gameObject.AddComponent<AudioSource>();
		_audioSource.playOnAwake = false;
		_audioSource.volume = 0.4f;
		_audioSource.spatialBlend = 1f;
		_audioSource.clip = RefCache.PageSelection;
		_audioSource.Play();
	}

	public void Update()
	{
		if (!((Object)(object)_objParent == (Object)null) && !((Object)(object)_weaponsParent == (Object)null) && !((Object)(object)_utilsParent == (Object)null) && !((Object)(object)_toolParent == (Object)null) && !((Object)(object)_funParent == (Object)null))
		{
			if (_currentPage == 0 && !_objParent.activeSelf)
			{
				_objParent.SetActive(true);
				((Component)((Component)_canvas).transform.GetChild(0)).gameObject.SetActive(true);
			}
			else if (_currentPage != 0 && _objParent.activeSelf)
			{
				_objParent.SetActive(false);
				((Component)((Component)_canvas).transform.GetChild(0)).gameObject.SetActive(false);
			}
			if (_currentPage == 1 && !_weaponsParent.activeSelf)
			{
				_weaponsParent.SetActive(true);
				((Component)((Component)_canvas).transform.GetChild(2)).gameObject.SetActive(true);
			}
			else if (_currentPage != 1 && _weaponsParent.activeSelf)
			{
				_weaponsParent.SetActive(false);
				((Component)((Component)_canvas).transform.GetChild(2)).gameObject.SetActive(false);
			}
			if (_currentPage == 2 && !_toolParent.activeSelf)
			{
				_toolParent.SetActive(true);
				((Component)((Component)_canvas).transform.GetChild(4)).gameObject.SetActive(true);
			}
			else if (_currentPage != 2 && _toolParent.activeSelf)
			{
				_toolParent.SetActive(false);
				((Component)((Component)_canvas).transform.GetChild(4)).gameObject.SetActive(false);
			}
			if (_currentPage == 3 && !_utilsParent.activeSelf)
			{
				_utilsParent.SetActive(true);
				((Component)((Component)_canvas).transform.GetChild(6)).gameObject.SetActive(true);
			}
			else if (_currentPage != 3 && _utilsParent.activeSelf)
			{
				_utilsParent.SetActive(false);
				((Component)((Component)_canvas).transform.GetChild(6)).gameObject.SetActive(false);
			}
			if (_currentPage == 4 && !_funParent.activeSelf)
			{
				_funParent.SetActive(true);
				((Component)((Component)_canvas).transform.GetChild(8)).gameObject.SetActive(true);
			}
			else if (_currentPage != 4 && _funParent.activeSelf)
			{
				_funParent.SetActive(false);
				((Component)((Component)_canvas).transform.GetChild(8)).gameObject.SetActive(false);
			}
		}
	}

	public void AddPage(string[] buttonNames, string pageName, int perline, GameObject buttonParent, int pIndex)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		int num2 = 0;
		buttonParent.transform.SetParent(_menu.transform, false);
		((Object)buttonParent).name = pageName;
		GameObject val = new GameObject
		{
			name = pageName
		};
		val.transform.parent = ((Component)_canvas).transform;
		GameObject val2 = GameObject.CreatePrimitive((PrimitiveType)3);
		val2.layer = 18;
		((Collider)val2.GetComponent<BoxCollider>()).isTrigger = true;
		val2.transform.SetParent(_sideBtnParent.transform, false);
		val2.transform.localScale = new Vector3(0.02f, 0.07f, 0.225f);
		val2.transform.localPosition = new Vector3(0f, 0.085f - (float)pIndex * 0.1f, 0.745f);
		val2.GetComponent<Renderer>().material.shader = Shader.Find("GorillaTag/UberShader");
		GameObject val3 = Object.Instantiate<GameObject>(_text);
		val3.transform.SetParent(((Component)_canvas).transform, false);
		((Object)val3).name = pageName;
		((Transform)val3.GetComponent<RectTransform>()).eulerAngles = new Vector3(0f, 90f, 0f);
		val3.transform.position = val2.transform.position + new Vector3(-0.015f, 0f, 0f);
		val3.GetComponent<Text>().text = pageName.ToUpper();
		((Graphic)val3.GetComponent<Text>()).color = Color.black;
		PageButton pageButton = val2.AddComponent<PageButton>();
		pageButton._pageIndex = pIndex;
		pageButton._text = val3;
		pageButton._list = this;
		for (int i = 0; i < buttonNames.Length; i++)
		{
			GameObject val4 = GameObject.CreatePrimitive((PrimitiveType)3);
			val4.layer = 18;
			((Collider)val4.GetComponent<BoxCollider>()).isTrigger = true;
			val4.transform.localScale = new Vector3(0.025f, 0.145f, 0.145f);
			val4.transform.SetParent(buttonParent.transform, false);
			num2 = (int)Mathf.Floor((float)(i / perline));
			val4.transform.localPosition = new Vector3(0.02f, (float)(-num2) * (val4.transform.localScale.y + 0.03f), (float)(perline - 1 - num) * (val4.transform.localScale.z + 0.02f));
			num++;
			if (num == perline)
			{
				num = 0;
			}
			GameObject val5 = Object.Instantiate<GameObject>(_text);
			val5.transform.SetParent(val.transform, false);
			((Transform)val5.GetComponent<RectTransform>()).eulerAngles = new Vector3(0f, 90f, 0f);
			val5.transform.position = val4.transform.position + new Vector3(-0.015f, 0f, 0f);
			val5.GetComponent<Text>().text = buttonNames[i].ToUpper();
			((Graphic)val5.GetComponent<Text>()).color = Color.black;
			Button button = val4.AddComponent<Button>();
			button._buttonIndex = i;
			button._text = val5;
			button._list = this;
			val4.GetComponent<Renderer>().material.shader = Shader.Find("GorillaTag/UberShader");
		}
	}

	public void Clear()
	{
		objectButtons = new bool[12];
		weaponButtons = new bool[12];
		toolButtons = new bool[8];
		utilButtons = new bool[4];
		funButtons = new bool[1];
	}

	public void PlayAudio(bool item)
	{
		_audioSource.PlayOneShot(item ? RefCache.ItemSelection : RefCache.PageSelection);
	}

	public bool[] GetArray()
	{
		int currentPage = _currentPage;
		if (1 == 0)
		{
		}
		bool[] result = currentPage switch
		{
			0 => objectButtons, 
			1 => weaponButtons, 
			2 => toolButtons, 
			3 => utilButtons, 
			4 => funButtons, 
			_ => throw new IndexOutOfRangeException(), 
		};
		if (1 == 0)
		{
		}
		return result;
	}

	public void SetArray(bool[] array)
	{
		switch (_currentPage)
		{
		case 0:
			objectButtons = array;
			break;
		case 1:
			weaponButtons = array;
			break;
		case 2:
			toolButtons = array;
			break;
		case 3:
			utilButtons = array;
			break;
		case 4:
			funButtons = array;
			break;
		}
	}
}
