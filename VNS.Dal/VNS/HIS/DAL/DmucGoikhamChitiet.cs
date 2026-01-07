using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200003E RID: 62
	[Serializable]
	public class DmucGoikhamChitiet : ActiveRecord<DmucGoikhamChitiet>, IActiveRecord, IRecordBase
	{
		// Token: 0x060005E7 RID: 1511 RVA: 0x00014E10 File Offset: 0x00013010
		public DmucGoikhamChitiet()
		{
			DmucGoikhamChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060005E8 RID: 1512 RVA: 0x00014E2F File Offset: 0x0001302F
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060005E9 RID: 1513 RVA: 0x00014E3C File Offset: 0x0001303C
		public DmucGoikhamChitiet(bool useDatabaseDefaults)
		{
			DmucGoikhamChitiet.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060005EA RID: 1514 RVA: 0x00014E6E File Offset: 0x0001306E
		public DmucGoikhamChitiet(object keyID)
		{
			DmucGoikhamChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060005EB RID: 1515 RVA: 0x00014E8E File Offset: 0x0001308E
		public DmucGoikhamChitiet(string columnName, object columnValue)
		{
			DmucGoikhamChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060005EC RID: 1516 RVA: 0x00014EAF File Offset: 0x000130AF
		protected static void SetSQLProps()
		{
			DmucGoikhamChitiet.GetTableSchema();
		}

		// Token: 0x060005ED RID: 1517 RVA: 0x00014EB8 File Offset: 0x000130B8
		public static Query CreateQuery()
		{
			return new Query(DmucGoikhamChitiet.Schema);
		}

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x060005EE RID: 1518 RVA: 0x00014ED4 File Offset: 0x000130D4
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<DmucGoikhamChitiet>.BaseSchema == null)
				{
					DmucGoikhamChitiet.SetSQLProps();
				}
				return RecordBase<DmucGoikhamChitiet>.BaseSchema;
			}
		}

		// Token: 0x060005EF RID: 1519 RVA: 0x00014F00 File Offset: 0x00013100
		private static void GetTableSchema()
		{
			if (!RecordBase<DmucGoikhamChitiet>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("dmuc_goikham_chitiet", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_chitiet";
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
				tableColumn2.ColumnName = "id_goi";
				tableColumn2.DataType = DbType.Int32;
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
				tableColumn3.ColumnName = "id_dichvu";
				tableColumn3.DataType = DbType.Int32;
				tableColumn3.MaxLength = 0;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "id_chitietdichvu";
				tableColumn4.DataType = DbType.Int32;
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
				tableColumn5.ColumnName = "so_luong";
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
				tableColumn6.ColumnName = "kieu_chitiet";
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
				tableColumn7.ColumnName = "tu_tuc";
				tableColumn7.DataType = DbType.Byte;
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
				tableColumn8.ColumnName = "nguoi_tao";
				tableColumn8.DataType = DbType.String;
				tableColumn8.MaxLength = 30;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = false;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "ngay_tao";
				tableColumn9.DataType = DbType.DateTime;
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
				tableColumn10.ColumnName = "nguoi_sua";
				tableColumn10.DataType = DbType.String;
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
				RecordBase<DmucGoikhamChitiet>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("dmuc_goikham_chitiet", table);
			}
		}

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x060005F0 RID: 1520 RVA: 0x000154A8 File Offset: 0x000136A8
		// (set) Token: 0x060005F1 RID: 1521 RVA: 0x000154C5 File Offset: 0x000136C5
		[XmlAttribute("IdChitiet")]
		[Bindable(true)]
		public int IdChitiet
		{
			get
			{
				return base.GetColumnValue<int>(DmucGoikhamChitiet.Columns.IdChitiet);
			}
			set
			{
				base.SetColumnValue(DmucGoikhamChitiet.Columns.IdChitiet, value);
			}
		}

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x060005F2 RID: 1522 RVA: 0x000154DC File Offset: 0x000136DC
		// (set) Token: 0x060005F3 RID: 1523 RVA: 0x000154F9 File Offset: 0x000136F9
		[Bindable(true)]
		[XmlAttribute("IdGoi")]
		public int IdGoi
		{
			get
			{
				return base.GetColumnValue<int>(DmucGoikhamChitiet.Columns.IdGoi);
			}
			set
			{
				base.SetColumnValue(DmucGoikhamChitiet.Columns.IdGoi, value);
			}
		}

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x060005F4 RID: 1524 RVA: 0x00015510 File Offset: 0x00013710
		// (set) Token: 0x060005F5 RID: 1525 RVA: 0x0001552D File Offset: 0x0001372D
		[Bindable(true)]
		[XmlAttribute("IdDichvu")]
		public int IdDichvu
		{
			get
			{
				return base.GetColumnValue<int>(DmucGoikhamChitiet.Columns.IdDichvu);
			}
			set
			{
				base.SetColumnValue(DmucGoikhamChitiet.Columns.IdDichvu, value);
			}
		}

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x060005F6 RID: 1526 RVA: 0x00015544 File Offset: 0x00013744
		// (set) Token: 0x060005F7 RID: 1527 RVA: 0x00015561 File Offset: 0x00013761
		[XmlAttribute("IdChitietdichvu")]
		[Bindable(true)]
		public int IdChitietdichvu
		{
			get
			{
				return base.GetColumnValue<int>(DmucGoikhamChitiet.Columns.IdChitietdichvu);
			}
			set
			{
				base.SetColumnValue(DmucGoikhamChitiet.Columns.IdChitietdichvu, value);
			}
		}

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x060005F8 RID: 1528 RVA: 0x00015578 File Offset: 0x00013778
		// (set) Token: 0x060005F9 RID: 1529 RVA: 0x00015595 File Offset: 0x00013795
		[XmlAttribute("SoLuong")]
		[Bindable(true)]
		public int SoLuong
		{
			get
			{
				return base.GetColumnValue<int>(DmucGoikhamChitiet.Columns.SoLuong);
			}
			set
			{
				base.SetColumnValue(DmucGoikhamChitiet.Columns.SoLuong, value);
			}
		}

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x060005FA RID: 1530 RVA: 0x000155AC File Offset: 0x000137AC
		// (set) Token: 0x060005FB RID: 1531 RVA: 0x000155C9 File Offset: 0x000137C9
		[XmlAttribute("KieuChitiet")]
		[Bindable(true)]
		public byte KieuChitiet
		{
			get
			{
				return base.GetColumnValue<byte>(DmucGoikhamChitiet.Columns.KieuChitiet);
			}
			set
			{
				base.SetColumnValue(DmucGoikhamChitiet.Columns.KieuChitiet, value);
			}
		}

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x060005FC RID: 1532 RVA: 0x000155E0 File Offset: 0x000137E0
		// (set) Token: 0x060005FD RID: 1533 RVA: 0x000155FD File Offset: 0x000137FD
		[XmlAttribute("TuTuc")]
		[Bindable(true)]
		public byte TuTuc
		{
			get
			{
				return base.GetColumnValue<byte>(DmucGoikhamChitiet.Columns.TuTuc);
			}
			set
			{
				base.SetColumnValue(DmucGoikhamChitiet.Columns.TuTuc, value);
			}
		}

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x060005FE RID: 1534 RVA: 0x00015614 File Offset: 0x00013814
		// (set) Token: 0x060005FF RID: 1535 RVA: 0x00015631 File Offset: 0x00013831
		[Bindable(true)]
		[XmlAttribute("NguoiTao")]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(DmucGoikhamChitiet.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(DmucGoikhamChitiet.Columns.NguoiTao, value);
			}
		}

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x06000600 RID: 1536 RVA: 0x00015644 File Offset: 0x00013844
		// (set) Token: 0x06000601 RID: 1537 RVA: 0x00015661 File Offset: 0x00013861
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
		public DateTime NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime>(DmucGoikhamChitiet.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(DmucGoikhamChitiet.Columns.NgayTao, value);
			}
		}

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x06000602 RID: 1538 RVA: 0x00015678 File Offset: 0x00013878
		// (set) Token: 0x06000603 RID: 1539 RVA: 0x00015695 File Offset: 0x00013895
		[XmlAttribute("NguoiSua")]
		[Bindable(true)]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(DmucGoikhamChitiet.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(DmucGoikhamChitiet.Columns.NguoiSua, value);
			}
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x06000604 RID: 1540 RVA: 0x000156A8 File Offset: 0x000138A8
		// (set) Token: 0x06000605 RID: 1541 RVA: 0x000156C5 File Offset: 0x000138C5
		[Bindable(true)]
		[XmlAttribute("NgaySua")]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(DmucGoikhamChitiet.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(DmucGoikhamChitiet.Columns.NgaySua, value);
			}
		}

		// Token: 0x06000606 RID: 1542 RVA: 0x000156DC File Offset: 0x000138DC
		public static void Insert(int varIdGoi, int varIdDichvu, int varIdChitietdichvu, int varSoLuong, byte varKieuChitiet, byte varTuTuc, string varNguoiTao, DateTime varNgayTao, string varNguoiSua, DateTime? varNgaySua)
		{
			DmucGoikhamChitiet dmucGoikhamChitiet = new DmucGoikhamChitiet();
			dmucGoikhamChitiet.IdGoi = varIdGoi;
			dmucGoikhamChitiet.IdDichvu = varIdDichvu;
			dmucGoikhamChitiet.IdChitietdichvu = varIdChitietdichvu;
			dmucGoikhamChitiet.SoLuong = varSoLuong;
			dmucGoikhamChitiet.KieuChitiet = varKieuChitiet;
			dmucGoikhamChitiet.TuTuc = varTuTuc;
			dmucGoikhamChitiet.NguoiTao = varNguoiTao;
			dmucGoikhamChitiet.NgayTao = varNgayTao;
			dmucGoikhamChitiet.NguoiSua = varNguoiSua;
			dmucGoikhamChitiet.NgaySua = varNgaySua;
			if (HttpContext.Current != null)
			{
				dmucGoikhamChitiet.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucGoikhamChitiet.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06000607 RID: 1543 RVA: 0x00015788 File Offset: 0x00013988
		public static void Update(int varIdChitiet, int varIdGoi, int varIdDichvu, int varIdChitietdichvu, int varSoLuong, byte varKieuChitiet, byte varTuTuc, string varNguoiTao, DateTime varNgayTao, string varNguoiSua, DateTime? varNgaySua)
		{
			DmucGoikhamChitiet dmucGoikhamChitiet = new DmucGoikhamChitiet();
			dmucGoikhamChitiet.IdChitiet = varIdChitiet;
			dmucGoikhamChitiet.IdGoi = varIdGoi;
			dmucGoikhamChitiet.IdDichvu = varIdDichvu;
			dmucGoikhamChitiet.IdChitietdichvu = varIdChitietdichvu;
			dmucGoikhamChitiet.SoLuong = varSoLuong;
			dmucGoikhamChitiet.KieuChitiet = varKieuChitiet;
			dmucGoikhamChitiet.TuTuc = varTuTuc;
			dmucGoikhamChitiet.NguoiTao = varNguoiTao;
			dmucGoikhamChitiet.NgayTao = varNgayTao;
			dmucGoikhamChitiet.NguoiSua = varNguoiSua;
			dmucGoikhamChitiet.NgaySua = varNgaySua;
			dmucGoikhamChitiet.IsNew = false;
			if (HttpContext.Current != null)
			{
				dmucGoikhamChitiet.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucGoikhamChitiet.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x06000608 RID: 1544 RVA: 0x00015844 File Offset: 0x00013A44
		public static TableSchema.TableColumn IdChitietColumn
		{
			get
			{
				return DmucGoikhamChitiet.Schema.Columns[0];
			}
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x06000609 RID: 1545 RVA: 0x00015868 File Offset: 0x00013A68
		public static TableSchema.TableColumn IdGoiColumn
		{
			get
			{
				return DmucGoikhamChitiet.Schema.Columns[1];
			}
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x0600060A RID: 1546 RVA: 0x0001588C File Offset: 0x00013A8C
		public static TableSchema.TableColumn IdDichvuColumn
		{
			get
			{
				return DmucGoikhamChitiet.Schema.Columns[2];
			}
		}

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x0600060B RID: 1547 RVA: 0x000158B0 File Offset: 0x00013AB0
		public static TableSchema.TableColumn IdChitietdichvuColumn
		{
			get
			{
				return DmucGoikhamChitiet.Schema.Columns[3];
			}
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x0600060C RID: 1548 RVA: 0x000158D4 File Offset: 0x00013AD4
		public static TableSchema.TableColumn SoLuongColumn
		{
			get
			{
				return DmucGoikhamChitiet.Schema.Columns[4];
			}
		}

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x0600060D RID: 1549 RVA: 0x000158F8 File Offset: 0x00013AF8
		public static TableSchema.TableColumn KieuChitietColumn
		{
			get
			{
				return DmucGoikhamChitiet.Schema.Columns[5];
			}
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x0600060E RID: 1550 RVA: 0x0001591C File Offset: 0x00013B1C
		public static TableSchema.TableColumn TuTucColumn
		{
			get
			{
				return DmucGoikhamChitiet.Schema.Columns[6];
			}
		}

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x0600060F RID: 1551 RVA: 0x00015940 File Offset: 0x00013B40
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return DmucGoikhamChitiet.Schema.Columns[7];
			}
		}

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x06000610 RID: 1552 RVA: 0x00015964 File Offset: 0x00013B64
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return DmucGoikhamChitiet.Schema.Columns[8];
			}
		}

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x06000611 RID: 1553 RVA: 0x00015988 File Offset: 0x00013B88
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return DmucGoikhamChitiet.Schema.Columns[9];
			}
		}

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x06000612 RID: 1554 RVA: 0x000159AC File Offset: 0x00013BAC
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return DmucGoikhamChitiet.Schema.Columns[10];
			}
		}

		// Token: 0x06000613 RID: 1555 RVA: 0x000159D0 File Offset: 0x00013BD0
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06000614 RID: 1556 RVA: 0x000159E8 File Offset: 0x00013BE8
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06000615 RID: 1557 RVA: 0x00015A00 File Offset: 0x00013C00
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06000616 RID: 1558 RVA: 0x00015A08 File Offset: 0x00013C08
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000617 RID: 1559 RVA: 0x00015A11 File Offset: 0x00013C11
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000618 RID: 1560 RVA: 0x00015A1A File Offset: 0x00013C1A
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000619 RID: 1561 RVA: 0x00015A24 File Offset: 0x00013C24
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x0600061A RID: 1562 RVA: 0x00015A3C File Offset: 0x00013C3C
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x0600061B RID: 1563 RVA: 0x00015A54 File Offset: 0x00013C54
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x0600061C RID: 1564 RVA: 0x00015A6C File Offset: 0x00013C6C
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x0600061D RID: 1565 RVA: 0x00015A84 File Offset: 0x00013C84
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x0600061E RID: 1566 RVA: 0x00015A9C File Offset: 0x00013C9C
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x0600061F RID: 1567 RVA: 0x00015AB3 File Offset: 0x00013CB3
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06000620 RID: 1568 RVA: 0x00015ABB File Offset: 0x00013CBB
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06000621 RID: 1569 RVA: 0x00015AC3 File Offset: 0x00013CC3
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06000622 RID: 1570 RVA: 0x00015ACC File Offset: 0x00013CCC
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06000623 RID: 1571 RVA: 0x00015AE4 File Offset: 0x00013CE4
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06000624 RID: 1572 RVA: 0x00015AFC File Offset: 0x00013CFC
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06000625 RID: 1573 RVA: 0x00015B14 File Offset: 0x00013D14
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06000626 RID: 1574 RVA: 0x00015B2B File Offset: 0x00013D2B
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06000627 RID: 1575 RVA: 0x00015B38 File Offset: 0x00013D38
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06000628 RID: 1576 RVA: 0x00015B50 File Offset: 0x00013D50
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06000629 RID: 1577 RVA: 0x00015B68 File Offset: 0x00013D68
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x0600062A RID: 1578 RVA: 0x00015B80 File Offset: 0x00013D80
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x0600062B RID: 1579 RVA: 0x00015B98 File Offset: 0x00013D98
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x0600062C RID: 1580 RVA: 0x00015BB0 File Offset: 0x00013DB0
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x0600062D RID: 1581 RVA: 0x00015BBC File Offset: 0x00013DBC
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x0600062E RID: 1582 RVA: 0x00015BD3 File Offset: 0x00013DD3
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x0600062F RID: 1583 RVA: 0x00015BDC File Offset: 0x00013DDC
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06000630 RID: 1584 RVA: 0x00015BE8 File Offset: 0x00013DE8
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06000631 RID: 1585 RVA: 0x00015BFF File Offset: 0x00013DFF
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06000632 RID: 1586 RVA: 0x00015C07 File Offset: 0x00013E07
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06000633 RID: 1587 RVA: 0x00015C0F File Offset: 0x00013E0F
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06000634 RID: 1588 RVA: 0x00015C18 File Offset: 0x00013E18
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06000635 RID: 1589 RVA: 0x00015C2F File Offset: 0x00013E2F
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x00015C38 File Offset: 0x00013E38
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06000637 RID: 1591 RVA: 0x00015C4F File Offset: 0x00013E4F
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06000638 RID: 1592 RVA: 0x00015C58 File Offset: 0x00013E58
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06000639 RID: 1593 RVA: 0x00015C70 File Offset: 0x00013E70
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x0600063A RID: 1594 RVA: 0x00015C88 File Offset: 0x00013E88
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x0200003F RID: 63
		public struct Columns
		{
			// Token: 0x04000174 RID: 372
			public static string IdChitiet = "id_chitiet";

			// Token: 0x04000175 RID: 373
			public static string IdGoi = "id_goi";

			// Token: 0x04000176 RID: 374
			public static string IdDichvu = "id_dichvu";

			// Token: 0x04000177 RID: 375
			public static string IdChitietdichvu = "id_chitietdichvu";

			// Token: 0x04000178 RID: 376
			public static string SoLuong = "so_luong";

			// Token: 0x04000179 RID: 377
			public static string KieuChitiet = "kieu_chitiet";

			// Token: 0x0400017A RID: 378
			public static string TuTuc = "tu_tuc";

			// Token: 0x0400017B RID: 379
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x0400017C RID: 380
			public static string NgayTao = "ngay_tao";

			// Token: 0x0400017D RID: 381
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x0400017E RID: 382
			public static string NgaySua = "ngay_sua";
		}
	}
}
