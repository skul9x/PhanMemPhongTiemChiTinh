using System;
using System.Data;
using SubSonic.Utilities;

namespace SubSonic
{
	/// <summary>
	/// Summary for the ActiveHelper&lt;T&gt; class
	/// </summary>
	/// <typeparam name="T"></typeparam>
	// Token: 0x0200009B RID: 155
	public static class ActiveHelper<T> where T : RecordBase<T>, new()
	{
		/// <summary>
		/// Given an AbstractRecord object, returns a INSERT QueryCommand object used to generate SQL.
		/// </summary>
		/// <param name="item">The AbstractRecord object</param>
		/// <param name="userName">An optional username to be used if audit fields are present</param>
		/// <returns></returns>
		// Token: 0x060008AA RID: 2218 RVA: 0x00029410 File Offset: 0x00027610
		public static QueryCommand GetInsertCommand(RecordBase<T> item, string userName)
		{
			TableSchema.Table schema = item.GetSchema();
			QueryCommand queryCommand = new QueryCommand(DataService.GetSql(new Query(schema)
			{
				QueryType = QueryType.Insert
			}), schema.Provider.Name);
			queryCommand.ProviderName = schema.Provider.Name;
			foreach (TableSchema.TableColumn tableColumn in schema.Columns)
			{
				if (!tableColumn.AutoIncrement && !tableColumn.IsReadOnly)
				{
					bool flag = true;
					object obj;
					if (Utility.MatchesOne(tableColumn.ColumnName, new string[]
					{
						"CreatedBy",
						"ModifiedBy"
					}))
					{
						obj = userName;
					}
					else if (Utility.MatchesOne(tableColumn.ColumnName, new string[]
					{
						"CreatedOn",
						"ModifiedOn"
					}))
					{
						obj = schema.Provider.Now;
					}
					else if (tableColumn.DataType == DbType.Guid)
					{
						if (!Utility.IsMatch(tableColumn.DefaultSetting, "DEFAULT"))
						{
							obj = item.GetColumnValue<Guid>(tableColumn.ColumnName);
							bool flag2 = Utility.IsMatch(obj.ToString(), Guid.Empty.ToString());
							if (tableColumn.IsNullable && flag2)
							{
								obj = null;
							}
							else if (tableColumn.IsPrimaryKey && flag2)
							{
								obj = Guid.NewGuid();
							}
						}
						else
						{
							obj = null;
							flag = false;
						}
					}
					else
					{
						obj = item.GetColumnValue<object>(tableColumn.ColumnName);
						if (obj != null && tableColumn.DataType == DbType.Boolean)
						{
							if (Utility.IsMatch(obj.ToString(), bool.FalseString))
							{
								obj = 0;
							}
							else if (Utility.IsMatch(obj.ToString(), bool.TrueString))
							{
								obj = 1;
							}
						}
					}
					if (obj == null)
					{
						obj = DBNull.Value;
					}
					if (flag)
					{
						queryCommand.Parameters.Add(tableColumn.ParameterName, obj, tableColumn.DataType);
					}
				}
			}
			return queryCommand;
		}

		/// <summary>
		/// Given an AbstractRecord object, returns a UPDATE QueryCommand object used to generate SQL.
		/// </summary>
		/// <param name="item">The AbstractRecord object</param>
		/// <param name="userName">An optional username to be used if audit fields are present</param>
		/// <returns></returns>
		// Token: 0x060008AB RID: 2219 RVA: 0x00029638 File Offset: 0x00027838
		public static QueryCommand GetUpdateCommand(RecordBase<T> item, string userName)
		{
			TableSchema.Table schema = item.GetSchema();
			Query query = new Query(schema);
			query.QueryType = QueryType.Update;
			string updateSql = DataService.Providers[schema.Provider.Name].GetUpdateSql(query, item.DirtyColumns);
			QueryCommand queryCommand = new QueryCommand(updateSql, schema.Provider.Name);
			queryCommand.ProviderName = schema.Provider.Name;
			bool flag = false;
			bool flag2 = false;
			foreach (TableSchema.TableColumn tableColumn in item.DirtyColumns)
			{
				if (!tableColumn.IsReadOnly)
				{
					object obj;
					if (Utility.IsMatch(tableColumn.ColumnName, "ModifiedBy"))
					{
						obj = userName;
						flag = true;
					}
					else if (Utility.IsMatch(tableColumn.ColumnName, "ModifiedOn"))
					{
						obj = schema.Provider.Now;
						flag2 = true;
					}
					else if (tableColumn.DataType == DbType.Guid)
					{
						obj = item.GetColumnValue<Guid>(tableColumn.ColumnName);
						if (tableColumn.IsNullable && Utility.IsMatch(obj.ToString(), Guid.Empty.ToString()))
						{
							obj = null;
						}
					}
					else
					{
						obj = item.GetColumnValue<object>(tableColumn.ColumnName);
					}
					if (obj == null)
					{
						obj = DBNull.Value;
					}
					queryCommand.Parameters.Add(tableColumn.ParameterName, obj, tableColumn.DataType);
				}
			}
			if (schema.Columns.Contains("ModifiedOn") && !flag2)
			{
				string parameterName = schema.Provider.GetParameterPrefix() + "ModifiedOn";
				if (!queryCommand.Parameters.Contains(parameterName))
				{
					queryCommand.Parameters.Add(parameterName, schema.Provider.Now, DbType.DateTime);
				}
			}
			if (schema.Columns.Contains("ModifiedBy") && !flag)
			{
				string parameterName2 = schema.Provider.GetParameterPrefix() + "ModifiedBy";
				if (!queryCommand.Parameters.Contains(parameterName2))
				{
					queryCommand.Parameters.Add(parameterName2, userName, DbType.String);
				}
			}
			if (queryCommand.Parameters.Count == 0)
			{
				return null;
			}
			foreach (TableSchema.TableColumn tableColumn2 in schema.PrimaryKeys)
			{
				queryCommand.Parameters.Add(tableColumn2.ParameterName, item.GetColumnValue<object>(tableColumn2.ColumnName), tableColumn2.DataType);
			}
			return queryCommand;
		}

