using DG.Tweening;
using TidyRoom.Core.Interfaces;
using TidyRoom.Core.Managers;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

namespace TidyRoom.Core.UI.Common
{
	public class CustomButton : MonoBehaviour
	{
		private enum InteractionType
		{
			MOUSE_DOWN = 0,
			MOUSE_UP = 1,
			HOLD = 2
		}

		[SerializeField]
		private Transform buttonRootTransform;

		[SerializeField]
		protected Collider interactionCollider;

		[SerializeField]
		private bool isAnimated;

		[SerializeField]
		private bool silentButton;

		[SerializeField]
		private float scaleDownAmount;

		[SerializeField]
		private float animationDuration;

		[SerializeField]
		private bool isCancelledOnDrag;

		[SerializeField]
		private InteractionType interactionType;

		[FormerlySerializedAs("onClick")]
		[Header("Callbacks")]
		public UnityEvent OnClick;

		private bool _isInteractable;

		private Vector3 _firstClickPosition;

		private int _disabled;

		private int _disabledCache;

		private Vector3 _defaultScale;

		private Tween _scaleMultTween;

		private const float CancelDragDistance = 20f;

		private AudioManager _audioManager;

		public IInteractable InputTransfer;

		public bool IsHold { get; private set; }

		public bool IsEnabled => false;

		protected virtual void Awake()
		{
		}

		private void OnMouseDown()
		{
		}

		private void OnMouseUp()
		{
		}

		private void OnMouseDrag()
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

		public void SetInteractable(bool interactable)
		{
		}

		protected virtual void Interaction()
		{
		}

		protected virtual void Update()
		{
		}

		protected virtual void ScaleDown()
		{
		}

		protected virtual void NormalizeScale()
		{
		}

		public void Reset()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		public void EnableButton()
		{
		}

		public void DisableButton()
		{
		}

		public void ForceEnableButton()
		{
		}

		public void RevokeForceEnableButton()
		{
		}
	}
}
