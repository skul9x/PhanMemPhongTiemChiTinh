using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200010B RID: 267
	[Serializable]
	public class KcbPhieuthu : ActiveRecord<KcbPhieuthu>, IActiveRecord, IRecordBase
	{
		// Token: 0x06002412 RID: 9234 RVA: 0x0008A2B8 File Offset: 0x000884B8
		public KcbPhieuthu()
		{
			KcbPhieuthu.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06002413 RID: 9235 RVA: 0x0008A2D7 File Offset: 0x000884D7
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06002414 RID: 9236 RVA: 0x0008A2E4 File Offset: 0x000884E4
		public KcbPhieuthu(bool useDatabaseDefaults)
		{
			KcbPhieuthu.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06002415 RID: 9237 RVA: 0x0008A316 File Offset: 0x00088516
		public KcbPhieuthu(object keyID)
		{
			KcbPhieuthu.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06002416 RID: 9238 RVA: 0x0008A336 File Offset: 0x00088536
		public KcbPhieuthu(string columnName, object columnValue)
		{
			KcbPhieuthu.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06002417 RID: 9239 RVA: 0x0008A357 File Offset: 0x00088557
		protected static void SetSQLProps()
		{
			KcbPhieuthu.GetTableSchema();
		}

		// Token: 0x06002418 RID: 9240 RVA: 0x0008A360 File Offset: 0x00088560
		public static Query CreateQuery()
		{
			return new Query(KcbPhieuthu.Schema);
		}

		// Token: 0x17000E3C RID: 3644
		// (get) Token: 0x06002419 RID: 9241 RVA: 0x0008A37C File Offset: 0x0008857C
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<KcbPhieuthu>.BaseSchema == null)
				{
					KcbPhieuthu.SetSQLProps();
				}
				return RecordBase<KcbPhieuthu>.BaseSchema;
			}
		}

		// Token: 0x0600241A RID: 9242 RVA: 0x0008A3A8 File Offset: 0x000885A8
		private static void GetTableSchema()
		{
			if (!RecordBase<KcbPhieuthu>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("kcb_phieuthu", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_phieuthu";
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
				tableColumn2.ColumnName = "ma_phieuthu";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 50;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "id_thanhtoan";
				tableColumn3.DataType = DbType.Int64;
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
				tableColumn4.ColumnName = "id_benhnhan";
				tableColumn4.DataType = DbType.Int64;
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
				tableColumn5.ColumnName = "ma_luotkham";
				tableColumn5.DataType = DbType.String;
				tableColumn5.MaxLength = 10;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = true;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "ngay_thuchien";
				tableColumn6.DataType = DbType.DateTime;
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
				tableColumn7.ColumnName = "nguoi_nop";
				tableColumn7.DataType = DbType.String;
				tableColumn7.MaxLength = 100;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = false;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "lydo_nop";
				tableColumn8.DataType = DbType.String;
				tableColumn8.MaxLength = 500;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = false;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "so_tien";
				tableColumn9.DataType = DbType.Currency;
				tableColumn9.MaxLength = 0;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = false;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "sotien_goc";
				tableColumn10.DataType = DbType.Decimal;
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
				tableColumn11.ColumnName = "ma_lydo_chietkhau";
				tableColumn11.DataType = DbType.String;
				tableColumn11.MaxLength = 20;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "tien_chietkhauchitiet";
				tableColumn12.DataType = DbType.Decimal;
				tableColumn12.MaxLength = 0;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = true;
				tableColumn12.IsPrimaryKey = false;
				tableColumn12.IsForeignKey = false;
				tableColumn12.IsReadOnly = false;
				tableColumn12.DefaultSetting = "";
				tableColumn12.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn12);
				TableSchema.TableColumn tableColumn13 = new TableSchema.TableColumn(table);
				tableColumn13.ColumnName = "tien_chietkhau";
				tableColumn13.DataType = DbType.Decimal;
				tableColumn13.MaxLength = 0;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = true;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				tableColumn13.DefaultSetting = "";
				tableColumn13.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "tien_chietkhauhoadon";
				tableColumn14.DataType = DbType.Decimal;
				tableColumn14.MaxLength = 0;
				tableColumn14.AutoIncrement = false;
				tableColumn14.IsNullable = true;
				tableColumn14.IsPrimaryKey = false;
				tableColumn14.IsForeignKey = false;
				tableColumn14.IsReadOnly = false;
				tableColumn14.DefaultSetting = "";
				tableColumn14.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn14);
				TableSchema.TableColumn tableColumn15 = new TableSchema.TableColumn(table);
				tableColumn15.ColumnName = "soluong_chungtugoc";
				tableColumn15.DataType = DbType.Int16;
				tableColumn15.MaxLength = 0;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = true;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				tableColumn15.DefaultSetting = "((1))";
				tableColumn15.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn15);
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "taikhoan_no";
				tableColumn16.DataType = DbType.String;
				tableColumn16.MaxLength = 10;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = true;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				tableColumn16.DefaultSetting = "";
				tableColumn16.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "taikhoan_co";
				tableColumn17.DataType = DbType.String;
				tableColumn17.MaxLength = 10;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = true;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				tableColumn17.DefaultSetting = "";
				tableColumn17.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "loai_phieuthu";
				tableColumn18.DataType = DbType.Byte;
				tableColumn18.MaxLength = 0;
				tableColumn18.AutoIncrement = false;
				tableColumn18.IsNullable = true;
				tableColumn18.IsPrimaryKey = false;
				tableColumn18.IsForeignKey = false;
				tableColumn18.IsReadOnly = false;
				tableColumn18.DefaultSetting = "";
				tableColumn18.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn18);
				TableSchema.TableColumn tableColumn19 = new TableSchema.TableColumn(table);
				tableColumn19.ColumnName = "id_nhanvien";
				tableColumn19.DataType = DbType.Int16;
				tableColumn19.MaxLength = 0;
				tableColumn19.AutoIncrement = false;
				tableColumn19.IsNullable = true;
				tableColumn19.IsPrimaryKey = false;
				tableColumn19.IsForeignKey = false;
				tableColumn19.IsReadOnly = false;
				tableColumn19.DefaultSetting = "";
				tableColumn19.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn19);
				TableSchema.TableColumn tableColumn20 = new TableSchema.TableColumn(table);
				tableColumn20.ColumnName = "id_khoa_thuchien";
				tableColumn20.DataType = DbType.Int16;
				tableColumn20.MaxLength = 0;
				tableColumn20.AutoIncrement = false;
				tableColumn20.IsNullable = true;
				tableColumn20.IsPrimaryKey = false;
				tableColumn20.IsForeignKey = false;
				tableColumn20.IsReadOnly = false;
				tableColumn20.DefaultSetting = "";
				tableColumn20.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn20);
				TableSchema.TableColumn tableColumn21 = new TableSchema.TableColumn(table);
				tableColumn21.ColumnName = "noi_tru";
				tableColumn21.DataType = DbType.Byte;
				tableColumn21.MaxLength = 0;
				tableColumn21.AutoIncrement = false;
				tableColumn21.IsNullable = true;
				tableColumn21.IsPrimaryKey = false;
				tableColumn21.IsForeignKey = false;
				tableColumn21.IsReadOnly = false;
				tableColumn21.DefaultSetting = "";
				tableColumn21.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn21);
				TableSchema.TableColumn tableColumn22 = new TableSchema.TableColumn(table);
				tableColumn22.ColumnName = "noi_dung";
				tableColumn22.DataType = DbType.String;
				tableColumn22.MaxLength = 1000;
				tableColumn22.AutoIncrement = false;
				tableColumn22.IsNullable = true;
				tableColumn22.IsPrimaryKey = false;
				tableColumn22.IsForeignKey = false;
				tableColumn22.IsReadOnly = false;
				tableColumn22.DefaultSetting = "";
				tableColumn22.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn22);
				TableSchema.TableColumn tableColumn23 = new TableSchema.TableColumn(table);
				tableColumn23.ColumnName = "nguoi_tao";
				tableColumn23.DataType = DbType.String;
				tableColumn23.MaxLength = 50;
				tableColumn23.AutoIncrement = false;
				tableColumn23.IsNullable = false;
				tableColumn23.IsPrimaryKey = false;
				tableColumn23.IsForeignKey = false;
				tableColumn23.IsReadOnly = false;
				tableColumn23.DefaultSetting = "";
				tableColumn23.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn23);
				TableSchema.TableColumn tableColumn24 = new TableSchema.TableColumn(table);
				tableColumn24.ColumnName = "ngay_tao";
				tableColumn24.DataType = DbType.DateTime;
				tableColumn24.MaxLength = 0;
				tableColumn24.AutoIncrement = false;
				tableColumn24.IsNullable = false;
				tableColumn24.IsPrimaryKey = false;
				tableColumn24.IsForeignKey = false;
				tableColumn24.IsReadOnly = false;
				tableColumn24.DefaultSetting = "";
				tableColumn24.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn24);
				TableSchema.TableColumn tableColumn25 = new TableSchema.TableColumn(table);
				tableColumn25.ColumnName = "nguoi_sua";
				tableColumn25.DataType = DbType.String;
				tableColumn25.MaxLength = 50;
				tableColumn25.AutoIncrement = false;
				tableColumn25.IsNullable = true;
				tableColumn25.IsPrimaryKey = false;
				tableColumn25.IsForeignKey = false;
				tableColumn25.IsReadOnly = false;
				tableColumn25.DefaultSetting = "";
				tableColumn25.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn25);
				TableSchema.TableColumn tableColumn26 = new TableSchema.TableColumn(table);
				tableColumn26.ColumnName = "ngay_sua";
				tableColumn26.DataType = DbType.DateTime;
				tableColumn26.MaxLength = 0;
				tableColumn26.AutoIncrement = false;
				tableColumn26.IsNullable = true;
				tableColumn26.IsPrimaryKey = false;
				tableColumn26.IsForeignKey = false;
				tableColumn26.IsReadOnly = false;
				tableColumn26.DefaultSetting = "";
				tableColumn26.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn26);
				RecordBase<KcbPhieuthu>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("kcb_phieuthu", table);
			}
		}

		// Token: 0x17000E3D RID: 3645
		// (get) Token: 0x0600241B RID: 9243 RVA: 0x0008B0AC File Offset: 0x000892AC
		// (set) Token: 0x0600241C RID: 9244 RVA: 0x0008B0C9 File Offset: 0x000892C9
		[XmlAttribute("IdPhieuthu")]
		[Bindable(true)]
		public long IdPhieuthu
		{
			get
			{
				return base.GetColumnValue<long>(KcbPhieuthu.Columns.IdPhieuthu);
			}
			set
			{
				base.SetColumnValue(KcbPhieuthu.Columns.IdPhieuthu, value);
			}
		}

		// Token: 0x17000E3E RID: 3646
		// (get) Token: 0x0600241D RID: 9245 RVA: 0x0008B0E0 File Offset: 0x000892E0
		// (set) Token: 0x0600241E RID: 9246 RVA: 0x0008B0FD File Offset: 0x000892FD
		[XmlAttribute("MaPhieuthu")]
		[Bindable(true)]
		public string MaPhieuthu
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuthu.Columns.MaPhieuthu);
			}
			set
			{
				base.SetColumnValue(KcbPhieuthu.Columns.MaPhieuthu, value);
			}
		}

		// Token: 0x17000E3F RID: 3647
		// (get) Token: 0x0600241F RID: 9247 RVA: 0x0008B110 File Offset: 0x00089310
		// (set) Token: 0x06002420 RID: 9248 RVA: 0x0008B12D File Offset: 0x0008932D
		[XmlAttribute("IdThanhtoan")]
		[Bindable(true)]
		public long IdThanhtoan
		{
			get
			{
				return base.GetColumnValue<long>(KcbPhieuthu.Columns.IdThanhtoan);
			}
			set
			{
				base.SetColumnValue(KcbPhieuthu.Columns.IdThanhtoan, value);
			}
		}

		// Token: 0x17000E40 RID: 3648
		// (get) Token: 0x06002421 RID: 9249 RVA: 0x0008B144 File Offset: 0x00089344
		// (set) Token: 0x06002422 RID: 9250 RVA: 0x0008B161 File Offset: 0x00089361
		[Bindable(true)]
		[XmlAttribute("IdBenhnhan")]
		public long? IdBenhnhan
		{
			get
			{
				return base.GetColumnValue<long?>(KcbPhieuthu.Columns.IdBenhnhan);
			}
			set
			{
				base.SetColumnValue(KcbPhieuthu.Columns.IdBenhnhan, value);
			}
		}

		// Token: 0x17000E41 RID: 3649
		// (get) Token: 0x06002423 RID: 9251 RVA: 0x0008B178 File Offset: 0x00089378
		// (set) Token: 0x06002424 RID: 9252 RVA: 0x0008B195 File Offset: 0x00089395
		[XmlAttribute("MaLuotkham")]
		[Bindable(true)]
		public string MaLuotkham
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuthu.Columns.MaLuotkham);
			}
			set
			{
				base.SetColumnValue(KcbPhieuthu.Columns.MaLuotkham, value);
			}
		}

		// Token: 0x17000E42 RID: 3650
		// (get) Token: 0x06002425 RID: 9253 RVA: 0x0008B1A8 File Offset: 0x000893A8
		// (set) Token: 0x06002426 RID: 9254 RVA: 0x0008B1C5 File Offset: 0x000893C5
		[Bindable(true)]
		[XmlAttribute("NgayThuchien")]
		public DateTime NgayThuchien
		{
			get
			{
				return base.GetColumnValue<DateTime>(KcbPhieuthu.Columns.NgayThuchien);
			}
			set
			{
				base.SetColumnValue(KcbPhieuthu.Columns.NgayThuchien, value);
			}
		}

		// Token: 0x17000E43 RID: 3651
		// (get) Token: 0x06002427 RID: 9255 RVA: 0x0008B1DC File Offset: 0x000893DC
		// (set) Token: 0x06002428 RID: 9256 RVA: 0x0008B1F9 File Offset: 0x000893F9
		[XmlAttribute("NguoiNop")]
		[Bindable(true)]
		public string NguoiNop
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuthu.Columns.NguoiNop);
			}
			set
			{
				base.SetColumnValue(KcbPhieuthu.Columns.NguoiNop, value);
			}
		}

		// Token: 0x17000E44 RID: 3652
		// (get) Token: 0x06002429 RID: 9257 RVA: 0x0008B20C File Offset: 0x0008940C
		// (set) Token: 0x0600242A RID: 9258 RVA: 0x0008B229 File Offset: 0x00089429
		[XmlAttribute("LydoNop")]
		[Bindable(true)]
		public string LydoNop
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuthu.Columns.LydoNop);
			}
			set
			{
				base.SetColumnValue(KcbPhieuthu.Columns.LydoNop, value);
			}
		}

		// Token: 0x17000E45 RID: 3653
		// (get) Token: 0x0600242B RID: 9259 RVA: 0x0008B23C File Offset: 0x0008943C
		// (set) Token: 0x0600242C RID: 9260 RVA: 0x0008B259 File Offset: 0x00089459
		[Bindable(true)]
		[XmlAttribute("SoTien")]
		public decimal SoTien
		{
			get
			{
				return base.GetColumnValue<decimal>(KcbPhieuthu.Columns.SoTien);
			}
			set
			{
				base.SetColumnValue(KcbPhieuthu.Columns.SoTien, value);
			}
		}

		// Token: 0x17000E46 RID: 3654
		// (get) Token: 0x0600242D RID: 9261 RVA: 0x0008B270 File Offset: 0x00089470
		// (set) Token: 0x0600242E RID: 9262 RVA: 0x0008B28D File Offset: 0x0008948D
		[XmlAttribute("SotienGoc")]
		[Bindable(true)]
		public decimal? SotienGoc
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbPhieuthu.Columns.SotienGoc);
			}
			set
			{
				base.SetColumnValue(KcbPhieuthu.Columns.SotienGoc, value);
			}
		}

		// Token: 0x17000E47 RID: 3655
		// (get) Token: 0x0600242F RID: 9263 RVA: 0x0008B2A4 File Offset: 0x000894A4
		// (set) Token: 0x06002430 RID: 9264 RVA: 0x0008B2C1 File Offset: 0x000894C1
		[Bindable(true)]
		[XmlAttribute("MaLydoChietkhau")]
		public string MaLydoChietkhau
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuthu.Columns.MaLydoChietkhau);
			}
			set
			{
				base.SetColumnValue(KcbPhieuthu.Columns.MaLydoChietkhau, value);
			}
		}

		// Token: 0x17000E48 RID: 3656
		// (get) Token: 0x06002431 RID: 9265 RVA: 0x0008B2D4 File Offset: 0x000894D4
		// (set) Token: 0x06002432 RID: 9266 RVA: 0x0008B2F1 File Offset: 0x000894F1
		[Bindable(true)]
		[XmlAttribute("TienChietkhauchitiet")]
		public decimal? TienChietkhauchitiet
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbPhieuthu.Columns.TienChietkhauchitiet);
			}
			set
			{
				base.SetColumnValue(KcbPhieuthu.Columns.TienChietkhauchitiet, value);
			}
		}

		// Token: 0x17000E49 RID: 3657
		// (get) Token: 0x06002433 RID: 9267 RVA: 0x0008B308 File Offset: 0x00089508
		// (set) Token: 0x06002434 RID: 9268 RVA: 0x0008B325 File Offset: 0x00089525
		[Bindable(true)]
		[XmlAttribute("TienChietkhau")]
		public decimal? TienChietkhau
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbPhieuthu.Columns.TienChietkhau);
			}
			set
			{
				base.SetColumnValue(KcbPhieuthu.Columns.TienChietkhau, value);
			}
		}

		// Token: 0x17000E4A RID: 3658
		// (get) Token: 0x06002435 RID: 9269 RVA: 0x0008B33C File Offset: 0x0008953C
		// (set) Token: 0x06002436 RID: 9270 RVA: 0x0008B359 File Offset: 0x00089559
		[XmlAttribute("TienChietkhauhoadon")]
		[Bindable(true)]
		public decimal? TienChietkhauhoadon
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbPhieuthu.Columns.TienChietkhauhoadon);
			}
			set
			{
				base.SetColumnValue(KcbPhieuthu.Columns.TienChietkhauhoadon, value);
			}
		}

		// Token: 0x17000E4B RID: 3659
		// (get) Token: 0x06002437 RID: 9271 RVA: 0x0008B370 File Offset: 0x00089570
		// (set) Token: 0x06002438 RID: 9272 RVA: 0x0008B38D File Offset: 0x0008958D
		[XmlAttribute("SoluongChungtugoc")]
		[Bindable(true)]
		public short? SoluongChungtugoc
		{
			get
			{
				return base.GetColumnValue<short?>(KcbPhieuthu.Columns.SoluongChungtugoc);
			}
			set
			{
				base.SetColumnValue(KcbPhieuthu.Columns.SoluongChungtugoc, value);
			}
		}

		// Token: 0x17000E4C RID: 3660
		// (get) Token: 0x06002439 RID: 9273 RVA: 0x0008B3A4 File Offset: 0x000895A4
		// (set) Token: 0x0600243A RID: 9274 RVA: 0x0008B3C1 File Offset: 0x000895C1
		[XmlAttribute("TaikhoanNo")]
		[Bindable(true)]
		public string TaikhoanNo
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuthu.Columns.TaikhoanNo);
			}
			set
			{
				base.SetColumnValue(KcbPhieuthu.Columns.TaikhoanNo, value);
			}
		}

		// Token: 0x17000E4D RID: 3661
		// (get) Token: 0x0600243B RID: 9275 RVA: 0x0008B3D4 File Offset: 0x000895D4
		// (set) Token: 0x0600243C RID: 9276 RVA: 0x0008B3F1 File Offset: 0x000895F1
		[Bindable(true)]
		[XmlAttribute("TaikhoanCo")]
		public string TaikhoanCo
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuthu.Columns.TaikhoanCo);
			}
			set
			{
				base.SetColumnValue(KcbPhieuthu.Columns.TaikhoanCo, value);
			}
		}

		// Token: 0x17000E4E RID: 3662
		// (get) Token: 0x0600243D RID: 9277 RVA: 0x0008B404 File Offset: 0x00089604
		// (set) Token: 0x0600243E RID: 9278 RVA: 0x0008B421 File Offset: 0x00089621
		[XmlAttribute("LoaiPhieuthu")]
		[Bindable(true)]
		public byte? LoaiPhieuthu
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbPhieuthu.Columns.LoaiPhieuthu);
			}
			set
			{
				base.SetColumnValue(KcbPhieuthu.Columns.LoaiPhieuthu, value);
			}
		}

		// Token: 0x17000E4F RID: 3663
		// (get) Token: 0x0600243F RID: 9279 RVA: 0x0008B438 File Offset: 0x00089638
		// (set) Token: 0x06002440 RID: 9280 RVA: 0x0008B455 File Offset: 0x00089655
		[XmlAttribute("IdNhanvien")]
		[Bindable(true)]
		public short? IdNhanvien
		{
			get
			{
				return base.GetColumnValue<short?>(KcbPhieuthu.Columns.IdNhanvien);
			}
			set
			{
				base.SetColumnValue(KcbPhieuthu.Columns.IdNhanvien, value);
			}
		}

		// Token: 0x17000E50 RID: 3664
		// (get) Token: 0x06002441 RID: 9281 RVA: 0x0008B46C File Offset: 0x0008966C
		// (set) Token: 0x06002442 RID: 9282 RVA: 0x0008B489 File Offset: 0x00089689
		[Bindable(true)]
		[XmlAttribute("IdKhoaThuchien")]
		public short? IdKhoaThuchien
		{
			get
			{
				return base.GetColumnValue<short?>(KcbPhieuthu.Columns.IdKhoaThuchien);
			}
			set
			{
				base.SetColumnValue(KcbPhieuthu.Columns.IdKhoaThuchien, value);
			}
		}

		// Token: 0x17000E51 RID: 3665
		// (get) Token: 0x06002443 RID: 9283 RVA: 0x0008B4A0 File Offset: 0x000896A0
		// (set) Token: 0x06002444 RID: 9284 RVA: 0x0008B4BD File Offset: 0x000896BD
		[Bindable(true)]
		[XmlAttribute("NoiTru")]
		public byte? NoiTru
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbPhieuthu.Columns.NoiTru);
			}
			set
			{
				base.SetColumnValue(KcbPhieuthu.Columns.NoiTru, value);
			}
		}

		// Token: 0x17000E52 RID: 3666
		// (get) Token: 0x06002445 RID: 9285 RVA: 0x0008B4D4 File Offset: 0x000896D4
		// (set) Token: 0x06002446 RID: 9286 RVA: 0x0008B4F1 File Offset: 0x000896F1
		[XmlAttribute("NoiDung")]
		[Bindable(true)]
		public string NoiDung
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuthu.Columns.NoiDung);
			}
			set
			{
				base.SetColumnValue(KcbPhieuthu.Columns.NoiDung, value);
			}
		}

		// Token: 0x17000E53 RID: 3667
		// (get) Token: 0x06002447 RID: 9287 RVA: 0x0008B504 File Offset: 0x00089704
		// (set) Token: 0x06002448 RID: 9288 RVA: 0x0008B521 File Offset: 0x00089721
		[Bindable(true)]
		[XmlAttribute("NguoiTao")]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuthu.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(KcbPhieuthu.Columns.NguoiTao, value);
			}
		}

		// Token: 0x17000E54 RID: 3668
		// (get) Token: 0x06002449 RID: 9289 RVA: 0x0008B534 File Offset: 0x00089734
		// (set) Token: 0x0600244A RID: 9290 RVA: 0x0008B551 File Offset: 0x00089751
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
		public DateTime NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime>(KcbPhieuthu.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(KcbPhieuthu.Columns.NgayTao, value);
			}
		}

		// Token: 0x17000E55 RID: 3669
		// (get) Token: 0x0600244B RID: 9291 RVA: 0x0008B568 File Offset: 0x00089768
		// (set) Token: 0x0600244C RID: 9292 RVA: 0x0008B585 File Offset: 0x00089785
		[Bindable(true)]
		[XmlAttribute("NguoiSua")]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuthu.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(KcbPhieuthu.Columns.NguoiSua, value);
			}
		}

		// Token: 0x17000E56 RID: 3670
		// (get) Token: 0x0600244D RID: 9293 RVA: 0x0008B598 File Offset: 0x00089798
		// (set) Token: 0x0600244E RID: 9294 RVA: 0x0008B5B5 File Offset: 0x000897B5
		[Bindable(true)]
		[XmlAttribute("NgaySua")]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbPhieuthu.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(KcbPhieuthu.Columns.NgaySua, value);
			}
		}

		// Token: 0x0600244F RID: 9295 RVA: 0x0008B5CC File Offset: 0x000897CC
		public static void Insert(string varMaPhieuthu, long varIdThanhtoan, long? varIdBenhnhan, string varMaLuotkham, DateTime varNgayThuchien, string varNguoiNop, string varLydoNop, decimal varSoTien, decimal? varSotienGoc, string varMaLydoChietkhau, decimal? varTienChietkhauchitiet, decimal? varTienChietkhau, decimal? varTienChietkhauhoadon, short? varSoluongChungtugoc, string varTaikhoanNo, string varTaikhoanCo, byte? varLoaiPhieuthu, short? varIdNhanvien, short? varIdKhoaThuchien, byte? varNoiTru, string varNoiDung, string varNguoiTao, DateTime varNgayTao, string varNguoiSua, DateTime? varNgaySua)
		{
			KcbPhieuthu kcbPhieuthu = new KcbPhieuthu();
			kcbPhieuthu.MaPhieuthu = varMaPhieuthu;
			kcbPhieuthu.IdThanhtoan = varIdThanhtoan;
			kcbPhieuthu.IdBenhnhan = varIdBenhnhan;
			kcbPhieuthu.MaLuotkham = varMaLuotkham;
			kcbPhieuthu.NgayThuchien = varNgayThuchien;
			kcbPhieuthu.NguoiNop = varNguoiNop;
			kcbPhieuthu.LydoNop = varLydoNop;
			kcbPhieuthu.SoTien = varSoTien;
			kcbPhieuthu.SotienGoc = varSotienGoc;
			kcbPhieuthu.MaLydoChietkhau = varMaLydoChietkhau;
			kcbPhieuthu.TienChietkhauchitiet = varTienChietkhauchitiet;
			kcbPhieuthu.TienChietkhau = varTienChietkhau;
			kcbPhieuthu.TienChietkhauhoadon = varTienChietkhauhoadon;
			kcbPhieuthu.SoluongChungtugoc = varSoluongChungtugoc;
			kcbPhieuthu.TaikhoanNo = varTaikhoanNo;
			kcbPhieuthu.TaikhoanCo = varTaikhoanCo;
			kcbPhieuthu.LoaiPhieuthu = varLoaiPhieuthu;
			kcbPhieuthu.IdNhanvien = varIdNhanvien;
			kcbPhieuthu.IdKhoaThuchien = varIdKhoaThuchien;
			kcbPhieuthu.NoiTru = varNoiTru;
			kcbPhieuthu.NoiDung = varNoiDung;
			kcbPhieuthu.NguoiTao = varNguoiTao;
			kcbPhieuthu.NgayTao = varNgayTao;
			kcbPhieuthu.NguoiSua = varNguoiSua;
			kcbPhieuthu.NgaySua = varNgaySua;
			if (HttpContext.Current != null)
			{
				kcbPhieuthu.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbPhieuthu.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06002450 RID: 9296 RVA: 0x0008B6FC File Offset: 0x000898FC
		public static void Update(long varIdPhieuthu, string varMaPhieuthu, long varIdThanhtoan, long? varIdBenhnhan, string varMaLuotkham, DateTime varNgayThuchien, string varNguoiNop, string varLydoNop, decimal varSoTien, decimal? varSotienGoc, string varMaLydoChietkhau, decimal? varTienChietkhauchitiet, decimal? varTienChietkhau, decimal? varTienChietkhauhoadon, short? varSoluongChungtugoc, string varTaikhoanNo, string varTaikhoanCo, byte? varLoaiPhieuthu, short? varIdNhanvien, short? varIdKhoaThuchien, byte? varNoiTru, string varNoiDung, string varNguoiTao, DateTime varNgayTao, string varNguoiSua, DateTime? varNgaySua)
		{
			KcbPhieuthu kcbPhieuthu = new KcbPhieuthu();
			kcbPhieuthu.IdPhieuthu = varIdPhieuthu;
			kcbPhieuthu.MaPhieuthu = varMaPhieuthu;
			kcbPhieuthu.IdThanhtoan = varIdThanhtoan;
			kcbPhieuthu.IdBenhnhan = varIdBenhnhan;
			kcbPhieuthu.MaLuotkham = varMaLuotkham;
			kcbPhieuthu.NgayThuchien = varNgayThuchien;
			kcbPhieuthu.NguoiNop = varNguoiNop;
			kcbPhieuthu.LydoNop = varLydoNop;
			kcbPhieuthu.SoTien = varSoTien;
			kcbPhieuthu.SotienGoc = varSotienGoc;
			kcbPhieuthu.MaLydoChietkhau = varMaLydoChietkhau;
			kcbPhieuthu.TienChietkhauchitiet = varTienChietkhauchitiet;
			kcbPhieuthu.TienChietkhau = varTienChietkhau;
			kcbPhieuthu.TienChietkhauhoadon = varTienChietkhauhoadon;
			kcbPhieuthu.SoluongChungtugoc = varSoluongChungtugoc;
			kcbPhieuthu.TaikhoanNo = varTaikhoanNo;
			kcbPhieuthu.TaikhoanCo = varTaikhoanCo;
			kcbPhieuthu.LoaiPhieuthu = varLoaiPhieuthu;
			kcbPhieuthu.IdNhanvien = varIdNhanvien;
			kcbPhieuthu.IdKhoaThuchien = varIdKhoaThuchien;
			kcbPhieuthu.NoiTru = varNoiTru;
			kcbPhieuthu.NoiDung = varNoiDung;
			kcbPhieuthu.NguoiTao = varNguoiTao;
			kcbPhieuthu.NgayTao = varNgayTao;
			kcbPhieuthu.NguoiSua = varNguoiSua;
			kcbPhieuthu.NgaySua = varNgaySua;
			kcbPhieuthu.IsNew = false;
			if (HttpContext.Current != null)
			{
				kcbPhieuthu.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbPhieuthu.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000E57 RID: 3671
		// (get) Token: 0x06002451 RID: 9297 RVA: 0x0008B840 File Offset: 0x00089A40
		public static TableSchema.TableColumn IdPhieuthuColumn
		{
			get
			{
				return KcbPhieuthu.Schema.Columns[0];
			}
		}

		// Token: 0x17000E58 RID: 3672
		// (get) Token: 0x06002452 RID: 9298 RVA: 0x0008B864 File Offset: 0x00089A64
		public static TableSchema.TableColumn MaPhieuthuColumn
		{
			get
			{
				return KcbPhieuthu.Schema.Columns[1];
			}
		}

		// Token: 0x17000E59 RID: 3673
		// (get) Token: 0x06002453 RID: 9299 RVA: 0x0008B888 File Offset: 0x00089A88
		public static TableSchema.TableColumn IdThanhtoanColumn
		{
			get
			{
				return KcbPhieuthu.Schema.Columns[2];
			}
		}

		// Token: 0x17000E5A RID: 3674
		// (get) Token: 0x06002454 RID: 9300 RVA: 0x0008B8AC File Offset: 0x00089AAC
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return KcbPhieuthu.Schema.Columns[3];
			}
		}

		// Token: 0x17000E5B RID: 3675
		// (get) Token: 0x06002455 RID: 9301 RVA: 0x0008B8D0 File Offset: 0x00089AD0
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return KcbPhieuthu.Schema.Columns[4];
			}
		}

		// Token: 0x17000E5C RID: 3676
		// (get) Token: 0x06002456 RID: 9302 RVA: 0x0008B8F4 File Offset: 0x00089AF4
		public static TableSchema.TableColumn NgayThuchienColumn
		{
			get
			{
				return KcbPhieuthu.Schema.Columns[5];
			}
		}

		// Token: 0x17000E5D RID: 3677
		// (get) Token: 0x06002457 RID: 9303 RVA: 0x0008B918 File Offset: 0x00089B18
		public static TableSchema.TableColumn NguoiNopColumn
		{
			get
			{
				return KcbPhieuthu.Schema.Columns[6];
			}
		}

		// Token: 0x17000E5E RID: 3678
		// (get) Token: 0x06002458 RID: 9304 RVA: 0x0008B93C File Offset: 0x00089B3C
		public static TableSchema.TableColumn LydoNopColumn
		{
			get
			{
				return KcbPhieuthu.Schema.Columns[7];
			}
		}

		// Token: 0x17000E5F RID: 3679
		// (get) Token: 0x06002459 RID: 9305 RVA: 0x0008B960 File Offset: 0x00089B60
		public static TableSchema.TableColumn SoTienColumn
		{
			get
			{
				return KcbPhieuthu.Schema.Columns[8];
			}
		}

		// Token: 0x17000E60 RID: 3680
		// (get) Token: 0x0600245A RID: 9306 RVA: 0x0008B984 File Offset: 0x00089B84
		public static TableSchema.TableColumn SotienGocColumn
		{
			get
			{
				return KcbPhieuthu.Schema.Columns[9];
			}
		}

		// Token: 0x17000E61 RID: 3681
		// (get) Token: 0x0600245B RID: 9307 RVA: 0x0008B9A8 File Offset: 0x00089BA8
		public static TableSchema.TableColumn MaLydoChietkhauColumn
		{
			get
			{
				return KcbPhieuthu.Schema.Columns[10];
			}
		}

		// Token: 0x17000E62 RID: 3682
		// (get) Token: 0x0600245C RID: 9308 RVA: 0x0008B9CC File Offset: 0x00089BCC
		public static TableSchema.TableColumn TienChietkhauchitietColumn
		{
			get
			{
				return KcbPhieuthu.Schema.Columns[11];
			}
		}

		// Token: 0x17000E63 RID: 3683
		// (get) Token: 0x0600245D RID: 9309 RVA: 0x0008B9F0 File Offset: 0x00089BF0
		public static TableSchema.TableColumn TienChietkhauColumn
		{
			get
			{
				return KcbPhieuthu.Schema.Columns[12];
			}
		}

		// Token: 0x17000E64 RID: 3684
		// (get) Token: 0x0600245E RID: 9310 RVA: 0x0008BA14 File Offset: 0x00089C14
		public static TableSchema.TableColumn TienChietkhauhoadonColumn
		{
			get
			{
				return KcbPhieuthu.Schema.Columns[13];
			}
		}

		// Token: 0x17000E65 RID: 3685
		// (get) Token: 0x0600245F RID: 9311 RVA: 0x0008BA38 File Offset: 0x00089C38
		public static TableSchema.TableColumn SoluongChungtugocColumn
		{
			get
			{
				return KcbPhieuthu.Schema.Columns[14];
			}
		}

		// Token: 0x17000E66 RID: 3686
		// (get) Token: 0x06002460 RID: 9312 RVA: 0x0008BA5C File Offset: 0x00089C5C
		public static TableSchema.TableColumn TaikhoanNoColumn
		{
			get
			{
				return KcbPhieuthu.Schema.Columns[15];
			}
		}

		// Token: 0x17000E67 RID: 3687
		// (get) Token: 0x06002461 RID: 9313 RVA: 0x0008BA80 File Offset: 0x00089C80
		public static TableSchema.TableColumn TaikhoanCoColumn
		{
			get
			{
				return KcbPhieuthu.Schema.Columns[16];
			}
		}

		// Token: 0x17000E68 RID: 3688
		// (get) Token: 0x06002462 RID: 9314 RVA: 0x0008BAA4 File Offset: 0x00089CA4
		public static TableSchema.TableColumn LoaiPhieuthuColumn
		{
			get
			{
				return KcbPhieuthu.Schema.Columns[17];
			}
		}

		// Token: 0x17000E69 RID: 3689
		// (get) Token: 0x06002463 RID: 9315 RVA: 0x0008BAC8 File Offset: 0x00089CC8
		public static TableSchema.TableColumn IdNhanvienColumn
		{
			get
			{
				return KcbPhieuthu.Schema.Columns[18];
			}
		}

		// Token: 0x17000E6A RID: 3690
		// (get) Token: 0x06002464 RID: 9316 RVA: 0x0008BAEC File Offset: 0x00089CEC
		public static TableSchema.TableColumn IdKhoaThuchienColumn
		{
			get
			{
				return KcbPhieuthu.Schema.Columns[19];
			}
		}

		// Token: 0x17000E6B RID: 3691
		// (get) Token: 0x06002465 RID: 9317 RVA: 0x0008BB10 File Offset: 0x00089D10
		public static TableSchema.TableColumn NoiTruColumn
		{
			get
			{
				return KcbPhieuthu.Schema.Columns[20];
			}
		}

		// Token: 0x17000E6C RID: 3692
		// (get) Token: 0x06002466 RID: 9318 RVA: 0x0008BB34 File Offset: 0x00089D34
		public static TableSchema.TableColumn NoiDungColumn
		{
			get
			{
				return KcbPhieuthu.Schema.Columns[21];
			}
		}

		// Token: 0x17000E6D RID: 3693
		// (get) Token: 0x06002467 RID: 9319 RVA: 0x0008BB58 File Offset: 0x00089D58
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return KcbPhieuthu.Schema.Columns[22];
			}
		}

		// Token: 0x17000E6E RID: 3694
		// (get) Token: 0x06002468 RID: 9320 RVA: 0x0008BB7C File Offset: 0x00089D7C
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return KcbPhieuthu.Schema.Columns[23];
			}
		}

		// Token: 0x17000E6F RID: 3695
		// (get) Token: 0x06002469 RID: 9321 RVA: 0x0008BBA0 File Offset: 0x00089DA0
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return KcbPhieuthu.Schema.Columns[24];
			}
		}

		// Token: 0x17000E70 RID: 3696
		// (get) Token: 0x0600246A RID: 9322 RVA: 0x0008BBC4 File Offset: 0x00089DC4
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return KcbPhieuthu.Schema.Columns[25];
			}
		}

		// Token: 0x0600246B RID: 9323 RVA: 0x0008BBE8 File Offset: 0x00089DE8
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x0600246C RID: 9324 RVA: 0x0008BC00 File Offset: 0x00089E00
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x0600246D RID: 9325 RVA: 0x0008BC18 File Offset: 0x00089E18
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x0600246E RID: 9326 RVA: 0x0008BC20 File Offset: 0x00089E20
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600246F RID: 9327 RVA: 0x0008BC29 File Offset: 0x00089E29
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002470 RID: 9328 RVA: 0x0008BC32 File Offset: 0x00089E32
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002471 RID: 9329 RVA: 0x0008BC3C File Offset: 0x00089E3C
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06002472 RID: 9330 RVA: 0x0008BC54 File Offset: 0x00089E54
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06002473 RID: 9331 RVA: 0x0008BC6C File Offset: 0x00089E6C
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06002474 RID: 9332 RVA: 0x0008BC84 File Offset: 0x00089E84
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06002475 RID: 9333 RVA: 0x0008BC9C File Offset: 0x00089E9C
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06002476 RID: 9334 RVA: 0x0008BCB4 File Offset: 0x00089EB4
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06002477 RID: 9335 RVA: 0x0008BCCB File Offset: 0x00089ECB
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06002478 RID: 9336 RVA: 0x0008BCD3 File Offset: 0x00089ED3
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06002479 RID: 9337 RVA: 0x0008BCDB File Offset: 0x00089EDB
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x0600247A RID: 9338 RVA: 0x0008BCE4 File Offset: 0x00089EE4
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x0600247B RID: 9339 RVA: 0x0008BCFC File Offset: 0x00089EFC
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x0600247C RID: 9340 RVA: 0x0008BD14 File Offset: 0x00089F14
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x0600247D RID: 9341 RVA: 0x0008BD2C File Offset: 0x00089F2C
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x0600247E RID: 9342 RVA: 0x0008BD43 File Offset: 0x00089F43
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x0600247F RID: 9343 RVA: 0x0008BD50 File Offset: 0x00089F50
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06002480 RID: 9344 RVA: 0x0008BD68 File Offset: 0x00089F68
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06002481 RID: 9345 RVA: 0x0008BD80 File Offset: 0x00089F80
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06002482 RID: 9346 RVA: 0x0008BD98 File Offset: 0x00089F98
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06002483 RID: 9347 RVA: 0x0008BDB0 File Offset: 0x00089FB0
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06002484 RID: 9348 RVA: 0x0008BDC8 File Offset: 0x00089FC8
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06002485 RID: 9349 RVA: 0x0008BDD4 File Offset: 0x00089FD4
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06002486 RID: 9350 RVA: 0x0008BDEB File Offset: 0x00089FEB
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06002487 RID: 9351 RVA: 0x0008BDF4 File Offset: 0x00089FF4
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06002488 RID: 9352 RVA: 0x0008BE00 File Offset: 0x0008A000
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06002489 RID: 9353 RVA: 0x0008BE17 File Offset: 0x0008A017
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x0600248A RID: 9354 RVA: 0x0008BE1F File Offset: 0x0008A01F
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x0600248B RID: 9355 RVA: 0x0008BE27 File Offset: 0x0008A027
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x0600248C RID: 9356 RVA: 0x0008BE30 File Offset: 0x0008A030
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x0600248D RID: 9357 RVA: 0x0008BE47 File Offset: 0x0008A047
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x0600248E RID: 9358 RVA: 0x0008BE50 File Offset: 0x0008A050
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x0600248F RID: 9359 RVA: 0x0008BE67 File Offset: 0x0008A067
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06002490 RID: 9360 RVA: 0x0008BE70 File Offset: 0x0008A070
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06002491 RID: 9361 RVA: 0x0008BE88 File Offset: 0x0008A088
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06002492 RID: 9362 RVA: 0x0008BEA0 File Offset: 0x0008A0A0
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x0200010C RID: 268
		public struct Columns
		{
			// Token: 0x040007DB RID: 2011
			public static string IdPhieuthu = "id_phieuthu";

			// Token: 0x040007DC RID: 2012
			public static string MaPhieuthu = "ma_phieuthu";

			// Token: 0x040007DD RID: 2013
			public static string IdThanhtoan = "id_thanhtoan";

			// Token: 0x040007DE RID: 2014
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x040007DF RID: 2015
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x040007E0 RID: 2016
			public static string NgayThuchien = "ngay_thuchien";

			// Token: 0x040007E1 RID: 2017
			public static string NguoiNop = "nguoi_nop";

			// Token: 0x040007E2 RID: 2018
			public static string LydoNop = "lydo_nop";

			// Token: 0x040007E3 RID: 2019
			public static string SoTien = "so_tien";

			// Token: 0x040007E4 RID: 2020
			public static string SotienGoc = "sotien_goc";

			// Token: 0x040007E5 RID: 2021
			public static string MaLydoChietkhau = "ma_lydo_chietkhau";

			// Token: 0x040007E6 RID: 2022
			public static string TienChietkhauchitiet = "tien_chietkhauchitiet";

			// Token: 0x040007E7 RID: 2023
			public static string TienChietkhau = "tien_chietkhau";

			// Token: 0x040007E8 RID: 2024
			public static string TienChietkhauhoadon = "tien_chietkhauhoadon";

			// Token: 0x040007E9 RID: 2025
			public static string SoluongChungtugoc = "soluong_chungtugoc";

			// Token: 0x040007EA RID: 2026
			public static string TaikhoanNo = "taikhoan_no";

			// Token: 0x040007EB RID: 2027
			public static string TaikhoanCo = "taikhoan_co";

			// Token: 0x040007EC RID: 2028
			public static string LoaiPhieuthu = "loai_phieuthu";

			// Token: 0x040007ED RID: 2029
			public static string IdNhanvien = "id_nhanvien";

			// Token: 0x040007EE RID: 2030
			public static string IdKhoaThuchien = "id_khoa_thuchien";

			// Token: 0x040007EF RID: 2031
			public static string NoiTru = "noi_tru";

			// Token: 0x040007F0 RID: 2032
			public static string NoiDung = "noi_dung";

			// Token: 0x040007F1 RID: 2033
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x040007F2 RID: 2034
			public static string NgayTao = "ngay_tao";

			// Token: 0x040007F3 RID: 2035
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x040007F4 RID: 2036
			public static string NgaySua = "ngay_sua";
		}
	}
}
