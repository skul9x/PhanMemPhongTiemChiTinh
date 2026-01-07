using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200011F RID: 287
	[Serializable]
	public class KnChidinhChitiet : ActiveRecord<KnChidinhChitiet>, IActiveRecord, IRecordBase
	{
		// Token: 0x06002704 RID: 9988 RVA: 0x00095AB4 File Offset: 0x00093CB4
		public KnChidinhChitiet()
		{
			KnChidinhChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06002705 RID: 9989 RVA: 0x00095AD3 File Offset: 0x00093CD3
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06002706 RID: 9990 RVA: 0x00095AE0 File Offset: 0x00093CE0
		public KnChidinhChitiet(bool useDatabaseDefaults)
		{
			KnChidinhChitiet.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06002707 RID: 9991 RVA: 0x00095B12 File Offset: 0x00093D12
		public KnChidinhChitiet(object keyID)
		{
			KnChidinhChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06002708 RID: 9992 RVA: 0x00095B32 File Offset: 0x00093D32
		public KnChidinhChitiet(string columnName, object columnValue)
		{
			KnChidinhChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06002709 RID: 9993 RVA: 0x00095B53 File Offset: 0x00093D53
		protected static void SetSQLProps()
		{
			KnChidinhChitiet.GetTableSchema();
		}

		// Token: 0x0600270A RID: 9994 RVA: 0x00095B5C File Offset: 0x00093D5C
		public static Query CreateQuery()
		{
			return new Query(KnChidinhChitiet.Schema);
		}

		// Token: 0x17000F6A RID: 3946
		// (get) Token: 0x0600270B RID: 9995 RVA: 0x00095B78 File Offset: 0x00093D78
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<KnChidinhChitiet>.BaseSchema == null)
				{
					KnChidinhChitiet.SetSQLProps();
				}
				return RecordBase<KnChidinhChitiet>.BaseSchema;
			}
		}

		// Token: 0x0600270C RID: 9996 RVA: 0x00095BA4 File Offset: 0x00093DA4
		private static void GetTableSchema()
		{
			if (!RecordBase<KnChidinhChitiet>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("kn_chidinh_chitiet", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_chidinh_chitiet";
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
				tableColumn2.ColumnName = "id_chidinh";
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
				tableColumn3.ColumnName = "ma_chidinh";
				tableColumn3.DataType = DbType.AnsiString;
				tableColumn3.MaxLength = 20;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "id_dichvu";
				tableColumn4.DataType = DbType.Int16;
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
				tableColumn5.ColumnName = "id_chitietdichvu";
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
				tableColumn6.IsNullable = true;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "phu_thu";
				tableColumn7.DataType = DbType.Decimal;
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
				tableColumn8.ColumnName = "so_luong";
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
				tableColumn9.ColumnName = "donvi";
				tableColumn9.DataType = DbType.AnsiString;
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
				tableColumn10.ColumnName = "pp_kiemnghiem";
				tableColumn10.DataType = DbType.AnsiString;
				tableColumn10.MaxLength = 30;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "qcvn";
				tableColumn11.DataType = DbType.AnsiString;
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
				tableColumn12.ColumnName = "thanh_tien";
				tableColumn12.DataType = DbType.Decimal;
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
				tableColumn13.ColumnName = "ngay_nhapmau";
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
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "ketqua";
				tableColumn14.DataType = DbType.String;
				tableColumn14.MaxLength = 500;
				tableColumn14.AutoIncrement = false;
				tableColumn14.IsNullable = true;
				tableColumn14.IsPrimaryKey = false;
				tableColumn14.IsForeignKey = false;
				tableColumn14.IsReadOnly = false;
				tableColumn14.DefaultSetting = "";
				tableColumn14.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn14);
				TableSchema.TableColumn tableColumn15 = new TableSchema.TableColumn(table);
				tableColumn15.ColumnName = "ngaynhap_ketqua";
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
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "nguoinhap_kq";
				tableColumn16.DataType = DbType.AnsiString;
				tableColumn16.MaxLength = 20;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = true;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				tableColumn16.DefaultSetting = "";
				tableColumn16.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "trangthai_thanhtoan";
				tableColumn17.DataType = DbType.Byte;
				tableColumn17.MaxLength = 0;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = true;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				tableColumn17.DefaultSetting = "";
				tableColumn17.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "trang_thai";
				tableColumn18.DataType = DbType.Int16;
				tableColumn18.MaxLength = 0;
				tableColumn18.AutoIncrement = false;
				tableColumn18.IsNullable = true;
				tableColumn18.IsPrimaryKey = false;
				tableColumn18.IsForeignKey = false;
				tableColumn18.IsReadOnly = false;
				tableColumn18.DefaultSetting = "";
				tableColumn18.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn18);
				TableSchema.TableColumn tableColumn19 = new TableSchema.TableColumn(table);
				tableColumn19.ColumnName = "chitieu_phantich";
				tableColumn19.DataType = DbType.String;
				tableColumn19.MaxLength = 254;
				tableColumn19.AutoIncrement = false;
				tableColumn19.IsNullable = true;
				tableColumn19.IsPrimaryKey = false;
				tableColumn19.IsForeignKey = false;
				tableColumn19.IsReadOnly = false;
				tableColumn19.DefaultSetting = "";
				tableColumn19.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn19);
				TableSchema.TableColumn tableColumn20 = new TableSchema.TableColumn(table);
				tableColumn20.ColumnName = "mahoa_mau";
				tableColumn20.DataType = DbType.AnsiString;
				tableColumn20.MaxLength = 20;
				tableColumn20.AutoIncrement = false;
				tableColumn20.IsNullable = true;
				tableColumn20.IsPrimaryKey = false;
				tableColumn20.IsForeignKey = false;
				tableColumn20.IsReadOnly = false;
				tableColumn20.DefaultSetting = "";
				tableColumn20.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn20);
				TableSchema.TableColumn tableColumn21 = new TableSchema.TableColumn(table);
				tableColumn21.ColumnName = "nguoi_tao";
				tableColumn21.DataType = DbType.AnsiString;
				tableColumn21.MaxLength = 20;
				tableColumn21.AutoIncrement = false;
				tableColumn21.IsNullable = true;
				tableColumn21.IsPrimaryKey = false;
				tableColumn21.IsForeignKey = false;
				tableColumn21.IsReadOnly = false;
				tableColumn21.DefaultSetting = "";
				tableColumn21.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn21);
				TableSchema.TableColumn tableColumn22 = new TableSchema.TableColumn(table);
				tableColumn22.ColumnName = "ngay_tao";
				tableColumn22.DataType = DbType.DateTime;
				tableColumn22.MaxLength = 0;
				tableColumn22.AutoIncrement = false;
				tableColumn22.IsNullable = true;
				tableColumn22.IsPrimaryKey = false;
				tableColumn22.IsForeignKey = false;
				tableColumn22.IsReadOnly = false;
				tableColumn22.DefaultSetting = "";
				tableColumn22.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn22);
				TableSchema.TableColumn tableColumn23 = new TableSchema.TableColumn(table);
				tableColumn23.ColumnName = "nguoi_sua";
				tableColumn23.DataType = DbType.AnsiString;
				tableColumn23.MaxLength = 20;
				tableColumn23.AutoIncrement = false;
				tableColumn23.IsNullable = true;
				tableColumn23.IsPrimaryKey = false;
				tableColumn23.IsForeignKey = false;
				tableColumn23.IsReadOnly = false;
				tableColumn23.DefaultSetting = "";
				tableColumn23.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn23);
				TableSchema.TableColumn tableColumn24 = new TableSchema.TableColumn(table);
				tableColumn24.ColumnName = "ngay_sua";
				tableColumn24.DataType = DbType.DateTime;
				tableColumn24.MaxLength = 0;
				tableColumn24.AutoIncrement = false;
				tableColumn24.IsNullable = true;
				tableColumn24.IsPrimaryKey = false;
				tableColumn24.IsForeignKey = false;
				tableColumn24.IsReadOnly = false;
				tableColumn24.DefaultSetting = "";
				tableColumn24.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn24);
				TableSchema.TableColumn tableColumn25 = new TableSchema.TableColumn(table);
				tableColumn25.ColumnName = "ip_maytao";
				tableColumn25.DataType = DbType.AnsiString;
				tableColumn25.MaxLength = 20;
				tableColumn25.AutoIncrement = false;
				tableColumn25.IsNullable = true;
				tableColumn25.IsPrimaryKey = false;
				tableColumn25.IsForeignKey = false;
				tableColumn25.IsReadOnly = false;
				tableColumn25.DefaultSetting = "";
				tableColumn25.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn25);
				TableSchema.TableColumn tableColumn26 = new TableSchema.TableColumn(table);
				tableColumn26.ColumnName = "ip_maysua";
				tableColumn26.DataType = DbType.AnsiString;
				tableColumn26.MaxLength = 20;
				tableColumn26.AutoIncrement = false;
				tableColumn26.IsNullable = true;
				tableColumn26.IsPrimaryKey = false;
				tableColumn26.IsForeignKey = false;
				tableColumn26.IsReadOnly = false;
				tableColumn26.DefaultSetting = "";
				tableColumn26.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn26);
				RecordBase<KnChidinhChitiet>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("kn_chidinh_chitiet", table);
			}
		}

		// Token: 0x17000F6B RID: 3947
		// (get) Token: 0x0600270D RID: 9997 RVA: 0x000968A0 File Offset: 0x00094AA0
		// (set) Token: 0x0600270E RID: 9998 RVA: 0x000968BD File Offset: 0x00094ABD
		[XmlAttribute("IdChidinhChitiet")]
		[Bindable(true)]
		public long IdChidinhChitiet
		{
			get
			{
				return base.GetColumnValue<long>(KnChidinhChitiet.Columns.IdChidinhChitiet);
			}
			set
			{
				base.SetColumnValue(KnChidinhChitiet.Columns.IdChidinhChitiet, value);
			}
		}

		// Token: 0x17000F6C RID: 3948
		// (get) Token: 0x0600270F RID: 9999 RVA: 0x000968D4 File Offset: 0x00094AD4
		// (set) Token: 0x06002710 RID: 10000 RVA: 0x000968F1 File Offset: 0x00094AF1
		[Bindable(true)]
		[XmlAttribute("IdChidinh")]
		public long IdChidinh
		{
			get
			{
				return base.GetColumnValue<long>(KnChidinhChitiet.Columns.IdChidinh);
			}
			set
			{
				base.SetColumnValue(KnChidinhChitiet.Columns.IdChidinh, value);
			}
		}

		// Token: 0x17000F6D RID: 3949
		// (get) Token: 0x06002711 RID: 10001 RVA: 0x00096908 File Offset: 0x00094B08
		// (set) Token: 0x06002712 RID: 10002 RVA: 0x00096925 File Offset: 0x00094B25
		[Bindable(true)]
		[XmlAttribute("MaChidinh")]
		public string MaChidinh
		{
			get
			{
				return base.GetColumnValue<string>(KnChidinhChitiet.Columns.MaChidinh);
			}
			set
			{
				base.SetColumnValue(KnChidinhChitiet.Columns.MaChidinh, value);
			}
		}

		// Token: 0x17000F6E RID: 3950
		// (get) Token: 0x06002713 RID: 10003 RVA: 0x00096938 File Offset: 0x00094B38
		// (set) Token: 0x06002714 RID: 10004 RVA: 0x00096955 File Offset: 0x00094B55
		[XmlAttribute("IdDichvu")]
		[Bindable(true)]
		public short IdDichvu
		{
			get
			{
				return base.GetColumnValue<short>(KnChidinhChitiet.Columns.IdDichvu);
			}
			set
			{
				base.SetColumnValue(KnChidinhChitiet.Columns.IdDichvu, value);
			}
		}

		// Token: 0x17000F6F RID: 3951
		// (get) Token: 0x06002715 RID: 10005 RVA: 0x0009696C File Offset: 0x00094B6C
		// (set) Token: 0x06002716 RID: 10006 RVA: 0x00096989 File Offset: 0x00094B89
		[Bindable(true)]
		[XmlAttribute("IdChitietdichvu")]
		public int IdChitietdichvu
		{
			get
			{
				return base.GetColumnValue<int>(KnChidinhChitiet.Columns.IdChitietdichvu);
			}
			set
			{
				base.SetColumnValue(KnChidinhChitiet.Columns.IdChitietdichvu, value);
			}
		}

		// Token: 0x17000F70 RID: 3952
		// (get) Token: 0x06002717 RID: 10007 RVA: 0x000969A0 File Offset: 0x00094BA0
		// (set) Token: 0x06002718 RID: 10008 RVA: 0x000969BD File Offset: 0x00094BBD
		[Bindable(true)]
		[XmlAttribute("DonGia")]
		public decimal? DonGia
		{
			get
			{
				return base.GetColumnValue<decimal?>(KnChidinhChitiet.Columns.DonGia);
			}
			set
			{
				base.SetColumnValue(KnChidinhChitiet.Columns.DonGia, value);
			}
		}

		// Token: 0x17000F71 RID: 3953
		// (get) Token: 0x06002719 RID: 10009 RVA: 0x000969D4 File Offset: 0x00094BD4
		// (set) Token: 0x0600271A RID: 10010 RVA: 0x000969F1 File Offset: 0x00094BF1
		[Bindable(true)]
		[XmlAttribute("PhuThu")]
		public decimal? PhuThu
		{
			get
			{
				return base.GetColumnValue<decimal?>(KnChidinhChitiet.Columns.PhuThu);
			}
			set
			{
				base.SetColumnValue(KnChidinhChitiet.Columns.PhuThu, value);
			}
		}

		// Token: 0x17000F72 RID: 3954
		// (get) Token: 0x0600271B RID: 10011 RVA: 0x00096A08 File Offset: 0x00094C08
		// (set) Token: 0x0600271C RID: 10012 RVA: 0x00096A25 File Offset: 0x00094C25
		[XmlAttribute("SoLuong")]
		[Bindable(true)]
		public decimal? SoLuong
		{
			get
			{
				return base.GetColumnValue<decimal?>(KnChidinhChitiet.Columns.SoLuong);
			}
			set
			{
				base.SetColumnValue(KnChidinhChitiet.Columns.SoLuong, value);
			}
		}

		// Token: 0x17000F73 RID: 3955
		// (get) Token: 0x0600271D RID: 10013 RVA: 0x00096A3C File Offset: 0x00094C3C
		// (set) Token: 0x0600271E RID: 10014 RVA: 0x00096A59 File Offset: 0x00094C59
		[Bindable(true)]
		[XmlAttribute("Donvi")]
		public string Donvi
		{
			get
			{
				return base.GetColumnValue<string>(KnChidinhChitiet.Columns.Donvi);
			}
			set
			{
				base.SetColumnValue(KnChidinhChitiet.Columns.Donvi, value);
			}
		}

		// Token: 0x17000F74 RID: 3956
		// (get) Token: 0x0600271F RID: 10015 RVA: 0x00096A6C File Offset: 0x00094C6C
		// (set) Token: 0x06002720 RID: 10016 RVA: 0x00096A89 File Offset: 0x00094C89
		[Bindable(true)]
		[XmlAttribute("PpKiemnghiem")]
		public string PpKiemnghiem
		{
			get
			{
				return base.GetColumnValue<string>(KnChidinhChitiet.Columns.PpKiemnghiem);
			}
			set
			{
				base.SetColumnValue(KnChidinhChitiet.Columns.PpKiemnghiem, value);
			}
		}

		// Token: 0x17000F75 RID: 3957
		// (get) Token: 0x06002721 RID: 10017 RVA: 0x00096A9C File Offset: 0x00094C9C
		// (set) Token: 0x06002722 RID: 10018 RVA: 0x00096AB9 File Offset: 0x00094CB9
		[XmlAttribute("Qcvn")]
		[Bindable(true)]
		public string Qcvn
		{
			get
			{
				return base.GetColumnValue<string>(KnChidinhChitiet.Columns.Qcvn);
			}
			set
			{
				base.SetColumnValue(KnChidinhChitiet.Columns.Qcvn, value);
			}
		}

		// Token: 0x17000F76 RID: 3958
		// (get) Token: 0x06002723 RID: 10019 RVA: 0x00096ACC File Offset: 0x00094CCC
		// (set) Token: 0x06002724 RID: 10020 RVA: 0x00096AE9 File Offset: 0x00094CE9
		[Bindable(true)]
		[XmlAttribute("ThanhTien")]
		public decimal? ThanhTien
		{
			get
			{
				return base.GetColumnValue<decimal?>(KnChidinhChitiet.Columns.ThanhTien);
			}
			set
			{
				base.SetColumnValue(KnChidinhChitiet.Columns.ThanhTien, value);
			}
		}

		// Token: 0x17000F77 RID: 3959
		// (get) Token: 0x06002725 RID: 10021 RVA: 0x00096B00 File Offset: 0x00094D00
		// (set) Token: 0x06002726 RID: 10022 RVA: 0x00096B1D File Offset: 0x00094D1D
		[Bindable(true)]
		[XmlAttribute("NgayNhapmau")]
		public DateTime? NgayNhapmau
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KnChidinhChitiet.Columns.NgayNhapmau);
			}
			set
			{
				base.SetColumnValue(KnChidinhChitiet.Columns.NgayNhapmau, value);
			}
		}

		// Token: 0x17000F78 RID: 3960
		// (get) Token: 0x06002727 RID: 10023 RVA: 0x00096B34 File Offset: 0x00094D34
		// (set) Token: 0x06002728 RID: 10024 RVA: 0x00096B51 File Offset: 0x00094D51
		[Bindable(true)]
		[XmlAttribute("Ketqua")]
		public string Ketqua
		{
			get
			{
				return base.GetColumnValue<string>(KnChidinhChitiet.Columns.Ketqua);
			}
			set
			{
				base.SetColumnValue(KnChidinhChitiet.Columns.Ketqua, value);
			}
		}

		// Token: 0x17000F79 RID: 3961
		// (get) Token: 0x06002729 RID: 10025 RVA: 0x00096B64 File Offset: 0x00094D64
		// (set) Token: 0x0600272A RID: 10026 RVA: 0x00096B81 File Offset: 0x00094D81
		[Bindable(true)]
		[XmlAttribute("NgaynhapKetqua")]
		public DateTime? NgaynhapKetqua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KnChidinhChitiet.Columns.NgaynhapKetqua);
			}
			set
			{
				base.SetColumnValue(KnChidinhChitiet.Columns.NgaynhapKetqua, value);
			}
		}

		// Token: 0x17000F7A RID: 3962
		// (get) Token: 0x0600272B RID: 10027 RVA: 0x00096B98 File Offset: 0x00094D98
		// (set) Token: 0x0600272C RID: 10028 RVA: 0x00096BB5 File Offset: 0x00094DB5
		[XmlAttribute("NguoinhapKq")]
		[Bindable(true)]
		public string NguoinhapKq
		{
			get
			{
				return base.GetColumnValue<string>(KnChidinhChitiet.Columns.NguoinhapKq);
			}
			set
			{
				base.SetColumnValue(KnChidinhChitiet.Columns.NguoinhapKq, value);
			}
		}

		// Token: 0x17000F7B RID: 3963
		// (get) Token: 0x0600272D RID: 10029 RVA: 0x00096BC8 File Offset: 0x00094DC8
		// (set) Token: 0x0600272E RID: 10030 RVA: 0x00096BE5 File Offset: 0x00094DE5
		[XmlAttribute("TrangthaiThanhtoan")]
		[Bindable(true)]
		public byte? TrangthaiThanhtoan
		{
			get
			{
				return base.GetColumnValue<byte?>(KnChidinhChitiet.Columns.TrangthaiThanhtoan);
			}
			set
			{
				base.SetColumnValue(KnChidinhChitiet.Columns.TrangthaiThanhtoan, value);
			}
		}

		// Token: 0x17000F7C RID: 3964
		// (get) Token: 0x0600272F RID: 10031 RVA: 0x00096BFC File Offset: 0x00094DFC
		// (set) Token: 0x06002730 RID: 10032 RVA: 0x00096C19 File Offset: 0x00094E19
		[Bindable(true)]
		[XmlAttribute("TrangThai")]
		public short? TrangThai
		{
			get
			{
				return base.GetColumnValue<short?>(KnChidinhChitiet.Columns.TrangThai);
			}
			set
			{
				base.SetColumnValue(KnChidinhChitiet.Columns.TrangThai, value);
			}
		}

		// Token: 0x17000F7D RID: 3965
		// (get) Token: 0x06002731 RID: 10033 RVA: 0x00096C30 File Offset: 0x00094E30
		// (set) Token: 0x06002732 RID: 10034 RVA: 0x00096C4D File Offset: 0x00094E4D
		[Bindable(true)]
		[XmlAttribute("ChitieuPhantich")]
		public string ChitieuPhantich
		{
			get
			{
				return base.GetColumnValue<string>(KnChidinhChitiet.Columns.ChitieuPhantich);
			}
			set
			{
				base.SetColumnValue(KnChidinhChitiet.Columns.ChitieuPhantich, value);
			}
		}

		// Token: 0x17000F7E RID: 3966
		// (get) Token: 0x06002733 RID: 10035 RVA: 0x00096C60 File Offset: 0x00094E60
		// (set) Token: 0x06002734 RID: 10036 RVA: 0x00096C7D File Offset: 0x00094E7D
		[XmlAttribute("MahoaMau")]
		[Bindable(true)]
		public string MahoaMau
		{
			get
			{
				return base.GetColumnValue<string>(KnChidinhChitiet.Columns.MahoaMau);
			}
			set
			{
				base.SetColumnValue(KnChidinhChitiet.Columns.MahoaMau, value);
			}
		}

		// Token: 0x17000F7F RID: 3967
		// (get) Token: 0x06002735 RID: 10037 RVA: 0x00096C90 File Offset: 0x00094E90
		// (set) Token: 0x06002736 RID: 10038 RVA: 0x00096CAD File Offset: 0x00094EAD
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(KnChidinhChitiet.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(KnChidinhChitiet.Columns.NguoiTao, value);
			}
		}

		// Token: 0x17000F80 RID: 3968
		// (get) Token: 0x06002737 RID: 10039 RVA: 0x00096CC0 File Offset: 0x00094EC0
		// (set) Token: 0x06002738 RID: 10040 RVA: 0x00096CDD File Offset: 0x00094EDD
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
		public DateTime? NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KnChidinhChitiet.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(KnChidinhChitiet.Columns.NgayTao, value);
			}
		}

		// Token: 0x17000F81 RID: 3969
		// (get) Token: 0x06002739 RID: 10041 RVA: 0x00096CF4 File Offset: 0x00094EF4
		// (set) Token: 0x0600273A RID: 10042 RVA: 0x00096D11 File Offset: 0x00094F11
		[XmlAttribute("NguoiSua")]
		[Bindable(true)]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(KnChidinhChitiet.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(KnChidinhChitiet.Columns.NguoiSua, value);
			}
		}

		// Token: 0x17000F82 RID: 3970
		// (get) Token: 0x0600273B RID: 10043 RVA: 0x00096D24 File Offset: 0x00094F24
		// (set) Token: 0x0600273C RID: 10044 RVA: 0x00096D41 File Offset: 0x00094F41
		[XmlAttribute("NgaySua")]
		[Bindable(true)]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KnChidinhChitiet.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(KnChidinhChitiet.Columns.NgaySua, value);
			}
		}

		// Token: 0x17000F83 RID: 3971
		// (get) Token: 0x0600273D RID: 10045 RVA: 0x00096D58 File Offset: 0x00094F58
		// (set) Token: 0x0600273E RID: 10046 RVA: 0x00096D75 File Offset: 0x00094F75
		[Bindable(true)]
		[XmlAttribute("IpMaytao")]
		public string IpMaytao
		{
			get
			{
				return base.GetColumnValue<string>(KnChidinhChitiet.Columns.IpMaytao);
			}
			set
			{
				base.SetColumnValue(KnChidinhChitiet.Columns.IpMaytao, value);
			}
		}

		// Token: 0x17000F84 RID: 3972
		// (get) Token: 0x0600273F RID: 10047 RVA: 0x00096D88 File Offset: 0x00094F88
		// (set) Token: 0x06002740 RID: 10048 RVA: 0x00096DA5 File Offset: 0x00094FA5
		[XmlAttribute("IpMaysua")]
		[Bindable(true)]
		public string IpMaysua
		{
			get
			{
				return base.GetColumnValue<string>(KnChidinhChitiet.Columns.IpMaysua);
			}
			set
			{
				base.SetColumnValue(KnChidinhChitiet.Columns.IpMaysua, value);
			}
		}

		// Token: 0x06002741 RID: 10049 RVA: 0x00096DB8 File Offset: 0x00094FB8
		public static void Insert(long varIdChidinh, string varMaChidinh, short varIdDichvu, int varIdChitietdichvu, decimal? varDonGia, decimal? varPhuThu, decimal? varSoLuong, string varDonvi, string varPpKiemnghiem, string varQcvn, decimal? varThanhTien, DateTime? varNgayNhapmau, string varKetqua, DateTime? varNgaynhapKetqua, string varNguoinhapKq, byte? varTrangthaiThanhtoan, short? varTrangThai, string varChitieuPhantich, string varMahoaMau, string varNguoiTao, DateTime? varNgayTao, string varNguoiSua, DateTime? varNgaySua, string varIpMaytao, string varIpMaysua)
		{
			KnChidinhChitiet knChidinhChitiet = new KnChidinhChitiet();
			knChidinhChitiet.IdChidinh = varIdChidinh;
			knChidinhChitiet.MaChidinh = varMaChidinh;
			knChidinhChitiet.IdDichvu = varIdDichvu;
			knChidinhChitiet.IdChitietdichvu = varIdChitietdichvu;
			knChidinhChitiet.DonGia = varDonGia;
			knChidinhChitiet.PhuThu = varPhuThu;
			knChidinhChitiet.SoLuong = varSoLuong;
			knChidinhChitiet.Donvi = varDonvi;
			knChidinhChitiet.PpKiemnghiem = varPpKiemnghiem;
			knChidinhChitiet.Qcvn = varQcvn;
			knChidinhChitiet.ThanhTien = varThanhTien;
			knChidinhChitiet.NgayNhapmau = varNgayNhapmau;
			knChidinhChitiet.Ketqua = varKetqua;
			knChidinhChitiet.NgaynhapKetqua = varNgaynhapKetqua;
			knChidinhChitiet.NguoinhapKq = varNguoinhapKq;
			knChidinhChitiet.TrangthaiThanhtoan = varTrangthaiThanhtoan;
			knChidinhChitiet.TrangThai = varTrangThai;
			knChidinhChitiet.ChitieuPhantich = varChitieuPhantich;
			knChidinhChitiet.MahoaMau = varMahoaMau;
			knChidinhChitiet.NguoiTao = varNguoiTao;
			knChidinhChitiet.NgayTao = varNgayTao;
			knChidinhChitiet.NguoiSua = varNguoiSua;
			knChidinhChitiet.NgaySua = varNgaySua;
			knChidinhChitiet.IpMaytao = varIpMaytao;
			knChidinhChitiet.IpMaysua = varIpMaysua;
			if (HttpContext.Current != null)
			{
				knChidinhChitiet.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				knChidinhChitiet.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06002742 RID: 10050 RVA: 0x00096EE8 File Offset: 0x000950E8
		public static void Update(long varIdChidinhChitiet, long varIdChidinh, string varMaChidinh, short varIdDichvu, int varIdChitietdichvu, decimal? varDonGia, decimal? varPhuThu, decimal? varSoLuong, string varDonvi, string varPpKiemnghiem, string varQcvn, decimal? varThanhTien, DateTime? varNgayNhapmau, string varKetqua, DateTime? varNgaynhapKetqua, string varNguoinhapKq, byte? varTrangthaiThanhtoan, short? varTrangThai, string varChitieuPhantich, string varMahoaMau, string varNguoiTao, DateTime? varNgayTao, string varNguoiSua, DateTime? varNgaySua, string varIpMaytao, string varIpMaysua)
		{
			KnChidinhChitiet knChidinhChitiet = new KnChidinhChitiet();
			knChidinhChitiet.IdChidinhChitiet = varIdChidinhChitiet;
			knChidinhChitiet.IdChidinh = varIdChidinh;
			knChidinhChitiet.MaChidinh = varMaChidinh;
			knChidinhChitiet.IdDichvu = varIdDichvu;
			knChidinhChitiet.IdChitietdichvu = varIdChitietdichvu;
			knChidinhChitiet.DonGia = varDonGia;
			knChidinhChitiet.PhuThu = varPhuThu;
			knChidinhChitiet.SoLuong = varSoLuong;
			knChidinhChitiet.Donvi = varDonvi;
			knChidinhChitiet.PpKiemnghiem = varPpKiemnghiem;
			knChidinhChitiet.Qcvn = varQcvn;
			knChidinhChitiet.ThanhTien = varThanhTien;
			knChidinhChitiet.NgayNhapmau = varNgayNhapmau;
			knChidinhChitiet.Ketqua = varKetqua;
			knChidinhChitiet.NgaynhapKetqua = varNgaynhapKetqua;
			knChidinhChitiet.NguoinhapKq = varNguoinhapKq;
			knChidinhChitiet.TrangthaiThanhtoan = varTrangthaiThanhtoan;
			knChidinhChitiet.TrangThai = varTrangThai;
			knChidinhChitiet.ChitieuPhantich = varChitieuPhantich;
			knChidinhChitiet.MahoaMau = varMahoaMau;
			knChidinhChitiet.NguoiTao = varNguoiTao;
			knChidinhChitiet.NgayTao = varNgayTao;
			knChidinhChitiet.NguoiSua = varNguoiSua;
			knChidinhChitiet.NgaySua = varNgaySua;
			knChidinhChitiet.IpMaytao = varIpMaytao;
			knChidinhChitiet.IpMaysua = varIpMaysua;
			knChidinhChitiet.IsNew = false;
			if (HttpContext.Current != null)
			{
				knChidinhChitiet.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				knChidinhChitiet.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000F85 RID: 3973
		// (get) Token: 0x06002743 RID: 10051 RVA: 0x0009702C File Offset: 0x0009522C
		public static TableSchema.TableColumn IdChidinhChitietColumn
		{
			get
			{
				return KnChidinhChitiet.Schema.Columns[0];
			}
		}

		// Token: 0x17000F86 RID: 3974
		// (get) Token: 0x06002744 RID: 10052 RVA: 0x00097050 File Offset: 0x00095250
		public static TableSchema.TableColumn IdChidinhColumn
		{
			get
			{
				return KnChidinhChitiet.Schema.Columns[1];
			}
		}

		// Token: 0x17000F87 RID: 3975
		// (get) Token: 0x06002745 RID: 10053 RVA: 0x00097074 File Offset: 0x00095274
		public static TableSchema.TableColumn MaChidinhColumn
		{
			get
			{
				return KnChidinhChitiet.Schema.Columns[2];
			}
		}

		// Token: 0x17000F88 RID: 3976
		// (get) Token: 0x06002746 RID: 10054 RVA: 0x00097098 File Offset: 0x00095298
		public static TableSchema.TableColumn IdDichvuColumn
		{
			get
			{
				return KnChidinhChitiet.Schema.Columns[3];
			}
		}

		// Token: 0x17000F89 RID: 3977
		// (get) Token: 0x06002747 RID: 10055 RVA: 0x000970BC File Offset: 0x000952BC
		public static TableSchema.TableColumn IdChitietdichvuColumn
		{
			get
			{
				return KnChidinhChitiet.Schema.Columns[4];
			}
		}

		// Token: 0x17000F8A RID: 3978
		// (get) Token: 0x06002748 RID: 10056 RVA: 0x000970E0 File Offset: 0x000952E0
		public static TableSchema.TableColumn DonGiaColumn
		{
			get
			{
				return KnChidinhChitiet.Schema.Columns[5];
			}
		}

		// Token: 0x17000F8B RID: 3979
		// (get) Token: 0x06002749 RID: 10057 RVA: 0x00097104 File Offset: 0x00095304
		public static TableSchema.TableColumn PhuThuColumn
		{
			get
			{
				return KnChidinhChitiet.Schema.Columns[6];
			}
		}

		// Token: 0x17000F8C RID: 3980
		// (get) Token: 0x0600274A RID: 10058 RVA: 0x00097128 File Offset: 0x00095328
		public static TableSchema.TableColumn SoLuongColumn
		{
			get
			{
				return KnChidinhChitiet.Schema.Columns[7];
			}
		}

		// Token: 0x17000F8D RID: 3981
		// (get) Token: 0x0600274B RID: 10059 RVA: 0x0009714C File Offset: 0x0009534C
		public static TableSchema.TableColumn DonviColumn
		{
			get
			{
				return KnChidinhChitiet.Schema.Columns[8];
			}
		}

		// Token: 0x17000F8E RID: 3982
		// (get) Token: 0x0600274C RID: 10060 RVA: 0x00097170 File Offset: 0x00095370
		public static TableSchema.TableColumn PpKiemnghiemColumn
		{
			get
			{
				return KnChidinhChitiet.Schema.Columns[9];
			}
		}

		// Token: 0x17000F8F RID: 3983
		// (get) Token: 0x0600274D RID: 10061 RVA: 0x00097194 File Offset: 0x00095394
		public static TableSchema.TableColumn QcvnColumn
		{
			get
			{
				return KnChidinhChitiet.Schema.Columns[10];
			}
		}

		// Token: 0x17000F90 RID: 3984
		// (get) Token: 0x0600274E RID: 10062 RVA: 0x000971B8 File Offset: 0x000953B8
		public static TableSchema.TableColumn ThanhTienColumn
		{
			get
			{
				return KnChidinhChitiet.Schema.Columns[11];
			}
		}

		// Token: 0x17000F91 RID: 3985
		// (get) Token: 0x0600274F RID: 10063 RVA: 0x000971DC File Offset: 0x000953DC
		public static TableSchema.TableColumn NgayNhapmauColumn
		{
			get
			{
				return KnChidinhChitiet.Schema.Columns[12];
			}
		}

		// Token: 0x17000F92 RID: 3986
		// (get) Token: 0x06002750 RID: 10064 RVA: 0x00097200 File Offset: 0x00095400
		public static TableSchema.TableColumn KetquaColumn
		{
			get
			{
				return KnChidinhChitiet.Schema.Columns[13];
			}
		}

		// Token: 0x17000F93 RID: 3987
		// (get) Token: 0x06002751 RID: 10065 RVA: 0x00097224 File Offset: 0x00095424
		public static TableSchema.TableColumn NgaynhapKetquaColumn
		{
			get
			{
				return KnChidinhChitiet.Schema.Columns[14];
			}
		}

		// Token: 0x17000F94 RID: 3988
		// (get) Token: 0x06002752 RID: 10066 RVA: 0x00097248 File Offset: 0x00095448
		public static TableSchema.TableColumn NguoinhapKqColumn
		{
			get
			{
				return KnChidinhChitiet.Schema.Columns[15];
			}
		}

		// Token: 0x17000F95 RID: 3989
		// (get) Token: 0x06002753 RID: 10067 RVA: 0x0009726C File Offset: 0x0009546C
		public static TableSchema.TableColumn TrangthaiThanhtoanColumn
		{
			get
			{
				return KnChidinhChitiet.Schema.Columns[16];
			}
		}

		// Token: 0x17000F96 RID: 3990
		// (get) Token: 0x06002754 RID: 10068 RVA: 0x00097290 File Offset: 0x00095490
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return KnChidinhChitiet.Schema.Columns[17];
			}
		}

		// Token: 0x17000F97 RID: 3991
		// (get) Token: 0x06002755 RID: 10069 RVA: 0x000972B4 File Offset: 0x000954B4
		public static TableSchema.TableColumn ChitieuPhantichColumn
		{
			get
			{
				return KnChidinhChitiet.Schema.Columns[18];
			}
		}

		// Token: 0x17000F98 RID: 3992
		// (get) Token: 0x06002756 RID: 10070 RVA: 0x000972D8 File Offset: 0x000954D8
		public static TableSchema.TableColumn MahoaMauColumn
		{
			get
			{
				return KnChidinhChitiet.Schema.Columns[19];
			}
		}

		// Token: 0x17000F99 RID: 3993
		// (get) Token: 0x06002757 RID: 10071 RVA: 0x000972FC File Offset: 0x000954FC
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return KnChidinhChitiet.Schema.Columns[20];
			}
		}

		// Token: 0x17000F9A RID: 3994
		// (get) Token: 0x06002758 RID: 10072 RVA: 0x00097320 File Offset: 0x00095520
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return KnChidinhChitiet.Schema.Columns[21];
			}
		}

		// Token: 0x17000F9B RID: 3995
		// (get) Token: 0x06002759 RID: 10073 RVA: 0x00097344 File Offset: 0x00095544
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return KnChidinhChitiet.Schema.Columns[22];
			}
		}

		// Token: 0x17000F9C RID: 3996
		// (get) Token: 0x0600275A RID: 10074 RVA: 0x00097368 File Offset: 0x00095568
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return KnChidinhChitiet.Schema.Columns[23];
			}
		}

		// Token: 0x17000F9D RID: 3997
		// (get) Token: 0x0600275B RID: 10075 RVA: 0x0009738C File Offset: 0x0009558C
		public static TableSchema.TableColumn IpMaytaoColumn
		{
			get
			{
				return KnChidinhChitiet.Schema.Columns[24];
			}
		}

		// Token: 0x17000F9E RID: 3998
		// (get) Token: 0x0600275C RID: 10076 RVA: 0x000973B0 File Offset: 0x000955B0
		public static TableSchema.TableColumn IpMaysuaColumn
		{
			get
			{
				return KnChidinhChitiet.Schema.Columns[25];
			}
		}

		// Token: 0x0600275D RID: 10077 RVA: 0x000973D4 File Offset: 0x000955D4
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x0600275E RID: 10078 RVA: 0x000973EC File Offset: 0x000955EC
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x0600275F RID: 10079 RVA: 0x00097404 File Offset: 0x00095604
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06002760 RID: 10080 RVA: 0x0009740C File Offset: 0x0009560C
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002761 RID: 10081 RVA: 0x00097415 File Offset: 0x00095615
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002762 RID: 10082 RVA: 0x0009741E File Offset: 0x0009561E
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002763 RID: 10083 RVA: 0x00097428 File Offset: 0x00095628
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06002764 RID: 10084 RVA: 0x00097440 File Offset: 0x00095640
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06002765 RID: 10085 RVA: 0x00097458 File Offset: 0x00095658
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06002766 RID: 10086 RVA: 0x00097470 File Offset: 0x00095670
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06002767 RID: 10087 RVA: 0x00097488 File Offset: 0x00095688
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06002768 RID: 10088 RVA: 0x000974A0 File Offset: 0x000956A0
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06002769 RID: 10089 RVA: 0x000974B7 File Offset: 0x000956B7
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x0600276A RID: 10090 RVA: 0x000974BF File Offset: 0x000956BF
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x0600276B RID: 10091 RVA: 0x000974C7 File Offset: 0x000956C7
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x0600276C RID: 10092 RVA: 0x000974D0 File Offset: 0x000956D0
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x0600276D RID: 10093 RVA: 0x000974E8 File Offset: 0x000956E8
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x0600276E RID: 10094 RVA: 0x00097500 File Offset: 0x00095700
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x0600276F RID: 10095 RVA: 0x00097518 File Offset: 0x00095718
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06002770 RID: 10096 RVA: 0x0009752F File Offset: 0x0009572F
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06002771 RID: 10097 RVA: 0x0009753C File Offset: 0x0009573C
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06002772 RID: 10098 RVA: 0x00097554 File Offset: 0x00095754
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06002773 RID: 10099 RVA: 0x0009756C File Offset: 0x0009576C
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06002774 RID: 10100 RVA: 0x00097584 File Offset: 0x00095784
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06002775 RID: 10101 RVA: 0x0009759C File Offset: 0x0009579C
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06002776 RID: 10102 RVA: 0x000975B4 File Offset: 0x000957B4
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06002777 RID: 10103 RVA: 0x000975C0 File Offset: 0x000957C0
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06002778 RID: 10104 RVA: 0x000975D7 File Offset: 0x000957D7
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06002779 RID: 10105 RVA: 0x000975E0 File Offset: 0x000957E0
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x0600277A RID: 10106 RVA: 0x000975EC File Offset: 0x000957EC
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x0600277B RID: 10107 RVA: 0x00097603 File Offset: 0x00095803
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x0600277C RID: 10108 RVA: 0x0009760B File Offset: 0x0009580B
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x0600277D RID: 10109 RVA: 0x00097613 File Offset: 0x00095813
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x0600277E RID: 10110 RVA: 0x0009761C File Offset: 0x0009581C
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x0600277F RID: 10111 RVA: 0x00097633 File Offset: 0x00095833
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06002780 RID: 10112 RVA: 0x0009763C File Offset: 0x0009583C
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06002781 RID: 10113 RVA: 0x00097653 File Offset: 0x00095853
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06002782 RID: 10114 RVA: 0x0009765C File Offset: 0x0009585C
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06002783 RID: 10115 RVA: 0x00097674 File Offset: 0x00095874
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06002784 RID: 10116 RVA: 0x0009768C File Offset: 0x0009588C
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000120 RID: 288
		public struct Columns
		{
			// Token: 0x04000877 RID: 2167
			public static string IdChidinhChitiet = "id_chidinh_chitiet";

			// Token: 0x04000878 RID: 2168
			public static string IdChidinh = "id_chidinh";

			// Token: 0x04000879 RID: 2169
			public static string MaChidinh = "ma_chidinh";

			// Token: 0x0400087A RID: 2170
			public static string IdDichvu = "id_dichvu";

			// Token: 0x0400087B RID: 2171
			public static string IdChitietdichvu = "id_chitietdichvu";

			// Token: 0x0400087C RID: 2172
			public static string DonGia = "don_gia";

			// Token: 0x0400087D RID: 2173
			public static string PhuThu = "phu_thu";

			// Token: 0x0400087E RID: 2174
			public static string SoLuong = "so_luong";

			// Token: 0x0400087F RID: 2175
			public static string Donvi = "donvi";

			// Token: 0x04000880 RID: 2176
			public static string PpKiemnghiem = "pp_kiemnghiem";

			// Token: 0x04000881 RID: 2177
			public static string Qcvn = "qcvn";

			// Token: 0x04000882 RID: 2178
			public static string ThanhTien = "thanh_tien";

			// Token: 0x04000883 RID: 2179
			public static string NgayNhapmau = "ngay_nhapmau";

			// Token: 0x04000884 RID: 2180
			public static string Ketqua = "ketqua";

			// Token: 0x04000885 RID: 2181
			public static string NgaynhapKetqua = "ngaynhap_ketqua";

			// Token: 0x04000886 RID: 2182
			public static string NguoinhapKq = "nguoinhap_kq";

			// Token: 0x04000887 RID: 2183
			public static string TrangthaiThanhtoan = "trangthai_thanhtoan";

			// Token: 0x04000888 RID: 2184
			public static string TrangThai = "trang_thai";

			// Token: 0x04000889 RID: 2185
			public static string ChitieuPhantich = "chitieu_phantich";

			// Token: 0x0400088A RID: 2186
			public static string MahoaMau = "mahoa_mau";

			// Token: 0x0400088B RID: 2187
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x0400088C RID: 2188
			public static string NgayTao = "ngay_tao";

			// Token: 0x0400088D RID: 2189
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x0400088E RID: 2190
			public static string NgaySua = "ngay_sua";

			// Token: 0x0400088F RID: 2191
			public static string IpMaytao = "ip_maytao";

			// Token: 0x04000890 RID: 2192
			public static string IpMaysua = "ip_maysua";
		}
	}
}
