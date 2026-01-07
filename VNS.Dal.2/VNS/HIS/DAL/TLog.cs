using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000258 RID: 600
	[Serializable]
	public class TLog : ActiveRecord<TLog>, IActiveRecord, IRecordBase
	{
		// Token: 0x060049F3 RID: 18931 RVA: 0x0012887C File Offset: 0x00126A7C
		public TLog()
		{
			TLog.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060049F4 RID: 18932 RVA: 0x0012889B File Offset: 0x00126A9B
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060049F5 RID: 18933 RVA: 0x001288A8 File Offset: 0x00126AA8
		public TLog(bool useDatabaseDefaults)
		{
			TLog.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060049F6 RID: 18934 RVA: 0x001288DA File Offset: 0x00126ADA
		public TLog(object keyID)
		{
			TLog.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060049F7 RID: 18935 RVA: 0x001288FA File Offset: 0x00126AFA
		public TLog(string columnName, object columnValue)
		{
			TLog.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060049F8 RID: 18936 RVA: 0x0012891B File Offset: 0x00126B1B
		protected static void SetSQLProps()
		{
			TLog.GetTableSchema();
		}

		// Token: 0x060049F9 RID: 18937 RVA: 0x00128924 File Offset: 0x00126B24
		public static Query CreateQuery()
		{
			return new Query(TLog.Schema);
		}

		// Token: 0x170018FA RID: 6394
		// (get) Token: 0x060049FA RID: 18938 RVA: 0x00128940 File Offset: 0x00126B40
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<TLog>.BaseSchema == null)
				{
					TLog.SetSQLProps();
				}
				return RecordBase<TLog>.BaseSchema;
			}
		}

		// Token: 0x060049FB RID: 18939 RVA: 0x0012896C File Offset: 0x00126B6C
		private static void GetTableSchema()
		{
			if (!RecordBase<TLog>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("T_Log", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "Log_ID";
				tableColumn.DataType = DbType.Decimal;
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
				tableColumn2.ColumnName = "Log_Source";
				tableColumn2.DataType = DbType.AnsiString;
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
				tableColumn3.ColumnName = "Log_Function_Name";
				tableColumn3.DataType = DbType.AnsiString;
				tableColumn3.MaxLength = 50;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "Log_Action_ID";
				tableColumn4.DataType = DbType.Int16;
				tableColumn4.MaxLength = 0;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = true;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "Log_User";
				tableColumn5.DataType = DbType.AnsiString;
				tableColumn5.MaxLength = 50;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = false;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "Log_Info";
				tableColumn6.DataType = DbType.String;
				tableColumn6.MaxLength = 500;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = false;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "Log_IP";
				tableColumn7.DataType = DbType.AnsiString;
				tableColumn7.MaxLength = 20;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = false;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "Log_MAC_Address";
				tableColumn8.DataType = DbType.AnsiString;
				tableColumn8.MaxLength = 50;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = false;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "Log_Time";
				tableColumn9.DataType = DbType.DateTime;
				tableColumn9.MaxLength = 0;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = false;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "(getdate())";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				RecordBase<TLog>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("T_Log", table);
			}
		}

		// Token: 0x170018FB RID: 6395
		// (get) Token: 0x060049FC RID: 18940 RVA: 0x00128E20 File Offset: 0x00127020
		// (set) Token: 0x060049FD RID: 18941 RVA: 0x00128E3D File Offset: 0x0012703D
		[Bindable(true)]
		[XmlAttribute("LogId")]
		public decimal LogId
		{
			get
			{
				return base.GetColumnValue<decimal>(TLog.Columns.LogId);
			}
			set
			{
				base.SetColumnValue(TLog.Columns.LogId, value);
			}
		}

		// Token: 0x170018FC RID: 6396
		// (get) Token: 0x060049FE RID: 18942 RVA: 0x00128E54 File Offset: 0x00127054
		// (set) Token: 0x060049FF RID: 18943 RVA: 0x00128E71 File Offset: 0x00127071
		[XmlAttribute("LogSource")]
		[Bindable(true)]
		public string LogSource
		{
			get
			{
				return base.GetColumnValue<string>(TLog.Columns.LogSource);
			}
			set
			{
				base.SetColumnValue(TLog.Columns.LogSource, value);
			}
		}

		// Token: 0x170018FD RID: 6397
		// (get) Token: 0x06004A00 RID: 18944 RVA: 0x00128E84 File Offset: 0x00127084
		// (set) Token: 0x06004A01 RID: 18945 RVA: 0x00128EA1 File Offset: 0x001270A1
		[Bindable(true)]
		[XmlAttribute("LogFunctionName")]
		public string LogFunctionName
		{
			get
			{
				return base.GetColumnValue<string>(TLog.Columns.LogFunctionName);
			}
			set
			{
				base.SetColumnValue(TLog.Columns.LogFunctionName, value);
			}
		}

		// Token: 0x170018FE RID: 6398
		// (get) Token: 0x06004A02 RID: 18946 RVA: 0x00128EB4 File Offset: 0x001270B4
		// (set) Token: 0x06004A03 RID: 18947 RVA: 0x00128ED1 File Offset: 0x001270D1
		[Bindable(true)]
		[XmlAttribute("LogActionId")]
		public short? LogActionId
		{
			get
			{
				return base.GetColumnValue<short?>(TLog.Columns.LogActionId);
			}
			set
			{
				base.SetColumnValue(TLog.Columns.LogActionId, value);
			}
		}

		// Token: 0x170018FF RID: 6399
		// (get) Token: 0x06004A04 RID: 18948 RVA: 0x00128EE8 File Offset: 0x001270E8
		// (set) Token: 0x06004A05 RID: 18949 RVA: 0x00128F05 File Offset: 0x00127105
		[Bindable(true)]
		[XmlAttribute("LogUser")]
		public string LogUser
		{
			get
			{
				return base.GetColumnValue<string>(TLog.Columns.LogUser);
			}
			set
			{
				base.SetColumnValue(TLog.Columns.LogUser, value);
			}
		}

		// Token: 0x17001900 RID: 6400
		// (get) Token: 0x06004A06 RID: 18950 RVA: 0x00128F18 File Offset: 0x00127118
		// (set) Token: 0x06004A07 RID: 18951 RVA: 0x00128F35 File Offset: 0x00127135
		[XmlAttribute("LogInfo")]
		[Bindable(true)]
		public string LogInfo
		{
			get
			{
				return base.GetColumnValue<string>(TLog.Columns.LogInfo);
			}
			set
			{
				base.SetColumnValue(TLog.Columns.LogInfo, value);
			}
		}

		// Token: 0x17001901 RID: 6401
		// (get) Token: 0x06004A08 RID: 18952 RVA: 0x00128F48 File Offset: 0x00127148
		// (set) Token: 0x06004A09 RID: 18953 RVA: 0x00128F65 File Offset: 0x00127165
		[Bindable(true)]
		[XmlAttribute("LogIp")]
		public string LogIp
		{
			get
			{
				return base.GetColumnValue<string>(TLog.Columns.LogIp);
			}
			set
			{
				base.SetColumnValue(TLog.Columns.LogIp, value);
			}
		}

		// Token: 0x17001902 RID: 6402
		// (get) Token: 0x06004A0A RID: 18954 RVA: 0x00128F78 File Offset: 0x00127178
		// (set) Token: 0x06004A0B RID: 18955 RVA: 0x00128F95 File Offset: 0x00127195
		[XmlAttribute("LogMacAddress")]
		[Bindable(true)]
		public string LogMacAddress
		{
			get
			{
				return base.GetColumnValue<string>(TLog.Columns.LogMacAddress);
			}
			set
			{
				base.SetColumnValue(TLog.Columns.LogMacAddress, value);
			}
		}

		// Token: 0x17001903 RID: 6403
		// (get) Token: 0x06004A0C RID: 18956 RVA: 0x00128FA8 File Offset: 0x001271A8
		// (set) Token: 0x06004A0D RID: 18957 RVA: 0x00128FC5 File Offset: 0x001271C5
		[XmlAttribute("LogTime")]
		[Bindable(true)]
		public DateTime LogTime
		{
			get
			{
				return base.GetColumnValue<DateTime>(TLog.Columns.LogTime);
			}
			set
			{
				base.SetColumnValue(TLog.Columns.LogTime, value);
			}
		}

		// Token: 0x06004A0E RID: 18958 RVA: 0x00128FDC File Offset: 0x001271DC
		public static void Insert(string varLogSource, string varLogFunctionName, short? varLogActionId, string varLogUser, string varLogInfo, string varLogIp, string varLogMacAddress, DateTime varLogTime)
		{
			TLog tlog = new TLog();
			tlog.LogSource = varLogSource;
			tlog.LogFunctionName = varLogFunctionName;
			tlog.LogActionId = varLogActionId;
			tlog.LogUser = varLogUser;
			tlog.LogInfo = varLogInfo;
			tlog.LogIp = varLogIp;
			tlog.LogMacAddress = varLogMacAddress;
			tlog.LogTime = varLogTime;
			if (HttpContext.Current != null)
			{
				tlog.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tlog.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06004A0F RID: 18959 RVA: 0x00129074 File Offset: 0x00127274
		public static void Update(decimal varLogId, string varLogSource, string varLogFunctionName, short? varLogActionId, string varLogUser, string varLogInfo, string varLogIp, string varLogMacAddress, DateTime varLogTime)
		{
			TLog tlog = new TLog();
			tlog.LogId = varLogId;
			tlog.LogSource = varLogSource;
			tlog.LogFunctionName = varLogFunctionName;
			tlog.LogActionId = varLogActionId;
			tlog.LogUser = varLogUser;
			tlog.LogInfo = varLogInfo;
			tlog.LogIp = varLogIp;
			tlog.LogMacAddress = varLogMacAddress;
			tlog.LogTime = varLogTime;
			tlog.IsNew = false;
			if (HttpContext.Current != null)
			{
				tlog.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tlog.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17001904 RID: 6404
		// (get) Token: 0x06004A10 RID: 18960 RVA: 0x0012911C File Offset: 0x0012731C
		public static TableSchema.TableColumn LogIdColumn
		{
			get
			{
				return TLog.Schema.Columns[0];
			}
		}

		// Token: 0x17001905 RID: 6405
		// (get) Token: 0x06004A11 RID: 18961 RVA: 0x00129140 File Offset: 0x00127340
		public static TableSchema.TableColumn LogSourceColumn
		{
			get
			{
				return TLog.Schema.Columns[1];
			}
		}

		// Token: 0x17001906 RID: 6406
		// (get) Token: 0x06004A12 RID: 18962 RVA: 0x00129164 File Offset: 0x00127364
		public static TableSchema.TableColumn LogFunctionNameColumn
		{
			get
			{
				return TLog.Schema.Columns[2];
			}
		}

		// Token: 0x17001907 RID: 6407
		// (get) Token: 0x06004A13 RID: 18963 RVA: 0x00129188 File Offset: 0x00127388
		public static TableSchema.TableColumn LogActionIdColumn
		{
			get
			{
				return TLog.Schema.Columns[3];
			}
		}

		// Token: 0x17001908 RID: 6408
		// (get) Token: 0x06004A14 RID: 18964 RVA: 0x001291AC File Offset: 0x001273AC
		public static TableSchema.TableColumn LogUserColumn
		{
			get
			{
				return TLog.Schema.Columns[4];
			}
		}

		// Token: 0x17001909 RID: 6409
		// (get) Token: 0x06004A15 RID: 18965 RVA: 0x001291D0 File Offset: 0x001273D0
		public static TableSchema.TableColumn LogInfoColumn
		{
			get
			{
				return TLog.Schema.Columns[5];
			}
		}

		// Token: 0x1700190A RID: 6410
		// (get) Token: 0x06004A16 RID: 18966 RVA: 0x001291F4 File Offset: 0x001273F4
		public static TableSchema.TableColumn LogIpColumn
		{
			get
			{
				return TLog.Schema.Columns[6];
			}
		}

		// Token: 0x1700190B RID: 6411
		// (get) Token: 0x06004A17 RID: 18967 RVA: 0x00129218 File Offset: 0x00127418
		public static TableSchema.TableColumn LogMacAddressColumn
		{
			get
			{
				return TLog.Schema.Columns[7];
			}
		}

		// Token: 0x1700190C RID: 6412
		// (get) Token: 0x06004A18 RID: 18968 RVA: 0x0012923C File Offset: 0x0012743C
		public static TableSchema.TableColumn LogTimeColumn
		{
			get
			{
				return TLog.Schema.Columns[8];
			}
		}

		// Token: 0x06004A19 RID: 18969 RVA: 0x00129260 File Offset: 0x00127460
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06004A1A RID: 18970 RVA: 0x00129278 File Offset: 0x00127478
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06004A1B RID: 18971 RVA: 0x00129290 File Offset: 0x00127490
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06004A1C RID: 18972 RVA: 0x00129298 File Offset: 0x00127498
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06004A1D RID: 18973 RVA: 0x001292A1 File Offset: 0x001274A1
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06004A1E RID: 18974 RVA: 0x001292AA File Offset: 0x001274AA
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06004A1F RID: 18975 RVA: 0x001292B4 File Offset: 0x001274B4
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06004A20 RID: 18976 RVA: 0x001292CC File Offset: 0x001274CC
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06004A21 RID: 18977 RVA: 0x001292E4 File Offset: 0x001274E4
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06004A22 RID: 18978 RVA: 0x001292FC File Offset: 0x001274FC
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06004A23 RID: 18979 RVA: 0x00129314 File Offset: 0x00127514
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06004A24 RID: 18980 RVA: 0x0012932C File Offset: 0x0012752C
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06004A25 RID: 18981 RVA: 0x00129343 File Offset: 0x00127543
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06004A26 RID: 18982 RVA: 0x0012934B File Offset: 0x0012754B
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06004A27 RID: 18983 RVA: 0x00129353 File Offset: 0x00127553
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06004A28 RID: 18984 RVA: 0x0012935C File Offset: 0x0012755C
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06004A29 RID: 18985 RVA: 0x00129374 File Offset: 0x00127574
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06004A2A RID: 18986 RVA: 0x0012938C File Offset: 0x0012758C
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06004A2B RID: 18987 RVA: 0x001293A4 File Offset: 0x001275A4
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06004A2C RID: 18988 RVA: 0x001293BB File Offset: 0x001275BB
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06004A2D RID: 18989 RVA: 0x001293C8 File Offset: 0x001275C8
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06004A2E RID: 18990 RVA: 0x001293E0 File Offset: 0x001275E0
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06004A2F RID: 18991 RVA: 0x001293F8 File Offset: 0x001275F8
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06004A30 RID: 18992 RVA: 0x00129410 File Offset: 0x00127610
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06004A31 RID: 18993 RVA: 0x00129428 File Offset: 0x00127628
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06004A32 RID: 18994 RVA: 0x00129440 File Offset: 0x00127640
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06004A33 RID: 18995 RVA: 0x0012944C File Offset: 0x0012764C
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06004A34 RID: 18996 RVA: 0x00129463 File Offset: 0x00127663
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06004A35 RID: 18997 RVA: 0x0012946C File Offset: 0x0012766C
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06004A36 RID: 18998 RVA: 0x00129478 File Offset: 0x00127678
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06004A37 RID: 18999 RVA: 0x0012948F File Offset: 0x0012768F
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06004A38 RID: 19000 RVA: 0x00129497 File Offset: 0x00127697
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06004A39 RID: 19001 RVA: 0x0012949F File Offset: 0x0012769F
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06004A3A RID: 19002 RVA: 0x001294A8 File Offset: 0x001276A8
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06004A3B RID: 19003 RVA: 0x001294BF File Offset: 0x001276BF
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06004A3C RID: 19004 RVA: 0x001294C8 File Offset: 0x001276C8
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06004A3D RID: 19005 RVA: 0x001294DF File Offset: 0x001276DF
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06004A3E RID: 19006 RVA: 0x001294E8 File Offset: 0x001276E8
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06004A3F RID: 19007 RVA: 0x00129500 File Offset: 0x00127700
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06004A40 RID: 19008 RVA: 0x00129518 File Offset: 0x00127718
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000259 RID: 601
		public struct Columns
		{
			// Token: 0x04000D8D RID: 3469
			public static string LogId = "Log_ID";

			// Token: 0x04000D8E RID: 3470
			public static string LogSource = "Log_Source";

			// Token: 0x04000D8F RID: 3471
			public static string LogFunctionName = "Log_Function_Name";

			// Token: 0x04000D90 RID: 3472
			public static string LogActionId = "Log_Action_ID";

			// Token: 0x04000D91 RID: 3473
			public static string LogUser = "Log_User";

			// Token: 0x04000D92 RID: 3474
			public static string LogInfo = "Log_Info";

			// Token: 0x04000D93 RID: 3475
			public static string LogIp = "Log_IP";

			// Token: 0x04000D94 RID: 3476
			public static string LogMacAddress = "Log_MAC_Address";

			// Token: 0x04000D95 RID: 3477
			public static string LogTime = "Log_Time";
		}
	}
}
