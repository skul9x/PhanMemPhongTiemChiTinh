using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000043 RID: 67
	[Serializable]
	public class DmucKhoaphong : ActiveRecord<DmucKhoaphong>, IActiveRecord, IRecordBase
	{
		// Token: 0x06000650 RID: 1616 RVA: 0x000162F8 File Offset: 0x000144F8
		public DmucKhoaphong()
		{
			DmucKhoaphong.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06000651 RID: 1617 RVA: 0x00016317 File Offset: 0x00014517
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06000652 RID: 1618 RVA: 0x00016324 File Offset: 0x00014524
		public DmucKhoaphong(bool useDatabaseDefaults)
		{
			DmucKhoaphong.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06000653 RID: 1619 RVA: 0x00016356 File Offset: 0x00014556
		public DmucKhoaphong(object keyID)
		{
			DmucKhoaphong.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06000654 RID: 1620 RVA: 0x00016376 File Offset: 0x00014576
		public DmucKhoaphong(string columnName, object columnValue)
		{
			DmucKhoaphong.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06000655 RID: 1621 RVA: 0x00016397 File Offset: 0x00014597
		protected static void SetSQLProps()
		{
			DmucKhoaphong.GetTableSchema();
		}

		// Token: 0x06000656 RID: 1622 RVA: 0x000163A0 File Offset: 0x000145A0
		public static Query CreateQuery()
		{
			return new Query(DmucKhoaphong.Schema);
		}

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x06000657 RID: 1623 RVA: 0x000163BC File Offset: 0x000145BC
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<DmucKhoaphong>.BaseSchema == null)
				{
					DmucKhoaphong.SetSQLProps();
				}
				return RecordBase<DmucKhoaphong>.BaseSchema;
			}
		}

		// Token: 0x06000658 RID: 1624 RVA: 0x000163E8 File Offset: 0x000145E8
		private static void GetTableSchema()
		{
			if (!RecordBase<DmucKhoaphong>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("dmuc_khoaphong", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_khoaphong";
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
				tableColumn2.ColumnName = "ma_khoaphong";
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
				tableColumn3.ColumnName = "ten_khoaphong";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 100;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "ma_cha";
				tableColumn4.DataType = DbType.Int16;
				tableColumn4.MaxLength = 0;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = true;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "((0))";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "stt_hthi";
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
				tableColumn6.ColumnName = "mota_them";
				tableColumn6.DataType = DbType.String;
				tableColumn6.MaxLength = 255;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = true;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "don_gia";
				tableColumn7.DataType = DbType.Currency;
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
				tableColumn8.ColumnName = "tam_ung";
				tableColumn8.DataType = DbType.Currency;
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
				tableColumn9.ColumnName = "noitru_ngoaitru";
				tableColumn9.DataType = DbType.String;
				tableColumn9.MaxLength = 50;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "la_khoacapcuu";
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
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "kieu_khoaphong";
				tableColumn11.DataType = DbType.String;
				tableColumn11.MaxLength = 50;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "phong_chucnang";
				tableColumn12.DataType = DbType.Byte;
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
				tableColumn13.ColumnName = "ma_donvitinh";
				tableColumn13.DataType = DbType.String;
				tableColumn13.MaxLength = 20;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = true;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				tableColumn13.DefaultSetting = "";
				tableColumn13.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "nguoi_tao";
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
				tableColumn15.ColumnName = "ngay_tao";
				tableColumn15.DataType = DbType.DateTime;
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
				tableColumn16.ColumnName = "nguoi_sua";
				tableColumn16.DataType = DbType.String;
				tableColumn16.MaxLength = 50;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = true;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				tableColumn16.DefaultSetting = "";
				tableColumn16.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "ngay_sua";
				tableColumn17.DataType = DbType.DateTime;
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
				tableColumn18.ColumnName = "chi_dan";
				tableColumn18.DataType = DbType.String;
				tableColumn18.MaxLength = 255;
				tableColumn18.AutoIncrement = false;
				tableColumn18.IsNullable = true;
				tableColumn18.IsPrimaryKey = false;
				tableColumn18.IsForeignKey = false;
				tableColumn18.IsReadOnly = false;
				tableColumn18.DefaultSetting = "";
				tableColumn18.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn18);
				TableSchema.TableColumn tableColumn19 = new TableSchema.TableColumn(table);
				tableColumn19.ColumnName = "ma_phong_stt";
				tableColumn19.DataType = DbType.String;
				tableColumn19.MaxLength = 50;
				tableColumn19.AutoIncrement = false;
				tableColumn19.IsNullable = true;
				tableColumn19.IsPrimaryKey = false;
				tableColumn19.IsForeignKey = false;
				tableColumn19.IsReadOnly = false;
				tableColumn19.DefaultSetting = "";
				tableColumn19.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn19);
				RecordBase<DmucKhoaphong>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("dmuc_khoaphong", table);
			}
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x06000659 RID: 1625 RVA: 0x00016D84 File Offset: 0x00014F84
		// (set) Token: 0x0600065A RID: 1626 RVA: 0x00016DA1 File Offset: 0x00014FA1
		[Bindable(true)]
		[XmlAttribute("IdKhoaphong")]
		public short IdKhoaphong
		{
			get
			{
				return base.GetColumnValue<short>(DmucKhoaphong.Columns.IdKhoaphong);
			}
			set
			{
				base.SetColumnValue(DmucKhoaphong.Columns.IdKhoaphong, value);
			}
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x0600065B RID: 1627 RVA: 0x00016DB8 File Offset: 0x00014FB8
		// (set) Token: 0x0600065C RID: 1628 RVA: 0x00016DD5 File Offset: 0x00014FD5
		[Bindable(true)]
		[XmlAttribute("MaKhoaphong")]
		public string MaKhoaphong
		{
			get
			{
				return base.GetColumnValue<string>(DmucKhoaphong.Columns.MaKhoaphong);
			}
			set
			{
				base.SetColumnValue(DmucKhoaphong.Columns.MaKhoaphong, value);
			}
		}

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x0600065D RID: 1629 RVA: 0x00016DE8 File Offset: 0x00014FE8
		// (set) Token: 0x0600065E RID: 1630 RVA: 0x00016E05 File Offset: 0x00015005
		[XmlAttribute("TenKhoaphong")]
		[Bindable(true)]
		public string TenKhoaphong
		{
			get
			{
				return base.GetColumnValue<string>(DmucKhoaphong.Columns.TenKhoaphong);
			}
			set
			{
				base.SetColumnValue(DmucKhoaphong.Columns.TenKhoaphong, value);
			}
		}

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x0600065F RID: 1631 RVA: 0x00016E18 File Offset: 0x00015018
		// (set) Token: 0x06000660 RID: 1632 RVA: 0x00016E35 File Offset: 0x00015035
		[XmlAttribute("MaCha")]
		[Bindable(true)]
		public short? MaCha
		{
			get
			{
				return base.GetColumnValue<short?>(DmucKhoaphong.Columns.MaCha);
			}
			set
			{
				base.SetColumnValue(DmucKhoaphong.Columns.MaCha, value);
			}
		}

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x06000661 RID: 1633 RVA: 0x00016E4C File Offset: 0x0001504C
		// (set) Token: 0x06000662 RID: 1634 RVA: 0x00016E69 File Offset: 0x00015069
		[Bindable(true)]
		[XmlAttribute("SttHthi")]
		public short SttHthi
		{
			get
			{
				return base.GetColumnValue<short>(DmucKhoaphong.Columns.SttHthi);
			}
			set
			{
				base.SetColumnValue(DmucKhoaphong.Columns.SttHthi, value);
			}
		}

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x06000663 RID: 1635 RVA: 0x00016E80 File Offset: 0x00015080
		// (set) Token: 0x06000664 RID: 1636 RVA: 0x00016E9D File Offset: 0x0001509D
		[Bindable(true)]
		[XmlAttribute("MotaThem")]
		public string MotaThem
		{
			get
			{
				return base.GetColumnValue<string>(DmucKhoaphong.Columns.MotaThem);
			}
			set
			{
				base.SetColumnValue(DmucKhoaphong.Columns.MotaThem, value);
			}
		}

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x06000665 RID: 1637 RVA: 0x00016EB0 File Offset: 0x000150B0
		// (set) Token: 0x06000666 RID: 1638 RVA: 0x00016ECD File Offset: 0x000150CD
		[Bindable(true)]
		[XmlAttribute("DonGia")]
		public decimal? DonGia
		{
			get
			{
				return base.GetColumnValue<decimal?>(DmucKhoaphong.Columns.DonGia);
			}
			set
			{
				base.SetColumnValue(DmucKhoaphong.Columns.DonGia, value);
			}
		}

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x06000667 RID: 1639 RVA: 0x00016EE4 File Offset: 0x000150E4
		// (set) Token: 0x06000668 RID: 1640 RVA: 0x00016F01 File Offset: 0x00015101
		[XmlAttribute("TamUng")]
		[Bindable(true)]
		public decimal? TamUng
		{
			get
			{
				return base.GetColumnValue<decimal?>(DmucKhoaphong.Columns.TamUng);
			}
			set
			{
				base.SetColumnValue(DmucKhoaphong.Columns.TamUng, value);
			}
		}

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x06000669 RID: 1641 RVA: 0x00016F18 File Offset: 0x00015118
		// (set) Token: 0x0600066A RID: 1642 RVA: 0x00016F35 File Offset: 0x00015135
		[Bindable(true)]
		[XmlAttribute("NoitruNgoaitru")]
		public string NoitruNgoaitru
		{
			get
			{
				return base.GetColumnValue<string>(DmucKhoaphong.Columns.NoitruNgoaitru);
			}
			set
			{
				base.SetColumnValue(DmucKhoaphong.Columns.NoitruNgoaitru, value);
			}
		}

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x0600066B RID: 1643 RVA: 0x00016F48 File Offset: 0x00015148
		// (set) Token: 0x0600066C RID: 1644 RVA: 0x00016F65 File Offset: 0x00015165
		[XmlAttribute("LaKhoacapcuu")]
		[Bindable(true)]
		public byte? LaKhoacapcuu
		{
			get
			{
				return base.GetColumnValue<byte?>(DmucKhoaphong.Columns.LaKhoacapcuu);
			}
			set
			{
				base.SetColumnValue(DmucKhoaphong.Columns.LaKhoacapcuu, value);
			}
		}

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x0600066D RID: 1645 RVA: 0x00016F7C File Offset: 0x0001517C
		// (set) Token: 0x0600066E RID: 1646 RVA: 0x00016F99 File Offset: 0x00015199
		[XmlAttribute("KieuKhoaphong")]
		[Bindable(true)]
		public string KieuKhoaphong
		{
			get
			{
				return base.GetColumnValue<string>(DmucKhoaphong.Columns.KieuKhoaphong);
			}
			set
			{
				base.SetColumnValue(DmucKhoaphong.Columns.KieuKhoaphong, value);
			}
		}

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x0600066F RID: 1647 RVA: 0x00016FAC File Offset: 0x000151AC
		// (set) Token: 0x06000670 RID: 1648 RVA: 0x00016FC9 File Offset: 0x000151C9
		[XmlAttribute("PhongChucnang")]
		[Bindable(true)]
		public byte? PhongChucnang
		{
			get
			{
				return base.GetColumnValue<byte?>(DmucKhoaphong.Columns.PhongChucnang);
			}
			set
			{
				base.SetColumnValue(DmucKhoaphong.Columns.PhongChucnang, value);
			}
		}

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x06000671 RID: 1649 RVA: 0x00016FE0 File Offset: 0x000151E0
		// (set) Token: 0x06000672 RID: 1650 RVA: 0x00016FFD File Offset: 0x000151FD
		[XmlAttribute("MaDonvitinh")]
		[Bindable(true)]
		public string MaDonvitinh
		{
			get
			{
				return base.GetColumnValue<string>(DmucKhoaphong.Columns.MaDonvitinh);
			}
			set
			{
				base.SetColumnValue(DmucKhoaphong.Columns.MaDonvitinh, value);
			}
		}

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x06000673 RID: 1651 RVA: 0x00017010 File Offset: 0x00015210
		// (set) Token: 0x06000674 RID: 1652 RVA: 0x0001702D File Offset: 0x0001522D
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(DmucKhoaphong.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(DmucKhoaphong.Columns.NguoiTao, value);
			}
		}

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x06000675 RID: 1653 RVA: 0x00017040 File Offset: 0x00015240
		// (set) Token: 0x06000676 RID: 1654 RVA: 0x0001705D File Offset: 0x0001525D
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
		public DateTime? NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(DmucKhoaphong.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(DmucKhoaphong.Columns.NgayTao, value);
			}
		}

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x06000677 RID: 1655 RVA: 0x00017074 File Offset: 0x00015274
		// (set) Token: 0x06000678 RID: 1656 RVA: 0x00017091 File Offset: 0x00015291
		[XmlAttribute("NguoiSua")]
		[Bindable(true)]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(DmucKhoaphong.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(DmucKhoaphong.Columns.NguoiSua, value);
			}
		}

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x06000679 RID: 1657 RVA: 0x000170A4 File Offset: 0x000152A4
		// (set) Token: 0x0600067A RID: 1658 RVA: 0x000170C1 File Offset: 0x000152C1
		[XmlAttribute("NgaySua")]
		[Bindable(true)]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(DmucKhoaphong.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(DmucKhoaphong.Columns.NgaySua, value);
			}
		}

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x0600067B RID: 1659 RVA: 0x000170D8 File Offset: 0x000152D8
		// (set) Token: 0x0600067C RID: 1660 RVA: 0x000170F5 File Offset: 0x000152F5
		[XmlAttribute("ChiDan")]
		[Bindable(true)]
		public string ChiDan
		{
			get
			{
				return base.GetColumnValue<string>(DmucKhoaphong.Columns.ChiDan);
			}
			set
			{
				base.SetColumnValue(DmucKhoaphong.Columns.ChiDan, value);
			}
		}

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x0600067D RID: 1661 RVA: 0x00017108 File Offset: 0x00015308
		// (set) Token: 0x0600067E RID: 1662 RVA: 0x00017125 File Offset: 0x00015325
		[XmlAttribute("MaPhongStt")]
		[Bindable(true)]
		public string MaPhongStt
		{
			get
			{
				return base.GetColumnValue<string>(DmucKhoaphong.Columns.MaPhongStt);
			}
			set
			{
				base.SetColumnValue(DmucKhoaphong.Columns.MaPhongStt, value);
			}
		}

		// Token: 0x0600067F RID: 1663 RVA: 0x00017138 File Offset: 0x00015338
		public static void Insert(string varMaKhoaphong, string varTenKhoaphong, short? varMaCha, short varSttHthi, string varMotaThem, decimal? varDonGia, decimal? varTamUng, string varNoitruNgoaitru, byte? varLaKhoacapcuu, string varKieuKhoaphong, byte? varPhongChucnang, string varMaDonvitinh, string varNguoiTao, DateTime? varNgayTao, string varNguoiSua, DateTime? varNgaySua, string varChiDan, string varMaPhongStt)
		{
			DmucKhoaphong dmucKhoaphong = new DmucKhoaphong();
			dmucKhoaphong.MaKhoaphong = varMaKhoaphong;
			dmucKhoaphong.TenKhoaphong = varTenKhoaphong;
			dmucKhoaphong.MaCha = varMaCha;
			dmucKhoaphong.SttHthi = varSttHthi;
			dmucKhoaphong.MotaThem = varMotaThem;
			dmucKhoaphong.DonGia = varDonGia;
			dmucKhoaphong.TamUng = varTamUng;
			dmucKhoaphong.NoitruNgoaitru = varNoitruNgoaitru;
			dmucKhoaphong.LaKhoacapcuu = varLaKhoacapcuu;
			dmucKhoaphong.KieuKhoaphong = varKieuKhoaphong;
			dmucKhoaphong.PhongChucnang = varPhongChucnang;
			dmucKhoaphong.MaDonvitinh = varMaDonvitinh;
			dmucKhoaphong.NguoiTao = varNguoiTao;
			dmucKhoaphong.NgayTao = varNgayTao;
			dmucKhoaphong.NguoiSua = varNguoiSua;
			dmucKhoaphong.NgaySua = varNgaySua;
			dmucKhoaphong.ChiDan = varChiDan;
			dmucKhoaphong.MaPhongStt = varMaPhongStt;
			if (HttpContext.Current != null)
			{
				dmucKhoaphong.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucKhoaphong.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06000680 RID: 1664 RVA: 0x0001722C File Offset: 0x0001542C
		public static void Update(short varIdKhoaphong, string varMaKhoaphong, string varTenKhoaphong, short? varMaCha, short varSttHthi, string varMotaThem, decimal? varDonGia, decimal? varTamUng, string varNoitruNgoaitru, byte? varLaKhoacapcuu, string varKieuKhoaphong, byte? varPhongChucnang, string varMaDonvitinh, string varNguoiTao, DateTime? varNgayTao, string varNguoiSua, DateTime? varNgaySua, string varChiDan, string varMaPhongStt)
		{
			DmucKhoaphong dmucKhoaphong = new DmucKhoaphong();
			dmucKhoaphong.IdKhoaphong = varIdKhoaphong;
			dmucKhoaphong.MaKhoaphong = varMaKhoaphong;
			dmucKhoaphong.TenKhoaphong = varTenKhoaphong;
			dmucKhoaphong.MaCha = varMaCha;
			dmucKhoaphong.SttHthi = varSttHthi;
			dmucKhoaphong.MotaThem = varMotaThem;
			dmucKhoaphong.DonGia = varDonGia;
			dmucKhoaphong.TamUng = varTamUng;
			dmucKhoaphong.NoitruNgoaitru = varNoitruNgoaitru;
			dmucKhoaphong.LaKhoacapcuu = varLaKhoacapcuu;
			dmucKhoaphong.KieuKhoaphong = varKieuKhoaphong;
			dmucKhoaphong.PhongChucnang = varPhongChucnang;
			dmucKhoaphong.MaDonvitinh = varMaDonvitinh;
			dmucKhoaphong.NguoiTao = varNguoiTao;
			dmucKhoaphong.NgayTao = varNgayTao;
			dmucKhoaphong.NguoiSua = varNguoiSua;
			dmucKhoaphong.NgaySua = varNgaySua;
			dmucKhoaphong.ChiDan = varChiDan;
			dmucKhoaphong.MaPhongStt = varMaPhongStt;
			dmucKhoaphong.IsNew = false;
			if (HttpContext.Current != null)
			{
				dmucKhoaphong.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucKhoaphong.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x06000681 RID: 1665 RVA: 0x00017330 File Offset: 0x00015530
		public static TableSchema.TableColumn IdKhoaphongColumn
		{
			get
			{
				return DmucKhoaphong.Schema.Columns[0];
			}
		}

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x06000682 RID: 1666 RVA: 0x00017354 File Offset: 0x00015554
		public static TableSchema.TableColumn MaKhoaphongColumn
		{
			get
			{
				return DmucKhoaphong.Schema.Columns[1];
			}
		}

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x06000683 RID: 1667 RVA: 0x00017378 File Offset: 0x00015578
		public static TableSchema.TableColumn TenKhoaphongColumn
		{
			get
			{
				return DmucKhoaphong.Schema.Columns[2];
			}
		}

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x06000684 RID: 1668 RVA: 0x0001739C File Offset: 0x0001559C
		public static TableSchema.TableColumn MaChaColumn
		{
			get
			{
				return DmucKhoaphong.Schema.Columns[3];
			}
		}

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x06000685 RID: 1669 RVA: 0x000173C0 File Offset: 0x000155C0
		public static TableSchema.TableColumn SttHthiColumn
		{
			get
			{
				return DmucKhoaphong.Schema.Columns[4];
			}
		}

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x06000686 RID: 1670 RVA: 0x000173E4 File Offset: 0x000155E4
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return DmucKhoaphong.Schema.Columns[5];
			}
		}

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x06000687 RID: 1671 RVA: 0x00017408 File Offset: 0x00015608
		public static TableSchema.TableColumn DonGiaColumn
		{
			get
			{
				return DmucKhoaphong.Schema.Columns[6];
			}
		}

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x06000688 RID: 1672 RVA: 0x0001742C File Offset: 0x0001562C
		public static TableSchema.TableColumn TamUngColumn
		{
			get
			{
				return DmucKhoaphong.Schema.Columns[7];
			}
		}

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x06000689 RID: 1673 RVA: 0x00017450 File Offset: 0x00015650
		public static TableSchema.TableColumn NoitruNgoaitruColumn
		{
			get
			{
				return DmucKhoaphong.Schema.Columns[8];
			}
		}

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x0600068A RID: 1674 RVA: 0x00017474 File Offset: 0x00015674
		public static TableSchema.TableColumn LaKhoacapcuuColumn
		{
			get
			{
				return DmucKhoaphong.Schema.Columns[9];
			}
		}

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x0600068B RID: 1675 RVA: 0x00017498 File Offset: 0x00015698
		public static TableSchema.TableColumn KieuKhoaphongColumn
		{
			get
			{
				return DmucKhoaphong.Schema.Columns[10];
			}
		}

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x0600068C RID: 1676 RVA: 0x000174BC File Offset: 0x000156BC
		public static TableSchema.TableColumn PhongChucnangColumn
		{
			get
			{
				return DmucKhoaphong.Schema.Columns[11];
			}
		}

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x0600068D RID: 1677 RVA: 0x000174E0 File Offset: 0x000156E0
		public static TableSchema.TableColumn MaDonvitinhColumn
		{
			get
			{
				return DmucKhoaphong.Schema.Columns[12];
			}
		}

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x0600068E RID: 1678 RVA: 0x00017504 File Offset: 0x00015704
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return DmucKhoaphong.Schema.Columns[13];
			}
		}

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x0600068F RID: 1679 RVA: 0x00017528 File Offset: 0x00015728
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return DmucKhoaphong.Schema.Columns[14];
			}
		}

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x06000690 RID: 1680 RVA: 0x0001754C File Offset: 0x0001574C
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return DmucKhoaphong.Schema.Columns[15];
			}
		}

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x06000691 RID: 1681 RVA: 0x00017570 File Offset: 0x00015770
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return DmucKhoaphong.Schema.Columns[16];
			}
		}

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x06000692 RID: 1682 RVA: 0x00017594 File Offset: 0x00015794
		public static TableSchema.TableColumn ChiDanColumn
		{
			get
			{
				return DmucKhoaphong.Schema.Columns[17];
			}
		}

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x06000693 RID: 1683 RVA: 0x000175B8 File Offset: 0x000157B8
		public static TableSchema.TableColumn MaPhongSttColumn
		{
			get
			{
				return DmucKhoaphong.Schema.Columns[18];
			}
		}

		// Token: 0x06000694 RID: 1684 RVA: 0x000175DC File Offset: 0x000157DC
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06000695 RID: 1685 RVA: 0x000175F4 File Offset: 0x000157F4
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06000696 RID: 1686 RVA: 0x0001760C File Offset: 0x0001580C
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06000697 RID: 1687 RVA: 0x00017614 File Offset: 0x00015814
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000698 RID: 1688 RVA: 0x0001761D File Offset: 0x0001581D
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000699 RID: 1689 RVA: 0x00017626 File Offset: 0x00015826
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600069A RID: 1690 RVA: 0x00017630 File Offset: 0x00015830
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x0600069B RID: 1691 RVA: 0x00017648 File Offset: 0x00015848
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x0600069C RID: 1692 RVA: 0x00017660 File Offset: 0x00015860
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x0600069D RID: 1693 RVA: 0x00017678 File Offset: 0x00015878
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x0600069E RID: 1694 RVA: 0x00017690 File Offset: 0x00015890
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x0600069F RID: 1695 RVA: 0x000176A8 File Offset: 0x000158A8
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060006A0 RID: 1696 RVA: 0x000176BF File Offset: 0x000158BF
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060006A1 RID: 1697 RVA: 0x000176C7 File Offset: 0x000158C7
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060006A2 RID: 1698 RVA: 0x000176CF File Offset: 0x000158CF
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060006A3 RID: 1699 RVA: 0x000176D8 File Offset: 0x000158D8
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060006A4 RID: 1700 RVA: 0x000176F0 File Offset: 0x000158F0
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060006A5 RID: 1701 RVA: 0x00017708 File Offset: 0x00015908
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060006A6 RID: 1702 RVA: 0x00017720 File Offset: 0x00015920
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060006A7 RID: 1703 RVA: 0x00017737 File Offset: 0x00015937
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060006A8 RID: 1704 RVA: 0x00017744 File Offset: 0x00015944
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060006A9 RID: 1705 RVA: 0x0001775C File Offset: 0x0001595C
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060006AA RID: 1706 RVA: 0x00017774 File Offset: 0x00015974
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060006AB RID: 1707 RVA: 0x0001778C File Offset: 0x0001598C
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060006AC RID: 1708 RVA: 0x000177A4 File Offset: 0x000159A4
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060006AD RID: 1709 RVA: 0x000177BC File Offset: 0x000159BC
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060006AE RID: 1710 RVA: 0x000177C8 File Offset: 0x000159C8
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060006AF RID: 1711 RVA: 0x000177DF File Offset: 0x000159DF
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060006B0 RID: 1712 RVA: 0x000177E8 File Offset: 0x000159E8
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060006B1 RID: 1713 RVA: 0x000177F4 File Offset: 0x000159F4
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060006B2 RID: 1714 RVA: 0x0001780B File Offset: 0x00015A0B
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060006B3 RID: 1715 RVA: 0x00017813 File Offset: 0x00015A13
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060006B4 RID: 1716 RVA: 0x0001781B File Offset: 0x00015A1B
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060006B5 RID: 1717 RVA: 0x00017824 File Offset: 0x00015A24
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060006B6 RID: 1718 RVA: 0x0001783B File Offset: 0x00015A3B
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x060006B7 RID: 1719 RVA: 0x00017844 File Offset: 0x00015A44
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060006B8 RID: 1720 RVA: 0x0001785B File Offset: 0x00015A5B
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x060006B9 RID: 1721 RVA: 0x00017864 File Offset: 0x00015A64
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060006BA RID: 1722 RVA: 0x0001787C File Offset: 0x00015A7C
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060006BB RID: 1723 RVA: 0x00017894 File Offset: 0x00015A94
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000044 RID: 68
		public struct Columns
		{
			// Token: 0x04000183 RID: 387
			public static string IdKhoaphong = "id_khoaphong";

			// Token: 0x04000184 RID: 388
			public static string MaKhoaphong = "ma_khoaphong";

			// Token: 0x04000185 RID: 389
			public static string TenKhoaphong = "ten_khoaphong";

			// Token: 0x04000186 RID: 390
			public static string MaCha = "ma_cha";

			// Token: 0x04000187 RID: 391
			public static string SttHthi = "stt_hthi";

			// Token: 0x04000188 RID: 392
			public static string MotaThem = "mota_them";

			// Token: 0x04000189 RID: 393
			public static string DonGia = "don_gia";

			// Token: 0x0400018A RID: 394
			public static string TamUng = "tam_ung";

			// Token: 0x0400018B RID: 395
			public static string NoitruNgoaitru = "noitru_ngoaitru";

			// Token: 0x0400018C RID: 396
			public static string LaKhoacapcuu = "la_khoacapcuu";

			// Token: 0x0400018D RID: 397
			public static string KieuKhoaphong = "kieu_khoaphong";

			// Token: 0x0400018E RID: 398
			public static string PhongChucnang = "phong_chucnang";

			// Token: 0x0400018F RID: 399
			public static string MaDonvitinh = "ma_donvitinh";

			// Token: 0x04000190 RID: 400
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000191 RID: 401
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000192 RID: 402
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000193 RID: 403
			public static string NgaySua = "ngay_sua";

			// Token: 0x04000194 RID: 404
			public static string ChiDan = "chi_dan";

			// Token: 0x04000195 RID: 405
			public static string MaPhongStt = "ma_phong_stt";
		}
	}
}
