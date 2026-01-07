using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000260 RID: 608
	[Serializable]
	public class TPhieuCapphatNoitru : ActiveRecord<TPhieuCapphatNoitru>, IActiveRecord, IRecordBase
	{
		// Token: 0x06004AC5 RID: 19141 RVA: 0x0012B358 File Offset: 0x00129558
		public TPhieuCapphatNoitru()
		{
			TPhieuCapphatNoitru.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06004AC6 RID: 19142 RVA: 0x0012B377 File Offset: 0x00129577
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06004AC7 RID: 19143 RVA: 0x0012B384 File Offset: 0x00129584
		public TPhieuCapphatNoitru(bool useDatabaseDefaults)
		{
			TPhieuCapphatNoitru.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06004AC8 RID: 19144 RVA: 0x0012B3B6 File Offset: 0x001295B6
		public TPhieuCapphatNoitru(object keyID)
		{
			TPhieuCapphatNoitru.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06004AC9 RID: 19145 RVA: 0x0012B3D6 File Offset: 0x001295D6
		public TPhieuCapphatNoitru(string columnName, object columnValue)
		{
			TPhieuCapphatNoitru.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06004ACA RID: 19146 RVA: 0x0012B3F7 File Offset: 0x001295F7
		protected static void SetSQLProps()
		{
			TPhieuCapphatNoitru.GetTableSchema();
		}

		// Token: 0x06004ACB RID: 19147 RVA: 0x0012B400 File Offset: 0x00129600
		public static Query CreateQuery()
		{
			return new Query(TPhieuCapphatNoitru.Schema);
		}

		// Token: 0x17001936 RID: 6454
		// (get) Token: 0x06004ACC RID: 19148 RVA: 0x0012B41C File Offset: 0x0012961C
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<TPhieuCapphatNoitru>.BaseSchema == null)
				{
					TPhieuCapphatNoitru.SetSQLProps();
				}
				return RecordBase<TPhieuCapphatNoitru>.BaseSchema;
			}
		}

		// Token: 0x06004ACD RID: 19149 RVA: 0x0012B448 File Offset: 0x00129648
		private static void GetTableSchema()
		{
			if (!RecordBase<TPhieuCapphatNoitru>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("t_phieu_capphat_noitru", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_capphat";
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
				tableColumn2.ColumnName = "tu_ngay";
				tableColumn2.DataType = DbType.DateTime;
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
				tableColumn3.ColumnName = "den_ngay";
				tableColumn3.DataType = DbType.DateTime;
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
				tableColumn4.ColumnName = "id_khoa_linh";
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
				tableColumn5.ColumnName = "id_kho_xuat";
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
				tableColumn6.ColumnName = "id_nhanvien";
				tableColumn6.DataType = DbType.Int32;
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
				tableColumn7.ColumnName = "id_nhanviencapphat";
				tableColumn7.DataType = DbType.Int32;
				tableColumn7.MaxLength = 0;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "ngay_nhap";
				tableColumn8.DataType = DbType.DateTime;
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
				tableColumn9.ColumnName = "loai_phieu";
				tableColumn9.DataType = DbType.Byte;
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
				tableColumn10.ColumnName = "kieu_thuoc_vt";
				tableColumn10.DataType = DbType.String;
				tableColumn10.MaxLength = 5;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "so_phieu";
				tableColumn11.DataType = DbType.String;
				tableColumn11.MaxLength = 15;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "ngay_xacnhan";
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
				TableSchema.TableColumn tableColumn13 = new TableSchema.TableColumn(table);
				tableColumn13.ColumnName = "nguoi_xacnhan";
				tableColumn13.DataType = DbType.String;
				tableColumn13.MaxLength = 30;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = true;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				tableColumn13.DefaultSetting = "";
				tableColumn13.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "ngay_tao";
				tableColumn14.DataType = DbType.DateTime;
				tableColumn14.MaxLength = 0;
				tableColumn14.AutoIncrement = false;
				tableColumn14.IsNullable = false;
				tableColumn14.IsPrimaryKey = false;
				tableColumn14.IsForeignKey = false;
				tableColumn14.IsReadOnly = false;
				tableColumn14.DefaultSetting = "";
				tableColumn14.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn14);
				TableSchema.TableColumn tableColumn15 = new TableSchema.TableColumn(table);
				tableColumn15.ColumnName = "nguoi_tao";
				tableColumn15.DataType = DbType.String;
				tableColumn15.MaxLength = 30;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = false;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				tableColumn15.DefaultSetting = "";
				tableColumn15.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn15);
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "ngay_sua";
				tableColumn16.DataType = DbType.DateTime;
				tableColumn16.MaxLength = 0;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = true;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				tableColumn16.DefaultSetting = "";
				tableColumn16.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "nguoi_sua";
				tableColumn17.DataType = DbType.String;
				tableColumn17.MaxLength = 30;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = true;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				tableColumn17.DefaultSetting = "";
				tableColumn17.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "trang_thai";
				tableColumn18.DataType = DbType.Int16;
				tableColumn18.MaxLength = 0;
				tableColumn18.AutoIncrement = false;
				tableColumn18.IsNullable = false;
				tableColumn18.IsPrimaryKey = false;
				tableColumn18.IsForeignKey = false;
				tableColumn18.IsReadOnly = false;
				tableColumn18.DefaultSetting = "((0))";
				tableColumn18.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn18);
				TableSchema.TableColumn tableColumn19 = new TableSchema.TableColumn(table);
				tableColumn19.ColumnName = "mota_them";
				tableColumn19.DataType = DbType.String;
				tableColumn19.MaxLength = 255;
				tableColumn19.AutoIncrement = false;
				tableColumn19.IsNullable = true;
				tableColumn19.IsPrimaryKey = false;
				tableColumn19.IsForeignKey = false;
				tableColumn19.IsReadOnly = false;
				tableColumn19.DefaultSetting = "";
				tableColumn19.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn19);
				TableSchema.TableColumn tableColumn20 = new TableSchema.TableColumn(table);
				tableColumn20.ColumnName = "id_chot";
				tableColumn20.DataType = DbType.Int32;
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
				tableColumn21.ColumnName = "ngay_chot";
				tableColumn21.DataType = DbType.DateTime;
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
				tableColumn22.ColumnName = "nguoi_chot";
				tableColumn22.DataType = DbType.Int32;
				tableColumn22.MaxLength = 0;
				tableColumn22.AutoIncrement = false;
				tableColumn22.IsNullable = true;
				tableColumn22.IsPrimaryKey = false;
				tableColumn22.IsForeignKey = false;
				tableColumn22.IsReadOnly = false;
				tableColumn22.DefaultSetting = "";
				tableColumn22.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn22);
				TableSchema.TableColumn tableColumn23 = new TableSchema.TableColumn(table);
				tableColumn23.ColumnName = "trangthai_chot";
				tableColumn23.DataType = DbType.Byte;
				tableColumn23.MaxLength = 0;
				tableColumn23.AutoIncrement = false;
				tableColumn23.IsNullable = true;
				tableColumn23.IsPrimaryKey = false;
				tableColumn23.IsForeignKey = false;
				tableColumn23.IsReadOnly = false;
				tableColumn23.DefaultSetting = "";
				tableColumn23.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn23);
				TableSchema.TableColumn tableColumn24 = new TableSchema.TableColumn(table);
				tableColumn24.ColumnName = "nguoi_huychot";
				tableColumn24.DataType = DbType.Int32;
				tableColumn24.MaxLength = 0;
				tableColumn24.AutoIncrement = false;
				tableColumn24.IsNullable = true;
				tableColumn24.IsPrimaryKey = false;
				tableColumn24.IsForeignKey = false;
				tableColumn24.IsReadOnly = false;
				tableColumn24.DefaultSetting = "";
				tableColumn24.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn24);
				TableSchema.TableColumn tableColumn25 = new TableSchema.TableColumn(table);
				tableColumn25.ColumnName = "ngay_huychot";
				tableColumn25.DataType = DbType.DateTime;
				tableColumn25.MaxLength = 0;
				tableColumn25.AutoIncrement = false;
				tableColumn25.IsNullable = true;
				tableColumn25.IsPrimaryKey = false;
				tableColumn25.IsForeignKey = false;
				tableColumn25.IsReadOnly = false;
				tableColumn25.DefaultSetting = "";
				tableColumn25.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn25);
				TableSchema.TableColumn tableColumn26 = new TableSchema.TableColumn(table);
				tableColumn26.ColumnName = "lydo_huychot";
				tableColumn26.DataType = DbType.String;
				tableColumn26.MaxLength = 255;
				tableColumn26.AutoIncrement = false;
				tableColumn26.IsNullable = true;
				tableColumn26.IsPrimaryKey = false;
				tableColumn26.IsForeignKey = false;
				tableColumn26.IsReadOnly = false;
				tableColumn26.DefaultSetting = "";
				tableColumn26.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn26);
				RecordBase<TPhieuCapphatNoitru>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("t_phieu_capphat_noitru", table);
			}
		}

		// Token: 0x17001937 RID: 6455
		// (get) Token: 0x06004ACE RID: 19150 RVA: 0x0012C148 File Offset: 0x0012A348
		// (set) Token: 0x06004ACF RID: 19151 RVA: 0x0012C165 File Offset: 0x0012A365
		[XmlAttribute("IdCapphat")]
		[Bindable(true)]
		public int IdCapphat
		{
			get
			{
				return base.GetColumnValue<int>(TPhieuCapphatNoitru.Columns.IdCapphat);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatNoitru.Columns.IdCapphat, value);
			}
		}

		// Token: 0x17001938 RID: 6456
		// (get) Token: 0x06004AD0 RID: 19152 RVA: 0x0012C17C File Offset: 0x0012A37C
		// (set) Token: 0x06004AD1 RID: 19153 RVA: 0x0012C199 File Offset: 0x0012A399
		[XmlAttribute("TuNgay")]
		[Bindable(true)]
		public DateTime TuNgay
		{
			get
			{
				return base.GetColumnValue<DateTime>(TPhieuCapphatNoitru.Columns.TuNgay);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatNoitru.Columns.TuNgay, value);
			}
		}

		// Token: 0x17001939 RID: 6457
		// (get) Token: 0x06004AD2 RID: 19154 RVA: 0x0012C1B0 File Offset: 0x0012A3B0
		// (set) Token: 0x06004AD3 RID: 19155 RVA: 0x0012C1CD File Offset: 0x0012A3CD
		[XmlAttribute("DenNgay")]
		[Bindable(true)]
		public DateTime DenNgay
		{
			get
			{
				return base.GetColumnValue<DateTime>(TPhieuCapphatNoitru.Columns.DenNgay);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatNoitru.Columns.DenNgay, value);
			}
		}

		// Token: 0x1700193A RID: 6458
		// (get) Token: 0x06004AD4 RID: 19156 RVA: 0x0012C1E4 File Offset: 0x0012A3E4
		// (set) Token: 0x06004AD5 RID: 19157 RVA: 0x0012C201 File Offset: 0x0012A401
		[XmlAttribute("IdKhoaLinh")]
		[Bindable(true)]
		public int IdKhoaLinh
		{
			get
			{
				return base.GetColumnValue<int>(TPhieuCapphatNoitru.Columns.IdKhoaLinh);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatNoitru.Columns.IdKhoaLinh, value);
			}
		}

		// Token: 0x1700193B RID: 6459
		// (get) Token: 0x06004AD6 RID: 19158 RVA: 0x0012C218 File Offset: 0x0012A418
		// (set) Token: 0x06004AD7 RID: 19159 RVA: 0x0012C235 File Offset: 0x0012A435
		[XmlAttribute("IdKhoXuat")]
		[Bindable(true)]
		public int IdKhoXuat
		{
			get
			{
				return base.GetColumnValue<int>(TPhieuCapphatNoitru.Columns.IdKhoXuat);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatNoitru.Columns.IdKhoXuat, value);
			}
		}

		// Token: 0x1700193C RID: 6460
		// (get) Token: 0x06004AD8 RID: 19160 RVA: 0x0012C24C File Offset: 0x0012A44C
		// (set) Token: 0x06004AD9 RID: 19161 RVA: 0x0012C269 File Offset: 0x0012A469
		[Bindable(true)]
		[XmlAttribute("IdNhanvien")]
		public int IdNhanvien
		{
			get
			{
				return base.GetColumnValue<int>(TPhieuCapphatNoitru.Columns.IdNhanvien);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatNoitru.Columns.IdNhanvien, value);
			}
		}

		// Token: 0x1700193D RID: 6461
		// (get) Token: 0x06004ADA RID: 19162 RVA: 0x0012C280 File Offset: 0x0012A480
		// (set) Token: 0x06004ADB RID: 19163 RVA: 0x0012C29D File Offset: 0x0012A49D
		[Bindable(true)]
		[XmlAttribute("IdNhanviencapphat")]
		public int? IdNhanviencapphat
		{
			get
			{
				return base.GetColumnValue<int?>(TPhieuCapphatNoitru.Columns.IdNhanviencapphat);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatNoitru.Columns.IdNhanviencapphat, value);
			}
		}

		// Token: 0x1700193E RID: 6462
		// (get) Token: 0x06004ADC RID: 19164 RVA: 0x0012C2B4 File Offset: 0x0012A4B4
		// (set) Token: 0x06004ADD RID: 19165 RVA: 0x0012C2D1 File Offset: 0x0012A4D1
		[XmlAttribute("NgayNhap")]
		[Bindable(true)]
		public DateTime NgayNhap
		{
			get
			{
				return base.GetColumnValue<DateTime>(TPhieuCapphatNoitru.Columns.NgayNhap);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatNoitru.Columns.NgayNhap, value);
			}
		}

		// Token: 0x1700193F RID: 6463
		// (get) Token: 0x06004ADE RID: 19166 RVA: 0x0012C2E8 File Offset: 0x0012A4E8
		// (set) Token: 0x06004ADF RID: 19167 RVA: 0x0012C305 File Offset: 0x0012A505
		[Bindable(true)]
		[XmlAttribute("LoaiPhieu")]
		public byte? LoaiPhieu
		{
			get
			{
				return base.GetColumnValue<byte?>(TPhieuCapphatNoitru.Columns.LoaiPhieu);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatNoitru.Columns.LoaiPhieu, value);
			}
		}

		// Token: 0x17001940 RID: 6464
		// (get) Token: 0x06004AE0 RID: 19168 RVA: 0x0012C31C File Offset: 0x0012A51C
		// (set) Token: 0x06004AE1 RID: 19169 RVA: 0x0012C339 File Offset: 0x0012A539
		[Bindable(true)]
		[XmlAttribute("KieuThuocVt")]
		public string KieuThuocVt
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuCapphatNoitru.Columns.KieuThuocVt);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatNoitru.Columns.KieuThuocVt, value);
			}
		}

		// Token: 0x17001941 RID: 6465
		// (get) Token: 0x06004AE2 RID: 19170 RVA: 0x0012C34C File Offset: 0x0012A54C
		// (set) Token: 0x06004AE3 RID: 19171 RVA: 0x0012C369 File Offset: 0x0012A569
		[XmlAttribute("SoPhieu")]
		[Bindable(true)]
		public string SoPhieu
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuCapphatNoitru.Columns.SoPhieu);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatNoitru.Columns.SoPhieu, value);
			}
		}

		// Token: 0x17001942 RID: 6466
		// (get) Token: 0x06004AE4 RID: 19172 RVA: 0x0012C37C File Offset: 0x0012A57C
		// (set) Token: 0x06004AE5 RID: 19173 RVA: 0x0012C399 File Offset: 0x0012A599
		[XmlAttribute("NgayXacnhan")]
		[Bindable(true)]
		public DateTime? NgayXacnhan
		{
			get
			{
				return base.GetColumnValue<DateTime?>(TPhieuCapphatNoitru.Columns.NgayXacnhan);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatNoitru.Columns.NgayXacnhan, value);
			}
		}

		// Token: 0x17001943 RID: 6467
		// (get) Token: 0x06004AE6 RID: 19174 RVA: 0x0012C3B0 File Offset: 0x0012A5B0
		// (set) Token: 0x06004AE7 RID: 19175 RVA: 0x0012C3CD File Offset: 0x0012A5CD
		[Bindable(true)]
		[XmlAttribute("NguoiXacnhan")]
		public string NguoiXacnhan
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuCapphatNoitru.Columns.NguoiXacnhan);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatNoitru.Columns.NguoiXacnhan, value);
			}
		}

		// Token: 0x17001944 RID: 6468
		// (get) Token: 0x06004AE8 RID: 19176 RVA: 0x0012C3E0 File Offset: 0x0012A5E0
		// (set) Token: 0x06004AE9 RID: 19177 RVA: 0x0012C3FD File Offset: 0x0012A5FD
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
		public DateTime NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime>(TPhieuCapphatNoitru.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatNoitru.Columns.NgayTao, value);
			}
		}

		// Token: 0x17001945 RID: 6469
		// (get) Token: 0x06004AEA RID: 19178 RVA: 0x0012C414 File Offset: 0x0012A614
		// (set) Token: 0x06004AEB RID: 19179 RVA: 0x0012C431 File Offset: 0x0012A631
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuCapphatNoitru.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatNoitru.Columns.NguoiTao, value);
			}
		}

		// Token: 0x17001946 RID: 6470
		// (get) Token: 0x06004AEC RID: 19180 RVA: 0x0012C444 File Offset: 0x0012A644
		// (set) Token: 0x06004AED RID: 19181 RVA: 0x0012C461 File Offset: 0x0012A661
		[Bindable(true)]
		[XmlAttribute("NgaySua")]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(TPhieuCapphatNoitru.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatNoitru.Columns.NgaySua, value);
			}
		}

		// Token: 0x17001947 RID: 6471
		// (get) Token: 0x06004AEE RID: 19182 RVA: 0x0012C478 File Offset: 0x0012A678
		// (set) Token: 0x06004AEF RID: 19183 RVA: 0x0012C495 File Offset: 0x0012A695
		[XmlAttribute("NguoiSua")]
		[Bindable(true)]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuCapphatNoitru.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatNoitru.Columns.NguoiSua, value);
			}
		}

		// Token: 0x17001948 RID: 6472
		// (get) Token: 0x06004AF0 RID: 19184 RVA: 0x0012C4A8 File Offset: 0x0012A6A8
		// (set) Token: 0x06004AF1 RID: 19185 RVA: 0x0012C4C5 File Offset: 0x0012A6C5
		[Bindable(true)]
		[XmlAttribute("TrangThai")]
		public short TrangThai
		{
			get
			{
				return base.GetColumnValue<short>(TPhieuCapphatNoitru.Columns.TrangThai);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatNoitru.Columns.TrangThai, value);
			}
		}

		// Token: 0x17001949 RID: 6473
		// (get) Token: 0x06004AF2 RID: 19186 RVA: 0x0012C4DC File Offset: 0x0012A6DC
		// (set) Token: 0x06004AF3 RID: 19187 RVA: 0x0012C4F9 File Offset: 0x0012A6F9
		[XmlAttribute("MotaThem")]
		[Bindable(true)]
		public string MotaThem
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuCapphatNoitru.Columns.MotaThem);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatNoitru.Columns.MotaThem, value);
			}
		}

		// Token: 0x1700194A RID: 6474
		// (get) Token: 0x06004AF4 RID: 19188 RVA: 0x0012C50C File Offset: 0x0012A70C
		// (set) Token: 0x06004AF5 RID: 19189 RVA: 0x0012C529 File Offset: 0x0012A729
		[XmlAttribute("IdChot")]
		[Bindable(true)]
		public int? IdChot
		{
			get
			{
				return base.GetColumnValue<int?>(TPhieuCapphatNoitru.Columns.IdChot);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatNoitru.Columns.IdChot, value);
			}
		}

		// Token: 0x1700194B RID: 6475
		// (get) Token: 0x06004AF6 RID: 19190 RVA: 0x0012C540 File Offset: 0x0012A740
		// (set) Token: 0x06004AF7 RID: 19191 RVA: 0x0012C55D File Offset: 0x0012A75D
		[XmlAttribute("NgayChot")]
		[Bindable(true)]
		public DateTime? NgayChot
		{
			get
			{
				return base.GetColumnValue<DateTime?>(TPhieuCapphatNoitru.Columns.NgayChot);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatNoitru.Columns.NgayChot, value);
			}
		}

		// Token: 0x1700194C RID: 6476
		// (get) Token: 0x06004AF8 RID: 19192 RVA: 0x0012C574 File Offset: 0x0012A774
		// (set) Token: 0x06004AF9 RID: 19193 RVA: 0x0012C591 File Offset: 0x0012A791
		[Bindable(true)]
		[XmlAttribute("NguoiChot")]
		public int? NguoiChot
		{
			get
			{
				return base.GetColumnValue<int?>(TPhieuCapphatNoitru.Columns.NguoiChot);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatNoitru.Columns.NguoiChot, value);
			}
		}

		// Token: 0x1700194D RID: 6477
		// (get) Token: 0x06004AFA RID: 19194 RVA: 0x0012C5A8 File Offset: 0x0012A7A8
		// (set) Token: 0x06004AFB RID: 19195 RVA: 0x0012C5C5 File Offset: 0x0012A7C5
		[XmlAttribute("TrangthaiChot")]
		[Bindable(true)]
		public byte? TrangthaiChot
		{
			get
			{
				return base.GetColumnValue<byte?>(TPhieuCapphatNoitru.Columns.TrangthaiChot);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatNoitru.Columns.TrangthaiChot, value);
			}
		}

		// Token: 0x1700194E RID: 6478
		// (get) Token: 0x06004AFC RID: 19196 RVA: 0x0012C5DC File Offset: 0x0012A7DC
		// (set) Token: 0x06004AFD RID: 19197 RVA: 0x0012C5F9 File Offset: 0x0012A7F9
		[XmlAttribute("NguoiHuychot")]
		[Bindable(true)]
		public int? NguoiHuychot
		{
			get
			{
				return base.GetColumnValue<int?>(TPhieuCapphatNoitru.Columns.NguoiHuychot);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatNoitru.Columns.NguoiHuychot, value);
			}
		}

		// Token: 0x1700194F RID: 6479
		// (get) Token: 0x06004AFE RID: 19198 RVA: 0x0012C610 File Offset: 0x0012A810
		// (set) Token: 0x06004AFF RID: 19199 RVA: 0x0012C62D File Offset: 0x0012A82D
		[XmlAttribute("NgayHuychot")]
		[Bindable(true)]
		public DateTime? NgayHuychot
		{
			get
			{
				return base.GetColumnValue<DateTime?>(TPhieuCapphatNoitru.Columns.NgayHuychot);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatNoitru.Columns.NgayHuychot, value);
			}
		}

		// Token: 0x17001950 RID: 6480
		// (get) Token: 0x06004B00 RID: 19200 RVA: 0x0012C644 File Offset: 0x0012A844
		// (set) Token: 0x06004B01 RID: 19201 RVA: 0x0012C661 File Offset: 0x0012A861
		[XmlAttribute("LydoHuychot")]
		[Bindable(true)]
		public string LydoHuychot
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuCapphatNoitru.Columns.LydoHuychot);
			}
			set
			{
				base.SetColumnValue(TPhieuCapphatNoitru.Columns.LydoHuychot, value);
			}
		}

		// Token: 0x06004B02 RID: 19202 RVA: 0x0012C674 File Offset: 0x0012A874
		public static void Insert(DateTime varTuNgay, DateTime varDenNgay, int varIdKhoaLinh, int varIdKhoXuat, int varIdNhanvien, int? varIdNhanviencapphat, DateTime varNgayNhap, byte? varLoaiPhieu, string varKieuThuocVt, string varSoPhieu, DateTime? varNgayXacnhan, string varNguoiXacnhan, DateTime varNgayTao, string varNguoiTao, DateTime? varNgaySua, string varNguoiSua, short varTrangThai, string varMotaThem, int? varIdChot, DateTime? varNgayChot, int? varNguoiChot, byte? varTrangthaiChot, int? varNguoiHuychot, DateTime? varNgayHuychot, string varLydoHuychot)
		{
			TPhieuCapphatNoitru tphieuCapphatNoitru = new TPhieuCapphatNoitru();
			tphieuCapphatNoitru.TuNgay = varTuNgay;
			tphieuCapphatNoitru.DenNgay = varDenNgay;
			tphieuCapphatNoitru.IdKhoaLinh = varIdKhoaLinh;
			tphieuCapphatNoitru.IdKhoXuat = varIdKhoXuat;
			tphieuCapphatNoitru.IdNhanvien = varIdNhanvien;
			tphieuCapphatNoitru.IdNhanviencapphat = varIdNhanviencapphat;
			tphieuCapphatNoitru.NgayNhap = varNgayNhap;
			tphieuCapphatNoitru.LoaiPhieu = varLoaiPhieu;
			tphieuCapphatNoitru.KieuThuocVt = varKieuThuocVt;
			tphieuCapphatNoitru.SoPhieu = varSoPhieu;
			tphieuCapphatNoitru.NgayXacnhan = varNgayXacnhan;
			tphieuCapphatNoitru.NguoiXacnhan = varNguoiXacnhan;
			tphieuCapphatNoitru.NgayTao = varNgayTao;
			tphieuCapphatNoitru.NguoiTao = varNguoiTao;
			tphieuCapphatNoitru.NgaySua = varNgaySua;
			tphieuCapphatNoitru.NguoiSua = varNguoiSua;
			tphieuCapphatNoitru.TrangThai = varTrangThai;
			tphieuCapphatNoitru.MotaThem = varMotaThem;
			tphieuCapphatNoitru.IdChot = varIdChot;
			tphieuCapphatNoitru.NgayChot = varNgayChot;
			tphieuCapphatNoitru.NguoiChot = varNguoiChot;
			tphieuCapphatNoitru.TrangthaiChot = varTrangthaiChot;
			tphieuCapphatNoitru.NguoiHuychot = varNguoiHuychot;
			tphieuCapphatNoitru.NgayHuychot = varNgayHuychot;
			tphieuCapphatNoitru.LydoHuychot = varLydoHuychot;
			if (HttpContext.Current != null)
			{
				tphieuCapphatNoitru.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tphieuCapphatNoitru.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06004B03 RID: 19203 RVA: 0x0012C7A4 File Offset: 0x0012A9A4
		public static void Update(int varIdCapphat, DateTime varTuNgay, DateTime varDenNgay, int varIdKhoaLinh, int varIdKhoXuat, int varIdNhanvien, int? varIdNhanviencapphat, DateTime varNgayNhap, byte? varLoaiPhieu, string varKieuThuocVt, string varSoPhieu, DateTime? varNgayXacnhan, string varNguoiXacnhan, DateTime varNgayTao, string varNguoiTao, DateTime? varNgaySua, string varNguoiSua, short varTrangThai, string varMotaThem, int? varIdChot, DateTime? varNgayChot, int? varNguoiChot, byte? varTrangthaiChot, int? varNguoiHuychot, DateTime? varNgayHuychot, string varLydoHuychot)
		{
			TPhieuCapphatNoitru tphieuCapphatNoitru = new TPhieuCapphatNoitru();
			tphieuCapphatNoitru.IdCapphat = varIdCapphat;
			tphieuCapphatNoitru.TuNgay = varTuNgay;
			tphieuCapphatNoitru.DenNgay = varDenNgay;
			tphieuCapphatNoitru.IdKhoaLinh = varIdKhoaLinh;
			tphieuCapphatNoitru.IdKhoXuat = varIdKhoXuat;
			tphieuCapphatNoitru.IdNhanvien = varIdNhanvien;
			tphieuCapphatNoitru.IdNhanviencapphat = varIdNhanviencapphat;
			tphieuCapphatNoitru.NgayNhap = varNgayNhap;
			tphieuCapphatNoitru.LoaiPhieu = varLoaiPhieu;
			tphieuCapphatNoitru.KieuThuocVt = varKieuThuocVt;
			tphieuCapphatNoitru.SoPhieu = varSoPhieu;
			tphieuCapphatNoitru.NgayXacnhan = varNgayXacnhan;
			tphieuCapphatNoitru.NguoiXacnhan = varNguoiXacnhan;
			tphieuCapphatNoitru.NgayTao = varNgayTao;
			tphieuCapphatNoitru.NguoiTao = varNguoiTao;
			tphieuCapphatNoitru.NgaySua = varNgaySua;
			tphieuCapphatNoitru.NguoiSua = varNguoiSua;
			tphieuCapphatNoitru.TrangThai = varTrangThai;
			tphieuCapphatNoitru.MotaThem = varMotaThem;
			tphieuCapphatNoitru.IdChot = varIdChot;
			tphieuCapphatNoitru.NgayChot = varNgayChot;
			tphieuCapphatNoitru.NguoiChot = varNguoiChot;
			tphieuCapphatNoitru.TrangthaiChot = varTrangthaiChot;
			tphieuCapphatNoitru.NguoiHuychot = varNguoiHuychot;
			tphieuCapphatNoitru.NgayHuychot = varNgayHuychot;
			tphieuCapphatNoitru.LydoHuychot = varLydoHuychot;
			tphieuCapphatNoitru.IsNew = false;
			if (HttpContext.Current != null)
			{
				tphieuCapphatNoitru.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tphieuCapphatNoitru.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17001951 RID: 6481
		// (get) Token: 0x06004B04 RID: 19204 RVA: 0x0012C8E8 File Offset: 0x0012AAE8
		public static TableSchema.TableColumn IdCapphatColumn
		{
			get
			{
				return TPhieuCapphatNoitru.Schema.Columns[0];
			}
		}

		// Token: 0x17001952 RID: 6482
		// (get) Token: 0x06004B05 RID: 19205 RVA: 0x0012C90C File Offset: 0x0012AB0C
		public static TableSchema.TableColumn TuNgayColumn
		{
			get
			{
				return TPhieuCapphatNoitru.Schema.Columns[1];
			}
		}

		// Token: 0x17001953 RID: 6483
		// (get) Token: 0x06004B06 RID: 19206 RVA: 0x0012C930 File Offset: 0x0012AB30
		public static TableSchema.TableColumn DenNgayColumn
		{
			get
			{
				return TPhieuCapphatNoitru.Schema.Columns[2];
			}
		}

		// Token: 0x17001954 RID: 6484
		// (get) Token: 0x06004B07 RID: 19207 RVA: 0x0012C954 File Offset: 0x0012AB54
		public static TableSchema.TableColumn IdKhoaLinhColumn
		{
			get
			{
				return TPhieuCapphatNoitru.Schema.Columns[3];
			}
		}

		// Token: 0x17001955 RID: 6485
		// (get) Token: 0x06004B08 RID: 19208 RVA: 0x0012C978 File Offset: 0x0012AB78
		public static TableSchema.TableColumn IdKhoXuatColumn
		{
			get
			{
				return TPhieuCapphatNoitru.Schema.Columns[4];
			}
		}

		// Token: 0x17001956 RID: 6486
		// (get) Token: 0x06004B09 RID: 19209 RVA: 0x0012C99C File Offset: 0x0012AB9C
		public static TableSchema.TableColumn IdNhanvienColumn
		{
			get
			{
				return TPhieuCapphatNoitru.Schema.Columns[5];
			}
		}

		// Token: 0x17001957 RID: 6487
		// (get) Token: 0x06004B0A RID: 19210 RVA: 0x0012C9C0 File Offset: 0x0012ABC0
		public static TableSchema.TableColumn IdNhanviencapphatColumn
		{
			get
			{
				return TPhieuCapphatNoitru.Schema.Columns[6];
			}
		}

		// Token: 0x17001958 RID: 6488
		// (get) Token: 0x06004B0B RID: 19211 RVA: 0x0012C9E4 File Offset: 0x0012ABE4
		public static TableSchema.TableColumn NgayNhapColumn
		{
			get
			{
				return TPhieuCapphatNoitru.Schema.Columns[7];
			}
		}

		// Token: 0x17001959 RID: 6489
		// (get) Token: 0x06004B0C RID: 19212 RVA: 0x0012CA08 File Offset: 0x0012AC08
		public static TableSchema.TableColumn LoaiPhieuColumn
		{
			get
			{
				return TPhieuCapphatNoitru.Schema.Columns[8];
			}
		}

		// Token: 0x1700195A RID: 6490
		// (get) Token: 0x06004B0D RID: 19213 RVA: 0x0012CA2C File Offset: 0x0012AC2C
		public static TableSchema.TableColumn KieuThuocVtColumn
		{
			get
			{
				return TPhieuCapphatNoitru.Schema.Columns[9];
			}
		}

		// Token: 0x1700195B RID: 6491
		// (get) Token: 0x06004B0E RID: 19214 RVA: 0x0012CA50 File Offset: 0x0012AC50
		public static TableSchema.TableColumn SoPhieuColumn
		{
			get
			{
				return TPhieuCapphatNoitru.Schema.Columns[10];
			}
		}

		// Token: 0x1700195C RID: 6492
		// (get) Token: 0x06004B0F RID: 19215 RVA: 0x0012CA74 File Offset: 0x0012AC74
		public static TableSchema.TableColumn NgayXacnhanColumn
		{
			get
			{
				return TPhieuCapphatNoitru.Schema.Columns[11];
			}
		}

		// Token: 0x1700195D RID: 6493
		// (get) Token: 0x06004B10 RID: 19216 RVA: 0x0012CA98 File Offset: 0x0012AC98
		public static TableSchema.TableColumn NguoiXacnhanColumn
		{
			get
			{
				return TPhieuCapphatNoitru.Schema.Columns[12];
			}
		}

		// Token: 0x1700195E RID: 6494
		// (get) Token: 0x06004B11 RID: 19217 RVA: 0x0012CABC File Offset: 0x0012ACBC
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return TPhieuCapphatNoitru.Schema.Columns[13];
			}
		}

		// Token: 0x1700195F RID: 6495
		// (get) Token: 0x06004B12 RID: 19218 RVA: 0x0012CAE0 File Offset: 0x0012ACE0
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return TPhieuCapphatNoitru.Schema.Columns[14];
			}
		}

		// Token: 0x17001960 RID: 6496
		// (get) Token: 0x06004B13 RID: 19219 RVA: 0x0012CB04 File Offset: 0x0012AD04
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return TPhieuCapphatNoitru.Schema.Columns[15];
			}
		}

		// Token: 0x17001961 RID: 6497
		// (get) Token: 0x06004B14 RID: 19220 RVA: 0x0012CB28 File Offset: 0x0012AD28
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return TPhieuCapphatNoitru.Schema.Columns[16];
			}
		}

		// Token: 0x17001962 RID: 6498
		// (get) Token: 0x06004B15 RID: 19221 RVA: 0x0012CB4C File Offset: 0x0012AD4C
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return TPhieuCapphatNoitru.Schema.Columns[17];
			}
		}

		// Token: 0x17001963 RID: 6499
		// (get) Token: 0x06004B16 RID: 19222 RVA: 0x0012CB70 File Offset: 0x0012AD70
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return TPhieuCapphatNoitru.Schema.Columns[18];
			}
		}

		// Token: 0x17001964 RID: 6500
		// (get) Token: 0x06004B17 RID: 19223 RVA: 0x0012CB94 File Offset: 0x0012AD94
		public static TableSchema.TableColumn IdChotColumn
		{
			get
			{
				return TPhieuCapphatNoitru.Schema.Columns[19];
			}
		}

		// Token: 0x17001965 RID: 6501
		// (get) Token: 0x06004B18 RID: 19224 RVA: 0x0012CBB8 File Offset: 0x0012ADB8
		public static TableSchema.TableColumn NgayChotColumn
		{
			get
			{
				return TPhieuCapphatNoitru.Schema.Columns[20];
			}
		}

		// Token: 0x17001966 RID: 6502
		// (get) Token: 0x06004B19 RID: 19225 RVA: 0x0012CBDC File Offset: 0x0012ADDC
		public static TableSchema.TableColumn NguoiChotColumn
		{
			get
			{
				return TPhieuCapphatNoitru.Schema.Columns[21];
			}
		}

		// Token: 0x17001967 RID: 6503
		// (get) Token: 0x06004B1A RID: 19226 RVA: 0x0012CC00 File Offset: 0x0012AE00
		public static TableSchema.TableColumn TrangthaiChotColumn
		{
			get
			{
				return TPhieuCapphatNoitru.Schema.Columns[22];
			}
		}

		// Token: 0x17001968 RID: 6504
		// (get) Token: 0x06004B1B RID: 19227 RVA: 0x0012CC24 File Offset: 0x0012AE24
		public static TableSchema.TableColumn NguoiHuychotColumn
		{
			get
			{
				return TPhieuCapphatNoitru.Schema.Columns[23];
			}
		}

		// Token: 0x17001969 RID: 6505
		// (get) Token: 0x06004B1C RID: 19228 RVA: 0x0012CC48 File Offset: 0x0012AE48
		public static TableSchema.TableColumn NgayHuychotColumn
		{
			get
			{
				return TPhieuCapphatNoitru.Schema.Columns[24];
			}
		}

		// Token: 0x1700196A RID: 6506
		// (get) Token: 0x06004B1D RID: 19229 RVA: 0x0012CC6C File Offset: 0x0012AE6C
		public static TableSchema.TableColumn LydoHuychotColumn
		{
			get
			{
				return TPhieuCapphatNoitru.Schema.Columns[25];
			}
		}

		// Token: 0x06004B1E RID: 19230 RVA: 0x0012CC90 File Offset: 0x0012AE90
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06004B1F RID: 19231 RVA: 0x0012CCA8 File Offset: 0x0012AEA8
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06004B20 RID: 19232 RVA: 0x0012CCC0 File Offset: 0x0012AEC0
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06004B21 RID: 19233 RVA: 0x0012CCC8 File Offset: 0x0012AEC8
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06004B22 RID: 19234 RVA: 0x0012CCD1 File Offset: 0x0012AED1
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06004B23 RID: 19235 RVA: 0x0012CCDA File Offset: 0x0012AEDA
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06004B24 RID: 19236 RVA: 0x0012CCE4 File Offset: 0x0012AEE4
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06004B25 RID: 19237 RVA: 0x0012CCFC File Offset: 0x0012AEFC
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06004B26 RID: 19238 RVA: 0x0012CD14 File Offset: 0x0012AF14
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06004B27 RID: 19239 RVA: 0x0012CD2C File Offset: 0x0012AF2C
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06004B28 RID: 19240 RVA: 0x0012CD44 File Offset: 0x0012AF44
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06004B29 RID: 19241 RVA: 0x0012CD5C File Offset: 0x0012AF5C
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06004B2A RID: 19242 RVA: 0x0012CD73 File Offset: 0x0012AF73
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06004B2B RID: 19243 RVA: 0x0012CD7B File Offset: 0x0012AF7B
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06004B2C RID: 19244 RVA: 0x0012CD83 File Offset: 0x0012AF83
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06004B2D RID: 19245 RVA: 0x0012CD8C File Offset: 0x0012AF8C
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06004B2E RID: 19246 RVA: 0x0012CDA4 File Offset: 0x0012AFA4
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06004B2F RID: 19247 RVA: 0x0012CDBC File Offset: 0x0012AFBC
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06004B30 RID: 19248 RVA: 0x0012CDD4 File Offset: 0x0012AFD4
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06004B31 RID: 19249 RVA: 0x0012CDEB File Offset: 0x0012AFEB
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06004B32 RID: 19250 RVA: 0x0012CDF8 File Offset: 0x0012AFF8
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06004B33 RID: 19251 RVA: 0x0012CE10 File Offset: 0x0012B010
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06004B34 RID: 19252 RVA: 0x0012CE28 File Offset: 0x0012B028
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06004B35 RID: 19253 RVA: 0x0012CE40 File Offset: 0x0012B040
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06004B36 RID: 19254 RVA: 0x0012CE58 File Offset: 0x0012B058
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06004B37 RID: 19255 RVA: 0x0012CE70 File Offset: 0x0012B070
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06004B38 RID: 19256 RVA: 0x0012CE7C File Offset: 0x0012B07C
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06004B39 RID: 19257 RVA: 0x0012CE93 File Offset: 0x0012B093
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06004B3A RID: 19258 RVA: 0x0012CE9C File Offset: 0x0012B09C
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06004B3B RID: 19259 RVA: 0x0012CEA8 File Offset: 0x0012B0A8
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06004B3C RID: 19260 RVA: 0x0012CEBF File Offset: 0x0012B0BF
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06004B3D RID: 19261 RVA: 0x0012CEC7 File Offset: 0x0012B0C7
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06004B3E RID: 19262 RVA: 0x0012CECF File Offset: 0x0012B0CF
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06004B3F RID: 19263 RVA: 0x0012CED8 File Offset: 0x0012B0D8
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06004B40 RID: 19264 RVA: 0x0012CEEF File Offset: 0x0012B0EF
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06004B41 RID: 19265 RVA: 0x0012CEF8 File Offset: 0x0012B0F8
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06004B42 RID: 19266 RVA: 0x0012CF0F File Offset: 0x0012B10F
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06004B43 RID: 19267 RVA: 0x0012CF18 File Offset: 0x0012B118
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06004B44 RID: 19268 RVA: 0x0012CF30 File Offset: 0x0012B130
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06004B45 RID: 19269 RVA: 0x0012CF48 File Offset: 0x0012B148
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000261 RID: 609
		public struct Columns
		{
			// Token: 0x04000DAD RID: 3501
			public static string IdCapphat = "id_capphat";

			// Token: 0x04000DAE RID: 3502
			public static string TuNgay = "tu_ngay";

			// Token: 0x04000DAF RID: 3503
			public static string DenNgay = "den_ngay";

			// Token: 0x04000DB0 RID: 3504
			public static string IdKhoaLinh = "id_khoa_linh";

			// Token: 0x04000DB1 RID: 3505
			public static string IdKhoXuat = "id_kho_xuat";

			// Token: 0x04000DB2 RID: 3506
			public static string IdNhanvien = "id_nhanvien";

			// Token: 0x04000DB3 RID: 3507
			public static string IdNhanviencapphat = "id_nhanviencapphat";

			// Token: 0x04000DB4 RID: 3508
			public static string NgayNhap = "ngay_nhap";

			// Token: 0x04000DB5 RID: 3509
			public static string LoaiPhieu = "loai_phieu";

			// Token: 0x04000DB6 RID: 3510
			public static string KieuThuocVt = "kieu_thuoc_vt";

			// Token: 0x04000DB7 RID: 3511
			public static string SoPhieu = "so_phieu";

			// Token: 0x04000DB8 RID: 3512
			public static string NgayXacnhan = "ngay_xacnhan";

			// Token: 0x04000DB9 RID: 3513
			public static string NguoiXacnhan = "nguoi_xacnhan";

			// Token: 0x04000DBA RID: 3514
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000DBB RID: 3515
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000DBC RID: 3516
			public static string NgaySua = "ngay_sua";

			// Token: 0x04000DBD RID: 3517
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000DBE RID: 3518
			public static string TrangThai = "trang_thai";

			// Token: 0x04000DBF RID: 3519
			public static string MotaThem = "mota_them";

			// Token: 0x04000DC0 RID: 3520
			public static string IdChot = "id_chot";

			// Token: 0x04000DC1 RID: 3521
			public static string NgayChot = "ngay_chot";

			// Token: 0x04000DC2 RID: 3522
			public static string NguoiChot = "nguoi_chot";

			// Token: 0x04000DC3 RID: 3523
			public static string TrangthaiChot = "trangthai_chot";

			// Token: 0x04000DC4 RID: 3524
			public static string NguoiHuychot = "nguoi_huychot";

			// Token: 0x04000DC5 RID: 3525
			public static string NgayHuychot = "ngay_huychot";

			// Token: 0x04000DC6 RID: 3526
			public static string LydoHuychot = "lydo_huychot";
		}
	}
}
