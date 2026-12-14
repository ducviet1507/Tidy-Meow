using System;
using TidyRoom.Core.Interfaces;
using UnityEngine;
using UnityEngine.Serialization;

namespace TidyRoom.Core.UI
{
	public class BaseDialog : MonoBehaviour, IDialog
	{
		public static Color BlackoutColor;

		[FormerlySerializedAs("rootTransform")]
		public Transform Root;

		public SpriteRenderer Blackout;

		protected Action OnClose;

		protected Vector3 DefaultRootScale;

		protected float? DefaultAlpha;

		public virtual bool OverlayDialog => false;

		protected virtual void Awake()
		{
		}

		protected virtual void ShowAnimation()
		{
		}

		public virtual void Show(bool isInstant = false, Action onClose = null)
		{
		}

		public virtual void Hide()
		{
		}

		public virtual void Close()
		{
		}

		protected virtual void OnDestroy()
		{
		}
	}
}
