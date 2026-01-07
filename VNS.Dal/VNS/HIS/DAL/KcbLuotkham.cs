using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000BF RID: 191
	[Serializable]
	public class KcbLuotkham : ActiveRecord<KcbLuotkham>, IActiveRecord, IRecordBase
	{
		// Token: 0x06001881 RID: 6273 RVA: 0x0005D2AC File Offset: 0x0005B4AC
		public KcbLuotkham()
		{
			KcbLuotkham.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06001882 RID: 6274 RVA: 0x0005D2CB File Offset: 0x0005B4CB
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06001883 RID: 6275 RVA: 0x0005D2D8 File Offset: 0x0005B4D8
		public KcbLuotkham(bool useDatabaseDefaults)
		{
			KcbLuotkham.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06001884 RID: 6276 RVA: 0x0005D30A File Offset: 0x0005B50A
		public KcbLuotkham(object keyID)
		{
			KcbLuotkham.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06001885 RID: 6277 RVA: 0x0005D32A File Offset: 0x0005B52A
		public KcbLuotkham(string columnName, object columnValue)
		{
			KcbLuotkham.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06001886 RID: 6278 RVA: 0x0005D34B File Offset: 0x0005B54B
		protected static void SetSQLProps()
		{
			KcbLuotkham.GetTableSchema();
		}

		// Token: 0x06001887 RID: 6279 RVA: 0x0005D354 File Offset: 0x0005B554
		public static Query CreateQuery()
		{
			return new Query(KcbLuotkham.Schema);
		}

		// Token: 0x1700096E RID: 2414
		// (get) Token: 0x06001888 RID: 6280 RVA: 0x0005D370 File Offset: 0x0005B570
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<KcbLuotkham>.BaseSchema == null)
				{
					KcbLuotkham.SetSQLProps();
				}
				return RecordBase<KcbLuotkham>.BaseSchema;
			}
		}

		// Token: 0x06001889 RID: 6281 RVA: 0x0005D39C File Offset: 0x0005B59C
		private static void GetTableSchema()
		{
			if (!RecordBase<KcbLuotkham>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("kcb_luotkham", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "ma_luotkham";
				tableColumn.DataType = DbType.String;
				tableColumn.MaxLength = 10;
				tableColumn.AutoIncrement = false;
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
				tableColumn3.ColumnName = "ngay_tiepdon";
				tableColumn3.DataType = DbType.DateTime;
				tableColumn3.MaxLength = 0;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "(getdate())";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "nguoi_tiepdon";
				tableColumn4.DataType = DbType.AnsiString;
				tableColumn4.MaxLength = 50;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "tuoi";
				tableColumn5.DataType = DbType.Int32;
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
				tableColumn6.ColumnName = "loai_tuoi";
				tableColumn6.DataType = DbType.Byte;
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
				tableColumn7.ColumnName = "id_doituong_kcb";
				tableColumn7.DataType = DbType.Int16;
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
				tableColumn8.ColumnName = "madoituong_gia";
				tableColumn8.DataType = DbType.String;
				tableColumn8.MaxLength = 5;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = true;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "ma_doituong_kcb";
				tableColumn9.DataType = DbType.String;
				tableColumn9.MaxLength = 10;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "id_loaidoituong_kcb";
				tableColumn10.DataType = DbType.Byte;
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
				tableColumn11.ColumnName = "ptram_bhyt_goc";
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
				tableColumn12.ColumnName = "ptram_bhyt";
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
				tableColumn13.ColumnName = "mathe_bhyt";
				tableColumn13.DataType = DbType.String;
				tableColumn13.MaxLength = 30;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = true;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				tableColumn13.DefaultSetting = "";
				tableColumn13.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "ngaybatdau_bhyt";
				tableColumn14.DataType = DbType.DateTime;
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
				tableColumn15.ColumnName = "ngayketthuc_bhyt";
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
				tableColumn16.ColumnName = "noicap_bhyt";
				tableColumn16.DataType = DbType.String;
				tableColumn16.MaxLength = 100;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = true;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				tableColumn16.DefaultSetting = "";
				tableColumn16.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "ma_noicap_bhyt";
				tableColumn17.DataType = DbType.AnsiString;
				tableColumn17.MaxLength = 20;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = true;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				tableColumn17.DefaultSetting = "";
				tableColumn17.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "ma_doituong_bhyt";
				tableColumn18.DataType = DbType.AnsiString;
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
				tableColumn19.ColumnName = "ma_quyenloi";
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
				tableColumn20.ColumnName = "noi_dongtruso_kcbbd";
				tableColumn20.DataType = DbType.String;
				tableColumn20.MaxLength = 5;
				tableColumn20.AutoIncrement = false;
				tableColumn20.IsNullable = true;
				tableColumn20.IsPrimaryKey = false;
				tableColumn20.IsForeignKey = false;
				tableColumn20.IsReadOnly = false;
				tableColumn20.DefaultSetting = "";
				tableColumn20.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn20);
				TableSchema.TableColumn tableColumn21 = new TableSchema.TableColumn(table);
				tableColumn21.ColumnName = "ma_kcbbd";
				tableColumn21.DataType = DbType.AnsiString;
				tableColumn21.MaxLength = 5;
				tableColumn21.AutoIncrement = false;
				tableColumn21.IsNullable = true;
				tableColumn21.IsPrimaryKey = false;
				tableColumn21.IsForeignKey = false;
				tableColumn21.IsReadOnly = false;
				tableColumn21.DefaultSetting = "";
				tableColumn21.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn21);
				TableSchema.TableColumn tableColumn22 = new TableSchema.TableColumn(table);
				tableColumn22.ColumnName = "dung_tuyen";
				tableColumn22.DataType = DbType.Byte;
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
				tableColumn23.ColumnName = "CMT";
				tableColumn23.DataType = DbType.String;
				tableColumn23.MaxLength = 30;
				tableColumn23.AutoIncrement = false;
				tableColumn23.IsNullable = true;
				tableColumn23.IsPrimaryKey = false;
				tableColumn23.IsForeignKey = false;
				tableColumn23.IsReadOnly = false;
				tableColumn23.DefaultSetting = "";
				tableColumn23.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn23);
				TableSchema.TableColumn tableColumn24 = new TableSchema.TableColumn(table);
				tableColumn24.ColumnName = "ngay_thanhtoan";
				tableColumn24.DataType = DbType.DateTime;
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
				tableColumn25.ColumnName = "luong_coban";
				tableColumn25.DataType = DbType.Currency;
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
				tableColumn26.ColumnName = "trangthai_capcuu";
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
				tableColumn27.ColumnName = "trieu_chung";
				tableColumn27.DataType = DbType.String;
				tableColumn27.MaxLength = 255;
				tableColumn27.AutoIncrement = false;
				tableColumn27.IsNullable = true;
				tableColumn27.IsPrimaryKey = false;
				tableColumn27.IsForeignKey = false;
				tableColumn27.IsReadOnly = false;
				tableColumn27.DefaultSetting = "";
				tableColumn27.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn27);
				TableSchema.TableColumn tableColumn28 = new TableSchema.TableColumn(table);
				tableColumn28.ColumnName = "chan_doan";
				tableColumn28.DataType = DbType.String;
				tableColumn28.MaxLength = 500;
				tableColumn28.AutoIncrement = false;
				tableColumn28.IsNullable = true;
				tableColumn28.IsPrimaryKey = false;
				tableColumn28.IsForeignKey = false;
				tableColumn28.IsReadOnly = false;
				tableColumn28.DefaultSetting = "";
				tableColumn28.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn28);
				TableSchema.TableColumn tableColumn29 = new TableSchema.TableColumn(table);
				tableColumn29.ColumnName = "ket_luan";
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
				tableColumn30.ColumnName = "huong_dieutri";
				tableColumn30.DataType = DbType.String;
				tableColumn30.MaxLength = 500;
				tableColumn30.AutoIncrement = false;
				tableColumn30.IsNullable = true;
				tableColumn30.IsPrimaryKey = false;
				tableColumn30.IsForeignKey = false;
				tableColumn30.IsReadOnly = false;
				tableColumn30.DefaultSetting = "";
				tableColumn30.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn30);
				TableSchema.TableColumn tableColumn31 = new TableSchema.TableColumn(table);
				tableColumn31.ColumnName = "mabenh_chinh";
				tableColumn31.DataType = DbType.String;
				tableColumn31.MaxLength = 10;
				tableColumn31.AutoIncrement = false;
				tableColumn31.IsNullable = true;
				tableColumn31.IsPrimaryKey = false;
				tableColumn31.IsForeignKey = false;
				tableColumn31.IsReadOnly = false;
				tableColumn31.DefaultSetting = "";
				tableColumn31.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn31);
				TableSchema.TableColumn tableColumn32 = new TableSchema.TableColumn(table);
				tableColumn32.ColumnName = "mabenh_phu";
				tableColumn32.DataType = DbType.String;
				tableColumn32.MaxLength = 255;
				tableColumn32.AutoIncrement = false;
				tableColumn32.IsNullable = true;
				tableColumn32.IsPrimaryKey = false;
				tableColumn32.IsForeignKey = false;
				tableColumn32.IsReadOnly = false;
				tableColumn32.DefaultSetting = "";
				tableColumn32.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn32);
				TableSchema.TableColumn tableColumn33 = new TableSchema.TableColumn(table);
				tableColumn33.ColumnName = "hienthi_baocao";
				tableColumn33.DataType = DbType.Byte;
				tableColumn33.MaxLength = 0;
				tableColumn33.AutoIncrement = false;
				tableColumn33.IsNullable = false;
				tableColumn33.IsPrimaryKey = false;
				tableColumn33.IsForeignKey = false;
				tableColumn33.IsReadOnly = false;
				tableColumn33.DefaultSetting = "((1))";
				tableColumn33.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn33);
				TableSchema.TableColumn tableColumn34 = new TableSchema.TableColumn(table);
				tableColumn34.ColumnName = "so_benh_an";
				tableColumn34.DataType = DbType.String;
				tableColumn34.MaxLength = 50;
				tableColumn34.AutoIncrement = false;
				tableColumn34.IsNullable = true;
				tableColumn34.IsPrimaryKey = false;
				tableColumn34.IsForeignKey = false;
				tableColumn34.IsReadOnly = false;
				tableColumn34.DefaultSetting = "((-1))";
				tableColumn34.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn34);
				TableSchema.TableColumn tableColumn35 = new TableSchema.TableColumn(table);
				tableColumn35.ColumnName = "songay_dieutri";
				tableColumn35.DataType = DbType.Int32;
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
				tableColumn36.ColumnName = "id_khoatiepnhan";
				tableColumn36.DataType = DbType.Int16;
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
				tableColumn37.ColumnName = "solan_kham";
				tableColumn37.DataType = DbType.Int16;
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
				tableColumn38.ColumnName = "stt_kham";
				tableColumn38.DataType = DbType.Int32;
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
				tableColumn39.ColumnName = "noitru";
				tableColumn39.DataType = DbType.Byte;
				tableColumn39.MaxLength = 0;
				tableColumn39.AutoIncrement = false;
				tableColumn39.IsNullable = true;
				tableColumn39.IsPrimaryKey = false;
				tableColumn39.IsForeignKey = false;
				tableColumn39.IsReadOnly = false;
				tableColumn39.DefaultSetting = "((0))";
				tableColumn39.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn39);
				TableSchema.TableColumn tableColumn40 = new TableSchema.TableColumn(table);
				tableColumn40.ColumnName = "ma_khoa_thuchien";
				tableColumn40.DataType = DbType.String;
				tableColumn40.MaxLength = 10;
				tableColumn40.AutoIncrement = false;
				tableColumn40.IsNullable = true;
				tableColumn40.IsPrimaryKey = false;
				tableColumn40.IsForeignKey = false;
				tableColumn40.IsReadOnly = false;
				tableColumn40.DefaultSetting = "";
				tableColumn40.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn40);
				TableSchema.TableColumn tableColumn41 = new TableSchema.TableColumn(table);
				tableColumn41.ColumnName = "chandoan_kemtheo";
				tableColumn41.DataType = DbType.String;
				tableColumn41.MaxLength = 255;
				tableColumn41.AutoIncrement = false;
				tableColumn41.IsNullable = true;
				tableColumn41.IsPrimaryKey = false;
				tableColumn41.IsForeignKey = false;
				tableColumn41.IsReadOnly = false;
				tableColumn41.DefaultSetting = "";
				tableColumn41.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn41);
				TableSchema.TableColumn tableColumn42 = new TableSchema.TableColumn(table);
				tableColumn42.ColumnName = "nguoi_ketthuc";
				tableColumn42.DataType = DbType.String;
				tableColumn42.MaxLength = 30;
				tableColumn42.AutoIncrement = false;
				tableColumn42.IsNullable = true;
				tableColumn42.IsPrimaryKey = false;
				tableColumn42.IsForeignKey = false;
				tableColumn42.IsReadOnly = false;
				tableColumn42.DefaultSetting = "";
				tableColumn42.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn42);
				TableSchema.TableColumn tableColumn43 = new TableSchema.TableColumn(table);
				tableColumn43.ColumnName = "ngay_ketthuc";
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
				tableColumn44.ColumnName = "Lydo_ketthuc";
				tableColumn44.DataType = DbType.String;
				tableColumn44.MaxLength = 50;
				tableColumn44.AutoIncrement = false;
				tableColumn44.IsNullable = true;
				tableColumn44.IsPrimaryKey = false;
				tableColumn44.IsForeignKey = false;
				tableColumn44.IsReadOnly = false;
				tableColumn44.DefaultSetting = "";
				tableColumn44.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn44);
				TableSchema.TableColumn tableColumn45 = new TableSchema.TableColumn(table);
				tableColumn45.ColumnName = "dia_chi";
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
				tableColumn46.ColumnName = "diachi_bhyt";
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
				tableColumn47.ColumnName = "id_benhvien_den";
				tableColumn47.DataType = DbType.Int16;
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
				tableColumn48.ColumnName = "id_benhvien_di";
				tableColumn48.DataType = DbType.Int16;
				tableColumn48.MaxLength = 0;
				tableColumn48.AutoIncrement = false;
				tableColumn48.IsNullable = true;
				tableColumn48.IsPrimaryKey = false;
				tableColumn48.IsForeignKey = false;
				tableColumn48.IsReadOnly = false;
				tableColumn48.DefaultSetting = "";
				tableColumn48.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn48);
				TableSchema.TableColumn tableColumn49 = new TableSchema.TableColumn(table);
				tableColumn49.ColumnName = "tthai_chuyenden";
				tableColumn49.DataType = DbType.Byte;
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
				tableColumn50.ColumnName = "tthai_chuyendi";
				tableColumn50.DataType = DbType.Byte;
				tableColumn50.MaxLength = 0;
				tableColumn50.AutoIncrement = false;
				tableColumn50.IsNullable = true;
				tableColumn50.IsPrimaryKey = false;
				tableColumn50.IsForeignKey = false;
				tableColumn50.IsReadOnly = false;
				tableColumn50.DefaultSetting = "";
				tableColumn50.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn50);
				TableSchema.TableColumn tableColumn51 = new TableSchema.TableColumn(table);
				tableColumn51.ColumnName = "id_bacsi_chuyenvien";
				tableColumn51.DataType = DbType.Int16;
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
				tableColumn52.ColumnName = "trangthai_ngoaitru";
				tableColumn52.DataType = DbType.Byte;
				tableColumn52.MaxLength = 0;
				tableColumn52.AutoIncrement = false;
				tableColumn52.IsNullable = true;
				tableColumn52.IsPrimaryKey = false;
				tableColumn52.IsForeignKey = false;
				tableColumn52.IsReadOnly = false;
				tableColumn52.DefaultSetting = "";
				tableColumn52.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn52);
				TableSchema.TableColumn tableColumn53 = new TableSchema.TableColumn(table);
				tableColumn53.ColumnName = "trangthai_noitru";
				tableColumn53.DataType = DbType.Byte;
				tableColumn53.MaxLength = 0;
				tableColumn53.AutoIncrement = false;
				tableColumn53.IsNullable = false;
				tableColumn53.IsPrimaryKey = false;
				tableColumn53.IsForeignKey = false;
				tableColumn53.IsReadOnly = false;
				tableColumn53.DefaultSetting = "((0))";
				tableColumn53.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn53);
				TableSchema.TableColumn tableColumn54 = new TableSchema.TableColumn(table);
				tableColumn54.ColumnName = "Locked";
				tableColumn54.DataType = DbType.Byte;
				tableColumn54.MaxLength = 0;
				tableColumn54.AutoIncrement = false;
				tableColumn54.IsNullable = false;
				tableColumn54.IsPrimaryKey = false;
				tableColumn54.IsForeignKey = false;
				tableColumn54.IsReadOnly = false;
				tableColumn54.DefaultSetting = "((0))";
				tableColumn54.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn54);
				TableSchema.TableColumn tableColumn55 = new TableSchema.TableColumn(table);
				tableColumn55.ColumnName = "tthai_thop_noitru";
				tableColumn55.DataType = DbType.Byte;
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
				tableColumn56.ColumnName = "tthai_thanhtoannoitru";
				tableColumn56.DataType = DbType.Byte;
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
				tableColumn57.ColumnName = "id_nhapvien";
				tableColumn57.DataType = DbType.Int64;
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
				tableColumn58.ColumnName = "ngay_nhapvien";
				tableColumn58.DataType = DbType.DateTime;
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
				tableColumn59.ColumnName = "ngay_ravien";
				tableColumn59.DataType = DbType.DateTime;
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
				tableColumn60.ColumnName = "so_ravien";
				tableColumn60.DataType = DbType.Int32;
				tableColumn60.MaxLength = 0;
				tableColumn60.AutoIncrement = false;
				tableColumn60.IsNullable = true;
				tableColumn60.IsPrimaryKey = false;
				tableColumn60.IsForeignKey = false;
				tableColumn60.IsReadOnly = false;
				tableColumn60.DefaultSetting = "((0))";
				tableColumn60.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn60);
				TableSchema.TableColumn tableColumn61 = new TableSchema.TableColumn(table);
				tableColumn61.ColumnName = "mota_nhapvien";
				tableColumn61.DataType = DbType.String;
				tableColumn61.MaxLength = 255;
				tableColumn61.AutoIncrement = false;
				tableColumn61.IsNullable = true;
				tableColumn61.IsPrimaryKey = false;
				tableColumn61.IsForeignKey = false;
				tableColumn61.IsReadOnly = false;
				tableColumn61.DefaultSetting = "";
				tableColumn61.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn61);
				TableSchema.TableColumn tableColumn62 = new TableSchema.TableColumn(table);
				tableColumn62.ColumnName = "id_ravien";
				tableColumn62.DataType = DbType.Int64;
				tableColumn62.MaxLength = 0;
				tableColumn62.AutoIncrement = false;
				tableColumn62.IsNullable = true;
				tableColumn62.IsPrimaryKey = false;
				tableColumn62.IsForeignKey = false;
				tableColumn62.IsReadOnly = false;
				tableColumn62.DefaultSetting = "";
				tableColumn62.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn62);
				TableSchema.TableColumn tableColumn63 = new TableSchema.TableColumn(table);
				tableColumn63.ColumnName = "id_khoanoitru";
				tableColumn63.DataType = DbType.Int16;
				tableColumn63.MaxLength = 0;
				tableColumn63.AutoIncrement = false;
				tableColumn63.IsNullable = true;
				tableColumn63.IsPrimaryKey = false;
				tableColumn63.IsForeignKey = false;
				tableColumn63.IsReadOnly = false;
				tableColumn63.DefaultSetting = "";
				tableColumn63.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn63);
				TableSchema.TableColumn tableColumn64 = new TableSchema.TableColumn(table);
				tableColumn64.ColumnName = "id_buong";
				tableColumn64.DataType = DbType.Int16;
				tableColumn64.MaxLength = 0;
				tableColumn64.AutoIncrement = false;
				tableColumn64.IsNullable = true;
				tableColumn64.IsPrimaryKey = false;
				tableColumn64.IsForeignKey = false;
				tableColumn64.IsReadOnly = false;
				tableColumn64.DefaultSetting = "";
				tableColumn64.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn64);
				TableSchema.TableColumn tableColumn65 = new TableSchema.TableColumn(table);
				tableColumn65.ColumnName = "id_giuong";
				tableColumn65.DataType = DbType.Int16;
				tableColumn65.MaxLength = 0;
				tableColumn65.AutoIncrement = false;
				tableColumn65.IsNullable = true;
				tableColumn65.IsPrimaryKey = false;
				tableColumn65.IsForeignKey = false;
				tableColumn65.IsReadOnly = false;
				tableColumn65.DefaultSetting = "";
				tableColumn65.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn65);
				TableSchema.TableColumn tableColumn66 = new TableSchema.TableColumn(table);
				tableColumn66.ColumnName = "ngay_kedon";
				tableColumn66.DataType = DbType.DateTime;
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
				tableColumn67.ColumnName = "ngay_nhanthuoc";
				tableColumn67.DataType = DbType.DateTime;
				tableColumn67.MaxLength = 0;
				tableColumn67.AutoIncrement = false;
				tableColumn67.IsNullable = true;
				tableColumn67.IsPrimaryKey = false;
				tableColumn67.IsForeignKey = false;
				tableColumn67.IsReadOnly = false;
				tableColumn67.DefaultSetting = "";
				tableColumn67.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn67);
				TableSchema.TableColumn tableColumn68 = new TableSchema.TableColumn(table);
				tableColumn68.ColumnName = "ngay_nhanketqua_cls";
				tableColumn68.DataType = DbType.DateTime;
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
				tableColumn69.ColumnName = "noi_gioithieu";
				tableColumn69.DataType = DbType.String;
				tableColumn69.MaxLength = 100;
				tableColumn69.AutoIncrement = false;
				tableColumn69.IsNullable = true;
				tableColumn69.IsPrimaryKey = false;
				tableColumn69.IsForeignKey = false;
				tableColumn69.IsReadOnly = false;
				tableColumn69.DefaultSetting = "";
				tableColumn69.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn69);
				TableSchema.TableColumn tableColumn70 = new TableSchema.TableColumn(table);
				tableColumn70.ColumnName = "bo_vien";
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
				tableColumn71.ColumnName = "email";
				tableColumn71.DataType = DbType.String;
				tableColumn71.MaxLength = 50;
				tableColumn71.AutoIncrement = false;
				tableColumn71.IsNullable = true;
				tableColumn71.IsPrimaryKey = false;
				tableColumn71.IsForeignKey = false;
				tableColumn71.IsReadOnly = false;
				tableColumn71.DefaultSetting = "";
				tableColumn71.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn71);
				TableSchema.TableColumn tableColumn72 = new TableSchema.TableColumn(table);
				tableColumn72.ColumnName = "nhom_benhnhan";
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
				tableColumn73.ColumnName = "giay_bhyt";
				tableColumn73.DataType = DbType.Byte;
				tableColumn73.MaxLength = 0;
				tableColumn73.AutoIncrement = false;
				tableColumn73.IsNullable = true;
				tableColumn73.IsPrimaryKey = false;
				tableColumn73.IsForeignKey = false;
				tableColumn73.IsReadOnly = false;
				tableColumn73.DefaultSetting = "";
				tableColumn73.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn73);
				TableSchema.TableColumn tableColumn74 = new TableSchema.TableColumn(table);
				tableColumn74.ColumnName = "madtuong_sinhsong";
				tableColumn74.DataType = DbType.String;
				tableColumn74.MaxLength = 10;
				tableColumn74.AutoIncrement = false;
				tableColumn74.IsNullable = true;
				tableColumn74.IsPrimaryKey = false;
				tableColumn74.IsForeignKey = false;
				tableColumn74.IsReadOnly = false;
				tableColumn74.DefaultSetting = "";
				tableColumn74.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn74);
				TableSchema.TableColumn tableColumn75 = new TableSchema.TableColumn(table);
				tableColumn75.ColumnName = "ip_maytao";
				tableColumn75.DataType = DbType.String;
				tableColumn75.MaxLength = 30;
				tableColumn75.AutoIncrement = false;
				tableColumn75.IsNullable = true;
				tableColumn75.IsPrimaryKey = false;
				tableColumn75.IsForeignKey = false;
				tableColumn75.IsReadOnly = false;
				tableColumn75.DefaultSetting = "";
				tableColumn75.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn75);
				TableSchema.TableColumn tableColumn76 = new TableSchema.TableColumn(table);
				tableColumn76.ColumnName = "ip_maysua";
				tableColumn76.DataType = DbType.String;
				tableColumn76.MaxLength = 30;
				tableColumn76.AutoIncrement = false;
				tableColumn76.IsNullable = true;
				tableColumn76.IsPrimaryKey = false;
				tableColumn76.IsForeignKey = false;
				tableColumn76.IsReadOnly = false;
				tableColumn76.DefaultSetting = "";
				tableColumn76.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn76);
				TableSchema.TableColumn tableColumn77 = new TableSchema.TableColumn(table);
				tableColumn77.ColumnName = "ten_maytao";
				tableColumn77.DataType = DbType.String;
				tableColumn77.MaxLength = 100;
				tableColumn77.AutoIncrement = false;
				tableColumn77.IsNullable = true;
				tableColumn77.IsPrimaryKey = false;
				tableColumn77.IsForeignKey = false;
				tableColumn77.IsReadOnly = false;
				tableColumn77.DefaultSetting = "";
				tableColumn77.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn77);
				TableSchema.TableColumn tableColumn78 = new TableSchema.TableColumn(table);
				tableColumn78.ColumnName = "id_lichsu_doituong_Kcb";
				tableColumn78.DataType = DbType.Int64;
				tableColumn78.MaxLength = 0;
				tableColumn78.AutoIncrement = false;
				tableColumn78.IsNullable = true;
				tableColumn78.IsPrimaryKey = false;
				tableColumn78.IsForeignKey = false;
				tableColumn78.IsReadOnly = false;
				tableColumn78.DefaultSetting = "";
				tableColumn78.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn78);
				TableSchema.TableColumn tableColumn79 = new TableSchema.TableColumn(table);
				tableColumn79.ColumnName = "ten_maysua";
				tableColumn79.DataType = DbType.String;
				tableColumn79.MaxLength = 100;
				tableColumn79.AutoIncrement = false;
				tableColumn79.IsNullable = true;
				tableColumn79.IsPrimaryKey = false;
				tableColumn79.IsForeignKey = false;
				tableColumn79.IsReadOnly = false;
				tableColumn79.DefaultSetting = "";
				tableColumn79.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn79);
				TableSchema.TableColumn tableColumn80 = new TableSchema.TableColumn(table);
				tableColumn80.ColumnName = "cach_tao";
				tableColumn80.DataType = DbType.Byte;
				tableColumn80.MaxLength = 0;
				tableColumn80.AutoIncrement = false;
				tableColumn80.IsNullable = true;
				tableColumn80.IsPrimaryKey = false;
				tableColumn80.IsForeignKey = false;
				tableColumn80.IsReadOnly = false;
				tableColumn80.DefaultSetting = "((0))";
				tableColumn80.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn80);
				TableSchema.TableColumn tableColumn81 = new TableSchema.TableColumn(table);
				tableColumn81.ColumnName = "kieu_kham";
				tableColumn81.DataType = DbType.String;
				tableColumn81.MaxLength = 20;
				tableColumn81.AutoIncrement = false;
				tableColumn81.IsNullable = true;
				tableColumn81.IsPrimaryKey = false;
				tableColumn81.IsForeignKey = false;
				tableColumn81.IsReadOnly = false;
				tableColumn81.DefaultSetting = "";
				tableColumn81.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn81);
				TableSchema.TableColumn tableColumn82 = new TableSchema.TableColumn(table);
				tableColumn82.ColumnName = "traKQ_Phongchuyenmon";
				tableColumn82.DataType = DbType.Byte;
				tableColumn82.MaxLength = 0;
				tableColumn82.AutoIncrement = false;
				tableColumn82.IsNullable = true;
				tableColumn82.IsPrimaryKey = false;
				tableColumn82.IsForeignKey = false;
				tableColumn82.IsReadOnly = false;
				tableColumn82.DefaultSetting = "";
				tableColumn82.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn82);
				TableSchema.TableColumn tableColumn83 = new TableSchema.TableColumn(table);
				tableColumn83.ColumnName = "traKQ_Fax";
				tableColumn83.DataType = DbType.Byte;
				tableColumn83.MaxLength = 0;
				tableColumn83.AutoIncrement = false;
				tableColumn83.IsNullable = true;
				tableColumn83.IsPrimaryKey = false;
				tableColumn83.IsForeignKey = false;
				tableColumn83.IsReadOnly = false;
				tableColumn83.DefaultSetting = "";
				tableColumn83.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn83);
				TableSchema.TableColumn tableColumn84 = new TableSchema.TableColumn(table);
				tableColumn84.ColumnName = "traKQ_Mail";
				tableColumn84.DataType = DbType.Byte;
				tableColumn84.MaxLength = 0;
				tableColumn84.AutoIncrement = false;
				tableColumn84.IsNullable = true;
				tableColumn84.IsPrimaryKey = false;
				tableColumn84.IsForeignKey = false;
				tableColumn84.IsReadOnly = false;
				tableColumn84.DefaultSetting = "";
				tableColumn84.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn84);
				TableSchema.TableColumn tableColumn85 = new TableSchema.TableColumn(table);
				tableColumn85.ColumnName = "traKQ_Email";
				tableColumn85.DataType = DbType.Byte;
				tableColumn85.MaxLength = 0;
				tableColumn85.AutoIncrement = false;
				tableColumn85.IsNullable = true;
				tableColumn85.IsPrimaryKey = false;
				tableColumn85.IsForeignKey = false;
				tableColumn85.IsReadOnly = false;
				tableColumn85.DefaultSetting = "";
				tableColumn85.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn85);
				TableSchema.TableColumn tableColumn86 = new TableSchema.TableColumn(table);
				tableColumn86.ColumnName = "sosanh_QCVN";
				tableColumn86.DataType = DbType.Byte;
				tableColumn86.MaxLength = 0;
				tableColumn86.AutoIncrement = false;
				tableColumn86.IsNullable = true;
				tableColumn86.IsPrimaryKey = false;
				tableColumn86.IsForeignKey = false;
				tableColumn86.IsReadOnly = false;
				tableColumn86.DefaultSetting = "";
				tableColumn86.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn86);
				TableSchema.TableColumn tableColumn87 = new TableSchema.TableColumn(table);
				tableColumn87.ColumnName = "mota_them";
				tableColumn87.DataType = DbType.String;
				tableColumn87.MaxLength = 255;
				tableColumn87.AutoIncrement = false;
				tableColumn87.IsNullable = true;
				tableColumn87.IsPrimaryKey = false;
				tableColumn87.IsForeignKey = false;
				tableColumn87.IsReadOnly = false;
				tableColumn87.DefaultSetting = "";
				tableColumn87.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn87);
				TableSchema.TableColumn tableColumn88 = new TableSchema.TableColumn(table);
				tableColumn88.ColumnName = "ngay_tao";
				tableColumn88.DataType = DbType.DateTime;
				tableColumn88.MaxLength = 0;
				tableColumn88.AutoIncrement = false;
				tableColumn88.IsNullable = false;
				tableColumn88.IsPrimaryKey = false;
				tableColumn88.IsForeignKey = false;
				tableColumn88.IsReadOnly = false;
				tableColumn88.DefaultSetting = "(getdate())";
				tableColumn88.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn88);
				TableSchema.TableColumn tableColumn89 = new TableSchema.TableColumn(table);
				tableColumn89.ColumnName = "nguoi_tao";
				tableColumn89.DataType = DbType.String;
				tableColumn89.MaxLength = 30;
				tableColumn89.AutoIncrement = false;
				tableColumn89.IsNullable = false;
				tableColumn89.IsPrimaryKey = false;
				tableColumn89.IsForeignKey = false;
				tableColumn89.IsReadOnly = false;
				tableColumn89.DefaultSetting = "";
				tableColumn89.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn89);
				TableSchema.TableColumn tableColumn90 = new TableSchema.TableColumn(table);
				tableColumn90.ColumnName = "ngay_sua";
				tableColumn90.DataType = DbType.DateTime;
				tableColumn90.MaxLength = 0;
				tableColumn90.AutoIncrement = false;
				tableColumn90.IsNullable = true;
				tableColumn90.IsPrimaryKey = false;
				tableColumn90.IsForeignKey = false;
				tableColumn90.IsReadOnly = false;
				tableColumn90.DefaultSetting = "";
				tableColumn90.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn90);
				TableSchema.TableColumn tableColumn91 = new TableSchema.TableColumn(table);
				tableColumn91.ColumnName = "nguoi_sua";
				tableColumn91.DataType = DbType.String;
				tableColumn91.MaxLength = 30;
				tableColumn91.AutoIncrement = false;
				tableColumn91.IsNullable = true;
				tableColumn91.IsPrimaryKey = false;
				tableColumn91.IsForeignKey = false;
				tableColumn91.IsReadOnly = false;
				tableColumn91.DefaultSetting = "";
				tableColumn91.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn91);
				TableSchema.TableColumn tableColumn92 = new TableSchema.TableColumn(table);
				tableColumn92.ColumnName = "LastActionName";
				tableColumn92.DataType = DbType.String;
				tableColumn92.MaxLength = 100;
				tableColumn92.AutoIncrement = false;
				tableColumn92.IsNullable = true;
				tableColumn92.IsPrimaryKey = false;
				tableColumn92.IsForeignKey = false;
				tableColumn92.IsReadOnly = false;
				tableColumn92.DefaultSetting = "";
				tableColumn92.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn92);
				RecordBase<KcbLuotkham>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("kcb_luotkham", table);
			}
		}

		// Token: 0x1700096F RID: 2415
		// (get) Token: 0x0600188A RID: 6282 RVA: 0x000600EC File Offset: 0x0005E2EC
		// (set) Token: 0x0600188B RID: 6283 RVA: 0x00060109 File Offset: 0x0005E309
		[Bindable(true)]
		[XmlAttribute("MaLuotkham")]
		public string MaLuotkham
		{
			get
			{
				return base.GetColumnValue<string>(KcbLuotkham.Columns.MaLuotkham);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.MaLuotkham, value);
			}
		}

		// Token: 0x17000970 RID: 2416
		// (get) Token: 0x0600188C RID: 6284 RVA: 0x0006011C File Offset: 0x0005E31C
		// (set) Token: 0x0600188D RID: 6285 RVA: 0x00060139 File Offset: 0x0005E339
		[XmlAttribute("IdBenhnhan")]
		[Bindable(true)]
		public long IdBenhnhan
		{
			get
			{
				return base.GetColumnValue<long>(KcbLuotkham.Columns.IdBenhnhan);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.IdBenhnhan, value);
			}
		}

		// Token: 0x17000971 RID: 2417
		// (get) Token: 0x0600188E RID: 6286 RVA: 0x00060150 File Offset: 0x0005E350
		// (set) Token: 0x0600188F RID: 6287 RVA: 0x0006016D File Offset: 0x0005E36D
		[XmlAttribute("NgayTiepdon")]
		[Bindable(true)]
		public DateTime NgayTiepdon
		{
			get
			{
				return base.GetColumnValue<DateTime>(KcbLuotkham.Columns.NgayTiepdon);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.NgayTiepdon, value);
			}
		}

		// Token: 0x17000972 RID: 2418
		// (get) Token: 0x06001890 RID: 6288 RVA: 0x00060184 File Offset: 0x0005E384
		// (set) Token: 0x06001891 RID: 6289 RVA: 0x000601A1 File Offset: 0x0005E3A1
		[Bindable(true)]
		[XmlAttribute("NguoiTiepdon")]
		public string NguoiTiepdon
		{
			get
			{
				return base.GetColumnValue<string>(KcbLuotkham.Columns.NguoiTiepdon);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.NguoiTiepdon, value);
			}
		}

		// Token: 0x17000973 RID: 2419
		// (get) Token: 0x06001892 RID: 6290 RVA: 0x000601B4 File Offset: 0x0005E3B4
		// (set) Token: 0x06001893 RID: 6291 RVA: 0x000601D1 File Offset: 0x0005E3D1
		[Bindable(true)]
		[XmlAttribute("Tuoi")]
		public int Tuoi
		{
			get
			{
				return base.GetColumnValue<int>(KcbLuotkham.Columns.Tuoi);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.Tuoi, value);
			}
		}

		// Token: 0x17000974 RID: 2420
		// (get) Token: 0x06001894 RID: 6292 RVA: 0x000601E8 File Offset: 0x0005E3E8
		// (set) Token: 0x06001895 RID: 6293 RVA: 0x00060205 File Offset: 0x0005E405
		[XmlAttribute("LoaiTuoi")]
		[Bindable(true)]
		public byte LoaiTuoi
		{
			get
			{
				return base.GetColumnValue<byte>(KcbLuotkham.Columns.LoaiTuoi);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.LoaiTuoi, value);
			}
		}

		// Token: 0x17000975 RID: 2421
		// (get) Token: 0x06001896 RID: 6294 RVA: 0x0006021C File Offset: 0x0005E41C
		// (set) Token: 0x06001897 RID: 6295 RVA: 0x00060239 File Offset: 0x0005E439
		[Bindable(true)]
		[XmlAttribute("IdDoituongKcb")]
		public short IdDoituongKcb
		{
			get
			{
				return base.GetColumnValue<short>(KcbLuotkham.Columns.IdDoituongKcb);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.IdDoituongKcb, value);
			}
		}

		// Token: 0x17000976 RID: 2422
		// (get) Token: 0x06001898 RID: 6296 RVA: 0x00060250 File Offset: 0x0005E450
		// (set) Token: 0x06001899 RID: 6297 RVA: 0x0006026D File Offset: 0x0005E46D
		[XmlAttribute("MadoituongGia")]
		[Bindable(true)]
		public string MadoituongGia
		{
			get
			{
				return base.GetColumnValue<string>(KcbLuotkham.Columns.MadoituongGia);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.MadoituongGia, value);
			}
		}

		// Token: 0x17000977 RID: 2423
		// (get) Token: 0x0600189A RID: 6298 RVA: 0x00060280 File Offset: 0x0005E480
		// (set) Token: 0x0600189B RID: 6299 RVA: 0x0006029D File Offset: 0x0005E49D
		[Bindable(true)]
		[XmlAttribute("MaDoituongKcb")]
		public string MaDoituongKcb
		{
			get
			{
				return base.GetColumnValue<string>(KcbLuotkham.Columns.MaDoituongKcb);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.MaDoituongKcb, value);
			}
		}

		// Token: 0x17000978 RID: 2424
		// (get) Token: 0x0600189C RID: 6300 RVA: 0x000602B0 File Offset: 0x0005E4B0
		// (set) Token: 0x0600189D RID: 6301 RVA: 0x000602CD File Offset: 0x0005E4CD
		[Bindable(true)]
		[XmlAttribute("IdLoaidoituongKcb")]
		public byte? IdLoaidoituongKcb
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbLuotkham.Columns.IdLoaidoituongKcb);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.IdLoaidoituongKcb, value);
			}
		}

		// Token: 0x17000979 RID: 2425
		// (get) Token: 0x0600189E RID: 6302 RVA: 0x000602E4 File Offset: 0x0005E4E4
		// (set) Token: 0x0600189F RID: 6303 RVA: 0x00060301 File Offset: 0x0005E501
		[XmlAttribute("PtramBhytGoc")]
		[Bindable(true)]
		public decimal? PtramBhytGoc
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbLuotkham.Columns.PtramBhytGoc);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.PtramBhytGoc, value);
			}
		}

		// Token: 0x1700097A RID: 2426
		// (get) Token: 0x060018A0 RID: 6304 RVA: 0x00060318 File Offset: 0x0005E518
		// (set) Token: 0x060018A1 RID: 6305 RVA: 0x00060335 File Offset: 0x0005E535
		[XmlAttribute("PtramBhyt")]
		[Bindable(true)]
		public decimal? PtramBhyt
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbLuotkham.Columns.PtramBhyt);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.PtramBhyt, value);
			}
		}

		// Token: 0x1700097B RID: 2427
		// (get) Token: 0x060018A2 RID: 6306 RVA: 0x0006034C File Offset: 0x0005E54C
		// (set) Token: 0x060018A3 RID: 6307 RVA: 0x00060369 File Offset: 0x0005E569
		[XmlAttribute("MatheBhyt")]
		[Bindable(true)]
		public string MatheBhyt
		{
			get
			{
				return base.GetColumnValue<string>(KcbLuotkham.Columns.MatheBhyt);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.MatheBhyt, value);
			}
		}

		// Token: 0x1700097C RID: 2428
		// (get) Token: 0x060018A4 RID: 6308 RVA: 0x0006037C File Offset: 0x0005E57C
		// (set) Token: 0x060018A5 RID: 6309 RVA: 0x00060399 File Offset: 0x0005E599
		[XmlAttribute("NgaybatdauBhyt")]
		[Bindable(true)]
		public DateTime? NgaybatdauBhyt
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbLuotkham.Columns.NgaybatdauBhyt);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.NgaybatdauBhyt, value);
			}
		}

		// Token: 0x1700097D RID: 2429
		// (get) Token: 0x060018A6 RID: 6310 RVA: 0x000603B0 File Offset: 0x0005E5B0
		// (set) Token: 0x060018A7 RID: 6311 RVA: 0x000603CD File Offset: 0x0005E5CD
		[XmlAttribute("NgayketthucBhyt")]
		[Bindable(true)]
		public DateTime? NgayketthucBhyt
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbLuotkham.Columns.NgayketthucBhyt);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.NgayketthucBhyt, value);
			}
		}

		// Token: 0x1700097E RID: 2430
		// (get) Token: 0x060018A8 RID: 6312 RVA: 0x000603E4 File Offset: 0x0005E5E4
		// (set) Token: 0x060018A9 RID: 6313 RVA: 0x00060401 File Offset: 0x0005E601
		[Bindable(true)]
		[XmlAttribute("NoicapBhyt")]
		public string NoicapBhyt
		{
			get
			{
				return base.GetColumnValue<string>(KcbLuotkham.Columns.NoicapBhyt);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.NoicapBhyt, value);
			}
		}

		// Token: 0x1700097F RID: 2431
		// (get) Token: 0x060018AA RID: 6314 RVA: 0x00060414 File Offset: 0x0005E614
		// (set) Token: 0x060018AB RID: 6315 RVA: 0x00060431 File Offset: 0x0005E631
		[XmlAttribute("MaNoicapBhyt")]
		[Bindable(true)]
		public string MaNoicapBhyt
		{
			get
			{
				return base.GetColumnValue<string>(KcbLuotkham.Columns.MaNoicapBhyt);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.MaNoicapBhyt, value);
			}
		}

		// Token: 0x17000980 RID: 2432
		// (get) Token: 0x060018AC RID: 6316 RVA: 0x00060444 File Offset: 0x0005E644
		// (set) Token: 0x060018AD RID: 6317 RVA: 0x00060461 File Offset: 0x0005E661
		[Bindable(true)]
		[XmlAttribute("MaDoituongBhyt")]
		public string MaDoituongBhyt
		{
			get
			{
				return base.GetColumnValue<string>(KcbLuotkham.Columns.MaDoituongBhyt);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.MaDoituongBhyt, value);
			}
		}

		// Token: 0x17000981 RID: 2433
		// (get) Token: 0x060018AE RID: 6318 RVA: 0x00060474 File Offset: 0x0005E674
		// (set) Token: 0x060018AF RID: 6319 RVA: 0x00060491 File Offset: 0x0005E691
		[Bindable(true)]
		[XmlAttribute("MaQuyenloi")]
		public int? MaQuyenloi
		{
			get
			{
				return base.GetColumnValue<int?>(KcbLuotkham.Columns.MaQuyenloi);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.MaQuyenloi, value);
			}
		}

		// Token: 0x17000982 RID: 2434
		// (get) Token: 0x060018B0 RID: 6320 RVA: 0x000604A8 File Offset: 0x0005E6A8
		// (set) Token: 0x060018B1 RID: 6321 RVA: 0x000604C5 File Offset: 0x0005E6C5
		[XmlAttribute("NoiDongtrusoKcbbd")]
		[Bindable(true)]
		public string NoiDongtrusoKcbbd
		{
			get
			{
				return base.GetColumnValue<string>(KcbLuotkham.Columns.NoiDongtrusoKcbbd);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.NoiDongtrusoKcbbd, value);
			}
		}

		// Token: 0x17000983 RID: 2435
		// (get) Token: 0x060018B2 RID: 6322 RVA: 0x000604D8 File Offset: 0x0005E6D8
		// (set) Token: 0x060018B3 RID: 6323 RVA: 0x000604F5 File Offset: 0x0005E6F5
		[Bindable(true)]
		[XmlAttribute("MaKcbbd")]
		public string MaKcbbd
		{
			get
			{
				return base.GetColumnValue<string>(KcbLuotkham.Columns.MaKcbbd);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.MaKcbbd, value);
			}
		}

		// Token: 0x17000984 RID: 2436
		// (get) Token: 0x060018B4 RID: 6324 RVA: 0x00060508 File Offset: 0x0005E708
		// (set) Token: 0x060018B5 RID: 6325 RVA: 0x00060525 File Offset: 0x0005E725
		[Bindable(true)]
		[XmlAttribute("DungTuyen")]
		public byte? DungTuyen
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbLuotkham.Columns.DungTuyen);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.DungTuyen, value);
			}
		}

		// Token: 0x17000985 RID: 2437
		// (get) Token: 0x060018B6 RID: 6326 RVA: 0x0006053C File Offset: 0x0005E73C
		// (set) Token: 0x060018B7 RID: 6327 RVA: 0x00060559 File Offset: 0x0005E759
		[Bindable(true)]
		[XmlAttribute("Cmt")]
		public string Cmt
		{
			get
			{
				return base.GetColumnValue<string>(KcbLuotkham.Columns.Cmt);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.Cmt, value);
			}
		}

		// Token: 0x17000986 RID: 2438
		// (get) Token: 0x060018B8 RID: 6328 RVA: 0x0006056C File Offset: 0x0005E76C
		// (set) Token: 0x060018B9 RID: 6329 RVA: 0x00060589 File Offset: 0x0005E789
		[Bindable(true)]
		[XmlAttribute("NgayThanhtoan")]
		public DateTime? NgayThanhtoan
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbLuotkham.Columns.NgayThanhtoan);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.NgayThanhtoan, value);
			}
		}

		// Token: 0x17000987 RID: 2439
		// (get) Token: 0x060018BA RID: 6330 RVA: 0x000605A0 File Offset: 0x0005E7A0
		// (set) Token: 0x060018BB RID: 6331 RVA: 0x000605BD File Offset: 0x0005E7BD
		[XmlAttribute("LuongCoban")]
		[Bindable(true)]
		public decimal? LuongCoban
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbLuotkham.Columns.LuongCoban);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.LuongCoban, value);
			}
		}

		// Token: 0x17000988 RID: 2440
		// (get) Token: 0x060018BC RID: 6332 RVA: 0x000605D4 File Offset: 0x0005E7D4
		// (set) Token: 0x060018BD RID: 6333 RVA: 0x000605F1 File Offset: 0x0005E7F1
		[XmlAttribute("TrangthaiCapcuu")]
		[Bindable(true)]
		public int? TrangthaiCapcuu
		{
			get
			{
				return base.GetColumnValue<int?>(KcbLuotkham.Columns.TrangthaiCapcuu);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.TrangthaiCapcuu, value);
			}
		}

		// Token: 0x17000989 RID: 2441
		// (get) Token: 0x060018BE RID: 6334 RVA: 0x00060608 File Offset: 0x0005E808
		// (set) Token: 0x060018BF RID: 6335 RVA: 0x00060625 File Offset: 0x0005E825
		[XmlAttribute("TrieuChung")]
		[Bindable(true)]
		public string TrieuChung
		{
			get
			{
				return base.GetColumnValue<string>(KcbLuotkham.Columns.TrieuChung);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.TrieuChung, value);
			}
		}

		// Token: 0x1700098A RID: 2442
		// (get) Token: 0x060018C0 RID: 6336 RVA: 0x00060638 File Offset: 0x0005E838
		// (set) Token: 0x060018C1 RID: 6337 RVA: 0x00060655 File Offset: 0x0005E855
		[Bindable(true)]
		[XmlAttribute("ChanDoan")]
		public string ChanDoan
		{
			get
			{
				return base.GetColumnValue<string>(KcbLuotkham.Columns.ChanDoan);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.ChanDoan, value);
			}
		}

		// Token: 0x1700098B RID: 2443
		// (get) Token: 0x060018C2 RID: 6338 RVA: 0x00060668 File Offset: 0x0005E868
		// (set) Token: 0x060018C3 RID: 6339 RVA: 0x00060685 File Offset: 0x0005E885
		[Bindable(true)]
		[XmlAttribute("KetLuan")]
		public string KetLuan
		{
			get
			{
				return base.GetColumnValue<string>(KcbLuotkham.Columns.KetLuan);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.KetLuan, value);
			}
		}

		// Token: 0x1700098C RID: 2444
		// (get) Token: 0x060018C4 RID: 6340 RVA: 0x00060698 File Offset: 0x0005E898
		// (set) Token: 0x060018C5 RID: 6341 RVA: 0x000606B5 File Offset: 0x0005E8B5
		[XmlAttribute("HuongDieutri")]
		[Bindable(true)]
		public string HuongDieutri
		{
			get
			{
				return base.GetColumnValue<string>(KcbLuotkham.Columns.HuongDieutri);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.HuongDieutri, value);
			}
		}

		// Token: 0x1700098D RID: 2445
		// (get) Token: 0x060018C6 RID: 6342 RVA: 0x000606C8 File Offset: 0x0005E8C8
		// (set) Token: 0x060018C7 RID: 6343 RVA: 0x000606E5 File Offset: 0x0005E8E5
		[XmlAttribute("MabenhChinh")]
		[Bindable(true)]
		public string MabenhChinh
		{
			get
			{
				return base.GetColumnValue<string>(KcbLuotkham.Columns.MabenhChinh);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.MabenhChinh, value);
			}
		}

		// Token: 0x1700098E RID: 2446
		// (get) Token: 0x060018C8 RID: 6344 RVA: 0x000606F8 File Offset: 0x0005E8F8
		// (set) Token: 0x060018C9 RID: 6345 RVA: 0x00060715 File Offset: 0x0005E915
		[XmlAttribute("MabenhPhu")]
		[Bindable(true)]
		public string MabenhPhu
		{
			get
			{
				return base.GetColumnValue<string>(KcbLuotkham.Columns.MabenhPhu);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.MabenhPhu, value);
			}
		}

		// Token: 0x1700098F RID: 2447
		// (get) Token: 0x060018CA RID: 6346 RVA: 0x00060728 File Offset: 0x0005E928
		// (set) Token: 0x060018CB RID: 6347 RVA: 0x00060745 File Offset: 0x0005E945
		[Bindable(true)]
		[XmlAttribute("HienthiBaocao")]
		public byte HienthiBaocao
		{
			get
			{
				return base.GetColumnValue<byte>(KcbLuotkham.Columns.HienthiBaocao);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.HienthiBaocao, value);
			}
		}

		// Token: 0x17000990 RID: 2448
		// (get) Token: 0x060018CC RID: 6348 RVA: 0x0006075C File Offset: 0x0005E95C
		// (set) Token: 0x060018CD RID: 6349 RVA: 0x00060779 File Offset: 0x0005E979
		[XmlAttribute("SoBenhAn")]
		[Bindable(true)]
		public string SoBenhAn
		{
			get
			{
				return base.GetColumnValue<string>(KcbLuotkham.Columns.SoBenhAn);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.SoBenhAn, value);
			}
		}

		// Token: 0x17000991 RID: 2449
		// (get) Token: 0x060018CE RID: 6350 RVA: 0x0006078C File Offset: 0x0005E98C
		// (set) Token: 0x060018CF RID: 6351 RVA: 0x000607A9 File Offset: 0x0005E9A9
		[Bindable(true)]
		[XmlAttribute("SongayDieutri")]
		public int? SongayDieutri
		{
			get
			{
				return base.GetColumnValue<int?>(KcbLuotkham.Columns.SongayDieutri);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.SongayDieutri, value);
			}
		}

		// Token: 0x17000992 RID: 2450
		// (get) Token: 0x060018D0 RID: 6352 RVA: 0x000607C0 File Offset: 0x0005E9C0
		// (set) Token: 0x060018D1 RID: 6353 RVA: 0x000607DD File Offset: 0x0005E9DD
		[Bindable(true)]
		[XmlAttribute("IdKhoatiepnhan")]
		public short? IdKhoatiepnhan
		{
			get
			{
				return base.GetColumnValue<short?>(KcbLuotkham.Columns.IdKhoatiepnhan);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.IdKhoatiepnhan, value);
			}
		}

		// Token: 0x17000993 RID: 2451
		// (get) Token: 0x060018D2 RID: 6354 RVA: 0x000607F4 File Offset: 0x0005E9F4
		// (set) Token: 0x060018D3 RID: 6355 RVA: 0x00060811 File Offset: 0x0005EA11
		[Bindable(true)]
		[XmlAttribute("SolanKham")]
		public short? SolanKham
		{
			get
			{
				return base.GetColumnValue<short?>(KcbLuotkham.Columns.SolanKham);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.SolanKham, value);
			}
		}

		// Token: 0x17000994 RID: 2452
		// (get) Token: 0x060018D4 RID: 6356 RVA: 0x00060828 File Offset: 0x0005EA28
		// (set) Token: 0x060018D5 RID: 6357 RVA: 0x00060845 File Offset: 0x0005EA45
		[Bindable(true)]
		[XmlAttribute("SttKham")]
		public int? SttKham
		{
			get
			{
				return base.GetColumnValue<int?>(KcbLuotkham.Columns.SttKham);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.SttKham, value);
			}
		}

		// Token: 0x17000995 RID: 2453
		// (get) Token: 0x060018D6 RID: 6358 RVA: 0x0006085C File Offset: 0x0005EA5C
		// (set) Token: 0x060018D7 RID: 6359 RVA: 0x00060879 File Offset: 0x0005EA79
		[Bindable(true)]
		[XmlAttribute("Noitru")]
		public byte? Noitru
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbLuotkham.Columns.Noitru);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.Noitru, value);
			}
		}

		// Token: 0x17000996 RID: 2454
		// (get) Token: 0x060018D8 RID: 6360 RVA: 0x00060890 File Offset: 0x0005EA90
		// (set) Token: 0x060018D9 RID: 6361 RVA: 0x000608AD File Offset: 0x0005EAAD
		[XmlAttribute("MaKhoaThuchien")]
		[Bindable(true)]
		public string MaKhoaThuchien
		{
			get
			{
				return base.GetColumnValue<string>(KcbLuotkham.Columns.MaKhoaThuchien);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.MaKhoaThuchien, value);
			}
		}

		// Token: 0x17000997 RID: 2455
		// (get) Token: 0x060018DA RID: 6362 RVA: 0x000608C0 File Offset: 0x0005EAC0
		// (set) Token: 0x060018DB RID: 6363 RVA: 0x000608DD File Offset: 0x0005EADD
		[Bindable(true)]
		[XmlAttribute("ChandoanKemtheo")]
		public string ChandoanKemtheo
		{
			get
			{
				return base.GetColumnValue<string>(KcbLuotkham.Columns.ChandoanKemtheo);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.ChandoanKemtheo, value);
			}
		}

		// Token: 0x17000998 RID: 2456
		// (get) Token: 0x060018DC RID: 6364 RVA: 0x000608F0 File Offset: 0x0005EAF0
		// (set) Token: 0x060018DD RID: 6365 RVA: 0x0006090D File Offset: 0x0005EB0D
		[XmlAttribute("NguoiKetthuc")]
		[Bindable(true)]
		public string NguoiKetthuc
		{
			get
			{
				return base.GetColumnValue<string>(KcbLuotkham.Columns.NguoiKetthuc);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.NguoiKetthuc, value);
			}
		}

		// Token: 0x17000999 RID: 2457
		// (get) Token: 0x060018DE RID: 6366 RVA: 0x00060920 File Offset: 0x0005EB20
		// (set) Token: 0x060018DF RID: 6367 RVA: 0x0006093D File Offset: 0x0005EB3D
		[Bindable(true)]
		[XmlAttribute("NgayKetthuc")]
		public DateTime? NgayKetthuc
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbLuotkham.Columns.NgayKetthuc);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.NgayKetthuc, value);
			}
		}

		// Token: 0x1700099A RID: 2458
		// (get) Token: 0x060018E0 RID: 6368 RVA: 0x00060954 File Offset: 0x0005EB54
		// (set) Token: 0x060018E1 RID: 6369 RVA: 0x00060971 File Offset: 0x0005EB71
		[Bindable(true)]
		[XmlAttribute("LydoKetthuc")]
		public string LydoKetthuc
		{
			get
			{
				return base.GetColumnValue<string>(KcbLuotkham.Columns.LydoKetthuc);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.LydoKetthuc, value);
			}
		}

		// Token: 0x1700099B RID: 2459
		// (get) Token: 0x060018E2 RID: 6370 RVA: 0x00060984 File Offset: 0x0005EB84
		// (set) Token: 0x060018E3 RID: 6371 RVA: 0x000609A1 File Offset: 0x0005EBA1
		[Bindable(true)]
		[XmlAttribute("DiaChi")]
		public string DiaChi
		{
			get
			{
				return base.GetColumnValue<string>(KcbLuotkham.Columns.DiaChi);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.DiaChi, value);
			}
		}

		// Token: 0x1700099C RID: 2460
		// (get) Token: 0x060018E4 RID: 6372 RVA: 0x000609B4 File Offset: 0x0005EBB4
		// (set) Token: 0x060018E5 RID: 6373 RVA: 0x000609D1 File Offset: 0x0005EBD1
		[Bindable(true)]
		[XmlAttribute("DiachiBhyt")]
		public string DiachiBhyt
		{
			get
			{
				return base.GetColumnValue<string>(KcbLuotkham.Columns.DiachiBhyt);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.DiachiBhyt, value);
			}
		}

		// Token: 0x1700099D RID: 2461
		// (get) Token: 0x060018E6 RID: 6374 RVA: 0x000609E4 File Offset: 0x0005EBE4
		// (set) Token: 0x060018E7 RID: 6375 RVA: 0x00060A01 File Offset: 0x0005EC01
		[Bindable(true)]
		[XmlAttribute("IdBenhvienDen")]
		public short? IdBenhvienDen
		{
			get
			{
				return base.GetColumnValue<short?>(KcbLuotkham.Columns.IdBenhvienDen);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.IdBenhvienDen, value);
			}
		}

		// Token: 0x1700099E RID: 2462
		// (get) Token: 0x060018E8 RID: 6376 RVA: 0x00060A18 File Offset: 0x0005EC18
		// (set) Token: 0x060018E9 RID: 6377 RVA: 0x00060A35 File Offset: 0x0005EC35
		[XmlAttribute("IdBenhvienDi")]
		[Bindable(true)]
		public short? IdBenhvienDi
		{
			get
			{
				return base.GetColumnValue<short?>(KcbLuotkham.Columns.IdBenhvienDi);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.IdBenhvienDi, value);
			}
		}

		// Token: 0x1700099F RID: 2463
		// (get) Token: 0x060018EA RID: 6378 RVA: 0x00060A4C File Offset: 0x0005EC4C
		// (set) Token: 0x060018EB RID: 6379 RVA: 0x00060A69 File Offset: 0x0005EC69
		[Bindable(true)]
		[XmlAttribute("TthaiChuyenden")]
		public byte? TthaiChuyenden
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbLuotkham.Columns.TthaiChuyenden);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.TthaiChuyenden, value);
			}
		}

		// Token: 0x170009A0 RID: 2464
		// (get) Token: 0x060018EC RID: 6380 RVA: 0x00060A80 File Offset: 0x0005EC80
		// (set) Token: 0x060018ED RID: 6381 RVA: 0x00060A9D File Offset: 0x0005EC9D
		[XmlAttribute("TthaiChuyendi")]
		[Bindable(true)]
		public byte? TthaiChuyendi
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbLuotkham.Columns.TthaiChuyendi);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.TthaiChuyendi, value);
			}
		}

		// Token: 0x170009A1 RID: 2465
		// (get) Token: 0x060018EE RID: 6382 RVA: 0x00060AB4 File Offset: 0x0005ECB4
		// (set) Token: 0x060018EF RID: 6383 RVA: 0x00060AD1 File Offset: 0x0005ECD1
		[XmlAttribute("IdBacsiChuyenvien")]
		[Bindable(true)]
		public short? IdBacsiChuyenvien
		{
			get
			{
				return base.GetColumnValue<short?>(KcbLuotkham.Columns.IdBacsiChuyenvien);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.IdBacsiChuyenvien, value);
			}
		}

		// Token: 0x170009A2 RID: 2466
		// (get) Token: 0x060018F0 RID: 6384 RVA: 0x00060AE8 File Offset: 0x0005ECE8
		// (set) Token: 0x060018F1 RID: 6385 RVA: 0x00060B05 File Offset: 0x0005ED05
		[XmlAttribute("TrangthaiNgoaitru")]
		[Bindable(true)]
		public byte? TrangthaiNgoaitru
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbLuotkham.Columns.TrangthaiNgoaitru);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.TrangthaiNgoaitru, value);
			}
		}

		// Token: 0x170009A3 RID: 2467
		// (get) Token: 0x060018F2 RID: 6386 RVA: 0x00060B1C File Offset: 0x0005ED1C
		// (set) Token: 0x060018F3 RID: 6387 RVA: 0x00060B39 File Offset: 0x0005ED39
		[XmlAttribute("TrangthaiNoitru")]
		[Bindable(true)]
		public byte TrangthaiNoitru
		{
			get
			{
				return base.GetColumnValue<byte>(KcbLuotkham.Columns.TrangthaiNoitru);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.TrangthaiNoitru, value);
			}
		}

		// Token: 0x170009A4 RID: 2468
		// (get) Token: 0x060018F4 RID: 6388 RVA: 0x00060B50 File Offset: 0x0005ED50
		// (set) Token: 0x060018F5 RID: 6389 RVA: 0x00060B6D File Offset: 0x0005ED6D
		[XmlAttribute("Locked")]
		[Bindable(true)]
		public byte Locked
		{
			get
			{
				return base.GetColumnValue<byte>(KcbLuotkham.Columns.Locked);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.Locked, value);
			}
		}

		// Token: 0x170009A5 RID: 2469
		// (get) Token: 0x060018F6 RID: 6390 RVA: 0x00060B84 File Offset: 0x0005ED84
		// (set) Token: 0x060018F7 RID: 6391 RVA: 0x00060BA1 File Offset: 0x0005EDA1
		[Bindable(true)]
		[XmlAttribute("TthaiThopNoitru")]
		public byte? TthaiThopNoitru
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbLuotkham.Columns.TthaiThopNoitru);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.TthaiThopNoitru, value);
			}
		}

		// Token: 0x170009A6 RID: 2470
		// (get) Token: 0x060018F8 RID: 6392 RVA: 0x00060BB8 File Offset: 0x0005EDB8
		// (set) Token: 0x060018F9 RID: 6393 RVA: 0x00060BD5 File Offset: 0x0005EDD5
		[XmlAttribute("TthaiThanhtoannoitru")]
		[Bindable(true)]
		public byte? TthaiThanhtoannoitru
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbLuotkham.Columns.TthaiThanhtoannoitru);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.TthaiThanhtoannoitru, value);
			}
		}

		// Token: 0x170009A7 RID: 2471
		// (get) Token: 0x060018FA RID: 6394 RVA: 0x00060BEC File Offset: 0x0005EDEC
		// (set) Token: 0x060018FB RID: 6395 RVA: 0x00060C09 File Offset: 0x0005EE09
		[Bindable(true)]
		[XmlAttribute("IdNhapvien")]
		public long? IdNhapvien
		{
			get
			{
				return base.GetColumnValue<long?>(KcbLuotkham.Columns.IdNhapvien);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.IdNhapvien, value);
			}
		}

		// Token: 0x170009A8 RID: 2472
		// (get) Token: 0x060018FC RID: 6396 RVA: 0x00060C20 File Offset: 0x0005EE20
		// (set) Token: 0x060018FD RID: 6397 RVA: 0x00060C3D File Offset: 0x0005EE3D
		[Bindable(true)]
		[XmlAttribute("NgayNhapvien")]
		public DateTime? NgayNhapvien
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbLuotkham.Columns.NgayNhapvien);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.NgayNhapvien, value);
			}
		}

		// Token: 0x170009A9 RID: 2473
		// (get) Token: 0x060018FE RID: 6398 RVA: 0x00060C54 File Offset: 0x0005EE54
		// (set) Token: 0x060018FF RID: 6399 RVA: 0x00060C71 File Offset: 0x0005EE71
		[XmlAttribute("NgayRavien")]
		[Bindable(true)]
		public DateTime? NgayRavien
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbLuotkham.Columns.NgayRavien);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.NgayRavien, value);
			}
		}

		// Token: 0x170009AA RID: 2474
		// (get) Token: 0x06001900 RID: 6400 RVA: 0x00060C88 File Offset: 0x0005EE88
		// (set) Token: 0x06001901 RID: 6401 RVA: 0x00060CA5 File Offset: 0x0005EEA5
		[Bindable(true)]
		[XmlAttribute("SoRavien")]
		public int? SoRavien
		{
			get
			{
				return base.GetColumnValue<int?>(KcbLuotkham.Columns.SoRavien);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.SoRavien, value);
			}
		}

		// Token: 0x170009AB RID: 2475
		// (get) Token: 0x06001902 RID: 6402 RVA: 0x00060CBC File Offset: 0x0005EEBC
		// (set) Token: 0x06001903 RID: 6403 RVA: 0x00060CD9 File Offset: 0x0005EED9
		[Bindable(true)]
		[XmlAttribute("MotaNhapvien")]
		public string MotaNhapvien
		{
			get
			{
				return base.GetColumnValue<string>(KcbLuotkham.Columns.MotaNhapvien);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.MotaNhapvien, value);
			}
		}

		// Token: 0x170009AC RID: 2476
		// (get) Token: 0x06001904 RID: 6404 RVA: 0x00060CEC File Offset: 0x0005EEEC
		// (set) Token: 0x06001905 RID: 6405 RVA: 0x00060D09 File Offset: 0x0005EF09
		[Bindable(true)]
		[XmlAttribute("IdRavien")]
		public long? IdRavien
		{
			get
			{
				return base.GetColumnValue<long?>(KcbLuotkham.Columns.IdRavien);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.IdRavien, value);
			}
		}

		// Token: 0x170009AD RID: 2477
		// (get) Token: 0x06001906 RID: 6406 RVA: 0x00060D20 File Offset: 0x0005EF20
		// (set) Token: 0x06001907 RID: 6407 RVA: 0x00060D3D File Offset: 0x0005EF3D
		[XmlAttribute("IdKhoanoitru")]
		[Bindable(true)]
		public short? IdKhoanoitru
		{
			get
			{
				return base.GetColumnValue<short?>(KcbLuotkham.Columns.IdKhoanoitru);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.IdKhoanoitru, value);
			}
		}

		// Token: 0x170009AE RID: 2478
		// (get) Token: 0x06001908 RID: 6408 RVA: 0x00060D54 File Offset: 0x0005EF54
		// (set) Token: 0x06001909 RID: 6409 RVA: 0x00060D71 File Offset: 0x0005EF71
		[XmlAttribute("IdBuong")]
		[Bindable(true)]
		public short? IdBuong
		{
			get
			{
				return base.GetColumnValue<short?>(KcbLuotkham.Columns.IdBuong);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.IdBuong, value);
			}
		}

		// Token: 0x170009AF RID: 2479
		// (get) Token: 0x0600190A RID: 6410 RVA: 0x00060D88 File Offset: 0x0005EF88
		// (set) Token: 0x0600190B RID: 6411 RVA: 0x00060DA5 File Offset: 0x0005EFA5
		[Bindable(true)]
		[XmlAttribute("IdGiuong")]
		public short? IdGiuong
		{
			get
			{
				return base.GetColumnValue<short?>(KcbLuotkham.Columns.IdGiuong);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.IdGiuong, value);
			}
		}

		// Token: 0x170009B0 RID: 2480
		// (get) Token: 0x0600190C RID: 6412 RVA: 0x00060DBC File Offset: 0x0005EFBC
		// (set) Token: 0x0600190D RID: 6413 RVA: 0x00060DD9 File Offset: 0x0005EFD9
		[Bindable(true)]
		[XmlAttribute("NgayKedon")]
		public DateTime? NgayKedon
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbLuotkham.Columns.NgayKedon);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.NgayKedon, value);
			}
		}

		// Token: 0x170009B1 RID: 2481
		// (get) Token: 0x0600190E RID: 6414 RVA: 0x00060DF0 File Offset: 0x0005EFF0
		// (set) Token: 0x0600190F RID: 6415 RVA: 0x00060E0D File Offset: 0x0005F00D
		[XmlAttribute("NgayNhanthuoc")]
		[Bindable(true)]
		public DateTime? NgayNhanthuoc
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbLuotkham.Columns.NgayNhanthuoc);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.NgayNhanthuoc, value);
			}
		}

		// Token: 0x170009B2 RID: 2482
		// (get) Token: 0x06001910 RID: 6416 RVA: 0x00060E24 File Offset: 0x0005F024
		// (set) Token: 0x06001911 RID: 6417 RVA: 0x00060E41 File Offset: 0x0005F041
		[Bindable(true)]
		[XmlAttribute("NgayNhanketquaCls")]
		public DateTime? NgayNhanketquaCls
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbLuotkham.Columns.NgayNhanketquaCls);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.NgayNhanketquaCls, value);
			}
		}

		// Token: 0x170009B3 RID: 2483
		// (get) Token: 0x06001912 RID: 6418 RVA: 0x00060E58 File Offset: 0x0005F058
		// (set) Token: 0x06001913 RID: 6419 RVA: 0x00060E75 File Offset: 0x0005F075
		[XmlAttribute("NoiGioithieu")]
		[Bindable(true)]
		public string NoiGioithieu
		{
			get
			{
				return base.GetColumnValue<string>(KcbLuotkham.Columns.NoiGioithieu);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.NoiGioithieu, value);
			}
		}

		// Token: 0x170009B4 RID: 2484
		// (get) Token: 0x06001914 RID: 6420 RVA: 0x00060E88 File Offset: 0x0005F088
		// (set) Token: 0x06001915 RID: 6421 RVA: 0x00060EA5 File Offset: 0x0005F0A5
		[Bindable(true)]
		[XmlAttribute("BoVien")]
		public byte? BoVien
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbLuotkham.Columns.BoVien);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.BoVien, value);
			}
		}

		// Token: 0x170009B5 RID: 2485
		// (get) Token: 0x06001916 RID: 6422 RVA: 0x00060EBC File Offset: 0x0005F0BC
		// (set) Token: 0x06001917 RID: 6423 RVA: 0x00060ED9 File Offset: 0x0005F0D9
		[XmlAttribute("Email")]
		[Bindable(true)]
		public string Email
		{
			get
			{
				return base.GetColumnValue<string>(KcbLuotkham.Columns.Email);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.Email, value);
			}
		}

		// Token: 0x170009B6 RID: 2486
		// (get) Token: 0x06001918 RID: 6424 RVA: 0x00060EEC File Offset: 0x0005F0EC
		// (set) Token: 0x06001919 RID: 6425 RVA: 0x00060F09 File Offset: 0x0005F109
		[Bindable(true)]
		[XmlAttribute("NhomBenhnhan")]
		public string NhomBenhnhan
		{
			get
			{
				return base.GetColumnValue<string>(KcbLuotkham.Columns.NhomBenhnhan);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.NhomBenhnhan, value);
			}
		}

		// Token: 0x170009B7 RID: 2487
		// (get) Token: 0x0600191A RID: 6426 RVA: 0x00060F1C File Offset: 0x0005F11C
		// (set) Token: 0x0600191B RID: 6427 RVA: 0x00060F39 File Offset: 0x0005F139
		[XmlAttribute("GiayBhyt")]
		[Bindable(true)]
		public byte? GiayBhyt
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbLuotkham.Columns.GiayBhyt);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.GiayBhyt, value);
			}
		}

		// Token: 0x170009B8 RID: 2488
		// (get) Token: 0x0600191C RID: 6428 RVA: 0x00060F50 File Offset: 0x0005F150
		// (set) Token: 0x0600191D RID: 6429 RVA: 0x00060F6D File Offset: 0x0005F16D
		[Bindable(true)]
		[XmlAttribute("MadtuongSinhsong")]
		public string MadtuongSinhsong
		{
			get
			{
				return base.GetColumnValue<string>(KcbLuotkham.Columns.MadtuongSinhsong);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.MadtuongSinhsong, value);
			}
		}

		// Token: 0x170009B9 RID: 2489
		// (get) Token: 0x0600191E RID: 6430 RVA: 0x00060F80 File Offset: 0x0005F180
		// (set) Token: 0x0600191F RID: 6431 RVA: 0x00060F9D File Offset: 0x0005F19D
		[Bindable(true)]
		[XmlAttribute("IpMaytao")]
		public string IpMaytao
		{
			get
			{
				return base.GetColumnValue<string>(KcbLuotkham.Columns.IpMaytao);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.IpMaytao, value);
			}
		}

		// Token: 0x170009BA RID: 2490
		// (get) Token: 0x06001920 RID: 6432 RVA: 0x00060FB0 File Offset: 0x0005F1B0
		// (set) Token: 0x06001921 RID: 6433 RVA: 0x00060FCD File Offset: 0x0005F1CD
		[XmlAttribute("IpMaysua")]
		[Bindable(true)]
		public string IpMaysua
		{
			get
			{
				return base.GetColumnValue<string>(KcbLuotkham.Columns.IpMaysua);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.IpMaysua, value);
			}
		}

		// Token: 0x170009BB RID: 2491
		// (get) Token: 0x06001922 RID: 6434 RVA: 0x00060FE0 File Offset: 0x0005F1E0
		// (set) Token: 0x06001923 RID: 6435 RVA: 0x00060FFD File Offset: 0x0005F1FD
		[XmlAttribute("TenMaytao")]
		[Bindable(true)]
		public string TenMaytao
		{
			get
			{
				return base.GetColumnValue<string>(KcbLuotkham.Columns.TenMaytao);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.TenMaytao, value);
			}
		}

		// Token: 0x170009BC RID: 2492
		// (get) Token: 0x06001924 RID: 6436 RVA: 0x00061010 File Offset: 0x0005F210
		// (set) Token: 0x06001925 RID: 6437 RVA: 0x0006102D File Offset: 0x0005F22D
		[Bindable(true)]
		[XmlAttribute("IdLichsuDoituongKcb")]
		public long? IdLichsuDoituongKcb
		{
			get
			{
				return base.GetColumnValue<long?>(KcbLuotkham.Columns.IdLichsuDoituongKcb);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.IdLichsuDoituongKcb, value);
			}
		}

		// Token: 0x170009BD RID: 2493
		// (get) Token: 0x06001926 RID: 6438 RVA: 0x00061044 File Offset: 0x0005F244
		// (set) Token: 0x06001927 RID: 6439 RVA: 0x00061061 File Offset: 0x0005F261
		[Bindable(true)]
		[XmlAttribute("TenMaysua")]
		public string TenMaysua
		{
			get
			{
				return base.GetColumnValue<string>(KcbLuotkham.Columns.TenMaysua);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.TenMaysua, value);
			}
		}

		// Token: 0x170009BE RID: 2494
		// (get) Token: 0x06001928 RID: 6440 RVA: 0x00061074 File Offset: 0x0005F274
		// (set) Token: 0x06001929 RID: 6441 RVA: 0x00061091 File Offset: 0x0005F291
		[Bindable(true)]
		[XmlAttribute("CachTao")]
		public byte? CachTao
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbLuotkham.Columns.CachTao);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.CachTao, value);
			}
		}

		// Token: 0x170009BF RID: 2495
		// (get) Token: 0x0600192A RID: 6442 RVA: 0x000610A8 File Offset: 0x0005F2A8
		// (set) Token: 0x0600192B RID: 6443 RVA: 0x000610C5 File Offset: 0x0005F2C5
		[XmlAttribute("KieuKham")]
		[Bindable(true)]
		public string KieuKham
		{
			get
			{
				return base.GetColumnValue<string>(KcbLuotkham.Columns.KieuKham);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.KieuKham, value);
			}
		}

		// Token: 0x170009C0 RID: 2496
		// (get) Token: 0x0600192C RID: 6444 RVA: 0x000610D8 File Offset: 0x0005F2D8
		// (set) Token: 0x0600192D RID: 6445 RVA: 0x000610F5 File Offset: 0x0005F2F5
		[XmlAttribute("TraKQPhongchuyenmon")]
		[Bindable(true)]
		public byte? TraKQPhongchuyenmon
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbLuotkham.Columns.TraKQPhongchuyenmon);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.TraKQPhongchuyenmon, value);
			}
		}

		// Token: 0x170009C1 RID: 2497
		// (get) Token: 0x0600192E RID: 6446 RVA: 0x0006110C File Offset: 0x0005F30C
		// (set) Token: 0x0600192F RID: 6447 RVA: 0x00061129 File Offset: 0x0005F329
		[Bindable(true)]
		[XmlAttribute("TraKQFax")]
		public byte? TraKQFax
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbLuotkham.Columns.TraKQFax);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.TraKQFax, value);
			}
		}

		// Token: 0x170009C2 RID: 2498
		// (get) Token: 0x06001930 RID: 6448 RVA: 0x00061140 File Offset: 0x0005F340
		// (set) Token: 0x06001931 RID: 6449 RVA: 0x0006115D File Offset: 0x0005F35D
		[Bindable(true)]
		[XmlAttribute("TraKQMail")]
		public byte? TraKQMail
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbLuotkham.Columns.TraKQMail);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.TraKQMail, value);
			}
		}

		// Token: 0x170009C3 RID: 2499
		// (get) Token: 0x06001932 RID: 6450 RVA: 0x00061174 File Offset: 0x0005F374
		// (set) Token: 0x06001933 RID: 6451 RVA: 0x00061191 File Offset: 0x0005F391
		[Bindable(true)]
		[XmlAttribute("TraKQEmail")]
		public byte? TraKQEmail
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbLuotkham.Columns.TraKQEmail);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.TraKQEmail, value);
			}
		}

		// Token: 0x170009C4 RID: 2500
		// (get) Token: 0x06001934 RID: 6452 RVA: 0x000611A8 File Offset: 0x0005F3A8
		// (set) Token: 0x06001935 RID: 6453 RVA: 0x000611C5 File Offset: 0x0005F3C5
		[XmlAttribute("SosanhQcvn")]
		[Bindable(true)]
		public byte? SosanhQcvn
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbLuotkham.Columns.SosanhQcvn);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.SosanhQcvn, value);
			}
		}

		// Token: 0x170009C5 RID: 2501
		// (get) Token: 0x06001936 RID: 6454 RVA: 0x000611DC File Offset: 0x0005F3DC
		// (set) Token: 0x06001937 RID: 6455 RVA: 0x000611F9 File Offset: 0x0005F3F9
		[XmlAttribute("MotaThem")]
		[Bindable(true)]
		public string MotaThem
		{
			get
			{
				return base.GetColumnValue<string>(KcbLuotkham.Columns.MotaThem);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.MotaThem, value);
			}
		}

		// Token: 0x170009C6 RID: 2502
		// (get) Token: 0x06001938 RID: 6456 RVA: 0x0006120C File Offset: 0x0005F40C
		// (set) Token: 0x06001939 RID: 6457 RVA: 0x00061229 File Offset: 0x0005F429
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
		public DateTime NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime>(KcbLuotkham.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.NgayTao, value);
			}
		}

		// Token: 0x170009C7 RID: 2503
		// (get) Token: 0x0600193A RID: 6458 RVA: 0x00061240 File Offset: 0x0005F440
		// (set) Token: 0x0600193B RID: 6459 RVA: 0x0006125D File Offset: 0x0005F45D
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(KcbLuotkham.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.NguoiTao, value);
			}
		}

		// Token: 0x170009C8 RID: 2504
		// (get) Token: 0x0600193C RID: 6460 RVA: 0x00061270 File Offset: 0x0005F470
		// (set) Token: 0x0600193D RID: 6461 RVA: 0x0006128D File Offset: 0x0005F48D
		[XmlAttribute("NgaySua")]
		[Bindable(true)]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbLuotkham.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.NgaySua, value);
			}
		}

		// Token: 0x170009C9 RID: 2505
		// (get) Token: 0x0600193E RID: 6462 RVA: 0x000612A4 File Offset: 0x0005F4A4
		// (set) Token: 0x0600193F RID: 6463 RVA: 0x000612C1 File Offset: 0x0005F4C1
		[Bindable(true)]
		[XmlAttribute("NguoiSua")]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(KcbLuotkham.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.NguoiSua, value);
			}
		}

		// Token: 0x170009CA RID: 2506
		// (get) Token: 0x06001940 RID: 6464 RVA: 0x000612D4 File Offset: 0x0005F4D4
		// (set) Token: 0x06001941 RID: 6465 RVA: 0x000612F1 File Offset: 0x0005F4F1
		[XmlAttribute("LastActionName")]
		[Bindable(true)]
		public string LastActionName
		{
			get
			{
				return base.GetColumnValue<string>(KcbLuotkham.Columns.LastActionName);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.LastActionName, value);
			}
		}

		// Token: 0x06001942 RID: 6466 RVA: 0x00061304 File Offset: 0x0005F504
		public static void Insert(string varMaLuotkham, long varIdBenhnhan, DateTime varNgayTiepdon, string varNguoiTiepdon, int varTuoi, byte varLoaiTuoi, short varIdDoituongKcb, string varMadoituongGia, string varMaDoituongKcb, byte? varIdLoaidoituongKcb, decimal? varPtramBhytGoc, decimal? varPtramBhyt, string varMatheBhyt, DateTime? varNgaybatdauBhyt, DateTime? varNgayketthucBhyt, string varNoicapBhyt, string varMaNoicapBhyt, string varMaDoituongBhyt, int? varMaQuyenloi, string varNoiDongtrusoKcbbd, string varMaKcbbd, byte? varDungTuyen, string varCmt, DateTime? varNgayThanhtoan, decimal? varLuongCoban, int? varTrangthaiCapcuu, string varTrieuChung, string varChanDoan, string varKetLuan, string varHuongDieutri, string varMabenhChinh, string varMabenhPhu, byte varHienthiBaocao, string varSoBenhAn, int? varSongayDieutri, short? varIdKhoatiepnhan, short? varSolanKham, int? varSttKham, byte? varNoitru, string varMaKhoaThuchien, string varChandoanKemtheo, string varNguoiKetthuc, DateTime? varNgayKetthuc, string varLydoKetthuc, string varDiaChi, string varDiachiBhyt, short? varIdBenhvienDen, short? varIdBenhvienDi, byte? varTthaiChuyenden, byte? varTthaiChuyendi, short? varIdBacsiChuyenvien, byte? varTrangthaiNgoaitru, byte varTrangthaiNoitru, byte varLocked, byte? varTthaiThopNoitru, byte? varTthaiThanhtoannoitru, long? varIdNhapvien, DateTime? varNgayNhapvien, DateTime? varNgayRavien, int? varSoRavien, string varMotaNhapvien, long? varIdRavien, short? varIdKhoanoitru, short? varIdBuong, short? varIdGiuong, DateTime? varNgayKedon, DateTime? varNgayNhanthuoc, DateTime? varNgayNhanketquaCls, string varNoiGioithieu, byte? varBoVien, string varEmail, string varNhomBenhnhan, byte? varGiayBhyt, string varMadtuongSinhsong, string varIpMaytao, string varIpMaysua, string varTenMaytao, long? varIdLichsuDoituongKcb, string varTenMaysua, byte? varCachTao, string varKieuKham, byte? varTraKQPhongchuyenmon, byte? varTraKQFax, byte? varTraKQMail, byte? varTraKQEmail, byte? varSosanhQcvn, string varMotaThem, DateTime varNgayTao, string varNguoiTao, DateTime? varNgaySua, string varNguoiSua, string varLastActionName)
		{
			KcbLuotkham kcbLuotkham = new KcbLuotkham();
			kcbLuotkham.MaLuotkham = varMaLuotkham;
			kcbLuotkham.IdBenhnhan = varIdBenhnhan;
			kcbLuotkham.NgayTiepdon = varNgayTiepdon;
			kcbLuotkham.NguoiTiepdon = varNguoiTiepdon;
			kcbLuotkham.Tuoi = varTuoi;
			kcbLuotkham.LoaiTuoi = varLoaiTuoi;
			kcbLuotkham.IdDoituongKcb = varIdDoituongKcb;
			kcbLuotkham.MadoituongGia = varMadoituongGia;
			kcbLuotkham.MaDoituongKcb = varMaDoituongKcb;
			kcbLuotkham.IdLoaidoituongKcb = varIdLoaidoituongKcb;
			kcbLuotkham.PtramBhytGoc = varPtramBhytGoc;
			kcbLuotkham.PtramBhyt = varPtramBhyt;
			kcbLuotkham.MatheBhyt = varMatheBhyt;
			kcbLuotkham.NgaybatdauBhyt = varNgaybatdauBhyt;
			kcbLuotkham.NgayketthucBhyt = varNgayketthucBhyt;
			kcbLuotkham.NoicapBhyt = varNoicapBhyt;
			kcbLuotkham.MaNoicapBhyt = varMaNoicapBhyt;
			kcbLuotkham.MaDoituongBhyt = varMaDoituongBhyt;
			kcbLuotkham.MaQuyenloi = varMaQuyenloi;
			kcbLuotkham.NoiDongtrusoKcbbd = varNoiDongtrusoKcbbd;
			kcbLuotkham.MaKcbbd = varMaKcbbd;
			kcbLuotkham.DungTuyen = varDungTuyen;
			kcbLuotkham.Cmt = varCmt;
			kcbLuotkham.NgayThanhtoan = varNgayThanhtoan;
			kcbLuotkham.LuongCoban = varLuongCoban;
			kcbLuotkham.TrangthaiCapcuu = varTrangthaiCapcuu;
			kcbLuotkham.TrieuChung = varTrieuChung;
			kcbLuotkham.ChanDoan = varChanDoan;
			kcbLuotkham.KetLuan = varKetLuan;
			kcbLuotkham.HuongDieutri = varHuongDieutri;
			kcbLuotkham.MabenhChinh = varMabenhChinh;
			kcbLuotkham.MabenhPhu = varMabenhPhu;
			kcbLuotkham.HienthiBaocao = varHienthiBaocao;
			kcbLuotkham.SoBenhAn = varSoBenhAn;
			kcbLuotkham.SongayDieutri = varSongayDieutri;
			kcbLuotkham.IdKhoatiepnhan = varIdKhoatiepnhan;
			kcbLuotkham.SolanKham = varSolanKham;
			kcbLuotkham.SttKham = varSttKham;
			kcbLuotkham.Noitru = varNoitru;
			kcbLuotkham.MaKhoaThuchien = varMaKhoaThuchien;
			kcbLuotkham.ChandoanKemtheo = varChandoanKemtheo;
			kcbLuotkham.NguoiKetthuc = varNguoiKetthuc;
			kcbLuotkham.NgayKetthuc = varNgayKetthuc;
			kcbLuotkham.LydoKetthuc = varLydoKetthuc;
			kcbLuotkham.DiaChi = varDiaChi;
			kcbLuotkham.DiachiBhyt = varDiachiBhyt;
			kcbLuotkham.IdBenhvienDen = varIdBenhvienDen;
			kcbLuotkham.IdBenhvienDi = varIdBenhvienDi;
			kcbLuotkham.TthaiChuyenden = varTthaiChuyenden;
			kcbLuotkham.TthaiChuyendi = varTthaiChuyendi;
			kcbLuotkham.IdBacsiChuyenvien = varIdBacsiChuyenvien;
			kcbLuotkham.TrangthaiNgoaitru = varTrangthaiNgoaitru;
			kcbLuotkham.TrangthaiNoitru = varTrangthaiNoitru;
			kcbLuotkham.Locked = varLocked;
			kcbLuotkham.TthaiThopNoitru = varTthaiThopNoitru;
			kcbLuotkham.TthaiThanhtoannoitru = varTthaiThanhtoannoitru;
			kcbLuotkham.IdNhapvien = varIdNhapvien;
			kcbLuotkham.NgayNhapvien = varNgayNhapvien;
			kcbLuotkham.NgayRavien = varNgayRavien;
			kcbLuotkham.SoRavien = varSoRavien;
			kcbLuotkham.MotaNhapvien = varMotaNhapvien;
			kcbLuotkham.IdRavien = varIdRavien;
			kcbLuotkham.IdKhoanoitru = varIdKhoanoitru;
			kcbLuotkham.IdBuong = varIdBuong;
			kcbLuotkham.IdGiuong = varIdGiuong;
			kcbLuotkham.NgayKedon = varNgayKedon;
			kcbLuotkham.NgayNhanthuoc = varNgayNhanthuoc;
			kcbLuotkham.NgayNhanketquaCls = varNgayNhanketquaCls;
			kcbLuotkham.NoiGioithieu = varNoiGioithieu;
			kcbLuotkham.BoVien = varBoVien;
			kcbLuotkham.Email = varEmail;
			kcbLuotkham.NhomBenhnhan = varNhomBenhnhan;
			kcbLuotkham.GiayBhyt = varGiayBhyt;
			kcbLuotkham.MadtuongSinhsong = varMadtuongSinhsong;
			kcbLuotkham.IpMaytao = varIpMaytao;
			kcbLuotkham.IpMaysua = varIpMaysua;
			kcbLuotkham.TenMaytao = varTenMaytao;
			kcbLuotkham.IdLichsuDoituongKcb = varIdLichsuDoituongKcb;
			kcbLuotkham.TenMaysua = varTenMaysua;
			kcbLuotkham.CachTao = varCachTao;
			kcbLuotkham.KieuKham = varKieuKham;
			kcbLuotkham.TraKQPhongchuyenmon = varTraKQPhongchuyenmon;
			kcbLuotkham.TraKQFax = varTraKQFax;
			kcbLuotkham.TraKQMail = varTraKQMail;
			kcbLuotkham.TraKQEmail = varTraKQEmail;
			kcbLuotkham.SosanhQcvn = varSosanhQcvn;
			kcbLuotkham.MotaThem = varMotaThem;
			kcbLuotkham.NgayTao = varNgayTao;
			kcbLuotkham.NguoiTao = varNguoiTao;
			kcbLuotkham.NgaySua = varNgaySua;
			kcbLuotkham.NguoiSua = varNguoiSua;
			kcbLuotkham.LastActionName = varLastActionName;
			if (HttpContext.Current != null)
			{
				kcbLuotkham.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbLuotkham.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06001943 RID: 6467 RVA: 0x00061690 File Offset: 0x0005F890
		public static void Update(string varMaLuotkham, long varIdBenhnhan, DateTime varNgayTiepdon, string varNguoiTiepdon, int varTuoi, byte varLoaiTuoi, short varIdDoituongKcb, string varMadoituongGia, string varMaDoituongKcb, byte? varIdLoaidoituongKcb, decimal? varPtramBhytGoc, decimal? varPtramBhyt, string varMatheBhyt, DateTime? varNgaybatdauBhyt, DateTime? varNgayketthucBhyt, string varNoicapBhyt, string varMaNoicapBhyt, string varMaDoituongBhyt, int? varMaQuyenloi, string varNoiDongtrusoKcbbd, string varMaKcbbd, byte? varDungTuyen, string varCmt, DateTime? varNgayThanhtoan, decimal? varLuongCoban, int? varTrangthaiCapcuu, string varTrieuChung, string varChanDoan, string varKetLuan, string varHuongDieutri, string varMabenhChinh, string varMabenhPhu, byte varHienthiBaocao, string varSoBenhAn, int? varSongayDieutri, short? varIdKhoatiepnhan, short? varSolanKham, int? varSttKham, byte? varNoitru, string varMaKhoaThuchien, string varChandoanKemtheo, string varNguoiKetthuc, DateTime? varNgayKetthuc, string varLydoKetthuc, string varDiaChi, string varDiachiBhyt, short? varIdBenhvienDen, short? varIdBenhvienDi, byte? varTthaiChuyenden, byte? varTthaiChuyendi, short? varIdBacsiChuyenvien, byte? varTrangthaiNgoaitru, byte varTrangthaiNoitru, byte varLocked, byte? varTthaiThopNoitru, byte? varTthaiThanhtoannoitru, long? varIdNhapvien, DateTime? varNgayNhapvien, DateTime? varNgayRavien, int? varSoRavien, string varMotaNhapvien, long? varIdRavien, short? varIdKhoanoitru, short? varIdBuong, short? varIdGiuong, DateTime? varNgayKedon, DateTime? varNgayNhanthuoc, DateTime? varNgayNhanketquaCls, string varNoiGioithieu, byte? varBoVien, string varEmail, string varNhomBenhnhan, byte? varGiayBhyt, string varMadtuongSinhsong, string varIpMaytao, string varIpMaysua, string varTenMaytao, long? varIdLichsuDoituongKcb, string varTenMaysua, byte? varCachTao, string varKieuKham, byte? varTraKQPhongchuyenmon, byte? varTraKQFax, byte? varTraKQMail, byte? varTraKQEmail, byte? varSosanhQcvn, string varMotaThem, DateTime varNgayTao, string varNguoiTao, DateTime? varNgaySua, string varNguoiSua, string varLastActionName)
		{
			KcbLuotkham kcbLuotkham = new KcbLuotkham();
			kcbLuotkham.MaLuotkham = varMaLuotkham;
			kcbLuotkham.IdBenhnhan = varIdBenhnhan;
			kcbLuotkham.NgayTiepdon = varNgayTiepdon;
			kcbLuotkham.NguoiTiepdon = varNguoiTiepdon;
			kcbLuotkham.Tuoi = varTuoi;
			kcbLuotkham.LoaiTuoi = varLoaiTuoi;
			kcbLuotkham.IdDoituongKcb = varIdDoituongKcb;
			kcbLuotkham.MadoituongGia = varMadoituongGia;
			kcbLuotkham.MaDoituongKcb = varMaDoituongKcb;
			kcbLuotkham.IdLoaidoituongKcb = varIdLoaidoituongKcb;
			kcbLuotkham.PtramBhytGoc = varPtramBhytGoc;
			kcbLuotkham.PtramBhyt = varPtramBhyt;
			kcbLuotkham.MatheBhyt = varMatheBhyt;
			kcbLuotkham.NgaybatdauBhyt = varNgaybatdauBhyt;
			kcbLuotkham.NgayketthucBhyt = varNgayketthucBhyt;
			kcbLuotkham.NoicapBhyt = varNoicapBhyt;
			kcbLuotkham.MaNoicapBhyt = varMaNoicapBhyt;
			kcbLuotkham.MaDoituongBhyt = varMaDoituongBhyt;
			kcbLuotkham.MaQuyenloi = varMaQuyenloi;
			kcbLuotkham.NoiDongtrusoKcbbd = varNoiDongtrusoKcbbd;
			kcbLuotkham.MaKcbbd = varMaKcbbd;
			kcbLuotkham.DungTuyen = varDungTuyen;
			kcbLuotkham.Cmt = varCmt;
			kcbLuotkham.NgayThanhtoan = varNgayThanhtoan;
			kcbLuotkham.LuongCoban = varLuongCoban;
			kcbLuotkham.TrangthaiCapcuu = varTrangthaiCapcuu;
			kcbLuotkham.TrieuChung = varTrieuChung;
			kcbLuotkham.ChanDoan = varChanDoan;
			kcbLuotkham.KetLuan = varKetLuan;
			kcbLuotkham.HuongDieutri = varHuongDieutri;
			kcbLuotkham.MabenhChinh = varMabenhChinh;
			kcbLuotkham.MabenhPhu = varMabenhPhu;
			kcbLuotkham.HienthiBaocao = varHienthiBaocao;
			kcbLuotkham.SoBenhAn = varSoBenhAn;
			kcbLuotkham.SongayDieutri = varSongayDieutri;
			kcbLuotkham.IdKhoatiepnhan = varIdKhoatiepnhan;
			kcbLuotkham.SolanKham = varSolanKham;
			kcbLuotkham.SttKham = varSttKham;
			kcbLuotkham.Noitru = varNoitru;
			kcbLuotkham.MaKhoaThuchien = varMaKhoaThuchien;
			kcbLuotkham.ChandoanKemtheo = varChandoanKemtheo;
			kcbLuotkham.NguoiKetthuc = varNguoiKetthuc;
			kcbLuotkham.NgayKetthuc = varNgayKetthuc;
			kcbLuotkham.LydoKetthuc = varLydoKetthuc;
			kcbLuotkham.DiaChi = varDiaChi;
			kcbLuotkham.DiachiBhyt = varDiachiBhyt;
			kcbLuotkham.IdBenhvienDen = varIdBenhvienDen;
			kcbLuotkham.IdBenhvienDi = varIdBenhvienDi;
			kcbLuotkham.TthaiChuyenden = varTthaiChuyenden;
			kcbLuotkham.TthaiChuyendi = varTthaiChuyendi;
			kcbLuotkham.IdBacsiChuyenvien = varIdBacsiChuyenvien;
			kcbLuotkham.TrangthaiNgoaitru = varTrangthaiNgoaitru;
			kcbLuotkham.TrangthaiNoitru = varTrangthaiNoitru;
			kcbLuotkham.Locked = varLocked;
			kcbLuotkham.TthaiThopNoitru = varTthaiThopNoitru;
			kcbLuotkham.TthaiThanhtoannoitru = varTthaiThanhtoannoitru;
			kcbLuotkham.IdNhapvien = varIdNhapvien;
			kcbLuotkham.NgayNhapvien = varNgayNhapvien;
			kcbLuotkham.NgayRavien = varNgayRavien;
			kcbLuotkham.SoRavien = varSoRavien;
			kcbLuotkham.MotaNhapvien = varMotaNhapvien;
			kcbLuotkham.IdRavien = varIdRavien;
			kcbLuotkham.IdKhoanoitru = varIdKhoanoitru;
			kcbLuotkham.IdBuong = varIdBuong;
			kcbLuotkham.IdGiuong = varIdGiuong;
			kcbLuotkham.NgayKedon = varNgayKedon;
			kcbLuotkham.NgayNhanthuoc = varNgayNhanthuoc;
			kcbLuotkham.NgayNhanketquaCls = varNgayNhanketquaCls;
			kcbLuotkham.NoiGioithieu = varNoiGioithieu;
			kcbLuotkham.BoVien = varBoVien;
			kcbLuotkham.Email = varEmail;
			kcbLuotkham.NhomBenhnhan = varNhomBenhnhan;
			kcbLuotkham.GiayBhyt = varGiayBhyt;
			kcbLuotkham.MadtuongSinhsong = varMadtuongSinhsong;
			kcbLuotkham.IpMaytao = varIpMaytao;
			kcbLuotkham.IpMaysua = varIpMaysua;
			kcbLuotkham.TenMaytao = varTenMaytao;
			kcbLuotkham.IdLichsuDoituongKcb = varIdLichsuDoituongKcb;
			kcbLuotkham.TenMaysua = varTenMaysua;
			kcbLuotkham.CachTao = varCachTao;
			kcbLuotkham.KieuKham = varKieuKham;
			kcbLuotkham.TraKQPhongchuyenmon = varTraKQPhongchuyenmon;
			kcbLuotkham.TraKQFax = varTraKQFax;
			kcbLuotkham.TraKQMail = varTraKQMail;
			kcbLuotkham.TraKQEmail = varTraKQEmail;
			kcbLuotkham.SosanhQcvn = varSosanhQcvn;
			kcbLuotkham.MotaThem = varMotaThem;
			kcbLuotkham.NgayTao = varNgayTao;
			kcbLuotkham.NguoiTao = varNguoiTao;
			kcbLuotkham.NgaySua = varNgaySua;
			kcbLuotkham.NguoiSua = varNguoiSua;
			kcbLuotkham.LastActionName = varLastActionName;
			kcbLuotkham.IsNew = false;
			if (HttpContext.Current != null)
			{
				kcbLuotkham.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbLuotkham.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x170009CB RID: 2507
		// (get) Token: 0x06001944 RID: 6468 RVA: 0x00061A24 File Offset: 0x0005FC24
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[0];
			}
		}

		// Token: 0x170009CC RID: 2508
		// (get) Token: 0x06001945 RID: 6469 RVA: 0x00061A48 File Offset: 0x0005FC48
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[1];
			}
		}

		// Token: 0x170009CD RID: 2509
		// (get) Token: 0x06001946 RID: 6470 RVA: 0x00061A6C File Offset: 0x0005FC6C
		public static TableSchema.TableColumn NgayTiepdonColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[2];
			}
		}

		// Token: 0x170009CE RID: 2510
		// (get) Token: 0x06001947 RID: 6471 RVA: 0x00061A90 File Offset: 0x0005FC90
		public static TableSchema.TableColumn NguoiTiepdonColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[3];
			}
		}

		// Token: 0x170009CF RID: 2511
		// (get) Token: 0x06001948 RID: 6472 RVA: 0x00061AB4 File Offset: 0x0005FCB4
		public static TableSchema.TableColumn TuoiColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[4];
			}
		}

		// Token: 0x170009D0 RID: 2512
		// (get) Token: 0x06001949 RID: 6473 RVA: 0x00061AD8 File Offset: 0x0005FCD8
		public static TableSchema.TableColumn LoaiTuoiColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[5];
			}
		}

		// Token: 0x170009D1 RID: 2513
		// (get) Token: 0x0600194A RID: 6474 RVA: 0x00061AFC File Offset: 0x0005FCFC
		public static TableSchema.TableColumn IdDoituongKcbColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[6];
			}
		}

		// Token: 0x170009D2 RID: 2514
		// (get) Token: 0x0600194B RID: 6475 RVA: 0x00061B20 File Offset: 0x0005FD20
		public static TableSchema.TableColumn MadoituongGiaColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[7];
			}
		}

		// Token: 0x170009D3 RID: 2515
		// (get) Token: 0x0600194C RID: 6476 RVA: 0x00061B44 File Offset: 0x0005FD44
		public static TableSchema.TableColumn MaDoituongKcbColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[8];
			}
		}

		// Token: 0x170009D4 RID: 2516
		// (get) Token: 0x0600194D RID: 6477 RVA: 0x00061B68 File Offset: 0x0005FD68
		public static TableSchema.TableColumn IdLoaidoituongKcbColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[9];
			}
		}

		// Token: 0x170009D5 RID: 2517
		// (get) Token: 0x0600194E RID: 6478 RVA: 0x00061B8C File Offset: 0x0005FD8C
		public static TableSchema.TableColumn PtramBhytGocColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[10];
			}
		}

		// Token: 0x170009D6 RID: 2518
		// (get) Token: 0x0600194F RID: 6479 RVA: 0x00061BB0 File Offset: 0x0005FDB0
		public static TableSchema.TableColumn PtramBhytColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[11];
			}
		}

		// Token: 0x170009D7 RID: 2519
		// (get) Token: 0x06001950 RID: 6480 RVA: 0x00061BD4 File Offset: 0x0005FDD4
		public static TableSchema.TableColumn MatheBhytColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[12];
			}
		}

		// Token: 0x170009D8 RID: 2520
		// (get) Token: 0x06001951 RID: 6481 RVA: 0x00061BF8 File Offset: 0x0005FDF8
		public static TableSchema.TableColumn NgaybatdauBhytColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[13];
			}
		}

		// Token: 0x170009D9 RID: 2521
		// (get) Token: 0x06001952 RID: 6482 RVA: 0x00061C1C File Offset: 0x0005FE1C
		public static TableSchema.TableColumn NgayketthucBhytColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[14];
			}
		}

		// Token: 0x170009DA RID: 2522
		// (get) Token: 0x06001953 RID: 6483 RVA: 0x00061C40 File Offset: 0x0005FE40
		public static TableSchema.TableColumn NoicapBhytColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[15];
			}
		}

		// Token: 0x170009DB RID: 2523
		// (get) Token: 0x06001954 RID: 6484 RVA: 0x00061C64 File Offset: 0x0005FE64
		public static TableSchema.TableColumn MaNoicapBhytColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[16];
			}
		}

		// Token: 0x170009DC RID: 2524
		// (get) Token: 0x06001955 RID: 6485 RVA: 0x00061C88 File Offset: 0x0005FE88
		public static TableSchema.TableColumn MaDoituongBhytColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[17];
			}
		}

		// Token: 0x170009DD RID: 2525
		// (get) Token: 0x06001956 RID: 6486 RVA: 0x00061CAC File Offset: 0x0005FEAC
		public static TableSchema.TableColumn MaQuyenloiColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[18];
			}
		}

		// Token: 0x170009DE RID: 2526
		// (get) Token: 0x06001957 RID: 6487 RVA: 0x00061CD0 File Offset: 0x0005FED0
		public static TableSchema.TableColumn NoiDongtrusoKcbbdColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[19];
			}
		}

		// Token: 0x170009DF RID: 2527
		// (get) Token: 0x06001958 RID: 6488 RVA: 0x00061CF4 File Offset: 0x0005FEF4
		public static TableSchema.TableColumn MaKcbbdColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[20];
			}
		}

		// Token: 0x170009E0 RID: 2528
		// (get) Token: 0x06001959 RID: 6489 RVA: 0x00061D18 File Offset: 0x0005FF18
		public static TableSchema.TableColumn DungTuyenColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[21];
			}
		}

		// Token: 0x170009E1 RID: 2529
		// (get) Token: 0x0600195A RID: 6490 RVA: 0x00061D3C File Offset: 0x0005FF3C
		public static TableSchema.TableColumn CmtColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[22];
			}
		}

		// Token: 0x170009E2 RID: 2530
		// (get) Token: 0x0600195B RID: 6491 RVA: 0x00061D60 File Offset: 0x0005FF60
		public static TableSchema.TableColumn NgayThanhtoanColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[23];
			}
		}

		// Token: 0x170009E3 RID: 2531
		// (get) Token: 0x0600195C RID: 6492 RVA: 0x00061D84 File Offset: 0x0005FF84
		public static TableSchema.TableColumn LuongCobanColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[24];
			}
		}

		// Token: 0x170009E4 RID: 2532
		// (get) Token: 0x0600195D RID: 6493 RVA: 0x00061DA8 File Offset: 0x0005FFA8
		public static TableSchema.TableColumn TrangthaiCapcuuColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[25];
			}
		}

		// Token: 0x170009E5 RID: 2533
		// (get) Token: 0x0600195E RID: 6494 RVA: 0x00061DCC File Offset: 0x0005FFCC
		public static TableSchema.TableColumn TrieuChungColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[26];
			}
		}

		// Token: 0x170009E6 RID: 2534
		// (get) Token: 0x0600195F RID: 6495 RVA: 0x00061DF0 File Offset: 0x0005FFF0
		public static TableSchema.TableColumn ChanDoanColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[27];
			}
		}

		// Token: 0x170009E7 RID: 2535
		// (get) Token: 0x06001960 RID: 6496 RVA: 0x00061E14 File Offset: 0x00060014
		public static TableSchema.TableColumn KetLuanColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[28];
			}
		}

		// Token: 0x170009E8 RID: 2536
		// (get) Token: 0x06001961 RID: 6497 RVA: 0x00061E38 File Offset: 0x00060038
		public static TableSchema.TableColumn HuongDieutriColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[29];
			}
		}

		// Token: 0x170009E9 RID: 2537
		// (get) Token: 0x06001962 RID: 6498 RVA: 0x00061E5C File Offset: 0x0006005C
		public static TableSchema.TableColumn MabenhChinhColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[30];
			}
		}

		// Token: 0x170009EA RID: 2538
		// (get) Token: 0x06001963 RID: 6499 RVA: 0x00061E80 File Offset: 0x00060080
		public static TableSchema.TableColumn MabenhPhuColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[31];
			}
		}

		// Token: 0x170009EB RID: 2539
		// (get) Token: 0x06001964 RID: 6500 RVA: 0x00061EA4 File Offset: 0x000600A4
		public static TableSchema.TableColumn HienthiBaocaoColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[32];
			}
		}

		// Token: 0x170009EC RID: 2540
		// (get) Token: 0x06001965 RID: 6501 RVA: 0x00061EC8 File Offset: 0x000600C8
		public static TableSchema.TableColumn SoBenhAnColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[33];
			}
		}

		// Token: 0x170009ED RID: 2541
		// (get) Token: 0x06001966 RID: 6502 RVA: 0x00061EEC File Offset: 0x000600EC
		public static TableSchema.TableColumn SongayDieutriColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[34];
			}
		}

		// Token: 0x170009EE RID: 2542
		// (get) Token: 0x06001967 RID: 6503 RVA: 0x00061F10 File Offset: 0x00060110
		public static TableSchema.TableColumn IdKhoatiepnhanColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[35];
			}
		}

		// Token: 0x170009EF RID: 2543
		// (get) Token: 0x06001968 RID: 6504 RVA: 0x00061F34 File Offset: 0x00060134
		public static TableSchema.TableColumn SolanKhamColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[36];
			}
		}

		// Token: 0x170009F0 RID: 2544
		// (get) Token: 0x06001969 RID: 6505 RVA: 0x00061F58 File Offset: 0x00060158
		public static TableSchema.TableColumn SttKhamColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[37];
			}
		}

		// Token: 0x170009F1 RID: 2545
		// (get) Token: 0x0600196A RID: 6506 RVA: 0x00061F7C File Offset: 0x0006017C
		public static TableSchema.TableColumn NoitruColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[38];
			}
		}

		// Token: 0x170009F2 RID: 2546
		// (get) Token: 0x0600196B RID: 6507 RVA: 0x00061FA0 File Offset: 0x000601A0
		public static TableSchema.TableColumn MaKhoaThuchienColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[39];
			}
		}

		// Token: 0x170009F3 RID: 2547
		// (get) Token: 0x0600196C RID: 6508 RVA: 0x00061FC4 File Offset: 0x000601C4
		public static TableSchema.TableColumn ChandoanKemtheoColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[40];
			}
		}

		// Token: 0x170009F4 RID: 2548
		// (get) Token: 0x0600196D RID: 6509 RVA: 0x00061FE8 File Offset: 0x000601E8
		public static TableSchema.TableColumn NguoiKetthucColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[41];
			}
		}

		// Token: 0x170009F5 RID: 2549
		// (get) Token: 0x0600196E RID: 6510 RVA: 0x0006200C File Offset: 0x0006020C
		public static TableSchema.TableColumn NgayKetthucColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[42];
			}
		}

		// Token: 0x170009F6 RID: 2550
		// (get) Token: 0x0600196F RID: 6511 RVA: 0x00062030 File Offset: 0x00060230
		public static TableSchema.TableColumn LydoKetthucColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[43];
			}
		}

		// Token: 0x170009F7 RID: 2551
		// (get) Token: 0x06001970 RID: 6512 RVA: 0x00062054 File Offset: 0x00060254
		public static TableSchema.TableColumn DiaChiColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[44];
			}
		}

		// Token: 0x170009F8 RID: 2552
		// (get) Token: 0x06001971 RID: 6513 RVA: 0x00062078 File Offset: 0x00060278
		public static TableSchema.TableColumn DiachiBhytColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[45];
			}
		}

		// Token: 0x170009F9 RID: 2553
		// (get) Token: 0x06001972 RID: 6514 RVA: 0x0006209C File Offset: 0x0006029C
		public static TableSchema.TableColumn IdBenhvienDenColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[46];
			}
		}

		// Token: 0x170009FA RID: 2554
		// (get) Token: 0x06001973 RID: 6515 RVA: 0x000620C0 File Offset: 0x000602C0
		public static TableSchema.TableColumn IdBenhvienDiColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[47];
			}
		}

		// Token: 0x170009FB RID: 2555
		// (get) Token: 0x06001974 RID: 6516 RVA: 0x000620E4 File Offset: 0x000602E4
		public static TableSchema.TableColumn TthaiChuyendenColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[48];
			}
		}

		// Token: 0x170009FC RID: 2556
		// (get) Token: 0x06001975 RID: 6517 RVA: 0x00062108 File Offset: 0x00060308
		public static TableSchema.TableColumn TthaiChuyendiColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[49];
			}
		}

		// Token: 0x170009FD RID: 2557
		// (get) Token: 0x06001976 RID: 6518 RVA: 0x0006212C File Offset: 0x0006032C
		public static TableSchema.TableColumn IdBacsiChuyenvienColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[50];
			}
		}

		// Token: 0x170009FE RID: 2558
		// (get) Token: 0x06001977 RID: 6519 RVA: 0x00062150 File Offset: 0x00060350
		public static TableSchema.TableColumn TrangthaiNgoaitruColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[51];
			}
		}

		// Token: 0x170009FF RID: 2559
		// (get) Token: 0x06001978 RID: 6520 RVA: 0x00062174 File Offset: 0x00060374
		public static TableSchema.TableColumn TrangthaiNoitruColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[52];
			}
		}

		// Token: 0x17000A00 RID: 2560
		// (get) Token: 0x06001979 RID: 6521 RVA: 0x00062198 File Offset: 0x00060398
		public static TableSchema.TableColumn LockedColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[53];
			}
		}

		// Token: 0x17000A01 RID: 2561
		// (get) Token: 0x0600197A RID: 6522 RVA: 0x000621BC File Offset: 0x000603BC
		public static TableSchema.TableColumn TthaiThopNoitruColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[54];
			}
		}

		// Token: 0x17000A02 RID: 2562
		// (get) Token: 0x0600197B RID: 6523 RVA: 0x000621E0 File Offset: 0x000603E0
		public static TableSchema.TableColumn TthaiThanhtoannoitruColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[55];
			}
		}

		// Token: 0x17000A03 RID: 2563
		// (get) Token: 0x0600197C RID: 6524 RVA: 0x00062204 File Offset: 0x00060404
		public static TableSchema.TableColumn IdNhapvienColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[56];
			}
		}

		// Token: 0x17000A04 RID: 2564
		// (get) Token: 0x0600197D RID: 6525 RVA: 0x00062228 File Offset: 0x00060428
		public static TableSchema.TableColumn NgayNhapvienColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[57];
			}
		}

		// Token: 0x17000A05 RID: 2565
		// (get) Token: 0x0600197E RID: 6526 RVA: 0x0006224C File Offset: 0x0006044C
		public static TableSchema.TableColumn NgayRavienColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[58];
			}
		}

		// Token: 0x17000A06 RID: 2566
		// (get) Token: 0x0600197F RID: 6527 RVA: 0x00062270 File Offset: 0x00060470
		public static TableSchema.TableColumn SoRavienColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[59];
			}
		}

		// Token: 0x17000A07 RID: 2567
		// (get) Token: 0x06001980 RID: 6528 RVA: 0x00062294 File Offset: 0x00060494
		public static TableSchema.TableColumn MotaNhapvienColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[60];
			}
		}

		// Token: 0x17000A08 RID: 2568
		// (get) Token: 0x06001981 RID: 6529 RVA: 0x000622B8 File Offset: 0x000604B8
		public static TableSchema.TableColumn IdRavienColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[61];
			}
		}

		// Token: 0x17000A09 RID: 2569
		// (get) Token: 0x06001982 RID: 6530 RVA: 0x000622DC File Offset: 0x000604DC
		public static TableSchema.TableColumn IdKhoanoitruColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[62];
			}
		}

		// Token: 0x17000A0A RID: 2570
		// (get) Token: 0x06001983 RID: 6531 RVA: 0x00062300 File Offset: 0x00060500
		public static TableSchema.TableColumn IdBuongColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[63];
			}
		}

		// Token: 0x17000A0B RID: 2571
		// (get) Token: 0x06001984 RID: 6532 RVA: 0x00062324 File Offset: 0x00060524
		public static TableSchema.TableColumn IdGiuongColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[64];
			}
		}

		// Token: 0x17000A0C RID: 2572
		// (get) Token: 0x06001985 RID: 6533 RVA: 0x00062348 File Offset: 0x00060548
		public static TableSchema.TableColumn NgayKedonColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[65];
			}
		}

		// Token: 0x17000A0D RID: 2573
		// (get) Token: 0x06001986 RID: 6534 RVA: 0x0006236C File Offset: 0x0006056C
		public static TableSchema.TableColumn NgayNhanthuocColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[66];
			}
		}

		// Token: 0x17000A0E RID: 2574
		// (get) Token: 0x06001987 RID: 6535 RVA: 0x00062390 File Offset: 0x00060590
		public static TableSchema.TableColumn NgayNhanketquaClsColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[67];
			}
		}

		// Token: 0x17000A0F RID: 2575
		// (get) Token: 0x06001988 RID: 6536 RVA: 0x000623B4 File Offset: 0x000605B4
		public static TableSchema.TableColumn NoiGioithieuColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[68];
			}
		}

		// Token: 0x17000A10 RID: 2576
		// (get) Token: 0x06001989 RID: 6537 RVA: 0x000623D8 File Offset: 0x000605D8
		public static TableSchema.TableColumn BoVienColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[69];
			}
		}

		// Token: 0x17000A11 RID: 2577
		// (get) Token: 0x0600198A RID: 6538 RVA: 0x000623FC File Offset: 0x000605FC
		public static TableSchema.TableColumn EmailColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[70];
			}
		}

		// Token: 0x17000A12 RID: 2578
		// (get) Token: 0x0600198B RID: 6539 RVA: 0x00062420 File Offset: 0x00060620
		public static TableSchema.TableColumn NhomBenhnhanColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[71];
			}
		}

		// Token: 0x17000A13 RID: 2579
		// (get) Token: 0x0600198C RID: 6540 RVA: 0x00062444 File Offset: 0x00060644
		public static TableSchema.TableColumn GiayBhytColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[72];
			}
		}

		// Token: 0x17000A14 RID: 2580
		// (get) Token: 0x0600198D RID: 6541 RVA: 0x00062468 File Offset: 0x00060668
		public static TableSchema.TableColumn MadtuongSinhsongColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[73];
			}
		}

		// Token: 0x17000A15 RID: 2581
		// (get) Token: 0x0600198E RID: 6542 RVA: 0x0006248C File Offset: 0x0006068C
		public static TableSchema.TableColumn IpMaytaoColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[74];
			}
		}

		// Token: 0x17000A16 RID: 2582
		// (get) Token: 0x0600198F RID: 6543 RVA: 0x000624B0 File Offset: 0x000606B0
		public static TableSchema.TableColumn IpMaysuaColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[75];
			}
		}

		// Token: 0x17000A17 RID: 2583
		// (get) Token: 0x06001990 RID: 6544 RVA: 0x000624D4 File Offset: 0x000606D4
		public static TableSchema.TableColumn TenMaytaoColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[76];
			}
		}

		// Token: 0x17000A18 RID: 2584
		// (get) Token: 0x06001991 RID: 6545 RVA: 0x000624F8 File Offset: 0x000606F8
		public static TableSchema.TableColumn IdLichsuDoituongKcbColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[77];
			}
		}

		// Token: 0x17000A19 RID: 2585
		// (get) Token: 0x06001992 RID: 6546 RVA: 0x0006251C File Offset: 0x0006071C
		public static TableSchema.TableColumn TenMaysuaColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[78];
			}
		}

		// Token: 0x17000A1A RID: 2586
		// (get) Token: 0x06001993 RID: 6547 RVA: 0x00062540 File Offset: 0x00060740
		public static TableSchema.TableColumn CachTaoColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[79];
			}
		}

		// Token: 0x17000A1B RID: 2587
		// (get) Token: 0x06001994 RID: 6548 RVA: 0x00062564 File Offset: 0x00060764
		public static TableSchema.TableColumn KieuKhamColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[80];
			}
		}

		// Token: 0x17000A1C RID: 2588
		// (get) Token: 0x06001995 RID: 6549 RVA: 0x00062588 File Offset: 0x00060788
		public static TableSchema.TableColumn TraKQPhongchuyenmonColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[81];
			}
		}

		// Token: 0x17000A1D RID: 2589
		// (get) Token: 0x06001996 RID: 6550 RVA: 0x000625AC File Offset: 0x000607AC
		public static TableSchema.TableColumn TraKQFaxColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[82];
			}
		}

		// Token: 0x17000A1E RID: 2590
		// (get) Token: 0x06001997 RID: 6551 RVA: 0x000625D0 File Offset: 0x000607D0
		public static TableSchema.TableColumn TraKQMailColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[83];
			}
		}

		// Token: 0x17000A1F RID: 2591
		// (get) Token: 0x06001998 RID: 6552 RVA: 0x000625F4 File Offset: 0x000607F4
		public static TableSchema.TableColumn TraKQEmailColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[84];
			}
		}

		// Token: 0x17000A20 RID: 2592
		// (get) Token: 0x06001999 RID: 6553 RVA: 0x00062618 File Offset: 0x00060818
		public static TableSchema.TableColumn SosanhQcvnColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[85];
			}
		}

		// Token: 0x17000A21 RID: 2593
		// (get) Token: 0x0600199A RID: 6554 RVA: 0x0006263C File Offset: 0x0006083C
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[86];
			}
		}

		// Token: 0x17000A22 RID: 2594
		// (get) Token: 0x0600199B RID: 6555 RVA: 0x00062660 File Offset: 0x00060860
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[87];
			}
		}

		// Token: 0x17000A23 RID: 2595
		// (get) Token: 0x0600199C RID: 6556 RVA: 0x00062684 File Offset: 0x00060884
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[88];
			}
		}

		// Token: 0x17000A24 RID: 2596
		// (get) Token: 0x0600199D RID: 6557 RVA: 0x000626A8 File Offset: 0x000608A8
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[89];
			}
		}

		// Token: 0x17000A25 RID: 2597
		// (get) Token: 0x0600199E RID: 6558 RVA: 0x000626CC File Offset: 0x000608CC
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[90];
			}
		}

		// Token: 0x17000A26 RID: 2598
		// (get) Token: 0x0600199F RID: 6559 RVA: 0x000626F0 File Offset: 0x000608F0
		public static TableSchema.TableColumn LastActionNameColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[91];
			}
		}

		// Token: 0x060019A0 RID: 6560 RVA: 0x00062714 File Offset: 0x00060914
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060019A1 RID: 6561 RVA: 0x0006272C File Offset: 0x0006092C
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060019A2 RID: 6562 RVA: 0x00062744 File Offset: 0x00060944
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060019A3 RID: 6563 RVA: 0x0006274C File Offset: 0x0006094C
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060019A4 RID: 6564 RVA: 0x00062755 File Offset: 0x00060955
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060019A5 RID: 6565 RVA: 0x0006275E File Offset: 0x0006095E
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060019A6 RID: 6566 RVA: 0x00062768 File Offset: 0x00060968
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060019A7 RID: 6567 RVA: 0x00062780 File Offset: 0x00060980
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060019A8 RID: 6568 RVA: 0x00062798 File Offset: 0x00060998
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060019A9 RID: 6569 RVA: 0x000627B0 File Offset: 0x000609B0
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060019AA RID: 6570 RVA: 0x000627C8 File Offset: 0x000609C8
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060019AB RID: 6571 RVA: 0x000627E0 File Offset: 0x000609E0
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060019AC RID: 6572 RVA: 0x000627F7 File Offset: 0x000609F7
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060019AD RID: 6573 RVA: 0x000627FF File Offset: 0x000609FF
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060019AE RID: 6574 RVA: 0x00062807 File Offset: 0x00060A07
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060019AF RID: 6575 RVA: 0x00062810 File Offset: 0x00060A10
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060019B0 RID: 6576 RVA: 0x00062828 File Offset: 0x00060A28
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060019B1 RID: 6577 RVA: 0x00062840 File Offset: 0x00060A40
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060019B2 RID: 6578 RVA: 0x00062858 File Offset: 0x00060A58
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060019B3 RID: 6579 RVA: 0x0006286F File Offset: 0x00060A6F
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060019B4 RID: 6580 RVA: 0x0006287C File Offset: 0x00060A7C
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060019B5 RID: 6581 RVA: 0x00062894 File Offset: 0x00060A94
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060019B6 RID: 6582 RVA: 0x000628AC File Offset: 0x00060AAC
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060019B7 RID: 6583 RVA: 0x000628C4 File Offset: 0x00060AC4
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060019B8 RID: 6584 RVA: 0x000628DC File Offset: 0x00060ADC
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060019B9 RID: 6585 RVA: 0x000628F4 File Offset: 0x00060AF4
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060019BA RID: 6586 RVA: 0x00062900 File Offset: 0x00060B00
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060019BB RID: 6587 RVA: 0x00062917 File Offset: 0x00060B17
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060019BC RID: 6588 RVA: 0x00062920 File Offset: 0x00060B20
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060019BD RID: 6589 RVA: 0x0006292C File Offset: 0x00060B2C
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060019BE RID: 6590 RVA: 0x00062943 File Offset: 0x00060B43
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060019BF RID: 6591 RVA: 0x0006294B File Offset: 0x00060B4B
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060019C0 RID: 6592 RVA: 0x00062953 File Offset: 0x00060B53
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060019C1 RID: 6593 RVA: 0x0006295C File Offset: 0x00060B5C
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060019C2 RID: 6594 RVA: 0x00062973 File Offset: 0x00060B73
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x060019C3 RID: 6595 RVA: 0x0006297C File Offset: 0x00060B7C
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060019C4 RID: 6596 RVA: 0x00062993 File Offset: 0x00060B93
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x060019C5 RID: 6597 RVA: 0x0006299C File Offset: 0x00060B9C
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060019C6 RID: 6598 RVA: 0x000629B4 File Offset: 0x00060BB4
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060019C7 RID: 6599 RVA: 0x000629CC File Offset: 0x00060BCC
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020000C0 RID: 192
		public struct Columns
		{
			// Token: 0x04000545 RID: 1349
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x04000546 RID: 1350
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x04000547 RID: 1351
			public static string NgayTiepdon = "ngay_tiepdon";

			// Token: 0x04000548 RID: 1352
			public static string NguoiTiepdon = "nguoi_tiepdon";

			// Token: 0x04000549 RID: 1353
			public static string Tuoi = "tuoi";

			// Token: 0x0400054A RID: 1354
			public static string LoaiTuoi = "loai_tuoi";

			// Token: 0x0400054B RID: 1355
			public static string IdDoituongKcb = "id_doituong_kcb";

			// Token: 0x0400054C RID: 1356
			public static string MadoituongGia = "madoituong_gia";

			// Token: 0x0400054D RID: 1357
			public static string MaDoituongKcb = "ma_doituong_kcb";

			// Token: 0x0400054E RID: 1358
			public static string IdLoaidoituongKcb = "id_loaidoituong_kcb";

			// Token: 0x0400054F RID: 1359
			public static string PtramBhytGoc = "ptram_bhyt_goc";

			// Token: 0x04000550 RID: 1360
			public static string PtramBhyt = "ptram_bhyt";

			// Token: 0x04000551 RID: 1361
			public static string MatheBhyt = "mathe_bhyt";

			// Token: 0x04000552 RID: 1362
			public static string NgaybatdauBhyt = "ngaybatdau_bhyt";

			// Token: 0x04000553 RID: 1363
			public static string NgayketthucBhyt = "ngayketthuc_bhyt";

			// Token: 0x04000554 RID: 1364
			public static string NoicapBhyt = "noicap_bhyt";

			// Token: 0x04000555 RID: 1365
			public static string MaNoicapBhyt = "ma_noicap_bhyt";

			// Token: 0x04000556 RID: 1366
			public static string MaDoituongBhyt = "ma_doituong_bhyt";

			// Token: 0x04000557 RID: 1367
			public static string MaQuyenloi = "ma_quyenloi";

			// Token: 0x04000558 RID: 1368
			public static string NoiDongtrusoKcbbd = "noi_dongtruso_kcbbd";

			// Token: 0x04000559 RID: 1369
			public static string MaKcbbd = "ma_kcbbd";

			// Token: 0x0400055A RID: 1370
			public static string DungTuyen = "dung_tuyen";

			// Token: 0x0400055B RID: 1371
			public static string Cmt = "CMT";

			// Token: 0x0400055C RID: 1372
			public static string NgayThanhtoan = "ngay_thanhtoan";

			// Token: 0x0400055D RID: 1373
			public static string LuongCoban = "luong_coban";

			// Token: 0x0400055E RID: 1374
			public static string TrangthaiCapcuu = "trangthai_capcuu";

			// Token: 0x0400055F RID: 1375
			public static string TrieuChung = "trieu_chung";

			// Token: 0x04000560 RID: 1376
			public static string ChanDoan = "chan_doan";

			// Token: 0x04000561 RID: 1377
			public static string KetLuan = "ket_luan";

			// Token: 0x04000562 RID: 1378
			public static string HuongDieutri = "huong_dieutri";

			// Token: 0x04000563 RID: 1379
			public static string MabenhChinh = "mabenh_chinh";

			// Token: 0x04000564 RID: 1380
			public static string MabenhPhu = "mabenh_phu";

			// Token: 0x04000565 RID: 1381
			public static string HienthiBaocao = "hienthi_baocao";

			// Token: 0x04000566 RID: 1382
			public static string SoBenhAn = "so_benh_an";

			// Token: 0x04000567 RID: 1383
			public static string SongayDieutri = "songay_dieutri";

			// Token: 0x04000568 RID: 1384
			public static string IdKhoatiepnhan = "id_khoatiepnhan";

			// Token: 0x04000569 RID: 1385
			public static string SolanKham = "solan_kham";

			// Token: 0x0400056A RID: 1386
			public static string SttKham = "stt_kham";

			// Token: 0x0400056B RID: 1387
			public static string Noitru = "noitru";

			// Token: 0x0400056C RID: 1388
			public static string MaKhoaThuchien = "ma_khoa_thuchien";

			// Token: 0x0400056D RID: 1389
			public static string ChandoanKemtheo = "chandoan_kemtheo";

			// Token: 0x0400056E RID: 1390
			public static string NguoiKetthuc = "nguoi_ketthuc";

			// Token: 0x0400056F RID: 1391
			public static string NgayKetthuc = "ngay_ketthuc";

			// Token: 0x04000570 RID: 1392
			public static string LydoKetthuc = "Lydo_ketthuc";

			// Token: 0x04000571 RID: 1393
			public static string DiaChi = "dia_chi";

			// Token: 0x04000572 RID: 1394
			public static string DiachiBhyt = "diachi_bhyt";

			// Token: 0x04000573 RID: 1395
			public static string IdBenhvienDen = "id_benhvien_den";

			// Token: 0x04000574 RID: 1396
			public static string IdBenhvienDi = "id_benhvien_di";

			// Token: 0x04000575 RID: 1397
			public static string TthaiChuyenden = "tthai_chuyenden";

			// Token: 0x04000576 RID: 1398
			public static string TthaiChuyendi = "tthai_chuyendi";

			// Token: 0x04000577 RID: 1399
			public static string IdBacsiChuyenvien = "id_bacsi_chuyenvien";

			// Token: 0x04000578 RID: 1400
			public static string TrangthaiNgoaitru = "trangthai_ngoaitru";

			// Token: 0x04000579 RID: 1401
			public static string TrangthaiNoitru = "trangthai_noitru";

			// Token: 0x0400057A RID: 1402
			public static string Locked = "Locked";

			// Token: 0x0400057B RID: 1403
			public static string TthaiThopNoitru = "tthai_thop_noitru";

			// Token: 0x0400057C RID: 1404
			public static string TthaiThanhtoannoitru = "tthai_thanhtoannoitru";

			// Token: 0x0400057D RID: 1405
			public static string IdNhapvien = "id_nhapvien";

			// Token: 0x0400057E RID: 1406
			public static string NgayNhapvien = "ngay_nhapvien";

			// Token: 0x0400057F RID: 1407
			public static string NgayRavien = "ngay_ravien";

			// Token: 0x04000580 RID: 1408
			public static string SoRavien = "so_ravien";

			// Token: 0x04000581 RID: 1409
			public static string MotaNhapvien = "mota_nhapvien";

			// Token: 0x04000582 RID: 1410
			public static string IdRavien = "id_ravien";

			// Token: 0x04000583 RID: 1411
			public static string IdKhoanoitru = "id_khoanoitru";

			// Token: 0x04000584 RID: 1412
			public static string IdBuong = "id_buong";

			// Token: 0x04000585 RID: 1413
			public static string IdGiuong = "id_giuong";

			// Token: 0x04000586 RID: 1414
			public static string NgayKedon = "ngay_kedon";

			// Token: 0x04000587 RID: 1415
			public static string NgayNhanthuoc = "ngay_nhanthuoc";

			// Token: 0x04000588 RID: 1416
			public static string NgayNhanketquaCls = "ngay_nhanketqua_cls";

			// Token: 0x04000589 RID: 1417
			public static string NoiGioithieu = "noi_gioithieu";

			// Token: 0x0400058A RID: 1418
			public static string BoVien = "bo_vien";

			// Token: 0x0400058B RID: 1419
			public static string Email = "email";

			// Token: 0x0400058C RID: 1420
			public static string NhomBenhnhan = "nhom_benhnhan";

			// Token: 0x0400058D RID: 1421
			public static string GiayBhyt = "giay_bhyt";

			// Token: 0x0400058E RID: 1422
			public static string MadtuongSinhsong = "madtuong_sinhsong";

			// Token: 0x0400058F RID: 1423
			public static string IpMaytao = "ip_maytao";

			// Token: 0x04000590 RID: 1424
			public static string IpMaysua = "ip_maysua";

			// Token: 0x04000591 RID: 1425
			public static string TenMaytao = "ten_maytao";

			// Token: 0x04000592 RID: 1426
			public static string IdLichsuDoituongKcb = "id_lichsu_doituong_Kcb";

			// Token: 0x04000593 RID: 1427
			public static string TenMaysua = "ten_maysua";

			// Token: 0x04000594 RID: 1428
			public static string CachTao = "cach_tao";

			// Token: 0x04000595 RID: 1429
			public static string KieuKham = "kieu_kham";

			// Token: 0x04000596 RID: 1430
			public static string TraKQPhongchuyenmon = "traKQ_Phongchuyenmon";

			// Token: 0x04000597 RID: 1431
			public static string TraKQFax = "traKQ_Fax";

			// Token: 0x04000598 RID: 1432
			public static string TraKQMail = "traKQ_Mail";

			// Token: 0x04000599 RID: 1433
			public static string TraKQEmail = "traKQ_Email";

			// Token: 0x0400059A RID: 1434
			public static string SosanhQcvn = "sosanh_QCVN";

			// Token: 0x0400059B RID: 1435
			public static string MotaThem = "mota_them";

			// Token: 0x0400059C RID: 1436
			public static string NgayTao = "ngay_tao";

			// Token: 0x0400059D RID: 1437
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x0400059E RID: 1438
			public static string NgaySua = "ngay_sua";

			// Token: 0x0400059F RID: 1439
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x040005A0 RID: 1440
			public static string LastActionName = "LastActionName";
		}
	}
}
