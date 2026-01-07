using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000147 RID: 327
	[Serializable]
	public class KskLuotkham : ActiveRecord<KskLuotkham>, IActiveRecord, IRecordBase
	{
		// Token: 0x06002BC4 RID: 11204 RVA: 0x000A686C File Offset: 0x000A4A6C
		public KskLuotkham()
		{
			KskLuotkham.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06002BC5 RID: 11205 RVA: 0x000A688B File Offset: 0x000A4A8B
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06002BC6 RID: 11206 RVA: 0x000A6898 File Offset: 0x000A4A98
		public KskLuotkham(bool useDatabaseDefaults)
		{
			KskLuotkham.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06002BC7 RID: 11207 RVA: 0x000A68CA File Offset: 0x000A4ACA
		public KskLuotkham(object keyID)
		{
			KskLuotkham.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06002BC8 RID: 11208 RVA: 0x000A68EA File Offset: 0x000A4AEA
		public KskLuotkham(string columnName, object columnValue)
		{
			KskLuotkham.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06002BC9 RID: 11209 RVA: 0x000A690B File Offset: 0x000A4B0B
		protected static void SetSQLProps()
		{
			KskLuotkham.GetTableSchema();
		}

		// Token: 0x06002BCA RID: 11210 RVA: 0x000A6914 File Offset: 0x000A4B14
		public static Query CreateQuery()
		{
			return new Query(KskLuotkham.Schema);
		}

		// Token: 0x17001104 RID: 4356
		// (get) Token: 0x06002BCB RID: 11211 RVA: 0x000A6930 File Offset: 0x000A4B30
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<KskLuotkham>.BaseSchema == null)
				{
					KskLuotkham.SetSQLProps();
				}
				return RecordBase<KskLuotkham>.BaseSchema;
			}
		}

		// Token: 0x06002BCC RID: 11212 RVA: 0x000A695C File Offset: 0x000A4B5C
		private static void GetTableSchema()
		{
			if (!RecordBase<KskLuotkham>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("ksk_luotkham", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "MaLuotkham";
				tableColumn.DataType = DbType.String;
				tableColumn.MaxLength = 20;
				tableColumn.AutoIncrement = false;
				tableColumn.IsNullable = false;
				tableColumn.IsPrimaryKey = true;
				tableColumn.IsForeignKey = false;
				tableColumn.IsReadOnly = false;
				tableColumn.DefaultSetting = "";
				tableColumn.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn);
				TableSchema.TableColumn tableColumn2 = new TableSchema.TableColumn(table);
				tableColumn2.ColumnName = "IdNhanVien";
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
				tableColumn3.ColumnName = "MaDangKy";
				tableColumn3.DataType = DbType.String;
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
				tableColumn4.ColumnName = "SoLo";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 50;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "NgayNhap";
				tableColumn5.DataType = DbType.DateTime;
				tableColumn5.MaxLength = 0;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = false;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "NgayKham";
				tableColumn6.DataType = DbType.DateTime;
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
				tableColumn7.ColumnName = "NguoiKham";
				tableColumn7.DataType = DbType.String;
				tableColumn7.MaxLength = 50;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "BarCode";
				tableColumn8.DataType = DbType.String;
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
				tableColumn9.ColumnName = "ChanDoan";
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
				tableColumn10.ColumnName = "ChieuCao";
				tableColumn10.DataType = DbType.String;
				tableColumn10.MaxLength = 15;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "CanNang";
				tableColumn11.DataType = DbType.String;
				tableColumn11.MaxLength = 15;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "BMI";
				tableColumn12.DataType = DbType.String;
				tableColumn12.MaxLength = 15;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = true;
				tableColumn12.IsPrimaryKey = false;
				tableColumn12.IsForeignKey = false;
				tableColumn12.IsReadOnly = false;
				tableColumn12.DefaultSetting = "";
				tableColumn12.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn12);
				TableSchema.TableColumn tableColumn13 = new TableSchema.TableColumn(table);
				tableColumn13.ColumnName = "Mach";
				tableColumn13.DataType = DbType.String;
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
				tableColumn14.ColumnName = "HuyetAp";
				tableColumn14.DataType = DbType.String;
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
				tableColumn15.ColumnName = "NoiKhoa";
				tableColumn15.DataType = DbType.String;
				tableColumn15.MaxLength = 50;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = true;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				tableColumn15.DefaultSetting = "";
				tableColumn15.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn15);
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "TaiMuiHong";
				tableColumn16.DataType = DbType.String;
				tableColumn16.MaxLength = 50;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = true;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				tableColumn16.DefaultSetting = "";
				tableColumn16.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "Mat";
				tableColumn17.DataType = DbType.String;
				tableColumn17.MaxLength = 50;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = true;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				tableColumn17.DefaultSetting = "";
				tableColumn17.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "DaLieu";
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
				tableColumn19.ColumnName = "KetLuan";
				tableColumn19.DataType = DbType.String;
				tableColumn19.MaxLength = 500;
				tableColumn19.AutoIncrement = false;
				tableColumn19.IsNullable = true;
				tableColumn19.IsPrimaryKey = false;
				tableColumn19.IsForeignKey = false;
				tableColumn19.IsReadOnly = false;
				tableColumn19.DefaultSetting = "";
				tableColumn19.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn19);
				TableSchema.TableColumn tableColumn20 = new TableSchema.TableColumn(table);
				tableColumn20.ColumnName = "SoKham";
				tableColumn20.DataType = DbType.Int32;
				tableColumn20.MaxLength = 0;
				tableColumn20.AutoIncrement = false;
				tableColumn20.IsNullable = true;
				tableColumn20.IsPrimaryKey = false;
				tableColumn20.IsForeignKey = false;
				tableColumn20.IsReadOnly = false;
				tableColumn20.DefaultSetting = "";
				tableColumn20.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn20);
				TableSchema.TableColumn tableColumn21 = new TableSchema.TableColumn(table);
				tableColumn21.ColumnName = "BacSyThucHien";
				tableColumn21.DataType = DbType.String;
				tableColumn21.MaxLength = 50;
				tableColumn21.AutoIncrement = false;
				tableColumn21.IsNullable = true;
				tableColumn21.IsPrimaryKey = false;
				tableColumn21.IsForeignKey = false;
				tableColumn21.IsReadOnly = false;
				tableColumn21.DefaultSetting = "";
				tableColumn21.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn21);
				TableSchema.TableColumn tableColumn22 = new TableSchema.TableColumn(table);
				tableColumn22.ColumnName = "TrangThai";
				tableColumn22.DataType = DbType.Byte;
				tableColumn22.MaxLength = 0;
				tableColumn22.AutoIncrement = false;
				tableColumn22.IsNullable = true;
				tableColumn22.IsPrimaryKey = false;
				tableColumn22.IsForeignKey = false;
				tableColumn22.IsReadOnly = false;
				tableColumn22.DefaultSetting = "";
				tableColumn22.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn22);
				TableSchema.TableColumn tableColumn23 = new TableSchema.TableColumn(table);
				tableColumn23.ColumnName = "NgayNhanCls";
				tableColumn23.DataType = DbType.DateTime;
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
				tableColumn24.ColumnName = "LoaiSk";
				tableColumn24.DataType = DbType.String;
				tableColumn24.MaxLength = 30;
				tableColumn24.AutoIncrement = false;
				tableColumn24.IsNullable = true;
				tableColumn24.IsPrimaryKey = false;
				tableColumn24.IsForeignKey = false;
				tableColumn24.IsReadOnly = false;
				tableColumn24.DefaultSetting = "";
				tableColumn24.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn24);
				TableSchema.TableColumn tableColumn25 = new TableSchema.TableColumn(table);
				tableColumn25.ColumnName = "ChucVu";
				tableColumn25.DataType = DbType.String;
				tableColumn25.MaxLength = 30;
				tableColumn25.AutoIncrement = false;
				tableColumn25.IsNullable = true;
				tableColumn25.IsPrimaryKey = false;
				tableColumn25.IsForeignKey = false;
				tableColumn25.IsReadOnly = false;
				tableColumn25.DefaultSetting = "";
				tableColumn25.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn25);
				TableSchema.TableColumn tableColumn26 = new TableSchema.TableColumn(table);
				tableColumn26.ColumnName = "IsBenhManTinh";
				tableColumn26.DataType = DbType.Byte;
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
				tableColumn27.ColumnName = "IsBenhHiemNgheo";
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
				tableColumn28.ColumnName = "NguoiKetThuc";
				tableColumn28.DataType = DbType.String;
				tableColumn28.MaxLength = 50;
				tableColumn28.AutoIncrement = false;
				tableColumn28.IsNullable = true;
				tableColumn28.IsPrimaryKey = false;
				tableColumn28.IsForeignKey = false;
				tableColumn28.IsReadOnly = false;
				tableColumn28.DefaultSetting = "";
				tableColumn28.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn28);
				TableSchema.TableColumn tableColumn29 = new TableSchema.TableColumn(table);
				tableColumn29.ColumnName = "NgayKetThuc";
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
				tableColumn30.ColumnName = "NgayThanhToan";
				tableColumn30.DataType = DbType.DateTime;
				tableColumn30.MaxLength = 0;
				tableColumn30.AutoIncrement = false;
				tableColumn30.IsNullable = true;
				tableColumn30.IsPrimaryKey = false;
				tableColumn30.IsForeignKey = false;
				tableColumn30.IsReadOnly = false;
				tableColumn30.DefaultSetting = "";
				tableColumn30.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn30);
				TableSchema.TableColumn tableColumn31 = new TableSchema.TableColumn(table);
				tableColumn31.ColumnName = "NguoiThanhToan";
				tableColumn31.DataType = DbType.String;
				tableColumn31.MaxLength = 50;
				tableColumn31.AutoIncrement = false;
				tableColumn31.IsNullable = true;
				tableColumn31.IsPrimaryKey = false;
				tableColumn31.IsForeignKey = false;
				tableColumn31.IsReadOnly = false;
				tableColumn31.DefaultSetting = "";
				tableColumn31.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn31);
				TableSchema.TableColumn tableColumn32 = new TableSchema.TableColumn(table);
				tableColumn32.ColumnName = "TongTien";
				tableColumn32.DataType = DbType.Decimal;
				tableColumn32.MaxLength = 0;
				tableColumn32.AutoIncrement = false;
				tableColumn32.IsNullable = true;
				tableColumn32.IsPrimaryKey = false;
				tableColumn32.IsForeignKey = false;
				tableColumn32.IsReadOnly = false;
				tableColumn32.DefaultSetting = "";
				tableColumn32.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn32);
				TableSchema.TableColumn tableColumn33 = new TableSchema.TableColumn(table);
				tableColumn33.ColumnName = "GiamGia";
				tableColumn33.DataType = DbType.Decimal;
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
				tableColumn34.ColumnName = "MoTaThem";
				tableColumn34.DataType = DbType.String;
				tableColumn34.MaxLength = 200;
				tableColumn34.AutoIncrement = false;
				tableColumn34.IsNullable = true;
				tableColumn34.IsPrimaryKey = false;
				tableColumn34.IsForeignKey = false;
				tableColumn34.IsReadOnly = false;
				tableColumn34.DefaultSetting = "";
				tableColumn34.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn34);
				TableSchema.TableColumn tableColumn35 = new TableSchema.TableColumn(table);
				tableColumn35.ColumnName = "GhiChu";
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
				tableColumn36.ColumnName = "NhanXet";
				tableColumn36.DataType = DbType.String;
				tableColumn36.MaxLength = 200;
				tableColumn36.AutoIncrement = false;
				tableColumn36.IsNullable = true;
				tableColumn36.IsPrimaryKey = false;
				tableColumn36.IsForeignKey = false;
				tableColumn36.IsReadOnly = false;
				tableColumn36.DefaultSetting = "";
				tableColumn36.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn36);
				TableSchema.TableColumn tableColumn37 = new TableSchema.TableColumn(table);
				tableColumn37.ColumnName = "NguoiTao";
				tableColumn37.DataType = DbType.String;
				tableColumn37.MaxLength = 50;
				tableColumn37.AutoIncrement = false;
				tableColumn37.IsNullable = true;
				tableColumn37.IsPrimaryKey = false;
				tableColumn37.IsForeignKey = false;
				tableColumn37.IsReadOnly = false;
				tableColumn37.DefaultSetting = "";
				tableColumn37.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn37);
				TableSchema.TableColumn tableColumn38 = new TableSchema.TableColumn(table);
				tableColumn38.ColumnName = "NgayTao";
				tableColumn38.DataType = DbType.DateTime;
				tableColumn38.MaxLength = 0;
				tableColumn38.AutoIncrement = false;
				tableColumn38.IsNullable = true;
				tableColumn38.IsPrimaryKey = false;
				tableColumn38.IsForeignKey = false;
				tableColumn38.IsReadOnly = false;
				tableColumn38.DefaultSetting = "";
				tableColumn38.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn38);
				TableSchema.TableColumn tableColumn39 = new TableSchema.TableColumn(table);
				tableColumn39.ColumnName = "NguoiSua";
				tableColumn39.DataType = DbType.String;
				tableColumn39.MaxLength = 50;
				tableColumn39.AutoIncrement = false;
				tableColumn39.IsNullable = true;
				tableColumn39.IsPrimaryKey = false;
				tableColumn39.IsForeignKey = false;
				tableColumn39.IsReadOnly = false;
				tableColumn39.DefaultSetting = "";
				tableColumn39.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn39);
				TableSchema.TableColumn tableColumn40 = new TableSchema.TableColumn(table);
				tableColumn40.ColumnName = "NgaySua";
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
				tableColumn41.ColumnName = "IpMayTao";
				tableColumn41.DataType = DbType.String;
				tableColumn41.MaxLength = 30;
				tableColumn41.AutoIncrement = false;
				tableColumn41.IsNullable = true;
				tableColumn41.IsPrimaryKey = false;
				tableColumn41.IsForeignKey = false;
				tableColumn41.IsReadOnly = false;
				tableColumn41.DefaultSetting = "";
				tableColumn41.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn41);
				TableSchema.TableColumn tableColumn42 = new TableSchema.TableColumn(table);
				tableColumn42.ColumnName = "MacMayTao";
				tableColumn42.DataType = DbType.String;
				tableColumn42.MaxLength = 30;
				tableColumn42.AutoIncrement = false;
				tableColumn42.IsNullable = true;
				tableColumn42.IsPrimaryKey = false;
				tableColumn42.IsForeignKey = false;
				tableColumn42.IsReadOnly = false;
				tableColumn42.DefaultSetting = "";
				tableColumn42.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn42);
				TableSchema.TableColumn tableColumn43 = new TableSchema.TableColumn(table);
				tableColumn43.ColumnName = "IpMaySua";
				tableColumn43.DataType = DbType.String;
				tableColumn43.MaxLength = 30;
				tableColumn43.AutoIncrement = false;
				tableColumn43.IsNullable = true;
				tableColumn43.IsPrimaryKey = false;
				tableColumn43.IsForeignKey = false;
				tableColumn43.IsReadOnly = false;
				tableColumn43.DefaultSetting = "";
				tableColumn43.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn43);
				TableSchema.TableColumn tableColumn44 = new TableSchema.TableColumn(table);
				tableColumn44.ColumnName = "MacMaySua";
				tableColumn44.DataType = DbType.String;
				tableColumn44.MaxLength = 30;
				tableColumn44.AutoIncrement = false;
				tableColumn44.IsNullable = true;
				tableColumn44.IsPrimaryKey = false;
				tableColumn44.IsForeignKey = false;
				tableColumn44.IsReadOnly = false;
				tableColumn44.DefaultSetting = "";
				tableColumn44.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn44);
				RecordBase<KskLuotkham>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("ksk_luotkham", table);
			}
		}

		// Token: 0x17001105 RID: 4357
		// (get) Token: 0x06002BCD RID: 11213 RVA: 0x000A7F44 File Offset: 0x000A6144
		// (set) Token: 0x06002BCE RID: 11214 RVA: 0x000A7F61 File Offset: 0x000A6161
		[Bindable(true)]
		[XmlAttribute("MaLuotkham")]
		public string MaLuotkham
		{
			get
			{
				return base.GetColumnValue<string>(KskLuotkham.Columns.MaLuotkham);
			}
			set
			{
				base.SetColumnValue(KskLuotkham.Columns.MaLuotkham, value);
			}
		}

		// Token: 0x17001106 RID: 4358
		// (get) Token: 0x06002BCF RID: 11215 RVA: 0x000A7F74 File Offset: 0x000A6174
		// (set) Token: 0x06002BD0 RID: 11216 RVA: 0x000A7F91 File Offset: 0x000A6191
		[Bindable(true)]
		[XmlAttribute("IdNhanVien")]
		public long IdNhanVien
		{
			get
			{
				return base.GetColumnValue<long>(KskLuotkham.Columns.IdNhanVien);
			}
			set
			{
				base.SetColumnValue(KskLuotkham.Columns.IdNhanVien, value);
			}
		}

		// Token: 0x17001107 RID: 4359
		// (get) Token: 0x06002BD1 RID: 11217 RVA: 0x000A7FA8 File Offset: 0x000A61A8
		// (set) Token: 0x06002BD2 RID: 11218 RVA: 0x000A7FC5 File Offset: 0x000A61C5
		[Bindable(true)]
		[XmlAttribute("MaDangKy")]
		public string MaDangKy
		{
			get
			{
				return base.GetColumnValue<string>(KskLuotkham.Columns.MaDangKy);
			}
			set
			{
				base.SetColumnValue(KskLuotkham.Columns.MaDangKy, value);
			}
		}

		// Token: 0x17001108 RID: 4360
		// (get) Token: 0x06002BD3 RID: 11219 RVA: 0x000A7FD8 File Offset: 0x000A61D8
		// (set) Token: 0x06002BD4 RID: 11220 RVA: 0x000A7FF5 File Offset: 0x000A61F5
		[Bindable(true)]
		[XmlAttribute("SoLo")]
		public string SoLo
		{
			get
			{
				return base.GetColumnValue<string>(KskLuotkham.Columns.SoLo);
			}
			set
			{
				base.SetColumnValue(KskLuotkham.Columns.SoLo, value);
			}
		}

		// Token: 0x17001109 RID: 4361
		// (get) Token: 0x06002BD5 RID: 11221 RVA: 0x000A8008 File Offset: 0x000A6208
		// (set) Token: 0x06002BD6 RID: 11222 RVA: 0x000A8025 File Offset: 0x000A6225
		[Bindable(true)]
		[XmlAttribute("NgayNhap")]
		public DateTime NgayNhap
		{
			get
			{
				return base.GetColumnValue<DateTime>(KskLuotkham.Columns.NgayNhap);
			}
			set
			{
				base.SetColumnValue(KskLuotkham.Columns.NgayNhap, value);
			}
		}

		// Token: 0x1700110A RID: 4362
		// (get) Token: 0x06002BD7 RID: 11223 RVA: 0x000A803C File Offset: 0x000A623C
		// (set) Token: 0x06002BD8 RID: 11224 RVA: 0x000A8059 File Offset: 0x000A6259
		[XmlAttribute("NgayKham")]
		[Bindable(true)]
		public DateTime? NgayKham
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KskLuotkham.Columns.NgayKham);
			}
			set
			{
				base.SetColumnValue(KskLuotkham.Columns.NgayKham, value);
			}
		}

		// Token: 0x1700110B RID: 4363
		// (get) Token: 0x06002BD9 RID: 11225 RVA: 0x000A8070 File Offset: 0x000A6270
		// (set) Token: 0x06002BDA RID: 11226 RVA: 0x000A808D File Offset: 0x000A628D
		[XmlAttribute("NguoiKham")]
		[Bindable(true)]
		public string NguoiKham
		{
			get
			{
				return base.GetColumnValue<string>(KskLuotkham.Columns.NguoiKham);
			}
			set
			{
				base.SetColumnValue(KskLuotkham.Columns.NguoiKham, value);
			}
		}

		// Token: 0x1700110C RID: 4364
		// (get) Token: 0x06002BDB RID: 11227 RVA: 0x000A80A0 File Offset: 0x000A62A0
		// (set) Token: 0x06002BDC RID: 11228 RVA: 0x000A80BD File Offset: 0x000A62BD
		[Bindable(true)]
		[XmlAttribute("BarCode")]
		public string BarCode
		{
			get
			{
				return base.GetColumnValue<string>(KskLuotkham.Columns.BarCode);
			}
			set
			{
				base.SetColumnValue(KskLuotkham.Columns.BarCode, value);
			}
		}

		// Token: 0x1700110D RID: 4365
		// (get) Token: 0x06002BDD RID: 11229 RVA: 0x000A80D0 File Offset: 0x000A62D0
		// (set) Token: 0x06002BDE RID: 11230 RVA: 0x000A80ED File Offset: 0x000A62ED
		[XmlAttribute("ChanDoan")]
		[Bindable(true)]
		public string ChanDoan
		{
			get
			{
				return base.GetColumnValue<string>(KskLuotkham.Columns.ChanDoan);
			}
			set
			{
				base.SetColumnValue(KskLuotkham.Columns.ChanDoan, value);
			}
		}

		// Token: 0x1700110E RID: 4366
		// (get) Token: 0x06002BDF RID: 11231 RVA: 0x000A8100 File Offset: 0x000A6300
		// (set) Token: 0x06002BE0 RID: 11232 RVA: 0x000A811D File Offset: 0x000A631D
		[Bindable(true)]
		[XmlAttribute("ChieuCao")]
		public string ChieuCao
		{
			get
			{
				return base.GetColumnValue<string>(KskLuotkham.Columns.ChieuCao);
			}
			set
			{
				base.SetColumnValue(KskLuotkham.Columns.ChieuCao, value);
			}
		}

		// Token: 0x1700110F RID: 4367
		// (get) Token: 0x06002BE1 RID: 11233 RVA: 0x000A8130 File Offset: 0x000A6330
		// (set) Token: 0x06002BE2 RID: 11234 RVA: 0x000A814D File Offset: 0x000A634D
		[XmlAttribute("CanNang")]
		[Bindable(true)]
		public string CanNang
		{
			get
			{
				return base.GetColumnValue<string>(KskLuotkham.Columns.CanNang);
			}
			set
			{
				base.SetColumnValue(KskLuotkham.Columns.CanNang, value);
			}
		}

		// Token: 0x17001110 RID: 4368
		// (get) Token: 0x06002BE3 RID: 11235 RVA: 0x000A8160 File Offset: 0x000A6360
		// (set) Token: 0x06002BE4 RID: 11236 RVA: 0x000A817D File Offset: 0x000A637D
		[Bindable(true)]
		[XmlAttribute("Bmi")]
		public string Bmi
		{
			get
			{
				return base.GetColumnValue<string>(KskLuotkham.Columns.Bmi);
			}
			set
			{
				base.SetColumnValue(KskLuotkham.Columns.Bmi, value);
			}
		}

		// Token: 0x17001111 RID: 4369
		// (get) Token: 0x06002BE5 RID: 11237 RVA: 0x000A8190 File Offset: 0x000A6390
		// (set) Token: 0x06002BE6 RID: 11238 RVA: 0x000A81AD File Offset: 0x000A63AD
		[XmlAttribute("Mach")]
		[Bindable(true)]
		public string Mach
		{
			get
			{
				return base.GetColumnValue<string>(KskLuotkham.Columns.Mach);
			}
			set
			{
				base.SetColumnValue(KskLuotkham.Columns.Mach, value);
			}
		}

		// Token: 0x17001112 RID: 4370
		// (get) Token: 0x06002BE7 RID: 11239 RVA: 0x000A81C0 File Offset: 0x000A63C0
		// (set) Token: 0x06002BE8 RID: 11240 RVA: 0x000A81DD File Offset: 0x000A63DD
		[XmlAttribute("HuyetAp")]
		[Bindable(true)]
		public string HuyetAp
		{
			get
			{
				return base.GetColumnValue<string>(KskLuotkham.Columns.HuyetAp);
			}
			set
			{
				base.SetColumnValue(KskLuotkham.Columns.HuyetAp, value);
			}
		}

		// Token: 0x17001113 RID: 4371
		// (get) Token: 0x06002BE9 RID: 11241 RVA: 0x000A81F0 File Offset: 0x000A63F0
		// (set) Token: 0x06002BEA RID: 11242 RVA: 0x000A820D File Offset: 0x000A640D
		[Bindable(true)]
		[XmlAttribute("NoiKhoa")]
		public string NoiKhoa
		{
			get
			{
				return base.GetColumnValue<string>(KskLuotkham.Columns.NoiKhoa);
			}
			set
			{
				base.SetColumnValue(KskLuotkham.Columns.NoiKhoa, value);
			}
		}

		// Token: 0x17001114 RID: 4372
		// (get) Token: 0x06002BEB RID: 11243 RVA: 0x000A8220 File Offset: 0x000A6420
		// (set) Token: 0x06002BEC RID: 11244 RVA: 0x000A823D File Offset: 0x000A643D
		[XmlAttribute("TaiMuiHong")]
		[Bindable(true)]
		public string TaiMuiHong
		{
			get
			{
				return base.GetColumnValue<string>(KskLuotkham.Columns.TaiMuiHong);
			}
			set
			{
				base.SetColumnValue(KskLuotkham.Columns.TaiMuiHong, value);
			}
		}

		// Token: 0x17001115 RID: 4373
		// (get) Token: 0x06002BED RID: 11245 RVA: 0x000A8250 File Offset: 0x000A6450
		// (set) Token: 0x06002BEE RID: 11246 RVA: 0x000A826D File Offset: 0x000A646D
		[Bindable(true)]
		[XmlAttribute("Mat")]
		public string Mat
		{
			get
			{
				return base.GetColumnValue<string>(KskLuotkham.Columns.Mat);
			}
			set
			{
				base.SetColumnValue(KskLuotkham.Columns.Mat, value);
			}
		}

		// Token: 0x17001116 RID: 4374
		// (get) Token: 0x06002BEF RID: 11247 RVA: 0x000A8280 File Offset: 0x000A6480
		// (set) Token: 0x06002BF0 RID: 11248 RVA: 0x000A829D File Offset: 0x000A649D
		[XmlAttribute("DaLieu")]
		[Bindable(true)]
		public string DaLieu
		{
			get
			{
				return base.GetColumnValue<string>(KskLuotkham.Columns.DaLieu);
			}
			set
			{
				base.SetColumnValue(KskLuotkham.Columns.DaLieu, value);
			}
		}

		// Token: 0x17001117 RID: 4375
		// (get) Token: 0x06002BF1 RID: 11249 RVA: 0x000A82B0 File Offset: 0x000A64B0
		// (set) Token: 0x06002BF2 RID: 11250 RVA: 0x000A82CD File Offset: 0x000A64CD
		[Bindable(true)]
		[XmlAttribute("KetLuan")]
		public string KetLuan
		{
			get
			{
				return base.GetColumnValue<string>(KskLuotkham.Columns.KetLuan);
			}
			set
			{
				base.SetColumnValue(KskLuotkham.Columns.KetLuan, value);
			}
		}

		// Token: 0x17001118 RID: 4376
		// (get) Token: 0x06002BF3 RID: 11251 RVA: 0x000A82E0 File Offset: 0x000A64E0
		// (set) Token: 0x06002BF4 RID: 11252 RVA: 0x000A82FD File Offset: 0x000A64FD
		[Bindable(true)]
		[XmlAttribute("SoKham")]
		public int? SoKham
		{
			get
			{
				return base.GetColumnValue<int?>(KskLuotkham.Columns.SoKham);
			}
			set
			{
				base.SetColumnValue(KskLuotkham.Columns.SoKham, value);
			}
		}

		// Token: 0x17001119 RID: 4377
		// (get) Token: 0x06002BF5 RID: 11253 RVA: 0x000A8314 File Offset: 0x000A6514
		// (set) Token: 0x06002BF6 RID: 11254 RVA: 0x000A8331 File Offset: 0x000A6531
		[XmlAttribute("BacSyThucHien")]
		[Bindable(true)]
		public string BacSyThucHien
		{
			get
			{
				return base.GetColumnValue<string>(KskLuotkham.Columns.BacSyThucHien);
			}
			set
			{
				base.SetColumnValue(KskLuotkham.Columns.BacSyThucHien, value);
			}
		}

		// Token: 0x1700111A RID: 4378
		// (get) Token: 0x06002BF7 RID: 11255 RVA: 0x000A8344 File Offset: 0x000A6544
		// (set) Token: 0x06002BF8 RID: 11256 RVA: 0x000A8361 File Offset: 0x000A6561
		[Bindable(true)]
		[XmlAttribute("TrangThai")]
		public byte? TrangThai
		{
			get
			{
				return base.GetColumnValue<byte?>(KskLuotkham.Columns.TrangThai);
			}
			set
			{
				base.SetColumnValue(KskLuotkham.Columns.TrangThai, value);
			}
		}

		// Token: 0x1700111B RID: 4379
		// (get) Token: 0x06002BF9 RID: 11257 RVA: 0x000A8378 File Offset: 0x000A6578
		// (set) Token: 0x06002BFA RID: 11258 RVA: 0x000A8395 File Offset: 0x000A6595
		[Bindable(true)]
		[XmlAttribute("NgayNhanCls")]
		public DateTime? NgayNhanCls
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KskLuotkham.Columns.NgayNhanCls);
			}
			set
			{
				base.SetColumnValue(KskLuotkham.Columns.NgayNhanCls, value);
			}
		}

		// Token: 0x1700111C RID: 4380
		// (get) Token: 0x06002BFB RID: 11259 RVA: 0x000A83AC File Offset: 0x000A65AC
		// (set) Token: 0x06002BFC RID: 11260 RVA: 0x000A83C9 File Offset: 0x000A65C9
		[XmlAttribute("LoaiSk")]
		[Bindable(true)]
		public string LoaiSk
		{
			get
			{
				return base.GetColumnValue<string>(KskLuotkham.Columns.LoaiSk);
			}
			set
			{
				base.SetColumnValue(KskLuotkham.Columns.LoaiSk, value);
			}
		}

		// Token: 0x1700111D RID: 4381
		// (get) Token: 0x06002BFD RID: 11261 RVA: 0x000A83DC File Offset: 0x000A65DC
		// (set) Token: 0x06002BFE RID: 11262 RVA: 0x000A83F9 File Offset: 0x000A65F9
		[Bindable(true)]
		[XmlAttribute("ChucVu")]
		public string ChucVu
		{
			get
			{
				return base.GetColumnValue<string>(KskLuotkham.Columns.ChucVu);
			}
			set
			{
				base.SetColumnValue(KskLuotkham.Columns.ChucVu, value);
			}
		}

		// Token: 0x1700111E RID: 4382
		// (get) Token: 0x06002BFF RID: 11263 RVA: 0x000A840C File Offset: 0x000A660C
		// (set) Token: 0x06002C00 RID: 11264 RVA: 0x000A8429 File Offset: 0x000A6629
		[XmlAttribute("IsBenhManTinh")]
		[Bindable(true)]
		public byte? IsBenhManTinh
		{
			get
			{
				return base.GetColumnValue<byte?>(KskLuotkham.Columns.IsBenhManTinh);
			}
			set
			{
				base.SetColumnValue(KskLuotkham.Columns.IsBenhManTinh, value);
			}
		}

		// Token: 0x1700111F RID: 4383
		// (get) Token: 0x06002C01 RID: 11265 RVA: 0x000A8440 File Offset: 0x000A6640
		// (set) Token: 0x06002C02 RID: 11266 RVA: 0x000A845D File Offset: 0x000A665D
		[Bindable(true)]
		[XmlAttribute("IsBenhHiemNgheo")]
		public byte? IsBenhHiemNgheo
		{
			get
			{
				return base.GetColumnValue<byte?>(KskLuotkham.Columns.IsBenhHiemNgheo);
			}
			set
			{
				base.SetColumnValue(KskLuotkham.Columns.IsBenhHiemNgheo, value);
			}
		}

		// Token: 0x17001120 RID: 4384
		// (get) Token: 0x06002C03 RID: 11267 RVA: 0x000A8474 File Offset: 0x000A6674
		// (set) Token: 0x06002C04 RID: 11268 RVA: 0x000A8491 File Offset: 0x000A6691
		[XmlAttribute("NguoiKetThuc")]
		[Bindable(true)]
		public string NguoiKetThuc
		{
			get
			{
				return base.GetColumnValue<string>(KskLuotkham.Columns.NguoiKetThuc);
			}
			set
			{
				base.SetColumnValue(KskLuotkham.Columns.NguoiKetThuc, value);
			}
		}

		// Token: 0x17001121 RID: 4385
		// (get) Token: 0x06002C05 RID: 11269 RVA: 0x000A84A4 File Offset: 0x000A66A4
		// (set) Token: 0x06002C06 RID: 11270 RVA: 0x000A84C1 File Offset: 0x000A66C1
		[Bindable(true)]
		[XmlAttribute("NgayKetThuc")]
		public DateTime? NgayKetThuc
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KskLuotkham.Columns.NgayKetThuc);
			}
			set
			{
				base.SetColumnValue(KskLuotkham.Columns.NgayKetThuc, value);
			}
		}

		// Token: 0x17001122 RID: 4386
		// (get) Token: 0x06002C07 RID: 11271 RVA: 0x000A84D8 File Offset: 0x000A66D8
		// (set) Token: 0x06002C08 RID: 11272 RVA: 0x000A84F5 File Offset: 0x000A66F5
		[XmlAttribute("NgayThanhToan")]
		[Bindable(true)]
		public DateTime? NgayThanhToan
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KskLuotkham.Columns.NgayThanhToan);
			}
			set
			{
				base.SetColumnValue(KskLuotkham.Columns.NgayThanhToan, value);
			}
		}

		// Token: 0x17001123 RID: 4387
		// (get) Token: 0x06002C09 RID: 11273 RVA: 0x000A850C File Offset: 0x000A670C
		// (set) Token: 0x06002C0A RID: 11274 RVA: 0x000A8529 File Offset: 0x000A6729
		[Bindable(true)]
		[XmlAttribute("NguoiThanhToan")]
		public string NguoiThanhToan
		{
			get
			{
				return base.GetColumnValue<string>(KskLuotkham.Columns.NguoiThanhToan);
			}
			set
			{
				base.SetColumnValue(KskLuotkham.Columns.NguoiThanhToan, value);
			}
		}

		// Token: 0x17001124 RID: 4388
		// (get) Token: 0x06002C0B RID: 11275 RVA: 0x000A853C File Offset: 0x000A673C
		// (set) Token: 0x06002C0C RID: 11276 RVA: 0x000A8559 File Offset: 0x000A6759
		[XmlAttribute("TongTien")]
		[Bindable(true)]
		public decimal? TongTien
		{
			get
			{
				return base.GetColumnValue<decimal?>(KskLuotkham.Columns.TongTien);
			}
			set
			{
				base.SetColumnValue(KskLuotkham.Columns.TongTien, value);
			}
		}

		// Token: 0x17001125 RID: 4389
		// (get) Token: 0x06002C0D RID: 11277 RVA: 0x000A8570 File Offset: 0x000A6770
		// (set) Token: 0x06002C0E RID: 11278 RVA: 0x000A858D File Offset: 0x000A678D
		[XmlAttribute("GiamGia")]
		[Bindable(true)]
		public decimal? GiamGia
		{
			get
			{
				return base.GetColumnValue<decimal?>(KskLuotkham.Columns.GiamGia);
			}
			set
			{
				base.SetColumnValue(KskLuotkham.Columns.GiamGia, value);
			}
		}

		// Token: 0x17001126 RID: 4390
		// (get) Token: 0x06002C0F RID: 11279 RVA: 0x000A85A4 File Offset: 0x000A67A4
		// (set) Token: 0x06002C10 RID: 11280 RVA: 0x000A85C1 File Offset: 0x000A67C1
		[Bindable(true)]
		[XmlAttribute("MoTaThem")]
		public string MoTaThem
		{
			get
			{
				return base.GetColumnValue<string>(KskLuotkham.Columns.MoTaThem);
			}
			set
			{
				base.SetColumnValue(KskLuotkham.Columns.MoTaThem, value);
			}
		}

		// Token: 0x17001127 RID: 4391
		// (get) Token: 0x06002C11 RID: 11281 RVA: 0x000A85D4 File Offset: 0x000A67D4
		// (set) Token: 0x06002C12 RID: 11282 RVA: 0x000A85F1 File Offset: 0x000A67F1
		[Bindable(true)]
		[XmlAttribute("GhiChu")]
		public string GhiChu
		{
			get
			{
				return base.GetColumnValue<string>(KskLuotkham.Columns.GhiChu);
			}
			set
			{
				base.SetColumnValue(KskLuotkham.Columns.GhiChu, value);
			}
		}

		// Token: 0x17001128 RID: 4392
		// (get) Token: 0x06002C13 RID: 11283 RVA: 0x000A8604 File Offset: 0x000A6804
		// (set) Token: 0x06002C14 RID: 11284 RVA: 0x000A8621 File Offset: 0x000A6821
		[XmlAttribute("NhanXet")]
		[Bindable(true)]
		public string NhanXet
		{
			get
			{
				return base.GetColumnValue<string>(KskLuotkham.Columns.NhanXet);
			}
			set
			{
				base.SetColumnValue(KskLuotkham.Columns.NhanXet, value);
			}
		}

		// Token: 0x17001129 RID: 4393
		// (get) Token: 0x06002C15 RID: 11285 RVA: 0x000A8634 File Offset: 0x000A6834
		// (set) Token: 0x06002C16 RID: 11286 RVA: 0x000A8651 File Offset: 0x000A6851
		[Bindable(true)]
		[XmlAttribute("NguoiTao")]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(KskLuotkham.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(KskLuotkham.Columns.NguoiTao, value);
			}
		}

		// Token: 0x1700112A RID: 4394
		// (get) Token: 0x06002C17 RID: 11287 RVA: 0x000A8664 File Offset: 0x000A6864
		// (set) Token: 0x06002C18 RID: 11288 RVA: 0x000A8681 File Offset: 0x000A6881
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
		public DateTime? NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KskLuotkham.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(KskLuotkham.Columns.NgayTao, value);
			}
		}

		// Token: 0x1700112B RID: 4395
		// (get) Token: 0x06002C19 RID: 11289 RVA: 0x000A8698 File Offset: 0x000A6898
		// (set) Token: 0x06002C1A RID: 11290 RVA: 0x000A86B5 File Offset: 0x000A68B5
		[XmlAttribute("NguoiSua")]
		[Bindable(true)]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(KskLuotkham.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(KskLuotkham.Columns.NguoiSua, value);
			}
		}

		// Token: 0x1700112C RID: 4396
		// (get) Token: 0x06002C1B RID: 11291 RVA: 0x000A86C8 File Offset: 0x000A68C8
		// (set) Token: 0x06002C1C RID: 11292 RVA: 0x000A86E5 File Offset: 0x000A68E5
		[XmlAttribute("NgaySua")]
		[Bindable(true)]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KskLuotkham.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(KskLuotkham.Columns.NgaySua, value);
			}
		}

		// Token: 0x1700112D RID: 4397
		// (get) Token: 0x06002C1D RID: 11293 RVA: 0x000A86FC File Offset: 0x000A68FC
		// (set) Token: 0x06002C1E RID: 11294 RVA: 0x000A8719 File Offset: 0x000A6919
		[Bindable(true)]
		[XmlAttribute("IpMayTao")]
		public string IpMayTao
		{
			get
			{
				return base.GetColumnValue<string>(KskLuotkham.Columns.IpMayTao);
			}
			set
			{
				base.SetColumnValue(KskLuotkham.Columns.IpMayTao, value);
			}
		}

		// Token: 0x1700112E RID: 4398
		// (get) Token: 0x06002C1F RID: 11295 RVA: 0x000A872C File Offset: 0x000A692C
		// (set) Token: 0x06002C20 RID: 11296 RVA: 0x000A8749 File Offset: 0x000A6949
		[Bindable(true)]
		[XmlAttribute("MacMayTao")]
		public string MacMayTao
		{
			get
			{
				return base.GetColumnValue<string>(KskLuotkham.Columns.MacMayTao);
			}
			set
			{
				base.SetColumnValue(KskLuotkham.Columns.MacMayTao, value);
			}
		}

		// Token: 0x1700112F RID: 4399
		// (get) Token: 0x06002C21 RID: 11297 RVA: 0x000A875C File Offset: 0x000A695C
		// (set) Token: 0x06002C22 RID: 11298 RVA: 0x000A8779 File Offset: 0x000A6979
		[Bindable(true)]
		[XmlAttribute("IpMaySua")]
		public string IpMaySua
		{
			get
			{
				return base.GetColumnValue<string>(KskLuotkham.Columns.IpMaySua);
			}
			set
			{
				base.SetColumnValue(KskLuotkham.Columns.IpMaySua, value);
			}
		}

		// Token: 0x17001130 RID: 4400
		// (get) Token: 0x06002C23 RID: 11299 RVA: 0x000A878C File Offset: 0x000A698C
		// (set) Token: 0x06002C24 RID: 11300 RVA: 0x000A87A9 File Offset: 0x000A69A9
		[XmlAttribute("MacMaySua")]
		[Bindable(true)]
		public string MacMaySua
		{
			get
			{
				return base.GetColumnValue<string>(KskLuotkham.Columns.MacMaySua);
			}
			set
			{
				base.SetColumnValue(KskLuotkham.Columns.MacMaySua, value);
			}
		}

		// Token: 0x06002C25 RID: 11301 RVA: 0x000A87BC File Offset: 0x000A69BC
		public static void Insert(string varMaLuotkham, long varIdNhanVien, string varMaDangKy, string varSoLo, DateTime varNgayNhap, DateTime? varNgayKham, string varNguoiKham, string varBarCode, string varChanDoan, string varChieuCao, string varCanNang, string varBmi, string varMach, string varHuyetAp, string varNoiKhoa, string varTaiMuiHong, string varMat, string varDaLieu, string varKetLuan, int? varSoKham, string varBacSyThucHien, byte? varTrangThai, DateTime? varNgayNhanCls, string varLoaiSk, string varChucVu, byte? varIsBenhManTinh, byte? varIsBenhHiemNgheo, string varNguoiKetThuc, DateTime? varNgayKetThuc, DateTime? varNgayThanhToan, string varNguoiThanhToan, decimal? varTongTien, decimal? varGiamGia, string varMoTaThem, string varGhiChu, string varNhanXet, string varNguoiTao, DateTime? varNgayTao, string varNguoiSua, DateTime? varNgaySua, string varIpMayTao, string varMacMayTao, string varIpMaySua, string varMacMaySua)
		{
			KskLuotkham kskLuotkham = new KskLuotkham();
			kskLuotkham.MaLuotkham = varMaLuotkham;
			kskLuotkham.IdNhanVien = varIdNhanVien;
			kskLuotkham.MaDangKy = varMaDangKy;
			kskLuotkham.SoLo = varSoLo;
			kskLuotkham.NgayNhap = varNgayNhap;
			kskLuotkham.NgayKham = varNgayKham;
			kskLuotkham.NguoiKham = varNguoiKham;
			kskLuotkham.BarCode = varBarCode;
			kskLuotkham.ChanDoan = varChanDoan;
			kskLuotkham.ChieuCao = varChieuCao;
			kskLuotkham.CanNang = varCanNang;
			kskLuotkham.Bmi = varBmi;
			kskLuotkham.Mach = varMach;
			kskLuotkham.HuyetAp = varHuyetAp;
			kskLuotkham.NoiKhoa = varNoiKhoa;
			kskLuotkham.TaiMuiHong = varTaiMuiHong;
			kskLuotkham.Mat = varMat;
			kskLuotkham.DaLieu = varDaLieu;
			kskLuotkham.KetLuan = varKetLuan;
			kskLuotkham.SoKham = varSoKham;
			kskLuotkham.BacSyThucHien = varBacSyThucHien;
			kskLuotkham.TrangThai = varTrangThai;
			kskLuotkham.NgayNhanCls = varNgayNhanCls;
			kskLuotkham.LoaiSk = varLoaiSk;
			kskLuotkham.ChucVu = varChucVu;
			kskLuotkham.IsBenhManTinh = varIsBenhManTinh;
			kskLuotkham.IsBenhHiemNgheo = varIsBenhHiemNgheo;
			kskLuotkham.NguoiKetThuc = varNguoiKetThuc;
			kskLuotkham.NgayKetThuc = varNgayKetThuc;
			kskLuotkham.NgayThanhToan = varNgayThanhToan;
			kskLuotkham.NguoiThanhToan = varNguoiThanhToan;
			kskLuotkham.TongTien = varTongTien;
			kskLuotkham.GiamGia = varGiamGia;
			kskLuotkham.MoTaThem = varMoTaThem;
			kskLuotkham.GhiChu = varGhiChu;
			kskLuotkham.NhanXet = varNhanXet;
			kskLuotkham.NguoiTao = varNguoiTao;
			kskLuotkham.NgayTao = varNgayTao;
			kskLuotkham.NguoiSua = varNguoiSua;
			kskLuotkham.NgaySua = varNgaySua;
			kskLuotkham.IpMayTao = varIpMayTao;
			kskLuotkham.MacMayTao = varMacMayTao;
			kskLuotkham.IpMaySua = varIpMaySua;
			kskLuotkham.MacMaySua = varMacMaySua;
			if (HttpContext.Current != null)
			{
				kskLuotkham.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kskLuotkham.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06002C26 RID: 11302 RVA: 0x000A8998 File Offset: 0x000A6B98
		public static void Update(string varMaLuotkham, long varIdNhanVien, string varMaDangKy, string varSoLo, DateTime varNgayNhap, DateTime? varNgayKham, string varNguoiKham, string varBarCode, string varChanDoan, string varChieuCao, string varCanNang, string varBmi, string varMach, string varHuyetAp, string varNoiKhoa, string varTaiMuiHong, string varMat, string varDaLieu, string varKetLuan, int? varSoKham, string varBacSyThucHien, byte? varTrangThai, DateTime? varNgayNhanCls, string varLoaiSk, string varChucVu, byte? varIsBenhManTinh, byte? varIsBenhHiemNgheo, string varNguoiKetThuc, DateTime? varNgayKetThuc, DateTime? varNgayThanhToan, string varNguoiThanhToan, decimal? varTongTien, decimal? varGiamGia, string varMoTaThem, string varGhiChu, string varNhanXet, string varNguoiTao, DateTime? varNgayTao, string varNguoiSua, DateTime? varNgaySua, string varIpMayTao, string varMacMayTao, string varIpMaySua, string varMacMaySua)
		{
			KskLuotkham kskLuotkham = new KskLuotkham();
			kskLuotkham.MaLuotkham = varMaLuotkham;
			kskLuotkham.IdNhanVien = varIdNhanVien;
			kskLuotkham.MaDangKy = varMaDangKy;
			kskLuotkham.SoLo = varSoLo;
			kskLuotkham.NgayNhap = varNgayNhap;
			kskLuotkham.NgayKham = varNgayKham;
			kskLuotkham.NguoiKham = varNguoiKham;
			kskLuotkham.BarCode = varBarCode;
			kskLuotkham.ChanDoan = varChanDoan;
			kskLuotkham.ChieuCao = varChieuCao;
			kskLuotkham.CanNang = varCanNang;
			kskLuotkham.Bmi = varBmi;
			kskLuotkham.Mach = varMach;
			kskLuotkham.HuyetAp = varHuyetAp;
			kskLuotkham.NoiKhoa = varNoiKhoa;
			kskLuotkham.TaiMuiHong = varTaiMuiHong;
			kskLuotkham.Mat = varMat;
			kskLuotkham.DaLieu = varDaLieu;
			kskLuotkham.KetLuan = varKetLuan;
			kskLuotkham.SoKham = varSoKham;
			kskLuotkham.BacSyThucHien = varBacSyThucHien;
			kskLuotkham.TrangThai = varTrangThai;
			kskLuotkham.NgayNhanCls = varNgayNhanCls;
			kskLuotkham.LoaiSk = varLoaiSk;
			kskLuotkham.ChucVu = varChucVu;
			kskLuotkham.IsBenhManTinh = varIsBenhManTinh;
			kskLuotkham.IsBenhHiemNgheo = varIsBenhHiemNgheo;
			kskLuotkham.NguoiKetThuc = varNguoiKetThuc;
			kskLuotkham.NgayKetThuc = varNgayKetThuc;
			kskLuotkham.NgayThanhToan = varNgayThanhToan;
			kskLuotkham.NguoiThanhToan = varNguoiThanhToan;
			kskLuotkham.TongTien = varTongTien;
			kskLuotkham.GiamGia = varGiamGia;
			kskLuotkham.MoTaThem = varMoTaThem;
			kskLuotkham.GhiChu = varGhiChu;
			kskLuotkham.NhanXet = varNhanXet;
			kskLuotkham.NguoiTao = varNguoiTao;
			kskLuotkham.NgayTao = varNgayTao;
			kskLuotkham.NguoiSua = varNguoiSua;
			kskLuotkham.NgaySua = varNgaySua;
			kskLuotkham.IpMayTao = varIpMayTao;
			kskLuotkham.MacMayTao = varMacMayTao;
			kskLuotkham.IpMaySua = varIpMaySua;
			kskLuotkham.MacMaySua = varMacMaySua;
			kskLuotkham.IsNew = false;
			if (HttpContext.Current != null)
			{
				kskLuotkham.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kskLuotkham.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17001131 RID: 4401
		// (get) Token: 0x06002C27 RID: 11303 RVA: 0x000A8B7C File Offset: 0x000A6D7C
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return KskLuotkham.Schema.Columns[0];
			}
		}

		// Token: 0x17001132 RID: 4402
		// (get) Token: 0x06002C28 RID: 11304 RVA: 0x000A8BA0 File Offset: 0x000A6DA0
		public static TableSchema.TableColumn IdNhanVienColumn
		{
			get
			{
				return KskLuotkham.Schema.Columns[1];
			}
		}

		// Token: 0x17001133 RID: 4403
		// (get) Token: 0x06002C29 RID: 11305 RVA: 0x000A8BC4 File Offset: 0x000A6DC4
		public static TableSchema.TableColumn MaDangKyColumn
		{
			get
			{
				return KskLuotkham.Schema.Columns[2];
			}
		}

		// Token: 0x17001134 RID: 4404
		// (get) Token: 0x06002C2A RID: 11306 RVA: 0x000A8BE8 File Offset: 0x000A6DE8
		public static TableSchema.TableColumn SoLoColumn
		{
			get
			{
				return KskLuotkham.Schema.Columns[3];
			}
		}

		// Token: 0x17001135 RID: 4405
		// (get) Token: 0x06002C2B RID: 11307 RVA: 0x000A8C0C File Offset: 0x000A6E0C
		public static TableSchema.TableColumn NgayNhapColumn
		{
			get
			{
				return KskLuotkham.Schema.Columns[4];
			}
		}

		// Token: 0x17001136 RID: 4406
		// (get) Token: 0x06002C2C RID: 11308 RVA: 0x000A8C30 File Offset: 0x000A6E30
		public static TableSchema.TableColumn NgayKhamColumn
		{
			get
			{
				return KskLuotkham.Schema.Columns[5];
			}
		}

		// Token: 0x17001137 RID: 4407
		// (get) Token: 0x06002C2D RID: 11309 RVA: 0x000A8C54 File Offset: 0x000A6E54
		public static TableSchema.TableColumn NguoiKhamColumn
		{
			get
			{
				return KskLuotkham.Schema.Columns[6];
			}
		}

		// Token: 0x17001138 RID: 4408
		// (get) Token: 0x06002C2E RID: 11310 RVA: 0x000A8C78 File Offset: 0x000A6E78
		public static TableSchema.TableColumn BarCodeColumn
		{
			get
			{
				return KskLuotkham.Schema.Columns[7];
			}
		}

		// Token: 0x17001139 RID: 4409
		// (get) Token: 0x06002C2F RID: 11311 RVA: 0x000A8C9C File Offset: 0x000A6E9C
		public static TableSchema.TableColumn ChanDoanColumn
		{
			get
			{
				return KskLuotkham.Schema.Columns[8];
			}
		}

		// Token: 0x1700113A RID: 4410
		// (get) Token: 0x06002C30 RID: 11312 RVA: 0x000A8CC0 File Offset: 0x000A6EC0
		public static TableSchema.TableColumn ChieuCaoColumn
		{
			get
			{
				return KskLuotkham.Schema.Columns[9];
			}
		}

		// Token: 0x1700113B RID: 4411
		// (get) Token: 0x06002C31 RID: 11313 RVA: 0x000A8CE4 File Offset: 0x000A6EE4
		public static TableSchema.TableColumn CanNangColumn
		{
			get
			{
				return KskLuotkham.Schema.Columns[10];
			}
		}

		// Token: 0x1700113C RID: 4412
		// (get) Token: 0x06002C32 RID: 11314 RVA: 0x000A8D08 File Offset: 0x000A6F08
		public static TableSchema.TableColumn BmiColumn
		{
			get
			{
				return KskLuotkham.Schema.Columns[11];
			}
		}

		// Token: 0x1700113D RID: 4413
		// (get) Token: 0x06002C33 RID: 11315 RVA: 0x000A8D2C File Offset: 0x000A6F2C
		public static TableSchema.TableColumn MachColumn
		{
			get
			{
				return KskLuotkham.Schema.Columns[12];
			}
		}

		// Token: 0x1700113E RID: 4414
		// (get) Token: 0x06002C34 RID: 11316 RVA: 0x000A8D50 File Offset: 0x000A6F50
		public static TableSchema.TableColumn HuyetApColumn
		{
			get
			{
				return KskLuotkham.Schema.Columns[13];
			}
		}

		// Token: 0x1700113F RID: 4415
		// (get) Token: 0x06002C35 RID: 11317 RVA: 0x000A8D74 File Offset: 0x000A6F74
		public static TableSchema.TableColumn NoiKhoaColumn
		{
			get
			{
				return KskLuotkham.Schema.Columns[14];
			}
		}

		// Token: 0x17001140 RID: 4416
		// (get) Token: 0x06002C36 RID: 11318 RVA: 0x000A8D98 File Offset: 0x000A6F98
		public static TableSchema.TableColumn TaiMuiHongColumn
		{
			get
			{
				return KskLuotkham.Schema.Columns[15];
			}
		}

		// Token: 0x17001141 RID: 4417
		// (get) Token: 0x06002C37 RID: 11319 RVA: 0x000A8DBC File Offset: 0x000A6FBC
		public static TableSchema.TableColumn MatColumn
		{
			get
			{
				return KskLuotkham.Schema.Columns[16];
			}
		}

		// Token: 0x17001142 RID: 4418
		// (get) Token: 0x06002C38 RID: 11320 RVA: 0x000A8DE0 File Offset: 0x000A6FE0
		public static TableSchema.TableColumn DaLieuColumn
		{
			get
			{
				return KskLuotkham.Schema.Columns[17];
			}
		}

		// Token: 0x17001143 RID: 4419
		// (get) Token: 0x06002C39 RID: 11321 RVA: 0x000A8E04 File Offset: 0x000A7004
		public static TableSchema.TableColumn KetLuanColumn
		{
			get
			{
				return KskLuotkham.Schema.Columns[18];
			}
		}

		// Token: 0x17001144 RID: 4420
		// (get) Token: 0x06002C3A RID: 11322 RVA: 0x000A8E28 File Offset: 0x000A7028
		public static TableSchema.TableColumn SoKhamColumn
		{
			get
			{
				return KskLuotkham.Schema.Columns[19];
			}
		}

		// Token: 0x17001145 RID: 4421
		// (get) Token: 0x06002C3B RID: 11323 RVA: 0x000A8E4C File Offset: 0x000A704C
		public static TableSchema.TableColumn BacSyThucHienColumn
		{
			get
			{
				return KskLuotkham.Schema.Columns[20];
			}
		}

		// Token: 0x17001146 RID: 4422
		// (get) Token: 0x06002C3C RID: 11324 RVA: 0x000A8E70 File Offset: 0x000A7070
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return KskLuotkham.Schema.Columns[21];
			}
		}

		// Token: 0x17001147 RID: 4423
		// (get) Token: 0x06002C3D RID: 11325 RVA: 0x000A8E94 File Offset: 0x000A7094
		public static TableSchema.TableColumn NgayNhanClsColumn
		{
			get
			{
				return KskLuotkham.Schema.Columns[22];
			}
		}

		// Token: 0x17001148 RID: 4424
		// (get) Token: 0x06002C3E RID: 11326 RVA: 0x000A8EB8 File Offset: 0x000A70B8
		public static TableSchema.TableColumn LoaiSkColumn
		{
			get
			{
				return KskLuotkham.Schema.Columns[23];
			}
		}

		// Token: 0x17001149 RID: 4425
		// (get) Token: 0x06002C3F RID: 11327 RVA: 0x000A8EDC File Offset: 0x000A70DC
		public static TableSchema.TableColumn ChucVuColumn
		{
			get
			{
				return KskLuotkham.Schema.Columns[24];
			}
		}

		// Token: 0x1700114A RID: 4426
		// (get) Token: 0x06002C40 RID: 11328 RVA: 0x000A8F00 File Offset: 0x000A7100
		public static TableSchema.TableColumn IsBenhManTinhColumn
		{
			get
			{
				return KskLuotkham.Schema.Columns[25];
			}
		}

		// Token: 0x1700114B RID: 4427
		// (get) Token: 0x06002C41 RID: 11329 RVA: 0x000A8F24 File Offset: 0x000A7124
		public static TableSchema.TableColumn IsBenhHiemNgheoColumn
		{
			get
			{
				return KskLuotkham.Schema.Columns[26];
			}
		}

		// Token: 0x1700114C RID: 4428
		// (get) Token: 0x06002C42 RID: 11330 RVA: 0x000A8F48 File Offset: 0x000A7148
		public static TableSchema.TableColumn NguoiKetThucColumn
		{
			get
			{
				return KskLuotkham.Schema.Columns[27];
			}
		}

		// Token: 0x1700114D RID: 4429
		// (get) Token: 0x06002C43 RID: 11331 RVA: 0x000A8F6C File Offset: 0x000A716C
		public static TableSchema.TableColumn NgayKetThucColumn
		{
			get
			{
				return KskLuotkham.Schema.Columns[28];
			}
		}

		// Token: 0x1700114E RID: 4430
		// (get) Token: 0x06002C44 RID: 11332 RVA: 0x000A8F90 File Offset: 0x000A7190
		public static TableSchema.TableColumn NgayThanhToanColumn
		{
			get
			{
				return KskLuotkham.Schema.Columns[29];
			}
		}

		// Token: 0x1700114F RID: 4431
		// (get) Token: 0x06002C45 RID: 11333 RVA: 0x000A8FB4 File Offset: 0x000A71B4
		public static TableSchema.TableColumn NguoiThanhToanColumn
		{
			get
			{
				return KskLuotkham.Schema.Columns[30];
			}
		}

		// Token: 0x17001150 RID: 4432
		// (get) Token: 0x06002C46 RID: 11334 RVA: 0x000A8FD8 File Offset: 0x000A71D8
		public static TableSchema.TableColumn TongTienColumn
		{
			get
			{
				return KskLuotkham.Schema.Columns[31];
			}
		}

		// Token: 0x17001151 RID: 4433
		// (get) Token: 0x06002C47 RID: 11335 RVA: 0x000A8FFC File Offset: 0x000A71FC
		public static TableSchema.TableColumn GiamGiaColumn
		{
			get
			{
				return KskLuotkham.Schema.Columns[32];
			}
		}

		// Token: 0x17001152 RID: 4434
		// (get) Token: 0x06002C48 RID: 11336 RVA: 0x000A9020 File Offset: 0x000A7220
		public static TableSchema.TableColumn MoTaThemColumn
		{
			get
			{
				return KskLuotkham.Schema.Columns[33];
			}
		}

		// Token: 0x17001153 RID: 4435
		// (get) Token: 0x06002C49 RID: 11337 RVA: 0x000A9044 File Offset: 0x000A7244
		public static TableSchema.TableColumn GhiChuColumn
		{
			get
			{
				return KskLuotkham.Schema.Columns[34];
			}
		}

		// Token: 0x17001154 RID: 4436
		// (get) Token: 0x06002C4A RID: 11338 RVA: 0x000A9068 File Offset: 0x000A7268
		public static TableSchema.TableColumn NhanXetColumn
		{
			get
			{
				return KskLuotkham.Schema.Columns[35];
			}
		}

		// Token: 0x17001155 RID: 4437
		// (get) Token: 0x06002C4B RID: 11339 RVA: 0x000A908C File Offset: 0x000A728C
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return KskLuotkham.Schema.Columns[36];
			}
		}

		// Token: 0x17001156 RID: 4438
		// (get) Token: 0x06002C4C RID: 11340 RVA: 0x000A90B0 File Offset: 0x000A72B0
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return KskLuotkham.Schema.Columns[37];
			}
		}

		// Token: 0x17001157 RID: 4439
		// (get) Token: 0x06002C4D RID: 11341 RVA: 0x000A90D4 File Offset: 0x000A72D4
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return KskLuotkham.Schema.Columns[38];
			}
		}

		// Token: 0x17001158 RID: 4440
		// (get) Token: 0x06002C4E RID: 11342 RVA: 0x000A90F8 File Offset: 0x000A72F8
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return KskLuotkham.Schema.Columns[39];
			}
		}

		// Token: 0x17001159 RID: 4441
		// (get) Token: 0x06002C4F RID: 11343 RVA: 0x000A911C File Offset: 0x000A731C
		public static TableSchema.TableColumn IpMayTaoColumn
		{
			get
			{
				return KskLuotkham.Schema.Columns[40];
			}
		}

		// Token: 0x1700115A RID: 4442
		// (get) Token: 0x06002C50 RID: 11344 RVA: 0x000A9140 File Offset: 0x000A7340
		public static TableSchema.TableColumn MacMayTaoColumn
		{
			get
			{
				return KskLuotkham.Schema.Columns[41];
			}
		}

		// Token: 0x1700115B RID: 4443
		// (get) Token: 0x06002C51 RID: 11345 RVA: 0x000A9164 File Offset: 0x000A7364
		public static TableSchema.TableColumn IpMaySuaColumn
		{
			get
			{
				return KskLuotkham.Schema.Columns[42];
			}
		}

		// Token: 0x1700115C RID: 4444
		// (get) Token: 0x06002C52 RID: 11346 RVA: 0x000A9188 File Offset: 0x000A7388
		public static TableSchema.TableColumn MacMaySuaColumn
		{
			get
			{
				return KskLuotkham.Schema.Columns[43];
			}
		}

		// Token: 0x06002C53 RID: 11347 RVA: 0x000A91AC File Offset: 0x000A73AC
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06002C54 RID: 11348 RVA: 0x000A91C4 File Offset: 0x000A73C4
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06002C55 RID: 11349 RVA: 0x000A91DC File Offset: 0x000A73DC
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06002C56 RID: 11350 RVA: 0x000A91E4 File Offset: 0x000A73E4
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002C57 RID: 11351 RVA: 0x000A91ED File Offset: 0x000A73ED
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002C58 RID: 11352 RVA: 0x000A91F6 File Offset: 0x000A73F6
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002C59 RID: 11353 RVA: 0x000A9200 File Offset: 0x000A7400
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06002C5A RID: 11354 RVA: 0x000A9218 File Offset: 0x000A7418
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06002C5B RID: 11355 RVA: 0x000A9230 File Offset: 0x000A7430
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06002C5C RID: 11356 RVA: 0x000A9248 File Offset: 0x000A7448
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06002C5D RID: 11357 RVA: 0x000A9260 File Offset: 0x000A7460
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06002C5E RID: 11358 RVA: 0x000A9278 File Offset: 0x000A7478
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06002C5F RID: 11359 RVA: 0x000A928F File Offset: 0x000A748F
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06002C60 RID: 11360 RVA: 0x000A9297 File Offset: 0x000A7497
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06002C61 RID: 11361 RVA: 0x000A929F File Offset: 0x000A749F
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06002C62 RID: 11362 RVA: 0x000A92A8 File Offset: 0x000A74A8
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06002C63 RID: 11363 RVA: 0x000A92C0 File Offset: 0x000A74C0
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06002C64 RID: 11364 RVA: 0x000A92D8 File Offset: 0x000A74D8
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06002C65 RID: 11365 RVA: 0x000A92F0 File Offset: 0x000A74F0
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06002C66 RID: 11366 RVA: 0x000A9307 File Offset: 0x000A7507
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06002C67 RID: 11367 RVA: 0x000A9314 File Offset: 0x000A7514
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06002C68 RID: 11368 RVA: 0x000A932C File Offset: 0x000A752C
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06002C69 RID: 11369 RVA: 0x000A9344 File Offset: 0x000A7544
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06002C6A RID: 11370 RVA: 0x000A935C File Offset: 0x000A755C
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06002C6B RID: 11371 RVA: 0x000A9374 File Offset: 0x000A7574
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06002C6C RID: 11372 RVA: 0x000A938C File Offset: 0x000A758C
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06002C6D RID: 11373 RVA: 0x000A9398 File Offset: 0x000A7598
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06002C6E RID: 11374 RVA: 0x000A93AF File Offset: 0x000A75AF
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06002C6F RID: 11375 RVA: 0x000A93B8 File Offset: 0x000A75B8
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06002C70 RID: 11376 RVA: 0x000A93C4 File Offset: 0x000A75C4
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06002C71 RID: 11377 RVA: 0x000A93DB File Offset: 0x000A75DB
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06002C72 RID: 11378 RVA: 0x000A93E3 File Offset: 0x000A75E3
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06002C73 RID: 11379 RVA: 0x000A93EB File Offset: 0x000A75EB
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06002C74 RID: 11380 RVA: 0x000A93F4 File Offset: 0x000A75F4
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06002C75 RID: 11381 RVA: 0x000A940B File Offset: 0x000A760B
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06002C76 RID: 11382 RVA: 0x000A9414 File Offset: 0x000A7614
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06002C77 RID: 11383 RVA: 0x000A942B File Offset: 0x000A762B
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06002C78 RID: 11384 RVA: 0x000A9434 File Offset: 0x000A7634
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06002C79 RID: 11385 RVA: 0x000A944C File Offset: 0x000A764C
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06002C7A RID: 11386 RVA: 0x000A9464 File Offset: 0x000A7664
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000148 RID: 328
		public struct Columns
		{
			// Token: 0x0400094E RID: 2382
			public static string MaLuotkham = "MaLuotkham";

			// Token: 0x0400094F RID: 2383
			public static string IdNhanVien = "IdNhanVien";

			// Token: 0x04000950 RID: 2384
			public static string MaDangKy = "MaDangKy";

			// Token: 0x04000951 RID: 2385
			public static string SoLo = "SoLo";

			// Token: 0x04000952 RID: 2386
			public static string NgayNhap = "NgayNhap";

			// Token: 0x04000953 RID: 2387
			public static string NgayKham = "NgayKham";

			// Token: 0x04000954 RID: 2388
			public static string NguoiKham = "NguoiKham";

			// Token: 0x04000955 RID: 2389
			public static string BarCode = "BarCode";

			// Token: 0x04000956 RID: 2390
			public static string ChanDoan = "ChanDoan";

			// Token: 0x04000957 RID: 2391
			public static string ChieuCao = "ChieuCao";

			// Token: 0x04000958 RID: 2392
			public static string CanNang = "CanNang";

			// Token: 0x04000959 RID: 2393
			public static string Bmi = "BMI";

			// Token: 0x0400095A RID: 2394
			public static string Mach = "Mach";

			// Token: 0x0400095B RID: 2395
			public static string HuyetAp = "HuyetAp";

			// Token: 0x0400095C RID: 2396
			public static string NoiKhoa = "NoiKhoa";

			// Token: 0x0400095D RID: 2397
			public static string TaiMuiHong = "TaiMuiHong";

			// Token: 0x0400095E RID: 2398
			public static string Mat = "Mat";

			// Token: 0x0400095F RID: 2399
			public static string DaLieu = "DaLieu";

			// Token: 0x04000960 RID: 2400
			public static string KetLuan = "KetLuan";

			// Token: 0x04000961 RID: 2401
			public static string SoKham = "SoKham";

			// Token: 0x04000962 RID: 2402
			public static string BacSyThucHien = "BacSyThucHien";

			// Token: 0x04000963 RID: 2403
			public static string TrangThai = "TrangThai";

			// Token: 0x04000964 RID: 2404
			public static string NgayNhanCls = "NgayNhanCls";

			// Token: 0x04000965 RID: 2405
			public static string LoaiSk = "LoaiSk";

			// Token: 0x04000966 RID: 2406
			public static string ChucVu = "ChucVu";

			// Token: 0x04000967 RID: 2407
			public static string IsBenhManTinh = "IsBenhManTinh";

			// Token: 0x04000968 RID: 2408
			public static string IsBenhHiemNgheo = "IsBenhHiemNgheo";

			// Token: 0x04000969 RID: 2409
			public static string NguoiKetThuc = "NguoiKetThuc";

			// Token: 0x0400096A RID: 2410
			public static string NgayKetThuc = "NgayKetThuc";

			// Token: 0x0400096B RID: 2411
			public static string NgayThanhToan = "NgayThanhToan";

			// Token: 0x0400096C RID: 2412
			public static string NguoiThanhToan = "NguoiThanhToan";

			// Token: 0x0400096D RID: 2413
			public static string TongTien = "TongTien";

			// Token: 0x0400096E RID: 2414
			public static string GiamGia = "GiamGia";

			// Token: 0x0400096F RID: 2415
			public static string MoTaThem = "MoTaThem";

			// Token: 0x04000970 RID: 2416
			public static string GhiChu = "GhiChu";

			// Token: 0x04000971 RID: 2417
			public static string NhanXet = "NhanXet";

			// Token: 0x04000972 RID: 2418
			public static string NguoiTao = "NguoiTao";

			// Token: 0x04000973 RID: 2419
			public static string NgayTao = "NgayTao";

			// Token: 0x04000974 RID: 2420
			public static string NguoiSua = "NguoiSua";

			// Token: 0x04000975 RID: 2421
			public static string NgaySua = "NgaySua";

			// Token: 0x04000976 RID: 2422
			public static string IpMayTao = "IpMayTao";

			// Token: 0x04000977 RID: 2423
			public static string MacMayTao = "MacMayTao";

			// Token: 0x04000978 RID: 2424
			public static string IpMaySua = "IpMaySua";

			// Token: 0x04000979 RID: 2425
			public static string MacMaySua = "MacMaySua";
		}
	}
}
