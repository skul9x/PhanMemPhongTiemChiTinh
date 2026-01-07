using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000042 RID: 66
	[Serializable]
	public class DmucDonthuocmauChitiet : ActiveRecord<DmucDonthuocmauChitiet>, IActiveRecord, IRecordBase
	{
		// Token: 0x0600069B RID: 1691 RVA: 0x000173E4 File Offset: 0x000155E4
		public DmucDonthuocmauChitiet()
		{
			DmucDonthuocmauChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x0600069C RID: 1692 RVA: 0x00017403 File Offset: 0x00015603
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x0600069D RID: 1693 RVA: 0x00017410 File Offset: 0x00015610
		public DmucDonthuocmauChitiet(bool useDatabaseDefaults)
		{
			DmucDonthuocmauChitiet.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x0600069E RID: 1694 RVA: 0x00017442 File Offset: 0x00015642
		public DmucDonthuocmauChitiet(object keyID)
		{
			DmucDonthuocmauChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x0600069F RID: 1695 RVA: 0x00017462 File Offset: 0x00015662
		public DmucDonthuocmauChitiet(string columnName, object columnValue)
		{
			DmucDonthuocmauChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060006A0 RID: 1696 RVA: 0x00017483 File Offset: 0x00015683
		protected static void SetSQLProps()
		{
			DmucDonthuocmauChitiet.GetTableSchema();
		}

		// Token: 0x060006A1 RID: 1697 RVA: 0x0001748C File Offset: 0x0001568C
		public static Query CreateQuery()
		{
			return new Query(DmucDonthuocmauChitiet.Schema);
		}

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x060006A2 RID: 1698 RVA: 0x000174A8 File Offset: 0x000156A8
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<DmucDonthuocmauChitiet>.BaseSchema == null)
				{
					DmucDonthuocmauChitiet.SetSQLProps();
				}
				return RecordBase<DmucDonthuocmauChitiet>.BaseSchema;
			}
		}

		// Token: 0x060006A3 RID: 1699 RVA: 0x000174D4 File Offset: 0x000156D4
		private static void GetTableSchema()
		{
			if (!RecordBase<DmucDonthuocmauChitiet>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("dmuc_donthuocmau_chitiet", TableType.Table, DataService.GetInstance("ORM"));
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
				tableColumn2.ColumnName = "id_nhom";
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
				tableColumn3.ColumnName = "id_loaithuoc";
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
				tableColumn5.ColumnName = "so_luong";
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
				tableColumn6.ColumnName = "stt_hienthi";
				tableColumn6.DataType = DbType.Int16;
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
				tableColumn7.ColumnName = "donvi_tinh";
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
				tableColumn8.ColumnName = "solan_dung";
				tableColumn8.DataType = DbType.String;
				tableColumn8.MaxLength = 20;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = true;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "soluong_dung";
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
				tableColumn10.ColumnName = "cach_dung";
				tableColumn10.DataType = DbType.String;
				tableColumn10.MaxLength = 100;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "chidan_them";
				tableColumn11.DataType = DbType.String;
				tableColumn11.MaxLength = 100;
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
				tableColumn12.MaxLength = 20;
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
				RecordBase<DmucDonthuocmauChitiet>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("dmuc_donthuocmau_chitiet", table);
			}
		}

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x060006A4 RID: 1700 RVA: 0x00017B7C File Offset: 0x00015D7C
		// (set) Token: 0x060006A5 RID: 1701 RVA: 0x00017B99 File Offset: 0x00015D99
		[Bindable(true)]
		[XmlAttribute("IdChitiet")]
		public int IdChitiet
		{
			get
			{
				return base.GetColumnValue<int>(DmucDonthuocmauChitiet.Columns.IdChitiet);
			}
			set
			{
				base.SetColumnValue(DmucDonthuocmauChitiet.Columns.IdChitiet, value);
			}
		}

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x060006A6 RID: 1702 RVA: 0x00017BB0 File Offset: 0x00015DB0
		// (set) Token: 0x060006A7 RID: 1703 RVA: 0x00017BCD File Offset: 0x00015DCD
		[XmlAttribute("IdNhom")]
		[Bindable(true)]
		public int IdNhom
		{
			get
			{
				return base.GetColumnValue<int>(DmucDonthuocmauChitiet.Columns.IdNhom);
			}
			set
			{
				base.SetColumnValue(DmucDonthuocmauChitiet.Columns.IdNhom, value);
			}
		}

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x060006A8 RID: 1704 RVA: 0x00017BE4 File Offset: 0x00015DE4
		// (set) Token: 0x060006A9 RID: 1705 RVA: 0x00017C01 File Offset: 0x00015E01
		[XmlAttribute("IdLoaithuoc")]
		[Bindable(true)]
		public int IdLoaithuoc
		{
			get
			{
				return base.GetColumnValue<int>(DmucDonthuocmauChitiet.Columns.IdLoaithuoc);
			}
			set
			{
				base.SetColumnValue(DmucDonthuocmauChitiet.Columns.IdLoaithuoc, value);
			}
		}

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x060006AA RID: 1706 RVA: 0x00017C18 File Offset: 0x00015E18
		// (set) Token: 0x060006AB RID: 1707 RVA: 0x00017C35 File Offset: 0x00015E35
		[Bindable(true)]
		[XmlAttribute("IdThuoc")]
		public int IdThuoc
		{
			get
			{
				return base.GetColumnValue<int>(DmucDonthuocmauChitiet.Columns.IdThuoc);
			}
			set
			{
				base.SetColumnValue(DmucDonthuocmauChitiet.Columns.IdThuoc, value);
			}
		}

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x060006AC RID: 1708 RVA: 0x00017C4C File Offset: 0x00015E4C
		// (set) Token: 0x060006AD RID: 1709 RVA: 0x00017C69 File Offset: 0x00015E69
		[XmlAttribute("SoLuong")]
		[Bindable(true)]
		public decimal? SoLuong
		{
			get
			{
				return base.GetColumnValue<decimal?>(DmucDonthuocmauChitiet.Columns.SoLuong);
			}
			set
			{
				base.SetColumnValue(DmucDonthuocmauChitiet.Columns.SoLuong, value);
			}
		}

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x060006AE RID: 1710 RVA: 0x00017C80 File Offset: 0x00015E80
		// (set) Token: 0x060006AF RID: 1711 RVA: 0x00017C9D File Offset: 0x00015E9D
		[Bindable(true)]
		[XmlAttribute("SttHienthi")]
		public short? SttHienthi
		{
			get
			{
				return base.GetColumnValue<short?>(DmucDonthuocmauChitiet.Columns.SttHienthi);
			}
			set
			{
				base.SetColumnValue(DmucDonthuocmauChitiet.Columns.SttHienthi, value);
			}
		}

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x060006B0 RID: 1712 RVA: 0x00017CB4 File Offset: 0x00015EB4
		// (set) Token: 0x060006B1 RID: 1713 RVA: 0x00017CD1 File Offset: 0x00015ED1
		[Bindable(true)]
		[XmlAttribute("DonviTinh")]
		public string DonviTinh
		{
			get
			{
				return base.GetColumnValue<string>(DmucDonthuocmauChitiet.Columns.DonviTinh);
			}
			set
			{
				base.SetColumnValue(DmucDonthuocmauChitiet.Columns.DonviTinh, value);
			}
		}

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x060006B2 RID: 1714 RVA: 0x00017CE4 File Offset: 0x00015EE4
		// (set) Token: 0x060006B3 RID: 1715 RVA: 0x00017D01 File Offset: 0x00015F01
		[XmlAttribute("SolanDung")]
		[Bindable(true)]
		public string SolanDung
		{
			get
			{
				return base.GetColumnValue<string>(DmucDonthuocmauChitiet.Columns.SolanDung);
			}
			set
			{
				base.SetColumnValue(DmucDonthuocmauChitiet.Columns.SolanDung, value);
			}
		}

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x060006B4 RID: 1716 RVA: 0x00017D14 File Offset: 0x00015F14
		// (set) Token: 0x060006B5 RID: 1717 RVA: 0x00017D31 File Offset: 0x00015F31
		[XmlAttribute("SoluongDung")]
		[Bindable(true)]
		public string SoluongDung
		{
			get
			{
				return base.GetColumnValue<string>(DmucDonthuocmauChitiet.Columns.SoluongDung);
			}
			set
			{
				base.SetColumnValue(DmucDonthuocmauChitiet.Columns.SoluongDung, value);
			}
		}

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x060006B6 RID: 1718 RVA: 0x00017D44 File Offset: 0x00015F44
		// (set) Token: 0x060006B7 RID: 1719 RVA: 0x00017D61 File Offset: 0x00015F61
		[XmlAttribute("CachDung")]
		[Bindable(true)]
		public string CachDung
		{
			get
			{
				return base.GetColumnValue<string>(DmucDonthuocmauChitiet.Columns.CachDung);
			}
			set
			{
				base.SetColumnValue(DmucDonthuocmauChitiet.Columns.CachDung, value);
			}
		}

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x060006B8 RID: 1720 RVA: 0x00017D74 File Offset: 0x00015F74
		// (set) Token: 0x060006B9 RID: 1721 RVA: 0x00017D91 File Offset: 0x00015F91
		[XmlAttribute("ChidanThem")]
		[Bindable(true)]
		public string ChidanThem
		{
			get
			{
				return base.GetColumnValue<string>(DmucDonthuocmauChitiet.Columns.ChidanThem);
			}
			set
			{
				base.SetColumnValue(DmucDonthuocmauChitiet.Columns.ChidanThem, value);
			}
		}

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x060006BA RID: 1722 RVA: 0x00017DA4 File Offset: 0x00015FA4
		// (set) Token: 0x060006BB RID: 1723 RVA: 0x00017DC1 File Offset: 0x00015FC1
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(DmucDonthuocmauChitiet.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(DmucDonthuocmauChitiet.Columns.NguoiTao, value);
			}
		}

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x060006BC RID: 1724 RVA: 0x00017DD4 File Offset: 0x00015FD4
		// (set) Token: 0x060006BD RID: 1725 RVA: 0x00017DF1 File Offset: 0x00015FF1
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
		public DateTime? NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(DmucDonthuocmauChitiet.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(DmucDonthuocmauChitiet.Columns.NgayTao, value);
			}
		}

		// Token: 0x060006BE RID: 1726 RVA: 0x00017E08 File Offset: 0x00016008
		public static void Insert(int varIdNhom, int varIdLoaithuoc, int varIdThuoc, decimal? varSoLuong, short? varSttHienthi, string varDonviTinh, string varSolanDung, string varSoluongDung, string varCachDung, string varChidanThem, string varNguoiTao, DateTime? varNgayTao)
		{
			DmucDonthuocmauChitiet dmucDonthuocmauChitiet = new DmucDonthuocmauChitiet();
			dmucDonthuocmauChitiet.IdNhom = varIdNhom;
			dmucDonthuocmauChitiet.IdLoaithuoc = varIdLoaithuoc;
			dmucDonthuocmauChitiet.IdThuoc = varIdThuoc;
			dmucDonthuocmauChitiet.SoLuong = varSoLuong;
			dmucDonthuocmauChitiet.SttHienthi = varSttHienthi;
			dmucDonthuocmauChitiet.DonviTinh = varDonviTinh;
			dmucDonthuocmauChitiet.SolanDung = varSolanDung;
			dmucDonthuocmauChitiet.SoluongDung = varSoluongDung;
			dmucDonthuocmauChitiet.CachDung = varCachDung;
			dmucDonthuocmauChitiet.ChidanThem = varChidanThem;
			dmucDonthuocmauChitiet.NguoiTao = varNguoiTao;
			dmucDonthuocmauChitiet.NgayTao = varNgayTao;
			if (HttpContext.Current != null)
			{
				dmucDonthuocmauChitiet.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucDonthuocmauChitiet.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x060006BF RID: 1727 RVA: 0x00017EC4 File Offset: 0x000160C4
		public static void Update(int varIdChitiet, int varIdNhom, int varIdLoaithuoc, int varIdThuoc, decimal? varSoLuong, short? varSttHienthi, string varDonviTinh, string varSolanDung, string varSoluongDung, string varCachDung, string varChidanThem, string varNguoiTao, DateTime? varNgayTao)
		{
			DmucDonthuocmauChitiet dmucDonthuocmauChitiet = new DmucDonthuocmauChitiet();
			dmucDonthuocmauChitiet.IdChitiet = varIdChitiet;
			dmucDonthuocmauChitiet.IdNhom = varIdNhom;
			dmucDonthuocmauChitiet.IdLoaithuoc = varIdLoaithuoc;
			dmucDonthuocmauChitiet.IdThuoc = varIdThuoc;
			dmucDonthuocmauChitiet.SoLuong = varSoLuong;
			dmucDonthuocmauChitiet.SttHienthi = varSttHienthi;
			dmucDonthuocmauChitiet.DonviTinh = varDonviTinh;
			dmucDonthuocmauChitiet.SolanDung = varSolanDung;
			dmucDonthuocmauChitiet.SoluongDung = varSoluongDung;
			dmucDonthuocmauChitiet.CachDung = varCachDung;
			dmucDonthuocmauChitiet.ChidanThem = varChidanThem;
			dmucDonthuocmauChitiet.NguoiTao = varNguoiTao;
			dmucDonthuocmauChitiet.NgayTao = varNgayTao;
			dmucDonthuocmauChitiet.IsNew = false;
			if (HttpContext.Current != null)
			{
				dmucDonthuocmauChitiet.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucDonthuocmauChitiet.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x060006C0 RID: 1728 RVA: 0x00017F90 File Offset: 0x00016190
		public static TableSchema.TableColumn IdChitietColumn
		{
			get
			{
				return DmucDonthuocmauChitiet.Schema.Columns[0];
			}
		}

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x060006C1 RID: 1729 RVA: 0x00017FB4 File Offset: 0x000161B4
		public static TableSchema.TableColumn IdNhomColumn
		{
			get
			{
				return DmucDonthuocmauChitiet.Schema.Columns[1];
			}
		}

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x060006C2 RID: 1730 RVA: 0x00017FD8 File Offset: 0x000161D8
		public static TableSchema.TableColumn IdLoaithuocColumn
		{
			get
			{
				return DmucDonthuocmauChitiet.Schema.Columns[2];
			}
		}

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x060006C3 RID: 1731 RVA: 0x00017FFC File Offset: 0x000161FC
		public static TableSchema.TableColumn IdThuocColumn
		{
			get
			{
				return DmucDonthuocmauChitiet.Schema.Columns[3];
			}
		}

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x060006C4 RID: 1732 RVA: 0x00018020 File Offset: 0x00016220
		public static TableSchema.TableColumn SoLuongColumn
		{
			get
			{
				return DmucDonthuocmauChitiet.Schema.Columns[4];
			}
		}

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x060006C5 RID: 1733 RVA: 0x00018044 File Offset: 0x00016244
		public static TableSchema.TableColumn SttHienthiColumn
		{
			get
			{
				return DmucDonthuocmauChitiet.Schema.Columns[5];
			}
		}

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x060006C6 RID: 1734 RVA: 0x00018068 File Offset: 0x00016268
		public static TableSchema.TableColumn DonviTinhColumn
		{
			get
			{
				return DmucDonthuocmauChitiet.Schema.Columns[6];
			}
		}

		// Token: 0x17000287 RID: 647
		// (get) Token: 0x060006C7 RID: 1735 RVA: 0x0001808C File Offset: 0x0001628C
		public static TableSchema.TableColumn SolanDungColumn
		{
			get
			{
				return DmucDonthuocmauChitiet.Schema.Columns[7];
			}
		}

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x060006C8 RID: 1736 RVA: 0x000180B0 File Offset: 0x000162B0
		public static TableSchema.TableColumn SoluongDungColumn
		{
			get
			{
				return DmucDonthuocmauChitiet.Schema.Columns[8];
			}
		}

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x060006C9 RID: 1737 RVA: 0x000180D4 File Offset: 0x000162D4
		public static TableSchema.TableColumn CachDungColumn
		{
			get
			{
				return DmucDonthuocmauChitiet.Schema.Columns[9];
			}
		}

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x060006CA RID: 1738 RVA: 0x000180F8 File Offset: 0x000162F8
		public static TableSchema.TableColumn ChidanThemColumn
		{
			get
			{
				return DmucDonthuocmauChitiet.Schema.Columns[10];
			}
		}

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x060006CB RID: 1739 RVA: 0x0001811C File Offset: 0x0001631C
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return DmucDonthuocmauChitiet.Schema.Columns[11];
			}
		}

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x060006CC RID: 1740 RVA: 0x00018140 File Offset: 0x00016340
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return DmucDonthuocmauChitiet.Schema.Columns[12];
			}
		}

		// Token: 0x060006CD RID: 1741 RVA: 0x00018164 File Offset: 0x00016364
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060006CE RID: 1742 RVA: 0x0001817C File Offset: 0x0001637C
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060006CF RID: 1743 RVA: 0x00018194 File Offset: 0x00016394
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060006D0 RID: 1744 RVA: 0x0001819C File Offset: 0x0001639C
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060006D1 RID: 1745 RVA: 0x000181A5 File Offset: 0x000163A5
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060006D2 RID: 1746 RVA: 0x000181AE File Offset: 0x000163AE
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060006D3 RID: 1747 RVA: 0x000181B8 File Offset: 0x000163B8
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060006D4 RID: 1748 RVA: 0x000181D0 File Offset: 0x000163D0
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060006D5 RID: 1749 RVA: 0x000181E8 File Offset: 0x000163E8
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060006D6 RID: 1750 RVA: 0x00018200 File Offset: 0x00016400
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060006D7 RID: 1751 RVA: 0x00018218 File Offset: 0x00016418
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060006D8 RID: 1752 RVA: 0x00018230 File Offset: 0x00016430
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060006D9 RID: 1753 RVA: 0x00018247 File Offset: 0x00016447
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060006DA RID: 1754 RVA: 0x0001824F File Offset: 0x0001644F
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060006DB RID: 1755 RVA: 0x00018257 File Offset: 0x00016457
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060006DC RID: 1756 RVA: 0x00018260 File Offset: 0x00016460
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060006DD RID: 1757 RVA: 0x00018278 File Offset: 0x00016478
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060006DE RID: 1758 RVA: 0x00018290 File Offset: 0x00016490
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060006DF RID: 1759 RVA: 0x000182A8 File Offset: 0x000164A8
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060006E0 RID: 1760 RVA: 0x000182BF File Offset: 0x000164BF
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060006E1 RID: 1761 RVA: 0x000182CC File Offset: 0x000164CC
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060006E2 RID: 1762 RVA: 0x000182E4 File Offset: 0x000164E4
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060006E3 RID: 1763 RVA: 0x000182FC File Offset: 0x000164FC
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060006E4 RID: 1764 RVA: 0x00018314 File Offset: 0x00016514
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060006E5 RID: 1765 RVA: 0x0001832C File Offset: 0x0001652C
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060006E6 RID: 1766 RVA: 0x00018344 File Offset: 0x00016544
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060006E7 RID: 1767 RVA: 0x00018350 File Offset: 0x00016550
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060006E8 RID: 1768 RVA: 0x00018367 File Offset: 0x00016567
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060006E9 RID: 1769 RVA: 0x00018370 File Offset: 0x00016570
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060006EA RID: 1770 RVA: 0x0001837C File Offset: 0x0001657C
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060006EB RID: 1771 RVA: 0x00018393 File Offset: 0x00016593
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060006EC RID: 1772 RVA: 0x0001839B File Offset: 0x0001659B
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060006ED RID: 1773 RVA: 0x000183A3 File Offset: 0x000165A3
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060006EE RID: 1774 RVA: 0x000183AC File Offset: 0x000165AC
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060006EF RID: 1775 RVA: 0x000183C3 File Offset: 0x000165C3
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x060006F0 RID: 1776 RVA: 0x000183CC File Offset: 0x000165CC
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060006F1 RID: 1777 RVA: 0x000183E3 File Offset: 0x000165E3
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x060006F2 RID: 1778 RVA: 0x000183EC File Offset: 0x000165EC
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060006F3 RID: 1779 RVA: 0x00018404 File Offset: 0x00016604
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060006F4 RID: 1780 RVA: 0x0001841C File Offset: 0x0001661C
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000043 RID: 67
		public struct Columns
		{
			// Token: 0x040001C3 RID: 451
			public static string IdChitiet = "id_chitiet";

			// Token: 0x040001C4 RID: 452
			public static string IdNhom = "id_nhom";

			// Token: 0x040001C5 RID: 453
			public static string IdLoaithuoc = "id_loaithuoc";

			// Token: 0x040001C6 RID: 454
			public static string IdThuoc = "id_thuoc";

			// Token: 0x040001C7 RID: 455
			public static string SoLuong = "so_luong";

			// Token: 0x040001C8 RID: 456
			public static string SttHienthi = "stt_hienthi";

			// Token: 0x040001C9 RID: 457
			public static string DonviTinh = "donvi_tinh";

			// Token: 0x040001CA RID: 458
			public static string SolanDung = "solan_dung";

			// Token: 0x040001CB RID: 459
			public static string SoluongDung = "soluong_dung";

			// Token: 0x040001CC RID: 460
			public static string CachDung = "cach_dung";

			// Token: 0x040001CD RID: 461
			public static string ChidanThem = "chidan_them";

			// Token: 0x040001CE RID: 462
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x040001CF RID: 463
			public static string NgayTao = "ngay_tao";
		}
	}
}
