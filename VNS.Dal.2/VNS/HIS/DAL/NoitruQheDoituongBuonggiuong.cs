using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000197 RID: 407
	[Serializable]
	public class NoitruQheDoituongBuonggiuong : ActiveRecord<NoitruQheDoituongBuonggiuong>, IActiveRecord, IRecordBase
	{
		// Token: 0x06003717 RID: 14103 RVA: 0x000D2110 File Offset: 0x000D0310
		public NoitruQheDoituongBuonggiuong()
		{
			NoitruQheDoituongBuonggiuong.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06003718 RID: 14104 RVA: 0x000D212F File Offset: 0x000D032F
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06003719 RID: 14105 RVA: 0x000D213C File Offset: 0x000D033C
		public NoitruQheDoituongBuonggiuong(bool useDatabaseDefaults)
		{
			NoitruQheDoituongBuonggiuong.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x0600371A RID: 14106 RVA: 0x000D216E File Offset: 0x000D036E
		public NoitruQheDoituongBuonggiuong(object keyID)
		{
			NoitruQheDoituongBuonggiuong.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x0600371B RID: 14107 RVA: 0x000D218E File Offset: 0x000D038E
		public NoitruQheDoituongBuonggiuong(string columnName, object columnValue)
		{
			NoitruQheDoituongBuonggiuong.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x0600371C RID: 14108 RVA: 0x000D21AF File Offset: 0x000D03AF
		protected static void SetSQLProps()
		{
			NoitruQheDoituongBuonggiuong.GetTableSchema();
		}

		// Token: 0x0600371D RID: 14109 RVA: 0x000D21B8 File Offset: 0x000D03B8
		public static Query CreateQuery()
		{
			return new Query(NoitruQheDoituongBuonggiuong.Schema);
		}

		// Token: 0x17001570 RID: 5488
		// (get) Token: 0x0600371E RID: 14110 RVA: 0x000D21D4 File Offset: 0x000D03D4
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<NoitruQheDoituongBuonggiuong>.BaseSchema == null)
				{
					NoitruQheDoituongBuonggiuong.SetSQLProps();
				}
				return RecordBase<NoitruQheDoituongBuonggiuong>.BaseSchema;
			}
		}

		// Token: 0x0600371F RID: 14111 RVA: 0x000D2200 File Offset: 0x000D0400
		private static void GetTableSchema()
		{
			if (!RecordBase<NoitruQheDoituongBuonggiuong>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("noitru_qhe_doituong_buonggiuong", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id";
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
				tableColumn2.ColumnName = "id_buong";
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
				tableColumn3.ColumnName = "id_giuong";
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
				tableColumn5.ColumnName = "phuthu_dungtuyen";
				tableColumn5.DataType = DbType.Decimal;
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
				tableColumn6.ColumnName = "phuthu_traituyen";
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
				tableColumn8.ColumnName = "ma_doituong_kcb";
				tableColumn8.DataType = DbType.String;
				tableColumn8.MaxLength = 50;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = false;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "id_loaidoituong_kcb";
				tableColumn9.DataType = DbType.Int32;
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
				tableColumn10.ColumnName = "tu_tuc";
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
				tableColumn11.ColumnName = "kieu_thue";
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
				RecordBase<NoitruQheDoituongBuonggiuong>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("noitru_qhe_doituong_buonggiuong", table);
			}
		}

		// Token: 0x17001571 RID: 5489
		// (get) Token: 0x06003720 RID: 14112 RVA: 0x000D27AC File Offset: 0x000D09AC
		// (set) Token: 0x06003721 RID: 14113 RVA: 0x000D27C9 File Offset: 0x000D09C9
		[XmlAttribute("Id")]
		[Bindable(true)]
		public int Id
		{
			get
			{
				return base.GetColumnValue<int>(NoitruQheDoituongBuonggiuong.Columns.Id);
			}
			set
			{
				base.SetColumnValue(NoitruQheDoituongBuonggiuong.Columns.Id, value);
			}
		}

		// Token: 0x17001572 RID: 5490
		// (get) Token: 0x06003722 RID: 14114 RVA: 0x000D27E0 File Offset: 0x000D09E0
		// (set) Token: 0x06003723 RID: 14115 RVA: 0x000D27FD File Offset: 0x000D09FD
		[XmlAttribute("IdBuong")]
		[Bindable(true)]
		public int IdBuong
		{
			get
			{
				return base.GetColumnValue<int>(NoitruQheDoituongBuonggiuong.Columns.IdBuong);
			}
			set
			{
				base.SetColumnValue(NoitruQheDoituongBuonggiuong.Columns.IdBuong, value);
			}
		}

		// Token: 0x17001573 RID: 5491
		// (get) Token: 0x06003724 RID: 14116 RVA: 0x000D2814 File Offset: 0x000D0A14
		// (set) Token: 0x06003725 RID: 14117 RVA: 0x000D2831 File Offset: 0x000D0A31
		[XmlAttribute("IdGiuong")]
		[Bindable(true)]
		public int IdGiuong
		{
			get
			{
				return base.GetColumnValue<int>(NoitruQheDoituongBuonggiuong.Columns.IdGiuong);
			}
			set
			{
				base.SetColumnValue(NoitruQheDoituongBuonggiuong.Columns.IdGiuong, value);
			}
		}

		// Token: 0x17001574 RID: 5492
		// (get) Token: 0x06003726 RID: 14118 RVA: 0x000D2848 File Offset: 0x000D0A48
		// (set) Token: 0x06003727 RID: 14119 RVA: 0x000D2865 File Offset: 0x000D0A65
		[Bindable(true)]
		[XmlAttribute("DonGia")]
		public decimal DonGia
		{
			get
			{
				return base.GetColumnValue<decimal>(NoitruQheDoituongBuonggiuong.Columns.DonGia);
			}
			set
			{
				base.SetColumnValue(NoitruQheDoituongBuonggiuong.Columns.DonGia, value);
			}
		}

		// Token: 0x17001575 RID: 5493
		// (get) Token: 0x06003728 RID: 14120 RVA: 0x000D287C File Offset: 0x000D0A7C
		// (set) Token: 0x06003729 RID: 14121 RVA: 0x000D2899 File Offset: 0x000D0A99
		[Bindable(true)]
		[XmlAttribute("PhuthuDungtuyen")]
		public decimal PhuthuDungtuyen
		{
			get
			{
				return base.GetColumnValue<decimal>(NoitruQheDoituongBuonggiuong.Columns.PhuthuDungtuyen);
			}
			set
			{
				base.SetColumnValue(NoitruQheDoituongBuonggiuong.Columns.PhuthuDungtuyen, value);
			}
		}

		// Token: 0x17001576 RID: 5494
		// (get) Token: 0x0600372A RID: 14122 RVA: 0x000D28B0 File Offset: 0x000D0AB0
		// (set) Token: 0x0600372B RID: 14123 RVA: 0x000D28CD File Offset: 0x000D0ACD
		[XmlAttribute("PhuthuTraituyen")]
		[Bindable(true)]
		public decimal? PhuthuTraituyen
		{
			get
			{
				return base.GetColumnValue<decimal?>(NoitruQheDoituongBuonggiuong.Columns.PhuthuTraituyen);
			}
			set
			{
				base.SetColumnValue(NoitruQheDoituongBuonggiuong.Columns.PhuthuTraituyen, value);
			}
		}

		// Token: 0x17001577 RID: 5495
		// (get) Token: 0x0600372C RID: 14124 RVA: 0x000D28E4 File Offset: 0x000D0AE4
		// (set) Token: 0x0600372D RID: 14125 RVA: 0x000D2901 File Offset: 0x000D0B01
		[XmlAttribute("MotaThem")]
		[Bindable(true)]
		public string MotaThem
		{
			get
			{
				return base.GetColumnValue<string>(NoitruQheDoituongBuonggiuong.Columns.MotaThem);
			}
			set
			{
				base.SetColumnValue(NoitruQheDoituongBuonggiuong.Columns.MotaThem, value);
			}
		}

		// Token: 0x17001578 RID: 5496
		// (get) Token: 0x0600372E RID: 14126 RVA: 0x000D2914 File Offset: 0x000D0B14
		// (set) Token: 0x0600372F RID: 14127 RVA: 0x000D2931 File Offset: 0x000D0B31
		[XmlAttribute("MaDoituongKcb")]
		[Bindable(true)]
		public string MaDoituongKcb
		{
			get
			{
				return base.GetColumnValue<string>(NoitruQheDoituongBuonggiuong.Columns.MaDoituongKcb);
			}
			set
			{
				base.SetColumnValue(NoitruQheDoituongBuonggiuong.Columns.MaDoituongKcb, value);
			}
		}

		// Token: 0x17001579 RID: 5497
		// (get) Token: 0x06003730 RID: 14128 RVA: 0x000D2944 File Offset: 0x000D0B44
		// (set) Token: 0x06003731 RID: 14129 RVA: 0x000D2961 File Offset: 0x000D0B61
		[Bindable(true)]
		[XmlAttribute("IdLoaidoituongKcb")]
		public int? IdLoaidoituongKcb
		{
			get
			{
				return base.GetColumnValue<int?>(NoitruQheDoituongBuonggiuong.Columns.IdLoaidoituongKcb);
			}
			set
			{
				base.SetColumnValue(NoitruQheDoituongBuonggiuong.Columns.IdLoaidoituongKcb, value);
			}
		}

		// Token: 0x1700157A RID: 5498
		// (get) Token: 0x06003732 RID: 14130 RVA: 0x000D2978 File Offset: 0x000D0B78
		// (set) Token: 0x06003733 RID: 14131 RVA: 0x000D2995 File Offset: 0x000D0B95
		[XmlAttribute("TuTuc")]
		[Bindable(true)]
		public int? TuTuc
		{
			get
			{
				return base.GetColumnValue<int?>(NoitruQheDoituongBuonggiuong.Columns.TuTuc);
			}
			set
			{
				base.SetColumnValue(NoitruQheDoituongBuonggiuong.Columns.TuTuc, value);
			}
		}

		// Token: 0x1700157B RID: 5499
		// (get) Token: 0x06003734 RID: 14132 RVA: 0x000D29AC File Offset: 0x000D0BAC
		// (set) Token: 0x06003735 RID: 14133 RVA: 0x000D29C9 File Offset: 0x000D0BC9
		[Bindable(true)]
		[XmlAttribute("KieuThue")]
		public string KieuThue
		{
			get
			{
				return base.GetColumnValue<string>(NoitruQheDoituongBuonggiuong.Columns.KieuThue);
			}
			set
			{
				base.SetColumnValue(NoitruQheDoituongBuonggiuong.Columns.KieuThue, value);
			}
		}

		// Token: 0x06003736 RID: 14134 RVA: 0x000D29DC File Offset: 0x000D0BDC
		public static void Insert(int varIdBuong, int varIdGiuong, decimal varDonGia, decimal varPhuthuDungtuyen, decimal? varPhuthuTraituyen, string varMotaThem, string varMaDoituongKcb, int? varIdLoaidoituongKcb, int? varTuTuc, string varKieuThue)
		{
			NoitruQheDoituongBuonggiuong noitruQheDoituongBuonggiuong = new NoitruQheDoituongBuonggiuong();
			noitruQheDoituongBuonggiuong.IdBuong = varIdBuong;
			noitruQheDoituongBuonggiuong.IdGiuong = varIdGiuong;
			noitruQheDoituongBuonggiuong.DonGia = varDonGia;
			noitruQheDoituongBuonggiuong.PhuthuDungtuyen = varPhuthuDungtuyen;
			noitruQheDoituongBuonggiuong.PhuthuTraituyen = varPhuthuTraituyen;
			noitruQheDoituongBuonggiuong.MotaThem = varMotaThem;
			noitruQheDoituongBuonggiuong.MaDoituongKcb = varMaDoituongKcb;
			noitruQheDoituongBuonggiuong.IdLoaidoituongKcb = varIdLoaidoituongKcb;
			noitruQheDoituongBuonggiuong.TuTuc = varTuTuc;
			noitruQheDoituongBuonggiuong.KieuThue = varKieuThue;
			if (HttpContext.Current != null)
			{
				noitruQheDoituongBuonggiuong.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				noitruQheDoituongBuonggiuong.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06003737 RID: 14135 RVA: 0x000D2A88 File Offset: 0x000D0C88
		public static void Update(int varId, int varIdBuong, int varIdGiuong, decimal varDonGia, decimal varPhuthuDungtuyen, decimal? varPhuthuTraituyen, string varMotaThem, string varMaDoituongKcb, int? varIdLoaidoituongKcb, int? varTuTuc, string varKieuThue)
		{
			NoitruQheDoituongBuonggiuong noitruQheDoituongBuonggiuong = new NoitruQheDoituongBuonggiuong();
			noitruQheDoituongBuonggiuong.Id = varId;
			noitruQheDoituongBuonggiuong.IdBuong = varIdBuong;
			noitruQheDoituongBuonggiuong.IdGiuong = varIdGiuong;
			noitruQheDoituongBuonggiuong.DonGia = varDonGia;
			noitruQheDoituongBuonggiuong.PhuthuDungtuyen = varPhuthuDungtuyen;
			noitruQheDoituongBuonggiuong.PhuthuTraituyen = varPhuthuTraituyen;
			noitruQheDoituongBuonggiuong.MotaThem = varMotaThem;
			noitruQheDoituongBuonggiuong.MaDoituongKcb = varMaDoituongKcb;
			noitruQheDoituongBuonggiuong.IdLoaidoituongKcb = varIdLoaidoituongKcb;
			noitruQheDoituongBuonggiuong.TuTuc = varTuTuc;
			noitruQheDoituongBuonggiuong.KieuThue = varKieuThue;
			noitruQheDoituongBuonggiuong.IsNew = false;
			if (HttpContext.Current != null)
			{
				noitruQheDoituongBuonggiuong.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				noitruQheDoituongBuonggiuong.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x1700157C RID: 5500
		// (get) Token: 0x06003738 RID: 14136 RVA: 0x000D2B44 File Offset: 0x000D0D44
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return NoitruQheDoituongBuonggiuong.Schema.Columns[0];
			}
		}

		// Token: 0x1700157D RID: 5501
		// (get) Token: 0x06003739 RID: 14137 RVA: 0x000D2B68 File Offset: 0x000D0D68
		public static TableSchema.TableColumn IdBuongColumn
		{
			get
			{
				return NoitruQheDoituongBuonggiuong.Schema.Columns[1];
			}
		}

		// Token: 0x1700157E RID: 5502
		// (get) Token: 0x0600373A RID: 14138 RVA: 0x000D2B8C File Offset: 0x000D0D8C
		public static TableSchema.TableColumn IdGiuongColumn
		{
			get
			{
				return NoitruQheDoituongBuonggiuong.Schema.Columns[2];
			}
		}

		// Token: 0x1700157F RID: 5503
		// (get) Token: 0x0600373B RID: 14139 RVA: 0x000D2BB0 File Offset: 0x000D0DB0
		public static TableSchema.TableColumn DonGiaColumn
		{
			get
			{
				return NoitruQheDoituongBuonggiuong.Schema.Columns[3];
			}
		}

		// Token: 0x17001580 RID: 5504
		// (get) Token: 0x0600373C RID: 14140 RVA: 0x000D2BD4 File Offset: 0x000D0DD4
		public static TableSchema.TableColumn PhuthuDungtuyenColumn
		{
			get
			{
				return NoitruQheDoituongBuonggiuong.Schema.Columns[4];
			}
		}

		// Token: 0x17001581 RID: 5505
		// (get) Token: 0x0600373D RID: 14141 RVA: 0x000D2BF8 File Offset: 0x000D0DF8
		public static TableSchema.TableColumn PhuthuTraituyenColumn
		{
			get
			{
				return NoitruQheDoituongBuonggiuong.Schema.Columns[5];
			}
		}

		// Token: 0x17001582 RID: 5506
		// (get) Token: 0x0600373E RID: 14142 RVA: 0x000D2C1C File Offset: 0x000D0E1C
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return NoitruQheDoituongBuonggiuong.Schema.Columns[6];
			}
		}

		// Token: 0x17001583 RID: 5507
		// (get) Token: 0x0600373F RID: 14143 RVA: 0x000D2C40 File Offset: 0x000D0E40
		public static TableSchema.TableColumn MaDoituongKcbColumn
		{
			get
			{
				return NoitruQheDoituongBuonggiuong.Schema.Columns[7];
			}
		}

		// Token: 0x17001584 RID: 5508
		// (get) Token: 0x06003740 RID: 14144 RVA: 0x000D2C64 File Offset: 0x000D0E64
		public static TableSchema.TableColumn IdLoaidoituongKcbColumn
		{
			get
			{
				return NoitruQheDoituongBuonggiuong.Schema.Columns[8];
			}
		}

		// Token: 0x17001585 RID: 5509
		// (get) Token: 0x06003741 RID: 14145 RVA: 0x000D2C88 File Offset: 0x000D0E88
		public static TableSchema.TableColumn TuTucColumn
		{
			get
			{
				return NoitruQheDoituongBuonggiuong.Schema.Columns[9];
			}
		}

		// Token: 0x17001586 RID: 5510
		// (get) Token: 0x06003742 RID: 14146 RVA: 0x000D2CAC File Offset: 0x000D0EAC
		public static TableSchema.TableColumn KieuThueColumn
		{
			get
			{
				return NoitruQheDoituongBuonggiuong.Schema.Columns[10];
			}
		}

		// Token: 0x06003743 RID: 14147 RVA: 0x000D2CD0 File Offset: 0x000D0ED0
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06003744 RID: 14148 RVA: 0x000D2CE8 File Offset: 0x000D0EE8
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06003745 RID: 14149 RVA: 0x000D2D00 File Offset: 0x000D0F00
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06003746 RID: 14150 RVA: 0x000D2D08 File Offset: 0x000D0F08
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003747 RID: 14151 RVA: 0x000D2D11 File Offset: 0x000D0F11
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003748 RID: 14152 RVA: 0x000D2D1A File Offset: 0x000D0F1A
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003749 RID: 14153 RVA: 0x000D2D24 File Offset: 0x000D0F24
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x0600374A RID: 14154 RVA: 0x000D2D3C File Offset: 0x000D0F3C
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x0600374B RID: 14155 RVA: 0x000D2D54 File Offset: 0x000D0F54
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x0600374C RID: 14156 RVA: 0x000D2D6C File Offset: 0x000D0F6C
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x0600374D RID: 14157 RVA: 0x000D2D84 File Offset: 0x000D0F84
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x0600374E RID: 14158 RVA: 0x000D2D9C File Offset: 0x000D0F9C
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x0600374F RID: 14159 RVA: 0x000D2DB3 File Offset: 0x000D0FB3
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06003750 RID: 14160 RVA: 0x000D2DBB File Offset: 0x000D0FBB
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06003751 RID: 14161 RVA: 0x000D2DC3 File Offset: 0x000D0FC3
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06003752 RID: 14162 RVA: 0x000D2DCC File Offset: 0x000D0FCC
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06003753 RID: 14163 RVA: 0x000D2DE4 File Offset: 0x000D0FE4
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06003754 RID: 14164 RVA: 0x000D2DFC File Offset: 0x000D0FFC
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06003755 RID: 14165 RVA: 0x000D2E14 File Offset: 0x000D1014
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06003756 RID: 14166 RVA: 0x000D2E2B File Offset: 0x000D102B
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06003757 RID: 14167 RVA: 0x000D2E38 File Offset: 0x000D1038
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06003758 RID: 14168 RVA: 0x000D2E50 File Offset: 0x000D1050
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06003759 RID: 14169 RVA: 0x000D2E68 File Offset: 0x000D1068
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x0600375A RID: 14170 RVA: 0x000D2E80 File Offset: 0x000D1080
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x0600375B RID: 14171 RVA: 0x000D2E98 File Offset: 0x000D1098
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x0600375C RID: 14172 RVA: 0x000D2EB0 File Offset: 0x000D10B0
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x0600375D RID: 14173 RVA: 0x000D2EBC File Offset: 0x000D10BC
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x0600375E RID: 14174 RVA: 0x000D2ED3 File Offset: 0x000D10D3
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x0600375F RID: 14175 RVA: 0x000D2EDC File Offset: 0x000D10DC
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06003760 RID: 14176 RVA: 0x000D2EE8 File Offset: 0x000D10E8
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06003761 RID: 14177 RVA: 0x000D2EFF File Offset: 0x000D10FF
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06003762 RID: 14178 RVA: 0x000D2F07 File Offset: 0x000D1107
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06003763 RID: 14179 RVA: 0x000D2F0F File Offset: 0x000D110F
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06003764 RID: 14180 RVA: 0x000D2F18 File Offset: 0x000D1118
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06003765 RID: 14181 RVA: 0x000D2F2F File Offset: 0x000D112F
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06003766 RID: 14182 RVA: 0x000D2F38 File Offset: 0x000D1138
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06003767 RID: 14183 RVA: 0x000D2F4F File Offset: 0x000D114F
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06003768 RID: 14184 RVA: 0x000D2F58 File Offset: 0x000D1158
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06003769 RID: 14185 RVA: 0x000D2F70 File Offset: 0x000D1170
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x0600376A RID: 14186 RVA: 0x000D2F88 File Offset: 0x000D1188
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000198 RID: 408
		public struct Columns
		{
			// Token: 0x04000B98 RID: 2968
			public static string Id = "id";

			// Token: 0x04000B99 RID: 2969
			public static string IdBuong = "id_buong";

			// Token: 0x04000B9A RID: 2970
			public static string IdGiuong = "id_giuong";

			// Token: 0x04000B9B RID: 2971
			public static string DonGia = "don_gia";

			// Token: 0x04000B9C RID: 2972
			public static string PhuthuDungtuyen = "phuthu_dungtuyen";

			// Token: 0x04000B9D RID: 2973
			public static string PhuthuTraituyen = "phuthu_traituyen";

			// Token: 0x04000B9E RID: 2974
			public static string MotaThem = "mota_them";

			// Token: 0x04000B9F RID: 2975
			public static string MaDoituongKcb = "ma_doituong_kcb";

			// Token: 0x04000BA0 RID: 2976
			public static string IdLoaidoituongKcb = "id_loaidoituong_kcb";

			// Token: 0x04000BA1 RID: 2977
			public static string TuTuc = "tu_tuc";

			// Token: 0x04000BA2 RID: 2978
			public static string KieuThue = "kieu_thue";
		}
	}
}
