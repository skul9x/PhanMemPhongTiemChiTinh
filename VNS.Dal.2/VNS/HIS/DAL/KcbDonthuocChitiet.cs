using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000D6 RID: 214
	[Serializable]
	public class KcbDonthuocChitiet : ActiveRecord<KcbDonthuocChitiet>, IActiveRecord, IRecordBase
	{
		// Token: 0x06001C9E RID: 7326 RVA: 0x0006D3F4 File Offset: 0x0006B5F4
		public KcbDonthuocChitiet()
		{
			KcbDonthuocChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06001C9F RID: 7327 RVA: 0x0006D413 File Offset: 0x0006B613
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06001CA0 RID: 7328 RVA: 0x0006D420 File Offset: 0x0006B620
		public KcbDonthuocChitiet(bool useDatabaseDefaults)
		{
			KcbDonthuocChitiet.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06001CA1 RID: 7329 RVA: 0x0006D452 File Offset: 0x0006B652
		public KcbDonthuocChitiet(object keyID)
		{
			KcbDonthuocChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06001CA2 RID: 7330 RVA: 0x0006D472 File Offset: 0x0006B672
		public KcbDonthuocChitiet(string columnName, object columnValue)
		{
			KcbDonthuocChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06001CA3 RID: 7331 RVA: 0x0006D493 File Offset: 0x0006B693
		protected static void SetSQLProps()
		{
			KcbDonthuocChitiet.GetTableSchema();
		}

		// Token: 0x06001CA4 RID: 7332 RVA: 0x0006D49C File Offset: 0x0006B69C
		public static Query CreateQuery()
		{
			return new Query(KcbDonthuocChitiet.Schema);
		}

		// Token: 0x17000B51 RID: 2897
		// (get) Token: 0x06001CA5 RID: 7333 RVA: 0x0006D4B8 File Offset: 0x0006B6B8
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

		// Token: 0x06001CA6 RID: 7334 RVA: 0x0006D4E4 File Offset: 0x0006B6E4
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
				tableColumn11.ColumnName = "sluong_mua";
				tableColumn11.DataType = DbType.Decimal;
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
				tableColumn12.ColumnName = "sluong_linh";
				tableColumn12.DataType = DbType.Decimal;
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
				TableSchema.TableColumn tableColumn79 = new TableSchema.TableColumn(table);
				tableColumn79.ColumnName = "sluong_tralai";
				tableColumn79.DataType = DbType.Decimal;
				tableColumn79.MaxLength = 0;
				tableColumn79.AutoIncrement = false;
				tableColumn79.IsNullable = true;
				tableColumn79.IsPrimaryKey = false;
				tableColumn79.IsForeignKey = false;
				tableColumn79.IsReadOnly = false;
				tableColumn79.DefaultSetting = "((0))";
				tableColumn79.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn79);
				RecordBase<KcbDonthuocChitiet>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("kcb_donthuoc_chitiet", table);
			}
		}

		// Token: 0x17000B52 RID: 2898
		// (get) Token: 0x06001CA7 RID: 7335 RVA: 0x0006FBC0 File Offset: 0x0006DDC0
		// (set) Token: 0x06001CA8 RID: 7336 RVA: 0x0006FBDD File Offset: 0x0006DDDD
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

		// Token: 0x17000B53 RID: 2899
		// (get) Token: 0x06001CA9 RID: 7337 RVA: 0x0006FBF4 File Offset: 0x0006DDF4
		// (set) Token: 0x06001CAA RID: 7338 RVA: 0x0006FC11 File Offset: 0x0006DE11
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

		// Token: 0x17000B54 RID: 2900
		// (get) Token: 0x06001CAB RID: 7339 RVA: 0x0006FC28 File Offset: 0x0006DE28
		// (set) Token: 0x06001CAC RID: 7340 RVA: 0x0006FC45 File Offset: 0x0006DE45
		[Bindable(true)]
		[XmlAttribute("IdDonthuocChuyengoi")]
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

		// Token: 0x17000B55 RID: 2901
		// (get) Token: 0x06001CAD RID: 7341 RVA: 0x0006FC5C File Offset: 0x0006DE5C
		// (set) Token: 0x06001CAE RID: 7342 RVA: 0x0006FC79 File Offset: 0x0006DE79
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

		// Token: 0x17000B56 RID: 2902
		// (get) Token: 0x06001CAF RID: 7343 RVA: 0x0006FC90 File Offset: 0x0006DE90
		// (set) Token: 0x06001CB0 RID: 7344 RVA: 0x0006FCAD File Offset: 0x0006DEAD
		[XmlAttribute("MaLuotkham")]
		[Bindable(true)]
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

		// Token: 0x17000B57 RID: 2903
		// (get) Token: 0x06001CB1 RID: 7345 RVA: 0x0006FCC0 File Offset: 0x0006DEC0
		// (set) Token: 0x06001CB2 RID: 7346 RVA: 0x0006FCDD File Offset: 0x0006DEDD
		[XmlAttribute("IdKham")]
		[Bindable(true)]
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

		// Token: 0x17000B58 RID: 2904
		// (get) Token: 0x06001CB3 RID: 7347 RVA: 0x0006FCF4 File Offset: 0x0006DEF4
		// (set) Token: 0x06001CB4 RID: 7348 RVA: 0x0006FD11 File Offset: 0x0006DF11
		[Bindable(true)]
		[XmlAttribute("IdKho")]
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

		// Token: 0x17000B59 RID: 2905
		// (get) Token: 0x06001CB5 RID: 7349 RVA: 0x0006FD28 File Offset: 0x0006DF28
		// (set) Token: 0x06001CB6 RID: 7350 RVA: 0x0006FD45 File Offset: 0x0006DF45
		[XmlAttribute("IdThuoc")]
		[Bindable(true)]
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

		// Token: 0x17000B5A RID: 2906
		// (get) Token: 0x06001CB7 RID: 7351 RVA: 0x0006FD5C File Offset: 0x0006DF5C
		// (set) Token: 0x06001CB8 RID: 7352 RVA: 0x0006FD79 File Offset: 0x0006DF79
		[Bindable(true)]
		[XmlAttribute("NgayHethan")]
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

		// Token: 0x17000B5B RID: 2907
		// (get) Token: 0x06001CB9 RID: 7353 RVA: 0x0006FD90 File Offset: 0x0006DF90
		// (set) Token: 0x06001CBA RID: 7354 RVA: 0x0006FDAD File Offset: 0x0006DFAD
		[Bindable(true)]
		[XmlAttribute("SoLuong")]
		public decimal SoLuong
		{
			get
			{
				return base.GetColumnValue<decimal>(KcbDonthuocChitiet.Columns.SoLuong);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.SoLuong, value);
			}
		}

		// Token: 0x17000B5C RID: 2908
		// (get) Token: 0x06001CBB RID: 7355 RVA: 0x0006FDC4 File Offset: 0x0006DFC4
		// (set) Token: 0x06001CBC RID: 7356 RVA: 0x0006FDE1 File Offset: 0x0006DFE1
		[Bindable(true)]
		[XmlAttribute("SluongMua")]
		public decimal? SluongMua
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbDonthuocChitiet.Columns.SluongMua);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.SluongMua, value);
			}
		}

		// Token: 0x17000B5D RID: 2909
		// (get) Token: 0x06001CBD RID: 7357 RVA: 0x0006FDF8 File Offset: 0x0006DFF8
		// (set) Token: 0x06001CBE RID: 7358 RVA: 0x0006FE15 File Offset: 0x0006E015
		[Bindable(true)]
		[XmlAttribute("SluongLinh")]
		public decimal? SluongLinh
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbDonthuocChitiet.Columns.SluongLinh);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.SluongLinh, value);
			}
		}

		// Token: 0x17000B5E RID: 2910
		// (get) Token: 0x06001CBF RID: 7359 RVA: 0x0006FE2C File Offset: 0x0006E02C
		// (set) Token: 0x06001CC0 RID: 7360 RVA: 0x0006FE49 File Offset: 0x0006E049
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

		// Token: 0x17000B5F RID: 2911
		// (get) Token: 0x06001CC1 RID: 7361 RVA: 0x0006FE60 File Offset: 0x0006E060
		// (set) Token: 0x06001CC2 RID: 7362 RVA: 0x0006FE7D File Offset: 0x0006E07D
		[Bindable(true)]
		[XmlAttribute("IdThuockho")]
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

		// Token: 0x17000B60 RID: 2912
		// (get) Token: 0x06001CC3 RID: 7363 RVA: 0x0006FE94 File Offset: 0x0006E094
		// (set) Token: 0x06001CC4 RID: 7364 RVA: 0x0006FEB1 File Offset: 0x0006E0B1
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

		// Token: 0x17000B61 RID: 2913
		// (get) Token: 0x06001CC5 RID: 7365 RVA: 0x0006FEC8 File Offset: 0x0006E0C8
		// (set) Token: 0x06001CC6 RID: 7366 RVA: 0x0006FEE5 File Offset: 0x0006E0E5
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

		// Token: 0x17000B62 RID: 2914
		// (get) Token: 0x06001CC7 RID: 7367 RVA: 0x0006FEFC File Offset: 0x0006E0FC
		// (set) Token: 0x06001CC8 RID: 7368 RVA: 0x0006FF19 File Offset: 0x0006E119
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

		// Token: 0x17000B63 RID: 2915
		// (get) Token: 0x06001CC9 RID: 7369 RVA: 0x0006FF30 File Offset: 0x0006E130
		// (set) Token: 0x06001CCA RID: 7370 RVA: 0x0006FF4D File Offset: 0x0006E14D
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

		// Token: 0x17000B64 RID: 2916
		// (get) Token: 0x06001CCB RID: 7371 RVA: 0x0006FF64 File Offset: 0x0006E164
		// (set) Token: 0x06001CCC RID: 7372 RVA: 0x0006FF81 File Offset: 0x0006E181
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

		// Token: 0x17000B65 RID: 2917
		// (get) Token: 0x06001CCD RID: 7373 RVA: 0x0006FF94 File Offset: 0x0006E194
		// (set) Token: 0x06001CCE RID: 7374 RVA: 0x0006FFB1 File Offset: 0x0006E1B1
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

		// Token: 0x17000B66 RID: 2918
		// (get) Token: 0x06001CCF RID: 7375 RVA: 0x0006FFC8 File Offset: 0x0006E1C8
		// (set) Token: 0x06001CD0 RID: 7376 RVA: 0x0006FFE5 File Offset: 0x0006E1E5
		[XmlAttribute("MaNhacungcap")]
		[Bindable(true)]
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

		// Token: 0x17000B67 RID: 2919
		// (get) Token: 0x06001CD1 RID: 7377 RVA: 0x0006FFF8 File Offset: 0x0006E1F8
		// (set) Token: 0x06001CD2 RID: 7378 RVA: 0x00070015 File Offset: 0x0006E215
		[XmlAttribute("PhuThu")]
		[Bindable(true)]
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

		// Token: 0x17000B68 RID: 2920
		// (get) Token: 0x06001CD3 RID: 7379 RVA: 0x0007002C File Offset: 0x0006E22C
		// (set) Token: 0x06001CD4 RID: 7380 RVA: 0x00070049 File Offset: 0x0006E249
		[Bindable(true)]
		[XmlAttribute("PhuthuDungtuyen")]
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

		// Token: 0x17000B69 RID: 2921
		// (get) Token: 0x06001CD5 RID: 7381 RVA: 0x00070060 File Offset: 0x0006E260
		// (set) Token: 0x06001CD6 RID: 7382 RVA: 0x0007007D File Offset: 0x0006E27D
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

		// Token: 0x17000B6A RID: 2922
		// (get) Token: 0x06001CD7 RID: 7383 RVA: 0x00070094 File Offset: 0x0006E294
		// (set) Token: 0x06001CD8 RID: 7384 RVA: 0x000700B1 File Offset: 0x0006E2B1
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

		// Token: 0x17000B6B RID: 2923
		// (get) Token: 0x06001CD9 RID: 7385 RVA: 0x000700C4 File Offset: 0x0006E2C4
		// (set) Token: 0x06001CDA RID: 7386 RVA: 0x000700E1 File Offset: 0x0006E2E1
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

		// Token: 0x17000B6C RID: 2924
		// (get) Token: 0x06001CDB RID: 7387 RVA: 0x000700F8 File Offset: 0x0006E2F8
		// (set) Token: 0x06001CDC RID: 7388 RVA: 0x00070115 File Offset: 0x0006E315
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

		// Token: 0x17000B6D RID: 2925
		// (get) Token: 0x06001CDD RID: 7389 RVA: 0x0007012C File Offset: 0x0006E32C
		// (set) Token: 0x06001CDE RID: 7390 RVA: 0x00070149 File Offset: 0x0006E349
		[XmlAttribute("NguoiHuy")]
		[Bindable(true)]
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

		// Token: 0x17000B6E RID: 2926
		// (get) Token: 0x06001CDF RID: 7391 RVA: 0x0007015C File Offset: 0x0006E35C
		// (set) Token: 0x06001CE0 RID: 7392 RVA: 0x00070179 File Offset: 0x0006E379
		[Bindable(true)]
		[XmlAttribute("NgayHuy")]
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

		// Token: 0x17000B6F RID: 2927
		// (get) Token: 0x06001CE1 RID: 7393 RVA: 0x00070190 File Offset: 0x0006E390
		// (set) Token: 0x06001CE2 RID: 7394 RVA: 0x000701AD File Offset: 0x0006E3AD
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

		// Token: 0x17000B70 RID: 2928
		// (get) Token: 0x06001CE3 RID: 7395 RVA: 0x000701C4 File Offset: 0x0006E3C4
		// (set) Token: 0x06001CE4 RID: 7396 RVA: 0x000701E1 File Offset: 0x0006E3E1
		[XmlAttribute("TrangThai")]
		[Bindable(true)]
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

		// Token: 0x17000B71 RID: 2929
		// (get) Token: 0x06001CE5 RID: 7397 RVA: 0x000701F8 File Offset: 0x0006E3F8
		// (set) Token: 0x06001CE6 RID: 7398 RVA: 0x00070215 File Offset: 0x0006E415
		[XmlAttribute("TrangthaiTonghop")]
		[Bindable(true)]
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

		// Token: 0x17000B72 RID: 2930
		// (get) Token: 0x06001CE7 RID: 7399 RVA: 0x0007022C File Offset: 0x0006E42C
		// (set) Token: 0x06001CE8 RID: 7400 RVA: 0x00070249 File Offset: 0x0006E449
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

		// Token: 0x17000B73 RID: 2931
		// (get) Token: 0x06001CE9 RID: 7401 RVA: 0x00070260 File Offset: 0x0006E460
		// (set) Token: 0x06001CEA RID: 7402 RVA: 0x0007027D File Offset: 0x0006E47D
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

		// Token: 0x17000B74 RID: 2932
		// (get) Token: 0x06001CEB RID: 7403 RVA: 0x00070294 File Offset: 0x0006E494
		// (set) Token: 0x06001CEC RID: 7404 RVA: 0x000702B1 File Offset: 0x0006E4B1
		[Bindable(true)]
		[XmlAttribute("SttIn")]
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

		// Token: 0x17000B75 RID: 2933
		// (get) Token: 0x06001CED RID: 7405 RVA: 0x000702C8 File Offset: 0x0006E4C8
		// (set) Token: 0x06001CEE RID: 7406 RVA: 0x000702E5 File Offset: 0x0006E4E5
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

		// Token: 0x17000B76 RID: 2934
		// (get) Token: 0x06001CEF RID: 7407 RVA: 0x000702F8 File Offset: 0x0006E4F8
		// (set) Token: 0x06001CF0 RID: 7408 RVA: 0x00070315 File Offset: 0x0006E515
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

		// Token: 0x17000B77 RID: 2935
		// (get) Token: 0x06001CF1 RID: 7409 RVA: 0x0007032C File Offset: 0x0006E52C
		// (set) Token: 0x06001CF2 RID: 7410 RVA: 0x00070349 File Offset: 0x0006E549
		[XmlAttribute("PtramBhyt")]
		[Bindable(true)]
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

		// Token: 0x17000B78 RID: 2936
		// (get) Token: 0x06001CF3 RID: 7411 RVA: 0x00070360 File Offset: 0x0006E560
		// (set) Token: 0x06001CF4 RID: 7412 RVA: 0x0007037D File Offset: 0x0006E57D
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

		// Token: 0x17000B79 RID: 2937
		// (get) Token: 0x06001CF5 RID: 7413 RVA: 0x00070394 File Offset: 0x0006E594
		// (set) Token: 0x06001CF6 RID: 7414 RVA: 0x000703B1 File Offset: 0x0006E5B1
		[XmlAttribute("BnhanChitra")]
		[Bindable(true)]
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

		// Token: 0x17000B7A RID: 2938
		// (get) Token: 0x06001CF7 RID: 7415 RVA: 0x000703C8 File Offset: 0x0006E5C8
		// (set) Token: 0x06001CF8 RID: 7416 RVA: 0x000703E5 File Offset: 0x0006E5E5
		[Bindable(true)]
		[XmlAttribute("MaDoituongKcb")]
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

		// Token: 0x17000B7B RID: 2939
		// (get) Token: 0x06001CF9 RID: 7417 RVA: 0x000703F8 File Offset: 0x0006E5F8
		// (set) Token: 0x06001CFA RID: 7418 RVA: 0x00070415 File Offset: 0x0006E615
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

		// Token: 0x17000B7C RID: 2940
		// (get) Token: 0x06001CFB RID: 7419 RVA: 0x0007042C File Offset: 0x0006E62C
		// (set) Token: 0x06001CFC RID: 7420 RVA: 0x00070449 File Offset: 0x0006E649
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

		// Token: 0x17000B7D RID: 2941
		// (get) Token: 0x06001CFD RID: 7421 RVA: 0x00070460 File Offset: 0x0006E660
		// (set) Token: 0x06001CFE RID: 7422 RVA: 0x0007047D File Offset: 0x0006E67D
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

		// Token: 0x17000B7E RID: 2942
		// (get) Token: 0x06001CFF RID: 7423 RVA: 0x00070494 File Offset: 0x0006E694
		// (set) Token: 0x06001D00 RID: 7424 RVA: 0x000704B1 File Offset: 0x0006E6B1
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

		// Token: 0x17000B7F RID: 2943
		// (get) Token: 0x06001D01 RID: 7425 RVA: 0x000704C4 File Offset: 0x0006E6C4
		// (set) Token: 0x06001D02 RID: 7426 RVA: 0x000704E1 File Offset: 0x0006E6E1
		[Bindable(true)]
		[XmlAttribute("ChidanThem")]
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

		// Token: 0x17000B80 RID: 2944
		// (get) Token: 0x06001D03 RID: 7427 RVA: 0x000704F4 File Offset: 0x0006E6F4
		// (set) Token: 0x06001D04 RID: 7428 RVA: 0x00070511 File Offset: 0x0006E711
		[Bindable(true)]
		[XmlAttribute("DonviTinh")]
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

		// Token: 0x17000B81 RID: 2945
		// (get) Token: 0x06001D05 RID: 7429 RVA: 0x00070524 File Offset: 0x0006E724
		// (set) Token: 0x06001D06 RID: 7430 RVA: 0x00070541 File Offset: 0x0006E741
		[XmlAttribute("SolanDung")]
		[Bindable(true)]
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

		// Token: 0x17000B82 RID: 2946
		// (get) Token: 0x06001D07 RID: 7431 RVA: 0x00070554 File Offset: 0x0006E754
		// (set) Token: 0x06001D08 RID: 7432 RVA: 0x00070571 File Offset: 0x0006E771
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

		// Token: 0x17000B83 RID: 2947
		// (get) Token: 0x06001D09 RID: 7433 RVA: 0x00070584 File Offset: 0x0006E784
		// (set) Token: 0x06001D0A RID: 7434 RVA: 0x000705A1 File Offset: 0x0006E7A1
		[XmlAttribute("TrangthaiChuyen")]
		[Bindable(true)]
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

		// Token: 0x17000B84 RID: 2948
		// (get) Token: 0x06001D0B RID: 7435 RVA: 0x000705B8 File Offset: 0x0006E7B8
		// (set) Token: 0x06001D0C RID: 7436 RVA: 0x000705D5 File Offset: 0x0006E7D5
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

		// Token: 0x17000B85 RID: 2949
		// (get) Token: 0x06001D0D RID: 7437 RVA: 0x000705EC File Offset: 0x0006E7EC
		// (set) Token: 0x06001D0E RID: 7438 RVA: 0x00070609 File Offset: 0x0006E809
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

		// Token: 0x17000B86 RID: 2950
		// (get) Token: 0x06001D0F RID: 7439 RVA: 0x0007061C File Offset: 0x0006E81C
		// (set) Token: 0x06001D10 RID: 7440 RVA: 0x00070639 File Offset: 0x0006E839
		[XmlAttribute("NgaySua")]
		[Bindable(true)]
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

		// Token: 0x17000B87 RID: 2951
		// (get) Token: 0x06001D11 RID: 7441 RVA: 0x00070650 File Offset: 0x0006E850
		// (set) Token: 0x06001D12 RID: 7442 RVA: 0x0007066D File Offset: 0x0006E86D
		[Bindable(true)]
		[XmlAttribute("NguoiSua")]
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

		// Token: 0x17000B88 RID: 2952
		// (get) Token: 0x06001D13 RID: 7443 RVA: 0x00070680 File Offset: 0x0006E880
		// (set) Token: 0x06001D14 RID: 7444 RVA: 0x0007069D File Offset: 0x0006E89D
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

		// Token: 0x17000B89 RID: 2953
		// (get) Token: 0x06001D15 RID: 7445 RVA: 0x000706B4 File Offset: 0x0006E8B4
		// (set) Token: 0x06001D16 RID: 7446 RVA: 0x000706D1 File Offset: 0x0006E8D1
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

		// Token: 0x17000B8A RID: 2954
		// (get) Token: 0x06001D17 RID: 7447 RVA: 0x000706E8 File Offset: 0x0006E8E8
		// (set) Token: 0x06001D18 RID: 7448 RVA: 0x00070705 File Offset: 0x0006E905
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

		// Token: 0x17000B8B RID: 2955
		// (get) Token: 0x06001D19 RID: 7449 RVA: 0x00070718 File Offset: 0x0006E918
		// (set) Token: 0x06001D1A RID: 7450 RVA: 0x00070735 File Offset: 0x0006E935
		[Bindable(true)]
		[XmlAttribute("IdGoi")]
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

		// Token: 0x17000B8C RID: 2956
		// (get) Token: 0x06001D1B RID: 7451 RVA: 0x0007074C File Offset: 0x0006E94C
		// (set) Token: 0x06001D1C RID: 7452 RVA: 0x00070769 File Offset: 0x0006E969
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

		// Token: 0x17000B8D RID: 2957
		// (get) Token: 0x06001D1D RID: 7453 RVA: 0x00070780 File Offset: 0x0006E980
		// (set) Token: 0x06001D1E RID: 7454 RVA: 0x0007079D File Offset: 0x0006E99D
		[XmlAttribute("KieuBiendong")]
		[Bindable(true)]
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

		// Token: 0x17000B8E RID: 2958
		// (get) Token: 0x06001D1F RID: 7455 RVA: 0x000707B0 File Offset: 0x0006E9B0
		// (set) Token: 0x06001D20 RID: 7456 RVA: 0x000707CD File Offset: 0x0006E9CD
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

		// Token: 0x17000B8F RID: 2959
		// (get) Token: 0x06001D21 RID: 7457 RVA: 0x000707E4 File Offset: 0x0006E9E4
		// (set) Token: 0x06001D22 RID: 7458 RVA: 0x00070801 File Offset: 0x0006EA01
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

		// Token: 0x17000B90 RID: 2960
		// (get) Token: 0x06001D23 RID: 7459 RVA: 0x00070814 File Offset: 0x0006EA14
		// (set) Token: 0x06001D24 RID: 7460 RVA: 0x00070831 File Offset: 0x0006EA31
		[XmlAttribute("IpMaysua")]
		[Bindable(true)]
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

		// Token: 0x17000B91 RID: 2961
		// (get) Token: 0x06001D25 RID: 7461 RVA: 0x00070844 File Offset: 0x0006EA44
		// (set) Token: 0x06001D26 RID: 7462 RVA: 0x00070861 File Offset: 0x0006EA61
		[Bindable(true)]
		[XmlAttribute("TenMaytao")]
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

		// Token: 0x17000B92 RID: 2962
		// (get) Token: 0x06001D27 RID: 7463 RVA: 0x00070874 File Offset: 0x0006EA74
		// (set) Token: 0x06001D28 RID: 7464 RVA: 0x00070891 File Offset: 0x0006EA91
		[XmlAttribute("TenMaysua")]
		[Bindable(true)]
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

		// Token: 0x17000B93 RID: 2963
		// (get) Token: 0x06001D29 RID: 7465 RVA: 0x000708A4 File Offset: 0x0006EAA4
		// (set) Token: 0x06001D2A RID: 7466 RVA: 0x000708C1 File Offset: 0x0006EAC1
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

		// Token: 0x17000B94 RID: 2964
		// (get) Token: 0x06001D2B RID: 7467 RVA: 0x000708D8 File Offset: 0x0006EAD8
		// (set) Token: 0x06001D2C RID: 7468 RVA: 0x000708F5 File Offset: 0x0006EAF5
		[XmlAttribute("LydoTiemchung")]
		[Bindable(true)]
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

		// Token: 0x17000B95 RID: 2965
		// (get) Token: 0x06001D2D RID: 7469 RVA: 0x00070908 File Offset: 0x0006EB08
		// (set) Token: 0x06001D2E RID: 7470 RVA: 0x00070925 File Offset: 0x0006EB25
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

		// Token: 0x17000B96 RID: 2966
		// (get) Token: 0x06001D2F RID: 7471 RVA: 0x0007093C File Offset: 0x0006EB3C
		// (set) Token: 0x06001D30 RID: 7472 RVA: 0x00070959 File Offset: 0x0006EB59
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

		// Token: 0x17000B97 RID: 2967
		// (get) Token: 0x06001D31 RID: 7473 RVA: 0x0007096C File Offset: 0x0006EB6C
		// (set) Token: 0x06001D32 RID: 7474 RVA: 0x00070989 File Offset: 0x0006EB89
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

		// Token: 0x17000B98 RID: 2968
		// (get) Token: 0x06001D33 RID: 7475 RVA: 0x000709A0 File Offset: 0x0006EBA0
		// (set) Token: 0x06001D34 RID: 7476 RVA: 0x000709BD File Offset: 0x0006EBBD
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

		// Token: 0x17000B99 RID: 2969
		// (get) Token: 0x06001D35 RID: 7477 RVA: 0x000709D4 File Offset: 0x0006EBD4
		// (set) Token: 0x06001D36 RID: 7478 RVA: 0x000709F1 File Offset: 0x0006EBF1
		[Bindable(true)]
		[XmlAttribute("PhanungSautiem")]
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

		// Token: 0x17000B9A RID: 2970
		// (get) Token: 0x06001D37 RID: 7479 RVA: 0x00070A04 File Offset: 0x0006EC04
		// (set) Token: 0x06001D38 RID: 7480 RVA: 0x00070A21 File Offset: 0x0006EC21
		[XmlAttribute("Xutri")]
		[Bindable(true)]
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

		// Token: 0x17000B9B RID: 2971
		// (get) Token: 0x06001D39 RID: 7481 RVA: 0x00070A34 File Offset: 0x0006EC34
		// (set) Token: 0x06001D3A RID: 7482 RVA: 0x00070A51 File Offset: 0x0006EC51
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

		// Token: 0x17000B9C RID: 2972
		// (get) Token: 0x06001D3B RID: 7483 RVA: 0x00070A64 File Offset: 0x0006EC64
		// (set) Token: 0x06001D3C RID: 7484 RVA: 0x00070A81 File Offset: 0x0006EC81
		[XmlAttribute("KetQua")]
		[Bindable(true)]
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

		// Token: 0x17000B9D RID: 2973
		// (get) Token: 0x06001D3D RID: 7485 RVA: 0x00070A94 File Offset: 0x0006EC94
		// (set) Token: 0x06001D3E RID: 7486 RVA: 0x00070AB1 File Offset: 0x0006ECB1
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

		// Token: 0x17000B9E RID: 2974
		// (get) Token: 0x06001D3F RID: 7487 RVA: 0x00070AC8 File Offset: 0x0006ECC8
		// (set) Token: 0x06001D40 RID: 7488 RVA: 0x00070AE5 File Offset: 0x0006ECE5
		[XmlAttribute("SoDky")]
		[Bindable(true)]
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

		// Token: 0x17000B9F RID: 2975
		// (get) Token: 0x06001D41 RID: 7489 RVA: 0x00070AF8 File Offset: 0x0006ECF8
		// (set) Token: 0x06001D42 RID: 7490 RVA: 0x00070B15 File Offset: 0x0006ED15
		[XmlAttribute("SoQdinhthau")]
		[Bindable(true)]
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

		// Token: 0x17000BA0 RID: 2976
		// (get) Token: 0x06001D43 RID: 7491 RVA: 0x00070B28 File Offset: 0x0006ED28
		// (set) Token: 0x06001D44 RID: 7492 RVA: 0x00070B45 File Offset: 0x0006ED45
		[XmlAttribute("SluongTralai")]
		[Bindable(true)]
		public decimal? SluongTralai
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbDonthuocChitiet.Columns.SluongTralai);
			}
			set
			{
				base.SetColumnValue(KcbDonthuocChitiet.Columns.SluongTralai, value);
			}
		}

		// Token: 0x06001D45 RID: 7493 RVA: 0x00070B5C File Offset: 0x0006ED5C
		public static void Insert(long varIdDonthuoc, long? varIdDonthuocChuyengoi, long? varIdBenhnhan, string varMaLuotkham, long? varIdKham, int? varIdKho, int varIdThuoc, DateTime varNgayHethan, decimal varSoLuong, decimal? varSluongMua, decimal? varSluongLinh, decimal varDonGia, long? varIdThuockho, DateTime? varNgayNhap, decimal? varGiaNhap, decimal? varGiaBan, decimal? varGiaBhyt, string varSoLo, decimal? varVat, string varMaNhacungcap, decimal? varPhuThu, decimal? varPhuthuDungtuyen, decimal? varPhuthuTraituyen, string varMotaThem, int? varSoluongHuy, byte? varTrangthaiHuy, string varNguoiHuy, DateTime? varNgayHuy, byte? varTuTuc, byte? varTrangThai, byte? varTrangthaiTonghop, DateTime? varNgayXacnhan, byte? varTrangthaiBhyt, short? varSttIn, string varMadoituongGia, decimal? varPtramBhytGoc, decimal? varPtramBhyt, decimal? varBhytChitra, decimal? varBnhanChitra, string varMaDoituongKcb, int? varIdThanhtoan, byte? varTrangthaiThanhtoan, DateTime? varNgayThanhtoan, string varCachDung, string varChidanThem, string varDonviTinh, string varSolanDung, string varSoluongDung, byte? varTrangthaiChuyen, DateTime? varNgayTao, string varNguoiTao, DateTime? varNgaySua, string varNguoiSua, decimal? varTileChietkhau, decimal? varTienChietkhau, string varKieuChietkhau, int? varIdGoi, byte? varTrongGoi, string varKieuBiendong, byte? varNguonThanhtoan, string varIpMaytao, string varIpMaysua, string varTenMaytao, string varTenMaysua, byte? varDaDung, string varLydoTiemchung, short? varNguoiTiem, string varVitriTiem, byte? varMuiThu, DateTime? varNgayhenMuiketiep, string varPhanungSautiem, string varXutri, string varKetluanNguyennhan, string varKetQua, DateTime? varNgaySudung, string varSoDky, string varSoQdinhthau, decimal? varSluongTralai)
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
			kcbDonthuocChitiet.SluongMua = varSluongMua;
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
			kcbDonthuocChitiet.SluongTralai = varSluongTralai;
			if (HttpContext.Current != null)
			{
				kcbDonthuocChitiet.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbDonthuocChitiet.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06001D46 RID: 7494 RVA: 0x00070E6C File Offset: 0x0006F06C
		public static void Update(long varIdChitietdonthuoc, long varIdDonthuoc, long? varIdDonthuocChuyengoi, long? varIdBenhnhan, string varMaLuotkham, long? varIdKham, int? varIdKho, int varIdThuoc, DateTime varNgayHethan, decimal varSoLuong, decimal? varSluongMua, decimal? varSluongLinh, decimal varDonGia, long? varIdThuockho, DateTime? varNgayNhap, decimal? varGiaNhap, decimal? varGiaBan, decimal? varGiaBhyt, string varSoLo, decimal? varVat, string varMaNhacungcap, decimal? varPhuThu, decimal? varPhuthuDungtuyen, decimal? varPhuthuTraituyen, string varMotaThem, int? varSoluongHuy, byte? varTrangthaiHuy, string varNguoiHuy, DateTime? varNgayHuy, byte? varTuTuc, byte? varTrangThai, byte? varTrangthaiTonghop, DateTime? varNgayXacnhan, byte? varTrangthaiBhyt, short? varSttIn, string varMadoituongGia, decimal? varPtramBhytGoc, decimal? varPtramBhyt, decimal? varBhytChitra, decimal? varBnhanChitra, string varMaDoituongKcb, int? varIdThanhtoan, byte? varTrangthaiThanhtoan, DateTime? varNgayThanhtoan, string varCachDung, string varChidanThem, string varDonviTinh, string varSolanDung, string varSoluongDung, byte? varTrangthaiChuyen, DateTime? varNgayTao, string varNguoiTao, DateTime? varNgaySua, string varNguoiSua, decimal? varTileChietkhau, decimal? varTienChietkhau, string varKieuChietkhau, int? varIdGoi, byte? varTrongGoi, string varKieuBiendong, byte? varNguonThanhtoan, string varIpMaytao, string varIpMaysua, string varTenMaytao, string varTenMaysua, byte? varDaDung, string varLydoTiemchung, short? varNguoiTiem, string varVitriTiem, byte? varMuiThu, DateTime? varNgayhenMuiketiep, string varPhanungSautiem, string varXutri, string varKetluanNguyennhan, string varKetQua, DateTime? varNgaySudung, string varSoDky, string varSoQdinhthau, decimal? varSluongTralai)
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
			kcbDonthuocChitiet.SluongMua = varSluongMua;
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
			kcbDonthuocChitiet.SluongTralai = varSluongTralai;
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

		// Token: 0x17000BA1 RID: 2977
		// (get) Token: 0x06001D47 RID: 7495 RVA: 0x0007118C File Offset: 0x0006F38C
		public static TableSchema.TableColumn IdChitietdonthuocColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[0];
			}
		}

		// Token: 0x17000BA2 RID: 2978
		// (get) Token: 0x06001D48 RID: 7496 RVA: 0x000711B0 File Offset: 0x0006F3B0
		public static TableSchema.TableColumn IdDonthuocColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[1];
			}
		}

		// Token: 0x17000BA3 RID: 2979
		// (get) Token: 0x06001D49 RID: 7497 RVA: 0x000711D4 File Offset: 0x0006F3D4
		public static TableSchema.TableColumn IdDonthuocChuyengoiColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[2];
			}
		}

		// Token: 0x17000BA4 RID: 2980
		// (get) Token: 0x06001D4A RID: 7498 RVA: 0x000711F8 File Offset: 0x0006F3F8
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[3];
			}
		}

		// Token: 0x17000BA5 RID: 2981
		// (get) Token: 0x06001D4B RID: 7499 RVA: 0x0007121C File Offset: 0x0006F41C
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[4];
			}
		}

		// Token: 0x17000BA6 RID: 2982
		// (get) Token: 0x06001D4C RID: 7500 RVA: 0x00071240 File Offset: 0x0006F440
		public static TableSchema.TableColumn IdKhamColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[5];
			}
		}

		// Token: 0x17000BA7 RID: 2983
		// (get) Token: 0x06001D4D RID: 7501 RVA: 0x00071264 File Offset: 0x0006F464
		public static TableSchema.TableColumn IdKhoColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[6];
			}
		}

		// Token: 0x17000BA8 RID: 2984
		// (get) Token: 0x06001D4E RID: 7502 RVA: 0x00071288 File Offset: 0x0006F488
		public static TableSchema.TableColumn IdThuocColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[7];
			}
		}

		// Token: 0x17000BA9 RID: 2985
		// (get) Token: 0x06001D4F RID: 7503 RVA: 0x000712AC File Offset: 0x0006F4AC
		public static TableSchema.TableColumn NgayHethanColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[8];
			}
		}

		// Token: 0x17000BAA RID: 2986
		// (get) Token: 0x06001D50 RID: 7504 RVA: 0x000712D0 File Offset: 0x0006F4D0
		public static TableSchema.TableColumn SoLuongColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[9];
			}
		}

		// Token: 0x17000BAB RID: 2987
		// (get) Token: 0x06001D51 RID: 7505 RVA: 0x000712F4 File Offset: 0x0006F4F4
		public static TableSchema.TableColumn SluongMuaColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[10];
			}
		}

		// Token: 0x17000BAC RID: 2988
		// (get) Token: 0x06001D52 RID: 7506 RVA: 0x00071318 File Offset: 0x0006F518
		public static TableSchema.TableColumn SluongLinhColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[11];
			}
		}

		// Token: 0x17000BAD RID: 2989
		// (get) Token: 0x06001D53 RID: 7507 RVA: 0x0007133C File Offset: 0x0006F53C
		public static TableSchema.TableColumn DonGiaColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[12];
			}
		}

		// Token: 0x17000BAE RID: 2990
		// (get) Token: 0x06001D54 RID: 7508 RVA: 0x00071360 File Offset: 0x0006F560
		public static TableSchema.TableColumn IdThuockhoColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[13];
			}
		}

		// Token: 0x17000BAF RID: 2991
		// (get) Token: 0x06001D55 RID: 7509 RVA: 0x00071384 File Offset: 0x0006F584
		public static TableSchema.TableColumn NgayNhapColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[14];
			}
		}

		// Token: 0x17000BB0 RID: 2992
		// (get) Token: 0x06001D56 RID: 7510 RVA: 0x000713A8 File Offset: 0x0006F5A8
		public static TableSchema.TableColumn GiaNhapColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[15];
			}
		}

		// Token: 0x17000BB1 RID: 2993
		// (get) Token: 0x06001D57 RID: 7511 RVA: 0x000713CC File Offset: 0x0006F5CC
		public static TableSchema.TableColumn GiaBanColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[16];
			}
		}

		// Token: 0x17000BB2 RID: 2994
		// (get) Token: 0x06001D58 RID: 7512 RVA: 0x000713F0 File Offset: 0x0006F5F0
		public static TableSchema.TableColumn GiaBhytColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[17];
			}
		}

		// Token: 0x17000BB3 RID: 2995
		// (get) Token: 0x06001D59 RID: 7513 RVA: 0x00071414 File Offset: 0x0006F614
		public static TableSchema.TableColumn SoLoColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[18];
			}
		}

		// Token: 0x17000BB4 RID: 2996
		// (get) Token: 0x06001D5A RID: 7514 RVA: 0x00071438 File Offset: 0x0006F638
		public static TableSchema.TableColumn VatColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[19];
			}
		}

		// Token: 0x17000BB5 RID: 2997
		// (get) Token: 0x06001D5B RID: 7515 RVA: 0x0007145C File Offset: 0x0006F65C
		public static TableSchema.TableColumn MaNhacungcapColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[20];
			}
		}

		// Token: 0x17000BB6 RID: 2998
		// (get) Token: 0x06001D5C RID: 7516 RVA: 0x00071480 File Offset: 0x0006F680
		public static TableSchema.TableColumn PhuThuColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[21];
			}
		}

		// Token: 0x17000BB7 RID: 2999
		// (get) Token: 0x06001D5D RID: 7517 RVA: 0x000714A4 File Offset: 0x0006F6A4
		public static TableSchema.TableColumn PhuthuDungtuyenColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[22];
			}
		}

		// Token: 0x17000BB8 RID: 3000
		// (get) Token: 0x06001D5E RID: 7518 RVA: 0x000714C8 File Offset: 0x0006F6C8
		public static TableSchema.TableColumn PhuthuTraituyenColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[23];
			}
		}

		// Token: 0x17000BB9 RID: 3001
		// (get) Token: 0x06001D5F RID: 7519 RVA: 0x000714EC File Offset: 0x0006F6EC
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[24];
			}
		}

		// Token: 0x17000BBA RID: 3002
		// (get) Token: 0x06001D60 RID: 7520 RVA: 0x00071510 File Offset: 0x0006F710
		public static TableSchema.TableColumn SoluongHuyColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[25];
			}
		}

		// Token: 0x17000BBB RID: 3003
		// (get) Token: 0x06001D61 RID: 7521 RVA: 0x00071534 File Offset: 0x0006F734
		public static TableSchema.TableColumn TrangthaiHuyColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[26];
			}
		}

		// Token: 0x17000BBC RID: 3004
		// (get) Token: 0x06001D62 RID: 7522 RVA: 0x00071558 File Offset: 0x0006F758
		public static TableSchema.TableColumn NguoiHuyColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[27];
			}
		}

		// Token: 0x17000BBD RID: 3005
		// (get) Token: 0x06001D63 RID: 7523 RVA: 0x0007157C File Offset: 0x0006F77C
		public static TableSchema.TableColumn NgayHuyColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[28];
			}
		}

		// Token: 0x17000BBE RID: 3006
		// (get) Token: 0x06001D64 RID: 7524 RVA: 0x000715A0 File Offset: 0x0006F7A0
		public static TableSchema.TableColumn TuTucColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[29];
			}
		}

		// Token: 0x17000BBF RID: 3007
		// (get) Token: 0x06001D65 RID: 7525 RVA: 0x000715C4 File Offset: 0x0006F7C4
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[30];
			}
		}

		// Token: 0x17000BC0 RID: 3008
		// (get) Token: 0x06001D66 RID: 7526 RVA: 0x000715E8 File Offset: 0x0006F7E8
		public static TableSchema.TableColumn TrangthaiTonghopColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[31];
			}
		}

		// Token: 0x17000BC1 RID: 3009
		// (get) Token: 0x06001D67 RID: 7527 RVA: 0x0007160C File Offset: 0x0006F80C
		public static TableSchema.TableColumn NgayXacnhanColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[32];
			}
		}

		// Token: 0x17000BC2 RID: 3010
		// (get) Token: 0x06001D68 RID: 7528 RVA: 0x00071630 File Offset: 0x0006F830
		public static TableSchema.TableColumn TrangthaiBhytColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[33];
			}
		}

		// Token: 0x17000BC3 RID: 3011
		// (get) Token: 0x06001D69 RID: 7529 RVA: 0x00071654 File Offset: 0x0006F854
		public static TableSchema.TableColumn SttInColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[34];
			}
		}

		// Token: 0x17000BC4 RID: 3012
		// (get) Token: 0x06001D6A RID: 7530 RVA: 0x00071678 File Offset: 0x0006F878
		public static TableSchema.TableColumn MadoituongGiaColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[35];
			}
		}

		// Token: 0x17000BC5 RID: 3013
		// (get) Token: 0x06001D6B RID: 7531 RVA: 0x0007169C File Offset: 0x0006F89C
		public static TableSchema.TableColumn PtramBhytGocColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[36];
			}
		}

		// Token: 0x17000BC6 RID: 3014
		// (get) Token: 0x06001D6C RID: 7532 RVA: 0x000716C0 File Offset: 0x0006F8C0
		public static TableSchema.TableColumn PtramBhytColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[37];
			}
		}

		// Token: 0x17000BC7 RID: 3015
		// (get) Token: 0x06001D6D RID: 7533 RVA: 0x000716E4 File Offset: 0x0006F8E4
		public static TableSchema.TableColumn BhytChitraColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[38];
			}
		}

		// Token: 0x17000BC8 RID: 3016
		// (get) Token: 0x06001D6E RID: 7534 RVA: 0x00071708 File Offset: 0x0006F908
		public static TableSchema.TableColumn BnhanChitraColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[39];
			}
		}

		// Token: 0x17000BC9 RID: 3017
		// (get) Token: 0x06001D6F RID: 7535 RVA: 0x0007172C File Offset: 0x0006F92C
		public static TableSchema.TableColumn MaDoituongKcbColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[40];
			}
		}

		// Token: 0x17000BCA RID: 3018
		// (get) Token: 0x06001D70 RID: 7536 RVA: 0x00071750 File Offset: 0x0006F950
		public static TableSchema.TableColumn IdThanhtoanColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[41];
			}
		}

		// Token: 0x17000BCB RID: 3019
		// (get) Token: 0x06001D71 RID: 7537 RVA: 0x00071774 File Offset: 0x0006F974
		public static TableSchema.TableColumn TrangthaiThanhtoanColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[42];
			}
		}

		// Token: 0x17000BCC RID: 3020
		// (get) Token: 0x06001D72 RID: 7538 RVA: 0x00071798 File Offset: 0x0006F998
		public static TableSchema.TableColumn NgayThanhtoanColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[43];
			}
		}

		// Token: 0x17000BCD RID: 3021
		// (get) Token: 0x06001D73 RID: 7539 RVA: 0x000717BC File Offset: 0x0006F9BC
		public static TableSchema.TableColumn CachDungColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[44];
			}
		}

		// Token: 0x17000BCE RID: 3022
		// (get) Token: 0x06001D74 RID: 7540 RVA: 0x000717E0 File Offset: 0x0006F9E0
		public static TableSchema.TableColumn ChidanThemColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[45];
			}
		}

		// Token: 0x17000BCF RID: 3023
		// (get) Token: 0x06001D75 RID: 7541 RVA: 0x00071804 File Offset: 0x0006FA04
		public static TableSchema.TableColumn DonviTinhColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[46];
			}
		}

		// Token: 0x17000BD0 RID: 3024
		// (get) Token: 0x06001D76 RID: 7542 RVA: 0x00071828 File Offset: 0x0006FA28
		public static TableSchema.TableColumn SolanDungColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[47];
			}
		}

		// Token: 0x17000BD1 RID: 3025
		// (get) Token: 0x06001D77 RID: 7543 RVA: 0x0007184C File Offset: 0x0006FA4C
		public static TableSchema.TableColumn SoluongDungColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[48];
			}
		}

		// Token: 0x17000BD2 RID: 3026
		// (get) Token: 0x06001D78 RID: 7544 RVA: 0x00071870 File Offset: 0x0006FA70
		public static TableSchema.TableColumn TrangthaiChuyenColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[49];
			}
		}

		// Token: 0x17000BD3 RID: 3027
		// (get) Token: 0x06001D79 RID: 7545 RVA: 0x00071894 File Offset: 0x0006FA94
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[50];
			}
		}

		// Token: 0x17000BD4 RID: 3028
		// (get) Token: 0x06001D7A RID: 7546 RVA: 0x000718B8 File Offset: 0x0006FAB8
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[51];
			}
		}

		// Token: 0x17000BD5 RID: 3029
		// (get) Token: 0x06001D7B RID: 7547 RVA: 0x000718DC File Offset: 0x0006FADC
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[52];
			}
		}

		// Token: 0x17000BD6 RID: 3030
		// (get) Token: 0x06001D7C RID: 7548 RVA: 0x00071900 File Offset: 0x0006FB00
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[53];
			}
		}

		// Token: 0x17000BD7 RID: 3031
		// (get) Token: 0x06001D7D RID: 7549 RVA: 0x00071924 File Offset: 0x0006FB24
		public static TableSchema.TableColumn TileChietkhauColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[54];
			}
		}

		// Token: 0x17000BD8 RID: 3032
		// (get) Token: 0x06001D7E RID: 7550 RVA: 0x00071948 File Offset: 0x0006FB48
		public static TableSchema.TableColumn TienChietkhauColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[55];
			}
		}

		// Token: 0x17000BD9 RID: 3033
		// (get) Token: 0x06001D7F RID: 7551 RVA: 0x0007196C File Offset: 0x0006FB6C
		public static TableSchema.TableColumn KieuChietkhauColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[56];
			}
		}

		// Token: 0x17000BDA RID: 3034
		// (get) Token: 0x06001D80 RID: 7552 RVA: 0x00071990 File Offset: 0x0006FB90
		public static TableSchema.TableColumn IdGoiColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[57];
			}
		}

		// Token: 0x17000BDB RID: 3035
		// (get) Token: 0x06001D81 RID: 7553 RVA: 0x000719B4 File Offset: 0x0006FBB4
		public static TableSchema.TableColumn TrongGoiColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[58];
			}
		}

		// Token: 0x17000BDC RID: 3036
		// (get) Token: 0x06001D82 RID: 7554 RVA: 0x000719D8 File Offset: 0x0006FBD8
		public static TableSchema.TableColumn KieuBiendongColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[59];
			}
		}

		// Token: 0x17000BDD RID: 3037
		// (get) Token: 0x06001D83 RID: 7555 RVA: 0x000719FC File Offset: 0x0006FBFC
		public static TableSchema.TableColumn NguonThanhtoanColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[60];
			}
		}

		// Token: 0x17000BDE RID: 3038
		// (get) Token: 0x06001D84 RID: 7556 RVA: 0x00071A20 File Offset: 0x0006FC20
		public static TableSchema.TableColumn IpMaytaoColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[61];
			}
		}

		// Token: 0x17000BDF RID: 3039
		// (get) Token: 0x06001D85 RID: 7557 RVA: 0x00071A44 File Offset: 0x0006FC44
		public static TableSchema.TableColumn IpMaysuaColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[62];
			}
		}

		// Token: 0x17000BE0 RID: 3040
		// (get) Token: 0x06001D86 RID: 7558 RVA: 0x00071A68 File Offset: 0x0006FC68
		public static TableSchema.TableColumn TenMaytaoColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[63];
			}
		}

		// Token: 0x17000BE1 RID: 3041
		// (get) Token: 0x06001D87 RID: 7559 RVA: 0x00071A8C File Offset: 0x0006FC8C
		public static TableSchema.TableColumn TenMaysuaColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[64];
			}
		}

		// Token: 0x17000BE2 RID: 3042
		// (get) Token: 0x06001D88 RID: 7560 RVA: 0x00071AB0 File Offset: 0x0006FCB0
		public static TableSchema.TableColumn DaDungColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[65];
			}
		}

		// Token: 0x17000BE3 RID: 3043
		// (get) Token: 0x06001D89 RID: 7561 RVA: 0x00071AD4 File Offset: 0x0006FCD4
		public static TableSchema.TableColumn LydoTiemchungColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[66];
			}
		}

		// Token: 0x17000BE4 RID: 3044
		// (get) Token: 0x06001D8A RID: 7562 RVA: 0x00071AF8 File Offset: 0x0006FCF8
		public static TableSchema.TableColumn NguoiTiemColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[67];
			}
		}

		// Token: 0x17000BE5 RID: 3045
		// (get) Token: 0x06001D8B RID: 7563 RVA: 0x00071B1C File Offset: 0x0006FD1C
		public static TableSchema.TableColumn VitriTiemColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[68];
			}
		}

		// Token: 0x17000BE6 RID: 3046
		// (get) Token: 0x06001D8C RID: 7564 RVA: 0x00071B40 File Offset: 0x0006FD40
		public static TableSchema.TableColumn MuiThuColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[69];
			}
		}

		// Token: 0x17000BE7 RID: 3047
		// (get) Token: 0x06001D8D RID: 7565 RVA: 0x00071B64 File Offset: 0x0006FD64
		public static TableSchema.TableColumn NgayhenMuiketiepColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[70];
			}
		}

		// Token: 0x17000BE8 RID: 3048
		// (get) Token: 0x06001D8E RID: 7566 RVA: 0x00071B88 File Offset: 0x0006FD88
		public static TableSchema.TableColumn PhanungSautiemColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[71];
			}
		}

		// Token: 0x17000BE9 RID: 3049
		// (get) Token: 0x06001D8F RID: 7567 RVA: 0x00071BAC File Offset: 0x0006FDAC
		public static TableSchema.TableColumn XutriColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[72];
			}
		}

		// Token: 0x17000BEA RID: 3050
		// (get) Token: 0x06001D90 RID: 7568 RVA: 0x00071BD0 File Offset: 0x0006FDD0
		public static TableSchema.TableColumn KetluanNguyennhanColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[73];
			}
		}

		// Token: 0x17000BEB RID: 3051
		// (get) Token: 0x06001D91 RID: 7569 RVA: 0x00071BF4 File Offset: 0x0006FDF4
		public static TableSchema.TableColumn KetQuaColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[74];
			}
		}

		// Token: 0x17000BEC RID: 3052
		// (get) Token: 0x06001D92 RID: 7570 RVA: 0x00071C18 File Offset: 0x0006FE18
		public static TableSchema.TableColumn NgaySudungColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[75];
			}
		}

		// Token: 0x17000BED RID: 3053
		// (get) Token: 0x06001D93 RID: 7571 RVA: 0x00071C3C File Offset: 0x0006FE3C
		public static TableSchema.TableColumn SoDkyColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[76];
			}
		}

		// Token: 0x17000BEE RID: 3054
		// (get) Token: 0x06001D94 RID: 7572 RVA: 0x00071C60 File Offset: 0x0006FE60
		public static TableSchema.TableColumn SoQdinhthauColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[77];
			}
		}

		// Token: 0x17000BEF RID: 3055
		// (get) Token: 0x06001D95 RID: 7573 RVA: 0x00071C84 File Offset: 0x0006FE84
		public static TableSchema.TableColumn SluongTralaiColumn
		{
			get
			{
				return KcbDonthuocChitiet.Schema.Columns[78];
			}
		}

		// Token: 0x06001D96 RID: 7574 RVA: 0x00071CA8 File Offset: 0x0006FEA8
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06001D97 RID: 7575 RVA: 0x00071CC0 File Offset: 0x0006FEC0
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06001D98 RID: 7576 RVA: 0x00071CD8 File Offset: 0x0006FED8
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06001D99 RID: 7577 RVA: 0x00071CE0 File Offset: 0x0006FEE0
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001D9A RID: 7578 RVA: 0x00071CE9 File Offset: 0x0006FEE9
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001D9B RID: 7579 RVA: 0x00071CF2 File Offset: 0x0006FEF2
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001D9C RID: 7580 RVA: 0x00071CFC File Offset: 0x0006FEFC
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06001D9D RID: 7581 RVA: 0x00071D14 File Offset: 0x0006FF14
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06001D9E RID: 7582 RVA: 0x00071D2C File Offset: 0x0006FF2C
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06001D9F RID: 7583 RVA: 0x00071D44 File Offset: 0x0006FF44
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06001DA0 RID: 7584 RVA: 0x00071D5C File Offset: 0x0006FF5C
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06001DA1 RID: 7585 RVA: 0x00071D74 File Offset: 0x0006FF74
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06001DA2 RID: 7586 RVA: 0x00071D8B File Offset: 0x0006FF8B
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06001DA3 RID: 7587 RVA: 0x00071D93 File Offset: 0x0006FF93
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06001DA4 RID: 7588 RVA: 0x00071D9B File Offset: 0x0006FF9B
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06001DA5 RID: 7589 RVA: 0x00071DA4 File Offset: 0x0006FFA4
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06001DA6 RID: 7590 RVA: 0x00071DBC File Offset: 0x0006FFBC
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06001DA7 RID: 7591 RVA: 0x00071DD4 File Offset: 0x0006FFD4
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06001DA8 RID: 7592 RVA: 0x00071DEC File Offset: 0x0006FFEC
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06001DA9 RID: 7593 RVA: 0x00071E03 File Offset: 0x00070003
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06001DAA RID: 7594 RVA: 0x00071E10 File Offset: 0x00070010
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06001DAB RID: 7595 RVA: 0x00071E28 File Offset: 0x00070028
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06001DAC RID: 7596 RVA: 0x00071E40 File Offset: 0x00070040
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06001DAD RID: 7597 RVA: 0x00071E58 File Offset: 0x00070058
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06001DAE RID: 7598 RVA: 0x00071E70 File Offset: 0x00070070
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06001DAF RID: 7599 RVA: 0x00071E88 File Offset: 0x00070088
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06001DB0 RID: 7600 RVA: 0x00071E94 File Offset: 0x00070094
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06001DB1 RID: 7601 RVA: 0x00071EAB File Offset: 0x000700AB
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06001DB2 RID: 7602 RVA: 0x00071EB4 File Offset: 0x000700B4
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06001DB3 RID: 7603 RVA: 0x00071EC0 File Offset: 0x000700C0
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06001DB4 RID: 7604 RVA: 0x00071ED7 File Offset: 0x000700D7
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06001DB5 RID: 7605 RVA: 0x00071EDF File Offset: 0x000700DF
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06001DB6 RID: 7606 RVA: 0x00071EE7 File Offset: 0x000700E7
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06001DB7 RID: 7607 RVA: 0x00071EF0 File Offset: 0x000700F0
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06001DB8 RID: 7608 RVA: 0x00071F07 File Offset: 0x00070107
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06001DB9 RID: 7609 RVA: 0x00071F10 File Offset: 0x00070110
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06001DBA RID: 7610 RVA: 0x00071F27 File Offset: 0x00070127
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06001DBB RID: 7611 RVA: 0x00071F30 File Offset: 0x00070130
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06001DBC RID: 7612 RVA: 0x00071F48 File Offset: 0x00070148
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06001DBD RID: 7613 RVA: 0x00071F60 File Offset: 0x00070160
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020000D7 RID: 215
		public struct Columns
		{
			// Token: 0x04000657 RID: 1623
			public static string IdChitietdonthuoc = "id_chitietdonthuoc";

			// Token: 0x04000658 RID: 1624
			public static string IdDonthuoc = "id_donthuoc";

			// Token: 0x04000659 RID: 1625
			public static string IdDonthuocChuyengoi = "id_donthuoc_chuyengoi";

			// Token: 0x0400065A RID: 1626
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x0400065B RID: 1627
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x0400065C RID: 1628
			public static string IdKham = "id_kham";

			// Token: 0x0400065D RID: 1629
			public static string IdKho = "id_kho";

			// Token: 0x0400065E RID: 1630
			public static string IdThuoc = "id_thuoc";

			// Token: 0x0400065F RID: 1631
			public static string NgayHethan = "ngay_hethan";

			// Token: 0x04000660 RID: 1632
			public static string SoLuong = "so_luong";

			// Token: 0x04000661 RID: 1633
			public static string SluongMua = "sluong_mua";

			// Token: 0x04000662 RID: 1634
			public static string SluongLinh = "sluong_linh";

			// Token: 0x04000663 RID: 1635
			public static string DonGia = "don_gia";

			// Token: 0x04000664 RID: 1636
			public static string IdThuockho = "id_thuockho";

			// Token: 0x04000665 RID: 1637
			public static string NgayNhap = "ngay_nhap";

			// Token: 0x04000666 RID: 1638
			public static string GiaNhap = "gia_nhap";

			// Token: 0x04000667 RID: 1639
			public static string GiaBan = "gia_ban";

			// Token: 0x04000668 RID: 1640
			public static string GiaBhyt = "gia_bhyt";

			// Token: 0x04000669 RID: 1641
			public static string SoLo = "so_lo";

			// Token: 0x0400066A RID: 1642
			public static string Vat = "vat";

			// Token: 0x0400066B RID: 1643
			public static string MaNhacungcap = "ma_nhacungcap";

			// Token: 0x0400066C RID: 1644
			public static string PhuThu = "phu_thu";

			// Token: 0x0400066D RID: 1645
			public static string PhuthuDungtuyen = "phuthu_dungtuyen";

			// Token: 0x0400066E RID: 1646
			public static string PhuthuTraituyen = "phuthu_traituyen";

			// Token: 0x0400066F RID: 1647
			public static string MotaThem = "mota_them";

			// Token: 0x04000670 RID: 1648
			public static string SoluongHuy = "soluong_huy";

			// Token: 0x04000671 RID: 1649
			public static string TrangthaiHuy = "trangthai_huy";

			// Token: 0x04000672 RID: 1650
			public static string NguoiHuy = "nguoi_huy";

			// Token: 0x04000673 RID: 1651
			public static string NgayHuy = "ngay_huy";

			// Token: 0x04000674 RID: 1652
			public static string TuTuc = "tu_tuc";

			// Token: 0x04000675 RID: 1653
			public static string TrangThai = "trang_thai";

			// Token: 0x04000676 RID: 1654
			public static string TrangthaiTonghop = "trangthai_tonghop";

			// Token: 0x04000677 RID: 1655
			public static string NgayXacnhan = "ngay_xacnhan";

			// Token: 0x04000678 RID: 1656
			public static string TrangthaiBhyt = "trangthai_bhyt";

			// Token: 0x04000679 RID: 1657
			public static string SttIn = "stt_in";

			// Token: 0x0400067A RID: 1658
			public static string MadoituongGia = "madoituong_gia";

			// Token: 0x0400067B RID: 1659
			public static string PtramBhytGoc = "ptram_bhyt_goc";

			// Token: 0x0400067C RID: 1660
			public static string PtramBhyt = "ptram_bhyt";

			// Token: 0x0400067D RID: 1661
			public static string BhytChitra = "bhyt_chitra";

			// Token: 0x0400067E RID: 1662
			public static string BnhanChitra = "bnhan_chitra";

			// Token: 0x0400067F RID: 1663
			public static string MaDoituongKcb = "ma_doituong_kcb";

			// Token: 0x04000680 RID: 1664
			public static string IdThanhtoan = "id_thanhtoan";

			// Token: 0x04000681 RID: 1665
			public static string TrangthaiThanhtoan = "trangthai_thanhtoan";

			// Token: 0x04000682 RID: 1666
			public static string NgayThanhtoan = "ngay_thanhtoan";

			// Token: 0x04000683 RID: 1667
			public static string CachDung = "cach_dung";

			// Token: 0x04000684 RID: 1668
			public static string ChidanThem = "chidan_them";

			// Token: 0x04000685 RID: 1669
			public static string DonviTinh = "donvi_tinh";

			// Token: 0x04000686 RID: 1670
			public static string SolanDung = "solan_dung";

			// Token: 0x04000687 RID: 1671
			public static string SoluongDung = "soluong_dung";

			// Token: 0x04000688 RID: 1672
			public static string TrangthaiChuyen = "trangthai_chuyen";

			// Token: 0x04000689 RID: 1673
			public static string NgayTao = "ngay_tao";

			// Token: 0x0400068A RID: 1674
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x0400068B RID: 1675
			public static string NgaySua = "ngay_sua";

			// Token: 0x0400068C RID: 1676
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x0400068D RID: 1677
			public static string TileChietkhau = "tile_chietkhau";

			// Token: 0x0400068E RID: 1678
			public static string TienChietkhau = "tien_chietkhau";

			// Token: 0x0400068F RID: 1679
			public static string KieuChietkhau = "kieu_chietkhau";

			// Token: 0x04000690 RID: 1680
			public static string IdGoi = "id_goi";

			// Token: 0x04000691 RID: 1681
			public static string TrongGoi = "trong_goi";

			// Token: 0x04000692 RID: 1682
			public static string KieuBiendong = "kieu_biendong";

			// Token: 0x04000693 RID: 1683
			public static string NguonThanhtoan = "nguon_thanhtoan";

			// Token: 0x04000694 RID: 1684
			public static string IpMaytao = "ip_maytao";

			// Token: 0x04000695 RID: 1685
			public static string IpMaysua = "ip_maysua";

			// Token: 0x04000696 RID: 1686
			public static string TenMaytao = "ten_maytao";

			// Token: 0x04000697 RID: 1687
			public static string TenMaysua = "ten_maysua";

			// Token: 0x04000698 RID: 1688
			public static string DaDung = "da_dung";

			// Token: 0x04000699 RID: 1689
			public static string LydoTiemchung = "lydo_tiemchung";

			// Token: 0x0400069A RID: 1690
			public static string NguoiTiem = "nguoi_tiem";

			// Token: 0x0400069B RID: 1691
			public static string VitriTiem = "vitri_tiem";

			// Token: 0x0400069C RID: 1692
			public static string MuiThu = "mui_thu";

			// Token: 0x0400069D RID: 1693
			public static string NgayhenMuiketiep = "ngayhen_muiketiep";

			// Token: 0x0400069E RID: 1694
			public static string PhanungSautiem = "phanung_sautiem";

			// Token: 0x0400069F RID: 1695
			public static string Xutri = "xutri";

			// Token: 0x040006A0 RID: 1696
			public static string KetluanNguyennhan = "ketluan_nguyennhan";

			// Token: 0x040006A1 RID: 1697
			public static string KetQua = "ket_qua";

			// Token: 0x040006A2 RID: 1698
			public static string NgaySudung = "ngay_sudung";

			// Token: 0x040006A3 RID: 1699
			public static string SoDky = "so_dky";

			// Token: 0x040006A4 RID: 1700
			public static string SoQdinhthau = "so_qdinhthau";

			// Token: 0x040006A5 RID: 1701
			public static string SluongTralai = "sluong_tralai";
		}
	}
}
