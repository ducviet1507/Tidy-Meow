using System;
using System.Runtime.CompilerServices;
using TMPro;
using TidyRoom.Core.Managers;
using UnityEngine;

namespace TidyRoom.Core.UI.Utils.FloatingText
{
	public class FloatingText : MonoBehaviour
	{
		[SerializeField]
		private TextMeshPro TextField;

		[SerializeField]
		private float screenMargin;

		[SerializeField]
		private float aboveGap;

		private static FloatingText _instance;

		private float _duration;

		private SceneChangeManager _sceneChangeManager;

		private DialogManager _dialogManager;

		public static event Action<string> OnShown
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		private void Awake()
		{
		}

		private void OnSceneChange(GameSceneType nextScene)
		{
		}

		public static void Show(string message, Vector3 position, int sortingLayerID = -1, int sortingOrder = -1, float duration = 2f)
		{
		}

		public static void ShowAbove(string message, Transform element, int sortingLayerID, int sortingOrder)
		{
		}

		private static void Present(string message, Vector3 position, float? aboveY, int sortingLayerID, int sortingOrder, float duration)
		{
		}

		public static void Hide()
		{
		}

		private void Initialize(string message, Vector3 position, int sortingLayerID, int sortingOrder, float duration)
		{
		}

		private void OnDestroy()
		{
		}

		private void Reset()
		{
		}

		private void Play()
		{
		}

		private void MoveAbove(float y)
		{
		}

		private void KeepOnScreen(string widestText)
		{
		}
	}
}
