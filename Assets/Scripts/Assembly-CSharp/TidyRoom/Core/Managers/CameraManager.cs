using TidyRoom.Core.Units;
using TidyRoom.Scenes.Level.Managers;
using UnityEngine;

namespace TidyRoom.Core.Managers
{
	public class CameraManager : IManagerUnit
	{
		private struct CameraSnapshot
		{
			public float FieldOfView;

			public bool Orthographic;

			public int CullingMask;

			public Quaternion Rotation;

			public Vector3 LocalPosition;

			public float NearClip;

			public float FarClip;

			public Vector3 UiLocalPosition;

			public static CameraSnapshot Capture(Camera main, Camera ui)
			{
				return default(CameraSnapshot);
			}

			public void Apply(Camera main, Camera ui)
			{
			}
		}

		private GameObject _cameraRoot;

		private SceneChangeManager _sceneChangeManager;

		private LevelManager _levelManager;

		private RemoteConfigManager _remoteConfigManager;

		private CameraSnapshot _storedSnapshot;

		private bool _hasStoredSnapshot;

		public static Camera MainCamera { get; private set; }

		public static Camera UICamera { get; private set; }

		public static Transform CameraRoot => null;

		public int Id => 0;

		public static Vector2 UICameraSize => default(Vector2);

		public static Vector2 CameraSize => default(Vector2);

		public void Bind()
		{
		}

		public void Clear()
		{
		}

		public static Vector3 WorldToUI(Vector3 position)
		{
			return default(Vector3);
		}

		public static Vector3 UIToWorld(Vector3 position, float yPosition)
		{
			return default(Vector3);
		}

		public static bool IsPointInBounds(Vector3 position)
		{
			return false;
		}

		public void SwitchToMineQuestCameraSettings()
		{
		}

		public void RestoreCameraSettings()
		{
		}

		private void StoreCameraSettings()
		{
		}
	}
}
