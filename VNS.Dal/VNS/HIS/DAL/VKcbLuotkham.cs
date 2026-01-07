using System;
using System.ComponentModel;
using System.Data;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200022C RID: 556
	[Serializable]
	public class VKcbLuotkham : ReadOnlyRecord<VKcbLuotkham>, IReadOnlyRecord
	{
		// Token: 0x0600423E RID: 16958 RVA: 0x00103B7C File Offset: 0x00101D7C
		protected static void SetSQLProps()
		{
			VKcbLuotkham.GetTableSchema();
		}

		// Token: 0x17001639 RID: 5689
		// (get) Token: 0x0600423F RID: 16959 RVA: 0x00103B88 File Offset: 0x00101D88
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

		// Token: 0x06004240 RID: 16960 RVA: 0x00103BB8 File Offset: 0x00101DB8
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
				tableColumn43.MaxLength = 255;
				tableColumn43.AutoIncrement = false;
				tableColumn43.IsNullable = true;
				tableColumn43.IsPrimaryKey = false;
				tableColumn43.IsForeignKey = false;
				tableColumn43.IsReadOnly = false;
				table.Columns.Add(tableColumn43);
				TableSchema.TableColumn tableColumn44 = new TableSchema.TableColumn(table);
				tableColumn44.ColumnName = "ten_kieukham";
				tableColumn44.DataType = DbType.String;
				tableColumn44.MaxLength = 255;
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
				tableColumn69.MaxLength = 50;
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
				tableColumn80.DataType = DbType.Int32;
				tableColumn80.MaxLength = 0;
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
				tableColumn82.ColumnName = "chandoan_kemtheo";
				tableColumn82.DataType = DbType.String;
				tableColumn82.MaxLength = 255;
				tableColumn82.AutoIncrement = false;
				tableColumn82.IsNullable = true;
				tableColumn82.IsPrimaryKey = false;
				tableColumn82.IsForeignKey = false;
				tableColumn82.IsReadOnly = false;
				table.Columns.Add(tableColumn82);
				TableSchema.TableColumn tableColumn83 = new TableSchema.TableColumn(table);
				tableColumn83.ColumnName = "nguoi_ketthuc";
				tableColumn83.DataType = DbType.String;
				tableColumn83.MaxLength = 30;
				tableColumn83.AutoIncrement = false;
				tableColumn83.IsNullable = true;
				tableColumn83.IsPrimaryKey = false;
				tableColumn83.IsForeignKey = false;
				tableColumn83.IsReadOnly = false;
				table.Columns.Add(tableColumn83);
				TableSchema.TableColumn tableColumn84 = new TableSchema.TableColumn(table);
				tableColumn84.ColumnName = "ngay_ketthuc";
				tableColumn84.DataType = DbType.DateTime;
				tableColumn84.MaxLength = 0;
				tableColumn84.AutoIncrement = false;
				tableColumn84.IsNullable = true;
				tableColumn84.IsPrimaryKey = false;
				tableColumn84.IsForeignKey = false;
				tableColumn84.IsReadOnly = false;
				table.Columns.Add(tableColumn84);
				TableSchema.TableColumn tableColumn85 = new TableSchema.TableColumn(table);
				tableColumn85.ColumnName = "Lydo_ketthuc";
				tableColumn85.DataType = DbType.String;
				tableColumn85.MaxLength = 50;
				tableColumn85.AutoIncrement = false;
				tableColumn85.IsNullable = true;
				tableColumn85.IsPrimaryKey = false;
				tableColumn85.IsForeignKey = false;
				tableColumn85.IsReadOnly = false;
				table.Columns.Add(tableColumn85);
				TableSchema.TableColumn tableColumn86 = new TableSchema.TableColumn(table);
				tableColumn86.ColumnName = "id_nhapvien";
				tableColumn86.DataType = DbType.Int64;
				tableColumn86.MaxLength = 0;
				tableColumn86.AutoIncrement = false;
				tableColumn86.IsNullable = true;
				tableColumn86.IsPrimaryKey = false;
				tableColumn86.IsForeignKey = false;
				tableColumn86.IsReadOnly = false;
				table.Columns.Add(tableColumn86);
				TableSchema.TableColumn tableColumn87 = new TableSchema.TableColumn(table);
				tableColumn87.ColumnName = "id_ravien";
				tableColumn87.DataType = DbType.Int64;
				tableColumn87.MaxLength = 0;
				tableColumn87.AutoIncrement = false;
				tableColumn87.IsNullable = true;
				tableColumn87.IsPrimaryKey = false;
				tableColumn87.IsForeignKey = false;
				tableColumn87.IsReadOnly = false;
				table.Columns.Add(tableColumn87);
				TableSchema.TableColumn tableColumn88 = new TableSchema.TableColumn(table);
				tableColumn88.ColumnName = "id_bacsi_chuyenvien";
				tableColumn88.DataType = DbType.Int16;
				tableColumn88.MaxLength = 0;
				tableColumn88.AutoIncrement = false;
				tableColumn88.IsNullable = true;
				tableColumn88.IsPrimaryKey = false;
				tableColumn88.IsForeignKey = false;
				tableColumn88.IsReadOnly = false;
				table.Columns.Add(tableColumn88);
				TableSchema.TableColumn tableColumn89 = new TableSchema.TableColumn(table);
				tableColumn89.ColumnName = "ngay_ravien";
				tableColumn89.DataType = DbType.DateTime;
				tableColumn89.MaxLength = 0;
				tableColumn89.AutoIncrement = false;
				tableColumn89.IsNullable = true;
				tableColumn89.IsPrimaryKey = false;
				tableColumn89.IsForeignKey = false;
				tableColumn89.IsReadOnly = false;
				table.Columns.Add(tableColumn89);
				TableSchema.TableColumn tableColumn90 = new TableSchema.TableColumn(table);
				tableColumn90.ColumnName = "ten_bacsi_chuyenvien";
				tableColumn90.DataType = DbType.String;
				tableColumn90.MaxLength = 100;
				tableColumn90.AutoIncrement = false;
				tableColumn90.IsNullable = false;
				tableColumn90.IsPrimaryKey = false;
				tableColumn90.IsForeignKey = false;
				tableColumn90.IsReadOnly = false;
				table.Columns.Add(tableColumn90);
				TableSchema.TableColumn tableColumn91 = new TableSchema.TableColumn(table);
				tableColumn91.ColumnName = "trangthai_ngoaitru";
				tableColumn91.DataType = DbType.Byte;
				tableColumn91.MaxLength = 0;
				tableColumn91.AutoIncrement = false;
				tableColumn91.IsNullable = true;
				tableColumn91.IsPrimaryKey = false;
				tableColumn91.IsForeignKey = false;
				tableColumn91.IsReadOnly = false;
				table.Columns.Add(tableColumn91);
				TableSchema.TableColumn tableColumn92 = new TableSchema.TableColumn(table);
				tableColumn92.ColumnName = "giay_bhyt";
				tableColumn92.DataType = DbType.Byte;
				tableColumn92.MaxLength = 0;
				tableColumn92.AutoIncrement = false;
				tableColumn92.IsNullable = true;
				tableColumn92.IsPrimaryKey = false;
				tableColumn92.IsForeignKey = false;
				tableColumn92.IsReadOnly = false;
				table.Columns.Add(tableColumn92);
				TableSchema.TableColumn tableColumn93 = new TableSchema.TableColumn(table);
				tableColumn93.ColumnName = "madtuong_sinhsong";
				tableColumn93.DataType = DbType.String;
				tableColumn93.MaxLength = 10;
				tableColumn93.AutoIncrement = false;
				tableColumn93.IsNullable = true;
				tableColumn93.IsPrimaryKey = false;
				tableColumn93.IsForeignKey = false;
				tableColumn93.IsReadOnly = false;
				table.Columns.Add(tableColumn93);
				TableSchema.TableColumn tableColumn94 = new TableSchema.TableColumn(table);
				tableColumn94.ColumnName = "dia_chi";
				tableColumn94.DataType = DbType.String;
				tableColumn94.MaxLength = 255;
				tableColumn94.AutoIncrement = false;
				tableColumn94.IsNullable = true;
				tableColumn94.IsPrimaryKey = false;
				tableColumn94.IsForeignKey = false;
				tableColumn94.IsReadOnly = false;
				table.Columns.Add(tableColumn94);
				TableSchema.TableColumn tableColumn95 = new TableSchema.TableColumn(table);
				tableColumn95.ColumnName = "diachi_bhyt";
				tableColumn95.DataType = DbType.String;
				tableColumn95.MaxLength = 255;
				tableColumn95.AutoIncrement = false;
				tableColumn95.IsNullable = true;
				tableColumn95.IsPrimaryKey = false;
				tableColumn95.IsForeignKey = false;
				tableColumn95.IsReadOnly = false;
				table.Columns.Add(tableColumn95);
				TableSchema.TableColumn tableColumn96 = new TableSchema.TableColumn(table);
				tableColumn96.ColumnName = "id_buong";
				tableColumn96.DataType = DbType.Int16;
				tableColumn96.MaxLength = 0;
				tableColumn96.AutoIncrement = false;
				tableColumn96.IsNullable = true;
				tableColumn96.IsPrimaryKey = false;
				tableColumn96.IsForeignKey = false;
				tableColumn96.IsReadOnly = false;
				table.Columns.Add(tableColumn96);
				TableSchema.TableColumn tableColumn97 = new TableSchema.TableColumn(table);
				tableColumn97.ColumnName = "id_giuong";
				tableColumn97.DataType = DbType.Int16;
				tableColumn97.MaxLength = 0;
				tableColumn97.AutoIncrement = false;
				tableColumn97.IsNullable = true;
				tableColumn97.IsPrimaryKey = false;
				tableColumn97.IsForeignKey = false;
				tableColumn97.IsReadOnly = false;
				table.Columns.Add(tableColumn97);
				TableSchema.TableColumn tableColumn98 = new TableSchema.TableColumn(table);
				tableColumn98.ColumnName = "ngaytao_luotkham";
				tableColumn98.DataType = DbType.DateTime;
				tableColumn98.MaxLength = 0;
				tableColumn98.AutoIncrement = false;
				tableColumn98.IsNullable = true;
				tableColumn98.IsPrimaryKey = false;
				tableColumn98.IsForeignKey = false;
				tableColumn98.IsReadOnly = false;
				table.Columns.Add(tableColumn98);
				TableSchema.TableColumn tableColumn99 = new TableSchema.TableColumn(table);
				tableColumn99.ColumnName = "nguoitao_luotkham";
				tableColumn99.DataType = DbType.String;
				tableColumn99.MaxLength = 30;
				tableColumn99.AutoIncrement = false;
				tableColumn99.IsNullable = true;
				tableColumn99.IsPrimaryKey = false;
				tableColumn99.IsForeignKey = false;
				tableColumn99.IsReadOnly = false;
				table.Columns.Add(tableColumn99);
				TableSchema.TableColumn tableColumn100 = new TableSchema.TableColumn(table);
				tableColumn100.ColumnName = "ngaysua_luotkham";
				tableColumn100.DataType = DbType.DateTime;
				tableColumn100.MaxLength = 0;
				tableColumn100.AutoIncrement = false;
				tableColumn100.IsNullable = true;
				tableColumn100.IsPrimaryKey = false;
				tableColumn100.IsForeignKey = false;
				tableColumn100.IsReadOnly = false;
				table.Columns.Add(tableColumn100);
				TableSchema.TableColumn tableColumn101 = new TableSchema.TableColumn(table);
				tableColumn101.ColumnName = "nguoisua_luotkham";
				tableColumn101.DataType = DbType.String;
				tableColumn101.MaxLength = 30;
				tableColumn101.AutoIncrement = false;
				tableColumn101.IsNullable = true;
				tableColumn101.IsPrimaryKey = false;
				tableColumn101.IsForeignKey = false;
				tableColumn101.IsReadOnly = false;
				table.Columns.Add(tableColumn101);
				TableSchema.TableColumn tableColumn102 = new TableSchema.TableColumn(table);
				tableColumn102.ColumnName = "traKQ_Phongchuyenmon";
				tableColumn102.DataType = DbType.Byte;
				tableColumn102.MaxLength = 0;
				tableColumn102.AutoIncrement = false;
				tableColumn102.IsNullable = true;
				tableColumn102.IsPrimaryKey = false;
				tableColumn102.IsForeignKey = false;
				tableColumn102.IsReadOnly = false;
				table.Columns.Add(tableColumn102);
				TableSchema.TableColumn tableColumn103 = new TableSchema.TableColumn(table);
				tableColumn103.ColumnName = "traKQ_Fax";
				tableColumn103.DataType = DbType.Byte;
				tableColumn103.MaxLength = 0;
				tableColumn103.AutoIncrement = false;
				tableColumn103.IsNullable = true;
				tableColumn103.IsPrimaryKey = false;
				tableColumn103.IsForeignKey = false;
				tableColumn103.IsReadOnly = false;
				table.Columns.Add(tableColumn103);
				TableSchema.TableColumn tableColumn104 = new TableSchema.TableColumn(table);
				tableColumn104.ColumnName = "traKQ_Mail";
				tableColumn104.DataType = DbType.Byte;
				tableColumn104.MaxLength = 0;
				tableColumn104.AutoIncrement = false;
				tableColumn104.IsNullable = true;
				tableColumn104.IsPrimaryKey = false;
				tableColumn104.IsForeignKey = false;
				tableColumn104.IsReadOnly = false;
				table.Columns.Add(tableColumn104);
				TableSchema.TableColumn tableColumn105 = new TableSchema.TableColumn(table);
				tableColumn105.ColumnName = "traKQ_Email";
				tableColumn105.DataType = DbType.Byte;
				tableColumn105.MaxLength = 0;
				tableColumn105.AutoIncrement = false;
				tableColumn105.IsNullable = true;
				tableColumn105.IsPrimaryKey = false;
				tableColumn105.IsForeignKey = false;
				tableColumn105.IsReadOnly = false;
				table.Columns.Add(tableColumn105);
				TableSchema.TableColumn tableColumn106 = new TableSchema.TableColumn(table);
				tableColumn106.ColumnName = "sosanh_QCVN";
				tableColumn106.DataType = DbType.Byte;
				tableColumn106.MaxLength = 0;
				tableColumn106.AutoIncrement = false;
				tableColumn106.IsNullable = true;
				tableColumn106.IsPrimaryKey = false;
				tableColumn106.IsForeignKey = false;
				tableColumn106.IsReadOnly = false;
				table.Columns.Add(tableColumn106);
				TableSchema.TableColumn tableColumn107 = new TableSchema.TableColumn(table);
				tableColumn107.ColumnName = "mota_them";
				tableColumn107.DataType = DbType.String;
				tableColumn107.MaxLength = 255;
				tableColumn107.AutoIncrement = false;
				tableColumn107.IsNullable = true;
				tableColumn107.IsPrimaryKey = false;
				tableColumn107.IsForeignKey = false;
				tableColumn107.IsReadOnly = false;
				table.Columns.Add(tableColumn107);
				TableSchema.TableColumn tableColumn108 = new TableSchema.TableColumn(table);
				tableColumn108.ColumnName = "kieu_benhnhan";
				tableColumn108.DataType = DbType.Byte;
				tableColumn108.MaxLength = 0;
				tableColumn108.AutoIncrement = false;
				tableColumn108.IsNullable = true;
				tableColumn108.IsPrimaryKey = false;
				tableColumn108.IsForeignKey = false;
				tableColumn108.IsReadOnly = false;
				table.Columns.Add(tableColumn108);
				TableSchema.TableColumn tableColumn109 = new TableSchema.TableColumn(table);
				tableColumn109.ColumnName = "ten_doituong_kcb";
				tableColumn109.DataType = DbType.String;
				tableColumn109.MaxLength = 100;
				tableColumn109.AutoIncrement = false;
				tableColumn109.IsNullable = true;
				tableColumn109.IsPrimaryKey = false;
				tableColumn109.IsForeignKey = false;
				tableColumn109.IsReadOnly = false;
				table.Columns.Add(tableColumn109);
				TableSchema.TableColumn tableColumn110 = new TableSchema.TableColumn(table);
				tableColumn110.ColumnName = "mota_nhapvien";
				tableColumn110.DataType = DbType.String;
				tableColumn110.MaxLength = 255;
				tableColumn110.AutoIncrement = false;
				tableColumn110.IsNullable = true;
				tableColumn110.IsPrimaryKey = false;
				tableColumn110.IsForeignKey = false;
				tableColumn110.IsReadOnly = false;
				table.Columns.Add(tableColumn110);
				TableSchema.TableColumn tableColumn111 = new TableSchema.TableColumn(table);
				tableColumn111.ColumnName = "ngay_nhapvien";
				tableColumn111.DataType = DbType.DateTime;
				tableColumn111.MaxLength = 0;
				tableColumn111.AutoIncrement = false;
				tableColumn111.IsNullable = true;
				tableColumn111.IsPrimaryKey = false;
				tableColumn111.IsForeignKey = false;
				tableColumn111.IsReadOnly = false;
				table.Columns.Add(tableColumn111);
				TableSchema.TableColumn tableColumn112 = new TableSchema.TableColumn(table);
				tableColumn112.ColumnName = "sngay_nhapvien";
				tableColumn112.DataType = DbType.String;
				tableColumn112.MaxLength = 10;
				tableColumn112.AutoIncrement = false;
				tableColumn112.IsNullable = true;
				tableColumn112.IsPrimaryKey = false;
				tableColumn112.IsForeignKey = false;
				tableColumn112.IsReadOnly = false;
				table.Columns.Add(tableColumn112);
				TableSchema.TableColumn tableColumn113 = new TableSchema.TableColumn(table);
				tableColumn113.ColumnName = "id_khoanoitru";
				tableColumn113.DataType = DbType.Int16;
				tableColumn113.MaxLength = 0;
				tableColumn113.AutoIncrement = false;
				tableColumn113.IsNullable = true;
				tableColumn113.IsPrimaryKey = false;
				tableColumn113.IsForeignKey = false;
				tableColumn113.IsReadOnly = false;
				table.Columns.Add(tableColumn113);
				TableSchema.TableColumn tableColumn114 = new TableSchema.TableColumn(table);
				tableColumn114.ColumnName = "ten_noichuyenden";
				tableColumn114.DataType = DbType.String;
				tableColumn114.MaxLength = 200;
				tableColumn114.AutoIncrement = false;
				tableColumn114.IsNullable = false;
				tableColumn114.IsPrimaryKey = false;
				tableColumn114.IsForeignKey = false;
				tableColumn114.IsReadOnly = false;
				table.Columns.Add(tableColumn114);
				TableSchema.TableColumn tableColumn115 = new TableSchema.TableColumn(table);
				tableColumn115.ColumnName = "ten_noichuyendi";
				tableColumn115.DataType = DbType.String;
				tableColumn115.MaxLength = 200;
				tableColumn115.AutoIncrement = false;
				tableColumn115.IsNullable = false;
				tableColumn115.IsPrimaryKey = false;
				tableColumn115.IsForeignKey = false;
				tableColumn115.IsReadOnly = false;
				table.Columns.Add(tableColumn115);
				TableSchema.TableColumn tableColumn116 = new TableSchema.TableColumn(table);
				tableColumn116.ColumnName = "ten_khoanoitru";
				tableColumn116.DataType = DbType.String;
				tableColumn116.MaxLength = 100;
				tableColumn116.AutoIncrement = false;
				tableColumn116.IsNullable = false;
				tableColumn116.IsPrimaryKey = false;
				tableColumn116.IsForeignKey = false;
				tableColumn116.IsReadOnly = false;
				table.Columns.Add(tableColumn116);
				TableSchema.TableColumn tableColumn117 = new TableSchema.TableColumn(table);
				tableColumn117.ColumnName = "ten_buong";
				tableColumn117.DataType = DbType.String;
				tableColumn117.MaxLength = 50;
				tableColumn117.AutoIncrement = false;
				tableColumn117.IsNullable = false;
				tableColumn117.IsPrimaryKey = false;
				tableColumn117.IsForeignKey = false;
				tableColumn117.IsReadOnly = false;
				table.Columns.Add(tableColumn117);
				TableSchema.TableColumn tableColumn118 = new TableSchema.TableColumn(table);
				tableColumn118.ColumnName = "ten_giuong";
				tableColumn118.DataType = DbType.String;
				tableColumn118.MaxLength = 50;
				tableColumn118.AutoIncrement = false;
				tableColumn118.IsNullable = false;
				tableColumn118.IsPrimaryKey = false;
				tableColumn118.IsForeignKey = false;
				tableColumn118.IsReadOnly = false;
				table.Columns.Add(tableColumn118);
				TableSchema.TableColumn tableColumn119 = new TableSchema.TableColumn(table);
				tableColumn119.ColumnName = "ten_kcbbd";
				tableColumn119.DataType = DbType.String;
				tableColumn119.MaxLength = 100;
				tableColumn119.AutoIncrement = false;
				tableColumn119.IsNullable = true;
				tableColumn119.IsPrimaryKey = false;
				tableColumn119.IsForeignKey = false;
				tableColumn119.IsReadOnly = false;
				table.Columns.Add(tableColumn119);
				TableSchema.TableColumn tableColumn120 = new TableSchema.TableColumn(table);
				tableColumn120.ColumnName = "STT";
				tableColumn120.DataType = DbType.Int64;
				tableColumn120.MaxLength = 0;
				tableColumn120.AutoIncrement = false;
				tableColumn120.IsNullable = true;
				tableColumn120.IsPrimaryKey = false;
				tableColumn120.IsForeignKey = false;
				tableColumn120.IsReadOnly = false;
				table.Columns.Add(tableColumn120);
				RecordBase<VKcbLuotkham>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("v_kcb_luotkham", table);
			}
		}

		// Token: 0x06004241 RID: 16961 RVA: 0x00106AAC File Offset: 0x00104CAC
		public static Query CreateQuery()
		{
			return new Query(VKcbLuotkham.Schema);
		}

		// Token: 0x06004242 RID: 16962 RVA: 0x00106AC8 File Offset: 0x00104CC8
		public VKcbLuotkham()
		{
			VKcbLuotkham.SetSQLProps();
			this.SetDefaults();
			base.MarkNew();
		}

		// Token: 0x06004243 RID: 16963 RVA: 0x00106AE8 File Offset: 0x00104CE8
		public VKcbLuotkham(bool useDatabaseDefaults)
		{
			VKcbLuotkham.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06004244 RID: 16964 RVA: 0x00106B1C File Offset: 0x00104D1C
		public VKcbLuotkham(object keyID)
		{
			VKcbLuotkham.SetSQLProps();
			base.LoadByKey(keyID);
		}

		// Token: 0x06004245 RID: 16965 RVA: 0x00106B35 File Offset: 0x00104D35
		public VKcbLuotkham(string columnName, object columnValue)
		{
			VKcbLuotkham.SetSQLProps();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x1700163A RID: 5690
		// (get) Token: 0x06004246 RID: 16966 RVA: 0x00106B50 File Offset: 0x00104D50
		// (set) Token: 0x06004247 RID: 16967 RVA: 0x00106B6D File Offset: 0x00104D6D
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

		// Token: 0x1700163B RID: 5691
		// (get) Token: 0x06004248 RID: 16968 RVA: 0x00106B84 File Offset: 0x00104D84
		// (set) Token: 0x06004249 RID: 16969 RVA: 0x00106BA1 File Offset: 0x00104DA1
		[XmlAttribute("TenBenhnhan")]
		[Bindable(true)]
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

		// Token: 0x1700163C RID: 5692
		// (get) Token: 0x0600424A RID: 16970 RVA: 0x00106BB4 File Offset: 0x00104DB4
		// (set) Token: 0x0600424B RID: 16971 RVA: 0x00106BD1 File Offset: 0x00104DD1
		[Bindable(true)]
		[XmlAttribute("MaTinhThanhpho")]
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

		// Token: 0x1700163D RID: 5693
		// (get) Token: 0x0600424C RID: 16972 RVA: 0x00106BE4 File Offset: 0x00104DE4
		// (set) Token: 0x0600424D RID: 16973 RVA: 0x00106C01 File Offset: 0x00104E01
		[Bindable(true)]
		[XmlAttribute("MaQuanhuyen")]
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

		// Token: 0x1700163E RID: 5694
		// (get) Token: 0x0600424E RID: 16974 RVA: 0x00106C14 File Offset: 0x00104E14
		// (set) Token: 0x0600424F RID: 16975 RVA: 0x00106C31 File Offset: 0x00104E31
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

		// Token: 0x1700163F RID: 5695
		// (get) Token: 0x06004250 RID: 16976 RVA: 0x00106C48 File Offset: 0x00104E48
		// (set) Token: 0x06004251 RID: 16977 RVA: 0x00106C65 File Offset: 0x00104E65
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

		// Token: 0x17001640 RID: 5696
		// (get) Token: 0x06004252 RID: 16978 RVA: 0x00106C7C File Offset: 0x00104E7C
		// (set) Token: 0x06004253 RID: 16979 RVA: 0x00106C99 File Offset: 0x00104E99
		[XmlAttribute("SngaySinh")]
		[Bindable(true)]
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

		// Token: 0x17001641 RID: 5697
		// (get) Token: 0x06004254 RID: 16980 RVA: 0x00106CAC File Offset: 0x00104EAC
		// (set) Token: 0x06004255 RID: 16981 RVA: 0x00106CC9 File Offset: 0x00104EC9
		[Bindable(true)]
		[XmlAttribute("Tuoi")]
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

		// Token: 0x17001642 RID: 5698
		// (get) Token: 0x06004256 RID: 16982 RVA: 0x00106CE0 File Offset: 0x00104EE0
		// (set) Token: 0x06004257 RID: 16983 RVA: 0x00106CFD File Offset: 0x00104EFD
		[XmlAttribute("LoaiTuoi")]
		[Bindable(true)]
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

		// Token: 0x17001643 RID: 5699
		// (get) Token: 0x06004258 RID: 16984 RVA: 0x00106D14 File Offset: 0x00104F14
		// (set) Token: 0x06004259 RID: 16985 RVA: 0x00106D31 File Offset: 0x00104F31
		[XmlAttribute("SoTiemchungQg")]
		[Bindable(true)]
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

		// Token: 0x17001644 RID: 5700
		// (get) Token: 0x0600425A RID: 16986 RVA: 0x00106D44 File Offset: 0x00104F44
		// (set) Token: 0x0600425B RID: 16987 RVA: 0x00106D61 File Offset: 0x00104F61
		[Bindable(true)]
		[XmlAttribute("IdGioitinh")]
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

		// Token: 0x17001645 RID: 5701
		// (get) Token: 0x0600425C RID: 16988 RVA: 0x00106D78 File Offset: 0x00104F78
		// (set) Token: 0x0600425D RID: 16989 RVA: 0x00106D95 File Offset: 0x00104F95
		[XmlAttribute("GioiTinh")]
		[Bindable(true)]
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

		// Token: 0x17001646 RID: 5702
		// (get) Token: 0x0600425E RID: 16990 RVA: 0x00106DA8 File Offset: 0x00104FA8
		// (set) Token: 0x0600425F RID: 16991 RVA: 0x00106DC5 File Offset: 0x00104FC5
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

		// Token: 0x17001647 RID: 5703
		// (get) Token: 0x06004260 RID: 16992 RVA: 0x00106DD8 File Offset: 0x00104FD8
		// (set) Token: 0x06004261 RID: 16993 RVA: 0x00106DF5 File Offset: 0x00104FF5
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

		// Token: 0x17001648 RID: 5704
		// (get) Token: 0x06004262 RID: 16994 RVA: 0x00106E08 File Offset: 0x00105008
		// (set) Token: 0x06004263 RID: 16995 RVA: 0x00106E25 File Offset: 0x00105025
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

		// Token: 0x17001649 RID: 5705
		// (get) Token: 0x06004264 RID: 16996 RVA: 0x00106E3C File Offset: 0x0010503C
		// (set) Token: 0x06004265 RID: 16997 RVA: 0x00106E59 File Offset: 0x00105059
		[XmlAttribute("DienThoai")]
		[Bindable(true)]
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

		// Token: 0x1700164A RID: 5706
		// (get) Token: 0x06004266 RID: 16998 RVA: 0x00106E6C File Offset: 0x0010506C
		// (set) Token: 0x06004267 RID: 16999 RVA: 0x00106E89 File Offset: 0x00105089
		[Bindable(true)]
		[XmlAttribute("Email")]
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

		// Token: 0x1700164B RID: 5707
		// (get) Token: 0x06004268 RID: 17000 RVA: 0x00106E9C File Offset: 0x0010509C
		// (set) Token: 0x06004269 RID: 17001 RVA: 0x00106EB9 File Offset: 0x001050B9
		[Bindable(true)]
		[XmlAttribute("NgayTiepdonLandau")]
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

		// Token: 0x1700164C RID: 5708
		// (get) Token: 0x0600426A RID: 17002 RVA: 0x00106ED0 File Offset: 0x001050D0
		// (set) Token: 0x0600426B RID: 17003 RVA: 0x00106EED File Offset: 0x001050ED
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

		// Token: 0x1700164D RID: 5709
		// (get) Token: 0x0600426C RID: 17004 RVA: 0x00106F00 File Offset: 0x00105100
		// (set) Token: 0x0600426D RID: 17005 RVA: 0x00106F1D File Offset: 0x0010511D
		[XmlAttribute("DanToc")]
		[Bindable(true)]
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

		// Token: 0x1700164E RID: 5710
		// (get) Token: 0x0600426E RID: 17006 RVA: 0x00106F30 File Offset: 0x00105130
		// (set) Token: 0x0600426F RID: 17007 RVA: 0x00106F4D File Offset: 0x0010514D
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

		// Token: 0x1700164F RID: 5711
		// (get) Token: 0x06004270 RID: 17008 RVA: 0x00106F60 File Offset: 0x00105160
		// (set) Token: 0x06004271 RID: 17009 RVA: 0x00106F7D File Offset: 0x0010517D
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

		// Token: 0x17001650 RID: 5712
		// (get) Token: 0x06004272 RID: 17010 RVA: 0x00106F94 File Offset: 0x00105194
		// (set) Token: 0x06004273 RID: 17011 RVA: 0x00106FB1 File Offset: 0x001051B1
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

		// Token: 0x17001651 RID: 5713
		// (get) Token: 0x06004274 RID: 17012 RVA: 0x00106FC8 File Offset: 0x001051C8
		// (set) Token: 0x06004275 RID: 17013 RVA: 0x00106FE5 File Offset: 0x001051E5
		[Bindable(true)]
		[XmlAttribute("NguoiSua")]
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

		// Token: 0x17001652 RID: 5714
		// (get) Token: 0x06004276 RID: 17014 RVA: 0x00106FF8 File Offset: 0x001051F8
		// (set) Token: 0x06004277 RID: 17015 RVA: 0x00107015 File Offset: 0x00105215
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

		// Token: 0x17001653 RID: 5715
		// (get) Token: 0x06004278 RID: 17016 RVA: 0x00107028 File Offset: 0x00105228
		// (set) Token: 0x06004279 RID: 17017 RVA: 0x00107045 File Offset: 0x00105245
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

		// Token: 0x17001654 RID: 5716
		// (get) Token: 0x0600427A RID: 17018 RVA: 0x00107058 File Offset: 0x00105258
		// (set) Token: 0x0600427B RID: 17019 RVA: 0x00107075 File Offset: 0x00105275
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

		// Token: 0x17001655 RID: 5717
		// (get) Token: 0x0600427C RID: 17020 RVA: 0x0010708C File Offset: 0x0010528C
		// (set) Token: 0x0600427D RID: 17021 RVA: 0x001070A9 File Offset: 0x001052A9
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

		// Token: 0x17001656 RID: 5718
		// (get) Token: 0x0600427E RID: 17022 RVA: 0x001070C0 File Offset: 0x001052C0
		// (set) Token: 0x0600427F RID: 17023 RVA: 0x001070DD File Offset: 0x001052DD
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

		// Token: 0x17001657 RID: 5719
		// (get) Token: 0x06004280 RID: 17024 RVA: 0x001070F4 File Offset: 0x001052F4
		// (set) Token: 0x06004281 RID: 17025 RVA: 0x00107111 File Offset: 0x00105311
		[Bindable(true)]
		[XmlAttribute("IdBenhvienDen")]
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

		// Token: 0x17001658 RID: 5720
		// (get) Token: 0x06004282 RID: 17026 RVA: 0x00107128 File Offset: 0x00105328
		// (set) Token: 0x06004283 RID: 17027 RVA: 0x00107145 File Offset: 0x00105345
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

		// Token: 0x17001659 RID: 5721
		// (get) Token: 0x06004284 RID: 17028 RVA: 0x0010715C File Offset: 0x0010535C
		// (set) Token: 0x06004285 RID: 17029 RVA: 0x00107179 File Offset: 0x00105379
		[XmlAttribute("NguoiLienhe")]
		[Bindable(true)]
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

		// Token: 0x1700165A RID: 5722
		// (get) Token: 0x06004286 RID: 17030 RVA: 0x0010718C File Offset: 0x0010538C
		// (set) Token: 0x06004287 RID: 17031 RVA: 0x001071A9 File Offset: 0x001053A9
		[Bindable(true)]
		[XmlAttribute("DienthoaiLienhe")]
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

		// Token: 0x1700165B RID: 5723
		// (get) Token: 0x06004288 RID: 17032 RVA: 0x001071BC File Offset: 0x001053BC
		// (set) Token: 0x06004289 RID: 17033 RVA: 0x001071D9 File Offset: 0x001053D9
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

		// Token: 0x1700165C RID: 5724
		// (get) Token: 0x0600428A RID: 17034 RVA: 0x001071EC File Offset: 0x001053EC
		// (set) Token: 0x0600428B RID: 17035 RVA: 0x00107209 File Offset: 0x00105409
		[Bindable(true)]
		[XmlAttribute("Fax")]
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

		// Token: 0x1700165D RID: 5725
		// (get) Token: 0x0600428C RID: 17036 RVA: 0x0010721C File Offset: 0x0010541C
		// (set) Token: 0x0600428D RID: 17037 RVA: 0x00107239 File Offset: 0x00105439
		[Bindable(true)]
		[XmlAttribute("MatheBhyt")]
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

		// Token: 0x1700165E RID: 5726
		// (get) Token: 0x0600428E RID: 17038 RVA: 0x0010724C File Offset: 0x0010544C
		// (set) Token: 0x0600428F RID: 17039 RVA: 0x00107269 File Offset: 0x00105469
		[Bindable(true)]
		[XmlAttribute("NgaybatdauBhyt")]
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

		// Token: 0x1700165F RID: 5727
		// (get) Token: 0x06004290 RID: 17040 RVA: 0x00107280 File Offset: 0x00105480
		// (set) Token: 0x06004291 RID: 17041 RVA: 0x0010729D File Offset: 0x0010549D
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

		// Token: 0x17001660 RID: 5728
		// (get) Token: 0x06004292 RID: 17042 RVA: 0x001072B4 File Offset: 0x001054B4
		// (set) Token: 0x06004293 RID: 17043 RVA: 0x001072D1 File Offset: 0x001054D1
		[Bindable(true)]
		[XmlAttribute("NoicapBhyt")]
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

		// Token: 0x17001661 RID: 5729
		// (get) Token: 0x06004294 RID: 17044 RVA: 0x001072E4 File Offset: 0x001054E4
		// (set) Token: 0x06004295 RID: 17045 RVA: 0x00107301 File Offset: 0x00105501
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

		// Token: 0x17001662 RID: 5730
		// (get) Token: 0x06004296 RID: 17046 RVA: 0x00107314 File Offset: 0x00105514
		// (set) Token: 0x06004297 RID: 17047 RVA: 0x00107331 File Offset: 0x00105531
		[Bindable(true)]
		[XmlAttribute("MaDoituongBhyt")]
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

		// Token: 0x17001663 RID: 5731
		// (get) Token: 0x06004298 RID: 17048 RVA: 0x00107344 File Offset: 0x00105544
		// (set) Token: 0x06004299 RID: 17049 RVA: 0x00107361 File Offset: 0x00105561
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

		// Token: 0x17001664 RID: 5732
		// (get) Token: 0x0600429A RID: 17050 RVA: 0x00107374 File Offset: 0x00105574
		// (set) Token: 0x0600429B RID: 17051 RVA: 0x00107391 File Offset: 0x00105591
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

		// Token: 0x17001665 RID: 5733
		// (get) Token: 0x0600429C RID: 17052 RVA: 0x001073A4 File Offset: 0x001055A4
		// (set) Token: 0x0600429D RID: 17053 RVA: 0x001073C1 File Offset: 0x001055C1
		[Bindable(true)]
		[XmlAttribute("TenKieukham")]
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

		// Token: 0x17001666 RID: 5734
		// (get) Token: 0x0600429E RID: 17054 RVA: 0x001073D4 File Offset: 0x001055D4
		// (set) Token: 0x0600429F RID: 17055 RVA: 0x001073F1 File Offset: 0x001055F1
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

		// Token: 0x17001667 RID: 5735
		// (get) Token: 0x060042A0 RID: 17056 RVA: 0x00107408 File Offset: 0x00105608
		// (set) Token: 0x060042A1 RID: 17057 RVA: 0x00107425 File Offset: 0x00105625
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

		// Token: 0x17001668 RID: 5736
		// (get) Token: 0x060042A2 RID: 17058 RVA: 0x0010743C File Offset: 0x0010563C
		// (set) Token: 0x060042A3 RID: 17059 RVA: 0x00107459 File Offset: 0x00105659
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

		// Token: 0x17001669 RID: 5737
		// (get) Token: 0x060042A4 RID: 17060 RVA: 0x00107470 File Offset: 0x00105670
		// (set) Token: 0x060042A5 RID: 17061 RVA: 0x0010748D File Offset: 0x0010568D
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

		// Token: 0x1700166A RID: 5738
		// (get) Token: 0x060042A6 RID: 17062 RVA: 0x001074A4 File Offset: 0x001056A4
		// (set) Token: 0x060042A7 RID: 17063 RVA: 0x001074C1 File Offset: 0x001056C1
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

		// Token: 0x1700166B RID: 5739
		// (get) Token: 0x060042A8 RID: 17064 RVA: 0x001074D4 File Offset: 0x001056D4
		// (set) Token: 0x060042A9 RID: 17065 RVA: 0x001074F1 File Offset: 0x001056F1
		[Bindable(true)]
		[XmlAttribute("MaKcbbd")]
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

		// Token: 0x1700166C RID: 5740
		// (get) Token: 0x060042AA RID: 17066 RVA: 0x00107504 File Offset: 0x00105704
		// (set) Token: 0x060042AB RID: 17067 RVA: 0x00107521 File Offset: 0x00105721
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

		// Token: 0x1700166D RID: 5741
		// (get) Token: 0x060042AC RID: 17068 RVA: 0x00107538 File Offset: 0x00105738
		// (set) Token: 0x060042AD RID: 17069 RVA: 0x00107555 File Offset: 0x00105755
		[Bindable(true)]
		[XmlAttribute("SngayTiepdon")]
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

		// Token: 0x1700166E RID: 5742
		// (get) Token: 0x060042AE RID: 17070 RVA: 0x0010756C File Offset: 0x0010576C
		// (set) Token: 0x060042AF RID: 17071 RVA: 0x00107589 File Offset: 0x00105789
		[Bindable(true)]
		[XmlAttribute("NguoiTiepdon")]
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

		// Token: 0x1700166F RID: 5743
		// (get) Token: 0x060042B0 RID: 17072 RVA: 0x0010759C File Offset: 0x0010579C
		// (set) Token: 0x060042B1 RID: 17073 RVA: 0x001075B9 File Offset: 0x001057B9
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

		// Token: 0x17001670 RID: 5744
		// (get) Token: 0x060042B2 RID: 17074 RVA: 0x001075D0 File Offset: 0x001057D0
		// (set) Token: 0x060042B3 RID: 17075 RVA: 0x001075ED File Offset: 0x001057ED
		[Bindable(true)]
		[XmlAttribute("TenTrangthaiNoitru")]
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

		// Token: 0x17001671 RID: 5745
		// (get) Token: 0x060042B4 RID: 17076 RVA: 0x00107600 File Offset: 0x00105800
		// (set) Token: 0x060042B5 RID: 17077 RVA: 0x0010761D File Offset: 0x0010581D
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

		// Token: 0x17001672 RID: 5746
		// (get) Token: 0x060042B6 RID: 17078 RVA: 0x00107634 File Offset: 0x00105834
		// (set) Token: 0x060042B7 RID: 17079 RVA: 0x00107651 File Offset: 0x00105851
		[Bindable(true)]
		[XmlAttribute("Locked")]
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

		// Token: 0x17001673 RID: 5747
		// (get) Token: 0x060042B8 RID: 17080 RVA: 0x00107668 File Offset: 0x00105868
		// (set) Token: 0x060042B9 RID: 17081 RVA: 0x00107685 File Offset: 0x00105885
		[Bindable(true)]
		[XmlAttribute("Cmt")]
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

		// Token: 0x17001674 RID: 5748
		// (get) Token: 0x060042BA RID: 17082 RVA: 0x00107698 File Offset: 0x00105898
		// (set) Token: 0x060042BB RID: 17083 RVA: 0x001076B5 File Offset: 0x001058B5
		[Bindable(true)]
		[XmlAttribute("SttKham")]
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

		// Token: 0x17001675 RID: 5749
		// (get) Token: 0x060042BC RID: 17084 RVA: 0x001076CC File Offset: 0x001058CC
		// (set) Token: 0x060042BD RID: 17085 RVA: 0x001076E9 File Offset: 0x001058E9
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

		// Token: 0x17001676 RID: 5750
		// (get) Token: 0x060042BE RID: 17086 RVA: 0x00107700 File Offset: 0x00105900
		// (set) Token: 0x060042BF RID: 17087 RVA: 0x0010771D File Offset: 0x0010591D
		[Bindable(true)]
		[XmlAttribute("TrangthaiCapcuu")]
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

		// Token: 0x17001677 RID: 5751
		// (get) Token: 0x060042C0 RID: 17088 RVA: 0x00107734 File Offset: 0x00105934
		// (set) Token: 0x060042C1 RID: 17089 RVA: 0x00107751 File Offset: 0x00105951
		[Bindable(true)]
		[XmlAttribute("TrieuChung")]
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

		// Token: 0x17001678 RID: 5752
		// (get) Token: 0x060042C2 RID: 17090 RVA: 0x00107764 File Offset: 0x00105964
		// (set) Token: 0x060042C3 RID: 17091 RVA: 0x00107781 File Offset: 0x00105981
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

		// Token: 0x17001679 RID: 5753
		// (get) Token: 0x060042C4 RID: 17092 RVA: 0x00107798 File Offset: 0x00105998
		// (set) Token: 0x060042C5 RID: 17093 RVA: 0x001077B5 File Offset: 0x001059B5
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

		// Token: 0x1700167A RID: 5754
		// (get) Token: 0x060042C6 RID: 17094 RVA: 0x001077C8 File Offset: 0x001059C8
		// (set) Token: 0x060042C7 RID: 17095 RVA: 0x001077E5 File Offset: 0x001059E5
		[Bindable(true)]
		[XmlAttribute("KetLuan")]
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

		// Token: 0x1700167B RID: 5755
		// (get) Token: 0x060042C8 RID: 17096 RVA: 0x001077F8 File Offset: 0x001059F8
		// (set) Token: 0x060042C9 RID: 17097 RVA: 0x00107815 File Offset: 0x00105A15
		[Bindable(true)]
		[XmlAttribute("CachTao")]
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

		// Token: 0x1700167C RID: 5756
		// (get) Token: 0x060042CA RID: 17098 RVA: 0x0010782C File Offset: 0x00105A2C
		// (set) Token: 0x060042CB RID: 17099 RVA: 0x00107849 File Offset: 0x00105A49
		[Bindable(true)]
		[XmlAttribute("HuongDieutri")]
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

		// Token: 0x1700167D RID: 5757
		// (get) Token: 0x060042CC RID: 17100 RVA: 0x0010785C File Offset: 0x00105A5C
		// (set) Token: 0x060042CD RID: 17101 RVA: 0x00107879 File Offset: 0x00105A79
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

		// Token: 0x1700167E RID: 5758
		// (get) Token: 0x060042CE RID: 17102 RVA: 0x0010788C File Offset: 0x00105A8C
		// (set) Token: 0x060042CF RID: 17103 RVA: 0x001078A9 File Offset: 0x00105AA9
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

		// Token: 0x1700167F RID: 5759
		// (get) Token: 0x060042D0 RID: 17104 RVA: 0x001078BC File Offset: 0x00105ABC
		// (set) Token: 0x060042D1 RID: 17105 RVA: 0x001078D9 File Offset: 0x00105AD9
		[Bindable(true)]
		[XmlAttribute("HienthiBaocao")]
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

		// Token: 0x17001680 RID: 5760
		// (get) Token: 0x060042D2 RID: 17106 RVA: 0x001078F0 File Offset: 0x00105AF0
		// (set) Token: 0x060042D3 RID: 17107 RVA: 0x0010790D File Offset: 0x00105B0D
		[Bindable(true)]
		[XmlAttribute("SoBenhAn")]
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

		// Token: 0x17001681 RID: 5761
		// (get) Token: 0x060042D4 RID: 17108 RVA: 0x00107920 File Offset: 0x00105B20
		// (set) Token: 0x060042D5 RID: 17109 RVA: 0x0010793D File Offset: 0x00105B3D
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

		// Token: 0x17001682 RID: 5762
		// (get) Token: 0x060042D6 RID: 17110 RVA: 0x00107954 File Offset: 0x00105B54
		// (set) Token: 0x060042D7 RID: 17111 RVA: 0x00107971 File Offset: 0x00105B71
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

		// Token: 0x17001683 RID: 5763
		// (get) Token: 0x060042D8 RID: 17112 RVA: 0x00107984 File Offset: 0x00105B84
		// (set) Token: 0x060042D9 RID: 17113 RVA: 0x001079A1 File Offset: 0x00105BA1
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

		// Token: 0x17001684 RID: 5764
		// (get) Token: 0x060042DA RID: 17114 RVA: 0x001079B8 File Offset: 0x00105BB8
		// (set) Token: 0x060042DB RID: 17115 RVA: 0x001079D5 File Offset: 0x00105BD5
		[XmlAttribute("IdKhoatiepnhan")]
		[Bindable(true)]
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

		// Token: 0x17001685 RID: 5765
		// (get) Token: 0x060042DC RID: 17116 RVA: 0x001079EC File Offset: 0x00105BEC
		// (set) Token: 0x060042DD RID: 17117 RVA: 0x00107A09 File Offset: 0x00105C09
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

		// Token: 0x17001686 RID: 5766
		// (get) Token: 0x060042DE RID: 17118 RVA: 0x00107A20 File Offset: 0x00105C20
		// (set) Token: 0x060042DF RID: 17119 RVA: 0x00107A3D File Offset: 0x00105C3D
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

		// Token: 0x17001687 RID: 5767
		// (get) Token: 0x060042E0 RID: 17120 RVA: 0x00107A54 File Offset: 0x00105C54
		// (set) Token: 0x060042E1 RID: 17121 RVA: 0x00107A71 File Offset: 0x00105C71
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

		// Token: 0x17001688 RID: 5768
		// (get) Token: 0x060042E2 RID: 17122 RVA: 0x00107A88 File Offset: 0x00105C88
		// (set) Token: 0x060042E3 RID: 17123 RVA: 0x00107AA5 File Offset: 0x00105CA5
		[XmlAttribute("KieuKham")]
		[Bindable(true)]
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

		// Token: 0x17001689 RID: 5769
		// (get) Token: 0x060042E4 RID: 17124 RVA: 0x00107AB8 File Offset: 0x00105CB8
		// (set) Token: 0x060042E5 RID: 17125 RVA: 0x00107AD5 File Offset: 0x00105CD5
		[XmlAttribute("SoRavien")]
		[Bindable(true)]
		public int? SoRavien
		{
			get
			{
				return this.GetColumnValue<int?>("so_ravien");
			}
			set
			{
				base.SetColumnValue("so_ravien", value);
			}
		}

		// Token: 0x1700168A RID: 5770
		// (get) Token: 0x060042E6 RID: 17126 RVA: 0x00107AEC File Offset: 0x00105CEC
		// (set) Token: 0x060042E7 RID: 17127 RVA: 0x00107B09 File Offset: 0x00105D09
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

		// Token: 0x1700168B RID: 5771
		// (get) Token: 0x060042E8 RID: 17128 RVA: 0x00107B1C File Offset: 0x00105D1C
		// (set) Token: 0x060042E9 RID: 17129 RVA: 0x00107B39 File Offset: 0x00105D39
		[XmlAttribute("ChandoanKemtheo")]
		[Bindable(true)]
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

		// Token: 0x1700168C RID: 5772
		// (get) Token: 0x060042EA RID: 17130 RVA: 0x00107B4C File Offset: 0x00105D4C
		// (set) Token: 0x060042EB RID: 17131 RVA: 0x00107B69 File Offset: 0x00105D69
		[Bindable(true)]
		[XmlAttribute("NguoiKetthuc")]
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

		// Token: 0x1700168D RID: 5773
		// (get) Token: 0x060042EC RID: 17132 RVA: 0x00107B7C File Offset: 0x00105D7C
		// (set) Token: 0x060042ED RID: 17133 RVA: 0x00107B99 File Offset: 0x00105D99
		[XmlAttribute("NgayKetthuc")]
		[Bindable(true)]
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

		// Token: 0x1700168E RID: 5774
		// (get) Token: 0x060042EE RID: 17134 RVA: 0x00107BB0 File Offset: 0x00105DB0
		// (set) Token: 0x060042EF RID: 17135 RVA: 0x00107BCD File Offset: 0x00105DCD
		[Bindable(true)]
		[XmlAttribute("LydoKetthuc")]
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

		// Token: 0x1700168F RID: 5775
		// (get) Token: 0x060042F0 RID: 17136 RVA: 0x00107BE0 File Offset: 0x00105DE0
		// (set) Token: 0x060042F1 RID: 17137 RVA: 0x00107BFD File Offset: 0x00105DFD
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

		// Token: 0x17001690 RID: 5776
		// (get) Token: 0x060042F2 RID: 17138 RVA: 0x00107C14 File Offset: 0x00105E14
		// (set) Token: 0x060042F3 RID: 17139 RVA: 0x00107C31 File Offset: 0x00105E31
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

		// Token: 0x17001691 RID: 5777
		// (get) Token: 0x060042F4 RID: 17140 RVA: 0x00107C48 File Offset: 0x00105E48
		// (set) Token: 0x060042F5 RID: 17141 RVA: 0x00107C65 File Offset: 0x00105E65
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

		// Token: 0x17001692 RID: 5778
		// (get) Token: 0x060042F6 RID: 17142 RVA: 0x00107C7C File Offset: 0x00105E7C
		// (set) Token: 0x060042F7 RID: 17143 RVA: 0x00107C99 File Offset: 0x00105E99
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

		// Token: 0x17001693 RID: 5779
		// (get) Token: 0x060042F8 RID: 17144 RVA: 0x00107CB0 File Offset: 0x00105EB0
		// (set) Token: 0x060042F9 RID: 17145 RVA: 0x00107CCD File Offset: 0x00105ECD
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

		// Token: 0x17001694 RID: 5780
		// (get) Token: 0x060042FA RID: 17146 RVA: 0x00107CE0 File Offset: 0x00105EE0
		// (set) Token: 0x060042FB RID: 17147 RVA: 0x00107CFD File Offset: 0x00105EFD
		[Bindable(true)]
		[XmlAttribute("TrangthaiNgoaitru")]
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

		// Token: 0x17001695 RID: 5781
		// (get) Token: 0x060042FC RID: 17148 RVA: 0x00107D14 File Offset: 0x00105F14
		// (set) Token: 0x060042FD RID: 17149 RVA: 0x00107D31 File Offset: 0x00105F31
		[XmlAttribute("GiayBhyt")]
		[Bindable(true)]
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

		// Token: 0x17001696 RID: 5782
		// (get) Token: 0x060042FE RID: 17150 RVA: 0x00107D48 File Offset: 0x00105F48
		// (set) Token: 0x060042FF RID: 17151 RVA: 0x00107D65 File Offset: 0x00105F65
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

		// Token: 0x17001697 RID: 5783
		// (get) Token: 0x06004300 RID: 17152 RVA: 0x00107D78 File Offset: 0x00105F78
		// (set) Token: 0x06004301 RID: 17153 RVA: 0x00107D95 File Offset: 0x00105F95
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

		// Token: 0x17001698 RID: 5784
		// (get) Token: 0x06004302 RID: 17154 RVA: 0x00107DA8 File Offset: 0x00105FA8
		// (set) Token: 0x06004303 RID: 17155 RVA: 0x00107DC5 File Offset: 0x00105FC5
		[XmlAttribute("DiachiBhyt")]
		[Bindable(true)]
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

		// Token: 0x17001699 RID: 5785
		// (get) Token: 0x06004304 RID: 17156 RVA: 0x00107DD8 File Offset: 0x00105FD8
		// (set) Token: 0x06004305 RID: 17157 RVA: 0x00107DF5 File Offset: 0x00105FF5
		[Bindable(true)]
		[XmlAttribute("IdBuong")]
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

		// Token: 0x1700169A RID: 5786
		// (get) Token: 0x06004306 RID: 17158 RVA: 0x00107E0C File Offset: 0x0010600C
		// (set) Token: 0x06004307 RID: 17159 RVA: 0x00107E29 File Offset: 0x00106029
		[XmlAttribute("IdGiuong")]
		[Bindable(true)]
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

		// Token: 0x1700169B RID: 5787
		// (get) Token: 0x06004308 RID: 17160 RVA: 0x00107E40 File Offset: 0x00106040
		// (set) Token: 0x06004309 RID: 17161 RVA: 0x00107E5D File Offset: 0x0010605D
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

		// Token: 0x1700169C RID: 5788
		// (get) Token: 0x0600430A RID: 17162 RVA: 0x00107E74 File Offset: 0x00106074
		// (set) Token: 0x0600430B RID: 17163 RVA: 0x00107E91 File Offset: 0x00106091
		[XmlAttribute("NguoitaoLuotkham")]
		[Bindable(true)]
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

		// Token: 0x1700169D RID: 5789
		// (get) Token: 0x0600430C RID: 17164 RVA: 0x00107EA4 File Offset: 0x001060A4
		// (set) Token: 0x0600430D RID: 17165 RVA: 0x00107EC1 File Offset: 0x001060C1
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

		// Token: 0x1700169E RID: 5790
		// (get) Token: 0x0600430E RID: 17166 RVA: 0x00107ED8 File Offset: 0x001060D8
		// (set) Token: 0x0600430F RID: 17167 RVA: 0x00107EF5 File Offset: 0x001060F5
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

		// Token: 0x1700169F RID: 5791
		// (get) Token: 0x06004310 RID: 17168 RVA: 0x00107F08 File Offset: 0x00106108
		// (set) Token: 0x06004311 RID: 17169 RVA: 0x00107F25 File Offset: 0x00106125
		[Bindable(true)]
		[XmlAttribute("TraKQPhongchuyenmon")]
		public byte? TraKQPhongchuyenmon
		{
			get
			{
				return this.GetColumnValue<byte?>("traKQ_Phongchuyenmon");
			}
			set
			{
				base.SetColumnValue("traKQ_Phongchuyenmon", value);
			}
		}

		// Token: 0x170016A0 RID: 5792
		// (get) Token: 0x06004312 RID: 17170 RVA: 0x00107F3C File Offset: 0x0010613C
		// (set) Token: 0x06004313 RID: 17171 RVA: 0x00107F59 File Offset: 0x00106159
		[XmlAttribute("TraKQFax")]
		[Bindable(true)]
		public byte? TraKQFax
		{
			get
			{
				return this.GetColumnValue<byte?>("traKQ_Fax");
			}
			set
			{
				base.SetColumnValue("traKQ_Fax", value);
			}
		}

		// Token: 0x170016A1 RID: 5793
		// (get) Token: 0x06004314 RID: 17172 RVA: 0x00107F70 File Offset: 0x00106170
		// (set) Token: 0x06004315 RID: 17173 RVA: 0x00107F8D File Offset: 0x0010618D
		[Bindable(true)]
		[XmlAttribute("TraKQMail")]
		public byte? TraKQMail
		{
			get
			{
				return this.GetColumnValue<byte?>("traKQ_Mail");
			}
			set
			{
				base.SetColumnValue("traKQ_Mail", value);
			}
		}

		// Token: 0x170016A2 RID: 5794
		// (get) Token: 0x06004316 RID: 17174 RVA: 0x00107FA4 File Offset: 0x001061A4
		// (set) Token: 0x06004317 RID: 17175 RVA: 0x00107FC1 File Offset: 0x001061C1
		[Bindable(true)]
		[XmlAttribute("TraKQEmail")]
		public byte? TraKQEmail
		{
			get
			{
				return this.GetColumnValue<byte?>("traKQ_Email");
			}
			set
			{
				base.SetColumnValue("traKQ_Email", value);
			}
		}

		// Token: 0x170016A3 RID: 5795
		// (get) Token: 0x06004318 RID: 17176 RVA: 0x00107FD8 File Offset: 0x001061D8
		// (set) Token: 0x06004319 RID: 17177 RVA: 0x00107FF5 File Offset: 0x001061F5
		[Bindable(true)]
		[XmlAttribute("SosanhQcvn")]
		public byte? SosanhQcvn
		{
			get
			{
				return this.GetColumnValue<byte?>("sosanh_QCVN");
			}
			set
			{
				base.SetColumnValue("sosanh_QCVN", value);
			}
		}

		// Token: 0x170016A4 RID: 5796
		// (get) Token: 0x0600431A RID: 17178 RVA: 0x0010800C File Offset: 0x0010620C
		// (set) Token: 0x0600431B RID: 17179 RVA: 0x00108029 File Offset: 0x00106229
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

		// Token: 0x170016A5 RID: 5797
		// (get) Token: 0x0600431C RID: 17180 RVA: 0x0010803C File Offset: 0x0010623C
		// (set) Token: 0x0600431D RID: 17181 RVA: 0x00108059 File Offset: 0x00106259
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

		// Token: 0x170016A6 RID: 5798
		// (get) Token: 0x0600431E RID: 17182 RVA: 0x00108070 File Offset: 0x00106270
		// (set) Token: 0x0600431F RID: 17183 RVA: 0x0010808D File Offset: 0x0010628D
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

		// Token: 0x170016A7 RID: 5799
		// (get) Token: 0x06004320 RID: 17184 RVA: 0x001080A0 File Offset: 0x001062A0
		// (set) Token: 0x06004321 RID: 17185 RVA: 0x001080BD File Offset: 0x001062BD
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

		// Token: 0x170016A8 RID: 5800
		// (get) Token: 0x06004322 RID: 17186 RVA: 0x001080D0 File Offset: 0x001062D0
		// (set) Token: 0x06004323 RID: 17187 RVA: 0x001080ED File Offset: 0x001062ED
		[XmlAttribute("NgayNhapvien")]
		[Bindable(true)]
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

		// Token: 0x170016A9 RID: 5801
		// (get) Token: 0x06004324 RID: 17188 RVA: 0x00108104 File Offset: 0x00106304
		// (set) Token: 0x06004325 RID: 17189 RVA: 0x00108121 File Offset: 0x00106321
		[Bindable(true)]
		[XmlAttribute("SngayNhapvien")]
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

		// Token: 0x170016AA RID: 5802
		// (get) Token: 0x06004326 RID: 17190 RVA: 0x00108134 File Offset: 0x00106334
		// (set) Token: 0x06004327 RID: 17191 RVA: 0x00108151 File Offset: 0x00106351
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

		// Token: 0x170016AB RID: 5803
		// (get) Token: 0x06004328 RID: 17192 RVA: 0x00108168 File Offset: 0x00106368
		// (set) Token: 0x06004329 RID: 17193 RVA: 0x00108185 File Offset: 0x00106385
		[Bindable(true)]
		[XmlAttribute("TenNoichuyenden")]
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

		// Token: 0x170016AC RID: 5804
		// (get) Token: 0x0600432A RID: 17194 RVA: 0x00108198 File Offset: 0x00106398
		// (set) Token: 0x0600432B RID: 17195 RVA: 0x001081B5 File Offset: 0x001063B5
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

		// Token: 0x170016AD RID: 5805
		// (get) Token: 0x0600432C RID: 17196 RVA: 0x001081C8 File Offset: 0x001063C8
		// (set) Token: 0x0600432D RID: 17197 RVA: 0x001081E5 File Offset: 0x001063E5
		[Bindable(true)]
		[XmlAttribute("TenKhoanoitru")]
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

		// Token: 0x170016AE RID: 5806
		// (get) Token: 0x0600432E RID: 17198 RVA: 0x001081F8 File Offset: 0x001063F8
		// (set) Token: 0x0600432F RID: 17199 RVA: 0x00108215 File Offset: 0x00106415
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

		// Token: 0x170016AF RID: 5807
		// (get) Token: 0x06004330 RID: 17200 RVA: 0x00108228 File Offset: 0x00106428
		// (set) Token: 0x06004331 RID: 17201 RVA: 0x00108245 File Offset: 0x00106445
		[XmlAttribute("TenGiuong")]
		[Bindable(true)]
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

		// Token: 0x170016B0 RID: 5808
		// (get) Token: 0x06004332 RID: 17202 RVA: 0x00108258 File Offset: 0x00106458
		// (set) Token: 0x06004333 RID: 17203 RVA: 0x00108275 File Offset: 0x00106475
		[XmlAttribute("TenKcbbd")]
		[Bindable(true)]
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

		// Token: 0x170016B1 RID: 5809
		// (get) Token: 0x06004334 RID: 17204 RVA: 0x00108288 File Offset: 0x00106488
		// (set) Token: 0x06004335 RID: 17205 RVA: 0x001082A5 File Offset: 0x001064A5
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

		// Token: 0x06004336 RID: 17206 RVA: 0x001082BC File Offset: 0x001064BC
		public new CT GetColumnValue<CT>(string columnName)
		{
			return base.GetColumnValue<CT>(columnName);
		}

		// Token: 0x06004337 RID: 17207 RVA: 0x001082D8 File Offset: 0x001064D8
		public object GetColumnValue(string columnName)
		{
			return base.GetColumnValue<object>(columnName);
		}

		// Token: 0x0200022D RID: 557
		public struct Columns
		{
			// Token: 0x04000D06 RID: 3334
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x04000D07 RID: 3335
			public static string TenBenhnhan = "ten_benhnhan";

			// Token: 0x04000D08 RID: 3336
			public static string MaTinhThanhpho = "ma_tinh_thanhpho";

			// Token: 0x04000D09 RID: 3337
			public static string MaQuanhuyen = "ma_quanhuyen";

			// Token: 0x04000D0A RID: 3338
			public static string NgaySinh = "ngay_sinh";

			// Token: 0x04000D0B RID: 3339
			public static string NamSinh = "nam_sinh";

			// Token: 0x04000D0C RID: 3340
			public static string SngaySinh = "sngay_sinh";

			// Token: 0x04000D0D RID: 3341
			public static string Tuoi = "tuoi";

			// Token: 0x04000D0E RID: 3342
			public static string LoaiTuoi = "loai_tuoi";

			// Token: 0x04000D0F RID: 3343
			public static string SoTiemchungQg = "so_tiemchung_QG";

			// Token: 0x04000D10 RID: 3344
			public static string IdGioitinh = "id_gioitinh";

			// Token: 0x04000D11 RID: 3345
			public static string GioiTinh = "gioi_tinh";

			// Token: 0x04000D12 RID: 3346
			public static string NgheNghiep = "nghe_nghiep";

			// Token: 0x04000D13 RID: 3347
			public static string CoQuan = "co_quan";

			// Token: 0x04000D14 RID: 3348
			public static string MaQuocgia = "ma_quocgia";

			// Token: 0x04000D15 RID: 3349
			public static string DienThoai = "dien_thoai";

			// Token: 0x04000D16 RID: 3350
			public static string Email = "email";

			// Token: 0x04000D17 RID: 3351
			public static string NgayTiepdonLandau = "ngay_tiepdon_landau";

			// Token: 0x04000D18 RID: 3352
			public static string NguoiTiepdonLandau = "nguoi_tiepdon_landau";

			// Token: 0x04000D19 RID: 3353
			public static string DanToc = "dan_toc";

			// Token: 0x04000D1A RID: 3354
			public static string TonGiao = "ton_giao";

			// Token: 0x04000D1B RID: 3355
			public static string NgaySua = "ngay_sua";

			// Token: 0x04000D1C RID: 3356
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000D1D RID: 3357
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000D1E RID: 3358
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000D1F RID: 3359
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x04000D20 RID: 3360
			public static string IdDoituongKcb = "id_doituong_kcb";

			// Token: 0x04000D21 RID: 3361
			public static string TthaiChuyenden = "tthai_chuyenden";

			// Token: 0x04000D22 RID: 3362
			public static string TthaiChuyendi = "tthai_chuyendi";

			// Token: 0x04000D23 RID: 3363
			public static string IdBenhvienDen = "id_benhvien_den";

			// Token: 0x04000D24 RID: 3364
			public static string IdBenhvienDi = "id_benhvien_di";

			// Token: 0x04000D25 RID: 3365
			public static string NguoiLienhe = "nguoi_lienhe";

			// Token: 0x04000D26 RID: 3366
			public static string DienthoaiLienhe = "dienthoai_lienhe";

			// Token: 0x04000D27 RID: 3367
			public static string DiachiLienhe = "diachi_lienhe";

			// Token: 0x04000D28 RID: 3368
			public static string Fax = "fax";

			// Token: 0x04000D29 RID: 3369
			public static string MatheBhyt = "mathe_bhyt";

			// Token: 0x04000D2A RID: 3370
			public static string NgaybatdauBhyt = "ngaybatdau_bhyt";

			// Token: 0x04000D2B RID: 3371
			public static string NgayketthucBhyt = "ngayketthuc_bhyt";

			// Token: 0x04000D2C RID: 3372
			public static string NoicapBhyt = "noicap_bhyt";

			// Token: 0x04000D2D RID: 3373
			public static string MaNoicapBhyt = "ma_noicap_bhyt";

			// Token: 0x04000D2E RID: 3374
			public static string MaDoituongBhyt = "ma_doituong_bhyt";

			// Token: 0x04000D2F RID: 3375
			public static string MaNhombhyt = "ma_nhombhyt";

			// Token: 0x04000D30 RID: 3376
			public static string TenNhombhyt = "ten_nhombhyt";

			// Token: 0x04000D31 RID: 3377
			public static string TenKieukham = "ten_kieukham";

			// Token: 0x04000D32 RID: 3378
			public static string SttNhombhyt = "stt_nhombhyt";

			// Token: 0x04000D33 RID: 3379
			public static string NgayThanhtoan = "ngay_thanhtoan";

			// Token: 0x04000D34 RID: 3380
			public static string MaQuyenloi = "ma_quyenloi";

			// Token: 0x04000D35 RID: 3381
			public static string PtramBhytGoc = "ptram_bhyt_goc";

			// Token: 0x04000D36 RID: 3382
			public static string NoiDongtrusoKcbbd = "noi_dongtruso_kcbbd";

			// Token: 0x04000D37 RID: 3383
			public static string MaKcbbd = "ma_kcbbd";

			// Token: 0x04000D38 RID: 3384
			public static string NgayTiepdon = "ngay_tiepdon";

			// Token: 0x04000D39 RID: 3385
			public static string SngayTiepdon = "sngay_tiepdon";

			// Token: 0x04000D3A RID: 3386
			public static string NguoiTiepdon = "nguoi_tiepdon";

			// Token: 0x04000D3B RID: 3387
			public static string TrangthaiNoitru = "trangthai_noitru";

			// Token: 0x04000D3C RID: 3388
			public static string TenTrangthaiNoitru = "ten_trangthai_noitru";

			// Token: 0x04000D3D RID: 3389
			public static string PtramBhyt = "ptram_bhyt";

			// Token: 0x04000D3E RID: 3390
			public static string Locked = "Locked";

			// Token: 0x04000D3F RID: 3391
			public static string Cmt = "CMT";

			// Token: 0x04000D40 RID: 3392
			public static string SttKham = "stt_kham";

			// Token: 0x04000D41 RID: 3393
			public static string LuongCoban = "luong_coban";

			// Token: 0x04000D42 RID: 3394
			public static string TrangthaiCapcuu = "trangthai_capcuu";

			// Token: 0x04000D43 RID: 3395
			public static string TrieuChung = "trieu_chung";

			// Token: 0x04000D44 RID: 3396
			public static string DungTuyen = "dung_tuyen";

			// Token: 0x04000D45 RID: 3397
			public static string ChanDoan = "chan_doan";

			// Token: 0x04000D46 RID: 3398
			public static string KetLuan = "ket_luan";

			// Token: 0x04000D47 RID: 3399
			public static string CachTao = "cach_tao";

			// Token: 0x04000D48 RID: 3400
			public static string HuongDieutri = "huong_dieutri";

			// Token: 0x04000D49 RID: 3401
			public static string MabenhChinh = "mabenh_chinh";

			// Token: 0x04000D4A RID: 3402
			public static string MabenhPhu = "mabenh_phu";

			// Token: 0x04000D4B RID: 3403
			public static string HienthiBaocao = "hienthi_baocao";

			// Token: 0x04000D4C RID: 3404
			public static string SoBenhAn = "so_benh_an";

			// Token: 0x04000D4D RID: 3405
			public static string SongayDieutri = "songay_dieutri";

			// Token: 0x04000D4E RID: 3406
			public static string MaDoituongKcb = "ma_doituong_kcb";

			// Token: 0x04000D4F RID: 3407
			public static string IdLoaidoituongKcb = "id_loaidoituong_kcb";

			// Token: 0x04000D50 RID: 3408
			public static string IdKhoatiepnhan = "id_khoatiepnhan";

			// Token: 0x04000D51 RID: 3409
			public static string SolanKham = "solan_kham";

			// Token: 0x04000D52 RID: 3410
			public static string Noitru = "noitru";

			// Token: 0x04000D53 RID: 3411
			public static string Tuoithuc = "tuoithuc";

			// Token: 0x04000D54 RID: 3412
			public static string KieuKham = "kieu_kham";

			// Token: 0x04000D55 RID: 3413
			public static string SoRavien = "so_ravien";

			// Token: 0x04000D56 RID: 3414
			public static string MaKhoaThuchien = "ma_khoa_thuchien";

			// Token: 0x04000D57 RID: 3415
			public static string ChandoanKemtheo = "chandoan_kemtheo";

			// Token: 0x04000D58 RID: 3416
			public static string NguoiKetthuc = "nguoi_ketthuc";

			// Token: 0x04000D59 RID: 3417
			public static string NgayKetthuc = "ngay_ketthuc";

			// Token: 0x04000D5A RID: 3418
			public static string LydoKetthuc = "Lydo_ketthuc";

			// Token: 0x04000D5B RID: 3419
			public static string IdNhapvien = "id_nhapvien";

			// Token: 0x04000D5C RID: 3420
			public static string IdRavien = "id_ravien";

			// Token: 0x04000D5D RID: 3421
			public static string IdBacsiChuyenvien = "id_bacsi_chuyenvien";

			// Token: 0x04000D5E RID: 3422
			public static string NgayRavien = "ngay_ravien";

			// Token: 0x04000D5F RID: 3423
			public static string TenBacsiChuyenvien = "ten_bacsi_chuyenvien";

			// Token: 0x04000D60 RID: 3424
			public static string TrangthaiNgoaitru = "trangthai_ngoaitru";

			// Token: 0x04000D61 RID: 3425
			public static string GiayBhyt = "giay_bhyt";

			// Token: 0x04000D62 RID: 3426
			public static string MadtuongSinhsong = "madtuong_sinhsong";

			// Token: 0x04000D63 RID: 3427
			public static string DiaChi = "dia_chi";

			// Token: 0x04000D64 RID: 3428
			public static string DiachiBhyt = "diachi_bhyt";

			// Token: 0x04000D65 RID: 3429
			public static string IdBuong = "id_buong";

			// Token: 0x04000D66 RID: 3430
			public static string IdGiuong = "id_giuong";

			// Token: 0x04000D67 RID: 3431
			public static string NgaytaoLuotkham = "ngaytao_luotkham";

			// Token: 0x04000D68 RID: 3432
			public static string NguoitaoLuotkham = "nguoitao_luotkham";

			// Token: 0x04000D69 RID: 3433
			public static string NgaysuaLuotkham = "ngaysua_luotkham";

			// Token: 0x04000D6A RID: 3434
			public static string NguoisuaLuotkham = "nguoisua_luotkham";

			// Token: 0x04000D6B RID: 3435
			public static string TraKQPhongchuyenmon = "traKQ_Phongchuyenmon";

			// Token: 0x04000D6C RID: 3436
			public static string TraKQFax = "traKQ_Fax";

			// Token: 0x04000D6D RID: 3437
			public static string TraKQMail = "traKQ_Mail";

			// Token: 0x04000D6E RID: 3438
			public static string TraKQEmail = "traKQ_Email";

			// Token: 0x04000D6F RID: 3439
			public static string SosanhQcvn = "sosanh_QCVN";

			// Token: 0x04000D70 RID: 3440
			public static string MotaThem = "mota_them";

			// Token: 0x04000D71 RID: 3441
			public static string KieuBenhnhan = "kieu_benhnhan";

			// Token: 0x04000D72 RID: 3442
			public static string TenDoituongKcb = "ten_doituong_kcb";

			// Token: 0x04000D73 RID: 3443
			public static string MotaNhapvien = "mota_nhapvien";

			// Token: 0x04000D74 RID: 3444
			public static string NgayNhapvien = "ngay_nhapvien";

			// Token: 0x04000D75 RID: 3445
			public static string SngayNhapvien = "sngay_nhapvien";

			// Token: 0x04000D76 RID: 3446
			public static string IdKhoanoitru = "id_khoanoitru";

			// Token: 0x04000D77 RID: 3447
			public static string TenNoichuyenden = "ten_noichuyenden";

			// Token: 0x04000D78 RID: 3448
			public static string TenNoichuyendi = "ten_noichuyendi";

			// Token: 0x04000D79 RID: 3449
			public static string TenKhoanoitru = "ten_khoanoitru";

			// Token: 0x04000D7A RID: 3450
			public static string TenBuong = "ten_buong";

			// Token: 0x04000D7B RID: 3451
			public static string TenGiuong = "ten_giuong";

			// Token: 0x04000D7C RID: 3452
			public static string TenKcbbd = "ten_kcbbd";

			// Token: 0x04000D7D RID: 3453
			public static string Stt = "STT";
		}
	}
}
