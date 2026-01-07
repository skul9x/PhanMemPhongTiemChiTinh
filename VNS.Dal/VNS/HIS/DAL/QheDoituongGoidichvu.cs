using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200012B RID: 299
	[Serializable]
	public class QheDoituongGoidichvu : ActiveRecord<QheDoituongGoidichvu>, IActiveRecord, IRecordBase
	{
		// Token: 0x060025FA RID: 9722 RVA: 0x0008E3A8 File Offset: 0x0008C5A8
		public QheDoituongGoidichvu()
		{
			QheDoituongGoidichvu.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060025FB RID: 9723 RVA: 0x0008E3C7 File Offset: 0x0008C5C7
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060025FC RID: 9724 RVA: 0x0008E3D4 File Offset: 0x0008C5D4
		public QheDoituongGoidichvu(bool useDatabaseDefaults)
		{
			QheDoituongGoidichvu.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060025FD RID: 9725 RVA: 0x0008E406 File Offset: 0x0008C606
		public QheDoituongGoidichvu(object keyID)
		{
			QheDoituongGoidichvu.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060025FE RID: 9726 RVA: 0x0008E426 File Offset: 0x0008C626
		public QheDoituongGoidichvu(string columnName, object columnValue)
		{
			QheDoituongGoidichvu.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060025FF RID: 9727 RVA: 0x0008E447 File Offset: 0x0008C647
		protected static void SetSQLProps()
		{
			QheDoituongGoidichvu.GetTableSchema();
		}

		// Token: 0x06002600 RID: 9728 RVA: 0x0008E450 File Offset: 0x0008C650
		public static Query CreateQuery()
		{
			return new Query(QheDoituongGoidichvu.Schema);
		}

		// Token: 0x17000E2E RID: 3630
		// (get) Token: 0x06002601 RID: 9729 RVA: 0x0008E46C File Offset: 0x0008C66C
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<QheDoituongGoidichvu>.BaseSchema == null)
				{
					QheDoituongGoidichvu.SetSQLProps();
				}
				return RecordBase<QheDoituongGoidichvu>.BaseSchema;
			}
		}

		// Token: 0x06002602 RID: 9730 RVA: 0x0008E498 File Offset: 0x0008C698
		private static void GetTableSchema()
		{
			if (!RecordBase<QheDoituongGoidichvu>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("qhe_doituong_goidichvu", TableType.Table, DataService.GetInstance("ORM"));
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
				tableColumn3.ColumnName = "ma_doituong_kcb";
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
				tableColumn4.ColumnName = "id_loaidoituong_kcb";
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
				tableColumn5.ColumnName = "ma_goidichvu";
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
				tableColumn6.ColumnName = "tyle_giam";
				tableColumn6.DataType = DbType.Decimal;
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
				tableColumn7.ColumnName = "kieu_giamgia";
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
				tableColumn10.ColumnName = "phuthu_traituyen";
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
				tableColumn11.ColumnName = "mota_them";
				tableColumn11.DataType = DbType.String;
				tableColumn11.MaxLength = 255;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "ngay_tao";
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
				tableColumn13.ColumnName = "nguoi_tao";
				tableColumn13.DataType = DbType.String;
				tableColumn13.MaxLength = 50;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = true;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				tableColumn13.DefaultSetting = "";
				tableColumn13.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "ngay_sua";
				tableColumn14.DataType = DbType.DateTime;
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
				tableColumn15.ColumnName = "nguoi_sua";
				tableColumn15.DataType = DbType.String;
				tableColumn15.MaxLength = 50;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = true;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				tableColumn15.DefaultSetting = "";
				tableColumn15.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn15);
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "ma_khoa_thuchien";
				tableColumn16.DataType = DbType.String;
				tableColumn16.MaxLength = 10;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = true;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				tableColumn16.DefaultSetting = "";
				tableColumn16.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn16);
				RecordBase<QheDoituongGoidichvu>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("qhe_doituong_goidichvu", table);
			}
		}

		// Token: 0x17000E2F RID: 3631
		// (get) Token: 0x06002603 RID: 9731 RVA: 0x0008ECB4 File Offset: 0x0008CEB4
		// (set) Token: 0x06002604 RID: 9732 RVA: 0x0008ECD1 File Offset: 0x0008CED1
		[XmlAttribute("IdQuanhe")]
		[Bindable(true)]
		public short IdQuanhe
		{
			get
			{
				return base.GetColumnValue<short>(QheDoituongGoidichvu.Columns.IdQuanhe);
			}
			set
			{
				base.SetColumnValue(QheDoituongGoidichvu.Columns.IdQuanhe, value);
			}
		}

		// Token: 0x17000E30 RID: 3632
		// (get) Token: 0x06002605 RID: 9733 RVA: 0x0008ECE8 File Offset: 0x0008CEE8
		// (set) Token: 0x06002606 RID: 9734 RVA: 0x0008ED05 File Offset: 0x0008CF05
		[Bindable(true)]
		[XmlAttribute("IdDoituongKcb")]
		public short IdDoituongKcb
		{
			get
			{
				return base.GetColumnValue<short>(QheDoituongGoidichvu.Columns.IdDoituongKcb);
			}
			set
			{
				base.SetColumnValue(QheDoituongGoidichvu.Columns.IdDoituongKcb, value);
			}
		}

		// Token: 0x17000E31 RID: 3633
		// (get) Token: 0x06002607 RID: 9735 RVA: 0x0008ED1C File Offset: 0x0008CF1C
		// (set) Token: 0x06002608 RID: 9736 RVA: 0x0008ED39 File Offset: 0x0008CF39
		[XmlAttribute("MaDoituongKcb")]
		[Bindable(true)]
		public string MaDoituongKcb
		{
			get
			{
				return base.GetColumnValue<string>(QheDoituongGoidichvu.Columns.MaDoituongKcb);
			}
			set
			{
				base.SetColumnValue(QheDoituongGoidichvu.Columns.MaDoituongKcb, value);
			}
		}

		// Token: 0x17000E32 RID: 3634
		// (get) Token: 0x06002609 RID: 9737 RVA: 0x0008ED4C File Offset: 0x0008CF4C
		// (set) Token: 0x0600260A RID: 9738 RVA: 0x0008ED69 File Offset: 0x0008CF69
		[XmlAttribute("IdLoaidoituongKcb")]
		[Bindable(true)]
		public int? IdLoaidoituongKcb
		{
			get
			{
				return base.GetColumnValue<int?>(QheDoituongGoidichvu.Columns.IdLoaidoituongKcb);
			}
			set
			{
				base.SetColumnValue(QheDoituongGoidichvu.Columns.IdLoaidoituongKcb, value);
			}
		}

		// Token: 0x17000E33 RID: 3635
		// (get) Token: 0x0600260B RID: 9739 RVA: 0x0008ED80 File Offset: 0x0008CF80
		// (set) Token: 0x0600260C RID: 9740 RVA: 0x0008ED9D File Offset: 0x0008CF9D
		[Bindable(true)]
		[XmlAttribute("MaGoidichvu")]
		public string MaGoidichvu
		{
			get
			{
				return base.GetColumnValue<string>(QheDoituongGoidichvu.Columns.MaGoidichvu);
			}
			set
			{
				base.SetColumnValue(QheDoituongGoidichvu.Columns.MaGoidichvu, value);
			}
		}

		// Token: 0x17000E34 RID: 3636
		// (get) Token: 0x0600260D RID: 9741 RVA: 0x0008EDB0 File Offset: 0x0008CFB0
		// (set) Token: 0x0600260E RID: 9742 RVA: 0x0008EDCD File Offset: 0x0008CFCD
		[Bindable(true)]
		[XmlAttribute("TyleGiam")]
		public decimal? TyleGiam
		{
			get
			{
				return base.GetColumnValue<decimal?>(QheDoituongGoidichvu.Columns.TyleGiam);
			}
			set
			{
				base.SetColumnValue(QheDoituongGoidichvu.Columns.TyleGiam, value);
			}
		}

		// Token: 0x17000E35 RID: 3637
		// (get) Token: 0x0600260F RID: 9743 RVA: 0x0008EDE4 File Offset: 0x0008CFE4
		// (set) Token: 0x06002610 RID: 9744 RVA: 0x0008EE01 File Offset: 0x0008D001
		[Bindable(true)]
		[XmlAttribute("KieuGiamgia")]
		public byte KieuGiamgia
		{
			get
			{
				return base.GetColumnValue<byte>(QheDoituongGoidichvu.Columns.KieuGiamgia);
			}
			set
			{
				base.SetColumnValue(QheDoituongGoidichvu.Columns.KieuGiamgia, value);
			}
		}

		// Token: 0x17000E36 RID: 3638
		// (get) Token: 0x06002611 RID: 9745 RVA: 0x0008EE18 File Offset: 0x0008D018
		// (set) Token: 0x06002612 RID: 9746 RVA: 0x0008EE35 File Offset: 0x0008D035
		[XmlAttribute("DonGia")]
		[Bindable(true)]
		public decimal? DonGia
		{
			get
			{
				return base.GetColumnValue<decimal?>(QheDoituongGoidichvu.Columns.DonGia);
			}
			set
			{
				base.SetColumnValue(QheDoituongGoidichvu.Columns.DonGia, value);
			}
		}

		// Token: 0x17000E37 RID: 3639
		// (get) Token: 0x06002613 RID: 9747 RVA: 0x0008EE4C File Offset: 0x0008D04C
		// (set) Token: 0x06002614 RID: 9748 RVA: 0x0008EE69 File Offset: 0x0008D069
		[XmlAttribute("PhuthuDungtuyen")]
		[Bindable(true)]
		public decimal? PhuthuDungtuyen
		{
			get
			{
				return base.GetColumnValue<decimal?>(QheDoituongGoidichvu.Columns.PhuthuDungtuyen);
			}
			set
			{
				base.SetColumnValue(QheDoituongGoidichvu.Columns.PhuthuDungtuyen, value);
			}
		}

		// Token: 0x17000E38 RID: 3640
		// (get) Token: 0x06002615 RID: 9749 RVA: 0x0008EE80 File Offset: 0x0008D080
		// (set) Token: 0x06002616 RID: 9750 RVA: 0x0008EE9D File Offset: 0x0008D09D
		[Bindable(true)]
		[XmlAttribute("PhuthuTraituyen")]
		public decimal? PhuthuTraituyen
		{
			get
			{
				return base.GetColumnValue<decimal?>(QheDoituongGoidichvu.Columns.PhuthuTraituyen);
			}
			set
			{
				base.SetColumnValue(QheDoituongGoidichvu.Columns.PhuthuTraituyen, value);
			}
		}

		// Token: 0x17000E39 RID: 3641
		// (get) Token: 0x06002617 RID: 9751 RVA: 0x0008EEB4 File Offset: 0x0008D0B4
		// (set) Token: 0x06002618 RID: 9752 RVA: 0x0008EED1 File Offset: 0x0008D0D1
		[XmlAttribute("MotaThem")]
		[Bindable(true)]
		public string MotaThem
		{
			get
			{
				return base.GetColumnValue<string>(QheDoituongGoidichvu.Columns.MotaThem);
			}
			set
			{
				base.SetColumnValue(QheDoituongGoidichvu.Columns.MotaThem, value);
			}
		}

		// Token: 0x17000E3A RID: 3642
		// (get) Token: 0x06002619 RID: 9753 RVA: 0x0008EEE4 File Offset: 0x0008D0E4
		// (set) Token: 0x0600261A RID: 9754 RVA: 0x0008EF01 File Offset: 0x0008D101
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
		public DateTime? NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(QheDoituongGoidichvu.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(QheDoituongGoidichvu.Columns.NgayTao, value);
			}
		}

		// Token: 0x17000E3B RID: 3643
		// (get) Token: 0x0600261B RID: 9755 RVA: 0x0008EF18 File Offset: 0x0008D118
		// (set) Token: 0x0600261C RID: 9756 RVA: 0x0008EF35 File Offset: 0x0008D135
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(QheDoituongGoidichvu.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(QheDoituongGoidichvu.Columns.NguoiTao, value);
			}
		}

		// Token: 0x17000E3C RID: 3644
		// (get) Token: 0x0600261D RID: 9757 RVA: 0x0008EF48 File Offset: 0x0008D148
		// (set) Token: 0x0600261E RID: 9758 RVA: 0x0008EF65 File Offset: 0x0008D165
		[Bindable(true)]
		[XmlAttribute("NgaySua")]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(QheDoituongGoidichvu.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(QheDoituongGoidichvu.Columns.NgaySua, value);
			}
		}

		// Token: 0x17000E3D RID: 3645
		// (get) Token: 0x0600261F RID: 9759 RVA: 0x0008EF7C File Offset: 0x0008D17C
		// (set) Token: 0x06002620 RID: 9760 RVA: 0x0008EF99 File Offset: 0x0008D199
		[Bindable(true)]
		[XmlAttribute("NguoiSua")]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(QheDoituongGoidichvu.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(QheDoituongGoidichvu.Columns.NguoiSua, value);
			}
		}

		// Token: 0x17000E3E RID: 3646
		// (get) Token: 0x06002621 RID: 9761 RVA: 0x0008EFAC File Offset: 0x0008D1AC
		// (set) Token: 0x06002622 RID: 9762 RVA: 0x0008EFC9 File Offset: 0x0008D1C9
		[Bindable(true)]
		[XmlAttribute("MaKhoaThuchien")]
		public string MaKhoaThuchien
		{
			get
			{
				return base.GetColumnValue<string>(QheDoituongGoidichvu.Columns.MaKhoaThuchien);
			}
			set
			{
				base.SetColumnValue(QheDoituongGoidichvu.Columns.MaKhoaThuchien, value);
			}
		}

		// Token: 0x06002623 RID: 9763 RVA: 0x0008EFDC File Offset: 0x0008D1DC
		public static void Insert(short varIdDoituongKcb, string varMaDoituongKcb, int? varIdLoaidoituongKcb, string varMaGoidichvu, decimal? varTyleGiam, byte varKieuGiamgia, decimal? varDonGia, decimal? varPhuthuDungtuyen, decimal? varPhuthuTraituyen, string varMotaThem, DateTime? varNgayTao, string varNguoiTao, DateTime? varNgaySua, string varNguoiSua, string varMaKhoaThuchien)
		{
			QheDoituongGoidichvu qheDoituongGoidichvu = new QheDoituongGoidichvu();
			qheDoituongGoidichvu.IdDoituongKcb = varIdDoituongKcb;
			qheDoituongGoidichvu.MaDoituongKcb = varMaDoituongKcb;
			qheDoituongGoidichvu.IdLoaidoituongKcb = varIdLoaidoituongKcb;
			qheDoituongGoidichvu.MaGoidichvu = varMaGoidichvu;
			qheDoituongGoidichvu.TyleGiam = varTyleGiam;
			qheDoituongGoidichvu.KieuGiamgia = varKieuGiamgia;
			qheDoituongGoidichvu.DonGia = varDonGia;
			qheDoituongGoidichvu.PhuthuDungtuyen = varPhuthuDungtuyen;
			qheDoituongGoidichvu.PhuthuTraituyen = varPhuthuTraituyen;
			qheDoituongGoidichvu.MotaThem = varMotaThem;
			qheDoituongGoidichvu.NgayTao = varNgayTao;
			qheDoituongGoidichvu.NguoiTao = varNguoiTao;
			qheDoituongGoidichvu.NgaySua = varNgaySua;
			qheDoituongGoidichvu.NguoiSua = varNguoiSua;
			qheDoituongGoidichvu.MaKhoaThuchien = varMaKhoaThuchien;
			if (HttpContext.Current != null)
			{
				qheDoituongGoidichvu.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				qheDoituongGoidichvu.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06002624 RID: 9764 RVA: 0x0008F0B4 File Offset: 0x0008D2B4
		public static void Update(short varIdQuanhe, short varIdDoituongKcb, string varMaDoituongKcb, int? varIdLoaidoituongKcb, string varMaGoidichvu, decimal? varTyleGiam, byte varKieuGiamgia, decimal? varDonGia, decimal? varPhuthuDungtuyen, decimal? varPhuthuTraituyen, string varMotaThem, DateTime? varNgayTao, string varNguoiTao, DateTime? varNgaySua, string varNguoiSua, string varMaKhoaThuchien)
		{
			QheDoituongGoidichvu qheDoituongGoidichvu = new QheDoituongGoidichvu();
			qheDoituongGoidichvu.IdQuanhe = varIdQuanhe;
			qheDoituongGoidichvu.IdDoituongKcb = varIdDoituongKcb;
			qheDoituongGoidichvu.MaDoituongKcb = varMaDoituongKcb;
			qheDoituongGoidichvu.IdLoaidoituongKcb = varIdLoaidoituongKcb;
			qheDoituongGoidichvu.MaGoidichvu = varMaGoidichvu;
			qheDoituongGoidichvu.TyleGiam = varTyleGiam;
			qheDoituongGoidichvu.KieuGiamgia = varKieuGiamgia;
			qheDoituongGoidichvu.DonGia = varDonGia;
			qheDoituongGoidichvu.PhuthuDungtuyen = varPhuthuDungtuyen;
			qheDoituongGoidichvu.PhuthuTraituyen = varPhuthuTraituyen;
			qheDoituongGoidichvu.MotaThem = varMotaThem;
			qheDoituongGoidichvu.NgayTao = varNgayTao;
			qheDoituongGoidichvu.NguoiTao = varNguoiTao;
			qheDoituongGoidichvu.NgaySua = varNgaySua;
			qheDoituongGoidichvu.NguoiSua = varNguoiSua;
			qheDoituongGoidichvu.MaKhoaThuchien = varMaKhoaThuchien;
			qheDoituongGoidichvu.IsNew = false;
			if (HttpContext.Current != null)
			{
				qheDoituongGoidichvu.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				qheDoituongGoidichvu.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000E3F RID: 3647
		// (get) Token: 0x06002625 RID: 9765 RVA: 0x0008F19C File Offset: 0x0008D39C
		public static TableSchema.TableColumn IdQuanheColumn
		{
			get
			{
				return QheDoituongGoidichvu.Schema.Columns[0];
			}
		}

		// Token: 0x17000E40 RID: 3648
		// (get) Token: 0x06002626 RID: 9766 RVA: 0x0008F1C0 File Offset: 0x0008D3C0
		public static TableSchema.TableColumn IdDoituongKcbColumn
		{
			get
			{
				return QheDoituongGoidichvu.Schema.Columns[1];
			}
		}

		// Token: 0x17000E41 RID: 3649
		// (get) Token: 0x06002627 RID: 9767 RVA: 0x0008F1E4 File Offset: 0x0008D3E4
		public static TableSchema.TableColumn MaDoituongKcbColumn
		{
			get
			{
				return QheDoituongGoidichvu.Schema.Columns[2];
			}
		}

		// Token: 0x17000E42 RID: 3650
		// (get) Token: 0x06002628 RID: 9768 RVA: 0x0008F208 File Offset: 0x0008D408
		public static TableSchema.TableColumn IdLoaidoituongKcbColumn
		{
			get
			{
				return QheDoituongGoidichvu.Schema.Columns[3];
			}
		}

		// Token: 0x17000E43 RID: 3651
		// (get) Token: 0x06002629 RID: 9769 RVA: 0x0008F22C File Offset: 0x0008D42C
		public static TableSchema.TableColumn MaGoidichvuColumn
		{
			get
			{
				return QheDoituongGoidichvu.Schema.Columns[4];
			}
		}

		// Token: 0x17000E44 RID: 3652
		// (get) Token: 0x0600262A RID: 9770 RVA: 0x0008F250 File Offset: 0x0008D450
		public static TableSchema.TableColumn TyleGiamColumn
		{
			get
			{
				return QheDoituongGoidichvu.Schema.Columns[5];
			}
		}

		// Token: 0x17000E45 RID: 3653
		// (get) Token: 0x0600262B RID: 9771 RVA: 0x0008F274 File Offset: 0x0008D474
		public static TableSchema.TableColumn KieuGiamgiaColumn
		{
			get
			{
				return QheDoituongGoidichvu.Schema.Columns[6];
			}
		}

		// Token: 0x17000E46 RID: 3654
		// (get) Token: 0x0600262C RID: 9772 RVA: 0x0008F298 File Offset: 0x0008D498
		public static TableSchema.TableColumn DonGiaColumn
		{
			get
			{
				return QheDoituongGoidichvu.Schema.Columns[7];
			}
		}

		// Token: 0x17000E47 RID: 3655
		// (get) Token: 0x0600262D RID: 9773 RVA: 0x0008F2BC File Offset: 0x0008D4BC
		public static TableSchema.TableColumn PhuthuDungtuyenColumn
		{
			get
			{
				return QheDoituongGoidichvu.Schema.Columns[8];
			}
		}

		// Token: 0x17000E48 RID: 3656
		// (get) Token: 0x0600262E RID: 9774 RVA: 0x0008F2E0 File Offset: 0x0008D4E0
		public static TableSchema.TableColumn PhuthuTraituyenColumn
		{
			get
			{
				return QheDoituongGoidichvu.Schema.Columns[9];
			}
		}

		// Token: 0x17000E49 RID: 3657
		// (get) Token: 0x0600262F RID: 9775 RVA: 0x0008F304 File Offset: 0x0008D504
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return QheDoituongGoidichvu.Schema.Columns[10];
			}
		}

		// Token: 0x17000E4A RID: 3658
		// (get) Token: 0x06002630 RID: 9776 RVA: 0x0008F328 File Offset: 0x0008D528
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return QheDoituongGoidichvu.Schema.Columns[11];
			}
		}

		// Token: 0x17000E4B RID: 3659
		// (get) Token: 0x06002631 RID: 9777 RVA: 0x0008F34C File Offset: 0x0008D54C
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return QheDoituongGoidichvu.Schema.Columns[12];
			}
		}

		// Token: 0x17000E4C RID: 3660
		// (get) Token: 0x06002632 RID: 9778 RVA: 0x0008F370 File Offset: 0x0008D570
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return QheDoituongGoidichvu.Schema.Columns[13];
			}
		}

		// Token: 0x17000E4D RID: 3661
		// (get) Token: 0x06002633 RID: 9779 RVA: 0x0008F394 File Offset: 0x0008D594
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return QheDoituongGoidichvu.Schema.Columns[14];
			}
		}

		// Token: 0x17000E4E RID: 3662
		// (get) Token: 0x06002634 RID: 9780 RVA: 0x0008F3B8 File Offset: 0x0008D5B8
		public static TableSchema.TableColumn MaKhoaThuchienColumn
		{
			get
			{
				return QheDoituongGoidichvu.Schema.Columns[15];
			}
		}

		// Token: 0x06002635 RID: 9781 RVA: 0x0008F3DC File Offset: 0x0008D5DC
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06002636 RID: 9782 RVA: 0x0008F3F4 File Offset: 0x0008D5F4
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06002637 RID: 9783 RVA: 0x0008F40C File Offset: 0x0008D60C
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06002638 RID: 9784 RVA: 0x0008F414 File Offset: 0x0008D614
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002639 RID: 9785 RVA: 0x0008F41D File Offset: 0x0008D61D
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600263A RID: 9786 RVA: 0x0008F426 File Offset: 0x0008D626
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600263B RID: 9787 RVA: 0x0008F430 File Offset: 0x0008D630
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x0600263C RID: 9788 RVA: 0x0008F448 File Offset: 0x0008D648
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x0600263D RID: 9789 RVA: 0x0008F460 File Offset: 0x0008D660
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x0600263E RID: 9790 RVA: 0x0008F478 File Offset: 0x0008D678
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x0600263F RID: 9791 RVA: 0x0008F490 File Offset: 0x0008D690
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06002640 RID: 9792 RVA: 0x0008F4A8 File Offset: 0x0008D6A8
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06002641 RID: 9793 RVA: 0x0008F4BF File Offset: 0x0008D6BF
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06002642 RID: 9794 RVA: 0x0008F4C7 File Offset: 0x0008D6C7
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06002643 RID: 9795 RVA: 0x0008F4CF File Offset: 0x0008D6CF
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06002644 RID: 9796 RVA: 0x0008F4D8 File Offset: 0x0008D6D8
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06002645 RID: 9797 RVA: 0x0008F4F0 File Offset: 0x0008D6F0
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06002646 RID: 9798 RVA: 0x0008F508 File Offset: 0x0008D708
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06002647 RID: 9799 RVA: 0x0008F520 File Offset: 0x0008D720
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06002648 RID: 9800 RVA: 0x0008F537 File Offset: 0x0008D737
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06002649 RID: 9801 RVA: 0x0008F544 File Offset: 0x0008D744
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x0600264A RID: 9802 RVA: 0x0008F55C File Offset: 0x0008D75C
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x0600264B RID: 9803 RVA: 0x0008F574 File Offset: 0x0008D774
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x0600264C RID: 9804 RVA: 0x0008F58C File Offset: 0x0008D78C
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x0600264D RID: 9805 RVA: 0x0008F5A4 File Offset: 0x0008D7A4
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x0600264E RID: 9806 RVA: 0x0008F5BC File Offset: 0x0008D7BC
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x0600264F RID: 9807 RVA: 0x0008F5C8 File Offset: 0x0008D7C8
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06002650 RID: 9808 RVA: 0x0008F5DF File Offset: 0x0008D7DF
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06002651 RID: 9809 RVA: 0x0008F5E8 File Offset: 0x0008D7E8
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06002652 RID: 9810 RVA: 0x0008F5F4 File Offset: 0x0008D7F4
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06002653 RID: 9811 RVA: 0x0008F60B File Offset: 0x0008D80B
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06002654 RID: 9812 RVA: 0x0008F613 File Offset: 0x0008D813
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06002655 RID: 9813 RVA: 0x0008F61B File Offset: 0x0008D81B
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06002656 RID: 9814 RVA: 0x0008F624 File Offset: 0x0008D824
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06002657 RID: 9815 RVA: 0x0008F63B File Offset: 0x0008D83B
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06002658 RID: 9816 RVA: 0x0008F644 File Offset: 0x0008D844
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06002659 RID: 9817 RVA: 0x0008F65B File Offset: 0x0008D85B
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x0600265A RID: 9818 RVA: 0x0008F664 File Offset: 0x0008D864
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x0600265B RID: 9819 RVA: 0x0008F67C File Offset: 0x0008D87C
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x0600265C RID: 9820 RVA: 0x0008F694 File Offset: 0x0008D894
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x0200012C RID: 300
		public struct Columns
		{
			// Token: 0x040007C0 RID: 1984
			public static string IdQuanhe = "id_quanhe";

			// Token: 0x040007C1 RID: 1985
			public static string IdDoituongKcb = "id_doituong_kcb";

			// Token: 0x040007C2 RID: 1986
			public static string MaDoituongKcb = "ma_doituong_kcb";

			// Token: 0x040007C3 RID: 1987
			public static string IdLoaidoituongKcb = "id_loaidoituong_kcb";

			// Token: 0x040007C4 RID: 1988
			public static string MaGoidichvu = "ma_goidichvu";

			// Token: 0x040007C5 RID: 1989
			public static string TyleGiam = "tyle_giam";

			// Token: 0x040007C6 RID: 1990
			public static string KieuGiamgia = "kieu_giamgia";

			// Token: 0x040007C7 RID: 1991
			public static string DonGia = "don_gia";

			// Token: 0x040007C8 RID: 1992
			public static string PhuthuDungtuyen = "phuthu_dungtuyen";

			// Token: 0x040007C9 RID: 1993
			public static string PhuthuTraituyen = "phuthu_traituyen";

			// Token: 0x040007CA RID: 1994
			public static string MotaThem = "mota_them";

			// Token: 0x040007CB RID: 1995
			public static string NgayTao = "ngay_tao";

			// Token: 0x040007CC RID: 1996
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x040007CD RID: 1997
			public static string NgaySua = "ngay_sua";

			// Token: 0x040007CE RID: 1998
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x040007CF RID: 1999
			public static string MaKhoaThuchien = "ma_khoa_thuchien";
		}
	}
}
