using System;
using System.Data;
using System.Web.UI.WebControls;
using SubSonic.Utilities;

namespace SubSonic
{
	/// <summary>
	/// Base class for read-only, data-aware objects (Views). 
	/// </summary>
	/// <typeparam name="T"></typeparam>
	// Token: 0x0200003F RID: 63
	[Serializable]
	public abstract class ReadOnlyRecord<T> : RecordBase<T>, IReadOnlyRecord where T : RecordBase<T>, new()
	{
		/// <summary>
		/// Loads a the AbstractRecord by specifying an arbitrary column name and value
		/// as the retrieval criteria
		/// </summary>
		/// <param name="columnName">Name of the column to use as the retrieval key</param>
		/// <param name="paramValue">Value of the column to use as the retrieval criteria</param>
		// Token: 0x060002F0 RID: 752 RVA: 0x0000CBE8 File Offset: 0x0000ADE8
		public void LoadByParam(string columnName, object paramValue)
		{
			base.MarkOld();
			IDataReader dataReader = null;
			try
			{
				dataReader = new Query(RecordBase<T>.BaseSchema).AddWhere(columnName, paramValue).ExecuteReader();
				if (dataReader.Read())
				{
					this.Load(dataReader);
				}
				else
				{
					base.MarkNew();
					base.IsLoaded = false;
				}
			}
			finally
			{
				if (dataReader != null)
				{
					dataReader.Close();
				}
			}
		}

		/// <summary>
		/// Loads the record by fetching the underlying record with the passed value as the primary key
		/// </summary>
		/// <param name="keyID">The primary key value to retrieve the record for</param>
		// Token: 0x060002F1 RID: 753 RVA: 0x0000CC50 File Offset: 0x0000AE50
		public void LoadByKey(object keyID)
		{
			base.MarkOld();
			IDataReader dataReader = null;
			try
			{
				Query query = new Query(RecordBase<T>.BaseSchema).AddWhere(RecordBase<T>.BaseSchema.PrimaryKey.ColumnName, keyID);
				dataReader = query.ExecuteReader();
				if (dataReader.Read())
				{
					this.Load(dataReader);
				}
				else
				{
					base.MarkNew();
					base.IsLoaded = false;
				}
			}
			finally
			{
				if (dataReader != null)
				{
					dataReader.Close();
				}
			}
		}

		/// <summary>
		/// Returns a record for this keyValue
		/// </summary>
		/// <param name="keyValue">Key Value</param>
		/// <returns></returns>
		// Token: 0x060002F2 RID: 754 RVA: 0x0000CCC8 File Offset: 0x0000AEC8
		public static T FetchByID(int keyValue)
		{
			return ReadOnlyRecord<T>.FetchByIdInternal(keyValue);
		}

		/// <summary>
		/// Returns a record for this keyValue
		/// </summary>
		/// <param name="keyValue">Key Value</param>
		/// <returns></returns>
		// Token: 0x060002F3 RID: 755 RVA: 0x0000CCD5 File Offset: 0x0000AED5
		public static T FetchByID(int? keyValue)
		{
			return ReadOnlyRecord<T>.FetchByIdInternal(keyValue);
		}

		/// <summary>
		/// Returns a record for this keyValue
		/// </summary>
		/// <param name="keyValue">Key Value</param>
		/// <returns></returns>
		// Token: 0x060002F4 RID: 756 RVA: 0x0000CCE2 File Offset: 0x0000AEE2
		public static T FetchByID(long keyValue)
		{
			return ReadOnlyRecord<T>.FetchByIdInternal(keyValue);
		}

		/// <summary>
		/// Returns a record for this keyValue
		/// </summary>
		/// <param name="keyValue">Key Value</param>
		/// <returns></returns>
		// Token: 0x060002F5 RID: 757 RVA: 0x0000CCEF File Offset: 0x0000AEEF
		public static T FetchByID(long? keyValue)
		{
			return ReadOnlyRecord<T>.FetchByIdInternal(keyValue);
		}

		/// <summary>
		/// Returns a record for this keyValue
		/// </summary>
		/// <param name="keyValue">Key Value</param>
		/// <returns></returns>
		// Token: 0x060002F6 RID: 758 RVA: 0x0000CCFC File Offset: 0x0000AEFC
		public static T FetchByID(decimal keyValue)
		{
			return ReadOnlyRecord<T>.FetchByIdInternal(keyValue);
		}

