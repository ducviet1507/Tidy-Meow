using System;
using UnityEngine;

namespace TidyRoom.Scenes.Start.Splash
{
	public abstract class LoadingPanel : MonoBehaviour
	{
		public abstract void Init();

		public abstract void FadeIn(Action onComplete);

		public abstract void FadeOut(float delay = 0f);
	}
}
