using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000164 RID: 356
	[Serializable]
	public class SysGroupUser : ActiveRecord<SysGroupUser>, IActiveRecord, IRecordBase
	{
		// Token: 0x06002C16 RID: 11286 RVA: 0x000B39E8 File Offset: 0x000B1BE8
		public SysGroupUser()
		{
			SysGroupUser.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06002C17 RID: 11287 RVA: 0x000B3A07 File Offset: 0x000B1C07
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06002C18 RID: 11288 RVA: 0x000B3A14 File Offset: 0x000B1C14
		public SysGroupUser(bool useDatabaseDefaults)
		{
			SysGroupUser.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06002C19 RID: 11289 RVA: 0x000B3A46 File Offset: 0x000B1C46
		public SysGroupUser(object keyID)
		{
			SysGroupUser.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06002C1A RID: 11290 RVA: 0x000B3A66 File Offset: 0x000B1C66
		public SysGroupUser(string columnName, object columnValue)
		{
			SysGroupUser.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06002C1B RID: 11291 RVA: 0x000B3A87 File Offset: 0x000B1C87
		protected static void SetSQLProps()
		{
			SysGroupUser.GetTableSchema();
		}

		// Token: 0x06002C1C RID: 11292 RVA: 0x000B3A90 File Offset: 0x000B1C90
		public static Query CreateQuery()
		{
			return new Query(SysGroupUser.Schema);
		}

		// Token: 0x17000EEA RID: 3818
		// (get) Token: 0x06002C1D RID: 11293 RVA: 0x000B3AAC File Offset: 0x000B1CAC
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<SysGroupUser>.BaseSchema == null)
				{
					SysGroupUser.SetSQLProps();
				}
				return RecordBase<SysGroupUser>.BaseSchema;
			}
		}

		// Token: 0x06002C1E RID: 11294 RVA: 0x000B3AD8 File Offset: 0x000B1CD8
		private static void GetTableSchema()
		{
			if (!RecordBase<SysGroupUser>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("Sys_GroupUser", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "BranchID";
				tableColumn.DataType = DbType.AnsiString;
				tableColumn.MaxLength = 10;
				tableColumn.AutoIncrement = false;
				tableColumn.IsNullable = false;
				tableColumn.IsPrimaryKey = true;
				tableColumn.IsForeignKey = false;
				tableColumn.IsReadOnly = false;
				tableColumn.DefaultSetting = "";
				tableColumn.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn);
				TableSchema.TableColumn tableColumn2 = new TableSchema.TableColumn(table);
				tableColumn2.ColumnName = "GroupID";
				tableColumn2.DataType = DbType.Int32;
				tableColumn2.MaxLength = 0;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = true;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "UserID";
				tableColumn3.DataType = DbType.AnsiString;
				tableColumn3.MaxLength = 50;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = true;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				RecordBase<SysGroupUser>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("Sys_GroupUser", table);
			}
		}

		// Token: 0x17000EEB RID: 3819
		// (get) Token: 0x06002C1F RID: 11295 RVA: 0x000B3C9C File Offset: 0x000B1E9C
		// (set) Token: 0x06002C20 RID: 11296 RVA: 0x000B3CB9 File Offset: 0x000B1EB9
		[XmlAttribute("BranchID")]
		[Bindable(true)]
		public string BranchID
		{
			get
			{
				return base.GetColumnValue<string>(SysGroupUser.Columns.BranchID);
			}
			set
			{
				base.SetColumnValue(SysGroupUser.Columns.BranchID, value);
			}
		}

		// Token: 0x17000EEC RID: 3820
		// (get) Token: 0x06002C21 RID: 11297 RVA: 0x000B3CCC File Offset: 0x000B1ECC
		// (set) Token: 0x06002C22 RID: 11298 RVA: 0x000B3CE9 File Offset: 0x000B1EE9
		[Bindable(true)]
		[XmlAttribute("GroupID")]
		public int GroupID
		{
			get
			{
				return base.GetColumnValue<int>(SysGroupUser.Columns.GroupID);
			}
			set
			{
				base.SetColumnValue(SysGroupUser.Columns.GroupID, value);
			}
		}

		// Token: 0x17000EED RID: 3821
		// (get) Token: 0x06002C23 RID: 11299 RVA: 0x000B3D00 File Offset: 0x000B1F00
		// (set) Token: 0x06002C24 RID: 11300 RVA: 0x000B3D1D File Offset: 0x000B1F1D
		[Bindable(true)]
		[XmlAttribute("UserID")]
		public string UserID
		{
			get
			{
				return base.GetColumnValue<string>(SysGroupUser.Columns.UserID);
			}
			set
			{
				base.SetColumnValue(SysGroupUser.Columns.UserID, value);
			}
		}

		// Token: 0x06002C25 RID: 11301 RVA: 0x000B3D30 File Offset: 0x000B1F30
		public static void Insert(string varBranchID, int varGroupID, string varUserID)
		{
			SysGroupUser sysGroupUser = new SysGroupUser();
			sysGroupUser.BranchID = varBranchID;
			sysGroupUser.GroupID = varGroupID;
			sysGroupUser.UserID = varUserID;
			if (HttpContext.Current != null)
			{
				sysGroupUser.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				sysGroupUser.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06002C26 RID: 11302 RVA: 0x000B3D9C File Offset: 0x000B1F9C
		public static void Update(string varBranchID, int varGroupID, string varUserID)
		{
			SysGroupUser sysGroupUser = new SysGroupUser();
			sysGroupUser.BranchID = varBranchID;
			sysGroupUser.GroupID = varGroupID;
			sysGroupUser.UserID = varUserID;
			sysGroupUser.IsNew = false;
			if (HttpContext.Current != null)
			{
				sysGroupUser.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				sysGroupUser.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000EEE RID: 3822
		// (get) Token: 0x06002C27 RID: 11303 RVA: 0x000B3E10 File Offset: 0x000B2010
		public static TableSchema.TableColumn BranchIDColumn
		{
			get
			{
				return SysGroupUser.Schema.Columns[0];
			}
		}

		// Token: 0x17000EEF RID: 3823
		// (get) Token: 0x06002C28 RID: 11304 RVA: 0x000B3E34 File Offset: 0x000B2034
		public static TableSchema.TableColumn GroupIDColumn
		{
			get
			{
				return SysGroupUser.Schema.Columns[1];
			}
		}

		// Token: 0x17000EF0 RID: 3824
		// (get) Token: 0x06002C29 RID: 11305 RVA: 0x000B3E58 File Offset: 0x000B2058
		public static TableSchema.TableColumn UserIDColumn
		{
			get
			{
				return SysGroupUser.Schema.Columns[2];
			}
		}

		// Token: 0x06002C2A RID: 11306 RVA: 0x000B3E7C File Offset: 0x000B207C
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06002C2B RID: 11307 RVA: 0x000B3E94 File Offset: 0x000B2094
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06002C2C RID: 11308 RVA: 0x000B3EAC File Offset: 0x000B20AC
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06002C2D RID: 11309 RVA: 0x000B3EB4 File Offset: 0x000B20B4
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002C2E RID: 11310 RVA: 0x000B3EBD File Offset: 0x000B20BD
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002C2F RID: 11311 RVA: 0x000B3EC6 File Offset: 0x000B20C6
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002C30 RID: 11312 RVA: 0x000B3ED0 File Offset: 0x000B20D0
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06002C31 RID: 11313 RVA: 0x000B3EE8 File Offset: 0x000B20E8
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06002C32 RID: 11314 RVA: 0x000B3F00 File Offset: 0x000B2100
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06002C33 RID: 11315 RVA: 0x000B3F18 File Offset: 0x000B2118
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06002C34 RID: 11316 RVA: 0x000B3F30 File Offset: 0x000B2130
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06002C35 RID: 11317 RVA: 0x000B3F48 File Offset: 0x000B2148
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06002C36 RID: 11318 RVA: 0x000B3F5F File Offset: 0x000B215F
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06002C37 RID: 11319 RVA: 0x000B3F67 File Offset: 0x000B2167
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06002C38 RID: 11320 RVA: 0x000B3F6F File Offset: 0x000B216F
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06002C39 RID: 11321 RVA: 0x000B3F78 File Offset: 0x000B2178
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06002C3A RID: 11322 RVA: 0x000B3F90 File Offset: 0x000B2190
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06002C3B RID: 11323 RVA: 0x000B3FA8 File Offset: 0x000B21A8
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06002C3C RID: 11324 RVA: 0x000B3FC0 File Offset: 0x000B21C0
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06002C3D RID: 11325 RVA: 0x000B3FD7 File Offset: 0x000B21D7
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06002C3E RID: 11326 RVA: 0x000B3FE4 File Offset: 0x000B21E4
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06002C3F RID: 11327 RVA: 0x000B3FFC File Offset: 0x000B21FC
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06002C40 RID: 11328 RVA: 0x000B4014 File Offset: 0x000B2214
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06002C41 RID: 11329 RVA: 0x000B402C File Offset: 0x000B222C
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06002C42 RID: 11330 RVA: 0x000B4044 File Offset: 0x000B2244
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06002C43 RID: 11331 RVA: 0x000B405C File Offset: 0x000B225C
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06002C44 RID: 11332 RVA: 0x000B4068 File Offset: 0x000B2268
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06002C45 RID: 11333 RVA: 0x000B407F File Offset: 0x000B227F
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06002C46 RID: 11334 RVA: 0x000B4088 File Offset: 0x000B2288
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06002C47 RID: 11335 RVA: 0x000B4094 File Offset: 0x000B2294
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06002C48 RID: 11336 RVA: 0x000B40AB File Offset: 0x000B22AB
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06002C49 RID: 11337 RVA: 0x000B40B3 File Offset: 0x000B22B3
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06002C4A RID: 11338 RVA: 0x000B40BB File Offset: 0x000B22BB
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06002C4B RID: 11339 RVA: 0x000B40C4 File Offset: 0x000B22C4
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06002C4C RID: 11340 RVA: 0x000B40DB File Offset: 0x000B22DB
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06002C4D RID: 11341 RVA: 0x000B40E4 File Offset: 0x000B22E4
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06002C4E RID: 11342 RVA: 0x000B40FB File Offset: 0x000B22FB
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06002C4F RID: 11343 RVA: 0x000B4104 File Offset: 0x000B2304
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06002C50 RID: 11344 RVA: 0x000B411C File Offset: 0x000B231C
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06002C51 RID: 11345 RVA: 0x000B4134 File Offset: 0x000B2334
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000165 RID: 357
		public struct Columns
		{
			// Token: 0x0400082C RID: 2092
			public static string BranchID = "BranchID";

			// Token: 0x0400082D RID: 2093
			public static string GroupID = "GroupID";

			// Token: 0x0400082E RID: 2094
			public static string UserID = "UserID";
		}
	}
}
