using System.Collections.Generic;
using TidyRoom.Core.UI.Leaderboard;
using UnityEngine;
using UnityEngine.Events;

namespace TidyRoom.Core.UI.Common.Scroll
{
	public abstract class APooledLeaderboardScrollArea<TEntry, TRecord, TRecordData> : VerticalScrollArea where TEntry : ALeaderboardEntry<TRecord> where TRecord : ALeaderboardRecordWrapper<TRecordData>, new()
	{
		protected readonly Queue<TEntry> Pool;

		protected readonly List<TEntry> ActiveEntries;

		protected readonly List<TRecord> LeaderboardRecords;

		protected TEntry SelfEntry;

		protected TEntry SelfOverlayEntry;

		protected TRecord SelfRecord;

		protected int SelfRank;

		protected int PoolSize;

		protected float EntryHeight;

		protected int UpperBoundIndex;

		protected int LowerBoundIndex;

		protected float LowerBoundPosition;

		protected float UpperBoundPosition;

		protected float LastPosition;

		protected static readonly int MainTexturePropertyID;

		[SerializeField]
		protected SpriteRenderer patternSpriteRenderer;

		private Material _patternMaterial;

		protected void Start()
		{
		}

		public virtual void InitializePool(TEntry prefab, TEntry selfPrefab, TEntry overlayPrefab, List<TRecordData> leaderboardRecordData, UnityAction overlayAction)
		{
		}

		public virtual void ActivateLeaderboard()
		{
		}

		public override void ClearContentItems()
		{
		}

		protected void RefreshVisibleItems()
		{
		}

		protected void ActivateItem(int index, bool isFirst)
		{
		}

		protected virtual void InitializeEntry(TEntry entry, int index, bool isSelf)
		{
		}

		protected void ReleaseEntry(TEntry entry)
		{
		}

		protected virtual Vector3 CalculateOverlayPosition()
		{
			return default(Vector3);
		}

		protected Vector3 CalculateItemPosition(int index)
		{
			return default(Vector3);
		}

		protected virtual void OnMouseDrag()
		{
		}

		protected void UpdateEntries()
		{
		}

		protected virtual void LateUpdate()
		{
		}

		protected virtual void OnDestroy()
		{
		}

		public virtual void CenterSelfEntry()
		{
		}

		public virtual void CenterElement(ScrollElement element)
		{
		}

		protected Vector3 CalculateTargetPosition(float height, Vector3 elementPosition)
		{
			return default(Vector3);
		}
	}
}
