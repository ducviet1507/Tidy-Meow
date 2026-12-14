using System;
using System.Diagnostics;
using System.Text.RegularExpressions;
using Jint;
using Jint.Native;

namespace TidyRoom.Core.Managers
{
	public sealed class AdFloorScript
	{
		private sealed class RandomSource
		{
			public Random Value;
		}

		private sealed class CallBudget : Constraint
		{
			private readonly Stopwatch _watch;

			public double BudgetMs;

			public void Restart()
			{
			}

			public override void Check()
			{
			}

			public override void Reset()
			{
			}
		}

		public const int Contract = 1;

		public const double CallBudgetMs = 50.0;

		public const double LoadBudgetMs = 1000.0;

		public const int MaxStateBytes = 8192;

		private const int MaxStatements = 100000;

		private const int MaxRecursion = 64;

		private const uint MaxArraySize = 10000u;

		private const long MaxMemoryBytes = 16000000L;

		private const int MaxNoteLength = 40;

		private const int MaxReasonLength = 120;

		private static readonly Regex NameRegex;

		private static readonly Regex NoteRegex;

		public readonly string Name;

		public readonly string Sha256;

		private readonly Engine _engine;

		private readonly JsValue _floor;

		private readonly JsValue _update;

		private readonly CallBudget _budget;

		private readonly RandomSource _random;

		private static bool? _isMemoryLimitSupported;

		public string Hash8 => null;

		public double LastCallMs { get; private set; }

		public bool LastCallTimedOut { get; private set; }

		public bool HasUpdate => false;

		private static bool IsMemoryLimitSupported
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static bool IsMemoryLimited => false;

		public static bool IsAllocationCounted => false;

		private AdFloorScript(string name, string sha256, Engine engine, JsValue floor, JsValue update, CallBudget budget, RandomSource random)
		{
		}

		public static bool IsValidName(string name)
		{
			return false;
		}

		public static bool IsValidSha256(string sha256)
		{
			return false;
		}

		public static string ComputeSha256(byte[] data)
		{
			return null;
		}

		public static string DecodeSource(byte[] data)
		{
			return null;
		}

		public static AdFloorScript Load(byte[] data, string paramsJson, string platform, out string error)
		{
			error = null;
			return null;
		}

		public bool TrySample(string paramsJson, string platform, out string error)
		{
			error = null;
			return false;
		}

		public bool TryCall(AdFloorScriptInput input, string paramsJson, Random random, out AdFloorDecision decision, out string error)
		{
			decision = default(AdFloorDecision);
			error = null;
			return false;
		}

		public bool TryCall(AdFloorScriptInput input, string paramsJson, Random random, string stateJson, out AdFloorDecision decision, out string error)
		{
			decision = default(AdFloorDecision);
			error = null;
			return false;
		}

		private bool TryCall(AdFloorScriptInput input, string paramsJson, Random random, string stateJson, out AdFloorDecision decision, out string error, double budgetMs)
		{
			decision = default(AdFloorDecision);
			error = null;
			return false;
		}

		public bool TryUpdate(AdFloorScriptInput input, string paramsJson, Random random, string stateJson, AdFloorUpdateEvent updateEvent, double budgetMs, out string newStateJson, out string error)
		{
			newStateJson = null;
			error = null;
			return false;
		}

		private JsValue ParseState(string stateJson)
		{
			return null;
		}

		private bool Run(Random random, double budgetMs, Func<string> body, out string error)
		{
			error = null;
			return false;
		}

		private static string ReadResult(JsValue result, out AdFloorDecision decision)
		{
			decision = default(AdFloorDecision);
			return null;
		}

		private static string ReadFloor(double value, double anchor, string note, out AdFloorDecision decision)
		{
			decision = default(AdFloorDecision);
			return null;
		}

		private static Engine CreateEngine(CallBudget budget, bool limitMemory)
		{
			return null;
		}

		private static string Describe(JsValue value)
		{
			return null;
		}

		private static string Describe(Exception exception)
		{
			return null;
		}

		private static string Truncate(string text, int length)
		{
			return null;
		}
	}
}
