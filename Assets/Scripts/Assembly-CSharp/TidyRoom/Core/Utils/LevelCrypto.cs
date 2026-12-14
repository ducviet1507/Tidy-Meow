using System.Security.Cryptography;

namespace TidyRoom.Core.Utils
{
	public static class LevelCrypto
	{
		public const string FileExtension = ".bytes";

		private const byte FormatVersion = 1;

		private const int HeaderSize = 9;

		private const int IvSize = 16;

		private const int MacSize = 32;

		private const int BlockSize = 16;

		private const int KeySize = 32;

		private const string PlaceholderKeySeed = "TidyRoom placeholder level key - not secret";

		private static readonly byte[] Magic;

		private static byte[] _masterKey;

		private static bool _isRealKey;

		public static bool IsUsingPlaceholderKey => false;

		private static void ProvideKeyTables(ref byte[] tableA, ref byte[] tableB, ref bool isRealKey)
		{
		}

		public static bool HasEncryptedHeader(byte[] data)
		{
			return false;
		}

		public static bool TryReadLevelIndex(byte[] data, out int levelIndex)
		{
			levelIndex = default(int);
			return false;
		}

		public static byte[] Encrypt(int levelIndex, byte[] plaintext)
		{
			return null;
		}

		public static bool TryDecrypt(int levelIndex, byte[] data, out string json)
		{
			json = null;
			return false;
		}

		public static byte[] Encrypt(byte[] masterKey, int levelIndex, byte[] plaintext, byte[] iv)
		{
			return null;
		}

		public static bool TryDecrypt(byte[] masterKey, int levelIndex, byte[] data, out string json)
		{
			json = null;
			return false;
		}

		private static Aes CreateAes(byte[] key, byte[] iv)
		{
			return null;
		}

		private static byte[] DeriveKey(byte[] masterKey, string purpose, int levelIndex)
		{
			return null;
		}

		private static byte[] MasterKey()
		{
			return null;
		}

		private static byte[] Hmac(byte[] key, byte[] data, int offset, int count)
		{
			return null;
		}

		private static bool FixedTimeEquals(byte[] expected, byte[] data, int offset)
		{
			return false;
		}

		private static void WriteInt32LittleEndian(byte[] buffer, int offset, int value)
		{
		}

		private static int ReadInt32LittleEndian(byte[] buffer, int offset)
		{
			return 0;
		}
	}
}
