using System;
using System.ComponentModel;
using System.Data;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000223 RID: 547
	[Serializable]
	public class VDmucThuoc : ReadOnlyRecord<VDmucThuoc>, IReadOnlyRecord
	{
		// Token: 0x06003FA4 RID: 16292 RVA: 0x000F727E File Offset: 0x000F547E
		protected static void SetSQLProps()
		{
			VDmucThuoc.GetTableSchema();
		}

		// Token: 0x170014FB RID: 5371
		// (get) Token: 0x06003FA5 RID: 16293 RVA: 0x000F7288 File Offset: 0x000F5488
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

		// Token: 0x06003FA6 RID: 16294 RVA: 0x000F72B8 File Offset: 0x000F54B8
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
				tableColumn42.ColumnName = "ten_loaithuoc";
				tableColumn42.DataType = DbType.String;
				tableColumn42.MaxLength = 255;
				tableColumn42.AutoIncrement = false;
				tableColumn42.IsNullable = false;
				tableColumn42.IsPrimaryKey = false;
				tableColumn42.IsForeignKey = false;
				tableColumn42.IsReadOnly = false;
				table.Columns.Add(tableColumn42);
				TableSchema.TableColumn tableColumn43 = new TableSchema.TableColumn(table);
				tableColumn43.ColumnName = "ma_loaithuoc";
				tableColumn43.DataType = DbType.String;
				tableColumn43.MaxLength = 20;
				tableColumn43.AutoIncrement = false;
				tableColumn43.IsNullable = false;
				tableColumn43.IsPrimaryKey = false;
				tableColumn43.IsForeignKey = false;
				tableColumn43.IsReadOnly = false;
				table.Columns.Add(tableColumn43);
				TableSchema.TableColumn tableColumn44 = new TableSchema.TableColumn(table);
				tableColumn44.ColumnName = "tenthuoc_bietduoc";
				tableColumn44.DataType = DbType.String;
				tableColumn44.MaxLength = 458;
				tableColumn44.AutoIncrement = false;
				tableColumn44.IsNullable = true;
				tableColumn44.IsPrimaryKey = false;
				tableColumn44.IsForeignKey = false;
				tableColumn44.IsReadOnly = false;
				table.Columns.Add(tableColumn44);
				TableSchema.TableColumn tableColumn45 = new TableSchema.TableColumn(table);
				tableColumn45.ColumnName = "co_qhe";
				tableColumn45.DataType = DbType.Int32;
				tableColumn45.MaxLength = 0;
				tableColumn45.AutoIncrement = false;
				tableColumn45.IsNullable = false;
				tableColumn45.IsPrimaryKey = false;
				tableColumn45.IsForeignKey = false;
				tableColumn45.IsReadOnly = false;
				table.Columns.Add(tableColumn45);
				TableSchema.TableColumn tableColumn46 = new TableSchema.TableColumn(table);
				tableColumn46.ColumnName = "ma_nhomthuoc";
				tableColumn46.DataType = DbType.String;
				tableColumn46.MaxLength = 20;
				tableColumn46.AutoIncrement = false;
				tableColumn46.IsNullable = true;
				tableColumn46.IsPrimaryKey = false;
				tableColumn46.IsForeignKey = false;
				tableColumn46.IsReadOnly = false;
				table.Columns.Add(tableColumn46);
				TableSchema.TableColumn tableColumn47 = new TableSchema.TableColumn(table);
				tableColumn47.ColumnName = "in_rieng";
				tableColumn47.DataType = DbType.Int16;
				tableColumn47.MaxLength = 0;
				tableColumn47.AutoIncrement = false;
				tableColumn47.IsNullable = true;
				tableColumn47.IsPrimaryKey = false;
				tableColumn47.IsForeignKey = false;
				tableColumn47.IsReadOnly = false;
				table.Columns.Add(tableColumn47);
				TableSchema.TableColumn tableColumn48 = new TableSchema.TableColumn(table);
				tableColumn48.ColumnName = "stt_hthi_loaithuoc";
				tableColumn48.DataType = DbType.Int16;
				tableColumn48.MaxLength = 0;
				tableColumn48.AutoIncrement = false;
				tableColumn48.IsNullable = false;
				tableColumn48.IsPrimaryKey = false;
				tableColumn48.IsForeignKey = false;
				tableColumn48.IsReadOnly = false;
				table.Columns.Add(tableColumn48);
				TableSchema.TableColumn tableColumn49 = new TableSchema.TableColumn(table);
				tableColumn49.ColumnName = "ten_nhomthuoc";
				tableColumn49.DataType = DbType.String;
				tableColumn49.MaxLength = 255;
				tableColumn49.AutoIncrement = false;
				tableColumn49.IsNullable = true;
				tableColumn49.IsPrimaryKey = false;
				tableColumn49.IsForeignKey = false;
				tableColumn49.IsReadOnly = false;
				table.Columns.Add(tableColumn49);
				TableSchema.TableColumn tableColumn50 = new TableSchema.TableColumn(table);
				tableColumn50.ColumnName = "ten_donvitinh";
				tableColumn50.DataType = DbType.String;
				tableColumn50.MaxLength = 255;
				tableColumn50.AutoIncrement = false;
				tableColumn50.IsNullable = true;
				tableColumn50.IsPrimaryKey = false;
				tableColumn50.IsForeignKey = false;
				tableColumn50.IsReadOnly = false;
				table.Columns.Add(tableColumn50);
				TableSchema.TableColumn tableColumn51 = new TableSchema.TableColumn(table);
				tableColumn51.ColumnName = "ten_donvichia";
				tableColumn51.DataType = DbType.String;
				tableColumn51.MaxLength = 255;
				tableColumn51.AutoIncrement = false;
				tableColumn51.IsNullable = true;
				tableColumn51.IsPrimaryKey = false;
				tableColumn51.IsForeignKey = false;
				tableColumn51.IsReadOnly = false;
				table.Columns.Add(tableColumn51);
				TableSchema.TableColumn tableColumn52 = new TableSchema.TableColumn(table);
				tableColumn52.ColumnName = "ten_cachsudung";
				tableColumn52.DataType = DbType.String;
				tableColumn52.MaxLength = 255;
				tableColumn52.AutoIncrement = false;
				tableColumn52.IsNullable = true;
				tableColumn52.IsPrimaryKey = false;
				tableColumn52.IsForeignKey = false;
				tableColumn52.IsReadOnly = false;
				table.Columns.Add(tableColumn52);
				RecordBase<VDmucThuoc>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("v_dmuc_thuoc", table);
			}
		}

		// Token: 0x06003FA7 RID: 16295 RVA: 0x000F8758 File Offset: 0x000F6958
		public static Query CreateQuery()
		{
			return new Query(VDmucThuoc.Schema);
		}

		// Token: 0x06003FA8 RID: 16296 RVA: 0x000F8774 File Offset: 0x000F6974
		public VDmucThuoc()
		{
			VDmucThuoc.SetSQLProps();
			this.SetDefaults();
			base.MarkNew();
		}

		// Token: 0x06003FA9 RID: 16297 RVA: 0x000F8794 File Offset: 0x000F6994
		public VDmucThuoc(bool useDatabaseDefaults)
		{
			VDmucThuoc.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06003FAA RID: 16298 RVA: 0x000F87C8 File Offset: 0x000F69C8
		public VDmucThuoc(object keyID)
		{
			VDmucThuoc.SetSQLProps();
			base.LoadByKey(keyID);
		}

		// Token: 0x06003FAB RID: 16299 RVA: 0x000F87E1 File Offset: 0x000F69E1
		public VDmucThuoc(string columnName, object columnValue)
		{
			VDmucThuoc.SetSQLProps();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x170014FC RID: 5372
		// (get) Token: 0x06003FAC RID: 16300 RVA: 0x000F87FC File Offset: 0x000F69FC
		// (set) Token: 0x06003FAD RID: 16301 RVA: 0x000F8819 File Offset: 0x000F6A19
		[Bindable(true)]
		[XmlAttribute("IdThuoc")]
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

		// Token: 0x170014FD RID: 5373
		// (get) Token: 0x06003FAE RID: 16302 RVA: 0x000F8830 File Offset: 0x000F6A30
		// (set) Token: 0x06003FAF RID: 16303 RVA: 0x000F884D File Offset: 0x000F6A4D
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

		// Token: 0x170014FE RID: 5374
		// (get) Token: 0x06003FB0 RID: 16304 RVA: 0x000F8860 File Offset: 0x000F6A60
		// (set) Token: 0x06003FB1 RID: 16305 RVA: 0x000F887D File Offset: 0x000F6A7D
		[Bindable(true)]
		[XmlAttribute("MaQD40")]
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

		// Token: 0x170014FF RID: 5375
		// (get) Token: 0x06003FB2 RID: 16306 RVA: 0x000F8890 File Offset: 0x000F6A90
		// (set) Token: 0x06003FB3 RID: 16307 RVA: 0x000F88AD File Offset: 0x000F6AAD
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

		// Token: 0x17001500 RID: 5376
		// (get) Token: 0x06003FB4 RID: 16308 RVA: 0x000F88C0 File Offset: 0x000F6AC0
		// (set) Token: 0x06003FB5 RID: 16309 RVA: 0x000F88DD File Offset: 0x000F6ADD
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

		// Token: 0x17001501 RID: 5377
		// (get) Token: 0x06003FB6 RID: 16310 RVA: 0x000F88F0 File Offset: 0x000F6AF0
		// (set) Token: 0x06003FB7 RID: 16311 RVA: 0x000F890D File Offset: 0x000F6B0D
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

		// Token: 0x17001502 RID: 5378
		// (get) Token: 0x06003FB8 RID: 16312 RVA: 0x000F8924 File Offset: 0x000F6B24
		// (set) Token: 0x06003FB9 RID: 16313 RVA: 0x000F8941 File Offset: 0x000F6B41
		[Bindable(true)]
		[XmlAttribute("TinhChat")]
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

		// Token: 0x17001503 RID: 5379
		// (get) Token: 0x06003FBA RID: 16314 RVA: 0x000F8958 File Offset: 0x000F6B58
		// (set) Token: 0x06003FBB RID: 16315 RVA: 0x000F8975 File Offset: 0x000F6B75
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

		// Token: 0x17001504 RID: 5380
		// (get) Token: 0x06003FBC RID: 16316 RVA: 0x000F8988 File Offset: 0x000F6B88
		// (set) Token: 0x06003FBD RID: 16317 RVA: 0x000F89A5 File Offset: 0x000F6BA5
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

		// Token: 0x17001505 RID: 5381
		// (get) Token: 0x06003FBE RID: 16318 RVA: 0x000F89B8 File Offset: 0x000F6BB8
		// (set) Token: 0x06003FBF RID: 16319 RVA: 0x000F89D5 File Offset: 0x000F6BD5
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

		// Token: 0x17001506 RID: 5382
		// (get) Token: 0x06003FC0 RID: 16320 RVA: 0x000F89EC File Offset: 0x000F6BEC
		// (set) Token: 0x06003FC1 RID: 16321 RVA: 0x000F8A09 File Offset: 0x000F6C09
		[XmlAttribute("MaDonvitinh")]
		[Bindable(true)]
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

		// Token: 0x17001507 RID: 5383
		// (get) Token: 0x06003FC2 RID: 16322 RVA: 0x000F8A1C File Offset: 0x000F6C1C
		// (set) Token: 0x06003FC3 RID: 16323 RVA: 0x000F8A39 File Offset: 0x000F6C39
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

		// Token: 0x17001508 RID: 5384
		// (get) Token: 0x06003FC4 RID: 16324 RVA: 0x000F8A4C File Offset: 0x000F6C4C
		// (set) Token: 0x06003FC5 RID: 16325 RVA: 0x000F8A69 File Offset: 0x000F6C69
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

		// Token: 0x17001509 RID: 5385
		// (get) Token: 0x06003FC6 RID: 16326 RVA: 0x000F8A7C File Offset: 0x000F6C7C
		// (set) Token: 0x06003FC7 RID: 16327 RVA: 0x000F8A99 File Offset: 0x000F6C99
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

		// Token: 0x1700150A RID: 5386
		// (get) Token: 0x06003FC8 RID: 16328 RVA: 0x000F8AAC File Offset: 0x000F6CAC
		// (set) Token: 0x06003FC9 RID: 16329 RVA: 0x000F8AC9 File Offset: 0x000F6CC9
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

		// Token: 0x1700150B RID: 5387
		// (get) Token: 0x06003FCA RID: 16330 RVA: 0x000F8ADC File Offset: 0x000F6CDC
		// (set) Token: 0x06003FCB RID: 16331 RVA: 0x000F8AF9 File Offset: 0x000F6CF9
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

		// Token: 0x1700150C RID: 5388
		// (get) Token: 0x06003FCC RID: 16332 RVA: 0x000F8B0C File Offset: 0x000F6D0C
		// (set) Token: 0x06003FCD RID: 16333 RVA: 0x000F8B29 File Offset: 0x000F6D29
		[Bindable(true)]
		[XmlAttribute("NuocSanxuat")]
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

		// Token: 0x1700150D RID: 5389
		// (get) Token: 0x06003FCE RID: 16334 RVA: 0x000F8B3C File Offset: 0x000F6D3C
		// (set) Token: 0x06003FCF RID: 16335 RVA: 0x000F8B59 File Offset: 0x000F6D59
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

		// Token: 0x1700150E RID: 5390
		// (get) Token: 0x06003FD0 RID: 16336 RVA: 0x000F8B70 File Offset: 0x000F6D70
		// (set) Token: 0x06003FD1 RID: 16337 RVA: 0x000F8B8D File Offset: 0x000F6D8D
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

		// Token: 0x1700150F RID: 5391
		// (get) Token: 0x06003FD2 RID: 16338 RVA: 0x000F8BA0 File Offset: 0x000F6DA0
		// (set) Token: 0x06003FD3 RID: 16339 RVA: 0x000F8BBD File Offset: 0x000F6DBD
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

		// Token: 0x17001510 RID: 5392
		// (get) Token: 0x06003FD4 RID: 16340 RVA: 0x000F8BD4 File Offset: 0x000F6DD4
		// (set) Token: 0x06003FD5 RID: 16341 RVA: 0x000F8BF1 File Offset: 0x000F6DF1
		[Bindable(true)]
		[XmlAttribute("DonviBut")]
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

		// Token: 0x17001511 RID: 5393
		// (get) Token: 0x06003FD6 RID: 16342 RVA: 0x000F8C08 File Offset: 0x000F6E08
		// (set) Token: 0x06003FD7 RID: 16343 RVA: 0x000F8C25 File Offset: 0x000F6E25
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

		// Token: 0x17001512 RID: 5394
		// (get) Token: 0x06003FD8 RID: 16344 RVA: 0x000F8C38 File Offset: 0x000F6E38
		// (set) Token: 0x06003FD9 RID: 16345 RVA: 0x000F8C55 File Offset: 0x000F6E55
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

		// Token: 0x17001513 RID: 5395
		// (get) Token: 0x06003FDA RID: 16346 RVA: 0x000F8C68 File Offset: 0x000F6E68
		// (set) Token: 0x06003FDB RID: 16347 RVA: 0x000F8C85 File Offset: 0x000F6E85
		[Bindable(true)]
		[XmlAttribute("TuTuc")]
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

		// Token: 0x17001514 RID: 5396
		// (get) Token: 0x06003FDC RID: 16348 RVA: 0x000F8C9C File Offset: 0x000F6E9C
		// (set) Token: 0x06003FDD RID: 16349 RVA: 0x000F8CB9 File Offset: 0x000F6EB9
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

		// Token: 0x17001515 RID: 5397
		// (get) Token: 0x06003FDE RID: 16350 RVA: 0x000F8CD0 File Offset: 0x000F6ED0
		// (set) Token: 0x06003FDF RID: 16351 RVA: 0x000F8CED File Offset: 0x000F6EED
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

		// Token: 0x17001516 RID: 5398
		// (get) Token: 0x06003FE0 RID: 16352 RVA: 0x000F8D04 File Offset: 0x000F6F04
		// (set) Token: 0x06003FE1 RID: 16353 RVA: 0x000F8D21 File Offset: 0x000F6F21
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

		// Token: 0x17001517 RID: 5399
		// (get) Token: 0x06003FE2 RID: 16354 RVA: 0x000F8D38 File Offset: 0x000F6F38
		// (set) Token: 0x06003FE3 RID: 16355 RVA: 0x000F8D55 File Offset: 0x000F6F55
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

		// Token: 0x17001518 RID: 5400
		// (get) Token: 0x06003FE4 RID: 16356 RVA: 0x000F8D6C File Offset: 0x000F6F6C
		// (set) Token: 0x06003FE5 RID: 16357 RVA: 0x000F8D89 File Offset: 0x000F6F89
		[XmlAttribute("SluongChia")]
		[Bindable(true)]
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

		// Token: 0x17001519 RID: 5401
		// (get) Token: 0x06003FE6 RID: 16358 RVA: 0x000F8DA0 File Offset: 0x000F6FA0
		// (set) Token: 0x06003FE7 RID: 16359 RVA: 0x000F8DBD File Offset: 0x000F6FBD
		[Bindable(true)]
		[XmlAttribute("DongiaChia")]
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

		// Token: 0x1700151A RID: 5402
		// (get) Token: 0x06003FE8 RID: 16360 RVA: 0x000F8DD4 File Offset: 0x000F6FD4
		// (set) Token: 0x06003FE9 RID: 16361 RVA: 0x000F8DF1 File Offset: 0x000F6FF1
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

		// Token: 0x1700151B RID: 5403
		// (get) Token: 0x06003FEA RID: 16362 RVA: 0x000F8E04 File Offset: 0x000F7004
		// (set) Token: 0x06003FEB RID: 16363 RVA: 0x000F8E21 File Offset: 0x000F7021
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

		// Token: 0x1700151C RID: 5404
		// (get) Token: 0x06003FEC RID: 16364 RVA: 0x000F8E34 File Offset: 0x000F7034
		// (set) Token: 0x06003FED RID: 16365 RVA: 0x000F8E51 File Offset: 0x000F7051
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

		// Token: 0x1700151D RID: 5405
		// (get) Token: 0x06003FEE RID: 16366 RVA: 0x000F8E68 File Offset: 0x000F7068
		// (set) Token: 0x06003FEF RID: 16367 RVA: 0x000F8E85 File Offset: 0x000F7085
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

		// Token: 0x1700151E RID: 5406
		// (get) Token: 0x06003FF0 RID: 16368 RVA: 0x000F8E9C File Offset: 0x000F709C
		// (set) Token: 0x06003FF1 RID: 16369 RVA: 0x000F8EB9 File Offset: 0x000F70B9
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

		// Token: 0x1700151F RID: 5407
		// (get) Token: 0x06003FF2 RID: 16370 RVA: 0x000F8ECC File Offset: 0x000F70CC
		// (set) Token: 0x06003FF3 RID: 16371 RVA: 0x000F8EE9 File Offset: 0x000F70E9
		[Bindable(true)]
		[XmlAttribute("KieuBiendong")]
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

		// Token: 0x17001520 RID: 5408
		// (get) Token: 0x06003FF4 RID: 16372 RVA: 0x000F8EFC File Offset: 0x000F70FC
		// (set) Token: 0x06003FF5 RID: 16373 RVA: 0x000F8F19 File Offset: 0x000F7119
		[Bindable(true)]
		[XmlAttribute("CachSudung")]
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

		// Token: 0x17001521 RID: 5409
		// (get) Token: 0x06003FF6 RID: 16374 RVA: 0x000F8F2C File Offset: 0x000F712C
		// (set) Token: 0x06003FF7 RID: 16375 RVA: 0x000F8F49 File Offset: 0x000F7149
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

		// Token: 0x17001522 RID: 5410
		// (get) Token: 0x06003FF8 RID: 16376 RVA: 0x000F8F60 File Offset: 0x000F7160
		// (set) Token: 0x06003FF9 RID: 16377 RVA: 0x000F8F7D File Offset: 0x000F717D
		[XmlAttribute("SluongVuottran")]
		[Bindable(true)]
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

		// Token: 0x17001523 RID: 5411
		// (get) Token: 0x06003FFA RID: 16378 RVA: 0x000F8F94 File Offset: 0x000F7194
		// (set) Token: 0x06003FFB RID: 16379 RVA: 0x000F8FB1 File Offset: 0x000F71B1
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

		// Token: 0x17001524 RID: 5412
		// (get) Token: 0x06003FFC RID: 16380 RVA: 0x000F8FC4 File Offset: 0x000F71C4
		// (set) Token: 0x06003FFD RID: 16381 RVA: 0x000F8FE1 File Offset: 0x000F71E1
		[Bindable(true)]
		[XmlAttribute("GiaDv")]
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

		// Token: 0x17001525 RID: 5413
		// (get) Token: 0x06003FFE RID: 16382 RVA: 0x000F8FF8 File Offset: 0x000F71F8
		// (set) Token: 0x06003FFF RID: 16383 RVA: 0x000F9015 File Offset: 0x000F7215
		[Bindable(true)]
		[XmlAttribute("TenLoaithuoc")]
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

		// Token: 0x17001526 RID: 5414
		// (get) Token: 0x06004000 RID: 16384 RVA: 0x000F9028 File Offset: 0x000F7228
		// (set) Token: 0x06004001 RID: 16385 RVA: 0x000F9045 File Offset: 0x000F7245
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

		// Token: 0x17001527 RID: 5415
		// (get) Token: 0x06004002 RID: 16386 RVA: 0x000F9058 File Offset: 0x000F7258
		// (set) Token: 0x06004003 RID: 16387 RVA: 0x000F9075 File Offset: 0x000F7275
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

		// Token: 0x17001528 RID: 5416
		// (get) Token: 0x06004004 RID: 16388 RVA: 0x000F9088 File Offset: 0x000F7288
		// (set) Token: 0x06004005 RID: 16389 RVA: 0x000F90A5 File Offset: 0x000F72A5
		[XmlAttribute("CoQhe")]
		[Bindable(true)]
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

		// Token: 0x17001529 RID: 5417
		// (get) Token: 0x06004006 RID: 16390 RVA: 0x000F90BC File Offset: 0x000F72BC
		// (set) Token: 0x06004007 RID: 16391 RVA: 0x000F90D9 File Offset: 0x000F72D9
		[XmlAttribute("MaNhomthuoc")]
		[Bindable(true)]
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

		// Token: 0x1700152A RID: 5418
		// (get) Token: 0x06004008 RID: 16392 RVA: 0x000F90EC File Offset: 0x000F72EC
		// (set) Token: 0x06004009 RID: 16393 RVA: 0x000F9109 File Offset: 0x000F7309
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

		// Token: 0x1700152B RID: 5419
		// (get) Token: 0x0600400A RID: 16394 RVA: 0x000F9120 File Offset: 0x000F7320
		// (set) Token: 0x0600400B RID: 16395 RVA: 0x000F913D File Offset: 0x000F733D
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

		// Token: 0x1700152C RID: 5420
		// (get) Token: 0x0600400C RID: 16396 RVA: 0x000F9154 File Offset: 0x000F7354
		// (set) Token: 0x0600400D RID: 16397 RVA: 0x000F9171 File Offset: 0x000F7371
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

		// Token: 0x1700152D RID: 5421
		// (get) Token: 0x0600400E RID: 16398 RVA: 0x000F9184 File Offset: 0x000F7384
		// (set) Token: 0x0600400F RID: 16399 RVA: 0x000F91A1 File Offset: 0x000F73A1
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

		// Token: 0x1700152E RID: 5422
		// (get) Token: 0x06004010 RID: 16400 RVA: 0x000F91B4 File Offset: 0x000F73B4
		// (set) Token: 0x06004011 RID: 16401 RVA: 0x000F91D1 File Offset: 0x000F73D1
		[Bindable(true)]
		[XmlAttribute("TenDonvichia")]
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

		// Token: 0x1700152F RID: 5423
		// (get) Token: 0x06004012 RID: 16402 RVA: 0x000F91E4 File Offset: 0x000F73E4
		// (set) Token: 0x06004013 RID: 16403 RVA: 0x000F9201 File Offset: 0x000F7401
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

		// Token: 0x06004014 RID: 16404 RVA: 0x000F9214 File Offset: 0x000F7414
		public new CT GetColumnValue<CT>(string columnName)
		{
			return base.GetColumnValue<CT>(columnName);
		}

		// Token: 0x06004015 RID: 16405 RVA: 0x000F9230 File Offset: 0x000F7430
		public object GetColumnValue(string columnName)
		{
			return base.GetColumnValue<object>(columnName);
		}

		// Token: 0x02000224 RID: 548
		public struct Columns
		{
			// Token: 0x04000BCB RID: 3019
			public static string IdThuoc = "id_thuoc";

			// Token: 0x04000BCC RID: 3020
			public static string MaThuoc = "ma_thuoc";

			// Token: 0x04000BCD RID: 3021
			public static string MaQD40 = "ma_QD40";

			// Token: 0x04000BCE RID: 3022
			public static string MaQDTinh = "ma_QDTinh";

			// Token: 0x04000BCF RID: 3023
			public static string QD31 = "QD31";

			// Token: 0x04000BD0 RID: 3024
			public static string IdLoaithuoc = "id_loaithuoc";

			// Token: 0x04000BD1 RID: 3025
			public static string TinhChat = "tinh_chat";

			// Token: 0x04000BD2 RID: 3026
			public static string TenThuoc = "ten_thuoc";

			// Token: 0x04000BD3 RID: 3027
			public static string TenBhyt = "ten_bhyt";

			// Token: 0x04000BD4 RID: 3028
			public static string DonGia = "don_gia";

			// Token: 0x04000BD5 RID: 3029
			public static string MaDonvitinh = "ma_donvitinh";

			// Token: 0x04000BD6 RID: 3030
			public static string MotaThem = "mota_them";

			// Token: 0x04000BD7 RID: 3031
			public static string HoatChat = "hoat_chat";

			// Token: 0x04000BD8 RID: 3032
			public static string HamLuong = "ham_luong";

			// Token: 0x04000BD9 RID: 3033
			public static string HangSanxuat = "hang_sanxuat";

			// Token: 0x04000BDA RID: 3034
			public static string SoDangky = "so_dangky";

			// Token: 0x04000BDB RID: 3035
			public static string NuocSanxuat = "nuoc_sanxuat";

			// Token: 0x04000BDC RID: 3036
			public static string TrangThai = "trang_thai";

			// Token: 0x04000BDD RID: 3037
			public static string DangBaoche = "dang_baoche";

			// Token: 0x04000BDE RID: 3038
			public static string GioihanKedon = "gioihan_kedon";

			// Token: 0x04000BDF RID: 3039
			public static string DonviBut = "donvi_but";

			// Token: 0x04000BE0 RID: 3040
			public static string KieuThuocvattu = "kieu_thuocvattu";

			// Token: 0x04000BE1 RID: 3041
			public static string NoitruNgoaitru = "noitru_ngoaitru";

			// Token: 0x04000BE2 RID: 3042
			public static string TuTuc = "tu_tuc";

			// Token: 0x04000BE3 RID: 3043
			public static string GiaBhyt = "gia_bhyt";

			// Token: 0x04000BE4 RID: 3044
			public static string PhuthuDungtuyen = "phuthu_dungtuyen";

			// Token: 0x04000BE5 RID: 3045
			public static string PhuthuTraituyen = "phuthu_traituyen";

			// Token: 0x04000BE6 RID: 3046
			public static string CoChiathuoc = "co_chiathuoc";

			// Token: 0x04000BE7 RID: 3047
			public static string SluongChia = "sluong_chia";

			// Token: 0x04000BE8 RID: 3048
			public static string DongiaChia = "dongia_chia";

			// Token: 0x04000BE9 RID: 3049
			public static string MaDvichia = "ma_dvichia";

			// Token: 0x04000BEA RID: 3050
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000BEB RID: 3051
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000BEC RID: 3052
			public static string NgaySua = "ngay_sua";

			// Token: 0x04000BED RID: 3053
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000BEE RID: 3054
			public static string KieuBiendong = "kieu_biendong";

			// Token: 0x04000BEF RID: 3055
			public static string CachSudung = "cach_sudung";

			// Token: 0x04000BF0 RID: 3056
			public static string SingleService = "single_service";

			// Token: 0x04000BF1 RID: 3057
			public static string SluongVuottran = "sluong_vuottran";

			// Token: 0x04000BF2 RID: 3058
			public static string LastActionName = "LastActionName";

			// Token: 0x04000BF3 RID: 3059
			public static string GiaDv = "gia_dv";

			// Token: 0x04000BF4 RID: 3060
			public static string TenLoaithuoc = "ten_loaithuoc";

			// Token: 0x04000BF5 RID: 3061
			public static string MaLoaithuoc = "ma_loaithuoc";

			// Token: 0x04000BF6 RID: 3062
			public static string TenthuocBietduoc = "tenthuoc_bietduoc";

			// Token: 0x04000BF7 RID: 3063
			public static string CoQhe = "co_qhe";

			// Token: 0x04000BF8 RID: 3064
			public static string MaNhomthuoc = "ma_nhomthuoc";

			// Token: 0x04000BF9 RID: 3065
			public static string InRieng = "in_rieng";

			// Token: 0x04000BFA RID: 3066
			public static string SttHthiLoaithuoc = "stt_hthi_loaithuoc";

			// Token: 0x04000BFB RID: 3067
			public static string TenNhomthuoc = "ten_nhomthuoc";

			// Token: 0x04000BFC RID: 3068
			public static string TenDonvitinh = "ten_donvitinh";

			// Token: 0x04000BFD RID: 3069
			public static string TenDonvichia = "ten_donvichia";

			// Token: 0x04000BFE RID: 3070
			public static string TenCachsudung = "ten_cachsudung";
		}
	}
}
