using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001F0 RID: 496
	[Serializable]
	public class TThongtinRavien : ActiveRecord<TThongtinRavien>, IActiveRecord, IRecordBase
	{
		// Token: 0x06003A73 RID: 14963 RVA: 0x000E2974 File Offset: 0x000E0B74
		public TThongtinRavien()
		{
			TThongtinRavien.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06003A74 RID: 14964 RVA: 0x000E2993 File Offset: 0x000E0B93
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06003A75 RID: 14965 RVA: 0x000E29A0 File Offset: 0x000E0BA0
		public TThongtinRavien(bool useDatabaseDefaults)
		{
			TThongtinRavien.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06003A76 RID: 14966 RVA: 0x000E29D2 File Offset: 0x000E0BD2
		public TThongtinRavien(object keyID)
		{
			TThongtinRavien.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06003A77 RID: 14967 RVA: 0x000E29F2 File Offset: 0x000E0BF2
		public TThongtinRavien(string columnName, object columnValue)
		{
			TThongtinRavien.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06003A78 RID: 14968 RVA: 0x000E2A13 File Offset: 0x000E0C13
		protected static void SetSQLProps()
		{
			TThongtinRavien.GetTableSchema();
		}

		// Token: 0x06003A79 RID: 14969 RVA: 0x000E2A1C File Offset: 0x000E0C1C
		public static Query CreateQuery()
		{
			return new Query(TThongtinRavien.Schema);
		}

		// Token: 0x17001300 RID: 4864
		// (get) Token: 0x06003A7A RID: 14970 RVA: 0x000E2A38 File Offset: 0x000E0C38
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<TThongtinRavien>.BaseSchema == null)
				{
					TThongtinRavien.SetSQLProps();
				}
				return RecordBase<TThongtinRavien>.BaseSchema;
			}
		}

		// Token: 0x06003A7B RID: 14971 RVA: 0x000E2A64 File Offset: 0x000E0C64
		private static void GetTableSchema()
		{
			if (!RecordBase<TThongtinRavien>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("T_THONGTIN_RAVIEN", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "SO_PHIEU_RAVIEN";
				tableColumn.DataType = DbType.Int32;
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
				tableColumn2.ColumnName = "Patient_ID";
				tableColumn2.DataType = DbType.Int32;
				tableColumn2.MaxLength = 0;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = true;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "Patient_Code";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 50;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = true;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "MA_BA";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 50;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = true;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "ID_KHOA_RVIEN";
				tableColumn5.DataType = DbType.Int32;
				tableColumn5.MaxLength = 0;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = true;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "ID_KHOA_NTRU";
				tableColumn6.DataType = DbType.Int32;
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
				tableColumn7.ColumnName = "TRANG_THAI";
				tableColumn7.DataType = DbType.Int32;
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
				tableColumn8.ColumnName = "CHAN_DOAN";
				tableColumn8.DataType = DbType.String;
				tableColumn8.MaxLength = 200;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = false;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "CACH_DTRI";
				tableColumn9.DataType = DbType.String;
				tableColumn9.MaxLength = 500;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "TTRANG_BNHAN_RVIEN";
				tableColumn10.DataType = DbType.String;
				tableColumn10.MaxLength = 500;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "YKIEN_DNGHI";
				tableColumn11.DataType = DbType.String;
				tableColumn11.MaxLength = 500;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "NXET_BVIEN";
				tableColumn12.DataType = DbType.String;
				tableColumn12.MaxLength = 500;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = true;
				tableColumn12.IsPrimaryKey = false;
				tableColumn12.IsForeignKey = false;
				tableColumn12.IsReadOnly = false;
				tableColumn12.DefaultSetting = "";
				tableColumn12.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn12);
				TableSchema.TableColumn tableColumn13 = new TableSchema.TableColumn(table);
				tableColumn13.ColumnName = "NGAY_RA_VIEN";
				tableColumn13.DataType = DbType.DateTime;
				tableColumn13.MaxLength = 0;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = false;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				tableColumn13.DefaultSetting = "";
				tableColumn13.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "NGUOI_TAO";
				tableColumn14.DataType = DbType.String;
				tableColumn14.MaxLength = 20;
				tableColumn14.AutoIncrement = false;
				tableColumn14.IsNullable = false;
				tableColumn14.IsPrimaryKey = false;
				tableColumn14.IsForeignKey = false;
				tableColumn14.IsReadOnly = false;
				tableColumn14.DefaultSetting = "";
				tableColumn14.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn14);
				TableSchema.TableColumn tableColumn15 = new TableSchema.TableColumn(table);
				tableColumn15.ColumnName = "NGAY_TAO";
				tableColumn15.DataType = DbType.DateTime;
				tableColumn15.MaxLength = 0;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = false;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				tableColumn15.DefaultSetting = "";
				tableColumn15.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn15);
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "MA_BENH";
				tableColumn16.DataType = DbType.String;
				tableColumn16.MaxLength = 10;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = true;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				tableColumn16.DefaultSetting = "";
				tableColumn16.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "NGAY_SUA";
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
				tableColumn18.ColumnName = "NGUOI_SUA";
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
				tableColumn19.ColumnName = "NGAY_KETTHUC";
				tableColumn19.DataType = DbType.DateTime;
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
				tableColumn20.ColumnName = "NGUOI_KETTHUC";
				tableColumn20.DataType = DbType.String;
				tableColumn20.MaxLength = 50;
				tableColumn20.AutoIncrement = false;
				tableColumn20.IsNullable = true;
				tableColumn20.IsPrimaryKey = false;
				tableColumn20.IsForeignKey = false;
				tableColumn20.IsReadOnly = false;
				tableColumn20.DefaultSetting = "";
				tableColumn20.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn20);
				TableSchema.TableColumn tableColumn21 = new TableSchema.TableColumn(table);
				tableColumn21.ColumnName = "LOI_DAN_THAYTHUOC";
				tableColumn21.DataType = DbType.String;
				tableColumn21.MaxLength = 500;
				tableColumn21.AutoIncrement = false;
				tableColumn21.IsNullable = true;
				tableColumn21.IsPrimaryKey = false;
				tableColumn21.IsForeignKey = false;
				tableColumn21.IsReadOnly = false;
				tableColumn21.DefaultSetting = "";
				tableColumn21.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn21);
				TableSchema.TableColumn tableColumn22 = new TableSchema.TableColumn(table);
				tableColumn22.ColumnName = "MA_YTE";
				tableColumn22.DataType = DbType.String;
				tableColumn22.MaxLength = 50;
				tableColumn22.AutoIncrement = false;
				tableColumn22.IsNullable = true;
				tableColumn22.IsPrimaryKey = false;
				tableColumn22.IsForeignKey = false;
				tableColumn22.IsReadOnly = false;
				tableColumn22.DefaultSetting = "";
				tableColumn22.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn22);
				TableSchema.TableColumn tableColumn23 = new TableSchema.TableColumn(table);
				tableColumn23.ColumnName = "SO_LUU_TRU";
				tableColumn23.DataType = DbType.String;
				tableColumn23.MaxLength = 50;
				tableColumn23.AutoIncrement = false;
				tableColumn23.IsNullable = true;
				tableColumn23.IsPrimaryKey = false;
				tableColumn23.IsForeignKey = false;
				tableColumn23.IsReadOnly = false;
				tableColumn23.DefaultSetting = "";
				tableColumn23.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn23);
				TableSchema.TableColumn tableColumn24 = new TableSchema.TableColumn(table);
				tableColumn24.ColumnName = "CHO_PHEP_TTOAN";
				tableColumn24.DataType = DbType.Int32;
				tableColumn24.MaxLength = 0;
				tableColumn24.AutoIncrement = false;
				tableColumn24.IsNullable = true;
				tableColumn24.IsPrimaryKey = false;
				tableColumn24.IsForeignKey = false;
				tableColumn24.IsReadOnly = false;
				tableColumn24.DefaultSetting = "((0))";
				tableColumn24.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn24);
				TableSchema.TableColumn tableColumn25 = new TableSchema.TableColumn(table);
				tableColumn25.ColumnName = "BENH_KEM_THEO";
				tableColumn25.DataType = DbType.String;
				tableColumn25.MaxLength = 50;
				tableColumn25.AutoIncrement = false;
				tableColumn25.IsNullable = true;
				tableColumn25.IsPrimaryKey = false;
				tableColumn25.IsForeignKey = false;
				tableColumn25.IsReadOnly = false;
				tableColumn25.DefaultSetting = "";
				tableColumn25.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn25);
				TableSchema.TableColumn tableColumn26 = new TableSchema.TableColumn(table);
				tableColumn26.ColumnName = "ID_KET_QUA_DTRI";
				tableColumn26.DataType = DbType.Int16;
				tableColumn26.MaxLength = 0;
				tableColumn26.AutoIncrement = false;
				tableColumn26.IsNullable = true;
				tableColumn26.IsPrimaryKey = false;
				tableColumn26.IsForeignKey = false;
				tableColumn26.IsReadOnly = false;
				tableColumn26.DefaultSetting = "";
				tableColumn26.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn26);
				TableSchema.TableColumn tableColumn27 = new TableSchema.TableColumn(table);
				tableColumn27.ColumnName = "ID_KIEU_CVIEN";
				tableColumn27.DataType = DbType.Int16;
				tableColumn27.MaxLength = 0;
				tableColumn27.AutoIncrement = false;
				tableColumn27.IsNullable = true;
				tableColumn27.IsPrimaryKey = false;
				tableColumn27.IsForeignKey = false;
				tableColumn27.IsReadOnly = false;
				tableColumn27.DefaultSetting = "";
				tableColumn27.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn27);
				TableSchema.TableColumn tableColumn28 = new TableSchema.TableColumn(table);
				tableColumn28.ColumnName = "ID_NOI_BVIEN_CDEN";
				tableColumn28.DataType = DbType.Int32;
				tableColumn28.MaxLength = 0;
				tableColumn28.AutoIncrement = false;
				tableColumn28.IsNullable = true;
				tableColumn28.IsPrimaryKey = false;
				tableColumn28.IsForeignKey = false;
				tableColumn28.IsReadOnly = false;
				tableColumn28.DefaultSetting = "";
				tableColumn28.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn28);
				TableSchema.TableColumn tableColumn29 = new TableSchema.TableColumn(table);
				tableColumn29.ColumnName = "CHUYEN_VIEN";
				tableColumn29.DataType = DbType.Byte;
				tableColumn29.MaxLength = 0;
				tableColumn29.AutoIncrement = false;
				tableColumn29.IsNullable = false;
				tableColumn29.IsPrimaryKey = false;
				tableColumn29.IsForeignKey = false;
				tableColumn29.IsReadOnly = false;
				tableColumn29.DefaultSetting = "((0))";
				tableColumn29.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn29);
				TableSchema.TableColumn tableColumn30 = new TableSchema.TableColumn(table);
				tableColumn30.ColumnName = "MBENH_PHU";
				tableColumn30.DataType = DbType.String;
				tableColumn30.MaxLength = 10;
				tableColumn30.AutoIncrement = false;
				tableColumn30.IsNullable = true;
				tableColumn30.IsPrimaryKey = false;
				tableColumn30.IsForeignKey = false;
				tableColumn30.IsReadOnly = false;
				tableColumn30.DefaultSetting = "";
				tableColumn30.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn30);
				TableSchema.TableColumn tableColumn31 = new TableSchema.TableColumn(table);
				tableColumn31.ColumnName = "CHAN_DOAN_PHU";
				tableColumn31.DataType = DbType.String;
				tableColumn31.MaxLength = 200;
				tableColumn31.AutoIncrement = false;
				tableColumn31.IsNullable = true;
				tableColumn31.IsPrimaryKey = false;
				tableColumn31.IsForeignKey = false;
				tableColumn31.IsReadOnly = false;
				tableColumn31.DefaultSetting = "";
				tableColumn31.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn31);
				TableSchema.TableColumn tableColumn32 = new TableSchema.TableColumn(table);
				tableColumn32.ColumnName = "MBENH_BCHUNG";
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
				tableColumn33.ColumnName = "CHAN_DOAN_BCHUNG";
				tableColumn33.DataType = DbType.String;
				tableColumn33.MaxLength = 200;
				tableColumn33.AutoIncrement = false;
				tableColumn33.IsNullable = true;
				tableColumn33.IsPrimaryKey = false;
				tableColumn33.IsForeignKey = false;
				tableColumn33.IsReadOnly = false;
				tableColumn33.DefaultSetting = "";
				tableColumn33.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn33);
				TableSchema.TableColumn tableColumn34 = new TableSchema.TableColumn(table);
				tableColumn34.ColumnName = "MBENH_NNHAN";
				tableColumn34.DataType = DbType.String;
				tableColumn34.MaxLength = 10;
				tableColumn34.AutoIncrement = false;
				tableColumn34.IsNullable = true;
				tableColumn34.IsPrimaryKey = false;
				tableColumn34.IsForeignKey = false;
				tableColumn34.IsReadOnly = false;
				tableColumn34.DefaultSetting = "";
				tableColumn34.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn34);
				TableSchema.TableColumn tableColumn35 = new TableSchema.TableColumn(table);
				tableColumn35.ColumnName = "CHAN_DOAN_NNHAN";
				tableColumn35.DataType = DbType.String;
				tableColumn35.MaxLength = 200;
				tableColumn35.AutoIncrement = false;
				tableColumn35.IsNullable = true;
				tableColumn35.IsPrimaryKey = false;
				tableColumn35.IsForeignKey = false;
				tableColumn35.IsReadOnly = false;
				tableColumn35.DefaultSetting = "";
				tableColumn35.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn35);
				TableSchema.TableColumn tableColumn36 = new TableSchema.TableColumn(table);
				tableColumn36.ColumnName = "MBENH_GPHAU";
				tableColumn36.DataType = DbType.String;
				tableColumn36.MaxLength = 10;
				tableColumn36.AutoIncrement = false;
				tableColumn36.IsNullable = true;
				tableColumn36.IsPrimaryKey = false;
				tableColumn36.IsForeignKey = false;
				tableColumn36.IsReadOnly = false;
				tableColumn36.DefaultSetting = "";
				tableColumn36.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn36);
				TableSchema.TableColumn tableColumn37 = new TableSchema.TableColumn(table);
				tableColumn37.ColumnName = "CHAN_DOAN_GPHAU";
				tableColumn37.DataType = DbType.String;
				tableColumn37.MaxLength = 200;
				tableColumn37.AutoIncrement = false;
				tableColumn37.IsNullable = true;
				tableColumn37.IsPrimaryKey = false;
				tableColumn37.IsForeignKey = false;
				tableColumn37.IsReadOnly = false;
				tableColumn37.DefaultSetting = "";
				tableColumn37.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn37);
				TableSchema.TableColumn tableColumn38 = new TableSchema.TableColumn(table);
				tableColumn38.ColumnName = "PHOP_TTHAI_LSANG";
				tableColumn38.DataType = DbType.Byte;
				tableColumn38.MaxLength = 0;
				tableColumn38.AutoIncrement = false;
				tableColumn38.IsNullable = false;
				tableColumn38.IsPrimaryKey = false;
				tableColumn38.IsForeignKey = false;
				tableColumn38.IsReadOnly = false;
				tableColumn38.DefaultSetting = "((0))";
				tableColumn38.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn38);
				TableSchema.TableColumn tableColumn39 = new TableSchema.TableColumn(table);
				tableColumn39.ColumnName = "DA_IN";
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
				tableColumn40.ColumnName = "NGAY_CAP_GIAY_RVIEN";
				tableColumn40.DataType = DbType.DateTime;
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
				tableColumn41.ColumnName = "Ngay_Tron_vien";
				tableColumn41.DataType = DbType.DateTime;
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
				tableColumn42.ColumnName = "LY_DO_TRON_VIEN";
				tableColumn42.DataType = DbType.String;
				tableColumn42.MaxLength = 300;
				tableColumn42.AutoIncrement = false;
				tableColumn42.IsNullable = true;
				tableColumn42.IsPrimaryKey = false;
				tableColumn42.IsForeignKey = false;
				tableColumn42.IsReadOnly = false;
				tableColumn42.DefaultSetting = "";
				tableColumn42.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn42);
				TableSchema.TableColumn tableColumn43 = new TableSchema.TableColumn(table);
				tableColumn43.ColumnName = "ID_NguoiXacNhan_TronVien";
				tableColumn43.DataType = DbType.Int16;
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
				tableColumn44.ColumnName = "ID_TTRANG_RAVIEN";
				tableColumn44.DataType = DbType.Int16;
				tableColumn44.MaxLength = 0;
				tableColumn44.AutoIncrement = false;
				tableColumn44.IsNullable = true;
				tableColumn44.IsPrimaryKey = false;
				tableColumn44.IsForeignKey = false;
				tableColumn44.IsReadOnly = false;
				tableColumn44.DefaultSetting = "";
				tableColumn44.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn44);
				TableSchema.TableColumn tableColumn45 = new TableSchema.TableColumn(table);
				tableColumn45.ColumnName = "Ngay_Ra_Vien_Ao";
				tableColumn45.DataType = DbType.DateTime;
				tableColumn45.MaxLength = 0;
				tableColumn45.AutoIncrement = false;
				tableColumn45.IsNullable = true;
				tableColumn45.IsPrimaryKey = false;
				tableColumn45.IsForeignKey = false;
				tableColumn45.IsReadOnly = false;
				tableColumn45.DefaultSetting = "";
				tableColumn45.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn45);
				RecordBase<TThongtinRavien>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("T_THONGTIN_RAVIEN", table);
			}
		}

		// Token: 0x17001301 RID: 4865
		// (get) Token: 0x06003A7C RID: 14972 RVA: 0x000E40D8 File Offset: 0x000E22D8
		// (set) Token: 0x06003A7D RID: 14973 RVA: 0x000E40F5 File Offset: 0x000E22F5
		[XmlAttribute("SoPhieuRavien")]
		[Bindable(true)]
		public int SoPhieuRavien
		{
			get
			{
				return base.GetColumnValue<int>(TThongtinRavien.Columns.SoPhieuRavien);
			}
			set
			{
				base.SetColumnValue(TThongtinRavien.Columns.SoPhieuRavien, value);
			}
		}

		// Token: 0x17001302 RID: 4866
		// (get) Token: 0x06003A7E RID: 14974 RVA: 0x000E410C File Offset: 0x000E230C
		// (set) Token: 0x06003A7F RID: 14975 RVA: 0x000E4129 File Offset: 0x000E2329
		[XmlAttribute("PatientId")]
		[Bindable(true)]
		public int? PatientId
		{
			get
			{
				return base.GetColumnValue<int?>(TThongtinRavien.Columns.PatientId);
			}
			set
			{
				base.SetColumnValue(TThongtinRavien.Columns.PatientId, value);
			}
		}

		// Token: 0x17001303 RID: 4867
		// (get) Token: 0x06003A80 RID: 14976 RVA: 0x000E4140 File Offset: 0x000E2340
		// (set) Token: 0x06003A81 RID: 14977 RVA: 0x000E415D File Offset: 0x000E235D
		[Bindable(true)]
		[XmlAttribute("PatientCode")]
		public string PatientCode
		{
			get
			{
				return base.GetColumnValue<string>(TThongtinRavien.Columns.PatientCode);
			}
			set
			{
				base.SetColumnValue(TThongtinRavien.Columns.PatientCode, value);
			}
		}

		// Token: 0x17001304 RID: 4868
		// (get) Token: 0x06003A82 RID: 14978 RVA: 0x000E4170 File Offset: 0x000E2370
		// (set) Token: 0x06003A83 RID: 14979 RVA: 0x000E418D File Offset: 0x000E238D
		[Bindable(true)]
		[XmlAttribute("MaBa")]
		public string MaBa
		{
			get
			{
				return base.GetColumnValue<string>(TThongtinRavien.Columns.MaBa);
			}
			set
			{
				base.SetColumnValue(TThongtinRavien.Columns.MaBa, value);
			}
		}

		// Token: 0x17001305 RID: 4869
		// (get) Token: 0x06003A84 RID: 14980 RVA: 0x000E41A0 File Offset: 0x000E23A0
		// (set) Token: 0x06003A85 RID: 14981 RVA: 0x000E41BD File Offset: 0x000E23BD
		[Bindable(true)]
		[XmlAttribute("IdKhoaRvien")]
		public int? IdKhoaRvien
		{
			get
			{
				return base.GetColumnValue<int?>(TThongtinRavien.Columns.IdKhoaRvien);
			}
			set
			{
				base.SetColumnValue(TThongtinRavien.Columns.IdKhoaRvien, value);
			}
		}

		// Token: 0x17001306 RID: 4870
		// (get) Token: 0x06003A86 RID: 14982 RVA: 0x000E41D4 File Offset: 0x000E23D4
		// (set) Token: 0x06003A87 RID: 14983 RVA: 0x000E41F1 File Offset: 0x000E23F1
		[XmlAttribute("IdKhoaNtru")]
		[Bindable(true)]
		public int? IdKhoaNtru
		{
			get
			{
				return base.GetColumnValue<int?>(TThongtinRavien.Columns.IdKhoaNtru);
			}
			set
			{
				base.SetColumnValue(TThongtinRavien.Columns.IdKhoaNtru, value);
			}
		}

		// Token: 0x17001307 RID: 4871
		// (get) Token: 0x06003A88 RID: 14984 RVA: 0x000E4208 File Offset: 0x000E2408
		// (set) Token: 0x06003A89 RID: 14985 RVA: 0x000E4225 File Offset: 0x000E2425
		[XmlAttribute("TrangThai")]
		[Bindable(true)]
		public int? TrangThai
		{
			get
			{
				return base.GetColumnValue<int?>(TThongtinRavien.Columns.TrangThai);
			}
			set
			{
				base.SetColumnValue(TThongtinRavien.Columns.TrangThai, value);
			}
		}

		// Token: 0x17001308 RID: 4872
		// (get) Token: 0x06003A8A RID: 14986 RVA: 0x000E423C File Offset: 0x000E243C
		// (set) Token: 0x06003A8B RID: 14987 RVA: 0x000E4259 File Offset: 0x000E2459
		[Bindable(true)]
		[XmlAttribute("ChanDoan")]
		public string ChanDoan
		{
			get
			{
				return base.GetColumnValue<string>(TThongtinRavien.Columns.ChanDoan);
			}
			set
			{
				base.SetColumnValue(TThongtinRavien.Columns.ChanDoan, value);
			}
		}

		// Token: 0x17001309 RID: 4873
		// (get) Token: 0x06003A8C RID: 14988 RVA: 0x000E426C File Offset: 0x000E246C
		// (set) Token: 0x06003A8D RID: 14989 RVA: 0x000E4289 File Offset: 0x000E2489
		[XmlAttribute("CachDtri")]
		[Bindable(true)]
		public string CachDtri
		{
			get
			{
				return base.GetColumnValue<string>(TThongtinRavien.Columns.CachDtri);
			}
			set
			{
				base.SetColumnValue(TThongtinRavien.Columns.CachDtri, value);
			}
		}

		// Token: 0x1700130A RID: 4874
		// (get) Token: 0x06003A8E RID: 14990 RVA: 0x000E429C File Offset: 0x000E249C
		// (set) Token: 0x06003A8F RID: 14991 RVA: 0x000E42B9 File Offset: 0x000E24B9
		[Bindable(true)]
		[XmlAttribute("TtrangBnhanRvien")]
		public string TtrangBnhanRvien
		{
			get
			{
				return base.GetColumnValue<string>(TThongtinRavien.Columns.TtrangBnhanRvien);
			}
			set
			{
				base.SetColumnValue(TThongtinRavien.Columns.TtrangBnhanRvien, value);
			}
		}

		// Token: 0x1700130B RID: 4875
		// (get) Token: 0x06003A90 RID: 14992 RVA: 0x000E42CC File Offset: 0x000E24CC
		// (set) Token: 0x06003A91 RID: 14993 RVA: 0x000E42E9 File Offset: 0x000E24E9
		[XmlAttribute("YkienDnghi")]
		[Bindable(true)]
		public string YkienDnghi
		{
			get
			{
				return base.GetColumnValue<string>(TThongtinRavien.Columns.YkienDnghi);
			}
			set
			{
				base.SetColumnValue(TThongtinRavien.Columns.YkienDnghi, value);
			}
		}

		// Token: 0x1700130C RID: 4876
		// (get) Token: 0x06003A92 RID: 14994 RVA: 0x000E42FC File Offset: 0x000E24FC
		// (set) Token: 0x06003A93 RID: 14995 RVA: 0x000E4319 File Offset: 0x000E2519
		[Bindable(true)]
		[XmlAttribute("NxetBvien")]
		public string NxetBvien
		{
			get
			{
				return base.GetColumnValue<string>(TThongtinRavien.Columns.NxetBvien);
			}
			set
			{
				base.SetColumnValue(TThongtinRavien.Columns.NxetBvien, value);
			}
		}

		// Token: 0x1700130D RID: 4877
		// (get) Token: 0x06003A94 RID: 14996 RVA: 0x000E432C File Offset: 0x000E252C
		// (set) Token: 0x06003A95 RID: 14997 RVA: 0x000E4349 File Offset: 0x000E2549
		[Bindable(true)]
		[XmlAttribute("NgayRaVien")]
		public DateTime NgayRaVien
		{
			get
			{
				return base.GetColumnValue<DateTime>(TThongtinRavien.Columns.NgayRaVien);
			}
			set
			{
				base.SetColumnValue(TThongtinRavien.Columns.NgayRaVien, value);
			}
		}

		// Token: 0x1700130E RID: 4878
		// (get) Token: 0x06003A96 RID: 14998 RVA: 0x000E4360 File Offset: 0x000E2560
		// (set) Token: 0x06003A97 RID: 14999 RVA: 0x000E437D File Offset: 0x000E257D
		[Bindable(true)]
		[XmlAttribute("NguoiTao")]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(TThongtinRavien.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(TThongtinRavien.Columns.NguoiTao, value);
			}
		}

		// Token: 0x1700130F RID: 4879
		// (get) Token: 0x06003A98 RID: 15000 RVA: 0x000E4390 File Offset: 0x000E2590
		// (set) Token: 0x06003A99 RID: 15001 RVA: 0x000E43AD File Offset: 0x000E25AD
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
		public DateTime NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime>(TThongtinRavien.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(TThongtinRavien.Columns.NgayTao, value);
			}
		}

		// Token: 0x17001310 RID: 4880
		// (get) Token: 0x06003A9A RID: 15002 RVA: 0x000E43C4 File Offset: 0x000E25C4
		// (set) Token: 0x06003A9B RID: 15003 RVA: 0x000E43E1 File Offset: 0x000E25E1
		[Bindable(true)]
		[XmlAttribute("MaBenh")]
		public string MaBenh
		{
			get
			{
				return base.GetColumnValue<string>(TThongtinRavien.Columns.MaBenh);
			}
			set
			{
				base.SetColumnValue(TThongtinRavien.Columns.MaBenh, value);
			}
		}

		// Token: 0x17001311 RID: 4881
		// (get) Token: 0x06003A9C RID: 15004 RVA: 0x000E43F4 File Offset: 0x000E25F4
		// (set) Token: 0x06003A9D RID: 15005 RVA: 0x000E4411 File Offset: 0x000E2611
		[XmlAttribute("NgaySua")]
		[Bindable(true)]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(TThongtinRavien.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(TThongtinRavien.Columns.NgaySua, value);
			}
		}

		// Token: 0x17001312 RID: 4882
		// (get) Token: 0x06003A9E RID: 15006 RVA: 0x000E4428 File Offset: 0x000E2628
		// (set) Token: 0x06003A9F RID: 15007 RVA: 0x000E4445 File Offset: 0x000E2645
		[XmlAttribute("NguoiSua")]
		[Bindable(true)]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(TThongtinRavien.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(TThongtinRavien.Columns.NguoiSua, value);
			}
		}

		// Token: 0x17001313 RID: 4883
		// (get) Token: 0x06003AA0 RID: 15008 RVA: 0x000E4458 File Offset: 0x000E2658
		// (set) Token: 0x06003AA1 RID: 15009 RVA: 0x000E4475 File Offset: 0x000E2675
		[Bindable(true)]
		[XmlAttribute("NgayKetthuc")]
		public DateTime? NgayKetthuc
		{
			get
			{
				return base.GetColumnValue<DateTime?>(TThongtinRavien.Columns.NgayKetthuc);
			}
			set
			{
				base.SetColumnValue(TThongtinRavien.Columns.NgayKetthuc, value);
			}
		}

		// Token: 0x17001314 RID: 4884
		// (get) Token: 0x06003AA2 RID: 15010 RVA: 0x000E448C File Offset: 0x000E268C
		// (set) Token: 0x06003AA3 RID: 15011 RVA: 0x000E44A9 File Offset: 0x000E26A9
		[XmlAttribute("NguoiKetthuc")]
		[Bindable(true)]
		public string NguoiKetthuc
		{
			get
			{
				return base.GetColumnValue<string>(TThongtinRavien.Columns.NguoiKetthuc);
			}
			set
			{
				base.SetColumnValue(TThongtinRavien.Columns.NguoiKetthuc, value);
			}
		}

		// Token: 0x17001315 RID: 4885
		// (get) Token: 0x06003AA4 RID: 15012 RVA: 0x000E44BC File Offset: 0x000E26BC
		// (set) Token: 0x06003AA5 RID: 15013 RVA: 0x000E44D9 File Offset: 0x000E26D9
		[Bindable(true)]
		[XmlAttribute("LoiDanThaythuoc")]
		public string LoiDanThaythuoc
		{
			get
			{
				return base.GetColumnValue<string>(TThongtinRavien.Columns.LoiDanThaythuoc);
			}
			set
			{
				base.SetColumnValue(TThongtinRavien.Columns.LoiDanThaythuoc, value);
			}
		}

		// Token: 0x17001316 RID: 4886
		// (get) Token: 0x06003AA6 RID: 15014 RVA: 0x000E44EC File Offset: 0x000E26EC
		// (set) Token: 0x06003AA7 RID: 15015 RVA: 0x000E4509 File Offset: 0x000E2709
		[XmlAttribute("MaYte")]
		[Bindable(true)]
		public string MaYte
		{
			get
			{
				return base.GetColumnValue<string>(TThongtinRavien.Columns.MaYte);
			}
			set
			{
				base.SetColumnValue(TThongtinRavien.Columns.MaYte, value);
			}
		}

		// Token: 0x17001317 RID: 4887
		// (get) Token: 0x06003AA8 RID: 15016 RVA: 0x000E451C File Offset: 0x000E271C
		// (set) Token: 0x06003AA9 RID: 15017 RVA: 0x000E4539 File Offset: 0x000E2739
		[Bindable(true)]
		[XmlAttribute("SoLuuTru")]
		public string SoLuuTru
		{
			get
			{
				return base.GetColumnValue<string>(TThongtinRavien.Columns.SoLuuTru);
			}
			set
			{
				base.SetColumnValue(TThongtinRavien.Columns.SoLuuTru, value);
			}
		}

		// Token: 0x17001318 RID: 4888
		// (get) Token: 0x06003AAA RID: 15018 RVA: 0x000E454C File Offset: 0x000E274C
		// (set) Token: 0x06003AAB RID: 15019 RVA: 0x000E4569 File Offset: 0x000E2769
		[XmlAttribute("ChoPhepTtoan")]
		[Bindable(true)]
		public int? ChoPhepTtoan
		{
			get
			{
				return base.GetColumnValue<int?>(TThongtinRavien.Columns.ChoPhepTtoan);
			}
			set
			{
				base.SetColumnValue(TThongtinRavien.Columns.ChoPhepTtoan, value);
			}
		}

		// Token: 0x17001319 RID: 4889
		// (get) Token: 0x06003AAC RID: 15020 RVA: 0x000E4580 File Offset: 0x000E2780
		// (set) Token: 0x06003AAD RID: 15021 RVA: 0x000E459D File Offset: 0x000E279D
		[Bindable(true)]
		[XmlAttribute("BenhKemTheo")]
		public string BenhKemTheo
		{
			get
			{
				return base.GetColumnValue<string>(TThongtinRavien.Columns.BenhKemTheo);
			}
			set
			{
				base.SetColumnValue(TThongtinRavien.Columns.BenhKemTheo, value);
			}
		}

		// Token: 0x1700131A RID: 4890
		// (get) Token: 0x06003AAE RID: 15022 RVA: 0x000E45B0 File Offset: 0x000E27B0
		// (set) Token: 0x06003AAF RID: 15023 RVA: 0x000E45CD File Offset: 0x000E27CD
		[XmlAttribute("IdKetQuaDtri")]
		[Bindable(true)]
		public short? IdKetQuaDtri
		{
			get
			{
				return base.GetColumnValue<short?>(TThongtinRavien.Columns.IdKetQuaDtri);
			}
			set
			{
				base.SetColumnValue(TThongtinRavien.Columns.IdKetQuaDtri, value);
			}
		}

		// Token: 0x1700131B RID: 4891
		// (get) Token: 0x06003AB0 RID: 15024 RVA: 0x000E45E4 File Offset: 0x000E27E4
		// (set) Token: 0x06003AB1 RID: 15025 RVA: 0x000E4601 File Offset: 0x000E2801
		[XmlAttribute("IdKieuCvien")]
		[Bindable(true)]
		public short? IdKieuCvien
		{
			get
			{
				return base.GetColumnValue<short?>(TThongtinRavien.Columns.IdKieuCvien);
			}
			set
			{
				base.SetColumnValue(TThongtinRavien.Columns.IdKieuCvien, value);
			}
		}

		// Token: 0x1700131C RID: 4892
		// (get) Token: 0x06003AB2 RID: 15026 RVA: 0x000E4618 File Offset: 0x000E2818
		// (set) Token: 0x06003AB3 RID: 15027 RVA: 0x000E4635 File Offset: 0x000E2835
		[Bindable(true)]
		[XmlAttribute("IdNoiBvienCden")]
		public int? IdNoiBvienCden
		{
			get
			{
				return base.GetColumnValue<int?>(TThongtinRavien.Columns.IdNoiBvienCden);
			}
			set
			{
				base.SetColumnValue(TThongtinRavien.Columns.IdNoiBvienCden, value);
			}
		}

		// Token: 0x1700131D RID: 4893
		// (get) Token: 0x06003AB4 RID: 15028 RVA: 0x000E464C File Offset: 0x000E284C
		// (set) Token: 0x06003AB5 RID: 15029 RVA: 0x000E4669 File Offset: 0x000E2869
		[Bindable(true)]
		[XmlAttribute("ChuyenVien")]
		public byte ChuyenVien
		{
			get
			{
				return base.GetColumnValue<byte>(TThongtinRavien.Columns.ChuyenVien);
			}
			set
			{
				base.SetColumnValue(TThongtinRavien.Columns.ChuyenVien, value);
			}
		}

		// Token: 0x1700131E RID: 4894
		// (get) Token: 0x06003AB6 RID: 15030 RVA: 0x000E4680 File Offset: 0x000E2880
		// (set) Token: 0x06003AB7 RID: 15031 RVA: 0x000E469D File Offset: 0x000E289D
		[Bindable(true)]
		[XmlAttribute("MbenhPhu")]
		public string MbenhPhu
		{
			get
			{
				return base.GetColumnValue<string>(TThongtinRavien.Columns.MbenhPhu);
			}
			set
			{
				base.SetColumnValue(TThongtinRavien.Columns.MbenhPhu, value);
			}
		}

		// Token: 0x1700131F RID: 4895
		// (get) Token: 0x06003AB8 RID: 15032 RVA: 0x000E46B0 File Offset: 0x000E28B0
		// (set) Token: 0x06003AB9 RID: 15033 RVA: 0x000E46CD File Offset: 0x000E28CD
		[XmlAttribute("ChanDoanPhu")]
		[Bindable(true)]
		public string ChanDoanPhu
		{
			get
			{
				return base.GetColumnValue<string>(TThongtinRavien.Columns.ChanDoanPhu);
			}
			set
			{
				base.SetColumnValue(TThongtinRavien.Columns.ChanDoanPhu, value);
			}
		}

		// Token: 0x17001320 RID: 4896
		// (get) Token: 0x06003ABA RID: 15034 RVA: 0x000E46E0 File Offset: 0x000E28E0
		// (set) Token: 0x06003ABB RID: 15035 RVA: 0x000E46FD File Offset: 0x000E28FD
		[XmlAttribute("MbenhBchung")]
		[Bindable(true)]
		public string MbenhBchung
		{
			get
			{
				return base.GetColumnValue<string>(TThongtinRavien.Columns.MbenhBchung);
			}
			set
			{
				base.SetColumnValue(TThongtinRavien.Columns.MbenhBchung, value);
			}
		}

		// Token: 0x17001321 RID: 4897
		// (get) Token: 0x06003ABC RID: 15036 RVA: 0x000E4710 File Offset: 0x000E2910
		// (set) Token: 0x06003ABD RID: 15037 RVA: 0x000E472D File Offset: 0x000E292D
		[Bindable(true)]
		[XmlAttribute("ChanDoanBchung")]
		public string ChanDoanBchung
		{
			get
			{
				return base.GetColumnValue<string>(TThongtinRavien.Columns.ChanDoanBchung);
			}
			set
			{
				base.SetColumnValue(TThongtinRavien.Columns.ChanDoanBchung, value);
			}
		}

		// Token: 0x17001322 RID: 4898
		// (get) Token: 0x06003ABE RID: 15038 RVA: 0x000E4740 File Offset: 0x000E2940
		// (set) Token: 0x06003ABF RID: 15039 RVA: 0x000E475D File Offset: 0x000E295D
		[XmlAttribute("MbenhNnhan")]
		[Bindable(true)]
		public string MbenhNnhan
		{
			get
			{
				return base.GetColumnValue<string>(TThongtinRavien.Columns.MbenhNnhan);
			}
			set
			{
				base.SetColumnValue(TThongtinRavien.Columns.MbenhNnhan, value);
			}
		}

		// Token: 0x17001323 RID: 4899
		// (get) Token: 0x06003AC0 RID: 15040 RVA: 0x000E4770 File Offset: 0x000E2970
		// (set) Token: 0x06003AC1 RID: 15041 RVA: 0x000E478D File Offset: 0x000E298D
		[Bindable(true)]
		[XmlAttribute("ChanDoanNnhan")]
		public string ChanDoanNnhan
		{
			get
			{
				return base.GetColumnValue<string>(TThongtinRavien.Columns.ChanDoanNnhan);
			}
			set
			{
				base.SetColumnValue(TThongtinRavien.Columns.ChanDoanNnhan, value);
			}
		}

		// Token: 0x17001324 RID: 4900
		// (get) Token: 0x06003AC2 RID: 15042 RVA: 0x000E47A0 File Offset: 0x000E29A0
		// (set) Token: 0x06003AC3 RID: 15043 RVA: 0x000E47BD File Offset: 0x000E29BD
		[Bindable(true)]
		[XmlAttribute("MbenhGphau")]
		public string MbenhGphau
		{
			get
			{
				return base.GetColumnValue<string>(TThongtinRavien.Columns.MbenhGphau);
			}
			set
			{
				base.SetColumnValue(TThongtinRavien.Columns.MbenhGphau, value);
			}
		}

		// Token: 0x17001325 RID: 4901
		// (get) Token: 0x06003AC4 RID: 15044 RVA: 0x000E47D0 File Offset: 0x000E29D0
		// (set) Token: 0x06003AC5 RID: 15045 RVA: 0x000E47ED File Offset: 0x000E29ED
		[Bindable(true)]
		[XmlAttribute("ChanDoanGphau")]
		public string ChanDoanGphau
		{
			get
			{
				return base.GetColumnValue<string>(TThongtinRavien.Columns.ChanDoanGphau);
			}
			set
			{
				base.SetColumnValue(TThongtinRavien.Columns.ChanDoanGphau, value);
			}
		}

		// Token: 0x17001326 RID: 4902
		// (get) Token: 0x06003AC6 RID: 15046 RVA: 0x000E4800 File Offset: 0x000E2A00
		// (set) Token: 0x06003AC7 RID: 15047 RVA: 0x000E481D File Offset: 0x000E2A1D
		[XmlAttribute("PhopTthaiLsang")]
		[Bindable(true)]
		public byte PhopTthaiLsang
		{
			get
			{
				return base.GetColumnValue<byte>(TThongtinRavien.Columns.PhopTthaiLsang);
			}
			set
			{
				base.SetColumnValue(TThongtinRavien.Columns.PhopTthaiLsang, value);
			}
		}

		// Token: 0x17001327 RID: 4903
		// (get) Token: 0x06003AC8 RID: 15048 RVA: 0x000E4834 File Offset: 0x000E2A34
		// (set) Token: 0x06003AC9 RID: 15049 RVA: 0x000E4851 File Offset: 0x000E2A51
		[XmlAttribute("DaIn")]
		[Bindable(true)]
		public byte? DaIn
		{
			get
			{
				return base.GetColumnValue<byte?>(TThongtinRavien.Columns.DaIn);
			}
			set
			{
				base.SetColumnValue(TThongtinRavien.Columns.DaIn, value);
			}
		}

		// Token: 0x17001328 RID: 4904
		// (get) Token: 0x06003ACA RID: 15050 RVA: 0x000E4868 File Offset: 0x000E2A68
		// (set) Token: 0x06003ACB RID: 15051 RVA: 0x000E4885 File Offset: 0x000E2A85
		[Bindable(true)]
		[XmlAttribute("NgayCapGiayRvien")]
		public DateTime? NgayCapGiayRvien
		{
			get
			{
				return base.GetColumnValue<DateTime?>(TThongtinRavien.Columns.NgayCapGiayRvien);
			}
			set
			{
				base.SetColumnValue(TThongtinRavien.Columns.NgayCapGiayRvien, value);
			}
		}

		// Token: 0x17001329 RID: 4905
		// (get) Token: 0x06003ACC RID: 15052 RVA: 0x000E489C File Offset: 0x000E2A9C
		// (set) Token: 0x06003ACD RID: 15053 RVA: 0x000E48B9 File Offset: 0x000E2AB9
		[XmlAttribute("NgayTronVien")]
		[Bindable(true)]
		public DateTime? NgayTronVien
		{
			get
			{
				return base.GetColumnValue<DateTime?>(TThongtinRavien.Columns.NgayTronVien);
			}
			set
			{
				base.SetColumnValue(TThongtinRavien.Columns.NgayTronVien, value);
			}
		}

		// Token: 0x1700132A RID: 4906
		// (get) Token: 0x06003ACE RID: 15054 RVA: 0x000E48D0 File Offset: 0x000E2AD0
		// (set) Token: 0x06003ACF RID: 15055 RVA: 0x000E48ED File Offset: 0x000E2AED
		[Bindable(true)]
		[XmlAttribute("LyDoTronVien")]
		public string LyDoTronVien
		{
			get
			{
				return base.GetColumnValue<string>(TThongtinRavien.Columns.LyDoTronVien);
			}
			set
			{
				base.SetColumnValue(TThongtinRavien.Columns.LyDoTronVien, value);
			}
		}

		// Token: 0x1700132B RID: 4907
		// (get) Token: 0x06003AD0 RID: 15056 RVA: 0x000E4900 File Offset: 0x000E2B00
		// (set) Token: 0x06003AD1 RID: 15057 RVA: 0x000E491D File Offset: 0x000E2B1D
		[Bindable(true)]
		[XmlAttribute("IdNguoiXacNhanTronVien")]
		public short? IdNguoiXacNhanTronVien
		{
			get
			{
				return base.GetColumnValue<short?>(TThongtinRavien.Columns.IdNguoiXacNhanTronVien);
			}
			set
			{
				base.SetColumnValue(TThongtinRavien.Columns.IdNguoiXacNhanTronVien, value);
			}
		}

		// Token: 0x1700132C RID: 4908
		// (get) Token: 0x06003AD2 RID: 15058 RVA: 0x000E4934 File Offset: 0x000E2B34
		// (set) Token: 0x06003AD3 RID: 15059 RVA: 0x000E4951 File Offset: 0x000E2B51
		[XmlAttribute("IdTtrangRavien")]
		[Bindable(true)]
		public short? IdTtrangRavien
		{
			get
			{
				return base.GetColumnValue<short?>(TThongtinRavien.Columns.IdTtrangRavien);
			}
			set
			{
				base.SetColumnValue(TThongtinRavien.Columns.IdTtrangRavien, value);
			}
		}

		// Token: 0x1700132D RID: 4909
		// (get) Token: 0x06003AD4 RID: 15060 RVA: 0x000E4968 File Offset: 0x000E2B68
		// (set) Token: 0x06003AD5 RID: 15061 RVA: 0x000E4985 File Offset: 0x000E2B85
		[Bindable(true)]
		[XmlAttribute("NgayRaVienAo")]
		public DateTime? NgayRaVienAo
		{
			get
			{
				return base.GetColumnValue<DateTime?>(TThongtinRavien.Columns.NgayRaVienAo);
			}
			set
			{
				base.SetColumnValue(TThongtinRavien.Columns.NgayRaVienAo, value);
			}
		}

		// Token: 0x06003AD6 RID: 15062 RVA: 0x000E499C File Offset: 0x000E2B9C
		public static void Insert(int? varPatientId, string varPatientCode, string varMaBa, int? varIdKhoaRvien, int? varIdKhoaNtru, int? varTrangThai, string varChanDoan, string varCachDtri, string varTtrangBnhanRvien, string varYkienDnghi, string varNxetBvien, DateTime varNgayRaVien, string varNguoiTao, DateTime varNgayTao, string varMaBenh, DateTime? varNgaySua, string varNguoiSua, DateTime? varNgayKetthuc, string varNguoiKetthuc, string varLoiDanThaythuoc, string varMaYte, string varSoLuuTru, int? varChoPhepTtoan, string varBenhKemTheo, short? varIdKetQuaDtri, short? varIdKieuCvien, int? varIdNoiBvienCden, byte varChuyenVien, string varMbenhPhu, string varChanDoanPhu, string varMbenhBchung, string varChanDoanBchung, string varMbenhNnhan, string varChanDoanNnhan, string varMbenhGphau, string varChanDoanGphau, byte varPhopTthaiLsang, byte? varDaIn, DateTime? varNgayCapGiayRvien, DateTime? varNgayTronVien, string varLyDoTronVien, short? varIdNguoiXacNhanTronVien, short? varIdTtrangRavien, DateTime? varNgayRaVienAo)
		{
			TThongtinRavien tthongtinRavien = new TThongtinRavien();
			tthongtinRavien.PatientId = varPatientId;
			tthongtinRavien.PatientCode = varPatientCode;
			tthongtinRavien.MaBa = varMaBa;
			tthongtinRavien.IdKhoaRvien = varIdKhoaRvien;
			tthongtinRavien.IdKhoaNtru = varIdKhoaNtru;
			tthongtinRavien.TrangThai = varTrangThai;
			tthongtinRavien.ChanDoan = varChanDoan;
			tthongtinRavien.CachDtri = varCachDtri;
			tthongtinRavien.TtrangBnhanRvien = varTtrangBnhanRvien;
			tthongtinRavien.YkienDnghi = varYkienDnghi;
			tthongtinRavien.NxetBvien = varNxetBvien;
			tthongtinRavien.NgayRaVien = varNgayRaVien;
			tthongtinRavien.NguoiTao = varNguoiTao;
			tthongtinRavien.NgayTao = varNgayTao;
			tthongtinRavien.MaBenh = varMaBenh;
			tthongtinRavien.NgaySua = varNgaySua;
			tthongtinRavien.NguoiSua = varNguoiSua;
			tthongtinRavien.NgayKetthuc = varNgayKetthuc;
			tthongtinRavien.NguoiKetthuc = varNguoiKetthuc;
			tthongtinRavien.LoiDanThaythuoc = varLoiDanThaythuoc;
			tthongtinRavien.MaYte = varMaYte;
			tthongtinRavien.SoLuuTru = varSoLuuTru;
			tthongtinRavien.ChoPhepTtoan = varChoPhepTtoan;
			tthongtinRavien.BenhKemTheo = varBenhKemTheo;
			tthongtinRavien.IdKetQuaDtri = varIdKetQuaDtri;
			tthongtinRavien.IdKieuCvien = varIdKieuCvien;
			tthongtinRavien.IdNoiBvienCden = varIdNoiBvienCden;
			tthongtinRavien.ChuyenVien = varChuyenVien;
			tthongtinRavien.MbenhPhu = varMbenhPhu;
			tthongtinRavien.ChanDoanPhu = varChanDoanPhu;
			tthongtinRavien.MbenhBchung = varMbenhBchung;
			tthongtinRavien.ChanDoanBchung = varChanDoanBchung;
			tthongtinRavien.MbenhNnhan = varMbenhNnhan;
			tthongtinRavien.ChanDoanNnhan = varChanDoanNnhan;
			tthongtinRavien.MbenhGphau = varMbenhGphau;
			tthongtinRavien.ChanDoanGphau = varChanDoanGphau;
			tthongtinRavien.PhopTthaiLsang = varPhopTthaiLsang;
			tthongtinRavien.DaIn = varDaIn;
			tthongtinRavien.NgayCapGiayRvien = varNgayCapGiayRvien;
			tthongtinRavien.NgayTronVien = varNgayTronVien;
			tthongtinRavien.LyDoTronVien = varLyDoTronVien;
			tthongtinRavien.IdNguoiXacNhanTronVien = varIdNguoiXacNhanTronVien;
			tthongtinRavien.IdTtrangRavien = varIdTtrangRavien;
			tthongtinRavien.NgayRaVienAo = varNgayRaVienAo;
			if (HttpContext.Current != null)
			{
				tthongtinRavien.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tthongtinRavien.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06003AD7 RID: 15063 RVA: 0x000E4B78 File Offset: 0x000E2D78
		public static void Update(int varSoPhieuRavien, int? varPatientId, string varPatientCode, string varMaBa, int? varIdKhoaRvien, int? varIdKhoaNtru, int? varTrangThai, string varChanDoan, string varCachDtri, string varTtrangBnhanRvien, string varYkienDnghi, string varNxetBvien, DateTime varNgayRaVien, string varNguoiTao, DateTime varNgayTao, string varMaBenh, DateTime? varNgaySua, string varNguoiSua, DateTime? varNgayKetthuc, string varNguoiKetthuc, string varLoiDanThaythuoc, string varMaYte, string varSoLuuTru, int? varChoPhepTtoan, string varBenhKemTheo, short? varIdKetQuaDtri, short? varIdKieuCvien, int? varIdNoiBvienCden, byte varChuyenVien, string varMbenhPhu, string varChanDoanPhu, string varMbenhBchung, string varChanDoanBchung, string varMbenhNnhan, string varChanDoanNnhan, string varMbenhGphau, string varChanDoanGphau, byte varPhopTthaiLsang, byte? varDaIn, DateTime? varNgayCapGiayRvien, DateTime? varNgayTronVien, string varLyDoTronVien, short? varIdNguoiXacNhanTronVien, short? varIdTtrangRavien, DateTime? varNgayRaVienAo)
		{
			TThongtinRavien tthongtinRavien = new TThongtinRavien();
			tthongtinRavien.SoPhieuRavien = varSoPhieuRavien;
			tthongtinRavien.PatientId = varPatientId;
			tthongtinRavien.PatientCode = varPatientCode;
			tthongtinRavien.MaBa = varMaBa;
			tthongtinRavien.IdKhoaRvien = varIdKhoaRvien;
			tthongtinRavien.IdKhoaNtru = varIdKhoaNtru;
			tthongtinRavien.TrangThai = varTrangThai;
			tthongtinRavien.ChanDoan = varChanDoan;
			tthongtinRavien.CachDtri = varCachDtri;
			tthongtinRavien.TtrangBnhanRvien = varTtrangBnhanRvien;
			tthongtinRavien.YkienDnghi = varYkienDnghi;
			tthongtinRavien.NxetBvien = varNxetBvien;
			tthongtinRavien.NgayRaVien = varNgayRaVien;
			tthongtinRavien.NguoiTao = varNguoiTao;
			tthongtinRavien.NgayTao = varNgayTao;
			tthongtinRavien.MaBenh = varMaBenh;
			tthongtinRavien.NgaySua = varNgaySua;
			tthongtinRavien.NguoiSua = varNguoiSua;
			tthongtinRavien.NgayKetthuc = varNgayKetthuc;
			tthongtinRavien.NguoiKetthuc = varNguoiKetthuc;
			tthongtinRavien.LoiDanThaythuoc = varLoiDanThaythuoc;
			tthongtinRavien.MaYte = varMaYte;
			tthongtinRavien.SoLuuTru = varSoLuuTru;
			tthongtinRavien.ChoPhepTtoan = varChoPhepTtoan;
			tthongtinRavien.BenhKemTheo = varBenhKemTheo;
			tthongtinRavien.IdKetQuaDtri = varIdKetQuaDtri;
			tthongtinRavien.IdKieuCvien = varIdKieuCvien;
			tthongtinRavien.IdNoiBvienCden = varIdNoiBvienCden;
			tthongtinRavien.ChuyenVien = varChuyenVien;
			tthongtinRavien.MbenhPhu = varMbenhPhu;
			tthongtinRavien.ChanDoanPhu = varChanDoanPhu;
			tthongtinRavien.MbenhBchung = varMbenhBchung;
			tthongtinRavien.ChanDoanBchung = varChanDoanBchung;
			tthongtinRavien.MbenhNnhan = varMbenhNnhan;
			tthongtinRavien.ChanDoanNnhan = varChanDoanNnhan;
			tthongtinRavien.MbenhGphau = varMbenhGphau;
			tthongtinRavien.ChanDoanGphau = varChanDoanGphau;
			tthongtinRavien.PhopTthaiLsang = varPhopTthaiLsang;
			tthongtinRavien.DaIn = varDaIn;
			tthongtinRavien.NgayCapGiayRvien = varNgayCapGiayRvien;
			tthongtinRavien.NgayTronVien = varNgayTronVien;
			tthongtinRavien.LyDoTronVien = varLyDoTronVien;
			tthongtinRavien.IdNguoiXacNhanTronVien = varIdNguoiXacNhanTronVien;
			tthongtinRavien.IdTtrangRavien = varIdTtrangRavien;
			tthongtinRavien.NgayRaVienAo = varNgayRaVienAo;
			tthongtinRavien.IsNew = false;
			if (HttpContext.Current != null)
			{
				tthongtinRavien.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tthongtinRavien.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x1700132E RID: 4910
		// (get) Token: 0x06003AD8 RID: 15064 RVA: 0x000E4D64 File Offset: 0x000E2F64
		public static TableSchema.TableColumn SoPhieuRavienColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[0];
			}
		}

		// Token: 0x1700132F RID: 4911
		// (get) Token: 0x06003AD9 RID: 15065 RVA: 0x000E4D88 File Offset: 0x000E2F88
		public static TableSchema.TableColumn PatientIdColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[1];
			}
		}

		// Token: 0x17001330 RID: 4912
		// (get) Token: 0x06003ADA RID: 15066 RVA: 0x000E4DAC File Offset: 0x000E2FAC
		public static TableSchema.TableColumn PatientCodeColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[2];
			}
		}

		// Token: 0x17001331 RID: 4913
		// (get) Token: 0x06003ADB RID: 15067 RVA: 0x000E4DD0 File Offset: 0x000E2FD0
		public static TableSchema.TableColumn MaBaColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[3];
			}
		}

		// Token: 0x17001332 RID: 4914
		// (get) Token: 0x06003ADC RID: 15068 RVA: 0x000E4DF4 File Offset: 0x000E2FF4
		public static TableSchema.TableColumn IdKhoaRvienColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[4];
			}
		}

		// Token: 0x17001333 RID: 4915
		// (get) Token: 0x06003ADD RID: 15069 RVA: 0x000E4E18 File Offset: 0x000E3018
		public static TableSchema.TableColumn IdKhoaNtruColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[5];
			}
		}

		// Token: 0x17001334 RID: 4916
		// (get) Token: 0x06003ADE RID: 15070 RVA: 0x000E4E3C File Offset: 0x000E303C
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[6];
			}
		}

		// Token: 0x17001335 RID: 4917
		// (get) Token: 0x06003ADF RID: 15071 RVA: 0x000E4E60 File Offset: 0x000E3060
		public static TableSchema.TableColumn ChanDoanColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[7];
			}
		}

		// Token: 0x17001336 RID: 4918
		// (get) Token: 0x06003AE0 RID: 15072 RVA: 0x000E4E84 File Offset: 0x000E3084
		public static TableSchema.TableColumn CachDtriColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[8];
			}
		}

		// Token: 0x17001337 RID: 4919
		// (get) Token: 0x06003AE1 RID: 15073 RVA: 0x000E4EA8 File Offset: 0x000E30A8
		public static TableSchema.TableColumn TtrangBnhanRvienColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[9];
			}
		}

		// Token: 0x17001338 RID: 4920
		// (get) Token: 0x06003AE2 RID: 15074 RVA: 0x000E4ECC File Offset: 0x000E30CC
		public static TableSchema.TableColumn YkienDnghiColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[10];
			}
		}

		// Token: 0x17001339 RID: 4921
		// (get) Token: 0x06003AE3 RID: 15075 RVA: 0x000E4EF0 File Offset: 0x000E30F0
		public static TableSchema.TableColumn NxetBvienColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[11];
			}
		}

		// Token: 0x1700133A RID: 4922
		// (get) Token: 0x06003AE4 RID: 15076 RVA: 0x000E4F14 File Offset: 0x000E3114
		public static TableSchema.TableColumn NgayRaVienColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[12];
			}
		}

		// Token: 0x1700133B RID: 4923
		// (get) Token: 0x06003AE5 RID: 15077 RVA: 0x000E4F38 File Offset: 0x000E3138
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[13];
			}
		}

		// Token: 0x1700133C RID: 4924
		// (get) Token: 0x06003AE6 RID: 15078 RVA: 0x000E4F5C File Offset: 0x000E315C
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[14];
			}
		}

		// Token: 0x1700133D RID: 4925
		// (get) Token: 0x06003AE7 RID: 15079 RVA: 0x000E4F80 File Offset: 0x000E3180
		public static TableSchema.TableColumn MaBenhColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[15];
			}
		}

		// Token: 0x1700133E RID: 4926
		// (get) Token: 0x06003AE8 RID: 15080 RVA: 0x000E4FA4 File Offset: 0x000E31A4
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[16];
			}
		}

		// Token: 0x1700133F RID: 4927
		// (get) Token: 0x06003AE9 RID: 15081 RVA: 0x000E4FC8 File Offset: 0x000E31C8
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[17];
			}
		}

		// Token: 0x17001340 RID: 4928
		// (get) Token: 0x06003AEA RID: 15082 RVA: 0x000E4FEC File Offset: 0x000E31EC
		public static TableSchema.TableColumn NgayKetthucColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[18];
			}
		}

		// Token: 0x17001341 RID: 4929
		// (get) Token: 0x06003AEB RID: 15083 RVA: 0x000E5010 File Offset: 0x000E3210
		public static TableSchema.TableColumn NguoiKetthucColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[19];
			}
		}

		// Token: 0x17001342 RID: 4930
		// (get) Token: 0x06003AEC RID: 15084 RVA: 0x000E5034 File Offset: 0x000E3234
		public static TableSchema.TableColumn LoiDanThaythuocColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[20];
			}
		}

		// Token: 0x17001343 RID: 4931
		// (get) Token: 0x06003AED RID: 15085 RVA: 0x000E5058 File Offset: 0x000E3258
		public static TableSchema.TableColumn MaYteColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[21];
			}
		}

		// Token: 0x17001344 RID: 4932
		// (get) Token: 0x06003AEE RID: 15086 RVA: 0x000E507C File Offset: 0x000E327C
		public static TableSchema.TableColumn SoLuuTruColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[22];
			}
		}

		// Token: 0x17001345 RID: 4933
		// (get) Token: 0x06003AEF RID: 15087 RVA: 0x000E50A0 File Offset: 0x000E32A0
		public static TableSchema.TableColumn ChoPhepTtoanColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[23];
			}
		}

		// Token: 0x17001346 RID: 4934
		// (get) Token: 0x06003AF0 RID: 15088 RVA: 0x000E50C4 File Offset: 0x000E32C4
		public static TableSchema.TableColumn BenhKemTheoColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[24];
			}
		}

		// Token: 0x17001347 RID: 4935
		// (get) Token: 0x06003AF1 RID: 15089 RVA: 0x000E50E8 File Offset: 0x000E32E8
		public static TableSchema.TableColumn IdKetQuaDtriColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[25];
			}
		}

		// Token: 0x17001348 RID: 4936
		// (get) Token: 0x06003AF2 RID: 15090 RVA: 0x000E510C File Offset: 0x000E330C
		public static TableSchema.TableColumn IdKieuCvienColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[26];
			}
		}

		// Token: 0x17001349 RID: 4937
		// (get) Token: 0x06003AF3 RID: 15091 RVA: 0x000E5130 File Offset: 0x000E3330
		public static TableSchema.TableColumn IdNoiBvienCdenColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[27];
			}
		}

		// Token: 0x1700134A RID: 4938
		// (get) Token: 0x06003AF4 RID: 15092 RVA: 0x000E5154 File Offset: 0x000E3354
		public static TableSchema.TableColumn ChuyenVienColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[28];
			}
		}

		// Token: 0x1700134B RID: 4939
		// (get) Token: 0x06003AF5 RID: 15093 RVA: 0x000E5178 File Offset: 0x000E3378
		public static TableSchema.TableColumn MbenhPhuColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[29];
			}
		}

		// Token: 0x1700134C RID: 4940
		// (get) Token: 0x06003AF6 RID: 15094 RVA: 0x000E519C File Offset: 0x000E339C
		public static TableSchema.TableColumn ChanDoanPhuColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[30];
			}
		}

		// Token: 0x1700134D RID: 4941
		// (get) Token: 0x06003AF7 RID: 15095 RVA: 0x000E51C0 File Offset: 0x000E33C0
		public static TableSchema.TableColumn MbenhBchungColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[31];
			}
		}

		// Token: 0x1700134E RID: 4942
		// (get) Token: 0x06003AF8 RID: 15096 RVA: 0x000E51E4 File Offset: 0x000E33E4
		public static TableSchema.TableColumn ChanDoanBchungColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[32];
			}
		}

		// Token: 0x1700134F RID: 4943
		// (get) Token: 0x06003AF9 RID: 15097 RVA: 0x000E5208 File Offset: 0x000E3408
		public static TableSchema.TableColumn MbenhNnhanColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[33];
			}
		}

		// Token: 0x17001350 RID: 4944
		// (get) Token: 0x06003AFA RID: 15098 RVA: 0x000E522C File Offset: 0x000E342C
		public static TableSchema.TableColumn ChanDoanNnhanColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[34];
			}
		}

		// Token: 0x17001351 RID: 4945
		// (get) Token: 0x06003AFB RID: 15099 RVA: 0x000E5250 File Offset: 0x000E3450
		public static TableSchema.TableColumn MbenhGphauColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[35];
			}
		}

		// Token: 0x17001352 RID: 4946
		// (get) Token: 0x06003AFC RID: 15100 RVA: 0x000E5274 File Offset: 0x000E3474
		public static TableSchema.TableColumn ChanDoanGphauColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[36];
			}
		}

		// Token: 0x17001353 RID: 4947
		// (get) Token: 0x06003AFD RID: 15101 RVA: 0x000E5298 File Offset: 0x000E3498
		public static TableSchema.TableColumn PhopTthaiLsangColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[37];
			}
		}

		// Token: 0x17001354 RID: 4948
		// (get) Token: 0x06003AFE RID: 15102 RVA: 0x000E52BC File Offset: 0x000E34BC
		public static TableSchema.TableColumn DaInColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[38];
			}
		}

		// Token: 0x17001355 RID: 4949
		// (get) Token: 0x06003AFF RID: 15103 RVA: 0x000E52E0 File Offset: 0x000E34E0
		public static TableSchema.TableColumn NgayCapGiayRvienColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[39];
			}
		}

		// Token: 0x17001356 RID: 4950
		// (get) Token: 0x06003B00 RID: 15104 RVA: 0x000E5304 File Offset: 0x000E3504
		public static TableSchema.TableColumn NgayTronVienColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[40];
			}
		}

		// Token: 0x17001357 RID: 4951
		// (get) Token: 0x06003B01 RID: 15105 RVA: 0x000E5328 File Offset: 0x000E3528
		public static TableSchema.TableColumn LyDoTronVienColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[41];
			}
		}

		// Token: 0x17001358 RID: 4952
		// (get) Token: 0x06003B02 RID: 15106 RVA: 0x000E534C File Offset: 0x000E354C
		public static TableSchema.TableColumn IdNguoiXacNhanTronVienColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[42];
			}
		}

		// Token: 0x17001359 RID: 4953
		// (get) Token: 0x06003B03 RID: 15107 RVA: 0x000E5370 File Offset: 0x000E3570
		public static TableSchema.TableColumn IdTtrangRavienColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[43];
			}
		}

		// Token: 0x1700135A RID: 4954
		// (get) Token: 0x06003B04 RID: 15108 RVA: 0x000E5394 File Offset: 0x000E3594
		public static TableSchema.TableColumn NgayRaVienAoColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[44];
			}
		}

		// Token: 0x06003B05 RID: 15109 RVA: 0x000E53B8 File Offset: 0x000E35B8
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06003B06 RID: 15110 RVA: 0x000E53D0 File Offset: 0x000E35D0
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06003B07 RID: 15111 RVA: 0x000E53E8 File Offset: 0x000E35E8
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06003B08 RID: 15112 RVA: 0x000E53F0 File Offset: 0x000E35F0
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003B09 RID: 15113 RVA: 0x000E53F9 File Offset: 0x000E35F9
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003B0A RID: 15114 RVA: 0x000E5402 File Offset: 0x000E3602
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003B0B RID: 15115 RVA: 0x000E540C File Offset: 0x000E360C
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06003B0C RID: 15116 RVA: 0x000E5424 File Offset: 0x000E3624
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06003B0D RID: 15117 RVA: 0x000E543C File Offset: 0x000E363C
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06003B0E RID: 15118 RVA: 0x000E5454 File Offset: 0x000E3654
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06003B0F RID: 15119 RVA: 0x000E546C File Offset: 0x000E366C
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06003B10 RID: 15120 RVA: 0x000E5484 File Offset: 0x000E3684
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06003B11 RID: 15121 RVA: 0x000E549B File Offset: 0x000E369B
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06003B12 RID: 15122 RVA: 0x000E54A3 File Offset: 0x000E36A3
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06003B13 RID: 15123 RVA: 0x000E54AB File Offset: 0x000E36AB
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06003B14 RID: 15124 RVA: 0x000E54B4 File Offset: 0x000E36B4
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06003B15 RID: 15125 RVA: 0x000E54CC File Offset: 0x000E36CC
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06003B16 RID: 15126 RVA: 0x000E54E4 File Offset: 0x000E36E4
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06003B17 RID: 15127 RVA: 0x000E54FC File Offset: 0x000E36FC
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06003B18 RID: 15128 RVA: 0x000E5513 File Offset: 0x000E3713
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06003B19 RID: 15129 RVA: 0x000E5520 File Offset: 0x000E3720
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06003B1A RID: 15130 RVA: 0x000E5538 File Offset: 0x000E3738
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06003B1B RID: 15131 RVA: 0x000E5550 File Offset: 0x000E3750
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06003B1C RID: 15132 RVA: 0x000E5568 File Offset: 0x000E3768
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06003B1D RID: 15133 RVA: 0x000E5580 File Offset: 0x000E3780
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06003B1E RID: 15134 RVA: 0x000E5598 File Offset: 0x000E3798
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06003B1F RID: 15135 RVA: 0x000E55A4 File Offset: 0x000E37A4
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06003B20 RID: 15136 RVA: 0x000E55BB File Offset: 0x000E37BB
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06003B21 RID: 15137 RVA: 0x000E55C4 File Offset: 0x000E37C4
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06003B22 RID: 15138 RVA: 0x000E55D0 File Offset: 0x000E37D0
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06003B23 RID: 15139 RVA: 0x000E55E7 File Offset: 0x000E37E7
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06003B24 RID: 15140 RVA: 0x000E55EF File Offset: 0x000E37EF
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06003B25 RID: 15141 RVA: 0x000E55F7 File Offset: 0x000E37F7
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06003B26 RID: 15142 RVA: 0x000E5600 File Offset: 0x000E3800
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06003B27 RID: 15143 RVA: 0x000E5617 File Offset: 0x000E3817
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06003B28 RID: 15144 RVA: 0x000E5620 File Offset: 0x000E3820
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06003B29 RID: 15145 RVA: 0x000E5637 File Offset: 0x000E3837
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06003B2A RID: 15146 RVA: 0x000E5640 File Offset: 0x000E3840
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06003B2B RID: 15147 RVA: 0x000E5658 File Offset: 0x000E3858
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06003B2C RID: 15148 RVA: 0x000E5670 File Offset: 0x000E3870
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020001F1 RID: 497
		public struct Columns
		{
			// Token: 0x04000A5A RID: 2650
			public static string SoPhieuRavien = "SO_PHIEU_RAVIEN";

			// Token: 0x04000A5B RID: 2651
			public static string PatientId = "Patient_ID";

			// Token: 0x04000A5C RID: 2652
			public static string PatientCode = "Patient_Code";

			// Token: 0x04000A5D RID: 2653
			public static string MaBa = "MA_BA";

			// Token: 0x04000A5E RID: 2654
			public static string IdKhoaRvien = "ID_KHOA_RVIEN";

			// Token: 0x04000A5F RID: 2655
			public static string IdKhoaNtru = "ID_KHOA_NTRU";

			// Token: 0x04000A60 RID: 2656
			public static string TrangThai = "TRANG_THAI";

			// Token: 0x04000A61 RID: 2657
			public static string ChanDoan = "CHAN_DOAN";

			// Token: 0x04000A62 RID: 2658
			public static string CachDtri = "CACH_DTRI";

			// Token: 0x04000A63 RID: 2659
			public static string TtrangBnhanRvien = "TTRANG_BNHAN_RVIEN";

			// Token: 0x04000A64 RID: 2660
			public static string YkienDnghi = "YKIEN_DNGHI";

			// Token: 0x04000A65 RID: 2661
			public static string NxetBvien = "NXET_BVIEN";

			// Token: 0x04000A66 RID: 2662
			public static string NgayRaVien = "NGAY_RA_VIEN";

			// Token: 0x04000A67 RID: 2663
			public static string NguoiTao = "NGUOI_TAO";

			// Token: 0x04000A68 RID: 2664
			public static string NgayTao = "NGAY_TAO";

			// Token: 0x04000A69 RID: 2665
			public static string MaBenh = "MA_BENH";

			// Token: 0x04000A6A RID: 2666
			public static string NgaySua = "NGAY_SUA";

			// Token: 0x04000A6B RID: 2667
			public static string NguoiSua = "NGUOI_SUA";

			// Token: 0x04000A6C RID: 2668
			public static string NgayKetthuc = "NGAY_KETTHUC";

			// Token: 0x04000A6D RID: 2669
			public static string NguoiKetthuc = "NGUOI_KETTHUC";

			// Token: 0x04000A6E RID: 2670
			public static string LoiDanThaythuoc = "LOI_DAN_THAYTHUOC";

			// Token: 0x04000A6F RID: 2671
			public static string MaYte = "MA_YTE";

			// Token: 0x04000A70 RID: 2672
			public static string SoLuuTru = "SO_LUU_TRU";

			// Token: 0x04000A71 RID: 2673
			public static string ChoPhepTtoan = "CHO_PHEP_TTOAN";

			// Token: 0x04000A72 RID: 2674
			public static string BenhKemTheo = "BENH_KEM_THEO";

			// Token: 0x04000A73 RID: 2675
			public static string IdKetQuaDtri = "ID_KET_QUA_DTRI";

			// Token: 0x04000A74 RID: 2676
			public static string IdKieuCvien = "ID_KIEU_CVIEN";

			// Token: 0x04000A75 RID: 2677
			public static string IdNoiBvienCden = "ID_NOI_BVIEN_CDEN";

			// Token: 0x04000A76 RID: 2678
			public static string ChuyenVien = "CHUYEN_VIEN";

			// Token: 0x04000A77 RID: 2679
			public static string MbenhPhu = "MBENH_PHU";

			// Token: 0x04000A78 RID: 2680
			public static string ChanDoanPhu = "CHAN_DOAN_PHU";

			// Token: 0x04000A79 RID: 2681
			public static string MbenhBchung = "MBENH_BCHUNG";

			// Token: 0x04000A7A RID: 2682
			public static string ChanDoanBchung = "CHAN_DOAN_BCHUNG";

			// Token: 0x04000A7B RID: 2683
			public static string MbenhNnhan = "MBENH_NNHAN";

			// Token: 0x04000A7C RID: 2684
			public static string ChanDoanNnhan = "CHAN_DOAN_NNHAN";

			// Token: 0x04000A7D RID: 2685
			public static string MbenhGphau = "MBENH_GPHAU";

			// Token: 0x04000A7E RID: 2686
			public static string ChanDoanGphau = "CHAN_DOAN_GPHAU";

			// Token: 0x04000A7F RID: 2687
			public static string PhopTthaiLsang = "PHOP_TTHAI_LSANG";

			// Token: 0x04000A80 RID: 2688
			public static string DaIn = "DA_IN";

			// Token: 0x04000A81 RID: 2689
			public static string NgayCapGiayRvien = "NGAY_CAP_GIAY_RVIEN";

			// Token: 0x04000A82 RID: 2690
			public static string NgayTronVien = "Ngay_Tron_vien";

			// Token: 0x04000A83 RID: 2691
			public static string LyDoTronVien = "LY_DO_TRON_VIEN";

			// Token: 0x04000A84 RID: 2692
			public static string IdNguoiXacNhanTronVien = "ID_NguoiXacNhan_TronVien";

			// Token: 0x04000A85 RID: 2693
			public static string IdTtrangRavien = "ID_TTRANG_RAVIEN";

			// Token: 0x04000A86 RID: 2694
			public static string NgayRaVienAo = "Ngay_Ra_Vien_Ao";
		}
	}
}
