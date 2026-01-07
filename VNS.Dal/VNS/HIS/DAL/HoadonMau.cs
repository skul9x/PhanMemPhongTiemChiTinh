using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200007F RID: 127
	[Serializable]
	public class HoadonMau : ActiveRecord<HoadonMau>, IActiveRecord, IRecordBase
	{
		// Token: 0x06000C25 RID: 3109 RVA: 0x000288DC File Offset: 0x00026ADC
		public HoadonMau()
		{
			HoadonMau.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06000C26 RID: 3110 RVA: 0x000288FB File Offset: 0x00026AFB
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06000C27 RID: 3111 RVA: 0x00028908 File Offset: 0x00026B08
		public HoadonMau(bool useDatabaseDefaults)
		{
			HoadonMau.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06000C28 RID: 3112 RVA: 0x0002893A File Offset: 0x00026B3A
		public HoadonMau(object keyID)
		{
			HoadonMau.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06000C29 RID: 3113 RVA: 0x0002895A File Offset: 0x00026B5A
		public HoadonMau(string columnName, object columnValue)
		{
			HoadonMau.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06000C2A RID: 3114 RVA: 0x0002897B File Offset: 0x00026B7B
		protected static void SetSQLProps()
		{
			HoadonMau.GetTableSchema();
		}

		// Token: 0x06000C2B RID: 3115 RVA: 0x00028984 File Offset: 0x00026B84
		public static Query CreateQuery()
		{
			return new Query(HoadonMau.Schema);
		}

		// Token: 0x170003B2 RID: 946
		// (get) Token: 0x06000C2C RID: 3116 RVA: 0x000289A0 File Offset: 0x00026BA0
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<HoadonMau>.BaseSchema == null)
				{
					HoadonMau.SetSQLProps();
				}
				return RecordBase<HoadonMau>.BaseSchema;
			}
		}

		// Token: 0x06000C2D RID: 3117 RVA: 0x000289CC File Offset: 0x00026BCC
		private static void GetTableSchema()
		{
			if (!RecordBase<HoadonMau>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("hoadon_mau", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_hoadon_mau";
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
				tableColumn2.ColumnName = "mau_hoadon";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 15;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "ki_hieu";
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
				tableColumn4.ColumnName = "ma_quyen";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 15;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "serie_dau";
				tableColumn5.DataType = DbType.String;
				tableColumn5.MaxLength = 10;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = false;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "serie_cuoi";
				tableColumn6.DataType = DbType.String;
				tableColumn6.MaxLength = 10;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = false;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "ngay_hieuluc";
				tableColumn7.DataType = DbType.DateTime;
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
				tableColumn8.ColumnName = "ngay_hethieuluc";
				tableColumn8.DataType = DbType.DateTime;
				tableColumn8.MaxLength = 0;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = false;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "trang_thai";
				tableColumn9.DataType = DbType.Int16;
				tableColumn9.MaxLength = 0;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = false;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "ngay_tao";
				tableColumn10.DataType = DbType.DateTime;
				tableColumn10.MaxLength = 0;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = false;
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
				tableColumn11.IsNullable = false;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "ngay_sua";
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
				RecordBase<HoadonMau>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("hoadon_mau", table);
			}
		}

		// Token: 0x170003B3 RID: 947
		// (get) Token: 0x06000C2E RID: 3118 RVA: 0x00029074 File Offset: 0x00027274
		// (set) Token: 0x06000C2F RID: 3119 RVA: 0x00029091 File Offset: 0x00027291
		[XmlAttribute("IdHoadonMau")]
		[Bindable(true)]
		public long IdHoadonMau
		{
			get
			{
				return base.GetColumnValue<long>(HoadonMau.Columns.IdHoadonMau);
			}
			set
			{
				base.SetColumnValue(HoadonMau.Columns.IdHoadonMau, value);
			}
		}

		// Token: 0x170003B4 RID: 948
		// (get) Token: 0x06000C30 RID: 3120 RVA: 0x000290A8 File Offset: 0x000272A8
		// (set) Token: 0x06000C31 RID: 3121 RVA: 0x000290C5 File Offset: 0x000272C5
		[XmlAttribute("MauHoadon")]
		[Bindable(true)]
		public string MauHoadon
		{
			get
			{
				return base.GetColumnValue<string>(HoadonMau.Columns.MauHoadon);
			}
			set
			{
				base.SetColumnValue(HoadonMau.Columns.MauHoadon, value);
			}
		}

		// Token: 0x170003B5 RID: 949
		// (get) Token: 0x06000C32 RID: 3122 RVA: 0x000290D8 File Offset: 0x000272D8
		// (set) Token: 0x06000C33 RID: 3123 RVA: 0x000290F5 File Offset: 0x000272F5
		[Bindable(true)]
		[XmlAttribute("KiHieu")]
		public string KiHieu
		{
			get
			{
				return base.GetColumnValue<string>(HoadonMau.Columns.KiHieu);
			}
			set
			{
				base.SetColumnValue(HoadonMau.Columns.KiHieu, value);
			}
		}

		// Token: 0x170003B6 RID: 950
		// (get) Token: 0x06000C34 RID: 3124 RVA: 0x00029108 File Offset: 0x00027308
		// (set) Token: 0x06000C35 RID: 3125 RVA: 0x00029125 File Offset: 0x00027325
		[XmlAttribute("MaQuyen")]
		[Bindable(true)]
		public string MaQuyen
		{
			get
			{
				return base.GetColumnValue<string>(HoadonMau.Columns.MaQuyen);
			}
			set
			{
				base.SetColumnValue(HoadonMau.Columns.MaQuyen, value);
			}
		}

		// Token: 0x170003B7 RID: 951
		// (get) Token: 0x06000C36 RID: 3126 RVA: 0x00029138 File Offset: 0x00027338
		// (set) Token: 0x06000C37 RID: 3127 RVA: 0x00029155 File Offset: 0x00027355
		[Bindable(true)]
		[XmlAttribute("SerieDau")]
		public string SerieDau
		{
			get
			{
				return base.GetColumnValue<string>(HoadonMau.Columns.SerieDau);
			}
			set
			{
				base.SetColumnValue(HoadonMau.Columns.SerieDau, value);
			}
		}

		// Token: 0x170003B8 RID: 952
		// (get) Token: 0x06000C38 RID: 3128 RVA: 0x00029168 File Offset: 0x00027368
		// (set) Token: 0x06000C39 RID: 3129 RVA: 0x00029185 File Offset: 0x00027385
		[XmlAttribute("SerieCuoi")]
		[Bindable(true)]
		public string SerieCuoi
		{
			get
			{
				return base.GetColumnValue<string>(HoadonMau.Columns.SerieCuoi);
			}
			set
			{
				base.SetColumnValue(HoadonMau.Columns.SerieCuoi, value);
			}
		}

		// Token: 0x170003B9 RID: 953
		// (get) Token: 0x06000C3A RID: 3130 RVA: 0x00029198 File Offset: 0x00027398
		// (set) Token: 0x06000C3B RID: 3131 RVA: 0x000291B5 File Offset: 0x000273B5
		[Bindable(true)]
		[XmlAttribute("NgayHieuluc")]
		public DateTime NgayHieuluc
		{
			get
			{
				return base.GetColumnValue<DateTime>(HoadonMau.Columns.NgayHieuluc);
			}
			set
			{
				base.SetColumnValue(HoadonMau.Columns.NgayHieuluc, value);
			}
		}

		// Token: 0x170003BA RID: 954
		// (get) Token: 0x06000C3C RID: 3132 RVA: 0x000291CC File Offset: 0x000273CC
		// (set) Token: 0x06000C3D RID: 3133 RVA: 0x000291E9 File Offset: 0x000273E9
		[Bindable(true)]
		[XmlAttribute("NgayHethieuluc")]
		public DateTime NgayHethieuluc
		{
			get
			{
				return base.GetColumnValue<DateTime>(HoadonMau.Columns.NgayHethieuluc);
			}
			set
			{
				base.SetColumnValue(HoadonMau.Columns.NgayHethieuluc, value);
			}
		}

		// Token: 0x170003BB RID: 955
		// (get) Token: 0x06000C3E RID: 3134 RVA: 0x00029200 File Offset: 0x00027400
		// (set) Token: 0x06000C3F RID: 3135 RVA: 0x0002921D File Offset: 0x0002741D
		[XmlAttribute("TrangThai")]
		[Bindable(true)]
		public short TrangThai
		{
			get
			{
				return base.GetColumnValue<short>(HoadonMau.Columns.TrangThai);
			}
			set
			{
				base.SetColumnValue(HoadonMau.Columns.TrangThai, value);
			}
		}

		// Token: 0x170003BC RID: 956
		// (get) Token: 0x06000C40 RID: 3136 RVA: 0x00029234 File Offset: 0x00027434
		// (set) Token: 0x06000C41 RID: 3137 RVA: 0x00029251 File Offset: 0x00027451
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
		public DateTime NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime>(HoadonMau.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(HoadonMau.Columns.NgayTao, value);
			}
		}

		// Token: 0x170003BD RID: 957
		// (get) Token: 0x06000C42 RID: 3138 RVA: 0x00029268 File Offset: 0x00027468
		// (set) Token: 0x06000C43 RID: 3139 RVA: 0x00029285 File Offset: 0x00027485
		[Bindable(true)]
		[XmlAttribute("NguoiTao")]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(HoadonMau.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(HoadonMau.Columns.NguoiTao, value);
			}
		}

		// Token: 0x170003BE RID: 958
		// (get) Token: 0x06000C44 RID: 3140 RVA: 0x00029298 File Offset: 0x00027498
		// (set) Token: 0x06000C45 RID: 3141 RVA: 0x000292B5 File Offset: 0x000274B5
		[Bindable(true)]
		[XmlAttribute("NgaySua")]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(HoadonMau.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(HoadonMau.Columns.NgaySua, value);
			}
		}

		// Token: 0x170003BF RID: 959
		// (get) Token: 0x06000C46 RID: 3142 RVA: 0x000292CC File Offset: 0x000274CC
		// (set) Token: 0x06000C47 RID: 3143 RVA: 0x000292E9 File Offset: 0x000274E9
		[Bindable(true)]
		[XmlAttribute("NguoiSua")]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(HoadonMau.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(HoadonMau.Columns.NguoiSua, value);
			}
		}

		// Token: 0x06000C48 RID: 3144 RVA: 0x000292FC File Offset: 0x000274FC
		public static void Insert(string varMauHoadon, string varKiHieu, string varMaQuyen, string varSerieDau, string varSerieCuoi, DateTime varNgayHieuluc, DateTime varNgayHethieuluc, short varTrangThai, DateTime varNgayTao, string varNguoiTao, DateTime? varNgaySua, string varNguoiSua)
		{
			HoadonMau hoadonMau = new HoadonMau();
			hoadonMau.MauHoadon = varMauHoadon;
			hoadonMau.KiHieu = varKiHieu;
			hoadonMau.MaQuyen = varMaQuyen;
			hoadonMau.SerieDau = varSerieDau;
			hoadonMau.SerieCuoi = varSerieCuoi;
			hoadonMau.NgayHieuluc = varNgayHieuluc;
			hoadonMau.NgayHethieuluc = varNgayHethieuluc;
			hoadonMau.TrangThai = varTrangThai;
			hoadonMau.NgayTao = varNgayTao;
			hoadonMau.NguoiTao = varNguoiTao;
			hoadonMau.NgaySua = varNgaySua;
			hoadonMau.NguoiSua = varNguoiSua;
			if (HttpContext.Current != null)
			{
				hoadonMau.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				hoadonMau.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06000C49 RID: 3145 RVA: 0x000293B8 File Offset: 0x000275B8
		public static void Update(long varIdHoadonMau, string varMauHoadon, string varKiHieu, string varMaQuyen, string varSerieDau, string varSerieCuoi, DateTime varNgayHieuluc, DateTime varNgayHethieuluc, short varTrangThai, DateTime varNgayTao, string varNguoiTao, DateTime? varNgaySua, string varNguoiSua)
		{
			HoadonMau hoadonMau = new HoadonMau();
			hoadonMau.IdHoadonMau = varIdHoadonMau;
			hoadonMau.MauHoadon = varMauHoadon;
			hoadonMau.KiHieu = varKiHieu;
			hoadonMau.MaQuyen = varMaQuyen;
			hoadonMau.SerieDau = varSerieDau;
			hoadonMau.SerieCuoi = varSerieCuoi;
			hoadonMau.NgayHieuluc = varNgayHieuluc;
			hoadonMau.NgayHethieuluc = varNgayHethieuluc;
			hoadonMau.TrangThai = varTrangThai;
			hoadonMau.NgayTao = varNgayTao;
			hoadonMau.NguoiTao = varNguoiTao;
			hoadonMau.NgaySua = varNgaySua;
			hoadonMau.NguoiSua = varNguoiSua;
			hoadonMau.IsNew = false;
			if (HttpContext.Current != null)
			{
				hoadonMau.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				hoadonMau.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x170003C0 RID: 960
		// (get) Token: 0x06000C4A RID: 3146 RVA: 0x00029484 File Offset: 0x00027684
		public static TableSchema.TableColumn IdHoadonMauColumn
		{
			get
			{
				return HoadonMau.Schema.Columns[0];
			}
		}

		// Token: 0x170003C1 RID: 961
		// (get) Token: 0x06000C4B RID: 3147 RVA: 0x000294A8 File Offset: 0x000276A8
		public static TableSchema.TableColumn MauHoadonColumn
		{
			get
			{
				return HoadonMau.Schema.Columns[1];
			}
		}

		// Token: 0x170003C2 RID: 962
		// (get) Token: 0x06000C4C RID: 3148 RVA: 0x000294CC File Offset: 0x000276CC
		public static TableSchema.TableColumn KiHieuColumn
		{
			get
			{
				return HoadonMau.Schema.Columns[2];
			}
		}

		// Token: 0x170003C3 RID: 963
		// (get) Token: 0x06000C4D RID: 3149 RVA: 0x000294F0 File Offset: 0x000276F0
		public static TableSchema.TableColumn MaQuyenColumn
		{
			get
			{
				return HoadonMau.Schema.Columns[3];
			}
		}

		// Token: 0x170003C4 RID: 964
		// (get) Token: 0x06000C4E RID: 3150 RVA: 0x00029514 File Offset: 0x00027714
		public static TableSchema.TableColumn SerieDauColumn
		{
			get
			{
				return HoadonMau.Schema.Columns[4];
			}
		}

		// Token: 0x170003C5 RID: 965
		// (get) Token: 0x06000C4F RID: 3151 RVA: 0x00029538 File Offset: 0x00027738
		public static TableSchema.TableColumn SerieCuoiColumn
		{
			get
			{
				return HoadonMau.Schema.Columns[5];
			}
		}

		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x06000C50 RID: 3152 RVA: 0x0002955C File Offset: 0x0002775C
		public static TableSchema.TableColumn NgayHieulucColumn
		{
			get
			{
				return HoadonMau.Schema.Columns[6];
			}
		}

		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x06000C51 RID: 3153 RVA: 0x00029580 File Offset: 0x00027780
		public static TableSchema.TableColumn NgayHethieulucColumn
		{
			get
			{
				return HoadonMau.Schema.Columns[7];
			}
		}

		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x06000C52 RID: 3154 RVA: 0x000295A4 File Offset: 0x000277A4
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return HoadonMau.Schema.Columns[8];
			}
		}

		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x06000C53 RID: 3155 RVA: 0x000295C8 File Offset: 0x000277C8
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return HoadonMau.Schema.Columns[9];
			}
		}

		// Token: 0x170003CA RID: 970
		// (get) Token: 0x06000C54 RID: 3156 RVA: 0x000295EC File Offset: 0x000277EC
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return HoadonMau.Schema.Columns[10];
			}
		}

		// Token: 0x170003CB RID: 971
		// (get) Token: 0x06000C55 RID: 3157 RVA: 0x00029610 File Offset: 0x00027810
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return HoadonMau.Schema.Columns[11];
			}
		}

		// Token: 0x170003CC RID: 972
		// (get) Token: 0x06000C56 RID: 3158 RVA: 0x00029634 File Offset: 0x00027834
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return HoadonMau.Schema.Columns[12];
			}
		}

		// Token: 0x06000C57 RID: 3159 RVA: 0x00029658 File Offset: 0x00027858
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06000C58 RID: 3160 RVA: 0x00029670 File Offset: 0x00027870
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06000C59 RID: 3161 RVA: 0x00029688 File Offset: 0x00027888
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06000C5A RID: 3162 RVA: 0x00029690 File Offset: 0x00027890
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000C5B RID: 3163 RVA: 0x00029699 File Offset: 0x00027899
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000C5C RID: 3164 RVA: 0x000296A2 File Offset: 0x000278A2
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000C5D RID: 3165 RVA: 0x000296AC File Offset: 0x000278AC
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06000C5E RID: 3166 RVA: 0x000296C4 File Offset: 0x000278C4
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06000C5F RID: 3167 RVA: 0x000296DC File Offset: 0x000278DC
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06000C60 RID: 3168 RVA: 0x000296F4 File Offset: 0x000278F4
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06000C61 RID: 3169 RVA: 0x0002970C File Offset: 0x0002790C
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06000C62 RID: 3170 RVA: 0x00029724 File Offset: 0x00027924
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06000C63 RID: 3171 RVA: 0x0002973B File Offset: 0x0002793B
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06000C64 RID: 3172 RVA: 0x00029743 File Offset: 0x00027943
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06000C65 RID: 3173 RVA: 0x0002974B File Offset: 0x0002794B
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06000C66 RID: 3174 RVA: 0x00029754 File Offset: 0x00027954
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06000C67 RID: 3175 RVA: 0x0002976C File Offset: 0x0002796C
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06000C68 RID: 3176 RVA: 0x00029784 File Offset: 0x00027984
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06000C69 RID: 3177 RVA: 0x0002979C File Offset: 0x0002799C
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06000C6A RID: 3178 RVA: 0x000297B3 File Offset: 0x000279B3
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06000C6B RID: 3179 RVA: 0x000297C0 File Offset: 0x000279C0
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06000C6C RID: 3180 RVA: 0x000297D8 File Offset: 0x000279D8
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06000C6D RID: 3181 RVA: 0x000297F0 File Offset: 0x000279F0
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06000C6E RID: 3182 RVA: 0x00029808 File Offset: 0x00027A08
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06000C6F RID: 3183 RVA: 0x00029820 File Offset: 0x00027A20
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06000C70 RID: 3184 RVA: 0x00029838 File Offset: 0x00027A38
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06000C71 RID: 3185 RVA: 0x00029844 File Offset: 0x00027A44
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06000C72 RID: 3186 RVA: 0x0002985B File Offset: 0x00027A5B
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06000C73 RID: 3187 RVA: 0x00029864 File Offset: 0x00027A64
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06000C74 RID: 3188 RVA: 0x00029870 File Offset: 0x00027A70
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06000C75 RID: 3189 RVA: 0x00029887 File Offset: 0x00027A87
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06000C76 RID: 3190 RVA: 0x0002988F File Offset: 0x00027A8F
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06000C77 RID: 3191 RVA: 0x00029897 File Offset: 0x00027A97
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06000C78 RID: 3192 RVA: 0x000298A0 File Offset: 0x00027AA0
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06000C79 RID: 3193 RVA: 0x000298B7 File Offset: 0x00027AB7
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06000C7A RID: 3194 RVA: 0x000298C0 File Offset: 0x00027AC0
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06000C7B RID: 3195 RVA: 0x000298D7 File Offset: 0x00027AD7
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06000C7C RID: 3196 RVA: 0x000298E0 File Offset: 0x00027AE0
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06000C7D RID: 3197 RVA: 0x000298F8 File Offset: 0x00027AF8
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06000C7E RID: 3198 RVA: 0x00029910 File Offset: 0x00027B10
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000080 RID: 128
		public struct Columns
		{
			// Token: 0x04000257 RID: 599
			public static string IdHoadonMau = "id_hoadon_mau";

			// Token: 0x04000258 RID: 600
			public static string MauHoadon = "mau_hoadon";

			// Token: 0x04000259 RID: 601
			public static string KiHieu = "ki_hieu";

			// Token: 0x0400025A RID: 602
			public static string MaQuyen = "ma_quyen";

			// Token: 0x0400025B RID: 603
			public static string SerieDau = "serie_dau";

			// Token: 0x0400025C RID: 604
			public static string SerieCuoi = "serie_cuoi";

			// Token: 0x0400025D RID: 605
			public static string NgayHieuluc = "ngay_hieuluc";

			// Token: 0x0400025E RID: 606
			public static string NgayHethieuluc = "ngay_hethieuluc";

			// Token: 0x0400025F RID: 607
			public static string TrangThai = "trang_thai";

			// Token: 0x04000260 RID: 608
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000261 RID: 609
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000262 RID: 610
			public static string NgaySua = "ngay_sua";

			// Token: 0x04000263 RID: 611
			public static string NguoiSua = "nguoi_sua";
		}
	}
}
