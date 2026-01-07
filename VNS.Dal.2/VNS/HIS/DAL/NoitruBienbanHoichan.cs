using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200016F RID: 367
	[Serializable]
	public class NoitruBienbanHoichan : ActiveRecord<NoitruBienbanHoichan>, IActiveRecord, IRecordBase
	{
		// Token: 0x060031E3 RID: 12771 RVA: 0x000BEBF8 File Offset: 0x000BCDF8
		public NoitruBienbanHoichan()
		{
			NoitruBienbanHoichan.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060031E4 RID: 12772 RVA: 0x000BEC17 File Offset: 0x000BCE17
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060031E5 RID: 12773 RVA: 0x000BEC24 File Offset: 0x000BCE24
		public NoitruBienbanHoichan(bool useDatabaseDefaults)
		{
			NoitruBienbanHoichan.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060031E6 RID: 12774 RVA: 0x000BEC56 File Offset: 0x000BCE56
		public NoitruBienbanHoichan(object keyID)
		{
			NoitruBienbanHoichan.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060031E7 RID: 12775 RVA: 0x000BEC76 File Offset: 0x000BCE76
		public NoitruBienbanHoichan(string columnName, object columnValue)
		{
			NoitruBienbanHoichan.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060031E8 RID: 12776 RVA: 0x000BEC97 File Offset: 0x000BCE97
		protected static void SetSQLProps()
		{
			NoitruBienbanHoichan.GetTableSchema();
		}

		// Token: 0x060031E9 RID: 12777 RVA: 0x000BECA0 File Offset: 0x000BCEA0
		public static Query CreateQuery()
		{
			return new Query(NoitruBienbanHoichan.Schema);
		}

		// Token: 0x17001388 RID: 5000
		// (get) Token: 0x060031EA RID: 12778 RVA: 0x000BECBC File Offset: 0x000BCEBC
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<NoitruBienbanHoichan>.BaseSchema == null)
				{
					NoitruBienbanHoichan.SetSQLProps();
				}
				return RecordBase<NoitruBienbanHoichan>.BaseSchema;
			}
		}

		// Token: 0x060031EB RID: 12779 RVA: 0x000BECE8 File Offset: 0x000BCEE8
		private static void GetTableSchema()
		{
			if (!RecordBase<NoitruBienbanHoichan>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("noitru_bienban_hoichan", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id";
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
				tableColumn2.ColumnName = "id_benhnhan";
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
				tableColumn3.ColumnName = "ma_luotkham";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 50;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "id_buong";
				tableColumn4.DataType = DbType.Int32;
				tableColumn4.MaxLength = 0;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = true;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "id_giuong";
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
				tableColumn6.ColumnName = "chan_doan";
				tableColumn6.DataType = DbType.String;
				tableColumn6.MaxLength = 200;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = true;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "chu_toa";
				tableColumn7.DataType = DbType.String;
				tableColumn7.MaxLength = 200;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "thu_ky";
				tableColumn8.DataType = DbType.String;
				tableColumn8.MaxLength = 200;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = true;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "thanh_vien";
				tableColumn9.DataType = DbType.String;
				tableColumn9.MaxLength = 200;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "ngay_lap";
				tableColumn10.DataType = DbType.DateTime;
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
				tableColumn11.ColumnName = "tomtat_qtrinh";
				tableColumn11.DataType = DbType.String;
				tableColumn11.MaxLength = 2000;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "ketluan";
				tableColumn12.DataType = DbType.String;
				tableColumn12.MaxLength = 2000;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = true;
				tableColumn12.IsPrimaryKey = false;
				tableColumn12.IsForeignKey = false;
				tableColumn12.IsReadOnly = false;
				tableColumn12.DefaultSetting = "";
				tableColumn12.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn12);
				TableSchema.TableColumn tableColumn13 = new TableSchema.TableColumn(table);
				tableColumn13.ColumnName = "huong_dtri";
				tableColumn13.DataType = DbType.String;
				tableColumn13.MaxLength = 2000;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = true;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				tableColumn13.DefaultSetting = "";
				tableColumn13.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "ngay_tao";
				tableColumn14.DataType = DbType.DateTime;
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
				tableColumn15.ColumnName = "nguoi_tao";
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
				tableColumn16.ColumnName = "ngay_sua";
				tableColumn16.DataType = DbType.DateTime;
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
				tableColumn17.ColumnName = "nguoi_sua";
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
				tableColumn18.ColumnName = "ip_maytao";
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
				tableColumn19.ColumnName = "ip_maysua";
				tableColumn19.DataType = DbType.String;
				tableColumn19.MaxLength = 50;
				tableColumn19.AutoIncrement = false;
				tableColumn19.IsNullable = true;
				tableColumn19.IsPrimaryKey = false;
				tableColumn19.IsForeignKey = false;
				tableColumn19.IsReadOnly = false;
				tableColumn19.DefaultSetting = "";
				tableColumn19.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn19);
				RecordBase<NoitruBienbanHoichan>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("noitru_bienban_hoichan", table);
			}
		}

		// Token: 0x17001389 RID: 5001
		// (get) Token: 0x060031EC RID: 12780 RVA: 0x000BF698 File Offset: 0x000BD898
		// (set) Token: 0x060031ED RID: 12781 RVA: 0x000BF6B5 File Offset: 0x000BD8B5
		[XmlAttribute("Id")]
		[Bindable(true)]
		public long Id
		{
			get
			{
				return base.GetColumnValue<long>(NoitruBienbanHoichan.Columns.Id);
			}
			set
			{
				base.SetColumnValue(NoitruBienbanHoichan.Columns.Id, value);
			}
		}

		// Token: 0x1700138A RID: 5002
		// (get) Token: 0x060031EE RID: 12782 RVA: 0x000BF6CC File Offset: 0x000BD8CC
		// (set) Token: 0x060031EF RID: 12783 RVA: 0x000BF6E9 File Offset: 0x000BD8E9
		[XmlAttribute("IdBenhnhan")]
		[Bindable(true)]
		public long IdBenhnhan
		{
			get
			{
				return base.GetColumnValue<long>(NoitruBienbanHoichan.Columns.IdBenhnhan);
			}
			set
			{
				base.SetColumnValue(NoitruBienbanHoichan.Columns.IdBenhnhan, value);
			}
		}

		// Token: 0x1700138B RID: 5003
		// (get) Token: 0x060031F0 RID: 12784 RVA: 0x000BF700 File Offset: 0x000BD900
		// (set) Token: 0x060031F1 RID: 12785 RVA: 0x000BF71D File Offset: 0x000BD91D
		[Bindable(true)]
		[XmlAttribute("MaLuotkham")]
		public string MaLuotkham
		{
			get
			{
				return base.GetColumnValue<string>(NoitruBienbanHoichan.Columns.MaLuotkham);
			}
			set
			{
				base.SetColumnValue(NoitruBienbanHoichan.Columns.MaLuotkham, value);
			}
		}

		// Token: 0x1700138C RID: 5004
		// (get) Token: 0x060031F2 RID: 12786 RVA: 0x000BF730 File Offset: 0x000BD930
		// (set) Token: 0x060031F3 RID: 12787 RVA: 0x000BF74D File Offset: 0x000BD94D
		[Bindable(true)]
		[XmlAttribute("IdBuong")]
		public int? IdBuong
		{
			get
			{
				return base.GetColumnValue<int?>(NoitruBienbanHoichan.Columns.IdBuong);
			}
			set
			{
				base.SetColumnValue(NoitruBienbanHoichan.Columns.IdBuong, value);
			}
		}

		// Token: 0x1700138D RID: 5005
		// (get) Token: 0x060031F4 RID: 12788 RVA: 0x000BF764 File Offset: 0x000BD964
		// (set) Token: 0x060031F5 RID: 12789 RVA: 0x000BF781 File Offset: 0x000BD981
		[XmlAttribute("IdGiuong")]
		[Bindable(true)]
		public int? IdGiuong
		{
			get
			{
				return base.GetColumnValue<int?>(NoitruBienbanHoichan.Columns.IdGiuong);
			}
			set
			{
				base.SetColumnValue(NoitruBienbanHoichan.Columns.IdGiuong, value);
			}
		}

		// Token: 0x1700138E RID: 5006
		// (get) Token: 0x060031F6 RID: 12790 RVA: 0x000BF798 File Offset: 0x000BD998
		// (set) Token: 0x060031F7 RID: 12791 RVA: 0x000BF7B5 File Offset: 0x000BD9B5
		[Bindable(true)]
		[XmlAttribute("ChanDoan")]
		public string ChanDoan
		{
			get
			{
				return base.GetColumnValue<string>(NoitruBienbanHoichan.Columns.ChanDoan);
			}
			set
			{
				base.SetColumnValue(NoitruBienbanHoichan.Columns.ChanDoan, value);
			}
		}

		// Token: 0x1700138F RID: 5007
		// (get) Token: 0x060031F8 RID: 12792 RVA: 0x000BF7C8 File Offset: 0x000BD9C8
		// (set) Token: 0x060031F9 RID: 12793 RVA: 0x000BF7E5 File Offset: 0x000BD9E5
		[Bindable(true)]
		[XmlAttribute("ChuToa")]
		public string ChuToa
		{
			get
			{
				return base.GetColumnValue<string>(NoitruBienbanHoichan.Columns.ChuToa);
			}
			set
			{
				base.SetColumnValue(NoitruBienbanHoichan.Columns.ChuToa, value);
			}
		}

		// Token: 0x17001390 RID: 5008
		// (get) Token: 0x060031FA RID: 12794 RVA: 0x000BF7F8 File Offset: 0x000BD9F8
		// (set) Token: 0x060031FB RID: 12795 RVA: 0x000BF815 File Offset: 0x000BDA15
		[Bindable(true)]
		[XmlAttribute("ThuKy")]
		public string ThuKy
		{
			get
			{
				return base.GetColumnValue<string>(NoitruBienbanHoichan.Columns.ThuKy);
			}
			set
			{
				base.SetColumnValue(NoitruBienbanHoichan.Columns.ThuKy, value);
			}
		}

		// Token: 0x17001391 RID: 5009
		// (get) Token: 0x060031FC RID: 12796 RVA: 0x000BF828 File Offset: 0x000BDA28
		// (set) Token: 0x060031FD RID: 12797 RVA: 0x000BF845 File Offset: 0x000BDA45
		[XmlAttribute("ThanhVien")]
		[Bindable(true)]
		public string ThanhVien
		{
			get
			{
				return base.GetColumnValue<string>(NoitruBienbanHoichan.Columns.ThanhVien);
			}
			set
			{
				base.SetColumnValue(NoitruBienbanHoichan.Columns.ThanhVien, value);
			}
		}

		// Token: 0x17001392 RID: 5010
		// (get) Token: 0x060031FE RID: 12798 RVA: 0x000BF858 File Offset: 0x000BDA58
		// (set) Token: 0x060031FF RID: 12799 RVA: 0x000BF875 File Offset: 0x000BDA75
		[XmlAttribute("NgayLap")]
		[Bindable(true)]
		public DateTime? NgayLap
		{
			get
			{
				return base.GetColumnValue<DateTime?>(NoitruBienbanHoichan.Columns.NgayLap);
			}
			set
			{
				base.SetColumnValue(NoitruBienbanHoichan.Columns.NgayLap, value);
			}
		}

		// Token: 0x17001393 RID: 5011
		// (get) Token: 0x06003200 RID: 12800 RVA: 0x000BF88C File Offset: 0x000BDA8C
		// (set) Token: 0x06003201 RID: 12801 RVA: 0x000BF8A9 File Offset: 0x000BDAA9
		[XmlAttribute("TomtatQtrinh")]
		[Bindable(true)]
		public string TomtatQtrinh
		{
			get
			{
				return base.GetColumnValue<string>(NoitruBienbanHoichan.Columns.TomtatQtrinh);
			}
			set
			{
				base.SetColumnValue(NoitruBienbanHoichan.Columns.TomtatQtrinh, value);
			}
		}

		// Token: 0x17001394 RID: 5012
		// (get) Token: 0x06003202 RID: 12802 RVA: 0x000BF8BC File Offset: 0x000BDABC
		// (set) Token: 0x06003203 RID: 12803 RVA: 0x000BF8D9 File Offset: 0x000BDAD9
		[Bindable(true)]
		[XmlAttribute("Ketluan")]
		public string Ketluan
		{
			get
			{
				return base.GetColumnValue<string>(NoitruBienbanHoichan.Columns.Ketluan);
			}
			set
			{
				base.SetColumnValue(NoitruBienbanHoichan.Columns.Ketluan, value);
			}
		}

		// Token: 0x17001395 RID: 5013
		// (get) Token: 0x06003204 RID: 12804 RVA: 0x000BF8EC File Offset: 0x000BDAEC
		// (set) Token: 0x06003205 RID: 12805 RVA: 0x000BF909 File Offset: 0x000BDB09
		[XmlAttribute("HuongDtri")]
		[Bindable(true)]
		public string HuongDtri
		{
			get
			{
				return base.GetColumnValue<string>(NoitruBienbanHoichan.Columns.HuongDtri);
			}
			set
			{
				base.SetColumnValue(NoitruBienbanHoichan.Columns.HuongDtri, value);
			}
		}

		// Token: 0x17001396 RID: 5014
		// (get) Token: 0x06003206 RID: 12806 RVA: 0x000BF91C File Offset: 0x000BDB1C
		// (set) Token: 0x06003207 RID: 12807 RVA: 0x000BF939 File Offset: 0x000BDB39
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
		public DateTime? NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(NoitruBienbanHoichan.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(NoitruBienbanHoichan.Columns.NgayTao, value);
			}
		}

		// Token: 0x17001397 RID: 5015
		// (get) Token: 0x06003208 RID: 12808 RVA: 0x000BF950 File Offset: 0x000BDB50
		// (set) Token: 0x06003209 RID: 12809 RVA: 0x000BF96D File Offset: 0x000BDB6D
		[Bindable(true)]
		[XmlAttribute("NguoiTao")]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(NoitruBienbanHoichan.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(NoitruBienbanHoichan.Columns.NguoiTao, value);
			}
		}

		// Token: 0x17001398 RID: 5016
		// (get) Token: 0x0600320A RID: 12810 RVA: 0x000BF980 File Offset: 0x000BDB80
		// (set) Token: 0x0600320B RID: 12811 RVA: 0x000BF99D File Offset: 0x000BDB9D
		[XmlAttribute("NgaySua")]
		[Bindable(true)]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(NoitruBienbanHoichan.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(NoitruBienbanHoichan.Columns.NgaySua, value);
			}
		}

		// Token: 0x17001399 RID: 5017
		// (get) Token: 0x0600320C RID: 12812 RVA: 0x000BF9B4 File Offset: 0x000BDBB4
		// (set) Token: 0x0600320D RID: 12813 RVA: 0x000BF9D1 File Offset: 0x000BDBD1
		[XmlAttribute("NguoiSua")]
		[Bindable(true)]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(NoitruBienbanHoichan.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(NoitruBienbanHoichan.Columns.NguoiSua, value);
			}
		}

		// Token: 0x1700139A RID: 5018
		// (get) Token: 0x0600320E RID: 12814 RVA: 0x000BF9E4 File Offset: 0x000BDBE4
		// (set) Token: 0x0600320F RID: 12815 RVA: 0x000BFA01 File Offset: 0x000BDC01
		[XmlAttribute("IpMaytao")]
		[Bindable(true)]
		public string IpMaytao
		{
			get
			{
				return base.GetColumnValue<string>(NoitruBienbanHoichan.Columns.IpMaytao);
			}
			set
			{
				base.SetColumnValue(NoitruBienbanHoichan.Columns.IpMaytao, value);
			}
		}

		// Token: 0x1700139B RID: 5019
		// (get) Token: 0x06003210 RID: 12816 RVA: 0x000BFA14 File Offset: 0x000BDC14
		// (set) Token: 0x06003211 RID: 12817 RVA: 0x000BFA31 File Offset: 0x000BDC31
		[Bindable(true)]
		[XmlAttribute("IpMaysua")]
		public string IpMaysua
		{
			get
			{
				return base.GetColumnValue<string>(NoitruBienbanHoichan.Columns.IpMaysua);
			}
			set
			{
				base.SetColumnValue(NoitruBienbanHoichan.Columns.IpMaysua, value);
			}
		}

		// Token: 0x06003212 RID: 12818 RVA: 0x000BFA44 File Offset: 0x000BDC44
		public static void Insert(long varIdBenhnhan, string varMaLuotkham, int? varIdBuong, int? varIdGiuong, string varChanDoan, string varChuToa, string varThuKy, string varThanhVien, DateTime? varNgayLap, string varTomtatQtrinh, string varKetluan, string varHuongDtri, DateTime? varNgayTao, string varNguoiTao, DateTime? varNgaySua, string varNguoiSua, string varIpMaytao, string varIpMaysua)
		{
			NoitruBienbanHoichan noitruBienbanHoichan = new NoitruBienbanHoichan();
			noitruBienbanHoichan.IdBenhnhan = varIdBenhnhan;
			noitruBienbanHoichan.MaLuotkham = varMaLuotkham;
			noitruBienbanHoichan.IdBuong = varIdBuong;
			noitruBienbanHoichan.IdGiuong = varIdGiuong;
			noitruBienbanHoichan.ChanDoan = varChanDoan;
			noitruBienbanHoichan.ChuToa = varChuToa;
			noitruBienbanHoichan.ThuKy = varThuKy;
			noitruBienbanHoichan.ThanhVien = varThanhVien;
			noitruBienbanHoichan.NgayLap = varNgayLap;
			noitruBienbanHoichan.TomtatQtrinh = varTomtatQtrinh;
			noitruBienbanHoichan.Ketluan = varKetluan;
			noitruBienbanHoichan.HuongDtri = varHuongDtri;
			noitruBienbanHoichan.NgayTao = varNgayTao;
			noitruBienbanHoichan.NguoiTao = varNguoiTao;
			noitruBienbanHoichan.NgaySua = varNgaySua;
			noitruBienbanHoichan.NguoiSua = varNguoiSua;
			noitruBienbanHoichan.IpMaytao = varIpMaytao;
			noitruBienbanHoichan.IpMaysua = varIpMaysua;
			if (HttpContext.Current != null)
			{
				noitruBienbanHoichan.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				noitruBienbanHoichan.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06003213 RID: 12819 RVA: 0x000BFB38 File Offset: 0x000BDD38
		public static void Update(long varId, long varIdBenhnhan, string varMaLuotkham, int? varIdBuong, int? varIdGiuong, string varChanDoan, string varChuToa, string varThuKy, string varThanhVien, DateTime? varNgayLap, string varTomtatQtrinh, string varKetluan, string varHuongDtri, DateTime? varNgayTao, string varNguoiTao, DateTime? varNgaySua, string varNguoiSua, string varIpMaytao, string varIpMaysua)
		{
			NoitruBienbanHoichan noitruBienbanHoichan = new NoitruBienbanHoichan();
			noitruBienbanHoichan.Id = varId;
			noitruBienbanHoichan.IdBenhnhan = varIdBenhnhan;
			noitruBienbanHoichan.MaLuotkham = varMaLuotkham;
			noitruBienbanHoichan.IdBuong = varIdBuong;
			noitruBienbanHoichan.IdGiuong = varIdGiuong;
			noitruBienbanHoichan.ChanDoan = varChanDoan;
			noitruBienbanHoichan.ChuToa = varChuToa;
			noitruBienbanHoichan.ThuKy = varThuKy;
			noitruBienbanHoichan.ThanhVien = varThanhVien;
			noitruBienbanHoichan.NgayLap = varNgayLap;
			noitruBienbanHoichan.TomtatQtrinh = varTomtatQtrinh;
			noitruBienbanHoichan.Ketluan = varKetluan;
			noitruBienbanHoichan.HuongDtri = varHuongDtri;
			noitruBienbanHoichan.NgayTao = varNgayTao;
			noitruBienbanHoichan.NguoiTao = varNguoiTao;
			noitruBienbanHoichan.NgaySua = varNgaySua;
			noitruBienbanHoichan.NguoiSua = varNguoiSua;
			noitruBienbanHoichan.IpMaytao = varIpMaytao;
			noitruBienbanHoichan.IpMaysua = varIpMaysua;
			noitruBienbanHoichan.IsNew = false;
			if (HttpContext.Current != null)
			{
				noitruBienbanHoichan.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				noitruBienbanHoichan.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x1700139C RID: 5020
		// (get) Token: 0x06003214 RID: 12820 RVA: 0x000BFC3C File Offset: 0x000BDE3C
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return NoitruBienbanHoichan.Schema.Columns[0];
			}
		}

		// Token: 0x1700139D RID: 5021
		// (get) Token: 0x06003215 RID: 12821 RVA: 0x000BFC60 File Offset: 0x000BDE60
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return NoitruBienbanHoichan.Schema.Columns[1];
			}
		}

		// Token: 0x1700139E RID: 5022
		// (get) Token: 0x06003216 RID: 12822 RVA: 0x000BFC84 File Offset: 0x000BDE84
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return NoitruBienbanHoichan.Schema.Columns[2];
			}
		}

		// Token: 0x1700139F RID: 5023
		// (get) Token: 0x06003217 RID: 12823 RVA: 0x000BFCA8 File Offset: 0x000BDEA8
		public static TableSchema.TableColumn IdBuongColumn
		{
			get
			{
				return NoitruBienbanHoichan.Schema.Columns[3];
			}
		}

		// Token: 0x170013A0 RID: 5024
		// (get) Token: 0x06003218 RID: 12824 RVA: 0x000BFCCC File Offset: 0x000BDECC
		public static TableSchema.TableColumn IdGiuongColumn
		{
			get
			{
				return NoitruBienbanHoichan.Schema.Columns[4];
			}
		}

		// Token: 0x170013A1 RID: 5025
		// (get) Token: 0x06003219 RID: 12825 RVA: 0x000BFCF0 File Offset: 0x000BDEF0
		public static TableSchema.TableColumn ChanDoanColumn
		{
			get
			{
				return NoitruBienbanHoichan.Schema.Columns[5];
			}
		}

		// Token: 0x170013A2 RID: 5026
		// (get) Token: 0x0600321A RID: 12826 RVA: 0x000BFD14 File Offset: 0x000BDF14
		public static TableSchema.TableColumn ChuToaColumn
		{
			get
			{
				return NoitruBienbanHoichan.Schema.Columns[6];
			}
		}

		// Token: 0x170013A3 RID: 5027
		// (get) Token: 0x0600321B RID: 12827 RVA: 0x000BFD38 File Offset: 0x000BDF38
		public static TableSchema.TableColumn ThuKyColumn
		{
			get
			{
				return NoitruBienbanHoichan.Schema.Columns[7];
			}
		}

		// Token: 0x170013A4 RID: 5028
		// (get) Token: 0x0600321C RID: 12828 RVA: 0x000BFD5C File Offset: 0x000BDF5C
		public static TableSchema.TableColumn ThanhVienColumn
		{
			get
			{
				return NoitruBienbanHoichan.Schema.Columns[8];
			}
		}

		// Token: 0x170013A5 RID: 5029
		// (get) Token: 0x0600321D RID: 12829 RVA: 0x000BFD80 File Offset: 0x000BDF80
		public static TableSchema.TableColumn NgayLapColumn
		{
			get
			{
				return NoitruBienbanHoichan.Schema.Columns[9];
			}
		}

		// Token: 0x170013A6 RID: 5030
		// (get) Token: 0x0600321E RID: 12830 RVA: 0x000BFDA4 File Offset: 0x000BDFA4
		public static TableSchema.TableColumn TomtatQtrinhColumn
		{
			get
			{
				return NoitruBienbanHoichan.Schema.Columns[10];
			}
		}

		// Token: 0x170013A7 RID: 5031
		// (get) Token: 0x0600321F RID: 12831 RVA: 0x000BFDC8 File Offset: 0x000BDFC8
		public static TableSchema.TableColumn KetluanColumn
		{
			get
			{
				return NoitruBienbanHoichan.Schema.Columns[11];
			}
		}

		// Token: 0x170013A8 RID: 5032
		// (get) Token: 0x06003220 RID: 12832 RVA: 0x000BFDEC File Offset: 0x000BDFEC
		public static TableSchema.TableColumn HuongDtriColumn
		{
			get
			{
				return NoitruBienbanHoichan.Schema.Columns[12];
			}
		}

		// Token: 0x170013A9 RID: 5033
		// (get) Token: 0x06003221 RID: 12833 RVA: 0x000BFE10 File Offset: 0x000BE010
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return NoitruBienbanHoichan.Schema.Columns[13];
			}
		}

		// Token: 0x170013AA RID: 5034
		// (get) Token: 0x06003222 RID: 12834 RVA: 0x000BFE34 File Offset: 0x000BE034
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return NoitruBienbanHoichan.Schema.Columns[14];
			}
		}

		// Token: 0x170013AB RID: 5035
		// (get) Token: 0x06003223 RID: 12835 RVA: 0x000BFE58 File Offset: 0x000BE058
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return NoitruBienbanHoichan.Schema.Columns[15];
			}
		}

		// Token: 0x170013AC RID: 5036
		// (get) Token: 0x06003224 RID: 12836 RVA: 0x000BFE7C File Offset: 0x000BE07C
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return NoitruBienbanHoichan.Schema.Columns[16];
			}
		}

		// Token: 0x170013AD RID: 5037
		// (get) Token: 0x06003225 RID: 12837 RVA: 0x000BFEA0 File Offset: 0x000BE0A0
		public static TableSchema.TableColumn IpMaytaoColumn
		{
			get
			{
				return NoitruBienbanHoichan.Schema.Columns[17];
			}
		}

		// Token: 0x170013AE RID: 5038
		// (get) Token: 0x06003226 RID: 12838 RVA: 0x000BFEC4 File Offset: 0x000BE0C4
		public static TableSchema.TableColumn IpMaysuaColumn
		{
			get
			{
				return NoitruBienbanHoichan.Schema.Columns[18];
			}
		}

		// Token: 0x06003227 RID: 12839 RVA: 0x000BFEE8 File Offset: 0x000BE0E8
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06003228 RID: 12840 RVA: 0x000BFF00 File Offset: 0x000BE100
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06003229 RID: 12841 RVA: 0x000BFF18 File Offset: 0x000BE118
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x0600322A RID: 12842 RVA: 0x000BFF20 File Offset: 0x000BE120
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600322B RID: 12843 RVA: 0x000BFF29 File Offset: 0x000BE129
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600322C RID: 12844 RVA: 0x000BFF32 File Offset: 0x000BE132
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600322D RID: 12845 RVA: 0x000BFF3C File Offset: 0x000BE13C
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x0600322E RID: 12846 RVA: 0x000BFF54 File Offset: 0x000BE154
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x0600322F RID: 12847 RVA: 0x000BFF6C File Offset: 0x000BE16C
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06003230 RID: 12848 RVA: 0x000BFF84 File Offset: 0x000BE184
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06003231 RID: 12849 RVA: 0x000BFF9C File Offset: 0x000BE19C
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06003232 RID: 12850 RVA: 0x000BFFB4 File Offset: 0x000BE1B4
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06003233 RID: 12851 RVA: 0x000BFFCB File Offset: 0x000BE1CB
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06003234 RID: 12852 RVA: 0x000BFFD3 File Offset: 0x000BE1D3
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06003235 RID: 12853 RVA: 0x000BFFDB File Offset: 0x000BE1DB
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06003236 RID: 12854 RVA: 0x000BFFE4 File Offset: 0x000BE1E4
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06003237 RID: 12855 RVA: 0x000BFFFC File Offset: 0x000BE1FC
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06003238 RID: 12856 RVA: 0x000C0014 File Offset: 0x000BE214
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06003239 RID: 12857 RVA: 0x000C002C File Offset: 0x000BE22C
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x0600323A RID: 12858 RVA: 0x000C0043 File Offset: 0x000BE243
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x0600323B RID: 12859 RVA: 0x000C0050 File Offset: 0x000BE250
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x0600323C RID: 12860 RVA: 0x000C0068 File Offset: 0x000BE268
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x0600323D RID: 12861 RVA: 0x000C0080 File Offset: 0x000BE280
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x0600323E RID: 12862 RVA: 0x000C0098 File Offset: 0x000BE298
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x0600323F RID: 12863 RVA: 0x000C00B0 File Offset: 0x000BE2B0
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06003240 RID: 12864 RVA: 0x000C00C8 File Offset: 0x000BE2C8
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06003241 RID: 12865 RVA: 0x000C00D4 File Offset: 0x000BE2D4
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06003242 RID: 12866 RVA: 0x000C00EB File Offset: 0x000BE2EB
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06003243 RID: 12867 RVA: 0x000C00F4 File Offset: 0x000BE2F4
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06003244 RID: 12868 RVA: 0x000C0100 File Offset: 0x000BE300
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06003245 RID: 12869 RVA: 0x000C0117 File Offset: 0x000BE317
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06003246 RID: 12870 RVA: 0x000C011F File Offset: 0x000BE31F
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06003247 RID: 12871 RVA: 0x000C0127 File Offset: 0x000BE327
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06003248 RID: 12872 RVA: 0x000C0130 File Offset: 0x000BE330
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06003249 RID: 12873 RVA: 0x000C0147 File Offset: 0x000BE347
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x0600324A RID: 12874 RVA: 0x000C0150 File Offset: 0x000BE350
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x0600324B RID: 12875 RVA: 0x000C0167 File Offset: 0x000BE367
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x0600324C RID: 12876 RVA: 0x000C0170 File Offset: 0x000BE370
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x0600324D RID: 12877 RVA: 0x000C0188 File Offset: 0x000BE388
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x0600324E RID: 12878 RVA: 0x000C01A0 File Offset: 0x000BE3A0
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000170 RID: 368
		public struct Columns
		{
			// Token: 0x04000A9A RID: 2714
			public static string Id = "id";

			// Token: 0x04000A9B RID: 2715
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x04000A9C RID: 2716
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x04000A9D RID: 2717
			public static string IdBuong = "id_buong";

			// Token: 0x04000A9E RID: 2718
			public static string IdGiuong = "id_giuong";

			// Token: 0x04000A9F RID: 2719
			public static string ChanDoan = "chan_doan";

			// Token: 0x04000AA0 RID: 2720
			public static string ChuToa = "chu_toa";

			// Token: 0x04000AA1 RID: 2721
			public static string ThuKy = "thu_ky";

			// Token: 0x04000AA2 RID: 2722
			public static string ThanhVien = "thanh_vien";

			// Token: 0x04000AA3 RID: 2723
			public static string NgayLap = "ngay_lap";

			// Token: 0x04000AA4 RID: 2724
			public static string TomtatQtrinh = "tomtat_qtrinh";

			// Token: 0x04000AA5 RID: 2725
			public static string Ketluan = "ketluan";

			// Token: 0x04000AA6 RID: 2726
			public static string HuongDtri = "huong_dtri";

			// Token: 0x04000AA7 RID: 2727
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000AA8 RID: 2728
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000AA9 RID: 2729
			public static string NgaySua = "ngay_sua";

			// Token: 0x04000AAA RID: 2730
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000AAB RID: 2731
			public static string IpMaytao = "ip_maytao";

			// Token: 0x04000AAC RID: 2732
			public static string IpMaysua = "ip_maysua";
		}
	}
}
