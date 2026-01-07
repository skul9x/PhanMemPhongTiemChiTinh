using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200001F RID: 31
	[Serializable]
	public class DmucChung : ActiveRecord<DmucChung>, IActiveRecord, IRecordBase
	{
		// Token: 0x06000247 RID: 583 RVA: 0x00008490 File Offset: 0x00006690
		public DmucChung()
		{
			DmucChung.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06000248 RID: 584 RVA: 0x000084AF File Offset: 0x000066AF
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06000249 RID: 585 RVA: 0x000084BC File Offset: 0x000066BC
		public DmucChung(bool useDatabaseDefaults)
		{
			DmucChung.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x0600024A RID: 586 RVA: 0x000084EE File Offset: 0x000066EE
		public DmucChung(object keyID)
		{
			DmucChung.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x0600024B RID: 587 RVA: 0x0000850E File Offset: 0x0000670E
		public DmucChung(string columnName, object columnValue)
		{
			DmucChung.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x0600024C RID: 588 RVA: 0x0000852F File Offset: 0x0000672F
		protected static void SetSQLProps()
		{
			DmucChung.GetTableSchema();
		}

		// Token: 0x0600024D RID: 589 RVA: 0x00008538 File Offset: 0x00006738
		public static Query CreateQuery()
		{
			return new Query(DmucChung.Schema);
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x0600024E RID: 590 RVA: 0x00008554 File Offset: 0x00006754
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<DmucChung>.BaseSchema == null)
				{
					DmucChung.SetSQLProps();
				}
				return RecordBase<DmucChung>.BaseSchema;
			}
		}

		// Token: 0x0600024F RID: 591 RVA: 0x00008580 File Offset: 0x00006780
		private static void GetTableSchema()
		{
			if (!RecordBase<DmucChung>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("dmuc_chung", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "MA";
				tableColumn.DataType = DbType.String;
				tableColumn.MaxLength = 50;
				tableColumn.AutoIncrement = false;
				tableColumn.IsNullable = false;
				tableColumn.IsPrimaryKey = true;
				tableColumn.IsForeignKey = false;
				tableColumn.IsReadOnly = false;
				tableColumn.DefaultSetting = "";
				tableColumn.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn);
				TableSchema.TableColumn tableColumn2 = new TableSchema.TableColumn(table);
				tableColumn2.ColumnName = "LOAI";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 50;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = true;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "TEN";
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
				tableColumn4.ColumnName = "STT_HTHI";
				tableColumn4.DataType = DbType.Int32;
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
				tableColumn5.ColumnName = "TRANG_THAI";
				tableColumn5.DataType = DbType.Int32;
				tableColumn5.MaxLength = 0;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = false;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "TRANGTHAI_MACDINH";
				tableColumn6.DataType = DbType.Byte;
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
				tableColumn7.ColumnName = "VIET_TAT";
				tableColumn7.DataType = DbType.String;
				tableColumn7.MaxLength = 10;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "MOTA_THEM";
				tableColumn8.DataType = DbType.String;
				tableColumn8.MaxLength = 255;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = true;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "NGUOI_TAO";
				tableColumn9.DataType = DbType.String;
				tableColumn9.MaxLength = 30;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "NGAY_TAO";
				tableColumn10.DataType = DbType.DateTime;
				tableColumn10.MaxLength = 0;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "NGUOI_SUA";
				tableColumn11.DataType = DbType.String;
				tableColumn11.MaxLength = 30;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "NGAY_SUA";
				tableColumn12.DataType = DbType.DateTime;
				tableColumn12.MaxLength = 0;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = true;
				tableColumn12.IsPrimaryKey = false;
				tableColumn12.IsForeignKey = false;
				tableColumn12.IsReadOnly = false;
				tableColumn12.DefaultSetting = "";
				tableColumn12.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn12);
				RecordBase<DmucChung>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("dmuc_chung", table);
			}
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x06000250 RID: 592 RVA: 0x00008BB0 File Offset: 0x00006DB0
		// (set) Token: 0x06000251 RID: 593 RVA: 0x00008BCD File Offset: 0x00006DCD
		[XmlAttribute("Ma")]
		[Bindable(true)]
		public string Ma
		{
			get
			{
				return base.GetColumnValue<string>(DmucChung.Columns.Ma);
			}
			set
			{
				base.SetColumnValue(DmucChung.Columns.Ma, value);
			}
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x06000252 RID: 594 RVA: 0x00008BE0 File Offset: 0x00006DE0
		// (set) Token: 0x06000253 RID: 595 RVA: 0x00008BFD File Offset: 0x00006DFD
		[XmlAttribute("Loai")]
		[Bindable(true)]
		public string Loai
		{
			get
			{
				return base.GetColumnValue<string>(DmucChung.Columns.Loai);
			}
			set
			{
				base.SetColumnValue(DmucChung.Columns.Loai, value);
			}
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x06000254 RID: 596 RVA: 0x00008C10 File Offset: 0x00006E10
		// (set) Token: 0x06000255 RID: 597 RVA: 0x00008C2D File Offset: 0x00006E2D
		[Bindable(true)]
		[XmlAttribute("Ten")]
		public string Ten
		{
			get
			{
				return base.GetColumnValue<string>(DmucChung.Columns.Ten);
			}
			set
			{
				base.SetColumnValue(DmucChung.Columns.Ten, value);
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x06000256 RID: 598 RVA: 0x00008C40 File Offset: 0x00006E40
		// (set) Token: 0x06000257 RID: 599 RVA: 0x00008C5D File Offset: 0x00006E5D
		[XmlAttribute("SttHthi")]
		[Bindable(true)]
		public int SttHthi
		{
			get
			{
				return base.GetColumnValue<int>(DmucChung.Columns.SttHthi);
			}
			set
			{
				base.SetColumnValue(DmucChung.Columns.SttHthi, value);
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x06000258 RID: 600 RVA: 0x00008C74 File Offset: 0x00006E74
		// (set) Token: 0x06000259 RID: 601 RVA: 0x00008C91 File Offset: 0x00006E91
		[Bindable(true)]
		[XmlAttribute("TrangThai")]
		public int TrangThai
		{
			get
			{
				return base.GetColumnValue<int>(DmucChung.Columns.TrangThai);
			}
			set
			{
				base.SetColumnValue(DmucChung.Columns.TrangThai, value);
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x0600025A RID: 602 RVA: 0x00008CA8 File Offset: 0x00006EA8
		// (set) Token: 0x0600025B RID: 603 RVA: 0x00008CC5 File Offset: 0x00006EC5
		[XmlAttribute("TrangthaiMacdinh")]
		[Bindable(true)]
		public byte? TrangthaiMacdinh
		{
			get
			{
				return base.GetColumnValue<byte?>(DmucChung.Columns.TrangthaiMacdinh);
			}
			set
			{
				base.SetColumnValue(DmucChung.Columns.TrangthaiMacdinh, value);
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x0600025C RID: 604 RVA: 0x00008CDC File Offset: 0x00006EDC
		// (set) Token: 0x0600025D RID: 605 RVA: 0x00008CF9 File Offset: 0x00006EF9
		[Bindable(true)]
		[XmlAttribute("VietTat")]
		public string VietTat
		{
			get
			{
				return base.GetColumnValue<string>(DmucChung.Columns.VietTat);
			}
			set
			{
				base.SetColumnValue(DmucChung.Columns.VietTat, value);
			}
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x0600025E RID: 606 RVA: 0x00008D0C File Offset: 0x00006F0C
		// (set) Token: 0x0600025F RID: 607 RVA: 0x00008D29 File Offset: 0x00006F29
		[Bindable(true)]
		[XmlAttribute("MotaThem")]
		public string MotaThem
		{
			get
			{
				return base.GetColumnValue<string>(DmucChung.Columns.MotaThem);
			}
			set
			{
				base.SetColumnValue(DmucChung.Columns.MotaThem, value);
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x06000260 RID: 608 RVA: 0x00008D3C File Offset: 0x00006F3C
		// (set) Token: 0x06000261 RID: 609 RVA: 0x00008D59 File Offset: 0x00006F59
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(DmucChung.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(DmucChung.Columns.NguoiTao, value);
			}
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x06000262 RID: 610 RVA: 0x00008D6C File Offset: 0x00006F6C
		// (set) Token: 0x06000263 RID: 611 RVA: 0x00008D89 File Offset: 0x00006F89
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
		public DateTime? NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(DmucChung.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(DmucChung.Columns.NgayTao, value);
			}
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06000264 RID: 612 RVA: 0x00008DA0 File Offset: 0x00006FA0
		// (set) Token: 0x06000265 RID: 613 RVA: 0x00008DBD File Offset: 0x00006FBD
		[XmlAttribute("NguoiSua")]
		[Bindable(true)]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(DmucChung.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(DmucChung.Columns.NguoiSua, value);
			}
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x06000266 RID: 614 RVA: 0x00008DD0 File Offset: 0x00006FD0
		// (set) Token: 0x06000267 RID: 615 RVA: 0x00008DED File Offset: 0x00006FED
		[XmlAttribute("NgaySua")]
		[Bindable(true)]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(DmucChung.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(DmucChung.Columns.NgaySua, value);
			}
		}

		// Token: 0x06000268 RID: 616 RVA: 0x00008E04 File Offset: 0x00007004
		public static void Insert(string varMa, string varLoai, string varTen, int varSttHthi, int varTrangThai, byte? varTrangthaiMacdinh, string varVietTat, string varMotaThem, string varNguoiTao, DateTime? varNgayTao, string varNguoiSua, DateTime? varNgaySua)
		{
			DmucChung dmucChung = new DmucChung();
			dmucChung.Ma = varMa;
			dmucChung.Loai = varLoai;
			dmucChung.Ten = varTen;
			dmucChung.SttHthi = varSttHthi;
			dmucChung.TrangThai = varTrangThai;
			dmucChung.TrangthaiMacdinh = varTrangthaiMacdinh;
			dmucChung.VietTat = varVietTat;
			dmucChung.MotaThem = varMotaThem;
			dmucChung.NguoiTao = varNguoiTao;
			dmucChung.NgayTao = varNgayTao;
			dmucChung.NguoiSua = varNguoiSua;
			dmucChung.NgaySua = varNgaySua;
			if (HttpContext.Current != null)
			{
				dmucChung.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucChung.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06000269 RID: 617 RVA: 0x00008EC0 File Offset: 0x000070C0
		public static void Update(string varMa, string varLoai, string varTen, int varSttHthi, int varTrangThai, byte? varTrangthaiMacdinh, string varVietTat, string varMotaThem, string varNguoiTao, DateTime? varNgayTao, string varNguoiSua, DateTime? varNgaySua)
		{
			DmucChung dmucChung = new DmucChung();
			dmucChung.Ma = varMa;
			dmucChung.Loai = varLoai;
			dmucChung.Ten = varTen;
			dmucChung.SttHthi = varSttHthi;
			dmucChung.TrangThai = varTrangThai;
			dmucChung.TrangthaiMacdinh = varTrangthaiMacdinh;
			dmucChung.VietTat = varVietTat;
			dmucChung.MotaThem = varMotaThem;
			dmucChung.NguoiTao = varNguoiTao;
			dmucChung.NgayTao = varNgayTao;
			dmucChung.NguoiSua = varNguoiSua;
			dmucChung.NgaySua = varNgaySua;
			dmucChung.IsNew = false;
			if (HttpContext.Current != null)
			{
				dmucChung.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucChung.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x0600026A RID: 618 RVA: 0x00008F84 File Offset: 0x00007184
		public static TableSchema.TableColumn MaColumn
		{
			get
			{
				return DmucChung.Schema.Columns[0];
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x0600026B RID: 619 RVA: 0x00008FA8 File Offset: 0x000071A8
		public static TableSchema.TableColumn LoaiColumn
		{
			get
			{
				return DmucChung.Schema.Columns[1];
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x0600026C RID: 620 RVA: 0x00008FCC File Offset: 0x000071CC
		public static TableSchema.TableColumn TenColumn
		{
			get
			{
				return DmucChung.Schema.Columns[2];
			}
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x0600026D RID: 621 RVA: 0x00008FF0 File Offset: 0x000071F0
		public static TableSchema.TableColumn SttHthiColumn
		{
			get
			{
				return DmucChung.Schema.Columns[3];
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x0600026E RID: 622 RVA: 0x00009014 File Offset: 0x00007214
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return DmucChung.Schema.Columns[4];
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x0600026F RID: 623 RVA: 0x00009038 File Offset: 0x00007238
		public static TableSchema.TableColumn TrangthaiMacdinhColumn
		{
			get
			{
				return DmucChung.Schema.Columns[5];
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x06000270 RID: 624 RVA: 0x0000905C File Offset: 0x0000725C
		public static TableSchema.TableColumn VietTatColumn
		{
			get
			{
				return DmucChung.Schema.Columns[6];
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x06000271 RID: 625 RVA: 0x00009080 File Offset: 0x00007280
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return DmucChung.Schema.Columns[7];
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x06000272 RID: 626 RVA: 0x000090A4 File Offset: 0x000072A4
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return DmucChung.Schema.Columns[8];
			}
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x06000273 RID: 627 RVA: 0x000090C8 File Offset: 0x000072C8
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return DmucChung.Schema.Columns[9];
			}
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x06000274 RID: 628 RVA: 0x000090EC File Offset: 0x000072EC
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return DmucChung.Schema.Columns[10];
			}
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x06000275 RID: 629 RVA: 0x00009110 File Offset: 0x00007310
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return DmucChung.Schema.Columns[11];
			}
		}

		// Token: 0x06000276 RID: 630 RVA: 0x00009134 File Offset: 0x00007334
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06000277 RID: 631 RVA: 0x0000914C File Offset: 0x0000734C
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06000278 RID: 632 RVA: 0x00009164 File Offset: 0x00007364
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06000279 RID: 633 RVA: 0x0000916C File Offset: 0x0000736C
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600027A RID: 634 RVA: 0x00009175 File Offset: 0x00007375
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600027B RID: 635 RVA: 0x0000917E File Offset: 0x0000737E
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600027C RID: 636 RVA: 0x00009188 File Offset: 0x00007388
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x0600027D RID: 637 RVA: 0x000091A0 File Offset: 0x000073A0
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x0600027E RID: 638 RVA: 0x000091B8 File Offset: 0x000073B8
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x0600027F RID: 639 RVA: 0x000091D0 File Offset: 0x000073D0
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06000280 RID: 640 RVA: 0x000091E8 File Offset: 0x000073E8
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06000281 RID: 641 RVA: 0x00009200 File Offset: 0x00007400
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06000282 RID: 642 RVA: 0x00009217 File Offset: 0x00007417
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06000283 RID: 643 RVA: 0x0000921F File Offset: 0x0000741F
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06000284 RID: 644 RVA: 0x00009227 File Offset: 0x00007427
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06000285 RID: 645 RVA: 0x00009230 File Offset: 0x00007430
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06000286 RID: 646 RVA: 0x00009248 File Offset: 0x00007448
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06000287 RID: 647 RVA: 0x00009260 File Offset: 0x00007460
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06000288 RID: 648 RVA: 0x00009278 File Offset: 0x00007478
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06000289 RID: 649 RVA: 0x0000928F File Offset: 0x0000748F
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x0600028A RID: 650 RVA: 0x0000929C File Offset: 0x0000749C
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x0600028B RID: 651 RVA: 0x000092B4 File Offset: 0x000074B4
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x0600028C RID: 652 RVA: 0x000092CC File Offset: 0x000074CC
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x0600028D RID: 653 RVA: 0x000092E4 File Offset: 0x000074E4
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x0600028E RID: 654 RVA: 0x000092FC File Offset: 0x000074FC
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x0600028F RID: 655 RVA: 0x00009314 File Offset: 0x00007514
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06000290 RID: 656 RVA: 0x00009320 File Offset: 0x00007520
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06000291 RID: 657 RVA: 0x00009337 File Offset: 0x00007537
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06000292 RID: 658 RVA: 0x00009340 File Offset: 0x00007540
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06000293 RID: 659 RVA: 0x0000934C File Offset: 0x0000754C
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06000294 RID: 660 RVA: 0x00009363 File Offset: 0x00007563
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06000295 RID: 661 RVA: 0x0000936B File Offset: 0x0000756B
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06000296 RID: 662 RVA: 0x00009373 File Offset: 0x00007573
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06000297 RID: 663 RVA: 0x0000937C File Offset: 0x0000757C
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06000298 RID: 664 RVA: 0x00009393 File Offset: 0x00007593
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06000299 RID: 665 RVA: 0x0000939C File Offset: 0x0000759C
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x0600029A RID: 666 RVA: 0x000093B3 File Offset: 0x000075B3
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x0600029B RID: 667 RVA: 0x000093BC File Offset: 0x000075BC
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x0600029C RID: 668 RVA: 0x000093D4 File Offset: 0x000075D4
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x0600029D RID: 669 RVA: 0x000093EC File Offset: 0x000075EC
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000020 RID: 32
		public struct Columns
		{
			// Token: 0x040000D6 RID: 214
			public static string Ma = "MA";

			// Token: 0x040000D7 RID: 215
			public static string Loai = "LOAI";

			// Token: 0x040000D8 RID: 216
			public static string Ten = "TEN";

			// Token: 0x040000D9 RID: 217
			public static string SttHthi = "STT_HTHI";

			// Token: 0x040000DA RID: 218
			public static string TrangThai = "TRANG_THAI";

			// Token: 0x040000DB RID: 219
			public static string TrangthaiMacdinh = "TRANGTHAI_MACDINH";

			// Token: 0x040000DC RID: 220
			public static string VietTat = "VIET_TAT";

			// Token: 0x040000DD RID: 221
			public static string MotaThem = "MOTA_THEM";

			// Token: 0x040000DE RID: 222
			public static string NguoiTao = "NGUOI_TAO";

			// Token: 0x040000DF RID: 223
			public static string NgayTao = "NGAY_TAO";

			// Token: 0x040000E0 RID: 224
			public static string NguoiSua = "NGUOI_SUA";

			// Token: 0x040000E1 RID: 225
			public static string NgaySua = "NGAY_SUA";
		}
	}
}
