using System;
using Plugins.SQLite;

namespace TidyRoom.Core.Database
{
	public abstract class AbstractDAO
	{
		private class KeyValueRow
		{
			public string Key { get; set; }

			public string Value { get; set; }
		}

		public static readonly string DatabasePath;

		private SQLiteConnection db;

		protected abstract string TableName { get; }

		public void InitializeDatabase()
		{
		}

		public void CloseDatabase()
		{
		}

		public void InitializeTable()
		{
		}

		public string GetWholeDatabase()
		{
			return null;
		}

		public void DeleteAllExcept(string[] keysToKeep)
		{
		}

		public bool HasKey(string key)
		{
			return false;
		}

		public void SetString(string key, string value)
		{
		}

		public string GetString(string key, string defaultValue = "")
		{
			return null;
		}

		public void SetInt(string key, int value)
		{
		}

		public bool TryGetInt(string key, out int value)
		{
			value = default(int);
			return false;
		}

		public void SetLong(string key, long value)
		{
		}

		public bool TryGetLong(string key, out long value)
		{
			value = default(long);
			return false;
		}

		public bool TryGetFloat(string key, out float value)
		{
			value = default(float);
			return false;
		}

		public void SetFloat(string key, float value)
		{
		}

		public void SetBool(string key, bool value)
		{
		}

		public bool TryGetBool(string key, out bool value)
		{
			value = default(bool);
			return false;
		}

		public bool TryGetString(string key, out string value)
		{
			value = null;
			return false;
		}

		public void SetDateTime(string key, DateTime value)
		{
		}

		public bool TryGetDateTime(string key, out DateTime value)
		{
			value = default(DateTime);
			return false;
		}

		public void SetJson<T>(string key, T value)
		{
		}

		public void SetJsonIfChanged<T>(string key, T value, ref string lastJson)
		{
		}

		private static string ToJson<T>(T value)
		{
			return null;
		}

		public bool TryGetJson<T>(string key, out T value)
		{
			value = default(T);
			return false;
		}

		public void Commit()
		{
		}

		private void Upsert(string key, string value)
		{
		}

		private string QueryValue(string key)
		{
			return null;
		}
	}
}
