using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;

namespace SubSonic
{
	/// <summary>
	/// Summary for the ActiveController&lt;ItemType, ListType&gt; class
	/// </summary>
	/// <typeparam name="ItemType">The type of the tem type.</typeparam>
	/// <typeparam name="ListType">The type of the ist type.</typeparam>
	// Token: 0x02000045 RID: 69
	public class ActiveController<ItemType, ListType> where ItemType : AbstractRecord<ItemType>, new() where ListType : List<ItemType>, new()
	{
		/// <summary>
		/// Lists this instance.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000355 RID: 853 RVA: 0x0000E4E8 File Offset: 0x0000C6E8
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public static ListType List()
		{
			Query q = ActiveController<ItemType, ListType>.Query();
			return ActiveController<ItemType, ListType>.List(q);
		}

		/// <summary>
		/// Lists the specified q.
		/// </summary>
		/// <param name="q">The q.</param>
		/// <returns></returns>
		// Token: 0x06000356 RID: 854 RVA: 0x0000E504 File Offset: 0x0000C704
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public static ListType List(Query q)
		{
			ListType result = Activator.CreateInstance<ListType>();
			using (IDataReader dataReader = q.ExecuteReader())
			{
				while (dataReader.Read())
				{
					ItemType item = Activator.CreateInstance<ItemType>();
					item.Load(dataReader);
					result.Add(item);
				}
				dataReader.Close();
			}
			return result;
		}

		/// <summary>
		/// Lists the specified IDataReader.
		/// </summary>
		/// <param name="dataReader">The data reader.</param>
		/// <returns></returns>
		// Token: 0x06000357 RID: 855 RVA: 0x0000E570 File Offset: 0x0000C770
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public static ListType List(IDataReader dataReader)
		{
			ListType result = Activator.CreateInstance<ListType>();
			try
			{
				while (dataReader.Read())
				{
					ItemType item = Activator.CreateInstance<ItemType>();
					item.Load(dataReader);
					result.Add(item);
				}
				dataReader.Close();
			}
			finally
			{
				if (dataReader != null)
				{
					dataReader.Dispose();
				}
			}
			return result;
		}

		/// <summary>
		/// Queries this instance.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000358 RID: 856 RVA: 0x0000E5D4 File Offset: 0x0000C7D4
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public static Query Query()
		{
			ItemType itemType = Activator.CreateInstance<ItemType>();
			Query query = new Query(itemType.GetSchema().TableName);
			query.CheckLogicalDelete();
			return query;
		}

		/// <summary>
		/// Gets the specified key.
		/// </summary>
		/// <param name="key">The key.</param>
		/// <returns></returns>
		// Token: 0x06000359 RID: 857 RVA: 0x0000E608 File Offset: 0x0000C808
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public static ItemType Get(object key)
		{
			ItemType itemType = Activator.CreateInstance<ItemType>();
			TableSchema.Table schema = itemType.GetSchema();
			return ActiveController<ItemType, ListType>.Get(schema.PrimaryKey.ColumnName, key);
		}

		/// <summary>
		/// Gets the specified column name.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <param name="param">The param.</param>
		/// <returns></returns>
		// Token: 0x0600035A RID: 858 RVA: 0x0000E63C File Offset: 0x0000C83C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public static ItemType Get(string columnName, object param)
		{
			ItemType result = Activator.CreateInstance<ItemType>();
			TableSchema.Table schema = result.GetSchema();
			Query query = new Query(schema).WHERE(columnName, param);
			result.LoadAndCloseReader(query.ExecuteReader());
			return result;
		}

		/// <summary>
		/// Saves this object's state to the selected Database.
		/// </summary>
		/// <param name="item">The item.</param>
		/// <param name="userName">Name of the user.</param>
		// Token: 0x0600035B RID: 859 RVA: 0x0000E680 File Offset: 0x0000C880
		public static void Save(ItemType item, string userName)
		{
			TableSchema.Table schema = item.GetSchema();
			QueryCommand queryCommand = item.IsNew ? ActiveController<ItemType, ListType>.GetInsertCommand(item, userName) : ActiveController<ItemType, ListType>.GetUpdateCommand(item, userName);
			if (queryCommand == null)
			{
				return;
			}
			object obj = DataService.ExecuteScalar(queryCommand);
			if (obj != null)
			{
				if (obj.GetType() == typeof(decimal))
				{
					obj = Convert.ToInt32(obj);
				}
				if (!schema.PrimaryKey.AutoIncrement)
				{
					if (schema.PrimaryKey.DataType != DbType.Guid)
					{
						return;
					}
				}
				try
				{
					item.SetColumnValue(schema.PrimaryKey.ColumnName, obj);
				}
				catch
				{
					throw new Exception("No Primary Key is defined for this table. A primary key is required to use SubSonic");
				}
			}
		}

