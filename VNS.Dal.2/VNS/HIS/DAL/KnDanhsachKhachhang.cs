using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200012B RID: 299
	[Serializable]
	public class KnDanhsachKhachhang : ActiveRecord<KnDanhsachKhachhang>, IActiveRecord, IRecordBase
	{
		// Token: 0x060028CF RID: 10447 RVA: 0x0009CB2C File Offset: 0x0009AD2C
		public KnDanhsachKhachhang()
		{
			KnDanhsachKhachhang.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060028D0 RID: 10448 RVA: 0x0009CB4B File Offset: 0x0009AD4B
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060028D1 RID: 10449 RVA: 0x0009CB58 File Offset: 0x0009AD58
		public KnDanhsachKhachhang(bool useDatabaseDefaults)
		{
			KnDanhsachKhachhang.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060028D2 RID: 10450 RVA: 0x0009CB8A File Offset: 0x0009AD8A
		public KnDanhsachKhachhang(object keyID)
		{
			KnDanhsachKhachhang.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060028D3 RID: 10451 RVA: 0x0009CBAA File Offset: 0x0009ADAA
		public KnDanhsachKhachhang(string columnName, object columnValue)
		{
			KnDanhsachKhachhang.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060028D4 RID: 10452 RVA: 0x0009CBCB File Offset: 0x0009ADCB
		protected static void SetSQLProps()
		{
			KnDanhsachKhachhang.GetTableSchema();
		}

		// Token: 0x060028D5 RID: 10453 RVA: 0x0009CBD4 File Offset: 0x0009ADD4
		public static Query CreateQuery()
		{
			return new Query(KnDanhsachKhachhang.Schema);
		}

		// Token: 0x17001024 RID: 4132
		// (get) Token: 0x060028D6 RID: 10454 RVA: 0x0009CBF0 File Offset: 0x0009ADF0
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<KnDanhsachKhachhang>.BaseSchema == null)
				{
					KnDanhsachKhachhang.SetSQLProps();
				}
				return RecordBase<KnDanhsachKhachhang>.BaseSchema;
			}
		}

		// Token: 0x060028D7 RID: 10455 RVA: 0x0009CC1C File Offset: 0x0009AE1C
		private static void GetTableSchema()
		{
			if (!RecordBase<KnDanhsachKhachhang>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("kn_danhsach_khachhang", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_khachhang";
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
				tableColumn2.ColumnName = "ten_khachhang";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 100;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "dia_chi";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 100;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = true;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "nguoi_lienhe";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 100;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = true;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "dien_thoai";
				tableColumn5.DataType = DbType.AnsiString;
				tableColumn5.MaxLength = 15;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = true;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "email";
				tableColumn6.DataType = DbType.AnsiString;
				tableColumn6.MaxLength = 50;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = true;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "fax";
				tableColumn7.DataType = DbType.AnsiString;
				tableColumn7.MaxLength = 15;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "solan_dky";
				tableColumn8.DataType = DbType.Int16;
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
				tableColumn9.MaxLength = 100;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "ngay_dangky";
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
				tableColumn11.ColumnName = "nguoi_tao";
				tableColumn11.DataType = DbType.AnsiString;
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
				tableColumn12.ColumnName = "ngay_tao";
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
				tableColumn13.ColumnName = "nguoi_sua";
				tableColumn13.DataType = DbType.AnsiString;
				tableColumn13.MaxLength = 15;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = true;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				tableColumn13.DefaultSetting = "";
				tableColumn13.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "ngay_sua";
				tableColumn14.DataType = DbType.DateTime;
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
				tableColumn15.ColumnName = "ip_maytao";
				tableColumn15.DataType = DbType.AnsiString;
				tableColumn15.MaxLength = 15;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = true;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				tableColumn15.DefaultSetting = "";
				tableColumn15.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn15);
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "ip_maysua";
				tableColumn16.DataType = DbType.AnsiString;
				tableColumn16.MaxLength = 15;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = true;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				tableColumn16.DefaultSetting = "";
				tableColumn16.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn16);
				RecordBase<KnDanhsachKhachhang>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("kn_danhsach_khachhang", table);
			}
		}

		// Token: 0x17001025 RID: 4133
		// (get) Token: 0x060028D8 RID: 10456 RVA: 0x0009D438 File Offset: 0x0009B638
		// (set) Token: 0x060028D9 RID: 10457 RVA: 0x0009D455 File Offset: 0x0009B655
		[Bindable(true)]
		[XmlAttribute("IdKhachhang")]
		public long IdKhachhang
		{
			get
			{
				return base.GetColumnValue<long>(KnDanhsachKhachhang.Columns.IdKhachhang);
			}
			set
			{
				base.SetColumnValue(KnDanhsachKhachhang.Columns.IdKhachhang, value);
			}
		}

		// Token: 0x17001026 RID: 4134
		// (get) Token: 0x060028DA RID: 10458 RVA: 0x0009D46C File Offset: 0x0009B66C
		// (set) Token: 0x060028DB RID: 10459 RVA: 0x0009D489 File Offset: 0x0009B689
		[XmlAttribute("TenKhachhang")]
		[Bindable(true)]
		public string TenKhachhang
		{
			get
			{
				return base.GetColumnValue<string>(KnDanhsachKhachhang.Columns.TenKhachhang);
			}
			set
			{
				base.SetColumnValue(KnDanhsachKhachhang.Columns.TenKhachhang, value);
			}
		}

		// Token: 0x17001027 RID: 4135
		// (get) Token: 0x060028DC RID: 10460 RVA: 0x0009D49C File Offset: 0x0009B69C
		// (set) Token: 0x060028DD RID: 10461 RVA: 0x0009D4B9 File Offset: 0x0009B6B9
		[Bindable(true)]
		[XmlAttribute("DiaChi")]
		public string DiaChi
		{
			get
			{
				return base.GetColumnValue<string>(KnDanhsachKhachhang.Columns.DiaChi);
			}
			set
			{
				base.SetColumnValue(KnDanhsachKhachhang.Columns.DiaChi, value);
			}
		}

		// Token: 0x17001028 RID: 4136
		// (get) Token: 0x060028DE RID: 10462 RVA: 0x0009D4CC File Offset: 0x0009B6CC
		// (set) Token: 0x060028DF RID: 10463 RVA: 0x0009D4E9 File Offset: 0x0009B6E9
		[XmlAttribute("NguoiLienhe")]
		[Bindable(true)]
		public string NguoiLienhe
		{
			get
			{
				return base.GetColumnValue<string>(KnDanhsachKhachhang.Columns.NguoiLienhe);
			}
			set
			{
				base.SetColumnValue(KnDanhsachKhachhang.Columns.NguoiLienhe, value);
			}
		}

		// Token: 0x17001029 RID: 4137
		// (get) Token: 0x060028E0 RID: 10464 RVA: 0x0009D4FC File Offset: 0x0009B6FC
		// (set) Token: 0x060028E1 RID: 10465 RVA: 0x0009D519 File Offset: 0x0009B719
		[XmlAttribute("DienThoai")]
		[Bindable(true)]
		public string DienThoai
		{
			get
			{
				return base.GetColumnValue<string>(KnDanhsachKhachhang.Columns.DienThoai);
			}
			set
			{
				base.SetColumnValue(KnDanhsachKhachhang.Columns.DienThoai, value);
			}
		}

		// Token: 0x1700102A RID: 4138
		// (get) Token: 0x060028E2 RID: 10466 RVA: 0x0009D52C File Offset: 0x0009B72C
		// (set) Token: 0x060028E3 RID: 10467 RVA: 0x0009D549 File Offset: 0x0009B749
		[Bindable(true)]
		[XmlAttribute("Email")]
		public string Email
		{
			get
			{
				return base.GetColumnValue<string>(KnDanhsachKhachhang.Columns.Email);
			}
			set
			{
				base.SetColumnValue(KnDanhsachKhachhang.Columns.Email, value);
			}
		}

		// Token: 0x1700102B RID: 4139
		// (get) Token: 0x060028E4 RID: 10468 RVA: 0x0009D55C File Offset: 0x0009B75C
		// (set) Token: 0x060028E5 RID: 10469 RVA: 0x0009D579 File Offset: 0x0009B779
		[Bindable(true)]
		[XmlAttribute("Fax")]
		public string Fax
		{
			get
			{
				return base.GetColumnValue<string>(KnDanhsachKhachhang.Columns.Fax);
			}
			set
			{
				base.SetColumnValue(KnDanhsachKhachhang.Columns.Fax, value);
			}
		}

		// Token: 0x1700102C RID: 4140
		// (get) Token: 0x060028E6 RID: 10470 RVA: 0x0009D58C File Offset: 0x0009B78C
		// (set) Token: 0x060028E7 RID: 10471 RVA: 0x0009D5A9 File Offset: 0x0009B7A9
		[Bindable(true)]
		[XmlAttribute("SolanDky")]
		public short? SolanDky
		{
			get
			{
				return base.GetColumnValue<short?>(KnDanhsachKhachhang.Columns.SolanDky);
			}
			set
			{
				base.SetColumnValue(KnDanhsachKhachhang.Columns.SolanDky, value);
			}
		}

		// Token: 0x1700102D RID: 4141
		// (get) Token: 0x060028E8 RID: 10472 RVA: 0x0009D5C0 File Offset: 0x0009B7C0
		// (set) Token: 0x060028E9 RID: 10473 RVA: 0x0009D5DD File Offset: 0x0009B7DD
		[XmlAttribute("MotaThem")]
		[Bindable(true)]
		public string MotaThem
		{
			get
			{
				return base.GetColumnValue<string>(KnDanhsachKhachhang.Columns.MotaThem);
			}
			set
			{
				base.SetColumnValue(KnDanhsachKhachhang.Columns.MotaThem, value);
			}
		}

		// Token: 0x1700102E RID: 4142
		// (get) Token: 0x060028EA RID: 10474 RVA: 0x0009D5F0 File Offset: 0x0009B7F0
		// (set) Token: 0x060028EB RID: 10475 RVA: 0x0009D60D File Offset: 0x0009B80D
		[XmlAttribute("NgayDangky")]
		[Bindable(true)]
		public DateTime? NgayDangky
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KnDanhsachKhachhang.Columns.NgayDangky);
			}
			set
			{
				base.SetColumnValue(KnDanhsachKhachhang.Columns.NgayDangky, value);
			}
		}

		// Token: 0x1700102F RID: 4143
		// (get) Token: 0x060028EC RID: 10476 RVA: 0x0009D624 File Offset: 0x0009B824
		// (set) Token: 0x060028ED RID: 10477 RVA: 0x0009D641 File Offset: 0x0009B841
		[Bindable(true)]
		[XmlAttribute("NguoiTao")]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(KnDanhsachKhachhang.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(KnDanhsachKhachhang.Columns.NguoiTao, value);
			}
		}

		// Token: 0x17001030 RID: 4144
		// (get) Token: 0x060028EE RID: 10478 RVA: 0x0009D654 File Offset: 0x0009B854
		// (set) Token: 0x060028EF RID: 10479 RVA: 0x0009D671 File Offset: 0x0009B871
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
		public DateTime? NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KnDanhsachKhachhang.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(KnDanhsachKhachhang.Columns.NgayTao, value);
			}
		}

		// Token: 0x17001031 RID: 4145
		// (get) Token: 0x060028F0 RID: 10480 RVA: 0x0009D688 File Offset: 0x0009B888
		// (set) Token: 0x060028F1 RID: 10481 RVA: 0x0009D6A5 File Offset: 0x0009B8A5
		[Bindable(true)]
		[XmlAttribute("NguoiSua")]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(KnDanhsachKhachhang.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(KnDanhsachKhachhang.Columns.NguoiSua, value);
			}
		}

		// Token: 0x17001032 RID: 4146
		// (get) Token: 0x060028F2 RID: 10482 RVA: 0x0009D6B8 File Offset: 0x0009B8B8
		// (set) Token: 0x060028F3 RID: 10483 RVA: 0x0009D6D5 File Offset: 0x0009B8D5
		[XmlAttribute("NgaySua")]
		[Bindable(true)]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KnDanhsachKhachhang.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(KnDanhsachKhachhang.Columns.NgaySua, value);
			}
		}

		// Token: 0x17001033 RID: 4147
		// (get) Token: 0x060028F4 RID: 10484 RVA: 0x0009D6EC File Offset: 0x0009B8EC
		// (set) Token: 0x060028F5 RID: 10485 RVA: 0x0009D709 File Offset: 0x0009B909
		[Bindable(true)]
		[XmlAttribute("IpMaytao")]
		public string IpMaytao
		{
			get
			{
				return base.GetColumnValue<string>(KnDanhsachKhachhang.Columns.IpMaytao);
			}
			set
			{
				base.SetColumnValue(KnDanhsachKhachhang.Columns.IpMaytao, value);
			}
		}

		// Token: 0x17001034 RID: 4148
		// (get) Token: 0x060028F6 RID: 10486 RVA: 0x0009D71C File Offset: 0x0009B91C
		// (set) Token: 0x060028F7 RID: 10487 RVA: 0x0009D739 File Offset: 0x0009B939
		[Bindable(true)]
		[XmlAttribute("IpMaysua")]
		public string IpMaysua
		{
			get
			{
				return base.GetColumnValue<string>(KnDanhsachKhachhang.Columns.IpMaysua);
			}
			set
			{
				base.SetColumnValue(KnDanhsachKhachhang.Columns.IpMaysua, value);
			}
		}

		// Token: 0x060028F8 RID: 10488 RVA: 0x0009D74C File Offset: 0x0009B94C
		public static void Insert(string varTenKhachhang, string varDiaChi, string varNguoiLienhe, string varDienThoai, string varEmail, string varFax, short? varSolanDky, string varMotaThem, DateTime? varNgayDangky, string varNguoiTao, DateTime? varNgayTao, string varNguoiSua, DateTime? varNgaySua, string varIpMaytao, string varIpMaysua)
		{
			KnDanhsachKhachhang knDanhsachKhachhang = new KnDanhsachKhachhang();
			knDanhsachKhachhang.TenKhachhang = varTenKhachhang;
			knDanhsachKhachhang.DiaChi = varDiaChi;
			knDanhsachKhachhang.NguoiLienhe = varNguoiLienhe;
			knDanhsachKhachhang.DienThoai = varDienThoai;
			knDanhsachKhachhang.Email = varEmail;
			knDanhsachKhachhang.Fax = varFax;
			knDanhsachKhachhang.SolanDky = varSolanDky;
			knDanhsachKhachhang.MotaThem = varMotaThem;
			knDanhsachKhachhang.NgayDangky = varNgayDangky;
			knDanhsachKhachhang.NguoiTao = varNguoiTao;
			knDanhsachKhachhang.NgayTao = varNgayTao;
			knDanhsachKhachhang.NguoiSua = varNguoiSua;
			knDanhsachKhachhang.NgaySua = varNgaySua;
			knDanhsachKhachhang.IpMaytao = varIpMaytao;
			knDanhsachKhachhang.IpMaysua = varIpMaysua;
			if (HttpContext.Current != null)
			{
				knDanhsachKhachhang.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				knDanhsachKhachhang.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x060028F9 RID: 10489 RVA: 0x0009D824 File Offset: 0x0009BA24
		public static void Update(long varIdKhachhang, string varTenKhachhang, string varDiaChi, string varNguoiLienhe, string varDienThoai, string varEmail, string varFax, short? varSolanDky, string varMotaThem, DateTime? varNgayDangky, string varNguoiTao, DateTime? varNgayTao, string varNguoiSua, DateTime? varNgaySua, string varIpMaytao, string varIpMaysua)
		{
			KnDanhsachKhachhang knDanhsachKhachhang = new KnDanhsachKhachhang();
			knDanhsachKhachhang.IdKhachhang = varIdKhachhang;
			knDanhsachKhachhang.TenKhachhang = varTenKhachhang;
			knDanhsachKhachhang.DiaChi = varDiaChi;
			knDanhsachKhachhang.NguoiLienhe = varNguoiLienhe;
			knDanhsachKhachhang.DienThoai = varDienThoai;
			knDanhsachKhachhang.Email = varEmail;
			knDanhsachKhachhang.Fax = varFax;
			knDanhsachKhachhang.SolanDky = varSolanDky;
			knDanhsachKhachhang.MotaThem = varMotaThem;
			knDanhsachKhachhang.NgayDangky = varNgayDangky;
			knDanhsachKhachhang.NguoiTao = varNguoiTao;
			knDanhsachKhachhang.NgayTao = varNgayTao;
			knDanhsachKhachhang.NguoiSua = varNguoiSua;
			knDanhsachKhachhang.NgaySua = varNgaySua;
			knDanhsachKhachhang.IpMaytao = varIpMaytao;
			knDanhsachKhachhang.IpMaysua = varIpMaysua;
			knDanhsachKhachhang.IsNew = false;
			if (HttpContext.Current != null)
			{
				knDanhsachKhachhang.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				knDanhsachKhachhang.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17001035 RID: 4149
		// (get) Token: 0x060028FA RID: 10490 RVA: 0x0009D90C File Offset: 0x0009BB0C
		public static TableSchema.TableColumn IdKhachhangColumn
		{
			get
			{
				return KnDanhsachKhachhang.Schema.Columns[0];
			}
		}

		// Token: 0x17001036 RID: 4150
		// (get) Token: 0x060028FB RID: 10491 RVA: 0x0009D930 File Offset: 0x0009BB30
		public static TableSchema.TableColumn TenKhachhangColumn
		{
			get
			{
				return KnDanhsachKhachhang.Schema.Columns[1];
			}
		}

		// Token: 0x17001037 RID: 4151
		// (get) Token: 0x060028FC RID: 10492 RVA: 0x0009D954 File Offset: 0x0009BB54
		public static TableSchema.TableColumn DiaChiColumn
		{
			get
			{
				return KnDanhsachKhachhang.Schema.Columns[2];
			}
		}

		// Token: 0x17001038 RID: 4152
		// (get) Token: 0x060028FD RID: 10493 RVA: 0x0009D978 File Offset: 0x0009BB78
		public static TableSchema.TableColumn NguoiLienheColumn
		{
			get
			{
				return KnDanhsachKhachhang.Schema.Columns[3];
			}
		}

		// Token: 0x17001039 RID: 4153
		// (get) Token: 0x060028FE RID: 10494 RVA: 0x0009D99C File Offset: 0x0009BB9C
		public static TableSchema.TableColumn DienThoaiColumn
		{
			get
			{
				return KnDanhsachKhachhang.Schema.Columns[4];
			}
		}

		// Token: 0x1700103A RID: 4154
		// (get) Token: 0x060028FF RID: 10495 RVA: 0x0009D9C0 File Offset: 0x0009BBC0
		public static TableSchema.TableColumn EmailColumn
		{
			get
			{
				return KnDanhsachKhachhang.Schema.Columns[5];
			}
		}

		// Token: 0x1700103B RID: 4155
		// (get) Token: 0x06002900 RID: 10496 RVA: 0x0009D9E4 File Offset: 0x0009BBE4
		public static TableSchema.TableColumn FaxColumn
		{
			get
			{
				return KnDanhsachKhachhang.Schema.Columns[6];
			}
		}

		// Token: 0x1700103C RID: 4156
		// (get) Token: 0x06002901 RID: 10497 RVA: 0x0009DA08 File Offset: 0x0009BC08
		public static TableSchema.TableColumn SolanDkyColumn
		{
			get
			{
				return KnDanhsachKhachhang.Schema.Columns[7];
			}
		}

		// Token: 0x1700103D RID: 4157
		// (get) Token: 0x06002902 RID: 10498 RVA: 0x0009DA2C File Offset: 0x0009BC2C
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return KnDanhsachKhachhang.Schema.Columns[8];
			}
		}

		// Token: 0x1700103E RID: 4158
		// (get) Token: 0x06002903 RID: 10499 RVA: 0x0009DA50 File Offset: 0x0009BC50
		public static TableSchema.TableColumn NgayDangkyColumn
		{
			get
			{
				return KnDanhsachKhachhang.Schema.Columns[9];
			}
		}

		// Token: 0x1700103F RID: 4159
		// (get) Token: 0x06002904 RID: 10500 RVA: 0x0009DA74 File Offset: 0x0009BC74
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return KnDanhsachKhachhang.Schema.Columns[10];
			}
		}

		// Token: 0x17001040 RID: 4160
		// (get) Token: 0x06002905 RID: 10501 RVA: 0x0009DA98 File Offset: 0x0009BC98
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return KnDanhsachKhachhang.Schema.Columns[11];
			}
		}

		// Token: 0x17001041 RID: 4161
		// (get) Token: 0x06002906 RID: 10502 RVA: 0x0009DABC File Offset: 0x0009BCBC
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return KnDanhsachKhachhang.Schema.Columns[12];
			}
		}

		// Token: 0x17001042 RID: 4162
		// (get) Token: 0x06002907 RID: 10503 RVA: 0x0009DAE0 File Offset: 0x0009BCE0
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return KnDanhsachKhachhang.Schema.Columns[13];
			}
		}

		// Token: 0x17001043 RID: 4163
		// (get) Token: 0x06002908 RID: 10504 RVA: 0x0009DB04 File Offset: 0x0009BD04
		public static TableSchema.TableColumn IpMaytaoColumn
		{
			get
			{
				return KnDanhsachKhachhang.Schema.Columns[14];
			}
		}

		// Token: 0x17001044 RID: 4164
		// (get) Token: 0x06002909 RID: 10505 RVA: 0x0009DB28 File Offset: 0x0009BD28
		public static TableSchema.TableColumn IpMaysuaColumn
		{
			get
			{
				return KnDanhsachKhachhang.Schema.Columns[15];
			}
		}

		// Token: 0x0600290A RID: 10506 RVA: 0x0009DB4C File Offset: 0x0009BD4C
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x0600290B RID: 10507 RVA: 0x0009DB64 File Offset: 0x0009BD64
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x0600290C RID: 10508 RVA: 0x0009DB7C File Offset: 0x0009BD7C
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x0600290D RID: 10509 RVA: 0x0009DB84 File Offset: 0x0009BD84
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600290E RID: 10510 RVA: 0x0009DB8D File Offset: 0x0009BD8D
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600290F RID: 10511 RVA: 0x0009DB96 File Offset: 0x0009BD96
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002910 RID: 10512 RVA: 0x0009DBA0 File Offset: 0x0009BDA0
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06002911 RID: 10513 RVA: 0x0009DBB8 File Offset: 0x0009BDB8
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06002912 RID: 10514 RVA: 0x0009DBD0 File Offset: 0x0009BDD0
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06002913 RID: 10515 RVA: 0x0009DBE8 File Offset: 0x0009BDE8
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06002914 RID: 10516 RVA: 0x0009DC00 File Offset: 0x0009BE00
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06002915 RID: 10517 RVA: 0x0009DC18 File Offset: 0x0009BE18
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06002916 RID: 10518 RVA: 0x0009DC2F File Offset: 0x0009BE2F
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06002917 RID: 10519 RVA: 0x0009DC37 File Offset: 0x0009BE37
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06002918 RID: 10520 RVA: 0x0009DC3F File Offset: 0x0009BE3F
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06002919 RID: 10521 RVA: 0x0009DC48 File Offset: 0x0009BE48
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x0600291A RID: 10522 RVA: 0x0009DC60 File Offset: 0x0009BE60
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x0600291B RID: 10523 RVA: 0x0009DC78 File Offset: 0x0009BE78
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x0600291C RID: 10524 RVA: 0x0009DC90 File Offset: 0x0009BE90
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x0600291D RID: 10525 RVA: 0x0009DCA7 File Offset: 0x0009BEA7
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x0600291E RID: 10526 RVA: 0x0009DCB4 File Offset: 0x0009BEB4
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x0600291F RID: 10527 RVA: 0x0009DCCC File Offset: 0x0009BECC
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06002920 RID: 10528 RVA: 0x0009DCE4 File Offset: 0x0009BEE4
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06002921 RID: 10529 RVA: 0x0009DCFC File Offset: 0x0009BEFC
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06002922 RID: 10530 RVA: 0x0009DD14 File Offset: 0x0009BF14
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06002923 RID: 10531 RVA: 0x0009DD2C File Offset: 0x0009BF2C
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06002924 RID: 10532 RVA: 0x0009DD38 File Offset: 0x0009BF38
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06002925 RID: 10533 RVA: 0x0009DD4F File Offset: 0x0009BF4F
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06002926 RID: 10534 RVA: 0x0009DD58 File Offset: 0x0009BF58
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06002927 RID: 10535 RVA: 0x0009DD64 File Offset: 0x0009BF64
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06002928 RID: 10536 RVA: 0x0009DD7B File Offset: 0x0009BF7B
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06002929 RID: 10537 RVA: 0x0009DD83 File Offset: 0x0009BF83
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x0600292A RID: 10538 RVA: 0x0009DD8B File Offset: 0x0009BF8B
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x0600292B RID: 10539 RVA: 0x0009DD94 File Offset: 0x0009BF94
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x0600292C RID: 10540 RVA: 0x0009DDAB File Offset: 0x0009BFAB
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x0600292D RID: 10541 RVA: 0x0009DDB4 File Offset: 0x0009BFB4
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x0600292E RID: 10542 RVA: 0x0009DDCB File Offset: 0x0009BFCB
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x0600292F RID: 10543 RVA: 0x0009DDD4 File Offset: 0x0009BFD4
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06002930 RID: 10544 RVA: 0x0009DDEC File Offset: 0x0009BFEC
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06002931 RID: 10545 RVA: 0x0009DE04 File Offset: 0x0009C004
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x0200012C RID: 300
		public struct Columns
		{
			// Token: 0x040008D7 RID: 2263
			public static string IdKhachhang = "id_khachhang";

			// Token: 0x040008D8 RID: 2264
			public static string TenKhachhang = "ten_khachhang";

			// Token: 0x040008D9 RID: 2265
			public static string DiaChi = "dia_chi";

			// Token: 0x040008DA RID: 2266
			public static string NguoiLienhe = "nguoi_lienhe";

			// Token: 0x040008DB RID: 2267
			public static string DienThoai = "dien_thoai";

			// Token: 0x040008DC RID: 2268
			public static string Email = "email";

			// Token: 0x040008DD RID: 2269
			public static string Fax = "fax";

			// Token: 0x040008DE RID: 2270
			public static string SolanDky = "solan_dky";

			// Token: 0x040008DF RID: 2271
			public static string MotaThem = "mota_them";

			// Token: 0x040008E0 RID: 2272
			public static string NgayDangky = "ngay_dangky";

			// Token: 0x040008E1 RID: 2273
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x040008E2 RID: 2274
			public static string NgayTao = "ngay_tao";

			// Token: 0x040008E3 RID: 2275
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x040008E4 RID: 2276
			public static string NgaySua = "ngay_sua";

			// Token: 0x040008E5 RID: 2277
			public static string IpMaytao = "ip_maytao";

			// Token: 0x040008E6 RID: 2278
			public static string IpMaysua = "ip_maysua";
		}
	}
}
