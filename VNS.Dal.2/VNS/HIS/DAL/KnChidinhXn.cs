using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000123 RID: 291
	[Serializable]
	public class KnChidinhXn : ActiveRecord<KnChidinhXn>, IActiveRecord, IRecordBase
	{
		// Token: 0x06002791 RID: 10129 RVA: 0x00097C28 File Offset: 0x00095E28
		public KnChidinhXn()
		{
			KnChidinhXn.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06002792 RID: 10130 RVA: 0x00097C47 File Offset: 0x00095E47
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06002793 RID: 10131 RVA: 0x00097C54 File Offset: 0x00095E54
		public KnChidinhXn(bool useDatabaseDefaults)
		{
			KnChidinhXn.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06002794 RID: 10132 RVA: 0x00097C86 File Offset: 0x00095E86
		public KnChidinhXn(object keyID)
		{
			KnChidinhXn.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06002795 RID: 10133 RVA: 0x00097CA6 File Offset: 0x00095EA6
		public KnChidinhXn(string columnName, object columnValue)
		{
			KnChidinhXn.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06002796 RID: 10134 RVA: 0x00097CC7 File Offset: 0x00095EC7
		protected static void SetSQLProps()
		{
			KnChidinhXn.GetTableSchema();
		}

		// Token: 0x06002797 RID: 10135 RVA: 0x00097CD0 File Offset: 0x00095ED0
		public static Query CreateQuery()
		{
			return new Query(KnChidinhXn.Schema);
		}

		// Token: 0x17000FA0 RID: 4000
		// (get) Token: 0x06002798 RID: 10136 RVA: 0x00097CEC File Offset: 0x00095EEC
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<KnChidinhXn>.BaseSchema == null)
				{
					KnChidinhXn.SetSQLProps();
				}
				return RecordBase<KnChidinhXn>.BaseSchema;
			}
		}

		// Token: 0x06002799 RID: 10137 RVA: 0x00097D18 File Offset: 0x00095F18
		private static void GetTableSchema()
		{
			if (!RecordBase<KnChidinhXn>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("kn_chidinh_xn", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_chidinh";
				tableColumn.DataType = DbType.Int64;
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
				tableColumn2.ColumnName = "id_khachhang";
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
				tableColumn3.ColumnName = "ma_dangky";
				tableColumn3.DataType = DbType.AnsiString;
				tableColumn3.MaxLength = 20;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "ngay_chidinh";
				tableColumn4.DataType = DbType.DateTime;
				tableColumn4.MaxLength = 0;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "trang_thai";
				tableColumn5.DataType = DbType.Int16;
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
				tableColumn6.ColumnName = "trangthai_thanhtoan";
				tableColumn6.DataType = DbType.Int16;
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
				tableColumn7.ColumnName = "ngay_thanhtoan";
				tableColumn7.DataType = DbType.DateTime;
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
				tableColumn8.ColumnName = "barcode";
				tableColumn8.DataType = DbType.AnsiString;
				tableColumn8.MaxLength = 20;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = true;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "ma_benhpham";
				tableColumn9.DataType = DbType.AnsiString;
				tableColumn9.MaxLength = 20;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "ma_chidinh";
				tableColumn10.DataType = DbType.AnsiString;
				tableColumn10.MaxLength = 20;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "uu_tien";
				tableColumn11.DataType = DbType.Byte;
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
				tableColumn12.ColumnName = "mota_mau";
				tableColumn12.DataType = DbType.String;
				tableColumn12.MaxLength = 100;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = true;
				tableColumn12.IsPrimaryKey = false;
				tableColumn12.IsForeignKey = false;
				tableColumn12.IsReadOnly = false;
				tableColumn12.DefaultSetting = "";
				tableColumn12.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn12);
				TableSchema.TableColumn tableColumn13 = new TableSchema.TableColumn(table);
				tableColumn13.ColumnName = "nguoigiao_mau";
				tableColumn13.DataType = DbType.AnsiString;
				tableColumn13.MaxLength = 20;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = true;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				tableColumn13.DefaultSetting = "";
				tableColumn13.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "nguoinhan_mau";
				tableColumn14.DataType = DbType.AnsiString;
				tableColumn14.MaxLength = 20;
				tableColumn14.AutoIncrement = false;
				tableColumn14.IsNullable = true;
				tableColumn14.IsPrimaryKey = false;
				tableColumn14.IsForeignKey = false;
				tableColumn14.IsReadOnly = false;
				tableColumn14.DefaultSetting = "";
				tableColumn14.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn14);
				TableSchema.TableColumn tableColumn15 = new TableSchema.TableColumn(table);
				tableColumn15.ColumnName = "ngaygiao_mau";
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
				tableColumn16.ColumnName = "tinhtrang_mau";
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
				tableColumn17.ColumnName = "sosanh_qcvn";
				tableColumn17.DataType = DbType.Byte;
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
				tableColumn18.ColumnName = "luongmau_thetich";
				tableColumn18.DataType = DbType.Decimal;
				tableColumn18.MaxLength = 0;
				tableColumn18.AutoIncrement = false;
				tableColumn18.IsNullable = true;
				tableColumn18.IsPrimaryKey = false;
				tableColumn18.IsForeignKey = false;
				tableColumn18.IsReadOnly = false;
				tableColumn18.DefaultSetting = "";
				tableColumn18.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn18);
				TableSchema.TableColumn tableColumn19 = new TableSchema.TableColumn(table);
				tableColumn19.ColumnName = "luongmau_hoaly";
				tableColumn19.DataType = DbType.Decimal;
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
				tableColumn20.ColumnName = "nguoinhan_hoaly";
				tableColumn20.DataType = DbType.AnsiString;
				tableColumn20.MaxLength = 20;
				tableColumn20.AutoIncrement = false;
				tableColumn20.IsNullable = true;
				tableColumn20.IsPrimaryKey = false;
				tableColumn20.IsForeignKey = false;
				tableColumn20.IsReadOnly = false;
				tableColumn20.DefaultSetting = "";
				tableColumn20.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn20);
				TableSchema.TableColumn tableColumn21 = new TableSchema.TableColumn(table);
				tableColumn21.ColumnName = "luongmau_visinh";
				tableColumn21.DataType = DbType.Decimal;
				tableColumn21.MaxLength = 0;
				tableColumn21.AutoIncrement = false;
				tableColumn21.IsNullable = true;
				tableColumn21.IsPrimaryKey = false;
				tableColumn21.IsForeignKey = false;
				tableColumn21.IsReadOnly = false;
				tableColumn21.DefaultSetting = "";
				tableColumn21.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn21);
				TableSchema.TableColumn tableColumn22 = new TableSchema.TableColumn(table);
				tableColumn22.ColumnName = "nguoinhan_visinh";
				tableColumn22.DataType = DbType.AnsiString;
				tableColumn22.MaxLength = 20;
				tableColumn22.AutoIncrement = false;
				tableColumn22.IsNullable = true;
				tableColumn22.IsPrimaryKey = false;
				tableColumn22.IsForeignKey = false;
				tableColumn22.IsReadOnly = false;
				tableColumn22.DefaultSetting = "";
				tableColumn22.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn22);
				TableSchema.TableColumn tableColumn23 = new TableSchema.TableColumn(table);
				tableColumn23.ColumnName = "dagiao_mau";
				tableColumn23.DataType = DbType.Byte;
				tableColumn23.MaxLength = 0;
				tableColumn23.AutoIncrement = false;
				tableColumn23.IsNullable = true;
				tableColumn23.IsPrimaryKey = false;
				tableColumn23.IsForeignKey = false;
				tableColumn23.IsReadOnly = false;
				tableColumn23.DefaultSetting = "";
				tableColumn23.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn23);
				TableSchema.TableColumn tableColumn24 = new TableSchema.TableColumn(table);
				tableColumn24.ColumnName = "luu_mau";
				tableColumn24.DataType = DbType.Byte;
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
				tableColumn25.ColumnName = "dk_luumau";
				tableColumn25.DataType = DbType.String;
				tableColumn25.MaxLength = 254;
				tableColumn25.AutoIncrement = false;
				tableColumn25.IsNullable = true;
				tableColumn25.IsPrimaryKey = false;
				tableColumn25.IsForeignKey = false;
				tableColumn25.IsReadOnly = false;
				tableColumn25.DefaultSetting = "";
				tableColumn25.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn25);
				TableSchema.TableColumn tableColumn26 = new TableSchema.TableColumn(table);
				tableColumn26.ColumnName = "ngayluu_mau";
				tableColumn26.DataType = DbType.DateTime;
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
				tableColumn27.ColumnName = "thanhly_mau";
				tableColumn27.DataType = DbType.Byte;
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
				tableColumn28.ColumnName = "nguoi_thanhly";
				tableColumn28.DataType = DbType.AnsiString;
				tableColumn28.MaxLength = 20;
				tableColumn28.AutoIncrement = false;
				tableColumn28.IsNullable = true;
				tableColumn28.IsPrimaryKey = false;
				tableColumn28.IsForeignKey = false;
				tableColumn28.IsReadOnly = false;
				tableColumn28.DefaultSetting = "";
				tableColumn28.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn28);
				TableSchema.TableColumn tableColumn29 = new TableSchema.TableColumn(table);
				tableColumn29.ColumnName = "ngay_thanhly";
				tableColumn29.DataType = DbType.DateTime;
				tableColumn29.MaxLength = 0;
				tableColumn29.AutoIncrement = false;
				tableColumn29.IsNullable = true;
				tableColumn29.IsPrimaryKey = false;
				tableColumn29.IsForeignKey = false;
				tableColumn29.IsReadOnly = false;
				tableColumn29.DefaultSetting = "";
				tableColumn29.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn29);
				TableSchema.TableColumn tableColumn30 = new TableSchema.TableColumn(table);
				tableColumn30.ColumnName = "mota_them";
				tableColumn30.DataType = DbType.String;
				tableColumn30.MaxLength = 254;
				tableColumn30.AutoIncrement = false;
				tableColumn30.IsNullable = true;
				tableColumn30.IsPrimaryKey = false;
				tableColumn30.IsForeignKey = false;
				tableColumn30.IsReadOnly = false;
				tableColumn30.DefaultSetting = "";
				tableColumn30.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn30);
				TableSchema.TableColumn tableColumn31 = new TableSchema.TableColumn(table);
				tableColumn31.ColumnName = "ngayhen_trakq";
				tableColumn31.DataType = DbType.DateTime;
				tableColumn31.MaxLength = 0;
				tableColumn31.AutoIncrement = false;
				tableColumn31.IsNullable = true;
				tableColumn31.IsPrimaryKey = false;
				tableColumn31.IsForeignKey = false;
				tableColumn31.IsReadOnly = false;
				tableColumn31.DefaultSetting = "";
				tableColumn31.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn31);
				TableSchema.TableColumn tableColumn32 = new TableSchema.TableColumn(table);
				tableColumn32.ColumnName = "nguoi_trakq";
				tableColumn32.DataType = DbType.AnsiString;
				tableColumn32.MaxLength = 20;
				tableColumn32.AutoIncrement = false;
				tableColumn32.IsNullable = true;
				tableColumn32.IsPrimaryKey = false;
				tableColumn32.IsForeignKey = false;
				tableColumn32.IsReadOnly = false;
				tableColumn32.DefaultSetting = "";
				tableColumn32.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn32);
				TableSchema.TableColumn tableColumn33 = new TableSchema.TableColumn(table);
				tableColumn33.ColumnName = "ngay_trakq";
				tableColumn33.DataType = DbType.DateTime;
				tableColumn33.MaxLength = 0;
				tableColumn33.AutoIncrement = false;
				tableColumn33.IsNullable = true;
				tableColumn33.IsPrimaryKey = false;
				tableColumn33.IsForeignKey = false;
				tableColumn33.IsReadOnly = false;
				tableColumn33.DefaultSetting = "";
				tableColumn33.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn33);
				TableSchema.TableColumn tableColumn34 = new TableSchema.TableColumn(table);
				tableColumn34.ColumnName = "trangthai_in";
				tableColumn34.DataType = DbType.Byte;
				tableColumn34.MaxLength = 0;
				tableColumn34.AutoIncrement = false;
				tableColumn34.IsNullable = true;
				tableColumn34.IsPrimaryKey = false;
				tableColumn34.IsForeignKey = false;
				tableColumn34.IsReadOnly = false;
				tableColumn34.DefaultSetting = "";
				tableColumn34.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn34);
				TableSchema.TableColumn tableColumn35 = new TableSchema.TableColumn(table);
				tableColumn35.ColumnName = "nguoi_tao";
				tableColumn35.DataType = DbType.AnsiString;
				tableColumn35.MaxLength = 20;
				tableColumn35.AutoIncrement = false;
				tableColumn35.IsNullable = true;
				tableColumn35.IsPrimaryKey = false;
				tableColumn35.IsForeignKey = false;
				tableColumn35.IsReadOnly = false;
				tableColumn35.DefaultSetting = "";
				tableColumn35.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn35);
				TableSchema.TableColumn tableColumn36 = new TableSchema.TableColumn(table);
				tableColumn36.ColumnName = "ngay_tao";
				tableColumn36.DataType = DbType.DateTime;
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
				tableColumn37.ColumnName = "ip_maytao";
				tableColumn37.DataType = DbType.AnsiString;
				tableColumn37.MaxLength = 20;
				tableColumn37.AutoIncrement = false;
				tableColumn37.IsNullable = true;
				tableColumn37.IsPrimaryKey = false;
				tableColumn37.IsForeignKey = false;
				tableColumn37.IsReadOnly = false;
				tableColumn37.DefaultSetting = "";
				tableColumn37.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn37);
				TableSchema.TableColumn tableColumn38 = new TableSchema.TableColumn(table);
				tableColumn38.ColumnName = "nguoi_sua";
				tableColumn38.DataType = DbType.AnsiString;
				tableColumn38.MaxLength = 20;
				tableColumn38.AutoIncrement = false;
				tableColumn38.IsNullable = true;
				tableColumn38.IsPrimaryKey = false;
				tableColumn38.IsForeignKey = false;
				tableColumn38.IsReadOnly = false;
				tableColumn38.DefaultSetting = "";
				tableColumn38.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn38);
				TableSchema.TableColumn tableColumn39 = new TableSchema.TableColumn(table);
				tableColumn39.ColumnName = "ngay_sua";
				tableColumn39.DataType = DbType.DateTime;
				tableColumn39.MaxLength = 0;
				tableColumn39.AutoIncrement = false;
				tableColumn39.IsNullable = true;
				tableColumn39.IsPrimaryKey = false;
				tableColumn39.IsForeignKey = false;
				tableColumn39.IsReadOnly = false;
				tableColumn39.DefaultSetting = "";
				tableColumn39.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn39);
				TableSchema.TableColumn tableColumn40 = new TableSchema.TableColumn(table);
				tableColumn40.ColumnName = "ip_maysua";
				tableColumn40.DataType = DbType.AnsiString;
				tableColumn40.MaxLength = 20;
				tableColumn40.AutoIncrement = false;
				tableColumn40.IsNullable = true;
				tableColumn40.IsPrimaryKey = false;
				tableColumn40.IsForeignKey = false;
				tableColumn40.IsReadOnly = false;
				tableColumn40.DefaultSetting = "";
				tableColumn40.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn40);
				TableSchema.TableColumn tableColumn41 = new TableSchema.TableColumn(table);
				tableColumn41.ColumnName = "last_action";
				tableColumn41.DataType = DbType.AnsiString;
				tableColumn41.MaxLength = 20;
				tableColumn41.AutoIncrement = false;
				tableColumn41.IsNullable = true;
				tableColumn41.IsPrimaryKey = false;
				tableColumn41.IsForeignKey = false;
				tableColumn41.IsReadOnly = false;
				tableColumn41.DefaultSetting = "";
				tableColumn41.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn41);
				TableSchema.TableColumn tableColumn42 = new TableSchema.TableColumn(table);
				tableColumn42.ColumnName = "luongmau_thauphu";
				tableColumn42.DataType = DbType.Decimal;
				tableColumn42.MaxLength = 0;
				tableColumn42.AutoIncrement = false;
				tableColumn42.IsNullable = true;
				tableColumn42.IsPrimaryKey = false;
				tableColumn42.IsForeignKey = false;
				tableColumn42.IsReadOnly = false;
				tableColumn42.DefaultSetting = "";
				tableColumn42.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn42);
				TableSchema.TableColumn tableColumn43 = new TableSchema.TableColumn(table);
				tableColumn43.ColumnName = "nguoinhan_thauphu";
				tableColumn43.DataType = DbType.String;
				tableColumn43.MaxLength = 50;
				tableColumn43.AutoIncrement = false;
				tableColumn43.IsNullable = true;
				tableColumn43.IsPrimaryKey = false;
				tableColumn43.IsForeignKey = false;
				tableColumn43.IsReadOnly = false;
				tableColumn43.DefaultSetting = "";
				tableColumn43.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn43);
				TableSchema.TableColumn tableColumn44 = new TableSchema.TableColumn(table);
				tableColumn44.ColumnName = "nguoigiao_visinh";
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
				tableColumn45.ColumnName = "nguoigiao_hoaly";
				tableColumn45.DataType = DbType.String;
				tableColumn45.MaxLength = 50;
				tableColumn45.AutoIncrement = false;
				tableColumn45.IsNullable = true;
				tableColumn45.IsPrimaryKey = false;
				tableColumn45.IsForeignKey = false;
				tableColumn45.IsReadOnly = false;
				tableColumn45.DefaultSetting = "";
				tableColumn45.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn45);
				TableSchema.TableColumn tableColumn46 = new TableSchema.TableColumn(table);
				tableColumn46.ColumnName = "nguoigiao_thauphu";
				tableColumn46.DataType = DbType.String;
				tableColumn46.MaxLength = 50;
				tableColumn46.AutoIncrement = false;
				tableColumn46.IsNullable = true;
				tableColumn46.IsPrimaryKey = false;
				tableColumn46.IsForeignKey = false;
				tableColumn46.IsReadOnly = false;
				tableColumn46.DefaultSetting = "";
				tableColumn46.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn46);
				RecordBase<KnChidinhXn>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("kn_chidinh_xn", table);
			}
		}

		// Token: 0x17000FA1 RID: 4001
		// (get) Token: 0x0600279A RID: 10138 RVA: 0x000993D4 File Offset: 0x000975D4
		// (set) Token: 0x0600279B RID: 10139 RVA: 0x000993F1 File Offset: 0x000975F1
		[Bindable(true)]
		[XmlAttribute("IdChidinh")]
		public long IdChidinh
		{
			get
			{
				return base.GetColumnValue<long>(KnChidinhXn.Columns.IdChidinh);
			}
			set
			{
				base.SetColumnValue(KnChidinhXn.Columns.IdChidinh, value);
			}
		}

		// Token: 0x17000FA2 RID: 4002
		// (get) Token: 0x0600279C RID: 10140 RVA: 0x00099408 File Offset: 0x00097608
		// (set) Token: 0x0600279D RID: 10141 RVA: 0x00099425 File Offset: 0x00097625
		[Bindable(true)]
		[XmlAttribute("IdKhachhang")]
		public long IdKhachhang
		{
			get
			{
				return base.GetColumnValue<long>(KnChidinhXn.Columns.IdKhachhang);
			}
			set
			{
				base.SetColumnValue(KnChidinhXn.Columns.IdKhachhang, value);
			}
		}

		// Token: 0x17000FA3 RID: 4003
		// (get) Token: 0x0600279E RID: 10142 RVA: 0x0009943C File Offset: 0x0009763C
		// (set) Token: 0x0600279F RID: 10143 RVA: 0x00099459 File Offset: 0x00097659
		[XmlAttribute("MaDangky")]
		[Bindable(true)]
		public string MaDangky
		{
			get
			{
				return base.GetColumnValue<string>(KnChidinhXn.Columns.MaDangky);
			}
			set
			{
				base.SetColumnValue(KnChidinhXn.Columns.MaDangky, value);
			}
		}

		// Token: 0x17000FA4 RID: 4004
		// (get) Token: 0x060027A0 RID: 10144 RVA: 0x0009946C File Offset: 0x0009766C
		// (set) Token: 0x060027A1 RID: 10145 RVA: 0x00099489 File Offset: 0x00097689
		[Bindable(true)]
		[XmlAttribute("NgayChidinh")]
		public DateTime NgayChidinh
		{
			get
			{
				return base.GetColumnValue<DateTime>(KnChidinhXn.Columns.NgayChidinh);
			}
			set
			{
				base.SetColumnValue(KnChidinhXn.Columns.NgayChidinh, value);
			}
		}

		// Token: 0x17000FA5 RID: 4005
		// (get) Token: 0x060027A2 RID: 10146 RVA: 0x000994A0 File Offset: 0x000976A0
		// (set) Token: 0x060027A3 RID: 10147 RVA: 0x000994BD File Offset: 0x000976BD
		[XmlAttribute("TrangThai")]
		[Bindable(true)]
		public short? TrangThai
		{
			get
			{
				return base.GetColumnValue<short?>(KnChidinhXn.Columns.TrangThai);
			}
			set
			{
				base.SetColumnValue(KnChidinhXn.Columns.TrangThai, value);
			}
		}

		// Token: 0x17000FA6 RID: 4006
		// (get) Token: 0x060027A4 RID: 10148 RVA: 0x000994D4 File Offset: 0x000976D4
		// (set) Token: 0x060027A5 RID: 10149 RVA: 0x000994F1 File Offset: 0x000976F1
		[XmlAttribute("TrangthaiThanhtoan")]
		[Bindable(true)]
		public short? TrangthaiThanhtoan
		{
			get
			{
				return base.GetColumnValue<short?>(KnChidinhXn.Columns.TrangthaiThanhtoan);
			}
			set
			{
				base.SetColumnValue(KnChidinhXn.Columns.TrangthaiThanhtoan, value);
			}
		}

		// Token: 0x17000FA7 RID: 4007
		// (get) Token: 0x060027A6 RID: 10150 RVA: 0x00099508 File Offset: 0x00097708
		// (set) Token: 0x060027A7 RID: 10151 RVA: 0x00099525 File Offset: 0x00097725
		[XmlAttribute("NgayThanhtoan")]
		[Bindable(true)]
		public DateTime? NgayThanhtoan
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KnChidinhXn.Columns.NgayThanhtoan);
			}
			set
			{
				base.SetColumnValue(KnChidinhXn.Columns.NgayThanhtoan, value);
			}
		}

		// Token: 0x17000FA8 RID: 4008
		// (get) Token: 0x060027A8 RID: 10152 RVA: 0x0009953C File Offset: 0x0009773C
		// (set) Token: 0x060027A9 RID: 10153 RVA: 0x00099559 File Offset: 0x00097759
		[Bindable(true)]
		[XmlAttribute("Barcode")]
		public string Barcode
		{
			get
			{
				return base.GetColumnValue<string>(KnChidinhXn.Columns.Barcode);
			}
			set
			{
				base.SetColumnValue(KnChidinhXn.Columns.Barcode, value);
			}
		}

		// Token: 0x17000FA9 RID: 4009
		// (get) Token: 0x060027AA RID: 10154 RVA: 0x0009956C File Offset: 0x0009776C
		// (set) Token: 0x060027AB RID: 10155 RVA: 0x00099589 File Offset: 0x00097789
		[Bindable(true)]
		[XmlAttribute("MaBenhpham")]
		public string MaBenhpham
		{
			get
			{
				return base.GetColumnValue<string>(KnChidinhXn.Columns.MaBenhpham);
			}
			set
			{
				base.SetColumnValue(KnChidinhXn.Columns.MaBenhpham, value);
			}
		}

		// Token: 0x17000FAA RID: 4010
		// (get) Token: 0x060027AC RID: 10156 RVA: 0x0009959C File Offset: 0x0009779C
		// (set) Token: 0x060027AD RID: 10157 RVA: 0x000995B9 File Offset: 0x000977B9
		[XmlAttribute("MaChidinh")]
		[Bindable(true)]
		public string MaChidinh
		{
			get
			{
				return base.GetColumnValue<string>(KnChidinhXn.Columns.MaChidinh);
			}
			set
			{
				base.SetColumnValue(KnChidinhXn.Columns.MaChidinh, value);
			}
		}

		// Token: 0x17000FAB RID: 4011
		// (get) Token: 0x060027AE RID: 10158 RVA: 0x000995CC File Offset: 0x000977CC
		// (set) Token: 0x060027AF RID: 10159 RVA: 0x000995E9 File Offset: 0x000977E9
		[Bindable(true)]
		[XmlAttribute("UuTien")]
		public byte? UuTien
		{
			get
			{
				return base.GetColumnValue<byte?>(KnChidinhXn.Columns.UuTien);
			}
			set
			{
				base.SetColumnValue(KnChidinhXn.Columns.UuTien, value);
			}
		}

		// Token: 0x17000FAC RID: 4012
		// (get) Token: 0x060027B0 RID: 10160 RVA: 0x00099600 File Offset: 0x00097800
		// (set) Token: 0x060027B1 RID: 10161 RVA: 0x0009961D File Offset: 0x0009781D
		[XmlAttribute("MotaMau")]
		[Bindable(true)]
		public string MotaMau
		{
			get
			{
				return base.GetColumnValue<string>(KnChidinhXn.Columns.MotaMau);
			}
			set
			{
				base.SetColumnValue(KnChidinhXn.Columns.MotaMau, value);
			}
		}

		// Token: 0x17000FAD RID: 4013
		// (get) Token: 0x060027B2 RID: 10162 RVA: 0x00099630 File Offset: 0x00097830
		// (set) Token: 0x060027B3 RID: 10163 RVA: 0x0009964D File Offset: 0x0009784D
		[Bindable(true)]
		[XmlAttribute("NguoigiaoMau")]
		public string NguoigiaoMau
		{
			get
			{
				return base.GetColumnValue<string>(KnChidinhXn.Columns.NguoigiaoMau);
			}
			set
			{
				base.SetColumnValue(KnChidinhXn.Columns.NguoigiaoMau, value);
			}
		}

		// Token: 0x17000FAE RID: 4014
		// (get) Token: 0x060027B4 RID: 10164 RVA: 0x00099660 File Offset: 0x00097860
		// (set) Token: 0x060027B5 RID: 10165 RVA: 0x0009967D File Offset: 0x0009787D
		[XmlAttribute("NguoinhanMau")]
		[Bindable(true)]
		public string NguoinhanMau
		{
			get
			{
				return base.GetColumnValue<string>(KnChidinhXn.Columns.NguoinhanMau);
			}
			set
			{
				base.SetColumnValue(KnChidinhXn.Columns.NguoinhanMau, value);
			}
		}

		// Token: 0x17000FAF RID: 4015
		// (get) Token: 0x060027B6 RID: 10166 RVA: 0x00099690 File Offset: 0x00097890
		// (set) Token: 0x060027B7 RID: 10167 RVA: 0x000996AD File Offset: 0x000978AD
		[Bindable(true)]
		[XmlAttribute("NgaygiaoMau")]
		public DateTime? NgaygiaoMau
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KnChidinhXn.Columns.NgaygiaoMau);
			}
			set
			{
				base.SetColumnValue(KnChidinhXn.Columns.NgaygiaoMau, value);
			}
		}

		// Token: 0x17000FB0 RID: 4016
		// (get) Token: 0x060027B8 RID: 10168 RVA: 0x000996C4 File Offset: 0x000978C4
		// (set) Token: 0x060027B9 RID: 10169 RVA: 0x000996E1 File Offset: 0x000978E1
		[Bindable(true)]
		[XmlAttribute("TinhtrangMau")]
		public string TinhtrangMau
		{
			get
			{
				return base.GetColumnValue<string>(KnChidinhXn.Columns.TinhtrangMau);
			}
			set
			{
				base.SetColumnValue(KnChidinhXn.Columns.TinhtrangMau, value);
			}
		}

		// Token: 0x17000FB1 RID: 4017
		// (get) Token: 0x060027BA RID: 10170 RVA: 0x000996F4 File Offset: 0x000978F4
		// (set) Token: 0x060027BB RID: 10171 RVA: 0x00099711 File Offset: 0x00097911
		[Bindable(true)]
		[XmlAttribute("SosanhQcvn")]
		public byte? SosanhQcvn
		{
			get
			{
				return base.GetColumnValue<byte?>(KnChidinhXn.Columns.SosanhQcvn);
			}
			set
			{
				base.SetColumnValue(KnChidinhXn.Columns.SosanhQcvn, value);
			}
		}

		// Token: 0x17000FB2 RID: 4018
		// (get) Token: 0x060027BC RID: 10172 RVA: 0x00099728 File Offset: 0x00097928
		// (set) Token: 0x060027BD RID: 10173 RVA: 0x00099745 File Offset: 0x00097945
		[XmlAttribute("LuongmauThetich")]
		[Bindable(true)]
		public decimal? LuongmauThetich
		{
			get
			{
				return base.GetColumnValue<decimal?>(KnChidinhXn.Columns.LuongmauThetich);
			}
			set
			{
				base.SetColumnValue(KnChidinhXn.Columns.LuongmauThetich, value);
			}
		}

		// Token: 0x17000FB3 RID: 4019
		// (get) Token: 0x060027BE RID: 10174 RVA: 0x0009975C File Offset: 0x0009795C
		// (set) Token: 0x060027BF RID: 10175 RVA: 0x00099779 File Offset: 0x00097979
		[Bindable(true)]
		[XmlAttribute("LuongmauHoaly")]
		public decimal? LuongmauHoaly
		{
			get
			{
				return base.GetColumnValue<decimal?>(KnChidinhXn.Columns.LuongmauHoaly);
			}
			set
			{
				base.SetColumnValue(KnChidinhXn.Columns.LuongmauHoaly, value);
			}
		}

		// Token: 0x17000FB4 RID: 4020
		// (get) Token: 0x060027C0 RID: 10176 RVA: 0x00099790 File Offset: 0x00097990
		// (set) Token: 0x060027C1 RID: 10177 RVA: 0x000997AD File Offset: 0x000979AD
		[XmlAttribute("NguoinhanHoaly")]
		[Bindable(true)]
		public string NguoinhanHoaly
		{
			get
			{
				return base.GetColumnValue<string>(KnChidinhXn.Columns.NguoinhanHoaly);
			}
			set
			{
				base.SetColumnValue(KnChidinhXn.Columns.NguoinhanHoaly, value);
			}
		}

		// Token: 0x17000FB5 RID: 4021
		// (get) Token: 0x060027C2 RID: 10178 RVA: 0x000997C0 File Offset: 0x000979C0
		// (set) Token: 0x060027C3 RID: 10179 RVA: 0x000997DD File Offset: 0x000979DD
		[Bindable(true)]
		[XmlAttribute("LuongmauVisinh")]
		public decimal? LuongmauVisinh
		{
			get
			{
				return base.GetColumnValue<decimal?>(KnChidinhXn.Columns.LuongmauVisinh);
			}
			set
			{
				base.SetColumnValue(KnChidinhXn.Columns.LuongmauVisinh, value);
			}
		}

		// Token: 0x17000FB6 RID: 4022
		// (get) Token: 0x060027C4 RID: 10180 RVA: 0x000997F4 File Offset: 0x000979F4
		// (set) Token: 0x060027C5 RID: 10181 RVA: 0x00099811 File Offset: 0x00097A11
		[XmlAttribute("NguoinhanVisinh")]
		[Bindable(true)]
		public string NguoinhanVisinh
		{
			get
			{
				return base.GetColumnValue<string>(KnChidinhXn.Columns.NguoinhanVisinh);
			}
			set
			{
				base.SetColumnValue(KnChidinhXn.Columns.NguoinhanVisinh, value);
			}
		}

		// Token: 0x17000FB7 RID: 4023
		// (get) Token: 0x060027C6 RID: 10182 RVA: 0x00099824 File Offset: 0x00097A24
		// (set) Token: 0x060027C7 RID: 10183 RVA: 0x00099841 File Offset: 0x00097A41
		[XmlAttribute("DagiaoMau")]
		[Bindable(true)]
		public byte? DagiaoMau
		{
			get
			{
				return base.GetColumnValue<byte?>(KnChidinhXn.Columns.DagiaoMau);
			}
			set
			{
				base.SetColumnValue(KnChidinhXn.Columns.DagiaoMau, value);
			}
		}

		// Token: 0x17000FB8 RID: 4024
		// (get) Token: 0x060027C8 RID: 10184 RVA: 0x00099858 File Offset: 0x00097A58
		// (set) Token: 0x060027C9 RID: 10185 RVA: 0x00099875 File Offset: 0x00097A75
		[Bindable(true)]
		[XmlAttribute("LuuMau")]
		public byte? LuuMau
		{
			get
			{
				return base.GetColumnValue<byte?>(KnChidinhXn.Columns.LuuMau);
			}
			set
			{
				base.SetColumnValue(KnChidinhXn.Columns.LuuMau, value);
			}
		}

		// Token: 0x17000FB9 RID: 4025
		// (get) Token: 0x060027CA RID: 10186 RVA: 0x0009988C File Offset: 0x00097A8C
		// (set) Token: 0x060027CB RID: 10187 RVA: 0x000998A9 File Offset: 0x00097AA9
		[XmlAttribute("DkLuumau")]
		[Bindable(true)]
		public string DkLuumau
		{
			get
			{
				return base.GetColumnValue<string>(KnChidinhXn.Columns.DkLuumau);
			}
			set
			{
				base.SetColumnValue(KnChidinhXn.Columns.DkLuumau, value);
			}
		}

		// Token: 0x17000FBA RID: 4026
		// (get) Token: 0x060027CC RID: 10188 RVA: 0x000998BC File Offset: 0x00097ABC
		// (set) Token: 0x060027CD RID: 10189 RVA: 0x000998D9 File Offset: 0x00097AD9
		[XmlAttribute("NgayluuMau")]
		[Bindable(true)]
		public DateTime? NgayluuMau
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KnChidinhXn.Columns.NgayluuMau);
			}
			set
			{
				base.SetColumnValue(KnChidinhXn.Columns.NgayluuMau, value);
			}
		}

		// Token: 0x17000FBB RID: 4027
		// (get) Token: 0x060027CE RID: 10190 RVA: 0x000998F0 File Offset: 0x00097AF0
		// (set) Token: 0x060027CF RID: 10191 RVA: 0x0009990D File Offset: 0x00097B0D
		[Bindable(true)]
		[XmlAttribute("ThanhlyMau")]
		public byte? ThanhlyMau
		{
			get
			{
				return base.GetColumnValue<byte?>(KnChidinhXn.Columns.ThanhlyMau);
			}
			set
			{
				base.SetColumnValue(KnChidinhXn.Columns.ThanhlyMau, value);
			}
		}

		// Token: 0x17000FBC RID: 4028
		// (get) Token: 0x060027D0 RID: 10192 RVA: 0x00099924 File Offset: 0x00097B24
		// (set) Token: 0x060027D1 RID: 10193 RVA: 0x00099941 File Offset: 0x00097B41
		[XmlAttribute("NguoiThanhly")]
		[Bindable(true)]
		public string NguoiThanhly
		{
			get
			{
				return base.GetColumnValue<string>(KnChidinhXn.Columns.NguoiThanhly);
			}
			set
			{
				base.SetColumnValue(KnChidinhXn.Columns.NguoiThanhly, value);
			}
		}

		// Token: 0x17000FBD RID: 4029
		// (get) Token: 0x060027D2 RID: 10194 RVA: 0x00099954 File Offset: 0x00097B54
		// (set) Token: 0x060027D3 RID: 10195 RVA: 0x00099971 File Offset: 0x00097B71
		[XmlAttribute("NgayThanhly")]
		[Bindable(true)]
		public DateTime? NgayThanhly
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KnChidinhXn.Columns.NgayThanhly);
			}
			set
			{
				base.SetColumnValue(KnChidinhXn.Columns.NgayThanhly, value);
			}
		}

		// Token: 0x17000FBE RID: 4030
		// (get) Token: 0x060027D4 RID: 10196 RVA: 0x00099988 File Offset: 0x00097B88
		// (set) Token: 0x060027D5 RID: 10197 RVA: 0x000999A5 File Offset: 0x00097BA5
		[Bindable(true)]
		[XmlAttribute("MotaThem")]
		public string MotaThem
		{
			get
			{
				return base.GetColumnValue<string>(KnChidinhXn.Columns.MotaThem);
			}
			set
			{
				base.SetColumnValue(KnChidinhXn.Columns.MotaThem, value);
			}
		}

		// Token: 0x17000FBF RID: 4031
		// (get) Token: 0x060027D6 RID: 10198 RVA: 0x000999B8 File Offset: 0x00097BB8
		// (set) Token: 0x060027D7 RID: 10199 RVA: 0x000999D5 File Offset: 0x00097BD5
		[XmlAttribute("NgayhenTrakq")]
		[Bindable(true)]
		public DateTime? NgayhenTrakq
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KnChidinhXn.Columns.NgayhenTrakq);
			}
			set
			{
				base.SetColumnValue(KnChidinhXn.Columns.NgayhenTrakq, value);
			}
		}

		// Token: 0x17000FC0 RID: 4032
		// (get) Token: 0x060027D8 RID: 10200 RVA: 0x000999EC File Offset: 0x00097BEC
		// (set) Token: 0x060027D9 RID: 10201 RVA: 0x00099A09 File Offset: 0x00097C09
		[Bindable(true)]
		[XmlAttribute("NguoiTrakq")]
		public string NguoiTrakq
		{
			get
			{
				return base.GetColumnValue<string>(KnChidinhXn.Columns.NguoiTrakq);
			}
			set
			{
				base.SetColumnValue(KnChidinhXn.Columns.NguoiTrakq, value);
			}
		}

		// Token: 0x17000FC1 RID: 4033
		// (get) Token: 0x060027DA RID: 10202 RVA: 0x00099A1C File Offset: 0x00097C1C
		// (set) Token: 0x060027DB RID: 10203 RVA: 0x00099A39 File Offset: 0x00097C39
		[Bindable(true)]
		[XmlAttribute("NgayTrakq")]
		public DateTime? NgayTrakq
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KnChidinhXn.Columns.NgayTrakq);
			}
			set
			{
				base.SetColumnValue(KnChidinhXn.Columns.NgayTrakq, value);
			}
		}

		// Token: 0x17000FC2 RID: 4034
		// (get) Token: 0x060027DC RID: 10204 RVA: 0x00099A50 File Offset: 0x00097C50
		// (set) Token: 0x060027DD RID: 10205 RVA: 0x00099A6D File Offset: 0x00097C6D
		[Bindable(true)]
		[XmlAttribute("TrangthaiIn")]
		public byte? TrangthaiIn
		{
			get
			{
				return base.GetColumnValue<byte?>(KnChidinhXn.Columns.TrangthaiIn);
			}
			set
			{
				base.SetColumnValue(KnChidinhXn.Columns.TrangthaiIn, value);
			}
		}

		// Token: 0x17000FC3 RID: 4035
		// (get) Token: 0x060027DE RID: 10206 RVA: 0x00099A84 File Offset: 0x00097C84
		// (set) Token: 0x060027DF RID: 10207 RVA: 0x00099AA1 File Offset: 0x00097CA1
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(KnChidinhXn.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(KnChidinhXn.Columns.NguoiTao, value);
			}
		}

		// Token: 0x17000FC4 RID: 4036
		// (get) Token: 0x060027E0 RID: 10208 RVA: 0x00099AB4 File Offset: 0x00097CB4
		// (set) Token: 0x060027E1 RID: 10209 RVA: 0x00099AD1 File Offset: 0x00097CD1
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
		public DateTime? NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KnChidinhXn.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(KnChidinhXn.Columns.NgayTao, value);
			}
		}

		// Token: 0x17000FC5 RID: 4037
		// (get) Token: 0x060027E2 RID: 10210 RVA: 0x00099AE8 File Offset: 0x00097CE8
		// (set) Token: 0x060027E3 RID: 10211 RVA: 0x00099B05 File Offset: 0x00097D05
		[Bindable(true)]
		[XmlAttribute("IpMaytao")]
		public string IpMaytao
		{
			get
			{
				return base.GetColumnValue<string>(KnChidinhXn.Columns.IpMaytao);
			}
			set
			{
				base.SetColumnValue(KnChidinhXn.Columns.IpMaytao, value);
			}
		}

		// Token: 0x17000FC6 RID: 4038
		// (get) Token: 0x060027E4 RID: 10212 RVA: 0x00099B18 File Offset: 0x00097D18
		// (set) Token: 0x060027E5 RID: 10213 RVA: 0x00099B35 File Offset: 0x00097D35
		[XmlAttribute("NguoiSua")]
		[Bindable(true)]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(KnChidinhXn.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(KnChidinhXn.Columns.NguoiSua, value);
			}
		}

		// Token: 0x17000FC7 RID: 4039
		// (get) Token: 0x060027E6 RID: 10214 RVA: 0x00099B48 File Offset: 0x00097D48
		// (set) Token: 0x060027E7 RID: 10215 RVA: 0x00099B65 File Offset: 0x00097D65
		[XmlAttribute("NgaySua")]
		[Bindable(true)]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KnChidinhXn.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(KnChidinhXn.Columns.NgaySua, value);
			}
		}

		// Token: 0x17000FC8 RID: 4040
		// (get) Token: 0x060027E8 RID: 10216 RVA: 0x00099B7C File Offset: 0x00097D7C
		// (set) Token: 0x060027E9 RID: 10217 RVA: 0x00099B99 File Offset: 0x00097D99
		[Bindable(true)]
		[XmlAttribute("IpMaysua")]
		public string IpMaysua
		{
			get
			{
				return base.GetColumnValue<string>(KnChidinhXn.Columns.IpMaysua);
			}
			set
			{
				base.SetColumnValue(KnChidinhXn.Columns.IpMaysua, value);
			}
		}

		// Token: 0x17000FC9 RID: 4041
		// (get) Token: 0x060027EA RID: 10218 RVA: 0x00099BAC File Offset: 0x00097DAC
		// (set) Token: 0x060027EB RID: 10219 RVA: 0x00099BC9 File Offset: 0x00097DC9
		[Bindable(true)]
		[XmlAttribute("LastAction")]
		public string LastAction
		{
			get
			{
				return base.GetColumnValue<string>(KnChidinhXn.Columns.LastAction);
			}
			set
			{
				base.SetColumnValue(KnChidinhXn.Columns.LastAction, value);
			}
		}

		// Token: 0x17000FCA RID: 4042
		// (get) Token: 0x060027EC RID: 10220 RVA: 0x00099BDC File Offset: 0x00097DDC
		// (set) Token: 0x060027ED RID: 10221 RVA: 0x00099BF9 File Offset: 0x00097DF9
		[Bindable(true)]
		[XmlAttribute("LuongmauThauphu")]
		public decimal? LuongmauThauphu
		{
			get
			{
				return base.GetColumnValue<decimal?>(KnChidinhXn.Columns.LuongmauThauphu);
			}
			set
			{
				base.SetColumnValue(KnChidinhXn.Columns.LuongmauThauphu, value);
			}
		}

		// Token: 0x17000FCB RID: 4043
		// (get) Token: 0x060027EE RID: 10222 RVA: 0x00099C10 File Offset: 0x00097E10
		// (set) Token: 0x060027EF RID: 10223 RVA: 0x00099C2D File Offset: 0x00097E2D
		[XmlAttribute("NguoinhanThauphu")]
		[Bindable(true)]
		public string NguoinhanThauphu
		{
			get
			{
				return base.GetColumnValue<string>(KnChidinhXn.Columns.NguoinhanThauphu);
			}
			set
			{
				base.SetColumnValue(KnChidinhXn.Columns.NguoinhanThauphu, value);
			}
		}

		// Token: 0x17000FCC RID: 4044
		// (get) Token: 0x060027F0 RID: 10224 RVA: 0x00099C40 File Offset: 0x00097E40
		// (set) Token: 0x060027F1 RID: 10225 RVA: 0x00099C5D File Offset: 0x00097E5D
		[XmlAttribute("NguoigiaoVisinh")]
		[Bindable(true)]
		public string NguoigiaoVisinh
		{
			get
			{
				return base.GetColumnValue<string>(KnChidinhXn.Columns.NguoigiaoVisinh);
			}
			set
			{
				base.SetColumnValue(KnChidinhXn.Columns.NguoigiaoVisinh, value);
			}
		}

		// Token: 0x17000FCD RID: 4045
		// (get) Token: 0x060027F2 RID: 10226 RVA: 0x00099C70 File Offset: 0x00097E70
		// (set) Token: 0x060027F3 RID: 10227 RVA: 0x00099C8D File Offset: 0x00097E8D
		[XmlAttribute("NguoigiaoHoaly")]
		[Bindable(true)]
		public string NguoigiaoHoaly
		{
			get
			{
				return base.GetColumnValue<string>(KnChidinhXn.Columns.NguoigiaoHoaly);
			}
			set
			{
				base.SetColumnValue(KnChidinhXn.Columns.NguoigiaoHoaly, value);
			}
		}

		// Token: 0x17000FCE RID: 4046
		// (get) Token: 0x060027F4 RID: 10228 RVA: 0x00099CA0 File Offset: 0x00097EA0
		// (set) Token: 0x060027F5 RID: 10229 RVA: 0x00099CBD File Offset: 0x00097EBD
		[XmlAttribute("NguoigiaoThauphu")]
		[Bindable(true)]
		public string NguoigiaoThauphu
		{
			get
			{
				return base.GetColumnValue<string>(KnChidinhXn.Columns.NguoigiaoThauphu);
			}
			set
			{
				base.SetColumnValue(KnChidinhXn.Columns.NguoigiaoThauphu, value);
			}
		}

		// Token: 0x060027F6 RID: 10230 RVA: 0x00099CD0 File Offset: 0x00097ED0
		public static void Insert(long varIdKhachhang, string varMaDangky, DateTime varNgayChidinh, short? varTrangThai, short? varTrangthaiThanhtoan, DateTime? varNgayThanhtoan, string varBarcode, string varMaBenhpham, string varMaChidinh, byte? varUuTien, string varMotaMau, string varNguoigiaoMau, string varNguoinhanMau, DateTime? varNgaygiaoMau, string varTinhtrangMau, byte? varSosanhQcvn, decimal? varLuongmauThetich, decimal? varLuongmauHoaly, string varNguoinhanHoaly, decimal? varLuongmauVisinh, string varNguoinhanVisinh, byte? varDagiaoMau, byte? varLuuMau, string varDkLuumau, DateTime? varNgayluuMau, byte? varThanhlyMau, string varNguoiThanhly, DateTime? varNgayThanhly, string varMotaThem, DateTime? varNgayhenTrakq, string varNguoiTrakq, DateTime? varNgayTrakq, byte? varTrangthaiIn, string varNguoiTao, DateTime? varNgayTao, string varIpMaytao, string varNguoiSua, DateTime? varNgaySua, string varIpMaysua, string varLastAction, decimal? varLuongmauThauphu, string varNguoinhanThauphu, string varNguoigiaoVisinh, string varNguoigiaoHoaly, string varNguoigiaoThauphu)
		{
			KnChidinhXn knChidinhXn = new KnChidinhXn();
			knChidinhXn.IdKhachhang = varIdKhachhang;
			knChidinhXn.MaDangky = varMaDangky;
			knChidinhXn.NgayChidinh = varNgayChidinh;
			knChidinhXn.TrangThai = varTrangThai;
			knChidinhXn.TrangthaiThanhtoan = varTrangthaiThanhtoan;
			knChidinhXn.NgayThanhtoan = varNgayThanhtoan;
			knChidinhXn.Barcode = varBarcode;
			knChidinhXn.MaBenhpham = varMaBenhpham;
			knChidinhXn.MaChidinh = varMaChidinh;
			knChidinhXn.UuTien = varUuTien;
			knChidinhXn.MotaMau = varMotaMau;
			knChidinhXn.NguoigiaoMau = varNguoigiaoMau;
			knChidinhXn.NguoinhanMau = varNguoinhanMau;
			knChidinhXn.NgaygiaoMau = varNgaygiaoMau;
			knChidinhXn.TinhtrangMau = varTinhtrangMau;
			knChidinhXn.SosanhQcvn = varSosanhQcvn;
			knChidinhXn.LuongmauThetich = varLuongmauThetich;
			knChidinhXn.LuongmauHoaly = varLuongmauHoaly;
			knChidinhXn.NguoinhanHoaly = varNguoinhanHoaly;
			knChidinhXn.LuongmauVisinh = varLuongmauVisinh;
			knChidinhXn.NguoinhanVisinh = varNguoinhanVisinh;
			knChidinhXn.DagiaoMau = varDagiaoMau;
			knChidinhXn.LuuMau = varLuuMau;
			knChidinhXn.DkLuumau = varDkLuumau;
			knChidinhXn.NgayluuMau = varNgayluuMau;
			knChidinhXn.ThanhlyMau = varThanhlyMau;
			knChidinhXn.NguoiThanhly = varNguoiThanhly;
			knChidinhXn.NgayThanhly = varNgayThanhly;
			knChidinhXn.MotaThem = varMotaThem;
			knChidinhXn.NgayhenTrakq = varNgayhenTrakq;
			knChidinhXn.NguoiTrakq = varNguoiTrakq;
			knChidinhXn.NgayTrakq = varNgayTrakq;
			knChidinhXn.TrangthaiIn = varTrangthaiIn;
			knChidinhXn.NguoiTao = varNguoiTao;
			knChidinhXn.NgayTao = varNgayTao;
			knChidinhXn.IpMaytao = varIpMaytao;
			knChidinhXn.NguoiSua = varNguoiSua;
			knChidinhXn.NgaySua = varNgaySua;
			knChidinhXn.IpMaysua = varIpMaysua;
			knChidinhXn.LastAction = varLastAction;
			knChidinhXn.LuongmauThauphu = varLuongmauThauphu;
			knChidinhXn.NguoinhanThauphu = varNguoinhanThauphu;
			knChidinhXn.NguoigiaoVisinh = varNguoigiaoVisinh;
			knChidinhXn.NguoigiaoHoaly = varNguoigiaoHoaly;
			knChidinhXn.NguoigiaoThauphu = varNguoigiaoThauphu;
			if (HttpContext.Current != null)
			{
				knChidinhXn.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				knChidinhXn.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x060027F7 RID: 10231 RVA: 0x00099EB4 File Offset: 0x000980B4
		public static void Update(long varIdChidinh, long varIdKhachhang, string varMaDangky, DateTime varNgayChidinh, short? varTrangThai, short? varTrangthaiThanhtoan, DateTime? varNgayThanhtoan, string varBarcode, string varMaBenhpham, string varMaChidinh, byte? varUuTien, string varMotaMau, string varNguoigiaoMau, string varNguoinhanMau, DateTime? varNgaygiaoMau, string varTinhtrangMau, byte? varSosanhQcvn, decimal? varLuongmauThetich, decimal? varLuongmauHoaly, string varNguoinhanHoaly, decimal? varLuongmauVisinh, string varNguoinhanVisinh, byte? varDagiaoMau, byte? varLuuMau, string varDkLuumau, DateTime? varNgayluuMau, byte? varThanhlyMau, string varNguoiThanhly, DateTime? varNgayThanhly, string varMotaThem, DateTime? varNgayhenTrakq, string varNguoiTrakq, DateTime? varNgayTrakq, byte? varTrangthaiIn, string varNguoiTao, DateTime? varNgayTao, string varIpMaytao, string varNguoiSua, DateTime? varNgaySua, string varIpMaysua, string varLastAction, decimal? varLuongmauThauphu, string varNguoinhanThauphu, string varNguoigiaoVisinh, string varNguoigiaoHoaly, string varNguoigiaoThauphu)
		{
			KnChidinhXn knChidinhXn = new KnChidinhXn();
			knChidinhXn.IdChidinh = varIdChidinh;
			knChidinhXn.IdKhachhang = varIdKhachhang;
			knChidinhXn.MaDangky = varMaDangky;
			knChidinhXn.NgayChidinh = varNgayChidinh;
			knChidinhXn.TrangThai = varTrangThai;
			knChidinhXn.TrangthaiThanhtoan = varTrangthaiThanhtoan;
			knChidinhXn.NgayThanhtoan = varNgayThanhtoan;
			knChidinhXn.Barcode = varBarcode;
			knChidinhXn.MaBenhpham = varMaBenhpham;
			knChidinhXn.MaChidinh = varMaChidinh;
			knChidinhXn.UuTien = varUuTien;
			knChidinhXn.MotaMau = varMotaMau;
			knChidinhXn.NguoigiaoMau = varNguoigiaoMau;
			knChidinhXn.NguoinhanMau = varNguoinhanMau;
			knChidinhXn.NgaygiaoMau = varNgaygiaoMau;
			knChidinhXn.TinhtrangMau = varTinhtrangMau;
			knChidinhXn.SosanhQcvn = varSosanhQcvn;
			knChidinhXn.LuongmauThetich = varLuongmauThetich;
			knChidinhXn.LuongmauHoaly = varLuongmauHoaly;
			knChidinhXn.NguoinhanHoaly = varNguoinhanHoaly;
			knChidinhXn.LuongmauVisinh = varLuongmauVisinh;
			knChidinhXn.NguoinhanVisinh = varNguoinhanVisinh;
			knChidinhXn.DagiaoMau = varDagiaoMau;
			knChidinhXn.LuuMau = varLuuMau;
			knChidinhXn.DkLuumau = varDkLuumau;
			knChidinhXn.NgayluuMau = varNgayluuMau;
			knChidinhXn.ThanhlyMau = varThanhlyMau;
			knChidinhXn.NguoiThanhly = varNguoiThanhly;
			knChidinhXn.NgayThanhly = varNgayThanhly;
			knChidinhXn.MotaThem = varMotaThem;
			knChidinhXn.NgayhenTrakq = varNgayhenTrakq;
			knChidinhXn.NguoiTrakq = varNguoiTrakq;
			knChidinhXn.NgayTrakq = varNgayTrakq;
			knChidinhXn.TrangthaiIn = varTrangthaiIn;
			knChidinhXn.NguoiTao = varNguoiTao;
			knChidinhXn.NgayTao = varNgayTao;
			knChidinhXn.IpMaytao = varIpMaytao;
			knChidinhXn.NguoiSua = varNguoiSua;
			knChidinhXn.NgaySua = varNgaySua;
			knChidinhXn.IpMaysua = varIpMaysua;
			knChidinhXn.LastAction = varLastAction;
			knChidinhXn.LuongmauThauphu = varLuongmauThauphu;
			knChidinhXn.NguoinhanThauphu = varNguoinhanThauphu;
			knChidinhXn.NguoigiaoVisinh = varNguoigiaoVisinh;
			knChidinhXn.NguoigiaoHoaly = varNguoigiaoHoaly;
			knChidinhXn.NguoigiaoThauphu = varNguoigiaoThauphu;
			knChidinhXn.IsNew = false;
			if (HttpContext.Current != null)
			{
				knChidinhXn.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				knChidinhXn.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000FCF RID: 4047
		// (get) Token: 0x060027F8 RID: 10232 RVA: 0x0009A0AC File Offset: 0x000982AC
		public static TableSchema.TableColumn IdChidinhColumn
		{
			get
			{
				return KnChidinhXn.Schema.Columns[0];
			}
		}

		// Token: 0x17000FD0 RID: 4048
		// (get) Token: 0x060027F9 RID: 10233 RVA: 0x0009A0D0 File Offset: 0x000982D0
		public static TableSchema.TableColumn IdKhachhangColumn
		{
			get
			{
				return KnChidinhXn.Schema.Columns[1];
			}
		}

		// Token: 0x17000FD1 RID: 4049
		// (get) Token: 0x060027FA RID: 10234 RVA: 0x0009A0F4 File Offset: 0x000982F4
		public static TableSchema.TableColumn MaDangkyColumn
		{
			get
			{
				return KnChidinhXn.Schema.Columns[2];
			}
		}

		// Token: 0x17000FD2 RID: 4050
		// (get) Token: 0x060027FB RID: 10235 RVA: 0x0009A118 File Offset: 0x00098318
		public static TableSchema.TableColumn NgayChidinhColumn
		{
			get
			{
				return KnChidinhXn.Schema.Columns[3];
			}
		}

		// Token: 0x17000FD3 RID: 4051
		// (get) Token: 0x060027FC RID: 10236 RVA: 0x0009A13C File Offset: 0x0009833C
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return KnChidinhXn.Schema.Columns[4];
			}
		}

		// Token: 0x17000FD4 RID: 4052
		// (get) Token: 0x060027FD RID: 10237 RVA: 0x0009A160 File Offset: 0x00098360
		public static TableSchema.TableColumn TrangthaiThanhtoanColumn
		{
			get
			{
				return KnChidinhXn.Schema.Columns[5];
			}
		}

		// Token: 0x17000FD5 RID: 4053
		// (get) Token: 0x060027FE RID: 10238 RVA: 0x0009A184 File Offset: 0x00098384
		public static TableSchema.TableColumn NgayThanhtoanColumn
		{
			get
			{
				return KnChidinhXn.Schema.Columns[6];
			}
		}

		// Token: 0x17000FD6 RID: 4054
		// (get) Token: 0x060027FF RID: 10239 RVA: 0x0009A1A8 File Offset: 0x000983A8
		public static TableSchema.TableColumn BarcodeColumn
		{
			get
			{
				return KnChidinhXn.Schema.Columns[7];
			}
		}

		// Token: 0x17000FD7 RID: 4055
		// (get) Token: 0x06002800 RID: 10240 RVA: 0x0009A1CC File Offset: 0x000983CC
		public static TableSchema.TableColumn MaBenhphamColumn
		{
			get
			{
				return KnChidinhXn.Schema.Columns[8];
			}
		}

		// Token: 0x17000FD8 RID: 4056
		// (get) Token: 0x06002801 RID: 10241 RVA: 0x0009A1F0 File Offset: 0x000983F0
		public static TableSchema.TableColumn MaChidinhColumn
		{
			get
			{
				return KnChidinhXn.Schema.Columns[9];
			}
		}

		// Token: 0x17000FD9 RID: 4057
		// (get) Token: 0x06002802 RID: 10242 RVA: 0x0009A214 File Offset: 0x00098414
		public static TableSchema.TableColumn UuTienColumn
		{
			get
			{
				return KnChidinhXn.Schema.Columns[10];
			}
		}

		// Token: 0x17000FDA RID: 4058
		// (get) Token: 0x06002803 RID: 10243 RVA: 0x0009A238 File Offset: 0x00098438
		public static TableSchema.TableColumn MotaMauColumn
		{
			get
			{
				return KnChidinhXn.Schema.Columns[11];
			}
		}

		// Token: 0x17000FDB RID: 4059
		// (get) Token: 0x06002804 RID: 10244 RVA: 0x0009A25C File Offset: 0x0009845C
		public static TableSchema.TableColumn NguoigiaoMauColumn
		{
			get
			{
				return KnChidinhXn.Schema.Columns[12];
			}
		}

		// Token: 0x17000FDC RID: 4060
		// (get) Token: 0x06002805 RID: 10245 RVA: 0x0009A280 File Offset: 0x00098480
		public static TableSchema.TableColumn NguoinhanMauColumn
		{
			get
			{
				return KnChidinhXn.Schema.Columns[13];
			}
		}

		// Token: 0x17000FDD RID: 4061
		// (get) Token: 0x06002806 RID: 10246 RVA: 0x0009A2A4 File Offset: 0x000984A4
		public static TableSchema.TableColumn NgaygiaoMauColumn
		{
			get
			{
				return KnChidinhXn.Schema.Columns[14];
			}
		}

		// Token: 0x17000FDE RID: 4062
		// (get) Token: 0x06002807 RID: 10247 RVA: 0x0009A2C8 File Offset: 0x000984C8
		public static TableSchema.TableColumn TinhtrangMauColumn
		{
			get
			{
				return KnChidinhXn.Schema.Columns[15];
			}
		}

		// Token: 0x17000FDF RID: 4063
		// (get) Token: 0x06002808 RID: 10248 RVA: 0x0009A2EC File Offset: 0x000984EC
		public static TableSchema.TableColumn SosanhQcvnColumn
		{
			get
			{
				return KnChidinhXn.Schema.Columns[16];
			}
		}

		// Token: 0x17000FE0 RID: 4064
		// (get) Token: 0x06002809 RID: 10249 RVA: 0x0009A310 File Offset: 0x00098510
		public static TableSchema.TableColumn LuongmauThetichColumn
		{
			get
			{
				return KnChidinhXn.Schema.Columns[17];
			}
		}

		// Token: 0x17000FE1 RID: 4065
		// (get) Token: 0x0600280A RID: 10250 RVA: 0x0009A334 File Offset: 0x00098534
		public static TableSchema.TableColumn LuongmauHoalyColumn
		{
			get
			{
				return KnChidinhXn.Schema.Columns[18];
			}
		}

		// Token: 0x17000FE2 RID: 4066
		// (get) Token: 0x0600280B RID: 10251 RVA: 0x0009A358 File Offset: 0x00098558
		public static TableSchema.TableColumn NguoinhanHoalyColumn
		{
			get
			{
				return KnChidinhXn.Schema.Columns[19];
			}
		}

		// Token: 0x17000FE3 RID: 4067
		// (get) Token: 0x0600280C RID: 10252 RVA: 0x0009A37C File Offset: 0x0009857C
		public static TableSchema.TableColumn LuongmauVisinhColumn
		{
			get
			{
				return KnChidinhXn.Schema.Columns[20];
			}
		}

		// Token: 0x17000FE4 RID: 4068
		// (get) Token: 0x0600280D RID: 10253 RVA: 0x0009A3A0 File Offset: 0x000985A0
		public static TableSchema.TableColumn NguoinhanVisinhColumn
		{
			get
			{
				return KnChidinhXn.Schema.Columns[21];
			}
		}

		// Token: 0x17000FE5 RID: 4069
		// (get) Token: 0x0600280E RID: 10254 RVA: 0x0009A3C4 File Offset: 0x000985C4
		public static TableSchema.TableColumn DagiaoMauColumn
		{
			get
			{
				return KnChidinhXn.Schema.Columns[22];
			}
		}

		// Token: 0x17000FE6 RID: 4070
		// (get) Token: 0x0600280F RID: 10255 RVA: 0x0009A3E8 File Offset: 0x000985E8
		public static TableSchema.TableColumn LuuMauColumn
		{
			get
			{
				return KnChidinhXn.Schema.Columns[23];
			}
		}

		// Token: 0x17000FE7 RID: 4071
		// (get) Token: 0x06002810 RID: 10256 RVA: 0x0009A40C File Offset: 0x0009860C
		public static TableSchema.TableColumn DkLuumauColumn
		{
			get
			{
				return KnChidinhXn.Schema.Columns[24];
			}
		}

		// Token: 0x17000FE8 RID: 4072
		// (get) Token: 0x06002811 RID: 10257 RVA: 0x0009A430 File Offset: 0x00098630
		public static TableSchema.TableColumn NgayluuMauColumn
		{
			get
			{
				return KnChidinhXn.Schema.Columns[25];
			}
		}

		// Token: 0x17000FE9 RID: 4073
		// (get) Token: 0x06002812 RID: 10258 RVA: 0x0009A454 File Offset: 0x00098654
		public static TableSchema.TableColumn ThanhlyMauColumn
		{
			get
			{
				return KnChidinhXn.Schema.Columns[26];
			}
		}

		// Token: 0x17000FEA RID: 4074
		// (get) Token: 0x06002813 RID: 10259 RVA: 0x0009A478 File Offset: 0x00098678
		public static TableSchema.TableColumn NguoiThanhlyColumn
		{
			get
			{
				return KnChidinhXn.Schema.Columns[27];
			}
		}

		// Token: 0x17000FEB RID: 4075
		// (get) Token: 0x06002814 RID: 10260 RVA: 0x0009A49C File Offset: 0x0009869C
		public static TableSchema.TableColumn NgayThanhlyColumn
		{
			get
			{
				return KnChidinhXn.Schema.Columns[28];
			}
		}

		// Token: 0x17000FEC RID: 4076
		// (get) Token: 0x06002815 RID: 10261 RVA: 0x0009A4C0 File Offset: 0x000986C0
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return KnChidinhXn.Schema.Columns[29];
			}
		}

		// Token: 0x17000FED RID: 4077
		// (get) Token: 0x06002816 RID: 10262 RVA: 0x0009A4E4 File Offset: 0x000986E4
		public static TableSchema.TableColumn NgayhenTrakqColumn
		{
			get
			{
				return KnChidinhXn.Schema.Columns[30];
			}
		}

		// Token: 0x17000FEE RID: 4078
		// (get) Token: 0x06002817 RID: 10263 RVA: 0x0009A508 File Offset: 0x00098708
		public static TableSchema.TableColumn NguoiTrakqColumn
		{
			get
			{
				return KnChidinhXn.Schema.Columns[31];
			}
		}

		// Token: 0x17000FEF RID: 4079
		// (get) Token: 0x06002818 RID: 10264 RVA: 0x0009A52C File Offset: 0x0009872C
		public static TableSchema.TableColumn NgayTrakqColumn
		{
			get
			{
				return KnChidinhXn.Schema.Columns[32];
			}
		}

		// Token: 0x17000FF0 RID: 4080
		// (get) Token: 0x06002819 RID: 10265 RVA: 0x0009A550 File Offset: 0x00098750
		public static TableSchema.TableColumn TrangthaiInColumn
		{
			get
			{
				return KnChidinhXn.Schema.Columns[33];
			}
		}

		// Token: 0x17000FF1 RID: 4081
		// (get) Token: 0x0600281A RID: 10266 RVA: 0x0009A574 File Offset: 0x00098774
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return KnChidinhXn.Schema.Columns[34];
			}
		}

		// Token: 0x17000FF2 RID: 4082
		// (get) Token: 0x0600281B RID: 10267 RVA: 0x0009A598 File Offset: 0x00098798
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return KnChidinhXn.Schema.Columns[35];
			}
		}

		// Token: 0x17000FF3 RID: 4083
		// (get) Token: 0x0600281C RID: 10268 RVA: 0x0009A5BC File Offset: 0x000987BC
		public static TableSchema.TableColumn IpMaytaoColumn
		{
			get
			{
				return KnChidinhXn.Schema.Columns[36];
			}
		}

		// Token: 0x17000FF4 RID: 4084
		// (get) Token: 0x0600281D RID: 10269 RVA: 0x0009A5E0 File Offset: 0x000987E0
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return KnChidinhXn.Schema.Columns[37];
			}
		}

		// Token: 0x17000FF5 RID: 4085
		// (get) Token: 0x0600281E RID: 10270 RVA: 0x0009A604 File Offset: 0x00098804
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return KnChidinhXn.Schema.Columns[38];
			}
		}

		// Token: 0x17000FF6 RID: 4086
		// (get) Token: 0x0600281F RID: 10271 RVA: 0x0009A628 File Offset: 0x00098828
		public static TableSchema.TableColumn IpMaysuaColumn
		{
			get
			{
				return KnChidinhXn.Schema.Columns[39];
			}
		}

		// Token: 0x17000FF7 RID: 4087
		// (get) Token: 0x06002820 RID: 10272 RVA: 0x0009A64C File Offset: 0x0009884C
		public static TableSchema.TableColumn LastActionColumn
		{
			get
			{
				return KnChidinhXn.Schema.Columns[40];
			}
		}

		// Token: 0x17000FF8 RID: 4088
		// (get) Token: 0x06002821 RID: 10273 RVA: 0x0009A670 File Offset: 0x00098870
		public static TableSchema.TableColumn LuongmauThauphuColumn
		{
			get
			{
				return KnChidinhXn.Schema.Columns[41];
			}
		}

		// Token: 0x17000FF9 RID: 4089
		// (get) Token: 0x06002822 RID: 10274 RVA: 0x0009A694 File Offset: 0x00098894
		public static TableSchema.TableColumn NguoinhanThauphuColumn
		{
			get
			{
				return KnChidinhXn.Schema.Columns[42];
			}
		}

		// Token: 0x17000FFA RID: 4090
		// (get) Token: 0x06002823 RID: 10275 RVA: 0x0009A6B8 File Offset: 0x000988B8
		public static TableSchema.TableColumn NguoigiaoVisinhColumn
		{
			get
			{
				return KnChidinhXn.Schema.Columns[43];
			}
		}

		// Token: 0x17000FFB RID: 4091
		// (get) Token: 0x06002824 RID: 10276 RVA: 0x0009A6DC File Offset: 0x000988DC
		public static TableSchema.TableColumn NguoigiaoHoalyColumn
		{
			get
			{
				return KnChidinhXn.Schema.Columns[44];
			}
		}

		// Token: 0x17000FFC RID: 4092
		// (get) Token: 0x06002825 RID: 10277 RVA: 0x0009A700 File Offset: 0x00098900
		public static TableSchema.TableColumn NguoigiaoThauphuColumn
		{
			get
			{
				return KnChidinhXn.Schema.Columns[45];
			}
		}

		// Token: 0x06002826 RID: 10278 RVA: 0x0009A724 File Offset: 0x00098924
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06002827 RID: 10279 RVA: 0x0009A73C File Offset: 0x0009893C
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06002828 RID: 10280 RVA: 0x0009A754 File Offset: 0x00098954
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06002829 RID: 10281 RVA: 0x0009A75C File Offset: 0x0009895C
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600282A RID: 10282 RVA: 0x0009A765 File Offset: 0x00098965
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600282B RID: 10283 RVA: 0x0009A76E File Offset: 0x0009896E
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600282C RID: 10284 RVA: 0x0009A778 File Offset: 0x00098978
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x0600282D RID: 10285 RVA: 0x0009A790 File Offset: 0x00098990
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x0600282E RID: 10286 RVA: 0x0009A7A8 File Offset: 0x000989A8
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x0600282F RID: 10287 RVA: 0x0009A7C0 File Offset: 0x000989C0
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06002830 RID: 10288 RVA: 0x0009A7D8 File Offset: 0x000989D8
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06002831 RID: 10289 RVA: 0x0009A7F0 File Offset: 0x000989F0
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06002832 RID: 10290 RVA: 0x0009A807 File Offset: 0x00098A07
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06002833 RID: 10291 RVA: 0x0009A80F File Offset: 0x00098A0F
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06002834 RID: 10292 RVA: 0x0009A817 File Offset: 0x00098A17
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06002835 RID: 10293 RVA: 0x0009A820 File Offset: 0x00098A20
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06002836 RID: 10294 RVA: 0x0009A838 File Offset: 0x00098A38
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06002837 RID: 10295 RVA: 0x0009A850 File Offset: 0x00098A50
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06002838 RID: 10296 RVA: 0x0009A868 File Offset: 0x00098A68
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06002839 RID: 10297 RVA: 0x0009A87F File Offset: 0x00098A7F
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x0600283A RID: 10298 RVA: 0x0009A88C File Offset: 0x00098A8C
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x0600283B RID: 10299 RVA: 0x0009A8A4 File Offset: 0x00098AA4
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x0600283C RID: 10300 RVA: 0x0009A8BC File Offset: 0x00098ABC
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x0600283D RID: 10301 RVA: 0x0009A8D4 File Offset: 0x00098AD4
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x0600283E RID: 10302 RVA: 0x0009A8EC File Offset: 0x00098AEC
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x0600283F RID: 10303 RVA: 0x0009A904 File Offset: 0x00098B04
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06002840 RID: 10304 RVA: 0x0009A910 File Offset: 0x00098B10
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06002841 RID: 10305 RVA: 0x0009A927 File Offset: 0x00098B27
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06002842 RID: 10306 RVA: 0x0009A930 File Offset: 0x00098B30
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06002843 RID: 10307 RVA: 0x0009A93C File Offset: 0x00098B3C
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06002844 RID: 10308 RVA: 0x0009A953 File Offset: 0x00098B53
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06002845 RID: 10309 RVA: 0x0009A95B File Offset: 0x00098B5B
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06002846 RID: 10310 RVA: 0x0009A963 File Offset: 0x00098B63
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06002847 RID: 10311 RVA: 0x0009A96C File Offset: 0x00098B6C
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06002848 RID: 10312 RVA: 0x0009A983 File Offset: 0x00098B83
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06002849 RID: 10313 RVA: 0x0009A98C File Offset: 0x00098B8C
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x0600284A RID: 10314 RVA: 0x0009A9A3 File Offset: 0x00098BA3
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x0600284B RID: 10315 RVA: 0x0009A9AC File Offset: 0x00098BAC
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x0600284C RID: 10316 RVA: 0x0009A9C4 File Offset: 0x00098BC4
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x0600284D RID: 10317 RVA: 0x0009A9DC File Offset: 0x00098BDC
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000124 RID: 292
		public struct Columns
		{
			// Token: 0x04000893 RID: 2195
			public static string IdChidinh = "id_chidinh";

			// Token: 0x04000894 RID: 2196
			public static string IdKhachhang = "id_khachhang";

			// Token: 0x04000895 RID: 2197
			public static string MaDangky = "ma_dangky";

			// Token: 0x04000896 RID: 2198
			public static string NgayChidinh = "ngay_chidinh";

			// Token: 0x04000897 RID: 2199
			public static string TrangThai = "trang_thai";

			// Token: 0x04000898 RID: 2200
			public static string TrangthaiThanhtoan = "trangthai_thanhtoan";

			// Token: 0x04000899 RID: 2201
			public static string NgayThanhtoan = "ngay_thanhtoan";

			// Token: 0x0400089A RID: 2202
			public static string Barcode = "barcode";

			// Token: 0x0400089B RID: 2203
			public static string MaBenhpham = "ma_benhpham";

			// Token: 0x0400089C RID: 2204
			public static string MaChidinh = "ma_chidinh";

			// Token: 0x0400089D RID: 2205
			public static string UuTien = "uu_tien";

			// Token: 0x0400089E RID: 2206
			public static string MotaMau = "mota_mau";

			// Token: 0x0400089F RID: 2207
			public static string NguoigiaoMau = "nguoigiao_mau";

			// Token: 0x040008A0 RID: 2208
			public static string NguoinhanMau = "nguoinhan_mau";

			// Token: 0x040008A1 RID: 2209
			public static string NgaygiaoMau = "ngaygiao_mau";

			// Token: 0x040008A2 RID: 2210
			public static string TinhtrangMau = "tinhtrang_mau";

			// Token: 0x040008A3 RID: 2211
			public static string SosanhQcvn = "sosanh_qcvn";

			// Token: 0x040008A4 RID: 2212
			public static string LuongmauThetich = "luongmau_thetich";

			// Token: 0x040008A5 RID: 2213
			public static string LuongmauHoaly = "luongmau_hoaly";

			// Token: 0x040008A6 RID: 2214
			public static string NguoinhanHoaly = "nguoinhan_hoaly";

			// Token: 0x040008A7 RID: 2215
			public static string LuongmauVisinh = "luongmau_visinh";

			// Token: 0x040008A8 RID: 2216
			public static string NguoinhanVisinh = "nguoinhan_visinh";

			// Token: 0x040008A9 RID: 2217
			public static string DagiaoMau = "dagiao_mau";

			// Token: 0x040008AA RID: 2218
			public static string LuuMau = "luu_mau";

			// Token: 0x040008AB RID: 2219
			public static string DkLuumau = "dk_luumau";

			// Token: 0x040008AC RID: 2220
			public static string NgayluuMau = "ngayluu_mau";

			// Token: 0x040008AD RID: 2221
			public static string ThanhlyMau = "thanhly_mau";

			// Token: 0x040008AE RID: 2222
			public static string NguoiThanhly = "nguoi_thanhly";

			// Token: 0x040008AF RID: 2223
			public static string NgayThanhly = "ngay_thanhly";

			// Token: 0x040008B0 RID: 2224
			public static string MotaThem = "mota_them";

			// Token: 0x040008B1 RID: 2225
			public static string NgayhenTrakq = "ngayhen_trakq";

			// Token: 0x040008B2 RID: 2226
			public static string NguoiTrakq = "nguoi_trakq";

			// Token: 0x040008B3 RID: 2227
			public static string NgayTrakq = "ngay_trakq";

			// Token: 0x040008B4 RID: 2228
			public static string TrangthaiIn = "trangthai_in";

			// Token: 0x040008B5 RID: 2229
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x040008B6 RID: 2230
			public static string NgayTao = "ngay_tao";

			// Token: 0x040008B7 RID: 2231
			public static string IpMaytao = "ip_maytao";

			// Token: 0x040008B8 RID: 2232
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x040008B9 RID: 2233
			public static string NgaySua = "ngay_sua";

			// Token: 0x040008BA RID: 2234
			public static string IpMaysua = "ip_maysua";

			// Token: 0x040008BB RID: 2235
			public static string LastAction = "last_action";

			// Token: 0x040008BC RID: 2236
			public static string LuongmauThauphu = "luongmau_thauphu";

			// Token: 0x040008BD RID: 2237
			public static string NguoinhanThauphu = "nguoinhan_thauphu";

			// Token: 0x040008BE RID: 2238
			public static string NguoigiaoVisinh = "nguoigiao_visinh";

			// Token: 0x040008BF RID: 2239
			public static string NguoigiaoHoaly = "nguoigiao_hoaly";

			// Token: 0x040008C0 RID: 2240
			public static string NguoigiaoThauphu = "nguoigiao_thauphu";
		}
	}
}
