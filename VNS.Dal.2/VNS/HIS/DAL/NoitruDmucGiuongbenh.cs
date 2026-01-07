using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200017B RID: 379
	[Serializable]
	public class NoitruDmucGiuongbenh : ActiveRecord<NoitruDmucGiuongbenh>, IActiveRecord, IRecordBase
	{
		// Token: 0x0600331E RID: 13086 RVA: 0x000C2C4C File Offset: 0x000C0E4C
		public NoitruDmucGiuongbenh()
		{
			NoitruDmucGiuongbenh.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x0600331F RID: 13087 RVA: 0x000C2C6B File Offset: 0x000C0E6B
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06003320 RID: 13088 RVA: 0x000C2C78 File Offset: 0x000C0E78
		public NoitruDmucGiuongbenh(bool useDatabaseDefaults)
		{
			NoitruDmucGiuongbenh.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06003321 RID: 13089 RVA: 0x000C2CAA File Offset: 0x000C0EAA
		public NoitruDmucGiuongbenh(object keyID)
		{
			NoitruDmucGiuongbenh.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06003322 RID: 13090 RVA: 0x000C2CCA File Offset: 0x000C0ECA
		public NoitruDmucGiuongbenh(string columnName, object columnValue)
		{
			NoitruDmucGiuongbenh.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06003323 RID: 13091 RVA: 0x000C2CEB File Offset: 0x000C0EEB
		protected static void SetSQLProps()
		{
			NoitruDmucGiuongbenh.GetTableSchema();
		}

		// Token: 0x06003324 RID: 13092 RVA: 0x000C2CF4 File Offset: 0x000C0EF4
		public static Query CreateQuery()
		{
			return new Query(NoitruDmucGiuongbenh.Schema);
		}

		// Token: 0x170013E2 RID: 5090
		// (get) Token: 0x06003325 RID: 13093 RVA: 0x000C2D10 File Offset: 0x000C0F10
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<NoitruDmucGiuongbenh>.BaseSchema == null)
				{
					NoitruDmucGiuongbenh.SetSQLProps();
				}
				return RecordBase<NoitruDmucGiuongbenh>.BaseSchema;
			}
		}

		// Token: 0x06003326 RID: 13094 RVA: 0x000C2D3C File Offset: 0x000C0F3C
		private static void GetTableSchema()
		{
			if (!RecordBase<NoitruDmucGiuongbenh>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("noitru_dmuc_giuongbenh", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_giuong";
				tableColumn.DataType = DbType.Int16;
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
				tableColumn2.ColumnName = "ma_giuong";
				tableColumn2.DataType = DbType.AnsiString;
				tableColumn2.MaxLength = 20;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "ten_giuong";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 50;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "('')";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "id_khoanoitru";
				tableColumn4.DataType = DbType.Int16;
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
				tableColumn5.ColumnName = "id_buong";
				tableColumn5.DataType = DbType.Int16;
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
				tableColumn6.ColumnName = "gia_dichvu";
				tableColumn6.DataType = DbType.Decimal;
				tableColumn6.MaxLength = 0;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = false;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "((0))";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "gia_bhyt";
				tableColumn7.DataType = DbType.Decimal;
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
				tableColumn8.ColumnName = "phuthu_dungtuyen";
				tableColumn8.DataType = DbType.Decimal;
				tableColumn8.MaxLength = 0;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = true;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "phuthu_traituyen";
				tableColumn9.DataType = DbType.Decimal;
				tableColumn9.MaxLength = 0;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "gia_khac";
				tableColumn10.DataType = DbType.Decimal;
				tableColumn10.MaxLength = 0;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "songuoi_toida";
				tableColumn11.DataType = DbType.Int16;
				tableColumn11.MaxLength = 0;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = false;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "((1))";
				tableColumn11.ForeignKeyTableName = "";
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
				tableColumn12.DefaultSetting = "";
				tableColumn12.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn12);
				TableSchema.TableColumn tableColumn13 = new TableSchema.TableColumn(table);
				tableColumn13.ColumnName = "ma_donvitinh";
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
				tableColumn14.ColumnName = "trang_thai";
				tableColumn14.DataType = DbType.Byte;
				tableColumn14.MaxLength = 0;
				tableColumn14.AutoIncrement = false;
				tableColumn14.IsNullable = true;
				tableColumn14.IsPrimaryKey = false;
				tableColumn14.IsForeignKey = false;
				tableColumn14.IsReadOnly = false;
				tableColumn14.DefaultSetting = "";
				tableColumn14.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn14);
				TableSchema.TableColumn tableColumn15 = new TableSchema.TableColumn(table);
				tableColumn15.ColumnName = "tthai_tunguyen";
				tableColumn15.DataType = DbType.Byte;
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
				tableColumn16.ColumnName = "dang_sudung";
				tableColumn16.DataType = DbType.Byte;
				tableColumn16.MaxLength = 0;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = true;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				tableColumn16.DefaultSetting = "";
				tableColumn16.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "stt_hthi";
				tableColumn17.DataType = DbType.Int16;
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
				tableColumn18.ColumnName = "ten_bhyt";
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
				tableColumn19.ColumnName = "ma_bhyt";
				tableColumn19.DataType = DbType.AnsiString;
				tableColumn19.MaxLength = 20;
				tableColumn19.AutoIncrement = false;
				tableColumn19.IsNullable = true;
				tableColumn19.IsPrimaryKey = false;
				tableColumn19.IsForeignKey = false;
				tableColumn19.IsReadOnly = false;
				tableColumn19.DefaultSetting = "";
				tableColumn19.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn19);
				RecordBase<NoitruDmucGiuongbenh>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("noitru_dmuc_giuongbenh", table);
			}
		}

		// Token: 0x170013E3 RID: 5091
		// (get) Token: 0x06003327 RID: 13095 RVA: 0x000C36CC File Offset: 0x000C18CC
		// (set) Token: 0x06003328 RID: 13096 RVA: 0x000C36E9 File Offset: 0x000C18E9
		[XmlAttribute("IdGiuong")]
		[Bindable(true)]
		public short IdGiuong
		{
			get
			{
				return base.GetColumnValue<short>(NoitruDmucGiuongbenh.Columns.IdGiuong);
			}
			set
			{
				base.SetColumnValue(NoitruDmucGiuongbenh.Columns.IdGiuong, value);
			}
		}

		// Token: 0x170013E4 RID: 5092
		// (get) Token: 0x06003329 RID: 13097 RVA: 0x000C3700 File Offset: 0x000C1900
		// (set) Token: 0x0600332A RID: 13098 RVA: 0x000C371D File Offset: 0x000C191D
		[XmlAttribute("MaGiuong")]
		[Bindable(true)]
		public string MaGiuong
		{
			get
			{
				return base.GetColumnValue<string>(NoitruDmucGiuongbenh.Columns.MaGiuong);
			}
			set
			{
				base.SetColumnValue(NoitruDmucGiuongbenh.Columns.MaGiuong, value);
			}
		}

		// Token: 0x170013E5 RID: 5093
		// (get) Token: 0x0600332B RID: 13099 RVA: 0x000C3730 File Offset: 0x000C1930
		// (set) Token: 0x0600332C RID: 13100 RVA: 0x000C374D File Offset: 0x000C194D
		[Bindable(true)]
		[XmlAttribute("TenGiuong")]
		public string TenGiuong
		{
			get
			{
				return base.GetColumnValue<string>(NoitruDmucGiuongbenh.Columns.TenGiuong);
			}
			set
			{
				base.SetColumnValue(NoitruDmucGiuongbenh.Columns.TenGiuong, value);
			}
		}

		// Token: 0x170013E6 RID: 5094
		// (get) Token: 0x0600332D RID: 13101 RVA: 0x000C3760 File Offset: 0x000C1960
		// (set) Token: 0x0600332E RID: 13102 RVA: 0x000C377D File Offset: 0x000C197D
		[XmlAttribute("IdKhoanoitru")]
		[Bindable(true)]
		public short IdKhoanoitru
		{
			get
			{
				return base.GetColumnValue<short>(NoitruDmucGiuongbenh.Columns.IdKhoanoitru);
			}
			set
			{
				base.SetColumnValue(NoitruDmucGiuongbenh.Columns.IdKhoanoitru, value);
			}
		}

		// Token: 0x170013E7 RID: 5095
		// (get) Token: 0x0600332F RID: 13103 RVA: 0x000C3794 File Offset: 0x000C1994
		// (set) Token: 0x06003330 RID: 13104 RVA: 0x000C37B1 File Offset: 0x000C19B1
		[XmlAttribute("IdBuong")]
		[Bindable(true)]
		public short IdBuong
		{
			get
			{
				return base.GetColumnValue<short>(NoitruDmucGiuongbenh.Columns.IdBuong);
			}
			set
			{
				base.SetColumnValue(NoitruDmucGiuongbenh.Columns.IdBuong, value);
			}
		}

		// Token: 0x170013E8 RID: 5096
		// (get) Token: 0x06003331 RID: 13105 RVA: 0x000C37C8 File Offset: 0x000C19C8
		// (set) Token: 0x06003332 RID: 13106 RVA: 0x000C37E5 File Offset: 0x000C19E5
		[XmlAttribute("GiaDichvu")]
		[Bindable(true)]
		public decimal GiaDichvu
		{
			get
			{
				return base.GetColumnValue<decimal>(NoitruDmucGiuongbenh.Columns.GiaDichvu);
			}
			set
			{
				base.SetColumnValue(NoitruDmucGiuongbenh.Columns.GiaDichvu, value);
			}
		}

		// Token: 0x170013E9 RID: 5097
		// (get) Token: 0x06003333 RID: 13107 RVA: 0x000C37FC File Offset: 0x000C19FC
		// (set) Token: 0x06003334 RID: 13108 RVA: 0x000C3819 File Offset: 0x000C1A19
		[Bindable(true)]
		[XmlAttribute("GiaBhyt")]
		public decimal? GiaBhyt
		{
			get
			{
				return base.GetColumnValue<decimal?>(NoitruDmucGiuongbenh.Columns.GiaBhyt);
			}
			set
			{
				base.SetColumnValue(NoitruDmucGiuongbenh.Columns.GiaBhyt, value);
			}
		}

		// Token: 0x170013EA RID: 5098
		// (get) Token: 0x06003335 RID: 13109 RVA: 0x000C3830 File Offset: 0x000C1A30
		// (set) Token: 0x06003336 RID: 13110 RVA: 0x000C384D File Offset: 0x000C1A4D
		[XmlAttribute("PhuthuDungtuyen")]
		[Bindable(true)]
		public decimal? PhuthuDungtuyen
		{
			get
			{
				return base.GetColumnValue<decimal?>(NoitruDmucGiuongbenh.Columns.PhuthuDungtuyen);
			}
			set
			{
				base.SetColumnValue(NoitruDmucGiuongbenh.Columns.PhuthuDungtuyen, value);
			}
		}

		// Token: 0x170013EB RID: 5099
		// (get) Token: 0x06003337 RID: 13111 RVA: 0x000C3864 File Offset: 0x000C1A64
		// (set) Token: 0x06003338 RID: 13112 RVA: 0x000C3881 File Offset: 0x000C1A81
		[Bindable(true)]
		[XmlAttribute("PhuthuTraituyen")]
		public decimal? PhuthuTraituyen
		{
			get
			{
				return base.GetColumnValue<decimal?>(NoitruDmucGiuongbenh.Columns.PhuthuTraituyen);
			}
			set
			{
				base.SetColumnValue(NoitruDmucGiuongbenh.Columns.PhuthuTraituyen, value);
			}
		}

		// Token: 0x170013EC RID: 5100
		// (get) Token: 0x06003339 RID: 13113 RVA: 0x000C3898 File Offset: 0x000C1A98
		// (set) Token: 0x0600333A RID: 13114 RVA: 0x000C38B5 File Offset: 0x000C1AB5
		[Bindable(true)]
		[XmlAttribute("GiaKhac")]
		public decimal? GiaKhac
		{
			get
			{
				return base.GetColumnValue<decimal?>(NoitruDmucGiuongbenh.Columns.GiaKhac);
			}
			set
			{
				base.SetColumnValue(NoitruDmucGiuongbenh.Columns.GiaKhac, value);
			}
		}

		// Token: 0x170013ED RID: 5101
		// (get) Token: 0x0600333B RID: 13115 RVA: 0x000C38CC File Offset: 0x000C1ACC
		// (set) Token: 0x0600333C RID: 13116 RVA: 0x000C38E9 File Offset: 0x000C1AE9
		[Bindable(true)]
		[XmlAttribute("SonguoiToida")]
		public short SonguoiToida
		{
			get
			{
				return base.GetColumnValue<short>(NoitruDmucGiuongbenh.Columns.SonguoiToida);
			}
			set
			{
				base.SetColumnValue(NoitruDmucGiuongbenh.Columns.SonguoiToida, value);
			}
		}

		// Token: 0x170013EE RID: 5102
		// (get) Token: 0x0600333D RID: 13117 RVA: 0x000C3900 File Offset: 0x000C1B00
		// (set) Token: 0x0600333E RID: 13118 RVA: 0x000C391D File Offset: 0x000C1B1D
		[XmlAttribute("MotaThem")]
		[Bindable(true)]
		public string MotaThem
		{
			get
			{
				return base.GetColumnValue<string>(NoitruDmucGiuongbenh.Columns.MotaThem);
			}
			set
			{
				base.SetColumnValue(NoitruDmucGiuongbenh.Columns.MotaThem, value);
			}
		}

		// Token: 0x170013EF RID: 5103
		// (get) Token: 0x0600333F RID: 13119 RVA: 0x000C3930 File Offset: 0x000C1B30
		// (set) Token: 0x06003340 RID: 13120 RVA: 0x000C394D File Offset: 0x000C1B4D
		[XmlAttribute("MaDonvitinh")]
		[Bindable(true)]
		public string MaDonvitinh
		{
			get
			{
				return base.GetColumnValue<string>(NoitruDmucGiuongbenh.Columns.MaDonvitinh);
			}
			set
			{
				base.SetColumnValue(NoitruDmucGiuongbenh.Columns.MaDonvitinh, value);
			}
		}

		// Token: 0x170013F0 RID: 5104
		// (get) Token: 0x06003341 RID: 13121 RVA: 0x000C3960 File Offset: 0x000C1B60
		// (set) Token: 0x06003342 RID: 13122 RVA: 0x000C397D File Offset: 0x000C1B7D
		[XmlAttribute("TrangThai")]
		[Bindable(true)]
		public byte? TrangThai
		{
			get
			{
				return base.GetColumnValue<byte?>(NoitruDmucGiuongbenh.Columns.TrangThai);
			}
			set
			{
				base.SetColumnValue(NoitruDmucGiuongbenh.Columns.TrangThai, value);
			}
		}

		// Token: 0x170013F1 RID: 5105
		// (get) Token: 0x06003343 RID: 13123 RVA: 0x000C3994 File Offset: 0x000C1B94
		// (set) Token: 0x06003344 RID: 13124 RVA: 0x000C39B1 File Offset: 0x000C1BB1
		[Bindable(true)]
		[XmlAttribute("TthaiTunguyen")]
		public byte? TthaiTunguyen
		{
			get
			{
				return base.GetColumnValue<byte?>(NoitruDmucGiuongbenh.Columns.TthaiTunguyen);
			}
			set
			{
				base.SetColumnValue(NoitruDmucGiuongbenh.Columns.TthaiTunguyen, value);
			}
		}

		// Token: 0x170013F2 RID: 5106
		// (get) Token: 0x06003345 RID: 13125 RVA: 0x000C39C8 File Offset: 0x000C1BC8
		// (set) Token: 0x06003346 RID: 13126 RVA: 0x000C39E5 File Offset: 0x000C1BE5
		[XmlAttribute("DangSudung")]
		[Bindable(true)]
		public byte? DangSudung
		{
			get
			{
				return base.GetColumnValue<byte?>(NoitruDmucGiuongbenh.Columns.DangSudung);
			}
			set
			{
				base.SetColumnValue(NoitruDmucGiuongbenh.Columns.DangSudung, value);
			}
		}

		// Token: 0x170013F3 RID: 5107
		// (get) Token: 0x06003347 RID: 13127 RVA: 0x000C39FC File Offset: 0x000C1BFC
		// (set) Token: 0x06003348 RID: 13128 RVA: 0x000C3A19 File Offset: 0x000C1C19
		[XmlAttribute("SttHthi")]
		[Bindable(true)]
		public short? SttHthi
		{
			get
			{
				return base.GetColumnValue<short?>(NoitruDmucGiuongbenh.Columns.SttHthi);
			}
			set
			{
				base.SetColumnValue(NoitruDmucGiuongbenh.Columns.SttHthi, value);
			}
		}

		// Token: 0x170013F4 RID: 5108
		// (get) Token: 0x06003349 RID: 13129 RVA: 0x000C3A30 File Offset: 0x000C1C30
		// (set) Token: 0x0600334A RID: 13130 RVA: 0x000C3A4D File Offset: 0x000C1C4D
		[Bindable(true)]
		[XmlAttribute("TenBhyt")]
		public string TenBhyt
		{
			get
			{
				return base.GetColumnValue<string>(NoitruDmucGiuongbenh.Columns.TenBhyt);
			}
			set
			{
				base.SetColumnValue(NoitruDmucGiuongbenh.Columns.TenBhyt, value);
			}
		}

		// Token: 0x170013F5 RID: 5109
		// (get) Token: 0x0600334B RID: 13131 RVA: 0x000C3A60 File Offset: 0x000C1C60
		// (set) Token: 0x0600334C RID: 13132 RVA: 0x000C3A7D File Offset: 0x000C1C7D
		[XmlAttribute("MaBhyt")]
		[Bindable(true)]
		public string MaBhyt
		{
			get
			{
				return base.GetColumnValue<string>(NoitruDmucGiuongbenh.Columns.MaBhyt);
			}
			set
			{
				base.SetColumnValue(NoitruDmucGiuongbenh.Columns.MaBhyt, value);
			}
		}

		// Token: 0x0600334D RID: 13133 RVA: 0x000C3A90 File Offset: 0x000C1C90
		public static void Insert(string varMaGiuong, string varTenGiuong, short varIdKhoanoitru, short varIdBuong, decimal varGiaDichvu, decimal? varGiaBhyt, decimal? varPhuthuDungtuyen, decimal? varPhuthuTraituyen, decimal? varGiaKhac, short varSonguoiToida, string varMotaThem, string varMaDonvitinh, byte? varTrangThai, byte? varTthaiTunguyen, byte? varDangSudung, short? varSttHthi, string varTenBhyt, string varMaBhyt)
		{
			NoitruDmucGiuongbenh noitruDmucGiuongbenh = new NoitruDmucGiuongbenh();
			noitruDmucGiuongbenh.MaGiuong = varMaGiuong;
			noitruDmucGiuongbenh.TenGiuong = varTenGiuong;
			noitruDmucGiuongbenh.IdKhoanoitru = varIdKhoanoitru;
			noitruDmucGiuongbenh.IdBuong = varIdBuong;
			noitruDmucGiuongbenh.GiaDichvu = varGiaDichvu;
			noitruDmucGiuongbenh.GiaBhyt = varGiaBhyt;
			noitruDmucGiuongbenh.PhuthuDungtuyen = varPhuthuDungtuyen;
			noitruDmucGiuongbenh.PhuthuTraituyen = varPhuthuTraituyen;
			noitruDmucGiuongbenh.GiaKhac = varGiaKhac;
			noitruDmucGiuongbenh.SonguoiToida = varSonguoiToida;
			noitruDmucGiuongbenh.MotaThem = varMotaThem;
			noitruDmucGiuongbenh.MaDonvitinh = varMaDonvitinh;
			noitruDmucGiuongbenh.TrangThai = varTrangThai;
			noitruDmucGiuongbenh.TthaiTunguyen = varTthaiTunguyen;
			noitruDmucGiuongbenh.DangSudung = varDangSudung;
			noitruDmucGiuongbenh.SttHthi = varSttHthi;
			noitruDmucGiuongbenh.TenBhyt = varTenBhyt;
			noitruDmucGiuongbenh.MaBhyt = varMaBhyt;
			if (HttpContext.Current != null)
			{
				noitruDmucGiuongbenh.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				noitruDmucGiuongbenh.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x0600334E RID: 13134 RVA: 0x000C3B84 File Offset: 0x000C1D84
		public static void Update(short varIdGiuong, string varMaGiuong, string varTenGiuong, short varIdKhoanoitru, short varIdBuong, decimal varGiaDichvu, decimal? varGiaBhyt, decimal? varPhuthuDungtuyen, decimal? varPhuthuTraituyen, decimal? varGiaKhac, short varSonguoiToida, string varMotaThem, string varMaDonvitinh, byte? varTrangThai, byte? varTthaiTunguyen, byte? varDangSudung, short? varSttHthi, string varTenBhyt, string varMaBhyt)
		{
			NoitruDmucGiuongbenh noitruDmucGiuongbenh = new NoitruDmucGiuongbenh();
			noitruDmucGiuongbenh.IdGiuong = varIdGiuong;
			noitruDmucGiuongbenh.MaGiuong = varMaGiuong;
			noitruDmucGiuongbenh.TenGiuong = varTenGiuong;
			noitruDmucGiuongbenh.IdKhoanoitru = varIdKhoanoitru;
			noitruDmucGiuongbenh.IdBuong = varIdBuong;
			noitruDmucGiuongbenh.GiaDichvu = varGiaDichvu;
			noitruDmucGiuongbenh.GiaBhyt = varGiaBhyt;
			noitruDmucGiuongbenh.PhuthuDungtuyen = varPhuthuDungtuyen;
			noitruDmucGiuongbenh.PhuthuTraituyen = varPhuthuTraituyen;
			noitruDmucGiuongbenh.GiaKhac = varGiaKhac;
			noitruDmucGiuongbenh.SonguoiToida = varSonguoiToida;
			noitruDmucGiuongbenh.MotaThem = varMotaThem;
			noitruDmucGiuongbenh.MaDonvitinh = varMaDonvitinh;
			noitruDmucGiuongbenh.TrangThai = varTrangThai;
			noitruDmucGiuongbenh.TthaiTunguyen = varTthaiTunguyen;
			noitruDmucGiuongbenh.DangSudung = varDangSudung;
			noitruDmucGiuongbenh.SttHthi = varSttHthi;
			noitruDmucGiuongbenh.TenBhyt = varTenBhyt;
			noitruDmucGiuongbenh.MaBhyt = varMaBhyt;
			noitruDmucGiuongbenh.IsNew = false;
			if (HttpContext.Current != null)
			{
				noitruDmucGiuongbenh.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				noitruDmucGiuongbenh.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x170013F6 RID: 5110
		// (get) Token: 0x0600334F RID: 13135 RVA: 0x000C3C88 File Offset: 0x000C1E88
		public static TableSchema.TableColumn IdGiuongColumn
		{
			get
			{
				return NoitruDmucGiuongbenh.Schema.Columns[0];
			}
		}

		// Token: 0x170013F7 RID: 5111
		// (get) Token: 0x06003350 RID: 13136 RVA: 0x000C3CAC File Offset: 0x000C1EAC
		public static TableSchema.TableColumn MaGiuongColumn
		{
			get
			{
				return NoitruDmucGiuongbenh.Schema.Columns[1];
			}
		}

		// Token: 0x170013F8 RID: 5112
		// (get) Token: 0x06003351 RID: 13137 RVA: 0x000C3CD0 File Offset: 0x000C1ED0
		public static TableSchema.TableColumn TenGiuongColumn
		{
			get
			{
				return NoitruDmucGiuongbenh.Schema.Columns[2];
			}
		}

		// Token: 0x170013F9 RID: 5113
		// (get) Token: 0x06003352 RID: 13138 RVA: 0x000C3CF4 File Offset: 0x000C1EF4
		public static TableSchema.TableColumn IdKhoanoitruColumn
		{
			get
			{
				return NoitruDmucGiuongbenh.Schema.Columns[3];
			}
		}

		// Token: 0x170013FA RID: 5114
		// (get) Token: 0x06003353 RID: 13139 RVA: 0x000C3D18 File Offset: 0x000C1F18
		public static TableSchema.TableColumn IdBuongColumn
		{
			get
			{
				return NoitruDmucGiuongbenh.Schema.Columns[4];
			}
		}

		// Token: 0x170013FB RID: 5115
		// (get) Token: 0x06003354 RID: 13140 RVA: 0x000C3D3C File Offset: 0x000C1F3C
		public static TableSchema.TableColumn GiaDichvuColumn
		{
			get
			{
				return NoitruDmucGiuongbenh.Schema.Columns[5];
			}
		}

		// Token: 0x170013FC RID: 5116
		// (get) Token: 0x06003355 RID: 13141 RVA: 0x000C3D60 File Offset: 0x000C1F60
		public static TableSchema.TableColumn GiaBhytColumn
		{
			get
			{
				return NoitruDmucGiuongbenh.Schema.Columns[6];
			}
		}

		// Token: 0x170013FD RID: 5117
		// (get) Token: 0x06003356 RID: 13142 RVA: 0x000C3D84 File Offset: 0x000C1F84
		public static TableSchema.TableColumn PhuthuDungtuyenColumn
		{
			get
			{
				return NoitruDmucGiuongbenh.Schema.Columns[7];
			}
		}

		// Token: 0x170013FE RID: 5118
		// (get) Token: 0x06003357 RID: 13143 RVA: 0x000C3DA8 File Offset: 0x000C1FA8
		public static TableSchema.TableColumn PhuthuTraituyenColumn
		{
			get
			{
				return NoitruDmucGiuongbenh.Schema.Columns[8];
			}
		}

		// Token: 0x170013FF RID: 5119
		// (get) Token: 0x06003358 RID: 13144 RVA: 0x000C3DCC File Offset: 0x000C1FCC
		public static TableSchema.TableColumn GiaKhacColumn
		{
			get
			{
				return NoitruDmucGiuongbenh.Schema.Columns[9];
			}
		}

		// Token: 0x17001400 RID: 5120
		// (get) Token: 0x06003359 RID: 13145 RVA: 0x000C3DF0 File Offset: 0x000C1FF0
		public static TableSchema.TableColumn SonguoiToidaColumn
		{
			get
			{
				return NoitruDmucGiuongbenh.Schema.Columns[10];
			}
		}

		// Token: 0x17001401 RID: 5121
		// (get) Token: 0x0600335A RID: 13146 RVA: 0x000C3E14 File Offset: 0x000C2014
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return NoitruDmucGiuongbenh.Schema.Columns[11];
			}
		}

		// Token: 0x17001402 RID: 5122
		// (get) Token: 0x0600335B RID: 13147 RVA: 0x000C3E38 File Offset: 0x000C2038
		public static TableSchema.TableColumn MaDonvitinhColumn
		{
			get
			{
				return NoitruDmucGiuongbenh.Schema.Columns[12];
			}
		}

		// Token: 0x17001403 RID: 5123
		// (get) Token: 0x0600335C RID: 13148 RVA: 0x000C3E5C File Offset: 0x000C205C
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return NoitruDmucGiuongbenh.Schema.Columns[13];
			}
		}

		// Token: 0x17001404 RID: 5124
		// (get) Token: 0x0600335D RID: 13149 RVA: 0x000C3E80 File Offset: 0x000C2080
		public static TableSchema.TableColumn TthaiTunguyenColumn
		{
			get
			{
				return NoitruDmucGiuongbenh.Schema.Columns[14];
			}
		}

		// Token: 0x17001405 RID: 5125
		// (get) Token: 0x0600335E RID: 13150 RVA: 0x000C3EA4 File Offset: 0x000C20A4
		public static TableSchema.TableColumn DangSudungColumn
		{
			get
			{
				return NoitruDmucGiuongbenh.Schema.Columns[15];
			}
		}

		// Token: 0x17001406 RID: 5126
		// (get) Token: 0x0600335F RID: 13151 RVA: 0x000C3EC8 File Offset: 0x000C20C8
		public static TableSchema.TableColumn SttHthiColumn
		{
			get
			{
				return NoitruDmucGiuongbenh.Schema.Columns[16];
			}
		}

		// Token: 0x17001407 RID: 5127
		// (get) Token: 0x06003360 RID: 13152 RVA: 0x000C3EEC File Offset: 0x000C20EC
		public static TableSchema.TableColumn TenBhytColumn
		{
			get
			{
				return NoitruDmucGiuongbenh.Schema.Columns[17];
			}
		}

		// Token: 0x17001408 RID: 5128
		// (get) Token: 0x06003361 RID: 13153 RVA: 0x000C3F10 File Offset: 0x000C2110
		public static TableSchema.TableColumn MaBhytColumn
		{
			get
			{
				return NoitruDmucGiuongbenh.Schema.Columns[18];
			}
		}

		// Token: 0x06003362 RID: 13154 RVA: 0x000C3F34 File Offset: 0x000C2134
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06003363 RID: 13155 RVA: 0x000C3F4C File Offset: 0x000C214C
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06003364 RID: 13156 RVA: 0x000C3F64 File Offset: 0x000C2164
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06003365 RID: 13157 RVA: 0x000C3F6C File Offset: 0x000C216C
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003366 RID: 13158 RVA: 0x000C3F75 File Offset: 0x000C2175
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003367 RID: 13159 RVA: 0x000C3F7E File Offset: 0x000C217E
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003368 RID: 13160 RVA: 0x000C3F88 File Offset: 0x000C2188
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06003369 RID: 13161 RVA: 0x000C3FA0 File Offset: 0x000C21A0
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x0600336A RID: 13162 RVA: 0x000C3FB8 File Offset: 0x000C21B8
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x0600336B RID: 13163 RVA: 0x000C3FD0 File Offset: 0x000C21D0
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x0600336C RID: 13164 RVA: 0x000C3FE8 File Offset: 0x000C21E8
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x0600336D RID: 13165 RVA: 0x000C4000 File Offset: 0x000C2200
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x0600336E RID: 13166 RVA: 0x000C4017 File Offset: 0x000C2217
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x0600336F RID: 13167 RVA: 0x000C401F File Offset: 0x000C221F
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06003370 RID: 13168 RVA: 0x000C4027 File Offset: 0x000C2227
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06003371 RID: 13169 RVA: 0x000C4030 File Offset: 0x000C2230
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06003372 RID: 13170 RVA: 0x000C4048 File Offset: 0x000C2248
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06003373 RID: 13171 RVA: 0x000C4060 File Offset: 0x000C2260
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06003374 RID: 13172 RVA: 0x000C4078 File Offset: 0x000C2278
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06003375 RID: 13173 RVA: 0x000C408F File Offset: 0x000C228F
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06003376 RID: 13174 RVA: 0x000C409C File Offset: 0x000C229C
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06003377 RID: 13175 RVA: 0x000C40B4 File Offset: 0x000C22B4
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06003378 RID: 13176 RVA: 0x000C40CC File Offset: 0x000C22CC
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06003379 RID: 13177 RVA: 0x000C40E4 File Offset: 0x000C22E4
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x0600337A RID: 13178 RVA: 0x000C40FC File Offset: 0x000C22FC
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x0600337B RID: 13179 RVA: 0x000C4114 File Offset: 0x000C2314
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x0600337C RID: 13180 RVA: 0x000C4120 File Offset: 0x000C2320
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x0600337D RID: 13181 RVA: 0x000C4137 File Offset: 0x000C2337
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x0600337E RID: 13182 RVA: 0x000C4140 File Offset: 0x000C2340
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x0600337F RID: 13183 RVA: 0x000C414C File Offset: 0x000C234C
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06003380 RID: 13184 RVA: 0x000C4163 File Offset: 0x000C2363
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06003381 RID: 13185 RVA: 0x000C416B File Offset: 0x000C236B
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06003382 RID: 13186 RVA: 0x000C4173 File Offset: 0x000C2373
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06003383 RID: 13187 RVA: 0x000C417C File Offset: 0x000C237C
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06003384 RID: 13188 RVA: 0x000C4193 File Offset: 0x000C2393
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06003385 RID: 13189 RVA: 0x000C419C File Offset: 0x000C239C
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06003386 RID: 13190 RVA: 0x000C41B3 File Offset: 0x000C23B3
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06003387 RID: 13191 RVA: 0x000C41BC File Offset: 0x000C23BC
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06003388 RID: 13192 RVA: 0x000C41D4 File Offset: 0x000C23D4
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06003389 RID: 13193 RVA: 0x000C41EC File Offset: 0x000C23EC
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x0200017C RID: 380
		public struct Columns
		{
			// Token: 0x04000ACA RID: 2762
			public static string IdGiuong = "id_giuong";

			// Token: 0x04000ACB RID: 2763
			public static string MaGiuong = "ma_giuong";

			// Token: 0x04000ACC RID: 2764
			public static string TenGiuong = "ten_giuong";

			// Token: 0x04000ACD RID: 2765
			public static string IdKhoanoitru = "id_khoanoitru";

			// Token: 0x04000ACE RID: 2766
			public static string IdBuong = "id_buong";

			// Token: 0x04000ACF RID: 2767
			public static string GiaDichvu = "gia_dichvu";

			// Token: 0x04000AD0 RID: 2768
			public static string GiaBhyt = "gia_bhyt";

			// Token: 0x04000AD1 RID: 2769
			public static string PhuthuDungtuyen = "phuthu_dungtuyen";

			// Token: 0x04000AD2 RID: 2770
			public static string PhuthuTraituyen = "phuthu_traituyen";

			// Token: 0x04000AD3 RID: 2771
			public static string GiaKhac = "gia_khac";

			// Token: 0x04000AD4 RID: 2772
			public static string SonguoiToida = "songuoi_toida";

			// Token: 0x04000AD5 RID: 2773
			public static string MotaThem = "mota_them";

			// Token: 0x04000AD6 RID: 2774
			public static string MaDonvitinh = "ma_donvitinh";

			// Token: 0x04000AD7 RID: 2775
			public static string TrangThai = "trang_thai";

			// Token: 0x04000AD8 RID: 2776
			public static string TthaiTunguyen = "tthai_tunguyen";

			// Token: 0x04000AD9 RID: 2777
			public static string DangSudung = "dang_sudung";

			// Token: 0x04000ADA RID: 2778
			public static string SttHthi = "stt_hthi";

			// Token: 0x04000ADB RID: 2779
			public static string TenBhyt = "ten_bhyt";

			// Token: 0x04000ADC RID: 2780
			public static string MaBhyt = "ma_bhyt";
		}
	}
}
