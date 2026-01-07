using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000290 RID: 656
	[Serializable]
	public class TThuockho : ActiveRecord<TThuockho>, IActiveRecord, IRecordBase
	{
		// Token: 0x060050E4 RID: 20708 RVA: 0x00141BD0 File Offset: 0x0013FDD0
		public TThuockho()
		{
			TThuockho.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060050E5 RID: 20709 RVA: 0x00141BEF File Offset: 0x0013FDEF
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060050E6 RID: 20710 RVA: 0x00141BFC File Offset: 0x0013FDFC
		public TThuockho(bool useDatabaseDefaults)
		{
			TThuockho.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060050E7 RID: 20711 RVA: 0x00141C2E File Offset: 0x0013FE2E
		public TThuockho(object keyID)
		{
			TThuockho.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060050E8 RID: 20712 RVA: 0x00141C4E File Offset: 0x0013FE4E
		public TThuockho(string columnName, object columnValue)
		{
			TThuockho.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060050E9 RID: 20713 RVA: 0x00141C6F File Offset: 0x0013FE6F
		protected static void SetSQLProps()
		{
			TThuockho.GetTableSchema();
		}

		// Token: 0x060050EA RID: 20714 RVA: 0x00141C78 File Offset: 0x0013FE78
		public static Query CreateQuery()
		{
			return new Query(TThuockho.Schema);
		}

		// Token: 0x17001B6A RID: 7018
		// (get) Token: 0x060050EB RID: 20715 RVA: 0x00141C94 File Offset: 0x0013FE94
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<TThuockho>.BaseSchema == null)
				{
					TThuockho.SetSQLProps();
				}
				return RecordBase<TThuockho>.BaseSchema;
			}
		}

		// Token: 0x060050EC RID: 20716 RVA: 0x00141CC0 File Offset: 0x0013FEC0
		private static void GetTableSchema()
		{
			if (!RecordBase<TThuockho>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("t_thuockho", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_thuockho";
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
				tableColumn2.ColumnName = "id_kho";
				tableColumn2.DataType = DbType.Int32;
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
				tableColumn3.ColumnName = "id_thuoc";
				tableColumn3.DataType = DbType.Int32;
				tableColumn3.MaxLength = 0;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "ngay_hethan";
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
				tableColumn5.ColumnName = "gia_nhap";
				tableColumn5.DataType = DbType.Decimal;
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
				tableColumn6.ColumnName = "gia_ban";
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
				tableColumn7.ColumnName = "so_luong";
				tableColumn7.DataType = DbType.Decimal;
				tableColumn7.MaxLength = 0;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = false;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "((0))";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "vat";
				tableColumn8.DataType = DbType.Decimal;
				tableColumn8.MaxLength = 0;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = false;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "so_lo";
				tableColumn9.DataType = DbType.String;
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
				tableColumn10.ColumnName = "ma_nhacungcap";
				tableColumn10.DataType = DbType.String;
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
				tableColumn11.ColumnName = "stt_ban";
				tableColumn11.DataType = DbType.Int32;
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
				tableColumn12.ColumnName = "id_chuyen";
				tableColumn12.DataType = DbType.Int64;
				tableColumn12.MaxLength = 0;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = true;
				tableColumn12.IsPrimaryKey = false;
				tableColumn12.IsForeignKey = false;
				tableColumn12.IsReadOnly = false;
				tableColumn12.DefaultSetting = "";
				tableColumn12.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn12);
				TableSchema.TableColumn tableColumn13 = new TableSchema.TableColumn(table);
				tableColumn13.ColumnName = "ngay_nhap";
				tableColumn13.DataType = DbType.DateTime;
				tableColumn13.MaxLength = 0;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = true;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				tableColumn13.DefaultSetting = "";
				tableColumn13.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "gia_bhyt";
				tableColumn14.DataType = DbType.Decimal;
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
				tableColumn15.ColumnName = "phuthu_dungtuyen";
				tableColumn15.DataType = DbType.Decimal;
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
				tableColumn16.ColumnName = "phuthu_traituyen";
				tableColumn16.DataType = DbType.Decimal;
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
				tableColumn17.ColumnName = "chophep_ketutruc";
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
				tableColumn18.ColumnName = "chophep_kedon";
				tableColumn18.DataType = DbType.Byte;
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
				tableColumn19.ColumnName = "kieu_thuocvattu";
				tableColumn19.DataType = DbType.String;
				tableColumn19.MaxLength = 10;
				tableColumn19.AutoIncrement = false;
				tableColumn19.IsNullable = true;
				tableColumn19.IsPrimaryKey = false;
				tableColumn19.IsForeignKey = false;
				tableColumn19.IsReadOnly = false;
				tableColumn19.DefaultSetting = "";
				tableColumn19.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn19);
				TableSchema.TableColumn tableColumn20 = new TableSchema.TableColumn(table);
				tableColumn20.ColumnName = "so_dky";
				tableColumn20.DataType = DbType.String;
				tableColumn20.MaxLength = 30;
				tableColumn20.AutoIncrement = false;
				tableColumn20.IsNullable = true;
				tableColumn20.IsPrimaryKey = false;
				tableColumn20.IsForeignKey = false;
				tableColumn20.IsReadOnly = false;
				tableColumn20.DefaultSetting = "";
				tableColumn20.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn20);
				TableSchema.TableColumn tableColumn21 = new TableSchema.TableColumn(table);
				tableColumn21.ColumnName = "so_qdinhthau";
				tableColumn21.DataType = DbType.String;
				tableColumn21.MaxLength = 30;
				tableColumn21.AutoIncrement = false;
				tableColumn21.IsNullable = true;
				tableColumn21.IsPrimaryKey = false;
				tableColumn21.IsForeignKey = false;
				tableColumn21.IsReadOnly = false;
				tableColumn21.DefaultSetting = "";
				tableColumn21.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn21);
				RecordBase<TThuockho>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("t_thuockho", table);
			}
		}

		// Token: 0x17001B6B RID: 7019
		// (get) Token: 0x060050ED RID: 20717 RVA: 0x00142748 File Offset: 0x00140948
		// (set) Token: 0x060050EE RID: 20718 RVA: 0x00142765 File Offset: 0x00140965
		[Bindable(true)]
		[XmlAttribute("IdThuockho")]
		public long IdThuockho
		{
			get
			{
				return base.GetColumnValue<long>(TThuockho.Columns.IdThuockho);
			}
			set
			{
				base.SetColumnValue(TThuockho.Columns.IdThuockho, value);
			}
		}

		// Token: 0x17001B6C RID: 7020
		// (get) Token: 0x060050EF RID: 20719 RVA: 0x0014277C File Offset: 0x0014097C
		// (set) Token: 0x060050F0 RID: 20720 RVA: 0x00142799 File Offset: 0x00140999
		[Bindable(true)]
		[XmlAttribute("IdKho")]
		public int IdKho
		{
			get
			{
				return base.GetColumnValue<int>(TThuockho.Columns.IdKho);
			}
			set
			{
				base.SetColumnValue(TThuockho.Columns.IdKho, value);
			}
		}

		// Token: 0x17001B6D RID: 7021
		// (get) Token: 0x060050F1 RID: 20721 RVA: 0x001427B0 File Offset: 0x001409B0
		// (set) Token: 0x060050F2 RID: 20722 RVA: 0x001427CD File Offset: 0x001409CD
		[XmlAttribute("IdThuoc")]
		[Bindable(true)]
		public int IdThuoc
		{
			get
			{
				return base.GetColumnValue<int>(TThuockho.Columns.IdThuoc);
			}
			set
			{
				base.SetColumnValue(TThuockho.Columns.IdThuoc, value);
			}
		}

		// Token: 0x17001B6E RID: 7022
		// (get) Token: 0x060050F3 RID: 20723 RVA: 0x001427E4 File Offset: 0x001409E4
		// (set) Token: 0x060050F4 RID: 20724 RVA: 0x00142801 File Offset: 0x00140A01
		[Bindable(true)]
		[XmlAttribute("NgayHethan")]
		public DateTime NgayHethan
		{
			get
			{
				return base.GetColumnValue<DateTime>(TThuockho.Columns.NgayHethan);
			}
			set
			{
				base.SetColumnValue(TThuockho.Columns.NgayHethan, value);
			}
		}

		// Token: 0x17001B6F RID: 7023
		// (get) Token: 0x060050F5 RID: 20725 RVA: 0x00142818 File Offset: 0x00140A18
		// (set) Token: 0x060050F6 RID: 20726 RVA: 0x00142835 File Offset: 0x00140A35
		[XmlAttribute("GiaNhap")]
		[Bindable(true)]
		public decimal GiaNhap
		{
			get
			{
				return base.GetColumnValue<decimal>(TThuockho.Columns.GiaNhap);
			}
			set
			{
				base.SetColumnValue(TThuockho.Columns.GiaNhap, value);
			}
		}

		// Token: 0x17001B70 RID: 7024
		// (get) Token: 0x060050F7 RID: 20727 RVA: 0x0014284C File Offset: 0x00140A4C
		// (set) Token: 0x060050F8 RID: 20728 RVA: 0x00142869 File Offset: 0x00140A69
		[Bindable(true)]
		[XmlAttribute("GiaBan")]
		public decimal GiaBan
		{
			get
			{
				return base.GetColumnValue<decimal>(TThuockho.Columns.GiaBan);
			}
			set
			{
				base.SetColumnValue(TThuockho.Columns.GiaBan, value);
			}
		}

		// Token: 0x17001B71 RID: 7025
		// (get) Token: 0x060050F9 RID: 20729 RVA: 0x00142880 File Offset: 0x00140A80
		// (set) Token: 0x060050FA RID: 20730 RVA: 0x0014289D File Offset: 0x00140A9D
		[Bindable(true)]
		[XmlAttribute("SoLuong")]
		public decimal SoLuong
		{
			get
			{
				return base.GetColumnValue<decimal>(TThuockho.Columns.SoLuong);
			}
			set
			{
				base.SetColumnValue(TThuockho.Columns.SoLuong, value);
			}
		}

		// Token: 0x17001B72 RID: 7026
		// (get) Token: 0x060050FB RID: 20731 RVA: 0x001428B4 File Offset: 0x00140AB4
		// (set) Token: 0x060050FC RID: 20732 RVA: 0x001428D1 File Offset: 0x00140AD1
		[XmlAttribute("Vat")]
		[Bindable(true)]
		public decimal Vat
		{
			get
			{
				return base.GetColumnValue<decimal>(TThuockho.Columns.Vat);
			}
			set
			{
				base.SetColumnValue(TThuockho.Columns.Vat, value);
			}
		}

		// Token: 0x17001B73 RID: 7027
		// (get) Token: 0x060050FD RID: 20733 RVA: 0x001428E8 File Offset: 0x00140AE8
		// (set) Token: 0x060050FE RID: 20734 RVA: 0x00142905 File Offset: 0x00140B05
		[XmlAttribute("SoLo")]
		[Bindable(true)]
		public string SoLo
		{
			get
			{
				return base.GetColumnValue<string>(TThuockho.Columns.SoLo);
			}
			set
			{
				base.SetColumnValue(TThuockho.Columns.SoLo, value);
			}
		}

		// Token: 0x17001B74 RID: 7028
		// (get) Token: 0x060050FF RID: 20735 RVA: 0x00142918 File Offset: 0x00140B18
		// (set) Token: 0x06005100 RID: 20736 RVA: 0x00142935 File Offset: 0x00140B35
		[XmlAttribute("MaNhacungcap")]
		[Bindable(true)]
		public string MaNhacungcap
		{
			get
			{
				return base.GetColumnValue<string>(TThuockho.Columns.MaNhacungcap);
			}
			set
			{
				base.SetColumnValue(TThuockho.Columns.MaNhacungcap, value);
			}
		}

		// Token: 0x17001B75 RID: 7029
		// (get) Token: 0x06005101 RID: 20737 RVA: 0x00142948 File Offset: 0x00140B48
		// (set) Token: 0x06005102 RID: 20738 RVA: 0x00142965 File Offset: 0x00140B65
		[Bindable(true)]
		[XmlAttribute("SttBan")]
		public int? SttBan
		{
			get
			{
				return base.GetColumnValue<int?>(TThuockho.Columns.SttBan);
			}
			set
			{
				base.SetColumnValue(TThuockho.Columns.SttBan, value);
			}
		}

		// Token: 0x17001B76 RID: 7030
		// (get) Token: 0x06005103 RID: 20739 RVA: 0x0014297C File Offset: 0x00140B7C
		// (set) Token: 0x06005104 RID: 20740 RVA: 0x00142999 File Offset: 0x00140B99
		[Bindable(true)]
		[XmlAttribute("IdChuyen")]
		public long? IdChuyen
		{
			get
			{
				return base.GetColumnValue<long?>(TThuockho.Columns.IdChuyen);
			}
			set
			{
				base.SetColumnValue(TThuockho.Columns.IdChuyen, value);
			}
		}

		// Token: 0x17001B77 RID: 7031
		// (get) Token: 0x06005105 RID: 20741 RVA: 0x001429B0 File Offset: 0x00140BB0
		// (set) Token: 0x06005106 RID: 20742 RVA: 0x001429CD File Offset: 0x00140BCD
		[XmlAttribute("NgayNhap")]
		[Bindable(true)]
		public DateTime? NgayNhap
		{
			get
			{
				return base.GetColumnValue<DateTime?>(TThuockho.Columns.NgayNhap);
			}
			set
			{
				base.SetColumnValue(TThuockho.Columns.NgayNhap, value);
			}
		}

		// Token: 0x17001B78 RID: 7032
		// (get) Token: 0x06005107 RID: 20743 RVA: 0x001429E4 File Offset: 0x00140BE4
		// (set) Token: 0x06005108 RID: 20744 RVA: 0x00142A01 File Offset: 0x00140C01
		[Bindable(true)]
		[XmlAttribute("GiaBhyt")]
		public decimal? GiaBhyt
		{
			get
			{
				return base.GetColumnValue<decimal?>(TThuockho.Columns.GiaBhyt);
			}
			set
			{
				base.SetColumnValue(TThuockho.Columns.GiaBhyt, value);
			}
		}

		// Token: 0x17001B79 RID: 7033
		// (get) Token: 0x06005109 RID: 20745 RVA: 0x00142A18 File Offset: 0x00140C18
		// (set) Token: 0x0600510A RID: 20746 RVA: 0x00142A35 File Offset: 0x00140C35
		[Bindable(true)]
		[XmlAttribute("PhuthuDungtuyen")]
		public decimal? PhuthuDungtuyen
		{
			get
			{
				return base.GetColumnValue<decimal?>(TThuockho.Columns.PhuthuDungtuyen);
			}
			set
			{
				base.SetColumnValue(TThuockho.Columns.PhuthuDungtuyen, value);
			}
		}

		// Token: 0x17001B7A RID: 7034
		// (get) Token: 0x0600510B RID: 20747 RVA: 0x00142A4C File Offset: 0x00140C4C
		// (set) Token: 0x0600510C RID: 20748 RVA: 0x00142A69 File Offset: 0x00140C69
		[XmlAttribute("PhuthuTraituyen")]
		[Bindable(true)]
		public decimal? PhuthuTraituyen
		{
			get
			{
				return base.GetColumnValue<decimal?>(TThuockho.Columns.PhuthuTraituyen);
			}
			set
			{
				base.SetColumnValue(TThuockho.Columns.PhuthuTraituyen, value);
			}
		}

		// Token: 0x17001B7B RID: 7035
		// (get) Token: 0x0600510D RID: 20749 RVA: 0x00142A80 File Offset: 0x00140C80
		// (set) Token: 0x0600510E RID: 20750 RVA: 0x00142A9D File Offset: 0x00140C9D
		[Bindable(true)]
		[XmlAttribute("ChophepKetutruc")]
		public byte? ChophepKetutruc
		{
			get
			{
				return base.GetColumnValue<byte?>(TThuockho.Columns.ChophepKetutruc);
			}
			set
			{
				base.SetColumnValue(TThuockho.Columns.ChophepKetutruc, value);
			}
		}

		// Token: 0x17001B7C RID: 7036
		// (get) Token: 0x0600510F RID: 20751 RVA: 0x00142AB4 File Offset: 0x00140CB4
		// (set) Token: 0x06005110 RID: 20752 RVA: 0x00142AD1 File Offset: 0x00140CD1
		[XmlAttribute("ChophepKedon")]
		[Bindable(true)]
		public byte? ChophepKedon
		{
			get
			{
				return base.GetColumnValue<byte?>(TThuockho.Columns.ChophepKedon);
			}
			set
			{
				base.SetColumnValue(TThuockho.Columns.ChophepKedon, value);
			}
		}

		// Token: 0x17001B7D RID: 7037
		// (get) Token: 0x06005111 RID: 20753 RVA: 0x00142AE8 File Offset: 0x00140CE8
		// (set) Token: 0x06005112 RID: 20754 RVA: 0x00142B05 File Offset: 0x00140D05
		[XmlAttribute("KieuThuocvattu")]
		[Bindable(true)]
		public string KieuThuocvattu
		{
			get
			{
				return base.GetColumnValue<string>(TThuockho.Columns.KieuThuocvattu);
			}
			set
			{
				base.SetColumnValue(TThuockho.Columns.KieuThuocvattu, value);
			}
		}

		// Token: 0x17001B7E RID: 7038
		// (get) Token: 0x06005113 RID: 20755 RVA: 0x00142B18 File Offset: 0x00140D18
		// (set) Token: 0x06005114 RID: 20756 RVA: 0x00142B35 File Offset: 0x00140D35
		[XmlAttribute("SoDky")]
		[Bindable(true)]
		public string SoDky
		{
			get
			{
				return base.GetColumnValue<string>(TThuockho.Columns.SoDky);
			}
			set
			{
				base.SetColumnValue(TThuockho.Columns.SoDky, value);
			}
		}

		// Token: 0x17001B7F RID: 7039
		// (get) Token: 0x06005115 RID: 20757 RVA: 0x00142B48 File Offset: 0x00140D48
		// (set) Token: 0x06005116 RID: 20758 RVA: 0x00142B65 File Offset: 0x00140D65
		[Bindable(true)]
		[XmlAttribute("SoQdinhthau")]
		public string SoQdinhthau
		{
			get
			{
				return base.GetColumnValue<string>(TThuockho.Columns.SoQdinhthau);
			}
			set
			{
				base.SetColumnValue(TThuockho.Columns.SoQdinhthau, value);
			}
		}

		// Token: 0x06005117 RID: 20759 RVA: 0x00142B78 File Offset: 0x00140D78
		public static void Insert(int varIdKho, int varIdThuoc, DateTime varNgayHethan, decimal varGiaNhap, decimal varGiaBan, decimal varSoLuong, decimal varVat, string varSoLo, string varMaNhacungcap, int? varSttBan, long? varIdChuyen, DateTime? varNgayNhap, decimal? varGiaBhyt, decimal? varPhuthuDungtuyen, decimal? varPhuthuTraituyen, byte? varChophepKetutruc, byte? varChophepKedon, string varKieuThuocvattu, string varSoDky, string varSoQdinhthau)
		{
			TThuockho tthuockho = new TThuockho();
			tthuockho.IdKho = varIdKho;
			tthuockho.IdThuoc = varIdThuoc;
			tthuockho.NgayHethan = varNgayHethan;
			tthuockho.GiaNhap = varGiaNhap;
			tthuockho.GiaBan = varGiaBan;
			tthuockho.SoLuong = varSoLuong;
			tthuockho.Vat = varVat;
			tthuockho.SoLo = varSoLo;
			tthuockho.MaNhacungcap = varMaNhacungcap;
			tthuockho.SttBan = varSttBan;
			tthuockho.IdChuyen = varIdChuyen;
			tthuockho.NgayNhap = varNgayNhap;
			tthuockho.GiaBhyt = varGiaBhyt;
			tthuockho.PhuthuDungtuyen = varPhuthuDungtuyen;
			tthuockho.PhuthuTraituyen = varPhuthuTraituyen;
			tthuockho.ChophepKetutruc = varChophepKetutruc;
			tthuockho.ChophepKedon = varChophepKedon;
			tthuockho.KieuThuocvattu = varKieuThuocvattu;
			tthuockho.SoDky = varSoDky;
			tthuockho.SoQdinhthau = varSoQdinhthau;
			if (HttpContext.Current != null)
			{
				tthuockho.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tthuockho.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06005118 RID: 20760 RVA: 0x00142C7C File Offset: 0x00140E7C
		public static void Update(long varIdThuockho, int varIdKho, int varIdThuoc, DateTime varNgayHethan, decimal varGiaNhap, decimal varGiaBan, decimal varSoLuong, decimal varVat, string varSoLo, string varMaNhacungcap, int? varSttBan, long? varIdChuyen, DateTime? varNgayNhap, decimal? varGiaBhyt, decimal? varPhuthuDungtuyen, decimal? varPhuthuTraituyen, byte? varChophepKetutruc, byte? varChophepKedon, string varKieuThuocvattu, string varSoDky, string varSoQdinhthau)
		{
			TThuockho tthuockho = new TThuockho();
			tthuockho.IdThuockho = varIdThuockho;
			tthuockho.IdKho = varIdKho;
			tthuockho.IdThuoc = varIdThuoc;
			tthuockho.NgayHethan = varNgayHethan;
			tthuockho.GiaNhap = varGiaNhap;
			tthuockho.GiaBan = varGiaBan;
			tthuockho.SoLuong = varSoLuong;
			tthuockho.Vat = varVat;
			tthuockho.SoLo = varSoLo;
			tthuockho.MaNhacungcap = varMaNhacungcap;
			tthuockho.SttBan = varSttBan;
			tthuockho.IdChuyen = varIdChuyen;
			tthuockho.NgayNhap = varNgayNhap;
			tthuockho.GiaBhyt = varGiaBhyt;
			tthuockho.PhuthuDungtuyen = varPhuthuDungtuyen;
			tthuockho.PhuthuTraituyen = varPhuthuTraituyen;
			tthuockho.ChophepKetutruc = varChophepKetutruc;
			tthuockho.ChophepKedon = varChophepKedon;
			tthuockho.KieuThuocvattu = varKieuThuocvattu;
			tthuockho.SoDky = varSoDky;
			tthuockho.SoQdinhthau = varSoQdinhthau;
			tthuockho.IsNew = false;
			if (HttpContext.Current != null)
			{
				tthuockho.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tthuockho.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17001B80 RID: 7040
		// (get) Token: 0x06005119 RID: 20761 RVA: 0x00142D90 File Offset: 0x00140F90
		public static TableSchema.TableColumn IdThuockhoColumn
		{
			get
			{
				return TThuockho.Schema.Columns[0];
			}
		}

		// Token: 0x17001B81 RID: 7041
		// (get) Token: 0x0600511A RID: 20762 RVA: 0x00142DB4 File Offset: 0x00140FB4
		public static TableSchema.TableColumn IdKhoColumn
		{
			get
			{
				return TThuockho.Schema.Columns[1];
			}
		}

		// Token: 0x17001B82 RID: 7042
		// (get) Token: 0x0600511B RID: 20763 RVA: 0x00142DD8 File Offset: 0x00140FD8
		public static TableSchema.TableColumn IdThuocColumn
		{
			get
			{
				return TThuockho.Schema.Columns[2];
			}
		}

		// Token: 0x17001B83 RID: 7043
		// (get) Token: 0x0600511C RID: 20764 RVA: 0x00142DFC File Offset: 0x00140FFC
		public static TableSchema.TableColumn NgayHethanColumn
		{
			get
			{
				return TThuockho.Schema.Columns[3];
			}
		}

		// Token: 0x17001B84 RID: 7044
		// (get) Token: 0x0600511D RID: 20765 RVA: 0x00142E20 File Offset: 0x00141020
		public static TableSchema.TableColumn GiaNhapColumn
		{
			get
			{
				return TThuockho.Schema.Columns[4];
			}
		}

		// Token: 0x17001B85 RID: 7045
		// (get) Token: 0x0600511E RID: 20766 RVA: 0x00142E44 File Offset: 0x00141044
		public static TableSchema.TableColumn GiaBanColumn
		{
			get
			{
				return TThuockho.Schema.Columns[5];
			}
		}

		// Token: 0x17001B86 RID: 7046
		// (get) Token: 0x0600511F RID: 20767 RVA: 0x00142E68 File Offset: 0x00141068
		public static TableSchema.TableColumn SoLuongColumn
		{
			get
			{
				return TThuockho.Schema.Columns[6];
			}
		}

		// Token: 0x17001B87 RID: 7047
		// (get) Token: 0x06005120 RID: 20768 RVA: 0x00142E8C File Offset: 0x0014108C
		public static TableSchema.TableColumn VatColumn
		{
			get
			{
				return TThuockho.Schema.Columns[7];
			}
		}

		// Token: 0x17001B88 RID: 7048
		// (get) Token: 0x06005121 RID: 20769 RVA: 0x00142EB0 File Offset: 0x001410B0
		public static TableSchema.TableColumn SoLoColumn
		{
			get
			{
				return TThuockho.Schema.Columns[8];
			}
		}

		// Token: 0x17001B89 RID: 7049
		// (get) Token: 0x06005122 RID: 20770 RVA: 0x00142ED4 File Offset: 0x001410D4
		public static TableSchema.TableColumn MaNhacungcapColumn
		{
			get
			{
				return TThuockho.Schema.Columns[9];
			}
		}

		// Token: 0x17001B8A RID: 7050
		// (get) Token: 0x06005123 RID: 20771 RVA: 0x00142EF8 File Offset: 0x001410F8
		public static TableSchema.TableColumn SttBanColumn
		{
			get
			{
				return TThuockho.Schema.Columns[10];
			}
		}

		// Token: 0x17001B8B RID: 7051
		// (get) Token: 0x06005124 RID: 20772 RVA: 0x00142F1C File Offset: 0x0014111C
		public static TableSchema.TableColumn IdChuyenColumn
		{
			get
			{
				return TThuockho.Schema.Columns[11];
			}
		}

		// Token: 0x17001B8C RID: 7052
		// (get) Token: 0x06005125 RID: 20773 RVA: 0x00142F40 File Offset: 0x00141140
		public static TableSchema.TableColumn NgayNhapColumn
		{
			get
			{
				return TThuockho.Schema.Columns[12];
			}
		}

		// Token: 0x17001B8D RID: 7053
		// (get) Token: 0x06005126 RID: 20774 RVA: 0x00142F64 File Offset: 0x00141164
		public static TableSchema.TableColumn GiaBhytColumn
		{
			get
			{
				return TThuockho.Schema.Columns[13];
			}
		}

		// Token: 0x17001B8E RID: 7054
		// (get) Token: 0x06005127 RID: 20775 RVA: 0x00142F88 File Offset: 0x00141188
		public static TableSchema.TableColumn PhuthuDungtuyenColumn
		{
			get
			{
				return TThuockho.Schema.Columns[14];
			}
		}

		// Token: 0x17001B8F RID: 7055
		// (get) Token: 0x06005128 RID: 20776 RVA: 0x00142FAC File Offset: 0x001411AC
		public static TableSchema.TableColumn PhuthuTraituyenColumn
		{
			get
			{
				return TThuockho.Schema.Columns[15];
			}
		}

		// Token: 0x17001B90 RID: 7056
		// (get) Token: 0x06005129 RID: 20777 RVA: 0x00142FD0 File Offset: 0x001411D0
		public static TableSchema.TableColumn ChophepKetutrucColumn
		{
			get
			{
				return TThuockho.Schema.Columns[16];
			}
		}

		// Token: 0x17001B91 RID: 7057
		// (get) Token: 0x0600512A RID: 20778 RVA: 0x00142FF4 File Offset: 0x001411F4
		public static TableSchema.TableColumn ChophepKedonColumn
		{
			get
			{
				return TThuockho.Schema.Columns[17];
			}
		}

		// Token: 0x17001B92 RID: 7058
		// (get) Token: 0x0600512B RID: 20779 RVA: 0x00143018 File Offset: 0x00141218
		public static TableSchema.TableColumn KieuThuocvattuColumn
		{
			get
			{
				return TThuockho.Schema.Columns[18];
			}
		}

		// Token: 0x17001B93 RID: 7059
		// (get) Token: 0x0600512C RID: 20780 RVA: 0x0014303C File Offset: 0x0014123C
		public static TableSchema.TableColumn SoDkyColumn
		{
			get
			{
				return TThuockho.Schema.Columns[19];
			}
		}

		// Token: 0x17001B94 RID: 7060
		// (get) Token: 0x0600512D RID: 20781 RVA: 0x00143060 File Offset: 0x00141260
		public static TableSchema.TableColumn SoQdinhthauColumn
		{
			get
			{
				return TThuockho.Schema.Columns[20];
			}
		}

		// Token: 0x0600512E RID: 20782 RVA: 0x00143084 File Offset: 0x00141284
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x0600512F RID: 20783 RVA: 0x0014309C File Offset: 0x0014129C
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06005130 RID: 20784 RVA: 0x001430B4 File Offset: 0x001412B4
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06005131 RID: 20785 RVA: 0x001430BC File Offset: 0x001412BC
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06005132 RID: 20786 RVA: 0x001430C5 File Offset: 0x001412C5
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06005133 RID: 20787 RVA: 0x001430CE File Offset: 0x001412CE
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06005134 RID: 20788 RVA: 0x001430D8 File Offset: 0x001412D8
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06005135 RID: 20789 RVA: 0x001430F0 File Offset: 0x001412F0
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06005136 RID: 20790 RVA: 0x00143108 File Offset: 0x00141308
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06005137 RID: 20791 RVA: 0x00143120 File Offset: 0x00141320
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06005138 RID: 20792 RVA: 0x00143138 File Offset: 0x00141338
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06005139 RID: 20793 RVA: 0x00143150 File Offset: 0x00141350
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x0600513A RID: 20794 RVA: 0x00143167 File Offset: 0x00141367
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x0600513B RID: 20795 RVA: 0x0014316F File Offset: 0x0014136F
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x0600513C RID: 20796 RVA: 0x00143177 File Offset: 0x00141377
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x0600513D RID: 20797 RVA: 0x00143180 File Offset: 0x00141380
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x0600513E RID: 20798 RVA: 0x00143198 File Offset: 0x00141398
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x0600513F RID: 20799 RVA: 0x001431B0 File Offset: 0x001413B0
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06005140 RID: 20800 RVA: 0x001431C8 File Offset: 0x001413C8
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06005141 RID: 20801 RVA: 0x001431DF File Offset: 0x001413DF
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06005142 RID: 20802 RVA: 0x001431EC File Offset: 0x001413EC
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06005143 RID: 20803 RVA: 0x00143204 File Offset: 0x00141404
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06005144 RID: 20804 RVA: 0x0014321C File Offset: 0x0014141C
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06005145 RID: 20805 RVA: 0x00143234 File Offset: 0x00141434
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06005146 RID: 20806 RVA: 0x0014324C File Offset: 0x0014144C
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06005147 RID: 20807 RVA: 0x00143264 File Offset: 0x00141464
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06005148 RID: 20808 RVA: 0x00143270 File Offset: 0x00141470
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06005149 RID: 20809 RVA: 0x00143287 File Offset: 0x00141487
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x0600514A RID: 20810 RVA: 0x00143290 File Offset: 0x00141490
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x0600514B RID: 20811 RVA: 0x0014329C File Offset: 0x0014149C
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x0600514C RID: 20812 RVA: 0x001432B3 File Offset: 0x001414B3
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x0600514D RID: 20813 RVA: 0x001432BB File Offset: 0x001414BB
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x0600514E RID: 20814 RVA: 0x001432C3 File Offset: 0x001414C3
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x0600514F RID: 20815 RVA: 0x001432CC File Offset: 0x001414CC
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06005150 RID: 20816 RVA: 0x001432E3 File Offset: 0x001414E3
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06005151 RID: 20817 RVA: 0x001432EC File Offset: 0x001414EC
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06005152 RID: 20818 RVA: 0x00143303 File Offset: 0x00141503
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06005153 RID: 20819 RVA: 0x0014330C File Offset: 0x0014150C
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06005154 RID: 20820 RVA: 0x00143324 File Offset: 0x00141524
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06005155 RID: 20821 RVA: 0x0014333C File Offset: 0x0014153C
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000291 RID: 657
		public struct Columns
		{
			// Token: 0x04000ED3 RID: 3795
			public static string IdThuockho = "id_thuockho";

			// Token: 0x04000ED4 RID: 3796
			public static string IdKho = "id_kho";

			// Token: 0x04000ED5 RID: 3797
			public static string IdThuoc = "id_thuoc";

			// Token: 0x04000ED6 RID: 3798
			public static string NgayHethan = "ngay_hethan";

			// Token: 0x04000ED7 RID: 3799
			public static string GiaNhap = "gia_nhap";

			// Token: 0x04000ED8 RID: 3800
			public static string GiaBan = "gia_ban";

			// Token: 0x04000ED9 RID: 3801
			public static string SoLuong = "so_luong";

			// Token: 0x04000EDA RID: 3802
			public static string Vat = "vat";

			// Token: 0x04000EDB RID: 3803
			public static string SoLo = "so_lo";

			// Token: 0x04000EDC RID: 3804
			public static string MaNhacungcap = "ma_nhacungcap";

			// Token: 0x04000EDD RID: 3805
			public static string SttBan = "stt_ban";

			// Token: 0x04000EDE RID: 3806
			public static string IdChuyen = "id_chuyen";

			// Token: 0x04000EDF RID: 3807
			public static string NgayNhap = "ngay_nhap";

			// Token: 0x04000EE0 RID: 3808
			public static string GiaBhyt = "gia_bhyt";

			// Token: 0x04000EE1 RID: 3809
			public static string PhuthuDungtuyen = "phuthu_dungtuyen";

			// Token: 0x04000EE2 RID: 3810
			public static string PhuthuTraituyen = "phuthu_traituyen";

			// Token: 0x04000EE3 RID: 3811
			public static string ChophepKetutruc = "chophep_ketutruc";

			// Token: 0x04000EE4 RID: 3812
			public static string ChophepKedon = "chophep_kedon";

			// Token: 0x04000EE5 RID: 3813
			public static string KieuThuocvattu = "kieu_thuocvattu";

			// Token: 0x04000EE6 RID: 3814
			public static string SoDky = "so_dky";

			// Token: 0x04000EE7 RID: 3815
			public static string SoQdinhthau = "so_qdinhthau";
		}
	}
}
