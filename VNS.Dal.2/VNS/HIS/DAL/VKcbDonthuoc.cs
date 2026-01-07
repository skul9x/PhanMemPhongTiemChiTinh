using System;
using System.ComponentModel;
using System.Data;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020002C1 RID: 705
	[Serializable]
	public class VKcbDonthuoc : ReadOnlyRecord<VKcbDonthuoc>, IReadOnlyRecord
	{
		// Token: 0x060056AE RID: 22190 RVA: 0x0015A51E File Offset: 0x0015871E
		protected static void SetSQLProps()
		{
			VKcbDonthuoc.GetTableSchema();
		}

		// Token: 0x17001DCA RID: 7626
		// (get) Token: 0x060056AF RID: 22191 RVA: 0x0015A528 File Offset: 0x00158728
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<VKcbDonthuoc>.BaseSchema == null)
				{
					VKcbDonthuoc.SetSQLProps();
				}
				return RecordBase<VKcbDonthuoc>.BaseSchema;
			}
		}

		// Token: 0x060056B0 RID: 22192 RVA: 0x0015A558 File Offset: 0x00158758
		private static void GetTableSchema()
		{
			if (!RecordBase<VKcbDonthuoc>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("v_kcb_donthuoc", TableType.View, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_donthuoc";
				tableColumn.DataType = DbType.Int64;
				tableColumn.MaxLength = 0;
				tableColumn.AutoIncrement = false;
				tableColumn.IsNullable = false;
				tableColumn.IsPrimaryKey = false;
				tableColumn.IsForeignKey = false;
				tableColumn.IsReadOnly = false;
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
				tableColumn10.ColumnName = "trang_thai";
				tableColumn10.DataType = DbType.Byte;
				tableColumn10.MaxLength = 0;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = false;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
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
				tableColumn13.ColumnName = "ngay_thanhtoan";
				tableColumn13.DataType = DbType.DateTime;
				tableColumn13.MaxLength = 0;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = true;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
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
				table.Columns.Add(tableColumn51);
				TableSchema.TableColumn tableColumn52 = new TableSchema.TableColumn(table);
				tableColumn52.ColumnName = "CHON";
				tableColumn52.DataType = DbType.Int32;
				tableColumn52.MaxLength = 0;
				tableColumn52.AutoIncrement = false;
				tableColumn52.IsNullable = false;
				tableColumn52.IsPrimaryKey = false;
				tableColumn52.IsForeignKey = false;
				tableColumn52.IsReadOnly = false;
				table.Columns.Add(tableColumn52);
				TableSchema.TableColumn tableColumn53 = new TableSchema.TableColumn(table);
				tableColumn53.ColumnName = "ten_nhanvien";
				tableColumn53.DataType = DbType.String;
				tableColumn53.MaxLength = 100;
				tableColumn53.AutoIncrement = false;
				tableColumn53.IsNullable = true;
				tableColumn53.IsPrimaryKey = false;
				tableColumn53.IsForeignKey = false;
				tableColumn53.IsReadOnly = false;
				table.Columns.Add(tableColumn53);
				TableSchema.TableColumn tableColumn54 = new TableSchema.TableColumn(table);
				tableColumn54.ColumnName = "ptram_bhyt_noitru";
				tableColumn54.DataType = DbType.Decimal;
				tableColumn54.MaxLength = 0;
				tableColumn54.AutoIncrement = false;
				tableColumn54.IsNullable = true;
				tableColumn54.IsPrimaryKey = false;
				tableColumn54.IsForeignKey = false;
				tableColumn54.IsReadOnly = false;
				table.Columns.Add(tableColumn54);
				TableSchema.TableColumn tableColumn55 = new TableSchema.TableColumn(table);
				tableColumn55.ColumnName = "TT";
				tableColumn55.DataType = DbType.Decimal;
				tableColumn55.MaxLength = 0;
				tableColumn55.AutoIncrement = false;
				tableColumn55.IsNullable = true;
				tableColumn55.IsPrimaryKey = false;
				tableColumn55.IsForeignKey = false;
				tableColumn55.IsReadOnly = false;
				table.Columns.Add(tableColumn55);
				TableSchema.TableColumn tableColumn56 = new TableSchema.TableColumn(table);
				tableColumn56.ColumnName = "TT_BN";
				tableColumn56.DataType = DbType.Decimal;
				tableColumn56.MaxLength = 0;
				tableColumn56.AutoIncrement = false;
				tableColumn56.IsNullable = true;
				tableColumn56.IsPrimaryKey = false;
				tableColumn56.IsForeignKey = false;
				tableColumn56.IsReadOnly = false;
				table.Columns.Add(tableColumn56);
				TableSchema.TableColumn tableColumn57 = new TableSchema.TableColumn(table);
				tableColumn57.ColumnName = "TT_BN_KHONG_PHUTHU";
				tableColumn57.DataType = DbType.Decimal;
				tableColumn57.MaxLength = 0;
				tableColumn57.AutoIncrement = false;
				tableColumn57.IsNullable = true;
				tableColumn57.IsPrimaryKey = false;
				tableColumn57.IsForeignKey = false;
				tableColumn57.IsReadOnly = false;
				table.Columns.Add(tableColumn57);
				TableSchema.TableColumn tableColumn58 = new TableSchema.TableColumn(table);
				tableColumn58.ColumnName = "TT_BHYT";
				tableColumn58.DataType = DbType.Decimal;
				tableColumn58.MaxLength = 0;
				tableColumn58.AutoIncrement = false;
				tableColumn58.IsNullable = true;
				tableColumn58.IsPrimaryKey = false;
				tableColumn58.IsForeignKey = false;
				tableColumn58.IsReadOnly = false;
				table.Columns.Add(tableColumn58);
				TableSchema.TableColumn tableColumn59 = new TableSchema.TableColumn(table);
				tableColumn59.ColumnName = "TT_KHONG_PHUTHU";
				tableColumn59.DataType = DbType.Decimal;
				tableColumn59.MaxLength = 0;
				tableColumn59.AutoIncrement = false;
				tableColumn59.IsNullable = true;
				tableColumn59.IsPrimaryKey = false;
				tableColumn59.IsForeignKey = false;
				tableColumn59.IsReadOnly = false;
				table.Columns.Add(tableColumn59);
				TableSchema.TableColumn tableColumn60 = new TableSchema.TableColumn(table);
				tableColumn60.ColumnName = "TT_PHUTHU";
				tableColumn60.DataType = DbType.Decimal;
				tableColumn60.MaxLength = 0;
				tableColumn60.AutoIncrement = false;
				tableColumn60.IsNullable = true;
				tableColumn60.IsPrimaryKey = false;
				tableColumn60.IsForeignKey = false;
				tableColumn60.IsReadOnly = false;
				table.Columns.Add(tableColumn60);
				TableSchema.TableColumn tableColumn61 = new TableSchema.TableColumn(table);
				tableColumn61.ColumnName = "ten_donvitinh";
				tableColumn61.DataType = DbType.String;
				tableColumn61.MaxLength = 1000;
				tableColumn61.AutoIncrement = false;
				tableColumn61.IsNullable = false;
				tableColumn61.IsPrimaryKey = false;
				tableColumn61.IsForeignKey = false;
				tableColumn61.IsReadOnly = false;
				table.Columns.Add(tableColumn61);
				TableSchema.TableColumn tableColumn62 = new TableSchema.TableColumn(table);
				tableColumn62.ColumnName = "ten_kho";
				tableColumn62.DataType = DbType.String;
				tableColumn62.MaxLength = 50;
				tableColumn62.AutoIncrement = false;
				tableColumn62.IsNullable = true;
				tableColumn62.IsPrimaryKey = false;
				tableColumn62.IsForeignKey = false;
				tableColumn62.IsReadOnly = false;
				table.Columns.Add(tableColumn62);
				TableSchema.TableColumn tableColumn63 = new TableSchema.TableColumn(table);
				tableColumn63.ColumnName = "id_loaithuoc";
				tableColumn63.DataType = DbType.Int16;
				tableColumn63.MaxLength = 0;
				tableColumn63.AutoIncrement = false;
				tableColumn63.IsNullable = true;
				tableColumn63.IsPrimaryKey = false;
				tableColumn63.IsForeignKey = false;
				tableColumn63.IsReadOnly = false;
				table.Columns.Add(tableColumn63);
				TableSchema.TableColumn tableColumn64 = new TableSchema.TableColumn(table);
				tableColumn64.ColumnName = "ten_phongchidinh";
				tableColumn64.DataType = DbType.String;
				tableColumn64.MaxLength = 100;
				tableColumn64.AutoIncrement = false;
				tableColumn64.IsNullable = true;
				tableColumn64.IsPrimaryKey = false;
				tableColumn64.IsForeignKey = false;
				tableColumn64.IsReadOnly = false;
				table.Columns.Add(tableColumn64);
				TableSchema.TableColumn tableColumn65 = new TableSchema.TableColumn(table);
				tableColumn65.ColumnName = "ten_khoachidinh";
				tableColumn65.DataType = DbType.String;
				tableColumn65.MaxLength = 100;
				tableColumn65.AutoIncrement = false;
				tableColumn65.IsNullable = true;
				tableColumn65.IsPrimaryKey = false;
				tableColumn65.IsForeignKey = false;
				tableColumn65.IsReadOnly = false;
				table.Columns.Add(tableColumn65);
				TableSchema.TableColumn tableColumn66 = new TableSchema.TableColumn(table);
				tableColumn66.ColumnName = "ten_bacsi_chidinh";
				tableColumn66.DataType = DbType.String;
				tableColumn66.MaxLength = 100;
				tableColumn66.AutoIncrement = false;
				tableColumn66.IsNullable = true;
				tableColumn66.IsPrimaryKey = false;
				tableColumn66.IsForeignKey = false;
				tableColumn66.IsReadOnly = false;
				table.Columns.Add(tableColumn66);
				TableSchema.TableColumn tableColumn67 = new TableSchema.TableColumn(table);
				tableColumn67.ColumnName = "ten_nguoitiem";
				tableColumn67.DataType = DbType.String;
				tableColumn67.MaxLength = 100;
				tableColumn67.AutoIncrement = false;
				tableColumn67.IsNullable = true;
				tableColumn67.IsPrimaryKey = false;
				tableColumn67.IsForeignKey = false;
				tableColumn67.IsReadOnly = false;
				table.Columns.Add(tableColumn67);
				TableSchema.TableColumn tableColumn68 = new TableSchema.TableColumn(table);
				tableColumn68.ColumnName = "ten_doituong_kcb";
				tableColumn68.DataType = DbType.String;
				tableColumn68.MaxLength = 100;
				tableColumn68.AutoIncrement = false;
				tableColumn68.IsNullable = true;
				tableColumn68.IsPrimaryKey = false;
				tableColumn68.IsForeignKey = false;
				tableColumn68.IsReadOnly = false;
				table.Columns.Add(tableColumn68);
				TableSchema.TableColumn tableColumn69 = new TableSchema.TableColumn(table);
				tableColumn69.ColumnName = "id_chitietdonthuoc";
				tableColumn69.DataType = DbType.Int64;
				tableColumn69.MaxLength = 0;
				tableColumn69.AutoIncrement = false;
				tableColumn69.IsNullable = false;
				tableColumn69.IsPrimaryKey = false;
				tableColumn69.IsForeignKey = false;
				tableColumn69.IsReadOnly = false;
				table.Columns.Add(tableColumn69);
				TableSchema.TableColumn tableColumn70 = new TableSchema.TableColumn(table);
				tableColumn70.ColumnName = "id_kho";
				tableColumn70.DataType = DbType.Int32;
				tableColumn70.MaxLength = 0;
				tableColumn70.AutoIncrement = false;
				tableColumn70.IsNullable = true;
				tableColumn70.IsPrimaryKey = false;
				tableColumn70.IsForeignKey = false;
				tableColumn70.IsReadOnly = false;
				table.Columns.Add(tableColumn70);
				TableSchema.TableColumn tableColumn71 = new TableSchema.TableColumn(table);
				tableColumn71.ColumnName = "id_thuoc";
				tableColumn71.DataType = DbType.Int32;
				tableColumn71.MaxLength = 0;
				tableColumn71.AutoIncrement = false;
				tableColumn71.IsNullable = false;
				tableColumn71.IsPrimaryKey = false;
				tableColumn71.IsForeignKey = false;
				tableColumn71.IsReadOnly = false;
				table.Columns.Add(tableColumn71);
				TableSchema.TableColumn tableColumn72 = new TableSchema.TableColumn(table);
				tableColumn72.ColumnName = "ngay_hethan";
				tableColumn72.DataType = DbType.DateTime;
				tableColumn72.MaxLength = 0;
				tableColumn72.AutoIncrement = false;
				tableColumn72.IsNullable = false;
				tableColumn72.IsPrimaryKey = false;
				tableColumn72.IsForeignKey = false;
				tableColumn72.IsReadOnly = false;
				table.Columns.Add(tableColumn72);
				TableSchema.TableColumn tableColumn73 = new TableSchema.TableColumn(table);
				tableColumn73.ColumnName = "ptram_bhyt";
				tableColumn73.DataType = DbType.Decimal;
				tableColumn73.MaxLength = 0;
				tableColumn73.AutoIncrement = false;
				tableColumn73.IsNullable = true;
				tableColumn73.IsPrimaryKey = false;
				tableColumn73.IsForeignKey = false;
				tableColumn73.IsReadOnly = false;
				table.Columns.Add(tableColumn73);
				TableSchema.TableColumn tableColumn74 = new TableSchema.TableColumn(table);
				tableColumn74.ColumnName = "ptram_bhyt_goc";
				tableColumn74.DataType = DbType.Decimal;
				tableColumn74.MaxLength = 0;
				tableColumn74.AutoIncrement = false;
				tableColumn74.IsNullable = true;
				tableColumn74.IsPrimaryKey = false;
				tableColumn74.IsForeignKey = false;
				tableColumn74.IsReadOnly = false;
				table.Columns.Add(tableColumn74);
				TableSchema.TableColumn tableColumn75 = new TableSchema.TableColumn(table);
				tableColumn75.ColumnName = "gia_ban";
				tableColumn75.DataType = DbType.Decimal;
				tableColumn75.MaxLength = 0;
				tableColumn75.AutoIncrement = false;
				tableColumn75.IsNullable = true;
				tableColumn75.IsPrimaryKey = false;
				tableColumn75.IsForeignKey = false;
				tableColumn75.IsReadOnly = false;
				table.Columns.Add(tableColumn75);
				TableSchema.TableColumn tableColumn76 = new TableSchema.TableColumn(table);
				tableColumn76.ColumnName = "gia_nhap";
				tableColumn76.DataType = DbType.Decimal;
				tableColumn76.MaxLength = 0;
				tableColumn76.AutoIncrement = false;
				tableColumn76.IsNullable = true;
				tableColumn76.IsPrimaryKey = false;
				tableColumn76.IsForeignKey = false;
				tableColumn76.IsReadOnly = false;
				table.Columns.Add(tableColumn76);
				TableSchema.TableColumn tableColumn77 = new TableSchema.TableColumn(table);
				tableColumn77.ColumnName = "don_gia";
				tableColumn77.DataType = DbType.Decimal;
				tableColumn77.MaxLength = 0;
				tableColumn77.AutoIncrement = false;
				tableColumn77.IsNullable = false;
				tableColumn77.IsPrimaryKey = false;
				tableColumn77.IsForeignKey = false;
				tableColumn77.IsReadOnly = false;
				table.Columns.Add(tableColumn77);
				TableSchema.TableColumn tableColumn78 = new TableSchema.TableColumn(table);
				tableColumn78.ColumnName = "tyle_tt";
				tableColumn78.DataType = DbType.Int32;
				tableColumn78.MaxLength = 0;
				tableColumn78.AutoIncrement = false;
				tableColumn78.IsNullable = false;
				tableColumn78.IsPrimaryKey = false;
				tableColumn78.IsForeignKey = false;
				tableColumn78.IsReadOnly = false;
				table.Columns.Add(tableColumn78);
				TableSchema.TableColumn tableColumn79 = new TableSchema.TableColumn(table);
				tableColumn79.ColumnName = "gia_bhyt";
				tableColumn79.DataType = DbType.Decimal;
				tableColumn79.MaxLength = 0;
				tableColumn79.AutoIncrement = false;
				tableColumn79.IsNullable = true;
				tableColumn79.IsPrimaryKey = false;
				tableColumn79.IsForeignKey = false;
				tableColumn79.IsReadOnly = false;
				table.Columns.Add(tableColumn79);
				TableSchema.TableColumn tableColumn80 = new TableSchema.TableColumn(table);
				tableColumn80.ColumnName = "phu_thu";
				tableColumn80.DataType = DbType.Decimal;
				tableColumn80.MaxLength = 0;
				tableColumn80.AutoIncrement = false;
				tableColumn80.IsNullable = true;
				tableColumn80.IsPrimaryKey = false;
				tableColumn80.IsForeignKey = false;
				tableColumn80.IsReadOnly = false;
				table.Columns.Add(tableColumn80);
				TableSchema.TableColumn tableColumn81 = new TableSchema.TableColumn(table);
				tableColumn81.ColumnName = "bhyt_chitra";
				tableColumn81.DataType = DbType.Decimal;
				tableColumn81.MaxLength = 0;
				tableColumn81.AutoIncrement = false;
				tableColumn81.IsNullable = true;
				tableColumn81.IsPrimaryKey = false;
				tableColumn81.IsForeignKey = false;
				tableColumn81.IsReadOnly = false;
				table.Columns.Add(tableColumn81);
				TableSchema.TableColumn tableColumn82 = new TableSchema.TableColumn(table);
				tableColumn82.ColumnName = "bnhan_chitra";
				tableColumn82.DataType = DbType.Decimal;
				tableColumn82.MaxLength = 0;
				tableColumn82.AutoIncrement = false;
				tableColumn82.IsNullable = true;
				tableColumn82.IsPrimaryKey = false;
				tableColumn82.IsForeignKey = false;
				tableColumn82.IsReadOnly = false;
				table.Columns.Add(tableColumn82);
				TableSchema.TableColumn tableColumn83 = new TableSchema.TableColumn(table);
				tableColumn83.ColumnName = "so_luong";
				tableColumn83.DataType = DbType.Decimal;
				tableColumn83.MaxLength = 0;
				tableColumn83.AutoIncrement = false;
				tableColumn83.IsNullable = false;
				tableColumn83.IsPrimaryKey = false;
				tableColumn83.IsForeignKey = false;
				tableColumn83.IsReadOnly = false;
				table.Columns.Add(tableColumn83);
				TableSchema.TableColumn tableColumn84 = new TableSchema.TableColumn(table);
				tableColumn84.ColumnName = "id_thuockho";
				tableColumn84.DataType = DbType.Int64;
				tableColumn84.MaxLength = 0;
				tableColumn84.AutoIncrement = false;
				tableColumn84.IsNullable = true;
				tableColumn84.IsPrimaryKey = false;
				tableColumn84.IsForeignKey = false;
				tableColumn84.IsReadOnly = false;
				table.Columns.Add(tableColumn84);
				TableSchema.TableColumn tableColumn85 = new TableSchema.TableColumn(table);
				tableColumn85.ColumnName = "so_lo";
				tableColumn85.DataType = DbType.String;
				tableColumn85.MaxLength = 20;
				tableColumn85.AutoIncrement = false;
				tableColumn85.IsNullable = true;
				tableColumn85.IsPrimaryKey = false;
				tableColumn85.IsForeignKey = false;
				tableColumn85.IsReadOnly = false;
				table.Columns.Add(tableColumn85);
				TableSchema.TableColumn tableColumn86 = new TableSchema.TableColumn(table);
				tableColumn86.ColumnName = "so_dky";
				tableColumn86.DataType = DbType.String;
				tableColumn86.MaxLength = 30;
				tableColumn86.AutoIncrement = false;
				tableColumn86.IsNullable = true;
				tableColumn86.IsPrimaryKey = false;
				tableColumn86.IsForeignKey = false;
				tableColumn86.IsReadOnly = false;
				table.Columns.Add(tableColumn86);
				TableSchema.TableColumn tableColumn87 = new TableSchema.TableColumn(table);
				tableColumn87.ColumnName = "tu_tuc";
				tableColumn87.DataType = DbType.Byte;
				tableColumn87.MaxLength = 0;
				tableColumn87.AutoIncrement = false;
				tableColumn87.IsNullable = true;
				tableColumn87.IsPrimaryKey = false;
				tableColumn87.IsForeignKey = false;
				tableColumn87.IsReadOnly = false;
				table.Columns.Add(tableColumn87);
				TableSchema.TableColumn tableColumn88 = new TableSchema.TableColumn(table);
				tableColumn88.ColumnName = "vat";
				tableColumn88.DataType = DbType.Decimal;
				tableColumn88.MaxLength = 0;
				tableColumn88.AutoIncrement = false;
				tableColumn88.IsNullable = true;
				tableColumn88.IsPrimaryKey = false;
				tableColumn88.IsForeignKey = false;
				tableColumn88.IsReadOnly = false;
				table.Columns.Add(tableColumn88);
				TableSchema.TableColumn tableColumn89 = new TableSchema.TableColumn(table);
				tableColumn89.ColumnName = "ma_nhacungcap";
				tableColumn89.DataType = DbType.String;
				tableColumn89.MaxLength = 20;
				tableColumn89.AutoIncrement = false;
				tableColumn89.IsNullable = true;
				tableColumn89.IsPrimaryKey = false;
				tableColumn89.IsForeignKey = false;
				tableColumn89.IsReadOnly = false;
				table.Columns.Add(tableColumn89);
				TableSchema.TableColumn tableColumn90 = new TableSchema.TableColumn(table);
				tableColumn90.ColumnName = "trangthai_bhyt";
				tableColumn90.DataType = DbType.Byte;
				tableColumn90.MaxLength = 0;
				tableColumn90.AutoIncrement = false;
				tableColumn90.IsNullable = true;
				tableColumn90.IsPrimaryKey = false;
				tableColumn90.IsForeignKey = false;
				tableColumn90.IsReadOnly = false;
				table.Columns.Add(tableColumn90);
				TableSchema.TableColumn tableColumn91 = new TableSchema.TableColumn(table);
				tableColumn91.ColumnName = "trangthai_chitiet";
				tableColumn91.DataType = DbType.Byte;
				tableColumn91.MaxLength = 0;
				tableColumn91.AutoIncrement = false;
				tableColumn91.IsNullable = true;
				tableColumn91.IsPrimaryKey = false;
				tableColumn91.IsForeignKey = false;
				tableColumn91.IsReadOnly = false;
				table.Columns.Add(tableColumn91);
				TableSchema.TableColumn tableColumn92 = new TableSchema.TableColumn(table);
				tableColumn92.ColumnName = "id_thanhtoan";
				tableColumn92.DataType = DbType.Int32;
				tableColumn92.MaxLength = 0;
				tableColumn92.AutoIncrement = false;
				tableColumn92.IsNullable = true;
				tableColumn92.IsPrimaryKey = false;
				tableColumn92.IsForeignKey = false;
				tableColumn92.IsReadOnly = false;
				table.Columns.Add(tableColumn92);
				TableSchema.TableColumn tableColumn93 = new TableSchema.TableColumn(table);
				tableColumn93.ColumnName = "ngay_thanhtoan_chitiet";
				tableColumn93.DataType = DbType.DateTime;
				tableColumn93.MaxLength = 0;
				tableColumn93.AutoIncrement = false;
				tableColumn93.IsNullable = true;
				tableColumn93.IsPrimaryKey = false;
				tableColumn93.IsForeignKey = false;
				tableColumn93.IsReadOnly = false;
				table.Columns.Add(tableColumn93);
				TableSchema.TableColumn tableColumn94 = new TableSchema.TableColumn(table);
				tableColumn94.ColumnName = "stt_in";
				tableColumn94.DataType = DbType.Int16;
				tableColumn94.MaxLength = 0;
				tableColumn94.AutoIncrement = false;
				tableColumn94.IsNullable = true;
				tableColumn94.IsPrimaryKey = false;
				tableColumn94.IsForeignKey = false;
				tableColumn94.IsReadOnly = false;
				table.Columns.Add(tableColumn94);
				TableSchema.TableColumn tableColumn95 = new TableSchema.TableColumn(table);
				tableColumn95.ColumnName = "trangthai_thanhtoan_chitiet";
				tableColumn95.DataType = DbType.Byte;
				tableColumn95.MaxLength = 0;
				tableColumn95.AutoIncrement = false;
				tableColumn95.IsNullable = true;
				tableColumn95.IsPrimaryKey = false;
				tableColumn95.IsForeignKey = false;
				tableColumn95.IsReadOnly = false;
				table.Columns.Add(tableColumn95);
				TableSchema.TableColumn tableColumn96 = new TableSchema.TableColumn(table);
				tableColumn96.ColumnName = "cach_dung";
				tableColumn96.DataType = DbType.String;
				tableColumn96.MaxLength = 255;
				tableColumn96.AutoIncrement = false;
				tableColumn96.IsNullable = true;
				tableColumn96.IsPrimaryKey = false;
				tableColumn96.IsForeignKey = false;
				tableColumn96.IsReadOnly = false;
				table.Columns.Add(tableColumn96);
				TableSchema.TableColumn tableColumn97 = new TableSchema.TableColumn(table);
				tableColumn97.ColumnName = "chidan_them";
				tableColumn97.DataType = DbType.String;
				tableColumn97.MaxLength = 255;
				tableColumn97.AutoIncrement = false;
				tableColumn97.IsNullable = true;
				tableColumn97.IsPrimaryKey = false;
				tableColumn97.IsForeignKey = false;
				tableColumn97.IsReadOnly = false;
				table.Columns.Add(tableColumn97);
				TableSchema.TableColumn tableColumn98 = new TableSchema.TableColumn(table);
				tableColumn98.ColumnName = "so_qdinhthau";
				tableColumn98.DataType = DbType.String;
				tableColumn98.MaxLength = 30;
				tableColumn98.AutoIncrement = false;
				tableColumn98.IsNullable = true;
				tableColumn98.IsPrimaryKey = false;
				tableColumn98.IsForeignKey = false;
				tableColumn98.IsReadOnly = false;
				table.Columns.Add(tableColumn98);
				TableSchema.TableColumn tableColumn99 = new TableSchema.TableColumn(table);
				tableColumn99.ColumnName = "donvi_tinh";
				tableColumn99.DataType = DbType.String;
				tableColumn99.MaxLength = 20;
				tableColumn99.AutoIncrement = false;
				tableColumn99.IsNullable = true;
				tableColumn99.IsPrimaryKey = false;
				tableColumn99.IsForeignKey = false;
				tableColumn99.IsReadOnly = false;
				table.Columns.Add(tableColumn99);
				TableSchema.TableColumn tableColumn100 = new TableSchema.TableColumn(table);
				tableColumn100.ColumnName = "solan_dung";
				tableColumn100.DataType = DbType.String;
				tableColumn100.MaxLength = 10;
				tableColumn100.AutoIncrement = false;
				tableColumn100.IsNullable = true;
				tableColumn100.IsPrimaryKey = false;
				tableColumn100.IsForeignKey = false;
				tableColumn100.IsReadOnly = false;
				table.Columns.Add(tableColumn100);
				TableSchema.TableColumn tableColumn101 = new TableSchema.TableColumn(table);
				tableColumn101.ColumnName = "soluong_dung";
				tableColumn101.DataType = DbType.String;
				tableColumn101.MaxLength = 10;
				tableColumn101.AutoIncrement = false;
				tableColumn101.IsNullable = true;
				tableColumn101.IsPrimaryKey = false;
				tableColumn101.IsForeignKey = false;
				tableColumn101.IsReadOnly = false;
				table.Columns.Add(tableColumn101);
				TableSchema.TableColumn tableColumn102 = new TableSchema.TableColumn(table);
				tableColumn102.ColumnName = "sluong_mua";
				tableColumn102.DataType = DbType.Decimal;
				tableColumn102.MaxLength = 0;
				tableColumn102.AutoIncrement = false;
				tableColumn102.IsNullable = true;
				tableColumn102.IsPrimaryKey = false;
				tableColumn102.IsForeignKey = false;
				tableColumn102.IsReadOnly = false;
				table.Columns.Add(tableColumn102);
				TableSchema.TableColumn tableColumn103 = new TableSchema.TableColumn(table);
				tableColumn103.ColumnName = "sluong_linh";
				tableColumn103.DataType = DbType.Decimal;
				tableColumn103.MaxLength = 0;
				tableColumn103.AutoIncrement = false;
				tableColumn103.IsNullable = true;
				tableColumn103.IsPrimaryKey = false;
				tableColumn103.IsForeignKey = false;
				tableColumn103.IsReadOnly = false;
				table.Columns.Add(tableColumn103);
				TableSchema.TableColumn tableColumn104 = new TableSchema.TableColumn(table);
				tableColumn104.ColumnName = "soluong_huy";
				tableColumn104.DataType = DbType.Int32;
				tableColumn104.MaxLength = 0;
				tableColumn104.AutoIncrement = false;
				tableColumn104.IsNullable = true;
				tableColumn104.IsPrimaryKey = false;
				tableColumn104.IsForeignKey = false;
				tableColumn104.IsReadOnly = false;
				table.Columns.Add(tableColumn104);
				TableSchema.TableColumn tableColumn105 = new TableSchema.TableColumn(table);
				tableColumn105.ColumnName = "phuthu_dungtuyen";
				tableColumn105.DataType = DbType.Decimal;
				tableColumn105.MaxLength = 0;
				tableColumn105.AutoIncrement = false;
				tableColumn105.IsNullable = true;
				tableColumn105.IsPrimaryKey = false;
				tableColumn105.IsForeignKey = false;
				tableColumn105.IsReadOnly = false;
				table.Columns.Add(tableColumn105);
				TableSchema.TableColumn tableColumn106 = new TableSchema.TableColumn(table);
				tableColumn106.ColumnName = "phuthu_traituyen";
				tableColumn106.DataType = DbType.Decimal;
				tableColumn106.MaxLength = 0;
				tableColumn106.AutoIncrement = false;
				tableColumn106.IsNullable = true;
				tableColumn106.IsPrimaryKey = false;
				tableColumn106.IsForeignKey = false;
				tableColumn106.IsReadOnly = false;
				table.Columns.Add(tableColumn106);
				TableSchema.TableColumn tableColumn107 = new TableSchema.TableColumn(table);
				tableColumn107.ColumnName = "ngay_nhap";
				tableColumn107.DataType = DbType.DateTime;
				tableColumn107.MaxLength = 0;
				tableColumn107.AutoIncrement = false;
				tableColumn107.IsNullable = true;
				tableColumn107.IsPrimaryKey = false;
				tableColumn107.IsForeignKey = false;
				tableColumn107.IsReadOnly = false;
				table.Columns.Add(tableColumn107);
				TableSchema.TableColumn tableColumn108 = new TableSchema.TableColumn(table);
				tableColumn108.ColumnName = "trangthai_huy";
				tableColumn108.DataType = DbType.Byte;
				tableColumn108.MaxLength = 0;
				tableColumn108.AutoIncrement = false;
				tableColumn108.IsNullable = true;
				tableColumn108.IsPrimaryKey = false;
				tableColumn108.IsForeignKey = false;
				tableColumn108.IsReadOnly = false;
				table.Columns.Add(tableColumn108);
				TableSchema.TableColumn tableColumn109 = new TableSchema.TableColumn(table);
				tableColumn109.ColumnName = "mota_them_chitiet";
				tableColumn109.DataType = DbType.String;
				tableColumn109.MaxLength = 500;
				tableColumn109.AutoIncrement = false;
				tableColumn109.IsNullable = true;
				tableColumn109.IsPrimaryKey = false;
				tableColumn109.IsForeignKey = false;
				tableColumn109.IsReadOnly = false;
				table.Columns.Add(tableColumn109);
				TableSchema.TableColumn tableColumn110 = new TableSchema.TableColumn(table);
				tableColumn110.ColumnName = "sngay_hethan";
				tableColumn110.DataType = DbType.String;
				tableColumn110.MaxLength = 10;
				tableColumn110.AutoIncrement = false;
				tableColumn110.IsNullable = true;
				tableColumn110.IsPrimaryKey = false;
				tableColumn110.IsForeignKey = false;
				tableColumn110.IsReadOnly = false;
				table.Columns.Add(tableColumn110);
				TableSchema.TableColumn tableColumn111 = new TableSchema.TableColumn(table);
				tableColumn111.ColumnName = "sngay_nhap";
				tableColumn111.DataType = DbType.String;
				tableColumn111.MaxLength = 10;
				tableColumn111.AutoIncrement = false;
				tableColumn111.IsNullable = true;
				tableColumn111.IsPrimaryKey = false;
				tableColumn111.IsForeignKey = false;
				tableColumn111.IsReadOnly = false;
				table.Columns.Add(tableColumn111);
				TableSchema.TableColumn tableColumn112 = new TableSchema.TableColumn(table);
				tableColumn112.ColumnName = "madoituong_gia";
				tableColumn112.DataType = DbType.String;
				tableColumn112.MaxLength = 5;
				tableColumn112.AutoIncrement = false;
				tableColumn112.IsNullable = true;
				tableColumn112.IsPrimaryKey = false;
				tableColumn112.IsForeignKey = false;
				tableColumn112.IsReadOnly = false;
				table.Columns.Add(tableColumn112);
				TableSchema.TableColumn tableColumn113 = new TableSchema.TableColumn(table);
				tableColumn113.ColumnName = "kieu_biendong";
				tableColumn113.DataType = DbType.String;
				tableColumn113.MaxLength = 30;
				tableColumn113.AutoIncrement = false;
				tableColumn113.IsNullable = true;
				tableColumn113.IsPrimaryKey = false;
				tableColumn113.IsForeignKey = false;
				tableColumn113.IsReadOnly = false;
				table.Columns.Add(tableColumn113);
				TableSchema.TableColumn tableColumn114 = new TableSchema.TableColumn(table);
				tableColumn114.ColumnName = "mui_thu";
				tableColumn114.DataType = DbType.Byte;
				tableColumn114.MaxLength = 0;
				tableColumn114.AutoIncrement = false;
				tableColumn114.IsNullable = true;
				tableColumn114.IsPrimaryKey = false;
				tableColumn114.IsForeignKey = false;
				tableColumn114.IsReadOnly = false;
				table.Columns.Add(tableColumn114);
				TableSchema.TableColumn tableColumn115 = new TableSchema.TableColumn(table);
				tableColumn115.ColumnName = "ngayhen_muiketiep";
				tableColumn115.DataType = DbType.DateTime;
				tableColumn115.MaxLength = 0;
				tableColumn115.AutoIncrement = false;
				tableColumn115.IsNullable = true;
				tableColumn115.IsPrimaryKey = false;
				tableColumn115.IsForeignKey = false;
				tableColumn115.IsReadOnly = false;
				table.Columns.Add(tableColumn115);
				TableSchema.TableColumn tableColumn116 = new TableSchema.TableColumn(table);
				tableColumn116.ColumnName = "da_dung";
				tableColumn116.DataType = DbType.Byte;
				tableColumn116.MaxLength = 0;
				tableColumn116.AutoIncrement = false;
				tableColumn116.IsNullable = false;
				tableColumn116.IsPrimaryKey = false;
				tableColumn116.IsForeignKey = false;
				tableColumn116.IsReadOnly = false;
				table.Columns.Add(tableColumn116);
				TableSchema.TableColumn tableColumn117 = new TableSchema.TableColumn(table);
				tableColumn117.ColumnName = "ngay_sudung";
				tableColumn117.DataType = DbType.DateTime;
				tableColumn117.MaxLength = 0;
				tableColumn117.AutoIncrement = false;
				tableColumn117.IsNullable = true;
				tableColumn117.IsPrimaryKey = false;
				tableColumn117.IsForeignKey = false;
				tableColumn117.IsReadOnly = false;
				table.Columns.Add(tableColumn117);
				TableSchema.TableColumn tableColumn118 = new TableSchema.TableColumn(table);
				tableColumn118.ColumnName = "lydo_tiemchung";
				tableColumn118.DataType = DbType.String;
				tableColumn118.MaxLength = 20;
				tableColumn118.AutoIncrement = false;
				tableColumn118.IsNullable = true;
				tableColumn118.IsPrimaryKey = false;
				tableColumn118.IsForeignKey = false;
				tableColumn118.IsReadOnly = false;
				table.Columns.Add(tableColumn118);
				TableSchema.TableColumn tableColumn119 = new TableSchema.TableColumn(table);
				tableColumn119.ColumnName = "nguoi_tiem";
				tableColumn119.DataType = DbType.Int16;
				tableColumn119.MaxLength = 0;
				tableColumn119.AutoIncrement = false;
				tableColumn119.IsNullable = true;
				tableColumn119.IsPrimaryKey = false;
				tableColumn119.IsForeignKey = false;
				tableColumn119.IsReadOnly = false;
				table.Columns.Add(tableColumn119);
				TableSchema.TableColumn tableColumn120 = new TableSchema.TableColumn(table);
				tableColumn120.ColumnName = "vitri_tiem";
				tableColumn120.DataType = DbType.String;
				tableColumn120.MaxLength = 20;
				tableColumn120.AutoIncrement = false;
				tableColumn120.IsNullable = true;
				tableColumn120.IsPrimaryKey = false;
				tableColumn120.IsForeignKey = false;
				tableColumn120.IsReadOnly = false;
				table.Columns.Add(tableColumn120);
				TableSchema.TableColumn tableColumn121 = new TableSchema.TableColumn(table);
				tableColumn121.ColumnName = "phanung_sautiem";
				tableColumn121.DataType = DbType.String;
				tableColumn121.MaxLength = 20;
				tableColumn121.AutoIncrement = false;
				tableColumn121.IsNullable = true;
				tableColumn121.IsPrimaryKey = false;
				tableColumn121.IsForeignKey = false;
				tableColumn121.IsReadOnly = false;
				table.Columns.Add(tableColumn121);
				TableSchema.TableColumn tableColumn122 = new TableSchema.TableColumn(table);
				tableColumn122.ColumnName = "xutri";
				tableColumn122.DataType = DbType.String;
				tableColumn122.MaxLength = 20;
				tableColumn122.AutoIncrement = false;
				tableColumn122.IsNullable = true;
				tableColumn122.IsPrimaryKey = false;
				tableColumn122.IsForeignKey = false;
				tableColumn122.IsReadOnly = false;
				table.Columns.Add(tableColumn122);
				TableSchema.TableColumn tableColumn123 = new TableSchema.TableColumn(table);
				tableColumn123.ColumnName = "ketluan_nguyennhan";
				tableColumn123.DataType = DbType.String;
				tableColumn123.MaxLength = 20;
				tableColumn123.AutoIncrement = false;
				tableColumn123.IsNullable = true;
				tableColumn123.IsPrimaryKey = false;
				tableColumn123.IsForeignKey = false;
				tableColumn123.IsReadOnly = false;
				table.Columns.Add(tableColumn123);
				TableSchema.TableColumn tableColumn124 = new TableSchema.TableColumn(table);
				tableColumn124.ColumnName = "ket_qua";
				tableColumn124.DataType = DbType.String;
				tableColumn124.MaxLength = 20;
				tableColumn124.AutoIncrement = false;
				tableColumn124.IsNullable = true;
				tableColumn124.IsPrimaryKey = false;
				tableColumn124.IsForeignKey = false;
				tableColumn124.IsReadOnly = false;
				table.Columns.Add(tableColumn124);
				TableSchema.TableColumn tableColumn125 = new TableSchema.TableColumn(table);
				tableColumn125.ColumnName = "ten_vitri_tiem";
				tableColumn125.DataType = DbType.String;
				tableColumn125.MaxLength = 1000;
				tableColumn125.AutoIncrement = false;
				tableColumn125.IsNullable = false;
				tableColumn125.IsPrimaryKey = false;
				tableColumn125.IsForeignKey = false;
				tableColumn125.IsReadOnly = false;
				table.Columns.Add(tableColumn125);
				TableSchema.TableColumn tableColumn126 = new TableSchema.TableColumn(table);
				tableColumn126.ColumnName = "ten_xutri";
				tableColumn126.DataType = DbType.String;
				tableColumn126.MaxLength = 1000;
				tableColumn126.AutoIncrement = false;
				tableColumn126.IsNullable = false;
				tableColumn126.IsPrimaryKey = false;
				tableColumn126.IsForeignKey = false;
				tableColumn126.IsReadOnly = false;
				table.Columns.Add(tableColumn126);
				TableSchema.TableColumn tableColumn127 = new TableSchema.TableColumn(table);
				tableColumn127.ColumnName = "ten_phanung_sautiem";
				tableColumn127.DataType = DbType.String;
				tableColumn127.MaxLength = 1000;
				tableColumn127.AutoIncrement = false;
				tableColumn127.IsNullable = false;
				tableColumn127.IsPrimaryKey = false;
				tableColumn127.IsForeignKey = false;
				tableColumn127.IsReadOnly = false;
				table.Columns.Add(tableColumn127);
				TableSchema.TableColumn tableColumn128 = new TableSchema.TableColumn(table);
				tableColumn128.ColumnName = "ten_ket_qua";
				tableColumn128.DataType = DbType.String;
				tableColumn128.MaxLength = 1000;
				tableColumn128.AutoIncrement = false;
				tableColumn128.IsNullable = false;
				tableColumn128.IsPrimaryKey = false;
				tableColumn128.IsForeignKey = false;
				tableColumn128.IsReadOnly = false;
				table.Columns.Add(tableColumn128);
				TableSchema.TableColumn tableColumn129 = new TableSchema.TableColumn(table);
				tableColumn129.ColumnName = "ten_ketluan_nguyennhan";
				tableColumn129.DataType = DbType.String;
				tableColumn129.MaxLength = 1000;
				tableColumn129.AutoIncrement = false;
				tableColumn129.IsNullable = false;
				tableColumn129.IsPrimaryKey = false;
				tableColumn129.IsForeignKey = false;
				tableColumn129.IsReadOnly = false;
				table.Columns.Add(tableColumn129);
				TableSchema.TableColumn tableColumn130 = new TableSchema.TableColumn(table);
				tableColumn130.ColumnName = "hen_nhaclai";
				tableColumn130.DataType = DbType.String;
				tableColumn130.MaxLength = 10;
				tableColumn130.AutoIncrement = false;
				tableColumn130.IsNullable = true;
				tableColumn130.IsPrimaryKey = false;
				tableColumn130.IsForeignKey = false;
				tableColumn130.IsReadOnly = false;
				table.Columns.Add(tableColumn130);
				TableSchema.TableColumn tableColumn131 = new TableSchema.TableColumn(table);
				tableColumn131.ColumnName = "ten_thuoc";
				tableColumn131.DataType = DbType.String;
				tableColumn131.MaxLength = 200;
				tableColumn131.AutoIncrement = false;
				tableColumn131.IsNullable = false;
				tableColumn131.IsPrimaryKey = false;
				tableColumn131.IsForeignKey = false;
				tableColumn131.IsReadOnly = false;
				table.Columns.Add(tableColumn131);
				TableSchema.TableColumn tableColumn132 = new TableSchema.TableColumn(table);
				tableColumn132.ColumnName = "ten_bhyt";
				tableColumn132.DataType = DbType.String;
				tableColumn132.MaxLength = 200;
				tableColumn132.AutoIncrement = false;
				tableColumn132.IsNullable = true;
				tableColumn132.IsPrimaryKey = false;
				tableColumn132.IsForeignKey = false;
				tableColumn132.IsReadOnly = false;
				table.Columns.Add(tableColumn132);
				TableSchema.TableColumn tableColumn133 = new TableSchema.TableColumn(table);
				tableColumn133.ColumnName = "tinh_chat";
				tableColumn133.DataType = DbType.Byte;
				tableColumn133.MaxLength = 0;
				tableColumn133.AutoIncrement = false;
				tableColumn133.IsNullable = false;
				tableColumn133.IsPrimaryKey = false;
				tableColumn133.IsForeignKey = false;
				tableColumn133.IsReadOnly = false;
				table.Columns.Add(tableColumn133);
				TableSchema.TableColumn tableColumn134 = new TableSchema.TableColumn(table);
				tableColumn134.ColumnName = "hoat_chat";
				tableColumn134.DataType = DbType.String;
				tableColumn134.MaxLength = 255;
				tableColumn134.AutoIncrement = false;
				tableColumn134.IsNullable = true;
				tableColumn134.IsPrimaryKey = false;
				tableColumn134.IsForeignKey = false;
				tableColumn134.IsReadOnly = false;
				table.Columns.Add(tableColumn134);
				TableSchema.TableColumn tableColumn135 = new TableSchema.TableColumn(table);
				tableColumn135.ColumnName = "ham_luong";
				tableColumn135.DataType = DbType.String;
				tableColumn135.MaxLength = 255;
				tableColumn135.AutoIncrement = false;
				tableColumn135.IsNullable = true;
				tableColumn135.IsPrimaryKey = false;
				tableColumn135.IsForeignKey = false;
				tableColumn135.IsReadOnly = false;
				table.Columns.Add(tableColumn135);
				TableSchema.TableColumn tableColumn136 = new TableSchema.TableColumn(table);
				tableColumn136.ColumnName = "dang_baoche";
				tableColumn136.DataType = DbType.String;
				tableColumn136.MaxLength = 200;
				tableColumn136.AutoIncrement = false;
				tableColumn136.IsNullable = true;
				tableColumn136.IsPrimaryKey = false;
				tableColumn136.IsForeignKey = false;
				tableColumn136.IsReadOnly = false;
				table.Columns.Add(tableColumn136);
				TableSchema.TableColumn tableColumn137 = new TableSchema.TableColumn(table);
				tableColumn137.ColumnName = "ma_donvitinh";
				tableColumn137.DataType = DbType.String;
				tableColumn137.MaxLength = 20;
				tableColumn137.AutoIncrement = false;
				tableColumn137.IsNullable = false;
				tableColumn137.IsPrimaryKey = false;
				tableColumn137.IsForeignKey = false;
				tableColumn137.IsReadOnly = false;
				table.Columns.Add(tableColumn137);
				TableSchema.TableColumn tableColumn138 = new TableSchema.TableColumn(table);
				tableColumn138.ColumnName = "tenthuoc_bietduoc";
				tableColumn138.DataType = DbType.String;
				tableColumn138.MaxLength = 458;
				tableColumn138.AutoIncrement = false;
				tableColumn138.IsNullable = true;
				tableColumn138.IsPrimaryKey = false;
				tableColumn138.IsForeignKey = false;
				tableColumn138.IsReadOnly = false;
				table.Columns.Add(tableColumn138);
				TableSchema.TableColumn tableColumn139 = new TableSchema.TableColumn(table);
				tableColumn139.ColumnName = "ma_loaithuoc";
				tableColumn139.DataType = DbType.String;
				tableColumn139.MaxLength = 20;
				tableColumn139.AutoIncrement = false;
				tableColumn139.IsNullable = false;
				tableColumn139.IsPrimaryKey = false;
				tableColumn139.IsForeignKey = false;
				tableColumn139.IsReadOnly = false;
				table.Columns.Add(tableColumn139);
				RecordBase<VKcbDonthuoc>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("v_kcb_donthuoc", table);
			}
		}

		// Token: 0x060056B1 RID: 22193 RVA: 0x0015DBB4 File Offset: 0x0015BDB4
		public static Query CreateQuery()
		{
			return new Query(VKcbDonthuoc.Schema);
		}

		// Token: 0x060056B2 RID: 22194 RVA: 0x0015DBD0 File Offset: 0x0015BDD0
		public VKcbDonthuoc()
		{
			VKcbDonthuoc.SetSQLProps();
			this.SetDefaults();
			base.MarkNew();
		}

		// Token: 0x060056B3 RID: 22195 RVA: 0x0015DBF0 File Offset: 0x0015BDF0
		public VKcbDonthuoc(bool useDatabaseDefaults)
		{
			VKcbDonthuoc.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060056B4 RID: 22196 RVA: 0x0015DC24 File Offset: 0x0015BE24
		public VKcbDonthuoc(object keyID)
		{
			VKcbDonthuoc.SetSQLProps();
			base.LoadByKey(keyID);
		}

		// Token: 0x060056B5 RID: 22197 RVA: 0x0015DC3D File Offset: 0x0015BE3D
		public VKcbDonthuoc(string columnName, object columnValue)
		{
			VKcbDonthuoc.SetSQLProps();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x17001DCB RID: 7627
		// (get) Token: 0x060056B6 RID: 22198 RVA: 0x0015DC58 File Offset: 0x0015BE58
		// (set) Token: 0x060056B7 RID: 22199 RVA: 0x0015DC75 File Offset: 0x0015BE75
		[XmlAttribute("IdDonthuoc")]
		[Bindable(true)]
		public long IdDonthuoc
		{
			get
			{
				return this.GetColumnValue<long>("id_donthuoc");
			}
			set
			{
				base.SetColumnValue("id_donthuoc", value);
			}
		}

		// Token: 0x17001DCC RID: 7628
		// (get) Token: 0x060056B8 RID: 22200 RVA: 0x0015DC8C File Offset: 0x0015BE8C
		// (set) Token: 0x060056B9 RID: 22201 RVA: 0x0015DCA9 File Offset: 0x0015BEA9
		[XmlAttribute("IdPhieudieutri")]
		[Bindable(true)]
		public long? IdPhieudieutri
		{
			get
			{
				return this.GetColumnValue<long?>("id_phieudieutri");
			}
			set
			{
				base.SetColumnValue("id_phieudieutri", value);
			}
		}

		// Token: 0x17001DCD RID: 7629
		// (get) Token: 0x060056BA RID: 22202 RVA: 0x0015DCC0 File Offset: 0x0015BEC0
		// (set) Token: 0x060056BB RID: 22203 RVA: 0x0015DCDD File Offset: 0x0015BEDD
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

		// Token: 0x17001DCE RID: 7630
		// (get) Token: 0x060056BC RID: 22204 RVA: 0x0015DCF4 File Offset: 0x0015BEF4
		// (set) Token: 0x060056BD RID: 22205 RVA: 0x0015DD11 File Offset: 0x0015BF11
		[Bindable(true)]
		[XmlAttribute("IdDonthuocthaythe")]
		public long? IdDonthuocthaythe
		{
			get
			{
				return this.GetColumnValue<long?>("id_donthuocthaythe");
			}
			set
			{
				base.SetColumnValue("id_donthuocthaythe", value);
			}
		}

		// Token: 0x17001DCF RID: 7631
		// (get) Token: 0x060056BE RID: 22206 RVA: 0x0015DD28 File Offset: 0x0015BF28
		// (set) Token: 0x060056BF RID: 22207 RVA: 0x0015DD45 File Offset: 0x0015BF45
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

		// Token: 0x17001DD0 RID: 7632
		// (get) Token: 0x060056C0 RID: 22208 RVA: 0x0015DD5C File Offset: 0x0015BF5C
		// (set) Token: 0x060056C1 RID: 22209 RVA: 0x0015DD79 File Offset: 0x0015BF79
		[XmlAttribute("IdBenhnhan")]
		[Bindable(true)]
		public long? IdBenhnhan
		{
			get
			{
				return this.GetColumnValue<long?>("id_benhnhan");
			}
			set
			{
				base.SetColumnValue("id_benhnhan", value);
			}
		}

		// Token: 0x17001DD1 RID: 7633
		// (get) Token: 0x060056C2 RID: 22210 RVA: 0x0015DD90 File Offset: 0x0015BF90
		// (set) Token: 0x060056C3 RID: 22211 RVA: 0x0015DDAD File Offset: 0x0015BFAD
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

		// Token: 0x17001DD2 RID: 7634
		// (get) Token: 0x060056C4 RID: 22212 RVA: 0x0015DDC0 File Offset: 0x0015BFC0
		// (set) Token: 0x060056C5 RID: 22213 RVA: 0x0015DDDD File Offset: 0x0015BFDD
		[Bindable(true)]
		[XmlAttribute("NgayKedon")]
		public DateTime NgayKedon
		{
			get
			{
				return this.GetColumnValue<DateTime>("ngay_kedon");
			}
			set
			{
				base.SetColumnValue("ngay_kedon", value);
			}
		}

		// Token: 0x17001DD3 RID: 7635
		// (get) Token: 0x060056C6 RID: 22214 RVA: 0x0015DDF4 File Offset: 0x0015BFF4
		// (set) Token: 0x060056C7 RID: 22215 RVA: 0x0015DE11 File Offset: 0x0015C011
		[XmlAttribute("IdBacsiChidinh")]
		[Bindable(true)]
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

		// Token: 0x17001DD4 RID: 7636
		// (get) Token: 0x060056C8 RID: 22216 RVA: 0x0015DE28 File Offset: 0x0015C028
		// (set) Token: 0x060056C9 RID: 22217 RVA: 0x0015DE45 File Offset: 0x0015C045
		[XmlAttribute("TrangThai")]
		[Bindable(true)]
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

		// Token: 0x17001DD5 RID: 7637
		// (get) Token: 0x060056CA RID: 22218 RVA: 0x0015DE5C File Offset: 0x0015C05C
		// (set) Token: 0x060056CB RID: 22219 RVA: 0x0015DE79 File Offset: 0x0015C079
		[XmlAttribute("TthaiTonghop")]
		[Bindable(true)]
		public byte? TthaiTonghop
		{
			get
			{
				return this.GetColumnValue<byte?>("tthai_tonghop");
			}
			set
			{
				base.SetColumnValue("tthai_tonghop", value);
			}
		}

		// Token: 0x17001DD6 RID: 7638
		// (get) Token: 0x060056CC RID: 22220 RVA: 0x0015DE90 File Offset: 0x0015C090
		// (set) Token: 0x060056CD RID: 22221 RVA: 0x0015DEAD File Offset: 0x0015C0AD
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

		// Token: 0x17001DD7 RID: 7639
		// (get) Token: 0x060056CE RID: 22222 RVA: 0x0015DEC4 File Offset: 0x0015C0C4
		// (set) Token: 0x060056CF RID: 22223 RVA: 0x0015DEE1 File Offset: 0x0015C0E1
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

		// Token: 0x17001DD8 RID: 7640
		// (get) Token: 0x060056D0 RID: 22224 RVA: 0x0015DEF8 File Offset: 0x0015C0F8
		// (set) Token: 0x060056D1 RID: 22225 RVA: 0x0015DF15 File Offset: 0x0015C115
		[XmlAttribute("IdGoi")]
		[Bindable(true)]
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

		// Token: 0x17001DD9 RID: 7641
		// (get) Token: 0x060056D2 RID: 22226 RVA: 0x0015DF2C File Offset: 0x0015C12C
		// (set) Token: 0x060056D3 RID: 22227 RVA: 0x0015DF49 File Offset: 0x0015C149
		[XmlAttribute("TrongGoi")]
		[Bindable(true)]
		public byte? TrongGoi
		{
			get
			{
				return this.GetColumnValue<byte?>("trong_goi");
			}
			set
			{
				base.SetColumnValue("trong_goi", value);
			}
		}

		// Token: 0x17001DDA RID: 7642
		// (get) Token: 0x060056D4 RID: 22228 RVA: 0x0015DF60 File Offset: 0x0015C160
		// (set) Token: 0x060056D5 RID: 22229 RVA: 0x0015DF7D File Offset: 0x0015C17D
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

		// Token: 0x17001DDB RID: 7643
		// (get) Token: 0x060056D6 RID: 22230 RVA: 0x0015DF90 File Offset: 0x0015C190
		// (set) Token: 0x060056D7 RID: 22231 RVA: 0x0015DFAD File Offset: 0x0015C1AD
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
		public DateTime NgayTao
		{
			get
			{
				return this.GetColumnValue<DateTime>("ngay_tao");
			}
			set
			{
				base.SetColumnValue("ngay_tao", value);
			}
		}

		// Token: 0x17001DDC RID: 7644
		// (get) Token: 0x060056D8 RID: 22232 RVA: 0x0015DFC4 File Offset: 0x0015C1C4
		// (set) Token: 0x060056D9 RID: 22233 RVA: 0x0015DFE1 File Offset: 0x0015C1E1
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

		// Token: 0x17001DDD RID: 7645
		// (get) Token: 0x060056DA RID: 22234 RVA: 0x0015DFF4 File Offset: 0x0015C1F4
		// (set) Token: 0x060056DB RID: 22235 RVA: 0x0015E011 File Offset: 0x0015C211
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

		// Token: 0x17001DDE RID: 7646
		// (get) Token: 0x060056DC RID: 22236 RVA: 0x0015E028 File Offset: 0x0015C228
		// (set) Token: 0x060056DD RID: 22237 RVA: 0x0015E045 File Offset: 0x0015C245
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

		// Token: 0x17001DDF RID: 7647
		// (get) Token: 0x060056DE RID: 22238 RVA: 0x0015E058 File Offset: 0x0015C258
		// (set) Token: 0x060056DF RID: 22239 RVA: 0x0015E075 File Offset: 0x0015C275
		[XmlAttribute("TenDonthuoc")]
		[Bindable(true)]
		public string TenDonthuoc
		{
			get
			{
				return this.GetColumnValue<string>("ten_donthuoc");
			}
			set
			{
				base.SetColumnValue("ten_donthuoc", value);
			}
		}

		// Token: 0x17001DE0 RID: 7648
		// (get) Token: 0x060056E0 RID: 22240 RVA: 0x0015E088 File Offset: 0x0015C288
		// (set) Token: 0x060056E1 RID: 22241 RVA: 0x0015E0A5 File Offset: 0x0015C2A5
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

		// Token: 0x17001DE1 RID: 7649
		// (get) Token: 0x060056E2 RID: 22242 RVA: 0x0015E0B8 File Offset: 0x0015C2B8
		// (set) Token: 0x060056E3 RID: 22243 RVA: 0x0015E0D5 File Offset: 0x0015C2D5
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

		// Token: 0x17001DE2 RID: 7650
		// (get) Token: 0x060056E4 RID: 22244 RVA: 0x0015E0EC File Offset: 0x0015C2EC
		// (set) Token: 0x060056E5 RID: 22245 RVA: 0x0015E109 File Offset: 0x0015C309
		[XmlAttribute("KieuDonthuoc")]
		[Bindable(true)]
		public byte? KieuDonthuoc
		{
			get
			{
				return this.GetColumnValue<byte?>("kieu_donthuoc");
			}
			set
			{
				base.SetColumnValue("kieu_donthuoc", value);
			}
		}

		// Token: 0x17001DE3 RID: 7651
		// (get) Token: 0x060056E6 RID: 22246 RVA: 0x0015E120 File Offset: 0x0015C320
		// (set) Token: 0x060056E7 RID: 22247 RVA: 0x0015E13D File Offset: 0x0015C33D
		[XmlAttribute("IdPhongkham")]
		[Bindable(true)]
		public short? IdPhongkham
		{
			get
			{
				return this.GetColumnValue<short?>("id_phongkham");
			}
			set
			{
				base.SetColumnValue("id_phongkham", value);
			}
		}

		// Token: 0x17001DE4 RID: 7652
		// (get) Token: 0x060056E8 RID: 22248 RVA: 0x0015E154 File Offset: 0x0015C354
		// (set) Token: 0x060056E9 RID: 22249 RVA: 0x0015E171 File Offset: 0x0015C371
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

		// Token: 0x17001DE5 RID: 7653
		// (get) Token: 0x060056EA RID: 22250 RVA: 0x0015E188 File Offset: 0x0015C388
		// (set) Token: 0x060056EB RID: 22251 RVA: 0x0015E1A5 File Offset: 0x0015C3A5
		[XmlAttribute("IdBuongNoitru")]
		[Bindable(true)]
		public short? IdBuongNoitru
		{
			get
			{
				return this.GetColumnValue<short?>("id_buong_noitru");
			}
			set
			{
				base.SetColumnValue("id_buong_noitru", value);
			}
		}

		// Token: 0x17001DE6 RID: 7654
		// (get) Token: 0x060056EC RID: 22252 RVA: 0x0015E1BC File Offset: 0x0015C3BC
		// (set) Token: 0x060056ED RID: 22253 RVA: 0x0015E1D9 File Offset: 0x0015C3D9
		[XmlAttribute("IdGiuongNoitru")]
		[Bindable(true)]
		public short? IdGiuongNoitru
		{
			get
			{
				return this.GetColumnValue<short?>("id_giuong_noitru");
			}
			set
			{
				base.SetColumnValue("id_giuong_noitru", value);
			}
		}

		// Token: 0x17001DE7 RID: 7655
		// (get) Token: 0x060056EE RID: 22254 RVA: 0x0015E1F0 File Offset: 0x0015C3F0
		// (set) Token: 0x060056EF RID: 22255 RVA: 0x0015E20D File Offset: 0x0015C40D
		[XmlAttribute("LoidanBacsi")]
		[Bindable(true)]
		public string LoidanBacsi
		{
			get
			{
				return this.GetColumnValue<string>("loidan_bacsi");
			}
			set
			{
				base.SetColumnValue("loidan_bacsi", value);
			}
		}

		// Token: 0x17001DE8 RID: 7656
		// (get) Token: 0x060056F0 RID: 22256 RVA: 0x0015E220 File Offset: 0x0015C420
		// (set) Token: 0x060056F1 RID: 22257 RVA: 0x0015E23D File Offset: 0x0015C43D
		[Bindable(true)]
		[XmlAttribute("NgayTaikham")]
		public DateTime? NgayTaikham
		{
			get
			{
				return this.GetColumnValue<DateTime?>("ngay_taikham");
			}
			set
			{
				base.SetColumnValue("ngay_taikham", value);
			}
		}

		// Token: 0x17001DE9 RID: 7657
		// (get) Token: 0x060056F2 RID: 22258 RVA: 0x0015E254 File Offset: 0x0015C454
		// (set) Token: 0x060056F3 RID: 22259 RVA: 0x0015E271 File Offset: 0x0015C471
		[XmlAttribute("TaiKham")]
		[Bindable(true)]
		public string TaiKham
		{
			get
			{
				return this.GetColumnValue<string>("tai_kham");
			}
			set
			{
				base.SetColumnValue("tai_kham", value);
			}
		}

		// Token: 0x17001DEA RID: 7658
		// (get) Token: 0x060056F4 RID: 22260 RVA: 0x0015E284 File Offset: 0x0015C484
		// (set) Token: 0x060056F5 RID: 22261 RVA: 0x0015E2A1 File Offset: 0x0015C4A1
		[XmlAttribute("MaKhoaThuchien")]
		[Bindable(true)]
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

		// Token: 0x17001DEB RID: 7659
		// (get) Token: 0x060056F6 RID: 22262 RVA: 0x0015E2B4 File Offset: 0x0015C4B4
		// (set) Token: 0x060056F7 RID: 22263 RVA: 0x0015E2D1 File Offset: 0x0015C4D1
		[XmlAttribute("NgayCapphat")]
		[Bindable(true)]
		public DateTime? NgayCapphat
		{
			get
			{
				return this.GetColumnValue<DateTime?>("ngay_capphat");
			}
			set
			{
				base.SetColumnValue("ngay_capphat", value);
			}
		}

		// Token: 0x17001DEC RID: 7660
		// (get) Token: 0x060056F8 RID: 22264 RVA: 0x0015E2E8 File Offset: 0x0015C4E8
		// (set) Token: 0x060056F9 RID: 22265 RVA: 0x0015E305 File Offset: 0x0015C505
		[XmlAttribute("KieuThuocvattu")]
		[Bindable(true)]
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

		// Token: 0x17001DED RID: 7661
		// (get) Token: 0x060056FA RID: 22266 RVA: 0x0015E318 File Offset: 0x0015C518
		// (set) Token: 0x060056FB RID: 22267 RVA: 0x0015E335 File Offset: 0x0015C535
		[XmlAttribute("NgayChot")]
		[Bindable(true)]
		public DateTime? NgayChot
		{
			get
			{
				return this.GetColumnValue<DateTime?>("ngay_chot");
			}
			set
			{
				base.SetColumnValue("ngay_chot", value);
			}
		}

		// Token: 0x17001DEE RID: 7662
		// (get) Token: 0x060056FC RID: 22268 RVA: 0x0015E34C File Offset: 0x0015C54C
		// (set) Token: 0x060056FD RID: 22269 RVA: 0x0015E369 File Offset: 0x0015C569
		[XmlAttribute("IdChot")]
		[Bindable(true)]
		public int? IdChot
		{
			get
			{
				return this.GetColumnValue<int?>("id_chot");
			}
			set
			{
				base.SetColumnValue("id_chot", value);
			}
		}

		// Token: 0x17001DEF RID: 7663
		// (get) Token: 0x060056FE RID: 22270 RVA: 0x0015E380 File Offset: 0x0015C580
		// (set) Token: 0x060056FF RID: 22271 RVA: 0x0015E39D File Offset: 0x0015C59D
		[XmlAttribute("NgayHuychot")]
		[Bindable(true)]
		public DateTime? NgayHuychot
		{
			get
			{
				return this.GetColumnValue<DateTime?>("ngay_huychot");
			}
			set
			{
				base.SetColumnValue("ngay_huychot", value);
			}
		}

		// Token: 0x17001DF0 RID: 7664
		// (get) Token: 0x06005700 RID: 22272 RVA: 0x0015E3B4 File Offset: 0x0015C5B4
		// (set) Token: 0x06005701 RID: 22273 RVA: 0x0015E3D1 File Offset: 0x0015C5D1
		[XmlAttribute("NguoiHuychot")]
		[Bindable(true)]
		public string NguoiHuychot
		{
			get
			{
				return this.GetColumnValue<string>("nguoi_huychot");
			}
			set
			{
				base.SetColumnValue("nguoi_huychot", value);
			}
		}

		// Token: 0x17001DF1 RID: 7665
		// (get) Token: 0x06005702 RID: 22274 RVA: 0x0015E3E4 File Offset: 0x0015C5E4
		// (set) Token: 0x06005703 RID: 22275 RVA: 0x0015E401 File Offset: 0x0015C601
		[XmlAttribute("LydoHuychot")]
		[Bindable(true)]
		public string LydoHuychot
		{
			get
			{
				return this.GetColumnValue<string>("lydo_huychot");
			}
			set
			{
				base.SetColumnValue("lydo_huychot", value);
			}
		}

		// Token: 0x17001DF2 RID: 7666
		// (get) Token: 0x06005704 RID: 22276 RVA: 0x0015E414 File Offset: 0x0015C614
		// (set) Token: 0x06005705 RID: 22277 RVA: 0x0015E431 File Offset: 0x0015C631
		[XmlAttribute("NgayHuyxacnhan")]
		[Bindable(true)]
		public DateTime? NgayHuyxacnhan
		{
			get
			{
				return this.GetColumnValue<DateTime?>("ngay_huyxacnhan");
			}
			set
			{
				base.SetColumnValue("ngay_huyxacnhan", value);
			}
		}

		// Token: 0x17001DF3 RID: 7667
		// (get) Token: 0x06005706 RID: 22278 RVA: 0x0015E448 File Offset: 0x0015C648
		// (set) Token: 0x06005707 RID: 22279 RVA: 0x0015E465 File Offset: 0x0015C665
		[XmlAttribute("NguoiHuyxacnhan")]
		[Bindable(true)]
		public string NguoiHuyxacnhan
		{
			get
			{
				return this.GetColumnValue<string>("nguoi_huyxacnhan");
			}
			set
			{
				base.SetColumnValue("nguoi_huyxacnhan", value);
			}
		}

		// Token: 0x17001DF4 RID: 7668
		// (get) Token: 0x06005708 RID: 22280 RVA: 0x0015E478 File Offset: 0x0015C678
		// (set) Token: 0x06005709 RID: 22281 RVA: 0x0015E495 File Offset: 0x0015C695
		[XmlAttribute("LydoHuyxacnhan")]
		[Bindable(true)]
		public string LydoHuyxacnhan
		{
			get
			{
				return this.GetColumnValue<string>("lydo_huyxacnhan");
			}
			set
			{
				base.SetColumnValue("lydo_huyxacnhan", value);
			}
		}

		// Token: 0x17001DF5 RID: 7669
		// (get) Token: 0x0600570A RID: 22282 RVA: 0x0015E4A8 File Offset: 0x0015C6A8
		// (set) Token: 0x0600570B RID: 22283 RVA: 0x0015E4C5 File Offset: 0x0015C6C5
		[XmlAttribute("NgayXacnhan")]
		[Bindable(true)]
		public DateTime? NgayXacnhan
		{
			get
			{
				return this.GetColumnValue<DateTime?>("ngay_xacnhan");
			}
			set
			{
				base.SetColumnValue("ngay_xacnhan", value);
			}
		}

		// Token: 0x17001DF6 RID: 7670
		// (get) Token: 0x0600570C RID: 22284 RVA: 0x0015E4DC File Offset: 0x0015C6DC
		// (set) Token: 0x0600570D RID: 22285 RVA: 0x0015E4F9 File Offset: 0x0015C6F9
		[XmlAttribute("NguoiXacnhan")]
		[Bindable(true)]
		public string NguoiXacnhan
		{
			get
			{
				return this.GetColumnValue<string>("nguoi_xacnhan");
			}
			set
			{
				base.SetColumnValue("nguoi_xacnhan", value);
			}
		}

		// Token: 0x17001DF7 RID: 7671
		// (get) Token: 0x0600570E RID: 22286 RVA: 0x0015E50C File Offset: 0x0015C70C
		// (set) Token: 0x0600570F RID: 22287 RVA: 0x0015E529 File Offset: 0x0015C729
		[XmlAttribute("IdLichsuDoituongKcb")]
		[Bindable(true)]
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

		// Token: 0x17001DF8 RID: 7672
		// (get) Token: 0x06005710 RID: 22288 RVA: 0x0015E540 File Offset: 0x0015C740
		// (set) Token: 0x06005711 RID: 22289 RVA: 0x0015E55D File Offset: 0x0015C75D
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

		// Token: 0x17001DF9 RID: 7673
		// (get) Token: 0x06005712 RID: 22290 RVA: 0x0015E570 File Offset: 0x0015C770
		// (set) Token: 0x06005713 RID: 22291 RVA: 0x0015E58D File Offset: 0x0015C78D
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

		// Token: 0x17001DFA RID: 7674
		// (get) Token: 0x06005714 RID: 22292 RVA: 0x0015E5A0 File Offset: 0x0015C7A0
		// (set) Token: 0x06005715 RID: 22293 RVA: 0x0015E5BD File Offset: 0x0015C7BD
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

		// Token: 0x17001DFB RID: 7675
		// (get) Token: 0x06005716 RID: 22294 RVA: 0x0015E5D0 File Offset: 0x0015C7D0
		// (set) Token: 0x06005717 RID: 22295 RVA: 0x0015E5ED File Offset: 0x0015C7ED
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

		// Token: 0x17001DFC RID: 7676
		// (get) Token: 0x06005718 RID: 22296 RVA: 0x0015E600 File Offset: 0x0015C800
		// (set) Token: 0x06005719 RID: 22297 RVA: 0x0015E61D File Offset: 0x0015C81D
		[XmlAttribute("TenMaysua")]
		[Bindable(true)]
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

		// Token: 0x17001DFD RID: 7677
		// (get) Token: 0x0600571A RID: 22298 RVA: 0x0015E630 File Offset: 0x0015C830
		// (set) Token: 0x0600571B RID: 22299 RVA: 0x0015E64D File Offset: 0x0015C84D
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

		// Token: 0x17001DFE RID: 7678
		// (get) Token: 0x0600571C RID: 22300 RVA: 0x0015E660 File Offset: 0x0015C860
		// (set) Token: 0x0600571D RID: 22301 RVA: 0x0015E67D File Offset: 0x0015C87D
		[XmlAttribute("Chon")]
		[Bindable(true)]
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

		// Token: 0x17001DFF RID: 7679
		// (get) Token: 0x0600571E RID: 22302 RVA: 0x0015E694 File Offset: 0x0015C894
		// (set) Token: 0x0600571F RID: 22303 RVA: 0x0015E6B1 File Offset: 0x0015C8B1
		[Bindable(true)]
		[XmlAttribute("TenNhanvien")]
		public string TenNhanvien
		{
			get
			{
				return this.GetColumnValue<string>("ten_nhanvien");
			}
			set
			{
				base.SetColumnValue("ten_nhanvien", value);
			}
		}

		// Token: 0x17001E00 RID: 7680
		// (get) Token: 0x06005720 RID: 22304 RVA: 0x0015E6C4 File Offset: 0x0015C8C4
		// (set) Token: 0x06005721 RID: 22305 RVA: 0x0015E6E1 File Offset: 0x0015C8E1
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

		// Token: 0x17001E01 RID: 7681
		// (get) Token: 0x06005722 RID: 22306 RVA: 0x0015E6F8 File Offset: 0x0015C8F8
		// (set) Token: 0x06005723 RID: 22307 RVA: 0x0015E715 File Offset: 0x0015C915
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

		// Token: 0x17001E02 RID: 7682
		// (get) Token: 0x06005724 RID: 22308 RVA: 0x0015E72C File Offset: 0x0015C92C
		// (set) Token: 0x06005725 RID: 22309 RVA: 0x0015E749 File Offset: 0x0015C949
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

		// Token: 0x17001E03 RID: 7683
		// (get) Token: 0x06005726 RID: 22310 RVA: 0x0015E760 File Offset: 0x0015C960
		// (set) Token: 0x06005727 RID: 22311 RVA: 0x0015E77D File Offset: 0x0015C97D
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

		// Token: 0x17001E04 RID: 7684
		// (get) Token: 0x06005728 RID: 22312 RVA: 0x0015E794 File Offset: 0x0015C994
		// (set) Token: 0x06005729 RID: 22313 RVA: 0x0015E7B1 File Offset: 0x0015C9B1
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

		// Token: 0x17001E05 RID: 7685
		// (get) Token: 0x0600572A RID: 22314 RVA: 0x0015E7C8 File Offset: 0x0015C9C8
		// (set) Token: 0x0600572B RID: 22315 RVA: 0x0015E7E5 File Offset: 0x0015C9E5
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

		// Token: 0x17001E06 RID: 7686
		// (get) Token: 0x0600572C RID: 22316 RVA: 0x0015E7FC File Offset: 0x0015C9FC
		// (set) Token: 0x0600572D RID: 22317 RVA: 0x0015E819 File Offset: 0x0015CA19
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

		// Token: 0x17001E07 RID: 7687
		// (get) Token: 0x0600572E RID: 22318 RVA: 0x0015E830 File Offset: 0x0015CA30
		// (set) Token: 0x0600572F RID: 22319 RVA: 0x0015E84D File Offset: 0x0015CA4D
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

		// Token: 0x17001E08 RID: 7688
		// (get) Token: 0x06005730 RID: 22320 RVA: 0x0015E860 File Offset: 0x0015CA60
		// (set) Token: 0x06005731 RID: 22321 RVA: 0x0015E87D File Offset: 0x0015CA7D
		[XmlAttribute("TenKho")]
		[Bindable(true)]
		public string TenKho
		{
			get
			{
				return this.GetColumnValue<string>("ten_kho");
			}
			set
			{
				base.SetColumnValue("ten_kho", value);
			}
		}

		// Token: 0x17001E09 RID: 7689
		// (get) Token: 0x06005732 RID: 22322 RVA: 0x0015E890 File Offset: 0x0015CA90
		// (set) Token: 0x06005733 RID: 22323 RVA: 0x0015E8AD File Offset: 0x0015CAAD
		[XmlAttribute("IdLoaithuoc")]
		[Bindable(true)]
		public short? IdLoaithuoc
		{
			get
			{
				return this.GetColumnValue<short?>("id_loaithuoc");
			}
			set
			{
				base.SetColumnValue("id_loaithuoc", value);
			}
		}

		// Token: 0x17001E0A RID: 7690
		// (get) Token: 0x06005734 RID: 22324 RVA: 0x0015E8C4 File Offset: 0x0015CAC4
		// (set) Token: 0x06005735 RID: 22325 RVA: 0x0015E8E1 File Offset: 0x0015CAE1
		[XmlAttribute("TenPhongchidinh")]
		[Bindable(true)]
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

		// Token: 0x17001E0B RID: 7691
		// (get) Token: 0x06005736 RID: 22326 RVA: 0x0015E8F4 File Offset: 0x0015CAF4
		// (set) Token: 0x06005737 RID: 22327 RVA: 0x0015E911 File Offset: 0x0015CB11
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

		// Token: 0x17001E0C RID: 7692
		// (get) Token: 0x06005738 RID: 22328 RVA: 0x0015E924 File Offset: 0x0015CB24
		// (set) Token: 0x06005739 RID: 22329 RVA: 0x0015E941 File Offset: 0x0015CB41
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

		// Token: 0x17001E0D RID: 7693
		// (get) Token: 0x0600573A RID: 22330 RVA: 0x0015E954 File Offset: 0x0015CB54
		// (set) Token: 0x0600573B RID: 22331 RVA: 0x0015E971 File Offset: 0x0015CB71
		[XmlAttribute("TenNguoitiem")]
		[Bindable(true)]
		public string TenNguoitiem
		{
			get
			{
				return this.GetColumnValue<string>("ten_nguoitiem");
			}
			set
			{
				base.SetColumnValue("ten_nguoitiem", value);
			}
		}

		// Token: 0x17001E0E RID: 7694
		// (get) Token: 0x0600573C RID: 22332 RVA: 0x0015E984 File Offset: 0x0015CB84
		// (set) Token: 0x0600573D RID: 22333 RVA: 0x0015E9A1 File Offset: 0x0015CBA1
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

		// Token: 0x17001E0F RID: 7695
		// (get) Token: 0x0600573E RID: 22334 RVA: 0x0015E9B4 File Offset: 0x0015CBB4
		// (set) Token: 0x0600573F RID: 22335 RVA: 0x0015E9D1 File Offset: 0x0015CBD1
		[XmlAttribute("IdChitietdonthuoc")]
		[Bindable(true)]
		public long IdChitietdonthuoc
		{
			get
			{
				return this.GetColumnValue<long>("id_chitietdonthuoc");
			}
			set
			{
				base.SetColumnValue("id_chitietdonthuoc", value);
			}
		}

		// Token: 0x17001E10 RID: 7696
		// (get) Token: 0x06005740 RID: 22336 RVA: 0x0015E9E8 File Offset: 0x0015CBE8
		// (set) Token: 0x06005741 RID: 22337 RVA: 0x0015EA05 File Offset: 0x0015CC05
		[XmlAttribute("IdKho")]
		[Bindable(true)]
		public int? IdKho
		{
			get
			{
				return this.GetColumnValue<int?>("id_kho");
			}
			set
			{
				base.SetColumnValue("id_kho", value);
			}
		}

		// Token: 0x17001E11 RID: 7697
		// (get) Token: 0x06005742 RID: 22338 RVA: 0x0015EA1C File Offset: 0x0015CC1C
		// (set) Token: 0x06005743 RID: 22339 RVA: 0x0015EA39 File Offset: 0x0015CC39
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

		// Token: 0x17001E12 RID: 7698
		// (get) Token: 0x06005744 RID: 22340 RVA: 0x0015EA50 File Offset: 0x0015CC50
		// (set) Token: 0x06005745 RID: 22341 RVA: 0x0015EA6D File Offset: 0x0015CC6D
		[XmlAttribute("NgayHethan")]
		[Bindable(true)]
		public DateTime NgayHethan
		{
			get
			{
				return this.GetColumnValue<DateTime>("ngay_hethan");
			}
			set
			{
				base.SetColumnValue("ngay_hethan", value);
			}
		}

		// Token: 0x17001E13 RID: 7699
		// (get) Token: 0x06005746 RID: 22342 RVA: 0x0015EA84 File Offset: 0x0015CC84
		// (set) Token: 0x06005747 RID: 22343 RVA: 0x0015EAA1 File Offset: 0x0015CCA1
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

		// Token: 0x17001E14 RID: 7700
		// (get) Token: 0x06005748 RID: 22344 RVA: 0x0015EAB8 File Offset: 0x0015CCB8
		// (set) Token: 0x06005749 RID: 22345 RVA: 0x0015EAD5 File Offset: 0x0015CCD5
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

		// Token: 0x17001E15 RID: 7701
		// (get) Token: 0x0600574A RID: 22346 RVA: 0x0015EAEC File Offset: 0x0015CCEC
		// (set) Token: 0x0600574B RID: 22347 RVA: 0x0015EB09 File Offset: 0x0015CD09
		[XmlAttribute("GiaBan")]
		[Bindable(true)]
		public decimal? GiaBan
		{
			get
			{
				return this.GetColumnValue<decimal?>("gia_ban");
			}
			set
			{
				base.SetColumnValue("gia_ban", value);
			}
		}

		// Token: 0x17001E16 RID: 7702
		// (get) Token: 0x0600574C RID: 22348 RVA: 0x0015EB20 File Offset: 0x0015CD20
		// (set) Token: 0x0600574D RID: 22349 RVA: 0x0015EB3D File Offset: 0x0015CD3D
		[XmlAttribute("GiaNhap")]
		[Bindable(true)]
		public decimal? GiaNhap
		{
			get
			{
				return this.GetColumnValue<decimal?>("gia_nhap");
			}
			set
			{
				base.SetColumnValue("gia_nhap", value);
			}
		}

		// Token: 0x17001E17 RID: 7703
		// (get) Token: 0x0600574E RID: 22350 RVA: 0x0015EB54 File Offset: 0x0015CD54
		// (set) Token: 0x0600574F RID: 22351 RVA: 0x0015EB71 File Offset: 0x0015CD71
		[Bindable(true)]
		[XmlAttribute("DonGia")]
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

		// Token: 0x17001E18 RID: 7704
		// (get) Token: 0x06005750 RID: 22352 RVA: 0x0015EB88 File Offset: 0x0015CD88
		// (set) Token: 0x06005751 RID: 22353 RVA: 0x0015EBA5 File Offset: 0x0015CDA5
		[XmlAttribute("TyleTt")]
		[Bindable(true)]
		public int TyleTt
		{
			get
			{
				return this.GetColumnValue<int>("tyle_tt");
			}
			set
			{
				base.SetColumnValue("tyle_tt", value);
			}
		}

		// Token: 0x17001E19 RID: 7705
		// (get) Token: 0x06005752 RID: 22354 RVA: 0x0015EBBC File Offset: 0x0015CDBC
		// (set) Token: 0x06005753 RID: 22355 RVA: 0x0015EBD9 File Offset: 0x0015CDD9
		[XmlAttribute("GiaBhyt")]
		[Bindable(true)]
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

		// Token: 0x17001E1A RID: 7706
		// (get) Token: 0x06005754 RID: 22356 RVA: 0x0015EBF0 File Offset: 0x0015CDF0
		// (set) Token: 0x06005755 RID: 22357 RVA: 0x0015EC0D File Offset: 0x0015CE0D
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

		// Token: 0x17001E1B RID: 7707
		// (get) Token: 0x06005756 RID: 22358 RVA: 0x0015EC24 File Offset: 0x0015CE24
		// (set) Token: 0x06005757 RID: 22359 RVA: 0x0015EC41 File Offset: 0x0015CE41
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

		// Token: 0x17001E1C RID: 7708
		// (get) Token: 0x06005758 RID: 22360 RVA: 0x0015EC58 File Offset: 0x0015CE58
		// (set) Token: 0x06005759 RID: 22361 RVA: 0x0015EC75 File Offset: 0x0015CE75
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

		// Token: 0x17001E1D RID: 7709
		// (get) Token: 0x0600575A RID: 22362 RVA: 0x0015EC8C File Offset: 0x0015CE8C
		// (set) Token: 0x0600575B RID: 22363 RVA: 0x0015ECA9 File Offset: 0x0015CEA9
		[XmlAttribute("SoLuong")]
		[Bindable(true)]
		public decimal SoLuong
		{
			get
			{
				return this.GetColumnValue<decimal>("so_luong");
			}
			set
			{
				base.SetColumnValue("so_luong", value);
			}
		}

		// Token: 0x17001E1E RID: 7710
		// (get) Token: 0x0600575C RID: 22364 RVA: 0x0015ECC0 File Offset: 0x0015CEC0
		// (set) Token: 0x0600575D RID: 22365 RVA: 0x0015ECDD File Offset: 0x0015CEDD
		[XmlAttribute("IdThuockho")]
		[Bindable(true)]
		public long? IdThuockho
		{
			get
			{
				return this.GetColumnValue<long?>("id_thuockho");
			}
			set
			{
				base.SetColumnValue("id_thuockho", value);
			}
		}

		// Token: 0x17001E1F RID: 7711
		// (get) Token: 0x0600575E RID: 22366 RVA: 0x0015ECF4 File Offset: 0x0015CEF4
		// (set) Token: 0x0600575F RID: 22367 RVA: 0x0015ED11 File Offset: 0x0015CF11
		[XmlAttribute("SoLo")]
		[Bindable(true)]
		public string SoLo
		{
			get
			{
				return this.GetColumnValue<string>("so_lo");
			}
			set
			{
				base.SetColumnValue("so_lo", value);
			}
		}

		// Token: 0x17001E20 RID: 7712
		// (get) Token: 0x06005760 RID: 22368 RVA: 0x0015ED24 File Offset: 0x0015CF24
		// (set) Token: 0x06005761 RID: 22369 RVA: 0x0015ED41 File Offset: 0x0015CF41
		[XmlAttribute("SoDky")]
		[Bindable(true)]
		public string SoDky
		{
			get
			{
				return this.GetColumnValue<string>("so_dky");
			}
			set
			{
				base.SetColumnValue("so_dky", value);
			}
		}

		// Token: 0x17001E21 RID: 7713
		// (get) Token: 0x06005762 RID: 22370 RVA: 0x0015ED54 File Offset: 0x0015CF54
		// (set) Token: 0x06005763 RID: 22371 RVA: 0x0015ED71 File Offset: 0x0015CF71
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

		// Token: 0x17001E22 RID: 7714
		// (get) Token: 0x06005764 RID: 22372 RVA: 0x0015ED88 File Offset: 0x0015CF88
		// (set) Token: 0x06005765 RID: 22373 RVA: 0x0015EDA5 File Offset: 0x0015CFA5
		[XmlAttribute("Vat")]
		[Bindable(true)]
		public decimal? Vat
		{
			get
			{
				return this.GetColumnValue<decimal?>("vat");
			}
			set
			{
				base.SetColumnValue("vat", value);
			}
		}

		// Token: 0x17001E23 RID: 7715
		// (get) Token: 0x06005766 RID: 22374 RVA: 0x0015EDBC File Offset: 0x0015CFBC
		// (set) Token: 0x06005767 RID: 22375 RVA: 0x0015EDD9 File Offset: 0x0015CFD9
		[XmlAttribute("MaNhacungcap")]
		[Bindable(true)]
		public string MaNhacungcap
		{
			get
			{
				return this.GetColumnValue<string>("ma_nhacungcap");
			}
			set
			{
				base.SetColumnValue("ma_nhacungcap", value);
			}
		}

		// Token: 0x17001E24 RID: 7716
		// (get) Token: 0x06005768 RID: 22376 RVA: 0x0015EDEC File Offset: 0x0015CFEC
		// (set) Token: 0x06005769 RID: 22377 RVA: 0x0015EE09 File Offset: 0x0015D009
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

		// Token: 0x17001E25 RID: 7717
		// (get) Token: 0x0600576A RID: 22378 RVA: 0x0015EE20 File Offset: 0x0015D020
		// (set) Token: 0x0600576B RID: 22379 RVA: 0x0015EE3D File Offset: 0x0015D03D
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

		// Token: 0x17001E26 RID: 7718
		// (get) Token: 0x0600576C RID: 22380 RVA: 0x0015EE54 File Offset: 0x0015D054
		// (set) Token: 0x0600576D RID: 22381 RVA: 0x0015EE71 File Offset: 0x0015D071
		[XmlAttribute("IdThanhtoan")]
		[Bindable(true)]
		public int? IdThanhtoan
		{
			get
			{
				return this.GetColumnValue<int?>("id_thanhtoan");
			}
			set
			{
				base.SetColumnValue("id_thanhtoan", value);
			}
		}

		// Token: 0x17001E27 RID: 7719
		// (get) Token: 0x0600576E RID: 22382 RVA: 0x0015EE88 File Offset: 0x0015D088
		// (set) Token: 0x0600576F RID: 22383 RVA: 0x0015EEA5 File Offset: 0x0015D0A5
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

		// Token: 0x17001E28 RID: 7720
		// (get) Token: 0x06005770 RID: 22384 RVA: 0x0015EEBC File Offset: 0x0015D0BC
		// (set) Token: 0x06005771 RID: 22385 RVA: 0x0015EED9 File Offset: 0x0015D0D9
		[XmlAttribute("SttIn")]
		[Bindable(true)]
		public short? SttIn
		{
			get
			{
				return this.GetColumnValue<short?>("stt_in");
			}
			set
			{
				base.SetColumnValue("stt_in", value);
			}
		}

		// Token: 0x17001E29 RID: 7721
		// (get) Token: 0x06005772 RID: 22386 RVA: 0x0015EEF0 File Offset: 0x0015D0F0
		// (set) Token: 0x06005773 RID: 22387 RVA: 0x0015EF0D File Offset: 0x0015D10D
		[Bindable(true)]
		[XmlAttribute("TrangthaiThanhtoanChitiet")]
		public byte? TrangthaiThanhtoanChitiet
		{
			get
			{
				return this.GetColumnValue<byte?>("trangthai_thanhtoan_chitiet");
			}
			set
			{
				base.SetColumnValue("trangthai_thanhtoan_chitiet", value);
			}
		}

		// Token: 0x17001E2A RID: 7722
		// (get) Token: 0x06005774 RID: 22388 RVA: 0x0015EF24 File Offset: 0x0015D124
		// (set) Token: 0x06005775 RID: 22389 RVA: 0x0015EF41 File Offset: 0x0015D141
		[Bindable(true)]
		[XmlAttribute("CachDung")]
		public string CachDung
		{
			get
			{
				return this.GetColumnValue<string>("cach_dung");
			}
			set
			{
				base.SetColumnValue("cach_dung", value);
			}
		}

		// Token: 0x17001E2B RID: 7723
		// (get) Token: 0x06005776 RID: 22390 RVA: 0x0015EF54 File Offset: 0x0015D154
		// (set) Token: 0x06005777 RID: 22391 RVA: 0x0015EF71 File Offset: 0x0015D171
		[XmlAttribute("ChidanThem")]
		[Bindable(true)]
		public string ChidanThem
		{
			get
			{
				return this.GetColumnValue<string>("chidan_them");
			}
			set
			{
				base.SetColumnValue("chidan_them", value);
			}
		}

		// Token: 0x17001E2C RID: 7724
		// (get) Token: 0x06005778 RID: 22392 RVA: 0x0015EF84 File Offset: 0x0015D184
		// (set) Token: 0x06005779 RID: 22393 RVA: 0x0015EFA1 File Offset: 0x0015D1A1
		[XmlAttribute("SoQdinhthau")]
		[Bindable(true)]
		public string SoQdinhthau
		{
			get
			{
				return this.GetColumnValue<string>("so_qdinhthau");
			}
			set
			{
				base.SetColumnValue("so_qdinhthau", value);
			}
		}

		// Token: 0x17001E2D RID: 7725
		// (get) Token: 0x0600577A RID: 22394 RVA: 0x0015EFB4 File Offset: 0x0015D1B4
		// (set) Token: 0x0600577B RID: 22395 RVA: 0x0015EFD1 File Offset: 0x0015D1D1
		[XmlAttribute("DonviTinh")]
		[Bindable(true)]
		public string DonviTinh
		{
			get
			{
				return this.GetColumnValue<string>("donvi_tinh");
			}
			set
			{
				base.SetColumnValue("donvi_tinh", value);
			}
		}

		// Token: 0x17001E2E RID: 7726
		// (get) Token: 0x0600577C RID: 22396 RVA: 0x0015EFE4 File Offset: 0x0015D1E4
		// (set) Token: 0x0600577D RID: 22397 RVA: 0x0015F001 File Offset: 0x0015D201
		[Bindable(true)]
		[XmlAttribute("SolanDung")]
		public string SolanDung
		{
			get
			{
				return this.GetColumnValue<string>("solan_dung");
			}
			set
			{
				base.SetColumnValue("solan_dung", value);
			}
		}

		// Token: 0x17001E2F RID: 7727
		// (get) Token: 0x0600577E RID: 22398 RVA: 0x0015F014 File Offset: 0x0015D214
		// (set) Token: 0x0600577F RID: 22399 RVA: 0x0015F031 File Offset: 0x0015D231
		[XmlAttribute("SoluongDung")]
		[Bindable(true)]
		public string SoluongDung
		{
			get
			{
				return this.GetColumnValue<string>("soluong_dung");
			}
			set
			{
				base.SetColumnValue("soluong_dung", value);
			}
		}

		// Token: 0x17001E30 RID: 7728
		// (get) Token: 0x06005780 RID: 22400 RVA: 0x0015F044 File Offset: 0x0015D244
		// (set) Token: 0x06005781 RID: 22401 RVA: 0x0015F061 File Offset: 0x0015D261
		[Bindable(true)]
		[XmlAttribute("SluongMua")]
		public decimal? SluongMua
		{
			get
			{
				return this.GetColumnValue<decimal?>("sluong_mua");
			}
			set
			{
				base.SetColumnValue("sluong_mua", value);
			}
		}

		// Token: 0x17001E31 RID: 7729
		// (get) Token: 0x06005782 RID: 22402 RVA: 0x0015F078 File Offset: 0x0015D278
		// (set) Token: 0x06005783 RID: 22403 RVA: 0x0015F095 File Offset: 0x0015D295
		[XmlAttribute("SluongLinh")]
		[Bindable(true)]
		public decimal? SluongLinh
		{
			get
			{
				return this.GetColumnValue<decimal?>("sluong_linh");
			}
			set
			{
				base.SetColumnValue("sluong_linh", value);
			}
		}

		// Token: 0x17001E32 RID: 7730
		// (get) Token: 0x06005784 RID: 22404 RVA: 0x0015F0AC File Offset: 0x0015D2AC
		// (set) Token: 0x06005785 RID: 22405 RVA: 0x0015F0C9 File Offset: 0x0015D2C9
		[Bindable(true)]
		[XmlAttribute("SoluongHuy")]
		public int? SoluongHuy
		{
			get
			{
				return this.GetColumnValue<int?>("soluong_huy");
			}
			set
			{
				base.SetColumnValue("soluong_huy", value);
			}
		}

		// Token: 0x17001E33 RID: 7731
		// (get) Token: 0x06005786 RID: 22406 RVA: 0x0015F0E0 File Offset: 0x0015D2E0
		// (set) Token: 0x06005787 RID: 22407 RVA: 0x0015F0FD File Offset: 0x0015D2FD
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

		// Token: 0x17001E34 RID: 7732
		// (get) Token: 0x06005788 RID: 22408 RVA: 0x0015F114 File Offset: 0x0015D314
		// (set) Token: 0x06005789 RID: 22409 RVA: 0x0015F131 File Offset: 0x0015D331
		[Bindable(true)]
		[XmlAttribute("PhuthuTraituyen")]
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

		// Token: 0x17001E35 RID: 7733
		// (get) Token: 0x0600578A RID: 22410 RVA: 0x0015F148 File Offset: 0x0015D348
		// (set) Token: 0x0600578B RID: 22411 RVA: 0x0015F165 File Offset: 0x0015D365
		[XmlAttribute("NgayNhap")]
		[Bindable(true)]
		public DateTime? NgayNhap
		{
			get
			{
				return this.GetColumnValue<DateTime?>("ngay_nhap");
			}
			set
			{
				base.SetColumnValue("ngay_nhap", value);
			}
		}

		// Token: 0x17001E36 RID: 7734
		// (get) Token: 0x0600578C RID: 22412 RVA: 0x0015F17C File Offset: 0x0015D37C
		// (set) Token: 0x0600578D RID: 22413 RVA: 0x0015F199 File Offset: 0x0015D399
		[XmlAttribute("TrangthaiHuy")]
		[Bindable(true)]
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

		// Token: 0x17001E37 RID: 7735
		// (get) Token: 0x0600578E RID: 22414 RVA: 0x0015F1B0 File Offset: 0x0015D3B0
		// (set) Token: 0x0600578F RID: 22415 RVA: 0x0015F1CD File Offset: 0x0015D3CD
		[Bindable(true)]
		[XmlAttribute("MotaThemChitiet")]
		public string MotaThemChitiet
		{
			get
			{
				return this.GetColumnValue<string>("mota_them_chitiet");
			}
			set
			{
				base.SetColumnValue("mota_them_chitiet", value);
			}
		}

		// Token: 0x17001E38 RID: 7736
		// (get) Token: 0x06005790 RID: 22416 RVA: 0x0015F1E0 File Offset: 0x0015D3E0
		// (set) Token: 0x06005791 RID: 22417 RVA: 0x0015F1FD File Offset: 0x0015D3FD
		[Bindable(true)]
		[XmlAttribute("SngayHethan")]
		public string SngayHethan
		{
			get
			{
				return this.GetColumnValue<string>("sngay_hethan");
			}
			set
			{
				base.SetColumnValue("sngay_hethan", value);
			}
		}

		// Token: 0x17001E39 RID: 7737
		// (get) Token: 0x06005792 RID: 22418 RVA: 0x0015F210 File Offset: 0x0015D410
		// (set) Token: 0x06005793 RID: 22419 RVA: 0x0015F22D File Offset: 0x0015D42D
		[Bindable(true)]
		[XmlAttribute("SngayNhap")]
		public string SngayNhap
		{
			get
			{
				return this.GetColumnValue<string>("sngay_nhap");
			}
			set
			{
				base.SetColumnValue("sngay_nhap", value);
			}
		}

		// Token: 0x17001E3A RID: 7738
		// (get) Token: 0x06005794 RID: 22420 RVA: 0x0015F240 File Offset: 0x0015D440
		// (set) Token: 0x06005795 RID: 22421 RVA: 0x0015F25D File Offset: 0x0015D45D
		[XmlAttribute("MadoituongGia")]
		[Bindable(true)]
		public string MadoituongGia
		{
			get
			{
				return this.GetColumnValue<string>("madoituong_gia");
			}
			set
			{
				base.SetColumnValue("madoituong_gia", value);
			}
		}

		// Token: 0x17001E3B RID: 7739
		// (get) Token: 0x06005796 RID: 22422 RVA: 0x0015F270 File Offset: 0x0015D470
		// (set) Token: 0x06005797 RID: 22423 RVA: 0x0015F28D File Offset: 0x0015D48D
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

		// Token: 0x17001E3C RID: 7740
		// (get) Token: 0x06005798 RID: 22424 RVA: 0x0015F2A0 File Offset: 0x0015D4A0
		// (set) Token: 0x06005799 RID: 22425 RVA: 0x0015F2BD File Offset: 0x0015D4BD
		[Bindable(true)]
		[XmlAttribute("MuiThu")]
		public byte? MuiThu
		{
			get
			{
				return this.GetColumnValue<byte?>("mui_thu");
			}
			set
			{
				base.SetColumnValue("mui_thu", value);
			}
		}

		// Token: 0x17001E3D RID: 7741
		// (get) Token: 0x0600579A RID: 22426 RVA: 0x0015F2D4 File Offset: 0x0015D4D4
		// (set) Token: 0x0600579B RID: 22427 RVA: 0x0015F2F1 File Offset: 0x0015D4F1
		[Bindable(true)]
		[XmlAttribute("NgayhenMuiketiep")]
		public DateTime? NgayhenMuiketiep
		{
			get
			{
				return this.GetColumnValue<DateTime?>("ngayhen_muiketiep");
			}
			set
			{
				base.SetColumnValue("ngayhen_muiketiep", value);
			}
		}

		// Token: 0x17001E3E RID: 7742
		// (get) Token: 0x0600579C RID: 22428 RVA: 0x0015F308 File Offset: 0x0015D508
		// (set) Token: 0x0600579D RID: 22429 RVA: 0x0015F325 File Offset: 0x0015D525
		[Bindable(true)]
		[XmlAttribute("DaDung")]
		public byte DaDung
		{
			get
			{
				return this.GetColumnValue<byte>("da_dung");
			}
			set
			{
				base.SetColumnValue("da_dung", value);
			}
		}

		// Token: 0x17001E3F RID: 7743
		// (get) Token: 0x0600579E RID: 22430 RVA: 0x0015F33C File Offset: 0x0015D53C
		// (set) Token: 0x0600579F RID: 22431 RVA: 0x0015F359 File Offset: 0x0015D559
		[XmlAttribute("NgaySudung")]
		[Bindable(true)]
		public DateTime? NgaySudung
		{
			get
			{
				return this.GetColumnValue<DateTime?>("ngay_sudung");
			}
			set
			{
				base.SetColumnValue("ngay_sudung", value);
			}
		}

		// Token: 0x17001E40 RID: 7744
		// (get) Token: 0x060057A0 RID: 22432 RVA: 0x0015F370 File Offset: 0x0015D570
		// (set) Token: 0x060057A1 RID: 22433 RVA: 0x0015F38D File Offset: 0x0015D58D
		[XmlAttribute("LydoTiemchung")]
		[Bindable(true)]
		public string LydoTiemchung
		{
			get
			{
				return this.GetColumnValue<string>("lydo_tiemchung");
			}
			set
			{
				base.SetColumnValue("lydo_tiemchung", value);
			}
		}

		// Token: 0x17001E41 RID: 7745
		// (get) Token: 0x060057A2 RID: 22434 RVA: 0x0015F3A0 File Offset: 0x0015D5A0
		// (set) Token: 0x060057A3 RID: 22435 RVA: 0x0015F3BD File Offset: 0x0015D5BD
		[Bindable(true)]
		[XmlAttribute("NguoiTiem")]
		public short? NguoiTiem
		{
			get
			{
				return this.GetColumnValue<short?>("nguoi_tiem");
			}
			set
			{
				base.SetColumnValue("nguoi_tiem", value);
			}
		}

		// Token: 0x17001E42 RID: 7746
		// (get) Token: 0x060057A4 RID: 22436 RVA: 0x0015F3D4 File Offset: 0x0015D5D4
		// (set) Token: 0x060057A5 RID: 22437 RVA: 0x0015F3F1 File Offset: 0x0015D5F1
		[XmlAttribute("VitriTiem")]
		[Bindable(true)]
		public string VitriTiem
		{
			get
			{
				return this.GetColumnValue<string>("vitri_tiem");
			}
			set
			{
				base.SetColumnValue("vitri_tiem", value);
			}
		}

		// Token: 0x17001E43 RID: 7747
		// (get) Token: 0x060057A6 RID: 22438 RVA: 0x0015F404 File Offset: 0x0015D604
		// (set) Token: 0x060057A7 RID: 22439 RVA: 0x0015F421 File Offset: 0x0015D621
		[Bindable(true)]
		[XmlAttribute("PhanungSautiem")]
		public string PhanungSautiem
		{
			get
			{
				return this.GetColumnValue<string>("phanung_sautiem");
			}
			set
			{
				base.SetColumnValue("phanung_sautiem", value);
			}
		}

		// Token: 0x17001E44 RID: 7748
		// (get) Token: 0x060057A8 RID: 22440 RVA: 0x0015F434 File Offset: 0x0015D634
		// (set) Token: 0x060057A9 RID: 22441 RVA: 0x0015F451 File Offset: 0x0015D651
		[Bindable(true)]
		[XmlAttribute("Xutri")]
		public string Xutri
		{
			get
			{
				return this.GetColumnValue<string>("xutri");
			}
			set
			{
				base.SetColumnValue("xutri", value);
			}
		}

		// Token: 0x17001E45 RID: 7749
		// (get) Token: 0x060057AA RID: 22442 RVA: 0x0015F464 File Offset: 0x0015D664
		// (set) Token: 0x060057AB RID: 22443 RVA: 0x0015F481 File Offset: 0x0015D681
		[Bindable(true)]
		[XmlAttribute("KetluanNguyennhan")]
		public string KetluanNguyennhan
		{
			get
			{
				return this.GetColumnValue<string>("ketluan_nguyennhan");
			}
			set
			{
				base.SetColumnValue("ketluan_nguyennhan", value);
			}
		}

		// Token: 0x17001E46 RID: 7750
		// (get) Token: 0x060057AC RID: 22444 RVA: 0x0015F494 File Offset: 0x0015D694
		// (set) Token: 0x060057AD RID: 22445 RVA: 0x0015F4B1 File Offset: 0x0015D6B1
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

		// Token: 0x17001E47 RID: 7751
		// (get) Token: 0x060057AE RID: 22446 RVA: 0x0015F4C4 File Offset: 0x0015D6C4
		// (set) Token: 0x060057AF RID: 22447 RVA: 0x0015F4E1 File Offset: 0x0015D6E1
		[XmlAttribute("TenVitriTiem")]
		[Bindable(true)]
		public string TenVitriTiem
		{
			get
			{
				return this.GetColumnValue<string>("ten_vitri_tiem");
			}
			set
			{
				base.SetColumnValue("ten_vitri_tiem", value);
			}
		}

		// Token: 0x17001E48 RID: 7752
		// (get) Token: 0x060057B0 RID: 22448 RVA: 0x0015F4F4 File Offset: 0x0015D6F4
		// (set) Token: 0x060057B1 RID: 22449 RVA: 0x0015F511 File Offset: 0x0015D711
		[Bindable(true)]
		[XmlAttribute("TenXutri")]
		public string TenXutri
		{
			get
			{
				return this.GetColumnValue<string>("ten_xutri");
			}
			set
			{
				base.SetColumnValue("ten_xutri", value);
			}
		}

		// Token: 0x17001E49 RID: 7753
		// (get) Token: 0x060057B2 RID: 22450 RVA: 0x0015F524 File Offset: 0x0015D724
		// (set) Token: 0x060057B3 RID: 22451 RVA: 0x0015F541 File Offset: 0x0015D741
		[XmlAttribute("TenPhanungSautiem")]
		[Bindable(true)]
		public string TenPhanungSautiem
		{
			get
			{
				return this.GetColumnValue<string>("ten_phanung_sautiem");
			}
			set
			{
				base.SetColumnValue("ten_phanung_sautiem", value);
			}
		}

		// Token: 0x17001E4A RID: 7754
		// (get) Token: 0x060057B4 RID: 22452 RVA: 0x0015F554 File Offset: 0x0015D754
		// (set) Token: 0x060057B5 RID: 22453 RVA: 0x0015F571 File Offset: 0x0015D771
		[Bindable(true)]
		[XmlAttribute("TenKetQua")]
		public string TenKetQua
		{
			get
			{
				return this.GetColumnValue<string>("ten_ket_qua");
			}
			set
			{
				base.SetColumnValue("ten_ket_qua", value);
			}
		}

		// Token: 0x17001E4B RID: 7755
		// (get) Token: 0x060057B6 RID: 22454 RVA: 0x0015F584 File Offset: 0x0015D784
		// (set) Token: 0x060057B7 RID: 22455 RVA: 0x0015F5A1 File Offset: 0x0015D7A1
		[Bindable(true)]
		[XmlAttribute("TenKetluanNguyennhan")]
		public string TenKetluanNguyennhan
		{
			get
			{
				return this.GetColumnValue<string>("ten_ketluan_nguyennhan");
			}
			set
			{
				base.SetColumnValue("ten_ketluan_nguyennhan", value);
			}
		}

		// Token: 0x17001E4C RID: 7756
		// (get) Token: 0x060057B8 RID: 22456 RVA: 0x0015F5B4 File Offset: 0x0015D7B4
		// (set) Token: 0x060057B9 RID: 22457 RVA: 0x0015F5D1 File Offset: 0x0015D7D1
		[XmlAttribute("HenNhaclai")]
		[Bindable(true)]
		public string HenNhaclai
		{
			get
			{
				return this.GetColumnValue<string>("hen_nhaclai");
			}
			set
			{
				base.SetColumnValue("hen_nhaclai", value);
			}
		}

		// Token: 0x17001E4D RID: 7757
		// (get) Token: 0x060057BA RID: 22458 RVA: 0x0015F5E4 File Offset: 0x0015D7E4
		// (set) Token: 0x060057BB RID: 22459 RVA: 0x0015F601 File Offset: 0x0015D801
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

		// Token: 0x17001E4E RID: 7758
		// (get) Token: 0x060057BC RID: 22460 RVA: 0x0015F614 File Offset: 0x0015D814
		// (set) Token: 0x060057BD RID: 22461 RVA: 0x0015F631 File Offset: 0x0015D831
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

		// Token: 0x17001E4F RID: 7759
		// (get) Token: 0x060057BE RID: 22462 RVA: 0x0015F644 File Offset: 0x0015D844
		// (set) Token: 0x060057BF RID: 22463 RVA: 0x0015F661 File Offset: 0x0015D861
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

		// Token: 0x17001E50 RID: 7760
		// (get) Token: 0x060057C0 RID: 22464 RVA: 0x0015F678 File Offset: 0x0015D878
		// (set) Token: 0x060057C1 RID: 22465 RVA: 0x0015F695 File Offset: 0x0015D895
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

		// Token: 0x17001E51 RID: 7761
		// (get) Token: 0x060057C2 RID: 22466 RVA: 0x0015F6A8 File Offset: 0x0015D8A8
		// (set) Token: 0x060057C3 RID: 22467 RVA: 0x0015F6C5 File Offset: 0x0015D8C5
		[Bindable(true)]
		[XmlAttribute("HamLuong")]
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

		// Token: 0x17001E52 RID: 7762
		// (get) Token: 0x060057C4 RID: 22468 RVA: 0x0015F6D8 File Offset: 0x0015D8D8
		// (set) Token: 0x060057C5 RID: 22469 RVA: 0x0015F6F5 File Offset: 0x0015D8F5
		[Bindable(true)]
		[XmlAttribute("DangBaoche")]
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

		// Token: 0x17001E53 RID: 7763
		// (get) Token: 0x060057C6 RID: 22470 RVA: 0x0015F708 File Offset: 0x0015D908
		// (set) Token: 0x060057C7 RID: 22471 RVA: 0x0015F725 File Offset: 0x0015D925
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

		// Token: 0x17001E54 RID: 7764
		// (get) Token: 0x060057C8 RID: 22472 RVA: 0x0015F738 File Offset: 0x0015D938
		// (set) Token: 0x060057C9 RID: 22473 RVA: 0x0015F755 File Offset: 0x0015D955
		[Bindable(true)]
		[XmlAttribute("TenthuocBietduoc")]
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

		// Token: 0x17001E55 RID: 7765
		// (get) Token: 0x060057CA RID: 22474 RVA: 0x0015F768 File Offset: 0x0015D968
		// (set) Token: 0x060057CB RID: 22475 RVA: 0x0015F785 File Offset: 0x0015D985
		[Bindable(true)]
		[XmlAttribute("MaLoaithuoc")]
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

		// Token: 0x060057CC RID: 22476 RVA: 0x0015F798 File Offset: 0x0015D998
		public new CT GetColumnValue<CT>(string columnName)
		{
			return base.GetColumnValue<CT>(columnName);
		}

		// Token: 0x060057CD RID: 22477 RVA: 0x0015F7B4 File Offset: 0x0015D9B4
		public object GetColumnValue(string columnName)
		{
			return base.GetColumnValue<object>(columnName);
		}

		// Token: 0x020002C2 RID: 706
		public struct Columns
		{
			// Token: 0x040010D8 RID: 4312
			public static string IdDonthuoc = "id_donthuoc";

			// Token: 0x040010D9 RID: 4313
			public static string IdPhieudieutri = "id_phieudieutri";

			// Token: 0x040010DA RID: 4314
			public static string IdKhoadieutri = "id_khoadieutri";

			// Token: 0x040010DB RID: 4315
			public static string IdDonthuocthaythe = "id_donthuocthaythe";

			// Token: 0x040010DC RID: 4316
			public static string IdKham = "id_kham";

			// Token: 0x040010DD RID: 4317
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x040010DE RID: 4318
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x040010DF RID: 4319
			public static string NgayKedon = "ngay_kedon";

			// Token: 0x040010E0 RID: 4320
			public static string IdBacsiChidinh = "id_bacsi_chidinh";

			// Token: 0x040010E1 RID: 4321
			public static string TrangThai = "trang_thai";

			// Token: 0x040010E2 RID: 4322
			public static string TthaiTonghop = "tthai_tonghop";

			// Token: 0x040010E3 RID: 4323
			public static string TrangthaiThanhtoan = "trangthai_thanhtoan";

			// Token: 0x040010E4 RID: 4324
			public static string NgayThanhtoan = "ngay_thanhtoan";

			// Token: 0x040010E5 RID: 4325
			public static string IdGoi = "id_goi";

			// Token: 0x040010E6 RID: 4326
			public static string TrongGoi = "trong_goi";

			// Token: 0x040010E7 RID: 4327
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x040010E8 RID: 4328
			public static string NgayTao = "ngay_tao";

			// Token: 0x040010E9 RID: 4329
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x040010EA RID: 4330
			public static string NgaySua = "ngay_sua";

			// Token: 0x040010EB RID: 4331
			public static string MotaThem = "mota_them";

			// Token: 0x040010EC RID: 4332
			public static string TenDonthuoc = "ten_donthuoc";

			// Token: 0x040010ED RID: 4333
			public static string MaDoituongKcb = "ma_doituong_kcb";

			// Token: 0x040010EE RID: 4334
			public static string Noitru = "noitru";

			// Token: 0x040010EF RID: 4335
			public static string KieuDonthuoc = "kieu_donthuoc";

			// Token: 0x040010F0 RID: 4336
			public static string IdPhongkham = "id_phongkham";

			// Token: 0x040010F1 RID: 4337
			public static string IdBuongGiuong = "id_buong_giuong";

			// Token: 0x040010F2 RID: 4338
			public static string IdBuongNoitru = "id_buong_noitru";

			// Token: 0x040010F3 RID: 4339
			public static string IdGiuongNoitru = "id_giuong_noitru";

			// Token: 0x040010F4 RID: 4340
			public static string LoidanBacsi = "loidan_bacsi";

			// Token: 0x040010F5 RID: 4341
			public static string NgayTaikham = "ngay_taikham";

			// Token: 0x040010F6 RID: 4342
			public static string TaiKham = "tai_kham";

			// Token: 0x040010F7 RID: 4343
			public static string MaKhoaThuchien = "ma_khoa_thuchien";

			// Token: 0x040010F8 RID: 4344
			public static string NgayCapphat = "ngay_capphat";

			// Token: 0x040010F9 RID: 4345
			public static string KieuThuocvattu = "kieu_thuocvattu";

			// Token: 0x040010FA RID: 4346
			public static string NgayChot = "ngay_chot";

			// Token: 0x040010FB RID: 4347
			public static string IdChot = "id_chot";

			// Token: 0x040010FC RID: 4348
			public static string NgayHuychot = "ngay_huychot";

			// Token: 0x040010FD RID: 4349
			public static string NguoiHuychot = "nguoi_huychot";

			// Token: 0x040010FE RID: 4350
			public static string LydoHuychot = "lydo_huychot";

			// Token: 0x040010FF RID: 4351
			public static string NgayHuyxacnhan = "ngay_huyxacnhan";

			// Token: 0x04001100 RID: 4352
			public static string NguoiHuyxacnhan = "nguoi_huyxacnhan";

			// Token: 0x04001101 RID: 4353
			public static string LydoHuyxacnhan = "lydo_huyxacnhan";

			// Token: 0x04001102 RID: 4354
			public static string NgayXacnhan = "ngay_xacnhan";

			// Token: 0x04001103 RID: 4355
			public static string NguoiXacnhan = "nguoi_xacnhan";

			// Token: 0x04001104 RID: 4356
			public static string IdLichsuDoituongKcb = "id_lichsu_doituong_Kcb";

			// Token: 0x04001105 RID: 4357
			public static string MatheBhyt = "mathe_bhyt";

			// Token: 0x04001106 RID: 4358
			public static string IpMaytao = "ip_maytao";

			// Token: 0x04001107 RID: 4359
			public static string IpMaysua = "ip_maysua";

			// Token: 0x04001108 RID: 4360
			public static string TenMaytao = "ten_maytao";

			// Token: 0x04001109 RID: 4361
			public static string TenMaysua = "ten_maysua";

			// Token: 0x0400110A RID: 4362
			public static string LastActionName = "LastActionName";

			// Token: 0x0400110B RID: 4363
			public static string Chon = "CHON";

			// Token: 0x0400110C RID: 4364
			public static string TenNhanvien = "ten_nhanvien";

			// Token: 0x0400110D RID: 4365
			public static string PtramBhytNoitru = "ptram_bhyt_noitru";

			// Token: 0x0400110E RID: 4366
			public static string Tt = "TT";

			// Token: 0x0400110F RID: 4367
			public static string TtBn = "TT_BN";

			// Token: 0x04001110 RID: 4368
			public static string TtBnKhongPhuthu = "TT_BN_KHONG_PHUTHU";

			// Token: 0x04001111 RID: 4369
			public static string TtBhyt = "TT_BHYT";

			// Token: 0x04001112 RID: 4370
			public static string TtKhongPhuthu = "TT_KHONG_PHUTHU";

			// Token: 0x04001113 RID: 4371
			public static string TtPhuthu = "TT_PHUTHU";

			// Token: 0x04001114 RID: 4372
			public static string TenDonvitinh = "ten_donvitinh";

			// Token: 0x04001115 RID: 4373
			public static string TenKho = "ten_kho";

			// Token: 0x04001116 RID: 4374
			public static string IdLoaithuoc = "id_loaithuoc";

			// Token: 0x04001117 RID: 4375
			public static string TenPhongchidinh = "ten_phongchidinh";

			// Token: 0x04001118 RID: 4376
			public static string TenKhoachidinh = "ten_khoachidinh";

			// Token: 0x04001119 RID: 4377
			public static string TenBacsiChidinh = "ten_bacsi_chidinh";

			// Token: 0x0400111A RID: 4378
			public static string TenNguoitiem = "ten_nguoitiem";

			// Token: 0x0400111B RID: 4379
			public static string TenDoituongKcb = "ten_doituong_kcb";

			// Token: 0x0400111C RID: 4380
			public static string IdChitietdonthuoc = "id_chitietdonthuoc";

			// Token: 0x0400111D RID: 4381
			public static string IdKho = "id_kho";

			// Token: 0x0400111E RID: 4382
			public static string IdThuoc = "id_thuoc";

			// Token: 0x0400111F RID: 4383
			public static string NgayHethan = "ngay_hethan";

			// Token: 0x04001120 RID: 4384
			public static string PtramBhyt = "ptram_bhyt";

			// Token: 0x04001121 RID: 4385
			public static string PtramBhytGoc = "ptram_bhyt_goc";

			// Token: 0x04001122 RID: 4386
			public static string GiaBan = "gia_ban";

			// Token: 0x04001123 RID: 4387
			public static string GiaNhap = "gia_nhap";

			// Token: 0x04001124 RID: 4388
			public static string DonGia = "don_gia";

			// Token: 0x04001125 RID: 4389
			public static string TyleTt = "tyle_tt";

			// Token: 0x04001126 RID: 4390
			public static string GiaBhyt = "gia_bhyt";

			// Token: 0x04001127 RID: 4391
			public static string PhuThu = "phu_thu";

			// Token: 0x04001128 RID: 4392
			public static string BhytChitra = "bhyt_chitra";

			// Token: 0x04001129 RID: 4393
			public static string BnhanChitra = "bnhan_chitra";

			// Token: 0x0400112A RID: 4394
			public static string SoLuong = "so_luong";

			// Token: 0x0400112B RID: 4395
			public static string IdThuockho = "id_thuockho";

			// Token: 0x0400112C RID: 4396
			public static string SoLo = "so_lo";

			// Token: 0x0400112D RID: 4397
			public static string SoDky = "so_dky";

			// Token: 0x0400112E RID: 4398
			public static string TuTuc = "tu_tuc";

			// Token: 0x0400112F RID: 4399
			public static string Vat = "vat";

			// Token: 0x04001130 RID: 4400
			public static string MaNhacungcap = "ma_nhacungcap";

			// Token: 0x04001131 RID: 4401
			public static string TrangthaiBhyt = "trangthai_bhyt";

			// Token: 0x04001132 RID: 4402
			public static string TrangthaiChitiet = "trangthai_chitiet";

			// Token: 0x04001133 RID: 4403
			public static string IdThanhtoan = "id_thanhtoan";

			// Token: 0x04001134 RID: 4404
			public static string NgayThanhtoanChitiet = "ngay_thanhtoan_chitiet";

			// Token: 0x04001135 RID: 4405
			public static string SttIn = "stt_in";

			// Token: 0x04001136 RID: 4406
			public static string TrangthaiThanhtoanChitiet = "trangthai_thanhtoan_chitiet";

			// Token: 0x04001137 RID: 4407
			public static string CachDung = "cach_dung";

			// Token: 0x04001138 RID: 4408
			public static string ChidanThem = "chidan_them";

			// Token: 0x04001139 RID: 4409
			public static string SoQdinhthau = "so_qdinhthau";

			// Token: 0x0400113A RID: 4410
			public static string DonviTinh = "donvi_tinh";

			// Token: 0x0400113B RID: 4411
			public static string SolanDung = "solan_dung";

			// Token: 0x0400113C RID: 4412
			public static string SoluongDung = "soluong_dung";

			// Token: 0x0400113D RID: 4413
			public static string SluongMua = "sluong_mua";

			// Token: 0x0400113E RID: 4414
			public static string SluongLinh = "sluong_linh";

			// Token: 0x0400113F RID: 4415
			public static string SoluongHuy = "soluong_huy";

			// Token: 0x04001140 RID: 4416
			public static string PhuthuDungtuyen = "phuthu_dungtuyen";

			// Token: 0x04001141 RID: 4417
			public static string PhuthuTraituyen = "phuthu_traituyen";

			// Token: 0x04001142 RID: 4418
			public static string NgayNhap = "ngay_nhap";

			// Token: 0x04001143 RID: 4419
			public static string TrangthaiHuy = "trangthai_huy";

			// Token: 0x04001144 RID: 4420
			public static string MotaThemChitiet = "mota_them_chitiet";

			// Token: 0x04001145 RID: 4421
			public static string SngayHethan = "sngay_hethan";

			// Token: 0x04001146 RID: 4422
			public static string SngayNhap = "sngay_nhap";

			// Token: 0x04001147 RID: 4423
			public static string MadoituongGia = "madoituong_gia";

			// Token: 0x04001148 RID: 4424
			public static string KieuBiendong = "kieu_biendong";

			// Token: 0x04001149 RID: 4425
			public static string MuiThu = "mui_thu";

			// Token: 0x0400114A RID: 4426
			public static string NgayhenMuiketiep = "ngayhen_muiketiep";

			// Token: 0x0400114B RID: 4427
			public static string DaDung = "da_dung";

			// Token: 0x0400114C RID: 4428
			public static string NgaySudung = "ngay_sudung";

			// Token: 0x0400114D RID: 4429
			public static string LydoTiemchung = "lydo_tiemchung";

			// Token: 0x0400114E RID: 4430
			public static string NguoiTiem = "nguoi_tiem";

			// Token: 0x0400114F RID: 4431
			public static string VitriTiem = "vitri_tiem";

			// Token: 0x04001150 RID: 4432
			public static string PhanungSautiem = "phanung_sautiem";

			// Token: 0x04001151 RID: 4433
			public static string Xutri = "xutri";

			// Token: 0x04001152 RID: 4434
			public static string KetluanNguyennhan = "ketluan_nguyennhan";

			// Token: 0x04001153 RID: 4435
			public static string KetQua = "ket_qua";

			// Token: 0x04001154 RID: 4436
			public static string TenVitriTiem = "ten_vitri_tiem";

			// Token: 0x04001155 RID: 4437
			public static string TenXutri = "ten_xutri";

			// Token: 0x04001156 RID: 4438
			public static string TenPhanungSautiem = "ten_phanung_sautiem";

			// Token: 0x04001157 RID: 4439
			public static string TenKetQua = "ten_ket_qua";

			// Token: 0x04001158 RID: 4440
			public static string TenKetluanNguyennhan = "ten_ketluan_nguyennhan";

			// Token: 0x04001159 RID: 4441
			public static string HenNhaclai = "hen_nhaclai";

			// Token: 0x0400115A RID: 4442
			public static string TenThuoc = "ten_thuoc";

			// Token: 0x0400115B RID: 4443
			public static string TenBhyt = "ten_bhyt";

			// Token: 0x0400115C RID: 4444
			public static string TinhChat = "tinh_chat";

			// Token: 0x0400115D RID: 4445
			public static string HoatChat = "hoat_chat";

			// Token: 0x0400115E RID: 4446
			public static string HamLuong = "ham_luong";

			// Token: 0x0400115F RID: 4447
			public static string DangBaoche = "dang_baoche";

			// Token: 0x04001160 RID: 4448
			public static string MaDonvitinh = "ma_donvitinh";

			// Token: 0x04001161 RID: 4449
			public static string TenthuocBietduoc = "tenthuoc_bietduoc";

			// Token: 0x04001162 RID: 4450
			public static string MaLoaithuoc = "ma_loaithuoc";
		}
	}
}
