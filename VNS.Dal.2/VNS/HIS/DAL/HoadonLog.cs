using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000093 RID: 147
	[Serializable]
	public class HoadonLog : ActiveRecord<HoadonLog>, IActiveRecord, IRecordBase
	{
		// Token: 0x06000E50 RID: 3664 RVA: 0x0002F50C File Offset: 0x0002D70C
		public HoadonLog()
		{
			HoadonLog.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06000E51 RID: 3665 RVA: 0x0002F52B File Offset: 0x0002D72B
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06000E52 RID: 3666 RVA: 0x0002F538 File Offset: 0x0002D738
		public HoadonLog(bool useDatabaseDefaults)
		{
			HoadonLog.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06000E53 RID: 3667 RVA: 0x0002F56A File Offset: 0x0002D76A
		public HoadonLog(object keyID)
		{
			HoadonLog.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06000E54 RID: 3668 RVA: 0x0002F58A File Offset: 0x0002D78A
		public HoadonLog(string columnName, object columnValue)
		{
			HoadonLog.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06000E55 RID: 3669 RVA: 0x0002F5AB File Offset: 0x0002D7AB
		protected static void SetSQLProps()
		{
			HoadonLog.GetTableSchema();
		}

		// Token: 0x06000E56 RID: 3670 RVA: 0x0002F5B4 File Offset: 0x0002D7B4
		public static Query CreateQuery()
		{
			return new Query(HoadonLog.Schema);
		}

		// Token: 0x1700046F RID: 1135
		// (get) Token: 0x06000E57 RID: 3671 RVA: 0x0002F5D0 File Offset: 0x0002D7D0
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

		// Token: 0x06000E58 RID: 3672 RVA: 0x0002F5FC File Offset: 0x0002D7FC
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
				TableSchema.TableColumn tableColumn15 = new TableSchema.TableColumn(table);
				tableColumn15.ColumnName = "lan_in";
				tableColumn15.DataType = DbType.Int32;
				tableColumn15.MaxLength = 0;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = true;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				tableColumn15.DefaultSetting = "((0))";
				tableColumn15.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn15);
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "in_gop";
				tableColumn16.DataType = DbType.Byte;
				tableColumn16.MaxLength = 0;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = true;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				tableColumn16.DefaultSetting = "((0))";
				tableColumn16.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "da_gui";
				tableColumn17.DataType = DbType.Byte;
				tableColumn17.MaxLength = 0;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = true;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				tableColumn17.DefaultSetting = "((0))";
				tableColumn17.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "qr_datacode";
				tableColumn18.DataType = DbType.String;
				tableColumn18.MaxLength = 1000;
				tableColumn18.AutoIncrement = false;
				tableColumn18.IsNullable = true;
				tableColumn18.IsPrimaryKey = false;
				tableColumn18.IsForeignKey = false;
				tableColumn18.IsReadOnly = false;
				tableColumn18.DefaultSetting = "";
				tableColumn18.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn18);
				RecordBase<HoadonLog>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("hoadon_logs", table);
			}
		}

		// Token: 0x17000470 RID: 1136
		// (get) Token: 0x06000E59 RID: 3673 RVA: 0x0002FF18 File Offset: 0x0002E118
		// (set) Token: 0x06000E5A RID: 3674 RVA: 0x0002FF35 File Offset: 0x0002E135
		[Bindable(true)]
		[XmlAttribute("IdHdonLog")]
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

		// Token: 0x17000471 RID: 1137
		// (get) Token: 0x06000E5B RID: 3675 RVA: 0x0002FF4C File Offset: 0x0002E14C
		// (set) Token: 0x06000E5C RID: 3676 RVA: 0x0002FF69 File Offset: 0x0002E169
		[Bindable(true)]
		[XmlAttribute("IdCapphat")]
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

		// Token: 0x17000472 RID: 1138
		// (get) Token: 0x06000E5D RID: 3677 RVA: 0x0002FF80 File Offset: 0x0002E180
		// (set) Token: 0x06000E5E RID: 3678 RVA: 0x0002FF9D File Offset: 0x0002E19D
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

		// Token: 0x17000473 RID: 1139
		// (get) Token: 0x06000E5F RID: 3679 RVA: 0x0002FFB4 File Offset: 0x0002E1B4
		// (set) Token: 0x06000E60 RID: 3680 RVA: 0x0002FFD1 File Offset: 0x0002E1D1
		[Bindable(true)]
		[XmlAttribute("TongTien")]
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

		// Token: 0x17000474 RID: 1140
		// (get) Token: 0x06000E61 RID: 3681 RVA: 0x0002FFE8 File Offset: 0x0002E1E8
		// (set) Token: 0x06000E62 RID: 3682 RVA: 0x00030005 File Offset: 0x0002E205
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

		// Token: 0x17000475 RID: 1141
		// (get) Token: 0x06000E63 RID: 3683 RVA: 0x0003001C File Offset: 0x0002E21C
		// (set) Token: 0x06000E64 RID: 3684 RVA: 0x00030039 File Offset: 0x0002E239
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

		// Token: 0x17000476 RID: 1142
		// (get) Token: 0x06000E65 RID: 3685 RVA: 0x0003004C File Offset: 0x0002E24C
		// (set) Token: 0x06000E66 RID: 3686 RVA: 0x00030069 File Offset: 0x0002E269
		[Bindable(true)]
		[XmlAttribute("MauHoadon")]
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

		// Token: 0x17000477 RID: 1143
		// (get) Token: 0x06000E67 RID: 3687 RVA: 0x0003007C File Offset: 0x0002E27C
		// (set) Token: 0x06000E68 RID: 3688 RVA: 0x00030099 File Offset: 0x0002E299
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

		// Token: 0x17000478 RID: 1144
		// (get) Token: 0x06000E69 RID: 3689 RVA: 0x000300AC File Offset: 0x0002E2AC
		// (set) Token: 0x06000E6A RID: 3690 RVA: 0x000300C9 File Offset: 0x0002E2C9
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

		// Token: 0x17000479 RID: 1145
		// (get) Token: 0x06000E6B RID: 3691 RVA: 0x000300DC File Offset: 0x0002E2DC
		// (set) Token: 0x06000E6C RID: 3692 RVA: 0x000300F9 File Offset: 0x0002E2F9
		[XmlAttribute("Serie")]
		[Bindable(true)]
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

		// Token: 0x1700047A RID: 1146
		// (get) Token: 0x06000E6D RID: 3693 RVA: 0x0003010C File Offset: 0x0002E30C
		// (set) Token: 0x06000E6E RID: 3694 RVA: 0x00030129 File Offset: 0x0002E329
		[Bindable(true)]
		[XmlAttribute("MaNhanvien")]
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

		// Token: 0x1700047B RID: 1147
		// (get) Token: 0x06000E6F RID: 3695 RVA: 0x0003013C File Offset: 0x0002E33C
		// (set) Token: 0x06000E70 RID: 3696 RVA: 0x00030159 File Offset: 0x0002E359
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

		// Token: 0x1700047C RID: 1148
		// (get) Token: 0x06000E71 RID: 3697 RVA: 0x0003016C File Offset: 0x0002E36C
		// (set) Token: 0x06000E72 RID: 3698 RVA: 0x00030189 File Offset: 0x0002E389
		[XmlAttribute("NgayIn")]
		[Bindable(true)]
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

		// Token: 0x1700047D RID: 1149
		// (get) Token: 0x06000E73 RID: 3699 RVA: 0x000301A0 File Offset: 0x0002E3A0
		// (set) Token: 0x06000E74 RID: 3700 RVA: 0x000301BD File Offset: 0x0002E3BD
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

		// Token: 0x1700047E RID: 1150
		// (get) Token: 0x06000E75 RID: 3701 RVA: 0x000301D4 File Offset: 0x0002E3D4
		// (set) Token: 0x06000E76 RID: 3702 RVA: 0x000301F1 File Offset: 0x0002E3F1
		[XmlAttribute("LanIn")]
		[Bindable(true)]
		public int? LanIn
		{
			get
			{
				return base.GetColumnValue<int?>(HoadonLog.Columns.LanIn);
			}
			set
			{
				base.SetColumnValue(HoadonLog.Columns.LanIn, value);
			}
		}

		// Token: 0x1700047F RID: 1151
		// (get) Token: 0x06000E77 RID: 3703 RVA: 0x00030208 File Offset: 0x0002E408
		// (set) Token: 0x06000E78 RID: 3704 RVA: 0x00030225 File Offset: 0x0002E425
		[XmlAttribute("InGop")]
		[Bindable(true)]
		public byte? InGop
		{
			get
			{
				return base.GetColumnValue<byte?>(HoadonLog.Columns.InGop);
			}
			set
			{
				base.SetColumnValue(HoadonLog.Columns.InGop, value);
			}
		}

		// Token: 0x17000480 RID: 1152
		// (get) Token: 0x06000E79 RID: 3705 RVA: 0x0003023C File Offset: 0x0002E43C
		// (set) Token: 0x06000E7A RID: 3706 RVA: 0x00030259 File Offset: 0x0002E459
		[XmlAttribute("DaGui")]
		[Bindable(true)]
		public byte? DaGui
		{
			get
			{
				return base.GetColumnValue<byte?>(HoadonLog.Columns.DaGui);
			}
			set
			{
				base.SetColumnValue(HoadonLog.Columns.DaGui, value);
			}
		}

		// Token: 0x17000481 RID: 1153
		// (get) Token: 0x06000E7B RID: 3707 RVA: 0x00030270 File Offset: 0x0002E470
		// (set) Token: 0x06000E7C RID: 3708 RVA: 0x0003028D File Offset: 0x0002E48D
		[XmlAttribute("QrDatacode")]
		[Bindable(true)]
		public string QrDatacode
		{
			get
			{
				return base.GetColumnValue<string>(HoadonLog.Columns.QrDatacode);
			}
			set
			{
				base.SetColumnValue(HoadonLog.Columns.QrDatacode, value);
			}
		}

		// Token: 0x06000E7D RID: 3709 RVA: 0x000302A0 File Offset: 0x0002E4A0
		public static void Insert(int varIdCapphat, long varIdThanhtoan, decimal varTongTien, long varIdBenhnhan, string varMaLuotkham, string varMauHoadon, string varKiHieu, string varMaQuyen, string varSerie, string varMaNhanvien, string varMaLydo, DateTime varNgayIn, short varTrangThai, int? varLanIn, byte? varInGop, byte? varDaGui, string varQrDatacode)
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
			hoadonLog.LanIn = varLanIn;
			hoadonLog.InGop = varInGop;
			hoadonLog.DaGui = varDaGui;
			hoadonLog.QrDatacode = varQrDatacode;
			if (HttpContext.Current != null)
			{
				hoadonLog.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				hoadonLog.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06000E7E RID: 3710 RVA: 0x00030388 File Offset: 0x0002E588
		public static void Update(long varIdHdonLog, int varIdCapphat, long varIdThanhtoan, decimal varTongTien, long varIdBenhnhan, string varMaLuotkham, string varMauHoadon, string varKiHieu, string varMaQuyen, string varSerie, string varMaNhanvien, string varMaLydo, DateTime varNgayIn, short varTrangThai, int? varLanIn, byte? varInGop, byte? varDaGui, string varQrDatacode)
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
			hoadonLog.LanIn = varLanIn;
			hoadonLog.InGop = varInGop;
			hoadonLog.DaGui = varDaGui;
			hoadonLog.QrDatacode = varQrDatacode;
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

		// Token: 0x17000482 RID: 1154
		// (get) Token: 0x06000E7F RID: 3711 RVA: 0x00030484 File Offset: 0x0002E684
		public static TableSchema.TableColumn IdHdonLogColumn
		{
			get
			{
				return HoadonLog.Schema.Columns[0];
			}
		}

		// Token: 0x17000483 RID: 1155
		// (get) Token: 0x06000E80 RID: 3712 RVA: 0x000304A8 File Offset: 0x0002E6A8
		public static TableSchema.TableColumn IdCapphatColumn
		{
			get
			{
				return HoadonLog.Schema.Columns[1];
			}
		}

		// Token: 0x17000484 RID: 1156
		// (get) Token: 0x06000E81 RID: 3713 RVA: 0x000304CC File Offset: 0x0002E6CC
		public static TableSchema.TableColumn IdThanhtoanColumn
		{
			get
			{
				return HoadonLog.Schema.Columns[2];
			}
		}

		// Token: 0x17000485 RID: 1157
		// (get) Token: 0x06000E82 RID: 3714 RVA: 0x000304F0 File Offset: 0x0002E6F0
		public static TableSchema.TableColumn TongTienColumn
		{
			get
			{
				return HoadonLog.Schema.Columns[3];
			}
		}

		// Token: 0x17000486 RID: 1158
		// (get) Token: 0x06000E83 RID: 3715 RVA: 0x00030514 File Offset: 0x0002E714
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return HoadonLog.Schema.Columns[4];
			}
		}

		// Token: 0x17000487 RID: 1159
		// (get) Token: 0x06000E84 RID: 3716 RVA: 0x00030538 File Offset: 0x0002E738
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return HoadonLog.Schema.Columns[5];
			}
		}

		// Token: 0x17000488 RID: 1160
		// (get) Token: 0x06000E85 RID: 3717 RVA: 0x0003055C File Offset: 0x0002E75C
		public static TableSchema.TableColumn MauHoadonColumn
		{
			get
			{
				return HoadonLog.Schema.Columns[6];
			}
		}

		// Token: 0x17000489 RID: 1161
		// (get) Token: 0x06000E86 RID: 3718 RVA: 0x00030580 File Offset: 0x0002E780
		public static TableSchema.TableColumn KiHieuColumn
		{
			get
			{
				return HoadonLog.Schema.Columns[7];
			}
		}

		// Token: 0x1700048A RID: 1162
		// (get) Token: 0x06000E87 RID: 3719 RVA: 0x000305A4 File Offset: 0x0002E7A4
		public static TableSchema.TableColumn MaQuyenColumn
		{
			get
			{
				return HoadonLog.Schema.Columns[8];
			}
		}

		// Token: 0x1700048B RID: 1163
		// (get) Token: 0x06000E88 RID: 3720 RVA: 0x000305C8 File Offset: 0x0002E7C8
		public static TableSchema.TableColumn SerieColumn
		{
			get
			{
				return HoadonLog.Schema.Columns[9];
			}
		}

		// Token: 0x1700048C RID: 1164
		// (get) Token: 0x06000E89 RID: 3721 RVA: 0x000305EC File Offset: 0x0002E7EC
		public static TableSchema.TableColumn MaNhanvienColumn
		{
			get
			{
				return HoadonLog.Schema.Columns[10];
			}
		}

		// Token: 0x1700048D RID: 1165
		// (get) Token: 0x06000E8A RID: 3722 RVA: 0x00030610 File Offset: 0x0002E810
		public static TableSchema.TableColumn MaLydoColumn
		{
			get
			{
				return HoadonLog.Schema.Columns[11];
			}
		}

		// Token: 0x1700048E RID: 1166
		// (get) Token: 0x06000E8B RID: 3723 RVA: 0x00030634 File Offset: 0x0002E834
		public static TableSchema.TableColumn NgayInColumn
		{
			get
			{
				return HoadonLog.Schema.Columns[12];
			}
		}

		// Token: 0x1700048F RID: 1167
		// (get) Token: 0x06000E8C RID: 3724 RVA: 0x00030658 File Offset: 0x0002E858
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return HoadonLog.Schema.Columns[13];
			}
		}

		// Token: 0x17000490 RID: 1168
		// (get) Token: 0x06000E8D RID: 3725 RVA: 0x0003067C File Offset: 0x0002E87C
		public static TableSchema.TableColumn LanInColumn
		{
			get
			{
				return HoadonLog.Schema.Columns[14];
			}
		}

		// Token: 0x17000491 RID: 1169
		// (get) Token: 0x06000E8E RID: 3726 RVA: 0x000306A0 File Offset: 0x0002E8A0
		public static TableSchema.TableColumn InGopColumn
		{
			get
			{
				return HoadonLog.Schema.Columns[15];
			}
		}

		// Token: 0x17000492 RID: 1170
		// (get) Token: 0x06000E8F RID: 3727 RVA: 0x000306C4 File Offset: 0x0002E8C4
		public static TableSchema.TableColumn DaGuiColumn
		{
			get
			{
				return HoadonLog.Schema.Columns[16];
			}
		}

		// Token: 0x17000493 RID: 1171
		// (get) Token: 0x06000E90 RID: 3728 RVA: 0x000306E8 File Offset: 0x0002E8E8
		public static TableSchema.TableColumn QrDatacodeColumn
		{
			get
			{
				return HoadonLog.Schema.Columns[17];
			}
		}

		// Token: 0x06000E91 RID: 3729 RVA: 0x0003070C File Offset: 0x0002E90C
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06000E92 RID: 3730 RVA: 0x00030724 File Offset: 0x0002E924
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06000E93 RID: 3731 RVA: 0x0003073C File Offset: 0x0002E93C
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06000E94 RID: 3732 RVA: 0x00030744 File Offset: 0x0002E944
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000E95 RID: 3733 RVA: 0x0003074D File Offset: 0x0002E94D
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000E96 RID: 3734 RVA: 0x00030756 File Offset: 0x0002E956
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000E97 RID: 3735 RVA: 0x00030760 File Offset: 0x0002E960
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06000E98 RID: 3736 RVA: 0x00030778 File Offset: 0x0002E978
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06000E99 RID: 3737 RVA: 0x00030790 File Offset: 0x0002E990
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06000E9A RID: 3738 RVA: 0x000307A8 File Offset: 0x0002E9A8
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06000E9B RID: 3739 RVA: 0x000307C0 File Offset: 0x0002E9C0
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06000E9C RID: 3740 RVA: 0x000307D8 File Offset: 0x0002E9D8
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06000E9D RID: 3741 RVA: 0x000307EF File Offset: 0x0002E9EF
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06000E9E RID: 3742 RVA: 0x000307F7 File Offset: 0x0002E9F7
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06000E9F RID: 3743 RVA: 0x000307FF File Offset: 0x0002E9FF
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06000EA0 RID: 3744 RVA: 0x00030808 File Offset: 0x0002EA08
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06000EA1 RID: 3745 RVA: 0x00030820 File Offset: 0x0002EA20
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06000EA2 RID: 3746 RVA: 0x00030838 File Offset: 0x0002EA38
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06000EA3 RID: 3747 RVA: 0x00030850 File Offset: 0x0002EA50
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06000EA4 RID: 3748 RVA: 0x00030867 File Offset: 0x0002EA67
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06000EA5 RID: 3749 RVA: 0x00030874 File Offset: 0x0002EA74
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06000EA6 RID: 3750 RVA: 0x0003088C File Offset: 0x0002EA8C
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06000EA7 RID: 3751 RVA: 0x000308A4 File Offset: 0x0002EAA4
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06000EA8 RID: 3752 RVA: 0x000308BC File Offset: 0x0002EABC
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06000EA9 RID: 3753 RVA: 0x000308D4 File Offset: 0x0002EAD4
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06000EAA RID: 3754 RVA: 0x000308EC File Offset: 0x0002EAEC
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06000EAB RID: 3755 RVA: 0x000308F8 File Offset: 0x0002EAF8
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06000EAC RID: 3756 RVA: 0x0003090F File Offset: 0x0002EB0F
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06000EAD RID: 3757 RVA: 0x00030918 File Offset: 0x0002EB18
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06000EAE RID: 3758 RVA: 0x00030924 File Offset: 0x0002EB24
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06000EAF RID: 3759 RVA: 0x0003093B File Offset: 0x0002EB3B
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06000EB0 RID: 3760 RVA: 0x00030943 File Offset: 0x0002EB43
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06000EB1 RID: 3761 RVA: 0x0003094B File Offset: 0x0002EB4B
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06000EB2 RID: 3762 RVA: 0x00030954 File Offset: 0x0002EB54
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06000EB3 RID: 3763 RVA: 0x0003096B File Offset: 0x0002EB6B
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06000EB4 RID: 3764 RVA: 0x00030974 File Offset: 0x0002EB74
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06000EB5 RID: 3765 RVA: 0x0003098B File Offset: 0x0002EB8B
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06000EB6 RID: 3766 RVA: 0x00030994 File Offset: 0x0002EB94
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06000EB7 RID: 3767 RVA: 0x000309AC File Offset: 0x0002EBAC
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06000EB8 RID: 3768 RVA: 0x000309C4 File Offset: 0x0002EBC4
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000094 RID: 148
		public struct Columns
		{
			// Token: 0x040002D7 RID: 727
			public static string IdHdonLog = "id_hdon_log";

			// Token: 0x040002D8 RID: 728
			public static string IdCapphat = "id_capphat";

			// Token: 0x040002D9 RID: 729
			public static string IdThanhtoan = "id_thanhtoan";

			// Token: 0x040002DA RID: 730
			public static string TongTien = "tong_tien";

			// Token: 0x040002DB RID: 731
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x040002DC RID: 732
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x040002DD RID: 733
			public static string MauHoadon = "mau_hoadon";

			// Token: 0x040002DE RID: 734
			public static string KiHieu = "ki_hieu";

			// Token: 0x040002DF RID: 735
			public static string MaQuyen = "ma_quyen";

			// Token: 0x040002E0 RID: 736
			public static string Serie = "serie";

			// Token: 0x040002E1 RID: 737
			public static string MaNhanvien = "ma_nhanvien";

			// Token: 0x040002E2 RID: 738
			public static string MaLydo = "ma_lydo";

			// Token: 0x040002E3 RID: 739
			public static string NgayIn = "ngay_in";

			// Token: 0x040002E4 RID: 740
			public static string TrangThai = "trang_thai";

			// Token: 0x040002E5 RID: 741
			public static string LanIn = "lan_in";

			// Token: 0x040002E6 RID: 742
			public static string InGop = "in_gop";

			// Token: 0x040002E7 RID: 743
			public static string DaGui = "da_gui";

			// Token: 0x040002E8 RID: 744
			public static string QrDatacode = "qr_datacode";
		}
	}
}
