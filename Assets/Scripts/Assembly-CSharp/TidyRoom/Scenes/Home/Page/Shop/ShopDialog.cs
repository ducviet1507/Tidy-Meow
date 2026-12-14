using System;
using TidyRoom.Core.UI;
using TidyRoom.Scenes.Level.Managers;
using UnityEngine;

namespace TidyRoom.Scenes.Home.Page.Shop
{
	public class ShopDialog : BaseDialog
	{
		[SerializeField]
		private SpriteRenderer headerBase;

		private LevelManager _levelManager;

		protected override void ShowAnimation()
		{
		}

		protected override void Awake()
		{
		}

		public override void Show(bool isInstant = false, Action onClose = null)
		{
		}

		public override void Hide()
		{
		}
	}
}
