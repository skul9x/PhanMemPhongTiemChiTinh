using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000FB RID: 251
	[Serializable]
	public class NoitruGoinhapvien : ActiveRecord<NoitruGoinhapvien>, IActiveRecord, IRecordBase
	{
		// Token: 0x0600207D RID: 8317 RVA: 0x0007B178 File Offset: 0x00079378
		public NoitruGoinhapvien()
		{
			NoitruGoinhapvien.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x0600207E RID: 8318 RVA: 0x0007B197 File Offset: 0x00079397
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x0600207F RID: 8319 RVA: 0x0007B1A4 File Offset: 0x000793A4
		public NoitruGoinhapvien(bool useDatabaseDefaults)
		{
			NoitruGoinhapvien.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06002080 RID: 8320 RVA: 0x0007B1D6 File Offset: 0x000793D6
		public NoitruGoinhapvien(object keyID)
		{
			NoitruGoinhapvien.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06002081 RID: 8321 RVA: 0x0007B1F6 File Offset: 0x000793F6
		public NoitruGoinhapvien(string columnName, object columnValue)
		{
			NoitruGoinhapvien.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06002082 RID: 8322 RVA: 0x0007B217 File Offset: 0x00079417
		protected static void SetSQLProps()
		{
			NoitruGoinhapvien.GetTableSchema();
		}

		// Token: 0x06002083 RID: 8323 RVA: 0x0007B220 File Offset: 0x00079420
		public static Query CreateQuery()
		{
			return new Query(NoitruGoinhapvien.Schema);
		}

		// Token: 0x17000C68 RID: 3176
		// (get) Token: 0x06002084 RID: 8324 RVA: 0x0007B23C File Offset: 0x0007943C
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<NoitruGoinhapvien>.BaseSchema == null)
				{
					NoitruGoinhapvien.SetSQLProps();
				}
				return RecordBase<NoitruGoinhapvien>.BaseSchema;
			}
		}

		// Token: 0x06002085 RID: 8325 RVA: 0x0007B268 File Offset: 0x00079468
		private static void GetTableSchema()
		{
			if (!RecordBase<NoitruGoinhapvien>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("noitru_goinhapvien", TableType.Table, DataService.GetInstance("ORM"));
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
				tableColumn2.ColumnName = "ma_luotkham";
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
				tableColumn3.ColumnName = "id_benhnhan";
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
				tableColumn4.ColumnName = "ma_doitruong_kcb";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 50;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "id_goi";
				tableColumn5.DataType = DbType.Int32;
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
				tableColumn6.ColumnName = "so_ngay";
				tableColumn6.DataType = DbType.Int32;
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
				tableColumn7.ColumnName = "so_tien";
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
				tableColumn8.ColumnName = "ngay_hethan";
				tableColumn8.DataType = DbType.DateTime;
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
				tableColumn9.ColumnName = "ngay_tao";
				tableColumn9.DataType = DbType.DateTime;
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
				tableColumn10.ColumnName = "nguoi_tao";
				tableColumn10.DataType = DbType.String;
				tableColumn10.MaxLength = 50;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "trang_thai";
				tableColumn11.DataType = DbType.Int32;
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
				tableColumn12.ColumnName = "trangthai_xacnhan";
				tableColumn12.DataType = DbType.Byte;
				tableColumn12.MaxLength = 0;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = true;
				tableColumn12.IsPrimaryKey = false;
				tableColumn12.IsForeignKey = false;
				tableColumn12.IsReadOnly = false;
				tableColumn12.DefaultSetting = "((0))";
				tableColumn12.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn12);
				TableSchema.TableColumn tableColumn13 = new TableSchema.TableColumn(table);
				tableColumn13.ColumnName = "id_nhanvien";
				tableColumn13.DataType = DbType.Int32;
				tableColumn13.MaxLength = 0;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = true;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				tableColumn13.DefaultSetting = "";
				tableColumn13.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "trangthai_thanhtoan";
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
				tableColumn15.ColumnName = "ngay_kichhoat";
				tableColumn15.DataType = DbType.DateTime;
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
				tableColumn16.ColumnName = "nguoi_kichhoat";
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
				tableColumn17.ColumnName = "id_thanhtoan";
				tableColumn17.DataType = DbType.Int32;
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
				tableColumn18.ColumnName = "mota_them";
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
				TableSchema.TableColumn tableColumn19 = new TableSchema.TableColumn(table);
				tableColumn19.ColumnName = "noi_tru";
				tableColumn19.DataType = DbType.Int32;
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
				tableColumn20.ColumnName = "id_khoa";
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
				tableColumn21.ColumnName = "id_buong";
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
				tableColumn22.ColumnName = "FROM_ID_GOI_DVU";
				tableColumn22.DataType = DbType.Int32;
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
				tableColumn23.ColumnName = "ngay_sua";
				tableColumn23.DataType = DbType.DateTime;
				tableColumn23.MaxLength = 0;
				tableColumn23.AutoIncrement = false;
				tableColumn23.IsNullable = true;
				tableColumn23.IsPrimaryKey = false;
				tableColumn23.IsForeignKey = false;
				tableColumn23.IsReadOnly = false;
				tableColumn23.DefaultSetting = "";
				tableColumn23.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn23);
				TableSchema.TableColumn tableColumn24 = new TableSchema.TableColumn(table);
				tableColumn24.ColumnName = "nguoi_sua";
				tableColumn24.DataType = DbType.String;
				tableColumn24.MaxLength = 50;
				tableColumn24.AutoIncrement = false;
				tableColumn24.IsNullable = true;
				tableColumn24.IsPrimaryKey = false;
				tableColumn24.IsForeignKey = false;
				tableColumn24.IsReadOnly = false;
				tableColumn24.DefaultSetting = "";
				tableColumn24.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn24);
				TableSchema.TableColumn tableColumn25 = new TableSchema.TableColumn(table);
				tableColumn25.ColumnName = "kydo_chuyen";
				tableColumn25.DataType = DbType.String;
				tableColumn25.MaxLength = 500;
				tableColumn25.AutoIncrement = false;
				tableColumn25.IsNullable = true;
				tableColumn25.IsPrimaryKey = false;
				tableColumn25.IsForeignKey = false;
				tableColumn25.IsReadOnly = false;
				tableColumn25.DefaultSetting = "";
				tableColumn25.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn25);
				TableSchema.TableColumn tableColumn26 = new TableSchema.TableColumn(table);
				tableColumn26.ColumnName = "ngay_ketthuc";
				tableColumn26.DataType = DbType.DateTime;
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
				tableColumn27.ColumnName = "nguoi_ketthuc";
				tableColumn27.DataType = DbType.String;
				tableColumn27.MaxLength = 50;
				tableColumn27.AutoIncrement = false;
				tableColumn27.IsNullable = true;
				tableColumn27.IsPrimaryKey = false;
				tableColumn27.IsForeignKey = false;
				tableColumn27.IsReadOnly = false;
				tableColumn27.DefaultSetting = "";
				tableColumn27.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn27);
				TableSchema.TableColumn tableColumn28 = new TableSchema.TableColumn(table);
				tableColumn28.ColumnName = "trangthai_huy";
				tableColumn28.DataType = DbType.Int32;
				tableColumn28.MaxLength = 0;
				tableColumn28.AutoIncrement = false;
				tableColumn28.IsNullable = true;
				tableColumn28.IsPrimaryKey = false;
				tableColumn28.IsForeignKey = false;
				tableColumn28.IsReadOnly = false;
				tableColumn28.DefaultSetting = "((0))";
				tableColumn28.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn28);
				TableSchema.TableColumn tableColumn29 = new TableSchema.TableColumn(table);
				tableColumn29.ColumnName = "sotien_tralai";
				tableColumn29.DataType = DbType.Decimal;
				tableColumn29.MaxLength = 0;
				tableColumn29.AutoIncrement = false;
				tableColumn29.IsNullable = true;
				tableColumn29.IsPrimaryKey = false;
				tableColumn29.IsForeignKey = false;
				tableColumn29.IsReadOnly = false;
				tableColumn29.DefaultSetting = "((0))";
				tableColumn29.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn29);
				TableSchema.TableColumn tableColumn30 = new TableSchema.TableColumn(table);
				tableColumn30.ColumnName = "trangthai_dattruoc";
				tableColumn30.DataType = DbType.Int32;
				tableColumn30.MaxLength = 0;
				tableColumn30.AutoIncrement = false;
				tableColumn30.IsNullable = true;
				tableColumn30.IsPrimaryKey = false;
				tableColumn30.IsForeignKey = false;
				tableColumn30.IsReadOnly = false;
				tableColumn30.DefaultSetting = "((0))";
				tableColumn30.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn30);
				TableSchema.TableColumn tableColumn31 = new TableSchema.TableColumn(table);
				tableColumn31.ColumnName = "ket_luan";
				tableColumn31.DataType = DbType.String;
				tableColumn31.MaxLength = 500;
				tableColumn31.AutoIncrement = false;
				tableColumn31.IsNullable = true;
				tableColumn31.IsPrimaryKey = false;
				tableColumn31.IsForeignKey = false;
				tableColumn31.IsReadOnly = false;
				tableColumn31.DefaultSetting = "";
				tableColumn31.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn31);
				TableSchema.TableColumn tableColumn32 = new TableSchema.TableColumn(table);
				tableColumn32.ColumnName = "id_kham";
				tableColumn32.DataType = DbType.Int32;
				tableColumn32.MaxLength = 0;
				tableColumn32.AutoIncrement = false;
				tableColumn32.IsNullable = true;
				tableColumn32.IsPrimaryKey = false;
				tableColumn32.IsForeignKey = false;
				tableColumn32.IsReadOnly = false;
				tableColumn32.DefaultSetting = "";
				tableColumn32.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn32);
				TableSchema.TableColumn tableColumn33 = new TableSchema.TableColumn(table);
				tableColumn33.ColumnName = "ngay_thien";
				tableColumn33.DataType = DbType.DateTime;
				tableColumn33.MaxLength = 0;
				tableColumn33.AutoIncrement = false;
				tableColumn33.IsNullable = true;
				tableColumn33.IsPrimaryKey = false;
				tableColumn33.IsForeignKey = false;
				tableColumn33.IsReadOnly = false;
				tableColumn33.DefaultSetting = "";
				tableColumn33.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn33);
				TableSchema.TableColumn tableColumn34 = new TableSchema.TableColumn(table);
				tableColumn34.ColumnName = "nguoi_thien";
				tableColumn34.DataType = DbType.String;
				tableColumn34.MaxLength = 50;
				tableColumn34.AutoIncrement = false;
				tableColumn34.IsNullable = true;
				tableColumn34.IsPrimaryKey = false;
				tableColumn34.IsForeignKey = false;
				tableColumn34.IsReadOnly = false;
				tableColumn34.DefaultSetting = "";
				tableColumn34.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn34);
				RecordBase<NoitruGoinhapvien>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("noitru_goinhapvien", table);
			}
		}

		// Token: 0x17000C69 RID: 3177
		// (get) Token: 0x06002086 RID: 8326 RVA: 0x0007C358 File Offset: 0x0007A558
		// (set) Token: 0x06002087 RID: 8327 RVA: 0x0007C375 File Offset: 0x0007A575
		[Bindable(true)]
		[XmlAttribute("Id")]
		public int Id
		{
			get
			{
				return base.GetColumnValue<int>(NoitruGoinhapvien.Columns.Id);
			}
			set
			{
				base.SetColumnValue(NoitruGoinhapvien.Columns.Id, value);
			}
		}

		// Token: 0x17000C6A RID: 3178
		// (get) Token: 0x06002088 RID: 8328 RVA: 0x0007C38C File Offset: 0x0007A58C
		// (set) Token: 0x06002089 RID: 8329 RVA: 0x0007C3A9 File Offset: 0x0007A5A9
		[XmlAttribute("MaLuotkham")]
		[Bindable(true)]
		public string MaLuotkham
		{
			get
			{
				return base.GetColumnValue<string>(NoitruGoinhapvien.Columns.MaLuotkham);
			}
			set
			{
				base.SetColumnValue(NoitruGoinhapvien.Columns.MaLuotkham, value);
			}
		}

		// Token: 0x17000C6B RID: 3179
		// (get) Token: 0x0600208A RID: 8330 RVA: 0x0007C3BC File Offset: 0x0007A5BC
		// (set) Token: 0x0600208B RID: 8331 RVA: 0x0007C3D9 File Offset: 0x0007A5D9
		[Bindable(true)]
		[XmlAttribute("IdBenhnhan")]
		public int IdBenhnhan
		{
			get
			{
				return base.GetColumnValue<int>(NoitruGoinhapvien.Columns.IdBenhnhan);
			}
			set
			{
				base.SetColumnValue(NoitruGoinhapvien.Columns.IdBenhnhan, value);
			}
		}

		// Token: 0x17000C6C RID: 3180
		// (get) Token: 0x0600208C RID: 8332 RVA: 0x0007C3F0 File Offset: 0x0007A5F0
		// (set) Token: 0x0600208D RID: 8333 RVA: 0x0007C40D File Offset: 0x0007A60D
		[XmlAttribute("MaDoitruongKcb")]
		[Bindable(true)]
		public string MaDoitruongKcb
		{
			get
			{
				return base.GetColumnValue<string>(NoitruGoinhapvien.Columns.MaDoitruongKcb);
			}
			set
			{
				base.SetColumnValue(NoitruGoinhapvien.Columns.MaDoitruongKcb, value);
			}
		}

		// Token: 0x17000C6D RID: 3181
		// (get) Token: 0x0600208E RID: 8334 RVA: 0x0007C420 File Offset: 0x0007A620
		// (set) Token: 0x0600208F RID: 8335 RVA: 0x0007C43D File Offset: 0x0007A63D
		[Bindable(true)]
		[XmlAttribute("IdGoi")]
		public int? IdGoi
		{
			get
			{
				return base.GetColumnValue<int?>(NoitruGoinhapvien.Columns.IdGoi);
			}
			set
			{
				base.SetColumnValue(NoitruGoinhapvien.Columns.IdGoi, value);
			}
		}

		// Token: 0x17000C6E RID: 3182
		// (get) Token: 0x06002090 RID: 8336 RVA: 0x0007C454 File Offset: 0x0007A654
		// (set) Token: 0x06002091 RID: 8337 RVA: 0x0007C471 File Offset: 0x0007A671
		[XmlAttribute("SoNgay")]
		[Bindable(true)]
		public int? SoNgay
		{
			get
			{
				return base.GetColumnValue<int?>(NoitruGoinhapvien.Columns.SoNgay);
			}
			set
			{
				base.SetColumnValue(NoitruGoinhapvien.Columns.SoNgay, value);
			}
		}

		// Token: 0x17000C6F RID: 3183
		// (get) Token: 0x06002092 RID: 8338 RVA: 0x0007C488 File Offset: 0x0007A688
		// (set) Token: 0x06002093 RID: 8339 RVA: 0x0007C4A5 File Offset: 0x0007A6A5
		[Bindable(true)]
		[XmlAttribute("SoTien")]
		public decimal? SoTien
		{
			get
			{
				return base.GetColumnValue<decimal?>(NoitruGoinhapvien.Columns.SoTien);
			}
			set
			{
				base.SetColumnValue(NoitruGoinhapvien.Columns.SoTien, value);
			}
		}

		// Token: 0x17000C70 RID: 3184
		// (get) Token: 0x06002094 RID: 8340 RVA: 0x0007C4BC File Offset: 0x0007A6BC
		// (set) Token: 0x06002095 RID: 8341 RVA: 0x0007C4D9 File Offset: 0x0007A6D9
		[XmlAttribute("NgayHethan")]
		[Bindable(true)]
		public DateTime? NgayHethan
		{
			get
			{
				return base.GetColumnValue<DateTime?>(NoitruGoinhapvien.Columns.NgayHethan);
			}
			set
			{
				base.SetColumnValue(NoitruGoinhapvien.Columns.NgayHethan, value);
			}
		}

		// Token: 0x17000C71 RID: 3185
		// (get) Token: 0x06002096 RID: 8342 RVA: 0x0007C4F0 File Offset: 0x0007A6F0
		// (set) Token: 0x06002097 RID: 8343 RVA: 0x0007C50D File Offset: 0x0007A70D
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
		public DateTime? NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(NoitruGoinhapvien.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(NoitruGoinhapvien.Columns.NgayTao, value);
			}
		}

		// Token: 0x17000C72 RID: 3186
		// (get) Token: 0x06002098 RID: 8344 RVA: 0x0007C524 File Offset: 0x0007A724
		// (set) Token: 0x06002099 RID: 8345 RVA: 0x0007C541 File Offset: 0x0007A741
		[Bindable(true)]
		[XmlAttribute("NguoiTao")]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(NoitruGoinhapvien.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(NoitruGoinhapvien.Columns.NguoiTao, value);
			}
		}

		// Token: 0x17000C73 RID: 3187
		// (get) Token: 0x0600209A RID: 8346 RVA: 0x0007C554 File Offset: 0x0007A754
		// (set) Token: 0x0600209B RID: 8347 RVA: 0x0007C571 File Offset: 0x0007A771
		[Bindable(true)]
		[XmlAttribute("TrangThai")]
		public int? TrangThai
		{
			get
			{
				return base.GetColumnValue<int?>(NoitruGoinhapvien.Columns.TrangThai);
			}
			set
			{
				base.SetColumnValue(NoitruGoinhapvien.Columns.TrangThai, value);
			}
		}

		// Token: 0x17000C74 RID: 3188
		// (get) Token: 0x0600209C RID: 8348 RVA: 0x0007C588 File Offset: 0x0007A788
		// (set) Token: 0x0600209D RID: 8349 RVA: 0x0007C5A5 File Offset: 0x0007A7A5
		[Bindable(true)]
		[XmlAttribute("TrangthaiXacnhan")]
		public byte? TrangthaiXacnhan
		{
			get
			{
				return base.GetColumnValue<byte?>(NoitruGoinhapvien.Columns.TrangthaiXacnhan);
			}
			set
			{
				base.SetColumnValue(NoitruGoinhapvien.Columns.TrangthaiXacnhan, value);
			}
		}

		// Token: 0x17000C75 RID: 3189
		// (get) Token: 0x0600209E RID: 8350 RVA: 0x0007C5BC File Offset: 0x0007A7BC
		// (set) Token: 0x0600209F RID: 8351 RVA: 0x0007C5D9 File Offset: 0x0007A7D9
		[XmlAttribute("IdNhanvien")]
		[Bindable(true)]
		public int? IdNhanvien
		{
			get
			{
				return base.GetColumnValue<int?>(NoitruGoinhapvien.Columns.IdNhanvien);
			}
			set
			{
				base.SetColumnValue(NoitruGoinhapvien.Columns.IdNhanvien, value);
			}
		}

		// Token: 0x17000C76 RID: 3190
		// (get) Token: 0x060020A0 RID: 8352 RVA: 0x0007C5F0 File Offset: 0x0007A7F0
		// (set) Token: 0x060020A1 RID: 8353 RVA: 0x0007C60D File Offset: 0x0007A80D
		[XmlAttribute("TrangthaiThanhtoan")]
		[Bindable(true)]
		public byte? TrangthaiThanhtoan
		{
			get
			{
				return base.GetColumnValue<byte?>(NoitruGoinhapvien.Columns.TrangthaiThanhtoan);
			}
			set
			{
				base.SetColumnValue(NoitruGoinhapvien.Columns.TrangthaiThanhtoan, value);
			}
		}

		// Token: 0x17000C77 RID: 3191
		// (get) Token: 0x060020A2 RID: 8354 RVA: 0x0007C624 File Offset: 0x0007A824
		// (set) Token: 0x060020A3 RID: 8355 RVA: 0x0007C641 File Offset: 0x0007A841
		[Bindable(true)]
		[XmlAttribute("NgayKichhoat")]
		public DateTime? NgayKichhoat
		{
			get
			{
				return base.GetColumnValue<DateTime?>(NoitruGoinhapvien.Columns.NgayKichhoat);
			}
			set
			{
				base.SetColumnValue(NoitruGoinhapvien.Columns.NgayKichhoat, value);
			}
		}

		// Token: 0x17000C78 RID: 3192
		// (get) Token: 0x060020A4 RID: 8356 RVA: 0x0007C658 File Offset: 0x0007A858
		// (set) Token: 0x060020A5 RID: 8357 RVA: 0x0007C675 File Offset: 0x0007A875
		[XmlAttribute("NguoiKichhoat")]
		[Bindable(true)]
		public string NguoiKichhoat
		{
			get
			{
				return base.GetColumnValue<string>(NoitruGoinhapvien.Columns.NguoiKichhoat);
			}
			set
			{
				base.SetColumnValue(NoitruGoinhapvien.Columns.NguoiKichhoat, value);
			}
		}

		// Token: 0x17000C79 RID: 3193
		// (get) Token: 0x060020A6 RID: 8358 RVA: 0x0007C688 File Offset: 0x0007A888
		// (set) Token: 0x060020A7 RID: 8359 RVA: 0x0007C6A5 File Offset: 0x0007A8A5
		[XmlAttribute("IdThanhtoan")]
		[Bindable(true)]
		public int? IdThanhtoan
		{
			get
			{
				return base.GetColumnValue<int?>(NoitruGoinhapvien.Columns.IdThanhtoan);
			}
			set
			{
				base.SetColumnValue(NoitruGoinhapvien.Columns.IdThanhtoan, value);
			}
		}

		// Token: 0x17000C7A RID: 3194
		// (get) Token: 0x060020A8 RID: 8360 RVA: 0x0007C6BC File Offset: 0x0007A8BC
		// (set) Token: 0x060020A9 RID: 8361 RVA: 0x0007C6D9 File Offset: 0x0007A8D9
		[Bindable(true)]
		[XmlAttribute("MotaThem")]
		public string MotaThem
		{
			get
			{
				return base.GetColumnValue<string>(NoitruGoinhapvien.Columns.MotaThem);
			}
			set
			{
				base.SetColumnValue(NoitruGoinhapvien.Columns.MotaThem, value);
			}
		}

		// Token: 0x17000C7B RID: 3195
		// (get) Token: 0x060020AA RID: 8362 RVA: 0x0007C6EC File Offset: 0x0007A8EC
		// (set) Token: 0x060020AB RID: 8363 RVA: 0x0007C709 File Offset: 0x0007A909
		[XmlAttribute("NoiTru")]
		[Bindable(true)]
		public int? NoiTru
		{
			get
			{
				return base.GetColumnValue<int?>(NoitruGoinhapvien.Columns.NoiTru);
			}
			set
			{
				base.SetColumnValue(NoitruGoinhapvien.Columns.NoiTru, value);
			}
		}

		// Token: 0x17000C7C RID: 3196
		// (get) Token: 0x060020AC RID: 8364 RVA: 0x0007C720 File Offset: 0x0007A920
		// (set) Token: 0x060020AD RID: 8365 RVA: 0x0007C73D File Offset: 0x0007A93D
		[Bindable(true)]
		[XmlAttribute("IdKhoa")]
		public int? IdKhoa
		{
			get
			{
				return base.GetColumnValue<int?>(NoitruGoinhapvien.Columns.IdKhoa);
			}
			set
			{
				base.SetColumnValue(NoitruGoinhapvien.Columns.IdKhoa, value);
			}
		}

		// Token: 0x17000C7D RID: 3197
		// (get) Token: 0x060020AE RID: 8366 RVA: 0x0007C754 File Offset: 0x0007A954
		// (set) Token: 0x060020AF RID: 8367 RVA: 0x0007C771 File Offset: 0x0007A971
		[Bindable(true)]
		[XmlAttribute("IdBuong")]
		public int? IdBuong
		{
			get
			{
				return base.GetColumnValue<int?>(NoitruGoinhapvien.Columns.IdBuong);
			}
			set
			{
				base.SetColumnValue(NoitruGoinhapvien.Columns.IdBuong, value);
			}
		}

		// Token: 0x17000C7E RID: 3198
		// (get) Token: 0x060020B0 RID: 8368 RVA: 0x0007C788 File Offset: 0x0007A988
		// (set) Token: 0x060020B1 RID: 8369 RVA: 0x0007C7A5 File Offset: 0x0007A9A5
		[Bindable(true)]
		[XmlAttribute("FromIdGoiDvu")]
		public int? FromIdGoiDvu
		{
			get
			{
				return base.GetColumnValue<int?>(NoitruGoinhapvien.Columns.FromIdGoiDvu);
			}
			set
			{
				base.SetColumnValue(NoitruGoinhapvien.Columns.FromIdGoiDvu, value);
			}
		}

		// Token: 0x17000C7F RID: 3199
		// (get) Token: 0x060020B2 RID: 8370 RVA: 0x0007C7BC File Offset: 0x0007A9BC
		// (set) Token: 0x060020B3 RID: 8371 RVA: 0x0007C7D9 File Offset: 0x0007A9D9
		[Bindable(true)]
		[XmlAttribute("NgaySua")]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(NoitruGoinhapvien.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(NoitruGoinhapvien.Columns.NgaySua, value);
			}
		}

		// Token: 0x17000C80 RID: 3200
		// (get) Token: 0x060020B4 RID: 8372 RVA: 0x0007C7F0 File Offset: 0x0007A9F0
		// (set) Token: 0x060020B5 RID: 8373 RVA: 0x0007C80D File Offset: 0x0007AA0D
		[XmlAttribute("NguoiSua")]
		[Bindable(true)]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(NoitruGoinhapvien.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(NoitruGoinhapvien.Columns.NguoiSua, value);
			}
		}

		// Token: 0x17000C81 RID: 3201
		// (get) Token: 0x060020B6 RID: 8374 RVA: 0x0007C820 File Offset: 0x0007AA20
		// (set) Token: 0x060020B7 RID: 8375 RVA: 0x0007C83D File Offset: 0x0007AA3D
		[XmlAttribute("KydoChuyen")]
		[Bindable(true)]
		public string KydoChuyen
		{
			get
			{
				return base.GetColumnValue<string>(NoitruGoinhapvien.Columns.KydoChuyen);
			}
			set
			{
				base.SetColumnValue(NoitruGoinhapvien.Columns.KydoChuyen, value);
			}
		}

		// Token: 0x17000C82 RID: 3202
		// (get) Token: 0x060020B8 RID: 8376 RVA: 0x0007C850 File Offset: 0x0007AA50
		// (set) Token: 0x060020B9 RID: 8377 RVA: 0x0007C86D File Offset: 0x0007AA6D
		[XmlAttribute("NgayKetthuc")]
		[Bindable(true)]
		public DateTime? NgayKetthuc
		{
			get
			{
				return base.GetColumnValue<DateTime?>(NoitruGoinhapvien.Columns.NgayKetthuc);
			}
			set
			{
				base.SetColumnValue(NoitruGoinhapvien.Columns.NgayKetthuc, value);
			}
		}

		// Token: 0x17000C83 RID: 3203
		// (get) Token: 0x060020BA RID: 8378 RVA: 0x0007C884 File Offset: 0x0007AA84
		// (set) Token: 0x060020BB RID: 8379 RVA: 0x0007C8A1 File Offset: 0x0007AAA1
		[XmlAttribute("NguoiKetthuc")]
		[Bindable(true)]
		public string NguoiKetthuc
		{
			get
			{
				return base.GetColumnValue<string>(NoitruGoinhapvien.Columns.NguoiKetthuc);
			}
			set
			{
				base.SetColumnValue(NoitruGoinhapvien.Columns.NguoiKetthuc, value);
			}
		}

		// Token: 0x17000C84 RID: 3204
		// (get) Token: 0x060020BC RID: 8380 RVA: 0x0007C8B4 File Offset: 0x0007AAB4
		// (set) Token: 0x060020BD RID: 8381 RVA: 0x0007C8D1 File Offset: 0x0007AAD1
		[Bindable(true)]
		[XmlAttribute("TrangthaiHuy")]
		public int? TrangthaiHuy
		{
			get
			{
				return base.GetColumnValue<int?>(NoitruGoinhapvien.Columns.TrangthaiHuy);
			}
			set
			{
				base.SetColumnValue(NoitruGoinhapvien.Columns.TrangthaiHuy, value);
			}
		}

		// Token: 0x17000C85 RID: 3205
		// (get) Token: 0x060020BE RID: 8382 RVA: 0x0007C8E8 File Offset: 0x0007AAE8
		// (set) Token: 0x060020BF RID: 8383 RVA: 0x0007C905 File Offset: 0x0007AB05
		[Bindable(true)]
		[XmlAttribute("SotienTralai")]
		public decimal? SotienTralai
		{
			get
			{
				return base.GetColumnValue<decimal?>(NoitruGoinhapvien.Columns.SotienTralai);
			}
			set
			{
				base.SetColumnValue(NoitruGoinhapvien.Columns.SotienTralai, value);
			}
		}

		// Token: 0x17000C86 RID: 3206
		// (get) Token: 0x060020C0 RID: 8384 RVA: 0x0007C91C File Offset: 0x0007AB1C
		// (set) Token: 0x060020C1 RID: 8385 RVA: 0x0007C939 File Offset: 0x0007AB39
		[Bindable(true)]
		[XmlAttribute("TrangthaiDattruoc")]
		public int? TrangthaiDattruoc
		{
			get
			{
				return base.GetColumnValue<int?>(NoitruGoinhapvien.Columns.TrangthaiDattruoc);
			}
			set
			{
				base.SetColumnValue(NoitruGoinhapvien.Columns.TrangthaiDattruoc, value);
			}
		}

		// Token: 0x17000C87 RID: 3207
		// (get) Token: 0x060020C2 RID: 8386 RVA: 0x0007C950 File Offset: 0x0007AB50
		// (set) Token: 0x060020C3 RID: 8387 RVA: 0x0007C96D File Offset: 0x0007AB6D
		[XmlAttribute("KetLuan")]
		[Bindable(true)]
		public string KetLuan
		{
			get
			{
				return base.GetColumnValue<string>(NoitruGoinhapvien.Columns.KetLuan);
			}
			set
			{
				base.SetColumnValue(NoitruGoinhapvien.Columns.KetLuan, value);
			}
		}

		// Token: 0x17000C88 RID: 3208
		// (get) Token: 0x060020C4 RID: 8388 RVA: 0x0007C980 File Offset: 0x0007AB80
		// (set) Token: 0x060020C5 RID: 8389 RVA: 0x0007C99D File Offset: 0x0007AB9D
		[XmlAttribute("IdKham")]
		[Bindable(true)]
		public int? IdKham
		{
			get
			{
				return base.GetColumnValue<int?>(NoitruGoinhapvien.Columns.IdKham);
			}
			set
			{
				base.SetColumnValue(NoitruGoinhapvien.Columns.IdKham, value);
			}
		}

		// Token: 0x17000C89 RID: 3209
		// (get) Token: 0x060020C6 RID: 8390 RVA: 0x0007C9B4 File Offset: 0x0007ABB4
		// (set) Token: 0x060020C7 RID: 8391 RVA: 0x0007C9D1 File Offset: 0x0007ABD1
		[Bindable(true)]
		[XmlAttribute("NgayThien")]
		public DateTime? NgayThien
		{
			get
			{
				return base.GetColumnValue<DateTime?>(NoitruGoinhapvien.Columns.NgayThien);
			}
			set
			{
				base.SetColumnValue(NoitruGoinhapvien.Columns.NgayThien, value);
			}
		}

		// Token: 0x17000C8A RID: 3210
		// (get) Token: 0x060020C8 RID: 8392 RVA: 0x0007C9E8 File Offset: 0x0007ABE8
		// (set) Token: 0x060020C9 RID: 8393 RVA: 0x0007CA05 File Offset: 0x0007AC05
		[Bindable(true)]
		[XmlAttribute("NguoiThien")]
		public string NguoiThien
		{
			get
			{
				return base.GetColumnValue<string>(NoitruGoinhapvien.Columns.NguoiThien);
			}
			set
			{
				base.SetColumnValue(NoitruGoinhapvien.Columns.NguoiThien, value);
			}
		}

		// Token: 0x060020CA RID: 8394 RVA: 0x0007CA18 File Offset: 0x0007AC18
		public static void Insert(string varMaLuotkham, int varIdBenhnhan, string varMaDoitruongKcb, int? varIdGoi, int? varSoNgay, decimal? varSoTien, DateTime? varNgayHethan, DateTime? varNgayTao, string varNguoiTao, int? varTrangThai, byte? varTrangthaiXacnhan, int? varIdNhanvien, byte? varTrangthaiThanhtoan, DateTime? varNgayKichhoat, string varNguoiKichhoat, int? varIdThanhtoan, string varMotaThem, int? varNoiTru, int? varIdKhoa, int? varIdBuong, int? varFromIdGoiDvu, DateTime? varNgaySua, string varNguoiSua, string varKydoChuyen, DateTime? varNgayKetthuc, string varNguoiKetthuc, int? varTrangthaiHuy, decimal? varSotienTralai, int? varTrangthaiDattruoc, string varKetLuan, int? varIdKham, DateTime? varNgayThien, string varNguoiThien)
		{
			NoitruGoinhapvien noitruGoinhapvien = new NoitruGoinhapvien();
			noitruGoinhapvien.MaLuotkham = varMaLuotkham;
			noitruGoinhapvien.IdBenhnhan = varIdBenhnhan;
			noitruGoinhapvien.MaDoitruongKcb = varMaDoitruongKcb;
			noitruGoinhapvien.IdGoi = varIdGoi;
			noitruGoinhapvien.SoNgay = varSoNgay;
			noitruGoinhapvien.SoTien = varSoTien;
			noitruGoinhapvien.NgayHethan = varNgayHethan;
			noitruGoinhapvien.NgayTao = varNgayTao;
			noitruGoinhapvien.NguoiTao = varNguoiTao;
			noitruGoinhapvien.TrangThai = varTrangThai;
			noitruGoinhapvien.TrangthaiXacnhan = varTrangthaiXacnhan;
			noitruGoinhapvien.IdNhanvien = varIdNhanvien;
			noitruGoinhapvien.TrangthaiThanhtoan = varTrangthaiThanhtoan;
			noitruGoinhapvien.NgayKichhoat = varNgayKichhoat;
			noitruGoinhapvien.NguoiKichhoat = varNguoiKichhoat;
			noitruGoinhapvien.IdThanhtoan = varIdThanhtoan;
			noitruGoinhapvien.MotaThem = varMotaThem;
			noitruGoinhapvien.NoiTru = varNoiTru;
			noitruGoinhapvien.IdKhoa = varIdKhoa;
			noitruGoinhapvien.IdBuong = varIdBuong;
			noitruGoinhapvien.FromIdGoiDvu = varFromIdGoiDvu;
			noitruGoinhapvien.NgaySua = varNgaySua;
			noitruGoinhapvien.NguoiSua = varNguoiSua;
			noitruGoinhapvien.KydoChuyen = varKydoChuyen;
			noitruGoinhapvien.NgayKetthuc = varNgayKetthuc;
			noitruGoinhapvien.NguoiKetthuc = varNguoiKetthuc;
			noitruGoinhapvien.TrangthaiHuy = varTrangthaiHuy;
			noitruGoinhapvien.SotienTralai = varSotienTralai;
			noitruGoinhapvien.TrangthaiDattruoc = varTrangthaiDattruoc;
			noitruGoinhapvien.KetLuan = varKetLuan;
			noitruGoinhapvien.IdKham = varIdKham;
			noitruGoinhapvien.NgayThien = varNgayThien;
			noitruGoinhapvien.NguoiThien = varNguoiThien;
			if (HttpContext.Current != null)
			{
				noitruGoinhapvien.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				noitruGoinhapvien.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x060020CB RID: 8395 RVA: 0x0007CB90 File Offset: 0x0007AD90
		public static void Update(int varId, string varMaLuotkham, int varIdBenhnhan, string varMaDoitruongKcb, int? varIdGoi, int? varSoNgay, decimal? varSoTien, DateTime? varNgayHethan, DateTime? varNgayTao, string varNguoiTao, int? varTrangThai, byte? varTrangthaiXacnhan, int? varIdNhanvien, byte? varTrangthaiThanhtoan, DateTime? varNgayKichhoat, string varNguoiKichhoat, int? varIdThanhtoan, string varMotaThem, int? varNoiTru, int? varIdKhoa, int? varIdBuong, int? varFromIdGoiDvu, DateTime? varNgaySua, string varNguoiSua, string varKydoChuyen, DateTime? varNgayKetthuc, string varNguoiKetthuc, int? varTrangthaiHuy, decimal? varSotienTralai, int? varTrangthaiDattruoc, string varKetLuan, int? varIdKham, DateTime? varNgayThien, string varNguoiThien)
		{
			NoitruGoinhapvien noitruGoinhapvien = new NoitruGoinhapvien();
			noitruGoinhapvien.Id = varId;
			noitruGoinhapvien.MaLuotkham = varMaLuotkham;
			noitruGoinhapvien.IdBenhnhan = varIdBenhnhan;
			noitruGoinhapvien.MaDoitruongKcb = varMaDoitruongKcb;
			noitruGoinhapvien.IdGoi = varIdGoi;
			noitruGoinhapvien.SoNgay = varSoNgay;
			noitruGoinhapvien.SoTien = varSoTien;
			noitruGoinhapvien.NgayHethan = varNgayHethan;
			noitruGoinhapvien.NgayTao = varNgayTao;
			noitruGoinhapvien.NguoiTao = varNguoiTao;
			noitruGoinhapvien.TrangThai = varTrangThai;
			noitruGoinhapvien.TrangthaiXacnhan = varTrangthaiXacnhan;
			noitruGoinhapvien.IdNhanvien = varIdNhanvien;
			noitruGoinhapvien.TrangthaiThanhtoan = varTrangthaiThanhtoan;
			noitruGoinhapvien.NgayKichhoat = varNgayKichhoat;
			noitruGoinhapvien.NguoiKichhoat = varNguoiKichhoat;
			noitruGoinhapvien.IdThanhtoan = varIdThanhtoan;
			noitruGoinhapvien.MotaThem = varMotaThem;
			noitruGoinhapvien.NoiTru = varNoiTru;
			noitruGoinhapvien.IdKhoa = varIdKhoa;
			noitruGoinhapvien.IdBuong = varIdBuong;
			noitruGoinhapvien.FromIdGoiDvu = varFromIdGoiDvu;
			noitruGoinhapvien.NgaySua = varNgaySua;
			noitruGoinhapvien.NguoiSua = varNguoiSua;
			noitruGoinhapvien.KydoChuyen = varKydoChuyen;
			noitruGoinhapvien.NgayKetthuc = varNgayKetthuc;
			noitruGoinhapvien.NguoiKetthuc = varNguoiKetthuc;
			noitruGoinhapvien.TrangthaiHuy = varTrangthaiHuy;
			noitruGoinhapvien.SotienTralai = varSotienTralai;
			noitruGoinhapvien.TrangthaiDattruoc = varTrangthaiDattruoc;
			noitruGoinhapvien.KetLuan = varKetLuan;
			noitruGoinhapvien.IdKham = varIdKham;
			noitruGoinhapvien.NgayThien = varNgayThien;
			noitruGoinhapvien.NguoiThien = varNguoiThien;
			noitruGoinhapvien.IsNew = false;
			if (HttpContext.Current != null)
			{
				noitruGoinhapvien.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				noitruGoinhapvien.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000C8B RID: 3211
		// (get) Token: 0x060020CC RID: 8396 RVA: 0x0007CD1C File Offset: 0x0007AF1C
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[0];
			}
		}

		// Token: 0x17000C8C RID: 3212
		// (get) Token: 0x060020CD RID: 8397 RVA: 0x0007CD40 File Offset: 0x0007AF40
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[1];
			}
		}

		// Token: 0x17000C8D RID: 3213
		// (get) Token: 0x060020CE RID: 8398 RVA: 0x0007CD64 File Offset: 0x0007AF64
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[2];
			}
		}

		// Token: 0x17000C8E RID: 3214
		// (get) Token: 0x060020CF RID: 8399 RVA: 0x0007CD88 File Offset: 0x0007AF88
		public static TableSchema.TableColumn MaDoitruongKcbColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[3];
			}
		}

		// Token: 0x17000C8F RID: 3215
		// (get) Token: 0x060020D0 RID: 8400 RVA: 0x0007CDAC File Offset: 0x0007AFAC
		public static TableSchema.TableColumn IdGoiColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[4];
			}
		}

		// Token: 0x17000C90 RID: 3216
		// (get) Token: 0x060020D1 RID: 8401 RVA: 0x0007CDD0 File Offset: 0x0007AFD0
		public static TableSchema.TableColumn SoNgayColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[5];
			}
		}

		// Token: 0x17000C91 RID: 3217
		// (get) Token: 0x060020D2 RID: 8402 RVA: 0x0007CDF4 File Offset: 0x0007AFF4
		public static TableSchema.TableColumn SoTienColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[6];
			}
		}

		// Token: 0x17000C92 RID: 3218
		// (get) Token: 0x060020D3 RID: 8403 RVA: 0x0007CE18 File Offset: 0x0007B018
		public static TableSchema.TableColumn NgayHethanColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[7];
			}
		}

		// Token: 0x17000C93 RID: 3219
		// (get) Token: 0x060020D4 RID: 8404 RVA: 0x0007CE3C File Offset: 0x0007B03C
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[8];
			}
		}

		// Token: 0x17000C94 RID: 3220
		// (get) Token: 0x060020D5 RID: 8405 RVA: 0x0007CE60 File Offset: 0x0007B060
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[9];
			}
		}

		// Token: 0x17000C95 RID: 3221
		// (get) Token: 0x060020D6 RID: 8406 RVA: 0x0007CE84 File Offset: 0x0007B084
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[10];
			}
		}

		// Token: 0x17000C96 RID: 3222
		// (get) Token: 0x060020D7 RID: 8407 RVA: 0x0007CEA8 File Offset: 0x0007B0A8
		public static TableSchema.TableColumn TrangthaiXacnhanColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[11];
			}
		}

		// Token: 0x17000C97 RID: 3223
		// (get) Token: 0x060020D8 RID: 8408 RVA: 0x0007CECC File Offset: 0x0007B0CC
		public static TableSchema.TableColumn IdNhanvienColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[12];
			}
		}

		// Token: 0x17000C98 RID: 3224
		// (get) Token: 0x060020D9 RID: 8409 RVA: 0x0007CEF0 File Offset: 0x0007B0F0
		public static TableSchema.TableColumn TrangthaiThanhtoanColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[13];
			}
		}

		// Token: 0x17000C99 RID: 3225
		// (get) Token: 0x060020DA RID: 8410 RVA: 0x0007CF14 File Offset: 0x0007B114
		public static TableSchema.TableColumn NgayKichhoatColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[14];
			}
		}

		// Token: 0x17000C9A RID: 3226
		// (get) Token: 0x060020DB RID: 8411 RVA: 0x0007CF38 File Offset: 0x0007B138
		public static TableSchema.TableColumn NguoiKichhoatColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[15];
			}
		}

		// Token: 0x17000C9B RID: 3227
		// (get) Token: 0x060020DC RID: 8412 RVA: 0x0007CF5C File Offset: 0x0007B15C
		public static TableSchema.TableColumn IdThanhtoanColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[16];
			}
		}

		// Token: 0x17000C9C RID: 3228
		// (get) Token: 0x060020DD RID: 8413 RVA: 0x0007CF80 File Offset: 0x0007B180
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[17];
			}
		}

		// Token: 0x17000C9D RID: 3229
		// (get) Token: 0x060020DE RID: 8414 RVA: 0x0007CFA4 File Offset: 0x0007B1A4
		public static TableSchema.TableColumn NoiTruColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[18];
			}
		}

		// Token: 0x17000C9E RID: 3230
		// (get) Token: 0x060020DF RID: 8415 RVA: 0x0007CFC8 File Offset: 0x0007B1C8
		public static TableSchema.TableColumn IdKhoaColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[19];
			}
		}

		// Token: 0x17000C9F RID: 3231
		// (get) Token: 0x060020E0 RID: 8416 RVA: 0x0007CFEC File Offset: 0x0007B1EC
		public static TableSchema.TableColumn IdBuongColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[20];
			}
		}

		// Token: 0x17000CA0 RID: 3232
		// (get) Token: 0x060020E1 RID: 8417 RVA: 0x0007D010 File Offset: 0x0007B210
		public static TableSchema.TableColumn FromIdGoiDvuColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[21];
			}
		}

		// Token: 0x17000CA1 RID: 3233
		// (get) Token: 0x060020E2 RID: 8418 RVA: 0x0007D034 File Offset: 0x0007B234
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[22];
			}
		}

		// Token: 0x17000CA2 RID: 3234
		// (get) Token: 0x060020E3 RID: 8419 RVA: 0x0007D058 File Offset: 0x0007B258
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[23];
			}
		}

		// Token: 0x17000CA3 RID: 3235
		// (get) Token: 0x060020E4 RID: 8420 RVA: 0x0007D07C File Offset: 0x0007B27C
		public static TableSchema.TableColumn KydoChuyenColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[24];
			}
		}

		// Token: 0x17000CA4 RID: 3236
		// (get) Token: 0x060020E5 RID: 8421 RVA: 0x0007D0A0 File Offset: 0x0007B2A0
		public static TableSchema.TableColumn NgayKetthucColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[25];
			}
		}

		// Token: 0x17000CA5 RID: 3237
		// (get) Token: 0x060020E6 RID: 8422 RVA: 0x0007D0C4 File Offset: 0x0007B2C4
		public static TableSchema.TableColumn NguoiKetthucColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[26];
			}
		}

		// Token: 0x17000CA6 RID: 3238
		// (get) Token: 0x060020E7 RID: 8423 RVA: 0x0007D0E8 File Offset: 0x0007B2E8
		public static TableSchema.TableColumn TrangthaiHuyColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[27];
			}
		}

		// Token: 0x17000CA7 RID: 3239
		// (get) Token: 0x060020E8 RID: 8424 RVA: 0x0007D10C File Offset: 0x0007B30C
		public static TableSchema.TableColumn SotienTralaiColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[28];
			}
		}

		// Token: 0x17000CA8 RID: 3240
		// (get) Token: 0x060020E9 RID: 8425 RVA: 0x0007D130 File Offset: 0x0007B330
		public static TableSchema.TableColumn TrangthaiDattruocColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[29];
			}
		}

		// Token: 0x17000CA9 RID: 3241
		// (get) Token: 0x060020EA RID: 8426 RVA: 0x0007D154 File Offset: 0x0007B354
		public static TableSchema.TableColumn KetLuanColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[30];
			}
		}

		// Token: 0x17000CAA RID: 3242
		// (get) Token: 0x060020EB RID: 8427 RVA: 0x0007D178 File Offset: 0x0007B378
		public static TableSchema.TableColumn IdKhamColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[31];
			}
		}

		// Token: 0x17000CAB RID: 3243
		// (get) Token: 0x060020EC RID: 8428 RVA: 0x0007D19C File Offset: 0x0007B39C
		public static TableSchema.TableColumn NgayThienColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[32];
			}
		}

		// Token: 0x17000CAC RID: 3244
		// (get) Token: 0x060020ED RID: 8429 RVA: 0x0007D1C0 File Offset: 0x0007B3C0
		public static TableSchema.TableColumn NguoiThienColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[33];
			}
		}

		// Token: 0x060020EE RID: 8430 RVA: 0x0007D1E4 File Offset: 0x0007B3E4
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060020EF RID: 8431 RVA: 0x0007D1FC File Offset: 0x0007B3FC
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060020F0 RID: 8432 RVA: 0x0007D214 File Offset: 0x0007B414
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060020F1 RID: 8433 RVA: 0x0007D21C File Offset: 0x0007B41C
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060020F2 RID: 8434 RVA: 0x0007D225 File Offset: 0x0007B425
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060020F3 RID: 8435 RVA: 0x0007D22E File Offset: 0x0007B42E
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060020F4 RID: 8436 RVA: 0x0007D238 File Offset: 0x0007B438
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060020F5 RID: 8437 RVA: 0x0007D250 File Offset: 0x0007B450
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060020F6 RID: 8438 RVA: 0x0007D268 File Offset: 0x0007B468
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060020F7 RID: 8439 RVA: 0x0007D280 File Offset: 0x0007B480
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060020F8 RID: 8440 RVA: 0x0007D298 File Offset: 0x0007B498
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060020F9 RID: 8441 RVA: 0x0007D2B0 File Offset: 0x0007B4B0
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060020FA RID: 8442 RVA: 0x0007D2C7 File Offset: 0x0007B4C7
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060020FB RID: 8443 RVA: 0x0007D2CF File Offset: 0x0007B4CF
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060020FC RID: 8444 RVA: 0x0007D2D7 File Offset: 0x0007B4D7
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060020FD RID: 8445 RVA: 0x0007D2E0 File Offset: 0x0007B4E0
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060020FE RID: 8446 RVA: 0x0007D2F8 File Offset: 0x0007B4F8
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060020FF RID: 8447 RVA: 0x0007D310 File Offset: 0x0007B510
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06002100 RID: 8448 RVA: 0x0007D328 File Offset: 0x0007B528
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06002101 RID: 8449 RVA: 0x0007D33F File Offset: 0x0007B53F
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06002102 RID: 8450 RVA: 0x0007D34C File Offset: 0x0007B54C
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06002103 RID: 8451 RVA: 0x0007D364 File Offset: 0x0007B564
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06002104 RID: 8452 RVA: 0x0007D37C File Offset: 0x0007B57C
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06002105 RID: 8453 RVA: 0x0007D394 File Offset: 0x0007B594
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06002106 RID: 8454 RVA: 0x0007D3AC File Offset: 0x0007B5AC
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06002107 RID: 8455 RVA: 0x0007D3C4 File Offset: 0x0007B5C4
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06002108 RID: 8456 RVA: 0x0007D3D0 File Offset: 0x0007B5D0
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06002109 RID: 8457 RVA: 0x0007D3E7 File Offset: 0x0007B5E7
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x0600210A RID: 8458 RVA: 0x0007D3F0 File Offset: 0x0007B5F0
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x0600210B RID: 8459 RVA: 0x0007D3FC File Offset: 0x0007B5FC
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x0600210C RID: 8460 RVA: 0x0007D413 File Offset: 0x0007B613
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x0600210D RID: 8461 RVA: 0x0007D41B File Offset: 0x0007B61B
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x0600210E RID: 8462 RVA: 0x0007D423 File Offset: 0x0007B623
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x0600210F RID: 8463 RVA: 0x0007D42C File Offset: 0x0007B62C
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06002110 RID: 8464 RVA: 0x0007D443 File Offset: 0x0007B643
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06002111 RID: 8465 RVA: 0x0007D44C File Offset: 0x0007B64C
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06002112 RID: 8466 RVA: 0x0007D463 File Offset: 0x0007B663
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06002113 RID: 8467 RVA: 0x0007D46C File Offset: 0x0007B66C
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06002114 RID: 8468 RVA: 0x0007D484 File Offset: 0x0007B684
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06002115 RID: 8469 RVA: 0x0007D49C File Offset: 0x0007B69C
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020000FC RID: 252
		public struct Columns
		{
			// Token: 0x040006D1 RID: 1745
			public static string Id = "id";

			// Token: 0x040006D2 RID: 1746
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x040006D3 RID: 1747
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x040006D4 RID: 1748
			public static string MaDoitruongKcb = "ma_doitruong_kcb";

			// Token: 0x040006D5 RID: 1749
			public static string IdGoi = "id_goi";

			// Token: 0x040006D6 RID: 1750
			public static string SoNgay = "so_ngay";

			// Token: 0x040006D7 RID: 1751
			public static string SoTien = "so_tien";

			// Token: 0x040006D8 RID: 1752
			public static string NgayHethan = "ngay_hethan";

			// Token: 0x040006D9 RID: 1753
			public static string NgayTao = "ngay_tao";

			// Token: 0x040006DA RID: 1754
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x040006DB RID: 1755
			public static string TrangThai = "trang_thai";

			// Token: 0x040006DC RID: 1756
			public static string TrangthaiXacnhan = "trangthai_xacnhan";

			// Token: 0x040006DD RID: 1757
			public static string IdNhanvien = "id_nhanvien";

			// Token: 0x040006DE RID: 1758
			public static string TrangthaiThanhtoan = "trangthai_thanhtoan";

			// Token: 0x040006DF RID: 1759
			public static string NgayKichhoat = "ngay_kichhoat";

			// Token: 0x040006E0 RID: 1760
			public static string NguoiKichhoat = "nguoi_kichhoat";

			// Token: 0x040006E1 RID: 1761
			public static string IdThanhtoan = "id_thanhtoan";

			// Token: 0x040006E2 RID: 1762
			public static string MotaThem = "mota_them";

			// Token: 0x040006E3 RID: 1763
			public static string NoiTru = "noi_tru";

			// Token: 0x040006E4 RID: 1764
			public static string IdKhoa = "id_khoa";

			// Token: 0x040006E5 RID: 1765
			public static string IdBuong = "id_buong";

			// Token: 0x040006E6 RID: 1766
			public static string FromIdGoiDvu = "FROM_ID_GOI_DVU";

			// Token: 0x040006E7 RID: 1767
			public static string NgaySua = "ngay_sua";

			// Token: 0x040006E8 RID: 1768
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x040006E9 RID: 1769
			public static string KydoChuyen = "kydo_chuyen";

			// Token: 0x040006EA RID: 1770
			public static string NgayKetthuc = "ngay_ketthuc";

			// Token: 0x040006EB RID: 1771
			public static string NguoiKetthuc = "nguoi_ketthuc";

			// Token: 0x040006EC RID: 1772
			public static string TrangthaiHuy = "trangthai_huy";

			// Token: 0x040006ED RID: 1773
			public static string SotienTralai = "sotien_tralai";

			// Token: 0x040006EE RID: 1774
			public static string TrangthaiDattruoc = "trangthai_dattruoc";

			// Token: 0x040006EF RID: 1775
			public static string KetLuan = "ket_luan";

			// Token: 0x040006F0 RID: 1776
			public static string IdKham = "id_kham";

			// Token: 0x040006F1 RID: 1777
			public static string NgayThien = "ngay_thien";

			// Token: 0x040006F2 RID: 1778
			public static string NguoiThien = "nguoi_thien";
		}
	}
}
