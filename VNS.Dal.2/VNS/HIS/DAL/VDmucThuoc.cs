using System;
using System.ComponentModel;
using System.Data;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020002BB RID: 699
	[Serializable]
	public class VDmucThuoc : ReadOnlyRecord<VDmucThuoc>, IReadOnlyRecord
	{
		// Token: 0x06005522 RID: 21794 RVA: 0x00152E26 File Offset: 0x00151026
		protected static void SetSQLProps()
		{
			VDmucThuoc.GetTableSchema();
		}

		// Token: 0x17001D0E RID: 7438
		// (get) Token: 0x06005523 RID: 21795 RVA: 0x00152E30 File Offset: 0x00151030
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<VDmucThuoc>.BaseSchema == null)
				{
					VDmucThuoc.SetSQLProps();
				}
				return RecordBase<VDmucThuoc>.BaseSchema;
			}
		}

		// Token: 0x06005524 RID: 21796 RVA: 0x00152E60 File Offset: 0x00151060
		private static void GetTableSchema()
		{
			if (!RecordBase<VDmucThuoc>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("v_dmuc_thuoc", TableType.View, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_thuoc";
				tableColumn.DataType = DbType.Int32;
				tableColumn.MaxLength = 0;
				tableColumn.AutoIncrement = false;
				tableColumn.IsNullable = false;
				tableColumn.IsPrimaryKey = false;
				tableColumn.IsForeignKey = false;
				tableColumn.IsReadOnly = false;
				table.Columns.Add(tableColumn);
				TableSchema.TableColumn tableColumn2 = new TableSchema.TableColumn(table);
				tableColumn2.ColumnName = "ma_thuoc";
				tableColumn2.DataType = DbType.AnsiString;
				tableColumn2.MaxLength = 20;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "ma_QD40";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 20;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = true;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "ma_QDTinh";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 20;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = true;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "QD31";
				tableColumn5.DataType = DbType.String;
				tableColumn5.MaxLength = 50;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = true;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "id_loaithuoc";
				tableColumn6.DataType = DbType.Int16;
				tableColumn6.MaxLength = 0;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = false;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "tinh_chat";
				tableColumn7.DataType = DbType.Byte;
				tableColumn7.MaxLength = 0;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = false;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "ten_thuoc";
				tableColumn8.DataType = DbType.String;
				tableColumn8.MaxLength = 200;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = false;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "ten_bhyt";
				tableColumn9.DataType = DbType.String;
				tableColumn9.MaxLength = 200;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "don_gia";
				tableColumn10.DataType = DbType.Decimal;
				tableColumn10.MaxLength = 0;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = false;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "ma_donvitinh";
				tableColumn11.DataType = DbType.String;
				tableColumn11.MaxLength = 20;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = false;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "mota_them";
				tableColumn12.DataType = DbType.String;
				tableColumn12.MaxLength = 255;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = true;
				tableColumn12.IsPrimaryKey = false;
				tableColumn12.IsForeignKey = false;
				tableColumn12.IsReadOnly = false;
				table.Columns.Add(tableColumn12);
				TableSchema.TableColumn tableColumn13 = new TableSchema.TableColumn(table);
				tableColumn13.ColumnName = "hoat_chat";
				tableColumn13.DataType = DbType.String;
				tableColumn13.MaxLength = 255;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = true;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "ham_luong";
				tableColumn14.DataType = DbType.String;
				tableColumn14.MaxLength = 255;
				tableColumn14.AutoIncrement = false;
				tableColumn14.IsNullable = true;
				tableColumn14.IsPrimaryKey = false;
				tableColumn14.IsForeignKey = false;
				tableColumn14.IsReadOnly = false;
				table.Columns.Add(tableColumn14);
				TableSchema.TableColumn tableColumn15 = new TableSchema.TableColumn(table);
				tableColumn15.ColumnName = "hang_sanxuat";
				tableColumn15.DataType = DbType.String;
				tableColumn15.MaxLength = 100;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = true;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				table.Columns.Add(tableColumn15);
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "so_dangky";
				tableColumn16.DataType = DbType.String;
				tableColumn16.MaxLength = 50;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = true;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "nuoc_sanxuat";
				tableColumn17.DataType = DbType.String;
				tableColumn17.MaxLength = 100;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = true;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "trang_thai";
				tableColumn18.DataType = DbType.Byte;
				tableColumn18.MaxLength = 0;
				tableColumn18.AutoIncrement = false;
				tableColumn18.IsNullable = false;
				tableColumn18.IsPrimaryKey = false;
				tableColumn18.IsForeignKey = false;
				tableColumn18.IsReadOnly = false;
				table.Columns.Add(tableColumn18);
				TableSchema.TableColumn tableColumn19 = new TableSchema.TableColumn(table);
				tableColumn19.ColumnName = "dang_baoche";
				tableColumn19.DataType = DbType.String;
				tableColumn19.MaxLength = 200;
				tableColumn19.AutoIncrement = false;
				tableColumn19.IsNullable = true;
				tableColumn19.IsPrimaryKey = false;
				tableColumn19.IsForeignKey = false;
				tableColumn19.IsReadOnly = false;
				table.Columns.Add(tableColumn19);
				TableSchema.TableColumn tableColumn20 = new TableSchema.TableColumn(table);
				tableColumn20.ColumnName = "gioihan_kedon";
				tableColumn20.DataType = DbType.Int16;
				tableColumn20.MaxLength = 0;
				tableColumn20.AutoIncrement = false;
				tableColumn20.IsNullable = true;
				tableColumn20.IsPrimaryKey = false;
				tableColumn20.IsForeignKey = false;
				tableColumn20.IsReadOnly = false;
				table.Columns.Add(tableColumn20);
				TableSchema.TableColumn tableColumn21 = new TableSchema.TableColumn(table);
				tableColumn21.ColumnName = "donvi_but";
				tableColumn21.DataType = DbType.Int32;
				tableColumn21.MaxLength = 0;
				tableColumn21.AutoIncrement = false;
				tableColumn21.IsNullable = true;
				tableColumn21.IsPrimaryKey = false;
				tableColumn21.IsForeignKey = false;
				tableColumn21.IsReadOnly = false;
				table.Columns.Add(tableColumn21);
				TableSchema.TableColumn tableColumn22 = new TableSchema.TableColumn(table);
				tableColumn22.ColumnName = "kieu_thuocvattu";
				tableColumn22.DataType = DbType.String;
				tableColumn22.MaxLength = 10;
				tableColumn22.AutoIncrement = false;
				tableColumn22.IsNullable = true;
				tableColumn22.IsPrimaryKey = false;
				tableColumn22.IsForeignKey = false;
				tableColumn22.IsReadOnly = false;
				table.Columns.Add(tableColumn22);
				TableSchema.TableColumn tableColumn23 = new TableSchema.TableColumn(table);
				tableColumn23.ColumnName = "noitru_ngoaitru";
				tableColumn23.DataType = DbType.String;
				tableColumn23.MaxLength = 5;
				tableColumn23.AutoIncrement = false;
				tableColumn23.IsNullable = true;
				tableColumn23.IsPrimaryKey = false;
				tableColumn23.IsForeignKey = false;
				tableColumn23.IsReadOnly = false;
				table.Columns.Add(tableColumn23);
				TableSchema.TableColumn tableColumn24 = new TableSchema.TableColumn(table);
				tableColumn24.ColumnName = "tu_tuc";
				tableColumn24.DataType = DbType.Byte;
				tableColumn24.MaxLength = 0;
				tableColumn24.AutoIncrement = false;
				tableColumn24.IsNullable = true;
				tableColumn24.IsPrimaryKey = false;
				tableColumn24.IsForeignKey = false;
				tableColumn24.IsReadOnly = false;
				table.Columns.Add(tableColumn24);
				TableSchema.TableColumn tableColumn25 = new TableSchema.TableColumn(table);
				tableColumn25.ColumnName = "gia_bhyt";
				tableColumn25.DataType = DbType.Decimal;
				tableColumn25.MaxLength = 0;
				tableColumn25.AutoIncrement = false;
				tableColumn25.IsNullable = true;
				tableColumn25.IsPrimaryKey = false;
				tableColumn25.IsForeignKey = false;
				tableColumn25.IsReadOnly = false;
				table.Columns.Add(tableColumn25);
				TableSchema.TableColumn tableColumn26 = new TableSchema.TableColumn(table);
				tableColumn26.ColumnName = "phuthu_dungtuyen";
				tableColumn26.DataType = DbType.Decimal;
				tableColumn26.MaxLength = 0;
				tableColumn26.AutoIncrement = false;
				tableColumn26.IsNullable = true;
				tableColumn26.IsPrimaryKey = false;
				tableColumn26.IsForeignKey = false;
				tableColumn26.IsReadOnly = false;
				table.Columns.Add(tableColumn26);
				TableSchema.TableColumn tableColumn27 = new TableSchema.TableColumn(table);
				tableColumn27.ColumnName = "phuthu_traituyen";
				tableColumn27.DataType = DbType.Decimal;
				tableColumn27.MaxLength = 0;
				tableColumn27.AutoIncrement = false;
				tableColumn27.IsNullable = true;
				tableColumn27.IsPrimaryKey = false;
				tableColumn27.IsForeignKey = false;
				tableColumn27.IsReadOnly = false;
				table.Columns.Add(tableColumn27);
				TableSchema.TableColumn tableColumn28 = new TableSchema.TableColumn(table);
				tableColumn28.ColumnName = "co_chiathuoc";
				tableColumn28.DataType = DbType.Byte;
				tableColumn28.MaxLength = 0;
				tableColumn28.AutoIncrement = false;
				tableColumn28.IsNullable = true;
				tableColumn28.IsPrimaryKey = false;
				tableColumn28.IsForeignKey = false;
				tableColumn28.IsReadOnly = false;
				table.Columns.Add(tableColumn28);
				TableSchema.TableColumn tableColumn29 = new TableSchema.TableColumn(table);
				tableColumn29.ColumnName = "sluong_chia";
				tableColumn29.DataType = DbType.Int32;
				tableColumn29.MaxLength = 0;
				tableColumn29.AutoIncrement = false;
				tableColumn29.IsNullable = true;
				tableColumn29.IsPrimaryKey = false;
				tableColumn29.IsForeignKey = false;
				tableColumn29.IsReadOnly = false;
				table.Columns.Add(tableColumn29);
				TableSchema.TableColumn tableColumn30 = new TableSchema.TableColumn(table);
				tableColumn30.ColumnName = "dongia_chia";
				tableColumn30.DataType = DbType.Decimal;
				tableColumn30.MaxLength = 0;
				tableColumn30.AutoIncrement = false;
				tableColumn30.IsNullable = true;
				tableColumn30.IsPrimaryKey = false;
				tableColumn30.IsForeignKey = false;
				tableColumn30.IsReadOnly = false;
				table.Columns.Add(tableColumn30);
				TableSchema.TableColumn tableColumn31 = new TableSchema.TableColumn(table);
				tableColumn31.ColumnName = "ma_dvichia";
				tableColumn31.DataType = DbType.String;
				tableColumn31.MaxLength = 20;
				tableColumn31.AutoIncrement = false;
				tableColumn31.IsNullable = true;
				tableColumn31.IsPrimaryKey = false;
				tableColumn31.IsForeignKey = false;
				tableColumn31.IsReadOnly = false;
				table.Columns.Add(tableColumn31);
				TableSchema.TableColumn tableColumn32 = new TableSchema.TableColumn(table);
				tableColumn32.ColumnName = "nguoi_tao";
				tableColumn32.DataType = DbType.String;
				tableColumn32.MaxLength = 50;
				tableColumn32.AutoIncrement = false;
				tableColumn32.IsNullable = true;
				tableColumn32.IsPrimaryKey = false;
				tableColumn32.IsForeignKey = false;
				tableColumn32.IsReadOnly = false;
				table.Columns.Add(tableColumn32);
				TableSchema.TableColumn tableColumn33 = new TableSchema.TableColumn(table);
				tableColumn33.ColumnName = "ngay_tao";
				tableColumn33.DataType = DbType.DateTime;
				tableColumn33.MaxLength = 0;
				tableColumn33.AutoIncrement = false;
				tableColumn33.IsNullable = true;
				tableColumn33.IsPrimaryKey = false;
				tableColumn33.IsForeignKey = false;
				tableColumn33.IsReadOnly = false;
				table.Columns.Add(tableColumn33);
				TableSchema.TableColumn tableColumn34 = new TableSchema.TableColumn(table);
				tableColumn34.ColumnName = "ngay_sua";
				tableColumn34.DataType = DbType.DateTime;
				tableColumn34.MaxLength = 0;
				tableColumn34.AutoIncrement = false;
				tableColumn34.IsNullable = true;
				tableColumn34.IsPrimaryKey = false;
				tableColumn34.IsForeignKey = false;
				tableColumn34.IsReadOnly = false;
				table.Columns.Add(tableColumn34);
				TableSchema.TableColumn tableColumn35 = new TableSchema.TableColumn(table);
				tableColumn35.ColumnName = "nguoi_sua";
				tableColumn35.DataType = DbType.String;
				tableColumn35.MaxLength = 50;
				tableColumn35.AutoIncrement = false;
				tableColumn35.IsNullable = true;
				tableColumn35.IsPrimaryKey = false;
				tableColumn35.IsForeignKey = false;
				tableColumn35.IsReadOnly = false;
				table.Columns.Add(tableColumn35);
				TableSchema.TableColumn tableColumn36 = new TableSchema.TableColumn(table);
				tableColumn36.ColumnName = "kieu_biendong";
				tableColumn36.DataType = DbType.String;
				tableColumn36.MaxLength = 30;
				tableColumn36.AutoIncrement = false;
				tableColumn36.IsNullable = true;
				tableColumn36.IsPrimaryKey = false;
				tableColumn36.IsForeignKey = false;
				tableColumn36.IsReadOnly = false;
				table.Columns.Add(tableColumn36);
				TableSchema.TableColumn tableColumn37 = new TableSchema.TableColumn(table);
				tableColumn37.ColumnName = "cach_sudung";
				tableColumn37.DataType = DbType.String;
				tableColumn37.MaxLength = 20;
				tableColumn37.AutoIncrement = false;
				tableColumn37.IsNullable = true;
				tableColumn37.IsPrimaryKey = false;
				tableColumn37.IsForeignKey = false;
				tableColumn37.IsReadOnly = false;
				table.Columns.Add(tableColumn37);
				TableSchema.TableColumn tableColumn38 = new TableSchema.TableColumn(table);
				tableColumn38.ColumnName = "single_service";
				tableColumn38.DataType = DbType.Byte;
				tableColumn38.MaxLength = 0;
				tableColumn38.AutoIncrement = false;
				tableColumn38.IsNullable = true;
				tableColumn38.IsPrimaryKey = false;
				tableColumn38.IsForeignKey = false;
				tableColumn38.IsReadOnly = false;
				table.Columns.Add(tableColumn38);
				TableSchema.TableColumn tableColumn39 = new TableSchema.TableColumn(table);
				tableColumn39.ColumnName = "sluong_vuottran";
				tableColumn39.DataType = DbType.Int32;
				tableColumn39.MaxLength = 0;
				tableColumn39.AutoIncrement = false;
				tableColumn39.IsNullable = true;
				tableColumn39.IsPrimaryKey = false;
				tableColumn39.IsForeignKey = false;
				tableColumn39.IsReadOnly = false;
				table.Columns.Add(tableColumn39);
				TableSchema.TableColumn tableColumn40 = new TableSchema.TableColumn(table);
				tableColumn40.ColumnName = "LastActionName";
				tableColumn40.DataType = DbType.String;
				tableColumn40.MaxLength = 100;
				tableColumn40.AutoIncrement = false;
				tableColumn40.IsNullable = true;
				tableColumn40.IsPrimaryKey = false;
				tableColumn40.IsForeignKey = false;
				tableColumn40.IsReadOnly = false;
				table.Columns.Add(tableColumn40);
				TableSchema.TableColumn tableColumn41 = new TableSchema.TableColumn(table);
				tableColumn41.ColumnName = "gia_dv";
				tableColumn41.DataType = DbType.Decimal;
				tableColumn41.MaxLength = 0;
				tableColumn41.AutoIncrement = false;
				tableColumn41.IsNullable = true;
				tableColumn41.IsPrimaryKey = false;
				tableColumn41.IsForeignKey = false;
				tableColumn41.IsReadOnly = false;
				table.Columns.Add(tableColumn41);
				TableSchema.TableColumn tableColumn42 = new TableSchema.TableColumn(table);
				tableColumn42.ColumnName = "cong_bo";
				tableColumn42.DataType = DbType.String;
				tableColumn42.MaxLength = 20;
				tableColumn42.AutoIncrement = false;
				tableColumn42.IsNullable = true;
				tableColumn42.IsPrimaryKey = false;
				tableColumn42.IsForeignKey = false;
				tableColumn42.IsReadOnly = false;
				table.Columns.Add(tableColumn42);
				TableSchema.TableColumn tableColumn43 = new TableSchema.TableColumn(table);
				tableColumn43.ColumnName = "id_nhathau";
				tableColumn43.DataType = DbType.String;
				tableColumn43.MaxLength = 20;
				tableColumn43.AutoIncrement = false;
				tableColumn43.IsNullable = true;
				tableColumn43.IsPrimaryKey = false;
				tableColumn43.IsForeignKey = false;
				tableColumn43.IsReadOnly = false;
				table.Columns.Add(tableColumn43);
				TableSchema.TableColumn tableColumn44 = new TableSchema.TableColumn(table);
				tableColumn44.ColumnName = "loai_thau";
				tableColumn44.DataType = DbType.String;
				tableColumn44.MaxLength = 30;
				tableColumn44.AutoIncrement = false;
				tableColumn44.IsNullable = true;
				tableColumn44.IsPrimaryKey = false;
				tableColumn44.IsForeignKey = false;
				tableColumn44.IsReadOnly = false;
				table.Columns.Add(tableColumn44);
				TableSchema.TableColumn tableColumn45 = new TableSchema.TableColumn(table);
				tableColumn45.ColumnName = "nhom_thau";
				tableColumn45.DataType = DbType.String;
				tableColumn45.MaxLength = 20;
				tableColumn45.AutoIncrement = false;
				tableColumn45.IsNullable = true;
				tableColumn45.IsPrimaryKey = false;
				tableColumn45.IsForeignKey = false;
				tableColumn45.IsReadOnly = false;
				table.Columns.Add(tableColumn45);
				TableSchema.TableColumn tableColumn46 = new TableSchema.TableColumn(table);
				tableColumn46.ColumnName = "id_hoatchat";
				tableColumn46.DataType = DbType.Int32;
				tableColumn46.MaxLength = 0;
				tableColumn46.AutoIncrement = false;
				tableColumn46.IsNullable = true;
				tableColumn46.IsPrimaryKey = false;
				tableColumn46.IsForeignKey = false;
				tableColumn46.IsReadOnly = false;
				table.Columns.Add(tableColumn46);
				TableSchema.TableColumn tableColumn47 = new TableSchema.TableColumn(table);
				tableColumn47.ColumnName = "ten_loaithuoc";
				tableColumn47.DataType = DbType.String;
				tableColumn47.MaxLength = 255;
				tableColumn47.AutoIncrement = false;
				tableColumn47.IsNullable = false;
				tableColumn47.IsPrimaryKey = false;
				tableColumn47.IsForeignKey = false;
				tableColumn47.IsReadOnly = false;
				table.Columns.Add(tableColumn47);
				TableSchema.TableColumn tableColumn48 = new TableSchema.TableColumn(table);
				tableColumn48.ColumnName = "ma_loaithuoc";
				tableColumn48.DataType = DbType.String;
				tableColumn48.MaxLength = 20;
				tableColumn48.AutoIncrement = false;
				tableColumn48.IsNullable = false;
				tableColumn48.IsPrimaryKey = false;
				tableColumn48.IsForeignKey = false;
				tableColumn48.IsReadOnly = false;
				table.Columns.Add(tableColumn48);
				TableSchema.TableColumn tableColumn49 = new TableSchema.TableColumn(table);
				tableColumn49.ColumnName = "tenthuoc_bietduoc";
				tableColumn49.DataType = DbType.String;
				tableColumn49.MaxLength = 458;
				tableColumn49.AutoIncrement = false;
				tableColumn49.IsNullable = true;
				tableColumn49.IsPrimaryKey = false;
				tableColumn49.IsForeignKey = false;
				tableColumn49.IsReadOnly = false;
				table.Columns.Add(tableColumn49);
				TableSchema.TableColumn tableColumn50 = new TableSchema.TableColumn(table);
				tableColumn50.ColumnName = "UnSigned_thuoc";
				tableColumn50.DataType = DbType.AnsiString;
				tableColumn50.MaxLength = 1;
				tableColumn50.AutoIncrement = false;
				tableColumn50.IsNullable = false;
				tableColumn50.IsPrimaryKey = false;
				tableColumn50.IsForeignKey = false;
				tableColumn50.IsReadOnly = false;
				table.Columns.Add(tableColumn50);
				TableSchema.TableColumn tableColumn51 = new TableSchema.TableColumn(table);
				tableColumn51.ColumnName = "co_qhe";
				tableColumn51.DataType = DbType.Int32;
				tableColumn51.MaxLength = 0;
				tableColumn51.AutoIncrement = false;
				tableColumn51.IsNullable = false;
				tableColumn51.IsPrimaryKey = false;
				tableColumn51.IsForeignKey = false;
				tableColumn51.IsReadOnly = false;
				table.Columns.Add(tableColumn51);
				TableSchema.TableColumn tableColumn52 = new TableSchema.TableColumn(table);
				tableColumn52.ColumnName = "ma_nhomthuoc";
				tableColumn52.DataType = DbType.String;
				tableColumn52.MaxLength = 20;
				tableColumn52.AutoIncrement = false;
				tableColumn52.IsNullable = true;
				tableColumn52.IsPrimaryKey = false;
				tableColumn52.IsForeignKey = false;
				tableColumn52.IsReadOnly = false;
				table.Columns.Add(tableColumn52);
				TableSchema.TableColumn tableColumn53 = new TableSchema.TableColumn(table);
				tableColumn53.ColumnName = "in_rieng";
				tableColumn53.DataType = DbType.Int16;
				tableColumn53.MaxLength = 0;
				tableColumn53.AutoIncrement = false;
				tableColumn53.IsNullable = true;
				tableColumn53.IsPrimaryKey = false;
				tableColumn53.IsForeignKey = false;
				tableColumn53.IsReadOnly = false;
				table.Columns.Add(tableColumn53);
				TableSchema.TableColumn tableColumn54 = new TableSchema.TableColumn(table);
				tableColumn54.ColumnName = "stt_hthi_loaithuoc";
				tableColumn54.DataType = DbType.Int16;
				tableColumn54.MaxLength = 0;
				tableColumn54.AutoIncrement = false;
				tableColumn54.IsNullable = false;
				tableColumn54.IsPrimaryKey = false;
				tableColumn54.IsForeignKey = false;
				tableColumn54.IsReadOnly = false;
				table.Columns.Add(tableColumn54);
				TableSchema.TableColumn tableColumn55 = new TableSchema.TableColumn(table);
				tableColumn55.ColumnName = "ten_nhomthuoc";
				tableColumn55.DataType = DbType.String;
				tableColumn55.MaxLength = 255;
				tableColumn55.AutoIncrement = false;
				tableColumn55.IsNullable = true;
				tableColumn55.IsPrimaryKey = false;
				tableColumn55.IsForeignKey = false;
				tableColumn55.IsReadOnly = false;
				table.Columns.Add(tableColumn55);
				TableSchema.TableColumn tableColumn56 = new TableSchema.TableColumn(table);
				tableColumn56.ColumnName = "ten_donvitinh";
				tableColumn56.DataType = DbType.String;
				tableColumn56.MaxLength = 255;
				tableColumn56.AutoIncrement = false;
				tableColumn56.IsNullable = true;
				tableColumn56.IsPrimaryKey = false;
				tableColumn56.IsForeignKey = false;
				tableColumn56.IsReadOnly = false;
				table.Columns.Add(tableColumn56);
				TableSchema.TableColumn tableColumn57 = new TableSchema.TableColumn(table);
				tableColumn57.ColumnName = "ten_donvichia";
				tableColumn57.DataType = DbType.String;
				tableColumn57.MaxLength = 255;
				tableColumn57.AutoIncrement = false;
				tableColumn57.IsNullable = true;
				tableColumn57.IsPrimaryKey = false;
				tableColumn57.IsForeignKey = false;
				tableColumn57.IsReadOnly = false;
				table.Columns.Add(tableColumn57);
				TableSchema.TableColumn tableColumn58 = new TableSchema.TableColumn(table);
				tableColumn58.ColumnName = "ten_cachsudung";
				tableColumn58.DataType = DbType.String;
				tableColumn58.MaxLength = 255;
				tableColumn58.AutoIncrement = false;
				tableColumn58.IsNullable = true;
				tableColumn58.IsPrimaryKey = false;
				tableColumn58.IsForeignKey = false;
				tableColumn58.IsReadOnly = false;
				table.Columns.Add(tableColumn58);
				TableSchema.TableColumn tableColumn59 = new TableSchema.TableColumn(table);
				tableColumn59.ColumnName = "id_thuockho";
				tableColumn59.DataType = DbType.Int32;
				tableColumn59.MaxLength = 0;
				tableColumn59.AutoIncrement = false;
				tableColumn59.IsNullable = false;
				tableColumn59.IsPrimaryKey = false;
				tableColumn59.IsForeignKey = false;
				tableColumn59.IsReadOnly = false;
				table.Columns.Add(tableColumn59);
				RecordBase<VDmucThuoc>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("v_dmuc_thuoc", table);
			}
		}

		// Token: 0x06005525 RID: 21797 RVA: 0x001545B8 File Offset: 0x001527B8
		public static Query CreateQuery()
		{
			return new Query(VDmucThuoc.Schema);
		}

		// Token: 0x06005526 RID: 21798 RVA: 0x001545D4 File Offset: 0x001527D4
		public VDmucThuoc()
		{
			VDmucThuoc.SetSQLProps();
			this.SetDefaults();
			base.MarkNew();
		}

		// Token: 0x06005527 RID: 21799 RVA: 0x001545F4 File Offset: 0x001527F4
		public VDmucThuoc(bool useDatabaseDefaults)
		{
			VDmucThuoc.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06005528 RID: 21800 RVA: 0x00154628 File Offset: 0x00152828
		public VDmucThuoc(object keyID)
		{
			VDmucThuoc.SetSQLProps();
			base.LoadByKey(keyID);
		}

		// Token: 0x06005529 RID: 21801 RVA: 0x00154641 File Offset: 0x00152841
		public VDmucThuoc(string columnName, object columnValue)
		{
			VDmucThuoc.SetSQLProps();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x17001D0F RID: 7439
		// (get) Token: 0x0600552A RID: 21802 RVA: 0x0015465C File Offset: 0x0015285C
		// (set) Token: 0x0600552B RID: 21803 RVA: 0x00154679 File Offset: 0x00152879
		[XmlAttribute("IdThuoc")]
		[Bindable(true)]
		public int IdThuoc
		{
			get
			{
				return this.GetColumnValue<int>("id_thuoc");
			}
			set
			{
				base.SetColumnValue("id_thuoc", value);
			}
		}

		// Token: 0x17001D10 RID: 7440
		// (get) Token: 0x0600552C RID: 21804 RVA: 0x00154690 File Offset: 0x00152890
		// (set) Token: 0x0600552D RID: 21805 RVA: 0x001546AD File Offset: 0x001528AD
		[XmlAttribute("MaThuoc")]
		[Bindable(true)]
		public string MaThuoc
		{
			get
			{
				return this.GetColumnValue<string>("ma_thuoc");
			}
			set
			{
				base.SetColumnValue("ma_thuoc", value);
			}
		}

		// Token: 0x17001D11 RID: 7441
		// (get) Token: 0x0600552E RID: 21806 RVA: 0x001546C0 File Offset: 0x001528C0
		// (set) Token: 0x0600552F RID: 21807 RVA: 0x001546DD File Offset: 0x001528DD
		[XmlAttribute("MaQD40")]
		[Bindable(true)]
		public string MaQD40
		{
			get
			{
				return this.GetColumnValue<string>("ma_QD40");
			}
			set
			{
				base.SetColumnValue("ma_QD40", value);
			}
		}

		// Token: 0x17001D12 RID: 7442
		// (get) Token: 0x06005530 RID: 21808 RVA: 0x001546F0 File Offset: 0x001528F0
		// (set) Token: 0x06005531 RID: 21809 RVA: 0x0015470D File Offset: 0x0015290D
		[XmlAttribute("MaQDTinh")]
		[Bindable(true)]
		public string MaQDTinh
		{
			get
			{
				return this.GetColumnValue<string>("ma_QDTinh");
			}
			set
			{
				base.SetColumnValue("ma_QDTinh", value);
			}
		}

		// Token: 0x17001D13 RID: 7443
		// (get) Token: 0x06005532 RID: 21810 RVA: 0x00154720 File Offset: 0x00152920
		// (set) Token: 0x06005533 RID: 21811 RVA: 0x0015473D File Offset: 0x0015293D
		[XmlAttribute("QD31")]
		[Bindable(true)]
		public string QD31
		{
			get
			{
				return this.GetColumnValue<string>("QD31");
			}
			set
			{
				base.SetColumnValue("QD31", value);
			}
		}

		// Token: 0x17001D14 RID: 7444
		// (get) Token: 0x06005534 RID: 21812 RVA: 0x00154750 File Offset: 0x00152950
		// (set) Token: 0x06005535 RID: 21813 RVA: 0x0015476D File Offset: 0x0015296D
		[XmlAttribute("IdLoaithuoc")]
		[Bindable(true)]
		public short IdLoaithuoc
		{
			get
			{
				return this.GetColumnValue<short>("id_loaithuoc");
			}
			set
			{
				base.SetColumnValue("id_loaithuoc", value);
			}
		}

		// Token: 0x17001D15 RID: 7445
		// (get) Token: 0x06005536 RID: 21814 RVA: 0x00154784 File Offset: 0x00152984
		// (set) Token: 0x06005537 RID: 21815 RVA: 0x001547A1 File Offset: 0x001529A1
		[XmlAttribute("TinhChat")]
		[Bindable(true)]
		public byte TinhChat
		{
			get
			{
				return this.GetColumnValue<byte>("tinh_chat");
			}
			set
			{
				base.SetColumnValue("tinh_chat", value);
			}
		}

		// Token: 0x17001D16 RID: 7446
		// (get) Token: 0x06005538 RID: 21816 RVA: 0x001547B8 File Offset: 0x001529B8
		// (set) Token: 0x06005539 RID: 21817 RVA: 0x001547D5 File Offset: 0x001529D5
		[Bindable(true)]
		[XmlAttribute("TenThuoc")]
		public string TenThuoc
		{
			get
			{
				return this.GetColumnValue<string>("ten_thuoc");
			}
			set
			{
				base.SetColumnValue("ten_thuoc", value);
			}
		}

		// Token: 0x17001D17 RID: 7447
		// (get) Token: 0x0600553A RID: 21818 RVA: 0x001547E8 File Offset: 0x001529E8
		// (set) Token: 0x0600553B RID: 21819 RVA: 0x00154805 File Offset: 0x00152A05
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

		// Token: 0x17001D18 RID: 7448
		// (get) Token: 0x0600553C RID: 21820 RVA: 0x00154818 File Offset: 0x00152A18
		// (set) Token: 0x0600553D RID: 21821 RVA: 0x00154835 File Offset: 0x00152A35
		[XmlAttribute("DonGia")]
		[Bindable(true)]
		public decimal DonGia
		{
			get
			{
				return this.GetColumnValue<decimal>("don_gia");
			}
			set
			{
				base.SetColumnValue("don_gia", value);
			}
		}

		// Token: 0x17001D19 RID: 7449
		// (get) Token: 0x0600553E RID: 21822 RVA: 0x0015484C File Offset: 0x00152A4C
		// (set) Token: 0x0600553F RID: 21823 RVA: 0x00154869 File Offset: 0x00152A69
		[Bindable(true)]
		[XmlAttribute("MaDonvitinh")]
		public string MaDonvitinh
		{
			get
			{
				return this.GetColumnValue<string>("ma_donvitinh");
			}
			set
			{
				base.SetColumnValue("ma_donvitinh", value);
			}
		}

		// Token: 0x17001D1A RID: 7450
		// (get) Token: 0x06005540 RID: 21824 RVA: 0x0015487C File Offset: 0x00152A7C
		// (set) Token: 0x06005541 RID: 21825 RVA: 0x00154899 File Offset: 0x00152A99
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

		// Token: 0x17001D1B RID: 7451
		// (get) Token: 0x06005542 RID: 21826 RVA: 0x001548AC File Offset: 0x00152AAC
		// (set) Token: 0x06005543 RID: 21827 RVA: 0x001548C9 File Offset: 0x00152AC9
		[XmlAttribute("HoatChat")]
		[Bindable(true)]
		public string HoatChat
		{
			get
			{
				return this.GetColumnValue<string>("hoat_chat");
			}
			set
			{
				base.SetColumnValue("hoat_chat", value);
			}
		}

		// Token: 0x17001D1C RID: 7452
		// (get) Token: 0x06005544 RID: 21828 RVA: 0x001548DC File Offset: 0x00152ADC
		// (set) Token: 0x06005545 RID: 21829 RVA: 0x001548F9 File Offset: 0x00152AF9
		[XmlAttribute("HamLuong")]
		[Bindable(true)]
		public string HamLuong
		{
			get
			{
				return this.GetColumnValue<string>("ham_luong");
			}
			set
			{
				base.SetColumnValue("ham_luong", value);
			}
		}

		// Token: 0x17001D1D RID: 7453
		// (get) Token: 0x06005546 RID: 21830 RVA: 0x0015490C File Offset: 0x00152B0C
		// (set) Token: 0x06005547 RID: 21831 RVA: 0x00154929 File Offset: 0x00152B29
		[XmlAttribute("HangSanxuat")]
		[Bindable(true)]
		public string HangSanxuat
		{
			get
			{
				return this.GetColumnValue<string>("hang_sanxuat");
			}
			set
			{
				base.SetColumnValue("hang_sanxuat", value);
			}
		}

		// Token: 0x17001D1E RID: 7454
		// (get) Token: 0x06005548 RID: 21832 RVA: 0x0015493C File Offset: 0x00152B3C
		// (set) Token: 0x06005549 RID: 21833 RVA: 0x00154959 File Offset: 0x00152B59
		[Bindable(true)]
		[XmlAttribute("SoDangky")]
		public string SoDangky
		{
			get
			{
				return this.GetColumnValue<string>("so_dangky");
			}
			set
			{
				base.SetColumnValue("so_dangky", value);
			}
		}

		// Token: 0x17001D1F RID: 7455
		// (get) Token: 0x0600554A RID: 21834 RVA: 0x0015496C File Offset: 0x00152B6C
		// (set) Token: 0x0600554B RID: 21835 RVA: 0x00154989 File Offset: 0x00152B89
		[XmlAttribute("NuocSanxuat")]
		[Bindable(true)]
		public string NuocSanxuat
		{
			get
			{
				return this.GetColumnValue<string>("nuoc_sanxuat");
			}
			set
			{
				base.SetColumnValue("nuoc_sanxuat", value);
			}
		}

		// Token: 0x17001D20 RID: 7456
		// (get) Token: 0x0600554C RID: 21836 RVA: 0x0015499C File Offset: 0x00152B9C
		// (set) Token: 0x0600554D RID: 21837 RVA: 0x001549B9 File Offset: 0x00152BB9
		[Bindable(true)]
		[XmlAttribute("TrangThai")]
		public byte TrangThai
		{
			get
			{
				return this.GetColumnValue<byte>("trang_thai");
			}
			set
			{
				base.SetColumnValue("trang_thai", value);
			}
		}

		// Token: 0x17001D21 RID: 7457
		// (get) Token: 0x0600554E RID: 21838 RVA: 0x001549D0 File Offset: 0x00152BD0
		// (set) Token: 0x0600554F RID: 21839 RVA: 0x001549ED File Offset: 0x00152BED
		[XmlAttribute("DangBaoche")]
		[Bindable(true)]
		public string DangBaoche
		{
			get
			{
				return this.GetColumnValue<string>("dang_baoche");
			}
			set
			{
				base.SetColumnValue("dang_baoche", value);
			}
		}

		// Token: 0x17001D22 RID: 7458
		// (get) Token: 0x06005550 RID: 21840 RVA: 0x00154A00 File Offset: 0x00152C00
		// (set) Token: 0x06005551 RID: 21841 RVA: 0x00154A1D File Offset: 0x00152C1D
		[XmlAttribute("GioihanKedon")]
		[Bindable(true)]
		public short? GioihanKedon
		{
			get
			{
				return this.GetColumnValue<short?>("gioihan_kedon");
			}
			set
			{
				base.SetColumnValue("gioihan_kedon", value);
			}
		}

		// Token: 0x17001D23 RID: 7459
		// (get) Token: 0x06005552 RID: 21842 RVA: 0x00154A34 File Offset: 0x00152C34
		// (set) Token: 0x06005553 RID: 21843 RVA: 0x00154A51 File Offset: 0x00152C51
		[XmlAttribute("DonviBut")]
		[Bindable(true)]
		public int? DonviBut
		{
			get
			{
				return this.GetColumnValue<int?>("donvi_but");
			}
			set
			{
				base.SetColumnValue("donvi_but", value);
			}
		}

		// Token: 0x17001D24 RID: 7460
		// (get) Token: 0x06005554 RID: 21844 RVA: 0x00154A68 File Offset: 0x00152C68
		// (set) Token: 0x06005555 RID: 21845 RVA: 0x00154A85 File Offset: 0x00152C85
		[Bindable(true)]
		[XmlAttribute("KieuThuocvattu")]
		public string KieuThuocvattu
		{
			get
			{
				return this.GetColumnValue<string>("kieu_thuocvattu");
			}
			set
			{
				base.SetColumnValue("kieu_thuocvattu", value);
			}
		}

		// Token: 0x17001D25 RID: 7461
		// (get) Token: 0x06005556 RID: 21846 RVA: 0x00154A98 File Offset: 0x00152C98
		// (set) Token: 0x06005557 RID: 21847 RVA: 0x00154AB5 File Offset: 0x00152CB5
		[Bindable(true)]
		[XmlAttribute("NoitruNgoaitru")]
		public string NoitruNgoaitru
		{
			get
			{
				return this.GetColumnValue<string>("noitru_ngoaitru");
			}
			set
			{
				base.SetColumnValue("noitru_ngoaitru", value);
			}
		}

		// Token: 0x17001D26 RID: 7462
		// (get) Token: 0x06005558 RID: 21848 RVA: 0x00154AC8 File Offset: 0x00152CC8
		// (set) Token: 0x06005559 RID: 21849 RVA: 0x00154AE5 File Offset: 0x00152CE5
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

		// Token: 0x17001D27 RID: 7463
		// (get) Token: 0x0600555A RID: 21850 RVA: 0x00154AFC File Offset: 0x00152CFC
		// (set) Token: 0x0600555B RID: 21851 RVA: 0x00154B19 File Offset: 0x00152D19
		[Bindable(true)]
		[XmlAttribute("GiaBhyt")]
		public decimal? GiaBhyt
		{
			get
			{
				return this.GetColumnValue<decimal?>("gia_bhyt");
			}
			set
			{
				base.SetColumnValue("gia_bhyt", value);
			}
		}

		// Token: 0x17001D28 RID: 7464
		// (get) Token: 0x0600555C RID: 21852 RVA: 0x00154B30 File Offset: 0x00152D30
		// (set) Token: 0x0600555D RID: 21853 RVA: 0x00154B4D File Offset: 0x00152D4D
		[XmlAttribute("PhuthuDungtuyen")]
		[Bindable(true)]
		public decimal? PhuthuDungtuyen
		{
			get
			{
				return this.GetColumnValue<decimal?>("phuthu_dungtuyen");
			}
			set
			{
				base.SetColumnValue("phuthu_dungtuyen", value);
			}
		}

		// Token: 0x17001D29 RID: 7465
		// (get) Token: 0x0600555E RID: 21854 RVA: 0x00154B64 File Offset: 0x00152D64
		// (set) Token: 0x0600555F RID: 21855 RVA: 0x00154B81 File Offset: 0x00152D81
		[XmlAttribute("PhuthuTraituyen")]
		[Bindable(true)]
		public decimal? PhuthuTraituyen
		{
			get
			{
				return this.GetColumnValue<decimal?>("phuthu_traituyen");
			}
			set
			{
				base.SetColumnValue("phuthu_traituyen", value);
			}
		}

		// Token: 0x17001D2A RID: 7466
		// (get) Token: 0x06005560 RID: 21856 RVA: 0x00154B98 File Offset: 0x00152D98
		// (set) Token: 0x06005561 RID: 21857 RVA: 0x00154BB5 File Offset: 0x00152DB5
		[XmlAttribute("CoChiathuoc")]
		[Bindable(true)]
		public byte? CoChiathuoc
		{
			get
			{
				return this.GetColumnValue<byte?>("co_chiathuoc");
			}
			set
			{
				base.SetColumnValue("co_chiathuoc", value);
			}
		}

		// Token: 0x17001D2B RID: 7467
		// (get) Token: 0x06005562 RID: 21858 RVA: 0x00154BCC File Offset: 0x00152DCC
		// (set) Token: 0x06005563 RID: 21859 RVA: 0x00154BE9 File Offset: 0x00152DE9
		[Bindable(true)]
		[XmlAttribute("SluongChia")]
		public int? SluongChia
		{
			get
			{
				return this.GetColumnValue<int?>("sluong_chia");
			}
			set
			{
				base.SetColumnValue("sluong_chia", value);
			}
		}

		// Token: 0x17001D2C RID: 7468
		// (get) Token: 0x06005564 RID: 21860 RVA: 0x00154C00 File Offset: 0x00152E00
		// (set) Token: 0x06005565 RID: 21861 RVA: 0x00154C1D File Offset: 0x00152E1D
		[XmlAttribute("DongiaChia")]
		[Bindable(true)]
		public decimal? DongiaChia
		{
			get
			{
				return this.GetColumnValue<decimal?>("dongia_chia");
			}
			set
			{
				base.SetColumnValue("dongia_chia", value);
			}
		}

		// Token: 0x17001D2D RID: 7469
		// (get) Token: 0x06005566 RID: 21862 RVA: 0x00154C34 File Offset: 0x00152E34
		// (set) Token: 0x06005567 RID: 21863 RVA: 0x00154C51 File Offset: 0x00152E51
		[XmlAttribute("MaDvichia")]
		[Bindable(true)]
		public string MaDvichia
		{
			get
			{
				return this.GetColumnValue<string>("ma_dvichia");
			}
			set
			{
				base.SetColumnValue("ma_dvichia", value);
			}
		}

		// Token: 0x17001D2E RID: 7470
		// (get) Token: 0x06005568 RID: 21864 RVA: 0x00154C64 File Offset: 0x00152E64
		// (set) Token: 0x06005569 RID: 21865 RVA: 0x00154C81 File Offset: 0x00152E81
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

		// Token: 0x17001D2F RID: 7471
		// (get) Token: 0x0600556A RID: 21866 RVA: 0x00154C94 File Offset: 0x00152E94
		// (set) Token: 0x0600556B RID: 21867 RVA: 0x00154CB1 File Offset: 0x00152EB1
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

		// Token: 0x17001D30 RID: 7472
		// (get) Token: 0x0600556C RID: 21868 RVA: 0x00154CC8 File Offset: 0x00152EC8
		// (set) Token: 0x0600556D RID: 21869 RVA: 0x00154CE5 File Offset: 0x00152EE5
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

		// Token: 0x17001D31 RID: 7473
		// (get) Token: 0x0600556E RID: 21870 RVA: 0x00154CFC File Offset: 0x00152EFC
		// (set) Token: 0x0600556F RID: 21871 RVA: 0x00154D19 File Offset: 0x00152F19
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

		// Token: 0x17001D32 RID: 7474
		// (get) Token: 0x06005570 RID: 21872 RVA: 0x00154D2C File Offset: 0x00152F2C
		// (set) Token: 0x06005571 RID: 21873 RVA: 0x00154D49 File Offset: 0x00152F49
		[XmlAttribute("KieuBiendong")]
		[Bindable(true)]
		public string KieuBiendong
		{
			get
			{
				return this.GetColumnValue<string>("kieu_biendong");
			}
			set
			{
				base.SetColumnValue("kieu_biendong", value);
			}
		}

		// Token: 0x17001D33 RID: 7475
		// (get) Token: 0x06005572 RID: 21874 RVA: 0x00154D5C File Offset: 0x00152F5C
		// (set) Token: 0x06005573 RID: 21875 RVA: 0x00154D79 File Offset: 0x00152F79
		[XmlAttribute("CachSudung")]
		[Bindable(true)]
		public string CachSudung
		{
			get
			{
				return this.GetColumnValue<string>("cach_sudung");
			}
			set
			{
				base.SetColumnValue("cach_sudung", value);
			}
		}

		// Token: 0x17001D34 RID: 7476
		// (get) Token: 0x06005574 RID: 21876 RVA: 0x00154D8C File Offset: 0x00152F8C
		// (set) Token: 0x06005575 RID: 21877 RVA: 0x00154DA9 File Offset: 0x00152FA9
		[Bindable(true)]
		[XmlAttribute("SingleService")]
		public byte? SingleService
		{
			get
			{
				return this.GetColumnValue<byte?>("single_service");
			}
			set
			{
				base.SetColumnValue("single_service", value);
			}
		}

		// Token: 0x17001D35 RID: 7477
		// (get) Token: 0x06005576 RID: 21878 RVA: 0x00154DC0 File Offset: 0x00152FC0
		// (set) Token: 0x06005577 RID: 21879 RVA: 0x00154DDD File Offset: 0x00152FDD
		[Bindable(true)]
		[XmlAttribute("SluongVuottran")]
		public int? SluongVuottran
		{
			get
			{
				return this.GetColumnValue<int?>("sluong_vuottran");
			}
			set
			{
				base.SetColumnValue("sluong_vuottran", value);
			}
		}

		// Token: 0x17001D36 RID: 7478
		// (get) Token: 0x06005578 RID: 21880 RVA: 0x00154DF4 File Offset: 0x00152FF4
		// (set) Token: 0x06005579 RID: 21881 RVA: 0x00154E11 File Offset: 0x00153011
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

		// Token: 0x17001D37 RID: 7479
		// (get) Token: 0x0600557A RID: 21882 RVA: 0x00154E24 File Offset: 0x00153024
		// (set) Token: 0x0600557B RID: 21883 RVA: 0x00154E41 File Offset: 0x00153041
		[XmlAttribute("GiaDv")]
		[Bindable(true)]
		public decimal? GiaDv
		{
			get
			{
				return this.GetColumnValue<decimal?>("gia_dv");
			}
			set
			{
				base.SetColumnValue("gia_dv", value);
			}
		}

		// Token: 0x17001D38 RID: 7480
		// (get) Token: 0x0600557C RID: 21884 RVA: 0x00154E58 File Offset: 0x00153058
		// (set) Token: 0x0600557D RID: 21885 RVA: 0x00154E75 File Offset: 0x00153075
		[Bindable(true)]
		[XmlAttribute("CongBo")]
		public string CongBo
		{
			get
			{
				return this.GetColumnValue<string>("cong_bo");
			}
			set
			{
				base.SetColumnValue("cong_bo", value);
			}
		}

		// Token: 0x17001D39 RID: 7481
		// (get) Token: 0x0600557E RID: 21886 RVA: 0x00154E88 File Offset: 0x00153088
		// (set) Token: 0x0600557F RID: 21887 RVA: 0x00154EA5 File Offset: 0x001530A5
		[Bindable(true)]
		[XmlAttribute("IdNhathau")]
		public string IdNhathau
		{
			get
			{
				return this.GetColumnValue<string>("id_nhathau");
			}
			set
			{
				base.SetColumnValue("id_nhathau", value);
			}
		}

		// Token: 0x17001D3A RID: 7482
		// (get) Token: 0x06005580 RID: 21888 RVA: 0x00154EB8 File Offset: 0x001530B8
		// (set) Token: 0x06005581 RID: 21889 RVA: 0x00154ED5 File Offset: 0x001530D5
		[Bindable(true)]
		[XmlAttribute("LoaiThau")]
		public string LoaiThau
		{
			get
			{
				return this.GetColumnValue<string>("loai_thau");
			}
			set
			{
				base.SetColumnValue("loai_thau", value);
			}
		}

		// Token: 0x17001D3B RID: 7483
		// (get) Token: 0x06005582 RID: 21890 RVA: 0x00154EE8 File Offset: 0x001530E8
		// (set) Token: 0x06005583 RID: 21891 RVA: 0x00154F05 File Offset: 0x00153105
		[XmlAttribute("NhomThau")]
		[Bindable(true)]
		public string NhomThau
		{
			get
			{
				return this.GetColumnValue<string>("nhom_thau");
			}
			set
			{
				base.SetColumnValue("nhom_thau", value);
			}
		}

		// Token: 0x17001D3C RID: 7484
		// (get) Token: 0x06005584 RID: 21892 RVA: 0x00154F18 File Offset: 0x00153118
		// (set) Token: 0x06005585 RID: 21893 RVA: 0x00154F35 File Offset: 0x00153135
		[Bindable(true)]
		[XmlAttribute("IdHoatchat")]
		public int? IdHoatchat
		{
			get
			{
				return this.GetColumnValue<int?>("id_hoatchat");
			}
			set
			{
				base.SetColumnValue("id_hoatchat", value);
			}
		}

		// Token: 0x17001D3D RID: 7485
		// (get) Token: 0x06005586 RID: 21894 RVA: 0x00154F4C File Offset: 0x0015314C
		// (set) Token: 0x06005587 RID: 21895 RVA: 0x00154F69 File Offset: 0x00153169
		[XmlAttribute("TenLoaithuoc")]
		[Bindable(true)]
		public string TenLoaithuoc
		{
			get
			{
				return this.GetColumnValue<string>("ten_loaithuoc");
			}
			set
			{
				base.SetColumnValue("ten_loaithuoc", value);
			}
		}

		// Token: 0x17001D3E RID: 7486
		// (get) Token: 0x06005588 RID: 21896 RVA: 0x00154F7C File Offset: 0x0015317C
		// (set) Token: 0x06005589 RID: 21897 RVA: 0x00154F99 File Offset: 0x00153199
		[XmlAttribute("MaLoaithuoc")]
		[Bindable(true)]
		public string MaLoaithuoc
		{
			get
			{
				return this.GetColumnValue<string>("ma_loaithuoc");
			}
			set
			{
				base.SetColumnValue("ma_loaithuoc", value);
			}
		}

		// Token: 0x17001D3F RID: 7487
		// (get) Token: 0x0600558A RID: 21898 RVA: 0x00154FAC File Offset: 0x001531AC
		// (set) Token: 0x0600558B RID: 21899 RVA: 0x00154FC9 File Offset: 0x001531C9
		[XmlAttribute("TenthuocBietduoc")]
		[Bindable(true)]
		public string TenthuocBietduoc
		{
			get
			{
				return this.GetColumnValue<string>("tenthuoc_bietduoc");
			}
			set
			{
				base.SetColumnValue("tenthuoc_bietduoc", value);
			}
		}

		// Token: 0x17001D40 RID: 7488
		// (get) Token: 0x0600558C RID: 21900 RVA: 0x00154FDC File Offset: 0x001531DC
		// (set) Token: 0x0600558D RID: 21901 RVA: 0x00154FF9 File Offset: 0x001531F9
		[Bindable(true)]
		[XmlAttribute("UnSignedThuoc")]
		public string UnSignedThuoc
		{
			get
			{
				return this.GetColumnValue<string>("UnSigned_thuoc");
			}
			set
			{
				base.SetColumnValue("UnSigned_thuoc", value);
			}
		}

		// Token: 0x17001D41 RID: 7489
		// (get) Token: 0x0600558E RID: 21902 RVA: 0x0015500C File Offset: 0x0015320C
		// (set) Token: 0x0600558F RID: 21903 RVA: 0x00155029 File Offset: 0x00153229
		[Bindable(true)]
		[XmlAttribute("CoQhe")]
		public int CoQhe
		{
			get
			{
				return this.GetColumnValue<int>("co_qhe");
			}
			set
			{
				base.SetColumnValue("co_qhe", value);
			}
		}

		// Token: 0x17001D42 RID: 7490
		// (get) Token: 0x06005590 RID: 21904 RVA: 0x00155040 File Offset: 0x00153240
		// (set) Token: 0x06005591 RID: 21905 RVA: 0x0015505D File Offset: 0x0015325D
		[Bindable(true)]
		[XmlAttribute("MaNhomthuoc")]
		public string MaNhomthuoc
		{
			get
			{
				return this.GetColumnValue<string>("ma_nhomthuoc");
			}
			set
			{
				base.SetColumnValue("ma_nhomthuoc", value);
			}
		}

		// Token: 0x17001D43 RID: 7491
		// (get) Token: 0x06005592 RID: 21906 RVA: 0x00155070 File Offset: 0x00153270
		// (set) Token: 0x06005593 RID: 21907 RVA: 0x0015508D File Offset: 0x0015328D
		[XmlAttribute("InRieng")]
		[Bindable(true)]
		public short? InRieng
		{
			get
			{
				return this.GetColumnValue<short?>("in_rieng");
			}
			set
			{
				base.SetColumnValue("in_rieng", value);
			}
		}

		// Token: 0x17001D44 RID: 7492
		// (get) Token: 0x06005594 RID: 21908 RVA: 0x001550A4 File Offset: 0x001532A4
		// (set) Token: 0x06005595 RID: 21909 RVA: 0x001550C1 File Offset: 0x001532C1
		[Bindable(true)]
		[XmlAttribute("SttHthiLoaithuoc")]
		public short SttHthiLoaithuoc
		{
			get
			{
				return this.GetColumnValue<short>("stt_hthi_loaithuoc");
			}
			set
			{
				base.SetColumnValue("stt_hthi_loaithuoc", value);
			}
		}

		// Token: 0x17001D45 RID: 7493
		// (get) Token: 0x06005596 RID: 21910 RVA: 0x001550D8 File Offset: 0x001532D8
		// (set) Token: 0x06005597 RID: 21911 RVA: 0x001550F5 File Offset: 0x001532F5
		[XmlAttribute("TenNhomthuoc")]
		[Bindable(true)]
		public string TenNhomthuoc
		{
			get
			{
				return this.GetColumnValue<string>("ten_nhomthuoc");
			}
			set
			{
				base.SetColumnValue("ten_nhomthuoc", value);
			}
		}

		// Token: 0x17001D46 RID: 7494
		// (get) Token: 0x06005598 RID: 21912 RVA: 0x00155108 File Offset: 0x00153308
		// (set) Token: 0x06005599 RID: 21913 RVA: 0x00155125 File Offset: 0x00153325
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

		// Token: 0x17001D47 RID: 7495
		// (get) Token: 0x0600559A RID: 21914 RVA: 0x00155138 File Offset: 0x00153338
		// (set) Token: 0x0600559B RID: 21915 RVA: 0x00155155 File Offset: 0x00153355
		[XmlAttribute("TenDonvichia")]
		[Bindable(true)]
		public string TenDonvichia
		{
			get
			{
				return this.GetColumnValue<string>("ten_donvichia");
			}
			set
			{
				base.SetColumnValue("ten_donvichia", value);
			}
		}

		// Token: 0x17001D48 RID: 7496
		// (get) Token: 0x0600559C RID: 21916 RVA: 0x00155168 File Offset: 0x00153368
		// (set) Token: 0x0600559D RID: 21917 RVA: 0x00155185 File Offset: 0x00153385
		[Bindable(true)]
		[XmlAttribute("TenCachsudung")]
		public string TenCachsudung
		{
			get
			{
				return this.GetColumnValue<string>("ten_cachsudung");
			}
			set
			{
				base.SetColumnValue("ten_cachsudung", value);
			}
		}

		// Token: 0x17001D49 RID: 7497
		// (get) Token: 0x0600559E RID: 21918 RVA: 0x00155198 File Offset: 0x00153398
		// (set) Token: 0x0600559F RID: 21919 RVA: 0x001551B5 File Offset: 0x001533B5
		[XmlAttribute("IdThuockho")]
		[Bindable(true)]
		public int IdThuockho
		{
			get
			{
				return this.GetColumnValue<int>("id_thuockho");
			}
			set
			{
				base.SetColumnValue("id_thuockho", value);
			}
		}

		// Token: 0x060055A0 RID: 21920 RVA: 0x001551CC File Offset: 0x001533CC
		public new CT GetColumnValue<CT>(string columnName)
		{
			return base.GetColumnValue<CT>(columnName);
		}

		// Token: 0x060055A1 RID: 21921 RVA: 0x001551E8 File Offset: 0x001533E8
		public object GetColumnValue(string columnName)
		{
			return base.GetColumnValue<object>(columnName);
		}

		// Token: 0x020002BC RID: 700
		public struct Columns
		{
			// Token: 0x0400101E RID: 4126
			public static string IdThuoc = "id_thuoc";

			// Token: 0x0400101F RID: 4127
			public static string MaThuoc = "ma_thuoc";

			// Token: 0x04001020 RID: 4128
			public static string MaQD40 = "ma_QD40";

			// Token: 0x04001021 RID: 4129
			public static string MaQDTinh = "ma_QDTinh";

			// Token: 0x04001022 RID: 4130
			public static string QD31 = "QD31";

			// Token: 0x04001023 RID: 4131
			public static string IdLoaithuoc = "id_loaithuoc";

			// Token: 0x04001024 RID: 4132
			public static string TinhChat = "tinh_chat";

			// Token: 0x04001025 RID: 4133
			public static string TenThuoc = "ten_thuoc";

			// Token: 0x04001026 RID: 4134
			public static string TenBhyt = "ten_bhyt";

			// Token: 0x04001027 RID: 4135
			public static string DonGia = "don_gia";

			// Token: 0x04001028 RID: 4136
			public static string MaDonvitinh = "ma_donvitinh";

			// Token: 0x04001029 RID: 4137
			public static string MotaThem = "mota_them";

			// Token: 0x0400102A RID: 4138
			public static string HoatChat = "hoat_chat";

			// Token: 0x0400102B RID: 4139
			public static string HamLuong = "ham_luong";

			// Token: 0x0400102C RID: 4140
			public static string HangSanxuat = "hang_sanxuat";

			// Token: 0x0400102D RID: 4141
			public static string SoDangky = "so_dangky";

			// Token: 0x0400102E RID: 4142
			public static string NuocSanxuat = "nuoc_sanxuat";

			// Token: 0x0400102F RID: 4143
			public static string TrangThai = "trang_thai";

			// Token: 0x04001030 RID: 4144
			public static string DangBaoche = "dang_baoche";

			// Token: 0x04001031 RID: 4145
			public static string GioihanKedon = "gioihan_kedon";

			// Token: 0x04001032 RID: 4146
			public static string DonviBut = "donvi_but";

			// Token: 0x04001033 RID: 4147
			public static string KieuThuocvattu = "kieu_thuocvattu";

			// Token: 0x04001034 RID: 4148
			public static string NoitruNgoaitru = "noitru_ngoaitru";

			// Token: 0x04001035 RID: 4149
			public static string TuTuc = "tu_tuc";

			// Token: 0x04001036 RID: 4150
			public static string GiaBhyt = "gia_bhyt";

			// Token: 0x04001037 RID: 4151
			public static string PhuthuDungtuyen = "phuthu_dungtuyen";

			// Token: 0x04001038 RID: 4152
			public static string PhuthuTraituyen = "phuthu_traituyen";

			// Token: 0x04001039 RID: 4153
			public static string CoChiathuoc = "co_chiathuoc";

			// Token: 0x0400103A RID: 4154
			public static string SluongChia = "sluong_chia";

			// Token: 0x0400103B RID: 4155
			public static string DongiaChia = "dongia_chia";

			// Token: 0x0400103C RID: 4156
			public static string MaDvichia = "ma_dvichia";

			// Token: 0x0400103D RID: 4157
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x0400103E RID: 4158
			public static string NgayTao = "ngay_tao";

			// Token: 0x0400103F RID: 4159
			public static string NgaySua = "ngay_sua";

			// Token: 0x04001040 RID: 4160
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04001041 RID: 4161
			public static string KieuBiendong = "kieu_biendong";

			// Token: 0x04001042 RID: 4162
			public static string CachSudung = "cach_sudung";

			// Token: 0x04001043 RID: 4163
			public static string SingleService = "single_service";

			// Token: 0x04001044 RID: 4164
			public static string SluongVuottran = "sluong_vuottran";

			// Token: 0x04001045 RID: 4165
			public static string LastActionName = "LastActionName";

			// Token: 0x04001046 RID: 4166
			public static string GiaDv = "gia_dv";

			// Token: 0x04001047 RID: 4167
			public static string CongBo = "cong_bo";

			// Token: 0x04001048 RID: 4168
			public static string IdNhathau = "id_nhathau";

			// Token: 0x04001049 RID: 4169
			public static string LoaiThau = "loai_thau";

			// Token: 0x0400104A RID: 4170
			public static string NhomThau = "nhom_thau";

			// Token: 0x0400104B RID: 4171
			public static string IdHoatchat = "id_hoatchat";

			// Token: 0x0400104C RID: 4172
			public static string TenLoaithuoc = "ten_loaithuoc";

			// Token: 0x0400104D RID: 4173
			public static string MaLoaithuoc = "ma_loaithuoc";

			// Token: 0x0400104E RID: 4174
			public static string TenthuocBietduoc = "tenthuoc_bietduoc";

			// Token: 0x0400104F RID: 4175
			public static string UnSignedThuoc = "UnSigned_thuoc";

			// Token: 0x04001050 RID: 4176
			public static string CoQhe = "co_qhe";

			// Token: 0x04001051 RID: 4177
			public static string MaNhomthuoc = "ma_nhomthuoc";

			// Token: 0x04001052 RID: 4178
			public static string InRieng = "in_rieng";

			// Token: 0x04001053 RID: 4179
			public static string SttHthiLoaithuoc = "stt_hthi_loaithuoc";

			// Token: 0x04001054 RID: 4180
			public static string TenNhomthuoc = "ten_nhomthuoc";

			// Token: 0x04001055 RID: 4181
			public static string TenDonvitinh = "ten_donvitinh";

			// Token: 0x04001056 RID: 4182
			public static string TenDonvichia = "ten_donvichia";

			// Token: 0x04001057 RID: 4183
			public static string TenCachsudung = "ten_cachsudung";

			// Token: 0x04001058 RID: 4184
			public static string IdThuockho = "id_thuockho";
		}
	}
}
