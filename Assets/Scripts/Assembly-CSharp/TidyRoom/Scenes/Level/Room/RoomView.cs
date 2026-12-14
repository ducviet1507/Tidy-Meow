using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using DG.Tweening;
using TidyRoom.Core.Utils.Pooling;
using UnityEngine;

namespace TidyRoom.Scenes.Level.Room
{
	public class RoomView : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CRemovePrewarmCamera_003Ed__27 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public UnityEngine.Camera camera;

			public RenderTexture target;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CRemovePrewarmCamera_003Ed__27(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		public const float PixelsPerUnit = 156f;

		private const float DesignWidth = 720f;

		private const float DesignHeight = 1560f;

		private const float MaxZoom = 2f;

		private const float TourMargin = 5f / 78f;

		private const int PrewarmTextureWidth = 256;

		private const int FxAnchorPrewarmCount = 12;

		public Transform Content;

		public SpriteRenderer Background;

		public Transform ItemParent;

		public RoomItemView ItemPrefab;

		private float _roomWidth;

		private float _baseScale;

		private float _zoom;

		private Sequence _tour;

		private FxPool<RoomFxAnchor> _fxAnchors;

		public float Zoom => 0f;

		public float WorldScale => 0f;

		public bool IsTouring => false;

		private static float RoomHeight => 0f;

		public void Build(Sprite background, float playAreaWidth, bool fitHeight)
		{
		}

		public void Clear()
		{
		}

		public void PrewarmTextures()
		{
		}

		[IteratorStateMachine(typeof(_003CRemovePrewarmCamera_003Ed__27))]
		private static IEnumerator RemovePrewarmCamera(UnityEngine.Camera camera, RenderTexture target)
		{
			return null;
		}

		public RoomItemView SpawnItem()
		{
			return null;
		}

		public Vector2 ScreenToRoom(Vector2 screenPosition)
		{
			return default(Vector2);
		}

		public Vector3 RoomToWorld(Vector2 roomPosition)
		{
			return default(Vector3);
		}

		public Vector3 ScreenToWorld(Vector2 screenPosition)
		{
			return default(Vector3);
		}

		public Transform CreateFxAnchor(Vector3 worldPosition, float worldScale = 1f, Transform parent = null)
		{
			return null;
		}

		public void PrewarmFxAnchors()
		{
		}

		public void Pan(Vector2 worldDelta)
		{
		}

		public void ZoomAround(float zoom, Vector3 worldPivot)
		{
		}

		public void PlayTour()
		{
		}

		public void StopTour()
		{
		}

		private void ApplyView()
		{
		}
	}
}
