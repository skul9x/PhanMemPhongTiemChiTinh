using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200009B RID: 155
	[Serializable]
	public class HoadonTrangthai : ActiveRecord<HoadonTrangthai>, IActiveRecord, IRecordBase
	{
		// Token: 0x06000F2B RID: 3883 RVA: 0x000322E0 File Offset: 0x000304E0
		public HoadonTrangthai()
		{
			HoadonTrangthai.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06000F2C RID: 3884 RVA: 0x000322FF File Offset: 0x000304FF
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06000F2D RID: 3885 RVA: 0x0003230C File Offset: 0x0003050C
		public HoadonTrangthai(bool useDatabaseDefaults)
		{
			HoadonTrangthai.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06000F2E RID: 3886 RVA: 0x0003233E File Offset: 0x0003053E
		public HoadonTrangthai(object keyID)
		{
			HoadonTrangthai.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06000F2F RID: 3887 RVA: 0x0003235E File Offset: 0x0003055E
		public HoadonTrangthai(string columnName, object columnValue)
		{
			HoadonTrangthai.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06000F30 RID: 3888 RVA: 0x0003237F File Offset: 0x0003057F
		protected static void SetSQLProps()
		{
			HoadonTrangthai.GetTableSchema();
		}

		// Token: 0x06000F31 RID: 3889 RVA: 0x00032388 File Offset: 0x00030588
		public static Query CreateQuery()
		{
			return new Query(HoadonTrangthai.Schema);
		}

		// Token: 0x170004B1 RID: 1201
		// (get) Token: 0x06000F32 RID: 3890 RVA: 0x000323A4 File Offset: 0x000305A4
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

		// Token: 0x06000F33 RID: 3891 RVA: 0x000323D0 File Offset: 0x000305D0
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

		// Token: 0x170004B2 RID: 1202
		// (get) Token: 0x06000F34 RID: 3892 RVA: 0x00032614 File Offset: 0x00030814
		// (set) Token: 0x06000F35 RID: 3893 RVA: 0x00032631 File Offset: 0x00030831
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

		// Token: 0x170004B3 RID: 1203
		// (get) Token: 0x06000F36 RID: 3894 RVA: 0x00032644 File Offset: 0x00030844
		// (set) Token: 0x06000F37 RID: 3895 RVA: 0x00032661 File Offset: 0x00030861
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

		// Token: 0x170004B4 RID: 1204
		// (get) Token: 0x06000F38 RID: 3896 RVA: 0x00032674 File Offset: 0x00030874
		// (set) Token: 0x06000F39 RID: 3897 RVA: 0x00032691 File Offset: 0x00030891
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

		// Token: 0x170004B5 RID: 1205
		// (get) Token: 0x06000F3A RID: 3898 RVA: 0x000326A4 File Offset: 0x000308A4
		// (set) Token: 0x06000F3B RID: 3899 RVA: 0x000326C1 File Offset: 0x000308C1
		[Bindable(true)]
		[XmlAttribute("MessageOrder")]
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

		// Token: 0x06000F3C RID: 3900 RVA: 0x000326D8 File Offset: 0x000308D8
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

		// Token: 0x06000F3D RID: 3901 RVA: 0x0003274C File Offset: 0x0003094C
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

		// Token: 0x170004B6 RID: 1206
		// (get) Token: 0x06000F3E RID: 3902 RVA: 0x000327C8 File Offset: 0x000309C8
		public static TableSchema.TableColumn MessageIdColumn
		{
			get
			{
				return HoadonTrangthai.Schema.Columns[0];
			}
		}

		// Token: 0x170004B7 RID: 1207
		// (get) Token: 0x06000F3F RID: 3903 RVA: 0x000327EC File Offset: 0x000309EC
		public static TableSchema.TableColumn MessageTypeColumn
		{
			get
			{
				return HoadonTrangthai.Schema.Columns[1];
			}
		}

		// Token: 0x170004B8 RID: 1208
		// (get) Token: 0x06000F40 RID: 3904 RVA: 0x00032810 File Offset: 0x00030A10
		public static TableSchema.TableColumn MessageNameColumn
		{
			get
			{
				return HoadonTrangthai.Schema.Columns[2];
			}
		}

		// Token: 0x170004B9 RID: 1209
		// (get) Token: 0x06000F41 RID: 3905 RVA: 0x00032834 File Offset: 0x00030A34
		public static TableSchema.TableColumn MessageOrderColumn
		{
			get
			{
				return HoadonTrangthai.Schema.Columns[3];
			}
		}

		// Token: 0x06000F42 RID: 3906 RVA: 0x00032858 File Offset: 0x00030A58
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06000F43 RID: 3907 RVA: 0x00032870 File Offset: 0x00030A70
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06000F44 RID: 3908 RVA: 0x00032888 File Offset: 0x00030A88
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06000F45 RID: 3909 RVA: 0x00032890 File Offset: 0x00030A90
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000F46 RID: 3910 RVA: 0x00032899 File Offset: 0x00030A99
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000F47 RID: 3911 RVA: 0x000328A2 File Offset: 0x00030AA2
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000F48 RID: 3912 RVA: 0x000328AC File Offset: 0x00030AAC
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06000F49 RID: 3913 RVA: 0x000328C4 File Offset: 0x00030AC4
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06000F4A RID: 3914 RVA: 0x000328DC File Offset: 0x00030ADC
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06000F4B RID: 3915 RVA: 0x000328F4 File Offset: 0x00030AF4
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06000F4C RID: 3916 RVA: 0x0003290C File Offset: 0x00030B0C
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06000F4D RID: 3917 RVA: 0x00032924 File Offset: 0x00030B24
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06000F4E RID: 3918 RVA: 0x0003293B File Offset: 0x00030B3B
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06000F4F RID: 3919 RVA: 0x00032943 File Offset: 0x00030B43
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06000F50 RID: 3920 RVA: 0x0003294B File Offset: 0x00030B4B
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06000F51 RID: 3921 RVA: 0x00032954 File Offset: 0x00030B54
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06000F52 RID: 3922 RVA: 0x0003296C File Offset: 0x00030B6C
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06000F53 RID: 3923 RVA: 0x00032984 File Offset: 0x00030B84
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06000F54 RID: 3924 RVA: 0x0003299C File Offset: 0x00030B9C
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06000F55 RID: 3925 RVA: 0x000329B3 File Offset: 0x00030BB3
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06000F56 RID: 3926 RVA: 0x000329C0 File Offset: 0x00030BC0
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06000F57 RID: 3927 RVA: 0x000329D8 File Offset: 0x00030BD8
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06000F58 RID: 3928 RVA: 0x000329F0 File Offset: 0x00030BF0
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06000F59 RID: 3929 RVA: 0x00032A08 File Offset: 0x00030C08
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06000F5A RID: 3930 RVA: 0x00032A20 File Offset: 0x00030C20
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06000F5B RID: 3931 RVA: 0x00032A38 File Offset: 0x00030C38
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06000F5C RID: 3932 RVA: 0x00032A44 File Offset: 0x00030C44
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06000F5D RID: 3933 RVA: 0x00032A5B File Offset: 0x00030C5B
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06000F5E RID: 3934 RVA: 0x00032A64 File Offset: 0x00030C64
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06000F5F RID: 3935 RVA: 0x00032A70 File Offset: 0x00030C70
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06000F60 RID: 3936 RVA: 0x00032A87 File Offset: 0x00030C87
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06000F61 RID: 3937 RVA: 0x00032A8F File Offset: 0x00030C8F
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06000F62 RID: 3938 RVA: 0x00032A97 File Offset: 0x00030C97
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06000F63 RID: 3939 RVA: 0x00032AA0 File Offset: 0x00030CA0
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06000F64 RID: 3940 RVA: 0x00032AB7 File Offset: 0x00030CB7
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06000F65 RID: 3941 RVA: 0x00032AC0 File Offset: 0x00030CC0
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06000F66 RID: 3942 RVA: 0x00032AD7 File Offset: 0x00030CD7
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06000F67 RID: 3943 RVA: 0x00032AE0 File Offset: 0x00030CE0
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06000F68 RID: 3944 RVA: 0x00032AF8 File Offset: 0x00030CF8
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06000F69 RID: 3945 RVA: 0x00032B10 File Offset: 0x00030D10
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x0200009C RID: 156
		public struct Columns
		{
			// Token: 0x040002FA RID: 762
			public static string MessageId = "Message_ID";

			// Token: 0x040002FB RID: 763
			public static string MessageType = "Message_Type";

			// Token: 0x040002FC RID: 764
			public static string MessageName = "Message_Name";

			// Token: 0x040002FD RID: 765
			public static string MessageOrder = "Message_Order";
		}
	}
}