		/// <summary>
		/// Made Public for use with transactions
		/// </summary>
		/// <param name="item">The item.</param>
		/// <param name="userName">Name of the user.</param>
		/// <returns></returns>
		// Token: 0x0600035C RID: 860 RVA: 0x0000E73C File Offset: 0x0000C93C
		public static QueryCommand GetInsertCommand(ItemType item, string userName)
		{
			return ActiveHelper<ItemType>.GetInsertCommand(item, userName);
		}

		/// <summary>
		/// Gets the update command.
		/// </summary>
		/// <param name="item">The item.</param>
		/// <param name="userName">Name of the user.</param>
		/// <returns></returns>
		// Token: 0x0600035D RID: 861 RVA: 0x0000E74A File Offset: 0x0000C94A
		public static QueryCommand GetUpdateCommand(ItemType item, string userName)
		{
			return ActiveHelper<ItemType>.GetUpdateCommand(item, userName);
		}

		/// <summary>
		/// Deletes the specified key ID.
		/// </summary>
		/// <param name="keyID">The key ID.</param>
		// Token: 0x0600035E RID: 862 RVA: 0x0000E758 File Offset: 0x0000C958
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public static void Delete(object keyID)
		{
			ItemType itemType = Activator.CreateInstance<ItemType>();
			ActiveHelper<ItemType>.Delete(itemType.GetSchema().PrimaryKey.ColumnName, keyID, string.Empty);
		}

		/// <summary>
		/// Deletes the specified column name.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <param name="param">The param.</param>
		// Token: 0x0600035F RID: 863 RVA: 0x0000E78E File Offset: 0x0000C98E
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public static void Delete(string columnName, object param)
		{
			Activator.CreateInstance<ItemType>();
			ActiveHelper<ItemType>.Delete(columnName, param, string.Empty);
		}

		/// <summary>
		/// Destroys the specified key ID.
		/// </summary>
		/// <param name="keyID">The key ID.</param>
		// Token: 0x06000360 RID: 864 RVA: 0x0000E7A4 File Offset: 0x0000C9A4
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public static void Destroy(object keyID)
		{
			ItemType itemType = Activator.CreateInstance<ItemType>();
			ActiveController<ItemType, ListType>.Destroy(itemType.GetSchema().PrimaryKey.ColumnName, keyID);
		}

		/// <summary>
		/// Destroys the specified column name.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <param name="param">The param.</param>
		// Token: 0x06000361 RID: 865 RVA: 0x0000E7D4 File Offset: 0x0000C9D4
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public static void Destroy(string columnName, object param)
		{
			ActiveHelper<ItemType>.DestroyByParameter(columnName, param);
		}

		/// <summary>
		/// Deletes the specified column name.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <param name="oValue">The o value.</param>
		/// <param name="userName">Name of the user.</param>
		/// <returns></returns>
		// Token: 0x06000362 RID: 866 RVA: 0x0000E7DE File Offset: 0x0000C9DE
		public static int Delete(string columnName, object oValue, string userName)
		{
			return ActiveHelper<ItemType>.Delete(columnName, oValue, userName);
		}

		/// <summary>
		/// Gets the delete command.
		/// </summary>
		/// <param name="keyID">The key ID.</param>
		/// <returns></returns>
		// Token: 0x06000363 RID: 867 RVA: 0x0000E7E8 File Offset: 0x0000C9E8
		public static QueryCommand GetDeleteCommand(object keyID)
		{
			return ActiveHelper<ItemType>.GetDeleteCommand(keyID);
		}

		/// <summary>
		/// Gets the delete command.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <param name="oValue">The o value.</param>
		/// <returns></returns>
		// Token: 0x06000364 RID: 868 RVA: 0x0000E7F0 File Offset: 0x0000C9F0
		public static QueryCommand GetDeleteCommand(string columnName, object oValue)
		{
			return ActiveHelper<ItemType>.GetDeleteCommand(columnName, oValue);
		}
	}
}
