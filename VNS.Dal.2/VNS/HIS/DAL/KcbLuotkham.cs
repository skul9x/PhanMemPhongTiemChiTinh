using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000F3 RID: 243
	[Serializable]
	public class KcbLuotkham : ActiveRecord<KcbLuotkham>, IActiveRecord, IRecordBase
	{
		// Token: 0x06002085 RID: 8325 RVA: 0x0007C494 File Offset: 0x0007A694
		public KcbLuotkham()
		{
			KcbLuotkham.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06002086 RID: 8326 RVA: 0x0007C4B3 File Offset: 0x0007A6B3
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06002087 RID: 8327 RVA: 0x0007C4C0 File Offset: 0x0007A6C0
		public KcbLuotkham(bool useDatabaseDefaults)
		{
			KcbLuotkham.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06002088 RID: 8328 RVA: 0x0007C4F2 File Offset: 0x0007A6F2
		public KcbLuotkham(object keyID)
		{
			KcbLuotkham.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06002089 RID: 8329 RVA: 0x0007C512 File Offset: 0x0007A712
		public KcbLuotkham(string columnName, object columnValue)
		{
			KcbLuotkham.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x0600208A RID: 8330 RVA: 0x0007C533 File Offset: 0x0007A733
		protected static void SetSQLProps()
		{
			KcbLuotkham.GetTableSchema();
		}

		// Token: 0x0600208B RID: 8331 RVA: 0x0007C53C File Offset: 0x0007A73C
		public static Query CreateQuery()
		{
			return new Query(KcbLuotkham.Schema);
		}

		// Token: 0x17000CCE RID: 3278
		// (get) Token: 0x0600208C RID: 8332 RVA: 0x0007C558 File Offset: 0x0007A758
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

		// Token: 0x0600208D RID: 8333 RVA: 0x0007C584 File Offset: 0x0007A784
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
				tableColumn60.DataType = DbType.String;
				tableColumn60.MaxLength = 50;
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
				tableColumn82.ColumnName = "mota_them";
				tableColumn82.DataType = DbType.String;
				tableColumn82.MaxLength = 255;
				tableColumn82.AutoIncrement = false;
				tableColumn82.IsNullable = true;
				tableColumn82.IsPrimaryKey = false;
				tableColumn82.IsForeignKey = false;
				tableColumn82.IsReadOnly = false;
				tableColumn82.DefaultSetting = "";
				tableColumn82.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn82);
				TableSchema.TableColumn tableColumn83 = new TableSchema.TableColumn(table);
				tableColumn83.ColumnName = "ngay_tao";
				tableColumn83.DataType = DbType.DateTime;
				tableColumn83.MaxLength = 0;
				tableColumn83.AutoIncrement = false;
				tableColumn83.IsNullable = false;
				tableColumn83.IsPrimaryKey = false;
				tableColumn83.IsForeignKey = false;
				tableColumn83.IsReadOnly = false;
				tableColumn83.DefaultSetting = "(getdate())";
				tableColumn83.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn83);
				TableSchema.TableColumn tableColumn84 = new TableSchema.TableColumn(table);
				tableColumn84.ColumnName = "nguoi_tao";
				tableColumn84.DataType = DbType.String;
				tableColumn84.MaxLength = 30;
				tableColumn84.AutoIncrement = false;
				tableColumn84.IsNullable = false;
				tableColumn84.IsPrimaryKey = false;
				tableColumn84.IsForeignKey = false;
				tableColumn84.IsReadOnly = false;
				tableColumn84.DefaultSetting = "";
				tableColumn84.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn84);
				TableSchema.TableColumn tableColumn85 = new TableSchema.TableColumn(table);
				tableColumn85.ColumnName = "ngay_sua";
				tableColumn85.DataType = DbType.DateTime;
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
				tableColumn86.ColumnName = "nguoi_sua";
				tableColumn86.DataType = DbType.String;
				tableColumn86.MaxLength = 30;
				tableColumn86.AutoIncrement = false;
				tableColumn86.IsNullable = true;
				tableColumn86.IsPrimaryKey = false;
				tableColumn86.IsForeignKey = false;
				tableColumn86.IsReadOnly = false;
				tableColumn86.DefaultSetting = "";
				tableColumn86.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn86);
				TableSchema.TableColumn tableColumn87 = new TableSchema.TableColumn(table);
				tableColumn87.ColumnName = "LastActionName";
				tableColumn87.DataType = DbType.String;
				tableColumn87.MaxLength = 100;
				tableColumn87.AutoIncrement = false;
				tableColumn87.IsNullable = true;
				tableColumn87.IsPrimaryKey = false;
				tableColumn87.IsForeignKey = false;
				tableColumn87.IsReadOnly = false;
				tableColumn87.DefaultSetting = "";
				tableColumn87.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn87);
				TableSchema.TableColumn tableColumn88 = new TableSchema.TableColumn(table);
				tableColumn88.ColumnName = "ngay_du5nam";
				tableColumn88.DataType = DbType.DateTime;
				tableColumn88.MaxLength = 0;
				tableColumn88.AutoIncrement = false;
				tableColumn88.IsNullable = true;
				tableColumn88.IsPrimaryKey = false;
				tableColumn88.IsForeignKey = false;
				tableColumn88.IsReadOnly = false;
				tableColumn88.DefaultSetting = "";
				tableColumn88.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn88);
				TableSchema.TableColumn tableColumn89 = new TableSchema.TableColumn(table);
				tableColumn89.ColumnName = "chandoan_chuyenden";
				tableColumn89.DataType = DbType.String;
				tableColumn89.MaxLength = 225;
				tableColumn89.AutoIncrement = false;
				tableColumn89.IsNullable = true;
				tableColumn89.IsPrimaryKey = false;
				tableColumn89.IsForeignKey = false;
				tableColumn89.IsReadOnly = false;
				tableColumn89.DefaultSetting = "";
				tableColumn89.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn89);
				RecordBase<KcbLuotkham>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("kcb_luotkham", table);
			}
		}

		// Token: 0x17000CCF RID: 3279
		// (get) Token: 0x0600208E RID: 8334 RVA: 0x0007F168 File Offset: 0x0007D368
		// (set) Token: 0x0600208F RID: 8335 RVA: 0x0007F185 File Offset: 0x0007D385
		[XmlAttribute("MaLuotkham")]
		[Bindable(true)]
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

		// Token: 0x17000CD0 RID: 3280
		// (get) Token: 0x06002090 RID: 8336 RVA: 0x0007F198 File Offset: 0x0007D398
		// (set) Token: 0x06002091 RID: 8337 RVA: 0x0007F1B5 File Offset: 0x0007D3B5
		[Bindable(true)]
		[XmlAttribute("IdBenhnhan")]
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

		// Token: 0x17000CD1 RID: 3281
		// (get) Token: 0x06002092 RID: 8338 RVA: 0x0007F1CC File Offset: 0x0007D3CC
		// (set) Token: 0x06002093 RID: 8339 RVA: 0x0007F1E9 File Offset: 0x0007D3E9
		[Bindable(true)]
		[XmlAttribute("NgayTiepdon")]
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

		// Token: 0x17000CD2 RID: 3282
		// (get) Token: 0x06002094 RID: 8340 RVA: 0x0007F200 File Offset: 0x0007D400
		// (set) Token: 0x06002095 RID: 8341 RVA: 0x0007F21D File Offset: 0x0007D41D
		[XmlAttribute("NguoiTiepdon")]
		[Bindable(true)]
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

		// Token: 0x17000CD3 RID: 3283
		// (get) Token: 0x06002096 RID: 8342 RVA: 0x0007F230 File Offset: 0x0007D430
		// (set) Token: 0x06002097 RID: 8343 RVA: 0x0007F24D File Offset: 0x0007D44D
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

		// Token: 0x17000CD4 RID: 3284
		// (get) Token: 0x06002098 RID: 8344 RVA: 0x0007F264 File Offset: 0x0007D464
		// (set) Token: 0x06002099 RID: 8345 RVA: 0x0007F281 File Offset: 0x0007D481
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

		// Token: 0x17000CD5 RID: 3285
		// (get) Token: 0x0600209A RID: 8346 RVA: 0x0007F298 File Offset: 0x0007D498
		// (set) Token: 0x0600209B RID: 8347 RVA: 0x0007F2B5 File Offset: 0x0007D4B5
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

		// Token: 0x17000CD6 RID: 3286
		// (get) Token: 0x0600209C RID: 8348 RVA: 0x0007F2CC File Offset: 0x0007D4CC
		// (set) Token: 0x0600209D RID: 8349 RVA: 0x0007F2E9 File Offset: 0x0007D4E9
		[Bindable(true)]
		[XmlAttribute("MadoituongGia")]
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

		// Token: 0x17000CD7 RID: 3287
		// (get) Token: 0x0600209E RID: 8350 RVA: 0x0007F2FC File Offset: 0x0007D4FC
		// (set) Token: 0x0600209F RID: 8351 RVA: 0x0007F319 File Offset: 0x0007D519
		[XmlAttribute("MaDoituongKcb")]
		[Bindable(true)]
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

		// Token: 0x17000CD8 RID: 3288
		// (get) Token: 0x060020A0 RID: 8352 RVA: 0x0007F32C File Offset: 0x0007D52C
		// (set) Token: 0x060020A1 RID: 8353 RVA: 0x0007F349 File Offset: 0x0007D549
		[XmlAttribute("IdLoaidoituongKcb")]
		[Bindable(true)]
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

		// Token: 0x17000CD9 RID: 3289
		// (get) Token: 0x060020A2 RID: 8354 RVA: 0x0007F360 File Offset: 0x0007D560
		// (set) Token: 0x060020A3 RID: 8355 RVA: 0x0007F37D File Offset: 0x0007D57D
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

		// Token: 0x17000CDA RID: 3290
		// (get) Token: 0x060020A4 RID: 8356 RVA: 0x0007F394 File Offset: 0x0007D594
		// (set) Token: 0x060020A5 RID: 8357 RVA: 0x0007F3B1 File Offset: 0x0007D5B1
		[Bindable(true)]
		[XmlAttribute("PtramBhyt")]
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

		// Token: 0x17000CDB RID: 3291
		// (get) Token: 0x060020A6 RID: 8358 RVA: 0x0007F3C8 File Offset: 0x0007D5C8
		// (set) Token: 0x060020A7 RID: 8359 RVA: 0x0007F3E5 File Offset: 0x0007D5E5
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

		// Token: 0x17000CDC RID: 3292
		// (get) Token: 0x060020A8 RID: 8360 RVA: 0x0007F3F8 File Offset: 0x0007D5F8
		// (set) Token: 0x060020A9 RID: 8361 RVA: 0x0007F415 File Offset: 0x0007D615
		[Bindable(true)]
		[XmlAttribute("NgaybatdauBhyt")]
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

		// Token: 0x17000CDD RID: 3293
		// (get) Token: 0x060020AA RID: 8362 RVA: 0x0007F42C File Offset: 0x0007D62C
		// (set) Token: 0x060020AB RID: 8363 RVA: 0x0007F449 File Offset: 0x0007D649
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

		// Token: 0x17000CDE RID: 3294
		// (get) Token: 0x060020AC RID: 8364 RVA: 0x0007F460 File Offset: 0x0007D660
		// (set) Token: 0x060020AD RID: 8365 RVA: 0x0007F47D File Offset: 0x0007D67D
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

		// Token: 0x17000CDF RID: 3295
		// (get) Token: 0x060020AE RID: 8366 RVA: 0x0007F490 File Offset: 0x0007D690
		// (set) Token: 0x060020AF RID: 8367 RVA: 0x0007F4AD File Offset: 0x0007D6AD
		[Bindable(true)]
		[XmlAttribute("MaNoicapBhyt")]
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

		// Token: 0x17000CE0 RID: 3296
		// (get) Token: 0x060020B0 RID: 8368 RVA: 0x0007F4C0 File Offset: 0x0007D6C0
		// (set) Token: 0x060020B1 RID: 8369 RVA: 0x0007F4DD File Offset: 0x0007D6DD
		[XmlAttribute("MaDoituongBhyt")]
		[Bindable(true)]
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

		// Token: 0x17000CE1 RID: 3297
		// (get) Token: 0x060020B2 RID: 8370 RVA: 0x0007F4F0 File Offset: 0x0007D6F0
		// (set) Token: 0x060020B3 RID: 8371 RVA: 0x0007F50D File Offset: 0x0007D70D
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

		// Token: 0x17000CE2 RID: 3298
		// (get) Token: 0x060020B4 RID: 8372 RVA: 0x0007F524 File Offset: 0x0007D724
		// (set) Token: 0x060020B5 RID: 8373 RVA: 0x0007F541 File Offset: 0x0007D741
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

		// Token: 0x17000CE3 RID: 3299
		// (get) Token: 0x060020B6 RID: 8374 RVA: 0x0007F554 File Offset: 0x0007D754
		// (set) Token: 0x060020B7 RID: 8375 RVA: 0x0007F571 File Offset: 0x0007D771
		[XmlAttribute("MaKcbbd")]
		[Bindable(true)]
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

		// Token: 0x17000CE4 RID: 3300
		// (get) Token: 0x060020B8 RID: 8376 RVA: 0x0007F584 File Offset: 0x0007D784
		// (set) Token: 0x060020B9 RID: 8377 RVA: 0x0007F5A1 File Offset: 0x0007D7A1
		[XmlAttribute("DungTuyen")]
		[Bindable(true)]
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

		// Token: 0x17000CE5 RID: 3301
		// (get) Token: 0x060020BA RID: 8378 RVA: 0x0007F5B8 File Offset: 0x0007D7B8
		// (set) Token: 0x060020BB RID: 8379 RVA: 0x0007F5D5 File Offset: 0x0007D7D5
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

		// Token: 0x17000CE6 RID: 3302
		// (get) Token: 0x060020BC RID: 8380 RVA: 0x0007F5E8 File Offset: 0x0007D7E8
		// (set) Token: 0x060020BD RID: 8381 RVA: 0x0007F605 File Offset: 0x0007D805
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

		// Token: 0x17000CE7 RID: 3303
		// (get) Token: 0x060020BE RID: 8382 RVA: 0x0007F61C File Offset: 0x0007D81C
		// (set) Token: 0x060020BF RID: 8383 RVA: 0x0007F639 File Offset: 0x0007D839
		[Bindable(true)]
		[XmlAttribute("LuongCoban")]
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

		// Token: 0x17000CE8 RID: 3304
		// (get) Token: 0x060020C0 RID: 8384 RVA: 0x0007F650 File Offset: 0x0007D850
		// (set) Token: 0x060020C1 RID: 8385 RVA: 0x0007F66D File Offset: 0x0007D86D
		[Bindable(true)]
		[XmlAttribute("TrangthaiCapcuu")]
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

		// Token: 0x17000CE9 RID: 3305
		// (get) Token: 0x060020C2 RID: 8386 RVA: 0x0007F684 File Offset: 0x0007D884
		// (set) Token: 0x060020C3 RID: 8387 RVA: 0x0007F6A1 File Offset: 0x0007D8A1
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

		// Token: 0x17000CEA RID: 3306
		// (get) Token: 0x060020C4 RID: 8388 RVA: 0x0007F6B4 File Offset: 0x0007D8B4
		// (set) Token: 0x060020C5 RID: 8389 RVA: 0x0007F6D1 File Offset: 0x0007D8D1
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

		// Token: 0x17000CEB RID: 3307
		// (get) Token: 0x060020C6 RID: 8390 RVA: 0x0007F6E4 File Offset: 0x0007D8E4
		// (set) Token: 0x060020C7 RID: 8391 RVA: 0x0007F701 File Offset: 0x0007D901
		[XmlAttribute("KetLuan")]
		[Bindable(true)]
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

		// Token: 0x17000CEC RID: 3308
		// (get) Token: 0x060020C8 RID: 8392 RVA: 0x0007F714 File Offset: 0x0007D914
		// (set) Token: 0x060020C9 RID: 8393 RVA: 0x0007F731 File Offset: 0x0007D931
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

		// Token: 0x17000CED RID: 3309
		// (get) Token: 0x060020CA RID: 8394 RVA: 0x0007F744 File Offset: 0x0007D944
		// (set) Token: 0x060020CB RID: 8395 RVA: 0x0007F761 File Offset: 0x0007D961
		[Bindable(true)]
		[XmlAttribute("MabenhChinh")]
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

		// Token: 0x17000CEE RID: 3310
		// (get) Token: 0x060020CC RID: 8396 RVA: 0x0007F774 File Offset: 0x0007D974
		// (set) Token: 0x060020CD RID: 8397 RVA: 0x0007F791 File Offset: 0x0007D991
		[Bindable(true)]
		[XmlAttribute("MabenhPhu")]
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

		// Token: 0x17000CEF RID: 3311
		// (get) Token: 0x060020CE RID: 8398 RVA: 0x0007F7A4 File Offset: 0x0007D9A4
		// (set) Token: 0x060020CF RID: 8399 RVA: 0x0007F7C1 File Offset: 0x0007D9C1
		[XmlAttribute("HienthiBaocao")]
		[Bindable(true)]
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

		// Token: 0x17000CF0 RID: 3312
		// (get) Token: 0x060020D0 RID: 8400 RVA: 0x0007F7D8 File Offset: 0x0007D9D8
		// (set) Token: 0x060020D1 RID: 8401 RVA: 0x0007F7F5 File Offset: 0x0007D9F5
		[Bindable(true)]
		[XmlAttribute("SoBenhAn")]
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

		// Token: 0x17000CF1 RID: 3313
		// (get) Token: 0x060020D2 RID: 8402 RVA: 0x0007F808 File Offset: 0x0007DA08
		// (set) Token: 0x060020D3 RID: 8403 RVA: 0x0007F825 File Offset: 0x0007DA25
		[XmlAttribute("SongayDieutri")]
		[Bindable(true)]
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

		// Token: 0x17000CF2 RID: 3314
		// (get) Token: 0x060020D4 RID: 8404 RVA: 0x0007F83C File Offset: 0x0007DA3C
		// (set) Token: 0x060020D5 RID: 8405 RVA: 0x0007F859 File Offset: 0x0007DA59
		[XmlAttribute("IdKhoatiepnhan")]
		[Bindable(true)]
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

		// Token: 0x17000CF3 RID: 3315
		// (get) Token: 0x060020D6 RID: 8406 RVA: 0x0007F870 File Offset: 0x0007DA70
		// (set) Token: 0x060020D7 RID: 8407 RVA: 0x0007F88D File Offset: 0x0007DA8D
		[XmlAttribute("SolanKham")]
		[Bindable(true)]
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

		// Token: 0x17000CF4 RID: 3316
		// (get) Token: 0x060020D8 RID: 8408 RVA: 0x0007F8A4 File Offset: 0x0007DAA4
		// (set) Token: 0x060020D9 RID: 8409 RVA: 0x0007F8C1 File Offset: 0x0007DAC1
		[XmlAttribute("SttKham")]
		[Bindable(true)]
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

		// Token: 0x17000CF5 RID: 3317
		// (get) Token: 0x060020DA RID: 8410 RVA: 0x0007F8D8 File Offset: 0x0007DAD8
		// (set) Token: 0x060020DB RID: 8411 RVA: 0x0007F8F5 File Offset: 0x0007DAF5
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

		// Token: 0x17000CF6 RID: 3318
		// (get) Token: 0x060020DC RID: 8412 RVA: 0x0007F90C File Offset: 0x0007DB0C
		// (set) Token: 0x060020DD RID: 8413 RVA: 0x0007F929 File Offset: 0x0007DB29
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

		// Token: 0x17000CF7 RID: 3319
		// (get) Token: 0x060020DE RID: 8414 RVA: 0x0007F93C File Offset: 0x0007DB3C
		// (set) Token: 0x060020DF RID: 8415 RVA: 0x0007F959 File Offset: 0x0007DB59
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

		// Token: 0x17000CF8 RID: 3320
		// (get) Token: 0x060020E0 RID: 8416 RVA: 0x0007F96C File Offset: 0x0007DB6C
		// (set) Token: 0x060020E1 RID: 8417 RVA: 0x0007F989 File Offset: 0x0007DB89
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

		// Token: 0x17000CF9 RID: 3321
		// (get) Token: 0x060020E2 RID: 8418 RVA: 0x0007F99C File Offset: 0x0007DB9C
		// (set) Token: 0x060020E3 RID: 8419 RVA: 0x0007F9B9 File Offset: 0x0007DBB9
		[XmlAttribute("NgayKetthuc")]
		[Bindable(true)]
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

		// Token: 0x17000CFA RID: 3322
		// (get) Token: 0x060020E4 RID: 8420 RVA: 0x0007F9D0 File Offset: 0x0007DBD0
		// (set) Token: 0x060020E5 RID: 8421 RVA: 0x0007F9ED File Offset: 0x0007DBED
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

		// Token: 0x17000CFB RID: 3323
		// (get) Token: 0x060020E6 RID: 8422 RVA: 0x0007FA00 File Offset: 0x0007DC00
		// (set) Token: 0x060020E7 RID: 8423 RVA: 0x0007FA1D File Offset: 0x0007DC1D
		[XmlAttribute("DiaChi")]
		[Bindable(true)]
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

		// Token: 0x17000CFC RID: 3324
		// (get) Token: 0x060020E8 RID: 8424 RVA: 0x0007FA30 File Offset: 0x0007DC30
		// (set) Token: 0x060020E9 RID: 8425 RVA: 0x0007FA4D File Offset: 0x0007DC4D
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

		// Token: 0x17000CFD RID: 3325
		// (get) Token: 0x060020EA RID: 8426 RVA: 0x0007FA60 File Offset: 0x0007DC60
		// (set) Token: 0x060020EB RID: 8427 RVA: 0x0007FA7D File Offset: 0x0007DC7D
		[XmlAttribute("IdBenhvienDen")]
		[Bindable(true)]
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

		// Token: 0x17000CFE RID: 3326
		// (get) Token: 0x060020EC RID: 8428 RVA: 0x0007FA94 File Offset: 0x0007DC94
		// (set) Token: 0x060020ED RID: 8429 RVA: 0x0007FAB1 File Offset: 0x0007DCB1
		[Bindable(true)]
		[XmlAttribute("IdBenhvienDi")]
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

		// Token: 0x17000CFF RID: 3327
		// (get) Token: 0x060020EE RID: 8430 RVA: 0x0007FAC8 File Offset: 0x0007DCC8
		// (set) Token: 0x060020EF RID: 8431 RVA: 0x0007FAE5 File Offset: 0x0007DCE5
		[XmlAttribute("TthaiChuyenden")]
		[Bindable(true)]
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

		// Token: 0x17000D00 RID: 3328
		// (get) Token: 0x060020F0 RID: 8432 RVA: 0x0007FAFC File Offset: 0x0007DCFC
		// (set) Token: 0x060020F1 RID: 8433 RVA: 0x0007FB19 File Offset: 0x0007DD19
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

		// Token: 0x17000D01 RID: 3329
		// (get) Token: 0x060020F2 RID: 8434 RVA: 0x0007FB30 File Offset: 0x0007DD30
		// (set) Token: 0x060020F3 RID: 8435 RVA: 0x0007FB4D File Offset: 0x0007DD4D
		[Bindable(true)]
		[XmlAttribute("IdBacsiChuyenvien")]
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

		// Token: 0x17000D02 RID: 3330
		// (get) Token: 0x060020F4 RID: 8436 RVA: 0x0007FB64 File Offset: 0x0007DD64
		// (set) Token: 0x060020F5 RID: 8437 RVA: 0x0007FB81 File Offset: 0x0007DD81
		[Bindable(true)]
		[XmlAttribute("TrangthaiNgoaitru")]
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

		// Token: 0x17000D03 RID: 3331
		// (get) Token: 0x060020F6 RID: 8438 RVA: 0x0007FB98 File Offset: 0x0007DD98
		// (set) Token: 0x060020F7 RID: 8439 RVA: 0x0007FBB5 File Offset: 0x0007DDB5
		[Bindable(true)]
		[XmlAttribute("TrangthaiNoitru")]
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

		// Token: 0x17000D04 RID: 3332
		// (get) Token: 0x060020F8 RID: 8440 RVA: 0x0007FBCC File Offset: 0x0007DDCC
		// (set) Token: 0x060020F9 RID: 8441 RVA: 0x0007FBE9 File Offset: 0x0007DDE9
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

		// Token: 0x17000D05 RID: 3333
		// (get) Token: 0x060020FA RID: 8442 RVA: 0x0007FC00 File Offset: 0x0007DE00
		// (set) Token: 0x060020FB RID: 8443 RVA: 0x0007FC1D File Offset: 0x0007DE1D
		[XmlAttribute("TthaiThopNoitru")]
		[Bindable(true)]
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

		// Token: 0x17000D06 RID: 3334
		// (get) Token: 0x060020FC RID: 8444 RVA: 0x0007FC34 File Offset: 0x0007DE34
		// (set) Token: 0x060020FD RID: 8445 RVA: 0x0007FC51 File Offset: 0x0007DE51
		[Bindable(true)]
		[XmlAttribute("TthaiThanhtoannoitru")]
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

		// Token: 0x17000D07 RID: 3335
		// (get) Token: 0x060020FE RID: 8446 RVA: 0x0007FC68 File Offset: 0x0007DE68
		// (set) Token: 0x060020FF RID: 8447 RVA: 0x0007FC85 File Offset: 0x0007DE85
		[XmlAttribute("IdNhapvien")]
		[Bindable(true)]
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

		// Token: 0x17000D08 RID: 3336
		// (get) Token: 0x06002100 RID: 8448 RVA: 0x0007FC9C File Offset: 0x0007DE9C
		// (set) Token: 0x06002101 RID: 8449 RVA: 0x0007FCB9 File Offset: 0x0007DEB9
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

		// Token: 0x17000D09 RID: 3337
		// (get) Token: 0x06002102 RID: 8450 RVA: 0x0007FCD0 File Offset: 0x0007DED0
		// (set) Token: 0x06002103 RID: 8451 RVA: 0x0007FCED File Offset: 0x0007DEED
		[Bindable(true)]
		[XmlAttribute("NgayRavien")]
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

		// Token: 0x17000D0A RID: 3338
		// (get) Token: 0x06002104 RID: 8452 RVA: 0x0007FD04 File Offset: 0x0007DF04
		// (set) Token: 0x06002105 RID: 8453 RVA: 0x0007FD21 File Offset: 0x0007DF21
		[Bindable(true)]
		[XmlAttribute("SoRavien")]
		public string SoRavien
		{
			get
			{
				return base.GetColumnValue<string>(KcbLuotkham.Columns.SoRavien);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.SoRavien, value);
			}
		}

		// Token: 0x17000D0B RID: 3339
		// (get) Token: 0x06002106 RID: 8454 RVA: 0x0007FD34 File Offset: 0x0007DF34
		// (set) Token: 0x06002107 RID: 8455 RVA: 0x0007FD51 File Offset: 0x0007DF51
		[XmlAttribute("MotaNhapvien")]
		[Bindable(true)]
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

		// Token: 0x17000D0C RID: 3340
		// (get) Token: 0x06002108 RID: 8456 RVA: 0x0007FD64 File Offset: 0x0007DF64
		// (set) Token: 0x06002109 RID: 8457 RVA: 0x0007FD81 File Offset: 0x0007DF81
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

		// Token: 0x17000D0D RID: 3341
		// (get) Token: 0x0600210A RID: 8458 RVA: 0x0007FD98 File Offset: 0x0007DF98
		// (set) Token: 0x0600210B RID: 8459 RVA: 0x0007FDB5 File Offset: 0x0007DFB5
		[Bindable(true)]
		[XmlAttribute("IdKhoanoitru")]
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

		// Token: 0x17000D0E RID: 3342
		// (get) Token: 0x0600210C RID: 8460 RVA: 0x0007FDCC File Offset: 0x0007DFCC
		// (set) Token: 0x0600210D RID: 8461 RVA: 0x0007FDE9 File Offset: 0x0007DFE9
		[Bindable(true)]
		[XmlAttribute("IdBuong")]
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

		// Token: 0x17000D0F RID: 3343
		// (get) Token: 0x0600210E RID: 8462 RVA: 0x0007FE00 File Offset: 0x0007E000
		// (set) Token: 0x0600210F RID: 8463 RVA: 0x0007FE1D File Offset: 0x0007E01D
		[XmlAttribute("IdGiuong")]
		[Bindable(true)]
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

		// Token: 0x17000D10 RID: 3344
		// (get) Token: 0x06002110 RID: 8464 RVA: 0x0007FE34 File Offset: 0x0007E034
		// (set) Token: 0x06002111 RID: 8465 RVA: 0x0007FE51 File Offset: 0x0007E051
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

		// Token: 0x17000D11 RID: 3345
		// (get) Token: 0x06002112 RID: 8466 RVA: 0x0007FE68 File Offset: 0x0007E068
		// (set) Token: 0x06002113 RID: 8467 RVA: 0x0007FE85 File Offset: 0x0007E085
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

		// Token: 0x17000D12 RID: 3346
		// (get) Token: 0x06002114 RID: 8468 RVA: 0x0007FE9C File Offset: 0x0007E09C
		// (set) Token: 0x06002115 RID: 8469 RVA: 0x0007FEB9 File Offset: 0x0007E0B9
		[XmlAttribute("NgayNhanketquaCls")]
		[Bindable(true)]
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

		// Token: 0x17000D13 RID: 3347
		// (get) Token: 0x06002116 RID: 8470 RVA: 0x0007FED0 File Offset: 0x0007E0D0
		// (set) Token: 0x06002117 RID: 8471 RVA: 0x0007FEED File Offset: 0x0007E0ED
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

		// Token: 0x17000D14 RID: 3348
		// (get) Token: 0x06002118 RID: 8472 RVA: 0x0007FF00 File Offset: 0x0007E100
		// (set) Token: 0x06002119 RID: 8473 RVA: 0x0007FF1D File Offset: 0x0007E11D
		[XmlAttribute("BoVien")]
		[Bindable(true)]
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

		// Token: 0x17000D15 RID: 3349
		// (get) Token: 0x0600211A RID: 8474 RVA: 0x0007FF34 File Offset: 0x0007E134
		// (set) Token: 0x0600211B RID: 8475 RVA: 0x0007FF51 File Offset: 0x0007E151
		[Bindable(true)]
		[XmlAttribute("Email")]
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

		// Token: 0x17000D16 RID: 3350
		// (get) Token: 0x0600211C RID: 8476 RVA: 0x0007FF64 File Offset: 0x0007E164
		// (set) Token: 0x0600211D RID: 8477 RVA: 0x0007FF81 File Offset: 0x0007E181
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

		// Token: 0x17000D17 RID: 3351
		// (get) Token: 0x0600211E RID: 8478 RVA: 0x0007FF94 File Offset: 0x0007E194
		// (set) Token: 0x0600211F RID: 8479 RVA: 0x0007FFB1 File Offset: 0x0007E1B1
		[Bindable(true)]
		[XmlAttribute("GiayBhyt")]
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

		// Token: 0x17000D18 RID: 3352
		// (get) Token: 0x06002120 RID: 8480 RVA: 0x0007FFC8 File Offset: 0x0007E1C8
		// (set) Token: 0x06002121 RID: 8481 RVA: 0x0007FFE5 File Offset: 0x0007E1E5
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

		// Token: 0x17000D19 RID: 3353
		// (get) Token: 0x06002122 RID: 8482 RVA: 0x0007FFF8 File Offset: 0x0007E1F8
		// (set) Token: 0x06002123 RID: 8483 RVA: 0x00080015 File Offset: 0x0007E215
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

		// Token: 0x17000D1A RID: 3354
		// (get) Token: 0x06002124 RID: 8484 RVA: 0x00080028 File Offset: 0x0007E228
		// (set) Token: 0x06002125 RID: 8485 RVA: 0x00080045 File Offset: 0x0007E245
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

		// Token: 0x17000D1B RID: 3355
		// (get) Token: 0x06002126 RID: 8486 RVA: 0x00080058 File Offset: 0x0007E258
		// (set) Token: 0x06002127 RID: 8487 RVA: 0x00080075 File Offset: 0x0007E275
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

		// Token: 0x17000D1C RID: 3356
		// (get) Token: 0x06002128 RID: 8488 RVA: 0x00080088 File Offset: 0x0007E288
		// (set) Token: 0x06002129 RID: 8489 RVA: 0x000800A5 File Offset: 0x0007E2A5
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

		// Token: 0x17000D1D RID: 3357
		// (get) Token: 0x0600212A RID: 8490 RVA: 0x000800BC File Offset: 0x0007E2BC
		// (set) Token: 0x0600212B RID: 8491 RVA: 0x000800D9 File Offset: 0x0007E2D9
		[XmlAttribute("TenMaysua")]
		[Bindable(true)]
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

		// Token: 0x17000D1E RID: 3358
		// (get) Token: 0x0600212C RID: 8492 RVA: 0x000800EC File Offset: 0x0007E2EC
		// (set) Token: 0x0600212D RID: 8493 RVA: 0x00080109 File Offset: 0x0007E309
		[XmlAttribute("CachTao")]
		[Bindable(true)]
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

		// Token: 0x17000D1F RID: 3359
		// (get) Token: 0x0600212E RID: 8494 RVA: 0x00080120 File Offset: 0x0007E320
		// (set) Token: 0x0600212F RID: 8495 RVA: 0x0008013D File Offset: 0x0007E33D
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

		// Token: 0x17000D20 RID: 3360
		// (get) Token: 0x06002130 RID: 8496 RVA: 0x00080150 File Offset: 0x0007E350
		// (set) Token: 0x06002131 RID: 8497 RVA: 0x0008016D File Offset: 0x0007E36D
		[Bindable(true)]
		[XmlAttribute("MotaThem")]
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

		// Token: 0x17000D21 RID: 3361
		// (get) Token: 0x06002132 RID: 8498 RVA: 0x00080180 File Offset: 0x0007E380
		// (set) Token: 0x06002133 RID: 8499 RVA: 0x0008019D File Offset: 0x0007E39D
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

		// Token: 0x17000D22 RID: 3362
		// (get) Token: 0x06002134 RID: 8500 RVA: 0x000801B4 File Offset: 0x0007E3B4
		// (set) Token: 0x06002135 RID: 8501 RVA: 0x000801D1 File Offset: 0x0007E3D1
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

		// Token: 0x17000D23 RID: 3363
		// (get) Token: 0x06002136 RID: 8502 RVA: 0x000801E4 File Offset: 0x0007E3E4
		// (set) Token: 0x06002137 RID: 8503 RVA: 0x00080201 File Offset: 0x0007E401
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

		// Token: 0x17000D24 RID: 3364
		// (get) Token: 0x06002138 RID: 8504 RVA: 0x00080218 File Offset: 0x0007E418
		// (set) Token: 0x06002139 RID: 8505 RVA: 0x00080235 File Offset: 0x0007E435
		[XmlAttribute("NguoiSua")]
		[Bindable(true)]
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

		// Token: 0x17000D25 RID: 3365
		// (get) Token: 0x0600213A RID: 8506 RVA: 0x00080248 File Offset: 0x0007E448
		// (set) Token: 0x0600213B RID: 8507 RVA: 0x00080265 File Offset: 0x0007E465
		[Bindable(true)]
		[XmlAttribute("LastActionName")]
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

		// Token: 0x17000D26 RID: 3366
		// (get) Token: 0x0600213C RID: 8508 RVA: 0x00080278 File Offset: 0x0007E478
		// (set) Token: 0x0600213D RID: 8509 RVA: 0x00080295 File Offset: 0x0007E495
		[XmlAttribute("NgayDu5nam")]
		[Bindable(true)]
		public DateTime? NgayDu5nam
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbLuotkham.Columns.NgayDu5nam);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.NgayDu5nam, value);
			}
		}

		// Token: 0x17000D27 RID: 3367
		// (get) Token: 0x0600213E RID: 8510 RVA: 0x000802AC File Offset: 0x0007E4AC
		// (set) Token: 0x0600213F RID: 8511 RVA: 0x000802C9 File Offset: 0x0007E4C9
		[XmlAttribute("ChandoanChuyenden")]
		[Bindable(true)]
		public string ChandoanChuyenden
		{
			get
			{
				return base.GetColumnValue<string>(KcbLuotkham.Columns.ChandoanChuyenden);
			}
			set
			{
				base.SetColumnValue(KcbLuotkham.Columns.ChandoanChuyenden, value);
			}
		}

		// Token: 0x06002140 RID: 8512 RVA: 0x000802DC File Offset: 0x0007E4DC
		public static void Insert(string varMaLuotkham, long varIdBenhnhan, DateTime varNgayTiepdon, string varNguoiTiepdon, int varTuoi, byte varLoaiTuoi, short varIdDoituongKcb, string varMadoituongGia, string varMaDoituongKcb, byte? varIdLoaidoituongKcb, decimal? varPtramBhytGoc, decimal? varPtramBhyt, string varMatheBhyt, DateTime? varNgaybatdauBhyt, DateTime? varNgayketthucBhyt, string varNoicapBhyt, string varMaNoicapBhyt, string varMaDoituongBhyt, int? varMaQuyenloi, string varNoiDongtrusoKcbbd, string varMaKcbbd, byte? varDungTuyen, string varCmt, DateTime? varNgayThanhtoan, decimal? varLuongCoban, int? varTrangthaiCapcuu, string varTrieuChung, string varChanDoan, string varKetLuan, string varHuongDieutri, string varMabenhChinh, string varMabenhPhu, byte varHienthiBaocao, string varSoBenhAn, int? varSongayDieutri, short? varIdKhoatiepnhan, short? varSolanKham, int? varSttKham, byte? varNoitru, string varMaKhoaThuchien, string varChandoanKemtheo, string varNguoiKetthuc, DateTime? varNgayKetthuc, string varLydoKetthuc, string varDiaChi, string varDiachiBhyt, short? varIdBenhvienDen, short? varIdBenhvienDi, byte? varTthaiChuyenden, byte? varTthaiChuyendi, short? varIdBacsiChuyenvien, byte? varTrangthaiNgoaitru, byte varTrangthaiNoitru, byte varLocked, byte? varTthaiThopNoitru, byte? varTthaiThanhtoannoitru, long? varIdNhapvien, DateTime? varNgayNhapvien, DateTime? varNgayRavien, string varSoRavien, string varMotaNhapvien, long? varIdRavien, short? varIdKhoanoitru, short? varIdBuong, short? varIdGiuong, DateTime? varNgayKedon, DateTime? varNgayNhanthuoc, DateTime? varNgayNhanketquaCls, string varNoiGioithieu, byte? varBoVien, string varEmail, string varNhomBenhnhan, byte? varGiayBhyt, string varMadtuongSinhsong, string varIpMaytao, string varIpMaysua, string varTenMaytao, long? varIdLichsuDoituongKcb, string varTenMaysua, byte? varCachTao, string varKieuKham, string varMotaThem, DateTime varNgayTao, string varNguoiTao, DateTime? varNgaySua, string varNguoiSua, string varLastActionName, DateTime? varNgayDu5nam, string varChandoanChuyenden)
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
			kcbLuotkham.MotaThem = varMotaThem;
			kcbLuotkham.NgayTao = varNgayTao;
			kcbLuotkham.NguoiTao = varNguoiTao;
			kcbLuotkham.NgaySua = varNgaySua;
			kcbLuotkham.NguoiSua = varNguoiSua;
			kcbLuotkham.LastActionName = varLastActionName;
			kcbLuotkham.NgayDu5nam = varNgayDu5nam;
			kcbLuotkham.ChandoanChuyenden = varChandoanChuyenden;
			if (HttpContext.Current != null)
			{
				kcbLuotkham.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbLuotkham.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06002141 RID: 8513 RVA: 0x0008064C File Offset: 0x0007E84C
		public static void Update(string varMaLuotkham, long varIdBenhnhan, DateTime varNgayTiepdon, string varNguoiTiepdon, int varTuoi, byte varLoaiTuoi, short varIdDoituongKcb, string varMadoituongGia, string varMaDoituongKcb, byte? varIdLoaidoituongKcb, decimal? varPtramBhytGoc, decimal? varPtramBhyt, string varMatheBhyt, DateTime? varNgaybatdauBhyt, DateTime? varNgayketthucBhyt, string varNoicapBhyt, string varMaNoicapBhyt, string varMaDoituongBhyt, int? varMaQuyenloi, string varNoiDongtrusoKcbbd, string varMaKcbbd, byte? varDungTuyen, string varCmt, DateTime? varNgayThanhtoan, decimal? varLuongCoban, int? varTrangthaiCapcuu, string varTrieuChung, string varChanDoan, string varKetLuan, string varHuongDieutri, string varMabenhChinh, string varMabenhPhu, byte varHienthiBaocao, string varSoBenhAn, int? varSongayDieutri, short? varIdKhoatiepnhan, short? varSolanKham, int? varSttKham, byte? varNoitru, string varMaKhoaThuchien, string varChandoanKemtheo, string varNguoiKetthuc, DateTime? varNgayKetthuc, string varLydoKetthuc, string varDiaChi, string varDiachiBhyt, short? varIdBenhvienDen, short? varIdBenhvienDi, byte? varTthaiChuyenden, byte? varTthaiChuyendi, short? varIdBacsiChuyenvien, byte? varTrangthaiNgoaitru, byte varTrangthaiNoitru, byte varLocked, byte? varTthaiThopNoitru, byte? varTthaiThanhtoannoitru, long? varIdNhapvien, DateTime? varNgayNhapvien, DateTime? varNgayRavien, string varSoRavien, string varMotaNhapvien, long? varIdRavien, short? varIdKhoanoitru, short? varIdBuong, short? varIdGiuong, DateTime? varNgayKedon, DateTime? varNgayNhanthuoc, DateTime? varNgayNhanketquaCls, string varNoiGioithieu, byte? varBoVien, string varEmail, string varNhomBenhnhan, byte? varGiayBhyt, string varMadtuongSinhsong, string varIpMaytao, string varIpMaysua, string varTenMaytao, long? varIdLichsuDoituongKcb, string varTenMaysua, byte? varCachTao, string varKieuKham, string varMotaThem, DateTime varNgayTao, string varNguoiTao, DateTime? varNgaySua, string varNguoiSua, string varLastActionName, DateTime? varNgayDu5nam, string varChandoanChuyenden)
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
			kcbLuotkham.MotaThem = varMotaThem;
			kcbLuotkham.NgayTao = varNgayTao;
			kcbLuotkham.NguoiTao = varNguoiTao;
			kcbLuotkham.NgaySua = varNgaySua;
			kcbLuotkham.NguoiSua = varNguoiSua;
			kcbLuotkham.LastActionName = varLastActionName;
			kcbLuotkham.NgayDu5nam = varNgayDu5nam;
			kcbLuotkham.ChandoanChuyenden = varChandoanChuyenden;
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

		// Token: 0x17000D28 RID: 3368
		// (get) Token: 0x06002142 RID: 8514 RVA: 0x000809C4 File Offset: 0x0007EBC4
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[0];
			}
		}

		// Token: 0x17000D29 RID: 3369
		// (get) Token: 0x06002143 RID: 8515 RVA: 0x000809E8 File Offset: 0x0007EBE8
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[1];
			}
		}

		// Token: 0x17000D2A RID: 3370
		// (get) Token: 0x06002144 RID: 8516 RVA: 0x00080A0C File Offset: 0x0007EC0C
		public static TableSchema.TableColumn NgayTiepdonColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[2];
			}
		}

		// Token: 0x17000D2B RID: 3371
		// (get) Token: 0x06002145 RID: 8517 RVA: 0x00080A30 File Offset: 0x0007EC30
		public static TableSchema.TableColumn NguoiTiepdonColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[3];
			}
		}

		// Token: 0x17000D2C RID: 3372
		// (get) Token: 0x06002146 RID: 8518 RVA: 0x00080A54 File Offset: 0x0007EC54
		public static TableSchema.TableColumn TuoiColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[4];
			}
		}

		// Token: 0x17000D2D RID: 3373
		// (get) Token: 0x06002147 RID: 8519 RVA: 0x00080A78 File Offset: 0x0007EC78
		public static TableSchema.TableColumn LoaiTuoiColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[5];
			}
		}

		// Token: 0x17000D2E RID: 3374
		// (get) Token: 0x06002148 RID: 8520 RVA: 0x00080A9C File Offset: 0x0007EC9C
		public static TableSchema.TableColumn IdDoituongKcbColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[6];
			}
		}

		// Token: 0x17000D2F RID: 3375
		// (get) Token: 0x06002149 RID: 8521 RVA: 0x00080AC0 File Offset: 0x0007ECC0
		public static TableSchema.TableColumn MadoituongGiaColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[7];
			}
		}

		// Token: 0x17000D30 RID: 3376
		// (get) Token: 0x0600214A RID: 8522 RVA: 0x00080AE4 File Offset: 0x0007ECE4
		public static TableSchema.TableColumn MaDoituongKcbColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[8];
			}
		}

		// Token: 0x17000D31 RID: 3377
		// (get) Token: 0x0600214B RID: 8523 RVA: 0x00080B08 File Offset: 0x0007ED08
		public static TableSchema.TableColumn IdLoaidoituongKcbColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[9];
			}
		}

		// Token: 0x17000D32 RID: 3378
		// (get) Token: 0x0600214C RID: 8524 RVA: 0x00080B2C File Offset: 0x0007ED2C
		public static TableSchema.TableColumn PtramBhytGocColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[10];
			}
		}

		// Token: 0x17000D33 RID: 3379
		// (get) Token: 0x0600214D RID: 8525 RVA: 0x00080B50 File Offset: 0x0007ED50
		public static TableSchema.TableColumn PtramBhytColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[11];
			}
		}

		// Token: 0x17000D34 RID: 3380
		// (get) Token: 0x0600214E RID: 8526 RVA: 0x00080B74 File Offset: 0x0007ED74
		public static TableSchema.TableColumn MatheBhytColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[12];
			}
		}

		// Token: 0x17000D35 RID: 3381
		// (get) Token: 0x0600214F RID: 8527 RVA: 0x00080B98 File Offset: 0x0007ED98
		public static TableSchema.TableColumn NgaybatdauBhytColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[13];
			}
		}

		// Token: 0x17000D36 RID: 3382
		// (get) Token: 0x06002150 RID: 8528 RVA: 0x00080BBC File Offset: 0x0007EDBC
		public static TableSchema.TableColumn NgayketthucBhytColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[14];
			}
		}

		// Token: 0x17000D37 RID: 3383
		// (get) Token: 0x06002151 RID: 8529 RVA: 0x00080BE0 File Offset: 0x0007EDE0
		public static TableSchema.TableColumn NoicapBhytColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[15];
			}
		}

		// Token: 0x17000D38 RID: 3384
		// (get) Token: 0x06002152 RID: 8530 RVA: 0x00080C04 File Offset: 0x0007EE04
		public static TableSchema.TableColumn MaNoicapBhytColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[16];
			}
		}

		// Token: 0x17000D39 RID: 3385
		// (get) Token: 0x06002153 RID: 8531 RVA: 0x00080C28 File Offset: 0x0007EE28
		public static TableSchema.TableColumn MaDoituongBhytColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[17];
			}
		}

		// Token: 0x17000D3A RID: 3386
		// (get) Token: 0x06002154 RID: 8532 RVA: 0x00080C4C File Offset: 0x0007EE4C
		public static TableSchema.TableColumn MaQuyenloiColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[18];
			}
		}

		// Token: 0x17000D3B RID: 3387
		// (get) Token: 0x06002155 RID: 8533 RVA: 0x00080C70 File Offset: 0x0007EE70
		public static TableSchema.TableColumn NoiDongtrusoKcbbdColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[19];
			}
		}

		// Token: 0x17000D3C RID: 3388
		// (get) Token: 0x06002156 RID: 8534 RVA: 0x00080C94 File Offset: 0x0007EE94
		public static TableSchema.TableColumn MaKcbbdColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[20];
			}
		}

		// Token: 0x17000D3D RID: 3389
		// (get) Token: 0x06002157 RID: 8535 RVA: 0x00080CB8 File Offset: 0x0007EEB8
		public static TableSchema.TableColumn DungTuyenColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[21];
			}
		}

		// Token: 0x17000D3E RID: 3390
		// (get) Token: 0x06002158 RID: 8536 RVA: 0x00080CDC File Offset: 0x0007EEDC
		public static TableSchema.TableColumn CmtColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[22];
			}
		}

		// Token: 0x17000D3F RID: 3391
		// (get) Token: 0x06002159 RID: 8537 RVA: 0x00080D00 File Offset: 0x0007EF00
		public static TableSchema.TableColumn NgayThanhtoanColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[23];
			}
		}

		// Token: 0x17000D40 RID: 3392
		// (get) Token: 0x0600215A RID: 8538 RVA: 0x00080D24 File Offset: 0x0007EF24
		public static TableSchema.TableColumn LuongCobanColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[24];
			}
		}

		// Token: 0x17000D41 RID: 3393
		// (get) Token: 0x0600215B RID: 8539 RVA: 0x00080D48 File Offset: 0x0007EF48
		public static TableSchema.TableColumn TrangthaiCapcuuColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[25];
			}
		}

		// Token: 0x17000D42 RID: 3394
		// (get) Token: 0x0600215C RID: 8540 RVA: 0x00080D6C File Offset: 0x0007EF6C
		public static TableSchema.TableColumn TrieuChungColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[26];
			}
		}

		// Token: 0x17000D43 RID: 3395
		// (get) Token: 0x0600215D RID: 8541 RVA: 0x00080D90 File Offset: 0x0007EF90
		public static TableSchema.TableColumn ChanDoanColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[27];
			}
		}

		// Token: 0x17000D44 RID: 3396
		// (get) Token: 0x0600215E RID: 8542 RVA: 0x00080DB4 File Offset: 0x0007EFB4
		public static TableSchema.TableColumn KetLuanColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[28];
			}
		}

		// Token: 0x17000D45 RID: 3397
		// (get) Token: 0x0600215F RID: 8543 RVA: 0x00080DD8 File Offset: 0x0007EFD8
		public static TableSchema.TableColumn HuongDieutriColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[29];
			}
		}

		// Token: 0x17000D46 RID: 3398
		// (get) Token: 0x06002160 RID: 8544 RVA: 0x00080DFC File Offset: 0x0007EFFC
		public static TableSchema.TableColumn MabenhChinhColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[30];
			}
		}

		// Token: 0x17000D47 RID: 3399
		// (get) Token: 0x06002161 RID: 8545 RVA: 0x00080E20 File Offset: 0x0007F020
		public static TableSchema.TableColumn MabenhPhuColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[31];
			}
		}

		// Token: 0x17000D48 RID: 3400
		// (get) Token: 0x06002162 RID: 8546 RVA: 0x00080E44 File Offset: 0x0007F044
		public static TableSchema.TableColumn HienthiBaocaoColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[32];
			}
		}

		// Token: 0x17000D49 RID: 3401
		// (get) Token: 0x06002163 RID: 8547 RVA: 0x00080E68 File Offset: 0x0007F068
		public static TableSchema.TableColumn SoBenhAnColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[33];
			}
		}

		// Token: 0x17000D4A RID: 3402
		// (get) Token: 0x06002164 RID: 8548 RVA: 0x00080E8C File Offset: 0x0007F08C
		public static TableSchema.TableColumn SongayDieutriColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[34];
			}
		}

		// Token: 0x17000D4B RID: 3403
		// (get) Token: 0x06002165 RID: 8549 RVA: 0x00080EB0 File Offset: 0x0007F0B0
		public static TableSchema.TableColumn IdKhoatiepnhanColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[35];
			}
		}

		// Token: 0x17000D4C RID: 3404
		// (get) Token: 0x06002166 RID: 8550 RVA: 0x00080ED4 File Offset: 0x0007F0D4
		public static TableSchema.TableColumn SolanKhamColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[36];
			}
		}

		// Token: 0x17000D4D RID: 3405
		// (get) Token: 0x06002167 RID: 8551 RVA: 0x00080EF8 File Offset: 0x0007F0F8
		public static TableSchema.TableColumn SttKhamColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[37];
			}
		}

		// Token: 0x17000D4E RID: 3406
		// (get) Token: 0x06002168 RID: 8552 RVA: 0x00080F1C File Offset: 0x0007F11C
		public static TableSchema.TableColumn NoitruColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[38];
			}
		}

		// Token: 0x17000D4F RID: 3407
		// (get) Token: 0x06002169 RID: 8553 RVA: 0x00080F40 File Offset: 0x0007F140
		public static TableSchema.TableColumn MaKhoaThuchienColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[39];
			}
		}

		// Token: 0x17000D50 RID: 3408
		// (get) Token: 0x0600216A RID: 8554 RVA: 0x00080F64 File Offset: 0x0007F164
		public static TableSchema.TableColumn ChandoanKemtheoColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[40];
			}
		}

		// Token: 0x17000D51 RID: 3409
		// (get) Token: 0x0600216B RID: 8555 RVA: 0x00080F88 File Offset: 0x0007F188
		public static TableSchema.TableColumn NguoiKetthucColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[41];
			}
		}

		// Token: 0x17000D52 RID: 3410
		// (get) Token: 0x0600216C RID: 8556 RVA: 0x00080FAC File Offset: 0x0007F1AC
		public static TableSchema.TableColumn NgayKetthucColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[42];
			}
		}

		// Token: 0x17000D53 RID: 3411
		// (get) Token: 0x0600216D RID: 8557 RVA: 0x00080FD0 File Offset: 0x0007F1D0
		public static TableSchema.TableColumn LydoKetthucColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[43];
			}
		}

		// Token: 0x17000D54 RID: 3412
		// (get) Token: 0x0600216E RID: 8558 RVA: 0x00080FF4 File Offset: 0x0007F1F4
		public static TableSchema.TableColumn DiaChiColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[44];
			}
		}

		// Token: 0x17000D55 RID: 3413
		// (get) Token: 0x0600216F RID: 8559 RVA: 0x00081018 File Offset: 0x0007F218
		public static TableSchema.TableColumn DiachiBhytColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[45];
			}
		}

		// Token: 0x17000D56 RID: 3414
		// (get) Token: 0x06002170 RID: 8560 RVA: 0x0008103C File Offset: 0x0007F23C
		public static TableSchema.TableColumn IdBenhvienDenColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[46];
			}
		}

		// Token: 0x17000D57 RID: 3415
		// (get) Token: 0x06002171 RID: 8561 RVA: 0x00081060 File Offset: 0x0007F260
		public static TableSchema.TableColumn IdBenhvienDiColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[47];
			}
		}

		// Token: 0x17000D58 RID: 3416
		// (get) Token: 0x06002172 RID: 8562 RVA: 0x00081084 File Offset: 0x0007F284
		public static TableSchema.TableColumn TthaiChuyendenColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[48];
			}
		}

		// Token: 0x17000D59 RID: 3417
		// (get) Token: 0x06002173 RID: 8563 RVA: 0x000810A8 File Offset: 0x0007F2A8
		public static TableSchema.TableColumn TthaiChuyendiColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[49];
			}
		}

		// Token: 0x17000D5A RID: 3418
		// (get) Token: 0x06002174 RID: 8564 RVA: 0x000810CC File Offset: 0x0007F2CC
		public static TableSchema.TableColumn IdBacsiChuyenvienColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[50];
			}
		}

		// Token: 0x17000D5B RID: 3419
		// (get) Token: 0x06002175 RID: 8565 RVA: 0x000810F0 File Offset: 0x0007F2F0
		public static TableSchema.TableColumn TrangthaiNgoaitruColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[51];
			}
		}

		// Token: 0x17000D5C RID: 3420
		// (get) Token: 0x06002176 RID: 8566 RVA: 0x00081114 File Offset: 0x0007F314
		public static TableSchema.TableColumn TrangthaiNoitruColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[52];
			}
		}

		// Token: 0x17000D5D RID: 3421
		// (get) Token: 0x06002177 RID: 8567 RVA: 0x00081138 File Offset: 0x0007F338
		public static TableSchema.TableColumn LockedColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[53];
			}
		}

		// Token: 0x17000D5E RID: 3422
		// (get) Token: 0x06002178 RID: 8568 RVA: 0x0008115C File Offset: 0x0007F35C
		public static TableSchema.TableColumn TthaiThopNoitruColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[54];
			}
		}

		// Token: 0x17000D5F RID: 3423
		// (get) Token: 0x06002179 RID: 8569 RVA: 0x00081180 File Offset: 0x0007F380
		public static TableSchema.TableColumn TthaiThanhtoannoitruColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[55];
			}
		}

		// Token: 0x17000D60 RID: 3424
		// (get) Token: 0x0600217A RID: 8570 RVA: 0x000811A4 File Offset: 0x0007F3A4
		public static TableSchema.TableColumn IdNhapvienColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[56];
			}
		}

		// Token: 0x17000D61 RID: 3425
		// (get) Token: 0x0600217B RID: 8571 RVA: 0x000811C8 File Offset: 0x0007F3C8
		public static TableSchema.TableColumn NgayNhapvienColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[57];
			}
		}

		// Token: 0x17000D62 RID: 3426
		// (get) Token: 0x0600217C RID: 8572 RVA: 0x000811EC File Offset: 0x0007F3EC
		public static TableSchema.TableColumn NgayRavienColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[58];
			}
		}

		// Token: 0x17000D63 RID: 3427
		// (get) Token: 0x0600217D RID: 8573 RVA: 0x00081210 File Offset: 0x0007F410
		public static TableSchema.TableColumn SoRavienColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[59];
			}
		}

		// Token: 0x17000D64 RID: 3428
		// (get) Token: 0x0600217E RID: 8574 RVA: 0x00081234 File Offset: 0x0007F434
		public static TableSchema.TableColumn MotaNhapvienColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[60];
			}
		}

		// Token: 0x17000D65 RID: 3429
		// (get) Token: 0x0600217F RID: 8575 RVA: 0x00081258 File Offset: 0x0007F458
		public static TableSchema.TableColumn IdRavienColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[61];
			}
		}

		// Token: 0x17000D66 RID: 3430
		// (get) Token: 0x06002180 RID: 8576 RVA: 0x0008127C File Offset: 0x0007F47C
		public static TableSchema.TableColumn IdKhoanoitruColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[62];
			}
		}

		// Token: 0x17000D67 RID: 3431
		// (get) Token: 0x06002181 RID: 8577 RVA: 0x000812A0 File Offset: 0x0007F4A0
		public static TableSchema.TableColumn IdBuongColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[63];
			}
		}

		// Token: 0x17000D68 RID: 3432
		// (get) Token: 0x06002182 RID: 8578 RVA: 0x000812C4 File Offset: 0x0007F4C4
		public static TableSchema.TableColumn IdGiuongColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[64];
			}
		}

		// Token: 0x17000D69 RID: 3433
		// (get) Token: 0x06002183 RID: 8579 RVA: 0x000812E8 File Offset: 0x0007F4E8
		public static TableSchema.TableColumn NgayKedonColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[65];
			}
		}

		// Token: 0x17000D6A RID: 3434
		// (get) Token: 0x06002184 RID: 8580 RVA: 0x0008130C File Offset: 0x0007F50C
		public static TableSchema.TableColumn NgayNhanthuocColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[66];
			}
		}

		// Token: 0x17000D6B RID: 3435
		// (get) Token: 0x06002185 RID: 8581 RVA: 0x00081330 File Offset: 0x0007F530
		public static TableSchema.TableColumn NgayNhanketquaClsColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[67];
			}
		}

		// Token: 0x17000D6C RID: 3436
		// (get) Token: 0x06002186 RID: 8582 RVA: 0x00081354 File Offset: 0x0007F554
		public static TableSchema.TableColumn NoiGioithieuColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[68];
			}
		}

		// Token: 0x17000D6D RID: 3437
		// (get) Token: 0x06002187 RID: 8583 RVA: 0x00081378 File Offset: 0x0007F578
		public static TableSchema.TableColumn BoVienColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[69];
			}
		}

		// Token: 0x17000D6E RID: 3438
		// (get) Token: 0x06002188 RID: 8584 RVA: 0x0008139C File Offset: 0x0007F59C
		public static TableSchema.TableColumn EmailColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[70];
			}
		}

		// Token: 0x17000D6F RID: 3439
		// (get) Token: 0x06002189 RID: 8585 RVA: 0x000813C0 File Offset: 0x0007F5C0
		public static TableSchema.TableColumn NhomBenhnhanColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[71];
			}
		}

		// Token: 0x17000D70 RID: 3440
		// (get) Token: 0x0600218A RID: 8586 RVA: 0x000813E4 File Offset: 0x0007F5E4
		public static TableSchema.TableColumn GiayBhytColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[72];
			}
		}

		// Token: 0x17000D71 RID: 3441
		// (get) Token: 0x0600218B RID: 8587 RVA: 0x00081408 File Offset: 0x0007F608
		public static TableSchema.TableColumn MadtuongSinhsongColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[73];
			}
		}

		// Token: 0x17000D72 RID: 3442
		// (get) Token: 0x0600218C RID: 8588 RVA: 0x0008142C File Offset: 0x0007F62C
		public static TableSchema.TableColumn IpMaytaoColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[74];
			}
		}

		// Token: 0x17000D73 RID: 3443
		// (get) Token: 0x0600218D RID: 8589 RVA: 0x00081450 File Offset: 0x0007F650
		public static TableSchema.TableColumn IpMaysuaColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[75];
			}
		}

		// Token: 0x17000D74 RID: 3444
		// (get) Token: 0x0600218E RID: 8590 RVA: 0x00081474 File Offset: 0x0007F674
		public static TableSchema.TableColumn TenMaytaoColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[76];
			}
		}

		// Token: 0x17000D75 RID: 3445
		// (get) Token: 0x0600218F RID: 8591 RVA: 0x00081498 File Offset: 0x0007F698
		public static TableSchema.TableColumn IdLichsuDoituongKcbColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[77];
			}
		}

		// Token: 0x17000D76 RID: 3446
		// (get) Token: 0x06002190 RID: 8592 RVA: 0x000814BC File Offset: 0x0007F6BC
		public static TableSchema.TableColumn TenMaysuaColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[78];
			}
		}

		// Token: 0x17000D77 RID: 3447
		// (get) Token: 0x06002191 RID: 8593 RVA: 0x000814E0 File Offset: 0x0007F6E0
		public static TableSchema.TableColumn CachTaoColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[79];
			}
		}

		// Token: 0x17000D78 RID: 3448
		// (get) Token: 0x06002192 RID: 8594 RVA: 0x00081504 File Offset: 0x0007F704
		public static TableSchema.TableColumn KieuKhamColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[80];
			}
		}

		// Token: 0x17000D79 RID: 3449
		// (get) Token: 0x06002193 RID: 8595 RVA: 0x00081528 File Offset: 0x0007F728
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[81];
			}
		}

		// Token: 0x17000D7A RID: 3450
		// (get) Token: 0x06002194 RID: 8596 RVA: 0x0008154C File Offset: 0x0007F74C
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[82];
			}
		}

		// Token: 0x17000D7B RID: 3451
		// (get) Token: 0x06002195 RID: 8597 RVA: 0x00081570 File Offset: 0x0007F770
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[83];
			}
		}

		// Token: 0x17000D7C RID: 3452
		// (get) Token: 0x06002196 RID: 8598 RVA: 0x00081594 File Offset: 0x0007F794
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[84];
			}
		}

		// Token: 0x17000D7D RID: 3453
		// (get) Token: 0x06002197 RID: 8599 RVA: 0x000815B8 File Offset: 0x0007F7B8
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[85];
			}
		}

		// Token: 0x17000D7E RID: 3454
		// (get) Token: 0x06002198 RID: 8600 RVA: 0x000815DC File Offset: 0x0007F7DC
		public static TableSchema.TableColumn LastActionNameColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[86];
			}
		}

		// Token: 0x17000D7F RID: 3455
		// (get) Token: 0x06002199 RID: 8601 RVA: 0x00081600 File Offset: 0x0007F800
		public static TableSchema.TableColumn NgayDu5namColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[87];
			}
		}

		// Token: 0x17000D80 RID: 3456
		// (get) Token: 0x0600219A RID: 8602 RVA: 0x00081624 File Offset: 0x0007F824
		public static TableSchema.TableColumn ChandoanChuyendenColumn
		{
			get
			{
				return KcbLuotkham.Schema.Columns[88];
			}
		}

		// Token: 0x0600219B RID: 8603 RVA: 0x00081648 File Offset: 0x0007F848
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x0600219C RID: 8604 RVA: 0x00081660 File Offset: 0x0007F860
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x0600219D RID: 8605 RVA: 0x00081678 File Offset: 0x0007F878
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x0600219E RID: 8606 RVA: 0x00081680 File Offset: 0x0007F880
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600219F RID: 8607 RVA: 0x00081689 File Offset: 0x0007F889
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060021A0 RID: 8608 RVA: 0x00081692 File Offset: 0x0007F892
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060021A1 RID: 8609 RVA: 0x0008169C File Offset: 0x0007F89C
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060021A2 RID: 8610 RVA: 0x000816B4 File Offset: 0x0007F8B4
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060021A3 RID: 8611 RVA: 0x000816CC File Offset: 0x0007F8CC
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060021A4 RID: 8612 RVA: 0x000816E4 File Offset: 0x0007F8E4
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060021A5 RID: 8613 RVA: 0x000816FC File Offset: 0x0007F8FC
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060021A6 RID: 8614 RVA: 0x00081714 File Offset: 0x0007F914
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060021A7 RID: 8615 RVA: 0x0008172B File Offset: 0x0007F92B
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060021A8 RID: 8616 RVA: 0x00081733 File Offset: 0x0007F933
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060021A9 RID: 8617 RVA: 0x0008173B File Offset: 0x0007F93B
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060021AA RID: 8618 RVA: 0x00081744 File Offset: 0x0007F944
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060021AB RID: 8619 RVA: 0x0008175C File Offset: 0x0007F95C
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060021AC RID: 8620 RVA: 0x00081774 File Offset: 0x0007F974
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060021AD RID: 8621 RVA: 0x0008178C File Offset: 0x0007F98C
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060021AE RID: 8622 RVA: 0x000817A3 File Offset: 0x0007F9A3
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060021AF RID: 8623 RVA: 0x000817B0 File Offset: 0x0007F9B0
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060021B0 RID: 8624 RVA: 0x000817C8 File Offset: 0x0007F9C8
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060021B1 RID: 8625 RVA: 0x000817E0 File Offset: 0x0007F9E0
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060021B2 RID: 8626 RVA: 0x000817F8 File Offset: 0x0007F9F8
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060021B3 RID: 8627 RVA: 0x00081810 File Offset: 0x0007FA10
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060021B4 RID: 8628 RVA: 0x00081828 File Offset: 0x0007FA28
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060021B5 RID: 8629 RVA: 0x00081834 File Offset: 0x0007FA34
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060021B6 RID: 8630 RVA: 0x0008184B File Offset: 0x0007FA4B
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060021B7 RID: 8631 RVA: 0x00081854 File Offset: 0x0007FA54
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060021B8 RID: 8632 RVA: 0x00081860 File Offset: 0x0007FA60
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060021B9 RID: 8633 RVA: 0x00081877 File Offset: 0x0007FA77
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060021BA RID: 8634 RVA: 0x0008187F File Offset: 0x0007FA7F
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060021BB RID: 8635 RVA: 0x00081887 File Offset: 0x0007FA87
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060021BC RID: 8636 RVA: 0x00081890 File Offset: 0x0007FA90
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060021BD RID: 8637 RVA: 0x000818A7 File Offset: 0x0007FAA7
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x060021BE RID: 8638 RVA: 0x000818B0 File Offset: 0x0007FAB0
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060021BF RID: 8639 RVA: 0x000818C7 File Offset: 0x0007FAC7
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x060021C0 RID: 8640 RVA: 0x000818D0 File Offset: 0x0007FAD0
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060021C1 RID: 8641 RVA: 0x000818E8 File Offset: 0x0007FAE8
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060021C2 RID: 8642 RVA: 0x00081900 File Offset: 0x0007FB00
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020000F4 RID: 244
		public struct Columns
		{
			// Token: 0x0400071E RID: 1822
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x0400071F RID: 1823
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x04000720 RID: 1824
			public static string NgayTiepdon = "ngay_tiepdon";

			// Token: 0x04000721 RID: 1825
			public static string NguoiTiepdon = "nguoi_tiepdon";

			// Token: 0x04000722 RID: 1826
			public static string Tuoi = "tuoi";

			// Token: 0x04000723 RID: 1827
			public static string LoaiTuoi = "loai_tuoi";

			// Token: 0x04000724 RID: 1828
			public static string IdDoituongKcb = "id_doituong_kcb";

			// Token: 0x04000725 RID: 1829
			public static string MadoituongGia = "madoituong_gia";

			// Token: 0x04000726 RID: 1830
			public static string MaDoituongKcb = "ma_doituong_kcb";

			// Token: 0x04000727 RID: 1831
			public static string IdLoaidoituongKcb = "id_loaidoituong_kcb";

			// Token: 0x04000728 RID: 1832
			public static string PtramBhytGoc = "ptram_bhyt_goc";

			// Token: 0x04000729 RID: 1833
			public static string PtramBhyt = "ptram_bhyt";

			// Token: 0x0400072A RID: 1834
			public static string MatheBhyt = "mathe_bhyt";

			// Token: 0x0400072B RID: 1835
			public static string NgaybatdauBhyt = "ngaybatdau_bhyt";

			// Token: 0x0400072C RID: 1836
			public static string NgayketthucBhyt = "ngayketthuc_bhyt";

			// Token: 0x0400072D RID: 1837
			public static string NoicapBhyt = "noicap_bhyt";

			// Token: 0x0400072E RID: 1838
			public static string MaNoicapBhyt = "ma_noicap_bhyt";

			// Token: 0x0400072F RID: 1839
			public static string MaDoituongBhyt = "ma_doituong_bhyt";

			// Token: 0x04000730 RID: 1840
			public static string MaQuyenloi = "ma_quyenloi";

			// Token: 0x04000731 RID: 1841
			public static string NoiDongtrusoKcbbd = "noi_dongtruso_kcbbd";

			// Token: 0x04000732 RID: 1842
			public static string MaKcbbd = "ma_kcbbd";

			// Token: 0x04000733 RID: 1843
			public static string DungTuyen = "dung_tuyen";

			// Token: 0x04000734 RID: 1844
			public static string Cmt = "CMT";

			// Token: 0x04000735 RID: 1845
			public static string NgayThanhtoan = "ngay_thanhtoan";

			// Token: 0x04000736 RID: 1846
			public static string LuongCoban = "luong_coban";

			// Token: 0x04000737 RID: 1847
			public static string TrangthaiCapcuu = "trangthai_capcuu";

			// Token: 0x04000738 RID: 1848
			public static string TrieuChung = "trieu_chung";

			// Token: 0x04000739 RID: 1849
			public static string ChanDoan = "chan_doan";

			// Token: 0x0400073A RID: 1850
			public static string KetLuan = "ket_luan";

			// Token: 0x0400073B RID: 1851
			public static string HuongDieutri = "huong_dieutri";

			// Token: 0x0400073C RID: 1852
			public static string MabenhChinh = "mabenh_chinh";

			// Token: 0x0400073D RID: 1853
			public static string MabenhPhu = "mabenh_phu";

			// Token: 0x0400073E RID: 1854
			public static string HienthiBaocao = "hienthi_baocao";

			// Token: 0x0400073F RID: 1855
			public static string SoBenhAn = "so_benh_an";

			// Token: 0x04000740 RID: 1856
			public static string SongayDieutri = "songay_dieutri";

			// Token: 0x04000741 RID: 1857
			public static string IdKhoatiepnhan = "id_khoatiepnhan";

			// Token: 0x04000742 RID: 1858
			public static string SolanKham = "solan_kham";

			// Token: 0x04000743 RID: 1859
			public static string SttKham = "stt_kham";

			// Token: 0x04000744 RID: 1860
			public static string Noitru = "noitru";

			// Token: 0x04000745 RID: 1861
			public static string MaKhoaThuchien = "ma_khoa_thuchien";

			// Token: 0x04000746 RID: 1862
			public static string ChandoanKemtheo = "chandoan_kemtheo";

			// Token: 0x04000747 RID: 1863
			public static string NguoiKetthuc = "nguoi_ketthuc";

			// Token: 0x04000748 RID: 1864
			public static string NgayKetthuc = "ngay_ketthuc";

			// Token: 0x04000749 RID: 1865
			public static string LydoKetthuc = "Lydo_ketthuc";

			// Token: 0x0400074A RID: 1866
			public static string DiaChi = "dia_chi";

			// Token: 0x0400074B RID: 1867
			public static string DiachiBhyt = "diachi_bhyt";

			// Token: 0x0400074C RID: 1868
			public static string IdBenhvienDen = "id_benhvien_den";

			// Token: 0x0400074D RID: 1869
			public static string IdBenhvienDi = "id_benhvien_di";

			// Token: 0x0400074E RID: 1870
			public static string TthaiChuyenden = "tthai_chuyenden";

			// Token: 0x0400074F RID: 1871
			public static string TthaiChuyendi = "tthai_chuyendi";

			// Token: 0x04000750 RID: 1872
			public static string IdBacsiChuyenvien = "id_bacsi_chuyenvien";

			// Token: 0x04000751 RID: 1873
			public static string TrangthaiNgoaitru = "trangthai_ngoaitru";

			// Token: 0x04000752 RID: 1874
			public static string TrangthaiNoitru = "trangthai_noitru";

			// Token: 0x04000753 RID: 1875
			public static string Locked = "Locked";

			// Token: 0x04000754 RID: 1876
			public static string TthaiThopNoitru = "tthai_thop_noitru";

			// Token: 0x04000755 RID: 1877
			public static string TthaiThanhtoannoitru = "tthai_thanhtoannoitru";

			// Token: 0x04000756 RID: 1878
			public static string IdNhapvien = "id_nhapvien";

			// Token: 0x04000757 RID: 1879
			public static string NgayNhapvien = "ngay_nhapvien";

			// Token: 0x04000758 RID: 1880
			public static string NgayRavien = "ngay_ravien";

			// Token: 0x04000759 RID: 1881
			public static string SoRavien = "so_ravien";

			// Token: 0x0400075A RID: 1882
			public static string MotaNhapvien = "mota_nhapvien";

			// Token: 0x0400075B RID: 1883
			public static string IdRavien = "id_ravien";

			// Token: 0x0400075C RID: 1884
			public static string IdKhoanoitru = "id_khoanoitru";

			// Token: 0x0400075D RID: 1885
			public static string IdBuong = "id_buong";

			// Token: 0x0400075E RID: 1886
			public static string IdGiuong = "id_giuong";

			// Token: 0x0400075F RID: 1887
			public static string NgayKedon = "ngay_kedon";

			// Token: 0x04000760 RID: 1888
			public static string NgayNhanthuoc = "ngay_nhanthuoc";

			// Token: 0x04000761 RID: 1889
			public static string NgayNhanketquaCls = "ngay_nhanketqua_cls";

			// Token: 0x04000762 RID: 1890
			public static string NoiGioithieu = "noi_gioithieu";

			// Token: 0x04000763 RID: 1891
			public static string BoVien = "bo_vien";

			// Token: 0x04000764 RID: 1892
			public static string Email = "email";

			// Token: 0x04000765 RID: 1893
			public static string NhomBenhnhan = "nhom_benhnhan";

			// Token: 0x04000766 RID: 1894
			public static string GiayBhyt = "giay_bhyt";

			// Token: 0x04000767 RID: 1895
			public static string MadtuongSinhsong = "madtuong_sinhsong";

			// Token: 0x04000768 RID: 1896
			public static string IpMaytao = "ip_maytao";

			// Token: 0x04000769 RID: 1897
			public static string IpMaysua = "ip_maysua";

			// Token: 0x0400076A RID: 1898
			public static string TenMaytao = "ten_maytao";

			// Token: 0x0400076B RID: 1899
			public static string IdLichsuDoituongKcb = "id_lichsu_doituong_Kcb";

			// Token: 0x0400076C RID: 1900
			public static string TenMaysua = "ten_maysua";

			// Token: 0x0400076D RID: 1901
			public static string CachTao = "cach_tao";

			// Token: 0x0400076E RID: 1902
			public static string KieuKham = "kieu_kham";

			// Token: 0x0400076F RID: 1903
			public static string MotaThem = "mota_them";

			// Token: 0x04000770 RID: 1904
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000771 RID: 1905
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000772 RID: 1906
			public static string NgaySua = "ngay_sua";

			// Token: 0x04000773 RID: 1907
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000774 RID: 1908
			public static string LastActionName = "LastActionName";

			// Token: 0x04000775 RID: 1909
			public static string NgayDu5nam = "ngay_du5nam";

			// Token: 0x04000776 RID: 1910
			public static string ChandoanChuyenden = "chandoan_chuyenden";
		}
	}
}
