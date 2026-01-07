using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000116 RID: 278
	[Serializable]
	public class KcbThanhtoanChitiet : ActiveRecord<KcbThanhtoanChitiet>, IActiveRecord, IRecordBase
	{
		// Token: 0x060025DA RID: 9690 RVA: 0x00091040 File Offset: 0x0008F240
		public KcbThanhtoanChitiet()
		{
			KcbThanhtoanChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060025DB RID: 9691 RVA: 0x0009105F File Offset: 0x0008F25F
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060025DC RID: 9692 RVA: 0x0009106C File Offset: 0x0008F26C
		public KcbThanhtoanChitiet(bool useDatabaseDefaults)
		{
			KcbThanhtoanChitiet.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060025DD RID: 9693 RVA: 0x0009109E File Offset: 0x0008F29E
		public KcbThanhtoanChitiet(object keyID)
		{
			KcbThanhtoanChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060025DE RID: 9694 RVA: 0x000910BE File Offset: 0x0008F2BE
		public KcbThanhtoanChitiet(string columnName, object columnValue)
		{
			KcbThanhtoanChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060025DF RID: 9695 RVA: 0x000910DF File Offset: 0x0008F2DF
		protected static void SetSQLProps()
		{
			KcbThanhtoanChitiet.GetTableSchema();
		}

		// Token: 0x060025E0 RID: 9696 RVA: 0x000910E8 File Offset: 0x0008F2E8
		public static Query CreateQuery()
		{
			return new Query(KcbThanhtoanChitiet.Schema);
		}

		// Token: 0x17000EF9 RID: 3833
		// (get) Token: 0x060025E1 RID: 9697 RVA: 0x00091104 File Offset: 0x0008F304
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

		// Token: 0x060025E2 RID: 9698 RVA: 0x00091130 File Offset: 0x0008F330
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
				tableColumn6.DataType = DbType.Decimal;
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
				TableSchema.TableColumn tableColumn43 = new TableSchema.TableColumn(table);
				tableColumn43.ColumnName = "tyle_tt";
				tableColumn43.DataType = DbType.Decimal;
				tableColumn43.MaxLength = 0;
				tableColumn43.AutoIncrement = false;
				tableColumn43.IsNullable = true;
				tableColumn43.IsPrimaryKey = false;
				tableColumn43.IsForeignKey = false;
				tableColumn43.IsReadOnly = false;
				tableColumn43.DefaultSetting = "";
				tableColumn43.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn43);
				RecordBase<KcbThanhtoanChitiet>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("kcb_thanhtoan_chitiet", table);
			}
		}

		// Token: 0x17000EFA RID: 3834
		// (get) Token: 0x060025E3 RID: 9699 RVA: 0x00092674 File Offset: 0x00090874
		// (set) Token: 0x060025E4 RID: 9700 RVA: 0x00092691 File Offset: 0x00090891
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

		// Token: 0x17000EFB RID: 3835
		// (get) Token: 0x060025E5 RID: 9701 RVA: 0x000926A8 File Offset: 0x000908A8
		// (set) Token: 0x060025E6 RID: 9702 RVA: 0x000926C5 File Offset: 0x000908C5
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

		// Token: 0x17000EFC RID: 3836
		// (get) Token: 0x060025E7 RID: 9703 RVA: 0x000926DC File Offset: 0x000908DC
		// (set) Token: 0x060025E8 RID: 9704 RVA: 0x000926F9 File Offset: 0x000908F9
		[XmlAttribute("MadoituongGia")]
		[Bindable(true)]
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

		// Token: 0x17000EFD RID: 3837
		// (get) Token: 0x060025E9 RID: 9705 RVA: 0x0009270C File Offset: 0x0009090C
		// (set) Token: 0x060025EA RID: 9706 RVA: 0x00092729 File Offset: 0x00090929
		[XmlAttribute("PtramBhytGoc")]
		[Bindable(true)]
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

		// Token: 0x17000EFE RID: 3838
		// (get) Token: 0x060025EB RID: 9707 RVA: 0x00092740 File Offset: 0x00090940
		// (set) Token: 0x060025EC RID: 9708 RVA: 0x0009275D File Offset: 0x0009095D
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

		// Token: 0x17000EFF RID: 3839
		// (get) Token: 0x060025ED RID: 9709 RVA: 0x00092774 File Offset: 0x00090974
		// (set) Token: 0x060025EE RID: 9710 RVA: 0x00092791 File Offset: 0x00090991
		[Bindable(true)]
		[XmlAttribute("SoLuong")]
		public decimal? SoLuong
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbThanhtoanChitiet.Columns.SoLuong);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanChitiet.Columns.SoLuong, value);
			}
		}

		// Token: 0x17000F00 RID: 3840
		// (get) Token: 0x060025EF RID: 9711 RVA: 0x000927A8 File Offset: 0x000909A8
		// (set) Token: 0x060025F0 RID: 9712 RVA: 0x000927C5 File Offset: 0x000909C5
		[Bindable(true)]
		[XmlAttribute("DonGia")]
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

		// Token: 0x17000F01 RID: 3841
		// (get) Token: 0x060025F1 RID: 9713 RVA: 0x000927DC File Offset: 0x000909DC
		// (set) Token: 0x060025F2 RID: 9714 RVA: 0x000927F9 File Offset: 0x000909F9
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

		// Token: 0x17000F02 RID: 3842
		// (get) Token: 0x060025F3 RID: 9715 RVA: 0x00092810 File Offset: 0x00090A10
		// (set) Token: 0x060025F4 RID: 9716 RVA: 0x0009282D File Offset: 0x00090A2D
		[Bindable(true)]
		[XmlAttribute("BhytChitra")]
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

		// Token: 0x17000F03 RID: 3843
		// (get) Token: 0x060025F5 RID: 9717 RVA: 0x00092844 File Offset: 0x00090A44
		// (set) Token: 0x060025F6 RID: 9718 RVA: 0x00092861 File Offset: 0x00090A61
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

		// Token: 0x17000F04 RID: 3844
		// (get) Token: 0x060025F7 RID: 9719 RVA: 0x00092878 File Offset: 0x00090A78
		// (set) Token: 0x060025F8 RID: 9720 RVA: 0x00092895 File Offset: 0x00090A95
		[Bindable(true)]
		[XmlAttribute("TuTuc")]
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

		// Token: 0x17000F05 RID: 3845
		// (get) Token: 0x060025F9 RID: 9721 RVA: 0x000928AC File Offset: 0x00090AAC
		// (set) Token: 0x060025FA RID: 9722 RVA: 0x000928C9 File Offset: 0x00090AC9
		[Bindable(true)]
		[XmlAttribute("IdPhieu")]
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

		// Token: 0x17000F06 RID: 3846
		// (get) Token: 0x060025FB RID: 9723 RVA: 0x000928E0 File Offset: 0x00090AE0
		// (set) Token: 0x060025FC RID: 9724 RVA: 0x000928FD File Offset: 0x00090AFD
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

		// Token: 0x17000F07 RID: 3847
		// (get) Token: 0x060025FD RID: 9725 RVA: 0x00092914 File Offset: 0x00090B14
		// (set) Token: 0x060025FE RID: 9726 RVA: 0x00092931 File Offset: 0x00090B31
		[XmlAttribute("IdDichvu")]
		[Bindable(true)]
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

		// Token: 0x17000F08 RID: 3848
		// (get) Token: 0x060025FF RID: 9727 RVA: 0x00092948 File Offset: 0x00090B48
		// (set) Token: 0x06002600 RID: 9728 RVA: 0x00092965 File Offset: 0x00090B65
		[XmlAttribute("IdChitietdichvu")]
		[Bindable(true)]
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

		// Token: 0x17000F09 RID: 3849
		// (get) Token: 0x06002601 RID: 9729 RVA: 0x0009297C File Offset: 0x00090B7C
		// (set) Token: 0x06002602 RID: 9730 RVA: 0x00092999 File Offset: 0x00090B99
		[Bindable(true)]
		[XmlAttribute("TenChitietdichvu")]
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

		// Token: 0x17000F0A RID: 3850
		// (get) Token: 0x06002603 RID: 9731 RVA: 0x000929AC File Offset: 0x00090BAC
		// (set) Token: 0x06002604 RID: 9732 RVA: 0x000929C9 File Offset: 0x00090BC9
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

		// Token: 0x17000F0B RID: 3851
		// (get) Token: 0x06002605 RID: 9733 RVA: 0x000929DC File Offset: 0x00090BDC
		// (set) Token: 0x06002606 RID: 9734 RVA: 0x000929F9 File Offset: 0x00090BF9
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

		// Token: 0x17000F0C RID: 3852
		// (get) Token: 0x06002607 RID: 9735 RVA: 0x00092A0C File Offset: 0x00090C0C
		// (set) Token: 0x06002608 RID: 9736 RVA: 0x00092A29 File Offset: 0x00090C29
		[XmlAttribute("SttIn")]
		[Bindable(true)]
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

		// Token: 0x17000F0D RID: 3853
		// (get) Token: 0x06002609 RID: 9737 RVA: 0x00092A40 File Offset: 0x00090C40
		// (set) Token: 0x0600260A RID: 9738 RVA: 0x00092A5D File Offset: 0x00090C5D
		[XmlAttribute("IdKhoakcb")]
		[Bindable(true)]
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

		// Token: 0x17000F0E RID: 3854
		// (get) Token: 0x0600260B RID: 9739 RVA: 0x00092A74 File Offset: 0x00090C74
		// (set) Token: 0x0600260C RID: 9740 RVA: 0x00092A91 File Offset: 0x00090C91
		[Bindable(true)]
		[XmlAttribute("IdPhongkham")]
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

		// Token: 0x17000F0F RID: 3855
		// (get) Token: 0x0600260D RID: 9741 RVA: 0x00092AA8 File Offset: 0x00090CA8
		// (set) Token: 0x0600260E RID: 9742 RVA: 0x00092AC5 File Offset: 0x00090CC5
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

		// Token: 0x17000F10 RID: 3856
		// (get) Token: 0x0600260F RID: 9743 RVA: 0x00092ADC File Offset: 0x00090CDC
		// (set) Token: 0x06002610 RID: 9744 RVA: 0x00092AF9 File Offset: 0x00090CF9
		[XmlAttribute("IdLoaithanhtoan")]
		[Bindable(true)]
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

		// Token: 0x17000F11 RID: 3857
		// (get) Token: 0x06002611 RID: 9745 RVA: 0x00092B10 File Offset: 0x00090D10
		// (set) Token: 0x06002612 RID: 9746 RVA: 0x00092B2D File Offset: 0x00090D2D
		[Bindable(true)]
		[XmlAttribute("TenLoaithanhtoan")]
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

		// Token: 0x17000F12 RID: 3858
		// (get) Token: 0x06002613 RID: 9747 RVA: 0x00092B40 File Offset: 0x00090D40
		// (set) Token: 0x06002614 RID: 9748 RVA: 0x00092B5D File Offset: 0x00090D5D
		[XmlAttribute("MaDoituongKcb")]
		[Bindable(true)]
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

		// Token: 0x17000F13 RID: 3859
		// (get) Token: 0x06002615 RID: 9749 RVA: 0x00092B70 File Offset: 0x00090D70
		// (set) Token: 0x06002616 RID: 9750 RVA: 0x00092B8D File Offset: 0x00090D8D
		[XmlAttribute("KieuChietkhau")]
		[Bindable(true)]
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

		// Token: 0x17000F14 RID: 3860
		// (get) Token: 0x06002617 RID: 9751 RVA: 0x00092BA0 File Offset: 0x00090DA0
		// (set) Token: 0x06002618 RID: 9752 RVA: 0x00092BBD File Offset: 0x00090DBD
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

		// Token: 0x17000F15 RID: 3861
		// (get) Token: 0x06002619 RID: 9753 RVA: 0x00092BD4 File Offset: 0x00090DD4
		// (set) Token: 0x0600261A RID: 9754 RVA: 0x00092BF1 File Offset: 0x00090DF1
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

		// Token: 0x17000F16 RID: 3862
		// (get) Token: 0x0600261B RID: 9755 RVA: 0x00092C08 File Offset: 0x00090E08
		// (set) Token: 0x0600261C RID: 9756 RVA: 0x00092C25 File Offset: 0x00090E25
		[XmlAttribute("TrangthaiHuy")]
		[Bindable(true)]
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

		// Token: 0x17000F17 RID: 3863
		// (get) Token: 0x0600261D RID: 9757 RVA: 0x00092C3C File Offset: 0x00090E3C
		// (set) Token: 0x0600261E RID: 9758 RVA: 0x00092C59 File Offset: 0x00090E59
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

		// Token: 0x17000F18 RID: 3864
		// (get) Token: 0x0600261F RID: 9759 RVA: 0x00092C70 File Offset: 0x00090E70
		// (set) Token: 0x06002620 RID: 9760 RVA: 0x00092C8D File Offset: 0x00090E8D
		[XmlAttribute("TrangthaiChuyen")]
		[Bindable(true)]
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

		// Token: 0x17000F19 RID: 3865
		// (get) Token: 0x06002621 RID: 9761 RVA: 0x00092CA4 File Offset: 0x00090EA4
		// (set) Token: 0x06002622 RID: 9762 RVA: 0x00092CC1 File Offset: 0x00090EC1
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

		// Token: 0x17000F1A RID: 3866
		// (get) Token: 0x06002623 RID: 9763 RVA: 0x00092CD8 File Offset: 0x00090ED8
		// (set) Token: 0x06002624 RID: 9764 RVA: 0x00092CF5 File Offset: 0x00090EF5
		[XmlAttribute("NoiTru")]
		[Bindable(true)]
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

		// Token: 0x17000F1B RID: 3867
		// (get) Token: 0x06002625 RID: 9765 RVA: 0x00092D0C File Offset: 0x00090F0C
		// (set) Token: 0x06002626 RID: 9766 RVA: 0x00092D29 File Offset: 0x00090F29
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

		// Token: 0x17000F1C RID: 3868
		// (get) Token: 0x06002627 RID: 9767 RVA: 0x00092D40 File Offset: 0x00090F40
		// (set) Token: 0x06002628 RID: 9768 RVA: 0x00092D5D File Offset: 0x00090F5D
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

		// Token: 0x17000F1D RID: 3869
		// (get) Token: 0x06002629 RID: 9769 RVA: 0x00092D74 File Offset: 0x00090F74
		// (set) Token: 0x0600262A RID: 9770 RVA: 0x00092D91 File Offset: 0x00090F91
		[Bindable(true)]
		[XmlAttribute("IdKham")]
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

		// Token: 0x17000F1E RID: 3870
		// (get) Token: 0x0600262B RID: 9771 RVA: 0x00092DA8 File Offset: 0x00090FA8
		// (set) Token: 0x0600262C RID: 9772 RVA: 0x00092DC5 File Offset: 0x00090FC5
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

		// Token: 0x17000F1F RID: 3871
		// (get) Token: 0x0600262D RID: 9773 RVA: 0x00092DDC File Offset: 0x00090FDC
		// (set) Token: 0x0600262E RID: 9774 RVA: 0x00092DF9 File Offset: 0x00090FF9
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

		// Token: 0x17000F20 RID: 3872
		// (get) Token: 0x0600262F RID: 9775 RVA: 0x00092E10 File Offset: 0x00091010
		// (set) Token: 0x06002630 RID: 9776 RVA: 0x00092E2D File Offset: 0x0009102D
		[Bindable(true)]
		[XmlAttribute("IdLichsuDoituongKcb")]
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

		// Token: 0x17000F21 RID: 3873
		// (get) Token: 0x06002631 RID: 9777 RVA: 0x00092E44 File Offset: 0x00091044
		// (set) Token: 0x06002632 RID: 9778 RVA: 0x00092E61 File Offset: 0x00091061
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

		// Token: 0x17000F22 RID: 3874
		// (get) Token: 0x06002633 RID: 9779 RVA: 0x00092E74 File Offset: 0x00091074
		// (set) Token: 0x06002634 RID: 9780 RVA: 0x00092E91 File Offset: 0x00091091
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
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

		// Token: 0x17000F23 RID: 3875
		// (get) Token: 0x06002635 RID: 9781 RVA: 0x00092EA8 File Offset: 0x000910A8
		// (set) Token: 0x06002636 RID: 9782 RVA: 0x00092EC5 File Offset: 0x000910C5
		[Bindable(true)]
		[XmlAttribute("NguoiTao")]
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

		// Token: 0x17000F24 RID: 3876
		// (get) Token: 0x06002637 RID: 9783 RVA: 0x00092ED8 File Offset: 0x000910D8
		// (set) Token: 0x06002638 RID: 9784 RVA: 0x00092EF5 File Offset: 0x000910F5
		[XmlAttribute("TyleTt")]
		[Bindable(true)]
		public decimal? TyleTt
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbThanhtoanChitiet.Columns.TyleTt);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanChitiet.Columns.TyleTt, value);
			}
		}

		// Token: 0x06002639 RID: 9785 RVA: 0x00092F0C File Offset: 0x0009110C
		public static void Insert(long varIdThanhtoan, string varMadoituongGia, decimal? varPtramBhytGoc, decimal varPtramBhyt, decimal? varSoLuong, decimal varDonGia, decimal varBnhanChitra, decimal varBhytChitra, decimal varPhuThu, byte varTuTuc, int varIdPhieu, int varIdPhieuChitiet, int varIdDichvu, int varIdChitietdichvu, string varTenChitietdichvu, string varTenBhyt, string varDonviTinh, int? varSttIn, int? varIdKhoakcb, short? varIdPhongkham, short? varIdBacsiChidinh, byte varIdLoaithanhtoan, string varTenLoaithanhtoan, string varMaDoituongKcb, string varKieuChietkhau, decimal? varTileChietkhau, decimal? varTienChietkhau, byte? varTrangthaiHuy, byte? varTrangthaiBhyt, byte? varTrangthaiChuyen, byte? varTinhChiphi, byte varNoiTru, int? varIdGoi, byte? varTrongGoi, long? varIdKham, byte? varNguonGoc, long? varIdThanhtoanhuy, long? varIdLichsuDoituongKcb, string varMatheBhyt, DateTime varNgayTao, string varNguoiTao, decimal? varTyleTt)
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
			kcbThanhtoanChitiet.TyleTt = varTyleTt;
			if (HttpContext.Current != null)
			{
				kcbThanhtoanChitiet.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbThanhtoanChitiet.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x0600263A RID: 9786 RVA: 0x000930D8 File Offset: 0x000912D8
		public static void Update(long varIdChitiet, long varIdThanhtoan, string varMadoituongGia, decimal? varPtramBhytGoc, decimal varPtramBhyt, decimal? varSoLuong, decimal varDonGia, decimal varBnhanChitra, decimal varBhytChitra, decimal varPhuThu, byte varTuTuc, int varIdPhieu, int varIdPhieuChitiet, int varIdDichvu, int varIdChitietdichvu, string varTenChitietdichvu, string varTenBhyt, string varDonviTinh, int? varSttIn, int? varIdKhoakcb, short? varIdPhongkham, short? varIdBacsiChidinh, byte varIdLoaithanhtoan, string varTenLoaithanhtoan, string varMaDoituongKcb, string varKieuChietkhau, decimal? varTileChietkhau, decimal? varTienChietkhau, byte? varTrangthaiHuy, byte? varTrangthaiBhyt, byte? varTrangthaiChuyen, byte? varTinhChiphi, byte varNoiTru, int? varIdGoi, byte? varTrongGoi, long? varIdKham, byte? varNguonGoc, long? varIdThanhtoanhuy, long? varIdLichsuDoituongKcb, string varMatheBhyt, DateTime varNgayTao, string varNguoiTao, decimal? varTyleTt)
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
			kcbThanhtoanChitiet.TyleTt = varTyleTt;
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

		// Token: 0x17000F25 RID: 3877
		// (get) Token: 0x0600263B RID: 9787 RVA: 0x000932B4 File Offset: 0x000914B4
		public static TableSchema.TableColumn IdChitietColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[0];
			}
		}

		// Token: 0x17000F26 RID: 3878
		// (get) Token: 0x0600263C RID: 9788 RVA: 0x000932D8 File Offset: 0x000914D8
		public static TableSchema.TableColumn IdThanhtoanColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[1];
			}
		}

		// Token: 0x17000F27 RID: 3879
		// (get) Token: 0x0600263D RID: 9789 RVA: 0x000932FC File Offset: 0x000914FC
		public static TableSchema.TableColumn MadoituongGiaColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[2];
			}
		}

		// Token: 0x17000F28 RID: 3880
		// (get) Token: 0x0600263E RID: 9790 RVA: 0x00093320 File Offset: 0x00091520
		public static TableSchema.TableColumn PtramBhytGocColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[3];
			}
		}

		// Token: 0x17000F29 RID: 3881
		// (get) Token: 0x0600263F RID: 9791 RVA: 0x00093344 File Offset: 0x00091544
		public static TableSchema.TableColumn PtramBhytColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[4];
			}
		}

		// Token: 0x17000F2A RID: 3882
		// (get) Token: 0x06002640 RID: 9792 RVA: 0x00093368 File Offset: 0x00091568
		public static TableSchema.TableColumn SoLuongColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[5];
			}
		}

		// Token: 0x17000F2B RID: 3883
		// (get) Token: 0x06002641 RID: 9793 RVA: 0x0009338C File Offset: 0x0009158C
		public static TableSchema.TableColumn DonGiaColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[6];
			}
		}

		// Token: 0x17000F2C RID: 3884
		// (get) Token: 0x06002642 RID: 9794 RVA: 0x000933B0 File Offset: 0x000915B0
		public static TableSchema.TableColumn BnhanChitraColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[7];
			}
		}

		// Token: 0x17000F2D RID: 3885
		// (get) Token: 0x06002643 RID: 9795 RVA: 0x000933D4 File Offset: 0x000915D4
		public static TableSchema.TableColumn BhytChitraColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[8];
			}
		}

		// Token: 0x17000F2E RID: 3886
		// (get) Token: 0x06002644 RID: 9796 RVA: 0x000933F8 File Offset: 0x000915F8
		public static TableSchema.TableColumn PhuThuColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[9];
			}
		}

		// Token: 0x17000F2F RID: 3887
		// (get) Token: 0x06002645 RID: 9797 RVA: 0x0009341C File Offset: 0x0009161C
		public static TableSchema.TableColumn TuTucColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[10];
			}
		}

		// Token: 0x17000F30 RID: 3888
		// (get) Token: 0x06002646 RID: 9798 RVA: 0x00093440 File Offset: 0x00091640
		public static TableSchema.TableColumn IdPhieuColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[11];
			}
		}

		// Token: 0x17000F31 RID: 3889
		// (get) Token: 0x06002647 RID: 9799 RVA: 0x00093464 File Offset: 0x00091664
		public static TableSchema.TableColumn IdPhieuChitietColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[12];
			}
		}

		// Token: 0x17000F32 RID: 3890
		// (get) Token: 0x06002648 RID: 9800 RVA: 0x00093488 File Offset: 0x00091688
		public static TableSchema.TableColumn IdDichvuColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[13];
			}
		}

		// Token: 0x17000F33 RID: 3891
		// (get) Token: 0x06002649 RID: 9801 RVA: 0x000934AC File Offset: 0x000916AC
		public static TableSchema.TableColumn IdChitietdichvuColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[14];
			}
		}

		// Token: 0x17000F34 RID: 3892
		// (get) Token: 0x0600264A RID: 9802 RVA: 0x000934D0 File Offset: 0x000916D0
		public static TableSchema.TableColumn TenChitietdichvuColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[15];
			}
		}

		// Token: 0x17000F35 RID: 3893
		// (get) Token: 0x0600264B RID: 9803 RVA: 0x000934F4 File Offset: 0x000916F4
		public static TableSchema.TableColumn TenBhytColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[16];
			}
		}

		// Token: 0x17000F36 RID: 3894
		// (get) Token: 0x0600264C RID: 9804 RVA: 0x00093518 File Offset: 0x00091718
		public static TableSchema.TableColumn DonviTinhColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[17];
			}
		}

		// Token: 0x17000F37 RID: 3895
		// (get) Token: 0x0600264D RID: 9805 RVA: 0x0009353C File Offset: 0x0009173C
		public static TableSchema.TableColumn SttInColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[18];
			}
		}

		// Token: 0x17000F38 RID: 3896
		// (get) Token: 0x0600264E RID: 9806 RVA: 0x00093560 File Offset: 0x00091760
		public static TableSchema.TableColumn IdKhoakcbColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[19];
			}
		}

		// Token: 0x17000F39 RID: 3897
		// (get) Token: 0x0600264F RID: 9807 RVA: 0x00093584 File Offset: 0x00091784
		public static TableSchema.TableColumn IdPhongkhamColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[20];
			}
		}

		// Token: 0x17000F3A RID: 3898
		// (get) Token: 0x06002650 RID: 9808 RVA: 0x000935A8 File Offset: 0x000917A8
		public static TableSchema.TableColumn IdBacsiChidinhColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[21];
			}
		}

		// Token: 0x17000F3B RID: 3899
		// (get) Token: 0x06002651 RID: 9809 RVA: 0x000935CC File Offset: 0x000917CC
		public static TableSchema.TableColumn IdLoaithanhtoanColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[22];
			}
		}

		// Token: 0x17000F3C RID: 3900
		// (get) Token: 0x06002652 RID: 9810 RVA: 0x000935F0 File Offset: 0x000917F0
		public static TableSchema.TableColumn TenLoaithanhtoanColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[23];
			}
		}

		// Token: 0x17000F3D RID: 3901
		// (get) Token: 0x06002653 RID: 9811 RVA: 0x00093614 File Offset: 0x00091814
		public static TableSchema.TableColumn MaDoituongKcbColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[24];
			}
		}

		// Token: 0x17000F3E RID: 3902
		// (get) Token: 0x06002654 RID: 9812 RVA: 0x00093638 File Offset: 0x00091838
		public static TableSchema.TableColumn KieuChietkhauColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[25];
			}
		}

		// Token: 0x17000F3F RID: 3903
		// (get) Token: 0x06002655 RID: 9813 RVA: 0x0009365C File Offset: 0x0009185C
		public static TableSchema.TableColumn TileChietkhauColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[26];
			}
		}

		// Token: 0x17000F40 RID: 3904
		// (get) Token: 0x06002656 RID: 9814 RVA: 0x00093680 File Offset: 0x00091880
		public static TableSchema.TableColumn TienChietkhauColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[27];
			}
		}

		// Token: 0x17000F41 RID: 3905
		// (get) Token: 0x06002657 RID: 9815 RVA: 0x000936A4 File Offset: 0x000918A4
		public static TableSchema.TableColumn TrangthaiHuyColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[28];
			}
		}

		// Token: 0x17000F42 RID: 3906
		// (get) Token: 0x06002658 RID: 9816 RVA: 0x000936C8 File Offset: 0x000918C8
		public static TableSchema.TableColumn TrangthaiBhytColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[29];
			}
		}

		// Token: 0x17000F43 RID: 3907
		// (get) Token: 0x06002659 RID: 9817 RVA: 0x000936EC File Offset: 0x000918EC
		public static TableSchema.TableColumn TrangthaiChuyenColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[30];
			}
		}

		// Token: 0x17000F44 RID: 3908
		// (get) Token: 0x0600265A RID: 9818 RVA: 0x00093710 File Offset: 0x00091910
		public static TableSchema.TableColumn TinhChiphiColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[31];
			}
		}

		// Token: 0x17000F45 RID: 3909
		// (get) Token: 0x0600265B RID: 9819 RVA: 0x00093734 File Offset: 0x00091934
		public static TableSchema.TableColumn NoiTruColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[32];
			}
		}

		// Token: 0x17000F46 RID: 3910
		// (get) Token: 0x0600265C RID: 9820 RVA: 0x00093758 File Offset: 0x00091958
		public static TableSchema.TableColumn IdGoiColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[33];
			}
		}

		// Token: 0x17000F47 RID: 3911
		// (get) Token: 0x0600265D RID: 9821 RVA: 0x0009377C File Offset: 0x0009197C
		public static TableSchema.TableColumn TrongGoiColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[34];
			}
		}

		// Token: 0x17000F48 RID: 3912
		// (get) Token: 0x0600265E RID: 9822 RVA: 0x000937A0 File Offset: 0x000919A0
		public static TableSchema.TableColumn IdKhamColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[35];
			}
		}

		// Token: 0x17000F49 RID: 3913
		// (get) Token: 0x0600265F RID: 9823 RVA: 0x000937C4 File Offset: 0x000919C4
		public static TableSchema.TableColumn NguonGocColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[36];
			}
		}

		// Token: 0x17000F4A RID: 3914
		// (get) Token: 0x06002660 RID: 9824 RVA: 0x000937E8 File Offset: 0x000919E8
		public static TableSchema.TableColumn IdThanhtoanhuyColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[37];
			}
		}

		// Token: 0x17000F4B RID: 3915
		// (get) Token: 0x06002661 RID: 9825 RVA: 0x0009380C File Offset: 0x00091A0C
		public static TableSchema.TableColumn IdLichsuDoituongKcbColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[38];
			}
		}

		// Token: 0x17000F4C RID: 3916
		// (get) Token: 0x06002662 RID: 9826 RVA: 0x00093830 File Offset: 0x00091A30
		public static TableSchema.TableColumn MatheBhytColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[39];
			}
		}

		// Token: 0x17000F4D RID: 3917
		// (get) Token: 0x06002663 RID: 9827 RVA: 0x00093854 File Offset: 0x00091A54
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[40];
			}
		}

		// Token: 0x17000F4E RID: 3918
		// (get) Token: 0x06002664 RID: 9828 RVA: 0x00093878 File Offset: 0x00091A78
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[41];
			}
		}

		// Token: 0x17000F4F RID: 3919
		// (get) Token: 0x06002665 RID: 9829 RVA: 0x0009389C File Offset: 0x00091A9C
		public static TableSchema.TableColumn TyleTtColumn
		{
			get
			{
				return KcbThanhtoanChitiet.Schema.Columns[42];
			}
		}

		// Token: 0x06002666 RID: 9830 RVA: 0x000938C0 File Offset: 0x00091AC0
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06002667 RID: 9831 RVA: 0x000938D8 File Offset: 0x00091AD8
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06002668 RID: 9832 RVA: 0x000938F0 File Offset: 0x00091AF0
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06002669 RID: 9833 RVA: 0x000938F8 File Offset: 0x00091AF8
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600266A RID: 9834 RVA: 0x00093901 File Offset: 0x00091B01
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600266B RID: 9835 RVA: 0x0009390A File Offset: 0x00091B0A
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600266C RID: 9836 RVA: 0x00093914 File Offset: 0x00091B14
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x0600266D RID: 9837 RVA: 0x0009392C File Offset: 0x00091B2C
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x0600266E RID: 9838 RVA: 0x00093944 File Offset: 0x00091B44
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x0600266F RID: 9839 RVA: 0x0009395C File Offset: 0x00091B5C
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06002670 RID: 9840 RVA: 0x00093974 File Offset: 0x00091B74
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06002671 RID: 9841 RVA: 0x0009398C File Offset: 0x00091B8C
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06002672 RID: 9842 RVA: 0x000939A3 File Offset: 0x00091BA3
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06002673 RID: 9843 RVA: 0x000939AB File Offset: 0x00091BAB
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06002674 RID: 9844 RVA: 0x000939B3 File Offset: 0x00091BB3
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06002675 RID: 9845 RVA: 0x000939BC File Offset: 0x00091BBC
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06002676 RID: 9846 RVA: 0x000939D4 File Offset: 0x00091BD4
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06002677 RID: 9847 RVA: 0x000939EC File Offset: 0x00091BEC
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06002678 RID: 9848 RVA: 0x00093A04 File Offset: 0x00091C04
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06002679 RID: 9849 RVA: 0x00093A1B File Offset: 0x00091C1B
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x0600267A RID: 9850 RVA: 0x00093A28 File Offset: 0x00091C28
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x0600267B RID: 9851 RVA: 0x00093A40 File Offset: 0x00091C40
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x0600267C RID: 9852 RVA: 0x00093A58 File Offset: 0x00091C58
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x0600267D RID: 9853 RVA: 0x00093A70 File Offset: 0x00091C70
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x0600267E RID: 9854 RVA: 0x00093A88 File Offset: 0x00091C88
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x0600267F RID: 9855 RVA: 0x00093AA0 File Offset: 0x00091CA0
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06002680 RID: 9856 RVA: 0x00093AAC File Offset: 0x00091CAC
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06002681 RID: 9857 RVA: 0x00093AC3 File Offset: 0x00091CC3
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06002682 RID: 9858 RVA: 0x00093ACC File Offset: 0x00091CCC
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06002683 RID: 9859 RVA: 0x00093AD8 File Offset: 0x00091CD8
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06002684 RID: 9860 RVA: 0x00093AEF File Offset: 0x00091CEF
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06002685 RID: 9861 RVA: 0x00093AF7 File Offset: 0x00091CF7
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06002686 RID: 9862 RVA: 0x00093AFF File Offset: 0x00091CFF
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06002687 RID: 9863 RVA: 0x00093B08 File Offset: 0x00091D08
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06002688 RID: 9864 RVA: 0x00093B1F File Offset: 0x00091D1F
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06002689 RID: 9865 RVA: 0x00093B28 File Offset: 0x00091D28
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x0600268A RID: 9866 RVA: 0x00093B3F File Offset: 0x00091D3F
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x0600268B RID: 9867 RVA: 0x00093B48 File Offset: 0x00091D48
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x0600268C RID: 9868 RVA: 0x00093B60 File Offset: 0x00091D60
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x0600268D RID: 9869 RVA: 0x00093B78 File Offset: 0x00091D78
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000117 RID: 279
		public struct Columns
		{
			// Token: 0x0400083B RID: 2107
			public static string IdChitiet = "id_chitiet";

			// Token: 0x0400083C RID: 2108
			public static string IdThanhtoan = "id_thanhtoan";

			// Token: 0x0400083D RID: 2109
			public static string MadoituongGia = "madoituong_gia";

			// Token: 0x0400083E RID: 2110
			public static string PtramBhytGoc = "ptram_bhyt_goc";

			// Token: 0x0400083F RID: 2111
			public static string PtramBhyt = "ptram_bhyt";

			// Token: 0x04000840 RID: 2112
			public static string SoLuong = "so_luong";

			// Token: 0x04000841 RID: 2113
			public static string DonGia = "don_gia";

			// Token: 0x04000842 RID: 2114
			public static string BnhanChitra = "bnhan_chitra";

			// Token: 0x04000843 RID: 2115
			public static string BhytChitra = "bhyt_chitra";

			// Token: 0x04000844 RID: 2116
			public static string PhuThu = "phu_thu";

			// Token: 0x04000845 RID: 2117
			public static string TuTuc = "tu_tuc";

			// Token: 0x04000846 RID: 2118
			public static string IdPhieu = "id_phieu";

			// Token: 0x04000847 RID: 2119
			public static string IdPhieuChitiet = "id_phieu_chitiet";

			// Token: 0x04000848 RID: 2120
			public static string IdDichvu = "id_dichvu";

			// Token: 0x04000849 RID: 2121
			public static string IdChitietdichvu = "id_chitietdichvu";

			// Token: 0x0400084A RID: 2122
			public static string TenChitietdichvu = "ten_chitietdichvu";

			// Token: 0x0400084B RID: 2123
			public static string TenBhyt = "ten_bhyt";

			// Token: 0x0400084C RID: 2124
			public static string DonviTinh = "donvi_tinh";

			// Token: 0x0400084D RID: 2125
			public static string SttIn = "stt_in";

			// Token: 0x0400084E RID: 2126
			public static string IdKhoakcb = "id_khoakcb";

			// Token: 0x0400084F RID: 2127
			public static string IdPhongkham = "id_phongkham";

			// Token: 0x04000850 RID: 2128
			public static string IdBacsiChidinh = "id_bacsi_chidinh";

			// Token: 0x04000851 RID: 2129
			public static string IdLoaithanhtoan = "id_loaithanhtoan";

			// Token: 0x04000852 RID: 2130
			public static string TenLoaithanhtoan = "ten_loaithanhtoan";

			// Token: 0x04000853 RID: 2131
			public static string MaDoituongKcb = "ma_doituong_kcb";

			// Token: 0x04000854 RID: 2132
			public static string KieuChietkhau = "kieu_chietkhau";

			// Token: 0x04000855 RID: 2133
			public static string TileChietkhau = "tile_chietkhau";

			// Token: 0x04000856 RID: 2134
			public static string TienChietkhau = "tien_chietkhau";

			// Token: 0x04000857 RID: 2135
			public static string TrangthaiHuy = "trangthai_huy";

			// Token: 0x04000858 RID: 2136
			public static string TrangthaiBhyt = "trangthai_bhyt";

			// Token: 0x04000859 RID: 2137
			public static string TrangthaiChuyen = "trangthai_chuyen";

			// Token: 0x0400085A RID: 2138
			public static string TinhChiphi = "tinh_chiphi";

			// Token: 0x0400085B RID: 2139
			public static string NoiTru = "noi_tru";

			// Token: 0x0400085C RID: 2140
			public static string IdGoi = "id_goi";

			// Token: 0x0400085D RID: 2141
			public static string TrongGoi = "trong_goi";

			// Token: 0x0400085E RID: 2142
			public static string IdKham = "id_kham";

			// Token: 0x0400085F RID: 2143
			public static string NguonGoc = "nguon_goc";

			// Token: 0x04000860 RID: 2144
			public static string IdThanhtoanhuy = "id_thanhtoanhuy";

			// Token: 0x04000861 RID: 2145
			public static string IdLichsuDoituongKcb = "id_lichsu_doituong_Kcb";

			// Token: 0x04000862 RID: 2146
			public static string MatheBhyt = "mathe_bhyt";

			// Token: 0x04000863 RID: 2147
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000864 RID: 2148
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000865 RID: 2149
			public static string TyleTt = "tyle_tt";
		}
	}
}
