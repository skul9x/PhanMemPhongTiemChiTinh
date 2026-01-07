using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000053 RID: 83
	[Serializable]
	public class DmucNhanvien : ActiveRecord<DmucNhanvien>, IActiveRecord, IRecordBase
	{
		// Token: 0x060007E2 RID: 2018 RVA: 0x0001B298 File Offset: 0x00019498
		public DmucNhanvien()
		{
			DmucNhanvien.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060007E3 RID: 2019 RVA: 0x0001B2B7 File Offset: 0x000194B7
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060007E4 RID: 2020 RVA: 0x0001B2C4 File Offset: 0x000194C4
		public DmucNhanvien(bool useDatabaseDefaults)
		{
			DmucNhanvien.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060007E5 RID: 2021 RVA: 0x0001B2F6 File Offset: 0x000194F6
		public DmucNhanvien(object keyID)
		{
			DmucNhanvien.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060007E6 RID: 2022 RVA: 0x0001B316 File Offset: 0x00019516
		public DmucNhanvien(string columnName, object columnValue)
		{
			DmucNhanvien.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060007E7 RID: 2023 RVA: 0x0001B337 File Offset: 0x00019537
		protected static void SetSQLProps()
		{
			DmucNhanvien.GetTableSchema();
		}

		// Token: 0x060007E8 RID: 2024 RVA: 0x0001B340 File Offset: 0x00019540
		public static Query CreateQuery()
		{
			return new Query(DmucNhanvien.Schema);
		}

		// Token: 0x17000294 RID: 660
		// (get) Token: 0x060007E9 RID: 2025 RVA: 0x0001B35C File Offset: 0x0001955C
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<DmucNhanvien>.BaseSchema == null)
				{
					DmucNhanvien.SetSQLProps();
				}
				return RecordBase<DmucNhanvien>.BaseSchema;
			}
		}

		// Token: 0x060007EA RID: 2026 RVA: 0x0001B388 File Offset: 0x00019588
		private static void GetTableSchema()
		{
			if (!RecordBase<DmucNhanvien>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("dmuc_nhanvien", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_nhanvien";
				tableColumn.DataType = DbType.Int16;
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
				tableColumn2.ColumnName = "ma_nhanvien";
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
				tableColumn3.ColumnName = "ten_nhanvien";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 100;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "id_phong";
				tableColumn4.DataType = DbType.Int16;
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
				tableColumn5.ColumnName = "id_khoa";
				tableColumn5.DataType = DbType.Int32;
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
				tableColumn6.ColumnName = "ma_loainhanvien";
				tableColumn6.DataType = DbType.String;
				tableColumn6.MaxLength = 20;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = false;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "user_name";
				tableColumn7.DataType = DbType.AnsiString;
				tableColumn7.MaxLength = 50;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "trang_thai";
				tableColumn8.DataType = DbType.Byte;
				tableColumn8.MaxLength = 0;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = true;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "mota_them";
				tableColumn9.DataType = DbType.String;
				tableColumn9.MaxLength = 255;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "nguoi_tao";
				tableColumn10.DataType = DbType.String;
				tableColumn10.MaxLength = 50;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "ngay_tao";
				tableColumn11.DataType = DbType.DateTime;
				tableColumn11.MaxLength = 0;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "nguoi_sua";
				tableColumn12.DataType = DbType.String;
				tableColumn12.MaxLength = 50;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = true;
				tableColumn12.IsPrimaryKey = false;
				tableColumn12.IsForeignKey = false;
				tableColumn12.IsReadOnly = false;
				tableColumn12.DefaultSetting = "";
				tableColumn12.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn12);
				TableSchema.TableColumn tableColumn13 = new TableSchema.TableColumn(table);
				tableColumn13.ColumnName = "ngay_sua";
				tableColumn13.DataType = DbType.DateTime;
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
				tableColumn14.ColumnName = "stt_hthi";
				tableColumn14.DataType = DbType.Int32;
				tableColumn14.MaxLength = 0;
				tableColumn14.AutoIncrement = false;
				tableColumn14.IsNullable = true;
				tableColumn14.IsPrimaryKey = false;
				tableColumn14.IsForeignKey = false;
				tableColumn14.IsReadOnly = false;
				tableColumn14.DefaultSetting = "";
				tableColumn14.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn14);
				RecordBase<DmucNhanvien>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("dmuc_nhanvien", table);
			}
		}

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x060007EB RID: 2027 RVA: 0x0001BAB0 File Offset: 0x00019CB0
		// (set) Token: 0x060007EC RID: 2028 RVA: 0x0001BACD File Offset: 0x00019CCD
		[XmlAttribute("IdNhanvien")]
		[Bindable(true)]
		public short IdNhanvien
		{
			get
			{
				return base.GetColumnValue<short>(DmucNhanvien.Columns.IdNhanvien);
			}
			set
			{
				base.SetColumnValue(DmucNhanvien.Columns.IdNhanvien, value);
			}
		}

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x060007ED RID: 2029 RVA: 0x0001BAE4 File Offset: 0x00019CE4
		// (set) Token: 0x060007EE RID: 2030 RVA: 0x0001BB01 File Offset: 0x00019D01
		[XmlAttribute("MaNhanvien")]
		[Bindable(true)]
		public string MaNhanvien
		{
			get
			{
				return base.GetColumnValue<string>(DmucNhanvien.Columns.MaNhanvien);
			}
			set
			{
				base.SetColumnValue(DmucNhanvien.Columns.MaNhanvien, value);
			}
		}

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x060007EF RID: 2031 RVA: 0x0001BB14 File Offset: 0x00019D14
		// (set) Token: 0x060007F0 RID: 2032 RVA: 0x0001BB31 File Offset: 0x00019D31
		[Bindable(true)]
		[XmlAttribute("TenNhanvien")]
		public string TenNhanvien
		{
			get
			{
				return base.GetColumnValue<string>(DmucNhanvien.Columns.TenNhanvien);
			}
			set
			{
				base.SetColumnValue(DmucNhanvien.Columns.TenNhanvien, value);
			}
		}

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x060007F1 RID: 2033 RVA: 0x0001BB44 File Offset: 0x00019D44
		// (set) Token: 0x060007F2 RID: 2034 RVA: 0x0001BB61 File Offset: 0x00019D61
		[XmlAttribute("IdPhong")]
		[Bindable(true)]
		public short IdPhong
		{
			get
			{
				return base.GetColumnValue<short>(DmucNhanvien.Columns.IdPhong);
			}
			set
			{
				base.SetColumnValue(DmucNhanvien.Columns.IdPhong, value);
			}
		}

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x060007F3 RID: 2035 RVA: 0x0001BB78 File Offset: 0x00019D78
		// (set) Token: 0x060007F4 RID: 2036 RVA: 0x0001BB95 File Offset: 0x00019D95
		[Bindable(true)]
		[XmlAttribute("IdKhoa")]
		public int? IdKhoa
		{
			get
			{
				return base.GetColumnValue<int?>(DmucNhanvien.Columns.IdKhoa);
			}
			set
			{
				base.SetColumnValue(DmucNhanvien.Columns.IdKhoa, value);
			}
		}

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x060007F5 RID: 2037 RVA: 0x0001BBAC File Offset: 0x00019DAC
		// (set) Token: 0x060007F6 RID: 2038 RVA: 0x0001BBC9 File Offset: 0x00019DC9
		[XmlAttribute("MaLoainhanvien")]
		[Bindable(true)]
		public string MaLoainhanvien
		{
			get
			{
				return base.GetColumnValue<string>(DmucNhanvien.Columns.MaLoainhanvien);
			}
			set
			{
				base.SetColumnValue(DmucNhanvien.Columns.MaLoainhanvien, value);
			}
		}

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x060007F7 RID: 2039 RVA: 0x0001BBDC File Offset: 0x00019DDC
		// (set) Token: 0x060007F8 RID: 2040 RVA: 0x0001BBF9 File Offset: 0x00019DF9
		[Bindable(true)]
		[XmlAttribute("UserName")]
		public string UserName
		{
			get
			{
				return base.GetColumnValue<string>(DmucNhanvien.Columns.UserName);
			}
			set
			{
				base.SetColumnValue(DmucNhanvien.Columns.UserName, value);
			}
		}

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x060007F9 RID: 2041 RVA: 0x0001BC0C File Offset: 0x00019E0C
		// (set) Token: 0x060007FA RID: 2042 RVA: 0x0001BC29 File Offset: 0x00019E29
		[XmlAttribute("TrangThai")]
		[Bindable(true)]
		public byte? TrangThai
		{
			get
			{
				return base.GetColumnValue<byte?>(DmucNhanvien.Columns.TrangThai);
			}
			set
			{
				base.SetColumnValue(DmucNhanvien.Columns.TrangThai, value);
			}
		}

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x060007FB RID: 2043 RVA: 0x0001BC40 File Offset: 0x00019E40
		// (set) Token: 0x060007FC RID: 2044 RVA: 0x0001BC5D File Offset: 0x00019E5D
		[Bindable(true)]
		[XmlAttribute("MotaThem")]
		public string MotaThem
		{
			get
			{
				return base.GetColumnValue<string>(DmucNhanvien.Columns.MotaThem);
			}
			set
			{
				base.SetColumnValue(DmucNhanvien.Columns.MotaThem, value);
			}
		}

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x060007FD RID: 2045 RVA: 0x0001BC70 File Offset: 0x00019E70
		// (set) Token: 0x060007FE RID: 2046 RVA: 0x0001BC8D File Offset: 0x00019E8D
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(DmucNhanvien.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(DmucNhanvien.Columns.NguoiTao, value);
			}
		}

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x060007FF RID: 2047 RVA: 0x0001BCA0 File Offset: 0x00019EA0
		// (set) Token: 0x06000800 RID: 2048 RVA: 0x0001BCBD File Offset: 0x00019EBD
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
		public DateTime? NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(DmucNhanvien.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(DmucNhanvien.Columns.NgayTao, value);
			}
		}

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x06000801 RID: 2049 RVA: 0x0001BCD4 File Offset: 0x00019ED4
		// (set) Token: 0x06000802 RID: 2050 RVA: 0x0001BCF1 File Offset: 0x00019EF1
		[XmlAttribute("NguoiSua")]
		[Bindable(true)]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(DmucNhanvien.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(DmucNhanvien.Columns.NguoiSua, value);
			}
		}

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x06000803 RID: 2051 RVA: 0x0001BD04 File Offset: 0x00019F04
		// (set) Token: 0x06000804 RID: 2052 RVA: 0x0001BD21 File Offset: 0x00019F21
		[XmlAttribute("NgaySua")]
		[Bindable(true)]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(DmucNhanvien.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(DmucNhanvien.Columns.NgaySua, value);
			}
		}

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x06000805 RID: 2053 RVA: 0x0001BD38 File Offset: 0x00019F38
		// (set) Token: 0x06000806 RID: 2054 RVA: 0x0001BD55 File Offset: 0x00019F55
		[XmlAttribute("SttHthi")]
		[Bindable(true)]
		public int? SttHthi
		{
			get
			{
				return base.GetColumnValue<int?>(DmucNhanvien.Columns.SttHthi);
			}
			set
			{
				base.SetColumnValue(DmucNhanvien.Columns.SttHthi, value);
			}
		}

		// Token: 0x06000807 RID: 2055 RVA: 0x0001BD6C File Offset: 0x00019F6C
		public static void Insert(string varMaNhanvien, string varTenNhanvien, short varIdPhong, int? varIdKhoa, string varMaLoainhanvien, string varUserName, byte? varTrangThai, string varMotaThem, string varNguoiTao, DateTime? varNgayTao, string varNguoiSua, DateTime? varNgaySua, int? varSttHthi)
		{
			DmucNhanvien dmucNhanvien = new DmucNhanvien();
			dmucNhanvien.MaNhanvien = varMaNhanvien;
			dmucNhanvien.TenNhanvien = varTenNhanvien;
			dmucNhanvien.IdPhong = varIdPhong;
			dmucNhanvien.IdKhoa = varIdKhoa;
			dmucNhanvien.MaLoainhanvien = varMaLoainhanvien;
			dmucNhanvien.UserName = varUserName;
			dmucNhanvien.TrangThai = varTrangThai;
			dmucNhanvien.MotaThem = varMotaThem;
			dmucNhanvien.NguoiTao = varNguoiTao;
			dmucNhanvien.NgayTao = varNgayTao;
			dmucNhanvien.NguoiSua = varNguoiSua;
			dmucNhanvien.NgaySua = varNgaySua;
			dmucNhanvien.SttHthi = varSttHthi;
			if (HttpContext.Current != null)
			{
				dmucNhanvien.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucNhanvien.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06000808 RID: 2056 RVA: 0x0001BE30 File Offset: 0x0001A030
		public static void Update(short varIdNhanvien, string varMaNhanvien, string varTenNhanvien, short varIdPhong, int? varIdKhoa, string varMaLoainhanvien, string varUserName, byte? varTrangThai, string varMotaThem, string varNguoiTao, DateTime? varNgayTao, string varNguoiSua, DateTime? varNgaySua, int? varSttHthi)
		{
			DmucNhanvien dmucNhanvien = new DmucNhanvien();
			dmucNhanvien.IdNhanvien = varIdNhanvien;
			dmucNhanvien.MaNhanvien = varMaNhanvien;
			dmucNhanvien.TenNhanvien = varTenNhanvien;
			dmucNhanvien.IdPhong = varIdPhong;
			dmucNhanvien.IdKhoa = varIdKhoa;
			dmucNhanvien.MaLoainhanvien = varMaLoainhanvien;
			dmucNhanvien.UserName = varUserName;
			dmucNhanvien.TrangThai = varTrangThai;
			dmucNhanvien.MotaThem = varMotaThem;
			dmucNhanvien.NguoiTao = varNguoiTao;
			dmucNhanvien.NgayTao = varNgayTao;
			dmucNhanvien.NguoiSua = varNguoiSua;
			dmucNhanvien.NgaySua = varNgaySua;
			dmucNhanvien.SttHthi = varSttHthi;
			dmucNhanvien.IsNew = false;
			if (HttpContext.Current != null)
			{
				dmucNhanvien.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucNhanvien.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x06000809 RID: 2057 RVA: 0x0001BF08 File Offset: 0x0001A108
		public static TableSchema.TableColumn IdNhanvienColumn
		{
			get
			{
				return DmucNhanvien.Schema.Columns[0];
			}
		}

		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x0600080A RID: 2058 RVA: 0x0001BF2C File Offset: 0x0001A12C
		public static TableSchema.TableColumn MaNhanvienColumn
		{
			get
			{
				return DmucNhanvien.Schema.Columns[1];
			}
		}

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x0600080B RID: 2059 RVA: 0x0001BF50 File Offset: 0x0001A150
		public static TableSchema.TableColumn TenNhanvienColumn
		{
			get
			{
				return DmucNhanvien.Schema.Columns[2];
			}
		}

		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x0600080C RID: 2060 RVA: 0x0001BF74 File Offset: 0x0001A174
		public static TableSchema.TableColumn IdPhongColumn
		{
			get
			{
				return DmucNhanvien.Schema.Columns[3];
			}
		}

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x0600080D RID: 2061 RVA: 0x0001BF98 File Offset: 0x0001A198
		public static TableSchema.TableColumn IdKhoaColumn
		{
			get
			{
				return DmucNhanvien.Schema.Columns[4];
			}
		}

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x0600080E RID: 2062 RVA: 0x0001BFBC File Offset: 0x0001A1BC
		public static TableSchema.TableColumn MaLoainhanvienColumn
		{
			get
			{
				return DmucNhanvien.Schema.Columns[5];
			}
		}

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x0600080F RID: 2063 RVA: 0x0001BFE0 File Offset: 0x0001A1E0
		public static TableSchema.TableColumn UserNameColumn
		{
			get
			{
				return DmucNhanvien.Schema.Columns[6];
			}
		}

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x06000810 RID: 2064 RVA: 0x0001C004 File Offset: 0x0001A204
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return DmucNhanvien.Schema.Columns[7];
			}
		}

		// Token: 0x170002AB RID: 683
		// (get) Token: 0x06000811 RID: 2065 RVA: 0x0001C028 File Offset: 0x0001A228
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return DmucNhanvien.Schema.Columns[8];
			}
		}

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x06000812 RID: 2066 RVA: 0x0001C04C File Offset: 0x0001A24C
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return DmucNhanvien.Schema.Columns[9];
			}
		}

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x06000813 RID: 2067 RVA: 0x0001C070 File Offset: 0x0001A270
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return DmucNhanvien.Schema.Columns[10];
			}
		}

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x06000814 RID: 2068 RVA: 0x0001C094 File Offset: 0x0001A294
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return DmucNhanvien.Schema.Columns[11];
			}
		}

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x06000815 RID: 2069 RVA: 0x0001C0B8 File Offset: 0x0001A2B8
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return DmucNhanvien.Schema.Columns[12];
			}
		}

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x06000816 RID: 2070 RVA: 0x0001C0DC File Offset: 0x0001A2DC
		public static TableSchema.TableColumn SttHthiColumn
		{
			get
			{
				return DmucNhanvien.Schema.Columns[13];
			}
		}

		// Token: 0x06000817 RID: 2071 RVA: 0x0001C100 File Offset: 0x0001A300
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06000818 RID: 2072 RVA: 0x0001C118 File Offset: 0x0001A318
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06000819 RID: 2073 RVA: 0x0001C130 File Offset: 0x0001A330
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x0600081A RID: 2074 RVA: 0x0001C138 File Offset: 0x0001A338
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600081B RID: 2075 RVA: 0x0001C141 File Offset: 0x0001A341
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600081C RID: 2076 RVA: 0x0001C14A File Offset: 0x0001A34A
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600081D RID: 2077 RVA: 0x0001C154 File Offset: 0x0001A354
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x0600081E RID: 2078 RVA: 0x0001C16C File Offset: 0x0001A36C
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x0600081F RID: 2079 RVA: 0x0001C184 File Offset: 0x0001A384
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06000820 RID: 2080 RVA: 0x0001C19C File Offset: 0x0001A39C
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06000821 RID: 2081 RVA: 0x0001C1B4 File Offset: 0x0001A3B4
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06000822 RID: 2082 RVA: 0x0001C1CC File Offset: 0x0001A3CC
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06000823 RID: 2083 RVA: 0x0001C1E3 File Offset: 0x0001A3E3
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06000824 RID: 2084 RVA: 0x0001C1EB File Offset: 0x0001A3EB
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06000825 RID: 2085 RVA: 0x0001C1F3 File Offset: 0x0001A3F3
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06000826 RID: 2086 RVA: 0x0001C1FC File Offset: 0x0001A3FC
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06000827 RID: 2087 RVA: 0x0001C214 File Offset: 0x0001A414
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06000828 RID: 2088 RVA: 0x0001C22C File Offset: 0x0001A42C
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06000829 RID: 2089 RVA: 0x0001C244 File Offset: 0x0001A444
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x0600082A RID: 2090 RVA: 0x0001C25B File Offset: 0x0001A45B
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x0600082B RID: 2091 RVA: 0x0001C268 File Offset: 0x0001A468
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x0600082C RID: 2092 RVA: 0x0001C280 File Offset: 0x0001A480
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x0600082D RID: 2093 RVA: 0x0001C298 File Offset: 0x0001A498
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x0600082E RID: 2094 RVA: 0x0001C2B0 File Offset: 0x0001A4B0
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x0600082F RID: 2095 RVA: 0x0001C2C8 File Offset: 0x0001A4C8
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06000830 RID: 2096 RVA: 0x0001C2E0 File Offset: 0x0001A4E0
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06000831 RID: 2097 RVA: 0x0001C2EC File Offset: 0x0001A4EC
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06000832 RID: 2098 RVA: 0x0001C303 File Offset: 0x0001A503
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06000833 RID: 2099 RVA: 0x0001C30C File Offset: 0x0001A50C
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06000834 RID: 2100 RVA: 0x0001C318 File Offset: 0x0001A518
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06000835 RID: 2101 RVA: 0x0001C32F File Offset: 0x0001A52F
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06000836 RID: 2102 RVA: 0x0001C337 File Offset: 0x0001A537
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06000837 RID: 2103 RVA: 0x0001C33F File Offset: 0x0001A53F
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06000838 RID: 2104 RVA: 0x0001C348 File Offset: 0x0001A548
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06000839 RID: 2105 RVA: 0x0001C35F File Offset: 0x0001A55F
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x0600083A RID: 2106 RVA: 0x0001C368 File Offset: 0x0001A568
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x0600083B RID: 2107 RVA: 0x0001C37F File Offset: 0x0001A57F
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x0600083C RID: 2108 RVA: 0x0001C388 File Offset: 0x0001A588
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x0600083D RID: 2109 RVA: 0x0001C3A0 File Offset: 0x0001A5A0
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x0600083E RID: 2110 RVA: 0x0001C3B8 File Offset: 0x0001A5B8
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000054 RID: 84
		public struct Columns
		{
			// Token: 0x040001BD RID: 445
			public static string IdNhanvien = "id_nhanvien";

			// Token: 0x040001BE RID: 446
			public static string MaNhanvien = "ma_nhanvien";

			// Token: 0x040001BF RID: 447
			public static string TenNhanvien = "ten_nhanvien";

			// Token: 0x040001C0 RID: 448
			public static string IdPhong = "id_phong";

			// Token: 0x040001C1 RID: 449
			public static string IdKhoa = "id_khoa";

			// Token: 0x040001C2 RID: 450
			public static string MaLoainhanvien = "ma_loainhanvien";

			// Token: 0x040001C3 RID: 451
			public static string UserName = "user_name";

			// Token: 0x040001C4 RID: 452
			public static string TrangThai = "trang_thai";

			// Token: 0x040001C5 RID: 453
			public static string MotaThem = "mota_them";

			// Token: 0x040001C6 RID: 454
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x040001C7 RID: 455
			public static string NgayTao = "ngay_tao";

			// Token: 0x040001C8 RID: 456
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x040001C9 RID: 457
			public static string NgaySua = "ngay_sua";

			// Token: 0x040001CA RID: 458
			public static string SttHthi = "stt_hthi";
		}
	}
}
