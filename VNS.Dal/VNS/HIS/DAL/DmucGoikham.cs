using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200003B RID: 59
	[Serializable]
	public class DmucGoikham : ActiveRecord<DmucGoikham>, IActiveRecord, IRecordBase
	{
		// Token: 0x0600058A RID: 1418 RVA: 0x00013C28 File Offset: 0x00011E28
		public DmucGoikham()
		{
			DmucGoikham.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x0600058B RID: 1419 RVA: 0x00013C47 File Offset: 0x00011E47
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x0600058C RID: 1420 RVA: 0x00013C54 File Offset: 0x00011E54
		public DmucGoikham(bool useDatabaseDefaults)
		{
			DmucGoikham.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x0600058D RID: 1421 RVA: 0x00013C86 File Offset: 0x00011E86
		public DmucGoikham(object keyID)
		{
			DmucGoikham.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x0600058E RID: 1422 RVA: 0x00013CA6 File Offset: 0x00011EA6
		public DmucGoikham(string columnName, object columnValue)
		{
			DmucGoikham.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x0600058F RID: 1423 RVA: 0x00013CC7 File Offset: 0x00011EC7
		protected static void SetSQLProps()
		{
			DmucGoikham.GetTableSchema();
		}

		// Token: 0x06000590 RID: 1424 RVA: 0x00013CD0 File Offset: 0x00011ED0
		public static Query CreateQuery()
		{
			return new Query(DmucGoikham.Schema);
		}

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x06000591 RID: 1425 RVA: 0x00013CEC File Offset: 0x00011EEC
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<DmucGoikham>.BaseSchema == null)
				{
					DmucGoikham.SetSQLProps();
				}
				return RecordBase<DmucGoikham>.BaseSchema;
			}
		}

		// Token: 0x06000592 RID: 1426 RVA: 0x00013D18 File Offset: 0x00011F18
		private static void GetTableSchema()
		{
			if (!RecordBase<DmucGoikham>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("dmuc_goikham", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_goi";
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
				tableColumn2.ColumnName = "ma_goi";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 50;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "ten_goi";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 255;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "don_gia";
				tableColumn4.DataType = DbType.Decimal;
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
				tableColumn5.ColumnName = "maloaigoi";
				tableColumn5.DataType = DbType.String;
				tableColumn5.MaxLength = 20;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = false;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "noitru";
				tableColumn6.DataType = DbType.Byte;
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
				tableColumn7.ColumnName = "songay_sudung";
				tableColumn7.DataType = DbType.Int16;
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
				tableColumn8.ColumnName = "lagoi_maukiemnghiem";
				tableColumn8.DataType = DbType.Byte;
				tableColumn8.MaxLength = 0;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = false;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "((0))";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "motathem";
				tableColumn9.DataType = DbType.String;
				tableColumn9.MaxLength = 10;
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
				tableColumn10.MaxLength = 30;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = false;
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
				tableColumn11.IsNullable = false;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "nguoi_sua";
				tableColumn12.DataType = DbType.String;
				tableColumn12.MaxLength = 30;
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
				RecordBase<DmucGoikham>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("dmuc_goikham", table);
			}
		}

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x06000593 RID: 1427 RVA: 0x000143C0 File Offset: 0x000125C0
		// (set) Token: 0x06000594 RID: 1428 RVA: 0x000143DD File Offset: 0x000125DD
		[XmlAttribute("IdGoi")]
		[Bindable(true)]
		public int IdGoi
		{
			get
			{
				return base.GetColumnValue<int>(DmucGoikham.Columns.IdGoi);
			}
			set
			{
				base.SetColumnValue(DmucGoikham.Columns.IdGoi, value);
			}
		}

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x06000595 RID: 1429 RVA: 0x000143F4 File Offset: 0x000125F4
		// (set) Token: 0x06000596 RID: 1430 RVA: 0x00014411 File Offset: 0x00012611
		[XmlAttribute("MaGoi")]
		[Bindable(true)]
		public string MaGoi
		{
			get
			{
				return base.GetColumnValue<string>(DmucGoikham.Columns.MaGoi);
			}
			set
			{
				base.SetColumnValue(DmucGoikham.Columns.MaGoi, value);
			}
		}

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x06000597 RID: 1431 RVA: 0x00014424 File Offset: 0x00012624
		// (set) Token: 0x06000598 RID: 1432 RVA: 0x00014441 File Offset: 0x00012641
		[XmlAttribute("TenGoi")]
		[Bindable(true)]
		public string TenGoi
		{
			get
			{
				return base.GetColumnValue<string>(DmucGoikham.Columns.TenGoi);
			}
			set
			{
				base.SetColumnValue(DmucGoikham.Columns.TenGoi, value);
			}
		}

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x06000599 RID: 1433 RVA: 0x00014454 File Offset: 0x00012654
		// (set) Token: 0x0600059A RID: 1434 RVA: 0x00014471 File Offset: 0x00012671
		[Bindable(true)]
		[XmlAttribute("DonGia")]
		public decimal DonGia
		{
			get
			{
				return base.GetColumnValue<decimal>(DmucGoikham.Columns.DonGia);
			}
			set
			{
				base.SetColumnValue(DmucGoikham.Columns.DonGia, value);
			}
		}

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x0600059B RID: 1435 RVA: 0x00014488 File Offset: 0x00012688
		// (set) Token: 0x0600059C RID: 1436 RVA: 0x000144A5 File Offset: 0x000126A5
		[XmlAttribute("Maloaigoi")]
		[Bindable(true)]
		public string Maloaigoi
		{
			get
			{
				return base.GetColumnValue<string>(DmucGoikham.Columns.Maloaigoi);
			}
			set
			{
				base.SetColumnValue(DmucGoikham.Columns.Maloaigoi, value);
			}
		}

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x0600059D RID: 1437 RVA: 0x000144B8 File Offset: 0x000126B8
		// (set) Token: 0x0600059E RID: 1438 RVA: 0x000144D5 File Offset: 0x000126D5
		[XmlAttribute("Noitru")]
		[Bindable(true)]
		public byte Noitru
		{
			get
			{
				return base.GetColumnValue<byte>(DmucGoikham.Columns.Noitru);
			}
			set
			{
				base.SetColumnValue(DmucGoikham.Columns.Noitru, value);
			}
		}

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x0600059F RID: 1439 RVA: 0x000144EC File Offset: 0x000126EC
		// (set) Token: 0x060005A0 RID: 1440 RVA: 0x00014509 File Offset: 0x00012709
		[Bindable(true)]
		[XmlAttribute("SongaySudung")]
		public short? SongaySudung
		{
			get
			{
				return base.GetColumnValue<short?>(DmucGoikham.Columns.SongaySudung);
			}
			set
			{
				base.SetColumnValue(DmucGoikham.Columns.SongaySudung, value);
			}
		}

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x060005A1 RID: 1441 RVA: 0x00014520 File Offset: 0x00012720
		// (set) Token: 0x060005A2 RID: 1442 RVA: 0x0001453D File Offset: 0x0001273D
		[XmlAttribute("LagoiMaukiemnghiem")]
		[Bindable(true)]
		public byte LagoiMaukiemnghiem
		{
			get
			{
				return base.GetColumnValue<byte>(DmucGoikham.Columns.LagoiMaukiemnghiem);
			}
			set
			{
				base.SetColumnValue(DmucGoikham.Columns.LagoiMaukiemnghiem, value);
			}
		}

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x060005A3 RID: 1443 RVA: 0x00014554 File Offset: 0x00012754
		// (set) Token: 0x060005A4 RID: 1444 RVA: 0x00014571 File Offset: 0x00012771
		[Bindable(true)]
		[XmlAttribute("Motathem")]
		public string Motathem
		{
			get
			{
				return base.GetColumnValue<string>(DmucGoikham.Columns.Motathem);
			}
			set
			{
				base.SetColumnValue(DmucGoikham.Columns.Motathem, value);
			}
		}

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x060005A5 RID: 1445 RVA: 0x00014584 File Offset: 0x00012784
		// (set) Token: 0x060005A6 RID: 1446 RVA: 0x000145A1 File Offset: 0x000127A1
		[Bindable(true)]
		[XmlAttribute("NguoiTao")]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(DmucGoikham.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(DmucGoikham.Columns.NguoiTao, value);
			}
		}

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x060005A7 RID: 1447 RVA: 0x000145B4 File Offset: 0x000127B4
		// (set) Token: 0x060005A8 RID: 1448 RVA: 0x000145D1 File Offset: 0x000127D1
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
		public DateTime NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime>(DmucGoikham.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(DmucGoikham.Columns.NgayTao, value);
			}
		}

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x060005A9 RID: 1449 RVA: 0x000145E8 File Offset: 0x000127E8
		// (set) Token: 0x060005AA RID: 1450 RVA: 0x00014605 File Offset: 0x00012805
		[Bindable(true)]
		[XmlAttribute("NguoiSua")]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(DmucGoikham.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(DmucGoikham.Columns.NguoiSua, value);
			}
		}

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x060005AB RID: 1451 RVA: 0x00014618 File Offset: 0x00012818
		// (set) Token: 0x060005AC RID: 1452 RVA: 0x00014635 File Offset: 0x00012835
		[Bindable(true)]
		[XmlAttribute("NgaySua")]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(DmucGoikham.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(DmucGoikham.Columns.NgaySua, value);
			}
		}

		// Token: 0x060005AD RID: 1453 RVA: 0x0001464C File Offset: 0x0001284C
		public static void Insert(string varMaGoi, string varTenGoi, decimal varDonGia, string varMaloaigoi, byte varNoitru, short? varSongaySudung, byte varLagoiMaukiemnghiem, string varMotathem, string varNguoiTao, DateTime varNgayTao, string varNguoiSua, DateTime? varNgaySua)
		{
			DmucGoikham dmucGoikham = new DmucGoikham();
			dmucGoikham.MaGoi = varMaGoi;
			dmucGoikham.TenGoi = varTenGoi;
			dmucGoikham.DonGia = varDonGia;
			dmucGoikham.Maloaigoi = varMaloaigoi;
			dmucGoikham.Noitru = varNoitru;
			dmucGoikham.SongaySudung = varSongaySudung;
			dmucGoikham.LagoiMaukiemnghiem = varLagoiMaukiemnghiem;
			dmucGoikham.Motathem = varMotathem;
			dmucGoikham.NguoiTao = varNguoiTao;
			dmucGoikham.NgayTao = varNgayTao;
			dmucGoikham.NguoiSua = varNguoiSua;
			dmucGoikham.NgaySua = varNgaySua;
			if (HttpContext.Current != null)
			{
				dmucGoikham.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucGoikham.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x060005AE RID: 1454 RVA: 0x00014708 File Offset: 0x00012908
		public static void Update(int varIdGoi, string varMaGoi, string varTenGoi, decimal varDonGia, string varMaloaigoi, byte varNoitru, short? varSongaySudung, byte varLagoiMaukiemnghiem, string varMotathem, string varNguoiTao, DateTime varNgayTao, string varNguoiSua, DateTime? varNgaySua)
		{
			DmucGoikham dmucGoikham = new DmucGoikham();
			dmucGoikham.IdGoi = varIdGoi;
			dmucGoikham.MaGoi = varMaGoi;
			dmucGoikham.TenGoi = varTenGoi;
			dmucGoikham.DonGia = varDonGia;
			dmucGoikham.Maloaigoi = varMaloaigoi;
			dmucGoikham.Noitru = varNoitru;
			dmucGoikham.SongaySudung = varSongaySudung;
			dmucGoikham.LagoiMaukiemnghiem = varLagoiMaukiemnghiem;
			dmucGoikham.Motathem = varMotathem;
			dmucGoikham.NguoiTao = varNguoiTao;
			dmucGoikham.NgayTao = varNgayTao;
			dmucGoikham.NguoiSua = varNguoiSua;
			dmucGoikham.NgaySua = varNgaySua;
			dmucGoikham.IsNew = false;
			if (HttpContext.Current != null)
			{
				dmucGoikham.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucGoikham.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x060005AF RID: 1455 RVA: 0x000147D4 File Offset: 0x000129D4
		public static TableSchema.TableColumn IdGoiColumn
		{
			get
			{
				return DmucGoikham.Schema.Columns[0];
			}
		}

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x060005B0 RID: 1456 RVA: 0x000147F8 File Offset: 0x000129F8
		public static TableSchema.TableColumn MaGoiColumn
		{
			get
			{
				return DmucGoikham.Schema.Columns[1];
			}
		}

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x060005B1 RID: 1457 RVA: 0x0001481C File Offset: 0x00012A1C
		public static TableSchema.TableColumn TenGoiColumn
		{
			get
			{
				return DmucGoikham.Schema.Columns[2];
			}
		}

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x060005B2 RID: 1458 RVA: 0x00014840 File Offset: 0x00012A40
		public static TableSchema.TableColumn DonGiaColumn
		{
			get
			{
				return DmucGoikham.Schema.Columns[3];
			}
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x060005B3 RID: 1459 RVA: 0x00014864 File Offset: 0x00012A64
		public static TableSchema.TableColumn MaloaigoiColumn
		{
			get
			{
				return DmucGoikham.Schema.Columns[4];
			}
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x060005B4 RID: 1460 RVA: 0x00014888 File Offset: 0x00012A88
		public static TableSchema.TableColumn NoitruColumn
		{
			get
			{
				return DmucGoikham.Schema.Columns[5];
			}
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x060005B5 RID: 1461 RVA: 0x000148AC File Offset: 0x00012AAC
		public static TableSchema.TableColumn SongaySudungColumn
		{
			get
			{
				return DmucGoikham.Schema.Columns[6];
			}
		}

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x060005B6 RID: 1462 RVA: 0x000148D0 File Offset: 0x00012AD0
		public static TableSchema.TableColumn LagoiMaukiemnghiemColumn
		{
			get
			{
				return DmucGoikham.Schema.Columns[7];
			}
		}

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x060005B7 RID: 1463 RVA: 0x000148F4 File Offset: 0x00012AF4
		public static TableSchema.TableColumn MotathemColumn
		{
			get
			{
				return DmucGoikham.Schema.Columns[8];
			}
		}

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x060005B8 RID: 1464 RVA: 0x00014918 File Offset: 0x00012B18
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return DmucGoikham.Schema.Columns[9];
			}
		}

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x060005B9 RID: 1465 RVA: 0x0001493C File Offset: 0x00012B3C
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return DmucGoikham.Schema.Columns[10];
			}
		}

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x060005BA RID: 1466 RVA: 0x00014960 File Offset: 0x00012B60
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return DmucGoikham.Schema.Columns[11];
			}
		}

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x060005BB RID: 1467 RVA: 0x00014984 File Offset: 0x00012B84
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return DmucGoikham.Schema.Columns[12];
			}
		}

		// Token: 0x060005BC RID: 1468 RVA: 0x000149A8 File Offset: 0x00012BA8
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060005BD RID: 1469 RVA: 0x000149C0 File Offset: 0x00012BC0
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060005BE RID: 1470 RVA: 0x000149D8 File Offset: 0x00012BD8
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060005BF RID: 1471 RVA: 0x000149E0 File Offset: 0x00012BE0
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060005C0 RID: 1472 RVA: 0x000149E9 File Offset: 0x00012BE9
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060005C1 RID: 1473 RVA: 0x000149F2 File Offset: 0x00012BF2
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060005C2 RID: 1474 RVA: 0x000149FC File Offset: 0x00012BFC
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060005C3 RID: 1475 RVA: 0x00014A14 File Offset: 0x00012C14
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060005C4 RID: 1476 RVA: 0x00014A2C File Offset: 0x00012C2C
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060005C5 RID: 1477 RVA: 0x00014A44 File Offset: 0x00012C44
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060005C6 RID: 1478 RVA: 0x00014A5C File Offset: 0x00012C5C
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060005C7 RID: 1479 RVA: 0x00014A74 File Offset: 0x00012C74
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060005C8 RID: 1480 RVA: 0x00014A8B File Offset: 0x00012C8B
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060005C9 RID: 1481 RVA: 0x00014A93 File Offset: 0x00012C93
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060005CA RID: 1482 RVA: 0x00014A9B File Offset: 0x00012C9B
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060005CB RID: 1483 RVA: 0x00014AA4 File Offset: 0x00012CA4
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060005CC RID: 1484 RVA: 0x00014ABC File Offset: 0x00012CBC
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060005CD RID: 1485 RVA: 0x00014AD4 File Offset: 0x00012CD4
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060005CE RID: 1486 RVA: 0x00014AEC File Offset: 0x00012CEC
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060005CF RID: 1487 RVA: 0x00014B03 File Offset: 0x00012D03
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060005D0 RID: 1488 RVA: 0x00014B10 File Offset: 0x00012D10
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060005D1 RID: 1489 RVA: 0x00014B28 File Offset: 0x00012D28
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060005D2 RID: 1490 RVA: 0x00014B40 File Offset: 0x00012D40
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060005D3 RID: 1491 RVA: 0x00014B58 File Offset: 0x00012D58
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060005D4 RID: 1492 RVA: 0x00014B70 File Offset: 0x00012D70
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060005D5 RID: 1493 RVA: 0x00014B88 File Offset: 0x00012D88
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060005D6 RID: 1494 RVA: 0x00014B94 File Offset: 0x00012D94
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060005D7 RID: 1495 RVA: 0x00014BAB File Offset: 0x00012DAB
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060005D8 RID: 1496 RVA: 0x00014BB4 File Offset: 0x00012DB4
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060005D9 RID: 1497 RVA: 0x00014BC0 File Offset: 0x00012DC0
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060005DA RID: 1498 RVA: 0x00014BD7 File Offset: 0x00012DD7
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060005DB RID: 1499 RVA: 0x00014BDF File Offset: 0x00012DDF
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060005DC RID: 1500 RVA: 0x00014BE7 File Offset: 0x00012DE7
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060005DD RID: 1501 RVA: 0x00014BF0 File Offset: 0x00012DF0
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060005DE RID: 1502 RVA: 0x00014C07 File Offset: 0x00012E07
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x060005DF RID: 1503 RVA: 0x00014C10 File Offset: 0x00012E10
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060005E0 RID: 1504 RVA: 0x00014C27 File Offset: 0x00012E27
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x060005E1 RID: 1505 RVA: 0x00014C30 File Offset: 0x00012E30
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060005E2 RID: 1506 RVA: 0x00014C48 File Offset: 0x00012E48
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060005E3 RID: 1507 RVA: 0x00014C60 File Offset: 0x00012E60
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x0200003C RID: 60
		public struct Columns
		{
			// Token: 0x04000167 RID: 359
			public static string IdGoi = "id_goi";

			// Token: 0x04000168 RID: 360
			public static string MaGoi = "ma_goi";

			// Token: 0x04000169 RID: 361
			public static string TenGoi = "ten_goi";

			// Token: 0x0400016A RID: 362
			public static string DonGia = "don_gia";

			// Token: 0x0400016B RID: 363
			public static string Maloaigoi = "maloaigoi";

			// Token: 0x0400016C RID: 364
			public static string Noitru = "noitru";

			// Token: 0x0400016D RID: 365
			public static string SongaySudung = "songay_sudung";

			// Token: 0x0400016E RID: 366
			public static string LagoiMaukiemnghiem = "lagoi_maukiemnghiem";

			// Token: 0x0400016F RID: 367
			public static string Motathem = "motathem";

			// Token: 0x04000170 RID: 368
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000171 RID: 369
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000172 RID: 370
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000173 RID: 371
			public static string NgaySua = "ngay_sua";
		}
	}
}
