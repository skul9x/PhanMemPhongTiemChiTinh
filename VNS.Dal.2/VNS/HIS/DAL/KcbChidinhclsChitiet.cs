using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000BF RID: 191
	[Serializable]
	public class KcbChidinhclsChitiet : ActiveRecord<KcbChidinhclsChitiet>, IActiveRecord, IRecordBase
	{
		// Token: 0x0600183E RID: 6206 RVA: 0x0005B294 File Offset: 0x00059494
		public KcbChidinhclsChitiet()
		{
			KcbChidinhclsChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x0600183F RID: 6207 RVA: 0x0005B2B3 File Offset: 0x000594B3
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06001840 RID: 6208 RVA: 0x0005B2C0 File Offset: 0x000594C0
		public KcbChidinhclsChitiet(bool useDatabaseDefaults)
		{
			KcbChidinhclsChitiet.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06001841 RID: 6209 RVA: 0x0005B2F2 File Offset: 0x000594F2
		public KcbChidinhclsChitiet(object keyID)
		{
			KcbChidinhclsChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06001842 RID: 6210 RVA: 0x0005B312 File Offset: 0x00059512
		public KcbChidinhclsChitiet(string columnName, object columnValue)
		{
			KcbChidinhclsChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06001843 RID: 6211 RVA: 0x0005B333 File Offset: 0x00059533
		protected static void SetSQLProps()
		{
			KcbChidinhclsChitiet.GetTableSchema();
		}

		// Token: 0x06001844 RID: 6212 RVA: 0x0005B33C File Offset: 0x0005953C
		public static Query CreateQuery()
		{
			return new Query(KcbChidinhclsChitiet.Schema);
		}

		// Token: 0x17000955 RID: 2389
		// (get) Token: 0x06001845 RID: 6213 RVA: 0x0005B358 File Offset: 0x00059558
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<KcbChidinhclsChitiet>.BaseSchema == null)
				{
					KcbChidinhclsChitiet.SetSQLProps();
				}
				return RecordBase<KcbChidinhclsChitiet>.BaseSchema;
			}
		}

		// Token: 0x06001846 RID: 6214 RVA: 0x0005B384 File Offset: 0x00059584
		private static void GetTableSchema()
		{
			if (!RecordBase<KcbChidinhclsChitiet>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("kcb_chidinhcls_chitiet", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_chitietchidinh";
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
				tableColumn2.ColumnName = "id_kham";
				tableColumn2.DataType = DbType.Int64;
				tableColumn2.MaxLength = 0;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = true;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "((-1))";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "id_chidinh";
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
				tableColumn4.ColumnName = "id_chidinh_chuyengoi";
				tableColumn4.DataType = DbType.Int64;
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
				tableColumn5.ColumnName = "id_dichvu";
				tableColumn5.DataType = DbType.Int16;
				tableColumn5.MaxLength = 0;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = true;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "((0))";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "id_chitietdichvu";
				tableColumn6.DataType = DbType.Int32;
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
				tableColumn7.ColumnName = "ptram_bhyt_goc";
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
				tableColumn8.ColumnName = "ptram_bhyt";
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
				tableColumn9.ColumnName = "gia_danhmuc";
				tableColumn9.DataType = DbType.Currency;
				tableColumn9.MaxLength = 0;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = false;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "madoituong_gia";
				tableColumn10.DataType = DbType.String;
				tableColumn10.MaxLength = 5;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "don_gia";
				tableColumn11.DataType = DbType.Currency;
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
				tableColumn12.ColumnName = "phu_thu";
				tableColumn12.DataType = DbType.Currency;
				tableColumn12.MaxLength = 0;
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
				tableColumn14.ColumnName = "id_loaichidinh";
				tableColumn14.DataType = DbType.Byte;
				tableColumn14.MaxLength = 0;
				tableColumn14.AutoIncrement = false;
				tableColumn14.IsNullable = true;
				tableColumn14.IsPrimaryKey = false;
				tableColumn14.IsForeignKey = false;
				tableColumn14.IsReadOnly = false;
				tableColumn14.DefaultSetting = "((0))";
				tableColumn14.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn14);
				TableSchema.TableColumn tableColumn15 = new TableSchema.TableColumn(table);
				tableColumn15.ColumnName = "ngay_tao";
				tableColumn15.DataType = DbType.DateTime;
				tableColumn15.MaxLength = 0;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = true;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				tableColumn15.DefaultSetting = "(getdate())";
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
				tableColumn17.ColumnName = "nguoi_sua";
				tableColumn17.DataType = DbType.String;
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
				tableColumn18.ColumnName = "trangthai_thanhtoan";
				tableColumn18.DataType = DbType.Byte;
				tableColumn18.MaxLength = 0;
				tableColumn18.AutoIncrement = false;
				tableColumn18.IsNullable = true;
				tableColumn18.IsPrimaryKey = false;
				tableColumn18.IsForeignKey = false;
				tableColumn18.IsReadOnly = false;
				tableColumn18.DefaultSetting = "((0))";
				tableColumn18.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn18);
				TableSchema.TableColumn tableColumn19 = new TableSchema.TableColumn(table);
				tableColumn19.ColumnName = "ngay_thanhtoan";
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
				tableColumn20.ColumnName = "trangthai_huy";
				tableColumn20.DataType = DbType.Byte;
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
				tableColumn21.ColumnName = "tu_tuc";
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
				TableSchema.TableColumn tableColumn22 = new TableSchema.TableColumn(table);
				tableColumn22.ColumnName = "loai_chietkhau";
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
				tableColumn23.ColumnName = "id_doituong_kcb";
				tableColumn23.DataType = DbType.Int16;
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
				tableColumn24.ColumnName = "id_benhnhan";
				tableColumn24.DataType = DbType.Int64;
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
				tableColumn25.ColumnName = "ma_luotkham";
				tableColumn25.DataType = DbType.String;
				tableColumn25.MaxLength = 10;
				tableColumn25.AutoIncrement = false;
				tableColumn25.IsNullable = true;
				tableColumn25.IsPrimaryKey = false;
				tableColumn25.IsForeignKey = false;
				tableColumn25.IsReadOnly = false;
				tableColumn25.DefaultSetting = "";
				tableColumn25.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn25);
				TableSchema.TableColumn tableColumn26 = new TableSchema.TableColumn(table);
				tableColumn26.ColumnName = "so_luong";
				tableColumn26.DataType = DbType.Decimal;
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
				tableColumn27.ColumnName = "trang_thai";
				tableColumn27.DataType = DbType.Byte;
				tableColumn27.MaxLength = 0;
				tableColumn27.AutoIncrement = false;
				tableColumn27.IsNullable = true;
				tableColumn27.IsPrimaryKey = false;
				tableColumn27.IsForeignKey = false;
				tableColumn27.IsReadOnly = false;
				tableColumn27.DefaultSetting = "((0))";
				tableColumn27.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn27);
				TableSchema.TableColumn tableColumn28 = new TableSchema.TableColumn(table);
				tableColumn28.ColumnName = "trangthai_bhyt";
				tableColumn28.DataType = DbType.Byte;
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
				tableColumn29.ColumnName = "hienthi_baocao";
				tableColumn29.DataType = DbType.Byte;
				tableColumn29.MaxLength = 0;
				tableColumn29.AutoIncrement = false;
				tableColumn29.IsNullable = false;
				tableColumn29.IsPrimaryKey = false;
				tableColumn29.IsForeignKey = false;
				tableColumn29.IsReadOnly = false;
				tableColumn29.DefaultSetting = "((1))";
				tableColumn29.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn29);
				TableSchema.TableColumn tableColumn30 = new TableSchema.TableColumn(table);
				tableColumn30.ColumnName = "bhyt_chitra";
				tableColumn30.DataType = DbType.Decimal;
				tableColumn30.MaxLength = 0;
				tableColumn30.AutoIncrement = false;
				tableColumn30.IsNullable = true;
				tableColumn30.IsPrimaryKey = false;
				tableColumn30.IsForeignKey = false;
				tableColumn30.IsReadOnly = false;
				tableColumn30.DefaultSetting = "";
				tableColumn30.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn30);
				TableSchema.TableColumn tableColumn31 = new TableSchema.TableColumn(table);
				tableColumn31.ColumnName = "bnhan_chitra";
				tableColumn31.DataType = DbType.Decimal;
				tableColumn31.MaxLength = 0;
				tableColumn31.AutoIncrement = false;
				tableColumn31.IsNullable = true;
				tableColumn31.IsPrimaryKey = false;
				tableColumn31.IsForeignKey = false;
				tableColumn31.IsReadOnly = false;
				tableColumn31.DefaultSetting = "";
				tableColumn31.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn31);
				TableSchema.TableColumn tableColumn32 = new TableSchema.TableColumn(table);
				tableColumn32.ColumnName = "id_thanhtoan";
				tableColumn32.DataType = DbType.Int64;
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
				tableColumn33.ColumnName = "id_khoa_thuchien";
				tableColumn33.DataType = DbType.Int16;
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
				tableColumn34.ColumnName = "id_phong_thuchien";
				tableColumn34.DataType = DbType.Int16;
				tableColumn34.MaxLength = 0;
				tableColumn34.AutoIncrement = false;
				tableColumn34.IsNullable = true;
				tableColumn34.IsPrimaryKey = false;
				tableColumn34.IsForeignKey = false;
				tableColumn34.IsReadOnly = false;
				tableColumn34.DefaultSetting = "";
				tableColumn34.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn34);
				TableSchema.TableColumn tableColumn35 = new TableSchema.TableColumn(table);
				tableColumn35.ColumnName = "tile_chietkhau";
				tableColumn35.DataType = DbType.Decimal;
				tableColumn35.MaxLength = 0;
				tableColumn35.AutoIncrement = false;
				tableColumn35.IsNullable = true;
				tableColumn35.IsPrimaryKey = false;
				tableColumn35.IsForeignKey = false;
				tableColumn35.IsReadOnly = false;
				tableColumn35.DefaultSetting = "";
				tableColumn35.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn35);
				TableSchema.TableColumn tableColumn36 = new TableSchema.TableColumn(table);
				tableColumn36.ColumnName = "tien_chietkhau";
				tableColumn36.DataType = DbType.Decimal;
				tableColumn36.MaxLength = 0;
				tableColumn36.AutoIncrement = false;
				tableColumn36.IsNullable = true;
				tableColumn36.IsPrimaryKey = false;
				tableColumn36.IsForeignKey = false;
				tableColumn36.IsReadOnly = false;
				tableColumn36.DefaultSetting = "";
				tableColumn36.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn36);
				TableSchema.TableColumn tableColumn37 = new TableSchema.TableColumn(table);
				tableColumn37.ColumnName = "kieu_chietkhau";
				tableColumn37.DataType = DbType.String;
				tableColumn37.MaxLength = 5;
				tableColumn37.AutoIncrement = false;
				tableColumn37.IsNullable = true;
				tableColumn37.IsPrimaryKey = false;
				tableColumn37.IsForeignKey = false;
				tableColumn37.IsReadOnly = false;
				tableColumn37.DefaultSetting = "";
				tableColumn37.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn37);
				TableSchema.TableColumn tableColumn38 = new TableSchema.TableColumn(table);
				tableColumn38.ColumnName = "id_goi";
				tableColumn38.DataType = DbType.Int32;
				tableColumn38.MaxLength = 0;
				tableColumn38.AutoIncrement = false;
				tableColumn38.IsNullable = true;
				tableColumn38.IsPrimaryKey = false;
				tableColumn38.IsForeignKey = false;
				tableColumn38.IsReadOnly = false;
				tableColumn38.DefaultSetting = "";
				tableColumn38.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn38);
				TableSchema.TableColumn tableColumn39 = new TableSchema.TableColumn(table);
				tableColumn39.ColumnName = "trong_goi";
				tableColumn39.DataType = DbType.Byte;
				tableColumn39.MaxLength = 0;
				tableColumn39.AutoIncrement = false;
				tableColumn39.IsNullable = true;
				tableColumn39.IsPrimaryKey = false;
				tableColumn39.IsForeignKey = false;
				tableColumn39.IsReadOnly = false;
				tableColumn39.DefaultSetting = "";
				tableColumn39.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn39);
				TableSchema.TableColumn tableColumn40 = new TableSchema.TableColumn(table);
				tableColumn40.ColumnName = "id_bacsi_thuchien";
				tableColumn40.DataType = DbType.Int16;
				tableColumn40.MaxLength = 0;
				tableColumn40.AutoIncrement = false;
				tableColumn40.IsNullable = true;
				tableColumn40.IsPrimaryKey = false;
				tableColumn40.IsForeignKey = false;
				tableColumn40.IsReadOnly = false;
				tableColumn40.DefaultSetting = "";
				tableColumn40.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn40);
				TableSchema.TableColumn tableColumn41 = new TableSchema.TableColumn(table);
				tableColumn41.ColumnName = "nguoi_thuchien";
				tableColumn41.DataType = DbType.String;
				tableColumn41.MaxLength = 30;
				tableColumn41.AutoIncrement = false;
				tableColumn41.IsNullable = true;
				tableColumn41.IsPrimaryKey = false;
				tableColumn41.IsForeignKey = false;
				tableColumn41.IsReadOnly = false;
				tableColumn41.DefaultSetting = "";
				tableColumn41.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn41);
				TableSchema.TableColumn tableColumn42 = new TableSchema.TableColumn(table);
				tableColumn42.ColumnName = "ngay_thuchien";
				tableColumn42.DataType = DbType.DateTime;
				tableColumn42.MaxLength = 0;
				tableColumn42.AutoIncrement = false;
				tableColumn42.IsNullable = true;
				tableColumn42.IsPrimaryKey = false;
				tableColumn42.IsForeignKey = false;
				tableColumn42.IsReadOnly = false;
				tableColumn42.DefaultSetting = "";
				tableColumn42.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn42);
				TableSchema.TableColumn tableColumn43 = new TableSchema.TableColumn(table);
				tableColumn43.ColumnName = "imgPath1";
				tableColumn43.DataType = DbType.String;
				tableColumn43.MaxLength = 255;
				tableColumn43.AutoIncrement = false;
				tableColumn43.IsNullable = true;
				tableColumn43.IsPrimaryKey = false;
				tableColumn43.IsForeignKey = false;
				tableColumn43.IsReadOnly = false;
				tableColumn43.DefaultSetting = "";
				tableColumn43.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn43);
				TableSchema.TableColumn tableColumn44 = new TableSchema.TableColumn(table);
				tableColumn44.ColumnName = "imgPath2";
				tableColumn44.DataType = DbType.String;
				tableColumn44.MaxLength = 255;
				tableColumn44.AutoIncrement = false;
				tableColumn44.IsNullable = true;
				tableColumn44.IsPrimaryKey = false;
				tableColumn44.IsForeignKey = false;
				tableColumn44.IsReadOnly = false;
				tableColumn44.DefaultSetting = "";
				tableColumn44.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn44);
				TableSchema.TableColumn tableColumn45 = new TableSchema.TableColumn(table);
				tableColumn45.ColumnName = "imgPath3";
				tableColumn45.DataType = DbType.String;
				tableColumn45.MaxLength = 255;
				tableColumn45.AutoIncrement = false;
				tableColumn45.IsNullable = true;
				tableColumn45.IsPrimaryKey = false;
				tableColumn45.IsForeignKey = false;
				tableColumn45.IsReadOnly = false;
				tableColumn45.DefaultSetting = "";
				tableColumn45.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn45);
				TableSchema.TableColumn tableColumn46 = new TableSchema.TableColumn(table);
				tableColumn46.ColumnName = "imgPath4";
				tableColumn46.DataType = DbType.String;
				tableColumn46.MaxLength = 255;
				tableColumn46.AutoIncrement = false;
				tableColumn46.IsNullable = true;
				tableColumn46.IsPrimaryKey = false;
				tableColumn46.IsForeignKey = false;
				tableColumn46.IsReadOnly = false;
				tableColumn46.DefaultSetting = "";
				tableColumn46.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn46);
				TableSchema.TableColumn tableColumn47 = new TableSchema.TableColumn(table);
				tableColumn47.ColumnName = "FTPImage";
				tableColumn47.DataType = DbType.Byte;
				tableColumn47.MaxLength = 0;
				tableColumn47.AutoIncrement = false;
				tableColumn47.IsNullable = true;
				tableColumn47.IsPrimaryKey = false;
				tableColumn47.IsForeignKey = false;
				tableColumn47.IsReadOnly = false;
				tableColumn47.DefaultSetting = "((0))";
				tableColumn47.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn47);
				TableSchema.TableColumn tableColumn48 = new TableSchema.TableColumn(table);
				tableColumn48.ColumnName = "ket_qua";
				tableColumn48.DataType = DbType.String;
				tableColumn48.MaxLength = 255;
				tableColumn48.AutoIncrement = false;
				tableColumn48.IsNullable = true;
				tableColumn48.IsPrimaryKey = false;
				tableColumn48.IsForeignKey = false;
				tableColumn48.IsReadOnly = false;
				tableColumn48.DefaultSetting = "";
				tableColumn48.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn48);
				TableSchema.TableColumn tableColumn49 = new TableSchema.TableColumn(table);
				tableColumn49.ColumnName = "chidinh_goidichvu";
				tableColumn49.DataType = DbType.Byte;
				tableColumn49.MaxLength = 0;
				tableColumn49.AutoIncrement = false;
				tableColumn49.IsNullable = true;
				tableColumn49.IsPrimaryKey = false;
				tableColumn49.IsForeignKey = false;
				tableColumn49.IsReadOnly = false;
				tableColumn49.DefaultSetting = "";
				tableColumn49.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn49);
				TableSchema.TableColumn tableColumn50 = new TableSchema.TableColumn(table);
				tableColumn50.ColumnName = "nguon_thanhtoan";
				tableColumn50.DataType = DbType.Byte;
				tableColumn50.MaxLength = 0;
				tableColumn50.AutoIncrement = false;
				tableColumn50.IsNullable = true;
				tableColumn50.IsPrimaryKey = false;
				tableColumn50.IsForeignKey = false;
				tableColumn50.IsReadOnly = false;
				tableColumn50.DefaultSetting = "";
				tableColumn50.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn50);
				TableSchema.TableColumn tableColumn51 = new TableSchema.TableColumn(table);
				tableColumn51.ColumnName = "ip_maytao";
				tableColumn51.DataType = DbType.String;
				tableColumn51.MaxLength = 30;
				tableColumn51.AutoIncrement = false;
				tableColumn51.IsNullable = true;
				tableColumn51.IsPrimaryKey = false;
				tableColumn51.IsForeignKey = false;
				tableColumn51.IsReadOnly = false;
				tableColumn51.DefaultSetting = "";
				tableColumn51.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn51);
				TableSchema.TableColumn tableColumn52 = new TableSchema.TableColumn(table);
				tableColumn52.ColumnName = "ip_maysua";
				tableColumn52.DataType = DbType.String;
				tableColumn52.MaxLength = 30;
				tableColumn52.AutoIncrement = false;
				tableColumn52.IsNullable = true;
				tableColumn52.IsPrimaryKey = false;
				tableColumn52.IsForeignKey = false;
				tableColumn52.IsReadOnly = false;
				tableColumn52.DefaultSetting = "";
				tableColumn52.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn52);
				TableSchema.TableColumn tableColumn53 = new TableSchema.TableColumn(table);
				tableColumn53.ColumnName = "ten_maytao";
				tableColumn53.DataType = DbType.String;
				tableColumn53.MaxLength = 100;
				tableColumn53.AutoIncrement = false;
				tableColumn53.IsNullable = true;
				tableColumn53.IsPrimaryKey = false;
				tableColumn53.IsForeignKey = false;
				tableColumn53.IsReadOnly = false;
				tableColumn53.DefaultSetting = "";
				tableColumn53.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn53);
				TableSchema.TableColumn tableColumn54 = new TableSchema.TableColumn(table);
				tableColumn54.ColumnName = "ten_maysua";
				tableColumn54.DataType = DbType.String;
				tableColumn54.MaxLength = 100;
				tableColumn54.AutoIncrement = false;
				tableColumn54.IsNullable = true;
				tableColumn54.IsPrimaryKey = false;
				tableColumn54.IsForeignKey = false;
				tableColumn54.IsReadOnly = false;
				tableColumn54.DefaultSetting = "";
				tableColumn54.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn54);
				TableSchema.TableColumn tableColumn55 = new TableSchema.TableColumn(table);
				tableColumn55.ColumnName = "mahoa_mau";
				tableColumn55.DataType = DbType.String;
				tableColumn55.MaxLength = 30;
				tableColumn55.AutoIncrement = false;
				tableColumn55.IsNullable = true;
				tableColumn55.IsPrimaryKey = false;
				tableColumn55.IsForeignKey = false;
				tableColumn55.IsReadOnly = false;
				tableColumn55.DefaultSetting = "";
				tableColumn55.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn55);
				TableSchema.TableColumn tableColumn56 = new TableSchema.TableColumn(table);
				tableColumn56.ColumnName = "mau_uutien";
				tableColumn56.DataType = DbType.Byte;
				tableColumn56.MaxLength = 0;
				tableColumn56.AutoIncrement = false;
				tableColumn56.IsNullable = true;
				tableColumn56.IsPrimaryKey = false;
				tableColumn56.IsForeignKey = false;
				tableColumn56.IsReadOnly = false;
				tableColumn56.DefaultSetting = "";
				tableColumn56.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn56);
				TableSchema.TableColumn tableColumn57 = new TableSchema.TableColumn(table);
				tableColumn57.ColumnName = "ngayhen_trakq";
				tableColumn57.DataType = DbType.DateTime;
				tableColumn57.MaxLength = 0;
				tableColumn57.AutoIncrement = false;
				tableColumn57.IsNullable = true;
				tableColumn57.IsPrimaryKey = false;
				tableColumn57.IsForeignKey = false;
				tableColumn57.IsReadOnly = false;
				tableColumn57.DefaultSetting = "";
				tableColumn57.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn57);
				TableSchema.TableColumn tableColumn58 = new TableSchema.TableColumn(table);
				tableColumn58.ColumnName = "tyle_tt";
				tableColumn58.DataType = DbType.Decimal;
				tableColumn58.MaxLength = 0;
				tableColumn58.AutoIncrement = false;
				tableColumn58.IsNullable = true;
				tableColumn58.IsPrimaryKey = false;
				tableColumn58.IsForeignKey = false;
				tableColumn58.IsReadOnly = false;
				tableColumn58.DefaultSetting = "";
				tableColumn58.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn58);
				RecordBase<KcbChidinhclsChitiet>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("kcb_chidinhcls_chitiet", table);
			}
		}

		// Token: 0x17000956 RID: 2390
		// (get) Token: 0x06001847 RID: 6215 RVA: 0x0005D020 File Offset: 0x0005B220
		// (set) Token: 0x06001848 RID: 6216 RVA: 0x0005D03D File Offset: 0x0005B23D
		[XmlAttribute("IdChitietchidinh")]
		[Bindable(true)]
		public long IdChitietchidinh
		{
			get
			{
				return base.GetColumnValue<long>(KcbChidinhclsChitiet.Columns.IdChitietchidinh);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.IdChitietchidinh, value);
			}
		}

		// Token: 0x17000957 RID: 2391
		// (get) Token: 0x06001849 RID: 6217 RVA: 0x0005D054 File Offset: 0x0005B254
		// (set) Token: 0x0600184A RID: 6218 RVA: 0x0005D071 File Offset: 0x0005B271
		[Bindable(true)]
		[XmlAttribute("IdKham")]
		public long? IdKham
		{
			get
			{
				return base.GetColumnValue<long?>(KcbChidinhclsChitiet.Columns.IdKham);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.IdKham, value);
			}
		}

		// Token: 0x17000958 RID: 2392
		// (get) Token: 0x0600184B RID: 6219 RVA: 0x0005D088 File Offset: 0x0005B288
		// (set) Token: 0x0600184C RID: 6220 RVA: 0x0005D0A5 File Offset: 0x0005B2A5
		[XmlAttribute("IdChidinh")]
		[Bindable(true)]
		public long IdChidinh
		{
			get
			{
				return base.GetColumnValue<long>(KcbChidinhclsChitiet.Columns.IdChidinh);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.IdChidinh, value);
			}
		}

		// Token: 0x17000959 RID: 2393
		// (get) Token: 0x0600184D RID: 6221 RVA: 0x0005D0BC File Offset: 0x0005B2BC
		// (set) Token: 0x0600184E RID: 6222 RVA: 0x0005D0D9 File Offset: 0x0005B2D9
		[Bindable(true)]
		[XmlAttribute("IdChidinhChuyengoi")]
		public long? IdChidinhChuyengoi
		{
			get
			{
				return base.GetColumnValue<long?>(KcbChidinhclsChitiet.Columns.IdChidinhChuyengoi);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.IdChidinhChuyengoi, value);
			}
		}

		// Token: 0x1700095A RID: 2394
		// (get) Token: 0x0600184F RID: 6223 RVA: 0x0005D0F0 File Offset: 0x0005B2F0
		// (set) Token: 0x06001850 RID: 6224 RVA: 0x0005D10D File Offset: 0x0005B30D
		[Bindable(true)]
		[XmlAttribute("IdDichvu")]
		public short? IdDichvu
		{
			get
			{
				return base.GetColumnValue<short?>(KcbChidinhclsChitiet.Columns.IdDichvu);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.IdDichvu, value);
			}
		}

		// Token: 0x1700095B RID: 2395
		// (get) Token: 0x06001851 RID: 6225 RVA: 0x0005D124 File Offset: 0x0005B324
		// (set) Token: 0x06001852 RID: 6226 RVA: 0x0005D141 File Offset: 0x0005B341
		[Bindable(true)]
		[XmlAttribute("IdChitietdichvu")]
		public int IdChitietdichvu
		{
			get
			{
				return base.GetColumnValue<int>(KcbChidinhclsChitiet.Columns.IdChitietdichvu);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.IdChitietdichvu, value);
			}
		}

		// Token: 0x1700095C RID: 2396
		// (get) Token: 0x06001853 RID: 6227 RVA: 0x0005D158 File Offset: 0x0005B358
		// (set) Token: 0x06001854 RID: 6228 RVA: 0x0005D175 File Offset: 0x0005B375
		[XmlAttribute("PtramBhytGoc")]
		[Bindable(true)]
		public decimal? PtramBhytGoc
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbChidinhclsChitiet.Columns.PtramBhytGoc);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.PtramBhytGoc, value);
			}
		}

		// Token: 0x1700095D RID: 2397
		// (get) Token: 0x06001855 RID: 6229 RVA: 0x0005D18C File Offset: 0x0005B38C
		// (set) Token: 0x06001856 RID: 6230 RVA: 0x0005D1A9 File Offset: 0x0005B3A9
		[Bindable(true)]
		[XmlAttribute("PtramBhyt")]
		public decimal? PtramBhyt
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbChidinhclsChitiet.Columns.PtramBhyt);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.PtramBhyt, value);
			}
		}

		// Token: 0x1700095E RID: 2398
		// (get) Token: 0x06001857 RID: 6231 RVA: 0x0005D1C0 File Offset: 0x0005B3C0
		// (set) Token: 0x06001858 RID: 6232 RVA: 0x0005D1DD File Offset: 0x0005B3DD
		[XmlAttribute("GiaDanhmuc")]
		[Bindable(true)]
		public decimal GiaDanhmuc
		{
			get
			{
				return base.GetColumnValue<decimal>(KcbChidinhclsChitiet.Columns.GiaDanhmuc);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.GiaDanhmuc, value);
			}
		}

		// Token: 0x1700095F RID: 2399
		// (get) Token: 0x06001859 RID: 6233 RVA: 0x0005D1F4 File Offset: 0x0005B3F4
		// (set) Token: 0x0600185A RID: 6234 RVA: 0x0005D211 File Offset: 0x0005B411
		[XmlAttribute("MadoituongGia")]
		[Bindable(true)]
		public string MadoituongGia
		{
			get
			{
				return base.GetColumnValue<string>(KcbChidinhclsChitiet.Columns.MadoituongGia);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.MadoituongGia, value);
			}
		}

		// Token: 0x17000960 RID: 2400
		// (get) Token: 0x0600185B RID: 6235 RVA: 0x0005D224 File Offset: 0x0005B424
		// (set) Token: 0x0600185C RID: 6236 RVA: 0x0005D241 File Offset: 0x0005B441
		[Bindable(true)]
		[XmlAttribute("DonGia")]
		public decimal? DonGia
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbChidinhclsChitiet.Columns.DonGia);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.DonGia, value);
			}
		}

		// Token: 0x17000961 RID: 2401
		// (get) Token: 0x0600185D RID: 6237 RVA: 0x0005D258 File Offset: 0x0005B458
		// (set) Token: 0x0600185E RID: 6238 RVA: 0x0005D275 File Offset: 0x0005B475
		[XmlAttribute("PhuThu")]
		[Bindable(true)]
		public decimal? PhuThu
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbChidinhclsChitiet.Columns.PhuThu);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.PhuThu, value);
			}
		}

		// Token: 0x17000962 RID: 2402
		// (get) Token: 0x0600185F RID: 6239 RVA: 0x0005D28C File Offset: 0x0005B48C
		// (set) Token: 0x06001860 RID: 6240 RVA: 0x0005D2A9 File Offset: 0x0005B4A9
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(KcbChidinhclsChitiet.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.NguoiTao, value);
			}
		}

		// Token: 0x17000963 RID: 2403
		// (get) Token: 0x06001861 RID: 6241 RVA: 0x0005D2BC File Offset: 0x0005B4BC
		// (set) Token: 0x06001862 RID: 6242 RVA: 0x0005D2D9 File Offset: 0x0005B4D9
		[Bindable(true)]
		[XmlAttribute("IdLoaichidinh")]
		public byte? IdLoaichidinh
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbChidinhclsChitiet.Columns.IdLoaichidinh);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.IdLoaichidinh, value);
			}
		}

		// Token: 0x17000964 RID: 2404
		// (get) Token: 0x06001863 RID: 6243 RVA: 0x0005D2F0 File Offset: 0x0005B4F0
		// (set) Token: 0x06001864 RID: 6244 RVA: 0x0005D30D File Offset: 0x0005B50D
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
		public DateTime? NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbChidinhclsChitiet.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.NgayTao, value);
			}
		}

		// Token: 0x17000965 RID: 2405
		// (get) Token: 0x06001865 RID: 6245 RVA: 0x0005D324 File Offset: 0x0005B524
		// (set) Token: 0x06001866 RID: 6246 RVA: 0x0005D341 File Offset: 0x0005B541
		[XmlAttribute("NgaySua")]
		[Bindable(true)]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbChidinhclsChitiet.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.NgaySua, value);
			}
		}

		// Token: 0x17000966 RID: 2406
		// (get) Token: 0x06001867 RID: 6247 RVA: 0x0005D358 File Offset: 0x0005B558
		// (set) Token: 0x06001868 RID: 6248 RVA: 0x0005D375 File Offset: 0x0005B575
		[Bindable(true)]
		[XmlAttribute("NguoiSua")]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(KcbChidinhclsChitiet.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.NguoiSua, value);
			}
		}

		// Token: 0x17000967 RID: 2407
		// (get) Token: 0x06001869 RID: 6249 RVA: 0x0005D388 File Offset: 0x0005B588
		// (set) Token: 0x0600186A RID: 6250 RVA: 0x0005D3A5 File Offset: 0x0005B5A5
		[Bindable(true)]
		[XmlAttribute("TrangthaiThanhtoan")]
		public byte? TrangthaiThanhtoan
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbChidinhclsChitiet.Columns.TrangthaiThanhtoan);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.TrangthaiThanhtoan, value);
			}
		}

		// Token: 0x17000968 RID: 2408
		// (get) Token: 0x0600186B RID: 6251 RVA: 0x0005D3BC File Offset: 0x0005B5BC
		// (set) Token: 0x0600186C RID: 6252 RVA: 0x0005D3D9 File Offset: 0x0005B5D9
		[XmlAttribute("NgayThanhtoan")]
		[Bindable(true)]
		public DateTime? NgayThanhtoan
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbChidinhclsChitiet.Columns.NgayThanhtoan);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.NgayThanhtoan, value);
			}
		}

		// Token: 0x17000969 RID: 2409
		// (get) Token: 0x0600186D RID: 6253 RVA: 0x0005D3F0 File Offset: 0x0005B5F0
		// (set) Token: 0x0600186E RID: 6254 RVA: 0x0005D40D File Offset: 0x0005B60D
		[XmlAttribute("TrangthaiHuy")]
		[Bindable(true)]
		public byte? TrangthaiHuy
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbChidinhclsChitiet.Columns.TrangthaiHuy);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.TrangthaiHuy, value);
			}
		}

		// Token: 0x1700096A RID: 2410
		// (get) Token: 0x0600186F RID: 6255 RVA: 0x0005D424 File Offset: 0x0005B624
		// (set) Token: 0x06001870 RID: 6256 RVA: 0x0005D441 File Offset: 0x0005B641
		[Bindable(true)]
		[XmlAttribute("TuTuc")]
		public byte? TuTuc
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbChidinhclsChitiet.Columns.TuTuc);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.TuTuc, value);
			}
		}

		// Token: 0x1700096B RID: 2411
		// (get) Token: 0x06001871 RID: 6257 RVA: 0x0005D458 File Offset: 0x0005B658
		// (set) Token: 0x06001872 RID: 6258 RVA: 0x0005D475 File Offset: 0x0005B675
		[Bindable(true)]
		[XmlAttribute("LoaiChietkhau")]
		public byte? LoaiChietkhau
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbChidinhclsChitiet.Columns.LoaiChietkhau);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.LoaiChietkhau, value);
			}
		}

		// Token: 0x1700096C RID: 2412
		// (get) Token: 0x06001873 RID: 6259 RVA: 0x0005D48C File Offset: 0x0005B68C
		// (set) Token: 0x06001874 RID: 6260 RVA: 0x0005D4A9 File Offset: 0x0005B6A9
		[XmlAttribute("IdDoituongKcb")]
		[Bindable(true)]
		public short? IdDoituongKcb
		{
			get
			{
				return base.GetColumnValue<short?>(KcbChidinhclsChitiet.Columns.IdDoituongKcb);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.IdDoituongKcb, value);
			}
		}

		// Token: 0x1700096D RID: 2413
		// (get) Token: 0x06001875 RID: 6261 RVA: 0x0005D4C0 File Offset: 0x0005B6C0
		// (set) Token: 0x06001876 RID: 6262 RVA: 0x0005D4DD File Offset: 0x0005B6DD
		[XmlAttribute("IdBenhnhan")]
		[Bindable(true)]
		public long? IdBenhnhan
		{
			get
			{
				return base.GetColumnValue<long?>(KcbChidinhclsChitiet.Columns.IdBenhnhan);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.IdBenhnhan, value);
			}
		}

		// Token: 0x1700096E RID: 2414
		// (get) Token: 0x06001877 RID: 6263 RVA: 0x0005D4F4 File Offset: 0x0005B6F4
		// (set) Token: 0x06001878 RID: 6264 RVA: 0x0005D511 File Offset: 0x0005B711
		[Bindable(true)]
		[XmlAttribute("MaLuotkham")]
		public string MaLuotkham
		{
			get
			{
				return base.GetColumnValue<string>(KcbChidinhclsChitiet.Columns.MaLuotkham);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.MaLuotkham, value);
			}
		}

		// Token: 0x1700096F RID: 2415
		// (get) Token: 0x06001879 RID: 6265 RVA: 0x0005D524 File Offset: 0x0005B724
		// (set) Token: 0x0600187A RID: 6266 RVA: 0x0005D541 File Offset: 0x0005B741
		[Bindable(true)]
		[XmlAttribute("SoLuong")]
		public decimal? SoLuong
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbChidinhclsChitiet.Columns.SoLuong);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.SoLuong, value);
			}
		}

		// Token: 0x17000970 RID: 2416
		// (get) Token: 0x0600187B RID: 6267 RVA: 0x0005D558 File Offset: 0x0005B758
		// (set) Token: 0x0600187C RID: 6268 RVA: 0x0005D575 File Offset: 0x0005B775
		[Bindable(true)]
		[XmlAttribute("TrangThai")]
		public byte? TrangThai
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbChidinhclsChitiet.Columns.TrangThai);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.TrangThai, value);
			}
		}

		// Token: 0x17000971 RID: 2417
		// (get) Token: 0x0600187D RID: 6269 RVA: 0x0005D58C File Offset: 0x0005B78C
		// (set) Token: 0x0600187E RID: 6270 RVA: 0x0005D5A9 File Offset: 0x0005B7A9
		[XmlAttribute("TrangthaiBhyt")]
		[Bindable(true)]
		public byte? TrangthaiBhyt
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbChidinhclsChitiet.Columns.TrangthaiBhyt);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.TrangthaiBhyt, value);
			}
		}

		// Token: 0x17000972 RID: 2418
		// (get) Token: 0x0600187F RID: 6271 RVA: 0x0005D5C0 File Offset: 0x0005B7C0
		// (set) Token: 0x06001880 RID: 6272 RVA: 0x0005D5DD File Offset: 0x0005B7DD
		[XmlAttribute("HienthiBaocao")]
		[Bindable(true)]
		public byte HienthiBaocao
		{
			get
			{
				return base.GetColumnValue<byte>(KcbChidinhclsChitiet.Columns.HienthiBaocao);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.HienthiBaocao, value);
			}
		}

		// Token: 0x17000973 RID: 2419
		// (get) Token: 0x06001881 RID: 6273 RVA: 0x0005D5F4 File Offset: 0x0005B7F4
		// (set) Token: 0x06001882 RID: 6274 RVA: 0x0005D611 File Offset: 0x0005B811
		[Bindable(true)]
		[XmlAttribute("BhytChitra")]
		public decimal? BhytChitra
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbChidinhclsChitiet.Columns.BhytChitra);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.BhytChitra, value);
			}
		}

		// Token: 0x17000974 RID: 2420
		// (get) Token: 0x06001883 RID: 6275 RVA: 0x0005D628 File Offset: 0x0005B828
		// (set) Token: 0x06001884 RID: 6276 RVA: 0x0005D645 File Offset: 0x0005B845
		[XmlAttribute("BnhanChitra")]
		[Bindable(true)]
		public decimal? BnhanChitra
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbChidinhclsChitiet.Columns.BnhanChitra);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.BnhanChitra, value);
			}
		}

		// Token: 0x17000975 RID: 2421
		// (get) Token: 0x06001885 RID: 6277 RVA: 0x0005D65C File Offset: 0x0005B85C
		// (set) Token: 0x06001886 RID: 6278 RVA: 0x0005D679 File Offset: 0x0005B879
		[Bindable(true)]
		[XmlAttribute("IdThanhtoan")]
		public long? IdThanhtoan
		{
			get
			{
				return base.GetColumnValue<long?>(KcbChidinhclsChitiet.Columns.IdThanhtoan);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.IdThanhtoan, value);
			}
		}

		// Token: 0x17000976 RID: 2422
		// (get) Token: 0x06001887 RID: 6279 RVA: 0x0005D690 File Offset: 0x0005B890
		// (set) Token: 0x06001888 RID: 6280 RVA: 0x0005D6AD File Offset: 0x0005B8AD
		[Bindable(true)]
		[XmlAttribute("IdKhoaThuchien")]
		public short? IdKhoaThuchien
		{
			get
			{
				return base.GetColumnValue<short?>(KcbChidinhclsChitiet.Columns.IdKhoaThuchien);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.IdKhoaThuchien, value);
			}
		}

		// Token: 0x17000977 RID: 2423
		// (get) Token: 0x06001889 RID: 6281 RVA: 0x0005D6C4 File Offset: 0x0005B8C4
		// (set) Token: 0x0600188A RID: 6282 RVA: 0x0005D6E1 File Offset: 0x0005B8E1
		[XmlAttribute("IdPhongThuchien")]
		[Bindable(true)]
		public short? IdPhongThuchien
		{
			get
			{
				return base.GetColumnValue<short?>(KcbChidinhclsChitiet.Columns.IdPhongThuchien);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.IdPhongThuchien, value);
			}
		}

		// Token: 0x17000978 RID: 2424
		// (get) Token: 0x0600188B RID: 6283 RVA: 0x0005D6F8 File Offset: 0x0005B8F8
		// (set) Token: 0x0600188C RID: 6284 RVA: 0x0005D715 File Offset: 0x0005B915
		[Bindable(true)]
		[XmlAttribute("TileChietkhau")]
		public decimal? TileChietkhau
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbChidinhclsChitiet.Columns.TileChietkhau);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.TileChietkhau, value);
			}
		}

		// Token: 0x17000979 RID: 2425
		// (get) Token: 0x0600188D RID: 6285 RVA: 0x0005D72C File Offset: 0x0005B92C
		// (set) Token: 0x0600188E RID: 6286 RVA: 0x0005D749 File Offset: 0x0005B949
		[XmlAttribute("TienChietkhau")]
		[Bindable(true)]
		public decimal? TienChietkhau
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbChidinhclsChitiet.Columns.TienChietkhau);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.TienChietkhau, value);
			}
		}

		// Token: 0x1700097A RID: 2426
		// (get) Token: 0x0600188F RID: 6287 RVA: 0x0005D760 File Offset: 0x0005B960
		// (set) Token: 0x06001890 RID: 6288 RVA: 0x0005D77D File Offset: 0x0005B97D
		[XmlAttribute("KieuChietkhau")]
		[Bindable(true)]
		public string KieuChietkhau
		{
			get
			{
				return base.GetColumnValue<string>(KcbChidinhclsChitiet.Columns.KieuChietkhau);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.KieuChietkhau, value);
			}
		}

		// Token: 0x1700097B RID: 2427
		// (get) Token: 0x06001891 RID: 6289 RVA: 0x0005D790 File Offset: 0x0005B990
		// (set) Token: 0x06001892 RID: 6290 RVA: 0x0005D7AD File Offset: 0x0005B9AD
		[XmlAttribute("IdGoi")]
		[Bindable(true)]
		public int? IdGoi
		{
			get
			{
				return base.GetColumnValue<int?>(KcbChidinhclsChitiet.Columns.IdGoi);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.IdGoi, value);
			}
		}

		// Token: 0x1700097C RID: 2428
		// (get) Token: 0x06001893 RID: 6291 RVA: 0x0005D7C4 File Offset: 0x0005B9C4
		// (set) Token: 0x06001894 RID: 6292 RVA: 0x0005D7E1 File Offset: 0x0005B9E1
		[XmlAttribute("TrongGoi")]
		[Bindable(true)]
		public byte? TrongGoi
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbChidinhclsChitiet.Columns.TrongGoi);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.TrongGoi, value);
			}
		}

		// Token: 0x1700097D RID: 2429
		// (get) Token: 0x06001895 RID: 6293 RVA: 0x0005D7F8 File Offset: 0x0005B9F8
		// (set) Token: 0x06001896 RID: 6294 RVA: 0x0005D815 File Offset: 0x0005BA15
		[Bindable(true)]
		[XmlAttribute("IdBacsiThuchien")]
		public short? IdBacsiThuchien
		{
			get
			{
				return base.GetColumnValue<short?>(KcbChidinhclsChitiet.Columns.IdBacsiThuchien);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.IdBacsiThuchien, value);
			}
		}

		// Token: 0x1700097E RID: 2430
		// (get) Token: 0x06001897 RID: 6295 RVA: 0x0005D82C File Offset: 0x0005BA2C
		// (set) Token: 0x06001898 RID: 6296 RVA: 0x0005D849 File Offset: 0x0005BA49
		[XmlAttribute("NguoiThuchien")]
		[Bindable(true)]
		public string NguoiThuchien
		{
			get
			{
				return base.GetColumnValue<string>(KcbChidinhclsChitiet.Columns.NguoiThuchien);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.NguoiThuchien, value);
			}
		}

		// Token: 0x1700097F RID: 2431
		// (get) Token: 0x06001899 RID: 6297 RVA: 0x0005D85C File Offset: 0x0005BA5C
		// (set) Token: 0x0600189A RID: 6298 RVA: 0x0005D879 File Offset: 0x0005BA79
		[XmlAttribute("NgayThuchien")]
		[Bindable(true)]
		public DateTime? NgayThuchien
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbChidinhclsChitiet.Columns.NgayThuchien);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.NgayThuchien, value);
			}
		}

		// Token: 0x17000980 RID: 2432
		// (get) Token: 0x0600189B RID: 6299 RVA: 0x0005D890 File Offset: 0x0005BA90
		// (set) Token: 0x0600189C RID: 6300 RVA: 0x0005D8AD File Offset: 0x0005BAAD
		[Bindable(true)]
		[XmlAttribute("ImgPath1")]
		public string ImgPath1
		{
			get
			{
				return base.GetColumnValue<string>(KcbChidinhclsChitiet.Columns.ImgPath1);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.ImgPath1, value);
			}
		}

		// Token: 0x17000981 RID: 2433
		// (get) Token: 0x0600189D RID: 6301 RVA: 0x0005D8C0 File Offset: 0x0005BAC0
		// (set) Token: 0x0600189E RID: 6302 RVA: 0x0005D8DD File Offset: 0x0005BADD
		[XmlAttribute("ImgPath2")]
		[Bindable(true)]
		public string ImgPath2
		{
			get
			{
				return base.GetColumnValue<string>(KcbChidinhclsChitiet.Columns.ImgPath2);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.ImgPath2, value);
			}
		}

		// Token: 0x17000982 RID: 2434
		// (get) Token: 0x0600189F RID: 6303 RVA: 0x0005D8F0 File Offset: 0x0005BAF0
		// (set) Token: 0x060018A0 RID: 6304 RVA: 0x0005D90D File Offset: 0x0005BB0D
		[Bindable(true)]
		[XmlAttribute("ImgPath3")]
		public string ImgPath3
		{
			get
			{
				return base.GetColumnValue<string>(KcbChidinhclsChitiet.Columns.ImgPath3);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.ImgPath3, value);
			}
		}

		// Token: 0x17000983 RID: 2435
		// (get) Token: 0x060018A1 RID: 6305 RVA: 0x0005D920 File Offset: 0x0005BB20
		// (set) Token: 0x060018A2 RID: 6306 RVA: 0x0005D93D File Offset: 0x0005BB3D
		[Bindable(true)]
		[XmlAttribute("ImgPath4")]
		public string ImgPath4
		{
			get
			{
				return base.GetColumnValue<string>(KcbChidinhclsChitiet.Columns.ImgPath4);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.ImgPath4, value);
			}
		}

		// Token: 0x17000984 RID: 2436
		// (get) Token: 0x060018A3 RID: 6307 RVA: 0x0005D950 File Offset: 0x0005BB50
		// (set) Token: 0x060018A4 RID: 6308 RVA: 0x0005D96D File Offset: 0x0005BB6D
		[XmlAttribute("FTPImage")]
		[Bindable(true)]
		public byte? FTPImage
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbChidinhclsChitiet.Columns.FTPImage);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.FTPImage, value);
			}
		}

		// Token: 0x17000985 RID: 2437
		// (get) Token: 0x060018A5 RID: 6309 RVA: 0x0005D984 File Offset: 0x0005BB84
		// (set) Token: 0x060018A6 RID: 6310 RVA: 0x0005D9A1 File Offset: 0x0005BBA1
		[Bindable(true)]
		[XmlAttribute("KetQua")]
		public string KetQua
		{
			get
			{
				return base.GetColumnValue<string>(KcbChidinhclsChitiet.Columns.KetQua);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.KetQua, value);
			}
		}

		// Token: 0x17000986 RID: 2438
		// (get) Token: 0x060018A7 RID: 6311 RVA: 0x0005D9B4 File Offset: 0x0005BBB4
		// (set) Token: 0x060018A8 RID: 6312 RVA: 0x0005D9D1 File Offset: 0x0005BBD1
		[XmlAttribute("ChidinhGoidichvu")]
		[Bindable(true)]
		public byte? ChidinhGoidichvu
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbChidinhclsChitiet.Columns.ChidinhGoidichvu);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.ChidinhGoidichvu, value);
			}
		}

		// Token: 0x17000987 RID: 2439
		// (get) Token: 0x060018A9 RID: 6313 RVA: 0x0005D9E8 File Offset: 0x0005BBE8
		// (set) Token: 0x060018AA RID: 6314 RVA: 0x0005DA05 File Offset: 0x0005BC05
		[XmlAttribute("NguonThanhtoan")]
		[Bindable(true)]
		public byte? NguonThanhtoan
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbChidinhclsChitiet.Columns.NguonThanhtoan);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.NguonThanhtoan, value);
			}
		}

		// Token: 0x17000988 RID: 2440
		// (get) Token: 0x060018AB RID: 6315 RVA: 0x0005DA1C File Offset: 0x0005BC1C
		// (set) Token: 0x060018AC RID: 6316 RVA: 0x0005DA39 File Offset: 0x0005BC39
		[XmlAttribute("IpMaytao")]
		[Bindable(true)]
		public string IpMaytao
		{
			get
			{
				return base.GetColumnValue<string>(KcbChidinhclsChitiet.Columns.IpMaytao);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.IpMaytao, value);
			}
		}

		// Token: 0x17000989 RID: 2441
		// (get) Token: 0x060018AD RID: 6317 RVA: 0x0005DA4C File Offset: 0x0005BC4C
		// (set) Token: 0x060018AE RID: 6318 RVA: 0x0005DA69 File Offset: 0x0005BC69
		[Bindable(true)]
		[XmlAttribute("IpMaysua")]
		public string IpMaysua
		{
			get
			{
				return base.GetColumnValue<string>(KcbChidinhclsChitiet.Columns.IpMaysua);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.IpMaysua, value);
			}
		}

		// Token: 0x1700098A RID: 2442
		// (get) Token: 0x060018AF RID: 6319 RVA: 0x0005DA7C File Offset: 0x0005BC7C
		// (set) Token: 0x060018B0 RID: 6320 RVA: 0x0005DA99 File Offset: 0x0005BC99
		[XmlAttribute("TenMaytao")]
		[Bindable(true)]
		public string TenMaytao
		{
			get
			{
				return base.GetColumnValue<string>(KcbChidinhclsChitiet.Columns.TenMaytao);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.TenMaytao, value);
			}
		}

		// Token: 0x1700098B RID: 2443
		// (get) Token: 0x060018B1 RID: 6321 RVA: 0x0005DAAC File Offset: 0x0005BCAC
		// (set) Token: 0x060018B2 RID: 6322 RVA: 0x0005DAC9 File Offset: 0x0005BCC9
		[Bindable(true)]
		[XmlAttribute("TenMaysua")]
		public string TenMaysua
		{
			get
			{
				return base.GetColumnValue<string>(KcbChidinhclsChitiet.Columns.TenMaysua);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.TenMaysua, value);
			}
		}

		// Token: 0x1700098C RID: 2444
		// (get) Token: 0x060018B3 RID: 6323 RVA: 0x0005DADC File Offset: 0x0005BCDC
		// (set) Token: 0x060018B4 RID: 6324 RVA: 0x0005DAF9 File Offset: 0x0005BCF9
		[Bindable(true)]
		[XmlAttribute("MahoaMau")]
		public string MahoaMau
		{
			get
			{
				return base.GetColumnValue<string>(KcbChidinhclsChitiet.Columns.MahoaMau);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.MahoaMau, value);
			}
		}

		// Token: 0x1700098D RID: 2445
		// (get) Token: 0x060018B5 RID: 6325 RVA: 0x0005DB0C File Offset: 0x0005BD0C
		// (set) Token: 0x060018B6 RID: 6326 RVA: 0x0005DB29 File Offset: 0x0005BD29
		[XmlAttribute("MauUutien")]
		[Bindable(true)]
		public byte? MauUutien
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbChidinhclsChitiet.Columns.MauUutien);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.MauUutien, value);
			}
		}

		// Token: 0x1700098E RID: 2446
		// (get) Token: 0x060018B7 RID: 6327 RVA: 0x0005DB40 File Offset: 0x0005BD40
		// (set) Token: 0x060018B8 RID: 6328 RVA: 0x0005DB5D File Offset: 0x0005BD5D
		[Bindable(true)]
		[XmlAttribute("NgayhenTrakq")]
		public DateTime? NgayhenTrakq
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbChidinhclsChitiet.Columns.NgayhenTrakq);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.NgayhenTrakq, value);
			}
		}

		// Token: 0x1700098F RID: 2447
		// (get) Token: 0x060018B9 RID: 6329 RVA: 0x0005DB74 File Offset: 0x0005BD74
		// (set) Token: 0x060018BA RID: 6330 RVA: 0x0005DB91 File Offset: 0x0005BD91
		[XmlAttribute("TyleTt")]
		[Bindable(true)]
		public decimal? TyleTt
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbChidinhclsChitiet.Columns.TyleTt);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.TyleTt, value);
			}
		}

		// Token: 0x060018BB RID: 6331 RVA: 0x0005DBA8 File Offset: 0x0005BDA8
		public static void Insert(long? varIdKham, long varIdChidinh, long? varIdChidinhChuyengoi, short? varIdDichvu, int varIdChitietdichvu, decimal? varPtramBhytGoc, decimal? varPtramBhyt, decimal varGiaDanhmuc, string varMadoituongGia, decimal? varDonGia, decimal? varPhuThu, string varNguoiTao, byte? varIdLoaichidinh, DateTime? varNgayTao, DateTime? varNgaySua, string varNguoiSua, byte? varTrangthaiThanhtoan, DateTime? varNgayThanhtoan, byte? varTrangthaiHuy, byte? varTuTuc, byte? varLoaiChietkhau, short? varIdDoituongKcb, long? varIdBenhnhan, string varMaLuotkham, decimal? varSoLuong, byte? varTrangThai, byte? varTrangthaiBhyt, byte varHienthiBaocao, decimal? varBhytChitra, decimal? varBnhanChitra, long? varIdThanhtoan, short? varIdKhoaThuchien, short? varIdPhongThuchien, decimal? varTileChietkhau, decimal? varTienChietkhau, string varKieuChietkhau, int? varIdGoi, byte? varTrongGoi, short? varIdBacsiThuchien, string varNguoiThuchien, DateTime? varNgayThuchien, string varImgPath1, string varImgPath2, string varImgPath3, string varImgPath4, byte? varFTPImage, string varKetQua, byte? varChidinhGoidichvu, byte? varNguonThanhtoan, string varIpMaytao, string varIpMaysua, string varTenMaytao, string varTenMaysua, string varMahoaMau, byte? varMauUutien, DateTime? varNgayhenTrakq, decimal? varTyleTt)
		{
			KcbChidinhclsChitiet kcbChidinhclsChitiet = new KcbChidinhclsChitiet();
			kcbChidinhclsChitiet.IdKham = varIdKham;
			kcbChidinhclsChitiet.IdChidinh = varIdChidinh;
			kcbChidinhclsChitiet.IdChidinhChuyengoi = varIdChidinhChuyengoi;
			kcbChidinhclsChitiet.IdDichvu = varIdDichvu;
			kcbChidinhclsChitiet.IdChitietdichvu = varIdChitietdichvu;
			kcbChidinhclsChitiet.PtramBhytGoc = varPtramBhytGoc;
			kcbChidinhclsChitiet.PtramBhyt = varPtramBhyt;
			kcbChidinhclsChitiet.GiaDanhmuc = varGiaDanhmuc;
			kcbChidinhclsChitiet.MadoituongGia = varMadoituongGia;
			kcbChidinhclsChitiet.DonGia = varDonGia;
			kcbChidinhclsChitiet.PhuThu = varPhuThu;
			kcbChidinhclsChitiet.NguoiTao = varNguoiTao;
			kcbChidinhclsChitiet.IdLoaichidinh = varIdLoaichidinh;
			kcbChidinhclsChitiet.NgayTao = varNgayTao;
			kcbChidinhclsChitiet.NgaySua = varNgaySua;
			kcbChidinhclsChitiet.NguoiSua = varNguoiSua;
			kcbChidinhclsChitiet.TrangthaiThanhtoan = varTrangthaiThanhtoan;
			kcbChidinhclsChitiet.NgayThanhtoan = varNgayThanhtoan;
			kcbChidinhclsChitiet.TrangthaiHuy = varTrangthaiHuy;
			kcbChidinhclsChitiet.TuTuc = varTuTuc;
			kcbChidinhclsChitiet.LoaiChietkhau = varLoaiChietkhau;
			kcbChidinhclsChitiet.IdDoituongKcb = varIdDoituongKcb;
			kcbChidinhclsChitiet.IdBenhnhan = varIdBenhnhan;
			kcbChidinhclsChitiet.MaLuotkham = varMaLuotkham;
			kcbChidinhclsChitiet.SoLuong = varSoLuong;
			kcbChidinhclsChitiet.TrangThai = varTrangThai;
			kcbChidinhclsChitiet.TrangthaiBhyt = varTrangthaiBhyt;
			kcbChidinhclsChitiet.HienthiBaocao = varHienthiBaocao;
			kcbChidinhclsChitiet.BhytChitra = varBhytChitra;
			kcbChidinhclsChitiet.BnhanChitra = varBnhanChitra;
			kcbChidinhclsChitiet.IdThanhtoan = varIdThanhtoan;
			kcbChidinhclsChitiet.IdKhoaThuchien = varIdKhoaThuchien;
			kcbChidinhclsChitiet.IdPhongThuchien = varIdPhongThuchien;
			kcbChidinhclsChitiet.TileChietkhau = varTileChietkhau;
			kcbChidinhclsChitiet.TienChietkhau = varTienChietkhau;
			kcbChidinhclsChitiet.KieuChietkhau = varKieuChietkhau;
			kcbChidinhclsChitiet.IdGoi = varIdGoi;
			kcbChidinhclsChitiet.TrongGoi = varTrongGoi;
			kcbChidinhclsChitiet.IdBacsiThuchien = varIdBacsiThuchien;
			kcbChidinhclsChitiet.NguoiThuchien = varNguoiThuchien;
			kcbChidinhclsChitiet.NgayThuchien = varNgayThuchien;
			kcbChidinhclsChitiet.ImgPath1 = varImgPath1;
			kcbChidinhclsChitiet.ImgPath2 = varImgPath2;
			kcbChidinhclsChitiet.ImgPath3 = varImgPath3;
			kcbChidinhclsChitiet.ImgPath4 = varImgPath4;
			kcbChidinhclsChitiet.FTPImage = varFTPImage;
			kcbChidinhclsChitiet.KetQua = varKetQua;
			kcbChidinhclsChitiet.ChidinhGoidichvu = varChidinhGoidichvu;
			kcbChidinhclsChitiet.NguonThanhtoan = varNguonThanhtoan;
			kcbChidinhclsChitiet.IpMaytao = varIpMaytao;
			kcbChidinhclsChitiet.IpMaysua = varIpMaysua;
			kcbChidinhclsChitiet.TenMaytao = varTenMaytao;
			kcbChidinhclsChitiet.TenMaysua = varTenMaysua;
			kcbChidinhclsChitiet.MahoaMau = varMahoaMau;
			kcbChidinhclsChitiet.MauUutien = varMauUutien;
			kcbChidinhclsChitiet.NgayhenTrakq = varNgayhenTrakq;
			kcbChidinhclsChitiet.TyleTt = varTyleTt;
			if (HttpContext.Current != null)
			{
				kcbChidinhclsChitiet.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbChidinhclsChitiet.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x060018BC RID: 6332 RVA: 0x0005DDF8 File Offset: 0x0005BFF8
		public static void Update(long varIdChitietchidinh, long? varIdKham, long varIdChidinh, long? varIdChidinhChuyengoi, short? varIdDichvu, int varIdChitietdichvu, decimal? varPtramBhytGoc, decimal? varPtramBhyt, decimal varGiaDanhmuc, string varMadoituongGia, decimal? varDonGia, decimal? varPhuThu, string varNguoiTao, byte? varIdLoaichidinh, DateTime? varNgayTao, DateTime? varNgaySua, string varNguoiSua, byte? varTrangthaiThanhtoan, DateTime? varNgayThanhtoan, byte? varTrangthaiHuy, byte? varTuTuc, byte? varLoaiChietkhau, short? varIdDoituongKcb, long? varIdBenhnhan, string varMaLuotkham, decimal? varSoLuong, byte? varTrangThai, byte? varTrangthaiBhyt, byte varHienthiBaocao, decimal? varBhytChitra, decimal? varBnhanChitra, long? varIdThanhtoan, short? varIdKhoaThuchien, short? varIdPhongThuchien, decimal? varTileChietkhau, decimal? varTienChietkhau, string varKieuChietkhau, int? varIdGoi, byte? varTrongGoi, short? varIdBacsiThuchien, string varNguoiThuchien, DateTime? varNgayThuchien, string varImgPath1, string varImgPath2, string varImgPath3, string varImgPath4, byte? varFTPImage, string varKetQua, byte? varChidinhGoidichvu, byte? varNguonThanhtoan, string varIpMaytao, string varIpMaysua, string varTenMaytao, string varTenMaysua, string varMahoaMau, byte? varMauUutien, DateTime? varNgayhenTrakq, decimal? varTyleTt)
		{
			KcbChidinhclsChitiet kcbChidinhclsChitiet = new KcbChidinhclsChitiet();
			kcbChidinhclsChitiet.IdChitietchidinh = varIdChitietchidinh;
			kcbChidinhclsChitiet.IdKham = varIdKham;
			kcbChidinhclsChitiet.IdChidinh = varIdChidinh;
			kcbChidinhclsChitiet.IdChidinhChuyengoi = varIdChidinhChuyengoi;
			kcbChidinhclsChitiet.IdDichvu = varIdDichvu;
			kcbChidinhclsChitiet.IdChitietdichvu = varIdChitietdichvu;
			kcbChidinhclsChitiet.PtramBhytGoc = varPtramBhytGoc;
			kcbChidinhclsChitiet.PtramBhyt = varPtramBhyt;
			kcbChidinhclsChitiet.GiaDanhmuc = varGiaDanhmuc;
			kcbChidinhclsChitiet.MadoituongGia = varMadoituongGia;
			kcbChidinhclsChitiet.DonGia = varDonGia;
			kcbChidinhclsChitiet.PhuThu = varPhuThu;
			kcbChidinhclsChitiet.NguoiTao = varNguoiTao;
			kcbChidinhclsChitiet.IdLoaichidinh = varIdLoaichidinh;
			kcbChidinhclsChitiet.NgayTao = varNgayTao;
			kcbChidinhclsChitiet.NgaySua = varNgaySua;
			kcbChidinhclsChitiet.NguoiSua = varNguoiSua;
			kcbChidinhclsChitiet.TrangthaiThanhtoan = varTrangthaiThanhtoan;
			kcbChidinhclsChitiet.NgayThanhtoan = varNgayThanhtoan;
			kcbChidinhclsChitiet.TrangthaiHuy = varTrangthaiHuy;
			kcbChidinhclsChitiet.TuTuc = varTuTuc;
			kcbChidinhclsChitiet.LoaiChietkhau = varLoaiChietkhau;
			kcbChidinhclsChitiet.IdDoituongKcb = varIdDoituongKcb;
			kcbChidinhclsChitiet.IdBenhnhan = varIdBenhnhan;
			kcbChidinhclsChitiet.MaLuotkham = varMaLuotkham;
			kcbChidinhclsChitiet.SoLuong = varSoLuong;
			kcbChidinhclsChitiet.TrangThai = varTrangThai;
			kcbChidinhclsChitiet.TrangthaiBhyt = varTrangthaiBhyt;
			kcbChidinhclsChitiet.HienthiBaocao = varHienthiBaocao;
			kcbChidinhclsChitiet.BhytChitra = varBhytChitra;
			kcbChidinhclsChitiet.BnhanChitra = varBnhanChitra;
			kcbChidinhclsChitiet.IdThanhtoan = varIdThanhtoan;
			kcbChidinhclsChitiet.IdKhoaThuchien = varIdKhoaThuchien;
			kcbChidinhclsChitiet.IdPhongThuchien = varIdPhongThuchien;
			kcbChidinhclsChitiet.TileChietkhau = varTileChietkhau;
			kcbChidinhclsChitiet.TienChietkhau = varTienChietkhau;
			kcbChidinhclsChitiet.KieuChietkhau = varKieuChietkhau;
			kcbChidinhclsChitiet.IdGoi = varIdGoi;
			kcbChidinhclsChitiet.TrongGoi = varTrongGoi;
			kcbChidinhclsChitiet.IdBacsiThuchien = varIdBacsiThuchien;
			kcbChidinhclsChitiet.NguoiThuchien = varNguoiThuchien;
			kcbChidinhclsChitiet.NgayThuchien = varNgayThuchien;
			kcbChidinhclsChitiet.ImgPath1 = varImgPath1;
			kcbChidinhclsChitiet.ImgPath2 = varImgPath2;
			kcbChidinhclsChitiet.ImgPath3 = varImgPath3;
			kcbChidinhclsChitiet.ImgPath4 = varImgPath4;
			kcbChidinhclsChitiet.FTPImage = varFTPImage;
			kcbChidinhclsChitiet.KetQua = varKetQua;
			kcbChidinhclsChitiet.ChidinhGoidichvu = varChidinhGoidichvu;
			kcbChidinhclsChitiet.NguonThanhtoan = varNguonThanhtoan;
			kcbChidinhclsChitiet.IpMaytao = varIpMaytao;
			kcbChidinhclsChitiet.IpMaysua = varIpMaysua;
			kcbChidinhclsChitiet.TenMaytao = varTenMaytao;
			kcbChidinhclsChitiet.TenMaysua = varTenMaysua;
			kcbChidinhclsChitiet.MahoaMau = varMahoaMau;
			kcbChidinhclsChitiet.MauUutien = varMauUutien;
			kcbChidinhclsChitiet.NgayhenTrakq = varNgayhenTrakq;
			kcbChidinhclsChitiet.TyleTt = varTyleTt;
			kcbChidinhclsChitiet.IsNew = false;
			if (HttpContext.Current != null)
			{
				kcbChidinhclsChitiet.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbChidinhclsChitiet.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000990 RID: 2448
		// (get) Token: 0x060018BD RID: 6333 RVA: 0x0005E05C File Offset: 0x0005C25C
		public static TableSchema.TableColumn IdChitietchidinhColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[0];
			}
		}

		// Token: 0x17000991 RID: 2449
		// (get) Token: 0x060018BE RID: 6334 RVA: 0x0005E080 File Offset: 0x0005C280
		public static TableSchema.TableColumn IdKhamColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[1];
			}
		}

		// Token: 0x17000992 RID: 2450
		// (get) Token: 0x060018BF RID: 6335 RVA: 0x0005E0A4 File Offset: 0x0005C2A4
		public static TableSchema.TableColumn IdChidinhColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[2];
			}
		}

		// Token: 0x17000993 RID: 2451
		// (get) Token: 0x060018C0 RID: 6336 RVA: 0x0005E0C8 File Offset: 0x0005C2C8
		public static TableSchema.TableColumn IdChidinhChuyengoiColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[3];
			}
		}

		// Token: 0x17000994 RID: 2452
		// (get) Token: 0x060018C1 RID: 6337 RVA: 0x0005E0EC File Offset: 0x0005C2EC
		public static TableSchema.TableColumn IdDichvuColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[4];
			}
		}

		// Token: 0x17000995 RID: 2453
		// (get) Token: 0x060018C2 RID: 6338 RVA: 0x0005E110 File Offset: 0x0005C310
		public static TableSchema.TableColumn IdChitietdichvuColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[5];
			}
		}

		// Token: 0x17000996 RID: 2454
		// (get) Token: 0x060018C3 RID: 6339 RVA: 0x0005E134 File Offset: 0x0005C334
		public static TableSchema.TableColumn PtramBhytGocColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[6];
			}
		}

		// Token: 0x17000997 RID: 2455
		// (get) Token: 0x060018C4 RID: 6340 RVA: 0x0005E158 File Offset: 0x0005C358
		public static TableSchema.TableColumn PtramBhytColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[7];
			}
		}

		// Token: 0x17000998 RID: 2456
		// (get) Token: 0x060018C5 RID: 6341 RVA: 0x0005E17C File Offset: 0x0005C37C
		public static TableSchema.TableColumn GiaDanhmucColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[8];
			}
		}

		// Token: 0x17000999 RID: 2457
		// (get) Token: 0x060018C6 RID: 6342 RVA: 0x0005E1A0 File Offset: 0x0005C3A0
		public static TableSchema.TableColumn MadoituongGiaColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[9];
			}
		}

		// Token: 0x1700099A RID: 2458
		// (get) Token: 0x060018C7 RID: 6343 RVA: 0x0005E1C4 File Offset: 0x0005C3C4
		public static TableSchema.TableColumn DonGiaColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[10];
			}
		}

		// Token: 0x1700099B RID: 2459
		// (get) Token: 0x060018C8 RID: 6344 RVA: 0x0005E1E8 File Offset: 0x0005C3E8
		public static TableSchema.TableColumn PhuThuColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[11];
			}
		}

		// Token: 0x1700099C RID: 2460
		// (get) Token: 0x060018C9 RID: 6345 RVA: 0x0005E20C File Offset: 0x0005C40C
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[12];
			}
		}

		// Token: 0x1700099D RID: 2461
		// (get) Token: 0x060018CA RID: 6346 RVA: 0x0005E230 File Offset: 0x0005C430
		public static TableSchema.TableColumn IdLoaichidinhColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[13];
			}
		}

		// Token: 0x1700099E RID: 2462
		// (get) Token: 0x060018CB RID: 6347 RVA: 0x0005E254 File Offset: 0x0005C454
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[14];
			}
		}

		// Token: 0x1700099F RID: 2463
		// (get) Token: 0x060018CC RID: 6348 RVA: 0x0005E278 File Offset: 0x0005C478
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[15];
			}
		}

		// Token: 0x170009A0 RID: 2464
		// (get) Token: 0x060018CD RID: 6349 RVA: 0x0005E29C File Offset: 0x0005C49C
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[16];
			}
		}

		// Token: 0x170009A1 RID: 2465
		// (get) Token: 0x060018CE RID: 6350 RVA: 0x0005E2C0 File Offset: 0x0005C4C0
		public static TableSchema.TableColumn TrangthaiThanhtoanColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[17];
			}
		}

		// Token: 0x170009A2 RID: 2466
		// (get) Token: 0x060018CF RID: 6351 RVA: 0x0005E2E4 File Offset: 0x0005C4E4
		public static TableSchema.TableColumn NgayThanhtoanColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[18];
			}
		}

		// Token: 0x170009A3 RID: 2467
		// (get) Token: 0x060018D0 RID: 6352 RVA: 0x0005E308 File Offset: 0x0005C508
		public static TableSchema.TableColumn TrangthaiHuyColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[19];
			}
		}

		// Token: 0x170009A4 RID: 2468
		// (get) Token: 0x060018D1 RID: 6353 RVA: 0x0005E32C File Offset: 0x0005C52C
		public static TableSchema.TableColumn TuTucColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[20];
			}
		}

		// Token: 0x170009A5 RID: 2469
		// (get) Token: 0x060018D2 RID: 6354 RVA: 0x0005E350 File Offset: 0x0005C550
		public static TableSchema.TableColumn LoaiChietkhauColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[21];
			}
		}

		// Token: 0x170009A6 RID: 2470
		// (get) Token: 0x060018D3 RID: 6355 RVA: 0x0005E374 File Offset: 0x0005C574
		public static TableSchema.TableColumn IdDoituongKcbColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[22];
			}
		}

		// Token: 0x170009A7 RID: 2471
		// (get) Token: 0x060018D4 RID: 6356 RVA: 0x0005E398 File Offset: 0x0005C598
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[23];
			}
		}

		// Token: 0x170009A8 RID: 2472
		// (get) Token: 0x060018D5 RID: 6357 RVA: 0x0005E3BC File Offset: 0x0005C5BC
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[24];
			}
		}

		// Token: 0x170009A9 RID: 2473
		// (get) Token: 0x060018D6 RID: 6358 RVA: 0x0005E3E0 File Offset: 0x0005C5E0
		public static TableSchema.TableColumn SoLuongColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[25];
			}
		}

		// Token: 0x170009AA RID: 2474
		// (get) Token: 0x060018D7 RID: 6359 RVA: 0x0005E404 File Offset: 0x0005C604
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[26];
			}
		}

		// Token: 0x170009AB RID: 2475
		// (get) Token: 0x060018D8 RID: 6360 RVA: 0x0005E428 File Offset: 0x0005C628
		public static TableSchema.TableColumn TrangthaiBhytColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[27];
			}
		}

		// Token: 0x170009AC RID: 2476
		// (get) Token: 0x060018D9 RID: 6361 RVA: 0x0005E44C File Offset: 0x0005C64C
		public static TableSchema.TableColumn HienthiBaocaoColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[28];
			}
		}

		// Token: 0x170009AD RID: 2477
		// (get) Token: 0x060018DA RID: 6362 RVA: 0x0005E470 File Offset: 0x0005C670
		public static TableSchema.TableColumn BhytChitraColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[29];
			}
		}

		// Token: 0x170009AE RID: 2478
		// (get) Token: 0x060018DB RID: 6363 RVA: 0x0005E494 File Offset: 0x0005C694
		public static TableSchema.TableColumn BnhanChitraColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[30];
			}
		}

		// Token: 0x170009AF RID: 2479
		// (get) Token: 0x060018DC RID: 6364 RVA: 0x0005E4B8 File Offset: 0x0005C6B8
		public static TableSchema.TableColumn IdThanhtoanColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[31];
			}
		}

		// Token: 0x170009B0 RID: 2480
		// (get) Token: 0x060018DD RID: 6365 RVA: 0x0005E4DC File Offset: 0x0005C6DC
		public static TableSchema.TableColumn IdKhoaThuchienColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[32];
			}
		}

		// Token: 0x170009B1 RID: 2481
		// (get) Token: 0x060018DE RID: 6366 RVA: 0x0005E500 File Offset: 0x0005C700
		public static TableSchema.TableColumn IdPhongThuchienColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[33];
			}
		}

		// Token: 0x170009B2 RID: 2482
		// (get) Token: 0x060018DF RID: 6367 RVA: 0x0005E524 File Offset: 0x0005C724
		public static TableSchema.TableColumn TileChietkhauColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[34];
			}
		}

		// Token: 0x170009B3 RID: 2483
		// (get) Token: 0x060018E0 RID: 6368 RVA: 0x0005E548 File Offset: 0x0005C748
		public static TableSchema.TableColumn TienChietkhauColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[35];
			}
		}

		// Token: 0x170009B4 RID: 2484
		// (get) Token: 0x060018E1 RID: 6369 RVA: 0x0005E56C File Offset: 0x0005C76C
		public static TableSchema.TableColumn KieuChietkhauColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[36];
			}
		}

		// Token: 0x170009B5 RID: 2485
		// (get) Token: 0x060018E2 RID: 6370 RVA: 0x0005E590 File Offset: 0x0005C790
		public static TableSchema.TableColumn IdGoiColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[37];
			}
		}

		// Token: 0x170009B6 RID: 2486
		// (get) Token: 0x060018E3 RID: 6371 RVA: 0x0005E5B4 File Offset: 0x0005C7B4
		public static TableSchema.TableColumn TrongGoiColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[38];
			}
		}

		// Token: 0x170009B7 RID: 2487
		// (get) Token: 0x060018E4 RID: 6372 RVA: 0x0005E5D8 File Offset: 0x0005C7D8
		public static TableSchema.TableColumn IdBacsiThuchienColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[39];
			}
		}

		// Token: 0x170009B8 RID: 2488
		// (get) Token: 0x060018E5 RID: 6373 RVA: 0x0005E5FC File Offset: 0x0005C7FC
		public static TableSchema.TableColumn NguoiThuchienColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[40];
			}
		}

		// Token: 0x170009B9 RID: 2489
		// (get) Token: 0x060018E6 RID: 6374 RVA: 0x0005E620 File Offset: 0x0005C820
		public static TableSchema.TableColumn NgayThuchienColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[41];
			}
		}

		// Token: 0x170009BA RID: 2490
		// (get) Token: 0x060018E7 RID: 6375 RVA: 0x0005E644 File Offset: 0x0005C844
		public static TableSchema.TableColumn ImgPath1Column
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[42];
			}
		}

		// Token: 0x170009BB RID: 2491
		// (get) Token: 0x060018E8 RID: 6376 RVA: 0x0005E668 File Offset: 0x0005C868
		public static TableSchema.TableColumn ImgPath2Column
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[43];
			}
		}

		// Token: 0x170009BC RID: 2492
		// (get) Token: 0x060018E9 RID: 6377 RVA: 0x0005E68C File Offset: 0x0005C88C
		public static TableSchema.TableColumn ImgPath3Column
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[44];
			}
		}

		// Token: 0x170009BD RID: 2493
		// (get) Token: 0x060018EA RID: 6378 RVA: 0x0005E6B0 File Offset: 0x0005C8B0
		public static TableSchema.TableColumn ImgPath4Column
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[45];
			}
		}

		// Token: 0x170009BE RID: 2494
		// (get) Token: 0x060018EB RID: 6379 RVA: 0x0005E6D4 File Offset: 0x0005C8D4
		public static TableSchema.TableColumn FTPImageColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[46];
			}
		}

		// Token: 0x170009BF RID: 2495
		// (get) Token: 0x060018EC RID: 6380 RVA: 0x0005E6F8 File Offset: 0x0005C8F8
		public static TableSchema.TableColumn KetQuaColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[47];
			}
		}

		// Token: 0x170009C0 RID: 2496
		// (get) Token: 0x060018ED RID: 6381 RVA: 0x0005E71C File Offset: 0x0005C91C
		public static TableSchema.TableColumn ChidinhGoidichvuColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[48];
			}
		}

		// Token: 0x170009C1 RID: 2497
		// (get) Token: 0x060018EE RID: 6382 RVA: 0x0005E740 File Offset: 0x0005C940
		public static TableSchema.TableColumn NguonThanhtoanColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[49];
			}
		}

		// Token: 0x170009C2 RID: 2498
		// (get) Token: 0x060018EF RID: 6383 RVA: 0x0005E764 File Offset: 0x0005C964
		public static TableSchema.TableColumn IpMaytaoColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[50];
			}
		}

		// Token: 0x170009C3 RID: 2499
		// (get) Token: 0x060018F0 RID: 6384 RVA: 0x0005E788 File Offset: 0x0005C988
		public static TableSchema.TableColumn IpMaysuaColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[51];
			}
		}

		// Token: 0x170009C4 RID: 2500
		// (get) Token: 0x060018F1 RID: 6385 RVA: 0x0005E7AC File Offset: 0x0005C9AC
		public static TableSchema.TableColumn TenMaytaoColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[52];
			}
		}

		// Token: 0x170009C5 RID: 2501
		// (get) Token: 0x060018F2 RID: 6386 RVA: 0x0005E7D0 File Offset: 0x0005C9D0
		public static TableSchema.TableColumn TenMaysuaColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[53];
			}
		}

		// Token: 0x170009C6 RID: 2502
		// (get) Token: 0x060018F3 RID: 6387 RVA: 0x0005E7F4 File Offset: 0x0005C9F4
		public static TableSchema.TableColumn MahoaMauColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[54];
			}
		}

		// Token: 0x170009C7 RID: 2503
		// (get) Token: 0x060018F4 RID: 6388 RVA: 0x0005E818 File Offset: 0x0005CA18
		public static TableSchema.TableColumn MauUutienColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[55];
			}
		}

		// Token: 0x170009C8 RID: 2504
		// (get) Token: 0x060018F5 RID: 6389 RVA: 0x0005E83C File Offset: 0x0005CA3C
		public static TableSchema.TableColumn NgayhenTrakqColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[56];
			}
		}

		// Token: 0x170009C9 RID: 2505
		// (get) Token: 0x060018F6 RID: 6390 RVA: 0x0005E860 File Offset: 0x0005CA60
		public static TableSchema.TableColumn TyleTtColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[57];
			}
		}

		// Token: 0x060018F7 RID: 6391 RVA: 0x0005E884 File Offset: 0x0005CA84
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060018F8 RID: 6392 RVA: 0x0005E89C File Offset: 0x0005CA9C
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060018F9 RID: 6393 RVA: 0x0005E8B4 File Offset: 0x0005CAB4
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060018FA RID: 6394 RVA: 0x0005E8BC File Offset: 0x0005CABC
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060018FB RID: 6395 RVA: 0x0005E8C5 File Offset: 0x0005CAC5
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060018FC RID: 6396 RVA: 0x0005E8CE File Offset: 0x0005CACE
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060018FD RID: 6397 RVA: 0x0005E8D8 File Offset: 0x0005CAD8
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060018FE RID: 6398 RVA: 0x0005E8F0 File Offset: 0x0005CAF0
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060018FF RID: 6399 RVA: 0x0005E908 File Offset: 0x0005CB08
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06001900 RID: 6400 RVA: 0x0005E920 File Offset: 0x0005CB20
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06001901 RID: 6401 RVA: 0x0005E938 File Offset: 0x0005CB38
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06001902 RID: 6402 RVA: 0x0005E950 File Offset: 0x0005CB50
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06001903 RID: 6403 RVA: 0x0005E967 File Offset: 0x0005CB67
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06001904 RID: 6404 RVA: 0x0005E96F File Offset: 0x0005CB6F
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06001905 RID: 6405 RVA: 0x0005E977 File Offset: 0x0005CB77
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06001906 RID: 6406 RVA: 0x0005E980 File Offset: 0x0005CB80
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06001907 RID: 6407 RVA: 0x0005E998 File Offset: 0x0005CB98
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06001908 RID: 6408 RVA: 0x0005E9B0 File Offset: 0x0005CBB0
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06001909 RID: 6409 RVA: 0x0005E9C8 File Offset: 0x0005CBC8
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x0600190A RID: 6410 RVA: 0x0005E9DF File Offset: 0x0005CBDF
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x0600190B RID: 6411 RVA: 0x0005E9EC File Offset: 0x0005CBEC
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x0600190C RID: 6412 RVA: 0x0005EA04 File Offset: 0x0005CC04
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x0600190D RID: 6413 RVA: 0x0005EA1C File Offset: 0x0005CC1C
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x0600190E RID: 6414 RVA: 0x0005EA34 File Offset: 0x0005CC34
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x0600190F RID: 6415 RVA: 0x0005EA4C File Offset: 0x0005CC4C
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06001910 RID: 6416 RVA: 0x0005EA64 File Offset: 0x0005CC64
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06001911 RID: 6417 RVA: 0x0005EA70 File Offset: 0x0005CC70
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06001912 RID: 6418 RVA: 0x0005EA87 File Offset: 0x0005CC87
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06001913 RID: 6419 RVA: 0x0005EA90 File Offset: 0x0005CC90
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06001914 RID: 6420 RVA: 0x0005EA9C File Offset: 0x0005CC9C
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06001915 RID: 6421 RVA: 0x0005EAB3 File Offset: 0x0005CCB3
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06001916 RID: 6422 RVA: 0x0005EABB File Offset: 0x0005CCBB
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06001917 RID: 6423 RVA: 0x0005EAC3 File Offset: 0x0005CCC3
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06001918 RID: 6424 RVA: 0x0005EACC File Offset: 0x0005CCCC
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06001919 RID: 6425 RVA: 0x0005EAE3 File Offset: 0x0005CCE3
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x0600191A RID: 6426 RVA: 0x0005EAEC File Offset: 0x0005CCEC
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x0600191B RID: 6427 RVA: 0x0005EB03 File Offset: 0x0005CD03
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x0600191C RID: 6428 RVA: 0x0005EB0C File Offset: 0x0005CD0C
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x0600191D RID: 6429 RVA: 0x0005EB24 File Offset: 0x0005CD24
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x0600191E RID: 6430 RVA: 0x0005EB3C File Offset: 0x0005CD3C
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020000C0 RID: 192
		public struct Columns
		{
			// Token: 0x04000555 RID: 1365
			public static string IdChitietchidinh = "id_chitietchidinh";

			// Token: 0x04000556 RID: 1366
			public static string IdKham = "id_kham";

			// Token: 0x04000557 RID: 1367
			public static string IdChidinh = "id_chidinh";

			// Token: 0x04000558 RID: 1368
			public static string IdChidinhChuyengoi = "id_chidinh_chuyengoi";

			// Token: 0x04000559 RID: 1369
			public static string IdDichvu = "id_dichvu";

			// Token: 0x0400055A RID: 1370
			public static string IdChitietdichvu = "id_chitietdichvu";

			// Token: 0x0400055B RID: 1371
			public static string PtramBhytGoc = "ptram_bhyt_goc";

			// Token: 0x0400055C RID: 1372
			public static string PtramBhyt = "ptram_bhyt";

			// Token: 0x0400055D RID: 1373
			public static string GiaDanhmuc = "gia_danhmuc";

			// Token: 0x0400055E RID: 1374
			public static string MadoituongGia = "madoituong_gia";

			// Token: 0x0400055F RID: 1375
			public static string DonGia = "don_gia";

			// Token: 0x04000560 RID: 1376
			public static string PhuThu = "phu_thu";

			// Token: 0x04000561 RID: 1377
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000562 RID: 1378
			public static string IdLoaichidinh = "id_loaichidinh";

			// Token: 0x04000563 RID: 1379
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000564 RID: 1380
			public static string NgaySua = "ngay_sua";

			// Token: 0x04000565 RID: 1381
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000566 RID: 1382
			public static string TrangthaiThanhtoan = "trangthai_thanhtoan";

			// Token: 0x04000567 RID: 1383
			public static string NgayThanhtoan = "ngay_thanhtoan";

			// Token: 0x04000568 RID: 1384
			public static string TrangthaiHuy = "trangthai_huy";

			// Token: 0x04000569 RID: 1385
			public static string TuTuc = "tu_tuc";

			// Token: 0x0400056A RID: 1386
			public static string LoaiChietkhau = "loai_chietkhau";

			// Token: 0x0400056B RID: 1387
			public static string IdDoituongKcb = "id_doituong_kcb";

			// Token: 0x0400056C RID: 1388
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x0400056D RID: 1389
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x0400056E RID: 1390
			public static string SoLuong = "so_luong";

			// Token: 0x0400056F RID: 1391
			public static string TrangThai = "trang_thai";

			// Token: 0x04000570 RID: 1392
			public static string TrangthaiBhyt = "trangthai_bhyt";

			// Token: 0x04000571 RID: 1393
			public static string HienthiBaocao = "hienthi_baocao";

			// Token: 0x04000572 RID: 1394
			public static string BhytChitra = "bhyt_chitra";

			// Token: 0x04000573 RID: 1395
			public static string BnhanChitra = "bnhan_chitra";

			// Token: 0x04000574 RID: 1396
			public static string IdThanhtoan = "id_thanhtoan";

			// Token: 0x04000575 RID: 1397
			public static string IdKhoaThuchien = "id_khoa_thuchien";

			// Token: 0x04000576 RID: 1398
			public static string IdPhongThuchien = "id_phong_thuchien";

			// Token: 0x04000577 RID: 1399
			public static string TileChietkhau = "tile_chietkhau";

			// Token: 0x04000578 RID: 1400
			public static string TienChietkhau = "tien_chietkhau";

			// Token: 0x04000579 RID: 1401
			public static string KieuChietkhau = "kieu_chietkhau";

			// Token: 0x0400057A RID: 1402
			public static string IdGoi = "id_goi";

			// Token: 0x0400057B RID: 1403
			public static string TrongGoi = "trong_goi";

			// Token: 0x0400057C RID: 1404
			public static string IdBacsiThuchien = "id_bacsi_thuchien";

			// Token: 0x0400057D RID: 1405
			public static string NguoiThuchien = "nguoi_thuchien";

			// Token: 0x0400057E RID: 1406
			public static string NgayThuchien = "ngay_thuchien";

			// Token: 0x0400057F RID: 1407
			public static string ImgPath1 = "imgPath1";

			// Token: 0x04000580 RID: 1408
			public static string ImgPath2 = "imgPath2";

			// Token: 0x04000581 RID: 1409
			public static string ImgPath3 = "imgPath3";

			// Token: 0x04000582 RID: 1410
			public static string ImgPath4 = "imgPath4";

			// Token: 0x04000583 RID: 1411
			public static string FTPImage = "FTPImage";

			// Token: 0x04000584 RID: 1412
			public static string KetQua = "ket_qua";

			// Token: 0x04000585 RID: 1413
			public static string ChidinhGoidichvu = "chidinh_goidichvu";

			// Token: 0x04000586 RID: 1414
			public static string NguonThanhtoan = "nguon_thanhtoan";

			// Token: 0x04000587 RID: 1415
			public static string IpMaytao = "ip_maytao";

			// Token: 0x04000588 RID: 1416
			public static string IpMaysua = "ip_maysua";

			// Token: 0x04000589 RID: 1417
			public static string TenMaytao = "ten_maytao";

			// Token: 0x0400058A RID: 1418
			public static string TenMaysua = "ten_maysua";

			// Token: 0x0400058B RID: 1419
			public static string MahoaMau = "mahoa_mau";

			// Token: 0x0400058C RID: 1420
			public static string MauUutien = "mau_uutien";

			// Token: 0x0400058D RID: 1421
			public static string NgayhenTrakq = "ngayhen_trakq";

			// Token: 0x0400058E RID: 1422
			public static string TyleTt = "tyle_tt";
		}
	}
}
