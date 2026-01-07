using System;
using System.ComponentModel;
using System.Data;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200023B RID: 571
	[Serializable]
	public class VThuocPhieunhapxuat : ReadOnlyRecord<VThuocPhieunhapxuat>, IReadOnlyRecord
	{
		// Token: 0x06004516 RID: 17686 RVA: 0x00111326 File Offset: 0x0010F526
		protected static void SetSQLProps()
		{
			VThuocPhieunhapxuat.GetTableSchema();
		}

		// Token: 0x1700178C RID: 6028
		// (get) Token: 0x06004517 RID: 17687 RVA: 0x00111330 File Offset: 0x0010F530
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<VThuocPhieunhapxuat>.BaseSchema == null)
				{
					VThuocPhieunhapxuat.SetSQLProps();
				}
				return RecordBase<VThuocPhieunhapxuat>.BaseSchema;
			}
		}

		// Token: 0x06004518 RID: 17688 RVA: 0x00111360 File Offset: 0x0010F560
		private static void GetTableSchema()
		{
			if (!RecordBase<VThuocPhieunhapxuat>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("v_thuoc_phieunhapxuat", TableType.View, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_phieu";
				tableColumn.DataType = DbType.Int64;
				tableColumn.MaxLength = 0;
				tableColumn.AutoIncrement = false;
				tableColumn.IsNullable = false;
				tableColumn.IsPrimaryKey = false;
				tableColumn.IsForeignKey = false;
				tableColumn.IsReadOnly = false;
				table.Columns.Add(tableColumn);
				TableSchema.TableColumn tableColumn2 = new TableSchema.TableColumn(table);
				tableColumn2.ColumnName = "ma_phieu";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 50;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "so_hoadon";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 50;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "ngay_hoadon";
				tableColumn4.DataType = DbType.DateTime;
				tableColumn4.MaxLength = 0;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "id_khonhap";
				tableColumn5.DataType = DbType.Int16;
				tableColumn5.MaxLength = 0;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = true;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "VAT";
				tableColumn6.DataType = DbType.Decimal;
				tableColumn6.MaxLength = 0;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = true;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "MA_NHACUNGCAP";
				tableColumn7.DataType = DbType.String;
				tableColumn7.MaxLength = 20;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "mota_them";
				tableColumn8.DataType = DbType.String;
				tableColumn8.MaxLength = 255;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = true;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "NGUOI_GIAO";
				tableColumn9.DataType = DbType.String;
				tableColumn9.MaxLength = 100;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "id_nhanvien";
				tableColumn10.DataType = DbType.Int16;
				tableColumn10.MaxLength = 0;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "NGAY_TAO";
				tableColumn11.DataType = DbType.DateTime;
				tableColumn11.MaxLength = 0;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "NGUOI_TAO";
				tableColumn12.DataType = DbType.String;
				tableColumn12.MaxLength = 50;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = true;
				tableColumn12.IsPrimaryKey = false;
				tableColumn12.IsForeignKey = false;
				tableColumn12.IsReadOnly = false;
				table.Columns.Add(tableColumn12);
				TableSchema.TableColumn tableColumn13 = new TableSchema.TableColumn(table);
				tableColumn13.ColumnName = "NGUOI_SUA";
				tableColumn13.DataType = DbType.String;
				tableColumn13.MaxLength = 50;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = true;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "NGAY_SUA";
				tableColumn14.DataType = DbType.DateTime;
				tableColumn14.MaxLength = 0;
				tableColumn14.AutoIncrement = false;
				tableColumn14.IsNullable = true;
				tableColumn14.IsPrimaryKey = false;
				tableColumn14.IsForeignKey = false;
				tableColumn14.IsReadOnly = false;
				table.Columns.Add(tableColumn14);
				TableSchema.TableColumn tableColumn15 = new TableSchema.TableColumn(table);
				tableColumn15.ColumnName = "TRANG_THAI";
				tableColumn15.DataType = DbType.Byte;
				tableColumn15.MaxLength = 0;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = true;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				table.Columns.Add(tableColumn15);
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "ngay_xacnhan";
				tableColumn16.DataType = DbType.DateTime;
				tableColumn16.MaxLength = 0;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = true;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "nguoi_xacnhan";
				tableColumn17.DataType = DbType.String;
				tableColumn17.MaxLength = 50;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = true;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "id_nhanvien_xacnhan";
				tableColumn18.DataType = DbType.Int16;
				tableColumn18.MaxLength = 0;
				tableColumn18.AutoIncrement = false;
				tableColumn18.IsNullable = true;
				tableColumn18.IsPrimaryKey = false;
				tableColumn18.IsForeignKey = false;
				tableColumn18.IsReadOnly = false;
				table.Columns.Add(tableColumn18);
				TableSchema.TableColumn tableColumn19 = new TableSchema.TableColumn(table);
				tableColumn19.ColumnName = "loai_phieu";
				tableColumn19.DataType = DbType.Byte;
				tableColumn19.MaxLength = 0;
				tableColumn19.AutoIncrement = false;
				tableColumn19.IsNullable = true;
				tableColumn19.IsPrimaryKey = false;
				tableColumn19.IsForeignKey = false;
				tableColumn19.IsReadOnly = false;
				table.Columns.Add(tableColumn19);
				TableSchema.TableColumn tableColumn20 = new TableSchema.TableColumn(table);
				tableColumn20.ColumnName = "noi_tru";
				tableColumn20.DataType = DbType.Byte;
				tableColumn20.MaxLength = 0;
				tableColumn20.AutoIncrement = false;
				tableColumn20.IsNullable = true;
				tableColumn20.IsPrimaryKey = false;
				tableColumn20.IsForeignKey = false;
				tableColumn20.IsReadOnly = false;
				table.Columns.Add(tableColumn20);
				TableSchema.TableColumn tableColumn21 = new TableSchema.TableColumn(table);
				tableColumn21.ColumnName = "id_khoxuat";
				tableColumn21.DataType = DbType.Int16;
				tableColumn21.MaxLength = 0;
				tableColumn21.AutoIncrement = false;
				tableColumn21.IsNullable = true;
				tableColumn21.IsPrimaryKey = false;
				tableColumn21.IsForeignKey = false;
				tableColumn21.IsReadOnly = false;
				table.Columns.Add(tableColumn21);
				TableSchema.TableColumn tableColumn22 = new TableSchema.TableColumn(table);
				tableColumn22.ColumnName = "ten_loaiphieu";
				tableColumn22.DataType = DbType.String;
				tableColumn22.MaxLength = 50;
				tableColumn22.AutoIncrement = false;
				tableColumn22.IsNullable = true;
				tableColumn22.IsPrimaryKey = false;
				tableColumn22.IsForeignKey = false;
				tableColumn22.IsReadOnly = false;
				table.Columns.Add(tableColumn22);
				TableSchema.TableColumn tableColumn23 = new TableSchema.TableColumn(table);
				tableColumn23.ColumnName = "id_khoalinh";
				tableColumn23.DataType = DbType.Int16;
				tableColumn23.MaxLength = 0;
				tableColumn23.AutoIncrement = false;
				tableColumn23.IsNullable = true;
				tableColumn23.IsPrimaryKey = false;
				tableColumn23.IsForeignKey = false;
				tableColumn23.IsReadOnly = false;
				table.Columns.Add(tableColumn23);
				TableSchema.TableColumn tableColumn24 = new TableSchema.TableColumn(table);
				tableColumn24.ColumnName = "Ten_nhacungcap";
				tableColumn24.DataType = DbType.String;
				tableColumn24.MaxLength = 255;
				tableColumn24.AutoIncrement = false;
				tableColumn24.IsNullable = false;
				tableColumn24.IsPrimaryKey = false;
				tableColumn24.IsForeignKey = false;
				tableColumn24.IsReadOnly = false;
				table.Columns.Add(tableColumn24);
				TableSchema.TableColumn tableColumn25 = new TableSchema.TableColumn(table);
				tableColumn25.ColumnName = "TEN_KHOA";
				tableColumn25.DataType = DbType.String;
				tableColumn25.MaxLength = 100;
				tableColumn25.AutoIncrement = false;
				tableColumn25.IsNullable = true;
				tableColumn25.IsPrimaryKey = false;
				tableColumn25.IsForeignKey = false;
				tableColumn25.IsReadOnly = false;
				table.Columns.Add(tableColumn25);
				TableSchema.TableColumn tableColumn26 = new TableSchema.TableColumn(table);
				tableColumn26.ColumnName = "ten_nhanvien";
				tableColumn26.DataType = DbType.String;
				tableColumn26.MaxLength = 100;
				tableColumn26.AutoIncrement = false;
				tableColumn26.IsNullable = true;
				tableColumn26.IsPrimaryKey = false;
				tableColumn26.IsForeignKey = false;
				tableColumn26.IsReadOnly = false;
				table.Columns.Add(tableColumn26);
				TableSchema.TableColumn tableColumn27 = new TableSchema.TableColumn(table);
				tableColumn27.ColumnName = "ten_khonhap";
				tableColumn27.DataType = DbType.String;
				tableColumn27.MaxLength = 50;
				tableColumn27.AutoIncrement = false;
				tableColumn27.IsNullable = true;
				tableColumn27.IsPrimaryKey = false;
				tableColumn27.IsForeignKey = false;
				tableColumn27.IsReadOnly = false;
				table.Columns.Add(tableColumn27);
				TableSchema.TableColumn tableColumn28 = new TableSchema.TableColumn(table);
				tableColumn28.ColumnName = "ten_khoxuat";
				tableColumn28.DataType = DbType.String;
				tableColumn28.MaxLength = 50;
				tableColumn28.AutoIncrement = false;
				tableColumn28.IsNullable = true;
				tableColumn28.IsPrimaryKey = false;
				tableColumn28.IsForeignKey = false;
				tableColumn28.IsReadOnly = false;
				table.Columns.Add(tableColumn28);
				TableSchema.TableColumn tableColumn29 = new TableSchema.TableColumn(table);
				tableColumn29.ColumnName = "ten_nguoigiao";
				tableColumn29.DataType = DbType.String;
				tableColumn29.MaxLength = 255;
				tableColumn29.AutoIncrement = false;
				tableColumn29.IsNullable = true;
				tableColumn29.IsPrimaryKey = false;
				tableColumn29.IsForeignKey = false;
				tableColumn29.IsReadOnly = false;
				table.Columns.Add(tableColumn29);
				RecordBase<VThuocPhieunhapxuat>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("v_thuoc_phieunhapxuat", table);
			}
		}

		// Token: 0x06004519 RID: 17689 RVA: 0x00111EF8 File Offset: 0x001100F8
		public static Query CreateQuery()
		{
			return new Query(VThuocPhieunhapxuat.Schema);
		}

		// Token: 0x0600451A RID: 17690 RVA: 0x00111F14 File Offset: 0x00110114
		public VThuocPhieunhapxuat()
		{
			VThuocPhieunhapxuat.SetSQLProps();
			this.SetDefaults();
			base.MarkNew();
		}

		// Token: 0x0600451B RID: 17691 RVA: 0x00111F34 File Offset: 0x00110134
		public VThuocPhieunhapxuat(bool useDatabaseDefaults)
		{
			VThuocPhieunhapxuat.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x0600451C RID: 17692 RVA: 0x00111F68 File Offset: 0x00110168
		public VThuocPhieunhapxuat(object keyID)
		{
			VThuocPhieunhapxuat.SetSQLProps();
			base.LoadByKey(keyID);
		}

		// Token: 0x0600451D RID: 17693 RVA: 0x00111F81 File Offset: 0x00110181
		public VThuocPhieunhapxuat(string columnName, object columnValue)
		{
			VThuocPhieunhapxuat.SetSQLProps();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x1700178D RID: 6029
		// (get) Token: 0x0600451E RID: 17694 RVA: 0x00111F9C File Offset: 0x0011019C
		// (set) Token: 0x0600451F RID: 17695 RVA: 0x00111FB9 File Offset: 0x001101B9
		[XmlAttribute("IdPhieu")]
		[Bindable(true)]
		public long IdPhieu
		{
			get
			{
				return this.GetColumnValue<long>("id_phieu");
			}
			set
			{
				base.SetColumnValue("id_phieu", value);
			}
		}

		// Token: 0x1700178E RID: 6030
		// (get) Token: 0x06004520 RID: 17696 RVA: 0x00111FD0 File Offset: 0x001101D0
		// (set) Token: 0x06004521 RID: 17697 RVA: 0x00111FED File Offset: 0x001101ED
		[XmlAttribute("MaPhieu")]
		[Bindable(true)]
		public string MaPhieu
		{
			get
			{
				return this.GetColumnValue<string>("ma_phieu");
			}
			set
			{
				base.SetColumnValue("ma_phieu", value);
			}
		}

		// Token: 0x1700178F RID: 6031
		// (get) Token: 0x06004522 RID: 17698 RVA: 0x00112000 File Offset: 0x00110200
		// (set) Token: 0x06004523 RID: 17699 RVA: 0x0011201D File Offset: 0x0011021D
		[XmlAttribute("SoHoadon")]
		[Bindable(true)]
		public string SoHoadon
		{
			get
			{
				return this.GetColumnValue<string>("so_hoadon");
			}
			set
			{
				base.SetColumnValue("so_hoadon", value);
			}
		}

		// Token: 0x17001790 RID: 6032
		// (get) Token: 0x06004524 RID: 17700 RVA: 0x00112030 File Offset: 0x00110230
		// (set) Token: 0x06004525 RID: 17701 RVA: 0x0011204D File Offset: 0x0011024D
		[Bindable(true)]
		[XmlAttribute("NgayHoadon")]
		public DateTime NgayHoadon
		{
			get
			{
				return this.GetColumnValue<DateTime>("ngay_hoadon");
			}
			set
			{
				base.SetColumnValue("ngay_hoadon", value);
			}
		}

		// Token: 0x17001791 RID: 6033
		// (get) Token: 0x06004526 RID: 17702 RVA: 0x00112064 File Offset: 0x00110264
		// (set) Token: 0x06004527 RID: 17703 RVA: 0x00112081 File Offset: 0x00110281
		[Bindable(true)]
		[XmlAttribute("IdKhonhap")]
		public short? IdKhonhap
		{
			get
			{
				return this.GetColumnValue<short?>("id_khonhap");
			}
			set
			{
				base.SetColumnValue("id_khonhap", value);
			}
		}

		// Token: 0x17001792 RID: 6034
		// (get) Token: 0x06004528 RID: 17704 RVA: 0x00112098 File Offset: 0x00110298
		// (set) Token: 0x06004529 RID: 17705 RVA: 0x001120B5 File Offset: 0x001102B5
		[Bindable(true)]
		[XmlAttribute("Vat")]
		public decimal? Vat
		{
			get
			{
				return this.GetColumnValue<decimal?>("VAT");
			}
			set
			{
				base.SetColumnValue("VAT", value);
			}
		}

		// Token: 0x17001793 RID: 6035
		// (get) Token: 0x0600452A RID: 17706 RVA: 0x001120CC File Offset: 0x001102CC
		// (set) Token: 0x0600452B RID: 17707 RVA: 0x001120E9 File Offset: 0x001102E9
		[XmlAttribute("MaNhacungcap")]
		[Bindable(true)]
		public string MaNhacungcap
		{
			get
			{
				return this.GetColumnValue<string>("MA_NHACUNGCAP");
			}
			set
			{
				base.SetColumnValue("MA_NHACUNGCAP", value);
			}
		}

		// Token: 0x17001794 RID: 6036
		// (get) Token: 0x0600452C RID: 17708 RVA: 0x001120FC File Offset: 0x001102FC
		// (set) Token: 0x0600452D RID: 17709 RVA: 0x00112119 File Offset: 0x00110319
		[Bindable(true)]
		[XmlAttribute("MotaThem")]
		public string MotaThem
		{
			get
			{
				return this.GetColumnValue<string>("mota_them");
			}
			set
			{
				base.SetColumnValue("mota_them", value);
			}
		}

		// Token: 0x17001795 RID: 6037
		// (get) Token: 0x0600452E RID: 17710 RVA: 0x0011212C File Offset: 0x0011032C
		// (set) Token: 0x0600452F RID: 17711 RVA: 0x00112149 File Offset: 0x00110349
		[XmlAttribute("NguoiGiao")]
		[Bindable(true)]
		public string NguoiGiao
		{
			get
			{
				return this.GetColumnValue<string>("NGUOI_GIAO");
			}
			set
			{
				base.SetColumnValue("NGUOI_GIAO", value);
			}
		}

		// Token: 0x17001796 RID: 6038
		// (get) Token: 0x06004530 RID: 17712 RVA: 0x0011215C File Offset: 0x0011035C
		// (set) Token: 0x06004531 RID: 17713 RVA: 0x00112179 File Offset: 0x00110379
		[XmlAttribute("IdNhanvien")]
		[Bindable(true)]
		public short? IdNhanvien
		{
			get
			{
				return this.GetColumnValue<short?>("id_nhanvien");
			}
			set
			{
				base.SetColumnValue("id_nhanvien", value);
			}
		}

		// Token: 0x17001797 RID: 6039
		// (get) Token: 0x06004532 RID: 17714 RVA: 0x00112190 File Offset: 0x00110390
		// (set) Token: 0x06004533 RID: 17715 RVA: 0x001121AD File Offset: 0x001103AD
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
		public DateTime? NgayTao
		{
			get
			{
				return this.GetColumnValue<DateTime?>("NGAY_TAO");
			}
			set
			{
				base.SetColumnValue("NGAY_TAO", value);
			}
		}

		// Token: 0x17001798 RID: 6040
		// (get) Token: 0x06004534 RID: 17716 RVA: 0x001121C4 File Offset: 0x001103C4
		// (set) Token: 0x06004535 RID: 17717 RVA: 0x001121E1 File Offset: 0x001103E1
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
		public string NguoiTao
		{
			get
			{
				return this.GetColumnValue<string>("NGUOI_TAO");
			}
			set
			{
				base.SetColumnValue("NGUOI_TAO", value);
			}
		}

		// Token: 0x17001799 RID: 6041
		// (get) Token: 0x06004536 RID: 17718 RVA: 0x001121F4 File Offset: 0x001103F4
		// (set) Token: 0x06004537 RID: 17719 RVA: 0x00112211 File Offset: 0x00110411
		[Bindable(true)]
		[XmlAttribute("NguoiSua")]
		public string NguoiSua
		{
			get
			{
				return this.GetColumnValue<string>("NGUOI_SUA");
			}
			set
			{
				base.SetColumnValue("NGUOI_SUA", value);
			}
		}

		// Token: 0x1700179A RID: 6042
		// (get) Token: 0x06004538 RID: 17720 RVA: 0x00112224 File Offset: 0x00110424
		// (set) Token: 0x06004539 RID: 17721 RVA: 0x00112241 File Offset: 0x00110441
		[XmlAttribute("NgaySua")]
		[Bindable(true)]
		public DateTime? NgaySua
		{
			get
			{
				return this.GetColumnValue<DateTime?>("NGAY_SUA");
			}
			set
			{
				base.SetColumnValue("NGAY_SUA", value);
			}
		}

		// Token: 0x1700179B RID: 6043
		// (get) Token: 0x0600453A RID: 17722 RVA: 0x00112258 File Offset: 0x00110458
		// (set) Token: 0x0600453B RID: 17723 RVA: 0x00112275 File Offset: 0x00110475
		[Bindable(true)]
		[XmlAttribute("TrangThai")]
		public byte? TrangThai
		{
			get
			{
				return this.GetColumnValue<byte?>("TRANG_THAI");
			}
			set
			{
				base.SetColumnValue("TRANG_THAI", value);
			}
		}

		// Token: 0x1700179C RID: 6044
		// (get) Token: 0x0600453C RID: 17724 RVA: 0x0011228C File Offset: 0x0011048C
		// (set) Token: 0x0600453D RID: 17725 RVA: 0x001122A9 File Offset: 0x001104A9
		[XmlAttribute("NgayXacnhan")]
		[Bindable(true)]
		public DateTime? NgayXacnhan
		{
			get
			{
				return this.GetColumnValue<DateTime?>("ngay_xacnhan");
			}
			set
			{
				base.SetColumnValue("ngay_xacnhan", value);
			}
		}

		// Token: 0x1700179D RID: 6045
		// (get) Token: 0x0600453E RID: 17726 RVA: 0x001122C0 File Offset: 0x001104C0
		// (set) Token: 0x0600453F RID: 17727 RVA: 0x001122DD File Offset: 0x001104DD
		[XmlAttribute("NguoiXacnhan")]
		[Bindable(true)]
		public string NguoiXacnhan
		{
			get
			{
				return this.GetColumnValue<string>("nguoi_xacnhan");
			}
			set
			{
				base.SetColumnValue("nguoi_xacnhan", value);
			}
		}

		// Token: 0x1700179E RID: 6046
		// (get) Token: 0x06004540 RID: 17728 RVA: 0x001122F0 File Offset: 0x001104F0
		// (set) Token: 0x06004541 RID: 17729 RVA: 0x0011230D File Offset: 0x0011050D
		[XmlAttribute("IdNhanvienXacnhan")]
		[Bindable(true)]
		public short? IdNhanvienXacnhan
		{
			get
			{
				return this.GetColumnValue<short?>("id_nhanvien_xacnhan");
			}
			set
			{
				base.SetColumnValue("id_nhanvien_xacnhan", value);
			}
		}

		// Token: 0x1700179F RID: 6047
		// (get) Token: 0x06004542 RID: 17730 RVA: 0x00112324 File Offset: 0x00110524
		// (set) Token: 0x06004543 RID: 17731 RVA: 0x00112341 File Offset: 0x00110541
		[Bindable(true)]
		[XmlAttribute("LoaiPhieu")]
		public byte? LoaiPhieu
		{
			get
			{
				return this.GetColumnValue<byte?>("loai_phieu");
			}
			set
			{
				base.SetColumnValue("loai_phieu", value);
			}
		}

		// Token: 0x170017A0 RID: 6048
		// (get) Token: 0x06004544 RID: 17732 RVA: 0x00112358 File Offset: 0x00110558
		// (set) Token: 0x06004545 RID: 17733 RVA: 0x00112375 File Offset: 0x00110575
		[Bindable(true)]
		[XmlAttribute("NoiTru")]
		public byte? NoiTru
		{
			get
			{
				return this.GetColumnValue<byte?>("noi_tru");
			}
			set
			{
				base.SetColumnValue("noi_tru", value);
			}
		}

		// Token: 0x170017A1 RID: 6049
		// (get) Token: 0x06004546 RID: 17734 RVA: 0x0011238C File Offset: 0x0011058C
		// (set) Token: 0x06004547 RID: 17735 RVA: 0x001123A9 File Offset: 0x001105A9
		[XmlAttribute("IdKhoxuat")]
		[Bindable(true)]
		public short? IdKhoxuat
		{
			get
			{
				return this.GetColumnValue<short?>("id_khoxuat");
			}
			set
			{
				base.SetColumnValue("id_khoxuat", value);
			}
		}

		// Token: 0x170017A2 RID: 6050
		// (get) Token: 0x06004548 RID: 17736 RVA: 0x001123C0 File Offset: 0x001105C0
		// (set) Token: 0x06004549 RID: 17737 RVA: 0x001123DD File Offset: 0x001105DD
		[Bindable(true)]
		[XmlAttribute("TenLoaiphieu")]
		public string TenLoaiphieu
		{
			get
			{
				return this.GetColumnValue<string>("ten_loaiphieu");
			}
			set
			{
				base.SetColumnValue("ten_loaiphieu", value);
			}
		}

		// Token: 0x170017A3 RID: 6051
		// (get) Token: 0x0600454A RID: 17738 RVA: 0x001123F0 File Offset: 0x001105F0
		// (set) Token: 0x0600454B RID: 17739 RVA: 0x0011240D File Offset: 0x0011060D
		[XmlAttribute("IdKhoalinh")]
		[Bindable(true)]
		public short? IdKhoalinh
		{
			get
			{
				return this.GetColumnValue<short?>("id_khoalinh");
			}
			set
			{
				base.SetColumnValue("id_khoalinh", value);
			}
		}

		// Token: 0x170017A4 RID: 6052
		// (get) Token: 0x0600454C RID: 17740 RVA: 0x00112424 File Offset: 0x00110624
		// (set) Token: 0x0600454D RID: 17741 RVA: 0x00112441 File Offset: 0x00110641
		[XmlAttribute("TenNhacungcap")]
		[Bindable(true)]
		public string TenNhacungcap
		{
			get
			{
				return this.GetColumnValue<string>("Ten_nhacungcap");
			}
			set
			{
				base.SetColumnValue("Ten_nhacungcap", value);
			}
		}

		// Token: 0x170017A5 RID: 6053
		// (get) Token: 0x0600454E RID: 17742 RVA: 0x00112454 File Offset: 0x00110654
		// (set) Token: 0x0600454F RID: 17743 RVA: 0x00112471 File Offset: 0x00110671
		[XmlAttribute("TenKhoa")]
		[Bindable(true)]
		public string TenKhoa
		{
			get
			{
				return this.GetColumnValue<string>("TEN_KHOA");
			}
			set
			{
				base.SetColumnValue("TEN_KHOA", value);
			}
		}

		// Token: 0x170017A6 RID: 6054
		// (get) Token: 0x06004550 RID: 17744 RVA: 0x00112484 File Offset: 0x00110684
		// (set) Token: 0x06004551 RID: 17745 RVA: 0x001124A1 File Offset: 0x001106A1
		[Bindable(true)]
		[XmlAttribute("TenNhanvien")]
		public string TenNhanvien
		{
			get
			{
				return this.GetColumnValue<string>("ten_nhanvien");
			}
			set
			{
				base.SetColumnValue("ten_nhanvien", value);
			}
		}

		// Token: 0x170017A7 RID: 6055
		// (get) Token: 0x06004552 RID: 17746 RVA: 0x001124B4 File Offset: 0x001106B4
		// (set) Token: 0x06004553 RID: 17747 RVA: 0x001124D1 File Offset: 0x001106D1
		[XmlAttribute("TenKhonhap")]
		[Bindable(true)]
		public string TenKhonhap
		{
			get
			{
				return this.GetColumnValue<string>("ten_khonhap");
			}
			set
			{
				base.SetColumnValue("ten_khonhap", value);
			}
		}

		// Token: 0x170017A8 RID: 6056
		// (get) Token: 0x06004554 RID: 17748 RVA: 0x001124E4 File Offset: 0x001106E4
		// (set) Token: 0x06004555 RID: 17749 RVA: 0x00112501 File Offset: 0x00110701
		[XmlAttribute("TenKhoxuat")]
		[Bindable(true)]
		public string TenKhoxuat
		{
			get
			{
				return this.GetColumnValue<string>("ten_khoxuat");
			}
			set
			{
				base.SetColumnValue("ten_khoxuat", value);
			}
		}

		// Token: 0x170017A9 RID: 6057
		// (get) Token: 0x06004556 RID: 17750 RVA: 0x00112514 File Offset: 0x00110714
		// (set) Token: 0x06004557 RID: 17751 RVA: 0x00112531 File Offset: 0x00110731
		[XmlAttribute("TenNguoigiao")]
		[Bindable(true)]
		public string TenNguoigiao
		{
			get
			{
				return this.GetColumnValue<string>("ten_nguoigiao");
			}
			set
			{
				base.SetColumnValue("ten_nguoigiao", value);
			}
		}

		// Token: 0x06004558 RID: 17752 RVA: 0x00112544 File Offset: 0x00110744
		public new CT GetColumnValue<CT>(string columnName)
		{
			return base.GetColumnValue<CT>(columnName);
		}

		// Token: 0x06004559 RID: 17753 RVA: 0x00112560 File Offset: 0x00110760
		public object GetColumnValue(string columnName)
		{
			return base.GetColumnValue<object>(columnName);
		}

		// Token: 0x0200023C RID: 572
		public struct Columns
		{
			// Token: 0x04000E54 RID: 3668
			public static string IdPhieu = "id_phieu";

			// Token: 0x04000E55 RID: 3669
			public static string MaPhieu = "ma_phieu";

			// Token: 0x04000E56 RID: 3670
			public static string SoHoadon = "so_hoadon";

			// Token: 0x04000E57 RID: 3671
			public static string NgayHoadon = "ngay_hoadon";

			// Token: 0x04000E58 RID: 3672
			public static string IdKhonhap = "id_khonhap";

			// Token: 0x04000E59 RID: 3673
			public static string Vat = "VAT";

			// Token: 0x04000E5A RID: 3674
			public static string MaNhacungcap = "MA_NHACUNGCAP";

			// Token: 0x04000E5B RID: 3675
			public static string MotaThem = "mota_them";

			// Token: 0x04000E5C RID: 3676
			public static string NguoiGiao = "NGUOI_GIAO";

			// Token: 0x04000E5D RID: 3677
			public static string IdNhanvien = "id_nhanvien";

			// Token: 0x04000E5E RID: 3678
			public static string NgayTao = "NGAY_TAO";

			// Token: 0x04000E5F RID: 3679
			public static string NguoiTao = "NGUOI_TAO";

			// Token: 0x04000E60 RID: 3680
			public static string NguoiSua = "NGUOI_SUA";

			// Token: 0x04000E61 RID: 3681
			public static string NgaySua = "NGAY_SUA";

			// Token: 0x04000E62 RID: 3682
			public static string TrangThai = "TRANG_THAI";

			// Token: 0x04000E63 RID: 3683
			public static string NgayXacnhan = "ngay_xacnhan";

			// Token: 0x04000E64 RID: 3684
			public static string NguoiXacnhan = "nguoi_xacnhan";

			// Token: 0x04000E65 RID: 3685
			public static string IdNhanvienXacnhan = "id_nhanvien_xacnhan";

			// Token: 0x04000E66 RID: 3686
			public static string LoaiPhieu = "loai_phieu";

			// Token: 0x04000E67 RID: 3687
			public static string NoiTru = "noi_tru";

			// Token: 0x04000E68 RID: 3688
			public static string IdKhoxuat = "id_khoxuat";

			// Token: 0x04000E69 RID: 3689
			public static string TenLoaiphieu = "ten_loaiphieu";

			// Token: 0x04000E6A RID: 3690
			public static string IdKhoalinh = "id_khoalinh";

			// Token: 0x04000E6B RID: 3691
			public static string TenNhacungcap = "Ten_nhacungcap";

			// Token: 0x04000E6C RID: 3692
			public static string TenKhoa = "TEN_KHOA";

			// Token: 0x04000E6D RID: 3693
			public static string TenNhanvien = "ten_nhanvien";

			// Token: 0x04000E6E RID: 3694
			public static string TenKhonhap = "ten_khonhap";

			// Token: 0x04000E6F RID: 3695
			public static string TenKhoxuat = "ten_khoxuat";

			// Token: 0x04000E70 RID: 3696
			public static string TenNguoigiao = "ten_nguoigiao";
		}
	}
}
