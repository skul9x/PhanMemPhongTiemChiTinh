using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000113 RID: 275
	[Serializable]
	public class NoitruTamung : ActiveRecord<NoitruTamung>, IActiveRecord, IRecordBase
	{
		// Token: 0x060023E9 RID: 9193 RVA: 0x000884C0 File Offset: 0x000866C0
		public NoitruTamung()
		{
			NoitruTamung.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060023EA RID: 9194 RVA: 0x000884DF File Offset: 0x000866DF
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060023EB RID: 9195 RVA: 0x000884EC File Offset: 0x000866EC
		public NoitruTamung(bool useDatabaseDefaults)
		{
			NoitruTamung.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060023EC RID: 9196 RVA: 0x0008851E File Offset: 0x0008671E
		public NoitruTamung(object keyID)
		{
			NoitruTamung.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060023ED RID: 9197 RVA: 0x0008853E File Offset: 0x0008673E
		public NoitruTamung(string columnName, object columnValue)
		{
			NoitruTamung.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060023EE RID: 9198 RVA: 0x0008855F File Offset: 0x0008675F
		protected static void SetSQLProps()
		{
			NoitruTamung.GetTableSchema();
		}

		// Token: 0x060023EF RID: 9199 RVA: 0x00088568 File Offset: 0x00086768
		public static Query CreateQuery()
		{
			return new Query(NoitruTamung.Schema);
		}

		// Token: 0x17000DC0 RID: 3520
		// (get) Token: 0x060023F0 RID: 9200 RVA: 0x00088584 File Offset: 0x00086784
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<NoitruTamung>.BaseSchema == null)
				{
					NoitruTamung.SetSQLProps();
				}
				return RecordBase<NoitruTamung>.BaseSchema;
			}
		}

		// Token: 0x060023F1 RID: 9201 RVA: 0x000885B0 File Offset: 0x000867B0
		private static void GetTableSchema()
		{
			if (!RecordBase<NoitruTamung>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("noitru_tamung", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id";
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
				tableColumn4.ColumnName = "so_tien";
				tableColumn4.DataType = DbType.Decimal;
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
				tableColumn5.ColumnName = "trang_thai";
				tableColumn5.DataType = DbType.Byte;
				tableColumn5.MaxLength = 0;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = false;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "((0))";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "ngay_tamung";
				tableColumn6.DataType = DbType.DateTime;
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
				tableColumn7.ColumnName = "kieu_tamung";
				tableColumn7.DataType = DbType.Byte;
				tableColumn7.MaxLength = 0;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "((0))";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "mota_them";
				tableColumn8.DataType = DbType.String;
				tableColumn8.MaxLength = 255;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = true;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "id_tnv";
				tableColumn9.DataType = DbType.Int32;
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
				tableColumn10.ColumnName = "nguoi_sua";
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
				tableColumn11.ColumnName = "ngay_sua";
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
				tableColumn12.ColumnName = "nguoi_tao";
				tableColumn12.DataType = DbType.String;
				tableColumn12.MaxLength = 20;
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
				tableColumn13.DefaultSetting = "(getdate())";
				tableColumn13.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "id_khoanoitru";
				tableColumn14.DataType = DbType.Int16;
				tableColumn14.MaxLength = 0;
				tableColumn14.AutoIncrement = false;
				tableColumn14.IsNullable = true;
				tableColumn14.IsPrimaryKey = false;
				tableColumn14.IsForeignKey = false;
				tableColumn14.IsReadOnly = false;
				tableColumn14.DefaultSetting = "";
				tableColumn14.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn14);
				TableSchema.TableColumn tableColumn15 = new TableSchema.TableColumn(table);
				tableColumn15.ColumnName = "id_buonggiuong";
				tableColumn15.DataType = DbType.Int64;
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
				tableColumn16.ColumnName = "id_buong";
				tableColumn16.DataType = DbType.Int32;
				tableColumn16.MaxLength = 0;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = true;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				tableColumn16.DefaultSetting = "";
				tableColumn16.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "id_giuong";
				tableColumn17.DataType = DbType.Int32;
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
				tableColumn18.ColumnName = "noitru";
				tableColumn18.DataType = DbType.Byte;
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
				tableColumn19.ColumnName = "id_tamung";
				tableColumn19.DataType = DbType.Int64;
				tableColumn19.MaxLength = 0;
				tableColumn19.AutoIncrement = false;
				tableColumn19.IsNullable = true;
				tableColumn19.IsPrimaryKey = false;
				tableColumn19.IsForeignKey = false;
				tableColumn19.IsReadOnly = false;
				tableColumn19.DefaultSetting = "((-1))";
				tableColumn19.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn19);
				RecordBase<NoitruTamung>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("noitru_tamung", table);
			}
		}

		// Token: 0x17000DC1 RID: 3521
		// (get) Token: 0x060023F2 RID: 9202 RVA: 0x00088F44 File Offset: 0x00087144
		// (set) Token: 0x060023F3 RID: 9203 RVA: 0x00088F61 File Offset: 0x00087161
		[XmlAttribute("Id")]
		[Bindable(true)]
		public long Id
		{
			get
			{
				return base.GetColumnValue<long>(NoitruTamung.Columns.Id);
			}
			set
			{
				base.SetColumnValue(NoitruTamung.Columns.Id, value);
			}
		}

		// Token: 0x17000DC2 RID: 3522
		// (get) Token: 0x060023F4 RID: 9204 RVA: 0x00088F78 File Offset: 0x00087178
		// (set) Token: 0x060023F5 RID: 9205 RVA: 0x00088F95 File Offset: 0x00087195
		[XmlAttribute("IdBenhnhan")]
		[Bindable(true)]
		public long IdBenhnhan
		{
			get
			{
				return base.GetColumnValue<long>(NoitruTamung.Columns.IdBenhnhan);
			}
			set
			{
				base.SetColumnValue(NoitruTamung.Columns.IdBenhnhan, value);
			}
		}

		// Token: 0x17000DC3 RID: 3523
		// (get) Token: 0x060023F6 RID: 9206 RVA: 0x00088FAC File Offset: 0x000871AC
		// (set) Token: 0x060023F7 RID: 9207 RVA: 0x00088FC9 File Offset: 0x000871C9
		[Bindable(true)]
		[XmlAttribute("MaLuotkham")]
		public string MaLuotkham
		{
			get
			{
				return base.GetColumnValue<string>(NoitruTamung.Columns.MaLuotkham);
			}
			set
			{
				base.SetColumnValue(NoitruTamung.Columns.MaLuotkham, value);
			}
		}

		// Token: 0x17000DC4 RID: 3524
		// (get) Token: 0x060023F8 RID: 9208 RVA: 0x00088FDC File Offset: 0x000871DC
		// (set) Token: 0x060023F9 RID: 9209 RVA: 0x00088FF9 File Offset: 0x000871F9
		[Bindable(true)]
		[XmlAttribute("SoTien")]
		public decimal? SoTien
		{
			get
			{
				return base.GetColumnValue<decimal?>(NoitruTamung.Columns.SoTien);
			}
			set
			{
				base.SetColumnValue(NoitruTamung.Columns.SoTien, value);
			}
		}

		// Token: 0x17000DC5 RID: 3525
		// (get) Token: 0x060023FA RID: 9210 RVA: 0x00089010 File Offset: 0x00087210
		// (set) Token: 0x060023FB RID: 9211 RVA: 0x0008902D File Offset: 0x0008722D
		[Bindable(true)]
		[XmlAttribute("TrangThai")]
		public byte TrangThai
		{
			get
			{
				return base.GetColumnValue<byte>(NoitruTamung.Columns.TrangThai);
			}
			set
			{
				base.SetColumnValue(NoitruTamung.Columns.TrangThai, value);
			}
		}

		// Token: 0x17000DC6 RID: 3526
		// (get) Token: 0x060023FC RID: 9212 RVA: 0x00089044 File Offset: 0x00087244
		// (set) Token: 0x060023FD RID: 9213 RVA: 0x00089061 File Offset: 0x00087261
		[XmlAttribute("NgayTamung")]
		[Bindable(true)]
		public DateTime? NgayTamung
		{
			get
			{
				return base.GetColumnValue<DateTime?>(NoitruTamung.Columns.NgayTamung);
			}
			set
			{
				base.SetColumnValue(NoitruTamung.Columns.NgayTamung, value);
			}
		}

		// Token: 0x17000DC7 RID: 3527
		// (get) Token: 0x060023FE RID: 9214 RVA: 0x00089078 File Offset: 0x00087278
		// (set) Token: 0x060023FF RID: 9215 RVA: 0x00089095 File Offset: 0x00087295
		[XmlAttribute("KieuTamung")]
		[Bindable(true)]
		public byte? KieuTamung
		{
			get
			{
				return base.GetColumnValue<byte?>(NoitruTamung.Columns.KieuTamung);
			}
			set
			{
				base.SetColumnValue(NoitruTamung.Columns.KieuTamung, value);
			}
		}

		// Token: 0x17000DC8 RID: 3528
		// (get) Token: 0x06002400 RID: 9216 RVA: 0x000890AC File Offset: 0x000872AC
		// (set) Token: 0x06002401 RID: 9217 RVA: 0x000890C9 File Offset: 0x000872C9
		[Bindable(true)]
		[XmlAttribute("MotaThem")]
		public string MotaThem
		{
			get
			{
				return base.GetColumnValue<string>(NoitruTamung.Columns.MotaThem);
			}
			set
			{
				base.SetColumnValue(NoitruTamung.Columns.MotaThem, value);
			}
		}

		// Token: 0x17000DC9 RID: 3529
		// (get) Token: 0x06002402 RID: 9218 RVA: 0x000890DC File Offset: 0x000872DC
		// (set) Token: 0x06002403 RID: 9219 RVA: 0x000890F9 File Offset: 0x000872F9
		[XmlAttribute("IdTnv")]
		[Bindable(true)]
		public int? IdTnv
		{
			get
			{
				return base.GetColumnValue<int?>(NoitruTamung.Columns.IdTnv);
			}
			set
			{
				base.SetColumnValue(NoitruTamung.Columns.IdTnv, value);
			}
		}

		// Token: 0x17000DCA RID: 3530
		// (get) Token: 0x06002404 RID: 9220 RVA: 0x00089110 File Offset: 0x00087310
		// (set) Token: 0x06002405 RID: 9221 RVA: 0x0008912D File Offset: 0x0008732D
		[Bindable(true)]
		[XmlAttribute("NguoiSua")]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(NoitruTamung.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(NoitruTamung.Columns.NguoiSua, value);
			}
		}

		// Token: 0x17000DCB RID: 3531
		// (get) Token: 0x06002406 RID: 9222 RVA: 0x00089140 File Offset: 0x00087340
		// (set) Token: 0x06002407 RID: 9223 RVA: 0x0008915D File Offset: 0x0008735D
		[XmlAttribute("NgaySua")]
		[Bindable(true)]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(NoitruTamung.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(NoitruTamung.Columns.NgaySua, value);
			}
		}

		// Token: 0x17000DCC RID: 3532
		// (get) Token: 0x06002408 RID: 9224 RVA: 0x00089174 File Offset: 0x00087374
		// (set) Token: 0x06002409 RID: 9225 RVA: 0x00089191 File Offset: 0x00087391
		[Bindable(true)]
		[XmlAttribute("NguoiTao")]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(NoitruTamung.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(NoitruTamung.Columns.NguoiTao, value);
			}
		}

		// Token: 0x17000DCD RID: 3533
		// (get) Token: 0x0600240A RID: 9226 RVA: 0x000891A4 File Offset: 0x000873A4
		// (set) Token: 0x0600240B RID: 9227 RVA: 0x000891C1 File Offset: 0x000873C1
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
		public DateTime NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime>(NoitruTamung.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(NoitruTamung.Columns.NgayTao, value);
			}
		}

		// Token: 0x17000DCE RID: 3534
		// (get) Token: 0x0600240C RID: 9228 RVA: 0x000891D8 File Offset: 0x000873D8
		// (set) Token: 0x0600240D RID: 9229 RVA: 0x000891F5 File Offset: 0x000873F5
		[Bindable(true)]
		[XmlAttribute("IdKhoanoitru")]
		public short? IdKhoanoitru
		{
			get
			{
				return base.GetColumnValue<short?>(NoitruTamung.Columns.IdKhoanoitru);
			}
			set
			{
				base.SetColumnValue(NoitruTamung.Columns.IdKhoanoitru, value);
			}
		}

		// Token: 0x17000DCF RID: 3535
		// (get) Token: 0x0600240E RID: 9230 RVA: 0x0008920C File Offset: 0x0008740C
		// (set) Token: 0x0600240F RID: 9231 RVA: 0x00089229 File Offset: 0x00087429
		[XmlAttribute("IdBuonggiuong")]
		[Bindable(true)]
		public long? IdBuonggiuong
		{
			get
			{
				return base.GetColumnValue<long?>(NoitruTamung.Columns.IdBuonggiuong);
			}
			set
			{
				base.SetColumnValue(NoitruTamung.Columns.IdBuonggiuong, value);
			}
		}

		// Token: 0x17000DD0 RID: 3536
		// (get) Token: 0x06002410 RID: 9232 RVA: 0x00089240 File Offset: 0x00087440
		// (set) Token: 0x06002411 RID: 9233 RVA: 0x0008925D File Offset: 0x0008745D
		[Bindable(true)]
		[XmlAttribute("IdBuong")]
		public int? IdBuong
		{
			get
			{
				return base.GetColumnValue<int?>(NoitruTamung.Columns.IdBuong);
			}
			set
			{
				base.SetColumnValue(NoitruTamung.Columns.IdBuong, value);
			}
		}

		// Token: 0x17000DD1 RID: 3537
		// (get) Token: 0x06002412 RID: 9234 RVA: 0x00089274 File Offset: 0x00087474
		// (set) Token: 0x06002413 RID: 9235 RVA: 0x00089291 File Offset: 0x00087491
		[XmlAttribute("IdGiuong")]
		[Bindable(true)]
		public int? IdGiuong
		{
			get
			{
				return base.GetColumnValue<int?>(NoitruTamung.Columns.IdGiuong);
			}
			set
			{
				base.SetColumnValue(NoitruTamung.Columns.IdGiuong, value);
			}
		}

		// Token: 0x17000DD2 RID: 3538
		// (get) Token: 0x06002414 RID: 9236 RVA: 0x000892A8 File Offset: 0x000874A8
		// (set) Token: 0x06002415 RID: 9237 RVA: 0x000892C5 File Offset: 0x000874C5
		[XmlAttribute("Noitru")]
		[Bindable(true)]
		public byte? Noitru
		{
			get
			{
				return base.GetColumnValue<byte?>(NoitruTamung.Columns.Noitru);
			}
			set
			{
				base.SetColumnValue(NoitruTamung.Columns.Noitru, value);
			}
		}

		// Token: 0x17000DD3 RID: 3539
		// (get) Token: 0x06002416 RID: 9238 RVA: 0x000892DC File Offset: 0x000874DC
		// (set) Token: 0x06002417 RID: 9239 RVA: 0x000892F9 File Offset: 0x000874F9
		[Bindable(true)]
		[XmlAttribute("IdTamung")]
		public long? IdTamung
		{
			get
			{
				return base.GetColumnValue<long?>(NoitruTamung.Columns.IdTamung);
			}
			set
			{
				base.SetColumnValue(NoitruTamung.Columns.IdTamung, value);
			}
		}

		// Token: 0x06002418 RID: 9240 RVA: 0x00089310 File Offset: 0x00087510
		public static void Insert(long varIdBenhnhan, string varMaLuotkham, decimal? varSoTien, byte varTrangThai, DateTime? varNgayTamung, byte? varKieuTamung, string varMotaThem, int? varIdTnv, string varNguoiSua, DateTime? varNgaySua, string varNguoiTao, DateTime varNgayTao, short? varIdKhoanoitru, long? varIdBuonggiuong, int? varIdBuong, int? varIdGiuong, byte? varNoitru, long? varIdTamung)
		{
			NoitruTamung noitruTamung = new NoitruTamung();
			noitruTamung.IdBenhnhan = varIdBenhnhan;
			noitruTamung.MaLuotkham = varMaLuotkham;
			noitruTamung.SoTien = varSoTien;
			noitruTamung.TrangThai = varTrangThai;
			noitruTamung.NgayTamung = varNgayTamung;
			noitruTamung.KieuTamung = varKieuTamung;
			noitruTamung.MotaThem = varMotaThem;
			noitruTamung.IdTnv = varIdTnv;
			noitruTamung.NguoiSua = varNguoiSua;
			noitruTamung.NgaySua = varNgaySua;
			noitruTamung.NguoiTao = varNguoiTao;
			noitruTamung.NgayTao = varNgayTao;
			noitruTamung.IdKhoanoitru = varIdKhoanoitru;
			noitruTamung.IdBuonggiuong = varIdBuonggiuong;
			noitruTamung.IdBuong = varIdBuong;
			noitruTamung.IdGiuong = varIdGiuong;
			noitruTamung.Noitru = varNoitru;
			noitruTamung.IdTamung = varIdTamung;
			if (HttpContext.Current != null)
			{
				noitruTamung.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				noitruTamung.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06002419 RID: 9241 RVA: 0x00089404 File Offset: 0x00087604
		public static void Update(long varId, long varIdBenhnhan, string varMaLuotkham, decimal? varSoTien, byte varTrangThai, DateTime? varNgayTamung, byte? varKieuTamung, string varMotaThem, int? varIdTnv, string varNguoiSua, DateTime? varNgaySua, string varNguoiTao, DateTime varNgayTao, short? varIdKhoanoitru, long? varIdBuonggiuong, int? varIdBuong, int? varIdGiuong, byte? varNoitru, long? varIdTamung)
		{
			NoitruTamung noitruTamung = new NoitruTamung();
			noitruTamung.Id = varId;
			noitruTamung.IdBenhnhan = varIdBenhnhan;
			noitruTamung.MaLuotkham = varMaLuotkham;
			noitruTamung.SoTien = varSoTien;
			noitruTamung.TrangThai = varTrangThai;
			noitruTamung.NgayTamung = varNgayTamung;
			noitruTamung.KieuTamung = varKieuTamung;
			noitruTamung.MotaThem = varMotaThem;
			noitruTamung.IdTnv = varIdTnv;
			noitruTamung.NguoiSua = varNguoiSua;
			noitruTamung.NgaySua = varNgaySua;
			noitruTamung.NguoiTao = varNguoiTao;
			noitruTamung.NgayTao = varNgayTao;
			noitruTamung.IdKhoanoitru = varIdKhoanoitru;
			noitruTamung.IdBuonggiuong = varIdBuonggiuong;
			noitruTamung.IdBuong = varIdBuong;
			noitruTamung.IdGiuong = varIdGiuong;
			noitruTamung.Noitru = varNoitru;
			noitruTamung.IdTamung = varIdTamung;
			noitruTamung.IsNew = false;
			if (HttpContext.Current != null)
			{
				noitruTamung.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				noitruTamung.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000DD4 RID: 3540
		// (get) Token: 0x0600241A RID: 9242 RVA: 0x00089508 File Offset: 0x00087708
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return NoitruTamung.Schema.Columns[0];
			}
		}

		// Token: 0x17000DD5 RID: 3541
		// (get) Token: 0x0600241B RID: 9243 RVA: 0x0008952C File Offset: 0x0008772C
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return NoitruTamung.Schema.Columns[1];
			}
		}

		// Token: 0x17000DD6 RID: 3542
		// (get) Token: 0x0600241C RID: 9244 RVA: 0x00089550 File Offset: 0x00087750
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return NoitruTamung.Schema.Columns[2];
			}
		}

		// Token: 0x17000DD7 RID: 3543
		// (get) Token: 0x0600241D RID: 9245 RVA: 0x00089574 File Offset: 0x00087774
		public static TableSchema.TableColumn SoTienColumn
		{
			get
			{
				return NoitruTamung.Schema.Columns[3];
			}
		}

		// Token: 0x17000DD8 RID: 3544
		// (get) Token: 0x0600241E RID: 9246 RVA: 0x00089598 File Offset: 0x00087798
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return NoitruTamung.Schema.Columns[4];
			}
		}

		// Token: 0x17000DD9 RID: 3545
		// (get) Token: 0x0600241F RID: 9247 RVA: 0x000895BC File Offset: 0x000877BC
		public static TableSchema.TableColumn NgayTamungColumn
		{
			get
			{
				return NoitruTamung.Schema.Columns[5];
			}
		}

		// Token: 0x17000DDA RID: 3546
		// (get) Token: 0x06002420 RID: 9248 RVA: 0x000895E0 File Offset: 0x000877E0
		public static TableSchema.TableColumn KieuTamungColumn
		{
			get
			{
				return NoitruTamung.Schema.Columns[6];
			}
		}

		// Token: 0x17000DDB RID: 3547
		// (get) Token: 0x06002421 RID: 9249 RVA: 0x00089604 File Offset: 0x00087804
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return NoitruTamung.Schema.Columns[7];
			}
		}

		// Token: 0x17000DDC RID: 3548
		// (get) Token: 0x06002422 RID: 9250 RVA: 0x00089628 File Offset: 0x00087828
		public static TableSchema.TableColumn IdTnvColumn
		{
			get
			{
				return NoitruTamung.Schema.Columns[8];
			}
		}

		// Token: 0x17000DDD RID: 3549
		// (get) Token: 0x06002423 RID: 9251 RVA: 0x0008964C File Offset: 0x0008784C
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return NoitruTamung.Schema.Columns[9];
			}
		}

		// Token: 0x17000DDE RID: 3550
		// (get) Token: 0x06002424 RID: 9252 RVA: 0x00089670 File Offset: 0x00087870
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return NoitruTamung.Schema.Columns[10];
			}
		}

		// Token: 0x17000DDF RID: 3551
		// (get) Token: 0x06002425 RID: 9253 RVA: 0x00089694 File Offset: 0x00087894
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return NoitruTamung.Schema.Columns[11];
			}
		}

		// Token: 0x17000DE0 RID: 3552
		// (get) Token: 0x06002426 RID: 9254 RVA: 0x000896B8 File Offset: 0x000878B8
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return NoitruTamung.Schema.Columns[12];
			}
		}

		// Token: 0x17000DE1 RID: 3553
		// (get) Token: 0x06002427 RID: 9255 RVA: 0x000896DC File Offset: 0x000878DC
		public static TableSchema.TableColumn IdKhoanoitruColumn
		{
			get
			{
				return NoitruTamung.Schema.Columns[13];
			}
		}

		// Token: 0x17000DE2 RID: 3554
		// (get) Token: 0x06002428 RID: 9256 RVA: 0x00089700 File Offset: 0x00087900
		public static TableSchema.TableColumn IdBuonggiuongColumn
		{
			get
			{
				return NoitruTamung.Schema.Columns[14];
			}
		}

		// Token: 0x17000DE3 RID: 3555
		// (get) Token: 0x06002429 RID: 9257 RVA: 0x00089724 File Offset: 0x00087924
		public static TableSchema.TableColumn IdBuongColumn
		{
			get
			{
				return NoitruTamung.Schema.Columns[15];
			}
		}

		// Token: 0x17000DE4 RID: 3556
		// (get) Token: 0x0600242A RID: 9258 RVA: 0x00089748 File Offset: 0x00087948
		public static TableSchema.TableColumn IdGiuongColumn
		{
			get
			{
				return NoitruTamung.Schema.Columns[16];
			}
		}

		// Token: 0x17000DE5 RID: 3557
		// (get) Token: 0x0600242B RID: 9259 RVA: 0x0008976C File Offset: 0x0008796C
		public static TableSchema.TableColumn NoitruColumn
		{
			get
			{
				return NoitruTamung.Schema.Columns[17];
			}
		}

		// Token: 0x17000DE6 RID: 3558
		// (get) Token: 0x0600242C RID: 9260 RVA: 0x00089790 File Offset: 0x00087990
		public static TableSchema.TableColumn IdTamungColumn
		{
			get
			{
				return NoitruTamung.Schema.Columns[18];
			}
		}

		// Token: 0x0600242D RID: 9261 RVA: 0x000897B4 File Offset: 0x000879B4
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x0600242E RID: 9262 RVA: 0x000897CC File Offset: 0x000879CC
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x0600242F RID: 9263 RVA: 0x000897E4 File Offset: 0x000879E4
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06002430 RID: 9264 RVA: 0x000897EC File Offset: 0x000879EC
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002431 RID: 9265 RVA: 0x000897F5 File Offset: 0x000879F5
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002432 RID: 9266 RVA: 0x000897FE File Offset: 0x000879FE
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002433 RID: 9267 RVA: 0x00089808 File Offset: 0x00087A08
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06002434 RID: 9268 RVA: 0x00089820 File Offset: 0x00087A20
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06002435 RID: 9269 RVA: 0x00089838 File Offset: 0x00087A38
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06002436 RID: 9270 RVA: 0x00089850 File Offset: 0x00087A50
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06002437 RID: 9271 RVA: 0x00089868 File Offset: 0x00087A68
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06002438 RID: 9272 RVA: 0x00089880 File Offset: 0x00087A80
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06002439 RID: 9273 RVA: 0x00089897 File Offset: 0x00087A97
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x0600243A RID: 9274 RVA: 0x0008989F File Offset: 0x00087A9F
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x0600243B RID: 9275 RVA: 0x000898A7 File Offset: 0x00087AA7
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x0600243C RID: 9276 RVA: 0x000898B0 File Offset: 0x00087AB0
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x0600243D RID: 9277 RVA: 0x000898C8 File Offset: 0x00087AC8
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x0600243E RID: 9278 RVA: 0x000898E0 File Offset: 0x00087AE0
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x0600243F RID: 9279 RVA: 0x000898F8 File Offset: 0x00087AF8
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06002440 RID: 9280 RVA: 0x0008990F File Offset: 0x00087B0F
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06002441 RID: 9281 RVA: 0x0008991C File Offset: 0x00087B1C
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06002442 RID: 9282 RVA: 0x00089934 File Offset: 0x00087B34
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06002443 RID: 9283 RVA: 0x0008994C File Offset: 0x00087B4C
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06002444 RID: 9284 RVA: 0x00089964 File Offset: 0x00087B64
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06002445 RID: 9285 RVA: 0x0008997C File Offset: 0x00087B7C
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06002446 RID: 9286 RVA: 0x00089994 File Offset: 0x00087B94
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06002447 RID: 9287 RVA: 0x000899A0 File Offset: 0x00087BA0
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06002448 RID: 9288 RVA: 0x000899B7 File Offset: 0x00087BB7
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06002449 RID: 9289 RVA: 0x000899C0 File Offset: 0x00087BC0
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x0600244A RID: 9290 RVA: 0x000899CC File Offset: 0x00087BCC
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x0600244B RID: 9291 RVA: 0x000899E3 File Offset: 0x00087BE3
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x0600244C RID: 9292 RVA: 0x000899EB File Offset: 0x00087BEB
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x0600244D RID: 9293 RVA: 0x000899F3 File Offset: 0x00087BF3
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x0600244E RID: 9294 RVA: 0x000899FC File Offset: 0x00087BFC
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x0600244F RID: 9295 RVA: 0x00089A13 File Offset: 0x00087C13
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06002450 RID: 9296 RVA: 0x00089A1C File Offset: 0x00087C1C
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06002451 RID: 9297 RVA: 0x00089A33 File Offset: 0x00087C33
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06002452 RID: 9298 RVA: 0x00089A3C File Offset: 0x00087C3C
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06002453 RID: 9299 RVA: 0x00089A54 File Offset: 0x00087C54
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06002454 RID: 9300 RVA: 0x00089A6C File Offset: 0x00087C6C
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000114 RID: 276
		public struct Columns
		{
			// Token: 0x04000783 RID: 1923
			public static string Id = "id";

			// Token: 0x04000784 RID: 1924
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x04000785 RID: 1925
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x04000786 RID: 1926
			public static string SoTien = "so_tien";

			// Token: 0x04000787 RID: 1927
			public static string TrangThai = "trang_thai";

			// Token: 0x04000788 RID: 1928
			public static string NgayTamung = "ngay_tamung";

			// Token: 0x04000789 RID: 1929
			public static string KieuTamung = "kieu_tamung";

			// Token: 0x0400078A RID: 1930
			public static string MotaThem = "mota_them";

			// Token: 0x0400078B RID: 1931
			public static string IdTnv = "id_tnv";

			// Token: 0x0400078C RID: 1932
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x0400078D RID: 1933
			public static string NgaySua = "ngay_sua";

			// Token: 0x0400078E RID: 1934
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x0400078F RID: 1935
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000790 RID: 1936
			public static string IdKhoanoitru = "id_khoanoitru";

			// Token: 0x04000791 RID: 1937
			public static string IdBuonggiuong = "id_buonggiuong";

			// Token: 0x04000792 RID: 1938
			public static string IdBuong = "id_buong";

			// Token: 0x04000793 RID: 1939
			public static string IdGiuong = "id_giuong";

			// Token: 0x04000794 RID: 1940
			public static string Noitru = "noitru";

			// Token: 0x04000795 RID: 1941
			public static string IdTamung = "id_tamung";
		}
	}
}
