using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000174 RID: 372
	[Serializable]
	public class SysMessage : ActiveRecord<SysMessage>, IActiveRecord, IRecordBase
	{
		// Token: 0x06002D8E RID: 11662 RVA: 0x000B80DC File Offset: 0x000B62DC
		public SysMessage()
		{
			SysMessage.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06002D8F RID: 11663 RVA: 0x000B80FB File Offset: 0x000B62FB
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06002D90 RID: 11664 RVA: 0x000B8108 File Offset: 0x000B6308
		public SysMessage(bool useDatabaseDefaults)
		{
			SysMessage.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06002D91 RID: 11665 RVA: 0x000B813A File Offset: 0x000B633A
		public SysMessage(object keyID)
		{
			SysMessage.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06002D92 RID: 11666 RVA: 0x000B815A File Offset: 0x000B635A
		public SysMessage(string columnName, object columnValue)
		{
			SysMessage.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06002D93 RID: 11667 RVA: 0x000B817B File Offset: 0x000B637B
		protected static void SetSQLProps()
		{
			SysMessage.GetTableSchema();
		}

		// Token: 0x06002D94 RID: 11668 RVA: 0x000B8184 File Offset: 0x000B6384
		public static Query CreateQuery()
		{
			return new Query(SysMessage.Schema);
		}

		// Token: 0x17000F44 RID: 3908
		// (get) Token: 0x06002D95 RID: 11669 RVA: 0x000B81A0 File Offset: 0x000B63A0
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<SysMessage>.BaseSchema == null)
				{
					SysMessage.SetSQLProps();
				}
				return RecordBase<SysMessage>.BaseSchema;
			}
		}

		// Token: 0x06002D96 RID: 11670 RVA: 0x000B81CC File Offset: 0x000B63CC
		private static void GetTableSchema()
		{
			if (!RecordBase<SysMessage>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("Sys_Messages", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "Msg_Code";
				tableColumn.DataType = DbType.AnsiString;
				tableColumn.MaxLength = 25;
				tableColumn.AutoIncrement = false;
				tableColumn.IsNullable = false;
				tableColumn.IsPrimaryKey = true;
				tableColumn.IsForeignKey = false;
				tableColumn.IsReadOnly = false;
				tableColumn.DefaultSetting = "";
				tableColumn.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn);
				TableSchema.TableColumn tableColumn2 = new TableSchema.TableColumn(table);
				tableColumn2.ColumnName = "VnMsg_Content";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 200;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "EnMsg_Content";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 200;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "VnMsg_Title";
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
				tableColumn5.ColumnName = "EnMsg_Title";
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
				tableColumn6.ColumnName = "Msg_Type";
				tableColumn6.DataType = DbType.AnsiString;
				tableColumn6.MaxLength = 4;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = false;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "Action_Type";
				tableColumn7.DataType = DbType.AnsiString;
				tableColumn7.MaxLength = 1;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = false;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "Subsystem_ID";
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
				tableColumn9.MaxLength = 200;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				RecordBase<SysMessage>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("Sys_Messages", table);
			}
		}

		// Token: 0x17000F45 RID: 3909
		// (get) Token: 0x06002D97 RID: 11671 RVA: 0x000B8688 File Offset: 0x000B6888
		// (set) Token: 0x06002D98 RID: 11672 RVA: 0x000B86A5 File Offset: 0x000B68A5
		[XmlAttribute("MsgCode")]
		[Bindable(true)]
		public string MsgCode
		{
			get
			{
				return base.GetColumnValue<string>(SysMessage.Columns.MsgCode);
			}
			set
			{
				base.SetColumnValue(SysMessage.Columns.MsgCode, value);
			}
		}

		// Token: 0x17000F46 RID: 3910
		// (get) Token: 0x06002D99 RID: 11673 RVA: 0x000B86B8 File Offset: 0x000B68B8
		// (set) Token: 0x06002D9A RID: 11674 RVA: 0x000B86D5 File Offset: 0x000B68D5
		[XmlAttribute("VnMsgContent")]
		[Bindable(true)]
		public string VnMsgContent
		{
			get
			{
				return base.GetColumnValue<string>(SysMessage.Columns.VnMsgContent);
			}
			set
			{
				base.SetColumnValue(SysMessage.Columns.VnMsgContent, value);
			}
		}

		// Token: 0x17000F47 RID: 3911
		// (get) Token: 0x06002D9B RID: 11675 RVA: 0x000B86E8 File Offset: 0x000B68E8
		// (set) Token: 0x06002D9C RID: 11676 RVA: 0x000B8705 File Offset: 0x000B6905
		[Bindable(true)]
		[XmlAttribute("EnMsgContent")]
		public string EnMsgContent
		{
			get
			{
				return base.GetColumnValue<string>(SysMessage.Columns.EnMsgContent);
			}
			set
			{
				base.SetColumnValue(SysMessage.Columns.EnMsgContent, value);
			}
		}

		// Token: 0x17000F48 RID: 3912
		// (get) Token: 0x06002D9D RID: 11677 RVA: 0x000B8718 File Offset: 0x000B6918
		// (set) Token: 0x06002D9E RID: 11678 RVA: 0x000B8735 File Offset: 0x000B6935
		[XmlAttribute("VnMsgTitle")]
		[Bindable(true)]
		public string VnMsgTitle
		{
			get
			{
				return base.GetColumnValue<string>(SysMessage.Columns.VnMsgTitle);
			}
			set
			{
				base.SetColumnValue(SysMessage.Columns.VnMsgTitle, value);
			}
		}

		// Token: 0x17000F49 RID: 3913
		// (get) Token: 0x06002D9F RID: 11679 RVA: 0x000B8748 File Offset: 0x000B6948
		// (set) Token: 0x06002DA0 RID: 11680 RVA: 0x000B8765 File Offset: 0x000B6965
		[XmlAttribute("EnMsgTitle")]
		[Bindable(true)]
		public string EnMsgTitle
		{
			get
			{
				return base.GetColumnValue<string>(SysMessage.Columns.EnMsgTitle);
			}
			set
			{
				base.SetColumnValue(SysMessage.Columns.EnMsgTitle, value);
			}
		}

		// Token: 0x17000F4A RID: 3914
		// (get) Token: 0x06002DA1 RID: 11681 RVA: 0x000B8778 File Offset: 0x000B6978
		// (set) Token: 0x06002DA2 RID: 11682 RVA: 0x000B8795 File Offset: 0x000B6995
		[XmlAttribute("MsgType")]
		[Bindable(true)]
		public string MsgType
		{
			get
			{
				return base.GetColumnValue<string>(SysMessage.Columns.MsgType);
			}
			set
			{
				base.SetColumnValue(SysMessage.Columns.MsgType, value);
			}
		}

		// Token: 0x17000F4B RID: 3915
		// (get) Token: 0x06002DA3 RID: 11683 RVA: 0x000B87A8 File Offset: 0x000B69A8
		// (set) Token: 0x06002DA4 RID: 11684 RVA: 0x000B87C5 File Offset: 0x000B69C5
		[Bindable(true)]
		[XmlAttribute("ActionType")]
		public string ActionType
		{
			get
			{
				return base.GetColumnValue<string>(SysMessage.Columns.ActionType);
			}
			set
			{
				base.SetColumnValue(SysMessage.Columns.ActionType, value);
			}
		}

		// Token: 0x17000F4C RID: 3916
		// (get) Token: 0x06002DA5 RID: 11685 RVA: 0x000B87D8 File Offset: 0x000B69D8
		// (set) Token: 0x06002DA6 RID: 11686 RVA: 0x000B87F5 File Offset: 0x000B69F5
		[Bindable(true)]
		[XmlAttribute("SubsystemId")]
		public short SubsystemId
		{
			get
			{
				return base.GetColumnValue<short>(SysMessage.Columns.SubsystemId);
			}
			set
			{
				base.SetColumnValue(SysMessage.Columns.SubsystemId, value);
			}
		}

		// Token: 0x17000F4D RID: 3917
		// (get) Token: 0x06002DA7 RID: 11687 RVA: 0x000B880C File Offset: 0x000B6A0C
		// (set) Token: 0x06002DA8 RID: 11688 RVA: 0x000B8829 File Offset: 0x000B6A29
		[XmlAttribute("SDesc")]
		[Bindable(true)]
		public string SDesc
		{
			get
			{
				return base.GetColumnValue<string>(SysMessage.Columns.SDesc);
			}
			set
			{
				base.SetColumnValue(SysMessage.Columns.SDesc, value);
			}
		}

		// Token: 0x06002DA9 RID: 11689 RVA: 0x000B883C File Offset: 0x000B6A3C
		public static void Insert(string varMsgCode, string varVnMsgContent, string varEnMsgContent, string varVnMsgTitle, string varEnMsgTitle, string varMsgType, string varActionType, short varSubsystemId, string varSDesc)
		{
			SysMessage sysMessage = new SysMessage();
			sysMessage.MsgCode = varMsgCode;
			sysMessage.VnMsgContent = varVnMsgContent;
			sysMessage.EnMsgContent = varEnMsgContent;
			sysMessage.VnMsgTitle = varVnMsgTitle;
			sysMessage.EnMsgTitle = varEnMsgTitle;
			sysMessage.MsgType = varMsgType;
			sysMessage.ActionType = varActionType;
			sysMessage.SubsystemId = varSubsystemId;
			sysMessage.SDesc = varSDesc;
			if (HttpContext.Current != null)
			{
				sysMessage.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				sysMessage.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06002DAA RID: 11690 RVA: 0x000B88DC File Offset: 0x000B6ADC
		public static void Update(string varMsgCode, string varVnMsgContent, string varEnMsgContent, string varVnMsgTitle, string varEnMsgTitle, string varMsgType, string varActionType, short varSubsystemId, string varSDesc)
		{
			SysMessage sysMessage = new SysMessage();
			sysMessage.MsgCode = varMsgCode;
			sysMessage.VnMsgContent = varVnMsgContent;
			sysMessage.EnMsgContent = varEnMsgContent;
			sysMessage.VnMsgTitle = varVnMsgTitle;
			sysMessage.EnMsgTitle = varEnMsgTitle;
			sysMessage.MsgType = varMsgType;
			sysMessage.ActionType = varActionType;
			sysMessage.SubsystemId = varSubsystemId;
			sysMessage.SDesc = varSDesc;
			sysMessage.IsNew = false;
			if (HttpContext.Current != null)
			{
				sysMessage.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				sysMessage.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000F4E RID: 3918
		// (get) Token: 0x06002DAB RID: 11691 RVA: 0x000B8984 File Offset: 0x000B6B84
		public static TableSchema.TableColumn MsgCodeColumn
		{
			get
			{
				return SysMessage.Schema.Columns[0];
			}
		}

		// Token: 0x17000F4F RID: 3919
		// (get) Token: 0x06002DAC RID: 11692 RVA: 0x000B89A8 File Offset: 0x000B6BA8
		public static TableSchema.TableColumn VnMsgContentColumn
		{
			get
			{
				return SysMessage.Schema.Columns[1];
			}
		}

		// Token: 0x17000F50 RID: 3920
		// (get) Token: 0x06002DAD RID: 11693 RVA: 0x000B89CC File Offset: 0x000B6BCC
		public static TableSchema.TableColumn EnMsgContentColumn
		{
			get
			{
				return SysMessage.Schema.Columns[2];
			}
		}

		// Token: 0x17000F51 RID: 3921
		// (get) Token: 0x06002DAE RID: 11694 RVA: 0x000B89F0 File Offset: 0x000B6BF0
		public static TableSchema.TableColumn VnMsgTitleColumn
		{
			get
			{
				return SysMessage.Schema.Columns[3];
			}
		}

		// Token: 0x17000F52 RID: 3922
		// (get) Token: 0x06002DAF RID: 11695 RVA: 0x000B8A14 File Offset: 0x000B6C14
		public static TableSchema.TableColumn EnMsgTitleColumn
		{
			get
			{
				return SysMessage.Schema.Columns[4];
			}
		}

		// Token: 0x17000F53 RID: 3923
		// (get) Token: 0x06002DB0 RID: 11696 RVA: 0x000B8A38 File Offset: 0x000B6C38
		public static TableSchema.TableColumn MsgTypeColumn
		{
			get
			{
				return SysMessage.Schema.Columns[5];
			}
		}

		// Token: 0x17000F54 RID: 3924
		// (get) Token: 0x06002DB1 RID: 11697 RVA: 0x000B8A5C File Offset: 0x000B6C5C
		public static TableSchema.TableColumn ActionTypeColumn
		{
			get
			{
				return SysMessage.Schema.Columns[6];
			}
		}

		// Token: 0x17000F55 RID: 3925
		// (get) Token: 0x06002DB2 RID: 11698 RVA: 0x000B8A80 File Offset: 0x000B6C80
		public static TableSchema.TableColumn SubsystemIdColumn
		{
			get
			{
				return SysMessage.Schema.Columns[7];
			}
		}

		// Token: 0x17000F56 RID: 3926
		// (get) Token: 0x06002DB3 RID: 11699 RVA: 0x000B8AA4 File Offset: 0x000B6CA4
		public static TableSchema.TableColumn SDescColumn
		{
			get
			{
				return SysMessage.Schema.Columns[8];
			}
		}

		// Token: 0x06002DB4 RID: 11700 RVA: 0x000B8AC8 File Offset: 0x000B6CC8
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06002DB5 RID: 11701 RVA: 0x000B8AE0 File Offset: 0x000B6CE0
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06002DB6 RID: 11702 RVA: 0x000B8AF8 File Offset: 0x000B6CF8
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06002DB7 RID: 11703 RVA: 0x000B8B00 File Offset: 0x000B6D00
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002DB8 RID: 11704 RVA: 0x000B8B09 File Offset: 0x000B6D09
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002DB9 RID: 11705 RVA: 0x000B8B12 File Offset: 0x000B6D12
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002DBA RID: 11706 RVA: 0x000B8B1C File Offset: 0x000B6D1C
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06002DBB RID: 11707 RVA: 0x000B8B34 File Offset: 0x000B6D34
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06002DBC RID: 11708 RVA: 0x000B8B4C File Offset: 0x000B6D4C
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06002DBD RID: 11709 RVA: 0x000B8B64 File Offset: 0x000B6D64
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06002DBE RID: 11710 RVA: 0x000B8B7C File Offset: 0x000B6D7C
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06002DBF RID: 11711 RVA: 0x000B8B94 File Offset: 0x000B6D94
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06002DC0 RID: 11712 RVA: 0x000B8BAB File Offset: 0x000B6DAB
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06002DC1 RID: 11713 RVA: 0x000B8BB3 File Offset: 0x000B6DB3
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06002DC2 RID: 11714 RVA: 0x000B8BBB File Offset: 0x000B6DBB
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06002DC3 RID: 11715 RVA: 0x000B8BC4 File Offset: 0x000B6DC4
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06002DC4 RID: 11716 RVA: 0x000B8BDC File Offset: 0x000B6DDC
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06002DC5 RID: 11717 RVA: 0x000B8BF4 File Offset: 0x000B6DF4
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06002DC6 RID: 11718 RVA: 0x000B8C0C File Offset: 0x000B6E0C
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06002DC7 RID: 11719 RVA: 0x000B8C23 File Offset: 0x000B6E23
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06002DC8 RID: 11720 RVA: 0x000B8C30 File Offset: 0x000B6E30
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06002DC9 RID: 11721 RVA: 0x000B8C48 File Offset: 0x000B6E48
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06002DCA RID: 11722 RVA: 0x000B8C60 File Offset: 0x000B6E60
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06002DCB RID: 11723 RVA: 0x000B8C78 File Offset: 0x000B6E78
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06002DCC RID: 11724 RVA: 0x000B8C90 File Offset: 0x000B6E90
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06002DCD RID: 11725 RVA: 0x000B8CA8 File Offset: 0x000B6EA8
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06002DCE RID: 11726 RVA: 0x000B8CB4 File Offset: 0x000B6EB4
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06002DCF RID: 11727 RVA: 0x000B8CCB File Offset: 0x000B6ECB
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06002DD0 RID: 11728 RVA: 0x000B8CD4 File Offset: 0x000B6ED4
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06002DD1 RID: 11729 RVA: 0x000B8CE0 File Offset: 0x000B6EE0
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06002DD2 RID: 11730 RVA: 0x000B8CF7 File Offset: 0x000B6EF7
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06002DD3 RID: 11731 RVA: 0x000B8CFF File Offset: 0x000B6EFF
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06002DD4 RID: 11732 RVA: 0x000B8D07 File Offset: 0x000B6F07
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06002DD5 RID: 11733 RVA: 0x000B8D10 File Offset: 0x000B6F10
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06002DD6 RID: 11734 RVA: 0x000B8D27 File Offset: 0x000B6F27
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06002DD7 RID: 11735 RVA: 0x000B8D30 File Offset: 0x000B6F30
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06002DD8 RID: 11736 RVA: 0x000B8D47 File Offset: 0x000B6F47
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06002DD9 RID: 11737 RVA: 0x000B8D50 File Offset: 0x000B6F50
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06002DDA RID: 11738 RVA: 0x000B8D68 File Offset: 0x000B6F68
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06002DDB RID: 11739 RVA: 0x000B8D80 File Offset: 0x000B6F80
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000175 RID: 373
		public struct Columns
		{
			// Token: 0x0400085D RID: 2141
			public static string MsgCode = "Msg_Code";

			// Token: 0x0400085E RID: 2142
			public static string VnMsgContent = "VnMsg_Content";

			// Token: 0x0400085F RID: 2143
			public static string EnMsgContent = "EnMsg_Content";

			// Token: 0x04000860 RID: 2144
			public static string VnMsgTitle = "VnMsg_Title";

			// Token: 0x04000861 RID: 2145
			public static string EnMsgTitle = "EnMsg_Title";

			// Token: 0x04000862 RID: 2146
			public static string MsgType = "Msg_Type";

			// Token: 0x04000863 RID: 2147
			public static string ActionType = "Action_Type";

			// Token: 0x04000864 RID: 2148
			public static string SubsystemId = "Subsystem_ID";

			// Token: 0x04000865 RID: 2149
			public static string SDesc = "sDesc";
		}
	}
}
