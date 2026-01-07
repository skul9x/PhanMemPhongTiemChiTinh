using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000017 RID: 23
	[Serializable]
	public class DmucBhytChitraDacbiet : ActiveRecord<DmucBhytChitraDacbiet>, IActiveRecord, IRecordBase
	{
		// Token: 0x060001E0 RID: 480 RVA: 0x00007484 File Offset: 0x00005684
		public DmucBhytChitraDacbiet()
		{
			DmucBhytChitraDacbiet.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x000074A3 File Offset: 0x000056A3
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x000074B0 File Offset: 0x000056B0
		public DmucBhytChitraDacbiet(bool useDatabaseDefaults)
		{
			DmucBhytChitraDacbiet.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x000074E2 File Offset: 0x000056E2
		public DmucBhytChitraDacbiet(object keyID)
		{
			DmucBhytChitraDacbiet.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x00007502 File Offset: 0x00005702
		public DmucBhytChitraDacbiet(string columnName, object columnValue)
		{
			DmucBhytChitraDacbiet.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x00007523 File Offset: 0x00005723
		protected static void SetSQLProps()
		{
			DmucBhytChitraDacbiet.GetTableSchema();
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x0000752C File Offset: 0x0000572C
		public static Query CreateQuery()
		{
			return new Query(DmucBhytChitraDacbiet.Schema);
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x060001E7 RID: 487 RVA: 0x00007548 File Offset: 0x00005748
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<DmucBhytChitraDacbiet>.BaseSchema == null)
				{
					DmucBhytChitraDacbiet.SetSQLProps();
				}
				return RecordBase<DmucBhytChitraDacbiet>.BaseSchema;
			}
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x00007574 File Offset: 0x00005774
		private static void GetTableSchema()
		{
			if (!RecordBase<DmucBhytChitraDacbiet>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("dmuc_bhyt_chitra_dacbiet", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "ma_doituong_kcb";
				tableColumn.DataType = DbType.AnsiString;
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
				tableColumn2.ColumnName = "id_dichvu";
				tableColumn2.DataType = DbType.Int32;
				tableColumn2.MaxLength = 0;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = true;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "id_dichvu_chitiet";
				tableColumn3.DataType = DbType.Int32;
				tableColumn3.MaxLength = 0;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = true;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "tile_giam";
				tableColumn4.DataType = DbType.Decimal;
				tableColumn4.MaxLength = 0;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "dungtuyen_traituyen";
				tableColumn5.DataType = DbType.String;
				tableColumn5.MaxLength = 2;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = false;
				tableColumn5.IsPrimaryKey = true;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "ma_loaithanhtoan";
				tableColumn6.DataType = DbType.Int32;
				tableColumn6.MaxLength = 0;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = false;
				tableColumn6.IsPrimaryKey = true;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				RecordBase<DmucBhytChitraDacbiet>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("dmuc_bhyt_chitra_dacbiet", table);
			}
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x060001E9 RID: 489 RVA: 0x000078AC File Offset: 0x00005AAC
		// (set) Token: 0x060001EA RID: 490 RVA: 0x000078C9 File Offset: 0x00005AC9
		[XmlAttribute("MaDoituongKcb")]
		[Bindable(true)]
		public string MaDoituongKcb
		{
			get
			{
				return base.GetColumnValue<string>(DmucBhytChitraDacbiet.Columns.MaDoituongKcb);
			}
			set
			{
				base.SetColumnValue(DmucBhytChitraDacbiet.Columns.MaDoituongKcb, value);
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x060001EB RID: 491 RVA: 0x000078DC File Offset: 0x00005ADC
		// (set) Token: 0x060001EC RID: 492 RVA: 0x000078F9 File Offset: 0x00005AF9
		[XmlAttribute("IdDichvu")]
		[Bindable(true)]
		public int IdDichvu
		{
			get
			{
				return base.GetColumnValue<int>(DmucBhytChitraDacbiet.Columns.IdDichvu);
			}
			set
			{
				base.SetColumnValue(DmucBhytChitraDacbiet.Columns.IdDichvu, value);
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x060001ED RID: 493 RVA: 0x00007910 File Offset: 0x00005B10
		// (set) Token: 0x060001EE RID: 494 RVA: 0x0000792D File Offset: 0x00005B2D
		[XmlAttribute("IdDichvuChitiet")]
		[Bindable(true)]
		public int IdDichvuChitiet
		{
			get
			{
				return base.GetColumnValue<int>(DmucBhytChitraDacbiet.Columns.IdDichvuChitiet);
			}
			set
			{
				base.SetColumnValue(DmucBhytChitraDacbiet.Columns.IdDichvuChitiet, value);
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x060001EF RID: 495 RVA: 0x00007944 File Offset: 0x00005B44
		// (set) Token: 0x060001F0 RID: 496 RVA: 0x00007961 File Offset: 0x00005B61
		[XmlAttribute("TileGiam")]
		[Bindable(true)]
		public decimal TileGiam
		{
			get
			{
				return base.GetColumnValue<decimal>(DmucBhytChitraDacbiet.Columns.TileGiam);
			}
			set
			{
				base.SetColumnValue(DmucBhytChitraDacbiet.Columns.TileGiam, value);
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x060001F1 RID: 497 RVA: 0x00007978 File Offset: 0x00005B78
		// (set) Token: 0x060001F2 RID: 498 RVA: 0x00007995 File Offset: 0x00005B95
		[XmlAttribute("DungtuyenTraituyen")]
		[Bindable(true)]
		public string DungtuyenTraituyen
		{
			get
			{
				return base.GetColumnValue<string>(DmucBhytChitraDacbiet.Columns.DungtuyenTraituyen);
			}
			set
			{
				base.SetColumnValue(DmucBhytChitraDacbiet.Columns.DungtuyenTraituyen, value);
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x060001F3 RID: 499 RVA: 0x000079A8 File Offset: 0x00005BA8
		// (set) Token: 0x060001F4 RID: 500 RVA: 0x000079C5 File Offset: 0x00005BC5
		[Bindable(true)]
		[XmlAttribute("MaLoaithanhtoan")]
		public int MaLoaithanhtoan
		{
			get
			{
				return base.GetColumnValue<int>(DmucBhytChitraDacbiet.Columns.MaLoaithanhtoan);
			}
			set
			{
				base.SetColumnValue(DmucBhytChitraDacbiet.Columns.MaLoaithanhtoan, value);
			}
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x000079DC File Offset: 0x00005BDC
		public static void Insert(string varMaDoituongKcb, int varIdDichvu, int varIdDichvuChitiet, decimal varTileGiam, string varDungtuyenTraituyen, int varMaLoaithanhtoan)
		{
			DmucBhytChitraDacbiet dmucBhytChitraDacbiet = new DmucBhytChitraDacbiet();
			dmucBhytChitraDacbiet.MaDoituongKcb = varMaDoituongKcb;
			dmucBhytChitraDacbiet.IdDichvu = varIdDichvu;
			dmucBhytChitraDacbiet.IdDichvuChitiet = varIdDichvuChitiet;
			dmucBhytChitraDacbiet.TileGiam = varTileGiam;
			dmucBhytChitraDacbiet.DungtuyenTraituyen = varDungtuyenTraituyen;
			dmucBhytChitraDacbiet.MaLoaithanhtoan = varMaLoaithanhtoan;
			if (HttpContext.Current != null)
			{
				dmucBhytChitraDacbiet.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucBhytChitraDacbiet.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x00007A64 File Offset: 0x00005C64
		public static void Update(string varMaDoituongKcb, int varIdDichvu, int varIdDichvuChitiet, decimal varTileGiam, string varDungtuyenTraituyen, int varMaLoaithanhtoan)
		{
			DmucBhytChitraDacbiet dmucBhytChitraDacbiet = new DmucBhytChitraDacbiet();
			dmucBhytChitraDacbiet.MaDoituongKcb = varMaDoituongKcb;
			dmucBhytChitraDacbiet.IdDichvu = varIdDichvu;
			dmucBhytChitraDacbiet.IdDichvuChitiet = varIdDichvuChitiet;
			dmucBhytChitraDacbiet.TileGiam = varTileGiam;
			dmucBhytChitraDacbiet.DungtuyenTraituyen = varDungtuyenTraituyen;
			dmucBhytChitraDacbiet.MaLoaithanhtoan = varMaLoaithanhtoan;
			dmucBhytChitraDacbiet.IsNew = false;
			if (HttpContext.Current != null)
			{
				dmucBhytChitraDacbiet.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucBhytChitraDacbiet.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x060001F7 RID: 503 RVA: 0x00007AF4 File Offset: 0x00005CF4
		public static TableSchema.TableColumn MaDoituongKcbColumn
		{
			get
			{
				return DmucBhytChitraDacbiet.Schema.Columns[0];
			}
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x060001F8 RID: 504 RVA: 0x00007B18 File Offset: 0x00005D18
		public static TableSchema.TableColumn IdDichvuColumn
		{
			get
			{
				return DmucBhytChitraDacbiet.Schema.Columns[1];
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x060001F9 RID: 505 RVA: 0x00007B3C File Offset: 0x00005D3C
		public static TableSchema.TableColumn IdDichvuChitietColumn
		{
			get
			{
				return DmucBhytChitraDacbiet.Schema.Columns[2];
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x060001FA RID: 506 RVA: 0x00007B60 File Offset: 0x00005D60
		public static TableSchema.TableColumn TileGiamColumn
		{
			get
			{
				return DmucBhytChitraDacbiet.Schema.Columns[3];
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x060001FB RID: 507 RVA: 0x00007B84 File Offset: 0x00005D84
		public static TableSchema.TableColumn DungtuyenTraituyenColumn
		{
			get
			{
				return DmucBhytChitraDacbiet.Schema.Columns[4];
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x060001FC RID: 508 RVA: 0x00007BA8 File Offset: 0x00005DA8
		public static TableSchema.TableColumn MaLoaithanhtoanColumn
		{
			get
			{
				return DmucBhytChitraDacbiet.Schema.Columns[5];
			}
		}

		// Token: 0x060001FD RID: 509 RVA: 0x00007BCC File Offset: 0x00005DCC
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060001FE RID: 510 RVA: 0x00007BE4 File Offset: 0x00005DE4
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060001FF RID: 511 RVA: 0x00007BFC File Offset: 0x00005DFC
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06000200 RID: 512 RVA: 0x00007C04 File Offset: 0x00005E04
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000201 RID: 513 RVA: 0x00007C0D File Offset: 0x00005E0D
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000202 RID: 514 RVA: 0x00007C16 File Offset: 0x00005E16
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000203 RID: 515 RVA: 0x00007C20 File Offset: 0x00005E20
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06000204 RID: 516 RVA: 0x00007C38 File Offset: 0x00005E38
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06000205 RID: 517 RVA: 0x00007C50 File Offset: 0x00005E50
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06000206 RID: 518 RVA: 0x00007C68 File Offset: 0x00005E68
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06000207 RID: 519 RVA: 0x00007C80 File Offset: 0x00005E80
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06000208 RID: 520 RVA: 0x00007C98 File Offset: 0x00005E98
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06000209 RID: 521 RVA: 0x00007CAF File Offset: 0x00005EAF
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x0600020A RID: 522 RVA: 0x00007CB7 File Offset: 0x00005EB7
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x0600020B RID: 523 RVA: 0x00007CBF File Offset: 0x00005EBF
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x0600020C RID: 524 RVA: 0x00007CC8 File Offset: 0x00005EC8
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x0600020D RID: 525 RVA: 0x00007CE0 File Offset: 0x00005EE0
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x0600020E RID: 526 RVA: 0x00007CF8 File Offset: 0x00005EF8
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x0600020F RID: 527 RVA: 0x00007D10 File Offset: 0x00005F10
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06000210 RID: 528 RVA: 0x00007D27 File Offset: 0x00005F27
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06000211 RID: 529 RVA: 0x00007D34 File Offset: 0x00005F34
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06000212 RID: 530 RVA: 0x00007D4C File Offset: 0x00005F4C
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06000213 RID: 531 RVA: 0x00007D64 File Offset: 0x00005F64
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06000214 RID: 532 RVA: 0x00007D7C File Offset: 0x00005F7C
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06000215 RID: 533 RVA: 0x00007D94 File Offset: 0x00005F94
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06000216 RID: 534 RVA: 0x00007DAC File Offset: 0x00005FAC
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06000217 RID: 535 RVA: 0x00007DB8 File Offset: 0x00005FB8
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06000218 RID: 536 RVA: 0x00007DCF File Offset: 0x00005FCF
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06000219 RID: 537 RVA: 0x00007DD8 File Offset: 0x00005FD8
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x0600021A RID: 538 RVA: 0x00007DE4 File Offset: 0x00005FE4
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x0600021B RID: 539 RVA: 0x00007DFB File Offset: 0x00005FFB
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x0600021C RID: 540 RVA: 0x00007E03 File Offset: 0x00006003
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x0600021D RID: 541 RVA: 0x00007E0B File Offset: 0x0000600B
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x0600021E RID: 542 RVA: 0x00007E14 File Offset: 0x00006014
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x0600021F RID: 543 RVA: 0x00007E2B File Offset: 0x0000602B
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06000220 RID: 544 RVA: 0x00007E34 File Offset: 0x00006034
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06000221 RID: 545 RVA: 0x00007E4B File Offset: 0x0000604B
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06000222 RID: 546 RVA: 0x00007E54 File Offset: 0x00006054
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06000223 RID: 547 RVA: 0x00007E6C File Offset: 0x0000606C
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06000224 RID: 548 RVA: 0x00007E84 File Offset: 0x00006084
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000018 RID: 24
		public struct Columns
		{
			// Token: 0x04000100 RID: 256
			public static string MaDoituongKcb = "ma_doituong_kcb";

			// Token: 0x04000101 RID: 257
			public static string IdDichvu = "id_dichvu";

			// Token: 0x04000102 RID: 258
			public static string IdDichvuChitiet = "id_dichvu_chitiet";

			// Token: 0x04000103 RID: 259
			public static string TileGiam = "tile_giam";

			// Token: 0x04000104 RID: 260
			public static string DungtuyenTraituyen = "dungtuyen_traituyen";

			// Token: 0x04000105 RID: 261
			public static string MaLoaithanhtoan = "ma_loaithanhtoan";
		}
	}
}
