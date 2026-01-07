using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001E8 RID: 488
	[Serializable]
	public class SysGroupRole : ActiveRecord<SysGroupRole>, IActiveRecord, IRecordBase
	{
		// Token: 0x06003FE2 RID: 16354 RVA: 0x0010A9C0 File Offset: 0x00108BC0
		public SysGroupRole()
		{
			SysGroupRole.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06003FE3 RID: 16355 RVA: 0x0010A9DF File Offset: 0x00108BDF
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06003FE4 RID: 16356 RVA: 0x0010A9EC File Offset: 0x00108BEC
		public SysGroupRole(bool useDatabaseDefaults)
		{
			SysGroupRole.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06003FE5 RID: 16357 RVA: 0x0010AA1E File Offset: 0x00108C1E
		public SysGroupRole(object keyID)
		{
			SysGroupRole.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06003FE6 RID: 16358 RVA: 0x0010AA3E File Offset: 0x00108C3E
		public SysGroupRole(string columnName, object columnValue)
		{
			SysGroupRole.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06003FE7 RID: 16359 RVA: 0x0010AA5F File Offset: 0x00108C5F
		protected static void SetSQLProps()
		{
			SysGroupRole.GetTableSchema();
		}

		// Token: 0x06003FE8 RID: 16360 RVA: 0x0010AA68 File Offset: 0x00108C68
		public static Query CreateQuery()
		{
			return new Query(SysGroupRole.Schema);
		}

		// Token: 0x170016AA RID: 5802
		// (get) Token: 0x06003FE9 RID: 16361 RVA: 0x0010AA84 File Offset: 0x00108C84
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<SysGroupRole>.BaseSchema == null)
				{
					SysGroupRole.SetSQLProps();
				}
				return RecordBase<SysGroupRole>.BaseSchema;
			}
		}

		// Token: 0x06003FEA RID: 16362 RVA: 0x0010AAB0 File Offset: 0x00108CB0
		private static void GetTableSchema()
		{
			if (!RecordBase<SysGroupRole>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("Sys_GroupRoles", TableType.Table, DataService.GetInstance("ORM"));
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
				tableColumn3.ColumnName = "RoleID";
				tableColumn3.DataType = DbType.Int32;
				tableColumn3.MaxLength = 0;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = true;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "ParentRoleID";
				tableColumn4.DataType = DbType.Int32;
				tableColumn4.MaxLength = 0;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = true;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				RecordBase<SysGroupRole>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("Sys_GroupRoles", table);
			}
		}

		// Token: 0x170016AB RID: 5803
		// (get) Token: 0x06003FEB RID: 16363 RVA: 0x0010ACF0 File Offset: 0x00108EF0
		// (set) Token: 0x06003FEC RID: 16364 RVA: 0x0010AD0D File Offset: 0x00108F0D
		[XmlAttribute("BranchID")]
		[Bindable(true)]
		public string BranchID
		{
			get
			{
				return base.GetColumnValue<string>(SysGroupRole.Columns.BranchID);
			}
			set
			{
				base.SetColumnValue(SysGroupRole.Columns.BranchID, value);
			}
		}

		// Token: 0x170016AC RID: 5804
		// (get) Token: 0x06003FED RID: 16365 RVA: 0x0010AD20 File Offset: 0x00108F20
		// (set) Token: 0x06003FEE RID: 16366 RVA: 0x0010AD3D File Offset: 0x00108F3D
		[Bindable(true)]
		[XmlAttribute("GroupID")]
		public int GroupID
		{
			get
			{
				return base.GetColumnValue<int>(SysGroupRole.Columns.GroupID);
			}
			set
			{
				base.SetColumnValue(SysGroupRole.Columns.GroupID, value);
			}
		}

		// Token: 0x170016AD RID: 5805
		// (get) Token: 0x06003FEF RID: 16367 RVA: 0x0010AD54 File Offset: 0x00108F54
		// (set) Token: 0x06003FF0 RID: 16368 RVA: 0x0010AD71 File Offset: 0x00108F71
		[Bindable(true)]
		[XmlAttribute("RoleID")]
		public int RoleID
		{
			get
			{
				return base.GetColumnValue<int>(SysGroupRole.Columns.RoleID);
			}
			set
			{
				base.SetColumnValue(SysGroupRole.Columns.RoleID, value);
			}
		}

		// Token: 0x170016AE RID: 5806
		// (get) Token: 0x06003FF1 RID: 16369 RVA: 0x0010AD88 File Offset: 0x00108F88
		// (set) Token: 0x06003FF2 RID: 16370 RVA: 0x0010ADA5 File Offset: 0x00108FA5
		[XmlAttribute("ParentRoleID")]
		[Bindable(true)]
		public int ParentRoleID
		{
			get
			{
				return base.GetColumnValue<int>(SysGroupRole.Columns.ParentRoleID);
			}
			set
			{
				base.SetColumnValue(SysGroupRole.Columns.ParentRoleID, value);
			}
		}

		// Token: 0x06003FF3 RID: 16371 RVA: 0x0010ADBC File Offset: 0x00108FBC
		public static void Insert(string varBranchID, int varGroupID, int varRoleID, int varParentRoleID)
		{
			SysGroupRole sysGroupRole = new SysGroupRole();
			sysGroupRole.BranchID = varBranchID;
			sysGroupRole.GroupID = varGroupID;
			sysGroupRole.RoleID = varRoleID;
			sysGroupRole.ParentRoleID = varParentRoleID;
			if (HttpContext.Current != null)
			{
				sysGroupRole.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				sysGroupRole.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06003FF4 RID: 16372 RVA: 0x0010AE30 File Offset: 0x00109030
		public static void Update(string varBranchID, int varGroupID, int varRoleID, int varParentRoleID)
		{
			SysGroupRole sysGroupRole = new SysGroupRole();
			sysGroupRole.BranchID = varBranchID;
			sysGroupRole.GroupID = varGroupID;
			sysGroupRole.RoleID = varRoleID;
			sysGroupRole.ParentRoleID = varParentRoleID;
			sysGroupRole.IsNew = false;
			if (HttpContext.Current != null)
			{
				sysGroupRole.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				sysGroupRole.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x170016AF RID: 5807
		// (get) Token: 0x06003FF5 RID: 16373 RVA: 0x0010AEAC File Offset: 0x001090AC
		public static TableSchema.TableColumn BranchIDColumn
		{
			get
			{
				return SysGroupRole.Schema.Columns[0];
			}
		}

		// Token: 0x170016B0 RID: 5808
		// (get) Token: 0x06003FF6 RID: 16374 RVA: 0x0010AED0 File Offset: 0x001090D0
		public static TableSchema.TableColumn GroupIDColumn
		{
			get
			{
				return SysGroupRole.Schema.Columns[1];
			}
		}

		// Token: 0x170016B1 RID: 5809
		// (get) Token: 0x06003FF7 RID: 16375 RVA: 0x0010AEF4 File Offset: 0x001090F4
		public static TableSchema.TableColumn RoleIDColumn
		{
			get
			{
				return SysGroupRole.Schema.Columns[2];
			}
		}

		// Token: 0x170016B2 RID: 5810
		// (get) Token: 0x06003FF8 RID: 16376 RVA: 0x0010AF18 File Offset: 0x00109118
		public static TableSchema.TableColumn ParentRoleIDColumn
		{
			get
			{
				return SysGroupRole.Schema.Columns[3];
			}
		}

		// Token: 0x06003FF9 RID: 16377 RVA: 0x0010AF3C File Offset: 0x0010913C
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06003FFA RID: 16378 RVA: 0x0010AF54 File Offset: 0x00109154
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06003FFB RID: 16379 RVA: 0x0010AF6C File Offset: 0x0010916C
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06003FFC RID: 16380 RVA: 0x0010AF74 File Offset: 0x00109174
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003FFD RID: 16381 RVA: 0x0010AF7D File Offset: 0x0010917D
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003FFE RID: 16382 RVA: 0x0010AF86 File Offset: 0x00109186
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003FFF RID: 16383 RVA: 0x0010AF90 File Offset: 0x00109190
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06004000 RID: 16384 RVA: 0x0010AFA8 File Offset: 0x001091A8
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06004001 RID: 16385 RVA: 0x0010AFC0 File Offset: 0x001091C0
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06004002 RID: 16386 RVA: 0x0010AFD8 File Offset: 0x001091D8
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06004003 RID: 16387 RVA: 0x0010AFF0 File Offset: 0x001091F0
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06004004 RID: 16388 RVA: 0x0010B008 File Offset: 0x00109208
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06004005 RID: 16389 RVA: 0x0010B01F File Offset: 0x0010921F
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06004006 RID: 16390 RVA: 0x0010B027 File Offset: 0x00109227
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06004007 RID: 16391 RVA: 0x0010B02F File Offset: 0x0010922F
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06004008 RID: 16392 RVA: 0x0010B038 File Offset: 0x00109238
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06004009 RID: 16393 RVA: 0x0010B050 File Offset: 0x00109250
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x0600400A RID: 16394 RVA: 0x0010B068 File Offset: 0x00109268
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x0600400B RID: 16395 RVA: 0x0010B080 File Offset: 0x00109280
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x0600400C RID: 16396 RVA: 0x0010B097 File Offset: 0x00109297
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x0600400D RID: 16397 RVA: 0x0010B0A4 File Offset: 0x001092A4
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x0600400E RID: 16398 RVA: 0x0010B0BC File Offset: 0x001092BC
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x0600400F RID: 16399 RVA: 0x0010B0D4 File Offset: 0x001092D4
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06004010 RID: 16400 RVA: 0x0010B0EC File Offset: 0x001092EC
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06004011 RID: 16401 RVA: 0x0010B104 File Offset: 0x00109304
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06004012 RID: 16402 RVA: 0x0010B11C File Offset: 0x0010931C
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06004013 RID: 16403 RVA: 0x0010B128 File Offset: 0x00109328
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06004014 RID: 16404 RVA: 0x0010B13F File Offset: 0x0010933F
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06004015 RID: 16405 RVA: 0x0010B148 File Offset: 0x00109348
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06004016 RID: 16406 RVA: 0x0010B154 File Offset: 0x00109354
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06004017 RID: 16407 RVA: 0x0010B16B File Offset: 0x0010936B
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06004018 RID: 16408 RVA: 0x0010B173 File Offset: 0x00109373
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06004019 RID: 16409 RVA: 0x0010B17B File Offset: 0x0010937B
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x0600401A RID: 16410 RVA: 0x0010B184 File Offset: 0x00109384
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x0600401B RID: 16411 RVA: 0x0010B19B File Offset: 0x0010939B
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x0600401C RID: 16412 RVA: 0x0010B1A4 File Offset: 0x001093A4
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x0600401D RID: 16413 RVA: 0x0010B1BB File Offset: 0x001093BB
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x0600401E RID: 16414 RVA: 0x0010B1C4 File Offset: 0x001093C4
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x0600401F RID: 16415 RVA: 0x0010B1DC File Offset: 0x001093DC
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06004020 RID: 16416 RVA: 0x0010B1F4 File Offset: 0x001093F4
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020001E9 RID: 489
		public struct Columns
		{
			// Token: 0x04000C49 RID: 3145
			public static string BranchID = "BranchID";

			// Token: 0x04000C4A RID: 3146
			public static string GroupID = "GroupID";

			// Token: 0x04000C4B RID: 3147
			public static string RoleID = "RoleID";

			// Token: 0x04000C4C RID: 3148
			public static string ParentRoleID = "ParentRoleID";
		}
	}
}
