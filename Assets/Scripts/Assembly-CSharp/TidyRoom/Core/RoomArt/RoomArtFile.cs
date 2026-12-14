using System;
using System.Collections.Generic;
using System.IO;
using Unity.Collections;
using UnityEngine;

namespace TidyRoom.Core.RoomArt
{
	public sealed class RoomArtFile : IDisposable
	{
		public const int Format = 1;

		public const byte KindCategory = 1;

		public const byte KindBackground = 2;

		public const int MaxTextureSize = 2048;

		private const int PrefixBytes = 12;

		private const int MaxHeaderBytes = 4194304;

		private const int BlockSize = 6;

		private const int BlockBytes = 16;

		private FileStream _stream;

		private long _payloadStart;

		private long _payloadLength;

		private Dictionary<string, RoomArtTexture> _items;

		public RoomArtHeader Header { get; private set; }

		public RoomArtTexture Background => null;

		public static int AstcBytes(int width, int height)
		{
			return 0;
		}

		public static bool TryOpen(string path, byte kind, string id, string hash, out RoomArtFile file, out string error)
		{
			file = null;
			error = null;
			return false;
		}

		public static bool TryReadHeader(byte[] raw, byte kind, string id, string hash, out string error)
		{
			error = null;
			return false;
		}

		private static RoomArtHeader ReadHeader(Stream stream, out long payloadStart, out byte kind, out string error)
		{
			payloadStart = default(long);
			kind = default(byte);
			error = null;
			return null;
		}

		private bool Check(byte fileKind, byte kind, string id, string hash, out string error)
		{
			error = null;
			return false;
		}

		private bool CheckTexture(RoomArtTexture texture, out string error)
		{
			error = null;
			return false;
		}

		public static string KindName(byte kind)
		{
			return null;
		}

		public bool TryGetItem(string itemId, out RoomArtTexture item)
		{
			item = null;
			return false;
		}

		public Texture2D LoadTexture(RoomArtTexture texture, ref byte[] buffer, ref NativeArray<byte> native)
		{
			return null;
		}

		public void Dispose()
		{
		}

		private static bool ReadExactly(Stream stream, byte[] target, int count)
		{
			return false;
		}
	}
}
