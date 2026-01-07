using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200008F RID: 143
	[Serializable]
	public class KcbChidinhcl : ActiveRecord<KcbChidinhcl>, IActiveRecord, IRecordBase
	{
		// Token: 0x06001031 RID: 4145 RVA: 0x0003AE5C File Offset: 0x0003905C
		public KcbChidinhcl()
		{
			KcbChidinhcl.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06001032 RID: 4146 RVA: 0x0003AE7B File Offset: 0x0003907B
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06001033 RID: 4147 RVA: 0x0003AE88 File Offset: 0x00039088
		public KcbChidinhcl(bool useDatabaseDefaults)
		{
			KcbChidinhcl.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06001034 RID: 4148 RVA: 0x0003AEBA File Offset: 0x000390BA
		public KcbChidinhcl(object keyID)
		{
			KcbChidinhcl.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06001035 RID: 4149 RVA: 0x0003AEDA File Offset: 0x000390DA
		public KcbChidinhcl(string columnName, object columnValue)
		{
			KcbChidinhcl.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06001036 RID: 4150 RVA: 0x0003AEFB File Offset: 0x000390FB
		protected static void SetSQLProps()
		{
			KcbChidinhcl.GetTableSchema();
		}

		// Token: 0x06001037 RID: 4151 RVA: 0x0003AF04 File Offset: 0x00039104
		public static Query CreateQuery()
		{
			return new Query(KcbChidinhcl.Schema);
		}

		// Token: 0x170005C4 RID: 1476
		// (get) Token: 0x06001038 RID: 4152 RVA: 0x0003AF20 File Offset: 0x00039120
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

		// Token: 0x06001039 RID: 4153 RVA: 0x0003AF4C File Offset: 0x0003914C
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

		// Token: 0x170005C5 RID: 1477
		// (get) Token: 0x0600103A RID: 4154 RVA: 0x0003C690 File Offset: 0x0003A890
		// (set) Token: 0x0600103B RID: 4155 RVA: 0x0003C6AD File Offset: 0x0003A8AD
		[Bindable(true)]
		[XmlAttribute("IdChidinh")]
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

		// Token: 0x170005C6 RID: 1478
		// (get) Token: 0x0600103C RID: 4156 RVA: 0x0003C6C4 File Offset: 0x0003A8C4
		// (set) Token: 0x0600103D RID: 4157 RVA: 0x0003C6E1 File Offset: 0x0003A8E1
		[XmlAttribute("IdKham")]
		[Bindable(true)]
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

		// Token: 0x170005C7 RID: 1479
		// (get) Token: 0x0600103E RID: 4158 RVA: 0x0003C6F8 File Offset: 0x0003A8F8
		// (set) Token: 0x0600103F RID: 4159 RVA: 0x0003C715 File Offset: 0x0003A915
		[Bindable(true)]
		[XmlAttribute("IdBuongGiuong")]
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

		// Token: 0x170005C8 RID: 1480
		// (get) Token: 0x06001040 RID: 4160 RVA: 0x0003C72C File Offset: 0x0003A92C
		// (set) Token: 0x06001041 RID: 4161 RVA: 0x0003C749 File Offset: 0x0003A949
		[XmlAttribute("IdDieutri")]
		[Bindable(true)]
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

		// Token: 0x170005C9 RID: 1481
		// (get) Token: 0x06001042 RID: 4162 RVA: 0x0003C760 File Offset: 0x0003A960
		// (set) Token: 0x06001043 RID: 4163 RVA: 0x0003C77D File Offset: 0x0003A97D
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

		// Token: 0x170005CA RID: 1482
		// (get) Token: 0x06001044 RID: 4164 RVA: 0x0003C794 File Offset: 0x0003A994
		// (set) Token: 0x06001045 RID: 4165 RVA: 0x0003C7B1 File Offset: 0x0003A9B1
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

		// Token: 0x170005CB RID: 1483
		// (get) Token: 0x06001046 RID: 4166 RVA: 0x0003C7C4 File Offset: 0x0003A9C4
		// (set) Token: 0x06001047 RID: 4167 RVA: 0x0003C7E1 File Offset: 0x0003A9E1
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

		// Token: 0x170005CC RID: 1484
		// (get) Token: 0x06001048 RID: 4168 RVA: 0x0003C7F8 File Offset: 0x0003A9F8
		// (set) Token: 0x06001049 RID: 4169 RVA: 0x0003C815 File Offset: 0x0003AA15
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

		// Token: 0x170005CD RID: 1485
		// (get) Token: 0x0600104A RID: 4170 RVA: 0x0003C82C File Offset: 0x0003AA2C
		// (set) Token: 0x0600104B RID: 4171 RVA: 0x0003C849 File Offset: 0x0003AA49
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

		// Token: 0x170005CE RID: 1486
		// (get) Token: 0x0600104C RID: 4172 RVA: 0x0003C860 File Offset: 0x0003AA60
		// (set) Token: 0x0600104D RID: 4173 RVA: 0x0003C87D File Offset: 0x0003AA7D
		[Bindable(true)]
		[XmlAttribute("IdPhongChidinh")]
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

		// Token: 0x170005CF RID: 1487
		// (get) Token: 0x0600104E RID: 4174 RVA: 0x0003C894 File Offset: 0x0003AA94
		// (set) Token: 0x0600104F RID: 4175 RVA: 0x0003C8B1 File Offset: 0x0003AAB1
		[Bindable(true)]
		[XmlAttribute("NgayThanhtoan")]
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

		// Token: 0x170005D0 RID: 1488
		// (get) Token: 0x06001050 RID: 4176 RVA: 0x0003C8C8 File Offset: 0x0003AAC8
		// (set) Token: 0x06001051 RID: 4177 RVA: 0x0003C8E5 File Offset: 0x0003AAE5
		[XmlAttribute("TrangthaiThanhtoan")]
		[Bindable(true)]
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

		// Token: 0x170005D1 RID: 1489
		// (get) Token: 0x06001052 RID: 4178 RVA: 0x0003C8FC File Offset: 0x0003AAFC
		// (set) Token: 0x06001053 RID: 4179 RVA: 0x0003C919 File Offset: 0x0003AB19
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

		// Token: 0x170005D2 RID: 1490
		// (get) Token: 0x06001054 RID: 4180 RVA: 0x0003C930 File Offset: 0x0003AB30
		// (set) Token: 0x06001055 RID: 4181 RVA: 0x0003C94D File Offset: 0x0003AB4D
		[Bindable(true)]
		[XmlAttribute("NguoiTao")]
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

		// Token: 0x170005D3 RID: 1491
		// (get) Token: 0x06001056 RID: 4182 RVA: 0x0003C960 File Offset: 0x0003AB60
		// (set) Token: 0x06001057 RID: 4183 RVA: 0x0003C97D File Offset: 0x0003AB7D
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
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

		// Token: 0x170005D4 RID: 1492
		// (get) Token: 0x06001058 RID: 4184 RVA: 0x0003C994 File Offset: 0x0003AB94
		// (set) Token: 0x06001059 RID: 4185 RVA: 0x0003C9B1 File Offset: 0x0003ABB1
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

		// Token: 0x170005D5 RID: 1493
		// (get) Token: 0x0600105A RID: 4186 RVA: 0x0003C9C4 File Offset: 0x0003ABC4
		// (set) Token: 0x0600105B RID: 4187 RVA: 0x0003C9E1 File Offset: 0x0003ABE1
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

		// Token: 0x170005D6 RID: 1494
		// (get) Token: 0x0600105C RID: 4188 RVA: 0x0003C9F8 File Offset: 0x0003ABF8
		// (set) Token: 0x0600105D RID: 4189 RVA: 0x0003CA15 File Offset: 0x0003AC15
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

		// Token: 0x170005D7 RID: 1495
		// (get) Token: 0x0600105E RID: 4190 RVA: 0x0003CA2C File Offset: 0x0003AC2C
		// (set) Token: 0x0600105F RID: 4191 RVA: 0x0003CA49 File Offset: 0x0003AC49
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

		// Token: 0x170005D8 RID: 1496
		// (get) Token: 0x06001060 RID: 4192 RVA: 0x0003CA5C File Offset: 0x0003AC5C
		// (set) Token: 0x06001061 RID: 4193 RVA: 0x0003CA79 File Offset: 0x0003AC79
		[Bindable(true)]
		[XmlAttribute("Noitru")]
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

		// Token: 0x170005D9 RID: 1497
		// (get) Token: 0x06001062 RID: 4194 RVA: 0x0003CA90 File Offset: 0x0003AC90
		// (set) Token: 0x06001063 RID: 4195 RVA: 0x0003CAAD File Offset: 0x0003ACAD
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

		// Token: 0x170005DA RID: 1498
		// (get) Token: 0x06001064 RID: 4196 RVA: 0x0003CAC4 File Offset: 0x0003ACC4
		// (set) Token: 0x06001065 RID: 4197 RVA: 0x0003CAE1 File Offset: 0x0003ACE1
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

		// Token: 0x170005DB RID: 1499
		// (get) Token: 0x06001066 RID: 4198 RVA: 0x0003CAF4 File Offset: 0x0003ACF4
		// (set) Token: 0x06001067 RID: 4199 RVA: 0x0003CB11 File Offset: 0x0003AD11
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

		// Token: 0x170005DC RID: 1500
		// (get) Token: 0x06001068 RID: 4200 RVA: 0x0003CB24 File Offset: 0x0003AD24
		// (set) Token: 0x06001069 RID: 4201 RVA: 0x0003CB41 File Offset: 0x0003AD41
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

		// Token: 0x170005DD RID: 1501
		// (get) Token: 0x0600106A RID: 4202 RVA: 0x0003CB54 File Offset: 0x0003AD54
		// (set) Token: 0x0600106B RID: 4203 RVA: 0x0003CB71 File Offset: 0x0003AD71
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

		// Token: 0x170005DE RID: 1502
		// (get) Token: 0x0600106C RID: 4204 RVA: 0x0003CB88 File Offset: 0x0003AD88
		// (set) Token: 0x0600106D RID: 4205 RVA: 0x0003CBA5 File Offset: 0x0003ADA5
		[Bindable(true)]
		[XmlAttribute("IdLoaidoituongKcb")]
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

		// Token: 0x170005DF RID: 1503
		// (get) Token: 0x0600106E RID: 4206 RVA: 0x0003CBBC File Offset: 0x0003ADBC
		// (set) Token: 0x0600106F RID: 4207 RVA: 0x0003CBD9 File Offset: 0x0003ADD9
		[XmlAttribute("MaDoituongKcb")]
		[Bindable(true)]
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

		// Token: 0x170005E0 RID: 1504
		// (get) Token: 0x06001070 RID: 4208 RVA: 0x0003CBEC File Offset: 0x0003ADEC
		// (set) Token: 0x06001071 RID: 4209 RVA: 0x0003CC09 File Offset: 0x0003AE09
		[XmlAttribute("KieuChidinh")]
		[Bindable(true)]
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

		// Token: 0x170005E1 RID: 1505
		// (get) Token: 0x06001072 RID: 4210 RVA: 0x0003CC20 File Offset: 0x0003AE20
		// (set) Token: 0x06001073 RID: 4211 RVA: 0x0003CC3D File Offset: 0x0003AE3D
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

		// Token: 0x170005E2 RID: 1506
		// (get) Token: 0x06001074 RID: 4212 RVA: 0x0003CC54 File Offset: 0x0003AE54
		// (set) Token: 0x06001075 RID: 4213 RVA: 0x0003CC71 File Offset: 0x0003AE71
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

		// Token: 0x170005E3 RID: 1507
		// (get) Token: 0x06001076 RID: 4214 RVA: 0x0003CC84 File Offset: 0x0003AE84
		// (set) Token: 0x06001077 RID: 4215 RVA: 0x0003CCA1 File Offset: 0x0003AEA1
		[XmlAttribute("IpMaytao")]
		[Bindable(true)]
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

		// Token: 0x170005E4 RID: 1508
		// (get) Token: 0x06001078 RID: 4216 RVA: 0x0003CCB4 File Offset: 0x0003AEB4
		// (set) Token: 0x06001079 RID: 4217 RVA: 0x0003CCD1 File Offset: 0x0003AED1
		[Bindable(true)]
		[XmlAttribute("IpMaysua")]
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

		// Token: 0x170005E5 RID: 1509
		// (get) Token: 0x0600107A RID: 4218 RVA: 0x0003CCE4 File Offset: 0x0003AEE4
		// (set) Token: 0x0600107B RID: 4219 RVA: 0x0003CD01 File Offset: 0x0003AF01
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

		// Token: 0x170005E6 RID: 1510
		// (get) Token: 0x0600107C RID: 4220 RVA: 0x0003CD14 File Offset: 0x0003AF14
		// (set) Token: 0x0600107D RID: 4221 RVA: 0x0003CD31 File Offset: 0x0003AF31
		[XmlAttribute("TenMaysua")]
		[Bindable(true)]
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

		// Token: 0x170005E7 RID: 1511
		// (get) Token: 0x0600107E RID: 4222 RVA: 0x0003CD44 File Offset: 0x0003AF44
		// (set) Token: 0x0600107F RID: 4223 RVA: 0x0003CD61 File Offset: 0x0003AF61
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

		// Token: 0x170005E8 RID: 1512
		// (get) Token: 0x06001080 RID: 4224 RVA: 0x0003CD74 File Offset: 0x0003AF74
		// (set) Token: 0x06001081 RID: 4225 RVA: 0x0003CD91 File Offset: 0x0003AF91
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

		// Token: 0x170005E9 RID: 1513
		// (get) Token: 0x06001082 RID: 4226 RVA: 0x0003CDA4 File Offset: 0x0003AFA4
		// (set) Token: 0x06001083 RID: 4227 RVA: 0x0003CDC1 File Offset: 0x0003AFC1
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

		// Token: 0x170005EA RID: 1514
		// (get) Token: 0x06001084 RID: 4228 RVA: 0x0003CDD4 File Offset: 0x0003AFD4
		// (set) Token: 0x06001085 RID: 4229 RVA: 0x0003CDF1 File Offset: 0x0003AFF1
		[Bindable(true)]
		[XmlAttribute("DaBangiaomau")]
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

		// Token: 0x170005EB RID: 1515
		// (get) Token: 0x06001086 RID: 4230 RVA: 0x0003CE08 File Offset: 0x0003B008
		// (set) Token: 0x06001087 RID: 4231 RVA: 0x0003CE25 File Offset: 0x0003B025
		[XmlAttribute("LuongmauHoaly")]
		[Bindable(true)]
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

		// Token: 0x170005EC RID: 1516
		// (get) Token: 0x06001088 RID: 4232 RVA: 0x0003CE3C File Offset: 0x0003B03C
		// (set) Token: 0x06001089 RID: 4233 RVA: 0x0003CE59 File Offset: 0x0003B059
		[XmlAttribute("LuongmauVisinh")]
		[Bindable(true)]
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

		// Token: 0x170005ED RID: 1517
		// (get) Token: 0x0600108A RID: 4234 RVA: 0x0003CE70 File Offset: 0x0003B070
		// (set) Token: 0x0600108B RID: 4235 RVA: 0x0003CE8D File Offset: 0x0003B08D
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

		// Token: 0x170005EE RID: 1518
		// (get) Token: 0x0600108C RID: 4236 RVA: 0x0003CEA4 File Offset: 0x0003B0A4
		// (set) Token: 0x0600108D RID: 4237 RVA: 0x0003CEC1 File Offset: 0x0003B0C1
		[Bindable(true)]
		[XmlAttribute("LuuMau")]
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

		// Token: 0x170005EF RID: 1519
		// (get) Token: 0x0600108E RID: 4238 RVA: 0x0003CED8 File Offset: 0x0003B0D8
		// (set) Token: 0x0600108F RID: 4239 RVA: 0x0003CEF5 File Offset: 0x0003B0F5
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

		// Token: 0x170005F0 RID: 1520
		// (get) Token: 0x06001090 RID: 4240 RVA: 0x0003CF08 File Offset: 0x0003B108
		// (set) Token: 0x06001091 RID: 4241 RVA: 0x0003CF25 File Offset: 0x0003B125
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

		// Token: 0x170005F1 RID: 1521
		// (get) Token: 0x06001092 RID: 4242 RVA: 0x0003CF3C File Offset: 0x0003B13C
		// (set) Token: 0x06001093 RID: 4243 RVA: 0x0003CF59 File Offset: 0x0003B159
		[XmlAttribute("NgayThanhly")]
		[Bindable(true)]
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

		// Token: 0x170005F2 RID: 1522
		// (get) Token: 0x06001094 RID: 4244 RVA: 0x0003CF70 File Offset: 0x0003B170
		// (set) Token: 0x06001095 RID: 4245 RVA: 0x0003CF8D File Offset: 0x0003B18D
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

		// Token: 0x170005F3 RID: 1523
		// (get) Token: 0x06001096 RID: 4246 RVA: 0x0003CFA0 File Offset: 0x0003B1A0
		// (set) Token: 0x06001097 RID: 4247 RVA: 0x0003CFBD File Offset: 0x0003B1BD
		[XmlAttribute("LastActionName")]
		[Bindable(true)]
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

		// Token: 0x06001098 RID: 4248 RVA: 0x0003CFD0 File Offset: 0x0003B1D0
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

		// Token: 0x06001099 RID: 4249 RVA: 0x0003D1C0 File Offset: 0x0003B3C0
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

		// Token: 0x170005F4 RID: 1524
		// (get) Token: 0x0600109A RID: 4250 RVA: 0x0003D3C0 File Offset: 0x0003B5C0
		public static TableSchema.TableColumn IdChidinhColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[0];
			}
		}

		// Token: 0x170005F5 RID: 1525
		// (get) Token: 0x0600109B RID: 4251 RVA: 0x0003D3E4 File Offset: 0x0003B5E4
		public static TableSchema.TableColumn IdKhamColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[1];
			}
		}

		// Token: 0x170005F6 RID: 1526
		// (get) Token: 0x0600109C RID: 4252 RVA: 0x0003D408 File Offset: 0x0003B608
		public static TableSchema.TableColumn IdBuongGiuongColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[2];
			}
		}

		// Token: 0x170005F7 RID: 1527
		// (get) Token: 0x0600109D RID: 4253 RVA: 0x0003D42C File Offset: 0x0003B62C
		public static TableSchema.TableColumn IdDieutriColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[3];
			}
		}

		// Token: 0x170005F8 RID: 1528
		// (get) Token: 0x0600109E RID: 4254 RVA: 0x0003D450 File Offset: 0x0003B650
		public static TableSchema.TableColumn IdKhoadieutriColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[4];
			}
		}

		// Token: 0x170005F9 RID: 1529
		// (get) Token: 0x0600109F RID: 4255 RVA: 0x0003D474 File Offset: 0x0003B674
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[5];
			}
		}

		// Token: 0x170005FA RID: 1530
		// (get) Token: 0x060010A0 RID: 4256 RVA: 0x0003D498 File Offset: 0x0003B698
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[6];
			}
		}

		// Token: 0x170005FB RID: 1531
		// (get) Token: 0x060010A1 RID: 4257 RVA: 0x0003D4BC File Offset: 0x0003B6BC
		public static TableSchema.TableColumn NgayChidinhColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[7];
			}
		}

		// Token: 0x170005FC RID: 1532
		// (get) Token: 0x060010A2 RID: 4258 RVA: 0x0003D4E0 File Offset: 0x0003B6E0
		public static TableSchema.TableColumn IdBacsiChidinhColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[8];
			}
		}

		// Token: 0x170005FD RID: 1533
		// (get) Token: 0x060010A3 RID: 4259 RVA: 0x0003D504 File Offset: 0x0003B704
		public static TableSchema.TableColumn IdPhongChidinhColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[9];
			}
		}

		// Token: 0x170005FE RID: 1534
		// (get) Token: 0x060010A4 RID: 4260 RVA: 0x0003D528 File Offset: 0x0003B728
		public static TableSchema.TableColumn NgayThanhtoanColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[10];
			}
		}

		// Token: 0x170005FF RID: 1535
		// (get) Token: 0x060010A5 RID: 4261 RVA: 0x0003D54C File Offset: 0x0003B74C
		public static TableSchema.TableColumn TrangthaiThanhtoanColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[11];
			}
		}

		// Token: 0x17000600 RID: 1536
		// (get) Token: 0x060010A6 RID: 4262 RVA: 0x0003D570 File Offset: 0x0003B770
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[12];
			}
		}

		// Token: 0x17000601 RID: 1537
		// (get) Token: 0x060010A7 RID: 4263 RVA: 0x0003D594 File Offset: 0x0003B794
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[13];
			}
		}

		// Token: 0x17000602 RID: 1538
		// (get) Token: 0x060010A8 RID: 4264 RVA: 0x0003D5B8 File Offset: 0x0003B7B8
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[14];
			}
		}

		// Token: 0x17000603 RID: 1539
		// (get) Token: 0x060010A9 RID: 4265 RVA: 0x0003D5DC File Offset: 0x0003B7DC
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[15];
			}
		}

		// Token: 0x17000604 RID: 1540
		// (get) Token: 0x060010AA RID: 4266 RVA: 0x0003D600 File Offset: 0x0003B800
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[16];
			}
		}

		// Token: 0x17000605 RID: 1541
		// (get) Token: 0x060010AB RID: 4267 RVA: 0x0003D624 File Offset: 0x0003B824
		public static TableSchema.TableColumn TinhtrangInColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[17];
			}
		}

		// Token: 0x17000606 RID: 1542
		// (get) Token: 0x060010AC RID: 4268 RVA: 0x0003D648 File Offset: 0x0003B848
		public static TableSchema.TableColumn BarcodeColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[18];
			}
		}

		// Token: 0x17000607 RID: 1543
		// (get) Token: 0x060010AD RID: 4269 RVA: 0x0003D66C File Offset: 0x0003B86C
		public static TableSchema.TableColumn NoitruColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[19];
			}
		}

		// Token: 0x17000608 RID: 1544
		// (get) Token: 0x060010AE RID: 4270 RVA: 0x0003D690 File Offset: 0x0003B890
		public static TableSchema.TableColumn IdKhoaChidinhColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[20];
			}
		}

		// Token: 0x17000609 RID: 1545
		// (get) Token: 0x060010AF RID: 4271 RVA: 0x0003D6B4 File Offset: 0x0003B8B4
		public static TableSchema.TableColumn MaKhoaChidinhColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[21];
			}
		}

		// Token: 0x1700060A RID: 1546
		// (get) Token: 0x060010B0 RID: 4272 RVA: 0x0003D6D8 File Offset: 0x0003B8D8
		public static TableSchema.TableColumn MaChidinhColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[22];
			}
		}

		// Token: 0x1700060B RID: 1547
		// (get) Token: 0x060010B1 RID: 4273 RVA: 0x0003D6FC File Offset: 0x0003B8FC
		public static TableSchema.TableColumn MaBenhphamColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[23];
			}
		}

		// Token: 0x1700060C RID: 1548
		// (get) Token: 0x060010B2 RID: 4274 RVA: 0x0003D720 File Offset: 0x0003B920
		public static TableSchema.TableColumn IdDoituongKcbColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[24];
			}
		}

		// Token: 0x1700060D RID: 1549
		// (get) Token: 0x060010B3 RID: 4275 RVA: 0x0003D744 File Offset: 0x0003B944
		public static TableSchema.TableColumn IdLoaidoituongKcbColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[25];
			}
		}

		// Token: 0x1700060E RID: 1550
		// (get) Token: 0x060010B4 RID: 4276 RVA: 0x0003D768 File Offset: 0x0003B968
		public static TableSchema.TableColumn MaDoituongKcbColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[26];
			}
		}

		// Token: 0x1700060F RID: 1551
		// (get) Token: 0x060010B5 RID: 4277 RVA: 0x0003D78C File Offset: 0x0003B98C
		public static TableSchema.TableColumn KieuChidinhColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[27];
			}
		}

		// Token: 0x17000610 RID: 1552
		// (get) Token: 0x060010B6 RID: 4278 RVA: 0x0003D7B0 File Offset: 0x0003B9B0
		public static TableSchema.TableColumn IdLichsuDoituongKcbColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[28];
			}
		}

		// Token: 0x17000611 RID: 1553
		// (get) Token: 0x060010B7 RID: 4279 RVA: 0x0003D7D4 File Offset: 0x0003B9D4
		public static TableSchema.TableColumn MatheBhytColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[29];
			}
		}

		// Token: 0x17000612 RID: 1554
		// (get) Token: 0x060010B8 RID: 4280 RVA: 0x0003D7F8 File Offset: 0x0003B9F8
		public static TableSchema.TableColumn IpMaytaoColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[30];
			}
		}

		// Token: 0x17000613 RID: 1555
		// (get) Token: 0x060010B9 RID: 4281 RVA: 0x0003D81C File Offset: 0x0003BA1C
		public static TableSchema.TableColumn IpMaysuaColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[31];
			}
		}

		// Token: 0x17000614 RID: 1556
		// (get) Token: 0x060010BA RID: 4282 RVA: 0x0003D840 File Offset: 0x0003BA40
		public static TableSchema.TableColumn TenMaytaoColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[32];
			}
		}

		// Token: 0x17000615 RID: 1557
		// (get) Token: 0x060010BB RID: 4283 RVA: 0x0003D864 File Offset: 0x0003BA64
		public static TableSchema.TableColumn TenMaysuaColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[33];
			}
		}

		// Token: 0x17000616 RID: 1558
		// (get) Token: 0x060010BC RID: 4284 RVA: 0x0003D888 File Offset: 0x0003BA88
		public static TableSchema.TableColumn NguoigiaoMauColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[34];
			}
		}

		// Token: 0x17000617 RID: 1559
		// (get) Token: 0x060010BD RID: 4285 RVA: 0x0003D8AC File Offset: 0x0003BAAC
		public static TableSchema.TableColumn NguoinhanMauColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[35];
			}
		}

		// Token: 0x17000618 RID: 1560
		// (get) Token: 0x060010BE RID: 4286 RVA: 0x0003D8D0 File Offset: 0x0003BAD0
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[36];
			}
		}

		// Token: 0x17000619 RID: 1561
		// (get) Token: 0x060010BF RID: 4287 RVA: 0x0003D8F4 File Offset: 0x0003BAF4
		public static TableSchema.TableColumn DaBangiaomauColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[37];
			}
		}

		// Token: 0x1700061A RID: 1562
		// (get) Token: 0x060010C0 RID: 4288 RVA: 0x0003D918 File Offset: 0x0003BB18
		public static TableSchema.TableColumn LuongmauHoalyColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[38];
			}
		}

		// Token: 0x1700061B RID: 1563
		// (get) Token: 0x060010C1 RID: 4289 RVA: 0x0003D93C File Offset: 0x0003BB3C
		public static TableSchema.TableColumn LuongmauVisinhColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[39];
			}
		}

		// Token: 0x1700061C RID: 1564
		// (get) Token: 0x060010C2 RID: 4290 RVA: 0x0003D960 File Offset: 0x0003BB60
		public static TableSchema.TableColumn LuongmauGuiColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[40];
			}
		}

		// Token: 0x1700061D RID: 1565
		// (get) Token: 0x060010C3 RID: 4291 RVA: 0x0003D984 File Offset: 0x0003BB84
		public static TableSchema.TableColumn LuuMauColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[41];
			}
		}

		// Token: 0x1700061E RID: 1566
		// (get) Token: 0x060010C4 RID: 4292 RVA: 0x0003D9A8 File Offset: 0x0003BBA8
		public static TableSchema.TableColumn DieukienLuumauColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[42];
			}
		}

		// Token: 0x1700061F RID: 1567
		// (get) Token: 0x060010C5 RID: 4293 RVA: 0x0003D9CC File Offset: 0x0003BBCC
		public static TableSchema.TableColumn ThanhlyMauColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[43];
			}
		}

		// Token: 0x17000620 RID: 1568
		// (get) Token: 0x060010C6 RID: 4294 RVA: 0x0003D9F0 File Offset: 0x0003BBF0
		public static TableSchema.TableColumn NgayThanhlyColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[44];
			}
		}

		// Token: 0x17000621 RID: 1569
		// (get) Token: 0x060010C7 RID: 4295 RVA: 0x0003DA14 File Offset: 0x0003BC14
		public static TableSchema.TableColumn NguoiThanhlyColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[45];
			}
		}

		// Token: 0x17000622 RID: 1570
		// (get) Token: 0x060010C8 RID: 4296 RVA: 0x0003DA38 File Offset: 0x0003BC38
		public static TableSchema.TableColumn LastActionNameColumn
		{
			get
			{
				return KcbChidinhcl.Schema.Columns[46];
			}
		}

		// Token: 0x060010C9 RID: 4297 RVA: 0x0003DA5C File Offset: 0x0003BC5C
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060010CA RID: 4298 RVA: 0x0003DA74 File Offset: 0x0003BC74
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060010CB RID: 4299 RVA: 0x0003DA8C File Offset: 0x0003BC8C
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060010CC RID: 4300 RVA: 0x0003DA94 File Offset: 0x0003BC94
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060010CD RID: 4301 RVA: 0x0003DA9D File Offset: 0x0003BC9D
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060010CE RID: 4302 RVA: 0x0003DAA6 File Offset: 0x0003BCA6
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060010CF RID: 4303 RVA: 0x0003DAB0 File Offset: 0x0003BCB0
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060010D0 RID: 4304 RVA: 0x0003DAC8 File Offset: 0x0003BCC8
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060010D1 RID: 4305 RVA: 0x0003DAE0 File Offset: 0x0003BCE0
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060010D2 RID: 4306 RVA: 0x0003DAF8 File Offset: 0x0003BCF8
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060010D3 RID: 4307 RVA: 0x0003DB10 File Offset: 0x0003BD10
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060010D4 RID: 4308 RVA: 0x0003DB28 File Offset: 0x0003BD28
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060010D5 RID: 4309 RVA: 0x0003DB3F File Offset: 0x0003BD3F
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060010D6 RID: 4310 RVA: 0x0003DB47 File Offset: 0x0003BD47
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060010D7 RID: 4311 RVA: 0x0003DB4F File Offset: 0x0003BD4F
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060010D8 RID: 4312 RVA: 0x0003DB58 File Offset: 0x0003BD58
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060010D9 RID: 4313 RVA: 0x0003DB70 File Offset: 0x0003BD70
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060010DA RID: 4314 RVA: 0x0003DB88 File Offset: 0x0003BD88
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060010DB RID: 4315 RVA: 0x0003DBA0 File Offset: 0x0003BDA0
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060010DC RID: 4316 RVA: 0x0003DBB7 File Offset: 0x0003BDB7
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060010DD RID: 4317 RVA: 0x0003DBC4 File Offset: 0x0003BDC4
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060010DE RID: 4318 RVA: 0x0003DBDC File Offset: 0x0003BDDC
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060010DF RID: 4319 RVA: 0x0003DBF4 File Offset: 0x0003BDF4
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060010E0 RID: 4320 RVA: 0x0003DC0C File Offset: 0x0003BE0C
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060010E1 RID: 4321 RVA: 0x0003DC24 File Offset: 0x0003BE24
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060010E2 RID: 4322 RVA: 0x0003DC3C File Offset: 0x0003BE3C
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060010E3 RID: 4323 RVA: 0x0003DC48 File Offset: 0x0003BE48
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060010E4 RID: 4324 RVA: 0x0003DC5F File Offset: 0x0003BE5F
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060010E5 RID: 4325 RVA: 0x0003DC68 File Offset: 0x0003BE68
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060010E6 RID: 4326 RVA: 0x0003DC74 File Offset: 0x0003BE74
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060010E7 RID: 4327 RVA: 0x0003DC8B File Offset: 0x0003BE8B
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060010E8 RID: 4328 RVA: 0x0003DC93 File Offset: 0x0003BE93
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060010E9 RID: 4329 RVA: 0x0003DC9B File Offset: 0x0003BE9B
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060010EA RID: 4330 RVA: 0x0003DCA4 File Offset: 0x0003BEA4
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060010EB RID: 4331 RVA: 0x0003DCBB File Offset: 0x0003BEBB
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x060010EC RID: 4332 RVA: 0x0003DCC4 File Offset: 0x0003BEC4
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060010ED RID: 4333 RVA: 0x0003DCDB File Offset: 0x0003BEDB
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x060010EE RID: 4334 RVA: 0x0003DCE4 File Offset: 0x0003BEE4
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060010EF RID: 4335 RVA: 0x0003DCFC File Offset: 0x0003BEFC
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060010F0 RID: 4336 RVA: 0x0003DD14 File Offset: 0x0003BF14
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000090 RID: 144
		public struct Columns
		{
			// Token: 0x04000364 RID: 868
			public static string IdChidinh = "id_chidinh";

			// Token: 0x04000365 RID: 869
			public static string IdKham = "id_kham";

			// Token: 0x04000366 RID: 870
			public static string IdBuongGiuong = "id_buong_giuong";

			// Token: 0x04000367 RID: 871
			public static string IdDieutri = "id_dieutri";

			// Token: 0x04000368 RID: 872
			public static string IdKhoadieutri = "id_khoadieutri";

			// Token: 0x04000369 RID: 873
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x0400036A RID: 874
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x0400036B RID: 875
			public static string NgayChidinh = "ngay_chidinh";

			// Token: 0x0400036C RID: 876
			public static string IdBacsiChidinh = "id_bacsi_chidinh";

			// Token: 0x0400036D RID: 877
			public static string IdPhongChidinh = "id_phong_chidinh";

			// Token: 0x0400036E RID: 878
			public static string NgayThanhtoan = "ngay_thanhtoan";

			// Token: 0x0400036F RID: 879
			public static string TrangthaiThanhtoan = "trangthai_thanhtoan";

			// Token: 0x04000370 RID: 880
			public static string TrangThai = "trang_thai";

			// Token: 0x04000371 RID: 881
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000372 RID: 882
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000373 RID: 883
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000374 RID: 884
			public static string NgaySua = "ngay_sua";

			// Token: 0x04000375 RID: 885
			public static string TinhtrangIn = "tinhtrang_in";

			// Token: 0x04000376 RID: 886
			public static string Barcode = "barcode";

			// Token: 0x04000377 RID: 887
			public static string Noitru = "noitru";

			// Token: 0x04000378 RID: 888
			public static string IdKhoaChidinh = "id_khoa_chidinh";

			// Token: 0x04000379 RID: 889
			public static string MaKhoaChidinh = "ma_khoa_chidinh";

			// Token: 0x0400037A RID: 890
			public static string MaChidinh = "ma_chidinh";

			// Token: 0x0400037B RID: 891
			public static string MaBenhpham = "ma_benhpham";

			// Token: 0x0400037C RID: 892
			public static string IdDoituongKcb = "id_doituong_kcb";

			// Token: 0x0400037D RID: 893
			public static string IdLoaidoituongKcb = "id_loaidoituong_kcb";

			// Token: 0x0400037E RID: 894
			public static string MaDoituongKcb = "ma_doituong_kcb";

			// Token: 0x0400037F RID: 895
			public static string KieuChidinh = "kieu_chidinh";

			// Token: 0x04000380 RID: 896
			public static string IdLichsuDoituongKcb = "id_lichsu_doituong_Kcb";

			// Token: 0x04000381 RID: 897
			public static string MatheBhyt = "mathe_bhyt";

			// Token: 0x04000382 RID: 898
			public static string IpMaytao = "ip_maytao";

			// Token: 0x04000383 RID: 899
			public static string IpMaysua = "ip_maysua";

			// Token: 0x04000384 RID: 900
			public static string TenMaytao = "ten_maytao";

			// Token: 0x04000385 RID: 901
			public static string TenMaysua = "ten_maysua";

			// Token: 0x04000386 RID: 902
			public static string NguoigiaoMau = "nguoigiao_mau";

			// Token: 0x04000387 RID: 903
			public static string NguoinhanMau = "nguoinhan_mau";

			// Token: 0x04000388 RID: 904
			public static string MotaThem = "mota_them";

			// Token: 0x04000389 RID: 905
			public static string DaBangiaomau = "da_bangiaomau";

			// Token: 0x0400038A RID: 906
			public static string LuongmauHoaly = "luongmau_hoaly";

			// Token: 0x0400038B RID: 907
			public static string LuongmauVisinh = "luongmau_visinh";

			// Token: 0x0400038C RID: 908
			public static string LuongmauGui = "luongmau_gui";

			// Token: 0x0400038D RID: 909
			public static string LuuMau = "luu_mau";

			// Token: 0x0400038E RID: 910
			public static string DieukienLuumau = "dieukien_luumau";

			// Token: 0x0400038F RID: 911
			public static string ThanhlyMau = "thanhly_mau";

			// Token: 0x04000390 RID: 912
			public static string NgayThanhly = "ngay_thanhly";

			// Token: 0x04000391 RID: 913
			public static string NguoiThanhly = "nguoi_thanhly";

			// Token: 0x04000392 RID: 914
			public static string LastActionName = "LastActionName";
		}
	}
}
