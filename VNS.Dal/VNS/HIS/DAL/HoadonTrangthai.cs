using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000083 RID: 131
	[Serializable]
	public class HoadonTrangthai : ActiveRecord<HoadonTrangthai>, IActiveRecord, IRecordBase
	{
		// Token: 0x06000C8B RID: 3211 RVA: 0x00029D3C File Offset: 0x00027F3C
		public HoadonTrangthai()
		{
			HoadonTrangthai.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06000C8C RID: 3212 RVA: 0x00029D5B File Offset: 0x00027F5B
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06000C8D RID: 3213 RVA: 0x00029D68 File Offset: 0x00027F68
		public HoadonTrangthai(bool useDatabaseDefaults)
		{
			HoadonTrangthai.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06000C8E RID: 3214 RVA: 0x00029D9A File Offset: 0x00027F9A
		public HoadonTrangthai(object keyID)
		{
			HoadonTrangthai.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06000C8F RID: 3215 RVA: 0x00029DBA File Offset: 0x00027FBA
		public HoadonTrangthai(string columnName, object columnValue)
		{
			HoadonTrangthai.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06000C90 RID: 3216 RVA: 0x00029DDB File Offset: 0x00027FDB
		protected static void SetSQLProps()
		{
			HoadonTrangthai.GetTableSchema();
		}

		// Token: 0x06000C91 RID: 3217 RVA: 0x00029DE4 File Offset: 0x00027FE4
		public static Query CreateQuery()
		{
			return new Query(HoadonTrangthai.Schema);
		}

		// Token: 0x170003CE RID: 974
		// (get) Token: 0x06000C92 RID: 3218 RVA: 0x00029E00 File Offset: 0x00028000
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<HoadonTrangthai>.BaseSchema == null)
				{
					HoadonTrangthai.SetSQLProps();
				}
				return RecordBase<HoadonTrangthai>.BaseSchema;
			}
		}

		// Token: 0x06000C93 RID: 3219 RVA: 0x00029E2C File Offset: 0x0002802C
		private static void GetTableSchema()
		{
			if (!RecordBase<HoadonTrangthai>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("hoadon_trangthai", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "Message_ID";
				tableColumn.DataType = DbType.String;
				tableColumn.MaxLength = 30;
				tableColumn.AutoIncrement = false;
				tableColumn.IsNullable = false;
				tableColumn.IsPrimaryKey = true;
				tableColumn.IsForeignKey = false;
				tableColumn.IsReadOnly = false;
				tableColumn.DefaultSetting = "";
				tableColumn.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn);
				TableSchema.TableColumn tableColumn2 = new TableSchema.TableColumn(table);
				tableColumn2.ColumnName = "Message_Type";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 30;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = true;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "Message_Name";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 255;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "Message_Order";
				tableColumn4.DataType = DbType.Int32;
				tableColumn4.MaxLength = 0;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = true;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				RecordBase<HoadonTrangthai>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("hoadon_trangthai", table);
			}
		}

		// Token: 0x170003CF RID: 975
		// (get) Token: 0x06000C94 RID: 3220 RVA: 0x0002A070 File Offset: 0x00028270
		// (set) Token: 0x06000C95 RID: 3221 RVA: 0x0002A08D File Offset: 0x0002828D
		[XmlAttribute("MessageId")]
		[Bindable(true)]
		public string MessageId
		{
			get
			{
				return base.GetColumnValue<string>(HoadonTrangthai.Columns.MessageId);
			}
			set
			{
				base.SetColumnValue(HoadonTrangthai.Columns.MessageId, value);
			}
		}

		// Token: 0x170003D0 RID: 976
		// (get) Token: 0x06000C96 RID: 3222 RVA: 0x0002A0A0 File Offset: 0x000282A0
		// (set) Token: 0x06000C97 RID: 3223 RVA: 0x0002A0BD File Offset: 0x000282BD
		[Bindable(true)]
		[XmlAttribute("MessageType")]
		public string MessageType
		{
			get
			{
				return base.GetColumnValue<string>(HoadonTrangthai.Columns.MessageType);
			}
			set
			{
				base.SetColumnValue(HoadonTrangthai.Columns.MessageType, value);
			}
		}

		// Token: 0x170003D1 RID: 977
		// (get) Token: 0x06000C98 RID: 3224 RVA: 0x0002A0D0 File Offset: 0x000282D0
		// (set) Token: 0x06000C99 RID: 3225 RVA: 0x0002A0ED File Offset: 0x000282ED
		[XmlAttribute("MessageName")]
		[Bindable(true)]
		public string MessageName
		{
			get
			{
				return base.GetColumnValue<string>(HoadonTrangthai.Columns.MessageName);
			}
			set
			{
				base.SetColumnValue(HoadonTrangthai.Columns.MessageName, value);
			}
		}

		// Token: 0x170003D2 RID: 978
		// (get) Token: 0x06000C9A RID: 3226 RVA: 0x0002A100 File Offset: 0x00028300
		// (set) Token: 0x06000C9B RID: 3227 RVA: 0x0002A11D File Offset: 0x0002831D
		[XmlAttribute("MessageOrder")]
		[Bindable(true)]
		public int? MessageOrder
		{
			get
			{
				return base.GetColumnValue<int?>(HoadonTrangthai.Columns.MessageOrder);
			}
			set
			{
				base.SetColumnValue(HoadonTrangthai.Columns.MessageOrder, value);
			}
		}

		// Token: 0x06000C9C RID: 3228 RVA: 0x0002A134 File Offset: 0x00028334
		public static void Insert(string varMessageId, string varMessageType, string varMessageName, int? varMessageOrder)
		{
			HoadonTrangthai hoadonTrangthai = new HoadonTrangthai();
			hoadonTrangthai.MessageId = varMessageId;
			hoadonTrangthai.MessageType = varMessageType;
			hoadonTrangthai.MessageName = varMessageName;
			hoadonTrangthai.MessageOrder = varMessageOrder;
			if (HttpContext.Current != null)
			{
				hoadonTrangthai.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				hoadonTrangthai.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06000C9D RID: 3229 RVA: 0x0002A1A8 File Offset: 0x000283A8
		public static void Update(string varMessageId, string varMessageType, string varMessageName, int? varMessageOrder)
		{
			HoadonTrangthai hoadonTrangthai = new HoadonTrangthai();
			hoadonTrangthai.MessageId = varMessageId;
			hoadonTrangthai.MessageType = varMessageType;
			hoadonTrangthai.MessageName = varMessageName;
			hoadonTrangthai.MessageOrder = varMessageOrder;
			hoadonTrangthai.IsNew = false;
			if (HttpContext.Current != null)
			{
				hoadonTrangthai.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				hoadonTrangthai.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x170003D3 RID: 979
		// (get) Token: 0x06000C9E RID: 3230 RVA: 0x0002A224 File Offset: 0x00028424
		public static TableSchema.TableColumn MessageIdColumn
		{
			get
			{
				return HoadonTrangthai.Schema.Columns[0];
			}
		}

		// Token: 0x170003D4 RID: 980
		// (get) Token: 0x06000C9F RID: 3231 RVA: 0x0002A248 File Offset: 0x00028448
		public static TableSchema.TableColumn MessageTypeColumn
		{
			get
			{
				return HoadonTrangthai.Schema.Columns[1];
			}
		}

		// Token: 0x170003D5 RID: 981
		// (get) Token: 0x06000CA0 RID: 3232 RVA: 0x0002A26C File Offset: 0x0002846C
		public static TableSchema.TableColumn MessageNameColumn
		{
			get
			{
				return HoadonTrangthai.Schema.Columns[2];
			}
		}

		// Token: 0x170003D6 RID: 982
		// (get) Token: 0x06000CA1 RID: 3233 RVA: 0x0002A290 File Offset: 0x00028490
		public static TableSchema.TableColumn MessageOrderColumn
		{
			get
			{
				return HoadonTrangthai.Schema.Columns[3];
			}
		}

		// Token: 0x06000CA2 RID: 3234 RVA: 0x0002A2B4 File Offset: 0x000284B4
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06000CA3 RID: 3235 RVA: 0x0002A2CC File Offset: 0x000284CC
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06000CA4 RID: 3236 RVA: 0x0002A2E4 File Offset: 0x000284E4
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06000CA5 RID: 3237 RVA: 0x0002A2EC File Offset: 0x000284EC
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000CA6 RID: 3238 RVA: 0x0002A2F5 File Offset: 0x000284F5
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000CA7 RID: 3239 RVA: 0x0002A2FE File Offset: 0x000284FE
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000CA8 RID: 3240 RVA: 0x0002A308 File Offset: 0x00028508
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06000CA9 RID: 3241 RVA: 0x0002A320 File Offset: 0x00028520
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06000CAA RID: 3242 RVA: 0x0002A338 File Offset: 0x00028538
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06000CAB RID: 3243 RVA: 0x0002A350 File Offset: 0x00028550
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06000CAC RID: 3244 RVA: 0x0002A368 File Offset: 0x00028568
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06000CAD RID: 3245 RVA: 0x0002A380 File Offset: 0x00028580
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06000CAE RID: 3246 RVA: 0x0002A397 File Offset: 0x00028597
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06000CAF RID: 3247 RVA: 0x0002A39F File Offset: 0x0002859F
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06000CB0 RID: 3248 RVA: 0x0002A3A7 File Offset: 0x000285A7
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06000CB1 RID: 3249 RVA: 0x0002A3B0 File Offset: 0x000285B0
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06000CB2 RID: 3250 RVA: 0x0002A3C8 File Offset: 0x000285C8
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06000CB3 RID: 3251 RVA: 0x0002A3E0 File Offset: 0x000285E0
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06000CB4 RID: 3252 RVA: 0x0002A3F8 File Offset: 0x000285F8
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06000CB5 RID: 3253 RVA: 0x0002A40F File Offset: 0x0002860F
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06000CB6 RID: 3254 RVA: 0x0002A41C File Offset: 0x0002861C
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06000CB7 RID: 3255 RVA: 0x0002A434 File Offset: 0x00028634
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06000CB8 RID: 3256 RVA: 0x0002A44C File Offset: 0x0002864C
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06000CB9 RID: 3257 RVA: 0x0002A464 File Offset: 0x00028664
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06000CBA RID: 3258 RVA: 0x0002A47C File Offset: 0x0002867C
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06000CBB RID: 3259 RVA: 0x0002A494 File Offset: 0x00028694
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06000CBC RID: 3260 RVA: 0x0002A4A0 File Offset: 0x000286A0
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06000CBD RID: 3261 RVA: 0x0002A4B7 File Offset: 0x000286B7
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06000CBE RID: 3262 RVA: 0x0002A4C0 File Offset: 0x000286C0
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06000CBF RID: 3263 RVA: 0x0002A4CC File Offset: 0x000286CC
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06000CC0 RID: 3264 RVA: 0x0002A4E3 File Offset: 0x000286E3
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06000CC1 RID: 3265 RVA: 0x0002A4EB File Offset: 0x000286EB
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06000CC2 RID: 3266 RVA: 0x0002A4F3 File Offset: 0x000286F3
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06000CC3 RID: 3267 RVA: 0x0002A4FC File Offset: 0x000286FC
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06000CC4 RID: 3268 RVA: 0x0002A513 File Offset: 0x00028713
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06000CC5 RID: 3269 RVA: 0x0002A51C File Offset: 0x0002871C
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06000CC6 RID: 3270 RVA: 0x0002A533 File Offset: 0x00028733
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06000CC7 RID: 3271 RVA: 0x0002A53C File Offset: 0x0002873C
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06000CC8 RID: 3272 RVA: 0x0002A554 File Offset: 0x00028754
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06000CC9 RID: 3273 RVA: 0x0002A56C File Offset: 0x0002876C
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000084 RID: 132
		public struct Columns
		{
			// Token: 0x04000266 RID: 614
			public static string MessageId = "Message_ID";

			// Token: 0x04000267 RID: 615
			public static string MessageType = "Message_Type";

			// Token: 0x04000268 RID: 616
			public static string MessageName = "Message_Name";

			// Token: 0x04000269 RID: 617
			public static string MessageOrder = "Message_Order";
		}
	}
}
