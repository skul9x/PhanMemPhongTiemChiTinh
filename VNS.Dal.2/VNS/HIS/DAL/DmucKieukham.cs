using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200005B RID: 91
	[Serializable]
	public class DmucKieukham : ActiveRecord<DmucKieukham>, IActiveRecord, IRecordBase
	{
		// Token: 0x06000905 RID: 2309 RVA: 0x0001EFA8 File Offset: 0x0001D1A8
		public DmucKieukham()
		{
			DmucKieukham.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06000906 RID: 2310 RVA: 0x0001EFC7 File Offset: 0x0001D1C7
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06000907 RID: 2311 RVA: 0x0001EFD4 File Offset: 0x0001D1D4
		public DmucKieukham(bool useDatabaseDefaults)
		{
			DmucKieukham.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06000908 RID: 2312 RVA: 0x0001F006 File Offset: 0x0001D206
		public DmucKieukham(object keyID)
		{
			DmucKieukham.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06000909 RID: 2313 RVA: 0x0001F026 File Offset: 0x0001D226
		public DmucKieukham(string columnName, object columnValue)
		{
			DmucKieukham.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x0600090A RID: 2314 RVA: 0x0001F047 File Offset: 0x0001D247
		protected static void SetSQLProps()
		{
			DmucKieukham.GetTableSchema();
		}

		// Token: 0x0600090B RID: 2315 RVA: 0x0001F050 File Offset: 0x0001D250
		public static Query CreateQuery()
		{
			return new Query(DmucKieukham.Schema);
		}

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x0600090C RID: 2316 RVA: 0x0001F06C File Offset: 0x0001D26C
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<DmucKieukham>.BaseSchema == null)
				{
					DmucKieukham.SetSQLProps();
				}
				return RecordBase<DmucKieukham>.BaseSchema;
			}
		}

		// Token: 0x0600090D RID: 2317 RVA: 0x0001F098 File Offset: 0x0001D298
		private static void GetTableSchema()
		{
			if (!RecordBase<DmucKieukham>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("dmuc_kieukham", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_kieukham";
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
				tableColumn2.ColumnName = "ma_kieukham";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 10;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = true;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "('')";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "ten_kieukham";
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
				tableColumn4.ColumnName = "don_gia";
				tableColumn4.DataType = DbType.Decimal;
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
				tableColumn5.ColumnName = "phuthu_dungtuyen";
				tableColumn5.DataType = DbType.Decimal;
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
				tableColumn6.ColumnName = "phuthu_traituyen";
				tableColumn6.DataType = DbType.Decimal;
				tableColumn6.MaxLength = 0;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = true;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "stt_hthi";
				tableColumn7.DataType = DbType.Int16;
				tableColumn7.MaxLength = 0;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "((0))";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "ma_doituongkcb";
				tableColumn8.DataType = DbType.String;
				tableColumn8.MaxLength = 5;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = true;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "nhom_baocao";
				tableColumn9.DataType = DbType.String;
				tableColumn9.MaxLength = 20;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "trang_thai";
				tableColumn10.DataType = DbType.Byte;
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
				tableColumn11.DataType = DbType.String;
				tableColumn11.MaxLength = 30;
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
				RecordBase<DmucKieukham>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("dmuc_kieukham", table);
			}
		}

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x0600090E RID: 2318 RVA: 0x0001F7B8 File Offset: 0x0001D9B8
		// (set) Token: 0x0600090F RID: 2319 RVA: 0x0001F7D5 File Offset: 0x0001D9D5
		[XmlAttribute("IdKieukham")]
		[Bindable(true)]
		public short IdKieukham
		{
			get
			{
				return base.GetColumnValue<short>(DmucKieukham.Columns.IdKieukham);
			}
			set
			{
				base.SetColumnValue(DmucKieukham.Columns.IdKieukham, value);
			}
		}

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x06000910 RID: 2320 RVA: 0x0001F7EC File Offset: 0x0001D9EC
		// (set) Token: 0x06000911 RID: 2321 RVA: 0x0001F809 File Offset: 0x0001DA09
		[XmlAttribute("MaKieukham")]
		[Bindable(true)]
		public string MaKieukham
		{
			get
			{
				return base.GetColumnValue<string>(DmucKieukham.Columns.MaKieukham);
			}
			set
			{
				base.SetColumnValue(DmucKieukham.Columns.MaKieukham, value);
			}
		}

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x06000912 RID: 2322 RVA: 0x0001F81C File Offset: 0x0001DA1C
		// (set) Token: 0x06000913 RID: 2323 RVA: 0x0001F839 File Offset: 0x0001DA39
		[XmlAttribute("TenKieukham")]
		[Bindable(true)]
		public string TenKieukham
		{
			get
			{
				return base.GetColumnValue<string>(DmucKieukham.Columns.TenKieukham);
			}
			set
			{
				base.SetColumnValue(DmucKieukham.Columns.TenKieukham, value);
			}
		}

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x06000914 RID: 2324 RVA: 0x0001F84C File Offset: 0x0001DA4C
		// (set) Token: 0x06000915 RID: 2325 RVA: 0x0001F869 File Offset: 0x0001DA69
		[Bindable(true)]
		[XmlAttribute("DonGia")]
		public decimal? DonGia
		{
			get
			{
				return base.GetColumnValue<decimal?>(DmucKieukham.Columns.DonGia);
			}
			set
			{
				base.SetColumnValue(DmucKieukham.Columns.DonGia, value);
			}
		}

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x06000916 RID: 2326 RVA: 0x0001F880 File Offset: 0x0001DA80
		// (set) Token: 0x06000917 RID: 2327 RVA: 0x0001F89D File Offset: 0x0001DA9D
		[Bindable(true)]
		[XmlAttribute("PhuthuDungtuyen")]
		public decimal? PhuthuDungtuyen
		{
			get
			{
				return base.GetColumnValue<decimal?>(DmucKieukham.Columns.PhuthuDungtuyen);
			}
			set
			{
				base.SetColumnValue(DmucKieukham.Columns.PhuthuDungtuyen, value);
			}
		}

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x06000918 RID: 2328 RVA: 0x0001F8B4 File Offset: 0x0001DAB4
		// (set) Token: 0x06000919 RID: 2329 RVA: 0x0001F8D1 File Offset: 0x0001DAD1
		[Bindable(true)]
		[XmlAttribute("PhuthuTraituyen")]
		public decimal? PhuthuTraituyen
		{
			get
			{
				return base.GetColumnValue<decimal?>(DmucKieukham.Columns.PhuthuTraituyen);
			}
			set
			{
				base.SetColumnValue(DmucKieukham.Columns.PhuthuTraituyen, value);
			}
		}

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x0600091A RID: 2330 RVA: 0x0001F8E8 File Offset: 0x0001DAE8
		// (set) Token: 0x0600091B RID: 2331 RVA: 0x0001F905 File Offset: 0x0001DB05
		[XmlAttribute("SttHthi")]
		[Bindable(true)]
		public short? SttHthi
		{
			get
			{
				return base.GetColumnValue<short?>(DmucKieukham.Columns.SttHthi);
			}
			set
			{
				base.SetColumnValue(DmucKieukham.Columns.SttHthi, value);
			}
		}

		// Token: 0x17000321 RID: 801
		// (get) Token: 0x0600091C RID: 2332 RVA: 0x0001F91C File Offset: 0x0001DB1C
		// (set) Token: 0x0600091D RID: 2333 RVA: 0x0001F939 File Offset: 0x0001DB39
		[Bindable(true)]
		[XmlAttribute("MaDoituongkcb")]
		public string MaDoituongkcb
		{
			get
			{
				return base.GetColumnValue<string>(DmucKieukham.Columns.MaDoituongkcb);
			}
			set
			{
				base.SetColumnValue(DmucKieukham.Columns.MaDoituongkcb, value);
			}
		}

		// Token: 0x17000322 RID: 802
		// (get) Token: 0x0600091E RID: 2334 RVA: 0x0001F94C File Offset: 0x0001DB4C
		// (set) Token: 0x0600091F RID: 2335 RVA: 0x0001F969 File Offset: 0x0001DB69
		[XmlAttribute("NhomBaocao")]
		[Bindable(true)]
		public string NhomBaocao
		{
			get
			{
				return base.GetColumnValue<string>(DmucKieukham.Columns.NhomBaocao);
			}
			set
			{
				base.SetColumnValue(DmucKieukham.Columns.NhomBaocao, value);
			}
		}

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x06000920 RID: 2336 RVA: 0x0001F97C File Offset: 0x0001DB7C
		// (set) Token: 0x06000921 RID: 2337 RVA: 0x0001F999 File Offset: 0x0001DB99
		[XmlAttribute("TrangThai")]
		[Bindable(true)]
		public byte? TrangThai
		{
			get
			{
				return base.GetColumnValue<byte?>(DmucKieukham.Columns.TrangThai);
			}
			set
			{
				base.SetColumnValue(DmucKieukham.Columns.TrangThai, value);
			}
		}

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x06000922 RID: 2338 RVA: 0x0001F9B0 File Offset: 0x0001DBB0
		// (set) Token: 0x06000923 RID: 2339 RVA: 0x0001F9CD File Offset: 0x0001DBCD
		[Bindable(true)]
		[XmlAttribute("NguoiTao")]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(DmucKieukham.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(DmucKieukham.Columns.NguoiTao, value);
			}
		}

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x06000924 RID: 2340 RVA: 0x0001F9E0 File Offset: 0x0001DBE0
		// (set) Token: 0x06000925 RID: 2341 RVA: 0x0001F9FD File Offset: 0x0001DBFD
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
		public DateTime? NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(DmucKieukham.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(DmucKieukham.Columns.NgayTao, value);
			}
		}

		// Token: 0x17000326 RID: 806
		// (get) Token: 0x06000926 RID: 2342 RVA: 0x0001FA14 File Offset: 0x0001DC14
		// (set) Token: 0x06000927 RID: 2343 RVA: 0x0001FA31 File Offset: 0x0001DC31
		[XmlAttribute("NguoiSua")]
		[Bindable(true)]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(DmucKieukham.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(DmucKieukham.Columns.NguoiSua, value);
			}
		}

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x06000928 RID: 2344 RVA: 0x0001FA44 File Offset: 0x0001DC44
		// (set) Token: 0x06000929 RID: 2345 RVA: 0x0001FA61 File Offset: 0x0001DC61
		[Bindable(true)]
		[XmlAttribute("NgaySua")]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(DmucKieukham.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(DmucKieukham.Columns.NgaySua, value);
			}
		}

		// Token: 0x0600092A RID: 2346 RVA: 0x0001FA78 File Offset: 0x0001DC78
		public static void Insert(string varMaKieukham, string varTenKieukham, decimal? varDonGia, decimal? varPhuthuDungtuyen, decimal? varPhuthuTraituyen, short? varSttHthi, string varMaDoituongkcb, string varNhomBaocao, byte? varTrangThai, string varNguoiTao, DateTime? varNgayTao, string varNguoiSua, DateTime? varNgaySua)
		{
			DmucKieukham dmucKieukham = new DmucKieukham();
			dmucKieukham.MaKieukham = varMaKieukham;
			dmucKieukham.TenKieukham = varTenKieukham;
			dmucKieukham.DonGia = varDonGia;
			dmucKieukham.PhuthuDungtuyen = varPhuthuDungtuyen;
			dmucKieukham.PhuthuTraituyen = varPhuthuTraituyen;
			dmucKieukham.SttHthi = varSttHthi;
			dmucKieukham.MaDoituongkcb = varMaDoituongkcb;
			dmucKieukham.NhomBaocao = varNhomBaocao;
			dmucKieukham.TrangThai = varTrangThai;
			dmucKieukham.NguoiTao = varNguoiTao;
			dmucKieukham.NgayTao = varNgayTao;
			dmucKieukham.NguoiSua = varNguoiSua;
			dmucKieukham.NgaySua = varNgaySua;
			if (HttpContext.Current != null)
			{
				dmucKieukham.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucKieukham.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x0600092B RID: 2347 RVA: 0x0001FB3C File Offset: 0x0001DD3C
		public static void Update(short varIdKieukham, string varMaKieukham, string varTenKieukham, decimal? varDonGia, decimal? varPhuthuDungtuyen, decimal? varPhuthuTraituyen, short? varSttHthi, string varMaDoituongkcb, string varNhomBaocao, byte? varTrangThai, string varNguoiTao, DateTime? varNgayTao, string varNguoiSua, DateTime? varNgaySua)
		{
			DmucKieukham dmucKieukham = new DmucKieukham();
			dmucKieukham.IdKieukham = varIdKieukham;
			dmucKieukham.MaKieukham = varMaKieukham;
			dmucKieukham.TenKieukham = varTenKieukham;
			dmucKieukham.DonGia = varDonGia;
			dmucKieukham.PhuthuDungtuyen = varPhuthuDungtuyen;
			dmucKieukham.PhuthuTraituyen = varPhuthuTraituyen;
			dmucKieukham.SttHthi = varSttHthi;
			dmucKieukham.MaDoituongkcb = varMaDoituongkcb;
			dmucKieukham.NhomBaocao = varNhomBaocao;
			dmucKieukham.TrangThai = varTrangThai;
			dmucKieukham.NguoiTao = varNguoiTao;
			dmucKieukham.NgayTao = varNgayTao;
			dmucKieukham.NguoiSua = varNguoiSua;
			dmucKieukham.NgaySua = varNgaySua;
			dmucKieukham.IsNew = false;
			if (HttpContext.Current != null)
			{
				dmucKieukham.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucKieukham.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000328 RID: 808
		// (get) Token: 0x0600092C RID: 2348 RVA: 0x0001FC14 File Offset: 0x0001DE14
		public static TableSchema.TableColumn IdKieukhamColumn
		{
			get
			{
				return DmucKieukham.Schema.Columns[0];
			}
		}

		// Token: 0x17000329 RID: 809
		// (get) Token: 0x0600092D RID: 2349 RVA: 0x0001FC38 File Offset: 0x0001DE38
		public static TableSchema.TableColumn MaKieukhamColumn
		{
			get
			{
				return DmucKieukham.Schema.Columns[1];
			}
		}

		// Token: 0x1700032A RID: 810
		// (get) Token: 0x0600092E RID: 2350 RVA: 0x0001FC5C File Offset: 0x0001DE5C
		public static TableSchema.TableColumn TenKieukhamColumn
		{
			get
			{
				return DmucKieukham.Schema.Columns[2];
			}
		}

		// Token: 0x1700032B RID: 811
		// (get) Token: 0x0600092F RID: 2351 RVA: 0x0001FC80 File Offset: 0x0001DE80
		public static TableSchema.TableColumn DonGiaColumn
		{
			get
			{
				return DmucKieukham.Schema.Columns[3];
			}
		}

		// Token: 0x1700032C RID: 812
		// (get) Token: 0x06000930 RID: 2352 RVA: 0x0001FCA4 File Offset: 0x0001DEA4
		public static TableSchema.TableColumn PhuthuDungtuyenColumn
		{
			get
			{
				return DmucKieukham.Schema.Columns[4];
			}
		}

		// Token: 0x1700032D RID: 813
		// (get) Token: 0x06000931 RID: 2353 RVA: 0x0001FCC8 File Offset: 0x0001DEC8
		public static TableSchema.TableColumn PhuthuTraituyenColumn
		{
			get
			{
				return DmucKieukham.Schema.Columns[5];
			}
		}

		// Token: 0x1700032E RID: 814
		// (get) Token: 0x06000932 RID: 2354 RVA: 0x0001FCEC File Offset: 0x0001DEEC
		public static TableSchema.TableColumn SttHthiColumn
		{
			get
			{
				return DmucKieukham.Schema.Columns[6];
			}
		}

		// Token: 0x1700032F RID: 815
		// (get) Token: 0x06000933 RID: 2355 RVA: 0x0001FD10 File Offset: 0x0001DF10
		public static TableSchema.TableColumn MaDoituongkcbColumn
		{
			get
			{
				return DmucKieukham.Schema.Columns[7];
			}
		}

		// Token: 0x17000330 RID: 816
		// (get) Token: 0x06000934 RID: 2356 RVA: 0x0001FD34 File Offset: 0x0001DF34
		public static TableSchema.TableColumn NhomBaocaoColumn
		{
			get
			{
				return DmucKieukham.Schema.Columns[8];
			}
		}

		// Token: 0x17000331 RID: 817
		// (get) Token: 0x06000935 RID: 2357 RVA: 0x0001FD58 File Offset: 0x0001DF58
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return DmucKieukham.Schema.Columns[9];
			}
		}

		// Token: 0x17000332 RID: 818
		// (get) Token: 0x06000936 RID: 2358 RVA: 0x0001FD7C File Offset: 0x0001DF7C
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return DmucKieukham.Schema.Columns[10];
			}
		}

		// Token: 0x17000333 RID: 819
		// (get) Token: 0x06000937 RID: 2359 RVA: 0x0001FDA0 File Offset: 0x0001DFA0
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return DmucKieukham.Schema.Columns[11];
			}
		}

		// Token: 0x17000334 RID: 820
		// (get) Token: 0x06000938 RID: 2360 RVA: 0x0001FDC4 File Offset: 0x0001DFC4
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return DmucKieukham.Schema.Columns[12];
			}
		}

		// Token: 0x17000335 RID: 821
		// (get) Token: 0x06000939 RID: 2361 RVA: 0x0001FDE8 File Offset: 0x0001DFE8
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return DmucKieukham.Schema.Columns[13];
			}
		}

		// Token: 0x0600093A RID: 2362 RVA: 0x0001FE0C File Offset: 0x0001E00C
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x0600093B RID: 2363 RVA: 0x0001FE24 File Offset: 0x0001E024
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x0600093C RID: 2364 RVA: 0x0001FE3C File Offset: 0x0001E03C
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x0600093D RID: 2365 RVA: 0x0001FE44 File Offset: 0x0001E044
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600093E RID: 2366 RVA: 0x0001FE4D File Offset: 0x0001E04D
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600093F RID: 2367 RVA: 0x0001FE56 File Offset: 0x0001E056
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000940 RID: 2368 RVA: 0x0001FE60 File Offset: 0x0001E060
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06000941 RID: 2369 RVA: 0x0001FE78 File Offset: 0x0001E078
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06000942 RID: 2370 RVA: 0x0001FE90 File Offset: 0x0001E090
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06000943 RID: 2371 RVA: 0x0001FEA8 File Offset: 0x0001E0A8
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06000944 RID: 2372 RVA: 0x0001FEC0 File Offset: 0x0001E0C0
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06000945 RID: 2373 RVA: 0x0001FED8 File Offset: 0x0001E0D8
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06000946 RID: 2374 RVA: 0x0001FEEF File Offset: 0x0001E0EF
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06000947 RID: 2375 RVA: 0x0001FEF7 File Offset: 0x0001E0F7
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06000948 RID: 2376 RVA: 0x0001FEFF File Offset: 0x0001E0FF
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06000949 RID: 2377 RVA: 0x0001FF08 File Offset: 0x0001E108
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x0600094A RID: 2378 RVA: 0x0001FF20 File Offset: 0x0001E120
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x0600094B RID: 2379 RVA: 0x0001FF38 File Offset: 0x0001E138
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x0600094C RID: 2380 RVA: 0x0001FF50 File Offset: 0x0001E150
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x0600094D RID: 2381 RVA: 0x0001FF67 File Offset: 0x0001E167
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x0600094E RID: 2382 RVA: 0x0001FF74 File Offset: 0x0001E174
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x0600094F RID: 2383 RVA: 0x0001FF8C File Offset: 0x0001E18C
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06000950 RID: 2384 RVA: 0x0001FFA4 File Offset: 0x0001E1A4
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06000951 RID: 2385 RVA: 0x0001FFBC File Offset: 0x0001E1BC
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06000952 RID: 2386 RVA: 0x0001FFD4 File Offset: 0x0001E1D4
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06000953 RID: 2387 RVA: 0x0001FFEC File Offset: 0x0001E1EC
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06000954 RID: 2388 RVA: 0x0001FFF8 File Offset: 0x0001E1F8
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06000955 RID: 2389 RVA: 0x0002000F File Offset: 0x0001E20F
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06000956 RID: 2390 RVA: 0x00020018 File Offset: 0x0001E218
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06000957 RID: 2391 RVA: 0x00020024 File Offset: 0x0001E224
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06000958 RID: 2392 RVA: 0x0002003B File Offset: 0x0001E23B
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06000959 RID: 2393 RVA: 0x00020043 File Offset: 0x0001E243
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x0600095A RID: 2394 RVA: 0x0002004B File Offset: 0x0001E24B
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x0600095B RID: 2395 RVA: 0x00020054 File Offset: 0x0001E254
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x0600095C RID: 2396 RVA: 0x0002006B File Offset: 0x0001E26B
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x0600095D RID: 2397 RVA: 0x00020074 File Offset: 0x0001E274
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x0600095E RID: 2398 RVA: 0x0002008B File Offset: 0x0001E28B
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x0600095F RID: 2399 RVA: 0x00020094 File Offset: 0x0001E294
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06000960 RID: 2400 RVA: 0x000200AC File Offset: 0x0001E2AC
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06000961 RID: 2401 RVA: 0x000200C4 File Offset: 0x0001E2C4
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x0200005C RID: 92
		public struct Columns
		{
			// Token: 0x0400021E RID: 542
			public static string IdKieukham = "id_kieukham";

			// Token: 0x0400021F RID: 543
			public static string MaKieukham = "ma_kieukham";

			// Token: 0x04000220 RID: 544
			public static string TenKieukham = "ten_kieukham";

			// Token: 0x04000221 RID: 545
			public static string DonGia = "don_gia";

			// Token: 0x04000222 RID: 546
			public static string PhuthuDungtuyen = "phuthu_dungtuyen";

			// Token: 0x04000223 RID: 547
			public static string PhuthuTraituyen = "phuthu_traituyen";

			// Token: 0x04000224 RID: 548
			public static string SttHthi = "stt_hthi";

			// Token: 0x04000225 RID: 549
			public static string MaDoituongkcb = "ma_doituongkcb";

			// Token: 0x04000226 RID: 550
			public static string NhomBaocao = "nhom_baocao";

			// Token: 0x04000227 RID: 551
			public static string TrangThai = "trang_thai";

			// Token: 0x04000228 RID: 552
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000229 RID: 553
			public static string NgayTao = "ngay_tao";

			// Token: 0x0400022A RID: 554
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x0400022B RID: 555
			public static string NgaySua = "ngay_sua";
		}
	}
}
