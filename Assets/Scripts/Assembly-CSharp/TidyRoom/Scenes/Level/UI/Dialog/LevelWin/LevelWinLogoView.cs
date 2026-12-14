using System;
using DG.Tweening;
using UnityEngine;

namespace TidyRoom.Scenes.Level.UI.Dialog.LevelWin
{
	public class LevelWinLogoView : MonoBehaviour
	{
		[Serializable]
		public class LogoLetter
		{
			public SpriteRenderer Renderer;

			[Tooltip("Nudge on top of the messy layout")]
			public Vector2 MessyOffset;

			public float MessyAngle;

			[Tooltip("Part of the word that drops from the camera (a single whole-word sprite works too); the other letters spawn in the house")]
			public bool InDropWord;
		}

		[Serializable]
		public class WordHopSettings
		{
			public float Duration;

			public float HopHeight;

			[Tooltip("Size at the top of the hop")]
			public float ArcScale;

			[Tooltip("Multiplies how far the stretch and squash go")]
			public float Intensity;

			[Tooltip("Degrees the word tilts at the top of its hop; the sign picks the direction")]
			public float Spin;

			[Tooltip("Sideways distance at the top of the hop; the sign picks the direction")]
			public float Drift;
		}

		[Header("Parts")]
		[SerializeField]
		private SpriteRenderer backgroundHouse;

		[SerializeField]
		private SpriteRenderer dropShadow;

		[Tooltip("Spawning letters appear in this order")]
		[SerializeField]
		private LogoLetter[] letters;

		[Tooltip("Plays the whole animation this many times faster; the durations below are at speed 1")]
		[SerializeField]
		private float speed;

		[Header("Background House Drop")]
		[SerializeField]
		private float houseDropStartScale;

		[SerializeField]
		private float houseDropStartAngle;

		[SerializeField]
		private float houseFadeDuration;

		[SerializeField]
		private float houseFallDuration;

		[SerializeField]
		private Vector2 houseImpactSquash;

		[SerializeField]
		private float houseImpactDuration;

		[SerializeField]
		private float houseBounceScale;

		[SerializeField]
		private float houseBounceUpDuration;

		[SerializeField]
		private float houseBounceDownDuration;

		[SerializeField]
		private Vector2 houseSecondImpactSquash;

		[SerializeField]
		private float houseSettleDuration;

		[Header("Messy Layout")]
		[Tooltip("Letter size before the tidy up, relative to the final size")]
		[SerializeField]
		private float messyLetterScale;

		[Tooltip("Letter positions before the tidy up, relative to the final layout, so they fit inside the house")]
		[SerializeField]
		private Vector2 messyLayoutSpread;

		[SerializeField]
		private Vector2 messyLayoutOffset;

		[Header("Letter Spawn")]
		[Tooltip("Seconds after the house has landed")]
		[SerializeField]
		private float firstSpawnDelay;

		[Tooltip("Seconds between one letter's spawn and the next")]
		[SerializeField]
		private float spawnInterval;

		[Tooltip("Whole spawn: pop up and stretch, drop and squash, then wobble to rest")]
		[SerializeField]
		private float spawnDuration;

		[Tooltip("Letter size when it starts growing, relative to its messy size")]
		[SerializeField]
		private float spawnStartScale;

		[Tooltip("Size at the top of the pop, relative to its messy size")]
		[SerializeField]
		private float spawnPeakScale;

		[SerializeField]
		private Vector2 spawnStretch;

		[SerializeField]
		private Vector2 spawnSquash;

		[Tooltip("How far the letter pops up while growing")]
		[SerializeField]
		private float spawnHopHeight;

		[Tooltip("Degrees the letter tilts as it pops; the direction alternates letter by letter")]
		[SerializeField]
		private float spawnWobbleAngle;

		[Tooltip("Share of the spawn spent growing, then squashing; the rest settles")]
		[SerializeField]
		private Vector2 spawnPhaseSplit;

		[SerializeField]
		private float spawnSettleOvershoot;

		[Tooltip("Small bounce after the squash, before settling; added on top of the spawn duration")]
		[SerializeField]
		private float spawnReboundDuration;

