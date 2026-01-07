using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200013F RID: 319
	[Serializable]
	public class KskDmucKhachhang : ActiveRecord<KskDmucKhachhang>, IActiveRecord, IRecordBase
	{
		// Token: 0x06002ADA RID: 10970 RVA: 0x000A3588 File Offset: 0x000A1788
		public KskDmucKhachhang()
		{
			KskDmucKhachhang.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06002ADB RID: 10971 RVA: 0x000A35A7 File Offset: 0x000A17A7
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06002ADC RID: 10972 RVA: 0x000A35B4 File Offset: 0x000A17B4
		public KskDmucKhachhang(bool useDatabaseDefaults)
		{
			KskDmucKhachhang.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06002ADD RID: 10973 RVA: 0x000A35E6 File Offset: 0x000A17E6
		public KskDmucKhachhang(object keyID)
		{
			KskDmucKhachhang.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06002ADE RID: 10974 RVA: 0x000A3606 File Offset: 0x000A1806
		public KskDmucKhachhang(string columnName, object columnValue)
		{
			KskDmucKhachhang.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06002ADF RID: 10975 RVA: 0x000A3627 File Offset: 0x000A1827
		protected static void SetSQLProps()
		{
			KskDmucKhachhang.GetTableSchema();
		}

		// Token: 0x06002AE0 RID: 10976 RVA: 0x000A3630 File Offset: 0x000A1830
		public static Query CreateQuery()
		{
			return new Query(KskDmucKhachhang.Schema);
		}

		// Token: 0x170010B8 RID: 4280
		// (get) Token: 0x06002AE1 RID: 10977 RVA: 0x000A364C File Offset: 0x000A184C
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<KskDmucKhachhang>.BaseSchema == null)
				{
					KskDmucKhachhang.SetSQLProps();
				}
				return RecordBase<KskDmucKhachhang>.BaseSchema;
			}
		}

		// Token: 0x06002AE2 RID: 10978 RVA: 0x000A3678 File Offset: 0x000A1878
		private static void GetTableSchema()
		{
			if (!RecordBase<KskDmucKhachhang>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("ksk_dmuc_khachhang", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "IdKhachHang";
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
				tableColumn2.ColumnName = "MaKhachHang";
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
				tableColumn3.ColumnName = "TenKhachHang";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 200;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "SoDienThoai";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 20;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = true;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "NguoiDaiDien";
				tableColumn5.DataType = DbType.String;
				tableColumn5.MaxLength = 50;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = true;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "DiaChi";
				tableColumn6.DataType = DbType.String;
				tableColumn6.MaxLength = 200;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = true;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "MaSoThue";
				tableColumn7.DataType = DbType.String;
				tableColumn7.MaxLength = 20;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "TrangThai";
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
				tableColumn9.ColumnName = "SttHienThi";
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
				tableColumn10.ColumnName = "SoHopDong";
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
				tableColumn11.ColumnName = "NgayHopDong";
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
				tableColumn12.ColumnName = "NgayTao";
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
				tableColumn13.ColumnName = "NguoiTao";
				tableColumn13.DataType = DbType.String;
				tableColumn13.MaxLength = 20;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = true;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				tableColumn13.DefaultSetting = "";
				tableColumn13.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "NgaySua";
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
				tableColumn15.ColumnName = "NguoiSua";
				tableColumn15.DataType = DbType.String;
				tableColumn15.MaxLength = 20;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = true;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				tableColumn15.DefaultSetting = "";
				tableColumn15.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn15);
				RecordBase<KskDmucKhachhang>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("ksk_dmuc_khachhang", table);
			}
		}

		// Token: 0x170010B9 RID: 4281
		// (get) Token: 0x06002AE3 RID: 10979 RVA: 0x000A3E20 File Offset: 0x000A2020
		// (set) Token: 0x06002AE4 RID: 10980 RVA: 0x000A3E3D File Offset: 0x000A203D
		[XmlAttribute("IdKhachHang")]
		[Bindable(true)]
		public long IdKhachHang
		{
			get
			{
				return base.GetColumnValue<long>(KskDmucKhachhang.Columns.IdKhachHang);
			}
			set
			{
				base.SetColumnValue(KskDmucKhachhang.Columns.IdKhachHang, value);
			}
		}

		// Token: 0x170010BA RID: 4282
		// (get) Token: 0x06002AE5 RID: 10981 RVA: 0x000A3E54 File Offset: 0x000A2054
		// (set) Token: 0x06002AE6 RID: 10982 RVA: 0x000A3E71 File Offset: 0x000A2071
		[XmlAttribute("MaKhachHang")]
		[Bindable(true)]
		public string MaKhachHang
		{
			get
			{
				return base.GetColumnValue<string>(KskDmucKhachhang.Columns.MaKhachHang);
			}
			set
			{
				base.SetColumnValue(KskDmucKhachhang.Columns.MaKhachHang, value);
			}
		}

		// Token: 0x170010BB RID: 4283
		// (get) Token: 0x06002AE7 RID: 10983 RVA: 0x000A3E84 File Offset: 0x000A2084
		// (set) Token: 0x06002AE8 RID: 10984 RVA: 0x000A3EA1 File Offset: 0x000A20A1
		[Bindable(true)]
		[XmlAttribute("TenKhachHang")]
		public string TenKhachHang
		{
			get
			{
				return base.GetColumnValue<string>(KskDmucKhachhang.Columns.TenKhachHang);
			}
			set
			{
				base.SetColumnValue(KskDmucKhachhang.Columns.TenKhachHang, value);
			}
		}

		// Token: 0x170010BC RID: 4284
		// (get) Token: 0x06002AE9 RID: 10985 RVA: 0x000A3EB4 File Offset: 0x000A20B4
		// (set) Token: 0x06002AEA RID: 10986 RVA: 0x000A3ED1 File Offset: 0x000A20D1
		[XmlAttribute("SoDienThoai")]
		[Bindable(true)]
		public string SoDienThoai
		{
			get
			{
				return base.GetColumnValue<string>(KskDmucKhachhang.Columns.SoDienThoai);
			}
			set
			{
				base.SetColumnValue(KskDmucKhachhang.Columns.SoDienThoai, value);
			}
		}

		// Token: 0x170010BD RID: 4285
		// (get) Token: 0x06002AEB RID: 10987 RVA: 0x000A3EE4 File Offset: 0x000A20E4
		// (set) Token: 0x06002AEC RID: 10988 RVA: 0x000A3F01 File Offset: 0x000A2101
		[Bindable(true)]
		[XmlAttribute("NguoiDaiDien")]
		public string NguoiDaiDien
		{
			get
			{
				return base.GetColumnValue<string>(KskDmucKhachhang.Columns.NguoiDaiDien);
			}
			set
			{
				base.SetColumnValue(KskDmucKhachhang.Columns.NguoiDaiDien, value);
			}
		}

		// Token: 0x170010BE RID: 4286
		// (get) Token: 0x06002AED RID: 10989 RVA: 0x000A3F14 File Offset: 0x000A2114
		// (set) Token: 0x06002AEE RID: 10990 RVA: 0x000A3F31 File Offset: 0x000A2131
		[Bindable(true)]
		[XmlAttribute("DiaChi")]
		public string DiaChi
		{
			get
			{
				return base.GetColumnValue<string>(KskDmucKhachhang.Columns.DiaChi);
			}
			set
			{
				base.SetColumnValue(KskDmucKhachhang.Columns.DiaChi, value);
			}
		}

		// Token: 0x170010BF RID: 4287
		// (get) Token: 0x06002AEF RID: 10991 RVA: 0x000A3F44 File Offset: 0x000A2144
		// (set) Token: 0x06002AF0 RID: 10992 RVA: 0x000A3F61 File Offset: 0x000A2161
		[XmlAttribute("MaSoThue")]
		[Bindable(true)]
		public string MaSoThue
		{
			get
			{
				return base.GetColumnValue<string>(KskDmucKhachhang.Columns.MaSoThue);
			}
			set
			{
				base.SetColumnValue(KskDmucKhachhang.Columns.MaSoThue, value);
			}
		}

		// Token: 0x170010C0 RID: 4288
		// (get) Token: 0x06002AF1 RID: 10993 RVA: 0x000A3F74 File Offset: 0x000A2174
		// (set) Token: 0x06002AF2 RID: 10994 RVA: 0x000A3F91 File Offset: 0x000A2191
		[Bindable(true)]
		[XmlAttribute("TrangThai")]
		public byte? TrangThai
		{
			get
			{
				return base.GetColumnValue<byte?>(KskDmucKhachhang.Columns.TrangThai);
			}
			set
			{
				base.SetColumnValue(KskDmucKhachhang.Columns.TrangThai, value);
			}
		}

		// Token: 0x170010C1 RID: 4289
		// (get) Token: 0x06002AF3 RID: 10995 RVA: 0x000A3FA8 File Offset: 0x000A21A8
		// (set) Token: 0x06002AF4 RID: 10996 RVA: 0x000A3FC5 File Offset: 0x000A21C5
		[Bindable(true)]
		[XmlAttribute("SttHienThi")]
		public int? SttHienThi
		{
			get
			{
				return base.GetColumnValue<int?>(KskDmucKhachhang.Columns.SttHienThi);
			}
			set
			{
				base.SetColumnValue(KskDmucKhachhang.Columns.SttHienThi, value);
			}
		}

		// Token: 0x170010C2 RID: 4290
		// (get) Token: 0x06002AF5 RID: 10997 RVA: 0x000A3FDC File Offset: 0x000A21DC
		// (set) Token: 0x06002AF6 RID: 10998 RVA: 0x000A3FF9 File Offset: 0x000A21F9
		[Bindable(true)]
		[XmlAttribute("SoHopDong")]
		public string SoHopDong
		{
			get
			{
				return base.GetColumnValue<string>(KskDmucKhachhang.Columns.SoHopDong);
			}
			set
			{
				base.SetColumnValue(KskDmucKhachhang.Columns.SoHopDong, value);
			}
		}

		// Token: 0x170010C3 RID: 4291
		// (get) Token: 0x06002AF7 RID: 10999 RVA: 0x000A400C File Offset: 0x000A220C
		// (set) Token: 0x06002AF8 RID: 11000 RVA: 0x000A4029 File Offset: 0x000A2229
		[XmlAttribute("NgayHopDong")]
		[Bindable(true)]
		public DateTime? NgayHopDong
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KskDmucKhachhang.Columns.NgayHopDong);
			}
			set
			{
				base.SetColumnValue(KskDmucKhachhang.Columns.NgayHopDong, value);
			}
		}

		// Token: 0x170010C4 RID: 4292
		// (get) Token: 0x06002AF9 RID: 11001 RVA: 0x000A4040 File Offset: 0x000A2240
		// (set) Token: 0x06002AFA RID: 11002 RVA: 0x000A405D File Offset: 0x000A225D
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
		public DateTime? NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KskDmucKhachhang.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(KskDmucKhachhang.Columns.NgayTao, value);
			}
		}

		// Token: 0x170010C5 RID: 4293
		// (get) Token: 0x06002AFB RID: 11003 RVA: 0x000A4074 File Offset: 0x000A2274
		// (set) Token: 0x06002AFC RID: 11004 RVA: 0x000A4091 File Offset: 0x000A2291
		[Bindable(true)]
		[XmlAttribute("NguoiTao")]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(KskDmucKhachhang.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(KskDmucKhachhang.Columns.NguoiTao, value);
			}
		}

		// Token: 0x170010C6 RID: 4294
		// (get) Token: 0x06002AFD RID: 11005 RVA: 0x000A40A4 File Offset: 0x000A22A4
		// (set) Token: 0x06002AFE RID: 11006 RVA: 0x000A40C1 File Offset: 0x000A22C1
		[Bindable(true)]
		[XmlAttribute("NgaySua")]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KskDmucKhachhang.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(KskDmucKhachhang.Columns.NgaySua, value);
			}
		}

		// Token: 0x170010C7 RID: 4295
		// (get) Token: 0x06002AFF RID: 11007 RVA: 0x000A40D8 File Offset: 0x000A22D8
		// (set) Token: 0x06002B00 RID: 11008 RVA: 0x000A40F5 File Offset: 0x000A22F5
		[Bindable(true)]
		[XmlAttribute("NguoiSua")]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(KskDmucKhachhang.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(KskDmucKhachhang.Columns.NguoiSua, value);
			}
		}

		// Token: 0x06002B01 RID: 11009 RVA: 0x000A4108 File Offset: 0x000A2308
		public static void Insert(string varMaKhachHang, string varTenKhachHang, string varSoDienThoai, string varNguoiDaiDien, string varDiaChi, string varMaSoThue, byte? varTrangThai, int? varSttHienThi, string varSoHopDong, DateTime? varNgayHopDong, DateTime? varNgayTao, string varNguoiTao, DateTime? varNgaySua, string varNguoiSua)
		{
			KskDmucKhachhang kskDmucKhachhang = new KskDmucKhachhang();
			kskDmucKhachhang.MaKhachHang = varMaKhachHang;
			kskDmucKhachhang.TenKhachHang = varTenKhachHang;
			kskDmucKhachhang.SoDienThoai = varSoDienThoai;
			kskDmucKhachhang.NguoiDaiDien = varNguoiDaiDien;
			kskDmucKhachhang.DiaChi = varDiaChi;
			kskDmucKhachhang.MaSoThue = varMaSoThue;
			kskDmucKhachhang.TrangThai = varTrangThai;
			kskDmucKhachhang.SttHienThi = varSttHienThi;
			kskDmucKhachhang.SoHopDong = varSoHopDong;
			kskDmucKhachhang.NgayHopDong = varNgayHopDong;
			kskDmucKhachhang.NgayTao = varNgayTao;
			kskDmucKhachhang.NguoiTao = varNguoiTao;
			kskDmucKhachhang.NgaySua = varNgaySua;
			kskDmucKhachhang.NguoiSua = varNguoiSua;
			if (HttpContext.Current != null)
			{
				kskDmucKhachhang.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kskDmucKhachhang.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06002B02 RID: 11010 RVA: 0x000A41D8 File Offset: 0x000A23D8
		public static void Update(long varIdKhachHang, string varMaKhachHang, string varTenKhachHang, string varSoDienThoai, string varNguoiDaiDien, string varDiaChi, string varMaSoThue, byte? varTrangThai, int? varSttHienThi, string varSoHopDong, DateTime? varNgayHopDong, DateTime? varNgayTao, string varNguoiTao, DateTime? varNgaySua, string varNguoiSua)
		{
			KskDmucKhachhang kskDmucKhachhang = new KskDmucKhachhang();
			kskDmucKhachhang.IdKhachHang = varIdKhachHang;
			kskDmucKhachhang.MaKhachHang = varMaKhachHang;
			kskDmucKhachhang.TenKhachHang = varTenKhachHang;
			kskDmucKhachhang.SoDienThoai = varSoDienThoai;
			kskDmucKhachhang.NguoiDaiDien = varNguoiDaiDien;
			kskDmucKhachhang.DiaChi = varDiaChi;
			kskDmucKhachhang.MaSoThue = varMaSoThue;
			kskDmucKhachhang.TrangThai = varTrangThai;
			kskDmucKhachhang.SttHienThi = varSttHienThi;
			kskDmucKhachhang.SoHopDong = varSoHopDong;
			kskDmucKhachhang.NgayHopDong = varNgayHopDong;
			kskDmucKhachhang.NgayTao = varNgayTao;
			kskDmucKhachhang.NguoiTao = varNguoiTao;
			kskDmucKhachhang.NgaySua = varNgaySua;
			kskDmucKhachhang.NguoiSua = varNguoiSua;
			kskDmucKhachhang.IsNew = false;
			if (HttpContext.Current != null)
			{
				kskDmucKhachhang.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kskDmucKhachhang.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x170010C8 RID: 4296
		// (get) Token: 0x06002B03 RID: 11011 RVA: 0x000A42B8 File Offset: 0x000A24B8
		public static TableSchema.TableColumn IdKhachHangColumn
		{
			get
			{
				return KskDmucKhachhang.Schema.Columns[0];
			}
		}

		// Token: 0x170010C9 RID: 4297
		// (get) Token: 0x06002B04 RID: 11012 RVA: 0x000A42DC File Offset: 0x000A24DC
		public static TableSchema.TableColumn MaKhachHangColumn
		{
			get
			{
				return KskDmucKhachhang.Schema.Columns[1];
			}
		}

		// Token: 0x170010CA RID: 4298
		// (get) Token: 0x06002B05 RID: 11013 RVA: 0x000A4300 File Offset: 0x000A2500
		public static TableSchema.TableColumn TenKhachHangColumn
		{
			get
			{
				return KskDmucKhachhang.Schema.Columns[2];
			}
		}

		// Token: 0x170010CB RID: 4299
		// (get) Token: 0x06002B06 RID: 11014 RVA: 0x000A4324 File Offset: 0x000A2524
		public static TableSchema.TableColumn SoDienThoaiColumn
		{
			get
			{
				return KskDmucKhachhang.Schema.Columns[3];
			}
		}

		// Token: 0x170010CC RID: 4300
		// (get) Token: 0x06002B07 RID: 11015 RVA: 0x000A4348 File Offset: 0x000A2548
		public static TableSchema.TableColumn NguoiDaiDienColumn
		{
			get
			{
				return KskDmucKhachhang.Schema.Columns[4];
			}
		}

		// Token: 0x170010CD RID: 4301
		// (get) Token: 0x06002B08 RID: 11016 RVA: 0x000A436C File Offset: 0x000A256C
		public static TableSchema.TableColumn DiaChiColumn
		{
			get
			{
				return KskDmucKhachhang.Schema.Columns[5];
			}
		}

		// Token: 0x170010CE RID: 4302
		// (get) Token: 0x06002B09 RID: 11017 RVA: 0x000A4390 File Offset: 0x000A2590
		public static TableSchema.TableColumn MaSoThueColumn
		{
			get
			{
				return KskDmucKhachhang.Schema.Columns[6];
			}
		}

		// Token: 0x170010CF RID: 4303
		// (get) Token: 0x06002B0A RID: 11018 RVA: 0x000A43B4 File Offset: 0x000A25B4
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return KskDmucKhachhang.Schema.Columns[7];
			}
		}

		// Token: 0x170010D0 RID: 4304
		// (get) Token: 0x06002B0B RID: 11019 RVA: 0x000A43D8 File Offset: 0x000A25D8
		public static TableSchema.TableColumn SttHienThiColumn
		{
			get
			{
				return KskDmucKhachhang.Schema.Columns[8];
			}
		}

		// Token: 0x170010D1 RID: 4305
		// (get) Token: 0x06002B0C RID: 11020 RVA: 0x000A43FC File Offset: 0x000A25FC
		public static TableSchema.TableColumn SoHopDongColumn
		{
			get
			{
				return KskDmucKhachhang.Schema.Columns[9];
			}
		}

		// Token: 0x170010D2 RID: 4306
		// (get) Token: 0x06002B0D RID: 11021 RVA: 0x000A4420 File Offset: 0x000A2620
		public static TableSchema.TableColumn NgayHopDongColumn
		{
			get
			{
				return KskDmucKhachhang.Schema.Columns[10];
			}
		}

		// Token: 0x170010D3 RID: 4307
		// (get) Token: 0x06002B0E RID: 11022 RVA: 0x000A4444 File Offset: 0x000A2644
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return KskDmucKhachhang.Schema.Columns[11];
			}
		}

		// Token: 0x170010D4 RID: 4308
		// (get) Token: 0x06002B0F RID: 11023 RVA: 0x000A4468 File Offset: 0x000A2668
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return KskDmucKhachhang.Schema.Columns[12];
			}
		}

		// Token: 0x170010D5 RID: 4309
		// (get) Token: 0x06002B10 RID: 11024 RVA: 0x000A448C File Offset: 0x000A268C
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return KskDmucKhachhang.Schema.Columns[13];
			}
		}

		// Token: 0x170010D6 RID: 4310
		// (get) Token: 0x06002B11 RID: 11025 RVA: 0x000A44B0 File Offset: 0x000A26B0
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return KskDmucKhachhang.Schema.Columns[14];
			}
		}

		// Token: 0x06002B12 RID: 11026 RVA: 0x000A44D4 File Offset: 0x000A26D4
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06002B13 RID: 11027 RVA: 0x000A44EC File Offset: 0x000A26EC
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06002B14 RID: 11028 RVA: 0x000A4504 File Offset: 0x000A2704
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06002B15 RID: 11029 RVA: 0x000A450C File Offset: 0x000A270C
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002B16 RID: 11030 RVA: 0x000A4515 File Offset: 0x000A2715
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002B17 RID: 11031 RVA: 0x000A451E File Offset: 0x000A271E
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002B18 RID: 11032 RVA: 0x000A4528 File Offset: 0x000A2728
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06002B19 RID: 11033 RVA: 0x000A4540 File Offset: 0x000A2740
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06002B1A RID: 11034 RVA: 0x000A4558 File Offset: 0x000A2758
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06002B1B RID: 11035 RVA: 0x000A4570 File Offset: 0x000A2770
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06002B1C RID: 11036 RVA: 0x000A4588 File Offset: 0x000A2788
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06002B1D RID: 11037 RVA: 0x000A45A0 File Offset: 0x000A27A0
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06002B1E RID: 11038 RVA: 0x000A45B7 File Offset: 0x000A27B7
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06002B1F RID: 11039 RVA: 0x000A45BF File Offset: 0x000A27BF
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06002B20 RID: 11040 RVA: 0x000A45C7 File Offset: 0x000A27C7
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06002B21 RID: 11041 RVA: 0x000A45D0 File Offset: 0x000A27D0
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06002B22 RID: 11042 RVA: 0x000A45E8 File Offset: 0x000A27E8
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06002B23 RID: 11043 RVA: 0x000A4600 File Offset: 0x000A2800
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06002B24 RID: 11044 RVA: 0x000A4618 File Offset: 0x000A2818
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06002B25 RID: 11045 RVA: 0x000A462F File Offset: 0x000A282F
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06002B26 RID: 11046 RVA: 0x000A463C File Offset: 0x000A283C
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06002B27 RID: 11047 RVA: 0x000A4654 File Offset: 0x000A2854
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06002B28 RID: 11048 RVA: 0x000A466C File Offset: 0x000A286C
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06002B29 RID: 11049 RVA: 0x000A4684 File Offset: 0x000A2884
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06002B2A RID: 11050 RVA: 0x000A469C File Offset: 0x000A289C
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06002B2B RID: 11051 RVA: 0x000A46B4 File Offset: 0x000A28B4
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06002B2C RID: 11052 RVA: 0x000A46C0 File Offset: 0x000A28C0
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06002B2D RID: 11053 RVA: 0x000A46D7 File Offset: 0x000A28D7
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06002B2E RID: 11054 RVA: 0x000A46E0 File Offset: 0x000A28E0
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06002B2F RID: 11055 RVA: 0x000A46EC File Offset: 0x000A28EC
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06002B30 RID: 11056 RVA: 0x000A4703 File Offset: 0x000A2903
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06002B31 RID: 11057 RVA: 0x000A470B File Offset: 0x000A290B
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06002B32 RID: 11058 RVA: 0x000A4713 File Offset: 0x000A2913
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06002B33 RID: 11059 RVA: 0x000A471C File Offset: 0x000A291C
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06002B34 RID: 11060 RVA: 0x000A4733 File Offset: 0x000A2933
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06002B35 RID: 11061 RVA: 0x000A473C File Offset: 0x000A293C
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06002B36 RID: 11062 RVA: 0x000A4753 File Offset: 0x000A2953
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06002B37 RID: 11063 RVA: 0x000A475C File Offset: 0x000A295C
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06002B38 RID: 11064 RVA: 0x000A4774 File Offset: 0x000A2974
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06002B39 RID: 11065 RVA: 0x000A478C File Offset: 0x000A298C
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000140 RID: 320
		public struct Columns
		{
			// Token: 0x04000926 RID: 2342
			public static string IdKhachHang = "IdKhachHang";

			// Token: 0x04000927 RID: 2343
			public static string MaKhachHang = "MaKhachHang";

			// Token: 0x04000928 RID: 2344
			public static string TenKhachHang = "TenKhachHang";

			// Token: 0x04000929 RID: 2345
			public static string SoDienThoai = "SoDienThoai";

			// Token: 0x0400092A RID: 2346
			public static string NguoiDaiDien = "NguoiDaiDien";

			// Token: 0x0400092B RID: 2347
			public static string DiaChi = "DiaChi";

			// Token: 0x0400092C RID: 2348
			public static string MaSoThue = "MaSoThue";

			// Token: 0x0400092D RID: 2349
			public static string TrangThai = "TrangThai";

			// Token: 0x0400092E RID: 2350
			public static string SttHienThi = "SttHienThi";

			// Token: 0x0400092F RID: 2351
			public static string SoHopDong = "SoHopDong";

			// Token: 0x04000930 RID: 2352
			public static string NgayHopDong = "NgayHopDong";

			// Token: 0x04000931 RID: 2353
			public static string NgayTao = "NgayTao";

			// Token: 0x04000932 RID: 2354
			public static string NguoiTao = "NguoiTao";

			// Token: 0x04000933 RID: 2355
			public static string NgaySua = "NgaySua";

			// Token: 0x04000934 RID: 2356
			public static string NguoiSua = "NguoiSua";
		}
	}
}
