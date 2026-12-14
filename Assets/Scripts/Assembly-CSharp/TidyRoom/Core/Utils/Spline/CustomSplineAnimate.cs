using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Splines;

namespace TidyRoom.Core.Utils.Spline
{
	[AddComponentMenu("Pixel Crush/Custom Spline Animate")]
	[ExecuteInEditMode]
	public class CustomSplineAnimate : SplineComponent
	{
		public enum Method
		{
			Time = 0,
			Speed = 1
		}

		public enum LoopMode
		{
			[InspectorName("Once")]
			Once = 0,
			[InspectorName("Loop Continuous")]
			Loop = 1,
			[InspectorName("Ease In Then Continuous")]
			LoopEaseInOnce = 2,
			[InspectorName("Ping Pong")]
			PingPong = 3
		}

		public enum EasingMode
		{
			[InspectorName("None")]
			None = 0,
			[InspectorName("Ease In Only")]
			EaseIn = 1,
			[InspectorName("Ease Out Only")]
			EaseOut = 2,
			[InspectorName("Ease In-Out")]
			EaseInOut = 3
		}

		public enum AlignmentMode
		{
			[InspectorName("None")]
			None = 0,
			[InspectorName("Spline Element")]
			SplineElement = 1,
			[InspectorName("Spline Object")]
			SplineObject = 2,
			[InspectorName("World Space")]
			World = 3
		}

		[SerializeField]
		[Tooltip("The target spline to follow.")]
		private SplineContainer m_Target;

		[SerializeField]
		[Tooltip("Enable to have the animation start when the GameObject first loads.")]
		private bool m_PlayOnAwake;

		[SerializeField]
		[Tooltip("The loop mode that the animation uses. Loop modes cause the animation to repeat after it finishes. The following loop modes are available:.\nOnce - Traverse the spline once and stop at the end.\nLoop Continuous - Traverse the spline continuously without stopping.\nEase In Then Continuous - Traverse the spline repeatedly without stopping. If Ease In easing is enabled, apply easing to the first loop only.\nPing Pong - Traverse the spline continuously without stopping and reverse direction after an end of the spline is reached.\n")]
		private LoopMode m_LoopMode;

		[SerializeField]
		[Tooltip("The method used to animate the GameObject along the spline.\nTime - The spline is traversed in a given amount of seconds.\nSpeed - The spline is traversed at a given maximum speed.")]
		private Method m_Method;

		[SerializeField]
		[Tooltip("The period of time that it takes for the GameObject to complete its animation along the spline.")]
		private float m_Duration;

		[SerializeField]
		[Tooltip("The speed in meters/second that the GameObject animates along the spline at.")]
		private float m_MaxSpeed;

		[SerializeField]
		[Tooltip("The easing mode used when the GameObject animates along the spline.\nNone - Apply no easing to the animation. The animation speed is linear.\nEase In Only - Apply easing to the beginning of animation.\nEase Out Only - Apply easing to the end of animation.\nEase In-Out - Apply easing to the beginning and end of animation.\n")]
		private EasingMode m_EasingMode;

		[SerializeField]
		[Tooltip("The coordinate space that the GameObject's up and forward axes align to.")]
		private AlignmentMode m_AlignmentMode;

		[SerializeField]
		[Tooltip("Which axis of the GameObject is treated as the forward axis.")]
		private AlignAxis m_ObjectForwardAxis;

		[SerializeField]
		[Tooltip("Which axis of the GameObject is treated as the up axis.")]
		private AlignAxis m_ObjectUpAxis;

		[SerializeField]
		[Tooltip("Normalized distance [0;1] offset along the spline at which the GameObject should be placed when the animation begins.")]
		private float m_StartOffset;

		[NonSerialized]
		private float m_StartOffsetT;

		private bool m_PlayOnAwakeHandledForSession;

		private float m_SplineLength;

		private bool m_Playing;

		private float m_NormalizedTime;

		private float m_ElapsedTime;

		private SplinePath<UnityEngine.Splines.Spline> m_SplinePath;

		private bool m_EndReached;

		internal static readonly string k_EmptyContainerError;

