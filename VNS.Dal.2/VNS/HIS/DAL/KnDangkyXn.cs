using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000127 RID: 295
	[Serializable]
	public class KnDangkyXn : ActiveRecord<KnDangkyXn>, IActiveRecord, IRecordBase
	{
		// Token: 0x0600285A RID: 10330 RVA: 0x0009B1A8 File Offset: 0x000993A8
		public KnDangkyXn()
		{
			KnDangkyXn.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x0600285B RID: 10331 RVA: 0x0009B1C7 File Offset: 0x000993C7
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x0600285C RID: 10332 RVA: 0x0009B1D4 File Offset: 0x000993D4
		public KnDangkyXn(bool useDatabaseDefaults)
		{
			KnDangkyXn.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x0600285D RID: 10333 RVA: 0x0009B206 File Offset: 0x00099406
		public KnDangkyXn(object keyID)
		{
			KnDangkyXn.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x0600285E RID: 10334 RVA: 0x0009B226 File Offset: 0x00099426
		public KnDangkyXn(string columnName, object columnValue)
		{
			KnDangkyXn.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x0600285F RID: 10335 RVA: 0x0009B247 File Offset: 0x00099447
		protected static void SetSQLProps()
		{
			KnDangkyXn.GetTableSchema();
		}

		// Token: 0x06002860 RID: 10336 RVA: 0x0009B250 File Offset: 0x00099450
		public static Query CreateQuery()
		{
			return new Query(KnDangkyXn.Schema);
		}

		// Token: 0x17000FFE RID: 4094
		// (get) Token: 0x06002861 RID: 10337 RVA: 0x0009B26C File Offset: 0x0009946C
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<KnDangkyXn>.BaseSchema == null)
				{
					KnDangkyXn.SetSQLProps();
				}
				return RecordBase<KnDangkyXn>.BaseSchema;
			}
		}

		// Token: 0x06002862 RID: 10338 RVA: 0x0009B298 File Offset: 0x00099498
		private static void GetTableSchema()
		{
			if (!RecordBase<KnDangkyXn>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("kn_dangky_xn", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "ma_dangky";
				tableColumn.DataType = DbType.AnsiString;
				tableColumn.MaxLength = 20;
				tableColumn.AutoIncrement = false;
				tableColumn.IsNullable = false;
				tableColumn.IsPrimaryKey = true;
				tableColumn.IsForeignKey = false;
				tableColumn.IsReadOnly = false;
				tableColumn.DefaultSetting = "";
				tableColumn.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn);
				TableSchema.TableColumn tableColumn2 = new TableSchema.TableColumn(table);
				tableColumn2.ColumnName = "id_khachhang";
				tableColumn2.DataType = DbType.Int64;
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
				tableColumn3.ColumnName = "ngay_dangky";
				tableColumn3.DataType = DbType.DateTime;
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
				tableColumn4.ColumnName = "trakq_taiphong";
				tableColumn4.DataType = DbType.Byte;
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
				tableColumn5.ColumnName = "trakq_fax";
				tableColumn5.DataType = DbType.Byte;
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
				tableColumn6.ColumnName = "trakq_email";
				tableColumn6.DataType = DbType.Byte;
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
				tableColumn7.ColumnName = "trakq_guithu";
				tableColumn7.DataType = DbType.Byte;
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
				tableColumn8.ColumnName = "kq_qcvn";
				tableColumn8.DataType = DbType.Byte;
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
				tableColumn9.ColumnName = "trang_thai";
				tableColumn9.DataType = DbType.Int16;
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
				tableColumn10.ColumnName = "uu_tien";
				tableColumn10.DataType = DbType.Byte;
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
				tableColumn11.ColumnName = "yeucau_khac";
				tableColumn11.DataType = DbType.String;
				tableColumn11.MaxLength = 150;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "mota_them";
				tableColumn12.DataType = DbType.String;
				tableColumn12.MaxLength = 150;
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
				tableColumn13.DataType = DbType.AnsiString;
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
				tableColumn14.ColumnName = "ngay_tao";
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
				tableColumn15.DataType = DbType.AnsiString;
				tableColumn15.MaxLength = 20;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = true;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				tableColumn15.DefaultSetting = "";
				tableColumn15.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn15);
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "ngay_sua";
				tableColumn16.DataType = DbType.DateTime;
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
				tableColumn17.ColumnName = "ip_maytao";
				tableColumn17.DataType = DbType.AnsiString;
				tableColumn17.MaxLength = 20;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = true;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				tableColumn17.DefaultSetting = "";
				tableColumn17.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "ip_maysua";
				tableColumn18.DataType = DbType.AnsiString;
				tableColumn18.MaxLength = 20;
				tableColumn18.AutoIncrement = false;
				tableColumn18.IsNullable = true;
				tableColumn18.IsPrimaryKey = false;
				tableColumn18.IsForeignKey = false;
				tableColumn18.IsReadOnly = false;
				tableColumn18.DefaultSetting = "";
				tableColumn18.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn18);
				RecordBase<KnDangkyXn>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("kn_dangky_xn", table);
			}
		}

		// Token: 0x17000FFF RID: 4095
		// (get) Token: 0x06002863 RID: 10339 RVA: 0x0009BBAC File Offset: 0x00099DAC
		// (set) Token: 0x06002864 RID: 10340 RVA: 0x0009BBC9 File Offset: 0x00099DC9
		[Bindable(true)]
		[XmlAttribute("MaDangky")]
		public string MaDangky
		{
			get
			{
				return base.GetColumnValue<string>(KnDangkyXn.Columns.MaDangky);
			}
			set
			{
				base.SetColumnValue(KnDangkyXn.Columns.MaDangky, value);
			}
		}

		// Token: 0x17001000 RID: 4096
		// (get) Token: 0x06002865 RID: 10341 RVA: 0x0009BBDC File Offset: 0x00099DDC
		// (set) Token: 0x06002866 RID: 10342 RVA: 0x0009BBF9 File Offset: 0x00099DF9
		[XmlAttribute("IdKhachhang")]
		[Bindable(true)]
		public long IdKhachhang
		{
			get
			{
				return base.GetColumnValue<long>(KnDangkyXn.Columns.IdKhachhang);
			}
			set
			{
				base.SetColumnValue(KnDangkyXn.Columns.IdKhachhang, value);
			}
		}

		// Token: 0x17001001 RID: 4097
		// (get) Token: 0x06002867 RID: 10343 RVA: 0x0009BC10 File Offset: 0x00099E10
		// (set) Token: 0x06002868 RID: 10344 RVA: 0x0009BC2D File Offset: 0x00099E2D
		[Bindable(true)]
		[XmlAttribute("NgayDangky")]
		public DateTime NgayDangky
		{
			get
			{
				return base.GetColumnValue<DateTime>(KnDangkyXn.Columns.NgayDangky);
			}
			set
			{
				base.SetColumnValue(KnDangkyXn.Columns.NgayDangky, value);
			}
		}

		// Token: 0x17001002 RID: 4098
		// (get) Token: 0x06002869 RID: 10345 RVA: 0x0009BC44 File Offset: 0x00099E44
		// (set) Token: 0x0600286A RID: 10346 RVA: 0x0009BC61 File Offset: 0x00099E61
		[Bindable(true)]
		[XmlAttribute("TrakqTaiphong")]
		public byte? TrakqTaiphong
		{
			get
			{
				return base.GetColumnValue<byte?>(KnDangkyXn.Columns.TrakqTaiphong);
			}
			set
			{
				base.SetColumnValue(KnDangkyXn.Columns.TrakqTaiphong, value);
			}
		}

		// Token: 0x17001003 RID: 4099
		// (get) Token: 0x0600286B RID: 10347 RVA: 0x0009BC78 File Offset: 0x00099E78
		// (set) Token: 0x0600286C RID: 10348 RVA: 0x0009BC95 File Offset: 0x00099E95
		[XmlAttribute("TrakqFax")]
		[Bindable(true)]
		public byte? TrakqFax
		{
			get
			{
				return base.GetColumnValue<byte?>(KnDangkyXn.Columns.TrakqFax);
			}
			set
			{
				base.SetColumnValue(KnDangkyXn.Columns.TrakqFax, value);
			}
		}

		// Token: 0x17001004 RID: 4100
		// (get) Token: 0x0600286D RID: 10349 RVA: 0x0009BCAC File Offset: 0x00099EAC
		// (set) Token: 0x0600286E RID: 10350 RVA: 0x0009BCC9 File Offset: 0x00099EC9
		[Bindable(true)]
		[XmlAttribute("TrakqEmail")]
		public byte? TrakqEmail
		{
			get
			{
				return base.GetColumnValue<byte?>(KnDangkyXn.Columns.TrakqEmail);
			}
			set
			{
				base.SetColumnValue(KnDangkyXn.Columns.TrakqEmail, value);
			}
		}

		// Token: 0x17001005 RID: 4101
		// (get) Token: 0x0600286F RID: 10351 RVA: 0x0009BCE0 File Offset: 0x00099EE0
		// (set) Token: 0x06002870 RID: 10352 RVA: 0x0009BCFD File Offset: 0x00099EFD
		[Bindable(true)]
		[XmlAttribute("TrakqGuithu")]
		public byte? TrakqGuithu
		{
			get
			{
				return base.GetColumnValue<byte?>(KnDangkyXn.Columns.TrakqGuithu);
			}
			set
			{
				base.SetColumnValue(KnDangkyXn.Columns.TrakqGuithu, value);
			}
		}

		// Token: 0x17001006 RID: 4102
		// (get) Token: 0x06002871 RID: 10353 RVA: 0x0009BD14 File Offset: 0x00099F14
		// (set) Token: 0x06002872 RID: 10354 RVA: 0x0009BD31 File Offset: 0x00099F31
		[XmlAttribute("KqQcvn")]
		[Bindable(true)]
		public byte? KqQcvn
		{
			get
			{
				return base.GetColumnValue<byte?>(KnDangkyXn.Columns.KqQcvn);
			}
			set
			{
				base.SetColumnValue(KnDangkyXn.Columns.KqQcvn, value);
			}
		}

		// Token: 0x17001007 RID: 4103
		// (get) Token: 0x06002873 RID: 10355 RVA: 0x0009BD48 File Offset: 0x00099F48
		// (set) Token: 0x06002874 RID: 10356 RVA: 0x0009BD65 File Offset: 0x00099F65
		[XmlAttribute("TrangThai")]
		[Bindable(true)]
		public short? TrangThai
		{
			get
			{
				return base.GetColumnValue<short?>(KnDangkyXn.Columns.TrangThai);
			}
			set
			{
				base.SetColumnValue(KnDangkyXn.Columns.TrangThai, value);
			}
		}

		// Token: 0x17001008 RID: 4104
		// (get) Token: 0x06002875 RID: 10357 RVA: 0x0009BD7C File Offset: 0x00099F7C
		// (set) Token: 0x06002876 RID: 10358 RVA: 0x0009BD99 File Offset: 0x00099F99
		[XmlAttribute("UuTien")]
		[Bindable(true)]
		public byte? UuTien
		{
			get
			{
				return base.GetColumnValue<byte?>(KnDangkyXn.Columns.UuTien);
			}
			set
			{
				base.SetColumnValue(KnDangkyXn.Columns.UuTien, value);
			}
		}

		// Token: 0x17001009 RID: 4105
		// (get) Token: 0x06002877 RID: 10359 RVA: 0x0009BDB0 File Offset: 0x00099FB0
		// (set) Token: 0x06002878 RID: 10360 RVA: 0x0009BDCD File Offset: 0x00099FCD
		[Bindable(true)]
		[XmlAttribute("YeucauKhac")]
		public string YeucauKhac
		{
			get
			{
				return base.GetColumnValue<string>(KnDangkyXn.Columns.YeucauKhac);
			}
			set
			{
				base.SetColumnValue(KnDangkyXn.Columns.YeucauKhac, value);
			}
		}

		// Token: 0x1700100A RID: 4106
		// (get) Token: 0x06002879 RID: 10361 RVA: 0x0009BDE0 File Offset: 0x00099FE0
		// (set) Token: 0x0600287A RID: 10362 RVA: 0x0009BDFD File Offset: 0x00099FFD
		[XmlAttribute("MotaThem")]
		[Bindable(true)]
		public string MotaThem
		{
			get
			{
				return base.GetColumnValue<string>(KnDangkyXn.Columns.MotaThem);
			}
			set
			{
				base.SetColumnValue(KnDangkyXn.Columns.MotaThem, value);
			}
		}

		// Token: 0x1700100B RID: 4107
		// (get) Token: 0x0600287B RID: 10363 RVA: 0x0009BE10 File Offset: 0x0009A010
		// (set) Token: 0x0600287C RID: 10364 RVA: 0x0009BE2D File Offset: 0x0009A02D
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(KnDangkyXn.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(KnDangkyXn.Columns.NguoiTao, value);
			}
		}

		// Token: 0x1700100C RID: 4108
		// (get) Token: 0x0600287D RID: 10365 RVA: 0x0009BE40 File Offset: 0x0009A040
		// (set) Token: 0x0600287E RID: 10366 RVA: 0x0009BE5D File Offset: 0x0009A05D
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
		public DateTime? NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KnDangkyXn.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(KnDangkyXn.Columns.NgayTao, value);
			}
		}

		// Token: 0x1700100D RID: 4109
		// (get) Token: 0x0600287F RID: 10367 RVA: 0x0009BE74 File Offset: 0x0009A074
		// (set) Token: 0x06002880 RID: 10368 RVA: 0x0009BE91 File Offset: 0x0009A091
		[Bindable(true)]
		[XmlAttribute("NguoiSua")]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(KnDangkyXn.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(KnDangkyXn.Columns.NguoiSua, value);
			}
		}

		// Token: 0x1700100E RID: 4110
		// (get) Token: 0x06002881 RID: 10369 RVA: 0x0009BEA4 File Offset: 0x0009A0A4
		// (set) Token: 0x06002882 RID: 10370 RVA: 0x0009BEC1 File Offset: 0x0009A0C1
		[XmlAttribute("NgaySua")]
		[Bindable(true)]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KnDangkyXn.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(KnDangkyXn.Columns.NgaySua, value);
			}
		}

		// Token: 0x1700100F RID: 4111
		// (get) Token: 0x06002883 RID: 10371 RVA: 0x0009BED8 File Offset: 0x0009A0D8
		// (set) Token: 0x06002884 RID: 10372 RVA: 0x0009BEF5 File Offset: 0x0009A0F5
		[Bindable(true)]
		[XmlAttribute("IpMaytao")]
		public string IpMaytao
		{
			get
			{
				return base.GetColumnValue<string>(KnDangkyXn.Columns.IpMaytao);
			}
			set
			{
				base.SetColumnValue(KnDangkyXn.Columns.IpMaytao, value);
			}
		}

		// Token: 0x17001010 RID: 4112
		// (get) Token: 0x06002885 RID: 10373 RVA: 0x0009BF08 File Offset: 0x0009A108
		// (set) Token: 0x06002886 RID: 10374 RVA: 0x0009BF25 File Offset: 0x0009A125
		[XmlAttribute("IpMaysua")]
		[Bindable(true)]
		public string IpMaysua
		{
			get
			{
				return base.GetColumnValue<string>(KnDangkyXn.Columns.IpMaysua);
			}
			set
			{
				base.SetColumnValue(KnDangkyXn.Columns.IpMaysua, value);
			}
		}

		// Token: 0x06002887 RID: 10375 RVA: 0x0009BF38 File Offset: 0x0009A138
		public static void Insert(string varMaDangky, long varIdKhachhang, DateTime varNgayDangky, byte? varTrakqTaiphong, byte? varTrakqFax, byte? varTrakqEmail, byte? varTrakqGuithu, byte? varKqQcvn, short? varTrangThai, byte? varUuTien, string varYeucauKhac, string varMotaThem, string varNguoiTao, DateTime? varNgayTao, string varNguoiSua, DateTime? varNgaySua, string varIpMaytao, string varIpMaysua)
		{
			KnDangkyXn knDangkyXn = new KnDangkyXn();
			knDangkyXn.MaDangky = varMaDangky;
			knDangkyXn.IdKhachhang = varIdKhachhang;
			knDangkyXn.NgayDangky = varNgayDangky;
			knDangkyXn.TrakqTaiphong = varTrakqTaiphong;
			knDangkyXn.TrakqFax = varTrakqFax;
			knDangkyXn.TrakqEmail = varTrakqEmail;
			knDangkyXn.TrakqGuithu = varTrakqGuithu;
			knDangkyXn.KqQcvn = varKqQcvn;
			knDangkyXn.TrangThai = varTrangThai;
			knDangkyXn.UuTien = varUuTien;
			knDangkyXn.YeucauKhac = varYeucauKhac;
			knDangkyXn.MotaThem = varMotaThem;
			knDangkyXn.NguoiTao = varNguoiTao;
			knDangkyXn.NgayTao = varNgayTao;
			knDangkyXn.NguoiSua = varNguoiSua;
			knDangkyXn.NgaySua = varNgaySua;
			knDangkyXn.IpMaytao = varIpMaytao;
			knDangkyXn.IpMaysua = varIpMaysua;
			if (HttpContext.Current != null)
			{
				knDangkyXn.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				knDangkyXn.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06002888 RID: 10376 RVA: 0x0009C02C File Offset: 0x0009A22C
		public static void Update(string varMaDangky, long varIdKhachhang, DateTime varNgayDangky, byte? varTrakqTaiphong, byte? varTrakqFax, byte? varTrakqEmail, byte? varTrakqGuithu, byte? varKqQcvn, short? varTrangThai, byte? varUuTien, string varYeucauKhac, string varMotaThem, string varNguoiTao, DateTime? varNgayTao, string varNguoiSua, DateTime? varNgaySua, string varIpMaytao, string varIpMaysua)
		{
			KnDangkyXn knDangkyXn = new KnDangkyXn();
			knDangkyXn.MaDangky = varMaDangky;
			knDangkyXn.IdKhachhang = varIdKhachhang;
			knDangkyXn.NgayDangky = varNgayDangky;
			knDangkyXn.TrakqTaiphong = varTrakqTaiphong;
			knDangkyXn.TrakqFax = varTrakqFax;
			knDangkyXn.TrakqEmail = varTrakqEmail;
			knDangkyXn.TrakqGuithu = varTrakqGuithu;
			knDangkyXn.KqQcvn = varKqQcvn;
			knDangkyXn.TrangThai = varTrangThai;
			knDangkyXn.UuTien = varUuTien;
			knDangkyXn.YeucauKhac = varYeucauKhac;
			knDangkyXn.MotaThem = varMotaThem;
			knDangkyXn.NguoiTao = varNguoiTao;
			knDangkyXn.NgayTao = varNgayTao;
			knDangkyXn.NguoiSua = varNguoiSua;
			knDangkyXn.NgaySua = varNgaySua;
			knDangkyXn.IpMaytao = varIpMaytao;
			knDangkyXn.IpMaysua = varIpMaysua;
			knDangkyXn.IsNew = false;
			if (HttpContext.Current != null)
			{
				knDangkyXn.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				knDangkyXn.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17001011 RID: 4113
		// (get) Token: 0x06002889 RID: 10377 RVA: 0x0009C128 File Offset: 0x0009A328
		public static TableSchema.TableColumn MaDangkyColumn
		{
			get
			{
				return KnDangkyXn.Schema.Columns[0];
			}
		}

		// Token: 0x17001012 RID: 4114
		// (get) Token: 0x0600288A RID: 10378 RVA: 0x0009C14C File Offset: 0x0009A34C
		public static TableSchema.TableColumn IdKhachhangColumn
		{
			get
			{
				return KnDangkyXn.Schema.Columns[1];
			}
		}

		// Token: 0x17001013 RID: 4115
		// (get) Token: 0x0600288B RID: 10379 RVA: 0x0009C170 File Offset: 0x0009A370
		public static TableSchema.TableColumn NgayDangkyColumn
		{
			get
			{
				return KnDangkyXn.Schema.Columns[2];
			}
		}

		// Token: 0x17001014 RID: 4116
		// (get) Token: 0x0600288C RID: 10380 RVA: 0x0009C194 File Offset: 0x0009A394
		public static TableSchema.TableColumn TrakqTaiphongColumn
		{
			get
			{
				return KnDangkyXn.Schema.Columns[3];
			}
		}

		// Token: 0x17001015 RID: 4117
		// (get) Token: 0x0600288D RID: 10381 RVA: 0x0009C1B8 File Offset: 0x0009A3B8
		public static TableSchema.TableColumn TrakqFaxColumn
		{
			get
			{
				return KnDangkyXn.Schema.Columns[4];
			}
		}

		// Token: 0x17001016 RID: 4118
		// (get) Token: 0x0600288E RID: 10382 RVA: 0x0009C1DC File Offset: 0x0009A3DC
		public static TableSchema.TableColumn TrakqEmailColumn
		{
			get
			{
				return KnDangkyXn.Schema.Columns[5];
			}
		}

		// Token: 0x17001017 RID: 4119
		// (get) Token: 0x0600288F RID: 10383 RVA: 0x0009C200 File Offset: 0x0009A400
		public static TableSchema.TableColumn TrakqGuithuColumn
		{
			get
			{
				return KnDangkyXn.Schema.Columns[6];
			}
		}

		// Token: 0x17001018 RID: 4120
		// (get) Token: 0x06002890 RID: 10384 RVA: 0x0009C224 File Offset: 0x0009A424
		public static TableSchema.TableColumn KqQcvnColumn
		{
			get
			{
				return KnDangkyXn.Schema.Columns[7];
			}
		}

		// Token: 0x17001019 RID: 4121
		// (get) Token: 0x06002891 RID: 10385 RVA: 0x0009C248 File Offset: 0x0009A448
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return KnDangkyXn.Schema.Columns[8];
			}
		}

		// Token: 0x1700101A RID: 4122
		// (get) Token: 0x06002892 RID: 10386 RVA: 0x0009C26C File Offset: 0x0009A46C
		public static TableSchema.TableColumn UuTienColumn
		{
			get
			{
				return KnDangkyXn.Schema.Columns[9];
			}
		}

		// Token: 0x1700101B RID: 4123
		// (get) Token: 0x06002893 RID: 10387 RVA: 0x0009C290 File Offset: 0x0009A490
		public static TableSchema.TableColumn YeucauKhacColumn
		{
			get
			{
				return KnDangkyXn.Schema.Columns[10];
			}
		}

		// Token: 0x1700101C RID: 4124
		// (get) Token: 0x06002894 RID: 10388 RVA: 0x0009C2B4 File Offset: 0x0009A4B4
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return KnDangkyXn.Schema.Columns[11];
			}
		}

		// Token: 0x1700101D RID: 4125
		// (get) Token: 0x06002895 RID: 10389 RVA: 0x0009C2D8 File Offset: 0x0009A4D8
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return KnDangkyXn.Schema.Columns[12];
			}
		}

		// Token: 0x1700101E RID: 4126
		// (get) Token: 0x06002896 RID: 10390 RVA: 0x0009C2FC File Offset: 0x0009A4FC
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return KnDangkyXn.Schema.Columns[13];
			}
		}

		// Token: 0x1700101F RID: 4127
		// (get) Token: 0x06002897 RID: 10391 RVA: 0x0009C320 File Offset: 0x0009A520
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return KnDangkyXn.Schema.Columns[14];
			}
		}

		// Token: 0x17001020 RID: 4128
		// (get) Token: 0x06002898 RID: 10392 RVA: 0x0009C344 File Offset: 0x0009A544
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return KnDangkyXn.Schema.Columns[15];
			}
		}

		// Token: 0x17001021 RID: 4129
		// (get) Token: 0x06002899 RID: 10393 RVA: 0x0009C368 File Offset: 0x0009A568
		public static TableSchema.TableColumn IpMaytaoColumn
		{
			get
			{
				return KnDangkyXn.Schema.Columns[16];
			}
		}

		// Token: 0x17001022 RID: 4130
		// (get) Token: 0x0600289A RID: 10394 RVA: 0x0009C38C File Offset: 0x0009A58C
		public static TableSchema.TableColumn IpMaysuaColumn
		{
			get
			{
				return KnDangkyXn.Schema.Columns[17];
			}
		}

		// Token: 0x0600289B RID: 10395 RVA: 0x0009C3B0 File Offset: 0x0009A5B0
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x0600289C RID: 10396 RVA: 0x0009C3C8 File Offset: 0x0009A5C8
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x0600289D RID: 10397 RVA: 0x0009C3E0 File Offset: 0x0009A5E0
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x0600289E RID: 10398 RVA: 0x0009C3E8 File Offset: 0x0009A5E8
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600289F RID: 10399 RVA: 0x0009C3F1 File Offset: 0x0009A5F1
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060028A0 RID: 10400 RVA: 0x0009C3FA File Offset: 0x0009A5FA
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060028A1 RID: 10401 RVA: 0x0009C404 File Offset: 0x0009A604
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060028A2 RID: 10402 RVA: 0x0009C41C File Offset: 0x0009A61C
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060028A3 RID: 10403 RVA: 0x0009C434 File Offset: 0x0009A634
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060028A4 RID: 10404 RVA: 0x0009C44C File Offset: 0x0009A64C
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060028A5 RID: 10405 RVA: 0x0009C464 File Offset: 0x0009A664
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060028A6 RID: 10406 RVA: 0x0009C47C File Offset: 0x0009A67C
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060028A7 RID: 10407 RVA: 0x0009C493 File Offset: 0x0009A693
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060028A8 RID: 10408 RVA: 0x0009C49B File Offset: 0x0009A69B
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060028A9 RID: 10409 RVA: 0x0009C4A3 File Offset: 0x0009A6A3
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060028AA RID: 10410 RVA: 0x0009C4AC File Offset: 0x0009A6AC
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060028AB RID: 10411 RVA: 0x0009C4C4 File Offset: 0x0009A6C4
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060028AC RID: 10412 RVA: 0x0009C4DC File Offset: 0x0009A6DC
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060028AD RID: 10413 RVA: 0x0009C4F4 File Offset: 0x0009A6F4
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060028AE RID: 10414 RVA: 0x0009C50B File Offset: 0x0009A70B
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060028AF RID: 10415 RVA: 0x0009C518 File Offset: 0x0009A718
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060028B0 RID: 10416 RVA: 0x0009C530 File Offset: 0x0009A730
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060028B1 RID: 10417 RVA: 0x0009C548 File Offset: 0x0009A748
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060028B2 RID: 10418 RVA: 0x0009C560 File Offset: 0x0009A760
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060028B3 RID: 10419 RVA: 0x0009C578 File Offset: 0x0009A778
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060028B4 RID: 10420 RVA: 0x0009C590 File Offset: 0x0009A790
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060028B5 RID: 10421 RVA: 0x0009C59C File Offset: 0x0009A79C
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060028B6 RID: 10422 RVA: 0x0009C5B3 File Offset: 0x0009A7B3
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060028B7 RID: 10423 RVA: 0x0009C5BC File Offset: 0x0009A7BC
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060028B8 RID: 10424 RVA: 0x0009C5C8 File Offset: 0x0009A7C8
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060028B9 RID: 10425 RVA: 0x0009C5DF File Offset: 0x0009A7DF
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060028BA RID: 10426 RVA: 0x0009C5E7 File Offset: 0x0009A7E7
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060028BB RID: 10427 RVA: 0x0009C5EF File Offset: 0x0009A7EF
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060028BC RID: 10428 RVA: 0x0009C5F8 File Offset: 0x0009A7F8
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060028BD RID: 10429 RVA: 0x0009C60F File Offset: 0x0009A80F
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x060028BE RID: 10430 RVA: 0x0009C618 File Offset: 0x0009A818
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060028BF RID: 10431 RVA: 0x0009C62F File Offset: 0x0009A82F
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x060028C0 RID: 10432 RVA: 0x0009C638 File Offset: 0x0009A838
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060028C1 RID: 10433 RVA: 0x0009C650 File Offset: 0x0009A850
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060028C2 RID: 10434 RVA: 0x0009C668 File Offset: 0x0009A868
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000128 RID: 296
		public struct Columns
		{
			// Token: 0x040008C3 RID: 2243
			public static string MaDangky = "ma_dangky";

			// Token: 0x040008C4 RID: 2244
			public static string IdKhachhang = "id_khachhang";

			// Token: 0x040008C5 RID: 2245
			public static string NgayDangky = "ngay_dangky";

			// Token: 0x040008C6 RID: 2246
			public static string TrakqTaiphong = "trakq_taiphong";

			// Token: 0x040008C7 RID: 2247
			public static string TrakqFax = "trakq_fax";

			// Token: 0x040008C8 RID: 2248
			public static string TrakqEmail = "trakq_email";

			// Token: 0x040008C9 RID: 2249
			public static string TrakqGuithu = "trakq_guithu";

			// Token: 0x040008CA RID: 2250
			public static string KqQcvn = "kq_qcvn";

			// Token: 0x040008CB RID: 2251
			public static string TrangThai = "trang_thai";

			// Token: 0x040008CC RID: 2252
			public static string UuTien = "uu_tien";

			// Token: 0x040008CD RID: 2253
			public static string YeucauKhac = "yeucau_khac";

			// Token: 0x040008CE RID: 2254
			public static string MotaThem = "mota_them";

			// Token: 0x040008CF RID: 2255
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x040008D0 RID: 2256
			public static string NgayTao = "ngay_tao";

			// Token: 0x040008D1 RID: 2257
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x040008D2 RID: 2258
			public static string NgaySua = "ngay_sua";

			// Token: 0x040008D3 RID: 2259
			public static string IpMaytao = "ip_maytao";

			// Token: 0x040008D4 RID: 2260
			public static string IpMaysua = "ip_maysua";
		}
	}
}
