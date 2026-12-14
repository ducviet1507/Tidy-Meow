using System.Collections.Generic;
using DG.Tweening;
using TidyRoom.Scenes.Level.Managers;
using TidyRoom.Scenes.Level.UI.Room;
using UnityEngine;

namespace TidyRoom.Scenes.Level.UI.Dialog.LevelFail
{
	public class TrayFullPreview : MonoBehaviour
	{
		public Transform Tray;

		public SpriteRenderer TrayLeft;

		public SpriteRenderer TrayRight;

		public Transform[] Slots;

		public SpriteRenderer[] Items;

		public EgoBucketView Bucket;

		public float SlotSpacing;

		public float IconMaxSize;

		public float TrayPadding;

		public float PopInDuration;

		public float PopInStagger;

		public float WaitBeforeHop;

		public float HopDuration;

		public float HopSpin;

		public float HopStagger;

		public float HoldDuration;

		public float WaitAfterEmpty;

		private Transform _itemsParent;

		private SpriteRenderer[] _hoppers;

		private Vector3[] _hopperScales;

		private Vector3[] _hopperStarts;

		private int[] _hopperSpots;

		private int _itemSortingLayer;

		private int _itemSortingOrder;

		private readonly List<EgoBucketView.Item> _bucketStart;

		private readonly List<EgoBucketView.Item> _bucketItems;

		private readonly List<int> _spots;

		private CollectManager.TrayIcon[] _hopperIcons;

		private Sequence _loop;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		public void Setup(IReadOnlyList<CollectManager.TrayIcon> icons, int openSlots, int egoSlots, IReadOnlyList<EgoBucketView.Item> bucketItems)
		{
		}

		private void LayoutTray(int openSlots, float rightSlotX)
		{
		}

		private void LayoutItems(IReadOnlyList<CollectManager.TrayIcon> icons, int itemCount)
		{
		}

		private void ShowBucket(List<EgoBucketView.Item> items)
		{
		}

		private void ResetBucket()
		{
		}

		private void ResetHopper(int hopper, Vector3 scale)
		{
		}

		private void ResetHoppers()
		{
		}

		private void LandInBucket(int hopper)
		{
		}

		private void StartLoop()
		{
		}

		private void StopLoop()
		{
		}

		private Sequence CreateLoop()
		{
			return null;
		}

		private static void SetHalfWidth(SpriteRenderer half, float width)
		{
		}

		private static T[] Grow<T>(T[] views, int count) where T : Component
		{
			return null;
		}
	}
}
