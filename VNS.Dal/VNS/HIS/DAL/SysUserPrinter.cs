using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001A0 RID: 416
	[Serializable]
	public class SysUserPrinter : ActiveRecord<SysUserPrinter>, IActiveRecord, IRecordBase
	{
		// Token: 0x0600314C RID: 12620 RVA: 0x000C2AB4 File Offset: 0x000C0CB4
		public SysUserPrinter()
		{
			SysUserPrinter.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x0600314D RID: 12621 RVA: 0x000C2AD3 File Offset: 0x000C0CD3
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x0600314E RID: 12622 RVA: 0x000C2AE0 File Offset: 0x000C0CE0
		public SysUserPrinter(bool useDatabaseDefaults)
		{
			SysUserPrinter.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x0600314F RID: 12623 RVA: 0x000C2B12 File Offset: 0x000C0D12
		public SysUserPrinter(object keyID)
		{
			SysUserPrinter.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06003150 RID: 12624 RVA: 0x000C2B32 File Offset: 0x000C0D32
		public SysUserPrinter(string columnName, object columnValue)
		{
			SysUserPrinter.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06003151 RID: 12625 RVA: 0x000C2B53 File Offset: 0x000C0D53
		protected static void SetSQLProps()
		{
			SysUserPrinter.GetTableSchema();
		}

		// Token: 0x06003152 RID: 12626 RVA: 0x000C2B5C File Offset: 0x000C0D5C
		public static Query CreateQuery()
		{
			return new Query(SysUserPrinter.Schema);
		}

		// Token: 0x17001008 RID: 4104
		// (get) Token: 0x06003153 RID: 12627 RVA: 0x000C2B78 File Offset: 0x000C0D78
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<SysUserPrinter>.BaseSchema == null)
				{
					SysUserPrinter.SetSQLProps();
				}
				return RecordBase<SysUserPrinter>.BaseSchema;
			}
		}

		// Token: 0x06003154 RID: 12628 RVA: 0x000C2BA4 File Offset: 0x000C0DA4
		private static void GetTableSchema()
		{
			if (!RecordBase<SysUserPrinter>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("SysUserPrinter", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "Sys_UserName";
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
				tableColumn2.ColumnName = "PagerCopy";
				tableColumn2.DataType = DbType.Int32;
				tableColumn2.MaxLength = 0;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = true;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "Printer_Name";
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
				tableColumn4.ColumnName = "AccountName";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 50;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = true;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "CreatedBy";
				tableColumn5.DataType = DbType.String;
				tableColumn5.MaxLength = 50;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = true;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "InsuranceBy";
				tableColumn6.DataType = DbType.String;
				tableColumn6.MaxLength = 50;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = true;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "HospitalBy";
				tableColumn7.DataType = DbType.String;
				tableColumn7.MaxLength = 50;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				RecordBase<SysUserPrinter>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("SysUserPrinter", table);
			}
		}

		// Token: 0x17001009 RID: 4105
		// (get) Token: 0x06003155 RID: 12629 RVA: 0x000C2F60 File Offset: 0x000C1160
		// (set) Token: 0x06003156 RID: 12630 RVA: 0x000C2F7D File Offset: 0x000C117D
		[XmlAttribute("SysUserName")]
		[Bindable(true)]
		public string SysUserName
		{
			get
			{
				return base.GetColumnValue<string>(SysUserPrinter.Columns.SysUserName);
			}
			set
			{
				base.SetColumnValue(SysUserPrinter.Columns.SysUserName, value);
			}
		}

		// Token: 0x1700100A RID: 4106
		// (get) Token: 0x06003157 RID: 12631 RVA: 0x000C2F90 File Offset: 0x000C1190
		// (set) Token: 0x06003158 RID: 12632 RVA: 0x000C2FAD File Offset: 0x000C11AD
		[Bindable(true)]
		[XmlAttribute("PagerCopy")]
		public int? PagerCopy
		{
			get
			{
				return base.GetColumnValue<int?>(SysUserPrinter.Columns.PagerCopy);
			}
			set
			{
				base.SetColumnValue(SysUserPrinter.Columns.PagerCopy, value);
			}
		}

		// Token: 0x1700100B RID: 4107
		// (get) Token: 0x06003159 RID: 12633 RVA: 0x000C2FC4 File Offset: 0x000C11C4
		// (set) Token: 0x0600315A RID: 12634 RVA: 0x000C2FE1 File Offset: 0x000C11E1
		[XmlAttribute("PrinterName")]
		[Bindable(true)]
		public string PrinterName
		{
			get
			{
				return base.GetColumnValue<string>(SysUserPrinter.Columns.PrinterName);
			}
			set
			{
				base.SetColumnValue(SysUserPrinter.Columns.PrinterName, value);
			}
		}

		// Token: 0x1700100C RID: 4108
		// (get) Token: 0x0600315B RID: 12635 RVA: 0x000C2FF4 File Offset: 0x000C11F4
		// (set) Token: 0x0600315C RID: 12636 RVA: 0x000C3011 File Offset: 0x000C1211
		[XmlAttribute("AccountName")]
		[Bindable(true)]
		public string AccountName
		{
			get
			{
				return base.GetColumnValue<string>(SysUserPrinter.Columns.AccountName);
			}
			set
			{
				base.SetColumnValue(SysUserPrinter.Columns.AccountName, value);
			}
		}

		// Token: 0x1700100D RID: 4109
		// (get) Token: 0x0600315D RID: 12637 RVA: 0x000C3024 File Offset: 0x000C1224
		// (set) Token: 0x0600315E RID: 12638 RVA: 0x000C3041 File Offset: 0x000C1241
		[Bindable(true)]
		[XmlAttribute("CreatedBy")]
		public string CreatedBy
		{
			get
			{
				return base.GetColumnValue<string>(SysUserPrinter.Columns.CreatedBy);
			}
			set
			{
				base.SetColumnValue(SysUserPrinter.Columns.CreatedBy, value);
			}
		}

		// Token: 0x1700100E RID: 4110
		// (get) Token: 0x0600315F RID: 12639 RVA: 0x000C3054 File Offset: 0x000C1254
		// (set) Token: 0x06003160 RID: 12640 RVA: 0x000C3071 File Offset: 0x000C1271
		[XmlAttribute("InsuranceBy")]
		[Bindable(true)]
		public string InsuranceBy
		{
			get
			{
				return base.GetColumnValue<string>(SysUserPrinter.Columns.InsuranceBy);
			}
			set
			{
				base.SetColumnValue(SysUserPrinter.Columns.InsuranceBy, value);
			}
		}

		// Token: 0x1700100F RID: 4111
		// (get) Token: 0x06003161 RID: 12641 RVA: 0x000C3084 File Offset: 0x000C1284
		// (set) Token: 0x06003162 RID: 12642 RVA: 0x000C30A1 File Offset: 0x000C12A1
		[Bindable(true)]
		[XmlAttribute("HospitalBy")]
		public string HospitalBy
		{
			get
			{
				return base.GetColumnValue<string>(SysUserPrinter.Columns.HospitalBy);
			}
			set
			{
				base.SetColumnValue(SysUserPrinter.Columns.HospitalBy, value);
			}
		}

		// Token: 0x06003163 RID: 12643 RVA: 0x000C30B4 File Offset: 0x000C12B4
		public static void Insert(string varSysUserName, int? varPagerCopy, string varPrinterName, string varAccountName, string varCreatedBy, string varInsuranceBy, string varHospitalBy)
		{
			SysUserPrinter sysUserPrinter = new SysUserPrinter();
			sysUserPrinter.SysUserName = varSysUserName;
			sysUserPrinter.PagerCopy = varPagerCopy;
			sysUserPrinter.PrinterName = varPrinterName;
			sysUserPrinter.AccountName = varAccountName;
			sysUserPrinter.CreatedBy = varCreatedBy;
			sysUserPrinter.InsuranceBy = varInsuranceBy;
			sysUserPrinter.HospitalBy = varHospitalBy;
			if (HttpContext.Current != null)
			{
				sysUserPrinter.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				sysUserPrinter.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06003164 RID: 12644 RVA: 0x000C3144 File Offset: 0x000C1344
		public static void Update(string varSysUserName, int? varPagerCopy, string varPrinterName, string varAccountName, string varCreatedBy, string varInsuranceBy, string varHospitalBy)
		{
			SysUserPrinter sysUserPrinter = new SysUserPrinter();
			sysUserPrinter.SysUserName = varSysUserName;
			sysUserPrinter.PagerCopy = varPagerCopy;
			sysUserPrinter.PrinterName = varPrinterName;
			sysUserPrinter.AccountName = varAccountName;
			sysUserPrinter.CreatedBy = varCreatedBy;
			sysUserPrinter.InsuranceBy = varInsuranceBy;
			sysUserPrinter.HospitalBy = varHospitalBy;
			sysUserPrinter.IsNew = false;
			if (HttpContext.Current != null)
			{
				sysUserPrinter.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				sysUserPrinter.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17001010 RID: 4112
		// (get) Token: 0x06003165 RID: 12645 RVA: 0x000C31DC File Offset: 0x000C13DC
		public static TableSchema.TableColumn SysUserNameColumn
		{
			get
			{
				return SysUserPrinter.Schema.Columns[0];
			}
		}

		// Token: 0x17001011 RID: 4113
		// (get) Token: 0x06003166 RID: 12646 RVA: 0x000C3200 File Offset: 0x000C1400
		public static TableSchema.TableColumn PagerCopyColumn
		{
			get
			{
				return SysUserPrinter.Schema.Columns[1];
			}
		}

		// Token: 0x17001012 RID: 4114
		// (get) Token: 0x06003167 RID: 12647 RVA: 0x000C3224 File Offset: 0x000C1424
		public static TableSchema.TableColumn PrinterNameColumn
		{
			get
			{
				return SysUserPrinter.Schema.Columns[2];
			}
		}

		// Token: 0x17001013 RID: 4115
		// (get) Token: 0x06003168 RID: 12648 RVA: 0x000C3248 File Offset: 0x000C1448
		public static TableSchema.TableColumn AccountNameColumn
		{
			get
			{
				return SysUserPrinter.Schema.Columns[3];
			}
		}

		// Token: 0x17001014 RID: 4116
		// (get) Token: 0x06003169 RID: 12649 RVA: 0x000C326C File Offset: 0x000C146C
		public static TableSchema.TableColumn CreatedByColumn
		{
			get
			{
				return SysUserPrinter.Schema.Columns[4];
			}
		}

		// Token: 0x17001015 RID: 4117
		// (get) Token: 0x0600316A RID: 12650 RVA: 0x000C3290 File Offset: 0x000C1490
		public static TableSchema.TableColumn InsuranceByColumn
		{
			get
			{
				return SysUserPrinter.Schema.Columns[5];
			}
		}

		// Token: 0x17001016 RID: 4118
		// (get) Token: 0x0600316B RID: 12651 RVA: 0x000C32B4 File Offset: 0x000C14B4
		public static TableSchema.TableColumn HospitalByColumn
		{
			get
			{
				return SysUserPrinter.Schema.Columns[6];
			}
		}

		// Token: 0x0600316C RID: 12652 RVA: 0x000C32D8 File Offset: 0x000C14D8
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x0600316D RID: 12653 RVA: 0x000C32F0 File Offset: 0x000C14F0
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x0600316E RID: 12654 RVA: 0x000C3308 File Offset: 0x000C1508
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x0600316F RID: 12655 RVA: 0x000C3310 File Offset: 0x000C1510
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003170 RID: 12656 RVA: 0x000C3319 File Offset: 0x000C1519
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003171 RID: 12657 RVA: 0x000C3322 File Offset: 0x000C1522
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003172 RID: 12658 RVA: 0x000C332C File Offset: 0x000C152C
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06003173 RID: 12659 RVA: 0x000C3344 File Offset: 0x000C1544
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06003174 RID: 12660 RVA: 0x000C335C File Offset: 0x000C155C
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06003175 RID: 12661 RVA: 0x000C3374 File Offset: 0x000C1574
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06003176 RID: 12662 RVA: 0x000C338C File Offset: 0x000C158C
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06003177 RID: 12663 RVA: 0x000C33A4 File Offset: 0x000C15A4
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06003178 RID: 12664 RVA: 0x000C33BB File Offset: 0x000C15BB
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06003179 RID: 12665 RVA: 0x000C33C3 File Offset: 0x000C15C3
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x0600317A RID: 12666 RVA: 0x000C33CB File Offset: 0x000C15CB
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x0600317B RID: 12667 RVA: 0x000C33D4 File Offset: 0x000C15D4
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x0600317C RID: 12668 RVA: 0x000C33EC File Offset: 0x000C15EC
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x0600317D RID: 12669 RVA: 0x000C3404 File Offset: 0x000C1604
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x0600317E RID: 12670 RVA: 0x000C341C File Offset: 0x000C161C
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x0600317F RID: 12671 RVA: 0x000C3433 File Offset: 0x000C1633
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06003180 RID: 12672 RVA: 0x000C3440 File Offset: 0x000C1640
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06003181 RID: 12673 RVA: 0x000C3458 File Offset: 0x000C1658
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06003182 RID: 12674 RVA: 0x000C3470 File Offset: 0x000C1670
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06003183 RID: 12675 RVA: 0x000C3488 File Offset: 0x000C1688
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06003184 RID: 12676 RVA: 0x000C34A0 File Offset: 0x000C16A0
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06003185 RID: 12677 RVA: 0x000C34B8 File Offset: 0x000C16B8
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06003186 RID: 12678 RVA: 0x000C34C4 File Offset: 0x000C16C4
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06003187 RID: 12679 RVA: 0x000C34DB File Offset: 0x000C16DB
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06003188 RID: 12680 RVA: 0x000C34E4 File Offset: 0x000C16E4
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06003189 RID: 12681 RVA: 0x000C34F0 File Offset: 0x000C16F0
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x0600318A RID: 12682 RVA: 0x000C3507 File Offset: 0x000C1707
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x0600318B RID: 12683 RVA: 0x000C350F File Offset: 0x000C170F
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x0600318C RID: 12684 RVA: 0x000C3517 File Offset: 0x000C1717
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x0600318D RID: 12685 RVA: 0x000C3520 File Offset: 0x000C1720
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x0600318E RID: 12686 RVA: 0x000C3537 File Offset: 0x000C1737
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x0600318F RID: 12687 RVA: 0x000C3540 File Offset: 0x000C1740
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06003190 RID: 12688 RVA: 0x000C3557 File Offset: 0x000C1757
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06003191 RID: 12689 RVA: 0x000C3560 File Offset: 0x000C1760
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06003192 RID: 12690 RVA: 0x000C3578 File Offset: 0x000C1778
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06003193 RID: 12691 RVA: 0x000C3590 File Offset: 0x000C1790
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020001A1 RID: 417
		public struct Columns
		{
			// Token: 0x040008CA RID: 2250
			public static string SysUserName = "Sys_UserName";

			// Token: 0x040008CB RID: 2251
			public static string PagerCopy = "PagerCopy";

			// Token: 0x040008CC RID: 2252
			public static string PrinterName = "Printer_Name";

			// Token: 0x040008CD RID: 2253
			public static string AccountName = "AccountName";

			// Token: 0x040008CE RID: 2254
			public static string CreatedBy = "CreatedBy";

			// Token: 0x040008CF RID: 2255
			public static string InsuranceBy = "InsuranceBy";

			// Token: 0x040008D0 RID: 2256
			public static string HospitalBy = "HospitalBy";
		}
	}
}