		[SerializeField]
		private Vector2 spawnReboundStretch;

		[SerializeField]
		private float spawnReboundHopHeight;

		[SerializeField]
		private float spawnFadeDuration;

		[Header("Word Drop")]
		[Tooltip("Seconds after the last letter has finished spawning")]
		[SerializeField]
		private float wordDropDelay;

		[Tooltip("Word size when it starts falling from the camera, relative to its final size; it lands in its final layout")]
		[SerializeField]
		private float wordDropStartScale;

		[Tooltip("Where the word starts, relative to where it lands")]
		[SerializeField]
		private Vector2 wordDropStartOffset;

		[SerializeField]
		private float wordDropStartAngle;

		[SerializeField]
		private float wordFadeDuration;

		[SerializeField]
		private float wordFallDuration;

		[SerializeField]
		private Ease wordFallEase;

		[SerializeField]
		private Vector2 wordImpactSquash;

		[SerializeField]
		private float wordImpactDuration;

		[SerializeField]
		private Vector2 houseHitSquash;

		[SerializeField]
		private float houseHitDuration;

		[Header("Tidy Up")]
		[Tooltip("Seconds after the word has landed")]
		[SerializeField]
		private float tidyDelay;

		[SerializeField]
		private Vector2 anticipationSquash;

		[SerializeField]
		private Vector2 houseAnticipationSquash;

		[SerializeField]
		private float anticipationDuration;

		[SerializeField]
		private float houseSnapDuration;

		[SerializeField]
		private float snapOvershoot;

		[Tooltip("Seconds after the house snaps back when all letters launch")]
		[SerializeField]
		private float snapLaunchDelay;

		[SerializeField]
		private Vector2 snapStretch;

		[SerializeField]
		private Vector2 snapLandSquash;

		[SerializeField]
		private float snapLandDuration;

		[Tooltip("How the spawned letters (TIDY) hop as one word")]
		[SerializeField]
		private WordHopSettings spawnedLettersHop;

		[Tooltip("How the drop word (ROOM) hops as one word")]
		[SerializeField]
		private WordHopSettings dropWordHop;

		[Tooltip("Shadow size before it grows with the letters' fall, relative to its final size")]
		[SerializeField]
		private float dropShadowStartScale;

		[Header("Pack")]
		[SerializeField]
		private Vector2 packSquash;

		[SerializeField]
		private float packSquashDuration;

		[SerializeField]
		private Vector2 packStretch;

		[SerializeField]
		private float packStretchDuration;

		[SerializeField]
		private float packSettleDuration;

		private Vector3 _rootRestScale;

		private Vector3 _houseRestScale;

		private Vector3 _dropShadowRestScale;

		private Vector3[] _letterRestPositions;

		private Vector3[] _letterRestScales;

		private Vector3 _wordCenter;

		private Sequence _sequence;

		private const string LogTag = "[LevelWinLogoView]";

		private void OnValidate()
		{
		}

		private void Awake()
		{
		}

		public void ShowStartState()
		{
		}

		public void Stop()
		{
		}

		public Sequence Play()
		{
			return null;
		}

		private float InsertHouseDrop()
		{
			return 0f;
		}

		private float InsertLetterSpawns(float firstSpawn)
		{
			return 0f;
		}

		private float InsertWordDrop(float start)
		{
			return 0f;
		}

		private void ApplyWordDrop(float t)
		{
		}

		private float InsertTidyUp(float start)
		{
			return 0f;
		}

		private void InsertPack(float start)
		{
		}

		private string SetupError()
		{
			return null;
		}

		private Vector3 MessyPosition(int index)
		{
			return default(Vector3);
		}

		private Vector3 RestCenter(bool dropWord)
		{
			return default(Vector3);
		}

		private Vector3 PreTidyScale(int index)
		{
			return default(Vector3);
		}

		private static Sequence Impact(Transform target, Vector3 restScale, Vector2 squash, float duration)
		{
			return null;
		}

		private static Tween RotateZ(Transform target, float from, float to, float duration)
		{
			return null;
		}

		private static Vector3 Scaled(Vector3 scale, Vector2 factor)
		{
			return default(Vector3);
		}
	}
}