		/// <summary>
		/// Returns a record for this keyValue
		/// </summary>
		/// <param name="keyValue">Key Value</param>
		/// <returns></returns>
		// Token: 0x060002F7 RID: 759 RVA: 0x0000CD09 File Offset: 0x0000AF09
		public static T FetchByID(decimal? keyValue)
		{
			return ReadOnlyRecord<T>.FetchByIdInternal(keyValue);
		}

		/// <summary>
		/// Returns a record for this keyValue
		/// </summary>
		/// <param name="keyValue">Key Value</param>
		/// <returns></returns>
		// Token: 0x060002F8 RID: 760 RVA: 0x0000CD16 File Offset: 0x0000AF16
		public static T FetchByID(Guid keyValue)
		{
			return ReadOnlyRecord<T>.FetchByIdInternal(keyValue);
		}

		/// <summary>
		/// Returns a record for this keyValue
		/// </summary>
		/// <param name="keyValue">Key Value</param>
		/// <returns></returns>
		// Token: 0x060002F9 RID: 761 RVA: 0x0000CD23 File Offset: 0x0000AF23
		public static T FetchByID(Guid? keyValue)
		{
			return ReadOnlyRecord<T>.FetchByIdInternal(keyValue);
		}

		/// <summary>
		/// Returns a record for this keyValue
		/// </summary>
		/// <param name="keyValue">Key Value</param>
		/// <returns></returns>
		// Token: 0x060002FA RID: 762 RVA: 0x0000CD30 File Offset: 0x0000AF30
		public static T FetchByID(string keyValue)
		{
			return ReadOnlyRecord<T>.FetchByIdInternal(keyValue);
		}

		/// <summary>
		/// Returns a record for this keyValue
		/// </summary>
		/// <param name="keyValue">Key Value</param>
		/// <returns></returns>
		// Token: 0x060002FB RID: 763 RVA: 0x0000CD38 File Offset: 0x0000AF38
		private static T FetchByIdInternal(object keyValue)
		{
			if (keyValue == null)
			{
				return default(T);
			}
			T t = Activator.CreateInstance<T>();
			Query query = new Query(RecordBase<T>.BaseSchema).WHERE(RecordBase<T>.BaseSchema.PrimaryKey.ColumnName, Comparison.Equals, keyValue);
			using (IDataReader singleRecordReader = DataService.GetSingleRecordReader(query.BuildSelectCommand()))
			{
				if (singleRecordReader.Read())
				{
					t.Load(singleRecordReader);
				}
				singleRecordReader.Close();
			}
			if (!t._isNew && t.IsLoaded)
			{
				return t;
			}
			return default(T);
		}

		/// <summary>
		/// Returns all records for this table
		/// </summary>
		/// <returns>IDataReader</returns>
		// Token: 0x060002FC RID: 764 RVA: 0x0000CDE8 File Offset: 0x0000AFE8
		public static IDataReader FetchAll()
		{
			Query query = new Query(RecordBase<T>.BaseSchema);
			ReadOnlyRecord<T>.CheckLogicalDelete(query);
			return DataService.GetReader(query.BuildSelectCommand());
		}

		/// <summary>
		/// Returns all records for this table, ordered
		/// </summary>
		/// <returns>Generic Typed List</returns>
		/// <param name="orderBy">OrderBy object used to specify sort behavior</param>
		// Token: 0x060002FD RID: 765 RVA: 0x0000CE14 File Offset: 0x0000B014
		public static IDataReader FetchAll(OrderBy orderBy)
		{
			Query query = new Query(RecordBase<T>.BaseSchema);
			query.OrderBy = orderBy;
			ReadOnlyRecord<T>.CheckLogicalDelete(query);
			return DataService.GetReader(query.BuildSelectCommand());
		}

