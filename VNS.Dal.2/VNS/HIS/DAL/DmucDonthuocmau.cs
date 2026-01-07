using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200003F RID: 63
	[Serializable]
	public class DmucDonthuocmau : ActiveRecord<DmucDonthuocmau>, IActiveRecord, IRecordBase
	{
		// Token: 0x06000647 RID: 1607 RVA: 0x000164D0 File Offset: 0x000146D0
		public DmucDonthuocmau()
		{
			DmucDonthuocmau.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06000648 RID: 1608 RVA: 0x000164EF File Offset: 0x000146EF
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06000649 RID: 1609 RVA: 0x000164FC File Offset: 0x000146FC
		public DmucDonthuocmau(bool useDatabaseDefaults)
		{
			DmucDonthuocmau.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x0600064A RID: 1610 RVA: 0x0001652E File Offset: 0x0001472E
		public DmucDonthuocmau(object keyID)
		{
			DmucDonthuocmau.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x0600064B RID: 1611 RVA: 0x0001654E File Offset: 0x0001474E
		public DmucDonthuocmau(string columnName, object columnValue)
		{
			DmucDonthuocmau.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x0600064C RID: 1612 RVA: 0x0001656F File Offset: 0x0001476F
		protected static void SetSQLProps()
		{
			DmucDonthuocmau.GetTableSchema();
		}

		// Token: 0x0600064D RID: 1613 RVA: 0x00016578 File Offset: 0x00014778
		public static Query CreateQuery()
		{
			return new Query(DmucDonthuocmau.Schema);
		}

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x0600064E RID: 1614 RVA: 0x00016594 File Offset: 0x00014794
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<DmucDonthuocmau>.BaseSchema == null)
				{
					DmucDonthuocmau.SetSQLProps();
				}
				return RecordBase<DmucDonthuocmau>.BaseSchema;
			}
		}

		// Token: 0x0600064F RID: 1615 RVA: 0x000165C0 File Offset: 0x000147C0
		private static void GetTableSchema()
		{
			if (!RecordBase<DmucDonthuocmau>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("dmuc_donthuocmau", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "Id";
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
				tableColumn2.ColumnName = "ma_donthuoc";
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
				tableColumn3.ColumnName = "ten_donthuoc";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 50;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = true;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "mota_them";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 50;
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
				tableColumn5.MaxLength = 20;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = true;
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
				tableColumn6.IsNullable = true;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "nguoi_sua";
				tableColumn7.DataType = DbType.String;
				tableColumn7.MaxLength = 20;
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
				tableColumn9.ColumnName = "loai_don";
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
				tableColumn10.ColumnName = "loainhom";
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
				RecordBase<DmucDonthuocmau>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("dmuc_donthuocmau", table);
			}
		}

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x06000650 RID: 1616 RVA: 0x00016AF4 File Offset: 0x00014CF4
		// (set) Token: 0x06000651 RID: 1617 RVA: 0x00016B11 File Offset: 0x00014D11
		[Bindable(true)]
		[XmlAttribute("Id")]
		public int Id
		{
			get
			{
				return base.GetColumnValue<int>(DmucDonthuocmau.Columns.Id);
			}
			set
			{
				base.SetColumnValue(DmucDonthuocmau.Columns.Id, value);
			}
		}

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x06000652 RID: 1618 RVA: 0x00016B28 File Offset: 0x00014D28
		// (set) Token: 0x06000653 RID: 1619 RVA: 0x00016B45 File Offset: 0x00014D45
		[XmlAttribute("MaDonthuoc")]
		[Bindable(true)]
		public string MaDonthuoc
		{
			get
			{
				return base.GetColumnValue<string>(DmucDonthuocmau.Columns.MaDonthuoc);
			}
			set
			{
				base.SetColumnValue(DmucDonthuocmau.Columns.MaDonthuoc, value);
			}
		}

		// Token: 0x17000260 RID: 608
		// (get) Token: 0x06000654 RID: 1620 RVA: 0x00016B58 File Offset: 0x00014D58
		// (set) Token: 0x06000655 RID: 1621 RVA: 0x00016B75 File Offset: 0x00014D75
		[Bindable(true)]
		[XmlAttribute("TenDonthuoc")]
		public string TenDonthuoc
		{
			get
			{
				return base.GetColumnValue<string>(DmucDonthuocmau.Columns.TenDonthuoc);
			}
			set
			{
				base.SetColumnValue(DmucDonthuocmau.Columns.TenDonthuoc, value);
			}
		}

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x06000656 RID: 1622 RVA: 0x00016B88 File Offset: 0x00014D88
		// (set) Token: 0x06000657 RID: 1623 RVA: 0x00016BA5 File Offset: 0x00014DA5
		[XmlAttribute("MotaThem")]
		[Bindable(true)]
		public string MotaThem
		{
			get
			{
				return base.GetColumnValue<string>(DmucDonthuocmau.Columns.MotaThem);
			}
			set
			{
				base.SetColumnValue(DmucDonthuocmau.Columns.MotaThem, value);
			}
		}

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x06000658 RID: 1624 RVA: 0x00016BB8 File Offset: 0x00014DB8
		// (set) Token: 0x06000659 RID: 1625 RVA: 0x00016BD5 File Offset: 0x00014DD5
		[Bindable(true)]
		[XmlAttribute("NguoiTao")]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(DmucDonthuocmau.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(DmucDonthuocmau.Columns.NguoiTao, value);
			}
		}

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x0600065A RID: 1626 RVA: 0x00016BE8 File Offset: 0x00014DE8
		// (set) Token: 0x0600065B RID: 1627 RVA: 0x00016C05 File Offset: 0x00014E05
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
		public DateTime? NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(DmucDonthuocmau.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(DmucDonthuocmau.Columns.NgayTao, value);
			}
		}

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x0600065C RID: 1628 RVA: 0x00016C1C File Offset: 0x00014E1C
		// (set) Token: 0x0600065D RID: 1629 RVA: 0x00016C39 File Offset: 0x00014E39
		[XmlAttribute("NguoiSua")]
		[Bindable(true)]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(DmucDonthuocmau.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(DmucDonthuocmau.Columns.NguoiSua, value);
			}
		}

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x0600065E RID: 1630 RVA: 0x00016C4C File Offset: 0x00014E4C
		// (set) Token: 0x0600065F RID: 1631 RVA: 0x00016C69 File Offset: 0x00014E69
		[XmlAttribute("NgaySua")]
		[Bindable(true)]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(DmucDonthuocmau.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(DmucDonthuocmau.Columns.NgaySua, value);
			}
		}

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x06000660 RID: 1632 RVA: 0x00016C80 File Offset: 0x00014E80
		// (set) Token: 0x06000661 RID: 1633 RVA: 0x00016C9D File Offset: 0x00014E9D
		[Bindable(true)]
		[XmlAttribute("LoaiDon")]
		public string LoaiDon
		{
			get
			{
				return base.GetColumnValue<string>(DmucDonthuocmau.Columns.LoaiDon);
			}
			set
			{
				base.SetColumnValue(DmucDonthuocmau.Columns.LoaiDon, value);
			}
		}

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x06000662 RID: 1634 RVA: 0x00016CB0 File Offset: 0x00014EB0
		// (set) Token: 0x06000663 RID: 1635 RVA: 0x00016CCD File Offset: 0x00014ECD
		[Bindable(true)]
		[XmlAttribute("Loainhom")]
		public string Loainhom
		{
			get
			{
				return base.GetColumnValue<string>(DmucDonthuocmau.Columns.Loainhom);
			}
			set
			{
				base.SetColumnValue(DmucDonthuocmau.Columns.Loainhom, value);
			}
		}

		// Token: 0x06000664 RID: 1636 RVA: 0x00016CE0 File Offset: 0x00014EE0
		public static void Insert(string varMaDonthuoc, string varTenDonthuoc, string varMotaThem, string varNguoiTao, DateTime? varNgayTao, string varNguoiSua, DateTime? varNgaySua, string varLoaiDon, string varLoainhom)
		{
			DmucDonthuocmau dmucDonthuocmau = new DmucDonthuocmau();
			dmucDonthuocmau.MaDonthuoc = varMaDonthuoc;
			dmucDonthuocmau.TenDonthuoc = varTenDonthuoc;
			dmucDonthuocmau.MotaThem = varMotaThem;
			dmucDonthuocmau.NguoiTao = varNguoiTao;
			dmucDonthuocmau.NgayTao = varNgayTao;
			dmucDonthuocmau.NguoiSua = varNguoiSua;
			dmucDonthuocmau.NgaySua = varNgaySua;
			dmucDonthuocmau.LoaiDon = varLoaiDon;
			dmucDonthuocmau.Loainhom = varLoainhom;
			if (HttpContext.Current != null)
			{
				dmucDonthuocmau.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucDonthuocmau.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06000665 RID: 1637 RVA: 0x00016D80 File Offset: 0x00014F80
		public static void Update(int varId, string varMaDonthuoc, string varTenDonthuoc, string varMotaThem, string varNguoiTao, DateTime? varNgayTao, string varNguoiSua, DateTime? varNgaySua, string varLoaiDon, string varLoainhom)
		{
			DmucDonthuocmau dmucDonthuocmau = new DmucDonthuocmau();
			dmucDonthuocmau.Id = varId;
			dmucDonthuocmau.MaDonthuoc = varMaDonthuoc;
			dmucDonthuocmau.TenDonthuoc = varTenDonthuoc;
			dmucDonthuocmau.MotaThem = varMotaThem;
			dmucDonthuocmau.NguoiTao = varNguoiTao;
			dmucDonthuocmau.NgayTao = varNgayTao;
			dmucDonthuocmau.NguoiSua = varNguoiSua;
			dmucDonthuocmau.NgaySua = varNgaySua;
			dmucDonthuocmau.LoaiDon = varLoaiDon;
			dmucDonthuocmau.Loainhom = varLoainhom;
			dmucDonthuocmau.IsNew = false;
			if (HttpContext.Current != null)
			{
				dmucDonthuocmau.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucDonthuocmau.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x06000666 RID: 1638 RVA: 0x00016E34 File Offset: 0x00015034
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return DmucDonthuocmau.Schema.Columns[0];
			}
		}

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x06000667 RID: 1639 RVA: 0x00016E58 File Offset: 0x00015058
		public static TableSchema.TableColumn MaDonthuocColumn
		{
			get
			{
				return DmucDonthuocmau.Schema.Columns[1];
			}
		}

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x06000668 RID: 1640 RVA: 0x00016E7C File Offset: 0x0001507C
		public static TableSchema.TableColumn TenDonthuocColumn
		{
			get
			{
				return DmucDonthuocmau.Schema.Columns[2];
			}
		}

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x06000669 RID: 1641 RVA: 0x00016EA0 File Offset: 0x000150A0
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return DmucDonthuocmau.Schema.Columns[3];
			}
		}

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x0600066A RID: 1642 RVA: 0x00016EC4 File Offset: 0x000150C4
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return DmucDonthuocmau.Schema.Columns[4];
			}
		}

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x0600066B RID: 1643 RVA: 0x00016EE8 File Offset: 0x000150E8
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return DmucDonthuocmau.Schema.Columns[5];
			}
		}

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x0600066C RID: 1644 RVA: 0x00016F0C File Offset: 0x0001510C
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return DmucDonthuocmau.Schema.Columns[6];
			}
		}

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x0600066D RID: 1645 RVA: 0x00016F30 File Offset: 0x00015130
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return DmucDonthuocmau.Schema.Columns[7];
			}
		}

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x0600066E RID: 1646 RVA: 0x00016F54 File Offset: 0x00015154
		public static TableSchema.TableColumn LoaiDonColumn
		{
			get
			{
				return DmucDonthuocmau.Schema.Columns[8];
			}
		}

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x0600066F RID: 1647 RVA: 0x00016F78 File Offset: 0x00015178
		public static TableSchema.TableColumn LoainhomColumn
		{
			get
			{
				return DmucDonthuocmau.Schema.Columns[9];
			}
		}

		// Token: 0x06000670 RID: 1648 RVA: 0x00016F9C File Offset: 0x0001519C
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06000671 RID: 1649 RVA: 0x00016FB4 File Offset: 0x000151B4
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06000672 RID: 1650 RVA: 0x00016FCC File Offset: 0x000151CC
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06000673 RID: 1651 RVA: 0x00016FD4 File Offset: 0x000151D4
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000674 RID: 1652 RVA: 0x00016FDD File Offset: 0x000151DD
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000675 RID: 1653 RVA: 0x00016FE6 File Offset: 0x000151E6
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000676 RID: 1654 RVA: 0x00016FF0 File Offset: 0x000151F0
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06000677 RID: 1655 RVA: 0x00017008 File Offset: 0x00015208
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06000678 RID: 1656 RVA: 0x00017020 File Offset: 0x00015220
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06000679 RID: 1657 RVA: 0x00017038 File Offset: 0x00015238
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x0600067A RID: 1658 RVA: 0x00017050 File Offset: 0x00015250
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x0600067B RID: 1659 RVA: 0x00017068 File Offset: 0x00015268
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x0600067C RID: 1660 RVA: 0x0001707F File Offset: 0x0001527F
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x0600067D RID: 1661 RVA: 0x00017087 File Offset: 0x00015287
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x0600067E RID: 1662 RVA: 0x0001708F File Offset: 0x0001528F
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x0600067F RID: 1663 RVA: 0x00017098 File Offset: 0x00015298
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06000680 RID: 1664 RVA: 0x000170B0 File Offset: 0x000152B0
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06000681 RID: 1665 RVA: 0x000170C8 File Offset: 0x000152C8
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06000682 RID: 1666 RVA: 0x000170E0 File Offset: 0x000152E0
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06000683 RID: 1667 RVA: 0x000170F7 File Offset: 0x000152F7
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06000684 RID: 1668 RVA: 0x00017104 File Offset: 0x00015304
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06000685 RID: 1669 RVA: 0x0001711C File Offset: 0x0001531C
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06000686 RID: 1670 RVA: 0x00017134 File Offset: 0x00015334
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06000687 RID: 1671 RVA: 0x0001714C File Offset: 0x0001534C
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06000688 RID: 1672 RVA: 0x00017164 File Offset: 0x00015364
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06000689 RID: 1673 RVA: 0x0001717C File Offset: 0x0001537C
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x0600068A RID: 1674 RVA: 0x00017188 File Offset: 0x00015388
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x0600068B RID: 1675 RVA: 0x0001719F File Offset: 0x0001539F
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x0600068C RID: 1676 RVA: 0x000171A8 File Offset: 0x000153A8
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x0600068D RID: 1677 RVA: 0x000171B4 File Offset: 0x000153B4
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x0600068E RID: 1678 RVA: 0x000171CB File Offset: 0x000153CB
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x0600068F RID: 1679 RVA: 0x000171D3 File Offset: 0x000153D3
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06000690 RID: 1680 RVA: 0x000171DB File Offset: 0x000153DB
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06000691 RID: 1681 RVA: 0x000171E4 File Offset: 0x000153E4
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06000692 RID: 1682 RVA: 0x000171FB File Offset: 0x000153FB
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06000693 RID: 1683 RVA: 0x00017204 File Offset: 0x00015404
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06000694 RID: 1684 RVA: 0x0001721B File Offset: 0x0001541B
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06000695 RID: 1685 RVA: 0x00017224 File Offset: 0x00015424
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06000696 RID: 1686 RVA: 0x0001723C File Offset: 0x0001543C
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06000697 RID: 1687 RVA: 0x00017254 File Offset: 0x00015454
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000040 RID: 64
		public struct Columns
		{
			// Token: 0x040001B9 RID: 441
			public static string Id = "Id";

			// Token: 0x040001BA RID: 442
			public static string MaDonthuoc = "ma_donthuoc";

			// Token: 0x040001BB RID: 443
			public static string TenDonthuoc = "ten_donthuoc";

			// Token: 0x040001BC RID: 444
			public static string MotaThem = "mota_them";

			// Token: 0x040001BD RID: 445
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x040001BE RID: 446
			public static string NgayTao = "ngay_tao";

			// Token: 0x040001BF RID: 447
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x040001C0 RID: 448
			public static string NgaySua = "ngay_sua";

			// Token: 0x040001C1 RID: 449
			public static string LoaiDon = "loai_don";

			// Token: 0x040001C2 RID: 450
			public static string Loainhom = "loainhom";
		}
	}
}
