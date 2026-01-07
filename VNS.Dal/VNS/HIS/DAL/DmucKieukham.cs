using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200004B RID: 75
	[Serializable]
	public class DmucKieukham : ActiveRecord<DmucKieukham>, IActiveRecord, IRecordBase
	{
		// Token: 0x06000722 RID: 1826 RVA: 0x00018DC8 File Offset: 0x00016FC8
		public DmucKieukham()
		{
			DmucKieukham.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06000723 RID: 1827 RVA: 0x00018DE7 File Offset: 0x00016FE7
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06000724 RID: 1828 RVA: 0x00018DF4 File Offset: 0x00016FF4
		public DmucKieukham(bool useDatabaseDefaults)
		{
			DmucKieukham.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06000725 RID: 1829 RVA: 0x00018E26 File Offset: 0x00017026
		public DmucKieukham(object keyID)
		{
			DmucKieukham.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06000726 RID: 1830 RVA: 0x00018E46 File Offset: 0x00017046
		public DmucKieukham(string columnName, object columnValue)
		{
			DmucKieukham.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06000727 RID: 1831 RVA: 0x00018E67 File Offset: 0x00017067
		protected static void SetSQLProps()
		{
			DmucKieukham.GetTableSchema();
		}

		// Token: 0x06000728 RID: 1832 RVA: 0x00018E70 File Offset: 0x00017070
		public static Query CreateQuery()
		{
			return new Query(DmucKieukham.Schema);
		}

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x06000729 RID: 1833 RVA: 0x00018E8C File Offset: 0x0001708C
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

		// Token: 0x0600072A RID: 1834 RVA: 0x00018EB8 File Offset: 0x000170B8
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

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x0600072B RID: 1835 RVA: 0x000195D8 File Offset: 0x000177D8
		// (set) Token: 0x0600072C RID: 1836 RVA: 0x000195F5 File Offset: 0x000177F5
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

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x0600072D RID: 1837 RVA: 0x0001960C File Offset: 0x0001780C
		// (set) Token: 0x0600072E RID: 1838 RVA: 0x00019629 File Offset: 0x00017829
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

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x0600072F RID: 1839 RVA: 0x0001963C File Offset: 0x0001783C
		// (set) Token: 0x06000730 RID: 1840 RVA: 0x00019659 File Offset: 0x00017859
		[Bindable(true)]
		[XmlAttribute("TenKieukham")]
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

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x06000731 RID: 1841 RVA: 0x0001966C File Offset: 0x0001786C
		// (set) Token: 0x06000732 RID: 1842 RVA: 0x00019689 File Offset: 0x00017889
		[XmlAttribute("DonGia")]
		[Bindable(true)]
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

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x06000733 RID: 1843 RVA: 0x000196A0 File Offset: 0x000178A0
		// (set) Token: 0x06000734 RID: 1844 RVA: 0x000196BD File Offset: 0x000178BD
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

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x06000735 RID: 1845 RVA: 0x000196D4 File Offset: 0x000178D4
		// (set) Token: 0x06000736 RID: 1846 RVA: 0x000196F1 File Offset: 0x000178F1
		[XmlAttribute("PhuthuTraituyen")]
		[Bindable(true)]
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

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x06000737 RID: 1847 RVA: 0x00019708 File Offset: 0x00017908
		// (set) Token: 0x06000738 RID: 1848 RVA: 0x00019725 File Offset: 0x00017925
		[Bindable(true)]
		[XmlAttribute("SttHthi")]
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

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x06000739 RID: 1849 RVA: 0x0001973C File Offset: 0x0001793C
		// (set) Token: 0x0600073A RID: 1850 RVA: 0x00019759 File Offset: 0x00017959
		[XmlAttribute("MaDoituongkcb")]
		[Bindable(true)]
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

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x0600073B RID: 1851 RVA: 0x0001976C File Offset: 0x0001796C
		// (set) Token: 0x0600073C RID: 1852 RVA: 0x00019789 File Offset: 0x00017989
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

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x0600073D RID: 1853 RVA: 0x0001979C File Offset: 0x0001799C
		// (set) Token: 0x0600073E RID: 1854 RVA: 0x000197B9 File Offset: 0x000179B9
		[Bindable(true)]
		[XmlAttribute("TrangThai")]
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

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x0600073F RID: 1855 RVA: 0x000197D0 File Offset: 0x000179D0
		// (set) Token: 0x06000740 RID: 1856 RVA: 0x000197ED File Offset: 0x000179ED
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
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

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x06000741 RID: 1857 RVA: 0x00019800 File Offset: 0x00017A00
		// (set) Token: 0x06000742 RID: 1858 RVA: 0x0001981D File Offset: 0x00017A1D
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

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x06000743 RID: 1859 RVA: 0x00019834 File Offset: 0x00017A34
		// (set) Token: 0x06000744 RID: 1860 RVA: 0x00019851 File Offset: 0x00017A51
		[Bindable(true)]
		[XmlAttribute("NguoiSua")]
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

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x06000745 RID: 1861 RVA: 0x00019864 File Offset: 0x00017A64
		// (set) Token: 0x06000746 RID: 1862 RVA: 0x00019881 File Offset: 0x00017A81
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

		// Token: 0x06000747 RID: 1863 RVA: 0x00019898 File Offset: 0x00017A98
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

		// Token: 0x06000748 RID: 1864 RVA: 0x0001995C File Offset: 0x00017B5C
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

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x06000749 RID: 1865 RVA: 0x00019A34 File Offset: 0x00017C34
		public static TableSchema.TableColumn IdKieukhamColumn
		{
			get
			{
				return DmucKieukham.Schema.Columns[0];
			}
		}

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x0600074A RID: 1866 RVA: 0x00019A58 File Offset: 0x00017C58
		public static TableSchema.TableColumn MaKieukhamColumn
		{
			get
			{
				return DmucKieukham.Schema.Columns[1];
			}
		}

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x0600074B RID: 1867 RVA: 0x00019A7C File Offset: 0x00017C7C
		public static TableSchema.TableColumn TenKieukhamColumn
		{
			get
			{
				return DmucKieukham.Schema.Columns[2];
			}
		}

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x0600074C RID: 1868 RVA: 0x00019AA0 File Offset: 0x00017CA0
		public static TableSchema.TableColumn DonGiaColumn
		{
			get
			{
				return DmucKieukham.Schema.Columns[3];
			}
		}

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x0600074D RID: 1869 RVA: 0x00019AC4 File Offset: 0x00017CC4
		public static TableSchema.TableColumn PhuthuDungtuyenColumn
		{
			get
			{
				return DmucKieukham.Schema.Columns[4];
			}
		}

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x0600074E RID: 1870 RVA: 0x00019AE8 File Offset: 0x00017CE8
		public static TableSchema.TableColumn PhuthuTraituyenColumn
		{
			get
			{
				return DmucKieukham.Schema.Columns[5];
			}
		}

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x0600074F RID: 1871 RVA: 0x00019B0C File Offset: 0x00017D0C
		public static TableSchema.TableColumn SttHthiColumn
		{
			get
			{
				return DmucKieukham.Schema.Columns[6];
			}
		}

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x06000750 RID: 1872 RVA: 0x00019B30 File Offset: 0x00017D30
		public static TableSchema.TableColumn MaDoituongkcbColumn
		{
			get
			{
				return DmucKieukham.Schema.Columns[7];
			}
		}

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x06000751 RID: 1873 RVA: 0x00019B54 File Offset: 0x00017D54
		public static TableSchema.TableColumn NhomBaocaoColumn
		{
			get
			{
				return DmucKieukham.Schema.Columns[8];
			}
		}

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x06000752 RID: 1874 RVA: 0x00019B78 File Offset: 0x00017D78
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return DmucKieukham.Schema.Columns[9];
			}
		}

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x06000753 RID: 1875 RVA: 0x00019B9C File Offset: 0x00017D9C
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return DmucKieukham.Schema.Columns[10];
			}
		}

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x06000754 RID: 1876 RVA: 0x00019BC0 File Offset: 0x00017DC0
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return DmucKieukham.Schema.Columns[11];
			}
		}

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x06000755 RID: 1877 RVA: 0x00019BE4 File Offset: 0x00017DE4
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return DmucKieukham.Schema.Columns[12];
			}
		}

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x06000756 RID: 1878 RVA: 0x00019C08 File Offset: 0x00017E08
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return DmucKieukham.Schema.Columns[13];
			}
		}

		// Token: 0x06000757 RID: 1879 RVA: 0x00019C2C File Offset: 0x00017E2C
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06000758 RID: 1880 RVA: 0x00019C44 File Offset: 0x00017E44
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06000759 RID: 1881 RVA: 0x00019C5C File Offset: 0x00017E5C
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x0600075A RID: 1882 RVA: 0x00019C64 File Offset: 0x00017E64
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600075B RID: 1883 RVA: 0x00019C6D File Offset: 0x00017E6D
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600075C RID: 1884 RVA: 0x00019C76 File Offset: 0x00017E76
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600075D RID: 1885 RVA: 0x00019C80 File Offset: 0x00017E80
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x0600075E RID: 1886 RVA: 0x00019C98 File Offset: 0x00017E98
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x0600075F RID: 1887 RVA: 0x00019CB0 File Offset: 0x00017EB0
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06000760 RID: 1888 RVA: 0x00019CC8 File Offset: 0x00017EC8
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06000761 RID: 1889 RVA: 0x00019CE0 File Offset: 0x00017EE0
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06000762 RID: 1890 RVA: 0x00019CF8 File Offset: 0x00017EF8
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06000763 RID: 1891 RVA: 0x00019D0F File Offset: 0x00017F0F
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06000764 RID: 1892 RVA: 0x00019D17 File Offset: 0x00017F17
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06000765 RID: 1893 RVA: 0x00019D1F File Offset: 0x00017F1F
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06000766 RID: 1894 RVA: 0x00019D28 File Offset: 0x00017F28
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06000767 RID: 1895 RVA: 0x00019D40 File Offset: 0x00017F40
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06000768 RID: 1896 RVA: 0x00019D58 File Offset: 0x00017F58
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06000769 RID: 1897 RVA: 0x00019D70 File Offset: 0x00017F70
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x0600076A RID: 1898 RVA: 0x00019D87 File Offset: 0x00017F87
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x0600076B RID: 1899 RVA: 0x00019D94 File Offset: 0x00017F94
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x0600076C RID: 1900 RVA: 0x00019DAC File Offset: 0x00017FAC
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x0600076D RID: 1901 RVA: 0x00019DC4 File Offset: 0x00017FC4
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x0600076E RID: 1902 RVA: 0x00019DDC File Offset: 0x00017FDC
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x0600076F RID: 1903 RVA: 0x00019DF4 File Offset: 0x00017FF4
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06000770 RID: 1904 RVA: 0x00019E0C File Offset: 0x0001800C
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06000771 RID: 1905 RVA: 0x00019E18 File Offset: 0x00018018
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06000772 RID: 1906 RVA: 0x00019E2F File Offset: 0x0001802F
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06000773 RID: 1907 RVA: 0x00019E38 File Offset: 0x00018038
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06000774 RID: 1908 RVA: 0x00019E44 File Offset: 0x00018044
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06000775 RID: 1909 RVA: 0x00019E5B File Offset: 0x0001805B
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06000776 RID: 1910 RVA: 0x00019E63 File Offset: 0x00018063
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06000777 RID: 1911 RVA: 0x00019E6B File Offset: 0x0001806B
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06000778 RID: 1912 RVA: 0x00019E74 File Offset: 0x00018074
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06000779 RID: 1913 RVA: 0x00019E8B File Offset: 0x0001808B
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x0600077A RID: 1914 RVA: 0x00019E94 File Offset: 0x00018094
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x0600077B RID: 1915 RVA: 0x00019EAB File Offset: 0x000180AB
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x0600077C RID: 1916 RVA: 0x00019EB4 File Offset: 0x000180B4
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x0600077D RID: 1917 RVA: 0x00019ECC File Offset: 0x000180CC
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x0600077E RID: 1918 RVA: 0x00019EE4 File Offset: 0x000180E4
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x0200004C RID: 76
		public struct Columns
		{
			// Token: 0x040001A3 RID: 419
			public static string IdKieukham = "id_kieukham";

			// Token: 0x040001A4 RID: 420
			public static string MaKieukham = "ma_kieukham";

			// Token: 0x040001A5 RID: 421
			public static string TenKieukham = "ten_kieukham";

			// Token: 0x040001A6 RID: 422
			public static string DonGia = "don_gia";

			// Token: 0x040001A7 RID: 423
			public static string PhuthuDungtuyen = "phuthu_dungtuyen";

			// Token: 0x040001A8 RID: 424
			public static string PhuthuTraituyen = "phuthu_traituyen";

			// Token: 0x040001A9 RID: 425
			public static string SttHthi = "stt_hthi";

			// Token: 0x040001AA RID: 426
			public static string MaDoituongkcb = "ma_doituongkcb";

			// Token: 0x040001AB RID: 427
			public static string NhomBaocao = "nhom_baocao";

			// Token: 0x040001AC RID: 428
			public static string TrangThai = "trang_thai";

			// Token: 0x040001AD RID: 429
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x040001AE RID: 430
			public static string NgayTao = "ngay_tao";

			// Token: 0x040001AF RID: 431
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x040001B0 RID: 432
			public static string NgaySua = "ngay_sua";
		}
	}
}
