using System;
using System.ComponentModel;
using System.Data;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020002D3 RID: 723
	[Serializable]
	public class VThuocPhieunhapxuat : ReadOnlyRecord<VThuocPhieunhapxuat>, IReadOnlyRecord
	{
		// Token: 0x06005AB0 RID: 23216 RVA: 0x0016D78A File Offset: 0x0016B98A
		protected static void SetSQLProps()
		{
			VThuocPhieunhapxuat.GetTableSchema();
		}

		// Token: 0x17001FAD RID: 8109
		// (get) Token: 0x06005AB1 RID: 23217 RVA: 0x0016D794 File Offset: 0x0016B994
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

		// Token: 0x06005AB2 RID: 23218 RVA: 0x0016D7C4 File Offset: 0x0016B9C4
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
				tableColumn24.ColumnName = "so_chungtu_kemtheo";
				tableColumn24.DataType = DbType.String;
				tableColumn24.MaxLength = 30;
				tableColumn24.AutoIncrement = false;
				tableColumn24.IsNullable = true;
				tableColumn24.IsPrimaryKey = false;
				tableColumn24.IsForeignKey = false;
				tableColumn24.IsReadOnly = false;
				table.Columns.Add(tableColumn24);
				TableSchema.TableColumn tableColumn25 = new TableSchema.TableColumn(table);
				tableColumn25.ColumnName = "Ten_nhacungcap";
				tableColumn25.DataType = DbType.String;
				tableColumn25.MaxLength = 255;
				tableColumn25.AutoIncrement = false;
				tableColumn25.IsNullable = false;
				tableColumn25.IsPrimaryKey = false;
				tableColumn25.IsForeignKey = false;
				tableColumn25.IsReadOnly = false;
				table.Columns.Add(tableColumn25);
				TableSchema.TableColumn tableColumn26 = new TableSchema.TableColumn(table);
				tableColumn26.ColumnName = "TEN_KHOA";
				tableColumn26.DataType = DbType.String;
				tableColumn26.MaxLength = 100;
				tableColumn26.AutoIncrement = false;
				tableColumn26.IsNullable = true;
				tableColumn26.IsPrimaryKey = false;
				tableColumn26.IsForeignKey = false;
				tableColumn26.IsReadOnly = false;
				table.Columns.Add(tableColumn26);
				TableSchema.TableColumn tableColumn27 = new TableSchema.TableColumn(table);
				tableColumn27.ColumnName = "ten_nhanvien";
				tableColumn27.DataType = DbType.String;
				tableColumn27.MaxLength = 100;
				tableColumn27.AutoIncrement = false;
				tableColumn27.IsNullable = true;
				tableColumn27.IsPrimaryKey = false;
				tableColumn27.IsForeignKey = false;
				tableColumn27.IsReadOnly = false;
				table.Columns.Add(tableColumn27);
				TableSchema.TableColumn tableColumn28 = new TableSchema.TableColumn(table);
				tableColumn28.ColumnName = "ten_khonhap";
				tableColumn28.DataType = DbType.String;
				tableColumn28.MaxLength = 50;
				tableColumn28.AutoIncrement = false;
				tableColumn28.IsNullable = true;
				tableColumn28.IsPrimaryKey = false;
				tableColumn28.IsForeignKey = false;
				tableColumn28.IsReadOnly = false;
				table.Columns.Add(tableColumn28);
				TableSchema.TableColumn tableColumn29 = new TableSchema.TableColumn(table);
				tableColumn29.ColumnName = "ten_khoxuat";
				tableColumn29.DataType = DbType.String;
				tableColumn29.MaxLength = 50;
				tableColumn29.AutoIncrement = false;
				tableColumn29.IsNullable = true;
				tableColumn29.IsPrimaryKey = false;
				tableColumn29.IsForeignKey = false;
				tableColumn29.IsReadOnly = false;
				table.Columns.Add(tableColumn29);
				TableSchema.TableColumn tableColumn30 = new TableSchema.TableColumn(table);
				tableColumn30.ColumnName = "ten_nguoigiao";
				tableColumn30.DataType = DbType.String;
				tableColumn30.MaxLength = 255;
				tableColumn30.AutoIncrement = false;
				tableColumn30.IsNullable = true;
				tableColumn30.IsPrimaryKey = false;
				tableColumn30.IsForeignKey = false;
				tableColumn30.IsReadOnly = false;
				table.Columns.Add(tableColumn30);
				RecordBase<VThuocPhieunhapxuat>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("v_thuoc_phieunhapxuat", table);
			}
		}

		// Token: 0x06005AB3 RID: 23219 RVA: 0x0016E3C0 File Offset: 0x0016C5C0
		public static Query CreateQuery()
		{
			return new Query(VThuocPhieunhapxuat.Schema);
		}

		// Token: 0x06005AB4 RID: 23220 RVA: 0x0016E3DC File Offset: 0x0016C5DC
		public VThuocPhieunhapxuat()
		{
			VThuocPhieunhapxuat.SetSQLProps();
			this.SetDefaults();
			base.MarkNew();
		}

		// Token: 0x06005AB5 RID: 23221 RVA: 0x0016E3FC File Offset: 0x0016C5FC
		public VThuocPhieunhapxuat(bool useDatabaseDefaults)
		{
			VThuocPhieunhapxuat.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06005AB6 RID: 23222 RVA: 0x0016E430 File Offset: 0x0016C630
		public VThuocPhieunhapxuat(object keyID)
		{
			VThuocPhieunhapxuat.SetSQLProps();
			base.LoadByKey(keyID);
		}

		// Token: 0x06005AB7 RID: 23223 RVA: 0x0016E449 File Offset: 0x0016C649
		public VThuocPhieunhapxuat(string columnName, object columnValue)
		{
			VThuocPhieunhapxuat.SetSQLProps();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x17001FAE RID: 8110
		// (get) Token: 0x06005AB8 RID: 23224 RVA: 0x0016E464 File Offset: 0x0016C664
		// (set) Token: 0x06005AB9 RID: 23225 RVA: 0x0016E481 File Offset: 0x0016C681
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

		// Token: 0x17001FAF RID: 8111
		// (get) Token: 0x06005ABA RID: 23226 RVA: 0x0016E498 File Offset: 0x0016C698
		// (set) Token: 0x06005ABB RID: 23227 RVA: 0x0016E4B5 File Offset: 0x0016C6B5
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

		// Token: 0x17001FB0 RID: 8112
		// (get) Token: 0x06005ABC RID: 23228 RVA: 0x0016E4C8 File Offset: 0x0016C6C8
		// (set) Token: 0x06005ABD RID: 23229 RVA: 0x0016E4E5 File Offset: 0x0016C6E5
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

		// Token: 0x17001FB1 RID: 8113
		// (get) Token: 0x06005ABE RID: 23230 RVA: 0x0016E4F8 File Offset: 0x0016C6F8
		// (set) Token: 0x06005ABF RID: 23231 RVA: 0x0016E515 File Offset: 0x0016C715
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

		// Token: 0x17001FB2 RID: 8114
		// (get) Token: 0x06005AC0 RID: 23232 RVA: 0x0016E52C File Offset: 0x0016C72C
		// (set) Token: 0x06005AC1 RID: 23233 RVA: 0x0016E549 File Offset: 0x0016C749
		[XmlAttribute("IdKhonhap")]
		[Bindable(true)]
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

		// Token: 0x17001FB3 RID: 8115
		// (get) Token: 0x06005AC2 RID: 23234 RVA: 0x0016E560 File Offset: 0x0016C760
		// (set) Token: 0x06005AC3 RID: 23235 RVA: 0x0016E57D File Offset: 0x0016C77D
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

		// Token: 0x17001FB4 RID: 8116
		// (get) Token: 0x06005AC4 RID: 23236 RVA: 0x0016E594 File Offset: 0x0016C794
		// (set) Token: 0x06005AC5 RID: 23237 RVA: 0x0016E5B1 File Offset: 0x0016C7B1
		[Bindable(true)]
		[XmlAttribute("MaNhacungcap")]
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

		// Token: 0x17001FB5 RID: 8117
		// (get) Token: 0x06005AC6 RID: 23238 RVA: 0x0016E5C4 File Offset: 0x0016C7C4
		// (set) Token: 0x06005AC7 RID: 23239 RVA: 0x0016E5E1 File Offset: 0x0016C7E1
		[XmlAttribute("MotaThem")]
		[Bindable(true)]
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

		// Token: 0x17001FB6 RID: 8118
		// (get) Token: 0x06005AC8 RID: 23240 RVA: 0x0016E5F4 File Offset: 0x0016C7F4
		// (set) Token: 0x06005AC9 RID: 23241 RVA: 0x0016E611 File Offset: 0x0016C811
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

		// Token: 0x17001FB7 RID: 8119
		// (get) Token: 0x06005ACA RID: 23242 RVA: 0x0016E624 File Offset: 0x0016C824
		// (set) Token: 0x06005ACB RID: 23243 RVA: 0x0016E641 File Offset: 0x0016C841
		[Bindable(true)]
		[XmlAttribute("IdNhanvien")]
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

		// Token: 0x17001FB8 RID: 8120
		// (get) Token: 0x06005ACC RID: 23244 RVA: 0x0016E658 File Offset: 0x0016C858
		// (set) Token: 0x06005ACD RID: 23245 RVA: 0x0016E675 File Offset: 0x0016C875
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

		// Token: 0x17001FB9 RID: 8121
		// (get) Token: 0x06005ACE RID: 23246 RVA: 0x0016E68C File Offset: 0x0016C88C
		// (set) Token: 0x06005ACF RID: 23247 RVA: 0x0016E6A9 File Offset: 0x0016C8A9
		[Bindable(true)]
		[XmlAttribute("NguoiTao")]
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

		// Token: 0x17001FBA RID: 8122
		// (get) Token: 0x06005AD0 RID: 23248 RVA: 0x0016E6BC File Offset: 0x0016C8BC
		// (set) Token: 0x06005AD1 RID: 23249 RVA: 0x0016E6D9 File Offset: 0x0016C8D9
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

		// Token: 0x17001FBB RID: 8123
		// (get) Token: 0x06005AD2 RID: 23250 RVA: 0x0016E6EC File Offset: 0x0016C8EC
		// (set) Token: 0x06005AD3 RID: 23251 RVA: 0x0016E709 File Offset: 0x0016C909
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

		// Token: 0x17001FBC RID: 8124
		// (get) Token: 0x06005AD4 RID: 23252 RVA: 0x0016E720 File Offset: 0x0016C920
		// (set) Token: 0x06005AD5 RID: 23253 RVA: 0x0016E73D File Offset: 0x0016C93D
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

		// Token: 0x17001FBD RID: 8125
		// (get) Token: 0x06005AD6 RID: 23254 RVA: 0x0016E754 File Offset: 0x0016C954
		// (set) Token: 0x06005AD7 RID: 23255 RVA: 0x0016E771 File Offset: 0x0016C971
		[Bindable(true)]
		[XmlAttribute("NgayXacnhan")]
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

		// Token: 0x17001FBE RID: 8126
		// (get) Token: 0x06005AD8 RID: 23256 RVA: 0x0016E788 File Offset: 0x0016C988
		// (set) Token: 0x06005AD9 RID: 23257 RVA: 0x0016E7A5 File Offset: 0x0016C9A5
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

		// Token: 0x17001FBF RID: 8127
		// (get) Token: 0x06005ADA RID: 23258 RVA: 0x0016E7B8 File Offset: 0x0016C9B8
		// (set) Token: 0x06005ADB RID: 23259 RVA: 0x0016E7D5 File Offset: 0x0016C9D5
		[Bindable(true)]
		[XmlAttribute("IdNhanvienXacnhan")]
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

		// Token: 0x17001FC0 RID: 8128
		// (get) Token: 0x06005ADC RID: 23260 RVA: 0x0016E7EC File Offset: 0x0016C9EC
		// (set) Token: 0x06005ADD RID: 23261 RVA: 0x0016E809 File Offset: 0x0016CA09
		[XmlAttribute("LoaiPhieu")]
		[Bindable(true)]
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

		// Token: 0x17001FC1 RID: 8129
		// (get) Token: 0x06005ADE RID: 23262 RVA: 0x0016E820 File Offset: 0x0016CA20
		// (set) Token: 0x06005ADF RID: 23263 RVA: 0x0016E83D File Offset: 0x0016CA3D
		[XmlAttribute("NoiTru")]
		[Bindable(true)]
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

		// Token: 0x17001FC2 RID: 8130
		// (get) Token: 0x06005AE0 RID: 23264 RVA: 0x0016E854 File Offset: 0x0016CA54
		// (set) Token: 0x06005AE1 RID: 23265 RVA: 0x0016E871 File Offset: 0x0016CA71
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

		// Token: 0x17001FC3 RID: 8131
		// (get) Token: 0x06005AE2 RID: 23266 RVA: 0x0016E888 File Offset: 0x0016CA88
		// (set) Token: 0x06005AE3 RID: 23267 RVA: 0x0016E8A5 File Offset: 0x0016CAA5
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

		// Token: 0x17001FC4 RID: 8132
		// (get) Token: 0x06005AE4 RID: 23268 RVA: 0x0016E8B8 File Offset: 0x0016CAB8
		// (set) Token: 0x06005AE5 RID: 23269 RVA: 0x0016E8D5 File Offset: 0x0016CAD5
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

		// Token: 0x17001FC5 RID: 8133
		// (get) Token: 0x06005AE6 RID: 23270 RVA: 0x0016E8EC File Offset: 0x0016CAEC
		// (set) Token: 0x06005AE7 RID: 23271 RVA: 0x0016E909 File Offset: 0x0016CB09
		[Bindable(true)]
		[XmlAttribute("SoChungtuKemtheo")]
		public string SoChungtuKemtheo
		{
			get
			{
				return this.GetColumnValue<string>("so_chungtu_kemtheo");
			}
			set
			{
				base.SetColumnValue("so_chungtu_kemtheo", value);
			}
		}

		// Token: 0x17001FC6 RID: 8134
		// (get) Token: 0x06005AE8 RID: 23272 RVA: 0x0016E91C File Offset: 0x0016CB1C
		// (set) Token: 0x06005AE9 RID: 23273 RVA: 0x0016E939 File Offset: 0x0016CB39
		[Bindable(true)]
		[XmlAttribute("TenNhacungcap")]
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

		// Token: 0x17001FC7 RID: 8135
		// (get) Token: 0x06005AEA RID: 23274 RVA: 0x0016E94C File Offset: 0x0016CB4C
		// (set) Token: 0x06005AEB RID: 23275 RVA: 0x0016E969 File Offset: 0x0016CB69
		[Bindable(true)]
		[XmlAttribute("TenKhoa")]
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

		// Token: 0x17001FC8 RID: 8136
		// (get) Token: 0x06005AEC RID: 23276 RVA: 0x0016E97C File Offset: 0x0016CB7C
		// (set) Token: 0x06005AED RID: 23277 RVA: 0x0016E999 File Offset: 0x0016CB99
		[XmlAttribute("TenNhanvien")]
		[Bindable(true)]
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

		// Token: 0x17001FC9 RID: 8137
		// (get) Token: 0x06005AEE RID: 23278 RVA: 0x0016E9AC File Offset: 0x0016CBAC
		// (set) Token: 0x06005AEF RID: 23279 RVA: 0x0016E9C9 File Offset: 0x0016CBC9
		[Bindable(true)]
		[XmlAttribute("TenKhonhap")]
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

		// Token: 0x17001FCA RID: 8138
		// (get) Token: 0x06005AF0 RID: 23280 RVA: 0x0016E9DC File Offset: 0x0016CBDC
		// (set) Token: 0x06005AF1 RID: 23281 RVA: 0x0016E9F9 File Offset: 0x0016CBF9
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

		// Token: 0x17001FCB RID: 8139
		// (get) Token: 0x06005AF2 RID: 23282 RVA: 0x0016EA0C File Offset: 0x0016CC0C
		// (set) Token: 0x06005AF3 RID: 23283 RVA: 0x0016EA29 File Offset: 0x0016CC29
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

		// Token: 0x06005AF4 RID: 23284 RVA: 0x0016EA3C File Offset: 0x0016CC3C
		public new CT GetColumnValue<CT>(string columnName)
		{
			return base.GetColumnValue<CT>(columnName);
		}

		// Token: 0x06005AF5 RID: 23285 RVA: 0x0016EA58 File Offset: 0x0016CC58
		public object GetColumnValue(string columnName)
		{
			return base.GetColumnValue<object>(columnName);
		}

		// Token: 0x020002D4 RID: 724
		public struct Columns
		{
			// Token: 0x040012B5 RID: 4789
			public static string IdPhieu = "id_phieu";

			// Token: 0x040012B6 RID: 4790
			public static string MaPhieu = "ma_phieu";

			// Token: 0x040012B7 RID: 4791
			public static string SoHoadon = "so_hoadon";

			// Token: 0x040012B8 RID: 4792
			public static string NgayHoadon = "ngay_hoadon";

			// Token: 0x040012B9 RID: 4793
			public static string IdKhonhap = "id_khonhap";

			// Token: 0x040012BA RID: 4794
			public static string Vat = "VAT";

			// Token: 0x040012BB RID: 4795
			public static string MaNhacungcap = "MA_NHACUNGCAP";

			// Token: 0x040012BC RID: 4796
			public static string MotaThem = "mota_them";

			// Token: 0x040012BD RID: 4797
			public static string NguoiGiao = "NGUOI_GIAO";

			// Token: 0x040012BE RID: 4798
			public static string IdNhanvien = "id_nhanvien";

			// Token: 0x040012BF RID: 4799
			public static string NgayTao = "NGAY_TAO";

			// Token: 0x040012C0 RID: 4800
			public static string NguoiTao = "NGUOI_TAO";

			// Token: 0x040012C1 RID: 4801
			public static string NguoiSua = "NGUOI_SUA";

			// Token: 0x040012C2 RID: 4802
			public static string NgaySua = "NGAY_SUA";

			// Token: 0x040012C3 RID: 4803
			public static string TrangThai = "TRANG_THAI";

			// Token: 0x040012C4 RID: 4804
			public static string NgayXacnhan = "ngay_xacnhan";

			// Token: 0x040012C5 RID: 4805
			public static string NguoiXacnhan = "nguoi_xacnhan";

			// Token: 0x040012C6 RID: 4806
			public static string IdNhanvienXacnhan = "id_nhanvien_xacnhan";

			// Token: 0x040012C7 RID: 4807
			public static string LoaiPhieu = "loai_phieu";

			// Token: 0x040012C8 RID: 4808
			public static string NoiTru = "noi_tru";

			// Token: 0x040012C9 RID: 4809
			public static string IdKhoxuat = "id_khoxuat";

			// Token: 0x040012CA RID: 4810
			public static string TenLoaiphieu = "ten_loaiphieu";

			// Token: 0x040012CB RID: 4811
			public static string IdKhoalinh = "id_khoalinh";

			// Token: 0x040012CC RID: 4812
			public static string SoChungtuKemtheo = "so_chungtu_kemtheo";

			// Token: 0x040012CD RID: 4813
			public static string TenNhacungcap = "Ten_nhacungcap";

			// Token: 0x040012CE RID: 4814
			public static string TenKhoa = "TEN_KHOA";

			// Token: 0x040012CF RID: 4815
			public static string TenNhanvien = "ten_nhanvien";

			// Token: 0x040012D0 RID: 4816
			public static string TenKhonhap = "ten_khonhap";

			// Token: 0x040012D1 RID: 4817
			public static string TenKhoxuat = "ten_khoxuat";

			// Token: 0x040012D2 RID: 4818
			public static string TenNguoigiao = "ten_nguoigiao";
		}
	}
}
