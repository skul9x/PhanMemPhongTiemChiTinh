using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000EB RID: 235
	[Serializable]
	public class NoitruChiphithem : ActiveRecord<NoitruChiphithem>, IActiveRecord, IRecordBase
	{
		// Token: 0x06001ED9 RID: 7897 RVA: 0x00075BBC File Offset: 0x00073DBC
		public NoitruChiphithem()
		{
			NoitruChiphithem.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06001EDA RID: 7898 RVA: 0x00075BDB File Offset: 0x00073DDB
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06001EDB RID: 7899 RVA: 0x00075BE8 File Offset: 0x00073DE8
		public NoitruChiphithem(bool useDatabaseDefaults)
		{
			NoitruChiphithem.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06001EDC RID: 7900 RVA: 0x00075C1A File Offset: 0x00073E1A
		public NoitruChiphithem(object keyID)
		{
			NoitruChiphithem.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06001EDD RID: 7901 RVA: 0x00075C3A File Offset: 0x00073E3A
		public NoitruChiphithem(string columnName, object columnValue)
		{
			NoitruChiphithem.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06001EDE RID: 7902 RVA: 0x00075C5B File Offset: 0x00073E5B
		protected static void SetSQLProps()
		{
			NoitruChiphithem.GetTableSchema();
		}

		// Token: 0x06001EDF RID: 7903 RVA: 0x00075C64 File Offset: 0x00073E64
		public static Query CreateQuery()
		{
			return new Query(NoitruChiphithem.Schema);
		}

		// Token: 0x17000BF0 RID: 3056
		// (get) Token: 0x06001EE0 RID: 7904 RVA: 0x00075C80 File Offset: 0x00073E80
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<NoitruChiphithem>.BaseSchema == null)
				{
					NoitruChiphithem.SetSQLProps();
				}
				return RecordBase<NoitruChiphithem>.BaseSchema;
			}
		}

		// Token: 0x06001EE1 RID: 7905 RVA: 0x00075CAC File Offset: 0x00073EAC
		private static void GetTableSchema()
		{
			if (!RecordBase<NoitruChiphithem>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("noitru_chiphithem", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "Id";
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
				tableColumn2.ColumnName = "id_benhnhan";
				tableColumn2.DataType = DbType.Int64;
				tableColumn2.MaxLength = 0;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "ma_luotkham";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 10;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "ma_chiphi";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 20;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "so_luong";
				tableColumn5.DataType = DbType.Int32;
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
				tableColumn6.ColumnName = "don_gia";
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
				tableColumn7.ColumnName = "bnhan_chitra";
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
				tableColumn8.ColumnName = "bhyt_chitra";
				tableColumn8.DataType = DbType.Decimal;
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
				tableColumn9.ColumnName = "phu_thu";
				tableColumn9.DataType = DbType.Decimal;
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
				tableColumn10.ColumnName = "ngay_thanhtoan";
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
				tableColumn11.ColumnName = "trangthai_thanhtoan";
				tableColumn11.DataType = DbType.Byte;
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
				RecordBase<NoitruChiphithem>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("noitru_chiphithem", table);
			}
		}

		// Token: 0x17000BF1 RID: 3057
		// (get) Token: 0x06001EE2 RID: 7906 RVA: 0x00076448 File Offset: 0x00074648
		// (set) Token: 0x06001EE3 RID: 7907 RVA: 0x00076465 File Offset: 0x00074665
		[XmlAttribute("Id")]
		[Bindable(true)]
		public long Id
		{
			get
			{
				return base.GetColumnValue<long>(NoitruChiphithem.Columns.Id);
			}
			set
			{
				base.SetColumnValue(NoitruChiphithem.Columns.Id, value);
			}
		}

		// Token: 0x17000BF2 RID: 3058
		// (get) Token: 0x06001EE4 RID: 7908 RVA: 0x0007647C File Offset: 0x0007467C
		// (set) Token: 0x06001EE5 RID: 7909 RVA: 0x00076499 File Offset: 0x00074699
		[Bindable(true)]
		[XmlAttribute("IdBenhnhan")]
		public long IdBenhnhan
		{
			get
			{
				return base.GetColumnValue<long>(NoitruChiphithem.Columns.IdBenhnhan);
			}
			set
			{
				base.SetColumnValue(NoitruChiphithem.Columns.IdBenhnhan, value);
			}
		}

		// Token: 0x17000BF3 RID: 3059
		// (get) Token: 0x06001EE6 RID: 7910 RVA: 0x000764B0 File Offset: 0x000746B0
		// (set) Token: 0x06001EE7 RID: 7911 RVA: 0x000764CD File Offset: 0x000746CD
		[XmlAttribute("MaLuotkham")]
		[Bindable(true)]
		public string MaLuotkham
		{
			get
			{
				return base.GetColumnValue<string>(NoitruChiphithem.Columns.MaLuotkham);
			}
			set
			{
				base.SetColumnValue(NoitruChiphithem.Columns.MaLuotkham, value);
			}
		}

		// Token: 0x17000BF4 RID: 3060
		// (get) Token: 0x06001EE8 RID: 7912 RVA: 0x000764E0 File Offset: 0x000746E0
		// (set) Token: 0x06001EE9 RID: 7913 RVA: 0x000764FD File Offset: 0x000746FD
		[Bindable(true)]
		[XmlAttribute("MaChiphi")]
		public string MaChiphi
		{
			get
			{
				return base.GetColumnValue<string>(NoitruChiphithem.Columns.MaChiphi);
			}
			set
			{
				base.SetColumnValue(NoitruChiphithem.Columns.MaChiphi, value);
			}
		}

		// Token: 0x17000BF5 RID: 3061
		// (get) Token: 0x06001EEA RID: 7914 RVA: 0x00076510 File Offset: 0x00074710
		// (set) Token: 0x06001EEB RID: 7915 RVA: 0x0007652D File Offset: 0x0007472D
		[XmlAttribute("SoLuong")]
		[Bindable(true)]
		public int SoLuong
		{
			get
			{
				return base.GetColumnValue<int>(NoitruChiphithem.Columns.SoLuong);
			}
			set
			{
				base.SetColumnValue(NoitruChiphithem.Columns.SoLuong, value);
			}
		}

		// Token: 0x17000BF6 RID: 3062
		// (get) Token: 0x06001EEC RID: 7916 RVA: 0x00076544 File Offset: 0x00074744
		// (set) Token: 0x06001EED RID: 7917 RVA: 0x00076561 File Offset: 0x00074761
		[Bindable(true)]
		[XmlAttribute("DonGia")]
		public decimal DonGia
		{
			get
			{
				return base.GetColumnValue<decimal>(NoitruChiphithem.Columns.DonGia);
			}
			set
			{
				base.SetColumnValue(NoitruChiphithem.Columns.DonGia, value);
			}
		}

		// Token: 0x17000BF7 RID: 3063
		// (get) Token: 0x06001EEE RID: 7918 RVA: 0x00076578 File Offset: 0x00074778
		// (set) Token: 0x06001EEF RID: 7919 RVA: 0x00076595 File Offset: 0x00074795
		[Bindable(true)]
		[XmlAttribute("BnhanChitra")]
		public decimal BnhanChitra
		{
			get
			{
				return base.GetColumnValue<decimal>(NoitruChiphithem.Columns.BnhanChitra);
			}
			set
			{
				base.SetColumnValue(NoitruChiphithem.Columns.BnhanChitra, value);
			}
		}

		// Token: 0x17000BF8 RID: 3064
		// (get) Token: 0x06001EF0 RID: 7920 RVA: 0x000765AC File Offset: 0x000747AC
		// (set) Token: 0x06001EF1 RID: 7921 RVA: 0x000765C9 File Offset: 0x000747C9
		[XmlAttribute("BhytChitra")]
		[Bindable(true)]
		public decimal? BhytChitra
		{
			get
			{
				return base.GetColumnValue<decimal?>(NoitruChiphithem.Columns.BhytChitra);
			}
			set
			{
				base.SetColumnValue(NoitruChiphithem.Columns.BhytChitra, value);
			}
		}

		// Token: 0x17000BF9 RID: 3065
		// (get) Token: 0x06001EF2 RID: 7922 RVA: 0x000765E0 File Offset: 0x000747E0
		// (set) Token: 0x06001EF3 RID: 7923 RVA: 0x000765FD File Offset: 0x000747FD
		[XmlAttribute("PhuThu")]
		[Bindable(true)]
		public decimal? PhuThu
		{
			get
			{
				return base.GetColumnValue<decimal?>(NoitruChiphithem.Columns.PhuThu);
			}
			set
			{
				base.SetColumnValue(NoitruChiphithem.Columns.PhuThu, value);
			}
		}

		// Token: 0x17000BFA RID: 3066
		// (get) Token: 0x06001EF4 RID: 7924 RVA: 0x00076614 File Offset: 0x00074814
		// (set) Token: 0x06001EF5 RID: 7925 RVA: 0x00076631 File Offset: 0x00074831
		[XmlAttribute("NgayThanhtoan")]
		[Bindable(true)]
		public DateTime? NgayThanhtoan
		{
			get
			{
				return base.GetColumnValue<DateTime?>(NoitruChiphithem.Columns.NgayThanhtoan);
			}
			set
			{
				base.SetColumnValue(NoitruChiphithem.Columns.NgayThanhtoan, value);
			}
		}

		// Token: 0x17000BFB RID: 3067
		// (get) Token: 0x06001EF6 RID: 7926 RVA: 0x00076648 File Offset: 0x00074848
		// (set) Token: 0x06001EF7 RID: 7927 RVA: 0x00076665 File Offset: 0x00074865
		[Bindable(true)]
		[XmlAttribute("TrangthaiThanhtoan")]
		public byte? TrangthaiThanhtoan
		{
			get
			{
				return base.GetColumnValue<byte?>(NoitruChiphithem.Columns.TrangthaiThanhtoan);
			}
			set
			{
				base.SetColumnValue(NoitruChiphithem.Columns.TrangthaiThanhtoan, value);
			}
		}

		// Token: 0x17000BFC RID: 3068
		// (get) Token: 0x06001EF8 RID: 7928 RVA: 0x0007667C File Offset: 0x0007487C
		// (set) Token: 0x06001EF9 RID: 7929 RVA: 0x00076699 File Offset: 0x00074899
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(NoitruChiphithem.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(NoitruChiphithem.Columns.NguoiTao, value);
			}
		}

		// Token: 0x17000BFD RID: 3069
		// (get) Token: 0x06001EFA RID: 7930 RVA: 0x000766AC File Offset: 0x000748AC
		// (set) Token: 0x06001EFB RID: 7931 RVA: 0x000766C9 File Offset: 0x000748C9
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
		public DateTime NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime>(NoitruChiphithem.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(NoitruChiphithem.Columns.NgayTao, value);
			}
		}

		// Token: 0x17000BFE RID: 3070
		// (get) Token: 0x06001EFC RID: 7932 RVA: 0x000766E0 File Offset: 0x000748E0
		// (set) Token: 0x06001EFD RID: 7933 RVA: 0x000766FD File Offset: 0x000748FD
		[Bindable(true)]
		[XmlAttribute("NguoiSua")]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(NoitruChiphithem.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(NoitruChiphithem.Columns.NguoiSua, value);
			}
		}

		// Token: 0x17000BFF RID: 3071
		// (get) Token: 0x06001EFE RID: 7934 RVA: 0x00076710 File Offset: 0x00074910
		// (set) Token: 0x06001EFF RID: 7935 RVA: 0x0007672D File Offset: 0x0007492D
		[XmlAttribute("NgaySua")]
		[Bindable(true)]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(NoitruChiphithem.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(NoitruChiphithem.Columns.NgaySua, value);
			}
		}

		// Token: 0x06001F00 RID: 7936 RVA: 0x00076744 File Offset: 0x00074944
		public static void Insert(long varIdBenhnhan, string varMaLuotkham, string varMaChiphi, int varSoLuong, decimal varDonGia, decimal varBnhanChitra, decimal? varBhytChitra, decimal? varPhuThu, DateTime? varNgayThanhtoan, byte? varTrangthaiThanhtoan, string varNguoiTao, DateTime varNgayTao, string varNguoiSua, DateTime? varNgaySua)
		{
			NoitruChiphithem noitruChiphithem = new NoitruChiphithem();
			noitruChiphithem.IdBenhnhan = varIdBenhnhan;
			noitruChiphithem.MaLuotkham = varMaLuotkham;
			noitruChiphithem.MaChiphi = varMaChiphi;
			noitruChiphithem.SoLuong = varSoLuong;
			noitruChiphithem.DonGia = varDonGia;
			noitruChiphithem.BnhanChitra = varBnhanChitra;
			noitruChiphithem.BhytChitra = varBhytChitra;
			noitruChiphithem.PhuThu = varPhuThu;
			noitruChiphithem.NgayThanhtoan = varNgayThanhtoan;
			noitruChiphithem.TrangthaiThanhtoan = varTrangthaiThanhtoan;
			noitruChiphithem.NguoiTao = varNguoiTao;
			noitruChiphithem.NgayTao = varNgayTao;
			noitruChiphithem.NguoiSua = varNguoiSua;
			noitruChiphithem.NgaySua = varNgaySua;
			if (HttpContext.Current != null)
			{
				noitruChiphithem.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				noitruChiphithem.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06001F01 RID: 7937 RVA: 0x00076814 File Offset: 0x00074A14
		public static void Update(long varId, long varIdBenhnhan, string varMaLuotkham, string varMaChiphi, int varSoLuong, decimal varDonGia, decimal varBnhanChitra, decimal? varBhytChitra, decimal? varPhuThu, DateTime? varNgayThanhtoan, byte? varTrangthaiThanhtoan, string varNguoiTao, DateTime varNgayTao, string varNguoiSua, DateTime? varNgaySua)
		{
			NoitruChiphithem noitruChiphithem = new NoitruChiphithem();
			noitruChiphithem.Id = varId;
			noitruChiphithem.IdBenhnhan = varIdBenhnhan;
			noitruChiphithem.MaLuotkham = varMaLuotkham;
			noitruChiphithem.MaChiphi = varMaChiphi;
			noitruChiphithem.SoLuong = varSoLuong;
			noitruChiphithem.DonGia = varDonGia;
			noitruChiphithem.BnhanChitra = varBnhanChitra;
			noitruChiphithem.BhytChitra = varBhytChitra;
			noitruChiphithem.PhuThu = varPhuThu;
			noitruChiphithem.NgayThanhtoan = varNgayThanhtoan;
			noitruChiphithem.TrangthaiThanhtoan = varTrangthaiThanhtoan;
			noitruChiphithem.NguoiTao = varNguoiTao;
			noitruChiphithem.NgayTao = varNgayTao;
			noitruChiphithem.NguoiSua = varNguoiSua;
			noitruChiphithem.NgaySua = varNgaySua;
			noitruChiphithem.IsNew = false;
			if (HttpContext.Current != null)
			{
				noitruChiphithem.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				noitruChiphithem.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000C00 RID: 3072
		// (get) Token: 0x06001F02 RID: 7938 RVA: 0x000768F4 File Offset: 0x00074AF4
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return NoitruChiphithem.Schema.Columns[0];
			}
		}

		// Token: 0x17000C01 RID: 3073
		// (get) Token: 0x06001F03 RID: 7939 RVA: 0x00076918 File Offset: 0x00074B18
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return NoitruChiphithem.Schema.Columns[1];
			}
		}

		// Token: 0x17000C02 RID: 3074
		// (get) Token: 0x06001F04 RID: 7940 RVA: 0x0007693C File Offset: 0x00074B3C
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return NoitruChiphithem.Schema.Columns[2];
			}
		}

		// Token: 0x17000C03 RID: 3075
		// (get) Token: 0x06001F05 RID: 7941 RVA: 0x00076960 File Offset: 0x00074B60
		public static TableSchema.TableColumn MaChiphiColumn
		{
			get
			{
				return NoitruChiphithem.Schema.Columns[3];
			}
		}

		// Token: 0x17000C04 RID: 3076
		// (get) Token: 0x06001F06 RID: 7942 RVA: 0x00076984 File Offset: 0x00074B84
		public static TableSchema.TableColumn SoLuongColumn
		{
			get
			{
				return NoitruChiphithem.Schema.Columns[4];
			}
		}

		// Token: 0x17000C05 RID: 3077
		// (get) Token: 0x06001F07 RID: 7943 RVA: 0x000769A8 File Offset: 0x00074BA8
		public static TableSchema.TableColumn DonGiaColumn
		{
			get
			{
				return NoitruChiphithem.Schema.Columns[5];
			}
		}

		// Token: 0x17000C06 RID: 3078
		// (get) Token: 0x06001F08 RID: 7944 RVA: 0x000769CC File Offset: 0x00074BCC
		public static TableSchema.TableColumn BnhanChitraColumn
		{
			get
			{
				return NoitruChiphithem.Schema.Columns[6];
			}
		}

		// Token: 0x17000C07 RID: 3079
		// (get) Token: 0x06001F09 RID: 7945 RVA: 0x000769F0 File Offset: 0x00074BF0
		public static TableSchema.TableColumn BhytChitraColumn
		{
			get
			{
				return NoitruChiphithem.Schema.Columns[7];
			}
		}

		// Token: 0x17000C08 RID: 3080
		// (get) Token: 0x06001F0A RID: 7946 RVA: 0x00076A14 File Offset: 0x00074C14
		public static TableSchema.TableColumn PhuThuColumn
		{
			get
			{
				return NoitruChiphithem.Schema.Columns[8];
			}
		}

		// Token: 0x17000C09 RID: 3081
		// (get) Token: 0x06001F0B RID: 7947 RVA: 0x00076A38 File Offset: 0x00074C38
		public static TableSchema.TableColumn NgayThanhtoanColumn
		{
			get
			{
				return NoitruChiphithem.Schema.Columns[9];
			}
		}

		// Token: 0x17000C0A RID: 3082
		// (get) Token: 0x06001F0C RID: 7948 RVA: 0x00076A5C File Offset: 0x00074C5C
		public static TableSchema.TableColumn TrangthaiThanhtoanColumn
		{
			get
			{
				return NoitruChiphithem.Schema.Columns[10];
			}
		}

		// Token: 0x17000C0B RID: 3083
		// (get) Token: 0x06001F0D RID: 7949 RVA: 0x00076A80 File Offset: 0x00074C80
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return NoitruChiphithem.Schema.Columns[11];
			}
		}

		// Token: 0x17000C0C RID: 3084
		// (get) Token: 0x06001F0E RID: 7950 RVA: 0x00076AA4 File Offset: 0x00074CA4
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return NoitruChiphithem.Schema.Columns[12];
			}
		}

		// Token: 0x17000C0D RID: 3085
		// (get) Token: 0x06001F0F RID: 7951 RVA: 0x00076AC8 File Offset: 0x00074CC8
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return NoitruChiphithem.Schema.Columns[13];
			}
		}

		// Token: 0x17000C0E RID: 3086
		// (get) Token: 0x06001F10 RID: 7952 RVA: 0x00076AEC File Offset: 0x00074CEC
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return NoitruChiphithem.Schema.Columns[14];
			}
		}

		// Token: 0x06001F11 RID: 7953 RVA: 0x00076B10 File Offset: 0x00074D10
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06001F12 RID: 7954 RVA: 0x00076B28 File Offset: 0x00074D28
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06001F13 RID: 7955 RVA: 0x00076B40 File Offset: 0x00074D40
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06001F14 RID: 7956 RVA: 0x00076B48 File Offset: 0x00074D48
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001F15 RID: 7957 RVA: 0x00076B51 File Offset: 0x00074D51
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001F16 RID: 7958 RVA: 0x00076B5A File Offset: 0x00074D5A
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001F17 RID: 7959 RVA: 0x00076B64 File Offset: 0x00074D64
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06001F18 RID: 7960 RVA: 0x00076B7C File Offset: 0x00074D7C
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06001F19 RID: 7961 RVA: 0x00076B94 File Offset: 0x00074D94
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06001F1A RID: 7962 RVA: 0x00076BAC File Offset: 0x00074DAC
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06001F1B RID: 7963 RVA: 0x00076BC4 File Offset: 0x00074DC4
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06001F1C RID: 7964 RVA: 0x00076BDC File Offset: 0x00074DDC
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06001F1D RID: 7965 RVA: 0x00076BF3 File Offset: 0x00074DF3
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06001F1E RID: 7966 RVA: 0x00076BFB File Offset: 0x00074DFB
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06001F1F RID: 7967 RVA: 0x00076C03 File Offset: 0x00074E03
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06001F20 RID: 7968 RVA: 0x00076C0C File Offset: 0x00074E0C
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06001F21 RID: 7969 RVA: 0x00076C24 File Offset: 0x00074E24
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06001F22 RID: 7970 RVA: 0x00076C3C File Offset: 0x00074E3C
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06001F23 RID: 7971 RVA: 0x00076C54 File Offset: 0x00074E54
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06001F24 RID: 7972 RVA: 0x00076C6B File Offset: 0x00074E6B
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06001F25 RID: 7973 RVA: 0x00076C78 File Offset: 0x00074E78
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06001F26 RID: 7974 RVA: 0x00076C90 File Offset: 0x00074E90
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06001F27 RID: 7975 RVA: 0x00076CA8 File Offset: 0x00074EA8
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06001F28 RID: 7976 RVA: 0x00076CC0 File Offset: 0x00074EC0
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06001F29 RID: 7977 RVA: 0x00076CD8 File Offset: 0x00074ED8
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06001F2A RID: 7978 RVA: 0x00076CF0 File Offset: 0x00074EF0
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06001F2B RID: 7979 RVA: 0x00076CFC File Offset: 0x00074EFC
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06001F2C RID: 7980 RVA: 0x00076D13 File Offset: 0x00074F13
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06001F2D RID: 7981 RVA: 0x00076D1C File Offset: 0x00074F1C
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06001F2E RID: 7982 RVA: 0x00076D28 File Offset: 0x00074F28
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06001F2F RID: 7983 RVA: 0x00076D3F File Offset: 0x00074F3F
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06001F30 RID: 7984 RVA: 0x00076D47 File Offset: 0x00074F47
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06001F31 RID: 7985 RVA: 0x00076D4F File Offset: 0x00074F4F
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06001F32 RID: 7986 RVA: 0x00076D58 File Offset: 0x00074F58
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06001F33 RID: 7987 RVA: 0x00076D6F File Offset: 0x00074F6F
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06001F34 RID: 7988 RVA: 0x00076D78 File Offset: 0x00074F78
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06001F35 RID: 7989 RVA: 0x00076D8F File Offset: 0x00074F8F
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06001F36 RID: 7990 RVA: 0x00076D98 File Offset: 0x00074F98
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06001F37 RID: 7991 RVA: 0x00076DB0 File Offset: 0x00074FB0
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06001F38 RID: 7992 RVA: 0x00076DC8 File Offset: 0x00074FC8
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020000EC RID: 236
		public struct Columns
		{
			// Token: 0x04000691 RID: 1681
			public static string Id = "Id";

			// Token: 0x04000692 RID: 1682
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x04000693 RID: 1683
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x04000694 RID: 1684
			public static string MaChiphi = "ma_chiphi";

			// Token: 0x04000695 RID: 1685
			public static string SoLuong = "so_luong";

			// Token: 0x04000696 RID: 1686
			public static string DonGia = "don_gia";

			// Token: 0x04000697 RID: 1687
			public static string BnhanChitra = "bnhan_chitra";

			// Token: 0x04000698 RID: 1688
			public static string BhytChitra = "bhyt_chitra";

			// Token: 0x04000699 RID: 1689
			public static string PhuThu = "phu_thu";

			// Token: 0x0400069A RID: 1690
			public static string NgayThanhtoan = "ngay_thanhtoan";

			// Token: 0x0400069B RID: 1691
			public static string TrangthaiThanhtoan = "trangthai_thanhtoan";

			// Token: 0x0400069C RID: 1692
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x0400069D RID: 1693
			public static string NgayTao = "ngay_tao";

			// Token: 0x0400069E RID: 1694
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x0400069F RID: 1695
			public static string NgaySua = "ngay_sua";
		}
	}
}
