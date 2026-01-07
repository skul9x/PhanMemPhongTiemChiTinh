using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001AB RID: 427
	[Serializable]
	public class QheDichvuMauketqua : ActiveRecord<QheDichvuMauketqua>, IActiveRecord, IRecordBase
	{
		// Token: 0x060038CD RID: 14541 RVA: 0x000D6F44 File Offset: 0x000D5144
		public QheDichvuMauketqua()
		{
			QheDichvuMauketqua.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060038CE RID: 14542 RVA: 0x000D6F63 File Offset: 0x000D5163
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060038CF RID: 14543 RVA: 0x000D6F70 File Offset: 0x000D5170
		public QheDichvuMauketqua(bool useDatabaseDefaults)
		{
			QheDichvuMauketqua.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060038D0 RID: 14544 RVA: 0x000D6FA2 File Offset: 0x000D51A2
		public QheDichvuMauketqua(object keyID)
		{
			QheDichvuMauketqua.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060038D1 RID: 14545 RVA: 0x000D6FC2 File Offset: 0x000D51C2
		public QheDichvuMauketqua(string columnName, object columnValue)
		{
			QheDichvuMauketqua.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060038D2 RID: 14546 RVA: 0x000D6FE3 File Offset: 0x000D51E3
		protected static void SetSQLProps()
		{
			QheDichvuMauketqua.GetTableSchema();
		}

		// Token: 0x060038D3 RID: 14547 RVA: 0x000D6FEC File Offset: 0x000D51EC
		public static Query CreateQuery()
		{
			return new Query(QheDichvuMauketqua.Schema);
		}

		// Token: 0x170015CA RID: 5578
		// (get) Token: 0x060038D4 RID: 14548 RVA: 0x000D7008 File Offset: 0x000D5208
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<QheDichvuMauketqua>.BaseSchema == null)
				{
					QheDichvuMauketqua.SetSQLProps();
				}
				return RecordBase<QheDichvuMauketqua>.BaseSchema;
			}
		}

		// Token: 0x060038D5 RID: 14549 RVA: 0x000D7034 File Offset: 0x000D5234
		private static void GetTableSchema()
		{
			if (!RecordBase<QheDichvuMauketqua>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("qhe_dichvu_mauketqua", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_dichvu_chitiet";
				tableColumn.DataType = DbType.Int32;
				tableColumn.MaxLength = 0;
				tableColumn.AutoIncrement = false;
				tableColumn.IsNullable = false;
				tableColumn.IsPrimaryKey = true;
				tableColumn.IsForeignKey = false;
				tableColumn.IsReadOnly = false;
				tableColumn.DefaultSetting = "";
				tableColumn.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn);
				TableSchema.TableColumn tableColumn2 = new TableSchema.TableColumn(table);
				tableColumn2.ColumnName = "ma_mauKQ";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 20;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = true;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "mac_dinh";
				tableColumn3.DataType = DbType.Byte;
				tableColumn3.MaxLength = 0;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				RecordBase<QheDichvuMauketqua>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("qhe_dichvu_mauketqua", table);
			}
		}

		// Token: 0x170015CB RID: 5579
		// (get) Token: 0x060038D6 RID: 14550 RVA: 0x000D71F8 File Offset: 0x000D53F8
		// (set) Token: 0x060038D7 RID: 14551 RVA: 0x000D7215 File Offset: 0x000D5415
		[XmlAttribute("IdDichvuChitiet")]
		[Bindable(true)]
		public int IdDichvuChitiet
		{
			get
			{
				return base.GetColumnValue<int>(QheDichvuMauketqua.Columns.IdDichvuChitiet);
			}
			set
			{
				base.SetColumnValue(QheDichvuMauketqua.Columns.IdDichvuChitiet, value);
			}
		}

		// Token: 0x170015CC RID: 5580
		// (get) Token: 0x060038D8 RID: 14552 RVA: 0x000D722C File Offset: 0x000D542C
		// (set) Token: 0x060038D9 RID: 14553 RVA: 0x000D7249 File Offset: 0x000D5449
		[XmlAttribute("MaMauKQ")]
		[Bindable(true)]
		public string MaMauKQ
		{
			get
			{
				return base.GetColumnValue<string>(QheDichvuMauketqua.Columns.MaMauKQ);
			}
			set
			{
				base.SetColumnValue(QheDichvuMauketqua.Columns.MaMauKQ, value);
			}
		}

		// Token: 0x170015CD RID: 5581
		// (get) Token: 0x060038DA RID: 14554 RVA: 0x000D725C File Offset: 0x000D545C
		// (set) Token: 0x060038DB RID: 14555 RVA: 0x000D7279 File Offset: 0x000D5479
		[Bindable(true)]
		[XmlAttribute("MacDinh")]
		public byte MacDinh
		{
			get
			{
				return base.GetColumnValue<byte>(QheDichvuMauketqua.Columns.MacDinh);
			}
			set
			{
				base.SetColumnValue(QheDichvuMauketqua.Columns.MacDinh, value);
			}
		}

		// Token: 0x060038DC RID: 14556 RVA: 0x000D7290 File Offset: 0x000D5490
		public static void Insert(int varIdDichvuChitiet, string varMaMauKQ, byte varMacDinh)
		{
			QheDichvuMauketqua qheDichvuMauketqua = new QheDichvuMauketqua();
			qheDichvuMauketqua.IdDichvuChitiet = varIdDichvuChitiet;
			qheDichvuMauketqua.MaMauKQ = varMaMauKQ;
			qheDichvuMauketqua.MacDinh = varMacDinh;
			if (HttpContext.Current != null)
			{
				qheDichvuMauketqua.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				qheDichvuMauketqua.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x060038DD RID: 14557 RVA: 0x000D72FC File Offset: 0x000D54FC
		public static void Update(int varIdDichvuChitiet, string varMaMauKQ, byte varMacDinh)
		{
			QheDichvuMauketqua qheDichvuMauketqua = new QheDichvuMauketqua();
			qheDichvuMauketqua.IdDichvuChitiet = varIdDichvuChitiet;
			qheDichvuMauketqua.MaMauKQ = varMaMauKQ;
			qheDichvuMauketqua.MacDinh = varMacDinh;
			qheDichvuMauketqua.IsNew = false;
			if (HttpContext.Current != null)
			{
				qheDichvuMauketqua.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				qheDichvuMauketqua.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x170015CE RID: 5582
		// (get) Token: 0x060038DE RID: 14558 RVA: 0x000D7370 File Offset: 0x000D5570
		public static TableSchema.TableColumn IdDichvuChitietColumn
		{
			get
			{
				return QheDichvuMauketqua.Schema.Columns[0];
			}
		}

		// Token: 0x170015CF RID: 5583
		// (get) Token: 0x060038DF RID: 14559 RVA: 0x000D7394 File Offset: 0x000D5594
		public static TableSchema.TableColumn MaMauKQColumn
		{
			get
			{
				return QheDichvuMauketqua.Schema.Columns[1];
			}
		}

		// Token: 0x170015D0 RID: 5584
		// (get) Token: 0x060038E0 RID: 14560 RVA: 0x000D73B8 File Offset: 0x000D55B8
		public static TableSchema.TableColumn MacDinhColumn
		{
			get
			{
				return QheDichvuMauketqua.Schema.Columns[2];
			}
		}

		// Token: 0x060038E1 RID: 14561 RVA: 0x000D73DC File Offset: 0x000D55DC
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060038E2 RID: 14562 RVA: 0x000D73F4 File Offset: 0x000D55F4
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060038E3 RID: 14563 RVA: 0x000D740C File Offset: 0x000D560C
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060038E4 RID: 14564 RVA: 0x000D7414 File Offset: 0x000D5614
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060038E5 RID: 14565 RVA: 0x000D741D File Offset: 0x000D561D
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060038E6 RID: 14566 RVA: 0x000D7426 File Offset: 0x000D5626
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060038E7 RID: 14567 RVA: 0x000D7430 File Offset: 0x000D5630
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060038E8 RID: 14568 RVA: 0x000D7448 File Offset: 0x000D5648
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060038E9 RID: 14569 RVA: 0x000D7460 File Offset: 0x000D5660
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060038EA RID: 14570 RVA: 0x000D7478 File Offset: 0x000D5678
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060038EB RID: 14571 RVA: 0x000D7490 File Offset: 0x000D5690
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060038EC RID: 14572 RVA: 0x000D74A8 File Offset: 0x000D56A8
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060038ED RID: 14573 RVA: 0x000D74BF File Offset: 0x000D56BF
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060038EE RID: 14574 RVA: 0x000D74C7 File Offset: 0x000D56C7
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060038EF RID: 14575 RVA: 0x000D74CF File Offset: 0x000D56CF
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060038F0 RID: 14576 RVA: 0x000D74D8 File Offset: 0x000D56D8
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060038F1 RID: 14577 RVA: 0x000D74F0 File Offset: 0x000D56F0
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060038F2 RID: 14578 RVA: 0x000D7508 File Offset: 0x000D5708
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060038F3 RID: 14579 RVA: 0x000D7520 File Offset: 0x000D5720
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060038F4 RID: 14580 RVA: 0x000D7537 File Offset: 0x000D5737
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060038F5 RID: 14581 RVA: 0x000D7544 File Offset: 0x000D5744
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060038F6 RID: 14582 RVA: 0x000D755C File Offset: 0x000D575C
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060038F7 RID: 14583 RVA: 0x000D7574 File Offset: 0x000D5774
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060038F8 RID: 14584 RVA: 0x000D758C File Offset: 0x000D578C
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060038F9 RID: 14585 RVA: 0x000D75A4 File Offset: 0x000D57A4
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060038FA RID: 14586 RVA: 0x000D75BC File Offset: 0x000D57BC
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060038FB RID: 14587 RVA: 0x000D75C8 File Offset: 0x000D57C8
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060038FC RID: 14588 RVA: 0x000D75DF File Offset: 0x000D57DF
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060038FD RID: 14589 RVA: 0x000D75E8 File Offset: 0x000D57E8
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060038FE RID: 14590 RVA: 0x000D75F4 File Offset: 0x000D57F4
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060038FF RID: 14591 RVA: 0x000D760B File Offset: 0x000D580B
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06003900 RID: 14592 RVA: 0x000D7613 File Offset: 0x000D5813
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06003901 RID: 14593 RVA: 0x000D761B File Offset: 0x000D581B
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06003902 RID: 14594 RVA: 0x000D7624 File Offset: 0x000D5824
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06003903 RID: 14595 RVA: 0x000D763B File Offset: 0x000D583B
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06003904 RID: 14596 RVA: 0x000D7644 File Offset: 0x000D5844
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06003905 RID: 14597 RVA: 0x000D765B File Offset: 0x000D585B
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06003906 RID: 14598 RVA: 0x000D7664 File Offset: 0x000D5864
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06003907 RID: 14599 RVA: 0x000D767C File Offset: 0x000D587C
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06003908 RID: 14600 RVA: 0x000D7694 File Offset: 0x000D5894
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020001AC RID: 428
		public struct Columns
		{
			// Token: 0x04000BCA RID: 3018
			public static string IdDichvuChitiet = "id_dichvu_chitiet";

			// Token: 0x04000BCB RID: 3019
			public static string MaMauKQ = "ma_mauKQ";

			// Token: 0x04000BCC RID: 3020
			public static string MacDinh = "mac_dinh";
		}
	}
}
