using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200016B RID: 363
	[Serializable]
	public class NghiomMau : ActiveRecord<NghiomMau>, IActiveRecord, IRecordBase
	{
		// Token: 0x0600317D RID: 12669 RVA: 0x000BD798 File Offset: 0x000BB998
		public NghiomMau()
		{
			NghiomMau.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x0600317E RID: 12670 RVA: 0x000BD7B7 File Offset: 0x000BB9B7
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x0600317F RID: 12671 RVA: 0x000BD7C4 File Offset: 0x000BB9C4
		public NghiomMau(bool useDatabaseDefaults)
		{
			NghiomMau.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06003180 RID: 12672 RVA: 0x000BD7F6 File Offset: 0x000BB9F6
		public NghiomMau(object keyID)
		{
			NghiomMau.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06003181 RID: 12673 RVA: 0x000BD816 File Offset: 0x000BBA16
		public NghiomMau(string columnName, object columnValue)
		{
			NghiomMau.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06003182 RID: 12674 RVA: 0x000BD837 File Offset: 0x000BBA37
		protected static void SetSQLProps()
		{
			NghiomMau.GetTableSchema();
		}

		// Token: 0x06003183 RID: 12675 RVA: 0x000BD840 File Offset: 0x000BBA40
		public static Query CreateQuery()
		{
			return new Query(NghiomMau.Schema);
		}

		// Token: 0x1700136C RID: 4972
		// (get) Token: 0x06003184 RID: 12676 RVA: 0x000BD85C File Offset: 0x000BBA5C
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<NghiomMau>.BaseSchema == null)
				{
					NghiomMau.SetSQLProps();
				}
				return RecordBase<NghiomMau>.BaseSchema;
			}
		}

		// Token: 0x06003185 RID: 12677 RVA: 0x000BD888 File Offset: 0x000BBA88
		private static void GetTableSchema()
		{
			if (!RecordBase<NghiomMau>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("nghiom_mau", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_mau";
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
				tableColumn2.ColumnName = "mau_nghiom";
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
				tableColumn3.ColumnName = "ki_hieu";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 20;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = true;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "ma_quyen";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 20;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = true;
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
				tableColumn5.IsNullable = true;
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
				tableColumn6.IsNullable = true;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "ngay_batdau";
				tableColumn7.DataType = DbType.DateTime;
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
				tableColumn8.ColumnName = "ngay_ketthuc";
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
				tableColumn9.ColumnName = "trang_thai";
				tableColumn9.DataType = DbType.Int16;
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
				tableColumn10.ColumnName = "nguoi_tao";
				tableColumn10.DataType = DbType.String;
				tableColumn10.MaxLength = 20;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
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
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "nguoi_sua";
				tableColumn12.DataType = DbType.String;
				tableColumn12.MaxLength = 20;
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
				RecordBase<NghiomMau>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("nghiom_mau", table);
			}
		}

		// Token: 0x1700136D RID: 4973
		// (get) Token: 0x06003186 RID: 12678 RVA: 0x000BDF30 File Offset: 0x000BC130
		// (set) Token: 0x06003187 RID: 12679 RVA: 0x000BDF4D File Offset: 0x000BC14D
		[XmlAttribute("IdMau")]
		[Bindable(true)]
		public int IdMau
		{
			get
			{
				return base.GetColumnValue<int>(NghiomMau.Columns.IdMau);
			}
			set
			{
				base.SetColumnValue(NghiomMau.Columns.IdMau, value);
			}
		}

		// Token: 0x1700136E RID: 4974
		// (get) Token: 0x06003188 RID: 12680 RVA: 0x000BDF64 File Offset: 0x000BC164
		// (set) Token: 0x06003189 RID: 12681 RVA: 0x000BDF81 File Offset: 0x000BC181
		[Bindable(true)]
		[XmlAttribute("MauNghiom")]
		public string MauNghiom
		{
			get
			{
				return base.GetColumnValue<string>(NghiomMau.Columns.MauNghiom);
			}
			set
			{
				base.SetColumnValue(NghiomMau.Columns.MauNghiom, value);
			}
		}

		// Token: 0x1700136F RID: 4975
		// (get) Token: 0x0600318A RID: 12682 RVA: 0x000BDF94 File Offset: 0x000BC194
		// (set) Token: 0x0600318B RID: 12683 RVA: 0x000BDFB1 File Offset: 0x000BC1B1
		[Bindable(true)]
		[XmlAttribute("KiHieu")]
		public string KiHieu
		{
			get
			{
				return base.GetColumnValue<string>(NghiomMau.Columns.KiHieu);
			}
			set
			{
				base.SetColumnValue(NghiomMau.Columns.KiHieu, value);
			}
		}

		// Token: 0x17001370 RID: 4976
		// (get) Token: 0x0600318C RID: 12684 RVA: 0x000BDFC4 File Offset: 0x000BC1C4
		// (set) Token: 0x0600318D RID: 12685 RVA: 0x000BDFE1 File Offset: 0x000BC1E1
		[Bindable(true)]
		[XmlAttribute("MaQuyen")]
		public string MaQuyen
		{
			get
			{
				return base.GetColumnValue<string>(NghiomMau.Columns.MaQuyen);
			}
			set
			{
				base.SetColumnValue(NghiomMau.Columns.MaQuyen, value);
			}
		}

		// Token: 0x17001371 RID: 4977
		// (get) Token: 0x0600318E RID: 12686 RVA: 0x000BDFF4 File Offset: 0x000BC1F4
		// (set) Token: 0x0600318F RID: 12687 RVA: 0x000BE011 File Offset: 0x000BC211
		[XmlAttribute("SerieDau")]
		[Bindable(true)]
		public string SerieDau
		{
			get
			{
				return base.GetColumnValue<string>(NghiomMau.Columns.SerieDau);
			}
			set
			{
				base.SetColumnValue(NghiomMau.Columns.SerieDau, value);
			}
		}

		// Token: 0x17001372 RID: 4978
		// (get) Token: 0x06003190 RID: 12688 RVA: 0x000BE024 File Offset: 0x000BC224
		// (set) Token: 0x06003191 RID: 12689 RVA: 0x000BE041 File Offset: 0x000BC241
		[Bindable(true)]
		[XmlAttribute("SerieCuoi")]
		public string SerieCuoi
		{
			get
			{
				return base.GetColumnValue<string>(NghiomMau.Columns.SerieCuoi);
			}
			set
			{
				base.SetColumnValue(NghiomMau.Columns.SerieCuoi, value);
			}
		}

		// Token: 0x17001373 RID: 4979
		// (get) Token: 0x06003192 RID: 12690 RVA: 0x000BE054 File Offset: 0x000BC254
		// (set) Token: 0x06003193 RID: 12691 RVA: 0x000BE071 File Offset: 0x000BC271
		[Bindable(true)]
		[XmlAttribute("NgayBatdau")]
		public DateTime? NgayBatdau
		{
			get
			{
				return base.GetColumnValue<DateTime?>(NghiomMau.Columns.NgayBatdau);
			}
			set
			{
				base.SetColumnValue(NghiomMau.Columns.NgayBatdau, value);
			}
		}

		// Token: 0x17001374 RID: 4980
		// (get) Token: 0x06003194 RID: 12692 RVA: 0x000BE088 File Offset: 0x000BC288
		// (set) Token: 0x06003195 RID: 12693 RVA: 0x000BE0A5 File Offset: 0x000BC2A5
		[XmlAttribute("NgayKetthuc")]
		[Bindable(true)]
		public DateTime? NgayKetthuc
		{
			get
			{
				return base.GetColumnValue<DateTime?>(NghiomMau.Columns.NgayKetthuc);
			}
			set
			{
				base.SetColumnValue(NghiomMau.Columns.NgayKetthuc, value);
			}
		}

		// Token: 0x17001375 RID: 4981
		// (get) Token: 0x06003196 RID: 12694 RVA: 0x000BE0BC File Offset: 0x000BC2BC
		// (set) Token: 0x06003197 RID: 12695 RVA: 0x000BE0D9 File Offset: 0x000BC2D9
		[Bindable(true)]
		[XmlAttribute("TrangThai")]
		public short? TrangThai
		{
			get
			{
				return base.GetColumnValue<short?>(NghiomMau.Columns.TrangThai);
			}
			set
			{
				base.SetColumnValue(NghiomMau.Columns.TrangThai, value);
			}
		}

		// Token: 0x17001376 RID: 4982
		// (get) Token: 0x06003198 RID: 12696 RVA: 0x000BE0F0 File Offset: 0x000BC2F0
		// (set) Token: 0x06003199 RID: 12697 RVA: 0x000BE10D File Offset: 0x000BC30D
		[Bindable(true)]
		[XmlAttribute("NguoiTao")]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(NghiomMau.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(NghiomMau.Columns.NguoiTao, value);
			}
		}

		// Token: 0x17001377 RID: 4983
		// (get) Token: 0x0600319A RID: 12698 RVA: 0x000BE120 File Offset: 0x000BC320
		// (set) Token: 0x0600319B RID: 12699 RVA: 0x000BE13D File Offset: 0x000BC33D
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
		public DateTime? NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(NghiomMau.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(NghiomMau.Columns.NgayTao, value);
			}
		}

		// Token: 0x17001378 RID: 4984
		// (get) Token: 0x0600319C RID: 12700 RVA: 0x000BE154 File Offset: 0x000BC354
		// (set) Token: 0x0600319D RID: 12701 RVA: 0x000BE171 File Offset: 0x000BC371
		[Bindable(true)]
		[XmlAttribute("NguoiSua")]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(NghiomMau.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(NghiomMau.Columns.NguoiSua, value);
			}
		}

		// Token: 0x17001379 RID: 4985
		// (get) Token: 0x0600319E RID: 12702 RVA: 0x000BE184 File Offset: 0x000BC384
		// (set) Token: 0x0600319F RID: 12703 RVA: 0x000BE1A1 File Offset: 0x000BC3A1
		[XmlAttribute("NgaySua")]
		[Bindable(true)]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(NghiomMau.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(NghiomMau.Columns.NgaySua, value);
			}
		}

		// Token: 0x060031A0 RID: 12704 RVA: 0x000BE1B8 File Offset: 0x000BC3B8
		public static void Insert(string varMauNghiom, string varKiHieu, string varMaQuyen, string varSerieDau, string varSerieCuoi, DateTime? varNgayBatdau, DateTime? varNgayKetthuc, short? varTrangThai, string varNguoiTao, DateTime? varNgayTao, string varNguoiSua, DateTime? varNgaySua)
		{
			NghiomMau nghiomMau = new NghiomMau();
			nghiomMau.MauNghiom = varMauNghiom;
			nghiomMau.KiHieu = varKiHieu;
			nghiomMau.MaQuyen = varMaQuyen;
			nghiomMau.SerieDau = varSerieDau;
			nghiomMau.SerieCuoi = varSerieCuoi;
			nghiomMau.NgayBatdau = varNgayBatdau;
			nghiomMau.NgayKetthuc = varNgayKetthuc;
			nghiomMau.TrangThai = varTrangThai;
			nghiomMau.NguoiTao = varNguoiTao;
			nghiomMau.NgayTao = varNgayTao;
			nghiomMau.NguoiSua = varNguoiSua;
			nghiomMau.NgaySua = varNgaySua;
			if (HttpContext.Current != null)
			{
				nghiomMau.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				nghiomMau.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x060031A1 RID: 12705 RVA: 0x000BE274 File Offset: 0x000BC474
		public static void Update(int varIdMau, string varMauNghiom, string varKiHieu, string varMaQuyen, string varSerieDau, string varSerieCuoi, DateTime? varNgayBatdau, DateTime? varNgayKetthuc, short? varTrangThai, string varNguoiTao, DateTime? varNgayTao, string varNguoiSua, DateTime? varNgaySua)
		{
			NghiomMau nghiomMau = new NghiomMau();
			nghiomMau.IdMau = varIdMau;
			nghiomMau.MauNghiom = varMauNghiom;
			nghiomMau.KiHieu = varKiHieu;
			nghiomMau.MaQuyen = varMaQuyen;
			nghiomMau.SerieDau = varSerieDau;
			nghiomMau.SerieCuoi = varSerieCuoi;
			nghiomMau.NgayBatdau = varNgayBatdau;
			nghiomMau.NgayKetthuc = varNgayKetthuc;
			nghiomMau.TrangThai = varTrangThai;
			nghiomMau.NguoiTao = varNguoiTao;
			nghiomMau.NgayTao = varNgayTao;
			nghiomMau.NguoiSua = varNguoiSua;
			nghiomMau.NgaySua = varNgaySua;
			nghiomMau.IsNew = false;
			if (HttpContext.Current != null)
			{
				nghiomMau.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				nghiomMau.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x1700137A RID: 4986
		// (get) Token: 0x060031A2 RID: 12706 RVA: 0x000BE340 File Offset: 0x000BC540
		public static TableSchema.TableColumn IdMauColumn
		{
			get
			{
				return NghiomMau.Schema.Columns[0];
			}
		}

		// Token: 0x1700137B RID: 4987
		// (get) Token: 0x060031A3 RID: 12707 RVA: 0x000BE364 File Offset: 0x000BC564
		public static TableSchema.TableColumn MauNghiomColumn
		{
			get
			{
				return NghiomMau.Schema.Columns[1];
			}
		}

		// Token: 0x1700137C RID: 4988
		// (get) Token: 0x060031A4 RID: 12708 RVA: 0x000BE388 File Offset: 0x000BC588
		public static TableSchema.TableColumn KiHieuColumn
		{
			get
			{
				return NghiomMau.Schema.Columns[2];
			}
		}

		// Token: 0x1700137D RID: 4989
		// (get) Token: 0x060031A5 RID: 12709 RVA: 0x000BE3AC File Offset: 0x000BC5AC
		public static TableSchema.TableColumn MaQuyenColumn
		{
			get
			{
				return NghiomMau.Schema.Columns[3];
			}
		}

		// Token: 0x1700137E RID: 4990
		// (get) Token: 0x060031A6 RID: 12710 RVA: 0x000BE3D0 File Offset: 0x000BC5D0
		public static TableSchema.TableColumn SerieDauColumn
		{
			get
			{
				return NghiomMau.Schema.Columns[4];
			}
		}

		// Token: 0x1700137F RID: 4991
		// (get) Token: 0x060031A7 RID: 12711 RVA: 0x000BE3F4 File Offset: 0x000BC5F4
		public static TableSchema.TableColumn SerieCuoiColumn
		{
			get
			{
				return NghiomMau.Schema.Columns[5];
			}
		}

		// Token: 0x17001380 RID: 4992
		// (get) Token: 0x060031A8 RID: 12712 RVA: 0x000BE418 File Offset: 0x000BC618
		public static TableSchema.TableColumn NgayBatdauColumn
		{
			get
			{
				return NghiomMau.Schema.Columns[6];
			}
		}

		// Token: 0x17001381 RID: 4993
		// (get) Token: 0x060031A9 RID: 12713 RVA: 0x000BE43C File Offset: 0x000BC63C
		public static TableSchema.TableColumn NgayKetthucColumn
		{
			get
			{
				return NghiomMau.Schema.Columns[7];
			}
		}

		// Token: 0x17001382 RID: 4994
		// (get) Token: 0x060031AA RID: 12714 RVA: 0x000BE460 File Offset: 0x000BC660
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return NghiomMau.Schema.Columns[8];
			}
		}

		// Token: 0x17001383 RID: 4995
		// (get) Token: 0x060031AB RID: 12715 RVA: 0x000BE484 File Offset: 0x000BC684
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return NghiomMau.Schema.Columns[9];
			}
		}

		// Token: 0x17001384 RID: 4996
		// (get) Token: 0x060031AC RID: 12716 RVA: 0x000BE4A8 File Offset: 0x000BC6A8
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return NghiomMau.Schema.Columns[10];
			}
		}

		// Token: 0x17001385 RID: 4997
		// (get) Token: 0x060031AD RID: 12717 RVA: 0x000BE4CC File Offset: 0x000BC6CC
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return NghiomMau.Schema.Columns[11];
			}
		}

		// Token: 0x17001386 RID: 4998
		// (get) Token: 0x060031AE RID: 12718 RVA: 0x000BE4F0 File Offset: 0x000BC6F0
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return NghiomMau.Schema.Columns[12];
			}
		}

		// Token: 0x060031AF RID: 12719 RVA: 0x000BE514 File Offset: 0x000BC714
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060031B0 RID: 12720 RVA: 0x000BE52C File Offset: 0x000BC72C
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060031B1 RID: 12721 RVA: 0x000BE544 File Offset: 0x000BC744
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060031B2 RID: 12722 RVA: 0x000BE54C File Offset: 0x000BC74C
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060031B3 RID: 12723 RVA: 0x000BE555 File Offset: 0x000BC755
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060031B4 RID: 12724 RVA: 0x000BE55E File Offset: 0x000BC75E
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060031B5 RID: 12725 RVA: 0x000BE568 File Offset: 0x000BC768
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060031B6 RID: 12726 RVA: 0x000BE580 File Offset: 0x000BC780
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060031B7 RID: 12727 RVA: 0x000BE598 File Offset: 0x000BC798
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060031B8 RID: 12728 RVA: 0x000BE5B0 File Offset: 0x000BC7B0
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060031B9 RID: 12729 RVA: 0x000BE5C8 File Offset: 0x000BC7C8
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060031BA RID: 12730 RVA: 0x000BE5E0 File Offset: 0x000BC7E0
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060031BB RID: 12731 RVA: 0x000BE5F7 File Offset: 0x000BC7F7
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060031BC RID: 12732 RVA: 0x000BE5FF File Offset: 0x000BC7FF
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060031BD RID: 12733 RVA: 0x000BE607 File Offset: 0x000BC807
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060031BE RID: 12734 RVA: 0x000BE610 File Offset: 0x000BC810
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060031BF RID: 12735 RVA: 0x000BE628 File Offset: 0x000BC828
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060031C0 RID: 12736 RVA: 0x000BE640 File Offset: 0x000BC840
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060031C1 RID: 12737 RVA: 0x000BE658 File Offset: 0x000BC858
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060031C2 RID: 12738 RVA: 0x000BE66F File Offset: 0x000BC86F
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060031C3 RID: 12739 RVA: 0x000BE67C File Offset: 0x000BC87C
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060031C4 RID: 12740 RVA: 0x000BE694 File Offset: 0x000BC894
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060031C5 RID: 12741 RVA: 0x000BE6AC File Offset: 0x000BC8AC
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060031C6 RID: 12742 RVA: 0x000BE6C4 File Offset: 0x000BC8C4
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060031C7 RID: 12743 RVA: 0x000BE6DC File Offset: 0x000BC8DC
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060031C8 RID: 12744 RVA: 0x000BE6F4 File Offset: 0x000BC8F4
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060031C9 RID: 12745 RVA: 0x000BE700 File Offset: 0x000BC900
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060031CA RID: 12746 RVA: 0x000BE717 File Offset: 0x000BC917
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060031CB RID: 12747 RVA: 0x000BE720 File Offset: 0x000BC920
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060031CC RID: 12748 RVA: 0x000BE72C File Offset: 0x000BC92C
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060031CD RID: 12749 RVA: 0x000BE743 File Offset: 0x000BC943
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060031CE RID: 12750 RVA: 0x000BE74B File Offset: 0x000BC94B
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060031CF RID: 12751 RVA: 0x000BE753 File Offset: 0x000BC953
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060031D0 RID: 12752 RVA: 0x000BE75C File Offset: 0x000BC95C
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060031D1 RID: 12753 RVA: 0x000BE773 File Offset: 0x000BC973
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x060031D2 RID: 12754 RVA: 0x000BE77C File Offset: 0x000BC97C
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060031D3 RID: 12755 RVA: 0x000BE793 File Offset: 0x000BC993
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x060031D4 RID: 12756 RVA: 0x000BE79C File Offset: 0x000BC99C
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060031D5 RID: 12757 RVA: 0x000BE7B4 File Offset: 0x000BC9B4
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060031D6 RID: 12758 RVA: 0x000BE7CC File Offset: 0x000BC9CC
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x0200016C RID: 364
		public struct Columns
		{
			// Token: 0x04000A8B RID: 2699
			public static string IdMau = "id_mau";

			// Token: 0x04000A8C RID: 2700
			public static string MauNghiom = "mau_nghiom";

			// Token: 0x04000A8D RID: 2701
			public static string KiHieu = "ki_hieu";

			// Token: 0x04000A8E RID: 2702
			public static string MaQuyen = "ma_quyen";

			// Token: 0x04000A8F RID: 2703
			public static string SerieDau = "serie_dau";

			// Token: 0x04000A90 RID: 2704
			public static string SerieCuoi = "serie_cuoi";

			// Token: 0x04000A91 RID: 2705
			public static string NgayBatdau = "ngay_batdau";

			// Token: 0x04000A92 RID: 2706
			public static string NgayKetthuc = "ngay_ketthuc";

			// Token: 0x04000A93 RID: 2707
			public static string TrangThai = "trang_thai";

			// Token: 0x04000A94 RID: 2708
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000A95 RID: 2709
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000A96 RID: 2710
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000A97 RID: 2711
			public static string NgaySua = "ngay_sua";
		}
	}
}
