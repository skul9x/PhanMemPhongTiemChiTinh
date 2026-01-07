using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000F3 RID: 243
	[Serializable]
	public class NoitruDmucGiuongbenh : ActiveRecord<NoitruDmucGiuongbenh>, IActiveRecord, IRecordBase
	{
		// Token: 0x06001F9C RID: 8092 RVA: 0x00078194 File Offset: 0x00076394
		public NoitruDmucGiuongbenh()
		{
			NoitruDmucGiuongbenh.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06001F9D RID: 8093 RVA: 0x000781B3 File Offset: 0x000763B3
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06001F9E RID: 8094 RVA: 0x000781C0 File Offset: 0x000763C0
		public NoitruDmucGiuongbenh(bool useDatabaseDefaults)
		{
			NoitruDmucGiuongbenh.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06001F9F RID: 8095 RVA: 0x000781F2 File Offset: 0x000763F2
		public NoitruDmucGiuongbenh(object keyID)
		{
			NoitruDmucGiuongbenh.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06001FA0 RID: 8096 RVA: 0x00078212 File Offset: 0x00076412
		public NoitruDmucGiuongbenh(string columnName, object columnValue)
		{
			NoitruDmucGiuongbenh.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06001FA1 RID: 8097 RVA: 0x00078233 File Offset: 0x00076433
		protected static void SetSQLProps()
		{
			NoitruDmucGiuongbenh.GetTableSchema();
		}

		// Token: 0x06001FA2 RID: 8098 RVA: 0x0007823C File Offset: 0x0007643C
		public static Query CreateQuery()
		{
			return new Query(NoitruDmucGiuongbenh.Schema);
		}

		// Token: 0x17000C22 RID: 3106
		// (get) Token: 0x06001FA3 RID: 8099 RVA: 0x00078258 File Offset: 0x00076458
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<NoitruDmucGiuongbenh>.BaseSchema == null)
				{
					NoitruDmucGiuongbenh.SetSQLProps();
				}
				return RecordBase<NoitruDmucGiuongbenh>.BaseSchema;
			}
		}

		// Token: 0x06001FA4 RID: 8100 RVA: 0x00078284 File Offset: 0x00076484
		private static void GetTableSchema()
		{
			if (!RecordBase<NoitruDmucGiuongbenh>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("noitru_dmuc_giuongbenh", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_giuong";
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
				tableColumn2.ColumnName = "ma_giuong";
				tableColumn2.DataType = DbType.AnsiString;
				tableColumn2.MaxLength = 20;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "ten_giuong";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 50;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "('')";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "id_khoanoitru";
				tableColumn4.DataType = DbType.Int16;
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
				tableColumn5.ColumnName = "id_buong";
				tableColumn5.DataType = DbType.Int16;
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
				tableColumn6.ColumnName = "gia_dichvu";
				tableColumn6.DataType = DbType.Decimal;
				tableColumn6.MaxLength = 0;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = false;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "((0))";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "gia_bhyt";
				tableColumn7.DataType = DbType.Decimal;
				tableColumn7.MaxLength = 0;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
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
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "phuthu_traituyen";
				tableColumn9.DataType = DbType.Decimal;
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
				tableColumn10.ColumnName = "gia_khac";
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
				tableColumn11.ColumnName = "songuoi_toida";
				tableColumn11.DataType = DbType.Int16;
				tableColumn11.MaxLength = 0;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = false;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "((1))";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "mota_them";
				tableColumn12.DataType = DbType.String;
				tableColumn12.MaxLength = 255;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = true;
				tableColumn12.IsPrimaryKey = false;
				tableColumn12.IsForeignKey = false;
				tableColumn12.IsReadOnly = false;
				tableColumn12.DefaultSetting = "";
				tableColumn12.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn12);
				TableSchema.TableColumn tableColumn13 = new TableSchema.TableColumn(table);
				tableColumn13.ColumnName = "ma_donvitinh";
				tableColumn13.DataType = DbType.String;
				tableColumn13.MaxLength = 20;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = true;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				tableColumn13.DefaultSetting = "";
				tableColumn13.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "trang_thai";
				tableColumn14.DataType = DbType.Byte;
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
				tableColumn15.ColumnName = "tthai_tunguyen";
				tableColumn15.DataType = DbType.Byte;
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
				tableColumn16.ColumnName = "dang_sudung";
				tableColumn16.DataType = DbType.Byte;
				tableColumn16.MaxLength = 0;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = true;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				tableColumn16.DefaultSetting = "";
				tableColumn16.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "stt_hthi";
				tableColumn17.DataType = DbType.Int16;
				tableColumn17.MaxLength = 0;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = true;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				tableColumn17.DefaultSetting = "";
				tableColumn17.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "ten_bhyt";
				tableColumn18.DataType = DbType.String;
				tableColumn18.MaxLength = 50;
				tableColumn18.AutoIncrement = false;
				tableColumn18.IsNullable = true;
				tableColumn18.IsPrimaryKey = false;
				tableColumn18.IsForeignKey = false;
				tableColumn18.IsReadOnly = false;
				tableColumn18.DefaultSetting = "";
				tableColumn18.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn18);
				RecordBase<NoitruDmucGiuongbenh>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("noitru_dmuc_giuongbenh", table);
			}
		}

		// Token: 0x17000C23 RID: 3107
		// (get) Token: 0x06001FA5 RID: 8101 RVA: 0x00078B98 File Offset: 0x00076D98
		// (set) Token: 0x06001FA6 RID: 8102 RVA: 0x00078BB5 File Offset: 0x00076DB5
		[XmlAttribute("IdGiuong")]
		[Bindable(true)]
		public short IdGiuong
		{
			get
			{
				return base.GetColumnValue<short>(NoitruDmucGiuongbenh.Columns.IdGiuong);
			}
			set
			{
				base.SetColumnValue(NoitruDmucGiuongbenh.Columns.IdGiuong, value);
			}
		}

		// Token: 0x17000C24 RID: 3108
		// (get) Token: 0x06001FA7 RID: 8103 RVA: 0x00078BCC File Offset: 0x00076DCC
		// (set) Token: 0x06001FA8 RID: 8104 RVA: 0x00078BE9 File Offset: 0x00076DE9
		[Bindable(true)]
		[XmlAttribute("MaGiuong")]
		public string MaGiuong
		{
			get
			{
				return base.GetColumnValue<string>(NoitruDmucGiuongbenh.Columns.MaGiuong);
			}
			set
			{
				base.SetColumnValue(NoitruDmucGiuongbenh.Columns.MaGiuong, value);
			}
		}

		// Token: 0x17000C25 RID: 3109
		// (get) Token: 0x06001FA9 RID: 8105 RVA: 0x00078BFC File Offset: 0x00076DFC
		// (set) Token: 0x06001FAA RID: 8106 RVA: 0x00078C19 File Offset: 0x00076E19
		[XmlAttribute("TenGiuong")]
		[Bindable(true)]
		public string TenGiuong
		{
			get
			{
				return base.GetColumnValue<string>(NoitruDmucGiuongbenh.Columns.TenGiuong);
			}
			set
			{
				base.SetColumnValue(NoitruDmucGiuongbenh.Columns.TenGiuong, value);
			}
		}

		// Token: 0x17000C26 RID: 3110
		// (get) Token: 0x06001FAB RID: 8107 RVA: 0x00078C2C File Offset: 0x00076E2C
		// (set) Token: 0x06001FAC RID: 8108 RVA: 0x00078C49 File Offset: 0x00076E49
		[XmlAttribute("IdKhoanoitru")]
		[Bindable(true)]
		public short IdKhoanoitru
		{
			get
			{
				return base.GetColumnValue<short>(NoitruDmucGiuongbenh.Columns.IdKhoanoitru);
			}
			set
			{
				base.SetColumnValue(NoitruDmucGiuongbenh.Columns.IdKhoanoitru, value);
			}
		}

		// Token: 0x17000C27 RID: 3111
		// (get) Token: 0x06001FAD RID: 8109 RVA: 0x00078C60 File Offset: 0x00076E60
		// (set) Token: 0x06001FAE RID: 8110 RVA: 0x00078C7D File Offset: 0x00076E7D
		[Bindable(true)]
		[XmlAttribute("IdBuong")]
		public short IdBuong
		{
			get
			{
				return base.GetColumnValue<short>(NoitruDmucGiuongbenh.Columns.IdBuong);
			}
			set
			{
				base.SetColumnValue(NoitruDmucGiuongbenh.Columns.IdBuong, value);
			}
		}

		// Token: 0x17000C28 RID: 3112
		// (get) Token: 0x06001FAF RID: 8111 RVA: 0x00078C94 File Offset: 0x00076E94
		// (set) Token: 0x06001FB0 RID: 8112 RVA: 0x00078CB1 File Offset: 0x00076EB1
		[XmlAttribute("GiaDichvu")]
		[Bindable(true)]
		public decimal GiaDichvu
		{
			get
			{
				return base.GetColumnValue<decimal>(NoitruDmucGiuongbenh.Columns.GiaDichvu);
			}
			set
			{
				base.SetColumnValue(NoitruDmucGiuongbenh.Columns.GiaDichvu, value);
			}
		}

		// Token: 0x17000C29 RID: 3113
		// (get) Token: 0x06001FB1 RID: 8113 RVA: 0x00078CC8 File Offset: 0x00076EC8
		// (set) Token: 0x06001FB2 RID: 8114 RVA: 0x00078CE5 File Offset: 0x00076EE5
		[XmlAttribute("GiaBhyt")]
		[Bindable(true)]
		public decimal? GiaBhyt
		{
			get
			{
				return base.GetColumnValue<decimal?>(NoitruDmucGiuongbenh.Columns.GiaBhyt);
			}
			set
			{
				base.SetColumnValue(NoitruDmucGiuongbenh.Columns.GiaBhyt, value);
			}
		}

		// Token: 0x17000C2A RID: 3114
		// (get) Token: 0x06001FB3 RID: 8115 RVA: 0x00078CFC File Offset: 0x00076EFC
		// (set) Token: 0x06001FB4 RID: 8116 RVA: 0x00078D19 File Offset: 0x00076F19
		[Bindable(true)]
		[XmlAttribute("PhuthuDungtuyen")]
		public decimal? PhuthuDungtuyen
		{
			get
			{
				return base.GetColumnValue<decimal?>(NoitruDmucGiuongbenh.Columns.PhuthuDungtuyen);
			}
			set
			{
				base.SetColumnValue(NoitruDmucGiuongbenh.Columns.PhuthuDungtuyen, value);
			}
		}

		// Token: 0x17000C2B RID: 3115
		// (get) Token: 0x06001FB5 RID: 8117 RVA: 0x00078D30 File Offset: 0x00076F30
		// (set) Token: 0x06001FB6 RID: 8118 RVA: 0x00078D4D File Offset: 0x00076F4D
		[XmlAttribute("PhuthuTraituyen")]
		[Bindable(true)]
		public decimal? PhuthuTraituyen
		{
			get
			{
				return base.GetColumnValue<decimal?>(NoitruDmucGiuongbenh.Columns.PhuthuTraituyen);
			}
			set
			{
				base.SetColumnValue(NoitruDmucGiuongbenh.Columns.PhuthuTraituyen, value);
			}
		}

		// Token: 0x17000C2C RID: 3116
		// (get) Token: 0x06001FB7 RID: 8119 RVA: 0x00078D64 File Offset: 0x00076F64
		// (set) Token: 0x06001FB8 RID: 8120 RVA: 0x00078D81 File Offset: 0x00076F81
		[Bindable(true)]
		[XmlAttribute("GiaKhac")]
		public decimal? GiaKhac
		{
			get
			{
				return base.GetColumnValue<decimal?>(NoitruDmucGiuongbenh.Columns.GiaKhac);
			}
			set
			{
				base.SetColumnValue(NoitruDmucGiuongbenh.Columns.GiaKhac, value);
			}
		}

		// Token: 0x17000C2D RID: 3117
		// (get) Token: 0x06001FB9 RID: 8121 RVA: 0x00078D98 File Offset: 0x00076F98
		// (set) Token: 0x06001FBA RID: 8122 RVA: 0x00078DB5 File Offset: 0x00076FB5
		[XmlAttribute("SonguoiToida")]
		[Bindable(true)]
		public short SonguoiToida
		{
			get
			{
				return base.GetColumnValue<short>(NoitruDmucGiuongbenh.Columns.SonguoiToida);
			}
			set
			{
				base.SetColumnValue(NoitruDmucGiuongbenh.Columns.SonguoiToida, value);
			}
		}

		// Token: 0x17000C2E RID: 3118
		// (get) Token: 0x06001FBB RID: 8123 RVA: 0x00078DCC File Offset: 0x00076FCC
		// (set) Token: 0x06001FBC RID: 8124 RVA: 0x00078DE9 File Offset: 0x00076FE9
		[XmlAttribute("MotaThem")]
		[Bindable(true)]
		public string MotaThem
		{
			get
			{
				return base.GetColumnValue<string>(NoitruDmucGiuongbenh.Columns.MotaThem);
			}
			set
			{
				base.SetColumnValue(NoitruDmucGiuongbenh.Columns.MotaThem, value);
			}
		}

		// Token: 0x17000C2F RID: 3119
		// (get) Token: 0x06001FBD RID: 8125 RVA: 0x00078DFC File Offset: 0x00076FFC
		// (set) Token: 0x06001FBE RID: 8126 RVA: 0x00078E19 File Offset: 0x00077019
		[Bindable(true)]
		[XmlAttribute("MaDonvitinh")]
		public string MaDonvitinh
		{
			get
			{
				return base.GetColumnValue<string>(NoitruDmucGiuongbenh.Columns.MaDonvitinh);
			}
			set
			{
				base.SetColumnValue(NoitruDmucGiuongbenh.Columns.MaDonvitinh, value);
			}
		}

		// Token: 0x17000C30 RID: 3120
		// (get) Token: 0x06001FBF RID: 8127 RVA: 0x00078E2C File Offset: 0x0007702C
		// (set) Token: 0x06001FC0 RID: 8128 RVA: 0x00078E49 File Offset: 0x00077049
		[Bindable(true)]
		[XmlAttribute("TrangThai")]
		public byte? TrangThai
		{
			get
			{
				return base.GetColumnValue<byte?>(NoitruDmucGiuongbenh.Columns.TrangThai);
			}
			set
			{
				base.SetColumnValue(NoitruDmucGiuongbenh.Columns.TrangThai, value);
			}
		}

		// Token: 0x17000C31 RID: 3121
		// (get) Token: 0x06001FC1 RID: 8129 RVA: 0x00078E60 File Offset: 0x00077060
		// (set) Token: 0x06001FC2 RID: 8130 RVA: 0x00078E7D File Offset: 0x0007707D
		[Bindable(true)]
		[XmlAttribute("TthaiTunguyen")]
		public byte? TthaiTunguyen
		{
			get
			{
				return base.GetColumnValue<byte?>(NoitruDmucGiuongbenh.Columns.TthaiTunguyen);
			}
			set
			{
				base.SetColumnValue(NoitruDmucGiuongbenh.Columns.TthaiTunguyen, value);
			}
		}

		// Token: 0x17000C32 RID: 3122
		// (get) Token: 0x06001FC3 RID: 8131 RVA: 0x00078E94 File Offset: 0x00077094
		// (set) Token: 0x06001FC4 RID: 8132 RVA: 0x00078EB1 File Offset: 0x000770B1
		[Bindable(true)]
		[XmlAttribute("DangSudung")]
		public byte? DangSudung
		{
			get
			{
				return base.GetColumnValue<byte?>(NoitruDmucGiuongbenh.Columns.DangSudung);
			}
			set
			{
				base.SetColumnValue(NoitruDmucGiuongbenh.Columns.DangSudung, value);
			}
		}

		// Token: 0x17000C33 RID: 3123
		// (get) Token: 0x06001FC5 RID: 8133 RVA: 0x00078EC8 File Offset: 0x000770C8
		// (set) Token: 0x06001FC6 RID: 8134 RVA: 0x00078EE5 File Offset: 0x000770E5
		[Bindable(true)]
		[XmlAttribute("SttHthi")]
		public short? SttHthi
		{
			get
			{
				return base.GetColumnValue<short?>(NoitruDmucGiuongbenh.Columns.SttHthi);
			}
			set
			{
				base.SetColumnValue(NoitruDmucGiuongbenh.Columns.SttHthi, value);
			}
		}

		// Token: 0x17000C34 RID: 3124
		// (get) Token: 0x06001FC7 RID: 8135 RVA: 0x00078EFC File Offset: 0x000770FC
		// (set) Token: 0x06001FC8 RID: 8136 RVA: 0x00078F19 File Offset: 0x00077119
		[XmlAttribute("TenBhyt")]
		[Bindable(true)]
		public string TenBhyt
		{
			get
			{
				return base.GetColumnValue<string>(NoitruDmucGiuongbenh.Columns.TenBhyt);
			}
			set
			{
				base.SetColumnValue(NoitruDmucGiuongbenh.Columns.TenBhyt, value);
			}
		}

		// Token: 0x06001FC9 RID: 8137 RVA: 0x00078F2C File Offset: 0x0007712C
		public static void Insert(string varMaGiuong, string varTenGiuong, short varIdKhoanoitru, short varIdBuong, decimal varGiaDichvu, decimal? varGiaBhyt, decimal? varPhuthuDungtuyen, decimal? varPhuthuTraituyen, decimal? varGiaKhac, short varSonguoiToida, string varMotaThem, string varMaDonvitinh, byte? varTrangThai, byte? varTthaiTunguyen, byte? varDangSudung, short? varSttHthi, string varTenBhyt)
		{
			NoitruDmucGiuongbenh noitruDmucGiuongbenh = new NoitruDmucGiuongbenh();
			noitruDmucGiuongbenh.MaGiuong = varMaGiuong;
			noitruDmucGiuongbenh.TenGiuong = varTenGiuong;
			noitruDmucGiuongbenh.IdKhoanoitru = varIdKhoanoitru;
			noitruDmucGiuongbenh.IdBuong = varIdBuong;
			noitruDmucGiuongbenh.GiaDichvu = varGiaDichvu;
			noitruDmucGiuongbenh.GiaBhyt = varGiaBhyt;
			noitruDmucGiuongbenh.PhuthuDungtuyen = varPhuthuDungtuyen;
			noitruDmucGiuongbenh.PhuthuTraituyen = varPhuthuTraituyen;
			noitruDmucGiuongbenh.GiaKhac = varGiaKhac;
			noitruDmucGiuongbenh.SonguoiToida = varSonguoiToida;
			noitruDmucGiuongbenh.MotaThem = varMotaThem;
			noitruDmucGiuongbenh.MaDonvitinh = varMaDonvitinh;
			noitruDmucGiuongbenh.TrangThai = varTrangThai;
			noitruDmucGiuongbenh.TthaiTunguyen = varTthaiTunguyen;
			noitruDmucGiuongbenh.DangSudung = varDangSudung;
			noitruDmucGiuongbenh.SttHthi = varSttHthi;
			noitruDmucGiuongbenh.TenBhyt = varTenBhyt;
			if (HttpContext.Current != null)
			{
				noitruDmucGiuongbenh.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				noitruDmucGiuongbenh.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06001FCA RID: 8138 RVA: 0x00079014 File Offset: 0x00077214
		public static void Update(short varIdGiuong, string varMaGiuong, string varTenGiuong, short varIdKhoanoitru, short varIdBuong, decimal varGiaDichvu, decimal? varGiaBhyt, decimal? varPhuthuDungtuyen, decimal? varPhuthuTraituyen, decimal? varGiaKhac, short varSonguoiToida, string varMotaThem, string varMaDonvitinh, byte? varTrangThai, byte? varTthaiTunguyen, byte? varDangSudung, short? varSttHthi, string varTenBhyt)
		{
			NoitruDmucGiuongbenh noitruDmucGiuongbenh = new NoitruDmucGiuongbenh();
			noitruDmucGiuongbenh.IdGiuong = varIdGiuong;
			noitruDmucGiuongbenh.MaGiuong = varMaGiuong;
			noitruDmucGiuongbenh.TenGiuong = varTenGiuong;
			noitruDmucGiuongbenh.IdKhoanoitru = varIdKhoanoitru;
			noitruDmucGiuongbenh.IdBuong = varIdBuong;
			noitruDmucGiuongbenh.GiaDichvu = varGiaDichvu;
			noitruDmucGiuongbenh.GiaBhyt = varGiaBhyt;
			noitruDmucGiuongbenh.PhuthuDungtuyen = varPhuthuDungtuyen;
			noitruDmucGiuongbenh.PhuthuTraituyen = varPhuthuTraituyen;
			noitruDmucGiuongbenh.GiaKhac = varGiaKhac;
			noitruDmucGiuongbenh.SonguoiToida = varSonguoiToida;
			noitruDmucGiuongbenh.MotaThem = varMotaThem;
			noitruDmucGiuongbenh.MaDonvitinh = varMaDonvitinh;
			noitruDmucGiuongbenh.TrangThai = varTrangThai;
			noitruDmucGiuongbenh.TthaiTunguyen = varTthaiTunguyen;
			noitruDmucGiuongbenh.DangSudung = varDangSudung;
			noitruDmucGiuongbenh.SttHthi = varSttHthi;
			noitruDmucGiuongbenh.TenBhyt = varTenBhyt;
			noitruDmucGiuongbenh.IsNew = false;
			if (HttpContext.Current != null)
			{
				noitruDmucGiuongbenh.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				noitruDmucGiuongbenh.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000C35 RID: 3125
		// (get) Token: 0x06001FCB RID: 8139 RVA: 0x00079110 File Offset: 0x00077310
		public static TableSchema.TableColumn IdGiuongColumn
		{
			get
			{
				return NoitruDmucGiuongbenh.Schema.Columns[0];
			}
		}

		// Token: 0x17000C36 RID: 3126
		// (get) Token: 0x06001FCC RID: 8140 RVA: 0x00079134 File Offset: 0x00077334
		public static TableSchema.TableColumn MaGiuongColumn
		{
			get
			{
				return NoitruDmucGiuongbenh.Schema.Columns[1];
			}
		}

		// Token: 0x17000C37 RID: 3127
		// (get) Token: 0x06001FCD RID: 8141 RVA: 0x00079158 File Offset: 0x00077358
		public static TableSchema.TableColumn TenGiuongColumn
		{
			get
			{
				return NoitruDmucGiuongbenh.Schema.Columns[2];
			}
		}

		// Token: 0x17000C38 RID: 3128
		// (get) Token: 0x06001FCE RID: 8142 RVA: 0x0007917C File Offset: 0x0007737C
		public static TableSchema.TableColumn IdKhoanoitruColumn
		{
			get
			{
				return NoitruDmucGiuongbenh.Schema.Columns[3];
			}
		}

		// Token: 0x17000C39 RID: 3129
		// (get) Token: 0x06001FCF RID: 8143 RVA: 0x000791A0 File Offset: 0x000773A0
		public static TableSchema.TableColumn IdBuongColumn
		{
			get
			{
				return NoitruDmucGiuongbenh.Schema.Columns[4];
			}
		}

		// Token: 0x17000C3A RID: 3130
		// (get) Token: 0x06001FD0 RID: 8144 RVA: 0x000791C4 File Offset: 0x000773C4
		public static TableSchema.TableColumn GiaDichvuColumn
		{
			get
			{
				return NoitruDmucGiuongbenh.Schema.Columns[5];
			}
		}

		// Token: 0x17000C3B RID: 3131
		// (get) Token: 0x06001FD1 RID: 8145 RVA: 0x000791E8 File Offset: 0x000773E8
		public static TableSchema.TableColumn GiaBhytColumn
		{
			get
			{
				return NoitruDmucGiuongbenh.Schema.Columns[6];
			}
		}

		// Token: 0x17000C3C RID: 3132
		// (get) Token: 0x06001FD2 RID: 8146 RVA: 0x0007920C File Offset: 0x0007740C
		public static TableSchema.TableColumn PhuthuDungtuyenColumn
		{
			get
			{
				return NoitruDmucGiuongbenh.Schema.Columns[7];
			}
		}

		// Token: 0x17000C3D RID: 3133
		// (get) Token: 0x06001FD3 RID: 8147 RVA: 0x00079230 File Offset: 0x00077430
		public static TableSchema.TableColumn PhuthuTraituyenColumn
		{
			get
			{
				return NoitruDmucGiuongbenh.Schema.Columns[8];
			}
		}

		// Token: 0x17000C3E RID: 3134
		// (get) Token: 0x06001FD4 RID: 8148 RVA: 0x00079254 File Offset: 0x00077454
		public static TableSchema.TableColumn GiaKhacColumn
		{
			get
			{
				return NoitruDmucGiuongbenh.Schema.Columns[9];
			}
		}

		// Token: 0x17000C3F RID: 3135
		// (get) Token: 0x06001FD5 RID: 8149 RVA: 0x00079278 File Offset: 0x00077478
		public static TableSchema.TableColumn SonguoiToidaColumn
		{
			get
			{
				return NoitruDmucGiuongbenh.Schema.Columns[10];
			}
		}

		// Token: 0x17000C40 RID: 3136
		// (get) Token: 0x06001FD6 RID: 8150 RVA: 0x0007929C File Offset: 0x0007749C
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return NoitruDmucGiuongbenh.Schema.Columns[11];
			}
		}

		// Token: 0x17000C41 RID: 3137
		// (get) Token: 0x06001FD7 RID: 8151 RVA: 0x000792C0 File Offset: 0x000774C0
		public static TableSchema.TableColumn MaDonvitinhColumn
		{
			get
			{
				return NoitruDmucGiuongbenh.Schema.Columns[12];
			}
		}

		// Token: 0x17000C42 RID: 3138
		// (get) Token: 0x06001FD8 RID: 8152 RVA: 0x000792E4 File Offset: 0x000774E4
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return NoitruDmucGiuongbenh.Schema.Columns[13];
			}
		}

		// Token: 0x17000C43 RID: 3139
		// (get) Token: 0x06001FD9 RID: 8153 RVA: 0x00079308 File Offset: 0x00077508
		public static TableSchema.TableColumn TthaiTunguyenColumn
		{
			get
			{
				return NoitruDmucGiuongbenh.Schema.Columns[14];
			}
		}

		// Token: 0x17000C44 RID: 3140
		// (get) Token: 0x06001FDA RID: 8154 RVA: 0x0007932C File Offset: 0x0007752C
		public static TableSchema.TableColumn DangSudungColumn
		{
			get
			{
				return NoitruDmucGiuongbenh.Schema.Columns[15];
			}
		}

		// Token: 0x17000C45 RID: 3141
		// (get) Token: 0x06001FDB RID: 8155 RVA: 0x00079350 File Offset: 0x00077550
		public static TableSchema.TableColumn SttHthiColumn
		{
			get
			{
				return NoitruDmucGiuongbenh.Schema.Columns[16];
			}
		}

		// Token: 0x17000C46 RID: 3142
		// (get) Token: 0x06001FDC RID: 8156 RVA: 0x00079374 File Offset: 0x00077574
		public static TableSchema.TableColumn TenBhytColumn
		{
			get
			{
				return NoitruDmucGiuongbenh.Schema.Columns[17];
			}
		}

		// Token: 0x06001FDD RID: 8157 RVA: 0x00079398 File Offset: 0x00077598
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06001FDE RID: 8158 RVA: 0x000793B0 File Offset: 0x000775B0
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06001FDF RID: 8159 RVA: 0x000793C8 File Offset: 0x000775C8
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06001FE0 RID: 8160 RVA: 0x000793D0 File Offset: 0x000775D0
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001FE1 RID: 8161 RVA: 0x000793D9 File Offset: 0x000775D9
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001FE2 RID: 8162 RVA: 0x000793E2 File Offset: 0x000775E2
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001FE3 RID: 8163 RVA: 0x000793EC File Offset: 0x000775EC
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06001FE4 RID: 8164 RVA: 0x00079404 File Offset: 0x00077604
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06001FE5 RID: 8165 RVA: 0x0007941C File Offset: 0x0007761C
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06001FE6 RID: 8166 RVA: 0x00079434 File Offset: 0x00077634
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06001FE7 RID: 8167 RVA: 0x0007944C File Offset: 0x0007764C
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06001FE8 RID: 8168 RVA: 0x00079464 File Offset: 0x00077664
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06001FE9 RID: 8169 RVA: 0x0007947B File Offset: 0x0007767B
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06001FEA RID: 8170 RVA: 0x00079483 File Offset: 0x00077683
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06001FEB RID: 8171 RVA: 0x0007948B File Offset: 0x0007768B
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06001FEC RID: 8172 RVA: 0x00079494 File Offset: 0x00077694
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06001FED RID: 8173 RVA: 0x000794AC File Offset: 0x000776AC
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06001FEE RID: 8174 RVA: 0x000794C4 File Offset: 0x000776C4
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06001FEF RID: 8175 RVA: 0x000794DC File Offset: 0x000776DC
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06001FF0 RID: 8176 RVA: 0x000794F3 File Offset: 0x000776F3
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06001FF1 RID: 8177 RVA: 0x00079500 File Offset: 0x00077700
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06001FF2 RID: 8178 RVA: 0x00079518 File Offset: 0x00077718
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06001FF3 RID: 8179 RVA: 0x00079530 File Offset: 0x00077730
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06001FF4 RID: 8180 RVA: 0x00079548 File Offset: 0x00077748
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06001FF5 RID: 8181 RVA: 0x00079560 File Offset: 0x00077760
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06001FF6 RID: 8182 RVA: 0x00079578 File Offset: 0x00077778
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06001FF7 RID: 8183 RVA: 0x00079584 File Offset: 0x00077784
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06001FF8 RID: 8184 RVA: 0x0007959B File Offset: 0x0007779B
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06001FF9 RID: 8185 RVA: 0x000795A4 File Offset: 0x000777A4
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06001FFA RID: 8186 RVA: 0x000795B0 File Offset: 0x000777B0
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06001FFB RID: 8187 RVA: 0x000795C7 File Offset: 0x000777C7
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06001FFC RID: 8188 RVA: 0x000795CF File Offset: 0x000777CF
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06001FFD RID: 8189 RVA: 0x000795D7 File Offset: 0x000777D7
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06001FFE RID: 8190 RVA: 0x000795E0 File Offset: 0x000777E0
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06001FFF RID: 8191 RVA: 0x000795F7 File Offset: 0x000777F7
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06002000 RID: 8192 RVA: 0x00079600 File Offset: 0x00077800
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06002001 RID: 8193 RVA: 0x00079617 File Offset: 0x00077817
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06002002 RID: 8194 RVA: 0x00079620 File Offset: 0x00077820
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06002003 RID: 8195 RVA: 0x00079638 File Offset: 0x00077838
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06002004 RID: 8196 RVA: 0x00079650 File Offset: 0x00077850
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020000F4 RID: 244
		public struct Columns
		{
			// Token: 0x040006AC RID: 1708
			public static string IdGiuong = "id_giuong";

			// Token: 0x040006AD RID: 1709
			public static string MaGiuong = "ma_giuong";

			// Token: 0x040006AE RID: 1710
			public static string TenGiuong = "ten_giuong";

			// Token: 0x040006AF RID: 1711
			public static string IdKhoanoitru = "id_khoanoitru";

			// Token: 0x040006B0 RID: 1712
			public static string IdBuong = "id_buong";

			// Token: 0x040006B1 RID: 1713
			public static string GiaDichvu = "gia_dichvu";

			// Token: 0x040006B2 RID: 1714
			public static string GiaBhyt = "gia_bhyt";

			// Token: 0x040006B3 RID: 1715
			public static string PhuthuDungtuyen = "phuthu_dungtuyen";

			// Token: 0x040006B4 RID: 1716
			public static string PhuthuTraituyen = "phuthu_traituyen";

			// Token: 0x040006B5 RID: 1717
			public static string GiaKhac = "gia_khac";

			// Token: 0x040006B6 RID: 1718
			public static string SonguoiToida = "songuoi_toida";

			// Token: 0x040006B7 RID: 1719
			public static string MotaThem = "mota_them";

			// Token: 0x040006B8 RID: 1720
			public static string MaDonvitinh = "ma_donvitinh";

			// Token: 0x040006B9 RID: 1721
			public static string TrangThai = "trang_thai";

			// Token: 0x040006BA RID: 1722
			public static string TthaiTunguyen = "tthai_tunguyen";

			// Token: 0x040006BB RID: 1723
			public static string DangSudung = "dang_sudung";

			// Token: 0x040006BC RID: 1724
			public static string SttHthi = "stt_hthi";

			// Token: 0x040006BD RID: 1725
			public static string TenBhyt = "ten_bhyt";
		}
	}
}
