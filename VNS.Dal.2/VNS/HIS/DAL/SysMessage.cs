using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000200 RID: 512
	[Serializable]
	public class SysMessage : ActiveRecord<SysMessage>, IActiveRecord, IRecordBase
	{
		// Token: 0x060041FD RID: 16893 RVA: 0x00110BE4 File Offset: 0x0010EDE4
		public SysMessage()
		{
			SysMessage.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060041FE RID: 16894 RVA: 0x00110C03 File Offset: 0x0010EE03
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060041FF RID: 16895 RVA: 0x00110C10 File Offset: 0x0010EE10
		public SysMessage(bool useDatabaseDefaults)
		{
			SysMessage.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06004200 RID: 16896 RVA: 0x00110C42 File Offset: 0x0010EE42
		public SysMessage(object keyID)
		{
			SysMessage.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06004201 RID: 16897 RVA: 0x00110C62 File Offset: 0x0010EE62
		public SysMessage(string columnName, object columnValue)
		{
			SysMessage.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06004202 RID: 16898 RVA: 0x00110C83 File Offset: 0x0010EE83
		protected static void SetSQLProps()
		{
			SysMessage.GetTableSchema();
		}

		// Token: 0x06004203 RID: 16899 RVA: 0x00110C8C File Offset: 0x0010EE8C
		public static Query CreateQuery()
		{
			return new Query(SysMessage.Schema);
		}

		// Token: 0x17001720 RID: 5920
		// (get) Token: 0x06004204 RID: 16900 RVA: 0x00110CA8 File Offset: 0x0010EEA8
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

		// Token: 0x06004205 RID: 16901 RVA: 0x00110CD4 File Offset: 0x0010EED4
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

		// Token: 0x17001721 RID: 5921
		// (get) Token: 0x06004206 RID: 16902 RVA: 0x00111190 File Offset: 0x0010F390
		// (set) Token: 0x06004207 RID: 16903 RVA: 0x001111AD File Offset: 0x0010F3AD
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

		// Token: 0x17001722 RID: 5922
		// (get) Token: 0x06004208 RID: 16904 RVA: 0x001111C0 File Offset: 0x0010F3C0
		// (set) Token: 0x06004209 RID: 16905 RVA: 0x001111DD File Offset: 0x0010F3DD
		[Bindable(true)]
		[XmlAttribute("VnMsgContent")]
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

		// Token: 0x17001723 RID: 5923
		// (get) Token: 0x0600420A RID: 16906 RVA: 0x001111F0 File Offset: 0x0010F3F0
		// (set) Token: 0x0600420B RID: 16907 RVA: 0x0011120D File Offset: 0x0010F40D
		[XmlAttribute("EnMsgContent")]
		[Bindable(true)]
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

		// Token: 0x17001724 RID: 5924
		// (get) Token: 0x0600420C RID: 16908 RVA: 0x00111220 File Offset: 0x0010F420
		// (set) Token: 0x0600420D RID: 16909 RVA: 0x0011123D File Offset: 0x0010F43D
		[Bindable(true)]
		[XmlAttribute("VnMsgTitle")]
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

		// Token: 0x17001725 RID: 5925
		// (get) Token: 0x0600420E RID: 16910 RVA: 0x00111250 File Offset: 0x0010F450
		// (set) Token: 0x0600420F RID: 16911 RVA: 0x0011126D File Offset: 0x0010F46D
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

		// Token: 0x17001726 RID: 5926
		// (get) Token: 0x06004210 RID: 16912 RVA: 0x00111280 File Offset: 0x0010F480
		// (set) Token: 0x06004211 RID: 16913 RVA: 0x0011129D File Offset: 0x0010F49D
		[Bindable(true)]
		[XmlAttribute("MsgType")]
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

		// Token: 0x17001727 RID: 5927
		// (get) Token: 0x06004212 RID: 16914 RVA: 0x001112B0 File Offset: 0x0010F4B0
		// (set) Token: 0x06004213 RID: 16915 RVA: 0x001112CD File Offset: 0x0010F4CD
		[XmlAttribute("ActionType")]
		[Bindable(true)]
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

		// Token: 0x17001728 RID: 5928
		// (get) Token: 0x06004214 RID: 16916 RVA: 0x001112E0 File Offset: 0x0010F4E0
		// (set) Token: 0x06004215 RID: 16917 RVA: 0x001112FD File Offset: 0x0010F4FD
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

		// Token: 0x17001729 RID: 5929
		// (get) Token: 0x06004216 RID: 16918 RVA: 0x00111314 File Offset: 0x0010F514
		// (set) Token: 0x06004217 RID: 16919 RVA: 0x00111331 File Offset: 0x0010F531
		[Bindable(true)]
		[XmlAttribute("SDesc")]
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

		// Token: 0x06004218 RID: 16920 RVA: 0x00111344 File Offset: 0x0010F544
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

		// Token: 0x06004219 RID: 16921 RVA: 0x001113E4 File Offset: 0x0010F5E4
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

		// Token: 0x1700172A RID: 5930
		// (get) Token: 0x0600421A RID: 16922 RVA: 0x0011148C File Offset: 0x0010F68C
		public static TableSchema.TableColumn MsgCodeColumn
		{
			get
			{
				return SysMessage.Schema.Columns[0];
			}
		}

		// Token: 0x1700172B RID: 5931
		// (get) Token: 0x0600421B RID: 16923 RVA: 0x001114B0 File Offset: 0x0010F6B0
		public static TableSchema.TableColumn VnMsgContentColumn
		{
			get
			{
				return SysMessage.Schema.Columns[1];
			}
		}

		// Token: 0x1700172C RID: 5932
		// (get) Token: 0x0600421C RID: 16924 RVA: 0x001114D4 File Offset: 0x0010F6D4
		public static TableSchema.TableColumn EnMsgContentColumn
		{
			get
			{
				return SysMessage.Schema.Columns[2];
			}
		}

		// Token: 0x1700172D RID: 5933
		// (get) Token: 0x0600421D RID: 16925 RVA: 0x001114F8 File Offset: 0x0010F6F8
		public static TableSchema.TableColumn VnMsgTitleColumn
		{
			get
			{
				return SysMessage.Schema.Columns[3];
			}
		}

		// Token: 0x1700172E RID: 5934
		// (get) Token: 0x0600421E RID: 16926 RVA: 0x0011151C File Offset: 0x0010F71C
		public static TableSchema.TableColumn EnMsgTitleColumn
		{
			get
			{
				return SysMessage.Schema.Columns[4];
			}
		}

		// Token: 0x1700172F RID: 5935
		// (get) Token: 0x0600421F RID: 16927 RVA: 0x00111540 File Offset: 0x0010F740
		public static TableSchema.TableColumn MsgTypeColumn
		{
			get
			{
				return SysMessage.Schema.Columns[5];
			}
		}

		// Token: 0x17001730 RID: 5936
		// (get) Token: 0x06004220 RID: 16928 RVA: 0x00111564 File Offset: 0x0010F764
		public static TableSchema.TableColumn ActionTypeColumn
		{
			get
			{
				return SysMessage.Schema.Columns[6];
			}
		}

		// Token: 0x17001731 RID: 5937
		// (get) Token: 0x06004221 RID: 16929 RVA: 0x00111588 File Offset: 0x0010F788
		public static TableSchema.TableColumn SubsystemIdColumn
		{
			get
			{
				return SysMessage.Schema.Columns[7];
			}
		}

		// Token: 0x17001732 RID: 5938
		// (get) Token: 0x06004222 RID: 16930 RVA: 0x001115AC File Offset: 0x0010F7AC
		public static TableSchema.TableColumn SDescColumn
		{
			get
			{
				return SysMessage.Schema.Columns[8];
			}
		}

		// Token: 0x06004223 RID: 16931 RVA: 0x001115D0 File Offset: 0x0010F7D0
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06004224 RID: 16932 RVA: 0x001115E8 File Offset: 0x0010F7E8
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06004225 RID: 16933 RVA: 0x00111600 File Offset: 0x0010F800
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06004226 RID: 16934 RVA: 0x00111608 File Offset: 0x0010F808
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06004227 RID: 16935 RVA: 0x00111611 File Offset: 0x0010F811
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06004228 RID: 16936 RVA: 0x0011161A File Offset: 0x0010F81A
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06004229 RID: 16937 RVA: 0x00111624 File Offset: 0x0010F824
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x0600422A RID: 16938 RVA: 0x0011163C File Offset: 0x0010F83C
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x0600422B RID: 16939 RVA: 0x00111654 File Offset: 0x0010F854
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x0600422C RID: 16940 RVA: 0x0011166C File Offset: 0x0010F86C
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x0600422D RID: 16941 RVA: 0x00111684 File Offset: 0x0010F884
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x0600422E RID: 16942 RVA: 0x0011169C File Offset: 0x0010F89C
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x0600422F RID: 16943 RVA: 0x001116B3 File Offset: 0x0010F8B3
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06004230 RID: 16944 RVA: 0x001116BB File Offset: 0x0010F8BB
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06004231 RID: 16945 RVA: 0x001116C3 File Offset: 0x0010F8C3
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06004232 RID: 16946 RVA: 0x001116CC File Offset: 0x0010F8CC
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06004233 RID: 16947 RVA: 0x001116E4 File Offset: 0x0010F8E4
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06004234 RID: 16948 RVA: 0x001116FC File Offset: 0x0010F8FC
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06004235 RID: 16949 RVA: 0x00111714 File Offset: 0x0010F914
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06004236 RID: 16950 RVA: 0x0011172B File Offset: 0x0010F92B
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06004237 RID: 16951 RVA: 0x00111738 File Offset: 0x0010F938
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06004238 RID: 16952 RVA: 0x00111750 File Offset: 0x0010F950
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06004239 RID: 16953 RVA: 0x00111768 File Offset: 0x0010F968
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x0600423A RID: 16954 RVA: 0x00111780 File Offset: 0x0010F980
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x0600423B RID: 16955 RVA: 0x00111798 File Offset: 0x0010F998
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x0600423C RID: 16956 RVA: 0x001117B0 File Offset: 0x0010F9B0
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x0600423D RID: 16957 RVA: 0x001117BC File Offset: 0x0010F9BC
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x0600423E RID: 16958 RVA: 0x001117D3 File Offset: 0x0010F9D3
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x0600423F RID: 16959 RVA: 0x001117DC File Offset: 0x0010F9DC
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06004240 RID: 16960 RVA: 0x001117E8 File Offset: 0x0010F9E8
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06004241 RID: 16961 RVA: 0x001117FF File Offset: 0x0010F9FF
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06004242 RID: 16962 RVA: 0x00111807 File Offset: 0x0010FA07
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06004243 RID: 16963 RVA: 0x0011180F File Offset: 0x0010FA0F
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06004244 RID: 16964 RVA: 0x00111818 File Offset: 0x0010FA18
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06004245 RID: 16965 RVA: 0x0011182F File Offset: 0x0010FA2F
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06004246 RID: 16966 RVA: 0x00111838 File Offset: 0x0010FA38
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06004247 RID: 16967 RVA: 0x0011184F File Offset: 0x0010FA4F
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06004248 RID: 16968 RVA: 0x00111858 File Offset: 0x0010FA58
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06004249 RID: 16969 RVA: 0x00111870 File Offset: 0x0010FA70
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x0600424A RID: 16970 RVA: 0x00111888 File Offset: 0x0010FA88
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000201 RID: 513
		public struct Columns
		{
			// Token: 0x04000C8A RID: 3210
			public static string MsgCode = "Msg_Code";

			// Token: 0x04000C8B RID: 3211
			public static string VnMsgContent = "VnMsg_Content";

			// Token: 0x04000C8C RID: 3212
			public static string EnMsgContent = "EnMsg_Content";

			// Token: 0x04000C8D RID: 3213
			public static string VnMsgTitle = "VnMsg_Title";

			// Token: 0x04000C8E RID: 3214
			public static string EnMsgTitle = "EnMsg_Title";

			// Token: 0x04000C8F RID: 3215
			public static string MsgType = "Msg_Type";

			// Token: 0x04000C90 RID: 3216
			public static string ActionType = "Action_Type";

			// Token: 0x04000C91 RID: 3217
			public static string SubsystemId = "Subsystem_ID";

			// Token: 0x04000C92 RID: 3218
			public static string SDesc = "sDesc";
		}
	}
}
