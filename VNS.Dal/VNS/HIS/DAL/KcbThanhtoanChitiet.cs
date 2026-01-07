using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000DE RID: 222
	[Serializable]
	public class KcbThanhtoanChitiet : ActiveRecord<KcbThanhtoanChitiet>, IActiveRecord, IRecordBase
	{
		// Token: 0x06001D52 RID: 7506 RVA: 0x0006FFE0 File Offset: 0x0006E1E0
		public KcbThanhtoanChitiet()
		{
			KcbThanhtoanChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06001D53 RID: 7507 RVA: 0x0006FFFF File Offset: 0x0006E1FF
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06001D54 RID: 7508 RVA: 0x0007000C File Offset: 0x0006E20C
		public KcbThanhtoanChitiet(bool useDatabaseDefaults)
		{
			KcbThanhtoanChitiet.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06001D55 RID: 7509 RVA: 0x0007003E File Offset: 0x0006E23E
		public KcbThanhtoanChitiet(object keyID)
		{
			KcbThanhtoanChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06001D56 RID: 7510 RVA: 0x0007005E File Offset: 0x0006E25E
		public KcbThanhtoanChitiet(string columnName, object columnValue)
		{
			KcbThanhtoanChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06001D57 RID: 7511 RVA: 0x0007007F File Offset: 0x0006E27F
		protected static void SetSQLProps()
		{
			KcbThanhtoanChitiet.GetTableSchema();
		}

		// Token: 0x06001D58 RID: 7512 RVA: 0x00070088 File Offset: 0x0006E288
		public static Query CreateQuery()
		{
			return new Query(KcbThanhtoanChitiet.Schema);
		}

		// Token: 0x17000B69 RID: 2921
		// (get) Token: 0x06001D59 RID: 7513 RVA: 0x000700A4 File Offset: 0x0006E2A4
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<KcbThanhtoanChitiet>.BaseSchema == null)
				{
					KcbThanhtoanChitiet.SetSQLProps();
				}
				return RecordBase<KcbThanhtoanChitiet>.BaseSchema;
			}
		}

		// Token: 0x06001D5A RID: 7514 RVA: 0x000700D0 File Offset: 0x0006E2D0
		private static void GetTableSchema()
		{
			if (!RecordBase<KcbThanhtoanChitiet>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("kcb_thanhtoan_chitiet", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_chitiet";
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
				tableColumn2.ColumnName = "id_thanhtoan";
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
				tableColumn3.ColumnName = "madoituong_gia";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 5;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = true;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "ptram_bhyt_goc";
				tableColumn4.DataType = DbType.Decimal;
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
				tableColumn5.ColumnName = "ptram_bhyt";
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
				tableColumn6.ColumnName = "so_luong";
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
				tableColumn7.ColumnName = "don_gia";
				tableColumn7.DataType = DbType.Decimal;
				tableColumn7.MaxLength = 0;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = false;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "bnhan_chitra";
				tableColumn8.DataType = DbType.Decimal;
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
				tableColumn9.ColumnName = "bhyt_chitra";
				tableColumn9.DataType = DbType.Decimal;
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
				tableColumn10.ColumnName = "phu_thu";
				tableColumn10.DataType = DbType.Decimal;
				tableColumn10.MaxLength = 0;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = false;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "tu_tuc";
				tableColumn11.DataType = DbType.Byte;
				tableColumn11.MaxLength = 0;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = false;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "((0))";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "id_phieu";
				tableColumn12.DataType = DbType.Int32;
				tableColumn12.MaxLength = 0;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = false;
				tableColumn12.IsPrimaryKey = false;
				tableColumn12.IsForeignKey = false;
				tableColumn12.IsReadOnly = false;
				tableColumn12.DefaultSetting = "";
				tableColumn12.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn12);
				TableSchema.TableColumn tableColumn13 = new TableSchema.TableColumn(table);
				tableColumn13.ColumnName = "id_phieu_chitiet";
				tableColumn13.DataType = DbType.Int32;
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
				tableColumn14.ColumnName = "id_dichvu";
				tableColumn14.DataType = DbType.Int32;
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
				tableColumn15.ColumnName = "id_chitietdichvu";
				tableColumn15.DataType = DbType.Int32;
				tableColumn15.MaxLength = 0;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = false;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				tableColumn15.DefaultSetting = "";
				tableColumn15.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn15);
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "ten_chitietdichvu";
				tableColumn16.DataType = DbType.String;
				tableColumn16.MaxLength = 200;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = false;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				tableColumn16.DefaultSetting = "";
				tableColumn16.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "ten_bhyt";
				tableColumn17.DataType = DbType.String;
				tableColumn17.MaxLength = 200;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = false;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				tableColumn17.DefaultSetting = "";
				tableColumn17.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "donvi_tinh";
				tableColumn18.DataType = DbType.String;
				tableColumn18.MaxLength = 20;
				tableColumn18.AutoIncrement = false;
				tableColumn18.IsNullable = false;
				tableColumn18.IsPrimaryKey = false;
				tableColumn18.IsForeignKey = false;
				tableColumn18.IsReadOnly = false;
				tableColumn18.DefaultSetting = "";
				tableColumn18.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn18);
				TableSchema.TableColumn tableColumn19 = new TableSchema.TableColumn(table);
				tableColumn19.ColumnName = "stt_in";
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
				tableColumn20.ColumnName = "id_khoakcb";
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
				tableColumn21.ColumnName = "id_phongkham";
				tableColumn21.DataType = DbType.Int16;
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
				tableColumn22.ColumnName = "id_bacsi_chidinh";
				tableColumn22.DataType = DbType.Int16;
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
				tableColumn23.ColumnName = "id_loaithanhtoan";
				tableColumn23.DataType = DbType.Byte;
				tableColumn23.MaxLength = 0;
				tableColumn23.AutoIncrement = false;
				tableColumn23.IsNullable = false;
				tableColumn23.IsPrimaryKey = false;
				tableColumn23.IsForeignKey = false;
				tableColumn23.IsReadOnly = false;
				tableColumn23.DefaultSetting = "";
				tableColumn23.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn23);
				TableSchema.TableColumn tableColumn24 = new TableSchema.TableColumn(table);
				tableColumn24.ColumnName = "ten_loaithanhtoan";
				tableColumn24.DataType = DbType.String;
				tableColumn24.MaxLength = 50;
				tableColumn24.AutoIncrement = false;
				tableColumn24.IsNullable = false;
				tableColumn24.IsPrimaryKey = false;
				tableColumn24.IsForeignKey = false;
				tableColumn24.IsReadOnly = false;
				tableColumn24.DefaultSetting = "";
				tableColumn24.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn24);
				TableSchema.TableColumn tableColumn25 = new TableSchema.TableColumn(table);
				tableColumn25.ColumnName = "ma_doituong_kcb";
				tableColumn25.DataType = DbType.String;
				tableColumn25.MaxLength = 10;
				tableColumn25.AutoIncrement = false;
				tableColumn25.IsNullable = false;
				tableColumn25.IsPrimaryKey = false;
				tableColumn25.IsForeignKey = false;
				tableColumn25.IsReadOnly = false;
				tableColumn25.DefaultSetting = "";
				tableColumn25.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn25);
				TableSchema.TableColumn tableColumn26 = new TableSchema.TableColumn(table);
				tableColumn26.ColumnName = "kieu_chietkhau";
				tableColumn26.DataType = DbType.String;
				tableColumn26.MaxLength = 3;
				tableColumn26.AutoIncrement = false;
				tableColumn26.IsNullable = true;
				tableColumn26.IsPrimaryKey = false;
				tableColumn26.IsForeignKey = false;
				tableColumn26.IsReadOnly = false;
				tableColumn26.DefaultSetting = "((0))";
				tableColumn26.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn26);
				TableSchema.TableColumn tableColumn27 = new TableSchema.TableColumn(table);
				tableColumn27.ColumnName = "tile_chietkhau";
				tableColumn27.DataType = DbType.Decimal;
				tableColumn27.MaxLength = 0;
				tableColumn27.AutoIncrement = false;
				tableColumn27.IsNullable = true;
				tableColumn27.IsPrimaryKey = false;
				tableColumn27.IsForeignKey = false;
				tableColumn27.IsReadOnly = false;
				tableColumn27.DefaultSetting = "";
				tableColumn27.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn27);
				TableSchema.TableColumn tableColumn28 = new TableSchema.TableColumn(table);
				tableColumn28.ColumnName = "tien_chietkhau";
				tableColumn28.DataType = DbType.Decimal;
				tableColumn28.MaxLength = 0;
				tableColumn28.AutoIncrement = false;
				tableColumn28.IsNullable = true;
				tableColumn28.IsPrimaryKey = false;
				tableColumn28.IsForeignKey = false;
				tableColumn28.IsReadOnly = false;
				tableColumn28.DefaultSetting = "";
				tableColumn28.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn28);
				TableSchema.TableColumn tableColumn29 = new TableSchema.TableColumn(table);
				tableColumn29.ColumnName = "trangthai_huy";
				tableColumn29.DataType = DbType.Byte;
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
				tableColumn30.ColumnName = "trangthai_bhyt";
				tableColumn30.DataType = DbType.Byte;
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
				tableColumn31.ColumnName = "trangthai_chuyen";
				tableColumn31.DataType = DbType.Byte;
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
				tableColumn32.ColumnName = "tinh_chiphi";
				tableColumn32.DataType = DbType.Byte;
				tableColumn32.MaxLength = 0;
				tableColumn32.AutoIncrement = false;
				tableColumn32.IsNullable = true;
				tableColumn32.IsPrimaryKey = false;
				tableColumn32.IsForeignKey = false;
				tableColumn32.IsReadOnly = false;
				tableColumn32.DefaultSetting = "((1))";
				tableColumn32.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn32);
				TableSchema.TableColumn tableColumn33 = new TableSchema.TableColumn(table);
				tableColumn33.ColumnName = "noi_tru";
				tableColumn33.DataType = DbType.Byte;
				tableColumn33.MaxLength = 0;
				tableColumn33.AutoIncrement = false;
				tableColumn33.IsNullable = false;
				tableColumn33.IsPrimaryKey = false;
				tableColumn33.IsForeignKey = false;
				tableColumn33.IsReadOnly = false;
				tableColumn33.DefaultSetting = "((0))";
				tableColumn33.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn33);
				TableSchema.TableColumn tableColumn34 = new TableSchema.TableColumn(table);
				tableColumn34.ColumnName = "id_goi";
				tableColumn34.DataType = DbType.Int32;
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
				tableColumn35.ColumnName = "trong_goi";
				tableColumn35.DataType = DbType.Byte;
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
				tableColumn36.ColumnName = "id_kham";
				tableColumn36.DataType = DbType.Int64;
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
				tableColumn37.ColumnName = "nguon_goc";
				tableColumn37.DataType = DbType.Byte;
				tableColumn37.MaxLength = 0;
				tableColumn37.AutoIncrement = false;
				tableColumn37.IsNullable = true;
				tableColumn37.IsPrimaryKey = false;
				tableColumn37.IsForeignKey = false;
				tableColumn37.IsReadOnly = false;
				tableColumn37.DefaultSetting = "";
				tableColumn37.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn37);
				TableSchema.TableColumn tableColumn38 = new TableSchema.TableColumn(table);
				tableColumn38.ColumnName = "id_thanhtoanhuy";
				tableColumn38.DataType = DbType.Int64;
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
				tableColumn39.ColumnName = "id_lichsu_doituong_Kcb";
				tableColumn39.DataType = DbType.Int64;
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
				tableColumn40.ColumnName = "mathe_bhyt";
				tableColumn40.DataType = DbType.String;
				tableColumn40.MaxLength = 30;
				tableColumn40.AutoIncrement = false;
				tableColumn40.IsNullable = true;
				tableColumn40.IsPrimaryKey = false;
				tableColumn40.IsForeignKey = false;
				tableColumn40.IsReadOnly = false;
				tableColumn40.DefaultSetting = "";
				tableColumn40.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn40);
				TableSchema.TableColumn tableColumn41 = new TableSchema.TableColumn(table);
				tableColumn41.ColumnName = "ngay_tao";
				tableColumn41.DataType = DbType.DateTime;
				tableColumn41.MaxLength = 0;
				tableColumn41.AutoIncrement = false;
				tableColumn41.IsNullable = false;
				tableColumn41.IsPrimaryKey = false;
				tableColumn41.IsForeignKey = false;
				tableColumn41.IsReadOnly = false;
				tableColumn41.DefaultSetting = "";
				tableColumn41.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn41);
				TableSchema.TableColumn tableColumn42 = new TableSchema.TableColumn(table);
				tableColumn42.ColumnName = "nguoi_tao";
				tableColumn42.DataType = DbType.String;
				tableColumn42.MaxLength = 20;
				tableColumn42.AutoIncrement = false;
				tableColumn42.IsNullable = false;
				tableColumn42.IsPrimaryKey = false;
				tableColumn42.IsForeignKey = false;
				tableColumn42.IsReadOnly = false;
				tableColumn42.DefaultSetting = "";
				tableColumn42.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn42);
				RecordBase<KcbThanhtoanChitiet>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("kcb_thanhtoan_chitiet", table);
			}
		}

		// Token: 0x17000B6A RID: 2922
		// (get) Token: 0x06001D5B RID: 7515 RVA: 0x00071598 File Offset: 0x0006F798
		// (set) Token: 0x06001D5C RID: 7516 RVA: 0x000715B5 File Offset: 0x0006F7B5
		[Bindable(true)]
		[XmlAttribute("IdChitiet")]
		public long IdChitiet
		{
			get
			{
				return base.GetColumnValue<long>(KcbThanhtoanChitiet.Columns.IdChitiet);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanChitiet.Columns.IdChitiet, value);
			}
		}

		// Token: 0x17000B6B RID: 2923
		// (get) Token: 0x06001D5D RID: 7517 RVA: 0x000715CC File Offset: 0x0006F7CC
		// (set) Token: 0x06001D5E RID: 7518 RVA: 0x000715E9 File Offset: 0x0006F7E9
		[XmlAttribute("IdThanhtoan")]
		[Bindable(true)]
		public long IdThanhtoan
		{
			get
			{
				return base.GetColumnValue<long>(KcbThanhtoanChitiet.Columns.IdThanhtoan);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanChitiet.Columns.IdThanhtoan, value);
			}
		}

		// Token: 0x17000B6C RID: 2924
		// (get) Token: 0x06001D5F RID: 7519 RVA: 0x00071600 File Offset: 0x0006F800
		// (set) Token: 0x06001D60 RID: 7520 RVA: 0x0007161D File Offset: 0x0006F81D
		[Bindable(true)]
		[XmlAttribute("MadoituongGia")]
		public string MadoituongGia
		{
			get
			{
				return base.GetColumnValue<string>(KcbThanhtoanChitiet.Columns.MadoituongGia);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanChitiet.Columns.MadoituongGia, value);
			}
		}

		// Token: 0x17000B6D RID: 2925
		// (get) Token: 0x06001D61 RID: 7521 RVA: 0x00071630 File Offset: 0x0006F830
		// (set) Token: 0x06001D62 RID: 7522 RVA: 0x0007164D File Offset: 0x0006F84D
		[Bindable(true)]
		[XmlAttribute("PtramBhytGoc")]
		public decimal? PtramBhytGoc
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbThanhtoanChitiet.Columns.PtramBhytGoc);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanChitiet.Columns.PtramBhytGoc, value);
			}
		}

		// Token: 0x17000B6E RID: 2926
		// (get) Token: 0x06001D63 RID: 7523 RVA: 0x00071664 File Offset: 0x0006F864
		// (set) Token: 0x06001D64 RID: 7524 RVA: 0x00071681 File Offset: 0x0006F881
		[Bindable(true)]
		[XmlAttribute("PtramBhyt")]
		public decimal PtramBhyt
		{
			get
			{
				return base.GetColumnValue<decimal>(KcbThanhtoanChitiet.Columns.PtramBhyt);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanChitiet.Columns.PtramBhyt, value);
			}
		}

		// Token: 0x17000B6F RID: 2927
		// (get) Token: 0x06001D65 RID: 7525 RVA: 0x00071698 File Offset: 0x0006F898
		// (set) Token: 0x06001D66 RID: 7526 RVA: 0x000716B5 File Offset: 0x0006F8B5
		[Bindable(true)]
		[XmlAttribute("SoLuong")]
		public int SoLuong
		{
			get
			{
				return base.GetColumnValue<int>(KcbThanhtoanChitiet.Columns.SoLuong);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanChitiet.Columns.SoLuong, value);
			}
		}

		// Token: 0x17000B70 RID: 2928
		// (get) Token: 0x06001D67 RID: 7527 RVA: 0x000716CC File Offset: 0x0006F8CC
		// (set) Token: 0x06001D68 RID: 7528 RVA: 0x000716E9 File Offset: 0x0006F8E9
		[XmlAttribute("DonGia")]
		[Bindable(true)]
		public decimal DonGia
		{
			get
			{
				return base.GetColumnValue<decimal>(KcbThanhtoanChitiet.Columns.DonGia);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanChitiet.Columns.DonGia, value);
			}
		}

		// Token: 0x17000B71 RID: 2929
		// (get) Token: 0x06001D69 RID: 7529 RVA: 0x00071700 File Offset: 0x0006F900
		// (set) Token: 0x06001D6A RID: 7530 RVA: 0x0007171D File Offset: 0x0006F91D
		[XmlAttribute("BnhanChitra")]
		[Bindable(true)]
		public decimal BnhanChitra
		{
			get
			{
				return base.GetColumnValue<decimal>(KcbThanhtoanChitiet.Columns.BnhanChitra);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanChitiet.Columns.BnhanChitra, value);
			}
		}

		// Token: 0x17000B72 RID: 2930
		// (get) Token: 0x06001D6B RID: 7531 RVA: 0x00071734 File Offset: 0x0006F934
		// (set) Token: 0x06001D6C RID: 7532 RVA: 0x00071751 File Offset: 0x0006F951
		[XmlAttribute("BhytChitra")]
		[Bindable(true)]
		public decimal BhytChitra
		{
			get
			{
				return base.GetColumnValue<decimal>(KcbThanhtoanChitiet.Columns.BhytChitra);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanChitiet.Columns.BhytChitra, value);
			}
		}

		// Token: 0x17000B73 RID: 2931
		// (get) Token: 0x06001D6D RID: 7533 RVA: 0x00071768 File Offset: 0x0006F968
		// (set) Token: 0x06001D6E RID: 7534 RVA: 0x00071785 File Offset: 0x0006F985
		[XmlAttribute("PhuThu")]
		[Bindable(true)]
		public decimal PhuThu
		{
			get
			{
				return base.GetColumnValue<decimal>(KcbThanhtoanChitiet.Columns.PhuThu);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanChitiet.Columns.PhuThu, value);
			}
		}

		// Token: 0x17000B74 RID: 2932
		// (get) Token: 0x06001D6F RID: 7535 RVA: 0x0007179C File Offset: 0x0006F99C
		// (set) Token: 0x06001D70 RID: 7536 RVA: 0x000717B9 File Offset: 0x0006F9B9
		[XmlAttribute("TuTuc")]
		[Bindable(true)]
		public byte TuTuc
		{
			get
			{
				return base.GetColumnValue<byte>(KcbThanhtoanChitiet.Columns.TuTuc);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanChitiet.Columns.TuTuc, value);
			}
		}

		// Token: 0x17000B75 RID: 2933
		// (get) Token: 0x06001D71 RID: 7537 RVA: 0x000717D0 File Offset: 0x0006F9D0
		// (set) Token: 0x06001D72 RID: 7538 RVA: 0x000717ED File Offset: 0x0006F9ED
		[XmlAttribute("IdPhieu")]
		[Bindable(true)]
		public int IdPhieu
		{
			get
			{
				return base.GetColumnValue<int>(KcbThanhtoanChitiet.Columns.IdPhieu);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanChitiet.Columns.IdPhieu, value);
			}
		}

		// Token: 0x17000B76 RID: 2934
		// (get) Token: 0x06001D73 RID: 7539 RVA: 0x00071804 File Offset: 0x0006FA04
		// (set) Token: 0x06001D74 RID: 7540 RVA: 0x00071821 File Offset: 0x0006FA21
		[Bindable(true)]
		[XmlAttribute("IdPhieuChitiet")]
		public int IdPhieuChitiet
		{
			get
			{
				return base.GetColumnValue<int>(KcbThanhtoanChitiet.Columns.IdPhieuChitiet);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanChitiet.Columns.IdPhieuChitiet, value);
			}
		}

		// Token: 0x17000B77 RID: 2935
		// (get) Token: 0x06001D75 RID: 7541 RVA: 0x00071838 File Offset: 0x0006FA38
		// (set) Token: 0x06001D76 RID: 7542 RVA: 0x00071855 File Offset: 0x0006FA55
		[Bindable(true)]
		[XmlAttribute("IdDichvu")]
		public int IdDichvu
		{
			get
			{
				return base.GetColumnValue<int>(KcbThanhtoanChitiet.Columns.IdDichvu);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanChitiet.Columns.IdDichvu, value);
			}
		}

		// Token: 0x17000B78 RID: 2936
		// (get) Token: 0x06001D77 RID: 7543 RVA: 0x0007186C File Offset: 0x0006FA6C
		// (set) Token: 0x06001D78 RID: 7544 RVA: 0x00071889 File Offset: 0x0006FA89
		[Bindable(true)]
		[XmlAttribute("IdChitietdichvu")]
		public int IdChitietdichvu
		{
			get
			{
				return base.GetColumnValue<int>(KcbThanhtoanChitiet.Columns.IdChitietdichvu);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanChitiet.Columns.IdChitietdichvu, value);
			}
		}

		// Token: 0x17000B79 RID: 2937
		// (get) Token: 0x06001D79 RID: 7545 RVA: 0x000718A0 File Offset: 0x0006FAA0
		// (set) Token: 0x06001D7A RID: 7546 RVA: 0x000718BD File Offset: 0x0006FABD
		[XmlAttribute("TenChitietdichvu")]
		[Bindable(true)]
		public string TenChitietdichvu
		{
			get
			{
				return base.GetColumnValue<string>(KcbThanhtoanChitiet.Columns.TenChitietdichvu);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanChitiet.Columns.TenChitietdichvu, value);
			}
		}

		// Token: 0x17000B7A RID: 2938
		// (get) Token: 0x06001D7B RID: 7547 RVA: 0x000718D0 File Offset: 0x0006FAD0
		// (set) Token: 0x06001D7C RID: 7548 RVA: 0x000718ED File Offset: 0x0006FAED
		[XmlAttribute("TenBhyt")]
		[Bindable(true)]
		public string TenBhyt
		{
			get
			{
				return base.GetColumnValue<string>(KcbThanhtoanChitiet.Columns.TenBhyt);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanChitiet.Columns.TenBhyt, value);
			}
		}

		// Token: 0x17000B7B RID: 2939
		// (get) Token: 0x06001D7D RID: 7549 RVA: 0x00071900 File Offset: 0x0006FB00
		// (set) Token: 0x06001D7E RID: 7550 RVA: 0x0007191D File Offset: 0x0006FB1D
		[XmlAttribute("DonviTinh")]
		[Bindable(true)]
		public string DonviTinh
		{
			get
			{
				return base.GetColumnValue<string>(KcbThanhtoanChitiet.Columns.DonviTinh);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanChitiet.Columns.DonviTinh, value);
			}
		}

		// Token: 0x17000B7C RID: 2940
		// (get) Token: 0x06001D7F RID: 7551 RVA: 0x00071930 File Offset: 0x0006FB30
		// (set) Token: 0x06001D80 RID: 7552 RVA: 0x0007194D File Offset: 0x0006FB4D
		[Bindable(true)]
		[XmlAttribute("SttIn")]
		public int? SttIn
		{
			get
			{
				return base.GetColumnValue<int?>(KcbThanhtoanChitiet.Columns.SttIn);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanChitiet.Columns.SttIn, value);
			}
		}

		// Token: 0x17000B7D RID: 2941
		// (get) Token: 0x06001D81 RID: 7553 RVA: 0x00071964 File Offset: 0x0006FB64
		// (set) Token: 0x06001D82 RID: 7554 RVA: 0x00071981 File Offset: 0x0006FB81
		[Bindable(true)]
		[XmlAttribute("IdKhoakcb")]
		public int? IdKhoakcb
		{
			get
			{
				return base.GetColumnValue<int?>(KcbThanhtoanChitiet.Columns.IdKhoakcb);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanChitiet.Columns.IdKhoakcb, value);
			}
		}

		// Token: 0x17000B7E RID: 2942
		// (get) Token: 0x06001D83 RID: 7555 RVA: 0x00071998 File Offset: 0x0006FB98
		// (set) Token: 0x06001D84 RID: 7556 RVA: 0x000719B5 File Offset: 0x0006FBB5
		[XmlAttribute("IdPhongkham")]
		[Bindable(true)]
		public short? IdPhongkham
		{
			get
			{
				return base.GetColumnValue<short?>(KcbThanhtoanChitiet.Columns.IdPhongkham);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanChitiet.Columns.IdPhongkham, value);
			}
		}

		// Token: 0x17000B7F RID: 2943
		// (get) Token: 0x06001D85 RID: 7557 RVA: 0x000719CC File Offset: 0x0006FBCC
		// (set) Token: 0x06001D86 RID: 7558 RVA: 0x000719E9 File Offset: 0x0006FBE9
		[XmlAttribute("IdBacsiChidinh")]
		[Bindable(true)]
		public short? IdBacsiChidinh
		{
			get
			{
				return base.GetColumnValue<short?>(KcbThanhtoanChitiet.Columns.IdBacsiChidinh);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanChitiet.Columns.IdBacsiChidinh, value);
			}
		}

		// Token: 0x17000B80 RID: 2944
		// (get) Token: 0x06001D87 RID: 7559 RVA: 0x00071A00 File Offset: 0x0006FC00
		// (set) Token: 0x06001D88 RID: 7560 RVA: 0x00071A1D File Offset: 0x0006FC1D
		[Bindable(true)]
		[XmlAttribute("IdLoaithanhtoan")]
		public byte IdLoaithanhtoan
		{
			get
			{
				return base.GetColumnValue<byte>(KcbThanhtoanChitiet.Columns.IdLoaithanhtoan);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanChitiet.Columns.IdLoaithanhtoan, value);
			}
		}

		// Token: 0x17000B81 RID: 2945
		// (get) Token: 0x06001D89 RID: 7561 RVA: 0x00071A34 File Offset: 0x0006FC34
		// (set) Token: 0x06001D8A RID: 7562 RVA: 0x00071A51 File Offset: 0x0006FC51
		[XmlAttribute("TenLoaithanhtoan")]
		[Bindable(true)]
		public string TenLoaithanhtoan
		{
			get
			{
				return base.GetColumnValue<string>(KcbThanhtoanChitiet.Columns.TenLoaithanhtoan);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanChitiet.Columns.TenLoaithanhtoan, value);
			}
		}

		// Token: 0x17000B82 RID: 2946
		// (get) Token: 0x06001D8B RID: 7563 RVA: 0x00071A64 File Offset: 0x0006FC64
		// (set) Token: 0x06001D8C RID: 7564 RVA: 0x00071A81 File Offset: 0x0006FC81
		[Bindable(true)]
		[XmlAttribute("MaDoituongKcb")]
		public string MaDoituongKcb
		{
			get
			{
				return base.GetColumnValue<string>(KcbThanhtoanChitiet.Columns.MaDoituongKcb);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanChitiet.Columns.MaDoituongKcb, value);
			}
		}

		// Token: 0x17000B83 RID: 2947
		// (get) Token: 0x06001D8D RID: 7565 RVA: 0x00071A94 File Offset: 0x0006FC94
		// (set) Token: 0x06001D8E RID: 7566 RVA: 0x00071AB1 File Offset: 0x0006FCB1
		[Bindable(true)]
		[XmlAttribute("KieuChietkhau")]
		public string KieuChietkhau
		{
			get
			{
				return base.GetColumnValue<string>(KcbThanhtoanChitiet.Columns.KieuChietkhau);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanChitiet.Columns.KieuChietkhau, value);
			}
		}

		// Token: 0x17000B84 RID: 2948
		// (get) Token: 0x06001D8F RID: 7567 RVA: 0x00071AC4 File Offset: 0x0006FCC4
		// (set) Token: 0x06001D90 RID: 7568 RVA: 0x00071AE1 File Offset: 0x0006FCE1
		[Bindable(true)]
		[XmlAttribute("TileChietkhau")]
		public decimal? TileChietkhau
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbThanhtoanChitiet.Columns.TileChietkhau);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanChitiet.Columns.TileChietkhau, value);
			}
		}

		// Token: 0x17000B85 RID: 2949
		// (get) Token: 0x06001D91 RID: 7569 RVA: 0x00071AF8 File Offset: 0x0006FCF8
		// (set) Token: 0x06001D92 RID: 7570 RVA: 0x00071B15 File Offset: 0x0006FD15
		[XmlAttribute("TienChietkhau")]
		[Bindable(true)]
		public decimal? TienChietkhau
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbThanhtoanChitiet.Columns.TienChietkhau);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanChitiet.Columns.TienChietkhau, value);
			}
		}

		// Token: 0x17000B86 RID: 2950
		// (get) Token: 0x06001D93 RID: 7571 RVA: 0x00071B2C File Offset: 0x0006FD2C
		// (set) Token: 0x06001D94 RID: 7572 RVA: 0x00071B49 File Offset: 0x0006FD49
		[Bindable(true)]
		[XmlAttribute("TrangthaiHuy")]
		public byte? TrangthaiHuy
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbThanhtoanChitiet.Columns.TrangthaiHuy);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanChitiet.Columns.TrangthaiHuy, value);
			}
		}

		// Token: 0x17000B87 RID: 2951
		// (get) Token: 0x06001D95 RID: 7573 RVA: 0x00071B60 File Offset: 0x0006FD60
		// (set) Token: 0x06001D96 RID: 7574 RVA: 0x00071B7D File Offset: 0x0006FD7D
		[Bindable(true)]
		[XmlAttribute("TrangthaiBhyt")]
		public byte? TrangthaiBhyt
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbThanhtoanChitiet.Columns.TrangthaiBhyt);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanChitiet.Columns.TrangthaiBhyt, value);
			}
		}

		// Token: 0x17000B88 RID: 2952
		// (get) Token: 0x06001D97 RID: 7575 RVA: 0x00071B94 File Offset: 0x0006FD94
		// (set) Token: 0x06001D98 RID: 7576 RVA: 0x00071BB1 File Offset: 0x0006FDB1
		[Bindable(true)]
		[XmlAttribute("TrangthaiChuyen")]
		public byte? TrangthaiChuyen
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbThanhtoanChitiet.Columns.TrangthaiChuyen);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanChitiet.Columns.TrangthaiChuyen, value);
			}
		}

		// Token: 0x17000B89 RID: 2953
		// (get) Token: 0x06001D99 RID: 7577 RVA: 0x00071BC8 File Offset: 0x0006FDC8
		// (set) Token: 0x06001D9A RID: 7578 RVA: 0x00071BE5 File Offset: 0x0006FDE5
		[Bindable(true)]
		[XmlAttribute("TinhChiphi")]
		public byte? TinhChiphi
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbThanhtoanChitiet.Columns.TinhChiphi);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanChitiet.Columns.TinhChiphi, value);
			}
		}

		// Token: 0x17000B8A RID: 2954
		// (get) Token: 0x06001D9B RID: 7579 RVA: 0x00071BFC File Offset: 0x0006FDFC
		// (set) Token: 0x06001D9C RID: 7580 RVA: 0x00071C19 File Offset: 0x0006FE19
		[Bindable(true)]
		[XmlAttribute("NoiTru")]
		public byte NoiTru
		{
			get
			{
				return base.GetColumnValue<byte>(KcbThanhtoanChitiet.Columns.NoiTru);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanChitiet.Columns.NoiTru, value);
			}
		}

		// Token: 0x17000B8B RID: 2955
		// (get) Token: 0x06001D9D RID: 7581 RVA: 0x00071C30 File Offset: 0x0006FE30
		// (set) Token: 0x06001D9E RID: 7582 RVA: 0x00071C4D File Offset: 0x0006FE4D
		[XmlAttribute("IdGoi")]
		[Bindable(true)]
		public int? IdGoi
		{
			get
			{
				return base.GetColumnValue<int?>(KcbThanhtoanChitiet.Columns.IdGoi);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanChitiet.Columns.IdGoi, value);
			}
		}

		// Token: 0x17000B8C RID: 2956
		// (get) Token: 0x06001D9F RID: 7583 RVA: 0x00071C64 File Offset: 0x0006FE64
		// (set) Token: 0x06001DA0 RID: 7584 RVA: 0x00071C81 File Offset: 0x0006FE81
		[Bindable(true)]
		[XmlAttribute("TrongGoi")]
		public byte? TrongGoi
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbThanhtoanChitiet.Columns.TrongGoi);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanChitiet.Columns.TrongGoi, value);
			}
		}

		// Token: 0x17000B8D RID: 2957
		// (get) Token: 0x06001DA1 RID: 7585 RVA: 0x00071C98 File Offset: 0x0006FE98
		// (set) Token: 0x06001DA2 RID: 7586 RVA: 0x00071CB5 File Offset: 0x0006FEB5
		[XmlAttribute("IdKham")]
		[Bindable(true)]
		public long? IdKham
		{
			get
			{
				return base.GetColumnValue<long?>(KcbThanhtoanChitiet.Columns.IdKham);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanChitiet.Columns.IdKham, value);
			}
		}

		// Token: 0x17000B8E RID: 2958
		// (get) Token: 0x06001DA3 RID: 7587 RVA: 0x00071CCC File Offset: 0x0006FECC
		// (set) Token: 0x06001DA4 RID: 7588 RVA: 0x00071CE9 File Offset: 0x0006FEE9
		[XmlAttribute("NguonGoc")]
		[Bindable(true)]
		public byte? NguonGoc
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbThanhtoanChitiet.Columns.NguonGoc);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanChitiet.Columns.NguonGoc, value);
			}
		}

		// Token: 0x17000B8F RID: 2959
		// (get) Token: 0x06001DA5 RID: 7589 RVA: 0x00071D00 File Offset: 0x0006FF00
		// (set) Token: 0x06001DA6 RID: 7590 RVA: 0x00071D1D File Offset: 0x0006FF1D
		[Bindable(true)]
		[XmlAttribute("IdThanhtoanhuy")]
		public long? IdThanhtoanhuy
		{
			get
			{
				return base.GetColumnValue<long?>(KcbThanhtoanChitiet.Columns.IdThanhtoanhuy);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanChitiet.Columns.IdThanhtoanhuy, value);
			}
		}

		// Token: 0x17000B90 RID: 2960
		// (get) Token: 0x06001DA7 RID: 7591 RVA: 0x00071D34 File Offset: 0x0006FF34
		// (set) Token: 0x06001DA8 RID: 7592 RVA: 0x00071D51 File Offset: 0x0006FF51
		[XmlAttribute("IdLichsuDoituongKcb")]
		[Bindable(true)]
		public long? IdLichsuDoituongKcb
		{
			get
			{
				return base.GetColumnValue<long?>(KcbThanhtoanChitiet.Columns.IdLichsuDoituongKcb);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanChitiet.Columns.IdLichsuDoituongKcb, value);
			}
		}

		// Token: 0x17000B91 RID: 2961
		// (get) Token: 0x06001DA9 RID: 7593 RVA: 0x00071D68 File Offset: 0x0006FF68
		// (set) Token: 0x06001DAA RID: 7594 RVA: 0x00071D85 File Offset: 0x0006FF85
		[Bindable(true)]
		[XmlAttribute("MatheBhyt")]
		public string MatheBhyt
		{
			get
			{
				return base.GetColumnValue<string>(KcbThanhtoanChitiet.Columns.MatheBhyt);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanChitiet.Columns.MatheBhyt, value);
			}
		}

		// Token: 0x17000B92 RID: 2962
		// (get) Token: 0x06001DAB RID: 7595 RVA: 0x00071D98 File Offset: 0x0006FF98
		// (set) Token: 0x06001DAC RID: 7596 RVA: 0x00071DB5 File Offset: 0x0006FFB5
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
		public DateTime NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime>(KcbThanhtoanChitiet.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanChitiet.Columns.NgayTao, value);
			}
		}

		// Token: 0x17000B93 RID: 2963
		// (get) Token: 0x06001DAD RID: 7597 RVA: 0x00071DCC File Offset: 0x0006FFCC
		// (set) Token: 0x06001DAE RID: 7598 RVA: 0x00071DE9 File Offset: 0x0006FFE9
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(KcbThanhtoanChitiet.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanChitiet.Columns.NguoiTao, value);
			}
		}

		// Token: 0x06001DAF RID: 7599 RVA: 0x00071DFC File Offset: 0x0006FFFC
		public static void Insert(long varIdThanhtoan, string varMadoituongGia, decimal? varPtramBhytGoc, decimal varPtramBhyt, int varSoLuong, decimal varDonGia, decimal varBnhanChitra, decimal varBhytChitra, decimal varPhuThu, byte varTuTuc, int varIdPhieu, int varIdPhieuChitiet, int varIdDichvu, int varIdChitietdichvu, string varTenChitietdichvu, string varTenBhyt, string varDonviTinh, int? varSttIn, int? varIdKhoakcb, short? varIdPhongkham, short? varIdBacsiChidinh, byte varIdLoaithanhtoan, string varTenLoaithanhtoan, string varMaDoituongKcb, string varKieuChietkhau, decimal? varTileChietkhau, decimal? varTienChietkhau, byte? varTrangthaiHuy, byte? varTrangthaiBhyt, byte? varTrangthaiChuyen, byte? varTinhChiphi, byte varNoiTru, int? varIdGoi, byte? varTrongGoi, long? varIdKham, byte? varNguonGoc, long? varIdThanhtoanhuy, long? varIdLichsuDoituongKcb, string varMatheBhyt, DateTime varNgayTao, string varNguoiTao)
		{
			KcbThanhtoanChitiet kcbThanhtoanChitiet = new KcbThanhtoanChitiet();
			kcbThanhtoanChitiet.IdThanhtoan = varIdThanhtoan;
			kcbThanhtoanChitiet.MadoituongGia = varMadoituongGia;
			kcbThanhtoanChitiet.PtramBhytGoc = varPtramBhytGoc;
			kcbThanhtoanChitiet.PtramBhyt = varPtramBhyt;
			kcbThanhtoanChitiet.SoLuong = varSoLuong;
			kcbThanhtoanChitiet.DonGia = varDonGia;
			kcbThanhtoanChitiet.BnhanChitra = varBnhanChitra;
			kcbThanhtoanChitiet.BhytChitra = varBhytChitra;
			kcbThanhtoanChitiet.PhuThu = varPhuThu;
			kcbThanhtoanChitiet.TuTuc = varTuTuc;
			kcbThanhtoanChitiet.IdPhieu = varIdPhieu;
			kcbThanhtoanChitiet.IdPhieuChitiet = varIdPhieuChitiet;
			kcbThanhtoanChitiet.IdDichvu = varIdDichvu;
			kcbThanhtoanChitiet.IdChitietdichvu = varIdChitietdichvu;
			kcbThanhtoanChitiet.TenChitietdichvu = varTenChitietdichvu;
			kcbThanhtoanChitiet.TenBhyt = varTenBhyt;
			kcbThanhtoanChitiet.DonviTinh = varDonviTinh;
			kcbThanhtoanChitiet.SttIn = varSttIn;
			kcbThanhtoanChitiet.IdKhoakcb = varIdKhoakcb;
			kcbThanhtoanChitiet.IdPhongkham = varIdPhongkham;
			kcbThanhtoanChitiet.IdBacsiChidinh = varIdBacsiChidinh;
			kcbThanhtoanChitiet.IdLoaithanhtoan = varIdLoaithanhtoan;
			kcbThanhtoanChitiet.TenLoaithanhtoan = varTenLoaithanhtoan;
			kcbThanhtoanChitiet.MaDoituongKcb = varMaDoituongKcb;
			kcbThanhtoanChitiet.KieuChietkhau = varKieuChietkhau;
			kcbThanhtoanChitiet.TileChietkhau = varTileChietkhau;
			kcbThanhtoanChitiet.TienChietkhau = varTienChietkhau;
			kcbThanhtoanChitiet.TrangthaiHuy = varTrangthaiHuy;
			kcbThanhtoanChitiet.TrangthaiBhyt = varTrangthaiBhyt;
			kcbThanhtoanChitiet.TrangthaiChuyen = varTrangthaiChuyen;
			kcbThanhtoanChitiet.TinhChiphi = varTinhChiphi;
			kcbThanhtoanChitiet.NoiTru = varNoiTru;
			kcbThanhtoanChitiet.IdGoi = varIdGoi;
			kcbThanhtoanChitiet.TrongGoi = varTrongGoi;
			kcbThanhtoanChitiet.IdKham = varIdKham;
			kcbThanhtoanChitiet.NguonGoc = varNguonGoc;
			kcbThanhtoanChitiet.IdThanhtoanhuy = varIdThanhtoanhuy;
			kcbThanhtoanChitiet.IdLichsuDoituongKcb = varIdLichsuDoituongKcb;
			kcbThanhtoanChitiet.MatheBhyt = varMatheBhyt;
			kcbThanhtoanChitiet.NgayTao = varNgayTao;
			kcbThanhtoanChitiet.NguoiTao = varNguoiTao;
			if (HttpContext.Current != null)
			{
				kcbThanhtoanChitiet.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbThanhtoanChitiet.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06001DB0 RID: 7600 RVA: 0x00071FBC File Offset: 0x000701BC
		public static void Update(long varIdChitiet, long varIdThanhtoan, string varMadoituongGia, decimal? varPtramBhytGoc, decimal varPtramBhyt, int varSoLuong, decimal varDonGia, decimal varBnhanChitra, decimal varBhytChitra, decimal varPhuThu, byte varTuTuc, int varIdPhieu, int varIdPhieuChitiet, int varIdDichvu, int varIdChitietdichvu, string varTenChitietdichvu, string varTenBhyt, string varDonviTinh, int? varSttIn, int? varIdKhoakcb, short? varIdPhongkham, short? varIdBacsiChidinh, byte varIdLoaithanhtoan, string varTenLoaithanhtoan, string varMaDoituongKcb, string varKieuChietkhau, decimal? varTileChietkhau, decimal? varTienChietkhau, byte? varTrangthaiHuy, byte? varTrangthaiBhyt, byte? varTrangthaiChuyen, byte? varTinhChiphi, byte varNoiTru, int? varIdGoi, byte? varTrongGoi, long? varIdKham, byte? varNguonGoc, long? varIdThanhtoanhuy, long? varIdLichsuDoituongKcb, string varMatheBhyt, DateTime varNgayTao, string varNguoiTao)
		{
			KcbThanhtoanChitiet kcbThanhtoanChitiet = new KcbThanhtoanChitiet();
			kcbThanhtoanChitiet.IdChitiet = varIdChitiet;
			kcbThanhtoanChitiet.IdThanhtoan = varIdThanhtoan;
			kcbThanhtoanChitiet.MadoituongGia = varMadoituongGia;
			kcbThanhtoanChitiet.PtramBhytGoc = varPtramBhytGoc;
			kcbThanhtoanChitiet.PtramBhyt = varPtramBhyt;
			kcbThanhtoanChitiet.SoLuong = varSoLuong;
			kcbThanhtoanChitiet.DonGia = varDonGia;
			kcbThanhtoanChitiet.BnhanChitra = varBnhanChitra;
			kcbThanhtoanChitiet.BhytChitra = varBhytChitra;
			kcbThanhtoanChitiet.PhuThu = varPhuThu;
			kcbThanhtoanChitiet.TuTuc = varTuTuc;
			kcbThanhtoanChitiet.IdPhieu = varIdPhieu;
			kcbThanhtoanChitiet.IdPhieuChitiet = varIdPhieuChitiet;
			kcbThanhtoanChitiet.IdDichvu = varIdDichvu;
			kcbThanhtoanChitiet.IdChitietdichvu = varIdChitietdichvu;
			kcbThanhtoanChitiet.TenChitietdichvu = varTenChitietdichvu;
			kcbThanhtoanChitiet.TenBhyt = varTenBhyt;
			kcbThanhtoanChitiet.DonviTinh = varDonviTinh;
			kcbThanhtoanChitiet.SttIn = varSttIn;
			kcbThanhtoanChitiet.IdKhoakcb = varIdKhoakcb;
			kcbThanhtoanChitiet.IdPhongkham = varIdPhongkham;
			kcbThanhtoanChitiet.IdBacsiChidinh = varIdBacsiChidinh;
			kcbThanhtoanChitiet.IdLoaithanhtoan = varIdLoaithanhtoan;
			kcbThanhtoanChitiet.TenLoaithanhtoan = varTenLoaithanhtoan;
			kcbThanhtoanChitiet.MaDoituongKcb = varMaDoituongKcb;
			kcbThanhtoanChitiet.KieuChietkhau = varKieuChietkhau;
			kcbThanhtoanChitiet.TileChietkhau = varTileChietkhau;
			kcbThanhtoanChitiet.TienChietkhau = varTienChietkhau;
			kcbThanhtoanChitiet.TrangthaiHuy = varTrangthaiHuy;
			kcbThanhtoanChitiet.TrangthaiBhyt = varTrangthaiBhyt;
			kcbThanhtoanChitiet.TrangthaiChuyen = varTrangthaiChuyen;
			kcbThanhtoanChitiet.TinhChiphi = varTinhChiphi;
			kcbThanhtoanChitiet.NoiTru = varNoiTru;
			kcbThanhtoanChitiet.IdGoi = varIdGoi;
			kcbThanhtoanChitiet.TrongGoi = varTrongGoi;
			kcbThanhtoanChitiet.IdKham = varIdKham;
			kcbThanhtoanChitiet.NguonGoc = varNguonGoc;
			kcbThanhtoanChitiet.IdThanhtoanhuy = varIdThanhtoanhuy;
			kcbThanhtoanChitiet.IdLichsuDoituongKcb = varIdLichsuDoituongKcb;
			kcbThanhtoanChitiet.MatheBhyt = varMatheBhyt;
			kcbThanhtoanChitiet.NgayTao = varNgayTao;
			kcbThanhtoanChitiet.NguoiTao = varNguoiTao;
			kcbThanhtoanChitiet.IsNew = false;
			if (HttpContext.Current != null)
			{
				kcbThanhtoanChitiet.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbThanhtoanChitiet.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000B94 RID: 2964
		// (get) Token: 0x06001DB1 RID: 7601 RVA: 0x00072190 File Offset: 0x00070390
		public static TableSchema.TableColumn IdChitietColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[0];
			}
		}

		// Token: 0x17000B95 RID: 2965
		// (get) Token: 0x06001DB2 RID: 7602 RVA: 0x000721B4 File Offset: 0x000703B4
		public static TableSchema.TableColumn IdThanhtoanColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[1];
			}
		}

		// Token: 0x17000B96 RID: 2966
		// (get) Token: 0x06001DB3 RID: 7603 RVA: 0x000721D8 File Offset: 0x000703D8
		public static TableSchema.TableColumn MadoituongGiaColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[2];
			}
		}

		// Token: 0x17000B97 RID: 2967
		// (get) Token: 0x06001DB4 RID: 7604 RVA: 0x000721FC File Offset: 0x000703FC
		public static TableSchema.TableColumn PtramBhytGocColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[3];
			}
		}

		// Token: 0x17000B98 RID: 2968
		// (get) Token: 0x06001DB5 RID: 7605 RVA: 0x00072220 File Offset: 0x00070420
		public static TableSchema.TableColumn PtramBhytColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[4];
			}
		}

		// Token: 0x17000B99 RID: 2969
		// (get) Token: 0x06001DB6 RID: 7606 RVA: 0x00072244 File Offset: 0x00070444
		public static TableSchema.TableColumn SoLuongColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[5];
			}
		}

		// Token: 0x17000B9A RID: 2970
		// (get) Token: 0x06001DB7 RID: 7607 RVA: 0x00072268 File Offset: 0x00070468
		public static TableSchema.TableColumn DonGiaColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[6];
			}
		}

		// Token: 0x17000B9B RID: 2971
		// (get) Token: 0x06001DB8 RID: 7608 RVA: 0x0007228C File Offset: 0x0007048C
		public static TableSchema.TableColumn BnhanChitraColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[7];
			}
		}

		// Token: 0x17000B9C RID: 2972
		// (get) Token: 0x06001DB9 RID: 7609 RVA: 0x000722B0 File Offset: 0x000704B0
		public static TableSchema.TableColumn BhytChitraColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[8];
			}
		}

		// Token: 0x17000B9D RID: 2973
		// (get) Token: 0x06001DBA RID: 7610 RVA: 0x000722D4 File Offset: 0x000704D4
		public static TableSchema.TableColumn PhuThuColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[9];
			}
		}

		// Token: 0x17000B9E RID: 2974
		// (get) Token: 0x06001DBB RID: 7611 RVA: 0x000722F8 File Offset: 0x000704F8
		public static TableSchema.TableColumn TuTucColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[10];
			}
		}

		// Token: 0x17000B9F RID: 2975
		// (get) Token: 0x06001DBC RID: 7612 RVA: 0x0007231C File Offset: 0x0007051C
		public static TableSchema.TableColumn IdPhieuColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[11];
			}
		}

		// Token: 0x17000BA0 RID: 2976
		// (get) Token: 0x06001DBD RID: 7613 RVA: 0x00072340 File Offset: 0x00070540
		public static TableSchema.TableColumn IdPhieuChitietColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[12];
			}
		}

		// Token: 0x17000BA1 RID: 2977
		// (get) Token: 0x06001DBE RID: 7614 RVA: 0x00072364 File Offset: 0x00070564
		public static TableSchema.TableColumn IdDichvuColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[13];
			}
		}

		// Token: 0x17000BA2 RID: 2978
		// (get) Token: 0x06001DBF RID: 7615 RVA: 0x00072388 File Offset: 0x00070588
		public static TableSchema.TableColumn IdChitietdichvuColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[14];
			}
		}

		// Token: 0x17000BA3 RID: 2979
		// (get) Token: 0x06001DC0 RID: 7616 RVA: 0x000723AC File Offset: 0x000705AC
		public static TableSchema.TableColumn TenChitietdichvuColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[15];
			}
		}

		// Token: 0x17000BA4 RID: 2980
		// (get) Token: 0x06001DC1 RID: 7617 RVA: 0x000723D0 File Offset: 0x000705D0
		public static TableSchema.TableColumn TenBhytColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[16];
			}
		}

		// Token: 0x17000BA5 RID: 2981
		// (get) Token: 0x06001DC2 RID: 7618 RVA: 0x000723F4 File Offset: 0x000705F4
		public static TableSchema.TableColumn DonviTinhColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[17];
			}
		}

		// Token: 0x17000BA6 RID: 2982
		// (get) Token: 0x06001DC3 RID: 7619 RVA: 0x00072418 File Offset: 0x00070618
		public static TableSchema.TableColumn SttInColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[18];
			}
		}

		// Token: 0x17000BA7 RID: 2983
		// (get) Token: 0x06001DC4 RID: 7620 RVA: 0x0007243C File Offset: 0x0007063C
		public static TableSchema.TableColumn IdKhoakcbColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[19];
			}
		}

		// Token: 0x17000BA8 RID: 2984
		// (get) Token: 0x06001DC5 RID: 7621 RVA: 0x00072460 File Offset: 0x00070660
		public static TableSchema.TableColumn IdPhongkhamColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[20];
			}
		}

		// Token: 0x17000BA9 RID: 2985
		// (get) Token: 0x06001DC6 RID: 7622 RVA: 0x00072484 File Offset: 0x00070684
		public static TableSchema.TableColumn IdBacsiChidinhColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[21];
			}
		}

		// Token: 0x17000BAA RID: 2986
		// (get) Token: 0x06001DC7 RID: 7623 RVA: 0x000724A8 File Offset: 0x000706A8
		public static TableSchema.TableColumn IdLoaithanhtoanColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[22];
			}
		}

		// Token: 0x17000BAB RID: 2987
		// (get) Token: 0x06001DC8 RID: 7624 RVA: 0x000724CC File Offset: 0x000706CC
		public static TableSchema.TableColumn TenLoaithanhtoanColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[23];
			}
		}

		// Token: 0x17000BAC RID: 2988
		// (get) Token: 0x06001DC9 RID: 7625 RVA: 0x000724F0 File Offset: 0x000706F0
		public static TableSchema.TableColumn MaDoituongKcbColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[24];
			}
		}

		// Token: 0x17000BAD RID: 2989
		// (get) Token: 0x06001DCA RID: 7626 RVA: 0x00072514 File Offset: 0x00070714
		public static TableSchema.TableColumn KieuChietkhauColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[25];
			}
		}

		// Token: 0x17000BAE RID: 2990
		// (get) Token: 0x06001DCB RID: 7627 RVA: 0x00072538 File Offset: 0x00070738
		public static TableSchema.TableColumn TileChietkhauColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[26];
			}
		}

		// Token: 0x17000BAF RID: 2991
		// (get) Token: 0x06001DCC RID: 7628 RVA: 0x0007255C File Offset: 0x0007075C
		public static TableSchema.TableColumn TienChietkhauColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[27];
			}
		}

		// Token: 0x17000BB0 RID: 2992
		// (get) Token: 0x06001DCD RID: 7629 RVA: 0x00072580 File Offset: 0x00070780
		public static TableSchema.TableColumn TrangthaiHuyColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[28];
			}
		}

		// Token: 0x17000BB1 RID: 2993
		// (get) Token: 0x06001DCE RID: 7630 RVA: 0x000725A4 File Offset: 0x000707A4
		public static TableSchema.TableColumn TrangthaiBhytColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[29];
			}
		}

		// Token: 0x17000BB2 RID: 2994
		// (get) Token: 0x06001DCF RID: 7631 RVA: 0x000725C8 File Offset: 0x000707C8
		public static TableSchema.TableColumn TrangthaiChuyenColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[30];
			}
		}

		// Token: 0x17000BB3 RID: 2995
		// (get) Token: 0x06001DD0 RID: 7632 RVA: 0x000725EC File Offset: 0x000707EC
		public static TableSchema.TableColumn TinhChiphiColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[31];
			}
		}

		// Token: 0x17000BB4 RID: 2996
		// (get) Token: 0x06001DD1 RID: 7633 RVA: 0x00072610 File Offset: 0x00070810
		public static TableSchema.TableColumn NoiTruColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[32];
			}
		}

		// Token: 0x17000BB5 RID: 2997
		// (get) Token: 0x06001DD2 RID: 7634 RVA: 0x00072634 File Offset: 0x00070834
		public static TableSchema.TableColumn IdGoiColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[33];
			}
		}

		// Token: 0x17000BB6 RID: 2998
		// (get) Token: 0x06001DD3 RID: 7635 RVA: 0x00072658 File Offset: 0x00070858
		public static TableSchema.TableColumn TrongGoiColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[34];
			}
		}

		// Token: 0x17000BB7 RID: 2999
		// (get) Token: 0x06001DD4 RID: 7636 RVA: 0x0007267C File Offset: 0x0007087C
		public static TableSchema.TableColumn IdKhamColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[35];
			}
		}

		// Token: 0x17000BB8 RID: 3000
		// (get) Token: 0x06001DD5 RID: 7637 RVA: 0x000726A0 File Offset: 0x000708A0
		public static TableSchema.TableColumn NguonGocColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[36];
			}
		}

		// Token: 0x17000BB9 RID: 3001
		// (get) Token: 0x06001DD6 RID: 7638 RVA: 0x000726C4 File Offset: 0x000708C4
		public static TableSchema.TableColumn IdThanhtoanhuyColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[37];
			}
		}

		// Token: 0x17000BBA RID: 3002
		// (get) Token: 0x06001DD7 RID: 7639 RVA: 0x000726E8 File Offset: 0x000708E8
		public static TableSchema.TableColumn IdLichsuDoituongKcbColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[38];
			}
		}

		// Token: 0x17000BBB RID: 3003
		// (get) Token: 0x06001DD8 RID: 7640 RVA: 0x0007270C File Offset: 0x0007090C
		public static TableSchema.TableColumn MatheBhytColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[39];
			}
		}

		// Token: 0x17000BBC RID: 3004
		// (get) Token: 0x06001DD9 RID: 7641 RVA: 0x00072730 File Offset: 0x00070930
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[40];
			}
		}

		// Token: 0x17000BBD RID: 3005
		// (get) Token: 0x06001DDA RID: 7642 RVA: 0x00072754 File Offset: 0x00070954
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[41];
			}
		}

		// Token: 0x06001DDB RID: 7643 RVA: 0x00072778 File Offset: 0x00070978
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06001DDC RID: 7644 RVA: 0x00072790 File Offset: 0x00070990
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06001DDD RID: 7645 RVA: 0x000727A8 File Offset: 0x000709A8
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06001DDE RID: 7646 RVA: 0x000727B0 File Offset: 0x000709B0
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001DDF RID: 7647 RVA: 0x000727B9 File Offset: 0x000709B9
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001DE0 RID: 7648 RVA: 0x000727C2 File Offset: 0x000709C2
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001DE1 RID: 7649 RVA: 0x000727CC File Offset: 0x000709CC
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06001DE2 RID: 7650 RVA: 0x000727E4 File Offset: 0x000709E4
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06001DE3 RID: 7651 RVA: 0x000727FC File Offset: 0x000709FC
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06001DE4 RID: 7652 RVA: 0x00072814 File Offset: 0x00070A14
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06001DE5 RID: 7653 RVA: 0x0007282C File Offset: 0x00070A2C
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06001DE6 RID: 7654 RVA: 0x00072844 File Offset: 0x00070A44
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06001DE7 RID: 7655 RVA: 0x0007285B File Offset: 0x00070A5B
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06001DE8 RID: 7656 RVA: 0x00072863 File Offset: 0x00070A63
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06001DE9 RID: 7657 RVA: 0x0007286B File Offset: 0x00070A6B
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06001DEA RID: 7658 RVA: 0x00072874 File Offset: 0x00070A74
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06001DEB RID: 7659 RVA: 0x0007288C File Offset: 0x00070A8C
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06001DEC RID: 7660 RVA: 0x000728A4 File Offset: 0x00070AA4
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06001DED RID: 7661 RVA: 0x000728BC File Offset: 0x00070ABC
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06001DEE RID: 7662 RVA: 0x000728D3 File Offset: 0x00070AD3
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06001DEF RID: 7663 RVA: 0x000728E0 File Offset: 0x00070AE0
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06001DF0 RID: 7664 RVA: 0x000728F8 File Offset: 0x00070AF8
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06001DF1 RID: 7665 RVA: 0x00072910 File Offset: 0x00070B10
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06001DF2 RID: 7666 RVA: 0x00072928 File Offset: 0x00070B28
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06001DF3 RID: 7667 RVA: 0x00072940 File Offset: 0x00070B40
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06001DF4 RID: 7668 RVA: 0x00072958 File Offset: 0x00070B58
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06001DF5 RID: 7669 RVA: 0x00072964 File Offset: 0x00070B64
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06001DF6 RID: 7670 RVA: 0x0007297B File Offset: 0x00070B7B
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06001DF7 RID: 7671 RVA: 0x00072984 File Offset: 0x00070B84
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06001DF8 RID: 7672 RVA: 0x00072990 File Offset: 0x00070B90
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06001DF9 RID: 7673 RVA: 0x000729A7 File Offset: 0x00070BA7
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06001DFA RID: 7674 RVA: 0x000729AF File Offset: 0x00070BAF
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06001DFB RID: 7675 RVA: 0x000729B7 File Offset: 0x00070BB7
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06001DFC RID: 7676 RVA: 0x000729C0 File Offset: 0x00070BC0
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06001DFD RID: 7677 RVA: 0x000729D7 File Offset: 0x00070BD7
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06001DFE RID: 7678 RVA: 0x000729E0 File Offset: 0x00070BE0
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06001DFF RID: 7679 RVA: 0x000729F7 File Offset: 0x00070BF7
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06001E00 RID: 7680 RVA: 0x00072A00 File Offset: 0x00070C00
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06001E01 RID: 7681 RVA: 0x00072A18 File Offset: 0x00070C18
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06001E02 RID: 7682 RVA: 0x00072A30 File Offset: 0x00070C30
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020000DF RID: 223
		public struct Columns
		{
			// Token: 0x04000649 RID: 1609
			public static string IdChitiet = "id_chitiet";

			// Token: 0x0400064A RID: 1610
			public static string IdThanhtoan = "id_thanhtoan";

			// Token: 0x0400064B RID: 1611
			public static string MadoituongGia = "madoituong_gia";

			// Token: 0x0400064C RID: 1612
			public static string PtramBhytGoc = "ptram_bhyt_goc";

			// Token: 0x0400064D RID: 1613
			public static string PtramBhyt = "ptram_bhyt";

			// Token: 0x0400064E RID: 1614
			public static string SoLuong = "so_luong";

			// Token: 0x0400064F RID: 1615
			public static string DonGia = "don_gia";

			// Token: 0x04000650 RID: 1616
			public static string BnhanChitra = "bnhan_chitra";

			// Token: 0x04000651 RID: 1617
			public static string BhytChitra = "bhyt_chitra";

			// Token: 0x04000652 RID: 1618
			public static string PhuThu = "phu_thu";

			// Token: 0x04000653 RID: 1619
			public static string TuTuc = "tu_tuc";

			// Token: 0x04000654 RID: 1620
			public static string IdPhieu = "id_phieu";

			// Token: 0x04000655 RID: 1621
			public static string IdPhieuChitiet = "id_phieu_chitiet";

			// Token: 0x04000656 RID: 1622
			public static string IdDichvu = "id_dichvu";

			// Token: 0x04000657 RID: 1623
			public static string IdChitietdichvu = "id_chitietdichvu";

			// Token: 0x04000658 RID: 1624
			public static string TenChitietdichvu = "ten_chitietdichvu";

			// Token: 0x04000659 RID: 1625
			public static string TenBhyt = "ten_bhyt";

			// Token: 0x0400065A RID: 1626
			public static string DonviTinh = "donvi_tinh";

			// Token: 0x0400065B RID: 1627
			public static string SttIn = "stt_in";

			// Token: 0x0400065C RID: 1628
			public static string IdKhoakcb = "id_khoakcb";

			// Token: 0x0400065D RID: 1629
			public static string IdPhongkham = "id_phongkham";

			// Token: 0x0400065E RID: 1630
			public static string IdBacsiChidinh = "id_bacsi_chidinh";

			// Token: 0x0400065F RID: 1631
			public static string IdLoaithanhtoan = "id_loaithanhtoan";

			// Token: 0x04000660 RID: 1632
			public static string TenLoaithanhtoan = "ten_loaithanhtoan";

			// Token: 0x04000661 RID: 1633
			public static string MaDoituongKcb = "ma_doituong_kcb";

			// Token: 0x04000662 RID: 1634
			public static string KieuChietkhau = "kieu_chietkhau";

			// Token: 0x04000663 RID: 1635
			public static string TileChietkhau = "tile_chietkhau";

			// Token: 0x04000664 RID: 1636
			public static string TienChietkhau = "tien_chietkhau";

			// Token: 0x04000665 RID: 1637
			public static string TrangthaiHuy = "trangthai_huy";

			// Token: 0x04000666 RID: 1638
			public static string TrangthaiBhyt = "trangthai_bhyt";

			// Token: 0x04000667 RID: 1639
			public static string TrangthaiChuyen = "trangthai_chuyen";

			// Token: 0x04000668 RID: 1640
			public static string TinhChiphi = "tinh_chiphi";

			// Token: 0x04000669 RID: 1641
			public static string NoiTru = "noi_tru";

			// Token: 0x0400066A RID: 1642
			public static string IdGoi = "id_goi";

			// Token: 0x0400066B RID: 1643
			public static string TrongGoi = "trong_goi";

			// Token: 0x0400066C RID: 1644
			public static string IdKham = "id_kham";

			// Token: 0x0400066D RID: 1645
			public static string NguonGoc = "nguon_goc";

			// Token: 0x0400066E RID: 1646
			public static string IdThanhtoanhuy = "id_thanhtoanhuy";

			// Token: 0x0400066F RID: 1647
			public static string IdLichsuDoituongKcb = "id_lichsu_doituong_Kcb";

			// Token: 0x04000670 RID: 1648
			public static string MatheBhyt = "mathe_bhyt";

			// Token: 0x04000671 RID: 1649
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000672 RID: 1650
			public static string NguoiTao = "nguoi_tao";
		}
	}
}
