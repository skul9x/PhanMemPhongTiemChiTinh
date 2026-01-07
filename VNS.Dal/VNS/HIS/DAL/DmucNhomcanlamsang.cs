using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000057 RID: 87
	[Serializable]
	public class DmucNhomcanlamsang : ActiveRecord<DmucNhomcanlamsang>, IActiveRecord, IRecordBase
	{
		// Token: 0x0600084B RID: 2123 RVA: 0x0001C7FC File Offset: 0x0001A9FC
		public DmucNhomcanlamsang()
		{
			DmucNhomcanlamsang.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x0600084C RID: 2124 RVA: 0x0001C81B File Offset: 0x0001AA1B
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x0600084D RID: 2125 RVA: 0x0001C828 File Offset: 0x0001AA28
		public DmucNhomcanlamsang(bool useDatabaseDefaults)
		{
			DmucNhomcanlamsang.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x0600084E RID: 2126 RVA: 0x0001C85A File Offset: 0x0001AA5A
		public DmucNhomcanlamsang(object keyID)
		{
			DmucNhomcanlamsang.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x0600084F RID: 2127 RVA: 0x0001C87A File Offset: 0x0001AA7A
		public DmucNhomcanlamsang(string columnName, object columnValue)
		{
			DmucNhomcanlamsang.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06000850 RID: 2128 RVA: 0x0001C89B File Offset: 0x0001AA9B
		protected static void SetSQLProps()
		{
			DmucNhomcanlamsang.GetTableSchema();
		}

		// Token: 0x06000851 RID: 2129 RVA: 0x0001C8A4 File Offset: 0x0001AAA4
		public static Query CreateQuery()
		{
			return new Query(DmucNhomcanlamsang.Schema);
		}

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x06000852 RID: 2130 RVA: 0x0001C8C0 File Offset: 0x0001AAC0
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<DmucNhomcanlamsang>.BaseSchema == null)
				{
					DmucNhomcanlamsang.SetSQLProps();
				}
				return RecordBase<DmucNhomcanlamsang>.BaseSchema;
			}
		}

		// Token: 0x06000853 RID: 2131 RVA: 0x0001C8EC File Offset: 0x0001AAEC
		private static void GetTableSchema()
		{
			if (!RecordBase<DmucNhomcanlamsang>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("dmuc_nhomcanlamsang", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "Id";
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
				tableColumn2.ColumnName = "ma_nhom";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 10;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = true;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "ten_nhom";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 150;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "mota_them";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 200;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = true;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "nguoi_tao";
				tableColumn5.DataType = DbType.String;
				tableColumn5.MaxLength = 30;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = false;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "ngay_tao";
				tableColumn6.DataType = DbType.DateTime;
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
				tableColumn7.ColumnName = "nguoi_sua";
				tableColumn7.DataType = DbType.String;
				tableColumn7.MaxLength = 30;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "ngay_sua";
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
				tableColumn9.ColumnName = "ma_loainhom";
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
				tableColumn10.ColumnName = "loai_nhom";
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
				RecordBase<DmucNhomcanlamsang>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("dmuc_nhomcanlamsang", table);
			}
		}

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x06000854 RID: 2132 RVA: 0x0001CE24 File Offset: 0x0001B024
		// (set) Token: 0x06000855 RID: 2133 RVA: 0x0001CE41 File Offset: 0x0001B041
		[Bindable(true)]
		[XmlAttribute("Id")]
		public short Id
		{
			get
			{
				return base.GetColumnValue<short>(DmucNhomcanlamsang.Columns.Id);
			}
			set
			{
				base.SetColumnValue(DmucNhomcanlamsang.Columns.Id, value);
			}
		}

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x06000856 RID: 2134 RVA: 0x0001CE58 File Offset: 0x0001B058
		// (set) Token: 0x06000857 RID: 2135 RVA: 0x0001CE75 File Offset: 0x0001B075
		[Bindable(true)]
		[XmlAttribute("MaNhom")]
		public string MaNhom
		{
			get
			{
				return base.GetColumnValue<string>(DmucNhomcanlamsang.Columns.MaNhom);
			}
			set
			{
				base.SetColumnValue(DmucNhomcanlamsang.Columns.MaNhom, value);
			}
		}

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x06000858 RID: 2136 RVA: 0x0001CE88 File Offset: 0x0001B088
		// (set) Token: 0x06000859 RID: 2137 RVA: 0x0001CEA5 File Offset: 0x0001B0A5
		[Bindable(true)]
		[XmlAttribute("TenNhom")]
		public string TenNhom
		{
			get
			{
				return base.GetColumnValue<string>(DmucNhomcanlamsang.Columns.TenNhom);
			}
			set
			{
				base.SetColumnValue(DmucNhomcanlamsang.Columns.TenNhom, value);
			}
		}

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x0600085A RID: 2138 RVA: 0x0001CEB8 File Offset: 0x0001B0B8
		// (set) Token: 0x0600085B RID: 2139 RVA: 0x0001CED5 File Offset: 0x0001B0D5
		[Bindable(true)]
		[XmlAttribute("MotaThem")]
		public string MotaThem
		{
			get
			{
				return base.GetColumnValue<string>(DmucNhomcanlamsang.Columns.MotaThem);
			}
			set
			{
				base.SetColumnValue(DmucNhomcanlamsang.Columns.MotaThem, value);
			}
		}

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x0600085C RID: 2140 RVA: 0x0001CEE8 File Offset: 0x0001B0E8
		// (set) Token: 0x0600085D RID: 2141 RVA: 0x0001CF05 File Offset: 0x0001B105
		[Bindable(true)]
		[XmlAttribute("NguoiTao")]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(DmucNhomcanlamsang.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(DmucNhomcanlamsang.Columns.NguoiTao, value);
			}
		}

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x0600085E RID: 2142 RVA: 0x0001CF18 File Offset: 0x0001B118
		// (set) Token: 0x0600085F RID: 2143 RVA: 0x0001CF35 File Offset: 0x0001B135
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
		public DateTime NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime>(DmucNhomcanlamsang.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(DmucNhomcanlamsang.Columns.NgayTao, value);
			}
		}

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x06000860 RID: 2144 RVA: 0x0001CF4C File Offset: 0x0001B14C
		// (set) Token: 0x06000861 RID: 2145 RVA: 0x0001CF69 File Offset: 0x0001B169
		[XmlAttribute("NguoiSua")]
		[Bindable(true)]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(DmucNhomcanlamsang.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(DmucNhomcanlamsang.Columns.NguoiSua, value);
			}
		}

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x06000862 RID: 2146 RVA: 0x0001CF7C File Offset: 0x0001B17C
		// (set) Token: 0x06000863 RID: 2147 RVA: 0x0001CF99 File Offset: 0x0001B199
		[XmlAttribute("NgaySua")]
		[Bindable(true)]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(DmucNhomcanlamsang.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(DmucNhomcanlamsang.Columns.NgaySua, value);
			}
		}

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x06000864 RID: 2148 RVA: 0x0001CFB0 File Offset: 0x0001B1B0
		// (set) Token: 0x06000865 RID: 2149 RVA: 0x0001CFCD File Offset: 0x0001B1CD
		[XmlAttribute("MaLoainhom")]
		[Bindable(true)]
		public string MaLoainhom
		{
			get
			{
				return base.GetColumnValue<string>(DmucNhomcanlamsang.Columns.MaLoainhom);
			}
			set
			{
				base.SetColumnValue(DmucNhomcanlamsang.Columns.MaLoainhom, value);
			}
		}

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x06000866 RID: 2150 RVA: 0x0001CFE0 File Offset: 0x0001B1E0
		// (set) Token: 0x06000867 RID: 2151 RVA: 0x0001CFFD File Offset: 0x0001B1FD
		[XmlAttribute("LoaiNhom")]
		[Bindable(true)]
		public byte? LoaiNhom
		{
			get
			{
				return base.GetColumnValue<byte?>(DmucNhomcanlamsang.Columns.LoaiNhom);
			}
			set
			{
				base.SetColumnValue(DmucNhomcanlamsang.Columns.LoaiNhom, value);
			}
		}

		// Token: 0x06000868 RID: 2152 RVA: 0x0001D014 File Offset: 0x0001B214
		public static void Insert(string varMaNhom, string varTenNhom, string varMotaThem, string varNguoiTao, DateTime varNgayTao, string varNguoiSua, DateTime? varNgaySua, string varMaLoainhom, byte? varLoaiNhom)
		{
			DmucNhomcanlamsang dmucNhomcanlamsang = new DmucNhomcanlamsang();
			dmucNhomcanlamsang.MaNhom = varMaNhom;
			dmucNhomcanlamsang.TenNhom = varTenNhom;
			dmucNhomcanlamsang.MotaThem = varMotaThem;
			dmucNhomcanlamsang.NguoiTao = varNguoiTao;
			dmucNhomcanlamsang.NgayTao = varNgayTao;
			dmucNhomcanlamsang.NguoiSua = varNguoiSua;
			dmucNhomcanlamsang.NgaySua = varNgaySua;
			dmucNhomcanlamsang.MaLoainhom = varMaLoainhom;
			dmucNhomcanlamsang.LoaiNhom = varLoaiNhom;
			if (HttpContext.Current != null)
			{
				dmucNhomcanlamsang.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucNhomcanlamsang.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06000869 RID: 2153 RVA: 0x0001D0B4 File Offset: 0x0001B2B4
		public static void Update(short varId, string varMaNhom, string varTenNhom, string varMotaThem, string varNguoiTao, DateTime varNgayTao, string varNguoiSua, DateTime? varNgaySua, string varMaLoainhom, byte? varLoaiNhom)
		{
			DmucNhomcanlamsang dmucNhomcanlamsang = new DmucNhomcanlamsang();
			dmucNhomcanlamsang.Id = varId;
			dmucNhomcanlamsang.MaNhom = varMaNhom;
			dmucNhomcanlamsang.TenNhom = varTenNhom;
			dmucNhomcanlamsang.MotaThem = varMotaThem;
			dmucNhomcanlamsang.NguoiTao = varNguoiTao;
			dmucNhomcanlamsang.NgayTao = varNgayTao;
			dmucNhomcanlamsang.NguoiSua = varNguoiSua;
			dmucNhomcanlamsang.NgaySua = varNgaySua;
			dmucNhomcanlamsang.MaLoainhom = varMaLoainhom;
			dmucNhomcanlamsang.LoaiNhom = varLoaiNhom;
			dmucNhomcanlamsang.IsNew = false;
			if (HttpContext.Current != null)
			{
				dmucNhomcanlamsang.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucNhomcanlamsang.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x0600086A RID: 2154 RVA: 0x0001D168 File Offset: 0x0001B368
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return DmucNhomcanlamsang.Schema.Columns[0];
			}
		}

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x0600086B RID: 2155 RVA: 0x0001D18C File Offset: 0x0001B38C
		public static TableSchema.TableColumn MaNhomColumn
		{
			get
			{
				return DmucNhomcanlamsang.Schema.Columns[1];
			}
		}

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x0600086C RID: 2156 RVA: 0x0001D1B0 File Offset: 0x0001B3B0
		public static TableSchema.TableColumn TenNhomColumn
		{
			get
			{
				return DmucNhomcanlamsang.Schema.Columns[2];
			}
		}

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x0600086D RID: 2157 RVA: 0x0001D1D4 File Offset: 0x0001B3D4
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return DmucNhomcanlamsang.Schema.Columns[3];
			}
		}

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x0600086E RID: 2158 RVA: 0x0001D1F8 File Offset: 0x0001B3F8
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return DmucNhomcanlamsang.Schema.Columns[4];
			}
		}

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x0600086F RID: 2159 RVA: 0x0001D21C File Offset: 0x0001B41C
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return DmucNhomcanlamsang.Schema.Columns[5];
			}
		}

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x06000870 RID: 2160 RVA: 0x0001D240 File Offset: 0x0001B440
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return DmucNhomcanlamsang.Schema.Columns[6];
			}
		}

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x06000871 RID: 2161 RVA: 0x0001D264 File Offset: 0x0001B464
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return DmucNhomcanlamsang.Schema.Columns[7];
			}
		}

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x06000872 RID: 2162 RVA: 0x0001D288 File Offset: 0x0001B488
		public static TableSchema.TableColumn MaLoainhomColumn
		{
			get
			{
				return DmucNhomcanlamsang.Schema.Columns[8];
			}
		}

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x06000873 RID: 2163 RVA: 0x0001D2AC File Offset: 0x0001B4AC
		public static TableSchema.TableColumn LoaiNhomColumn
		{
			get
			{
				return DmucNhomcanlamsang.Schema.Columns[9];
			}
		}

		// Token: 0x06000874 RID: 2164 RVA: 0x0001D2D0 File Offset: 0x0001B4D0
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06000875 RID: 2165 RVA: 0x0001D2E8 File Offset: 0x0001B4E8
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06000876 RID: 2166 RVA: 0x0001D300 File Offset: 0x0001B500
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06000877 RID: 2167 RVA: 0x0001D308 File Offset: 0x0001B508
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000878 RID: 2168 RVA: 0x0001D311 File Offset: 0x0001B511
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000879 RID: 2169 RVA: 0x0001D31A File Offset: 0x0001B51A
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600087A RID: 2170 RVA: 0x0001D324 File Offset: 0x0001B524
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x0600087B RID: 2171 RVA: 0x0001D33C File Offset: 0x0001B53C
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x0600087C RID: 2172 RVA: 0x0001D354 File Offset: 0x0001B554
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x0600087D RID: 2173 RVA: 0x0001D36C File Offset: 0x0001B56C
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x0600087E RID: 2174 RVA: 0x0001D384 File Offset: 0x0001B584
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x0600087F RID: 2175 RVA: 0x0001D39C File Offset: 0x0001B59C
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06000880 RID: 2176 RVA: 0x0001D3B3 File Offset: 0x0001B5B3
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06000881 RID: 2177 RVA: 0x0001D3BB File Offset: 0x0001B5BB
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06000882 RID: 2178 RVA: 0x0001D3C3 File Offset: 0x0001B5C3
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06000883 RID: 2179 RVA: 0x0001D3CC File Offset: 0x0001B5CC
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06000884 RID: 2180 RVA: 0x0001D3E4 File Offset: 0x0001B5E4
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06000885 RID: 2181 RVA: 0x0001D3FC File Offset: 0x0001B5FC
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06000886 RID: 2182 RVA: 0x0001D414 File Offset: 0x0001B614
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06000887 RID: 2183 RVA: 0x0001D42B File Offset: 0x0001B62B
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06000888 RID: 2184 RVA: 0x0001D438 File Offset: 0x0001B638
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06000889 RID: 2185 RVA: 0x0001D450 File Offset: 0x0001B650
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x0600088A RID: 2186 RVA: 0x0001D468 File Offset: 0x0001B668
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x0600088B RID: 2187 RVA: 0x0001D480 File Offset: 0x0001B680
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x0600088C RID: 2188 RVA: 0x0001D498 File Offset: 0x0001B698
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x0600088D RID: 2189 RVA: 0x0001D4B0 File Offset: 0x0001B6B0
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x0600088E RID: 2190 RVA: 0x0001D4BC File Offset: 0x0001B6BC
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x0600088F RID: 2191 RVA: 0x0001D4D3 File Offset: 0x0001B6D3
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06000890 RID: 2192 RVA: 0x0001D4DC File Offset: 0x0001B6DC
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06000891 RID: 2193 RVA: 0x0001D4E8 File Offset: 0x0001B6E8
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06000892 RID: 2194 RVA: 0x0001D4FF File Offset: 0x0001B6FF
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06000893 RID: 2195 RVA: 0x0001D507 File Offset: 0x0001B707
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06000894 RID: 2196 RVA: 0x0001D50F File Offset: 0x0001B70F
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06000895 RID: 2197 RVA: 0x0001D518 File Offset: 0x0001B718
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06000896 RID: 2198 RVA: 0x0001D52F File Offset: 0x0001B72F
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06000897 RID: 2199 RVA: 0x0001D538 File Offset: 0x0001B738
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06000898 RID: 2200 RVA: 0x0001D54F File Offset: 0x0001B74F
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06000899 RID: 2201 RVA: 0x0001D558 File Offset: 0x0001B758
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x0600089A RID: 2202 RVA: 0x0001D570 File Offset: 0x0001B770
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x0600089B RID: 2203 RVA: 0x0001D588 File Offset: 0x0001B788
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000058 RID: 88
		public struct Columns
		{
			// Token: 0x040001CD RID: 461
			public static string Id = "Id";

			// Token: 0x040001CE RID: 462
			public static string MaNhom = "ma_nhom";

			// Token: 0x040001CF RID: 463
			public static string TenNhom = "ten_nhom";

			// Token: 0x040001D0 RID: 464
			public static string MotaThem = "mota_them";

			// Token: 0x040001D1 RID: 465
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x040001D2 RID: 466
			public static string NgayTao = "ngay_tao";

			// Token: 0x040001D3 RID: 467
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x040001D4 RID: 468
			public static string NgaySua = "ngay_sua";

			// Token: 0x040001D5 RID: 469
			public static string MaLoainhom = "ma_loainhom";

			// Token: 0x040001D6 RID: 470
			public static string LoaiNhom = "loai_nhom";
		}
	}
}
