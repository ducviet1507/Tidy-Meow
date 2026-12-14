using TidyRoom.Core.Inventory;
using TidyRoom.Core.Lives;
using TidyRoom.Core.Save;
using TidyRoom.Core.Shop;

namespace TidyRoom.Core.Native.Keychain
{
	public class KeyChain
	{
		public static int CurrentLevel
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public static bool HasNoAds
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static KeyValueData KeyValueData
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static InventoryData Inventory
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static LivesData LivesData
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static PurchaseDataModel PurchaseData
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static string BindGetKeyChainUser()
		{
			return null;
		}

		public static void BindSetKeyChainUser(string userId, string uuid)
		{
		}

		public static void BindDeleteKeyChainUser()
		{
		}

		public static void BindMigrateLegacyData()
		{
		}

		private static void SetValue(string key, string value)
		{
		}

		private static string GetValue(string key, string defaultValue = "")
		{
			return null;
		}

		private static void DeleteValue(string key)
		{
		}

		private static int GetInt(string key, int defaultValue = 0)
		{
			return 0;
		}

		private static bool GetBool(string key, bool defaultValue = false)
		{
			return false;
		}

		private static T GetJson<T>(string key) where T : new()
		{
			return default(T);
		}

		public static void BindSetAll(SaveData userSaveData)
		{
		}

		public static void BindDeleteAll()
		{
		}
	}
}
