using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001F8 RID: 504
	[Serializable]
	public class SysLockObject : ActiveRecord<SysLockObject>, IActiveRecord, IRecordBase
	{
		// Token: 0x06004119 RID: 16665 RVA: 0x0010DAFC File Offset: 0x0010BCFC
		public SysLockObject()
		{
			SysLockObject.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x0600411A RID: 16666 RVA: 0x0010DB1B File Offset: 0x0010BD1B
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x0600411B RID: 16667 RVA: 0x0010DB28 File Offset: 0x0010BD28
		public SysLockObject(bool useDatabaseDefaults)
		{
			SysLockObject.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x0600411C RID: 16668 RVA: 0x0010DB5A File Offset: 0x0010BD5A
		public SysLockObject(object keyID)
		{
			SysLockObject.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x0600411D RID: 16669 RVA: 0x0010DB7A File Offset: 0x0010BD7A
		public SysLockObject(string columnName, object columnValue)
		{
			SysLockObject.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x0600411E RID: 16670 RVA: 0x0010DB9B File Offset: 0x0010BD9B
		protected static void SetSQLProps()
		{
			SysLockObject.GetTableSchema();
		}

		// Token: 0x0600411F RID: 16671 RVA: 0x0010DBA4 File Offset: 0x0010BDA4
		public static Query CreateQuery()
		{
			return new Query(SysLockObject.Schema);
		}

		// Token: 0x170016D8 RID: 5848
		// (get) Token: 0x06004120 RID: 16672 RVA: 0x0010DBC0 File Offset: 0x0010BDC0
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<SysLockObject>.BaseSchema == null)
				{
					SysLockObject.SetSQLProps();
				}
				return RecordBase<SysLockObject>.BaseSchema;
			}
		}

		// Token: 0x06004121 RID: 16673 RVA: 0x0010DBEC File Offset: 0x0010BDEC
		private static void GetTableSchema()
		{
			if (!RecordBase<SysLockObject>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("Sys_LockObject", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "ma_luotkham";
				tableColumn.DataType = DbType.String;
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
				tableColumn2.ColumnName = "locked_fullname";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 255;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = true;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "locked_by";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 30;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "locked_time";
				tableColumn4.DataType = DbType.DateTime;
				tableColumn4.MaxLength = 0;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "function_code";
				tableColumn5.DataType = DbType.String;
				tableColumn5.MaxLength = 10;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = true;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "function_name";
				tableColumn6.DataType = DbType.String;
				tableColumn6.MaxLength = 255;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = true;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "sDesc";
				tableColumn7.DataType = DbType.String;
				tableColumn7.MaxLength = 255;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				RecordBase<SysLockObject>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("Sys_LockObject", table);
			}
		}

		// Token: 0x170016D9 RID: 5849
		// (get) Token: 0x06004122 RID: 16674 RVA: 0x0010DFB0 File Offset: 0x0010C1B0
		// (set) Token: 0x06004123 RID: 16675 RVA: 0x0010DFCD File Offset: 0x0010C1CD
		[Bindable(true)]
		[XmlAttribute("MaLuotkham")]
		public string MaLuotkham
		{
			get
			{
				return base.GetColumnValue<string>(SysLockObject.Columns.MaLuotkham);
			}
			set
			{
				base.SetColumnValue(SysLockObject.Columns.MaLuotkham, value);
			}
		}

		// Token: 0x170016DA RID: 5850
		// (get) Token: 0x06004124 RID: 16676 RVA: 0x0010DFE0 File Offset: 0x0010C1E0
		// (set) Token: 0x06004125 RID: 16677 RVA: 0x0010DFFD File Offset: 0x0010C1FD
		[XmlAttribute("LockedFullname")]
		[Bindable(true)]
		public string LockedFullname
		{
			get
			{
				return base.GetColumnValue<string>(SysLockObject.Columns.LockedFullname);
			}
			set
			{
				base.SetColumnValue(SysLockObject.Columns.LockedFullname, value);
			}
		}

		// Token: 0x170016DB RID: 5851
		// (get) Token: 0x06004126 RID: 16678 RVA: 0x0010E010 File Offset: 0x0010C210
		// (set) Token: 0x06004127 RID: 16679 RVA: 0x0010E02D File Offset: 0x0010C22D
		[Bindable(true)]
		[XmlAttribute("LockedBy")]
		public string LockedBy
		{
			get
			{
				return base.GetColumnValue<string>(SysLockObject.Columns.LockedBy);
			}
			set
			{
				base.SetColumnValue(SysLockObject.Columns.LockedBy, value);
			}
		}

		// Token: 0x170016DC RID: 5852
		// (get) Token: 0x06004128 RID: 16680 RVA: 0x0010E040 File Offset: 0x0010C240
		// (set) Token: 0x06004129 RID: 16681 RVA: 0x0010E05D File Offset: 0x0010C25D
		[XmlAttribute("LockedTime")]
		[Bindable(true)]
		public DateTime LockedTime
		{
			get
			{
				return base.GetColumnValue<DateTime>(SysLockObject.Columns.LockedTime);
			}
			set
			{
				base.SetColumnValue(SysLockObject.Columns.LockedTime, value);
			}
		}

		// Token: 0x170016DD RID: 5853
		// (get) Token: 0x0600412A RID: 16682 RVA: 0x0010E074 File Offset: 0x0010C274
		// (set) Token: 0x0600412B RID: 16683 RVA: 0x0010E091 File Offset: 0x0010C291
		[XmlAttribute("FunctionCode")]
		[Bindable(true)]
		public string FunctionCode
		{
			get
			{
				return base.GetColumnValue<string>(SysLockObject.Columns.FunctionCode);
			}
			set
			{
				base.SetColumnValue(SysLockObject.Columns.FunctionCode, value);
			}
		}

		// Token: 0x170016DE RID: 5854
		// (get) Token: 0x0600412C RID: 16684 RVA: 0x0010E0A4 File Offset: 0x0010C2A4
		// (set) Token: 0x0600412D RID: 16685 RVA: 0x0010E0C1 File Offset: 0x0010C2C1
		[Bindable(true)]
		[XmlAttribute("FunctionName")]
		public string FunctionName
		{
			get
			{
				return base.GetColumnValue<string>(SysLockObject.Columns.FunctionName);
			}
			set
			{
				base.SetColumnValue(SysLockObject.Columns.FunctionName, value);
			}
		}

		// Token: 0x170016DF RID: 5855
		// (get) Token: 0x0600412E RID: 16686 RVA: 0x0010E0D4 File Offset: 0x0010C2D4
		// (set) Token: 0x0600412F RID: 16687 RVA: 0x0010E0F1 File Offset: 0x0010C2F1
		[Bindable(true)]
		[XmlAttribute("SDesc")]
		public string SDesc
		{
			get
			{
				return base.GetColumnValue<string>(SysLockObject.Columns.SDesc);
			}
			set
			{
				base.SetColumnValue(SysLockObject.Columns.SDesc, value);
			}
		}

		// Token: 0x06004130 RID: 16688 RVA: 0x0010E104 File Offset: 0x0010C304
		public static void Insert(string varMaLuotkham, string varLockedFullname, string varLockedBy, DateTime varLockedTime, string varFunctionCode, string varFunctionName, string varSDesc)
		{
			SysLockObject sysLockObject = new SysLockObject();
			sysLockObject.MaLuotkham = varMaLuotkham;
			sysLockObject.LockedFullname = varLockedFullname;
			sysLockObject.LockedBy = varLockedBy;
			sysLockObject.LockedTime = varLockedTime;
			sysLockObject.FunctionCode = varFunctionCode;
			sysLockObject.FunctionName = varFunctionName;
			sysLockObject.SDesc = varSDesc;
			if (HttpContext.Current != null)
			{
				sysLockObject.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				sysLockObject.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06004131 RID: 16689 RVA: 0x0010E194 File Offset: 0x0010C394
		public static void Update(string varMaLuotkham, string varLockedFullname, string varLockedBy, DateTime varLockedTime, string varFunctionCode, string varFunctionName, string varSDesc)
		{
			SysLockObject sysLockObject = new SysLockObject();
			sysLockObject.MaLuotkham = varMaLuotkham;
			sysLockObject.LockedFullname = varLockedFullname;
			sysLockObject.LockedBy = varLockedBy;
			sysLockObject.LockedTime = varLockedTime;
			sysLockObject.FunctionCode = varFunctionCode;
			sysLockObject.FunctionName = varFunctionName;
			sysLockObject.SDesc = varSDesc;
			sysLockObject.IsNew = false;
			if (HttpContext.Current != null)
			{
				sysLockObject.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				sysLockObject.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x170016E0 RID: 5856
		// (get) Token: 0x06004132 RID: 16690 RVA: 0x0010E22C File Offset: 0x0010C42C
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return SysLockObject.Schema.Columns[0];
			}
		}

		// Token: 0x170016E1 RID: 5857
		// (get) Token: 0x06004133 RID: 16691 RVA: 0x0010E250 File Offset: 0x0010C450
		public static TableSchema.TableColumn LockedFullnameColumn
		{
			get
			{
				return SysLockObject.Schema.Columns[1];
			}
		}

		// Token: 0x170016E2 RID: 5858
		// (get) Token: 0x06004134 RID: 16692 RVA: 0x0010E274 File Offset: 0x0010C474
		public static TableSchema.TableColumn LockedByColumn
		{
			get
			{
				return SysLockObject.Schema.Columns[2];
			}
		}

		// Token: 0x170016E3 RID: 5859
		// (get) Token: 0x06004135 RID: 16693 RVA: 0x0010E298 File Offset: 0x0010C498
		public static TableSchema.TableColumn LockedTimeColumn
		{
			get
			{
				return SysLockObject.Schema.Columns[3];
			}
		}

		// Token: 0x170016E4 RID: 5860
		// (get) Token: 0x06004136 RID: 16694 RVA: 0x0010E2BC File Offset: 0x0010C4BC
		public static TableSchema.TableColumn FunctionCodeColumn
		{
			get
			{
				return SysLockObject.Schema.Columns[4];
			}
		}

		// Token: 0x170016E5 RID: 5861
		// (get) Token: 0x06004137 RID: 16695 RVA: 0x0010E2E0 File Offset: 0x0010C4E0
		public static TableSchema.TableColumn FunctionNameColumn
		{
			get
			{
				return SysLockObject.Schema.Columns[5];
			}
		}

		// Token: 0x170016E6 RID: 5862
		// (get) Token: 0x06004138 RID: 16696 RVA: 0x0010E304 File Offset: 0x0010C504
		public static TableSchema.TableColumn SDescColumn
		{
			get
			{
				return SysLockObject.Schema.Columns[6];
			}
		}

		// Token: 0x06004139 RID: 16697 RVA: 0x0010E328 File Offset: 0x0010C528
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x0600413A RID: 16698 RVA: 0x0010E340 File Offset: 0x0010C540
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x0600413B RID: 16699 RVA: 0x0010E358 File Offset: 0x0010C558
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x0600413C RID: 16700 RVA: 0x0010E360 File Offset: 0x0010C560
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600413D RID: 16701 RVA: 0x0010E369 File Offset: 0x0010C569
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600413E RID: 16702 RVA: 0x0010E372 File Offset: 0x0010C572
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600413F RID: 16703 RVA: 0x0010E37C File Offset: 0x0010C57C
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06004140 RID: 16704 RVA: 0x0010E394 File Offset: 0x0010C594
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06004141 RID: 16705 RVA: 0x0010E3AC File Offset: 0x0010C5AC
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06004142 RID: 16706 RVA: 0x0010E3C4 File Offset: 0x0010C5C4
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06004143 RID: 16707 RVA: 0x0010E3DC File Offset: 0x0010C5DC
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06004144 RID: 16708 RVA: 0x0010E3F4 File Offset: 0x0010C5F4
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06004145 RID: 16709 RVA: 0x0010E40B File Offset: 0x0010C60B
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06004146 RID: 16710 RVA: 0x0010E413 File Offset: 0x0010C613
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06004147 RID: 16711 RVA: 0x0010E41B File Offset: 0x0010C61B
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06004148 RID: 16712 RVA: 0x0010E424 File Offset: 0x0010C624
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06004149 RID: 16713 RVA: 0x0010E43C File Offset: 0x0010C63C
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x0600414A RID: 16714 RVA: 0x0010E454 File Offset: 0x0010C654
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x0600414B RID: 16715 RVA: 0x0010E46C File Offset: 0x0010C66C
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x0600414C RID: 16716 RVA: 0x0010E483 File Offset: 0x0010C683
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x0600414D RID: 16717 RVA: 0x0010E490 File Offset: 0x0010C690
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x0600414E RID: 16718 RVA: 0x0010E4A8 File Offset: 0x0010C6A8
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x0600414F RID: 16719 RVA: 0x0010E4C0 File Offset: 0x0010C6C0
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06004150 RID: 16720 RVA: 0x0010E4D8 File Offset: 0x0010C6D8
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06004151 RID: 16721 RVA: 0x0010E4F0 File Offset: 0x0010C6F0
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06004152 RID: 16722 RVA: 0x0010E508 File Offset: 0x0010C708
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06004153 RID: 16723 RVA: 0x0010E514 File Offset: 0x0010C714
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06004154 RID: 16724 RVA: 0x0010E52B File Offset: 0x0010C72B
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06004155 RID: 16725 RVA: 0x0010E534 File Offset: 0x0010C734
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06004156 RID: 16726 RVA: 0x0010E540 File Offset: 0x0010C740
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06004157 RID: 16727 RVA: 0x0010E557 File Offset: 0x0010C757
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06004158 RID: 16728 RVA: 0x0010E55F File Offset: 0x0010C75F
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06004159 RID: 16729 RVA: 0x0010E567 File Offset: 0x0010C767
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x0600415A RID: 16730 RVA: 0x0010E570 File Offset: 0x0010C770
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x0600415B RID: 16731 RVA: 0x0010E587 File Offset: 0x0010C787
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x0600415C RID: 16732 RVA: 0x0010E590 File Offset: 0x0010C790
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x0600415D RID: 16733 RVA: 0x0010E5A7 File Offset: 0x0010C7A7
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x0600415E RID: 16734 RVA: 0x0010E5B0 File Offset: 0x0010C7B0
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x0600415F RID: 16735 RVA: 0x0010E5C8 File Offset: 0x0010C7C8
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06004160 RID: 16736 RVA: 0x0010E5E0 File Offset: 0x0010C7E0
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020001F9 RID: 505
		public struct Columns
		{
			// Token: 0x04000C64 RID: 3172
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x04000C65 RID: 3173
			public static string LockedFullname = "locked_fullname";

			// Token: 0x04000C66 RID: 3174
			public static string LockedBy = "locked_by";

			// Token: 0x04000C67 RID: 3175
			public static string LockedTime = "locked_time";

			// Token: 0x04000C68 RID: 3176
			public static string FunctionCode = "function_code";

			// Token: 0x04000C69 RID: 3177
			public static string FunctionName = "function_name";

			// Token: 0x04000C6A RID: 3178
			public static string SDesc = "sDesc";
		}
	}
}
