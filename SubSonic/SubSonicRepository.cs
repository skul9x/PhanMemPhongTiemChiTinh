using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;

namespace SubSonic
{
	// Token: 0x0200005A RID: 90
	public class SubSonicRepository : ISubSonicRepository
	{
		// Token: 0x0600049E RID: 1182 RVA: 0x00014DEF File Offset: 0x00012FEF
		public SubSonicRepository(DataProvider provider)
		{
			this._provider = provider;
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x0600049F RID: 1183 RVA: 0x00014DFE File Offset: 0x00012FFE
		// (set) Token: 0x060004A0 RID: 1184 RVA: 0x00014E06 File Offset: 0x00013006
		public DataProvider Provider
		{
			get
			{
				return this._provider;
			}
			set
			{
				this._provider = value;
			}
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x00014E0F File Offset: 0x0001300F
		public Select SelectAllColumnsFrom<T>() where T : RecordBase<T>, new()
		{
			return SubSonic.Select.AllColumnsFrom<T>();
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x00014E16 File Offset: 0x00013016
		public Select Select()
		{
			return new Select(this._provider);
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x00014E23 File Offset: 0x00013023
		public Select Select(params string[] columns)
		{
			return new Select(this._provider, columns);
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x00014E31 File Offset: 0x00013031
		public Select Select(params Aggregate[] aggregates)
		{
			return new Select(this._provider, aggregates);
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x00014E40 File Offset: 0x00013040
		public Update Update<T>() where T : RecordBase<T>, new()
		{
			T t = Activator.CreateInstance<T>();
			return new Update(t.GetSchema());
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x00014E68 File Offset: 0x00013068
		public Insert Insert()
		{
			return new Insert
			{
				Provider = this._provider
			};
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x00014E88 File Offset: 0x00013088
		public Delete Delete()
		{
			return new Delete(this._provider.Name);
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x00014E9A File Offset: 0x0001309A
		public InlineQuery Query()
		{
			return new InlineQuery(this._provider.Name);
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x00014EAC File Offset: 0x000130AC
		public bool IsOnline()
		{
			using (DbConnection dbConnection = this.Provider.CreateConnection())
			{
				try
				{
					dbConnection.Open();
				}
				catch
				{
				}
			}
			return true;
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x00014EFC File Offset: 0x000130FC
		public bool IsOnline(string connectionString)
		{
			using (DbConnection dbConnection = this.Provider.CreateConnection(connectionString))
			{
				try
				{
					dbConnection.Open();
				}
				catch
				{
				}
			}
			return true;
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x00014F4C File Offset: 0x0001314C
		public T Get<T>(object primaryKeyValue) where T : RepositoryRecord<T>, new()
		{
			T result = Activator.CreateInstance<T>();
			TableSchema.Table schema = result.GetSchema();
			string columnName = schema.PrimaryKey.ColumnName;
			using (IDataReader dataReader = this.SelectAllColumnsFrom<T>().Where(columnName).IsEqualTo(primaryKeyValue).ExecuteReader())
			{
				if (dataReader.Read())
				{
					result.Load(dataReader);
				}
				else
				{
					result = default(T);
				}
				dataReader.Close();
			}
			return result;
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x00014FD4 File Offset: 0x000131D4
		public T Get<T>(string columnName, object columnValue) where T : RepositoryRecord<T>, new()
		{
			T result = Activator.CreateInstance<T>();
			using (IDataReader dataReader = this.SelectAllColumnsFrom<T>().Where(columnName).IsEqualTo(columnValue).ExecuteReader())
			{
				if (dataReader.Read())
				{
					result.Load(dataReader);
				}
				else
				{
					result = default(T);
				}
				dataReader.Close();
			}
			return result;
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x00015044 File Offset: 0x00013244
		public void Delete<T>(string columnName, object columnValue) where T : RepositoryRecord<T>, new()
		{
			T t = Activator.CreateInstance<T>();
			TableSchema.Table schema = t.GetSchema();
			if (schema.GetColumn("Deleted") != null)
			{
				new Update(schema).Set("Deleted").EqualTo(true).Where(columnName).IsEqualTo(columnValue).Execute();
				return;
			}
			if (schema.GetColumn("IsDeleted") != null)
			{
				new Update(schema).Set("IsDeleted").EqualTo(true).Where(columnName).IsEqualTo(columnValue).Execute();
				return;
			}
			QueryCommand deleteCommand = ActiveHelper<T>.GetDeleteCommand(columnName, columnValue);
			DataService.ExecuteQuery(deleteCommand);
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x000150EC File Offset: 0x000132EC
		public void Delete<T>(RepositoryRecord<T> item) where T : RepositoryRecord<T>, new()
		{
			TableSchema.Table schema = item.GetSchema();
			string columnName = schema.PrimaryKey.ColumnName;
			object columnValue = item.GetColumnValue(columnName);
			this.Delete<T>(columnName, columnValue);
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x0001511C File Offset: 0x0001331C
		public void DeleteByKey<T>(object itemId) where T : RepositoryRecord<T>, new()
		{
			T t = Activator.CreateInstance<T>();
			TableSchema.Table schema = t.GetSchema();
			string columnName = schema.PrimaryKey.ColumnName;
			this.Delete<T>(columnName, itemId);
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x00015154 File Offset: 0x00013354
		public void Destroy<T>(RepositoryRecord<T> item) where T : RepositoryRecord<T>, new()
		{
			TableSchema.Table schema = item.GetSchema();
			string columnName = schema.PrimaryKey.ColumnName;
			object columnValue = item.GetColumnValue(columnName);
			new Destroy().From(schema).Where(columnName).IsEqualTo(columnValue).Execute();
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x0001519C File Offset: 0x0001339C
		public void Destroy<T>(string columnName, object value) where T : RepositoryRecord<T>, new()
		{
			T t = Activator.CreateInstance<T>();
			TableSchema.Table schema = t.GetSchema();
			new Destroy().From(schema).Where(columnName).IsEqualTo(value).Execute();
		}

		// Token: 0x060004B2 RID: 1202 RVA: 0x000151DC File Offset: 0x000133DC
		public void DestroyByKey<T>(object itemId) where T : RepositoryRecord<T>, new()
		{
			T t = Activator.CreateInstance<T>();
			TableSchema.Table schema = t.GetSchema();
			string columnName = schema.PrimaryKey.ColumnName;
			this.Destroy<T>(columnName, itemId);
		}

		// Token: 0x060004B3 RID: 1203 RVA: 0x00015211 File Offset: 0x00013411
		public int Save<T>(RepositoryRecord<T> item) where T : RepositoryRecord<T>, new()
		{
			return this.Save<T>(item, string.Empty);
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x00015220 File Offset: 0x00013420
		public int Save<T>(RepositoryRecord<T> item, string userName) where T : RepositoryRecord<T>, new()
		{
			item.ValidateColumnSettings();
			if (item.HasErrors())
			{
				StringBuilder stringBuilder = new StringBuilder();
				List<string> errors = item.GetErrors();
				foreach (string str in errors)
				{
					stringBuilder.Append(str + Environment.NewLine);
				}
				throw new SqlQueryException("There are errors saving this item: " + stringBuilder);
			}
			return item.IsNew ? this.Insert<T>(item, userName) : this.Update<T>(item, userName);
		}

		// Token: 0x060004B5 RID: 1205 RVA: 0x000152C4 File Offset: 0x000134C4
		public int SaveAll<ItemType, ListType>(RepositoryList<ItemType, ListType> itemList, string userName) where ItemType : RepositoryRecord<ItemType>, new() where ListType : RepositoryList<ItemType, ListType>, new()
		{
			int num = 0;
			foreach (ItemType itemType in itemList)
			{
				num += this.Save<ItemType>(itemType, userName);
			}
			return num;
		}

		// Token: 0x060004B6 RID: 1206 RVA: 0x00015318 File Offset: 0x00013518
		public int SaveAll<ItemType, ListType>(RepositoryList<ItemType, ListType> itemList) where ItemType : RepositoryRecord<ItemType>, new() where ListType : RepositoryList<ItemType, ListType>, new()
		{
			return this.SaveAll<ItemType, ListType>(itemList, string.Empty);
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x00015326 File Offset: 0x00013526
		public int Update<T>(RepositoryRecord<T> item) where T : RepositoryRecord<T>, new()
		{
			return this.Update<T>(item, string.Empty);
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x00015334 File Offset: 0x00013534
		public int Update<T>(RepositoryRecord<T> item, string userName) where T : RepositoryRecord<T>, new()
		{
			if (userName == null)
			{
				throw new ArgumentNullException("userName");
			}
			int result = 0;
			if (item.IsDirty)
			{
				QueryCommand updateCommand = ActiveHelper<T>.GetUpdateCommand(item, userName);
				result = DataService.ExecuteQuery(updateCommand);
			}
			item.DirtyColumns.Clear();
			item.MarkOld();
			item.MarkClean();
			return result;
		}

		// Token: 0x060004B9 RID: 1209 RVA: 0x00015380 File Offset: 0x00013580
		public int Insert<T>(RepositoryRecord<T> item) where T : RepositoryRecord<T>, new()
		{
			return this.Insert<T>(item, string.Empty);
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x00015390 File Offset: 0x00013590
		public int Insert<T>(RepositoryRecord<T> item, string userName) where T : RepositoryRecord<T>, new()
		{
			if (userName == null)
			{
				throw new ArgumentNullException("userName");
			}
			int result = 0;
			QueryCommand insertCommand = ActiveHelper<T>.GetInsertCommand(item, userName);
			TableSchema.Table schema = item.GetSchema();
			if (schema.PrimaryKey != null)
			{
				if (schema.PrimaryKey.AutoIncrement || schema.PrimaryKey.DataType == DbType.Guid)
				{
					object obj = DataService.ExecuteScalar(insertCommand);
					item.SetColumnValue(schema.PrimaryKey.ColumnName, obj);
					if (obj != null)
					{
						int.TryParse(obj.ToString(), out result);
					}
				}
				else
				{
					result = DataService.ExecuteQuery(insertCommand);
				}
			}
			else
			{
				result = DataService.ExecuteQuery(insertCommand);
			}
			item.DirtyColumns.Clear();
			item.MarkOld();
			item.MarkClean();
			return result;
		}

		// Token: 0x04000293 RID: 659
		private DataProvider _provider;
	}
}
