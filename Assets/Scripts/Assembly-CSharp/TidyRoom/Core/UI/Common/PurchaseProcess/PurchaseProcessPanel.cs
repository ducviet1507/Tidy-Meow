using DG.Tweening;
using TMPro;
using TidyRoom.Core.Managers;
using UnityEngine;

namespace TidyRoom.Core.UI.Common.PurchaseProcess
{
	public class PurchaseProcessPanel : MonoBehaviour
	{
		private const string LogTag = "[PurchaseProcessPanel]";

		private const string ConfirmingTerm = "CONFIRMING_PURCHASE";

		[Header("References")]
		[SerializeField]
		private SpriteRenderer _blocker;

		[SerializeField]
		private Transform _content;

		[SerializeField]
		private Transform _rotationAnchor;

		[SerializeField]
		private SpriteRenderer _trail;

		[SerializeField]
		private Transform _character;

		[SerializeField]
		private TextMeshPro _confirmingText;

		[Header("Layout")]
		[SerializeField]
		private float _contentScale;

		[SerializeField]
		private Vector2 _characterOffset;

		[SerializeField]
		private Vector2 _trailOffset;

		[SerializeField]
		private Vector2 _confirmingTextOffset;

		[SerializeField]
		private float _positionZ;

		[Header("Colors")]
		[SerializeField]
		private Color _blockerColor;

		[SerializeField]
		private Color _trailColor;

		[Header("Motion")]
		[SerializeField]
		private float _rotationPeriodSeconds;

		[SerializeField]
		private Ease _rotationEase;

		private static PurchaseProcessPanel _instance;

		private static int _openCount;

		private IAPManager _iapManager;

		private Tween _rotationTween;

		public static void Show(DialogManager dialogManager)
		{
		}

		public static void Hide()
		{
		}

		private void Open()
		{
		}

		private void Close()
		{
		}

		private void OnIndeterminateWaitStarted()
		{
		}

		private void SetConfirmingText()
		{
		}

		private void StartRotation()
		{
		}

		private void KillRotation()
		{
		}

		private void ApplyLayout()
		{
		}

		private void OnDisable()
		{
		}

		private void OnDestroy()
		{
		}
	}
}
