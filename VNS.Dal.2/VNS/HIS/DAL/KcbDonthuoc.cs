using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000D3 RID: 211
	[Serializable]
	public class KcbDonthuoc : ActiveRecord<KcbDonthuoc>, IActiveRecord, IRecordBase
	{
		// Token: 0x06001BCF RID: 7119 RVA: 0x00069E6C File Offset: 0x0006806C
		public KcbDonthuoc()
		{
			KcbDonthuoc.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06001BD0 RID: 7120 RVA: 0x00069E8B File Offset: 0x0006808B
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06001BD1 RID: 7121 RVA: 0x00069E98 File Offset: 0x00068098
		public KcbDonthuoc(bool useDatabaseDefaults)
		{
			KcbDonthuoc.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06001BD2 RID: 7122 RVA: 0x00069ECA File Offset: 0x000680CA
		public KcbDonthuoc(object keyID)
		{
			KcbDonthuoc.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06001BD3 RID: 7123 RVA: 0x00069EEA File Offset: 0x000680EA
		public KcbDonthuoc(string columnName, object columnValue)
		{
			KcbDonthuoc.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06001BD4 RID: 7124 RVA: 0x00069F0B File Offset: 0x0006810B
		protected static void SetSQLProps()
		{
			KcbDonthuoc.GetTableSchema();
		}

		// Token: 0x06001BD5 RID: 7125 RVA: 0x00069F14 File Offset: 0x00068114
		public static Query CreateQuery()
		{
			return new Query(KcbDonthuoc.Schema);
		}

		// Token: 0x17000AEA RID: 2794
		// (get) Token: 0x06001BD6 RID: 7126 RVA: 0x00069F30 File Offset: 0x00068130
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<KcbDonthuoc>.BaseSchema == null)
				{
					KcbDonthuoc.SetSQLProps();
				}
				return RecordBase<KcbDonthuoc>.BaseSchema;
			}
		}

		// Token: 0x06001BD7 RID: 7127 RVA: 0x00069F5C File Offset: 0x0006815C
		private static void GetTableSchema()
		{
			if (!RecordBase<KcbDonthuoc>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("kcb_donthuoc", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_donthuoc";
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
				tableColumn2.ColumnName = "id_phieudieutri";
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
				tableColumn3.ColumnName = "id_khoadieutri";
				tableColumn3.DataType = DbType.Int32;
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
				tableColumn4.ColumnName = "id_donthuocthaythe";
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
				tableColumn5.ColumnName = "id_kham";
				tableColumn5.DataType = DbType.Int64;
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
				tableColumn6.ColumnName = "id_benhnhan";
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
				tableColumn7.ColumnName = "ma_luotkham";
				tableColumn7.DataType = DbType.String;
				tableColumn7.MaxLength = 10;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "ngay_kedon";
				tableColumn8.DataType = DbType.DateTime;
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
				tableColumn10.ColumnName = "trang_thai";
				tableColumn10.DataType = DbType.Byte;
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
				tableColumn11.ColumnName = "tthai_tonghop";
				tableColumn11.DataType = DbType.Byte;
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
				tableColumn12.DefaultSetting = "";
				tableColumn12.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn12);
				TableSchema.TableColumn tableColumn13 = new TableSchema.TableColumn(table);
				tableColumn13.ColumnName = "ngay_thanhtoan";
				tableColumn13.DataType = DbType.DateTime;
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
				tableColumn14.ColumnName = "id_goi";
				tableColumn14.DataType = DbType.Int32;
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
				tableColumn15.ColumnName = "trong_goi";
				tableColumn15.DataType = DbType.Byte;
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
				tableColumn16.ColumnName = "nguoi_tao";
				tableColumn16.DataType = DbType.String;
				tableColumn16.MaxLength = 20;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = false;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				tableColumn16.DefaultSetting = "";
				tableColumn16.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "ngay_tao";
				tableColumn17.DataType = DbType.DateTime;
				tableColumn17.MaxLength = 0;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = false;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				tableColumn17.DefaultSetting = "";
				tableColumn17.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "nguoi_sua";
				tableColumn18.DataType = DbType.String;
				tableColumn18.MaxLength = 20;
				tableColumn18.AutoIncrement = false;
				tableColumn18.IsNullable = true;
				tableColumn18.IsPrimaryKey = false;
				tableColumn18.IsForeignKey = false;
				tableColumn18.IsReadOnly = false;
				tableColumn18.DefaultSetting = "";
				tableColumn18.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn18);
				TableSchema.TableColumn tableColumn19 = new TableSchema.TableColumn(table);
				tableColumn19.ColumnName = "ngay_sua";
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
				tableColumn20.ColumnName = "mota_them";
				tableColumn20.DataType = DbType.String;
				tableColumn20.MaxLength = 255;
				tableColumn20.AutoIncrement = false;
				tableColumn20.IsNullable = true;
				tableColumn20.IsPrimaryKey = false;
				tableColumn20.IsForeignKey = false;
				tableColumn20.IsReadOnly = false;
				tableColumn20.DefaultSetting = "";
				tableColumn20.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn20);
				TableSchema.TableColumn tableColumn21 = new TableSchema.TableColumn(table);
				tableColumn21.ColumnName = "ten_donthuoc";
				tableColumn21.DataType = DbType.String;
				tableColumn21.MaxLength = 255;
				tableColumn21.AutoIncrement = false;
				tableColumn21.IsNullable = true;
				tableColumn21.IsPrimaryKey = false;
				tableColumn21.IsForeignKey = false;
				tableColumn21.IsReadOnly = false;
				tableColumn21.DefaultSetting = "";
				tableColumn21.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn21);
				TableSchema.TableColumn tableColumn22 = new TableSchema.TableColumn(table);
				tableColumn22.ColumnName = "ma_doituong_kcb";
				tableColumn22.DataType = DbType.String;
				tableColumn22.MaxLength = 50;
				tableColumn22.AutoIncrement = false;
				tableColumn22.IsNullable = true;
				tableColumn22.IsPrimaryKey = false;
				tableColumn22.IsForeignKey = false;
				tableColumn22.IsReadOnly = false;
				tableColumn22.DefaultSetting = "";
				tableColumn22.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn22);
				TableSchema.TableColumn tableColumn23 = new TableSchema.TableColumn(table);
				tableColumn23.ColumnName = "noitru";
				tableColumn23.DataType = DbType.Byte;
				tableColumn23.MaxLength = 0;
				tableColumn23.AutoIncrement = false;
				tableColumn23.IsNullable = true;
				tableColumn23.IsPrimaryKey = false;
				tableColumn23.IsForeignKey = false;
				tableColumn23.IsReadOnly = false;
				tableColumn23.DefaultSetting = "((0))";
				tableColumn23.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn23);
				TableSchema.TableColumn tableColumn24 = new TableSchema.TableColumn(table);
				tableColumn24.ColumnName = "kieu_donthuoc";
				tableColumn24.DataType = DbType.Byte;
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
				tableColumn25.ColumnName = "id_phongkham";
				tableColumn25.DataType = DbType.Int16;
				tableColumn25.MaxLength = 0;
				tableColumn25.AutoIncrement = false;
				tableColumn25.IsNullable = true;
				tableColumn25.IsPrimaryKey = false;
				tableColumn25.IsForeignKey = false;
				tableColumn25.IsReadOnly = false;
				tableColumn25.DefaultSetting = "";
				tableColumn25.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn25);
				TableSchema.TableColumn tableColumn26 = new TableSchema.TableColumn(table);
				tableColumn26.ColumnName = "id_buong_giuong";
				tableColumn26.DataType = DbType.Int64;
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
				tableColumn27.ColumnName = "id_buong_noitru";
				tableColumn27.DataType = DbType.Int16;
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
				tableColumn28.ColumnName = "id_giuong_noitru";
				tableColumn28.DataType = DbType.Int16;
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
				tableColumn29.ColumnName = "loidan_bacsi";
				tableColumn29.DataType = DbType.String;
				tableColumn29.MaxLength = 500;
				tableColumn29.AutoIncrement = false;
				tableColumn29.IsNullable = true;
				tableColumn29.IsPrimaryKey = false;
				tableColumn29.IsForeignKey = false;
				tableColumn29.IsReadOnly = false;
				tableColumn29.DefaultSetting = "";
				tableColumn29.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn29);
				TableSchema.TableColumn tableColumn30 = new TableSchema.TableColumn(table);
				tableColumn30.ColumnName = "ngay_taikham";
				tableColumn30.DataType = DbType.DateTime;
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
				tableColumn31.ColumnName = "tai_kham";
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
				tableColumn32.ColumnName = "ma_khoa_thuchien";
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
				tableColumn33.ColumnName = "ngay_capphat";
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
				tableColumn34.ColumnName = "kieu_thuocvattu";
				tableColumn34.DataType = DbType.String;
				tableColumn34.MaxLength = 10;
				tableColumn34.AutoIncrement = false;
				tableColumn34.IsNullable = true;
				tableColumn34.IsPrimaryKey = false;
				tableColumn34.IsForeignKey = false;
				tableColumn34.IsReadOnly = false;
				tableColumn34.DefaultSetting = "";
				tableColumn34.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn34);
				TableSchema.TableColumn tableColumn35 = new TableSchema.TableColumn(table);
				tableColumn35.ColumnName = "ngay_chot";
				tableColumn35.DataType = DbType.DateTime;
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
				tableColumn36.ColumnName = "id_chot";
				tableColumn36.DataType = DbType.Int32;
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
				tableColumn37.ColumnName = "ngay_huychot";
				tableColumn37.DataType = DbType.DateTime;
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
				tableColumn38.ColumnName = "nguoi_huychot";
				tableColumn38.DataType = DbType.String;
				tableColumn38.MaxLength = 30;
				tableColumn38.AutoIncrement = false;
				tableColumn38.IsNullable = true;
				tableColumn38.IsPrimaryKey = false;
				tableColumn38.IsForeignKey = false;
				tableColumn38.IsReadOnly = false;
				tableColumn38.DefaultSetting = "";
				tableColumn38.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn38);
				TableSchema.TableColumn tableColumn39 = new TableSchema.TableColumn(table);
				tableColumn39.ColumnName = "lydo_huychot";
				tableColumn39.DataType = DbType.String;
				tableColumn39.MaxLength = 255;
				tableColumn39.AutoIncrement = false;
				tableColumn39.IsNullable = true;
				tableColumn39.IsPrimaryKey = false;
				tableColumn39.IsForeignKey = false;
				tableColumn39.IsReadOnly = false;
				tableColumn39.DefaultSetting = "";
				tableColumn39.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn39);
				TableSchema.TableColumn tableColumn40 = new TableSchema.TableColumn(table);
				tableColumn40.ColumnName = "ngay_huyxacnhan";
				tableColumn40.DataType = DbType.DateTime;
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
				tableColumn41.ColumnName = "nguoi_huyxacnhan";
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
				tableColumn42.ColumnName = "lydo_huyxacnhan";
				tableColumn42.DataType = DbType.String;
				tableColumn42.MaxLength = 255;
				tableColumn42.AutoIncrement = false;
				tableColumn42.IsNullable = true;
				tableColumn42.IsPrimaryKey = false;
				tableColumn42.IsForeignKey = false;
				tableColumn42.IsReadOnly = false;
				tableColumn42.DefaultSetting = "";
				tableColumn42.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn42);
				TableSchema.TableColumn tableColumn43 = new TableSchema.TableColumn(table);
				tableColumn43.ColumnName = "ngay_xacnhan";
				tableColumn43.DataType = DbType.DateTime;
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
				tableColumn44.ColumnName = "nguoi_xacnhan";
				tableColumn44.DataType = DbType.String;
				tableColumn44.MaxLength = 30;
				tableColumn44.AutoIncrement = false;
				tableColumn44.IsNullable = true;
				tableColumn44.IsPrimaryKey = false;
				tableColumn44.IsForeignKey = false;
				tableColumn44.IsReadOnly = false;
				tableColumn44.DefaultSetting = "";
				tableColumn44.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn44);
				TableSchema.TableColumn tableColumn45 = new TableSchema.TableColumn(table);
				tableColumn45.ColumnName = "id_lichsu_doituong_Kcb";
				tableColumn45.DataType = DbType.Int64;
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
				tableColumn46.ColumnName = "mathe_bhyt";
				tableColumn46.DataType = DbType.String;
				tableColumn46.MaxLength = 30;
				tableColumn46.AutoIncrement = false;
				tableColumn46.IsNullable = true;
				tableColumn46.IsPrimaryKey = false;
				tableColumn46.IsForeignKey = false;
				tableColumn46.IsReadOnly = false;
				tableColumn46.DefaultSetting = "";
				tableColumn46.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn46);
				TableSchema.TableColumn tableColumn47 = new TableSchema.TableColumn(table);
				tableColumn47.ColumnName = "ip_maytao";
				tableColumn47.DataType = DbType.String;
				tableColumn47.MaxLength = 30;
				tableColumn47.AutoIncrement = false;
				tableColumn47.IsNullable = true;
				tableColumn47.IsPrimaryKey = false;
				tableColumn47.IsForeignKey = false;
				tableColumn47.IsReadOnly = false;
				tableColumn47.DefaultSetting = "";
				tableColumn47.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn47);
				TableSchema.TableColumn tableColumn48 = new TableSchema.TableColumn(table);
				tableColumn48.ColumnName = "ip_maysua";
				tableColumn48.DataType = DbType.String;
				tableColumn48.MaxLength = 30;
				tableColumn48.AutoIncrement = false;
				tableColumn48.IsNullable = true;
				tableColumn48.IsPrimaryKey = false;
				tableColumn48.IsForeignKey = false;
				tableColumn48.IsReadOnly = false;
				tableColumn48.DefaultSetting = "";
				tableColumn48.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn48);
				TableSchema.TableColumn tableColumn49 = new TableSchema.TableColumn(table);
				tableColumn49.ColumnName = "ten_maytao";
				tableColumn49.DataType = DbType.String;
				tableColumn49.MaxLength = 100;
				tableColumn49.AutoIncrement = false;
				tableColumn49.IsNullable = true;
				tableColumn49.IsPrimaryKey = false;
				tableColumn49.IsForeignKey = false;
				tableColumn49.IsReadOnly = false;
				tableColumn49.DefaultSetting = "";
				tableColumn49.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn49);
				TableSchema.TableColumn tableColumn50 = new TableSchema.TableColumn(table);
				tableColumn50.ColumnName = "ten_maysua";
				tableColumn50.DataType = DbType.String;
				tableColumn50.MaxLength = 100;
				tableColumn50.AutoIncrement = false;
				tableColumn50.IsNullable = true;
				tableColumn50.IsPrimaryKey = false;
				tableColumn50.IsForeignKey = false;
				tableColumn50.IsReadOnly = false;
				tableColumn50.DefaultSetting = "";
				tableColumn50.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn50);
				TableSchema.TableColumn tableColumn51 = new TableSchema.TableColumn(table);
				tableColumn51.ColumnName = "LastActionName";
				tableColumn51.DataType = DbType.String;
				tableColumn51.MaxLength = 100;
				tableColumn51.AutoIncrement = false;
				tableColumn51.IsNullable = true;
				tableColumn51.IsPrimaryKey = false;
				tableColumn51.IsForeignKey = false;
				tableColumn51.IsReadOnly = false;
				tableColumn51.DefaultSetting = "";
				tableColumn51.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn51);
				RecordBase<KcbDonthuoc>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("kcb_donthuoc", table);
			}
		}

		// Token: 0x17000AEB RID: 2795
		// (get) Token: 0x06001BD8 RID: 7128 RVA: 0x0006B8A4 File Offset: 0x00069AA4
		// (set) Token: 0x06001BD9 RID: 7129 RVA: 0x0006B8C1 File Offset: 0x00069AC1
		[Bindable(true)]
		[XmlAttribute("IdDonthuoc")]
		public long IdDonthuoc
		{
			get
			{
				return base.GetColumnValue<long>(KcbDonthuoc.Columns.IdDonthuoc);
			}
			set
			{
				base.SetColumnValue(KcbDonthuoc.Columns.IdDonthuoc, value);
			}
		}

		// Token: 0x17000AEC RID: 2796
		// (get) Token: 0x06001BDA RID: 7130 RVA: 0x0006B8D8 File Offset: 0x00069AD8
		// (set) Token: 0x06001BDB RID: 7131 RVA: 0x0006B8F5 File Offset: 0x00069AF5
		[Bindable(true)]
		[XmlAttribute("IdPhieudieutri")]
		public long? IdPhieudieutri
		{
			get
			{
				return base.GetColumnValue<long?>(KcbDonthuoc.Columns.IdPhieudieutri);
			}
			set
			{
				base.SetColumnValue(KcbDonthuoc.Columns.IdPhieudieutri, value);
			}
		}

		// Token: 0x17000AED RID: 2797
		// (get) Token: 0x06001BDC RID: 7132 RVA: 0x0006B90C File Offset: 0x00069B0C
		// (set) Token: 0x06001BDD RID: 7133 RVA: 0x0006B929 File Offset: 0x00069B29
		[Bindable(true)]
		[XmlAttribute("IdKhoadieutri")]
		public int? IdKhoadieutri
		{
			get
			{
				return base.GetColumnValue<int?>(KcbDonthuoc.Columns.IdKhoadieutri);
			}
			set
			{
				base.SetColumnValue(KcbDonthuoc.Columns.IdKhoadieutri, value);
			}
		}

		// Token: 0x17000AEE RID: 2798
		// (get) Token: 0x06001BDE RID: 7134 RVA: 0x0006B940 File Offset: 0x00069B40
		// (set) Token: 0x06001BDF RID: 7135 RVA: 0x0006B95D File Offset: 0x00069B5D
		[Bindable(true)]
		[XmlAttribute("IdDonthuocthaythe")]
		public long? IdDonthuocthaythe
		{
			get
			{
				return base.GetColumnValue<long?>(KcbDonthuoc.Columns.IdDonthuocthaythe);
			}
			set
			{
				base.SetColumnValue(KcbDonthuoc.Columns.IdDonthuocthaythe, value);
			}
		}

		// Token: 0x17000AEF RID: 2799
		// (get) Token: 0x06001BE0 RID: 7136 RVA: 0x0006B974 File Offset: 0x00069B74
		// (set) Token: 0x06001BE1 RID: 7137 RVA: 0x0006B991 File Offset: 0x00069B91
		[XmlAttribute("IdKham")]
		[Bindable(true)]
		public long? IdKham
		{
			get
			{
				return base.GetColumnValue<long?>(KcbDonthuoc.Columns.IdKham);
			}
			set
			{
				base.SetColumnValue(KcbDonthuoc.Columns.IdKham, value);
			}
		}

		// Token: 0x17000AF0 RID: 2800
		// (get) Token: 0x06001BE2 RID: 7138 RVA: 0x0006B9A8 File Offset: 0x00069BA8
		// (set) Token: 0x06001BE3 RID: 7139 RVA: 0x0006B9C5 File Offset: 0x00069BC5
		[Bindable(true)]
		[XmlAttribute("IdBenhnhan")]
		public long? IdBenhnhan
		{
			get
			{
				return base.GetColumnValue<long?>(KcbDonthuoc.Columns.IdBenhnhan);
			}
			set
			{
				base.SetColumnValue(KcbDonthuoc.Columns.IdBenhnhan, value);
			}
		}

		// Token: 0x17000AF1 RID: 2801
		// (get) Token: 0x06001BE4 RID: 7140 RVA: 0x0006B9DC File Offset: 0x00069BDC
		// (set) Token: 0x06001BE5 RID: 7141 RVA: 0x0006B9F9 File Offset: 0x00069BF9
		[Bindable(true)]
		[XmlAttribute("MaLuotkham")]
		public string MaLuotkham
		{
			get
			{
				return base.GetColumnValue<string>(KcbDonthuoc.Columns.MaLuotkham);
			}
			set
			{
				base.SetColumnValue(KcbDonthuoc.Columns.MaLuotkham, value);
			}
		}

		// Token: 0x17000AF2 RID: 2802
		// (get) Token: 0x06001BE6 RID: 7142 RVA: 0x0006BA0C File Offset: 0x00069C0C
		// (set) Token: 0x06001BE7 RID: 7143 RVA: 0x0006BA29 File Offset: 0x00069C29
		[Bindable(true)]
		[XmlAttribute("NgayKedon")]
		public DateTime NgayKedon
		{
			get
			{
				return base.GetColumnValue<DateTime>(KcbDonthuoc.Columns.NgayKedon);
			}
			set
			{
				base.SetColumnValue(KcbDonthuoc.Columns.NgayKedon, value);
			}
		}

		// Token: 0x17000AF3 RID: 2803
		// (get) Token: 0x06001BE8 RID: 7144 RVA: 0x0006BA40 File Offset: 0x00069C40
		// (set) Token: 0x06001BE9 RID: 7145 RVA: 0x0006BA5D File Offset: 0x00069C5D
		[Bindable(true)]
		[XmlAttribute("IdBacsiChidinh")]
		public short? IdBacsiChidinh
		{
			get
			{
				return base.GetColumnValue<short?>(KcbDonthuoc.Columns.IdBacsiChidinh);
			}
			set
			{
				base.SetColumnValue(KcbDonthuoc.Columns.IdBacsiChidinh, value);
			}
		}

		// Token: 0x17000AF4 RID: 2804
		// (get) Token: 0x06001BEA RID: 7146 RVA: 0x0006BA74 File Offset: 0x00069C74
		// (set) Token: 0x06001BEB RID: 7147 RVA: 0x0006BA91 File Offset: 0x00069C91
		[Bindable(true)]
		[XmlAttribute("TrangThai")]
		public byte TrangThai
		{
			get
			{
				return base.GetColumnValue<byte>(KcbDonthuoc.Columns.TrangThai);
			}
			set
			{
				base.SetColumnValue(KcbDonthuoc.Columns.TrangThai, value);
			}
		}

		// Token: 0x17000AF5 RID: 2805
		// (get) Token: 0x06001BEC RID: 7148 RVA: 0x0006BAA8 File Offset: 0x00069CA8
		// (set) Token: 0x06001BED RID: 7149 RVA: 0x0006BAC5 File Offset: 0x00069CC5
		[XmlAttribute("TthaiTonghop")]
		[Bindable(true)]
		public byte? TthaiTonghop
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbDonthuoc.Columns.TthaiTonghop);
			}
			set
			{
				base.SetColumnValue(KcbDonthuoc.Columns.TthaiTonghop, value);
			}
		}

		// Token: 0x17000AF6 RID: 2806
		// (get) Token: 0x06001BEE RID: 7150 RVA: 0x0006BADC File Offset: 0x00069CDC
		// (set) Token: 0x06001BEF RID: 7151 RVA: 0x0006BAF9 File Offset: 0x00069CF9
		[Bindable(true)]
		[XmlAttribute("TrangthaiThanhtoan")]
		public byte TrangthaiThanhtoan
		{
			get
			{
				return base.GetColumnValue<byte>(KcbDonthuoc.Columns.TrangthaiThanhtoan);
			}
			set
			{
				base.SetColumnValue(KcbDonthuoc.Columns.TrangthaiThanhtoan, value);
			}
		}

		// Token: 0x17000AF7 RID: 2807
		// (get) Token: 0x06001BF0 RID: 7152 RVA: 0x0006BB10 File Offset: 0x00069D10
		// (set) Token: 0x06001BF1 RID: 7153 RVA: 0x0006BB2D File Offset: 0x00069D2D
		[Bindable(true)]
		[XmlAttribute("NgayThanhtoan")]
		public DateTime? NgayThanhtoan
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbDonthuoc.Columns.NgayThanhtoan);
			}
			set
			{
				base.SetColumnValue(KcbDonthuoc.Columns.NgayThanhtoan, value);
			}
		}

		// Token: 0x17000AF8 RID: 2808
		// (get) Token: 0x06001BF2 RID: 7154 RVA: 0x0006BB44 File Offset: 0x00069D44
		// (set) Token: 0x06001BF3 RID: 7155 RVA: 0x0006BB61 File Offset: 0x00069D61
		[XmlAttribute("IdGoi")]
		[Bindable(true)]
		public int? IdGoi
		{
			get
			{
				return base.GetColumnValue<int?>(KcbDonthuoc.Columns.IdGoi);
			}
			set
			{
				base.SetColumnValue(KcbDonthuoc.Columns.IdGoi, value);
			}
		}

		// Token: 0x17000AF9 RID: 2809
		// (get) Token: 0x06001BF4 RID: 7156 RVA: 0x0006BB78 File Offset: 0x00069D78
		// (set) Token: 0x06001BF5 RID: 7157 RVA: 0x0006BB95 File Offset: 0x00069D95
		[Bindable(true)]
		[XmlAttribute("TrongGoi")]
		public byte? TrongGoi
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbDonthuoc.Columns.TrongGoi);
			}
			set
			{
				base.SetColumnValue(KcbDonthuoc.Columns.TrongGoi, value);
			}
		}

		// Token: 0x17000AFA RID: 2810
		// (get) Token: 0x06001BF6 RID: 7158 RVA: 0x0006BBAC File Offset: 0x00069DAC
		// (set) Token: 0x06001BF7 RID: 7159 RVA: 0x0006BBC9 File Offset: 0x00069DC9
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(KcbDonthuoc.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(KcbDonthuoc.Columns.NguoiTao, value);
			}
		}

		// Token: 0x17000AFB RID: 2811
		// (get) Token: 0x06001BF8 RID: 7160 RVA: 0x0006BBDC File Offset: 0x00069DDC
		// (set) Token: 0x06001BF9 RID: 7161 RVA: 0x0006BBF9 File Offset: 0x00069DF9
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
		public DateTime NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime>(KcbDonthuoc.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(KcbDonthuoc.Columns.NgayTao, value);
			}
		}

		// Token: 0x17000AFC RID: 2812
		// (get) Token: 0x06001BFA RID: 7162 RVA: 0x0006BC10 File Offset: 0x00069E10
		// (set) Token: 0x06001BFB RID: 7163 RVA: 0x0006BC2D File Offset: 0x00069E2D
		[XmlAttribute("NguoiSua")]
		[Bindable(true)]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(KcbDonthuoc.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(KcbDonthuoc.Columns.NguoiSua, value);
			}
		}

		// Token: 0x17000AFD RID: 2813
		// (get) Token: 0x06001BFC RID: 7164 RVA: 0x0006BC40 File Offset: 0x00069E40
		// (set) Token: 0x06001BFD RID: 7165 RVA: 0x0006BC5D File Offset: 0x00069E5D
		[Bindable(true)]
		[XmlAttribute("NgaySua")]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbDonthuoc.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(KcbDonthuoc.Columns.NgaySua, value);
			}
		}

		// Token: 0x17000AFE RID: 2814
		// (get) Token: 0x06001BFE RID: 7166 RVA: 0x0006BC74 File Offset: 0x00069E74
		// (set) Token: 0x06001BFF RID: 7167 RVA: 0x0006BC91 File Offset: 0x00069E91
		[XmlAttribute("MotaThem")]
		[Bindable(true)]
		public string MotaThem
		{
			get
			{
				return base.GetColumnValue<string>(KcbDonthuoc.Columns.MotaThem);
			}
			set
			{
				base.SetColumnValue(KcbDonthuoc.Columns.MotaThem, value);
			}
		}

		// Token: 0x17000AFF RID: 2815
		// (get) Token: 0x06001C00 RID: 7168 RVA: 0x0006BCA4 File Offset: 0x00069EA4
		// (set) Token: 0x06001C01 RID: 7169 RVA: 0x0006BCC1 File Offset: 0x00069EC1
		[XmlAttribute("TenDonthuoc")]
		[Bindable(true)]
		public string TenDonthuoc
		{
			get
			{
				return base.GetColumnValue<string>(KcbDonthuoc.Columns.TenDonthuoc);
			}
			set
			{
				base.SetColumnValue(KcbDonthuoc.Columns.TenDonthuoc, value);
			}
		}

		// Token: 0x17000B00 RID: 2816
		// (get) Token: 0x06001C02 RID: 7170 RVA: 0x0006BCD4 File Offset: 0x00069ED4
		// (set) Token: 0x06001C03 RID: 7171 RVA: 0x0006BCF1 File Offset: 0x00069EF1
		[Bindable(true)]
		[XmlAttribute("MaDoituongKcb")]
		public string MaDoituongKcb
		{
			get
			{
				return base.GetColumnValue<string>(KcbDonthuoc.Columns.MaDoituongKcb);
			}
			set
			{
				base.SetColumnValue(KcbDonthuoc.Columns.MaDoituongKcb, value);
			}
		}

		// Token: 0x17000B01 RID: 2817
		// (get) Token: 0x06001C04 RID: 7172 RVA: 0x0006BD04 File Offset: 0x00069F04
		// (set) Token: 0x06001C05 RID: 7173 RVA: 0x0006BD21 File Offset: 0x00069F21
		[XmlAttribute("Noitru")]
		[Bindable(true)]
		public byte? Noitru
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbDonthuoc.Columns.Noitru);
			}
			set
			{
				base.SetColumnValue(KcbDonthuoc.Columns.Noitru, value);
			}
		}

		// Token: 0x17000B02 RID: 2818
		// (get) Token: 0x06001C06 RID: 7174 RVA: 0x0006BD38 File Offset: 0x00069F38
		// (set) Token: 0x06001C07 RID: 7175 RVA: 0x0006BD55 File Offset: 0x00069F55
		[Bindable(true)]
		[XmlAttribute("KieuDonthuoc")]
		public byte? KieuDonthuoc
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbDonthuoc.Columns.KieuDonthuoc);
			}
			set
			{
				base.SetColumnValue(KcbDonthuoc.Columns.KieuDonthuoc, value);
			}
		}

		// Token: 0x17000B03 RID: 2819
		// (get) Token: 0x06001C08 RID: 7176 RVA: 0x0006BD6C File Offset: 0x00069F6C
		// (set) Token: 0x06001C09 RID: 7177 RVA: 0x0006BD89 File Offset: 0x00069F89
		[XmlAttribute("IdPhongkham")]
		[Bindable(true)]
		public short? IdPhongkham
		{
			get
			{
				return base.GetColumnValue<short?>(KcbDonthuoc.Columns.IdPhongkham);
			}
			set
			{
				base.SetColumnValue(KcbDonthuoc.Columns.IdPhongkham, value);
			}
		}

		// Token: 0x17000B04 RID: 2820
		// (get) Token: 0x06001C0A RID: 7178 RVA: 0x0006BDA0 File Offset: 0x00069FA0
		// (set) Token: 0x06001C0B RID: 7179 RVA: 0x0006BDBD File Offset: 0x00069FBD
		[XmlAttribute("IdBuongGiuong")]
		[Bindable(true)]
		public long? IdBuongGiuong
		{
			get
			{
				return base.GetColumnValue<long?>(KcbDonthuoc.Columns.IdBuongGiuong);
			}
			set
			{
				base.SetColumnValue(KcbDonthuoc.Columns.IdBuongGiuong, value);
			}
		}

		// Token: 0x17000B05 RID: 2821
		// (get) Token: 0x06001C0C RID: 7180 RVA: 0x0006BDD4 File Offset: 0x00069FD4
		// (set) Token: 0x06001C0D RID: 7181 RVA: 0x0006BDF1 File Offset: 0x00069FF1
		[Bindable(true)]
		[XmlAttribute("IdBuongNoitru")]
		public short? IdBuongNoitru
		{
			get
			{
				return base.GetColumnValue<short?>(KcbDonthuoc.Columns.IdBuongNoitru);
			}
			set
			{
				base.SetColumnValue(KcbDonthuoc.Columns.IdBuongNoitru, value);
			}
		}

		// Token: 0x17000B06 RID: 2822
		// (get) Token: 0x06001C0E RID: 7182 RVA: 0x0006BE08 File Offset: 0x0006A008
		// (set) Token: 0x06001C0F RID: 7183 RVA: 0x0006BE25 File Offset: 0x0006A025
		[Bindable(true)]
		[XmlAttribute("IdGiuongNoitru")]
		public short? IdGiuongNoitru
		{
			get
			{
				return base.GetColumnValue<short?>(KcbDonthuoc.Columns.IdGiuongNoitru);
			}
			set
			{
				base.SetColumnValue(KcbDonthuoc.Columns.IdGiuongNoitru, value);
			}
		}

		// Token: 0x17000B07 RID: 2823
		// (get) Token: 0x06001C10 RID: 7184 RVA: 0x0006BE3C File Offset: 0x0006A03C
		// (set) Token: 0x06001C11 RID: 7185 RVA: 0x0006BE59 File Offset: 0x0006A059
		[XmlAttribute("LoidanBacsi")]
		[Bindable(true)]
		public string LoidanBacsi
		{
			get
			{
				return base.GetColumnValue<string>(KcbDonthuoc.Columns.LoidanBacsi);
			}
			set
			{
				base.SetColumnValue(KcbDonthuoc.Columns.LoidanBacsi, value);
			}
		}

		// Token: 0x17000B08 RID: 2824
		// (get) Token: 0x06001C12 RID: 7186 RVA: 0x0006BE6C File Offset: 0x0006A06C
		// (set) Token: 0x06001C13 RID: 7187 RVA: 0x0006BE89 File Offset: 0x0006A089
		[Bindable(true)]
		[XmlAttribute("NgayTaikham")]
		public DateTime? NgayTaikham
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbDonthuoc.Columns.NgayTaikham);
			}
			set
			{
				base.SetColumnValue(KcbDonthuoc.Columns.NgayTaikham, value);
			}
		}

		// Token: 0x17000B09 RID: 2825
		// (get) Token: 0x06001C14 RID: 7188 RVA: 0x0006BEA0 File Offset: 0x0006A0A0
		// (set) Token: 0x06001C15 RID: 7189 RVA: 0x0006BEBD File Offset: 0x0006A0BD
		[XmlAttribute("TaiKham")]
		[Bindable(true)]
		public string TaiKham
		{
			get
			{
				return base.GetColumnValue<string>(KcbDonthuoc.Columns.TaiKham);
			}
			set
			{
				base.SetColumnValue(KcbDonthuoc.Columns.TaiKham, value);
			}
		}

		// Token: 0x17000B0A RID: 2826
		// (get) Token: 0x06001C16 RID: 7190 RVA: 0x0006BED0 File Offset: 0x0006A0D0
		// (set) Token: 0x06001C17 RID: 7191 RVA: 0x0006BEED File Offset: 0x0006A0ED
		[XmlAttribute("MaKhoaThuchien")]
		[Bindable(true)]
		public string MaKhoaThuchien
		{
			get
			{
				return base.GetColumnValue<string>(KcbDonthuoc.Columns.MaKhoaThuchien);
			}
			set
			{
				base.SetColumnValue(KcbDonthuoc.Columns.MaKhoaThuchien, value);
			}
		}

		// Token: 0x17000B0B RID: 2827
		// (get) Token: 0x06001C18 RID: 7192 RVA: 0x0006BF00 File Offset: 0x0006A100
		// (set) Token: 0x06001C19 RID: 7193 RVA: 0x0006BF1D File Offset: 0x0006A11D
		[XmlAttribute("NgayCapphat")]
		[Bindable(true)]
		public DateTime? NgayCapphat
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbDonthuoc.Columns.NgayCapphat);
			}
			set
			{
				base.SetColumnValue(KcbDonthuoc.Columns.NgayCapphat, value);
			}
		}

		// Token: 0x17000B0C RID: 2828
		// (get) Token: 0x06001C1A RID: 7194 RVA: 0x0006BF34 File Offset: 0x0006A134
		// (set) Token: 0x06001C1B RID: 7195 RVA: 0x0006BF51 File Offset: 0x0006A151
		[Bindable(true)]
		[XmlAttribute("KieuThuocvattu")]
		public string KieuThuocvattu
		{
			get
			{
				return base.GetColumnValue<string>(KcbDonthuoc.Columns.KieuThuocvattu);
			}
			set
			{
				base.SetColumnValue(KcbDonthuoc.Columns.KieuThuocvattu, value);
			}
		}

		// Token: 0x17000B0D RID: 2829
		// (get) Token: 0x06001C1C RID: 7196 RVA: 0x0006BF64 File Offset: 0x0006A164
		// (set) Token: 0x06001C1D RID: 7197 RVA: 0x0006BF81 File Offset: 0x0006A181
		[XmlAttribute("NgayChot")]
		[Bindable(true)]
		public DateTime? NgayChot
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbDonthuoc.Columns.NgayChot);
			}
			set
			{
				base.SetColumnValue(KcbDonthuoc.Columns.NgayChot, value);
			}
		}

		// Token: 0x17000B0E RID: 2830
		// (get) Token: 0x06001C1E RID: 7198 RVA: 0x0006BF98 File Offset: 0x0006A198
		// (set) Token: 0x06001C1F RID: 7199 RVA: 0x0006BFB5 File Offset: 0x0006A1B5
		[Bindable(true)]
		[XmlAttribute("IdChot")]
		public int? IdChot
		{
			get
			{
				return base.GetColumnValue<int?>(KcbDonthuoc.Columns.IdChot);
			}
			set
			{
				base.SetColumnValue(KcbDonthuoc.Columns.IdChot, value);
			}
		}

		// Token: 0x17000B0F RID: 2831
		// (get) Token: 0x06001C20 RID: 7200 RVA: 0x0006BFCC File Offset: 0x0006A1CC
		// (set) Token: 0x06001C21 RID: 7201 RVA: 0x0006BFE9 File Offset: 0x0006A1E9
		[Bindable(true)]
		[XmlAttribute("NgayHuychot")]
		public DateTime? NgayHuychot
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbDonthuoc.Columns.NgayHuychot);
			}
			set
			{
				base.SetColumnValue(KcbDonthuoc.Columns.NgayHuychot, value);
			}
		}

		// Token: 0x17000B10 RID: 2832
		// (get) Token: 0x06001C22 RID: 7202 RVA: 0x0006C000 File Offset: 0x0006A200
		// (set) Token: 0x06001C23 RID: 7203 RVA: 0x0006C01D File Offset: 0x0006A21D
		[XmlAttribute("NguoiHuychot")]
		[Bindable(true)]
		public string NguoiHuychot
		{
			get
			{
				return base.GetColumnValue<string>(KcbDonthuoc.Columns.NguoiHuychot);
			}
			set
			{
				base.SetColumnValue(KcbDonthuoc.Columns.NguoiHuychot, value);
			}
		}

		// Token: 0x17000B11 RID: 2833
		// (get) Token: 0x06001C24 RID: 7204 RVA: 0x0006C030 File Offset: 0x0006A230
		// (set) Token: 0x06001C25 RID: 7205 RVA: 0x0006C04D File Offset: 0x0006A24D
		[XmlAttribute("LydoHuychot")]
		[Bindable(true)]
		public string LydoHuychot
		{
			get
			{
				return base.GetColumnValue<string>(KcbDonthuoc.Columns.LydoHuychot);
			}
			set
			{
				base.SetColumnValue(KcbDonthuoc.Columns.LydoHuychot, value);
			}
		}

		// Token: 0x17000B12 RID: 2834
		// (get) Token: 0x06001C26 RID: 7206 RVA: 0x0006C060 File Offset: 0x0006A260
		// (set) Token: 0x06001C27 RID: 7207 RVA: 0x0006C07D File Offset: 0x0006A27D
		[XmlAttribute("NgayHuyxacnhan")]
		[Bindable(true)]
		public DateTime? NgayHuyxacnhan
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbDonthuoc.Columns.NgayHuyxacnhan);
			}
			set
			{
				base.SetColumnValue(KcbDonthuoc.Columns.NgayHuyxacnhan, value);
			}
		}

		// Token: 0x17000B13 RID: 2835
		// (get) Token: 0x06001C28 RID: 7208 RVA: 0x0006C094 File Offset: 0x0006A294
		// (set) Token: 0x06001C29 RID: 7209 RVA: 0x0006C0B1 File Offset: 0x0006A2B1
		[Bindable(true)]
		[XmlAttribute("NguoiHuyxacnhan")]
		public string NguoiHuyxacnhan
		{
			get
			{
				return base.GetColumnValue<string>(KcbDonthuoc.Columns.NguoiHuyxacnhan);
			}
			set
			{
				base.SetColumnValue(KcbDonthuoc.Columns.NguoiHuyxacnhan, value);
			}
		}

		// Token: 0x17000B14 RID: 2836
		// (get) Token: 0x06001C2A RID: 7210 RVA: 0x0006C0C4 File Offset: 0x0006A2C4
		// (set) Token: 0x06001C2B RID: 7211 RVA: 0x0006C0E1 File Offset: 0x0006A2E1
		[XmlAttribute("LydoHuyxacnhan")]
		[Bindable(true)]
		public string LydoHuyxacnhan
		{
			get
			{
				return base.GetColumnValue<string>(KcbDonthuoc.Columns.LydoHuyxacnhan);
			}
			set
			{
				base.SetColumnValue(KcbDonthuoc.Columns.LydoHuyxacnhan, value);
			}
		}

		// Token: 0x17000B15 RID: 2837
		// (get) Token: 0x06001C2C RID: 7212 RVA: 0x0006C0F4 File Offset: 0x0006A2F4
		// (set) Token: 0x06001C2D RID: 7213 RVA: 0x0006C111 File Offset: 0x0006A311
		[Bindable(true)]
		[XmlAttribute("NgayXacnhan")]
		public DateTime? NgayXacnhan
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbDonthuoc.Columns.NgayXacnhan);
			}
			set
			{
				base.SetColumnValue(KcbDonthuoc.Columns.NgayXacnhan, value);
			}
		}

		// Token: 0x17000B16 RID: 2838
		// (get) Token: 0x06001C2E RID: 7214 RVA: 0x0006C128 File Offset: 0x0006A328
		// (set) Token: 0x06001C2F RID: 7215 RVA: 0x0006C145 File Offset: 0x0006A345
		[Bindable(true)]
		[XmlAttribute("NguoiXacnhan")]
		public string NguoiXacnhan
		{
			get
			{
				return base.GetColumnValue<string>(KcbDonthuoc.Columns.NguoiXacnhan);
			}
			set
			{
				base.SetColumnValue(KcbDonthuoc.Columns.NguoiXacnhan, value);
			}
		}

		// Token: 0x17000B17 RID: 2839
		// (get) Token: 0x06001C30 RID: 7216 RVA: 0x0006C158 File Offset: 0x0006A358
		// (set) Token: 0x06001C31 RID: 7217 RVA: 0x0006C175 File Offset: 0x0006A375
		[Bindable(true)]
		[XmlAttribute("IdLichsuDoituongKcb")]
		public long? IdLichsuDoituongKcb
		{
			get
			{
				return base.GetColumnValue<long?>(KcbDonthuoc.Columns.IdLichsuDoituongKcb);
			}
			set
			{
				base.SetColumnValue(KcbDonthuoc.Columns.IdLichsuDoituongKcb, value);
			}
		}

		// Token: 0x17000B18 RID: 2840
		// (get) Token: 0x06001C32 RID: 7218 RVA: 0x0006C18C File Offset: 0x0006A38C
		// (set) Token: 0x06001C33 RID: 7219 RVA: 0x0006C1A9 File Offset: 0x0006A3A9
		[XmlAttribute("MatheBhyt")]
		[Bindable(true)]
		public string MatheBhyt
		{
			get
			{
				return base.GetColumnValue<string>(KcbDonthuoc.Columns.MatheBhyt);
			}
			set
			{
				base.SetColumnValue(KcbDonthuoc.Columns.MatheBhyt, value);
			}
		}

		// Token: 0x17000B19 RID: 2841
		// (get) Token: 0x06001C34 RID: 7220 RVA: 0x0006C1BC File Offset: 0x0006A3BC
		// (set) Token: 0x06001C35 RID: 7221 RVA: 0x0006C1D9 File Offset: 0x0006A3D9
		[XmlAttribute("IpMaytao")]
		[Bindable(true)]
		public string IpMaytao
		{
			get
			{
				return base.GetColumnValue<string>(KcbDonthuoc.Columns.IpMaytao);
			}
			set
			{
				base.SetColumnValue(KcbDonthuoc.Columns.IpMaytao, value);
			}
		}

		// Token: 0x17000B1A RID: 2842
		// (get) Token: 0x06001C36 RID: 7222 RVA: 0x0006C1EC File Offset: 0x0006A3EC
		// (set) Token: 0x06001C37 RID: 7223 RVA: 0x0006C209 File Offset: 0x0006A409
		[Bindable(true)]
		[XmlAttribute("IpMaysua")]
		public string IpMaysua
		{
			get
			{
				return base.GetColumnValue<string>(KcbDonthuoc.Columns.IpMaysua);
			}
			set
			{
				base.SetColumnValue(KcbDonthuoc.Columns.IpMaysua, value);
			}
		}

		// Token: 0x17000B1B RID: 2843
		// (get) Token: 0x06001C38 RID: 7224 RVA: 0x0006C21C File Offset: 0x0006A41C
		// (set) Token: 0x06001C39 RID: 7225 RVA: 0x0006C239 File Offset: 0x0006A439
		[Bindable(true)]
		[XmlAttribute("TenMaytao")]
		public string TenMaytao
		{
			get
			{
				return base.GetColumnValue<string>(KcbDonthuoc.Columns.TenMaytao);
			}
			set
			{
				base.SetColumnValue(KcbDonthuoc.Columns.TenMaytao, value);
			}
		}

		// Token: 0x17000B1C RID: 2844
		// (get) Token: 0x06001C3A RID: 7226 RVA: 0x0006C24C File Offset: 0x0006A44C
		// (set) Token: 0x06001C3B RID: 7227 RVA: 0x0006C269 File Offset: 0x0006A469
		[XmlAttribute("TenMaysua")]
		[Bindable(true)]
		public string TenMaysua
		{
			get
			{
				return base.GetColumnValue<string>(KcbDonthuoc.Columns.TenMaysua);
			}
			set
			{
				base.SetColumnValue(KcbDonthuoc.Columns.TenMaysua, value);
			}
		}

		// Token: 0x17000B1D RID: 2845
		// (get) Token: 0x06001C3C RID: 7228 RVA: 0x0006C27C File Offset: 0x0006A47C
		// (set) Token: 0x06001C3D RID: 7229 RVA: 0x0006C299 File Offset: 0x0006A499
		[Bindable(true)]
		[XmlAttribute("LastActionName")]
		public string LastActionName
		{
			get
			{
				return base.GetColumnValue<string>(KcbDonthuoc.Columns.LastActionName);
			}
			set
			{
				base.SetColumnValue(KcbDonthuoc.Columns.LastActionName, value);
			}
		}

		// Token: 0x06001C3E RID: 7230 RVA: 0x0006C2AC File Offset: 0x0006A4AC
		public static void Insert(long? varIdPhieudieutri, int? varIdKhoadieutri, long? varIdDonthuocthaythe, long? varIdKham, long? varIdBenhnhan, string varMaLuotkham, DateTime varNgayKedon, short? varIdBacsiChidinh, byte varTrangThai, byte? varTthaiTonghop, byte varTrangthaiThanhtoan, DateTime? varNgayThanhtoan, int? varIdGoi, byte? varTrongGoi, string varNguoiTao, DateTime varNgayTao, string varNguoiSua, DateTime? varNgaySua, string varMotaThem, string varTenDonthuoc, string varMaDoituongKcb, byte? varNoitru, byte? varKieuDonthuoc, short? varIdPhongkham, long? varIdBuongGiuong, short? varIdBuongNoitru, short? varIdGiuongNoitru, string varLoidanBacsi, DateTime? varNgayTaikham, string varTaiKham, string varMaKhoaThuchien, DateTime? varNgayCapphat, string varKieuThuocvattu, DateTime? varNgayChot, int? varIdChot, DateTime? varNgayHuychot, string varNguoiHuychot, string varLydoHuychot, DateTime? varNgayHuyxacnhan, string varNguoiHuyxacnhan, string varLydoHuyxacnhan, DateTime? varNgayXacnhan, string varNguoiXacnhan, long? varIdLichsuDoituongKcb, string varMatheBhyt, string varIpMaytao, string varIpMaysua, string varTenMaytao, string varTenMaysua, string varLastActionName)
		{
			KcbDonthuoc kcbDonthuoc = new KcbDonthuoc();
			kcbDonthuoc.IdPhieudieutri = varIdPhieudieutri;
			kcbDonthuoc.IdKhoadieutri = varIdKhoadieutri;
			kcbDonthuoc.IdDonthuocthaythe = varIdDonthuocthaythe;
			kcbDonthuoc.IdKham = varIdKham;
			kcbDonthuoc.IdBenhnhan = varIdBenhnhan;
			kcbDonthuoc.MaLuotkham = varMaLuotkham;
			kcbDonthuoc.NgayKedon = varNgayKedon;
			kcbDonthuoc.IdBacsiChidinh = varIdBacsiChidinh;
			kcbDonthuoc.TrangThai = varTrangThai;
			kcbDonthuoc.TthaiTonghop = varTthaiTonghop;
			kcbDonthuoc.TrangthaiThanhtoan = varTrangthaiThanhtoan;
			kcbDonthuoc.NgayThanhtoan = varNgayThanhtoan;
			kcbDonthuoc.IdGoi = varIdGoi;
			kcbDonthuoc.TrongGoi = varTrongGoi;
			kcbDonthuoc.NguoiTao = varNguoiTao;
			kcbDonthuoc.NgayTao = varNgayTao;
			kcbDonthuoc.NguoiSua = varNguoiSua;
			kcbDonthuoc.NgaySua = varNgaySua;
			kcbDonthuoc.MotaThem = varMotaThem;
			kcbDonthuoc.TenDonthuoc = varTenDonthuoc;
			kcbDonthuoc.MaDoituongKcb = varMaDoituongKcb;
			kcbDonthuoc.Noitru = varNoitru;
			kcbDonthuoc.KieuDonthuoc = varKieuDonthuoc;
			kcbDonthuoc.IdPhongkham = varIdPhongkham;
			kcbDonthuoc.IdBuongGiuong = varIdBuongGiuong;
			kcbDonthuoc.IdBuongNoitru = varIdBuongNoitru;
			kcbDonthuoc.IdGiuongNoitru = varIdGiuongNoitru;
			kcbDonthuoc.LoidanBacsi = varLoidanBacsi;
			kcbDonthuoc.NgayTaikham = varNgayTaikham;
			kcbDonthuoc.TaiKham = varTaiKham;
			kcbDonthuoc.MaKhoaThuchien = varMaKhoaThuchien;
			kcbDonthuoc.NgayCapphat = varNgayCapphat;
			kcbDonthuoc.KieuThuocvattu = varKieuThuocvattu;
			kcbDonthuoc.NgayChot = varNgayChot;
			kcbDonthuoc.IdChot = varIdChot;
			kcbDonthuoc.NgayHuychot = varNgayHuychot;
			kcbDonthuoc.NguoiHuychot = varNguoiHuychot;
			kcbDonthuoc.LydoHuychot = varLydoHuychot;
			kcbDonthuoc.NgayHuyxacnhan = varNgayHuyxacnhan;
			kcbDonthuoc.NguoiHuyxacnhan = varNguoiHuyxacnhan;
			kcbDonthuoc.LydoHuyxacnhan = varLydoHuyxacnhan;
			kcbDonthuoc.NgayXacnhan = varNgayXacnhan;
			kcbDonthuoc.NguoiXacnhan = varNguoiXacnhan;
			kcbDonthuoc.IdLichsuDoituongKcb = varIdLichsuDoituongKcb;
			kcbDonthuoc.MatheBhyt = varMatheBhyt;
			kcbDonthuoc.IpMaytao = varIpMaytao;
			kcbDonthuoc.IpMaysua = varIpMaysua;
			kcbDonthuoc.TenMaytao = varTenMaytao;
			kcbDonthuoc.TenMaysua = varTenMaysua;
			kcbDonthuoc.LastActionName = varLastActionName;
			if (HttpContext.Current != null)
			{
				kcbDonthuoc.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbDonthuoc.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06001C3F RID: 7231 RVA: 0x0006C4C0 File Offset: 0x0006A6C0
		public static void Update(long varIdDonthuoc, long? varIdPhieudieutri, int? varIdKhoadieutri, long? varIdDonthuocthaythe, long? varIdKham, long? varIdBenhnhan, string varMaLuotkham, DateTime varNgayKedon, short? varIdBacsiChidinh, byte varTrangThai, byte? varTthaiTonghop, byte varTrangthaiThanhtoan, DateTime? varNgayThanhtoan, int? varIdGoi, byte? varTrongGoi, string varNguoiTao, DateTime varNgayTao, string varNguoiSua, DateTime? varNgaySua, string varMotaThem, string varTenDonthuoc, string varMaDoituongKcb, byte? varNoitru, byte? varKieuDonthuoc, short? varIdPhongkham, long? varIdBuongGiuong, short? varIdBuongNoitru, short? varIdGiuongNoitru, string varLoidanBacsi, DateTime? varNgayTaikham, string varTaiKham, string varMaKhoaThuchien, DateTime? varNgayCapphat, string varKieuThuocvattu, DateTime? varNgayChot, int? varIdChot, DateTime? varNgayHuychot, string varNguoiHuychot, string varLydoHuychot, DateTime? varNgayHuyxacnhan, string varNguoiHuyxacnhan, string varLydoHuyxacnhan, DateTime? varNgayXacnhan, string varNguoiXacnhan, long? varIdLichsuDoituongKcb, string varMatheBhyt, string varIpMaytao, string varIpMaysua, string varTenMaytao, string varTenMaysua, string varLastActionName)
		{
			KcbDonthuoc kcbDonthuoc = new KcbDonthuoc();
			kcbDonthuoc.IdDonthuoc = varIdDonthuoc;
			kcbDonthuoc.IdPhieudieutri = varIdPhieudieutri;
			kcbDonthuoc.IdKhoadieutri = varIdKhoadieutri;
			kcbDonthuoc.IdDonthuocthaythe = varIdDonthuocthaythe;
			kcbDonthuoc.IdKham = varIdKham;
			kcbDonthuoc.IdBenhnhan = varIdBenhnhan;
			kcbDonthuoc.MaLuotkham = varMaLuotkham;
			kcbDonthuoc.NgayKedon = varNgayKedon;
			kcbDonthuoc.IdBacsiChidinh = varIdBacsiChidinh;
			kcbDonthuoc.TrangThai = varTrangThai;
			kcbDonthuoc.TthaiTonghop = varTthaiTonghop;
			kcbDonthuoc.TrangthaiThanhtoan = varTrangthaiThanhtoan;
			kcbDonthuoc.NgayThanhtoan = varNgayThanhtoan;
			kcbDonthuoc.IdGoi = varIdGoi;
			kcbDonthuoc.TrongGoi = varTrongGoi;
			kcbDonthuoc.NguoiTao = varNguoiTao;
			kcbDonthuoc.NgayTao = varNgayTao;
			kcbDonthuoc.NguoiSua = varNguoiSua;
			kcbDonthuoc.NgaySua = varNgaySua;
			kcbDonthuoc.MotaThem = varMotaThem;
			kcbDonthuoc.TenDonthuoc = varTenDonthuoc;
			kcbDonthuoc.MaDoituongKcb = varMaDoituongKcb;
			kcbDonthuoc.Noitru = varNoitru;
			kcbDonthuoc.KieuDonthuoc = varKieuDonthuoc;
			kcbDonthuoc.IdPhongkham = varIdPhongkham;
			kcbDonthuoc.IdBuongGiuong = varIdBuongGiuong;
			kcbDonthuoc.IdBuongNoitru = varIdBuongNoitru;
			kcbDonthuoc.IdGiuongNoitru = varIdGiuongNoitru;
			kcbDonthuoc.LoidanBacsi = varLoidanBacsi;
			kcbDonthuoc.NgayTaikham = varNgayTaikham;
			kcbDonthuoc.TaiKham = varTaiKham;
			kcbDonthuoc.MaKhoaThuchien = varMaKhoaThuchien;
			kcbDonthuoc.NgayCapphat = varNgayCapphat;
			kcbDonthuoc.KieuThuocvattu = varKieuThuocvattu;
			kcbDonthuoc.NgayChot = varNgayChot;
			kcbDonthuoc.IdChot = varIdChot;
			kcbDonthuoc.NgayHuychot = varNgayHuychot;
			kcbDonthuoc.NguoiHuychot = varNguoiHuychot;
			kcbDonthuoc.LydoHuychot = varLydoHuychot;
			kcbDonthuoc.NgayHuyxacnhan = varNgayHuyxacnhan;
			kcbDonthuoc.NguoiHuyxacnhan = varNguoiHuyxacnhan;
			kcbDonthuoc.LydoHuyxacnhan = varLydoHuyxacnhan;
			kcbDonthuoc.NgayXacnhan = varNgayXacnhan;
			kcbDonthuoc.NguoiXacnhan = varNguoiXacnhan;
			kcbDonthuoc.IdLichsuDoituongKcb = varIdLichsuDoituongKcb;
			kcbDonthuoc.MatheBhyt = varMatheBhyt;
			kcbDonthuoc.IpMaytao = varIpMaytao;
			kcbDonthuoc.IpMaysua = varIpMaysua;
			kcbDonthuoc.TenMaytao = varTenMaytao;
			kcbDonthuoc.TenMaysua = varTenMaysua;
			kcbDonthuoc.LastActionName = varLastActionName;
			kcbDonthuoc.IsNew = false;
			if (HttpContext.Current != null)
			{
				kcbDonthuoc.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbDonthuoc.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000B1E RID: 2846
		// (get) Token: 0x06001C40 RID: 7232 RVA: 0x0006C6E4 File Offset: 0x0006A8E4
		public static TableSchema.TableColumn IdDonthuocColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[0];
			}
		}

		// Token: 0x17000B1F RID: 2847
		// (get) Token: 0x06001C41 RID: 7233 RVA: 0x0006C708 File Offset: 0x0006A908
		public static TableSchema.TableColumn IdPhieudieutriColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[1];
			}
		}

		// Token: 0x17000B20 RID: 2848
		// (get) Token: 0x06001C42 RID: 7234 RVA: 0x0006C72C File Offset: 0x0006A92C
		public static TableSchema.TableColumn IdKhoadieutriColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[2];
			}
		}

		// Token: 0x17000B21 RID: 2849
		// (get) Token: 0x06001C43 RID: 7235 RVA: 0x0006C750 File Offset: 0x0006A950
		public static TableSchema.TableColumn IdDonthuocthaytheColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[3];
			}
		}

		// Token: 0x17000B22 RID: 2850
		// (get) Token: 0x06001C44 RID: 7236 RVA: 0x0006C774 File Offset: 0x0006A974
		public static TableSchema.TableColumn IdKhamColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[4];
			}
		}

		// Token: 0x17000B23 RID: 2851
		// (get) Token: 0x06001C45 RID: 7237 RVA: 0x0006C798 File Offset: 0x0006A998
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[5];
			}
		}

		// Token: 0x17000B24 RID: 2852
		// (get) Token: 0x06001C46 RID: 7238 RVA: 0x0006C7BC File Offset: 0x0006A9BC
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[6];
			}
		}

		// Token: 0x17000B25 RID: 2853
		// (get) Token: 0x06001C47 RID: 7239 RVA: 0x0006C7E0 File Offset: 0x0006A9E0
		public static TableSchema.TableColumn NgayKedonColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[7];
			}
		}

		// Token: 0x17000B26 RID: 2854
		// (get) Token: 0x06001C48 RID: 7240 RVA: 0x0006C804 File Offset: 0x0006AA04
		public static TableSchema.TableColumn IdBacsiChidinhColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[8];
			}
		}

		// Token: 0x17000B27 RID: 2855
		// (get) Token: 0x06001C49 RID: 7241 RVA: 0x0006C828 File Offset: 0x0006AA28
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[9];
			}
		}

		// Token: 0x17000B28 RID: 2856
		// (get) Token: 0x06001C4A RID: 7242 RVA: 0x0006C84C File Offset: 0x0006AA4C
		public static TableSchema.TableColumn TthaiTonghopColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[10];
			}
		}

		// Token: 0x17000B29 RID: 2857
		// (get) Token: 0x06001C4B RID: 7243 RVA: 0x0006C870 File Offset: 0x0006AA70
		public static TableSchema.TableColumn TrangthaiThanhtoanColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[11];
			}
		}

		// Token: 0x17000B2A RID: 2858
		// (get) Token: 0x06001C4C RID: 7244 RVA: 0x0006C894 File Offset: 0x0006AA94
		public static TableSchema.TableColumn NgayThanhtoanColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[12];
			}
		}

		// Token: 0x17000B2B RID: 2859
		// (get) Token: 0x06001C4D RID: 7245 RVA: 0x0006C8B8 File Offset: 0x0006AAB8
		public static TableSchema.TableColumn IdGoiColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[13];
			}
		}

		// Token: 0x17000B2C RID: 2860
		// (get) Token: 0x06001C4E RID: 7246 RVA: 0x0006C8DC File Offset: 0x0006AADC
		public static TableSchema.TableColumn TrongGoiColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[14];
			}
		}

		// Token: 0x17000B2D RID: 2861
		// (get) Token: 0x06001C4F RID: 7247 RVA: 0x0006C900 File Offset: 0x0006AB00
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[15];
			}
		}

		// Token: 0x17000B2E RID: 2862
		// (get) Token: 0x06001C50 RID: 7248 RVA: 0x0006C924 File Offset: 0x0006AB24
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[16];
			}
		}

		// Token: 0x17000B2F RID: 2863
		// (get) Token: 0x06001C51 RID: 7249 RVA: 0x0006C948 File Offset: 0x0006AB48
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[17];
			}
		}

		// Token: 0x17000B30 RID: 2864
		// (get) Token: 0x06001C52 RID: 7250 RVA: 0x0006C96C File Offset: 0x0006AB6C
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[18];
			}
		}

		// Token: 0x17000B31 RID: 2865
		// (get) Token: 0x06001C53 RID: 7251 RVA: 0x0006C990 File Offset: 0x0006AB90
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[19];
			}
		}

		// Token: 0x17000B32 RID: 2866
		// (get) Token: 0x06001C54 RID: 7252 RVA: 0x0006C9B4 File Offset: 0x0006ABB4
		public static TableSchema.TableColumn TenDonthuocColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[20];
			}
		}

		// Token: 0x17000B33 RID: 2867
		// (get) Token: 0x06001C55 RID: 7253 RVA: 0x0006C9D8 File Offset: 0x0006ABD8
		public static TableSchema.TableColumn MaDoituongKcbColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[21];
			}
		}

		// Token: 0x17000B34 RID: 2868
		// (get) Token: 0x06001C56 RID: 7254 RVA: 0x0006C9FC File Offset: 0x0006ABFC
		public static TableSchema.TableColumn NoitruColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[22];
			}
		}

		// Token: 0x17000B35 RID: 2869
		// (get) Token: 0x06001C57 RID: 7255 RVA: 0x0006CA20 File Offset: 0x0006AC20
		public static TableSchema.TableColumn KieuDonthuocColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[23];
			}
		}

		// Token: 0x17000B36 RID: 2870
		// (get) Token: 0x06001C58 RID: 7256 RVA: 0x0006CA44 File Offset: 0x0006AC44
		public static TableSchema.TableColumn IdPhongkhamColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[24];
			}
		}

		// Token: 0x17000B37 RID: 2871
		// (get) Token: 0x06001C59 RID: 7257 RVA: 0x0006CA68 File Offset: 0x0006AC68
		public static TableSchema.TableColumn IdBuongGiuongColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[25];
			}
		}

		// Token: 0x17000B38 RID: 2872
		// (get) Token: 0x06001C5A RID: 7258 RVA: 0x0006CA8C File Offset: 0x0006AC8C
		public static TableSchema.TableColumn IdBuongNoitruColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[26];
			}
		}

		// Token: 0x17000B39 RID: 2873
		// (get) Token: 0x06001C5B RID: 7259 RVA: 0x0006CAB0 File Offset: 0x0006ACB0
		public static TableSchema.TableColumn IdGiuongNoitruColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[27];
			}
		}

		// Token: 0x17000B3A RID: 2874
		// (get) Token: 0x06001C5C RID: 7260 RVA: 0x0006CAD4 File Offset: 0x0006ACD4
		public static TableSchema.TableColumn LoidanBacsiColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[28];
			}
		}

		// Token: 0x17000B3B RID: 2875
		// (get) Token: 0x06001C5D RID: 7261 RVA: 0x0006CAF8 File Offset: 0x0006ACF8
		public static TableSchema.TableColumn NgayTaikhamColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[29];
			}
		}

		// Token: 0x17000B3C RID: 2876
		// (get) Token: 0x06001C5E RID: 7262 RVA: 0x0006CB1C File Offset: 0x0006AD1C
		public static TableSchema.TableColumn TaiKhamColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[30];
			}
		}

		// Token: 0x17000B3D RID: 2877
		// (get) Token: 0x06001C5F RID: 7263 RVA: 0x0006CB40 File Offset: 0x0006AD40
		public static TableSchema.TableColumn MaKhoaThuchienColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[31];
			}
		}

		// Token: 0x17000B3E RID: 2878
		// (get) Token: 0x06001C60 RID: 7264 RVA: 0x0006CB64 File Offset: 0x0006AD64
		public static TableSchema.TableColumn NgayCapphatColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[32];
			}
		}

		// Token: 0x17000B3F RID: 2879
		// (get) Token: 0x06001C61 RID: 7265 RVA: 0x0006CB88 File Offset: 0x0006AD88
		public static TableSchema.TableColumn KieuThuocvattuColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[33];
			}
		}

		// Token: 0x17000B40 RID: 2880
		// (get) Token: 0x06001C62 RID: 7266 RVA: 0x0006CBAC File Offset: 0x0006ADAC
		public static TableSchema.TableColumn NgayChotColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[34];
			}
		}

		// Token: 0x17000B41 RID: 2881
		// (get) Token: 0x06001C63 RID: 7267 RVA: 0x0006CBD0 File Offset: 0x0006ADD0
		public static TableSchema.TableColumn IdChotColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[35];
			}
		}

		// Token: 0x17000B42 RID: 2882
		// (get) Token: 0x06001C64 RID: 7268 RVA: 0x0006CBF4 File Offset: 0x0006ADF4
		public static TableSchema.TableColumn NgayHuychotColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[36];
			}
		}

		// Token: 0x17000B43 RID: 2883
		// (get) Token: 0x06001C65 RID: 7269 RVA: 0x0006CC18 File Offset: 0x0006AE18
		public static TableSchema.TableColumn NguoiHuychotColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[37];
			}
		}

		// Token: 0x17000B44 RID: 2884
		// (get) Token: 0x06001C66 RID: 7270 RVA: 0x0006CC3C File Offset: 0x0006AE3C
		public static TableSchema.TableColumn LydoHuychotColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[38];
			}
		}

		// Token: 0x17000B45 RID: 2885
		// (get) Token: 0x06001C67 RID: 7271 RVA: 0x0006CC60 File Offset: 0x0006AE60
		public static TableSchema.TableColumn NgayHuyxacnhanColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[39];
			}
		}

		// Token: 0x17000B46 RID: 2886
		// (get) Token: 0x06001C68 RID: 7272 RVA: 0x0006CC84 File Offset: 0x0006AE84
		public static TableSchema.TableColumn NguoiHuyxacnhanColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[40];
			}
		}

		// Token: 0x17000B47 RID: 2887
		// (get) Token: 0x06001C69 RID: 7273 RVA: 0x0006CCA8 File Offset: 0x0006AEA8
		public static TableSchema.TableColumn LydoHuyxacnhanColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[41];
			}
		}

		// Token: 0x17000B48 RID: 2888
		// (get) Token: 0x06001C6A RID: 7274 RVA: 0x0006CCCC File Offset: 0x0006AECC
		public static TableSchema.TableColumn NgayXacnhanColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[42];
			}
		}

		// Token: 0x17000B49 RID: 2889
		// (get) Token: 0x06001C6B RID: 7275 RVA: 0x0006CCF0 File Offset: 0x0006AEF0
		public static TableSchema.TableColumn NguoiXacnhanColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[43];
			}
		}

		// Token: 0x17000B4A RID: 2890
		// (get) Token: 0x06001C6C RID: 7276 RVA: 0x0006CD14 File Offset: 0x0006AF14
		public static TableSchema.TableColumn IdLichsuDoituongKcbColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[44];
			}
		}

		// Token: 0x17000B4B RID: 2891
		// (get) Token: 0x06001C6D RID: 7277 RVA: 0x0006CD38 File Offset: 0x0006AF38
		public static TableSchema.TableColumn MatheBhytColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[45];
			}
		}

		// Token: 0x17000B4C RID: 2892
		// (get) Token: 0x06001C6E RID: 7278 RVA: 0x0006CD5C File Offset: 0x0006AF5C
		public static TableSchema.TableColumn IpMaytaoColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[46];
			}
		}

		// Token: 0x17000B4D RID: 2893
		// (get) Token: 0x06001C6F RID: 7279 RVA: 0x0006CD80 File Offset: 0x0006AF80
		public static TableSchema.TableColumn IpMaysuaColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[47];
			}
		}

		// Token: 0x17000B4E RID: 2894
		// (get) Token: 0x06001C70 RID: 7280 RVA: 0x0006CDA4 File Offset: 0x0006AFA4
		public static TableSchema.TableColumn TenMaytaoColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[48];
			}
		}

		// Token: 0x17000B4F RID: 2895
		// (get) Token: 0x06001C71 RID: 7281 RVA: 0x0006CDC8 File Offset: 0x0006AFC8
		public static TableSchema.TableColumn TenMaysuaColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[49];
			}
		}

		// Token: 0x17000B50 RID: 2896
		// (get) Token: 0x06001C72 RID: 7282 RVA: 0x0006CDEC File Offset: 0x0006AFEC
		public static TableSchema.TableColumn LastActionNameColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[50];
			}
		}

		// Token: 0x06001C73 RID: 7283 RVA: 0x0006CE10 File Offset: 0x0006B010
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06001C74 RID: 7284 RVA: 0x0006CE28 File Offset: 0x0006B028
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06001C75 RID: 7285 RVA: 0x0006CE40 File Offset: 0x0006B040
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06001C76 RID: 7286 RVA: 0x0006CE48 File Offset: 0x0006B048
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001C77 RID: 7287 RVA: 0x0006CE51 File Offset: 0x0006B051
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001C78 RID: 7288 RVA: 0x0006CE5A File Offset: 0x0006B05A
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001C79 RID: 7289 RVA: 0x0006CE64 File Offset: 0x0006B064
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06001C7A RID: 7290 RVA: 0x0006CE7C File Offset: 0x0006B07C
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06001C7B RID: 7291 RVA: 0x0006CE94 File Offset: 0x0006B094
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06001C7C RID: 7292 RVA: 0x0006CEAC File Offset: 0x0006B0AC
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06001C7D RID: 7293 RVA: 0x0006CEC4 File Offset: 0x0006B0C4
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06001C7E RID: 7294 RVA: 0x0006CEDC File Offset: 0x0006B0DC
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06001C7F RID: 7295 RVA: 0x0006CEF3 File Offset: 0x0006B0F3
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06001C80 RID: 7296 RVA: 0x0006CEFB File Offset: 0x0006B0FB
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06001C81 RID: 7297 RVA: 0x0006CF03 File Offset: 0x0006B103
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06001C82 RID: 7298 RVA: 0x0006CF0C File Offset: 0x0006B10C
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06001C83 RID: 7299 RVA: 0x0006CF24 File Offset: 0x0006B124
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06001C84 RID: 7300 RVA: 0x0006CF3C File Offset: 0x0006B13C
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06001C85 RID: 7301 RVA: 0x0006CF54 File Offset: 0x0006B154
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06001C86 RID: 7302 RVA: 0x0006CF6B File Offset: 0x0006B16B
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06001C87 RID: 7303 RVA: 0x0006CF78 File Offset: 0x0006B178
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06001C88 RID: 7304 RVA: 0x0006CF90 File Offset: 0x0006B190
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06001C89 RID: 7305 RVA: 0x0006CFA8 File Offset: 0x0006B1A8
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06001C8A RID: 7306 RVA: 0x0006CFC0 File Offset: 0x0006B1C0
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06001C8B RID: 7307 RVA: 0x0006CFD8 File Offset: 0x0006B1D8
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06001C8C RID: 7308 RVA: 0x0006CFF0 File Offset: 0x0006B1F0
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06001C8D RID: 7309 RVA: 0x0006CFFC File Offset: 0x0006B1FC
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06001C8E RID: 7310 RVA: 0x0006D013 File Offset: 0x0006B213
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06001C8F RID: 7311 RVA: 0x0006D01C File Offset: 0x0006B21C
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06001C90 RID: 7312 RVA: 0x0006D028 File Offset: 0x0006B228
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06001C91 RID: 7313 RVA: 0x0006D03F File Offset: 0x0006B23F
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06001C92 RID: 7314 RVA: 0x0006D047 File Offset: 0x0006B247
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06001C93 RID: 7315 RVA: 0x0006D04F File Offset: 0x0006B24F
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06001C94 RID: 7316 RVA: 0x0006D058 File Offset: 0x0006B258
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06001C95 RID: 7317 RVA: 0x0006D06F File Offset: 0x0006B26F
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06001C96 RID: 7318 RVA: 0x0006D078 File Offset: 0x0006B278
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06001C97 RID: 7319 RVA: 0x0006D08F File Offset: 0x0006B28F
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06001C98 RID: 7320 RVA: 0x0006D098 File Offset: 0x0006B298
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06001C99 RID: 7321 RVA: 0x0006D0B0 File Offset: 0x0006B2B0
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06001C9A RID: 7322 RVA: 0x0006D0C8 File Offset: 0x0006B2C8
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020000D4 RID: 212
		public struct Columns
		{
			// Token: 0x04000624 RID: 1572
			public static string IdDonthuoc = "id_donthuoc";

			// Token: 0x04000625 RID: 1573
			public static string IdPhieudieutri = "id_phieudieutri";

			// Token: 0x04000626 RID: 1574
			public static string IdKhoadieutri = "id_khoadieutri";

			// Token: 0x04000627 RID: 1575
			public static string IdDonthuocthaythe = "id_donthuocthaythe";

			// Token: 0x04000628 RID: 1576
			public static string IdKham = "id_kham";

			// Token: 0x04000629 RID: 1577
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x0400062A RID: 1578
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x0400062B RID: 1579
			public static string NgayKedon = "ngay_kedon";

			// Token: 0x0400062C RID: 1580
			public static string IdBacsiChidinh = "id_bacsi_chidinh";

			// Token: 0x0400062D RID: 1581
			public static string TrangThai = "trang_thai";

			// Token: 0x0400062E RID: 1582
			public static string TthaiTonghop = "tthai_tonghop";

			// Token: 0x0400062F RID: 1583
			public static string TrangthaiThanhtoan = "trangthai_thanhtoan";

			// Token: 0x04000630 RID: 1584
			public static string NgayThanhtoan = "ngay_thanhtoan";

			// Token: 0x04000631 RID: 1585
			public static string IdGoi = "id_goi";

			// Token: 0x04000632 RID: 1586
			public static string TrongGoi = "trong_goi";

			// Token: 0x04000633 RID: 1587
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000634 RID: 1588
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000635 RID: 1589
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000636 RID: 1590
			public static string NgaySua = "ngay_sua";

			// Token: 0x04000637 RID: 1591
			public static string MotaThem = "mota_them";

			// Token: 0x04000638 RID: 1592
			public static string TenDonthuoc = "ten_donthuoc";

			// Token: 0x04000639 RID: 1593
			public static string MaDoituongKcb = "ma_doituong_kcb";

			// Token: 0x0400063A RID: 1594
			public static string Noitru = "noitru";

			// Token: 0x0400063B RID: 1595
			public static string KieuDonthuoc = "kieu_donthuoc";

			// Token: 0x0400063C RID: 1596
			public static string IdPhongkham = "id_phongkham";

			// Token: 0x0400063D RID: 1597
			public static string IdBuongGiuong = "id_buong_giuong";

			// Token: 0x0400063E RID: 1598
			public static string IdBuongNoitru = "id_buong_noitru";

			// Token: 0x0400063F RID: 1599
			public static string IdGiuongNoitru = "id_giuong_noitru";

			// Token: 0x04000640 RID: 1600
			public static string LoidanBacsi = "loidan_bacsi";

			// Token: 0x04000641 RID: 1601
			public static string NgayTaikham = "ngay_taikham";

			// Token: 0x04000642 RID: 1602
			public static string TaiKham = "tai_kham";

			// Token: 0x04000643 RID: 1603
			public static string MaKhoaThuchien = "ma_khoa_thuchien";

			// Token: 0x04000644 RID: 1604
			public static string NgayCapphat = "ngay_capphat";

			// Token: 0x04000645 RID: 1605
			public static string KieuThuocvattu = "kieu_thuocvattu";

			// Token: 0x04000646 RID: 1606
			public static string NgayChot = "ngay_chot";

			// Token: 0x04000647 RID: 1607
			public static string IdChot = "id_chot";

			// Token: 0x04000648 RID: 1608
			public static string NgayHuychot = "ngay_huychot";

			// Token: 0x04000649 RID: 1609
			public static string NguoiHuychot = "nguoi_huychot";

			// Token: 0x0400064A RID: 1610
			public static string LydoHuychot = "lydo_huychot";

			// Token: 0x0400064B RID: 1611
			public static string NgayHuyxacnhan = "ngay_huyxacnhan";

			// Token: 0x0400064C RID: 1612
			public static string NguoiHuyxacnhan = "nguoi_huyxacnhan";

			// Token: 0x0400064D RID: 1613
			public static string LydoHuyxacnhan = "lydo_huyxacnhan";

			// Token: 0x0400064E RID: 1614
			public static string NgayXacnhan = "ngay_xacnhan";

			// Token: 0x0400064F RID: 1615
			public static string NguoiXacnhan = "nguoi_xacnhan";

			// Token: 0x04000650 RID: 1616
			public static string IdLichsuDoituongKcb = "id_lichsu_doituong_Kcb";

			// Token: 0x04000651 RID: 1617
			public static string MatheBhyt = "mathe_bhyt";

			// Token: 0x04000652 RID: 1618
			public static string IpMaytao = "ip_maytao";

			// Token: 0x04000653 RID: 1619
			public static string IpMaysua = "ip_maysua";

			// Token: 0x04000654 RID: 1620
			public static string TenMaytao = "ten_maytao";

			// Token: 0x04000655 RID: 1621
			public static string TenMaysua = "ten_maysua";

			// Token: 0x04000656 RID: 1622
			public static string LastActionName = "LastActionName";
		}
	}
}