		/// <summary>
		/// Returns all records for the given column/parameter, ordered by the passed in orderBy
		/// The expression for this is always "column=parameter"
		/// </summary>
		/// <param name="columnName">Name of the column to use in parmeter statement</param>
		/// <param name="oValue">Value of the column</param>
		/// <param name="orderBy">Ordering of results</param>
		/// <returns>IDataReader</returns>
		// Token: 0x060002FE RID: 766 RVA: 0x0000CE44 File Offset: 0x0000B044
		public static IDataReader FetchByParameter(string columnName, object oValue, OrderBy orderBy)
		{
			Query query = new Query(RecordBase<T>.BaseSchema);
			query.OrderBy = orderBy;
			query.AddWhere(columnName, oValue);
			ReadOnlyRecord<T>.CheckLogicalDelete(query);
			return DataService.GetReader(query.BuildSelectCommand());
		}

		/// <summary>
		/// Returns all records for the given column/parameter
		/// The expression for this is always "column=parameter"
		/// </summary>
		/// <param name="columnName">The name of the column, as defined in the database</param>
		/// <param name="oValue">The value to match when fetching</param>
		/// <returns>IDataReader</returns>
		// Token: 0x060002FF RID: 767 RVA: 0x0000CE80 File Offset: 0x0000B080
		public static IDataReader FetchByParameter(string columnName, object oValue)
		{
			Query query = new Query(RecordBase<T>.BaseSchema);
			query.AddWhere(columnName, oValue);
			ReadOnlyRecord<T>.CheckLogicalDelete(query);
			return DataService.GetReader(query.BuildSelectCommand());
		}

		/// <summary>
		/// Returns all records for the given column, comparison operator, and parameter
		/// This overload is used for queries that don't use and '=' operator, i.e. IS, IS NOT, etc.
		/// </summary>
		/// <param name="columnName">The name of the column, as defined in the database</param>
		/// <param name="comparison">The comparison operator used for the query</param>
		/// <param name="oValue">The value to match when fetching</param>
		/// <returns>IDataReader</returns>
		// Token: 0x06000300 RID: 768 RVA: 0x0000CEB4 File Offset: 0x0000B0B4
		public static IDataReader FetchByParameter(string columnName, Comparison comparison, object oValue)
		{
			Query query = new Query(RecordBase<T>.BaseSchema);
			query.AddWhere(columnName, comparison, oValue);
			ReadOnlyRecord<T>.CheckLogicalDelete(query);
			return DataService.GetReader(query.BuildSelectCommand());
		}

		/// <summary>
		/// Returns all records for the given column, comparison operator, and parameter
		/// in the order specified with the OrderBy parameter.
		/// This overload is used for queries that don't use and '=' operator, i.e. IS, IS NOT, etc,
		/// </summary>
		/// <param name="columnName">The name of the column, as defined in the database</param>
		/// <param name="comparison">The comparison operator used for the query</param>
		/// <param name="oValue">The value to match when fetching</param>
		/// <param name="orderBy">An OrderBy object used determine the order of results</param>
		/// <returns>IDataReader</returns>
		// Token: 0x06000301 RID: 769 RVA: 0x0000CEE8 File Offset: 0x0000B0E8
		public static IDataReader FetchByParameter(string columnName, Comparison comparison, object oValue, OrderBy orderBy)
		{
			Query query = new Query(RecordBase<T>.BaseSchema);
			query.AddWhere(columnName, comparison, oValue);
			query.OrderBy = orderBy;
			ReadOnlyRecord<T>.CheckLogicalDelete(query);
			return DataService.GetReader(query.BuildSelectCommand());
		}

		/// <summary>
		/// Returns all records for the given Query object
		/// </summary>
		/// <param name="query">Query for complex records</param>
		/// <returns>Generic Typed List</returns>
		// Token: 0x06000302 RID: 770 RVA: 0x0000CF22 File Offset: 0x0000B122
		public static IDataReader FetchByQuery(Query query)
		{
			ReadOnlyRecord<T>.CheckLogicalDelete(query);
			return DataService.GetReader(query.BuildSelectCommand());
		}

		/// <summary>
		/// Uses the passed-in object as a parameter set. Does not use the created/modified fields
		/// </summary>
		/// <param name="item">The item.</param>
		/// <returns></returns>
		// Token: 0x06000303 RID: 771 RVA: 0x0000CF35 File Offset: 0x0000B135
		public static IDataReader Find(T item)
		{
			return ReadOnlyRecord<T>.Find(item, null);
		}

