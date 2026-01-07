using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200010F RID: 271
	[Serializable]
	public class NoitruQheDoituongBuonggiuong : ActiveRecord<NoitruQheDoituongBuonggiuong>, IActiveRecord, IRecordBase
	{
		// Token: 0x06002389 RID: 9097 RVA: 0x00087254 File Offset: 0x00085454
		public NoitruQheDoituongBuonggiuong()
		{
			NoitruQheDoituongBuonggiuong.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x0600238A RID: 9098 RVA: 0x00087273 File Offset: 0x00085473
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x0600238B RID: 9099 RVA: 0x00087280 File Offset: 0x00085480
		public NoitruQheDoituongBuonggiuong(bool useDatabaseDefaults)
		{
			NoitruQheDoituongBuonggiuong.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x0600238C RID: 9100 RVA: 0x000872B2 File Offset: 0x000854B2
		public NoitruQheDoituongBuonggiuong(object keyID)
		{
			NoitruQheDoituongBuonggiuong.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x0600238D RID: 9101 RVA: 0x000872D2 File Offset: 0x000854D2
		public NoitruQheDoituongBuonggiuong(string columnName, object columnValue)
		{
			NoitruQheDoituongBuonggiuong.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x0600238E RID: 9102 RVA: 0x000872F3 File Offset: 0x000854F3
		protected static void SetSQLProps()
		{
			NoitruQheDoituongBuonggiuong.GetTableSchema();
		}

		// Token: 0x0600238F RID: 9103 RVA: 0x000872FC File Offset: 0x000854FC
		public static Query CreateQuery()
		{
			return new Query(NoitruQheDoituongBuonggiuong.Schema);
		}

		// Token: 0x17000DA8 RID: 3496
		// (get) Token: 0x06002390 RID: 9104 RVA: 0x00087318 File Offset: 0x00085518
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

		// Token: 0x06002391 RID: 9105 RVA: 0x00087344 File Offset: 0x00085544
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

		// Token: 0x17000DA9 RID: 3497
		// (get) Token: 0x06002392 RID: 9106 RVA: 0x000878F0 File Offset: 0x00085AF0
		// (set) Token: 0x06002393 RID: 9107 RVA: 0x0008790D File Offset: 0x00085B0D
		[Bindable(true)]
		[XmlAttribute("Id")]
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

		// Token: 0x17000DAA RID: 3498
		// (get) Token: 0x06002394 RID: 9108 RVA: 0x00087924 File Offset: 0x00085B24
		// (set) Token: 0x06002395 RID: 9109 RVA: 0x00087941 File Offset: 0x00085B41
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

		// Token: 0x17000DAB RID: 3499
		// (get) Token: 0x06002396 RID: 9110 RVA: 0x00087958 File Offset: 0x00085B58
		// (set) Token: 0x06002397 RID: 9111 RVA: 0x00087975 File Offset: 0x00085B75
		[Bindable(true)]
		[XmlAttribute("IdGiuong")]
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

		// Token: 0x17000DAC RID: 3500
		// (get) Token: 0x06002398 RID: 9112 RVA: 0x0008798C File Offset: 0x00085B8C
		// (set) Token: 0x06002399 RID: 9113 RVA: 0x000879A9 File Offset: 0x00085BA9
		[XmlAttribute("DonGia")]
		[Bindable(true)]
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

		// Token: 0x17000DAD RID: 3501
		// (get) Token: 0x0600239A RID: 9114 RVA: 0x000879C0 File Offset: 0x00085BC0
		// (set) Token: 0x0600239B RID: 9115 RVA: 0x000879DD File Offset: 0x00085BDD
		[XmlAttribute("PhuthuDungtuyen")]
		[Bindable(true)]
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

		// Token: 0x17000DAE RID: 3502
		// (get) Token: 0x0600239C RID: 9116 RVA: 0x000879F4 File Offset: 0x00085BF4
		// (set) Token: 0x0600239D RID: 9117 RVA: 0x00087A11 File Offset: 0x00085C11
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

		// Token: 0x17000DAF RID: 3503
		// (get) Token: 0x0600239E RID: 9118 RVA: 0x00087A28 File Offset: 0x00085C28
		// (set) Token: 0x0600239F RID: 9119 RVA: 0x00087A45 File Offset: 0x00085C45
		[Bindable(true)]
		[XmlAttribute("MotaThem")]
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

		// Token: 0x17000DB0 RID: 3504
		// (get) Token: 0x060023A0 RID: 9120 RVA: 0x00087A58 File Offset: 0x00085C58
		// (set) Token: 0x060023A1 RID: 9121 RVA: 0x00087A75 File Offset: 0x00085C75
		[Bindable(true)]
		[XmlAttribute("MaDoituongKcb")]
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

		// Token: 0x17000DB1 RID: 3505
		// (get) Token: 0x060023A2 RID: 9122 RVA: 0x00087A88 File Offset: 0x00085C88
		// (set) Token: 0x060023A3 RID: 9123 RVA: 0x00087AA5 File Offset: 0x00085CA5
		[XmlAttribute("IdLoaidoituongKcb")]
		[Bindable(true)]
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

		// Token: 0x17000DB2 RID: 3506
		// (get) Token: 0x060023A4 RID: 9124 RVA: 0x00087ABC File Offset: 0x00085CBC
		// (set) Token: 0x060023A5 RID: 9125 RVA: 0x00087AD9 File Offset: 0x00085CD9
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

		// Token: 0x17000DB3 RID: 3507
		// (get) Token: 0x060023A6 RID: 9126 RVA: 0x00087AF0 File Offset: 0x00085CF0
		// (set) Token: 0x060023A7 RID: 9127 RVA: 0x00087B0D File Offset: 0x00085D0D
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

		// Token: 0x060023A8 RID: 9128 RVA: 0x00087B20 File Offset: 0x00085D20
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

		// Token: 0x060023A9 RID: 9129 RVA: 0x00087BCC File Offset: 0x00085DCC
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

		// Token: 0x17000DB4 RID: 3508
		// (get) Token: 0x060023AA RID: 9130 RVA: 0x00087C88 File Offset: 0x00085E88
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return NoitruQheDoituongBuonggiuong.Schema.Columns[0];
			}
		}

		// Token: 0x17000DB5 RID: 3509
		// (get) Token: 0x060023AB RID: 9131 RVA: 0x00087CAC File Offset: 0x00085EAC
		public static TableSchema.TableColumn IdBuongColumn
		{
			get
			{
				return NoitruQheDoituongBuonggiuong.Schema.Columns[1];
			}
		}

		// Token: 0x17000DB6 RID: 3510
		// (get) Token: 0x060023AC RID: 9132 RVA: 0x00087CD0 File Offset: 0x00085ED0
		public static TableSchema.TableColumn IdGiuongColumn
		{
			get
			{
				return NoitruQheDoituongBuonggiuong.Schema.Columns[2];
			}
		}

		// Token: 0x17000DB7 RID: 3511
		// (get) Token: 0x060023AD RID: 9133 RVA: 0x00087CF4 File Offset: 0x00085EF4
		public static TableSchema.TableColumn DonGiaColumn
		{
			get
			{
				return NoitruQheDoituongBuonggiuong.Schema.Columns[3];
			}
		}

		// Token: 0x17000DB8 RID: 3512
		// (get) Token: 0x060023AE RID: 9134 RVA: 0x00087D18 File Offset: 0x00085F18
		public static TableSchema.TableColumn PhuthuDungtuyenColumn
		{
			get
			{
				return NoitruQheDoituongBuonggiuong.Schema.Columns[4];
			}
		}

		// Token: 0x17000DB9 RID: 3513
		// (get) Token: 0x060023AF RID: 9135 RVA: 0x00087D3C File Offset: 0x00085F3C
		public static TableSchema.TableColumn PhuthuTraituyenColumn
		{
			get
			{
				return NoitruQheDoituongBuonggiuong.Schema.Columns[5];
			}
		}

		// Token: 0x17000DBA RID: 3514
		// (get) Token: 0x060023B0 RID: 9136 RVA: 0x00087D60 File Offset: 0x00085F60
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return NoitruQheDoituongBuonggiuong.Schema.Columns[6];
			}
		}

		// Token: 0x17000DBB RID: 3515
		// (get) Token: 0x060023B1 RID: 9137 RVA: 0x00087D84 File Offset: 0x00085F84
		public static TableSchema.TableColumn MaDoituongKcbColumn
		{
			get
			{
				return NoitruQheDoituongBuonggiuong.Schema.Columns[7];
			}
		}

		// Token: 0x17000DBC RID: 3516
		// (get) Token: 0x060023B2 RID: 9138 RVA: 0x00087DA8 File Offset: 0x00085FA8
		public static TableSchema.TableColumn IdLoaidoituongKcbColumn
		{
			get
			{
				return NoitruQheDoituongBuonggiuong.Schema.Columns[8];
			}
		}

		// Token: 0x17000DBD RID: 3517
		// (get) Token: 0x060023B3 RID: 9139 RVA: 0x00087DCC File Offset: 0x00085FCC
		public static TableSchema.TableColumn TuTucColumn
		{
			get
			{
				return NoitruQheDoituongBuonggiuong.Schema.Columns[9];
			}
		}

		// Token: 0x17000DBE RID: 3518
		// (get) Token: 0x060023B4 RID: 9140 RVA: 0x00087DF0 File Offset: 0x00085FF0
		public static TableSchema.TableColumn KieuThueColumn
		{
			get
			{
				return NoitruQheDoituongBuonggiuong.Schema.Columns[10];
			}
		}

		// Token: 0x060023B5 RID: 9141 RVA: 0x00087E14 File Offset: 0x00086014
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060023B6 RID: 9142 RVA: 0x00087E2C File Offset: 0x0008602C
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060023B7 RID: 9143 RVA: 0x00087E44 File Offset: 0x00086044
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060023B8 RID: 9144 RVA: 0x00087E4C File Offset: 0x0008604C
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060023B9 RID: 9145 RVA: 0x00087E55 File Offset: 0x00086055
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060023BA RID: 9146 RVA: 0x00087E5E File Offset: 0x0008605E
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060023BB RID: 9147 RVA: 0x00087E68 File Offset: 0x00086068
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060023BC RID: 9148 RVA: 0x00087E80 File Offset: 0x00086080
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060023BD RID: 9149 RVA: 0x00087E98 File Offset: 0x00086098
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060023BE RID: 9150 RVA: 0x00087EB0 File Offset: 0x000860B0
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060023BF RID: 9151 RVA: 0x00087EC8 File Offset: 0x000860C8
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060023C0 RID: 9152 RVA: 0x00087EE0 File Offset: 0x000860E0
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060023C1 RID: 9153 RVA: 0x00087EF7 File Offset: 0x000860F7
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060023C2 RID: 9154 RVA: 0x00087EFF File Offset: 0x000860FF
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060023C3 RID: 9155 RVA: 0x00087F07 File Offset: 0x00086107
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060023C4 RID: 9156 RVA: 0x00087F10 File Offset: 0x00086110
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060023C5 RID: 9157 RVA: 0x00087F28 File Offset: 0x00086128
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060023C6 RID: 9158 RVA: 0x00087F40 File Offset: 0x00086140
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060023C7 RID: 9159 RVA: 0x00087F58 File Offset: 0x00086158
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060023C8 RID: 9160 RVA: 0x00087F6F File Offset: 0x0008616F
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060023C9 RID: 9161 RVA: 0x00087F7C File Offset: 0x0008617C
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060023CA RID: 9162 RVA: 0x00087F94 File Offset: 0x00086194
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060023CB RID: 9163 RVA: 0x00087FAC File Offset: 0x000861AC
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060023CC RID: 9164 RVA: 0x00087FC4 File Offset: 0x000861C4
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060023CD RID: 9165 RVA: 0x00087FDC File Offset: 0x000861DC
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060023CE RID: 9166 RVA: 0x00087FF4 File Offset: 0x000861F4
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060023CF RID: 9167 RVA: 0x00088000 File Offset: 0x00086200
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060023D0 RID: 9168 RVA: 0x00088017 File Offset: 0x00086217
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060023D1 RID: 9169 RVA: 0x00088020 File Offset: 0x00086220
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060023D2 RID: 9170 RVA: 0x0008802C File Offset: 0x0008622C
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060023D3 RID: 9171 RVA: 0x00088043 File Offset: 0x00086243
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060023D4 RID: 9172 RVA: 0x0008804B File Offset: 0x0008624B
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060023D5 RID: 9173 RVA: 0x00088053 File Offset: 0x00086253
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060023D6 RID: 9174 RVA: 0x0008805C File Offset: 0x0008625C
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060023D7 RID: 9175 RVA: 0x00088073 File Offset: 0x00086273
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x060023D8 RID: 9176 RVA: 0x0008807C File Offset: 0x0008627C
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060023D9 RID: 9177 RVA: 0x00088093 File Offset: 0x00086293
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x060023DA RID: 9178 RVA: 0x0008809C File Offset: 0x0008629C
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060023DB RID: 9179 RVA: 0x000880B4 File Offset: 0x000862B4
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060023DC RID: 9180 RVA: 0x000880CC File Offset: 0x000862CC
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000110 RID: 272
		public struct Columns
		{
			// Token: 0x04000776 RID: 1910
			public static string Id = "id";

			// Token: 0x04000777 RID: 1911
			public static string IdBuong = "id_buong";

			// Token: 0x04000778 RID: 1912
			public static string IdGiuong = "id_giuong";

			// Token: 0x04000779 RID: 1913
			public static string DonGia = "don_gia";

			// Token: 0x0400077A RID: 1914
			public static string PhuthuDungtuyen = "phuthu_dungtuyen";

			// Token: 0x0400077B RID: 1915
			public static string PhuthuTraituyen = "phuthu_traituyen";

			// Token: 0x0400077C RID: 1916
			public static string MotaThem = "mota_them";

			// Token: 0x0400077D RID: 1917
			public static string MaDoituongKcb = "ma_doituong_kcb";

			// Token: 0x0400077E RID: 1918
			public static string IdLoaidoituongKcb = "id_loaidoituong_kcb";

			// Token: 0x0400077F RID: 1919
			public static string TuTuc = "tu_tuc";

			// Token: 0x04000780 RID: 1920
			public static string KieuThue = "kieu_thue";
		}
	}
}
