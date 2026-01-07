using System;
using System.ComponentModel;
using System.Data;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000226 RID: 550
	[Serializable]
	public class VKcbChidinhcl : ReadOnlyRecord<VKcbChidinhcl>, IReadOnlyRecord
	{
		// Token: 0x06004018 RID: 16408 RVA: 0x000F946C File Offset: 0x000F766C
		protected static void SetSQLProps()
		{
			VKcbChidinhcl.GetTableSchema();
		}

		// Token: 0x17001530 RID: 5424
		// (get) Token: 0x06004019 RID: 16409 RVA: 0x000F9478 File Offset: 0x000F7678
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<VKcbChidinhcl>.BaseSchema == null)
				{
					VKcbChidinhcl.SetSQLProps();
				}
				return RecordBase<VKcbChidinhcl>.BaseSchema;
			}
		}

		// Token: 0x0600401A RID: 16410 RVA: 0x000F94A8 File Offset: 0x000F76A8
		private static void GetTableSchema()
		{
			if (!RecordBase<VKcbChidinhcl>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("v_kcb_chidinhcls", TableType.View, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_chidinh";
				tableColumn.DataType = DbType.Int64;
				tableColumn.MaxLength = 0;
				tableColumn.AutoIncrement = false;
				tableColumn.IsNullable = false;
				tableColumn.IsPrimaryKey = false;
				tableColumn.IsForeignKey = false;
				tableColumn.IsReadOnly = false;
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
				table.Columns.Add(tableColumn47);
				TableSchema.TableColumn tableColumn48 = new TableSchema.TableColumn(table);
				tableColumn48.ColumnName = "CHON";
				tableColumn48.DataType = DbType.Int32;
				tableColumn48.MaxLength = 0;
				tableColumn48.AutoIncrement = false;
				tableColumn48.IsNullable = false;
				tableColumn48.IsPrimaryKey = false;
				tableColumn48.IsForeignKey = false;
				tableColumn48.IsReadOnly = false;
				table.Columns.Add(tableColumn48);
				TableSchema.TableColumn tableColumn49 = new TableSchema.TableColumn(table);
				tableColumn49.ColumnName = "ptram_bhyt_noitru";
				tableColumn49.DataType = DbType.Decimal;
				tableColumn49.MaxLength = 0;
				tableColumn49.AutoIncrement = false;
				tableColumn49.IsNullable = true;
				tableColumn49.IsPrimaryKey = false;
				tableColumn49.IsForeignKey = false;
				tableColumn49.IsReadOnly = false;
				table.Columns.Add(tableColumn49);
				TableSchema.TableColumn tableColumn50 = new TableSchema.TableColumn(table);
				tableColumn50.ColumnName = "TT";
				tableColumn50.DataType = DbType.Currency;
				tableColumn50.MaxLength = 0;
				tableColumn50.AutoIncrement = false;
				tableColumn50.IsNullable = true;
				tableColumn50.IsPrimaryKey = false;
				tableColumn50.IsForeignKey = false;
				tableColumn50.IsReadOnly = false;
				table.Columns.Add(tableColumn50);
				TableSchema.TableColumn tableColumn51 = new TableSchema.TableColumn(table);
				tableColumn51.ColumnName = "TT_BN";
				tableColumn51.DataType = DbType.Decimal;
				tableColumn51.MaxLength = 0;
				tableColumn51.AutoIncrement = false;
				tableColumn51.IsNullable = true;
				tableColumn51.IsPrimaryKey = false;
				tableColumn51.IsForeignKey = false;
				tableColumn51.IsReadOnly = false;
				table.Columns.Add(tableColumn51);
				TableSchema.TableColumn tableColumn52 = new TableSchema.TableColumn(table);
				tableColumn52.ColumnName = "TT_BN_KHONG_PHUTHU";
				tableColumn52.DataType = DbType.Decimal;
				tableColumn52.MaxLength = 0;
				tableColumn52.AutoIncrement = false;
				tableColumn52.IsNullable = true;
				tableColumn52.IsPrimaryKey = false;
				tableColumn52.IsForeignKey = false;
				tableColumn52.IsReadOnly = false;
				table.Columns.Add(tableColumn52);
				TableSchema.TableColumn tableColumn53 = new TableSchema.TableColumn(table);
				tableColumn53.ColumnName = "TT_BHYT";
				tableColumn53.DataType = DbType.Decimal;
				tableColumn53.MaxLength = 0;
				tableColumn53.AutoIncrement = false;
				tableColumn53.IsNullable = true;
				tableColumn53.IsPrimaryKey = false;
				tableColumn53.IsForeignKey = false;
				tableColumn53.IsReadOnly = false;
				table.Columns.Add(tableColumn53);
				TableSchema.TableColumn tableColumn54 = new TableSchema.TableColumn(table);
				tableColumn54.ColumnName = "TT_KHONG_PHUTHU";
				tableColumn54.DataType = DbType.Currency;
				tableColumn54.MaxLength = 0;
				tableColumn54.AutoIncrement = false;
				tableColumn54.IsNullable = true;
				tableColumn54.IsPrimaryKey = false;
				tableColumn54.IsForeignKey = false;
				tableColumn54.IsReadOnly = false;
				table.Columns.Add(tableColumn54);
				TableSchema.TableColumn tableColumn55 = new TableSchema.TableColumn(table);
				tableColumn55.ColumnName = "TT_PHUTHU";
				tableColumn55.DataType = DbType.Currency;
				tableColumn55.MaxLength = 0;
				tableColumn55.AutoIncrement = false;
				tableColumn55.IsNullable = true;
				tableColumn55.IsPrimaryKey = false;
				tableColumn55.IsForeignKey = false;
				tableColumn55.IsReadOnly = false;
				table.Columns.Add(tableColumn55);
				TableSchema.TableColumn tableColumn56 = new TableSchema.TableColumn(table);
				tableColumn56.ColumnName = "ten_phongchidinh";
				tableColumn56.DataType = DbType.String;
				tableColumn56.MaxLength = 100;
				tableColumn56.AutoIncrement = false;
				tableColumn56.IsNullable = true;
				tableColumn56.IsPrimaryKey = false;
				tableColumn56.IsForeignKey = false;
				tableColumn56.IsReadOnly = false;
				table.Columns.Add(tableColumn56);
				TableSchema.TableColumn tableColumn57 = new TableSchema.TableColumn(table);
				tableColumn57.ColumnName = "ten_khoachidinh";
				tableColumn57.DataType = DbType.String;
				tableColumn57.MaxLength = 100;
				tableColumn57.AutoIncrement = false;
				tableColumn57.IsNullable = true;
				tableColumn57.IsPrimaryKey = false;
				tableColumn57.IsForeignKey = false;
				tableColumn57.IsReadOnly = false;
				table.Columns.Add(tableColumn57);
				TableSchema.TableColumn tableColumn58 = new TableSchema.TableColumn(table);
				tableColumn58.ColumnName = "ten_bacsi_chidinh";
				tableColumn58.DataType = DbType.String;
				tableColumn58.MaxLength = 100;
				tableColumn58.AutoIncrement = false;
				tableColumn58.IsNullable = true;
				tableColumn58.IsPrimaryKey = false;
				tableColumn58.IsForeignKey = false;
				tableColumn58.IsReadOnly = false;
				table.Columns.Add(tableColumn58);
				TableSchema.TableColumn tableColumn59 = new TableSchema.TableColumn(table);
				tableColumn59.ColumnName = "ten_doituong_kcb";
				tableColumn59.DataType = DbType.String;
				tableColumn59.MaxLength = 100;
				tableColumn59.AutoIncrement = false;
				tableColumn59.IsNullable = true;
				tableColumn59.IsPrimaryKey = false;
				tableColumn59.IsForeignKey = false;
				tableColumn59.IsReadOnly = false;
				table.Columns.Add(tableColumn59);
				TableSchema.TableColumn tableColumn60 = new TableSchema.TableColumn(table);
				tableColumn60.ColumnName = "id_chitietchidinh";
				tableColumn60.DataType = DbType.Int64;
				tableColumn60.MaxLength = 0;
				tableColumn60.AutoIncrement = false;
				tableColumn60.IsNullable = false;
				tableColumn60.IsPrimaryKey = false;
				tableColumn60.IsForeignKey = false;
				tableColumn60.IsReadOnly = false;
				table.Columns.Add(tableColumn60);
				TableSchema.TableColumn tableColumn61 = new TableSchema.TableColumn(table);
				tableColumn61.ColumnName = "id_chitietdichvu";
				tableColumn61.DataType = DbType.Int32;
				tableColumn61.MaxLength = 0;
				tableColumn61.AutoIncrement = false;
				tableColumn61.IsNullable = false;
				tableColumn61.IsPrimaryKey = false;
				tableColumn61.IsForeignKey = false;
				tableColumn61.IsReadOnly = false;
				table.Columns.Add(tableColumn61);
				TableSchema.TableColumn tableColumn62 = new TableSchema.TableColumn(table);
				tableColumn62.ColumnName = "id_dichvu";
				tableColumn62.DataType = DbType.Int16;
				tableColumn62.MaxLength = 0;
				tableColumn62.AutoIncrement = false;
				tableColumn62.IsNullable = true;
				tableColumn62.IsPrimaryKey = false;
				tableColumn62.IsForeignKey = false;
				tableColumn62.IsReadOnly = false;
				table.Columns.Add(tableColumn62);
				TableSchema.TableColumn tableColumn63 = new TableSchema.TableColumn(table);
				tableColumn63.ColumnName = "ptram_bhyt";
				tableColumn63.DataType = DbType.Decimal;
				tableColumn63.MaxLength = 0;
				tableColumn63.AutoIncrement = false;
				tableColumn63.IsNullable = true;
				tableColumn63.IsPrimaryKey = false;
				tableColumn63.IsForeignKey = false;
				tableColumn63.IsReadOnly = false;
				table.Columns.Add(tableColumn63);
				TableSchema.TableColumn tableColumn64 = new TableSchema.TableColumn(table);
				tableColumn64.ColumnName = "ptram_bhyt_goc";
				tableColumn64.DataType = DbType.Decimal;
				tableColumn64.MaxLength = 0;
				tableColumn64.AutoIncrement = false;
				tableColumn64.IsNullable = true;
				tableColumn64.IsPrimaryKey = false;
				tableColumn64.IsForeignKey = false;
				tableColumn64.IsReadOnly = false;
				table.Columns.Add(tableColumn64);
				TableSchema.TableColumn tableColumn65 = new TableSchema.TableColumn(table);
				tableColumn65.ColumnName = "gia_danhmuc";
				tableColumn65.DataType = DbType.Currency;
				tableColumn65.MaxLength = 0;
				tableColumn65.AutoIncrement = false;
				tableColumn65.IsNullable = false;
				tableColumn65.IsPrimaryKey = false;
				tableColumn65.IsForeignKey = false;
				tableColumn65.IsReadOnly = false;
				table.Columns.Add(tableColumn65);
				TableSchema.TableColumn tableColumn66 = new TableSchema.TableColumn(table);
				tableColumn66.ColumnName = "don_gia";
				tableColumn66.DataType = DbType.Currency;
				tableColumn66.MaxLength = 0;
				tableColumn66.AutoIncrement = false;
				tableColumn66.IsNullable = true;
				tableColumn66.IsPrimaryKey = false;
				tableColumn66.IsForeignKey = false;
				tableColumn66.IsReadOnly = false;
				table.Columns.Add(tableColumn66);
				TableSchema.TableColumn tableColumn67 = new TableSchema.TableColumn(table);
				tableColumn67.ColumnName = "phu_thu";
				tableColumn67.DataType = DbType.Currency;
				tableColumn67.MaxLength = 0;
				tableColumn67.AutoIncrement = false;
				tableColumn67.IsNullable = true;
				tableColumn67.IsPrimaryKey = false;
				tableColumn67.IsForeignKey = false;
				tableColumn67.IsReadOnly = false;
				table.Columns.Add(tableColumn67);
				TableSchema.TableColumn tableColumn68 = new TableSchema.TableColumn(table);
				tableColumn68.ColumnName = "bhyt_chitra";
				tableColumn68.DataType = DbType.Decimal;
				tableColumn68.MaxLength = 0;
				tableColumn68.AutoIncrement = false;
				tableColumn68.IsNullable = true;
				tableColumn68.IsPrimaryKey = false;
				tableColumn68.IsForeignKey = false;
				tableColumn68.IsReadOnly = false;
				table.Columns.Add(tableColumn68);
				TableSchema.TableColumn tableColumn69 = new TableSchema.TableColumn(table);
				tableColumn69.ColumnName = "bnhan_chitra";
				tableColumn69.DataType = DbType.Decimal;
				tableColumn69.MaxLength = 0;
				tableColumn69.AutoIncrement = false;
				tableColumn69.IsNullable = true;
				tableColumn69.IsPrimaryKey = false;
				tableColumn69.IsForeignKey = false;
				tableColumn69.IsReadOnly = false;
				table.Columns.Add(tableColumn69);
				TableSchema.TableColumn tableColumn70 = new TableSchema.TableColumn(table);
				tableColumn70.ColumnName = "id_loaichidinh";
				tableColumn70.DataType = DbType.Byte;
				tableColumn70.MaxLength = 0;
				tableColumn70.AutoIncrement = false;
				tableColumn70.IsNullable = true;
				tableColumn70.IsPrimaryKey = false;
				tableColumn70.IsForeignKey = false;
				tableColumn70.IsReadOnly = false;
				table.Columns.Add(tableColumn70);
				TableSchema.TableColumn tableColumn71 = new TableSchema.TableColumn(table);
				tableColumn71.ColumnName = "tinhtrang_thanhtoan_chitiet";
				tableColumn71.DataType = DbType.Byte;
				tableColumn71.MaxLength = 0;
				tableColumn71.AutoIncrement = false;
				tableColumn71.IsNullable = true;
				tableColumn71.IsPrimaryKey = false;
				tableColumn71.IsForeignKey = false;
				tableColumn71.IsReadOnly = false;
				table.Columns.Add(tableColumn71);
				TableSchema.TableColumn tableColumn72 = new TableSchema.TableColumn(table);
				tableColumn72.ColumnName = "ngay_thanhtoan_chitiet";
				tableColumn72.DataType = DbType.DateTime;
				tableColumn72.MaxLength = 0;
				tableColumn72.AutoIncrement = false;
				tableColumn72.IsNullable = true;
				tableColumn72.IsPrimaryKey = false;
				tableColumn72.IsForeignKey = false;
				tableColumn72.IsReadOnly = false;
				table.Columns.Add(tableColumn72);
				TableSchema.TableColumn tableColumn73 = new TableSchema.TableColumn(table);
				tableColumn73.ColumnName = "trangthai_huy";
				tableColumn73.DataType = DbType.Byte;
				tableColumn73.MaxLength = 0;
				tableColumn73.AutoIncrement = false;
				tableColumn73.IsNullable = true;
				tableColumn73.IsPrimaryKey = false;
				tableColumn73.IsForeignKey = false;
				tableColumn73.IsReadOnly = false;
				table.Columns.Add(tableColumn73);
				TableSchema.TableColumn tableColumn74 = new TableSchema.TableColumn(table);
				tableColumn74.ColumnName = "tu_tuc";
				tableColumn74.DataType = DbType.Byte;
				tableColumn74.MaxLength = 0;
				tableColumn74.AutoIncrement = false;
				tableColumn74.IsNullable = true;
				tableColumn74.IsPrimaryKey = false;
				tableColumn74.IsForeignKey = false;
				tableColumn74.IsReadOnly = false;
				table.Columns.Add(tableColumn74);
				TableSchema.TableColumn tableColumn75 = new TableSchema.TableColumn(table);
				tableColumn75.ColumnName = "so_luong";
				tableColumn75.DataType = DbType.Int32;
				tableColumn75.MaxLength = 0;
				tableColumn75.AutoIncrement = false;
				tableColumn75.IsNullable = true;
				tableColumn75.IsPrimaryKey = false;
				tableColumn75.IsForeignKey = false;
				tableColumn75.IsReadOnly = false;
				table.Columns.Add(tableColumn75);
				TableSchema.TableColumn tableColumn76 = new TableSchema.TableColumn(table);
				tableColumn76.ColumnName = "trangthai_chitiet";
				tableColumn76.DataType = DbType.Byte;
				tableColumn76.MaxLength = 0;
				tableColumn76.AutoIncrement = false;
				tableColumn76.IsNullable = true;
				tableColumn76.IsPrimaryKey = false;
				tableColumn76.IsForeignKey = false;
				tableColumn76.IsReadOnly = false;
				table.Columns.Add(tableColumn76);
				TableSchema.TableColumn tableColumn77 = new TableSchema.TableColumn(table);
				tableColumn77.ColumnName = "trangthai_bhyt";
				tableColumn77.DataType = DbType.Byte;
				tableColumn77.MaxLength = 0;
				tableColumn77.AutoIncrement = false;
				tableColumn77.IsNullable = true;
				tableColumn77.IsPrimaryKey = false;
				tableColumn77.IsForeignKey = false;
				tableColumn77.IsReadOnly = false;
				table.Columns.Add(tableColumn77);
				TableSchema.TableColumn tableColumn78 = new TableSchema.TableColumn(table);
				tableColumn78.ColumnName = "hienthi_baocao";
				tableColumn78.DataType = DbType.Byte;
				tableColumn78.MaxLength = 0;
				tableColumn78.AutoIncrement = false;
				tableColumn78.IsNullable = false;
				tableColumn78.IsPrimaryKey = false;
				tableColumn78.IsForeignKey = false;
				tableColumn78.IsReadOnly = false;
				table.Columns.Add(tableColumn78);
				TableSchema.TableColumn tableColumn79 = new TableSchema.TableColumn(table);
				tableColumn79.ColumnName = "id_thanhtoan";
				tableColumn79.DataType = DbType.Int64;
				tableColumn79.MaxLength = 0;
				tableColumn79.AutoIncrement = false;
				tableColumn79.IsNullable = true;
				tableColumn79.IsPrimaryKey = false;
				tableColumn79.IsForeignKey = false;
				tableColumn79.IsReadOnly = false;
				table.Columns.Add(tableColumn79);
				TableSchema.TableColumn tableColumn80 = new TableSchema.TableColumn(table);
				tableColumn80.ColumnName = "id_khoa_thuchien";
				tableColumn80.DataType = DbType.Int16;
				tableColumn80.MaxLength = 0;
				tableColumn80.AutoIncrement = false;
				tableColumn80.IsNullable = true;
				tableColumn80.IsPrimaryKey = false;
				tableColumn80.IsForeignKey = false;
				tableColumn80.IsReadOnly = false;
				table.Columns.Add(tableColumn80);
				TableSchema.TableColumn tableColumn81 = new TableSchema.TableColumn(table);
				tableColumn81.ColumnName = "id_phong_thuchien";
				tableColumn81.DataType = DbType.Int16;
				tableColumn81.MaxLength = 0;
				tableColumn81.AutoIncrement = false;
				tableColumn81.IsNullable = true;
				tableColumn81.IsPrimaryKey = false;
				tableColumn81.IsForeignKey = false;
				tableColumn81.IsReadOnly = false;
				table.Columns.Add(tableColumn81);
				TableSchema.TableColumn tableColumn82 = new TableSchema.TableColumn(table);
				tableColumn82.ColumnName = "FTPImage";
				tableColumn82.DataType = DbType.Byte;
				tableColumn82.MaxLength = 0;
				tableColumn82.AutoIncrement = false;
				tableColumn82.IsNullable = true;
				tableColumn82.IsPrimaryKey = false;
				tableColumn82.IsForeignKey = false;
				tableColumn82.IsReadOnly = false;
				table.Columns.Add(tableColumn82);
				TableSchema.TableColumn tableColumn83 = new TableSchema.TableColumn(table);
				tableColumn83.ColumnName = "NHOM_CLS";
				tableColumn83.DataType = DbType.String;
				tableColumn83.MaxLength = 255;
				tableColumn83.AutoIncrement = false;
				tableColumn83.IsNullable = true;
				tableColumn83.IsPrimaryKey = false;
				tableColumn83.IsForeignKey = false;
				tableColumn83.IsReadOnly = false;
				table.Columns.Add(tableColumn83);
				TableSchema.TableColumn tableColumn84 = new TableSchema.TableColumn(table);
				tableColumn84.ColumnName = "ten_khoa_thuchien";
				tableColumn84.DataType = DbType.String;
				tableColumn84.MaxLength = 100;
				tableColumn84.AutoIncrement = false;
				tableColumn84.IsNullable = false;
				tableColumn84.IsPrimaryKey = false;
				tableColumn84.IsForeignKey = false;
				tableColumn84.IsReadOnly = false;
				table.Columns.Add(tableColumn84);
				TableSchema.TableColumn tableColumn85 = new TableSchema.TableColumn(table);
				tableColumn85.ColumnName = "ten_khoa_thuchien_chitiet";
				tableColumn85.DataType = DbType.String;
				tableColumn85.MaxLength = 100;
				tableColumn85.AutoIncrement = false;
				tableColumn85.IsNullable = false;
				tableColumn85.IsPrimaryKey = false;
				tableColumn85.IsForeignKey = false;
				tableColumn85.IsReadOnly = false;
				table.Columns.Add(tableColumn85);
				TableSchema.TableColumn tableColumn86 = new TableSchema.TableColumn(table);
				tableColumn86.ColumnName = "ten_phong_thuchien";
				tableColumn86.DataType = DbType.String;
				tableColumn86.MaxLength = 100;
				tableColumn86.AutoIncrement = false;
				tableColumn86.IsNullable = false;
				tableColumn86.IsPrimaryKey = false;
				tableColumn86.IsForeignKey = false;
				tableColumn86.IsReadOnly = false;
				table.Columns.Add(tableColumn86);
				TableSchema.TableColumn tableColumn87 = new TableSchema.TableColumn(table);
				tableColumn87.ColumnName = "ten_phong_thuchien_chitiet";
				tableColumn87.DataType = DbType.String;
				tableColumn87.MaxLength = 100;
				tableColumn87.AutoIncrement = false;
				tableColumn87.IsNullable = false;
				tableColumn87.IsPrimaryKey = false;
				tableColumn87.IsForeignKey = false;
				tableColumn87.IsReadOnly = false;
				table.Columns.Add(tableColumn87);
				TableSchema.TableColumn tableColumn88 = new TableSchema.TableColumn(table);
				tableColumn88.ColumnName = "chi_dan";
				tableColumn88.DataType = DbType.String;
				tableColumn88.MaxLength = 255;
				tableColumn88.AutoIncrement = false;
				tableColumn88.IsNullable = true;
				tableColumn88.IsPrimaryKey = false;
				tableColumn88.IsForeignKey = false;
				tableColumn88.IsReadOnly = false;
				table.Columns.Add(tableColumn88);
				TableSchema.TableColumn tableColumn89 = new TableSchema.TableColumn(table);
				tableColumn89.ColumnName = "chidan_dichvu";
				tableColumn89.DataType = DbType.String;
				tableColumn89.MaxLength = 255;
				tableColumn89.AutoIncrement = false;
				tableColumn89.IsNullable = false;
				tableColumn89.IsPrimaryKey = false;
				tableColumn89.IsForeignKey = false;
				tableColumn89.IsReadOnly = false;
				table.Columns.Add(tableColumn89);
				TableSchema.TableColumn tableColumn90 = new TableSchema.TableColumn(table);
				tableColumn90.ColumnName = "ma_chitietdichvu";
				tableColumn90.DataType = DbType.String;
				tableColumn90.MaxLength = 20;
				tableColumn90.AutoIncrement = false;
				tableColumn90.IsNullable = true;
				tableColumn90.IsPrimaryKey = false;
				tableColumn90.IsForeignKey = false;
				tableColumn90.IsReadOnly = false;
				table.Columns.Add(tableColumn90);
				TableSchema.TableColumn tableColumn91 = new TableSchema.TableColumn(table);
				tableColumn91.ColumnName = "ma_chitietdichvu_bhyt";
				tableColumn91.DataType = DbType.String;
				tableColumn91.MaxLength = 20;
				tableColumn91.AutoIncrement = false;
				tableColumn91.IsNullable = true;
				tableColumn91.IsPrimaryKey = false;
				tableColumn91.IsForeignKey = false;
				tableColumn91.IsReadOnly = false;
				table.Columns.Add(tableColumn91);
				TableSchema.TableColumn tableColumn92 = new TableSchema.TableColumn(table);
				tableColumn92.ColumnName = "ten_chitietdichvu";
				tableColumn92.DataType = DbType.String;
				tableColumn92.MaxLength = 300;
				tableColumn92.AutoIncrement = false;
				tableColumn92.IsNullable = false;
				tableColumn92.IsPrimaryKey = false;
				tableColumn92.IsForeignKey = false;
				tableColumn92.IsReadOnly = false;
				table.Columns.Add(tableColumn92);
				TableSchema.TableColumn tableColumn93 = new TableSchema.TableColumn(table);
				tableColumn93.ColumnName = "ten_chitietdichvu_bhyt";
				tableColumn93.DataType = DbType.String;
				tableColumn93.MaxLength = 300;
				tableColumn93.AutoIncrement = false;
				tableColumn93.IsNullable = true;
				tableColumn93.IsPrimaryKey = false;
				tableColumn93.IsForeignKey = false;
				tableColumn93.IsReadOnly = false;
				table.Columns.Add(tableColumn93);
				TableSchema.TableColumn tableColumn94 = new TableSchema.TableColumn(table);
				tableColumn94.ColumnName = "ma_dichvu";
				tableColumn94.DataType = DbType.String;
				tableColumn94.MaxLength = 20;
				tableColumn94.AutoIncrement = false;
				tableColumn94.IsNullable = true;
				tableColumn94.IsPrimaryKey = false;
				tableColumn94.IsForeignKey = false;
				tableColumn94.IsReadOnly = false;
				table.Columns.Add(tableColumn94);
				TableSchema.TableColumn tableColumn95 = new TableSchema.TableColumn(table);
				tableColumn95.ColumnName = "ma_bhyt";
				tableColumn95.DataType = DbType.String;
				tableColumn95.MaxLength = 20;
				tableColumn95.AutoIncrement = false;
				tableColumn95.IsNullable = true;
				tableColumn95.IsPrimaryKey = false;
				tableColumn95.IsForeignKey = false;
				tableColumn95.IsReadOnly = false;
				table.Columns.Add(tableColumn95);
				TableSchema.TableColumn tableColumn96 = new TableSchema.TableColumn(table);
				tableColumn96.ColumnName = "ten_dichvu";
				tableColumn96.DataType = DbType.String;
				tableColumn96.MaxLength = 100;
				tableColumn96.AutoIncrement = false;
				tableColumn96.IsNullable = false;
				tableColumn96.IsPrimaryKey = false;
				tableColumn96.IsForeignKey = false;
				tableColumn96.IsReadOnly = false;
				table.Columns.Add(tableColumn96);
				TableSchema.TableColumn tableColumn97 = new TableSchema.TableColumn(table);
				tableColumn97.ColumnName = "ten_bhyt";
				tableColumn97.DataType = DbType.String;
				tableColumn97.MaxLength = 100;
				tableColumn97.AutoIncrement = false;
				tableColumn97.IsNullable = true;
				tableColumn97.IsPrimaryKey = false;
				tableColumn97.IsForeignKey = false;
				tableColumn97.IsReadOnly = false;
				table.Columns.Add(tableColumn97);
				TableSchema.TableColumn tableColumn98 = new TableSchema.TableColumn(table);
				tableColumn98.ColumnName = "ma_loaidichvu";
				tableColumn98.DataType = DbType.String;
				tableColumn98.MaxLength = 50;
				tableColumn98.AutoIncrement = false;
				tableColumn98.IsNullable = true;
				tableColumn98.IsPrimaryKey = false;
				tableColumn98.IsForeignKey = false;
				tableColumn98.IsReadOnly = false;
				table.Columns.Add(tableColumn98);
				TableSchema.TableColumn tableColumn99 = new TableSchema.TableColumn(table);
				tableColumn99.ColumnName = "ten_loaidichvu";
				tableColumn99.DataType = DbType.String;
				tableColumn99.MaxLength = 255;
				tableColumn99.AutoIncrement = false;
				tableColumn99.IsNullable = true;
				tableColumn99.IsPrimaryKey = false;
				tableColumn99.IsForeignKey = false;
				tableColumn99.IsReadOnly = false;
				table.Columns.Add(tableColumn99);
				TableSchema.TableColumn tableColumn100 = new TableSchema.TableColumn(table);
				tableColumn100.ColumnName = "stt_hthi_dichvu";
				tableColumn100.DataType = DbType.Int16;
				tableColumn100.MaxLength = 0;
				tableColumn100.AutoIncrement = false;
				tableColumn100.IsNullable = false;
				tableColumn100.IsPrimaryKey = false;
				tableColumn100.IsForeignKey = false;
				tableColumn100.IsReadOnly = false;
				table.Columns.Add(tableColumn100);
				TableSchema.TableColumn tableColumn101 = new TableSchema.TableColumn(table);
				tableColumn101.ColumnName = "stt_hthi_chitiet";
				tableColumn101.DataType = DbType.Int32;
				tableColumn101.MaxLength = 0;
				tableColumn101.AutoIncrement = false;
				tableColumn101.IsNullable = true;
				tableColumn101.IsPrimaryKey = false;
				tableColumn101.IsForeignKey = false;
				tableColumn101.IsReadOnly = false;
				table.Columns.Add(tableColumn101);
				TableSchema.TableColumn tableColumn102 = new TableSchema.TableColumn(table);
				tableColumn102.ColumnName = "co_chitiet";
				tableColumn102.DataType = DbType.Byte;
				tableColumn102.MaxLength = 0;
				tableColumn102.AutoIncrement = false;
				tableColumn102.IsNullable = true;
				tableColumn102.IsPrimaryKey = false;
				tableColumn102.IsForeignKey = false;
				tableColumn102.IsReadOnly = false;
				table.Columns.Add(tableColumn102);
				TableSchema.TableColumn tableColumn103 = new TableSchema.TableColumn(table);
				tableColumn103.ColumnName = "ten_nhombaocao_chitiet";
				tableColumn103.DataType = DbType.String;
				tableColumn103.MaxLength = 255;
				tableColumn103.AutoIncrement = false;
				tableColumn103.IsNullable = true;
				tableColumn103.IsPrimaryKey = false;
				tableColumn103.IsForeignKey = false;
				tableColumn103.IsReadOnly = false;
				table.Columns.Add(tableColumn103);
				TableSchema.TableColumn tableColumn104 = new TableSchema.TableColumn(table);
				tableColumn104.ColumnName = "ten_donvitinh";
				tableColumn104.DataType = DbType.String;
				tableColumn104.MaxLength = 255;
				tableColumn104.AutoIncrement = false;
				tableColumn104.IsNullable = true;
				tableColumn104.IsPrimaryKey = false;
				tableColumn104.IsForeignKey = false;
				tableColumn104.IsReadOnly = false;
				table.Columns.Add(tableColumn104);
				TableSchema.TableColumn tableColumn105 = new TableSchema.TableColumn(table);
				tableColumn105.ColumnName = "idvungkhaosat";
				tableColumn105.DataType = DbType.Int32;
				tableColumn105.MaxLength = 0;
				tableColumn105.AutoIncrement = false;
				tableColumn105.IsNullable = true;
				tableColumn105.IsPrimaryKey = false;
				tableColumn105.IsForeignKey = false;
				tableColumn105.IsReadOnly = false;
				table.Columns.Add(tableColumn105);
				TableSchema.TableColumn tableColumn106 = new TableSchema.TableColumn(table);
				tableColumn106.ColumnName = "id_vungkhaosat";
				tableColumn106.DataType = DbType.Int32;
				tableColumn106.MaxLength = 0;
				tableColumn106.AutoIncrement = false;
				tableColumn106.IsNullable = true;
				tableColumn106.IsPrimaryKey = false;
				tableColumn106.IsForeignKey = false;
				tableColumn106.IsReadOnly = false;
				table.Columns.Add(tableColumn106);
				TableSchema.TableColumn tableColumn107 = new TableSchema.TableColumn(table);
				tableColumn107.ColumnName = "tenvungkhaosat";
				tableColumn107.DataType = DbType.AnsiString;
				tableColumn107.MaxLength = 1;
				tableColumn107.AutoIncrement = false;
				tableColumn107.IsNullable = false;
				tableColumn107.IsPrimaryKey = false;
				tableColumn107.IsForeignKey = false;
				tableColumn107.IsReadOnly = false;
				table.Columns.Add(tableColumn107);
				TableSchema.TableColumn tableColumn108 = new TableSchema.TableColumn(table);
				tableColumn108.ColumnName = "ten_vungkhaosat_chitiet";
				tableColumn108.DataType = DbType.AnsiString;
				tableColumn108.MaxLength = 1;
				tableColumn108.AutoIncrement = false;
				tableColumn108.IsNullable = false;
				tableColumn108.IsPrimaryKey = false;
				tableColumn108.IsForeignKey = false;
				tableColumn108.IsReadOnly = false;
				table.Columns.Add(tableColumn108);
				TableSchema.TableColumn tableColumn109 = new TableSchema.TableColumn(table);
				tableColumn109.ColumnName = "ten_nhombaocao_dichvu";
				tableColumn109.DataType = DbType.String;
				tableColumn109.MaxLength = 255;
				tableColumn109.AutoIncrement = false;
				tableColumn109.IsNullable = false;
				tableColumn109.IsPrimaryKey = false;
				tableColumn109.IsForeignKey = false;
				tableColumn109.IsReadOnly = false;
				table.Columns.Add(tableColumn109);
				TableSchema.TableColumn tableColumn110 = new TableSchema.TableColumn(table);
				tableColumn110.ColumnName = "ten_nhominphieucls";
				tableColumn110.DataType = DbType.String;
				tableColumn110.MaxLength = 255;
				tableColumn110.AutoIncrement = false;
				tableColumn110.IsNullable = false;
				tableColumn110.IsPrimaryKey = false;
				tableColumn110.IsForeignKey = false;
				tableColumn110.IsReadOnly = false;
				table.Columns.Add(tableColumn110);
				TableSchema.TableColumn tableColumn111 = new TableSchema.TableColumn(table);
				tableColumn111.ColumnName = "nhom_in_cls";
				tableColumn111.DataType = DbType.String;
				tableColumn111.MaxLength = 20;
				tableColumn111.AutoIncrement = false;
				tableColumn111.IsNullable = false;
				tableColumn111.IsPrimaryKey = false;
				tableColumn111.IsForeignKey = false;
				tableColumn111.IsReadOnly = false;
				table.Columns.Add(tableColumn111);
				TableSchema.TableColumn tableColumn112 = new TableSchema.TableColumn(table);
				tableColumn112.ColumnName = "nhom_baocao_dichvu";
				tableColumn112.DataType = DbType.String;
				tableColumn112.MaxLength = 20;
				tableColumn112.AutoIncrement = false;
				tableColumn112.IsNullable = true;
				tableColumn112.IsPrimaryKey = false;
				tableColumn112.IsForeignKey = false;
				tableColumn112.IsReadOnly = false;
				table.Columns.Add(tableColumn112);
				TableSchema.TableColumn tableColumn113 = new TableSchema.TableColumn(table);
				tableColumn113.ColumnName = "stt_hthi_nhominphieucls";
				tableColumn113.DataType = DbType.Int32;
				tableColumn113.MaxLength = 0;
				tableColumn113.AutoIncrement = false;
				tableColumn113.IsNullable = false;
				tableColumn113.IsPrimaryKey = false;
				tableColumn113.IsForeignKey = false;
				tableColumn113.IsReadOnly = false;
				table.Columns.Add(tableColumn113);
				TableSchema.TableColumn tableColumn114 = new TableSchema.TableColumn(table);
				tableColumn114.ColumnName = "binhthuong_nam";
				tableColumn114.DataType = DbType.AnsiString;
				tableColumn114.MaxLength = 50;
				tableColumn114.AutoIncrement = false;
				tableColumn114.IsNullable = true;
				tableColumn114.IsPrimaryKey = false;
				tableColumn114.IsForeignKey = false;
				tableColumn114.IsReadOnly = false;
				table.Columns.Add(tableColumn114);
				TableSchema.TableColumn tableColumn115 = new TableSchema.TableColumn(table);
				tableColumn115.ColumnName = "binhthuong_nu";
				tableColumn115.DataType = DbType.AnsiString;
				tableColumn115.MaxLength = 50;
				tableColumn115.AutoIncrement = false;
				tableColumn115.IsNullable = true;
				tableColumn115.IsPrimaryKey = false;
				tableColumn115.IsForeignKey = false;
				tableColumn115.IsReadOnly = false;
				table.Columns.Add(tableColumn115);
				TableSchema.TableColumn tableColumn116 = new TableSchema.TableColumn(table);
				tableColumn116.ColumnName = "id_bacsi_thuchien";
				tableColumn116.DataType = DbType.Int16;
				tableColumn116.MaxLength = 0;
				tableColumn116.AutoIncrement = false;
				tableColumn116.IsNullable = true;
				tableColumn116.IsPrimaryKey = false;
				tableColumn116.IsForeignKey = false;
				tableColumn116.IsReadOnly = false;
				table.Columns.Add(tableColumn116);
				TableSchema.TableColumn tableColumn117 = new TableSchema.TableColumn(table);
				tableColumn117.ColumnName = "nguoi_thuchien";
				tableColumn117.DataType = DbType.String;
				tableColumn117.MaxLength = 30;
				tableColumn117.AutoIncrement = false;
				tableColumn117.IsNullable = true;
				tableColumn117.IsPrimaryKey = false;
				tableColumn117.IsForeignKey = false;
				tableColumn117.IsReadOnly = false;
				table.Columns.Add(tableColumn117);
				TableSchema.TableColumn tableColumn118 = new TableSchema.TableColumn(table);
				tableColumn118.ColumnName = "ngay_thuchien";
				tableColumn118.DataType = DbType.DateTime;
				tableColumn118.MaxLength = 0;
				tableColumn118.AutoIncrement = false;
				tableColumn118.IsNullable = true;
				tableColumn118.IsPrimaryKey = false;
				tableColumn118.IsForeignKey = false;
				tableColumn118.IsReadOnly = false;
				table.Columns.Add(tableColumn118);
				TableSchema.TableColumn tableColumn119 = new TableSchema.TableColumn(table);
				tableColumn119.ColumnName = "imgPath1";
				tableColumn119.DataType = DbType.String;
				tableColumn119.MaxLength = 255;
				tableColumn119.AutoIncrement = false;
				tableColumn119.IsNullable = true;
				tableColumn119.IsPrimaryKey = false;
				tableColumn119.IsForeignKey = false;
				tableColumn119.IsReadOnly = false;
				table.Columns.Add(tableColumn119);
				TableSchema.TableColumn tableColumn120 = new TableSchema.TableColumn(table);
				tableColumn120.ColumnName = "imgPath2";
				tableColumn120.DataType = DbType.String;
				tableColumn120.MaxLength = 255;
				tableColumn120.AutoIncrement = false;
				tableColumn120.IsNullable = true;
				tableColumn120.IsPrimaryKey = false;
				tableColumn120.IsForeignKey = false;
				tableColumn120.IsReadOnly = false;
				table.Columns.Add(tableColumn120);
				TableSchema.TableColumn tableColumn121 = new TableSchema.TableColumn(table);
				tableColumn121.ColumnName = "imgPath3";
				tableColumn121.DataType = DbType.String;
				tableColumn121.MaxLength = 255;
				tableColumn121.AutoIncrement = false;
				tableColumn121.IsNullable = true;
				tableColumn121.IsPrimaryKey = false;
				tableColumn121.IsForeignKey = false;
				tableColumn121.IsReadOnly = false;
				table.Columns.Add(tableColumn121);
				TableSchema.TableColumn tableColumn122 = new TableSchema.TableColumn(table);
				tableColumn122.ColumnName = "imgPath4";
				tableColumn122.DataType = DbType.String;
				tableColumn122.MaxLength = 255;
				tableColumn122.AutoIncrement = false;
				tableColumn122.IsNullable = true;
				tableColumn122.IsPrimaryKey = false;
				tableColumn122.IsForeignKey = false;
				tableColumn122.IsReadOnly = false;
				table.Columns.Add(tableColumn122);
				TableSchema.TableColumn tableColumn123 = new TableSchema.TableColumn(table);
				tableColumn123.ColumnName = "id_goi";
				tableColumn123.DataType = DbType.Int32;
				tableColumn123.MaxLength = 0;
				tableColumn123.AutoIncrement = false;
				tableColumn123.IsNullable = true;
				tableColumn123.IsPrimaryKey = false;
				tableColumn123.IsForeignKey = false;
				tableColumn123.IsReadOnly = false;
				table.Columns.Add(tableColumn123);
				TableSchema.TableColumn tableColumn124 = new TableSchema.TableColumn(table);
				tableColumn124.ColumnName = "trong_goi";
				tableColumn124.DataType = DbType.Byte;
				tableColumn124.MaxLength = 0;
				tableColumn124.AutoIncrement = false;
				tableColumn124.IsNullable = false;
				tableColumn124.IsPrimaryKey = false;
				tableColumn124.IsForeignKey = false;
				tableColumn124.IsReadOnly = false;
				table.Columns.Add(tableColumn124);
				TableSchema.TableColumn tableColumn125 = new TableSchema.TableColumn(table);
				tableColumn125.ColumnName = "ket_qua";
				tableColumn125.DataType = DbType.String;
				tableColumn125.MaxLength = 1000;
				tableColumn125.AutoIncrement = false;
				tableColumn125.IsNullable = false;
				tableColumn125.IsPrimaryKey = false;
				tableColumn125.IsForeignKey = false;
				tableColumn125.IsReadOnly = false;
				table.Columns.Add(tableColumn125);
				RecordBase<VKcbChidinhcl>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("v_kcb_chidinhcls", table);
			}
		}

		// Token: 0x0600401B RID: 16411 RVA: 0x000FC588 File Offset: 0x000FA788
		public static Query CreateQuery()
		{
			return new Query(VKcbChidinhcl.Schema);
		}

		// Token: 0x0600401C RID: 16412 RVA: 0x000FC5A4 File Offset: 0x000FA7A4
		public VKcbChidinhcl()
		{
			VKcbChidinhcl.SetSQLProps();
			this.SetDefaults();
			base.MarkNew();
		}

		// Token: 0x0600401D RID: 16413 RVA: 0x000FC5C4 File Offset: 0x000FA7C4
		public VKcbChidinhcl(bool useDatabaseDefaults)
		{
			VKcbChidinhcl.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x0600401E RID: 16414 RVA: 0x000FC5F8 File Offset: 0x000FA7F8
		public VKcbChidinhcl(object keyID)
		{
			VKcbChidinhcl.SetSQLProps();
			base.LoadByKey(keyID);
		}

		// Token: 0x0600401F RID: 16415 RVA: 0x000FC611 File Offset: 0x000FA811
		public VKcbChidinhcl(string columnName, object columnValue)
		{
			VKcbChidinhcl.SetSQLProps();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x17001531 RID: 5425
		// (get) Token: 0x06004020 RID: 16416 RVA: 0x000FC62C File Offset: 0x000FA82C
		// (set) Token: 0x06004021 RID: 16417 RVA: 0x000FC649 File Offset: 0x000FA849
		[XmlAttribute("IdChidinh")]
		[Bindable(true)]
		public long IdChidinh
		{
			get
			{
				return this.GetColumnValue<long>("id_chidinh");
			}
			set
			{
				base.SetColumnValue("id_chidinh", value);
			}
		}

		// Token: 0x17001532 RID: 5426
		// (get) Token: 0x06004022 RID: 16418 RVA: 0x000FC660 File Offset: 0x000FA860
		// (set) Token: 0x06004023 RID: 16419 RVA: 0x000FC67D File Offset: 0x000FA87D
		[Bindable(true)]
		[XmlAttribute("IdKham")]
		public long? IdKham
		{
			get
			{
				return this.GetColumnValue<long?>("id_kham");
			}
			set
			{
				base.SetColumnValue("id_kham", value);
			}
		}

		// Token: 0x17001533 RID: 5427
		// (get) Token: 0x06004024 RID: 16420 RVA: 0x000FC694 File Offset: 0x000FA894
		// (set) Token: 0x06004025 RID: 16421 RVA: 0x000FC6B1 File Offset: 0x000FA8B1
		[XmlAttribute("IdBuongGiuong")]
		[Bindable(true)]
		public long? IdBuongGiuong
		{
			get
			{
				return this.GetColumnValue<long?>("id_buong_giuong");
			}
			set
			{
				base.SetColumnValue("id_buong_giuong", value);
			}
		}

		// Token: 0x17001534 RID: 5428
		// (get) Token: 0x06004026 RID: 16422 RVA: 0x000FC6C8 File Offset: 0x000FA8C8
		// (set) Token: 0x06004027 RID: 16423 RVA: 0x000FC6E5 File Offset: 0x000FA8E5
		[XmlAttribute("IdDieutri")]
		[Bindable(true)]
		public long? IdDieutri
		{
			get
			{
				return this.GetColumnValue<long?>("id_dieutri");
			}
			set
			{
				base.SetColumnValue("id_dieutri", value);
			}
		}

		// Token: 0x17001535 RID: 5429
		// (get) Token: 0x06004028 RID: 16424 RVA: 0x000FC6FC File Offset: 0x000FA8FC
		// (set) Token: 0x06004029 RID: 16425 RVA: 0x000FC719 File Offset: 0x000FA919
		[Bindable(true)]
		[XmlAttribute("IdKhoadieutri")]
		public int? IdKhoadieutri
		{
			get
			{
				return this.GetColumnValue<int?>("id_khoadieutri");
			}
			set
			{
				base.SetColumnValue("id_khoadieutri", value);
			}
		}

		// Token: 0x17001536 RID: 5430
		// (get) Token: 0x0600402A RID: 16426 RVA: 0x000FC730 File Offset: 0x000FA930
		// (set) Token: 0x0600402B RID: 16427 RVA: 0x000FC74D File Offset: 0x000FA94D
		[XmlAttribute("MaLuotkham")]
		[Bindable(true)]
		public string MaLuotkham
		{
			get
			{
				return this.GetColumnValue<string>("ma_luotkham");
			}
			set
			{
				base.SetColumnValue("ma_luotkham", value);
			}
		}

		// Token: 0x17001537 RID: 5431
		// (get) Token: 0x0600402C RID: 16428 RVA: 0x000FC760 File Offset: 0x000FA960
		// (set) Token: 0x0600402D RID: 16429 RVA: 0x000FC77D File Offset: 0x000FA97D
		[Bindable(true)]
		[XmlAttribute("IdBenhnhan")]
		public long IdBenhnhan
		{
			get
			{
				return this.GetColumnValue<long>("id_benhnhan");
			}
			set
			{
				base.SetColumnValue("id_benhnhan", value);
			}
		}

		// Token: 0x17001538 RID: 5432
		// (get) Token: 0x0600402E RID: 16430 RVA: 0x000FC794 File Offset: 0x000FA994
		// (set) Token: 0x0600402F RID: 16431 RVA: 0x000FC7B1 File Offset: 0x000FA9B1
		[XmlAttribute("NgayChidinh")]
		[Bindable(true)]
		public DateTime NgayChidinh
		{
			get
			{
				return this.GetColumnValue<DateTime>("ngay_chidinh");
			}
			set
			{
				base.SetColumnValue("ngay_chidinh", value);
			}
		}

		// Token: 0x17001539 RID: 5433
		// (get) Token: 0x06004030 RID: 16432 RVA: 0x000FC7C8 File Offset: 0x000FA9C8
		// (set) Token: 0x06004031 RID: 16433 RVA: 0x000FC7E5 File Offset: 0x000FA9E5
		[Bindable(true)]
		[XmlAttribute("IdBacsiChidinh")]
		public short? IdBacsiChidinh
		{
			get
			{
				return this.GetColumnValue<short?>("id_bacsi_chidinh");
			}
			set
			{
				base.SetColumnValue("id_bacsi_chidinh", value);
			}
		}

		// Token: 0x1700153A RID: 5434
		// (get) Token: 0x06004032 RID: 16434 RVA: 0x000FC7FC File Offset: 0x000FA9FC
		// (set) Token: 0x06004033 RID: 16435 RVA: 0x000FC819 File Offset: 0x000FAA19
		[Bindable(true)]
		[XmlAttribute("IdPhongChidinh")]
		public short? IdPhongChidinh
		{
			get
			{
				return this.GetColumnValue<short?>("id_phong_chidinh");
			}
			set
			{
				base.SetColumnValue("id_phong_chidinh", value);
			}
		}

		// Token: 0x1700153B RID: 5435
		// (get) Token: 0x06004034 RID: 16436 RVA: 0x000FC830 File Offset: 0x000FAA30
		// (set) Token: 0x06004035 RID: 16437 RVA: 0x000FC84D File Offset: 0x000FAA4D
		[Bindable(true)]
		[XmlAttribute("NgayThanhtoan")]
		public DateTime? NgayThanhtoan
		{
			get
			{
				return this.GetColumnValue<DateTime?>("ngay_thanhtoan");
			}
			set
			{
				base.SetColumnValue("ngay_thanhtoan", value);
			}
		}

		// Token: 0x1700153C RID: 5436
		// (get) Token: 0x06004036 RID: 16438 RVA: 0x000FC864 File Offset: 0x000FAA64
		// (set) Token: 0x06004037 RID: 16439 RVA: 0x000FC881 File Offset: 0x000FAA81
		[XmlAttribute("TrangthaiThanhtoan")]
		[Bindable(true)]
		public byte TrangthaiThanhtoan
		{
			get
			{
				return this.GetColumnValue<byte>("trangthai_thanhtoan");
			}
			set
			{
				base.SetColumnValue("trangthai_thanhtoan", value);
			}
		}

		// Token: 0x1700153D RID: 5437
		// (get) Token: 0x06004038 RID: 16440 RVA: 0x000FC898 File Offset: 0x000FAA98
		// (set) Token: 0x06004039 RID: 16441 RVA: 0x000FC8B5 File Offset: 0x000FAAB5
		[Bindable(true)]
		[XmlAttribute("TrangThai")]
		public byte? TrangThai
		{
			get
			{
				return this.GetColumnValue<byte?>("trang_thai");
			}
			set
			{
				base.SetColumnValue("trang_thai", value);
			}
		}

		// Token: 0x1700153E RID: 5438
		// (get) Token: 0x0600403A RID: 16442 RVA: 0x000FC8CC File Offset: 0x000FAACC
		// (set) Token: 0x0600403B RID: 16443 RVA: 0x000FC8E9 File Offset: 0x000FAAE9
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
		public string NguoiTao
		{
			get
			{
				return this.GetColumnValue<string>("nguoi_tao");
			}
			set
			{
				base.SetColumnValue("nguoi_tao", value);
			}
		}

		// Token: 0x1700153F RID: 5439
		// (get) Token: 0x0600403C RID: 16444 RVA: 0x000FC8FC File Offset: 0x000FAAFC
		// (set) Token: 0x0600403D RID: 16445 RVA: 0x000FC919 File Offset: 0x000FAB19
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
		public DateTime? NgayTao
		{
			get
			{
				return this.GetColumnValue<DateTime?>("ngay_tao");
			}
			set
			{
				base.SetColumnValue("ngay_tao", value);
			}
		}

		// Token: 0x17001540 RID: 5440
		// (get) Token: 0x0600403E RID: 16446 RVA: 0x000FC930 File Offset: 0x000FAB30
		// (set) Token: 0x0600403F RID: 16447 RVA: 0x000FC94D File Offset: 0x000FAB4D
		[XmlAttribute("NguoiSua")]
		[Bindable(true)]
		public string NguoiSua
		{
			get
			{
				return this.GetColumnValue<string>("nguoi_sua");
			}
			set
			{
				base.SetColumnValue("nguoi_sua", value);
			}
		}

		// Token: 0x17001541 RID: 5441
		// (get) Token: 0x06004040 RID: 16448 RVA: 0x000FC960 File Offset: 0x000FAB60
		// (set) Token: 0x06004041 RID: 16449 RVA: 0x000FC97D File Offset: 0x000FAB7D
		[XmlAttribute("NgaySua")]
		[Bindable(true)]
		public DateTime? NgaySua
		{
			get
			{
				return this.GetColumnValue<DateTime?>("ngay_sua");
			}
			set
			{
				base.SetColumnValue("ngay_sua", value);
			}
		}

		// Token: 0x17001542 RID: 5442
		// (get) Token: 0x06004042 RID: 16450 RVA: 0x000FC994 File Offset: 0x000FAB94
		// (set) Token: 0x06004043 RID: 16451 RVA: 0x000FC9B1 File Offset: 0x000FABB1
		[XmlAttribute("TinhtrangIn")]
		[Bindable(true)]
		public byte? TinhtrangIn
		{
			get
			{
				return this.GetColumnValue<byte?>("tinhtrang_in");
			}
			set
			{
				base.SetColumnValue("tinhtrang_in", value);
			}
		}

		// Token: 0x17001543 RID: 5443
		// (get) Token: 0x06004044 RID: 16452 RVA: 0x000FC9C8 File Offset: 0x000FABC8
		// (set) Token: 0x06004045 RID: 16453 RVA: 0x000FC9E5 File Offset: 0x000FABE5
		[Bindable(true)]
		[XmlAttribute("Barcode")]
		public string Barcode
		{
			get
			{
				return this.GetColumnValue<string>("barcode");
			}
			set
			{
				base.SetColumnValue("barcode", value);
			}
		}

		// Token: 0x17001544 RID: 5444
		// (get) Token: 0x06004046 RID: 16454 RVA: 0x000FC9F8 File Offset: 0x000FABF8
		// (set) Token: 0x06004047 RID: 16455 RVA: 0x000FCA15 File Offset: 0x000FAC15
		[Bindable(true)]
		[XmlAttribute("Noitru")]
		public byte? Noitru
		{
			get
			{
				return this.GetColumnValue<byte?>("noitru");
			}
			set
			{
				base.SetColumnValue("noitru", value);
			}
		}

		// Token: 0x17001545 RID: 5445
		// (get) Token: 0x06004048 RID: 16456 RVA: 0x000FCA2C File Offset: 0x000FAC2C
		// (set) Token: 0x06004049 RID: 16457 RVA: 0x000FCA49 File Offset: 0x000FAC49
		[XmlAttribute("IdKhoaChidinh")]
		[Bindable(true)]
		public short? IdKhoaChidinh
		{
			get
			{
				return this.GetColumnValue<short?>("id_khoa_chidinh");
			}
			set
			{
				base.SetColumnValue("id_khoa_chidinh", value);
			}
		}

		// Token: 0x17001546 RID: 5446
		// (get) Token: 0x0600404A RID: 16458 RVA: 0x000FCA60 File Offset: 0x000FAC60
		// (set) Token: 0x0600404B RID: 16459 RVA: 0x000FCA7D File Offset: 0x000FAC7D
		[XmlAttribute("MaKhoaChidinh")]
		[Bindable(true)]
		public string MaKhoaChidinh
		{
			get
			{
				return this.GetColumnValue<string>("ma_khoa_chidinh");
			}
			set
			{
				base.SetColumnValue("ma_khoa_chidinh", value);
			}
		}

		// Token: 0x17001547 RID: 5447
		// (get) Token: 0x0600404C RID: 16460 RVA: 0x000FCA90 File Offset: 0x000FAC90
		// (set) Token: 0x0600404D RID: 16461 RVA: 0x000FCAAD File Offset: 0x000FACAD
		[XmlAttribute("MaChidinh")]
		[Bindable(true)]
		public string MaChidinh
		{
			get
			{
				return this.GetColumnValue<string>("ma_chidinh");
			}
			set
			{
				base.SetColumnValue("ma_chidinh", value);
			}
		}

		// Token: 0x17001548 RID: 5448
		// (get) Token: 0x0600404E RID: 16462 RVA: 0x000FCAC0 File Offset: 0x000FACC0
		// (set) Token: 0x0600404F RID: 16463 RVA: 0x000FCADD File Offset: 0x000FACDD
		[Bindable(true)]
		[XmlAttribute("MaBenhpham")]
		public string MaBenhpham
		{
			get
			{
				return this.GetColumnValue<string>("ma_benhpham");
			}
			set
			{
				base.SetColumnValue("ma_benhpham", value);
			}
		}

		// Token: 0x17001549 RID: 5449
		// (get) Token: 0x06004050 RID: 16464 RVA: 0x000FCAF0 File Offset: 0x000FACF0
		// (set) Token: 0x06004051 RID: 16465 RVA: 0x000FCB0D File Offset: 0x000FAD0D
		[Bindable(true)]
		[XmlAttribute("IdDoituongKcb")]
		public short? IdDoituongKcb
		{
			get
			{
				return this.GetColumnValue<short?>("id_doituong_kcb");
			}
			set
			{
				base.SetColumnValue("id_doituong_kcb", value);
			}
		}

		// Token: 0x1700154A RID: 5450
		// (get) Token: 0x06004052 RID: 16466 RVA: 0x000FCB24 File Offset: 0x000FAD24
		// (set) Token: 0x06004053 RID: 16467 RVA: 0x000FCB41 File Offset: 0x000FAD41
		[Bindable(true)]
		[XmlAttribute("IdLoaidoituongKcb")]
		public byte? IdLoaidoituongKcb
		{
			get
			{
				return this.GetColumnValue<byte?>("id_loaidoituong_kcb");
			}
			set
			{
				base.SetColumnValue("id_loaidoituong_kcb", value);
			}
		}

		// Token: 0x1700154B RID: 5451
		// (get) Token: 0x06004054 RID: 16468 RVA: 0x000FCB58 File Offset: 0x000FAD58
		// (set) Token: 0x06004055 RID: 16469 RVA: 0x000FCB75 File Offset: 0x000FAD75
		[XmlAttribute("MaDoituongKcb")]
		[Bindable(true)]
		public string MaDoituongKcb
		{
			get
			{
				return this.GetColumnValue<string>("ma_doituong_kcb");
			}
			set
			{
				base.SetColumnValue("ma_doituong_kcb", value);
			}
		}

		// Token: 0x1700154C RID: 5452
		// (get) Token: 0x06004056 RID: 16470 RVA: 0x000FCB88 File Offset: 0x000FAD88
		// (set) Token: 0x06004057 RID: 16471 RVA: 0x000FCBA5 File Offset: 0x000FADA5
		[XmlAttribute("KieuChidinh")]
		[Bindable(true)]
		public byte? KieuChidinh
		{
			get
			{
				return this.GetColumnValue<byte?>("kieu_chidinh");
			}
			set
			{
				base.SetColumnValue("kieu_chidinh", value);
			}
		}

		// Token: 0x1700154D RID: 5453
		// (get) Token: 0x06004058 RID: 16472 RVA: 0x000FCBBC File Offset: 0x000FADBC
		// (set) Token: 0x06004059 RID: 16473 RVA: 0x000FCBD9 File Offset: 0x000FADD9
		[Bindable(true)]
		[XmlAttribute("IdLichsuDoituongKcb")]
		public long? IdLichsuDoituongKcb
		{
			get
			{
				return this.GetColumnValue<long?>("id_lichsu_doituong_Kcb");
			}
			set
			{
				base.SetColumnValue("id_lichsu_doituong_Kcb", value);
			}
		}

		// Token: 0x1700154E RID: 5454
		// (get) Token: 0x0600405A RID: 16474 RVA: 0x000FCBF0 File Offset: 0x000FADF0
		// (set) Token: 0x0600405B RID: 16475 RVA: 0x000FCC0D File Offset: 0x000FAE0D
		[XmlAttribute("MatheBhyt")]
		[Bindable(true)]
		public string MatheBhyt
		{
			get
			{
				return this.GetColumnValue<string>("mathe_bhyt");
			}
			set
			{
				base.SetColumnValue("mathe_bhyt", value);
			}
		}

		// Token: 0x1700154F RID: 5455
		// (get) Token: 0x0600405C RID: 16476 RVA: 0x000FCC20 File Offset: 0x000FAE20
		// (set) Token: 0x0600405D RID: 16477 RVA: 0x000FCC3D File Offset: 0x000FAE3D
		[Bindable(true)]
		[XmlAttribute("IpMaytao")]
		public string IpMaytao
		{
			get
			{
				return this.GetColumnValue<string>("ip_maytao");
			}
			set
			{
				base.SetColumnValue("ip_maytao", value);
			}
		}

		// Token: 0x17001550 RID: 5456
		// (get) Token: 0x0600405E RID: 16478 RVA: 0x000FCC50 File Offset: 0x000FAE50
		// (set) Token: 0x0600405F RID: 16479 RVA: 0x000FCC6D File Offset: 0x000FAE6D
		[Bindable(true)]
		[XmlAttribute("IpMaysua")]
		public string IpMaysua
		{
			get
			{
				return this.GetColumnValue<string>("ip_maysua");
			}
			set
			{
				base.SetColumnValue("ip_maysua", value);
			}
		}

		// Token: 0x17001551 RID: 5457
		// (get) Token: 0x06004060 RID: 16480 RVA: 0x000FCC80 File Offset: 0x000FAE80
		// (set) Token: 0x06004061 RID: 16481 RVA: 0x000FCC9D File Offset: 0x000FAE9D
		[XmlAttribute("TenMaytao")]
		[Bindable(true)]
		public string TenMaytao
		{
			get
			{
				return this.GetColumnValue<string>("ten_maytao");
			}
			set
			{
				base.SetColumnValue("ten_maytao", value);
			}
		}

		// Token: 0x17001552 RID: 5458
		// (get) Token: 0x06004062 RID: 16482 RVA: 0x000FCCB0 File Offset: 0x000FAEB0
		// (set) Token: 0x06004063 RID: 16483 RVA: 0x000FCCCD File Offset: 0x000FAECD
		[Bindable(true)]
		[XmlAttribute("TenMaysua")]
		public string TenMaysua
		{
			get
			{
				return this.GetColumnValue<string>("ten_maysua");
			}
			set
			{
				base.SetColumnValue("ten_maysua", value);
			}
		}

		// Token: 0x17001553 RID: 5459
		// (get) Token: 0x06004064 RID: 16484 RVA: 0x000FCCE0 File Offset: 0x000FAEE0
		// (set) Token: 0x06004065 RID: 16485 RVA: 0x000FCCFD File Offset: 0x000FAEFD
		[XmlAttribute("NguoigiaoMau")]
		[Bindable(true)]
		public string NguoigiaoMau
		{
			get
			{
				return this.GetColumnValue<string>("nguoigiao_mau");
			}
			set
			{
				base.SetColumnValue("nguoigiao_mau", value);
			}
		}

		// Token: 0x17001554 RID: 5460
		// (get) Token: 0x06004066 RID: 16486 RVA: 0x000FCD10 File Offset: 0x000FAF10
		// (set) Token: 0x06004067 RID: 16487 RVA: 0x000FCD2D File Offset: 0x000FAF2D
		[XmlAttribute("NguoinhanMau")]
		[Bindable(true)]
		public string NguoinhanMau
		{
			get
			{
				return this.GetColumnValue<string>("nguoinhan_mau");
			}
			set
			{
				base.SetColumnValue("nguoinhan_mau", value);
			}
		}

		// Token: 0x17001555 RID: 5461
		// (get) Token: 0x06004068 RID: 16488 RVA: 0x000FCD40 File Offset: 0x000FAF40
		// (set) Token: 0x06004069 RID: 16489 RVA: 0x000FCD5D File Offset: 0x000FAF5D
		[XmlAttribute("MotaThem")]
		[Bindable(true)]
		public string MotaThem
		{
			get
			{
				return this.GetColumnValue<string>("mota_them");
			}
			set
			{
				base.SetColumnValue("mota_them", value);
			}
		}

		// Token: 0x17001556 RID: 5462
		// (get) Token: 0x0600406A RID: 16490 RVA: 0x000FCD70 File Offset: 0x000FAF70
		// (set) Token: 0x0600406B RID: 16491 RVA: 0x000FCD8D File Offset: 0x000FAF8D
		[Bindable(true)]
		[XmlAttribute("DaBangiaomau")]
		public byte? DaBangiaomau
		{
			get
			{
				return this.GetColumnValue<byte?>("da_bangiaomau");
			}
			set
			{
				base.SetColumnValue("da_bangiaomau", value);
			}
		}

		// Token: 0x17001557 RID: 5463
		// (get) Token: 0x0600406C RID: 16492 RVA: 0x000FCDA4 File Offset: 0x000FAFA4
		// (set) Token: 0x0600406D RID: 16493 RVA: 0x000FCDC1 File Offset: 0x000FAFC1
		[Bindable(true)]
		[XmlAttribute("LuongmauHoaly")]
		public int? LuongmauHoaly
		{
			get
			{
				return this.GetColumnValue<int?>("luongmau_hoaly");
			}
			set
			{
				base.SetColumnValue("luongmau_hoaly", value);
			}
		}

		// Token: 0x17001558 RID: 5464
		// (get) Token: 0x0600406E RID: 16494 RVA: 0x000FCDD8 File Offset: 0x000FAFD8
		// (set) Token: 0x0600406F RID: 16495 RVA: 0x000FCDF5 File Offset: 0x000FAFF5
		[XmlAttribute("LuongmauVisinh")]
		[Bindable(true)]
		public int? LuongmauVisinh
		{
			get
			{
				return this.GetColumnValue<int?>("luongmau_visinh");
			}
			set
			{
				base.SetColumnValue("luongmau_visinh", value);
			}
		}

		// Token: 0x17001559 RID: 5465
		// (get) Token: 0x06004070 RID: 16496 RVA: 0x000FCE0C File Offset: 0x000FB00C
		// (set) Token: 0x06004071 RID: 16497 RVA: 0x000FCE29 File Offset: 0x000FB029
		[Bindable(true)]
		[XmlAttribute("LuongmauGui")]
		public int? LuongmauGui
		{
			get
			{
				return this.GetColumnValue<int?>("luongmau_gui");
			}
			set
			{
				base.SetColumnValue("luongmau_gui", value);
			}
		}

		// Token: 0x1700155A RID: 5466
		// (get) Token: 0x06004072 RID: 16498 RVA: 0x000FCE40 File Offset: 0x000FB040
		// (set) Token: 0x06004073 RID: 16499 RVA: 0x000FCE5D File Offset: 0x000FB05D
		[XmlAttribute("LuuMau")]
		[Bindable(true)]
		public byte? LuuMau
		{
			get
			{
				return this.GetColumnValue<byte?>("luu_mau");
			}
			set
			{
				base.SetColumnValue("luu_mau", value);
			}
		}

		// Token: 0x1700155B RID: 5467
		// (get) Token: 0x06004074 RID: 16500 RVA: 0x000FCE74 File Offset: 0x000FB074
		// (set) Token: 0x06004075 RID: 16501 RVA: 0x000FCE91 File Offset: 0x000FB091
		[XmlAttribute("DieukienLuumau")]
		[Bindable(true)]
		public string DieukienLuumau
		{
			get
			{
				return this.GetColumnValue<string>("dieukien_luumau");
			}
			set
			{
				base.SetColumnValue("dieukien_luumau", value);
			}
		}

		// Token: 0x1700155C RID: 5468
		// (get) Token: 0x06004076 RID: 16502 RVA: 0x000FCEA4 File Offset: 0x000FB0A4
		// (set) Token: 0x06004077 RID: 16503 RVA: 0x000FCEC1 File Offset: 0x000FB0C1
		[XmlAttribute("ThanhlyMau")]
		[Bindable(true)]
		public byte? ThanhlyMau
		{
			get
			{
				return this.GetColumnValue<byte?>("thanhly_mau");
			}
			set
			{
				base.SetColumnValue("thanhly_mau", value);
			}
		}

		// Token: 0x1700155D RID: 5469
		// (get) Token: 0x06004078 RID: 16504 RVA: 0x000FCED8 File Offset: 0x000FB0D8
		// (set) Token: 0x06004079 RID: 16505 RVA: 0x000FCEF5 File Offset: 0x000FB0F5
		[XmlAttribute("NgayThanhly")]
		[Bindable(true)]
		public DateTime? NgayThanhly
		{
			get
			{
				return this.GetColumnValue<DateTime?>("ngay_thanhly");
			}
			set
			{
				base.SetColumnValue("ngay_thanhly", value);
			}
		}

		// Token: 0x1700155E RID: 5470
		// (get) Token: 0x0600407A RID: 16506 RVA: 0x000FCF0C File Offset: 0x000FB10C
		// (set) Token: 0x0600407B RID: 16507 RVA: 0x000FCF29 File Offset: 0x000FB129
		[Bindable(true)]
		[XmlAttribute("NguoiThanhly")]
		public string NguoiThanhly
		{
			get
			{
				return this.GetColumnValue<string>("nguoi_thanhly");
			}
			set
			{
				base.SetColumnValue("nguoi_thanhly", value);
			}
		}

		// Token: 0x1700155F RID: 5471
		// (get) Token: 0x0600407C RID: 16508 RVA: 0x000FCF3C File Offset: 0x000FB13C
		// (set) Token: 0x0600407D RID: 16509 RVA: 0x000FCF59 File Offset: 0x000FB159
		[XmlAttribute("LastActionName")]
		[Bindable(true)]
		public string LastActionName
		{
			get
			{
				return this.GetColumnValue<string>("LastActionName");
			}
			set
			{
				base.SetColumnValue("LastActionName", value);
			}
		}

		// Token: 0x17001560 RID: 5472
		// (get) Token: 0x0600407E RID: 16510 RVA: 0x000FCF6C File Offset: 0x000FB16C
		// (set) Token: 0x0600407F RID: 16511 RVA: 0x000FCF89 File Offset: 0x000FB189
		[Bindable(true)]
		[XmlAttribute("Chon")]
		public int Chon
		{
			get
			{
				return this.GetColumnValue<int>("CHON");
			}
			set
			{
				base.SetColumnValue("CHON", value);
			}
		}

		// Token: 0x17001561 RID: 5473
		// (get) Token: 0x06004080 RID: 16512 RVA: 0x000FCFA0 File Offset: 0x000FB1A0
		// (set) Token: 0x06004081 RID: 16513 RVA: 0x000FCFBD File Offset: 0x000FB1BD
		[XmlAttribute("PtramBhytNoitru")]
		[Bindable(true)]
		public decimal? PtramBhytNoitru
		{
			get
			{
				return this.GetColumnValue<decimal?>("ptram_bhyt_noitru");
			}
			set
			{
				base.SetColumnValue("ptram_bhyt_noitru", value);
			}
		}

		// Token: 0x17001562 RID: 5474
		// (get) Token: 0x06004082 RID: 16514 RVA: 0x000FCFD4 File Offset: 0x000FB1D4
		// (set) Token: 0x06004083 RID: 16515 RVA: 0x000FCFF1 File Offset: 0x000FB1F1
		[XmlAttribute("Tt")]
		[Bindable(true)]
		public decimal? Tt
		{
			get
			{
				return this.GetColumnValue<decimal?>("TT");
			}
			set
			{
				base.SetColumnValue("TT", value);
			}
		}

		// Token: 0x17001563 RID: 5475
		// (get) Token: 0x06004084 RID: 16516 RVA: 0x000FD008 File Offset: 0x000FB208
		// (set) Token: 0x06004085 RID: 16517 RVA: 0x000FD025 File Offset: 0x000FB225
		[XmlAttribute("TtBn")]
		[Bindable(true)]
		public decimal? TtBn
		{
			get
			{
				return this.GetColumnValue<decimal?>("TT_BN");
			}
			set
			{
				base.SetColumnValue("TT_BN", value);
			}
		}

		// Token: 0x17001564 RID: 5476
		// (get) Token: 0x06004086 RID: 16518 RVA: 0x000FD03C File Offset: 0x000FB23C
		// (set) Token: 0x06004087 RID: 16519 RVA: 0x000FD059 File Offset: 0x000FB259
		[XmlAttribute("TtBnKhongPhuthu")]
		[Bindable(true)]
		public decimal? TtBnKhongPhuthu
		{
			get
			{
				return this.GetColumnValue<decimal?>("TT_BN_KHONG_PHUTHU");
			}
			set
			{
				base.SetColumnValue("TT_BN_KHONG_PHUTHU", value);
			}
		}

		// Token: 0x17001565 RID: 5477
		// (get) Token: 0x06004088 RID: 16520 RVA: 0x000FD070 File Offset: 0x000FB270
		// (set) Token: 0x06004089 RID: 16521 RVA: 0x000FD08D File Offset: 0x000FB28D
		[Bindable(true)]
		[XmlAttribute("TtBhyt")]
		public decimal? TtBhyt
		{
			get
			{
				return this.GetColumnValue<decimal?>("TT_BHYT");
			}
			set
			{
				base.SetColumnValue("TT_BHYT", value);
			}
		}

		// Token: 0x17001566 RID: 5478
		// (get) Token: 0x0600408A RID: 16522 RVA: 0x000FD0A4 File Offset: 0x000FB2A4
		// (set) Token: 0x0600408B RID: 16523 RVA: 0x000FD0C1 File Offset: 0x000FB2C1
		[XmlAttribute("TtKhongPhuthu")]
		[Bindable(true)]
		public decimal? TtKhongPhuthu
		{
			get
			{
				return this.GetColumnValue<decimal?>("TT_KHONG_PHUTHU");
			}
			set
			{
				base.SetColumnValue("TT_KHONG_PHUTHU", value);
			}
		}

		// Token: 0x17001567 RID: 5479
		// (get) Token: 0x0600408C RID: 16524 RVA: 0x000FD0D8 File Offset: 0x000FB2D8
		// (set) Token: 0x0600408D RID: 16525 RVA: 0x000FD0F5 File Offset: 0x000FB2F5
		[XmlAttribute("TtPhuthu")]
		[Bindable(true)]
		public decimal? TtPhuthu
		{
			get
			{
				return this.GetColumnValue<decimal?>("TT_PHUTHU");
			}
			set
			{
				base.SetColumnValue("TT_PHUTHU", value);
			}
		}

		// Token: 0x17001568 RID: 5480
		// (get) Token: 0x0600408E RID: 16526 RVA: 0x000FD10C File Offset: 0x000FB30C
		// (set) Token: 0x0600408F RID: 16527 RVA: 0x000FD129 File Offset: 0x000FB329
		[Bindable(true)]
		[XmlAttribute("TenPhongchidinh")]
		public string TenPhongchidinh
		{
			get
			{
				return this.GetColumnValue<string>("ten_phongchidinh");
			}
			set
			{
				base.SetColumnValue("ten_phongchidinh", value);
			}
		}

		// Token: 0x17001569 RID: 5481
		// (get) Token: 0x06004090 RID: 16528 RVA: 0x000FD13C File Offset: 0x000FB33C
		// (set) Token: 0x06004091 RID: 16529 RVA: 0x000FD159 File Offset: 0x000FB359
		[XmlAttribute("TenKhoachidinh")]
		[Bindable(true)]
		public string TenKhoachidinh
		{
			get
			{
				return this.GetColumnValue<string>("ten_khoachidinh");
			}
			set
			{
				base.SetColumnValue("ten_khoachidinh", value);
			}
		}

		// Token: 0x1700156A RID: 5482
		// (get) Token: 0x06004092 RID: 16530 RVA: 0x000FD16C File Offset: 0x000FB36C
		// (set) Token: 0x06004093 RID: 16531 RVA: 0x000FD189 File Offset: 0x000FB389
		[Bindable(true)]
		[XmlAttribute("TenBacsiChidinh")]
		public string TenBacsiChidinh
		{
			get
			{
				return this.GetColumnValue<string>("ten_bacsi_chidinh");
			}
			set
			{
				base.SetColumnValue("ten_bacsi_chidinh", value);
			}
		}

		// Token: 0x1700156B RID: 5483
		// (get) Token: 0x06004094 RID: 16532 RVA: 0x000FD19C File Offset: 0x000FB39C
		// (set) Token: 0x06004095 RID: 16533 RVA: 0x000FD1B9 File Offset: 0x000FB3B9
		[Bindable(true)]
		[XmlAttribute("TenDoituongKcb")]
		public string TenDoituongKcb
		{
			get
			{
				return this.GetColumnValue<string>("ten_doituong_kcb");
			}
			set
			{
				base.SetColumnValue("ten_doituong_kcb", value);
			}
		}

		// Token: 0x1700156C RID: 5484
		// (get) Token: 0x06004096 RID: 16534 RVA: 0x000FD1CC File Offset: 0x000FB3CC
		// (set) Token: 0x06004097 RID: 16535 RVA: 0x000FD1E9 File Offset: 0x000FB3E9
		[XmlAttribute("IdChitietchidinh")]
		[Bindable(true)]
		public long IdChitietchidinh
		{
			get
			{
				return this.GetColumnValue<long>("id_chitietchidinh");
			}
			set
			{
				base.SetColumnValue("id_chitietchidinh", value);
			}
		}

		// Token: 0x1700156D RID: 5485
		// (get) Token: 0x06004098 RID: 16536 RVA: 0x000FD200 File Offset: 0x000FB400
		// (set) Token: 0x06004099 RID: 16537 RVA: 0x000FD21D File Offset: 0x000FB41D
		[Bindable(true)]
		[XmlAttribute("IdChitietdichvu")]
		public int IdChitietdichvu
		{
			get
			{
				return this.GetColumnValue<int>("id_chitietdichvu");
			}
			set
			{
				base.SetColumnValue("id_chitietdichvu", value);
			}
		}

		// Token: 0x1700156E RID: 5486
		// (get) Token: 0x0600409A RID: 16538 RVA: 0x000FD234 File Offset: 0x000FB434
		// (set) Token: 0x0600409B RID: 16539 RVA: 0x000FD251 File Offset: 0x000FB451
		[XmlAttribute("IdDichvu")]
		[Bindable(true)]
		public short? IdDichvu
		{
			get
			{
				return this.GetColumnValue<short?>("id_dichvu");
			}
			set
			{
				base.SetColumnValue("id_dichvu", value);
			}
		}

		// Token: 0x1700156F RID: 5487
		// (get) Token: 0x0600409C RID: 16540 RVA: 0x000FD268 File Offset: 0x000FB468
		// (set) Token: 0x0600409D RID: 16541 RVA: 0x000FD285 File Offset: 0x000FB485
		[XmlAttribute("PtramBhyt")]
		[Bindable(true)]
		public decimal? PtramBhyt
		{
			get
			{
				return this.GetColumnValue<decimal?>("ptram_bhyt");
			}
			set
			{
				base.SetColumnValue("ptram_bhyt", value);
			}
		}

		// Token: 0x17001570 RID: 5488
		// (get) Token: 0x0600409E RID: 16542 RVA: 0x000FD29C File Offset: 0x000FB49C
		// (set) Token: 0x0600409F RID: 16543 RVA: 0x000FD2B9 File Offset: 0x000FB4B9
		[XmlAttribute("PtramBhytGoc")]
		[Bindable(true)]
		public decimal? PtramBhytGoc
		{
			get
			{
				return this.GetColumnValue<decimal?>("ptram_bhyt_goc");
			}
			set
			{
				base.SetColumnValue("ptram_bhyt_goc", value);
			}
		}

		// Token: 0x17001571 RID: 5489
		// (get) Token: 0x060040A0 RID: 16544 RVA: 0x000FD2D0 File Offset: 0x000FB4D0
		// (set) Token: 0x060040A1 RID: 16545 RVA: 0x000FD2ED File Offset: 0x000FB4ED
		[Bindable(true)]
		[XmlAttribute("GiaDanhmuc")]
		public decimal GiaDanhmuc
		{
			get
			{
				return this.GetColumnValue<decimal>("gia_danhmuc");
			}
			set
			{
				base.SetColumnValue("gia_danhmuc", value);
			}
		}

		// Token: 0x17001572 RID: 5490
		// (get) Token: 0x060040A2 RID: 16546 RVA: 0x000FD304 File Offset: 0x000FB504
		// (set) Token: 0x060040A3 RID: 16547 RVA: 0x000FD321 File Offset: 0x000FB521
		[Bindable(true)]
		[XmlAttribute("DonGia")]
		public decimal? DonGia
		{
			get
			{
				return this.GetColumnValue<decimal?>("don_gia");
			}
			set
			{
				base.SetColumnValue("don_gia", value);
			}
		}

		// Token: 0x17001573 RID: 5491
		// (get) Token: 0x060040A4 RID: 16548 RVA: 0x000FD338 File Offset: 0x000FB538
		// (set) Token: 0x060040A5 RID: 16549 RVA: 0x000FD355 File Offset: 0x000FB555
		[XmlAttribute("PhuThu")]
		[Bindable(true)]
		public decimal? PhuThu
		{
			get
			{
				return this.GetColumnValue<decimal?>("phu_thu");
			}
			set
			{
				base.SetColumnValue("phu_thu", value);
			}
		}

		// Token: 0x17001574 RID: 5492
		// (get) Token: 0x060040A6 RID: 16550 RVA: 0x000FD36C File Offset: 0x000FB56C
		// (set) Token: 0x060040A7 RID: 16551 RVA: 0x000FD389 File Offset: 0x000FB589
		[Bindable(true)]
		[XmlAttribute("BhytChitra")]
		public decimal? BhytChitra
		{
			get
			{
				return this.GetColumnValue<decimal?>("bhyt_chitra");
			}
			set
			{
				base.SetColumnValue("bhyt_chitra", value);
			}
		}

		// Token: 0x17001575 RID: 5493
		// (get) Token: 0x060040A8 RID: 16552 RVA: 0x000FD3A0 File Offset: 0x000FB5A0
		// (set) Token: 0x060040A9 RID: 16553 RVA: 0x000FD3BD File Offset: 0x000FB5BD
		[XmlAttribute("BnhanChitra")]
		[Bindable(true)]
		public decimal? BnhanChitra
		{
			get
			{
				return this.GetColumnValue<decimal?>("bnhan_chitra");
			}
			set
			{
				base.SetColumnValue("bnhan_chitra", value);
			}
		}

		// Token: 0x17001576 RID: 5494
		// (get) Token: 0x060040AA RID: 16554 RVA: 0x000FD3D4 File Offset: 0x000FB5D4
		// (set) Token: 0x060040AB RID: 16555 RVA: 0x000FD3F1 File Offset: 0x000FB5F1
		[XmlAttribute("IdLoaichidinh")]
		[Bindable(true)]
		public byte? IdLoaichidinh
		{
			get
			{
				return this.GetColumnValue<byte?>("id_loaichidinh");
			}
			set
			{
				base.SetColumnValue("id_loaichidinh", value);
			}
		}

		// Token: 0x17001577 RID: 5495
		// (get) Token: 0x060040AC RID: 16556 RVA: 0x000FD408 File Offset: 0x000FB608
		// (set) Token: 0x060040AD RID: 16557 RVA: 0x000FD425 File Offset: 0x000FB625
		[XmlAttribute("TinhtrangThanhtoanChitiet")]
		[Bindable(true)]
		public byte? TinhtrangThanhtoanChitiet
		{
			get
			{
				return this.GetColumnValue<byte?>("tinhtrang_thanhtoan_chitiet");
			}
			set
			{
				base.SetColumnValue("tinhtrang_thanhtoan_chitiet", value);
			}
		}

		// Token: 0x17001578 RID: 5496
		// (get) Token: 0x060040AE RID: 16558 RVA: 0x000FD43C File Offset: 0x000FB63C
		// (set) Token: 0x060040AF RID: 16559 RVA: 0x000FD459 File Offset: 0x000FB659
		[XmlAttribute("NgayThanhtoanChitiet")]
		[Bindable(true)]
		public DateTime? NgayThanhtoanChitiet
		{
			get
			{
				return this.GetColumnValue<DateTime?>("ngay_thanhtoan_chitiet");
			}
			set
			{
				base.SetColumnValue("ngay_thanhtoan_chitiet", value);
			}
		}

		// Token: 0x17001579 RID: 5497
		// (get) Token: 0x060040B0 RID: 16560 RVA: 0x000FD470 File Offset: 0x000FB670
		// (set) Token: 0x060040B1 RID: 16561 RVA: 0x000FD48D File Offset: 0x000FB68D
		[Bindable(true)]
		[XmlAttribute("TrangthaiHuy")]
		public byte? TrangthaiHuy
		{
			get
			{
				return this.GetColumnValue<byte?>("trangthai_huy");
			}
			set
			{
				base.SetColumnValue("trangthai_huy", value);
			}
		}

		// Token: 0x1700157A RID: 5498
		// (get) Token: 0x060040B2 RID: 16562 RVA: 0x000FD4A4 File Offset: 0x000FB6A4
		// (set) Token: 0x060040B3 RID: 16563 RVA: 0x000FD4C1 File Offset: 0x000FB6C1
		[XmlAttribute("TuTuc")]
		[Bindable(true)]
		public byte? TuTuc
		{
			get
			{
				return this.GetColumnValue<byte?>("tu_tuc");
			}
			set
			{
				base.SetColumnValue("tu_tuc", value);
			}
		}

		// Token: 0x1700157B RID: 5499
		// (get) Token: 0x060040B4 RID: 16564 RVA: 0x000FD4D8 File Offset: 0x000FB6D8
		// (set) Token: 0x060040B5 RID: 16565 RVA: 0x000FD4F5 File Offset: 0x000FB6F5
		[Bindable(true)]
		[XmlAttribute("SoLuong")]
		public int? SoLuong
		{
			get
			{
				return this.GetColumnValue<int?>("so_luong");
			}
			set
			{
				base.SetColumnValue("so_luong", value);
			}
		}

		// Token: 0x1700157C RID: 5500
		// (get) Token: 0x060040B6 RID: 16566 RVA: 0x000FD50C File Offset: 0x000FB70C
		// (set) Token: 0x060040B7 RID: 16567 RVA: 0x000FD529 File Offset: 0x000FB729
		[XmlAttribute("TrangthaiChitiet")]
		[Bindable(true)]
		public byte? TrangthaiChitiet
		{
			get
			{
				return this.GetColumnValue<byte?>("trangthai_chitiet");
			}
			set
			{
				base.SetColumnValue("trangthai_chitiet", value);
			}
		}

		// Token: 0x1700157D RID: 5501
		// (get) Token: 0x060040B8 RID: 16568 RVA: 0x000FD540 File Offset: 0x000FB740
		// (set) Token: 0x060040B9 RID: 16569 RVA: 0x000FD55D File Offset: 0x000FB75D
		[XmlAttribute("TrangthaiBhyt")]
		[Bindable(true)]
		public byte? TrangthaiBhyt
		{
			get
			{
				return this.GetColumnValue<byte?>("trangthai_bhyt");
			}
			set
			{
				base.SetColumnValue("trangthai_bhyt", value);
			}
		}

		// Token: 0x1700157E RID: 5502
		// (get) Token: 0x060040BA RID: 16570 RVA: 0x000FD574 File Offset: 0x000FB774
		// (set) Token: 0x060040BB RID: 16571 RVA: 0x000FD591 File Offset: 0x000FB791
		[XmlAttribute("HienthiBaocao")]
		[Bindable(true)]
		public byte HienthiBaocao
		{
			get
			{
				return this.GetColumnValue<byte>("hienthi_baocao");
			}
			set
			{
				base.SetColumnValue("hienthi_baocao", value);
			}
		}

		// Token: 0x1700157F RID: 5503
		// (get) Token: 0x060040BC RID: 16572 RVA: 0x000FD5A8 File Offset: 0x000FB7A8
		// (set) Token: 0x060040BD RID: 16573 RVA: 0x000FD5C5 File Offset: 0x000FB7C5
		[Bindable(true)]
		[XmlAttribute("IdThanhtoan")]
		public long? IdThanhtoan
		{
			get
			{
				return this.GetColumnValue<long?>("id_thanhtoan");
			}
			set
			{
				base.SetColumnValue("id_thanhtoan", value);
			}
		}

		// Token: 0x17001580 RID: 5504
		// (get) Token: 0x060040BE RID: 16574 RVA: 0x000FD5DC File Offset: 0x000FB7DC
		// (set) Token: 0x060040BF RID: 16575 RVA: 0x000FD5F9 File Offset: 0x000FB7F9
		[Bindable(true)]
		[XmlAttribute("IdKhoaThuchien")]
		public short? IdKhoaThuchien
		{
			get
			{
				return this.GetColumnValue<short?>("id_khoa_thuchien");
			}
			set
			{
				base.SetColumnValue("id_khoa_thuchien", value);
			}
		}

		// Token: 0x17001581 RID: 5505
		// (get) Token: 0x060040C0 RID: 16576 RVA: 0x000FD610 File Offset: 0x000FB810
		// (set) Token: 0x060040C1 RID: 16577 RVA: 0x000FD62D File Offset: 0x000FB82D
		[XmlAttribute("IdPhongThuchien")]
		[Bindable(true)]
		public short? IdPhongThuchien
		{
			get
			{
				return this.GetColumnValue<short?>("id_phong_thuchien");
			}
			set
			{
				base.SetColumnValue("id_phong_thuchien", value);
			}
		}

		// Token: 0x17001582 RID: 5506
		// (get) Token: 0x060040C2 RID: 16578 RVA: 0x000FD644 File Offset: 0x000FB844
		// (set) Token: 0x060040C3 RID: 16579 RVA: 0x000FD661 File Offset: 0x000FB861
		[XmlAttribute("FTPImage")]
		[Bindable(true)]
		public byte? FTPImage
		{
			get
			{
				return this.GetColumnValue<byte?>("FTPImage");
			}
			set
			{
				base.SetColumnValue("FTPImage", value);
			}
		}

		// Token: 0x17001583 RID: 5507
		// (get) Token: 0x060040C4 RID: 16580 RVA: 0x000FD678 File Offset: 0x000FB878
		// (set) Token: 0x060040C5 RID: 16581 RVA: 0x000FD695 File Offset: 0x000FB895
		[Bindable(true)]
		[XmlAttribute("NhomCls")]
		public string NhomCls
		{
			get
			{
				return this.GetColumnValue<string>("NHOM_CLS");
			}
			set
			{
				base.SetColumnValue("NHOM_CLS", value);
			}
		}

		// Token: 0x17001584 RID: 5508
		// (get) Token: 0x060040C6 RID: 16582 RVA: 0x000FD6A8 File Offset: 0x000FB8A8
		// (set) Token: 0x060040C7 RID: 16583 RVA: 0x000FD6C5 File Offset: 0x000FB8C5
		[XmlAttribute("TenKhoaThuchien")]
		[Bindable(true)]
		public string TenKhoaThuchien
		{
			get
			{
				return this.GetColumnValue<string>("ten_khoa_thuchien");
			}
			set
			{
				base.SetColumnValue("ten_khoa_thuchien", value);
			}
		}

		// Token: 0x17001585 RID: 5509
		// (get) Token: 0x060040C8 RID: 16584 RVA: 0x000FD6D8 File Offset: 0x000FB8D8
		// (set) Token: 0x060040C9 RID: 16585 RVA: 0x000FD6F5 File Offset: 0x000FB8F5
		[Bindable(true)]
		[XmlAttribute("TenKhoaThuchienChitiet")]
		public string TenKhoaThuchienChitiet
		{
			get
			{
				return this.GetColumnValue<string>("ten_khoa_thuchien_chitiet");
			}
			set
			{
				base.SetColumnValue("ten_khoa_thuchien_chitiet", value);
			}
		}

		// Token: 0x17001586 RID: 5510
		// (get) Token: 0x060040CA RID: 16586 RVA: 0x000FD708 File Offset: 0x000FB908
		// (set) Token: 0x060040CB RID: 16587 RVA: 0x000FD725 File Offset: 0x000FB925
		[Bindable(true)]
		[XmlAttribute("TenPhongThuchien")]
		public string TenPhongThuchien
		{
			get
			{
				return this.GetColumnValue<string>("ten_phong_thuchien");
			}
			set
			{
				base.SetColumnValue("ten_phong_thuchien", value);
			}
		}

		// Token: 0x17001587 RID: 5511
		// (get) Token: 0x060040CC RID: 16588 RVA: 0x000FD738 File Offset: 0x000FB938
		// (set) Token: 0x060040CD RID: 16589 RVA: 0x000FD755 File Offset: 0x000FB955
		[XmlAttribute("TenPhongThuchienChitiet")]
		[Bindable(true)]
		public string TenPhongThuchienChitiet
		{
			get
			{
				return this.GetColumnValue<string>("ten_phong_thuchien_chitiet");
			}
			set
			{
				base.SetColumnValue("ten_phong_thuchien_chitiet", value);
			}
		}

		// Token: 0x17001588 RID: 5512
		// (get) Token: 0x060040CE RID: 16590 RVA: 0x000FD768 File Offset: 0x000FB968
		// (set) Token: 0x060040CF RID: 16591 RVA: 0x000FD785 File Offset: 0x000FB985
		[Bindable(true)]
		[XmlAttribute("ChiDan")]
		public string ChiDan
		{
			get
			{
				return this.GetColumnValue<string>("chi_dan");
			}
			set
			{
				base.SetColumnValue("chi_dan", value);
			}
		}

		// Token: 0x17001589 RID: 5513
		// (get) Token: 0x060040D0 RID: 16592 RVA: 0x000FD798 File Offset: 0x000FB998
		// (set) Token: 0x060040D1 RID: 16593 RVA: 0x000FD7B5 File Offset: 0x000FB9B5
		[XmlAttribute("ChidanDichvu")]
		[Bindable(true)]
		public string ChidanDichvu
		{
			get
			{
				return this.GetColumnValue<string>("chidan_dichvu");
			}
			set
			{
				base.SetColumnValue("chidan_dichvu", value);
			}
		}

		// Token: 0x1700158A RID: 5514
		// (get) Token: 0x060040D2 RID: 16594 RVA: 0x000FD7C8 File Offset: 0x000FB9C8
		// (set) Token: 0x060040D3 RID: 16595 RVA: 0x000FD7E5 File Offset: 0x000FB9E5
		[XmlAttribute("MaChitietdichvu")]
		[Bindable(true)]
		public string MaChitietdichvu
		{
			get
			{
				return this.GetColumnValue<string>("ma_chitietdichvu");
			}
			set
			{
				base.SetColumnValue("ma_chitietdichvu", value);
			}
		}

		// Token: 0x1700158B RID: 5515
		// (get) Token: 0x060040D4 RID: 16596 RVA: 0x000FD7F8 File Offset: 0x000FB9F8
		// (set) Token: 0x060040D5 RID: 16597 RVA: 0x000FD815 File Offset: 0x000FBA15
		[XmlAttribute("MaChitietdichvuBhyt")]
		[Bindable(true)]
		public string MaChitietdichvuBhyt
		{
			get
			{
				return this.GetColumnValue<string>("ma_chitietdichvu_bhyt");
			}
			set
			{
				base.SetColumnValue("ma_chitietdichvu_bhyt", value);
			}
		}

		// Token: 0x1700158C RID: 5516
		// (get) Token: 0x060040D6 RID: 16598 RVA: 0x000FD828 File Offset: 0x000FBA28
		// (set) Token: 0x060040D7 RID: 16599 RVA: 0x000FD845 File Offset: 0x000FBA45
		[Bindable(true)]
		[XmlAttribute("TenChitietdichvu")]
		public string TenChitietdichvu
		{
			get
			{
				return this.GetColumnValue<string>("ten_chitietdichvu");
			}
			set
			{
				base.SetColumnValue("ten_chitietdichvu", value);
			}
		}

		// Token: 0x1700158D RID: 5517
		// (get) Token: 0x060040D8 RID: 16600 RVA: 0x000FD858 File Offset: 0x000FBA58
		// (set) Token: 0x060040D9 RID: 16601 RVA: 0x000FD875 File Offset: 0x000FBA75
		[Bindable(true)]
		[XmlAttribute("TenChitietdichvuBhyt")]
		public string TenChitietdichvuBhyt
		{
			get
			{
				return this.GetColumnValue<string>("ten_chitietdichvu_bhyt");
			}
			set
			{
				base.SetColumnValue("ten_chitietdichvu_bhyt", value);
			}
		}

		// Token: 0x1700158E RID: 5518
		// (get) Token: 0x060040DA RID: 16602 RVA: 0x000FD888 File Offset: 0x000FBA88
		// (set) Token: 0x060040DB RID: 16603 RVA: 0x000FD8A5 File Offset: 0x000FBAA5
		[XmlAttribute("MaDichvu")]
		[Bindable(true)]
		public string MaDichvu
		{
			get
			{
				return this.GetColumnValue<string>("ma_dichvu");
			}
			set
			{
				base.SetColumnValue("ma_dichvu", value);
			}
		}

		// Token: 0x1700158F RID: 5519
		// (get) Token: 0x060040DC RID: 16604 RVA: 0x000FD8B8 File Offset: 0x000FBAB8
		// (set) Token: 0x060040DD RID: 16605 RVA: 0x000FD8D5 File Offset: 0x000FBAD5
		[Bindable(true)]
		[XmlAttribute("MaBhyt")]
		public string MaBhyt
		{
			get
			{
				return this.GetColumnValue<string>("ma_bhyt");
			}
			set
			{
				base.SetColumnValue("ma_bhyt", value);
			}
		}

		// Token: 0x17001590 RID: 5520
		// (get) Token: 0x060040DE RID: 16606 RVA: 0x000FD8E8 File Offset: 0x000FBAE8
		// (set) Token: 0x060040DF RID: 16607 RVA: 0x000FD905 File Offset: 0x000FBB05
		[XmlAttribute("TenDichvu")]
		[Bindable(true)]
		public string TenDichvu
		{
			get
			{
				return this.GetColumnValue<string>("ten_dichvu");
			}
			set
			{
				base.SetColumnValue("ten_dichvu", value);
			}
		}

		// Token: 0x17001591 RID: 5521
		// (get) Token: 0x060040E0 RID: 16608 RVA: 0x000FD918 File Offset: 0x000FBB18
		// (set) Token: 0x060040E1 RID: 16609 RVA: 0x000FD935 File Offset: 0x000FBB35
		[XmlAttribute("TenBhyt")]
		[Bindable(true)]
		public string TenBhyt
		{
			get
			{
				return this.GetColumnValue<string>("ten_bhyt");
			}
			set
			{
				base.SetColumnValue("ten_bhyt", value);
			}
		}

		// Token: 0x17001592 RID: 5522
		// (get) Token: 0x060040E2 RID: 16610 RVA: 0x000FD948 File Offset: 0x000FBB48
		// (set) Token: 0x060040E3 RID: 16611 RVA: 0x000FD965 File Offset: 0x000FBB65
		[XmlAttribute("MaLoaidichvu")]
		[Bindable(true)]
		public string MaLoaidichvu
		{
			get
			{
				return this.GetColumnValue<string>("ma_loaidichvu");
			}
			set
			{
				base.SetColumnValue("ma_loaidichvu", value);
			}
		}

		// Token: 0x17001593 RID: 5523
		// (get) Token: 0x060040E4 RID: 16612 RVA: 0x000FD978 File Offset: 0x000FBB78
		// (set) Token: 0x060040E5 RID: 16613 RVA: 0x000FD995 File Offset: 0x000FBB95
		[XmlAttribute("TenLoaidichvu")]
		[Bindable(true)]
		public string TenLoaidichvu
		{
			get
			{
				return this.GetColumnValue<string>("ten_loaidichvu");
			}
			set
			{
				base.SetColumnValue("ten_loaidichvu", value);
			}
		}

		// Token: 0x17001594 RID: 5524
		// (get) Token: 0x060040E6 RID: 16614 RVA: 0x000FD9A8 File Offset: 0x000FBBA8
		// (set) Token: 0x060040E7 RID: 16615 RVA: 0x000FD9C5 File Offset: 0x000FBBC5
		[Bindable(true)]
		[XmlAttribute("SttHthiDichvu")]
		public short SttHthiDichvu
		{
			get
			{
				return this.GetColumnValue<short>("stt_hthi_dichvu");
			}
			set
			{
				base.SetColumnValue("stt_hthi_dichvu", value);
			}
		}

		// Token: 0x17001595 RID: 5525
		// (get) Token: 0x060040E8 RID: 16616 RVA: 0x000FD9DC File Offset: 0x000FBBDC
		// (set) Token: 0x060040E9 RID: 16617 RVA: 0x000FD9F9 File Offset: 0x000FBBF9
		[XmlAttribute("SttHthiChitiet")]
		[Bindable(true)]
		public int? SttHthiChitiet
		{
			get
			{
				return this.GetColumnValue<int?>("stt_hthi_chitiet");
			}
			set
			{
				base.SetColumnValue("stt_hthi_chitiet", value);
			}
		}

		// Token: 0x17001596 RID: 5526
		// (get) Token: 0x060040EA RID: 16618 RVA: 0x000FDA10 File Offset: 0x000FBC10
		// (set) Token: 0x060040EB RID: 16619 RVA: 0x000FDA2D File Offset: 0x000FBC2D
		[Bindable(true)]
		[XmlAttribute("CoChitiet")]
		public byte? CoChitiet
		{
			get
			{
				return this.GetColumnValue<byte?>("co_chitiet");
			}
			set
			{
				base.SetColumnValue("co_chitiet", value);
			}
		}

		// Token: 0x17001597 RID: 5527
		// (get) Token: 0x060040EC RID: 16620 RVA: 0x000FDA44 File Offset: 0x000FBC44
		// (set) Token: 0x060040ED RID: 16621 RVA: 0x000FDA61 File Offset: 0x000FBC61
		[XmlAttribute("TenNhombaocaoChitiet")]
		[Bindable(true)]
		public string TenNhombaocaoChitiet
		{
			get
			{
				return this.GetColumnValue<string>("ten_nhombaocao_chitiet");
			}
			set
			{
				base.SetColumnValue("ten_nhombaocao_chitiet", value);
			}
		}

		// Token: 0x17001598 RID: 5528
		// (get) Token: 0x060040EE RID: 16622 RVA: 0x000FDA74 File Offset: 0x000FBC74
		// (set) Token: 0x060040EF RID: 16623 RVA: 0x000FDA91 File Offset: 0x000FBC91
		[XmlAttribute("TenDonvitinh")]
		[Bindable(true)]
		public string TenDonvitinh
		{
			get
			{
				return this.GetColumnValue<string>("ten_donvitinh");
			}
			set
			{
				base.SetColumnValue("ten_donvitinh", value);
			}
		}

		// Token: 0x17001599 RID: 5529
		// (get) Token: 0x060040F0 RID: 16624 RVA: 0x000FDAA4 File Offset: 0x000FBCA4
		// (set) Token: 0x060040F1 RID: 16625 RVA: 0x000FDAC1 File Offset: 0x000FBCC1
		[XmlAttribute("Idvungkhaosat")]
		[Bindable(true)]
		public int? Idvungkhaosat
		{
			get
			{
				return this.GetColumnValue<int?>("idvungkhaosat");
			}
			set
			{
				base.SetColumnValue("idvungkhaosat", value);
			}
		}

		// Token: 0x1700159A RID: 5530
		// (get) Token: 0x060040F2 RID: 16626 RVA: 0x000FDAD8 File Offset: 0x000FBCD8
		// (set) Token: 0x060040F3 RID: 16627 RVA: 0x000FDAF5 File Offset: 0x000FBCF5
		[Bindable(true)]
		[XmlAttribute("IdVungkhaosat")]
		public int? IdVungkhaosat
		{
			get
			{
				return this.GetColumnValue<int?>("id_vungkhaosat");
			}
			set
			{
				base.SetColumnValue("id_vungkhaosat", value);
			}
		}

		// Token: 0x1700159B RID: 5531
		// (get) Token: 0x060040F4 RID: 16628 RVA: 0x000FDB0C File Offset: 0x000FBD0C
		// (set) Token: 0x060040F5 RID: 16629 RVA: 0x000FDB29 File Offset: 0x000FBD29
		[Bindable(true)]
		[XmlAttribute("Tenvungkhaosat")]
		public string Tenvungkhaosat
		{
			get
			{
				return this.GetColumnValue<string>("tenvungkhaosat");
			}
			set
			{
				base.SetColumnValue("tenvungkhaosat", value);
			}
		}

		// Token: 0x1700159C RID: 5532
		// (get) Token: 0x060040F6 RID: 16630 RVA: 0x000FDB3C File Offset: 0x000FBD3C
		// (set) Token: 0x060040F7 RID: 16631 RVA: 0x000FDB59 File Offset: 0x000FBD59
		[XmlAttribute("TenVungkhaosatChitiet")]
		[Bindable(true)]
		public string TenVungkhaosatChitiet
		{
			get
			{
				return this.GetColumnValue<string>("ten_vungkhaosat_chitiet");
			}
			set
			{
				base.SetColumnValue("ten_vungkhaosat_chitiet", value);
			}
		}

		// Token: 0x1700159D RID: 5533
		// (get) Token: 0x060040F8 RID: 16632 RVA: 0x000FDB6C File Offset: 0x000FBD6C
		// (set) Token: 0x060040F9 RID: 16633 RVA: 0x000FDB89 File Offset: 0x000FBD89
		[Bindable(true)]
		[XmlAttribute("TenNhombaocaoDichvu")]
		public string TenNhombaocaoDichvu
		{
			get
			{
				return this.GetColumnValue<string>("ten_nhombaocao_dichvu");
			}
			set
			{
				base.SetColumnValue("ten_nhombaocao_dichvu", value);
			}
		}

		// Token: 0x1700159E RID: 5534
		// (get) Token: 0x060040FA RID: 16634 RVA: 0x000FDB9C File Offset: 0x000FBD9C
		// (set) Token: 0x060040FB RID: 16635 RVA: 0x000FDBB9 File Offset: 0x000FBDB9
		[XmlAttribute("TenNhominphieucls")]
		[Bindable(true)]
		public string TenNhominphieucls
		{
			get
			{
				return this.GetColumnValue<string>("ten_nhominphieucls");
			}
			set
			{
				base.SetColumnValue("ten_nhominphieucls", value);
			}
		}

		// Token: 0x1700159F RID: 5535
		// (get) Token: 0x060040FC RID: 16636 RVA: 0x000FDBCC File Offset: 0x000FBDCC
		// (set) Token: 0x060040FD RID: 16637 RVA: 0x000FDBE9 File Offset: 0x000FBDE9
		[XmlAttribute("NhomInCls")]
		[Bindable(true)]
		public string NhomInCls
		{
			get
			{
				return this.GetColumnValue<string>("nhom_in_cls");
			}
			set
			{
				base.SetColumnValue("nhom_in_cls", value);
			}
		}

		// Token: 0x170015A0 RID: 5536
		// (get) Token: 0x060040FE RID: 16638 RVA: 0x000FDBFC File Offset: 0x000FBDFC
		// (set) Token: 0x060040FF RID: 16639 RVA: 0x000FDC19 File Offset: 0x000FBE19
		[XmlAttribute("NhomBaocaoDichvu")]
		[Bindable(true)]
		public string NhomBaocaoDichvu
		{
			get
			{
				return this.GetColumnValue<string>("nhom_baocao_dichvu");
			}
			set
			{
				base.SetColumnValue("nhom_baocao_dichvu", value);
			}
		}

		// Token: 0x170015A1 RID: 5537
		// (get) Token: 0x06004100 RID: 16640 RVA: 0x000FDC2C File Offset: 0x000FBE2C
		// (set) Token: 0x06004101 RID: 16641 RVA: 0x000FDC49 File Offset: 0x000FBE49
		[XmlAttribute("SttHthiNhominphieucls")]
		[Bindable(true)]
		public int SttHthiNhominphieucls
		{
			get
			{
				return this.GetColumnValue<int>("stt_hthi_nhominphieucls");
			}
			set
			{
				base.SetColumnValue("stt_hthi_nhominphieucls", value);
			}
		}

		// Token: 0x170015A2 RID: 5538
		// (get) Token: 0x06004102 RID: 16642 RVA: 0x000FDC60 File Offset: 0x000FBE60
		// (set) Token: 0x06004103 RID: 16643 RVA: 0x000FDC7D File Offset: 0x000FBE7D
		[Bindable(true)]
		[XmlAttribute("BinhthuongNam")]
		public string BinhthuongNam
		{
			get
			{
				return this.GetColumnValue<string>("binhthuong_nam");
			}
			set
			{
				base.SetColumnValue("binhthuong_nam", value);
			}
		}

		// Token: 0x170015A3 RID: 5539
		// (get) Token: 0x06004104 RID: 16644 RVA: 0x000FDC90 File Offset: 0x000FBE90
		// (set) Token: 0x06004105 RID: 16645 RVA: 0x000FDCAD File Offset: 0x000FBEAD
		[XmlAttribute("BinhthuongNu")]
		[Bindable(true)]
		public string BinhthuongNu
		{
			get
			{
				return this.GetColumnValue<string>("binhthuong_nu");
			}
			set
			{
				base.SetColumnValue("binhthuong_nu", value);
			}
		}

		// Token: 0x170015A4 RID: 5540
		// (get) Token: 0x06004106 RID: 16646 RVA: 0x000FDCC0 File Offset: 0x000FBEC0
		// (set) Token: 0x06004107 RID: 16647 RVA: 0x000FDCDD File Offset: 0x000FBEDD
		[Bindable(true)]
		[XmlAttribute("IdBacsiThuchien")]
		public short? IdBacsiThuchien
		{
			get
			{
				return this.GetColumnValue<short?>("id_bacsi_thuchien");
			}
			set
			{
				base.SetColumnValue("id_bacsi_thuchien", value);
			}
		}

		// Token: 0x170015A5 RID: 5541
		// (get) Token: 0x06004108 RID: 16648 RVA: 0x000FDCF4 File Offset: 0x000FBEF4
		// (set) Token: 0x06004109 RID: 16649 RVA: 0x000FDD11 File Offset: 0x000FBF11
		[XmlAttribute("NguoiThuchien")]
		[Bindable(true)]
		public string NguoiThuchien
		{
			get
			{
				return this.GetColumnValue<string>("nguoi_thuchien");
			}
			set
			{
				base.SetColumnValue("nguoi_thuchien", value);
			}
		}

		// Token: 0x170015A6 RID: 5542
		// (get) Token: 0x0600410A RID: 16650 RVA: 0x000FDD24 File Offset: 0x000FBF24
		// (set) Token: 0x0600410B RID: 16651 RVA: 0x000FDD41 File Offset: 0x000FBF41
		[XmlAttribute("NgayThuchien")]
		[Bindable(true)]
		public DateTime? NgayThuchien
		{
			get
			{
				return this.GetColumnValue<DateTime?>("ngay_thuchien");
			}
			set
			{
				base.SetColumnValue("ngay_thuchien", value);
			}
		}

		// Token: 0x170015A7 RID: 5543
		// (get) Token: 0x0600410C RID: 16652 RVA: 0x000FDD58 File Offset: 0x000FBF58
		// (set) Token: 0x0600410D RID: 16653 RVA: 0x000FDD75 File Offset: 0x000FBF75
		[XmlAttribute("ImgPath1")]
		[Bindable(true)]
		public string ImgPath1
		{
			get
			{
				return this.GetColumnValue<string>("imgPath1");
			}
			set
			{
				base.SetColumnValue("imgPath1", value);
			}
		}

		// Token: 0x170015A8 RID: 5544
		// (get) Token: 0x0600410E RID: 16654 RVA: 0x000FDD88 File Offset: 0x000FBF88
		// (set) Token: 0x0600410F RID: 16655 RVA: 0x000FDDA5 File Offset: 0x000FBFA5
		[XmlAttribute("ImgPath2")]
		[Bindable(true)]
		public string ImgPath2
		{
			get
			{
				return this.GetColumnValue<string>("imgPath2");
			}
			set
			{
				base.SetColumnValue("imgPath2", value);
			}
		}

		// Token: 0x170015A9 RID: 5545
		// (get) Token: 0x06004110 RID: 16656 RVA: 0x000FDDB8 File Offset: 0x000FBFB8
		// (set) Token: 0x06004111 RID: 16657 RVA: 0x000FDDD5 File Offset: 0x000FBFD5
		[Bindable(true)]
		[XmlAttribute("ImgPath3")]
		public string ImgPath3
		{
			get
			{
				return this.GetColumnValue<string>("imgPath3");
			}
			set
			{
				base.SetColumnValue("imgPath3", value);
			}
		}

		// Token: 0x170015AA RID: 5546
		// (get) Token: 0x06004112 RID: 16658 RVA: 0x000FDDE8 File Offset: 0x000FBFE8
		// (set) Token: 0x06004113 RID: 16659 RVA: 0x000FDE05 File Offset: 0x000FC005
		[XmlAttribute("ImgPath4")]
		[Bindable(true)]
		public string ImgPath4
		{
			get
			{
				return this.GetColumnValue<string>("imgPath4");
			}
			set
			{
				base.SetColumnValue("imgPath4", value);
			}
		}

		// Token: 0x170015AB RID: 5547
		// (get) Token: 0x06004114 RID: 16660 RVA: 0x000FDE18 File Offset: 0x000FC018
		// (set) Token: 0x06004115 RID: 16661 RVA: 0x000FDE35 File Offset: 0x000FC035
		[Bindable(true)]
		[XmlAttribute("IdGoi")]
		public int? IdGoi
		{
			get
			{
				return this.GetColumnValue<int?>("id_goi");
			}
			set
			{
				base.SetColumnValue("id_goi", value);
			}
		}

		// Token: 0x170015AC RID: 5548
		// (get) Token: 0x06004116 RID: 16662 RVA: 0x000FDE4C File Offset: 0x000FC04C
		// (set) Token: 0x06004117 RID: 16663 RVA: 0x000FDE69 File Offset: 0x000FC069
		[XmlAttribute("TrongGoi")]
		[Bindable(true)]
		public byte TrongGoi
		{
			get
			{
				return this.GetColumnValue<byte>("trong_goi");
			}
			set
			{
				base.SetColumnValue("trong_goi", value);
			}
		}

		// Token: 0x170015AD RID: 5549
		// (get) Token: 0x06004118 RID: 16664 RVA: 0x000FDE80 File Offset: 0x000FC080
		// (set) Token: 0x06004119 RID: 16665 RVA: 0x000FDE9D File Offset: 0x000FC09D
		[XmlAttribute("KetQua")]
		[Bindable(true)]
		public string KetQua
		{
			get
			{
				return this.GetColumnValue<string>("ket_qua");
			}
			set
			{
				base.SetColumnValue("ket_qua", value);
			}
		}

		// Token: 0x0600411A RID: 16666 RVA: 0x000FDEB0 File Offset: 0x000FC0B0
		public new CT GetColumnValue<CT>(string columnName)
		{
			return base.GetColumnValue<CT>(columnName);
		}

		// Token: 0x0600411B RID: 16667 RVA: 0x000FDECC File Offset: 0x000FC0CC
		public object GetColumnValue(string columnName)
		{
			return base.GetColumnValue<object>(columnName);
		}

		// Token: 0x02000227 RID: 551
		public struct Columns
		{
			// Token: 0x04000BFF RID: 3071
			public static string IdChidinh = "id_chidinh";

			// Token: 0x04000C00 RID: 3072
			public static string IdKham = "id_kham";

			// Token: 0x04000C01 RID: 3073
			public static string IdBuongGiuong = "id_buong_giuong";

			// Token: 0x04000C02 RID: 3074
			public static string IdDieutri = "id_dieutri";

			// Token: 0x04000C03 RID: 3075
			public static string IdKhoadieutri = "id_khoadieutri";

			// Token: 0x04000C04 RID: 3076
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x04000C05 RID: 3077
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x04000C06 RID: 3078
			public static string NgayChidinh = "ngay_chidinh";

			// Token: 0x04000C07 RID: 3079
			public static string IdBacsiChidinh = "id_bacsi_chidinh";

			// Token: 0x04000C08 RID: 3080
			public static string IdPhongChidinh = "id_phong_chidinh";

			// Token: 0x04000C09 RID: 3081
			public static string NgayThanhtoan = "ngay_thanhtoan";

			// Token: 0x04000C0A RID: 3082
			public static string TrangthaiThanhtoan = "trangthai_thanhtoan";

			// Token: 0x04000C0B RID: 3083
			public static string TrangThai = "trang_thai";

			// Token: 0x04000C0C RID: 3084
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000C0D RID: 3085
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000C0E RID: 3086
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000C0F RID: 3087
			public static string NgaySua = "ngay_sua";

			// Token: 0x04000C10 RID: 3088
			public static string TinhtrangIn = "tinhtrang_in";

			// Token: 0x04000C11 RID: 3089
			public static string Barcode = "barcode";

			// Token: 0x04000C12 RID: 3090
			public static string Noitru = "noitru";

			// Token: 0x04000C13 RID: 3091
			public static string IdKhoaChidinh = "id_khoa_chidinh";

			// Token: 0x04000C14 RID: 3092
			public static string MaKhoaChidinh = "ma_khoa_chidinh";

			// Token: 0x04000C15 RID: 3093
			public static string MaChidinh = "ma_chidinh";

			// Token: 0x04000C16 RID: 3094
			public static string MaBenhpham = "ma_benhpham";

			// Token: 0x04000C17 RID: 3095
			public static string IdDoituongKcb = "id_doituong_kcb";

			// Token: 0x04000C18 RID: 3096
			public static string IdLoaidoituongKcb = "id_loaidoituong_kcb";

			// Token: 0x04000C19 RID: 3097
			public static string MaDoituongKcb = "ma_doituong_kcb";

			// Token: 0x04000C1A RID: 3098
			public static string KieuChidinh = "kieu_chidinh";

			// Token: 0x04000C1B RID: 3099
			public static string IdLichsuDoituongKcb = "id_lichsu_doituong_Kcb";

			// Token: 0x04000C1C RID: 3100
			public static string MatheBhyt = "mathe_bhyt";

			// Token: 0x04000C1D RID: 3101
			public static string IpMaytao = "ip_maytao";

			// Token: 0x04000C1E RID: 3102
			public static string IpMaysua = "ip_maysua";

			// Token: 0x04000C1F RID: 3103
			public static string TenMaytao = "ten_maytao";

			// Token: 0x04000C20 RID: 3104
			public static string TenMaysua = "ten_maysua";

			// Token: 0x04000C21 RID: 3105
			public static string NguoigiaoMau = "nguoigiao_mau";

			// Token: 0x04000C22 RID: 3106
			public static string NguoinhanMau = "nguoinhan_mau";

			// Token: 0x04000C23 RID: 3107
			public static string MotaThem = "mota_them";

			// Token: 0x04000C24 RID: 3108
			public static string DaBangiaomau = "da_bangiaomau";

			// Token: 0x04000C25 RID: 3109
			public static string LuongmauHoaly = "luongmau_hoaly";

			// Token: 0x04000C26 RID: 3110
			public static string LuongmauVisinh = "luongmau_visinh";

			// Token: 0x04000C27 RID: 3111
			public static string LuongmauGui = "luongmau_gui";

			// Token: 0x04000C28 RID: 3112
			public static string LuuMau = "luu_mau";

			// Token: 0x04000C29 RID: 3113
			public static string DieukienLuumau = "dieukien_luumau";

			// Token: 0x04000C2A RID: 3114
			public static string ThanhlyMau = "thanhly_mau";

			// Token: 0x04000C2B RID: 3115
			public static string NgayThanhly = "ngay_thanhly";

			// Token: 0x04000C2C RID: 3116
			public static string NguoiThanhly = "nguoi_thanhly";

			// Token: 0x04000C2D RID: 3117
			public static string LastActionName = "LastActionName";

			// Token: 0x04000C2E RID: 3118
			public static string Chon = "CHON";

			// Token: 0x04000C2F RID: 3119
			public static string PtramBhytNoitru = "ptram_bhyt_noitru";

			// Token: 0x04000C30 RID: 3120
			public static string Tt = "TT";

			// Token: 0x04000C31 RID: 3121
			public static string TtBn = "TT_BN";

			// Token: 0x04000C32 RID: 3122
			public static string TtBnKhongPhuthu = "TT_BN_KHONG_PHUTHU";

			// Token: 0x04000C33 RID: 3123
			public static string TtBhyt = "TT_BHYT";

			// Token: 0x04000C34 RID: 3124
			public static string TtKhongPhuthu = "TT_KHONG_PHUTHU";

			// Token: 0x04000C35 RID: 3125
			public static string TtPhuthu = "TT_PHUTHU";

			// Token: 0x04000C36 RID: 3126
			public static string TenPhongchidinh = "ten_phongchidinh";

			// Token: 0x04000C37 RID: 3127
			public static string TenKhoachidinh = "ten_khoachidinh";

			// Token: 0x04000C38 RID: 3128
			public static string TenBacsiChidinh = "ten_bacsi_chidinh";

			// Token: 0x04000C39 RID: 3129
			public static string TenDoituongKcb = "ten_doituong_kcb";

			// Token: 0x04000C3A RID: 3130
			public static string IdChitietchidinh = "id_chitietchidinh";

			// Token: 0x04000C3B RID: 3131
			public static string IdChitietdichvu = "id_chitietdichvu";

			// Token: 0x04000C3C RID: 3132
			public static string IdDichvu = "id_dichvu";

			// Token: 0x04000C3D RID: 3133
			public static string PtramBhyt = "ptram_bhyt";

			// Token: 0x04000C3E RID: 3134
			public static string PtramBhytGoc = "ptram_bhyt_goc";

			// Token: 0x04000C3F RID: 3135
			public static string GiaDanhmuc = "gia_danhmuc";

			// Token: 0x04000C40 RID: 3136
			public static string DonGia = "don_gia";

			// Token: 0x04000C41 RID: 3137
			public static string PhuThu = "phu_thu";

			// Token: 0x04000C42 RID: 3138
			public static string BhytChitra = "bhyt_chitra";

			// Token: 0x04000C43 RID: 3139
			public static string BnhanChitra = "bnhan_chitra";

			// Token: 0x04000C44 RID: 3140
			public static string IdLoaichidinh = "id_loaichidinh";

			// Token: 0x04000C45 RID: 3141
			public static string TinhtrangThanhtoanChitiet = "tinhtrang_thanhtoan_chitiet";

			// Token: 0x04000C46 RID: 3142
			public static string NgayThanhtoanChitiet = "ngay_thanhtoan_chitiet";

			// Token: 0x04000C47 RID: 3143
			public static string TrangthaiHuy = "trangthai_huy";

			// Token: 0x04000C48 RID: 3144
			public static string TuTuc = "tu_tuc";

			// Token: 0x04000C49 RID: 3145
			public static string SoLuong = "so_luong";

			// Token: 0x04000C4A RID: 3146
			public static string TrangthaiChitiet = "trangthai_chitiet";

			// Token: 0x04000C4B RID: 3147
			public static string TrangthaiBhyt = "trangthai_bhyt";

			// Token: 0x04000C4C RID: 3148
			public static string HienthiBaocao = "hienthi_baocao";

			// Token: 0x04000C4D RID: 3149
			public static string IdThanhtoan = "id_thanhtoan";

			// Token: 0x04000C4E RID: 3150
			public static string IdKhoaThuchien = "id_khoa_thuchien";

			// Token: 0x04000C4F RID: 3151
			public static string IdPhongThuchien = "id_phong_thuchien";

			// Token: 0x04000C50 RID: 3152
			public static string FTPImage = "FTPImage";

			// Token: 0x04000C51 RID: 3153
			public static string NhomCls = "NHOM_CLS";

			// Token: 0x04000C52 RID: 3154
			public static string TenKhoaThuchien = "ten_khoa_thuchien";

			// Token: 0x04000C53 RID: 3155
			public static string TenKhoaThuchienChitiet = "ten_khoa_thuchien_chitiet";

			// Token: 0x04000C54 RID: 3156
			public static string TenPhongThuchien = "ten_phong_thuchien";

			// Token: 0x04000C55 RID: 3157
			public static string TenPhongThuchienChitiet = "ten_phong_thuchien_chitiet";

			// Token: 0x04000C56 RID: 3158
			public static string ChiDan = "chi_dan";

			// Token: 0x04000C57 RID: 3159
			public static string ChidanDichvu = "chidan_dichvu";

			// Token: 0x04000C58 RID: 3160
			public static string MaChitietdichvu = "ma_chitietdichvu";

			// Token: 0x04000C59 RID: 3161
			public static string MaChitietdichvuBhyt = "ma_chitietdichvu_bhyt";

			// Token: 0x04000C5A RID: 3162
			public static string TenChitietdichvu = "ten_chitietdichvu";

			// Token: 0x04000C5B RID: 3163
			public static string TenChitietdichvuBhyt = "ten_chitietdichvu_bhyt";

			// Token: 0x04000C5C RID: 3164
			public static string MaDichvu = "ma_dichvu";

			// Token: 0x04000C5D RID: 3165
			public static string MaBhyt = "ma_bhyt";

			// Token: 0x04000C5E RID: 3166
			public static string TenDichvu = "ten_dichvu";

			// Token: 0x04000C5F RID: 3167
			public static string TenBhyt = "ten_bhyt";

			// Token: 0x04000C60 RID: 3168
			public static string MaLoaidichvu = "ma_loaidichvu";

			// Token: 0x04000C61 RID: 3169
			public static string TenLoaidichvu = "ten_loaidichvu";

			// Token: 0x04000C62 RID: 3170
			public static string SttHthiDichvu = "stt_hthi_dichvu";

			// Token: 0x04000C63 RID: 3171
			public static string SttHthiChitiet = "stt_hthi_chitiet";

			// Token: 0x04000C64 RID: 3172
			public static string CoChitiet = "co_chitiet";

			// Token: 0x04000C65 RID: 3173
			public static string TenNhombaocaoChitiet = "ten_nhombaocao_chitiet";

			// Token: 0x04000C66 RID: 3174
			public static string TenDonvitinh = "ten_donvitinh";

			// Token: 0x04000C67 RID: 3175
			public static string Idvungkhaosat = "idvungkhaosat";

			// Token: 0x04000C68 RID: 3176
			public static string IdVungkhaosat = "id_vungkhaosat";

			// Token: 0x04000C69 RID: 3177
			public static string Tenvungkhaosat = "tenvungkhaosat";

			// Token: 0x04000C6A RID: 3178
			public static string TenVungkhaosatChitiet = "ten_vungkhaosat_chitiet";

			// Token: 0x04000C6B RID: 3179
			public static string TenNhombaocaoDichvu = "ten_nhombaocao_dichvu";

			// Token: 0x04000C6C RID: 3180
			public static string TenNhominphieucls = "ten_nhominphieucls";

			// Token: 0x04000C6D RID: 3181
			public static string NhomInCls = "nhom_in_cls";

			// Token: 0x04000C6E RID: 3182
			public static string NhomBaocaoDichvu = "nhom_baocao_dichvu";

			// Token: 0x04000C6F RID: 3183
			public static string SttHthiNhominphieucls = "stt_hthi_nhominphieucls";

			// Token: 0x04000C70 RID: 3184
			public static string BinhthuongNam = "binhthuong_nam";

			// Token: 0x04000C71 RID: 3185
			public static string BinhthuongNu = "binhthuong_nu";

			// Token: 0x04000C72 RID: 3186
			public static string IdBacsiThuchien = "id_bacsi_thuchien";

			// Token: 0x04000C73 RID: 3187
			public static string NguoiThuchien = "nguoi_thuchien";

			// Token: 0x04000C74 RID: 3188
			public static string NgayThuchien = "ngay_thuchien";

			// Token: 0x04000C75 RID: 3189
			public static string ImgPath1 = "imgPath1";

			// Token: 0x04000C76 RID: 3190
			public static string ImgPath2 = "imgPath2";

			// Token: 0x04000C77 RID: 3191
			public static string ImgPath3 = "imgPath3";

			// Token: 0x04000C78 RID: 3192
			public static string ImgPath4 = "imgPath4";

			// Token: 0x04000C79 RID: 3193
			public static string IdGoi = "id_goi";

			// Token: 0x04000C7A RID: 3194
			public static string TrongGoi = "trong_goi";

			// Token: 0x04000C7B RID: 3195
			public static string KetQua = "ket_qua";
		}
	}
}
