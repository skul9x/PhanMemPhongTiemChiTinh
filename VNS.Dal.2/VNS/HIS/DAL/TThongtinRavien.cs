using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000288 RID: 648
	[Serializable]
	public class TThongtinRavien : ActiveRecord<TThongtinRavien>, IActiveRecord, IRecordBase
	{
		// Token: 0x06004FD3 RID: 20435 RVA: 0x0013DBD0 File Offset: 0x0013BDD0
		public TThongtinRavien()
		{
			TThongtinRavien.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06004FD4 RID: 20436 RVA: 0x0013DBEF File Offset: 0x0013BDEF
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06004FD5 RID: 20437 RVA: 0x0013DBFC File Offset: 0x0013BDFC
		public TThongtinRavien(bool useDatabaseDefaults)
		{
			TThongtinRavien.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06004FD6 RID: 20438 RVA: 0x0013DC2E File Offset: 0x0013BE2E
		public TThongtinRavien(object keyID)
		{
			TThongtinRavien.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06004FD7 RID: 20439 RVA: 0x0013DC4E File Offset: 0x0013BE4E
		public TThongtinRavien(string columnName, object columnValue)
		{
			TThongtinRavien.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06004FD8 RID: 20440 RVA: 0x0013DC6F File Offset: 0x0013BE6F
		protected static void SetSQLProps()
		{
			TThongtinRavien.GetTableSchema();
		}

		// Token: 0x06004FD9 RID: 20441 RVA: 0x0013DC78 File Offset: 0x0013BE78
		public static Query CreateQuery()
		{
			return new Query(TThongtinRavien.Schema);
		}

		// Token: 0x17001B04 RID: 6916
		// (get) Token: 0x06004FDA RID: 20442 RVA: 0x0013DC94 File Offset: 0x0013BE94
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

		// Token: 0x06004FDB RID: 20443 RVA: 0x0013DCC0 File Offset: 0x0013BEC0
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

		// Token: 0x17001B05 RID: 6917
		// (get) Token: 0x06004FDC RID: 20444 RVA: 0x0013F334 File Offset: 0x0013D534
		// (set) Token: 0x06004FDD RID: 20445 RVA: 0x0013F351 File Offset: 0x0013D551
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

		// Token: 0x17001B06 RID: 6918
		// (get) Token: 0x06004FDE RID: 20446 RVA: 0x0013F368 File Offset: 0x0013D568
		// (set) Token: 0x06004FDF RID: 20447 RVA: 0x0013F385 File Offset: 0x0013D585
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

		// Token: 0x17001B07 RID: 6919
		// (get) Token: 0x06004FE0 RID: 20448 RVA: 0x0013F39C File Offset: 0x0013D59C
		// (set) Token: 0x06004FE1 RID: 20449 RVA: 0x0013F3B9 File Offset: 0x0013D5B9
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

		// Token: 0x17001B08 RID: 6920
		// (get) Token: 0x06004FE2 RID: 20450 RVA: 0x0013F3CC File Offset: 0x0013D5CC
		// (set) Token: 0x06004FE3 RID: 20451 RVA: 0x0013F3E9 File Offset: 0x0013D5E9
		[XmlAttribute("MaBa")]
		[Bindable(true)]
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

		// Token: 0x17001B09 RID: 6921
		// (get) Token: 0x06004FE4 RID: 20452 RVA: 0x0013F3FC File Offset: 0x0013D5FC
		// (set) Token: 0x06004FE5 RID: 20453 RVA: 0x0013F419 File Offset: 0x0013D619
		[XmlAttribute("IdKhoaRvien")]
		[Bindable(true)]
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

		// Token: 0x17001B0A RID: 6922
		// (get) Token: 0x06004FE6 RID: 20454 RVA: 0x0013F430 File Offset: 0x0013D630
		// (set) Token: 0x06004FE7 RID: 20455 RVA: 0x0013F44D File Offset: 0x0013D64D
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

		// Token: 0x17001B0B RID: 6923
		// (get) Token: 0x06004FE8 RID: 20456 RVA: 0x0013F464 File Offset: 0x0013D664
		// (set) Token: 0x06004FE9 RID: 20457 RVA: 0x0013F481 File Offset: 0x0013D681
		[Bindable(true)]
		[XmlAttribute("TrangThai")]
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

		// Token: 0x17001B0C RID: 6924
		// (get) Token: 0x06004FEA RID: 20458 RVA: 0x0013F498 File Offset: 0x0013D698
		// (set) Token: 0x06004FEB RID: 20459 RVA: 0x0013F4B5 File Offset: 0x0013D6B5
		[XmlAttribute("ChanDoan")]
		[Bindable(true)]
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

		// Token: 0x17001B0D RID: 6925
		// (get) Token: 0x06004FEC RID: 20460 RVA: 0x0013F4C8 File Offset: 0x0013D6C8
		// (set) Token: 0x06004FED RID: 20461 RVA: 0x0013F4E5 File Offset: 0x0013D6E5
		[Bindable(true)]
		[XmlAttribute("CachDtri")]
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

		// Token: 0x17001B0E RID: 6926
		// (get) Token: 0x06004FEE RID: 20462 RVA: 0x0013F4F8 File Offset: 0x0013D6F8
		// (set) Token: 0x06004FEF RID: 20463 RVA: 0x0013F515 File Offset: 0x0013D715
		[XmlAttribute("TtrangBnhanRvien")]
		[Bindable(true)]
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

		// Token: 0x17001B0F RID: 6927
		// (get) Token: 0x06004FF0 RID: 20464 RVA: 0x0013F528 File Offset: 0x0013D728
		// (set) Token: 0x06004FF1 RID: 20465 RVA: 0x0013F545 File Offset: 0x0013D745
		[Bindable(true)]
		[XmlAttribute("YkienDnghi")]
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

		// Token: 0x17001B10 RID: 6928
		// (get) Token: 0x06004FF2 RID: 20466 RVA: 0x0013F558 File Offset: 0x0013D758
		// (set) Token: 0x06004FF3 RID: 20467 RVA: 0x0013F575 File Offset: 0x0013D775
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

		// Token: 0x17001B11 RID: 6929
		// (get) Token: 0x06004FF4 RID: 20468 RVA: 0x0013F588 File Offset: 0x0013D788
		// (set) Token: 0x06004FF5 RID: 20469 RVA: 0x0013F5A5 File Offset: 0x0013D7A5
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

		// Token: 0x17001B12 RID: 6930
		// (get) Token: 0x06004FF6 RID: 20470 RVA: 0x0013F5BC File Offset: 0x0013D7BC
		// (set) Token: 0x06004FF7 RID: 20471 RVA: 0x0013F5D9 File Offset: 0x0013D7D9
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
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

		// Token: 0x17001B13 RID: 6931
		// (get) Token: 0x06004FF8 RID: 20472 RVA: 0x0013F5EC File Offset: 0x0013D7EC
		// (set) Token: 0x06004FF9 RID: 20473 RVA: 0x0013F609 File Offset: 0x0013D809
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

		// Token: 0x17001B14 RID: 6932
		// (get) Token: 0x06004FFA RID: 20474 RVA: 0x0013F620 File Offset: 0x0013D820
		// (set) Token: 0x06004FFB RID: 20475 RVA: 0x0013F63D File Offset: 0x0013D83D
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

		// Token: 0x17001B15 RID: 6933
		// (get) Token: 0x06004FFC RID: 20476 RVA: 0x0013F650 File Offset: 0x0013D850
		// (set) Token: 0x06004FFD RID: 20477 RVA: 0x0013F66D File Offset: 0x0013D86D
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

		// Token: 0x17001B16 RID: 6934
		// (get) Token: 0x06004FFE RID: 20478 RVA: 0x0013F684 File Offset: 0x0013D884
		// (set) Token: 0x06004FFF RID: 20479 RVA: 0x0013F6A1 File Offset: 0x0013D8A1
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

		// Token: 0x17001B17 RID: 6935
		// (get) Token: 0x06005000 RID: 20480 RVA: 0x0013F6B4 File Offset: 0x0013D8B4
		// (set) Token: 0x06005001 RID: 20481 RVA: 0x0013F6D1 File Offset: 0x0013D8D1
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

		// Token: 0x17001B18 RID: 6936
		// (get) Token: 0x06005002 RID: 20482 RVA: 0x0013F6E8 File Offset: 0x0013D8E8
		// (set) Token: 0x06005003 RID: 20483 RVA: 0x0013F705 File Offset: 0x0013D905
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

		// Token: 0x17001B19 RID: 6937
		// (get) Token: 0x06005004 RID: 20484 RVA: 0x0013F718 File Offset: 0x0013D918
		// (set) Token: 0x06005005 RID: 20485 RVA: 0x0013F735 File Offset: 0x0013D935
		[XmlAttribute("LoiDanThaythuoc")]
		[Bindable(true)]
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

		// Token: 0x17001B1A RID: 6938
		// (get) Token: 0x06005006 RID: 20486 RVA: 0x0013F748 File Offset: 0x0013D948
		// (set) Token: 0x06005007 RID: 20487 RVA: 0x0013F765 File Offset: 0x0013D965
		[Bindable(true)]
		[XmlAttribute("MaYte")]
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

		// Token: 0x17001B1B RID: 6939
		// (get) Token: 0x06005008 RID: 20488 RVA: 0x0013F778 File Offset: 0x0013D978
		// (set) Token: 0x06005009 RID: 20489 RVA: 0x0013F795 File Offset: 0x0013D995
		[XmlAttribute("SoLuuTru")]
		[Bindable(true)]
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

		// Token: 0x17001B1C RID: 6940
		// (get) Token: 0x0600500A RID: 20490 RVA: 0x0013F7A8 File Offset: 0x0013D9A8
		// (set) Token: 0x0600500B RID: 20491 RVA: 0x0013F7C5 File Offset: 0x0013D9C5
		[Bindable(true)]
		[XmlAttribute("ChoPhepTtoan")]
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

		// Token: 0x17001B1D RID: 6941
		// (get) Token: 0x0600500C RID: 20492 RVA: 0x0013F7DC File Offset: 0x0013D9DC
		// (set) Token: 0x0600500D RID: 20493 RVA: 0x0013F7F9 File Offset: 0x0013D9F9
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

		// Token: 0x17001B1E RID: 6942
		// (get) Token: 0x0600500E RID: 20494 RVA: 0x0013F80C File Offset: 0x0013DA0C
		// (set) Token: 0x0600500F RID: 20495 RVA: 0x0013F829 File Offset: 0x0013DA29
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

		// Token: 0x17001B1F RID: 6943
		// (get) Token: 0x06005010 RID: 20496 RVA: 0x0013F840 File Offset: 0x0013DA40
		// (set) Token: 0x06005011 RID: 20497 RVA: 0x0013F85D File Offset: 0x0013DA5D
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

		// Token: 0x17001B20 RID: 6944
		// (get) Token: 0x06005012 RID: 20498 RVA: 0x0013F874 File Offset: 0x0013DA74
		// (set) Token: 0x06005013 RID: 20499 RVA: 0x0013F891 File Offset: 0x0013DA91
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

		// Token: 0x17001B21 RID: 6945
		// (get) Token: 0x06005014 RID: 20500 RVA: 0x0013F8A8 File Offset: 0x0013DAA8
		// (set) Token: 0x06005015 RID: 20501 RVA: 0x0013F8C5 File Offset: 0x0013DAC5
		[XmlAttribute("ChuyenVien")]
		[Bindable(true)]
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

		// Token: 0x17001B22 RID: 6946
		// (get) Token: 0x06005016 RID: 20502 RVA: 0x0013F8DC File Offset: 0x0013DADC
		// (set) Token: 0x06005017 RID: 20503 RVA: 0x0013F8F9 File Offset: 0x0013DAF9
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

		// Token: 0x17001B23 RID: 6947
		// (get) Token: 0x06005018 RID: 20504 RVA: 0x0013F90C File Offset: 0x0013DB0C
		// (set) Token: 0x06005019 RID: 20505 RVA: 0x0013F929 File Offset: 0x0013DB29
		[Bindable(true)]
		[XmlAttribute("ChanDoanPhu")]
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

		// Token: 0x17001B24 RID: 6948
		// (get) Token: 0x0600501A RID: 20506 RVA: 0x0013F93C File Offset: 0x0013DB3C
		// (set) Token: 0x0600501B RID: 20507 RVA: 0x0013F959 File Offset: 0x0013DB59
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

		// Token: 0x17001B25 RID: 6949
		// (get) Token: 0x0600501C RID: 20508 RVA: 0x0013F96C File Offset: 0x0013DB6C
		// (set) Token: 0x0600501D RID: 20509 RVA: 0x0013F989 File Offset: 0x0013DB89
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

		// Token: 0x17001B26 RID: 6950
		// (get) Token: 0x0600501E RID: 20510 RVA: 0x0013F99C File Offset: 0x0013DB9C
		// (set) Token: 0x0600501F RID: 20511 RVA: 0x0013F9B9 File Offset: 0x0013DBB9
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

		// Token: 0x17001B27 RID: 6951
		// (get) Token: 0x06005020 RID: 20512 RVA: 0x0013F9CC File Offset: 0x0013DBCC
		// (set) Token: 0x06005021 RID: 20513 RVA: 0x0013F9E9 File Offset: 0x0013DBE9
		[XmlAttribute("ChanDoanNnhan")]
		[Bindable(true)]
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

		// Token: 0x17001B28 RID: 6952
		// (get) Token: 0x06005022 RID: 20514 RVA: 0x0013F9FC File Offset: 0x0013DBFC
		// (set) Token: 0x06005023 RID: 20515 RVA: 0x0013FA19 File Offset: 0x0013DC19
		[XmlAttribute("MbenhGphau")]
		[Bindable(true)]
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

		// Token: 0x17001B29 RID: 6953
		// (get) Token: 0x06005024 RID: 20516 RVA: 0x0013FA2C File Offset: 0x0013DC2C
		// (set) Token: 0x06005025 RID: 20517 RVA: 0x0013FA49 File Offset: 0x0013DC49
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

		// Token: 0x17001B2A RID: 6954
		// (get) Token: 0x06005026 RID: 20518 RVA: 0x0013FA5C File Offset: 0x0013DC5C
		// (set) Token: 0x06005027 RID: 20519 RVA: 0x0013FA79 File Offset: 0x0013DC79
		[Bindable(true)]
		[XmlAttribute("PhopTthaiLsang")]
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

		// Token: 0x17001B2B RID: 6955
		// (get) Token: 0x06005028 RID: 20520 RVA: 0x0013FA90 File Offset: 0x0013DC90
		// (set) Token: 0x06005029 RID: 20521 RVA: 0x0013FAAD File Offset: 0x0013DCAD
		[Bindable(true)]
		[XmlAttribute("DaIn")]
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

		// Token: 0x17001B2C RID: 6956
		// (get) Token: 0x0600502A RID: 20522 RVA: 0x0013FAC4 File Offset: 0x0013DCC4
		// (set) Token: 0x0600502B RID: 20523 RVA: 0x0013FAE1 File Offset: 0x0013DCE1
		[XmlAttribute("NgayCapGiayRvien")]
		[Bindable(true)]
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

		// Token: 0x17001B2D RID: 6957
		// (get) Token: 0x0600502C RID: 20524 RVA: 0x0013FAF8 File Offset: 0x0013DCF8
		// (set) Token: 0x0600502D RID: 20525 RVA: 0x0013FB15 File Offset: 0x0013DD15
		[Bindable(true)]
		[XmlAttribute("NgayTronVien")]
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

		// Token: 0x17001B2E RID: 6958
		// (get) Token: 0x0600502E RID: 20526 RVA: 0x0013FB2C File Offset: 0x0013DD2C
		// (set) Token: 0x0600502F RID: 20527 RVA: 0x0013FB49 File Offset: 0x0013DD49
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

		// Token: 0x17001B2F RID: 6959
		// (get) Token: 0x06005030 RID: 20528 RVA: 0x0013FB5C File Offset: 0x0013DD5C
		// (set) Token: 0x06005031 RID: 20529 RVA: 0x0013FB79 File Offset: 0x0013DD79
		[XmlAttribute("IdNguoiXacNhanTronVien")]
		[Bindable(true)]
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

		// Token: 0x17001B30 RID: 6960
		// (get) Token: 0x06005032 RID: 20530 RVA: 0x0013FB90 File Offset: 0x0013DD90
		// (set) Token: 0x06005033 RID: 20531 RVA: 0x0013FBAD File Offset: 0x0013DDAD
		[Bindable(true)]
		[XmlAttribute("IdTtrangRavien")]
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

		// Token: 0x17001B31 RID: 6961
		// (get) Token: 0x06005034 RID: 20532 RVA: 0x0013FBC4 File Offset: 0x0013DDC4
		// (set) Token: 0x06005035 RID: 20533 RVA: 0x0013FBE1 File Offset: 0x0013DDE1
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

		// Token: 0x06005036 RID: 20534 RVA: 0x0013FBF8 File Offset: 0x0013DDF8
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

		// Token: 0x06005037 RID: 20535 RVA: 0x0013FDD4 File Offset: 0x0013DFD4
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

		// Token: 0x17001B32 RID: 6962
		// (get) Token: 0x06005038 RID: 20536 RVA: 0x0013FFC0 File Offset: 0x0013E1C0
		public static TableSchema.TableColumn SoPhieuRavienColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[0];
			}
		}

		// Token: 0x17001B33 RID: 6963
		// (get) Token: 0x06005039 RID: 20537 RVA: 0x0013FFE4 File Offset: 0x0013E1E4
		public static TableSchema.TableColumn PatientIdColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[1];
			}
		}

		// Token: 0x17001B34 RID: 6964
		// (get) Token: 0x0600503A RID: 20538 RVA: 0x00140008 File Offset: 0x0013E208
		public static TableSchema.TableColumn PatientCodeColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[2];
			}
		}

		// Token: 0x17001B35 RID: 6965
		// (get) Token: 0x0600503B RID: 20539 RVA: 0x0014002C File Offset: 0x0013E22C
		public static TableSchema.TableColumn MaBaColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[3];
			}
		}

		// Token: 0x17001B36 RID: 6966
		// (get) Token: 0x0600503C RID: 20540 RVA: 0x00140050 File Offset: 0x0013E250
		public static TableSchema.TableColumn IdKhoaRvienColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[4];
			}
		}

		// Token: 0x17001B37 RID: 6967
		// (get) Token: 0x0600503D RID: 20541 RVA: 0x00140074 File Offset: 0x0013E274
		public static TableSchema.TableColumn IdKhoaNtruColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[5];
			}
		}

		// Token: 0x17001B38 RID: 6968
		// (get) Token: 0x0600503E RID: 20542 RVA: 0x00140098 File Offset: 0x0013E298
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[6];
			}
		}

		// Token: 0x17001B39 RID: 6969
		// (get) Token: 0x0600503F RID: 20543 RVA: 0x001400BC File Offset: 0x0013E2BC
		public static TableSchema.TableColumn ChanDoanColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[7];
			}
		}

		// Token: 0x17001B3A RID: 6970
		// (get) Token: 0x06005040 RID: 20544 RVA: 0x001400E0 File Offset: 0x0013E2E0
		public static TableSchema.TableColumn CachDtriColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[8];
			}
		}

		// Token: 0x17001B3B RID: 6971
		// (get) Token: 0x06005041 RID: 20545 RVA: 0x00140104 File Offset: 0x0013E304
		public static TableSchema.TableColumn TtrangBnhanRvienColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[9];
			}
		}

		// Token: 0x17001B3C RID: 6972
		// (get) Token: 0x06005042 RID: 20546 RVA: 0x00140128 File Offset: 0x0013E328
		public static TableSchema.TableColumn YkienDnghiColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[10];
			}
		}

		// Token: 0x17001B3D RID: 6973
		// (get) Token: 0x06005043 RID: 20547 RVA: 0x0014014C File Offset: 0x0013E34C
		public static TableSchema.TableColumn NxetBvienColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[11];
			}
		}

		// Token: 0x17001B3E RID: 6974
		// (get) Token: 0x06005044 RID: 20548 RVA: 0x00140170 File Offset: 0x0013E370
		public static TableSchema.TableColumn NgayRaVienColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[12];
			}
		}

		// Token: 0x17001B3F RID: 6975
		// (get) Token: 0x06005045 RID: 20549 RVA: 0x00140194 File Offset: 0x0013E394
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[13];
			}
		}

		// Token: 0x17001B40 RID: 6976
		// (get) Token: 0x06005046 RID: 20550 RVA: 0x001401B8 File Offset: 0x0013E3B8
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[14];
			}
		}

		// Token: 0x17001B41 RID: 6977
		// (get) Token: 0x06005047 RID: 20551 RVA: 0x001401DC File Offset: 0x0013E3DC
		public static TableSchema.TableColumn MaBenhColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[15];
			}
		}

		// Token: 0x17001B42 RID: 6978
		// (get) Token: 0x06005048 RID: 20552 RVA: 0x00140200 File Offset: 0x0013E400
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[16];
			}
		}

		// Token: 0x17001B43 RID: 6979
		// (get) Token: 0x06005049 RID: 20553 RVA: 0x00140224 File Offset: 0x0013E424
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[17];
			}
		}

		// Token: 0x17001B44 RID: 6980
		// (get) Token: 0x0600504A RID: 20554 RVA: 0x00140248 File Offset: 0x0013E448
		public static TableSchema.TableColumn NgayKetthucColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[18];
			}
		}

		// Token: 0x17001B45 RID: 6981
		// (get) Token: 0x0600504B RID: 20555 RVA: 0x0014026C File Offset: 0x0013E46C
		public static TableSchema.TableColumn NguoiKetthucColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[19];
			}
		}

		// Token: 0x17001B46 RID: 6982
		// (get) Token: 0x0600504C RID: 20556 RVA: 0x00140290 File Offset: 0x0013E490
		public static TableSchema.TableColumn LoiDanThaythuocColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[20];
			}
		}

		// Token: 0x17001B47 RID: 6983
		// (get) Token: 0x0600504D RID: 20557 RVA: 0x001402B4 File Offset: 0x0013E4B4
		public static TableSchema.TableColumn MaYteColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[21];
			}
		}

		// Token: 0x17001B48 RID: 6984
		// (get) Token: 0x0600504E RID: 20558 RVA: 0x001402D8 File Offset: 0x0013E4D8
		public static TableSchema.TableColumn SoLuuTruColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[22];
			}
		}

		// Token: 0x17001B49 RID: 6985
		// (get) Token: 0x0600504F RID: 20559 RVA: 0x001402FC File Offset: 0x0013E4FC
		public static TableSchema.TableColumn ChoPhepTtoanColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[23];
			}
		}

		// Token: 0x17001B4A RID: 6986
		// (get) Token: 0x06005050 RID: 20560 RVA: 0x00140320 File Offset: 0x0013E520
		public static TableSchema.TableColumn BenhKemTheoColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[24];
			}
		}

		// Token: 0x17001B4B RID: 6987
		// (get) Token: 0x06005051 RID: 20561 RVA: 0x00140344 File Offset: 0x0013E544
		public static TableSchema.TableColumn IdKetQuaDtriColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[25];
			}
		}

		// Token: 0x17001B4C RID: 6988
		// (get) Token: 0x06005052 RID: 20562 RVA: 0x00140368 File Offset: 0x0013E568
		public static TableSchema.TableColumn IdKieuCvienColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[26];
			}
		}

		// Token: 0x17001B4D RID: 6989
		// (get) Token: 0x06005053 RID: 20563 RVA: 0x0014038C File Offset: 0x0013E58C
		public static TableSchema.TableColumn IdNoiBvienCdenColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[27];
			}
		}

		// Token: 0x17001B4E RID: 6990
		// (get) Token: 0x06005054 RID: 20564 RVA: 0x001403B0 File Offset: 0x0013E5B0
		public static TableSchema.TableColumn ChuyenVienColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[28];
			}
		}

		// Token: 0x17001B4F RID: 6991
		// (get) Token: 0x06005055 RID: 20565 RVA: 0x001403D4 File Offset: 0x0013E5D4
		public static TableSchema.TableColumn MbenhPhuColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[29];
			}
		}

		// Token: 0x17001B50 RID: 6992
		// (get) Token: 0x06005056 RID: 20566 RVA: 0x001403F8 File Offset: 0x0013E5F8
		public static TableSchema.TableColumn ChanDoanPhuColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[30];
			}
		}

		// Token: 0x17001B51 RID: 6993
		// (get) Token: 0x06005057 RID: 20567 RVA: 0x0014041C File Offset: 0x0013E61C
		public static TableSchema.TableColumn MbenhBchungColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[31];
			}
		}

		// Token: 0x17001B52 RID: 6994
		// (get) Token: 0x06005058 RID: 20568 RVA: 0x00140440 File Offset: 0x0013E640
		public static TableSchema.TableColumn ChanDoanBchungColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[32];
			}
		}

		// Token: 0x17001B53 RID: 6995
		// (get) Token: 0x06005059 RID: 20569 RVA: 0x00140464 File Offset: 0x0013E664
		public static TableSchema.TableColumn MbenhNnhanColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[33];
			}
		}

		// Token: 0x17001B54 RID: 6996
		// (get) Token: 0x0600505A RID: 20570 RVA: 0x00140488 File Offset: 0x0013E688
		public static TableSchema.TableColumn ChanDoanNnhanColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[34];
			}
		}

		// Token: 0x17001B55 RID: 6997
		// (get) Token: 0x0600505B RID: 20571 RVA: 0x001404AC File Offset: 0x0013E6AC
		public static TableSchema.TableColumn MbenhGphauColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[35];
			}
		}

		// Token: 0x17001B56 RID: 6998
		// (get) Token: 0x0600505C RID: 20572 RVA: 0x001404D0 File Offset: 0x0013E6D0
		public static TableSchema.TableColumn ChanDoanGphauColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[36];
			}
		}

		// Token: 0x17001B57 RID: 6999
		// (get) Token: 0x0600505D RID: 20573 RVA: 0x001404F4 File Offset: 0x0013E6F4
		public static TableSchema.TableColumn PhopTthaiLsangColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[37];
			}
		}

		// Token: 0x17001B58 RID: 7000
		// (get) Token: 0x0600505E RID: 20574 RVA: 0x00140518 File Offset: 0x0013E718
		public static TableSchema.TableColumn DaInColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[38];
			}
		}

		// Token: 0x17001B59 RID: 7001
		// (get) Token: 0x0600505F RID: 20575 RVA: 0x0014053C File Offset: 0x0013E73C
		public static TableSchema.TableColumn NgayCapGiayRvienColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[39];
			}
		}

		// Token: 0x17001B5A RID: 7002
		// (get) Token: 0x06005060 RID: 20576 RVA: 0x00140560 File Offset: 0x0013E760
		public static TableSchema.TableColumn NgayTronVienColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[40];
			}
		}

		// Token: 0x17001B5B RID: 7003
		// (get) Token: 0x06005061 RID: 20577 RVA: 0x00140584 File Offset: 0x0013E784
		public static TableSchema.TableColumn LyDoTronVienColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[41];
			}
		}

		// Token: 0x17001B5C RID: 7004
		// (get) Token: 0x06005062 RID: 20578 RVA: 0x001405A8 File Offset: 0x0013E7A8
		public static TableSchema.TableColumn IdNguoiXacNhanTronVienColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[42];
			}
		}

		// Token: 0x17001B5D RID: 7005
		// (get) Token: 0x06005063 RID: 20579 RVA: 0x001405CC File Offset: 0x0013E7CC
		public static TableSchema.TableColumn IdTtrangRavienColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[43];
			}
		}

		// Token: 0x17001B5E RID: 7006
		// (get) Token: 0x06005064 RID: 20580 RVA: 0x001405F0 File Offset: 0x0013E7F0
		public static TableSchema.TableColumn NgayRaVienAoColumn
		{
			get
			{
				return TThongtinRavien.Schema.Columns[44];
			}
		}

		// Token: 0x06005065 RID: 20581 RVA: 0x00140614 File Offset: 0x0013E814
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06005066 RID: 20582 RVA: 0x0014062C File Offset: 0x0013E82C
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06005067 RID: 20583 RVA: 0x00140644 File Offset: 0x0013E844
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06005068 RID: 20584 RVA: 0x0014064C File Offset: 0x0013E84C
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06005069 RID: 20585 RVA: 0x00140655 File Offset: 0x0013E855
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600506A RID: 20586 RVA: 0x0014065E File Offset: 0x0013E85E
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600506B RID: 20587 RVA: 0x00140668 File Offset: 0x0013E868
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x0600506C RID: 20588 RVA: 0x00140680 File Offset: 0x0013E880
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x0600506D RID: 20589 RVA: 0x00140698 File Offset: 0x0013E898
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x0600506E RID: 20590 RVA: 0x001406B0 File Offset: 0x0013E8B0
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x0600506F RID: 20591 RVA: 0x001406C8 File Offset: 0x0013E8C8
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06005070 RID: 20592 RVA: 0x001406E0 File Offset: 0x0013E8E0
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06005071 RID: 20593 RVA: 0x001406F7 File Offset: 0x0013E8F7
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06005072 RID: 20594 RVA: 0x001406FF File Offset: 0x0013E8FF
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06005073 RID: 20595 RVA: 0x00140707 File Offset: 0x0013E907
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06005074 RID: 20596 RVA: 0x00140710 File Offset: 0x0013E910
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06005075 RID: 20597 RVA: 0x00140728 File Offset: 0x0013E928
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06005076 RID: 20598 RVA: 0x00140740 File Offset: 0x0013E940
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06005077 RID: 20599 RVA: 0x00140758 File Offset: 0x0013E958
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06005078 RID: 20600 RVA: 0x0014076F File Offset: 0x0013E96F
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06005079 RID: 20601 RVA: 0x0014077C File Offset: 0x0013E97C
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x0600507A RID: 20602 RVA: 0x00140794 File Offset: 0x0013E994
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x0600507B RID: 20603 RVA: 0x001407AC File Offset: 0x0013E9AC
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x0600507C RID: 20604 RVA: 0x001407C4 File Offset: 0x0013E9C4
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x0600507D RID: 20605 RVA: 0x001407DC File Offset: 0x0013E9DC
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x0600507E RID: 20606 RVA: 0x001407F4 File Offset: 0x0013E9F4
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x0600507F RID: 20607 RVA: 0x00140800 File Offset: 0x0013EA00
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06005080 RID: 20608 RVA: 0x00140817 File Offset: 0x0013EA17
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06005081 RID: 20609 RVA: 0x00140820 File Offset: 0x0013EA20
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06005082 RID: 20610 RVA: 0x0014082C File Offset: 0x0013EA2C
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06005083 RID: 20611 RVA: 0x00140843 File Offset: 0x0013EA43
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06005084 RID: 20612 RVA: 0x0014084B File Offset: 0x0013EA4B
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06005085 RID: 20613 RVA: 0x00140853 File Offset: 0x0013EA53
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06005086 RID: 20614 RVA: 0x0014085C File Offset: 0x0013EA5C
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06005087 RID: 20615 RVA: 0x00140873 File Offset: 0x0013EA73
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06005088 RID: 20616 RVA: 0x0014087C File Offset: 0x0013EA7C
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06005089 RID: 20617 RVA: 0x00140893 File Offset: 0x0013EA93
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x0600508A RID: 20618 RVA: 0x0014089C File Offset: 0x0013EA9C
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x0600508B RID: 20619 RVA: 0x001408B4 File Offset: 0x0013EAB4
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x0600508C RID: 20620 RVA: 0x001408CC File Offset: 0x0013EACC
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000289 RID: 649
		public struct Columns
		{
			// Token: 0x04000E9E RID: 3742
			public static string SoPhieuRavien = "SO_PHIEU_RAVIEN";

			// Token: 0x04000E9F RID: 3743
			public static string PatientId = "Patient_ID";

			// Token: 0x04000EA0 RID: 3744
			public static string PatientCode = "Patient_Code";

			// Token: 0x04000EA1 RID: 3745
			public static string MaBa = "MA_BA";

			// Token: 0x04000EA2 RID: 3746
			public static string IdKhoaRvien = "ID_KHOA_RVIEN";

			// Token: 0x04000EA3 RID: 3747
			public static string IdKhoaNtru = "ID_KHOA_NTRU";

			// Token: 0x04000EA4 RID: 3748
			public static string TrangThai = "TRANG_THAI";

			// Token: 0x04000EA5 RID: 3749
			public static string ChanDoan = "CHAN_DOAN";

			// Token: 0x04000EA6 RID: 3750
			public static string CachDtri = "CACH_DTRI";

			// Token: 0x04000EA7 RID: 3751
			public static string TtrangBnhanRvien = "TTRANG_BNHAN_RVIEN";

			// Token: 0x04000EA8 RID: 3752
			public static string YkienDnghi = "YKIEN_DNGHI";

			// Token: 0x04000EA9 RID: 3753
			public static string NxetBvien = "NXET_BVIEN";

			// Token: 0x04000EAA RID: 3754
			public static string NgayRaVien = "NGAY_RA_VIEN";

			// Token: 0x04000EAB RID: 3755
			public static string NguoiTao = "NGUOI_TAO";

			// Token: 0x04000EAC RID: 3756
			public static string NgayTao = "NGAY_TAO";

			// Token: 0x04000EAD RID: 3757
			public static string MaBenh = "MA_BENH";

			// Token: 0x04000EAE RID: 3758
			public static string NgaySua = "NGAY_SUA";

			// Token: 0x04000EAF RID: 3759
			public static string NguoiSua = "NGUOI_SUA";

			// Token: 0x04000EB0 RID: 3760
			public static string NgayKetthuc = "NGAY_KETTHUC";

			// Token: 0x04000EB1 RID: 3761
			public static string NguoiKetthuc = "NGUOI_KETTHUC";

			// Token: 0x04000EB2 RID: 3762
			public static string LoiDanThaythuoc = "LOI_DAN_THAYTHUOC";

			// Token: 0x04000EB3 RID: 3763
			public static string MaYte = "MA_YTE";

			// Token: 0x04000EB4 RID: 3764
			public static string SoLuuTru = "SO_LUU_TRU";

			// Token: 0x04000EB5 RID: 3765
			public static string ChoPhepTtoan = "CHO_PHEP_TTOAN";

			// Token: 0x04000EB6 RID: 3766
			public static string BenhKemTheo = "BENH_KEM_THEO";

			// Token: 0x04000EB7 RID: 3767
			public static string IdKetQuaDtri = "ID_KET_QUA_DTRI";

			// Token: 0x04000EB8 RID: 3768
			public static string IdKieuCvien = "ID_KIEU_CVIEN";

			// Token: 0x04000EB9 RID: 3769
			public static string IdNoiBvienCden = "ID_NOI_BVIEN_CDEN";

			// Token: 0x04000EBA RID: 3770
			public static string ChuyenVien = "CHUYEN_VIEN";

			// Token: 0x04000EBB RID: 3771
			public static string MbenhPhu = "MBENH_PHU";

			// Token: 0x04000EBC RID: 3772
			public static string ChanDoanPhu = "CHAN_DOAN_PHU";

			// Token: 0x04000EBD RID: 3773
			public static string MbenhBchung = "MBENH_BCHUNG";

			// Token: 0x04000EBE RID: 3774
			public static string ChanDoanBchung = "CHAN_DOAN_BCHUNG";

			// Token: 0x04000EBF RID: 3775
			public static string MbenhNnhan = "MBENH_NNHAN";

			// Token: 0x04000EC0 RID: 3776
			public static string ChanDoanNnhan = "CHAN_DOAN_NNHAN";

			// Token: 0x04000EC1 RID: 3777
			public static string MbenhGphau = "MBENH_GPHAU";

			// Token: 0x04000EC2 RID: 3778
			public static string ChanDoanGphau = "CHAN_DOAN_GPHAU";

			// Token: 0x04000EC3 RID: 3779
			public static string PhopTthaiLsang = "PHOP_TTHAI_LSANG";

			// Token: 0x04000EC4 RID: 3780
			public static string DaIn = "DA_IN";

			// Token: 0x04000EC5 RID: 3781
			public static string NgayCapGiayRvien = "NGAY_CAP_GIAY_RVIEN";

			// Token: 0x04000EC6 RID: 3782
			public static string NgayTronVien = "Ngay_Tron_vien";

			// Token: 0x04000EC7 RID: 3783
			public static string LyDoTronVien = "LY_DO_TRON_VIEN";

			// Token: 0x04000EC8 RID: 3784
			public static string IdNguoiXacNhanTronVien = "ID_NguoiXacNhan_TronVien";

			// Token: 0x04000EC9 RID: 3785
			public static string IdTtrangRavien = "ID_TTRANG_RAVIEN";

			// Token: 0x04000ECA RID: 3786
			public static string NgayRaVienAo = "Ngay_Ra_Vien_Ao";
		}
	}
}