		/// <summary>
		/// Finds the specified item by building a SELECT query with conditions matching
		/// the values of the properties on the AbstractRecord object to the columns
		/// on the corresponding database table 
		/// </summary>
		/// <param name="item">The AbstractRecord derived type</param>
		/// <param name="orderBy">The OrberBy object used to return results</param>
		/// <returns></returns>
		// Token: 0x06000304 RID: 772 RVA: 0x0000CF40 File Offset: 0x0000B140
		public static IDataReader Find(T item, OrderBy orderBy)
		{
			Query query = new Query(RecordBase<T>.BaseSchema);
			ReadOnlyRecord<T>.CheckLogicalDelete(query);
			foreach (TableSchema.TableColumn tableColumn in RecordBase<T>.BaseSchema.Columns)
			{
				string columnName = tableColumn.ColumnName;
				object columnValue = item.GetColumnValue<object>(columnName);
				if (!Utility.IsAuditField(columnName))
				{
					object obj = string.Empty;
					switch (tableColumn.DataType)
					{
					case DbType.Boolean:
						obj = false;
						break;
					case DbType.Currency:
					case DbType.Decimal:
					case DbType.Double:
					case DbType.Int16:
					case DbType.Int32:
						obj = 0;
						break;
					case DbType.Date:
					case DbType.DateTime:
						obj = new DateTime(1900, 1, 1);
						break;
					case DbType.Guid:
						obj = Guid.Empty;
						break;
					}
					if (columnValue != null && !columnValue.Equals(obj))
					{
						query.AddWhere(columnName, columnValue);
					}
				}
			}
			if (orderBy != null)
			{
				query.OrderBy = orderBy;
			}
			return DataService.GetReader(query.BuildSelectCommand());
		}

		/// <summary>
		/// Return a new Query object based on the underlying TableSchema.Table type of the record
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000305 RID: 773 RVA: 0x0000D068 File Offset: 0x0000B268
		public static Query Query()
		{
			Activator.CreateInstance<T>();
			return new Query(RecordBase<T>.table);
		}

		/// <summary>
		/// Gets the select command used to retrieve the AbstractRecord object.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000306 RID: 774 RVA: 0x0000D07A File Offset: 0x0000B27A
		public QueryCommand GetSelectCommand()
		{
			return ActiveHelper<T>.GetSelectCommand(this);
		}

		/// <summary>
		/// If this object has a logical delete column, this method will append in the required parameter to avoid returning
		/// deleted records
		/// </summary>
		/// <param name="q">The q.</param>
		// Token: 0x06000307 RID: 775 RVA: 0x0000D082 File Offset: 0x0000B282
		internal static void CheckLogicalDelete(Query q)
		{
			q.CheckLogicalDelete();
		}

		/// <summary>
		/// Returns an ordered ListItemCollection for use with DropDowns, RadioButtonLists, and CheckBoxLists
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000308 RID: 776 RVA: 0x0000D08C File Offset: 0x0000B28C
		public static ListItemCollection GetListItems()
		{
			string columnName = RecordBase<T>.BaseSchema.Descriptor.ColumnName;
			return ReadOnlyRecord<T>.GetListItems(columnName);
		}

		/// <summary>
		/// Returns an ordered ListItemCollection for use with DropDowns, RadioButtonLists, and CheckBoxLists
		/// </summary>
		/// <param name="textColumn">The name of the column which should be used as the text value column</param>
		/// <returns></returns>
		// Token: 0x06000309 RID: 777 RVA: 0x0000D0B0 File Offset: 0x0000B2B0
		public static ListItemCollection GetListItems(string textColumn)
		{
			ListItemCollection listItemCollection = new ListItemCollection();
			string columnName = RecordBase<T>.BaseSchema.PrimaryKey.ColumnName;
			string columnName2 = RecordBase<T>.BaseSchema.GetColumn(textColumn).ColumnName;
			using (IDataReader dataReader = new Query(RecordBase<T>.BaseSchema)
			{
				SelectList = columnName + "," + columnName2,
				OrderBy = OrderBy.Asc(columnName2)
			}.ExecuteReader())
			{
				while (dataReader.Read())
				{
					ListItem item = new ListItem(dataReader[1].ToString(), dataReader[0].ToString());
					listItemCollection.Add(item);
				}
				dataReader.Close();
			}
			return listItemCollection;
		}
	}
}
