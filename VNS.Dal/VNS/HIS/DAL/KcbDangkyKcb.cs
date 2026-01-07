using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000097 RID: 151
	[Serializable]
	public class KcbDangkyKcb : ActiveRecord<KcbDangkyKcb>, IActiveRecord, IRecordBase
	{
		// Token: 0x060011F0 RID: 4592 RVA: 0x000428C0 File Offset: 0x00040AC0
		public KcbDangkyKcb()
		{
			KcbDangkyKcb.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060011F1 RID: 4593 RVA: 0x000428DF File Offset: 0x00040ADF
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060011F2 RID: 4594 RVA: 0x000428EC File Offset: 0x00040AEC
		public KcbDangkyKcb(bool useDatabaseDefaults)
		{
			KcbDangkyKcb.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060011F3 RID: 4595 RVA: 0x0004291E File Offset: 0x00040B1E
		public KcbDangkyKcb(object keyID)
		{
			KcbDangkyKcb.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060011F4 RID: 4596 RVA: 0x0004293E File Offset: 0x00040B3E
		public KcbDangkyKcb(string columnName, object columnValue)
		{
			KcbDangkyKcb.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060011F5 RID: 4597 RVA: 0x0004295F File Offset: 0x00040B5F
		protected static void SetSQLProps()
		{
			KcbDangkyKcb.GetTableSchema();
		}

		// Token: 0x060011F6 RID: 4598 RVA: 0x00042968 File Offset: 0x00040B68
		public static Query CreateQuery()
		{
			return new Query(KcbDangkyKcb.Schema);
		}

		// Token: 0x1700069E RID: 1694
		// (get) Token: 0x060011F7 RID: 4599 RVA: 0x00042984 File Offset: 0x00040B84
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

		// Token: 0x060011F8 RID: 4600 RVA: 0x000429B0 File Offset: 0x00040BB0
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
				RecordBase<KcbDangkyKcb>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("kcb_dangky_kcb", table);
			}
		}

		// Token: 0x1700069F RID: 1695
		// (get) Token: 0x060011F9 RID: 4601 RVA: 0x00044644 File Offset: 0x00042844
		// (set) Token: 0x060011FA RID: 4602 RVA: 0x00044661 File Offset: 0x00042861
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

		// Token: 0x170006A0 RID: 1696
		// (get) Token: 0x060011FB RID: 4603 RVA: 0x00044678 File Offset: 0x00042878
		// (set) Token: 0x060011FC RID: 4604 RVA: 0x00044695 File Offset: 0x00042895
		[Bindable(true)]
		[XmlAttribute("IdBenhnhan")]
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

		// Token: 0x170006A1 RID: 1697
		// (get) Token: 0x060011FD RID: 4605 RVA: 0x000446AC File Offset: 0x000428AC
		// (set) Token: 0x060011FE RID: 4606 RVA: 0x000446C9 File Offset: 0x000428C9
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

		// Token: 0x170006A2 RID: 1698
		// (get) Token: 0x060011FF RID: 4607 RVA: 0x000446DC File Offset: 0x000428DC
		// (set) Token: 0x06001200 RID: 4608 RVA: 0x000446F9 File Offset: 0x000428F9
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

		// Token: 0x170006A3 RID: 1699
		// (get) Token: 0x06001201 RID: 4609 RVA: 0x0004470C File Offset: 0x0004290C
		// (set) Token: 0x06001202 RID: 4610 RVA: 0x00044729 File Offset: 0x00042929
		[XmlAttribute("DonGia")]
		[Bindable(true)]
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

		// Token: 0x170006A4 RID: 1700
		// (get) Token: 0x06001203 RID: 4611 RVA: 0x00044740 File Offset: 0x00042940
		// (set) Token: 0x06001204 RID: 4612 RVA: 0x0004475D File Offset: 0x0004295D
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

		// Token: 0x170006A5 RID: 1701
		// (get) Token: 0x06001205 RID: 4613 RVA: 0x00044774 File Offset: 0x00042974
		// (set) Token: 0x06001206 RID: 4614 RVA: 0x00044791 File Offset: 0x00042991
		[XmlAttribute("PtramBhyt")]
		[Bindable(true)]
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

		// Token: 0x170006A6 RID: 1702
		// (get) Token: 0x06001207 RID: 4615 RVA: 0x000447A8 File Offset: 0x000429A8
		// (set) Token: 0x06001208 RID: 4616 RVA: 0x000447C5 File Offset: 0x000429C5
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

		// Token: 0x170006A7 RID: 1703
		// (get) Token: 0x06001209 RID: 4617 RVA: 0x000447DC File Offset: 0x000429DC
		// (set) Token: 0x0600120A RID: 4618 RVA: 0x000447F9 File Offset: 0x000429F9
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

		// Token: 0x170006A8 RID: 1704
		// (get) Token: 0x0600120B RID: 4619 RVA: 0x00044810 File Offset: 0x00042A10
		// (set) Token: 0x0600120C RID: 4620 RVA: 0x0004482D File Offset: 0x00042A2D
		[Bindable(true)]
		[XmlAttribute("NgayDangky")]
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

		// Token: 0x170006A9 RID: 1705
		// (get) Token: 0x0600120D RID: 4621 RVA: 0x00044844 File Offset: 0x00042A44
		// (set) Token: 0x0600120E RID: 4622 RVA: 0x00044861 File Offset: 0x00042A61
		[XmlAttribute("NgayTiepdon")]
		[Bindable(true)]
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

		// Token: 0x170006AA RID: 1706
		// (get) Token: 0x0600120F RID: 4623 RVA: 0x00044878 File Offset: 0x00042A78
		// (set) Token: 0x06001210 RID: 4624 RVA: 0x00044895 File Offset: 0x00042A95
		[Bindable(true)]
		[XmlAttribute("PhuThu")]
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

		// Token: 0x170006AB RID: 1707
		// (get) Token: 0x06001211 RID: 4625 RVA: 0x000448AC File Offset: 0x00042AAC
		// (set) Token: 0x06001212 RID: 4626 RVA: 0x000448C9 File Offset: 0x00042AC9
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

		// Token: 0x170006AC RID: 1708
		// (get) Token: 0x06001213 RID: 4627 RVA: 0x000448E0 File Offset: 0x00042AE0
		// (set) Token: 0x06001214 RID: 4628 RVA: 0x000448FD File Offset: 0x00042AFD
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

		// Token: 0x170006AD RID: 1709
		// (get) Token: 0x06001215 RID: 4629 RVA: 0x00044914 File Offset: 0x00042B14
		// (set) Token: 0x06001216 RID: 4630 RVA: 0x00044931 File Offset: 0x00042B31
		[Bindable(true)]
		[XmlAttribute("TrangthaiThanhtoan")]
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

		// Token: 0x170006AE RID: 1710
		// (get) Token: 0x06001217 RID: 4631 RVA: 0x00044948 File Offset: 0x00042B48
		// (set) Token: 0x06001218 RID: 4632 RVA: 0x00044965 File Offset: 0x00042B65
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

		// Token: 0x170006AF RID: 1711
		// (get) Token: 0x06001219 RID: 4633 RVA: 0x0004497C File Offset: 0x00042B7C
		// (set) Token: 0x0600121A RID: 4634 RVA: 0x00044999 File Offset: 0x00042B99
		[Bindable(true)]
		[XmlAttribute("NgayThanhtoan")]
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

		// Token: 0x170006B0 RID: 1712
		// (get) Token: 0x0600121B RID: 4635 RVA: 0x000449B0 File Offset: 0x00042BB0
		// (set) Token: 0x0600121C RID: 4636 RVA: 0x000449CD File Offset: 0x00042BCD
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

		// Token: 0x170006B1 RID: 1713
		// (get) Token: 0x0600121D RID: 4637 RVA: 0x000449E0 File Offset: 0x00042BE0
		// (set) Token: 0x0600121E RID: 4638 RVA: 0x000449FD File Offset: 0x00042BFD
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

		// Token: 0x170006B2 RID: 1714
		// (get) Token: 0x0600121F RID: 4639 RVA: 0x00044A14 File Offset: 0x00042C14
		// (set) Token: 0x06001220 RID: 4640 RVA: 0x00044A31 File Offset: 0x00042C31
		[Bindable(true)]
		[XmlAttribute("TrangThai")]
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

		// Token: 0x170006B3 RID: 1715
		// (get) Token: 0x06001221 RID: 4641 RVA: 0x00044A48 File Offset: 0x00042C48
		// (set) Token: 0x06001222 RID: 4642 RVA: 0x00044A65 File Offset: 0x00042C65
		[XmlAttribute("TrangthaiHuy")]
		[Bindable(true)]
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

		// Token: 0x170006B4 RID: 1716
		// (get) Token: 0x06001223 RID: 4643 RVA: 0x00044A7C File Offset: 0x00042C7C
		// (set) Token: 0x06001224 RID: 4644 RVA: 0x00044A99 File Offset: 0x00042C99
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

		// Token: 0x170006B5 RID: 1717
		// (get) Token: 0x06001225 RID: 4645 RVA: 0x00044AB0 File Offset: 0x00042CB0
		// (set) Token: 0x06001226 RID: 4646 RVA: 0x00044ACD File Offset: 0x00042CCD
		[Bindable(true)]
		[XmlAttribute("IdDichvuKcb")]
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

		// Token: 0x170006B6 RID: 1718
		// (get) Token: 0x06001227 RID: 4647 RVA: 0x00044AE4 File Offset: 0x00042CE4
		// (set) Token: 0x06001228 RID: 4648 RVA: 0x00044B01 File Offset: 0x00042D01
		[XmlAttribute("TenDichvuKcb")]
		[Bindable(true)]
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

		// Token: 0x170006B7 RID: 1719
		// (get) Token: 0x06001229 RID: 4649 RVA: 0x00044B14 File Offset: 0x00042D14
		// (set) Token: 0x0600122A RID: 4650 RVA: 0x00044B31 File Offset: 0x00042D31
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

		// Token: 0x170006B8 RID: 1720
		// (get) Token: 0x0600122B RID: 4651 RVA: 0x00044B48 File Offset: 0x00042D48
		// (set) Token: 0x0600122C RID: 4652 RVA: 0x00044B65 File Offset: 0x00042D65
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

		// Token: 0x170006B9 RID: 1721
		// (get) Token: 0x0600122D RID: 4653 RVA: 0x00044B78 File Offset: 0x00042D78
		// (set) Token: 0x0600122E RID: 4654 RVA: 0x00044B95 File Offset: 0x00042D95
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

		// Token: 0x170006BA RID: 1722
		// (get) Token: 0x0600122F RID: 4655 RVA: 0x00044BAC File Offset: 0x00042DAC
		// (set) Token: 0x06001230 RID: 4656 RVA: 0x00044BC9 File Offset: 0x00042DC9
		[Bindable(true)]
		[XmlAttribute("KhamNgoaigio")]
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

		// Token: 0x170006BB RID: 1723
		// (get) Token: 0x06001231 RID: 4657 RVA: 0x00044BE0 File Offset: 0x00042DE0
		// (set) Token: 0x06001232 RID: 4658 RVA: 0x00044BFD File Offset: 0x00042DFD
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

		// Token: 0x170006BC RID: 1724
		// (get) Token: 0x06001233 RID: 4659 RVA: 0x00044C10 File Offset: 0x00042E10
		// (set) Token: 0x06001234 RID: 4660 RVA: 0x00044C2D File Offset: 0x00042E2D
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

		// Token: 0x170006BD RID: 1725
		// (get) Token: 0x06001235 RID: 4661 RVA: 0x00044C44 File Offset: 0x00042E44
		// (set) Token: 0x06001236 RID: 4662 RVA: 0x00044C61 File Offset: 0x00042E61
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

		// Token: 0x170006BE RID: 1726
		// (get) Token: 0x06001237 RID: 4663 RVA: 0x00044C78 File Offset: 0x00042E78
		// (set) Token: 0x06001238 RID: 4664 RVA: 0x00044C95 File Offset: 0x00042E95
		[Bindable(true)]
		[XmlAttribute("MaDoituongkcb")]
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

		// Token: 0x170006BF RID: 1727
		// (get) Token: 0x06001239 RID: 4665 RVA: 0x00044CA8 File Offset: 0x00042EA8
		// (set) Token: 0x0600123A RID: 4666 RVA: 0x00044CC5 File Offset: 0x00042EC5
		[XmlAttribute("IdDoituongkcb")]
		[Bindable(true)]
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

		// Token: 0x170006C0 RID: 1728
		// (get) Token: 0x0600123B RID: 4667 RVA: 0x00044CDC File Offset: 0x00042EDC
		// (set) Token: 0x0600123C RID: 4668 RVA: 0x00044CF9 File Offset: 0x00042EF9
		[XmlAttribute("IdLoaidoituongkcb")]
		[Bindable(true)]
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

		// Token: 0x170006C1 RID: 1729
		// (get) Token: 0x0600123D RID: 4669 RVA: 0x00044D10 File Offset: 0x00042F10
		// (set) Token: 0x0600123E RID: 4670 RVA: 0x00044D2D File Offset: 0x00042F2D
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

		// Token: 0x170006C2 RID: 1730
		// (get) Token: 0x0600123F RID: 4671 RVA: 0x00044D44 File Offset: 0x00042F44
		// (set) Token: 0x06001240 RID: 4672 RVA: 0x00044D61 File Offset: 0x00042F61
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

		// Token: 0x170006C3 RID: 1731
		// (get) Token: 0x06001241 RID: 4673 RVA: 0x00044D74 File Offset: 0x00042F74
		// (set) Token: 0x06001242 RID: 4674 RVA: 0x00044D91 File Offset: 0x00042F91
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

		// Token: 0x170006C4 RID: 1732
		// (get) Token: 0x06001243 RID: 4675 RVA: 0x00044DA4 File Offset: 0x00042FA4
		// (set) Token: 0x06001244 RID: 4676 RVA: 0x00044DC1 File Offset: 0x00042FC1
		[Bindable(true)]
		[XmlAttribute("NgayChuyen")]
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

		// Token: 0x170006C5 RID: 1733
		// (get) Token: 0x06001245 RID: 4677 RVA: 0x00044DD8 File Offset: 0x00042FD8
		// (set) Token: 0x06001246 RID: 4678 RVA: 0x00044DF5 File Offset: 0x00042FF5
		[Bindable(true)]
		[XmlAttribute("LydoChuyen")]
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

		// Token: 0x170006C6 RID: 1734
		// (get) Token: 0x06001247 RID: 4679 RVA: 0x00044E08 File Offset: 0x00043008
		// (set) Token: 0x06001248 RID: 4680 RVA: 0x00044E25 File Offset: 0x00043025
		[Bindable(true)]
		[XmlAttribute("TrangthaiChuyen")]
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

		// Token: 0x170006C7 RID: 1735
		// (get) Token: 0x06001249 RID: 4681 RVA: 0x00044E3C File Offset: 0x0004303C
		// (set) Token: 0x0600124A RID: 4682 RVA: 0x00044E59 File Offset: 0x00043059
		[Bindable(true)]
		[XmlAttribute("IdKieukham")]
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

		// Token: 0x170006C8 RID: 1736
		// (get) Token: 0x0600124B RID: 4683 RVA: 0x00044E70 File Offset: 0x00043070
		// (set) Token: 0x0600124C RID: 4684 RVA: 0x00044E8D File Offset: 0x0004308D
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

		// Token: 0x170006C9 RID: 1737
		// (get) Token: 0x0600124D RID: 4685 RVA: 0x00044EA4 File Offset: 0x000430A4
		// (set) Token: 0x0600124E RID: 4686 RVA: 0x00044EC1 File Offset: 0x000430C1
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

		// Token: 0x170006CA RID: 1738
		// (get) Token: 0x0600124F RID: 4687 RVA: 0x00044ED8 File Offset: 0x000430D8
		// (set) Token: 0x06001250 RID: 4688 RVA: 0x00044EF5 File Offset: 0x000430F5
		[Bindable(true)]
		[XmlAttribute("KieuChietkhau")]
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

		// Token: 0x170006CB RID: 1739
		// (get) Token: 0x06001251 RID: 4689 RVA: 0x00044F08 File Offset: 0x00043108
		// (set) Token: 0x06001252 RID: 4690 RVA: 0x00044F25 File Offset: 0x00043125
		[Bindable(true)]
		[XmlAttribute("IdGoi")]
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

		// Token: 0x170006CC RID: 1740
		// (get) Token: 0x06001253 RID: 4691 RVA: 0x00044F3C File Offset: 0x0004313C
		// (set) Token: 0x06001254 RID: 4692 RVA: 0x00044F59 File Offset: 0x00043159
		[XmlAttribute("TrongGoi")]
		[Bindable(true)]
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

		// Token: 0x170006CD RID: 1741
		// (get) Token: 0x06001255 RID: 4693 RVA: 0x00044F70 File Offset: 0x00043170
		// (set) Token: 0x06001256 RID: 4694 RVA: 0x00044F8D File Offset: 0x0004318D
		[Bindable(true)]
		[XmlAttribute("NguonThanhtoan")]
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

		// Token: 0x170006CE RID: 1742
		// (get) Token: 0x06001257 RID: 4695 RVA: 0x00044FA4 File Offset: 0x000431A4
		// (set) Token: 0x06001258 RID: 4696 RVA: 0x00044FC1 File Offset: 0x000431C1
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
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

		// Token: 0x170006CF RID: 1743
		// (get) Token: 0x06001259 RID: 4697 RVA: 0x00044FD4 File Offset: 0x000431D4
		// (set) Token: 0x0600125A RID: 4698 RVA: 0x00044FF1 File Offset: 0x000431F1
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

		// Token: 0x170006D0 RID: 1744
		// (get) Token: 0x0600125B RID: 4699 RVA: 0x00045008 File Offset: 0x00043208
		// (set) Token: 0x0600125C RID: 4700 RVA: 0x00045025 File Offset: 0x00043225
		[XmlAttribute("NguoiSua")]
		[Bindable(true)]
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

		// Token: 0x170006D1 RID: 1745
		// (get) Token: 0x0600125D RID: 4701 RVA: 0x00045038 File Offset: 0x00043238
		// (set) Token: 0x0600125E RID: 4702 RVA: 0x00045055 File Offset: 0x00043255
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

		// Token: 0x170006D2 RID: 1746
		// (get) Token: 0x0600125F RID: 4703 RVA: 0x0004506C File Offset: 0x0004326C
		// (set) Token: 0x06001260 RID: 4704 RVA: 0x00045089 File Offset: 0x00043289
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

		// Token: 0x170006D3 RID: 1747
		// (get) Token: 0x06001261 RID: 4705 RVA: 0x0004509C File Offset: 0x0004329C
		// (set) Token: 0x06001262 RID: 4706 RVA: 0x000450B9 File Offset: 0x000432B9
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

		// Token: 0x170006D4 RID: 1748
		// (get) Token: 0x06001263 RID: 4707 RVA: 0x000450CC File Offset: 0x000432CC
		// (set) Token: 0x06001264 RID: 4708 RVA: 0x000450E9 File Offset: 0x000432E9
		[Bindable(true)]
		[XmlAttribute("IpMaysua")]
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

		// Token: 0x170006D5 RID: 1749
		// (get) Token: 0x06001265 RID: 4709 RVA: 0x000450FC File Offset: 0x000432FC
		// (set) Token: 0x06001266 RID: 4710 RVA: 0x00045119 File Offset: 0x00043319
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

		// Token: 0x170006D6 RID: 1750
		// (get) Token: 0x06001267 RID: 4711 RVA: 0x0004512C File Offset: 0x0004332C
		// (set) Token: 0x06001268 RID: 4712 RVA: 0x00045149 File Offset: 0x00043349
		[Bindable(true)]
		[XmlAttribute("TenMaysua")]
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

		// Token: 0x170006D7 RID: 1751
		// (get) Token: 0x06001269 RID: 4713 RVA: 0x0004515C File Offset: 0x0004335C
		// (set) Token: 0x0600126A RID: 4714 RVA: 0x00045179 File Offset: 0x00043379
		[XmlAttribute("DachidinhCls")]
		[Bindable(true)]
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

		// Token: 0x170006D8 RID: 1752
		// (get) Token: 0x0600126B RID: 4715 RVA: 0x00045190 File Offset: 0x00043390
		// (set) Token: 0x0600126C RID: 4716 RVA: 0x000451AD File Offset: 0x000433AD
		[XmlAttribute("DakeDonthuoc")]
		[Bindable(true)]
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

		// Token: 0x0600126D RID: 4717 RVA: 0x000451C4 File Offset: 0x000433C4
		public static void Insert(long varIdBenhnhan, string varMaLuotkham, string varMadoituongGia, decimal varDonGia, decimal? varPtramBhytGoc, decimal? varPtramBhyt, decimal? varBhytChitra, decimal? varBnhanChitra, DateTime? varNgayDangky, DateTime? varNgayTiepdon, decimal? varPhuThu, short? varIdPhongkham, short? varIdBacsikham, byte varTrangthaiThanhtoan, long? varIdThanhtoan, DateTime? varNgayThanhtoan, string varNguoiThanhtoan, byte? varTrangthaiIn, byte? varTrangThai, byte? varTrangthaiHuy, short? varSttKham, short? varIdDichvuKcb, string varTenDichvuKcb, byte? varNoitru, string varMaKhoaThuchien, byte? varTuTuc, byte? varKhamNgoaigio, string varMaPhongStt, long? varIdCha, byte? varLaPhidichvukemtheo, string varMaDoituongkcb, short? varIdDoituongkcb, byte? varIdLoaidoituongkcb, short? varIdKhoakcb, string varNhomBaocao, string varNguoiChuyen, DateTime? varNgayChuyen, string varLydoChuyen, byte? varTrangthaiChuyen, int? varIdKieukham, decimal? varTileChietkhau, decimal? varTienChietkhau, string varKieuChietkhau, int? varIdGoi, byte? varTrongGoi, byte? varNguonThanhtoan, string varNguoiTao, DateTime? varNgaySua, string varNguoiSua, long? varIdLichsuDoituongKcb, string varMatheBhyt, string varIpMaytao, string varIpMaysua, string varTenMaytao, string varTenMaysua, byte? varDachidinhCls, byte? varDakeDonthuoc)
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
			if (HttpContext.Current != null)
			{
				kcbDangkyKcb.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbDangkyKcb.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x0600126E RID: 4718 RVA: 0x00045414 File Offset: 0x00043614
		public static void Update(long varIdKham, long varIdBenhnhan, string varMaLuotkham, string varMadoituongGia, decimal varDonGia, decimal? varPtramBhytGoc, decimal? varPtramBhyt, decimal? varBhytChitra, decimal? varBnhanChitra, DateTime? varNgayDangky, DateTime? varNgayTiepdon, decimal? varPhuThu, short? varIdPhongkham, short? varIdBacsikham, byte varTrangthaiThanhtoan, long? varIdThanhtoan, DateTime? varNgayThanhtoan, string varNguoiThanhtoan, byte? varTrangthaiIn, byte? varTrangThai, byte? varTrangthaiHuy, short? varSttKham, short? varIdDichvuKcb, string varTenDichvuKcb, byte? varNoitru, string varMaKhoaThuchien, byte? varTuTuc, byte? varKhamNgoaigio, string varMaPhongStt, long? varIdCha, byte? varLaPhidichvukemtheo, string varMaDoituongkcb, short? varIdDoituongkcb, byte? varIdLoaidoituongkcb, short? varIdKhoakcb, string varNhomBaocao, string varNguoiChuyen, DateTime? varNgayChuyen, string varLydoChuyen, byte? varTrangthaiChuyen, int? varIdKieukham, decimal? varTileChietkhau, decimal? varTienChietkhau, string varKieuChietkhau, int? varIdGoi, byte? varTrongGoi, byte? varNguonThanhtoan, string varNguoiTao, DateTime? varNgaySua, string varNguoiSua, long? varIdLichsuDoituongKcb, string varMatheBhyt, string varIpMaytao, string varIpMaysua, string varTenMaytao, string varTenMaysua, byte? varDachidinhCls, byte? varDakeDonthuoc)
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

		// Token: 0x170006D9 RID: 1753
		// (get) Token: 0x0600126F RID: 4719 RVA: 0x00045678 File Offset: 0x00043878
		public static TableSchema.TableColumn IdKhamColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[0];
			}
		}

		// Token: 0x170006DA RID: 1754
		// (get) Token: 0x06001270 RID: 4720 RVA: 0x0004569C File Offset: 0x0004389C
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[1];
			}
		}

		// Token: 0x170006DB RID: 1755
		// (get) Token: 0x06001271 RID: 4721 RVA: 0x000456C0 File Offset: 0x000438C0
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[2];
			}
		}

		// Token: 0x170006DC RID: 1756
		// (get) Token: 0x06001272 RID: 4722 RVA: 0x000456E4 File Offset: 0x000438E4
		public static TableSchema.TableColumn MadoituongGiaColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[3];
			}
		}

		// Token: 0x170006DD RID: 1757
		// (get) Token: 0x06001273 RID: 4723 RVA: 0x00045708 File Offset: 0x00043908
		public static TableSchema.TableColumn DonGiaColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[4];
			}
		}

		// Token: 0x170006DE RID: 1758
		// (get) Token: 0x06001274 RID: 4724 RVA: 0x0004572C File Offset: 0x0004392C
		public static TableSchema.TableColumn PtramBhytGocColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[5];
			}
		}

		// Token: 0x170006DF RID: 1759
		// (get) Token: 0x06001275 RID: 4725 RVA: 0x00045750 File Offset: 0x00043950
		public static TableSchema.TableColumn PtramBhytColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[6];
			}
		}

		// Token: 0x170006E0 RID: 1760
		// (get) Token: 0x06001276 RID: 4726 RVA: 0x00045774 File Offset: 0x00043974
		public static TableSchema.TableColumn BhytChitraColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[7];
			}
		}

		// Token: 0x170006E1 RID: 1761
		// (get) Token: 0x06001277 RID: 4727 RVA: 0x00045798 File Offset: 0x00043998
		public static TableSchema.TableColumn BnhanChitraColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[8];
			}
		}

		// Token: 0x170006E2 RID: 1762
		// (get) Token: 0x06001278 RID: 4728 RVA: 0x000457BC File Offset: 0x000439BC
		public static TableSchema.TableColumn NgayDangkyColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[9];
			}
		}

		// Token: 0x170006E3 RID: 1763
		// (get) Token: 0x06001279 RID: 4729 RVA: 0x000457E0 File Offset: 0x000439E0
		public static TableSchema.TableColumn NgayTiepdonColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[10];
			}
		}

		// Token: 0x170006E4 RID: 1764
		// (get) Token: 0x0600127A RID: 4730 RVA: 0x00045804 File Offset: 0x00043A04
		public static TableSchema.TableColumn PhuThuColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[11];
			}
		}

		// Token: 0x170006E5 RID: 1765
		// (get) Token: 0x0600127B RID: 4731 RVA: 0x00045828 File Offset: 0x00043A28
		public static TableSchema.TableColumn IdPhongkhamColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[12];
			}
		}

		// Token: 0x170006E6 RID: 1766
		// (get) Token: 0x0600127C RID: 4732 RVA: 0x0004584C File Offset: 0x00043A4C
		public static TableSchema.TableColumn IdBacsikhamColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[13];
			}
		}

		// Token: 0x170006E7 RID: 1767
		// (get) Token: 0x0600127D RID: 4733 RVA: 0x00045870 File Offset: 0x00043A70
		public static TableSchema.TableColumn TrangthaiThanhtoanColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[14];
			}
		}

		// Token: 0x170006E8 RID: 1768
		// (get) Token: 0x0600127E RID: 4734 RVA: 0x00045894 File Offset: 0x00043A94
		public static TableSchema.TableColumn IdThanhtoanColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[15];
			}
		}

		// Token: 0x170006E9 RID: 1769
		// (get) Token: 0x0600127F RID: 4735 RVA: 0x000458B8 File Offset: 0x00043AB8
		public static TableSchema.TableColumn NgayThanhtoanColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[16];
			}
		}

		// Token: 0x170006EA RID: 1770
		// (get) Token: 0x06001280 RID: 4736 RVA: 0x000458DC File Offset: 0x00043ADC
		public static TableSchema.TableColumn NguoiThanhtoanColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[17];
			}
		}

		// Token: 0x170006EB RID: 1771
		// (get) Token: 0x06001281 RID: 4737 RVA: 0x00045900 File Offset: 0x00043B00
		public static TableSchema.TableColumn TrangthaiInColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[18];
			}
		}

		// Token: 0x170006EC RID: 1772
		// (get) Token: 0x06001282 RID: 4738 RVA: 0x00045924 File Offset: 0x00043B24
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[19];
			}
		}

		// Token: 0x170006ED RID: 1773
		// (get) Token: 0x06001283 RID: 4739 RVA: 0x00045948 File Offset: 0x00043B48
		public static TableSchema.TableColumn TrangthaiHuyColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[20];
			}
		}

		// Token: 0x170006EE RID: 1774
		// (get) Token: 0x06001284 RID: 4740 RVA: 0x0004596C File Offset: 0x00043B6C
		public static TableSchema.TableColumn SttKhamColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[21];
			}
		}

		// Token: 0x170006EF RID: 1775
		// (get) Token: 0x06001285 RID: 4741 RVA: 0x00045990 File Offset: 0x00043B90
		public static TableSchema.TableColumn IdDichvuKcbColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[22];
			}
		}

		// Token: 0x170006F0 RID: 1776
		// (get) Token: 0x06001286 RID: 4742 RVA: 0x000459B4 File Offset: 0x00043BB4
		public static TableSchema.TableColumn TenDichvuKcbColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[23];
			}
		}

		// Token: 0x170006F1 RID: 1777
		// (get) Token: 0x06001287 RID: 4743 RVA: 0x000459D8 File Offset: 0x00043BD8
		public static TableSchema.TableColumn NoitruColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[24];
			}
		}

		// Token: 0x170006F2 RID: 1778
		// (get) Token: 0x06001288 RID: 4744 RVA: 0x000459FC File Offset: 0x00043BFC
		public static TableSchema.TableColumn MaKhoaThuchienColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[25];
			}
		}

		// Token: 0x170006F3 RID: 1779
		// (get) Token: 0x06001289 RID: 4745 RVA: 0x00045A20 File Offset: 0x00043C20
		public static TableSchema.TableColumn TuTucColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[26];
			}
		}

		// Token: 0x170006F4 RID: 1780
		// (get) Token: 0x0600128A RID: 4746 RVA: 0x00045A44 File Offset: 0x00043C44
		public static TableSchema.TableColumn KhamNgoaigioColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[27];
			}
		}

		// Token: 0x170006F5 RID: 1781
		// (get) Token: 0x0600128B RID: 4747 RVA: 0x00045A68 File Offset: 0x00043C68
		public static TableSchema.TableColumn MaPhongSttColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[28];
			}
		}

		// Token: 0x170006F6 RID: 1782
		// (get) Token: 0x0600128C RID: 4748 RVA: 0x00045A8C File Offset: 0x00043C8C
		public static TableSchema.TableColumn IdChaColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[29];
			}
		}

		// Token: 0x170006F7 RID: 1783
		// (get) Token: 0x0600128D RID: 4749 RVA: 0x00045AB0 File Offset: 0x00043CB0
		public static TableSchema.TableColumn LaPhidichvukemtheoColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[30];
			}
		}

		// Token: 0x170006F8 RID: 1784
		// (get) Token: 0x0600128E RID: 4750 RVA: 0x00045AD4 File Offset: 0x00043CD4
		public static TableSchema.TableColumn MaDoituongkcbColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[31];
			}
		}

		// Token: 0x170006F9 RID: 1785
		// (get) Token: 0x0600128F RID: 4751 RVA: 0x00045AF8 File Offset: 0x00043CF8
		public static TableSchema.TableColumn IdDoituongkcbColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[32];
			}
		}

		// Token: 0x170006FA RID: 1786
		// (get) Token: 0x06001290 RID: 4752 RVA: 0x00045B1C File Offset: 0x00043D1C
		public static TableSchema.TableColumn IdLoaidoituongkcbColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[33];
			}
		}

		// Token: 0x170006FB RID: 1787
		// (get) Token: 0x06001291 RID: 4753 RVA: 0x00045B40 File Offset: 0x00043D40
		public static TableSchema.TableColumn IdKhoakcbColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[34];
			}
		}

		// Token: 0x170006FC RID: 1788
		// (get) Token: 0x06001292 RID: 4754 RVA: 0x00045B64 File Offset: 0x00043D64
		public static TableSchema.TableColumn NhomBaocaoColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[35];
			}
		}

		// Token: 0x170006FD RID: 1789
		// (get) Token: 0x06001293 RID: 4755 RVA: 0x00045B88 File Offset: 0x00043D88
		public static TableSchema.TableColumn NguoiChuyenColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[36];
			}
		}

		// Token: 0x170006FE RID: 1790
		// (get) Token: 0x06001294 RID: 4756 RVA: 0x00045BAC File Offset: 0x00043DAC
		public static TableSchema.TableColumn NgayChuyenColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[37];
			}
		}

		// Token: 0x170006FF RID: 1791
		// (get) Token: 0x06001295 RID: 4757 RVA: 0x00045BD0 File Offset: 0x00043DD0
		public static TableSchema.TableColumn LydoChuyenColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[38];
			}
		}

		// Token: 0x17000700 RID: 1792
		// (get) Token: 0x06001296 RID: 4758 RVA: 0x00045BF4 File Offset: 0x00043DF4
		public static TableSchema.TableColumn TrangthaiChuyenColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[39];
			}
		}

		// Token: 0x17000701 RID: 1793
		// (get) Token: 0x06001297 RID: 4759 RVA: 0x00045C18 File Offset: 0x00043E18
		public static TableSchema.TableColumn IdKieukhamColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[40];
			}
		}

		// Token: 0x17000702 RID: 1794
		// (get) Token: 0x06001298 RID: 4760 RVA: 0x00045C3C File Offset: 0x00043E3C
		public static TableSchema.TableColumn TileChietkhauColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[41];
			}
		}

		// Token: 0x17000703 RID: 1795
		// (get) Token: 0x06001299 RID: 4761 RVA: 0x00045C60 File Offset: 0x00043E60
		public static TableSchema.TableColumn TienChietkhauColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[42];
			}
		}

		// Token: 0x17000704 RID: 1796
		// (get) Token: 0x0600129A RID: 4762 RVA: 0x00045C84 File Offset: 0x00043E84
		public static TableSchema.TableColumn KieuChietkhauColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[43];
			}
		}

		// Token: 0x17000705 RID: 1797
		// (get) Token: 0x0600129B RID: 4763 RVA: 0x00045CA8 File Offset: 0x00043EA8
		public static TableSchema.TableColumn IdGoiColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[44];
			}
		}

		// Token: 0x17000706 RID: 1798
		// (get) Token: 0x0600129C RID: 4764 RVA: 0x00045CCC File Offset: 0x00043ECC
		public static TableSchema.TableColumn TrongGoiColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[45];
			}
		}

		// Token: 0x17000707 RID: 1799
		// (get) Token: 0x0600129D RID: 4765 RVA: 0x00045CF0 File Offset: 0x00043EF0
		public static TableSchema.TableColumn NguonThanhtoanColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[46];
			}
		}

		// Token: 0x17000708 RID: 1800
		// (get) Token: 0x0600129E RID: 4766 RVA: 0x00045D14 File Offset: 0x00043F14
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[47];
			}
		}

		// Token: 0x17000709 RID: 1801
		// (get) Token: 0x0600129F RID: 4767 RVA: 0x00045D38 File Offset: 0x00043F38
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[48];
			}
		}

		// Token: 0x1700070A RID: 1802
		// (get) Token: 0x060012A0 RID: 4768 RVA: 0x00045D5C File Offset: 0x00043F5C
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[49];
			}
		}

		// Token: 0x1700070B RID: 1803
		// (get) Token: 0x060012A1 RID: 4769 RVA: 0x00045D80 File Offset: 0x00043F80
		public static TableSchema.TableColumn IdLichsuDoituongKcbColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[50];
			}
		}

		// Token: 0x1700070C RID: 1804
		// (get) Token: 0x060012A2 RID: 4770 RVA: 0x00045DA4 File Offset: 0x00043FA4
		public static TableSchema.TableColumn MatheBhytColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[51];
			}
		}

		// Token: 0x1700070D RID: 1805
		// (get) Token: 0x060012A3 RID: 4771 RVA: 0x00045DC8 File Offset: 0x00043FC8
		public static TableSchema.TableColumn IpMaytaoColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[52];
			}
		}

		// Token: 0x1700070E RID: 1806
		// (get) Token: 0x060012A4 RID: 4772 RVA: 0x00045DEC File Offset: 0x00043FEC
		public static TableSchema.TableColumn IpMaysuaColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[53];
			}
		}

		// Token: 0x1700070F RID: 1807
		// (get) Token: 0x060012A5 RID: 4773 RVA: 0x00045E10 File Offset: 0x00044010
		public static TableSchema.TableColumn TenMaytaoColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[54];
			}
		}

		// Token: 0x17000710 RID: 1808
		// (get) Token: 0x060012A6 RID: 4774 RVA: 0x00045E34 File Offset: 0x00044034
		public static TableSchema.TableColumn TenMaysuaColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[55];
			}
		}

		// Token: 0x17000711 RID: 1809
		// (get) Token: 0x060012A7 RID: 4775 RVA: 0x00045E58 File Offset: 0x00044058
		public static TableSchema.TableColumn DachidinhClsColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[56];
			}
		}

		// Token: 0x17000712 RID: 1810
		// (get) Token: 0x060012A8 RID: 4776 RVA: 0x00045E7C File Offset: 0x0004407C
		public static TableSchema.TableColumn DakeDonthuocColumn
		{
			get
			{
				return KcbDangkyKcb.Schema.Columns[57];
			}
		}

		// Token: 0x060012A9 RID: 4777 RVA: 0x00045EA0 File Offset: 0x000440A0
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060012AA RID: 4778 RVA: 0x00045EB8 File Offset: 0x000440B8
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060012AB RID: 4779 RVA: 0x00045ED0 File Offset: 0x000440D0
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060012AC RID: 4780 RVA: 0x00045ED8 File Offset: 0x000440D8
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060012AD RID: 4781 RVA: 0x00045EE1 File Offset: 0x000440E1
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060012AE RID: 4782 RVA: 0x00045EEA File Offset: 0x000440EA
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060012AF RID: 4783 RVA: 0x00045EF4 File Offset: 0x000440F4
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060012B0 RID: 4784 RVA: 0x00045F0C File Offset: 0x0004410C
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060012B1 RID: 4785 RVA: 0x00045F24 File Offset: 0x00044124
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060012B2 RID: 4786 RVA: 0x00045F3C File Offset: 0x0004413C
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060012B3 RID: 4787 RVA: 0x00045F54 File Offset: 0x00044154
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060012B4 RID: 4788 RVA: 0x00045F6C File Offset: 0x0004416C
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060012B5 RID: 4789 RVA: 0x00045F83 File Offset: 0x00044183
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060012B6 RID: 4790 RVA: 0x00045F8B File Offset: 0x0004418B
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060012B7 RID: 4791 RVA: 0x00045F93 File Offset: 0x00044193
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060012B8 RID: 4792 RVA: 0x00045F9C File Offset: 0x0004419C
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060012B9 RID: 4793 RVA: 0x00045FB4 File Offset: 0x000441B4
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060012BA RID: 4794 RVA: 0x00045FCC File Offset: 0x000441CC
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060012BB RID: 4795 RVA: 0x00045FE4 File Offset: 0x000441E4
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060012BC RID: 4796 RVA: 0x00045FFB File Offset: 0x000441FB
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060012BD RID: 4797 RVA: 0x00046008 File Offset: 0x00044208
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060012BE RID: 4798 RVA: 0x00046020 File Offset: 0x00044220
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060012BF RID: 4799 RVA: 0x00046038 File Offset: 0x00044238
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060012C0 RID: 4800 RVA: 0x00046050 File Offset: 0x00044250
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060012C1 RID: 4801 RVA: 0x00046068 File Offset: 0x00044268
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060012C2 RID: 4802 RVA: 0x00046080 File Offset: 0x00044280
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060012C3 RID: 4803 RVA: 0x0004608C File Offset: 0x0004428C
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060012C4 RID: 4804 RVA: 0x000460A3 File Offset: 0x000442A3
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060012C5 RID: 4805 RVA: 0x000460AC File Offset: 0x000442AC
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060012C6 RID: 4806 RVA: 0x000460B8 File Offset: 0x000442B8
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060012C7 RID: 4807 RVA: 0x000460CF File Offset: 0x000442CF
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060012C8 RID: 4808 RVA: 0x000460D7 File Offset: 0x000442D7
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060012C9 RID: 4809 RVA: 0x000460DF File Offset: 0x000442DF
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060012CA RID: 4810 RVA: 0x000460E8 File Offset: 0x000442E8
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060012CB RID: 4811 RVA: 0x000460FF File Offset: 0x000442FF
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x060012CC RID: 4812 RVA: 0x00046108 File Offset: 0x00044308
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060012CD RID: 4813 RVA: 0x0004611F File Offset: 0x0004431F
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x060012CE RID: 4814 RVA: 0x00046128 File Offset: 0x00044328
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060012CF RID: 4815 RVA: 0x00046140 File Offset: 0x00044340
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060012D0 RID: 4816 RVA: 0x00046158 File Offset: 0x00044358
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000098 RID: 152
		public struct Columns
		{
			// Token: 0x040003D3 RID: 979
			public static string IdKham = "id_kham";

			// Token: 0x040003D4 RID: 980
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x040003D5 RID: 981
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x040003D6 RID: 982
			public static string MadoituongGia = "madoituong_gia";

			// Token: 0x040003D7 RID: 983
			public static string DonGia = "don_gia";

			// Token: 0x040003D8 RID: 984
			public static string PtramBhytGoc = "ptram_bhyt_goc";

			// Token: 0x040003D9 RID: 985
			public static string PtramBhyt = "ptram_bhyt";

			// Token: 0x040003DA RID: 986
			public static string BhytChitra = "bhyt_chitra";

			// Token: 0x040003DB RID: 987
			public static string BnhanChitra = "bnhan_chitra";

			// Token: 0x040003DC RID: 988
			public static string NgayDangky = "ngay_dangky";

			// Token: 0x040003DD RID: 989
			public static string NgayTiepdon = "ngay_tiepdon";

			// Token: 0x040003DE RID: 990
			public static string PhuThu = "phu_thu";

			// Token: 0x040003DF RID: 991
			public static string IdPhongkham = "id_phongkham";

			// Token: 0x040003E0 RID: 992
			public static string IdBacsikham = "id_bacsikham";

			// Token: 0x040003E1 RID: 993
			public static string TrangthaiThanhtoan = "trangthai_thanhtoan";

			// Token: 0x040003E2 RID: 994
			public static string IdThanhtoan = "id_thanhtoan";

			// Token: 0x040003E3 RID: 995
			public static string NgayThanhtoan = "ngay_thanhtoan";

			// Token: 0x040003E4 RID: 996
			public static string NguoiThanhtoan = "nguoi_thanhtoan";

			// Token: 0x040003E5 RID: 997
			public static string TrangthaiIn = "trangthai_in";

			// Token: 0x040003E6 RID: 998
			public static string TrangThai = "trang_thai";

			// Token: 0x040003E7 RID: 999
			public static string TrangthaiHuy = "trangthai_huy";

			// Token: 0x040003E8 RID: 1000
			public static string SttKham = "stt_kham";

			// Token: 0x040003E9 RID: 1001
			public static string IdDichvuKcb = "id_dichvu_kcb";

			// Token: 0x040003EA RID: 1002
			public static string TenDichvuKcb = "ten_dichvu_kcb";

			// Token: 0x040003EB RID: 1003
			public static string Noitru = "noitru";

			// Token: 0x040003EC RID: 1004
			public static string MaKhoaThuchien = "ma_khoa_thuchien";

			// Token: 0x040003ED RID: 1005
			public static string TuTuc = "tu_tuc";

			// Token: 0x040003EE RID: 1006
			public static string KhamNgoaigio = "kham_ngoaigio";

			// Token: 0x040003EF RID: 1007
			public static string MaPhongStt = "ma_phong_stt";

			// Token: 0x040003F0 RID: 1008
			public static string IdCha = "id_cha";

			// Token: 0x040003F1 RID: 1009
			public static string LaPhidichvukemtheo = "la_phidichvukemtheo";

			// Token: 0x040003F2 RID: 1010
			public static string MaDoituongkcb = "ma_doituongkcb";

			// Token: 0x040003F3 RID: 1011
			public static string IdDoituongkcb = "id_doituongkcb";

			// Token: 0x040003F4 RID: 1012
			public static string IdLoaidoituongkcb = "id_loaidoituongkcb";

			// Token: 0x040003F5 RID: 1013
			public static string IdKhoakcb = "id_khoakcb";

			// Token: 0x040003F6 RID: 1014
			public static string NhomBaocao = "nhom_baocao";

			// Token: 0x040003F7 RID: 1015
			public static string NguoiChuyen = "nguoi_chuyen";

			// Token: 0x040003F8 RID: 1016
			public static string NgayChuyen = "ngay_chuyen";

			// Token: 0x040003F9 RID: 1017
			public static string LydoChuyen = "lydo_chuyen";

			// Token: 0x040003FA RID: 1018
			public static string TrangthaiChuyen = "trangthai_chuyen";

			// Token: 0x040003FB RID: 1019
			public static string IdKieukham = "id_kieukham";

			// Token: 0x040003FC RID: 1020
			public static string TileChietkhau = "tile_chietkhau";

			// Token: 0x040003FD RID: 1021
			public static string TienChietkhau = "tien_chietkhau";

			// Token: 0x040003FE RID: 1022
			public static string KieuChietkhau = "kieu_chietkhau";

			// Token: 0x040003FF RID: 1023
			public static string IdGoi = "id_goi";

			// Token: 0x04000400 RID: 1024
			public static string TrongGoi = "trong_goi";

			// Token: 0x04000401 RID: 1025
			public static string NguonThanhtoan = "nguon_thanhtoan";

			// Token: 0x04000402 RID: 1026
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000403 RID: 1027
			public static string NgaySua = "ngay_sua";

			// Token: 0x04000404 RID: 1028
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000405 RID: 1029
			public static string IdLichsuDoituongKcb = "id_lichsu_doituong_Kcb";

			// Token: 0x04000406 RID: 1030
			public static string MatheBhyt = "mathe_bhyt";

			// Token: 0x04000407 RID: 1031
			public static string IpMaytao = "ip_maytao";

			// Token: 0x04000408 RID: 1032
			public static string IpMaysua = "ip_maysua";

			// Token: 0x04000409 RID: 1033
			public static string TenMaytao = "ten_maytao";

			// Token: 0x0400040A RID: 1034
			public static string TenMaysua = "ten_maysua";

			// Token: 0x0400040B RID: 1035
			public static string DachidinhCls = "dachidinh_cls";

			// Token: 0x0400040C RID: 1036
			public static string DakeDonthuoc = "dake_donthuoc";
		}
	}
}
