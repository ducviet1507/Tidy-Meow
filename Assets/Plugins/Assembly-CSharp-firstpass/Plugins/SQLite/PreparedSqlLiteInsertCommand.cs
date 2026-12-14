using System;

namespace Plugins.SQLite
{
	public class PreparedSqlLiteInsertCommand : IDisposable
	{
		internal static readonly IntPtr NullStatement;

		public bool Initialized { get; set; }

		protected SQLiteConnection Connection { get; set; }

		public string CommandText { get; set; }

		protected IntPtr Statement { get; set; }

		internal PreparedSqlLiteInsertCommand(SQLiteConnection conn)
		{
		}

		public int ExecuteNonQuery(object[] source)
		{
			return 0;
		}

		protected virtual IntPtr Prepare()
		{
			return (IntPtr)0;
		}

		public void Dispose()
		{
		}

		private void Dispose(bool disposing)
		{
		}

		~PreparedSqlLiteInsertCommand()
		{
		}
	}
}
