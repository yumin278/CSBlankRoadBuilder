using ColossalFramework.UI;

using ModsCommon;

using UnityEngine;

namespace BlankRoadBuilder.UI;
public class UIManager : MonoBehaviour
{
	private static EditorPanel? currentPanel;

	public void Awake()
	{
		Init();
	}

	public void Init()
	{
		Debug.Log("[RB] UIManager.Init start");

		try
		{
			var current = UIView.GetAView().transform.GetComponent<EditorPanel>();

			if (current != null || !(currentPanel?.Destroyed ?? true))
			{
				Debug.Log($"[RB] UIManager.Init skipped, existing panel={current != null}, currentPanel destroyed={currentPanel?.Destroyed}");
				return;
			}

			var gameObject = new GameObject(typeof(EditorPanel).Name);
			gameObject.transform.parent = UIView.GetAView().transform;
			currentPanel = gameObject.AddComponent<EditorPanel>();
			Debug.Log($"[RB] UIManager.Init panel added, panel={(currentPanel == null ? "(null)" : currentPanel.name)}");
			SingletonMod<BlankRoadBuilderMod>.Instance.ShowWhatsNew();
		}
		catch (System.Exception ex)
		{
			Debug.Log($"[RB] UIManager.Init failed: {ex}");
			Debug.LogException(ex);
			throw;
		}

		Debug.Log("[RB] UIManager.Init end");
	}
}