		[Obsolete("Use Container instead.", false)]
		public SplineContainer splineContainer => null;

		public SplineContainer Container
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[Obsolete("Use PlayOnAwake instead.", false)]
		public bool playOnAwake => false;

		public bool PlayOnAwake
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		[Obsolete("Use Loop instead.", false)]
		public LoopMode loopMode => default(LoopMode);

		public LoopMode Loop
		{
			get
			{
				return default(LoopMode);
			}
			set
			{
			}
		}

		[Obsolete("Use AnimationMethod instead.", false)]
		public Method method => default(Method);

		public Method AnimationMethod
		{
			get
			{
				return default(Method);
			}
			set
			{
			}
		}

		[Obsolete("Use Duration instead.", false)]
		public float duration => 0f;

		public float Duration
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		[Obsolete("Use MaxSpeed instead.", false)]
		public float maxSpeed => 0f;

		public float MaxSpeed
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		[Obsolete("Use Easing instead.", false)]
		public EasingMode easingMode => default(EasingMode);

		public EasingMode Easing
		{
			get
			{
				return default(EasingMode);
			}
			set
			{
			}
		}

		[Obsolete("Use Alignment instead.", false)]
		public AlignmentMode alignmentMode => default(AlignmentMode);

		public AlignmentMode Alignment
		{
			get
			{
				return default(AlignmentMode);
			}
			set
			{
			}
		}

		[Obsolete("Use ObjectForwardAxis instead.", false)]
		public AlignAxis objectForwardAxis => default(AlignAxis);

		public AlignAxis ObjectForwardAxis
		{
			get
			{
				return default(AlignAxis);
			}
			set
			{
			}
		}

		[Obsolete("Use ObjectUpAxis instead.", false)]
		public AlignAxis objectUpAxis => default(AlignAxis);

		public AlignAxis ObjectUpAxis
		{
			get
			{
				return default(AlignAxis);
			}
			set
			{
			}
		}

		[Obsolete("Use NormalizedTime instead.", false)]
		public float normalizedTime => 0f;

		public float NormalizedTime
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		[Obsolete("Use ElapsedTime instead.", false)]
		public float elapsedTime => 0f;

		public float ElapsedTime
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float StartOffset
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		internal float StartOffsetT => 0f;

		[Obsolete("Use IsPlaying instead.", false)]
		public bool isPlaying => false;

		public bool IsPlaying => false;

		[Obsolete("Use Updated instead.", false)]
		public event Action<Vector3, Quaternion> onUpdated
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event Action<Vector3, Quaternion> Updated
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event Action Completed
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnValidate()
		{
		}

		internal void RecalculateAnimationParameters()
		{
		}

		private bool IsNullOrEmptyContainer()
		{
			return false;
		}

		public void Play()
		{
		}

		public void Pause()
		{
		}

		public void Restart(bool autoplay)
		{
		}

		public void Update()
		{
		}

		private void CalculateNormalizedTime(float deltaTime)
		{
		}

		private void UpdateEndReached(float previousTime, float currentDuration)
		{
		}

		private void UpdateStartOffsetT()
		{
		}

		private void UpdateTransform()
		{
		}

		private void EvaluatePositionAndRotation(out Vector3 position, out Quaternion rotation)
		{
			position = default(Vector3);
			rotation = default(Quaternion);
		}

		private void CalculateDuration()
		{
		}

		private void CalculateMaxSpeed()
		{
		}

		private void RebuildSplinePath()
		{
		}

		private AlignAxis SetObjectAlignAxis(AlignAxis newValue, ref AlignAxis targetAxis, AlignAxis otherAxis)
		{
			return default(AlignAxis);
		}

		private void OnSplineChange(UnityEngine.Splines.Spline spline, int knotIndex, SplineModification modificationType)
		{
		}

		internal float GetLoopInterpolation(bool offset)
		{
			return 0f;
		}

		private float EaseInQuadratic(float t)
		{
			return 0f;
		}

		private float EaseOutQuadratic(float t)
		{
			return 0f;
		}

		private float EaseInOutQuadratic(float t)
		{
			return 0f;
		}
	}
}
