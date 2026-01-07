using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200029C RID: 668
	[Serializable]
	public class TXuatthuocTheodon : ActiveRecord<TXuatthuocTheodon>, IActiveRecord, IRecordBase
	{
		// Token: 0x0600525C RID: 21084 RVA: 0x001470C8 File Offset: 0x001452C8
		public TXuatthuocTheodon()
		{
			TXuatthuocTheodon.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x0600525D RID: 21085 RVA: 0x001470E7 File Offset: 0x001452E7
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x0600525E RID: 21086 RVA: 0x001470F4 File Offset: 0x001452F4
		public TXuatthuocTheodon(bool useDatabaseDefaults)
		{
			TXuatthuocTheodon.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x0600525F RID: 21087 RVA: 0x00147126 File Offset: 0x00145326
		public TXuatthuocTheodon(object keyID)
		{
			TXuatthuocTheodon.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06005260 RID: 21088 RVA: 0x00147146 File Offset: 0x00145346
		public TXuatthuocTheodon(string columnName, object columnValue)
		{
			TXuatthuocTheodon.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06005261 RID: 21089 RVA: 0x00147167 File Offset: 0x00145367
		protected static void SetSQLProps()
		{
			TXuatthuocTheodon.GetTableSchema();
		}

		// Token: 0x06005262 RID: 21090 RVA: 0x00147170 File Offset: 0x00145370
		public static Query CreateQuery()
		{
			return new Query(TXuatthuocTheodon.Schema);
		}

		// Token: 0x17001BEC RID: 7148
		// (get) Token: 0x06005263 RID: 21091 RVA: 0x0014718C File Offset: 0x0014538C
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<TXuatthuocTheodon>.BaseSchema == null)
				{
					TXuatthuocTheodon.SetSQLProps();
				}
				return RecordBase<TXuatthuocTheodon>.BaseSchema;
			}
		}

		// Token: 0x06005264 RID: 21092 RVA: 0x001471B8 File Offset: 0x001453B8
		private static void GetTableSchema()
		{
			if (!RecordBase<TXuatthuocTheodon>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("t_xuatthuoc_theodon", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_phieu";
				tableColumn.DataType = DbType.Int32;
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
				tableColumn2.ColumnName = "id_phieu_xuat";
				tableColumn2.DataType = DbType.Int32;
				tableColumn2.MaxLength = 0;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "id_thuoc";
				tableColumn3.DataType = DbType.Int32;
				tableColumn3.MaxLength = 0;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "so_luong";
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
				tableColumn5.ColumnName = "don_gia";
				tableColumn5.DataType = DbType.Decimal;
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
				tableColumn6.ColumnName = "phu_thu";
				tableColumn6.DataType = DbType.Decimal;
				tableColumn6.MaxLength = 0;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = false;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "bnhan_chitra";
				tableColumn7.DataType = DbType.Decimal;
				tableColumn7.MaxLength = 0;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = false;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "bhyt_chitra";
				tableColumn8.DataType = DbType.Decimal;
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
				tableColumn9.ColumnName = "ptram_bhyt";
				tableColumn9.DataType = DbType.Int32;
				tableColumn9.MaxLength = 0;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "chi_dan";
				tableColumn10.DataType = DbType.String;
				tableColumn10.MaxLength = 500;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "cach_dung";
				tableColumn11.DataType = DbType.String;
				tableColumn11.MaxLength = 255;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "chidan_them";
				tableColumn12.DataType = DbType.String;
				tableColumn12.MaxLength = 500;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = true;
				tableColumn12.IsPrimaryKey = false;
				tableColumn12.IsForeignKey = false;
				tableColumn12.IsReadOnly = false;
				tableColumn12.DefaultSetting = "";
				tableColumn12.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn12);
				TableSchema.TableColumn tableColumn13 = new TableSchema.TableColumn(table);
				tableColumn13.ColumnName = "solan_dung";
				tableColumn13.DataType = DbType.String;
				tableColumn13.MaxLength = 10;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = true;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				tableColumn13.DefaultSetting = "";
				tableColumn13.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "soluong_dung";
				tableColumn14.DataType = DbType.String;
				tableColumn14.MaxLength = 10;
				tableColumn14.AutoIncrement = false;
				tableColumn14.IsNullable = true;
				tableColumn14.IsPrimaryKey = false;
				tableColumn14.IsForeignKey = false;
				tableColumn14.IsReadOnly = false;
				tableColumn14.DefaultSetting = "";
				tableColumn14.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn14);
				TableSchema.TableColumn tableColumn15 = new TableSchema.TableColumn(table);
				tableColumn15.ColumnName = "ngay_tao";
				tableColumn15.DataType = DbType.DateTime;
				tableColumn15.MaxLength = 0;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = true;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				tableColumn15.DefaultSetting = "(getdate())";
				tableColumn15.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn15);
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "nguoi_tao";
				tableColumn16.DataType = DbType.String;
				tableColumn16.MaxLength = 50;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = true;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				tableColumn16.DefaultSetting = "";
				tableColumn16.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "id_chitietdonthuoc";
				tableColumn17.DataType = DbType.Int32;
				tableColumn17.MaxLength = 0;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = true;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				tableColumn17.DefaultSetting = "";
				tableColumn17.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "id_donthuoc";
				tableColumn18.DataType = DbType.Int32;
				tableColumn18.MaxLength = 0;
				tableColumn18.AutoIncrement = false;
				tableColumn18.IsNullable = true;
				tableColumn18.IsPrimaryKey = false;
				tableColumn18.IsForeignKey = false;
				tableColumn18.IsReadOnly = false;
				tableColumn18.DefaultSetting = "";
				tableColumn18.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn18);
				RecordBase<TXuatthuocTheodon>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("t_xuatthuoc_theodon", table);
			}
		}

		// Token: 0x17001BED RID: 7149
		// (get) Token: 0x06005265 RID: 21093 RVA: 0x00147AD8 File Offset: 0x00145CD8
		// (set) Token: 0x06005266 RID: 21094 RVA: 0x00147AF5 File Offset: 0x00145CF5
		[XmlAttribute("IdPhieu")]
		[Bindable(true)]
		public int IdPhieu
		{
			get
			{
				return base.GetColumnValue<int>(TXuatthuocTheodon.Columns.IdPhieu);
			}
			set
			{
				base.SetColumnValue(TXuatthuocTheodon.Columns.IdPhieu, value);
			}
		}

		// Token: 0x17001BEE RID: 7150
		// (get) Token: 0x06005267 RID: 21095 RVA: 0x00147B0C File Offset: 0x00145D0C
		// (set) Token: 0x06005268 RID: 21096 RVA: 0x00147B29 File Offset: 0x00145D29
		[Bindable(true)]
		[XmlAttribute("IdPhieuXuat")]
		public int IdPhieuXuat
		{
			get
			{
				return base.GetColumnValue<int>(TXuatthuocTheodon.Columns.IdPhieuXuat);
			}
			set
			{
				base.SetColumnValue(TXuatthuocTheodon.Columns.IdPhieuXuat, value);
			}
		}

		// Token: 0x17001BEF RID: 7151
		// (get) Token: 0x06005269 RID: 21097 RVA: 0x00147B40 File Offset: 0x00145D40
		// (set) Token: 0x0600526A RID: 21098 RVA: 0x00147B5D File Offset: 0x00145D5D
		[XmlAttribute("IdThuoc")]
		[Bindable(true)]
		public int IdThuoc
		{
			get
			{
				return base.GetColumnValue<int>(TXuatthuocTheodon.Columns.IdThuoc);
			}
			set
			{
				base.SetColumnValue(TXuatthuocTheodon.Columns.IdThuoc, value);
			}
		}

		// Token: 0x17001BF0 RID: 7152
		// (get) Token: 0x0600526B RID: 21099 RVA: 0x00147B74 File Offset: 0x00145D74
		// (set) Token: 0x0600526C RID: 21100 RVA: 0x00147B91 File Offset: 0x00145D91
		[Bindable(true)]
		[XmlAttribute("SoLuong")]
		public decimal SoLuong
		{
			get
			{
				return base.GetColumnValue<decimal>(TXuatthuocTheodon.Columns.SoLuong);
			}
			set
			{
				base.SetColumnValue(TXuatthuocTheodon.Columns.SoLuong, value);
			}
		}

		// Token: 0x17001BF1 RID: 7153
		// (get) Token: 0x0600526D RID: 21101 RVA: 0x00147BA8 File Offset: 0x00145DA8
		// (set) Token: 0x0600526E RID: 21102 RVA: 0x00147BC5 File Offset: 0x00145DC5
		[XmlAttribute("DonGia")]
		[Bindable(true)]
		public decimal DonGia
		{
			get
			{
				return base.GetColumnValue<decimal>(TXuatthuocTheodon.Columns.DonGia);
			}
			set
			{
				base.SetColumnValue(TXuatthuocTheodon.Columns.DonGia, value);
			}
		}

		// Token: 0x17001BF2 RID: 7154
		// (get) Token: 0x0600526F RID: 21103 RVA: 0x00147BDC File Offset: 0x00145DDC
		// (set) Token: 0x06005270 RID: 21104 RVA: 0x00147BF9 File Offset: 0x00145DF9
		[XmlAttribute("PhuThu")]
		[Bindable(true)]
		public decimal PhuThu
		{
			get
			{
				return base.GetColumnValue<decimal>(TXuatthuocTheodon.Columns.PhuThu);
			}
			set
			{
				base.SetColumnValue(TXuatthuocTheodon.Columns.PhuThu, value);
			}
		}

		// Token: 0x17001BF3 RID: 7155
		// (get) Token: 0x06005271 RID: 21105 RVA: 0x00147C10 File Offset: 0x00145E10
		// (set) Token: 0x06005272 RID: 21106 RVA: 0x00147C2D File Offset: 0x00145E2D
		[XmlAttribute("BnhanChitra")]
		[Bindable(true)]
		public decimal BnhanChitra
		{
			get
			{
				return base.GetColumnValue<decimal>(TXuatthuocTheodon.Columns.BnhanChitra);
			}
			set
			{
				base.SetColumnValue(TXuatthuocTheodon.Columns.BnhanChitra, value);
			}
		}

		// Token: 0x17001BF4 RID: 7156
		// (get) Token: 0x06005273 RID: 21107 RVA: 0x00147C44 File Offset: 0x00145E44
		// (set) Token: 0x06005274 RID: 21108 RVA: 0x00147C61 File Offset: 0x00145E61
		[Bindable(true)]
		[XmlAttribute("BhytChitra")]
		public decimal BhytChitra
		{
			get
			{
				return base.GetColumnValue<decimal>(TXuatthuocTheodon.Columns.BhytChitra);
			}
			set
			{
				base.SetColumnValue(TXuatthuocTheodon.Columns.BhytChitra, value);
			}
		}

		// Token: 0x17001BF5 RID: 7157
		// (get) Token: 0x06005275 RID: 21109 RVA: 0x00147C78 File Offset: 0x00145E78
		// (set) Token: 0x06005276 RID: 21110 RVA: 0x00147C95 File Offset: 0x00145E95
		[Bindable(true)]
		[XmlAttribute("PtramBhyt")]
		public int? PtramBhyt
		{
			get
			{
				return base.GetColumnValue<int?>(TXuatthuocTheodon.Columns.PtramBhyt);
			}
			set
			{
				base.SetColumnValue(TXuatthuocTheodon.Columns.PtramBhyt, value);
			}
		}

		// Token: 0x17001BF6 RID: 7158
		// (get) Token: 0x06005277 RID: 21111 RVA: 0x00147CAC File Offset: 0x00145EAC
		// (set) Token: 0x06005278 RID: 21112 RVA: 0x00147CC9 File Offset: 0x00145EC9
		[XmlAttribute("ChiDan")]
		[Bindable(true)]
		public string ChiDan
		{
			get
			{
				return base.GetColumnValue<string>(TXuatthuocTheodon.Columns.ChiDan);
			}
			set
			{
				base.SetColumnValue(TXuatthuocTheodon.Columns.ChiDan, value);
			}
		}

		// Token: 0x17001BF7 RID: 7159
		// (get) Token: 0x06005279 RID: 21113 RVA: 0x00147CDC File Offset: 0x00145EDC
		// (set) Token: 0x0600527A RID: 21114 RVA: 0x00147CF9 File Offset: 0x00145EF9
		[Bindable(true)]
		[XmlAttribute("CachDung")]
		public string CachDung
		{
			get
			{
				return base.GetColumnValue<string>(TXuatthuocTheodon.Columns.CachDung);
			}
			set
			{
				base.SetColumnValue(TXuatthuocTheodon.Columns.CachDung, value);
			}
		}

		// Token: 0x17001BF8 RID: 7160
		// (get) Token: 0x0600527B RID: 21115 RVA: 0x00147D0C File Offset: 0x00145F0C
		// (set) Token: 0x0600527C RID: 21116 RVA: 0x00147D29 File Offset: 0x00145F29
		[XmlAttribute("ChidanThem")]
		[Bindable(true)]
		public string ChidanThem
		{
			get
			{
				return base.GetColumnValue<string>(TXuatthuocTheodon.Columns.ChidanThem);
			}
			set
			{
				base.SetColumnValue(TXuatthuocTheodon.Columns.ChidanThem, value);
			}
		}

		// Token: 0x17001BF9 RID: 7161
		// (get) Token: 0x0600527D RID: 21117 RVA: 0x00147D3C File Offset: 0x00145F3C
		// (set) Token: 0x0600527E RID: 21118 RVA: 0x00147D59 File Offset: 0x00145F59
		[XmlAttribute("SolanDung")]
		[Bindable(true)]
		public string SolanDung
		{
			get
			{
				return base.GetColumnValue<string>(TXuatthuocTheodon.Columns.SolanDung);
			}
			set
			{
				base.SetColumnValue(TXuatthuocTheodon.Columns.SolanDung, value);
			}
		}

		// Token: 0x17001BFA RID: 7162
		// (get) Token: 0x0600527F RID: 21119 RVA: 0x00147D6C File Offset: 0x00145F6C
		// (set) Token: 0x06005280 RID: 21120 RVA: 0x00147D89 File Offset: 0x00145F89
		[XmlAttribute("SoluongDung")]
		[Bindable(true)]
		public string SoluongDung
		{
			get
			{
				return base.GetColumnValue<string>(TXuatthuocTheodon.Columns.SoluongDung);
			}
			set
			{
				base.SetColumnValue(TXuatthuocTheodon.Columns.SoluongDung, value);
			}
		}

		// Token: 0x17001BFB RID: 7163
		// (get) Token: 0x06005281 RID: 21121 RVA: 0x00147D9C File Offset: 0x00145F9C
		// (set) Token: 0x06005282 RID: 21122 RVA: 0x00147DB9 File Offset: 0x00145FB9
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
		public DateTime? NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(TXuatthuocTheodon.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(TXuatthuocTheodon.Columns.NgayTao, value);
			}
		}

		// Token: 0x17001BFC RID: 7164
		// (get) Token: 0x06005283 RID: 21123 RVA: 0x00147DD0 File Offset: 0x00145FD0
		// (set) Token: 0x06005284 RID: 21124 RVA: 0x00147DED File Offset: 0x00145FED
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(TXuatthuocTheodon.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(TXuatthuocTheodon.Columns.NguoiTao, value);
			}
		}

		// Token: 0x17001BFD RID: 7165
		// (get) Token: 0x06005285 RID: 21125 RVA: 0x00147E00 File Offset: 0x00146000
		// (set) Token: 0x06005286 RID: 21126 RVA: 0x00147E1D File Offset: 0x0014601D
		[XmlAttribute("IdChitietdonthuoc")]
		[Bindable(true)]
		public int? IdChitietdonthuoc
		{
			get
			{
				return base.GetColumnValue<int?>(TXuatthuocTheodon.Columns.IdChitietdonthuoc);
			}
			set
			{
				base.SetColumnValue(TXuatthuocTheodon.Columns.IdChitietdonthuoc, value);
			}
		}

		// Token: 0x17001BFE RID: 7166
		// (get) Token: 0x06005287 RID: 21127 RVA: 0x00147E34 File Offset: 0x00146034
		// (set) Token: 0x06005288 RID: 21128 RVA: 0x00147E51 File Offset: 0x00146051
		[XmlAttribute("IdDonthuoc")]
		[Bindable(true)]
		public int? IdDonthuoc
		{
			get
			{
				return base.GetColumnValue<int?>(TXuatthuocTheodon.Columns.IdDonthuoc);
			}
			set
			{
				base.SetColumnValue(TXuatthuocTheodon.Columns.IdDonthuoc, value);
			}
		}

		// Token: 0x06005289 RID: 21129 RVA: 0x00147E68 File Offset: 0x00146068
		public static void Insert(int varIdPhieuXuat, int varIdThuoc, decimal varSoLuong, decimal varDonGia, decimal varPhuThu, decimal varBnhanChitra, decimal varBhytChitra, int? varPtramBhyt, string varChiDan, string varCachDung, string varChidanThem, string varSolanDung, string varSoluongDung, DateTime? varNgayTao, string varNguoiTao, int? varIdChitietdonthuoc, int? varIdDonthuoc)
		{
			TXuatthuocTheodon txuatthuocTheodon = new TXuatthuocTheodon();
			txuatthuocTheodon.IdPhieuXuat = varIdPhieuXuat;
			txuatthuocTheodon.IdThuoc = varIdThuoc;
			txuatthuocTheodon.SoLuong = varSoLuong;
			txuatthuocTheodon.DonGia = varDonGia;
			txuatthuocTheodon.PhuThu = varPhuThu;
			txuatthuocTheodon.BnhanChitra = varBnhanChitra;
			txuatthuocTheodon.BhytChitra = varBhytChitra;
			txuatthuocTheodon.PtramBhyt = varPtramBhyt;
			txuatthuocTheodon.ChiDan = varChiDan;
			txuatthuocTheodon.CachDung = varCachDung;
			txuatthuocTheodon.ChidanThem = varChidanThem;
			txuatthuocTheodon.SolanDung = varSolanDung;
			txuatthuocTheodon.SoluongDung = varSoluongDung;
			txuatthuocTheodon.NgayTao = varNgayTao;
			txuatthuocTheodon.NguoiTao = varNguoiTao;
			txuatthuocTheodon.IdChitietdonthuoc = varIdChitietdonthuoc;
			txuatthuocTheodon.IdDonthuoc = varIdDonthuoc;
			if (HttpContext.Current != null)
			{
				txuatthuocTheodon.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				txuatthuocTheodon.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x0600528A RID: 21130 RVA: 0x00147F50 File Offset: 0x00146150
		public static void Update(int varIdPhieu, int varIdPhieuXuat, int varIdThuoc, decimal varSoLuong, decimal varDonGia, decimal varPhuThu, decimal varBnhanChitra, decimal varBhytChitra, int? varPtramBhyt, string varChiDan, string varCachDung, string varChidanThem, string varSolanDung, string varSoluongDung, DateTime? varNgayTao, string varNguoiTao, int? varIdChitietdonthuoc, int? varIdDonthuoc)
		{
			TXuatthuocTheodon txuatthuocTheodon = new TXuatthuocTheodon();
			txuatthuocTheodon.IdPhieu = varIdPhieu;
			txuatthuocTheodon.IdPhieuXuat = varIdPhieuXuat;
			txuatthuocTheodon.IdThuoc = varIdThuoc;
			txuatthuocTheodon.SoLuong = varSoLuong;
			txuatthuocTheodon.DonGia = varDonGia;
			txuatthuocTheodon.PhuThu = varPhuThu;
			txuatthuocTheodon.BnhanChitra = varBnhanChitra;
			txuatthuocTheodon.BhytChitra = varBhytChitra;
			txuatthuocTheodon.PtramBhyt = varPtramBhyt;
			txuatthuocTheodon.ChiDan = varChiDan;
			txuatthuocTheodon.CachDung = varCachDung;
			txuatthuocTheodon.ChidanThem = varChidanThem;
			txuatthuocTheodon.SolanDung = varSolanDung;
			txuatthuocTheodon.SoluongDung = varSoluongDung;
			txuatthuocTheodon.NgayTao = varNgayTao;
			txuatthuocTheodon.NguoiTao = varNguoiTao;
			txuatthuocTheodon.IdChitietdonthuoc = varIdChitietdonthuoc;
			txuatthuocTheodon.IdDonthuoc = varIdDonthuoc;
			txuatthuocTheodon.IsNew = false;
			if (HttpContext.Current != null)
			{
				txuatthuocTheodon.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				txuatthuocTheodon.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17001BFF RID: 7167
		// (get) Token: 0x0600528B RID: 21131 RVA: 0x0014804C File Offset: 0x0014624C
		public static TableSchema.TableColumn IdPhieuColumn
		{
			get
			{
				return TXuatthuocTheodon.Schema.Columns[0];
			}
		}

		// Token: 0x17001C00 RID: 7168
		// (get) Token: 0x0600528C RID: 21132 RVA: 0x00148070 File Offset: 0x00146270
		public static TableSchema.TableColumn IdPhieuXuatColumn
		{
			get
			{
				return TXuatthuocTheodon.Schema.Columns[1];
			}
		}

		// Token: 0x17001C01 RID: 7169
		// (get) Token: 0x0600528D RID: 21133 RVA: 0x00148094 File Offset: 0x00146294
		public static TableSchema.TableColumn IdThuocColumn
		{
			get
			{
				return TXuatthuocTheodon.Schema.Columns[2];
			}
		}

		// Token: 0x17001C02 RID: 7170
		// (get) Token: 0x0600528E RID: 21134 RVA: 0x001480B8 File Offset: 0x001462B8
		public static TableSchema.TableColumn SoLuongColumn
		{
			get
			{
				return TXuatthuocTheodon.Schema.Columns[3];
			}
		}

		// Token: 0x17001C03 RID: 7171
		// (get) Token: 0x0600528F RID: 21135 RVA: 0x001480DC File Offset: 0x001462DC
		public static TableSchema.TableColumn DonGiaColumn
		{
			get
			{
				return TXuatthuocTheodon.Schema.Columns[4];
			}
		}

		// Token: 0x17001C04 RID: 7172
		// (get) Token: 0x06005290 RID: 21136 RVA: 0x00148100 File Offset: 0x00146300
		public static TableSchema.TableColumn PhuThuColumn
		{
			get
			{
				return TXuatthuocTheodon.Schema.Columns[5];
			}
		}

		// Token: 0x17001C05 RID: 7173
		// (get) Token: 0x06005291 RID: 21137 RVA: 0x00148124 File Offset: 0x00146324
		public static TableSchema.TableColumn BnhanChitraColumn
		{
			get
			{
				return TXuatthuocTheodon.Schema.Columns[6];
			}
		}

		// Token: 0x17001C06 RID: 7174
		// (get) Token: 0x06005292 RID: 21138 RVA: 0x00148148 File Offset: 0x00146348
		public static TableSchema.TableColumn BhytChitraColumn
		{
			get
			{
				return TXuatthuocTheodon.Schema.Columns[7];
			}
		}

		// Token: 0x17001C07 RID: 7175
		// (get) Token: 0x06005293 RID: 21139 RVA: 0x0014816C File Offset: 0x0014636C
		public static TableSchema.TableColumn PtramBhytColumn
		{
			get
			{
				return TXuatthuocTheodon.Schema.Columns[8];
			}
		}

		// Token: 0x17001C08 RID: 7176
		// (get) Token: 0x06005294 RID: 21140 RVA: 0x00148190 File Offset: 0x00146390
		public static TableSchema.TableColumn ChiDanColumn
		{
			get
			{
				return TXuatthuocTheodon.Schema.Columns[9];
			}
		}

		// Token: 0x17001C09 RID: 7177
		// (get) Token: 0x06005295 RID: 21141 RVA: 0x001481B4 File Offset: 0x001463B4
		public static TableSchema.TableColumn CachDungColumn
		{
			get
			{
				return TXuatthuocTheodon.Schema.Columns[10];
			}
		}

		// Token: 0x17001C0A RID: 7178
		// (get) Token: 0x06005296 RID: 21142 RVA: 0x001481D8 File Offset: 0x001463D8
		public static TableSchema.TableColumn ChidanThemColumn
		{
			get
			{
				return TXuatthuocTheodon.Schema.Columns[11];
			}
		}

		// Token: 0x17001C0B RID: 7179
		// (get) Token: 0x06005297 RID: 21143 RVA: 0x001481FC File Offset: 0x001463FC
		public static TableSchema.TableColumn SolanDungColumn
		{
			get
			{
				return TXuatthuocTheodon.Schema.Columns[12];
			}
		}

		// Token: 0x17001C0C RID: 7180
		// (get) Token: 0x06005298 RID: 21144 RVA: 0x00148220 File Offset: 0x00146420
		public static TableSchema.TableColumn SoluongDungColumn
		{
			get
			{
				return TXuatthuocTheodon.Schema.Columns[13];
			}
		}

		// Token: 0x17001C0D RID: 7181
		// (get) Token: 0x06005299 RID: 21145 RVA: 0x00148244 File Offset: 0x00146444
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return TXuatthuocTheodon.Schema.Columns[14];
			}
		}

		// Token: 0x17001C0E RID: 7182
		// (get) Token: 0x0600529A RID: 21146 RVA: 0x00148268 File Offset: 0x00146468
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return TXuatthuocTheodon.Schema.Columns[15];
			}
		}

		// Token: 0x17001C0F RID: 7183
		// (get) Token: 0x0600529B RID: 21147 RVA: 0x0014828C File Offset: 0x0014648C
		public static TableSchema.TableColumn IdChitietdonthuocColumn
		{
			get
			{
				return TXuatthuocTheodon.Schema.Columns[16];
			}
		}

		// Token: 0x17001C10 RID: 7184
		// (get) Token: 0x0600529C RID: 21148 RVA: 0x001482B0 File Offset: 0x001464B0
		public static TableSchema.TableColumn IdDonthuocColumn
		{
			get
			{
				return TXuatthuocTheodon.Schema.Columns[17];
			}
		}

		// Token: 0x0600529D RID: 21149 RVA: 0x001482D4 File Offset: 0x001464D4
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x0600529E RID: 21150 RVA: 0x001482EC File Offset: 0x001464EC
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x0600529F RID: 21151 RVA: 0x00148304 File Offset: 0x00146504
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060052A0 RID: 21152 RVA: 0x0014830C File Offset: 0x0014650C
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060052A1 RID: 21153 RVA: 0x00148315 File Offset: 0x00146515
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060052A2 RID: 21154 RVA: 0x0014831E File Offset: 0x0014651E
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060052A3 RID: 21155 RVA: 0x00148328 File Offset: 0x00146528
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060052A4 RID: 21156 RVA: 0x00148340 File Offset: 0x00146540
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060052A5 RID: 21157 RVA: 0x00148358 File Offset: 0x00146558
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060052A6 RID: 21158 RVA: 0x00148370 File Offset: 0x00146570
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060052A7 RID: 21159 RVA: 0x00148388 File Offset: 0x00146588
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060052A8 RID: 21160 RVA: 0x001483A0 File Offset: 0x001465A0
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060052A9 RID: 21161 RVA: 0x001483B7 File Offset: 0x001465B7
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060052AA RID: 21162 RVA: 0x001483BF File Offset: 0x001465BF
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060052AB RID: 21163 RVA: 0x001483C7 File Offset: 0x001465C7
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060052AC RID: 21164 RVA: 0x001483D0 File Offset: 0x001465D0
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060052AD RID: 21165 RVA: 0x001483E8 File Offset: 0x001465E8
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060052AE RID: 21166 RVA: 0x00148400 File Offset: 0x00146600
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060052AF RID: 21167 RVA: 0x00148418 File Offset: 0x00146618
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060052B0 RID: 21168 RVA: 0x0014842F File Offset: 0x0014662F
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060052B1 RID: 21169 RVA: 0x0014843C File Offset: 0x0014663C
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060052B2 RID: 21170 RVA: 0x00148454 File Offset: 0x00146654
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060052B3 RID: 21171 RVA: 0x0014846C File Offset: 0x0014666C
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060052B4 RID: 21172 RVA: 0x00148484 File Offset: 0x00146684
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060052B5 RID: 21173 RVA: 0x0014849C File Offset: 0x0014669C
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060052B6 RID: 21174 RVA: 0x001484B4 File Offset: 0x001466B4
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060052B7 RID: 21175 RVA: 0x001484C0 File Offset: 0x001466C0
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060052B8 RID: 21176 RVA: 0x001484D7 File Offset: 0x001466D7
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060052B9 RID: 21177 RVA: 0x001484E0 File Offset: 0x001466E0
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060052BA RID: 21178 RVA: 0x001484EC File Offset: 0x001466EC
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060052BB RID: 21179 RVA: 0x00148503 File Offset: 0x00146703
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060052BC RID: 21180 RVA: 0x0014850B File Offset: 0x0014670B
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060052BD RID: 21181 RVA: 0x00148513 File Offset: 0x00146713
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060052BE RID: 21182 RVA: 0x0014851C File Offset: 0x0014671C
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060052BF RID: 21183 RVA: 0x00148533 File Offset: 0x00146733
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x060052C0 RID: 21184 RVA: 0x0014853C File Offset: 0x0014673C
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060052C1 RID: 21185 RVA: 0x00148553 File Offset: 0x00146753
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x060052C2 RID: 21186 RVA: 0x0014855C File Offset: 0x0014675C
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060052C3 RID: 21187 RVA: 0x00148574 File Offset: 0x00146774
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060052C4 RID: 21188 RVA: 0x0014858C File Offset: 0x0014678C
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x0200029D RID: 669
		public struct Columns
		{
			// Token: 0x04000F17 RID: 3863
			public static string IdPhieu = "id_phieu";

			// Token: 0x04000F18 RID: 3864
			public static string IdPhieuXuat = "id_phieu_xuat";

			// Token: 0x04000F19 RID: 3865
			public static string IdThuoc = "id_thuoc";

			// Token: 0x04000F1A RID: 3866
			public static string SoLuong = "so_luong";

			// Token: 0x04000F1B RID: 3867
			public static string DonGia = "don_gia";

			// Token: 0x04000F1C RID: 3868
			public static string PhuThu = "phu_thu";

			// Token: 0x04000F1D RID: 3869
			public static string BnhanChitra = "bnhan_chitra";

			// Token: 0x04000F1E RID: 3870
			public static string BhytChitra = "bhyt_chitra";

			// Token: 0x04000F1F RID: 3871
			public static string PtramBhyt = "ptram_bhyt";

			// Token: 0x04000F20 RID: 3872
			public static string ChiDan = "chi_dan";

			// Token: 0x04000F21 RID: 3873
			public static string CachDung = "cach_dung";

			// Token: 0x04000F22 RID: 3874
			public static string ChidanThem = "chidan_them";

			// Token: 0x04000F23 RID: 3875
			public static string SolanDung = "solan_dung";

			// Token: 0x04000F24 RID: 3876
			public static string SoluongDung = "soluong_dung";

			// Token: 0x04000F25 RID: 3877
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000F26 RID: 3878
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000F27 RID: 3879
			public static string IdChitietdonthuoc = "id_chitietdonthuoc";

			// Token: 0x04000F28 RID: 3880
			public static string IdDonthuoc = "id_donthuoc";
		}
	}
}
