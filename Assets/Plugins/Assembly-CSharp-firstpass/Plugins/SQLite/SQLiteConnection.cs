using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;

namespace Plugins.SQLite
{
	public class SQLiteConnection : IDisposable
	{
		public delegate void TraceHandler(string message);

		public delegate void TimeExecutionHandler(TimeSpan executionTime, TimeSpan totalExecutionTime);

		private struct IndexedColumn
		{
			public int Order;

			public string ColumnName;
		}

		private struct IndexInfo
		{
			public string IndexName;

			public string TableName;

			public bool Unique;

			public List<IndexedColumn> Columns;
		}

		public class ColumnInfo
		{
			[Column("name")]
			public string Name { get; set; }

			public int notnull { get; set; }

			public override string ToString()
			{
				return null;
			}
		}

		private bool _open;

		private TimeSpan _busyTimeout;

		private Dictionary<string, TableMapping> _mappings;

		private Dictionary<string, TableMapping> _tables;

		private Stopwatch _sw;

		private TimeSpan _elapsed;

		private int _transactionDepth;

		private Random _rand;

		internal static readonly IntPtr NullHandle;

		private static Dictionary<string, object> syncObjects;

		private static bool _preserveDuringLinkMagic;

		public IntPtr Handle { get; private set; }

		public string DatabasePath { get; private set; }

		public bool Trace { get; set; }

		public bool TimeExecution { get; set; }

		public bool StoreDateTimeAsTicks { get; private set; }

		public object SyncObject => null;

		public TimeSpan BusyTimeout
		{
			get
			{
				return default(TimeSpan);
			}
			set
			{
			}
		}

		public IEnumerable<TableMapping> TableMappings => null;

		public bool IsInTransaction => false;

		public event TraceHandler TraceEvent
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

		public event TimeExecutionHandler TimeExecutionEvent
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

		internal void InvokeTrace(string message)
		{
		}

		internal void InvokeTimeExecution(TimeSpan executionTime, TimeSpan totalExecutionTime)
		{
		}

		public SQLiteConnection(string databasePath, bool storeDateTimeAsTicks = false)
		{
		}

		public SQLiteConnection(string databasePath, SQLiteOpenFlags openFlags, bool storeDateTimeAsTicks = false)
		{
		}

		static SQLiteConnection()
		{
		}

		private void mayCreateSyncObject(string databasePath)
		{
		}

		public void EnableLoadExtension(int onoff)
		{
		}

		private static byte[] GetNullTerminatedUtf8(string s)
		{
			return null;
		}

		public TableMapping GetMapping(Type type, CreateFlags createFlags = CreateFlags.None)
		{
			return null;
		}

		public TableMapping GetMapping<T>()
		{
			return null;
		}

		public int DropTable<T>()
		{
			return 0;
		}

		public int CreateTable<T>(CreateFlags createFlags = CreateFlags.None)
		{
			return 0;
		}

		public int CreateTable(Type ty, CreateFlags createFlags = CreateFlags.None)
		{
			return 0;
		}

		public int CreateIndex(string indexName, string tableName, string[] columnNames, bool unique = false)
		{
			return 0;
		}

		public int CreateIndex(string indexName, string tableName, string columnName, bool unique = false)
		{
			return 0;
		}

		public int CreateIndex(string tableName, string columnName, bool unique = false)
		{
			return 0;
		}

		public int CreateIndex(string tableName, string[] columnNames, bool unique = false)
		{
			return 0;
		}

		public void CreateIndex<T>(Expression<Func<T, object>> property, bool unique = false)
		{
		}

		public List<ColumnInfo> GetTableInfo(string tableName)
		{
			return null;
		}

		private void MigrateTable(TableMapping map)
		{
		}

		protected virtual SQLiteCommand NewCommand()
		{
			return null;
		}

		public SQLiteCommand CreateCommand(string cmdText, params object[] ps)
		{
			return null;
		}

		public int Execute(string query, params object[] args)
		{
			return 0;
		}

		public T ExecuteScalar<T>(string query, params object[] args)
		{
			return default(T);
		}

		public List<T> Query<T>(string query, params object[] args) where T : new()
		{
			return null;
		}

		public IEnumerable<T> DeferredQuery<T>(string query, params object[] args) where T : new()
		{
			return null;
		}

		public List<object> Query(TableMapping map, string query, params object[] args)
		{
			return null;
		}

		public IEnumerable<object> DeferredQuery(TableMapping map, string query, params object[] args)
		{
			return null;
		}

		public TableQuery<T> Table<T>() where T : new()
		{
			return null;
		}

		public T Get<T>(object pk) where T : new()
		{
			return default(T);
		}

		public T Get<T>(Expression<Func<T, bool>> predicate) where T : new()
		{
			return default(T);
		}

		public T Find<T>(object pk) where T : new()
		{
			return default(T);
		}

		public object Find(object pk, TableMapping map)
		{
			return null;
		}

		public T Find<T>(Expression<Func<T, bool>> predicate) where T : new()
		{
			return default(T);
		}

		public void BeginTransaction()
		{
		}

		public string SaveTransactionPoint()
		{
			return null;
		}

		public void Rollback()
		{
		}

		public void RollbackTo(string savepoint)
		{
		}

		private void RollbackTo(string savepoint, bool noThrow)
		{
		}

		public void Release(string savepoint)
		{
		}

		private void DoSavePointExecute(string savepoint, string cmd)
		{
		}

		public void Commit()
		{
		}

		public void RunInTransaction(Action action)
		{
		}

		public void RunInDatabaseLock(Action action)
		{
		}

		public int InsertAll(IEnumerable objects)
		{
			return 0;
		}

		public int InsertAll(IEnumerable objects, string extra)
		{
			return 0;
		}

		public int InsertAll(IEnumerable objects, Type objType)
		{
			return 0;
		}

		public int Insert(object obj)
		{
			return 0;
		}

		public int InsertOrReplace(object obj)
		{
			return 0;
		}

		public int Insert(object obj, Type objType)
		{
			return 0;
		}

		public int InsertOrReplace(object obj, Type objType)
		{
			return 0;
		}

		public int Insert(object obj, string extra)
		{
			return 0;
		}

		public int Insert(object obj, string extra, Type objType)
		{
			return 0;
		}

		public int Update(object obj)
		{
			return 0;
		}

		public int Update(object obj, Type objType)
		{
			return 0;
		}

		public int UpdateAll(IEnumerable objects)
		{
			return 0;
		}

		public int Delete(object objectToDelete)
		{
			return 0;
		}

		public int Delete<T>(object primaryKey)
		{
			return 0;
		}

		public int DeleteAll<T>()
		{
			return 0;
		}

		~SQLiteConnection()
		{
		}

		public void Dispose()
		{
		}

		protected virtual void Dispose(bool disposing)
		{
		}

		public void Close()
		{
		}
	}
}
