using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000097 RID: 151
	[Serializable]
	public class HoadonMau : ActiveRecord<HoadonMau>, IActiveRecord, IRecordBase
	{
		// Token: 0x06000EC5 RID: 3781 RVA: 0x00030E80 File Offset: 0x0002F080
		public HoadonMau()
		{
			HoadonMau.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06000EC6 RID: 3782 RVA: 0x00030E9F File Offset: 0x0002F09F
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06000EC7 RID: 3783 RVA: 0x00030EAC File Offset: 0x0002F0AC
		public HoadonMau(bool useDatabaseDefaults)
		{
			HoadonMau.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06000EC8 RID: 3784 RVA: 0x00030EDE File Offset: 0x0002F0DE
		public HoadonMau(object keyID)
		{
			HoadonMau.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06000EC9 RID: 3785 RVA: 0x00030EFE File Offset: 0x0002F0FE
		public HoadonMau(string columnName, object columnValue)
		{
			HoadonMau.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06000ECA RID: 3786 RVA: 0x00030F1F File Offset: 0x0002F11F
		protected static void SetSQLProps()
		{
			HoadonMau.GetTableSchema();
		}

		// Token: 0x06000ECB RID: 3787 RVA: 0x00030F28 File Offset: 0x0002F128
		public static Query CreateQuery()
		{
			return new Query(HoadonMau.Schema);
		}

		// Token: 0x17000495 RID: 1173
		// (get) Token: 0x06000ECC RID: 3788 RVA: 0x00030F44 File Offset: 0x0002F144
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

		// Token: 0x06000ECD RID: 3789 RVA: 0x00030F70 File Offset: 0x0002F170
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

		// Token: 0x17000496 RID: 1174
		// (get) Token: 0x06000ECE RID: 3790 RVA: 0x00031618 File Offset: 0x0002F818
		// (set) Token: 0x06000ECF RID: 3791 RVA: 0x00031635 File Offset: 0x0002F835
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

		// Token: 0x17000497 RID: 1175
		// (get) Token: 0x06000ED0 RID: 3792 RVA: 0x0003164C File Offset: 0x0002F84C
		// (set) Token: 0x06000ED1 RID: 3793 RVA: 0x00031669 File Offset: 0x0002F869
		[Bindable(true)]
		[XmlAttribute("MauHoadon")]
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

		// Token: 0x17000498 RID: 1176
		// (get) Token: 0x06000ED2 RID: 3794 RVA: 0x0003167C File Offset: 0x0002F87C
		// (set) Token: 0x06000ED3 RID: 3795 RVA: 0x00031699 File Offset: 0x0002F899
		[XmlAttribute("KiHieu")]
		[Bindable(true)]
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

		// Token: 0x17000499 RID: 1177
		// (get) Token: 0x06000ED4 RID: 3796 RVA: 0x000316AC File Offset: 0x0002F8AC
		// (set) Token: 0x06000ED5 RID: 3797 RVA: 0x000316C9 File Offset: 0x0002F8C9
		[Bindable(true)]
		[XmlAttribute("MaQuyen")]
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

		// Token: 0x1700049A RID: 1178
		// (get) Token: 0x06000ED6 RID: 3798 RVA: 0x000316DC File Offset: 0x0002F8DC
		// (set) Token: 0x06000ED7 RID: 3799 RVA: 0x000316F9 File Offset: 0x0002F8F9
		[XmlAttribute("SerieDau")]
		[Bindable(true)]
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

		// Token: 0x1700049B RID: 1179
		// (get) Token: 0x06000ED8 RID: 3800 RVA: 0x0003170C File Offset: 0x0002F90C
		// (set) Token: 0x06000ED9 RID: 3801 RVA: 0x00031729 File Offset: 0x0002F929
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

		// Token: 0x1700049C RID: 1180
		// (get) Token: 0x06000EDA RID: 3802 RVA: 0x0003173C File Offset: 0x0002F93C
		// (set) Token: 0x06000EDB RID: 3803 RVA: 0x00031759 File Offset: 0x0002F959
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

		// Token: 0x1700049D RID: 1181
		// (get) Token: 0x06000EDC RID: 3804 RVA: 0x00031770 File Offset: 0x0002F970
		// (set) Token: 0x06000EDD RID: 3805 RVA: 0x0003178D File Offset: 0x0002F98D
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

		// Token: 0x1700049E RID: 1182
		// (get) Token: 0x06000EDE RID: 3806 RVA: 0x000317A4 File Offset: 0x0002F9A4
		// (set) Token: 0x06000EDF RID: 3807 RVA: 0x000317C1 File Offset: 0x0002F9C1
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

		// Token: 0x1700049F RID: 1183
		// (get) Token: 0x06000EE0 RID: 3808 RVA: 0x000317D8 File Offset: 0x0002F9D8
		// (set) Token: 0x06000EE1 RID: 3809 RVA: 0x000317F5 File Offset: 0x0002F9F5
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

		// Token: 0x170004A0 RID: 1184
		// (get) Token: 0x06000EE2 RID: 3810 RVA: 0x0003180C File Offset: 0x0002FA0C
		// (set) Token: 0x06000EE3 RID: 3811 RVA: 0x00031829 File Offset: 0x0002FA29
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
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

		// Token: 0x170004A1 RID: 1185
		// (get) Token: 0x06000EE4 RID: 3812 RVA: 0x0003183C File Offset: 0x0002FA3C
		// (set) Token: 0x06000EE5 RID: 3813 RVA: 0x00031859 File Offset: 0x0002FA59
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

		// Token: 0x170004A2 RID: 1186
		// (get) Token: 0x06000EE6 RID: 3814 RVA: 0x00031870 File Offset: 0x0002FA70
		// (set) Token: 0x06000EE7 RID: 3815 RVA: 0x0003188D File Offset: 0x0002FA8D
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

		// Token: 0x06000EE8 RID: 3816 RVA: 0x000318A0 File Offset: 0x0002FAA0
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

		// Token: 0x06000EE9 RID: 3817 RVA: 0x0003195C File Offset: 0x0002FB5C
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

		// Token: 0x170004A3 RID: 1187
		// (get) Token: 0x06000EEA RID: 3818 RVA: 0x00031A28 File Offset: 0x0002FC28
		public static TableSchema.TableColumn IdHoadonMauColumn
		{
			get
			{
				return HoadonMau.Schema.Columns[0];
			}
		}

		// Token: 0x170004A4 RID: 1188
		// (get) Token: 0x06000EEB RID: 3819 RVA: 0x00031A4C File Offset: 0x0002FC4C
		public static TableSchema.TableColumn MauHoadonColumn
		{
			get
			{
				return HoadonMau.Schema.Columns[1];
			}
		}

		// Token: 0x170004A5 RID: 1189
		// (get) Token: 0x06000EEC RID: 3820 RVA: 0x00031A70 File Offset: 0x0002FC70
		public static TableSchema.TableColumn KiHieuColumn
		{
			get
			{
				return HoadonMau.Schema.Columns[2];
			}
		}

		// Token: 0x170004A6 RID: 1190
		// (get) Token: 0x06000EED RID: 3821 RVA: 0x00031A94 File Offset: 0x0002FC94
		public static TableSchema.TableColumn MaQuyenColumn
		{
			get
			{
				return HoadonMau.Schema.Columns[3];
			}
		}

		// Token: 0x170004A7 RID: 1191
		// (get) Token: 0x06000EEE RID: 3822 RVA: 0x00031AB8 File Offset: 0x0002FCB8
		public static TableSchema.TableColumn SerieDauColumn
		{
			get
			{
				return HoadonMau.Schema.Columns[4];
			}
		}

		// Token: 0x170004A8 RID: 1192
		// (get) Token: 0x06000EEF RID: 3823 RVA: 0x00031ADC File Offset: 0x0002FCDC
		public static TableSchema.TableColumn SerieCuoiColumn
		{
			get
			{
				return HoadonMau.Schema.Columns[5];
			}
		}

		// Token: 0x170004A9 RID: 1193
		// (get) Token: 0x06000EF0 RID: 3824 RVA: 0x00031B00 File Offset: 0x0002FD00
		public static TableSchema.TableColumn NgayHieulucColumn
		{
			get
			{
				return HoadonMau.Schema.Columns[6];
			}
		}

		// Token: 0x170004AA RID: 1194
		// (get) Token: 0x06000EF1 RID: 3825 RVA: 0x00031B24 File Offset: 0x0002FD24
		public static TableSchema.TableColumn NgayHethieulucColumn
		{
			get
			{
				return HoadonMau.Schema.Columns[7];
			}
		}

		// Token: 0x170004AB RID: 1195
		// (get) Token: 0x06000EF2 RID: 3826 RVA: 0x00031B48 File Offset: 0x0002FD48
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return HoadonMau.Schema.Columns[8];
			}
		}

		// Token: 0x170004AC RID: 1196
		// (get) Token: 0x06000EF3 RID: 3827 RVA: 0x00031B6C File Offset: 0x0002FD6C
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return HoadonMau.Schema.Columns[9];
			}
		}

		// Token: 0x170004AD RID: 1197
		// (get) Token: 0x06000EF4 RID: 3828 RVA: 0x00031B90 File Offset: 0x0002FD90
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return HoadonMau.Schema.Columns[10];
			}
		}

		// Token: 0x170004AE RID: 1198
		// (get) Token: 0x06000EF5 RID: 3829 RVA: 0x00031BB4 File Offset: 0x0002FDB4
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return HoadonMau.Schema.Columns[11];
			}
		}

		// Token: 0x170004AF RID: 1199
		// (get) Token: 0x06000EF6 RID: 3830 RVA: 0x00031BD8 File Offset: 0x0002FDD8
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return HoadonMau.Schema.Columns[12];
			}
		}

		// Token: 0x06000EF7 RID: 3831 RVA: 0x00031BFC File Offset: 0x0002FDFC
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06000EF8 RID: 3832 RVA: 0x00031C14 File Offset: 0x0002FE14
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06000EF9 RID: 3833 RVA: 0x00031C2C File Offset: 0x0002FE2C
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06000EFA RID: 3834 RVA: 0x00031C34 File Offset: 0x0002FE34
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000EFB RID: 3835 RVA: 0x00031C3D File Offset: 0x0002FE3D
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000EFC RID: 3836 RVA: 0x00031C46 File Offset: 0x0002FE46
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000EFD RID: 3837 RVA: 0x00031C50 File Offset: 0x0002FE50
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06000EFE RID: 3838 RVA: 0x00031C68 File Offset: 0x0002FE68
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06000EFF RID: 3839 RVA: 0x00031C80 File Offset: 0x0002FE80
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06000F00 RID: 3840 RVA: 0x00031C98 File Offset: 0x0002FE98
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06000F01 RID: 3841 RVA: 0x00031CB0 File Offset: 0x0002FEB0
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06000F02 RID: 3842 RVA: 0x00031CC8 File Offset: 0x0002FEC8
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06000F03 RID: 3843 RVA: 0x00031CDF File Offset: 0x0002FEDF
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06000F04 RID: 3844 RVA: 0x00031CE7 File Offset: 0x0002FEE7
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06000F05 RID: 3845 RVA: 0x00031CEF File Offset: 0x0002FEEF
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06000F06 RID: 3846 RVA: 0x00031CF8 File Offset: 0x0002FEF8
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06000F07 RID: 3847 RVA: 0x00031D10 File Offset: 0x0002FF10
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06000F08 RID: 3848 RVA: 0x00031D28 File Offset: 0x0002FF28
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06000F09 RID: 3849 RVA: 0x00031D40 File Offset: 0x0002FF40
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06000F0A RID: 3850 RVA: 0x00031D57 File Offset: 0x0002FF57
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06000F0B RID: 3851 RVA: 0x00031D64 File Offset: 0x0002FF64
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06000F0C RID: 3852 RVA: 0x00031D7C File Offset: 0x0002FF7C
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06000F0D RID: 3853 RVA: 0x00031D94 File Offset: 0x0002FF94
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06000F0E RID: 3854 RVA: 0x00031DAC File Offset: 0x0002FFAC
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06000F0F RID: 3855 RVA: 0x00031DC4 File Offset: 0x0002FFC4
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06000F10 RID: 3856 RVA: 0x00031DDC File Offset: 0x0002FFDC
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06000F11 RID: 3857 RVA: 0x00031DE8 File Offset: 0x0002FFE8
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06000F12 RID: 3858 RVA: 0x00031DFF File Offset: 0x0002FFFF
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06000F13 RID: 3859 RVA: 0x00031E08 File Offset: 0x00030008
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06000F14 RID: 3860 RVA: 0x00031E14 File Offset: 0x00030014
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06000F15 RID: 3861 RVA: 0x00031E2B File Offset: 0x0003002B
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06000F16 RID: 3862 RVA: 0x00031E33 File Offset: 0x00030033
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06000F17 RID: 3863 RVA: 0x00031E3B File Offset: 0x0003003B
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06000F18 RID: 3864 RVA: 0x00031E44 File Offset: 0x00030044
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06000F19 RID: 3865 RVA: 0x00031E5B File Offset: 0x0003005B
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06000F1A RID: 3866 RVA: 0x00031E64 File Offset: 0x00030064
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06000F1B RID: 3867 RVA: 0x00031E7B File Offset: 0x0003007B
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06000F1C RID: 3868 RVA: 0x00031E84 File Offset: 0x00030084
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06000F1D RID: 3869 RVA: 0x00031E9C File Offset: 0x0003009C
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06000F1E RID: 3870 RVA: 0x00031EB4 File Offset: 0x000300B4
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000098 RID: 152
		public struct Columns
		{
			// Token: 0x040002EB RID: 747
			public static string IdHoadonMau = "id_hoadon_mau";

			// Token: 0x040002EC RID: 748
			public static string MauHoadon = "mau_hoadon";

			// Token: 0x040002ED RID: 749
			public static string KiHieu = "ki_hieu";

			// Token: 0x040002EE RID: 750
			public static string MaQuyen = "ma_quyen";

			// Token: 0x040002EF RID: 751
			public static string SerieDau = "serie_dau";

			// Token: 0x040002F0 RID: 752
			public static string SerieCuoi = "serie_cuoi";

			// Token: 0x040002F1 RID: 753
			public static string NgayHieuluc = "ngay_hieuluc";

			// Token: 0x040002F2 RID: 754
			public static string NgayHethieuluc = "ngay_hethieuluc";

			// Token: 0x040002F3 RID: 755
			public static string TrangThai = "trang_thai";

			// Token: 0x040002F4 RID: 756
			public static string NgayTao = "ngay_tao";

			// Token: 0x040002F5 RID: 757
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x040002F6 RID: 758
			public static string NgaySua = "ngay_sua";

			// Token: 0x040002F7 RID: 759
			public static string NguoiSua = "nguoi_sua";
		}
	}
}
