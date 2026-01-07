using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000047 RID: 71
	[Serializable]
	public class DmucGoikham : ActiveRecord<DmucGoikham>, IActiveRecord, IRecordBase
	{
		// Token: 0x0600070A RID: 1802 RVA: 0x00018A94 File Offset: 0x00016C94
		public DmucGoikham()
		{
			DmucGoikham.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x0600070B RID: 1803 RVA: 0x00018AB3 File Offset: 0x00016CB3
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x0600070C RID: 1804 RVA: 0x00018AC0 File Offset: 0x00016CC0
		public DmucGoikham(bool useDatabaseDefaults)
		{
			DmucGoikham.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x0600070D RID: 1805 RVA: 0x00018AF2 File Offset: 0x00016CF2
		public DmucGoikham(object keyID)
		{
			DmucGoikham.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x0600070E RID: 1806 RVA: 0x00018B12 File Offset: 0x00016D12
		public DmucGoikham(string columnName, object columnValue)
		{
			DmucGoikham.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x0600070F RID: 1807 RVA: 0x00018B33 File Offset: 0x00016D33
		protected static void SetSQLProps()
		{
			DmucGoikham.GetTableSchema();
		}

		// Token: 0x06000710 RID: 1808 RVA: 0x00018B3C File Offset: 0x00016D3C
		public static Query CreateQuery()
		{
			return new Query(DmucGoikham.Schema);
		}

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x06000711 RID: 1809 RVA: 0x00018B58 File Offset: 0x00016D58
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<DmucGoikham>.BaseSchema == null)
				{
					DmucGoikham.SetSQLProps();
				}
				return RecordBase<DmucGoikham>.BaseSchema;
			}
		}

		// Token: 0x06000712 RID: 1810 RVA: 0x00018B84 File Offset: 0x00016D84
		private static void GetTableSchema()
		{
			if (!RecordBase<DmucGoikham>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("dmuc_goikham", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_goi";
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
				tableColumn2.ColumnName = "ma_goi";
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
				tableColumn3.ColumnName = "ten_goi";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 255;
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
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "maloaigoi";
				tableColumn5.DataType = DbType.String;
				tableColumn5.MaxLength = 20;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = false;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "noitru";
				tableColumn6.DataType = DbType.Byte;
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
				tableColumn7.ColumnName = "songay_sudung";
				tableColumn7.DataType = DbType.Int16;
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
				tableColumn8.ColumnName = "lagoi_maukiemnghiem";
				tableColumn8.DataType = DbType.Byte;
				tableColumn8.MaxLength = 0;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = false;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "((0))";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "motathem";
				tableColumn9.DataType = DbType.String;
				tableColumn9.MaxLength = 10;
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
				tableColumn10.MaxLength = 30;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = false;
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
				tableColumn11.IsNullable = false;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "nguoi_sua";
				tableColumn12.DataType = DbType.String;
				tableColumn12.MaxLength = 30;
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
				RecordBase<DmucGoikham>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("dmuc_goikham", table);
			}
		}

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x06000713 RID: 1811 RVA: 0x0001922C File Offset: 0x0001742C
		// (set) Token: 0x06000714 RID: 1812 RVA: 0x00019249 File Offset: 0x00017449
		[XmlAttribute("IdGoi")]
		[Bindable(true)]
		public int IdGoi
		{
			get
			{
				return base.GetColumnValue<int>(DmucGoikham.Columns.IdGoi);
			}
			set
			{
				base.SetColumnValue(DmucGoikham.Columns.IdGoi, value);
			}
		}

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x06000715 RID: 1813 RVA: 0x00019260 File Offset: 0x00017460
		// (set) Token: 0x06000716 RID: 1814 RVA: 0x0001927D File Offset: 0x0001747D
		[XmlAttribute("MaGoi")]
		[Bindable(true)]
		public string MaGoi
		{
			get
			{
				return base.GetColumnValue<string>(DmucGoikham.Columns.MaGoi);
			}
			set
			{
				base.SetColumnValue(DmucGoikham.Columns.MaGoi, value);
			}
		}

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x06000717 RID: 1815 RVA: 0x00019290 File Offset: 0x00017490
		// (set) Token: 0x06000718 RID: 1816 RVA: 0x000192AD File Offset: 0x000174AD
		[XmlAttribute("TenGoi")]
		[Bindable(true)]
		public string TenGoi
		{
			get
			{
				return base.GetColumnValue<string>(DmucGoikham.Columns.TenGoi);
			}
			set
			{
				base.SetColumnValue(DmucGoikham.Columns.TenGoi, value);
			}
		}

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x06000719 RID: 1817 RVA: 0x000192C0 File Offset: 0x000174C0
		// (set) Token: 0x0600071A RID: 1818 RVA: 0x000192DD File Offset: 0x000174DD
		[XmlAttribute("DonGia")]
		[Bindable(true)]
		public decimal DonGia
		{
			get
			{
				return base.GetColumnValue<decimal>(DmucGoikham.Columns.DonGia);
			}
			set
			{
				base.SetColumnValue(DmucGoikham.Columns.DonGia, value);
			}
		}

		// Token: 0x17000294 RID: 660
		// (get) Token: 0x0600071B RID: 1819 RVA: 0x000192F4 File Offset: 0x000174F4
		// (set) Token: 0x0600071C RID: 1820 RVA: 0x00019311 File Offset: 0x00017511
		[Bindable(true)]
		[XmlAttribute("Maloaigoi")]
		public string Maloaigoi
		{
			get
			{
				return base.GetColumnValue<string>(DmucGoikham.Columns.Maloaigoi);
			}
			set
			{
				base.SetColumnValue(DmucGoikham.Columns.Maloaigoi, value);
			}
		}

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x0600071D RID: 1821 RVA: 0x00019324 File Offset: 0x00017524
		// (set) Token: 0x0600071E RID: 1822 RVA: 0x00019341 File Offset: 0x00017541
		[XmlAttribute("Noitru")]
		[Bindable(true)]
		public byte Noitru
		{
			get
			{
				return base.GetColumnValue<byte>(DmucGoikham.Columns.Noitru);
			}
			set
			{
				base.SetColumnValue(DmucGoikham.Columns.Noitru, value);
			}
		}

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x0600071F RID: 1823 RVA: 0x00019358 File Offset: 0x00017558
		// (set) Token: 0x06000720 RID: 1824 RVA: 0x00019375 File Offset: 0x00017575
		[XmlAttribute("SongaySudung")]
		[Bindable(true)]
		public short? SongaySudung
		{
			get
			{
				return base.GetColumnValue<short?>(DmucGoikham.Columns.SongaySudung);
			}
			set
			{
				base.SetColumnValue(DmucGoikham.Columns.SongaySudung, value);
			}
		}

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x06000721 RID: 1825 RVA: 0x0001938C File Offset: 0x0001758C
		// (set) Token: 0x06000722 RID: 1826 RVA: 0x000193A9 File Offset: 0x000175A9
		[XmlAttribute("LagoiMaukiemnghiem")]
		[Bindable(true)]
		public byte LagoiMaukiemnghiem
		{
			get
			{
				return base.GetColumnValue<byte>(DmucGoikham.Columns.LagoiMaukiemnghiem);
			}
			set
			{
				base.SetColumnValue(DmucGoikham.Columns.LagoiMaukiemnghiem, value);
			}
		}

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x06000723 RID: 1827 RVA: 0x000193C0 File Offset: 0x000175C0
		// (set) Token: 0x06000724 RID: 1828 RVA: 0x000193DD File Offset: 0x000175DD
		[Bindable(true)]
		[XmlAttribute("Motathem")]
		public string Motathem
		{
			get
			{
				return base.GetColumnValue<string>(DmucGoikham.Columns.Motathem);
			}
			set
			{
				base.SetColumnValue(DmucGoikham.Columns.Motathem, value);
			}
		}

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x06000725 RID: 1829 RVA: 0x000193F0 File Offset: 0x000175F0
		// (set) Token: 0x06000726 RID: 1830 RVA: 0x0001940D File Offset: 0x0001760D
		[Bindable(true)]
		[XmlAttribute("NguoiTao")]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(DmucGoikham.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(DmucGoikham.Columns.NguoiTao, value);
			}
		}

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x06000727 RID: 1831 RVA: 0x00019420 File Offset: 0x00017620
		// (set) Token: 0x06000728 RID: 1832 RVA: 0x0001943D File Offset: 0x0001763D
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
		public DateTime NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime>(DmucGoikham.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(DmucGoikham.Columns.NgayTao, value);
			}
		}

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x06000729 RID: 1833 RVA: 0x00019454 File Offset: 0x00017654
		// (set) Token: 0x0600072A RID: 1834 RVA: 0x00019471 File Offset: 0x00017671
		[XmlAttribute("NguoiSua")]
		[Bindable(true)]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(DmucGoikham.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(DmucGoikham.Columns.NguoiSua, value);
			}
		}

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x0600072B RID: 1835 RVA: 0x00019484 File Offset: 0x00017684
		// (set) Token: 0x0600072C RID: 1836 RVA: 0x000194A1 File Offset: 0x000176A1
		[XmlAttribute("NgaySua")]
		[Bindable(true)]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(DmucGoikham.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(DmucGoikham.Columns.NgaySua, value);
			}
		}

		// Token: 0x0600072D RID: 1837 RVA: 0x000194B8 File Offset: 0x000176B8
		public static void Insert(string varMaGoi, string varTenGoi, decimal varDonGia, string varMaloaigoi, byte varNoitru, short? varSongaySudung, byte varLagoiMaukiemnghiem, string varMotathem, string varNguoiTao, DateTime varNgayTao, string varNguoiSua, DateTime? varNgaySua)
		{
			DmucGoikham dmucGoikham = new DmucGoikham();
			dmucGoikham.MaGoi = varMaGoi;
			dmucGoikham.TenGoi = varTenGoi;
			dmucGoikham.DonGia = varDonGia;
			dmucGoikham.Maloaigoi = varMaloaigoi;
			dmucGoikham.Noitru = varNoitru;
			dmucGoikham.SongaySudung = varSongaySudung;
			dmucGoikham.LagoiMaukiemnghiem = varLagoiMaukiemnghiem;
			dmucGoikham.Motathem = varMotathem;
			dmucGoikham.NguoiTao = varNguoiTao;
			dmucGoikham.NgayTao = varNgayTao;
			dmucGoikham.NguoiSua = varNguoiSua;
			dmucGoikham.NgaySua = varNgaySua;
			if (HttpContext.Current != null)
			{
				dmucGoikham.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucGoikham.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x0600072E RID: 1838 RVA: 0x00019574 File Offset: 0x00017774
		public static void Update(int varIdGoi, string varMaGoi, string varTenGoi, decimal varDonGia, string varMaloaigoi, byte varNoitru, short? varSongaySudung, byte varLagoiMaukiemnghiem, string varMotathem, string varNguoiTao, DateTime varNgayTao, string varNguoiSua, DateTime? varNgaySua)
		{
			DmucGoikham dmucGoikham = new DmucGoikham();
			dmucGoikham.IdGoi = varIdGoi;
			dmucGoikham.MaGoi = varMaGoi;
			dmucGoikham.TenGoi = varTenGoi;
			dmucGoikham.DonGia = varDonGia;
			dmucGoikham.Maloaigoi = varMaloaigoi;
			dmucGoikham.Noitru = varNoitru;
			dmucGoikham.SongaySudung = varSongaySudung;
			dmucGoikham.LagoiMaukiemnghiem = varLagoiMaukiemnghiem;
			dmucGoikham.Motathem = varMotathem;
			dmucGoikham.NguoiTao = varNguoiTao;
			dmucGoikham.NgayTao = varNgayTao;
			dmucGoikham.NguoiSua = varNguoiSua;
			dmucGoikham.NgaySua = varNgaySua;
			dmucGoikham.IsNew = false;
			if (HttpContext.Current != null)
			{
				dmucGoikham.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucGoikham.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x0600072F RID: 1839 RVA: 0x00019640 File Offset: 0x00017840
		public static TableSchema.TableColumn IdGoiColumn
		{
			get
			{
				return DmucGoikham.Schema.Columns[0];
			}
		}

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x06000730 RID: 1840 RVA: 0x00019664 File Offset: 0x00017864
		public static TableSchema.TableColumn MaGoiColumn
		{
			get
			{
				return DmucGoikham.Schema.Columns[1];
			}
		}

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x06000731 RID: 1841 RVA: 0x00019688 File Offset: 0x00017888
		public static TableSchema.TableColumn TenGoiColumn
		{
			get
			{
				return DmucGoikham.Schema.Columns[2];
			}
		}

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x06000732 RID: 1842 RVA: 0x000196AC File Offset: 0x000178AC
		public static TableSchema.TableColumn DonGiaColumn
		{
			get
			{
				return DmucGoikham.Schema.Columns[3];
			}
		}

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x06000733 RID: 1843 RVA: 0x000196D0 File Offset: 0x000178D0
		public static TableSchema.TableColumn MaloaigoiColumn
		{
			get
			{
				return DmucGoikham.Schema.Columns[4];
			}
		}

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x06000734 RID: 1844 RVA: 0x000196F4 File Offset: 0x000178F4
		public static TableSchema.TableColumn NoitruColumn
		{
			get
			{
				return DmucGoikham.Schema.Columns[5];
			}
		}

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x06000735 RID: 1845 RVA: 0x00019718 File Offset: 0x00017918
		public static TableSchema.TableColumn SongaySudungColumn
		{
			get
			{
				return DmucGoikham.Schema.Columns[6];
			}
		}

		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x06000736 RID: 1846 RVA: 0x0001973C File Offset: 0x0001793C
		public static TableSchema.TableColumn LagoiMaukiemnghiemColumn
		{
			get
			{
				return DmucGoikham.Schema.Columns[7];
			}
		}

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x06000737 RID: 1847 RVA: 0x00019760 File Offset: 0x00017960
		public static TableSchema.TableColumn MotathemColumn
		{
			get
			{
				return DmucGoikham.Schema.Columns[8];
			}
		}

		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x06000738 RID: 1848 RVA: 0x00019784 File Offset: 0x00017984
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return DmucGoikham.Schema.Columns[9];
			}
		}

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x06000739 RID: 1849 RVA: 0x000197A8 File Offset: 0x000179A8
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return DmucGoikham.Schema.Columns[10];
			}
		}

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x0600073A RID: 1850 RVA: 0x000197CC File Offset: 0x000179CC
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return DmucGoikham.Schema.Columns[11];
			}
		}

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x0600073B RID: 1851 RVA: 0x000197F0 File Offset: 0x000179F0
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return DmucGoikham.Schema.Columns[12];
			}
		}

		// Token: 0x0600073C RID: 1852 RVA: 0x00019814 File Offset: 0x00017A14
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x0600073D RID: 1853 RVA: 0x0001982C File Offset: 0x00017A2C
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x0600073E RID: 1854 RVA: 0x00019844 File Offset: 0x00017A44
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x0600073F RID: 1855 RVA: 0x0001984C File Offset: 0x00017A4C
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000740 RID: 1856 RVA: 0x00019855 File Offset: 0x00017A55
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000741 RID: 1857 RVA: 0x0001985E File Offset: 0x00017A5E
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000742 RID: 1858 RVA: 0x00019868 File Offset: 0x00017A68
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06000743 RID: 1859 RVA: 0x00019880 File Offset: 0x00017A80
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06000744 RID: 1860 RVA: 0x00019898 File Offset: 0x00017A98
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06000745 RID: 1861 RVA: 0x000198B0 File Offset: 0x00017AB0
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06000746 RID: 1862 RVA: 0x000198C8 File Offset: 0x00017AC8
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06000747 RID: 1863 RVA: 0x000198E0 File Offset: 0x00017AE0
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06000748 RID: 1864 RVA: 0x000198F7 File Offset: 0x00017AF7
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06000749 RID: 1865 RVA: 0x000198FF File Offset: 0x00017AFF
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x0600074A RID: 1866 RVA: 0x00019907 File Offset: 0x00017B07
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x0600074B RID: 1867 RVA: 0x00019910 File Offset: 0x00017B10
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x0600074C RID: 1868 RVA: 0x00019928 File Offset: 0x00017B28
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x0600074D RID: 1869 RVA: 0x00019940 File Offset: 0x00017B40
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x0600074E RID: 1870 RVA: 0x00019958 File Offset: 0x00017B58
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x0600074F RID: 1871 RVA: 0x0001996F File Offset: 0x00017B6F
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06000750 RID: 1872 RVA: 0x0001997C File Offset: 0x00017B7C
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06000751 RID: 1873 RVA: 0x00019994 File Offset: 0x00017B94
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06000752 RID: 1874 RVA: 0x000199AC File Offset: 0x00017BAC
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06000753 RID: 1875 RVA: 0x000199C4 File Offset: 0x00017BC4
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06000754 RID: 1876 RVA: 0x000199DC File Offset: 0x00017BDC
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06000755 RID: 1877 RVA: 0x000199F4 File Offset: 0x00017BF4
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06000756 RID: 1878 RVA: 0x00019A00 File Offset: 0x00017C00
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06000757 RID: 1879 RVA: 0x00019A17 File Offset: 0x00017C17
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06000758 RID: 1880 RVA: 0x00019A20 File Offset: 0x00017C20
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06000759 RID: 1881 RVA: 0x00019A2C File Offset: 0x00017C2C
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x0600075A RID: 1882 RVA: 0x00019A43 File Offset: 0x00017C43
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x0600075B RID: 1883 RVA: 0x00019A4B File Offset: 0x00017C4B
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x0600075C RID: 1884 RVA: 0x00019A53 File Offset: 0x00017C53
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x0600075D RID: 1885 RVA: 0x00019A5C File Offset: 0x00017C5C
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x0600075E RID: 1886 RVA: 0x00019A73 File Offset: 0x00017C73
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x0600075F RID: 1887 RVA: 0x00019A7C File Offset: 0x00017C7C
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06000760 RID: 1888 RVA: 0x00019A93 File Offset: 0x00017C93
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06000761 RID: 1889 RVA: 0x00019A9C File Offset: 0x00017C9C
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06000762 RID: 1890 RVA: 0x00019AB4 File Offset: 0x00017CB4
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06000763 RID: 1891 RVA: 0x00019ACC File Offset: 0x00017CCC
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000048 RID: 72
		public struct Columns
		{
			// Token: 0x040001D4 RID: 468
			public static string IdGoi = "id_goi";

			// Token: 0x040001D5 RID: 469
			public static string MaGoi = "ma_goi";

			// Token: 0x040001D6 RID: 470
			public static string TenGoi = "ten_goi";

			// Token: 0x040001D7 RID: 471
			public static string DonGia = "don_gia";

			// Token: 0x040001D8 RID: 472
			public static string Maloaigoi = "maloaigoi";

			// Token: 0x040001D9 RID: 473
			public static string Noitru = "noitru";

			// Token: 0x040001DA RID: 474
			public static string SongaySudung = "songay_sudung";

			// Token: 0x040001DB RID: 475
			public static string LagoiMaukiemnghiem = "lagoi_maukiemnghiem";

			// Token: 0x040001DC RID: 476
			public static string Motathem = "motathem";

			// Token: 0x040001DD RID: 477
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x040001DE RID: 478
			public static string NgayTao = "ngay_tao";

			// Token: 0x040001DF RID: 479
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x040001E0 RID: 480
			public static string NgaySua = "ngay_sua";
		}
	}
}
