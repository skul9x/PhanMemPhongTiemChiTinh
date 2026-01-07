using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000C3 RID: 195
	[Serializable]
	public class KcbDangkyKcb : ActiveRecord<KcbDangkyKcb>, IActiveRecord, IRecordBase
	{
		// Token: 0x0600192B RID: 6443 RVA: 0x0005F458 File Offset: 0x0005D658
		public KcbDangkyKcb()
		{
			KcbDangkyKcb.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x0600192C RID: 6444 RVA: 0x0005F477 File Offset: 0x0005D677
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x0600192D RID: 6445 RVA: 0x0005F484 File Offset: 0x0005D684
		public KcbDangkyKcb(bool useDatabaseDefaults)
		{
			KcbDangkyKcb.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x0600192E RID: 6446 RVA: 0x0005F4B6 File Offset: 0x0005D6B6
		public KcbDangkyKcb(object keyID)
		{
			KcbDangkyKcb.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x0600192F RID: 6447 RVA: 0x0005F4D6 File Offset: 0x0005D6D6
		public KcbDangkyKcb(string columnName, object columnValue)
		{
			KcbDangkyKcb.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06001930 RID: 6448 RVA: 0x0005F4F7 File Offset: 0x0005D6F7
		protected static void SetSQLProps()
		{
			KcbDangkyKcb.GetTableSchema();
		}

		// Token: 0x06001931 RID: 6449 RVA: 0x0005F500 File Offset: 0x0005D700
		public static Query CreateQuery()
		{
			return new Query(KcbDangkyKcb.Schema);
		}

		// Token: 0x170009CB RID: 2507
		// (get) Token: 0x06001932 RID: 6450 RVA: 0x0005F51C File Offset: 0x0005D71C
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<KcbDangkyKcb>.BaseSchema == null)
				{
					KcbDangkyKcb.SetSQLProps();
				}
				return RecordBase<KcbDangkyKcb>.BaseSchema;
			}
		}

		// Token: 0x06001933 RID: 6451 RVA: 0x0005F548 File Offset: 0x0005D748
		private static void GetTableSchema()
		{
			if (!RecordBase<KcbDangkyKcb>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("kcb_dangky_kcb", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_kham";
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
				tableColumn2.ColumnName = "id_benhnhan";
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
				tableColumn3.ColumnName = "ma_luotkham";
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
				tableColumn4.ColumnName = "madoituong_gia";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 5;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = true;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "don_gia";
				tableColumn5.DataType = DbType.Currency;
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
				tableColumn6.ColumnName = "ptram_bhyt_goc";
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
				tableColumn7.ColumnName = "ptram_bhyt";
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
				tableColumn8.ColumnName = "bhyt_chitra";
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
				tableColumn9.ColumnName = "bnhan_chitra";
				tableColumn9.DataType = DbType.Decimal;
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
				tableColumn10.ColumnName = "ngay_dangky";
				tableColumn10.DataType = DbType.DateTime;
				tableColumn10.MaxLength = 0;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "(getdate())";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "ngay_tiepdon";
				tableColumn11.DataType = DbType.DateTime;
				tableColumn11.MaxLength = 0;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "(getdate())";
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
				tableColumn13.ColumnName = "id_phongkham";
				tableColumn13.DataType = DbType.Int16;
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
				tableColumn14.ColumnName = "id_bacsikham";
				tableColumn14.DataType = DbType.Int16;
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
				tableColumn15.ColumnName = "trangthai_thanhtoan";
				tableColumn15.DataType = DbType.Byte;
				tableColumn15.MaxLength = 0;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = false;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				tableColumn15.DefaultSetting = "((0))";
				tableColumn15.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn15);
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "id_thanhtoan";
				tableColumn16.DataType = DbType.Int64;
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
				tableColumn17.ColumnName = "ngay_thanhtoan";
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
				tableColumn18.ColumnName = "nguoi_thanhtoan";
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
				tableColumn19.ColumnName = "trangthai_in";
				tableColumn19.DataType = DbType.Byte;
				tableColumn19.MaxLength = 0;
				tableColumn19.AutoIncrement = false;
				tableColumn19.IsNullable = true;
				tableColumn19.IsPrimaryKey = false;
				tableColumn19.IsForeignKey = false;
				tableColumn19.IsReadOnly = false;
				tableColumn19.DefaultSetting = "((0))";
				tableColumn19.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn19);
				TableSchema.TableColumn tableColumn20 = new TableSchema.TableColumn(table);
				tableColumn20.ColumnName = "trang_thai";
				tableColumn20.DataType = DbType.Byte;
				tableColumn20.MaxLength = 0;
				tableColumn20.AutoIncrement = false;
				tableColumn20.IsNullable = true;
				tableColumn20.IsPrimaryKey = false;
				tableColumn20.IsForeignKey = false;
				tableColumn20.IsReadOnly = false;
				tableColumn20.DefaultSetting = "((0))";
				tableColumn20.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn20);
				TableSchema.TableColumn tableColumn21 = new TableSchema.TableColumn(table);
				tableColumn21.ColumnName = "trangthai_huy";
				tableColumn21.DataType = DbType.Byte;
				tableColumn21.MaxLength = 0;
				tableColumn21.AutoIncrement = false;
				tableColumn21.IsNullable = true;
				tableColumn21.IsPrimaryKey = false;
				tableColumn21.IsForeignKey = false;
				tableColumn21.IsReadOnly = false;
				tableColumn21.DefaultSetting = "((0))";
				tableColumn21.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn21);
				TableSchema.TableColumn tableColumn22 = new TableSchema.TableColumn(table);
				tableColumn22.ColumnName = "stt_kham";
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
				tableColumn23.ColumnName = "id_dichvu_kcb";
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
				tableColumn24.ColumnName = "ten_dichvu_kcb";
				tableColumn24.DataType = DbType.String;
				tableColumn24.MaxLength = 200;
				tableColumn24.AutoIncrement = false;
				tableColumn24.IsNullable = true;
				tableColumn24.IsPrimaryKey = false;
				tableColumn24.IsForeignKey = false;
				tableColumn24.IsReadOnly = false;
				tableColumn24.DefaultSetting = "";
				tableColumn24.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn24);
				TableSchema.TableColumn tableColumn25 = new TableSchema.TableColumn(table);
				tableColumn25.ColumnName = "noitru";
				tableColumn25.DataType = DbType.Byte;
				tableColumn25.MaxLength = 0;
				tableColumn25.AutoIncrement = false;
				tableColumn25.IsNullable = true;
				tableColumn25.IsPrimaryKey = false;
				tableColumn25.IsForeignKey = false;
				tableColumn25.IsReadOnly = false;
				tableColumn25.DefaultSetting = "((0))";
				tableColumn25.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn25);
				TableSchema.TableColumn tableColumn26 = new TableSchema.TableColumn(table);
				tableColumn26.ColumnName = "ma_khoa_thuchien";
				tableColumn26.DataType = DbType.String;
				tableColumn26.MaxLength = 10;
				tableColumn26.AutoIncrement = false;
				tableColumn26.IsNullable = true;
				tableColumn26.IsPrimaryKey = false;
				tableColumn26.IsForeignKey = false;
				tableColumn26.IsReadOnly = false;
				tableColumn26.DefaultSetting = "";
				tableColumn26.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn26);
				TableSchema.TableColumn tableColumn27 = new TableSchema.TableColumn(table);
				tableColumn27.ColumnName = "tu_tuc";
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
				tableColumn28.ColumnName = "kham_ngoaigio";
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
				tableColumn29.ColumnName = "ma_phong_stt";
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
				tableColumn30.ColumnName = "id_cha";
				tableColumn30.DataType = DbType.Int64;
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
				tableColumn31.ColumnName = "la_phidichvukemtheo";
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
				tableColumn32.ColumnName = "ma_doituongkcb";
				tableColumn32.DataType = DbType.String;
				tableColumn32.MaxLength = 10;
				tableColumn32.AutoIncrement = false;
				tableColumn32.IsNullable = true;
				tableColumn32.IsPrimaryKey = false;
				tableColumn32.IsForeignKey = false;
				tableColumn32.IsReadOnly = false;
				tableColumn32.DefaultSetting = "";
				tableColumn32.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn32);
				TableSchema.TableColumn tableColumn33 = new TableSchema.TableColumn(table);
				tableColumn33.ColumnName = "id_doituongkcb";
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
				tableColumn34.ColumnName = "id_loaidoituongkcb";
				tableColumn34.DataType = DbType.Byte;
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
				tableColumn35.ColumnName = "id_khoakcb";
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
				tableColumn36.ColumnName = "nhom_baocao";
				tableColumn36.DataType = DbType.String;
				tableColumn36.MaxLength = 20;
				tableColumn36.AutoIncrement = false;
				tableColumn36.IsNullable = true;
				tableColumn36.IsPrimaryKey = false;
				tableColumn36.IsForeignKey = false;
				tableColumn36.IsReadOnly = false;
				tableColumn36.DefaultSetting = "";
				tableColumn36.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn36);
				TableSchema.TableColumn tableColumn37 = new TableSchema.TableColumn(table);
				tableColumn37.ColumnName = "nguoi_chuyen";
				tableColumn37.DataType = DbType.String;
				tableColumn37.MaxLength = 30;
				tableColumn37.AutoIncrement = false;
				tableColumn37.IsNullable = true;
				tableColumn37.IsPrimaryKey = false;
				tableColumn37.IsForeignKey = false;
				tableColumn37.IsReadOnly = false;
				tableColumn37.DefaultSetting = "";
				tableColumn37.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn37);
				TableSchema.TableColumn tableColumn38 = new TableSchema.TableColumn(table);
				tableColumn38.ColumnName = "ngay_chuyen";
				tableColumn38.DataType = DbType.DateTime;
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
				tableColumn39.ColumnName = "lydo_chuyen";
				tableColumn39.DataType = DbType.String;
				tableColumn39.MaxLength = 100;
				tableColumn39.AutoIncrement = false;
				tableColumn39.IsNullable = true;
				tableColumn39.IsPrimaryKey = false;
				tableColumn39.IsForeignKey = false;
				tableColumn39.IsReadOnly = false;
				tableColumn39.DefaultSetting = "";
				tableColumn39.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn39);
				TableSchema.TableColumn tableColumn40 = new TableSchema.TableColumn(table);
				tableColumn40.ColumnName = "trangthai_chuyen";
				tableColumn40.DataType = DbType.Byte;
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
				tableColumn41.ColumnName = "id_kieukham";
				tableColumn41.DataType = DbType.Int32;
				tableColumn41.MaxLength = 0;
				tableColumn41.AutoIncrement = false;
				tableColumn41.IsNullable = true;
				tableColumn41.IsPrimaryKey = false;
				tableColumn41.IsForeignKey = false;
				tableColumn41.IsReadOnly = false;
				tableColumn41.DefaultSetting = "";
				tableColumn41.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn41);
				TableSchema.TableColumn tableColumn42 = new TableSchema.TableColumn(table);
				tableColumn42.ColumnName = "tile_chietkhau";
				tableColumn42.DataType = DbType.Decimal;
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
				tableColumn43.ColumnName = "tien_chietkhau";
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
				TableSchema.TableColumn tableColumn44 = new TableSchema.TableColumn(table);
				tableColumn44.ColumnName = "kieu_chietkhau";
				tableColumn44.DataType = DbType.String;
				tableColumn44.MaxLength = 5;
				tableColumn44.AutoIncrement = false;
				tableColumn44.IsNullable = true;
				tableColumn44.IsPrimaryKey = false;
				tableColumn44.IsForeignKey = false;
				tableColumn44.IsReadOnly = false;
				tableColumn44.DefaultSetting = "";
				tableColumn44.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn44);
				TableSchema.TableColumn tableColumn45 = new TableSchema.TableColumn(table);
				tableColumn45.ColumnName = "id_goi";
				tableColumn45.DataType = DbType.Int32;
				tableColumn45.MaxLength = 0;
				tableColumn45.AutoIncrement = false;
				tableColumn45.IsNullable = true;
				tableColumn45.IsPrimaryKey = false;
				tableColumn45.IsForeignKey = false;
				tableColumn45.IsReadOnly = false;
				tableColumn45.DefaultSetting = "";
				tableColumn45.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn45);
				TableSchema.TableColumn tableColumn46 = new TableSchema.TableColumn(table);
				tableColumn46.ColumnName = "trong_goi";
				tableColumn46.DataType = DbType.Byte;
				tableColumn46.MaxLength = 0;
				tableColumn46.AutoIncrement = false;
				tableColumn46.IsNullable = true;
				tableColumn46.IsPrimaryKey = false;
				tableColumn46.IsForeignKey = false;
				tableColumn46.IsReadOnly = false;
				tableColumn46.DefaultSetting = "";
				tableColumn46.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn46);
				TableSchema.TableColumn tableColumn47 = new TableSchema.TableColumn(table);
				tableColumn47.ColumnName = "nguon_thanhtoan";
				tableColumn47.DataType = DbType.Byte;
				tableColumn47.MaxLength = 0;
				tableColumn47.AutoIncrement = false;
				tableColumn47.IsNullable = true;
				tableColumn47.IsPrimaryKey = false;
				tableColumn47.IsForeignKey = false;
				tableColumn47.IsReadOnly = false;
				tableColumn47.DefaultSetting = "";
				tableColumn47.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn47);
				TableSchema.TableColumn tableColumn48 = new TableSchema.TableColumn(table);
				tableColumn48.ColumnName = "nguoi_tao";
				tableColumn48.DataType = DbType.AnsiString;
				tableColumn48.MaxLength = 50;
				tableColumn48.AutoIncrement = false;
				tableColumn48.IsNullable = true;
				tableColumn48.IsPrimaryKey = false;
				tableColumn48.IsForeignKey = false;
				tableColumn48.IsReadOnly = false;
				tableColumn48.DefaultSetting = "";
				tableColumn48.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn48);
				TableSchema.TableColumn tableColumn49 = new TableSchema.TableColumn(table);
				tableColumn49.ColumnName = "ngay_sua";
				tableColumn49.DataType = DbType.DateTime;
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
				tableColumn50.ColumnName = "nguoi_sua";
				tableColumn50.DataType = DbType.String;
				tableColumn50.MaxLength = 50;
				tableColumn50.AutoIncrement = false;
				tableColumn50.IsNullable = true;
				tableColumn50.IsPrimaryKey = false;
				tableColumn50.IsForeignKey = false;
				tableColumn50.IsReadOnly = false;
				tableColumn50.DefaultSetting = "";
				tableColumn50.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn50);
				TableSchema.TableColumn tableColumn51 = new TableSchema.TableColumn(table);
				tableColumn51.ColumnName = "id_lichsu_doituong_Kcb";
				tableColumn51.DataType = DbType.Int64;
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
				tableColumn52.ColumnName = "mathe_bhyt";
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
				tableColumn53.ColumnName = "ip_maytao";
				tableColumn53.DataType = DbType.String;
				tableColumn53.MaxLength = 30;
				tableColumn53.AutoIncrement = false;
				tableColumn53.IsNullable = true;
				tableColumn53.IsPrimaryKey = false;
				tableColumn53.IsForeignKey = false;
				tableColumn53.IsReadOnly = false;
				tableColumn53.DefaultSetting = "";
				tableColumn53.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn53);
				TableSchema.TableColumn tableColumn54 = new TableSchema.TableColumn(table);
				tableColumn54.ColumnName = "ip_maysua";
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
				tableColumn55.ColumnName = "ten_maytao";
				tableColumn55.DataType = DbType.String;
				tableColumn55.MaxLength = 100;
				tableColumn55.AutoIncrement = false;
				tableColumn55.IsNullable = true;
				tableColumn55.IsPrimaryKey = false;
				tableColumn55.IsForeignKey = false;
				tableColumn55.IsReadOnly = false;
				tableColumn55.DefaultSetting = "";
				tableColumn55.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn55);
				TableSchema.TableColumn tableColumn56 = new TableSchema.TableColumn(table);
				tableColumn56.ColumnName = "ten_maysua";
				tableColumn56.DataType = DbType.String;
				tableColumn56.MaxLength = 100;
				tableColumn56.AutoIncrement = false;
				tableColumn56.IsNullable = true;
				tableColumn56.IsPrimaryKey = false;
				tableColumn56.IsForeignKey = false;
				tableColumn56.IsReadOnly = false;
				tableColumn56.DefaultSetting = "";
				tableColumn56.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn56);
				TableSchema.TableColumn tableColumn57 = new TableSchema.TableColumn(table);
				tableColumn57.ColumnName = "dachidinh_cls";
				tableColumn57.DataType = DbType.Byte;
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
				tableColumn58.ColumnName = "dake_donthuoc";
				tableColumn58.DataType = DbType.Byte;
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
				tableColumn59.ColumnName = "tyle_tt";
				tableColumn59.DataType = DbType.Decimal;
				tableColumn59.MaxLength = 0;
				tableColumn59.AutoIncrement = false;
				tableColumn59.IsNullable = true;
				tableColumn59.IsPrimaryKey = false;
				tableColumn59.IsForeignKey = false;
				tableColumn59.IsReadOnly = false;
				tableColumn59.DefaultSetting = "";
				tableColumn59.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn59);
				RecordBase<KcbDangkyKcb>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("kcb_dangky_kcb", table);
			}
		}

		// Token: 0x170009CC RID: 2508
		// (get) Token: 0x06001934 RID: 6452 RVA: 0x00061258 File Offset: 0x0005F458
		// (set) Token: 0x06001935 RID: 6453 RVA: 0x00061275 File Offset: 0x0005F475
		[XmlAttribute("IdKham")]
		[Bindable(true)]
		public long IdKham
		{
			get
			{
				return base.GetColumnValue<long>(KcbDangkyKcb.Columns.IdKham);
			}
			set
			{
				base.SetColumnValue(KcbDangkyKcb.Columns.IdKham, value);
			}
		}

		// Token: 0x170009CD RID: 2509
		// (get) Token: 0x06001936 RID: 6454 RVA: 0x0006128C File Offset: 0x0005F48C
		// (set) Token: 0x06001937 RID: 6455 RVA: 0x000612A9 File Offset: 0x0005F4A9
		[XmlAttribute("IdBenhnhan")]
		[Bindable(true)]
		public long IdBenhnhan
		{
			get
			{
				return base.GetColumnValue<long>(KcbDangkyKcb.Columns.IdBenhnhan);
			}
			set
			{
				base.SetColumnValue(KcbDangkyKcb.Columns.IdBenhnhan, value);
			}
		}

		// Token: 0x170009CE RID: 2510
		// (get) Token: 0x06001938 RID: 6456 RVA: 0x000612C0 File Offset: 0x0005F4C0
		// (set) Token: 0x06001939 RID: 6457 RVA: 0x000612DD File Offset: 0x0005F4DD
		[Bindable(true)]
		[XmlAttribute("MaLuotkham")]
		public string MaLuotkham
		{
			get
			{
				return base.GetColumnValue<string>(KcbDangkyKcb.Columns.MaLuotkham);
			}
			set
			{
				base.SetColumnValue(KcbDangkyKcb.Columns.MaLuotkham, value);
			}
		}

		// Token: 0x170009CF RID: 2511
		// (get) Token: 0x0600193A RID: 6458 RVA: 0x000612F0 File Offset: 0x0005F4F0
		// (set) Token: 0x0600193B RID: 6459 RVA: 0x0006130D File Offset: 0x0005F50D
		[XmlAttribute("MadoituongGia")]
		[Bindable(true)]
		public string MadoituongGia
		{
			get
			{
				return base.GetColumnValue<string>(KcbDangkyKcb.Columns.MadoituongGia);
			}
			set
			{
				base.SetColumnValue(KcbDangkyKcb.Columns.MadoituongGia, value);
			}
		}

		// Token: 0x170009D0 RID: 2512
		// (get) Token: 0x0600193C RID: 6460 RVA: 0x00061320 File Offset: 0x0005F520
		// (set) Token: 0x0600193D RID: 6461 RVA: 0x0006133D File Offset: 0x0005F53D
		[Bindable(true)]
		[XmlAttribute("DonGia")]
		public decimal DonGia
		{
			get
			{
				return base.GetColumnValue<decimal>(KcbDangkyKcb.Columns.DonGia);
			}
			set
			{
				base.SetColumnValue(KcbDangkyKcb.Columns.DonGia, value);
			}
		}

		// Token: 0x170009D1 RID: 2513
		// (get) Token: 0x0600193E RID: 6462 RVA: 0x00061354 File Offset: 0x0005F554
		// (set) Token: 0x0600193F RID: 6463 RVA: 0x00061371 File Offset: 0x0005F571
		[Bindable(true)]
		[XmlAttribute("PtramBhytGoc")]
		public decimal? PtramBhytGoc
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbDangkyKcb.Columns.PtramBhytGoc);
			}
			set
			{
				base.SetColumnValue(KcbDangkyKcb.Columns.PtramBhytGoc, value);
			}
		}

		// Token: 0x170009D2 RID: 2514
		// (get) Token: 0x06001940 RID: 6464 RVA: 0x00061388 File Offset: 0x0005F588
		// (set) Token: 0x06001941 RID: 6465 RVA: 0x000613A5 File Offset: 0x0005F5A5
		[Bindable(true)]
		[XmlAttribute("PtramBhyt")]
		public decimal? PtramBhyt
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbDangkyKcb.Columns.PtramBhyt);
			}
			set
			{
				base.SetColumnValue(KcbDangkyKcb.Columns.PtramBhyt, value);
			}
		}

		// Token: 0x170009D3 RID: 2515
		// (get) Token: 0x06001942 RID: 6466 RVA: 0x000613BC File Offset: 0x0005F5BC
		// (set) Token: 0x06001943 RID: 6467 RVA: 0x000613D9 File Offset: 0x0005F5D9
		[Bindable(true)]
		[XmlAttribute("BhytChitra")]
		public decimal? BhytChitra
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbDangkyKcb.Columns.BhytChitra);
			}
			set
			{
				base.SetColumnValue(KcbDangkyKcb.Columns.BhytChitra, value);
			}
		}

		// Token: 0x170009D4 RID: 2516
		// (get) Token: 0x06001944 RID: 6468 RVA: 0x000613F0 File Offset: 0x0005F5F0
		// (set) Token: 0x06001945 RID: 6469 RVA: 0x0006140D File Offset: 0x0005F60D
		[Bindable(true)]
		[XmlAttribute("BnhanChitra")]
		public decimal? BnhanChitra
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbDangkyKcb.Columns.BnhanChitra);
			}
			set
			{
				base.SetColumnValue(KcbDangkyKcb.Columns.BnhanChitra, value);
			}
		}

		// Token: 0x170009D5 RID: 2517
		// (get) Token: 0x06001946 RID: 6470 RVA: 0x00061424 File Offset: 0x0005F624
		// (set) Token: 0x06001947 RID: 6471 RVA: 0x00061441 File Offset: 0x0005F641
		[XmlAttribute("NgayDangky")]
		[Bindable(true)]
		public DateTime? NgayDangky
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbDangkyKcb.Columns.NgayDangky);
			}
			set
			{
				base.SetColumnValue(KcbDangkyKcb.Columns.NgayDangky, value);
			}
		}

		// Token: 0x170009D6 RID: 2518
		// (get) Token: 0x06001948 RID: 6472 RVA: 0x00061458 File Offset: 0x0005F658
		// (set) Token: 0x06001949 RID: 6473 RVA: 0x00061475 File Offset: 0x0005F675
		[Bindable(true)]
		[XmlAttribute("NgayTiepdon")]
		public DateTime? NgayTiepdon
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbDangkyKcb.Columns.NgayTiepdon);
			}
			set
			{
				base.SetColumnValue(KcbDangkyKcb.Columns.NgayTiepdon, value);
			}
		}

		// Token: 0x170009D7 RID: 2519
		// (get) Token: 0x0600194A RID: 6474 RVA: 0x0006148C File Offset: 0x0005F68C
		// (set) Token: 0x0600194B RID: 6475 RVA: 0x000614A9 File Offset: 0x0005F6A9
		[XmlAttribute("PhuThu")]
		[Bindable(true)]
		public decimal? PhuThu
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbDangkyKcb.Columns.PhuThu);
			}
			set
			{
				base.SetColumnValue(KcbDangkyKcb.Columns.PhuThu, value);
			}
		}

		// Token: 0x170009D8 RID: 2520
		// (get) Token: 0x0600194C RID: 6476 RVA: 0x000614C0 File Offset: 0x0005F6C0
		// (set) Token: 0x0600194D RID: 6477 RVA: 0x000614DD File Offset: 0x0005F6DD
		[XmlAttribute("IdPhongkham")]
		[Bindable(true)]
		public short? IdPhongkham
		{
			get
			{
				return base.GetColumnValue<short?>(KcbDangkyKcb.Columns.IdPhongkham);
			}
			set
			{
				base.SetColumnValue(KcbDangkyKcb.Columns.IdPhongkham, value);
			}
		}

		// Token: 0x170009D9 RID: 2521
		// (get) Token: 0x0600194E RID: 6478 RVA: 0x000614F4 File Offset: 0x0005F6F4
		// (set) Token: 0x0600194F RID: 6479 RVA: 0x00061511 File Offset: 0x0005F711
		[Bindable(true)]
		[XmlAttribute("IdBacsikham")]
		public short? IdBacsikham
		{
			get
			{
				return base.GetColumnValue<short?>(KcbDangkyKcb.Columns.IdBacsikham);
			}
			set
			{
				base.SetColumnValue(KcbDangkyKcb.Columns.IdBacsikham, value);
			}
		}

		// Token: 0x170009DA RID: 2522
		// (get) Token: 0x06001950 RID: 6480 RVA: 0x00061528 File Offset: 0x0005F728
		// (set) Token: 0x06001951 RID: 6481 RVA: 0x00061545 File Offset: 0x0005F745
		[XmlAttribute("TrangthaiThanhtoan")]
		[Bindable(true)]
		public byte TrangthaiThanhtoan
		{
			get
			{
				return base.GetColumnValue<byte>(KcbDangkyKcb.Columns.TrangthaiThanhtoan);
			}
			set
			{
				base.SetColumnValue(KcbDangkyKcb.Columns.TrangthaiThanhtoan, value);
			}
		}

		// Token: 0x170009DB RID: 2523
		// (get) Token: 0x06001952 RID: 6482 RVA: 0x0006155C File Offset: 0x0005F75C
		// (set) Token: 0x06001953 RID: 6483 RVA: 0x00061579 File Offset: 0x0005F779
		[XmlAttribute("IdThanhtoan")]
		[Bindable(true)]
		public long? IdThanhtoan
		{
			get
			{
				return base.GetColumnValue<long?>(KcbDangkyKcb.Columns.IdThanhtoan);
			}
			set
			{
				base.SetColumnValue(KcbDangkyKcb.Columns.IdThanhtoan, value);
			}
		}

		// Token: 0x170009DC RID: 2524
		// (get) Token: 0x06001954 RID: 6484 RVA: 0x00061590 File Offset: 0x0005F790
		// (set) Token: 0x06001955 RID: 6485 RVA: 0x000615AD File Offset: 0x0005F7AD
		[XmlAttribute("NgayThanhtoan")]
		[Bindable(true)]
		public DateTime? NgayThanhtoan
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbDangkyKcb.Columns.NgayThanhtoan);
			}
			set
			{
				base.SetColumnValue(KcbDangkyKcb.Columns.NgayThanhtoan, value);
			}
		}

		// Token: 0x170009DD RID: 2525
		// (get) Token: 0x06001956 RID: 6486 RVA: 0x000615C4 File Offset: 0x0005F7C4
		// (set) Token: 0x06001957 RID: 6487 RVA: 0x000615E1 File Offset: 0x0005F7E1
		[Bindable(true)]
		[XmlAttribute("NguoiThanhtoan")]
		public string NguoiThanhtoan
		{
			get
			{
				return base.GetColumnValue<string>(KcbDangkyKcb.Columns.NguoiThanhtoan);
			}
			set
			{
				base.SetColumnValue(KcbDangkyKcb.Columns.NguoiThanhtoan, value);
			}
		}

		// Token: 0x170009DE RID: 2526
		// (get) Token: 0x06001958 RID: 6488 RVA: 0x000615F4 File Offset: 0x0005F7F4
		// (set) Token: 0x06001959 RID: 6489 RVA: 0x00061611 File Offset: 0x0005F811
		[XmlAttribute("TrangthaiIn")]
		[Bindable(true)]
		public byte? TrangthaiIn
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbDangkyKcb.Columns.TrangthaiIn);
			}
			set
			{
				base.SetColumnValue(KcbDangkyKcb.Columns.TrangthaiIn, value);
			}
		}

		// Token: 0x170009DF RID: 2527
		// (get) Token: 0x0600195A RID: 6490 RVA: 0x00061628 File Offset: 0x0005F828
		// (set) Token: 0x0600195B RID: 6491 RVA: 0x00061645 File Offset: 0x0005F845
		[XmlAttribute("TrangThai")]
		[Bindable(true)]
		public byte? TrangThai
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbDangkyKcb.Columns.TrangThai);
			}
			set
			{
				base.SetColumnValue(KcbDangkyKcb.Columns.TrangThai, value);
			}
		}

		// Token: 0x170009E0 RID: 2528
		// (get) Token: 0x0600195C RID: 6492 RVA: 0x0006165C File Offset: 0x0005F85C
		// (set) Token: 0x0600195D RID: 6493 RVA: 0x00061679 File Offset: 0x0005F879
		[Bindable(true)]
		[XmlAttribute("TrangthaiHuy")]
		public byte? TrangthaiHuy
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbDangkyKcb.Columns.TrangthaiHuy);
			}
			set
			{
				base.SetColumnValue(KcbDangkyKcb.Columns.TrangthaiHuy, value);
			}
		}

		// Token: 0x170009E1 RID: 2529
		// (get) Token: 0x0600195E RID: 6494 RVA: 0x00061690 File Offset: 0x0005F890
		// (set) Token: 0x0600195F RID: 6495 RVA: 0x000616AD File Offset: 0x0005F8AD
		[XmlAttribute("SttKham")]
		[Bindable(true)]
		public short? SttKham
		{
			get
			{
				return base.GetColumnValue<short?>(KcbDangkyKcb.Columns.SttKham);
			}
			set
			{
				base.SetColumnValue(KcbDangkyKcb.Columns.SttKham, value);
			}
		}

		// Token: 0x170009E2 RID: 2530
		// (get) Token: 0x06001960 RID: 6496 RVA: 0x000616C4 File Offset: 0x0005F8C4
		// (set) Token: 0x06001961 RID: 6497 RVA: 0x000616E1 File Offset: 0x0005F8E1
		[XmlAttribute("IdDichvuKcb")]
		[Bindable(true)]
		public short? IdDichvuKcb
		{
			get
			{
				return base.GetColumnValue<short?>(KcbDangkyKcb.Columns.IdDichvuKcb);
			}
			set
			{
				base.SetColumnValue(KcbDangkyKcb.Columns.IdDichvuKcb, value);
			}
		}

		// Token: 0x170009E3 RID: 2531
		// (get) Token: 0x06001962 RID: 6498 RVA: 0x000616F8 File Offset: 0x0005F8F8
		// (set) Token: 0x06001963 RID: 6499 RVA: 0x00061715 File Offset: 0x0005F915
		[Bindable(true)]
		[XmlAttribute("TenDichvuKcb")]
		public string TenDichvuKcb
		{
			get
			{
				return base.GetColumnValue<string>(KcbDangkyKcb.Columns.TenDichvuKcb);
			}
			set
			{
				base.SetColumnValue(KcbDangkyKcb.Columns.TenDichvuKcb, value);
			}
		}

		// Token: 0x170009E4 RID: 2532
		// (get) Token: 0x06001964 RID: 6500 RVA: 0x00061728 File Offset: 0x0005F928
		// (set) Token: 0x06001965 RID: 6501 RVA: 0x00061745 File Offset: 0x0005F945
		[Bindable(true)]
		[XmlAttribute("Noitru")]
		public byte? Noitru
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbDangkyKcb.Columns.Noitru);
			}
			set
			{
				base.SetColumnValue(KcbDangkyKcb.Columns.Noitru, value);
			}
		}

		// Token: 0x170009E5 RID: 2533
		// (get) Token: 0x06001966 RID: 6502 RVA: 0x0006175C File Offset: 0x0005F95C
		// (set) Token: 0x06001967 RID: 6503 RVA: 0x00061779 File Offset: 0x0005F979
		[XmlAttribute("MaKhoaThuchien")]
		[Bindable(true)]
		public string MaKhoaThuchien
		{
			get
			{
				return base.GetColumnValue<string>(KcbDangkyKcb.Columns.MaKhoaThuchien);
			}
			set
			{
				base.SetColumnValue(KcbDangkyKcb.Columns.MaKhoaThuchien, value);
			}
		}

		// Token: 0x170009E6 RID: 2534
		// (get) Token: 0x06001968 RID: 6504 RVA: 0x0006178C File Offset: 0x0005F98C
		// (set) Token: 0x06001969 RID: 6505 RVA: 0x000617A9 File Offset: 0x0005F9A9
		[Bindable(true)]
		[XmlAttribute("TuTuc")]
		public byte? TuTuc
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbDangkyKcb.Columns.TuTuc);
			}
			set
			{
				base.SetColumnValue(KcbDangkyKcb.Columns.TuTuc, value);
			}
		}

		// Token: 0x170009E7 RID: 2535
		// (get) Token: 0x0600196A RID: 6506 RVA: 0x000617C0 File Offset: 0x0005F9C0
		// (set) Token: 0x0600196B RID: 6507 RVA: 0x000617DD File Offset: 0x0005F9DD
		[XmlAttribute("KhamNgoaigio")]
		[Bindable(true)]
		public byte? KhamNgoaigio
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbDangkyKcb.Columns.KhamNgoaigio);
			}
			set
			{
				base.SetColumnValue(KcbDangkyKcb.Columns.KhamNgoaigio, value);
			}
		}

		// Token: 0x170009E8 RID: 2536
		// (get) Token: 0x0600196C RID: 6508 RVA: 0x000617F4 File Offset: 0x0005F9F4
		// (set) Token: 0x0600196D RID: 6509 RVA: 0x00061811 File Offset: 0x0005FA11
		[Bindable(true)]
		[XmlAttribute("MaPhongStt")]
		public string MaPhongStt
		{
			get
			{
				return base.GetColumnValue<string>(KcbDangkyKcb.Columns.MaPhongStt);
			}
			set
			{
				base.SetColumnValue(KcbDangkyKcb.Columns.MaPhongStt, value);
			}
		}

		// Token: 0x170009E9 RID: 2537
		// (get) Token: 0x0600196E RID: 6510 RVA: 0x00061824 File Offset: 0x0005FA24
		// (set) Token: 0x0600196F RID: 6511 RVA: 0x00061841 File Offset: 0x0005FA41
		[XmlAttribute("IdCha")]
		[Bindable(true)]
		public long? IdCha
		{
			get
			{
				return base.GetColumnValue<long?>(KcbDangkyKcb.Columns.IdCha);
			}
			set
			{
				base.SetColumnValue(KcbDangkyKcb.Columns.IdCha, value);
			}
		}

		// Token: 0x170009EA RID: 2538
		// (get) Token: 0x06001970 RID: 6512 RVA: 0x00061858 File Offset: 0x0005FA58
		// (set) Token: 0x06001971 RID: 6513 RVA: 0x00061875 File Offset: 0x0005FA75
		[Bindable(true)]
		[XmlAttribute("LaPhidichvukemtheo")]
		public byte? LaPhidichvukemtheo
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbDangkyKcb.Columns.LaPhidichvukemtheo);
			}
			set
			{
				base.SetColumnValue(KcbDangkyKcb.Columns.LaPhidichvukemtheo, value);
			}
		}

		// Token: 0x170009EB RID: 2539
		// (get) Token: 0x06001972 RID: 6514 RVA: 0x0006188C File Offset: 0x0005FA8C
		// (set) Token: 0x06001973 RID: 6515 RVA: 0x000618A9 File Offset: 0x0005FAA9
		[XmlAttribute("MaDoituongkcb")]
		[Bindable(true)]
		public string MaDoituongkcb
		{
			get
			{
				return base.GetColumnValue<string>(KcbDangkyKcb.Columns.MaDoituongkcb);
			}
			set
			{
				base.SetColumnValue(KcbDangkyKcb.Columns.MaDoituongkcb, value);
			}
		}

		// Token: 0x170009EC RID: 2540
		// (get) Token: 0x06001974 RID: 6516 RVA: 0x000618BC File Offset: 0x0005FABC
		// (set) Token: 0x06001975 RID: 6517 RVA: 0x000618D9 File Offset: 0x0005FAD9
		[Bindable(true)]
		[XmlAttribute("IdDoituongkcb")]
		public short? IdDoituongkcb
		{
			get
			{
				return base.GetColumnValue<short?>(KcbDangkyKcb.Columns.IdDoituongkcb);
			}
			set
			{
				base.SetColumnValue(KcbDangkyKcb.Columns.IdDoituongkcb, value);
			}
		}

		// Token: 0x170009ED RID: 2541
		// (get) Token: 0x06001976 RID: 6518 RVA: 0x000618F0 File Offset: 0x0005FAF0
		// (set) Token: 0x06001977 RID: 6519 RVA: 0x0006190D File Offset: 0x0005FB0D
		[Bindable(true)]
		[XmlAttribute("IdLoaidoituongkcb")]
		public byte? IdLoaidoituongkcb
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbDangkyKcb.Columns.IdLoaidoituongkcb);
			}
			set
			{
				base.SetColumnValue(KcbDangkyKcb.Columns.IdLoaidoituongkcb, value);
			}
		}

		// Token: 0x170009EE RID: 2542
		// (get) Token: 0x06001978 RID: 6520 RVA: 0x00061924 File Offset: 0x0005FB24
		// (set) Token: 0x06001979 RID: 6521 RVA: 0x00061941 File Offset: 0x0005FB41
		[XmlAttribute("IdKhoakcb")]
		[Bindable(true)]
		public short? IdKhoakcb
		{
			get
			{
				return base.GetColumnValue<short?>(KcbDangkyKcb.Columns.IdKhoakcb);
			}
			set
			{
				base.SetColumnValue(KcbDangkyKcb.Columns.IdKhoakcb, value);
			}
		}

		// Token: 0x170009EF RID: 2543
		// (get) Token: 0x0600197A RID: 6522 RVA: 0x00061958 File Offset: 0x0005FB58
		// (set) Token: 0x0600197B RID: 6523 RVA: 0x00061975 File Offset: 0x0005FB75
		[XmlAttribute("NhomBaocao")]
		[Bindable(true)]
		public string NhomBaocao
		{
			get
			{
				return base.GetColumnValue<string>(KcbDangkyKcb.Columns.NhomBaocao);
			}
			set
			{
				base.SetColumnValue(KcbDangkyKcb.Columns.NhomBaocao, value);
			}
		}

		// Token: 0x170009F0 RID: 2544
		// (get) Token: 0x0600197C RID: 6524 RVA: 0x00061988 File Offset: 0x0005FB88
		// (set) Token: 0x0600197D RID: 6525 RVA: 0x000619A5 File Offset: 0x0005FBA5
		[Bindable(true)]
		[XmlAttribute("NguoiChuyen")]
		public string NguoiChuyen
		{
			get
			{
				return base.GetColumnValue<string>(KcbDangkyKcb.Columns.NguoiChuyen);
			}
			set
			{
				base.SetColumnValue(KcbDangkyKcb.Columns.NguoiChuyen, value);
			}
		}

		// Token: 0x170009F1 RID: 2545
		// (get) Token: 0x0600197E RID: 6526 RVA: 0x000619B8 File Offset: 0x0005FBB8
		// (set) Token: 0x0600197F RID: 6527 RVA: 0x000619D5 File Offset: 0x0005FBD5
		[XmlAttribute("NgayChuyen")]
		[Bindable(true)]
		public DateTime? NgayChuyen
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbDangkyKcb.Columns.NgayChuyen);
			}
			set
			{
				base.SetColumnValue(KcbDangkyKcb.Columns.NgayChuyen, value);
			}
		}

		// Token: 0x170009F2 RID: 2546
		// (get) Token: 0x06001980 RID: 6528 RVA: 0x000619EC File Offset: 0x0005FBEC
		// (set) Token: 0x06001981 RID: 6529 RVA: 0x00061A09 File Offset: 0x0005FC09
		[XmlAttribute("LydoChuyen")]
		[Bindable(true)]
		public string LydoChuyen
		{
			get
			{
				return base.GetColumnValue<string>(KcbDangkyKcb.Columns.LydoChuyen);
			}
			set
			{
				base.SetColumnValue(KcbDangkyKcb.Columns.LydoChuyen, value);
			}
		}

		// Token: 0x170009F3 RID: 2547
		// (get) Token: 0x06001982 RID: 6530 RVA: 0x00061A1C File Offset: 0x0005FC1C
		// (set) Token: 0x06001983 RID: 6531 RVA: 0x00061A39 File Offset: 0x0005FC39
		[XmlAttribute("TrangthaiChuyen")]
		[Bindable(true)]
		public byte? TrangthaiChuyen
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbDangkyKcb.Columns.TrangthaiChuyen);
			}
			set
			{
				base.SetColumnValue(KcbDangkyKcb.Columns.TrangthaiChuyen, value);
			}
		}

		// Token: 0x170009F4 RID: 2548
		// (get) Token: 0x06001984 RID: 6532 RVA: 0x00061A50 File Offset: 0x0005FC50
		// (set) Token: 0x06001985 RID: 6533 RVA: 0x00061A6D File Offset: 0x0005FC6D
		[XmlAttribute("IdKieukham")]
		[Bindable(true)]
		public int? IdKieukham
		{
			get
			{
				return base.GetColumnValue<int?>(KcbDangkyKcb.Columns.IdKieukham);
			}
			set
			{
				base.SetColumnValue(KcbDangkyKcb.Columns.IdKieukham, value);
			}
		}

		// Token: 0x170009F5 RID: 2549
		// (get) Token: 0x06001986 RID: 6534 RVA: 0x00061A84 File Offset: 0x0005FC84
		// (set) Token: 0x06001987 RID: 6535 RVA: 0x00061AA1 File Offset: 0x0005FCA1
		[Bindable(true)]
		[XmlAttribute("TileChietkhau")]
		public decimal? TileChietkhau
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbDangkyKcb.Columns.TileChietkhau);
			}
			set
			{
				base.SetColumnValue(KcbDangkyKcb.Columns.TileChietkhau, value);
			}
		}

		// Token: 0x170009F6 RID: 2550
		// (get) Token: 0x06001988 RID: 6536 RVA: 0x00061AB8 File Offset: 0x0005FCB8
		// (set) Token: 0x06001989 RID: 6537 RVA: 0x00061AD5 File Offset: 0x0005FCD5
		[Bindable(true)]
		[XmlAttribute("TienChietkhau")]
		public decimal? TienChietkhau
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbDangkyKcb.Columns.TienChietkhau);
			}
			set
			{
				base.SetColumnValue(KcbDangkyKcb.Columns.TienChietkhau, value);
			}
		}

		// Token: 0x170009F7 RID: 2551
		// (get) Token: 0x0600198A RID: 6538 RVA: 0x00061AEC File Offset: 0x0005FCEC
		// (set) Token: 0x0600198B RID: 6539 RVA: 0x00061B09 File Offset: 0x0005FD09
		[XmlAttribute("KieuChietkhau")]
		[Bindable(true)]
		public string KieuChietkhau
		{
			get
			{
				return base.GetColumnValue<string>(KcbDangkyKcb.Columns.KieuChietkhau);
			}
			set
			{
				base.SetColumnValue(KcbDangkyKcb.Columns.KieuChietkhau, value);
			}
		}

		// Token: 0x170009F8 RID: 2552
		// (get) Token: 0x0600198C RID: 6540 RVA: 0x00061B1C File Offset: 0x0005FD1C
		// (set) Token: 0x0600198D RID: 6541 RVA: 0x00061B39 File Offset: 0x0005FD39
		[XmlAttribute("IdGoi")]
		[Bindable(true)]
		public int? IdGoi
		{
			get
			{
				return base.GetColumnValue<int?>(KcbDangkyKcb.Columns.IdGoi);
			}
			set
			{
				base.SetColumnValue(KcbDangkyKcb.Columns.IdGoi, value);
			}
		}

		// Token: 0x170009F9 RID: 2553
		// (get) Token: 0x0600198E RID: 6542 RVA: 0x00061B50 File Offset: 0x0005FD50
		// (set) Token: 0x0600198F RID: 6543 RVA: 0x00061B6D File Offset: 0x0005FD6D
		[Bindable(true)]
		[XmlAttribute("TrongGoi")]
		public byte? TrongGoi
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbDangkyKcb.Columns.TrongGoi);
			}
			set
			{
				base.SetColumnValue(KcbDangkyKcb.Columns.TrongGoi, value);
			}
		}

		// Token: 0x170009FA RID: 2554
		// (get) Token: 0x06001990 RID: 6544 RVA: 0x00061B84 File Offset: 0x0005FD84
		// (set) Token: 0x06001991 RID: 6545 RVA: 0x00061BA1 File Offset: 0x0005FDA1
		[XmlAttribute("NguonThanhtoan")]
		[Bindable(true)]
		public byte? NguonThanhtoan
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbDangkyKcb.Columns.NguonThanhtoan);
			}
			set
			{
				base.SetColumnValue(KcbDangkyKcb.Columns.NguonThanhtoan, value);
			}
		}

		// Token: 0x170009FB RID: 2555
		// (get) Token: 0x06001992 RID: 6546 RVA: 0x00061BB8 File Offset: 0x0005FDB8
		// (set) Token: 0x06001993 RID: 6547 RVA: 0x00061BD5 File Offset: 0x0005FDD5
		[Bindable(true)]
		[XmlAttribute("NguoiTao")]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(KcbDangkyKcb.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(KcbDangkyKcb.Columns.NguoiTao, value);
			}
		}

		// Token: 0x170009FC RID: 2556
		// (get) Token: 0x06001994 RID: 6548 RVA: 0x00061BE8 File Offset: 0x0005FDE8
		// (set) Token: 0x06001995 RID: 6549 RVA: 0x00061C05 File Offset: 0x0005FE05
		[XmlAttribute("NgaySua")]
		[Bindable(true)]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbDangkyKcb.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(KcbDangkyKcb.Columns.NgaySua, value);
			}
		}

		// Token: 0x170009FD RID: 2557
		// (get) Token: 0x06001996 RID: 6550 RVA: 0x00061C1C File Offset: 0x0005FE1C
		// (set) Token: 0x06001997 RID: 6551 RVA: 0x00061C39 File Offset: 0x0005FE39
		[Bindable(true)]
		[XmlAttribute("NguoiSua")]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(KcbDangkyKcb.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(KcbDangkyKcb.Columns.NguoiSua, value);
			}
		}

		// Token: 0x170009FE RID: 2558
		// (get) Token: 0x06001998 RID: 6552 RVA: 0x00061C4C File Offset: 0x0005FE4C
		// (set) Token: 0x06001999 RID: 6553 RVA: 0x00061C69 File Offset: 0x0005FE69
		[Bindable(true)]
		[XmlAttribute("IdLichsuDoituongKcb")]
		public long? IdLichsuDoituongKcb
		{
			get
			{
				return base.GetColumnValue<long?>(KcbDangkyKcb.Columns.IdLichsuDoituongKcb);
			}
			set
			{
				base.SetColumnValue(KcbDangkyKcb.Columns.IdLichsuDoituongKcb, value);
			}
		}

		// Token: 0x170009FF RID: 2559
		// (get) Token: 0x0600199A RID: 6554 RVA: 0x00061C80 File Offset: 0x0005FE80
		// (set) Token: 0x0600199B RID: 6555 RVA: 0x00061C9D File Offset: 0x0005FE9D
		[Bindable(true)]
		[XmlAttribute("MatheBhyt")]
		public string MatheBhyt
		{
			get
			{
				return base.GetColumnValue<string>(KcbDangkyKcb.Columns.MatheBhyt);
			}
			set
			{
				base.SetColumnValue(KcbDangkyKcb.Columns.MatheBhyt, value);
			}
		}

		// Token: 0x17000A00 RID: 2560
		// (get) Token: 0x0600199C RID: 6556 RVA: 0x00061CB0 File Offset: 0x0005FEB0
		// (set) Token: 0x0600199D RID: 6557 RVA: 0x00061CCD File Offset: 0x0005FECD
		[Bindable(true)]
		[XmlAttribute("IpMaytao")]
		public string IpMaytao
		{
			get
			{
				return base.GetColumnValue<string>(KcbDangkyKcb.Columns.IpMaytao);
			}
			set
			{
				base.SetColumnValue(KcbDangkyKcb.Columns.IpMaytao, value);
			}
		}

		// Token: 0x17000A01 RID: 2561
		// (get) Token: 0x0600199E RID: 6558 RVA: 0x00061CE0 File Offset: 0x0005FEE0
		// (set) Token: 0x0600199F RID: 6559 RVA: 0x00061CFD File Offset: 0x0005FEFD
		[XmlAttribute("IpMaysua")]
		[Bindable(true)]
		public string IpMaysua
		{
			get
			{
				return base.GetColumnValue<string>(KcbDangkyKcb.Columns.IpMaysua);
			}
			set
			{
				base.SetColumnValue(KcbDangkyKcb.Columns.IpMaysua, value);
			}
		}

		// Token: 0x17000A02 RID: 2562
		// (get) Token: 0x060019A0 RID: 6560 RVA: 0x00061D10 File Offset: 0x0005FF10
		// (set) Token: 0x060019A1 RID: 6561 RVA: 0x00061D2D File Offset: 0x0005FF2D
		[XmlAttribute("TenMaytao")]
		[Bindable(true)]
		public string TenMaytao
		{
			get
			{
				return base.GetColumnValue<string>(KcbDangkyKcb.Columns.TenMaytao);
			}
			set
			{
				base.SetColumnValue(KcbDangkyKcb.Columns.TenMaytao, value);
			}
		}

		// Token: 0x17000A03 RID: 2563
		// (get) Token: 0x060019A2 RID: 6562 RVA: 0x00061D40 File Offset: 0x0005FF40
		// (set) Token: 0x060019A3 RID: 6563 RVA: 0x00061D5D File Offset: 0x0005FF5D
		[XmlAttribute("TenMaysua")]
		[Bindable(true)]
		public string TenMaysua
		{
			get
			{
				return base.GetColumnValue<string>(KcbDangkyKcb.Columns.TenMaysua);
			}
			set
			{
				base.SetColumnValue(KcbDangkyKcb.Columns.TenMaysua, value);
			}
		}

		// Token: 0x17000A04 RID: 2564
		// (get) Token: 0x060019A4 RID: 6564 RVA: 0x00061D70 File Offset: 0x0005FF70
		// (set) Token: 0x060019A5 RID: 6565 RVA: 0x00061D8D File Offset: 0x0005FF8D
		[Bindable(true)]
		[XmlAttribute("DachidinhCls")]
		public byte? DachidinhCls
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbDangkyKcb.Columns.DachidinhCls);
			}
			set
			{
				base.SetColumnValue(KcbDangkyKcb.Columns.DachidinhCls, value);
			}
		}

		// Token: 0x17000A05 RID: 2565
		// (get) Token: 0x060019A6 RID: 6566 RVA: 0x00061DA4 File Offset: 0x0005FFA4
		// (set) Token: 0x060019A7 RID: 6567 RVA: 0x00061DC1 File Offset: 0x0005FFC1
		[Bindable(true)]
		[XmlAttribute("DakeDonthuoc")]
		public byte? DakeDonthuoc
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbDangkyKcb.Columns.DakeDonthuoc);
			}
			set
			{
				base.SetColumnValue(KcbDangkyKcb.Columns.DakeDonthuoc, value);
			}
		}

		// Token: 0x17000A06 RID: 2566
		// (get) Token: 0x060019A8 RID: 6568 RVA: 0x00061DD8 File Offset: 0x0005FFD8
		// (set) Token: 0x060019A9 RID: 6569 RVA: 0x00061DF5 File Offset: 0x0005FFF5
		[XmlAttribute("TyleTt")]
		[Bindable(true)]
		public decimal? TyleTt
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbDangkyKcb.Columns.TyleTt);
			}
			set
			{
				base.SetColumnValue(KcbDangkyKcb.Columns.TyleTt, value);
			}
		}

		// Token: 0x060019AA RID: 6570 RVA: 0x00061E0C File Offset: 0x0006000C
		public static void Insert(long varIdBenhnhan, string varMaLuotkham, string varMadoituongGia, decimal varDonGia, decimal? varPtramBhytGoc, decimal? varPtramBhyt, decimal? varBhytChitra, decimal? varBnhanChitra, DateTime? varNgayDangky, DateTime? varNgayTiepdon, decimal? varPhuThu, short? varIdPhongkham, short? varIdBacsikham, byte varTrangthaiThanhtoan, long? varIdThanhtoan, DateTime? varNgayThanhtoan, string varNguoiThanhtoan, byte? varTrangthaiIn, byte? varTrangThai, byte? varTrangthaiHuy, short? varSttKham, short? varIdDichvuKcb, string varTenDichvuKcb, byte? varNoitru, string varMaKhoaThuchien, byte? varTuTuc, byte? varKhamNgoaigio, string varMaPhongStt, long? varIdCha, byte? varLaPhidichvukemtheo, string varMaDoituongkcb, short? varIdDoituongkcb, byte? varIdLoaidoituongkcb, short? varIdKhoakcb, string varNhomBaocao, string varNguoiChuyen, DateTime? varNgayChuyen, string varLydoChuyen, byte? varTrangthaiChuyen, int? varIdKieukham, decimal? varTileChietkhau, decimal? varTienChietkhau, string varKieuChietkhau, int? varIdGoi, byte? varTrongGoi, byte? varNguonThanhtoan, string varNguoiTao, DateTime? varNgaySua, string varNguoiSua, long? varIdLichsuDoituongKcb, string varMatheBhyt, string varIpMaytao, string varIpMaysua, string varTenMaytao, string varTenMaysua, byte? varDachidinhCls, byte? varDakeDonthuoc, decimal? varTyleTt)
		{
			KcbDangkyKcb kcbDangkyKcb = new KcbDangkyKcb();
			kcbDangkyKcb.IdBenhnhan = varIdBenhnhan;
			kcbDangkyKcb.MaLuotkham = varMaLuotkham;
			kcbDangkyKcb.MadoituongGia = varMadoituongGia;
			kcbDangkyKcb.DonGia = varDonGia;
			kcbDangkyKcb.PtramBhytGoc = varPtramBhytGoc;
			kcbDangkyKcb.PtramBhyt = varPtramBhyt;
			kcbDangkyKcb.BhytChitra = varBhytChitra;
			kcbDangkyKcb.BnhanChitra = varBnhanChitra;
			kcbDangkyKcb.NgayDangky = varNgayDangky;
			kcbDangkyKcb.NgayTiepdon = varNgayTiepdon;
			kcbDangkyKcb.PhuThu = varPhuThu;
			kcbDangkyKcb.IdPhongkham = varIdPhongkham;
			kcbDangkyKcb.IdBacsikham = varIdBacsikham;
			kcbDangkyKcb.TrangthaiThanhtoan = varTrangthaiThanhtoan;
			kcbDangkyKcb.IdThanhtoan = varIdThanhtoan;
			kcbDangkyKcb.NgayThanhtoan = varNgayThanhtoan;
			kcbDangkyKcb.NguoiThanhtoan = varNguoiThanhtoan;
			kcbDangkyKcb.TrangthaiIn = varTrangthaiIn;
			kcbDangkyKcb.TrangThai = varTrangThai;
			kcbDangkyKcb.TrangthaiHuy = varTrangthaiHuy;
			kcbDangkyKcb.SttKham = varSttKham;
			kcbDangkyKcb.IdDichvuKcb = varIdDichvuKcb;
			kcbDangkyKcb.TenDichvuKcb = varTenDichvuKcb;
			kcbDangkyKcb.Noitru = varNoitru;
			kcbDangkyKcb.MaKhoaThuchien = varMaKhoaThuchien;
			kcbDangkyKcb.TuTuc = varTuTuc;
			kcbDangkyKcb.KhamNgoaigio = varKhamNgoaigio;
			kcbDangkyKcb.MaPhongStt = varMaPhongStt;
			kcbDangkyKcb.IdCha = varIdCha;
			kcbDangkyKcb.LaPhidichvukemtheo = varLaPhidichvukemtheo;
			kcbDangkyKcb.MaDoituongkcb = varMaDoituongkcb;
			kcbDangkyKcb.IdDoituongkcb = varIdDoituongkcb;
			kcbDangkyKcb.IdLoaidoituongkcb = varIdLoaidoituongkcb;
			kcbDangkyKcb.IdKhoakcb = varIdKhoakcb;
			kcbDangkyKcb.NhomBaocao = varNhomBaocao;
			kcbDangkyKcb.NguoiChuyen = varNguoiChuyen;
			kcbDangkyKcb.NgayChuyen = varNgayChuyen;
			kcbDangkyKcb.LydoChuyen = varLydoChuyen;
			kcbDangkyKcb.TrangthaiChuyen = varTrangthaiChuyen;
			kcbDangkyKcb.IdKieukham = varIdKieukham;
			kcbDangkyKcb.TileChietkhau = varTileChietkhau;
			kcbDangkyKcb.TienChietkhau = varTienChietkhau;
			kcbDangkyKcb.KieuChietkhau = varKieuChietkhau;
			kcbDangkyKcb.IdGoi = varIdGoi;
			kcbDangkyKcb.TrongGoi = varTrongGoi;
			kcbDangkyKcb.NguonThanhtoan = varNguonThanhtoan;
			kcbDangkyKcb.NguoiTao = varNguoiTao;
			kcbDangkyKcb.NgaySua = varNgaySua;
			kcbDangkyKcb.NguoiSua = varNguoiSua;
			kcbDangkyKcb.IdLichsuDoituongKcb = varIdLichsuDoituongKcb;
			kcbDangkyKcb.MatheBhyt = varMatheBhyt;
			kcbDangkyKcb.IpMaytao = varIpMaytao;
			kcbDangkyKcb.IpMaysua = varIpMaysua;
			kcbDangkyKcb.TenMaytao = varTenMaytao;
			kcbDangkyKcb.TenMaysua = varTenMaysua;
			kcbDangkyKcb.DachidinhCls = varDachidinhCls;
			kcbDangkyKcb.DakeDonthuoc = varDakeDonthuoc;
			kcbDangkyKcb.TyleTt = varTyleTt;
			if (HttpContext.Current != null)
			{
				kcbDangkyKcb.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbDangkyKcb.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x060019AB RID: 6571 RVA: 0x00062068 File Offset: 0x00060268
		public static void Update(long varIdKham, long varIdBenhnhan, string varMaLuotkham, string varMadoituongGia, decimal varDonGia, decimal? varPtramBhytGoc, decimal? varPtramBhyt, decimal? varBhytChitra, decimal? varBnhanChitra, DateTime? varNgayDangky, DateTime? varNgayTiepdon, decimal? varPhuThu, short? varIdPhongkham, short? varIdBacsikham, byte varTrangthaiThanhtoan, long? varIdThanhtoan, DateTime? varNgayThanhtoan, string varNguoiThanhtoan, byte? varTrangthaiIn, byte? varTrangThai, byte? varTrangthaiHuy, short? varSttKham, short? varIdDichvuKcb, string varTenDichvuKcb, byte? varNoitru, string varMaKhoaThuchien, byte? varTuTuc, byte? varKhamNgoaigio, string varMaPhongStt, long? varIdCha, byte? varLaPhidichvukemtheo, string varMaDoituongkcb, short? varIdDoituongkcb, byte? varIdLoaidoituongkcb, short? varIdKhoakcb, string varNhomBaocao, string varNguoiChuyen, DateTime? varNgayChuyen, string varLydoChuyen, byte? varTrangthaiChuyen, int? varIdKieukham, decimal? varTileChietkhau, decimal? varTienChietkhau, string varKieuChietkhau, int? varIdGoi, byte? varTrongGoi, byte? varNguonThanhtoan, string varNguoiTao, DateTime? varNgaySua, string varNguoiSua, long? varIdLichsuDoituongKcb, string varMatheBhyt, string varIpMaytao, string varIpMaysua, string varTenMaytao, string varTenMaysua, byte? varDachidinhCls, byte? varDakeDonthuoc, decimal? varTyleTt)
		{
			KcbDangkyKcb kcbDangkyKcb = new KcbDangkyKcb();
			kcbDangkyKcb.IdKham = varIdKham;
			kcbDangkyKcb.IdBenhnhan = varIdBenhnhan;
			kcbDangkyKcb.MaLuotkham = varMaLuotkham;
			kcbDangkyKcb.MadoituongGia = varMadoituongGia;
			kcbDangkyKcb.DonGia = varDonGia;
			kcbDangkyKcb.PtramBhytGoc = varPtramBhytGoc;
			kcbDangkyKcb.PtramBhyt = varPtramBhyt;
			kcbDangkyKcb.BhytChitra = varBhytChitra;
			kcbDangkyKcb.BnhanChitra = varBnhanChitra;
			kcbDangkyKcb.NgayDangky = varNgayDangky;
			kcbDangkyKcb.NgayTiepdon = varNgayTiepdon;
			kcbDangkyKcb.PhuThu = varPhuThu;
			kcbDangkyKcb.IdPhongkham = varIdPhongkham;
			kcbDangkyKcb.IdBacsikham = varIdBacsikham;
			kcbDangkyKcb.TrangthaiThanhtoan = varTrangthaiThanhtoan;
			kcbDangkyKcb.IdThanhtoan = varIdThanhtoan;
			kcbDangkyKcb.NgayThanhtoan = varNgayThanhtoan;
			kcbDangkyKcb.NguoiThanhtoan = varNguoiThanhtoan;
			kcbDangkyKcb.TrangthaiIn = varTrangthaiIn;
			kcbDangkyKcb.TrangThai = varTrangThai;
			kcbDangkyKcb.TrangthaiHuy = varTrangthaiHuy;
			kcbDangkyKcb.SttKham = varSttKham;
			kcbDangkyKcb.IdDichvuKcb = varIdDichvuKcb;
			kcbDangkyKcb.TenDichvuKcb = varTenDichvuKcb;
			kcbDangkyKcb.Noitru = varNoitru;
			kcbDangkyKcb.MaKhoaThuchien = varMaKhoaThuchien;
			kcbDangkyKcb.TuTuc = varTuTuc;
			kcbDangkyKcb.KhamNgoaigio = varKhamNgoaigio;
			kcbDangkyKcb.MaPhongStt = varMaPhongStt;
			kcbDangkyKcb.IdCha = varIdCha;
			kcbDangkyKcb.LaPhidichvukemtheo = varLaPhidichvukemtheo;
			kcbDangkyKcb.MaDoituongkcb = varMaDoituongkcb;
			kcbDangkyKcb.IdDoituongkcb = varIdDoituongkcb;
			kcbDangkyKcb.IdLoaidoituongkcb = varIdLoaidoituongkcb;
			kcbDangkyKcb.IdKhoakcb = varIdKhoakcb;
			kcbDangkyKcb.NhomBaocao = varNhomBaocao;
			kcbDangkyKcb.NguoiChuyen = varNguoiChuyen;
			kcbDangkyKcb.NgayChuyen = varNgayChuyen;
			kcbDangkyKcb.LydoChuyen = varLydoChuyen;
			kcbDangkyKcb.TrangthaiChuyen = varTrangthaiChuyen;
			kcbDangkyKcb.IdKieukham = varIdKieukham;
			kcbDangkyKcb.TileChietkhau = varTileChietkhau;
			kcbDangkyKcb.TienChietkhau = varTienChietkhau;
			kcbDangkyKcb.KieuChietkhau = varKieuChietkhau;
			kcbDangkyKcb.IdGoi = varIdGoi;
			kcbDangkyKcb.TrongGoi = varTrongGoi;
			kcbDangkyKcb.NguonThanhtoan = varNguonThanhtoan;
			kcbDangkyKcb.NguoiTao = varNguoiTao;
			kcbDangkyKcb.NgaySua = varNgaySua;
			kcbDangkyKcb.NguoiSua = varNguoiSua;
			kcbDangkyKcb.IdLichsuDoituongKcb = varIdLichsuDoituongKcb;
			kcbDangkyKcb.MatheBhyt = varMatheBhyt;
			kcbDangkyKcb.IpMaytao = varIpMaytao;
			kcbDangkyKcb.IpMaysua = varIpMaysua;
			kcbDangkyKcb.TenMaytao = varTenMaytao;
			kcbDangkyKcb.TenMaysua = varTenMaysua;
			kcbDangkyKcb.DachidinhCls = varDachidinhCls;
			kcbDangkyKcb.DakeDonthuoc = varDakeDonthuoc;
			kcbDangkyKcb.TyleTt = varTyleTt;
			kcbDangkyKcb.IsNew = false;
			if (HttpContext.Current != null)
			{
				kcbDangkyKcb.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbDangkyKcb.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000A07 RID: 2567
		// (get) Token: 0x060019AC RID: 6572 RVA: 0x000622D4 File Offset: 0x000604D4
		public static TableSchema.TableColumn IdKhamColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[0];
			}
		}

		// Token: 0x17000A08 RID: 2568
		// (get) Token: 0x060019AD RID: 6573 RVA: 0x000622F8 File Offset: 0x000604F8
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[1];
			}
		}

		// Token: 0x17000A09 RID: 2569
		// (get) Token: 0x060019AE RID: 6574 RVA: 0x0006231C File Offset: 0x0006051C
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[2];
			}
		}

		// Token: 0x17000A0A RID: 2570
		// (get) Token: 0x060019AF RID: 6575 RVA: 0x00062340 File Offset: 0x00060540
		public static TableSchema.TableColumn MadoituongGiaColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[3];
			}
		}

		// Token: 0x17000A0B RID: 2571
		// (get) Token: 0x060019B0 RID: 6576 RVA: 0x00062364 File Offset: 0x00060564
		public static TableSchema.TableColumn DonGiaColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[4];
			}
		}

		// Token: 0x17000A0C RID: 2572
		// (get) Token: 0x060019B1 RID: 6577 RVA: 0x00062388 File Offset: 0x00060588
		public static TableSchema.TableColumn PtramBhytGocColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[5];
			}
		}

		// Token: 0x17000A0D RID: 2573
		// (get) Token: 0x060019B2 RID: 6578 RVA: 0x000623AC File Offset: 0x000605AC
		public static TableSchema.TableColumn PtramBhytColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[6];
			}
		}

		// Token: 0x17000A0E RID: 2574
		// (get) Token: 0x060019B3 RID: 6579 RVA: 0x000623D0 File Offset: 0x000605D0
		public static TableSchema.TableColumn BhytChitraColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[7];
			}
		}

		// Token: 0x17000A0F RID: 2575
		// (get) Token: 0x060019B4 RID: 6580 RVA: 0x000623F4 File Offset: 0x000605F4
		public static TableSchema.TableColumn BnhanChitraColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[8];
			}
		}

		// Token: 0x17000A10 RID: 2576
		// (get) Token: 0x060019B5 RID: 6581 RVA: 0x00062418 File Offset: 0x00060618
		public static TableSchema.TableColumn NgayDangkyColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[9];
			}
		}

		// Token: 0x17000A11 RID: 2577
		// (get) Token: 0x060019B6 RID: 6582 RVA: 0x0006243C File Offset: 0x0006063C
		public static TableSchema.TableColumn NgayTiepdonColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[10];
			}
		}

		// Token: 0x17000A12 RID: 2578
		// (get) Token: 0x060019B7 RID: 6583 RVA: 0x00062460 File Offset: 0x00060660
		public static TableSchema.TableColumn PhuThuColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[11];
			}
		}

		// Token: 0x17000A13 RID: 2579
		// (get) Token: 0x060019B8 RID: 6584 RVA: 0x00062484 File Offset: 0x00060684
		public static TableSchema.TableColumn IdPhongkhamColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[12];
			}
		}

		// Token: 0x17000A14 RID: 2580
		// (get) Token: 0x060019B9 RID: 6585 RVA: 0x000624A8 File Offset: 0x000606A8
		public static TableSchema.TableColumn IdBacsikhamColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[13];
			}
		}

		// Token: 0x17000A15 RID: 2581
		// (get) Token: 0x060019BA RID: 6586 RVA: 0x000624CC File Offset: 0x000606CC
		public static TableSchema.TableColumn TrangthaiThanhtoanColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[14];
			}
		}

		// Token: 0x17000A16 RID: 2582
		// (get) Token: 0x060019BB RID: 6587 RVA: 0x000624F0 File Offset: 0x000606F0
		public static TableSchema.TableColumn IdThanhtoanColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[15];
			}
		}

		// Token: 0x17000A17 RID: 2583
		// (get) Token: 0x060019BC RID: 6588 RVA: 0x00062514 File Offset: 0x00060714
		public static TableSchema.TableColumn NgayThanhtoanColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[16];
			}
		}

		// Token: 0x17000A18 RID: 2584
		// (get) Token: 0x060019BD RID: 6589 RVA: 0x00062538 File Offset: 0x00060738
		public static TableSchema.TableColumn NguoiThanhtoanColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[17];
			}
		}

		// Token: 0x17000A19 RID: 2585
		// (get) Token: 0x060019BE RID: 6590 RVA: 0x0006255C File Offset: 0x0006075C
		public static TableSchema.TableColumn TrangthaiInColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[18];
			}
		}

		// Token: 0x17000A1A RID: 2586
		// (get) Token: 0x060019BF RID: 6591 RVA: 0x00062580 File Offset: 0x00060780
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[19];
			}
		}

		// Token: 0x17000A1B RID: 2587
		// (get) Token: 0x060019C0 RID: 6592 RVA: 0x000625A4 File Offset: 0x000607A4
		public static TableSchema.TableColumn TrangthaiHuyColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[20];
			}
		}

		// Token: 0x17000A1C RID: 2588
		// (get) Token: 0x060019C1 RID: 6593 RVA: 0x000625C8 File Offset: 0x000607C8
		public static TableSchema.TableColumn SttKhamColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[21];
			}
		}

		// Token: 0x17000A1D RID: 2589
		// (get) Token: 0x060019C2 RID: 6594 RVA: 0x000625EC File Offset: 0x000607EC
		public static TableSchema.TableColumn IdDichvuKcbColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[22];
			}
		}

		// Token: 0x17000A1E RID: 2590
		// (get) Token: 0x060019C3 RID: 6595 RVA: 0x00062610 File Offset: 0x00060810
		public static TableSchema.TableColumn TenDichvuKcbColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[23];
			}
		}

		// Token: 0x17000A1F RID: 2591
		// (get) Token: 0x060019C4 RID: 6596 RVA: 0x00062634 File Offset: 0x00060834
		public static TableSchema.TableColumn NoitruColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[24];
			}
		}

		// Token: 0x17000A20 RID: 2592
		// (get) Token: 0x060019C5 RID: 6597 RVA: 0x00062658 File Offset: 0x00060858
		public static TableSchema.TableColumn MaKhoaThuchienColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[25];
			}
		}

		// Token: 0x17000A21 RID: 2593
		// (get) Token: 0x060019C6 RID: 6598 RVA: 0x0006267C File Offset: 0x0006087C
		public static TableSchema.TableColumn TuTucColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[26];
			}
		}

		// Token: 0x17000A22 RID: 2594
		// (get) Token: 0x060019C7 RID: 6599 RVA: 0x000626A0 File Offset: 0x000608A0
		public static TableSchema.TableColumn KhamNgoaigioColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[27];
			}
		}

		// Token: 0x17000A23 RID: 2595
		// (get) Token: 0x060019C8 RID: 6600 RVA: 0x000626C4 File Offset: 0x000608C4
		public static TableSchema.TableColumn MaPhongSttColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[28];
			}
		}

		// Token: 0x17000A24 RID: 2596
		// (get) Token: 0x060019C9 RID: 6601 RVA: 0x000626E8 File Offset: 0x000608E8
		public static TableSchema.TableColumn IdChaColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[29];
			}
		}

		// Token: 0x17000A25 RID: 2597
		// (get) Token: 0x060019CA RID: 6602 RVA: 0x0006270C File Offset: 0x0006090C
		public static TableSchema.TableColumn LaPhidichvukemtheoColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[30];
			}
		}

		// Token: 0x17000A26 RID: 2598
		// (get) Token: 0x060019CB RID: 6603 RVA: 0x00062730 File Offset: 0x00060930
		public static TableSchema.TableColumn MaDoituongkcbColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[31];
			}
		}

		// Token: 0x17000A27 RID: 2599
		// (get) Token: 0x060019CC RID: 6604 RVA: 0x00062754 File Offset: 0x00060954
		public static TableSchema.TableColumn IdDoituongkcbColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[32];
			}
		}

		// Token: 0x17000A28 RID: 2600
		// (get) Token: 0x060019CD RID: 6605 RVA: 0x00062778 File Offset: 0x00060978
		public static TableSchema.TableColumn IdLoaidoituongkcbColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[33];
			}
		}

		// Token: 0x17000A29 RID: 2601
		// (get) Token: 0x060019CE RID: 6606 RVA: 0x0006279C File Offset: 0x0006099C
		public static TableSchema.TableColumn IdKhoakcbColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[34];
			}
		}

		// Token: 0x17000A2A RID: 2602
		// (get) Token: 0x060019CF RID: 6607 RVA: 0x000627C0 File Offset: 0x000609C0
		public static TableSchema.TableColumn NhomBaocaoColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[35];
			}
		}

		// Token: 0x17000A2B RID: 2603
		// (get) Token: 0x060019D0 RID: 6608 RVA: 0x000627E4 File Offset: 0x000609E4
		public static TableSchema.TableColumn NguoiChuyenColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[36];
			}
		}

		// Token: 0x17000A2C RID: 2604
		// (get) Token: 0x060019D1 RID: 6609 RVA: 0x00062808 File Offset: 0x00060A08
		public static TableSchema.TableColumn NgayChuyenColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[37];
			}
		}

		// Token: 0x17000A2D RID: 2605
		// (get) Token: 0x060019D2 RID: 6610 RVA: 0x0006282C File Offset: 0x00060A2C
		public static TableSchema.TableColumn LydoChuyenColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[38];
			}
		}

		// Token: 0x17000A2E RID: 2606
		// (get) Token: 0x060019D3 RID: 6611 RVA: 0x00062850 File Offset: 0x00060A50
		public static TableSchema.TableColumn TrangthaiChuyenColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[39];
			}
		}

		// Token: 0x17000A2F RID: 2607
		// (get) Token: 0x060019D4 RID: 6612 RVA: 0x00062874 File Offset: 0x00060A74
		public static TableSchema.TableColumn IdKieukhamColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[40];
			}
		}

		// Token: 0x17000A30 RID: 2608
		// (get) Token: 0x060019D5 RID: 6613 RVA: 0x00062898 File Offset: 0x00060A98
		public static TableSchema.TableColumn TileChietkhauColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[41];
			}
		}

		// Token: 0x17000A31 RID: 2609
		// (get) Token: 0x060019D6 RID: 6614 RVA: 0x000628BC File Offset: 0x00060ABC
		public static TableSchema.TableColumn TienChietkhauColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[42];
			}
		}

		// Token: 0x17000A32 RID: 2610
		// (get) Token: 0x060019D7 RID: 6615 RVA: 0x000628E0 File Offset: 0x00060AE0
		public static TableSchema.TableColumn KieuChietkhauColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[43];
			}
		}

		// Token: 0x17000A33 RID: 2611
		// (get) Token: 0x060019D8 RID: 6616 RVA: 0x00062904 File Offset: 0x00060B04
		public static TableSchema.TableColumn IdGoiColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[44];
			}
		}

		// Token: 0x17000A34 RID: 2612
		// (get) Token: 0x060019D9 RID: 6617 RVA: 0x00062928 File Offset: 0x00060B28
		public static TableSchema.TableColumn TrongGoiColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[45];
			}
		}

		// Token: 0x17000A35 RID: 2613
		// (get) Token: 0x060019DA RID: 6618 RVA: 0x0006294C File Offset: 0x00060B4C
		public static TableSchema.TableColumn NguonThanhtoanColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[46];
			}
		}

		// Token: 0x17000A36 RID: 2614
		// (get) Token: 0x060019DB RID: 6619 RVA: 0x00062970 File Offset: 0x00060B70
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[47];
			}
		}

		// Token: 0x17000A37 RID: 2615
		// (get) Token: 0x060019DC RID: 6620 RVA: 0x00062994 File Offset: 0x00060B94
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[48];
			}
		}

		// Token: 0x17000A38 RID: 2616
		// (get) Token: 0x060019DD RID: 6621 RVA: 0x000629B8 File Offset: 0x00060BB8
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[49];
			}
		}

		// Token: 0x17000A39 RID: 2617
		// (get) Token: 0x060019DE RID: 6622 RVA: 0x000629DC File Offset: 0x00060BDC
		public static TableSchema.TableColumn IdLichsuDoituongKcbColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[50];
			}
		}

		// Token: 0x17000A3A RID: 2618
		// (get) Token: 0x060019DF RID: 6623 RVA: 0x00062A00 File Offset: 0x00060C00
		public static TableSchema.TableColumn MatheBhytColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[51];
			}
		}

		// Token: 0x17000A3B RID: 2619
		// (get) Token: 0x060019E0 RID: 6624 RVA: 0x00062A24 File Offset: 0x00060C24
		public static TableSchema.TableColumn IpMaytaoColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[52];
			}
		}

		// Token: 0x17000A3C RID: 2620
		// (get) Token: 0x060019E1 RID: 6625 RVA: 0x00062A48 File Offset: 0x00060C48
		public static TableSchema.TableColumn IpMaysuaColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[53];
			}
		}

		// Token: 0x17000A3D RID: 2621
		// (get) Token: 0x060019E2 RID: 6626 RVA: 0x00062A6C File Offset: 0x00060C6C
		public static TableSchema.TableColumn TenMaytaoColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[54];
			}
		}

		// Token: 0x17000A3E RID: 2622
		// (get) Token: 0x060019E3 RID: 6627 RVA: 0x00062A90 File Offset: 0x00060C90
		public static TableSchema.TableColumn TenMaysuaColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[55];
			}
		}

		// Token: 0x17000A3F RID: 2623
		// (get) Token: 0x060019E4 RID: 6628 RVA: 0x00062AB4 File Offset: 0x00060CB4
		public static TableSchema.TableColumn DachidinhClsColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[56];
			}
		}

		// Token: 0x17000A40 RID: 2624
		// (get) Token: 0x060019E5 RID: 6629 RVA: 0x00062AD8 File Offset: 0x00060CD8
		public static TableSchema.TableColumn DakeDonthuocColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[57];
			}
		}

		// Token: 0x17000A41 RID: 2625
		// (get) Token: 0x060019E6 RID: 6630 RVA: 0x00062AFC File Offset: 0x00060CFC
		public static TableSchema.TableColumn TyleTtColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[58];
			}
		}

		// Token: 0x060019E7 RID: 6631 RVA: 0x00062B20 File Offset: 0x00060D20
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060019E8 RID: 6632 RVA: 0x00062B38 File Offset: 0x00060D38
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060019E9 RID: 6633 RVA: 0x00062B50 File Offset: 0x00060D50
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060019EA RID: 6634 RVA: 0x00062B58 File Offset: 0x00060D58
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060019EB RID: 6635 RVA: 0x00062B61 File Offset: 0x00060D61
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060019EC RID: 6636 RVA: 0x00062B6A File Offset: 0x00060D6A
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060019ED RID: 6637 RVA: 0x00062B74 File Offset: 0x00060D74
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060019EE RID: 6638 RVA: 0x00062B8C File Offset: 0x00060D8C
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060019EF RID: 6639 RVA: 0x00062BA4 File Offset: 0x00060DA4
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060019F0 RID: 6640 RVA: 0x00062BBC File Offset: 0x00060DBC
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060019F1 RID: 6641 RVA: 0x00062BD4 File Offset: 0x00060DD4
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060019F2 RID: 6642 RVA: 0x00062BEC File Offset: 0x00060DEC
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060019F3 RID: 6643 RVA: 0x00062C03 File Offset: 0x00060E03
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060019F4 RID: 6644 RVA: 0x00062C0B File Offset: 0x00060E0B
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060019F5 RID: 6645 RVA: 0x00062C13 File Offset: 0x00060E13
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060019F6 RID: 6646 RVA: 0x00062C1C File Offset: 0x00060E1C
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060019F7 RID: 6647 RVA: 0x00062C34 File Offset: 0x00060E34
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060019F8 RID: 6648 RVA: 0x00062C4C File Offset: 0x00060E4C
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060019F9 RID: 6649 RVA: 0x00062C64 File Offset: 0x00060E64
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060019FA RID: 6650 RVA: 0x00062C7B File Offset: 0x00060E7B
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060019FB RID: 6651 RVA: 0x00062C88 File Offset: 0x00060E88
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060019FC RID: 6652 RVA: 0x00062CA0 File Offset: 0x00060EA0
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060019FD RID: 6653 RVA: 0x00062CB8 File Offset: 0x00060EB8
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060019FE RID: 6654 RVA: 0x00062CD0 File Offset: 0x00060ED0
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060019FF RID: 6655 RVA: 0x00062CE8 File Offset: 0x00060EE8
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06001A00 RID: 6656 RVA: 0x00062D00 File Offset: 0x00060F00
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06001A01 RID: 6657 RVA: 0x00062D0C File Offset: 0x00060F0C
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06001A02 RID: 6658 RVA: 0x00062D23 File Offset: 0x00060F23
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06001A03 RID: 6659 RVA: 0x00062D2C File Offset: 0x00060F2C
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06001A04 RID: 6660 RVA: 0x00062D38 File Offset: 0x00060F38
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06001A05 RID: 6661 RVA: 0x00062D4F File Offset: 0x00060F4F
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06001A06 RID: 6662 RVA: 0x00062D57 File Offset: 0x00060F57
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06001A07 RID: 6663 RVA: 0x00062D5F File Offset: 0x00060F5F
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06001A08 RID: 6664 RVA: 0x00062D68 File Offset: 0x00060F68
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06001A09 RID: 6665 RVA: 0x00062D7F File Offset: 0x00060F7F
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06001A0A RID: 6666 RVA: 0x00062D88 File Offset: 0x00060F88
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06001A0B RID: 6667 RVA: 0x00062D9F File Offset: 0x00060F9F
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06001A0C RID: 6668 RVA: 0x00062DA8 File Offset: 0x00060FA8
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06001A0D RID: 6669 RVA: 0x00062DC0 File Offset: 0x00060FC0
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06001A0E RID: 6670 RVA: 0x00062DD8 File Offset: 0x00060FD8
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020000C4 RID: 196
		public struct Columns
		{
			// Token: 0x04000591 RID: 1425
			public static string IdKham = "id_kham";

			// Token: 0x04000592 RID: 1426
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x04000593 RID: 1427
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x04000594 RID: 1428
			public static string MadoituongGia = "madoituong_gia";

			// Token: 0x04000595 RID: 1429
			public static string DonGia = "don_gia";

			// Token: 0x04000596 RID: 1430
			public static string PtramBhytGoc = "ptram_bhyt_goc";

			// Token: 0x04000597 RID: 1431
			public static string PtramBhyt = "ptram_bhyt";

			// Token: 0x04000598 RID: 1432
			public static string BhytChitra = "bhyt_chitra";

			// Token: 0x04000599 RID: 1433
			public static string BnhanChitra = "bnhan_chitra";

			// Token: 0x0400059A RID: 1434
			public static string NgayDangky = "ngay_dangky";

			// Token: 0x0400059B RID: 1435
			public static string NgayTiepdon = "ngay_tiepdon";

			// Token: 0x0400059C RID: 1436
			public static string PhuThu = "phu_thu";

			// Token: 0x0400059D RID: 1437
			public static string IdPhongkham = "id_phongkham";

			// Token: 0x0400059E RID: 1438
			public static string IdBacsikham = "id_bacsikham";

			// Token: 0x0400059F RID: 1439
			public static string TrangthaiThanhtoan = "trangthai_thanhtoan";

			// Token: 0x040005A0 RID: 1440
			public static string IdThanhtoan = "id_thanhtoan";

			// Token: 0x040005A1 RID: 1441
			public static string NgayThanhtoan = "ngay_thanhtoan";

			// Token: 0x040005A2 RID: 1442
			public static string NguoiThanhtoan = "nguoi_thanhtoan";

			// Token: 0x040005A3 RID: 1443
			public static string TrangthaiIn = "trangthai_in";

			// Token: 0x040005A4 RID: 1444
			public static string TrangThai = "trang_thai";

			// Token: 0x040005A5 RID: 1445
			public static string TrangthaiHuy = "trangthai_huy";

			// Token: 0x040005A6 RID: 1446
			public static string SttKham = "stt_kham";

			// Token: 0x040005A7 RID: 1447
			public static string IdDichvuKcb = "id_dichvu_kcb";

			// Token: 0x040005A8 RID: 1448
			public static string TenDichvuKcb = "ten_dichvu_kcb";

			// Token: 0x040005A9 RID: 1449
			public static string Noitru = "noitru";

			// Token: 0x040005AA RID: 1450
			public static string MaKhoaThuchien = "ma_khoa_thuchien";

			// Token: 0x040005AB RID: 1451
			public static string TuTuc = "tu_tuc";

			// Token: 0x040005AC RID: 1452
			public static string KhamNgoaigio = "kham_ngoaigio";

			// Token: 0x040005AD RID: 1453
			public static string MaPhongStt = "ma_phong_stt";

			// Token: 0x040005AE RID: 1454
			public static string IdCha = "id_cha";

			// Token: 0x040005AF RID: 1455
			public static string LaPhidichvukemtheo = "la_phidichvukemtheo";

			// Token: 0x040005B0 RID: 1456
			public static string MaDoituongkcb = "ma_doituongkcb";

			// Token: 0x040005B1 RID: 1457
			public static string IdDoituongkcb = "id_doituongkcb";

			// Token: 0x040005B2 RID: 1458
			public static string IdLoaidoituongkcb = "id_loaidoituongkcb";

			// Token: 0x040005B3 RID: 1459
			public static string IdKhoakcb = "id_khoakcb";

			// Token: 0x040005B4 RID: 1460
			public static string NhomBaocao = "nhom_baocao";

			// Token: 0x040005B5 RID: 1461
			public static string NguoiChuyen = "nguoi_chuyen";

			// Token: 0x040005B6 RID: 1462
			public static string NgayChuyen = "ngay_chuyen";

			// Token: 0x040005B7 RID: 1463
			public static string LydoChuyen = "lydo_chuyen";

			// Token: 0x040005B8 RID: 1464
			public static string TrangthaiChuyen = "trangthai_chuyen";

			// Token: 0x040005B9 RID: 1465
			public static string IdKieukham = "id_kieukham";

			// Token: 0x040005BA RID: 1466
			public static string TileChietkhau = "tile_chietkhau";

			// Token: 0x040005BB RID: 1467
			public static string TienChietkhau = "tien_chietkhau";

			// Token: 0x040005BC RID: 1468
			public static string KieuChietkhau = "kieu_chietkhau";

			// Token: 0x040005BD RID: 1469
			public static string IdGoi = "id_goi";

			// Token: 0x040005BE RID: 1470
			public static string TrongGoi = "trong_goi";

			// Token: 0x040005BF RID: 1471
			public static string NguonThanhtoan = "nguon_thanhtoan";

			// Token: 0x040005C0 RID: 1472
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x040005C1 RID: 1473
			public static string NgaySua = "ngay_sua";

			// Token: 0x040005C2 RID: 1474
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x040005C3 RID: 1475
			public static string IdLichsuDoituongKcb = "id_lichsu_doituong_Kcb";

			// Token: 0x040005C4 RID: 1476
			public static string MatheBhyt = "mathe_bhyt";

			// Token: 0x040005C5 RID: 1477
			public static string IpMaytao = "ip_maytao";

			// Token: 0x040005C6 RID: 1478
			public static string IpMaysua = "ip_maysua";

			// Token: 0x040005C7 RID: 1479
			public static string TenMaytao = "ten_maytao";

			// Token: 0x040005C8 RID: 1480
			public static string TenMaysua = "ten_maysua";

			// Token: 0x040005C9 RID: 1481
			public static string DachidinhCls = "dachidinh_cls";

			// Token: 0x040005CA RID: 1482
			public static string DakeDonthuoc = "dake_donthuoc";

			// Token: 0x040005CB RID: 1483
			public static string TyleTt = "tyle_tt";
		}
	}
}
