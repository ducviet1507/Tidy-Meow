using System;
using System.Collections.Generic;
using System.Reflection;

namespace Plugins.SQLite
{
	public class TableMapping
	{
		public class Column
		{
			private PropertyInfo _prop;

			public string Name { get; private set; }

			public string PropertyName => null;

			public Type ColumnType { get; private set; }

			public string Collation { get; private set; }

			public bool IsAutoInc { get; private set; }

			public bool IsAutoGuid { get; private set; }

			public bool IsPK { get; private set; }

			public IEnumerable<IndexedAttribute> Indices { get; set; }

			public bool IsNullable { get; private set; }

			public int? MaxStringLength { get; private set; }

			public Column(PropertyInfo prop, CreateFlags createFlags = CreateFlags.None)
			{
			}

			public void SetValue(object obj, object val)
			{
			}

			public object GetValue(object obj)
			{
				return null;
			}
		}

		private Column _autoPk;

		private Column[] _insertColumns;

		private Column[] _insertOrReplaceColumns;

		private PreparedSqlLiteInsertCommand _insertCommand;

		private string _insertCommandExtra;

		public Type MappedType { get; private set; }

		public string TableName { get; private set; }

		public Column[] Columns { get; private set; }

		public Column PK { get; private set; }

		public string GetByPrimaryKeySql { get; private set; }

		public bool HasAutoIncPK { get; private set; }

		public Column[] InsertColumns => null;

		public Column[] InsertOrReplaceColumns => null;

		public TableMapping(Type type, CreateFlags createFlags = CreateFlags.None)
		{
		}

		public void SetAutoIncPK(object obj, long id)
		{
		}

		public Column FindColumnWithPropertyName(string propertyName)
		{
			return null;
		}

		public Column FindColumn(string columnName)
		{
			return null;
		}

		public PreparedSqlLiteInsertCommand GetInsertCommand(SQLiteConnection conn, string extra)
		{
			return null;
		}

		private PreparedSqlLiteInsertCommand CreateInsertCommand(SQLiteConnection conn, string extra)
		{
			return null;
		}

		protected internal void Dispose()
		{
		}
	}
}
