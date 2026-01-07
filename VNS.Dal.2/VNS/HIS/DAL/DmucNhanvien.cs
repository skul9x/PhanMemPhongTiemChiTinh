using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200006B RID: 107
	[Serializable]
	public class DmucNhanvien : ActiveRecord<DmucNhanvien>, IActiveRecord, IRecordBase
	{
		// Token: 0x06000A61 RID: 2657 RVA: 0x00022D28 File Offset: 0x00020F28
		public DmucNhanvien()
		{
			DmucNhanvien.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06000A62 RID: 2658 RVA: 0x00022D47 File Offset: 0x00020F47
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06000A63 RID: 2659 RVA: 0x00022D54 File Offset: 0x00020F54
		public DmucNhanvien(bool useDatabaseDefaults)
		{
			DmucNhanvien.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06000A64 RID: 2660 RVA: 0x00022D86 File Offset: 0x00020F86
		public DmucNhanvien(object keyID)
		{
			DmucNhanvien.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06000A65 RID: 2661 RVA: 0x00022DA6 File Offset: 0x00020FA6
		public DmucNhanvien(string columnName, object columnValue)
		{
			DmucNhanvien.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06000A66 RID: 2662 RVA: 0x00022DC7 File Offset: 0x00020FC7
		protected static void SetSQLProps()
		{
			DmucNhanvien.GetTableSchema();
		}

		// Token: 0x06000A67 RID: 2663 RVA: 0x00022DD0 File Offset: 0x00020FD0
		public static Query CreateQuery()
		{
			return new Query(DmucNhanvien.Schema);
		}

		// Token: 0x17000361 RID: 865
		// (get) Token: 0x06000A68 RID: 2664 RVA: 0x00022DEC File Offset: 0x00020FEC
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

		// Token: 0x06000A69 RID: 2665 RVA: 0x00022E18 File Offset: 0x00021018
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
				TableSchema.TableColumn tableColumn15 = new TableSchema.TableColumn(table);
				tableColumn15.ColumnName = "ma_chungchi";
				tableColumn15.DataType = DbType.String;
				tableColumn15.MaxLength = 50;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = true;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				tableColumn15.DefaultSetting = "";
				tableColumn15.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn15);
				RecordBase<DmucNhanvien>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("dmuc_nhanvien", table);
			}
		}

		// Token: 0x17000362 RID: 866
		// (get) Token: 0x06000A6A RID: 2666 RVA: 0x000235BC File Offset: 0x000217BC
		// (set) Token: 0x06000A6B RID: 2667 RVA: 0x000235D9 File Offset: 0x000217D9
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

		// Token: 0x17000363 RID: 867
		// (get) Token: 0x06000A6C RID: 2668 RVA: 0x000235F0 File Offset: 0x000217F0
		// (set) Token: 0x06000A6D RID: 2669 RVA: 0x0002360D File Offset: 0x0002180D
		[Bindable(true)]
		[XmlAttribute("MaNhanvien")]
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

		// Token: 0x17000364 RID: 868
		// (get) Token: 0x06000A6E RID: 2670 RVA: 0x00023620 File Offset: 0x00021820
		// (set) Token: 0x06000A6F RID: 2671 RVA: 0x0002363D File Offset: 0x0002183D
		[XmlAttribute("TenNhanvien")]
		[Bindable(true)]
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

		// Token: 0x17000365 RID: 869
		// (get) Token: 0x06000A70 RID: 2672 RVA: 0x00023650 File Offset: 0x00021850
		// (set) Token: 0x06000A71 RID: 2673 RVA: 0x0002366D File Offset: 0x0002186D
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

		// Token: 0x17000366 RID: 870
		// (get) Token: 0x06000A72 RID: 2674 RVA: 0x00023684 File Offset: 0x00021884
		// (set) Token: 0x06000A73 RID: 2675 RVA: 0x000236A1 File Offset: 0x000218A1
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

		// Token: 0x17000367 RID: 871
		// (get) Token: 0x06000A74 RID: 2676 RVA: 0x000236B8 File Offset: 0x000218B8
		// (set) Token: 0x06000A75 RID: 2677 RVA: 0x000236D5 File Offset: 0x000218D5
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

		// Token: 0x17000368 RID: 872
		// (get) Token: 0x06000A76 RID: 2678 RVA: 0x000236E8 File Offset: 0x000218E8
		// (set) Token: 0x06000A77 RID: 2679 RVA: 0x00023705 File Offset: 0x00021905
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

		// Token: 0x17000369 RID: 873
		// (get) Token: 0x06000A78 RID: 2680 RVA: 0x00023718 File Offset: 0x00021918
		// (set) Token: 0x06000A79 RID: 2681 RVA: 0x00023735 File Offset: 0x00021935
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

		// Token: 0x1700036A RID: 874
		// (get) Token: 0x06000A7A RID: 2682 RVA: 0x0002374C File Offset: 0x0002194C
		// (set) Token: 0x06000A7B RID: 2683 RVA: 0x00023769 File Offset: 0x00021969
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

		// Token: 0x1700036B RID: 875
		// (get) Token: 0x06000A7C RID: 2684 RVA: 0x0002377C File Offset: 0x0002197C
		// (set) Token: 0x06000A7D RID: 2685 RVA: 0x00023799 File Offset: 0x00021999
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

		// Token: 0x1700036C RID: 876
		// (get) Token: 0x06000A7E RID: 2686 RVA: 0x000237AC File Offset: 0x000219AC
		// (set) Token: 0x06000A7F RID: 2687 RVA: 0x000237C9 File Offset: 0x000219C9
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

		// Token: 0x1700036D RID: 877
		// (get) Token: 0x06000A80 RID: 2688 RVA: 0x000237E0 File Offset: 0x000219E0
		// (set) Token: 0x06000A81 RID: 2689 RVA: 0x000237FD File Offset: 0x000219FD
		[Bindable(true)]
		[XmlAttribute("NguoiSua")]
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

		// Token: 0x1700036E RID: 878
		// (get) Token: 0x06000A82 RID: 2690 RVA: 0x00023810 File Offset: 0x00021A10
		// (set) Token: 0x06000A83 RID: 2691 RVA: 0x0002382D File Offset: 0x00021A2D
		[Bindable(true)]
		[XmlAttribute("NgaySua")]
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

		// Token: 0x1700036F RID: 879
		// (get) Token: 0x06000A84 RID: 2692 RVA: 0x00023844 File Offset: 0x00021A44
		// (set) Token: 0x06000A85 RID: 2693 RVA: 0x00023861 File Offset: 0x00021A61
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

		// Token: 0x17000370 RID: 880
		// (get) Token: 0x06000A86 RID: 2694 RVA: 0x00023878 File Offset: 0x00021A78
		// (set) Token: 0x06000A87 RID: 2695 RVA: 0x00023895 File Offset: 0x00021A95
		[XmlAttribute("MaChungchi")]
		[Bindable(true)]
		public string MaChungchi
		{
			get
			{
				return base.GetColumnValue<string>(DmucNhanvien.Columns.MaChungchi);
			}
			set
			{
				base.SetColumnValue(DmucNhanvien.Columns.MaChungchi, value);
			}
		}

		// Token: 0x06000A88 RID: 2696 RVA: 0x000238A8 File Offset: 0x00021AA8
		public static void Insert(string varMaNhanvien, string varTenNhanvien, short varIdPhong, int? varIdKhoa, string varMaLoainhanvien, string varUserName, byte? varTrangThai, string varMotaThem, string varNguoiTao, DateTime? varNgayTao, string varNguoiSua, DateTime? varNgaySua, int? varSttHthi, string varMaChungchi)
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
			dmucNhanvien.MaChungchi = varMaChungchi;
			if (HttpContext.Current != null)
			{
				dmucNhanvien.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucNhanvien.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06000A89 RID: 2697 RVA: 0x00023978 File Offset: 0x00021B78
		public static void Update(short varIdNhanvien, string varMaNhanvien, string varTenNhanvien, short varIdPhong, int? varIdKhoa, string varMaLoainhanvien, string varUserName, byte? varTrangThai, string varMotaThem, string varNguoiTao, DateTime? varNgayTao, string varNguoiSua, DateTime? varNgaySua, int? varSttHthi, string varMaChungchi)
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
			dmucNhanvien.MaChungchi = varMaChungchi;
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

		// Token: 0x17000371 RID: 881
		// (get) Token: 0x06000A8A RID: 2698 RVA: 0x00023A58 File Offset: 0x00021C58
		public static TableSchema.TableColumn IdNhanvienColumn
		{
			get
			{
				return DmucNhanvien.Schema.Columns[0];
			}
		}

		// Token: 0x17000372 RID: 882
		// (get) Token: 0x06000A8B RID: 2699 RVA: 0x00023A7C File Offset: 0x00021C7C
		public static TableSchema.TableColumn MaNhanvienColumn
		{
			get
			{
				return DmucNhanvien.Schema.Columns[1];
			}
		}

		// Token: 0x17000373 RID: 883
		// (get) Token: 0x06000A8C RID: 2700 RVA: 0x00023AA0 File Offset: 0x00021CA0
		public static TableSchema.TableColumn TenNhanvienColumn
		{
			get
			{
				return DmucNhanvien.Schema.Columns[2];
			}
		}

		// Token: 0x17000374 RID: 884
		// (get) Token: 0x06000A8D RID: 2701 RVA: 0x00023AC4 File Offset: 0x00021CC4
		public static TableSchema.TableColumn IdPhongColumn
		{
			get
			{
				return DmucNhanvien.Schema.Columns[3];
			}
		}

		// Token: 0x17000375 RID: 885
		// (get) Token: 0x06000A8E RID: 2702 RVA: 0x00023AE8 File Offset: 0x00021CE8
		public static TableSchema.TableColumn IdKhoaColumn
		{
			get
			{
				return DmucNhanvien.Schema.Columns[4];
			}
		}

		// Token: 0x17000376 RID: 886
		// (get) Token: 0x06000A8F RID: 2703 RVA: 0x00023B0C File Offset: 0x00021D0C
		public static TableSchema.TableColumn MaLoainhanvienColumn
		{
			get
			{
				return DmucNhanvien.Schema.Columns[5];
			}
		}

		// Token: 0x17000377 RID: 887
		// (get) Token: 0x06000A90 RID: 2704 RVA: 0x00023B30 File Offset: 0x00021D30
		public static TableSchema.TableColumn UserNameColumn
		{
			get
			{
				return DmucNhanvien.Schema.Columns[6];
			}
		}

		// Token: 0x17000378 RID: 888
		// (get) Token: 0x06000A91 RID: 2705 RVA: 0x00023B54 File Offset: 0x00021D54
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return DmucNhanvien.Schema.Columns[7];
			}
		}

		// Token: 0x17000379 RID: 889
		// (get) Token: 0x06000A92 RID: 2706 RVA: 0x00023B78 File Offset: 0x00021D78
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return DmucNhanvien.Schema.Columns[8];
			}
		}

		// Token: 0x1700037A RID: 890
		// (get) Token: 0x06000A93 RID: 2707 RVA: 0x00023B9C File Offset: 0x00021D9C
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return DmucNhanvien.Schema.Columns[9];
			}
		}

		// Token: 0x1700037B RID: 891
		// (get) Token: 0x06000A94 RID: 2708 RVA: 0x00023BC0 File Offset: 0x00021DC0
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return DmucNhanvien.Schema.Columns[10];
			}
		}

		// Token: 0x1700037C RID: 892
		// (get) Token: 0x06000A95 RID: 2709 RVA: 0x00023BE4 File Offset: 0x00021DE4
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return DmucNhanvien.Schema.Columns[11];
			}
		}

		// Token: 0x1700037D RID: 893
		// (get) Token: 0x06000A96 RID: 2710 RVA: 0x00023C08 File Offset: 0x00021E08
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return DmucNhanvien.Schema.Columns[12];
			}
		}

		// Token: 0x1700037E RID: 894
		// (get) Token: 0x06000A97 RID: 2711 RVA: 0x00023C2C File Offset: 0x00021E2C
		public static TableSchema.TableColumn SttHthiColumn
		{
			get
			{
				return DmucNhanvien.Schema.Columns[13];
			}
		}

		// Token: 0x1700037F RID: 895
		// (get) Token: 0x06000A98 RID: 2712 RVA: 0x00023C50 File Offset: 0x00021E50
		public static TableSchema.TableColumn MaChungchiColumn
		{
			get
			{
				return DmucNhanvien.Schema.Columns[14];
			}
		}

		// Token: 0x06000A99 RID: 2713 RVA: 0x00023C74 File Offset: 0x00021E74
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06000A9A RID: 2714 RVA: 0x00023C8C File Offset: 0x00021E8C
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06000A9B RID: 2715 RVA: 0x00023CA4 File Offset: 0x00021EA4
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06000A9C RID: 2716 RVA: 0x00023CAC File Offset: 0x00021EAC
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000A9D RID: 2717 RVA: 0x00023CB5 File Offset: 0x00021EB5
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000A9E RID: 2718 RVA: 0x00023CBE File Offset: 0x00021EBE
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000A9F RID: 2719 RVA: 0x00023CC8 File Offset: 0x00021EC8
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06000AA0 RID: 2720 RVA: 0x00023CE0 File Offset: 0x00021EE0
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06000AA1 RID: 2721 RVA: 0x00023CF8 File Offset: 0x00021EF8
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06000AA2 RID: 2722 RVA: 0x00023D10 File Offset: 0x00021F10
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06000AA3 RID: 2723 RVA: 0x00023D28 File Offset: 0x00021F28
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06000AA4 RID: 2724 RVA: 0x00023D40 File Offset: 0x00021F40
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06000AA5 RID: 2725 RVA: 0x00023D57 File Offset: 0x00021F57
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06000AA6 RID: 2726 RVA: 0x00023D5F File Offset: 0x00021F5F
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06000AA7 RID: 2727 RVA: 0x00023D67 File Offset: 0x00021F67
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06000AA8 RID: 2728 RVA: 0x00023D70 File Offset: 0x00021F70
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06000AA9 RID: 2729 RVA: 0x00023D88 File Offset: 0x00021F88
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06000AAA RID: 2730 RVA: 0x00023DA0 File Offset: 0x00021FA0
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06000AAB RID: 2731 RVA: 0x00023DB8 File Offset: 0x00021FB8
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06000AAC RID: 2732 RVA: 0x00023DCF File Offset: 0x00021FCF
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06000AAD RID: 2733 RVA: 0x00023DDC File Offset: 0x00021FDC
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06000AAE RID: 2734 RVA: 0x00023DF4 File Offset: 0x00021FF4
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06000AAF RID: 2735 RVA: 0x00023E0C File Offset: 0x0002200C
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06000AB0 RID: 2736 RVA: 0x00023E24 File Offset: 0x00022024
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06000AB1 RID: 2737 RVA: 0x00023E3C File Offset: 0x0002203C
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06000AB2 RID: 2738 RVA: 0x00023E54 File Offset: 0x00022054
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06000AB3 RID: 2739 RVA: 0x00023E60 File Offset: 0x00022060
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06000AB4 RID: 2740 RVA: 0x00023E77 File Offset: 0x00022077
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06000AB5 RID: 2741 RVA: 0x00023E80 File Offset: 0x00022080
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06000AB6 RID: 2742 RVA: 0x00023E8C File Offset: 0x0002208C
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06000AB7 RID: 2743 RVA: 0x00023EA3 File Offset: 0x000220A3
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06000AB8 RID: 2744 RVA: 0x00023EAB File Offset: 0x000220AB
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06000AB9 RID: 2745 RVA: 0x00023EB3 File Offset: 0x000220B3
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06000ABA RID: 2746 RVA: 0x00023EBC File Offset: 0x000220BC
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06000ABB RID: 2747 RVA: 0x00023ED3 File Offset: 0x000220D3
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06000ABC RID: 2748 RVA: 0x00023EDC File Offset: 0x000220DC
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06000ABD RID: 2749 RVA: 0x00023EF3 File Offset: 0x000220F3
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06000ABE RID: 2750 RVA: 0x00023EFC File Offset: 0x000220FC
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06000ABF RID: 2751 RVA: 0x00023F14 File Offset: 0x00022114
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06000AC0 RID: 2752 RVA: 0x00023F2C File Offset: 0x0002212C
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x0200006C RID: 108
		public struct Columns
		{
			// Token: 0x04000246 RID: 582
			public static string IdNhanvien = "id_nhanvien";

			// Token: 0x04000247 RID: 583
			public static string MaNhanvien = "ma_nhanvien";

			// Token: 0x04000248 RID: 584
			public static string TenNhanvien = "ten_nhanvien";

			// Token: 0x04000249 RID: 585
			public static string IdPhong = "id_phong";

			// Token: 0x0400024A RID: 586
			public static string IdKhoa = "id_khoa";

			// Token: 0x0400024B RID: 587
			public static string MaLoainhanvien = "ma_loainhanvien";

			// Token: 0x0400024C RID: 588
			public static string UserName = "user_name";

			// Token: 0x0400024D RID: 589
			public static string TrangThai = "trang_thai";

			// Token: 0x0400024E RID: 590
			public static string MotaThem = "mota_them";

			// Token: 0x0400024F RID: 591
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000250 RID: 592
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000251 RID: 593
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000252 RID: 594
			public static string NgaySua = "ngay_sua";

			// Token: 0x04000253 RID: 595
			public static string SttHthi = "stt_hthi";

			// Token: 0x04000254 RID: 596
			public static string MaChungchi = "ma_chungchi";
		}
	}
}
