using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200002B RID: 43
	[Serializable]
	public class DmucDichvucl : ActiveRecord<DmucDichvucl>, IActiveRecord, IRecordBase
	{
		// Token: 0x0600038F RID: 911 RVA: 0x0000C058 File Offset: 0x0000A258
		public DmucDichvucl()
		{
			DmucDichvucl.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06000390 RID: 912 RVA: 0x0000C077 File Offset: 0x0000A277
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06000391 RID: 913 RVA: 0x0000C084 File Offset: 0x0000A284
		public DmucDichvucl(bool useDatabaseDefaults)
		{
			DmucDichvucl.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06000392 RID: 914 RVA: 0x0000C0B6 File Offset: 0x0000A2B6
		public DmucDichvucl(object keyID)
		{
			DmucDichvucl.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06000393 RID: 915 RVA: 0x0000C0D6 File Offset: 0x0000A2D6
		public DmucDichvucl(string columnName, object columnValue)
		{
			DmucDichvucl.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06000394 RID: 916 RVA: 0x0000C0F7 File Offset: 0x0000A2F7
		protected static void SetSQLProps()
		{
			DmucDichvucl.GetTableSchema();
		}

		// Token: 0x06000395 RID: 917 RVA: 0x0000C100 File Offset: 0x0000A300
		public static Query CreateQuery()
		{
			return new Query(DmucDichvucl.Schema);
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x06000396 RID: 918 RVA: 0x0000C11C File Offset: 0x0000A31C
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<DmucDichvucl>.BaseSchema == null)
				{
					DmucDichvucl.SetSQLProps();
				}
				return RecordBase<DmucDichvucl>.BaseSchema;
			}
		}

		// Token: 0x06000397 RID: 919 RVA: 0x0000C148 File Offset: 0x0000A348
		private static void GetTableSchema()
		{
			if (!RecordBase<DmucDichvucl>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("dmuc_dichvucls", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_dichvu";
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
				tableColumn2.ColumnName = "id_loaidichvu";
				tableColumn2.DataType = DbType.String;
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
				tableColumn3.ColumnName = "ma_dichvu";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 20;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = true;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "ten_dichvu";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 100;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "don_gia";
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
				tableColumn6.ColumnName = "trang_thai";
				tableColumn6.DataType = DbType.Byte;
				tableColumn6.MaxLength = 0;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = false;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "dichvu_ktc";
				tableColumn7.DataType = DbType.Int16;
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
				tableColumn8.ColumnName = "stt_hthi";
				tableColumn8.DataType = DbType.Int16;
				tableColumn8.MaxLength = 0;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = false;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "hienthi_chitiet";
				tableColumn9.DataType = DbType.Byte;
				tableColumn9.MaxLength = 0;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "((1))";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "id_khoa_thuchien";
				tableColumn10.DataType = DbType.Int16;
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
				tableColumn11.ColumnName = "id_phong_thuchien";
				tableColumn11.DataType = DbType.Int16;
				tableColumn11.MaxLength = 0;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "chi_dan";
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
				tableColumn13.ColumnName = "nhom_baocao";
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
				tableColumn14.ColumnName = "nhom_in_cls";
				tableColumn14.DataType = DbType.String;
				tableColumn14.MaxLength = 20;
				tableColumn14.AutoIncrement = false;
				tableColumn14.IsNullable = true;
				tableColumn14.IsPrimaryKey = false;
				tableColumn14.IsForeignKey = false;
				tableColumn14.IsReadOnly = false;
				tableColumn14.DefaultSetting = "";
				tableColumn14.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn14);
				TableSchema.TableColumn tableColumn15 = new TableSchema.TableColumn(table);
				tableColumn15.ColumnName = "mota_them";
				tableColumn15.DataType = DbType.String;
				tableColumn15.MaxLength = 255;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = true;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				tableColumn15.DefaultSetting = "";
				tableColumn15.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn15);
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "nguoi_tao";
				tableColumn16.DataType = DbType.String;
				tableColumn16.MaxLength = 50;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = true;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				tableColumn16.DefaultSetting = "";
				tableColumn16.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "ngay_tao";
				tableColumn17.DataType = DbType.DateTime;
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
				tableColumn18.ColumnName = "nguoi_sua";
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
				TableSchema.TableColumn tableColumn19 = new TableSchema.TableColumn(table);
				tableColumn19.ColumnName = "ngay_sua";
				tableColumn19.DataType = DbType.DateTime;
				tableColumn19.MaxLength = 0;
				tableColumn19.AutoIncrement = false;
				tableColumn19.IsNullable = true;
				tableColumn19.IsPrimaryKey = false;
				tableColumn19.IsForeignKey = false;
				tableColumn19.IsReadOnly = false;
				tableColumn19.DefaultSetting = "";
				tableColumn19.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn19);
				TableSchema.TableColumn tableColumn20 = new TableSchema.TableColumn(table);
				tableColumn20.ColumnName = "id_vungkhaosat";
				tableColumn20.DataType = DbType.Int32;
				tableColumn20.MaxLength = 0;
				tableColumn20.AutoIncrement = false;
				tableColumn20.IsNullable = true;
				tableColumn20.IsPrimaryKey = false;
				tableColumn20.IsForeignKey = false;
				tableColumn20.IsReadOnly = false;
				tableColumn20.DefaultSetting = "";
				tableColumn20.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn20);
				TableSchema.TableColumn tableColumn21 = new TableSchema.TableColumn(table);
				tableColumn21.ColumnName = "thetich_toithieu";
				tableColumn21.DataType = DbType.Int32;
				tableColumn21.MaxLength = 0;
				tableColumn21.AutoIncrement = false;
				tableColumn21.IsNullable = true;
				tableColumn21.IsPrimaryKey = false;
				tableColumn21.IsForeignKey = false;
				tableColumn21.IsReadOnly = false;
				tableColumn21.DefaultSetting = "";
				tableColumn21.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn21);
				TableSchema.TableColumn tableColumn22 = new TableSchema.TableColumn(table);
				tableColumn22.ColumnName = "tinhthetich_theochitieu";
				tableColumn22.DataType = DbType.Byte;
				tableColumn22.MaxLength = 0;
				tableColumn22.AutoIncrement = false;
				tableColumn22.IsNullable = true;
				tableColumn22.IsPrimaryKey = false;
				tableColumn22.IsForeignKey = false;
				tableColumn22.IsReadOnly = false;
				tableColumn22.DefaultSetting = "";
				tableColumn22.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn22);
				TableSchema.TableColumn tableColumn23 = new TableSchema.TableColumn(table);
				tableColumn23.ColumnName = "ma_donvichitieu";
				tableColumn23.DataType = DbType.String;
				tableColumn23.MaxLength = 20;
				tableColumn23.AutoIncrement = false;
				tableColumn23.IsNullable = true;
				tableColumn23.IsPrimaryKey = false;
				tableColumn23.IsForeignKey = false;
				tableColumn23.IsReadOnly = false;
				tableColumn23.DefaultSetting = "";
				tableColumn23.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn23);
				TableSchema.TableColumn tableColumn24 = new TableSchema.TableColumn(table);
				tableColumn24.ColumnName = "co_sosanh";
				tableColumn24.DataType = DbType.Byte;
				tableColumn24.MaxLength = 0;
				tableColumn24.AutoIncrement = false;
				tableColumn24.IsNullable = true;
				tableColumn24.IsPrimaryKey = false;
				tableColumn24.IsForeignKey = false;
				tableColumn24.IsReadOnly = false;
				tableColumn24.DefaultSetting = "";
				tableColumn24.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn24);
				TableSchema.TableColumn tableColumn25 = new TableSchema.TableColumn(table);
				tableColumn25.ColumnName = "ma_quychuan_sosanh";
				tableColumn25.DataType = DbType.String;
				tableColumn25.MaxLength = 20;
				tableColumn25.AutoIncrement = false;
				tableColumn25.IsNullable = true;
				tableColumn25.IsPrimaryKey = false;
				tableColumn25.IsForeignKey = false;
				tableColumn25.IsReadOnly = false;
				tableColumn25.DefaultSetting = "";
				tableColumn25.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn25);
				TableSchema.TableColumn tableColumn26 = new TableSchema.TableColumn(table);
				tableColumn26.ColumnName = "songay_traketqua";
				tableColumn26.DataType = DbType.Byte;
				tableColumn26.MaxLength = 0;
				tableColumn26.AutoIncrement = false;
				tableColumn26.IsNullable = true;
				tableColumn26.IsPrimaryKey = false;
				tableColumn26.IsForeignKey = false;
				tableColumn26.IsReadOnly = false;
				tableColumn26.DefaultSetting = "";
				tableColumn26.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn26);
				TableSchema.TableColumn tableColumn27 = new TableSchema.TableColumn(table);
				tableColumn27.ColumnName = "ma_bhyt";
				tableColumn27.DataType = DbType.String;
				tableColumn27.MaxLength = 20;
				tableColumn27.AutoIncrement = false;
				tableColumn27.IsNullable = true;
				tableColumn27.IsPrimaryKey = false;
				tableColumn27.IsForeignKey = false;
				tableColumn27.IsReadOnly = false;
				tableColumn27.DefaultSetting = "";
				tableColumn27.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn27);
				TableSchema.TableColumn tableColumn28 = new TableSchema.TableColumn(table);
				tableColumn28.ColumnName = "ten_bhyt";
				tableColumn28.DataType = DbType.String;
				tableColumn28.MaxLength = 100;
				tableColumn28.AutoIncrement = false;
				tableColumn28.IsNullable = true;
				tableColumn28.IsPrimaryKey = false;
				tableColumn28.IsForeignKey = false;
				tableColumn28.IsReadOnly = false;
				tableColumn28.DefaultSetting = "";
				tableColumn28.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn28);
				TableSchema.TableColumn tableColumn29 = new TableSchema.TableColumn(table);
				tableColumn29.ColumnName = "nhom_inphoiBHYT";
				tableColumn29.DataType = DbType.String;
				tableColumn29.MaxLength = 20;
				tableColumn29.AutoIncrement = false;
				tableColumn29.IsNullable = true;
				tableColumn29.IsPrimaryKey = false;
				tableColumn29.IsForeignKey = false;
				tableColumn29.IsReadOnly = false;
				tableColumn29.DefaultSetting = "";
				tableColumn29.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn29);
				TableSchema.TableColumn tableColumn30 = new TableSchema.TableColumn(table);
				tableColumn30.ColumnName = "la_dvu_kiemnghiem";
				tableColumn30.DataType = DbType.Byte;
				tableColumn30.MaxLength = 0;
				tableColumn30.AutoIncrement = false;
				tableColumn30.IsNullable = true;
				tableColumn30.IsPrimaryKey = false;
				tableColumn30.IsForeignKey = false;
				tableColumn30.IsReadOnly = false;
				tableColumn30.DefaultSetting = "";
				tableColumn30.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn30);
				RecordBase<DmucDichvucl>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("dmuc_dichvucls", table);
			}
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x06000398 RID: 920 RVA: 0x0000D044 File Offset: 0x0000B244
		// (set) Token: 0x06000399 RID: 921 RVA: 0x0000D061 File Offset: 0x0000B261
		[Bindable(true)]
		[XmlAttribute("IdDichvu")]
		public short IdDichvu
		{
			get
			{
				return base.GetColumnValue<short>(DmucDichvucl.Columns.IdDichvu);
			}
			set
			{
				base.SetColumnValue(DmucDichvucl.Columns.IdDichvu, value);
			}
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x0600039A RID: 922 RVA: 0x0000D078 File Offset: 0x0000B278
		// (set) Token: 0x0600039B RID: 923 RVA: 0x0000D095 File Offset: 0x0000B295
		[XmlAttribute("IdLoaidichvu")]
		[Bindable(true)]
		public string IdLoaidichvu
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvucl.Columns.IdLoaidichvu);
			}
			set
			{
				base.SetColumnValue(DmucDichvucl.Columns.IdLoaidichvu, value);
			}
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x0600039C RID: 924 RVA: 0x0000D0A8 File Offset: 0x0000B2A8
		// (set) Token: 0x0600039D RID: 925 RVA: 0x0000D0C5 File Offset: 0x0000B2C5
		[XmlAttribute("MaDichvu")]
		[Bindable(true)]
		public string MaDichvu
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvucl.Columns.MaDichvu);
			}
			set
			{
				base.SetColumnValue(DmucDichvucl.Columns.MaDichvu, value);
			}
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x0600039E RID: 926 RVA: 0x0000D0D8 File Offset: 0x0000B2D8
		// (set) Token: 0x0600039F RID: 927 RVA: 0x0000D0F5 File Offset: 0x0000B2F5
		[Bindable(true)]
		[XmlAttribute("TenDichvu")]
		public string TenDichvu
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvucl.Columns.TenDichvu);
			}
			set
			{
				base.SetColumnValue(DmucDichvucl.Columns.TenDichvu, value);
			}
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x060003A0 RID: 928 RVA: 0x0000D108 File Offset: 0x0000B308
		// (set) Token: 0x060003A1 RID: 929 RVA: 0x0000D125 File Offset: 0x0000B325
		[XmlAttribute("DonGia")]
		[Bindable(true)]
		public decimal DonGia
		{
			get
			{
				return base.GetColumnValue<decimal>(DmucDichvucl.Columns.DonGia);
			}
			set
			{
				base.SetColumnValue(DmucDichvucl.Columns.DonGia, value);
			}
		}

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x060003A2 RID: 930 RVA: 0x0000D13C File Offset: 0x0000B33C
		// (set) Token: 0x060003A3 RID: 931 RVA: 0x0000D159 File Offset: 0x0000B359
		[XmlAttribute("TrangThai")]
		[Bindable(true)]
		public byte TrangThai
		{
			get
			{
				return base.GetColumnValue<byte>(DmucDichvucl.Columns.TrangThai);
			}
			set
			{
				base.SetColumnValue(DmucDichvucl.Columns.TrangThai, value);
			}
		}

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x060003A4 RID: 932 RVA: 0x0000D170 File Offset: 0x0000B370
		// (set) Token: 0x060003A5 RID: 933 RVA: 0x0000D18D File Offset: 0x0000B38D
		[Bindable(true)]
		[XmlAttribute("DichvuKtc")]
		public short? DichvuKtc
		{
			get
			{
				return base.GetColumnValue<short?>(DmucDichvucl.Columns.DichvuKtc);
			}
			set
			{
				base.SetColumnValue(DmucDichvucl.Columns.DichvuKtc, value);
			}
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x060003A6 RID: 934 RVA: 0x0000D1A4 File Offset: 0x0000B3A4
		// (set) Token: 0x060003A7 RID: 935 RVA: 0x0000D1C1 File Offset: 0x0000B3C1
		[Bindable(true)]
		[XmlAttribute("SttHthi")]
		public short SttHthi
		{
			get
			{
				return base.GetColumnValue<short>(DmucDichvucl.Columns.SttHthi);
			}
			set
			{
				base.SetColumnValue(DmucDichvucl.Columns.SttHthi, value);
			}
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x060003A8 RID: 936 RVA: 0x0000D1D8 File Offset: 0x0000B3D8
		// (set) Token: 0x060003A9 RID: 937 RVA: 0x0000D1F5 File Offset: 0x0000B3F5
		[XmlAttribute("HienthiChitiet")]
		[Bindable(true)]
		public byte? HienthiChitiet
		{
			get
			{
				return base.GetColumnValue<byte?>(DmucDichvucl.Columns.HienthiChitiet);
			}
			set
			{
				base.SetColumnValue(DmucDichvucl.Columns.HienthiChitiet, value);
			}
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x060003AA RID: 938 RVA: 0x0000D20C File Offset: 0x0000B40C
		// (set) Token: 0x060003AB RID: 939 RVA: 0x0000D229 File Offset: 0x0000B429
		[Bindable(true)]
		[XmlAttribute("IdKhoaThuchien")]
		public short? IdKhoaThuchien
		{
			get
			{
				return base.GetColumnValue<short?>(DmucDichvucl.Columns.IdKhoaThuchien);
			}
			set
			{
				base.SetColumnValue(DmucDichvucl.Columns.IdKhoaThuchien, value);
			}
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x060003AC RID: 940 RVA: 0x0000D240 File Offset: 0x0000B440
		// (set) Token: 0x060003AD RID: 941 RVA: 0x0000D25D File Offset: 0x0000B45D
		[Bindable(true)]
		[XmlAttribute("IdPhongThuchien")]
		public short? IdPhongThuchien
		{
			get
			{
				return base.GetColumnValue<short?>(DmucDichvucl.Columns.IdPhongThuchien);
			}
			set
			{
				base.SetColumnValue(DmucDichvucl.Columns.IdPhongThuchien, value);
			}
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x060003AE RID: 942 RVA: 0x0000D274 File Offset: 0x0000B474
		// (set) Token: 0x060003AF RID: 943 RVA: 0x0000D291 File Offset: 0x0000B491
		[XmlAttribute("ChiDan")]
		[Bindable(true)]
		public string ChiDan
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvucl.Columns.ChiDan);
			}
			set
			{
				base.SetColumnValue(DmucDichvucl.Columns.ChiDan, value);
			}
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x060003B0 RID: 944 RVA: 0x0000D2A4 File Offset: 0x0000B4A4
		// (set) Token: 0x060003B1 RID: 945 RVA: 0x0000D2C1 File Offset: 0x0000B4C1
		[Bindable(true)]
		[XmlAttribute("NhomBaocao")]
		public string NhomBaocao
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvucl.Columns.NhomBaocao);
			}
			set
			{
				base.SetColumnValue(DmucDichvucl.Columns.NhomBaocao, value);
			}
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x060003B2 RID: 946 RVA: 0x0000D2D4 File Offset: 0x0000B4D4
		// (set) Token: 0x060003B3 RID: 947 RVA: 0x0000D2F1 File Offset: 0x0000B4F1
		[Bindable(true)]
		[XmlAttribute("NhomInCls")]
		public string NhomInCls
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvucl.Columns.NhomInCls);
			}
			set
			{
				base.SetColumnValue(DmucDichvucl.Columns.NhomInCls, value);
			}
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x060003B4 RID: 948 RVA: 0x0000D304 File Offset: 0x0000B504
		// (set) Token: 0x060003B5 RID: 949 RVA: 0x0000D321 File Offset: 0x0000B521
		[XmlAttribute("MotaThem")]
		[Bindable(true)]
		public string MotaThem
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvucl.Columns.MotaThem);
			}
			set
			{
				base.SetColumnValue(DmucDichvucl.Columns.MotaThem, value);
			}
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x060003B6 RID: 950 RVA: 0x0000D334 File Offset: 0x0000B534
		// (set) Token: 0x060003B7 RID: 951 RVA: 0x0000D351 File Offset: 0x0000B551
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvucl.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(DmucDichvucl.Columns.NguoiTao, value);
			}
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x060003B8 RID: 952 RVA: 0x0000D364 File Offset: 0x0000B564
		// (set) Token: 0x060003B9 RID: 953 RVA: 0x0000D381 File Offset: 0x0000B581
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
		public DateTime? NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(DmucDichvucl.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(DmucDichvucl.Columns.NgayTao, value);
			}
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x060003BA RID: 954 RVA: 0x0000D398 File Offset: 0x0000B598
		// (set) Token: 0x060003BB RID: 955 RVA: 0x0000D3B5 File Offset: 0x0000B5B5
		[XmlAttribute("NguoiSua")]
		[Bindable(true)]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvucl.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(DmucDichvucl.Columns.NguoiSua, value);
			}
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x060003BC RID: 956 RVA: 0x0000D3C8 File Offset: 0x0000B5C8
		// (set) Token: 0x060003BD RID: 957 RVA: 0x0000D3E5 File Offset: 0x0000B5E5
		[XmlAttribute("NgaySua")]
		[Bindable(true)]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(DmucDichvucl.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(DmucDichvucl.Columns.NgaySua, value);
			}
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x060003BE RID: 958 RVA: 0x0000D3FC File Offset: 0x0000B5FC
		// (set) Token: 0x060003BF RID: 959 RVA: 0x0000D419 File Offset: 0x0000B619
		[XmlAttribute("IdVungkhaosat")]
		[Bindable(true)]
		public int? IdVungkhaosat
		{
			get
			{
				return base.GetColumnValue<int?>(DmucDichvucl.Columns.IdVungkhaosat);
			}
			set
			{
				base.SetColumnValue(DmucDichvucl.Columns.IdVungkhaosat, value);
			}
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x060003C0 RID: 960 RVA: 0x0000D430 File Offset: 0x0000B630
		// (set) Token: 0x060003C1 RID: 961 RVA: 0x0000D44D File Offset: 0x0000B64D
		[Bindable(true)]
		[XmlAttribute("ThetichToithieu")]
		public int? ThetichToithieu
		{
			get
			{
				return base.GetColumnValue<int?>(DmucDichvucl.Columns.ThetichToithieu);
			}
			set
			{
				base.SetColumnValue(DmucDichvucl.Columns.ThetichToithieu, value);
			}
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x060003C2 RID: 962 RVA: 0x0000D464 File Offset: 0x0000B664
		// (set) Token: 0x060003C3 RID: 963 RVA: 0x0000D481 File Offset: 0x0000B681
		[Bindable(true)]
		[XmlAttribute("TinhthetichTheochitieu")]
		public byte? TinhthetichTheochitieu
		{
			get
			{
				return base.GetColumnValue<byte?>(DmucDichvucl.Columns.TinhthetichTheochitieu);
			}
			set
			{
				base.SetColumnValue(DmucDichvucl.Columns.TinhthetichTheochitieu, value);
			}
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x060003C4 RID: 964 RVA: 0x0000D498 File Offset: 0x0000B698
		// (set) Token: 0x060003C5 RID: 965 RVA: 0x0000D4B5 File Offset: 0x0000B6B5
		[XmlAttribute("MaDonvichitieu")]
		[Bindable(true)]
		public string MaDonvichitieu
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvucl.Columns.MaDonvichitieu);
			}
			set
			{
				base.SetColumnValue(DmucDichvucl.Columns.MaDonvichitieu, value);
			}
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x060003C6 RID: 966 RVA: 0x0000D4C8 File Offset: 0x0000B6C8
		// (set) Token: 0x060003C7 RID: 967 RVA: 0x0000D4E5 File Offset: 0x0000B6E5
		[XmlAttribute("CoSosanh")]
		[Bindable(true)]
		public byte? CoSosanh
		{
			get
			{
				return base.GetColumnValue<byte?>(DmucDichvucl.Columns.CoSosanh);
			}
			set
			{
				base.SetColumnValue(DmucDichvucl.Columns.CoSosanh, value);
			}
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x060003C8 RID: 968 RVA: 0x0000D4FC File Offset: 0x0000B6FC
		// (set) Token: 0x060003C9 RID: 969 RVA: 0x0000D519 File Offset: 0x0000B719
		[Bindable(true)]
		[XmlAttribute("MaQuychuanSosanh")]
		public string MaQuychuanSosanh
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvucl.Columns.MaQuychuanSosanh);
			}
			set
			{
				base.SetColumnValue(DmucDichvucl.Columns.MaQuychuanSosanh, value);
			}
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x060003CA RID: 970 RVA: 0x0000D52C File Offset: 0x0000B72C
		// (set) Token: 0x060003CB RID: 971 RVA: 0x0000D549 File Offset: 0x0000B749
		[XmlAttribute("SongayTraketqua")]
		[Bindable(true)]
		public byte? SongayTraketqua
		{
			get
			{
				return base.GetColumnValue<byte?>(DmucDichvucl.Columns.SongayTraketqua);
			}
			set
			{
				base.SetColumnValue(DmucDichvucl.Columns.SongayTraketqua, value);
			}
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x060003CC RID: 972 RVA: 0x0000D560 File Offset: 0x0000B760
		// (set) Token: 0x060003CD RID: 973 RVA: 0x0000D57D File Offset: 0x0000B77D
		[Bindable(true)]
		[XmlAttribute("MaBhyt")]
		public string MaBhyt
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvucl.Columns.MaBhyt);
			}
			set
			{
				base.SetColumnValue(DmucDichvucl.Columns.MaBhyt, value);
			}
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x060003CE RID: 974 RVA: 0x0000D590 File Offset: 0x0000B790
		// (set) Token: 0x060003CF RID: 975 RVA: 0x0000D5AD File Offset: 0x0000B7AD
		[XmlAttribute("TenBhyt")]
		[Bindable(true)]
		public string TenBhyt
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvucl.Columns.TenBhyt);
			}
			set
			{
				base.SetColumnValue(DmucDichvucl.Columns.TenBhyt, value);
			}
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x060003D0 RID: 976 RVA: 0x0000D5C0 File Offset: 0x0000B7C0
		// (set) Token: 0x060003D1 RID: 977 RVA: 0x0000D5DD File Offset: 0x0000B7DD
		[XmlAttribute("NhomInphoiBHYT")]
		[Bindable(true)]
		public string NhomInphoiBHYT
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvucl.Columns.NhomInphoiBHYT);
			}
			set
			{
				base.SetColumnValue(DmucDichvucl.Columns.NhomInphoiBHYT, value);
			}
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x060003D2 RID: 978 RVA: 0x0000D5F0 File Offset: 0x0000B7F0
		// (set) Token: 0x060003D3 RID: 979 RVA: 0x0000D60D File Offset: 0x0000B80D
		[XmlAttribute("LaDvuKiemnghiem")]
		[Bindable(true)]
		public byte? LaDvuKiemnghiem
		{
			get
			{
				return base.GetColumnValue<byte?>(DmucDichvucl.Columns.LaDvuKiemnghiem);
			}
			set
			{
				base.SetColumnValue(DmucDichvucl.Columns.LaDvuKiemnghiem, value);
			}
		}

		// Token: 0x060003D4 RID: 980 RVA: 0x0000D624 File Offset: 0x0000B824
		public static void Insert(string varIdLoaidichvu, string varMaDichvu, string varTenDichvu, decimal varDonGia, byte varTrangThai, short? varDichvuKtc, short varSttHthi, byte? varHienthiChitiet, short? varIdKhoaThuchien, short? varIdPhongThuchien, string varChiDan, string varNhomBaocao, string varNhomInCls, string varMotaThem, string varNguoiTao, DateTime? varNgayTao, string varNguoiSua, DateTime? varNgaySua, int? varIdVungkhaosat, int? varThetichToithieu, byte? varTinhthetichTheochitieu, string varMaDonvichitieu, byte? varCoSosanh, string varMaQuychuanSosanh, byte? varSongayTraketqua, string varMaBhyt, string varTenBhyt, string varNhomInphoiBHYT, byte? varLaDvuKiemnghiem)
		{
			DmucDichvucl dmucDichvucl = new DmucDichvucl();
			dmucDichvucl.IdLoaidichvu = varIdLoaidichvu;
			dmucDichvucl.MaDichvu = varMaDichvu;
			dmucDichvucl.TenDichvu = varTenDichvu;
			dmucDichvucl.DonGia = varDonGia;
			dmucDichvucl.TrangThai = varTrangThai;
			dmucDichvucl.DichvuKtc = varDichvuKtc;
			dmucDichvucl.SttHthi = varSttHthi;
			dmucDichvucl.HienthiChitiet = varHienthiChitiet;
			dmucDichvucl.IdKhoaThuchien = varIdKhoaThuchien;
			dmucDichvucl.IdPhongThuchien = varIdPhongThuchien;
			dmucDichvucl.ChiDan = varChiDan;
			dmucDichvucl.NhomBaocao = varNhomBaocao;
			dmucDichvucl.NhomInCls = varNhomInCls;
			dmucDichvucl.MotaThem = varMotaThem;
			dmucDichvucl.NguoiTao = varNguoiTao;
			dmucDichvucl.NgayTao = varNgayTao;
			dmucDichvucl.NguoiSua = varNguoiSua;
			dmucDichvucl.NgaySua = varNgaySua;
			dmucDichvucl.IdVungkhaosat = varIdVungkhaosat;
			dmucDichvucl.ThetichToithieu = varThetichToithieu;
			dmucDichvucl.TinhthetichTheochitieu = varTinhthetichTheochitieu;
			dmucDichvucl.MaDonvichitieu = varMaDonvichitieu;
			dmucDichvucl.CoSosanh = varCoSosanh;
			dmucDichvucl.MaQuychuanSosanh = varMaQuychuanSosanh;
			dmucDichvucl.SongayTraketqua = varSongayTraketqua;
			dmucDichvucl.MaBhyt = varMaBhyt;
			dmucDichvucl.TenBhyt = varTenBhyt;
			dmucDichvucl.NhomInphoiBHYT = varNhomInphoiBHYT;
			dmucDichvucl.LaDvuKiemnghiem = varLaDvuKiemnghiem;
			if (HttpContext.Current != null)
			{
				dmucDichvucl.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucDichvucl.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x0000D778 File Offset: 0x0000B978
		public static void Update(short varIdDichvu, string varIdLoaidichvu, string varMaDichvu, string varTenDichvu, decimal varDonGia, byte varTrangThai, short? varDichvuKtc, short varSttHthi, byte? varHienthiChitiet, short? varIdKhoaThuchien, short? varIdPhongThuchien, string varChiDan, string varNhomBaocao, string varNhomInCls, string varMotaThem, string varNguoiTao, DateTime? varNgayTao, string varNguoiSua, DateTime? varNgaySua, int? varIdVungkhaosat, int? varThetichToithieu, byte? varTinhthetichTheochitieu, string varMaDonvichitieu, byte? varCoSosanh, string varMaQuychuanSosanh, byte? varSongayTraketqua, string varMaBhyt, string varTenBhyt, string varNhomInphoiBHYT, byte? varLaDvuKiemnghiem)
		{
			DmucDichvucl dmucDichvucl = new DmucDichvucl();
			dmucDichvucl.IdDichvu = varIdDichvu;
			dmucDichvucl.IdLoaidichvu = varIdLoaidichvu;
			dmucDichvucl.MaDichvu = varMaDichvu;
			dmucDichvucl.TenDichvu = varTenDichvu;
			dmucDichvucl.DonGia = varDonGia;
			dmucDichvucl.TrangThai = varTrangThai;
			dmucDichvucl.DichvuKtc = varDichvuKtc;
			dmucDichvucl.SttHthi = varSttHthi;
			dmucDichvucl.HienthiChitiet = varHienthiChitiet;
			dmucDichvucl.IdKhoaThuchien = varIdKhoaThuchien;
			dmucDichvucl.IdPhongThuchien = varIdPhongThuchien;
			dmucDichvucl.ChiDan = varChiDan;
			dmucDichvucl.NhomBaocao = varNhomBaocao;
			dmucDichvucl.NhomInCls = varNhomInCls;
			dmucDichvucl.MotaThem = varMotaThem;
			dmucDichvucl.NguoiTao = varNguoiTao;
			dmucDichvucl.NgayTao = varNgayTao;
			dmucDichvucl.NguoiSua = varNguoiSua;
			dmucDichvucl.NgaySua = varNgaySua;
			dmucDichvucl.IdVungkhaosat = varIdVungkhaosat;
			dmucDichvucl.ThetichToithieu = varThetichToithieu;
			dmucDichvucl.TinhthetichTheochitieu = varTinhthetichTheochitieu;
			dmucDichvucl.MaDonvichitieu = varMaDonvichitieu;
			dmucDichvucl.CoSosanh = varCoSosanh;
			dmucDichvucl.MaQuychuanSosanh = varMaQuychuanSosanh;
			dmucDichvucl.SongayTraketqua = varSongayTraketqua;
			dmucDichvucl.MaBhyt = varMaBhyt;
			dmucDichvucl.TenBhyt = varTenBhyt;
			dmucDichvucl.NhomInphoiBHYT = varNhomInphoiBHYT;
			dmucDichvucl.LaDvuKiemnghiem = varLaDvuKiemnghiem;
			dmucDichvucl.IsNew = false;
			if (HttpContext.Current != null)
			{
				dmucDichvucl.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucDichvucl.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x060003D6 RID: 982 RVA: 0x0000D8E0 File Offset: 0x0000BAE0
		public static TableSchema.TableColumn IdDichvuColumn
		{
			get
			{
				return DmucDichvucl.Schema.Columns[0];
			}
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x060003D7 RID: 983 RVA: 0x0000D904 File Offset: 0x0000BB04
		public static TableSchema.TableColumn IdLoaidichvuColumn
		{
			get
			{
				return DmucDichvucl.Schema.Columns[1];
			}
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x060003D8 RID: 984 RVA: 0x0000D928 File Offset: 0x0000BB28
		public static TableSchema.TableColumn MaDichvuColumn
		{
			get
			{
				return DmucDichvucl.Schema.Columns[2];
			}
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x060003D9 RID: 985 RVA: 0x0000D94C File Offset: 0x0000BB4C
		public static TableSchema.TableColumn TenDichvuColumn
		{
			get
			{
				return DmucDichvucl.Schema.Columns[3];
			}
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x060003DA RID: 986 RVA: 0x0000D970 File Offset: 0x0000BB70
		public static TableSchema.TableColumn DonGiaColumn
		{
			get
			{
				return DmucDichvucl.Schema.Columns[4];
			}
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x060003DB RID: 987 RVA: 0x0000D994 File Offset: 0x0000BB94
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return DmucDichvucl.Schema.Columns[5];
			}
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x060003DC RID: 988 RVA: 0x0000D9B8 File Offset: 0x0000BBB8
		public static TableSchema.TableColumn DichvuKtcColumn
		{
			get
			{
				return DmucDichvucl.Schema.Columns[6];
			}
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x060003DD RID: 989 RVA: 0x0000D9DC File Offset: 0x0000BBDC
		public static TableSchema.TableColumn SttHthiColumn
		{
			get
			{
				return DmucDichvucl.Schema.Columns[7];
			}
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x060003DE RID: 990 RVA: 0x0000DA00 File Offset: 0x0000BC00
		public static TableSchema.TableColumn HienthiChitietColumn
		{
			get
			{
				return DmucDichvucl.Schema.Columns[8];
			}
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x060003DF RID: 991 RVA: 0x0000DA24 File Offset: 0x0000BC24
		public static TableSchema.TableColumn IdKhoaThuchienColumn
		{
			get
			{
				return DmucDichvucl.Schema.Columns[9];
			}
		}

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x060003E0 RID: 992 RVA: 0x0000DA48 File Offset: 0x0000BC48
		public static TableSchema.TableColumn IdPhongThuchienColumn
		{
			get
			{
				return DmucDichvucl.Schema.Columns[10];
			}
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x060003E1 RID: 993 RVA: 0x0000DA6C File Offset: 0x0000BC6C
		public static TableSchema.TableColumn ChiDanColumn
		{
			get
			{
				return DmucDichvucl.Schema.Columns[11];
			}
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x060003E2 RID: 994 RVA: 0x0000DA90 File Offset: 0x0000BC90
		public static TableSchema.TableColumn NhomBaocaoColumn
		{
			get
			{
				return DmucDichvucl.Schema.Columns[12];
			}
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x060003E3 RID: 995 RVA: 0x0000DAB4 File Offset: 0x0000BCB4
		public static TableSchema.TableColumn NhomInClsColumn
		{
			get
			{
				return DmucDichvucl.Schema.Columns[13];
			}
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x060003E4 RID: 996 RVA: 0x0000DAD8 File Offset: 0x0000BCD8
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return DmucDichvucl.Schema.Columns[14];
			}
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x060003E5 RID: 997 RVA: 0x0000DAFC File Offset: 0x0000BCFC
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return DmucDichvucl.Schema.Columns[15];
			}
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x060003E6 RID: 998 RVA: 0x0000DB20 File Offset: 0x0000BD20
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return DmucDichvucl.Schema.Columns[16];
			}
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x060003E7 RID: 999 RVA: 0x0000DB44 File Offset: 0x0000BD44
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return DmucDichvucl.Schema.Columns[17];
			}
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x060003E8 RID: 1000 RVA: 0x0000DB68 File Offset: 0x0000BD68
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return DmucDichvucl.Schema.Columns[18];
			}
		}

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x060003E9 RID: 1001 RVA: 0x0000DB8C File Offset: 0x0000BD8C
		public static TableSchema.TableColumn IdVungkhaosatColumn
		{
			get
			{
				return DmucDichvucl.Schema.Columns[19];
			}
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x060003EA RID: 1002 RVA: 0x0000DBB0 File Offset: 0x0000BDB0
		public static TableSchema.TableColumn ThetichToithieuColumn
		{
			get
			{
				return DmucDichvucl.Schema.Columns[20];
			}
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x060003EB RID: 1003 RVA: 0x0000DBD4 File Offset: 0x0000BDD4
		public static TableSchema.TableColumn TinhthetichTheochitieuColumn
		{
			get
			{
				return DmucDichvucl.Schema.Columns[21];
			}
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x060003EC RID: 1004 RVA: 0x0000DBF8 File Offset: 0x0000BDF8
		public static TableSchema.TableColumn MaDonvichitieuColumn
		{
			get
			{
				return DmucDichvucl.Schema.Columns[22];
			}
		}

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x060003ED RID: 1005 RVA: 0x0000DC1C File Offset: 0x0000BE1C
		public static TableSchema.TableColumn CoSosanhColumn
		{
			get
			{
				return DmucDichvucl.Schema.Columns[23];
			}
		}

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x060003EE RID: 1006 RVA: 0x0000DC40 File Offset: 0x0000BE40
		public static TableSchema.TableColumn MaQuychuanSosanhColumn
		{
			get
			{
				return DmucDichvucl.Schema.Columns[24];
			}
		}

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x060003EF RID: 1007 RVA: 0x0000DC64 File Offset: 0x0000BE64
		public static TableSchema.TableColumn SongayTraketquaColumn
		{
			get
			{
				return DmucDichvucl.Schema.Columns[25];
			}
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x060003F0 RID: 1008 RVA: 0x0000DC88 File Offset: 0x0000BE88
		public static TableSchema.TableColumn MaBhytColumn
		{
			get
			{
				return DmucDichvucl.Schema.Columns[26];
			}
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x060003F1 RID: 1009 RVA: 0x0000DCAC File Offset: 0x0000BEAC
		public static TableSchema.TableColumn TenBhytColumn
		{
			get
			{
				return DmucDichvucl.Schema.Columns[27];
			}
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x060003F2 RID: 1010 RVA: 0x0000DCD0 File Offset: 0x0000BED0
		public static TableSchema.TableColumn NhomInphoiBHYTColumn
		{
			get
			{
				return DmucDichvucl.Schema.Columns[28];
			}
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x060003F3 RID: 1011 RVA: 0x0000DCF4 File Offset: 0x0000BEF4
		public static TableSchema.TableColumn LaDvuKiemnghiemColumn
		{
			get
			{
				return DmucDichvucl.Schema.Columns[29];
			}
		}

		// Token: 0x060003F4 RID: 1012 RVA: 0x0000DD18 File Offset: 0x0000BF18
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x0000DD30 File Offset: 0x0000BF30
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x0000DD48 File Offset: 0x0000BF48
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x0000DD50 File Offset: 0x0000BF50
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x0000DD59 File Offset: 0x0000BF59
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060003F9 RID: 1017 RVA: 0x0000DD62 File Offset: 0x0000BF62
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x0000DD6C File Offset: 0x0000BF6C
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x0000DD84 File Offset: 0x0000BF84
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x0000DD9C File Offset: 0x0000BF9C
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x0000DDB4 File Offset: 0x0000BFB4
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x0000DDCC File Offset: 0x0000BFCC
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x0000DDE4 File Offset: 0x0000BFE4
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x0000DDFB File Offset: 0x0000BFFB
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x0000DE03 File Offset: 0x0000C003
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x0000DE0B File Offset: 0x0000C00B
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x0000DE14 File Offset: 0x0000C014
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x0000DE2C File Offset: 0x0000C02C
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x0000DE44 File Offset: 0x0000C044
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x0000DE5C File Offset: 0x0000C05C
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x0000DE73 File Offset: 0x0000C073
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06000408 RID: 1032 RVA: 0x0000DE80 File Offset: 0x0000C080
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06000409 RID: 1033 RVA: 0x0000DE98 File Offset: 0x0000C098
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x0600040A RID: 1034 RVA: 0x0000DEB0 File Offset: 0x0000C0B0
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x0600040B RID: 1035 RVA: 0x0000DEC8 File Offset: 0x0000C0C8
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x0600040C RID: 1036 RVA: 0x0000DEE0 File Offset: 0x0000C0E0
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x0000DEF8 File Offset: 0x0000C0F8
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x0000DF04 File Offset: 0x0000C104
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x0600040F RID: 1039 RVA: 0x0000DF1B File Offset: 0x0000C11B
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x0000DF24 File Offset: 0x0000C124
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06000411 RID: 1041 RVA: 0x0000DF30 File Offset: 0x0000C130
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x0000DF47 File Offset: 0x0000C147
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x0000DF4F File Offset: 0x0000C14F
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06000414 RID: 1044 RVA: 0x0000DF57 File Offset: 0x0000C157
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06000415 RID: 1045 RVA: 0x0000DF60 File Offset: 0x0000C160
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06000416 RID: 1046 RVA: 0x0000DF77 File Offset: 0x0000C177
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06000417 RID: 1047 RVA: 0x0000DF80 File Offset: 0x0000C180
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06000418 RID: 1048 RVA: 0x0000DF97 File Offset: 0x0000C197
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06000419 RID: 1049 RVA: 0x0000DFA0 File Offset: 0x0000C1A0
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x0000DFB8 File Offset: 0x0000C1B8
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x0600041B RID: 1051 RVA: 0x0000DFD0 File Offset: 0x0000C1D0
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x0200002C RID: 44
		public struct Columns
		{
			// Token: 0x04000130 RID: 304
			public static string IdDichvu = "id_dichvu";

			// Token: 0x04000131 RID: 305
			public static string IdLoaidichvu = "id_loaidichvu";

			// Token: 0x04000132 RID: 306
			public static string MaDichvu = "ma_dichvu";

			// Token: 0x04000133 RID: 307
			public static string TenDichvu = "ten_dichvu";

			// Token: 0x04000134 RID: 308
			public static string DonGia = "don_gia";

			// Token: 0x04000135 RID: 309
			public static string TrangThai = "trang_thai";

			// Token: 0x04000136 RID: 310
			public static string DichvuKtc = "dichvu_ktc";

			// Token: 0x04000137 RID: 311
			public static string SttHthi = "stt_hthi";

			// Token: 0x04000138 RID: 312
			public static string HienthiChitiet = "hienthi_chitiet";

			// Token: 0x04000139 RID: 313
			public static string IdKhoaThuchien = "id_khoa_thuchien";

			// Token: 0x0400013A RID: 314
			public static string IdPhongThuchien = "id_phong_thuchien";

			// Token: 0x0400013B RID: 315
			public static string ChiDan = "chi_dan";

			// Token: 0x0400013C RID: 316
			public static string NhomBaocao = "nhom_baocao";

			// Token: 0x0400013D RID: 317
			public static string NhomInCls = "nhom_in_cls";

			// Token: 0x0400013E RID: 318
			public static string MotaThem = "mota_them";

			// Token: 0x0400013F RID: 319
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000140 RID: 320
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000141 RID: 321
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000142 RID: 322
			public static string NgaySua = "ngay_sua";

			// Token: 0x04000143 RID: 323
			public static string IdVungkhaosat = "id_vungkhaosat";

			// Token: 0x04000144 RID: 324
			public static string ThetichToithieu = "thetich_toithieu";

			// Token: 0x04000145 RID: 325
			public static string TinhthetichTheochitieu = "tinhthetich_theochitieu";

			// Token: 0x04000146 RID: 326
			public static string MaDonvichitieu = "ma_donvichitieu";

			// Token: 0x04000147 RID: 327
			public static string CoSosanh = "co_sosanh";

			// Token: 0x04000148 RID: 328
			public static string MaQuychuanSosanh = "ma_quychuan_sosanh";

			// Token: 0x04000149 RID: 329
			public static string SongayTraketqua = "songay_traketqua";

			// Token: 0x0400014A RID: 330
			public static string MaBhyt = "ma_bhyt";

			// Token: 0x0400014B RID: 331
			public static string TenBhyt = "ten_bhyt";

			// Token: 0x0400014C RID: 332
			public static string NhomInphoiBHYT = "nhom_inphoiBHYT";

			// Token: 0x0400014D RID: 333
			public static string LaDvuKiemnghiem = "la_dvu_kiemnghiem";
		}
	}
}
