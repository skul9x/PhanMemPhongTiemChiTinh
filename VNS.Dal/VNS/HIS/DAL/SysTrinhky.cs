using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000198 RID: 408
	[Serializable]
	public class SysTrinhky : ActiveRecord<SysTrinhky>, IActiveRecord, IRecordBase
	{
		// Token: 0x060030A8 RID: 12456 RVA: 0x000C0F58 File Offset: 0x000BF158
		public SysTrinhky()
		{
			SysTrinhky.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060030A9 RID: 12457 RVA: 0x000C0F77 File Offset: 0x000BF177
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060030AA RID: 12458 RVA: 0x000C0F84 File Offset: 0x000BF184
		public SysTrinhky(bool useDatabaseDefaults)
		{
			SysTrinhky.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060030AB RID: 12459 RVA: 0x000C0FB6 File Offset: 0x000BF1B6
		public SysTrinhky(object keyID)
		{
			SysTrinhky.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060030AC RID: 12460 RVA: 0x000C0FD6 File Offset: 0x000BF1D6
		public SysTrinhky(string columnName, object columnValue)
		{
			SysTrinhky.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060030AD RID: 12461 RVA: 0x000C0FF7 File Offset: 0x000BF1F7
		protected static void SetSQLProps()
		{
			SysTrinhky.GetTableSchema();
		}

		// Token: 0x060030AE RID: 12462 RVA: 0x000C1000 File Offset: 0x000BF200
		public static Query CreateQuery()
		{
			return new Query(SysTrinhky.Schema);
		}

		// Token: 0x17000FEC RID: 4076
		// (get) Token: 0x060030AF RID: 12463 RVA: 0x000C101C File Offset: 0x000BF21C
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

		// Token: 0x060030B0 RID: 12464 RVA: 0x000C1048 File Offset: 0x000BF248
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

		// Token: 0x17000FED RID: 4077
		// (get) Token: 0x060030B1 RID: 12465 RVA: 0x000C1214 File Offset: 0x000BF414
		// (set) Token: 0x060030B2 RID: 12466 RVA: 0x000C1231 File Offset: 0x000BF431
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

		// Token: 0x17000FEE RID: 4078
		// (get) Token: 0x060030B3 RID: 12467 RVA: 0x000C1244 File Offset: 0x000BF444
		// (set) Token: 0x060030B4 RID: 12468 RVA: 0x000C1261 File Offset: 0x000BF461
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

		// Token: 0x17000FEF RID: 4079
		// (get) Token: 0x060030B5 RID: 12469 RVA: 0x000C1274 File Offset: 0x000BF474
		// (set) Token: 0x060030B6 RID: 12470 RVA: 0x000C1291 File Offset: 0x000BF491
		[XmlAttribute("Trinhky")]
		[Bindable(true)]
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

		// Token: 0x060030B7 RID: 12471 RVA: 0x000C12A4 File Offset: 0x000BF4A4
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

		// Token: 0x060030B8 RID: 12472 RVA: 0x000C1310 File Offset: 0x000BF510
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

		// Token: 0x17000FF0 RID: 4080
		// (get) Token: 0x060030B9 RID: 12473 RVA: 0x000C1384 File Offset: 0x000BF584
		public static TableSchema.TableColumn ReportNameColumn
		{
			get
			{
				return SysTrinhky.Schema.Columns[0];
			}
		}

		// Token: 0x17000FF1 RID: 4081
		// (get) Token: 0x060030BA RID: 12474 RVA: 0x000C13A8 File Offset: 0x000BF5A8
		public static TableSchema.TableColumn ObjectNameColumn
		{
			get
			{
				return SysTrinhky.Schema.Columns[1];
			}
		}

		// Token: 0x17000FF2 RID: 4082
		// (get) Token: 0x060030BB RID: 12475 RVA: 0x000C13CC File Offset: 0x000BF5CC
		public static TableSchema.TableColumn TrinhkyColumn
		{
			get
			{
				return SysTrinhky.Schema.Columns[2];
			}
		}

		// Token: 0x060030BC RID: 12476 RVA: 0x000C13F0 File Offset: 0x000BF5F0
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060030BD RID: 12477 RVA: 0x000C1408 File Offset: 0x000BF608
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060030BE RID: 12478 RVA: 0x000C1420 File Offset: 0x000BF620
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060030BF RID: 12479 RVA: 0x000C1428 File Offset: 0x000BF628
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060030C0 RID: 12480 RVA: 0x000C1431 File Offset: 0x000BF631
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060030C1 RID: 12481 RVA: 0x000C143A File Offset: 0x000BF63A
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060030C2 RID: 12482 RVA: 0x000C1444 File Offset: 0x000BF644
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060030C3 RID: 12483 RVA: 0x000C145C File Offset: 0x000BF65C
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060030C4 RID: 12484 RVA: 0x000C1474 File Offset: 0x000BF674
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060030C5 RID: 12485 RVA: 0x000C148C File Offset: 0x000BF68C
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060030C6 RID: 12486 RVA: 0x000C14A4 File Offset: 0x000BF6A4
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060030C7 RID: 12487 RVA: 0x000C14BC File Offset: 0x000BF6BC
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060030C8 RID: 12488 RVA: 0x000C14D3 File Offset: 0x000BF6D3
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060030C9 RID: 12489 RVA: 0x000C14DB File Offset: 0x000BF6DB
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060030CA RID: 12490 RVA: 0x000C14E3 File Offset: 0x000BF6E3
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060030CB RID: 12491 RVA: 0x000C14EC File Offset: 0x000BF6EC
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060030CC RID: 12492 RVA: 0x000C1504 File Offset: 0x000BF704
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060030CD RID: 12493 RVA: 0x000C151C File Offset: 0x000BF71C
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060030CE RID: 12494 RVA: 0x000C1534 File Offset: 0x000BF734
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060030CF RID: 12495 RVA: 0x000C154B File Offset: 0x000BF74B
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060030D0 RID: 12496 RVA: 0x000C1558 File Offset: 0x000BF758
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060030D1 RID: 12497 RVA: 0x000C1570 File Offset: 0x000BF770
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060030D2 RID: 12498 RVA: 0x000C1588 File Offset: 0x000BF788
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060030D3 RID: 12499 RVA: 0x000C15A0 File Offset: 0x000BF7A0
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060030D4 RID: 12500 RVA: 0x000C15B8 File Offset: 0x000BF7B8
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060030D5 RID: 12501 RVA: 0x000C15D0 File Offset: 0x000BF7D0
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060030D6 RID: 12502 RVA: 0x000C15DC File Offset: 0x000BF7DC
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060030D7 RID: 12503 RVA: 0x000C15F3 File Offset: 0x000BF7F3
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060030D8 RID: 12504 RVA: 0x000C15FC File Offset: 0x000BF7FC
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060030D9 RID: 12505 RVA: 0x000C1608 File Offset: 0x000BF808
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060030DA RID: 12506 RVA: 0x000C161F File Offset: 0x000BF81F
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060030DB RID: 12507 RVA: 0x000C1627 File Offset: 0x000BF827
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060030DC RID: 12508 RVA: 0x000C162F File Offset: 0x000BF82F
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060030DD RID: 12509 RVA: 0x000C1638 File Offset: 0x000BF838
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060030DE RID: 12510 RVA: 0x000C164F File Offset: 0x000BF84F
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x060030DF RID: 12511 RVA: 0x000C1658 File Offset: 0x000BF858
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060030E0 RID: 12512 RVA: 0x000C166F File Offset: 0x000BF86F
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x060030E1 RID: 12513 RVA: 0x000C1678 File Offset: 0x000BF878
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060030E2 RID: 12514 RVA: 0x000C1690 File Offset: 0x000BF890
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060030E3 RID: 12515 RVA: 0x000C16A8 File Offset: 0x000BF8A8
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000199 RID: 409
		public struct Columns
		{
			// Token: 0x040008BA RID: 2234
			public static string ReportName = "ReportName";

			// Token: 0x040008BB RID: 2235
			public static string ObjectName = "ObjectName";

			// Token: 0x040008BC RID: 2236
			public static string Trinhky = "trinhky";
		}
	}
}
