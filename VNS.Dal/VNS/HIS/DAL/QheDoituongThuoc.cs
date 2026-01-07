using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000133 RID: 307
	[Serializable]
	public class QheDoituongThuoc : ActiveRecord<QheDoituongThuoc>, IActiveRecord, IRecordBase
	{
		// Token: 0x060026B2 RID: 9906 RVA: 0x000905C8 File Offset: 0x0008E7C8
		public QheDoituongThuoc()
		{
			QheDoituongThuoc.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060026B3 RID: 9907 RVA: 0x000905E7 File Offset: 0x0008E7E7
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060026B4 RID: 9908 RVA: 0x000905F4 File Offset: 0x0008E7F4
		public QheDoituongThuoc(bool useDatabaseDefaults)
		{
			QheDoituongThuoc.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060026B5 RID: 9909 RVA: 0x00090626 File Offset: 0x0008E826
		public QheDoituongThuoc(object keyID)
		{
			QheDoituongThuoc.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060026B6 RID: 9910 RVA: 0x00090646 File Offset: 0x0008E846
		public QheDoituongThuoc(string columnName, object columnValue)
		{
			QheDoituongThuoc.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060026B7 RID: 9911 RVA: 0x00090667 File Offset: 0x0008E867
		protected static void SetSQLProps()
		{
			QheDoituongThuoc.GetTableSchema();
		}

		// Token: 0x060026B8 RID: 9912 RVA: 0x00090670 File Offset: 0x0008E870
		public static Query CreateQuery()
		{
			return new Query(QheDoituongThuoc.Schema);
		}

		// Token: 0x17000E58 RID: 3672
		// (get) Token: 0x060026B9 RID: 9913 RVA: 0x0009068C File Offset: 0x0008E88C
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<QheDoituongThuoc>.BaseSchema == null)
				{
					QheDoituongThuoc.SetSQLProps();
				}
				return RecordBase<QheDoituongThuoc>.BaseSchema;
			}
		}

		// Token: 0x060026BA RID: 9914 RVA: 0x000906B8 File Offset: 0x0008E8B8
		private static void GetTableSchema()
		{
			if (!RecordBase<QheDoituongThuoc>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("qhe_doituong_thuoc", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_quanhe";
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
				tableColumn2.ColumnName = "id_doituong_kcb";
				tableColumn2.DataType = DbType.Int32;
				tableColumn2.MaxLength = 0;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = true;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "id_loaithuoc";
				tableColumn3.DataType = DbType.Int16;
				tableColumn3.MaxLength = 0;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = true;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "id_thuoc";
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
				tableColumn5.ColumnName = "tyle_giamgia";
				tableColumn5.DataType = DbType.Currency;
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
				tableColumn6.ColumnName = "kieu_giamgia";
				tableColumn6.DataType = DbType.String;
				tableColumn6.MaxLength = 50;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = false;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "don_gia";
				tableColumn7.DataType = DbType.Decimal;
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
				tableColumn8.ColumnName = "phuthu_dungtuyen";
				tableColumn8.DataType = DbType.Decimal;
				tableColumn8.MaxLength = 0;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = true;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "((0))";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "id_loaidoituong_kcb";
				tableColumn9.DataType = DbType.Int32;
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
				tableColumn11.ColumnName = "ma_doituong_kcb";
				tableColumn11.DataType = DbType.String;
				tableColumn11.MaxLength = 20;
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
				tableColumn14.ColumnName = "nguoi_sua";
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
				tableColumn16.ColumnName = "ma_khoa_thuchien";
				tableColumn16.DataType = DbType.String;
				tableColumn16.MaxLength = 10;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = false;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				tableColumn16.DefaultSetting = "";
				tableColumn16.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn16);
				RecordBase<QheDoituongThuoc>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("qhe_doituong_thuoc", table);
			}
		}

		// Token: 0x17000E59 RID: 3673
		// (get) Token: 0x060026BB RID: 9915 RVA: 0x00090ED4 File Offset: 0x0008F0D4
		// (set) Token: 0x060026BC RID: 9916 RVA: 0x00090EF1 File Offset: 0x0008F0F1
		[XmlAttribute("IdQuanhe")]
		[Bindable(true)]
		public int IdQuanhe
		{
			get
			{
				return base.GetColumnValue<int>(QheDoituongThuoc.Columns.IdQuanhe);
			}
			set
			{
				base.SetColumnValue(QheDoituongThuoc.Columns.IdQuanhe, value);
			}
		}

		// Token: 0x17000E5A RID: 3674
		// (get) Token: 0x060026BD RID: 9917 RVA: 0x00090F08 File Offset: 0x0008F108
		// (set) Token: 0x060026BE RID: 9918 RVA: 0x00090F25 File Offset: 0x0008F125
		[Bindable(true)]
		[XmlAttribute("IdDoituongKcb")]
		public int? IdDoituongKcb
		{
			get
			{
				return base.GetColumnValue<int?>(QheDoituongThuoc.Columns.IdDoituongKcb);
			}
			set
			{
				base.SetColumnValue(QheDoituongThuoc.Columns.IdDoituongKcb, value);
			}
		}

		// Token: 0x17000E5B RID: 3675
		// (get) Token: 0x060026BF RID: 9919 RVA: 0x00090F3C File Offset: 0x0008F13C
		// (set) Token: 0x060026C0 RID: 9920 RVA: 0x00090F59 File Offset: 0x0008F159
		[XmlAttribute("IdLoaithuoc")]
		[Bindable(true)]
		public short? IdLoaithuoc
		{
			get
			{
				return base.GetColumnValue<short?>(QheDoituongThuoc.Columns.IdLoaithuoc);
			}
			set
			{
				base.SetColumnValue(QheDoituongThuoc.Columns.IdLoaithuoc, value);
			}
		}

		// Token: 0x17000E5C RID: 3676
		// (get) Token: 0x060026C1 RID: 9921 RVA: 0x00090F70 File Offset: 0x0008F170
		// (set) Token: 0x060026C2 RID: 9922 RVA: 0x00090F8D File Offset: 0x0008F18D
		[Bindable(true)]
		[XmlAttribute("IdThuoc")]
		public int IdThuoc
		{
			get
			{
				return base.GetColumnValue<int>(QheDoituongThuoc.Columns.IdThuoc);
			}
			set
			{
				base.SetColumnValue(QheDoituongThuoc.Columns.IdThuoc, value);
			}
		}

		// Token: 0x17000E5D RID: 3677
		// (get) Token: 0x060026C3 RID: 9923 RVA: 0x00090FA4 File Offset: 0x0008F1A4
		// (set) Token: 0x060026C4 RID: 9924 RVA: 0x00090FC1 File Offset: 0x0008F1C1
		[XmlAttribute("TyleGiamgia")]
		[Bindable(true)]
		public decimal TyleGiamgia
		{
			get
			{
				return base.GetColumnValue<decimal>(QheDoituongThuoc.Columns.TyleGiamgia);
			}
			set
			{
				base.SetColumnValue(QheDoituongThuoc.Columns.TyleGiamgia, value);
			}
		}

		// Token: 0x17000E5E RID: 3678
		// (get) Token: 0x060026C5 RID: 9925 RVA: 0x00090FD8 File Offset: 0x0008F1D8
		// (set) Token: 0x060026C6 RID: 9926 RVA: 0x00090FF5 File Offset: 0x0008F1F5
		[Bindable(true)]
		[XmlAttribute("KieuGiamgia")]
		public string KieuGiamgia
		{
			get
			{
				return base.GetColumnValue<string>(QheDoituongThuoc.Columns.KieuGiamgia);
			}
			set
			{
				base.SetColumnValue(QheDoituongThuoc.Columns.KieuGiamgia, value);
			}
		}

		// Token: 0x17000E5F RID: 3679
		// (get) Token: 0x060026C7 RID: 9927 RVA: 0x00091008 File Offset: 0x0008F208
		// (set) Token: 0x060026C8 RID: 9928 RVA: 0x00091025 File Offset: 0x0008F225
		[Bindable(true)]
		[XmlAttribute("DonGia")]
		public decimal DonGia
		{
			get
			{
				return base.GetColumnValue<decimal>(QheDoituongThuoc.Columns.DonGia);
			}
			set
			{
				base.SetColumnValue(QheDoituongThuoc.Columns.DonGia, value);
			}
		}

		// Token: 0x17000E60 RID: 3680
		// (get) Token: 0x060026C9 RID: 9929 RVA: 0x0009103C File Offset: 0x0008F23C
		// (set) Token: 0x060026CA RID: 9930 RVA: 0x00091059 File Offset: 0x0008F259
		[Bindable(true)]
		[XmlAttribute("PhuthuDungtuyen")]
		public decimal? PhuthuDungtuyen
		{
			get
			{
				return base.GetColumnValue<decimal?>(QheDoituongThuoc.Columns.PhuthuDungtuyen);
			}
			set
			{
				base.SetColumnValue(QheDoituongThuoc.Columns.PhuthuDungtuyen, value);
			}
		}

		// Token: 0x17000E61 RID: 3681
		// (get) Token: 0x060026CB RID: 9931 RVA: 0x00091070 File Offset: 0x0008F270
		// (set) Token: 0x060026CC RID: 9932 RVA: 0x0009108D File Offset: 0x0008F28D
		[XmlAttribute("IdLoaidoituongKcb")]
		[Bindable(true)]
		public int IdLoaidoituongKcb
		{
			get
			{
				return base.GetColumnValue<int>(QheDoituongThuoc.Columns.IdLoaidoituongKcb);
			}
			set
			{
				base.SetColumnValue(QheDoituongThuoc.Columns.IdLoaidoituongKcb, value);
			}
		}

		// Token: 0x17000E62 RID: 3682
		// (get) Token: 0x060026CD RID: 9933 RVA: 0x000910A4 File Offset: 0x0008F2A4
		// (set) Token: 0x060026CE RID: 9934 RVA: 0x000910C1 File Offset: 0x0008F2C1
		[XmlAttribute("PhuthuTraituyen")]
		[Bindable(true)]
		public decimal? PhuthuTraituyen
		{
			get
			{
				return base.GetColumnValue<decimal?>(QheDoituongThuoc.Columns.PhuthuTraituyen);
			}
			set
			{
				base.SetColumnValue(QheDoituongThuoc.Columns.PhuthuTraituyen, value);
			}
		}

		// Token: 0x17000E63 RID: 3683
		// (get) Token: 0x060026CF RID: 9935 RVA: 0x000910D8 File Offset: 0x0008F2D8
		// (set) Token: 0x060026D0 RID: 9936 RVA: 0x000910F5 File Offset: 0x0008F2F5
		[Bindable(true)]
		[XmlAttribute("MaDoituongKcb")]
		public string MaDoituongKcb
		{
			get
			{
				return base.GetColumnValue<string>(QheDoituongThuoc.Columns.MaDoituongKcb);
			}
			set
			{
				base.SetColumnValue(QheDoituongThuoc.Columns.MaDoituongKcb, value);
			}
		}

		// Token: 0x17000E64 RID: 3684
		// (get) Token: 0x060026D1 RID: 9937 RVA: 0x00091108 File Offset: 0x0008F308
		// (set) Token: 0x060026D2 RID: 9938 RVA: 0x00091125 File Offset: 0x0008F325
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(QheDoituongThuoc.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(QheDoituongThuoc.Columns.NguoiTao, value);
			}
		}

		// Token: 0x17000E65 RID: 3685
		// (get) Token: 0x060026D3 RID: 9939 RVA: 0x00091138 File Offset: 0x0008F338
		// (set) Token: 0x060026D4 RID: 9940 RVA: 0x00091155 File Offset: 0x0008F355
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
		public DateTime? NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(QheDoituongThuoc.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(QheDoituongThuoc.Columns.NgayTao, value);
			}
		}

		// Token: 0x17000E66 RID: 3686
		// (get) Token: 0x060026D5 RID: 9941 RVA: 0x0009116C File Offset: 0x0008F36C
		// (set) Token: 0x060026D6 RID: 9942 RVA: 0x00091189 File Offset: 0x0008F389
		[Bindable(true)]
		[XmlAttribute("NguoiSua")]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(QheDoituongThuoc.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(QheDoituongThuoc.Columns.NguoiSua, value);
			}
		}

		// Token: 0x17000E67 RID: 3687
		// (get) Token: 0x060026D7 RID: 9943 RVA: 0x0009119C File Offset: 0x0008F39C
		// (set) Token: 0x060026D8 RID: 9944 RVA: 0x000911B9 File Offset: 0x0008F3B9
		[XmlAttribute("NgaySua")]
		[Bindable(true)]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(QheDoituongThuoc.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(QheDoituongThuoc.Columns.NgaySua, value);
			}
		}

		// Token: 0x17000E68 RID: 3688
		// (get) Token: 0x060026D9 RID: 9945 RVA: 0x000911D0 File Offset: 0x0008F3D0
		// (set) Token: 0x060026DA RID: 9946 RVA: 0x000911ED File Offset: 0x0008F3ED
		[Bindable(true)]
		[XmlAttribute("MaKhoaThuchien")]
		public string MaKhoaThuchien
		{
			get
			{
				return base.GetColumnValue<string>(QheDoituongThuoc.Columns.MaKhoaThuchien);
			}
			set
			{
				base.SetColumnValue(QheDoituongThuoc.Columns.MaKhoaThuchien, value);
			}
		}

		// Token: 0x060026DB RID: 9947 RVA: 0x00091200 File Offset: 0x0008F400
		public static void Insert(int? varIdDoituongKcb, short? varIdLoaithuoc, int varIdThuoc, decimal varTyleGiamgia, string varKieuGiamgia, decimal varDonGia, decimal? varPhuthuDungtuyen, int varIdLoaidoituongKcb, decimal? varPhuthuTraituyen, string varMaDoituongKcb, string varNguoiTao, DateTime? varNgayTao, string varNguoiSua, DateTime? varNgaySua, string varMaKhoaThuchien)
		{
			QheDoituongThuoc qheDoituongThuoc = new QheDoituongThuoc();
			qheDoituongThuoc.IdDoituongKcb = varIdDoituongKcb;
			qheDoituongThuoc.IdLoaithuoc = varIdLoaithuoc;
			qheDoituongThuoc.IdThuoc = varIdThuoc;
			qheDoituongThuoc.TyleGiamgia = varTyleGiamgia;
			qheDoituongThuoc.KieuGiamgia = varKieuGiamgia;
			qheDoituongThuoc.DonGia = varDonGia;
			qheDoituongThuoc.PhuthuDungtuyen = varPhuthuDungtuyen;
			qheDoituongThuoc.IdLoaidoituongKcb = varIdLoaidoituongKcb;
			qheDoituongThuoc.PhuthuTraituyen = varPhuthuTraituyen;
			qheDoituongThuoc.MaDoituongKcb = varMaDoituongKcb;
			qheDoituongThuoc.NguoiTao = varNguoiTao;
			qheDoituongThuoc.NgayTao = varNgayTao;
			qheDoituongThuoc.NguoiSua = varNguoiSua;
			qheDoituongThuoc.NgaySua = varNgaySua;
			qheDoituongThuoc.MaKhoaThuchien = varMaKhoaThuchien;
			if (HttpContext.Current != null)
			{
				qheDoituongThuoc.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				qheDoituongThuoc.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x060026DC RID: 9948 RVA: 0x000912D8 File Offset: 0x0008F4D8
		public static void Update(int varIdQuanhe, int? varIdDoituongKcb, short? varIdLoaithuoc, int varIdThuoc, decimal varTyleGiamgia, string varKieuGiamgia, decimal varDonGia, decimal? varPhuthuDungtuyen, int varIdLoaidoituongKcb, decimal? varPhuthuTraituyen, string varMaDoituongKcb, string varNguoiTao, DateTime? varNgayTao, string varNguoiSua, DateTime? varNgaySua, string varMaKhoaThuchien)
		{
			QheDoituongThuoc qheDoituongThuoc = new QheDoituongThuoc();
			qheDoituongThuoc.IdQuanhe = varIdQuanhe;
			qheDoituongThuoc.IdDoituongKcb = varIdDoituongKcb;
			qheDoituongThuoc.IdLoaithuoc = varIdLoaithuoc;
			qheDoituongThuoc.IdThuoc = varIdThuoc;
			qheDoituongThuoc.TyleGiamgia = varTyleGiamgia;
			qheDoituongThuoc.KieuGiamgia = varKieuGiamgia;
			qheDoituongThuoc.DonGia = varDonGia;
			qheDoituongThuoc.PhuthuDungtuyen = varPhuthuDungtuyen;
			qheDoituongThuoc.IdLoaidoituongKcb = varIdLoaidoituongKcb;
			qheDoituongThuoc.PhuthuTraituyen = varPhuthuTraituyen;
			qheDoituongThuoc.MaDoituongKcb = varMaDoituongKcb;
			qheDoituongThuoc.NguoiTao = varNguoiTao;
			qheDoituongThuoc.NgayTao = varNgayTao;
			qheDoituongThuoc.NguoiSua = varNguoiSua;
			qheDoituongThuoc.NgaySua = varNgaySua;
			qheDoituongThuoc.MaKhoaThuchien = varMaKhoaThuchien;
			qheDoituongThuoc.IsNew = false;
			if (HttpContext.Current != null)
			{
				qheDoituongThuoc.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				qheDoituongThuoc.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000E69 RID: 3689
		// (get) Token: 0x060026DD RID: 9949 RVA: 0x000913C0 File Offset: 0x0008F5C0
		public static TableSchema.TableColumn IdQuanheColumn
		{
			get
			{
				return QheDoituongThuoc.Schema.Columns[0];
			}
		}

		// Token: 0x17000E6A RID: 3690
		// (get) Token: 0x060026DE RID: 9950 RVA: 0x000913E4 File Offset: 0x0008F5E4
		public static TableSchema.TableColumn IdDoituongKcbColumn
		{
			get
			{
				return QheDoituongThuoc.Schema.Columns[1];
			}
		}

		// Token: 0x17000E6B RID: 3691
		// (get) Token: 0x060026DF RID: 9951 RVA: 0x00091408 File Offset: 0x0008F608
		public static TableSchema.TableColumn IdLoaithuocColumn
		{
			get
			{
				return QheDoituongThuoc.Schema.Columns[2];
			}
		}

		// Token: 0x17000E6C RID: 3692
		// (get) Token: 0x060026E0 RID: 9952 RVA: 0x0009142C File Offset: 0x0008F62C
		public static TableSchema.TableColumn IdThuocColumn
		{
			get
			{
				return QheDoituongThuoc.Schema.Columns[3];
			}
		}

		// Token: 0x17000E6D RID: 3693
		// (get) Token: 0x060026E1 RID: 9953 RVA: 0x00091450 File Offset: 0x0008F650
		public static TableSchema.TableColumn TyleGiamgiaColumn
		{
			get
			{
				return QheDoituongThuoc.Schema.Columns[4];
			}
		}

		// Token: 0x17000E6E RID: 3694
		// (get) Token: 0x060026E2 RID: 9954 RVA: 0x00091474 File Offset: 0x0008F674
		public static TableSchema.TableColumn KieuGiamgiaColumn
		{
			get
			{
				return QheDoituongThuoc.Schema.Columns[5];
			}
		}

		// Token: 0x17000E6F RID: 3695
		// (get) Token: 0x060026E3 RID: 9955 RVA: 0x00091498 File Offset: 0x0008F698
		public static TableSchema.TableColumn DonGiaColumn
		{
			get
			{
				return QheDoituongThuoc.Schema.Columns[6];
			}
		}

		// Token: 0x17000E70 RID: 3696
		// (get) Token: 0x060026E4 RID: 9956 RVA: 0x000914BC File Offset: 0x0008F6BC
		public static TableSchema.TableColumn PhuthuDungtuyenColumn
		{
			get
			{
				return QheDoituongThuoc.Schema.Columns[7];
			}
		}

		// Token: 0x17000E71 RID: 3697
		// (get) Token: 0x060026E5 RID: 9957 RVA: 0x000914E0 File Offset: 0x0008F6E0
		public static TableSchema.TableColumn IdLoaidoituongKcbColumn
		{
			get
			{
				return QheDoituongThuoc.Schema.Columns[8];
			}
		}

		// Token: 0x17000E72 RID: 3698
		// (get) Token: 0x060026E6 RID: 9958 RVA: 0x00091504 File Offset: 0x0008F704
		public static TableSchema.TableColumn PhuthuTraituyenColumn
		{
			get
			{
				return QheDoituongThuoc.Schema.Columns[9];
			}
		}

		// Token: 0x17000E73 RID: 3699
		// (get) Token: 0x060026E7 RID: 9959 RVA: 0x00091528 File Offset: 0x0008F728
		public static TableSchema.TableColumn MaDoituongKcbColumn
		{
			get
			{
				return QheDoituongThuoc.Schema.Columns[10];
			}
		}

		// Token: 0x17000E74 RID: 3700
		// (get) Token: 0x060026E8 RID: 9960 RVA: 0x0009154C File Offset: 0x0008F74C
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return QheDoituongThuoc.Schema.Columns[11];
			}
		}

		// Token: 0x17000E75 RID: 3701
		// (get) Token: 0x060026E9 RID: 9961 RVA: 0x00091570 File Offset: 0x0008F770
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return QheDoituongThuoc.Schema.Columns[12];
			}
		}

		// Token: 0x17000E76 RID: 3702
		// (get) Token: 0x060026EA RID: 9962 RVA: 0x00091594 File Offset: 0x0008F794
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return QheDoituongThuoc.Schema.Columns[13];
			}
		}

		// Token: 0x17000E77 RID: 3703
		// (get) Token: 0x060026EB RID: 9963 RVA: 0x000915B8 File Offset: 0x0008F7B8
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return QheDoituongThuoc.Schema.Columns[14];
			}
		}

		// Token: 0x17000E78 RID: 3704
		// (get) Token: 0x060026EC RID: 9964 RVA: 0x000915DC File Offset: 0x0008F7DC
		public static TableSchema.TableColumn MaKhoaThuchienColumn
		{
			get
			{
				return QheDoituongThuoc.Schema.Columns[15];
			}
		}

		// Token: 0x060026ED RID: 9965 RVA: 0x00091600 File Offset: 0x0008F800
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060026EE RID: 9966 RVA: 0x00091618 File Offset: 0x0008F818
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060026EF RID: 9967 RVA: 0x00091630 File Offset: 0x0008F830
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060026F0 RID: 9968 RVA: 0x00091638 File Offset: 0x0008F838
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060026F1 RID: 9969 RVA: 0x00091641 File Offset: 0x0008F841
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060026F2 RID: 9970 RVA: 0x0009164A File Offset: 0x0008F84A
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060026F3 RID: 9971 RVA: 0x00091654 File Offset: 0x0008F854
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060026F4 RID: 9972 RVA: 0x0009166C File Offset: 0x0008F86C
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060026F5 RID: 9973 RVA: 0x00091684 File Offset: 0x0008F884
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060026F6 RID: 9974 RVA: 0x0009169C File Offset: 0x0008F89C
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060026F7 RID: 9975 RVA: 0x000916B4 File Offset: 0x0008F8B4
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060026F8 RID: 9976 RVA: 0x000916CC File Offset: 0x0008F8CC
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060026F9 RID: 9977 RVA: 0x000916E3 File Offset: 0x0008F8E3
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060026FA RID: 9978 RVA: 0x000916EB File Offset: 0x0008F8EB
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060026FB RID: 9979 RVA: 0x000916F3 File Offset: 0x0008F8F3
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060026FC RID: 9980 RVA: 0x000916FC File Offset: 0x0008F8FC
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060026FD RID: 9981 RVA: 0x00091714 File Offset: 0x0008F914
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060026FE RID: 9982 RVA: 0x0009172C File Offset: 0x0008F92C
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060026FF RID: 9983 RVA: 0x00091744 File Offset: 0x0008F944
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06002700 RID: 9984 RVA: 0x0009175B File Offset: 0x0008F95B
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06002701 RID: 9985 RVA: 0x00091768 File Offset: 0x0008F968
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06002702 RID: 9986 RVA: 0x00091780 File Offset: 0x0008F980
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06002703 RID: 9987 RVA: 0x00091798 File Offset: 0x0008F998
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06002704 RID: 9988 RVA: 0x000917B0 File Offset: 0x0008F9B0
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06002705 RID: 9989 RVA: 0x000917C8 File Offset: 0x0008F9C8
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06002706 RID: 9990 RVA: 0x000917E0 File Offset: 0x0008F9E0
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06002707 RID: 9991 RVA: 0x000917EC File Offset: 0x0008F9EC
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06002708 RID: 9992 RVA: 0x00091803 File Offset: 0x0008FA03
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06002709 RID: 9993 RVA: 0x0009180C File Offset: 0x0008FA0C
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x0600270A RID: 9994 RVA: 0x00091818 File Offset: 0x0008FA18
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x0600270B RID: 9995 RVA: 0x0009182F File Offset: 0x0008FA2F
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x0600270C RID: 9996 RVA: 0x00091837 File Offset: 0x0008FA37
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x0600270D RID: 9997 RVA: 0x0009183F File Offset: 0x0008FA3F
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x0600270E RID: 9998 RVA: 0x00091848 File Offset: 0x0008FA48
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x0600270F RID: 9999 RVA: 0x0009185F File Offset: 0x0008FA5F
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06002710 RID: 10000 RVA: 0x00091868 File Offset: 0x0008FA68
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06002711 RID: 10001 RVA: 0x0009187F File Offset: 0x0008FA7F
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06002712 RID: 10002 RVA: 0x00091888 File Offset: 0x0008FA88
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06002713 RID: 10003 RVA: 0x000918A0 File Offset: 0x0008FAA0
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06002714 RID: 10004 RVA: 0x000918B8 File Offset: 0x0008FAB8
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000134 RID: 308
		public struct Columns
		{
			// Token: 0x040007D7 RID: 2007
			public static string IdQuanhe = "id_quanhe";

			// Token: 0x040007D8 RID: 2008
			public static string IdDoituongKcb = "id_doituong_kcb";

			// Token: 0x040007D9 RID: 2009
			public static string IdLoaithuoc = "id_loaithuoc";

			// Token: 0x040007DA RID: 2010
			public static string IdThuoc = "id_thuoc";

			// Token: 0x040007DB RID: 2011
			public static string TyleGiamgia = "tyle_giamgia";

			// Token: 0x040007DC RID: 2012
			public static string KieuGiamgia = "kieu_giamgia";

			// Token: 0x040007DD RID: 2013
			public static string DonGia = "don_gia";

			// Token: 0x040007DE RID: 2014
			public static string PhuthuDungtuyen = "phuthu_dungtuyen";

			// Token: 0x040007DF RID: 2015
			public static string IdLoaidoituongKcb = "id_loaidoituong_kcb";

			// Token: 0x040007E0 RID: 2016
			public static string PhuthuTraituyen = "phuthu_traituyen";

			// Token: 0x040007E1 RID: 2017
			public static string MaDoituongKcb = "ma_doituong_kcb";

			// Token: 0x040007E2 RID: 2018
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x040007E3 RID: 2019
			public static string NgayTao = "ngay_tao";

			// Token: 0x040007E4 RID: 2020
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x040007E5 RID: 2021
			public static string NgaySua = "ngay_sua";

			// Token: 0x040007E6 RID: 2022
			public static string MaKhoaThuchien = "ma_khoa_thuchien";
		}
	}
}
