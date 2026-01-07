using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001B0 RID: 432
	[Serializable]
	public class TDmucKho : ActiveRecord<TDmucKho>, IActiveRecord, IRecordBase
	{
		// Token: 0x06003329 RID: 13097 RVA: 0x000C93BC File Offset: 0x000C75BC
		public TDmucKho()
		{
			TDmucKho.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x0600332A RID: 13098 RVA: 0x000C93DB File Offset: 0x000C75DB
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x0600332B RID: 13099 RVA: 0x000C93E8 File Offset: 0x000C75E8
		public TDmucKho(bool useDatabaseDefaults)
		{
			TDmucKho.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x0600332C RID: 13100 RVA: 0x000C941A File Offset: 0x000C761A
		public TDmucKho(object keyID)
		{
			TDmucKho.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x0600332D RID: 13101 RVA: 0x000C943A File Offset: 0x000C763A
		public TDmucKho(string columnName, object columnValue)
		{
			TDmucKho.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x0600332E RID: 13102 RVA: 0x000C945B File Offset: 0x000C765B
		protected static void SetSQLProps()
		{
			TDmucKho.GetTableSchema();
		}

		// Token: 0x0600332F RID: 13103 RVA: 0x000C9464 File Offset: 0x000C7664
		public static Query CreateQuery()
		{
			return new Query(TDmucKho.Schema);
		}

		// Token: 0x170010A6 RID: 4262
		// (get) Token: 0x06003330 RID: 13104 RVA: 0x000C9480 File Offset: 0x000C7680
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<TDmucKho>.BaseSchema == null)
				{
					TDmucKho.SetSQLProps();
				}
				return RecordBase<TDmucKho>.BaseSchema;
			}
		}

		// Token: 0x06003331 RID: 13105 RVA: 0x000C94AC File Offset: 0x000C76AC
		private static void GetTableSchema()
		{
			if (!RecordBase<TDmucKho>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("t_dmuc_kho", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_kho";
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
				tableColumn2.ColumnName = "ma_kho";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 50;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "ten_kho";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 50;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "stt_hthi";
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
				tableColumn5.ColumnName = "kieu_kho";
				tableColumn5.DataType = DbType.String;
				tableColumn5.MaxLength = 10;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = true;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "((0))";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "kho_thuoc_vt";
				tableColumn6.DataType = DbType.String;
				tableColumn6.MaxLength = 50;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = true;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "(N'THUOC')";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "id_khoaphong";
				tableColumn7.DataType = DbType.Int16;
				tableColumn7.MaxLength = 0;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = false;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "((0))";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "mota_them";
				tableColumn8.DataType = DbType.String;
				tableColumn8.MaxLength = 255;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = true;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "la_quaythuoc";
				tableColumn9.DataType = DbType.Byte;
				tableColumn9.MaxLength = 0;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "((0))";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "ktra_ton";
				tableColumn10.DataType = DbType.Byte;
				tableColumn10.MaxLength = 0;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "((0))";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "ngay_sua";
				tableColumn11.DataType = DbType.DateTime;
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
				tableColumn12.ColumnName = "ngay_tao";
				tableColumn12.DataType = DbType.DateTime;
				tableColumn12.MaxLength = 0;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = true;
				tableColumn12.IsPrimaryKey = false;
				tableColumn12.IsForeignKey = false;
				tableColumn12.IsReadOnly = false;
				tableColumn12.DefaultSetting = "(getdate())";
				tableColumn12.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn12);
				TableSchema.TableColumn tableColumn13 = new TableSchema.TableColumn(table);
				tableColumn13.ColumnName = "nguoi_sua";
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
				tableColumn14.ColumnName = "nguoi_tao";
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
				tableColumn15.ColumnName = "la_tuthuoc";
				tableColumn15.DataType = DbType.Byte;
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
				tableColumn16.ColumnName = "loai_bnhan";
				tableColumn16.DataType = DbType.String;
				tableColumn16.MaxLength = 10;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = true;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				tableColumn16.DefaultSetting = "(N'TATCA')";
				tableColumn16.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "trang_thai";
				tableColumn17.DataType = DbType.Byte;
				tableColumn17.MaxLength = 0;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = true;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				tableColumn17.DefaultSetting = "((1))";
				tableColumn17.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "tu_tuc";
				tableColumn18.DataType = DbType.Byte;
				tableColumn18.MaxLength = 0;
				tableColumn18.AutoIncrement = false;
				tableColumn18.IsNullable = true;
				tableColumn18.IsPrimaryKey = false;
				tableColumn18.IsForeignKey = false;
				tableColumn18.IsReadOnly = false;
				tableColumn18.DefaultSetting = "";
				tableColumn18.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn18);
				TableSchema.TableColumn tableColumn19 = new TableSchema.TableColumn(table);
				tableColumn19.ColumnName = "chophep_chongia";
				tableColumn19.DataType = DbType.Byte;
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
				tableColumn20.ColumnName = "kieu_biendong";
				tableColumn20.DataType = DbType.String;
				tableColumn20.MaxLength = 30;
				tableColumn20.AutoIncrement = false;
				tableColumn20.IsNullable = true;
				tableColumn20.IsPrimaryKey = false;
				tableColumn20.IsForeignKey = false;
				tableColumn20.IsReadOnly = false;
				tableColumn20.DefaultSetting = "";
				tableColumn20.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn20);
				TableSchema.TableColumn tableColumn21 = new TableSchema.TableColumn(table);
				tableColumn21.ColumnName = "loai_kho";
				tableColumn21.DataType = DbType.Byte;
				tableColumn21.MaxLength = 0;
				tableColumn21.AutoIncrement = false;
				tableColumn21.IsNullable = true;
				tableColumn21.IsPrimaryKey = false;
				tableColumn21.IsForeignKey = false;
				tableColumn21.IsReadOnly = false;
				tableColumn21.DefaultSetting = "";
				tableColumn21.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn21);
				RecordBase<TDmucKho>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("t_dmuc_kho", table);
			}
		}

		// Token: 0x170010A7 RID: 4263
		// (get) Token: 0x06003332 RID: 13106 RVA: 0x000C9F3C File Offset: 0x000C813C
		// (set) Token: 0x06003333 RID: 13107 RVA: 0x000C9F59 File Offset: 0x000C8159
		[Bindable(true)]
		[XmlAttribute("IdKho")]
		public int IdKho
		{
			get
			{
				return base.GetColumnValue<int>(TDmucKho.Columns.IdKho);
			}
			set
			{
				base.SetColumnValue(TDmucKho.Columns.IdKho, value);
			}
		}

		// Token: 0x170010A8 RID: 4264
		// (get) Token: 0x06003334 RID: 13108 RVA: 0x000C9F70 File Offset: 0x000C8170
		// (set) Token: 0x06003335 RID: 13109 RVA: 0x000C9F8D File Offset: 0x000C818D
		[XmlAttribute("MaKho")]
		[Bindable(true)]
		public string MaKho
		{
			get
			{
				return base.GetColumnValue<string>(TDmucKho.Columns.MaKho);
			}
			set
			{
				base.SetColumnValue(TDmucKho.Columns.MaKho, value);
			}
		}

		// Token: 0x170010A9 RID: 4265
		// (get) Token: 0x06003336 RID: 13110 RVA: 0x000C9FA0 File Offset: 0x000C81A0
		// (set) Token: 0x06003337 RID: 13111 RVA: 0x000C9FBD File Offset: 0x000C81BD
		[XmlAttribute("TenKho")]
		[Bindable(true)]
		public string TenKho
		{
			get
			{
				return base.GetColumnValue<string>(TDmucKho.Columns.TenKho);
			}
			set
			{
				base.SetColumnValue(TDmucKho.Columns.TenKho, value);
			}
		}

		// Token: 0x170010AA RID: 4266
		// (get) Token: 0x06003338 RID: 13112 RVA: 0x000C9FD0 File Offset: 0x000C81D0
		// (set) Token: 0x06003339 RID: 13113 RVA: 0x000C9FED File Offset: 0x000C81ED
		[Bindable(true)]
		[XmlAttribute("SttHthi")]
		public int? SttHthi
		{
			get
			{
				return base.GetColumnValue<int?>(TDmucKho.Columns.SttHthi);
			}
			set
			{
				base.SetColumnValue(TDmucKho.Columns.SttHthi, value);
			}
		}

		// Token: 0x170010AB RID: 4267
		// (get) Token: 0x0600333A RID: 13114 RVA: 0x000CA004 File Offset: 0x000C8204
		// (set) Token: 0x0600333B RID: 13115 RVA: 0x000CA021 File Offset: 0x000C8221
		[XmlAttribute("KieuKho")]
		[Bindable(true)]
		public string KieuKho
		{
			get
			{
				return base.GetColumnValue<string>(TDmucKho.Columns.KieuKho);
			}
			set
			{
				base.SetColumnValue(TDmucKho.Columns.KieuKho, value);
			}
		}

		// Token: 0x170010AC RID: 4268
		// (get) Token: 0x0600333C RID: 13116 RVA: 0x000CA034 File Offset: 0x000C8234
		// (set) Token: 0x0600333D RID: 13117 RVA: 0x000CA051 File Offset: 0x000C8251
		[Bindable(true)]
		[XmlAttribute("KhoThuocVt")]
		public string KhoThuocVt
		{
			get
			{
				return base.GetColumnValue<string>(TDmucKho.Columns.KhoThuocVt);
			}
			set
			{
				base.SetColumnValue(TDmucKho.Columns.KhoThuocVt, value);
			}
		}

		// Token: 0x170010AD RID: 4269
		// (get) Token: 0x0600333E RID: 13118 RVA: 0x000CA064 File Offset: 0x000C8264
		// (set) Token: 0x0600333F RID: 13119 RVA: 0x000CA081 File Offset: 0x000C8281
		[Bindable(true)]
		[XmlAttribute("IdKhoaphong")]
		public short IdKhoaphong
		{
			get
			{
				return base.GetColumnValue<short>(TDmucKho.Columns.IdKhoaphong);
			}
			set
			{
				base.SetColumnValue(TDmucKho.Columns.IdKhoaphong, value);
			}
		}

		// Token: 0x170010AE RID: 4270
		// (get) Token: 0x06003340 RID: 13120 RVA: 0x000CA098 File Offset: 0x000C8298
		// (set) Token: 0x06003341 RID: 13121 RVA: 0x000CA0B5 File Offset: 0x000C82B5
		[XmlAttribute("MotaThem")]
		[Bindable(true)]
		public string MotaThem
		{
			get
			{
				return base.GetColumnValue<string>(TDmucKho.Columns.MotaThem);
			}
			set
			{
				base.SetColumnValue(TDmucKho.Columns.MotaThem, value);
			}
		}

		// Token: 0x170010AF RID: 4271
		// (get) Token: 0x06003342 RID: 13122 RVA: 0x000CA0C8 File Offset: 0x000C82C8
		// (set) Token: 0x06003343 RID: 13123 RVA: 0x000CA0E5 File Offset: 0x000C82E5
		[Bindable(true)]
		[XmlAttribute("LaQuaythuoc")]
		public byte? LaQuaythuoc
		{
			get
			{
				return base.GetColumnValue<byte?>(TDmucKho.Columns.LaQuaythuoc);
			}
			set
			{
				base.SetColumnValue(TDmucKho.Columns.LaQuaythuoc, value);
			}
		}

		// Token: 0x170010B0 RID: 4272
		// (get) Token: 0x06003344 RID: 13124 RVA: 0x000CA0FC File Offset: 0x000C82FC
		// (set) Token: 0x06003345 RID: 13125 RVA: 0x000CA119 File Offset: 0x000C8319
		[XmlAttribute("KtraTon")]
		[Bindable(true)]
		public byte? KtraTon
		{
			get
			{
				return base.GetColumnValue<byte?>(TDmucKho.Columns.KtraTon);
			}
			set
			{
				base.SetColumnValue(TDmucKho.Columns.KtraTon, value);
			}
		}

		// Token: 0x170010B1 RID: 4273
		// (get) Token: 0x06003346 RID: 13126 RVA: 0x000CA130 File Offset: 0x000C8330
		// (set) Token: 0x06003347 RID: 13127 RVA: 0x000CA14D File Offset: 0x000C834D
		[XmlAttribute("NgaySua")]
		[Bindable(true)]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(TDmucKho.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(TDmucKho.Columns.NgaySua, value);
			}
		}

		// Token: 0x170010B2 RID: 4274
		// (get) Token: 0x06003348 RID: 13128 RVA: 0x000CA164 File Offset: 0x000C8364
		// (set) Token: 0x06003349 RID: 13129 RVA: 0x000CA181 File Offset: 0x000C8381
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
		public DateTime? NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(TDmucKho.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(TDmucKho.Columns.NgayTao, value);
			}
		}

		// Token: 0x170010B3 RID: 4275
		// (get) Token: 0x0600334A RID: 13130 RVA: 0x000CA198 File Offset: 0x000C8398
		// (set) Token: 0x0600334B RID: 13131 RVA: 0x000CA1B5 File Offset: 0x000C83B5
		[Bindable(true)]
		[XmlAttribute("NguoiSua")]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(TDmucKho.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(TDmucKho.Columns.NguoiSua, value);
			}
		}

		// Token: 0x170010B4 RID: 4276
		// (get) Token: 0x0600334C RID: 13132 RVA: 0x000CA1C8 File Offset: 0x000C83C8
		// (set) Token: 0x0600334D RID: 13133 RVA: 0x000CA1E5 File Offset: 0x000C83E5
		[Bindable(true)]
		[XmlAttribute("NguoiTao")]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(TDmucKho.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(TDmucKho.Columns.NguoiTao, value);
			}
		}

		// Token: 0x170010B5 RID: 4277
		// (get) Token: 0x0600334E RID: 13134 RVA: 0x000CA1F8 File Offset: 0x000C83F8
		// (set) Token: 0x0600334F RID: 13135 RVA: 0x000CA215 File Offset: 0x000C8415
		[XmlAttribute("LaTuthuoc")]
		[Bindable(true)]
		public byte? LaTuthuoc
		{
			get
			{
				return base.GetColumnValue<byte?>(TDmucKho.Columns.LaTuthuoc);
			}
			set
			{
				base.SetColumnValue(TDmucKho.Columns.LaTuthuoc, value);
			}
		}

		// Token: 0x170010B6 RID: 4278
		// (get) Token: 0x06003350 RID: 13136 RVA: 0x000CA22C File Offset: 0x000C842C
		// (set) Token: 0x06003351 RID: 13137 RVA: 0x000CA249 File Offset: 0x000C8449
		[Bindable(true)]
		[XmlAttribute("LoaiBnhan")]
		public string LoaiBnhan
		{
			get
			{
				return base.GetColumnValue<string>(TDmucKho.Columns.LoaiBnhan);
			}
			set
			{
				base.SetColumnValue(TDmucKho.Columns.LoaiBnhan, value);
			}
		}

		// Token: 0x170010B7 RID: 4279
		// (get) Token: 0x06003352 RID: 13138 RVA: 0x000CA25C File Offset: 0x000C845C
		// (set) Token: 0x06003353 RID: 13139 RVA: 0x000CA279 File Offset: 0x000C8479
		[XmlAttribute("TrangThai")]
		[Bindable(true)]
		public byte? TrangThai
		{
			get
			{
				return base.GetColumnValue<byte?>(TDmucKho.Columns.TrangThai);
			}
			set
			{
				base.SetColumnValue(TDmucKho.Columns.TrangThai, value);
			}
		}

		// Token: 0x170010B8 RID: 4280
		// (get) Token: 0x06003354 RID: 13140 RVA: 0x000CA290 File Offset: 0x000C8490
		// (set) Token: 0x06003355 RID: 13141 RVA: 0x000CA2AD File Offset: 0x000C84AD
		[XmlAttribute("TuTuc")]
		[Bindable(true)]
		public byte? TuTuc
		{
			get
			{
				return base.GetColumnValue<byte?>(TDmucKho.Columns.TuTuc);
			}
			set
			{
				base.SetColumnValue(TDmucKho.Columns.TuTuc, value);
			}
		}

		// Token: 0x170010B9 RID: 4281
		// (get) Token: 0x06003356 RID: 13142 RVA: 0x000CA2C4 File Offset: 0x000C84C4
		// (set) Token: 0x06003357 RID: 13143 RVA: 0x000CA2E1 File Offset: 0x000C84E1
		[XmlAttribute("ChophepChongia")]
		[Bindable(true)]
		public byte? ChophepChongia
		{
			get
			{
				return base.GetColumnValue<byte?>(TDmucKho.Columns.ChophepChongia);
			}
			set
			{
				base.SetColumnValue(TDmucKho.Columns.ChophepChongia, value);
			}
		}

		// Token: 0x170010BA RID: 4282
		// (get) Token: 0x06003358 RID: 13144 RVA: 0x000CA2F8 File Offset: 0x000C84F8
		// (set) Token: 0x06003359 RID: 13145 RVA: 0x000CA315 File Offset: 0x000C8515
		[XmlAttribute("KieuBiendong")]
		[Bindable(true)]
		public string KieuBiendong
		{
			get
			{
				return base.GetColumnValue<string>(TDmucKho.Columns.KieuBiendong);
			}
			set
			{
				base.SetColumnValue(TDmucKho.Columns.KieuBiendong, value);
			}
		}

		// Token: 0x170010BB RID: 4283
		// (get) Token: 0x0600335A RID: 13146 RVA: 0x000CA328 File Offset: 0x000C8528
		// (set) Token: 0x0600335B RID: 13147 RVA: 0x000CA345 File Offset: 0x000C8545
		[Bindable(true)]
		[XmlAttribute("LoaiKho")]
		public byte? LoaiKho
		{
			get
			{
				return base.GetColumnValue<byte?>(TDmucKho.Columns.LoaiKho);
			}
			set
			{
				base.SetColumnValue(TDmucKho.Columns.LoaiKho, value);
			}
		}

		// Token: 0x0600335C RID: 13148 RVA: 0x000CA35C File Offset: 0x000C855C
		public static void Insert(string varMaKho, string varTenKho, int? varSttHthi, string varKieuKho, string varKhoThuocVt, short varIdKhoaphong, string varMotaThem, byte? varLaQuaythuoc, byte? varKtraTon, DateTime? varNgaySua, DateTime? varNgayTao, string varNguoiSua, string varNguoiTao, byte? varLaTuthuoc, string varLoaiBnhan, byte? varTrangThai, byte? varTuTuc, byte? varChophepChongia, string varKieuBiendong, byte? varLoaiKho)
		{
			TDmucKho tdmucKho = new TDmucKho();
			tdmucKho.MaKho = varMaKho;
			tdmucKho.TenKho = varTenKho;
			tdmucKho.SttHthi = varSttHthi;
			tdmucKho.KieuKho = varKieuKho;
			tdmucKho.KhoThuocVt = varKhoThuocVt;
			tdmucKho.IdKhoaphong = varIdKhoaphong;
			tdmucKho.MotaThem = varMotaThem;
			tdmucKho.LaQuaythuoc = varLaQuaythuoc;
			tdmucKho.KtraTon = varKtraTon;
			tdmucKho.NgaySua = varNgaySua;
			tdmucKho.NgayTao = varNgayTao;
			tdmucKho.NguoiSua = varNguoiSua;
			tdmucKho.NguoiTao = varNguoiTao;
			tdmucKho.LaTuthuoc = varLaTuthuoc;
			tdmucKho.LoaiBnhan = varLoaiBnhan;
			tdmucKho.TrangThai = varTrangThai;
			tdmucKho.TuTuc = varTuTuc;
			tdmucKho.ChophepChongia = varChophepChongia;
			tdmucKho.KieuBiendong = varKieuBiendong;
			tdmucKho.LoaiKho = varLoaiKho;
			if (HttpContext.Current != null)
			{
				tdmucKho.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tdmucKho.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x0600335D RID: 13149 RVA: 0x000CA460 File Offset: 0x000C8660
		public static void Update(int varIdKho, string varMaKho, string varTenKho, int? varSttHthi, string varKieuKho, string varKhoThuocVt, short varIdKhoaphong, string varMotaThem, byte? varLaQuaythuoc, byte? varKtraTon, DateTime? varNgaySua, DateTime? varNgayTao, string varNguoiSua, string varNguoiTao, byte? varLaTuthuoc, string varLoaiBnhan, byte? varTrangThai, byte? varTuTuc, byte? varChophepChongia, string varKieuBiendong, byte? varLoaiKho)
		{
			TDmucKho tdmucKho = new TDmucKho();
			tdmucKho.IdKho = varIdKho;
			tdmucKho.MaKho = varMaKho;
			tdmucKho.TenKho = varTenKho;
			tdmucKho.SttHthi = varSttHthi;
			tdmucKho.KieuKho = varKieuKho;
			tdmucKho.KhoThuocVt = varKhoThuocVt;
			tdmucKho.IdKhoaphong = varIdKhoaphong;
			tdmucKho.MotaThem = varMotaThem;
			tdmucKho.LaQuaythuoc = varLaQuaythuoc;
			tdmucKho.KtraTon = varKtraTon;
			tdmucKho.NgaySua = varNgaySua;
			tdmucKho.NgayTao = varNgayTao;
			tdmucKho.NguoiSua = varNguoiSua;
			tdmucKho.NguoiTao = varNguoiTao;
			tdmucKho.LaTuthuoc = varLaTuthuoc;
			tdmucKho.LoaiBnhan = varLoaiBnhan;
			tdmucKho.TrangThai = varTrangThai;
			tdmucKho.TuTuc = varTuTuc;
			tdmucKho.ChophepChongia = varChophepChongia;
			tdmucKho.KieuBiendong = varKieuBiendong;
			tdmucKho.LoaiKho = varLoaiKho;
			tdmucKho.IsNew = false;
			if (HttpContext.Current != null)
			{
				tdmucKho.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tdmucKho.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x170010BC RID: 4284
		// (get) Token: 0x0600335E RID: 13150 RVA: 0x000CA574 File Offset: 0x000C8774
		public static TableSchema.TableColumn IdKhoColumn
		{
			get
			{
				return TDmucKho.Schema.Columns[0];
			}
		}

		// Token: 0x170010BD RID: 4285
		// (get) Token: 0x0600335F RID: 13151 RVA: 0x000CA598 File Offset: 0x000C8798
		public static TableSchema.TableColumn MaKhoColumn
		{
			get
			{
				return TDmucKho.Schema.Columns[1];
			}
		}

		// Token: 0x170010BE RID: 4286
		// (get) Token: 0x06003360 RID: 13152 RVA: 0x000CA5BC File Offset: 0x000C87BC
		public static TableSchema.TableColumn TenKhoColumn
		{
			get
			{
				return TDmucKho.Schema.Columns[2];
			}
		}

		// Token: 0x170010BF RID: 4287
		// (get) Token: 0x06003361 RID: 13153 RVA: 0x000CA5E0 File Offset: 0x000C87E0
		public static TableSchema.TableColumn SttHthiColumn
		{
			get
			{
				return TDmucKho.Schema.Columns[3];
			}
		}

		// Token: 0x170010C0 RID: 4288
		// (get) Token: 0x06003362 RID: 13154 RVA: 0x000CA604 File Offset: 0x000C8804
		public static TableSchema.TableColumn KieuKhoColumn
		{
			get
			{
				return TDmucKho.Schema.Columns[4];
			}
		}

		// Token: 0x170010C1 RID: 4289
		// (get) Token: 0x06003363 RID: 13155 RVA: 0x000CA628 File Offset: 0x000C8828
		public static TableSchema.TableColumn KhoThuocVtColumn
		{
			get
			{
				return TDmucKho.Schema.Columns[5];
			}
		}

		// Token: 0x170010C2 RID: 4290
		// (get) Token: 0x06003364 RID: 13156 RVA: 0x000CA64C File Offset: 0x000C884C
		public static TableSchema.TableColumn IdKhoaphongColumn
		{
			get
			{
				return TDmucKho.Schema.Columns[6];
			}
		}

		// Token: 0x170010C3 RID: 4291
		// (get) Token: 0x06003365 RID: 13157 RVA: 0x000CA670 File Offset: 0x000C8870
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return TDmucKho.Schema.Columns[7];
			}
		}

		// Token: 0x170010C4 RID: 4292
		// (get) Token: 0x06003366 RID: 13158 RVA: 0x000CA694 File Offset: 0x000C8894
		public static TableSchema.TableColumn LaQuaythuocColumn
		{
			get
			{
				return TDmucKho.Schema.Columns[8];
			}
		}

		// Token: 0x170010C5 RID: 4293
		// (get) Token: 0x06003367 RID: 13159 RVA: 0x000CA6B8 File Offset: 0x000C88B8
		public static TableSchema.TableColumn KtraTonColumn
		{
			get
			{
				return TDmucKho.Schema.Columns[9];
			}
		}

		// Token: 0x170010C6 RID: 4294
		// (get) Token: 0x06003368 RID: 13160 RVA: 0x000CA6DC File Offset: 0x000C88DC
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return TDmucKho.Schema.Columns[10];
			}
		}

		// Token: 0x170010C7 RID: 4295
		// (get) Token: 0x06003369 RID: 13161 RVA: 0x000CA700 File Offset: 0x000C8900
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return TDmucKho.Schema.Columns[11];
			}
		}

		// Token: 0x170010C8 RID: 4296
		// (get) Token: 0x0600336A RID: 13162 RVA: 0x000CA724 File Offset: 0x000C8924
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return TDmucKho.Schema.Columns[12];
			}
		}

		// Token: 0x170010C9 RID: 4297
		// (get) Token: 0x0600336B RID: 13163 RVA: 0x000CA748 File Offset: 0x000C8948
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return TDmucKho.Schema.Columns[13];
			}
		}

		// Token: 0x170010CA RID: 4298
		// (get) Token: 0x0600336C RID: 13164 RVA: 0x000CA76C File Offset: 0x000C896C
		public static TableSchema.TableColumn LaTuthuocColumn
		{
			get
			{
				return TDmucKho.Schema.Columns[14];
			}
		}

		// Token: 0x170010CB RID: 4299
		// (get) Token: 0x0600336D RID: 13165 RVA: 0x000CA790 File Offset: 0x000C8990
		public static TableSchema.TableColumn LoaiBnhanColumn
		{
			get
			{
				return TDmucKho.Schema.Columns[15];
			}
		}

		// Token: 0x170010CC RID: 4300
		// (get) Token: 0x0600336E RID: 13166 RVA: 0x000CA7B4 File Offset: 0x000C89B4
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return TDmucKho.Schema.Columns[16];
			}
		}

		// Token: 0x170010CD RID: 4301
		// (get) Token: 0x0600336F RID: 13167 RVA: 0x000CA7D8 File Offset: 0x000C89D8
		public static TableSchema.TableColumn TuTucColumn
		{
			get
			{
				return TDmucKho.Schema.Columns[17];
			}
		}

		// Token: 0x170010CE RID: 4302
		// (get) Token: 0x06003370 RID: 13168 RVA: 0x000CA7FC File Offset: 0x000C89FC
		public static TableSchema.TableColumn ChophepChongiaColumn
		{
			get
			{
				return TDmucKho.Schema.Columns[18];
			}
		}

		// Token: 0x170010CF RID: 4303
		// (get) Token: 0x06003371 RID: 13169 RVA: 0x000CA820 File Offset: 0x000C8A20
		public static TableSchema.TableColumn KieuBiendongColumn
		{
			get
			{
				return TDmucKho.Schema.Columns[19];
			}
		}

		// Token: 0x170010D0 RID: 4304
		// (get) Token: 0x06003372 RID: 13170 RVA: 0x000CA844 File Offset: 0x000C8A44
		public static TableSchema.TableColumn LoaiKhoColumn
		{
			get
			{
				return TDmucKho.Schema.Columns[20];
			}
		}

		// Token: 0x06003373 RID: 13171 RVA: 0x000CA868 File Offset: 0x000C8A68
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06003374 RID: 13172 RVA: 0x000CA880 File Offset: 0x000C8A80
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06003375 RID: 13173 RVA: 0x000CA898 File Offset: 0x000C8A98
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06003376 RID: 13174 RVA: 0x000CA8A0 File Offset: 0x000C8AA0
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003377 RID: 13175 RVA: 0x000CA8A9 File Offset: 0x000C8AA9
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003378 RID: 13176 RVA: 0x000CA8B2 File Offset: 0x000C8AB2
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003379 RID: 13177 RVA: 0x000CA8BC File Offset: 0x000C8ABC
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x0600337A RID: 13178 RVA: 0x000CA8D4 File Offset: 0x000C8AD4
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x0600337B RID: 13179 RVA: 0x000CA8EC File Offset: 0x000C8AEC
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x0600337C RID: 13180 RVA: 0x000CA904 File Offset: 0x000C8B04
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x0600337D RID: 13181 RVA: 0x000CA91C File Offset: 0x000C8B1C
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x0600337E RID: 13182 RVA: 0x000CA934 File Offset: 0x000C8B34
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x0600337F RID: 13183 RVA: 0x000CA94B File Offset: 0x000C8B4B
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06003380 RID: 13184 RVA: 0x000CA953 File Offset: 0x000C8B53
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06003381 RID: 13185 RVA: 0x000CA95B File Offset: 0x000C8B5B
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06003382 RID: 13186 RVA: 0x000CA964 File Offset: 0x000C8B64
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06003383 RID: 13187 RVA: 0x000CA97C File Offset: 0x000C8B7C
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06003384 RID: 13188 RVA: 0x000CA994 File Offset: 0x000C8B94
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06003385 RID: 13189 RVA: 0x000CA9AC File Offset: 0x000C8BAC
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06003386 RID: 13190 RVA: 0x000CA9C3 File Offset: 0x000C8BC3
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06003387 RID: 13191 RVA: 0x000CA9D0 File Offset: 0x000C8BD0
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06003388 RID: 13192 RVA: 0x000CA9E8 File Offset: 0x000C8BE8
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06003389 RID: 13193 RVA: 0x000CAA00 File Offset: 0x000C8C00
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x0600338A RID: 13194 RVA: 0x000CAA18 File Offset: 0x000C8C18
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x0600338B RID: 13195 RVA: 0x000CAA30 File Offset: 0x000C8C30
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x0600338C RID: 13196 RVA: 0x000CAA48 File Offset: 0x000C8C48
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x0600338D RID: 13197 RVA: 0x000CAA54 File Offset: 0x000C8C54
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x0600338E RID: 13198 RVA: 0x000CAA6B File Offset: 0x000C8C6B
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x0600338F RID: 13199 RVA: 0x000CAA74 File Offset: 0x000C8C74
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06003390 RID: 13200 RVA: 0x000CAA80 File Offset: 0x000C8C80
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06003391 RID: 13201 RVA: 0x000CAA97 File Offset: 0x000C8C97
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06003392 RID: 13202 RVA: 0x000CAA9F File Offset: 0x000C8C9F
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06003393 RID: 13203 RVA: 0x000CAAA7 File Offset: 0x000C8CA7
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06003394 RID: 13204 RVA: 0x000CAAB0 File Offset: 0x000C8CB0
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06003395 RID: 13205 RVA: 0x000CAAC7 File Offset: 0x000C8CC7
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06003396 RID: 13206 RVA: 0x000CAAD0 File Offset: 0x000C8CD0
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06003397 RID: 13207 RVA: 0x000CAAE7 File Offset: 0x000C8CE7
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06003398 RID: 13208 RVA: 0x000CAAF0 File Offset: 0x000C8CF0
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06003399 RID: 13209 RVA: 0x000CAB08 File Offset: 0x000C8D08
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x0600339A RID: 13210 RVA: 0x000CAB20 File Offset: 0x000C8D20
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020001B1 RID: 433
		public struct Columns
		{
			// Token: 0x0400091D RID: 2333
			public static string IdKho = "id_kho";

			// Token: 0x0400091E RID: 2334
			public static string MaKho = "ma_kho";

			// Token: 0x0400091F RID: 2335
			public static string TenKho = "ten_kho";

			// Token: 0x04000920 RID: 2336
			public static string SttHthi = "stt_hthi";

			// Token: 0x04000921 RID: 2337
			public static string KieuKho = "kieu_kho";

			// Token: 0x04000922 RID: 2338
			public static string KhoThuocVt = "kho_thuoc_vt";

			// Token: 0x04000923 RID: 2339
			public static string IdKhoaphong = "id_khoaphong";

			// Token: 0x04000924 RID: 2340
			public static string MotaThem = "mota_them";

			// Token: 0x04000925 RID: 2341
			public static string LaQuaythuoc = "la_quaythuoc";

			// Token: 0x04000926 RID: 2342
			public static string KtraTon = "ktra_ton";

			// Token: 0x04000927 RID: 2343
			public static string NgaySua = "ngay_sua";

			// Token: 0x04000928 RID: 2344
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000929 RID: 2345
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x0400092A RID: 2346
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x0400092B RID: 2347
			public static string LaTuthuoc = "la_tuthuoc";

			// Token: 0x0400092C RID: 2348
			public static string LoaiBnhan = "loai_bnhan";

			// Token: 0x0400092D RID: 2349
			public static string TrangThai = "trang_thai";

			// Token: 0x0400092E RID: 2350
			public static string TuTuc = "tu_tuc";

			// Token: 0x0400092F RID: 2351
			public static string ChophepChongia = "chophep_chongia";

			// Token: 0x04000930 RID: 2352
			public static string KieuBiendong = "kieu_biendong";

			// Token: 0x04000931 RID: 2353
			public static string LoaiKho = "loai_kho";
		}
	}
}
