using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200017F RID: 383
	[Serializable]
	public class NoitruGiabuonggiuong : ActiveRecord<NoitruGiabuonggiuong>, IActiveRecord, IRecordBase
	{
		// Token: 0x06003396 RID: 13206 RVA: 0x000C46C0 File Offset: 0x000C28C0
		public NoitruGiabuonggiuong()
		{
			NoitruGiabuonggiuong.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06003397 RID: 13207 RVA: 0x000C46DF File Offset: 0x000C28DF
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06003398 RID: 13208 RVA: 0x000C46EC File Offset: 0x000C28EC
		public NoitruGiabuonggiuong(bool useDatabaseDefaults)
		{
			NoitruGiabuonggiuong.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06003399 RID: 13209 RVA: 0x000C471E File Offset: 0x000C291E
		public NoitruGiabuonggiuong(object keyID)
		{
			NoitruGiabuonggiuong.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x0600339A RID: 13210 RVA: 0x000C473E File Offset: 0x000C293E
		public NoitruGiabuonggiuong(string columnName, object columnValue)
		{
			NoitruGiabuonggiuong.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x0600339B RID: 13211 RVA: 0x000C475F File Offset: 0x000C295F
		protected static void SetSQLProps()
		{
			NoitruGiabuonggiuong.GetTableSchema();
		}

		// Token: 0x0600339C RID: 13212 RVA: 0x000C4768 File Offset: 0x000C2968
		public static Query CreateQuery()
		{
			return new Query(NoitruGiabuonggiuong.Schema);
		}

		// Token: 0x1700140A RID: 5130
		// (get) Token: 0x0600339D RID: 13213 RVA: 0x000C4784 File Offset: 0x000C2984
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

		// Token: 0x0600339E RID: 13214 RVA: 0x000C47B0 File Offset: 0x000C29B0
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

		// Token: 0x1700140B RID: 5131
		// (get) Token: 0x0600339F RID: 13215 RVA: 0x000C4F4C File Offset: 0x000C314C
		// (set) Token: 0x060033A0 RID: 13216 RVA: 0x000C4F69 File Offset: 0x000C3169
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

		// Token: 0x1700140C RID: 5132
		// (get) Token: 0x060033A1 RID: 13217 RVA: 0x000C4F80 File Offset: 0x000C3180
		// (set) Token: 0x060033A2 RID: 13218 RVA: 0x000C4F9D File Offset: 0x000C319D
		[Bindable(true)]
		[XmlAttribute("MaGia")]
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

		// Token: 0x1700140D RID: 5133
		// (get) Token: 0x060033A3 RID: 13219 RVA: 0x000C4FB0 File Offset: 0x000C31B0
		// (set) Token: 0x060033A4 RID: 13220 RVA: 0x000C4FCD File Offset: 0x000C31CD
		[Bindable(true)]
		[XmlAttribute("TenGia")]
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

		// Token: 0x1700140E RID: 5134
		// (get) Token: 0x060033A5 RID: 13221 RVA: 0x000C4FE0 File Offset: 0x000C31E0
		// (set) Token: 0x060033A6 RID: 13222 RVA: 0x000C4FFD File Offset: 0x000C31FD
		[XmlAttribute("GiaDichvu")]
		[Bindable(true)]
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

		// Token: 0x1700140F RID: 5135
		// (get) Token: 0x060033A7 RID: 13223 RVA: 0x000C5014 File Offset: 0x000C3214
		// (set) Token: 0x060033A8 RID: 13224 RVA: 0x000C5031 File Offset: 0x000C3231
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

		// Token: 0x17001410 RID: 5136
		// (get) Token: 0x060033A9 RID: 13225 RVA: 0x000C5048 File Offset: 0x000C3248
		// (set) Token: 0x060033AA RID: 13226 RVA: 0x000C5065 File Offset: 0x000C3265
		[Bindable(true)]
		[XmlAttribute("GiaKhac")]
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

		// Token: 0x17001411 RID: 5137
		// (get) Token: 0x060033AB RID: 13227 RVA: 0x000C507C File Offset: 0x000C327C
		// (set) Token: 0x060033AC RID: 13228 RVA: 0x000C5099 File Offset: 0x000C3299
		[XmlAttribute("PhuthuDungtuyen")]
		[Bindable(true)]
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

		// Token: 0x17001412 RID: 5138
		// (get) Token: 0x060033AD RID: 13229 RVA: 0x000C50B0 File Offset: 0x000C32B0
		// (set) Token: 0x060033AE RID: 13230 RVA: 0x000C50CD File Offset: 0x000C32CD
		[Bindable(true)]
		[XmlAttribute("PhuthuTraituyen")]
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

		// Token: 0x17001413 RID: 5139
		// (get) Token: 0x060033AF RID: 13231 RVA: 0x000C50E4 File Offset: 0x000C32E4
		// (set) Token: 0x060033B0 RID: 13232 RVA: 0x000C5101 File Offset: 0x000C3301
		[XmlAttribute("SttHthi")]
		[Bindable(true)]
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

		// Token: 0x17001414 RID: 5140
		// (get) Token: 0x060033B1 RID: 13233 RVA: 0x000C5118 File Offset: 0x000C3318
		// (set) Token: 0x060033B2 RID: 13234 RVA: 0x000C5135 File Offset: 0x000C3335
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

		// Token: 0x17001415 RID: 5141
		// (get) Token: 0x060033B3 RID: 13235 RVA: 0x000C5148 File Offset: 0x000C3348
		// (set) Token: 0x060033B4 RID: 13236 RVA: 0x000C5165 File Offset: 0x000C3365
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

		// Token: 0x17001416 RID: 5142
		// (get) Token: 0x060033B5 RID: 13237 RVA: 0x000C517C File Offset: 0x000C337C
		// (set) Token: 0x060033B6 RID: 13238 RVA: 0x000C5199 File Offset: 0x000C3399
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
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

		// Token: 0x17001417 RID: 5143
		// (get) Token: 0x060033B7 RID: 13239 RVA: 0x000C51AC File Offset: 0x000C33AC
		// (set) Token: 0x060033B8 RID: 13240 RVA: 0x000C51C9 File Offset: 0x000C33C9
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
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

		// Token: 0x17001418 RID: 5144
		// (get) Token: 0x060033B9 RID: 13241 RVA: 0x000C51E0 File Offset: 0x000C33E0
		// (set) Token: 0x060033BA RID: 13242 RVA: 0x000C51FD File Offset: 0x000C33FD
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

		// Token: 0x17001419 RID: 5145
		// (get) Token: 0x060033BB RID: 13243 RVA: 0x000C5210 File Offset: 0x000C3410
		// (set) Token: 0x060033BC RID: 13244 RVA: 0x000C522D File Offset: 0x000C342D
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

		// Token: 0x060033BD RID: 13245 RVA: 0x000C5244 File Offset: 0x000C3444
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

		// Token: 0x060033BE RID: 13246 RVA: 0x000C5314 File Offset: 0x000C3514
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

		// Token: 0x1700141A RID: 5146
		// (get) Token: 0x060033BF RID: 13247 RVA: 0x000C53F4 File Offset: 0x000C35F4
		public static TableSchema.TableColumn IdGiaColumn
		{
			get
			{
				return NoitruGiabuonggiuong.Schema.Columns[0];
			}
		}

		// Token: 0x1700141B RID: 5147
		// (get) Token: 0x060033C0 RID: 13248 RVA: 0x000C5418 File Offset: 0x000C3618
		public static TableSchema.TableColumn MaGiaColumn
		{
			get
			{
				return NoitruGiabuonggiuong.Schema.Columns[1];
			}
		}

		// Token: 0x1700141C RID: 5148
		// (get) Token: 0x060033C1 RID: 13249 RVA: 0x000C543C File Offset: 0x000C363C
		public static TableSchema.TableColumn TenGiaColumn
		{
			get
			{
				return NoitruGiabuonggiuong.Schema.Columns[2];
			}
		}

		// Token: 0x1700141D RID: 5149
		// (get) Token: 0x060033C2 RID: 13250 RVA: 0x000C5460 File Offset: 0x000C3660
		public static TableSchema.TableColumn GiaDichvuColumn
		{
			get
			{
				return NoitruGiabuonggiuong.Schema.Columns[3];
			}
		}

		// Token: 0x1700141E RID: 5150
		// (get) Token: 0x060033C3 RID: 13251 RVA: 0x000C5484 File Offset: 0x000C3684
		public static TableSchema.TableColumn GiaBhytColumn
		{
			get
			{
				return NoitruGiabuonggiuong.Schema.Columns[4];
			}
		}

		// Token: 0x1700141F RID: 5151
		// (get) Token: 0x060033C4 RID: 13252 RVA: 0x000C54A8 File Offset: 0x000C36A8
		public static TableSchema.TableColumn GiaKhacColumn
		{
			get
			{
				return NoitruGiabuonggiuong.Schema.Columns[5];
			}
		}

		// Token: 0x17001420 RID: 5152
		// (get) Token: 0x060033C5 RID: 13253 RVA: 0x000C54CC File Offset: 0x000C36CC
		public static TableSchema.TableColumn PhuthuDungtuyenColumn
		{
			get
			{
				return NoitruGiabuonggiuong.Schema.Columns[6];
			}
		}

		// Token: 0x17001421 RID: 5153
		// (get) Token: 0x060033C6 RID: 13254 RVA: 0x000C54F0 File Offset: 0x000C36F0
		public static TableSchema.TableColumn PhuthuTraituyenColumn
		{
			get
			{
				return NoitruGiabuonggiuong.Schema.Columns[7];
			}
		}

		// Token: 0x17001422 RID: 5154
		// (get) Token: 0x060033C7 RID: 13255 RVA: 0x000C5514 File Offset: 0x000C3714
		public static TableSchema.TableColumn SttHthiColumn
		{
			get
			{
				return NoitruGiabuonggiuong.Schema.Columns[8];
			}
		}

		// Token: 0x17001423 RID: 5155
		// (get) Token: 0x060033C8 RID: 13256 RVA: 0x000C5538 File Offset: 0x000C3738
		public static TableSchema.TableColumn NhomBaocaoColumn
		{
			get
			{
				return NoitruGiabuonggiuong.Schema.Columns[9];
			}
		}

		// Token: 0x17001424 RID: 5156
		// (get) Token: 0x060033C9 RID: 13257 RVA: 0x000C555C File Offset: 0x000C375C
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return NoitruGiabuonggiuong.Schema.Columns[10];
			}
		}

		// Token: 0x17001425 RID: 5157
		// (get) Token: 0x060033CA RID: 13258 RVA: 0x000C5580 File Offset: 0x000C3780
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return NoitruGiabuonggiuong.Schema.Columns[11];
			}
		}

		// Token: 0x17001426 RID: 5158
		// (get) Token: 0x060033CB RID: 13259 RVA: 0x000C55A4 File Offset: 0x000C37A4
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return NoitruGiabuonggiuong.Schema.Columns[12];
			}
		}

		// Token: 0x17001427 RID: 5159
		// (get) Token: 0x060033CC RID: 13260 RVA: 0x000C55C8 File Offset: 0x000C37C8
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return NoitruGiabuonggiuong.Schema.Columns[13];
			}
		}

		// Token: 0x17001428 RID: 5160
		// (get) Token: 0x060033CD RID: 13261 RVA: 0x000C55EC File Offset: 0x000C37EC
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return NoitruGiabuonggiuong.Schema.Columns[14];
			}
		}

		// Token: 0x060033CE RID: 13262 RVA: 0x000C5610 File Offset: 0x000C3810
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060033CF RID: 13263 RVA: 0x000C5628 File Offset: 0x000C3828
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060033D0 RID: 13264 RVA: 0x000C5640 File Offset: 0x000C3840
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060033D1 RID: 13265 RVA: 0x000C5648 File Offset: 0x000C3848
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060033D2 RID: 13266 RVA: 0x000C5651 File Offset: 0x000C3851
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060033D3 RID: 13267 RVA: 0x000C565A File Offset: 0x000C385A
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060033D4 RID: 13268 RVA: 0x000C5664 File Offset: 0x000C3864
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060033D5 RID: 13269 RVA: 0x000C567C File Offset: 0x000C387C
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060033D6 RID: 13270 RVA: 0x000C5694 File Offset: 0x000C3894
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060033D7 RID: 13271 RVA: 0x000C56AC File Offset: 0x000C38AC
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060033D8 RID: 13272 RVA: 0x000C56C4 File Offset: 0x000C38C4
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060033D9 RID: 13273 RVA: 0x000C56DC File Offset: 0x000C38DC
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060033DA RID: 13274 RVA: 0x000C56F3 File Offset: 0x000C38F3
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060033DB RID: 13275 RVA: 0x000C56FB File Offset: 0x000C38FB
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060033DC RID: 13276 RVA: 0x000C5703 File Offset: 0x000C3903
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060033DD RID: 13277 RVA: 0x000C570C File Offset: 0x000C390C
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060033DE RID: 13278 RVA: 0x000C5724 File Offset: 0x000C3924
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060033DF RID: 13279 RVA: 0x000C573C File Offset: 0x000C393C
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060033E0 RID: 13280 RVA: 0x000C5754 File Offset: 0x000C3954
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060033E1 RID: 13281 RVA: 0x000C576B File Offset: 0x000C396B
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060033E2 RID: 13282 RVA: 0x000C5778 File Offset: 0x000C3978
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060033E3 RID: 13283 RVA: 0x000C5790 File Offset: 0x000C3990
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060033E4 RID: 13284 RVA: 0x000C57A8 File Offset: 0x000C39A8
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060033E5 RID: 13285 RVA: 0x000C57C0 File Offset: 0x000C39C0
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060033E6 RID: 13286 RVA: 0x000C57D8 File Offset: 0x000C39D8
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060033E7 RID: 13287 RVA: 0x000C57F0 File Offset: 0x000C39F0
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060033E8 RID: 13288 RVA: 0x000C57FC File Offset: 0x000C39FC
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060033E9 RID: 13289 RVA: 0x000C5813 File Offset: 0x000C3A13
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060033EA RID: 13290 RVA: 0x000C581C File Offset: 0x000C3A1C
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060033EB RID: 13291 RVA: 0x000C5828 File Offset: 0x000C3A28
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060033EC RID: 13292 RVA: 0x000C583F File Offset: 0x000C3A3F
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060033ED RID: 13293 RVA: 0x000C5847 File Offset: 0x000C3A47
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060033EE RID: 13294 RVA: 0x000C584F File Offset: 0x000C3A4F
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060033EF RID: 13295 RVA: 0x000C5858 File Offset: 0x000C3A58
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060033F0 RID: 13296 RVA: 0x000C586F File Offset: 0x000C3A6F
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x060033F1 RID: 13297 RVA: 0x000C5878 File Offset: 0x000C3A78
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060033F2 RID: 13298 RVA: 0x000C588F File Offset: 0x000C3A8F
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x060033F3 RID: 13299 RVA: 0x000C5898 File Offset: 0x000C3A98
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060033F4 RID: 13300 RVA: 0x000C58B0 File Offset: 0x000C3AB0
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060033F5 RID: 13301 RVA: 0x000C58C8 File Offset: 0x000C3AC8
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000180 RID: 384
		public struct Columns
		{
			// Token: 0x04000ADF RID: 2783
			public static string IdGia = "id_gia";

			// Token: 0x04000AE0 RID: 2784
			public static string MaGia = "ma_gia";

			// Token: 0x04000AE1 RID: 2785
			public static string TenGia = "ten_gia";

			// Token: 0x04000AE2 RID: 2786
			public static string GiaDichvu = "gia_dichvu";

			// Token: 0x04000AE3 RID: 2787
			public static string GiaBhyt = "gia_bhyt";

			// Token: 0x04000AE4 RID: 2788
			public static string GiaKhac = "gia_khac";

			// Token: 0x04000AE5 RID: 2789
			public static string PhuthuDungtuyen = "phuthu_dungtuyen";

			// Token: 0x04000AE6 RID: 2790
			public static string PhuthuTraituyen = "phuthu_traituyen";

			// Token: 0x04000AE7 RID: 2791
			public static string SttHthi = "stt_hthi";

			// Token: 0x04000AE8 RID: 2792
			public static string NhomBaocao = "nhom_baocao";

			// Token: 0x04000AE9 RID: 2793
			public static string TrangThai = "trang_thai";

			// Token: 0x04000AEA RID: 2794
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000AEB RID: 2795
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000AEC RID: 2796
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000AED RID: 2797
			public static string NgaySua = "ngay_sua";
		}
	}
}
