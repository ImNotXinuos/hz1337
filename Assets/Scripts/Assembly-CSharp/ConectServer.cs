using System.Collections;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ConectServer : MonoBehaviourPunCallbacks
{
	public GameObject DisconectWindow;

	public Text DisconectText;

	public GameObject ModeWindow;

	public GameObject ServerWindow;

	public Text LoadText;

	public string[] _regions;

	public bool _serverActive;

	private void Start()
	{
		// Local training build: keep all gameplay on-device and never connect to Photon.
		ServerManager._serverActive = false;
		ServerManager._offlineMode = true;
		ServerManager._inRoom = false;
		ServerManager._onDisconnected = false;
		// GameMode 2 is the source project's open sandbox mode; it exposes the
		// locally available inventory without requiring purchases or an account.
		PlayerPrefs.SetInt("GameMode", 2);
		PlayerPrefs.Save();
		SceneManager.LoadScene(1);
	}

	public void Conect()
	{
		StartCoroutine(TryConect());
	}

	private IEnumerator TryConect()
	{
		yield return new WaitForSeconds(1f);
		if (_serverActive)
		{
			PhotonNetwork.GameVersion = Application.version;
			PhotonNetwork.ConnectUsingSettings();
			PhotonNetwork.ConnectToRegion(_regions[PlayerPrefs.GetInt("RegionNumber")]);
		}
		else
		{
			ServerWindow.SetActive(value: true);
		}
	}

	public override void OnDisconnected(DisconnectCause cause)
	{
		if (cause == DisconnectCause.DnsExceptionOnConnect)
		{
			ModeWindow.SetActive(value: true);
		}
	}

	public void OfflineMode()
	{
		ServerManager._offlineMode = true;
		StartCoroutine(LoadMenu());
	}

	public override void OnConnectedToMaster()
	{
		ModeWindow.SetActive(value: false);
		ServerManager._offlineMode = false;
		StartCoroutine(LoadMenu());
	}

	private IEnumerator LoadMenu()
	{
		yield return new WaitForSeconds(0.5f);
		LoadText.text = "Загрузка данных пользователя";
		yield return new WaitForSeconds(1f);
		SceneManager.LoadScene(1);
	}
}
