using System;
using System.Collections.Generic;
using TidyRoom.Core.Interfaces;
using UnityEngine;

namespace TidyRoom.Core.UI.Common.Scroll
{
	public class VerticalScrollArea : MonoBehaviour, IInteractable
	{
		[Header("References")]
		[SerializeField]
		internal BoxCollider scrollAreaCollider;

		[SerializeField]
		protected Transform scrollTransform;

		[SerializeField]
		internal Transform contentParent;

		[SerializeField]
		internal List<ScrollElement> contentItems;

		[Header("Config")]
		[SerializeField]
		internal float scrollAreaSize;

		[SerializeField]
		internal bool isScrollable;

		[SerializeField]
		protected float damping;

		[SerializeField]
		protected float minVelocity;

		[SerializeField]
		protected float touchSpringForceMultiplier;

		protected const float maxVelocity = 250f;

		[SerializeField]
		protected float springForceMultiplier;

		public float contentGap;

		protected Vector3 contentParentInitialPos;

		protected Vector2 touchStartPos;

		protected Vector2 touchCurrentPos;

		protected float contentSize;

		protected Vector2 velocity;

		protected bool isDragging;

		protected Vector2 upperBoundPos;

		protected Vector2 lowerBoundPos;

		[NonSerialized]
		public bool enableDragging;

		private bool isInteractable;

		private float baseScrollAreaSize;

		private Vector3 baseColliderSize;

		private Vector3 baseColliderCenter;

		public bool IsInteractable => false;

		public void SetInteractable(bool interactable)
		{
		}

		private void Awake()
		{
		}

		public void SetExtraHeight(float extraHeight)
		{
		}

		public virtual void UpdateContentItems(List<ScrollElement> newContentItems)
		{
		}

		public virtual void ClearContentItems()
		{
		}

		public virtual void PositionContentItems()
		{
		}

		protected virtual void OnMouseDown()
		{
		}

		protected virtual void OnMouseUp()
		{
		}

		public void TouchDown()
		{
		}

		public void TouchUp()
		{
		}

		public void TouchActive()
		{
		}

		protected virtual void Update()
		{
		}

		public void UpdateColliderSize(Vector2 newSize)
		{
		}

		private void FixedUpdate()
		{
		}
	}
}
