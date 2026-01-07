using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001B3 RID: 435
	[Serializable]
	public class QheDoituongGoidichvu : ActiveRecord<QheDoituongGoidichvu>, IActiveRecord, IRecordBase
	{
		// Token: 0x0600398B RID: 14731 RVA: 0x000D936C File Offset: 0x000D756C
		public QheDoituongGoidichvu()
		{
			QheDoituongGoidichvu.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x0600398C RID: 14732 RVA: 0x000D938B File Offset: 0x000D758B
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x0600398D RID: 14733 RVA: 0x000D9398 File Offset: 0x000D7598
		public QheDoituongGoidichvu(bool useDatabaseDefaults)
		{
			QheDoituongGoidichvu.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x0600398E RID: 14734 RVA: 0x000D93CA File Offset: 0x000D75CA
		public QheDoituongGoidichvu(object keyID)
		{
			QheDoituongGoidichvu.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x0600398F RID: 14735 RVA: 0x000D93EA File Offset: 0x000D75EA
		public QheDoituongGoidichvu(string columnName, object columnValue)
		{
			QheDoituongGoidichvu.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06003990 RID: 14736 RVA: 0x000D940B File Offset: 0x000D760B
		protected static void SetSQLProps()
		{
			QheDoituongGoidichvu.GetTableSchema();
		}

		// Token: 0x06003991 RID: 14737 RVA: 0x000D9414 File Offset: 0x000D7614
		public static Query CreateQuery()
		{
			return new Query(QheDoituongGoidichvu.Schema);
		}

		// Token: 0x170015F8 RID: 5624
		// (get) Token: 0x06003992 RID: 14738 RVA: 0x000D9430 File Offset: 0x000D7630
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

		// Token: 0x06003993 RID: 14739 RVA: 0x000D945C File Offset: 0x000D765C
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

		// Token: 0x170015F9 RID: 5625
		// (get) Token: 0x06003994 RID: 14740 RVA: 0x000D9C78 File Offset: 0x000D7E78
		// (set) Token: 0x06003995 RID: 14741 RVA: 0x000D9C95 File Offset: 0x000D7E95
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

		// Token: 0x170015FA RID: 5626
		// (get) Token: 0x06003996 RID: 14742 RVA: 0x000D9CAC File Offset: 0x000D7EAC
		// (set) Token: 0x06003997 RID: 14743 RVA: 0x000D9CC9 File Offset: 0x000D7EC9
		[XmlAttribute("IdDoituongKcb")]
		[Bindable(true)]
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

		// Token: 0x170015FB RID: 5627
		// (get) Token: 0x06003998 RID: 14744 RVA: 0x000D9CE0 File Offset: 0x000D7EE0
		// (set) Token: 0x06003999 RID: 14745 RVA: 0x000D9CFD File Offset: 0x000D7EFD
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

		// Token: 0x170015FC RID: 5628
		// (get) Token: 0x0600399A RID: 14746 RVA: 0x000D9D10 File Offset: 0x000D7F10
		// (set) Token: 0x0600399B RID: 14747 RVA: 0x000D9D2D File Offset: 0x000D7F2D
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

		// Token: 0x170015FD RID: 5629
		// (get) Token: 0x0600399C RID: 14748 RVA: 0x000D9D44 File Offset: 0x000D7F44
		// (set) Token: 0x0600399D RID: 14749 RVA: 0x000D9D61 File Offset: 0x000D7F61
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

		// Token: 0x170015FE RID: 5630
		// (get) Token: 0x0600399E RID: 14750 RVA: 0x000D9D74 File Offset: 0x000D7F74
		// (set) Token: 0x0600399F RID: 14751 RVA: 0x000D9D91 File Offset: 0x000D7F91
		[XmlAttribute("TyleGiam")]
		[Bindable(true)]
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

		// Token: 0x170015FF RID: 5631
		// (get) Token: 0x060039A0 RID: 14752 RVA: 0x000D9DA8 File Offset: 0x000D7FA8
		// (set) Token: 0x060039A1 RID: 14753 RVA: 0x000D9DC5 File Offset: 0x000D7FC5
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

		// Token: 0x17001600 RID: 5632
		// (get) Token: 0x060039A2 RID: 14754 RVA: 0x000D9DDC File Offset: 0x000D7FDC
		// (set) Token: 0x060039A3 RID: 14755 RVA: 0x000D9DF9 File Offset: 0x000D7FF9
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

		// Token: 0x17001601 RID: 5633
		// (get) Token: 0x060039A4 RID: 14756 RVA: 0x000D9E10 File Offset: 0x000D8010
		// (set) Token: 0x060039A5 RID: 14757 RVA: 0x000D9E2D File Offset: 0x000D802D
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

		// Token: 0x17001602 RID: 5634
		// (get) Token: 0x060039A6 RID: 14758 RVA: 0x000D9E44 File Offset: 0x000D8044
		// (set) Token: 0x060039A7 RID: 14759 RVA: 0x000D9E61 File Offset: 0x000D8061
		[XmlAttribute("PhuthuTraituyen")]
		[Bindable(true)]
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

		// Token: 0x17001603 RID: 5635
		// (get) Token: 0x060039A8 RID: 14760 RVA: 0x000D9E78 File Offset: 0x000D8078
		// (set) Token: 0x060039A9 RID: 14761 RVA: 0x000D9E95 File Offset: 0x000D8095
		[Bindable(true)]
		[XmlAttribute("MotaThem")]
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

		// Token: 0x17001604 RID: 5636
		// (get) Token: 0x060039AA RID: 14762 RVA: 0x000D9EA8 File Offset: 0x000D80A8
		// (set) Token: 0x060039AB RID: 14763 RVA: 0x000D9EC5 File Offset: 0x000D80C5
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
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

		// Token: 0x17001605 RID: 5637
		// (get) Token: 0x060039AC RID: 14764 RVA: 0x000D9EDC File Offset: 0x000D80DC
		// (set) Token: 0x060039AD RID: 14765 RVA: 0x000D9EF9 File Offset: 0x000D80F9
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

		// Token: 0x17001606 RID: 5638
		// (get) Token: 0x060039AE RID: 14766 RVA: 0x000D9F0C File Offset: 0x000D810C
		// (set) Token: 0x060039AF RID: 14767 RVA: 0x000D9F29 File Offset: 0x000D8129
		[XmlAttribute("NgaySua")]
		[Bindable(true)]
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

		// Token: 0x17001607 RID: 5639
		// (get) Token: 0x060039B0 RID: 14768 RVA: 0x000D9F40 File Offset: 0x000D8140
		// (set) Token: 0x060039B1 RID: 14769 RVA: 0x000D9F5D File Offset: 0x000D815D
		[XmlAttribute("NguoiSua")]
		[Bindable(true)]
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

		// Token: 0x17001608 RID: 5640
		// (get) Token: 0x060039B2 RID: 14770 RVA: 0x000D9F70 File Offset: 0x000D8170
		// (set) Token: 0x060039B3 RID: 14771 RVA: 0x000D9F8D File Offset: 0x000D818D
		[XmlAttribute("MaKhoaThuchien")]
		[Bindable(true)]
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

		// Token: 0x060039B4 RID: 14772 RVA: 0x000D9FA0 File Offset: 0x000D81A0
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

		// Token: 0x060039B5 RID: 14773 RVA: 0x000DA078 File Offset: 0x000D8278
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

		// Token: 0x17001609 RID: 5641
		// (get) Token: 0x060039B6 RID: 14774 RVA: 0x000DA160 File Offset: 0x000D8360
		public static TableSchema.TableColumn IdQuanheColumn
		{
			get
			{
				return QheDoituongGoidichvu.Schema.Columns[0];
			}
		}

		// Token: 0x1700160A RID: 5642
		// (get) Token: 0x060039B7 RID: 14775 RVA: 0x000DA184 File Offset: 0x000D8384
		public static TableSchema.TableColumn IdDoituongKcbColumn
		{
			get
			{
				return QheDoituongGoidichvu.Schema.Columns[1];
			}
		}

		// Token: 0x1700160B RID: 5643
		// (get) Token: 0x060039B8 RID: 14776 RVA: 0x000DA1A8 File Offset: 0x000D83A8
		public static TableSchema.TableColumn MaDoituongKcbColumn
		{
			get
			{
				return QheDoituongGoidichvu.Schema.Columns[2];
			}
		}

		// Token: 0x1700160C RID: 5644
		// (get) Token: 0x060039B9 RID: 14777 RVA: 0x000DA1CC File Offset: 0x000D83CC
		public static TableSchema.TableColumn IdLoaidoituongKcbColumn
		{
			get
			{
				return QheDoituongGoidichvu.Schema.Columns[3];
			}
		}

		// Token: 0x1700160D RID: 5645
		// (get) Token: 0x060039BA RID: 14778 RVA: 0x000DA1F0 File Offset: 0x000D83F0
		public static TableSchema.TableColumn MaGoidichvuColumn
		{
			get
			{
				return QheDoituongGoidichvu.Schema.Columns[4];
			}
		}

		// Token: 0x1700160E RID: 5646
		// (get) Token: 0x060039BB RID: 14779 RVA: 0x000DA214 File Offset: 0x000D8414
		public static TableSchema.TableColumn TyleGiamColumn
		{
			get
			{
				return QheDoituongGoidichvu.Schema.Columns[5];
			}
		}

		// Token: 0x1700160F RID: 5647
		// (get) Token: 0x060039BC RID: 14780 RVA: 0x000DA238 File Offset: 0x000D8438
		public static TableSchema.TableColumn KieuGiamgiaColumn
		{
			get
			{
				return QheDoituongGoidichvu.Schema.Columns[6];
			}
		}

		// Token: 0x17001610 RID: 5648
		// (get) Token: 0x060039BD RID: 14781 RVA: 0x000DA25C File Offset: 0x000D845C
		public static TableSchema.TableColumn DonGiaColumn
		{
			get
			{
				return QheDoituongGoidichvu.Schema.Columns[7];
			}
		}

		// Token: 0x17001611 RID: 5649
		// (get) Token: 0x060039BE RID: 14782 RVA: 0x000DA280 File Offset: 0x000D8480
		public static TableSchema.TableColumn PhuthuDungtuyenColumn
		{
			get
			{
				return QheDoituongGoidichvu.Schema.Columns[8];
			}
		}

		// Token: 0x17001612 RID: 5650
		// (get) Token: 0x060039BF RID: 14783 RVA: 0x000DA2A4 File Offset: 0x000D84A4
		public static TableSchema.TableColumn PhuthuTraituyenColumn
		{
			get
			{
				return QheDoituongGoidichvu.Schema.Columns[9];
			}
		}

		// Token: 0x17001613 RID: 5651
		// (get) Token: 0x060039C0 RID: 14784 RVA: 0x000DA2C8 File Offset: 0x000D84C8
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return QheDoituongGoidichvu.Schema.Columns[10];
			}
		}

		// Token: 0x17001614 RID: 5652
		// (get) Token: 0x060039C1 RID: 14785 RVA: 0x000DA2EC File Offset: 0x000D84EC
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return QheDoituongGoidichvu.Schema.Columns[11];
			}
		}

		// Token: 0x17001615 RID: 5653
		// (get) Token: 0x060039C2 RID: 14786 RVA: 0x000DA310 File Offset: 0x000D8510
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return QheDoituongGoidichvu.Schema.Columns[12];
			}
		}

		// Token: 0x17001616 RID: 5654
		// (get) Token: 0x060039C3 RID: 14787 RVA: 0x000DA334 File Offset: 0x000D8534
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return QheDoituongGoidichvu.Schema.Columns[13];
			}
		}

		// Token: 0x17001617 RID: 5655
		// (get) Token: 0x060039C4 RID: 14788 RVA: 0x000DA358 File Offset: 0x000D8558
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return QheDoituongGoidichvu.Schema.Columns[14];
			}
		}

		// Token: 0x17001618 RID: 5656
		// (get) Token: 0x060039C5 RID: 14789 RVA: 0x000DA37C File Offset: 0x000D857C
		public static TableSchema.TableColumn MaKhoaThuchienColumn
		{
			get
			{
				return QheDoituongGoidichvu.Schema.Columns[15];
			}
		}

		// Token: 0x060039C6 RID: 14790 RVA: 0x000DA3A0 File Offset: 0x000D85A0
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060039C7 RID: 14791 RVA: 0x000DA3B8 File Offset: 0x000D85B8
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060039C8 RID: 14792 RVA: 0x000DA3D0 File Offset: 0x000D85D0
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060039C9 RID: 14793 RVA: 0x000DA3D8 File Offset: 0x000D85D8
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060039CA RID: 14794 RVA: 0x000DA3E1 File Offset: 0x000D85E1
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060039CB RID: 14795 RVA: 0x000DA3EA File Offset: 0x000D85EA
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060039CC RID: 14796 RVA: 0x000DA3F4 File Offset: 0x000D85F4
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060039CD RID: 14797 RVA: 0x000DA40C File Offset: 0x000D860C
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060039CE RID: 14798 RVA: 0x000DA424 File Offset: 0x000D8624
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060039CF RID: 14799 RVA: 0x000DA43C File Offset: 0x000D863C
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060039D0 RID: 14800 RVA: 0x000DA454 File Offset: 0x000D8654
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060039D1 RID: 14801 RVA: 0x000DA46C File Offset: 0x000D866C
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060039D2 RID: 14802 RVA: 0x000DA483 File Offset: 0x000D8683
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060039D3 RID: 14803 RVA: 0x000DA48B File Offset: 0x000D868B
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060039D4 RID: 14804 RVA: 0x000DA493 File Offset: 0x000D8693
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060039D5 RID: 14805 RVA: 0x000DA49C File Offset: 0x000D869C
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060039D6 RID: 14806 RVA: 0x000DA4B4 File Offset: 0x000D86B4
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060039D7 RID: 14807 RVA: 0x000DA4CC File Offset: 0x000D86CC
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060039D8 RID: 14808 RVA: 0x000DA4E4 File Offset: 0x000D86E4
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060039D9 RID: 14809 RVA: 0x000DA4FB File Offset: 0x000D86FB
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060039DA RID: 14810 RVA: 0x000DA508 File Offset: 0x000D8708
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060039DB RID: 14811 RVA: 0x000DA520 File Offset: 0x000D8720
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060039DC RID: 14812 RVA: 0x000DA538 File Offset: 0x000D8738
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060039DD RID: 14813 RVA: 0x000DA550 File Offset: 0x000D8750
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060039DE RID: 14814 RVA: 0x000DA568 File Offset: 0x000D8768
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060039DF RID: 14815 RVA: 0x000DA580 File Offset: 0x000D8780
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060039E0 RID: 14816 RVA: 0x000DA58C File Offset: 0x000D878C
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060039E1 RID: 14817 RVA: 0x000DA5A3 File Offset: 0x000D87A3
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060039E2 RID: 14818 RVA: 0x000DA5AC File Offset: 0x000D87AC
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060039E3 RID: 14819 RVA: 0x000DA5B8 File Offset: 0x000D87B8
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060039E4 RID: 14820 RVA: 0x000DA5CF File Offset: 0x000D87CF
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060039E5 RID: 14821 RVA: 0x000DA5D7 File Offset: 0x000D87D7
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060039E6 RID: 14822 RVA: 0x000DA5DF File Offset: 0x000D87DF
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060039E7 RID: 14823 RVA: 0x000DA5E8 File Offset: 0x000D87E8
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060039E8 RID: 14824 RVA: 0x000DA5FF File Offset: 0x000D87FF
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x060039E9 RID: 14825 RVA: 0x000DA608 File Offset: 0x000D8808
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060039EA RID: 14826 RVA: 0x000DA61F File Offset: 0x000D881F
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x060039EB RID: 14827 RVA: 0x000DA628 File Offset: 0x000D8828
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060039EC RID: 14828 RVA: 0x000DA640 File Offset: 0x000D8840
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060039ED RID: 14829 RVA: 0x000DA658 File Offset: 0x000D8858
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020001B4 RID: 436
		public struct Columns
		{
			// Token: 0x04000BE3 RID: 3043
			public static string IdQuanhe = "id_quanhe";

			// Token: 0x04000BE4 RID: 3044
			public static string IdDoituongKcb = "id_doituong_kcb";

			// Token: 0x04000BE5 RID: 3045
			public static string MaDoituongKcb = "ma_doituong_kcb";

			// Token: 0x04000BE6 RID: 3046
			public static string IdLoaidoituongKcb = "id_loaidoituong_kcb";

			// Token: 0x04000BE7 RID: 3047
			public static string MaGoidichvu = "ma_goidichvu";

			// Token: 0x04000BE8 RID: 3048
			public static string TyleGiam = "tyle_giam";

			// Token: 0x04000BE9 RID: 3049
			public static string KieuGiamgia = "kieu_giamgia";

			// Token: 0x04000BEA RID: 3050
			public static string DonGia = "don_gia";

			// Token: 0x04000BEB RID: 3051
			public static string PhuthuDungtuyen = "phuthu_dungtuyen";

			// Token: 0x04000BEC RID: 3052
			public static string PhuthuTraituyen = "phuthu_traituyen";

			// Token: 0x04000BED RID: 3053
			public static string MotaThem = "mota_them";

			// Token: 0x04000BEE RID: 3054
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000BEF RID: 3055
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000BF0 RID: 3056
			public static string NgaySua = "ngay_sua";

			// Token: 0x04000BF1 RID: 3057
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000BF2 RID: 3058
			public static string MaKhoaThuchien = "ma_khoa_thuchien";
		}
	}
}
