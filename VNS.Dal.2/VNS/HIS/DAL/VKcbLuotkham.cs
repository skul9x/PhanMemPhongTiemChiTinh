using System;
using System.ComponentModel;
using System.Data;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020002C4 RID: 708
	[Serializable]
	public class VKcbLuotkham : ReadOnlyRecord<VKcbLuotkham>, IReadOnlyRecord
	{
		// Token: 0x060057D0 RID: 22480 RVA: 0x0015FD56 File Offset: 0x0015DF56
		protected static void SetSQLProps()
		{
			VKcbLuotkham.GetTableSchema();
		}

		// Token: 0x17001E56 RID: 7766
		// (get) Token: 0x060057D1 RID: 22481 RVA: 0x0015FD60 File Offset: 0x0015DF60
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<VKcbLuotkham>.BaseSchema == null)
				{
					VKcbLuotkham.SetSQLProps();
				}
				return RecordBase<VKcbLuotkham>.BaseSchema;
			}
		}

		// Token: 0x060057D2 RID: 22482 RVA: 0x0015FD90 File Offset: 0x0015DF90
		private static void GetTableSchema()
		{
			if (!RecordBase<VKcbLuotkham>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("v_kcb_luotkham", TableType.View, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_benhnhan";
				tableColumn.DataType = DbType.Int64;
				tableColumn.MaxLength = 0;
				tableColumn.AutoIncrement = false;
				tableColumn.IsNullable = false;
				tableColumn.IsPrimaryKey = false;
				tableColumn.IsForeignKey = false;
				tableColumn.IsReadOnly = false;
				table.Columns.Add(tableColumn);
				TableSchema.TableColumn tableColumn2 = new TableSchema.TableColumn(table);
				tableColumn2.ColumnName = "ten_benhnhan";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 100;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = true;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "ma_tinh_thanhpho";
				tableColumn3.DataType = DbType.AnsiString;
				tableColumn3.MaxLength = 50;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = true;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "ma_quanhuyen";
				tableColumn4.DataType = DbType.AnsiString;
				tableColumn4.MaxLength = 50;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = true;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "ngay_sinh";
				tableColumn5.DataType = DbType.DateTime;
				tableColumn5.MaxLength = 0;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = true;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "nam_sinh";
				tableColumn6.DataType = DbType.Int16;
				tableColumn6.MaxLength = 0;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = true;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "sngay_sinh";
				tableColumn7.DataType = DbType.String;
				tableColumn7.MaxLength = 10;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "tuoi";
				tableColumn8.DataType = DbType.Int32;
				tableColumn8.MaxLength = 0;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = true;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "loai_tuoi";
				tableColumn9.DataType = DbType.Byte;
				tableColumn9.MaxLength = 0;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "so_tiemchung_QG";
				tableColumn10.DataType = DbType.String;
				tableColumn10.MaxLength = 30;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "id_gioitinh";
				tableColumn11.DataType = DbType.Byte;
				tableColumn11.MaxLength = 0;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "gioi_tinh";
				tableColumn12.DataType = DbType.String;
				tableColumn12.MaxLength = 5;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = false;
				tableColumn12.IsPrimaryKey = false;
				tableColumn12.IsForeignKey = false;
				tableColumn12.IsReadOnly = false;
				table.Columns.Add(tableColumn12);
				TableSchema.TableColumn tableColumn13 = new TableSchema.TableColumn(table);
				tableColumn13.ColumnName = "nghe_nghiep";
				tableColumn13.DataType = DbType.String;
				tableColumn13.MaxLength = 100;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = true;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "co_quan";
				tableColumn14.DataType = DbType.String;
				tableColumn14.MaxLength = 100;
				tableColumn14.AutoIncrement = false;
				tableColumn14.IsNullable = true;
				tableColumn14.IsPrimaryKey = false;
				tableColumn14.IsForeignKey = false;
				tableColumn14.IsReadOnly = false;
				table.Columns.Add(tableColumn14);
				TableSchema.TableColumn tableColumn15 = new TableSchema.TableColumn(table);
				tableColumn15.ColumnName = "ma_quocgia";
				tableColumn15.DataType = DbType.Int16;
				tableColumn15.MaxLength = 0;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = true;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				table.Columns.Add(tableColumn15);
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "dien_thoai";
				tableColumn16.DataType = DbType.String;
				tableColumn16.MaxLength = 50;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = true;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "email";
				tableColumn17.DataType = DbType.String;
				tableColumn17.MaxLength = 50;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = true;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "ngay_tiepdon_landau";
				tableColumn18.DataType = DbType.DateTime;
				tableColumn18.MaxLength = 0;
				tableColumn18.AutoIncrement = false;
				tableColumn18.IsNullable = false;
				tableColumn18.IsPrimaryKey = false;
				tableColumn18.IsForeignKey = false;
				tableColumn18.IsReadOnly = false;
				table.Columns.Add(tableColumn18);
				TableSchema.TableColumn tableColumn19 = new TableSchema.TableColumn(table);
				tableColumn19.ColumnName = "nguoi_tiepdon_landau";
				tableColumn19.DataType = DbType.String;
				tableColumn19.MaxLength = 50;
				tableColumn19.AutoIncrement = false;
				tableColumn19.IsNullable = false;
				tableColumn19.IsPrimaryKey = false;
				tableColumn19.IsForeignKey = false;
				tableColumn19.IsReadOnly = false;
				table.Columns.Add(tableColumn19);
				TableSchema.TableColumn tableColumn20 = new TableSchema.TableColumn(table);
				tableColumn20.ColumnName = "dan_toc";
				tableColumn20.DataType = DbType.String;
				tableColumn20.MaxLength = 50;
				tableColumn20.AutoIncrement = false;
				tableColumn20.IsNullable = true;
				tableColumn20.IsPrimaryKey = false;
				tableColumn20.IsForeignKey = false;
				tableColumn20.IsReadOnly = false;
				table.Columns.Add(tableColumn20);
				TableSchema.TableColumn tableColumn21 = new TableSchema.TableColumn(table);
				tableColumn21.ColumnName = "ton_giao";
				tableColumn21.DataType = DbType.String;
				tableColumn21.MaxLength = 50;
				tableColumn21.AutoIncrement = false;
				tableColumn21.IsNullable = true;
				tableColumn21.IsPrimaryKey = false;
				tableColumn21.IsForeignKey = false;
				tableColumn21.IsReadOnly = false;
				table.Columns.Add(tableColumn21);
				TableSchema.TableColumn tableColumn22 = new TableSchema.TableColumn(table);
				tableColumn22.ColumnName = "ngay_sua";
				tableColumn22.DataType = DbType.DateTime;
				tableColumn22.MaxLength = 0;
				tableColumn22.AutoIncrement = false;
				tableColumn22.IsNullable = true;
				tableColumn22.IsPrimaryKey = false;
				tableColumn22.IsForeignKey = false;
				tableColumn22.IsReadOnly = false;
				table.Columns.Add(tableColumn22);
				TableSchema.TableColumn tableColumn23 = new TableSchema.TableColumn(table);
				tableColumn23.ColumnName = "ngay_tao";
				tableColumn23.DataType = DbType.DateTime;
				tableColumn23.MaxLength = 0;
				tableColumn23.AutoIncrement = false;
				tableColumn23.IsNullable = true;
				tableColumn23.IsPrimaryKey = false;
				tableColumn23.IsForeignKey = false;
				tableColumn23.IsReadOnly = false;
				table.Columns.Add(tableColumn23);
				TableSchema.TableColumn tableColumn24 = new TableSchema.TableColumn(table);
				tableColumn24.ColumnName = "nguoi_sua";
				tableColumn24.DataType = DbType.String;
				tableColumn24.MaxLength = 50;
				tableColumn24.AutoIncrement = false;
				tableColumn24.IsNullable = true;
				tableColumn24.IsPrimaryKey = false;
				tableColumn24.IsForeignKey = false;
				tableColumn24.IsReadOnly = false;
				table.Columns.Add(tableColumn24);
				TableSchema.TableColumn tableColumn25 = new TableSchema.TableColumn(table);
				tableColumn25.ColumnName = "nguoi_tao";
				tableColumn25.DataType = DbType.String;
				tableColumn25.MaxLength = 50;
				tableColumn25.AutoIncrement = false;
				tableColumn25.IsNullable = true;
				tableColumn25.IsPrimaryKey = false;
				tableColumn25.IsForeignKey = false;
				tableColumn25.IsReadOnly = false;
				table.Columns.Add(tableColumn25);
				TableSchema.TableColumn tableColumn26 = new TableSchema.TableColumn(table);
				tableColumn26.ColumnName = "ma_luotkham";
				tableColumn26.DataType = DbType.String;
				tableColumn26.MaxLength = 10;
				tableColumn26.AutoIncrement = false;
				tableColumn26.IsNullable = true;
				tableColumn26.IsPrimaryKey = false;
				tableColumn26.IsForeignKey = false;
				tableColumn26.IsReadOnly = false;
				table.Columns.Add(tableColumn26);
				TableSchema.TableColumn tableColumn27 = new TableSchema.TableColumn(table);
				tableColumn27.ColumnName = "id_doituong_kcb";
				tableColumn27.DataType = DbType.Int16;
				tableColumn27.MaxLength = 0;
				tableColumn27.AutoIncrement = false;
				tableColumn27.IsNullable = true;
				tableColumn27.IsPrimaryKey = false;
				tableColumn27.IsForeignKey = false;
				tableColumn27.IsReadOnly = false;
				table.Columns.Add(tableColumn27);
				TableSchema.TableColumn tableColumn28 = new TableSchema.TableColumn(table);
				tableColumn28.ColumnName = "tthai_chuyenden";
				tableColumn28.DataType = DbType.Byte;
				tableColumn28.MaxLength = 0;
				tableColumn28.AutoIncrement = false;
				tableColumn28.IsNullable = true;
				tableColumn28.IsPrimaryKey = false;
				tableColumn28.IsForeignKey = false;
				tableColumn28.IsReadOnly = false;
				table.Columns.Add(tableColumn28);
				TableSchema.TableColumn tableColumn29 = new TableSchema.TableColumn(table);
				tableColumn29.ColumnName = "tthai_chuyendi";
				tableColumn29.DataType = DbType.Byte;
				tableColumn29.MaxLength = 0;
				tableColumn29.AutoIncrement = false;
				tableColumn29.IsNullable = true;
				tableColumn29.IsPrimaryKey = false;
				tableColumn29.IsForeignKey = false;
				tableColumn29.IsReadOnly = false;
				table.Columns.Add(tableColumn29);
				TableSchema.TableColumn tableColumn30 = new TableSchema.TableColumn(table);
				tableColumn30.ColumnName = "id_benhvien_den";
				tableColumn30.DataType = DbType.Int16;
				tableColumn30.MaxLength = 0;
				tableColumn30.AutoIncrement = false;
				tableColumn30.IsNullable = true;
				tableColumn30.IsPrimaryKey = false;
				tableColumn30.IsForeignKey = false;
				tableColumn30.IsReadOnly = false;
				table.Columns.Add(tableColumn30);
				TableSchema.TableColumn tableColumn31 = new TableSchema.TableColumn(table);
				tableColumn31.ColumnName = "id_benhvien_di";
				tableColumn31.DataType = DbType.Int16;
				tableColumn31.MaxLength = 0;
				tableColumn31.AutoIncrement = false;
				tableColumn31.IsNullable = true;
				tableColumn31.IsPrimaryKey = false;
				tableColumn31.IsForeignKey = false;
				tableColumn31.IsReadOnly = false;
				table.Columns.Add(tableColumn31);
				TableSchema.TableColumn tableColumn32 = new TableSchema.TableColumn(table);
				tableColumn32.ColumnName = "nguoi_lienhe";
				tableColumn32.DataType = DbType.String;
				tableColumn32.MaxLength = 100;
				tableColumn32.AutoIncrement = false;
				tableColumn32.IsNullable = true;
				tableColumn32.IsPrimaryKey = false;
				tableColumn32.IsForeignKey = false;
				tableColumn32.IsReadOnly = false;
				table.Columns.Add(tableColumn32);
				TableSchema.TableColumn tableColumn33 = new TableSchema.TableColumn(table);
				tableColumn33.ColumnName = "dienthoai_lienhe";
				tableColumn33.DataType = DbType.AnsiString;
				tableColumn33.MaxLength = 20;
				tableColumn33.AutoIncrement = false;
				tableColumn33.IsNullable = true;
				tableColumn33.IsPrimaryKey = false;
				tableColumn33.IsForeignKey = false;
				tableColumn33.IsReadOnly = false;
				table.Columns.Add(tableColumn33);
				TableSchema.TableColumn tableColumn34 = new TableSchema.TableColumn(table);
				tableColumn34.ColumnName = "diachi_lienhe";
				tableColumn34.DataType = DbType.String;
				tableColumn34.MaxLength = 255;
				tableColumn34.AutoIncrement = false;
				tableColumn34.IsNullable = true;
				tableColumn34.IsPrimaryKey = false;
				tableColumn34.IsForeignKey = false;
				tableColumn34.IsReadOnly = false;
				table.Columns.Add(tableColumn34);
				TableSchema.TableColumn tableColumn35 = new TableSchema.TableColumn(table);
				tableColumn35.ColumnName = "fax";
				tableColumn35.DataType = DbType.String;
				tableColumn35.MaxLength = 30;
				tableColumn35.AutoIncrement = false;
				tableColumn35.IsNullable = true;
				tableColumn35.IsPrimaryKey = false;
				tableColumn35.IsForeignKey = false;
				tableColumn35.IsReadOnly = false;
				table.Columns.Add(tableColumn35);
				TableSchema.TableColumn tableColumn36 = new TableSchema.TableColumn(table);
				tableColumn36.ColumnName = "mathe_bhyt";
				tableColumn36.DataType = DbType.String;
				tableColumn36.MaxLength = 30;
				tableColumn36.AutoIncrement = false;
				tableColumn36.IsNullable = true;
				tableColumn36.IsPrimaryKey = false;
				tableColumn36.IsForeignKey = false;
				tableColumn36.IsReadOnly = false;
				table.Columns.Add(tableColumn36);
				TableSchema.TableColumn tableColumn37 = new TableSchema.TableColumn(table);
				tableColumn37.ColumnName = "ngaybatdau_bhyt";
				tableColumn37.DataType = DbType.DateTime;
				tableColumn37.MaxLength = 0;
				tableColumn37.AutoIncrement = false;
				tableColumn37.IsNullable = true;
				tableColumn37.IsPrimaryKey = false;
				tableColumn37.IsForeignKey = false;
				tableColumn37.IsReadOnly = false;
				table.Columns.Add(tableColumn37);
				TableSchema.TableColumn tableColumn38 = new TableSchema.TableColumn(table);
				tableColumn38.ColumnName = "ngayketthuc_bhyt";
				tableColumn38.DataType = DbType.DateTime;
				tableColumn38.MaxLength = 0;
				tableColumn38.AutoIncrement = false;
				tableColumn38.IsNullable = true;
				tableColumn38.IsPrimaryKey = false;
				tableColumn38.IsForeignKey = false;
				tableColumn38.IsReadOnly = false;
				table.Columns.Add(tableColumn38);
				TableSchema.TableColumn tableColumn39 = new TableSchema.TableColumn(table);
				tableColumn39.ColumnName = "noicap_bhyt";
				tableColumn39.DataType = DbType.String;
				tableColumn39.MaxLength = 100;
				tableColumn39.AutoIncrement = false;
				tableColumn39.IsNullable = true;
				tableColumn39.IsPrimaryKey = false;
				tableColumn39.IsForeignKey = false;
				tableColumn39.IsReadOnly = false;
				table.Columns.Add(tableColumn39);
				TableSchema.TableColumn tableColumn40 = new TableSchema.TableColumn(table);
				tableColumn40.ColumnName = "ma_noicap_bhyt";
				tableColumn40.DataType = DbType.AnsiString;
				tableColumn40.MaxLength = 20;
				tableColumn40.AutoIncrement = false;
				tableColumn40.IsNullable = true;
				tableColumn40.IsPrimaryKey = false;
				tableColumn40.IsForeignKey = false;
				tableColumn40.IsReadOnly = false;
				table.Columns.Add(tableColumn40);
				TableSchema.TableColumn tableColumn41 = new TableSchema.TableColumn(table);
				tableColumn41.ColumnName = "ma_doituong_bhyt";
				tableColumn41.DataType = DbType.AnsiString;
				tableColumn41.MaxLength = 20;
				tableColumn41.AutoIncrement = false;
				tableColumn41.IsNullable = true;
				tableColumn41.IsPrimaryKey = false;
				tableColumn41.IsForeignKey = false;
				tableColumn41.IsReadOnly = false;
				table.Columns.Add(tableColumn41);
				TableSchema.TableColumn tableColumn42 = new TableSchema.TableColumn(table);
				tableColumn42.ColumnName = "ma_nhombhyt";
				tableColumn42.DataType = DbType.String;
				tableColumn42.MaxLength = 20;
				tableColumn42.AutoIncrement = false;
				tableColumn42.IsNullable = true;
				tableColumn42.IsPrimaryKey = false;
				tableColumn42.IsForeignKey = false;
				tableColumn42.IsReadOnly = false;
				table.Columns.Add(tableColumn42);
				TableSchema.TableColumn tableColumn43 = new TableSchema.TableColumn(table);
				tableColumn43.ColumnName = "ten_nhombhyt";
				tableColumn43.DataType = DbType.String;
				tableColumn43.MaxLength = 1000;
				tableColumn43.AutoIncrement = false;
				tableColumn43.IsNullable = true;
				tableColumn43.IsPrimaryKey = false;
				tableColumn43.IsForeignKey = false;
				tableColumn43.IsReadOnly = false;
				table.Columns.Add(tableColumn43);
				TableSchema.TableColumn tableColumn44 = new TableSchema.TableColumn(table);
				tableColumn44.ColumnName = "ten_kieukham";
				tableColumn44.DataType = DbType.String;
				tableColumn44.MaxLength = 1000;
				tableColumn44.AutoIncrement = false;
				tableColumn44.IsNullable = true;
				tableColumn44.IsPrimaryKey = false;
				tableColumn44.IsForeignKey = false;
				tableColumn44.IsReadOnly = false;
				table.Columns.Add(tableColumn44);
				TableSchema.TableColumn tableColumn45 = new TableSchema.TableColumn(table);
				tableColumn45.ColumnName = "stt_nhombhyt";
				tableColumn45.DataType = DbType.Int32;
				tableColumn45.MaxLength = 0;
				tableColumn45.AutoIncrement = false;
				tableColumn45.IsNullable = true;
				tableColumn45.IsPrimaryKey = false;
				tableColumn45.IsForeignKey = false;
				tableColumn45.IsReadOnly = false;
				table.Columns.Add(tableColumn45);
				TableSchema.TableColumn tableColumn46 = new TableSchema.TableColumn(table);
				tableColumn46.ColumnName = "ngay_thanhtoan";
				tableColumn46.DataType = DbType.DateTime;
				tableColumn46.MaxLength = 0;
				tableColumn46.AutoIncrement = false;
				tableColumn46.IsNullable = true;
				tableColumn46.IsPrimaryKey = false;
				tableColumn46.IsForeignKey = false;
				tableColumn46.IsReadOnly = false;
				table.Columns.Add(tableColumn46);
				TableSchema.TableColumn tableColumn47 = new TableSchema.TableColumn(table);
				tableColumn47.ColumnName = "ma_quyenloi";
				tableColumn47.DataType = DbType.Int32;
				tableColumn47.MaxLength = 0;
				tableColumn47.AutoIncrement = false;
				tableColumn47.IsNullable = true;
				tableColumn47.IsPrimaryKey = false;
				tableColumn47.IsForeignKey = false;
				tableColumn47.IsReadOnly = false;
				table.Columns.Add(tableColumn47);
				TableSchema.TableColumn tableColumn48 = new TableSchema.TableColumn(table);
				tableColumn48.ColumnName = "ptram_bhyt_goc";
				tableColumn48.DataType = DbType.Decimal;
				tableColumn48.MaxLength = 0;
				tableColumn48.AutoIncrement = false;
				tableColumn48.IsNullable = true;
				tableColumn48.IsPrimaryKey = false;
				tableColumn48.IsForeignKey = false;
				tableColumn48.IsReadOnly = false;
				table.Columns.Add(tableColumn48);
				TableSchema.TableColumn tableColumn49 = new TableSchema.TableColumn(table);
				tableColumn49.ColumnName = "noi_dongtruso_kcbbd";
				tableColumn49.DataType = DbType.String;
				tableColumn49.MaxLength = 5;
				tableColumn49.AutoIncrement = false;
				tableColumn49.IsNullable = true;
				tableColumn49.IsPrimaryKey = false;
				tableColumn49.IsForeignKey = false;
				tableColumn49.IsReadOnly = false;
				table.Columns.Add(tableColumn49);
				TableSchema.TableColumn tableColumn50 = new TableSchema.TableColumn(table);
				tableColumn50.ColumnName = "ma_kcbbd";
				tableColumn50.DataType = DbType.AnsiString;
				tableColumn50.MaxLength = 5;
				tableColumn50.AutoIncrement = false;
				tableColumn50.IsNullable = true;
				tableColumn50.IsPrimaryKey = false;
				tableColumn50.IsForeignKey = false;
				tableColumn50.IsReadOnly = false;
				table.Columns.Add(tableColumn50);
				TableSchema.TableColumn tableColumn51 = new TableSchema.TableColumn(table);
				tableColumn51.ColumnName = "ngay_tiepdon";
				tableColumn51.DataType = DbType.DateTime;
				tableColumn51.MaxLength = 0;
				tableColumn51.AutoIncrement = false;
				tableColumn51.IsNullable = true;
				tableColumn51.IsPrimaryKey = false;
				tableColumn51.IsForeignKey = false;
				tableColumn51.IsReadOnly = false;
				table.Columns.Add(tableColumn51);
				TableSchema.TableColumn tableColumn52 = new TableSchema.TableColumn(table);
				tableColumn52.ColumnName = "sngay_tiepdon";
				tableColumn52.DataType = DbType.DateTime;
				tableColumn52.MaxLength = 0;
				tableColumn52.AutoIncrement = false;
				tableColumn52.IsNullable = true;
				tableColumn52.IsPrimaryKey = false;
				tableColumn52.IsForeignKey = false;
				tableColumn52.IsReadOnly = false;
				table.Columns.Add(tableColumn52);
				TableSchema.TableColumn tableColumn53 = new TableSchema.TableColumn(table);
				tableColumn53.ColumnName = "nguoi_tiepdon";
				tableColumn53.DataType = DbType.AnsiString;
				tableColumn53.MaxLength = 50;
				tableColumn53.AutoIncrement = false;
				tableColumn53.IsNullable = true;
				tableColumn53.IsPrimaryKey = false;
				tableColumn53.IsForeignKey = false;
				tableColumn53.IsReadOnly = false;
				table.Columns.Add(tableColumn53);
				TableSchema.TableColumn tableColumn54 = new TableSchema.TableColumn(table);
				tableColumn54.ColumnName = "trangthai_noitru";
				tableColumn54.DataType = DbType.Byte;
				tableColumn54.MaxLength = 0;
				tableColumn54.AutoIncrement = false;
				tableColumn54.IsNullable = true;
				tableColumn54.IsPrimaryKey = false;
				tableColumn54.IsForeignKey = false;
				tableColumn54.IsReadOnly = false;
				table.Columns.Add(tableColumn54);
				TableSchema.TableColumn tableColumn55 = new TableSchema.TableColumn(table);
				tableColumn55.ColumnName = "ten_trangthai_noitru";
				tableColumn55.DataType = DbType.String;
				tableColumn55.MaxLength = 30;
				tableColumn55.AutoIncrement = false;
				tableColumn55.IsNullable = true;
				tableColumn55.IsPrimaryKey = false;
				tableColumn55.IsForeignKey = false;
				tableColumn55.IsReadOnly = false;
				table.Columns.Add(tableColumn55);
				TableSchema.TableColumn tableColumn56 = new TableSchema.TableColumn(table);
				tableColumn56.ColumnName = "ptram_bhyt";
				tableColumn56.DataType = DbType.Decimal;
				tableColumn56.MaxLength = 0;
				tableColumn56.AutoIncrement = false;
				tableColumn56.IsNullable = true;
				tableColumn56.IsPrimaryKey = false;
				tableColumn56.IsForeignKey = false;
				tableColumn56.IsReadOnly = false;
				table.Columns.Add(tableColumn56);
				TableSchema.TableColumn tableColumn57 = new TableSchema.TableColumn(table);
				tableColumn57.ColumnName = "Locked";
				tableColumn57.DataType = DbType.Byte;
				tableColumn57.MaxLength = 0;
				tableColumn57.AutoIncrement = false;
				tableColumn57.IsNullable = true;
				tableColumn57.IsPrimaryKey = false;
				tableColumn57.IsForeignKey = false;
				tableColumn57.IsReadOnly = false;
				table.Columns.Add(tableColumn57);
				TableSchema.TableColumn tableColumn58 = new TableSchema.TableColumn(table);
				tableColumn58.ColumnName = "CMT";
				tableColumn58.DataType = DbType.String;
				tableColumn58.MaxLength = 30;
				tableColumn58.AutoIncrement = false;
				tableColumn58.IsNullable = true;
				tableColumn58.IsPrimaryKey = false;
				tableColumn58.IsForeignKey = false;
				tableColumn58.IsReadOnly = false;
				table.Columns.Add(tableColumn58);
				TableSchema.TableColumn tableColumn59 = new TableSchema.TableColumn(table);
				tableColumn59.ColumnName = "stt_kham";
				tableColumn59.DataType = DbType.Int32;
				tableColumn59.MaxLength = 0;
				tableColumn59.AutoIncrement = false;
				tableColumn59.IsNullable = true;
				tableColumn59.IsPrimaryKey = false;
				tableColumn59.IsForeignKey = false;
				tableColumn59.IsReadOnly = false;
				table.Columns.Add(tableColumn59);
				TableSchema.TableColumn tableColumn60 = new TableSchema.TableColumn(table);
				tableColumn60.ColumnName = "luong_coban";
				tableColumn60.DataType = DbType.Currency;
				tableColumn60.MaxLength = 0;
				tableColumn60.AutoIncrement = false;
				tableColumn60.IsNullable = true;
				tableColumn60.IsPrimaryKey = false;
				tableColumn60.IsForeignKey = false;
				tableColumn60.IsReadOnly = false;
				table.Columns.Add(tableColumn60);
				TableSchema.TableColumn tableColumn61 = new TableSchema.TableColumn(table);
				tableColumn61.ColumnName = "trangthai_capcuu";
				tableColumn61.DataType = DbType.Int32;
				tableColumn61.MaxLength = 0;
				tableColumn61.AutoIncrement = false;
				tableColumn61.IsNullable = true;
				tableColumn61.IsPrimaryKey = false;
				tableColumn61.IsForeignKey = false;
				tableColumn61.IsReadOnly = false;
				table.Columns.Add(tableColumn61);
				TableSchema.TableColumn tableColumn62 = new TableSchema.TableColumn(table);
				tableColumn62.ColumnName = "trieu_chung";
				tableColumn62.DataType = DbType.String;
				tableColumn62.MaxLength = 255;
				tableColumn62.AutoIncrement = false;
				tableColumn62.IsNullable = true;
				tableColumn62.IsPrimaryKey = false;
				tableColumn62.IsForeignKey = false;
				tableColumn62.IsReadOnly = false;
				table.Columns.Add(tableColumn62);
				TableSchema.TableColumn tableColumn63 = new TableSchema.TableColumn(table);
				tableColumn63.ColumnName = "dung_tuyen";
				tableColumn63.DataType = DbType.Byte;
				tableColumn63.MaxLength = 0;
				tableColumn63.AutoIncrement = false;
				tableColumn63.IsNullable = true;
				tableColumn63.IsPrimaryKey = false;
				tableColumn63.IsForeignKey = false;
				tableColumn63.IsReadOnly = false;
				table.Columns.Add(tableColumn63);
				TableSchema.TableColumn tableColumn64 = new TableSchema.TableColumn(table);
				tableColumn64.ColumnName = "chan_doan";
				tableColumn64.DataType = DbType.String;
				tableColumn64.MaxLength = 500;
				tableColumn64.AutoIncrement = false;
				tableColumn64.IsNullable = true;
				tableColumn64.IsPrimaryKey = false;
				tableColumn64.IsForeignKey = false;
				tableColumn64.IsReadOnly = false;
				table.Columns.Add(tableColumn64);
				TableSchema.TableColumn tableColumn65 = new TableSchema.TableColumn(table);
				tableColumn65.ColumnName = "ket_luan";
				tableColumn65.DataType = DbType.String;
				tableColumn65.MaxLength = 500;
				tableColumn65.AutoIncrement = false;
				tableColumn65.IsNullable = true;
				tableColumn65.IsPrimaryKey = false;
				tableColumn65.IsForeignKey = false;
				tableColumn65.IsReadOnly = false;
				table.Columns.Add(tableColumn65);
				TableSchema.TableColumn tableColumn66 = new TableSchema.TableColumn(table);
				tableColumn66.ColumnName = "cach_tao";
				tableColumn66.DataType = DbType.Byte;
				tableColumn66.MaxLength = 0;
				tableColumn66.AutoIncrement = false;
				tableColumn66.IsNullable = true;
				tableColumn66.IsPrimaryKey = false;
				tableColumn66.IsForeignKey = false;
				tableColumn66.IsReadOnly = false;
				table.Columns.Add(tableColumn66);
				TableSchema.TableColumn tableColumn67 = new TableSchema.TableColumn(table);
				tableColumn67.ColumnName = "huong_dieutri";
				tableColumn67.DataType = DbType.String;
				tableColumn67.MaxLength = 500;
				tableColumn67.AutoIncrement = false;
				tableColumn67.IsNullable = true;
				tableColumn67.IsPrimaryKey = false;
				tableColumn67.IsForeignKey = false;
				tableColumn67.IsReadOnly = false;
				table.Columns.Add(tableColumn67);
				TableSchema.TableColumn tableColumn68 = new TableSchema.TableColumn(table);
				tableColumn68.ColumnName = "mabenh_chinh";
				tableColumn68.DataType = DbType.String;
				tableColumn68.MaxLength = 10;
				tableColumn68.AutoIncrement = false;
				tableColumn68.IsNullable = true;
				tableColumn68.IsPrimaryKey = false;
				tableColumn68.IsForeignKey = false;
				tableColumn68.IsReadOnly = false;
				table.Columns.Add(tableColumn68);
				TableSchema.TableColumn tableColumn69 = new TableSchema.TableColumn(table);
				tableColumn69.ColumnName = "mabenh_phu";
				tableColumn69.DataType = DbType.String;
				tableColumn69.MaxLength = 255;
				tableColumn69.AutoIncrement = false;
				tableColumn69.IsNullable = true;
				tableColumn69.IsPrimaryKey = false;
				tableColumn69.IsForeignKey = false;
				tableColumn69.IsReadOnly = false;
				table.Columns.Add(tableColumn69);
				TableSchema.TableColumn tableColumn70 = new TableSchema.TableColumn(table);
				tableColumn70.ColumnName = "hienthi_baocao";
				tableColumn70.DataType = DbType.Byte;
				tableColumn70.MaxLength = 0;
				tableColumn70.AutoIncrement = false;
				tableColumn70.IsNullable = true;
				tableColumn70.IsPrimaryKey = false;
				tableColumn70.IsForeignKey = false;
				tableColumn70.IsReadOnly = false;
				table.Columns.Add(tableColumn70);
				TableSchema.TableColumn tableColumn71 = new TableSchema.TableColumn(table);
				tableColumn71.ColumnName = "so_benh_an";
				tableColumn71.DataType = DbType.String;
				tableColumn71.MaxLength = 50;
				tableColumn71.AutoIncrement = false;
				tableColumn71.IsNullable = true;
				tableColumn71.IsPrimaryKey = false;
				tableColumn71.IsForeignKey = false;
				tableColumn71.IsReadOnly = false;
				table.Columns.Add(tableColumn71);
				TableSchema.TableColumn tableColumn72 = new TableSchema.TableColumn(table);
				tableColumn72.ColumnName = "songay_dieutri";
				tableColumn72.DataType = DbType.Int32;
				tableColumn72.MaxLength = 0;
				tableColumn72.AutoIncrement = false;
				tableColumn72.IsNullable = true;
				tableColumn72.IsPrimaryKey = false;
				tableColumn72.IsForeignKey = false;
				tableColumn72.IsReadOnly = false;
				table.Columns.Add(tableColumn72);
				TableSchema.TableColumn tableColumn73 = new TableSchema.TableColumn(table);
				tableColumn73.ColumnName = "ma_doituong_kcb";
				tableColumn73.DataType = DbType.String;
				tableColumn73.MaxLength = 10;
				tableColumn73.AutoIncrement = false;
				tableColumn73.IsNullable = true;
				tableColumn73.IsPrimaryKey = false;
				tableColumn73.IsForeignKey = false;
				tableColumn73.IsReadOnly = false;
				table.Columns.Add(tableColumn73);
				TableSchema.TableColumn tableColumn74 = new TableSchema.TableColumn(table);
				tableColumn74.ColumnName = "id_loaidoituong_kcb";
				tableColumn74.DataType = DbType.Byte;
				tableColumn74.MaxLength = 0;
				tableColumn74.AutoIncrement = false;
				tableColumn74.IsNullable = true;
				tableColumn74.IsPrimaryKey = false;
				tableColumn74.IsForeignKey = false;
				tableColumn74.IsReadOnly = false;
				table.Columns.Add(tableColumn74);
				TableSchema.TableColumn tableColumn75 = new TableSchema.TableColumn(table);
				tableColumn75.ColumnName = "id_khoatiepnhan";
				tableColumn75.DataType = DbType.Int16;
				tableColumn75.MaxLength = 0;
				tableColumn75.AutoIncrement = false;
				tableColumn75.IsNullable = true;
				tableColumn75.IsPrimaryKey = false;
				tableColumn75.IsForeignKey = false;
				tableColumn75.IsReadOnly = false;
				table.Columns.Add(tableColumn75);
				TableSchema.TableColumn tableColumn76 = new TableSchema.TableColumn(table);
				tableColumn76.ColumnName = "solan_kham";
				tableColumn76.DataType = DbType.Int16;
				tableColumn76.MaxLength = 0;
				tableColumn76.AutoIncrement = false;
				tableColumn76.IsNullable = true;
				tableColumn76.IsPrimaryKey = false;
				tableColumn76.IsForeignKey = false;
				tableColumn76.IsReadOnly = false;
				table.Columns.Add(tableColumn76);
				TableSchema.TableColumn tableColumn77 = new TableSchema.TableColumn(table);
				tableColumn77.ColumnName = "noitru";
				tableColumn77.DataType = DbType.Byte;
				tableColumn77.MaxLength = 0;
				tableColumn77.AutoIncrement = false;
				tableColumn77.IsNullable = true;
				tableColumn77.IsPrimaryKey = false;
				tableColumn77.IsForeignKey = false;
				tableColumn77.IsReadOnly = false;
				table.Columns.Add(tableColumn77);
				TableSchema.TableColumn tableColumn78 = new TableSchema.TableColumn(table);
				tableColumn78.ColumnName = "tuoithuc";
				tableColumn78.DataType = DbType.Int32;
				tableColumn78.MaxLength = 0;
				tableColumn78.AutoIncrement = false;
				tableColumn78.IsNullable = true;
				tableColumn78.IsPrimaryKey = false;
				tableColumn78.IsForeignKey = false;
				tableColumn78.IsReadOnly = false;
				table.Columns.Add(tableColumn78);
				TableSchema.TableColumn tableColumn79 = new TableSchema.TableColumn(table);
				tableColumn79.ColumnName = "kieu_kham";
				tableColumn79.DataType = DbType.String;
				tableColumn79.MaxLength = 20;
				tableColumn79.AutoIncrement = false;
				tableColumn79.IsNullable = true;
				tableColumn79.IsPrimaryKey = false;
				tableColumn79.IsForeignKey = false;
				tableColumn79.IsReadOnly = false;
				table.Columns.Add(tableColumn79);
				TableSchema.TableColumn tableColumn80 = new TableSchema.TableColumn(table);
				tableColumn80.ColumnName = "so_ravien";
				tableColumn80.DataType = DbType.String;
				tableColumn80.MaxLength = 50;
				tableColumn80.AutoIncrement = false;
				tableColumn80.IsNullable = true;
				tableColumn80.IsPrimaryKey = false;
				tableColumn80.IsForeignKey = false;
				tableColumn80.IsReadOnly = false;
				table.Columns.Add(tableColumn80);
				TableSchema.TableColumn tableColumn81 = new TableSchema.TableColumn(table);
				tableColumn81.ColumnName = "ma_khoa_thuchien";
				tableColumn81.DataType = DbType.String;
				tableColumn81.MaxLength = 10;
				tableColumn81.AutoIncrement = false;
				tableColumn81.IsNullable = true;
				tableColumn81.IsPrimaryKey = false;
				tableColumn81.IsForeignKey = false;
				tableColumn81.IsReadOnly = false;
				table.Columns.Add(tableColumn81);
				TableSchema.TableColumn tableColumn82 = new TableSchema.TableColumn(table);
				tableColumn82.ColumnName = "chandoan_chuyenden";
				tableColumn82.DataType = DbType.String;
				tableColumn82.MaxLength = 225;
				tableColumn82.AutoIncrement = false;
				tableColumn82.IsNullable = true;
				tableColumn82.IsPrimaryKey = false;
				tableColumn82.IsForeignKey = false;
				tableColumn82.IsReadOnly = false;
				table.Columns.Add(tableColumn82);
				TableSchema.TableColumn tableColumn83 = new TableSchema.TableColumn(table);
				tableColumn83.ColumnName = "chandoan_kemtheo";
				tableColumn83.DataType = DbType.String;
				tableColumn83.MaxLength = 255;
				tableColumn83.AutoIncrement = false;
				tableColumn83.IsNullable = true;
				tableColumn83.IsPrimaryKey = false;
				tableColumn83.IsForeignKey = false;
				tableColumn83.IsReadOnly = false;
				table.Columns.Add(tableColumn83);
				TableSchema.TableColumn tableColumn84 = new TableSchema.TableColumn(table);
				tableColumn84.ColumnName = "nguoi_ketthuc";
				tableColumn84.DataType = DbType.String;
				tableColumn84.MaxLength = 30;
				tableColumn84.AutoIncrement = false;
				tableColumn84.IsNullable = true;
				tableColumn84.IsPrimaryKey = false;
				tableColumn84.IsForeignKey = false;
				tableColumn84.IsReadOnly = false;
				table.Columns.Add(tableColumn84);
				TableSchema.TableColumn tableColumn85 = new TableSchema.TableColumn(table);
				tableColumn85.ColumnName = "ngay_ketthuc";
				tableColumn85.DataType = DbType.DateTime;
				tableColumn85.MaxLength = 0;
				tableColumn85.AutoIncrement = false;
				tableColumn85.IsNullable = true;
				tableColumn85.IsPrimaryKey = false;
				tableColumn85.IsForeignKey = false;
				tableColumn85.IsReadOnly = false;
				table.Columns.Add(tableColumn85);
				TableSchema.TableColumn tableColumn86 = new TableSchema.TableColumn(table);
				tableColumn86.ColumnName = "Lydo_ketthuc";
				tableColumn86.DataType = DbType.String;
				tableColumn86.MaxLength = 50;
				tableColumn86.AutoIncrement = false;
				tableColumn86.IsNullable = true;
				tableColumn86.IsPrimaryKey = false;
				tableColumn86.IsForeignKey = false;
				tableColumn86.IsReadOnly = false;
				table.Columns.Add(tableColumn86);
				TableSchema.TableColumn tableColumn87 = new TableSchema.TableColumn(table);
				tableColumn87.ColumnName = "id_nhapvien";
				tableColumn87.DataType = DbType.Int64;
				tableColumn87.MaxLength = 0;
				tableColumn87.AutoIncrement = false;
				tableColumn87.IsNullable = true;
				tableColumn87.IsPrimaryKey = false;
				tableColumn87.IsForeignKey = false;
				tableColumn87.IsReadOnly = false;
				table.Columns.Add(tableColumn87);
				TableSchema.TableColumn tableColumn88 = new TableSchema.TableColumn(table);
				tableColumn88.ColumnName = "id_ravien";
				tableColumn88.DataType = DbType.Int64;
				tableColumn88.MaxLength = 0;
				tableColumn88.AutoIncrement = false;
				tableColumn88.IsNullable = true;
				tableColumn88.IsPrimaryKey = false;
				tableColumn88.IsForeignKey = false;
				tableColumn88.IsReadOnly = false;
				table.Columns.Add(tableColumn88);
				TableSchema.TableColumn tableColumn89 = new TableSchema.TableColumn(table);
				tableColumn89.ColumnName = "id_bacsi_chuyenvien";
				tableColumn89.DataType = DbType.Int16;
				tableColumn89.MaxLength = 0;
				tableColumn89.AutoIncrement = false;
				tableColumn89.IsNullable = true;
				tableColumn89.IsPrimaryKey = false;
				tableColumn89.IsForeignKey = false;
				tableColumn89.IsReadOnly = false;
				table.Columns.Add(tableColumn89);
				TableSchema.TableColumn tableColumn90 = new TableSchema.TableColumn(table);
				tableColumn90.ColumnName = "ngay_ravien";
				tableColumn90.DataType = DbType.DateTime;
				tableColumn90.MaxLength = 0;
				tableColumn90.AutoIncrement = false;
				tableColumn90.IsNullable = true;
				tableColumn90.IsPrimaryKey = false;
				tableColumn90.IsForeignKey = false;
				tableColumn90.IsReadOnly = false;
				table.Columns.Add(tableColumn90);
				TableSchema.TableColumn tableColumn91 = new TableSchema.TableColumn(table);
				tableColumn91.ColumnName = "ten_bacsi_chuyenvien";
				tableColumn91.DataType = DbType.String;
				tableColumn91.MaxLength = 100;
				tableColumn91.AutoIncrement = false;
				tableColumn91.IsNullable = false;
				tableColumn91.IsPrimaryKey = false;
				tableColumn91.IsForeignKey = false;
				tableColumn91.IsReadOnly = false;
				table.Columns.Add(tableColumn91);
				TableSchema.TableColumn tableColumn92 = new TableSchema.TableColumn(table);
				tableColumn92.ColumnName = "trangthai_ngoaitru";
				tableColumn92.DataType = DbType.Byte;
				tableColumn92.MaxLength = 0;
				tableColumn92.AutoIncrement = false;
				tableColumn92.IsNullable = true;
				tableColumn92.IsPrimaryKey = false;
				tableColumn92.IsForeignKey = false;
				tableColumn92.IsReadOnly = false;
				table.Columns.Add(tableColumn92);
				TableSchema.TableColumn tableColumn93 = new TableSchema.TableColumn(table);
				tableColumn93.ColumnName = "giay_bhyt";
				tableColumn93.DataType = DbType.Byte;
				tableColumn93.MaxLength = 0;
				tableColumn93.AutoIncrement = false;
				tableColumn93.IsNullable = true;
				tableColumn93.IsPrimaryKey = false;
				tableColumn93.IsForeignKey = false;
				tableColumn93.IsReadOnly = false;
				table.Columns.Add(tableColumn93);
				TableSchema.TableColumn tableColumn94 = new TableSchema.TableColumn(table);
				tableColumn94.ColumnName = "madtuong_sinhsong";
				tableColumn94.DataType = DbType.String;
				tableColumn94.MaxLength = 10;
				tableColumn94.AutoIncrement = false;
				tableColumn94.IsNullable = true;
				tableColumn94.IsPrimaryKey = false;
				tableColumn94.IsForeignKey = false;
				tableColumn94.IsReadOnly = false;
				table.Columns.Add(tableColumn94);
				TableSchema.TableColumn tableColumn95 = new TableSchema.TableColumn(table);
				tableColumn95.ColumnName = "ngay_du5nam";
				tableColumn95.DataType = DbType.DateTime;
				tableColumn95.MaxLength = 0;
				tableColumn95.AutoIncrement = false;
				tableColumn95.IsNullable = true;
				tableColumn95.IsPrimaryKey = false;
				tableColumn95.IsForeignKey = false;
				tableColumn95.IsReadOnly = false;
				table.Columns.Add(tableColumn95);
				TableSchema.TableColumn tableColumn96 = new TableSchema.TableColumn(table);
				tableColumn96.ColumnName = "dia_chi";
				tableColumn96.DataType = DbType.String;
				tableColumn96.MaxLength = 255;
				tableColumn96.AutoIncrement = false;
				tableColumn96.IsNullable = true;
				tableColumn96.IsPrimaryKey = false;
				tableColumn96.IsForeignKey = false;
				tableColumn96.IsReadOnly = false;
				table.Columns.Add(tableColumn96);
				TableSchema.TableColumn tableColumn97 = new TableSchema.TableColumn(table);
				tableColumn97.ColumnName = "diachi_bhyt";
				tableColumn97.DataType = DbType.String;
				tableColumn97.MaxLength = 255;
				tableColumn97.AutoIncrement = false;
				tableColumn97.IsNullable = true;
				tableColumn97.IsPrimaryKey = false;
				tableColumn97.IsForeignKey = false;
				tableColumn97.IsReadOnly = false;
				table.Columns.Add(tableColumn97);
				TableSchema.TableColumn tableColumn98 = new TableSchema.TableColumn(table);
				tableColumn98.ColumnName = "id_buong";
				tableColumn98.DataType = DbType.Int16;
				tableColumn98.MaxLength = 0;
				tableColumn98.AutoIncrement = false;
				tableColumn98.IsNullable = true;
				tableColumn98.IsPrimaryKey = false;
				tableColumn98.IsForeignKey = false;
				tableColumn98.IsReadOnly = false;
				table.Columns.Add(tableColumn98);
				TableSchema.TableColumn tableColumn99 = new TableSchema.TableColumn(table);
				tableColumn99.ColumnName = "id_giuong";
				tableColumn99.DataType = DbType.Int16;
				tableColumn99.MaxLength = 0;
				tableColumn99.AutoIncrement = false;
				tableColumn99.IsNullable = true;
				tableColumn99.IsPrimaryKey = false;
				tableColumn99.IsForeignKey = false;
				tableColumn99.IsReadOnly = false;
				table.Columns.Add(tableColumn99);
				TableSchema.TableColumn tableColumn100 = new TableSchema.TableColumn(table);
				tableColumn100.ColumnName = "ngaytao_luotkham";
				tableColumn100.DataType = DbType.DateTime;
				tableColumn100.MaxLength = 0;
				tableColumn100.AutoIncrement = false;
				tableColumn100.IsNullable = true;
				tableColumn100.IsPrimaryKey = false;
				tableColumn100.IsForeignKey = false;
				tableColumn100.IsReadOnly = false;
				table.Columns.Add(tableColumn100);
				TableSchema.TableColumn tableColumn101 = new TableSchema.TableColumn(table);
				tableColumn101.ColumnName = "nguoitao_luotkham";
				tableColumn101.DataType = DbType.String;
				tableColumn101.MaxLength = 30;
				tableColumn101.AutoIncrement = false;
				tableColumn101.IsNullable = true;
				tableColumn101.IsPrimaryKey = false;
				tableColumn101.IsForeignKey = false;
				tableColumn101.IsReadOnly = false;
				table.Columns.Add(tableColumn101);
				TableSchema.TableColumn tableColumn102 = new TableSchema.TableColumn(table);
				tableColumn102.ColumnName = "ngaysua_luotkham";
				tableColumn102.DataType = DbType.DateTime;
				tableColumn102.MaxLength = 0;
				tableColumn102.AutoIncrement = false;
				tableColumn102.IsNullable = true;
				tableColumn102.IsPrimaryKey = false;
				tableColumn102.IsForeignKey = false;
				tableColumn102.IsReadOnly = false;
				table.Columns.Add(tableColumn102);
				TableSchema.TableColumn tableColumn103 = new TableSchema.TableColumn(table);
				tableColumn103.ColumnName = "nguoisua_luotkham";
				tableColumn103.DataType = DbType.String;
				tableColumn103.MaxLength = 30;
				tableColumn103.AutoIncrement = false;
				tableColumn103.IsNullable = true;
				tableColumn103.IsPrimaryKey = false;
				tableColumn103.IsForeignKey = false;
				tableColumn103.IsReadOnly = false;
				table.Columns.Add(tableColumn103);
				TableSchema.TableColumn tableColumn104 = new TableSchema.TableColumn(table);
				tableColumn104.ColumnName = "mota_them";
				tableColumn104.DataType = DbType.String;
				tableColumn104.MaxLength = 255;
				tableColumn104.AutoIncrement = false;
				tableColumn104.IsNullable = true;
				tableColumn104.IsPrimaryKey = false;
				tableColumn104.IsForeignKey = false;
				tableColumn104.IsReadOnly = false;
				table.Columns.Add(tableColumn104);
				TableSchema.TableColumn tableColumn105 = new TableSchema.TableColumn(table);
				tableColumn105.ColumnName = "kieu_benhnhan";
				tableColumn105.DataType = DbType.Byte;
				tableColumn105.MaxLength = 0;
				tableColumn105.AutoIncrement = false;
				tableColumn105.IsNullable = true;
				tableColumn105.IsPrimaryKey = false;
				tableColumn105.IsForeignKey = false;
				tableColumn105.IsReadOnly = false;
				table.Columns.Add(tableColumn105);
				TableSchema.TableColumn tableColumn106 = new TableSchema.TableColumn(table);
				tableColumn106.ColumnName = "ten_doituong_kcb";
				tableColumn106.DataType = DbType.String;
				tableColumn106.MaxLength = 100;
				tableColumn106.AutoIncrement = false;
				tableColumn106.IsNullable = true;
				tableColumn106.IsPrimaryKey = false;
				tableColumn106.IsForeignKey = false;
				tableColumn106.IsReadOnly = false;
				table.Columns.Add(tableColumn106);
				TableSchema.TableColumn tableColumn107 = new TableSchema.TableColumn(table);
				tableColumn107.ColumnName = "mota_nhapvien";
				tableColumn107.DataType = DbType.String;
				tableColumn107.MaxLength = 255;
				tableColumn107.AutoIncrement = false;
				tableColumn107.IsNullable = true;
				tableColumn107.IsPrimaryKey = false;
				tableColumn107.IsForeignKey = false;
				tableColumn107.IsReadOnly = false;
				table.Columns.Add(tableColumn107);
				TableSchema.TableColumn tableColumn108 = new TableSchema.TableColumn(table);
				tableColumn108.ColumnName = "ngay_nhapvien";
				tableColumn108.DataType = DbType.DateTime;
				tableColumn108.MaxLength = 0;
				tableColumn108.AutoIncrement = false;
				tableColumn108.IsNullable = true;
				tableColumn108.IsPrimaryKey = false;
				tableColumn108.IsForeignKey = false;
				tableColumn108.IsReadOnly = false;
				table.Columns.Add(tableColumn108);
				TableSchema.TableColumn tableColumn109 = new TableSchema.TableColumn(table);
				tableColumn109.ColumnName = "sngay_nhapvien";
				tableColumn109.DataType = DbType.String;
				tableColumn109.MaxLength = 10;
				tableColumn109.AutoIncrement = false;
				tableColumn109.IsNullable = true;
				tableColumn109.IsPrimaryKey = false;
				tableColumn109.IsForeignKey = false;
				tableColumn109.IsReadOnly = false;
				table.Columns.Add(tableColumn109);
				TableSchema.TableColumn tableColumn110 = new TableSchema.TableColumn(table);
				tableColumn110.ColumnName = "id_khoanoitru";
				tableColumn110.DataType = DbType.Int16;
				tableColumn110.MaxLength = 0;
				tableColumn110.AutoIncrement = false;
				tableColumn110.IsNullable = true;
				tableColumn110.IsPrimaryKey = false;
				tableColumn110.IsForeignKey = false;
				tableColumn110.IsReadOnly = false;
				table.Columns.Add(tableColumn110);
				TableSchema.TableColumn tableColumn111 = new TableSchema.TableColumn(table);
				tableColumn111.ColumnName = "ten_noichuyenden";
				tableColumn111.DataType = DbType.String;
				tableColumn111.MaxLength = 200;
				tableColumn111.AutoIncrement = false;
				tableColumn111.IsNullable = false;
				tableColumn111.IsPrimaryKey = false;
				tableColumn111.IsForeignKey = false;
				tableColumn111.IsReadOnly = false;
				table.Columns.Add(tableColumn111);
				TableSchema.TableColumn tableColumn112 = new TableSchema.TableColumn(table);
				tableColumn112.ColumnName = "ten_noichuyendi";
				tableColumn112.DataType = DbType.String;
				tableColumn112.MaxLength = 200;
				tableColumn112.AutoIncrement = false;
				tableColumn112.IsNullable = false;
				tableColumn112.IsPrimaryKey = false;
				tableColumn112.IsForeignKey = false;
				tableColumn112.IsReadOnly = false;
				table.Columns.Add(tableColumn112);
				TableSchema.TableColumn tableColumn113 = new TableSchema.TableColumn(table);
				tableColumn113.ColumnName = "ten_khoanoitru";
				tableColumn113.DataType = DbType.String;
				tableColumn113.MaxLength = 100;
				tableColumn113.AutoIncrement = false;
				tableColumn113.IsNullable = false;
				tableColumn113.IsPrimaryKey = false;
				tableColumn113.IsForeignKey = false;
				tableColumn113.IsReadOnly = false;
				table.Columns.Add(tableColumn113);
				TableSchema.TableColumn tableColumn114 = new TableSchema.TableColumn(table);
				tableColumn114.ColumnName = "ten_buong";
				tableColumn114.DataType = DbType.String;
				tableColumn114.MaxLength = 50;
				tableColumn114.AutoIncrement = false;
				tableColumn114.IsNullable = false;
				tableColumn114.IsPrimaryKey = false;
				tableColumn114.IsForeignKey = false;
				tableColumn114.IsReadOnly = false;
				table.Columns.Add(tableColumn114);
				TableSchema.TableColumn tableColumn115 = new TableSchema.TableColumn(table);
				tableColumn115.ColumnName = "ten_giuong";
				tableColumn115.DataType = DbType.String;
				tableColumn115.MaxLength = 50;
				tableColumn115.AutoIncrement = false;
				tableColumn115.IsNullable = false;
				tableColumn115.IsPrimaryKey = false;
				tableColumn115.IsForeignKey = false;
				tableColumn115.IsReadOnly = false;
				table.Columns.Add(tableColumn115);
				TableSchema.TableColumn tableColumn116 = new TableSchema.TableColumn(table);
				tableColumn116.ColumnName = "ten_kcbbd";
				tableColumn116.DataType = DbType.String;
				tableColumn116.MaxLength = 254;
				tableColumn116.AutoIncrement = false;
				tableColumn116.IsNullable = true;
				tableColumn116.IsPrimaryKey = false;
				tableColumn116.IsForeignKey = false;
				tableColumn116.IsReadOnly = false;
				table.Columns.Add(tableColumn116);
				TableSchema.TableColumn tableColumn117 = new TableSchema.TableColumn(table);
				tableColumn117.ColumnName = "STT";
				tableColumn117.DataType = DbType.Int64;
				tableColumn117.MaxLength = 0;
				tableColumn117.AutoIncrement = false;
				tableColumn117.IsNullable = true;
				tableColumn117.IsPrimaryKey = false;
				tableColumn117.IsForeignKey = false;
				tableColumn117.IsReadOnly = false;
				table.Columns.Add(tableColumn117);
				RecordBase<VKcbLuotkham>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("v_kcb_luotkham", table);
			}
		}

		// Token: 0x060057D3 RID: 22483 RVA: 0x00162B68 File Offset: 0x00160D68
		public static Query CreateQuery()
		{
			return new Query(VKcbLuotkham.Schema);
		}

		// Token: 0x060057D4 RID: 22484 RVA: 0x00162B84 File Offset: 0x00160D84
		public VKcbLuotkham()
		{
			VKcbLuotkham.SetSQLProps();
			this.SetDefaults();
			base.MarkNew();
		}

		// Token: 0x060057D5 RID: 22485 RVA: 0x00162BA4 File Offset: 0x00160DA4
		public VKcbLuotkham(bool useDatabaseDefaults)
		{
			VKcbLuotkham.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060057D6 RID: 22486 RVA: 0x00162BD8 File Offset: 0x00160DD8
		public VKcbLuotkham(object keyID)
		{
			VKcbLuotkham.SetSQLProps();
			base.LoadByKey(keyID);
		}

		// Token: 0x060057D7 RID: 22487 RVA: 0x00162BF1 File Offset: 0x00160DF1
		public VKcbLuotkham(string columnName, object columnValue)
		{
			VKcbLuotkham.SetSQLProps();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x17001E57 RID: 7767
		// (get) Token: 0x060057D8 RID: 22488 RVA: 0x00162C0C File Offset: 0x00160E0C
		// (set) Token: 0x060057D9 RID: 22489 RVA: 0x00162C29 File Offset: 0x00160E29
		[XmlAttribute("IdBenhnhan")]
		[Bindable(true)]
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

		// Token: 0x17001E58 RID: 7768
		// (get) Token: 0x060057DA RID: 22490 RVA: 0x00162C40 File Offset: 0x00160E40
		// (set) Token: 0x060057DB RID: 22491 RVA: 0x00162C5D File Offset: 0x00160E5D
		[Bindable(true)]
		[XmlAttribute("TenBenhnhan")]
		public string TenBenhnhan
		{
			get
			{
				return this.GetColumnValue<string>("ten_benhnhan");
			}
			set
			{
				base.SetColumnValue("ten_benhnhan", value);
			}
		}

		// Token: 0x17001E59 RID: 7769
		// (get) Token: 0x060057DC RID: 22492 RVA: 0x00162C70 File Offset: 0x00160E70
		// (set) Token: 0x060057DD RID: 22493 RVA: 0x00162C8D File Offset: 0x00160E8D
		[XmlAttribute("MaTinhThanhpho")]
		[Bindable(true)]
		public string MaTinhThanhpho
		{
			get
			{
				return this.GetColumnValue<string>("ma_tinh_thanhpho");
			}
			set
			{
				base.SetColumnValue("ma_tinh_thanhpho", value);
			}
		}

		// Token: 0x17001E5A RID: 7770
		// (get) Token: 0x060057DE RID: 22494 RVA: 0x00162CA0 File Offset: 0x00160EA0
		// (set) Token: 0x060057DF RID: 22495 RVA: 0x00162CBD File Offset: 0x00160EBD
		[XmlAttribute("MaQuanhuyen")]
		[Bindable(true)]
		public string MaQuanhuyen
		{
			get
			{
				return this.GetColumnValue<string>("ma_quanhuyen");
			}
			set
			{
				base.SetColumnValue("ma_quanhuyen", value);
			}
		}

		// Token: 0x17001E5B RID: 7771
		// (get) Token: 0x060057E0 RID: 22496 RVA: 0x00162CD0 File Offset: 0x00160ED0
		// (set) Token: 0x060057E1 RID: 22497 RVA: 0x00162CED File Offset: 0x00160EED
		[Bindable(true)]
		[XmlAttribute("NgaySinh")]
		public DateTime? NgaySinh
		{
			get
			{
				return this.GetColumnValue<DateTime?>("ngay_sinh");
			}
			set
			{
				base.SetColumnValue("ngay_sinh", value);
			}
		}

		// Token: 0x17001E5C RID: 7772
		// (get) Token: 0x060057E2 RID: 22498 RVA: 0x00162D04 File Offset: 0x00160F04
		// (set) Token: 0x060057E3 RID: 22499 RVA: 0x00162D21 File Offset: 0x00160F21
		[XmlAttribute("NamSinh")]
		[Bindable(true)]
		public short? NamSinh
		{
			get
			{
				return this.GetColumnValue<short?>("nam_sinh");
			}
			set
			{
				base.SetColumnValue("nam_sinh", value);
			}
		}

		// Token: 0x17001E5D RID: 7773
		// (get) Token: 0x060057E4 RID: 22500 RVA: 0x00162D38 File Offset: 0x00160F38
		// (set) Token: 0x060057E5 RID: 22501 RVA: 0x00162D55 File Offset: 0x00160F55
		[Bindable(true)]
		[XmlAttribute("SngaySinh")]
		public string SngaySinh
		{
			get
			{
				return this.GetColumnValue<string>("sngay_sinh");
			}
			set
			{
				base.SetColumnValue("sngay_sinh", value);
			}
		}

		// Token: 0x17001E5E RID: 7774
		// (get) Token: 0x060057E6 RID: 22502 RVA: 0x00162D68 File Offset: 0x00160F68
		// (set) Token: 0x060057E7 RID: 22503 RVA: 0x00162D85 File Offset: 0x00160F85
		[XmlAttribute("Tuoi")]
		[Bindable(true)]
		public int? Tuoi
		{
			get
			{
				return this.GetColumnValue<int?>("tuoi");
			}
			set
			{
				base.SetColumnValue("tuoi", value);
			}
		}

		// Token: 0x17001E5F RID: 7775
		// (get) Token: 0x060057E8 RID: 22504 RVA: 0x00162D9C File Offset: 0x00160F9C
		// (set) Token: 0x060057E9 RID: 22505 RVA: 0x00162DB9 File Offset: 0x00160FB9
		[Bindable(true)]
		[XmlAttribute("LoaiTuoi")]
		public byte? LoaiTuoi
		{
			get
			{
				return this.GetColumnValue<byte?>("loai_tuoi");
			}
			set
			{
				base.SetColumnValue("loai_tuoi", value);
			}
		}

		// Token: 0x17001E60 RID: 7776
		// (get) Token: 0x060057EA RID: 22506 RVA: 0x00162DD0 File Offset: 0x00160FD0
		// (set) Token: 0x060057EB RID: 22507 RVA: 0x00162DED File Offset: 0x00160FED
		[Bindable(true)]
		[XmlAttribute("SoTiemchungQg")]
		public string SoTiemchungQg
		{
			get
			{
				return this.GetColumnValue<string>("so_tiemchung_QG");
			}
			set
			{
				base.SetColumnValue("so_tiemchung_QG", value);
			}
		}

		// Token: 0x17001E61 RID: 7777
		// (get) Token: 0x060057EC RID: 22508 RVA: 0x00162E00 File Offset: 0x00161000
		// (set) Token: 0x060057ED RID: 22509 RVA: 0x00162E1D File Offset: 0x0016101D
		[XmlAttribute("IdGioitinh")]
		[Bindable(true)]
		public byte? IdGioitinh
		{
			get
			{
				return this.GetColumnValue<byte?>("id_gioitinh");
			}
			set
			{
				base.SetColumnValue("id_gioitinh", value);
			}
		}

		// Token: 0x17001E62 RID: 7778
		// (get) Token: 0x060057EE RID: 22510 RVA: 0x00162E34 File Offset: 0x00161034
		// (set) Token: 0x060057EF RID: 22511 RVA: 0x00162E51 File Offset: 0x00161051
		[Bindable(true)]
		[XmlAttribute("GioiTinh")]
		public string GioiTinh
		{
			get
			{
				return this.GetColumnValue<string>("gioi_tinh");
			}
			set
			{
				base.SetColumnValue("gioi_tinh", value);
			}
		}

		// Token: 0x17001E63 RID: 7779
		// (get) Token: 0x060057F0 RID: 22512 RVA: 0x00162E64 File Offset: 0x00161064
		// (set) Token: 0x060057F1 RID: 22513 RVA: 0x00162E81 File Offset: 0x00161081
		[XmlAttribute("NgheNghiep")]
		[Bindable(true)]
		public string NgheNghiep
		{
			get
			{
				return this.GetColumnValue<string>("nghe_nghiep");
			}
			set
			{
				base.SetColumnValue("nghe_nghiep", value);
			}
		}

		// Token: 0x17001E64 RID: 7780
		// (get) Token: 0x060057F2 RID: 22514 RVA: 0x00162E94 File Offset: 0x00161094
		// (set) Token: 0x060057F3 RID: 22515 RVA: 0x00162EB1 File Offset: 0x001610B1
		[Bindable(true)]
		[XmlAttribute("CoQuan")]
		public string CoQuan
		{
			get
			{
				return this.GetColumnValue<string>("co_quan");
			}
			set
			{
				base.SetColumnValue("co_quan", value);
			}
		}

		// Token: 0x17001E65 RID: 7781
		// (get) Token: 0x060057F4 RID: 22516 RVA: 0x00162EC4 File Offset: 0x001610C4
		// (set) Token: 0x060057F5 RID: 22517 RVA: 0x00162EE1 File Offset: 0x001610E1
		[XmlAttribute("MaQuocgia")]
		[Bindable(true)]
		public short? MaQuocgia
		{
			get
			{
				return this.GetColumnValue<short?>("ma_quocgia");
			}
			set
			{
				base.SetColumnValue("ma_quocgia", value);
			}
		}

		// Token: 0x17001E66 RID: 7782
		// (get) Token: 0x060057F6 RID: 22518 RVA: 0x00162EF8 File Offset: 0x001610F8
		// (set) Token: 0x060057F7 RID: 22519 RVA: 0x00162F15 File Offset: 0x00161115
		[Bindable(true)]
		[XmlAttribute("DienThoai")]
		public string DienThoai
		{
			get
			{
				return this.GetColumnValue<string>("dien_thoai");
			}
			set
			{
				base.SetColumnValue("dien_thoai", value);
			}
		}

		// Token: 0x17001E67 RID: 7783
		// (get) Token: 0x060057F8 RID: 22520 RVA: 0x00162F28 File Offset: 0x00161128
		// (set) Token: 0x060057F9 RID: 22521 RVA: 0x00162F45 File Offset: 0x00161145
		[XmlAttribute("Email")]
		[Bindable(true)]
		public string Email
		{
			get
			{
				return this.GetColumnValue<string>("email");
			}
			set
			{
				base.SetColumnValue("email", value);
			}
		}

		// Token: 0x17001E68 RID: 7784
		// (get) Token: 0x060057FA RID: 22522 RVA: 0x00162F58 File Offset: 0x00161158
		// (set) Token: 0x060057FB RID: 22523 RVA: 0x00162F75 File Offset: 0x00161175
		[XmlAttribute("NgayTiepdonLandau")]
		[Bindable(true)]
		public DateTime NgayTiepdonLandau
		{
			get
			{
				return this.GetColumnValue<DateTime>("ngay_tiepdon_landau");
			}
			set
			{
				base.SetColumnValue("ngay_tiepdon_landau", value);
			}
		}

		// Token: 0x17001E69 RID: 7785
		// (get) Token: 0x060057FC RID: 22524 RVA: 0x00162F8C File Offset: 0x0016118C
		// (set) Token: 0x060057FD RID: 22525 RVA: 0x00162FA9 File Offset: 0x001611A9
		[Bindable(true)]
		[XmlAttribute("NguoiTiepdonLandau")]
		public string NguoiTiepdonLandau
		{
			get
			{
				return this.GetColumnValue<string>("nguoi_tiepdon_landau");
			}
			set
			{
				base.SetColumnValue("nguoi_tiepdon_landau", value);
			}
		}

		// Token: 0x17001E6A RID: 7786
		// (get) Token: 0x060057FE RID: 22526 RVA: 0x00162FBC File Offset: 0x001611BC
		// (set) Token: 0x060057FF RID: 22527 RVA: 0x00162FD9 File Offset: 0x001611D9
		[Bindable(true)]
		[XmlAttribute("DanToc")]
		public string DanToc
		{
			get
			{
				return this.GetColumnValue<string>("dan_toc");
			}
			set
			{
				base.SetColumnValue("dan_toc", value);
			}
		}

		// Token: 0x17001E6B RID: 7787
		// (get) Token: 0x06005800 RID: 22528 RVA: 0x00162FEC File Offset: 0x001611EC
		// (set) Token: 0x06005801 RID: 22529 RVA: 0x00163009 File Offset: 0x00161209
		[Bindable(true)]
		[XmlAttribute("TonGiao")]
		public string TonGiao
		{
			get
			{
				return this.GetColumnValue<string>("ton_giao");
			}
			set
			{
				base.SetColumnValue("ton_giao", value);
			}
		}

		// Token: 0x17001E6C RID: 7788
		// (get) Token: 0x06005802 RID: 22530 RVA: 0x0016301C File Offset: 0x0016121C
		// (set) Token: 0x06005803 RID: 22531 RVA: 0x00163039 File Offset: 0x00161239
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

		// Token: 0x17001E6D RID: 7789
		// (get) Token: 0x06005804 RID: 22532 RVA: 0x00163050 File Offset: 0x00161250
		// (set) Token: 0x06005805 RID: 22533 RVA: 0x0016306D File Offset: 0x0016126D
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

		// Token: 0x17001E6E RID: 7790
		// (get) Token: 0x06005806 RID: 22534 RVA: 0x00163084 File Offset: 0x00161284
		// (set) Token: 0x06005807 RID: 22535 RVA: 0x001630A1 File Offset: 0x001612A1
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

		// Token: 0x17001E6F RID: 7791
		// (get) Token: 0x06005808 RID: 22536 RVA: 0x001630B4 File Offset: 0x001612B4
		// (set) Token: 0x06005809 RID: 22537 RVA: 0x001630D1 File Offset: 0x001612D1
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

		// Token: 0x17001E70 RID: 7792
		// (get) Token: 0x0600580A RID: 22538 RVA: 0x001630E4 File Offset: 0x001612E4
		// (set) Token: 0x0600580B RID: 22539 RVA: 0x00163101 File Offset: 0x00161301
		[Bindable(true)]
		[XmlAttribute("MaLuotkham")]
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

		// Token: 0x17001E71 RID: 7793
		// (get) Token: 0x0600580C RID: 22540 RVA: 0x00163114 File Offset: 0x00161314
		// (set) Token: 0x0600580D RID: 22541 RVA: 0x00163131 File Offset: 0x00161331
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

		// Token: 0x17001E72 RID: 7794
		// (get) Token: 0x0600580E RID: 22542 RVA: 0x00163148 File Offset: 0x00161348
		// (set) Token: 0x0600580F RID: 22543 RVA: 0x00163165 File Offset: 0x00161365
		[Bindable(true)]
		[XmlAttribute("TthaiChuyenden")]
		public byte? TthaiChuyenden
		{
			get
			{
				return this.GetColumnValue<byte?>("tthai_chuyenden");
			}
			set
			{
				base.SetColumnValue("tthai_chuyenden", value);
			}
		}

		// Token: 0x17001E73 RID: 7795
		// (get) Token: 0x06005810 RID: 22544 RVA: 0x0016317C File Offset: 0x0016137C
		// (set) Token: 0x06005811 RID: 22545 RVA: 0x00163199 File Offset: 0x00161399
		[Bindable(true)]
		[XmlAttribute("TthaiChuyendi")]
		public byte? TthaiChuyendi
		{
			get
			{
				return this.GetColumnValue<byte?>("tthai_chuyendi");
			}
			set
			{
				base.SetColumnValue("tthai_chuyendi", value);
			}
		}

		// Token: 0x17001E74 RID: 7796
		// (get) Token: 0x06005812 RID: 22546 RVA: 0x001631B0 File Offset: 0x001613B0
		// (set) Token: 0x06005813 RID: 22547 RVA: 0x001631CD File Offset: 0x001613CD
		[XmlAttribute("IdBenhvienDen")]
		[Bindable(true)]
		public short? IdBenhvienDen
		{
			get
			{
				return this.GetColumnValue<short?>("id_benhvien_den");
			}
			set
			{
				base.SetColumnValue("id_benhvien_den", value);
			}
		}

		// Token: 0x17001E75 RID: 7797
		// (get) Token: 0x06005814 RID: 22548 RVA: 0x001631E4 File Offset: 0x001613E4
		// (set) Token: 0x06005815 RID: 22549 RVA: 0x00163201 File Offset: 0x00161401
		[XmlAttribute("IdBenhvienDi")]
		[Bindable(true)]
		public short? IdBenhvienDi
		{
			get
			{
				return this.GetColumnValue<short?>("id_benhvien_di");
			}
			set
			{
				base.SetColumnValue("id_benhvien_di", value);
			}
		}

		// Token: 0x17001E76 RID: 7798
		// (get) Token: 0x06005816 RID: 22550 RVA: 0x00163218 File Offset: 0x00161418
		// (set) Token: 0x06005817 RID: 22551 RVA: 0x00163235 File Offset: 0x00161435
		[Bindable(true)]
		[XmlAttribute("NguoiLienhe")]
		public string NguoiLienhe
		{
			get
			{
				return this.GetColumnValue<string>("nguoi_lienhe");
			}
			set
			{
				base.SetColumnValue("nguoi_lienhe", value);
			}
		}

		// Token: 0x17001E77 RID: 7799
		// (get) Token: 0x06005818 RID: 22552 RVA: 0x00163248 File Offset: 0x00161448
		// (set) Token: 0x06005819 RID: 22553 RVA: 0x00163265 File Offset: 0x00161465
		[XmlAttribute("DienthoaiLienhe")]
		[Bindable(true)]
		public string DienthoaiLienhe
		{
			get
			{
				return this.GetColumnValue<string>("dienthoai_lienhe");
			}
			set
			{
				base.SetColumnValue("dienthoai_lienhe", value);
			}
		}

		// Token: 0x17001E78 RID: 7800
		// (get) Token: 0x0600581A RID: 22554 RVA: 0x00163278 File Offset: 0x00161478
		// (set) Token: 0x0600581B RID: 22555 RVA: 0x00163295 File Offset: 0x00161495
		[XmlAttribute("DiachiLienhe")]
		[Bindable(true)]
		public string DiachiLienhe
		{
			get
			{
				return this.GetColumnValue<string>("diachi_lienhe");
			}
			set
			{
				base.SetColumnValue("diachi_lienhe", value);
			}
		}

		// Token: 0x17001E79 RID: 7801
		// (get) Token: 0x0600581C RID: 22556 RVA: 0x001632A8 File Offset: 0x001614A8
		// (set) Token: 0x0600581D RID: 22557 RVA: 0x001632C5 File Offset: 0x001614C5
		[XmlAttribute("Fax")]
		[Bindable(true)]
		public string Fax
		{
			get
			{
				return this.GetColumnValue<string>("fax");
			}
			set
			{
				base.SetColumnValue("fax", value);
			}
		}

		// Token: 0x17001E7A RID: 7802
		// (get) Token: 0x0600581E RID: 22558 RVA: 0x001632D8 File Offset: 0x001614D8
		// (set) Token: 0x0600581F RID: 22559 RVA: 0x001632F5 File Offset: 0x001614F5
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

		// Token: 0x17001E7B RID: 7803
		// (get) Token: 0x06005820 RID: 22560 RVA: 0x00163308 File Offset: 0x00161508
		// (set) Token: 0x06005821 RID: 22561 RVA: 0x00163325 File Offset: 0x00161525
		[XmlAttribute("NgaybatdauBhyt")]
		[Bindable(true)]
		public DateTime? NgaybatdauBhyt
		{
			get
			{
				return this.GetColumnValue<DateTime?>("ngaybatdau_bhyt");
			}
			set
			{
				base.SetColumnValue("ngaybatdau_bhyt", value);
			}
		}

		// Token: 0x17001E7C RID: 7804
		// (get) Token: 0x06005822 RID: 22562 RVA: 0x0016333C File Offset: 0x0016153C
		// (set) Token: 0x06005823 RID: 22563 RVA: 0x00163359 File Offset: 0x00161559
		[XmlAttribute("NgayketthucBhyt")]
		[Bindable(true)]
		public DateTime? NgayketthucBhyt
		{
			get
			{
				return this.GetColumnValue<DateTime?>("ngayketthuc_bhyt");
			}
			set
			{
				base.SetColumnValue("ngayketthuc_bhyt", value);
			}
		}

		// Token: 0x17001E7D RID: 7805
		// (get) Token: 0x06005824 RID: 22564 RVA: 0x00163370 File Offset: 0x00161570
		// (set) Token: 0x06005825 RID: 22565 RVA: 0x0016338D File Offset: 0x0016158D
		[XmlAttribute("NoicapBhyt")]
		[Bindable(true)]
		public string NoicapBhyt
		{
			get
			{
				return this.GetColumnValue<string>("noicap_bhyt");
			}
			set
			{
				base.SetColumnValue("noicap_bhyt", value);
			}
		}

		// Token: 0x17001E7E RID: 7806
		// (get) Token: 0x06005826 RID: 22566 RVA: 0x001633A0 File Offset: 0x001615A0
		// (set) Token: 0x06005827 RID: 22567 RVA: 0x001633BD File Offset: 0x001615BD
		[Bindable(true)]
		[XmlAttribute("MaNoicapBhyt")]
		public string MaNoicapBhyt
		{
			get
			{
				return this.GetColumnValue<string>("ma_noicap_bhyt");
			}
			set
			{
				base.SetColumnValue("ma_noicap_bhyt", value);
			}
		}

		// Token: 0x17001E7F RID: 7807
		// (get) Token: 0x06005828 RID: 22568 RVA: 0x001633D0 File Offset: 0x001615D0
		// (set) Token: 0x06005829 RID: 22569 RVA: 0x001633ED File Offset: 0x001615ED
		[XmlAttribute("MaDoituongBhyt")]
		[Bindable(true)]
		public string MaDoituongBhyt
		{
			get
			{
				return this.GetColumnValue<string>("ma_doituong_bhyt");
			}
			set
			{
				base.SetColumnValue("ma_doituong_bhyt", value);
			}
		}

		// Token: 0x17001E80 RID: 7808
		// (get) Token: 0x0600582A RID: 22570 RVA: 0x00163400 File Offset: 0x00161600
		// (set) Token: 0x0600582B RID: 22571 RVA: 0x0016341D File Offset: 0x0016161D
		[XmlAttribute("MaNhombhyt")]
		[Bindable(true)]
		public string MaNhombhyt
		{
			get
			{
				return this.GetColumnValue<string>("ma_nhombhyt");
			}
			set
			{
				base.SetColumnValue("ma_nhombhyt", value);
			}
		}

		// Token: 0x17001E81 RID: 7809
		// (get) Token: 0x0600582C RID: 22572 RVA: 0x00163430 File Offset: 0x00161630
		// (set) Token: 0x0600582D RID: 22573 RVA: 0x0016344D File Offset: 0x0016164D
		[XmlAttribute("TenNhombhyt")]
		[Bindable(true)]
		public string TenNhombhyt
		{
			get
			{
				return this.GetColumnValue<string>("ten_nhombhyt");
			}
			set
			{
				base.SetColumnValue("ten_nhombhyt", value);
			}
		}

		// Token: 0x17001E82 RID: 7810
		// (get) Token: 0x0600582E RID: 22574 RVA: 0x00163460 File Offset: 0x00161660
		// (set) Token: 0x0600582F RID: 22575 RVA: 0x0016347D File Offset: 0x0016167D
		[XmlAttribute("TenKieukham")]
		[Bindable(true)]
		public string TenKieukham
		{
			get
			{
				return this.GetColumnValue<string>("ten_kieukham");
			}
			set
			{
				base.SetColumnValue("ten_kieukham", value);
			}
		}

		// Token: 0x17001E83 RID: 7811
		// (get) Token: 0x06005830 RID: 22576 RVA: 0x00163490 File Offset: 0x00161690
		// (set) Token: 0x06005831 RID: 22577 RVA: 0x001634AD File Offset: 0x001616AD
		[XmlAttribute("SttNhombhyt")]
		[Bindable(true)]
		public int? SttNhombhyt
		{
			get
			{
				return this.GetColumnValue<int?>("stt_nhombhyt");
			}
			set
			{
				base.SetColumnValue("stt_nhombhyt", value);
			}
		}

		// Token: 0x17001E84 RID: 7812
		// (get) Token: 0x06005832 RID: 22578 RVA: 0x001634C4 File Offset: 0x001616C4
		// (set) Token: 0x06005833 RID: 22579 RVA: 0x001634E1 File Offset: 0x001616E1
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

		// Token: 0x17001E85 RID: 7813
		// (get) Token: 0x06005834 RID: 22580 RVA: 0x001634F8 File Offset: 0x001616F8
		// (set) Token: 0x06005835 RID: 22581 RVA: 0x00163515 File Offset: 0x00161715
		[XmlAttribute("MaQuyenloi")]
		[Bindable(true)]
		public int? MaQuyenloi
		{
			get
			{
				return this.GetColumnValue<int?>("ma_quyenloi");
			}
			set
			{
				base.SetColumnValue("ma_quyenloi", value);
			}
		}

		// Token: 0x17001E86 RID: 7814
		// (get) Token: 0x06005836 RID: 22582 RVA: 0x0016352C File Offset: 0x0016172C
		// (set) Token: 0x06005837 RID: 22583 RVA: 0x00163549 File Offset: 0x00161749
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

		// Token: 0x17001E87 RID: 7815
		// (get) Token: 0x06005838 RID: 22584 RVA: 0x00163560 File Offset: 0x00161760
		// (set) Token: 0x06005839 RID: 22585 RVA: 0x0016357D File Offset: 0x0016177D
		[XmlAttribute("NoiDongtrusoKcbbd")]
		[Bindable(true)]
		public string NoiDongtrusoKcbbd
		{
			get
			{
				return this.GetColumnValue<string>("noi_dongtruso_kcbbd");
			}
			set
			{
				base.SetColumnValue("noi_dongtruso_kcbbd", value);
			}
		}

		// Token: 0x17001E88 RID: 7816
		// (get) Token: 0x0600583A RID: 22586 RVA: 0x00163590 File Offset: 0x00161790
		// (set) Token: 0x0600583B RID: 22587 RVA: 0x001635AD File Offset: 0x001617AD
		[XmlAttribute("MaKcbbd")]
		[Bindable(true)]
		public string MaKcbbd
		{
			get
			{
				return this.GetColumnValue<string>("ma_kcbbd");
			}
			set
			{
				base.SetColumnValue("ma_kcbbd", value);
			}
		}

		// Token: 0x17001E89 RID: 7817
		// (get) Token: 0x0600583C RID: 22588 RVA: 0x001635C0 File Offset: 0x001617C0
		// (set) Token: 0x0600583D RID: 22589 RVA: 0x001635DD File Offset: 0x001617DD
		[XmlAttribute("NgayTiepdon")]
		[Bindable(true)]
		public DateTime? NgayTiepdon
		{
			get
			{
				return this.GetColumnValue<DateTime?>("ngay_tiepdon");
			}
			set
			{
				base.SetColumnValue("ngay_tiepdon", value);
			}
		}

		// Token: 0x17001E8A RID: 7818
		// (get) Token: 0x0600583E RID: 22590 RVA: 0x001635F4 File Offset: 0x001617F4
		// (set) Token: 0x0600583F RID: 22591 RVA: 0x00163611 File Offset: 0x00161811
		[XmlAttribute("SngayTiepdon")]
		[Bindable(true)]
		public DateTime? SngayTiepdon
		{
			get
			{
				return this.GetColumnValue<DateTime?>("sngay_tiepdon");
			}
			set
			{
				base.SetColumnValue("sngay_tiepdon", value);
			}
		}

		// Token: 0x17001E8B RID: 7819
		// (get) Token: 0x06005840 RID: 22592 RVA: 0x00163628 File Offset: 0x00161828
		// (set) Token: 0x06005841 RID: 22593 RVA: 0x00163645 File Offset: 0x00161845
		[XmlAttribute("NguoiTiepdon")]
		[Bindable(true)]
		public string NguoiTiepdon
		{
			get
			{
				return this.GetColumnValue<string>("nguoi_tiepdon");
			}
			set
			{
				base.SetColumnValue("nguoi_tiepdon", value);
			}
		}

		// Token: 0x17001E8C RID: 7820
		// (get) Token: 0x06005842 RID: 22594 RVA: 0x00163658 File Offset: 0x00161858
		// (set) Token: 0x06005843 RID: 22595 RVA: 0x00163675 File Offset: 0x00161875
		[XmlAttribute("TrangthaiNoitru")]
		[Bindable(true)]
		public byte? TrangthaiNoitru
		{
			get
			{
				return this.GetColumnValue<byte?>("trangthai_noitru");
			}
			set
			{
				base.SetColumnValue("trangthai_noitru", value);
			}
		}

		// Token: 0x17001E8D RID: 7821
		// (get) Token: 0x06005844 RID: 22596 RVA: 0x0016368C File Offset: 0x0016188C
		// (set) Token: 0x06005845 RID: 22597 RVA: 0x001636A9 File Offset: 0x001618A9
		[XmlAttribute("TenTrangthaiNoitru")]
		[Bindable(true)]
		public string TenTrangthaiNoitru
		{
			get
			{
				return this.GetColumnValue<string>("ten_trangthai_noitru");
			}
			set
			{
				base.SetColumnValue("ten_trangthai_noitru", value);
			}
		}

		// Token: 0x17001E8E RID: 7822
		// (get) Token: 0x06005846 RID: 22598 RVA: 0x001636BC File Offset: 0x001618BC
		// (set) Token: 0x06005847 RID: 22599 RVA: 0x001636D9 File Offset: 0x001618D9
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

		// Token: 0x17001E8F RID: 7823
		// (get) Token: 0x06005848 RID: 22600 RVA: 0x001636F0 File Offset: 0x001618F0
		// (set) Token: 0x06005849 RID: 22601 RVA: 0x0016370D File Offset: 0x0016190D
		[XmlAttribute("Locked")]
		[Bindable(true)]
		public byte? Locked
		{
			get
			{
				return this.GetColumnValue<byte?>("Locked");
			}
			set
			{
				base.SetColumnValue("Locked", value);
			}
		}

		// Token: 0x17001E90 RID: 7824
		// (get) Token: 0x0600584A RID: 22602 RVA: 0x00163724 File Offset: 0x00161924
		// (set) Token: 0x0600584B RID: 22603 RVA: 0x00163741 File Offset: 0x00161941
		[XmlAttribute("Cmt")]
		[Bindable(true)]
		public string Cmt
		{
			get
			{
				return this.GetColumnValue<string>("CMT");
			}
			set
			{
				base.SetColumnValue("CMT", value);
			}
		}

		// Token: 0x17001E91 RID: 7825
		// (get) Token: 0x0600584C RID: 22604 RVA: 0x00163754 File Offset: 0x00161954
		// (set) Token: 0x0600584D RID: 22605 RVA: 0x00163771 File Offset: 0x00161971
		[XmlAttribute("SttKham")]
		[Bindable(true)]
		public int? SttKham
		{
			get
			{
				return this.GetColumnValue<int?>("stt_kham");
			}
			set
			{
				base.SetColumnValue("stt_kham", value);
			}
		}

		// Token: 0x17001E92 RID: 7826
		// (get) Token: 0x0600584E RID: 22606 RVA: 0x00163788 File Offset: 0x00161988
		// (set) Token: 0x0600584F RID: 22607 RVA: 0x001637A5 File Offset: 0x001619A5
		[XmlAttribute("LuongCoban")]
		[Bindable(true)]
		public decimal? LuongCoban
		{
			get
			{
				return this.GetColumnValue<decimal?>("luong_coban");
			}
			set
			{
				base.SetColumnValue("luong_coban", value);
			}
		}

		// Token: 0x17001E93 RID: 7827
		// (get) Token: 0x06005850 RID: 22608 RVA: 0x001637BC File Offset: 0x001619BC
		// (set) Token: 0x06005851 RID: 22609 RVA: 0x001637D9 File Offset: 0x001619D9
		[XmlAttribute("TrangthaiCapcuu")]
		[Bindable(true)]
		public int? TrangthaiCapcuu
		{
			get
			{
				return this.GetColumnValue<int?>("trangthai_capcuu");
			}
			set
			{
				base.SetColumnValue("trangthai_capcuu", value);
			}
		}

		// Token: 0x17001E94 RID: 7828
		// (get) Token: 0x06005852 RID: 22610 RVA: 0x001637F0 File Offset: 0x001619F0
		// (set) Token: 0x06005853 RID: 22611 RVA: 0x0016380D File Offset: 0x00161A0D
		[XmlAttribute("TrieuChung")]
		[Bindable(true)]
		public string TrieuChung
		{
			get
			{
				return this.GetColumnValue<string>("trieu_chung");
			}
			set
			{
				base.SetColumnValue("trieu_chung", value);
			}
		}

		// Token: 0x17001E95 RID: 7829
		// (get) Token: 0x06005854 RID: 22612 RVA: 0x00163820 File Offset: 0x00161A20
		// (set) Token: 0x06005855 RID: 22613 RVA: 0x0016383D File Offset: 0x00161A3D
		[XmlAttribute("DungTuyen")]
		[Bindable(true)]
		public byte? DungTuyen
		{
			get
			{
				return this.GetColumnValue<byte?>("dung_tuyen");
			}
			set
			{
				base.SetColumnValue("dung_tuyen", value);
			}
		}

		// Token: 0x17001E96 RID: 7830
		// (get) Token: 0x06005856 RID: 22614 RVA: 0x00163854 File Offset: 0x00161A54
		// (set) Token: 0x06005857 RID: 22615 RVA: 0x00163871 File Offset: 0x00161A71
		[XmlAttribute("ChanDoan")]
		[Bindable(true)]
		public string ChanDoan
		{
			get
			{
				return this.GetColumnValue<string>("chan_doan");
			}
			set
			{
				base.SetColumnValue("chan_doan", value);
			}
		}

		// Token: 0x17001E97 RID: 7831
		// (get) Token: 0x06005858 RID: 22616 RVA: 0x00163884 File Offset: 0x00161A84
		// (set) Token: 0x06005859 RID: 22617 RVA: 0x001638A1 File Offset: 0x00161AA1
		[XmlAttribute("KetLuan")]
		[Bindable(true)]
		public string KetLuan
		{
			get
			{
				return this.GetColumnValue<string>("ket_luan");
			}
			set
			{
				base.SetColumnValue("ket_luan", value);
			}
		}

		// Token: 0x17001E98 RID: 7832
		// (get) Token: 0x0600585A RID: 22618 RVA: 0x001638B4 File Offset: 0x00161AB4
		// (set) Token: 0x0600585B RID: 22619 RVA: 0x001638D1 File Offset: 0x00161AD1
		[XmlAttribute("CachTao")]
		[Bindable(true)]
		public byte? CachTao
		{
			get
			{
				return this.GetColumnValue<byte?>("cach_tao");
			}
			set
			{
				base.SetColumnValue("cach_tao", value);
			}
		}

		// Token: 0x17001E99 RID: 7833
		// (get) Token: 0x0600585C RID: 22620 RVA: 0x001638E8 File Offset: 0x00161AE8
		// (set) Token: 0x0600585D RID: 22621 RVA: 0x00163905 File Offset: 0x00161B05
		[XmlAttribute("HuongDieutri")]
		[Bindable(true)]
		public string HuongDieutri
		{
			get
			{
				return this.GetColumnValue<string>("huong_dieutri");
			}
			set
			{
				base.SetColumnValue("huong_dieutri", value);
			}
		}

		// Token: 0x17001E9A RID: 7834
		// (get) Token: 0x0600585E RID: 22622 RVA: 0x00163918 File Offset: 0x00161B18
		// (set) Token: 0x0600585F RID: 22623 RVA: 0x00163935 File Offset: 0x00161B35
		[XmlAttribute("MabenhChinh")]
		[Bindable(true)]
		public string MabenhChinh
		{
			get
			{
				return this.GetColumnValue<string>("mabenh_chinh");
			}
			set
			{
				base.SetColumnValue("mabenh_chinh", value);
			}
		}

		// Token: 0x17001E9B RID: 7835
		// (get) Token: 0x06005860 RID: 22624 RVA: 0x00163948 File Offset: 0x00161B48
		// (set) Token: 0x06005861 RID: 22625 RVA: 0x00163965 File Offset: 0x00161B65
		[XmlAttribute("MabenhPhu")]
		[Bindable(true)]
		public string MabenhPhu
		{
			get
			{
				return this.GetColumnValue<string>("mabenh_phu");
			}
			set
			{
				base.SetColumnValue("mabenh_phu", value);
			}
		}

		// Token: 0x17001E9C RID: 7836
		// (get) Token: 0x06005862 RID: 22626 RVA: 0x00163978 File Offset: 0x00161B78
		// (set) Token: 0x06005863 RID: 22627 RVA: 0x00163995 File Offset: 0x00161B95
		[XmlAttribute("HienthiBaocao")]
		[Bindable(true)]
		public byte? HienthiBaocao
		{
			get
			{
				return this.GetColumnValue<byte?>("hienthi_baocao");
			}
			set
			{
				base.SetColumnValue("hienthi_baocao", value);
			}
		}

		// Token: 0x17001E9D RID: 7837
		// (get) Token: 0x06005864 RID: 22628 RVA: 0x001639AC File Offset: 0x00161BAC
		// (set) Token: 0x06005865 RID: 22629 RVA: 0x001639C9 File Offset: 0x00161BC9
		[XmlAttribute("SoBenhAn")]
		[Bindable(true)]
		public string SoBenhAn
		{
			get
			{
				return this.GetColumnValue<string>("so_benh_an");
			}
			set
			{
				base.SetColumnValue("so_benh_an", value);
			}
		}

		// Token: 0x17001E9E RID: 7838
		// (get) Token: 0x06005866 RID: 22630 RVA: 0x001639DC File Offset: 0x00161BDC
		// (set) Token: 0x06005867 RID: 22631 RVA: 0x001639F9 File Offset: 0x00161BF9
		[XmlAttribute("SongayDieutri")]
		[Bindable(true)]
		public int? SongayDieutri
		{
			get
			{
				return this.GetColumnValue<int?>("songay_dieutri");
			}
			set
			{
				base.SetColumnValue("songay_dieutri", value);
			}
		}

		// Token: 0x17001E9F RID: 7839
		// (get) Token: 0x06005868 RID: 22632 RVA: 0x00163A10 File Offset: 0x00161C10
		// (set) Token: 0x06005869 RID: 22633 RVA: 0x00163A2D File Offset: 0x00161C2D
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

		// Token: 0x17001EA0 RID: 7840
		// (get) Token: 0x0600586A RID: 22634 RVA: 0x00163A40 File Offset: 0x00161C40
		// (set) Token: 0x0600586B RID: 22635 RVA: 0x00163A5D File Offset: 0x00161C5D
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

		// Token: 0x17001EA1 RID: 7841
		// (get) Token: 0x0600586C RID: 22636 RVA: 0x00163A74 File Offset: 0x00161C74
		// (set) Token: 0x0600586D RID: 22637 RVA: 0x00163A91 File Offset: 0x00161C91
		[Bindable(true)]
		[XmlAttribute("IdKhoatiepnhan")]
		public short? IdKhoatiepnhan
		{
			get
			{
				return this.GetColumnValue<short?>("id_khoatiepnhan");
			}
			set
			{
				base.SetColumnValue("id_khoatiepnhan", value);
			}
		}

		// Token: 0x17001EA2 RID: 7842
		// (get) Token: 0x0600586E RID: 22638 RVA: 0x00163AA8 File Offset: 0x00161CA8
		// (set) Token: 0x0600586F RID: 22639 RVA: 0x00163AC5 File Offset: 0x00161CC5
		[XmlAttribute("SolanKham")]
		[Bindable(true)]
		public short? SolanKham
		{
			get
			{
				return this.GetColumnValue<short?>("solan_kham");
			}
			set
			{
				base.SetColumnValue("solan_kham", value);
			}
		}

		// Token: 0x17001EA3 RID: 7843
		// (get) Token: 0x06005870 RID: 22640 RVA: 0x00163ADC File Offset: 0x00161CDC
		// (set) Token: 0x06005871 RID: 22641 RVA: 0x00163AF9 File Offset: 0x00161CF9
		[XmlAttribute("Noitru")]
		[Bindable(true)]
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

		// Token: 0x17001EA4 RID: 7844
		// (get) Token: 0x06005872 RID: 22642 RVA: 0x00163B10 File Offset: 0x00161D10
		// (set) Token: 0x06005873 RID: 22643 RVA: 0x00163B2D File Offset: 0x00161D2D
		[XmlAttribute("Tuoithuc")]
		[Bindable(true)]
		public int? Tuoithuc
		{
			get
			{
				return this.GetColumnValue<int?>("tuoithuc");
			}
			set
			{
				base.SetColumnValue("tuoithuc", value);
			}
		}

		// Token: 0x17001EA5 RID: 7845
		// (get) Token: 0x06005874 RID: 22644 RVA: 0x00163B44 File Offset: 0x00161D44
		// (set) Token: 0x06005875 RID: 22645 RVA: 0x00163B61 File Offset: 0x00161D61
		[Bindable(true)]
		[XmlAttribute("KieuKham")]
		public string KieuKham
		{
			get
			{
				return this.GetColumnValue<string>("kieu_kham");
			}
			set
			{
				base.SetColumnValue("kieu_kham", value);
			}
		}

		// Token: 0x17001EA6 RID: 7846
		// (get) Token: 0x06005876 RID: 22646 RVA: 0x00163B74 File Offset: 0x00161D74
		// (set) Token: 0x06005877 RID: 22647 RVA: 0x00163B91 File Offset: 0x00161D91
		[XmlAttribute("SoRavien")]
		[Bindable(true)]
		public string SoRavien
		{
			get
			{
				return this.GetColumnValue<string>("so_ravien");
			}
			set
			{
				base.SetColumnValue("so_ravien", value);
			}
		}

		// Token: 0x17001EA7 RID: 7847
		// (get) Token: 0x06005878 RID: 22648 RVA: 0x00163BA4 File Offset: 0x00161DA4
		// (set) Token: 0x06005879 RID: 22649 RVA: 0x00163BC1 File Offset: 0x00161DC1
		[Bindable(true)]
		[XmlAttribute("MaKhoaThuchien")]
		public string MaKhoaThuchien
		{
			get
			{
				return this.GetColumnValue<string>("ma_khoa_thuchien");
			}
			set
			{
				base.SetColumnValue("ma_khoa_thuchien", value);
			}
		}

		// Token: 0x17001EA8 RID: 7848
		// (get) Token: 0x0600587A RID: 22650 RVA: 0x00163BD4 File Offset: 0x00161DD4
		// (set) Token: 0x0600587B RID: 22651 RVA: 0x00163BF1 File Offset: 0x00161DF1
		[XmlAttribute("ChandoanChuyenden")]
		[Bindable(true)]
		public string ChandoanChuyenden
		{
			get
			{
				return this.GetColumnValue<string>("chandoan_chuyenden");
			}
			set
			{
				base.SetColumnValue("chandoan_chuyenden", value);
			}
		}

		// Token: 0x17001EA9 RID: 7849
		// (get) Token: 0x0600587C RID: 22652 RVA: 0x00163C04 File Offset: 0x00161E04
		// (set) Token: 0x0600587D RID: 22653 RVA: 0x00163C21 File Offset: 0x00161E21
		[Bindable(true)]
		[XmlAttribute("ChandoanKemtheo")]
		public string ChandoanKemtheo
		{
			get
			{
				return this.GetColumnValue<string>("chandoan_kemtheo");
			}
			set
			{
				base.SetColumnValue("chandoan_kemtheo", value);
			}
		}

		// Token: 0x17001EAA RID: 7850
		// (get) Token: 0x0600587E RID: 22654 RVA: 0x00163C34 File Offset: 0x00161E34
		// (set) Token: 0x0600587F RID: 22655 RVA: 0x00163C51 File Offset: 0x00161E51
		[XmlAttribute("NguoiKetthuc")]
		[Bindable(true)]
		public string NguoiKetthuc
		{
			get
			{
				return this.GetColumnValue<string>("nguoi_ketthuc");
			}
			set
			{
				base.SetColumnValue("nguoi_ketthuc", value);
			}
		}

		// Token: 0x17001EAB RID: 7851
		// (get) Token: 0x06005880 RID: 22656 RVA: 0x00163C64 File Offset: 0x00161E64
		// (set) Token: 0x06005881 RID: 22657 RVA: 0x00163C81 File Offset: 0x00161E81
		[Bindable(true)]
		[XmlAttribute("NgayKetthuc")]
		public DateTime? NgayKetthuc
		{
			get
			{
				return this.GetColumnValue<DateTime?>("ngay_ketthuc");
			}
			set
			{
				base.SetColumnValue("ngay_ketthuc", value);
			}
		}

		// Token: 0x17001EAC RID: 7852
		// (get) Token: 0x06005882 RID: 22658 RVA: 0x00163C98 File Offset: 0x00161E98
		// (set) Token: 0x06005883 RID: 22659 RVA: 0x00163CB5 File Offset: 0x00161EB5
		[XmlAttribute("LydoKetthuc")]
		[Bindable(true)]
		public string LydoKetthuc
		{
			get
			{
				return this.GetColumnValue<string>("Lydo_ketthuc");
			}
			set
			{
				base.SetColumnValue("Lydo_ketthuc", value);
			}
		}

		// Token: 0x17001EAD RID: 7853
		// (get) Token: 0x06005884 RID: 22660 RVA: 0x00163CC8 File Offset: 0x00161EC8
		// (set) Token: 0x06005885 RID: 22661 RVA: 0x00163CE5 File Offset: 0x00161EE5
		[XmlAttribute("IdNhapvien")]
		[Bindable(true)]
		public long? IdNhapvien
		{
			get
			{
				return this.GetColumnValue<long?>("id_nhapvien");
			}
			set
			{
				base.SetColumnValue("id_nhapvien", value);
			}
		}

		// Token: 0x17001EAE RID: 7854
		// (get) Token: 0x06005886 RID: 22662 RVA: 0x00163CFC File Offset: 0x00161EFC
		// (set) Token: 0x06005887 RID: 22663 RVA: 0x00163D19 File Offset: 0x00161F19
		[Bindable(true)]
		[XmlAttribute("IdRavien")]
		public long? IdRavien
		{
			get
			{
				return this.GetColumnValue<long?>("id_ravien");
			}
			set
			{
				base.SetColumnValue("id_ravien", value);
			}
		}

		// Token: 0x17001EAF RID: 7855
		// (get) Token: 0x06005888 RID: 22664 RVA: 0x00163D30 File Offset: 0x00161F30
		// (set) Token: 0x06005889 RID: 22665 RVA: 0x00163D4D File Offset: 0x00161F4D
		[Bindable(true)]
		[XmlAttribute("IdBacsiChuyenvien")]
		public short? IdBacsiChuyenvien
		{
			get
			{
				return this.GetColumnValue<short?>("id_bacsi_chuyenvien");
			}
			set
			{
				base.SetColumnValue("id_bacsi_chuyenvien", value);
			}
		}

		// Token: 0x17001EB0 RID: 7856
		// (get) Token: 0x0600588A RID: 22666 RVA: 0x00163D64 File Offset: 0x00161F64
		// (set) Token: 0x0600588B RID: 22667 RVA: 0x00163D81 File Offset: 0x00161F81
		[Bindable(true)]
		[XmlAttribute("NgayRavien")]
		public DateTime? NgayRavien
		{
			get
			{
				return this.GetColumnValue<DateTime?>("ngay_ravien");
			}
			set
			{
				base.SetColumnValue("ngay_ravien", value);
			}
		}

		// Token: 0x17001EB1 RID: 7857
		// (get) Token: 0x0600588C RID: 22668 RVA: 0x00163D98 File Offset: 0x00161F98
		// (set) Token: 0x0600588D RID: 22669 RVA: 0x00163DB5 File Offset: 0x00161FB5
		[XmlAttribute("TenBacsiChuyenvien")]
		[Bindable(true)]
		public string TenBacsiChuyenvien
		{
			get
			{
				return this.GetColumnValue<string>("ten_bacsi_chuyenvien");
			}
			set
			{
				base.SetColumnValue("ten_bacsi_chuyenvien", value);
			}
		}

		// Token: 0x17001EB2 RID: 7858
		// (get) Token: 0x0600588E RID: 22670 RVA: 0x00163DC8 File Offset: 0x00161FC8
		// (set) Token: 0x0600588F RID: 22671 RVA: 0x00163DE5 File Offset: 0x00161FE5
		[XmlAttribute("TrangthaiNgoaitru")]
		[Bindable(true)]
		public byte? TrangthaiNgoaitru
		{
			get
			{
				return this.GetColumnValue<byte?>("trangthai_ngoaitru");
			}
			set
			{
				base.SetColumnValue("trangthai_ngoaitru", value);
			}
		}

		// Token: 0x17001EB3 RID: 7859
		// (get) Token: 0x06005890 RID: 22672 RVA: 0x00163DFC File Offset: 0x00161FFC
		// (set) Token: 0x06005891 RID: 22673 RVA: 0x00163E19 File Offset: 0x00162019
		[Bindable(true)]
		[XmlAttribute("GiayBhyt")]
		public byte? GiayBhyt
		{
			get
			{
				return this.GetColumnValue<byte?>("giay_bhyt");
			}
			set
			{
				base.SetColumnValue("giay_bhyt", value);
			}
		}

		// Token: 0x17001EB4 RID: 7860
		// (get) Token: 0x06005892 RID: 22674 RVA: 0x00163E30 File Offset: 0x00162030
		// (set) Token: 0x06005893 RID: 22675 RVA: 0x00163E4D File Offset: 0x0016204D
		[XmlAttribute("MadtuongSinhsong")]
		[Bindable(true)]
		public string MadtuongSinhsong
		{
			get
			{
				return this.GetColumnValue<string>("madtuong_sinhsong");
			}
			set
			{
				base.SetColumnValue("madtuong_sinhsong", value);
			}
		}

		// Token: 0x17001EB5 RID: 7861
		// (get) Token: 0x06005894 RID: 22676 RVA: 0x00163E60 File Offset: 0x00162060
		// (set) Token: 0x06005895 RID: 22677 RVA: 0x00163E7D File Offset: 0x0016207D
		[Bindable(true)]
		[XmlAttribute("NgayDu5nam")]
		public DateTime? NgayDu5nam
		{
			get
			{
				return this.GetColumnValue<DateTime?>("ngay_du5nam");
			}
			set
			{
				base.SetColumnValue("ngay_du5nam", value);
			}
		}

		// Token: 0x17001EB6 RID: 7862
		// (get) Token: 0x06005896 RID: 22678 RVA: 0x00163E94 File Offset: 0x00162094
		// (set) Token: 0x06005897 RID: 22679 RVA: 0x00163EB1 File Offset: 0x001620B1
		[Bindable(true)]
		[XmlAttribute("DiaChi")]
		public string DiaChi
		{
			get
			{
				return this.GetColumnValue<string>("dia_chi");
			}
			set
			{
				base.SetColumnValue("dia_chi", value);
			}
		}

		// Token: 0x17001EB7 RID: 7863
		// (get) Token: 0x06005898 RID: 22680 RVA: 0x00163EC4 File Offset: 0x001620C4
		// (set) Token: 0x06005899 RID: 22681 RVA: 0x00163EE1 File Offset: 0x001620E1
		[Bindable(true)]
		[XmlAttribute("DiachiBhyt")]
		public string DiachiBhyt
		{
			get
			{
				return this.GetColumnValue<string>("diachi_bhyt");
			}
			set
			{
				base.SetColumnValue("diachi_bhyt", value);
			}
		}

		// Token: 0x17001EB8 RID: 7864
		// (get) Token: 0x0600589A RID: 22682 RVA: 0x00163EF4 File Offset: 0x001620F4
		// (set) Token: 0x0600589B RID: 22683 RVA: 0x00163F11 File Offset: 0x00162111
		[XmlAttribute("IdBuong")]
		[Bindable(true)]
		public short? IdBuong
		{
			get
			{
				return this.GetColumnValue<short?>("id_buong");
			}
			set
			{
				base.SetColumnValue("id_buong", value);
			}
		}

		// Token: 0x17001EB9 RID: 7865
		// (get) Token: 0x0600589C RID: 22684 RVA: 0x00163F28 File Offset: 0x00162128
		// (set) Token: 0x0600589D RID: 22685 RVA: 0x00163F45 File Offset: 0x00162145
		[Bindable(true)]
		[XmlAttribute("IdGiuong")]
		public short? IdGiuong
		{
			get
			{
				return this.GetColumnValue<short?>("id_giuong");
			}
			set
			{
				base.SetColumnValue("id_giuong", value);
			}
		}

		// Token: 0x17001EBA RID: 7866
		// (get) Token: 0x0600589E RID: 22686 RVA: 0x00163F5C File Offset: 0x0016215C
		// (set) Token: 0x0600589F RID: 22687 RVA: 0x00163F79 File Offset: 0x00162179
		[Bindable(true)]
		[XmlAttribute("NgaytaoLuotkham")]
		public DateTime? NgaytaoLuotkham
		{
			get
			{
				return this.GetColumnValue<DateTime?>("ngaytao_luotkham");
			}
			set
			{
				base.SetColumnValue("ngaytao_luotkham", value);
			}
		}

		// Token: 0x17001EBB RID: 7867
		// (get) Token: 0x060058A0 RID: 22688 RVA: 0x00163F90 File Offset: 0x00162190
		// (set) Token: 0x060058A1 RID: 22689 RVA: 0x00163FAD File Offset: 0x001621AD
		[Bindable(true)]
		[XmlAttribute("NguoitaoLuotkham")]
		public string NguoitaoLuotkham
		{
			get
			{
				return this.GetColumnValue<string>("nguoitao_luotkham");
			}
			set
			{
				base.SetColumnValue("nguoitao_luotkham", value);
			}
		}

		// Token: 0x17001EBC RID: 7868
		// (get) Token: 0x060058A2 RID: 22690 RVA: 0x00163FC0 File Offset: 0x001621C0
		// (set) Token: 0x060058A3 RID: 22691 RVA: 0x00163FDD File Offset: 0x001621DD
		[Bindable(true)]
		[XmlAttribute("NgaysuaLuotkham")]
		public DateTime? NgaysuaLuotkham
		{
			get
			{
				return this.GetColumnValue<DateTime?>("ngaysua_luotkham");
			}
			set
			{
				base.SetColumnValue("ngaysua_luotkham", value);
			}
		}

		// Token: 0x17001EBD RID: 7869
		// (get) Token: 0x060058A4 RID: 22692 RVA: 0x00163FF4 File Offset: 0x001621F4
		// (set) Token: 0x060058A5 RID: 22693 RVA: 0x00164011 File Offset: 0x00162211
		[Bindable(true)]
		[XmlAttribute("NguoisuaLuotkham")]
		public string NguoisuaLuotkham
		{
			get
			{
				return this.GetColumnValue<string>("nguoisua_luotkham");
			}
			set
			{
				base.SetColumnValue("nguoisua_luotkham", value);
			}
		}

		// Token: 0x17001EBE RID: 7870
		// (get) Token: 0x060058A6 RID: 22694 RVA: 0x00164024 File Offset: 0x00162224
		// (set) Token: 0x060058A7 RID: 22695 RVA: 0x00164041 File Offset: 0x00162241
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

		// Token: 0x17001EBF RID: 7871
		// (get) Token: 0x060058A8 RID: 22696 RVA: 0x00164054 File Offset: 0x00162254
		// (set) Token: 0x060058A9 RID: 22697 RVA: 0x00164071 File Offset: 0x00162271
		[Bindable(true)]
		[XmlAttribute("KieuBenhnhan")]
		public byte? KieuBenhnhan
		{
			get
			{
				return this.GetColumnValue<byte?>("kieu_benhnhan");
			}
			set
			{
				base.SetColumnValue("kieu_benhnhan", value);
			}
		}

		// Token: 0x17001EC0 RID: 7872
		// (get) Token: 0x060058AA RID: 22698 RVA: 0x00164088 File Offset: 0x00162288
		// (set) Token: 0x060058AB RID: 22699 RVA: 0x001640A5 File Offset: 0x001622A5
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

		// Token: 0x17001EC1 RID: 7873
		// (get) Token: 0x060058AC RID: 22700 RVA: 0x001640B8 File Offset: 0x001622B8
		// (set) Token: 0x060058AD RID: 22701 RVA: 0x001640D5 File Offset: 0x001622D5
		[XmlAttribute("MotaNhapvien")]
		[Bindable(true)]
		public string MotaNhapvien
		{
			get
			{
				return this.GetColumnValue<string>("mota_nhapvien");
			}
			set
			{
				base.SetColumnValue("mota_nhapvien", value);
			}
		}

		// Token: 0x17001EC2 RID: 7874
		// (get) Token: 0x060058AE RID: 22702 RVA: 0x001640E8 File Offset: 0x001622E8
		// (set) Token: 0x060058AF RID: 22703 RVA: 0x00164105 File Offset: 0x00162305
		[Bindable(true)]
		[XmlAttribute("NgayNhapvien")]
		public DateTime? NgayNhapvien
		{
			get
			{
				return this.GetColumnValue<DateTime?>("ngay_nhapvien");
			}
			set
			{
				base.SetColumnValue("ngay_nhapvien", value);
			}
		}

		// Token: 0x17001EC3 RID: 7875
		// (get) Token: 0x060058B0 RID: 22704 RVA: 0x0016411C File Offset: 0x0016231C
		// (set) Token: 0x060058B1 RID: 22705 RVA: 0x00164139 File Offset: 0x00162339
		[XmlAttribute("SngayNhapvien")]
		[Bindable(true)]
		public string SngayNhapvien
		{
			get
			{
				return this.GetColumnValue<string>("sngay_nhapvien");
			}
			set
			{
				base.SetColumnValue("sngay_nhapvien", value);
			}
		}

		// Token: 0x17001EC4 RID: 7876
		// (get) Token: 0x060058B2 RID: 22706 RVA: 0x0016414C File Offset: 0x0016234C
		// (set) Token: 0x060058B3 RID: 22707 RVA: 0x00164169 File Offset: 0x00162369
		[Bindable(true)]
		[XmlAttribute("IdKhoanoitru")]
		public short? IdKhoanoitru
		{
			get
			{
				return this.GetColumnValue<short?>("id_khoanoitru");
			}
			set
			{
				base.SetColumnValue("id_khoanoitru", value);
			}
		}

		// Token: 0x17001EC5 RID: 7877
		// (get) Token: 0x060058B4 RID: 22708 RVA: 0x00164180 File Offset: 0x00162380
		// (set) Token: 0x060058B5 RID: 22709 RVA: 0x0016419D File Offset: 0x0016239D
		[XmlAttribute("TenNoichuyenden")]
		[Bindable(true)]
		public string TenNoichuyenden
		{
			get
			{
				return this.GetColumnValue<string>("ten_noichuyenden");
			}
			set
			{
				base.SetColumnValue("ten_noichuyenden", value);
			}
		}

		// Token: 0x17001EC6 RID: 7878
		// (get) Token: 0x060058B6 RID: 22710 RVA: 0x001641B0 File Offset: 0x001623B0
		// (set) Token: 0x060058B7 RID: 22711 RVA: 0x001641CD File Offset: 0x001623CD
		[XmlAttribute("TenNoichuyendi")]
		[Bindable(true)]
		public string TenNoichuyendi
		{
			get
			{
				return this.GetColumnValue<string>("ten_noichuyendi");
			}
			set
			{
				base.SetColumnValue("ten_noichuyendi", value);
			}
		}

		// Token: 0x17001EC7 RID: 7879
		// (get) Token: 0x060058B8 RID: 22712 RVA: 0x001641E0 File Offset: 0x001623E0
		// (set) Token: 0x060058B9 RID: 22713 RVA: 0x001641FD File Offset: 0x001623FD
		[XmlAttribute("TenKhoanoitru")]
		[Bindable(true)]
		public string TenKhoanoitru
		{
			get
			{
				return this.GetColumnValue<string>("ten_khoanoitru");
			}
			set
			{
				base.SetColumnValue("ten_khoanoitru", value);
			}
		}

		// Token: 0x17001EC8 RID: 7880
		// (get) Token: 0x060058BA RID: 22714 RVA: 0x00164210 File Offset: 0x00162410
		// (set) Token: 0x060058BB RID: 22715 RVA: 0x0016422D File Offset: 0x0016242D
		[XmlAttribute("TenBuong")]
		[Bindable(true)]
		public string TenBuong
		{
			get
			{
				return this.GetColumnValue<string>("ten_buong");
			}
			set
			{
				base.SetColumnValue("ten_buong", value);
			}
		}

		// Token: 0x17001EC9 RID: 7881
		// (get) Token: 0x060058BC RID: 22716 RVA: 0x00164240 File Offset: 0x00162440
		// (set) Token: 0x060058BD RID: 22717 RVA: 0x0016425D File Offset: 0x0016245D
		[Bindable(true)]
		[XmlAttribute("TenGiuong")]
		public string TenGiuong
		{
			get
			{
				return this.GetColumnValue<string>("ten_giuong");
			}
			set
			{
				base.SetColumnValue("ten_giuong", value);
			}
		}

		// Token: 0x17001ECA RID: 7882
		// (get) Token: 0x060058BE RID: 22718 RVA: 0x00164270 File Offset: 0x00162470
		// (set) Token: 0x060058BF RID: 22719 RVA: 0x0016428D File Offset: 0x0016248D
		[Bindable(true)]
		[XmlAttribute("TenKcbbd")]
		public string TenKcbbd
		{
			get
			{
				return this.GetColumnValue<string>("ten_kcbbd");
			}
			set
			{
				base.SetColumnValue("ten_kcbbd", value);
			}
		}

		// Token: 0x17001ECB RID: 7883
		// (get) Token: 0x060058C0 RID: 22720 RVA: 0x001642A0 File Offset: 0x001624A0
		// (set) Token: 0x060058C1 RID: 22721 RVA: 0x001642BD File Offset: 0x001624BD
		[XmlAttribute("Stt")]
		[Bindable(true)]
		public long? Stt
		{
			get
			{
				return this.GetColumnValue<long?>("STT");
			}
			set
			{
				base.SetColumnValue("STT", value);
			}
		}

		// Token: 0x060058C2 RID: 22722 RVA: 0x001642D4 File Offset: 0x001624D4
		public new CT GetColumnValue<CT>(string columnName)
		{
			return base.GetColumnValue<CT>(columnName);
		}

		// Token: 0x060058C3 RID: 22723 RVA: 0x001642F0 File Offset: 0x001624F0
		public object GetColumnValue(string columnName)
		{
			return base.GetColumnValue<object>(columnName);
		}

		// Token: 0x020002C5 RID: 709
		public struct Columns
		{
			// Token: 0x04001163 RID: 4451
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x04001164 RID: 4452
			public static string TenBenhnhan = "ten_benhnhan";

			// Token: 0x04001165 RID: 4453
			public static string MaTinhThanhpho = "ma_tinh_thanhpho";

			// Token: 0x04001166 RID: 4454
			public static string MaQuanhuyen = "ma_quanhuyen";

			// Token: 0x04001167 RID: 4455
			public static string NgaySinh = "ngay_sinh";

			// Token: 0x04001168 RID: 4456
			public static string NamSinh = "nam_sinh";

			// Token: 0x04001169 RID: 4457
			public static string SngaySinh = "sngay_sinh";

			// Token: 0x0400116A RID: 4458
			public static string Tuoi = "tuoi";

			// Token: 0x0400116B RID: 4459
			public static string LoaiTuoi = "loai_tuoi";

			// Token: 0x0400116C RID: 4460
			public static string SoTiemchungQg = "so_tiemchung_QG";

			// Token: 0x0400116D RID: 4461
			public static string IdGioitinh = "id_gioitinh";

			// Token: 0x0400116E RID: 4462
			public static string GioiTinh = "gioi_tinh";

			// Token: 0x0400116F RID: 4463
			public static string NgheNghiep = "nghe_nghiep";

			// Token: 0x04001170 RID: 4464
			public static string CoQuan = "co_quan";

			// Token: 0x04001171 RID: 4465
			public static string MaQuocgia = "ma_quocgia";

			// Token: 0x04001172 RID: 4466
			public static string DienThoai = "dien_thoai";

			// Token: 0x04001173 RID: 4467
			public static string Email = "email";

			// Token: 0x04001174 RID: 4468
			public static string NgayTiepdonLandau = "ngay_tiepdon_landau";

			// Token: 0x04001175 RID: 4469
			public static string NguoiTiepdonLandau = "nguoi_tiepdon_landau";

			// Token: 0x04001176 RID: 4470
			public static string DanToc = "dan_toc";

			// Token: 0x04001177 RID: 4471
			public static string TonGiao = "ton_giao";

			// Token: 0x04001178 RID: 4472
			public static string NgaySua = "ngay_sua";

			// Token: 0x04001179 RID: 4473
			public static string NgayTao = "ngay_tao";

			// Token: 0x0400117A RID: 4474
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x0400117B RID: 4475
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x0400117C RID: 4476
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x0400117D RID: 4477
			public static string IdDoituongKcb = "id_doituong_kcb";

			// Token: 0x0400117E RID: 4478
			public static string TthaiChuyenden = "tthai_chuyenden";

			// Token: 0x0400117F RID: 4479
			public static string TthaiChuyendi = "tthai_chuyendi";

			// Token: 0x04001180 RID: 4480
			public static string IdBenhvienDen = "id_benhvien_den";

			// Token: 0x04001181 RID: 4481
			public static string IdBenhvienDi = "id_benhvien_di";

			// Token: 0x04001182 RID: 4482
			public static string NguoiLienhe = "nguoi_lienhe";

			// Token: 0x04001183 RID: 4483
			public static string DienthoaiLienhe = "dienthoai_lienhe";

			// Token: 0x04001184 RID: 4484
			public static string DiachiLienhe = "diachi_lienhe";

			// Token: 0x04001185 RID: 4485
			public static string Fax = "fax";

			// Token: 0x04001186 RID: 4486
			public static string MatheBhyt = "mathe_bhyt";

			// Token: 0x04001187 RID: 4487
			public static string NgaybatdauBhyt = "ngaybatdau_bhyt";

			// Token: 0x04001188 RID: 4488
			public static string NgayketthucBhyt = "ngayketthuc_bhyt";

			// Token: 0x04001189 RID: 4489
			public static string NoicapBhyt = "noicap_bhyt";

			// Token: 0x0400118A RID: 4490
			public static string MaNoicapBhyt = "ma_noicap_bhyt";

			// Token: 0x0400118B RID: 4491
			public static string MaDoituongBhyt = "ma_doituong_bhyt";

			// Token: 0x0400118C RID: 4492
			public static string MaNhombhyt = "ma_nhombhyt";

			// Token: 0x0400118D RID: 4493
			public static string TenNhombhyt = "ten_nhombhyt";

			// Token: 0x0400118E RID: 4494
			public static string TenKieukham = "ten_kieukham";

			// Token: 0x0400118F RID: 4495
			public static string SttNhombhyt = "stt_nhombhyt";

			// Token: 0x04001190 RID: 4496
			public static string NgayThanhtoan = "ngay_thanhtoan";

			// Token: 0x04001191 RID: 4497
			public static string MaQuyenloi = "ma_quyenloi";

			// Token: 0x04001192 RID: 4498
			public static string PtramBhytGoc = "ptram_bhyt_goc";

			// Token: 0x04001193 RID: 4499
			public static string NoiDongtrusoKcbbd = "noi_dongtruso_kcbbd";

			// Token: 0x04001194 RID: 4500
			public static string MaKcbbd = "ma_kcbbd";

			// Token: 0x04001195 RID: 4501
			public static string NgayTiepdon = "ngay_tiepdon";

			// Token: 0x04001196 RID: 4502
			public static string SngayTiepdon = "sngay_tiepdon";

			// Token: 0x04001197 RID: 4503
			public static string NguoiTiepdon = "nguoi_tiepdon";

			// Token: 0x04001198 RID: 4504
			public static string TrangthaiNoitru = "trangthai_noitru";

			// Token: 0x04001199 RID: 4505
			public static string TenTrangthaiNoitru = "ten_trangthai_noitru";

			// Token: 0x0400119A RID: 4506
			public static string PtramBhyt = "ptram_bhyt";

			// Token: 0x0400119B RID: 4507
			public static string Locked = "Locked";

			// Token: 0x0400119C RID: 4508
			public static string Cmt = "CMT";

			// Token: 0x0400119D RID: 4509
			public static string SttKham = "stt_kham";

			// Token: 0x0400119E RID: 4510
			public static string LuongCoban = "luong_coban";

			// Token: 0x0400119F RID: 4511
			public static string TrangthaiCapcuu = "trangthai_capcuu";

			// Token: 0x040011A0 RID: 4512
			public static string TrieuChung = "trieu_chung";

			// Token: 0x040011A1 RID: 4513
			public static string DungTuyen = "dung_tuyen";

			// Token: 0x040011A2 RID: 4514
			public static string ChanDoan = "chan_doan";

			// Token: 0x040011A3 RID: 4515
			public static string KetLuan = "ket_luan";

			// Token: 0x040011A4 RID: 4516
			public static string CachTao = "cach_tao";

			// Token: 0x040011A5 RID: 4517
			public static string HuongDieutri = "huong_dieutri";

			// Token: 0x040011A6 RID: 4518
			public static string MabenhChinh = "mabenh_chinh";

			// Token: 0x040011A7 RID: 4519
			public static string MabenhPhu = "mabenh_phu";

			// Token: 0x040011A8 RID: 4520
			public static string HienthiBaocao = "hienthi_baocao";

			// Token: 0x040011A9 RID: 4521
			public static string SoBenhAn = "so_benh_an";

			// Token: 0x040011AA RID: 4522
			public static string SongayDieutri = "songay_dieutri";

			// Token: 0x040011AB RID: 4523
			public static string MaDoituongKcb = "ma_doituong_kcb";

			// Token: 0x040011AC RID: 4524
			public static string IdLoaidoituongKcb = "id_loaidoituong_kcb";

			// Token: 0x040011AD RID: 4525
			public static string IdKhoatiepnhan = "id_khoatiepnhan";

			// Token: 0x040011AE RID: 4526
			public static string SolanKham = "solan_kham";

			// Token: 0x040011AF RID: 4527
			public static string Noitru = "noitru";

			// Token: 0x040011B0 RID: 4528
			public static string Tuoithuc = "tuoithuc";

			// Token: 0x040011B1 RID: 4529
			public static string KieuKham = "kieu_kham";

			// Token: 0x040011B2 RID: 4530
			public static string SoRavien = "so_ravien";

			// Token: 0x040011B3 RID: 4531
			public static string MaKhoaThuchien = "ma_khoa_thuchien";

			// Token: 0x040011B4 RID: 4532
			public static string ChandoanChuyenden = "chandoan_chuyenden";

			// Token: 0x040011B5 RID: 4533
			public static string ChandoanKemtheo = "chandoan_kemtheo";

			// Token: 0x040011B6 RID: 4534
			public static string NguoiKetthuc = "nguoi_ketthuc";

			// Token: 0x040011B7 RID: 4535
			public static string NgayKetthuc = "ngay_ketthuc";

			// Token: 0x040011B8 RID: 4536
			public static string LydoKetthuc = "Lydo_ketthuc";

			// Token: 0x040011B9 RID: 4537
			public static string IdNhapvien = "id_nhapvien";

			// Token: 0x040011BA RID: 4538
			public static string IdRavien = "id_ravien";

			// Token: 0x040011BB RID: 4539
			public static string IdBacsiChuyenvien = "id_bacsi_chuyenvien";

			// Token: 0x040011BC RID: 4540
			public static string NgayRavien = "ngay_ravien";

			// Token: 0x040011BD RID: 4541
			public static string TenBacsiChuyenvien = "ten_bacsi_chuyenvien";

			// Token: 0x040011BE RID: 4542
			public static string TrangthaiNgoaitru = "trangthai_ngoaitru";

			// Token: 0x040011BF RID: 4543
			public static string GiayBhyt = "giay_bhyt";

			// Token: 0x040011C0 RID: 4544
			public static string MadtuongSinhsong = "madtuong_sinhsong";

			// Token: 0x040011C1 RID: 4545
			public static string NgayDu5nam = "ngay_du5nam";

			// Token: 0x040011C2 RID: 4546
			public static string DiaChi = "dia_chi";

			// Token: 0x040011C3 RID: 4547
			public static string DiachiBhyt = "diachi_bhyt";

			// Token: 0x040011C4 RID: 4548
			public static string IdBuong = "id_buong";

			// Token: 0x040011C5 RID: 4549
			public static string IdGiuong = "id_giuong";

			// Token: 0x040011C6 RID: 4550
			public static string NgaytaoLuotkham = "ngaytao_luotkham";

			// Token: 0x040011C7 RID: 4551
			public static string NguoitaoLuotkham = "nguoitao_luotkham";

			// Token: 0x040011C8 RID: 4552
			public static string NgaysuaLuotkham = "ngaysua_luotkham";

			// Token: 0x040011C9 RID: 4553
			public static string NguoisuaLuotkham = "nguoisua_luotkham";

			// Token: 0x040011CA RID: 4554
			public static string MotaThem = "mota_them";

			// Token: 0x040011CB RID: 4555
			public static string KieuBenhnhan = "kieu_benhnhan";

			// Token: 0x040011CC RID: 4556
			public static string TenDoituongKcb = "ten_doituong_kcb";

			// Token: 0x040011CD RID: 4557
			public static string MotaNhapvien = "mota_nhapvien";

			// Token: 0x040011CE RID: 4558
			public static string NgayNhapvien = "ngay_nhapvien";

			// Token: 0x040011CF RID: 4559
			public static string SngayNhapvien = "sngay_nhapvien";

			// Token: 0x040011D0 RID: 4560
			public static string IdKhoanoitru = "id_khoanoitru";

			// Token: 0x040011D1 RID: 4561
			public static string TenNoichuyenden = "ten_noichuyenden";

			// Token: 0x040011D2 RID: 4562
			public static string TenNoichuyendi = "ten_noichuyendi";

			// Token: 0x040011D3 RID: 4563
			public static string TenKhoanoitru = "ten_khoanoitru";

			// Token: 0x040011D4 RID: 4564
			public static string TenBuong = "ten_buong";

			// Token: 0x040011D5 RID: 4565
			public static string TenGiuong = "ten_giuong";

			// Token: 0x040011D6 RID: 4566
			public static string TenKcbbd = "ten_kcbbd";

			// Token: 0x040011D7 RID: 4567
			public static string Stt = "STT";
		}
	}
}
