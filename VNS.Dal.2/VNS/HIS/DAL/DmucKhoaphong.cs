using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000053 RID: 83
	[Serializable]
	public class DmucKhoaphong : ActiveRecord<DmucKhoaphong>, IActiveRecord, IRecordBase
	{
		// Token: 0x06000830 RID: 2096 RVA: 0x0001C3D0 File Offset: 0x0001A5D0
		public DmucKhoaphong()
		{
			DmucKhoaphong.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06000831 RID: 2097 RVA: 0x0001C3EF File Offset: 0x0001A5EF
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06000832 RID: 2098 RVA: 0x0001C3FC File Offset: 0x0001A5FC
		public DmucKhoaphong(bool useDatabaseDefaults)
		{
			DmucKhoaphong.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06000833 RID: 2099 RVA: 0x0001C42E File Offset: 0x0001A62E
		public DmucKhoaphong(object keyID)
		{
			DmucKhoaphong.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06000834 RID: 2100 RVA: 0x0001C44E File Offset: 0x0001A64E
		public DmucKhoaphong(string columnName, object columnValue)
		{
			DmucKhoaphong.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06000835 RID: 2101 RVA: 0x0001C46F File Offset: 0x0001A66F
		protected static void SetSQLProps()
		{
			DmucKhoaphong.GetTableSchema();
		}

		// Token: 0x06000836 RID: 2102 RVA: 0x0001C478 File Offset: 0x0001A678
		public static Query CreateQuery()
		{
			return new Query(DmucKhoaphong.Schema);
		}

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x06000837 RID: 2103 RVA: 0x0001C494 File Offset: 0x0001A694
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<DmucKhoaphong>.BaseSchema == null)
				{
					DmucKhoaphong.SetSQLProps();
				}
				return RecordBase<DmucKhoaphong>.BaseSchema;
			}
		}

		// Token: 0x06000838 RID: 2104 RVA: 0x0001C4C0 File Offset: 0x0001A6C0
		private static void GetTableSchema()
		{
			if (!RecordBase<DmucKhoaphong>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("dmuc_khoaphong", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_khoaphong";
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
				tableColumn2.ColumnName = "ma_khoaphong";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 20;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = true;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "ten_khoaphong";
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
				tableColumn4.ColumnName = "ma_cha";
				tableColumn4.DataType = DbType.Int16;
				tableColumn4.MaxLength = 0;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = true;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "((0))";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "stt_hthi";
				tableColumn5.DataType = DbType.Int16;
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
				tableColumn6.ColumnName = "mota_them";
				tableColumn6.DataType = DbType.String;
				tableColumn6.MaxLength = 255;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = true;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "don_gia";
				tableColumn7.DataType = DbType.Currency;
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
				tableColumn8.ColumnName = "tam_ung";
				tableColumn8.DataType = DbType.Currency;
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
				tableColumn9.ColumnName = "noitru_ngoaitru";
				tableColumn9.DataType = DbType.String;
				tableColumn9.MaxLength = 50;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "la_khoacapcuu";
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
				tableColumn11.ColumnName = "kieu_khoaphong";
				tableColumn11.DataType = DbType.String;
				tableColumn11.MaxLength = 50;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "phong_chucnang";
				tableColumn12.DataType = DbType.Byte;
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
				tableColumn13.ColumnName = "ma_donvitinh";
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
				tableColumn14.ColumnName = "nguoi_tao";
				tableColumn14.DataType = DbType.String;
				tableColumn14.MaxLength = 50;
				tableColumn14.AutoIncrement = false;
				tableColumn14.IsNullable = true;
				tableColumn14.IsPrimaryKey = false;
				tableColumn14.IsForeignKey = false;
				tableColumn14.IsReadOnly = false;
				tableColumn14.DefaultSetting = "";
				tableColumn14.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn14);
				TableSchema.TableColumn tableColumn15 = new TableSchema.TableColumn(table);
				tableColumn15.ColumnName = "ngay_tao";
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
				tableColumn16.ColumnName = "nguoi_sua";
				tableColumn16.DataType = DbType.String;
				tableColumn16.MaxLength = 50;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = true;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				tableColumn16.DefaultSetting = "";
				tableColumn16.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "ngay_sua";
				tableColumn17.DataType = DbType.DateTime;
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
				tableColumn18.ColumnName = "chi_dan";
				tableColumn18.DataType = DbType.String;
				tableColumn18.MaxLength = 255;
				tableColumn18.AutoIncrement = false;
				tableColumn18.IsNullable = true;
				tableColumn18.IsPrimaryKey = false;
				tableColumn18.IsForeignKey = false;
				tableColumn18.IsReadOnly = false;
				tableColumn18.DefaultSetting = "";
				tableColumn18.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn18);
				TableSchema.TableColumn tableColumn19 = new TableSchema.TableColumn(table);
				tableColumn19.ColumnName = "ma_phong_stt";
				tableColumn19.DataType = DbType.String;
				tableColumn19.MaxLength = 50;
				tableColumn19.AutoIncrement = false;
				tableColumn19.IsNullable = true;
				tableColumn19.IsPrimaryKey = false;
				tableColumn19.IsForeignKey = false;
				tableColumn19.IsReadOnly = false;
				tableColumn19.DefaultSetting = "";
				tableColumn19.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn19);
				RecordBase<DmucKhoaphong>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("dmuc_khoaphong", table);
			}
		}

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x06000839 RID: 2105 RVA: 0x0001CE5C File Offset: 0x0001B05C
		// (set) Token: 0x0600083A RID: 2106 RVA: 0x0001CE79 File Offset: 0x0001B079
		[XmlAttribute("IdKhoaphong")]
		[Bindable(true)]
		public short IdKhoaphong
		{
			get
			{
				return base.GetColumnValue<short>(DmucKhoaphong.Columns.IdKhoaphong);
			}
			set
			{
				base.SetColumnValue(DmucKhoaphong.Columns.IdKhoaphong, value);
			}
		}

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x0600083B RID: 2107 RVA: 0x0001CE90 File Offset: 0x0001B090
		// (set) Token: 0x0600083C RID: 2108 RVA: 0x0001CEAD File Offset: 0x0001B0AD
		[Bindable(true)]
		[XmlAttribute("MaKhoaphong")]
		public string MaKhoaphong
		{
			get
			{
				return base.GetColumnValue<string>(DmucKhoaphong.Columns.MaKhoaphong);
			}
			set
			{
				base.SetColumnValue(DmucKhoaphong.Columns.MaKhoaphong, value);
			}
		}

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x0600083D RID: 2109 RVA: 0x0001CEC0 File Offset: 0x0001B0C0
		// (set) Token: 0x0600083E RID: 2110 RVA: 0x0001CEDD File Offset: 0x0001B0DD
		[Bindable(true)]
		[XmlAttribute("TenKhoaphong")]
		public string TenKhoaphong
		{
			get
			{
				return base.GetColumnValue<string>(DmucKhoaphong.Columns.TenKhoaphong);
			}
			set
			{
				base.SetColumnValue(DmucKhoaphong.Columns.TenKhoaphong, value);
			}
		}

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x0600083F RID: 2111 RVA: 0x0001CEF0 File Offset: 0x0001B0F0
		// (set) Token: 0x06000840 RID: 2112 RVA: 0x0001CF0D File Offset: 0x0001B10D
		[Bindable(true)]
		[XmlAttribute("MaCha")]
		public short? MaCha
		{
			get
			{
				return base.GetColumnValue<short?>(DmucKhoaphong.Columns.MaCha);
			}
			set
			{
				base.SetColumnValue(DmucKhoaphong.Columns.MaCha, value);
			}
		}

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x06000841 RID: 2113 RVA: 0x0001CF24 File Offset: 0x0001B124
		// (set) Token: 0x06000842 RID: 2114 RVA: 0x0001CF41 File Offset: 0x0001B141
		[Bindable(true)]
		[XmlAttribute("SttHthi")]
		public short SttHthi
		{
			get
			{
				return base.GetColumnValue<short>(DmucKhoaphong.Columns.SttHthi);
			}
			set
			{
				base.SetColumnValue(DmucKhoaphong.Columns.SttHthi, value);
			}
		}

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x06000843 RID: 2115 RVA: 0x0001CF58 File Offset: 0x0001B158
		// (set) Token: 0x06000844 RID: 2116 RVA: 0x0001CF75 File Offset: 0x0001B175
		[Bindable(true)]
		[XmlAttribute("MotaThem")]
		public string MotaThem
		{
			get
			{
				return base.GetColumnValue<string>(DmucKhoaphong.Columns.MotaThem);
			}
			set
			{
				base.SetColumnValue(DmucKhoaphong.Columns.MotaThem, value);
			}
		}

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x06000845 RID: 2117 RVA: 0x0001CF88 File Offset: 0x0001B188
		// (set) Token: 0x06000846 RID: 2118 RVA: 0x0001CFA5 File Offset: 0x0001B1A5
		[Bindable(true)]
		[XmlAttribute("DonGia")]
		public decimal? DonGia
		{
			get
			{
				return base.GetColumnValue<decimal?>(DmucKhoaphong.Columns.DonGia);
			}
			set
			{
				base.SetColumnValue(DmucKhoaphong.Columns.DonGia, value);
			}
		}

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x06000847 RID: 2119 RVA: 0x0001CFBC File Offset: 0x0001B1BC
		// (set) Token: 0x06000848 RID: 2120 RVA: 0x0001CFD9 File Offset: 0x0001B1D9
		[XmlAttribute("TamUng")]
		[Bindable(true)]
		public decimal? TamUng
		{
			get
			{
				return base.GetColumnValue<decimal?>(DmucKhoaphong.Columns.TamUng);
			}
			set
			{
				base.SetColumnValue(DmucKhoaphong.Columns.TamUng, value);
			}
		}

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x06000849 RID: 2121 RVA: 0x0001CFF0 File Offset: 0x0001B1F0
		// (set) Token: 0x0600084A RID: 2122 RVA: 0x0001D00D File Offset: 0x0001B20D
		[XmlAttribute("NoitruNgoaitru")]
		[Bindable(true)]
		public string NoitruNgoaitru
		{
			get
			{
				return base.GetColumnValue<string>(DmucKhoaphong.Columns.NoitruNgoaitru);
			}
			set
			{
				base.SetColumnValue(DmucKhoaphong.Columns.NoitruNgoaitru, value);
			}
		}

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x0600084B RID: 2123 RVA: 0x0001D020 File Offset: 0x0001B220
		// (set) Token: 0x0600084C RID: 2124 RVA: 0x0001D03D File Offset: 0x0001B23D
		[XmlAttribute("LaKhoacapcuu")]
		[Bindable(true)]
		public byte? LaKhoacapcuu
		{
			get
			{
				return base.GetColumnValue<byte?>(DmucKhoaphong.Columns.LaKhoacapcuu);
			}
			set
			{
				base.SetColumnValue(DmucKhoaphong.Columns.LaKhoacapcuu, value);
			}
		}

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x0600084D RID: 2125 RVA: 0x0001D054 File Offset: 0x0001B254
		// (set) Token: 0x0600084E RID: 2126 RVA: 0x0001D071 File Offset: 0x0001B271
		[Bindable(true)]
		[XmlAttribute("KieuKhoaphong")]
		public string KieuKhoaphong
		{
			get
			{
				return base.GetColumnValue<string>(DmucKhoaphong.Columns.KieuKhoaphong);
			}
			set
			{
				base.SetColumnValue(DmucKhoaphong.Columns.KieuKhoaphong, value);
			}
		}

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x0600084F RID: 2127 RVA: 0x0001D084 File Offset: 0x0001B284
		// (set) Token: 0x06000850 RID: 2128 RVA: 0x0001D0A1 File Offset: 0x0001B2A1
		[Bindable(true)]
		[XmlAttribute("PhongChucnang")]
		public byte? PhongChucnang
		{
			get
			{
				return base.GetColumnValue<byte?>(DmucKhoaphong.Columns.PhongChucnang);
			}
			set
			{
				base.SetColumnValue(DmucKhoaphong.Columns.PhongChucnang, value);
			}
		}

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x06000851 RID: 2129 RVA: 0x0001D0B8 File Offset: 0x0001B2B8
		// (set) Token: 0x06000852 RID: 2130 RVA: 0x0001D0D5 File Offset: 0x0001B2D5
		[XmlAttribute("MaDonvitinh")]
		[Bindable(true)]
		public string MaDonvitinh
		{
			get
			{
				return base.GetColumnValue<string>(DmucKhoaphong.Columns.MaDonvitinh);
			}
			set
			{
				base.SetColumnValue(DmucKhoaphong.Columns.MaDonvitinh, value);
			}
		}

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x06000853 RID: 2131 RVA: 0x0001D0E8 File Offset: 0x0001B2E8
		// (set) Token: 0x06000854 RID: 2132 RVA: 0x0001D105 File Offset: 0x0001B305
		[Bindable(true)]
		[XmlAttribute("NguoiTao")]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(DmucKhoaphong.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(DmucKhoaphong.Columns.NguoiTao, value);
			}
		}

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x06000855 RID: 2133 RVA: 0x0001D118 File Offset: 0x0001B318
		// (set) Token: 0x06000856 RID: 2134 RVA: 0x0001D135 File Offset: 0x0001B335
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
		public DateTime? NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(DmucKhoaphong.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(DmucKhoaphong.Columns.NgayTao, value);
			}
		}

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x06000857 RID: 2135 RVA: 0x0001D14C File Offset: 0x0001B34C
		// (set) Token: 0x06000858 RID: 2136 RVA: 0x0001D169 File Offset: 0x0001B369
		[Bindable(true)]
		[XmlAttribute("NguoiSua")]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(DmucKhoaphong.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(DmucKhoaphong.Columns.NguoiSua, value);
			}
		}

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x06000859 RID: 2137 RVA: 0x0001D17C File Offset: 0x0001B37C
		// (set) Token: 0x0600085A RID: 2138 RVA: 0x0001D199 File Offset: 0x0001B399
		[Bindable(true)]
		[XmlAttribute("NgaySua")]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(DmucKhoaphong.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(DmucKhoaphong.Columns.NgaySua, value);
			}
		}

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x0600085B RID: 2139 RVA: 0x0001D1B0 File Offset: 0x0001B3B0
		// (set) Token: 0x0600085C RID: 2140 RVA: 0x0001D1CD File Offset: 0x0001B3CD
		[XmlAttribute("ChiDan")]
		[Bindable(true)]
		public string ChiDan
		{
			get
			{
				return base.GetColumnValue<string>(DmucKhoaphong.Columns.ChiDan);
			}
			set
			{
				base.SetColumnValue(DmucKhoaphong.Columns.ChiDan, value);
			}
		}

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x0600085D RID: 2141 RVA: 0x0001D1E0 File Offset: 0x0001B3E0
		// (set) Token: 0x0600085E RID: 2142 RVA: 0x0001D1FD File Offset: 0x0001B3FD
		[XmlAttribute("MaPhongStt")]
		[Bindable(true)]
		public string MaPhongStt
		{
			get
			{
				return base.GetColumnValue<string>(DmucKhoaphong.Columns.MaPhongStt);
			}
			set
			{
				base.SetColumnValue(DmucKhoaphong.Columns.MaPhongStt, value);
			}
		}

		// Token: 0x0600085F RID: 2143 RVA: 0x0001D210 File Offset: 0x0001B410
		public static void Insert(string varMaKhoaphong, string varTenKhoaphong, short? varMaCha, short varSttHthi, string varMotaThem, decimal? varDonGia, decimal? varTamUng, string varNoitruNgoaitru, byte? varLaKhoacapcuu, string varKieuKhoaphong, byte? varPhongChucnang, string varMaDonvitinh, string varNguoiTao, DateTime? varNgayTao, string varNguoiSua, DateTime? varNgaySua, string varChiDan, string varMaPhongStt)
		{
			DmucKhoaphong dmucKhoaphong = new DmucKhoaphong();
			dmucKhoaphong.MaKhoaphong = varMaKhoaphong;
			dmucKhoaphong.TenKhoaphong = varTenKhoaphong;
			dmucKhoaphong.MaCha = varMaCha;
			dmucKhoaphong.SttHthi = varSttHthi;
			dmucKhoaphong.MotaThem = varMotaThem;
			dmucKhoaphong.DonGia = varDonGia;
			dmucKhoaphong.TamUng = varTamUng;
			dmucKhoaphong.NoitruNgoaitru = varNoitruNgoaitru;
			dmucKhoaphong.LaKhoacapcuu = varLaKhoacapcuu;
			dmucKhoaphong.KieuKhoaphong = varKieuKhoaphong;
			dmucKhoaphong.PhongChucnang = varPhongChucnang;
			dmucKhoaphong.MaDonvitinh = varMaDonvitinh;
			dmucKhoaphong.NguoiTao = varNguoiTao;
			dmucKhoaphong.NgayTao = varNgayTao;
			dmucKhoaphong.NguoiSua = varNguoiSua;
			dmucKhoaphong.NgaySua = varNgaySua;
			dmucKhoaphong.ChiDan = varChiDan;
			dmucKhoaphong.MaPhongStt = varMaPhongStt;
			if (HttpContext.Current != null)
			{
				dmucKhoaphong.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucKhoaphong.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06000860 RID: 2144 RVA: 0x0001D304 File Offset: 0x0001B504
		public static void Update(short varIdKhoaphong, string varMaKhoaphong, string varTenKhoaphong, short? varMaCha, short varSttHthi, string varMotaThem, decimal? varDonGia, decimal? varTamUng, string varNoitruNgoaitru, byte? varLaKhoacapcuu, string varKieuKhoaphong, byte? varPhongChucnang, string varMaDonvitinh, string varNguoiTao, DateTime? varNgayTao, string varNguoiSua, DateTime? varNgaySua, string varChiDan, string varMaPhongStt)
		{
			DmucKhoaphong dmucKhoaphong = new DmucKhoaphong();
			dmucKhoaphong.IdKhoaphong = varIdKhoaphong;
			dmucKhoaphong.MaKhoaphong = varMaKhoaphong;
			dmucKhoaphong.TenKhoaphong = varTenKhoaphong;
			dmucKhoaphong.MaCha = varMaCha;
			dmucKhoaphong.SttHthi = varSttHthi;
			dmucKhoaphong.MotaThem = varMotaThem;
			dmucKhoaphong.DonGia = varDonGia;
			dmucKhoaphong.TamUng = varTamUng;
			dmucKhoaphong.NoitruNgoaitru = varNoitruNgoaitru;
			dmucKhoaphong.LaKhoacapcuu = varLaKhoacapcuu;
			dmucKhoaphong.KieuKhoaphong = varKieuKhoaphong;
			dmucKhoaphong.PhongChucnang = varPhongChucnang;
			dmucKhoaphong.MaDonvitinh = varMaDonvitinh;
			dmucKhoaphong.NguoiTao = varNguoiTao;
			dmucKhoaphong.NgayTao = varNgayTao;
			dmucKhoaphong.NguoiSua = varNguoiSua;
			dmucKhoaphong.NgaySua = varNgaySua;
			dmucKhoaphong.ChiDan = varChiDan;
			dmucKhoaphong.MaPhongStt = varMaPhongStt;
			dmucKhoaphong.IsNew = false;
			if (HttpContext.Current != null)
			{
				dmucKhoaphong.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucKhoaphong.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x170002EF RID: 751
		// (get) Token: 0x06000861 RID: 2145 RVA: 0x0001D408 File Offset: 0x0001B608
		public static TableSchema.TableColumn IdKhoaphongColumn
		{
			get
			{
				return DmucKhoaphong.Schema.Columns[0];
			}
		}

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x06000862 RID: 2146 RVA: 0x0001D42C File Offset: 0x0001B62C
		public static TableSchema.TableColumn MaKhoaphongColumn
		{
			get
			{
				return DmucKhoaphong.Schema.Columns[1];
			}
		}

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x06000863 RID: 2147 RVA: 0x0001D450 File Offset: 0x0001B650
		public static TableSchema.TableColumn TenKhoaphongColumn
		{
			get
			{
				return DmucKhoaphong.Schema.Columns[2];
			}
		}

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x06000864 RID: 2148 RVA: 0x0001D474 File Offset: 0x0001B674
		public static TableSchema.TableColumn MaChaColumn
		{
			get
			{
				return DmucKhoaphong.Schema.Columns[3];
			}
		}

		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x06000865 RID: 2149 RVA: 0x0001D498 File Offset: 0x0001B698
		public static TableSchema.TableColumn SttHthiColumn
		{
			get
			{
				return DmucKhoaphong.Schema.Columns[4];
			}
		}

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x06000866 RID: 2150 RVA: 0x0001D4BC File Offset: 0x0001B6BC
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return DmucKhoaphong.Schema.Columns[5];
			}
		}

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x06000867 RID: 2151 RVA: 0x0001D4E0 File Offset: 0x0001B6E0
		public static TableSchema.TableColumn DonGiaColumn
		{
			get
			{
				return DmucKhoaphong.Schema.Columns[6];
			}
		}

		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x06000868 RID: 2152 RVA: 0x0001D504 File Offset: 0x0001B704
		public static TableSchema.TableColumn TamUngColumn
		{
			get
			{
				return DmucKhoaphong.Schema.Columns[7];
			}
		}

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x06000869 RID: 2153 RVA: 0x0001D528 File Offset: 0x0001B728
		public static TableSchema.TableColumn NoitruNgoaitruColumn
		{
			get
			{
				return DmucKhoaphong.Schema.Columns[8];
			}
		}

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x0600086A RID: 2154 RVA: 0x0001D54C File Offset: 0x0001B74C
		public static TableSchema.TableColumn LaKhoacapcuuColumn
		{
			get
			{
				return DmucKhoaphong.Schema.Columns[9];
			}
		}

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x0600086B RID: 2155 RVA: 0x0001D570 File Offset: 0x0001B770
		public static TableSchema.TableColumn KieuKhoaphongColumn
		{
			get
			{
				return DmucKhoaphong.Schema.Columns[10];
			}
		}

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x0600086C RID: 2156 RVA: 0x0001D594 File Offset: 0x0001B794
		public static TableSchema.TableColumn PhongChucnangColumn
		{
			get
			{
				return DmucKhoaphong.Schema.Columns[11];
			}
		}

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x0600086D RID: 2157 RVA: 0x0001D5B8 File Offset: 0x0001B7B8
		public static TableSchema.TableColumn MaDonvitinhColumn
		{
			get
			{
				return DmucKhoaphong.Schema.Columns[12];
			}
		}

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x0600086E RID: 2158 RVA: 0x0001D5DC File Offset: 0x0001B7DC
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return DmucKhoaphong.Schema.Columns[13];
			}
		}

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x0600086F RID: 2159 RVA: 0x0001D600 File Offset: 0x0001B800
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return DmucKhoaphong.Schema.Columns[14];
			}
		}

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x06000870 RID: 2160 RVA: 0x0001D624 File Offset: 0x0001B824
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return DmucKhoaphong.Schema.Columns[15];
			}
		}

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x06000871 RID: 2161 RVA: 0x0001D648 File Offset: 0x0001B848
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return DmucKhoaphong.Schema.Columns[16];
			}
		}

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x06000872 RID: 2162 RVA: 0x0001D66C File Offset: 0x0001B86C
		public static TableSchema.TableColumn ChiDanColumn
		{
			get
			{
				return DmucKhoaphong.Schema.Columns[17];
			}
		}

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x06000873 RID: 2163 RVA: 0x0001D690 File Offset: 0x0001B890
		public static TableSchema.TableColumn MaPhongSttColumn
		{
			get
			{
				return DmucKhoaphong.Schema.Columns[18];
			}
		}

		// Token: 0x06000874 RID: 2164 RVA: 0x0001D6B4 File Offset: 0x0001B8B4
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06000875 RID: 2165 RVA: 0x0001D6CC File Offset: 0x0001B8CC
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06000876 RID: 2166 RVA: 0x0001D6E4 File Offset: 0x0001B8E4
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06000877 RID: 2167 RVA: 0x0001D6EC File Offset: 0x0001B8EC
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000878 RID: 2168 RVA: 0x0001D6F5 File Offset: 0x0001B8F5
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000879 RID: 2169 RVA: 0x0001D6FE File Offset: 0x0001B8FE
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600087A RID: 2170 RVA: 0x0001D708 File Offset: 0x0001B908
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x0600087B RID: 2171 RVA: 0x0001D720 File Offset: 0x0001B920
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x0600087C RID: 2172 RVA: 0x0001D738 File Offset: 0x0001B938
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x0600087D RID: 2173 RVA: 0x0001D750 File Offset: 0x0001B950
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x0600087E RID: 2174 RVA: 0x0001D768 File Offset: 0x0001B968
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x0600087F RID: 2175 RVA: 0x0001D780 File Offset: 0x0001B980
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06000880 RID: 2176 RVA: 0x0001D797 File Offset: 0x0001B997
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06000881 RID: 2177 RVA: 0x0001D79F File Offset: 0x0001B99F
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06000882 RID: 2178 RVA: 0x0001D7A7 File Offset: 0x0001B9A7
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06000883 RID: 2179 RVA: 0x0001D7B0 File Offset: 0x0001B9B0
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06000884 RID: 2180 RVA: 0x0001D7C8 File Offset: 0x0001B9C8
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06000885 RID: 2181 RVA: 0x0001D7E0 File Offset: 0x0001B9E0
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06000886 RID: 2182 RVA: 0x0001D7F8 File Offset: 0x0001B9F8
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06000887 RID: 2183 RVA: 0x0001D80F File Offset: 0x0001BA0F
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06000888 RID: 2184 RVA: 0x0001D81C File Offset: 0x0001BA1C
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06000889 RID: 2185 RVA: 0x0001D834 File Offset: 0x0001BA34
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x0600088A RID: 2186 RVA: 0x0001D84C File Offset: 0x0001BA4C
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x0600088B RID: 2187 RVA: 0x0001D864 File Offset: 0x0001BA64
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x0600088C RID: 2188 RVA: 0x0001D87C File Offset: 0x0001BA7C
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x0600088D RID: 2189 RVA: 0x0001D894 File Offset: 0x0001BA94
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x0600088E RID: 2190 RVA: 0x0001D8A0 File Offset: 0x0001BAA0
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x0600088F RID: 2191 RVA: 0x0001D8B7 File Offset: 0x0001BAB7
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06000890 RID: 2192 RVA: 0x0001D8C0 File Offset: 0x0001BAC0
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06000891 RID: 2193 RVA: 0x0001D8CC File Offset: 0x0001BACC
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06000892 RID: 2194 RVA: 0x0001D8E3 File Offset: 0x0001BAE3
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06000893 RID: 2195 RVA: 0x0001D8EB File Offset: 0x0001BAEB
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06000894 RID: 2196 RVA: 0x0001D8F3 File Offset: 0x0001BAF3
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06000895 RID: 2197 RVA: 0x0001D8FC File Offset: 0x0001BAFC
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06000896 RID: 2198 RVA: 0x0001D913 File Offset: 0x0001BB13
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06000897 RID: 2199 RVA: 0x0001D91C File Offset: 0x0001BB1C
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06000898 RID: 2200 RVA: 0x0001D933 File Offset: 0x0001BB33
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06000899 RID: 2201 RVA: 0x0001D93C File Offset: 0x0001BB3C
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x0600089A RID: 2202 RVA: 0x0001D954 File Offset: 0x0001BB54
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x0600089B RID: 2203 RVA: 0x0001D96C File Offset: 0x0001BB6C
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000054 RID: 84
		public struct Columns
		{
			// Token: 0x040001FD RID: 509
			public static string IdKhoaphong = "id_khoaphong";

			// Token: 0x040001FE RID: 510
			public static string MaKhoaphong = "ma_khoaphong";

			// Token: 0x040001FF RID: 511
			public static string TenKhoaphong = "ten_khoaphong";

			// Token: 0x04000200 RID: 512
			public static string MaCha = "ma_cha";

			// Token: 0x04000201 RID: 513
			public static string SttHthi = "stt_hthi";

			// Token: 0x04000202 RID: 514
			public static string MotaThem = "mota_them";

			// Token: 0x04000203 RID: 515
			public static string DonGia = "don_gia";

			// Token: 0x04000204 RID: 516
			public static string TamUng = "tam_ung";

			// Token: 0x04000205 RID: 517
			public static string NoitruNgoaitru = "noitru_ngoaitru";

			// Token: 0x04000206 RID: 518
			public static string LaKhoacapcuu = "la_khoacapcuu";

			// Token: 0x04000207 RID: 519
			public static string KieuKhoaphong = "kieu_khoaphong";

			// Token: 0x04000208 RID: 520
			public static string PhongChucnang = "phong_chucnang";

			// Token: 0x04000209 RID: 521
			public static string MaDonvitinh = "ma_donvitinh";

			// Token: 0x0400020A RID: 522
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x0400020B RID: 523
			public static string NgayTao = "ngay_tao";

			// Token: 0x0400020C RID: 524
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x0400020D RID: 525
			public static string NgaySua = "ngay_sua";

			// Token: 0x0400020E RID: 526
			public static string ChiDan = "chi_dan";

			// Token: 0x0400020F RID: 527
			public static string MaPhongStt = "ma_phong_stt";
		}
	}
}
