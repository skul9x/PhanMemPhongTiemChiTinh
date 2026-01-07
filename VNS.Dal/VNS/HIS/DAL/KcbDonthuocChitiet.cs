using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000AA RID: 170
	[Serializable]
	public class KcbDonthuocChitiet : ActiveRecord<KcbDonthuocChitiet>, IActiveRecord, IRecordBase
	{
		// Token: 0x06001551 RID: 5457 RVA: 0x000503CC File Offset: 0x0004E5CC
		public KcbDonthuocChitiet()
		{
			KcbDonthuocChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06001552 RID: 5458 RVA: 0x000503EB File Offset: 0x0004E5EB
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06001553 RID: 5459 RVA: 0x000503F8 File Offset: 0x0004E5F8
		public KcbDonthuocChitiet(bool useDatabaseDefaults)
		{
			KcbDonthuocChitiet.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06001554 RID: 5460 RVA: 0x0005042A File Offset: 0x0004E62A
		public KcbDonthuocChitiet(object keyID)
		{
			KcbDonthuocChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06001555 RID: 5461 RVA: 0x0005044A File Offset: 0x0004E64A
		public KcbDonthuocChitiet(string columnName, object columnValue)
		{
			KcbDonthuocChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06001556 RID: 5462 RVA: 0x0005046B File Offset: 0x0004E66B
		protected static void SetSQLProps()
		{
			KcbDonthuocChitiet.GetTableSchema();
		}

		// Token: 0x06001557 RID: 5463 RVA: 0x00050474 File Offset: 0x0004E674
		public static Query CreateQuery()
		{
			return new Query(KcbDonthuocChitiet.Schema);
		}

		// Token: 0x1700081B RID: 2075
		// (get) Token: 0x06001558 RID: 5464 RVA: 0x00050490 File Offset: 0x0004E690
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<KcbDonthuocChitiet>.BaseSchema == null)
				{
					KcbDonthuocChitiet.SetSQLProps();
				}
				return RecordBase<KcbDonthuocChitiet>.BaseSchema;
			}
		}

		// Token: 0x06001559 RID: 5465 RVA: 0x000504BC File Offset: 0x0004E6BC
		private static void GetTableSchema()
		{
			if (!RecordBase<KcbDonthuocChitiet>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("kcb_donthuoc_chitiet", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_chitietdonthuoc";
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
				tableColumn2.ColumnName = "id_donthuoc";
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
				tableColumn3.ColumnName = "id_donthuoc_chuyengoi";
				tableColumn3.DataType = DbType.Int64;
				tableColumn3.MaxLength = 0;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = true;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "id_benhnhan";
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
				tableColumn5.ColumnName = "ma_luotkham";
				tableColumn5.DataType = DbType.String;
				tableColumn5.MaxLength = 10;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = true;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "id_kham";
				tableColumn6.DataType = DbType.Int64;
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
				tableColumn7.ColumnName = "id_kho";
				tableColumn7.DataType = DbType.Int32;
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
				tableColumn8.ColumnName = "id_thuoc";
				tableColumn8.DataType = DbType.Int32;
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
				tableColumn9.ColumnName = "ngay_hethan";
				tableColumn9.DataType = DbType.DateTime;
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
				tableColumn10.ColumnName = "so_luong";
				tableColumn10.DataType = DbType.Int32;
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
				tableColumn11.ColumnName = "sluong_sua";
				tableColumn11.DataType = DbType.Int32;
				tableColumn11.MaxLength = 0;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "((0))";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "sluong_linh";
				tableColumn12.DataType = DbType.Int32;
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
				tableColumn13.ColumnName = "don_gia";
				tableColumn13.DataType = DbType.Decimal;
				tableColumn13.MaxLength = 0;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = false;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				tableColumn13.DefaultSetting = "((0))";
				tableColumn13.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "id_thuockho";
				tableColumn14.DataType = DbType.Int64;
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
				tableColumn15.ColumnName = "ngay_nhap";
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
				tableColumn16.ColumnName = "gia_nhap";
				tableColumn16.DataType = DbType.Decimal;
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
				tableColumn17.ColumnName = "gia_ban";
				tableColumn17.DataType = DbType.Decimal;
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
				tableColumn18.ColumnName = "gia_bhyt";
				tableColumn18.DataType = DbType.Decimal;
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
				tableColumn19.ColumnName = "so_lo";
				tableColumn19.DataType = DbType.String;
				tableColumn19.MaxLength = 20;
				tableColumn19.AutoIncrement = false;
				tableColumn19.IsNullable = true;
				tableColumn19.IsPrimaryKey = false;
				tableColumn19.IsForeignKey = false;
				tableColumn19.IsReadOnly = false;
				tableColumn19.DefaultSetting = "";
				tableColumn19.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn19);
				TableSchema.TableColumn tableColumn20 = new TableSchema.TableColumn(table);
				tableColumn20.ColumnName = "vat";
				tableColumn20.DataType = DbType.Decimal;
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
				tableColumn21.ColumnName = "ma_nhacungcap";
				tableColumn21.DataType = DbType.String;
				tableColumn21.MaxLength = 20;
				tableColumn21.AutoIncrement = false;
				tableColumn21.IsNullable = true;
				tableColumn21.IsPrimaryKey = false;
				tableColumn21.IsForeignKey = false;
				tableColumn21.IsReadOnly = false;
				tableColumn21.DefaultSetting = "";
				tableColumn21.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn21);
				TableSchema.TableColumn tableColumn22 = new TableSchema.TableColumn(table);
				tableColumn22.ColumnName = "phu_thu";
				tableColumn22.DataType = DbType.Decimal;
				tableColumn22.MaxLength = 0;
				tableColumn22.AutoIncrement = false;
				tableColumn22.IsNullable = true;
				tableColumn22.IsPrimaryKey = false;
				tableColumn22.IsForeignKey = false;
				tableColumn22.IsReadOnly = false;
				tableColumn22.DefaultSetting = "((0))";
				tableColumn22.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn22);
				TableSchema.TableColumn tableColumn23 = new TableSchema.TableColumn(table);
				tableColumn23.ColumnName = "phuthu_dungtuyen";
				tableColumn23.DataType = DbType.Decimal;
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
				tableColumn24.ColumnName = "phuthu_traituyen";
				tableColumn24.DataType = DbType.Decimal;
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
				tableColumn25.ColumnName = "mota_them";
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
				tableColumn26.ColumnName = "soluong_huy";
				tableColumn26.DataType = DbType.Int32;
				tableColumn26.MaxLength = 0;
				tableColumn26.AutoIncrement = false;
				tableColumn26.IsNullable = true;
				tableColumn26.IsPrimaryKey = false;
				tableColumn26.IsForeignKey = false;
				tableColumn26.IsReadOnly = false;
				tableColumn26.DefaultSetting = "((0))";
				tableColumn26.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn26);
				TableSchema.TableColumn tableColumn27 = new TableSchema.TableColumn(table);
				tableColumn27.ColumnName = "trangthai_huy";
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
				tableColumn28.ColumnName = "nguoi_huy";
				tableColumn28.DataType = DbType.String;
				tableColumn28.MaxLength = 20;
				tableColumn28.AutoIncrement = false;
				tableColumn28.IsNullable = true;
				tableColumn28.IsPrimaryKey = false;
				tableColumn28.IsForeignKey = false;
				tableColumn28.IsReadOnly = false;
				tableColumn28.DefaultSetting = "";
				tableColumn28.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn28);
				TableSchema.TableColumn tableColumn29 = new TableSchema.TableColumn(table);
				tableColumn29.ColumnName = "ngay_huy";
				tableColumn29.DataType = DbType.DateTime;
				tableColumn29.MaxLength = 0;
				tableColumn29.AutoIncrement = false;
				tableColumn29.IsNullable = true;
				tableColumn29.IsPrimaryKey = false;
				tableColumn29.IsForeignKey = false;
				tableColumn29.IsReadOnly = false;
				tableColumn29.DefaultSetting = "";
				tableColumn29.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn29);
				TableSchema.TableColumn tableColumn30 = new TableSchema.TableColumn(table);
				tableColumn30.ColumnName = "tu_tuc";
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
				tableColumn31.ColumnName = "trang_thai";
				tableColumn31.DataType = DbType.Byte;
				tableColumn31.MaxLength = 0;
				tableColumn31.AutoIncrement = false;
				tableColumn31.IsNullable = true;
				tableColumn31.IsPrimaryKey = false;
				tableColumn31.IsForeignKey = false;
				tableColumn31.IsReadOnly = false;
				tableColumn31.DefaultSetting = "((0))";
				tableColumn31.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn31);
				TableSchema.TableColumn tableColumn32 = new TableSchema.TableColumn(table);
				tableColumn32.ColumnName = "trangthai_tonghop";
				tableColumn32.DataType = DbType.Byte;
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
				tableColumn33.ColumnName = "ngay_xacnhan";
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
				tableColumn34.ColumnName = "trangthai_bhyt";
				tableColumn34.DataType = DbType.Byte;
				tableColumn34.MaxLength = 0;
				tableColumn34.AutoIncrement = false;
				tableColumn34.IsNullable = true;
				tableColumn34.IsPrimaryKey = false;
				tableColumn34.IsForeignKey = false;
				tableColumn34.IsReadOnly = false;
				tableColumn34.DefaultSetting = "((0))";
				tableColumn34.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn34);
				TableSchema.TableColumn tableColumn35 = new TableSchema.TableColumn(table);
				tableColumn35.ColumnName = "stt_in";
				tableColumn35.DataType = DbType.Int16;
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
				tableColumn36.ColumnName = "madoituong_gia";
				tableColumn36.DataType = DbType.String;
				tableColumn36.MaxLength = 5;
				tableColumn36.AutoIncrement = false;
				tableColumn36.IsNullable = true;
				tableColumn36.IsPrimaryKey = false;
				tableColumn36.IsForeignKey = false;
				tableColumn36.IsReadOnly = false;
				tableColumn36.DefaultSetting = "";
				tableColumn36.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn36);
				TableSchema.TableColumn tableColumn37 = new TableSchema.TableColumn(table);
				tableColumn37.ColumnName = "ptram_bhyt_goc";
				tableColumn37.DataType = DbType.Decimal;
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
				tableColumn38.ColumnName = "ptram_bhyt";
				tableColumn38.DataType = DbType.Decimal;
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
				tableColumn39.ColumnName = "bhyt_chitra";
				tableColumn39.DataType = DbType.Decimal;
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
				tableColumn40.ColumnName = "bnhan_chitra";
				tableColumn40.DataType = DbType.Decimal;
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
				tableColumn41.ColumnName = "ma_doituong_kcb";
				tableColumn41.DataType = DbType.AnsiString;
				tableColumn41.MaxLength = 50;
				tableColumn41.AutoIncrement = false;
				tableColumn41.IsNullable = true;
				tableColumn41.IsPrimaryKey = false;
				tableColumn41.IsForeignKey = false;
				tableColumn41.IsReadOnly = false;
				tableColumn41.DefaultSetting = "";
				tableColumn41.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn41);
				TableSchema.TableColumn tableColumn42 = new TableSchema.TableColumn(table);
				tableColumn42.ColumnName = "id_thanhtoan";
				tableColumn42.DataType = DbType.Int32;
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
				tableColumn43.ColumnName = "trangthai_thanhtoan";
				tableColumn43.DataType = DbType.Byte;
				tableColumn43.MaxLength = 0;
				tableColumn43.AutoIncrement = false;
				tableColumn43.IsNullable = true;
				tableColumn43.IsPrimaryKey = false;
				tableColumn43.IsForeignKey = false;
				tableColumn43.IsReadOnly = false;
				tableColumn43.DefaultSetting = "((0))";
				tableColumn43.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn43);
				TableSchema.TableColumn tableColumn44 = new TableSchema.TableColumn(table);
				tableColumn44.ColumnName = "ngay_thanhtoan";
				tableColumn44.DataType = DbType.DateTime;
				tableColumn44.MaxLength = 0;
				tableColumn44.AutoIncrement = false;
				tableColumn44.IsNullable = true;
				tableColumn44.IsPrimaryKey = false;
				tableColumn44.IsForeignKey = false;
				tableColumn44.IsReadOnly = false;
				tableColumn44.DefaultSetting = "";
				tableColumn44.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn44);
				TableSchema.TableColumn tableColumn45 = new TableSchema.TableColumn(table);
				tableColumn45.ColumnName = "cach_dung";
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
				tableColumn46.ColumnName = "chidan_them";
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
				tableColumn47.ColumnName = "donvi_tinh";
				tableColumn47.DataType = DbType.String;
				tableColumn47.MaxLength = 20;
				tableColumn47.AutoIncrement = false;
				tableColumn47.IsNullable = true;
				tableColumn47.IsPrimaryKey = false;
				tableColumn47.IsForeignKey = false;
				tableColumn47.IsReadOnly = false;
				tableColumn47.DefaultSetting = "";
				tableColumn47.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn47);
				TableSchema.TableColumn tableColumn48 = new TableSchema.TableColumn(table);
				tableColumn48.ColumnName = "solan_dung";
				tableColumn48.DataType = DbType.String;
				tableColumn48.MaxLength = 10;
				tableColumn48.AutoIncrement = false;
				tableColumn48.IsNullable = true;
				tableColumn48.IsPrimaryKey = false;
				tableColumn48.IsForeignKey = false;
				tableColumn48.IsReadOnly = false;
				tableColumn48.DefaultSetting = "";
				tableColumn48.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn48);
				TableSchema.TableColumn tableColumn49 = new TableSchema.TableColumn(table);
				tableColumn49.ColumnName = "soluong_dung";
				tableColumn49.DataType = DbType.String;
				tableColumn49.MaxLength = 10;
				tableColumn49.AutoIncrement = false;
				tableColumn49.IsNullable = true;
				tableColumn49.IsPrimaryKey = false;
				tableColumn49.IsForeignKey = false;
				tableColumn49.IsReadOnly = false;
				tableColumn49.DefaultSetting = "";
				tableColumn49.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn49);
				TableSchema.TableColumn tableColumn50 = new TableSchema.TableColumn(table);
				tableColumn50.ColumnName = "trangthai_chuyen";
				tableColumn50.DataType = DbType.Byte;
				tableColumn50.MaxLength = 0;
				tableColumn50.AutoIncrement = false;
				tableColumn50.IsNullable = true;
				tableColumn50.IsPrimaryKey = false;
				tableColumn50.IsForeignKey = false;
				tableColumn50.IsReadOnly = false;
				tableColumn50.DefaultSetting = "((0))";
				tableColumn50.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn50);
				TableSchema.TableColumn tableColumn51 = new TableSchema.TableColumn(table);
				tableColumn51.ColumnName = "ngay_tao";
				tableColumn51.DataType = DbType.DateTime;
				tableColumn51.MaxLength = 0;
				tableColumn51.AutoIncrement = false;
				tableColumn51.IsNullable = true;
				tableColumn51.IsPrimaryKey = false;
				tableColumn51.IsForeignKey = false;
				tableColumn51.IsReadOnly = false;
				tableColumn51.DefaultSetting = "";
				tableColumn51.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn51);
				TableSchema.TableColumn tableColumn52 = new TableSchema.TableColumn(table);
				tableColumn52.ColumnName = "nguoi_tao";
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
				tableColumn53.ColumnName = "ngay_sua";
				tableColumn53.DataType = DbType.DateTime;
				tableColumn53.MaxLength = 0;
				tableColumn53.AutoIncrement = false;
				tableColumn53.IsNullable = true;
				tableColumn53.IsPrimaryKey = false;
				tableColumn53.IsForeignKey = false;
				tableColumn53.IsReadOnly = false;
				tableColumn53.DefaultSetting = "";
				tableColumn53.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn53);
				TableSchema.TableColumn tableColumn54 = new TableSchema.TableColumn(table);
				tableColumn54.ColumnName = "nguoi_sua";
				tableColumn54.DataType = DbType.String;
				tableColumn54.MaxLength = 30;
				tableColumn54.AutoIncrement = false;
				tableColumn54.IsNullable = true;
				tableColumn54.IsPrimaryKey = false;
				tableColumn54.IsForeignKey = false;
				tableColumn54.IsReadOnly = false;
				tableColumn54.DefaultSetting = "";
				tableColumn54.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn54);
				TableSchema.TableColumn tableColumn55 = new TableSchema.TableColumn(table);
				tableColumn55.ColumnName = "tile_chietkhau";
				tableColumn55.DataType = DbType.Decimal;
				tableColumn55.MaxLength = 0;
				tableColumn55.AutoIncrement = false;
				tableColumn55.IsNullable = true;
				tableColumn55.IsPrimaryKey = false;
				tableColumn55.IsForeignKey = false;
				tableColumn55.IsReadOnly = false;
				tableColumn55.DefaultSetting = "";
				tableColumn55.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn55);
				TableSchema.TableColumn tableColumn56 = new TableSchema.TableColumn(table);
				tableColumn56.ColumnName = "tien_chietkhau";
				tableColumn56.DataType = DbType.Decimal;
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
				tableColumn57.ColumnName = "kieu_chietkhau";
				tableColumn57.DataType = DbType.String;
				tableColumn57.MaxLength = 5;
				tableColumn57.AutoIncrement = false;
				tableColumn57.IsNullable = true;
				tableColumn57.IsPrimaryKey = false;
				tableColumn57.IsForeignKey = false;
				tableColumn57.IsReadOnly = false;
				tableColumn57.DefaultSetting = "";
				tableColumn57.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn57);
				TableSchema.TableColumn tableColumn58 = new TableSchema.TableColumn(table);
				tableColumn58.ColumnName = "id_goi";
				tableColumn58.DataType = DbType.Int32;
				tableColumn58.MaxLength = 0;
				tableColumn58.AutoIncrement = false;
				tableColumn58.IsNullable = true;
				tableColumn58.IsPrimaryKey = false;
				tableColumn58.IsForeignKey = false;
				tableColumn58.IsReadOnly = false;
				tableColumn58.DefaultSetting = "";
				tableColumn58.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn58);
				TableSchema.TableColumn tableColumn59 = new TableSchema.TableColumn(table);
				tableColumn59.ColumnName = "trong_goi";
				tableColumn59.DataType = DbType.Byte;
				tableColumn59.MaxLength = 0;
				tableColumn59.AutoIncrement = false;
				tableColumn59.IsNullable = true;
				tableColumn59.IsPrimaryKey = false;
				tableColumn59.IsForeignKey = false;
				tableColumn59.IsReadOnly = false;
				tableColumn59.DefaultSetting = "";
				tableColumn59.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn59);
				TableSchema.TableColumn tableColumn60 = new TableSchema.TableColumn(table);
				tableColumn60.ColumnName = "kieu_biendong";
				tableColumn60.DataType = DbType.String;
				tableColumn60.MaxLength = 30;
				tableColumn60.AutoIncrement = false;
				tableColumn60.IsNullable = true;
				tableColumn60.IsPrimaryKey = false;
				tableColumn60.IsForeignKey = false;
				tableColumn60.IsReadOnly = false;
				tableColumn60.DefaultSetting = "";
				tableColumn60.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn60);
				TableSchema.TableColumn tableColumn61 = new TableSchema.TableColumn(table);
				tableColumn61.ColumnName = "nguon_thanhtoan";
				tableColumn61.DataType = DbType.Byte;
				tableColumn61.MaxLength = 0;
				tableColumn61.AutoIncrement = false;
				tableColumn61.IsNullable = true;
				tableColumn61.IsPrimaryKey = false;
				tableColumn61.IsForeignKey = false;
				tableColumn61.IsReadOnly = false;
				tableColumn61.DefaultSetting = "";
				tableColumn61.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn61);
				TableSchema.TableColumn tableColumn62 = new TableSchema.TableColumn(table);
				tableColumn62.ColumnName = "ip_maytao";
				tableColumn62.DataType = DbType.String;
				tableColumn62.MaxLength = 30;
				tableColumn62.AutoIncrement = false;
				tableColumn62.IsNullable = true;
				tableColumn62.IsPrimaryKey = false;
				tableColumn62.IsForeignKey = false;
				tableColumn62.IsReadOnly = false;
				tableColumn62.DefaultSetting = "";
				tableColumn62.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn62);
				TableSchema.TableColumn tableColumn63 = new TableSchema.TableColumn(table);
				tableColumn63.ColumnName = "ip_maysua";
				tableColumn63.DataType = DbType.String;
				tableColumn63.MaxLength = 30;
				tableColumn63.AutoIncrement = false;
				tableColumn63.IsNullable = true;
				tableColumn63.IsPrimaryKey = false;
				tableColumn63.IsForeignKey = false;
				tableColumn63.IsReadOnly = false;
				tableColumn63.DefaultSetting = "";
				tableColumn63.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn63);
				TableSchema.TableColumn tableColumn64 = new TableSchema.TableColumn(table);
				tableColumn64.ColumnName = "ten_maytao";
				tableColumn64.DataType = DbType.String;
				tableColumn64.MaxLength = 100;
				tableColumn64.AutoIncrement = false;
				tableColumn64.IsNullable = true;
				tableColumn64.IsPrimaryKey = false;
				tableColumn64.IsForeignKey = false;
				tableColumn64.IsReadOnly = false;
				tableColumn64.DefaultSetting = "";
				tableColumn64.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn64);
				TableSchema.TableColumn tableColumn65 = new TableSchema.TableColumn(table);
				tableColumn65.ColumnName = "ten_maysua";
				tableColumn65.DataType = DbType.String;
				tableColumn65.MaxLength = 100;
				tableColumn65.AutoIncrement = false;
				tableColumn65.IsNullable = true;
				tableColumn65.IsPrimaryKey = false;
				tableColumn65.IsForeignKey = false;
				tableColumn65.IsReadOnly = false;
				tableColumn65.DefaultSetting = "";
				tableColumn65.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn65);
				TableSchema.TableColumn tableColumn66 = new TableSchema.TableColumn(table);
				tableColumn66.ColumnName = "da_dung";
				tableColumn66.DataType = DbType.Byte;
				tableColumn66.MaxLength = 0;
				tableColumn66.AutoIncrement = false;
				tableColumn66.IsNullable = true;
				tableColumn66.IsPrimaryKey = false;
				tableColumn66.IsForeignKey = false;
				tableColumn66.IsReadOnly = false;
				tableColumn66.DefaultSetting = "";
				tableColumn66.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn66);
				TableSchema.TableColumn tableColumn67 = new TableSchema.TableColumn(table);
				tableColumn67.ColumnName = "lydo_tiemchung";
				tableColumn67.DataType = DbType.String;
				tableColumn67.MaxLength = 20;
				tableColumn67.AutoIncrement = false;
				tableColumn67.IsNullable = true;
				tableColumn67.IsPrimaryKey = false;
				tableColumn67.IsForeignKey = false;
				tableColumn67.IsReadOnly = false;
				tableColumn67.DefaultSetting = "";
				tableColumn67.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn67);
				TableSchema.TableColumn tableColumn68 = new TableSchema.TableColumn(table);
				tableColumn68.ColumnName = "nguoi_tiem";
				tableColumn68.DataType = DbType.Int16;
				tableColumn68.MaxLength = 0;
				tableColumn68.AutoIncrement = false;
				tableColumn68.IsNullable = true;
				tableColumn68.IsPrimaryKey = false;
				tableColumn68.IsForeignKey = false;
				tableColumn68.IsReadOnly = false;
				tableColumn68.DefaultSetting = "";
				tableColumn68.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn68);
				TableSchema.TableColumn tableColumn69 = new TableSchema.TableColumn(table);
				tableColumn69.ColumnName = "vitri_tiem";
				tableColumn69.DataType = DbType.String;
				tableColumn69.MaxLength = 20;
				tableColumn69.AutoIncrement = false;
				tableColumn69.IsNullable = true;
				tableColumn69.IsPrimaryKey = false;
				tableColumn69.IsForeignKey = false;
				tableColumn69.IsReadOnly = false;
				tableColumn69.DefaultSetting = "";
				tableColumn69.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn69);
				TableSchema.TableColumn tableColumn70 = new TableSchema.TableColumn(table);
				tableColumn70.ColumnName = "mui_thu";
				tableColumn70.DataType = DbType.Byte;
				tableColumn70.MaxLength = 0;
				tableColumn70.AutoIncrement = false;
				tableColumn70.IsNullable = true;
				tableColumn70.IsPrimaryKey = false;
				tableColumn70.IsForeignKey = false;
				tableColumn70.IsReadOnly = false;
				tableColumn70.DefaultSetting = "";
				tableColumn70.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn70);
				TableSchema.TableColumn tableColumn71 = new TableSchema.TableColumn(table);
				tableColumn71.ColumnName = "ngayhen_muiketiep";
				tableColumn71.DataType = DbType.DateTime;
				tableColumn71.MaxLength = 0;
				tableColumn71.AutoIncrement = false;
				tableColumn71.IsNullable = true;
				tableColumn71.IsPrimaryKey = false;
				tableColumn71.IsForeignKey = false;
				tableColumn71.IsReadOnly = false;
				tableColumn71.DefaultSetting = "";
				tableColumn71.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn71);
				TableSchema.TableColumn tableColumn72 = new TableSchema.TableColumn(table);
				tableColumn72.ColumnName = "phanung_sautiem";
				tableColumn72.DataType = DbType.String;
				tableColumn72.MaxLength = 20;
				tableColumn72.AutoIncrement = false;
				tableColumn72.IsNullable = true;
				tableColumn72.IsPrimaryKey = false;
				tableColumn72.IsForeignKey = false;
				tableColumn72.IsReadOnly = false;
				tableColumn72.DefaultSetting = "";
				tableColumn72.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn72);
				TableSchema.TableColumn tableColumn73 = new TableSchema.TableColumn(table);
				tableColumn73.ColumnName = "xutri";
				tableColumn73.DataType = DbType.String;
				tableColumn73.MaxLength = 20;
				tableColumn73.AutoIncrement = false;
				tableColumn73.IsNullable = true;
				tableColumn73.IsPrimaryKey = false;
				tableColumn73.IsForeignKey = false;
				tableColumn73.IsReadOnly = false;
				tableColumn73.DefaultSetting = "";
				tableColumn73.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn73);
				TableSchema.TableColumn tableColumn74 = new TableSchema.TableColumn(table);
				tableColumn74.ColumnName = "ketluan_nguyennhan";
				tableColumn74.DataType = DbType.String;
				tableColumn74.MaxLength = 20;
				tableColumn74.AutoIncrement = false;
				tableColumn74.IsNullable = true;
				tableColumn74.IsPrimaryKey = false;
				tableColumn74.IsForeignKey = false;
				tableColumn74.IsReadOnly = false;
				tableColumn74.DefaultSetting = "";
				tableColumn74.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn74);
				TableSchema.TableColumn tableColumn75 = new TableSchema.TableColumn(table);
				tableColumn75.ColumnName = "ket_qua";
				tableColumn75.DataType = DbType.String;
				tableColumn75.MaxLength = 20;
				tableColumn75.AutoIncrement = false;
				tableColumn75.IsNullable = true;
				tableColumn75.IsPrimaryKey = false;
				tableColumn75.IsForeignKey = false;
				tableColumn75.IsReadOnly = false;
				tableColumn75.DefaultSetting = "";
				tableColumn75.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn75);
				TableSchema.TableColumn tableColumn76 = new TableSchema.TableColumn(table);
				tableColumn76.ColumnName = "ngay_sudung";
				tableColumn76.DataType = DbType.DateTime;
				tableColumn76.MaxLength = 0;
				tableColumn76.AutoIncrement = false;
				tableColumn76.IsNullable = true;
				tableColumn76.IsPrimaryKey = false;
				tableColumn76.IsForeignKey = false;
				tableColumn76.IsReadOnly = false;
				tableColumn76.DefaultSetting = "";
				tableColumn76.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn76);
				TableSchema.TableColumn tableColumn77 = new TableSchema.TableColumn(table);
				tableColumn77.ColumnName = "so_dky";
				tableColumn77.DataType = DbType.String;
				tableColumn77.MaxLength = 30;
				tableColumn77.AutoIncrement = false;
				tableColumn77.IsNullable = true;
				tableColumn77.IsPrimaryKey = false;
				tableColumn77.IsForeignKey = false;
				tableColumn77.IsReadOnly = false;
				tableColumn77.DefaultSetting = "";
				tableColumn77.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn77);
				TableSchema.TableColumn tableColumn78 = new TableSchema.TableColumn(table);
				tableColumn78.ColumnName = "so_qdinhthau";
				tableColumn78.DataType = DbType.String;
				tableColumn78.MaxLength = 30;
				tableColumn78.AutoIncrement = false;
				tableColumn78.IsNullable = true;
				tableColumn78.IsPrimaryKey = false;
				tableColumn78.IsForeignKey = false;
				tableColumn78.IsReadOnly = false;
				tableColumn78.DefaultSetting = "";
				tableColumn78.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn78);
				RecordBase<KcbDonthuocChitiet>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("kcb_donthuoc_chitiet", table);
			}
		}

		// Token: 0x1700081C RID: 2076
		// (get) Token: 0x0600155A RID: 5466 RVA: 0x00052B1C File Offset: 0x00050D1C
		// (set) Token: 0x0600155B RID: 5467 RVA: 0x00052B39 File Offset: 0x00050D39
		[Bindable(true)]
		[XmlAttribute("IdChitietdonthuoc")]
		public long IdChitietdonthuoc
		{
			get
			{
				return base.GetColumnValue<long>(KcbDonthuocChitiet.Columns.IdChitietdonthuoc);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.IdChitietdonthuoc, value);
			}
		}

		// Token: 0x1700081D RID: 2077
		// (get) Token: 0x0600155C RID: 5468 RVA: 0x00052B50 File Offset: 0x00050D50
		// (set) Token: 0x0600155D RID: 5469 RVA: 0x00052B6D File Offset: 0x00050D6D
		[Bindable(true)]
		[XmlAttribute("IdDonthuoc")]
		public long IdDonthuoc
		{
			get
			{
				return base.GetColumnValue<long>(KcbDonthuocChitiet.Columns.IdDonthuoc);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.IdDonthuoc, value);
			}
		}

		// Token: 0x1700081E RID: 2078
		// (get) Token: 0x0600155E RID: 5470 RVA: 0x00052B84 File Offset: 0x00050D84
		// (set) Token: 0x0600155F RID: 5471 RVA: 0x00052BA1 File Offset: 0x00050DA1
		[XmlAttribute("IdDonthuocChuyengoi")]
		[Bindable(true)]
		public long? IdDonthuocChuyengoi
		{
			get
			{
				return base.GetColumnValue<long?>(KcbDonthuocChitiet.Columns.IdDonthuocChuyengoi);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.IdDonthuocChuyengoi, value);
			}
		}

		// Token: 0x1700081F RID: 2079
		// (get) Token: 0x06001560 RID: 5472 RVA: 0x00052BB8 File Offset: 0x00050DB8
		// (set) Token: 0x06001561 RID: 5473 RVA: 0x00052BD5 File Offset: 0x00050DD5
		[Bindable(true)]
		[XmlAttribute("IdBenhnhan")]
		public long? IdBenhnhan
		{
			get
			{
				return base.GetColumnValue<long?>(KcbDonthuocChitiet.Columns.IdBenhnhan);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.IdBenhnhan, value);
			}
		}

		// Token: 0x17000820 RID: 2080
		// (get) Token: 0x06001562 RID: 5474 RVA: 0x00052BEC File Offset: 0x00050DEC
		// (set) Token: 0x06001563 RID: 5475 RVA: 0x00052C09 File Offset: 0x00050E09
		[Bindable(true)]
		[XmlAttribute("MaLuotkham")]
		public string MaLuotkham
		{
			get
			{
				return base.GetColumnValue<string>(KcbDonthuocChitiet.Columns.MaLuotkham);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.MaLuotkham, value);
			}
		}

		// Token: 0x17000821 RID: 2081
		// (get) Token: 0x06001564 RID: 5476 RVA: 0x00052C1C File Offset: 0x00050E1C
		// (set) Token: 0x06001565 RID: 5477 RVA: 0x00052C39 File Offset: 0x00050E39
		[Bindable(true)]
		[XmlAttribute("IdKham")]
		public long? IdKham
		{
			get
			{
				return base.GetColumnValue<long?>(KcbDonthuocChitiet.Columns.IdKham);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.IdKham, value);
			}
		}

		// Token: 0x17000822 RID: 2082
		// (get) Token: 0x06001566 RID: 5478 RVA: 0x00052C50 File Offset: 0x00050E50
		// (set) Token: 0x06001567 RID: 5479 RVA: 0x00052C6D File Offset: 0x00050E6D
		[XmlAttribute("IdKho")]
		[Bindable(true)]
		public int? IdKho
		{
			get
			{
				return base.GetColumnValue<int?>(KcbDonthuocChitiet.Columns.IdKho);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.IdKho, value);
			}
		}

		// Token: 0x17000823 RID: 2083
		// (get) Token: 0x06001568 RID: 5480 RVA: 0x00052C84 File Offset: 0x00050E84
		// (set) Token: 0x06001569 RID: 5481 RVA: 0x00052CA1 File Offset: 0x00050EA1
		[Bindable(true)]
		[XmlAttribute("IdThuoc")]
		public int IdThuoc
		{
			get
			{
				return base.GetColumnValue<int>(KcbDonthuocChitiet.Columns.IdThuoc);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.IdThuoc, value);
			}
		}

		// Token: 0x17000824 RID: 2084
		// (get) Token: 0x0600156A RID: 5482 RVA: 0x00052CB8 File Offset: 0x00050EB8
		// (set) Token: 0x0600156B RID: 5483 RVA: 0x00052CD5 File Offset: 0x00050ED5
		[XmlAttribute("NgayHethan")]
		[Bindable(true)]
		public DateTime NgayHethan
		{
			get
			{
				return base.GetColumnValue<DateTime>(KcbDonthuocChitiet.Columns.NgayHethan);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.NgayHethan, value);
			}
		}

		// Token: 0x17000825 RID: 2085
		// (get) Token: 0x0600156C RID: 5484 RVA: 0x00052CEC File Offset: 0x00050EEC
		// (set) Token: 0x0600156D RID: 5485 RVA: 0x00052D09 File Offset: 0x00050F09
		[XmlAttribute("SoLuong")]
		[Bindable(true)]
		public int SoLuong
		{
			get
			{
				return base.GetColumnValue<int>(KcbDonthuocChitiet.Columns.SoLuong);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.SoLuong, value);
			}
		}

		// Token: 0x17000826 RID: 2086
		// (get) Token: 0x0600156E RID: 5486 RVA: 0x00052D20 File Offset: 0x00050F20
		// (set) Token: 0x0600156F RID: 5487 RVA: 0x00052D3D File Offset: 0x00050F3D
		[XmlAttribute("SluongSua")]
		[Bindable(true)]
		public int? SluongSua
		{
			get
			{
				return base.GetColumnValue<int?>(KcbDonthuocChitiet.Columns.SluongSua);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.SluongSua, value);
			}
		}

		// Token: 0x17000827 RID: 2087
		// (get) Token: 0x06001570 RID: 5488 RVA: 0x00052D54 File Offset: 0x00050F54
		// (set) Token: 0x06001571 RID: 5489 RVA: 0x00052D71 File Offset: 0x00050F71
		[XmlAttribute("SluongLinh")]
		[Bindable(true)]
		public int? SluongLinh
		{
			get
			{
				return base.GetColumnValue<int?>(KcbDonthuocChitiet.Columns.SluongLinh);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.SluongLinh, value);
			}
		}

		// Token: 0x17000828 RID: 2088
		// (get) Token: 0x06001572 RID: 5490 RVA: 0x00052D88 File Offset: 0x00050F88
		// (set) Token: 0x06001573 RID: 5491 RVA: 0x00052DA5 File Offset: 0x00050FA5
		[Bindable(true)]
		[XmlAttribute("DonGia")]
		public decimal DonGia
		{
			get
			{
				return base.GetColumnValue<decimal>(KcbDonthuocChitiet.Columns.DonGia);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.DonGia, value);
			}
		}

		// Token: 0x17000829 RID: 2089
		// (get) Token: 0x06001574 RID: 5492 RVA: 0x00052DBC File Offset: 0x00050FBC
		// (set) Token: 0x06001575 RID: 5493 RVA: 0x00052DD9 File Offset: 0x00050FD9
		[XmlAttribute("IdThuockho")]
		[Bindable(true)]
		public long? IdThuockho
		{
			get
			{
				return base.GetColumnValue<long?>(KcbDonthuocChitiet.Columns.IdThuockho);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.IdThuockho, value);
			}
		}

		// Token: 0x1700082A RID: 2090
		// (get) Token: 0x06001576 RID: 5494 RVA: 0x00052DF0 File Offset: 0x00050FF0
		// (set) Token: 0x06001577 RID: 5495 RVA: 0x00052E0D File Offset: 0x0005100D
		[Bindable(true)]
		[XmlAttribute("NgayNhap")]
		public DateTime? NgayNhap
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbDonthuocChitiet.Columns.NgayNhap);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.NgayNhap, value);
			}
		}

		// Token: 0x1700082B RID: 2091
		// (get) Token: 0x06001578 RID: 5496 RVA: 0x00052E24 File Offset: 0x00051024
		// (set) Token: 0x06001579 RID: 5497 RVA: 0x00052E41 File Offset: 0x00051041
		[XmlAttribute("GiaNhap")]
		[Bindable(true)]
		public decimal? GiaNhap
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbDonthuocChitiet.Columns.GiaNhap);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.GiaNhap, value);
			}
		}

		// Token: 0x1700082C RID: 2092
		// (get) Token: 0x0600157A RID: 5498 RVA: 0x00052E58 File Offset: 0x00051058
		// (set) Token: 0x0600157B RID: 5499 RVA: 0x00052E75 File Offset: 0x00051075
		[XmlAttribute("GiaBan")]
		[Bindable(true)]
		public decimal? GiaBan
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbDonthuocChitiet.Columns.GiaBan);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.GiaBan, value);
			}
		}

		// Token: 0x1700082D RID: 2093
		// (get) Token: 0x0600157C RID: 5500 RVA: 0x00052E8C File Offset: 0x0005108C
		// (set) Token: 0x0600157D RID: 5501 RVA: 0x00052EA9 File Offset: 0x000510A9
		[Bindable(true)]
		[XmlAttribute("GiaBhyt")]
		public decimal? GiaBhyt
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbDonthuocChitiet.Columns.GiaBhyt);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.GiaBhyt, value);
			}
		}

		// Token: 0x1700082E RID: 2094
		// (get) Token: 0x0600157E RID: 5502 RVA: 0x00052EC0 File Offset: 0x000510C0
		// (set) Token: 0x0600157F RID: 5503 RVA: 0x00052EDD File Offset: 0x000510DD
		[Bindable(true)]
		[XmlAttribute("SoLo")]
		public string SoLo
		{
			get
			{
				return base.GetColumnValue<string>(KcbDonthuocChitiet.Columns.SoLo);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.SoLo, value);
			}
		}

		// Token: 0x1700082F RID: 2095
		// (get) Token: 0x06001580 RID: 5504 RVA: 0x00052EF0 File Offset: 0x000510F0
		// (set) Token: 0x06001581 RID: 5505 RVA: 0x00052F0D File Offset: 0x0005110D
		[XmlAttribute("Vat")]
		[Bindable(true)]
		public decimal? Vat
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbDonthuocChitiet.Columns.Vat);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.Vat, value);
			}
		}

		// Token: 0x17000830 RID: 2096
		// (get) Token: 0x06001582 RID: 5506 RVA: 0x00052F24 File Offset: 0x00051124
		// (set) Token: 0x06001583 RID: 5507 RVA: 0x00052F41 File Offset: 0x00051141
		[Bindable(true)]
		[XmlAttribute("MaNhacungcap")]
		public string MaNhacungcap
		{
			get
			{
				return base.GetColumnValue<string>(KcbDonthuocChitiet.Columns.MaNhacungcap);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.MaNhacungcap, value);
			}
		}

		// Token: 0x17000831 RID: 2097
		// (get) Token: 0x06001584 RID: 5508 RVA: 0x00052F54 File Offset: 0x00051154
		// (set) Token: 0x06001585 RID: 5509 RVA: 0x00052F71 File Offset: 0x00051171
		[Bindable(true)]
		[XmlAttribute("PhuThu")]
		public decimal? PhuThu
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbDonthuocChitiet.Columns.PhuThu);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.PhuThu, value);
			}
		}

		// Token: 0x17000832 RID: 2098
		// (get) Token: 0x06001586 RID: 5510 RVA: 0x00052F88 File Offset: 0x00051188
		// (set) Token: 0x06001587 RID: 5511 RVA: 0x00052FA5 File Offset: 0x000511A5
		[XmlAttribute("PhuthuDungtuyen")]
		[Bindable(true)]
		public decimal? PhuthuDungtuyen
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbDonthuocChitiet.Columns.PhuthuDungtuyen);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.PhuthuDungtuyen, value);
			}
		}

		// Token: 0x17000833 RID: 2099
		// (get) Token: 0x06001588 RID: 5512 RVA: 0x00052FBC File Offset: 0x000511BC
		// (set) Token: 0x06001589 RID: 5513 RVA: 0x00052FD9 File Offset: 0x000511D9
		[XmlAttribute("PhuthuTraituyen")]
		[Bindable(true)]
		public decimal? PhuthuTraituyen
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbDonthuocChitiet.Columns.PhuthuTraituyen);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.PhuthuTraituyen, value);
			}
		}

		// Token: 0x17000834 RID: 2100
		// (get) Token: 0x0600158A RID: 5514 RVA: 0x00052FF0 File Offset: 0x000511F0
		// (set) Token: 0x0600158B RID: 5515 RVA: 0x0005300D File Offset: 0x0005120D
		[Bindable(true)]
		[XmlAttribute("MotaThem")]
		public string MotaThem
		{
			get
			{
				return base.GetColumnValue<string>(KcbDonthuocChitiet.Columns.MotaThem);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.MotaThem, value);
			}
		}

		// Token: 0x17000835 RID: 2101
		// (get) Token: 0x0600158C RID: 5516 RVA: 0x00053020 File Offset: 0x00051220
		// (set) Token: 0x0600158D RID: 5517 RVA: 0x0005303D File Offset: 0x0005123D
		[XmlAttribute("SoluongHuy")]
		[Bindable(true)]
		public int? SoluongHuy
		{
			get
			{
				return base.GetColumnValue<int?>(KcbDonthuocChitiet.Columns.SoluongHuy);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.SoluongHuy, value);
			}
		}

		// Token: 0x17000836 RID: 2102
		// (get) Token: 0x0600158E RID: 5518 RVA: 0x00053054 File Offset: 0x00051254
		// (set) Token: 0x0600158F RID: 5519 RVA: 0x00053071 File Offset: 0x00051271
		[Bindable(true)]
		[XmlAttribute("TrangthaiHuy")]
		public byte? TrangthaiHuy
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbDonthuocChitiet.Columns.TrangthaiHuy);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.TrangthaiHuy, value);
			}
		}

		// Token: 0x17000837 RID: 2103
		// (get) Token: 0x06001590 RID: 5520 RVA: 0x00053088 File Offset: 0x00051288
		// (set) Token: 0x06001591 RID: 5521 RVA: 0x000530A5 File Offset: 0x000512A5
		[Bindable(true)]
		[XmlAttribute("NguoiHuy")]
		public string NguoiHuy
		{
			get
			{
				return base.GetColumnValue<string>(KcbDonthuocChitiet.Columns.NguoiHuy);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.NguoiHuy, value);
			}
		}

		// Token: 0x17000838 RID: 2104
		// (get) Token: 0x06001592 RID: 5522 RVA: 0x000530B8 File Offset: 0x000512B8
		// (set) Token: 0x06001593 RID: 5523 RVA: 0x000530D5 File Offset: 0x000512D5
		[XmlAttribute("NgayHuy")]
		[Bindable(true)]
		public DateTime? NgayHuy
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbDonthuocChitiet.Columns.NgayHuy);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.NgayHuy, value);
			}
		}

		// Token: 0x17000839 RID: 2105
		// (get) Token: 0x06001594 RID: 5524 RVA: 0x000530EC File Offset: 0x000512EC
		// (set) Token: 0x06001595 RID: 5525 RVA: 0x00053109 File Offset: 0x00051309
		[Bindable(true)]
		[XmlAttribute("TuTuc")]
		public byte? TuTuc
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbDonthuocChitiet.Columns.TuTuc);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.TuTuc, value);
			}
		}

		// Token: 0x1700083A RID: 2106
		// (get) Token: 0x06001596 RID: 5526 RVA: 0x00053120 File Offset: 0x00051320
		// (set) Token: 0x06001597 RID: 5527 RVA: 0x0005313D File Offset: 0x0005133D
		[Bindable(true)]
		[XmlAttribute("TrangThai")]
		public byte? TrangThai
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbDonthuocChitiet.Columns.TrangThai);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.TrangThai, value);
			}
		}

		// Token: 0x1700083B RID: 2107
		// (get) Token: 0x06001598 RID: 5528 RVA: 0x00053154 File Offset: 0x00051354
		// (set) Token: 0x06001599 RID: 5529 RVA: 0x00053171 File Offset: 0x00051371
		[Bindable(true)]
		[XmlAttribute("TrangthaiTonghop")]
		public byte? TrangthaiTonghop
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbDonthuocChitiet.Columns.TrangthaiTonghop);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.TrangthaiTonghop, value);
			}
		}

		// Token: 0x1700083C RID: 2108
		// (get) Token: 0x0600159A RID: 5530 RVA: 0x00053188 File Offset: 0x00051388
		// (set) Token: 0x0600159B RID: 5531 RVA: 0x000531A5 File Offset: 0x000513A5
		[XmlAttribute("NgayXacnhan")]
		[Bindable(true)]
		public DateTime? NgayXacnhan
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbDonthuocChitiet.Columns.NgayXacnhan);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.NgayXacnhan, value);
			}
		}

		// Token: 0x1700083D RID: 2109
		// (get) Token: 0x0600159C RID: 5532 RVA: 0x000531BC File Offset: 0x000513BC
		// (set) Token: 0x0600159D RID: 5533 RVA: 0x000531D9 File Offset: 0x000513D9
		[Bindable(true)]
		[XmlAttribute("TrangthaiBhyt")]
		public byte? TrangthaiBhyt
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbDonthuocChitiet.Columns.TrangthaiBhyt);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.TrangthaiBhyt, value);
			}
		}

		// Token: 0x1700083E RID: 2110
		// (get) Token: 0x0600159E RID: 5534 RVA: 0x000531F0 File Offset: 0x000513F0
		// (set) Token: 0x0600159F RID: 5535 RVA: 0x0005320D File Offset: 0x0005140D
		[XmlAttribute("SttIn")]
		[Bindable(true)]
		public short? SttIn
		{
			get
			{
				return base.GetColumnValue<short?>(KcbDonthuocChitiet.Columns.SttIn);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.SttIn, value);
			}
		}

		// Token: 0x1700083F RID: 2111
		// (get) Token: 0x060015A0 RID: 5536 RVA: 0x00053224 File Offset: 0x00051424
		// (set) Token: 0x060015A1 RID: 5537 RVA: 0x00053241 File Offset: 0x00051441
		[XmlAttribute("MadoituongGia")]
		[Bindable(true)]
		public string MadoituongGia
		{
			get
			{
				return base.GetColumnValue<string>(KcbDonthuocChitiet.Columns.MadoituongGia);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.MadoituongGia, value);
			}
		}

		// Token: 0x17000840 RID: 2112
		// (get) Token: 0x060015A2 RID: 5538 RVA: 0x00053254 File Offset: 0x00051454
		// (set) Token: 0x060015A3 RID: 5539 RVA: 0x00053271 File Offset: 0x00051471
		[XmlAttribute("PtramBhytGoc")]
		[Bindable(true)]
		public decimal? PtramBhytGoc
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbDonthuocChitiet.Columns.PtramBhytGoc);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.PtramBhytGoc, value);
			}
		}

		// Token: 0x17000841 RID: 2113
		// (get) Token: 0x060015A4 RID: 5540 RVA: 0x00053288 File Offset: 0x00051488
		// (set) Token: 0x060015A5 RID: 5541 RVA: 0x000532A5 File Offset: 0x000514A5
		[Bindable(true)]
		[XmlAttribute("PtramBhyt")]
		public decimal? PtramBhyt
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbDonthuocChitiet.Columns.PtramBhyt);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.PtramBhyt, value);
			}
		}

		// Token: 0x17000842 RID: 2114
		// (get) Token: 0x060015A6 RID: 5542 RVA: 0x000532BC File Offset: 0x000514BC
		// (set) Token: 0x060015A7 RID: 5543 RVA: 0x000532D9 File Offset: 0x000514D9
		[XmlAttribute("BhytChitra")]
		[Bindable(true)]
		public decimal? BhytChitra
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbDonthuocChitiet.Columns.BhytChitra);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.BhytChitra, value);
			}
		}

		// Token: 0x17000843 RID: 2115
		// (get) Token: 0x060015A8 RID: 5544 RVA: 0x000532F0 File Offset: 0x000514F0
		// (set) Token: 0x060015A9 RID: 5545 RVA: 0x0005330D File Offset: 0x0005150D
		[Bindable(true)]
		[XmlAttribute("BnhanChitra")]
		public decimal? BnhanChitra
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbDonthuocChitiet.Columns.BnhanChitra);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.BnhanChitra, value);
			}
		}

		// Token: 0x17000844 RID: 2116
		// (get) Token: 0x060015AA RID: 5546 RVA: 0x00053324 File Offset: 0x00051524
		// (set) Token: 0x060015AB RID: 5547 RVA: 0x00053341 File Offset: 0x00051541
		[XmlAttribute("MaDoituongKcb")]
		[Bindable(true)]
		public string MaDoituongKcb
		{
			get
			{
				return base.GetColumnValue<string>(KcbDonthuocChitiet.Columns.MaDoituongKcb);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.MaDoituongKcb, value);
			}
		}

		// Token: 0x17000845 RID: 2117
		// (get) Token: 0x060015AC RID: 5548 RVA: 0x00053354 File Offset: 0x00051554
		// (set) Token: 0x060015AD RID: 5549 RVA: 0x00053371 File Offset: 0x00051571
		[XmlAttribute("IdThanhtoan")]
		[Bindable(true)]
		public int? IdThanhtoan
		{
			get
			{
				return base.GetColumnValue<int?>(KcbDonthuocChitiet.Columns.IdThanhtoan);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.IdThanhtoan, value);
			}
		}

		// Token: 0x17000846 RID: 2118
		// (get) Token: 0x060015AE RID: 5550 RVA: 0x00053388 File Offset: 0x00051588
		// (set) Token: 0x060015AF RID: 5551 RVA: 0x000533A5 File Offset: 0x000515A5
		[Bindable(true)]
		[XmlAttribute("TrangthaiThanhtoan")]
		public byte? TrangthaiThanhtoan
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbDonthuocChitiet.Columns.TrangthaiThanhtoan);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.TrangthaiThanhtoan, value);
			}
		}

		// Token: 0x17000847 RID: 2119
		// (get) Token: 0x060015B0 RID: 5552 RVA: 0x000533BC File Offset: 0x000515BC
		// (set) Token: 0x060015B1 RID: 5553 RVA: 0x000533D9 File Offset: 0x000515D9
		[Bindable(true)]
		[XmlAttribute("NgayThanhtoan")]
		public DateTime? NgayThanhtoan
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbDonthuocChitiet.Columns.NgayThanhtoan);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.NgayThanhtoan, value);
			}
		}

		// Token: 0x17000848 RID: 2120
		// (get) Token: 0x060015B2 RID: 5554 RVA: 0x000533F0 File Offset: 0x000515F0
		// (set) Token: 0x060015B3 RID: 5555 RVA: 0x0005340D File Offset: 0x0005160D
		[XmlAttribute("CachDung")]
		[Bindable(true)]
		public string CachDung
		{
			get
			{
				return base.GetColumnValue<string>(KcbDonthuocChitiet.Columns.CachDung);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.CachDung, value);
			}
		}

		// Token: 0x17000849 RID: 2121
		// (get) Token: 0x060015B4 RID: 5556 RVA: 0x00053420 File Offset: 0x00051620
		// (set) Token: 0x060015B5 RID: 5557 RVA: 0x0005343D File Offset: 0x0005163D
		[XmlAttribute("ChidanThem")]
		[Bindable(true)]
		public string ChidanThem
		{
			get
			{
				return base.GetColumnValue<string>(KcbDonthuocChitiet.Columns.ChidanThem);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.ChidanThem, value);
			}
		}

		// Token: 0x1700084A RID: 2122
		// (get) Token: 0x060015B6 RID: 5558 RVA: 0x00053450 File Offset: 0x00051650
		// (set) Token: 0x060015B7 RID: 5559 RVA: 0x0005346D File Offset: 0x0005166D
		[XmlAttribute("DonviTinh")]
		[Bindable(true)]
		public string DonviTinh
		{
			get
			{
				return base.GetColumnValue<string>(KcbDonthuocChitiet.Columns.DonviTinh);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.DonviTinh, value);
			}
		}

		// Token: 0x1700084B RID: 2123
		// (get) Token: 0x060015B8 RID: 5560 RVA: 0x00053480 File Offset: 0x00051680
		// (set) Token: 0x060015B9 RID: 5561 RVA: 0x0005349D File Offset: 0x0005169D
		[Bindable(true)]
		[XmlAttribute("SolanDung")]
		public string SolanDung
		{
			get
			{
				return base.GetColumnValue<string>(KcbDonthuocChitiet.Columns.SolanDung);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.SolanDung, value);
			}
		}

		// Token: 0x1700084C RID: 2124
		// (get) Token: 0x060015BA RID: 5562 RVA: 0x000534B0 File Offset: 0x000516B0
		// (set) Token: 0x060015BB RID: 5563 RVA: 0x000534CD File Offset: 0x000516CD
		[Bindable(true)]
		[XmlAttribute("SoluongDung")]
		public string SoluongDung
		{
			get
			{
				return base.GetColumnValue<string>(KcbDonthuocChitiet.Columns.SoluongDung);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.SoluongDung, value);
			}
		}

		// Token: 0x1700084D RID: 2125
		// (get) Token: 0x060015BC RID: 5564 RVA: 0x000534E0 File Offset: 0x000516E0
		// (set) Token: 0x060015BD RID: 5565 RVA: 0x000534FD File Offset: 0x000516FD
		[Bindable(true)]
		[XmlAttribute("TrangthaiChuyen")]
		public byte? TrangthaiChuyen
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbDonthuocChitiet.Columns.TrangthaiChuyen);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.TrangthaiChuyen, value);
			}
		}

		// Token: 0x1700084E RID: 2126
		// (get) Token: 0x060015BE RID: 5566 RVA: 0x00053514 File Offset: 0x00051714
		// (set) Token: 0x060015BF RID: 5567 RVA: 0x00053531 File Offset: 0x00051731
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
		public DateTime? NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbDonthuocChitiet.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.NgayTao, value);
			}
		}

		// Token: 0x1700084F RID: 2127
		// (get) Token: 0x060015C0 RID: 5568 RVA: 0x00053548 File Offset: 0x00051748
		// (set) Token: 0x060015C1 RID: 5569 RVA: 0x00053565 File Offset: 0x00051765
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(KcbDonthuocChitiet.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.NguoiTao, value);
			}
		}

		// Token: 0x17000850 RID: 2128
		// (get) Token: 0x060015C2 RID: 5570 RVA: 0x00053578 File Offset: 0x00051778
		// (set) Token: 0x060015C3 RID: 5571 RVA: 0x00053595 File Offset: 0x00051795
		[Bindable(true)]
		[XmlAttribute("NgaySua")]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbDonthuocChitiet.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.NgaySua, value);
			}
		}

		// Token: 0x17000851 RID: 2129
		// (get) Token: 0x060015C4 RID: 5572 RVA: 0x000535AC File Offset: 0x000517AC
		// (set) Token: 0x060015C5 RID: 5573 RVA: 0x000535C9 File Offset: 0x000517C9
		[XmlAttribute("NguoiSua")]
		[Bindable(true)]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(KcbDonthuocChitiet.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.NguoiSua, value);
			}
		}

		// Token: 0x17000852 RID: 2130
		// (get) Token: 0x060015C6 RID: 5574 RVA: 0x000535DC File Offset: 0x000517DC
		// (set) Token: 0x060015C7 RID: 5575 RVA: 0x000535F9 File Offset: 0x000517F9
		[XmlAttribute("TileChietkhau")]
		[Bindable(true)]
		public decimal? TileChietkhau
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbDonthuocChitiet.Columns.TileChietkhau);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.TileChietkhau, value);
			}
		}

		// Token: 0x17000853 RID: 2131
		// (get) Token: 0x060015C8 RID: 5576 RVA: 0x00053610 File Offset: 0x00051810
		// (set) Token: 0x060015C9 RID: 5577 RVA: 0x0005362D File Offset: 0x0005182D
		[Bindable(true)]
		[XmlAttribute("TienChietkhau")]
		public decimal? TienChietkhau
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbDonthuocChitiet.Columns.TienChietkhau);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.TienChietkhau, value);
			}
		}

		// Token: 0x17000854 RID: 2132
		// (get) Token: 0x060015CA RID: 5578 RVA: 0x00053644 File Offset: 0x00051844
		// (set) Token: 0x060015CB RID: 5579 RVA: 0x00053661 File Offset: 0x00051861
		[XmlAttribute("KieuChietkhau")]
		[Bindable(true)]
		public string KieuChietkhau
		{
			get
			{
				return base.GetColumnValue<string>(KcbDonthuocChitiet.Columns.KieuChietkhau);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.KieuChietkhau, value);
			}
		}

		// Token: 0x17000855 RID: 2133
		// (get) Token: 0x060015CC RID: 5580 RVA: 0x00053674 File Offset: 0x00051874
		// (set) Token: 0x060015CD RID: 5581 RVA: 0x00053691 File Offset: 0x00051891
		[XmlAttribute("IdGoi")]
		[Bindable(true)]
		public int? IdGoi
		{
			get
			{
				return base.GetColumnValue<int?>(KcbDonthuocChitiet.Columns.IdGoi);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.IdGoi, value);
			}
		}

		// Token: 0x17000856 RID: 2134
		// (get) Token: 0x060015CE RID: 5582 RVA: 0x000536A8 File Offset: 0x000518A8
		// (set) Token: 0x060015CF RID: 5583 RVA: 0x000536C5 File Offset: 0x000518C5
		[Bindable(true)]
		[XmlAttribute("TrongGoi")]
		public byte? TrongGoi
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbDonthuocChitiet.Columns.TrongGoi);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.TrongGoi, value);
			}
		}

		// Token: 0x17000857 RID: 2135
		// (get) Token: 0x060015D0 RID: 5584 RVA: 0x000536DC File Offset: 0x000518DC
		// (set) Token: 0x060015D1 RID: 5585 RVA: 0x000536F9 File Offset: 0x000518F9
		[Bindable(true)]
		[XmlAttribute("KieuBiendong")]
		public string KieuBiendong
		{
			get
			{
				return base.GetColumnValue<string>(KcbDonthuocChitiet.Columns.KieuBiendong);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.KieuBiendong, value);
			}
		}

		// Token: 0x17000858 RID: 2136
		// (get) Token: 0x060015D2 RID: 5586 RVA: 0x0005370C File Offset: 0x0005190C
		// (set) Token: 0x060015D3 RID: 5587 RVA: 0x00053729 File Offset: 0x00051929
		[Bindable(true)]
		[XmlAttribute("NguonThanhtoan")]
		public byte? NguonThanhtoan
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbDonthuocChitiet.Columns.NguonThanhtoan);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.NguonThanhtoan, value);
			}
		}

		// Token: 0x17000859 RID: 2137
		// (get) Token: 0x060015D4 RID: 5588 RVA: 0x00053740 File Offset: 0x00051940
		// (set) Token: 0x060015D5 RID: 5589 RVA: 0x0005375D File Offset: 0x0005195D
		[Bindable(true)]
		[XmlAttribute("IpMaytao")]
		public string IpMaytao
		{
			get
			{
				return base.GetColumnValue<string>(KcbDonthuocChitiet.Columns.IpMaytao);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.IpMaytao, value);
			}
		}

		// Token: 0x1700085A RID: 2138
		// (get) Token: 0x060015D6 RID: 5590 RVA: 0x00053770 File Offset: 0x00051970
		// (set) Token: 0x060015D7 RID: 5591 RVA: 0x0005378D File Offset: 0x0005198D
		[Bindable(true)]
		[XmlAttribute("IpMaysua")]
		public string IpMaysua
		{
			get
			{
				return base.GetColumnValue<string>(KcbDonthuocChitiet.Columns.IpMaysua);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.IpMaysua, value);
			}
		}

		// Token: 0x1700085B RID: 2139
		// (get) Token: 0x060015D8 RID: 5592 RVA: 0x000537A0 File Offset: 0x000519A0
		// (set) Token: 0x060015D9 RID: 5593 RVA: 0x000537BD File Offset: 0x000519BD
		[XmlAttribute("TenMaytao")]
		[Bindable(true)]
		public string TenMaytao
		{
			get
			{
				return base.GetColumnValue<string>(KcbDonthuocChitiet.Columns.TenMaytao);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.TenMaytao, value);
			}
		}

		// Token: 0x1700085C RID: 2140
		// (get) Token: 0x060015DA RID: 5594 RVA: 0x000537D0 File Offset: 0x000519D0
		// (set) Token: 0x060015DB RID: 5595 RVA: 0x000537ED File Offset: 0x000519ED
		[Bindable(true)]
		[XmlAttribute("TenMaysua")]
		public string TenMaysua
		{
			get
			{
				return base.GetColumnValue<string>(KcbDonthuocChitiet.Columns.TenMaysua);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.TenMaysua, value);
			}
		}

		// Token: 0x1700085D RID: 2141
		// (get) Token: 0x060015DC RID: 5596 RVA: 0x00053800 File Offset: 0x00051A00
		// (set) Token: 0x060015DD RID: 5597 RVA: 0x0005381D File Offset: 0x00051A1D
		[Bindable(true)]
		[XmlAttribute("DaDung")]
		public byte? DaDung
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbDonthuocChitiet.Columns.DaDung);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.DaDung, value);
			}
		}

		// Token: 0x1700085E RID: 2142
		// (get) Token: 0x060015DE RID: 5598 RVA: 0x00053834 File Offset: 0x00051A34
		// (set) Token: 0x060015DF RID: 5599 RVA: 0x00053851 File Offset: 0x00051A51
		[Bindable(true)]
		[XmlAttribute("LydoTiemchung")]
		public string LydoTiemchung
		{
			get
			{
				return base.GetColumnValue<string>(KcbDonthuocChitiet.Columns.LydoTiemchung);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.LydoTiemchung, value);
			}
		}

		// Token: 0x1700085F RID: 2143
		// (get) Token: 0x060015E0 RID: 5600 RVA: 0x00053864 File Offset: 0x00051A64
		// (set) Token: 0x060015E1 RID: 5601 RVA: 0x00053881 File Offset: 0x00051A81
		[Bindable(true)]
		[XmlAttribute("NguoiTiem")]
		public short? NguoiTiem
		{
			get
			{
				return base.GetColumnValue<short?>(KcbDonthuocChitiet.Columns.NguoiTiem);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.NguoiTiem, value);
			}
		}

		// Token: 0x17000860 RID: 2144
		// (get) Token: 0x060015E2 RID: 5602 RVA: 0x00053898 File Offset: 0x00051A98
		// (set) Token: 0x060015E3 RID: 5603 RVA: 0x000538B5 File Offset: 0x00051AB5
		[Bindable(true)]
		[XmlAttribute("VitriTiem")]
		public string VitriTiem
		{
			get
			{
				return base.GetColumnValue<string>(KcbDonthuocChitiet.Columns.VitriTiem);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.VitriTiem, value);
			}
		}

		// Token: 0x17000861 RID: 2145
		// (get) Token: 0x060015E4 RID: 5604 RVA: 0x000538C8 File Offset: 0x00051AC8
		// (set) Token: 0x060015E5 RID: 5605 RVA: 0x000538E5 File Offset: 0x00051AE5
		[XmlAttribute("MuiThu")]
		[Bindable(true)]
		public byte? MuiThu
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbDonthuocChitiet.Columns.MuiThu);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.MuiThu, value);
			}
		}

		// Token: 0x17000862 RID: 2146
		// (get) Token: 0x060015E6 RID: 5606 RVA: 0x000538FC File Offset: 0x00051AFC
		// (set) Token: 0x060015E7 RID: 5607 RVA: 0x00053919 File Offset: 0x00051B19
		[Bindable(true)]
		[XmlAttribute("NgayhenMuiketiep")]
		public DateTime? NgayhenMuiketiep
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbDonthuocChitiet.Columns.NgayhenMuiketiep);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.NgayhenMuiketiep, value);
			}
		}

		// Token: 0x17000863 RID: 2147
		// (get) Token: 0x060015E8 RID: 5608 RVA: 0x00053930 File Offset: 0x00051B30
		// (set) Token: 0x060015E9 RID: 5609 RVA: 0x0005394D File Offset: 0x00051B4D
		[XmlAttribute("PhanungSautiem")]
		[Bindable(true)]
		public string PhanungSautiem
		{
			get
			{
				return base.GetColumnValue<string>(KcbDonthuocChitiet.Columns.PhanungSautiem);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.PhanungSautiem, value);
			}
		}

		// Token: 0x17000864 RID: 2148
		// (get) Token: 0x060015EA RID: 5610 RVA: 0x00053960 File Offset: 0x00051B60
		// (set) Token: 0x060015EB RID: 5611 RVA: 0x0005397D File Offset: 0x00051B7D
		[Bindable(true)]
		[XmlAttribute("Xutri")]
		public string Xutri
		{
			get
			{
				return base.GetColumnValue<string>(KcbDonthuocChitiet.Columns.Xutri);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.Xutri, value);
			}
		}

		// Token: 0x17000865 RID: 2149
		// (get) Token: 0x060015EC RID: 5612 RVA: 0x00053990 File Offset: 0x00051B90
		// (set) Token: 0x060015ED RID: 5613 RVA: 0x000539AD File Offset: 0x00051BAD
		[Bindable(true)]
		[XmlAttribute("KetluanNguyennhan")]
		public string KetluanNguyennhan
		{
			get
			{
				return base.GetColumnValue<string>(KcbDonthuocChitiet.Columns.KetluanNguyennhan);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.KetluanNguyennhan, value);
			}
		}

		// Token: 0x17000866 RID: 2150
		// (get) Token: 0x060015EE RID: 5614 RVA: 0x000539C0 File Offset: 0x00051BC0
		// (set) Token: 0x060015EF RID: 5615 RVA: 0x000539DD File Offset: 0x00051BDD
		[Bindable(true)]
		[XmlAttribute("KetQua")]
		public string KetQua
		{
			get
			{
				return base.GetColumnValue<string>(KcbDonthuocChitiet.Columns.KetQua);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.KetQua, value);
			}
		}

		// Token: 0x17000867 RID: 2151
		// (get) Token: 0x060015F0 RID: 5616 RVA: 0x000539F0 File Offset: 0x00051BF0
		// (set) Token: 0x060015F1 RID: 5617 RVA: 0x00053A0D File Offset: 0x00051C0D
		[Bindable(true)]
		[XmlAttribute("NgaySudung")]
		public DateTime? NgaySudung
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbDonthuocChitiet.Columns.NgaySudung);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.NgaySudung, value);
			}
		}

		// Token: 0x17000868 RID: 2152
		// (get) Token: 0x060015F2 RID: 5618 RVA: 0x00053A24 File Offset: 0x00051C24
		// (set) Token: 0x060015F3 RID: 5619 RVA: 0x00053A41 File Offset: 0x00051C41
		[Bindable(true)]
		[XmlAttribute("SoDky")]
		public string SoDky
		{
			get
			{
				return base.GetColumnValue<string>(KcbDonthuocChitiet.Columns.SoDky);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.SoDky, value);
			}
		}

		// Token: 0x17000869 RID: 2153
		// (get) Token: 0x060015F4 RID: 5620 RVA: 0x00053A54 File Offset: 0x00051C54
		// (set) Token: 0x060015F5 RID: 5621 RVA: 0x00053A71 File Offset: 0x00051C71
		[Bindable(true)]
		[XmlAttribute("SoQdinhthau")]
		public string SoQdinhthau
		{
			get
			{
				return base.GetColumnValue<string>(KcbDonthuocChitiet.Columns.SoQdinhthau);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.SoQdinhthau, value);
			}
		}

		// Token: 0x060015F6 RID: 5622 RVA: 0x00053A84 File Offset: 0x00051C84
		public static void Insert(long varIdDonthuoc, long? varIdDonthuocChuyengoi, long? varIdBenhnhan, string varMaLuotkham, long? varIdKham, int? varIdKho, int varIdThuoc, DateTime varNgayHethan, int varSoLuong, int? varSluongSua, int? varSluongLinh, decimal varDonGia, long? varIdThuockho, DateTime? varNgayNhap, decimal? varGiaNhap, decimal? varGiaBan, decimal? varGiaBhyt, string varSoLo, decimal? varVat, string varMaNhacungcap, decimal? varPhuThu, decimal? varPhuthuDungtuyen, decimal? varPhuthuTraituyen, string varMotaThem, int? varSoluongHuy, byte? varTrangthaiHuy, string varNguoiHuy, DateTime? varNgayHuy, byte? varTuTuc, byte? varTrangThai, byte? varTrangthaiTonghop, DateTime? varNgayXacnhan, byte? varTrangthaiBhyt, short? varSttIn, string varMadoituongGia, decimal? varPtramBhytGoc, decimal? varPtramBhyt, decimal? varBhytChitra, decimal? varBnhanChitra, string varMaDoituongKcb, int? varIdThanhtoan, byte? varTrangthaiThanhtoan, DateTime? varNgayThanhtoan, string varCachDung, string varChidanThem, string varDonviTinh, string varSolanDung, string varSoluongDung, byte? varTrangthaiChuyen, DateTime? varNgayTao, string varNguoiTao, DateTime? varNgaySua, string varNguoiSua, decimal? varTileChietkhau, decimal? varTienChietkhau, string varKieuChietkhau, int? varIdGoi, byte? varTrongGoi, string varKieuBiendong, byte? varNguonThanhtoan, string varIpMaytao, string varIpMaysua, string varTenMaytao, string varTenMaysua, byte? varDaDung, string varLydoTiemchung, short? varNguoiTiem, string varVitriTiem, byte? varMuiThu, DateTime? varNgayhenMuiketiep, string varPhanungSautiem, string varXutri, string varKetluanNguyennhan, string varKetQua, DateTime? varNgaySudung, string varSoDky, string varSoQdinhthau)
		{
			KcbDonthuocChitiet kcbDonthuocChitiet = new KcbDonthuocChitiet();
			kcbDonthuocChitiet.IdDonthuoc = varIdDonthuoc;
			kcbDonthuocChitiet.IdDonthuocChuyengoi = varIdDonthuocChuyengoi;
			kcbDonthuocChitiet.IdBenhnhan = varIdBenhnhan;
			kcbDonthuocChitiet.MaLuotkham = varMaLuotkham;
			kcbDonthuocChitiet.IdKham = varIdKham;
			kcbDonthuocChitiet.IdKho = varIdKho;
			kcbDonthuocChitiet.IdThuoc = varIdThuoc;
			kcbDonthuocChitiet.NgayHethan = varNgayHethan;
			kcbDonthuocChitiet.SoLuong = varSoLuong;
			kcbDonthuocChitiet.SluongSua = varSluongSua;
			kcbDonthuocChitiet.SluongLinh = varSluongLinh;
			kcbDonthuocChitiet.DonGia = varDonGia;
			kcbDonthuocChitiet.IdThuockho = varIdThuockho;
			kcbDonthuocChitiet.NgayNhap = varNgayNhap;
			kcbDonthuocChitiet.GiaNhap = varGiaNhap;
			kcbDonthuocChitiet.GiaBan = varGiaBan;
			kcbDonthuocChitiet.GiaBhyt = varGiaBhyt;
			kcbDonthuocChitiet.SoLo = varSoLo;
			kcbDonthuocChitiet.Vat = varVat;
			kcbDonthuocChitiet.MaNhacungcap = varMaNhacungcap;
			kcbDonthuocChitiet.PhuThu = varPhuThu;
			kcbDonthuocChitiet.PhuthuDungtuyen = varPhuthuDungtuyen;
			kcbDonthuocChitiet.PhuthuTraituyen = varPhuthuTraituyen;
			kcbDonthuocChitiet.MotaThem = varMotaThem;
			kcbDonthuocChitiet.SoluongHuy = varSoluongHuy;
			kcbDonthuocChitiet.TrangthaiHuy = varTrangthaiHuy;
			kcbDonthuocChitiet.NguoiHuy = varNguoiHuy;
			kcbDonthuocChitiet.NgayHuy = varNgayHuy;
			kcbDonthuocChitiet.TuTuc = varTuTuc;
			kcbDonthuocChitiet.TrangThai = varTrangThai;
			kcbDonthuocChitiet.TrangthaiTonghop = varTrangthaiTonghop;
			kcbDonthuocChitiet.NgayXacnhan = varNgayXacnhan;
			kcbDonthuocChitiet.TrangthaiBhyt = varTrangthaiBhyt;
			kcbDonthuocChitiet.SttIn = varSttIn;
			kcbDonthuocChitiet.MadoituongGia = varMadoituongGia;
			kcbDonthuocChitiet.PtramBhytGoc = varPtramBhytGoc;
			kcbDonthuocChitiet.PtramBhyt = varPtramBhyt;
			kcbDonthuocChitiet.BhytChitra = varBhytChitra;
			kcbDonthuocChitiet.BnhanChitra = varBnhanChitra;
			kcbDonthuocChitiet.MaDoituongKcb = varMaDoituongKcb;
			kcbDonthuocChitiet.IdThanhtoan = varIdThanhtoan;
			kcbDonthuocChitiet.TrangthaiThanhtoan = varTrangthaiThanhtoan;
			kcbDonthuocChitiet.NgayThanhtoan = varNgayThanhtoan;
			kcbDonthuocChitiet.CachDung = varCachDung;
			kcbDonthuocChitiet.ChidanThem = varChidanThem;
			kcbDonthuocChitiet.DonviTinh = varDonviTinh;
			kcbDonthuocChitiet.SolanDung = varSolanDung;
			kcbDonthuocChitiet.SoluongDung = varSoluongDung;
			kcbDonthuocChitiet.TrangthaiChuyen = varTrangthaiChuyen;
			kcbDonthuocChitiet.NgayTao = varNgayTao;
			kcbDonthuocChitiet.NguoiTao = varNguoiTao;
			kcbDonthuocChitiet.NgaySua = varNgaySua;
			kcbDonthuocChitiet.NguoiSua = varNguoiSua;
			kcbDonthuocChitiet.TileChietkhau = varTileChietkhau;
			kcbDonthuocChitiet.TienChietkhau = varTienChietkhau;
			kcbDonthuocChitiet.KieuChietkhau = varKieuChietkhau;
			kcbDonthuocChitiet.IdGoi = varIdGoi;
			kcbDonthuocChitiet.TrongGoi = varTrongGoi;
			kcbDonthuocChitiet.KieuBiendong = varKieuBiendong;
			kcbDonthuocChitiet.NguonThanhtoan = varNguonThanhtoan;
			kcbDonthuocChitiet.IpMaytao = varIpMaytao;
			kcbDonthuocChitiet.IpMaysua = varIpMaysua;
			kcbDonthuocChitiet.TenMaytao = varTenMaytao;
			kcbDonthuocChitiet.TenMaysua = varTenMaysua;
			kcbDonthuocChitiet.DaDung = varDaDung;
			kcbDonthuocChitiet.LydoTiemchung = varLydoTiemchung;
			kcbDonthuocChitiet.NguoiTiem = varNguoiTiem;
			kcbDonthuocChitiet.VitriTiem = varVitriTiem;
			kcbDonthuocChitiet.MuiThu = varMuiThu;
			kcbDonthuocChitiet.NgayhenMuiketiep = varNgayhenMuiketiep;
			kcbDonthuocChitiet.PhanungSautiem = varPhanungSautiem;
			kcbDonthuocChitiet.Xutri = varXutri;
			kcbDonthuocChitiet.KetluanNguyennhan = varKetluanNguyennhan;
			kcbDonthuocChitiet.KetQua = varKetQua;
			kcbDonthuocChitiet.NgaySudung = varNgaySudung;
			kcbDonthuocChitiet.SoDky = varSoDky;
			kcbDonthuocChitiet.SoQdinhthau = varSoQdinhthau;
			if (HttpContext.Current != null)
			{
				kcbDonthuocChitiet.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbDonthuocChitiet.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x060015F7 RID: 5623 RVA: 0x00053D88 File Offset: 0x00051F88
		public static void Update(long varIdChitietdonthuoc, long varIdDonthuoc, long? varIdDonthuocChuyengoi, long? varIdBenhnhan, string varMaLuotkham, long? varIdKham, int? varIdKho, int varIdThuoc, DateTime varNgayHethan, int varSoLuong, int? varSluongSua, int? varSluongLinh, decimal varDonGia, long? varIdThuockho, DateTime? varNgayNhap, decimal? varGiaNhap, decimal? varGiaBan, decimal? varGiaBhyt, string varSoLo, decimal? varVat, string varMaNhacungcap, decimal? varPhuThu, decimal? varPhuthuDungtuyen, decimal? varPhuthuTraituyen, string varMotaThem, int? varSoluongHuy, byte? varTrangthaiHuy, string varNguoiHuy, DateTime? varNgayHuy, byte? varTuTuc, byte? varTrangThai, byte? varTrangthaiTonghop, DateTime? varNgayXacnhan, byte? varTrangthaiBhyt, short? varSttIn, string varMadoituongGia, decimal? varPtramBhytGoc, decimal? varPtramBhyt, decimal? varBhytChitra, decimal? varBnhanChitra, string varMaDoituongKcb, int? varIdThanhtoan, byte? varTrangthaiThanhtoan, DateTime? varNgayThanhtoan, string varCachDung, string varChidanThem, string varDonviTinh, string varSolanDung, string varSoluongDung, byte? varTrangthaiChuyen, DateTime? varNgayTao, string varNguoiTao, DateTime? varNgaySua, string varNguoiSua, decimal? varTileChietkhau, decimal? varTienChietkhau, string varKieuChietkhau, int? varIdGoi, byte? varTrongGoi, string varKieuBiendong, byte? varNguonThanhtoan, string varIpMaytao, string varIpMaysua, string varTenMaytao, string varTenMaysua, byte? varDaDung, string varLydoTiemchung, short? varNguoiTiem, string varVitriTiem, byte? varMuiThu, DateTime? varNgayhenMuiketiep, string varPhanungSautiem, string varXutri, string varKetluanNguyennhan, string varKetQua, DateTime? varNgaySudung, string varSoDky, string varSoQdinhthau)
		{
			KcbDonthuocChitiet kcbDonthuocChitiet = new KcbDonthuocChitiet();
			kcbDonthuocChitiet.IdChitietdonthuoc = varIdChitietdonthuoc;
			kcbDonthuocChitiet.IdDonthuoc = varIdDonthuoc;
			kcbDonthuocChitiet.IdDonthuocChuyengoi = varIdDonthuocChuyengoi;
			kcbDonthuocChitiet.IdBenhnhan = varIdBenhnhan;
			kcbDonthuocChitiet.MaLuotkham = varMaLuotkham;
			kcbDonthuocChitiet.IdKham = varIdKham;
			kcbDonthuocChitiet.IdKho = varIdKho;
			kcbDonthuocChitiet.IdThuoc = varIdThuoc;
			kcbDonthuocChitiet.NgayHethan = varNgayHethan;
			kcbDonthuocChitiet.SoLuong = varSoLuong;
			kcbDonthuocChitiet.SluongSua = varSluongSua;
			kcbDonthuocChitiet.SluongLinh = varSluongLinh;
			kcbDonthuocChitiet.DonGia = varDonGia;
			kcbDonthuocChitiet.IdThuockho = varIdThuockho;
			kcbDonthuocChitiet.NgayNhap = varNgayNhap;
			kcbDonthuocChitiet.GiaNhap = varGiaNhap;
			kcbDonthuocChitiet.GiaBan = varGiaBan;
			kcbDonthuocChitiet.GiaBhyt = varGiaBhyt;
			kcbDonthuocChitiet.SoLo = varSoLo;
			kcbDonthuocChitiet.Vat = varVat;
			kcbDonthuocChitiet.MaNhacungcap = varMaNhacungcap;
			kcbDonthuocChitiet.PhuThu = varPhuThu;
			kcbDonthuocChitiet.PhuthuDungtuyen = varPhuthuDungtuyen;
			kcbDonthuocChitiet.PhuthuTraituyen = varPhuthuTraituyen;
			kcbDonthuocChitiet.MotaThem = varMotaThem;
			kcbDonthuocChitiet.SoluongHuy = varSoluongHuy;
			kcbDonthuocChitiet.TrangthaiHuy = varTrangthaiHuy;
			kcbDonthuocChitiet.NguoiHuy = varNguoiHuy;
			kcbDonthuocChitiet.NgayHuy = varNgayHuy;
			kcbDonthuocChitiet.TuTuc = varTuTuc;
			kcbDonthuocChitiet.TrangThai = varTrangThai;
			kcbDonthuocChitiet.TrangthaiTonghop = varTrangthaiTonghop;
			kcbDonthuocChitiet.NgayXacnhan = varNgayXacnhan;
			kcbDonthuocChitiet.TrangthaiBhyt = varTrangthaiBhyt;
			kcbDonthuocChitiet.SttIn = varSttIn;
			kcbDonthuocChitiet.MadoituongGia = varMadoituongGia;
			kcbDonthuocChitiet.PtramBhytGoc = varPtramBhytGoc;
			kcbDonthuocChitiet.PtramBhyt = varPtramBhyt;
			kcbDonthuocChitiet.BhytChitra = varBhytChitra;
			kcbDonthuocChitiet.BnhanChitra = varBnhanChitra;
			kcbDonthuocChitiet.MaDoituongKcb = varMaDoituongKcb;
			kcbDonthuocChitiet.IdThanhtoan = varIdThanhtoan;
			kcbDonthuocChitiet.TrangthaiThanhtoan = varTrangthaiThanhtoan;
			kcbDonthuocChitiet.NgayThanhtoan = varNgayThanhtoan;
			kcbDonthuocChitiet.CachDung = varCachDung;
			kcbDonthuocChitiet.ChidanThem = varChidanThem;
			kcbDonthuocChitiet.DonviTinh = varDonviTinh;
			kcbDonthuocChitiet.SolanDung = varSolanDung;
			kcbDonthuocChitiet.SoluongDung = varSoluongDung;
			kcbDonthuocChitiet.TrangthaiChuyen = varTrangthaiChuyen;
			kcbDonthuocChitiet.NgayTao = varNgayTao;
			kcbDonthuocChitiet.NguoiTao = varNguoiTao;
			kcbDonthuocChitiet.NgaySua = varNgaySua;
			kcbDonthuocChitiet.NguoiSua = varNguoiSua;
			kcbDonthuocChitiet.TileChietkhau = varTileChietkhau;
			kcbDonthuocChitiet.TienChietkhau = varTienChietkhau;
			kcbDonthuocChitiet.KieuChietkhau = varKieuChietkhau;
			kcbDonthuocChitiet.IdGoi = varIdGoi;
			kcbDonthuocChitiet.TrongGoi = varTrongGoi;
			kcbDonthuocChitiet.KieuBiendong = varKieuBiendong;
			kcbDonthuocChitiet.NguonThanhtoan = varNguonThanhtoan;
			kcbDonthuocChitiet.IpMaytao = varIpMaytao;
			kcbDonthuocChitiet.IpMaysua = varIpMaysua;
			kcbDonthuocChitiet.TenMaytao = varTenMaytao;
			kcbDonthuocChitiet.TenMaysua = varTenMaysua;
			kcbDonthuocChitiet.DaDung = varDaDung;
			kcbDonthuocChitiet.LydoTiemchung = varLydoTiemchung;
			kcbDonthuocChitiet.NguoiTiem = varNguoiTiem;
			kcbDonthuocChitiet.VitriTiem = varVitriTiem;
			kcbDonthuocChitiet.MuiThu = varMuiThu;
			kcbDonthuocChitiet.NgayhenMuiketiep = varNgayhenMuiketiep;
			kcbDonthuocChitiet.PhanungSautiem = varPhanungSautiem;
			kcbDonthuocChitiet.Xutri = varXutri;
			kcbDonthuocChitiet.KetluanNguyennhan = varKetluanNguyennhan;
			kcbDonthuocChitiet.KetQua = varKetQua;
			kcbDonthuocChitiet.NgaySudung = varNgaySudung;
			kcbDonthuocChitiet.SoDky = varSoDky;
			kcbDonthuocChitiet.SoQdinhthau = varSoQdinhthau;
			kcbDonthuocChitiet.IsNew = false;
			if (HttpContext.Current != null)
			{
				kcbDonthuocChitiet.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbDonthuocChitiet.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x1700086A RID: 2154
		// (get) Token: 0x060015F8 RID: 5624 RVA: 0x000540A0 File Offset: 0x000522A0
		public static TableSchema.TableColumn IdChitietdonthuocColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[0];
			}
		}

		// Token: 0x1700086B RID: 2155
		// (get) Token: 0x060015F9 RID: 5625 RVA: 0x000540C4 File Offset: 0x000522C4
		public static TableSchema.TableColumn IdDonthuocColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[1];
			}
		}

		// Token: 0x1700086C RID: 2156
		// (get) Token: 0x060015FA RID: 5626 RVA: 0x000540E8 File Offset: 0x000522E8
		public static TableSchema.TableColumn IdDonthuocChuyengoiColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[2];
			}
		}

		// Token: 0x1700086D RID: 2157
		// (get) Token: 0x060015FB RID: 5627 RVA: 0x0005410C File Offset: 0x0005230C
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[3];
			}
		}

		// Token: 0x1700086E RID: 2158
		// (get) Token: 0x060015FC RID: 5628 RVA: 0x00054130 File Offset: 0x00052330
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[4];
			}
		}

		// Token: 0x1700086F RID: 2159
		// (get) Token: 0x060015FD RID: 5629 RVA: 0x00054154 File Offset: 0x00052354
		public static TableSchema.TableColumn IdKhamColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[5];
			}
		}

		// Token: 0x17000870 RID: 2160
		// (get) Token: 0x060015FE RID: 5630 RVA: 0x00054178 File Offset: 0x00052378
		public static TableSchema.TableColumn IdKhoColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[6];
			}
		}

		// Token: 0x17000871 RID: 2161
		// (get) Token: 0x060015FF RID: 5631 RVA: 0x0005419C File Offset: 0x0005239C
		public static TableSchema.TableColumn IdThuocColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[7];
			}
		}

		// Token: 0x17000872 RID: 2162
		// (get) Token: 0x06001600 RID: 5632 RVA: 0x000541C0 File Offset: 0x000523C0
		public static TableSchema.TableColumn NgayHethanColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[8];
			}
		}

		// Token: 0x17000873 RID: 2163
		// (get) Token: 0x06001601 RID: 5633 RVA: 0x000541E4 File Offset: 0x000523E4
		public static TableSchema.TableColumn SoLuongColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[9];
			}
		}

		// Token: 0x17000874 RID: 2164
		// (get) Token: 0x06001602 RID: 5634 RVA: 0x00054208 File Offset: 0x00052408
		public static TableSchema.TableColumn SluongSuaColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[10];
			}
		}

		// Token: 0x17000875 RID: 2165
		// (get) Token: 0x06001603 RID: 5635 RVA: 0x0005422C File Offset: 0x0005242C
		public static TableSchema.TableColumn SluongLinhColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[11];
			}
		}

		// Token: 0x17000876 RID: 2166
		// (get) Token: 0x06001604 RID: 5636 RVA: 0x00054250 File Offset: 0x00052450
		public static TableSchema.TableColumn DonGiaColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[12];
			}
		}

		// Token: 0x17000877 RID: 2167
		// (get) Token: 0x06001605 RID: 5637 RVA: 0x00054274 File Offset: 0x00052474
		public static TableSchema.TableColumn IdThuockhoColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[13];
			}
		}

		// Token: 0x17000878 RID: 2168
		// (get) Token: 0x06001606 RID: 5638 RVA: 0x00054298 File Offset: 0x00052498
		public static TableSchema.TableColumn NgayNhapColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[14];
			}
		}

		// Token: 0x17000879 RID: 2169
		// (get) Token: 0x06001607 RID: 5639 RVA: 0x000542BC File Offset: 0x000524BC
		public static TableSchema.TableColumn GiaNhapColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[15];
			}
		}

		// Token: 0x1700087A RID: 2170
		// (get) Token: 0x06001608 RID: 5640 RVA: 0x000542E0 File Offset: 0x000524E0
		public static TableSchema.TableColumn GiaBanColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[16];
			}
		}

		// Token: 0x1700087B RID: 2171
		// (get) Token: 0x06001609 RID: 5641 RVA: 0x00054304 File Offset: 0x00052504
		public static TableSchema.TableColumn GiaBhytColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[17];
			}
		}

		// Token: 0x1700087C RID: 2172
		// (get) Token: 0x0600160A RID: 5642 RVA: 0x00054328 File Offset: 0x00052528
		public static TableSchema.TableColumn SoLoColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[18];
			}
		}

		// Token: 0x1700087D RID: 2173
		// (get) Token: 0x0600160B RID: 5643 RVA: 0x0005434C File Offset: 0x0005254C
		public static TableSchema.TableColumn VatColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[19];
			}
		}

		// Token: 0x1700087E RID: 2174
		// (get) Token: 0x0600160C RID: 5644 RVA: 0x00054370 File Offset: 0x00052570
		public static TableSchema.TableColumn MaNhacungcapColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[20];
			}
		}

		// Token: 0x1700087F RID: 2175
		// (get) Token: 0x0600160D RID: 5645 RVA: 0x00054394 File Offset: 0x00052594
		public static TableSchema.TableColumn PhuThuColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[21];
			}
		}

		// Token: 0x17000880 RID: 2176
		// (get) Token: 0x0600160E RID: 5646 RVA: 0x000543B8 File Offset: 0x000525B8
		public static TableSchema.TableColumn PhuthuDungtuyenColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[22];
			}
		}

		// Token: 0x17000881 RID: 2177
		// (get) Token: 0x0600160F RID: 5647 RVA: 0x000543DC File Offset: 0x000525DC
		public static TableSchema.TableColumn PhuthuTraituyenColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[23];
			}
		}

		// Token: 0x17000882 RID: 2178
		// (get) Token: 0x06001610 RID: 5648 RVA: 0x00054400 File Offset: 0x00052600
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[24];
			}
		}

		// Token: 0x17000883 RID: 2179
		// (get) Token: 0x06001611 RID: 5649 RVA: 0x00054424 File Offset: 0x00052624
		public static TableSchema.TableColumn SoluongHuyColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[25];
			}
		}

		// Token: 0x17000884 RID: 2180
		// (get) Token: 0x06001612 RID: 5650 RVA: 0x00054448 File Offset: 0x00052648
		public static TableSchema.TableColumn TrangthaiHuyColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[26];
			}
		}

		// Token: 0x17000885 RID: 2181
		// (get) Token: 0x06001613 RID: 5651 RVA: 0x0005446C File Offset: 0x0005266C
		public static TableSchema.TableColumn NguoiHuyColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[27];
			}
		}

		// Token: 0x17000886 RID: 2182
		// (get) Token: 0x06001614 RID: 5652 RVA: 0x00054490 File Offset: 0x00052690
		public static TableSchema.TableColumn NgayHuyColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[28];
			}
		}

		// Token: 0x17000887 RID: 2183
		// (get) Token: 0x06001615 RID: 5653 RVA: 0x000544B4 File Offset: 0x000526B4
		public static TableSchema.TableColumn TuTucColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[29];
			}
		}

		// Token: 0x17000888 RID: 2184
		// (get) Token: 0x06001616 RID: 5654 RVA: 0x000544D8 File Offset: 0x000526D8
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[30];
			}
		}

		// Token: 0x17000889 RID: 2185
		// (get) Token: 0x06001617 RID: 5655 RVA: 0x000544FC File Offset: 0x000526FC
		public static TableSchema.TableColumn TrangthaiTonghopColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[31];
			}
		}

		// Token: 0x1700088A RID: 2186
		// (get) Token: 0x06001618 RID: 5656 RVA: 0x00054520 File Offset: 0x00052720
		public static TableSchema.TableColumn NgayXacnhanColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[32];
			}
		}

		// Token: 0x1700088B RID: 2187
		// (get) Token: 0x06001619 RID: 5657 RVA: 0x00054544 File Offset: 0x00052744
		public static TableSchema.TableColumn TrangthaiBhytColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[33];
			}
		}

		// Token: 0x1700088C RID: 2188
		// (get) Token: 0x0600161A RID: 5658 RVA: 0x00054568 File Offset: 0x00052768
		public static TableSchema.TableColumn SttInColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[34];
			}
		}

		// Token: 0x1700088D RID: 2189
		// (get) Token: 0x0600161B RID: 5659 RVA: 0x0005458C File Offset: 0x0005278C
		public static TableSchema.TableColumn MadoituongGiaColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[35];
			}
		}

		// Token: 0x1700088E RID: 2190
		// (get) Token: 0x0600161C RID: 5660 RVA: 0x000545B0 File Offset: 0x000527B0
		public static TableSchema.TableColumn PtramBhytGocColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[36];
			}
		}

		// Token: 0x1700088F RID: 2191
		// (get) Token: 0x0600161D RID: 5661 RVA: 0x000545D4 File Offset: 0x000527D4
		public static TableSchema.TableColumn PtramBhytColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[37];
			}
		}

		// Token: 0x17000890 RID: 2192
		// (get) Token: 0x0600161E RID: 5662 RVA: 0x000545F8 File Offset: 0x000527F8
		public static TableSchema.TableColumn BhytChitraColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[38];
			}
		}

		// Token: 0x17000891 RID: 2193
		// (get) Token: 0x0600161F RID: 5663 RVA: 0x0005461C File Offset: 0x0005281C
		public static TableSchema.TableColumn BnhanChitraColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[39];
			}
		}

		// Token: 0x17000892 RID: 2194
		// (get) Token: 0x06001620 RID: 5664 RVA: 0x00054640 File Offset: 0x00052840
		public static TableSchema.TableColumn MaDoituongKcbColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[40];
			}
		}

		// Token: 0x17000893 RID: 2195
		// (get) Token: 0x06001621 RID: 5665 RVA: 0x00054664 File Offset: 0x00052864
		public static TableSchema.TableColumn IdThanhtoanColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[41];
			}
		}

		// Token: 0x17000894 RID: 2196
		// (get) Token: 0x06001622 RID: 5666 RVA: 0x00054688 File Offset: 0x00052888
		public static TableSchema.TableColumn TrangthaiThanhtoanColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[42];
			}
		}

		// Token: 0x17000895 RID: 2197
		// (get) Token: 0x06001623 RID: 5667 RVA: 0x000546AC File Offset: 0x000528AC
		public static TableSchema.TableColumn NgayThanhtoanColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[43];
			}
		}

		// Token: 0x17000896 RID: 2198
		// (get) Token: 0x06001624 RID: 5668 RVA: 0x000546D0 File Offset: 0x000528D0
		public static TableSchema.TableColumn CachDungColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[44];
			}
		}

		// Token: 0x17000897 RID: 2199
		// (get) Token: 0x06001625 RID: 5669 RVA: 0x000546F4 File Offset: 0x000528F4
		public static TableSchema.TableColumn ChidanThemColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[45];
			}
		}

		// Token: 0x17000898 RID: 2200
		// (get) Token: 0x06001626 RID: 5670 RVA: 0x00054718 File Offset: 0x00052918
		public static TableSchema.TableColumn DonviTinhColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[46];
			}
		}

		// Token: 0x17000899 RID: 2201
		// (get) Token: 0x06001627 RID: 5671 RVA: 0x0005473C File Offset: 0x0005293C
		public static TableSchema.TableColumn SolanDungColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[47];
			}
		}

		// Token: 0x1700089A RID: 2202
		// (get) Token: 0x06001628 RID: 5672 RVA: 0x00054760 File Offset: 0x00052960
		public static TableSchema.TableColumn SoluongDungColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[48];
			}
		}

		// Token: 0x1700089B RID: 2203
		// (get) Token: 0x06001629 RID: 5673 RVA: 0x00054784 File Offset: 0x00052984
		public static TableSchema.TableColumn TrangthaiChuyenColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[49];
			}
		}

		// Token: 0x1700089C RID: 2204
		// (get) Token: 0x0600162A RID: 5674 RVA: 0x000547A8 File Offset: 0x000529A8
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[50];
			}
		}

		// Token: 0x1700089D RID: 2205
		// (get) Token: 0x0600162B RID: 5675 RVA: 0x000547CC File Offset: 0x000529CC
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[51];
			}
		}

		// Token: 0x1700089E RID: 2206
		// (get) Token: 0x0600162C RID: 5676 RVA: 0x000547F0 File Offset: 0x000529F0
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[52];
			}
		}

		// Token: 0x1700089F RID: 2207
		// (get) Token: 0x0600162D RID: 5677 RVA: 0x00054814 File Offset: 0x00052A14
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[53];
			}
		}

		// Token: 0x170008A0 RID: 2208
		// (get) Token: 0x0600162E RID: 5678 RVA: 0x00054838 File Offset: 0x00052A38
		public static TableSchema.TableColumn TileChietkhauColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[54];
			}
		}

		// Token: 0x170008A1 RID: 2209
		// (get) Token: 0x0600162F RID: 5679 RVA: 0x0005485C File Offset: 0x00052A5C
		public static TableSchema.TableColumn TienChietkhauColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[55];
			}
		}

		// Token: 0x170008A2 RID: 2210
		// (get) Token: 0x06001630 RID: 5680 RVA: 0x00054880 File Offset: 0x00052A80
		public static TableSchema.TableColumn KieuChietkhauColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[56];
			}
		}

		// Token: 0x170008A3 RID: 2211
		// (get) Token: 0x06001631 RID: 5681 RVA: 0x000548A4 File Offset: 0x00052AA4
		public static TableSchema.TableColumn IdGoiColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[57];
			}
		}

		// Token: 0x170008A4 RID: 2212
		// (get) Token: 0x06001632 RID: 5682 RVA: 0x000548C8 File Offset: 0x00052AC8
		public static TableSchema.TableColumn TrongGoiColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[58];
			}
		}

		// Token: 0x170008A5 RID: 2213
		// (get) Token: 0x06001633 RID: 5683 RVA: 0x000548EC File Offset: 0x00052AEC
		public static TableSchema.TableColumn KieuBiendongColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[59];
			}
		}

		// Token: 0x170008A6 RID: 2214
		// (get) Token: 0x06001634 RID: 5684 RVA: 0x00054910 File Offset: 0x00052B10
		public static TableSchema.TableColumn NguonThanhtoanColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[60];
			}
		}

		// Token: 0x170008A7 RID: 2215
		// (get) Token: 0x06001635 RID: 5685 RVA: 0x00054934 File Offset: 0x00052B34
		public static TableSchema.TableColumn IpMaytaoColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[61];
			}
		}

		// Token: 0x170008A8 RID: 2216
		// (get) Token: 0x06001636 RID: 5686 RVA: 0x00054958 File Offset: 0x00052B58
		public static TableSchema.TableColumn IpMaysuaColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[62];
			}
		}

		// Token: 0x170008A9 RID: 2217
		// (get) Token: 0x06001637 RID: 5687 RVA: 0x0005497C File Offset: 0x00052B7C
		public static TableSchema.TableColumn TenMaytaoColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[63];
			}
		}

		// Token: 0x170008AA RID: 2218
		// (get) Token: 0x06001638 RID: 5688 RVA: 0x000549A0 File Offset: 0x00052BA0
		public static TableSchema.TableColumn TenMaysuaColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[64];
			}
		}

		// Token: 0x170008AB RID: 2219
		// (get) Token: 0x06001639 RID: 5689 RVA: 0x000549C4 File Offset: 0x00052BC4
		public static TableSchema.TableColumn DaDungColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[65];
			}
		}

		// Token: 0x170008AC RID: 2220
		// (get) Token: 0x0600163A RID: 5690 RVA: 0x000549E8 File Offset: 0x00052BE8
		public static TableSchema.TableColumn LydoTiemchungColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[66];
			}
		}

		// Token: 0x170008AD RID: 2221
		// (get) Token: 0x0600163B RID: 5691 RVA: 0x00054A0C File Offset: 0x00052C0C
		public static TableSchema.TableColumn NguoiTiemColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[67];
			}
		}

		// Token: 0x170008AE RID: 2222
		// (get) Token: 0x0600163C RID: 5692 RVA: 0x00054A30 File Offset: 0x00052C30
		public static TableSchema.TableColumn VitriTiemColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[68];
			}
		}

		// Token: 0x170008AF RID: 2223
		// (get) Token: 0x0600163D RID: 5693 RVA: 0x00054A54 File Offset: 0x00052C54
		public static TableSchema.TableColumn MuiThuColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[69];
			}
		}

		// Token: 0x170008B0 RID: 2224
		// (get) Token: 0x0600163E RID: 5694 RVA: 0x00054A78 File Offset: 0x00052C78
		public static TableSchema.TableColumn NgayhenMuiketiepColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[70];
			}
		}

		// Token: 0x170008B1 RID: 2225
		// (get) Token: 0x0600163F RID: 5695 RVA: 0x00054A9C File Offset: 0x00052C9C
		public static TableSchema.TableColumn PhanungSautiemColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[71];
			}
		}

		// Token: 0x170008B2 RID: 2226
		// (get) Token: 0x06001640 RID: 5696 RVA: 0x00054AC0 File Offset: 0x00052CC0
		public static TableSchema.TableColumn XutriColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[72];
			}
		}

		// Token: 0x170008B3 RID: 2227
		// (get) Token: 0x06001641 RID: 5697 RVA: 0x00054AE4 File Offset: 0x00052CE4
		public static TableSchema.TableColumn KetluanNguyennhanColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[73];
			}
		}

		// Token: 0x170008B4 RID: 2228
		// (get) Token: 0x06001642 RID: 5698 RVA: 0x00054B08 File Offset: 0x00052D08
		public static TableSchema.TableColumn KetQuaColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[74];
			}
		}

		// Token: 0x170008B5 RID: 2229
		// (get) Token: 0x06001643 RID: 5699 RVA: 0x00054B2C File Offset: 0x00052D2C
		public static TableSchema.TableColumn NgaySudungColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[75];
			}
		}

		// Token: 0x170008B6 RID: 2230
		// (get) Token: 0x06001644 RID: 5700 RVA: 0x00054B50 File Offset: 0x00052D50
		public static TableSchema.TableColumn SoDkyColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[76];
			}
		}

		// Token: 0x170008B7 RID: 2231
		// (get) Token: 0x06001645 RID: 5701 RVA: 0x00054B74 File Offset: 0x00052D74
		public static TableSchema.TableColumn SoQdinhthauColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[77];
			}
		}

		// Token: 0x06001646 RID: 5702 RVA: 0x00054B98 File Offset: 0x00052D98
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06001647 RID: 5703 RVA: 0x00054BB0 File Offset: 0x00052DB0
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06001648 RID: 5704 RVA: 0x00054BC8 File Offset: 0x00052DC8
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06001649 RID: 5705 RVA: 0x00054BD0 File Offset: 0x00052DD0
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600164A RID: 5706 RVA: 0x00054BD9 File Offset: 0x00052DD9
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600164B RID: 5707 RVA: 0x00054BE2 File Offset: 0x00052DE2
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600164C RID: 5708 RVA: 0x00054BEC File Offset: 0x00052DEC
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x0600164D RID: 5709 RVA: 0x00054C04 File Offset: 0x00052E04
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x0600164E RID: 5710 RVA: 0x00054C1C File Offset: 0x00052E1C
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x0600164F RID: 5711 RVA: 0x00054C34 File Offset: 0x00052E34
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06001650 RID: 5712 RVA: 0x00054C4C File Offset: 0x00052E4C
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06001651 RID: 5713 RVA: 0x00054C64 File Offset: 0x00052E64
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06001652 RID: 5714 RVA: 0x00054C7B File Offset: 0x00052E7B
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06001653 RID: 5715 RVA: 0x00054C83 File Offset: 0x00052E83
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06001654 RID: 5716 RVA: 0x00054C8B File Offset: 0x00052E8B
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06001655 RID: 5717 RVA: 0x00054C94 File Offset: 0x00052E94
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06001656 RID: 5718 RVA: 0x00054CAC File Offset: 0x00052EAC
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06001657 RID: 5719 RVA: 0x00054CC4 File Offset: 0x00052EC4
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06001658 RID: 5720 RVA: 0x00054CDC File Offset: 0x00052EDC
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06001659 RID: 5721 RVA: 0x00054CF3 File Offset: 0x00052EF3
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x0600165A RID: 5722 RVA: 0x00054D00 File Offset: 0x00052F00
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x0600165B RID: 5723 RVA: 0x00054D18 File Offset: 0x00052F18
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x0600165C RID: 5724 RVA: 0x00054D30 File Offset: 0x00052F30
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x0600165D RID: 5725 RVA: 0x00054D48 File Offset: 0x00052F48
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x0600165E RID: 5726 RVA: 0x00054D60 File Offset: 0x00052F60
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x0600165F RID: 5727 RVA: 0x00054D78 File Offset: 0x00052F78
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06001660 RID: 5728 RVA: 0x00054D84 File Offset: 0x00052F84
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06001661 RID: 5729 RVA: 0x00054D9B File Offset: 0x00052F9B
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06001662 RID: 5730 RVA: 0x00054DA4 File Offset: 0x00052FA4
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06001663 RID: 5731 RVA: 0x00054DB0 File Offset: 0x00052FB0
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06001664 RID: 5732 RVA: 0x00054DC7 File Offset: 0x00052FC7
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06001665 RID: 5733 RVA: 0x00054DCF File Offset: 0x00052FCF
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06001666 RID: 5734 RVA: 0x00054DD7 File Offset: 0x00052FD7
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06001667 RID: 5735 RVA: 0x00054DE0 File Offset: 0x00052FE0
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06001668 RID: 5736 RVA: 0x00054DF7 File Offset: 0x00052FF7
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06001669 RID: 5737 RVA: 0x00054E00 File Offset: 0x00053000
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x0600166A RID: 5738 RVA: 0x00054E17 File Offset: 0x00053017
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x0600166B RID: 5739 RVA: 0x00054E20 File Offset: 0x00053020
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x0600166C RID: 5740 RVA: 0x00054E38 File Offset: 0x00053038
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x0600166D RID: 5741 RVA: 0x00054E50 File Offset: 0x00053050
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020000AB RID: 171
		public struct Columns
		{
			// Token: 0x04000495 RID: 1173
			public static string IdChitietdonthuoc = "id_chitietdonthuoc";

			// Token: 0x04000496 RID: 1174
			public static string IdDonthuoc = "id_donthuoc";

			// Token: 0x04000497 RID: 1175
			public static string IdDonthuocChuyengoi = "id_donthuoc_chuyengoi";

			// Token: 0x04000498 RID: 1176
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x04000499 RID: 1177
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x0400049A RID: 1178
			public static string IdKham = "id_kham";

			// Token: 0x0400049B RID: 1179
			public static string IdKho = "id_kho";

			// Token: 0x0400049C RID: 1180
			public static string IdThuoc = "id_thuoc";

			// Token: 0x0400049D RID: 1181
			public static string NgayHethan = "ngay_hethan";

			// Token: 0x0400049E RID: 1182
			public static string SoLuong = "so_luong";

			// Token: 0x0400049F RID: 1183
			public static string SluongSua = "sluong_sua";

			// Token: 0x040004A0 RID: 1184
			public static string SluongLinh = "sluong_linh";

			// Token: 0x040004A1 RID: 1185
			public static string DonGia = "don_gia";

			// Token: 0x040004A2 RID: 1186
			public static string IdThuockho = "id_thuockho";

			// Token: 0x040004A3 RID: 1187
			public static string NgayNhap = "ngay_nhap";

			// Token: 0x040004A4 RID: 1188
			public static string GiaNhap = "gia_nhap";

			// Token: 0x040004A5 RID: 1189
			public static string GiaBan = "gia_ban";

			// Token: 0x040004A6 RID: 1190
			public static string GiaBhyt = "gia_bhyt";

			// Token: 0x040004A7 RID: 1191
			public static string SoLo = "so_lo";

			// Token: 0x040004A8 RID: 1192
			public static string Vat = "vat";

			// Token: 0x040004A9 RID: 1193
			public static string MaNhacungcap = "ma_nhacungcap";

			// Token: 0x040004AA RID: 1194
			public static string PhuThu = "phu_thu";

			// Token: 0x040004AB RID: 1195
			public static string PhuthuDungtuyen = "phuthu_dungtuyen";

			// Token: 0x040004AC RID: 1196
			public static string PhuthuTraituyen = "phuthu_traituyen";

			// Token: 0x040004AD RID: 1197
			public static string MotaThem = "mota_them";

			// Token: 0x040004AE RID: 1198
			public static string SoluongHuy = "soluong_huy";

			// Token: 0x040004AF RID: 1199
			public static string TrangthaiHuy = "trangthai_huy";

			// Token: 0x040004B0 RID: 1200
			public static string NguoiHuy = "nguoi_huy";

			// Token: 0x040004B1 RID: 1201
			public static string NgayHuy = "ngay_huy";

			// Token: 0x040004B2 RID: 1202
			public static string TuTuc = "tu_tuc";

			// Token: 0x040004B3 RID: 1203
			public static string TrangThai = "trang_thai";

			// Token: 0x040004B4 RID: 1204
			public static string TrangthaiTonghop = "trangthai_tonghop";

			// Token: 0x040004B5 RID: 1205
			public static string NgayXacnhan = "ngay_xacnhan";

			// Token: 0x040004B6 RID: 1206
			public static string TrangthaiBhyt = "trangthai_bhyt";

			// Token: 0x040004B7 RID: 1207
			public static string SttIn = "stt_in";

			// Token: 0x040004B8 RID: 1208
			public static string MadoituongGia = "madoituong_gia";

			// Token: 0x040004B9 RID: 1209
			public static string PtramBhytGoc = "ptram_bhyt_goc";

			// Token: 0x040004BA RID: 1210
			public static string PtramBhyt = "ptram_bhyt";

			// Token: 0x040004BB RID: 1211
			public static string BhytChitra = "bhyt_chitra";

			// Token: 0x040004BC RID: 1212
			public static string BnhanChitra = "bnhan_chitra";

			// Token: 0x040004BD RID: 1213
			public static string MaDoituongKcb = "ma_doituong_kcb";

			// Token: 0x040004BE RID: 1214
			public static string IdThanhtoan = "id_thanhtoan";

			// Token: 0x040004BF RID: 1215
			public static string TrangthaiThanhtoan = "trangthai_thanhtoan";

			// Token: 0x040004C0 RID: 1216
			public static string NgayThanhtoan = "ngay_thanhtoan";

			// Token: 0x040004C1 RID: 1217
			public static string CachDung = "cach_dung";

			// Token: 0x040004C2 RID: 1218
			public static string ChidanThem = "chidan_them";

			// Token: 0x040004C3 RID: 1219
			public static string DonviTinh = "donvi_tinh";

			// Token: 0x040004C4 RID: 1220
			public static string SolanDung = "solan_dung";

			// Token: 0x040004C5 RID: 1221
			public static string SoluongDung = "soluong_dung";

			// Token: 0x040004C6 RID: 1222
			public static string TrangthaiChuyen = "trangthai_chuyen";

			// Token: 0x040004C7 RID: 1223
			public static string NgayTao = "ngay_tao";

			// Token: 0x040004C8 RID: 1224
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x040004C9 RID: 1225
			public static string NgaySua = "ngay_sua";

			// Token: 0x040004CA RID: 1226
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x040004CB RID: 1227
			public static string TileChietkhau = "tile_chietkhau";

			// Token: 0x040004CC RID: 1228
			public static string TienChietkhau = "tien_chietkhau";

			// Token: 0x040004CD RID: 1229
			public static string KieuChietkhau = "kieu_chietkhau";

			// Token: 0x040004CE RID: 1230
			public static string IdGoi = "id_goi";

			// Token: 0x040004CF RID: 1231
			public static string TrongGoi = "trong_goi";

			// Token: 0x040004D0 RID: 1232
			public static string KieuBiendong = "kieu_biendong";

			// Token: 0x040004D1 RID: 1233
			public static string NguonThanhtoan = "nguon_thanhtoan";

			// Token: 0x040004D2 RID: 1234
			public static string IpMaytao = "ip_maytao";

			// Token: 0x040004D3 RID: 1235
			public static string IpMaysua = "ip_maysua";

			// Token: 0x040004D4 RID: 1236
			public static string TenMaytao = "ten_maytao";

			// Token: 0x040004D5 RID: 1237
			public static string TenMaysua = "ten_maysua";

			// Token: 0x040004D6 RID: 1238
			public static string DaDung = "da_dung";

			// Token: 0x040004D7 RID: 1239
			public static string LydoTiemchung = "lydo_tiemchung";

			// Token: 0x040004D8 RID: 1240
			public static string NguoiTiem = "nguoi_tiem";

			// Token: 0x040004D9 RID: 1241
			public static string VitriTiem = "vitri_tiem";

			// Token: 0x040004DA RID: 1242
			public static string MuiThu = "mui_thu";

			// Token: 0x040004DB RID: 1243
			public static string NgayhenMuiketiep = "ngayhen_muiketiep";

			// Token: 0x040004DC RID: 1244
			public static string PhanungSautiem = "phanung_sautiem";

			// Token: 0x040004DD RID: 1245
			public static string Xutri = "xutri";

			// Token: 0x040004DE RID: 1246
			public static string KetluanNguyennhan = "ketluan_nguyennhan";

			// Token: 0x040004DF RID: 1247
			public static string KetQua = "ket_qua";

			// Token: 0x040004E0 RID: 1248
			public static string NgaySudung = "ngay_sudung";

			// Token: 0x040004E1 RID: 1249
			public static string SoDky = "so_dky";

			// Token: 0x040004E2 RID: 1250
			public static string SoQdinhthau = "so_qdinhthau";
		}
	}
}
