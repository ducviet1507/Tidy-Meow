using System;
using System.Runtime.CompilerServices;
using TMPro;
using TidyRoom.Core.Utils.Text;
using UnityEngine;

namespace TidyRoom.Core.UI
{
	public class CountdownTimer : MonoBehaviour
	{
		[SerializeField]
		private TextMeshPro[] minuteTexts;

		[SerializeField]
		private TextMeshPro[] secondTexts;

		[SerializeField]
		private Transform timerParent;

		[SerializeField]
		private TextMeshPro[] longTimeTexts;

		[SerializeField]
		private Transform longTimerParent;

		[SerializeField]
		private TextMeshProOnAnArc[] longTimeTextArcs;

		[SerializeField]
		private Transform finishedTextParent;

		[SerializeField]
		private Transform clockArmRoot;

		[SerializeField]
		private string prefix;

		[SerializeField]
		private string suffix;

		[SerializeField]
		private bool useHours;

		private DateTime _endTime;

		private float _updateInterval;

		private float _nextUpdateTime;

		private int _lastHours;

		private int _lastMinutes;

		private int _lastSeconds;

		private string _lastLongTimeText;

		private bool _isFinished;

		private bool _isCompleted;

		public event Action OnTimerFinished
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

		public void Init(DateTime endTime)
		{
		}

		public void SetCompleted()
		{
		}

		public void SetLastChance()
		{
		}

		private void SetLongTimerText(string text)
		{
		}

		private void SetTimerText(int hours, int minutes, int seconds)
		{
		}

		private void SetTimerText(int minutes, int seconds)
		{
		}

		private void UpdateClockArm(int seconds)
		{
		}

		private void Update()
		{
		}

		private void UpdateTimer()
		{
		}

		private void OnDestroy()
		{
		}
	}
}
