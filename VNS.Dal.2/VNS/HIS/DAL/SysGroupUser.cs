using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001EC RID: 492
	[Serializable]
	public class SysGroupUser : ActiveRecord<SysGroupUser>, IActiveRecord, IRecordBase
	{
		// Token: 0x0600402E RID: 16430 RVA: 0x0010B590 File Offset: 0x00109790
		public SysGroupUser()
		{
			SysGroupUser.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x0600402F RID: 16431 RVA: 0x0010B5AF File Offset: 0x001097AF
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06004030 RID: 16432 RVA: 0x0010B5BC File Offset: 0x001097BC
		public SysGroupUser(bool useDatabaseDefaults)
		{
			SysGroupUser.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06004031 RID: 16433 RVA: 0x0010B5EE File Offset: 0x001097EE
		public SysGroupUser(object keyID)
		{
			SysGroupUser.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06004032 RID: 16434 RVA: 0x0010B60E File Offset: 0x0010980E
		public SysGroupUser(string columnName, object columnValue)
		{
			SysGroupUser.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06004033 RID: 16435 RVA: 0x0010B62F File Offset: 0x0010982F
		protected static void SetSQLProps()
		{
			SysGroupUser.GetTableSchema();
		}

		// Token: 0x06004034 RID: 16436 RVA: 0x0010B638 File Offset: 0x00109838
		public static Query CreateQuery()
		{
			return new Query(SysGroupUser.Schema);
		}

		// Token: 0x170016B4 RID: 5812
		// (get) Token: 0x06004035 RID: 16437 RVA: 0x0010B654 File Offset: 0x00109854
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

		// Token: 0x06004036 RID: 16438 RVA: 0x0010B680 File Offset: 0x00109880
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

		// Token: 0x170016B5 RID: 5813
		// (get) Token: 0x06004037 RID: 16439 RVA: 0x0010B844 File Offset: 0x00109A44
		// (set) Token: 0x06004038 RID: 16440 RVA: 0x0010B861 File Offset: 0x00109A61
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

		// Token: 0x170016B6 RID: 5814
		// (get) Token: 0x06004039 RID: 16441 RVA: 0x0010B874 File Offset: 0x00109A74
		// (set) Token: 0x0600403A RID: 16442 RVA: 0x0010B891 File Offset: 0x00109A91
		[XmlAttribute("GroupID")]
		[Bindable(true)]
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

		// Token: 0x170016B7 RID: 5815
		// (get) Token: 0x0600403B RID: 16443 RVA: 0x0010B8A8 File Offset: 0x00109AA8
		// (set) Token: 0x0600403C RID: 16444 RVA: 0x0010B8C5 File Offset: 0x00109AC5
		[XmlAttribute("UserID")]
		[Bindable(true)]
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

		// Token: 0x0600403D RID: 16445 RVA: 0x0010B8D8 File Offset: 0x00109AD8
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

		// Token: 0x0600403E RID: 16446 RVA: 0x0010B944 File Offset: 0x00109B44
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

		// Token: 0x170016B8 RID: 5816
		// (get) Token: 0x0600403F RID: 16447 RVA: 0x0010B9B8 File Offset: 0x00109BB8
		public static TableSchema.TableColumn BranchIDColumn
		{
			get
			{
				return SysGroupUser.Schema.Columns[0];
			}
		}

		// Token: 0x170016B9 RID: 5817
		// (get) Token: 0x06004040 RID: 16448 RVA: 0x0010B9DC File Offset: 0x00109BDC
		public static TableSchema.TableColumn GroupIDColumn
		{
			get
			{
				return SysGroupUser.Schema.Columns[1];
			}
		}

		// Token: 0x170016BA RID: 5818
		// (get) Token: 0x06004041 RID: 16449 RVA: 0x0010BA00 File Offset: 0x00109C00
		public static TableSchema.TableColumn UserIDColumn
		{
			get
			{
				return SysGroupUser.Schema.Columns[2];
			}
		}

		// Token: 0x06004042 RID: 16450 RVA: 0x0010BA24 File Offset: 0x00109C24
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06004043 RID: 16451 RVA: 0x0010BA3C File Offset: 0x00109C3C
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06004044 RID: 16452 RVA: 0x0010BA54 File Offset: 0x00109C54
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06004045 RID: 16453 RVA: 0x0010BA5C File Offset: 0x00109C5C
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06004046 RID: 16454 RVA: 0x0010BA65 File Offset: 0x00109C65
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06004047 RID: 16455 RVA: 0x0010BA6E File Offset: 0x00109C6E
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06004048 RID: 16456 RVA: 0x0010BA78 File Offset: 0x00109C78
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06004049 RID: 16457 RVA: 0x0010BA90 File Offset: 0x00109C90
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x0600404A RID: 16458 RVA: 0x0010BAA8 File Offset: 0x00109CA8
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x0600404B RID: 16459 RVA: 0x0010BAC0 File Offset: 0x00109CC0
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x0600404C RID: 16460 RVA: 0x0010BAD8 File Offset: 0x00109CD8
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x0600404D RID: 16461 RVA: 0x0010BAF0 File Offset: 0x00109CF0
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x0600404E RID: 16462 RVA: 0x0010BB07 File Offset: 0x00109D07
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x0600404F RID: 16463 RVA: 0x0010BB0F File Offset: 0x00109D0F
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06004050 RID: 16464 RVA: 0x0010BB17 File Offset: 0x00109D17
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06004051 RID: 16465 RVA: 0x0010BB20 File Offset: 0x00109D20
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06004052 RID: 16466 RVA: 0x0010BB38 File Offset: 0x00109D38
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06004053 RID: 16467 RVA: 0x0010BB50 File Offset: 0x00109D50
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06004054 RID: 16468 RVA: 0x0010BB68 File Offset: 0x00109D68
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06004055 RID: 16469 RVA: 0x0010BB7F File Offset: 0x00109D7F
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06004056 RID: 16470 RVA: 0x0010BB8C File Offset: 0x00109D8C
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06004057 RID: 16471 RVA: 0x0010BBA4 File Offset: 0x00109DA4
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06004058 RID: 16472 RVA: 0x0010BBBC File Offset: 0x00109DBC
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06004059 RID: 16473 RVA: 0x0010BBD4 File Offset: 0x00109DD4
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x0600405A RID: 16474 RVA: 0x0010BBEC File Offset: 0x00109DEC
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x0600405B RID: 16475 RVA: 0x0010BC04 File Offset: 0x00109E04
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x0600405C RID: 16476 RVA: 0x0010BC10 File Offset: 0x00109E10
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x0600405D RID: 16477 RVA: 0x0010BC27 File Offset: 0x00109E27
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x0600405E RID: 16478 RVA: 0x0010BC30 File Offset: 0x00109E30
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x0600405F RID: 16479 RVA: 0x0010BC3C File Offset: 0x00109E3C
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06004060 RID: 16480 RVA: 0x0010BC53 File Offset: 0x00109E53
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06004061 RID: 16481 RVA: 0x0010BC5B File Offset: 0x00109E5B
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06004062 RID: 16482 RVA: 0x0010BC63 File Offset: 0x00109E63
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06004063 RID: 16483 RVA: 0x0010BC6C File Offset: 0x00109E6C
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06004064 RID: 16484 RVA: 0x0010BC83 File Offset: 0x00109E83
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06004065 RID: 16485 RVA: 0x0010BC8C File Offset: 0x00109E8C
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06004066 RID: 16486 RVA: 0x0010BCA3 File Offset: 0x00109EA3
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06004067 RID: 16487 RVA: 0x0010BCAC File Offset: 0x00109EAC
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06004068 RID: 16488 RVA: 0x0010BCC4 File Offset: 0x00109EC4
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06004069 RID: 16489 RVA: 0x0010BCDC File Offset: 0x00109EDC
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020001ED RID: 493
		public struct Columns
		{
			// Token: 0x04000C4F RID: 3151
			public static string BranchID = "BranchID";

			// Token: 0x04000C50 RID: 3152
			public static string GroupID = "GroupID";

			// Token: 0x04000C51 RID: 3153
			public static string UserID = "UserID";
		}
	}
}
