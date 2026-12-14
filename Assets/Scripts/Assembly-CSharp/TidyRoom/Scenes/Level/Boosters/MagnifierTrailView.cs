using System;
using TidyRoom.Scenes.Level.Boosters.MagicWand;
using UnityEngine;

namespace TidyRoom.Scenes.Level.Boosters
{
	public class MagnifierTrailView : MonoBehaviour
	{
		[Tooltip("The head: its renderers (sprites, particle systems) are under it. It is scaled so its main sprite's visible part is headSize across.")]
		[SerializeField]
		private Transform head;

		[Tooltip("The head's main sprite, the one headSize measures.")]
		[SerializeField]
		private SpriteRenderer headSprite;

		[SerializeField]
		private MagicWandTrail ribbon;

		[Tooltip("The head's width in world units (the Magic Wand's star: 0.3).")]
		[SerializeField]
		private float headSize;

		[Tooltip("The share of the main sprite's width its visible shape fills (the rest is transparent margin or faint glow).")]
		[SerializeField]
		private float headShareOfSprite;

		[Tooltip("Turns per second the head spins on its way (0: none; positive: clockwise).")]
		[SerializeField]
		private float headTurnsPerSecond;

		[Tooltip("How much the head breathes in size on its way (0: none; 0.1: 10% bigger and smaller).")]
		[SerializeField]
		private float headPulse;

		[SerializeField]
		private float headPulsePerSecond;

		[Tooltip("The head draws this many orders above the ribbon; its renderers keep their own orders on top.")]
		[SerializeField]
		private int headAboveRibbonOrders;

		private Renderer _ribbonRenderer;

		private Renderer[] _headRenderers;

		private int[] _headOrderOffsets;

		private float _headScale;

		private float _endScale;

		private float _age;

		private bool _reserved;

		private bool _flying;

		public bool IsAlive => false;

		private void Awake()
		{
		}

		private void Update()
		{
		}

		public void Reserve()
		{
		}

		public void Begin(Vector3 position, int layer, int sortingLayerId, int sortingOrder)
		{
		}

		public void SetHeadSorting(int sortingLayerId, int sortingOrder)
		{
		}

		public void MoveAlong(Func<float, Vector3> path, float from, float to)
		{
		}

		public void SetEndScale(float scale)
		{
		}

		public void End()
		{
		}

		public void Kill()
		{
		}
	}
}
