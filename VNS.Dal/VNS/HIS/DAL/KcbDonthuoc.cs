using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000A7 RID: 167
	[Serializable]
	public class KcbDonthuoc : ActiveRecord<KcbDonthuoc>, IActiveRecord, IRecordBase
	{
		// Token: 0x06001482 RID: 5250 RVA: 0x0004CE44 File Offset: 0x0004B044
		public KcbDonthuoc()
		{
			KcbDonthuoc.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06001483 RID: 5251 RVA: 0x0004CE63 File Offset: 0x0004B063
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06001484 RID: 5252 RVA: 0x0004CE70 File Offset: 0x0004B070
		public KcbDonthuoc(bool useDatabaseDefaults)
		{
			KcbDonthuoc.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06001485 RID: 5253 RVA: 0x0004CEA2 File Offset: 0x0004B0A2
		public KcbDonthuoc(object keyID)
		{
			KcbDonthuoc.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06001486 RID: 5254 RVA: 0x0004CEC2 File Offset: 0x0004B0C2
		public KcbDonthuoc(string columnName, object columnValue)
		{
			KcbDonthuoc.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06001487 RID: 5255 RVA: 0x0004CEE3 File Offset: 0x0004B0E3
		protected static void SetSQLProps()
		{
			KcbDonthuoc.GetTableSchema();
		}

		// Token: 0x06001488 RID: 5256 RVA: 0x0004CEEC File Offset: 0x0004B0EC
		public static Query CreateQuery()
		{
			return new Query(KcbDonthuoc.Schema);
		}

		// Token: 0x170007B4 RID: 1972
		// (get) Token: 0x06001489 RID: 5257 RVA: 0x0004CF08 File Offset: 0x0004B108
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

		// Token: 0x0600148A RID: 5258 RVA: 0x0004CF34 File Offset: 0x0004B134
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

		// Token: 0x170007B5 RID: 1973
		// (get) Token: 0x0600148B RID: 5259 RVA: 0x0004E87C File Offset: 0x0004CA7C
		// (set) Token: 0x0600148C RID: 5260 RVA: 0x0004E899 File Offset: 0x0004CA99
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

		// Token: 0x170007B6 RID: 1974
		// (get) Token: 0x0600148D RID: 5261 RVA: 0x0004E8B0 File Offset: 0x0004CAB0
		// (set) Token: 0x0600148E RID: 5262 RVA: 0x0004E8CD File Offset: 0x0004CACD
		[XmlAttribute("IdPhieudieutri")]
		[Bindable(true)]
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

		// Token: 0x170007B7 RID: 1975
		// (get) Token: 0x0600148F RID: 5263 RVA: 0x0004E8E4 File Offset: 0x0004CAE4
		// (set) Token: 0x06001490 RID: 5264 RVA: 0x0004E901 File Offset: 0x0004CB01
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

		// Token: 0x170007B8 RID: 1976
		// (get) Token: 0x06001491 RID: 5265 RVA: 0x0004E918 File Offset: 0x0004CB18
		// (set) Token: 0x06001492 RID: 5266 RVA: 0x0004E935 File Offset: 0x0004CB35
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

		// Token: 0x170007B9 RID: 1977
		// (get) Token: 0x06001493 RID: 5267 RVA: 0x0004E94C File Offset: 0x0004CB4C
		// (set) Token: 0x06001494 RID: 5268 RVA: 0x0004E969 File Offset: 0x0004CB69
		[Bindable(true)]
		[XmlAttribute("IdKham")]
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

		// Token: 0x170007BA RID: 1978
		// (get) Token: 0x06001495 RID: 5269 RVA: 0x0004E980 File Offset: 0x0004CB80
		// (set) Token: 0x06001496 RID: 5270 RVA: 0x0004E99D File Offset: 0x0004CB9D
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

		// Token: 0x170007BB RID: 1979
		// (get) Token: 0x06001497 RID: 5271 RVA: 0x0004E9B4 File Offset: 0x0004CBB4
		// (set) Token: 0x06001498 RID: 5272 RVA: 0x0004E9D1 File Offset: 0x0004CBD1
		[XmlAttribute("MaLuotkham")]
		[Bindable(true)]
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

		// Token: 0x170007BC RID: 1980
		// (get) Token: 0x06001499 RID: 5273 RVA: 0x0004E9E4 File Offset: 0x0004CBE4
		// (set) Token: 0x0600149A RID: 5274 RVA: 0x0004EA01 File Offset: 0x0004CC01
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

		// Token: 0x170007BD RID: 1981
		// (get) Token: 0x0600149B RID: 5275 RVA: 0x0004EA18 File Offset: 0x0004CC18
		// (set) Token: 0x0600149C RID: 5276 RVA: 0x0004EA35 File Offset: 0x0004CC35
		[XmlAttribute("IdBacsiChidinh")]
		[Bindable(true)]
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

		// Token: 0x170007BE RID: 1982
		// (get) Token: 0x0600149D RID: 5277 RVA: 0x0004EA4C File Offset: 0x0004CC4C
		// (set) Token: 0x0600149E RID: 5278 RVA: 0x0004EA69 File Offset: 0x0004CC69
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

		// Token: 0x170007BF RID: 1983
		// (get) Token: 0x0600149F RID: 5279 RVA: 0x0004EA80 File Offset: 0x0004CC80
		// (set) Token: 0x060014A0 RID: 5280 RVA: 0x0004EA9D File Offset: 0x0004CC9D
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

		// Token: 0x170007C0 RID: 1984
		// (get) Token: 0x060014A1 RID: 5281 RVA: 0x0004EAB4 File Offset: 0x0004CCB4
		// (set) Token: 0x060014A2 RID: 5282 RVA: 0x0004EAD1 File Offset: 0x0004CCD1
		[XmlAttribute("TrangthaiThanhtoan")]
		[Bindable(true)]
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

		// Token: 0x170007C1 RID: 1985
		// (get) Token: 0x060014A3 RID: 5283 RVA: 0x0004EAE8 File Offset: 0x0004CCE8
		// (set) Token: 0x060014A4 RID: 5284 RVA: 0x0004EB05 File Offset: 0x0004CD05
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

		// Token: 0x170007C2 RID: 1986
		// (get) Token: 0x060014A5 RID: 5285 RVA: 0x0004EB1C File Offset: 0x0004CD1C
		// (set) Token: 0x060014A6 RID: 5286 RVA: 0x0004EB39 File Offset: 0x0004CD39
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

		// Token: 0x170007C3 RID: 1987
		// (get) Token: 0x060014A7 RID: 5287 RVA: 0x0004EB50 File Offset: 0x0004CD50
		// (set) Token: 0x060014A8 RID: 5288 RVA: 0x0004EB6D File Offset: 0x0004CD6D
		[XmlAttribute("TrongGoi")]
		[Bindable(true)]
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

		// Token: 0x170007C4 RID: 1988
		// (get) Token: 0x060014A9 RID: 5289 RVA: 0x0004EB84 File Offset: 0x0004CD84
		// (set) Token: 0x060014AA RID: 5290 RVA: 0x0004EBA1 File Offset: 0x0004CDA1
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

		// Token: 0x170007C5 RID: 1989
		// (get) Token: 0x060014AB RID: 5291 RVA: 0x0004EBB4 File Offset: 0x0004CDB4
		// (set) Token: 0x060014AC RID: 5292 RVA: 0x0004EBD1 File Offset: 0x0004CDD1
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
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

		// Token: 0x170007C6 RID: 1990
		// (get) Token: 0x060014AD RID: 5293 RVA: 0x0004EBE8 File Offset: 0x0004CDE8
		// (set) Token: 0x060014AE RID: 5294 RVA: 0x0004EC05 File Offset: 0x0004CE05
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

		// Token: 0x170007C7 RID: 1991
		// (get) Token: 0x060014AF RID: 5295 RVA: 0x0004EC18 File Offset: 0x0004CE18
		// (set) Token: 0x060014B0 RID: 5296 RVA: 0x0004EC35 File Offset: 0x0004CE35
		[XmlAttribute("NgaySua")]
		[Bindable(true)]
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

		// Token: 0x170007C8 RID: 1992
		// (get) Token: 0x060014B1 RID: 5297 RVA: 0x0004EC4C File Offset: 0x0004CE4C
		// (set) Token: 0x060014B2 RID: 5298 RVA: 0x0004EC69 File Offset: 0x0004CE69
		[Bindable(true)]
		[XmlAttribute("MotaThem")]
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

		// Token: 0x170007C9 RID: 1993
		// (get) Token: 0x060014B3 RID: 5299 RVA: 0x0004EC7C File Offset: 0x0004CE7C
		// (set) Token: 0x060014B4 RID: 5300 RVA: 0x0004EC99 File Offset: 0x0004CE99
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

		// Token: 0x170007CA RID: 1994
		// (get) Token: 0x060014B5 RID: 5301 RVA: 0x0004ECAC File Offset: 0x0004CEAC
		// (set) Token: 0x060014B6 RID: 5302 RVA: 0x0004ECC9 File Offset: 0x0004CEC9
		[XmlAttribute("MaDoituongKcb")]
		[Bindable(true)]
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

		// Token: 0x170007CB RID: 1995
		// (get) Token: 0x060014B7 RID: 5303 RVA: 0x0004ECDC File Offset: 0x0004CEDC
		// (set) Token: 0x060014B8 RID: 5304 RVA: 0x0004ECF9 File Offset: 0x0004CEF9
		[Bindable(true)]
		[XmlAttribute("Noitru")]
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

		// Token: 0x170007CC RID: 1996
		// (get) Token: 0x060014B9 RID: 5305 RVA: 0x0004ED10 File Offset: 0x0004CF10
		// (set) Token: 0x060014BA RID: 5306 RVA: 0x0004ED2D File Offset: 0x0004CF2D
		[XmlAttribute("KieuDonthuoc")]
		[Bindable(true)]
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

		// Token: 0x170007CD RID: 1997
		// (get) Token: 0x060014BB RID: 5307 RVA: 0x0004ED44 File Offset: 0x0004CF44
		// (set) Token: 0x060014BC RID: 5308 RVA: 0x0004ED61 File Offset: 0x0004CF61
		[Bindable(true)]
		[XmlAttribute("IdPhongkham")]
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

		// Token: 0x170007CE RID: 1998
		// (get) Token: 0x060014BD RID: 5309 RVA: 0x0004ED78 File Offset: 0x0004CF78
		// (set) Token: 0x060014BE RID: 5310 RVA: 0x0004ED95 File Offset: 0x0004CF95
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

		// Token: 0x170007CF RID: 1999
		// (get) Token: 0x060014BF RID: 5311 RVA: 0x0004EDAC File Offset: 0x0004CFAC
		// (set) Token: 0x060014C0 RID: 5312 RVA: 0x0004EDC9 File Offset: 0x0004CFC9
		[XmlAttribute("IdBuongNoitru")]
		[Bindable(true)]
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

		// Token: 0x170007D0 RID: 2000
		// (get) Token: 0x060014C1 RID: 5313 RVA: 0x0004EDE0 File Offset: 0x0004CFE0
		// (set) Token: 0x060014C2 RID: 5314 RVA: 0x0004EDFD File Offset: 0x0004CFFD
		[XmlAttribute("IdGiuongNoitru")]
		[Bindable(true)]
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

		// Token: 0x170007D1 RID: 2001
		// (get) Token: 0x060014C3 RID: 5315 RVA: 0x0004EE14 File Offset: 0x0004D014
		// (set) Token: 0x060014C4 RID: 5316 RVA: 0x0004EE31 File Offset: 0x0004D031
		[Bindable(true)]
		[XmlAttribute("LoidanBacsi")]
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

		// Token: 0x170007D2 RID: 2002
		// (get) Token: 0x060014C5 RID: 5317 RVA: 0x0004EE44 File Offset: 0x0004D044
		// (set) Token: 0x060014C6 RID: 5318 RVA: 0x0004EE61 File Offset: 0x0004D061
		[XmlAttribute("NgayTaikham")]
		[Bindable(true)]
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

		// Token: 0x170007D3 RID: 2003
		// (get) Token: 0x060014C7 RID: 5319 RVA: 0x0004EE78 File Offset: 0x0004D078
		// (set) Token: 0x060014C8 RID: 5320 RVA: 0x0004EE95 File Offset: 0x0004D095
		[Bindable(true)]
		[XmlAttribute("TaiKham")]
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

		// Token: 0x170007D4 RID: 2004
		// (get) Token: 0x060014C9 RID: 5321 RVA: 0x0004EEA8 File Offset: 0x0004D0A8
		// (set) Token: 0x060014CA RID: 5322 RVA: 0x0004EEC5 File Offset: 0x0004D0C5
		[Bindable(true)]
		[XmlAttribute("MaKhoaThuchien")]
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

		// Token: 0x170007D5 RID: 2005
		// (get) Token: 0x060014CB RID: 5323 RVA: 0x0004EED8 File Offset: 0x0004D0D8
		// (set) Token: 0x060014CC RID: 5324 RVA: 0x0004EEF5 File Offset: 0x0004D0F5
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

		// Token: 0x170007D6 RID: 2006
		// (get) Token: 0x060014CD RID: 5325 RVA: 0x0004EF0C File Offset: 0x0004D10C
		// (set) Token: 0x060014CE RID: 5326 RVA: 0x0004EF29 File Offset: 0x0004D129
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

		// Token: 0x170007D7 RID: 2007
		// (get) Token: 0x060014CF RID: 5327 RVA: 0x0004EF3C File Offset: 0x0004D13C
		// (set) Token: 0x060014D0 RID: 5328 RVA: 0x0004EF59 File Offset: 0x0004D159
		[Bindable(true)]
		[XmlAttribute("NgayChot")]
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

		// Token: 0x170007D8 RID: 2008
		// (get) Token: 0x060014D1 RID: 5329 RVA: 0x0004EF70 File Offset: 0x0004D170
		// (set) Token: 0x060014D2 RID: 5330 RVA: 0x0004EF8D File Offset: 0x0004D18D
		[XmlAttribute("IdChot")]
		[Bindable(true)]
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

		// Token: 0x170007D9 RID: 2009
		// (get) Token: 0x060014D3 RID: 5331 RVA: 0x0004EFA4 File Offset: 0x0004D1A4
		// (set) Token: 0x060014D4 RID: 5332 RVA: 0x0004EFC1 File Offset: 0x0004D1C1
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

		// Token: 0x170007DA RID: 2010
		// (get) Token: 0x060014D5 RID: 5333 RVA: 0x0004EFD8 File Offset: 0x0004D1D8
		// (set) Token: 0x060014D6 RID: 5334 RVA: 0x0004EFF5 File Offset: 0x0004D1F5
		[Bindable(true)]
		[XmlAttribute("NguoiHuychot")]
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

		// Token: 0x170007DB RID: 2011
		// (get) Token: 0x060014D7 RID: 5335 RVA: 0x0004F008 File Offset: 0x0004D208
		// (set) Token: 0x060014D8 RID: 5336 RVA: 0x0004F025 File Offset: 0x0004D225
		[Bindable(true)]
		[XmlAttribute("LydoHuychot")]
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

		// Token: 0x170007DC RID: 2012
		// (get) Token: 0x060014D9 RID: 5337 RVA: 0x0004F038 File Offset: 0x0004D238
		// (set) Token: 0x060014DA RID: 5338 RVA: 0x0004F055 File Offset: 0x0004D255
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

		// Token: 0x170007DD RID: 2013
		// (get) Token: 0x060014DB RID: 5339 RVA: 0x0004F06C File Offset: 0x0004D26C
		// (set) Token: 0x060014DC RID: 5340 RVA: 0x0004F089 File Offset: 0x0004D289
		[XmlAttribute("NguoiHuyxacnhan")]
		[Bindable(true)]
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

		// Token: 0x170007DE RID: 2014
		// (get) Token: 0x060014DD RID: 5341 RVA: 0x0004F09C File Offset: 0x0004D29C
		// (set) Token: 0x060014DE RID: 5342 RVA: 0x0004F0B9 File Offset: 0x0004D2B9
		[Bindable(true)]
		[XmlAttribute("LydoHuyxacnhan")]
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

		// Token: 0x170007DF RID: 2015
		// (get) Token: 0x060014DF RID: 5343 RVA: 0x0004F0CC File Offset: 0x0004D2CC
		// (set) Token: 0x060014E0 RID: 5344 RVA: 0x0004F0E9 File Offset: 0x0004D2E9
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

		// Token: 0x170007E0 RID: 2016
		// (get) Token: 0x060014E1 RID: 5345 RVA: 0x0004F100 File Offset: 0x0004D300
		// (set) Token: 0x060014E2 RID: 5346 RVA: 0x0004F11D File Offset: 0x0004D31D
		[XmlAttribute("NguoiXacnhan")]
		[Bindable(true)]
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

		// Token: 0x170007E1 RID: 2017
		// (get) Token: 0x060014E3 RID: 5347 RVA: 0x0004F130 File Offset: 0x0004D330
		// (set) Token: 0x060014E4 RID: 5348 RVA: 0x0004F14D File Offset: 0x0004D34D
		[XmlAttribute("IdLichsuDoituongKcb")]
		[Bindable(true)]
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

		// Token: 0x170007E2 RID: 2018
		// (get) Token: 0x060014E5 RID: 5349 RVA: 0x0004F164 File Offset: 0x0004D364
		// (set) Token: 0x060014E6 RID: 5350 RVA: 0x0004F181 File Offset: 0x0004D381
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

		// Token: 0x170007E3 RID: 2019
		// (get) Token: 0x060014E7 RID: 5351 RVA: 0x0004F194 File Offset: 0x0004D394
		// (set) Token: 0x060014E8 RID: 5352 RVA: 0x0004F1B1 File Offset: 0x0004D3B1
		[Bindable(true)]
		[XmlAttribute("IpMaytao")]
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

		// Token: 0x170007E4 RID: 2020
		// (get) Token: 0x060014E9 RID: 5353 RVA: 0x0004F1C4 File Offset: 0x0004D3C4
		// (set) Token: 0x060014EA RID: 5354 RVA: 0x0004F1E1 File Offset: 0x0004D3E1
		[XmlAttribute("IpMaysua")]
		[Bindable(true)]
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

		// Token: 0x170007E5 RID: 2021
		// (get) Token: 0x060014EB RID: 5355 RVA: 0x0004F1F4 File Offset: 0x0004D3F4
		// (set) Token: 0x060014EC RID: 5356 RVA: 0x0004F211 File Offset: 0x0004D411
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

		// Token: 0x170007E6 RID: 2022
		// (get) Token: 0x060014ED RID: 5357 RVA: 0x0004F224 File Offset: 0x0004D424
		// (set) Token: 0x060014EE RID: 5358 RVA: 0x0004F241 File Offset: 0x0004D441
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

		// Token: 0x170007E7 RID: 2023
		// (get) Token: 0x060014EF RID: 5359 RVA: 0x0004F254 File Offset: 0x0004D454
		// (set) Token: 0x060014F0 RID: 5360 RVA: 0x0004F271 File Offset: 0x0004D471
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

		// Token: 0x060014F1 RID: 5361 RVA: 0x0004F284 File Offset: 0x0004D484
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

		// Token: 0x060014F2 RID: 5362 RVA: 0x0004F498 File Offset: 0x0004D698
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

		// Token: 0x170007E8 RID: 2024
		// (get) Token: 0x060014F3 RID: 5363 RVA: 0x0004F6BC File Offset: 0x0004D8BC
		public static TableSchema.TableColumn IdDonthuocColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[0];
			}
		}

		// Token: 0x170007E9 RID: 2025
		// (get) Token: 0x060014F4 RID: 5364 RVA: 0x0004F6E0 File Offset: 0x0004D8E0
		public static TableSchema.TableColumn IdPhieudieutriColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[1];
			}
		}

		// Token: 0x170007EA RID: 2026
		// (get) Token: 0x060014F5 RID: 5365 RVA: 0x0004F704 File Offset: 0x0004D904
		public static TableSchema.TableColumn IdKhoadieutriColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[2];
			}
		}

		// Token: 0x170007EB RID: 2027
		// (get) Token: 0x060014F6 RID: 5366 RVA: 0x0004F728 File Offset: 0x0004D928
		public static TableSchema.TableColumn IdDonthuocthaytheColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[3];
			}
		}

		// Token: 0x170007EC RID: 2028
		// (get) Token: 0x060014F7 RID: 5367 RVA: 0x0004F74C File Offset: 0x0004D94C
		public static TableSchema.TableColumn IdKhamColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[4];
			}
		}

		// Token: 0x170007ED RID: 2029
		// (get) Token: 0x060014F8 RID: 5368 RVA: 0x0004F770 File Offset: 0x0004D970
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[5];
			}
		}

		// Token: 0x170007EE RID: 2030
		// (get) Token: 0x060014F9 RID: 5369 RVA: 0x0004F794 File Offset: 0x0004D994
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[6];
			}
		}

		// Token: 0x170007EF RID: 2031
		// (get) Token: 0x060014FA RID: 5370 RVA: 0x0004F7B8 File Offset: 0x0004D9B8
		public static TableSchema.TableColumn NgayKedonColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[7];
			}
		}

		// Token: 0x170007F0 RID: 2032
		// (get) Token: 0x060014FB RID: 5371 RVA: 0x0004F7DC File Offset: 0x0004D9DC
		public static TableSchema.TableColumn IdBacsiChidinhColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[8];
			}
		}

		// Token: 0x170007F1 RID: 2033
		// (get) Token: 0x060014FC RID: 5372 RVA: 0x0004F800 File Offset: 0x0004DA00
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[9];
			}
		}

		// Token: 0x170007F2 RID: 2034
		// (get) Token: 0x060014FD RID: 5373 RVA: 0x0004F824 File Offset: 0x0004DA24
		public static TableSchema.TableColumn TthaiTonghopColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[10];
			}
		}

		// Token: 0x170007F3 RID: 2035
		// (get) Token: 0x060014FE RID: 5374 RVA: 0x0004F848 File Offset: 0x0004DA48
		public static TableSchema.TableColumn TrangthaiThanhtoanColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[11];
			}
		}

		// Token: 0x170007F4 RID: 2036
		// (get) Token: 0x060014FF RID: 5375 RVA: 0x0004F86C File Offset: 0x0004DA6C
		public static TableSchema.TableColumn NgayThanhtoanColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[12];
			}
		}

		// Token: 0x170007F5 RID: 2037
		// (get) Token: 0x06001500 RID: 5376 RVA: 0x0004F890 File Offset: 0x0004DA90
		public static TableSchema.TableColumn IdGoiColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[13];
			}
		}

		// Token: 0x170007F6 RID: 2038
		// (get) Token: 0x06001501 RID: 5377 RVA: 0x0004F8B4 File Offset: 0x0004DAB4
		public static TableSchema.TableColumn TrongGoiColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[14];
			}
		}

		// Token: 0x170007F7 RID: 2039
		// (get) Token: 0x06001502 RID: 5378 RVA: 0x0004F8D8 File Offset: 0x0004DAD8
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[15];
			}
		}

		// Token: 0x170007F8 RID: 2040
		// (get) Token: 0x06001503 RID: 5379 RVA: 0x0004F8FC File Offset: 0x0004DAFC
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[16];
			}
		}

		// Token: 0x170007F9 RID: 2041
		// (get) Token: 0x06001504 RID: 5380 RVA: 0x0004F920 File Offset: 0x0004DB20
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[17];
			}
		}

		// Token: 0x170007FA RID: 2042
		// (get) Token: 0x06001505 RID: 5381 RVA: 0x0004F944 File Offset: 0x0004DB44
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[18];
			}
		}

		// Token: 0x170007FB RID: 2043
		// (get) Token: 0x06001506 RID: 5382 RVA: 0x0004F968 File Offset: 0x0004DB68
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[19];
			}
		}

		// Token: 0x170007FC RID: 2044
		// (get) Token: 0x06001507 RID: 5383 RVA: 0x0004F98C File Offset: 0x0004DB8C
		public static TableSchema.TableColumn TenDonthuocColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[20];
			}
		}

		// Token: 0x170007FD RID: 2045
		// (get) Token: 0x06001508 RID: 5384 RVA: 0x0004F9B0 File Offset: 0x0004DBB0
		public static TableSchema.TableColumn MaDoituongKcbColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[21];
			}
		}

		// Token: 0x170007FE RID: 2046
		// (get) Token: 0x06001509 RID: 5385 RVA: 0x0004F9D4 File Offset: 0x0004DBD4
		public static TableSchema.TableColumn NoitruColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[22];
			}
		}

		// Token: 0x170007FF RID: 2047
		// (get) Token: 0x0600150A RID: 5386 RVA: 0x0004F9F8 File Offset: 0x0004DBF8
		public static TableSchema.TableColumn KieuDonthuocColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[23];
			}
		}

		// Token: 0x17000800 RID: 2048
		// (get) Token: 0x0600150B RID: 5387 RVA: 0x0004FA1C File Offset: 0x0004DC1C
		public static TableSchema.TableColumn IdPhongkhamColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[24];
			}
		}

		// Token: 0x17000801 RID: 2049
		// (get) Token: 0x0600150C RID: 5388 RVA: 0x0004FA40 File Offset: 0x0004DC40
		public static TableSchema.TableColumn IdBuongGiuongColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[25];
			}
		}

		// Token: 0x17000802 RID: 2050
		// (get) Token: 0x0600150D RID: 5389 RVA: 0x0004FA64 File Offset: 0x0004DC64
		public static TableSchema.TableColumn IdBuongNoitruColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[26];
			}
		}

		// Token: 0x17000803 RID: 2051
		// (get) Token: 0x0600150E RID: 5390 RVA: 0x0004FA88 File Offset: 0x0004DC88
		public static TableSchema.TableColumn IdGiuongNoitruColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[27];
			}
		}

		// Token: 0x17000804 RID: 2052
		// (get) Token: 0x0600150F RID: 5391 RVA: 0x0004FAAC File Offset: 0x0004DCAC
		public static TableSchema.TableColumn LoidanBacsiColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[28];
			}
		}

		// Token: 0x17000805 RID: 2053
		// (get) Token: 0x06001510 RID: 5392 RVA: 0x0004FAD0 File Offset: 0x0004DCD0
		public static TableSchema.TableColumn NgayTaikhamColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[29];
			}
		}

		// Token: 0x17000806 RID: 2054
		// (get) Token: 0x06001511 RID: 5393 RVA: 0x0004FAF4 File Offset: 0x0004DCF4
		public static TableSchema.TableColumn TaiKhamColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[30];
			}
		}

		// Token: 0x17000807 RID: 2055
		// (get) Token: 0x06001512 RID: 5394 RVA: 0x0004FB18 File Offset: 0x0004DD18
		public static TableSchema.TableColumn MaKhoaThuchienColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[31];
			}
		}

		// Token: 0x17000808 RID: 2056
		// (get) Token: 0x06001513 RID: 5395 RVA: 0x0004FB3C File Offset: 0x0004DD3C
		public static TableSchema.TableColumn NgayCapphatColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[32];
			}
		}

		// Token: 0x17000809 RID: 2057
		// (get) Token: 0x06001514 RID: 5396 RVA: 0x0004FB60 File Offset: 0x0004DD60
		public static TableSchema.TableColumn KieuThuocvattuColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[33];
			}
		}

		// Token: 0x1700080A RID: 2058
		// (get) Token: 0x06001515 RID: 5397 RVA: 0x0004FB84 File Offset: 0x0004DD84
		public static TableSchema.TableColumn NgayChotColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[34];
			}
		}

		// Token: 0x1700080B RID: 2059
		// (get) Token: 0x06001516 RID: 5398 RVA: 0x0004FBA8 File Offset: 0x0004DDA8
		public static TableSchema.TableColumn IdChotColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[35];
			}
		}

		// Token: 0x1700080C RID: 2060
		// (get) Token: 0x06001517 RID: 5399 RVA: 0x0004FBCC File Offset: 0x0004DDCC
		public static TableSchema.TableColumn NgayHuychotColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[36];
			}
		}

		// Token: 0x1700080D RID: 2061
		// (get) Token: 0x06001518 RID: 5400 RVA: 0x0004FBF0 File Offset: 0x0004DDF0
		public static TableSchema.TableColumn NguoiHuychotColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[37];
			}
		}

		// Token: 0x1700080E RID: 2062
		// (get) Token: 0x06001519 RID: 5401 RVA: 0x0004FC14 File Offset: 0x0004DE14
		public static TableSchema.TableColumn LydoHuychotColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[38];
			}
		}

		// Token: 0x1700080F RID: 2063
		// (get) Token: 0x0600151A RID: 5402 RVA: 0x0004FC38 File Offset: 0x0004DE38
		public static TableSchema.TableColumn NgayHuyxacnhanColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[39];
			}
		}

		// Token: 0x17000810 RID: 2064
		// (get) Token: 0x0600151B RID: 5403 RVA: 0x0004FC5C File Offset: 0x0004DE5C
		public static TableSchema.TableColumn NguoiHuyxacnhanColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[40];
			}
		}

		// Token: 0x17000811 RID: 2065
		// (get) Token: 0x0600151C RID: 5404 RVA: 0x0004FC80 File Offset: 0x0004DE80
		public static TableSchema.TableColumn LydoHuyxacnhanColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[41];
			}
		}

		// Token: 0x17000812 RID: 2066
		// (get) Token: 0x0600151D RID: 5405 RVA: 0x0004FCA4 File Offset: 0x0004DEA4
		public static TableSchema.TableColumn NgayXacnhanColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[42];
			}
		}

		// Token: 0x17000813 RID: 2067
		// (get) Token: 0x0600151E RID: 5406 RVA: 0x0004FCC8 File Offset: 0x0004DEC8
		public static TableSchema.TableColumn NguoiXacnhanColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[43];
			}
		}

		// Token: 0x17000814 RID: 2068
		// (get) Token: 0x0600151F RID: 5407 RVA: 0x0004FCEC File Offset: 0x0004DEEC
		public static TableSchema.TableColumn IdLichsuDoituongKcbColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[44];
			}
		}

		// Token: 0x17000815 RID: 2069
		// (get) Token: 0x06001520 RID: 5408 RVA: 0x0004FD10 File Offset: 0x0004DF10
		public static TableSchema.TableColumn MatheBhytColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[45];
			}
		}

		// Token: 0x17000816 RID: 2070
		// (get) Token: 0x06001521 RID: 5409 RVA: 0x0004FD34 File Offset: 0x0004DF34
		public static TableSchema.TableColumn IpMaytaoColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[46];
			}
		}

		// Token: 0x17000817 RID: 2071
		// (get) Token: 0x06001522 RID: 5410 RVA: 0x0004FD58 File Offset: 0x0004DF58
		public static TableSchema.TableColumn IpMaysuaColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[47];
			}
		}

		// Token: 0x17000818 RID: 2072
		// (get) Token: 0x06001523 RID: 5411 RVA: 0x0004FD7C File Offset: 0x0004DF7C
		public static TableSchema.TableColumn TenMaytaoColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[48];
			}
		}

		// Token: 0x17000819 RID: 2073
		// (get) Token: 0x06001524 RID: 5412 RVA: 0x0004FDA0 File Offset: 0x0004DFA0
		public static TableSchema.TableColumn TenMaysuaColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[49];
			}
		}

		// Token: 0x1700081A RID: 2074
		// (get) Token: 0x06001525 RID: 5413 RVA: 0x0004FDC4 File Offset: 0x0004DFC4
		public static TableSchema.TableColumn LastActionNameColumn
		{
			get
			{
				return KcbDonthuoc.Schema.Columns[50];
			}
		}

		// Token: 0x06001526 RID: 5414 RVA: 0x0004FDE8 File Offset: 0x0004DFE8
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06001527 RID: 5415 RVA: 0x0004FE00 File Offset: 0x0004E000
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06001528 RID: 5416 RVA: 0x0004FE18 File Offset: 0x0004E018
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06001529 RID: 5417 RVA: 0x0004FE20 File Offset: 0x0004E020
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600152A RID: 5418 RVA: 0x0004FE29 File Offset: 0x0004E029
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600152B RID: 5419 RVA: 0x0004FE32 File Offset: 0x0004E032
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600152C RID: 5420 RVA: 0x0004FE3C File Offset: 0x0004E03C
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x0600152D RID: 5421 RVA: 0x0004FE54 File Offset: 0x0004E054
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x0600152E RID: 5422 RVA: 0x0004FE6C File Offset: 0x0004E06C
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x0600152F RID: 5423 RVA: 0x0004FE84 File Offset: 0x0004E084
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06001530 RID: 5424 RVA: 0x0004FE9C File Offset: 0x0004E09C
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06001531 RID: 5425 RVA: 0x0004FEB4 File Offset: 0x0004E0B4
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06001532 RID: 5426 RVA: 0x0004FECB File Offset: 0x0004E0CB
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06001533 RID: 5427 RVA: 0x0004FED3 File Offset: 0x0004E0D3
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06001534 RID: 5428 RVA: 0x0004FEDB File Offset: 0x0004E0DB
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06001535 RID: 5429 RVA: 0x0004FEE4 File Offset: 0x0004E0E4
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06001536 RID: 5430 RVA: 0x0004FEFC File Offset: 0x0004E0FC
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06001537 RID: 5431 RVA: 0x0004FF14 File Offset: 0x0004E114
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06001538 RID: 5432 RVA: 0x0004FF2C File Offset: 0x0004E12C
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06001539 RID: 5433 RVA: 0x0004FF43 File Offset: 0x0004E143
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x0600153A RID: 5434 RVA: 0x0004FF50 File Offset: 0x0004E150
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x0600153B RID: 5435 RVA: 0x0004FF68 File Offset: 0x0004E168
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x0600153C RID: 5436 RVA: 0x0004FF80 File Offset: 0x0004E180
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x0600153D RID: 5437 RVA: 0x0004FF98 File Offset: 0x0004E198
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x0600153E RID: 5438 RVA: 0x0004FFB0 File Offset: 0x0004E1B0
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x0600153F RID: 5439 RVA: 0x0004FFC8 File Offset: 0x0004E1C8
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06001540 RID: 5440 RVA: 0x0004FFD4 File Offset: 0x0004E1D4
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06001541 RID: 5441 RVA: 0x0004FFEB File Offset: 0x0004E1EB
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06001542 RID: 5442 RVA: 0x0004FFF4 File Offset: 0x0004E1F4
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06001543 RID: 5443 RVA: 0x00050000 File Offset: 0x0004E200
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06001544 RID: 5444 RVA: 0x00050017 File Offset: 0x0004E217
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06001545 RID: 5445 RVA: 0x0005001F File Offset: 0x0004E21F
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06001546 RID: 5446 RVA: 0x00050027 File Offset: 0x0004E227
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06001547 RID: 5447 RVA: 0x00050030 File Offset: 0x0004E230
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06001548 RID: 5448 RVA: 0x00050047 File Offset: 0x0004E247
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06001549 RID: 5449 RVA: 0x00050050 File Offset: 0x0004E250
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x0600154A RID: 5450 RVA: 0x00050067 File Offset: 0x0004E267
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x0600154B RID: 5451 RVA: 0x00050070 File Offset: 0x0004E270
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x0600154C RID: 5452 RVA: 0x00050088 File Offset: 0x0004E288
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x0600154D RID: 5453 RVA: 0x000500A0 File Offset: 0x0004E2A0
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020000A8 RID: 168
		public struct Columns
		{
			// Token: 0x04000462 RID: 1122
			public static string IdDonthuoc = "id_donthuoc";

			// Token: 0x04000463 RID: 1123
			public static string IdPhieudieutri = "id_phieudieutri";

			// Token: 0x04000464 RID: 1124
			public static string IdKhoadieutri = "id_khoadieutri";

			// Token: 0x04000465 RID: 1125
			public static string IdDonthuocthaythe = "id_donthuocthaythe";

			// Token: 0x04000466 RID: 1126
			public static string IdKham = "id_kham";

			// Token: 0x04000467 RID: 1127
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x04000468 RID: 1128
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x04000469 RID: 1129
			public static string NgayKedon = "ngay_kedon";

			// Token: 0x0400046A RID: 1130
			public static string IdBacsiChidinh = "id_bacsi_chidinh";

			// Token: 0x0400046B RID: 1131
			public static string TrangThai = "trang_thai";

			// Token: 0x0400046C RID: 1132
			public static string TthaiTonghop = "tthai_tonghop";

			// Token: 0x0400046D RID: 1133
			public static string TrangthaiThanhtoan = "trangthai_thanhtoan";

			// Token: 0x0400046E RID: 1134
			public static string NgayThanhtoan = "ngay_thanhtoan";

			// Token: 0x0400046F RID: 1135
			public static string IdGoi = "id_goi";

			// Token: 0x04000470 RID: 1136
			public static string TrongGoi = "trong_goi";

			// Token: 0x04000471 RID: 1137
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000472 RID: 1138
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000473 RID: 1139
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000474 RID: 1140
			public static string NgaySua = "ngay_sua";

			// Token: 0x04000475 RID: 1141
			public static string MotaThem = "mota_them";

			// Token: 0x04000476 RID: 1142
			public static string TenDonthuoc = "ten_donthuoc";

			// Token: 0x04000477 RID: 1143
			public static string MaDoituongKcb = "ma_doituong_kcb";

			// Token: 0x04000478 RID: 1144
			public static string Noitru = "noitru";

			// Token: 0x04000479 RID: 1145
			public static string KieuDonthuoc = "kieu_donthuoc";

			// Token: 0x0400047A RID: 1146
			public static string IdPhongkham = "id_phongkham";

			// Token: 0x0400047B RID: 1147
			public static string IdBuongGiuong = "id_buong_giuong";

			// Token: 0x0400047C RID: 1148
			public static string IdBuongNoitru = "id_buong_noitru";

			// Token: 0x0400047D RID: 1149
			public static string IdGiuongNoitru = "id_giuong_noitru";

			// Token: 0x0400047E RID: 1150
			public static string LoidanBacsi = "loidan_bacsi";

			// Token: 0x0400047F RID: 1151
			public static string NgayTaikham = "ngay_taikham";

			// Token: 0x04000480 RID: 1152
			public static string TaiKham = "tai_kham";

			// Token: 0x04000481 RID: 1153
			public static string MaKhoaThuchien = "ma_khoa_thuchien";

			// Token: 0x04000482 RID: 1154
			public static string NgayCapphat = "ngay_capphat";

			// Token: 0x04000483 RID: 1155
			public static string KieuThuocvattu = "kieu_thuocvattu";

			// Token: 0x04000484 RID: 1156
			public static string NgayChot = "ngay_chot";

			// Token: 0x04000485 RID: 1157
			public static string IdChot = "id_chot";

			// Token: 0x04000486 RID: 1158
			public static string NgayHuychot = "ngay_huychot";

			// Token: 0x04000487 RID: 1159
			public static string NguoiHuychot = "nguoi_huychot";

			// Token: 0x04000488 RID: 1160
			public static string LydoHuychot = "lydo_huychot";

			// Token: 0x04000489 RID: 1161
			public static string NgayHuyxacnhan = "ngay_huyxacnhan";

			// Token: 0x0400048A RID: 1162
			public static string NguoiHuyxacnhan = "nguoi_huyxacnhan";

			// Token: 0x0400048B RID: 1163
			public static string LydoHuyxacnhan = "lydo_huyxacnhan";

			// Token: 0x0400048C RID: 1164
			public static string NgayXacnhan = "ngay_xacnhan";

			// Token: 0x0400048D RID: 1165
			public static string NguoiXacnhan = "nguoi_xacnhan";

			// Token: 0x0400048E RID: 1166
			public static string IdLichsuDoituongKcb = "id_lichsu_doituong_Kcb";

			// Token: 0x0400048F RID: 1167
			public static string MatheBhyt = "mathe_bhyt";

			// Token: 0x04000490 RID: 1168
			public static string IpMaytao = "ip_maytao";

			// Token: 0x04000491 RID: 1169
			public static string IpMaysua = "ip_maysua";

			// Token: 0x04000492 RID: 1170
			public static string TenMaytao = "ten_maytao";

			// Token: 0x04000493 RID: 1171
			public static string TenMaysua = "ten_maysua";

			// Token: 0x04000494 RID: 1172
			public static string LastActionName = "LastActionName";
		}
	}
}
