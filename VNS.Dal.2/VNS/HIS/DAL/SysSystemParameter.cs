using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200021C RID: 540
	[Serializable]
	public class SysSystemParameter : ActiveRecord<SysSystemParameter>, IActiveRecord, IRecordBase
	{
		// Token: 0x0600445A RID: 17498 RVA: 0x0011766C File Offset: 0x0011586C
		public SysSystemParameter()
		{
			SysSystemParameter.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x0600445B RID: 17499 RVA: 0x0011768B File Offset: 0x0011588B
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x0600445C RID: 17500 RVA: 0x00117698 File Offset: 0x00115898
		public SysSystemParameter(bool useDatabaseDefaults)
		{
			SysSystemParameter.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x0600445D RID: 17501 RVA: 0x001176CA File Offset: 0x001158CA
		public SysSystemParameter(object keyID)
		{
			SysSystemParameter.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x0600445E RID: 17502 RVA: 0x001176EA File Offset: 0x001158EA
		public SysSystemParameter(string columnName, object columnValue)
		{
			SysSystemParameter.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x0600445F RID: 17503 RVA: 0x0011770B File Offset: 0x0011590B
		protected static void SetSQLProps()
		{
			SysSystemParameter.GetTableSchema();
		}

		// Token: 0x06004460 RID: 17504 RVA: 0x00117714 File Offset: 0x00115914
		public static Query CreateQuery()
		{
			return new Query(SysSystemParameter.Schema);
		}

		// Token: 0x1700179A RID: 6042
		// (get) Token: 0x06004461 RID: 17505 RVA: 0x00117730 File Offset: 0x00115930
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<SysSystemParameter>.BaseSchema == null)
				{
					SysSystemParameter.SetSQLProps();
				}
				return RecordBase<SysSystemParameter>.BaseSchema;
			}
		}

		// Token: 0x06004462 RID: 17506 RVA: 0x0011775C File Offset: 0x0011595C
		private static void GetTableSchema()
		{
			if (!RecordBase<SysSystemParameter>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("Sys_SystemParameters", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "ID";
				tableColumn.DataType = DbType.Int64;
				tableColumn.MaxLength = 0;
				tableColumn.AutoIncrement = true;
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
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "sName";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 100;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "sDataType";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 100;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "sValue";
				tableColumn5.DataType = DbType.String;
				tableColumn5.MaxLength = 100;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = false;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "iMonth";
				tableColumn6.DataType = DbType.Int32;
				tableColumn6.MaxLength = 0;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = false;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "iYear";
				tableColumn7.DataType = DbType.Int32;
				tableColumn7.MaxLength = 0;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = false;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "iStatus";
				tableColumn8.DataType = DbType.Int16;
				tableColumn8.MaxLength = 0;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = false;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "sDesc";
				tableColumn9.DataType = DbType.String;
				tableColumn9.MaxLength = 255;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				RecordBase<SysSystemParameter>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("Sys_SystemParameters", table);
			}
		}

		// Token: 0x1700179B RID: 6043
		// (get) Token: 0x06004463 RID: 17507 RVA: 0x00117C14 File Offset: 0x00115E14
		// (set) Token: 0x06004464 RID: 17508 RVA: 0x00117C31 File Offset: 0x00115E31
		[XmlAttribute("Id")]
		[Bindable(true)]
		public long Id
		{
			get
			{
				return base.GetColumnValue<long>(SysSystemParameter.Columns.Id);
			}
			set
			{
				base.SetColumnValue(SysSystemParameter.Columns.Id, value);
			}
		}

		// Token: 0x1700179C RID: 6044
		// (get) Token: 0x06004465 RID: 17509 RVA: 0x00117C48 File Offset: 0x00115E48
		// (set) Token: 0x06004466 RID: 17510 RVA: 0x00117C65 File Offset: 0x00115E65
		[XmlAttribute("FpSBranchID")]
		[Bindable(true)]
		public string FpSBranchID
		{
			get
			{
				return base.GetColumnValue<string>(SysSystemParameter.Columns.FpSBranchID);
			}
			set
			{
				base.SetColumnValue(SysSystemParameter.Columns.FpSBranchID, value);
			}
		}

		// Token: 0x1700179D RID: 6045
		// (get) Token: 0x06004467 RID: 17511 RVA: 0x00117C78 File Offset: 0x00115E78
		// (set) Token: 0x06004468 RID: 17512 RVA: 0x00117C95 File Offset: 0x00115E95
		[Bindable(true)]
		[XmlAttribute("SName")]
		public string SName
		{
			get
			{
				return base.GetColumnValue<string>(SysSystemParameter.Columns.SName);
			}
			set
			{
				base.SetColumnValue(SysSystemParameter.Columns.SName, value);
			}
		}

		// Token: 0x1700179E RID: 6046
		// (get) Token: 0x06004469 RID: 17513 RVA: 0x00117CA8 File Offset: 0x00115EA8
		// (set) Token: 0x0600446A RID: 17514 RVA: 0x00117CC5 File Offset: 0x00115EC5
		[Bindable(true)]
		[XmlAttribute("SDataType")]
		public string SDataType
		{
			get
			{
				return base.GetColumnValue<string>(SysSystemParameter.Columns.SDataType);
			}
			set
			{
				base.SetColumnValue(SysSystemParameter.Columns.SDataType, value);
			}
		}

		// Token: 0x1700179F RID: 6047
		// (get) Token: 0x0600446B RID: 17515 RVA: 0x00117CD8 File Offset: 0x00115ED8
		// (set) Token: 0x0600446C RID: 17516 RVA: 0x00117CF5 File Offset: 0x00115EF5
		[XmlAttribute("SValue")]
		[Bindable(true)]
		public string SValue
		{
			get
			{
				return base.GetColumnValue<string>(SysSystemParameter.Columns.SValue);
			}
			set
			{
				base.SetColumnValue(SysSystemParameter.Columns.SValue, value);
			}
		}

		// Token: 0x170017A0 RID: 6048
		// (get) Token: 0x0600446D RID: 17517 RVA: 0x00117D08 File Offset: 0x00115F08
		// (set) Token: 0x0600446E RID: 17518 RVA: 0x00117D25 File Offset: 0x00115F25
		[XmlAttribute("IMonth")]
		[Bindable(true)]
		public int IMonth
		{
			get
			{
				return base.GetColumnValue<int>(SysSystemParameter.Columns.IMonth);
			}
			set
			{
				base.SetColumnValue(SysSystemParameter.Columns.IMonth, value);
			}
		}

		// Token: 0x170017A1 RID: 6049
		// (get) Token: 0x0600446F RID: 17519 RVA: 0x00117D3C File Offset: 0x00115F3C
		// (set) Token: 0x06004470 RID: 17520 RVA: 0x00117D59 File Offset: 0x00115F59
		[XmlAttribute("IYear")]
		[Bindable(true)]
		public int IYear
		{
			get
			{
				return base.GetColumnValue<int>(SysSystemParameter.Columns.IYear);
			}
			set
			{
				base.SetColumnValue(SysSystemParameter.Columns.IYear, value);
			}
		}

		// Token: 0x170017A2 RID: 6050
		// (get) Token: 0x06004471 RID: 17521 RVA: 0x00117D70 File Offset: 0x00115F70
		// (set) Token: 0x06004472 RID: 17522 RVA: 0x00117D8D File Offset: 0x00115F8D
		[Bindable(true)]
		[XmlAttribute("IStatus")]
		public short IStatus
		{
			get
			{
				return base.GetColumnValue<short>(SysSystemParameter.Columns.IStatus);
			}
			set
			{
				base.SetColumnValue(SysSystemParameter.Columns.IStatus, value);
			}
		}

		// Token: 0x170017A3 RID: 6051
		// (get) Token: 0x06004473 RID: 17523 RVA: 0x00117DA4 File Offset: 0x00115FA4
		// (set) Token: 0x06004474 RID: 17524 RVA: 0x00117DC1 File Offset: 0x00115FC1
		[Bindable(true)]
		[XmlAttribute("SDesc")]
		public string SDesc
		{
			get
			{
				return base.GetColumnValue<string>(SysSystemParameter.Columns.SDesc);
			}
			set
			{
				base.SetColumnValue(SysSystemParameter.Columns.SDesc, value);
			}
		}

		// Token: 0x06004475 RID: 17525 RVA: 0x00117DD4 File Offset: 0x00115FD4
		public static void Insert(string varFpSBranchID, string varSName, string varSDataType, string varSValue, int varIMonth, int varIYear, short varIStatus, string varSDesc)
		{
			SysSystemParameter sysSystemParameter = new SysSystemParameter();
			sysSystemParameter.FpSBranchID = varFpSBranchID;
			sysSystemParameter.SName = varSName;
			sysSystemParameter.SDataType = varSDataType;
			sysSystemParameter.SValue = varSValue;
			sysSystemParameter.IMonth = varIMonth;
			sysSystemParameter.IYear = varIYear;
			sysSystemParameter.IStatus = varIStatus;
			sysSystemParameter.SDesc = varSDesc;
			if (HttpContext.Current != null)
			{
				sysSystemParameter.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				sysSystemParameter.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06004476 RID: 17526 RVA: 0x00117E6C File Offset: 0x0011606C
		public static void Update(long varId, string varFpSBranchID, string varSName, string varSDataType, string varSValue, int varIMonth, int varIYear, short varIStatus, string varSDesc)
		{
			SysSystemParameter sysSystemParameter = new SysSystemParameter();
			sysSystemParameter.Id = varId;
			sysSystemParameter.FpSBranchID = varFpSBranchID;
			sysSystemParameter.SName = varSName;
			sysSystemParameter.SDataType = varSDataType;
			sysSystemParameter.SValue = varSValue;
			sysSystemParameter.IMonth = varIMonth;
			sysSystemParameter.IYear = varIYear;
			sysSystemParameter.IStatus = varIStatus;
			sysSystemParameter.SDesc = varSDesc;
			sysSystemParameter.IsNew = false;
			if (HttpContext.Current != null)
			{
				sysSystemParameter.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				sysSystemParameter.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x170017A4 RID: 6052
		// (get) Token: 0x06004477 RID: 17527 RVA: 0x00117F14 File Offset: 0x00116114
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return SysSystemParameter.Schema.Columns[0];
			}
		}

		// Token: 0x170017A5 RID: 6053
		// (get) Token: 0x06004478 RID: 17528 RVA: 0x00117F38 File Offset: 0x00116138
		public static TableSchema.TableColumn FpSBranchIDColumn
		{
			get
			{
				return SysSystemParameter.Schema.Columns[1];
			}
		}

		// Token: 0x170017A6 RID: 6054
		// (get) Token: 0x06004479 RID: 17529 RVA: 0x00117F5C File Offset: 0x0011615C
		public static TableSchema.TableColumn SNameColumn
		{
			get
			{
				return SysSystemParameter.Schema.Columns[2];
			}
		}

		// Token: 0x170017A7 RID: 6055
		// (get) Token: 0x0600447A RID: 17530 RVA: 0x00117F80 File Offset: 0x00116180
		public static TableSchema.TableColumn SDataTypeColumn
		{
			get
			{
				return SysSystemParameter.Schema.Columns[3];
			}
		}

		// Token: 0x170017A8 RID: 6056
		// (get) Token: 0x0600447B RID: 17531 RVA: 0x00117FA4 File Offset: 0x001161A4
		public static TableSchema.TableColumn SValueColumn
		{
			get
			{
				return SysSystemParameter.Schema.Columns[4];
			}
		}

		// Token: 0x170017A9 RID: 6057
		// (get) Token: 0x0600447C RID: 17532 RVA: 0x00117FC8 File Offset: 0x001161C8
		public static TableSchema.TableColumn IMonthColumn
		{
			get
			{
				return SysSystemParameter.Schema.Columns[5];
			}
		}

		// Token: 0x170017AA RID: 6058
		// (get) Token: 0x0600447D RID: 17533 RVA: 0x00117FEC File Offset: 0x001161EC
		public static TableSchema.TableColumn IYearColumn
		{
			get
			{
				return SysSystemParameter.Schema.Columns[6];
			}
		}

		// Token: 0x170017AB RID: 6059
		// (get) Token: 0x0600447E RID: 17534 RVA: 0x00118010 File Offset: 0x00116210
		public static TableSchema.TableColumn IStatusColumn
		{
			get
			{
				return SysSystemParameter.Schema.Columns[7];
			}
		}

		// Token: 0x170017AC RID: 6060
		// (get) Token: 0x0600447F RID: 17535 RVA: 0x00118034 File Offset: 0x00116234
		public static TableSchema.TableColumn SDescColumn
		{
			get
			{
				return SysSystemParameter.Schema.Columns[8];
			}
		}

		// Token: 0x06004480 RID: 17536 RVA: 0x00118058 File Offset: 0x00116258
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06004481 RID: 17537 RVA: 0x00118070 File Offset: 0x00116270
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06004482 RID: 17538 RVA: 0x00118088 File Offset: 0x00116288
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06004483 RID: 17539 RVA: 0x00118090 File Offset: 0x00116290
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06004484 RID: 17540 RVA: 0x00118099 File Offset: 0x00116299
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06004485 RID: 17541 RVA: 0x001180A2 File Offset: 0x001162A2
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06004486 RID: 17542 RVA: 0x001180AC File Offset: 0x001162AC
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06004487 RID: 17543 RVA: 0x001180C4 File Offset: 0x001162C4
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06004488 RID: 17544 RVA: 0x001180DC File Offset: 0x001162DC
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06004489 RID: 17545 RVA: 0x001180F4 File Offset: 0x001162F4
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x0600448A RID: 17546 RVA: 0x0011810C File Offset: 0x0011630C
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x0600448B RID: 17547 RVA: 0x00118124 File Offset: 0x00116324
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x0600448C RID: 17548 RVA: 0x0011813B File Offset: 0x0011633B
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x0600448D RID: 17549 RVA: 0x00118143 File Offset: 0x00116343
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x0600448E RID: 17550 RVA: 0x0011814B File Offset: 0x0011634B
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x0600448F RID: 17551 RVA: 0x00118154 File Offset: 0x00116354
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06004490 RID: 17552 RVA: 0x0011816C File Offset: 0x0011636C
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06004491 RID: 17553 RVA: 0x00118184 File Offset: 0x00116384
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06004492 RID: 17554 RVA: 0x0011819C File Offset: 0x0011639C
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06004493 RID: 17555 RVA: 0x001181B3 File Offset: 0x001163B3
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06004494 RID: 17556 RVA: 0x001181C0 File Offset: 0x001163C0
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06004495 RID: 17557 RVA: 0x001181D8 File Offset: 0x001163D8
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06004496 RID: 17558 RVA: 0x001181F0 File Offset: 0x001163F0
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06004497 RID: 17559 RVA: 0x00118208 File Offset: 0x00116408
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06004498 RID: 17560 RVA: 0x00118220 File Offset: 0x00116420
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06004499 RID: 17561 RVA: 0x00118238 File Offset: 0x00116438
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x0600449A RID: 17562 RVA: 0x00118244 File Offset: 0x00116444
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x0600449B RID: 17563 RVA: 0x0011825B File Offset: 0x0011645B
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x0600449C RID: 17564 RVA: 0x00118264 File Offset: 0x00116464
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x0600449D RID: 17565 RVA: 0x00118270 File Offset: 0x00116470
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x0600449E RID: 17566 RVA: 0x00118287 File Offset: 0x00116487
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x0600449F RID: 17567 RVA: 0x0011828F File Offset: 0x0011648F
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060044A0 RID: 17568 RVA: 0x00118297 File Offset: 0x00116497
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060044A1 RID: 17569 RVA: 0x001182A0 File Offset: 0x001164A0
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060044A2 RID: 17570 RVA: 0x001182B7 File Offset: 0x001164B7
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x060044A3 RID: 17571 RVA: 0x001182C0 File Offset: 0x001164C0
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060044A4 RID: 17572 RVA: 0x001182D7 File Offset: 0x001164D7
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x060044A5 RID: 17573 RVA: 0x001182E0 File Offset: 0x001164E0
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060044A6 RID: 17574 RVA: 0x001182F8 File Offset: 0x001164F8
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060044A7 RID: 17575 RVA: 0x00118310 File Offset: 0x00116510
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x0200021D RID: 541
		public struct Columns
		{
			// Token: 0x04000CCE RID: 3278
			public static string Id = "ID";

			// Token: 0x04000CCF RID: 3279
			public static string FpSBranchID = "FP_sBranchID";

			// Token: 0x04000CD0 RID: 3280
			public static string SName = "sName";

			// Token: 0x04000CD1 RID: 3281
			public static string SDataType = "sDataType";

			// Token: 0x04000CD2 RID: 3282
			public static string SValue = "sValue";

			// Token: 0x04000CD3 RID: 3283
			public static string IMonth = "iMonth";

			// Token: 0x04000CD4 RID: 3284
			public static string IYear = "iYear";

			// Token: 0x04000CD5 RID: 3285
			public static string IStatus = "iStatus";

			// Token: 0x04000CD6 RID: 3286
			public static string SDesc = "sDesc";
		}
	}
}
