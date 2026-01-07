using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200014C RID: 332
	[Serializable]
	public class SysAdministrator : ActiveRecord<SysAdministrator>, IActiveRecord, IRecordBase
	{
		// Token: 0x06002A38 RID: 10808 RVA: 0x000AEC90 File Offset: 0x000ACE90
		public SysAdministrator()
		{
			SysAdministrator.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06002A39 RID: 10809 RVA: 0x000AECAF File Offset: 0x000ACEAF
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06002A3A RID: 10810 RVA: 0x000AECBC File Offset: 0x000ACEBC
		public SysAdministrator(bool useDatabaseDefaults)
		{
			SysAdministrator.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06002A3B RID: 10811 RVA: 0x000AECEE File Offset: 0x000ACEEE
		public SysAdministrator(object keyID)
		{
			SysAdministrator.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06002A3C RID: 10812 RVA: 0x000AED0E File Offset: 0x000ACF0E
		public SysAdministrator(string columnName, object columnValue)
		{
			SysAdministrator.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06002A3D RID: 10813 RVA: 0x000AED2F File Offset: 0x000ACF2F
		protected static void SetSQLProps()
		{
			SysAdministrator.GetTableSchema();
		}

		// Token: 0x06002A3E RID: 10814 RVA: 0x000AED38 File Offset: 0x000ACF38
		public static Query CreateQuery()
		{
			return new Query(SysAdministrator.Schema);
		}

		// Token: 0x17000E9E RID: 3742
		// (get) Token: 0x06002A3F RID: 10815 RVA: 0x000AED54 File Offset: 0x000ACF54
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

		// Token: 0x06002A40 RID: 10816 RVA: 0x000AED80 File Offset: 0x000ACF80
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

		// Token: 0x17000E9F RID: 3743
		// (get) Token: 0x06002A41 RID: 10817 RVA: 0x000AF0BC File Offset: 0x000AD2BC
		// (set) Token: 0x06002A42 RID: 10818 RVA: 0x000AF0D9 File Offset: 0x000AD2D9
		[XmlAttribute("PkSAdminID")]
		[Bindable(true)]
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

		// Token: 0x17000EA0 RID: 3744
		// (get) Token: 0x06002A43 RID: 10819 RVA: 0x000AF0EC File Offset: 0x000AD2EC
		// (set) Token: 0x06002A44 RID: 10820 RVA: 0x000AF109 File Offset: 0x000AD309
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

		// Token: 0x17000EA1 RID: 3745
		// (get) Token: 0x06002A45 RID: 10821 RVA: 0x000AF11C File Offset: 0x000AD31C
		// (set) Token: 0x06002A46 RID: 10822 RVA: 0x000AF139 File Offset: 0x000AD339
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

		// Token: 0x17000EA2 RID: 3746
		// (get) Token: 0x06002A47 RID: 10823 RVA: 0x000AF14C File Offset: 0x000AD34C
		// (set) Token: 0x06002A48 RID: 10824 RVA: 0x000AF169 File Offset: 0x000AD369
		[Bindable(true)]
		[XmlAttribute("SPWD")]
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

		// Token: 0x17000EA3 RID: 3747
		// (get) Token: 0x06002A49 RID: 10825 RVA: 0x000AF17C File Offset: 0x000AD37C
		// (set) Token: 0x06002A4A RID: 10826 RVA: 0x000AF199 File Offset: 0x000AD399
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

		// Token: 0x17000EA4 RID: 3748
		// (get) Token: 0x06002A4B RID: 10827 RVA: 0x000AF1B0 File Offset: 0x000AD3B0
		// (set) Token: 0x06002A4C RID: 10828 RVA: 0x000AF1CD File Offset: 0x000AD3CD
		[Bindable(true)]
		[XmlAttribute("IYear")]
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

		// Token: 0x06002A4D RID: 10829 RVA: 0x000AF1E4 File Offset: 0x000AD3E4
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

		// Token: 0x06002A4E RID: 10830 RVA: 0x000AF26C File Offset: 0x000AD46C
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

		// Token: 0x17000EA5 RID: 3749
		// (get) Token: 0x06002A4F RID: 10831 RVA: 0x000AF2FC File Offset: 0x000AD4FC
		public static TableSchema.TableColumn PkSAdminIDColumn
		{
			get
			{
				return SysAdministrator.Schema.Columns[0];
			}
		}

		// Token: 0x17000EA6 RID: 3750
		// (get) Token: 0x06002A50 RID: 10832 RVA: 0x000AF320 File Offset: 0x000AD520
		public static TableSchema.TableColumn FpSBranchIDColumn
		{
			get
			{
				return SysAdministrator.Schema.Columns[1];
			}
		}

		// Token: 0x17000EA7 RID: 3751
		// (get) Token: 0x06002A51 RID: 10833 RVA: 0x000AF344 File Offset: 0x000AD544
		public static TableSchema.TableColumn PkSCreatorColumn
		{
			get
			{
				return SysAdministrator.Schema.Columns[2];
			}
		}

		// Token: 0x17000EA8 RID: 3752
		// (get) Token: 0x06002A52 RID: 10834 RVA: 0x000AF368 File Offset: 0x000AD568
		public static TableSchema.TableColumn SPWDColumn
		{
			get
			{
				return SysAdministrator.Schema.Columns[3];
			}
		}

		// Token: 0x17000EA9 RID: 3753
		// (get) Token: 0x06002A53 RID: 10835 RVA: 0x000AF38C File Offset: 0x000AD58C
		public static TableSchema.TableColumn IMonthColumn
		{
			get
			{
				return SysAdministrator.Schema.Columns[4];
			}
		}

		// Token: 0x17000EAA RID: 3754
		// (get) Token: 0x06002A54 RID: 10836 RVA: 0x000AF3B0 File Offset: 0x000AD5B0
		public static TableSchema.TableColumn IYearColumn
		{
			get
			{
				return SysAdministrator.Schema.Columns[5];
			}
		}

		// Token: 0x06002A55 RID: 10837 RVA: 0x000AF3D4 File Offset: 0x000AD5D4
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06002A56 RID: 10838 RVA: 0x000AF3EC File Offset: 0x000AD5EC
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06002A57 RID: 10839 RVA: 0x000AF404 File Offset: 0x000AD604
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06002A58 RID: 10840 RVA: 0x000AF40C File Offset: 0x000AD60C
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002A59 RID: 10841 RVA: 0x000AF415 File Offset: 0x000AD615
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002A5A RID: 10842 RVA: 0x000AF41E File Offset: 0x000AD61E
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002A5B RID: 10843 RVA: 0x000AF428 File Offset: 0x000AD628
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06002A5C RID: 10844 RVA: 0x000AF440 File Offset: 0x000AD640
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06002A5D RID: 10845 RVA: 0x000AF458 File Offset: 0x000AD658
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06002A5E RID: 10846 RVA: 0x000AF470 File Offset: 0x000AD670
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06002A5F RID: 10847 RVA: 0x000AF488 File Offset: 0x000AD688
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06002A60 RID: 10848 RVA: 0x000AF4A0 File Offset: 0x000AD6A0
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06002A61 RID: 10849 RVA: 0x000AF4B7 File Offset: 0x000AD6B7
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06002A62 RID: 10850 RVA: 0x000AF4BF File Offset: 0x000AD6BF
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06002A63 RID: 10851 RVA: 0x000AF4C7 File Offset: 0x000AD6C7
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06002A64 RID: 10852 RVA: 0x000AF4D0 File Offset: 0x000AD6D0
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06002A65 RID: 10853 RVA: 0x000AF4E8 File Offset: 0x000AD6E8
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06002A66 RID: 10854 RVA: 0x000AF500 File Offset: 0x000AD700
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06002A67 RID: 10855 RVA: 0x000AF518 File Offset: 0x000AD718
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06002A68 RID: 10856 RVA: 0x000AF52F File Offset: 0x000AD72F
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06002A69 RID: 10857 RVA: 0x000AF53C File Offset: 0x000AD73C
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06002A6A RID: 10858 RVA: 0x000AF554 File Offset: 0x000AD754
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06002A6B RID: 10859 RVA: 0x000AF56C File Offset: 0x000AD76C
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06002A6C RID: 10860 RVA: 0x000AF584 File Offset: 0x000AD784
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06002A6D RID: 10861 RVA: 0x000AF59C File Offset: 0x000AD79C
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06002A6E RID: 10862 RVA: 0x000AF5B4 File Offset: 0x000AD7B4
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06002A6F RID: 10863 RVA: 0x000AF5C0 File Offset: 0x000AD7C0
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06002A70 RID: 10864 RVA: 0x000AF5D7 File Offset: 0x000AD7D7
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06002A71 RID: 10865 RVA: 0x000AF5E0 File Offset: 0x000AD7E0
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06002A72 RID: 10866 RVA: 0x000AF5EC File Offset: 0x000AD7EC
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06002A73 RID: 10867 RVA: 0x000AF603 File Offset: 0x000AD803
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06002A74 RID: 10868 RVA: 0x000AF60B File Offset: 0x000AD80B
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06002A75 RID: 10869 RVA: 0x000AF613 File Offset: 0x000AD813
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06002A76 RID: 10870 RVA: 0x000AF61C File Offset: 0x000AD81C
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06002A77 RID: 10871 RVA: 0x000AF633 File Offset: 0x000AD833
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06002A78 RID: 10872 RVA: 0x000AF63C File Offset: 0x000AD83C
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06002A79 RID: 10873 RVA: 0x000AF653 File Offset: 0x000AD853
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06002A7A RID: 10874 RVA: 0x000AF65C File Offset: 0x000AD85C
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06002A7B RID: 10875 RVA: 0x000AF674 File Offset: 0x000AD874
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06002A7C RID: 10876 RVA: 0x000AF68C File Offset: 0x000AD88C
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x0200014D RID: 333
		public struct Columns
		{
			// Token: 0x04000800 RID: 2048
			public static string PkSAdminID = "PK_sAdminID";

			// Token: 0x04000801 RID: 2049
			public static string FpSBranchID = "FP_sBranchID";

			// Token: 0x04000802 RID: 2050
			public static string PkSCreator = "PK_sCreator";

			// Token: 0x04000803 RID: 2051
			public static string SPWD = "sPWD";

			// Token: 0x04000804 RID: 2052
			public static string IMonth = "iMonth";

			// Token: 0x04000805 RID: 2053
			public static string IYear = "iYear";
		}
	}
}
