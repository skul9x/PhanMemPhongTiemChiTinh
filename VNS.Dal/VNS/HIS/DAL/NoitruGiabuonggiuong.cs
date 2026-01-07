using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000F7 RID: 247
	[Serializable]
	public class NoitruGiabuonggiuong : ActiveRecord<NoitruGiabuonggiuong>, IActiveRecord, IRecordBase
	{
		// Token: 0x06002011 RID: 8209 RVA: 0x00079B0C File Offset: 0x00077D0C
		public NoitruGiabuonggiuong()
		{
			NoitruGiabuonggiuong.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06002012 RID: 8210 RVA: 0x00079B2B File Offset: 0x00077D2B
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06002013 RID: 8211 RVA: 0x00079B38 File Offset: 0x00077D38
		public NoitruGiabuonggiuong(bool useDatabaseDefaults)
		{
			NoitruGiabuonggiuong.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06002014 RID: 8212 RVA: 0x00079B6A File Offset: 0x00077D6A
		public NoitruGiabuonggiuong(object keyID)
		{
			NoitruGiabuonggiuong.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06002015 RID: 8213 RVA: 0x00079B8A File Offset: 0x00077D8A
		public NoitruGiabuonggiuong(string columnName, object columnValue)
		{
			NoitruGiabuonggiuong.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06002016 RID: 8214 RVA: 0x00079BAB File Offset: 0x00077DAB
		protected static void SetSQLProps()
		{
			NoitruGiabuonggiuong.GetTableSchema();
		}

		// Token: 0x06002017 RID: 8215 RVA: 0x00079BB4 File Offset: 0x00077DB4
		public static Query CreateQuery()
		{
			return new Query(NoitruGiabuonggiuong.Schema);
		}

		// Token: 0x17000C48 RID: 3144
		// (get) Token: 0x06002018 RID: 8216 RVA: 0x00079BD0 File Offset: 0x00077DD0
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<NoitruGiabuonggiuong>.BaseSchema == null)
				{
					NoitruGiabuonggiuong.SetSQLProps();
				}
				return RecordBase<NoitruGiabuonggiuong>.BaseSchema;
			}
		}

		// Token: 0x06002019 RID: 8217 RVA: 0x00079BFC File Offset: 0x00077DFC
		private static void GetTableSchema()
		{
			if (!RecordBase<NoitruGiabuonggiuong>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("noitru_giabuonggiuong", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_gia";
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
				tableColumn2.ColumnName = "ma_gia";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 10;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "ten_gia";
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
				tableColumn4.ColumnName = "gia_dichvu";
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
				tableColumn5.ColumnName = "gia_bhyt";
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
				tableColumn6.ColumnName = "gia_khac";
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
				tableColumn7.ColumnName = "phuthu_dungtuyen";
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
				tableColumn8.ColumnName = "phuthu_traituyen";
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
				tableColumn9.ColumnName = "stt_hthi";
				tableColumn9.DataType = DbType.Int16;
				tableColumn9.MaxLength = 0;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = false;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "((0))";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "nhom_baocao";
				tableColumn10.DataType = DbType.String;
				tableColumn10.MaxLength = 20;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "trang_thai";
				tableColumn11.DataType = DbType.Byte;
				tableColumn11.MaxLength = 0;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = false;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "nguoi_tao";
				tableColumn12.DataType = DbType.String;
				tableColumn12.MaxLength = 30;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = false;
				tableColumn12.IsPrimaryKey = false;
				tableColumn12.IsForeignKey = false;
				tableColumn12.IsReadOnly = false;
				tableColumn12.DefaultSetting = "";
				tableColumn12.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn12);
				TableSchema.TableColumn tableColumn13 = new TableSchema.TableColumn(table);
				tableColumn13.ColumnName = "ngay_tao";
				tableColumn13.DataType = DbType.DateTime;
				tableColumn13.MaxLength = 0;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = false;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				tableColumn13.DefaultSetting = "";
				tableColumn13.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "nguoi_sua";
				tableColumn14.DataType = DbType.String;
				tableColumn14.MaxLength = 30;
				tableColumn14.AutoIncrement = false;
				tableColumn14.IsNullable = true;
				tableColumn14.IsPrimaryKey = false;
				tableColumn14.IsForeignKey = false;
				tableColumn14.IsReadOnly = false;
				tableColumn14.DefaultSetting = "";
				tableColumn14.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn14);
				TableSchema.TableColumn tableColumn15 = new TableSchema.TableColumn(table);
				tableColumn15.ColumnName = "ngay_sua";
				tableColumn15.DataType = DbType.DateTime;
				tableColumn15.MaxLength = 0;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = true;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				tableColumn15.DefaultSetting = "";
				tableColumn15.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn15);
				RecordBase<NoitruGiabuonggiuong>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("noitru_giabuonggiuong", table);
			}
		}

		// Token: 0x17000C49 RID: 3145
		// (get) Token: 0x0600201A RID: 8218 RVA: 0x0007A398 File Offset: 0x00078598
		// (set) Token: 0x0600201B RID: 8219 RVA: 0x0007A3B5 File Offset: 0x000785B5
		[XmlAttribute("IdGia")]
		[Bindable(true)]
		public short IdGia
		{
			get
			{
				return base.GetColumnValue<short>(NoitruGiabuonggiuong.Columns.IdGia);
			}
			set
			{
				base.SetColumnValue(NoitruGiabuonggiuong.Columns.IdGia, value);
			}
		}

		// Token: 0x17000C4A RID: 3146
		// (get) Token: 0x0600201C RID: 8220 RVA: 0x0007A3CC File Offset: 0x000785CC
		// (set) Token: 0x0600201D RID: 8221 RVA: 0x0007A3E9 File Offset: 0x000785E9
		[XmlAttribute("MaGia")]
		[Bindable(true)]
		public string MaGia
		{
			get
			{
				return base.GetColumnValue<string>(NoitruGiabuonggiuong.Columns.MaGia);
			}
			set
			{
				base.SetColumnValue(NoitruGiabuonggiuong.Columns.MaGia, value);
			}
		}

		// Token: 0x17000C4B RID: 3147
		// (get) Token: 0x0600201E RID: 8222 RVA: 0x0007A3FC File Offset: 0x000785FC
		// (set) Token: 0x0600201F RID: 8223 RVA: 0x0007A419 File Offset: 0x00078619
		[XmlAttribute("TenGia")]
		[Bindable(true)]
		public string TenGia
		{
			get
			{
				return base.GetColumnValue<string>(NoitruGiabuonggiuong.Columns.TenGia);
			}
			set
			{
				base.SetColumnValue(NoitruGiabuonggiuong.Columns.TenGia, value);
			}
		}

		// Token: 0x17000C4C RID: 3148
		// (get) Token: 0x06002020 RID: 8224 RVA: 0x0007A42C File Offset: 0x0007862C
		// (set) Token: 0x06002021 RID: 8225 RVA: 0x0007A449 File Offset: 0x00078649
		[Bindable(true)]
		[XmlAttribute("GiaDichvu")]
		public decimal GiaDichvu
		{
			get
			{
				return base.GetColumnValue<decimal>(NoitruGiabuonggiuong.Columns.GiaDichvu);
			}
			set
			{
				base.SetColumnValue(NoitruGiabuonggiuong.Columns.GiaDichvu, value);
			}
		}

		// Token: 0x17000C4D RID: 3149
		// (get) Token: 0x06002022 RID: 8226 RVA: 0x0007A460 File Offset: 0x00078660
		// (set) Token: 0x06002023 RID: 8227 RVA: 0x0007A47D File Offset: 0x0007867D
		[XmlAttribute("GiaBhyt")]
		[Bindable(true)]
		public decimal GiaBhyt
		{
			get
			{
				return base.GetColumnValue<decimal>(NoitruGiabuonggiuong.Columns.GiaBhyt);
			}
			set
			{
				base.SetColumnValue(NoitruGiabuonggiuong.Columns.GiaBhyt, value);
			}
		}

		// Token: 0x17000C4E RID: 3150
		// (get) Token: 0x06002024 RID: 8228 RVA: 0x0007A494 File Offset: 0x00078694
		// (set) Token: 0x06002025 RID: 8229 RVA: 0x0007A4B1 File Offset: 0x000786B1
		[XmlAttribute("GiaKhac")]
		[Bindable(true)]
		public decimal GiaKhac
		{
			get
			{
				return base.GetColumnValue<decimal>(NoitruGiabuonggiuong.Columns.GiaKhac);
			}
			set
			{
				base.SetColumnValue(NoitruGiabuonggiuong.Columns.GiaKhac, value);
			}
		}

		// Token: 0x17000C4F RID: 3151
		// (get) Token: 0x06002026 RID: 8230 RVA: 0x0007A4C8 File Offset: 0x000786C8
		// (set) Token: 0x06002027 RID: 8231 RVA: 0x0007A4E5 File Offset: 0x000786E5
		[Bindable(true)]
		[XmlAttribute("PhuthuDungtuyen")]
		public decimal PhuthuDungtuyen
		{
			get
			{
				return base.GetColumnValue<decimal>(NoitruGiabuonggiuong.Columns.PhuthuDungtuyen);
			}
			set
			{
				base.SetColumnValue(NoitruGiabuonggiuong.Columns.PhuthuDungtuyen, value);
			}
		}

		// Token: 0x17000C50 RID: 3152
		// (get) Token: 0x06002028 RID: 8232 RVA: 0x0007A4FC File Offset: 0x000786FC
		// (set) Token: 0x06002029 RID: 8233 RVA: 0x0007A519 File Offset: 0x00078719
		[XmlAttribute("PhuthuTraituyen")]
		[Bindable(true)]
		public decimal PhuthuTraituyen
		{
			get
			{
				return base.GetColumnValue<decimal>(NoitruGiabuonggiuong.Columns.PhuthuTraituyen);
			}
			set
			{
				base.SetColumnValue(NoitruGiabuonggiuong.Columns.PhuthuTraituyen, value);
			}
		}

		// Token: 0x17000C51 RID: 3153
		// (get) Token: 0x0600202A RID: 8234 RVA: 0x0007A530 File Offset: 0x00078730
		// (set) Token: 0x0600202B RID: 8235 RVA: 0x0007A54D File Offset: 0x0007874D
		[Bindable(true)]
		[XmlAttribute("SttHthi")]
		public short SttHthi
		{
			get
			{
				return base.GetColumnValue<short>(NoitruGiabuonggiuong.Columns.SttHthi);
			}
			set
			{
				base.SetColumnValue(NoitruGiabuonggiuong.Columns.SttHthi, value);
			}
		}

		// Token: 0x17000C52 RID: 3154
		// (get) Token: 0x0600202C RID: 8236 RVA: 0x0007A564 File Offset: 0x00078764
		// (set) Token: 0x0600202D RID: 8237 RVA: 0x0007A581 File Offset: 0x00078781
		[Bindable(true)]
		[XmlAttribute("NhomBaocao")]
		public string NhomBaocao
		{
			get
			{
				return base.GetColumnValue<string>(NoitruGiabuonggiuong.Columns.NhomBaocao);
			}
			set
			{
				base.SetColumnValue(NoitruGiabuonggiuong.Columns.NhomBaocao, value);
			}
		}

		// Token: 0x17000C53 RID: 3155
		// (get) Token: 0x0600202E RID: 8238 RVA: 0x0007A594 File Offset: 0x00078794
		// (set) Token: 0x0600202F RID: 8239 RVA: 0x0007A5B1 File Offset: 0x000787B1
		[XmlAttribute("TrangThai")]
		[Bindable(true)]
		public byte TrangThai
		{
			get
			{
				return base.GetColumnValue<byte>(NoitruGiabuonggiuong.Columns.TrangThai);
			}
			set
			{
				base.SetColumnValue(NoitruGiabuonggiuong.Columns.TrangThai, value);
			}
		}

		// Token: 0x17000C54 RID: 3156
		// (get) Token: 0x06002030 RID: 8240 RVA: 0x0007A5C8 File Offset: 0x000787C8
		// (set) Token: 0x06002031 RID: 8241 RVA: 0x0007A5E5 File Offset: 0x000787E5
		[Bindable(true)]
		[XmlAttribute("NguoiTao")]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(NoitruGiabuonggiuong.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(NoitruGiabuonggiuong.Columns.NguoiTao, value);
			}
		}

		// Token: 0x17000C55 RID: 3157
		// (get) Token: 0x06002032 RID: 8242 RVA: 0x0007A5F8 File Offset: 0x000787F8
		// (set) Token: 0x06002033 RID: 8243 RVA: 0x0007A615 File Offset: 0x00078815
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
		public DateTime NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime>(NoitruGiabuonggiuong.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(NoitruGiabuonggiuong.Columns.NgayTao, value);
			}
		}

		// Token: 0x17000C56 RID: 3158
		// (get) Token: 0x06002034 RID: 8244 RVA: 0x0007A62C File Offset: 0x0007882C
		// (set) Token: 0x06002035 RID: 8245 RVA: 0x0007A649 File Offset: 0x00078849
		[XmlAttribute("NguoiSua")]
		[Bindable(true)]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(NoitruGiabuonggiuong.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(NoitruGiabuonggiuong.Columns.NguoiSua, value);
			}
		}

		// Token: 0x17000C57 RID: 3159
		// (get) Token: 0x06002036 RID: 8246 RVA: 0x0007A65C File Offset: 0x0007885C
		// (set) Token: 0x06002037 RID: 8247 RVA: 0x0007A679 File Offset: 0x00078879
		[XmlAttribute("NgaySua")]
		[Bindable(true)]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(NoitruGiabuonggiuong.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(NoitruGiabuonggiuong.Columns.NgaySua, value);
			}
		}

		// Token: 0x06002038 RID: 8248 RVA: 0x0007A690 File Offset: 0x00078890
		public static void Insert(string varMaGia, string varTenGia, decimal varGiaDichvu, decimal varGiaBhyt, decimal varGiaKhac, decimal varPhuthuDungtuyen, decimal varPhuthuTraituyen, short varSttHthi, string varNhomBaocao, byte varTrangThai, string varNguoiTao, DateTime varNgayTao, string varNguoiSua, DateTime? varNgaySua)
		{
			NoitruGiabuonggiuong noitruGiabuonggiuong = new NoitruGiabuonggiuong();
			noitruGiabuonggiuong.MaGia = varMaGia;
			noitruGiabuonggiuong.TenGia = varTenGia;
			noitruGiabuonggiuong.GiaDichvu = varGiaDichvu;
			noitruGiabuonggiuong.GiaBhyt = varGiaBhyt;
			noitruGiabuonggiuong.GiaKhac = varGiaKhac;
			noitruGiabuonggiuong.PhuthuDungtuyen = varPhuthuDungtuyen;
			noitruGiabuonggiuong.PhuthuTraituyen = varPhuthuTraituyen;
			noitruGiabuonggiuong.SttHthi = varSttHthi;
			noitruGiabuonggiuong.NhomBaocao = varNhomBaocao;
			noitruGiabuonggiuong.TrangThai = varTrangThai;
			noitruGiabuonggiuong.NguoiTao = varNguoiTao;
			noitruGiabuonggiuong.NgayTao = varNgayTao;
			noitruGiabuonggiuong.NguoiSua = varNguoiSua;
			noitruGiabuonggiuong.NgaySua = varNgaySua;
			if (HttpContext.Current != null)
			{
				noitruGiabuonggiuong.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				noitruGiabuonggiuong.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06002039 RID: 8249 RVA: 0x0007A760 File Offset: 0x00078960
		public static void Update(short varIdGia, string varMaGia, string varTenGia, decimal varGiaDichvu, decimal varGiaBhyt, decimal varGiaKhac, decimal varPhuthuDungtuyen, decimal varPhuthuTraituyen, short varSttHthi, string varNhomBaocao, byte varTrangThai, string varNguoiTao, DateTime varNgayTao, string varNguoiSua, DateTime? varNgaySua)
		{
			NoitruGiabuonggiuong noitruGiabuonggiuong = new NoitruGiabuonggiuong();
			noitruGiabuonggiuong.IdGia = varIdGia;
			noitruGiabuonggiuong.MaGia = varMaGia;
			noitruGiabuonggiuong.TenGia = varTenGia;
			noitruGiabuonggiuong.GiaDichvu = varGiaDichvu;
			noitruGiabuonggiuong.GiaBhyt = varGiaBhyt;
			noitruGiabuonggiuong.GiaKhac = varGiaKhac;
			noitruGiabuonggiuong.PhuthuDungtuyen = varPhuthuDungtuyen;
			noitruGiabuonggiuong.PhuthuTraituyen = varPhuthuTraituyen;
			noitruGiabuonggiuong.SttHthi = varSttHthi;
			noitruGiabuonggiuong.NhomBaocao = varNhomBaocao;
			noitruGiabuonggiuong.TrangThai = varTrangThai;
			noitruGiabuonggiuong.NguoiTao = varNguoiTao;
			noitruGiabuonggiuong.NgayTao = varNgayTao;
			noitruGiabuonggiuong.NguoiSua = varNguoiSua;
			noitruGiabuonggiuong.NgaySua = varNgaySua;
			noitruGiabuonggiuong.IsNew = false;
			if (HttpContext.Current != null)
			{
				noitruGiabuonggiuong.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				noitruGiabuonggiuong.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000C58 RID: 3160
		// (get) Token: 0x0600203A RID: 8250 RVA: 0x0007A840 File Offset: 0x00078A40
		public static TableSchema.TableColumn IdGiaColumn
		{
			get
			{
				return NoitruGiabuonggiuong.Schema.Columns[0];
			}
		}

		// Token: 0x17000C59 RID: 3161
		// (get) Token: 0x0600203B RID: 8251 RVA: 0x0007A864 File Offset: 0x00078A64
		public static TableSchema.TableColumn MaGiaColumn
		{
			get
			{
				return NoitruGiabuonggiuong.Schema.Columns[1];
			}
		}

		// Token: 0x17000C5A RID: 3162
		// (get) Token: 0x0600203C RID: 8252 RVA: 0x0007A888 File Offset: 0x00078A88
		public static TableSchema.TableColumn TenGiaColumn
		{
			get
			{
				return NoitruGiabuonggiuong.Schema.Columns[2];
			}
		}

		// Token: 0x17000C5B RID: 3163
		// (get) Token: 0x0600203D RID: 8253 RVA: 0x0007A8AC File Offset: 0x00078AAC
		public static TableSchema.TableColumn GiaDichvuColumn
		{
			get
			{
				return NoitruGiabuonggiuong.Schema.Columns[3];
			}
		}

		// Token: 0x17000C5C RID: 3164
		// (get) Token: 0x0600203E RID: 8254 RVA: 0x0007A8D0 File Offset: 0x00078AD0
		public static TableSchema.TableColumn GiaBhytColumn
		{
			get
			{
				return NoitruGiabuonggiuong.Schema.Columns[4];
			}
		}

		// Token: 0x17000C5D RID: 3165
		// (get) Token: 0x0600203F RID: 8255 RVA: 0x0007A8F4 File Offset: 0x00078AF4
		public static TableSchema.TableColumn GiaKhacColumn
		{
			get
			{
				return NoitruGiabuonggiuong.Schema.Columns[5];
			}
		}

		// Token: 0x17000C5E RID: 3166
		// (get) Token: 0x06002040 RID: 8256 RVA: 0x0007A918 File Offset: 0x00078B18
		public static TableSchema.TableColumn PhuthuDungtuyenColumn
		{
			get
			{
				return NoitruGiabuonggiuong.Schema.Columns[6];
			}
		}

		// Token: 0x17000C5F RID: 3167
		// (get) Token: 0x06002041 RID: 8257 RVA: 0x0007A93C File Offset: 0x00078B3C
		public static TableSchema.TableColumn PhuthuTraituyenColumn
		{
			get
			{
				return NoitruGiabuonggiuong.Schema.Columns[7];
			}
		}

		// Token: 0x17000C60 RID: 3168
		// (get) Token: 0x06002042 RID: 8258 RVA: 0x0007A960 File Offset: 0x00078B60
		public static TableSchema.TableColumn SttHthiColumn
		{
			get
			{
				return NoitruGiabuonggiuong.Schema.Columns[8];
			}
		}

		// Token: 0x17000C61 RID: 3169
		// (get) Token: 0x06002043 RID: 8259 RVA: 0x0007A984 File Offset: 0x00078B84
		public static TableSchema.TableColumn NhomBaocaoColumn
		{
			get
			{
				return NoitruGiabuonggiuong.Schema.Columns[9];
			}
		}

		// Token: 0x17000C62 RID: 3170
		// (get) Token: 0x06002044 RID: 8260 RVA: 0x0007A9A8 File Offset: 0x00078BA8
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return NoitruGiabuonggiuong.Schema.Columns[10];
			}
		}

		// Token: 0x17000C63 RID: 3171
		// (get) Token: 0x06002045 RID: 8261 RVA: 0x0007A9CC File Offset: 0x00078BCC
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return NoitruGiabuonggiuong.Schema.Columns[11];
			}
		}

		// Token: 0x17000C64 RID: 3172
		// (get) Token: 0x06002046 RID: 8262 RVA: 0x0007A9F0 File Offset: 0x00078BF0
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return NoitruGiabuonggiuong.Schema.Columns[12];
			}
		}

		// Token: 0x17000C65 RID: 3173
		// (get) Token: 0x06002047 RID: 8263 RVA: 0x0007AA14 File Offset: 0x00078C14
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return NoitruGiabuonggiuong.Schema.Columns[13];
			}
		}

		// Token: 0x17000C66 RID: 3174
		// (get) Token: 0x06002048 RID: 8264 RVA: 0x0007AA38 File Offset: 0x00078C38
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return NoitruGiabuonggiuong.Schema.Columns[14];
			}
		}

		// Token: 0x06002049 RID: 8265 RVA: 0x0007AA5C File Offset: 0x00078C5C
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x0600204A RID: 8266 RVA: 0x0007AA74 File Offset: 0x00078C74
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x0600204B RID: 8267 RVA: 0x0007AA8C File Offset: 0x00078C8C
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x0600204C RID: 8268 RVA: 0x0007AA94 File Offset: 0x00078C94
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600204D RID: 8269 RVA: 0x0007AA9D File Offset: 0x00078C9D
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600204E RID: 8270 RVA: 0x0007AAA6 File Offset: 0x00078CA6
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600204F RID: 8271 RVA: 0x0007AAB0 File Offset: 0x00078CB0
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06002050 RID: 8272 RVA: 0x0007AAC8 File Offset: 0x00078CC8
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06002051 RID: 8273 RVA: 0x0007AAE0 File Offset: 0x00078CE0
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06002052 RID: 8274 RVA: 0x0007AAF8 File Offset: 0x00078CF8
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06002053 RID: 8275 RVA: 0x0007AB10 File Offset: 0x00078D10
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06002054 RID: 8276 RVA: 0x0007AB28 File Offset: 0x00078D28
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06002055 RID: 8277 RVA: 0x0007AB3F File Offset: 0x00078D3F
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06002056 RID: 8278 RVA: 0x0007AB47 File Offset: 0x00078D47
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06002057 RID: 8279 RVA: 0x0007AB4F File Offset: 0x00078D4F
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06002058 RID: 8280 RVA: 0x0007AB58 File Offset: 0x00078D58
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06002059 RID: 8281 RVA: 0x0007AB70 File Offset: 0x00078D70
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x0600205A RID: 8282 RVA: 0x0007AB88 File Offset: 0x00078D88
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x0600205B RID: 8283 RVA: 0x0007ABA0 File Offset: 0x00078DA0
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x0600205C RID: 8284 RVA: 0x0007ABB7 File Offset: 0x00078DB7
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x0600205D RID: 8285 RVA: 0x0007ABC4 File Offset: 0x00078DC4
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x0600205E RID: 8286 RVA: 0x0007ABDC File Offset: 0x00078DDC
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x0600205F RID: 8287 RVA: 0x0007ABF4 File Offset: 0x00078DF4
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06002060 RID: 8288 RVA: 0x0007AC0C File Offset: 0x00078E0C
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06002061 RID: 8289 RVA: 0x0007AC24 File Offset: 0x00078E24
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06002062 RID: 8290 RVA: 0x0007AC3C File Offset: 0x00078E3C
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06002063 RID: 8291 RVA: 0x0007AC48 File Offset: 0x00078E48
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06002064 RID: 8292 RVA: 0x0007AC5F File Offset: 0x00078E5F
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06002065 RID: 8293 RVA: 0x0007AC68 File Offset: 0x00078E68
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06002066 RID: 8294 RVA: 0x0007AC74 File Offset: 0x00078E74
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06002067 RID: 8295 RVA: 0x0007AC8B File Offset: 0x00078E8B
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06002068 RID: 8296 RVA: 0x0007AC93 File Offset: 0x00078E93
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06002069 RID: 8297 RVA: 0x0007AC9B File Offset: 0x00078E9B
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x0600206A RID: 8298 RVA: 0x0007ACA4 File Offset: 0x00078EA4
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x0600206B RID: 8299 RVA: 0x0007ACBB File Offset: 0x00078EBB
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x0600206C RID: 8300 RVA: 0x0007ACC4 File Offset: 0x00078EC4
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x0600206D RID: 8301 RVA: 0x0007ACDB File Offset: 0x00078EDB
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x0600206E RID: 8302 RVA: 0x0007ACE4 File Offset: 0x00078EE4
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x0600206F RID: 8303 RVA: 0x0007ACFC File Offset: 0x00078EFC
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06002070 RID: 8304 RVA: 0x0007AD14 File Offset: 0x00078F14
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020000F8 RID: 248
		public struct Columns
		{
			// Token: 0x040006C0 RID: 1728
			public static string IdGia = "id_gia";

			// Token: 0x040006C1 RID: 1729
			public static string MaGia = "ma_gia";

			// Token: 0x040006C2 RID: 1730
			public static string TenGia = "ten_gia";

			// Token: 0x040006C3 RID: 1731
			public static string GiaDichvu = "gia_dichvu";

			// Token: 0x040006C4 RID: 1732
			public static string GiaBhyt = "gia_bhyt";

			// Token: 0x040006C5 RID: 1733
			public static string GiaKhac = "gia_khac";

			// Token: 0x040006C6 RID: 1734
			public static string PhuthuDungtuyen = "phuthu_dungtuyen";

			// Token: 0x040006C7 RID: 1735
			public static string PhuthuTraituyen = "phuthu_traituyen";

			// Token: 0x040006C8 RID: 1736
			public static string SttHthi = "stt_hthi";

			// Token: 0x040006C9 RID: 1737
			public static string NhomBaocao = "nhom_baocao";

			// Token: 0x040006CA RID: 1738
			public static string TrangThai = "trang_thai";

			// Token: 0x040006CB RID: 1739
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x040006CC RID: 1740
			public static string NgayTao = "ngay_tao";

			// Token: 0x040006CD RID: 1741
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x040006CE RID: 1742
			public static string NgaySua = "ngay_sua";
		}
	}
}
