using System;
using System.Collections.Generic;
using System.Configuration.Provider;
using System.Data;
using System.Reflection;
using System.Text.RegularExpressions;
using SubSonic.Utilities;

namespace SubSonic
{
	/// <summary>
	/// A class which wraps an inline SQL call
	/// </summary>
	// Token: 0x02000064 RID: 100
	public class InlineQuery
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.InlineQuery" /> class.
		/// Warning: This method assumes the default provider is intended.
		/// Call InlineQuery(string providerName) if this is not the case.
		/// </summary>
		// Token: 0x06000534 RID: 1332 RVA: 0x00019E36 File Offset: 0x00018036
		public InlineQuery()
		{
			this.command = new QueryCommand(string.Empty, DataService.Provider.Name);
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.InlineQuery" /> class.
		/// </summary>
		/// <param name="providerName">Name of the provider.</param>
		// Token: 0x06000535 RID: 1333 RVA: 0x00019E58 File Offset: 0x00018058
		public InlineQuery(string providerName)
		{
			this.command = new QueryCommand(string.Empty, providerName);
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.InlineQuery" /> class.
		/// </summary>
		/// <param name="dataProvider">The data provider.</param>
		// Token: 0x06000536 RID: 1334 RVA: 0x00019E71 File Offset: 0x00018071
		public InlineQuery(ProviderBase dataProvider)
		{
			this.command = new QueryCommand(string.Empty, dataProvider.Name);
		}

		/// <summary>
		/// Executes the specified SQL.
		/// </summary>
		/// <param name="sql">The SQL.</param>
		// Token: 0x06000537 RID: 1335 RVA: 0x00019E8F File Offset: 0x0001808F
		public void Execute(string sql)
		{
			this.Execute(sql, new object[0]);
		}

		/// <summary>
		/// Executes the specified SQL.
		/// </summary>
		/// <param name="sql">The SQL.</param>
		/// <param name="values">The values.</param>
		// Token: 0x06000538 RID: 1336 RVA: 0x00019E9E File Offset: 0x0001809E
		public void Execute(string sql, params object[] values)
		{
			DataService.ExecuteQuery(this.GetCommand(sql, values));
		}

		/// <summary>
		/// Executes the scalar.
		/// </summary>
		/// <typeparam name="TResult">The type of the result.</typeparam>
		/// <param name="sql">The SQL.</param>
		/// <returns></returns>
		// Token: 0x06000539 RID: 1337 RVA: 0x00019EAE File Offset: 0x000180AE
		public TResult ExecuteScalar<TResult>(string sql)
		{
			return this.ExecuteScalar<TResult>(sql, new object[0]);
		}

		/// <summary>
		/// Executes the scalar.
		/// </summary>
		/// <typeparam name="TResult">The type of the result.</typeparam>
		/// <param name="sql">The SQL.</param>
		/// <param name="values">The values.</param>
		/// <returns></returns>
		// Token: 0x0600053A RID: 1338 RVA: 0x00019EC0 File Offset: 0x000180C0
		public TResult ExecuteScalar<TResult>(string sql, params object[] values)
		{
			object value = DataService.ExecuteScalar(this.GetCommand(sql, values));
			return (TResult)((object)Utility.ChangeType(value, typeof(TResult)));
		}

		/// <summary>
		/// Executes the typed list.
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <param name="sql">The SQL.</param>
		/// <returns></returns>
		// Token: 0x0600053B RID: 1339 RVA: 0x00019EF2 File Offset: 0x000180F2
		public List<T> ExecuteTypedList<T>(string sql) where T : new()
		{
			return this.ExecuteTypedList<T>(sql, new object[0]);
		}

		/// <summary>
		/// Executes the typed list.
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <param name="sql">The SQL.</param>
		/// <param name="values">The values.</param>
		/// <returns></returns>
		// Token: 0x0600053C RID: 1340 RVA: 0x00019F04 File Offset: 0x00018104
		public List<T> ExecuteTypedList<T>(string sql, params object[] values) where T : new()
		{
			QueryCommand cmd = this.GetCommand(sql, values);
			List<T> list = new List<T>();
			Type typeFromHandle = typeof(T);
			IDataReader reader;
			try
			{
				reader = DataService.GetReader(cmd);
			}
			catch (Exception ex)
			{
				SqlQueryException ex2 = new SqlQueryException(ex.Message);
				throw ex2;
			}
			if (reader != null)
			{
				using (reader)
				{
					if (typeFromHandle is IActiveRecord)
					{
						while (reader.Read())
						{
							T t = (default(T) == null) ? Activator.CreateInstance<T>() : default(T);
							IActiveRecord activeRecord = (IActiveRecord)((object)t);
							activeRecord.Load(reader);
							list.Add(t);
						}
					}
					else
					{
						typeFromHandle.GetProperties();
						while (reader.Read())
						{
							T t2 = (default(T) == null) ? Activator.CreateInstance<T>() : default(T);
							for (int i = 0; i < reader.FieldCount; i++)
							{
								PropertyInfo property = typeFromHandle.GetProperty(reader.GetName(i));
								if (property != null && !DBNull.Value.Equals(reader.GetValue(i)))
								{
									property.SetValue(t2, reader.GetValue(i), null);
								}
							}
							list.Add(t2);
						}
					}
					reader.Close();
				}
			}
			return list;
		}

		/// <summary>
		/// Executes as collection.
		/// </summary>
		/// <typeparam name="ListType">The type of the ist type.</typeparam>
		/// <param name="sql">The SQL.</param>
		/// <returns></returns>
		// Token: 0x0600053D RID: 1341 RVA: 0x0001A074 File Offset: 0x00018274
		public virtual ListType ExecuteAsCollection<ListType>(string sql) where ListType : IAbstractList, new()
		{
			return this.ExecuteAsCollection<ListType>(sql, new object[0]);
		}

		/// <summary>
		/// Executes as collection.
		/// </summary>
		/// <typeparam name="ListType">The type of the ist type.</typeparam>
		/// <param name="sql">The SQL.</param>
		/// <param name="values">The values.</param>
		/// <returns></returns>
		// Token: 0x0600053E RID: 1342 RVA: 0x0001A084 File Offset: 0x00018284
		public virtual ListType ExecuteAsCollection<ListType>(string sql, params object[] values) where ListType : IAbstractList, new()
		{
			QueryCommand cmd = this.GetCommand(sql, values);
			ListType result = (default(ListType) == null) ? Activator.CreateInstance<ListType>() : default(ListType);
			try
			{
				IDataReader reader = DataService.GetReader(cmd);
				result.LoadAndCloseReader(reader);
			}
			catch (Exception ex)
			{
				SqlQueryException ex2 = new SqlQueryException(ex.Message);
				throw ex2;
			}
			return result;
		}

		/// <summary>
		/// Executes the reader.
		/// </summary>
		/// <param name="sql">The SQL.</param>
		/// <returns></returns>
		// Token: 0x0600053F RID: 1343 RVA: 0x0001A0F8 File Offset: 0x000182F8
		public IDataReader ExecuteReader(string sql)
		{
			return this.ExecuteReader(sql, new object[0]);
		}

		/// <summary>
		/// Executes the reader.
		/// </summary>
		/// <param name="sql">The SQL.</param>
		/// <param name="values">The values.</param>
		/// <returns></returns>
		// Token: 0x06000540 RID: 1344 RVA: 0x0001A108 File Offset: 0x00018308
		public IDataReader ExecuteReader(string sql, params object[] values)
		{
			return DataService.GetReader(this.GetCommand(sql, values));
		}

		/// <summary>
		/// Gets the command.
		/// </summary>
		/// <param name="sql">The SQL.</param>
		/// <returns></returns>
		// Token: 0x06000541 RID: 1345 RVA: 0x0001A124 File Offset: 0x00018324
		public QueryCommand GetCommand(string sql)
		{
			return this.GetCommand(sql, new object[0]);
		}

		/// <summary>
		/// Gets the command.
		/// </summary>
		/// <param name="sql">The SQL.</param>
		/// <param name="values">The values.</param>
		/// <returns></returns>
		// Token: 0x06000542 RID: 1346 RVA: 0x0001A133 File Offset: 0x00018333
		public QueryCommand GetCommand(string sql, params object[] values)
		{
			if (this.command == null)
			{
				this.command = new QueryCommand(sql, DataService.Provider.Name);
			}
			this.command.CommandSql = sql;
			if (values.Length > 0)
			{
				this.LoadCommandParams(sql, values);
			}
			return this.command;
		}

		// Token: 0x06000543 RID: 1347 RVA: 0x0001A174 File Offset: 0x00018374
		private void LoadCommandParams(string sql, object[] values)
		{
			List<string> list = InlineQuery.ParseParameters(sql);
			if (list.Count != values.Length)
			{
				throw new SqlQueryException("The parameter count doesn't match up with the values entered - this could be our fault with our parser; please check the list to make sure the count adds up, and if it does, please add some spacing around the parameters in the list");
			}
			int num = 0;
			foreach (string parameterName in list)
			{
				this.command.Parameters.Add(parameterName, values[num]);
				num++;
			}
		}

		// Token: 0x06000544 RID: 1348 RVA: 0x0001A1F4 File Offset: 0x000183F4
		private static List<string> ParseParameters(string sql)
		{
			List<string> list = new List<string>();
			Regex regex = new Regex("@\\w*|:\\w*");
			MatchCollection matchCollection = regex.Matches(sql + " ");
			foreach (object obj in matchCollection)
			{
				Match match = (Match)obj;
				list.Add(match.Value);
			}
			return list;
		}

		// Token: 0x040002CA RID: 714
		private QueryCommand command;
	}
}
