using DG.Tweening;
using TMPro;
using TidyRoom.Audio;
using TidyRoom.Core.Managers;
using TidyRoom.Scenes.Level.Room;
using TidyRoom.Scenes.Level.UI.Room;
using UnityEngine;

namespace TidyRoom.Scenes.Level.Feedback
{
	public class LevelFeedbackFx
	{
		public const int BaseSortingOrder = 400;

		private const string RoomSortingLayer = "Background";

		private const int RoomBaseSortingOrder = 30000;

		private const float ScreenMargin = 0.08f;

		public readonly LevelFeedbackAssets Assets;

		public readonly Transform Root;

		public readonly Transform RoomRoot;

		private static readonly Color StarColor;

		private readonly LevelFeedbackPools _pools;

		private readonly RoomHudView _hud;

		private readonly RoomView _room;

		private readonly AudioManager _audioManager;

		private readonly int _layer;

		private readonly int _sortingLayerId;

		private readonly int _roomSortingLayerId;

		private static UnityEngine.Camera Camera => null;

		public float HalfWidth => 0f;

		public float HalfHeight => 0f;

		public float BoardTop => 0f;

		public Vector3 CameraCenter => default(Vector3);

		public Material OnFireFaceMaterial => null;

		public Material OnFireGlowMaterial => null;

		public LevelFeedbackFx(LevelFeedbackAssets assets, LevelFeedbackPools pools, RoomHudView hud, RoomView room, Transform parent)
		{
		}

		public void Dispose()
		{
		}

		public void PlaySound(AudioClipType type)
		{
		}

		public Sequence Sequence()
		{
			return null;
		}

		public Tween Delay(float seconds, TweenCallback callback)
		{
			return null;
		}

		public Vector3 ClampToScreen(Vector3 position, float halfWidth, float halfHeight)
		{
			return default(Vector3);
		}

		public Vector3 ClampToBoard(Vector3 position, float halfWidth, float halfHeight)
		{
			return default(Vector3);
		}

		public FeedbackGroup Group(string name, Vector3 position, float scale = 1f)
		{
			return null;
		}

		public Transform Node(Transform parent)
		{
			return null;
		}

		public ProgressBadgeView ProgressBadge()
		{
			return null;
		}

		public TextMeshPro Text(Transform parent, string text, Material material, float fontSize, int order)
		{
			return null;
		}

		public SpriteRenderer Sprite(Transform parent, Sprite sprite, float size, int order, bool isAdditive = false)
		{
			return null;
		}

		private (int, int) SortingOf(Transform parent, int order)
		{
			return default((int, int));
		}

		public static int PickOther(int count, ref int last)
		{
			return 0;
		}

		public Color RandomConfettiColor()
		{
			return default(Color);
		}

		public void Confetti(Vector3 position, int count, float radius, float size, int order)
		{
		}

		public void Confetti(Transform parent, Vector3 localPosition, int count, float radius, float size, int order)
		{
		}

		public void Stars(Vector3 position, int count, float radius, float size, int order, float delay = 0f, float aspect = 1f, float minFraction = 0f)
		{
		}

		public void Stars(Transform parent, Vector3 localPosition, int count, float radius, float size, int order, float delay = 0f, float aspect = 1f, float minFraction = 0f)
		{
		}

		public void RewardHit(Vector3 position, float scale, int order)
		{
		}

		public void RewardHit(Transform parent, Vector3 localPosition, float scale, int order)
		{
		}

		public void Flash(Vector3 position, float size, Color color, int order, float duration = 0.4f)
		{
		}

		public void Flash(Transform parent, Vector3 localPosition, float size, Color color, int order, float duration = 0.4f)
		{
		}
	}
}
