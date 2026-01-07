using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000127 RID: 295
	[Serializable]
	public class QheDoituongDichvucl : ActiveRecord<QheDoituongDichvucl>, IActiveRecord, IRecordBase
	{
		// Token: 0x06002588 RID: 9608 RVA: 0x0008CB38 File Offset: 0x0008AD38
		public QheDoituongDichvucl()
		{
			QheDoituongDichvucl.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06002589 RID: 9609 RVA: 0x0008CB57 File Offset: 0x0008AD57
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x0600258A RID: 9610 RVA: 0x0008CB64 File Offset: 0x0008AD64
		public QheDoituongDichvucl(bool useDatabaseDefaults)
		{
			QheDoituongDichvucl.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x0600258B RID: 9611 RVA: 0x0008CB96 File Offset: 0x0008AD96
		public QheDoituongDichvucl(object keyID)
		{
			QheDoituongDichvucl.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x0600258C RID: 9612 RVA: 0x0008CBB6 File Offset: 0x0008ADB6
		public QheDoituongDichvucl(string columnName, object columnValue)
		{
			QheDoituongDichvucl.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x0600258D RID: 9613 RVA: 0x0008CBD7 File Offset: 0x0008ADD7
		protected static void SetSQLProps()
		{
			QheDoituongDichvucl.GetTableSchema();
		}

		// Token: 0x0600258E RID: 9614 RVA: 0x0008CBE0 File Offset: 0x0008ADE0
		public static Query CreateQuery()
		{
			return new Query(QheDoituongDichvucl.Schema);
		}

		// Token: 0x17000E0A RID: 3594
		// (get) Token: 0x0600258F RID: 9615 RVA: 0x0008CBFC File Offset: 0x0008ADFC
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<QheDoituongDichvucl>.BaseSchema == null)
				{
					QheDoituongDichvucl.SetSQLProps();
				}
				return RecordBase<QheDoituongDichvucl>.BaseSchema;
			}
		}

		// Token: 0x06002590 RID: 9616 RVA: 0x0008CC28 File Offset: 0x0008AE28
		private static void GetTableSchema()
		{
			if (!RecordBase<QheDoituongDichvucl>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("qhe_doituong_dichvucls", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_quanhe";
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
				tableColumn2.ColumnName = "id_doituong_kcb";
				tableColumn2.DataType = DbType.Int16;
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
				tableColumn3.DataType = DbType.Int16;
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
				tableColumn4.IsNullable = true;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "tyle_giam";
				tableColumn5.DataType = DbType.Decimal;
				tableColumn5.MaxLength = 0;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = true;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "kieu_giamgia";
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
				tableColumn7.ColumnName = "mota_them";
				tableColumn7.DataType = DbType.String;
				tableColumn7.MaxLength = 255;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "don_gia";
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
				tableColumn9.ColumnName = "phuthu_dungtuyen";
				tableColumn9.DataType = DbType.Currency;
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
				tableColumn10.ColumnName = "id_loaidoituong_kcb";
				tableColumn10.DataType = DbType.Int32;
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
				tableColumn12.ColumnName = "ma_doituong_kcb";
				tableColumn12.DataType = DbType.String;
				tableColumn12.MaxLength = 50;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = true;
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
				tableColumn15.ColumnName = "ngay_sua";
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
				tableColumn16.DefaultSetting = "(N'KKB')";
				tableColumn16.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "ma_khoa_thuchien";
				tableColumn17.DataType = DbType.String;
				tableColumn17.MaxLength = 10;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = true;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				tableColumn17.DefaultSetting = "";
				tableColumn17.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn17);
				RecordBase<QheDoituongDichvucl>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("qhe_doituong_dichvucls", table);
			}
		}

		// Token: 0x17000E0B RID: 3595
		// (get) Token: 0x06002591 RID: 9617 RVA: 0x0008D4C0 File Offset: 0x0008B6C0
		// (set) Token: 0x06002592 RID: 9618 RVA: 0x0008D4DD File Offset: 0x0008B6DD
		[Bindable(true)]
		[XmlAttribute("IdQuanhe")]
		public short IdQuanhe
		{
			get
			{
				return base.GetColumnValue<short>(QheDoituongDichvucl.Columns.IdQuanhe);
			}
			set
			{
				base.SetColumnValue(QheDoituongDichvucl.Columns.IdQuanhe, value);
			}
		}

		// Token: 0x17000E0C RID: 3596
		// (get) Token: 0x06002593 RID: 9619 RVA: 0x0008D4F4 File Offset: 0x0008B6F4
		// (set) Token: 0x06002594 RID: 9620 RVA: 0x0008D511 File Offset: 0x0008B711
		[XmlAttribute("IdDoituongKcb")]
		[Bindable(true)]
		public short IdDoituongKcb
		{
			get
			{
				return base.GetColumnValue<short>(QheDoituongDichvucl.Columns.IdDoituongKcb);
			}
			set
			{
				base.SetColumnValue(QheDoituongDichvucl.Columns.IdDoituongKcb, value);
			}
		}

		// Token: 0x17000E0D RID: 3597
		// (get) Token: 0x06002595 RID: 9621 RVA: 0x0008D528 File Offset: 0x0008B728
		// (set) Token: 0x06002596 RID: 9622 RVA: 0x0008D545 File Offset: 0x0008B745
		[Bindable(true)]
		[XmlAttribute("IdDichvu")]
		public short IdDichvu
		{
			get
			{
				return base.GetColumnValue<short>(QheDoituongDichvucl.Columns.IdDichvu);
			}
			set
			{
				base.SetColumnValue(QheDoituongDichvucl.Columns.IdDichvu, value);
			}
		}

		// Token: 0x17000E0E RID: 3598
		// (get) Token: 0x06002597 RID: 9623 RVA: 0x0008D55C File Offset: 0x0008B75C
		// (set) Token: 0x06002598 RID: 9624 RVA: 0x0008D579 File Offset: 0x0008B779
		[Bindable(true)]
		[XmlAttribute("IdChitietdichvu")]
		public int? IdChitietdichvu
		{
			get
			{
				return base.GetColumnValue<int?>(QheDoituongDichvucl.Columns.IdChitietdichvu);
			}
			set
			{
				base.SetColumnValue(QheDoituongDichvucl.Columns.IdChitietdichvu, value);
			}
		}

		// Token: 0x17000E0F RID: 3599
		// (get) Token: 0x06002599 RID: 9625 RVA: 0x0008D590 File Offset: 0x0008B790
		// (set) Token: 0x0600259A RID: 9626 RVA: 0x0008D5AD File Offset: 0x0008B7AD
		[Bindable(true)]
		[XmlAttribute("TyleGiam")]
		public decimal? TyleGiam
		{
			get
			{
				return base.GetColumnValue<decimal?>(QheDoituongDichvucl.Columns.TyleGiam);
			}
			set
			{
				base.SetColumnValue(QheDoituongDichvucl.Columns.TyleGiam, value);
			}
		}

		// Token: 0x17000E10 RID: 3600
		// (get) Token: 0x0600259B RID: 9627 RVA: 0x0008D5C4 File Offset: 0x0008B7C4
		// (set) Token: 0x0600259C RID: 9628 RVA: 0x0008D5E1 File Offset: 0x0008B7E1
		[XmlAttribute("KieuGiamgia")]
		[Bindable(true)]
		public byte KieuGiamgia
		{
			get
			{
				return base.GetColumnValue<byte>(QheDoituongDichvucl.Columns.KieuGiamgia);
			}
			set
			{
				base.SetColumnValue(QheDoituongDichvucl.Columns.KieuGiamgia, value);
			}
		}

		// Token: 0x17000E11 RID: 3601
		// (get) Token: 0x0600259D RID: 9629 RVA: 0x0008D5F8 File Offset: 0x0008B7F8
		// (set) Token: 0x0600259E RID: 9630 RVA: 0x0008D615 File Offset: 0x0008B815
		[XmlAttribute("MotaThem")]
		[Bindable(true)]
		public string MotaThem
		{
			get
			{
				return base.GetColumnValue<string>(QheDoituongDichvucl.Columns.MotaThem);
			}
			set
			{
				base.SetColumnValue(QheDoituongDichvucl.Columns.MotaThem, value);
			}
		}

		// Token: 0x17000E12 RID: 3602
		// (get) Token: 0x0600259F RID: 9631 RVA: 0x0008D628 File Offset: 0x0008B828
		// (set) Token: 0x060025A0 RID: 9632 RVA: 0x0008D645 File Offset: 0x0008B845
		[Bindable(true)]
		[XmlAttribute("DonGia")]
		public decimal? DonGia
		{
			get
			{
				return base.GetColumnValue<decimal?>(QheDoituongDichvucl.Columns.DonGia);
			}
			set
			{
				base.SetColumnValue(QheDoituongDichvucl.Columns.DonGia, value);
			}
		}

		// Token: 0x17000E13 RID: 3603
		// (get) Token: 0x060025A1 RID: 9633 RVA: 0x0008D65C File Offset: 0x0008B85C
		// (set) Token: 0x060025A2 RID: 9634 RVA: 0x0008D679 File Offset: 0x0008B879
		[XmlAttribute("PhuthuDungtuyen")]
		[Bindable(true)]
		public decimal? PhuthuDungtuyen
		{
			get
			{
				return base.GetColumnValue<decimal?>(QheDoituongDichvucl.Columns.PhuthuDungtuyen);
			}
			set
			{
				base.SetColumnValue(QheDoituongDichvucl.Columns.PhuthuDungtuyen, value);
			}
		}

		// Token: 0x17000E14 RID: 3604
		// (get) Token: 0x060025A3 RID: 9635 RVA: 0x0008D690 File Offset: 0x0008B890
		// (set) Token: 0x060025A4 RID: 9636 RVA: 0x0008D6AD File Offset: 0x0008B8AD
		[Bindable(true)]
		[XmlAttribute("IdLoaidoituongKcb")]
		public int? IdLoaidoituongKcb
		{
			get
			{
				return base.GetColumnValue<int?>(QheDoituongDichvucl.Columns.IdLoaidoituongKcb);
			}
			set
			{
				base.SetColumnValue(QheDoituongDichvucl.Columns.IdLoaidoituongKcb, value);
			}
		}

		// Token: 0x17000E15 RID: 3605
		// (get) Token: 0x060025A5 RID: 9637 RVA: 0x0008D6C4 File Offset: 0x0008B8C4
		// (set) Token: 0x060025A6 RID: 9638 RVA: 0x0008D6E1 File Offset: 0x0008B8E1
		[Bindable(true)]
		[XmlAttribute("PhuthuTraituyen")]
		public decimal? PhuthuTraituyen
		{
			get
			{
				return base.GetColumnValue<decimal?>(QheDoituongDichvucl.Columns.PhuthuTraituyen);
			}
			set
			{
				base.SetColumnValue(QheDoituongDichvucl.Columns.PhuthuTraituyen, value);
			}
		}

		// Token: 0x17000E16 RID: 3606
		// (get) Token: 0x060025A7 RID: 9639 RVA: 0x0008D6F8 File Offset: 0x0008B8F8
		// (set) Token: 0x060025A8 RID: 9640 RVA: 0x0008D715 File Offset: 0x0008B915
		[XmlAttribute("MaDoituongKcb")]
		[Bindable(true)]
		public string MaDoituongKcb
		{
			get
			{
				return base.GetColumnValue<string>(QheDoituongDichvucl.Columns.MaDoituongKcb);
			}
			set
			{
				base.SetColumnValue(QheDoituongDichvucl.Columns.MaDoituongKcb, value);
			}
		}

		// Token: 0x17000E17 RID: 3607
		// (get) Token: 0x060025A9 RID: 9641 RVA: 0x0008D728 File Offset: 0x0008B928
		// (set) Token: 0x060025AA RID: 9642 RVA: 0x0008D745 File Offset: 0x0008B945
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
		public DateTime? NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(QheDoituongDichvucl.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(QheDoituongDichvucl.Columns.NgayTao, value);
			}
		}

		// Token: 0x17000E18 RID: 3608
		// (get) Token: 0x060025AB RID: 9643 RVA: 0x0008D75C File Offset: 0x0008B95C
		// (set) Token: 0x060025AC RID: 9644 RVA: 0x0008D779 File Offset: 0x0008B979
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(QheDoituongDichvucl.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(QheDoituongDichvucl.Columns.NguoiTao, value);
			}
		}

		// Token: 0x17000E19 RID: 3609
		// (get) Token: 0x060025AD RID: 9645 RVA: 0x0008D78C File Offset: 0x0008B98C
		// (set) Token: 0x060025AE RID: 9646 RVA: 0x0008D7A9 File Offset: 0x0008B9A9
		[XmlAttribute("NgaySua")]
		[Bindable(true)]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(QheDoituongDichvucl.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(QheDoituongDichvucl.Columns.NgaySua, value);
			}
		}

		// Token: 0x17000E1A RID: 3610
		// (get) Token: 0x060025AF RID: 9647 RVA: 0x0008D7C0 File Offset: 0x0008B9C0
		// (set) Token: 0x060025B0 RID: 9648 RVA: 0x0008D7DD File Offset: 0x0008B9DD
		[XmlAttribute("NguoiSua")]
		[Bindable(true)]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(QheDoituongDichvucl.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(QheDoituongDichvucl.Columns.NguoiSua, value);
			}
		}

		// Token: 0x17000E1B RID: 3611
		// (get) Token: 0x060025B1 RID: 9649 RVA: 0x0008D7F0 File Offset: 0x0008B9F0
		// (set) Token: 0x060025B2 RID: 9650 RVA: 0x0008D80D File Offset: 0x0008BA0D
		[Bindable(true)]
		[XmlAttribute("MaKhoaThuchien")]
		public string MaKhoaThuchien
		{
			get
			{
				return base.GetColumnValue<string>(QheDoituongDichvucl.Columns.MaKhoaThuchien);
			}
			set
			{
				base.SetColumnValue(QheDoituongDichvucl.Columns.MaKhoaThuchien, value);
			}
		}

		// Token: 0x060025B3 RID: 9651 RVA: 0x0008D820 File Offset: 0x0008BA20
		public static void Insert(short varIdDoituongKcb, short varIdDichvu, int? varIdChitietdichvu, decimal? varTyleGiam, byte varKieuGiamgia, string varMotaThem, decimal? varDonGia, decimal? varPhuthuDungtuyen, int? varIdLoaidoituongKcb, decimal? varPhuthuTraituyen, string varMaDoituongKcb, DateTime? varNgayTao, string varNguoiTao, DateTime? varNgaySua, string varNguoiSua, string varMaKhoaThuchien)
		{
			QheDoituongDichvucl qheDoituongDichvucl = new QheDoituongDichvucl();
			qheDoituongDichvucl.IdDoituongKcb = varIdDoituongKcb;
			qheDoituongDichvucl.IdDichvu = varIdDichvu;
			qheDoituongDichvucl.IdChitietdichvu = varIdChitietdichvu;
			qheDoituongDichvucl.TyleGiam = varTyleGiam;
			qheDoituongDichvucl.KieuGiamgia = varKieuGiamgia;
			qheDoituongDichvucl.MotaThem = varMotaThem;
			qheDoituongDichvucl.DonGia = varDonGia;
			qheDoituongDichvucl.PhuthuDungtuyen = varPhuthuDungtuyen;
			qheDoituongDichvucl.IdLoaidoituongKcb = varIdLoaidoituongKcb;
			qheDoituongDichvucl.PhuthuTraituyen = varPhuthuTraituyen;
			qheDoituongDichvucl.MaDoituongKcb = varMaDoituongKcb;
			qheDoituongDichvucl.NgayTao = varNgayTao;
			qheDoituongDichvucl.NguoiTao = varNguoiTao;
			qheDoituongDichvucl.NgaySua = varNgaySua;
			qheDoituongDichvucl.NguoiSua = varNguoiSua;
			qheDoituongDichvucl.MaKhoaThuchien = varMaKhoaThuchien;
			if (HttpContext.Current != null)
			{
				qheDoituongDichvucl.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				qheDoituongDichvucl.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x060025B4 RID: 9652 RVA: 0x0008D900 File Offset: 0x0008BB00
		public static void Update(short varIdQuanhe, short varIdDoituongKcb, short varIdDichvu, int? varIdChitietdichvu, decimal? varTyleGiam, byte varKieuGiamgia, string varMotaThem, decimal? varDonGia, decimal? varPhuthuDungtuyen, int? varIdLoaidoituongKcb, decimal? varPhuthuTraituyen, string varMaDoituongKcb, DateTime? varNgayTao, string varNguoiTao, DateTime? varNgaySua, string varNguoiSua, string varMaKhoaThuchien)
		{
			QheDoituongDichvucl qheDoituongDichvucl = new QheDoituongDichvucl();
			qheDoituongDichvucl.IdQuanhe = varIdQuanhe;
			qheDoituongDichvucl.IdDoituongKcb = varIdDoituongKcb;
			qheDoituongDichvucl.IdDichvu = varIdDichvu;
			qheDoituongDichvucl.IdChitietdichvu = varIdChitietdichvu;
			qheDoituongDichvucl.TyleGiam = varTyleGiam;
			qheDoituongDichvucl.KieuGiamgia = varKieuGiamgia;
			qheDoituongDichvucl.MotaThem = varMotaThem;
			qheDoituongDichvucl.DonGia = varDonGia;
			qheDoituongDichvucl.PhuthuDungtuyen = varPhuthuDungtuyen;
			qheDoituongDichvucl.IdLoaidoituongKcb = varIdLoaidoituongKcb;
			qheDoituongDichvucl.PhuthuTraituyen = varPhuthuTraituyen;
			qheDoituongDichvucl.MaDoituongKcb = varMaDoituongKcb;
			qheDoituongDichvucl.NgayTao = varNgayTao;
			qheDoituongDichvucl.NguoiTao = varNguoiTao;
			qheDoituongDichvucl.NgaySua = varNgaySua;
			qheDoituongDichvucl.NguoiSua = varNguoiSua;
			qheDoituongDichvucl.MaKhoaThuchien = varMaKhoaThuchien;
			qheDoituongDichvucl.IsNew = false;
			if (HttpContext.Current != null)
			{
				qheDoituongDichvucl.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				qheDoituongDichvucl.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000E1C RID: 3612
		// (get) Token: 0x060025B5 RID: 9653 RVA: 0x0008D9F0 File Offset: 0x0008BBF0
		public static TableSchema.TableColumn IdQuanheColumn
		{
			get
			{
				return QheDoituongDichvucl.Schema.Columns[0];
			}
		}

		// Token: 0x17000E1D RID: 3613
		// (get) Token: 0x060025B6 RID: 9654 RVA: 0x0008DA14 File Offset: 0x0008BC14
		public static TableSchema.TableColumn IdDoituongKcbColumn
		{
			get
			{
				return QheDoituongDichvucl.Schema.Columns[1];
			}
		}

		// Token: 0x17000E1E RID: 3614
		// (get) Token: 0x060025B7 RID: 9655 RVA: 0x0008DA38 File Offset: 0x0008BC38
		public static TableSchema.TableColumn IdDichvuColumn
		{
			get
			{
				return QheDoituongDichvucl.Schema.Columns[2];
			}
		}

		// Token: 0x17000E1F RID: 3615
		// (get) Token: 0x060025B8 RID: 9656 RVA: 0x0008DA5C File Offset: 0x0008BC5C
		public static TableSchema.TableColumn IdChitietdichvuColumn
		{
			get
			{
				return QheDoituongDichvucl.Schema.Columns[3];
			}
		}

		// Token: 0x17000E20 RID: 3616
		// (get) Token: 0x060025B9 RID: 9657 RVA: 0x0008DA80 File Offset: 0x0008BC80
		public static TableSchema.TableColumn TyleGiamColumn
		{
			get
			{
				return QheDoituongDichvucl.Schema.Columns[4];
			}
		}

		// Token: 0x17000E21 RID: 3617
		// (get) Token: 0x060025BA RID: 9658 RVA: 0x0008DAA4 File Offset: 0x0008BCA4
		public static TableSchema.TableColumn KieuGiamgiaColumn
		{
			get
			{
				return QheDoituongDichvucl.Schema.Columns[5];
			}
		}

		// Token: 0x17000E22 RID: 3618
		// (get) Token: 0x060025BB RID: 9659 RVA: 0x0008DAC8 File Offset: 0x0008BCC8
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return QheDoituongDichvucl.Schema.Columns[6];
			}
		}

		// Token: 0x17000E23 RID: 3619
		// (get) Token: 0x060025BC RID: 9660 RVA: 0x0008DAEC File Offset: 0x0008BCEC
		public static TableSchema.TableColumn DonGiaColumn
		{
			get
			{
				return QheDoituongDichvucl.Schema.Columns[7];
			}
		}

		// Token: 0x17000E24 RID: 3620
		// (get) Token: 0x060025BD RID: 9661 RVA: 0x0008DB10 File Offset: 0x0008BD10
		public static TableSchema.TableColumn PhuthuDungtuyenColumn
		{
			get
			{
				return QheDoituongDichvucl.Schema.Columns[8];
			}
		}

		// Token: 0x17000E25 RID: 3621
		// (get) Token: 0x060025BE RID: 9662 RVA: 0x0008DB34 File Offset: 0x0008BD34
		public static TableSchema.TableColumn IdLoaidoituongKcbColumn
		{
			get
			{
				return QheDoituongDichvucl.Schema.Columns[9];
			}
		}

		// Token: 0x17000E26 RID: 3622
		// (get) Token: 0x060025BF RID: 9663 RVA: 0x0008DB58 File Offset: 0x0008BD58
		public static TableSchema.TableColumn PhuthuTraituyenColumn
		{
			get
			{
				return QheDoituongDichvucl.Schema.Columns[10];
			}
		}

		// Token: 0x17000E27 RID: 3623
		// (get) Token: 0x060025C0 RID: 9664 RVA: 0x0008DB7C File Offset: 0x0008BD7C
		public static TableSchema.TableColumn MaDoituongKcbColumn
		{
			get
			{
				return QheDoituongDichvucl.Schema.Columns[11];
			}
		}

		// Token: 0x17000E28 RID: 3624
		// (get) Token: 0x060025C1 RID: 9665 RVA: 0x0008DBA0 File Offset: 0x0008BDA0
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return QheDoituongDichvucl.Schema.Columns[12];
			}
		}

		// Token: 0x17000E29 RID: 3625
		// (get) Token: 0x060025C2 RID: 9666 RVA: 0x0008DBC4 File Offset: 0x0008BDC4
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return QheDoituongDichvucl.Schema.Columns[13];
			}
		}

		// Token: 0x17000E2A RID: 3626
		// (get) Token: 0x060025C3 RID: 9667 RVA: 0x0008DBE8 File Offset: 0x0008BDE8
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return QheDoituongDichvucl.Schema.Columns[14];
			}
		}

		// Token: 0x17000E2B RID: 3627
		// (get) Token: 0x060025C4 RID: 9668 RVA: 0x0008DC0C File Offset: 0x0008BE0C
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return QheDoituongDichvucl.Schema.Columns[15];
			}
		}

		// Token: 0x17000E2C RID: 3628
		// (get) Token: 0x060025C5 RID: 9669 RVA: 0x0008DC30 File Offset: 0x0008BE30
		public static TableSchema.TableColumn MaKhoaThuchienColumn
		{
			get
			{
				return QheDoituongDichvucl.Schema.Columns[16];
			}
		}

		// Token: 0x060025C6 RID: 9670 RVA: 0x0008DC54 File Offset: 0x0008BE54
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060025C7 RID: 9671 RVA: 0x0008DC6C File Offset: 0x0008BE6C
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060025C8 RID: 9672 RVA: 0x0008DC84 File Offset: 0x0008BE84
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060025C9 RID: 9673 RVA: 0x0008DC8C File Offset: 0x0008BE8C
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060025CA RID: 9674 RVA: 0x0008DC95 File Offset: 0x0008BE95
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060025CB RID: 9675 RVA: 0x0008DC9E File Offset: 0x0008BE9E
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060025CC RID: 9676 RVA: 0x0008DCA8 File Offset: 0x0008BEA8
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060025CD RID: 9677 RVA: 0x0008DCC0 File Offset: 0x0008BEC0
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060025CE RID: 9678 RVA: 0x0008DCD8 File Offset: 0x0008BED8
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060025CF RID: 9679 RVA: 0x0008DCF0 File Offset: 0x0008BEF0
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060025D0 RID: 9680 RVA: 0x0008DD08 File Offset: 0x0008BF08
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060025D1 RID: 9681 RVA: 0x0008DD20 File Offset: 0x0008BF20
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060025D2 RID: 9682 RVA: 0x0008DD37 File Offset: 0x0008BF37
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060025D3 RID: 9683 RVA: 0x0008DD3F File Offset: 0x0008BF3F
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060025D4 RID: 9684 RVA: 0x0008DD47 File Offset: 0x0008BF47
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060025D5 RID: 9685 RVA: 0x0008DD50 File Offset: 0x0008BF50
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060025D6 RID: 9686 RVA: 0x0008DD68 File Offset: 0x0008BF68
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060025D7 RID: 9687 RVA: 0x0008DD80 File Offset: 0x0008BF80
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060025D8 RID: 9688 RVA: 0x0008DD98 File Offset: 0x0008BF98
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060025D9 RID: 9689 RVA: 0x0008DDAF File Offset: 0x0008BFAF
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060025DA RID: 9690 RVA: 0x0008DDBC File Offset: 0x0008BFBC
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060025DB RID: 9691 RVA: 0x0008DDD4 File Offset: 0x0008BFD4
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060025DC RID: 9692 RVA: 0x0008DDEC File Offset: 0x0008BFEC
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060025DD RID: 9693 RVA: 0x0008DE04 File Offset: 0x0008C004
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060025DE RID: 9694 RVA: 0x0008DE1C File Offset: 0x0008C01C
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060025DF RID: 9695 RVA: 0x0008DE34 File Offset: 0x0008C034
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060025E0 RID: 9696 RVA: 0x0008DE40 File Offset: 0x0008C040
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060025E1 RID: 9697 RVA: 0x0008DE57 File Offset: 0x0008C057
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060025E2 RID: 9698 RVA: 0x0008DE60 File Offset: 0x0008C060
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060025E3 RID: 9699 RVA: 0x0008DE6C File Offset: 0x0008C06C
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060025E4 RID: 9700 RVA: 0x0008DE83 File Offset: 0x0008C083
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060025E5 RID: 9701 RVA: 0x0008DE8B File Offset: 0x0008C08B
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060025E6 RID: 9702 RVA: 0x0008DE93 File Offset: 0x0008C093
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060025E7 RID: 9703 RVA: 0x0008DE9C File Offset: 0x0008C09C
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060025E8 RID: 9704 RVA: 0x0008DEB3 File Offset: 0x0008C0B3
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x060025E9 RID: 9705 RVA: 0x0008DEBC File Offset: 0x0008C0BC
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060025EA RID: 9706 RVA: 0x0008DED3 File Offset: 0x0008C0D3
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x060025EB RID: 9707 RVA: 0x0008DEDC File Offset: 0x0008C0DC
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060025EC RID: 9708 RVA: 0x0008DEF4 File Offset: 0x0008C0F4
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060025ED RID: 9709 RVA: 0x0008DF0C File Offset: 0x0008C10C
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000128 RID: 296
		public struct Columns
		{
			// Token: 0x040007AD RID: 1965
			public static string IdQuanhe = "id_quanhe";

			// Token: 0x040007AE RID: 1966
			public static string IdDoituongKcb = "id_doituong_kcb";

			// Token: 0x040007AF RID: 1967
			public static string IdDichvu = "id_dichvu";

			// Token: 0x040007B0 RID: 1968
			public static string IdChitietdichvu = "id_chitietdichvu";

			// Token: 0x040007B1 RID: 1969
			public static string TyleGiam = "tyle_giam";

			// Token: 0x040007B2 RID: 1970
			public static string KieuGiamgia = "kieu_giamgia";

			// Token: 0x040007B3 RID: 1971
			public static string MotaThem = "mota_them";

			// Token: 0x040007B4 RID: 1972
			public static string DonGia = "don_gia";

			// Token: 0x040007B5 RID: 1973
			public static string PhuthuDungtuyen = "phuthu_dungtuyen";

			// Token: 0x040007B6 RID: 1974
			public static string IdLoaidoituongKcb = "id_loaidoituong_kcb";

			// Token: 0x040007B7 RID: 1975
			public static string PhuthuTraituyen = "phuthu_traituyen";

			// Token: 0x040007B8 RID: 1976
			public static string MaDoituongKcb = "ma_doituong_kcb";

			// Token: 0x040007B9 RID: 1977
			public static string NgayTao = "ngay_tao";

			// Token: 0x040007BA RID: 1978
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x040007BB RID: 1979
			public static string NgaySua = "ngay_sua";

			// Token: 0x040007BC RID: 1980
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x040007BD RID: 1981
			public static string MaKhoaThuchien = "ma_khoa_thuchien";
		}
	}
}
