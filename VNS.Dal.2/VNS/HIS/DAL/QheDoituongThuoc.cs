using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001BB RID: 443
	[Serializable]
	public class QheDoituongThuoc : ActiveRecord<QheDoituongThuoc>, IActiveRecord, IRecordBase
	{
		// Token: 0x06003A43 RID: 14915 RVA: 0x000DB58C File Offset: 0x000D978C
		public QheDoituongThuoc()
		{
			QheDoituongThuoc.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06003A44 RID: 14916 RVA: 0x000DB5AB File Offset: 0x000D97AB
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06003A45 RID: 14917 RVA: 0x000DB5B8 File Offset: 0x000D97B8
		public QheDoituongThuoc(bool useDatabaseDefaults)
		{
			QheDoituongThuoc.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06003A46 RID: 14918 RVA: 0x000DB5EA File Offset: 0x000D97EA
		public QheDoituongThuoc(object keyID)
		{
			QheDoituongThuoc.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06003A47 RID: 14919 RVA: 0x000DB60A File Offset: 0x000D980A
		public QheDoituongThuoc(string columnName, object columnValue)
		{
			QheDoituongThuoc.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06003A48 RID: 14920 RVA: 0x000DB62B File Offset: 0x000D982B
		protected static void SetSQLProps()
		{
			QheDoituongThuoc.GetTableSchema();
		}

		// Token: 0x06003A49 RID: 14921 RVA: 0x000DB634 File Offset: 0x000D9834
		public static Query CreateQuery()
		{
			return new Query(QheDoituongThuoc.Schema);
		}

		// Token: 0x17001622 RID: 5666
		// (get) Token: 0x06003A4A RID: 14922 RVA: 0x000DB650 File Offset: 0x000D9850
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

		// Token: 0x06003A4B RID: 14923 RVA: 0x000DB67C File Offset: 0x000D987C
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

		// Token: 0x17001623 RID: 5667
		// (get) Token: 0x06003A4C RID: 14924 RVA: 0x000DBE98 File Offset: 0x000DA098
		// (set) Token: 0x06003A4D RID: 14925 RVA: 0x000DBEB5 File Offset: 0x000DA0B5
		[Bindable(true)]
		[XmlAttribute("IdQuanhe")]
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

		// Token: 0x17001624 RID: 5668
		// (get) Token: 0x06003A4E RID: 14926 RVA: 0x000DBECC File Offset: 0x000DA0CC
		// (set) Token: 0x06003A4F RID: 14927 RVA: 0x000DBEE9 File Offset: 0x000DA0E9
		[XmlAttribute("IdDoituongKcb")]
		[Bindable(true)]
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

		// Token: 0x17001625 RID: 5669
		// (get) Token: 0x06003A50 RID: 14928 RVA: 0x000DBF00 File Offset: 0x000DA100
		// (set) Token: 0x06003A51 RID: 14929 RVA: 0x000DBF1D File Offset: 0x000DA11D
		[Bindable(true)]
		[XmlAttribute("IdLoaithuoc")]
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

		// Token: 0x17001626 RID: 5670
		// (get) Token: 0x06003A52 RID: 14930 RVA: 0x000DBF34 File Offset: 0x000DA134
		// (set) Token: 0x06003A53 RID: 14931 RVA: 0x000DBF51 File Offset: 0x000DA151
		[XmlAttribute("IdThuoc")]
		[Bindable(true)]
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

		// Token: 0x17001627 RID: 5671
		// (get) Token: 0x06003A54 RID: 14932 RVA: 0x000DBF68 File Offset: 0x000DA168
		// (set) Token: 0x06003A55 RID: 14933 RVA: 0x000DBF85 File Offset: 0x000DA185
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

		// Token: 0x17001628 RID: 5672
		// (get) Token: 0x06003A56 RID: 14934 RVA: 0x000DBF9C File Offset: 0x000DA19C
		// (set) Token: 0x06003A57 RID: 14935 RVA: 0x000DBFB9 File Offset: 0x000DA1B9
		[XmlAttribute("KieuGiamgia")]
		[Bindable(true)]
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

		// Token: 0x17001629 RID: 5673
		// (get) Token: 0x06003A58 RID: 14936 RVA: 0x000DBFCC File Offset: 0x000DA1CC
		// (set) Token: 0x06003A59 RID: 14937 RVA: 0x000DBFE9 File Offset: 0x000DA1E9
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

		// Token: 0x1700162A RID: 5674
		// (get) Token: 0x06003A5A RID: 14938 RVA: 0x000DC000 File Offset: 0x000DA200
		// (set) Token: 0x06003A5B RID: 14939 RVA: 0x000DC01D File Offset: 0x000DA21D
		[XmlAttribute("PhuthuDungtuyen")]
		[Bindable(true)]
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

		// Token: 0x1700162B RID: 5675
		// (get) Token: 0x06003A5C RID: 14940 RVA: 0x000DC034 File Offset: 0x000DA234
		// (set) Token: 0x06003A5D RID: 14941 RVA: 0x000DC051 File Offset: 0x000DA251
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

		// Token: 0x1700162C RID: 5676
		// (get) Token: 0x06003A5E RID: 14942 RVA: 0x000DC068 File Offset: 0x000DA268
		// (set) Token: 0x06003A5F RID: 14943 RVA: 0x000DC085 File Offset: 0x000DA285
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

		// Token: 0x1700162D RID: 5677
		// (get) Token: 0x06003A60 RID: 14944 RVA: 0x000DC09C File Offset: 0x000DA29C
		// (set) Token: 0x06003A61 RID: 14945 RVA: 0x000DC0B9 File Offset: 0x000DA2B9
		[XmlAttribute("MaDoituongKcb")]
		[Bindable(true)]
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

		// Token: 0x1700162E RID: 5678
		// (get) Token: 0x06003A62 RID: 14946 RVA: 0x000DC0CC File Offset: 0x000DA2CC
		// (set) Token: 0x06003A63 RID: 14947 RVA: 0x000DC0E9 File Offset: 0x000DA2E9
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

		// Token: 0x1700162F RID: 5679
		// (get) Token: 0x06003A64 RID: 14948 RVA: 0x000DC0FC File Offset: 0x000DA2FC
		// (set) Token: 0x06003A65 RID: 14949 RVA: 0x000DC119 File Offset: 0x000DA319
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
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

		// Token: 0x17001630 RID: 5680
		// (get) Token: 0x06003A66 RID: 14950 RVA: 0x000DC130 File Offset: 0x000DA330
		// (set) Token: 0x06003A67 RID: 14951 RVA: 0x000DC14D File Offset: 0x000DA34D
		[XmlAttribute("NguoiSua")]
		[Bindable(true)]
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

		// Token: 0x17001631 RID: 5681
		// (get) Token: 0x06003A68 RID: 14952 RVA: 0x000DC160 File Offset: 0x000DA360
		// (set) Token: 0x06003A69 RID: 14953 RVA: 0x000DC17D File Offset: 0x000DA37D
		[Bindable(true)]
		[XmlAttribute("NgaySua")]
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

		// Token: 0x17001632 RID: 5682
		// (get) Token: 0x06003A6A RID: 14954 RVA: 0x000DC194 File Offset: 0x000DA394
		// (set) Token: 0x06003A6B RID: 14955 RVA: 0x000DC1B1 File Offset: 0x000DA3B1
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

		// Token: 0x06003A6C RID: 14956 RVA: 0x000DC1C4 File Offset: 0x000DA3C4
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

		// Token: 0x06003A6D RID: 14957 RVA: 0x000DC29C File Offset: 0x000DA49C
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

		// Token: 0x17001633 RID: 5683
		// (get) Token: 0x06003A6E RID: 14958 RVA: 0x000DC384 File Offset: 0x000DA584
		public static TableSchema.TableColumn IdQuanheColumn
		{
			get
			{
				return QheDoituongThuoc.Schema.Columns[0];
			}
		}

		// Token: 0x17001634 RID: 5684
		// (get) Token: 0x06003A6F RID: 14959 RVA: 0x000DC3A8 File Offset: 0x000DA5A8
		public static TableSchema.TableColumn IdDoituongKcbColumn
		{
			get
			{
				return QheDoituongThuoc.Schema.Columns[1];
			}
		}

		// Token: 0x17001635 RID: 5685
		// (get) Token: 0x06003A70 RID: 14960 RVA: 0x000DC3CC File Offset: 0x000DA5CC
		public static TableSchema.TableColumn IdLoaithuocColumn
		{
			get
			{
				return QheDoituongThuoc.Schema.Columns[2];
			}
		}

		// Token: 0x17001636 RID: 5686
		// (get) Token: 0x06003A71 RID: 14961 RVA: 0x000DC3F0 File Offset: 0x000DA5F0
		public static TableSchema.TableColumn IdThuocColumn
		{
			get
			{
				return QheDoituongThuoc.Schema.Columns[3];
			}
		}

		// Token: 0x17001637 RID: 5687
		// (get) Token: 0x06003A72 RID: 14962 RVA: 0x000DC414 File Offset: 0x000DA614
		public static TableSchema.TableColumn TyleGiamgiaColumn
		{
			get
			{
				return QheDoituongThuoc.Schema.Columns[4];
			}
		}

		// Token: 0x17001638 RID: 5688
		// (get) Token: 0x06003A73 RID: 14963 RVA: 0x000DC438 File Offset: 0x000DA638
		public static TableSchema.TableColumn KieuGiamgiaColumn
		{
			get
			{
				return QheDoituongThuoc.Schema.Columns[5];
			}
		}

		// Token: 0x17001639 RID: 5689
		// (get) Token: 0x06003A74 RID: 14964 RVA: 0x000DC45C File Offset: 0x000DA65C
		public static TableSchema.TableColumn DonGiaColumn
		{
			get
			{
				return QheDoituongThuoc.Schema.Columns[6];
			}
		}

		// Token: 0x1700163A RID: 5690
		// (get) Token: 0x06003A75 RID: 14965 RVA: 0x000DC480 File Offset: 0x000DA680
		public static TableSchema.TableColumn PhuthuDungtuyenColumn
		{
			get
			{
				return QheDoituongThuoc.Schema.Columns[7];
			}
		}

		// Token: 0x1700163B RID: 5691
		// (get) Token: 0x06003A76 RID: 14966 RVA: 0x000DC4A4 File Offset: 0x000DA6A4
		public static TableSchema.TableColumn IdLoaidoituongKcbColumn
		{
			get
			{
				return QheDoituongThuoc.Schema.Columns[8];
			}
		}

		// Token: 0x1700163C RID: 5692
		// (get) Token: 0x06003A77 RID: 14967 RVA: 0x000DC4C8 File Offset: 0x000DA6C8
		public static TableSchema.TableColumn PhuthuTraituyenColumn
		{
			get
			{
				return QheDoituongThuoc.Schema.Columns[9];
			}
		}

		// Token: 0x1700163D RID: 5693
		// (get) Token: 0x06003A78 RID: 14968 RVA: 0x000DC4EC File Offset: 0x000DA6EC
		public static TableSchema.TableColumn MaDoituongKcbColumn
		{
			get
			{
				return QheDoituongThuoc.Schema.Columns[10];
			}
		}

		// Token: 0x1700163E RID: 5694
		// (get) Token: 0x06003A79 RID: 14969 RVA: 0x000DC510 File Offset: 0x000DA710
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return QheDoituongThuoc.Schema.Columns[11];
			}
		}

		// Token: 0x1700163F RID: 5695
		// (get) Token: 0x06003A7A RID: 14970 RVA: 0x000DC534 File Offset: 0x000DA734
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return QheDoituongThuoc.Schema.Columns[12];
			}
		}

		// Token: 0x17001640 RID: 5696
		// (get) Token: 0x06003A7B RID: 14971 RVA: 0x000DC558 File Offset: 0x000DA758
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return QheDoituongThuoc.Schema.Columns[13];
			}
		}

		// Token: 0x17001641 RID: 5697
		// (get) Token: 0x06003A7C RID: 14972 RVA: 0x000DC57C File Offset: 0x000DA77C
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return QheDoituongThuoc.Schema.Columns[14];
			}
		}

		// Token: 0x17001642 RID: 5698
		// (get) Token: 0x06003A7D RID: 14973 RVA: 0x000DC5A0 File Offset: 0x000DA7A0
		public static TableSchema.TableColumn MaKhoaThuchienColumn
		{
			get
			{
				return QheDoituongThuoc.Schema.Columns[15];
			}
		}

		// Token: 0x06003A7E RID: 14974 RVA: 0x000DC5C4 File Offset: 0x000DA7C4
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06003A7F RID: 14975 RVA: 0x000DC5DC File Offset: 0x000DA7DC
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06003A80 RID: 14976 RVA: 0x000DC5F4 File Offset: 0x000DA7F4
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06003A81 RID: 14977 RVA: 0x000DC5FC File Offset: 0x000DA7FC
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003A82 RID: 14978 RVA: 0x000DC605 File Offset: 0x000DA805
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003A83 RID: 14979 RVA: 0x000DC60E File Offset: 0x000DA80E
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003A84 RID: 14980 RVA: 0x000DC618 File Offset: 0x000DA818
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06003A85 RID: 14981 RVA: 0x000DC630 File Offset: 0x000DA830
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06003A86 RID: 14982 RVA: 0x000DC648 File Offset: 0x000DA848
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06003A87 RID: 14983 RVA: 0x000DC660 File Offset: 0x000DA860
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06003A88 RID: 14984 RVA: 0x000DC678 File Offset: 0x000DA878
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06003A89 RID: 14985 RVA: 0x000DC690 File Offset: 0x000DA890
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06003A8A RID: 14986 RVA: 0x000DC6A7 File Offset: 0x000DA8A7
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06003A8B RID: 14987 RVA: 0x000DC6AF File Offset: 0x000DA8AF
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06003A8C RID: 14988 RVA: 0x000DC6B7 File Offset: 0x000DA8B7
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06003A8D RID: 14989 RVA: 0x000DC6C0 File Offset: 0x000DA8C0
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06003A8E RID: 14990 RVA: 0x000DC6D8 File Offset: 0x000DA8D8
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06003A8F RID: 14991 RVA: 0x000DC6F0 File Offset: 0x000DA8F0
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06003A90 RID: 14992 RVA: 0x000DC708 File Offset: 0x000DA908
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06003A91 RID: 14993 RVA: 0x000DC71F File Offset: 0x000DA91F
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06003A92 RID: 14994 RVA: 0x000DC72C File Offset: 0x000DA92C
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06003A93 RID: 14995 RVA: 0x000DC744 File Offset: 0x000DA944
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06003A94 RID: 14996 RVA: 0x000DC75C File Offset: 0x000DA95C
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06003A95 RID: 14997 RVA: 0x000DC774 File Offset: 0x000DA974
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06003A96 RID: 14998 RVA: 0x000DC78C File Offset: 0x000DA98C
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06003A97 RID: 14999 RVA: 0x000DC7A4 File Offset: 0x000DA9A4
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06003A98 RID: 15000 RVA: 0x000DC7B0 File Offset: 0x000DA9B0
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06003A99 RID: 15001 RVA: 0x000DC7C7 File Offset: 0x000DA9C7
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06003A9A RID: 15002 RVA: 0x000DC7D0 File Offset: 0x000DA9D0
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06003A9B RID: 15003 RVA: 0x000DC7DC File Offset: 0x000DA9DC
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06003A9C RID: 15004 RVA: 0x000DC7F3 File Offset: 0x000DA9F3
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06003A9D RID: 15005 RVA: 0x000DC7FB File Offset: 0x000DA9FB
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06003A9E RID: 15006 RVA: 0x000DC803 File Offset: 0x000DAA03
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06003A9F RID: 15007 RVA: 0x000DC80C File Offset: 0x000DAA0C
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06003AA0 RID: 15008 RVA: 0x000DC823 File Offset: 0x000DAA23
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06003AA1 RID: 15009 RVA: 0x000DC82C File Offset: 0x000DAA2C
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06003AA2 RID: 15010 RVA: 0x000DC843 File Offset: 0x000DAA43
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06003AA3 RID: 15011 RVA: 0x000DC84C File Offset: 0x000DAA4C
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06003AA4 RID: 15012 RVA: 0x000DC864 File Offset: 0x000DAA64
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06003AA5 RID: 15013 RVA: 0x000DC87C File Offset: 0x000DAA7C
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020001BC RID: 444
		public struct Columns
		{
			// Token: 0x04000BFA RID: 3066
			public static string IdQuanhe = "id_quanhe";

			// Token: 0x04000BFB RID: 3067
			public static string IdDoituongKcb = "id_doituong_kcb";

			// Token: 0x04000BFC RID: 3068
			public static string IdLoaithuoc = "id_loaithuoc";

			// Token: 0x04000BFD RID: 3069
			public static string IdThuoc = "id_thuoc";

			// Token: 0x04000BFE RID: 3070
			public static string TyleGiamgia = "tyle_giamgia";

			// Token: 0x04000BFF RID: 3071
			public static string KieuGiamgia = "kieu_giamgia";

			// Token: 0x04000C00 RID: 3072
			public static string DonGia = "don_gia";

			// Token: 0x04000C01 RID: 3073
			public static string PhuthuDungtuyen = "phuthu_dungtuyen";

			// Token: 0x04000C02 RID: 3074
			public static string IdLoaidoituongKcb = "id_loaidoituong_kcb";

			// Token: 0x04000C03 RID: 3075
			public static string PhuthuTraituyen = "phuthu_traituyen";

			// Token: 0x04000C04 RID: 3076
			public static string MaDoituongKcb = "ma_doituong_kcb";

			// Token: 0x04000C05 RID: 3077
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000C06 RID: 3078
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000C07 RID: 3079
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000C08 RID: 3080
			public static string NgaySua = "ngay_sua";

			// Token: 0x04000C09 RID: 3081
			public static string MaKhoaThuchien = "ma_khoa_thuchien";
		}
	}
}
