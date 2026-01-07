using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000173 RID: 371
	[Serializable]
	public class NoitruChiphithem : ActiveRecord<NoitruChiphithem>, IActiveRecord, IRecordBase
	{
		// Token: 0x0600325B RID: 12891 RVA: 0x000C0674 File Offset: 0x000BE874
		public NoitruChiphithem()
		{
			NoitruChiphithem.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x0600325C RID: 12892 RVA: 0x000C0693 File Offset: 0x000BE893
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x0600325D RID: 12893 RVA: 0x000C06A0 File Offset: 0x000BE8A0
		public NoitruChiphithem(bool useDatabaseDefaults)
		{
			NoitruChiphithem.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x0600325E RID: 12894 RVA: 0x000C06D2 File Offset: 0x000BE8D2
		public NoitruChiphithem(object keyID)
		{
			NoitruChiphithem.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x0600325F RID: 12895 RVA: 0x000C06F2 File Offset: 0x000BE8F2
		public NoitruChiphithem(string columnName, object columnValue)
		{
			NoitruChiphithem.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06003260 RID: 12896 RVA: 0x000C0713 File Offset: 0x000BE913
		protected static void SetSQLProps()
		{
			NoitruChiphithem.GetTableSchema();
		}

		// Token: 0x06003261 RID: 12897 RVA: 0x000C071C File Offset: 0x000BE91C
		public static Query CreateQuery()
		{
			return new Query(NoitruChiphithem.Schema);
		}

		// Token: 0x170013B0 RID: 5040
		// (get) Token: 0x06003262 RID: 12898 RVA: 0x000C0738 File Offset: 0x000BE938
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

		// Token: 0x06003263 RID: 12899 RVA: 0x000C0764 File Offset: 0x000BE964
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

		// Token: 0x170013B1 RID: 5041
		// (get) Token: 0x06003264 RID: 12900 RVA: 0x000C0F00 File Offset: 0x000BF100
		// (set) Token: 0x06003265 RID: 12901 RVA: 0x000C0F1D File Offset: 0x000BF11D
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

		// Token: 0x170013B2 RID: 5042
		// (get) Token: 0x06003266 RID: 12902 RVA: 0x000C0F34 File Offset: 0x000BF134
		// (set) Token: 0x06003267 RID: 12903 RVA: 0x000C0F51 File Offset: 0x000BF151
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

		// Token: 0x170013B3 RID: 5043
		// (get) Token: 0x06003268 RID: 12904 RVA: 0x000C0F68 File Offset: 0x000BF168
		// (set) Token: 0x06003269 RID: 12905 RVA: 0x000C0F85 File Offset: 0x000BF185
		[Bindable(true)]
		[XmlAttribute("MaLuotkham")]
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

		// Token: 0x170013B4 RID: 5044
		// (get) Token: 0x0600326A RID: 12906 RVA: 0x000C0F98 File Offset: 0x000BF198
		// (set) Token: 0x0600326B RID: 12907 RVA: 0x000C0FB5 File Offset: 0x000BF1B5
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

		// Token: 0x170013B5 RID: 5045
		// (get) Token: 0x0600326C RID: 12908 RVA: 0x000C0FC8 File Offset: 0x000BF1C8
		// (set) Token: 0x0600326D RID: 12909 RVA: 0x000C0FE5 File Offset: 0x000BF1E5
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

		// Token: 0x170013B6 RID: 5046
		// (get) Token: 0x0600326E RID: 12910 RVA: 0x000C0FFC File Offset: 0x000BF1FC
		// (set) Token: 0x0600326F RID: 12911 RVA: 0x000C1019 File Offset: 0x000BF219
		[XmlAttribute("DonGia")]
		[Bindable(true)]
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

		// Token: 0x170013B7 RID: 5047
		// (get) Token: 0x06003270 RID: 12912 RVA: 0x000C1030 File Offset: 0x000BF230
		// (set) Token: 0x06003271 RID: 12913 RVA: 0x000C104D File Offset: 0x000BF24D
		[XmlAttribute("BnhanChitra")]
		[Bindable(true)]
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

		// Token: 0x170013B8 RID: 5048
		// (get) Token: 0x06003272 RID: 12914 RVA: 0x000C1064 File Offset: 0x000BF264
		// (set) Token: 0x06003273 RID: 12915 RVA: 0x000C1081 File Offset: 0x000BF281
		[Bindable(true)]
		[XmlAttribute("BhytChitra")]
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

		// Token: 0x170013B9 RID: 5049
		// (get) Token: 0x06003274 RID: 12916 RVA: 0x000C1098 File Offset: 0x000BF298
		// (set) Token: 0x06003275 RID: 12917 RVA: 0x000C10B5 File Offset: 0x000BF2B5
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

		// Token: 0x170013BA RID: 5050
		// (get) Token: 0x06003276 RID: 12918 RVA: 0x000C10CC File Offset: 0x000BF2CC
		// (set) Token: 0x06003277 RID: 12919 RVA: 0x000C10E9 File Offset: 0x000BF2E9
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

		// Token: 0x170013BB RID: 5051
		// (get) Token: 0x06003278 RID: 12920 RVA: 0x000C1100 File Offset: 0x000BF300
		// (set) Token: 0x06003279 RID: 12921 RVA: 0x000C111D File Offset: 0x000BF31D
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

		// Token: 0x170013BC RID: 5052
		// (get) Token: 0x0600327A RID: 12922 RVA: 0x000C1134 File Offset: 0x000BF334
		// (set) Token: 0x0600327B RID: 12923 RVA: 0x000C1151 File Offset: 0x000BF351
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

		// Token: 0x170013BD RID: 5053
		// (get) Token: 0x0600327C RID: 12924 RVA: 0x000C1164 File Offset: 0x000BF364
		// (set) Token: 0x0600327D RID: 12925 RVA: 0x000C1181 File Offset: 0x000BF381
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

		// Token: 0x170013BE RID: 5054
		// (get) Token: 0x0600327E RID: 12926 RVA: 0x000C1198 File Offset: 0x000BF398
		// (set) Token: 0x0600327F RID: 12927 RVA: 0x000C11B5 File Offset: 0x000BF3B5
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

		// Token: 0x170013BF RID: 5055
		// (get) Token: 0x06003280 RID: 12928 RVA: 0x000C11C8 File Offset: 0x000BF3C8
		// (set) Token: 0x06003281 RID: 12929 RVA: 0x000C11E5 File Offset: 0x000BF3E5
		[Bindable(true)]
		[XmlAttribute("NgaySua")]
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

		// Token: 0x06003282 RID: 12930 RVA: 0x000C11FC File Offset: 0x000BF3FC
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

		// Token: 0x06003283 RID: 12931 RVA: 0x000C12CC File Offset: 0x000BF4CC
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

		// Token: 0x170013C0 RID: 5056
		// (get) Token: 0x06003284 RID: 12932 RVA: 0x000C13AC File Offset: 0x000BF5AC
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return NoitruChiphithem.Schema.Columns[0];
			}
		}

		// Token: 0x170013C1 RID: 5057
		// (get) Token: 0x06003285 RID: 12933 RVA: 0x000C13D0 File Offset: 0x000BF5D0
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return NoitruChiphithem.Schema.Columns[1];
			}
		}

		// Token: 0x170013C2 RID: 5058
		// (get) Token: 0x06003286 RID: 12934 RVA: 0x000C13F4 File Offset: 0x000BF5F4
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return NoitruChiphithem.Schema.Columns[2];
			}
		}

		// Token: 0x170013C3 RID: 5059
		// (get) Token: 0x06003287 RID: 12935 RVA: 0x000C1418 File Offset: 0x000BF618
		public static TableSchema.TableColumn MaChiphiColumn
		{
			get
			{
				return NoitruChiphithem.Schema.Columns[3];
			}
		}

		// Token: 0x170013C4 RID: 5060
		// (get) Token: 0x06003288 RID: 12936 RVA: 0x000C143C File Offset: 0x000BF63C
		public static TableSchema.TableColumn SoLuongColumn
		{
			get
			{
				return NoitruChiphithem.Schema.Columns[4];
			}
		}

		// Token: 0x170013C5 RID: 5061
		// (get) Token: 0x06003289 RID: 12937 RVA: 0x000C1460 File Offset: 0x000BF660
		public static TableSchema.TableColumn DonGiaColumn
		{
			get
			{
				return NoitruChiphithem.Schema.Columns[5];
			}
		}

		// Token: 0x170013C6 RID: 5062
		// (get) Token: 0x0600328A RID: 12938 RVA: 0x000C1484 File Offset: 0x000BF684
		public static TableSchema.TableColumn BnhanChitraColumn
		{
			get
			{
				return NoitruChiphithem.Schema.Columns[6];
			}
		}

		// Token: 0x170013C7 RID: 5063
		// (get) Token: 0x0600328B RID: 12939 RVA: 0x000C14A8 File Offset: 0x000BF6A8
		public static TableSchema.TableColumn BhytChitraColumn
		{
			get
			{
				return NoitruChiphithem.Schema.Columns[7];
			}
		}

		// Token: 0x170013C8 RID: 5064
		// (get) Token: 0x0600328C RID: 12940 RVA: 0x000C14CC File Offset: 0x000BF6CC
		public static TableSchema.TableColumn PhuThuColumn
		{
			get
			{
				return NoitruChiphithem.Schema.Columns[8];
			}
		}

		// Token: 0x170013C9 RID: 5065
		// (get) Token: 0x0600328D RID: 12941 RVA: 0x000C14F0 File Offset: 0x000BF6F0
		public static TableSchema.TableColumn NgayThanhtoanColumn
		{
			get
			{
				return NoitruChiphithem.Schema.Columns[9];
			}
		}

		// Token: 0x170013CA RID: 5066
		// (get) Token: 0x0600328E RID: 12942 RVA: 0x000C1514 File Offset: 0x000BF714
		public static TableSchema.TableColumn TrangthaiThanhtoanColumn
		{
			get
			{
				return NoitruChiphithem.Schema.Columns[10];
			}
		}

		// Token: 0x170013CB RID: 5067
		// (get) Token: 0x0600328F RID: 12943 RVA: 0x000C1538 File Offset: 0x000BF738
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return NoitruChiphithem.Schema.Columns[11];
			}
		}

		// Token: 0x170013CC RID: 5068
		// (get) Token: 0x06003290 RID: 12944 RVA: 0x000C155C File Offset: 0x000BF75C
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return NoitruChiphithem.Schema.Columns[12];
			}
		}

		// Token: 0x170013CD RID: 5069
		// (get) Token: 0x06003291 RID: 12945 RVA: 0x000C1580 File Offset: 0x000BF780
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return NoitruChiphithem.Schema.Columns[13];
			}
		}

		// Token: 0x170013CE RID: 5070
		// (get) Token: 0x06003292 RID: 12946 RVA: 0x000C15A4 File Offset: 0x000BF7A4
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return NoitruChiphithem.Schema.Columns[14];
			}
		}

		// Token: 0x06003293 RID: 12947 RVA: 0x000C15C8 File Offset: 0x000BF7C8
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06003294 RID: 12948 RVA: 0x000C15E0 File Offset: 0x000BF7E0
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06003295 RID: 12949 RVA: 0x000C15F8 File Offset: 0x000BF7F8
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06003296 RID: 12950 RVA: 0x000C1600 File Offset: 0x000BF800
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003297 RID: 12951 RVA: 0x000C1609 File Offset: 0x000BF809
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003298 RID: 12952 RVA: 0x000C1612 File Offset: 0x000BF812
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003299 RID: 12953 RVA: 0x000C161C File Offset: 0x000BF81C
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x0600329A RID: 12954 RVA: 0x000C1634 File Offset: 0x000BF834
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x0600329B RID: 12955 RVA: 0x000C164C File Offset: 0x000BF84C
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x0600329C RID: 12956 RVA: 0x000C1664 File Offset: 0x000BF864
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x0600329D RID: 12957 RVA: 0x000C167C File Offset: 0x000BF87C
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x0600329E RID: 12958 RVA: 0x000C1694 File Offset: 0x000BF894
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x0600329F RID: 12959 RVA: 0x000C16AB File Offset: 0x000BF8AB
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060032A0 RID: 12960 RVA: 0x000C16B3 File Offset: 0x000BF8B3
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060032A1 RID: 12961 RVA: 0x000C16BB File Offset: 0x000BF8BB
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060032A2 RID: 12962 RVA: 0x000C16C4 File Offset: 0x000BF8C4
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060032A3 RID: 12963 RVA: 0x000C16DC File Offset: 0x000BF8DC
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060032A4 RID: 12964 RVA: 0x000C16F4 File Offset: 0x000BF8F4
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060032A5 RID: 12965 RVA: 0x000C170C File Offset: 0x000BF90C
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060032A6 RID: 12966 RVA: 0x000C1723 File Offset: 0x000BF923
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060032A7 RID: 12967 RVA: 0x000C1730 File Offset: 0x000BF930
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060032A8 RID: 12968 RVA: 0x000C1748 File Offset: 0x000BF948
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060032A9 RID: 12969 RVA: 0x000C1760 File Offset: 0x000BF960
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060032AA RID: 12970 RVA: 0x000C1778 File Offset: 0x000BF978
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060032AB RID: 12971 RVA: 0x000C1790 File Offset: 0x000BF990
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060032AC RID: 12972 RVA: 0x000C17A8 File Offset: 0x000BF9A8
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060032AD RID: 12973 RVA: 0x000C17B4 File Offset: 0x000BF9B4
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060032AE RID: 12974 RVA: 0x000C17CB File Offset: 0x000BF9CB
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060032AF RID: 12975 RVA: 0x000C17D4 File Offset: 0x000BF9D4
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060032B0 RID: 12976 RVA: 0x000C17E0 File Offset: 0x000BF9E0
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060032B1 RID: 12977 RVA: 0x000C17F7 File Offset: 0x000BF9F7
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060032B2 RID: 12978 RVA: 0x000C17FF File Offset: 0x000BF9FF
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060032B3 RID: 12979 RVA: 0x000C1807 File Offset: 0x000BFA07
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060032B4 RID: 12980 RVA: 0x000C1810 File Offset: 0x000BFA10
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060032B5 RID: 12981 RVA: 0x000C1827 File Offset: 0x000BFA27
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x060032B6 RID: 12982 RVA: 0x000C1830 File Offset: 0x000BFA30
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060032B7 RID: 12983 RVA: 0x000C1847 File Offset: 0x000BFA47
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x060032B8 RID: 12984 RVA: 0x000C1850 File Offset: 0x000BFA50
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060032B9 RID: 12985 RVA: 0x000C1868 File Offset: 0x000BFA68
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060032BA RID: 12986 RVA: 0x000C1880 File Offset: 0x000BFA80
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000174 RID: 372
		public struct Columns
		{
			// Token: 0x04000AAF RID: 2735
			public static string Id = "Id";

			// Token: 0x04000AB0 RID: 2736
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x04000AB1 RID: 2737
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x04000AB2 RID: 2738
			public static string MaChiphi = "ma_chiphi";

			// Token: 0x04000AB3 RID: 2739
			public static string SoLuong = "so_luong";

			// Token: 0x04000AB4 RID: 2740
			public static string DonGia = "don_gia";

			// Token: 0x04000AB5 RID: 2741
			public static string BnhanChitra = "bnhan_chitra";

			// Token: 0x04000AB6 RID: 2742
			public static string BhytChitra = "bhyt_chitra";

			// Token: 0x04000AB7 RID: 2743
			public static string PhuThu = "phu_thu";

			// Token: 0x04000AB8 RID: 2744
			public static string NgayThanhtoan = "ngay_thanhtoan";

			// Token: 0x04000AB9 RID: 2745
			public static string TrangthaiThanhtoan = "trangthai_thanhtoan";

			// Token: 0x04000ABA RID: 2746
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000ABB RID: 2747
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000ABC RID: 2748
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000ABD RID: 2749
			public static string NgaySua = "ngay_sua";
		}
	}
}