		/// <summary>
		/// Given an AbstractRecord object, returns a SELECT QueryCommand object used to generate SQL.
		/// </summary>
		/// <param name="item">The AbstractRecord object</param>
		/// <returns></returns>
		// Token: 0x060008AC RID: 2220 RVA: 0x000298C4 File Offset: 0x00027AC4
		public static QueryCommand GetSelectCommand(RecordBase<T> item)
		{
			return DataService.BuildCommand(new Query(item.GetSchema())
			{
				QueryType = QueryType.Select
			});
		}

		/// <summary>
		/// Deletes underlying persisted records with the specified column name/value combination.
		/// </summary>
		/// <param name="columnName">Name of the database column</param>
		/// <param name="oValue">The value to match for record deletes</param>
		/// <param name="userName">An optional username to be used if audit fields are present</param>
		/// <returns></returns>
		// Token: 0x060008AD RID: 2221 RVA: 0x000298EC File Offset: 0x00027AEC
		public static int Delete(string columnName, object oValue, string userName)
		{
			int result = 0;
			T t = Activator.CreateInstance<T>();
			TableSchema.Table schema = t.GetSchema();
			bool flag = schema.Columns.Contains("Deleted");
			bool flag2 = schema.Columns.Contains("IsDeleted");
			bool flag3 = schema.Columns.Contains("ModifiedBy");
			bool flag4 = schema.Columns.Contains("ModifiedOn");
			if (flag || flag2)
			{
				Query query = new Query(schema);
				if (flag)
				{
					query.AddUpdateSetting("Deleted", true);
				}
				if (flag2)
				{
					query.AddUpdateSetting("IsDeleted", true);
				}
				if (flag3 && !string.IsNullOrEmpty(userName))
				{
					query.AddUpdateSetting("ModifiedBy", userName);
				}
				if (flag4)
				{
					query.AddUpdateSetting("ModifiedOn", schema.Provider.Now);
				}
				query.AddWhere(columnName, oValue);
				query.Execute();
			}
			else
			{
				result = ActiveHelper<T>.DestroyByParameter(columnName, oValue);
			}
			return result;
		}

		/// <summary>
		/// Deletes the record in the table, even if it contains Deleted or IsDeleted flag columns
		/// </summary>
		/// <param name="columnName">The name of the column that whose value will be evaluated for deletion</param>
		/// <param name="oValue">The value that will be compared against columnName to determine deletion</param>
		/// <returns>Number of rows affected by the operation</returns>
		// Token: 0x060008AE RID: 2222 RVA: 0x000299EC File Offset: 0x00027BEC
		public static int DestroyByParameter(string columnName, object oValue)
		{
			T t = Activator.CreateInstance<T>();
			Query query = new Query(t.GetSchema());
			query.QueryType = QueryType.Delete;
			query.AddWhere(columnName, oValue);
			QueryCommand cmd = DataService.BuildCommand(query);
			return DataService.ExecuteQuery(cmd);
		}

		/// <summary>
		/// Returns a DELETE QueryCommand object to delete the record with
		/// the primary key value matching the passed value
		/// </summary>
		/// <param name="keyID">The primary key record value to match for the delete</param>
		/// <returns></returns>
		// Token: 0x060008AF RID: 2223 RVA: 0x00029A30 File Offset: 0x00027C30
		public static QueryCommand GetDeleteCommand(object keyID)
		{
			T t = Activator.CreateInstance<T>();
			Query query = new Query(t.GetSchema());
			query.QueryType = QueryType.Delete;
			query.AddWhere(query.Schema.PrimaryKey.ColumnName, keyID);
			return DataService.BuildCommand(query);
		}

		/// <summary>
		/// Returns a DELETE QueryCommand object to delete the records with
		/// matching passed column/value criteria
		/// </summary>
		/// <param name="columnName">Name of the column to match</param>
		/// <param name="oValue">Value of column to match</param>
		/// <returns></returns>
		// Token: 0x060008B0 RID: 2224 RVA: 0x00029A7C File Offset: 0x00027C7C
		public static QueryCommand GetDeleteCommand(string columnName, object oValue)
		{
			T t = Activator.CreateInstance<T>();
			TableSchema.Table schema = t.GetSchema();
			TableSchema.TableColumn column = schema.GetColumn("Deleted");
			TableSchema.TableColumn column2 = schema.GetColumn("IsDeleted");
			QueryCommand result;
			if (column != null)
			{
				result = new Update(schema).Set(column).EqualTo(true).Where(columnName).IsEqualTo(oValue).BuildCommand();
			}
			else if (column2 != null)
			{
				result = new Update(schema).Set(column2).EqualTo(true).Where(columnName).IsEqualTo(oValue).BuildCommand();
			}
			else
			{
				Query query = new Query(t.GetSchema());
				query.QueryType = QueryType.Delete;
				query.AddWhere(columnName, oValue);
				result = DataService.BuildCommand(query);
			}
			return result;
		}
	}
}
