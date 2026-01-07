using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000033 RID: 51
	[Serializable]
	public class DmucDichvukcb : ActiveRecord<DmucDichvukcb>, IActiveRecord, IRecordBase
	{
		// Token: 0x06000506 RID: 1286 RVA: 0x0001227C File Offset: 0x0001047C
		public DmucDichvukcb()
		{
			DmucDichvukcb.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x0001229B File Offset: 0x0001049B
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x000122A8 File Offset: 0x000104A8
		public DmucDichvukcb(bool useDatabaseDefaults)
		{
			DmucDichvukcb.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x000122DA File Offset: 0x000104DA
		public DmucDichvukcb(object keyID)
		{
			DmucDichvukcb.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x0600050A RID: 1290 RVA: 0x000122FA File Offset: 0x000104FA
		public DmucDichvukcb(string columnName, object columnValue)
		{
			DmucDichvukcb.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x0600050B RID: 1291 RVA: 0x0001231B File Offset: 0x0001051B
		protected static void SetSQLProps()
		{
			DmucDichvukcb.GetTableSchema();
		}

		// Token: 0x0600050C RID: 1292 RVA: 0x00012324 File Offset: 0x00010524
		public static Query CreateQuery()
		{
			return new Query(DmucDichvukcb.Schema);
		}

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x0600050D RID: 1293 RVA: 0x00012340 File Offset: 0x00010540
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<DmucDichvukcb>.BaseSchema == null)
				{
					DmucDichvukcb.SetSQLProps();
				}
				return RecordBase<DmucDichvukcb>.BaseSchema;
			}
		}

		// Token: 0x0600050E RID: 1294 RVA: 0x0001236C File Offset: 0x0001056C
		private static void GetTableSchema()
		{
			if (!RecordBase<DmucDichvukcb>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("dmuc_dichvukcb", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_dichvukcb";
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
				tableColumn2.ColumnName = "ma_dichvukcb";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 50;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = true;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "ten_dichvukcb";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 100;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = true;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "id_kieukham";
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
				tableColumn5.ColumnName = "id_khoaphong";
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
				tableColumn6.ColumnName = "id_bacsy";
				tableColumn6.DataType = DbType.Int16;
				tableColumn6.MaxLength = 0;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = false;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "((-1))";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "id_doituong_kcb";
				tableColumn7.DataType = DbType.Int16;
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
				tableColumn8.ColumnName = "id_phongkham";
				tableColumn8.DataType = DbType.Int16;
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
				tableColumn9.ColumnName = "don_gia";
				tableColumn9.DataType = DbType.Decimal;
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
				tableColumn10.ColumnName = "phuthu_dungtuyen";
				tableColumn10.DataType = DbType.Decimal;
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
				tableColumn11.ColumnName = "phuthu_traituyen";
				tableColumn11.DataType = DbType.Decimal;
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
				tableColumn12.ColumnName = "dongia_ngoaigio";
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
				tableColumn13.ColumnName = "phuthu_ngoaigio";
				tableColumn13.DataType = DbType.Decimal;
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
				tableColumn14.ColumnName = "ma_doituong_kcb";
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
				tableColumn15.ColumnName = "id_phikemtheo";
				tableColumn15.DataType = DbType.Int32;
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
				tableColumn16.ColumnName = "id_phikemtheongoaigio";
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
				tableColumn17.ColumnName = "nhom_baocao";
				tableColumn17.DataType = DbType.String;
				tableColumn17.MaxLength = 20;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = true;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				tableColumn17.DefaultSetting = "";
				tableColumn17.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "tu_tuc";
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
				tableColumn19.ColumnName = "stt_hthi";
				tableColumn19.DataType = DbType.Int16;
				tableColumn19.MaxLength = 0;
				tableColumn19.AutoIncrement = false;
				tableColumn19.IsNullable = true;
				tableColumn19.IsPrimaryKey = false;
				tableColumn19.IsForeignKey = false;
				tableColumn19.IsReadOnly = false;
				tableColumn19.DefaultSetting = "";
				tableColumn19.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn19);
				TableSchema.TableColumn tableColumn20 = new TableSchema.TableColumn(table);
				tableColumn20.ColumnName = "mota_them";
				tableColumn20.DataType = DbType.String;
				tableColumn20.MaxLength = 255;
				tableColumn20.AutoIncrement = false;
				tableColumn20.IsNullable = true;
				tableColumn20.IsPrimaryKey = false;
				tableColumn20.IsForeignKey = false;
				tableColumn20.IsReadOnly = false;
				tableColumn20.DefaultSetting = "";
				tableColumn20.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn20);
				TableSchema.TableColumn tableColumn21 = new TableSchema.TableColumn(table);
				tableColumn21.ColumnName = "ma_bhyt";
				tableColumn21.DataType = DbType.String;
				tableColumn21.MaxLength = 50;
				tableColumn21.AutoIncrement = false;
				tableColumn21.IsNullable = true;
				tableColumn21.IsPrimaryKey = false;
				tableColumn21.IsForeignKey = false;
				tableColumn21.IsReadOnly = false;
				tableColumn21.DefaultSetting = "";
				tableColumn21.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn21);
				TableSchema.TableColumn tableColumn22 = new TableSchema.TableColumn(table);
				tableColumn22.ColumnName = "hoat_dong";
				tableColumn22.DataType = DbType.Boolean;
				tableColumn22.MaxLength = 0;
				tableColumn22.AutoIncrement = false;
				tableColumn22.IsNullable = true;
				tableColumn22.IsPrimaryKey = false;
				tableColumn22.IsForeignKey = false;
				tableColumn22.IsReadOnly = false;
				tableColumn22.DefaultSetting = "((1))";
				tableColumn22.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn22);
				TableSchema.TableColumn tableColumn23 = new TableSchema.TableColumn(table);
				tableColumn23.ColumnName = "ma_gia";
				tableColumn23.DataType = DbType.String;
				tableColumn23.MaxLength = 50;
				tableColumn23.AutoIncrement = false;
				tableColumn23.IsNullable = true;
				tableColumn23.IsPrimaryKey = false;
				tableColumn23.IsForeignKey = false;
				tableColumn23.IsReadOnly = false;
				tableColumn23.DefaultSetting = "";
				tableColumn23.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn23);
				RecordBase<DmucDichvukcb>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("dmuc_dichvukcb", table);
			}
		}

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x0600050F RID: 1295 RVA: 0x00012EF4 File Offset: 0x000110F4
		// (set) Token: 0x06000510 RID: 1296 RVA: 0x00012F11 File Offset: 0x00011111
		[XmlAttribute("IdDichvukcb")]
		[Bindable(true)]
		public int IdDichvukcb
		{
			get
			{
				return base.GetColumnValue<int>(DmucDichvukcb.Columns.IdDichvukcb);
			}
			set
			{
				base.SetColumnValue(DmucDichvukcb.Columns.IdDichvukcb, value);
			}
		}

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x06000511 RID: 1297 RVA: 0x00012F28 File Offset: 0x00011128
		// (set) Token: 0x06000512 RID: 1298 RVA: 0x00012F45 File Offset: 0x00011145
		[XmlAttribute("MaDichvukcb")]
		[Bindable(true)]
		public string MaDichvukcb
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvukcb.Columns.MaDichvukcb);
			}
			set
			{
				base.SetColumnValue(DmucDichvukcb.Columns.MaDichvukcb, value);
			}
		}

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x06000513 RID: 1299 RVA: 0x00012F58 File Offset: 0x00011158
		// (set) Token: 0x06000514 RID: 1300 RVA: 0x00012F75 File Offset: 0x00011175
		[Bindable(true)]
		[XmlAttribute("TenDichvukcb")]
		public string TenDichvukcb
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvukcb.Columns.TenDichvukcb);
			}
			set
			{
				base.SetColumnValue(DmucDichvukcb.Columns.TenDichvukcb, value);
			}
		}

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x06000515 RID: 1301 RVA: 0x00012F88 File Offset: 0x00011188
		// (set) Token: 0x06000516 RID: 1302 RVA: 0x00012FA5 File Offset: 0x000111A5
		[Bindable(true)]
		[XmlAttribute("IdKieukham")]
		public short IdKieukham
		{
			get
			{
				return base.GetColumnValue<short>(DmucDichvukcb.Columns.IdKieukham);
			}
			set
			{
				base.SetColumnValue(DmucDichvukcb.Columns.IdKieukham, value);
			}
		}

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x06000517 RID: 1303 RVA: 0x00012FBC File Offset: 0x000111BC
		// (set) Token: 0x06000518 RID: 1304 RVA: 0x00012FD9 File Offset: 0x000111D9
		[Bindable(true)]
		[XmlAttribute("IdKhoaphong")]
		public short IdKhoaphong
		{
			get
			{
				return base.GetColumnValue<short>(DmucDichvukcb.Columns.IdKhoaphong);
			}
			set
			{
				base.SetColumnValue(DmucDichvukcb.Columns.IdKhoaphong, value);
			}
		}

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x06000519 RID: 1305 RVA: 0x00012FF0 File Offset: 0x000111F0
		// (set) Token: 0x0600051A RID: 1306 RVA: 0x0001300D File Offset: 0x0001120D
		[Bindable(true)]
		[XmlAttribute("IdBacsy")]
		public short IdBacsy
		{
			get
			{
				return base.GetColumnValue<short>(DmucDichvukcb.Columns.IdBacsy);
			}
			set
			{
				base.SetColumnValue(DmucDichvukcb.Columns.IdBacsy, value);
			}
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x0600051B RID: 1307 RVA: 0x00013024 File Offset: 0x00011224
		// (set) Token: 0x0600051C RID: 1308 RVA: 0x00013041 File Offset: 0x00011241
		[XmlAttribute("IdDoituongKcb")]
		[Bindable(true)]
		public short IdDoituongKcb
		{
			get
			{
				return base.GetColumnValue<short>(DmucDichvukcb.Columns.IdDoituongKcb);
			}
			set
			{
				base.SetColumnValue(DmucDichvukcb.Columns.IdDoituongKcb, value);
			}
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x0600051D RID: 1309 RVA: 0x00013058 File Offset: 0x00011258
		// (set) Token: 0x0600051E RID: 1310 RVA: 0x00013075 File Offset: 0x00011275
		[Bindable(true)]
		[XmlAttribute("IdPhongkham")]
		public short IdPhongkham
		{
			get
			{
				return base.GetColumnValue<short>(DmucDichvukcb.Columns.IdPhongkham);
			}
			set
			{
				base.SetColumnValue(DmucDichvukcb.Columns.IdPhongkham, value);
			}
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x0600051F RID: 1311 RVA: 0x0001308C File Offset: 0x0001128C
		// (set) Token: 0x06000520 RID: 1312 RVA: 0x000130A9 File Offset: 0x000112A9
		[Bindable(true)]
		[XmlAttribute("DonGia")]
		public decimal DonGia
		{
			get
			{
				return base.GetColumnValue<decimal>(DmucDichvukcb.Columns.DonGia);
			}
			set
			{
				base.SetColumnValue(DmucDichvukcb.Columns.DonGia, value);
			}
		}

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x06000521 RID: 1313 RVA: 0x000130C0 File Offset: 0x000112C0
		// (set) Token: 0x06000522 RID: 1314 RVA: 0x000130DD File Offset: 0x000112DD
		[XmlAttribute("PhuthuDungtuyen")]
		[Bindable(true)]
		public decimal? PhuthuDungtuyen
		{
			get
			{
				return base.GetColumnValue<decimal?>(DmucDichvukcb.Columns.PhuthuDungtuyen);
			}
			set
			{
				base.SetColumnValue(DmucDichvukcb.Columns.PhuthuDungtuyen, value);
			}
		}

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x06000523 RID: 1315 RVA: 0x000130F4 File Offset: 0x000112F4
		// (set) Token: 0x06000524 RID: 1316 RVA: 0x00013111 File Offset: 0x00011311
		[XmlAttribute("PhuthuTraituyen")]
		[Bindable(true)]
		public decimal? PhuthuTraituyen
		{
			get
			{
				return base.GetColumnValue<decimal?>(DmucDichvukcb.Columns.PhuthuTraituyen);
			}
			set
			{
				base.SetColumnValue(DmucDichvukcb.Columns.PhuthuTraituyen, value);
			}
		}

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x06000525 RID: 1317 RVA: 0x00013128 File Offset: 0x00011328
		// (set) Token: 0x06000526 RID: 1318 RVA: 0x00013145 File Offset: 0x00011345
		[XmlAttribute("DongiaNgoaigio")]
		[Bindable(true)]
		public decimal? DongiaNgoaigio
		{
			get
			{
				return base.GetColumnValue<decimal?>(DmucDichvukcb.Columns.DongiaNgoaigio);
			}
			set
			{
				base.SetColumnValue(DmucDichvukcb.Columns.DongiaNgoaigio, value);
			}
		}

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x06000527 RID: 1319 RVA: 0x0001315C File Offset: 0x0001135C
		// (set) Token: 0x06000528 RID: 1320 RVA: 0x00013179 File Offset: 0x00011379
		[XmlAttribute("PhuthuNgoaigio")]
		[Bindable(true)]
		public decimal? PhuthuNgoaigio
		{
			get
			{
				return base.GetColumnValue<decimal?>(DmucDichvukcb.Columns.PhuthuNgoaigio);
			}
			set
			{
				base.SetColumnValue(DmucDichvukcb.Columns.PhuthuNgoaigio, value);
			}
		}

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x06000529 RID: 1321 RVA: 0x00013190 File Offset: 0x00011390
		// (set) Token: 0x0600052A RID: 1322 RVA: 0x000131AD File Offset: 0x000113AD
		[Bindable(true)]
		[XmlAttribute("MaDoituongKcb")]
		public string MaDoituongKcb
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvukcb.Columns.MaDoituongKcb);
			}
			set
			{
				base.SetColumnValue(DmucDichvukcb.Columns.MaDoituongKcb, value);
			}
		}

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x0600052B RID: 1323 RVA: 0x000131C0 File Offset: 0x000113C0
		// (set) Token: 0x0600052C RID: 1324 RVA: 0x000131DD File Offset: 0x000113DD
		[Bindable(true)]
		[XmlAttribute("IdPhikemtheo")]
		public int? IdPhikemtheo
		{
			get
			{
				return base.GetColumnValue<int?>(DmucDichvukcb.Columns.IdPhikemtheo);
			}
			set
			{
				base.SetColumnValue(DmucDichvukcb.Columns.IdPhikemtheo, value);
			}
		}

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x0600052D RID: 1325 RVA: 0x000131F4 File Offset: 0x000113F4
		// (set) Token: 0x0600052E RID: 1326 RVA: 0x00013211 File Offset: 0x00011411
		[Bindable(true)]
		[XmlAttribute("IdPhikemtheongoaigio")]
		public int? IdPhikemtheongoaigio
		{
			get
			{
				return base.GetColumnValue<int?>(DmucDichvukcb.Columns.IdPhikemtheongoaigio);
			}
			set
			{
				base.SetColumnValue(DmucDichvukcb.Columns.IdPhikemtheongoaigio, value);
			}
		}

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x0600052F RID: 1327 RVA: 0x00013228 File Offset: 0x00011428
		// (set) Token: 0x06000530 RID: 1328 RVA: 0x00013245 File Offset: 0x00011445
		[XmlAttribute("NhomBaocao")]
		[Bindable(true)]
		public string NhomBaocao
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvukcb.Columns.NhomBaocao);
			}
			set
			{
				base.SetColumnValue(DmucDichvukcb.Columns.NhomBaocao, value);
			}
		}

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x06000531 RID: 1329 RVA: 0x00013258 File Offset: 0x00011458
		// (set) Token: 0x06000532 RID: 1330 RVA: 0x00013275 File Offset: 0x00011475
		[XmlAttribute("TuTuc")]
		[Bindable(true)]
		public byte? TuTuc
		{
			get
			{
				return base.GetColumnValue<byte?>(DmucDichvukcb.Columns.TuTuc);
			}
			set
			{
				base.SetColumnValue(DmucDichvukcb.Columns.TuTuc, value);
			}
		}

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x06000533 RID: 1331 RVA: 0x0001328C File Offset: 0x0001148C
		// (set) Token: 0x06000534 RID: 1332 RVA: 0x000132A9 File Offset: 0x000114A9
		[Bindable(true)]
		[XmlAttribute("SttHthi")]
		public short? SttHthi
		{
			get
			{
				return base.GetColumnValue<short?>(DmucDichvukcb.Columns.SttHthi);
			}
			set
			{
				base.SetColumnValue(DmucDichvukcb.Columns.SttHthi, value);
			}
		}

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x06000535 RID: 1333 RVA: 0x000132C0 File Offset: 0x000114C0
		// (set) Token: 0x06000536 RID: 1334 RVA: 0x000132DD File Offset: 0x000114DD
		[XmlAttribute("MotaThem")]
		[Bindable(true)]
		public string MotaThem
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvukcb.Columns.MotaThem);
			}
			set
			{
				base.SetColumnValue(DmucDichvukcb.Columns.MotaThem, value);
			}
		}

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x06000537 RID: 1335 RVA: 0x000132F0 File Offset: 0x000114F0
		// (set) Token: 0x06000538 RID: 1336 RVA: 0x0001330D File Offset: 0x0001150D
		[XmlAttribute("MaBhyt")]
		[Bindable(true)]
		public string MaBhyt
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvukcb.Columns.MaBhyt);
			}
			set
			{
				base.SetColumnValue(DmucDichvukcb.Columns.MaBhyt, value);
			}
		}

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x06000539 RID: 1337 RVA: 0x00013320 File Offset: 0x00011520
		// (set) Token: 0x0600053A RID: 1338 RVA: 0x0001333D File Offset: 0x0001153D
		[Bindable(true)]
		[XmlAttribute("HoatDong")]
		public bool? HoatDong
		{
			get
			{
				return base.GetColumnValue<bool?>(DmucDichvukcb.Columns.HoatDong);
			}
			set
			{
				base.SetColumnValue(DmucDichvukcb.Columns.HoatDong, value);
			}
		}

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x0600053B RID: 1339 RVA: 0x00013354 File Offset: 0x00011554
		// (set) Token: 0x0600053C RID: 1340 RVA: 0x00013371 File Offset: 0x00011571
		[Bindable(true)]
		[XmlAttribute("MaGia")]
		public string MaGia
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvukcb.Columns.MaGia);
			}
			set
			{
				base.SetColumnValue(DmucDichvukcb.Columns.MaGia, value);
			}
		}

		// Token: 0x0600053D RID: 1341 RVA: 0x00013384 File Offset: 0x00011584
		public static void Insert(string varMaDichvukcb, string varTenDichvukcb, short varIdKieukham, short varIdKhoaphong, short varIdBacsy, short varIdDoituongKcb, short varIdPhongkham, decimal varDonGia, decimal? varPhuthuDungtuyen, decimal? varPhuthuTraituyen, decimal? varDongiaNgoaigio, decimal? varPhuthuNgoaigio, string varMaDoituongKcb, int? varIdPhikemtheo, int? varIdPhikemtheongoaigio, string varNhomBaocao, byte? varTuTuc, short? varSttHthi, string varMotaThem, string varMaBhyt, bool? varHoatDong, string varMaGia)
		{
			DmucDichvukcb dmucDichvukcb = new DmucDichvukcb();
			dmucDichvukcb.MaDichvukcb = varMaDichvukcb;
			dmucDichvukcb.TenDichvukcb = varTenDichvukcb;
			dmucDichvukcb.IdKieukham = varIdKieukham;
			dmucDichvukcb.IdKhoaphong = varIdKhoaphong;
			dmucDichvukcb.IdBacsy = varIdBacsy;
			dmucDichvukcb.IdDoituongKcb = varIdDoituongKcb;
			dmucDichvukcb.IdPhongkham = varIdPhongkham;
			dmucDichvukcb.DonGia = varDonGia;
			dmucDichvukcb.PhuthuDungtuyen = varPhuthuDungtuyen;
			dmucDichvukcb.PhuthuTraituyen = varPhuthuTraituyen;
			dmucDichvukcb.DongiaNgoaigio = varDongiaNgoaigio;
			dmucDichvukcb.PhuthuNgoaigio = varPhuthuNgoaigio;
			dmucDichvukcb.MaDoituongKcb = varMaDoituongKcb;
			dmucDichvukcb.IdPhikemtheo = varIdPhikemtheo;
			dmucDichvukcb.IdPhikemtheongoaigio = varIdPhikemtheongoaigio;
			dmucDichvukcb.NhomBaocao = varNhomBaocao;
			dmucDichvukcb.TuTuc = varTuTuc;
			dmucDichvukcb.SttHthi = varSttHthi;
			dmucDichvukcb.MotaThem = varMotaThem;
			dmucDichvukcb.MaBhyt = varMaBhyt;
			dmucDichvukcb.HoatDong = varHoatDong;
			dmucDichvukcb.MaGia = varMaGia;
			if (HttpContext.Current != null)
			{
				dmucDichvukcb.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucDichvukcb.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x0600053E RID: 1342 RVA: 0x0001349C File Offset: 0x0001169C
		public static void Update(int varIdDichvukcb, string varMaDichvukcb, string varTenDichvukcb, short varIdKieukham, short varIdKhoaphong, short varIdBacsy, short varIdDoituongKcb, short varIdPhongkham, decimal varDonGia, decimal? varPhuthuDungtuyen, decimal? varPhuthuTraituyen, decimal? varDongiaNgoaigio, decimal? varPhuthuNgoaigio, string varMaDoituongKcb, int? varIdPhikemtheo, int? varIdPhikemtheongoaigio, string varNhomBaocao, byte? varTuTuc, short? varSttHthi, string varMotaThem, string varMaBhyt, bool? varHoatDong, string varMaGia)
		{
			DmucDichvukcb dmucDichvukcb = new DmucDichvukcb();
			dmucDichvukcb.IdDichvukcb = varIdDichvukcb;
			dmucDichvukcb.MaDichvukcb = varMaDichvukcb;
			dmucDichvukcb.TenDichvukcb = varTenDichvukcb;
			dmucDichvukcb.IdKieukham = varIdKieukham;
			dmucDichvukcb.IdKhoaphong = varIdKhoaphong;
			dmucDichvukcb.IdBacsy = varIdBacsy;
			dmucDichvukcb.IdDoituongKcb = varIdDoituongKcb;
			dmucDichvukcb.IdPhongkham = varIdPhongkham;
			dmucDichvukcb.DonGia = varDonGia;
			dmucDichvukcb.PhuthuDungtuyen = varPhuthuDungtuyen;
			dmucDichvukcb.PhuthuTraituyen = varPhuthuTraituyen;
			dmucDichvukcb.DongiaNgoaigio = varDongiaNgoaigio;
			dmucDichvukcb.PhuthuNgoaigio = varPhuthuNgoaigio;
			dmucDichvukcb.MaDoituongKcb = varMaDoituongKcb;
			dmucDichvukcb.IdPhikemtheo = varIdPhikemtheo;
			dmucDichvukcb.IdPhikemtheongoaigio = varIdPhikemtheongoaigio;
			dmucDichvukcb.NhomBaocao = varNhomBaocao;
			dmucDichvukcb.TuTuc = varTuTuc;
			dmucDichvukcb.SttHthi = varSttHthi;
			dmucDichvukcb.MotaThem = varMotaThem;
			dmucDichvukcb.MaBhyt = varMaBhyt;
			dmucDichvukcb.HoatDong = varHoatDong;
			dmucDichvukcb.MaGia = varMaGia;
			dmucDichvukcb.IsNew = false;
			if (HttpContext.Current != null)
			{
				dmucDichvukcb.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucDichvukcb.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x0600053F RID: 1343 RVA: 0x000135C4 File Offset: 0x000117C4
		public static TableSchema.TableColumn IdDichvukcbColumn
		{
			get
			{
				return DmucDichvukcb.Schema.Columns[0];
			}
		}

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x06000540 RID: 1344 RVA: 0x000135E8 File Offset: 0x000117E8
		public static TableSchema.TableColumn MaDichvukcbColumn
		{
			get
			{
				return DmucDichvukcb.Schema.Columns[1];
			}
		}

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x06000541 RID: 1345 RVA: 0x0001360C File Offset: 0x0001180C
		public static TableSchema.TableColumn TenDichvukcbColumn
		{
			get
			{
				return DmucDichvukcb.Schema.Columns[2];
			}
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x06000542 RID: 1346 RVA: 0x00013630 File Offset: 0x00011830
		public static TableSchema.TableColumn IdKieukhamColumn
		{
			get
			{
				return DmucDichvukcb.Schema.Columns[3];
			}
		}

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x06000543 RID: 1347 RVA: 0x00013654 File Offset: 0x00011854
		public static TableSchema.TableColumn IdKhoaphongColumn
		{
			get
			{
				return DmucDichvukcb.Schema.Columns[4];
			}
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x06000544 RID: 1348 RVA: 0x00013678 File Offset: 0x00011878
		public static TableSchema.TableColumn IdBacsyColumn
		{
			get
			{
				return DmucDichvukcb.Schema.Columns[5];
			}
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x06000545 RID: 1349 RVA: 0x0001369C File Offset: 0x0001189C
		public static TableSchema.TableColumn IdDoituongKcbColumn
		{
			get
			{
				return DmucDichvukcb.Schema.Columns[6];
			}
		}

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x06000546 RID: 1350 RVA: 0x000136C0 File Offset: 0x000118C0
		public static TableSchema.TableColumn IdPhongkhamColumn
		{
			get
			{
				return DmucDichvukcb.Schema.Columns[7];
			}
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x06000547 RID: 1351 RVA: 0x000136E4 File Offset: 0x000118E4
		public static TableSchema.TableColumn DonGiaColumn
		{
			get
			{
				return DmucDichvukcb.Schema.Columns[8];
			}
		}

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x06000548 RID: 1352 RVA: 0x00013708 File Offset: 0x00011908
		public static TableSchema.TableColumn PhuthuDungtuyenColumn
		{
			get
			{
				return DmucDichvukcb.Schema.Columns[9];
			}
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x06000549 RID: 1353 RVA: 0x0001372C File Offset: 0x0001192C
		public static TableSchema.TableColumn PhuthuTraituyenColumn
		{
			get
			{
				return DmucDichvukcb.Schema.Columns[10];
			}
		}

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x0600054A RID: 1354 RVA: 0x00013750 File Offset: 0x00011950
		public static TableSchema.TableColumn DongiaNgoaigioColumn
		{
			get
			{
				return DmucDichvukcb.Schema.Columns[11];
			}
		}

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x0600054B RID: 1355 RVA: 0x00013774 File Offset: 0x00011974
		public static TableSchema.TableColumn PhuthuNgoaigioColumn
		{
			get
			{
				return DmucDichvukcb.Schema.Columns[12];
			}
		}

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x0600054C RID: 1356 RVA: 0x00013798 File Offset: 0x00011998
		public static TableSchema.TableColumn MaDoituongKcbColumn
		{
			get
			{
				return DmucDichvukcb.Schema.Columns[13];
			}
		}

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x0600054D RID: 1357 RVA: 0x000137BC File Offset: 0x000119BC
		public static TableSchema.TableColumn IdPhikemtheoColumn
		{
			get
			{
				return DmucDichvukcb.Schema.Columns[14];
			}
		}

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x0600054E RID: 1358 RVA: 0x000137E0 File Offset: 0x000119E0
		public static TableSchema.TableColumn IdPhikemtheongoaigioColumn
		{
			get
			{
				return DmucDichvukcb.Schema.Columns[15];
			}
		}

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x0600054F RID: 1359 RVA: 0x00013804 File Offset: 0x00011A04
		public static TableSchema.TableColumn NhomBaocaoColumn
		{
			get
			{
				return DmucDichvukcb.Schema.Columns[16];
			}
		}

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x06000550 RID: 1360 RVA: 0x00013828 File Offset: 0x00011A28
		public static TableSchema.TableColumn TuTucColumn
		{
			get
			{
				return DmucDichvukcb.Schema.Columns[17];
			}
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x06000551 RID: 1361 RVA: 0x0001384C File Offset: 0x00011A4C
		public static TableSchema.TableColumn SttHthiColumn
		{
			get
			{
				return DmucDichvukcb.Schema.Columns[18];
			}
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x06000552 RID: 1362 RVA: 0x00013870 File Offset: 0x00011A70
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return DmucDichvukcb.Schema.Columns[19];
			}
		}

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x06000553 RID: 1363 RVA: 0x00013894 File Offset: 0x00011A94
		public static TableSchema.TableColumn MaBhytColumn
		{
			get
			{
				return DmucDichvukcb.Schema.Columns[20];
			}
		}

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x06000554 RID: 1364 RVA: 0x000138B8 File Offset: 0x00011AB8
		public static TableSchema.TableColumn HoatDongColumn
		{
			get
			{
				return DmucDichvukcb.Schema.Columns[21];
			}
		}

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x06000555 RID: 1365 RVA: 0x000138DC File Offset: 0x00011ADC
		public static TableSchema.TableColumn MaGiaColumn
		{
			get
			{
				return DmucDichvukcb.Schema.Columns[22];
			}
		}

		// Token: 0x06000556 RID: 1366 RVA: 0x00013900 File Offset: 0x00011B00
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06000557 RID: 1367 RVA: 0x00013918 File Offset: 0x00011B18
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06000558 RID: 1368 RVA: 0x00013930 File Offset: 0x00011B30
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06000559 RID: 1369 RVA: 0x00013938 File Offset: 0x00011B38
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600055A RID: 1370 RVA: 0x00013941 File Offset: 0x00011B41
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600055B RID: 1371 RVA: 0x0001394A File Offset: 0x00011B4A
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600055C RID: 1372 RVA: 0x00013954 File Offset: 0x00011B54
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x0600055D RID: 1373 RVA: 0x0001396C File Offset: 0x00011B6C
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x0600055E RID: 1374 RVA: 0x00013984 File Offset: 0x00011B84
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x0600055F RID: 1375 RVA: 0x0001399C File Offset: 0x00011B9C
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06000560 RID: 1376 RVA: 0x000139B4 File Offset: 0x00011BB4
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06000561 RID: 1377 RVA: 0x000139CC File Offset: 0x00011BCC
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06000562 RID: 1378 RVA: 0x000139E3 File Offset: 0x00011BE3
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06000563 RID: 1379 RVA: 0x000139EB File Offset: 0x00011BEB
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06000564 RID: 1380 RVA: 0x000139F3 File Offset: 0x00011BF3
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06000565 RID: 1381 RVA: 0x000139FC File Offset: 0x00011BFC
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06000566 RID: 1382 RVA: 0x00013A14 File Offset: 0x00011C14
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06000567 RID: 1383 RVA: 0x00013A2C File Offset: 0x00011C2C
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06000568 RID: 1384 RVA: 0x00013A44 File Offset: 0x00011C44
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06000569 RID: 1385 RVA: 0x00013A5B File Offset: 0x00011C5B
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x00013A68 File Offset: 0x00011C68
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x0600056B RID: 1387 RVA: 0x00013A80 File Offset: 0x00011C80
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x0600056C RID: 1388 RVA: 0x00013A98 File Offset: 0x00011C98
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x0600056D RID: 1389 RVA: 0x00013AB0 File Offset: 0x00011CB0
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x0600056E RID: 1390 RVA: 0x00013AC8 File Offset: 0x00011CC8
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x0600056F RID: 1391 RVA: 0x00013AE0 File Offset: 0x00011CE0
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06000570 RID: 1392 RVA: 0x00013AEC File Offset: 0x00011CEC
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x00013B03 File Offset: 0x00011D03
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06000572 RID: 1394 RVA: 0x00013B0C File Offset: 0x00011D0C
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06000573 RID: 1395 RVA: 0x00013B18 File Offset: 0x00011D18
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06000574 RID: 1396 RVA: 0x00013B2F File Offset: 0x00011D2F
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06000575 RID: 1397 RVA: 0x00013B37 File Offset: 0x00011D37
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06000576 RID: 1398 RVA: 0x00013B3F File Offset: 0x00011D3F
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06000577 RID: 1399 RVA: 0x00013B48 File Offset: 0x00011D48
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06000578 RID: 1400 RVA: 0x00013B5F File Offset: 0x00011D5F
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06000579 RID: 1401 RVA: 0x00013B68 File Offset: 0x00011D68
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x0600057A RID: 1402 RVA: 0x00013B7F File Offset: 0x00011D7F
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x0600057B RID: 1403 RVA: 0x00013B88 File Offset: 0x00011D88
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x0600057C RID: 1404 RVA: 0x00013BA0 File Offset: 0x00011DA0
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x0600057D RID: 1405 RVA: 0x00013BB8 File Offset: 0x00011DB8
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000034 RID: 52
		public struct Columns
		{
			// Token: 0x04000187 RID: 391
			public static string IdDichvukcb = "id_dichvukcb";

			// Token: 0x04000188 RID: 392
			public static string MaDichvukcb = "ma_dichvukcb";

			// Token: 0x04000189 RID: 393
			public static string TenDichvukcb = "ten_dichvukcb";

			// Token: 0x0400018A RID: 394
			public static string IdKieukham = "id_kieukham";

			// Token: 0x0400018B RID: 395
			public static string IdKhoaphong = "id_khoaphong";

			// Token: 0x0400018C RID: 396
			public static string IdBacsy = "id_bacsy";

			// Token: 0x0400018D RID: 397
			public static string IdDoituongKcb = "id_doituong_kcb";

			// Token: 0x0400018E RID: 398
			public static string IdPhongkham = "id_phongkham";

			// Token: 0x0400018F RID: 399
			public static string DonGia = "don_gia";

			// Token: 0x04000190 RID: 400
			public static string PhuthuDungtuyen = "phuthu_dungtuyen";

			// Token: 0x04000191 RID: 401
			public static string PhuthuTraituyen = "phuthu_traituyen";

			// Token: 0x04000192 RID: 402
			public static string DongiaNgoaigio = "dongia_ngoaigio";

			// Token: 0x04000193 RID: 403
			public static string PhuthuNgoaigio = "phuthu_ngoaigio";

			// Token: 0x04000194 RID: 404
			public static string MaDoituongKcb = "ma_doituong_kcb";

			// Token: 0x04000195 RID: 405
			public static string IdPhikemtheo = "id_phikemtheo";

			// Token: 0x04000196 RID: 406
			public static string IdPhikemtheongoaigio = "id_phikemtheongoaigio";

			// Token: 0x04000197 RID: 407
			public static string NhomBaocao = "nhom_baocao";

			// Token: 0x04000198 RID: 408
			public static string TuTuc = "tu_tuc";

			// Token: 0x04000199 RID: 409
			public static string SttHthi = "stt_hthi";

			// Token: 0x0400019A RID: 410
			public static string MotaThem = "mota_them";

			// Token: 0x0400019B RID: 411
			public static string MaBhyt = "ma_bhyt";

			// Token: 0x0400019C RID: 412
			public static string HoatDong = "hoat_dong";

			// Token: 0x0400019D RID: 413
			public static string MaGia = "ma_gia";
		}
	}
}
