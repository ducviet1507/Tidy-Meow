using System;
using UnityEngine;

namespace TidyRoom.Scenes.Level.Boosters.MagicWand
{
	[RequireComponent(typeof(TrailRenderer))]
	public class MagicWandRibbonTrail : MagicWandTrail
	{
		private static readonly int MainTexId;

		[Tooltip("Colours across the ribbon's width, from one edge to the other. Each band is as wide as the others; the outer edges fade to transparent.")]
		[SerializeField]
		private Color[] bands;

		[Tooltip("Width at the star, in world units (the star itself is 0.3 across).")]
		[SerializeField]
		private float width;

		[Tooltip("Width along the ribbon, from the star (0) to the tail (1), as a share of width.")]
		[SerializeField]
		private AnimationCurve widthAlongLength;

		[Tooltip("How long a point of the ribbon stays, in seconds: the ribbon's length at a given speed.")]
		[SerializeField]
		private float lifetime;

		[Tooltip("Opacity from the star (0) to the tail (1).")]
		[SerializeField]
		private AnimationCurve alphaAlongLength;

		[Tooltip("The smallest step between the ribbon's points, in world units: smaller is smoother.")]
		[SerializeField]
		private float minVertexDistance;

		[Tooltip("Points are added along the star's path at this spacing in world units, between the spots it is at each frame, so the ribbon stays a curve however fast the star goes.")]
		[SerializeField]
		private float pathPointSpacing;

		private TrailRenderer _trail;

		private Texture2D _bandTexture;

		private Vector3 _last;

		public override bool IsAlive => false;

		public override void Init()
		{
		}

		private void OnDestroy()
		{
		}

		public override void Begin()
		{
		}

		public override void SetWidthScale(float scale)
		{
		}

		public override void AddPathPoints(Func<float, Vector3> path, float from, float to)
		{
		}

		public override void End()
		{
		}

		public override void Kill()
		{
		}

		private Gradient AlphaGradient()
		{
			return null;
		}
	}
}
