using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001C4 RID: 452
	[Serializable]
	public class TLog : ActiveRecord<TLog>, IActiveRecord, IRecordBase
	{
		// Token: 0x060034DE RID: 13534 RVA: 0x000CE170 File Offset: 0x000CC370
		public TLog()
		{
			TLog.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060034DF RID: 13535 RVA: 0x000CE18F File Offset: 0x000CC38F
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060034E0 RID: 13536 RVA: 0x000CE19C File Offset: 0x000CC39C
		public TLog(bool useDatabaseDefaults)
		{
			TLog.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060034E1 RID: 13537 RVA: 0x000CE1CE File Offset: 0x000CC3CE
		public TLog(object keyID)
		{
			TLog.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060034E2 RID: 13538 RVA: 0x000CE1EE File Offset: 0x000CC3EE
		public TLog(string columnName, object columnValue)
		{
			TLog.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060034E3 RID: 13539 RVA: 0x000CE20F File Offset: 0x000CC40F
		protected static void SetSQLProps()
		{
			TLog.GetTableSchema();
		}

		// Token: 0x060034E4 RID: 13540 RVA: 0x000CE218 File Offset: 0x000CC418
		public static Query CreateQuery()
		{
			return new Query(TLog.Schema);
		}

		// Token: 0x17001100 RID: 4352
		// (get) Token: 0x060034E5 RID: 13541 RVA: 0x000CE234 File Offset: 0x000CC434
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

		// Token: 0x060034E6 RID: 13542 RVA: 0x000CE260 File Offset: 0x000CC460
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

		// Token: 0x17001101 RID: 4353
		// (get) Token: 0x060034E7 RID: 13543 RVA: 0x000CE714 File Offset: 0x000CC914
		// (set) Token: 0x060034E8 RID: 13544 RVA: 0x000CE731 File Offset: 0x000CC931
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

		// Token: 0x17001102 RID: 4354
		// (get) Token: 0x060034E9 RID: 13545 RVA: 0x000CE748 File Offset: 0x000CC948
		// (set) Token: 0x060034EA RID: 13546 RVA: 0x000CE765 File Offset: 0x000CC965
		[Bindable(true)]
		[XmlAttribute("LogSource")]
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

		// Token: 0x17001103 RID: 4355
		// (get) Token: 0x060034EB RID: 13547 RVA: 0x000CE778 File Offset: 0x000CC978
		// (set) Token: 0x060034EC RID: 13548 RVA: 0x000CE795 File Offset: 0x000CC995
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

		// Token: 0x17001104 RID: 4356
		// (get) Token: 0x060034ED RID: 13549 RVA: 0x000CE7A8 File Offset: 0x000CC9A8
		// (set) Token: 0x060034EE RID: 13550 RVA: 0x000CE7C5 File Offset: 0x000CC9C5
		[XmlAttribute("LogActionId")]
		[Bindable(true)]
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

		// Token: 0x17001105 RID: 4357
		// (get) Token: 0x060034EF RID: 13551 RVA: 0x000CE7DC File Offset: 0x000CC9DC
		// (set) Token: 0x060034F0 RID: 13552 RVA: 0x000CE7F9 File Offset: 0x000CC9F9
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

		// Token: 0x17001106 RID: 4358
		// (get) Token: 0x060034F1 RID: 13553 RVA: 0x000CE80C File Offset: 0x000CCA0C
		// (set) Token: 0x060034F2 RID: 13554 RVA: 0x000CE829 File Offset: 0x000CCA29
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

		// Token: 0x17001107 RID: 4359
		// (get) Token: 0x060034F3 RID: 13555 RVA: 0x000CE83C File Offset: 0x000CCA3C
		// (set) Token: 0x060034F4 RID: 13556 RVA: 0x000CE859 File Offset: 0x000CCA59
		[XmlAttribute("LogIp")]
		[Bindable(true)]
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

		// Token: 0x17001108 RID: 4360
		// (get) Token: 0x060034F5 RID: 13557 RVA: 0x000CE86C File Offset: 0x000CCA6C
		// (set) Token: 0x060034F6 RID: 13558 RVA: 0x000CE889 File Offset: 0x000CCA89
		[Bindable(true)]
		[XmlAttribute("LogMacAddress")]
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

		// Token: 0x17001109 RID: 4361
		// (get) Token: 0x060034F7 RID: 13559 RVA: 0x000CE89C File Offset: 0x000CCA9C
		// (set) Token: 0x060034F8 RID: 13560 RVA: 0x000CE8B9 File Offset: 0x000CCAB9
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

		// Token: 0x060034F9 RID: 13561 RVA: 0x000CE8D0 File Offset: 0x000CCAD0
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

		// Token: 0x060034FA RID: 13562 RVA: 0x000CE968 File Offset: 0x000CCB68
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

		// Token: 0x1700110A RID: 4362
		// (get) Token: 0x060034FB RID: 13563 RVA: 0x000CEA10 File Offset: 0x000CCC10
		public static TableSchema.TableColumn LogIdColumn
		{
			get
			{
				return TLog.Schema.Columns[0];
			}
		}

		// Token: 0x1700110B RID: 4363
		// (get) Token: 0x060034FC RID: 13564 RVA: 0x000CEA34 File Offset: 0x000CCC34
		public static TableSchema.TableColumn LogSourceColumn
		{
			get
			{
				return TLog.Schema.Columns[1];
			}
		}

		// Token: 0x1700110C RID: 4364
		// (get) Token: 0x060034FD RID: 13565 RVA: 0x000CEA58 File Offset: 0x000CCC58
		public static TableSchema.TableColumn LogFunctionNameColumn
		{
			get
			{
				return TLog.Schema.Columns[2];
			}
		}

		// Token: 0x1700110D RID: 4365
		// (get) Token: 0x060034FE RID: 13566 RVA: 0x000CEA7C File Offset: 0x000CCC7C
		public static TableSchema.TableColumn LogActionIdColumn
		{
			get
			{
				return TLog.Schema.Columns[3];
			}
		}

		// Token: 0x1700110E RID: 4366
		// (get) Token: 0x060034FF RID: 13567 RVA: 0x000CEAA0 File Offset: 0x000CCCA0
		public static TableSchema.TableColumn LogUserColumn
		{
			get
			{
				return TLog.Schema.Columns[4];
			}
		}

		// Token: 0x1700110F RID: 4367
		// (get) Token: 0x06003500 RID: 13568 RVA: 0x000CEAC4 File Offset: 0x000CCCC4
		public static TableSchema.TableColumn LogInfoColumn
		{
			get
			{
				return TLog.Schema.Columns[5];
			}
		}

		// Token: 0x17001110 RID: 4368
		// (get) Token: 0x06003501 RID: 13569 RVA: 0x000CEAE8 File Offset: 0x000CCCE8
		public static TableSchema.TableColumn LogIpColumn
		{
			get
			{
				return TLog.Schema.Columns[6];
			}
		}

		// Token: 0x17001111 RID: 4369
		// (get) Token: 0x06003502 RID: 13570 RVA: 0x000CEB0C File Offset: 0x000CCD0C
		public static TableSchema.TableColumn LogMacAddressColumn
		{
			get
			{
				return TLog.Schema.Columns[7];
			}
		}

		// Token: 0x17001112 RID: 4370
		// (get) Token: 0x06003503 RID: 13571 RVA: 0x000CEB30 File Offset: 0x000CCD30
		public static TableSchema.TableColumn LogTimeColumn
		{
			get
			{
				return TLog.Schema.Columns[8];
			}
		}

		// Token: 0x06003504 RID: 13572 RVA: 0x000CEB54 File Offset: 0x000CCD54
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06003505 RID: 13573 RVA: 0x000CEB6C File Offset: 0x000CCD6C
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06003506 RID: 13574 RVA: 0x000CEB84 File Offset: 0x000CCD84
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06003507 RID: 13575 RVA: 0x000CEB8C File Offset: 0x000CCD8C
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003508 RID: 13576 RVA: 0x000CEB95 File Offset: 0x000CCD95
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003509 RID: 13577 RVA: 0x000CEB9E File Offset: 0x000CCD9E
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600350A RID: 13578 RVA: 0x000CEBA8 File Offset: 0x000CCDA8
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x0600350B RID: 13579 RVA: 0x000CEBC0 File Offset: 0x000CCDC0
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x0600350C RID: 13580 RVA: 0x000CEBD8 File Offset: 0x000CCDD8
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x0600350D RID: 13581 RVA: 0x000CEBF0 File Offset: 0x000CCDF0
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x0600350E RID: 13582 RVA: 0x000CEC08 File Offset: 0x000CCE08
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x0600350F RID: 13583 RVA: 0x000CEC20 File Offset: 0x000CCE20
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06003510 RID: 13584 RVA: 0x000CEC37 File Offset: 0x000CCE37
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06003511 RID: 13585 RVA: 0x000CEC3F File Offset: 0x000CCE3F
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06003512 RID: 13586 RVA: 0x000CEC47 File Offset: 0x000CCE47
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06003513 RID: 13587 RVA: 0x000CEC50 File Offset: 0x000CCE50
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06003514 RID: 13588 RVA: 0x000CEC68 File Offset: 0x000CCE68
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06003515 RID: 13589 RVA: 0x000CEC80 File Offset: 0x000CCE80
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06003516 RID: 13590 RVA: 0x000CEC98 File Offset: 0x000CCE98
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06003517 RID: 13591 RVA: 0x000CECAF File Offset: 0x000CCEAF
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06003518 RID: 13592 RVA: 0x000CECBC File Offset: 0x000CCEBC
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06003519 RID: 13593 RVA: 0x000CECD4 File Offset: 0x000CCED4
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x0600351A RID: 13594 RVA: 0x000CECEC File Offset: 0x000CCEEC
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x0600351B RID: 13595 RVA: 0x000CED04 File Offset: 0x000CCF04
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x0600351C RID: 13596 RVA: 0x000CED1C File Offset: 0x000CCF1C
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x0600351D RID: 13597 RVA: 0x000CED34 File Offset: 0x000CCF34
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x0600351E RID: 13598 RVA: 0x000CED40 File Offset: 0x000CCF40
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x0600351F RID: 13599 RVA: 0x000CED57 File Offset: 0x000CCF57
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06003520 RID: 13600 RVA: 0x000CED60 File Offset: 0x000CCF60
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06003521 RID: 13601 RVA: 0x000CED6C File Offset: 0x000CCF6C
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06003522 RID: 13602 RVA: 0x000CED83 File Offset: 0x000CCF83
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06003523 RID: 13603 RVA: 0x000CED8B File Offset: 0x000CCF8B
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06003524 RID: 13604 RVA: 0x000CED93 File Offset: 0x000CCF93
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06003525 RID: 13605 RVA: 0x000CED9C File Offset: 0x000CCF9C
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06003526 RID: 13606 RVA: 0x000CEDB3 File Offset: 0x000CCFB3
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06003527 RID: 13607 RVA: 0x000CEDBC File Offset: 0x000CCFBC
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06003528 RID: 13608 RVA: 0x000CEDD3 File Offset: 0x000CCFD3
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06003529 RID: 13609 RVA: 0x000CEDDC File Offset: 0x000CCFDC
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x0600352A RID: 13610 RVA: 0x000CEDF4 File Offset: 0x000CCFF4
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x0600352B RID: 13611 RVA: 0x000CEE0C File Offset: 0x000CD00C
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020001C5 RID: 453
		public struct Columns
		{
			// Token: 0x0400094F RID: 2383
			public static string LogId = "Log_ID";

			// Token: 0x04000950 RID: 2384
			public static string LogSource = "Log_Source";

			// Token: 0x04000951 RID: 2385
			public static string LogFunctionName = "Log_Function_Name";

			// Token: 0x04000952 RID: 2386
			public static string LogActionId = "Log_Action_ID";

			// Token: 0x04000953 RID: 2387
			public static string LogUser = "Log_User";

			// Token: 0x04000954 RID: 2388
			public static string LogInfo = "Log_Info";

			// Token: 0x04000955 RID: 2389
			public static string LogIp = "Log_IP";

			// Token: 0x04000956 RID: 2390
			public static string LogMacAddress = "Log_MAC_Address";

			// Token: 0x04000957 RID: 2391
			public static string LogTime = "Log_Time";
		}
	}
}
