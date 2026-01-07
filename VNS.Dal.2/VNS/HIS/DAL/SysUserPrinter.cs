using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000230 RID: 560
	[Serializable]
	public class SysUserPrinter : ActiveRecord<SysUserPrinter>, IActiveRecord, IRecordBase
	{
		// Token: 0x06004612 RID: 17938 RVA: 0x0011C51C File Offset: 0x0011A71C
		public SysUserPrinter()
		{
			SysUserPrinter.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06004613 RID: 17939 RVA: 0x0011C53B File Offset: 0x0011A73B
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06004614 RID: 17940 RVA: 0x0011C548 File Offset: 0x0011A748
		public SysUserPrinter(bool useDatabaseDefaults)
		{
			SysUserPrinter.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06004615 RID: 17941 RVA: 0x0011C57A File Offset: 0x0011A77A
		public SysUserPrinter(object keyID)
		{
			SysUserPrinter.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06004616 RID: 17942 RVA: 0x0011C59A File Offset: 0x0011A79A
		public SysUserPrinter(string columnName, object columnValue)
		{
			SysUserPrinter.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06004617 RID: 17943 RVA: 0x0011C5BB File Offset: 0x0011A7BB
		protected static void SetSQLProps()
		{
			SysUserPrinter.GetTableSchema();
		}

		// Token: 0x06004618 RID: 17944 RVA: 0x0011C5C4 File Offset: 0x0011A7C4
		public static Query CreateQuery()
		{
			return new Query(SysUserPrinter.Schema);
		}

		// Token: 0x170017F6 RID: 6134
		// (get) Token: 0x06004619 RID: 17945 RVA: 0x0011C5E0 File Offset: 0x0011A7E0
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

		// Token: 0x0600461A RID: 17946 RVA: 0x0011C60C File Offset: 0x0011A80C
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

		// Token: 0x170017F7 RID: 6135
		// (get) Token: 0x0600461B RID: 17947 RVA: 0x0011C9C8 File Offset: 0x0011ABC8
		// (set) Token: 0x0600461C RID: 17948 RVA: 0x0011C9E5 File Offset: 0x0011ABE5
		[Bindable(true)]
		[XmlAttribute("SysUserName")]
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

		// Token: 0x170017F8 RID: 6136
		// (get) Token: 0x0600461D RID: 17949 RVA: 0x0011C9F8 File Offset: 0x0011ABF8
		// (set) Token: 0x0600461E RID: 17950 RVA: 0x0011CA15 File Offset: 0x0011AC15
		[XmlAttribute("PagerCopy")]
		[Bindable(true)]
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

		// Token: 0x170017F9 RID: 6137
		// (get) Token: 0x0600461F RID: 17951 RVA: 0x0011CA2C File Offset: 0x0011AC2C
		// (set) Token: 0x06004620 RID: 17952 RVA: 0x0011CA49 File Offset: 0x0011AC49
		[Bindable(true)]
		[XmlAttribute("PrinterName")]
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

		// Token: 0x170017FA RID: 6138
		// (get) Token: 0x06004621 RID: 17953 RVA: 0x0011CA5C File Offset: 0x0011AC5C
		// (set) Token: 0x06004622 RID: 17954 RVA: 0x0011CA79 File Offset: 0x0011AC79
		[Bindable(true)]
		[XmlAttribute("AccountName")]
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

		// Token: 0x170017FB RID: 6139
		// (get) Token: 0x06004623 RID: 17955 RVA: 0x0011CA8C File Offset: 0x0011AC8C
		// (set) Token: 0x06004624 RID: 17956 RVA: 0x0011CAA9 File Offset: 0x0011ACA9
		[XmlAttribute("CreatedBy")]
		[Bindable(true)]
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

		// Token: 0x170017FC RID: 6140
		// (get) Token: 0x06004625 RID: 17957 RVA: 0x0011CABC File Offset: 0x0011ACBC
		// (set) Token: 0x06004626 RID: 17958 RVA: 0x0011CAD9 File Offset: 0x0011ACD9
		[Bindable(true)]
		[XmlAttribute("InsuranceBy")]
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

		// Token: 0x170017FD RID: 6141
		// (get) Token: 0x06004627 RID: 17959 RVA: 0x0011CAEC File Offset: 0x0011ACEC
		// (set) Token: 0x06004628 RID: 17960 RVA: 0x0011CB09 File Offset: 0x0011AD09
		[XmlAttribute("HospitalBy")]
		[Bindable(true)]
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

		// Token: 0x06004629 RID: 17961 RVA: 0x0011CB1C File Offset: 0x0011AD1C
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

		// Token: 0x0600462A RID: 17962 RVA: 0x0011CBAC File Offset: 0x0011ADAC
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

		// Token: 0x170017FE RID: 6142
		// (get) Token: 0x0600462B RID: 17963 RVA: 0x0011CC44 File Offset: 0x0011AE44
		public static TableSchema.TableColumn SysUserNameColumn
		{
			get
			{
				return SysUserPrinter.Schema.Columns[0];
			}
		}

		// Token: 0x170017FF RID: 6143
		// (get) Token: 0x0600462C RID: 17964 RVA: 0x0011CC68 File Offset: 0x0011AE68
		public static TableSchema.TableColumn PagerCopyColumn
		{
			get
			{
				return SysUserPrinter.Schema.Columns[1];
			}
		}

		// Token: 0x17001800 RID: 6144
		// (get) Token: 0x0600462D RID: 17965 RVA: 0x0011CC8C File Offset: 0x0011AE8C
		public static TableSchema.TableColumn PrinterNameColumn
		{
			get
			{
				return SysUserPrinter.Schema.Columns[2];
			}
		}

		// Token: 0x17001801 RID: 6145
		// (get) Token: 0x0600462E RID: 17966 RVA: 0x0011CCB0 File Offset: 0x0011AEB0
		public static TableSchema.TableColumn AccountNameColumn
		{
			get
			{
				return SysUserPrinter.Schema.Columns[3];
			}
		}

		// Token: 0x17001802 RID: 6146
		// (get) Token: 0x0600462F RID: 17967 RVA: 0x0011CCD4 File Offset: 0x0011AED4
		public static TableSchema.TableColumn CreatedByColumn
		{
			get
			{
				return SysUserPrinter.Schema.Columns[4];
			}
		}

		// Token: 0x17001803 RID: 6147
		// (get) Token: 0x06004630 RID: 17968 RVA: 0x0011CCF8 File Offset: 0x0011AEF8
		public static TableSchema.TableColumn InsuranceByColumn
		{
			get
			{
				return SysUserPrinter.Schema.Columns[5];
			}
		}

		// Token: 0x17001804 RID: 6148
		// (get) Token: 0x06004631 RID: 17969 RVA: 0x0011CD1C File Offset: 0x0011AF1C
		public static TableSchema.TableColumn HospitalByColumn
		{
			get
			{
				return SysUserPrinter.Schema.Columns[6];
			}
		}

		// Token: 0x06004632 RID: 17970 RVA: 0x0011CD40 File Offset: 0x0011AF40
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06004633 RID: 17971 RVA: 0x0011CD58 File Offset: 0x0011AF58
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06004634 RID: 17972 RVA: 0x0011CD70 File Offset: 0x0011AF70
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06004635 RID: 17973 RVA: 0x0011CD78 File Offset: 0x0011AF78
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06004636 RID: 17974 RVA: 0x0011CD81 File Offset: 0x0011AF81
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06004637 RID: 17975 RVA: 0x0011CD8A File Offset: 0x0011AF8A
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06004638 RID: 17976 RVA: 0x0011CD94 File Offset: 0x0011AF94
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06004639 RID: 17977 RVA: 0x0011CDAC File Offset: 0x0011AFAC
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x0600463A RID: 17978 RVA: 0x0011CDC4 File Offset: 0x0011AFC4
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x0600463B RID: 17979 RVA: 0x0011CDDC File Offset: 0x0011AFDC
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x0600463C RID: 17980 RVA: 0x0011CDF4 File Offset: 0x0011AFF4
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x0600463D RID: 17981 RVA: 0x0011CE0C File Offset: 0x0011B00C
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x0600463E RID: 17982 RVA: 0x0011CE23 File Offset: 0x0011B023
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x0600463F RID: 17983 RVA: 0x0011CE2B File Offset: 0x0011B02B
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06004640 RID: 17984 RVA: 0x0011CE33 File Offset: 0x0011B033
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06004641 RID: 17985 RVA: 0x0011CE3C File Offset: 0x0011B03C
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06004642 RID: 17986 RVA: 0x0011CE54 File Offset: 0x0011B054
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06004643 RID: 17987 RVA: 0x0011CE6C File Offset: 0x0011B06C
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06004644 RID: 17988 RVA: 0x0011CE84 File Offset: 0x0011B084
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06004645 RID: 17989 RVA: 0x0011CE9B File Offset: 0x0011B09B
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06004646 RID: 17990 RVA: 0x0011CEA8 File Offset: 0x0011B0A8
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06004647 RID: 17991 RVA: 0x0011CEC0 File Offset: 0x0011B0C0
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06004648 RID: 17992 RVA: 0x0011CED8 File Offset: 0x0011B0D8
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06004649 RID: 17993 RVA: 0x0011CEF0 File Offset: 0x0011B0F0
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x0600464A RID: 17994 RVA: 0x0011CF08 File Offset: 0x0011B108
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x0600464B RID: 17995 RVA: 0x0011CF20 File Offset: 0x0011B120
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x0600464C RID: 17996 RVA: 0x0011CF2C File Offset: 0x0011B12C
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x0600464D RID: 17997 RVA: 0x0011CF43 File Offset: 0x0011B143
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x0600464E RID: 17998 RVA: 0x0011CF4C File Offset: 0x0011B14C
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x0600464F RID: 17999 RVA: 0x0011CF58 File Offset: 0x0011B158
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06004650 RID: 18000 RVA: 0x0011CF6F File Offset: 0x0011B16F
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06004651 RID: 18001 RVA: 0x0011CF77 File Offset: 0x0011B177
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06004652 RID: 18002 RVA: 0x0011CF7F File Offset: 0x0011B17F
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06004653 RID: 18003 RVA: 0x0011CF88 File Offset: 0x0011B188
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06004654 RID: 18004 RVA: 0x0011CF9F File Offset: 0x0011B19F
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06004655 RID: 18005 RVA: 0x0011CFA8 File Offset: 0x0011B1A8
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06004656 RID: 18006 RVA: 0x0011CFBF File Offset: 0x0011B1BF
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06004657 RID: 18007 RVA: 0x0011CFC8 File Offset: 0x0011B1C8
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06004658 RID: 18008 RVA: 0x0011CFE0 File Offset: 0x0011B1E0
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06004659 RID: 18009 RVA: 0x0011CFF8 File Offset: 0x0011B1F8
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000231 RID: 561
		public struct Columns
		{
			// Token: 0x04000D01 RID: 3329
			public static string SysUserName = "Sys_UserName";

			// Token: 0x04000D02 RID: 3330
			public static string PagerCopy = "PagerCopy";

			// Token: 0x04000D03 RID: 3331
			public static string PrinterName = "Printer_Name";

			// Token: 0x04000D04 RID: 3332
			public static string AccountName = "AccountName";

			// Token: 0x04000D05 RID: 3333
			public static string CreatedBy = "CreatedBy";

			// Token: 0x04000D06 RID: 3334
			public static string InsuranceBy = "InsuranceBy";

			// Token: 0x04000D07 RID: 3335
			public static string HospitalBy = "HospitalBy";
		}
	}
}
