using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000183 RID: 387
	[Serializable]
	public class NoitruGoinhapvien : ActiveRecord<NoitruGoinhapvien>, IActiveRecord, IRecordBase
	{
		// Token: 0x06003402 RID: 13314 RVA: 0x000C5D2C File Offset: 0x000C3F2C
		public NoitruGoinhapvien()
		{
			NoitruGoinhapvien.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06003403 RID: 13315 RVA: 0x000C5D4B File Offset: 0x000C3F4B
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06003404 RID: 13316 RVA: 0x000C5D58 File Offset: 0x000C3F58
		public NoitruGoinhapvien(bool useDatabaseDefaults)
		{
			NoitruGoinhapvien.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06003405 RID: 13317 RVA: 0x000C5D8A File Offset: 0x000C3F8A
		public NoitruGoinhapvien(object keyID)
		{
			NoitruGoinhapvien.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06003406 RID: 13318 RVA: 0x000C5DAA File Offset: 0x000C3FAA
		public NoitruGoinhapvien(string columnName, object columnValue)
		{
			NoitruGoinhapvien.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06003407 RID: 13319 RVA: 0x000C5DCB File Offset: 0x000C3FCB
		protected static void SetSQLProps()
		{
			NoitruGoinhapvien.GetTableSchema();
		}

		// Token: 0x06003408 RID: 13320 RVA: 0x000C5DD4 File Offset: 0x000C3FD4
		public static Query CreateQuery()
		{
			return new Query(NoitruGoinhapvien.Schema);
		}

		// Token: 0x1700142A RID: 5162
		// (get) Token: 0x06003409 RID: 13321 RVA: 0x000C5DF0 File Offset: 0x000C3FF0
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

		// Token: 0x0600340A RID: 13322 RVA: 0x000C5E1C File Offset: 0x000C401C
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

		// Token: 0x1700142B RID: 5163
		// (get) Token: 0x0600340B RID: 13323 RVA: 0x000C6F0C File Offset: 0x000C510C
		// (set) Token: 0x0600340C RID: 13324 RVA: 0x000C6F29 File Offset: 0x000C5129
		[XmlAttribute("Id")]
		[Bindable(true)]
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

		// Token: 0x1700142C RID: 5164
		// (get) Token: 0x0600340D RID: 13325 RVA: 0x000C6F40 File Offset: 0x000C5140
		// (set) Token: 0x0600340E RID: 13326 RVA: 0x000C6F5D File Offset: 0x000C515D
		[Bindable(true)]
		[XmlAttribute("MaLuotkham")]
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

		// Token: 0x1700142D RID: 5165
		// (get) Token: 0x0600340F RID: 13327 RVA: 0x000C6F70 File Offset: 0x000C5170
		// (set) Token: 0x06003410 RID: 13328 RVA: 0x000C6F8D File Offset: 0x000C518D
		[XmlAttribute("IdBenhnhan")]
		[Bindable(true)]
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

		// Token: 0x1700142E RID: 5166
		// (get) Token: 0x06003411 RID: 13329 RVA: 0x000C6FA4 File Offset: 0x000C51A4
		// (set) Token: 0x06003412 RID: 13330 RVA: 0x000C6FC1 File Offset: 0x000C51C1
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

		// Token: 0x1700142F RID: 5167
		// (get) Token: 0x06003413 RID: 13331 RVA: 0x000C6FD4 File Offset: 0x000C51D4
		// (set) Token: 0x06003414 RID: 13332 RVA: 0x000C6FF1 File Offset: 0x000C51F1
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

		// Token: 0x17001430 RID: 5168
		// (get) Token: 0x06003415 RID: 13333 RVA: 0x000C7008 File Offset: 0x000C5208
		// (set) Token: 0x06003416 RID: 13334 RVA: 0x000C7025 File Offset: 0x000C5225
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

		// Token: 0x17001431 RID: 5169
		// (get) Token: 0x06003417 RID: 13335 RVA: 0x000C703C File Offset: 0x000C523C
		// (set) Token: 0x06003418 RID: 13336 RVA: 0x000C7059 File Offset: 0x000C5259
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

		// Token: 0x17001432 RID: 5170
		// (get) Token: 0x06003419 RID: 13337 RVA: 0x000C7070 File Offset: 0x000C5270
		// (set) Token: 0x0600341A RID: 13338 RVA: 0x000C708D File Offset: 0x000C528D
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

		// Token: 0x17001433 RID: 5171
		// (get) Token: 0x0600341B RID: 13339 RVA: 0x000C70A4 File Offset: 0x000C52A4
		// (set) Token: 0x0600341C RID: 13340 RVA: 0x000C70C1 File Offset: 0x000C52C1
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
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

		// Token: 0x17001434 RID: 5172
		// (get) Token: 0x0600341D RID: 13341 RVA: 0x000C70D8 File Offset: 0x000C52D8
		// (set) Token: 0x0600341E RID: 13342 RVA: 0x000C70F5 File Offset: 0x000C52F5
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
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

		// Token: 0x17001435 RID: 5173
		// (get) Token: 0x0600341F RID: 13343 RVA: 0x000C7108 File Offset: 0x000C5308
		// (set) Token: 0x06003420 RID: 13344 RVA: 0x000C7125 File Offset: 0x000C5325
		[XmlAttribute("TrangThai")]
		[Bindable(true)]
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

		// Token: 0x17001436 RID: 5174
		// (get) Token: 0x06003421 RID: 13345 RVA: 0x000C713C File Offset: 0x000C533C
		// (set) Token: 0x06003422 RID: 13346 RVA: 0x000C7159 File Offset: 0x000C5359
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

		// Token: 0x17001437 RID: 5175
		// (get) Token: 0x06003423 RID: 13347 RVA: 0x000C7170 File Offset: 0x000C5370
		// (set) Token: 0x06003424 RID: 13348 RVA: 0x000C718D File Offset: 0x000C538D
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

		// Token: 0x17001438 RID: 5176
		// (get) Token: 0x06003425 RID: 13349 RVA: 0x000C71A4 File Offset: 0x000C53A4
		// (set) Token: 0x06003426 RID: 13350 RVA: 0x000C71C1 File Offset: 0x000C53C1
		[Bindable(true)]
		[XmlAttribute("TrangthaiThanhtoan")]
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

		// Token: 0x17001439 RID: 5177
		// (get) Token: 0x06003427 RID: 13351 RVA: 0x000C71D8 File Offset: 0x000C53D8
		// (set) Token: 0x06003428 RID: 13352 RVA: 0x000C71F5 File Offset: 0x000C53F5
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

		// Token: 0x1700143A RID: 5178
		// (get) Token: 0x06003429 RID: 13353 RVA: 0x000C720C File Offset: 0x000C540C
		// (set) Token: 0x0600342A RID: 13354 RVA: 0x000C7229 File Offset: 0x000C5429
		[Bindable(true)]
		[XmlAttribute("NguoiKichhoat")]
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

		// Token: 0x1700143B RID: 5179
		// (get) Token: 0x0600342B RID: 13355 RVA: 0x000C723C File Offset: 0x000C543C
		// (set) Token: 0x0600342C RID: 13356 RVA: 0x000C7259 File Offset: 0x000C5459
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

		// Token: 0x1700143C RID: 5180
		// (get) Token: 0x0600342D RID: 13357 RVA: 0x000C7270 File Offset: 0x000C5470
		// (set) Token: 0x0600342E RID: 13358 RVA: 0x000C728D File Offset: 0x000C548D
		[XmlAttribute("MotaThem")]
		[Bindable(true)]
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

		// Token: 0x1700143D RID: 5181
		// (get) Token: 0x0600342F RID: 13359 RVA: 0x000C72A0 File Offset: 0x000C54A0
		// (set) Token: 0x06003430 RID: 13360 RVA: 0x000C72BD File Offset: 0x000C54BD
		[Bindable(true)]
		[XmlAttribute("NoiTru")]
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

		// Token: 0x1700143E RID: 5182
		// (get) Token: 0x06003431 RID: 13361 RVA: 0x000C72D4 File Offset: 0x000C54D4
		// (set) Token: 0x06003432 RID: 13362 RVA: 0x000C72F1 File Offset: 0x000C54F1
		[XmlAttribute("IdKhoa")]
		[Bindable(true)]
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

		// Token: 0x1700143F RID: 5183
		// (get) Token: 0x06003433 RID: 13363 RVA: 0x000C7308 File Offset: 0x000C5508
		// (set) Token: 0x06003434 RID: 13364 RVA: 0x000C7325 File Offset: 0x000C5525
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

		// Token: 0x17001440 RID: 5184
		// (get) Token: 0x06003435 RID: 13365 RVA: 0x000C733C File Offset: 0x000C553C
		// (set) Token: 0x06003436 RID: 13366 RVA: 0x000C7359 File Offset: 0x000C5559
		[XmlAttribute("FromIdGoiDvu")]
		[Bindable(true)]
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

		// Token: 0x17001441 RID: 5185
		// (get) Token: 0x06003437 RID: 13367 RVA: 0x000C7370 File Offset: 0x000C5570
		// (set) Token: 0x06003438 RID: 13368 RVA: 0x000C738D File Offset: 0x000C558D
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

		// Token: 0x17001442 RID: 5186
		// (get) Token: 0x06003439 RID: 13369 RVA: 0x000C73A4 File Offset: 0x000C55A4
		// (set) Token: 0x0600343A RID: 13370 RVA: 0x000C73C1 File Offset: 0x000C55C1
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

		// Token: 0x17001443 RID: 5187
		// (get) Token: 0x0600343B RID: 13371 RVA: 0x000C73D4 File Offset: 0x000C55D4
		// (set) Token: 0x0600343C RID: 13372 RVA: 0x000C73F1 File Offset: 0x000C55F1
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

		// Token: 0x17001444 RID: 5188
		// (get) Token: 0x0600343D RID: 13373 RVA: 0x000C7404 File Offset: 0x000C5604
		// (set) Token: 0x0600343E RID: 13374 RVA: 0x000C7421 File Offset: 0x000C5621
		[Bindable(true)]
		[XmlAttribute("NgayKetthuc")]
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

		// Token: 0x17001445 RID: 5189
		// (get) Token: 0x0600343F RID: 13375 RVA: 0x000C7438 File Offset: 0x000C5638
		// (set) Token: 0x06003440 RID: 13376 RVA: 0x000C7455 File Offset: 0x000C5655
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

		// Token: 0x17001446 RID: 5190
		// (get) Token: 0x06003441 RID: 13377 RVA: 0x000C7468 File Offset: 0x000C5668
		// (set) Token: 0x06003442 RID: 13378 RVA: 0x000C7485 File Offset: 0x000C5685
		[XmlAttribute("TrangthaiHuy")]
		[Bindable(true)]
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

		// Token: 0x17001447 RID: 5191
		// (get) Token: 0x06003443 RID: 13379 RVA: 0x000C749C File Offset: 0x000C569C
		// (set) Token: 0x06003444 RID: 13380 RVA: 0x000C74B9 File Offset: 0x000C56B9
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

		// Token: 0x17001448 RID: 5192
		// (get) Token: 0x06003445 RID: 13381 RVA: 0x000C74D0 File Offset: 0x000C56D0
		// (set) Token: 0x06003446 RID: 13382 RVA: 0x000C74ED File Offset: 0x000C56ED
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

		// Token: 0x17001449 RID: 5193
		// (get) Token: 0x06003447 RID: 13383 RVA: 0x000C7504 File Offset: 0x000C5704
		// (set) Token: 0x06003448 RID: 13384 RVA: 0x000C7521 File Offset: 0x000C5721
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

		// Token: 0x1700144A RID: 5194
		// (get) Token: 0x06003449 RID: 13385 RVA: 0x000C7534 File Offset: 0x000C5734
		// (set) Token: 0x0600344A RID: 13386 RVA: 0x000C7551 File Offset: 0x000C5751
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

		// Token: 0x1700144B RID: 5195
		// (get) Token: 0x0600344B RID: 13387 RVA: 0x000C7568 File Offset: 0x000C5768
		// (set) Token: 0x0600344C RID: 13388 RVA: 0x000C7585 File Offset: 0x000C5785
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

		// Token: 0x1700144C RID: 5196
		// (get) Token: 0x0600344D RID: 13389 RVA: 0x000C759C File Offset: 0x000C579C
		// (set) Token: 0x0600344E RID: 13390 RVA: 0x000C75B9 File Offset: 0x000C57B9
		[XmlAttribute("NguoiThien")]
		[Bindable(true)]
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

		// Token: 0x0600344F RID: 13391 RVA: 0x000C75CC File Offset: 0x000C57CC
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

		// Token: 0x06003450 RID: 13392 RVA: 0x000C7744 File Offset: 0x000C5944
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

		// Token: 0x1700144D RID: 5197
		// (get) Token: 0x06003451 RID: 13393 RVA: 0x000C78D0 File Offset: 0x000C5AD0
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[0];
			}
		}

		// Token: 0x1700144E RID: 5198
		// (get) Token: 0x06003452 RID: 13394 RVA: 0x000C78F4 File Offset: 0x000C5AF4
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[1];
			}
		}

		// Token: 0x1700144F RID: 5199
		// (get) Token: 0x06003453 RID: 13395 RVA: 0x000C7918 File Offset: 0x000C5B18
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[2];
			}
		}

		// Token: 0x17001450 RID: 5200
		// (get) Token: 0x06003454 RID: 13396 RVA: 0x000C793C File Offset: 0x000C5B3C
		public static TableSchema.TableColumn MaDoitruongKcbColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[3];
			}
		}

		// Token: 0x17001451 RID: 5201
		// (get) Token: 0x06003455 RID: 13397 RVA: 0x000C7960 File Offset: 0x000C5B60
		public static TableSchema.TableColumn IdGoiColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[4];
			}
		}

		// Token: 0x17001452 RID: 5202
		// (get) Token: 0x06003456 RID: 13398 RVA: 0x000C7984 File Offset: 0x000C5B84
		public static TableSchema.TableColumn SoNgayColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[5];
			}
		}

		// Token: 0x17001453 RID: 5203
		// (get) Token: 0x06003457 RID: 13399 RVA: 0x000C79A8 File Offset: 0x000C5BA8
		public static TableSchema.TableColumn SoTienColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[6];
			}
		}

		// Token: 0x17001454 RID: 5204
		// (get) Token: 0x06003458 RID: 13400 RVA: 0x000C79CC File Offset: 0x000C5BCC
		public static TableSchema.TableColumn NgayHethanColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[7];
			}
		}

		// Token: 0x17001455 RID: 5205
		// (get) Token: 0x06003459 RID: 13401 RVA: 0x000C79F0 File Offset: 0x000C5BF0
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[8];
			}
		}

		// Token: 0x17001456 RID: 5206
		// (get) Token: 0x0600345A RID: 13402 RVA: 0x000C7A14 File Offset: 0x000C5C14
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[9];
			}
		}

		// Token: 0x17001457 RID: 5207
		// (get) Token: 0x0600345B RID: 13403 RVA: 0x000C7A38 File Offset: 0x000C5C38
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[10];
			}
		}

		// Token: 0x17001458 RID: 5208
		// (get) Token: 0x0600345C RID: 13404 RVA: 0x000C7A5C File Offset: 0x000C5C5C
		public static TableSchema.TableColumn TrangthaiXacnhanColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[11];
			}
		}

		// Token: 0x17001459 RID: 5209
		// (get) Token: 0x0600345D RID: 13405 RVA: 0x000C7A80 File Offset: 0x000C5C80
		public static TableSchema.TableColumn IdNhanvienColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[12];
			}
		}

		// Token: 0x1700145A RID: 5210
		// (get) Token: 0x0600345E RID: 13406 RVA: 0x000C7AA4 File Offset: 0x000C5CA4
		public static TableSchema.TableColumn TrangthaiThanhtoanColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[13];
			}
		}

		// Token: 0x1700145B RID: 5211
		// (get) Token: 0x0600345F RID: 13407 RVA: 0x000C7AC8 File Offset: 0x000C5CC8
		public static TableSchema.TableColumn NgayKichhoatColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[14];
			}
		}

		// Token: 0x1700145C RID: 5212
		// (get) Token: 0x06003460 RID: 13408 RVA: 0x000C7AEC File Offset: 0x000C5CEC
		public static TableSchema.TableColumn NguoiKichhoatColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[15];
			}
		}

		// Token: 0x1700145D RID: 5213
		// (get) Token: 0x06003461 RID: 13409 RVA: 0x000C7B10 File Offset: 0x000C5D10
		public static TableSchema.TableColumn IdThanhtoanColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[16];
			}
		}

		// Token: 0x1700145E RID: 5214
		// (get) Token: 0x06003462 RID: 13410 RVA: 0x000C7B34 File Offset: 0x000C5D34
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[17];
			}
		}

		// Token: 0x1700145F RID: 5215
		// (get) Token: 0x06003463 RID: 13411 RVA: 0x000C7B58 File Offset: 0x000C5D58
		public static TableSchema.TableColumn NoiTruColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[18];
			}
		}

		// Token: 0x17001460 RID: 5216
		// (get) Token: 0x06003464 RID: 13412 RVA: 0x000C7B7C File Offset: 0x000C5D7C
		public static TableSchema.TableColumn IdKhoaColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[19];
			}
		}

		// Token: 0x17001461 RID: 5217
		// (get) Token: 0x06003465 RID: 13413 RVA: 0x000C7BA0 File Offset: 0x000C5DA0
		public static TableSchema.TableColumn IdBuongColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[20];
			}
		}

		// Token: 0x17001462 RID: 5218
		// (get) Token: 0x06003466 RID: 13414 RVA: 0x000C7BC4 File Offset: 0x000C5DC4
		public static TableSchema.TableColumn FromIdGoiDvuColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[21];
			}
		}

		// Token: 0x17001463 RID: 5219
		// (get) Token: 0x06003467 RID: 13415 RVA: 0x000C7BE8 File Offset: 0x000C5DE8
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[22];
			}
		}

		// Token: 0x17001464 RID: 5220
		// (get) Token: 0x06003468 RID: 13416 RVA: 0x000C7C0C File Offset: 0x000C5E0C
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[23];
			}
		}

		// Token: 0x17001465 RID: 5221
		// (get) Token: 0x06003469 RID: 13417 RVA: 0x000C7C30 File Offset: 0x000C5E30
		public static TableSchema.TableColumn KydoChuyenColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[24];
			}
		}

		// Token: 0x17001466 RID: 5222
		// (get) Token: 0x0600346A RID: 13418 RVA: 0x000C7C54 File Offset: 0x000C5E54
		public static TableSchema.TableColumn NgayKetthucColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[25];
			}
		}

		// Token: 0x17001467 RID: 5223
		// (get) Token: 0x0600346B RID: 13419 RVA: 0x000C7C78 File Offset: 0x000C5E78
		public static TableSchema.TableColumn NguoiKetthucColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[26];
			}
		}

		// Token: 0x17001468 RID: 5224
		// (get) Token: 0x0600346C RID: 13420 RVA: 0x000C7C9C File Offset: 0x000C5E9C
		public static TableSchema.TableColumn TrangthaiHuyColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[27];
			}
		}

		// Token: 0x17001469 RID: 5225
		// (get) Token: 0x0600346D RID: 13421 RVA: 0x000C7CC0 File Offset: 0x000C5EC0
		public static TableSchema.TableColumn SotienTralaiColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[28];
			}
		}

		// Token: 0x1700146A RID: 5226
		// (get) Token: 0x0600346E RID: 13422 RVA: 0x000C7CE4 File Offset: 0x000C5EE4
		public static TableSchema.TableColumn TrangthaiDattruocColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[29];
			}
		}

		// Token: 0x1700146B RID: 5227
		// (get) Token: 0x0600346F RID: 13423 RVA: 0x000C7D08 File Offset: 0x000C5F08
		public static TableSchema.TableColumn KetLuanColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[30];
			}
		}

		// Token: 0x1700146C RID: 5228
		// (get) Token: 0x06003470 RID: 13424 RVA: 0x000C7D2C File Offset: 0x000C5F2C
		public static TableSchema.TableColumn IdKhamColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[31];
			}
		}

		// Token: 0x1700146D RID: 5229
		// (get) Token: 0x06003471 RID: 13425 RVA: 0x000C7D50 File Offset: 0x000C5F50
		public static TableSchema.TableColumn NgayThienColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[32];
			}
		}

		// Token: 0x1700146E RID: 5230
		// (get) Token: 0x06003472 RID: 13426 RVA: 0x000C7D74 File Offset: 0x000C5F74
		public static TableSchema.TableColumn NguoiThienColumn
		{
			get
			{
				return NoitruGoinhapvien.Schema.Columns[33];
			}
		}

		// Token: 0x06003473 RID: 13427 RVA: 0x000C7D98 File Offset: 0x000C5F98
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06003474 RID: 13428 RVA: 0x000C7DB0 File Offset: 0x000C5FB0
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06003475 RID: 13429 RVA: 0x000C7DC8 File Offset: 0x000C5FC8
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06003476 RID: 13430 RVA: 0x000C7DD0 File Offset: 0x000C5FD0
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003477 RID: 13431 RVA: 0x000C7DD9 File Offset: 0x000C5FD9
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003478 RID: 13432 RVA: 0x000C7DE2 File Offset: 0x000C5FE2
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003479 RID: 13433 RVA: 0x000C7DEC File Offset: 0x000C5FEC
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x0600347A RID: 13434 RVA: 0x000C7E04 File Offset: 0x000C6004
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x0600347B RID: 13435 RVA: 0x000C7E1C File Offset: 0x000C601C
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x0600347C RID: 13436 RVA: 0x000C7E34 File Offset: 0x000C6034
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x0600347D RID: 13437 RVA: 0x000C7E4C File Offset: 0x000C604C
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x0600347E RID: 13438 RVA: 0x000C7E64 File Offset: 0x000C6064
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x0600347F RID: 13439 RVA: 0x000C7E7B File Offset: 0x000C607B
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06003480 RID: 13440 RVA: 0x000C7E83 File Offset: 0x000C6083
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06003481 RID: 13441 RVA: 0x000C7E8B File Offset: 0x000C608B
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06003482 RID: 13442 RVA: 0x000C7E94 File Offset: 0x000C6094
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06003483 RID: 13443 RVA: 0x000C7EAC File Offset: 0x000C60AC
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06003484 RID: 13444 RVA: 0x000C7EC4 File Offset: 0x000C60C4
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06003485 RID: 13445 RVA: 0x000C7EDC File Offset: 0x000C60DC
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06003486 RID: 13446 RVA: 0x000C7EF3 File Offset: 0x000C60F3
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06003487 RID: 13447 RVA: 0x000C7F00 File Offset: 0x000C6100
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06003488 RID: 13448 RVA: 0x000C7F18 File Offset: 0x000C6118
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06003489 RID: 13449 RVA: 0x000C7F30 File Offset: 0x000C6130
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x0600348A RID: 13450 RVA: 0x000C7F48 File Offset: 0x000C6148
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x0600348B RID: 13451 RVA: 0x000C7F60 File Offset: 0x000C6160
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x0600348C RID: 13452 RVA: 0x000C7F78 File Offset: 0x000C6178
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x0600348D RID: 13453 RVA: 0x000C7F84 File Offset: 0x000C6184
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x0600348E RID: 13454 RVA: 0x000C7F9B File Offset: 0x000C619B
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x0600348F RID: 13455 RVA: 0x000C7FA4 File Offset: 0x000C61A4
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06003490 RID: 13456 RVA: 0x000C7FB0 File Offset: 0x000C61B0
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06003491 RID: 13457 RVA: 0x000C7FC7 File Offset: 0x000C61C7
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06003492 RID: 13458 RVA: 0x000C7FCF File Offset: 0x000C61CF
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06003493 RID: 13459 RVA: 0x000C7FD7 File Offset: 0x000C61D7
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06003494 RID: 13460 RVA: 0x000C7FE0 File Offset: 0x000C61E0
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06003495 RID: 13461 RVA: 0x000C7FF7 File Offset: 0x000C61F7
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06003496 RID: 13462 RVA: 0x000C8000 File Offset: 0x000C6200
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06003497 RID: 13463 RVA: 0x000C8017 File Offset: 0x000C6217
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06003498 RID: 13464 RVA: 0x000C8020 File Offset: 0x000C6220
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06003499 RID: 13465 RVA: 0x000C8038 File Offset: 0x000C6238
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x0600349A RID: 13466 RVA: 0x000C8050 File Offset: 0x000C6250
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000184 RID: 388
		public struct Columns
		{
			// Token: 0x04000AF0 RID: 2800
			public static string Id = "id";

			// Token: 0x04000AF1 RID: 2801
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x04000AF2 RID: 2802
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x04000AF3 RID: 2803
			public static string MaDoitruongKcb = "ma_doitruong_kcb";

			// Token: 0x04000AF4 RID: 2804
			public static string IdGoi = "id_goi";

			// Token: 0x04000AF5 RID: 2805
			public static string SoNgay = "so_ngay";

			// Token: 0x04000AF6 RID: 2806
			public static string SoTien = "so_tien";

			// Token: 0x04000AF7 RID: 2807
			public static string NgayHethan = "ngay_hethan";

			// Token: 0x04000AF8 RID: 2808
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000AF9 RID: 2809
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000AFA RID: 2810
			public static string TrangThai = "trang_thai";

			// Token: 0x04000AFB RID: 2811
			public static string TrangthaiXacnhan = "trangthai_xacnhan";

			// Token: 0x04000AFC RID: 2812
			public static string IdNhanvien = "id_nhanvien";

			// Token: 0x04000AFD RID: 2813
			public static string TrangthaiThanhtoan = "trangthai_thanhtoan";

			// Token: 0x04000AFE RID: 2814
			public static string NgayKichhoat = "ngay_kichhoat";

			// Token: 0x04000AFF RID: 2815
			public static string NguoiKichhoat = "nguoi_kichhoat";

			// Token: 0x04000B00 RID: 2816
			public static string IdThanhtoan = "id_thanhtoan";

			// Token: 0x04000B01 RID: 2817
			public static string MotaThem = "mota_them";

			// Token: 0x04000B02 RID: 2818
			public static string NoiTru = "noi_tru";

			// Token: 0x04000B03 RID: 2819
			public static string IdKhoa = "id_khoa";

			// Token: 0x04000B04 RID: 2820
			public static string IdBuong = "id_buong";

			// Token: 0x04000B05 RID: 2821
			public static string FromIdGoiDvu = "FROM_ID_GOI_DVU";

			// Token: 0x04000B06 RID: 2822
			public static string NgaySua = "ngay_sua";

			// Token: 0x04000B07 RID: 2823
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000B08 RID: 2824
			public static string KydoChuyen = "kydo_chuyen";

			// Token: 0x04000B09 RID: 2825
			public static string NgayKetthuc = "ngay_ketthuc";

			// Token: 0x04000B0A RID: 2826
			public static string NguoiKetthuc = "nguoi_ketthuc";

			// Token: 0x04000B0B RID: 2827
			public static string TrangthaiHuy = "trangthai_huy";

			// Token: 0x04000B0C RID: 2828
			public static string SotienTralai = "sotien_tralai";

			// Token: 0x04000B0D RID: 2829
			public static string TrangthaiDattruoc = "trangthai_dattruoc";

			// Token: 0x04000B0E RID: 2830
			public static string KetLuan = "ket_luan";

			// Token: 0x04000B0F RID: 2831
			public static string IdKham = "id_kham";

			// Token: 0x04000B10 RID: 2832
			public static string NgayThien = "ngay_thien";

			// Token: 0x04000B11 RID: 2833
			public static string NguoiThien = "nguoi_thien";
		}
	}
}
