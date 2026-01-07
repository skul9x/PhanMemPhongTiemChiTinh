using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000228 RID: 552
	[Serializable]
	public class SysTrinhky : ActiveRecord<SysTrinhky>, IActiveRecord, IRecordBase
	{
		// Token: 0x0600456E RID: 17774 RVA: 0x0011A9C0 File Offset: 0x00118BC0
		public SysTrinhky()
		{
			SysTrinhky.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x0600456F RID: 17775 RVA: 0x0011A9DF File Offset: 0x00118BDF
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06004570 RID: 17776 RVA: 0x0011A9EC File Offset: 0x00118BEC
		public SysTrinhky(bool useDatabaseDefaults)
		{
			SysTrinhky.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06004571 RID: 17777 RVA: 0x0011AA1E File Offset: 0x00118C1E
		public SysTrinhky(object keyID)
		{
			SysTrinhky.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06004572 RID: 17778 RVA: 0x0011AA3E File Offset: 0x00118C3E
		public SysTrinhky(string columnName, object columnValue)
		{
			SysTrinhky.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06004573 RID: 17779 RVA: 0x0011AA5F File Offset: 0x00118C5F
		protected static void SetSQLProps()
		{
			SysTrinhky.GetTableSchema();
		}

		// Token: 0x06004574 RID: 17780 RVA: 0x0011AA68 File Offset: 0x00118C68
		public static Query CreateQuery()
		{
			return new Query(SysTrinhky.Schema);
		}

		// Token: 0x170017DA RID: 6106
		// (get) Token: 0x06004575 RID: 17781 RVA: 0x0011AA84 File Offset: 0x00118C84
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<SysTrinhky>.BaseSchema == null)
				{
					SysTrinhky.SetSQLProps();
				}
				return RecordBase<SysTrinhky>.BaseSchema;
			}
		}

		// Token: 0x06004576 RID: 17782 RVA: 0x0011AAB0 File Offset: 0x00118CB0
		private static void GetTableSchema()
		{
			if (!RecordBase<SysTrinhky>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("Sys_Trinhky", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "ReportName";
				tableColumn.DataType = DbType.String;
				tableColumn.MaxLength = 300;
				tableColumn.AutoIncrement = false;
				tableColumn.IsNullable = false;
				tableColumn.IsPrimaryKey = true;
				tableColumn.IsForeignKey = false;
				tableColumn.IsReadOnly = false;
				tableColumn.DefaultSetting = "";
				tableColumn.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn);
				TableSchema.TableColumn tableColumn2 = new TableSchema.TableColumn(table);
				tableColumn2.ColumnName = "ObjectName";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 100;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = true;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "trinhky";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 1073741823;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = true;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				RecordBase<SysTrinhky>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("Sys_Trinhky", table);
			}
		}

		// Token: 0x170017DB RID: 6107
		// (get) Token: 0x06004577 RID: 17783 RVA: 0x0011AC7C File Offset: 0x00118E7C
		// (set) Token: 0x06004578 RID: 17784 RVA: 0x0011AC99 File Offset: 0x00118E99
		[Bindable(true)]
		[XmlAttribute("ReportName")]
		public string ReportName
		{
			get
			{
				return base.GetColumnValue<string>(SysTrinhky.Columns.ReportName);
			}
			set
			{
				base.SetColumnValue(SysTrinhky.Columns.ReportName, value);
			}
		}

		// Token: 0x170017DC RID: 6108
		// (get) Token: 0x06004579 RID: 17785 RVA: 0x0011ACAC File Offset: 0x00118EAC
		// (set) Token: 0x0600457A RID: 17786 RVA: 0x0011ACC9 File Offset: 0x00118EC9
		[Bindable(true)]
		[XmlAttribute("ObjectName")]
		public string ObjectName
		{
			get
			{
				return base.GetColumnValue<string>(SysTrinhky.Columns.ObjectName);
			}
			set
			{
				base.SetColumnValue(SysTrinhky.Columns.ObjectName, value);
			}
		}

		// Token: 0x170017DD RID: 6109
		// (get) Token: 0x0600457B RID: 17787 RVA: 0x0011ACDC File Offset: 0x00118EDC
		// (set) Token: 0x0600457C RID: 17788 RVA: 0x0011ACF9 File Offset: 0x00118EF9
		[Bindable(true)]
		[XmlAttribute("Trinhky")]
		public string Trinhky
		{
			get
			{
				return base.GetColumnValue<string>(SysTrinhky.Columns.Trinhky);
			}
			set
			{
				base.SetColumnValue(SysTrinhky.Columns.Trinhky, value);
			}
		}

		// Token: 0x0600457D RID: 17789 RVA: 0x0011AD0C File Offset: 0x00118F0C
		public static void Insert(string varReportName, string varObjectName, string varTrinhky)
		{
			SysTrinhky sysTrinhky = new SysTrinhky();
			sysTrinhky.ReportName = varReportName;
			sysTrinhky.ObjectName = varObjectName;
			sysTrinhky.Trinhky = varTrinhky;
			if (HttpContext.Current != null)
			{
				sysTrinhky.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				sysTrinhky.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x0600457E RID: 17790 RVA: 0x0011AD78 File Offset: 0x00118F78
		public static void Update(string varReportName, string varObjectName, string varTrinhky)
		{
			SysTrinhky sysTrinhky = new SysTrinhky();
			sysTrinhky.ReportName = varReportName;
			sysTrinhky.ObjectName = varObjectName;
			sysTrinhky.Trinhky = varTrinhky;
			sysTrinhky.IsNew = false;
			if (HttpContext.Current != null)
			{
				sysTrinhky.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				sysTrinhky.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x170017DE RID: 6110
		// (get) Token: 0x0600457F RID: 17791 RVA: 0x0011ADEC File Offset: 0x00118FEC
		public static TableSchema.TableColumn ReportNameColumn
		{
			get
			{
				return SysTrinhky.Schema.Columns[0];
			}
		}

		// Token: 0x170017DF RID: 6111
		// (get) Token: 0x06004580 RID: 17792 RVA: 0x0011AE10 File Offset: 0x00119010
		public static TableSchema.TableColumn ObjectNameColumn
		{
			get
			{
				return SysTrinhky.Schema.Columns[1];
			}
		}

		// Token: 0x170017E0 RID: 6112
		// (get) Token: 0x06004581 RID: 17793 RVA: 0x0011AE34 File Offset: 0x00119034
		public static TableSchema.TableColumn TrinhkyColumn
		{
			get
			{
				return SysTrinhky.Schema.Columns[2];
			}
		}

		// Token: 0x06004582 RID: 17794 RVA: 0x0011AE58 File Offset: 0x00119058
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06004583 RID: 17795 RVA: 0x0011AE70 File Offset: 0x00119070
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06004584 RID: 17796 RVA: 0x0011AE88 File Offset: 0x00119088
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06004585 RID: 17797 RVA: 0x0011AE90 File Offset: 0x00119090
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06004586 RID: 17798 RVA: 0x0011AE99 File Offset: 0x00119099
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06004587 RID: 17799 RVA: 0x0011AEA2 File Offset: 0x001190A2
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06004588 RID: 17800 RVA: 0x0011AEAC File Offset: 0x001190AC
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06004589 RID: 17801 RVA: 0x0011AEC4 File Offset: 0x001190C4
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x0600458A RID: 17802 RVA: 0x0011AEDC File Offset: 0x001190DC
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x0600458B RID: 17803 RVA: 0x0011AEF4 File Offset: 0x001190F4
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x0600458C RID: 17804 RVA: 0x0011AF0C File Offset: 0x0011910C
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x0600458D RID: 17805 RVA: 0x0011AF24 File Offset: 0x00119124
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x0600458E RID: 17806 RVA: 0x0011AF3B File Offset: 0x0011913B
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x0600458F RID: 17807 RVA: 0x0011AF43 File Offset: 0x00119143
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06004590 RID: 17808 RVA: 0x0011AF4B File Offset: 0x0011914B
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06004591 RID: 17809 RVA: 0x0011AF54 File Offset: 0x00119154
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06004592 RID: 17810 RVA: 0x0011AF6C File Offset: 0x0011916C
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06004593 RID: 17811 RVA: 0x0011AF84 File Offset: 0x00119184
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06004594 RID: 17812 RVA: 0x0011AF9C File Offset: 0x0011919C
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06004595 RID: 17813 RVA: 0x0011AFB3 File Offset: 0x001191B3
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06004596 RID: 17814 RVA: 0x0011AFC0 File Offset: 0x001191C0
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06004597 RID: 17815 RVA: 0x0011AFD8 File Offset: 0x001191D8
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06004598 RID: 17816 RVA: 0x0011AFF0 File Offset: 0x001191F0
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06004599 RID: 17817 RVA: 0x0011B008 File Offset: 0x00119208
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x0600459A RID: 17818 RVA: 0x0011B020 File Offset: 0x00119220
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x0600459B RID: 17819 RVA: 0x0011B038 File Offset: 0x00119238
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x0600459C RID: 17820 RVA: 0x0011B044 File Offset: 0x00119244
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x0600459D RID: 17821 RVA: 0x0011B05B File Offset: 0x0011925B
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x0600459E RID: 17822 RVA: 0x0011B064 File Offset: 0x00119264
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x0600459F RID: 17823 RVA: 0x0011B070 File Offset: 0x00119270
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060045A0 RID: 17824 RVA: 0x0011B087 File Offset: 0x00119287
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060045A1 RID: 17825 RVA: 0x0011B08F File Offset: 0x0011928F
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060045A2 RID: 17826 RVA: 0x0011B097 File Offset: 0x00119297
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060045A3 RID: 17827 RVA: 0x0011B0A0 File Offset: 0x001192A0
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060045A4 RID: 17828 RVA: 0x0011B0B7 File Offset: 0x001192B7
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x060045A5 RID: 17829 RVA: 0x0011B0C0 File Offset: 0x001192C0
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060045A6 RID: 17830 RVA: 0x0011B0D7 File Offset: 0x001192D7
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x060045A7 RID: 17831 RVA: 0x0011B0E0 File Offset: 0x001192E0
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060045A8 RID: 17832 RVA: 0x0011B0F8 File Offset: 0x001192F8
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060045A9 RID: 17833 RVA: 0x0011B110 File Offset: 0x00119310
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000229 RID: 553
		public struct Columns
		{
			// Token: 0x04000CF1 RID: 3313
			public static string ReportName = "ReportName";

			// Token: 0x04000CF2 RID: 3314
			public static string ObjectName = "ObjectName";

			// Token: 0x04000CF3 RID: 3315
			public static string Trinhky = "trinhky";
		}
	}
}
