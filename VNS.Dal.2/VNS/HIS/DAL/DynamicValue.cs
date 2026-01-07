using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200008B RID: 139
	[Serializable]
	public class DynamicValue : ActiveRecord<DynamicValue>, IActiveRecord, IRecordBase
	{
		// Token: 0x06000D9C RID: 3484 RVA: 0x0002D448 File Offset: 0x0002B648
		public DynamicValue()
		{
			DynamicValue.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06000D9D RID: 3485 RVA: 0x0002D467 File Offset: 0x0002B667
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06000D9E RID: 3486 RVA: 0x0002D474 File Offset: 0x0002B674
		public DynamicValue(bool useDatabaseDefaults)
		{
			DynamicValue.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06000D9F RID: 3487 RVA: 0x0002D4A6 File Offset: 0x0002B6A6
		public DynamicValue(object keyID)
		{
			DynamicValue.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06000DA0 RID: 3488 RVA: 0x0002D4C6 File Offset: 0x0002B6C6
		public DynamicValue(string columnName, object columnValue)
		{
			DynamicValue.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06000DA1 RID: 3489 RVA: 0x0002D4E7 File Offset: 0x0002B6E7
		protected static void SetSQLProps()
		{
			DynamicValue.GetTableSchema();
		}

		// Token: 0x06000DA2 RID: 3490 RVA: 0x0002D4F0 File Offset: 0x0002B6F0
		public static Query CreateQuery()
		{
			return new Query(DynamicValue.Schema);
		}

		// Token: 0x17000447 RID: 1095
		// (get) Token: 0x06000DA3 RID: 3491 RVA: 0x0002D50C File Offset: 0x0002B70C
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<DynamicValue>.BaseSchema == null)
				{
					DynamicValue.SetSQLProps();
				}
				return RecordBase<DynamicValue>.BaseSchema;
			}
		}

		// Token: 0x06000DA4 RID: 3492 RVA: 0x0002D538 File Offset: 0x0002B738
		private static void GetTableSchema()
		{
			if (!RecordBase<DynamicValue>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("DynamicValues", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "Id";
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
				tableColumn2.ColumnName = "Ma";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 50;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = true;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "Giatri";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 255;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = true;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "rtf";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 1073741823;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = true;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "Id_chidinhchitiet";
				tableColumn5.DataType = DbType.Int64;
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
				tableColumn6.ColumnName = "ImageId";
				tableColumn6.DataType = DbType.Int64;
				tableColumn6.MaxLength = 0;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = true;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "ma_doc";
				tableColumn7.DataType = DbType.String;
				tableColumn7.MaxLength = 20;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				RecordBase<DynamicValue>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("DynamicValues", table);
			}
		}

		// Token: 0x17000448 RID: 1096
		// (get) Token: 0x06000DA5 RID: 3493 RVA: 0x0002D8F8 File Offset: 0x0002BAF8
		// (set) Token: 0x06000DA6 RID: 3494 RVA: 0x0002D915 File Offset: 0x0002BB15
		[XmlAttribute("Id")]
		[Bindable(true)]
		public long Id
		{
			get
			{
				return base.GetColumnValue<long>(DynamicValue.Columns.Id);
			}
			set
			{
				base.SetColumnValue(DynamicValue.Columns.Id, value);
			}
		}

		// Token: 0x17000449 RID: 1097
		// (get) Token: 0x06000DA7 RID: 3495 RVA: 0x0002D92C File Offset: 0x0002BB2C
		// (set) Token: 0x06000DA8 RID: 3496 RVA: 0x0002D949 File Offset: 0x0002BB49
		[XmlAttribute("Ma")]
		[Bindable(true)]
		public string Ma
		{
			get
			{
				return base.GetColumnValue<string>(DynamicValue.Columns.Ma);
			}
			set
			{
				base.SetColumnValue(DynamicValue.Columns.Ma, value);
			}
		}

		// Token: 0x1700044A RID: 1098
		// (get) Token: 0x06000DA9 RID: 3497 RVA: 0x0002D95C File Offset: 0x0002BB5C
		// (set) Token: 0x06000DAA RID: 3498 RVA: 0x0002D979 File Offset: 0x0002BB79
		[XmlAttribute("Giatri")]
		[Bindable(true)]
		public string Giatri
		{
			get
			{
				return base.GetColumnValue<string>(DynamicValue.Columns.Giatri);
			}
			set
			{
				base.SetColumnValue(DynamicValue.Columns.Giatri, value);
			}
		}

		// Token: 0x1700044B RID: 1099
		// (get) Token: 0x06000DAB RID: 3499 RVA: 0x0002D98C File Offset: 0x0002BB8C
		// (set) Token: 0x06000DAC RID: 3500 RVA: 0x0002D9A9 File Offset: 0x0002BBA9
		[XmlAttribute("Rtf")]
		[Bindable(true)]
		public string Rtf
		{
			get
			{
				return base.GetColumnValue<string>(DynamicValue.Columns.Rtf);
			}
			set
			{
				base.SetColumnValue(DynamicValue.Columns.Rtf, value);
			}
		}

		// Token: 0x1700044C RID: 1100
		// (get) Token: 0x06000DAD RID: 3501 RVA: 0x0002D9BC File Offset: 0x0002BBBC
		// (set) Token: 0x06000DAE RID: 3502 RVA: 0x0002D9D9 File Offset: 0x0002BBD9
		[Bindable(true)]
		[XmlAttribute("IdChidinhchitiet")]
		public long? IdChidinhchitiet
		{
			get
			{
				return base.GetColumnValue<long?>(DynamicValue.Columns.IdChidinhchitiet);
			}
			set
			{
				base.SetColumnValue(DynamicValue.Columns.IdChidinhchitiet, value);
			}
		}

		// Token: 0x1700044D RID: 1101
		// (get) Token: 0x06000DAF RID: 3503 RVA: 0x0002D9F0 File Offset: 0x0002BBF0
		// (set) Token: 0x06000DB0 RID: 3504 RVA: 0x0002DA0D File Offset: 0x0002BC0D
		[XmlAttribute("ImageId")]
		[Bindable(true)]
		public long? ImageId
		{
			get
			{
				return base.GetColumnValue<long?>(DynamicValue.Columns.ImageId);
			}
			set
			{
				base.SetColumnValue(DynamicValue.Columns.ImageId, value);
			}
		}

		// Token: 0x1700044E RID: 1102
		// (get) Token: 0x06000DB1 RID: 3505 RVA: 0x0002DA24 File Offset: 0x0002BC24
		// (set) Token: 0x06000DB2 RID: 3506 RVA: 0x0002DA41 File Offset: 0x0002BC41
		[Bindable(true)]
		[XmlAttribute("MaDoc")]
		public string MaDoc
		{
			get
			{
				return base.GetColumnValue<string>(DynamicValue.Columns.MaDoc);
			}
			set
			{
				base.SetColumnValue(DynamicValue.Columns.MaDoc, value);
			}
		}

		// Token: 0x06000DB3 RID: 3507 RVA: 0x0002DA54 File Offset: 0x0002BC54
		public static void Insert(string varMa, string varGiatri, string varRtf, long? varIdChidinhchitiet, long? varImageId, string varMaDoc)
		{
			DynamicValue dynamicValue = new DynamicValue();
			dynamicValue.Ma = varMa;
			dynamicValue.Giatri = varGiatri;
			dynamicValue.Rtf = varRtf;
			dynamicValue.IdChidinhchitiet = varIdChidinhchitiet;
			dynamicValue.ImageId = varImageId;
			dynamicValue.MaDoc = varMaDoc;
			if (HttpContext.Current != null)
			{
				dynamicValue.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dynamicValue.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06000DB4 RID: 3508 RVA: 0x0002DADC File Offset: 0x0002BCDC
		public static void Update(long varId, string varMa, string varGiatri, string varRtf, long? varIdChidinhchitiet, long? varImageId, string varMaDoc)
		{
			DynamicValue dynamicValue = new DynamicValue();
			dynamicValue.Id = varId;
			dynamicValue.Ma = varMa;
			dynamicValue.Giatri = varGiatri;
			dynamicValue.Rtf = varRtf;
			dynamicValue.IdChidinhchitiet = varIdChidinhchitiet;
			dynamicValue.ImageId = varImageId;
			dynamicValue.MaDoc = varMaDoc;
			dynamicValue.IsNew = false;
			if (HttpContext.Current != null)
			{
				dynamicValue.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dynamicValue.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x1700044F RID: 1103
		// (get) Token: 0x06000DB5 RID: 3509 RVA: 0x0002DB74 File Offset: 0x0002BD74
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return DynamicValue.Schema.Columns[0];
			}
		}

		// Token: 0x17000450 RID: 1104
		// (get) Token: 0x06000DB6 RID: 3510 RVA: 0x0002DB98 File Offset: 0x0002BD98
		public static TableSchema.TableColumn MaColumn
		{
			get
			{
				return DynamicValue.Schema.Columns[1];
			}
		}

		// Token: 0x17000451 RID: 1105
		// (get) Token: 0x06000DB7 RID: 3511 RVA: 0x0002DBBC File Offset: 0x0002BDBC
		public static TableSchema.TableColumn GiatriColumn
		{
			get
			{
				return DynamicValue.Schema.Columns[2];
			}
		}

		// Token: 0x17000452 RID: 1106
		// (get) Token: 0x06000DB8 RID: 3512 RVA: 0x0002DBE0 File Offset: 0x0002BDE0
		public static TableSchema.TableColumn RtfColumn
		{
			get
			{
				return DynamicValue.Schema.Columns[3];
			}
		}

		// Token: 0x17000453 RID: 1107
		// (get) Token: 0x06000DB9 RID: 3513 RVA: 0x0002DC04 File Offset: 0x0002BE04
		public static TableSchema.TableColumn IdChidinhchitietColumn
		{
			get
			{
				return DynamicValue.Schema.Columns[4];
			}
		}

		// Token: 0x17000454 RID: 1108
		// (get) Token: 0x06000DBA RID: 3514 RVA: 0x0002DC28 File Offset: 0x0002BE28
		public static TableSchema.TableColumn ImageIdColumn
		{
			get
			{
				return DynamicValue.Schema.Columns[5];
			}
		}

		// Token: 0x17000455 RID: 1109
		// (get) Token: 0x06000DBB RID: 3515 RVA: 0x0002DC4C File Offset: 0x0002BE4C
		public static TableSchema.TableColumn MaDocColumn
		{
			get
			{
				return DynamicValue.Schema.Columns[6];
			}
		}

		// Token: 0x06000DBC RID: 3516 RVA: 0x0002DC70 File Offset: 0x0002BE70
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06000DBD RID: 3517 RVA: 0x0002DC88 File Offset: 0x0002BE88
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06000DBE RID: 3518 RVA: 0x0002DCA0 File Offset: 0x0002BEA0
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06000DBF RID: 3519 RVA: 0x0002DCA8 File Offset: 0x0002BEA8
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000DC0 RID: 3520 RVA: 0x0002DCB1 File Offset: 0x0002BEB1
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000DC1 RID: 3521 RVA: 0x0002DCBA File Offset: 0x0002BEBA
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000DC2 RID: 3522 RVA: 0x0002DCC4 File Offset: 0x0002BEC4
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06000DC3 RID: 3523 RVA: 0x0002DCDC File Offset: 0x0002BEDC
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06000DC4 RID: 3524 RVA: 0x0002DCF4 File Offset: 0x0002BEF4
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06000DC5 RID: 3525 RVA: 0x0002DD0C File Offset: 0x0002BF0C
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06000DC6 RID: 3526 RVA: 0x0002DD24 File Offset: 0x0002BF24
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06000DC7 RID: 3527 RVA: 0x0002DD3C File Offset: 0x0002BF3C
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06000DC8 RID: 3528 RVA: 0x0002DD53 File Offset: 0x0002BF53
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06000DC9 RID: 3529 RVA: 0x0002DD5B File Offset: 0x0002BF5B
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06000DCA RID: 3530 RVA: 0x0002DD63 File Offset: 0x0002BF63
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06000DCB RID: 3531 RVA: 0x0002DD6C File Offset: 0x0002BF6C
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06000DCC RID: 3532 RVA: 0x0002DD84 File Offset: 0x0002BF84
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06000DCD RID: 3533 RVA: 0x0002DD9C File Offset: 0x0002BF9C
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06000DCE RID: 3534 RVA: 0x0002DDB4 File Offset: 0x0002BFB4
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06000DCF RID: 3535 RVA: 0x0002DDCB File Offset: 0x0002BFCB
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06000DD0 RID: 3536 RVA: 0x0002DDD8 File Offset: 0x0002BFD8
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06000DD1 RID: 3537 RVA: 0x0002DDF0 File Offset: 0x0002BFF0
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06000DD2 RID: 3538 RVA: 0x0002DE08 File Offset: 0x0002C008
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06000DD3 RID: 3539 RVA: 0x0002DE20 File Offset: 0x0002C020
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06000DD4 RID: 3540 RVA: 0x0002DE38 File Offset: 0x0002C038
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06000DD5 RID: 3541 RVA: 0x0002DE50 File Offset: 0x0002C050
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06000DD6 RID: 3542 RVA: 0x0002DE5C File Offset: 0x0002C05C
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06000DD7 RID: 3543 RVA: 0x0002DE73 File Offset: 0x0002C073
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06000DD8 RID: 3544 RVA: 0x0002DE7C File Offset: 0x0002C07C
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06000DD9 RID: 3545 RVA: 0x0002DE88 File Offset: 0x0002C088
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06000DDA RID: 3546 RVA: 0x0002DE9F File Offset: 0x0002C09F
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06000DDB RID: 3547 RVA: 0x0002DEA7 File Offset: 0x0002C0A7
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06000DDC RID: 3548 RVA: 0x0002DEAF File Offset: 0x0002C0AF
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06000DDD RID: 3549 RVA: 0x0002DEB8 File Offset: 0x0002C0B8
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06000DDE RID: 3550 RVA: 0x0002DECF File Offset: 0x0002C0CF
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06000DDF RID: 3551 RVA: 0x0002DED8 File Offset: 0x0002C0D8
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06000DE0 RID: 3552 RVA: 0x0002DEEF File Offset: 0x0002C0EF
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06000DE1 RID: 3553 RVA: 0x0002DEF8 File Offset: 0x0002C0F8
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06000DE2 RID: 3554 RVA: 0x0002DF10 File Offset: 0x0002C110
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06000DE3 RID: 3555 RVA: 0x0002DF28 File Offset: 0x0002C128
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x0200008C RID: 140
		public struct Columns
		{
			// Token: 0x040002C1 RID: 705
			public static string Id = "Id";

			// Token: 0x040002C2 RID: 706
			public static string Ma = "Ma";

			// Token: 0x040002C3 RID: 707
			public static string Giatri = "Giatri";

			// Token: 0x040002C4 RID: 708
			public static string Rtf = "rtf";

			// Token: 0x040002C5 RID: 709
			public static string IdChidinhchitiet = "Id_chidinhchitiet";

			// Token: 0x040002C6 RID: 710
			public static string ImageId = "ImageId";

			// Token: 0x040002C7 RID: 711
			public static string MaDoc = "ma_doc";
		}
	}
}
