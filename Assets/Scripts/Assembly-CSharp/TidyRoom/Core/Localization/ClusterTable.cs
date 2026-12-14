using System.Collections.Generic;
using System.Text;

namespace TidyRoom.Core.Localization
{
	public sealed class ClusterTable
	{
		private sealed class Node
		{
			public readonly Dictionary<char, Node> Children;

			public bool IsCluster;

			public char Code;

			public Dictionary<string, char> Variants;
		}

		private readonly struct Segment
		{
			public readonly int Start;

			public readonly int Length;

			public readonly Node Node;

			public Segment(int start, int length, Node node)
			{
				Start = 0;
				Length = 0;
				Node = null;
			}
		}

		private const char LineBreak = '\u200b';

		private const string Any = "*";

		private const string None = "-";

		private readonly Node _root;

		private readonly List<Segment> _segments;

		public int Count { get; private set; }

		public static ClusterTable Parse(IEnumerable<string> files)
		{
			return null;
		}

		private static string ParseChars(string field)
		{
			return null;
		}

		private static string ParseContext(string field)
		{
			return null;
		}

		private Node Insert(string cluster)
		{
			return null;
		}

		public static bool IsShapedScript(char c)
		{
			return false;
		}

		public static bool ContainsShapedScript(string text)
		{
			return false;
		}

		public string Shape(string text)
		{
			return null;
		}

		public string ShapeReversed(string text)
		{
			return null;
		}

		private static int RunEnd(string text, int start)
		{
			return 0;
		}

		private void AppendRun(string text, int start, int end, StringBuilder builder)
		{
		}

		private int MatchLength(string text, int start, int end, out Node match)
		{
			match = null;
			return 0;
		}

		private char VariantCode(string text, int index, Node node)
		{
			return '\0';
		}

		private string Neighbour(string text, int index, int step)
		{
			return null;
		}

		private static string Reverse(string text)
		{
			return null;
		}
	}
}
