using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace Plugins.SQLite
{
	public class TableQuery<T> : BaseTableQuery, IEnumerable<T>, IEnumerable
	{
		private class CompileResult
		{
			public string CommandText { get; set; }

			public object Value { get; set; }
		}

		private Expression _where;

		private List<Ordering> _orderBys;

		private int? _limit;

		private int? _offset;

		private BaseTableQuery _joinInner;

		private Expression _joinInnerKeySelector;

		private BaseTableQuery _joinOuter;

		private Expression _joinOuterKeySelector;

		private Expression _joinSelector;

		private Expression _selector;

		private bool _deferred;

		public SQLiteConnection Connection { get; private set; }

		public TableMapping Table { get; private set; }

		private TableQuery(SQLiteConnection conn, TableMapping table)
		{
		}

		public TableQuery(SQLiteConnection conn)
		{
		}

		public TableQuery<U> Clone<U>()
		{
			return null;
		}

		public TableQuery<T> Where(Expression<Func<T, bool>> predExpr)
		{
			return null;
		}

		public TableQuery<T> Take(int n)
		{
			return null;
		}

		public TableQuery<T> Skip(int n)
		{
			return null;
		}

		public T ElementAt(int index)
		{
			return default(T);
		}

		public TableQuery<T> Deferred()
		{
			return null;
		}

		public TableQuery<T> OrderBy<U>(Expression<Func<T, U>> orderExpr)
		{
			return null;
		}

		public TableQuery<T> OrderByDescending<U>(Expression<Func<T, U>> orderExpr)
		{
			return null;
		}

		public TableQuery<T> ThenBy<U>(Expression<Func<T, U>> orderExpr)
		{
			return null;
		}

		public TableQuery<T> ThenByDescending<U>(Expression<Func<T, U>> orderExpr)
		{
			return null;
		}

		private TableQuery<T> AddOrderBy<U>(Expression<Func<T, U>> orderExpr, bool asc)
		{
			return null;
		}

		private void AddWhere(Expression pred)
		{
		}

		public TableQuery<TResult> Join<TInner, TKey, TResult>(TableQuery<TInner> inner, Expression<Func<T, TKey>> outerKeySelector, Expression<Func<TInner, TKey>> innerKeySelector, Expression<Func<T, TInner, TResult>> resultSelector)
		{
			return null;
		}

		public TableQuery<TResult> Select<TResult>(Expression<Func<T, TResult>> selector)
		{
			return null;
		}

		private SQLiteCommand GenerateCommand(string selectionList)
		{
			return null;
		}

		private CompileResult CompileExpr(Expression expr, List<object> queryArgs)
		{
			return null;
		}

		private static object ConvertTo(object obj, Type t)
		{
			return null;
		}

		private string CompileNullBinaryExpression(BinaryExpression expression, CompileResult parameter)
		{
			return null;
		}

		private string GetSqlName(Expression expr)
		{
			return null;
		}

		public int Count()
		{
			return 0;
		}

		public int Count(Expression<Func<T, bool>> predExpr)
		{
			return 0;
		}

		public IEnumerator<T> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		public T First()
		{
			return default(T);
		}

		public T FirstOrDefault()
		{
			return default(T);
		}
	}
}
