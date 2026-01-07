using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001D4 RID: 468
	[Serializable]
	public class SysAdministrator : ActiveRecord<SysAdministrator>, IActiveRecord, IRecordBase
	{
		// Token: 0x06003E50 RID: 15952 RVA: 0x00106838 File Offset: 0x00104A38
		public SysAdministrator()
		{
			SysAdministrator.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06003E51 RID: 15953 RVA: 0x00106857 File Offset: 0x00104A57
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06003E52 RID: 15954 RVA: 0x00106864 File Offset: 0x00104A64
		public SysAdministrator(bool useDatabaseDefaults)
		{
			SysAdministrator.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06003E53 RID: 15955 RVA: 0x00106896 File Offset: 0x00104A96
		public SysAdministrator(object keyID)
		{
			SysAdministrator.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06003E54 RID: 15956 RVA: 0x001068B6 File Offset: 0x00104AB6
		public SysAdministrator(string columnName, object columnValue)
		{
			SysAdministrator.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06003E55 RID: 15957 RVA: 0x001068D7 File Offset: 0x00104AD7
		protected static void SetSQLProps()
		{
			SysAdministrator.GetTableSchema();
		}

		// Token: 0x06003E56 RID: 15958 RVA: 0x001068E0 File Offset: 0x00104AE0
		public static Query CreateQuery()
		{
			return new Query(SysAdministrator.Schema);
		}

		// Token: 0x17001668 RID: 5736
		// (get) Token: 0x06003E57 RID: 15959 RVA: 0x001068FC File Offset: 0x00104AFC
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<SysAdministrator>.BaseSchema == null)
				{
					SysAdministrator.SetSQLProps();
				}
				return RecordBase<SysAdministrator>.BaseSchema;
			}
		}

		// Token: 0x06003E58 RID: 15960 RVA: 0x00106928 File Offset: 0x00104B28
		private static void GetTableSchema()
		{
			if (!RecordBase<SysAdministrator>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("Sys_Administrator", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "PK_sAdminID";
				tableColumn.DataType = DbType.String;
				tableColumn.MaxLength = 50;
				tableColumn.AutoIncrement = false;
				tableColumn.IsNullable = false;
				tableColumn.IsPrimaryKey = true;
				tableColumn.IsForeignKey = false;
				tableColumn.IsReadOnly = false;
				tableColumn.DefaultSetting = "";
				tableColumn.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn);
				TableSchema.TableColumn tableColumn2 = new TableSchema.TableColumn(table);
				tableColumn2.ColumnName = "FP_sBranchID";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 10;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = true;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "PK_sCreator";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 50;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = true;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "sPWD";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 100;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = true;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "iMonth";
				tableColumn5.DataType = DbType.Int32;
				tableColumn5.MaxLength = 0;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = true;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "iYear";
				tableColumn6.DataType = DbType.Int32;
				tableColumn6.MaxLength = 0;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = true;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				RecordBase<SysAdministrator>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("Sys_Administrator", table);
			}
		}

		// Token: 0x17001669 RID: 5737
		// (get) Token: 0x06003E59 RID: 15961 RVA: 0x00106C64 File Offset: 0x00104E64
		// (set) Token: 0x06003E5A RID: 15962 RVA: 0x00106C81 File Offset: 0x00104E81
		[Bindable(true)]
		[XmlAttribute("PkSAdminID")]
		public string PkSAdminID
		{
			get
			{
				return base.GetColumnValue<string>(SysAdministrator.Columns.PkSAdminID);
			}
			set
			{
				base.SetColumnValue(SysAdministrator.Columns.PkSAdminID, value);
			}
		}

		// Token: 0x1700166A RID: 5738
		// (get) Token: 0x06003E5B RID: 15963 RVA: 0x00106C94 File Offset: 0x00104E94
		// (set) Token: 0x06003E5C RID: 15964 RVA: 0x00106CB1 File Offset: 0x00104EB1
		[XmlAttribute("FpSBranchID")]
		[Bindable(true)]
		public string FpSBranchID
		{
			get
			{
				return base.GetColumnValue<string>(SysAdministrator.Columns.FpSBranchID);
			}
			set
			{
				base.SetColumnValue(SysAdministrator.Columns.FpSBranchID, value);
			}
		}

		// Token: 0x1700166B RID: 5739
		// (get) Token: 0x06003E5D RID: 15965 RVA: 0x00106CC4 File Offset: 0x00104EC4
		// (set) Token: 0x06003E5E RID: 15966 RVA: 0x00106CE1 File Offset: 0x00104EE1
		[XmlAttribute("PkSCreator")]
		[Bindable(true)]
		public string PkSCreator
		{
			get
			{
				return base.GetColumnValue<string>(SysAdministrator.Columns.PkSCreator);
			}
			set
			{
				base.SetColumnValue(SysAdministrator.Columns.PkSCreator, value);
			}
		}

		// Token: 0x1700166C RID: 5740
		// (get) Token: 0x06003E5F RID: 15967 RVA: 0x00106CF4 File Offset: 0x00104EF4
		// (set) Token: 0x06003E60 RID: 15968 RVA: 0x00106D11 File Offset: 0x00104F11
		[XmlAttribute("SPWD")]
		[Bindable(true)]
		public string SPWD
		{
			get
			{
				return base.GetColumnValue<string>(SysAdministrator.Columns.SPWD);
			}
			set
			{
				base.SetColumnValue(SysAdministrator.Columns.SPWD, value);
			}
		}

		// Token: 0x1700166D RID: 5741
		// (get) Token: 0x06003E61 RID: 15969 RVA: 0x00106D24 File Offset: 0x00104F24
		// (set) Token: 0x06003E62 RID: 15970 RVA: 0x00106D41 File Offset: 0x00104F41
		[XmlAttribute("IMonth")]
		[Bindable(true)]
		public int? IMonth
		{
			get
			{
				return base.GetColumnValue<int?>(SysAdministrator.Columns.IMonth);
			}
			set
			{
				base.SetColumnValue(SysAdministrator.Columns.IMonth, value);
			}
		}

		// Token: 0x1700166E RID: 5742
		// (get) Token: 0x06003E63 RID: 15971 RVA: 0x00106D58 File Offset: 0x00104F58
		// (set) Token: 0x06003E64 RID: 15972 RVA: 0x00106D75 File Offset: 0x00104F75
		[XmlAttribute("IYear")]
		[Bindable(true)]
		public int? IYear
		{
			get
			{
				return base.GetColumnValue<int?>(SysAdministrator.Columns.IYear);
			}
			set
			{
				base.SetColumnValue(SysAdministrator.Columns.IYear, value);
			}
		}

		// Token: 0x06003E65 RID: 15973 RVA: 0x00106D8C File Offset: 0x00104F8C
		public static void Insert(string varPkSAdminID, string varFpSBranchID, string varPkSCreator, string varSPWD, int? varIMonth, int? varIYear)
		{
			SysAdministrator sysAdministrator = new SysAdministrator();
			sysAdministrator.PkSAdminID = varPkSAdminID;
			sysAdministrator.FpSBranchID = varFpSBranchID;
			sysAdministrator.PkSCreator = varPkSCreator;
			sysAdministrator.SPWD = varSPWD;
			sysAdministrator.IMonth = varIMonth;
			sysAdministrator.IYear = varIYear;
			if (HttpContext.Current != null)
			{
				sysAdministrator.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				sysAdministrator.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06003E66 RID: 15974 RVA: 0x00106E14 File Offset: 0x00105014
		public static void Update(string varPkSAdminID, string varFpSBranchID, string varPkSCreator, string varSPWD, int? varIMonth, int? varIYear)
		{
			SysAdministrator sysAdministrator = new SysAdministrator();
			sysAdministrator.PkSAdminID = varPkSAdminID;
			sysAdministrator.FpSBranchID = varFpSBranchID;
			sysAdministrator.PkSCreator = varPkSCreator;
			sysAdministrator.SPWD = varSPWD;
			sysAdministrator.IMonth = varIMonth;
			sysAdministrator.IYear = varIYear;
			sysAdministrator.IsNew = false;
			if (HttpContext.Current != null)
			{
				sysAdministrator.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				sysAdministrator.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x1700166F RID: 5743
		// (get) Token: 0x06003E67 RID: 15975 RVA: 0x00106EA4 File Offset: 0x001050A4
		public static TableSchema.TableColumn PkSAdminIDColumn
		{
			get
			{
				return SysAdministrator.Schema.Columns[0];
			}
		}

		// Token: 0x17001670 RID: 5744
		// (get) Token: 0x06003E68 RID: 15976 RVA: 0x00106EC8 File Offset: 0x001050C8
		public static TableSchema.TableColumn FpSBranchIDColumn
		{
			get
			{
				return SysAdministrator.Schema.Columns[1];
			}
		}

		// Token: 0x17001671 RID: 5745
		// (get) Token: 0x06003E69 RID: 15977 RVA: 0x00106EEC File Offset: 0x001050EC
		public static TableSchema.TableColumn PkSCreatorColumn
		{
			get
			{
				return SysAdministrator.Schema.Columns[2];
			}
		}

		// Token: 0x17001672 RID: 5746
		// (get) Token: 0x06003E6A RID: 15978 RVA: 0x00106F10 File Offset: 0x00105110
		public static TableSchema.TableColumn SPWDColumn
		{
			get
			{
				return SysAdministrator.Schema.Columns[3];
			}
		}

		// Token: 0x17001673 RID: 5747
		// (get) Token: 0x06003E6B RID: 15979 RVA: 0x00106F34 File Offset: 0x00105134
		public static TableSchema.TableColumn IMonthColumn
		{
			get
			{
				return SysAdministrator.Schema.Columns[4];
			}
		}

		// Token: 0x17001674 RID: 5748
		// (get) Token: 0x06003E6C RID: 15980 RVA: 0x00106F58 File Offset: 0x00105158
		public static TableSchema.TableColumn IYearColumn
		{
			get
			{
				return SysAdministrator.Schema.Columns[5];
			}
		}

		// Token: 0x06003E6D RID: 15981 RVA: 0x00106F7C File Offset: 0x0010517C
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06003E6E RID: 15982 RVA: 0x00106F94 File Offset: 0x00105194
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06003E6F RID: 15983 RVA: 0x00106FAC File Offset: 0x001051AC
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06003E70 RID: 15984 RVA: 0x00106FB4 File Offset: 0x001051B4
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003E71 RID: 15985 RVA: 0x00106FBD File Offset: 0x001051BD
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003E72 RID: 15986 RVA: 0x00106FC6 File Offset: 0x001051C6
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003E73 RID: 15987 RVA: 0x00106FD0 File Offset: 0x001051D0
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06003E74 RID: 15988 RVA: 0x00106FE8 File Offset: 0x001051E8
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06003E75 RID: 15989 RVA: 0x00107000 File Offset: 0x00105200
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06003E76 RID: 15990 RVA: 0x00107018 File Offset: 0x00105218
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06003E77 RID: 15991 RVA: 0x00107030 File Offset: 0x00105230
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06003E78 RID: 15992 RVA: 0x00107048 File Offset: 0x00105248
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06003E79 RID: 15993 RVA: 0x0010705F File Offset: 0x0010525F
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06003E7A RID: 15994 RVA: 0x00107067 File Offset: 0x00105267
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06003E7B RID: 15995 RVA: 0x0010706F File Offset: 0x0010526F
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06003E7C RID: 15996 RVA: 0x00107078 File Offset: 0x00105278
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06003E7D RID: 15997 RVA: 0x00107090 File Offset: 0x00105290
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06003E7E RID: 15998 RVA: 0x001070A8 File Offset: 0x001052A8
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06003E7F RID: 15999 RVA: 0x001070C0 File Offset: 0x001052C0
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06003E80 RID: 16000 RVA: 0x001070D7 File Offset: 0x001052D7
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06003E81 RID: 16001 RVA: 0x001070E4 File Offset: 0x001052E4
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06003E82 RID: 16002 RVA: 0x001070FC File Offset: 0x001052FC
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06003E83 RID: 16003 RVA: 0x00107114 File Offset: 0x00105314
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06003E84 RID: 16004 RVA: 0x0010712C File Offset: 0x0010532C
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06003E85 RID: 16005 RVA: 0x00107144 File Offset: 0x00105344
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06003E86 RID: 16006 RVA: 0x0010715C File Offset: 0x0010535C
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06003E87 RID: 16007 RVA: 0x00107168 File Offset: 0x00105368
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06003E88 RID: 16008 RVA: 0x0010717F File Offset: 0x0010537F
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06003E89 RID: 16009 RVA: 0x00107188 File Offset: 0x00105388
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06003E8A RID: 16010 RVA: 0x00107194 File Offset: 0x00105394
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06003E8B RID: 16011 RVA: 0x001071AB File Offset: 0x001053AB
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06003E8C RID: 16012 RVA: 0x001071B3 File Offset: 0x001053B3
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06003E8D RID: 16013 RVA: 0x001071BB File Offset: 0x001053BB
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06003E8E RID: 16014 RVA: 0x001071C4 File Offset: 0x001053C4
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06003E8F RID: 16015 RVA: 0x001071DB File Offset: 0x001053DB
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06003E90 RID: 16016 RVA: 0x001071E4 File Offset: 0x001053E4
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06003E91 RID: 16017 RVA: 0x001071FB File Offset: 0x001053FB
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06003E92 RID: 16018 RVA: 0x00107204 File Offset: 0x00105404
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06003E93 RID: 16019 RVA: 0x0010721C File Offset: 0x0010541C
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06003E94 RID: 16020 RVA: 0x00107234 File Offset: 0x00105434
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020001D5 RID: 469
		public struct Columns
		{
			// Token: 0x04000C23 RID: 3107
			public static string PkSAdminID = "PK_sAdminID";

			// Token: 0x04000C24 RID: 3108
			public static string FpSBranchID = "FP_sBranchID";

			// Token: 0x04000C25 RID: 3109
			public static string PkSCreator = "PK_sCreator";

			// Token: 0x04000C26 RID: 3110
			public static string SPWD = "sPWD";

			// Token: 0x04000C27 RID: 3111
			public static string IMonth = "iMonth";

			// Token: 0x04000C28 RID: 3112
			public static string IYear = "iYear";
		}
	}
}
