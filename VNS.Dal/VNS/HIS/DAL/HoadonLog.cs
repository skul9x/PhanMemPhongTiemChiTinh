using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200007B RID: 123
	[Serializable]
	public class HoadonLog : ActiveRecord<HoadonLog>, IActiveRecord, IRecordBase
	{
		// Token: 0x06000BBC RID: 3004 RVA: 0x00027374 File Offset: 0x00025574
		public HoadonLog()
		{
			HoadonLog.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06000BBD RID: 3005 RVA: 0x00027393 File Offset: 0x00025593
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06000BBE RID: 3006 RVA: 0x000273A0 File Offset: 0x000255A0
		public HoadonLog(bool useDatabaseDefaults)
		{
			HoadonLog.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06000BBF RID: 3007 RVA: 0x000273D2 File Offset: 0x000255D2
		public HoadonLog(object keyID)
		{
			HoadonLog.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06000BC0 RID: 3008 RVA: 0x000273F2 File Offset: 0x000255F2
		public HoadonLog(string columnName, object columnValue)
		{
			HoadonLog.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06000BC1 RID: 3009 RVA: 0x00027413 File Offset: 0x00025613
		protected static void SetSQLProps()
		{
			HoadonLog.GetTableSchema();
		}

		// Token: 0x06000BC2 RID: 3010 RVA: 0x0002741C File Offset: 0x0002561C
		public static Query CreateQuery()
		{
			return new Query(HoadonLog.Schema);
		}

		// Token: 0x17000394 RID: 916
		// (get) Token: 0x06000BC3 RID: 3011 RVA: 0x00027438 File Offset: 0x00025638
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<HoadonLog>.BaseSchema == null)
				{
					HoadonLog.SetSQLProps();
				}
				return RecordBase<HoadonLog>.BaseSchema;
			}
		}

		// Token: 0x06000BC4 RID: 3012 RVA: 0x00027464 File Offset: 0x00025664
		private static void GetTableSchema()
		{
			if (!RecordBase<HoadonLog>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("hoadon_logs", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_hdon_log";
				tableColumn.DataType = DbType.Int64;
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
				tableColumn2.ColumnName = "id_capphat";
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
				tableColumn3.ColumnName = "id_thanhtoan";
				tableColumn3.DataType = DbType.Int64;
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
				tableColumn4.ColumnName = "tong_tien";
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
				tableColumn5.ColumnName = "id_benhnhan";
				tableColumn5.DataType = DbType.Int64;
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
				tableColumn6.ColumnName = "ma_luotkham";
				tableColumn6.DataType = DbType.AnsiString;
				tableColumn6.MaxLength = 30;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = false;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "mau_hoadon";
				tableColumn7.DataType = DbType.String;
				tableColumn7.MaxLength = 15;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = false;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "ki_hieu";
				tableColumn8.DataType = DbType.String;
				tableColumn8.MaxLength = 10;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = false;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "ma_quyen";
				tableColumn9.DataType = DbType.String;
				tableColumn9.MaxLength = 15;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = false;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "serie";
				tableColumn10.DataType = DbType.String;
				tableColumn10.MaxLength = 10;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = false;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "ma_nhanvien";
				tableColumn11.DataType = DbType.String;
				tableColumn11.MaxLength = 30;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = false;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "ma_lydo";
				tableColumn12.DataType = DbType.String;
				tableColumn12.MaxLength = 30;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = true;
				tableColumn12.IsPrimaryKey = false;
				tableColumn12.IsForeignKey = false;
				tableColumn12.IsReadOnly = false;
				tableColumn12.DefaultSetting = "";
				tableColumn12.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn12);
				TableSchema.TableColumn tableColumn13 = new TableSchema.TableColumn(table);
				tableColumn13.ColumnName = "ngay_in";
				tableColumn13.DataType = DbType.DateTime;
				tableColumn13.MaxLength = 0;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = false;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				tableColumn13.DefaultSetting = "";
				tableColumn13.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "trang_thai";
				tableColumn14.DataType = DbType.Int16;
				tableColumn14.MaxLength = 0;
				tableColumn14.AutoIncrement = false;
				tableColumn14.IsNullable = false;
				tableColumn14.IsPrimaryKey = false;
				tableColumn14.IsForeignKey = false;
				tableColumn14.IsReadOnly = false;
				tableColumn14.DefaultSetting = "";
				tableColumn14.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn14);
				RecordBase<HoadonLog>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("hoadon_logs", table);
			}
		}

		// Token: 0x17000395 RID: 917
		// (get) Token: 0x06000BC5 RID: 3013 RVA: 0x00027B88 File Offset: 0x00025D88
		// (set) Token: 0x06000BC6 RID: 3014 RVA: 0x00027BA5 File Offset: 0x00025DA5
		[XmlAttribute("IdHdonLog")]
		[Bindable(true)]
		public long IdHdonLog
		{
			get
			{
				return base.GetColumnValue<long>(HoadonLog.Columns.IdHdonLog);
			}
			set
			{
				base.SetColumnValue(HoadonLog.Columns.IdHdonLog, value);
			}
		}

		// Token: 0x17000396 RID: 918
		// (get) Token: 0x06000BC7 RID: 3015 RVA: 0x00027BBC File Offset: 0x00025DBC
		// (set) Token: 0x06000BC8 RID: 3016 RVA: 0x00027BD9 File Offset: 0x00025DD9
		[XmlAttribute("IdCapphat")]
		[Bindable(true)]
		public int IdCapphat
		{
			get
			{
				return base.GetColumnValue<int>(HoadonLog.Columns.IdCapphat);
			}
			set
			{
				base.SetColumnValue(HoadonLog.Columns.IdCapphat, value);
			}
		}

		// Token: 0x17000397 RID: 919
		// (get) Token: 0x06000BC9 RID: 3017 RVA: 0x00027BF0 File Offset: 0x00025DF0
		// (set) Token: 0x06000BCA RID: 3018 RVA: 0x00027C0D File Offset: 0x00025E0D
		[Bindable(true)]
		[XmlAttribute("IdThanhtoan")]
		public long IdThanhtoan
		{
			get
			{
				return base.GetColumnValue<long>(HoadonLog.Columns.IdThanhtoan);
			}
			set
			{
				base.SetColumnValue(HoadonLog.Columns.IdThanhtoan, value);
			}
		}

		// Token: 0x17000398 RID: 920
		// (get) Token: 0x06000BCB RID: 3019 RVA: 0x00027C24 File Offset: 0x00025E24
		// (set) Token: 0x06000BCC RID: 3020 RVA: 0x00027C41 File Offset: 0x00025E41
		[XmlAttribute("TongTien")]
		[Bindable(true)]
		public decimal TongTien
		{
			get
			{
				return base.GetColumnValue<decimal>(HoadonLog.Columns.TongTien);
			}
			set
			{
				base.SetColumnValue(HoadonLog.Columns.TongTien, value);
			}
		}

		// Token: 0x17000399 RID: 921
		// (get) Token: 0x06000BCD RID: 3021 RVA: 0x00027C58 File Offset: 0x00025E58
		// (set) Token: 0x06000BCE RID: 3022 RVA: 0x00027C75 File Offset: 0x00025E75
		[Bindable(true)]
		[XmlAttribute("IdBenhnhan")]
		public long IdBenhnhan
		{
			get
			{
				return base.GetColumnValue<long>(HoadonLog.Columns.IdBenhnhan);
			}
			set
			{
				base.SetColumnValue(HoadonLog.Columns.IdBenhnhan, value);
			}
		}

		// Token: 0x1700039A RID: 922
		// (get) Token: 0x06000BCF RID: 3023 RVA: 0x00027C8C File Offset: 0x00025E8C
		// (set) Token: 0x06000BD0 RID: 3024 RVA: 0x00027CA9 File Offset: 0x00025EA9
		[XmlAttribute("MaLuotkham")]
		[Bindable(true)]
		public string MaLuotkham
		{
			get
			{
				return base.GetColumnValue<string>(HoadonLog.Columns.MaLuotkham);
			}
			set
			{
				base.SetColumnValue(HoadonLog.Columns.MaLuotkham, value);
			}
		}

		// Token: 0x1700039B RID: 923
		// (get) Token: 0x06000BD1 RID: 3025 RVA: 0x00027CBC File Offset: 0x00025EBC
		// (set) Token: 0x06000BD2 RID: 3026 RVA: 0x00027CD9 File Offset: 0x00025ED9
		[XmlAttribute("MauHoadon")]
		[Bindable(true)]
		public string MauHoadon
		{
			get
			{
				return base.GetColumnValue<string>(HoadonLog.Columns.MauHoadon);
			}
			set
			{
				base.SetColumnValue(HoadonLog.Columns.MauHoadon, value);
			}
		}

		// Token: 0x1700039C RID: 924
		// (get) Token: 0x06000BD3 RID: 3027 RVA: 0x00027CEC File Offset: 0x00025EEC
		// (set) Token: 0x06000BD4 RID: 3028 RVA: 0x00027D09 File Offset: 0x00025F09
		[XmlAttribute("KiHieu")]
		[Bindable(true)]
		public string KiHieu
		{
			get
			{
				return base.GetColumnValue<string>(HoadonLog.Columns.KiHieu);
			}
			set
			{
				base.SetColumnValue(HoadonLog.Columns.KiHieu, value);
			}
		}

		// Token: 0x1700039D RID: 925
		// (get) Token: 0x06000BD5 RID: 3029 RVA: 0x00027D1C File Offset: 0x00025F1C
		// (set) Token: 0x06000BD6 RID: 3030 RVA: 0x00027D39 File Offset: 0x00025F39
		[Bindable(true)]
		[XmlAttribute("MaQuyen")]
		public string MaQuyen
		{
			get
			{
				return base.GetColumnValue<string>(HoadonLog.Columns.MaQuyen);
			}
			set
			{
				base.SetColumnValue(HoadonLog.Columns.MaQuyen, value);
			}
		}

		// Token: 0x1700039E RID: 926
		// (get) Token: 0x06000BD7 RID: 3031 RVA: 0x00027D4C File Offset: 0x00025F4C
		// (set) Token: 0x06000BD8 RID: 3032 RVA: 0x00027D69 File Offset: 0x00025F69
		[Bindable(true)]
		[XmlAttribute("Serie")]
		public string Serie
		{
			get
			{
				return base.GetColumnValue<string>(HoadonLog.Columns.Serie);
			}
			set
			{
				base.SetColumnValue(HoadonLog.Columns.Serie, value);
			}
		}

		// Token: 0x1700039F RID: 927
		// (get) Token: 0x06000BD9 RID: 3033 RVA: 0x00027D7C File Offset: 0x00025F7C
		// (set) Token: 0x06000BDA RID: 3034 RVA: 0x00027D99 File Offset: 0x00025F99
		[XmlAttribute("MaNhanvien")]
		[Bindable(true)]
		public string MaNhanvien
		{
			get
			{
				return base.GetColumnValue<string>(HoadonLog.Columns.MaNhanvien);
			}
			set
			{
				base.SetColumnValue(HoadonLog.Columns.MaNhanvien, value);
			}
		}

		// Token: 0x170003A0 RID: 928
		// (get) Token: 0x06000BDB RID: 3035 RVA: 0x00027DAC File Offset: 0x00025FAC
		// (set) Token: 0x06000BDC RID: 3036 RVA: 0x00027DC9 File Offset: 0x00025FC9
		[Bindable(true)]
		[XmlAttribute("MaLydo")]
		public string MaLydo
		{
			get
			{
				return base.GetColumnValue<string>(HoadonLog.Columns.MaLydo);
			}
			set
			{
				base.SetColumnValue(HoadonLog.Columns.MaLydo, value);
			}
		}

		// Token: 0x170003A1 RID: 929
		// (get) Token: 0x06000BDD RID: 3037 RVA: 0x00027DDC File Offset: 0x00025FDC
		// (set) Token: 0x06000BDE RID: 3038 RVA: 0x00027DF9 File Offset: 0x00025FF9
		[Bindable(true)]
		[XmlAttribute("NgayIn")]
		public DateTime NgayIn
		{
			get
			{
				return base.GetColumnValue<DateTime>(HoadonLog.Columns.NgayIn);
			}
			set
			{
				base.SetColumnValue(HoadonLog.Columns.NgayIn, value);
			}
		}

		// Token: 0x170003A2 RID: 930
		// (get) Token: 0x06000BDF RID: 3039 RVA: 0x00027E10 File Offset: 0x00026010
		// (set) Token: 0x06000BE0 RID: 3040 RVA: 0x00027E2D File Offset: 0x0002602D
		[Bindable(true)]
		[XmlAttribute("TrangThai")]
		public short TrangThai
		{
			get
			{
				return base.GetColumnValue<short>(HoadonLog.Columns.TrangThai);
			}
			set
			{
				base.SetColumnValue(HoadonLog.Columns.TrangThai, value);
			}
		}

		// Token: 0x06000BE1 RID: 3041 RVA: 0x00027E44 File Offset: 0x00026044
		public static void Insert(int varIdCapphat, long varIdThanhtoan, decimal varTongTien, long varIdBenhnhan, string varMaLuotkham, string varMauHoadon, string varKiHieu, string varMaQuyen, string varSerie, string varMaNhanvien, string varMaLydo, DateTime varNgayIn, short varTrangThai)
		{
			HoadonLog hoadonLog = new HoadonLog();
			hoadonLog.IdCapphat = varIdCapphat;
			hoadonLog.IdThanhtoan = varIdThanhtoan;
			hoadonLog.TongTien = varTongTien;
			hoadonLog.IdBenhnhan = varIdBenhnhan;
			hoadonLog.MaLuotkham = varMaLuotkham;
			hoadonLog.MauHoadon = varMauHoadon;
			hoadonLog.KiHieu = varKiHieu;
			hoadonLog.MaQuyen = varMaQuyen;
			hoadonLog.Serie = varSerie;
			hoadonLog.MaNhanvien = varMaNhanvien;
			hoadonLog.MaLydo = varMaLydo;
			hoadonLog.NgayIn = varNgayIn;
			hoadonLog.TrangThai = varTrangThai;
			if (HttpContext.Current != null)
			{
				hoadonLog.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				hoadonLog.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06000BE2 RID: 3042 RVA: 0x00027F08 File Offset: 0x00026108
		public static void Update(long varIdHdonLog, int varIdCapphat, long varIdThanhtoan, decimal varTongTien, long varIdBenhnhan, string varMaLuotkham, string varMauHoadon, string varKiHieu, string varMaQuyen, string varSerie, string varMaNhanvien, string varMaLydo, DateTime varNgayIn, short varTrangThai)
		{
			HoadonLog hoadonLog = new HoadonLog();
			hoadonLog.IdHdonLog = varIdHdonLog;
			hoadonLog.IdCapphat = varIdCapphat;
			hoadonLog.IdThanhtoan = varIdThanhtoan;
			hoadonLog.TongTien = varTongTien;
			hoadonLog.IdBenhnhan = varIdBenhnhan;
			hoadonLog.MaLuotkham = varMaLuotkham;
			hoadonLog.MauHoadon = varMauHoadon;
			hoadonLog.KiHieu = varKiHieu;
			hoadonLog.MaQuyen = varMaQuyen;
			hoadonLog.Serie = varSerie;
			hoadonLog.MaNhanvien = varMaNhanvien;
			hoadonLog.MaLydo = varMaLydo;
			hoadonLog.NgayIn = varNgayIn;
			hoadonLog.TrangThai = varTrangThai;
			hoadonLog.IsNew = false;
			if (HttpContext.Current != null)
			{
				hoadonLog.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				hoadonLog.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x170003A3 RID: 931
		// (get) Token: 0x06000BE3 RID: 3043 RVA: 0x00027FE0 File Offset: 0x000261E0
		public static TableSchema.TableColumn IdHdonLogColumn
		{
			get
			{
				return HoadonLog.Schema.Columns[0];
			}
		}

		// Token: 0x170003A4 RID: 932
		// (get) Token: 0x06000BE4 RID: 3044 RVA: 0x00028004 File Offset: 0x00026204
		public static TableSchema.TableColumn IdCapphatColumn
		{
			get
			{
				return HoadonLog.Schema.Columns[1];
			}
		}

		// Token: 0x170003A5 RID: 933
		// (get) Token: 0x06000BE5 RID: 3045 RVA: 0x00028028 File Offset: 0x00026228
		public static TableSchema.TableColumn IdThanhtoanColumn
		{
			get
			{
				return HoadonLog.Schema.Columns[2];
			}
		}

		// Token: 0x170003A6 RID: 934
		// (get) Token: 0x06000BE6 RID: 3046 RVA: 0x0002804C File Offset: 0x0002624C
		public static TableSchema.TableColumn TongTienColumn
		{
			get
			{
				return HoadonLog.Schema.Columns[3];
			}
		}

		// Token: 0x170003A7 RID: 935
		// (get) Token: 0x06000BE7 RID: 3047 RVA: 0x00028070 File Offset: 0x00026270
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return HoadonLog.Schema.Columns[4];
			}
		}

		// Token: 0x170003A8 RID: 936
		// (get) Token: 0x06000BE8 RID: 3048 RVA: 0x00028094 File Offset: 0x00026294
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return HoadonLog.Schema.Columns[5];
			}
		}

		// Token: 0x170003A9 RID: 937
		// (get) Token: 0x06000BE9 RID: 3049 RVA: 0x000280B8 File Offset: 0x000262B8
		public static TableSchema.TableColumn MauHoadonColumn
		{
			get
			{
				return HoadonLog.Schema.Columns[6];
			}
		}

		// Token: 0x170003AA RID: 938
		// (get) Token: 0x06000BEA RID: 3050 RVA: 0x000280DC File Offset: 0x000262DC
		public static TableSchema.TableColumn KiHieuColumn
		{
			get
			{
				return HoadonLog.Schema.Columns[7];
			}
		}

		// Token: 0x170003AB RID: 939
		// (get) Token: 0x06000BEB RID: 3051 RVA: 0x00028100 File Offset: 0x00026300
		public static TableSchema.TableColumn MaQuyenColumn
		{
			get
			{
				return HoadonLog.Schema.Columns[8];
			}
		}

		// Token: 0x170003AC RID: 940
		// (get) Token: 0x06000BEC RID: 3052 RVA: 0x00028124 File Offset: 0x00026324
		public static TableSchema.TableColumn SerieColumn
		{
			get
			{
				return HoadonLog.Schema.Columns[9];
			}
		}

		// Token: 0x170003AD RID: 941
		// (get) Token: 0x06000BED RID: 3053 RVA: 0x00028148 File Offset: 0x00026348
		public static TableSchema.TableColumn MaNhanvienColumn
		{
			get
			{
				return HoadonLog.Schema.Columns[10];
			}
		}

		// Token: 0x170003AE RID: 942
		// (get) Token: 0x06000BEE RID: 3054 RVA: 0x0002816C File Offset: 0x0002636C
		public static TableSchema.TableColumn MaLydoColumn
		{
			get
			{
				return HoadonLog.Schema.Columns[11];
			}
		}

		// Token: 0x170003AF RID: 943
		// (get) Token: 0x06000BEF RID: 3055 RVA: 0x00028190 File Offset: 0x00026390
		public static TableSchema.TableColumn NgayInColumn
		{
			get
			{
				return HoadonLog.Schema.Columns[12];
			}
		}

		// Token: 0x170003B0 RID: 944
		// (get) Token: 0x06000BF0 RID: 3056 RVA: 0x000281B4 File Offset: 0x000263B4
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return HoadonLog.Schema.Columns[13];
			}
		}

		// Token: 0x06000BF1 RID: 3057 RVA: 0x000281D8 File Offset: 0x000263D8
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06000BF2 RID: 3058 RVA: 0x000281F0 File Offset: 0x000263F0
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06000BF3 RID: 3059 RVA: 0x00028208 File Offset: 0x00026408
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06000BF4 RID: 3060 RVA: 0x00028210 File Offset: 0x00026410
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000BF5 RID: 3061 RVA: 0x00028219 File Offset: 0x00026419
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000BF6 RID: 3062 RVA: 0x00028222 File Offset: 0x00026422
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000BF7 RID: 3063 RVA: 0x0002822C File Offset: 0x0002642C
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06000BF8 RID: 3064 RVA: 0x00028244 File Offset: 0x00026444
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06000BF9 RID: 3065 RVA: 0x0002825C File Offset: 0x0002645C
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06000BFA RID: 3066 RVA: 0x00028274 File Offset: 0x00026474
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06000BFB RID: 3067 RVA: 0x0002828C File Offset: 0x0002648C
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06000BFC RID: 3068 RVA: 0x000282A4 File Offset: 0x000264A4
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06000BFD RID: 3069 RVA: 0x000282BB File Offset: 0x000264BB
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06000BFE RID: 3070 RVA: 0x000282C3 File Offset: 0x000264C3
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06000BFF RID: 3071 RVA: 0x000282CB File Offset: 0x000264CB
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06000C00 RID: 3072 RVA: 0x000282D4 File Offset: 0x000264D4
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06000C01 RID: 3073 RVA: 0x000282EC File Offset: 0x000264EC
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06000C02 RID: 3074 RVA: 0x00028304 File Offset: 0x00026504
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06000C03 RID: 3075 RVA: 0x0002831C File Offset: 0x0002651C
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06000C04 RID: 3076 RVA: 0x00028333 File Offset: 0x00026533
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06000C05 RID: 3077 RVA: 0x00028340 File Offset: 0x00026540
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06000C06 RID: 3078 RVA: 0x00028358 File Offset: 0x00026558
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06000C07 RID: 3079 RVA: 0x00028370 File Offset: 0x00026570
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06000C08 RID: 3080 RVA: 0x00028388 File Offset: 0x00026588
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06000C09 RID: 3081 RVA: 0x000283A0 File Offset: 0x000265A0
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06000C0A RID: 3082 RVA: 0x000283B8 File Offset: 0x000265B8
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06000C0B RID: 3083 RVA: 0x000283C4 File Offset: 0x000265C4
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06000C0C RID: 3084 RVA: 0x000283DB File Offset: 0x000265DB
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06000C0D RID: 3085 RVA: 0x000283E4 File Offset: 0x000265E4
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06000C0E RID: 3086 RVA: 0x000283F0 File Offset: 0x000265F0
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06000C0F RID: 3087 RVA: 0x00028407 File Offset: 0x00026607
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06000C10 RID: 3088 RVA: 0x0002840F File Offset: 0x0002660F
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06000C11 RID: 3089 RVA: 0x00028417 File Offset: 0x00026617
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06000C12 RID: 3090 RVA: 0x00028420 File Offset: 0x00026620
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06000C13 RID: 3091 RVA: 0x00028437 File Offset: 0x00026637
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06000C14 RID: 3092 RVA: 0x00028440 File Offset: 0x00026640
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06000C15 RID: 3093 RVA: 0x00028457 File Offset: 0x00026657
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06000C16 RID: 3094 RVA: 0x00028460 File Offset: 0x00026660
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06000C17 RID: 3095 RVA: 0x00028478 File Offset: 0x00026678
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06000C18 RID: 3096 RVA: 0x00028490 File Offset: 0x00026690
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x0200007C RID: 124
		public struct Columns
		{
			// Token: 0x04000247 RID: 583
			public static string IdHdonLog = "id_hdon_log";

			// Token: 0x04000248 RID: 584
			public static string IdCapphat = "id_capphat";

			// Token: 0x04000249 RID: 585
			public static string IdThanhtoan = "id_thanhtoan";

			// Token: 0x0400024A RID: 586
			public static string TongTien = "tong_tien";

			// Token: 0x0400024B RID: 587
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x0400024C RID: 588
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x0400024D RID: 589
			public static string MauHoadon = "mau_hoadon";

			// Token: 0x0400024E RID: 590
			public static string KiHieu = "ki_hieu";

			// Token: 0x0400024F RID: 591
			public static string MaQuyen = "ma_quyen";

			// Token: 0x04000250 RID: 592
			public static string Serie = "serie";

			// Token: 0x04000251 RID: 593
			public static string MaNhanvien = "ma_nhanvien";

			// Token: 0x04000252 RID: 594
			public static string MaLydo = "ma_lydo";

			// Token: 0x04000253 RID: 595
			public static string NgayIn = "ngay_in";

			// Token: 0x04000254 RID: 596
			public static string TrangThai = "trang_thai";
		}
	}
}
