using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200006F RID: 111
	[Serializable]
	public class DmucNhomcanlamsang : ActiveRecord<DmucNhomcanlamsang>, IActiveRecord, IRecordBase
	{
		// Token: 0x06000ACD RID: 2765 RVA: 0x00024388 File Offset: 0x00022588
		public DmucNhomcanlamsang()
		{
			DmucNhomcanlamsang.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06000ACE RID: 2766 RVA: 0x000243A7 File Offset: 0x000225A7
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06000ACF RID: 2767 RVA: 0x000243B4 File Offset: 0x000225B4
		public DmucNhomcanlamsang(bool useDatabaseDefaults)
		{
			DmucNhomcanlamsang.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06000AD0 RID: 2768 RVA: 0x000243E6 File Offset: 0x000225E6
		public DmucNhomcanlamsang(object keyID)
		{
			DmucNhomcanlamsang.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06000AD1 RID: 2769 RVA: 0x00024406 File Offset: 0x00022606
		public DmucNhomcanlamsang(string columnName, object columnValue)
		{
			DmucNhomcanlamsang.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06000AD2 RID: 2770 RVA: 0x00024427 File Offset: 0x00022627
		protected static void SetSQLProps()
		{
			DmucNhomcanlamsang.GetTableSchema();
		}

		// Token: 0x06000AD3 RID: 2771 RVA: 0x00024430 File Offset: 0x00022630
		public static Query CreateQuery()
		{
			return new Query(DmucNhomcanlamsang.Schema);
		}

		// Token: 0x17000381 RID: 897
		// (get) Token: 0x06000AD4 RID: 2772 RVA: 0x0002444C File Offset: 0x0002264C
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

		// Token: 0x06000AD5 RID: 2773 RVA: 0x00024478 File Offset: 0x00022678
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

		// Token: 0x17000382 RID: 898
		// (get) Token: 0x06000AD6 RID: 2774 RVA: 0x000249B0 File Offset: 0x00022BB0
		// (set) Token: 0x06000AD7 RID: 2775 RVA: 0x000249CD File Offset: 0x00022BCD
		[XmlAttribute("Id")]
		[Bindable(true)]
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

		// Token: 0x17000383 RID: 899
		// (get) Token: 0x06000AD8 RID: 2776 RVA: 0x000249E4 File Offset: 0x00022BE4
		// (set) Token: 0x06000AD9 RID: 2777 RVA: 0x00024A01 File Offset: 0x00022C01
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

		// Token: 0x17000384 RID: 900
		// (get) Token: 0x06000ADA RID: 2778 RVA: 0x00024A14 File Offset: 0x00022C14
		// (set) Token: 0x06000ADB RID: 2779 RVA: 0x00024A31 File Offset: 0x00022C31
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

		// Token: 0x17000385 RID: 901
		// (get) Token: 0x06000ADC RID: 2780 RVA: 0x00024A44 File Offset: 0x00022C44
		// (set) Token: 0x06000ADD RID: 2781 RVA: 0x00024A61 File Offset: 0x00022C61
		[XmlAttribute("MotaThem")]
		[Bindable(true)]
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

		// Token: 0x17000386 RID: 902
		// (get) Token: 0x06000ADE RID: 2782 RVA: 0x00024A74 File Offset: 0x00022C74
		// (set) Token: 0x06000ADF RID: 2783 RVA: 0x00024A91 File Offset: 0x00022C91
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

		// Token: 0x17000387 RID: 903
		// (get) Token: 0x06000AE0 RID: 2784 RVA: 0x00024AA4 File Offset: 0x00022CA4
		// (set) Token: 0x06000AE1 RID: 2785 RVA: 0x00024AC1 File Offset: 0x00022CC1
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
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

		// Token: 0x17000388 RID: 904
		// (get) Token: 0x06000AE2 RID: 2786 RVA: 0x00024AD8 File Offset: 0x00022CD8
		// (set) Token: 0x06000AE3 RID: 2787 RVA: 0x00024AF5 File Offset: 0x00022CF5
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

		// Token: 0x17000389 RID: 905
		// (get) Token: 0x06000AE4 RID: 2788 RVA: 0x00024B08 File Offset: 0x00022D08
		// (set) Token: 0x06000AE5 RID: 2789 RVA: 0x00024B25 File Offset: 0x00022D25
		[Bindable(true)]
		[XmlAttribute("NgaySua")]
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

		// Token: 0x1700038A RID: 906
		// (get) Token: 0x06000AE6 RID: 2790 RVA: 0x00024B3C File Offset: 0x00022D3C
		// (set) Token: 0x06000AE7 RID: 2791 RVA: 0x00024B59 File Offset: 0x00022D59
		[Bindable(true)]
		[XmlAttribute("MaLoainhom")]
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

		// Token: 0x1700038B RID: 907
		// (get) Token: 0x06000AE8 RID: 2792 RVA: 0x00024B6C File Offset: 0x00022D6C
		// (set) Token: 0x06000AE9 RID: 2793 RVA: 0x00024B89 File Offset: 0x00022D89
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

		// Token: 0x06000AEA RID: 2794 RVA: 0x00024BA0 File Offset: 0x00022DA0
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

		// Token: 0x06000AEB RID: 2795 RVA: 0x00024C40 File Offset: 0x00022E40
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

		// Token: 0x1700038C RID: 908
		// (get) Token: 0x06000AEC RID: 2796 RVA: 0x00024CF4 File Offset: 0x00022EF4
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return DmucNhomcanlamsang.Schema.Columns[0];
			}
		}

		// Token: 0x1700038D RID: 909
		// (get) Token: 0x06000AED RID: 2797 RVA: 0x00024D18 File Offset: 0x00022F18
		public static TableSchema.TableColumn MaNhomColumn
		{
			get
			{
				return DmucNhomcanlamsang.Schema.Columns[1];
			}
		}

		// Token: 0x1700038E RID: 910
		// (get) Token: 0x06000AEE RID: 2798 RVA: 0x00024D3C File Offset: 0x00022F3C
		public static TableSchema.TableColumn TenNhomColumn
		{
			get
			{
				return DmucNhomcanlamsang.Schema.Columns[2];
			}
		}

		// Token: 0x1700038F RID: 911
		// (get) Token: 0x06000AEF RID: 2799 RVA: 0x00024D60 File Offset: 0x00022F60
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return DmucNhomcanlamsang.Schema.Columns[3];
			}
		}

		// Token: 0x17000390 RID: 912
		// (get) Token: 0x06000AF0 RID: 2800 RVA: 0x00024D84 File Offset: 0x00022F84
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return DmucNhomcanlamsang.Schema.Columns[4];
			}
		}

		// Token: 0x17000391 RID: 913
		// (get) Token: 0x06000AF1 RID: 2801 RVA: 0x00024DA8 File Offset: 0x00022FA8
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return DmucNhomcanlamsang.Schema.Columns[5];
			}
		}

		// Token: 0x17000392 RID: 914
		// (get) Token: 0x06000AF2 RID: 2802 RVA: 0x00024DCC File Offset: 0x00022FCC
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return DmucNhomcanlamsang.Schema.Columns[6];
			}
		}

		// Token: 0x17000393 RID: 915
		// (get) Token: 0x06000AF3 RID: 2803 RVA: 0x00024DF0 File Offset: 0x00022FF0
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return DmucNhomcanlamsang.Schema.Columns[7];
			}
		}

		// Token: 0x17000394 RID: 916
		// (get) Token: 0x06000AF4 RID: 2804 RVA: 0x00024E14 File Offset: 0x00023014
		public static TableSchema.TableColumn MaLoainhomColumn
		{
			get
			{
				return DmucNhomcanlamsang.Schema.Columns[8];
			}
		}

		// Token: 0x17000395 RID: 917
		// (get) Token: 0x06000AF5 RID: 2805 RVA: 0x00024E38 File Offset: 0x00023038
		public static TableSchema.TableColumn LoaiNhomColumn
		{
			get
			{
				return DmucNhomcanlamsang.Schema.Columns[9];
			}
		}

		// Token: 0x06000AF6 RID: 2806 RVA: 0x00024E5C File Offset: 0x0002305C
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06000AF7 RID: 2807 RVA: 0x00024E74 File Offset: 0x00023074
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06000AF8 RID: 2808 RVA: 0x00024E8C File Offset: 0x0002308C
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06000AF9 RID: 2809 RVA: 0x00024E94 File Offset: 0x00023094
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000AFA RID: 2810 RVA: 0x00024E9D File Offset: 0x0002309D
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000AFB RID: 2811 RVA: 0x00024EA6 File Offset: 0x000230A6
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000AFC RID: 2812 RVA: 0x00024EB0 File Offset: 0x000230B0
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06000AFD RID: 2813 RVA: 0x00024EC8 File Offset: 0x000230C8
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06000AFE RID: 2814 RVA: 0x00024EE0 File Offset: 0x000230E0
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06000AFF RID: 2815 RVA: 0x00024EF8 File Offset: 0x000230F8
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06000B00 RID: 2816 RVA: 0x00024F10 File Offset: 0x00023110
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06000B01 RID: 2817 RVA: 0x00024F28 File Offset: 0x00023128
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06000B02 RID: 2818 RVA: 0x00024F3F File Offset: 0x0002313F
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06000B03 RID: 2819 RVA: 0x00024F47 File Offset: 0x00023147
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06000B04 RID: 2820 RVA: 0x00024F4F File Offset: 0x0002314F
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06000B05 RID: 2821 RVA: 0x00024F58 File Offset: 0x00023158
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06000B06 RID: 2822 RVA: 0x00024F70 File Offset: 0x00023170
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06000B07 RID: 2823 RVA: 0x00024F88 File Offset: 0x00023188
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06000B08 RID: 2824 RVA: 0x00024FA0 File Offset: 0x000231A0
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06000B09 RID: 2825 RVA: 0x00024FB7 File Offset: 0x000231B7
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06000B0A RID: 2826 RVA: 0x00024FC4 File Offset: 0x000231C4
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06000B0B RID: 2827 RVA: 0x00024FDC File Offset: 0x000231DC
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06000B0C RID: 2828 RVA: 0x00024FF4 File Offset: 0x000231F4
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06000B0D RID: 2829 RVA: 0x0002500C File Offset: 0x0002320C
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06000B0E RID: 2830 RVA: 0x00025024 File Offset: 0x00023224
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06000B0F RID: 2831 RVA: 0x0002503C File Offset: 0x0002323C
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06000B10 RID: 2832 RVA: 0x00025048 File Offset: 0x00023248
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06000B11 RID: 2833 RVA: 0x0002505F File Offset: 0x0002325F
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06000B12 RID: 2834 RVA: 0x00025068 File Offset: 0x00023268
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06000B13 RID: 2835 RVA: 0x00025074 File Offset: 0x00023274
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06000B14 RID: 2836 RVA: 0x0002508B File Offset: 0x0002328B
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06000B15 RID: 2837 RVA: 0x00025093 File Offset: 0x00023293
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06000B16 RID: 2838 RVA: 0x0002509B File Offset: 0x0002329B
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06000B17 RID: 2839 RVA: 0x000250A4 File Offset: 0x000232A4
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06000B18 RID: 2840 RVA: 0x000250BB File Offset: 0x000232BB
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06000B19 RID: 2841 RVA: 0x000250C4 File Offset: 0x000232C4
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06000B1A RID: 2842 RVA: 0x000250DB File Offset: 0x000232DB
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06000B1B RID: 2843 RVA: 0x000250E4 File Offset: 0x000232E4
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06000B1C RID: 2844 RVA: 0x000250FC File Offset: 0x000232FC
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06000B1D RID: 2845 RVA: 0x00025114 File Offset: 0x00023314
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000070 RID: 112
		public struct Columns
		{
			// Token: 0x04000257 RID: 599
			public static string Id = "Id";

			// Token: 0x04000258 RID: 600
			public static string MaNhom = "ma_nhom";

			// Token: 0x04000259 RID: 601
			public static string TenNhom = "ten_nhom";

			// Token: 0x0400025A RID: 602
			public static string MotaThem = "mota_them";

			// Token: 0x0400025B RID: 603
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x0400025C RID: 604
			public static string NgayTao = "ngay_tao";

			// Token: 0x0400025D RID: 605
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x0400025E RID: 606
			public static string NgaySua = "ngay_sua";

			// Token: 0x0400025F RID: 607
			public static string MaLoainhom = "ma_loainhom";

			// Token: 0x04000260 RID: 608
			public static string LoaiNhom = "loai_nhom";
		}
	}
}
