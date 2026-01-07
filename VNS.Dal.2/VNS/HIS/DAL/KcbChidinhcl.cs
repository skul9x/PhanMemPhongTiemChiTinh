using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000BB RID: 187
	[Serializable]
	public class KcbChidinhcl : ActiveRecord<KcbChidinhcl>, IActiveRecord, IRecordBase
	{
		// Token: 0x06001772 RID: 6002 RVA: 0x00057BF8 File Offset: 0x00055DF8
		public KcbChidinhcl()
		{
			KcbChidinhcl.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06001773 RID: 6003 RVA: 0x00057C17 File Offset: 0x00055E17
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06001774 RID: 6004 RVA: 0x00057C24 File Offset: 0x00055E24
		public KcbChidinhcl(bool useDatabaseDefaults)
		{
			KcbChidinhcl.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06001775 RID: 6005 RVA: 0x00057C56 File Offset: 0x00055E56
		public KcbChidinhcl(object keyID)
		{
			KcbChidinhcl.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06001776 RID: 6006 RVA: 0x00057C76 File Offset: 0x00055E76
		public KcbChidinhcl(string columnName, object columnValue)
		{
			KcbChidinhcl.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06001777 RID: 6007 RVA: 0x00057C97 File Offset: 0x00055E97
		protected static void SetSQLProps()
		{
			KcbChidinhcl.GetTableSchema();
		}

		// Token: 0x06001778 RID: 6008 RVA: 0x00057CA0 File Offset: 0x00055EA0
		public static Query CreateQuery()
		{
			return new Query(KcbChidinhcl.Schema);
		}

		// Token: 0x170008F5 RID: 2293
		// (get) Token: 0x06001779 RID: 6009 RVA: 0x00057CBC File Offset: 0x00055EBC
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<KcbChidinhcl>.BaseSchema == null)
				{
					KcbChidinhcl.SetSQLProps();
				}
				return RecordBase<KcbChidinhcl>.BaseSchema;
			}
		}

		// Token: 0x0600177A RID: 6010 RVA: 0x00057CE8 File Offset: 0x00055EE8
		private static void GetTableSchema()
		{
			if (!RecordBase<KcbChidinhcl>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("kcb_chidinhcls", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_chidinh";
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
				tableColumn3.ColumnName = "id_buong_giuong";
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
				tableColumn4.ColumnName = "id_dieutri";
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
				tableColumn5.ColumnName = "id_khoadieutri";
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
				tableColumn6.ColumnName = "ma_luotkham";
				tableColumn6.DataType = DbType.String;
				tableColumn6.MaxLength = 10;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = false;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "id_benhnhan";
				tableColumn7.DataType = DbType.Int64;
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
				tableColumn8.ColumnName = "ngay_chidinh";
				tableColumn8.DataType = DbType.DateTime;
				tableColumn8.MaxLength = 0;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = false;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "(getdate())";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "id_bacsi_chidinh";
				tableColumn9.DataType = DbType.Int16;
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
				tableColumn10.ColumnName = "id_phong_chidinh";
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
				tableColumn11.ColumnName = "ngay_thanhtoan";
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
				tableColumn12.ColumnName = "trangthai_thanhtoan";
				tableColumn12.DataType = DbType.Byte;
				tableColumn12.MaxLength = 0;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = false;
				tableColumn12.IsPrimaryKey = false;
				tableColumn12.IsForeignKey = false;
				tableColumn12.IsReadOnly = false;
				tableColumn12.DefaultSetting = "((0))";
				tableColumn12.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn12);
				TableSchema.TableColumn tableColumn13 = new TableSchema.TableColumn(table);
				tableColumn13.ColumnName = "trang_thai";
				tableColumn13.DataType = DbType.Byte;
				tableColumn13.MaxLength = 0;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = true;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				tableColumn13.DefaultSetting = "((0))";
				tableColumn13.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "nguoi_tao";
				tableColumn14.DataType = DbType.AnsiString;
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
				tableColumn16.ColumnName = "nguoi_sua";
				tableColumn16.DataType = DbType.AnsiString;
				tableColumn16.MaxLength = 20;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = true;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				tableColumn16.DefaultSetting = "";
				tableColumn16.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "ngay_sua";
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
				tableColumn18.ColumnName = "tinhtrang_in";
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
				tableColumn19.ColumnName = "barcode";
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
				tableColumn20.ColumnName = "noitru";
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
				tableColumn21.ColumnName = "id_khoa_chidinh";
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
				tableColumn22.ColumnName = "ma_khoa_chidinh";
				tableColumn22.DataType = DbType.String;
				tableColumn22.MaxLength = 10;
				tableColumn22.AutoIncrement = false;
				tableColumn22.IsNullable = true;
				tableColumn22.IsPrimaryKey = false;
				tableColumn22.IsForeignKey = false;
				tableColumn22.IsReadOnly = false;
				tableColumn22.DefaultSetting = "";
				tableColumn22.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn22);
				TableSchema.TableColumn tableColumn23 = new TableSchema.TableColumn(table);
				tableColumn23.ColumnName = "ma_chidinh";
				tableColumn23.DataType = DbType.AnsiString;
				tableColumn23.MaxLength = 30;
				tableColumn23.AutoIncrement = false;
				tableColumn23.IsNullable = true;
				tableColumn23.IsPrimaryKey = false;
				tableColumn23.IsForeignKey = false;
				tableColumn23.IsReadOnly = false;
				tableColumn23.DefaultSetting = "('')";
				tableColumn23.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn23);
				TableSchema.TableColumn tableColumn24 = new TableSchema.TableColumn(table);
				tableColumn24.ColumnName = "ma_benhpham";
				tableColumn24.DataType = DbType.AnsiString;
				tableColumn24.MaxLength = 30;
				tableColumn24.AutoIncrement = false;
				tableColumn24.IsNullable = true;
				tableColumn24.IsPrimaryKey = false;
				tableColumn24.IsForeignKey = false;
				tableColumn24.IsReadOnly = false;
				tableColumn24.DefaultSetting = "";
				tableColumn24.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn24);
				TableSchema.TableColumn tableColumn25 = new TableSchema.TableColumn(table);
				tableColumn25.ColumnName = "id_doituong_kcb";
				tableColumn25.DataType = DbType.Int16;
				tableColumn25.MaxLength = 0;
				tableColumn25.AutoIncrement = false;
				tableColumn25.IsNullable = true;
				tableColumn25.IsPrimaryKey = false;
				tableColumn25.IsForeignKey = false;
				tableColumn25.IsReadOnly = false;
				tableColumn25.DefaultSetting = "((-1))";
				tableColumn25.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn25);
				TableSchema.TableColumn tableColumn26 = new TableSchema.TableColumn(table);
				tableColumn26.ColumnName = "id_loaidoituong_kcb";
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
				tableColumn27.ColumnName = "ma_doituong_kcb";
				tableColumn27.DataType = DbType.String;
				tableColumn27.MaxLength = 10;
				tableColumn27.AutoIncrement = false;
				tableColumn27.IsNullable = true;
				tableColumn27.IsPrimaryKey = false;
				tableColumn27.IsForeignKey = false;
				tableColumn27.IsReadOnly = false;
				tableColumn27.DefaultSetting = "";
				tableColumn27.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn27);
				TableSchema.TableColumn tableColumn28 = new TableSchema.TableColumn(table);
				tableColumn28.ColumnName = "kieu_chidinh";
				tableColumn28.DataType = DbType.Byte;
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
				tableColumn29.ColumnName = "id_lichsu_doituong_Kcb";
				tableColumn29.DataType = DbType.Int64;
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
				tableColumn30.ColumnName = "mathe_bhyt";
				tableColumn30.DataType = DbType.String;
				tableColumn30.MaxLength = 30;
				tableColumn30.AutoIncrement = false;
				tableColumn30.IsNullable = true;
				tableColumn30.IsPrimaryKey = false;
				tableColumn30.IsForeignKey = false;
				tableColumn30.IsReadOnly = false;
				tableColumn30.DefaultSetting = "";
				tableColumn30.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn30);
				TableSchema.TableColumn tableColumn31 = new TableSchema.TableColumn(table);
				tableColumn31.ColumnName = "ip_maytao";
				tableColumn31.DataType = DbType.String;
				tableColumn31.MaxLength = 30;
				tableColumn31.AutoIncrement = false;
				tableColumn31.IsNullable = true;
				tableColumn31.IsPrimaryKey = false;
				tableColumn31.IsForeignKey = false;
				tableColumn31.IsReadOnly = false;
				tableColumn31.DefaultSetting = "";
				tableColumn31.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn31);
				TableSchema.TableColumn tableColumn32 = new TableSchema.TableColumn(table);
				tableColumn32.ColumnName = "ip_maysua";
				tableColumn32.DataType = DbType.String;
				tableColumn32.MaxLength = 30;
				tableColumn32.AutoIncrement = false;
				tableColumn32.IsNullable = true;
				tableColumn32.IsPrimaryKey = false;
				tableColumn32.IsForeignKey = false;
				tableColumn32.IsReadOnly = false;
				tableColumn32.DefaultSetting = "";
				tableColumn32.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn32);
				TableSchema.TableColumn tableColumn33 = new TableSchema.TableColumn(table);
				tableColumn33.ColumnName = "ten_maytao";
				tableColumn33.DataType = DbType.String;
				tableColumn33.MaxLength = 100;
				tableColumn33.AutoIncrement = false;
				tableColumn33.IsNullable = true;
				tableColumn33.IsPrimaryKey = false;
				tableColumn33.IsForeignKey = false;
				tableColumn33.IsReadOnly = false;
				tableColumn33.DefaultSetting = "";
				tableColumn33.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn33);
				TableSchema.TableColumn tableColumn34 = new TableSchema.TableColumn(table);
				tableColumn34.ColumnName = "ten_maysua";
				tableColumn34.DataType = DbType.String;
				tableColumn34.MaxLength = 100;
				tableColumn34.AutoIncrement = false;
				tableColumn34.IsNullable = true;
				tableColumn34.IsPrimaryKey = false;
				tableColumn34.IsForeignKey = false;
				tableColumn34.IsReadOnly = false;
				tableColumn34.DefaultSetting = "";
				tableColumn34.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn34);
				TableSchema.TableColumn tableColumn35 = new TableSchema.TableColumn(table);
				tableColumn35.ColumnName = "nguoigiao_mau";
				tableColumn35.DataType = DbType.String;
				tableColumn35.MaxLength = 10;
				tableColumn35.AutoIncrement = false;
				tableColumn35.IsNullable = true;
				tableColumn35.IsPrimaryKey = false;
				tableColumn35.IsForeignKey = false;
				tableColumn35.IsReadOnly = false;
				tableColumn35.DefaultSetting = "";
				tableColumn35.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn35);
				TableSchema.TableColumn tableColumn36 = new TableSchema.TableColumn(table);
				tableColumn36.ColumnName = "nguoinhan_mau";
				tableColumn36.DataType = DbType.String;
				tableColumn36.MaxLength = 10;
				tableColumn36.AutoIncrement = false;
				tableColumn36.IsNullable = true;
				tableColumn36.IsPrimaryKey = false;
				tableColumn36.IsForeignKey = false;
				tableColumn36.IsReadOnly = false;
				tableColumn36.DefaultSetting = "";
				tableColumn36.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn36);
				TableSchema.TableColumn tableColumn37 = new TableSchema.TableColumn(table);
				tableColumn37.ColumnName = "mota_them";
				tableColumn37.DataType = DbType.String;
				tableColumn37.MaxLength = 255;
				tableColumn37.AutoIncrement = false;
				tableColumn37.IsNullable = true;
				tableColumn37.IsPrimaryKey = false;
				tableColumn37.IsForeignKey = false;
				tableColumn37.IsReadOnly = false;
				tableColumn37.DefaultSetting = "";
				tableColumn37.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn37);
				TableSchema.TableColumn tableColumn38 = new TableSchema.TableColumn(table);
				tableColumn38.ColumnName = "da_bangiaomau";
				tableColumn38.DataType = DbType.Byte;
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
				tableColumn39.ColumnName = "luongmau_hoaly";
				tableColumn39.DataType = DbType.Int32;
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
				tableColumn40.ColumnName = "luongmau_visinh";
				tableColumn40.DataType = DbType.Int32;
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
				tableColumn41.ColumnName = "luongmau_gui";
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
				tableColumn42.ColumnName = "luu_mau";
				tableColumn42.DataType = DbType.Byte;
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
				tableColumn43.ColumnName = "dieukien_luumau";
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
				tableColumn44.ColumnName = "thanhly_mau";
				tableColumn44.DataType = DbType.Byte;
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
				tableColumn45.ColumnName = "ngay_thanhly";
				tableColumn45.DataType = DbType.DateTime;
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
				tableColumn46.ColumnName = "nguoi_thanhly";
				tableColumn46.DataType = DbType.String;
				tableColumn46.MaxLength = 10;
				tableColumn46.AutoIncrement = false;
				tableColumn46.IsNullable = true;
				tableColumn46.IsPrimaryKey = false;
				tableColumn46.IsForeignKey = false;
				tableColumn46.IsReadOnly = false;
				tableColumn46.DefaultSetting = "";
				tableColumn46.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn46);
				TableSchema.TableColumn tableColumn47 = new TableSchema.TableColumn(table);
				tableColumn47.ColumnName = "LastActionName";
				tableColumn47.DataType = DbType.String;
				tableColumn47.MaxLength = 100;
				tableColumn47.AutoIncrement = false;
				tableColumn47.IsNullable = true;
				tableColumn47.IsPrimaryKey = false;
				tableColumn47.IsForeignKey = false;
				tableColumn47.IsReadOnly = false;
				tableColumn47.DefaultSetting = "";
				tableColumn47.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn47);
				RecordBase<KcbChidinhcl>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("kcb_chidinhcls", table);
			}
		}

		// Token: 0x170008F6 RID: 2294
		// (get) Token: 0x0600177B RID: 6011 RVA: 0x0005942C File Offset: 0x0005762C
		// (set) Token: 0x0600177C RID: 6012 RVA: 0x00059449 File Offset: 0x00057649
		[XmlAttribute("IdChidinh")]
		[Bindable(true)]
		public long IdChidinh
		{
			get
			{
				return base.GetColumnValue<long>(KcbChidinhcl.Columns.IdChidinh);
			}
			set
			{
				base.SetColumnValue(KcbChidinhcl.Columns.IdChidinh, value);
			}
		}

		// Token: 0x170008F7 RID: 2295
		// (get) Token: 0x0600177D RID: 6013 RVA: 0x00059460 File Offset: 0x00057660
		// (set) Token: 0x0600177E RID: 6014 RVA: 0x0005947D File Offset: 0x0005767D
		[Bindable(true)]
		[XmlAttribute("IdKham")]
		public long? IdKham
		{
			get
			{
				return base.GetColumnValue<long?>(KcbChidinhcl.Columns.IdKham);
			}
			set
			{
				base.SetColumnValue(KcbChidinhcl.Columns.IdKham, value);
			}
		}

		// Token: 0x170008F8 RID: 2296
		// (get) Token: 0x0600177F RID: 6015 RVA: 0x00059494 File Offset: 0x00057694
		// (set) Token: 0x06001780 RID: 6016 RVA: 0x000594B1 File Offset: 0x000576B1
		[XmlAttribute("IdBuongGiuong")]
		[Bindable(true)]
		public long? IdBuongGiuong
		{
			get
			{
				return base.GetColumnValue<long?>(KcbChidinhcl.Columns.IdBuongGiuong);
			}
			set
			{
				base.SetColumnValue(KcbChidinhcl.Columns.IdBuongGiuong, value);
			}
		}

		// Token: 0x170008F9 RID: 2297
		// (get) Token: 0x06001781 RID: 6017 RVA: 0x000594C8 File Offset: 0x000576C8
		// (set) Token: 0x06001782 RID: 6018 RVA: 0x000594E5 File Offset: 0x000576E5
		[Bindable(true)]
		[XmlAttribute("IdDieutri")]
		public long? IdDieutri
		{
			get
			{
				return base.GetColumnValue<long?>(KcbChidinhcl.Columns.IdDieutri);
			}
			set
			{
				base.SetColumnValue(KcbChidinhcl.Columns.IdDieutri, value);
			}
		}

		// Token: 0x170008FA RID: 2298
		// (get) Token: 0x06001783 RID: 6019 RVA: 0x000594FC File Offset: 0x000576FC
		// (set) Token: 0x06001784 RID: 6020 RVA: 0x00059519 File Offset: 0x00057719
		[Bindable(true)]
		[XmlAttribute("IdKhoadieutri")]
		public int? IdKhoadieutri
		{
			get
			{
				return base.GetColumnValue<int?>(KcbChidinhcl.Columns.IdKhoadieutri);
			}
			set
			{
				base.SetColumnValue(KcbChidinhcl.Columns.IdKhoadieutri, value);
			}
		}

		// Token: 0x170008FB RID: 2299
		// (get) Token: 0x06001785 RID: 6021 RVA: 0x00059530 File Offset: 0x00057730
		// (set) Token: 0x06001786 RID: 6022 RVA: 0x0005954D File Offset: 0x0005774D
		[Bindable(true)]
		[XmlAttribute("MaLuotkham")]
		public string MaLuotkham
		{
			get
			{
				return base.GetColumnValue<string>(KcbChidinhcl.Columns.MaLuotkham);
			}
			set
			{
				base.SetColumnValue(KcbChidinhcl.Columns.MaLuotkham, value);
			}
		}

		// Token: 0x170008FC RID: 2300
		// (get) Token: 0x06001787 RID: 6023 RVA: 0x00059560 File Offset: 0x00057760
		// (set) Token: 0x06001788 RID: 6024 RVA: 0x0005957D File Offset: 0x0005777D
		[XmlAttribute("IdBenhnhan")]
		[Bindable(true)]
		public long IdBenhnhan
		{
			get
			{
				return base.GetColumnValue<long>(KcbChidinhcl.Columns.IdBenhnhan);
			}
			set
			{
				base.SetColumnValue(KcbChidinhcl.Columns.IdBenhnhan, value);
			}
		}

		// Token: 0x170008FD RID: 2301
		// (get) Token: 0x06001789 RID: 6025 RVA: 0x00059594 File Offset: 0x00057794
		// (set) Token: 0x0600178A RID: 6026 RVA: 0x000595B1 File Offset: 0x000577B1
		[XmlAttribute("NgayChidinh")]
		[Bindable(true)]
		public DateTime NgayChidinh
		{
			get
			{
				return base.GetColumnValue<DateTime>(KcbChidinhcl.Columns.NgayChidinh);
			}
			set
			{
				base.SetColumnValue(KcbChidinhcl.Columns.NgayChidinh, value);
			}
		}

		// Token: 0x170008FE RID: 2302
		// (get) Token: 0x0600178B RID: 6027 RVA: 0x000595C8 File Offset: 0x000577C8
		// (set) Token: 0x0600178C RID: 6028 RVA: 0x000595E5 File Offset: 0x000577E5
		[XmlAttribute("IdBacsiChidinh")]
		[Bindable(true)]
		public short? IdBacsiChidinh
		{
			get
			{
				return base.GetColumnValue<short?>(KcbChidinhcl.Columns.IdBacsiChidinh);
			}
			set
			{
				base.SetColumnValue(KcbChidinhcl.Columns.IdBacsiChidinh, value);
			}
		}

		// Token: 0x170008FF RID: 2303
		// (get) Token: 0x0600178D RID: 6029 RVA: 0x000595FC File Offset: 0x000577FC
		// (set) Token: 0x0600178E RID: 6030 RVA: 0x00059619 File Offset: 0x00057819
		[XmlAttribute("IdPhongChidinh")]
		[Bindable(true)]
		public short? IdPhongChidinh
		{
			get
			{
				return base.GetColumnValue<short?>(KcbChidinhcl.Columns.IdPhongChidinh);
			}
			set
			{
				base.SetColumnValue(KcbChidinhcl.Columns.IdPhongChidinh, value);
			}
		}

		// Token: 0x17000900 RID: 2304
		// (get) Token: 0x0600178F RID: 6031 RVA: 0x00059630 File Offset: 0x00057830
		// (set) Token: 0x06001790 RID: 6032 RVA: 0x0005964D File Offset: 0x0005784D
		[XmlAttribute("NgayThanhtoan")]
		[Bindable(true)]
		public DateTime? NgayThanhtoan
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbChidinhcl.Columns.NgayThanhtoan);
			}
			set
			{
				base.SetColumnValue(KcbChidinhcl.Columns.NgayThanhtoan, value);
			}
		}

		// Token: 0x17000901 RID: 2305
		// (get) Token: 0x06001791 RID: 6033 RVA: 0x00059664 File Offset: 0x00057864
		// (set) Token: 0x06001792 RID: 6034 RVA: 0x00059681 File Offset: 0x00057881
		[Bindable(true)]
		[XmlAttribute("TrangthaiThanhtoan")]
		public byte TrangthaiThanhtoan
		{
			get
			{
				return base.GetColumnValue<byte>(KcbChidinhcl.Columns.TrangthaiThanhtoan);
			}
			set
			{
				base.SetColumnValue(KcbChidinhcl.Columns.TrangthaiThanhtoan, value);
			}
		}

		// Token: 0x17000902 RID: 2306
		// (get) Token: 0x06001793 RID: 6035 RVA: 0x00059698 File Offset: 0x00057898
		// (set) Token: 0x06001794 RID: 6036 RVA: 0x000596B5 File Offset: 0x000578B5
		[XmlAttribute("TrangThai")]
		[Bindable(true)]
		public byte? TrangThai
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbChidinhcl.Columns.TrangThai);
			}
			set
			{
				base.SetColumnValue(KcbChidinhcl.Columns.TrangThai, value);
			}
		}

		// Token: 0x17000903 RID: 2307
		// (get) Token: 0x06001795 RID: 6037 RVA: 0x000596CC File Offset: 0x000578CC
		// (set) Token: 0x06001796 RID: 6038 RVA: 0x000596E9 File Offset: 0x000578E9
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(KcbChidinhcl.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(KcbChidinhcl.Columns.NguoiTao, value);
			}
		}

		// Token: 0x17000904 RID: 2308
		// (get) Token: 0x06001797 RID: 6039 RVA: 0x000596FC File Offset: 0x000578FC
		// (set) Token: 0x06001798 RID: 6040 RVA: 0x00059719 File Offset: 0x00057919
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
		public DateTime? NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbChidinhcl.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(KcbChidinhcl.Columns.NgayTao, value);
			}
		}

		// Token: 0x17000905 RID: 2309
		// (get) Token: 0x06001799 RID: 6041 RVA: 0x00059730 File Offset: 0x00057930
		// (set) Token: 0x0600179A RID: 6042 RVA: 0x0005974D File Offset: 0x0005794D
		[XmlAttribute("NguoiSua")]
		[Bindable(true)]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(KcbChidinhcl.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(KcbChidinhcl.Columns.NguoiSua, value);
			}
		}

		// Token: 0x17000906 RID: 2310
		// (get) Token: 0x0600179B RID: 6043 RVA: 0x00059760 File Offset: 0x00057960
		// (set) Token: 0x0600179C RID: 6044 RVA: 0x0005977D File Offset: 0x0005797D
		[Bindable(true)]
		[XmlAttribute("NgaySua")]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbChidinhcl.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(KcbChidinhcl.Columns.NgaySua, value);
			}
		}

		// Token: 0x17000907 RID: 2311
		// (get) Token: 0x0600179D RID: 6045 RVA: 0x00059794 File Offset: 0x00057994
		// (set) Token: 0x0600179E RID: 6046 RVA: 0x000597B1 File Offset: 0x000579B1
		[XmlAttribute("TinhtrangIn")]
		[Bindable(true)]
		public byte? TinhtrangIn
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbChidinhcl.Columns.TinhtrangIn);
			}
			set
			{
				base.SetColumnValue(KcbChidinhcl.Columns.TinhtrangIn, value);
			}
		}

		// Token: 0x17000908 RID: 2312
		// (get) Token: 0x0600179F RID: 6047 RVA: 0x000597C8 File Offset: 0x000579C8
		// (set) Token: 0x060017A0 RID: 6048 RVA: 0x000597E5 File Offset: 0x000579E5
		[Bindable(true)]
		[XmlAttribute("Barcode")]
		public string Barcode
		{
			get
			{
				return base.GetColumnValue<string>(KcbChidinhcl.Columns.Barcode);
			}
			set
			{
				base.SetColumnValue(KcbChidinhcl.Columns.Barcode, value);
			}
		}

		// Token: 0x17000909 RID: 2313
		// (get) Token: 0x060017A1 RID: 6049 RVA: 0x000597F8 File Offset: 0x000579F8
		// (set) Token: 0x060017A2 RID: 6050 RVA: 0x00059815 File Offset: 0x00057A15
		[XmlAttribute("Noitru")]
		[Bindable(true)]
		public byte? Noitru
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbChidinhcl.Columns.Noitru);
			}
			set
			{
				base.SetColumnValue(KcbChidinhcl.Columns.Noitru, value);
			}
		}

		// Token: 0x1700090A RID: 2314
		// (get) Token: 0x060017A3 RID: 6051 RVA: 0x0005982C File Offset: 0x00057A2C
		// (set) Token: 0x060017A4 RID: 6052 RVA: 0x00059849 File Offset: 0x00057A49
		[Bindable(true)]
		[XmlAttribute("IdKhoaChidinh")]
		public short? IdKhoaChidinh
		{
			get
			{
				return base.GetColumnValue<short?>(KcbChidinhcl.Columns.IdKhoaChidinh);
			}
			set
			{
				base.SetColumnValue(KcbChidinhcl.Columns.IdKhoaChidinh, value);
			}
		}

		// Token: 0x1700090B RID: 2315
		// (get) Token: 0x060017A5 RID: 6053 RVA: 0x00059860 File Offset: 0x00057A60
		// (set) Token: 0x060017A6 RID: 6054 RVA: 0x0005987D File Offset: 0x00057A7D
		[XmlAttribute("MaKhoaChidinh")]
		[Bindable(true)]
		public string MaKhoaChidinh
		{
			get
			{
				return base.GetColumnValue<string>(KcbChidinhcl.Columns.MaKhoaChidinh);
			}
			set
			{
				base.SetColumnValue(KcbChidinhcl.Columns.MaKhoaChidinh, value);
			}
		}

		// Token: 0x1700090C RID: 2316
		// (get) Token: 0x060017A7 RID: 6055 RVA: 0x00059890 File Offset: 0x00057A90
		// (set) Token: 0x060017A8 RID: 6056 RVA: 0x000598AD File Offset: 0x00057AAD
		[Bindable(true)]
		[XmlAttribute("MaChidinh")]
		public string MaChidinh
		{
			get
			{
				return base.GetColumnValue<string>(KcbChidinhcl.Columns.MaChidinh);
			}
			set
			{
				base.SetColumnValue(KcbChidinhcl.Columns.MaChidinh, value);
			}
		}

		// Token: 0x1700090D RID: 2317
		// (get) Token: 0x060017A9 RID: 6057 RVA: 0x000598C0 File Offset: 0x00057AC0
		// (set) Token: 0x060017AA RID: 6058 RVA: 0x000598DD File Offset: 0x00057ADD
		[Bindable(true)]
		[XmlAttribute("MaBenhpham")]
		public string MaBenhpham
		{
			get
			{
				return base.GetColumnValue<string>(KcbChidinhcl.Columns.MaBenhpham);
			}
			set
			{
				base.SetColumnValue(KcbChidinhcl.Columns.MaBenhpham, value);
			}
		}

		// Token: 0x1700090E RID: 2318
		// (get) Token: 0x060017AB RID: 6059 RVA: 0x000598F0 File Offset: 0x00057AF0
		// (set) Token: 0x060017AC RID: 6060 RVA: 0x0005990D File Offset: 0x00057B0D
		[XmlAttribute("IdDoituongKcb")]
		[Bindable(true)]
		public short? IdDoituongKcb
		{
			get
			{
				return base.GetColumnValue<short?>(KcbChidinhcl.Columns.IdDoituongKcb);
			}
			set
			{
				base.SetColumnValue(KcbChidinhcl.Columns.IdDoituongKcb, value);
			}
		}

		// Token: 0x1700090F RID: 2319
		// (get) Token: 0x060017AD RID: 6061 RVA: 0x00059924 File Offset: 0x00057B24
		// (set) Token: 0x060017AE RID: 6062 RVA: 0x00059941 File Offset: 0x00057B41
		[XmlAttribute("IdLoaidoituongKcb")]
		[Bindable(true)]
		public byte? IdLoaidoituongKcb
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbChidinhcl.Columns.IdLoaidoituongKcb);
			}
			set
			{
				base.SetColumnValue(KcbChidinhcl.Columns.IdLoaidoituongKcb, value);
			}
		}

		// Token: 0x17000910 RID: 2320
		// (get) Token: 0x060017AF RID: 6063 RVA: 0x00059958 File Offset: 0x00057B58
		// (set) Token: 0x060017B0 RID: 6064 RVA: 0x00059975 File Offset: 0x00057B75
		[Bindable(true)]
		[XmlAttribute("MaDoituongKcb")]
		public string MaDoituongKcb
		{
			get
			{
				return base.GetColumnValue<string>(KcbChidinhcl.Columns.MaDoituongKcb);
			}
			set
			{
				base.SetColumnValue(KcbChidinhcl.Columns.MaDoituongKcb, value);
			}
		}

		// Token: 0x17000911 RID: 2321
		// (get) Token: 0x060017B1 RID: 6065 RVA: 0x00059988 File Offset: 0x00057B88
		// (set) Token: 0x060017B2 RID: 6066 RVA: 0x000599A5 File Offset: 0x00057BA5
		[Bindable(true)]
		[XmlAttribute("KieuChidinh")]
		public byte? KieuChidinh
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbChidinhcl.Columns.KieuChidinh);
			}
			set
			{
				base.SetColumnValue(KcbChidinhcl.Columns.KieuChidinh, value);
			}
		}

		// Token: 0x17000912 RID: 2322
		// (get) Token: 0x060017B3 RID: 6067 RVA: 0x000599BC File Offset: 0x00057BBC
		// (set) Token: 0x060017B4 RID: 6068 RVA: 0x000599D9 File Offset: 0x00057BD9
		[XmlAttribute("IdLichsuDoituongKcb")]
		[Bindable(true)]
		public long? IdLichsuDoituongKcb
		{
			get
			{
				return base.GetColumnValue<long?>(KcbChidinhcl.Columns.IdLichsuDoituongKcb);
			}
			set
			{
				base.SetColumnValue(KcbChidinhcl.Columns.IdLichsuDoituongKcb, value);
			}
		}

		// Token: 0x17000913 RID: 2323
		// (get) Token: 0x060017B5 RID: 6069 RVA: 0x000599F0 File Offset: 0x00057BF0
		// (set) Token: 0x060017B6 RID: 6070 RVA: 0x00059A0D File Offset: 0x00057C0D
		[Bindable(true)]
		[XmlAttribute("MatheBhyt")]
		public string MatheBhyt
		{
			get
			{
				return base.GetColumnValue<string>(KcbChidinhcl.Columns.MatheBhyt);
			}
			set
			{
				base.SetColumnValue(KcbChidinhcl.Columns.MatheBhyt, value);
			}
		}

		// Token: 0x17000914 RID: 2324
		// (get) Token: 0x060017B7 RID: 6071 RVA: 0x00059A20 File Offset: 0x00057C20
		// (set) Token: 0x060017B8 RID: 6072 RVA: 0x00059A3D File Offset: 0x00057C3D
		[Bindable(true)]
		[XmlAttribute("IpMaytao")]
		public string IpMaytao
		{
			get
			{
				return base.GetColumnValue<string>(KcbChidinhcl.Columns.IpMaytao);
			}
			set
			{
				base.SetColumnValue(KcbChidinhcl.Columns.IpMaytao, value);
			}
		}

		// Token: 0x17000915 RID: 2325
		// (get) Token: 0x060017B9 RID: 6073 RVA: 0x00059A50 File Offset: 0x00057C50
		// (set) Token: 0x060017BA RID: 6074 RVA: 0x00059A6D File Offset: 0x00057C6D
		[XmlAttribute("IpMaysua")]
		[Bindable(true)]
		public string IpMaysua
		{
			get
			{
				return base.GetColumnValue<string>(KcbChidinhcl.Columns.IpMaysua);
			}
			set
			{
				base.SetColumnValue(KcbChidinhcl.Columns.IpMaysua, value);
			}
		}

		// Token: 0x17000916 RID: 2326
		// (get) Token: 0x060017BB RID: 6075 RVA: 0x00059A80 File Offset: 0x00057C80
		// (set) Token: 0x060017BC RID: 6076 RVA: 0x00059A9D File Offset: 0x00057C9D
		[Bindable(true)]
		[XmlAttribute("TenMaytao")]
		public string TenMaytao
		{
			get
			{
				return base.GetColumnValue<string>(KcbChidinhcl.Columns.TenMaytao);
			}
			set
			{
				base.SetColumnValue(KcbChidinhcl.Columns.TenMaytao, value);
			}
		}

		// Token: 0x17000917 RID: 2327
		// (get) Token: 0x060017BD RID: 6077 RVA: 0x00059AB0 File Offset: 0x00057CB0
		// (set) Token: 0x060017BE RID: 6078 RVA: 0x00059ACD File Offset: 0x00057CCD
		[Bindable(true)]
		[XmlAttribute("TenMaysua")]
		public string TenMaysua
		{
			get
			{
				return base.GetColumnValue<string>(KcbChidinhcl.Columns.TenMaysua);
			}
			set
			{
				base.SetColumnValue(KcbChidinhcl.Columns.TenMaysua, value);
			}
		}

		// Token: 0x17000918 RID: 2328
		// (get) Token: 0x060017BF RID: 6079 RVA: 0x00059AE0 File Offset: 0x00057CE0
		// (set) Token: 0x060017C0 RID: 6080 RVA: 0x00059AFD File Offset: 0x00057CFD
		[XmlAttribute("NguoigiaoMau")]
		[Bindable(true)]
		public string NguoigiaoMau
		{
			get
			{
				return base.GetColumnValue<string>(KcbChidinhcl.Columns.NguoigiaoMau);
			}
			set
			{
				base.SetColumnValue(KcbChidinhcl.Columns.NguoigiaoMau, value);
			}
		}

		// Token: 0x17000919 RID: 2329
		// (get) Token: 0x060017C1 RID: 6081 RVA: 0x00059B10 File Offset: 0x00057D10
		// (set) Token: 0x060017C2 RID: 6082 RVA: 0x00059B2D File Offset: 0x00057D2D
		[XmlAttribute("NguoinhanMau")]
		[Bindable(true)]
		public string NguoinhanMau
		{
			get
			{
				return base.GetColumnValue<string>(KcbChidinhcl.Columns.NguoinhanMau);
			}
			set
			{
				base.SetColumnValue(KcbChidinhcl.Columns.NguoinhanMau, value);
			}
		}

		// Token: 0x1700091A RID: 2330
		// (get) Token: 0x060017C3 RID: 6083 RVA: 0x00059B40 File Offset: 0x00057D40
		// (set) Token: 0x060017C4 RID: 6084 RVA: 0x00059B5D File Offset: 0x00057D5D
		[Bindable(true)]
		[XmlAttribute("MotaThem")]
		public string MotaThem
		{
			get
			{
				return base.GetColumnValue<string>(KcbChidinhcl.Columns.MotaThem);
			}
			set
			{
				base.SetColumnValue(KcbChidinhcl.Columns.MotaThem, value);
			}
		}

		// Token: 0x1700091B RID: 2331
		// (get) Token: 0x060017C5 RID: 6085 RVA: 0x00059B70 File Offset: 0x00057D70
		// (set) Token: 0x060017C6 RID: 6086 RVA: 0x00059B8D File Offset: 0x00057D8D
		[XmlAttribute("DaBangiaomau")]
		[Bindable(true)]
		public byte? DaBangiaomau
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbChidinhcl.Columns.DaBangiaomau);
			}
			set
			{
				base.SetColumnValue(KcbChidinhcl.Columns.DaBangiaomau, value);
			}
		}

		// Token: 0x1700091C RID: 2332
		// (get) Token: 0x060017C7 RID: 6087 RVA: 0x00059BA4 File Offset: 0x00057DA4
		// (set) Token: 0x060017C8 RID: 6088 RVA: 0x00059BC1 File Offset: 0x00057DC1
		[Bindable(true)]
		[XmlAttribute("LuongmauHoaly")]
		public int? LuongmauHoaly
		{
			get
			{
				return base.GetColumnValue<int?>(KcbChidinhcl.Columns.LuongmauHoaly);
			}
			set
			{
				base.SetColumnValue(KcbChidinhcl.Columns.LuongmauHoaly, value);
			}
		}

		// Token: 0x1700091D RID: 2333
		// (get) Token: 0x060017C9 RID: 6089 RVA: 0x00059BD8 File Offset: 0x00057DD8
		// (set) Token: 0x060017CA RID: 6090 RVA: 0x00059BF5 File Offset: 0x00057DF5
		[Bindable(true)]
		[XmlAttribute("LuongmauVisinh")]
		public int? LuongmauVisinh
		{
			get
			{
				return base.GetColumnValue<int?>(KcbChidinhcl.Columns.LuongmauVisinh);
			}
			set
			{
				base.SetColumnValue(KcbChidinhcl.Columns.LuongmauVisinh, value);
			}
		}

		// Token: 0x1700091E RID: 2334
		// (get) Token: 0x060017CB RID: 6091 RVA: 0x00059C0C File Offset: 0x00057E0C
		// (set) Token: 0x060017CC RID: 6092 RVA: 0x00059C29 File Offset: 0x00057E29
		[XmlAttribute("LuongmauGui")]
		[Bindable(true)]
		public int? LuongmauGui
		{
			get
			{
				return base.GetColumnValue<int?>(KcbChidinhcl.Columns.LuongmauGui);
			}
			set
			{
				base.SetColumnValue(KcbChidinhcl.Columns.LuongmauGui, value);
			}
		}

		// Token: 0x1700091F RID: 2335
		// (get) Token: 0x060017CD RID: 6093 RVA: 0x00059C40 File Offset: 0x00057E40
		// (set) Token: 0x060017CE RID: 6094 RVA: 0x00059C5D File Offset: 0x00057E5D
		[XmlAttribute("LuuMau")]
		[Bindable(true)]
		public byte? LuuMau
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbChidinhcl.Columns.LuuMau);
			}
			set
			{
				base.SetColumnValue(KcbChidinhcl.Columns.LuuMau, value);
			}
		}

		// Token: 0x17000920 RID: 2336
		// (get) Token: 0x060017CF RID: 6095 RVA: 0x00059C74 File Offset: 0x00057E74
		// (set) Token: 0x060017D0 RID: 6096 RVA: 0x00059C91 File Offset: 0x00057E91
		[Bindable(true)]
		[XmlAttribute("DieukienLuumau")]
		public string DieukienLuumau
		{
			get
			{
				return base.GetColumnValue<string>(KcbChidinhcl.Columns.DieukienLuumau);
			}
			set
			{
				base.SetColumnValue(KcbChidinhcl.Columns.DieukienLuumau, value);
			}
		}

		// Token: 0x17000921 RID: 2337
		// (get) Token: 0x060017D1 RID: 6097 RVA: 0x00059CA4 File Offset: 0x00057EA4
		// (set) Token: 0x060017D2 RID: 6098 RVA: 0x00059CC1 File Offset: 0x00057EC1
		[XmlAttribute("ThanhlyMau")]
		[Bindable(true)]
		public byte? ThanhlyMau
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbChidinhcl.Columns.ThanhlyMau);
			}
			set
			{
				base.SetColumnValue(KcbChidinhcl.Columns.ThanhlyMau, value);
			}
		}

		// Token: 0x17000922 RID: 2338
		// (get) Token: 0x060017D3 RID: 6099 RVA: 0x00059CD8 File Offset: 0x00057ED8
		// (set) Token: 0x060017D4 RID: 6100 RVA: 0x00059CF5 File Offset: 0x00057EF5
		[Bindable(true)]
		[XmlAttribute("NgayThanhly")]
		public DateTime? NgayThanhly
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbChidinhcl.Columns.NgayThanhly);
			}
			set
			{
				base.SetColumnValue(KcbChidinhcl.Columns.NgayThanhly, value);
			}
		}

		// Token: 0x17000923 RID: 2339
		// (get) Token: 0x060017D5 RID: 6101 RVA: 0x00059D0C File Offset: 0x00057F0C
		// (set) Token: 0x060017D6 RID: 6102 RVA: 0x00059D29 File Offset: 0x00057F29
		[Bindable(true)]
		[XmlAttribute("NguoiThanhly")]
		public string NguoiThanhly
		{
			get
			{
				return base.GetColumnValue<string>(KcbChidinhcl.Columns.NguoiThanhly);
			}
			set
			{
				base.SetColumnValue(KcbChidinhcl.Columns.NguoiThanhly, value);
			}
		}

		// Token: 0x17000924 RID: 2340
		// (get) Token: 0x060017D7 RID: 6103 RVA: 0x00059D3C File Offset: 0x00057F3C
		// (set) Token: 0x060017D8 RID: 6104 RVA: 0x00059D59 File Offset: 0x00057F59
		[Bindable(true)]
		[XmlAttribute("LastActionName")]
		public string LastActionName
		{
			get
			{
				return base.GetColumnValue<string>(KcbChidinhcl.Columns.LastActionName);
			}
			set
			{
				base.SetColumnValue(KcbChidinhcl.Columns.LastActionName, value);
			}
		}

		// Token: 0x060017D9 RID: 6105 RVA: 0x00059D6C File Offset: 0x00057F6C
		public static void Insert(long? varIdKham, long? varIdBuongGiuong, long? varIdDieutri, int? varIdKhoadieutri, string varMaLuotkham, long varIdBenhnhan, DateTime varNgayChidinh, short? varIdBacsiChidinh, short? varIdPhongChidinh, DateTime? varNgayThanhtoan, byte varTrangthaiThanhtoan, byte? varTrangThai, string varNguoiTao, DateTime? varNgayTao, string varNguoiSua, DateTime? varNgaySua, byte? varTinhtrangIn, string varBarcode, byte? varNoitru, short? varIdKhoaChidinh, string varMaKhoaChidinh, string varMaChidinh, string varMaBenhpham, short? varIdDoituongKcb, byte? varIdLoaidoituongKcb, string varMaDoituongKcb, byte? varKieuChidinh, long? varIdLichsuDoituongKcb, string varMatheBhyt, string varIpMaytao, string varIpMaysua, string varTenMaytao, string varTenMaysua, string varNguoigiaoMau, string varNguoinhanMau, string varMotaThem, byte? varDaBangiaomau, int? varLuongmauHoaly, int? varLuongmauVisinh, int? varLuongmauGui, byte? varLuuMau, string varDieukienLuumau, byte? varThanhlyMau, DateTime? varNgayThanhly, string varNguoiThanhly, string varLastActionName)
		{
			KcbChidinhcl kcbChidinhcl = new KcbChidinhcl();
			kcbChidinhcl.IdKham = varIdKham;
			kcbChidinhcl.IdBuongGiuong = varIdBuongGiuong;
			kcbChidinhcl.IdDieutri = varIdDieutri;
			kcbChidinhcl.IdKhoadieutri = varIdKhoadieutri;
			kcbChidinhcl.MaLuotkham = varMaLuotkham;
			kcbChidinhcl.IdBenhnhan = varIdBenhnhan;
			kcbChidinhcl.NgayChidinh = varNgayChidinh;
			kcbChidinhcl.IdBacsiChidinh = varIdBacsiChidinh;
			kcbChidinhcl.IdPhongChidinh = varIdPhongChidinh;
			kcbChidinhcl.NgayThanhtoan = varNgayThanhtoan;
			kcbChidinhcl.TrangthaiThanhtoan = varTrangthaiThanhtoan;
			kcbChidinhcl.TrangThai = varTrangThai;
			kcbChidinhcl.NguoiTao = varNguoiTao;
			kcbChidinhcl.NgayTao = varNgayTao;
			kcbChidinhcl.NguoiSua = varNguoiSua;
			kcbChidinhcl.NgaySua = varNgaySua;
			kcbChidinhcl.TinhtrangIn = varTinhtrangIn;
			kcbChidinhcl.Barcode = varBarcode;
			kcbChidinhcl.Noitru = varNoitru;
			kcbChidinhcl.IdKhoaChidinh = varIdKhoaChidinh;
			kcbChidinhcl.MaKhoaChidinh = varMaKhoaChidinh;
			kcbChidinhcl.MaChidinh = varMaChidinh;
			kcbChidinhcl.MaBenhpham = varMaBenhpham;
			kcbChidinhcl.IdDoituongKcb = varIdDoituongKcb;
			kcbChidinhcl.IdLoaidoituongKcb = varIdLoaidoituongKcb;
			kcbChidinhcl.MaDoituongKcb = varMaDoituongKcb;
			kcbChidinhcl.KieuChidinh = varKieuChidinh;
			kcbChidinhcl.IdLichsuDoituongKcb = varIdLichsuDoituongKcb;
			kcbChidinhcl.MatheBhyt = varMatheBhyt;
			kcbChidinhcl.IpMaytao = varIpMaytao;
			kcbChidinhcl.IpMaysua = varIpMaysua;
			kcbChidinhcl.TenMaytao = varTenMaytao;
			kcbChidinhcl.TenMaysua = varTenMaysua;
			kcbChidinhcl.NguoigiaoMau = varNguoigiaoMau;
			kcbChidinhcl.NguoinhanMau = varNguoinhanMau;
			kcbChidinhcl.MotaThem = varMotaThem;
			kcbChidinhcl.DaBangiaomau = varDaBangiaomau;
			kcbChidinhcl.LuongmauHoaly = varLuongmauHoaly;
			kcbChidinhcl.LuongmauVisinh = varLuongmauVisinh;
			kcbChidinhcl.LuongmauGui = varLuongmauGui;
			kcbChidinhcl.LuuMau = varLuuMau;
			kcbChidinhcl.DieukienLuumau = varDieukienLuumau;
			kcbChidinhcl.ThanhlyMau = varThanhlyMau;
			kcbChidinhcl.NgayThanhly = varNgayThanhly;
			kcbChidinhcl.NguoiThanhly = varNguoiThanhly;
			kcbChidinhcl.LastActionName = varLastActionName;
			if (HttpContext.Current != null)
			{
				kcbChidinhcl.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbChidinhcl.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x060017DA RID: 6106 RVA: 0x00059F5C File Offset: 0x0005815C
		public static void Update(long varIdChidinh, long? varIdKham, long? varIdBuongGiuong, long? varIdDieutri, int? varIdKhoadieutri, string varMaLuotkham, long varIdBenhnhan, DateTime varNgayChidinh, short? varIdBacsiChidinh, short? varIdPhongChidinh, DateTime? varNgayThanhtoan, byte varTrangthaiThanhtoan, byte? varTrangThai, string varNguoiTao, DateTime? varNgayTao, string varNguoiSua, DateTime? varNgaySua, byte? varTinhtrangIn, string varBarcode, byte? varNoitru, short? varIdKhoaChidinh, string varMaKhoaChidinh, string varMaChidinh, string varMaBenhpham, short? varIdDoituongKcb, byte? varIdLoaidoituongKcb, string varMaDoituongKcb, byte? varKieuChidinh, long? varIdLichsuDoituongKcb, string varMatheBhyt, string varIpMaytao, string varIpMaysua, string varTenMaytao, string varTenMaysua, string varNguoigiaoMau, string varNguoinhanMau, string varMotaThem, byte? varDaBangiaomau, int? varLuongmauHoaly, int? varLuongmauVisinh, int? varLuongmauGui, byte? varLuuMau, string varDieukienLuumau, byte? varThanhlyMau, DateTime? varNgayThanhly, string varNguoiThanhly, string varLastActionName)
		{
			KcbChidinhcl kcbChidinhcl = new KcbChidinhcl();
			kcbChidinhcl.IdChidinh = varIdChidinh;
			kcbChidinhcl.IdKham = varIdKham;
			kcbChidinhcl.IdBuongGiuong = varIdBuongGiuong;
			kcbChidinhcl.IdDieutri = varIdDieutri;
			kcbChidinhcl.IdKhoadieutri = varIdKhoadieutri;
			kcbChidinhcl.MaLuotkham = varMaLuotkham;
			kcbChidinhcl.IdBenhnhan = varIdBenhnhan;
			kcbChidinhcl.NgayChidinh = varNgayChidinh;
			kcbChidinhcl.IdBacsiChidinh = varIdBacsiChidinh;
			kcbChidinhcl.IdPhongChidinh = varIdPhongChidinh;
			kcbChidinhcl.NgayThanhtoan = varNgayThanhtoan;
			kcbChidinhcl.TrangthaiThanhtoan = varTrangthaiThanhtoan;
			kcbChidinhcl.TrangThai = varTrangThai;
			kcbChidinhcl.NguoiTao = varNguoiTao;
			kcbChidinhcl.NgayTao = varNgayTao;
			kcbChidinhcl.NguoiSua = varNguoiSua;
			kcbChidinhcl.NgaySua = varNgaySua;
			kcbChidinhcl.TinhtrangIn = varTinhtrangIn;
			kcbChidinhcl.Barcode = varBarcode;
			kcbChidinhcl.Noitru = varNoitru;
			kcbChidinhcl.IdKhoaChidinh = varIdKhoaChidinh;
			kcbChidinhcl.MaKhoaChidinh = varMaKhoaChidinh;
			kcbChidinhcl.MaChidinh = varMaChidinh;
			kcbChidinhcl.MaBenhpham = varMaBenhpham;
			kcbChidinhcl.IdDoituongKcb = varIdDoituongKcb;
			kcbChidinhcl.IdLoaidoituongKcb = varIdLoaidoituongKcb;
			kcbChidinhcl.MaDoituongKcb = varMaDoituongKcb;
			kcbChidinhcl.KieuChidinh = varKieuChidinh;
			kcbChidinhcl.IdLichsuDoituongKcb = varIdLichsuDoituongKcb;
			kcbChidinhcl.MatheBhyt = varMatheBhyt;
			kcbChidinhcl.IpMaytao = varIpMaytao;
			kcbChidinhcl.IpMaysua = varIpMaysua;
			kcbChidinhcl.TenMaytao = varTenMaytao;
			kcbChidinhcl.TenMaysua = varTenMaysua;
			kcbChidinhcl.NguoigiaoMau = varNguoigiaoMau;
			kcbChidinhcl.NguoinhanMau = varNguoinhanMau;
			kcbChidinhcl.MotaThem = varMotaThem;
			kcbChidinhcl.DaBangiaomau = varDaBangiaomau;
			kcbChidinhcl.LuongmauHoaly = varLuongmauHoaly;
			kcbChidinhcl.LuongmauVisinh = varLuongmauVisinh;
			kcbChidinhcl.LuongmauGui = varLuongmauGui;
			kcbChidinhcl.LuuMau = varLuuMau;
			kcbChidinhcl.DieukienLuumau = varDieukienLuumau;
			kcbChidinhcl.ThanhlyMau = varThanhlyMau;
			kcbChidinhcl.NgayThanhly = varNgayThanhly;
			kcbChidinhcl.NguoiThanhly = varNguoiThanhly;
			kcbChidinhcl.LastActionName = varLastActionName;
			kcbChidinhcl.IsNew = false;
			if (HttpContext.Current != null)
			{
				kcbChidinhcl.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbChidinhcl.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000925 RID: 2341
		// (get) Token: 0x060017DB RID: 6107 RVA: 0x0005A15C File Offset: 0x0005835C
		public static TableSchema.TableColumn IdChidinhColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[0];
			}
		}

		// Token: 0x17000926 RID: 2342
		// (get) Token: 0x060017DC RID: 6108 RVA: 0x0005A180 File Offset: 0x00058380
		public static TableSchema.TableColumn IdKhamColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[1];
			}
		}

		// Token: 0x17000927 RID: 2343
		// (get) Token: 0x060017DD RID: 6109 RVA: 0x0005A1A4 File Offset: 0x000583A4
		public static TableSchema.TableColumn IdBuongGiuongColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[2];
			}
		}

		// Token: 0x17000928 RID: 2344
		// (get) Token: 0x060017DE RID: 6110 RVA: 0x0005A1C8 File Offset: 0x000583C8
		public static TableSchema.TableColumn IdDieutriColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[3];
			}
		}

		// Token: 0x17000929 RID: 2345
		// (get) Token: 0x060017DF RID: 6111 RVA: 0x0005A1EC File Offset: 0x000583EC
		public static TableSchema.TableColumn IdKhoadieutriColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[4];
			}
		}

		// Token: 0x1700092A RID: 2346
		// (get) Token: 0x060017E0 RID: 6112 RVA: 0x0005A210 File Offset: 0x00058410
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[5];
			}
		}

		// Token: 0x1700092B RID: 2347
		// (get) Token: 0x060017E1 RID: 6113 RVA: 0x0005A234 File Offset: 0x00058434
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[6];
			}
		}

		// Token: 0x1700092C RID: 2348
		// (get) Token: 0x060017E2 RID: 6114 RVA: 0x0005A258 File Offset: 0x00058458
		public static TableSchema.TableColumn NgayChidinhColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[7];
			}
		}

		// Token: 0x1700092D RID: 2349
		// (get) Token: 0x060017E3 RID: 6115 RVA: 0x0005A27C File Offset: 0x0005847C
		public static TableSchema.TableColumn IdBacsiChidinhColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[8];
			}
		}

		// Token: 0x1700092E RID: 2350
		// (get) Token: 0x060017E4 RID: 6116 RVA: 0x0005A2A0 File Offset: 0x000584A0
		public static TableSchema.TableColumn IdPhongChidinhColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[9];
			}
		}

		// Token: 0x1700092F RID: 2351
		// (get) Token: 0x060017E5 RID: 6117 RVA: 0x0005A2C4 File Offset: 0x000584C4
		public static TableSchema.TableColumn NgayThanhtoanColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[10];
			}
		}

		// Token: 0x17000930 RID: 2352
		// (get) Token: 0x060017E6 RID: 6118 RVA: 0x0005A2E8 File Offset: 0x000584E8
		public static TableSchema.TableColumn TrangthaiThanhtoanColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[11];
			}
		}

		// Token: 0x17000931 RID: 2353
		// (get) Token: 0x060017E7 RID: 6119 RVA: 0x0005A30C File Offset: 0x0005850C
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[12];
			}
		}

		// Token: 0x17000932 RID: 2354
		// (get) Token: 0x060017E8 RID: 6120 RVA: 0x0005A330 File Offset: 0x00058530
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[13];
			}
		}

		// Token: 0x17000933 RID: 2355
		// (get) Token: 0x060017E9 RID: 6121 RVA: 0x0005A354 File Offset: 0x00058554
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[14];
			}
		}

		// Token: 0x17000934 RID: 2356
		// (get) Token: 0x060017EA RID: 6122 RVA: 0x0005A378 File Offset: 0x00058578
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[15];
			}
		}

		// Token: 0x17000935 RID: 2357
		// (get) Token: 0x060017EB RID: 6123 RVA: 0x0005A39C File Offset: 0x0005859C
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[16];
			}
		}

		// Token: 0x17000936 RID: 2358
		// (get) Token: 0x060017EC RID: 6124 RVA: 0x0005A3C0 File Offset: 0x000585C0
		public static TableSchema.TableColumn TinhtrangInColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[17];
			}
		}

		// Token: 0x17000937 RID: 2359
		// (get) Token: 0x060017ED RID: 6125 RVA: 0x0005A3E4 File Offset: 0x000585E4
		public static TableSchema.TableColumn BarcodeColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[18];
			}
		}

		// Token: 0x17000938 RID: 2360
		// (get) Token: 0x060017EE RID: 6126 RVA: 0x0005A408 File Offset: 0x00058608
		public static TableSchema.TableColumn NoitruColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[19];
			}
		}

		// Token: 0x17000939 RID: 2361
		// (get) Token: 0x060017EF RID: 6127 RVA: 0x0005A42C File Offset: 0x0005862C
		public static TableSchema.TableColumn IdKhoaChidinhColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[20];
			}
		}

		// Token: 0x1700093A RID: 2362
		// (get) Token: 0x060017F0 RID: 6128 RVA: 0x0005A450 File Offset: 0x00058650
		public static TableSchema.TableColumn MaKhoaChidinhColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[21];
			}
		}

		// Token: 0x1700093B RID: 2363
		// (get) Token: 0x060017F1 RID: 6129 RVA: 0x0005A474 File Offset: 0x00058674
		public static TableSchema.TableColumn MaChidinhColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[22];
			}
		}

		// Token: 0x1700093C RID: 2364
		// (get) Token: 0x060017F2 RID: 6130 RVA: 0x0005A498 File Offset: 0x00058698
		public static TableSchema.TableColumn MaBenhphamColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[23];
			}
		}

		// Token: 0x1700093D RID: 2365
		// (get) Token: 0x060017F3 RID: 6131 RVA: 0x0005A4BC File Offset: 0x000586BC
		public static TableSchema.TableColumn IdDoituongKcbColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[24];
			}
		}

		// Token: 0x1700093E RID: 2366
		// (get) Token: 0x060017F4 RID: 6132 RVA: 0x0005A4E0 File Offset: 0x000586E0
		public static TableSchema.TableColumn IdLoaidoituongKcbColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[25];
			}
		}

		// Token: 0x1700093F RID: 2367
		// (get) Token: 0x060017F5 RID: 6133 RVA: 0x0005A504 File Offset: 0x00058704
		public static TableSchema.TableColumn MaDoituongKcbColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[26];
			}
		}

		// Token: 0x17000940 RID: 2368
		// (get) Token: 0x060017F6 RID: 6134 RVA: 0x0005A528 File Offset: 0x00058728
		public static TableSchema.TableColumn KieuChidinhColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[27];
			}
		}

		// Token: 0x17000941 RID: 2369
		// (get) Token: 0x060017F7 RID: 6135 RVA: 0x0005A54C File Offset: 0x0005874C
		public static TableSchema.TableColumn IdLichsuDoituongKcbColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[28];
			}
		}

		// Token: 0x17000942 RID: 2370
		// (get) Token: 0x060017F8 RID: 6136 RVA: 0x0005A570 File Offset: 0x00058770
		public static TableSchema.TableColumn MatheBhytColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[29];
			}
		}

		// Token: 0x17000943 RID: 2371
		// (get) Token: 0x060017F9 RID: 6137 RVA: 0x0005A594 File Offset: 0x00058794
		public static TableSchema.TableColumn IpMaytaoColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[30];
			}
		}

		// Token: 0x17000944 RID: 2372
		// (get) Token: 0x060017FA RID: 6138 RVA: 0x0005A5B8 File Offset: 0x000587B8
		public static TableSchema.TableColumn IpMaysuaColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[31];
			}
		}

		// Token: 0x17000945 RID: 2373
		// (get) Token: 0x060017FB RID: 6139 RVA: 0x0005A5DC File Offset: 0x000587DC
		public static TableSchema.TableColumn TenMaytaoColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[32];
			}
		}

		// Token: 0x17000946 RID: 2374
		// (get) Token: 0x060017FC RID: 6140 RVA: 0x0005A600 File Offset: 0x00058800
		public static TableSchema.TableColumn TenMaysuaColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[33];
			}
		}

		// Token: 0x17000947 RID: 2375
		// (get) Token: 0x060017FD RID: 6141 RVA: 0x0005A624 File Offset: 0x00058824
		public static TableSchema.TableColumn NguoigiaoMauColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[34];
			}
		}

		// Token: 0x17000948 RID: 2376
		// (get) Token: 0x060017FE RID: 6142 RVA: 0x0005A648 File Offset: 0x00058848
		public static TableSchema.TableColumn NguoinhanMauColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[35];
			}
		}

		// Token: 0x17000949 RID: 2377
		// (get) Token: 0x060017FF RID: 6143 RVA: 0x0005A66C File Offset: 0x0005886C
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[36];
			}
		}

		// Token: 0x1700094A RID: 2378
		// (get) Token: 0x06001800 RID: 6144 RVA: 0x0005A690 File Offset: 0x00058890
		public static TableSchema.TableColumn DaBangiaomauColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[37];
			}
		}

		// Token: 0x1700094B RID: 2379
		// (get) Token: 0x06001801 RID: 6145 RVA: 0x0005A6B4 File Offset: 0x000588B4
		public static TableSchema.TableColumn LuongmauHoalyColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[38];
			}
		}

		// Token: 0x1700094C RID: 2380
		// (get) Token: 0x06001802 RID: 6146 RVA: 0x0005A6D8 File Offset: 0x000588D8
		public static TableSchema.TableColumn LuongmauVisinhColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[39];
			}
		}

		// Token: 0x1700094D RID: 2381
		// (get) Token: 0x06001803 RID: 6147 RVA: 0x0005A6FC File Offset: 0x000588FC
		public static TableSchema.TableColumn LuongmauGuiColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[40];
			}
		}

		// Token: 0x1700094E RID: 2382
		// (get) Token: 0x06001804 RID: 6148 RVA: 0x0005A720 File Offset: 0x00058920
		public static TableSchema.TableColumn LuuMauColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[41];
			}
		}

		// Token: 0x1700094F RID: 2383
		// (get) Token: 0x06001805 RID: 6149 RVA: 0x0005A744 File Offset: 0x00058944
		public static TableSchema.TableColumn DieukienLuumauColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[42];
			}
		}

		// Token: 0x17000950 RID: 2384
		// (get) Token: 0x06001806 RID: 6150 RVA: 0x0005A768 File Offset: 0x00058968
		public static TableSchema.TableColumn ThanhlyMauColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[43];
			}
		}

		// Token: 0x17000951 RID: 2385
		// (get) Token: 0x06001807 RID: 6151 RVA: 0x0005A78C File Offset: 0x0005898C
		public static TableSchema.TableColumn NgayThanhlyColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[44];
			}
		}

		// Token: 0x17000952 RID: 2386
		// (get) Token: 0x06001808 RID: 6152 RVA: 0x0005A7B0 File Offset: 0x000589B0
		public static TableSchema.TableColumn NguoiThanhlyColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[45];
			}
		}

		// Token: 0x17000953 RID: 2387
		// (get) Token: 0x06001809 RID: 6153 RVA: 0x0005A7D4 File Offset: 0x000589D4
		public static TableSchema.TableColumn LastActionNameColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[46];
			}
		}

		// Token: 0x0600180A RID: 6154 RVA: 0x0005A7F8 File Offset: 0x000589F8
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x0600180B RID: 6155 RVA: 0x0005A810 File Offset: 0x00058A10
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x0600180C RID: 6156 RVA: 0x0005A828 File Offset: 0x00058A28
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x0600180D RID: 6157 RVA: 0x0005A830 File Offset: 0x00058A30
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600180E RID: 6158 RVA: 0x0005A839 File Offset: 0x00058A39
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600180F RID: 6159 RVA: 0x0005A842 File Offset: 0x00058A42
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001810 RID: 6160 RVA: 0x0005A84C File Offset: 0x00058A4C
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06001811 RID: 6161 RVA: 0x0005A864 File Offset: 0x00058A64
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06001812 RID: 6162 RVA: 0x0005A87C File Offset: 0x00058A7C
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06001813 RID: 6163 RVA: 0x0005A894 File Offset: 0x00058A94
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06001814 RID: 6164 RVA: 0x0005A8AC File Offset: 0x00058AAC
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06001815 RID: 6165 RVA: 0x0005A8C4 File Offset: 0x00058AC4
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06001816 RID: 6166 RVA: 0x0005A8DB File Offset: 0x00058ADB
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06001817 RID: 6167 RVA: 0x0005A8E3 File Offset: 0x00058AE3
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06001818 RID: 6168 RVA: 0x0005A8EB File Offset: 0x00058AEB
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06001819 RID: 6169 RVA: 0x0005A8F4 File Offset: 0x00058AF4
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x0600181A RID: 6170 RVA: 0x0005A90C File Offset: 0x00058B0C
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x0600181B RID: 6171 RVA: 0x0005A924 File Offset: 0x00058B24
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x0600181C RID: 6172 RVA: 0x0005A93C File Offset: 0x00058B3C
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x0600181D RID: 6173 RVA: 0x0005A953 File Offset: 0x00058B53
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x0600181E RID: 6174 RVA: 0x0005A960 File Offset: 0x00058B60
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x0600181F RID: 6175 RVA: 0x0005A978 File Offset: 0x00058B78
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06001820 RID: 6176 RVA: 0x0005A990 File Offset: 0x00058B90
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06001821 RID: 6177 RVA: 0x0005A9A8 File Offset: 0x00058BA8
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06001822 RID: 6178 RVA: 0x0005A9C0 File Offset: 0x00058BC0
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06001823 RID: 6179 RVA: 0x0005A9D8 File Offset: 0x00058BD8
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06001824 RID: 6180 RVA: 0x0005A9E4 File Offset: 0x00058BE4
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06001825 RID: 6181 RVA: 0x0005A9FB File Offset: 0x00058BFB
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06001826 RID: 6182 RVA: 0x0005AA04 File Offset: 0x00058C04
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06001827 RID: 6183 RVA: 0x0005AA10 File Offset: 0x00058C10
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06001828 RID: 6184 RVA: 0x0005AA27 File Offset: 0x00058C27
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06001829 RID: 6185 RVA: 0x0005AA2F File Offset: 0x00058C2F
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x0600182A RID: 6186 RVA: 0x0005AA37 File Offset: 0x00058C37
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x0600182B RID: 6187 RVA: 0x0005AA40 File Offset: 0x00058C40
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x0600182C RID: 6188 RVA: 0x0005AA57 File Offset: 0x00058C57
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x0600182D RID: 6189 RVA: 0x0005AA60 File Offset: 0x00058C60
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x0600182E RID: 6190 RVA: 0x0005AA77 File Offset: 0x00058C77
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x0600182F RID: 6191 RVA: 0x0005AA80 File Offset: 0x00058C80
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06001830 RID: 6192 RVA: 0x0005AA98 File Offset: 0x00058C98
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06001831 RID: 6193 RVA: 0x0005AAB0 File Offset: 0x00058CB0
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020000BC RID: 188
		public struct Columns
		{
			// Token: 0x04000524 RID: 1316
			public static string IdChidinh = "id_chidinh";

			// Token: 0x04000525 RID: 1317
			public static string IdKham = "id_kham";

			// Token: 0x04000526 RID: 1318
			public static string IdBuongGiuong = "id_buong_giuong";

			// Token: 0x04000527 RID: 1319
			public static string IdDieutri = "id_dieutri";

			// Token: 0x04000528 RID: 1320
			public static string IdKhoadieutri = "id_khoadieutri";

			// Token: 0x04000529 RID: 1321
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x0400052A RID: 1322
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x0400052B RID: 1323
			public static string NgayChidinh = "ngay_chidinh";

			// Token: 0x0400052C RID: 1324
			public static string IdBacsiChidinh = "id_bacsi_chidinh";

			// Token: 0x0400052D RID: 1325
			public static string IdPhongChidinh = "id_phong_chidinh";

			// Token: 0x0400052E RID: 1326
			public static string NgayThanhtoan = "ngay_thanhtoan";

			// Token: 0x0400052F RID: 1327
			public static string TrangthaiThanhtoan = "trangthai_thanhtoan";

			// Token: 0x04000530 RID: 1328
			public static string TrangThai = "trang_thai";

			// Token: 0x04000531 RID: 1329
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000532 RID: 1330
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000533 RID: 1331
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000534 RID: 1332
			public static string NgaySua = "ngay_sua";

			// Token: 0x04000535 RID: 1333
			public static string TinhtrangIn = "tinhtrang_in";

			// Token: 0x04000536 RID: 1334
			public static string Barcode = "barcode";

			// Token: 0x04000537 RID: 1335
			public static string Noitru = "noitru";

			// Token: 0x04000538 RID: 1336
			public static string IdKhoaChidinh = "id_khoa_chidinh";

			// Token: 0x04000539 RID: 1337
			public static string MaKhoaChidinh = "ma_khoa_chidinh";

			// Token: 0x0400053A RID: 1338
			public static string MaChidinh = "ma_chidinh";

			// Token: 0x0400053B RID: 1339
			public static string MaBenhpham = "ma_benhpham";

			// Token: 0x0400053C RID: 1340
			public static string IdDoituongKcb = "id_doituong_kcb";

			// Token: 0x0400053D RID: 1341
			public static string IdLoaidoituongKcb = "id_loaidoituong_kcb";

			// Token: 0x0400053E RID: 1342
			public static string MaDoituongKcb = "ma_doituong_kcb";

			// Token: 0x0400053F RID: 1343
			public static string KieuChidinh = "kieu_chidinh";

			// Token: 0x04000540 RID: 1344
			public static string IdLichsuDoituongKcb = "id_lichsu_doituong_Kcb";

			// Token: 0x04000541 RID: 1345
			public static string MatheBhyt = "mathe_bhyt";

			// Token: 0x04000542 RID: 1346
			public static string IpMaytao = "ip_maytao";

			// Token: 0x04000543 RID: 1347
			public static string IpMaysua = "ip_maysua";

			// Token: 0x04000544 RID: 1348
			public static string TenMaytao = "ten_maytao";

			// Token: 0x04000545 RID: 1349
			public static string TenMaysua = "ten_maysua";

			// Token: 0x04000546 RID: 1350
			public static string NguoigiaoMau = "nguoigiao_mau";

			// Token: 0x04000547 RID: 1351
			public static string NguoinhanMau = "nguoinhan_mau";

			// Token: 0x04000548 RID: 1352
			public static string MotaThem = "mota_them";

			// Token: 0x04000549 RID: 1353
			public static string DaBangiaomau = "da_bangiaomau";

			// Token: 0x0400054A RID: 1354
			public static string LuongmauHoaly = "luongmau_hoaly";

			// Token: 0x0400054B RID: 1355
			public static string LuongmauVisinh = "luongmau_visinh";

			// Token: 0x0400054C RID: 1356
			public static string LuongmauGui = "luongmau_gui";

			// Token: 0x0400054D RID: 1357
			public static string LuuMau = "luu_mau";

			// Token: 0x0400054E RID: 1358
			public static string DieukienLuumau = "dieukien_luumau";

			// Token: 0x0400054F RID: 1359
			public static string ThanhlyMau = "thanhly_mau";

			// Token: 0x04000550 RID: 1360
			public static string NgayThanhly = "ngay_thanhly";

			// Token: 0x04000551 RID: 1361
			public static string NguoiThanhly = "nguoi_thanhly";

			// Token: 0x04000552 RID: 1362
			public static string LastActionName = "LastActionName";
		}
	}
}
