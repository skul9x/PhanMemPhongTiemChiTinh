using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200004F RID: 79
	[Serializable]
	public class DmucHoatchat : ActiveRecord<DmucHoatchat>, IActiveRecord, IRecordBase
	{
		// Token: 0x060007D0 RID: 2000 RVA: 0x0001B164 File Offset: 0x00019364
		public DmucHoatchat()
		{
			DmucHoatchat.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060007D1 RID: 2001 RVA: 0x0001B183 File Offset: 0x00019383
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060007D2 RID: 2002 RVA: 0x0001B190 File Offset: 0x00019390
		public DmucHoatchat(bool useDatabaseDefaults)
		{
			DmucHoatchat.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060007D3 RID: 2003 RVA: 0x0001B1C2 File Offset: 0x000193C2
		public DmucHoatchat(object keyID)
		{
			DmucHoatchat.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060007D4 RID: 2004 RVA: 0x0001B1E2 File Offset: 0x000193E2
		public DmucHoatchat(string columnName, object columnValue)
		{
			DmucHoatchat.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060007D5 RID: 2005 RVA: 0x0001B203 File Offset: 0x00019403
		protected static void SetSQLProps()
		{
			DmucHoatchat.GetTableSchema();
		}

		// Token: 0x060007D6 RID: 2006 RVA: 0x0001B20C File Offset: 0x0001940C
		public static Query CreateQuery()
		{
			return new Query(DmucHoatchat.Schema);
		}

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x060007D7 RID: 2007 RVA: 0x0001B228 File Offset: 0x00019428
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<DmucHoatchat>.BaseSchema == null)
				{
					DmucHoatchat.SetSQLProps();
				}
				return RecordBase<DmucHoatchat>.BaseSchema;
			}
		}

		// Token: 0x060007D8 RID: 2008 RVA: 0x0001B254 File Offset: 0x00019454
		private static void GetTableSchema()
		{
			if (!RecordBase<DmucHoatchat>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("dmuc_hoatchat", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_hoatchat";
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
				tableColumn2.ColumnName = "ma_hoatchat";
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
				tableColumn3.ColumnName = "ten_hoatchat";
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
				tableColumn4.ColumnName = "so_hoatchat";
				tableColumn4.DataType = DbType.Int32;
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
				tableColumn5.ColumnName = "ghi_chu";
				tableColumn5.DataType = DbType.String;
				tableColumn5.MaxLength = 255;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = true;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "stt_hienthi";
				tableColumn6.DataType = DbType.Int32;
				tableColumn6.MaxLength = 0;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = true;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "((100))";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "trang_thai";
				tableColumn7.DataType = DbType.Byte;
				tableColumn7.MaxLength = 0;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "((1))";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "ngay_tao";
				tableColumn8.DataType = DbType.DateTime;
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
				tableColumn9.ColumnName = "nguoi_tao";
				tableColumn9.DataType = DbType.String;
				tableColumn9.MaxLength = 30;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "ngay_sua";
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
				tableColumn11.ColumnName = "nguoi_sua";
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
				RecordBase<DmucHoatchat>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("dmuc_hoatchat", table);
			}
		}

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x060007D9 RID: 2009 RVA: 0x0001B808 File Offset: 0x00019A08
		// (set) Token: 0x060007DA RID: 2010 RVA: 0x0001B825 File Offset: 0x00019A25
		[Bindable(true)]
		[XmlAttribute("IdHoatchat")]
		public int IdHoatchat
		{
			get
			{
				return base.GetColumnValue<int>(DmucHoatchat.Columns.IdHoatchat);
			}
			set
			{
				base.SetColumnValue(DmucHoatchat.Columns.IdHoatchat, value);
			}
		}

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x060007DB RID: 2011 RVA: 0x0001B83C File Offset: 0x00019A3C
		// (set) Token: 0x060007DC RID: 2012 RVA: 0x0001B859 File Offset: 0x00019A59
		[Bindable(true)]
		[XmlAttribute("MaHoatchat")]
		public string MaHoatchat
		{
			get
			{
				return base.GetColumnValue<string>(DmucHoatchat.Columns.MaHoatchat);
			}
			set
			{
				base.SetColumnValue(DmucHoatchat.Columns.MaHoatchat, value);
			}
		}

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x060007DD RID: 2013 RVA: 0x0001B86C File Offset: 0x00019A6C
		// (set) Token: 0x060007DE RID: 2014 RVA: 0x0001B889 File Offset: 0x00019A89
		[XmlAttribute("TenHoatchat")]
		[Bindable(true)]
		public string TenHoatchat
		{
			get
			{
				return base.GetColumnValue<string>(DmucHoatchat.Columns.TenHoatchat);
			}
			set
			{
				base.SetColumnValue(DmucHoatchat.Columns.TenHoatchat, value);
			}
		}

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x060007DF RID: 2015 RVA: 0x0001B89C File Offset: 0x00019A9C
		// (set) Token: 0x060007E0 RID: 2016 RVA: 0x0001B8B9 File Offset: 0x00019AB9
		[Bindable(true)]
		[XmlAttribute("SoHoatchat")]
		public int? SoHoatchat
		{
			get
			{
				return base.GetColumnValue<int?>(DmucHoatchat.Columns.SoHoatchat);
			}
			set
			{
				base.SetColumnValue(DmucHoatchat.Columns.SoHoatchat, value);
			}
		}

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x060007E1 RID: 2017 RVA: 0x0001B8D0 File Offset: 0x00019AD0
		// (set) Token: 0x060007E2 RID: 2018 RVA: 0x0001B8ED File Offset: 0x00019AED
		[XmlAttribute("GhiChu")]
		[Bindable(true)]
		public string GhiChu
		{
			get
			{
				return base.GetColumnValue<string>(DmucHoatchat.Columns.GhiChu);
			}
			set
			{
				base.SetColumnValue(DmucHoatchat.Columns.GhiChu, value);
			}
		}

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x060007E3 RID: 2019 RVA: 0x0001B900 File Offset: 0x00019B00
		// (set) Token: 0x060007E4 RID: 2020 RVA: 0x0001B91D File Offset: 0x00019B1D
		[Bindable(true)]
		[XmlAttribute("SttHienthi")]
		public int? SttHienthi
		{
			get
			{
				return base.GetColumnValue<int?>(DmucHoatchat.Columns.SttHienthi);
			}
			set
			{
				base.SetColumnValue(DmucHoatchat.Columns.SttHienthi, value);
			}
		}

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x060007E5 RID: 2021 RVA: 0x0001B934 File Offset: 0x00019B34
		// (set) Token: 0x060007E6 RID: 2022 RVA: 0x0001B951 File Offset: 0x00019B51
		[Bindable(true)]
		[XmlAttribute("TrangThai")]
		public byte? TrangThai
		{
			get
			{
				return base.GetColumnValue<byte?>(DmucHoatchat.Columns.TrangThai);
			}
			set
			{
				base.SetColumnValue(DmucHoatchat.Columns.TrangThai, value);
			}
		}

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x060007E7 RID: 2023 RVA: 0x0001B968 File Offset: 0x00019B68
		// (set) Token: 0x060007E8 RID: 2024 RVA: 0x0001B985 File Offset: 0x00019B85
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
		public DateTime? NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(DmucHoatchat.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(DmucHoatchat.Columns.NgayTao, value);
			}
		}

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x060007E9 RID: 2025 RVA: 0x0001B99C File Offset: 0x00019B9C
		// (set) Token: 0x060007EA RID: 2026 RVA: 0x0001B9B9 File Offset: 0x00019BB9
		[Bindable(true)]
		[XmlAttribute("NguoiTao")]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(DmucHoatchat.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(DmucHoatchat.Columns.NguoiTao, value);
			}
		}

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x060007EB RID: 2027 RVA: 0x0001B9CC File Offset: 0x00019BCC
		// (set) Token: 0x060007EC RID: 2028 RVA: 0x0001B9E9 File Offset: 0x00019BE9
		[Bindable(true)]
		[XmlAttribute("NgaySua")]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(DmucHoatchat.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(DmucHoatchat.Columns.NgaySua, value);
			}
		}

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x060007ED RID: 2029 RVA: 0x0001BA00 File Offset: 0x00019C00
		// (set) Token: 0x060007EE RID: 2030 RVA: 0x0001BA1D File Offset: 0x00019C1D
		[XmlAttribute("NguoiSua")]
		[Bindable(true)]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(DmucHoatchat.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(DmucHoatchat.Columns.NguoiSua, value);
			}
		}

		// Token: 0x060007EF RID: 2031 RVA: 0x0001BA30 File Offset: 0x00019C30
		public static void Insert(string varMaHoatchat, string varTenHoatchat, int? varSoHoatchat, string varGhiChu, int? varSttHienthi, byte? varTrangThai, DateTime? varNgayTao, string varNguoiTao, DateTime? varNgaySua, string varNguoiSua)
		{
			DmucHoatchat dmucHoatchat = new DmucHoatchat();
			dmucHoatchat.MaHoatchat = varMaHoatchat;
			dmucHoatchat.TenHoatchat = varTenHoatchat;
			dmucHoatchat.SoHoatchat = varSoHoatchat;
			dmucHoatchat.GhiChu = varGhiChu;
			dmucHoatchat.SttHienthi = varSttHienthi;
			dmucHoatchat.TrangThai = varTrangThai;
			dmucHoatchat.NgayTao = varNgayTao;
			dmucHoatchat.NguoiTao = varNguoiTao;
			dmucHoatchat.NgaySua = varNgaySua;
			dmucHoatchat.NguoiSua = varNguoiSua;
			if (HttpContext.Current != null)
			{
				dmucHoatchat.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucHoatchat.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x060007F0 RID: 2032 RVA: 0x0001BADC File Offset: 0x00019CDC
		public static void Update(int varIdHoatchat, string varMaHoatchat, string varTenHoatchat, int? varSoHoatchat, string varGhiChu, int? varSttHienthi, byte? varTrangThai, DateTime? varNgayTao, string varNguoiTao, DateTime? varNgaySua, string varNguoiSua)
		{
			DmucHoatchat dmucHoatchat = new DmucHoatchat();
			dmucHoatchat.IdHoatchat = varIdHoatchat;
			dmucHoatchat.MaHoatchat = varMaHoatchat;
			dmucHoatchat.TenHoatchat = varTenHoatchat;
			dmucHoatchat.SoHoatchat = varSoHoatchat;
			dmucHoatchat.GhiChu = varGhiChu;
			dmucHoatchat.SttHienthi = varSttHienthi;
			dmucHoatchat.TrangThai = varTrangThai;
			dmucHoatchat.NgayTao = varNgayTao;
			dmucHoatchat.NguoiTao = varNguoiTao;
			dmucHoatchat.NgaySua = varNgaySua;
			dmucHoatchat.NguoiSua = varNguoiSua;
			dmucHoatchat.IsNew = false;
			if (HttpContext.Current != null)
			{
				dmucHoatchat.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucHoatchat.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x060007F1 RID: 2033 RVA: 0x0001BB98 File Offset: 0x00019D98
		public static TableSchema.TableColumn IdHoatchatColumn
		{
			get
			{
				return DmucHoatchat.Schema.Columns[0];
			}
		}

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x060007F2 RID: 2034 RVA: 0x0001BBBC File Offset: 0x00019DBC
		public static TableSchema.TableColumn MaHoatchatColumn
		{
			get
			{
				return DmucHoatchat.Schema.Columns[1];
			}
		}

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x060007F3 RID: 2035 RVA: 0x0001BBE0 File Offset: 0x00019DE0
		public static TableSchema.TableColumn TenHoatchatColumn
		{
			get
			{
				return DmucHoatchat.Schema.Columns[2];
			}
		}

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x060007F4 RID: 2036 RVA: 0x0001BC04 File Offset: 0x00019E04
		public static TableSchema.TableColumn SoHoatchatColumn
		{
			get
			{
				return DmucHoatchat.Schema.Columns[3];
			}
		}

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x060007F5 RID: 2037 RVA: 0x0001BC28 File Offset: 0x00019E28
		public static TableSchema.TableColumn GhiChuColumn
		{
			get
			{
				return DmucHoatchat.Schema.Columns[4];
			}
		}

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x060007F6 RID: 2038 RVA: 0x0001BC4C File Offset: 0x00019E4C
		public static TableSchema.TableColumn SttHienthiColumn
		{
			get
			{
				return DmucHoatchat.Schema.Columns[5];
			}
		}

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x060007F7 RID: 2039 RVA: 0x0001BC70 File Offset: 0x00019E70
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return DmucHoatchat.Schema.Columns[6];
			}
		}

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x060007F8 RID: 2040 RVA: 0x0001BC94 File Offset: 0x00019E94
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return DmucHoatchat.Schema.Columns[7];
			}
		}

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x060007F9 RID: 2041 RVA: 0x0001BCB8 File Offset: 0x00019EB8
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return DmucHoatchat.Schema.Columns[8];
			}
		}

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x060007FA RID: 2042 RVA: 0x0001BCDC File Offset: 0x00019EDC
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return DmucHoatchat.Schema.Columns[9];
			}
		}

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x060007FB RID: 2043 RVA: 0x0001BD00 File Offset: 0x00019F00
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return DmucHoatchat.Schema.Columns[10];
			}
		}

		// Token: 0x060007FC RID: 2044 RVA: 0x0001BD24 File Offset: 0x00019F24
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060007FD RID: 2045 RVA: 0x0001BD3C File Offset: 0x00019F3C
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060007FE RID: 2046 RVA: 0x0001BD54 File Offset: 0x00019F54
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060007FF RID: 2047 RVA: 0x0001BD5C File Offset: 0x00019F5C
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000800 RID: 2048 RVA: 0x0001BD65 File Offset: 0x00019F65
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000801 RID: 2049 RVA: 0x0001BD6E File Offset: 0x00019F6E
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000802 RID: 2050 RVA: 0x0001BD78 File Offset: 0x00019F78
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06000803 RID: 2051 RVA: 0x0001BD90 File Offset: 0x00019F90
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06000804 RID: 2052 RVA: 0x0001BDA8 File Offset: 0x00019FA8
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06000805 RID: 2053 RVA: 0x0001BDC0 File Offset: 0x00019FC0
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06000806 RID: 2054 RVA: 0x0001BDD8 File Offset: 0x00019FD8
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06000807 RID: 2055 RVA: 0x0001BDF0 File Offset: 0x00019FF0
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06000808 RID: 2056 RVA: 0x0001BE07 File Offset: 0x0001A007
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06000809 RID: 2057 RVA: 0x0001BE0F File Offset: 0x0001A00F
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x0600080A RID: 2058 RVA: 0x0001BE17 File Offset: 0x0001A017
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x0600080B RID: 2059 RVA: 0x0001BE20 File Offset: 0x0001A020
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x0600080C RID: 2060 RVA: 0x0001BE38 File Offset: 0x0001A038
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x0600080D RID: 2061 RVA: 0x0001BE50 File Offset: 0x0001A050
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x0600080E RID: 2062 RVA: 0x0001BE68 File Offset: 0x0001A068
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x0600080F RID: 2063 RVA: 0x0001BE7F File Offset: 0x0001A07F
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06000810 RID: 2064 RVA: 0x0001BE8C File Offset: 0x0001A08C
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06000811 RID: 2065 RVA: 0x0001BEA4 File Offset: 0x0001A0A4
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06000812 RID: 2066 RVA: 0x0001BEBC File Offset: 0x0001A0BC
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06000813 RID: 2067 RVA: 0x0001BED4 File Offset: 0x0001A0D4
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06000814 RID: 2068 RVA: 0x0001BEEC File Offset: 0x0001A0EC
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06000815 RID: 2069 RVA: 0x0001BF04 File Offset: 0x0001A104
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06000816 RID: 2070 RVA: 0x0001BF10 File Offset: 0x0001A110
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06000817 RID: 2071 RVA: 0x0001BF27 File Offset: 0x0001A127
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06000818 RID: 2072 RVA: 0x0001BF30 File Offset: 0x0001A130
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06000819 RID: 2073 RVA: 0x0001BF3C File Offset: 0x0001A13C
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x0600081A RID: 2074 RVA: 0x0001BF53 File Offset: 0x0001A153
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x0600081B RID: 2075 RVA: 0x0001BF5B File Offset: 0x0001A15B
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x0600081C RID: 2076 RVA: 0x0001BF63 File Offset: 0x0001A163
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x0600081D RID: 2077 RVA: 0x0001BF6C File Offset: 0x0001A16C
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x0600081E RID: 2078 RVA: 0x0001BF83 File Offset: 0x0001A183
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x0600081F RID: 2079 RVA: 0x0001BF8C File Offset: 0x0001A18C
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06000820 RID: 2080 RVA: 0x0001BFA3 File Offset: 0x0001A1A3
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06000821 RID: 2081 RVA: 0x0001BFAC File Offset: 0x0001A1AC
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06000822 RID: 2082 RVA: 0x0001BFC4 File Offset: 0x0001A1C4
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06000823 RID: 2083 RVA: 0x0001BFDC File Offset: 0x0001A1DC
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000050 RID: 80
		public struct Columns
		{
			// Token: 0x040001F0 RID: 496
			public static string IdHoatchat = "id_hoatchat";

			// Token: 0x040001F1 RID: 497
			public static string MaHoatchat = "ma_hoatchat";

			// Token: 0x040001F2 RID: 498
			public static string TenHoatchat = "ten_hoatchat";

			// Token: 0x040001F3 RID: 499
			public static string SoHoatchat = "so_hoatchat";

			// Token: 0x040001F4 RID: 500
			public static string GhiChu = "ghi_chu";

			// Token: 0x040001F5 RID: 501
			public static string SttHienthi = "stt_hienthi";

			// Token: 0x040001F6 RID: 502
			public static string TrangThai = "trang_thai";

			// Token: 0x040001F7 RID: 503
			public static string NgayTao = "ngay_tao";

			// Token: 0x040001F8 RID: 504
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x040001F9 RID: 505
			public static string NgaySua = "ngay_sua";

			// Token: 0x040001FA RID: 506
			public static string NguoiSua = "nguoi_sua";
		}
	}
}
