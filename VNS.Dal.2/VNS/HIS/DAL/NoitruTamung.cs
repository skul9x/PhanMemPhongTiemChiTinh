using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200019B RID: 411
	[Serializable]
	public class NoitruTamung : ActiveRecord<NoitruTamung>, IActiveRecord, IRecordBase
	{
		// Token: 0x06003777 RID: 14199 RVA: 0x000D337C File Offset: 0x000D157C
		public NoitruTamung()
		{
			NoitruTamung.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06003778 RID: 14200 RVA: 0x000D339B File Offset: 0x000D159B
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06003779 RID: 14201 RVA: 0x000D33A8 File Offset: 0x000D15A8
		public NoitruTamung(bool useDatabaseDefaults)
		{
			NoitruTamung.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x0600377A RID: 14202 RVA: 0x000D33DA File Offset: 0x000D15DA
		public NoitruTamung(object keyID)
		{
			NoitruTamung.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x0600377B RID: 14203 RVA: 0x000D33FA File Offset: 0x000D15FA
		public NoitruTamung(string columnName, object columnValue)
		{
			NoitruTamung.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x0600377C RID: 14204 RVA: 0x000D341B File Offset: 0x000D161B
		protected static void SetSQLProps()
		{
			NoitruTamung.GetTableSchema();
		}

		// Token: 0x0600377D RID: 14205 RVA: 0x000D3424 File Offset: 0x000D1624
		public static Query CreateQuery()
		{
			return new Query(NoitruTamung.Schema);
		}

		// Token: 0x17001588 RID: 5512
		// (get) Token: 0x0600377E RID: 14206 RVA: 0x000D3440 File Offset: 0x000D1640
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<NoitruTamung>.BaseSchema == null)
				{
					NoitruTamung.SetSQLProps();
				}
				return RecordBase<NoitruTamung>.BaseSchema;
			}
		}

		// Token: 0x0600377F RID: 14207 RVA: 0x000D346C File Offset: 0x000D166C
		private static void GetTableSchema()
		{
			if (!RecordBase<NoitruTamung>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("noitru_tamung", TableType.Table, DataService.GetInstance("ORM"));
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
				tableColumn3.MaxLength = 10;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "so_tien";
				tableColumn4.DataType = DbType.Decimal;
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
				tableColumn5.ColumnName = "trang_thai";
				tableColumn5.DataType = DbType.Byte;
				tableColumn5.MaxLength = 0;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = false;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "((0))";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "ngay_tamung";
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
				tableColumn7.ColumnName = "kieu_tamung";
				tableColumn7.DataType = DbType.Byte;
				tableColumn7.MaxLength = 0;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "((0))";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "mota_them";
				tableColumn8.DataType = DbType.String;
				tableColumn8.MaxLength = 255;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = true;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "id_tnv";
				tableColumn9.DataType = DbType.Int32;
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
				tableColumn10.ColumnName = "nguoi_sua";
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
				tableColumn11.ColumnName = "ngay_sua";
				tableColumn11.DataType = DbType.DateTime;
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
				tableColumn12.ColumnName = "nguoi_tao";
				tableColumn12.DataType = DbType.String;
				tableColumn12.MaxLength = 20;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = false;
				tableColumn12.IsPrimaryKey = false;
				tableColumn12.IsForeignKey = false;
				tableColumn12.IsReadOnly = false;
				tableColumn12.DefaultSetting = "";
				tableColumn12.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn12);
				TableSchema.TableColumn tableColumn13 = new TableSchema.TableColumn(table);
				tableColumn13.ColumnName = "ngay_tao";
				tableColumn13.DataType = DbType.DateTime;
				tableColumn13.MaxLength = 0;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = false;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				tableColumn13.DefaultSetting = "(getdate())";
				tableColumn13.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "id_khoanoitru";
				tableColumn14.DataType = DbType.Int16;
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
				tableColumn15.ColumnName = "id_buonggiuong";
				tableColumn15.DataType = DbType.Int64;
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
				tableColumn16.ColumnName = "id_buong";
				tableColumn16.DataType = DbType.Int32;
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
				tableColumn17.ColumnName = "id_giuong";
				tableColumn17.DataType = DbType.Int32;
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
				tableColumn18.ColumnName = "noitru";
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
				tableColumn19.ColumnName = "id_tamung";
				tableColumn19.DataType = DbType.Int64;
				tableColumn19.MaxLength = 0;
				tableColumn19.AutoIncrement = false;
				tableColumn19.IsNullable = true;
				tableColumn19.IsPrimaryKey = false;
				tableColumn19.IsForeignKey = false;
				tableColumn19.IsReadOnly = false;
				tableColumn19.DefaultSetting = "((-1))";
				tableColumn19.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn19);
				RecordBase<NoitruTamung>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("noitru_tamung", table);
			}
		}

		// Token: 0x17001589 RID: 5513
		// (get) Token: 0x06003780 RID: 14208 RVA: 0x000D3E00 File Offset: 0x000D2000
		// (set) Token: 0x06003781 RID: 14209 RVA: 0x000D3E1D File Offset: 0x000D201D
		[Bindable(true)]
		[XmlAttribute("Id")]
		public long Id
		{
			get
			{
				return base.GetColumnValue<long>(NoitruTamung.Columns.Id);
			}
			set
			{
				base.SetColumnValue(NoitruTamung.Columns.Id, value);
			}
		}

		// Token: 0x1700158A RID: 5514
		// (get) Token: 0x06003782 RID: 14210 RVA: 0x000D3E34 File Offset: 0x000D2034
		// (set) Token: 0x06003783 RID: 14211 RVA: 0x000D3E51 File Offset: 0x000D2051
		[Bindable(true)]
		[XmlAttribute("IdBenhnhan")]
		public long IdBenhnhan
		{
			get
			{
				return base.GetColumnValue<long>(NoitruTamung.Columns.IdBenhnhan);
			}
			set
			{
				base.SetColumnValue(NoitruTamung.Columns.IdBenhnhan, value);
			}
		}

		// Token: 0x1700158B RID: 5515
		// (get) Token: 0x06003784 RID: 14212 RVA: 0x000D3E68 File Offset: 0x000D2068
		// (set) Token: 0x06003785 RID: 14213 RVA: 0x000D3E85 File Offset: 0x000D2085
		[XmlAttribute("MaLuotkham")]
		[Bindable(true)]
		public string MaLuotkham
		{
			get
			{
				return base.GetColumnValue<string>(NoitruTamung.Columns.MaLuotkham);
			}
			set
			{
				base.SetColumnValue(NoitruTamung.Columns.MaLuotkham, value);
			}
		}

		// Token: 0x1700158C RID: 5516
		// (get) Token: 0x06003786 RID: 14214 RVA: 0x000D3E98 File Offset: 0x000D2098
		// (set) Token: 0x06003787 RID: 14215 RVA: 0x000D3EB5 File Offset: 0x000D20B5
		[Bindable(true)]
		[XmlAttribute("SoTien")]
		public decimal? SoTien
		{
			get
			{
				return base.GetColumnValue<decimal?>(NoitruTamung.Columns.SoTien);
			}
			set
			{
				base.SetColumnValue(NoitruTamung.Columns.SoTien, value);
			}
		}

		// Token: 0x1700158D RID: 5517
		// (get) Token: 0x06003788 RID: 14216 RVA: 0x000D3ECC File Offset: 0x000D20CC
		// (set) Token: 0x06003789 RID: 14217 RVA: 0x000D3EE9 File Offset: 0x000D20E9
		[Bindable(true)]
		[XmlAttribute("TrangThai")]
		public byte TrangThai
		{
			get
			{
				return base.GetColumnValue<byte>(NoitruTamung.Columns.TrangThai);
			}
			set
			{
				base.SetColumnValue(NoitruTamung.Columns.TrangThai, value);
			}
		}

		// Token: 0x1700158E RID: 5518
		// (get) Token: 0x0600378A RID: 14218 RVA: 0x000D3F00 File Offset: 0x000D2100
		// (set) Token: 0x0600378B RID: 14219 RVA: 0x000D3F1D File Offset: 0x000D211D
		[Bindable(true)]
		[XmlAttribute("NgayTamung")]
		public DateTime? NgayTamung
		{
			get
			{
				return base.GetColumnValue<DateTime?>(NoitruTamung.Columns.NgayTamung);
			}
			set
			{
				base.SetColumnValue(NoitruTamung.Columns.NgayTamung, value);
			}
		}

		// Token: 0x1700158F RID: 5519
		// (get) Token: 0x0600378C RID: 14220 RVA: 0x000D3F34 File Offset: 0x000D2134
		// (set) Token: 0x0600378D RID: 14221 RVA: 0x000D3F51 File Offset: 0x000D2151
		[XmlAttribute("KieuTamung")]
		[Bindable(true)]
		public byte? KieuTamung
		{
			get
			{
				return base.GetColumnValue<byte?>(NoitruTamung.Columns.KieuTamung);
			}
			set
			{
				base.SetColumnValue(NoitruTamung.Columns.KieuTamung, value);
			}
		}

		// Token: 0x17001590 RID: 5520
		// (get) Token: 0x0600378E RID: 14222 RVA: 0x000D3F68 File Offset: 0x000D2168
		// (set) Token: 0x0600378F RID: 14223 RVA: 0x000D3F85 File Offset: 0x000D2185
		[Bindable(true)]
		[XmlAttribute("MotaThem")]
		public string MotaThem
		{
			get
			{
				return base.GetColumnValue<string>(NoitruTamung.Columns.MotaThem);
			}
			set
			{
				base.SetColumnValue(NoitruTamung.Columns.MotaThem, value);
			}
		}

		// Token: 0x17001591 RID: 5521
		// (get) Token: 0x06003790 RID: 14224 RVA: 0x000D3F98 File Offset: 0x000D2198
		// (set) Token: 0x06003791 RID: 14225 RVA: 0x000D3FB5 File Offset: 0x000D21B5
		[XmlAttribute("IdTnv")]
		[Bindable(true)]
		public int? IdTnv
		{
			get
			{
				return base.GetColumnValue<int?>(NoitruTamung.Columns.IdTnv);
			}
			set
			{
				base.SetColumnValue(NoitruTamung.Columns.IdTnv, value);
			}
		}

		// Token: 0x17001592 RID: 5522
		// (get) Token: 0x06003792 RID: 14226 RVA: 0x000D3FCC File Offset: 0x000D21CC
		// (set) Token: 0x06003793 RID: 14227 RVA: 0x000D3FE9 File Offset: 0x000D21E9
		[XmlAttribute("NguoiSua")]
		[Bindable(true)]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(NoitruTamung.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(NoitruTamung.Columns.NguoiSua, value);
			}
		}

		// Token: 0x17001593 RID: 5523
		// (get) Token: 0x06003794 RID: 14228 RVA: 0x000D3FFC File Offset: 0x000D21FC
		// (set) Token: 0x06003795 RID: 14229 RVA: 0x000D4019 File Offset: 0x000D2219
		[XmlAttribute("NgaySua")]
		[Bindable(true)]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(NoitruTamung.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(NoitruTamung.Columns.NgaySua, value);
			}
		}

		// Token: 0x17001594 RID: 5524
		// (get) Token: 0x06003796 RID: 14230 RVA: 0x000D4030 File Offset: 0x000D2230
		// (set) Token: 0x06003797 RID: 14231 RVA: 0x000D404D File Offset: 0x000D224D
		[Bindable(true)]
		[XmlAttribute("NguoiTao")]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(NoitruTamung.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(NoitruTamung.Columns.NguoiTao, value);
			}
		}

		// Token: 0x17001595 RID: 5525
		// (get) Token: 0x06003798 RID: 14232 RVA: 0x000D4060 File Offset: 0x000D2260
		// (set) Token: 0x06003799 RID: 14233 RVA: 0x000D407D File Offset: 0x000D227D
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
		public DateTime NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime>(NoitruTamung.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(NoitruTamung.Columns.NgayTao, value);
			}
		}

		// Token: 0x17001596 RID: 5526
		// (get) Token: 0x0600379A RID: 14234 RVA: 0x000D4094 File Offset: 0x000D2294
		// (set) Token: 0x0600379B RID: 14235 RVA: 0x000D40B1 File Offset: 0x000D22B1
		[XmlAttribute("IdKhoanoitru")]
		[Bindable(true)]
		public short? IdKhoanoitru
		{
			get
			{
				return base.GetColumnValue<short?>(NoitruTamung.Columns.IdKhoanoitru);
			}
			set
			{
				base.SetColumnValue(NoitruTamung.Columns.IdKhoanoitru, value);
			}
		}

		// Token: 0x17001597 RID: 5527
		// (get) Token: 0x0600379C RID: 14236 RVA: 0x000D40C8 File Offset: 0x000D22C8
		// (set) Token: 0x0600379D RID: 14237 RVA: 0x000D40E5 File Offset: 0x000D22E5
		[Bindable(true)]
		[XmlAttribute("IdBuonggiuong")]
		public long? IdBuonggiuong
		{
			get
			{
				return base.GetColumnValue<long?>(NoitruTamung.Columns.IdBuonggiuong);
			}
			set
			{
				base.SetColumnValue(NoitruTamung.Columns.IdBuonggiuong, value);
			}
		}

		// Token: 0x17001598 RID: 5528
		// (get) Token: 0x0600379E RID: 14238 RVA: 0x000D40FC File Offset: 0x000D22FC
		// (set) Token: 0x0600379F RID: 14239 RVA: 0x000D4119 File Offset: 0x000D2319
		[XmlAttribute("IdBuong")]
		[Bindable(true)]
		public int? IdBuong
		{
			get
			{
				return base.GetColumnValue<int?>(NoitruTamung.Columns.IdBuong);
			}
			set
			{
				base.SetColumnValue(NoitruTamung.Columns.IdBuong, value);
			}
		}

		// Token: 0x17001599 RID: 5529
		// (get) Token: 0x060037A0 RID: 14240 RVA: 0x000D4130 File Offset: 0x000D2330
		// (set) Token: 0x060037A1 RID: 14241 RVA: 0x000D414D File Offset: 0x000D234D
		[Bindable(true)]
		[XmlAttribute("IdGiuong")]
		public int? IdGiuong
		{
			get
			{
				return base.GetColumnValue<int?>(NoitruTamung.Columns.IdGiuong);
			}
			set
			{
				base.SetColumnValue(NoitruTamung.Columns.IdGiuong, value);
			}
		}

		// Token: 0x1700159A RID: 5530
		// (get) Token: 0x060037A2 RID: 14242 RVA: 0x000D4164 File Offset: 0x000D2364
		// (set) Token: 0x060037A3 RID: 14243 RVA: 0x000D4181 File Offset: 0x000D2381
		[XmlAttribute("Noitru")]
		[Bindable(true)]
		public byte? Noitru
		{
			get
			{
				return base.GetColumnValue<byte?>(NoitruTamung.Columns.Noitru);
			}
			set
			{
				base.SetColumnValue(NoitruTamung.Columns.Noitru, value);
			}
		}

		// Token: 0x1700159B RID: 5531
		// (get) Token: 0x060037A4 RID: 14244 RVA: 0x000D4198 File Offset: 0x000D2398
		// (set) Token: 0x060037A5 RID: 14245 RVA: 0x000D41B5 File Offset: 0x000D23B5
		[Bindable(true)]
		[XmlAttribute("IdTamung")]
		public long? IdTamung
		{
			get
			{
				return base.GetColumnValue<long?>(NoitruTamung.Columns.IdTamung);
			}
			set
			{
				base.SetColumnValue(NoitruTamung.Columns.IdTamung, value);
			}
		}

		// Token: 0x060037A6 RID: 14246 RVA: 0x000D41CC File Offset: 0x000D23CC
		public static void Insert(long varIdBenhnhan, string varMaLuotkham, decimal? varSoTien, byte varTrangThai, DateTime? varNgayTamung, byte? varKieuTamung, string varMotaThem, int? varIdTnv, string varNguoiSua, DateTime? varNgaySua, string varNguoiTao, DateTime varNgayTao, short? varIdKhoanoitru, long? varIdBuonggiuong, int? varIdBuong, int? varIdGiuong, byte? varNoitru, long? varIdTamung)
		{
			NoitruTamung noitruTamung = new NoitruTamung();
			noitruTamung.IdBenhnhan = varIdBenhnhan;
			noitruTamung.MaLuotkham = varMaLuotkham;
			noitruTamung.SoTien = varSoTien;
			noitruTamung.TrangThai = varTrangThai;
			noitruTamung.NgayTamung = varNgayTamung;
			noitruTamung.KieuTamung = varKieuTamung;
			noitruTamung.MotaThem = varMotaThem;
			noitruTamung.IdTnv = varIdTnv;
			noitruTamung.NguoiSua = varNguoiSua;
			noitruTamung.NgaySua = varNgaySua;
			noitruTamung.NguoiTao = varNguoiTao;
			noitruTamung.NgayTao = varNgayTao;
			noitruTamung.IdKhoanoitru = varIdKhoanoitru;
			noitruTamung.IdBuonggiuong = varIdBuonggiuong;
			noitruTamung.IdBuong = varIdBuong;
			noitruTamung.IdGiuong = varIdGiuong;
			noitruTamung.Noitru = varNoitru;
			noitruTamung.IdTamung = varIdTamung;
			if (HttpContext.Current != null)
			{
				noitruTamung.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				noitruTamung.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x060037A7 RID: 14247 RVA: 0x000D42C0 File Offset: 0x000D24C0
		public static void Update(long varId, long varIdBenhnhan, string varMaLuotkham, decimal? varSoTien, byte varTrangThai, DateTime? varNgayTamung, byte? varKieuTamung, string varMotaThem, int? varIdTnv, string varNguoiSua, DateTime? varNgaySua, string varNguoiTao, DateTime varNgayTao, short? varIdKhoanoitru, long? varIdBuonggiuong, int? varIdBuong, int? varIdGiuong, byte? varNoitru, long? varIdTamung)
		{
			NoitruTamung noitruTamung = new NoitruTamung();
			noitruTamung.Id = varId;
			noitruTamung.IdBenhnhan = varIdBenhnhan;
			noitruTamung.MaLuotkham = varMaLuotkham;
			noitruTamung.SoTien = varSoTien;
			noitruTamung.TrangThai = varTrangThai;
			noitruTamung.NgayTamung = varNgayTamung;
			noitruTamung.KieuTamung = varKieuTamung;
			noitruTamung.MotaThem = varMotaThem;
			noitruTamung.IdTnv = varIdTnv;
			noitruTamung.NguoiSua = varNguoiSua;
			noitruTamung.NgaySua = varNgaySua;
			noitruTamung.NguoiTao = varNguoiTao;
			noitruTamung.NgayTao = varNgayTao;
			noitruTamung.IdKhoanoitru = varIdKhoanoitru;
			noitruTamung.IdBuonggiuong = varIdBuonggiuong;
			noitruTamung.IdBuong = varIdBuong;
			noitruTamung.IdGiuong = varIdGiuong;
			noitruTamung.Noitru = varNoitru;
			noitruTamung.IdTamung = varIdTamung;
			noitruTamung.IsNew = false;
			if (HttpContext.Current != null)
			{
				noitruTamung.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				noitruTamung.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x1700159C RID: 5532
		// (get) Token: 0x060037A8 RID: 14248 RVA: 0x000D43C4 File Offset: 0x000D25C4
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return NoitruTamung.Schema.Columns[0];
			}
		}

		// Token: 0x1700159D RID: 5533
		// (get) Token: 0x060037A9 RID: 14249 RVA: 0x000D43E8 File Offset: 0x000D25E8
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return NoitruTamung.Schema.Columns[1];
			}
		}

		// Token: 0x1700159E RID: 5534
		// (get) Token: 0x060037AA RID: 14250 RVA: 0x000D440C File Offset: 0x000D260C
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return NoitruTamung.Schema.Columns[2];
			}
		}

		// Token: 0x1700159F RID: 5535
		// (get) Token: 0x060037AB RID: 14251 RVA: 0x000D4430 File Offset: 0x000D2630
		public static TableSchema.TableColumn SoTienColumn
		{
			get
			{
				return NoitruTamung.Schema.Columns[3];
			}
		}

		// Token: 0x170015A0 RID: 5536
		// (get) Token: 0x060037AC RID: 14252 RVA: 0x000D4454 File Offset: 0x000D2654
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return NoitruTamung.Schema.Columns[4];
			}
		}

		// Token: 0x170015A1 RID: 5537
		// (get) Token: 0x060037AD RID: 14253 RVA: 0x000D4478 File Offset: 0x000D2678
		public static TableSchema.TableColumn NgayTamungColumn
		{
			get
			{
				return NoitruTamung.Schema.Columns[5];
			}
		}

		// Token: 0x170015A2 RID: 5538
		// (get) Token: 0x060037AE RID: 14254 RVA: 0x000D449C File Offset: 0x000D269C
		public static TableSchema.TableColumn KieuTamungColumn
		{
			get
			{
				return NoitruTamung.Schema.Columns[6];
			}
		}

		// Token: 0x170015A3 RID: 5539
		// (get) Token: 0x060037AF RID: 14255 RVA: 0x000D44C0 File Offset: 0x000D26C0
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return NoitruTamung.Schema.Columns[7];
			}
		}

		// Token: 0x170015A4 RID: 5540
		// (get) Token: 0x060037B0 RID: 14256 RVA: 0x000D44E4 File Offset: 0x000D26E4
		public static TableSchema.TableColumn IdTnvColumn
		{
			get
			{
				return NoitruTamung.Schema.Columns[8];
			}
		}

		// Token: 0x170015A5 RID: 5541
		// (get) Token: 0x060037B1 RID: 14257 RVA: 0x000D4508 File Offset: 0x000D2708
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return NoitruTamung.Schema.Columns[9];
			}
		}

		// Token: 0x170015A6 RID: 5542
		// (get) Token: 0x060037B2 RID: 14258 RVA: 0x000D452C File Offset: 0x000D272C
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return NoitruTamung.Schema.Columns[10];
			}
		}

		// Token: 0x170015A7 RID: 5543
		// (get) Token: 0x060037B3 RID: 14259 RVA: 0x000D4550 File Offset: 0x000D2750
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return NoitruTamung.Schema.Columns[11];
			}
		}

		// Token: 0x170015A8 RID: 5544
		// (get) Token: 0x060037B4 RID: 14260 RVA: 0x000D4574 File Offset: 0x000D2774
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return NoitruTamung.Schema.Columns[12];
			}
		}

		// Token: 0x170015A9 RID: 5545
		// (get) Token: 0x060037B5 RID: 14261 RVA: 0x000D4598 File Offset: 0x000D2798
		public static TableSchema.TableColumn IdKhoanoitruColumn
		{
			get
			{
				return NoitruTamung.Schema.Columns[13];
			}
		}

		// Token: 0x170015AA RID: 5546
		// (get) Token: 0x060037B6 RID: 14262 RVA: 0x000D45BC File Offset: 0x000D27BC
		public static TableSchema.TableColumn IdBuonggiuongColumn
		{
			get
			{
				return NoitruTamung.Schema.Columns[14];
			}
		}

		// Token: 0x170015AB RID: 5547
		// (get) Token: 0x060037B7 RID: 14263 RVA: 0x000D45E0 File Offset: 0x000D27E0
		public static TableSchema.TableColumn IdBuongColumn
		{
			get
			{
				return NoitruTamung.Schema.Columns[15];
			}
		}

		// Token: 0x170015AC RID: 5548
		// (get) Token: 0x060037B8 RID: 14264 RVA: 0x000D4604 File Offset: 0x000D2804
		public static TableSchema.TableColumn IdGiuongColumn
		{
			get
			{
				return NoitruTamung.Schema.Columns[16];
			}
		}

		// Token: 0x170015AD RID: 5549
		// (get) Token: 0x060037B9 RID: 14265 RVA: 0x000D4628 File Offset: 0x000D2828
		public static TableSchema.TableColumn NoitruColumn
		{
			get
			{
				return NoitruTamung.Schema.Columns[17];
			}
		}

		// Token: 0x170015AE RID: 5550
		// (get) Token: 0x060037BA RID: 14266 RVA: 0x000D464C File Offset: 0x000D284C
		public static TableSchema.TableColumn IdTamungColumn
		{
			get
			{
				return NoitruTamung.Schema.Columns[18];
			}
		}

		// Token: 0x060037BB RID: 14267 RVA: 0x000D4670 File Offset: 0x000D2870
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060037BC RID: 14268 RVA: 0x000D4688 File Offset: 0x000D2888
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060037BD RID: 14269 RVA: 0x000D46A0 File Offset: 0x000D28A0
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060037BE RID: 14270 RVA: 0x000D46A8 File Offset: 0x000D28A8
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060037BF RID: 14271 RVA: 0x000D46B1 File Offset: 0x000D28B1
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060037C0 RID: 14272 RVA: 0x000D46BA File Offset: 0x000D28BA
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060037C1 RID: 14273 RVA: 0x000D46C4 File Offset: 0x000D28C4
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060037C2 RID: 14274 RVA: 0x000D46DC File Offset: 0x000D28DC
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060037C3 RID: 14275 RVA: 0x000D46F4 File Offset: 0x000D28F4
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060037C4 RID: 14276 RVA: 0x000D470C File Offset: 0x000D290C
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060037C5 RID: 14277 RVA: 0x000D4724 File Offset: 0x000D2924
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060037C6 RID: 14278 RVA: 0x000D473C File Offset: 0x000D293C
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060037C7 RID: 14279 RVA: 0x000D4753 File Offset: 0x000D2953
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060037C8 RID: 14280 RVA: 0x000D475B File Offset: 0x000D295B
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060037C9 RID: 14281 RVA: 0x000D4763 File Offset: 0x000D2963
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060037CA RID: 14282 RVA: 0x000D476C File Offset: 0x000D296C
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060037CB RID: 14283 RVA: 0x000D4784 File Offset: 0x000D2984
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060037CC RID: 14284 RVA: 0x000D479C File Offset: 0x000D299C
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060037CD RID: 14285 RVA: 0x000D47B4 File Offset: 0x000D29B4
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060037CE RID: 14286 RVA: 0x000D47CB File Offset: 0x000D29CB
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060037CF RID: 14287 RVA: 0x000D47D8 File Offset: 0x000D29D8
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060037D0 RID: 14288 RVA: 0x000D47F0 File Offset: 0x000D29F0
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060037D1 RID: 14289 RVA: 0x000D4808 File Offset: 0x000D2A08
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060037D2 RID: 14290 RVA: 0x000D4820 File Offset: 0x000D2A20
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060037D3 RID: 14291 RVA: 0x000D4838 File Offset: 0x000D2A38
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060037D4 RID: 14292 RVA: 0x000D4850 File Offset: 0x000D2A50
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060037D5 RID: 14293 RVA: 0x000D485C File Offset: 0x000D2A5C
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060037D6 RID: 14294 RVA: 0x000D4873 File Offset: 0x000D2A73
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060037D7 RID: 14295 RVA: 0x000D487C File Offset: 0x000D2A7C
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060037D8 RID: 14296 RVA: 0x000D4888 File Offset: 0x000D2A88
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060037D9 RID: 14297 RVA: 0x000D489F File Offset: 0x000D2A9F
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060037DA RID: 14298 RVA: 0x000D48A7 File Offset: 0x000D2AA7
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060037DB RID: 14299 RVA: 0x000D48AF File Offset: 0x000D2AAF
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060037DC RID: 14300 RVA: 0x000D48B8 File Offset: 0x000D2AB8
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060037DD RID: 14301 RVA: 0x000D48CF File Offset: 0x000D2ACF
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x060037DE RID: 14302 RVA: 0x000D48D8 File Offset: 0x000D2AD8
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060037DF RID: 14303 RVA: 0x000D48EF File Offset: 0x000D2AEF
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x060037E0 RID: 14304 RVA: 0x000D48F8 File Offset: 0x000D2AF8
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060037E1 RID: 14305 RVA: 0x000D4910 File Offset: 0x000D2B10
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060037E2 RID: 14306 RVA: 0x000D4928 File Offset: 0x000D2B28
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x0200019C RID: 412
		public struct Columns
		{
			// Token: 0x04000BA5 RID: 2981
			public static string Id = "id";

			// Token: 0x04000BA6 RID: 2982
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x04000BA7 RID: 2983
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x04000BA8 RID: 2984
			public static string SoTien = "so_tien";

			// Token: 0x04000BA9 RID: 2985
			public static string TrangThai = "trang_thai";

			// Token: 0x04000BAA RID: 2986
			public static string NgayTamung = "ngay_tamung";

			// Token: 0x04000BAB RID: 2987
			public static string KieuTamung = "kieu_tamung";

			// Token: 0x04000BAC RID: 2988
			public static string MotaThem = "mota_them";

			// Token: 0x04000BAD RID: 2989
			public static string IdTnv = "id_tnv";

			// Token: 0x04000BAE RID: 2990
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000BAF RID: 2991
			public static string NgaySua = "ngay_sua";

			// Token: 0x04000BB0 RID: 2992
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000BB1 RID: 2993
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000BB2 RID: 2994
			public static string IdKhoanoitru = "id_khoanoitru";

			// Token: 0x04000BB3 RID: 2995
			public static string IdBuonggiuong = "id_buonggiuong";

			// Token: 0x04000BB4 RID: 2996
			public static string IdBuong = "id_buong";

			// Token: 0x04000BB5 RID: 2997
			public static string IdGiuong = "id_giuong";

			// Token: 0x04000BB6 RID: 2998
			public static string Noitru = "noitru";

			// Token: 0x04000BB7 RID: 2999
			public static string IdTamung = "id_tamung";
		}
	}
}
