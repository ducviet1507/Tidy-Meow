using System;
using System.Collections.Generic;
using TidyRoom.Core.Interfaces;
using UnityEngine;

namespace TidyRoom.Core.UI.Common.Scroll
{
	public class HorizontalScrollArea : MonoBehaviour, IInteractable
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
		internal bool isRTL;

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

		public bool IsInteractable => false;

		public void SetInteractable(bool interactable)
		{
		}

		private void Awake()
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

		public virtual void TouchUp()
		{
		}

		public void TouchActive()
		{
		}

		protected virtual void Update()
		{
		}

		protected void GetBounds(out float lowerBound, out float upperBound)
		{
			lowerBound = default(float);
			upperBound = default(float);
		}

		protected virtual float CalculateSpringForce(float posX, float lowerBound, float upperBound)
		{
			return 0f;
		}

		protected virtual float GetRestPosition(float posX, float lowerBound, float upperBound)
		{
			return 0f;
		}

		public void UpdateColliderSize(Vector2 newSize)
		{
		}

		private void FixedUpdate()
		{
		}
	}
}
