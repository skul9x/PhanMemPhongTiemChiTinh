using System;
using System.ComponentModel;
using System.Data;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020002BE RID: 702
	[Serializable]
	public class VKcbChidinhcl : ReadOnlyRecord<VKcbChidinhcl>, IReadOnlyRecord
	{
		// Token: 0x060055A4 RID: 21924 RVA: 0x0015546A File Offset: 0x0015366A
		protected static void SetSQLProps()
		{
			VKcbChidinhcl.GetTableSchema();
		}

		// Token: 0x17001D4A RID: 7498
		// (get) Token: 0x060055A5 RID: 21925 RVA: 0x00155474 File Offset: 0x00153674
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

		// Token: 0x060055A6 RID: 21926 RVA: 0x001554A4 File Offset: 0x001536A4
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
				tableColumn50.DataType = DbType.Decimal;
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
				tableColumn54.DataType = DbType.Decimal;
				tableColumn54.MaxLength = 0;
				tableColumn54.AutoIncrement = false;
				tableColumn54.IsNullable = true;
				tableColumn54.IsPrimaryKey = false;
				tableColumn54.IsForeignKey = false;
				tableColumn54.IsReadOnly = false;
				table.Columns.Add(tableColumn54);
				TableSchema.TableColumn tableColumn55 = new TableSchema.TableColumn(table);
				tableColumn55.ColumnName = "TT_PHUTHU";
				tableColumn55.DataType = DbType.Decimal;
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
				tableColumn67.ColumnName = "tyle_tt";
				tableColumn67.DataType = DbType.Decimal;
				tableColumn67.MaxLength = 0;
				tableColumn67.AutoIncrement = false;
				tableColumn67.IsNullable = true;
				tableColumn67.IsPrimaryKey = false;
				tableColumn67.IsForeignKey = false;
				tableColumn67.IsReadOnly = false;
				table.Columns.Add(tableColumn67);
				TableSchema.TableColumn tableColumn68 = new TableSchema.TableColumn(table);
				tableColumn68.ColumnName = "phu_thu";
				tableColumn68.DataType = DbType.Currency;
				tableColumn68.MaxLength = 0;
				tableColumn68.AutoIncrement = false;
				tableColumn68.IsNullable = true;
				tableColumn68.IsPrimaryKey = false;
				tableColumn68.IsForeignKey = false;
				tableColumn68.IsReadOnly = false;
				table.Columns.Add(tableColumn68);
				TableSchema.TableColumn tableColumn69 = new TableSchema.TableColumn(table);
				tableColumn69.ColumnName = "bhyt_chitra";
				tableColumn69.DataType = DbType.Decimal;
				tableColumn69.MaxLength = 0;
				tableColumn69.AutoIncrement = false;
				tableColumn69.IsNullable = true;
				tableColumn69.IsPrimaryKey = false;
				tableColumn69.IsForeignKey = false;
				tableColumn69.IsReadOnly = false;
				table.Columns.Add(tableColumn69);
				TableSchema.TableColumn tableColumn70 = new TableSchema.TableColumn(table);
				tableColumn70.ColumnName = "bnhan_chitra";
				tableColumn70.DataType = DbType.Decimal;
				tableColumn70.MaxLength = 0;
				tableColumn70.AutoIncrement = false;
				tableColumn70.IsNullable = true;
				tableColumn70.IsPrimaryKey = false;
				tableColumn70.IsForeignKey = false;
				tableColumn70.IsReadOnly = false;
				table.Columns.Add(tableColumn70);
				TableSchema.TableColumn tableColumn71 = new TableSchema.TableColumn(table);
				tableColumn71.ColumnName = "id_loaichidinh";
				tableColumn71.DataType = DbType.Byte;
				tableColumn71.MaxLength = 0;
				tableColumn71.AutoIncrement = false;
				tableColumn71.IsNullable = true;
				tableColumn71.IsPrimaryKey = false;
				tableColumn71.IsForeignKey = false;
				tableColumn71.IsReadOnly = false;
				table.Columns.Add(tableColumn71);
				TableSchema.TableColumn tableColumn72 = new TableSchema.TableColumn(table);
				tableColumn72.ColumnName = "tinhtrang_thanhtoan_chitiet";
				tableColumn72.DataType = DbType.Byte;
				tableColumn72.MaxLength = 0;
				tableColumn72.AutoIncrement = false;
				tableColumn72.IsNullable = true;
				tableColumn72.IsPrimaryKey = false;
				tableColumn72.IsForeignKey = false;
				tableColumn72.IsReadOnly = false;
				table.Columns.Add(tableColumn72);
				TableSchema.TableColumn tableColumn73 = new TableSchema.TableColumn(table);
				tableColumn73.ColumnName = "ngay_thanhtoan_chitiet";
				tableColumn73.DataType = DbType.DateTime;
				tableColumn73.MaxLength = 0;
				tableColumn73.AutoIncrement = false;
				tableColumn73.IsNullable = true;
				tableColumn73.IsPrimaryKey = false;
				tableColumn73.IsForeignKey = false;
				tableColumn73.IsReadOnly = false;
				table.Columns.Add(tableColumn73);
				TableSchema.TableColumn tableColumn74 = new TableSchema.TableColumn(table);
				tableColumn74.ColumnName = "trangthai_huy";
				tableColumn74.DataType = DbType.Byte;
				tableColumn74.MaxLength = 0;
				tableColumn74.AutoIncrement = false;
				tableColumn74.IsNullable = true;
				tableColumn74.IsPrimaryKey = false;
				tableColumn74.IsForeignKey = false;
				tableColumn74.IsReadOnly = false;
				table.Columns.Add(tableColumn74);
				TableSchema.TableColumn tableColumn75 = new TableSchema.TableColumn(table);
				tableColumn75.ColumnName = "tu_tuc";
				tableColumn75.DataType = DbType.Byte;
				tableColumn75.MaxLength = 0;
				tableColumn75.AutoIncrement = false;
				tableColumn75.IsNullable = true;
				tableColumn75.IsPrimaryKey = false;
				tableColumn75.IsForeignKey = false;
				tableColumn75.IsReadOnly = false;
				table.Columns.Add(tableColumn75);
				TableSchema.TableColumn tableColumn76 = new TableSchema.TableColumn(table);
				tableColumn76.ColumnName = "so_luong";
				tableColumn76.DataType = DbType.Decimal;
				tableColumn76.MaxLength = 0;
				tableColumn76.AutoIncrement = false;
				tableColumn76.IsNullable = true;
				tableColumn76.IsPrimaryKey = false;
				tableColumn76.IsForeignKey = false;
				tableColumn76.IsReadOnly = false;
				table.Columns.Add(tableColumn76);
				TableSchema.TableColumn tableColumn77 = new TableSchema.TableColumn(table);
				tableColumn77.ColumnName = "trangthai_chitiet";
				tableColumn77.DataType = DbType.Byte;
				tableColumn77.MaxLength = 0;
				tableColumn77.AutoIncrement = false;
				tableColumn77.IsNullable = true;
				tableColumn77.IsPrimaryKey = false;
				tableColumn77.IsForeignKey = false;
				tableColumn77.IsReadOnly = false;
				table.Columns.Add(tableColumn77);
				TableSchema.TableColumn tableColumn78 = new TableSchema.TableColumn(table);
				tableColumn78.ColumnName = "trangthai_chuyencls";
				tableColumn78.DataType = DbType.Byte;
				tableColumn78.MaxLength = 0;
				tableColumn78.AutoIncrement = false;
				tableColumn78.IsNullable = true;
				tableColumn78.IsPrimaryKey = false;
				tableColumn78.IsForeignKey = false;
				tableColumn78.IsReadOnly = false;
				table.Columns.Add(tableColumn78);
				TableSchema.TableColumn tableColumn79 = new TableSchema.TableColumn(table);
				tableColumn79.ColumnName = "trangthai_bhyt";
				tableColumn79.DataType = DbType.Byte;
				tableColumn79.MaxLength = 0;
				tableColumn79.AutoIncrement = false;
				tableColumn79.IsNullable = true;
				tableColumn79.IsPrimaryKey = false;
				tableColumn79.IsForeignKey = false;
				tableColumn79.IsReadOnly = false;
				table.Columns.Add(tableColumn79);
				TableSchema.TableColumn tableColumn80 = new TableSchema.TableColumn(table);
				tableColumn80.ColumnName = "hienthi_baocao";
				tableColumn80.DataType = DbType.Byte;
				tableColumn80.MaxLength = 0;
				tableColumn80.AutoIncrement = false;
				tableColumn80.IsNullable = false;
				tableColumn80.IsPrimaryKey = false;
				tableColumn80.IsForeignKey = false;
				tableColumn80.IsReadOnly = false;
				table.Columns.Add(tableColumn80);
				TableSchema.TableColumn tableColumn81 = new TableSchema.TableColumn(table);
				tableColumn81.ColumnName = "id_thanhtoan";
				tableColumn81.DataType = DbType.Int64;
				tableColumn81.MaxLength = 0;
				tableColumn81.AutoIncrement = false;
				tableColumn81.IsNullable = true;
				tableColumn81.IsPrimaryKey = false;
				tableColumn81.IsForeignKey = false;
				tableColumn81.IsReadOnly = false;
				table.Columns.Add(tableColumn81);
				TableSchema.TableColumn tableColumn82 = new TableSchema.TableColumn(table);
				tableColumn82.ColumnName = "id_khoa_thuchien";
				tableColumn82.DataType = DbType.Int16;
				tableColumn82.MaxLength = 0;
				tableColumn82.AutoIncrement = false;
				tableColumn82.IsNullable = true;
				tableColumn82.IsPrimaryKey = false;
				tableColumn82.IsForeignKey = false;
				tableColumn82.IsReadOnly = false;
				table.Columns.Add(tableColumn82);
				TableSchema.TableColumn tableColumn83 = new TableSchema.TableColumn(table);
				tableColumn83.ColumnName = "id_phong_thuchien";
				tableColumn83.DataType = DbType.Int16;
				tableColumn83.MaxLength = 0;
				tableColumn83.AutoIncrement = false;
				tableColumn83.IsNullable = true;
				tableColumn83.IsPrimaryKey = false;
				tableColumn83.IsForeignKey = false;
				tableColumn83.IsReadOnly = false;
				table.Columns.Add(tableColumn83);
				TableSchema.TableColumn tableColumn84 = new TableSchema.TableColumn(table);
				tableColumn84.ColumnName = "FTPImage";
				tableColumn84.DataType = DbType.Byte;
				tableColumn84.MaxLength = 0;
				tableColumn84.AutoIncrement = false;
				tableColumn84.IsNullable = true;
				tableColumn84.IsPrimaryKey = false;
				tableColumn84.IsForeignKey = false;
				tableColumn84.IsReadOnly = false;
				table.Columns.Add(tableColumn84);
				TableSchema.TableColumn tableColumn85 = new TableSchema.TableColumn(table);
				tableColumn85.ColumnName = "NHOM_CLS";
				tableColumn85.DataType = DbType.String;
				tableColumn85.MaxLength = 255;
				tableColumn85.AutoIncrement = false;
				tableColumn85.IsNullable = true;
				tableColumn85.IsPrimaryKey = false;
				tableColumn85.IsForeignKey = false;
				tableColumn85.IsReadOnly = false;
				table.Columns.Add(tableColumn85);
				TableSchema.TableColumn tableColumn86 = new TableSchema.TableColumn(table);
				tableColumn86.ColumnName = "ten_khoa_thuchien";
				tableColumn86.DataType = DbType.String;
				tableColumn86.MaxLength = 100;
				tableColumn86.AutoIncrement = false;
				tableColumn86.IsNullable = false;
				tableColumn86.IsPrimaryKey = false;
				tableColumn86.IsForeignKey = false;
				tableColumn86.IsReadOnly = false;
				table.Columns.Add(tableColumn86);
				TableSchema.TableColumn tableColumn87 = new TableSchema.TableColumn(table);
				tableColumn87.ColumnName = "ten_khoa_thuchien_chitiet";
				tableColumn87.DataType = DbType.String;
				tableColumn87.MaxLength = 100;
				tableColumn87.AutoIncrement = false;
				tableColumn87.IsNullable = false;
				tableColumn87.IsPrimaryKey = false;
				tableColumn87.IsForeignKey = false;
				tableColumn87.IsReadOnly = false;
				table.Columns.Add(tableColumn87);
				TableSchema.TableColumn tableColumn88 = new TableSchema.TableColumn(table);
				tableColumn88.ColumnName = "ten_phong_thuchien";
				tableColumn88.DataType = DbType.String;
				tableColumn88.MaxLength = 100;
				tableColumn88.AutoIncrement = false;
				tableColumn88.IsNullable = false;
				tableColumn88.IsPrimaryKey = false;
				tableColumn88.IsForeignKey = false;
				tableColumn88.IsReadOnly = false;
				table.Columns.Add(tableColumn88);
				TableSchema.TableColumn tableColumn89 = new TableSchema.TableColumn(table);
				tableColumn89.ColumnName = "ten_phong_thuchien_chitiet";
				tableColumn89.DataType = DbType.String;
				tableColumn89.MaxLength = 100;
				tableColumn89.AutoIncrement = false;
				tableColumn89.IsNullable = false;
				tableColumn89.IsPrimaryKey = false;
				tableColumn89.IsForeignKey = false;
				tableColumn89.IsReadOnly = false;
				table.Columns.Add(tableColumn89);
				TableSchema.TableColumn tableColumn90 = new TableSchema.TableColumn(table);
				tableColumn90.ColumnName = "chi_dan";
				tableColumn90.DataType = DbType.String;
				tableColumn90.MaxLength = 255;
				tableColumn90.AutoIncrement = false;
				tableColumn90.IsNullable = true;
				tableColumn90.IsPrimaryKey = false;
				tableColumn90.IsForeignKey = false;
				tableColumn90.IsReadOnly = false;
				table.Columns.Add(tableColumn90);
				TableSchema.TableColumn tableColumn91 = new TableSchema.TableColumn(table);
				tableColumn91.ColumnName = "chidan_dichvu";
				tableColumn91.DataType = DbType.String;
				tableColumn91.MaxLength = 255;
				tableColumn91.AutoIncrement = false;
				tableColumn91.IsNullable = false;
				tableColumn91.IsPrimaryKey = false;
				tableColumn91.IsForeignKey = false;
				tableColumn91.IsReadOnly = false;
				table.Columns.Add(tableColumn91);
				TableSchema.TableColumn tableColumn92 = new TableSchema.TableColumn(table);
				tableColumn92.ColumnName = "ma_chitietdichvu";
				tableColumn92.DataType = DbType.String;
				tableColumn92.MaxLength = 20;
				tableColumn92.AutoIncrement = false;
				tableColumn92.IsNullable = true;
				tableColumn92.IsPrimaryKey = false;
				tableColumn92.IsForeignKey = false;
				tableColumn92.IsReadOnly = false;
				table.Columns.Add(tableColumn92);
				TableSchema.TableColumn tableColumn93 = new TableSchema.TableColumn(table);
				tableColumn93.ColumnName = "ma_chitietdichvu_bhyt";
				tableColumn93.DataType = DbType.String;
				tableColumn93.MaxLength = 20;
				tableColumn93.AutoIncrement = false;
				tableColumn93.IsNullable = true;
				tableColumn93.IsPrimaryKey = false;
				tableColumn93.IsForeignKey = false;
				tableColumn93.IsReadOnly = false;
				table.Columns.Add(tableColumn93);
				TableSchema.TableColumn tableColumn94 = new TableSchema.TableColumn(table);
				tableColumn94.ColumnName = "ten_chitietdichvu";
				tableColumn94.DataType = DbType.String;
				tableColumn94.MaxLength = 300;
				tableColumn94.AutoIncrement = false;
				tableColumn94.IsNullable = false;
				tableColumn94.IsPrimaryKey = false;
				tableColumn94.IsForeignKey = false;
				tableColumn94.IsReadOnly = false;
				table.Columns.Add(tableColumn94);
				TableSchema.TableColumn tableColumn95 = new TableSchema.TableColumn(table);
				tableColumn95.ColumnName = "ten_chitietdichvu_bhyt";
				tableColumn95.DataType = DbType.String;
				tableColumn95.MaxLength = 300;
				tableColumn95.AutoIncrement = false;
				tableColumn95.IsNullable = true;
				tableColumn95.IsPrimaryKey = false;
				tableColumn95.IsForeignKey = false;
				tableColumn95.IsReadOnly = false;
				table.Columns.Add(tableColumn95);
				TableSchema.TableColumn tableColumn96 = new TableSchema.TableColumn(table);
				tableColumn96.ColumnName = "ma_dichvu";
				tableColumn96.DataType = DbType.String;
				tableColumn96.MaxLength = 20;
				tableColumn96.AutoIncrement = false;
				tableColumn96.IsNullable = true;
				tableColumn96.IsPrimaryKey = false;
				tableColumn96.IsForeignKey = false;
				tableColumn96.IsReadOnly = false;
				table.Columns.Add(tableColumn96);
				TableSchema.TableColumn tableColumn97 = new TableSchema.TableColumn(table);
				tableColumn97.ColumnName = "ma_bhyt";
				tableColumn97.DataType = DbType.String;
				tableColumn97.MaxLength = 20;
				tableColumn97.AutoIncrement = false;
				tableColumn97.IsNullable = true;
				tableColumn97.IsPrimaryKey = false;
				tableColumn97.IsForeignKey = false;
				tableColumn97.IsReadOnly = false;
				table.Columns.Add(tableColumn97);
				TableSchema.TableColumn tableColumn98 = new TableSchema.TableColumn(table);
				tableColumn98.ColumnName = "ten_dichvu";
				tableColumn98.DataType = DbType.String;
				tableColumn98.MaxLength = 100;
				tableColumn98.AutoIncrement = false;
				tableColumn98.IsNullable = false;
				tableColumn98.IsPrimaryKey = false;
				tableColumn98.IsForeignKey = false;
				tableColumn98.IsReadOnly = false;
				table.Columns.Add(tableColumn98);
				TableSchema.TableColumn tableColumn99 = new TableSchema.TableColumn(table);
				tableColumn99.ColumnName = "ten_bhyt";
				tableColumn99.DataType = DbType.String;
				tableColumn99.MaxLength = 100;
				tableColumn99.AutoIncrement = false;
				tableColumn99.IsNullable = true;
				tableColumn99.IsPrimaryKey = false;
				tableColumn99.IsForeignKey = false;
				tableColumn99.IsReadOnly = false;
				table.Columns.Add(tableColumn99);
				TableSchema.TableColumn tableColumn100 = new TableSchema.TableColumn(table);
				tableColumn100.ColumnName = "ma_loaidichvu";
				tableColumn100.DataType = DbType.String;
				tableColumn100.MaxLength = 50;
				tableColumn100.AutoIncrement = false;
				tableColumn100.IsNullable = true;
				tableColumn100.IsPrimaryKey = false;
				tableColumn100.IsForeignKey = false;
				tableColumn100.IsReadOnly = false;
				table.Columns.Add(tableColumn100);
				TableSchema.TableColumn tableColumn101 = new TableSchema.TableColumn(table);
				tableColumn101.ColumnName = "ten_loaidichvu";
				tableColumn101.DataType = DbType.String;
				tableColumn101.MaxLength = 255;
				tableColumn101.AutoIncrement = false;
				tableColumn101.IsNullable = true;
				tableColumn101.IsPrimaryKey = false;
				tableColumn101.IsForeignKey = false;
				tableColumn101.IsReadOnly = false;
				table.Columns.Add(tableColumn101);
				TableSchema.TableColumn tableColumn102 = new TableSchema.TableColumn(table);
				tableColumn102.ColumnName = "stt_hthi_dichvu";
				tableColumn102.DataType = DbType.Int16;
				tableColumn102.MaxLength = 0;
				tableColumn102.AutoIncrement = false;
				tableColumn102.IsNullable = false;
				tableColumn102.IsPrimaryKey = false;
				tableColumn102.IsForeignKey = false;
				tableColumn102.IsReadOnly = false;
				table.Columns.Add(tableColumn102);
				TableSchema.TableColumn tableColumn103 = new TableSchema.TableColumn(table);
				tableColumn103.ColumnName = "stt_hthi_chitiet";
				tableColumn103.DataType = DbType.Int32;
				tableColumn103.MaxLength = 0;
				tableColumn103.AutoIncrement = false;
				tableColumn103.IsNullable = true;
				tableColumn103.IsPrimaryKey = false;
				tableColumn103.IsForeignKey = false;
				tableColumn103.IsReadOnly = false;
				table.Columns.Add(tableColumn103);
				TableSchema.TableColumn tableColumn104 = new TableSchema.TableColumn(table);
				tableColumn104.ColumnName = "co_chitiet";
				tableColumn104.DataType = DbType.Byte;
				tableColumn104.MaxLength = 0;
				tableColumn104.AutoIncrement = false;
				tableColumn104.IsNullable = true;
				tableColumn104.IsPrimaryKey = false;
				tableColumn104.IsForeignKey = false;
				tableColumn104.IsReadOnly = false;
				table.Columns.Add(tableColumn104);
				TableSchema.TableColumn tableColumn105 = new TableSchema.TableColumn(table);
				tableColumn105.ColumnName = "ten_nhombaocao_chitiet";
				tableColumn105.DataType = DbType.String;
				tableColumn105.MaxLength = 255;
				tableColumn105.AutoIncrement = false;
				tableColumn105.IsNullable = true;
				tableColumn105.IsPrimaryKey = false;
				tableColumn105.IsForeignKey = false;
				tableColumn105.IsReadOnly = false;
				table.Columns.Add(tableColumn105);
				TableSchema.TableColumn tableColumn106 = new TableSchema.TableColumn(table);
				tableColumn106.ColumnName = "ten_donvitinh";
				tableColumn106.DataType = DbType.String;
				tableColumn106.MaxLength = 255;
				tableColumn106.AutoIncrement = false;
				tableColumn106.IsNullable = true;
				tableColumn106.IsPrimaryKey = false;
				tableColumn106.IsForeignKey = false;
				tableColumn106.IsReadOnly = false;
				table.Columns.Add(tableColumn106);
				TableSchema.TableColumn tableColumn107 = new TableSchema.TableColumn(table);
				tableColumn107.ColumnName = "idvungkhaosat";
				tableColumn107.DataType = DbType.Int32;
				tableColumn107.MaxLength = 0;
				tableColumn107.AutoIncrement = false;
				tableColumn107.IsNullable = true;
				tableColumn107.IsPrimaryKey = false;
				tableColumn107.IsForeignKey = false;
				tableColumn107.IsReadOnly = false;
				table.Columns.Add(tableColumn107);
				TableSchema.TableColumn tableColumn108 = new TableSchema.TableColumn(table);
				tableColumn108.ColumnName = "id_vungkhaosat";
				tableColumn108.DataType = DbType.Int32;
				tableColumn108.MaxLength = 0;
				tableColumn108.AutoIncrement = false;
				tableColumn108.IsNullable = true;
				tableColumn108.IsPrimaryKey = false;
				tableColumn108.IsForeignKey = false;
				tableColumn108.IsReadOnly = false;
				table.Columns.Add(tableColumn108);
				TableSchema.TableColumn tableColumn109 = new TableSchema.TableColumn(table);
				tableColumn109.ColumnName = "tenvungkhaosat";
				tableColumn109.DataType = DbType.AnsiString;
				tableColumn109.MaxLength = 1;
				tableColumn109.AutoIncrement = false;
				tableColumn109.IsNullable = false;
				tableColumn109.IsPrimaryKey = false;
				tableColumn109.IsForeignKey = false;
				tableColumn109.IsReadOnly = false;
				table.Columns.Add(tableColumn109);
				TableSchema.TableColumn tableColumn110 = new TableSchema.TableColumn(table);
				tableColumn110.ColumnName = "ten_vungkhaosat_chitiet";
				tableColumn110.DataType = DbType.AnsiString;
				tableColumn110.MaxLength = 1;
				tableColumn110.AutoIncrement = false;
				tableColumn110.IsNullable = false;
				tableColumn110.IsPrimaryKey = false;
				tableColumn110.IsForeignKey = false;
				tableColumn110.IsReadOnly = false;
				table.Columns.Add(tableColumn110);
				TableSchema.TableColumn tableColumn111 = new TableSchema.TableColumn(table);
				tableColumn111.ColumnName = "ten_nhombaocao_dichvu";
				tableColumn111.DataType = DbType.String;
				tableColumn111.MaxLength = 255;
				tableColumn111.AutoIncrement = false;
				tableColumn111.IsNullable = false;
				tableColumn111.IsPrimaryKey = false;
				tableColumn111.IsForeignKey = false;
				tableColumn111.IsReadOnly = false;
				table.Columns.Add(tableColumn111);
				TableSchema.TableColumn tableColumn112 = new TableSchema.TableColumn(table);
				tableColumn112.ColumnName = "ten_nhominphieucls";
				tableColumn112.DataType = DbType.String;
				tableColumn112.MaxLength = 255;
				tableColumn112.AutoIncrement = false;
				tableColumn112.IsNullable = false;
				tableColumn112.IsPrimaryKey = false;
				tableColumn112.IsForeignKey = false;
				tableColumn112.IsReadOnly = false;
				table.Columns.Add(tableColumn112);
				TableSchema.TableColumn tableColumn113 = new TableSchema.TableColumn(table);
				tableColumn113.ColumnName = "nhom_in_cls";
				tableColumn113.DataType = DbType.String;
				tableColumn113.MaxLength = 20;
				tableColumn113.AutoIncrement = false;
				tableColumn113.IsNullable = false;
				tableColumn113.IsPrimaryKey = false;
				tableColumn113.IsForeignKey = false;
				tableColumn113.IsReadOnly = false;
				table.Columns.Add(tableColumn113);
				TableSchema.TableColumn tableColumn114 = new TableSchema.TableColumn(table);
				tableColumn114.ColumnName = "nhom_baocao_dichvu";
				tableColumn114.DataType = DbType.String;
				tableColumn114.MaxLength = 20;
				tableColumn114.AutoIncrement = false;
				tableColumn114.IsNullable = true;
				tableColumn114.IsPrimaryKey = false;
				tableColumn114.IsForeignKey = false;
				tableColumn114.IsReadOnly = false;
				table.Columns.Add(tableColumn114);
				TableSchema.TableColumn tableColumn115 = new TableSchema.TableColumn(table);
				tableColumn115.ColumnName = "stt_hthi_nhominphieucls";
				tableColumn115.DataType = DbType.Int32;
				tableColumn115.MaxLength = 0;
				tableColumn115.AutoIncrement = false;
				tableColumn115.IsNullable = false;
				tableColumn115.IsPrimaryKey = false;
				tableColumn115.IsForeignKey = false;
				tableColumn115.IsReadOnly = false;
				table.Columns.Add(tableColumn115);
				TableSchema.TableColumn tableColumn116 = new TableSchema.TableColumn(table);
				tableColumn116.ColumnName = "binhthuong_nam";
				tableColumn116.DataType = DbType.AnsiString;
				tableColumn116.MaxLength = 50;
				tableColumn116.AutoIncrement = false;
				tableColumn116.IsNullable = true;
				tableColumn116.IsPrimaryKey = false;
				tableColumn116.IsForeignKey = false;
				tableColumn116.IsReadOnly = false;
				table.Columns.Add(tableColumn116);
				TableSchema.TableColumn tableColumn117 = new TableSchema.TableColumn(table);
				tableColumn117.ColumnName = "binhthuong_nu";
				tableColumn117.DataType = DbType.AnsiString;
				tableColumn117.MaxLength = 50;
				tableColumn117.AutoIncrement = false;
				tableColumn117.IsNullable = true;
				tableColumn117.IsPrimaryKey = false;
				tableColumn117.IsForeignKey = false;
				tableColumn117.IsReadOnly = false;
				table.Columns.Add(tableColumn117);
				TableSchema.TableColumn tableColumn118 = new TableSchema.TableColumn(table);
				tableColumn118.ColumnName = "id_bacsi_thuchien";
				tableColumn118.DataType = DbType.Int16;
				tableColumn118.MaxLength = 0;
				tableColumn118.AutoIncrement = false;
				tableColumn118.IsNullable = true;
				tableColumn118.IsPrimaryKey = false;
				tableColumn118.IsForeignKey = false;
				tableColumn118.IsReadOnly = false;
				table.Columns.Add(tableColumn118);
				TableSchema.TableColumn tableColumn119 = new TableSchema.TableColumn(table);
				tableColumn119.ColumnName = "nguoi_thuchien";
				tableColumn119.DataType = DbType.String;
				tableColumn119.MaxLength = 30;
				tableColumn119.AutoIncrement = false;
				tableColumn119.IsNullable = true;
				tableColumn119.IsPrimaryKey = false;
				tableColumn119.IsForeignKey = false;
				tableColumn119.IsReadOnly = false;
				table.Columns.Add(tableColumn119);
				TableSchema.TableColumn tableColumn120 = new TableSchema.TableColumn(table);
				tableColumn120.ColumnName = "ngay_thuchien";
				tableColumn120.DataType = DbType.DateTime;
				tableColumn120.MaxLength = 0;
				tableColumn120.AutoIncrement = false;
				tableColumn120.IsNullable = true;
				tableColumn120.IsPrimaryKey = false;
				tableColumn120.IsForeignKey = false;
				tableColumn120.IsReadOnly = false;
				table.Columns.Add(tableColumn120);
				TableSchema.TableColumn tableColumn121 = new TableSchema.TableColumn(table);
				tableColumn121.ColumnName = "imgPath1";
				tableColumn121.DataType = DbType.String;
				tableColumn121.MaxLength = 255;
				tableColumn121.AutoIncrement = false;
				tableColumn121.IsNullable = true;
				tableColumn121.IsPrimaryKey = false;
				tableColumn121.IsForeignKey = false;
				tableColumn121.IsReadOnly = false;
				table.Columns.Add(tableColumn121);
				TableSchema.TableColumn tableColumn122 = new TableSchema.TableColumn(table);
				tableColumn122.ColumnName = "imgPath2";
				tableColumn122.DataType = DbType.String;
				tableColumn122.MaxLength = 255;
				tableColumn122.AutoIncrement = false;
				tableColumn122.IsNullable = true;
				tableColumn122.IsPrimaryKey = false;
				tableColumn122.IsForeignKey = false;
				tableColumn122.IsReadOnly = false;
				table.Columns.Add(tableColumn122);
				TableSchema.TableColumn tableColumn123 = new TableSchema.TableColumn(table);
				tableColumn123.ColumnName = "imgPath3";
				tableColumn123.DataType = DbType.String;
				tableColumn123.MaxLength = 255;
				tableColumn123.AutoIncrement = false;
				tableColumn123.IsNullable = true;
				tableColumn123.IsPrimaryKey = false;
				tableColumn123.IsForeignKey = false;
				tableColumn123.IsReadOnly = false;
				table.Columns.Add(tableColumn123);
				TableSchema.TableColumn tableColumn124 = new TableSchema.TableColumn(table);
				tableColumn124.ColumnName = "imgPath4";
				tableColumn124.DataType = DbType.String;
				tableColumn124.MaxLength = 255;
				tableColumn124.AutoIncrement = false;
				tableColumn124.IsNullable = true;
				tableColumn124.IsPrimaryKey = false;
				tableColumn124.IsForeignKey = false;
				tableColumn124.IsReadOnly = false;
				table.Columns.Add(tableColumn124);
				TableSchema.TableColumn tableColumn125 = new TableSchema.TableColumn(table);
				tableColumn125.ColumnName = "id_goi";
				tableColumn125.DataType = DbType.Int32;
				tableColumn125.MaxLength = 0;
				tableColumn125.AutoIncrement = false;
				tableColumn125.IsNullable = true;
				tableColumn125.IsPrimaryKey = false;
				tableColumn125.IsForeignKey = false;
				tableColumn125.IsReadOnly = false;
				table.Columns.Add(tableColumn125);
				TableSchema.TableColumn tableColumn126 = new TableSchema.TableColumn(table);
				tableColumn126.ColumnName = "trong_goi";
				tableColumn126.DataType = DbType.Byte;
				tableColumn126.MaxLength = 0;
				tableColumn126.AutoIncrement = false;
				tableColumn126.IsNullable = false;
				tableColumn126.IsPrimaryKey = false;
				tableColumn126.IsForeignKey = false;
				tableColumn126.IsReadOnly = false;
				table.Columns.Add(tableColumn126);
				TableSchema.TableColumn tableColumn127 = new TableSchema.TableColumn(table);
				tableColumn127.ColumnName = "ket_qua";
				tableColumn127.DataType = DbType.String;
				tableColumn127.MaxLength = 1000;
				tableColumn127.AutoIncrement = false;
				tableColumn127.IsNullable = false;
				tableColumn127.IsPrimaryKey = false;
				tableColumn127.IsForeignKey = false;
				tableColumn127.IsReadOnly = false;
				table.Columns.Add(tableColumn127);
				RecordBase<VKcbChidinhcl>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("v_kcb_chidinhcls", table);
			}
		}

		// Token: 0x060055A7 RID: 21927 RVA: 0x00158648 File Offset: 0x00156848
		public static Query CreateQuery()
		{
			return new Query(VKcbChidinhcl.Schema);
		}

		// Token: 0x060055A8 RID: 21928 RVA: 0x00158664 File Offset: 0x00156864
		public VKcbChidinhcl()
		{
			VKcbChidinhcl.SetSQLProps();
			this.SetDefaults();
			base.MarkNew();
		}

		// Token: 0x060055A9 RID: 21929 RVA: 0x00158684 File Offset: 0x00156884
		public VKcbChidinhcl(bool useDatabaseDefaults)
		{
			VKcbChidinhcl.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060055AA RID: 21930 RVA: 0x001586B8 File Offset: 0x001568B8
		public VKcbChidinhcl(object keyID)
		{
			VKcbChidinhcl.SetSQLProps();
			base.LoadByKey(keyID);
		}

		// Token: 0x060055AB RID: 21931 RVA: 0x001586D1 File Offset: 0x001568D1
		public VKcbChidinhcl(string columnName, object columnValue)
		{
			VKcbChidinhcl.SetSQLProps();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x17001D4B RID: 7499
		// (get) Token: 0x060055AC RID: 21932 RVA: 0x001586EC File Offset: 0x001568EC
		// (set) Token: 0x060055AD RID: 21933 RVA: 0x00158709 File Offset: 0x00156909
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

		// Token: 0x17001D4C RID: 7500
		// (get) Token: 0x060055AE RID: 21934 RVA: 0x00158720 File Offset: 0x00156920
		// (set) Token: 0x060055AF RID: 21935 RVA: 0x0015873D File Offset: 0x0015693D
		[XmlAttribute("IdKham")]
		[Bindable(true)]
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

		// Token: 0x17001D4D RID: 7501
		// (get) Token: 0x060055B0 RID: 21936 RVA: 0x00158754 File Offset: 0x00156954
		// (set) Token: 0x060055B1 RID: 21937 RVA: 0x00158771 File Offset: 0x00156971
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

		// Token: 0x17001D4E RID: 7502
		// (get) Token: 0x060055B2 RID: 21938 RVA: 0x00158788 File Offset: 0x00156988
		// (set) Token: 0x060055B3 RID: 21939 RVA: 0x001587A5 File Offset: 0x001569A5
		[Bindable(true)]
		[XmlAttribute("IdDieutri")]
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

		// Token: 0x17001D4F RID: 7503
		// (get) Token: 0x060055B4 RID: 21940 RVA: 0x001587BC File Offset: 0x001569BC
		// (set) Token: 0x060055B5 RID: 21941 RVA: 0x001587D9 File Offset: 0x001569D9
		[XmlAttribute("IdKhoadieutri")]
		[Bindable(true)]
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

		// Token: 0x17001D50 RID: 7504
		// (get) Token: 0x060055B6 RID: 21942 RVA: 0x001587F0 File Offset: 0x001569F0
		// (set) Token: 0x060055B7 RID: 21943 RVA: 0x0015880D File Offset: 0x00156A0D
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

		// Token: 0x17001D51 RID: 7505
		// (get) Token: 0x060055B8 RID: 21944 RVA: 0x00158820 File Offset: 0x00156A20
		// (set) Token: 0x060055B9 RID: 21945 RVA: 0x0015883D File Offset: 0x00156A3D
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

		// Token: 0x17001D52 RID: 7506
		// (get) Token: 0x060055BA RID: 21946 RVA: 0x00158854 File Offset: 0x00156A54
		// (set) Token: 0x060055BB RID: 21947 RVA: 0x00158871 File Offset: 0x00156A71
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

		// Token: 0x17001D53 RID: 7507
		// (get) Token: 0x060055BC RID: 21948 RVA: 0x00158888 File Offset: 0x00156A88
		// (set) Token: 0x060055BD RID: 21949 RVA: 0x001588A5 File Offset: 0x00156AA5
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

		// Token: 0x17001D54 RID: 7508
		// (get) Token: 0x060055BE RID: 21950 RVA: 0x001588BC File Offset: 0x00156ABC
		// (set) Token: 0x060055BF RID: 21951 RVA: 0x001588D9 File Offset: 0x00156AD9
		[XmlAttribute("IdPhongChidinh")]
		[Bindable(true)]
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

		// Token: 0x17001D55 RID: 7509
		// (get) Token: 0x060055C0 RID: 21952 RVA: 0x001588F0 File Offset: 0x00156AF0
		// (set) Token: 0x060055C1 RID: 21953 RVA: 0x0015890D File Offset: 0x00156B0D
		[XmlAttribute("NgayThanhtoan")]
		[Bindable(true)]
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

		// Token: 0x17001D56 RID: 7510
		// (get) Token: 0x060055C2 RID: 21954 RVA: 0x00158924 File Offset: 0x00156B24
		// (set) Token: 0x060055C3 RID: 21955 RVA: 0x00158941 File Offset: 0x00156B41
		[Bindable(true)]
		[XmlAttribute("TrangthaiThanhtoan")]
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

		// Token: 0x17001D57 RID: 7511
		// (get) Token: 0x060055C4 RID: 21956 RVA: 0x00158958 File Offset: 0x00156B58
		// (set) Token: 0x060055C5 RID: 21957 RVA: 0x00158975 File Offset: 0x00156B75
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

		// Token: 0x17001D58 RID: 7512
		// (get) Token: 0x060055C6 RID: 21958 RVA: 0x0015898C File Offset: 0x00156B8C
		// (set) Token: 0x060055C7 RID: 21959 RVA: 0x001589A9 File Offset: 0x00156BA9
		[Bindable(true)]
		[XmlAttribute("NguoiTao")]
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

		// Token: 0x17001D59 RID: 7513
		// (get) Token: 0x060055C8 RID: 21960 RVA: 0x001589BC File Offset: 0x00156BBC
		// (set) Token: 0x060055C9 RID: 21961 RVA: 0x001589D9 File Offset: 0x00156BD9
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

		// Token: 0x17001D5A RID: 7514
		// (get) Token: 0x060055CA RID: 21962 RVA: 0x001589F0 File Offset: 0x00156BF0
		// (set) Token: 0x060055CB RID: 21963 RVA: 0x00158A0D File Offset: 0x00156C0D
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

		// Token: 0x17001D5B RID: 7515
		// (get) Token: 0x060055CC RID: 21964 RVA: 0x00158A20 File Offset: 0x00156C20
		// (set) Token: 0x060055CD RID: 21965 RVA: 0x00158A3D File Offset: 0x00156C3D
		[Bindable(true)]
		[XmlAttribute("NgaySua")]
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

		// Token: 0x17001D5C RID: 7516
		// (get) Token: 0x060055CE RID: 21966 RVA: 0x00158A54 File Offset: 0x00156C54
		// (set) Token: 0x060055CF RID: 21967 RVA: 0x00158A71 File Offset: 0x00156C71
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

		// Token: 0x17001D5D RID: 7517
		// (get) Token: 0x060055D0 RID: 21968 RVA: 0x00158A88 File Offset: 0x00156C88
		// (set) Token: 0x060055D1 RID: 21969 RVA: 0x00158AA5 File Offset: 0x00156CA5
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

		// Token: 0x17001D5E RID: 7518
		// (get) Token: 0x060055D2 RID: 21970 RVA: 0x00158AB8 File Offset: 0x00156CB8
		// (set) Token: 0x060055D3 RID: 21971 RVA: 0x00158AD5 File Offset: 0x00156CD5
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

		// Token: 0x17001D5F RID: 7519
		// (get) Token: 0x060055D4 RID: 21972 RVA: 0x00158AEC File Offset: 0x00156CEC
		// (set) Token: 0x060055D5 RID: 21973 RVA: 0x00158B09 File Offset: 0x00156D09
		[Bindable(true)]
		[XmlAttribute("IdKhoaChidinh")]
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

		// Token: 0x17001D60 RID: 7520
		// (get) Token: 0x060055D6 RID: 21974 RVA: 0x00158B20 File Offset: 0x00156D20
		// (set) Token: 0x060055D7 RID: 21975 RVA: 0x00158B3D File Offset: 0x00156D3D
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

		// Token: 0x17001D61 RID: 7521
		// (get) Token: 0x060055D8 RID: 21976 RVA: 0x00158B50 File Offset: 0x00156D50
		// (set) Token: 0x060055D9 RID: 21977 RVA: 0x00158B6D File Offset: 0x00156D6D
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

		// Token: 0x17001D62 RID: 7522
		// (get) Token: 0x060055DA RID: 21978 RVA: 0x00158B80 File Offset: 0x00156D80
		// (set) Token: 0x060055DB RID: 21979 RVA: 0x00158B9D File Offset: 0x00156D9D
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

		// Token: 0x17001D63 RID: 7523
		// (get) Token: 0x060055DC RID: 21980 RVA: 0x00158BB0 File Offset: 0x00156DB0
		// (set) Token: 0x060055DD RID: 21981 RVA: 0x00158BCD File Offset: 0x00156DCD
		[XmlAttribute("IdDoituongKcb")]
		[Bindable(true)]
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

		// Token: 0x17001D64 RID: 7524
		// (get) Token: 0x060055DE RID: 21982 RVA: 0x00158BE4 File Offset: 0x00156DE4
		// (set) Token: 0x060055DF RID: 21983 RVA: 0x00158C01 File Offset: 0x00156E01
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

		// Token: 0x17001D65 RID: 7525
		// (get) Token: 0x060055E0 RID: 21984 RVA: 0x00158C18 File Offset: 0x00156E18
		// (set) Token: 0x060055E1 RID: 21985 RVA: 0x00158C35 File Offset: 0x00156E35
		[Bindable(true)]
		[XmlAttribute("MaDoituongKcb")]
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

		// Token: 0x17001D66 RID: 7526
		// (get) Token: 0x060055E2 RID: 21986 RVA: 0x00158C48 File Offset: 0x00156E48
		// (set) Token: 0x060055E3 RID: 21987 RVA: 0x00158C65 File Offset: 0x00156E65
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

		// Token: 0x17001D67 RID: 7527
		// (get) Token: 0x060055E4 RID: 21988 RVA: 0x00158C7C File Offset: 0x00156E7C
		// (set) Token: 0x060055E5 RID: 21989 RVA: 0x00158C99 File Offset: 0x00156E99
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

		// Token: 0x17001D68 RID: 7528
		// (get) Token: 0x060055E6 RID: 21990 RVA: 0x00158CB0 File Offset: 0x00156EB0
		// (set) Token: 0x060055E7 RID: 21991 RVA: 0x00158CCD File Offset: 0x00156ECD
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

		// Token: 0x17001D69 RID: 7529
		// (get) Token: 0x060055E8 RID: 21992 RVA: 0x00158CE0 File Offset: 0x00156EE0
		// (set) Token: 0x060055E9 RID: 21993 RVA: 0x00158CFD File Offset: 0x00156EFD
		[XmlAttribute("IpMaytao")]
		[Bindable(true)]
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

		// Token: 0x17001D6A RID: 7530
		// (get) Token: 0x060055EA RID: 21994 RVA: 0x00158D10 File Offset: 0x00156F10
		// (set) Token: 0x060055EB RID: 21995 RVA: 0x00158D2D File Offset: 0x00156F2D
		[XmlAttribute("IpMaysua")]
		[Bindable(true)]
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

		// Token: 0x17001D6B RID: 7531
		// (get) Token: 0x060055EC RID: 21996 RVA: 0x00158D40 File Offset: 0x00156F40
		// (set) Token: 0x060055ED RID: 21997 RVA: 0x00158D5D File Offset: 0x00156F5D
		[Bindable(true)]
		[XmlAttribute("TenMaytao")]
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

		// Token: 0x17001D6C RID: 7532
		// (get) Token: 0x060055EE RID: 21998 RVA: 0x00158D70 File Offset: 0x00156F70
		// (set) Token: 0x060055EF RID: 21999 RVA: 0x00158D8D File Offset: 0x00156F8D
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

		// Token: 0x17001D6D RID: 7533
		// (get) Token: 0x060055F0 RID: 22000 RVA: 0x00158DA0 File Offset: 0x00156FA0
		// (set) Token: 0x060055F1 RID: 22001 RVA: 0x00158DBD File Offset: 0x00156FBD
		[Bindable(true)]
		[XmlAttribute("NguoigiaoMau")]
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

		// Token: 0x17001D6E RID: 7534
		// (get) Token: 0x060055F2 RID: 22002 RVA: 0x00158DD0 File Offset: 0x00156FD0
		// (set) Token: 0x060055F3 RID: 22003 RVA: 0x00158DED File Offset: 0x00156FED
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

		// Token: 0x17001D6F RID: 7535
		// (get) Token: 0x060055F4 RID: 22004 RVA: 0x00158E00 File Offset: 0x00157000
		// (set) Token: 0x060055F5 RID: 22005 RVA: 0x00158E1D File Offset: 0x0015701D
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

		// Token: 0x17001D70 RID: 7536
		// (get) Token: 0x060055F6 RID: 22006 RVA: 0x00158E30 File Offset: 0x00157030
		// (set) Token: 0x060055F7 RID: 22007 RVA: 0x00158E4D File Offset: 0x0015704D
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

		// Token: 0x17001D71 RID: 7537
		// (get) Token: 0x060055F8 RID: 22008 RVA: 0x00158E64 File Offset: 0x00157064
		// (set) Token: 0x060055F9 RID: 22009 RVA: 0x00158E81 File Offset: 0x00157081
		[XmlAttribute("LuongmauHoaly")]
		[Bindable(true)]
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

		// Token: 0x17001D72 RID: 7538
		// (get) Token: 0x060055FA RID: 22010 RVA: 0x00158E98 File Offset: 0x00157098
		// (set) Token: 0x060055FB RID: 22011 RVA: 0x00158EB5 File Offset: 0x001570B5
		[Bindable(true)]
		[XmlAttribute("LuongmauVisinh")]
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

		// Token: 0x17001D73 RID: 7539
		// (get) Token: 0x060055FC RID: 22012 RVA: 0x00158ECC File Offset: 0x001570CC
		// (set) Token: 0x060055FD RID: 22013 RVA: 0x00158EE9 File Offset: 0x001570E9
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

		// Token: 0x17001D74 RID: 7540
		// (get) Token: 0x060055FE RID: 22014 RVA: 0x00158F00 File Offset: 0x00157100
		// (set) Token: 0x060055FF RID: 22015 RVA: 0x00158F1D File Offset: 0x0015711D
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

		// Token: 0x17001D75 RID: 7541
		// (get) Token: 0x06005600 RID: 22016 RVA: 0x00158F34 File Offset: 0x00157134
		// (set) Token: 0x06005601 RID: 22017 RVA: 0x00158F51 File Offset: 0x00157151
		[Bindable(true)]
		[XmlAttribute("DieukienLuumau")]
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

		// Token: 0x17001D76 RID: 7542
		// (get) Token: 0x06005602 RID: 22018 RVA: 0x00158F64 File Offset: 0x00157164
		// (set) Token: 0x06005603 RID: 22019 RVA: 0x00158F81 File Offset: 0x00157181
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

		// Token: 0x17001D77 RID: 7543
		// (get) Token: 0x06005604 RID: 22020 RVA: 0x00158F98 File Offset: 0x00157198
		// (set) Token: 0x06005605 RID: 22021 RVA: 0x00158FB5 File Offset: 0x001571B5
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

		// Token: 0x17001D78 RID: 7544
		// (get) Token: 0x06005606 RID: 22022 RVA: 0x00158FCC File Offset: 0x001571CC
		// (set) Token: 0x06005607 RID: 22023 RVA: 0x00158FE9 File Offset: 0x001571E9
		[XmlAttribute("NguoiThanhly")]
		[Bindable(true)]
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

		// Token: 0x17001D79 RID: 7545
		// (get) Token: 0x06005608 RID: 22024 RVA: 0x00158FFC File Offset: 0x001571FC
		// (set) Token: 0x06005609 RID: 22025 RVA: 0x00159019 File Offset: 0x00157219
		[Bindable(true)]
		[XmlAttribute("LastActionName")]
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

		// Token: 0x17001D7A RID: 7546
		// (get) Token: 0x0600560A RID: 22026 RVA: 0x0015902C File Offset: 0x0015722C
		// (set) Token: 0x0600560B RID: 22027 RVA: 0x00159049 File Offset: 0x00157249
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

		// Token: 0x17001D7B RID: 7547
		// (get) Token: 0x0600560C RID: 22028 RVA: 0x00159060 File Offset: 0x00157260
		// (set) Token: 0x0600560D RID: 22029 RVA: 0x0015907D File Offset: 0x0015727D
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

		// Token: 0x17001D7C RID: 7548
		// (get) Token: 0x0600560E RID: 22030 RVA: 0x00159094 File Offset: 0x00157294
		// (set) Token: 0x0600560F RID: 22031 RVA: 0x001590B1 File Offset: 0x001572B1
		[Bindable(true)]
		[XmlAttribute("Tt")]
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

		// Token: 0x17001D7D RID: 7549
		// (get) Token: 0x06005610 RID: 22032 RVA: 0x001590C8 File Offset: 0x001572C8
		// (set) Token: 0x06005611 RID: 22033 RVA: 0x001590E5 File Offset: 0x001572E5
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

		// Token: 0x17001D7E RID: 7550
		// (get) Token: 0x06005612 RID: 22034 RVA: 0x001590FC File Offset: 0x001572FC
		// (set) Token: 0x06005613 RID: 22035 RVA: 0x00159119 File Offset: 0x00157319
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

		// Token: 0x17001D7F RID: 7551
		// (get) Token: 0x06005614 RID: 22036 RVA: 0x00159130 File Offset: 0x00157330
		// (set) Token: 0x06005615 RID: 22037 RVA: 0x0015914D File Offset: 0x0015734D
		[XmlAttribute("TtBhyt")]
		[Bindable(true)]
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

		// Token: 0x17001D80 RID: 7552
		// (get) Token: 0x06005616 RID: 22038 RVA: 0x00159164 File Offset: 0x00157364
		// (set) Token: 0x06005617 RID: 22039 RVA: 0x00159181 File Offset: 0x00157381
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

		// Token: 0x17001D81 RID: 7553
		// (get) Token: 0x06005618 RID: 22040 RVA: 0x00159198 File Offset: 0x00157398
		// (set) Token: 0x06005619 RID: 22041 RVA: 0x001591B5 File Offset: 0x001573B5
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

		// Token: 0x17001D82 RID: 7554
		// (get) Token: 0x0600561A RID: 22042 RVA: 0x001591CC File Offset: 0x001573CC
		// (set) Token: 0x0600561B RID: 22043 RVA: 0x001591E9 File Offset: 0x001573E9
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

		// Token: 0x17001D83 RID: 7555
		// (get) Token: 0x0600561C RID: 22044 RVA: 0x001591FC File Offset: 0x001573FC
		// (set) Token: 0x0600561D RID: 22045 RVA: 0x00159219 File Offset: 0x00157419
		[Bindable(true)]
		[XmlAttribute("TenKhoachidinh")]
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

		// Token: 0x17001D84 RID: 7556
		// (get) Token: 0x0600561E RID: 22046 RVA: 0x0015922C File Offset: 0x0015742C
		// (set) Token: 0x0600561F RID: 22047 RVA: 0x00159249 File Offset: 0x00157449
		[XmlAttribute("TenBacsiChidinh")]
		[Bindable(true)]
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

		// Token: 0x17001D85 RID: 7557
		// (get) Token: 0x06005620 RID: 22048 RVA: 0x0015925C File Offset: 0x0015745C
		// (set) Token: 0x06005621 RID: 22049 RVA: 0x00159279 File Offset: 0x00157479
		[XmlAttribute("TenDoituongKcb")]
		[Bindable(true)]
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

		// Token: 0x17001D86 RID: 7558
		// (get) Token: 0x06005622 RID: 22050 RVA: 0x0015928C File Offset: 0x0015748C
		// (set) Token: 0x06005623 RID: 22051 RVA: 0x001592A9 File Offset: 0x001574A9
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

		// Token: 0x17001D87 RID: 7559
		// (get) Token: 0x06005624 RID: 22052 RVA: 0x001592C0 File Offset: 0x001574C0
		// (set) Token: 0x06005625 RID: 22053 RVA: 0x001592DD File Offset: 0x001574DD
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

		// Token: 0x17001D88 RID: 7560
		// (get) Token: 0x06005626 RID: 22054 RVA: 0x001592F4 File Offset: 0x001574F4
		// (set) Token: 0x06005627 RID: 22055 RVA: 0x00159311 File Offset: 0x00157511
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

		// Token: 0x17001D89 RID: 7561
		// (get) Token: 0x06005628 RID: 22056 RVA: 0x00159328 File Offset: 0x00157528
		// (set) Token: 0x06005629 RID: 22057 RVA: 0x00159345 File Offset: 0x00157545
		[Bindable(true)]
		[XmlAttribute("PtramBhyt")]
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

		// Token: 0x17001D8A RID: 7562
		// (get) Token: 0x0600562A RID: 22058 RVA: 0x0015935C File Offset: 0x0015755C
		// (set) Token: 0x0600562B RID: 22059 RVA: 0x00159379 File Offset: 0x00157579
		[Bindable(true)]
		[XmlAttribute("PtramBhytGoc")]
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

		// Token: 0x17001D8B RID: 7563
		// (get) Token: 0x0600562C RID: 22060 RVA: 0x00159390 File Offset: 0x00157590
		// (set) Token: 0x0600562D RID: 22061 RVA: 0x001593AD File Offset: 0x001575AD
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

		// Token: 0x17001D8C RID: 7564
		// (get) Token: 0x0600562E RID: 22062 RVA: 0x001593C4 File Offset: 0x001575C4
		// (set) Token: 0x0600562F RID: 22063 RVA: 0x001593E1 File Offset: 0x001575E1
		[XmlAttribute("DonGia")]
		[Bindable(true)]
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

		// Token: 0x17001D8D RID: 7565
		// (get) Token: 0x06005630 RID: 22064 RVA: 0x001593F8 File Offset: 0x001575F8
		// (set) Token: 0x06005631 RID: 22065 RVA: 0x00159415 File Offset: 0x00157615
		[Bindable(true)]
		[XmlAttribute("TyleTt")]
		public decimal? TyleTt
		{
			get
			{
				return this.GetColumnValue<decimal?>("tyle_tt");
			}
			set
			{
				base.SetColumnValue("tyle_tt", value);
			}
		}

		// Token: 0x17001D8E RID: 7566
		// (get) Token: 0x06005632 RID: 22066 RVA: 0x0015942C File Offset: 0x0015762C
		// (set) Token: 0x06005633 RID: 22067 RVA: 0x00159449 File Offset: 0x00157649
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

		// Token: 0x17001D8F RID: 7567
		// (get) Token: 0x06005634 RID: 22068 RVA: 0x00159460 File Offset: 0x00157660
		// (set) Token: 0x06005635 RID: 22069 RVA: 0x0015947D File Offset: 0x0015767D
		[XmlAttribute("BhytChitra")]
		[Bindable(true)]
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

		// Token: 0x17001D90 RID: 7568
		// (get) Token: 0x06005636 RID: 22070 RVA: 0x00159494 File Offset: 0x00157694
		// (set) Token: 0x06005637 RID: 22071 RVA: 0x001594B1 File Offset: 0x001576B1
		[Bindable(true)]
		[XmlAttribute("BnhanChitra")]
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

		// Token: 0x17001D91 RID: 7569
		// (get) Token: 0x06005638 RID: 22072 RVA: 0x001594C8 File Offset: 0x001576C8
		// (set) Token: 0x06005639 RID: 22073 RVA: 0x001594E5 File Offset: 0x001576E5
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

		// Token: 0x17001D92 RID: 7570
		// (get) Token: 0x0600563A RID: 22074 RVA: 0x001594FC File Offset: 0x001576FC
		// (set) Token: 0x0600563B RID: 22075 RVA: 0x00159519 File Offset: 0x00157719
		[Bindable(true)]
		[XmlAttribute("TinhtrangThanhtoanChitiet")]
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

		// Token: 0x17001D93 RID: 7571
		// (get) Token: 0x0600563C RID: 22076 RVA: 0x00159530 File Offset: 0x00157730
		// (set) Token: 0x0600563D RID: 22077 RVA: 0x0015954D File Offset: 0x0015774D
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

		// Token: 0x17001D94 RID: 7572
		// (get) Token: 0x0600563E RID: 22078 RVA: 0x00159564 File Offset: 0x00157764
		// (set) Token: 0x0600563F RID: 22079 RVA: 0x00159581 File Offset: 0x00157781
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

		// Token: 0x17001D95 RID: 7573
		// (get) Token: 0x06005640 RID: 22080 RVA: 0x00159598 File Offset: 0x00157798
		// (set) Token: 0x06005641 RID: 22081 RVA: 0x001595B5 File Offset: 0x001577B5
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

		// Token: 0x17001D96 RID: 7574
		// (get) Token: 0x06005642 RID: 22082 RVA: 0x001595CC File Offset: 0x001577CC
		// (set) Token: 0x06005643 RID: 22083 RVA: 0x001595E9 File Offset: 0x001577E9
		[Bindable(true)]
		[XmlAttribute("SoLuong")]
		public decimal? SoLuong
		{
			get
			{
				return this.GetColumnValue<decimal?>("so_luong");
			}
			set
			{
				base.SetColumnValue("so_luong", value);
			}
		}

		// Token: 0x17001D97 RID: 7575
		// (get) Token: 0x06005644 RID: 22084 RVA: 0x00159600 File Offset: 0x00157800
		// (set) Token: 0x06005645 RID: 22085 RVA: 0x0015961D File Offset: 0x0015781D
		[Bindable(true)]
		[XmlAttribute("TrangthaiChitiet")]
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

		// Token: 0x17001D98 RID: 7576
		// (get) Token: 0x06005646 RID: 22086 RVA: 0x00159634 File Offset: 0x00157834
		// (set) Token: 0x06005647 RID: 22087 RVA: 0x00159651 File Offset: 0x00157851
		[Bindable(true)]
		[XmlAttribute("TrangthaiChuyencls")]
		public byte? TrangthaiChuyencls
		{
			get
			{
				return this.GetColumnValue<byte?>("trangthai_chuyencls");
			}
			set
			{
				base.SetColumnValue("trangthai_chuyencls", value);
			}
		}

		// Token: 0x17001D99 RID: 7577
		// (get) Token: 0x06005648 RID: 22088 RVA: 0x00159668 File Offset: 0x00157868
		// (set) Token: 0x06005649 RID: 22089 RVA: 0x00159685 File Offset: 0x00157885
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

		// Token: 0x17001D9A RID: 7578
		// (get) Token: 0x0600564A RID: 22090 RVA: 0x0015969C File Offset: 0x0015789C
		// (set) Token: 0x0600564B RID: 22091 RVA: 0x001596B9 File Offset: 0x001578B9
		[Bindable(true)]
		[XmlAttribute("HienthiBaocao")]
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

		// Token: 0x17001D9B RID: 7579
		// (get) Token: 0x0600564C RID: 22092 RVA: 0x001596D0 File Offset: 0x001578D0
		// (set) Token: 0x0600564D RID: 22093 RVA: 0x001596ED File Offset: 0x001578ED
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

		// Token: 0x17001D9C RID: 7580
		// (get) Token: 0x0600564E RID: 22094 RVA: 0x00159704 File Offset: 0x00157904
		// (set) Token: 0x0600564F RID: 22095 RVA: 0x00159721 File Offset: 0x00157921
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

		// Token: 0x17001D9D RID: 7581
		// (get) Token: 0x06005650 RID: 22096 RVA: 0x00159738 File Offset: 0x00157938
		// (set) Token: 0x06005651 RID: 22097 RVA: 0x00159755 File Offset: 0x00157955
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

		// Token: 0x17001D9E RID: 7582
		// (get) Token: 0x06005652 RID: 22098 RVA: 0x0015976C File Offset: 0x0015796C
		// (set) Token: 0x06005653 RID: 22099 RVA: 0x00159789 File Offset: 0x00157989
		[Bindable(true)]
		[XmlAttribute("FTPImage")]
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

		// Token: 0x17001D9F RID: 7583
		// (get) Token: 0x06005654 RID: 22100 RVA: 0x001597A0 File Offset: 0x001579A0
		// (set) Token: 0x06005655 RID: 22101 RVA: 0x001597BD File Offset: 0x001579BD
		[XmlAttribute("NhomCls")]
		[Bindable(true)]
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

		// Token: 0x17001DA0 RID: 7584
		// (get) Token: 0x06005656 RID: 22102 RVA: 0x001597D0 File Offset: 0x001579D0
		// (set) Token: 0x06005657 RID: 22103 RVA: 0x001597ED File Offset: 0x001579ED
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

		// Token: 0x17001DA1 RID: 7585
		// (get) Token: 0x06005658 RID: 22104 RVA: 0x00159800 File Offset: 0x00157A00
		// (set) Token: 0x06005659 RID: 22105 RVA: 0x0015981D File Offset: 0x00157A1D
		[XmlAttribute("TenKhoaThuchienChitiet")]
		[Bindable(true)]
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

		// Token: 0x17001DA2 RID: 7586
		// (get) Token: 0x0600565A RID: 22106 RVA: 0x00159830 File Offset: 0x00157A30
		// (set) Token: 0x0600565B RID: 22107 RVA: 0x0015984D File Offset: 0x00157A4D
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

		// Token: 0x17001DA3 RID: 7587
		// (get) Token: 0x0600565C RID: 22108 RVA: 0x00159860 File Offset: 0x00157A60
		// (set) Token: 0x0600565D RID: 22109 RVA: 0x0015987D File Offset: 0x00157A7D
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

		// Token: 0x17001DA4 RID: 7588
		// (get) Token: 0x0600565E RID: 22110 RVA: 0x00159890 File Offset: 0x00157A90
		// (set) Token: 0x0600565F RID: 22111 RVA: 0x001598AD File Offset: 0x00157AAD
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

		// Token: 0x17001DA5 RID: 7589
		// (get) Token: 0x06005660 RID: 22112 RVA: 0x001598C0 File Offset: 0x00157AC0
		// (set) Token: 0x06005661 RID: 22113 RVA: 0x001598DD File Offset: 0x00157ADD
		[Bindable(true)]
		[XmlAttribute("ChidanDichvu")]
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

		// Token: 0x17001DA6 RID: 7590
		// (get) Token: 0x06005662 RID: 22114 RVA: 0x001598F0 File Offset: 0x00157AF0
		// (set) Token: 0x06005663 RID: 22115 RVA: 0x0015990D File Offset: 0x00157B0D
		[Bindable(true)]
		[XmlAttribute("MaChitietdichvu")]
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

		// Token: 0x17001DA7 RID: 7591
		// (get) Token: 0x06005664 RID: 22116 RVA: 0x00159920 File Offset: 0x00157B20
		// (set) Token: 0x06005665 RID: 22117 RVA: 0x0015993D File Offset: 0x00157B3D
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

		// Token: 0x17001DA8 RID: 7592
		// (get) Token: 0x06005666 RID: 22118 RVA: 0x00159950 File Offset: 0x00157B50
		// (set) Token: 0x06005667 RID: 22119 RVA: 0x0015996D File Offset: 0x00157B6D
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

		// Token: 0x17001DA9 RID: 7593
		// (get) Token: 0x06005668 RID: 22120 RVA: 0x00159980 File Offset: 0x00157B80
		// (set) Token: 0x06005669 RID: 22121 RVA: 0x0015999D File Offset: 0x00157B9D
		[XmlAttribute("TenChitietdichvuBhyt")]
		[Bindable(true)]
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

		// Token: 0x17001DAA RID: 7594
		// (get) Token: 0x0600566A RID: 22122 RVA: 0x001599B0 File Offset: 0x00157BB0
		// (set) Token: 0x0600566B RID: 22123 RVA: 0x001599CD File Offset: 0x00157BCD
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

		// Token: 0x17001DAB RID: 7595
		// (get) Token: 0x0600566C RID: 22124 RVA: 0x001599E0 File Offset: 0x00157BE0
		// (set) Token: 0x0600566D RID: 22125 RVA: 0x001599FD File Offset: 0x00157BFD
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

		// Token: 0x17001DAC RID: 7596
		// (get) Token: 0x0600566E RID: 22126 RVA: 0x00159A10 File Offset: 0x00157C10
		// (set) Token: 0x0600566F RID: 22127 RVA: 0x00159A2D File Offset: 0x00157C2D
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

		// Token: 0x17001DAD RID: 7597
		// (get) Token: 0x06005670 RID: 22128 RVA: 0x00159A40 File Offset: 0x00157C40
		// (set) Token: 0x06005671 RID: 22129 RVA: 0x00159A5D File Offset: 0x00157C5D
		[Bindable(true)]
		[XmlAttribute("TenBhyt")]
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

		// Token: 0x17001DAE RID: 7598
		// (get) Token: 0x06005672 RID: 22130 RVA: 0x00159A70 File Offset: 0x00157C70
		// (set) Token: 0x06005673 RID: 22131 RVA: 0x00159A8D File Offset: 0x00157C8D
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

		// Token: 0x17001DAF RID: 7599
		// (get) Token: 0x06005674 RID: 22132 RVA: 0x00159AA0 File Offset: 0x00157CA0
		// (set) Token: 0x06005675 RID: 22133 RVA: 0x00159ABD File Offset: 0x00157CBD
		[Bindable(true)]
		[XmlAttribute("TenLoaidichvu")]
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

		// Token: 0x17001DB0 RID: 7600
		// (get) Token: 0x06005676 RID: 22134 RVA: 0x00159AD0 File Offset: 0x00157CD0
		// (set) Token: 0x06005677 RID: 22135 RVA: 0x00159AED File Offset: 0x00157CED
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

		// Token: 0x17001DB1 RID: 7601
		// (get) Token: 0x06005678 RID: 22136 RVA: 0x00159B04 File Offset: 0x00157D04
		// (set) Token: 0x06005679 RID: 22137 RVA: 0x00159B21 File Offset: 0x00157D21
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

		// Token: 0x17001DB2 RID: 7602
		// (get) Token: 0x0600567A RID: 22138 RVA: 0x00159B38 File Offset: 0x00157D38
		// (set) Token: 0x0600567B RID: 22139 RVA: 0x00159B55 File Offset: 0x00157D55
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

		// Token: 0x17001DB3 RID: 7603
		// (get) Token: 0x0600567C RID: 22140 RVA: 0x00159B6C File Offset: 0x00157D6C
		// (set) Token: 0x0600567D RID: 22141 RVA: 0x00159B89 File Offset: 0x00157D89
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

		// Token: 0x17001DB4 RID: 7604
		// (get) Token: 0x0600567E RID: 22142 RVA: 0x00159B9C File Offset: 0x00157D9C
		// (set) Token: 0x0600567F RID: 22143 RVA: 0x00159BB9 File Offset: 0x00157DB9
		[Bindable(true)]
		[XmlAttribute("TenDonvitinh")]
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

		// Token: 0x17001DB5 RID: 7605
		// (get) Token: 0x06005680 RID: 22144 RVA: 0x00159BCC File Offset: 0x00157DCC
		// (set) Token: 0x06005681 RID: 22145 RVA: 0x00159BE9 File Offset: 0x00157DE9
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

		// Token: 0x17001DB6 RID: 7606
		// (get) Token: 0x06005682 RID: 22146 RVA: 0x00159C00 File Offset: 0x00157E00
		// (set) Token: 0x06005683 RID: 22147 RVA: 0x00159C1D File Offset: 0x00157E1D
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

		// Token: 0x17001DB7 RID: 7607
		// (get) Token: 0x06005684 RID: 22148 RVA: 0x00159C34 File Offset: 0x00157E34
		// (set) Token: 0x06005685 RID: 22149 RVA: 0x00159C51 File Offset: 0x00157E51
		[XmlAttribute("Tenvungkhaosat")]
		[Bindable(true)]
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

		// Token: 0x17001DB8 RID: 7608
		// (get) Token: 0x06005686 RID: 22150 RVA: 0x00159C64 File Offset: 0x00157E64
		// (set) Token: 0x06005687 RID: 22151 RVA: 0x00159C81 File Offset: 0x00157E81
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

		// Token: 0x17001DB9 RID: 7609
		// (get) Token: 0x06005688 RID: 22152 RVA: 0x00159C94 File Offset: 0x00157E94
		// (set) Token: 0x06005689 RID: 22153 RVA: 0x00159CB1 File Offset: 0x00157EB1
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

		// Token: 0x17001DBA RID: 7610
		// (get) Token: 0x0600568A RID: 22154 RVA: 0x00159CC4 File Offset: 0x00157EC4
		// (set) Token: 0x0600568B RID: 22155 RVA: 0x00159CE1 File Offset: 0x00157EE1
		[Bindable(true)]
		[XmlAttribute("TenNhominphieucls")]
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

		// Token: 0x17001DBB RID: 7611
		// (get) Token: 0x0600568C RID: 22156 RVA: 0x00159CF4 File Offset: 0x00157EF4
		// (set) Token: 0x0600568D RID: 22157 RVA: 0x00159D11 File Offset: 0x00157F11
		[Bindable(true)]
		[XmlAttribute("NhomInCls")]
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

		// Token: 0x17001DBC RID: 7612
		// (get) Token: 0x0600568E RID: 22158 RVA: 0x00159D24 File Offset: 0x00157F24
		// (set) Token: 0x0600568F RID: 22159 RVA: 0x00159D41 File Offset: 0x00157F41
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

		// Token: 0x17001DBD RID: 7613
		// (get) Token: 0x06005690 RID: 22160 RVA: 0x00159D54 File Offset: 0x00157F54
		// (set) Token: 0x06005691 RID: 22161 RVA: 0x00159D71 File Offset: 0x00157F71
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

		// Token: 0x17001DBE RID: 7614
		// (get) Token: 0x06005692 RID: 22162 RVA: 0x00159D88 File Offset: 0x00157F88
		// (set) Token: 0x06005693 RID: 22163 RVA: 0x00159DA5 File Offset: 0x00157FA5
		[XmlAttribute("BinhthuongNam")]
		[Bindable(true)]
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

		// Token: 0x17001DBF RID: 7615
		// (get) Token: 0x06005694 RID: 22164 RVA: 0x00159DB8 File Offset: 0x00157FB8
		// (set) Token: 0x06005695 RID: 22165 RVA: 0x00159DD5 File Offset: 0x00157FD5
		[Bindable(true)]
		[XmlAttribute("BinhthuongNu")]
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

		// Token: 0x17001DC0 RID: 7616
		// (get) Token: 0x06005696 RID: 22166 RVA: 0x00159DE8 File Offset: 0x00157FE8
		// (set) Token: 0x06005697 RID: 22167 RVA: 0x00159E05 File Offset: 0x00158005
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

		// Token: 0x17001DC1 RID: 7617
		// (get) Token: 0x06005698 RID: 22168 RVA: 0x00159E1C File Offset: 0x0015801C
		// (set) Token: 0x06005699 RID: 22169 RVA: 0x00159E39 File Offset: 0x00158039
		[Bindable(true)]
		[XmlAttribute("NguoiThuchien")]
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

		// Token: 0x17001DC2 RID: 7618
		// (get) Token: 0x0600569A RID: 22170 RVA: 0x00159E4C File Offset: 0x0015804C
		// (set) Token: 0x0600569B RID: 22171 RVA: 0x00159E69 File Offset: 0x00158069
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

		// Token: 0x17001DC3 RID: 7619
		// (get) Token: 0x0600569C RID: 22172 RVA: 0x00159E80 File Offset: 0x00158080
		// (set) Token: 0x0600569D RID: 22173 RVA: 0x00159E9D File Offset: 0x0015809D
		[Bindable(true)]
		[XmlAttribute("ImgPath1")]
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

		// Token: 0x17001DC4 RID: 7620
		// (get) Token: 0x0600569E RID: 22174 RVA: 0x00159EB0 File Offset: 0x001580B0
		// (set) Token: 0x0600569F RID: 22175 RVA: 0x00159ECD File Offset: 0x001580CD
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

		// Token: 0x17001DC5 RID: 7621
		// (get) Token: 0x060056A0 RID: 22176 RVA: 0x00159EE0 File Offset: 0x001580E0
		// (set) Token: 0x060056A1 RID: 22177 RVA: 0x00159EFD File Offset: 0x001580FD
		[XmlAttribute("ImgPath3")]
		[Bindable(true)]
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

		// Token: 0x17001DC6 RID: 7622
		// (get) Token: 0x060056A2 RID: 22178 RVA: 0x00159F10 File Offset: 0x00158110
		// (set) Token: 0x060056A3 RID: 22179 RVA: 0x00159F2D File Offset: 0x0015812D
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

		// Token: 0x17001DC7 RID: 7623
		// (get) Token: 0x060056A4 RID: 22180 RVA: 0x00159F40 File Offset: 0x00158140
		// (set) Token: 0x060056A5 RID: 22181 RVA: 0x00159F5D File Offset: 0x0015815D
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

		// Token: 0x17001DC8 RID: 7624
		// (get) Token: 0x060056A6 RID: 22182 RVA: 0x00159F74 File Offset: 0x00158174
		// (set) Token: 0x060056A7 RID: 22183 RVA: 0x00159F91 File Offset: 0x00158191
		[Bindable(true)]
		[XmlAttribute("TrongGoi")]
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

		// Token: 0x17001DC9 RID: 7625
		// (get) Token: 0x060056A8 RID: 22184 RVA: 0x00159FA8 File Offset: 0x001581A8
		// (set) Token: 0x060056A9 RID: 22185 RVA: 0x00159FC5 File Offset: 0x001581C5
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

		// Token: 0x060056AA RID: 22186 RVA: 0x00159FD8 File Offset: 0x001581D8
		public new CT GetColumnValue<CT>(string columnName)
		{
			return base.GetColumnValue<CT>(columnName);
		}

		// Token: 0x060056AB RID: 22187 RVA: 0x00159FF4 File Offset: 0x001581F4
		public object GetColumnValue(string columnName)
		{
			return base.GetColumnValue<object>(columnName);
		}

		// Token: 0x020002BF RID: 703
		public struct Columns
		{
			// Token: 0x04001059 RID: 4185
			public static string IdChidinh = "id_chidinh";

			// Token: 0x0400105A RID: 4186
			public static string IdKham = "id_kham";

			// Token: 0x0400105B RID: 4187
			public static string IdBuongGiuong = "id_buong_giuong";

			// Token: 0x0400105C RID: 4188
			public static string IdDieutri = "id_dieutri";

			// Token: 0x0400105D RID: 4189
			public static string IdKhoadieutri = "id_khoadieutri";

			// Token: 0x0400105E RID: 4190
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x0400105F RID: 4191
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x04001060 RID: 4192
			public static string NgayChidinh = "ngay_chidinh";

			// Token: 0x04001061 RID: 4193
			public static string IdBacsiChidinh = "id_bacsi_chidinh";

			// Token: 0x04001062 RID: 4194
			public static string IdPhongChidinh = "id_phong_chidinh";

			// Token: 0x04001063 RID: 4195
			public static string NgayThanhtoan = "ngay_thanhtoan";

			// Token: 0x04001064 RID: 4196
			public static string TrangthaiThanhtoan = "trangthai_thanhtoan";

			// Token: 0x04001065 RID: 4197
			public static string TrangThai = "trang_thai";

			// Token: 0x04001066 RID: 4198
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04001067 RID: 4199
			public static string NgayTao = "ngay_tao";

			// Token: 0x04001068 RID: 4200
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04001069 RID: 4201
			public static string NgaySua = "ngay_sua";

			// Token: 0x0400106A RID: 4202
			public static string TinhtrangIn = "tinhtrang_in";

			// Token: 0x0400106B RID: 4203
			public static string Barcode = "barcode";

			// Token: 0x0400106C RID: 4204
			public static string Noitru = "noitru";

			// Token: 0x0400106D RID: 4205
			public static string IdKhoaChidinh = "id_khoa_chidinh";

			// Token: 0x0400106E RID: 4206
			public static string MaKhoaChidinh = "ma_khoa_chidinh";

			// Token: 0x0400106F RID: 4207
			public static string MaChidinh = "ma_chidinh";

			// Token: 0x04001070 RID: 4208
			public static string MaBenhpham = "ma_benhpham";

			// Token: 0x04001071 RID: 4209
			public static string IdDoituongKcb = "id_doituong_kcb";

			// Token: 0x04001072 RID: 4210
			public static string IdLoaidoituongKcb = "id_loaidoituong_kcb";

			// Token: 0x04001073 RID: 4211
			public static string MaDoituongKcb = "ma_doituong_kcb";

			// Token: 0x04001074 RID: 4212
			public static string KieuChidinh = "kieu_chidinh";

			// Token: 0x04001075 RID: 4213
			public static string IdLichsuDoituongKcb = "id_lichsu_doituong_Kcb";

			// Token: 0x04001076 RID: 4214
			public static string MatheBhyt = "mathe_bhyt";

			// Token: 0x04001077 RID: 4215
			public static string IpMaytao = "ip_maytao";

			// Token: 0x04001078 RID: 4216
			public static string IpMaysua = "ip_maysua";

			// Token: 0x04001079 RID: 4217
			public static string TenMaytao = "ten_maytao";

			// Token: 0x0400107A RID: 4218
			public static string TenMaysua = "ten_maysua";

			// Token: 0x0400107B RID: 4219
			public static string NguoigiaoMau = "nguoigiao_mau";

			// Token: 0x0400107C RID: 4220
			public static string NguoinhanMau = "nguoinhan_mau";

			// Token: 0x0400107D RID: 4221
			public static string MotaThem = "mota_them";

			// Token: 0x0400107E RID: 4222
			public static string DaBangiaomau = "da_bangiaomau";

			// Token: 0x0400107F RID: 4223
			public static string LuongmauHoaly = "luongmau_hoaly";

			// Token: 0x04001080 RID: 4224
			public static string LuongmauVisinh = "luongmau_visinh";

			// Token: 0x04001081 RID: 4225
			public static string LuongmauGui = "luongmau_gui";

			// Token: 0x04001082 RID: 4226
			public static string LuuMau = "luu_mau";

			// Token: 0x04001083 RID: 4227
			public static string DieukienLuumau = "dieukien_luumau";

			// Token: 0x04001084 RID: 4228
			public static string ThanhlyMau = "thanhly_mau";

			// Token: 0x04001085 RID: 4229
			public static string NgayThanhly = "ngay_thanhly";

			// Token: 0x04001086 RID: 4230
			public static string NguoiThanhly = "nguoi_thanhly";

			// Token: 0x04001087 RID: 4231
			public static string LastActionName = "LastActionName";

			// Token: 0x04001088 RID: 4232
			public static string Chon = "CHON";

			// Token: 0x04001089 RID: 4233
			public static string PtramBhytNoitru = "ptram_bhyt_noitru";

			// Token: 0x0400108A RID: 4234
			public static string Tt = "TT";

			// Token: 0x0400108B RID: 4235
			public static string TtBn = "TT_BN";

			// Token: 0x0400108C RID: 4236
			public static string TtBnKhongPhuthu = "TT_BN_KHONG_PHUTHU";

			// Token: 0x0400108D RID: 4237
			public static string TtBhyt = "TT_BHYT";

			// Token: 0x0400108E RID: 4238
			public static string TtKhongPhuthu = "TT_KHONG_PHUTHU";

			// Token: 0x0400108F RID: 4239
			public static string TtPhuthu = "TT_PHUTHU";

			// Token: 0x04001090 RID: 4240
			public static string TenPhongchidinh = "ten_phongchidinh";

			// Token: 0x04001091 RID: 4241
			public static string TenKhoachidinh = "ten_khoachidinh";

			// Token: 0x04001092 RID: 4242
			public static string TenBacsiChidinh = "ten_bacsi_chidinh";

			// Token: 0x04001093 RID: 4243
			public static string TenDoituongKcb = "ten_doituong_kcb";

			// Token: 0x04001094 RID: 4244
			public static string IdChitietchidinh = "id_chitietchidinh";

			// Token: 0x04001095 RID: 4245
			public static string IdChitietdichvu = "id_chitietdichvu";

			// Token: 0x04001096 RID: 4246
			public static string IdDichvu = "id_dichvu";

			// Token: 0x04001097 RID: 4247
			public static string PtramBhyt = "ptram_bhyt";

			// Token: 0x04001098 RID: 4248
			public static string PtramBhytGoc = "ptram_bhyt_goc";

			// Token: 0x04001099 RID: 4249
			public static string GiaDanhmuc = "gia_danhmuc";

			// Token: 0x0400109A RID: 4250
			public static string DonGia = "don_gia";

			// Token: 0x0400109B RID: 4251
			public static string TyleTt = "tyle_tt";

			// Token: 0x0400109C RID: 4252
			public static string PhuThu = "phu_thu";

			// Token: 0x0400109D RID: 4253
			public static string BhytChitra = "bhyt_chitra";

			// Token: 0x0400109E RID: 4254
			public static string BnhanChitra = "bnhan_chitra";

			// Token: 0x0400109F RID: 4255
			public static string IdLoaichidinh = "id_loaichidinh";

			// Token: 0x040010A0 RID: 4256
			public static string TinhtrangThanhtoanChitiet = "tinhtrang_thanhtoan_chitiet";

			// Token: 0x040010A1 RID: 4257
			public static string NgayThanhtoanChitiet = "ngay_thanhtoan_chitiet";

			// Token: 0x040010A2 RID: 4258
			public static string TrangthaiHuy = "trangthai_huy";

			// Token: 0x040010A3 RID: 4259
			public static string TuTuc = "tu_tuc";

			// Token: 0x040010A4 RID: 4260
			public static string SoLuong = "so_luong";

			// Token: 0x040010A5 RID: 4261
			public static string TrangthaiChitiet = "trangthai_chitiet";

			// Token: 0x040010A6 RID: 4262
			public static string TrangthaiChuyencls = "trangthai_chuyencls";

			// Token: 0x040010A7 RID: 4263
			public static string TrangthaiBhyt = "trangthai_bhyt";

			// Token: 0x040010A8 RID: 4264
			public static string HienthiBaocao = "hienthi_baocao";

			// Token: 0x040010A9 RID: 4265
			public static string IdThanhtoan = "id_thanhtoan";

			// Token: 0x040010AA RID: 4266
			public static string IdKhoaThuchien = "id_khoa_thuchien";

			// Token: 0x040010AB RID: 4267
			public static string IdPhongThuchien = "id_phong_thuchien";

			// Token: 0x040010AC RID: 4268
			public static string FTPImage = "FTPImage";

			// Token: 0x040010AD RID: 4269
			public static string NhomCls = "NHOM_CLS";

			// Token: 0x040010AE RID: 4270
			public static string TenKhoaThuchien = "ten_khoa_thuchien";

			// Token: 0x040010AF RID: 4271
			public static string TenKhoaThuchienChitiet = "ten_khoa_thuchien_chitiet";

			// Token: 0x040010B0 RID: 4272
			public static string TenPhongThuchien = "ten_phong_thuchien";

			// Token: 0x040010B1 RID: 4273
			public static string TenPhongThuchienChitiet = "ten_phong_thuchien_chitiet";

			// Token: 0x040010B2 RID: 4274
			public static string ChiDan = "chi_dan";

			// Token: 0x040010B3 RID: 4275
			public static string ChidanDichvu = "chidan_dichvu";

			// Token: 0x040010B4 RID: 4276
			public static string MaChitietdichvu = "ma_chitietdichvu";

			// Token: 0x040010B5 RID: 4277
			public static string MaChitietdichvuBhyt = "ma_chitietdichvu_bhyt";

			// Token: 0x040010B6 RID: 4278
			public static string TenChitietdichvu = "ten_chitietdichvu";

			// Token: 0x040010B7 RID: 4279
			public static string TenChitietdichvuBhyt = "ten_chitietdichvu_bhyt";

			// Token: 0x040010B8 RID: 4280
			public static string MaDichvu = "ma_dichvu";

			// Token: 0x040010B9 RID: 4281
			public static string MaBhyt = "ma_bhyt";

			// Token: 0x040010BA RID: 4282
			public static string TenDichvu = "ten_dichvu";

			// Token: 0x040010BB RID: 4283
			public static string TenBhyt = "ten_bhyt";

			// Token: 0x040010BC RID: 4284
			public static string MaLoaidichvu = "ma_loaidichvu";

			// Token: 0x040010BD RID: 4285
			public static string TenLoaidichvu = "ten_loaidichvu";

			// Token: 0x040010BE RID: 4286
			public static string SttHthiDichvu = "stt_hthi_dichvu";

			// Token: 0x040010BF RID: 4287
			public static string SttHthiChitiet = "stt_hthi_chitiet";

			// Token: 0x040010C0 RID: 4288
			public static string CoChitiet = "co_chitiet";

			// Token: 0x040010C1 RID: 4289
			public static string TenNhombaocaoChitiet = "ten_nhombaocao_chitiet";

			// Token: 0x040010C2 RID: 4290
			public static string TenDonvitinh = "ten_donvitinh";

			// Token: 0x040010C3 RID: 4291
			public static string Idvungkhaosat = "idvungkhaosat";

			// Token: 0x040010C4 RID: 4292
			public static string IdVungkhaosat = "id_vungkhaosat";

			// Token: 0x040010C5 RID: 4293
			public static string Tenvungkhaosat = "tenvungkhaosat";

			// Token: 0x040010C6 RID: 4294
			public static string TenVungkhaosatChitiet = "ten_vungkhaosat_chitiet";

			// Token: 0x040010C7 RID: 4295
			public static string TenNhombaocaoDichvu = "ten_nhombaocao_dichvu";

			// Token: 0x040010C8 RID: 4296
			public static string TenNhominphieucls = "ten_nhominphieucls";

			// Token: 0x040010C9 RID: 4297
			public static string NhomInCls = "nhom_in_cls";

			// Token: 0x040010CA RID: 4298
			public static string NhomBaocaoDichvu = "nhom_baocao_dichvu";

			// Token: 0x040010CB RID: 4299
			public static string SttHthiNhominphieucls = "stt_hthi_nhominphieucls";

			// Token: 0x040010CC RID: 4300
			public static string BinhthuongNam = "binhthuong_nam";

			// Token: 0x040010CD RID: 4301
			public static string BinhthuongNu = "binhthuong_nu";

			// Token: 0x040010CE RID: 4302
			public static string IdBacsiThuchien = "id_bacsi_thuchien";

			// Token: 0x040010CF RID: 4303
			public static string NguoiThuchien = "nguoi_thuchien";

			// Token: 0x040010D0 RID: 4304
			public static string NgayThuchien = "ngay_thuchien";

			// Token: 0x040010D1 RID: 4305
			public static string ImgPath1 = "imgPath1";

			// Token: 0x040010D2 RID: 4306
			public static string ImgPath2 = "imgPath2";

			// Token: 0x040010D3 RID: 4307
			public static string ImgPath3 = "imgPath3";

			// Token: 0x040010D4 RID: 4308
			public static string ImgPath4 = "imgPath4";

			// Token: 0x040010D5 RID: 4309
			public static string IdGoi = "id_goi";

			// Token: 0x040010D6 RID: 4310
			public static string TrongGoi = "trong_goi";

			// Token: 0x040010D7 RID: 4311
			public static string KetQua = "ket_qua";
		}
	}
}
