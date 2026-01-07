using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001F8 RID: 504
	[Serializable]
	public class TThuockho : ActiveRecord<TThuockho>, IActiveRecord, IRecordBase
	{
		// Token: 0x06003B84 RID: 15236 RVA: 0x000E6974 File Offset: 0x000E4B74
		public TThuockho()
		{
			TThuockho.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06003B85 RID: 15237 RVA: 0x000E6993 File Offset: 0x000E4B93
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06003B86 RID: 15238 RVA: 0x000E69A0 File Offset: 0x000E4BA0
		public TThuockho(bool useDatabaseDefaults)
		{
			TThuockho.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06003B87 RID: 15239 RVA: 0x000E69D2 File Offset: 0x000E4BD2
		public TThuockho(object keyID)
		{
			TThuockho.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06003B88 RID: 15240 RVA: 0x000E69F2 File Offset: 0x000E4BF2
		public TThuockho(string columnName, object columnValue)
		{
			TThuockho.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06003B89 RID: 15241 RVA: 0x000E6A13 File Offset: 0x000E4C13
		protected static void SetSQLProps()
		{
			TThuockho.GetTableSchema();
		}

		// Token: 0x06003B8A RID: 15242 RVA: 0x000E6A1C File Offset: 0x000E4C1C
		public static Query CreateQuery()
		{
			return new Query(TThuockho.Schema);
		}

		// Token: 0x17001366 RID: 4966
		// (get) Token: 0x06003B8B RID: 15243 RVA: 0x000E6A38 File Offset: 0x000E4C38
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

		// Token: 0x06003B8C RID: 15244 RVA: 0x000E6A64 File Offset: 0x000E4C64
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
				tableColumn7.DataType = DbType.Int32;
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

		// Token: 0x17001367 RID: 4967
		// (get) Token: 0x06003B8D RID: 15245 RVA: 0x000E74EC File Offset: 0x000E56EC
		// (set) Token: 0x06003B8E RID: 15246 RVA: 0x000E7509 File Offset: 0x000E5709
		[XmlAttribute("IdThuockho")]
		[Bindable(true)]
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

		// Token: 0x17001368 RID: 4968
		// (get) Token: 0x06003B8F RID: 15247 RVA: 0x000E7520 File Offset: 0x000E5720
		// (set) Token: 0x06003B90 RID: 15248 RVA: 0x000E753D File Offset: 0x000E573D
		[XmlAttribute("IdKho")]
		[Bindable(true)]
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

		// Token: 0x17001369 RID: 4969
		// (get) Token: 0x06003B91 RID: 15249 RVA: 0x000E7554 File Offset: 0x000E5754
		// (set) Token: 0x06003B92 RID: 15250 RVA: 0x000E7571 File Offset: 0x000E5771
		[Bindable(true)]
		[XmlAttribute("IdThuoc")]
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

		// Token: 0x1700136A RID: 4970
		// (get) Token: 0x06003B93 RID: 15251 RVA: 0x000E7588 File Offset: 0x000E5788
		// (set) Token: 0x06003B94 RID: 15252 RVA: 0x000E75A5 File Offset: 0x000E57A5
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

		// Token: 0x1700136B RID: 4971
		// (get) Token: 0x06003B95 RID: 15253 RVA: 0x000E75BC File Offset: 0x000E57BC
		// (set) Token: 0x06003B96 RID: 15254 RVA: 0x000E75D9 File Offset: 0x000E57D9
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

		// Token: 0x1700136C RID: 4972
		// (get) Token: 0x06003B97 RID: 15255 RVA: 0x000E75F0 File Offset: 0x000E57F0
		// (set) Token: 0x06003B98 RID: 15256 RVA: 0x000E760D File Offset: 0x000E580D
		[XmlAttribute("GiaBan")]
		[Bindable(true)]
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

		// Token: 0x1700136D RID: 4973
		// (get) Token: 0x06003B99 RID: 15257 RVA: 0x000E7624 File Offset: 0x000E5824
		// (set) Token: 0x06003B9A RID: 15258 RVA: 0x000E7641 File Offset: 0x000E5841
		[XmlAttribute("SoLuong")]
		[Bindable(true)]
		public int SoLuong
		{
			get
			{
				return base.GetColumnValue<int>(TThuockho.Columns.SoLuong);
			}
			set
			{
				base.SetColumnValue(TThuockho.Columns.SoLuong, value);
			}
		}

		// Token: 0x1700136E RID: 4974
		// (get) Token: 0x06003B9B RID: 15259 RVA: 0x000E7658 File Offset: 0x000E5858
		// (set) Token: 0x06003B9C RID: 15260 RVA: 0x000E7675 File Offset: 0x000E5875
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

		// Token: 0x1700136F RID: 4975
		// (get) Token: 0x06003B9D RID: 15261 RVA: 0x000E768C File Offset: 0x000E588C
		// (set) Token: 0x06003B9E RID: 15262 RVA: 0x000E76A9 File Offset: 0x000E58A9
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

		// Token: 0x17001370 RID: 4976
		// (get) Token: 0x06003B9F RID: 15263 RVA: 0x000E76BC File Offset: 0x000E58BC
		// (set) Token: 0x06003BA0 RID: 15264 RVA: 0x000E76D9 File Offset: 0x000E58D9
		[Bindable(true)]
		[XmlAttribute("MaNhacungcap")]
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

		// Token: 0x17001371 RID: 4977
		// (get) Token: 0x06003BA1 RID: 15265 RVA: 0x000E76EC File Offset: 0x000E58EC
		// (set) Token: 0x06003BA2 RID: 15266 RVA: 0x000E7709 File Offset: 0x000E5909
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

		// Token: 0x17001372 RID: 4978
		// (get) Token: 0x06003BA3 RID: 15267 RVA: 0x000E7720 File Offset: 0x000E5920
		// (set) Token: 0x06003BA4 RID: 15268 RVA: 0x000E773D File Offset: 0x000E593D
		[XmlAttribute("IdChuyen")]
		[Bindable(true)]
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

		// Token: 0x17001373 RID: 4979
		// (get) Token: 0x06003BA5 RID: 15269 RVA: 0x000E7754 File Offset: 0x000E5954
		// (set) Token: 0x06003BA6 RID: 15270 RVA: 0x000E7771 File Offset: 0x000E5971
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

		// Token: 0x17001374 RID: 4980
		// (get) Token: 0x06003BA7 RID: 15271 RVA: 0x000E7788 File Offset: 0x000E5988
		// (set) Token: 0x06003BA8 RID: 15272 RVA: 0x000E77A5 File Offset: 0x000E59A5
		[XmlAttribute("GiaBhyt")]
		[Bindable(true)]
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

		// Token: 0x17001375 RID: 4981
		// (get) Token: 0x06003BA9 RID: 15273 RVA: 0x000E77BC File Offset: 0x000E59BC
		// (set) Token: 0x06003BAA RID: 15274 RVA: 0x000E77D9 File Offset: 0x000E59D9
		[XmlAttribute("PhuthuDungtuyen")]
		[Bindable(true)]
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

		// Token: 0x17001376 RID: 4982
		// (get) Token: 0x06003BAB RID: 15275 RVA: 0x000E77F0 File Offset: 0x000E59F0
		// (set) Token: 0x06003BAC RID: 15276 RVA: 0x000E780D File Offset: 0x000E5A0D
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

		// Token: 0x17001377 RID: 4983
		// (get) Token: 0x06003BAD RID: 15277 RVA: 0x000E7824 File Offset: 0x000E5A24
		// (set) Token: 0x06003BAE RID: 15278 RVA: 0x000E7841 File Offset: 0x000E5A41
		[XmlAttribute("ChophepKetutruc")]
		[Bindable(true)]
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

		// Token: 0x17001378 RID: 4984
		// (get) Token: 0x06003BAF RID: 15279 RVA: 0x000E7858 File Offset: 0x000E5A58
		// (set) Token: 0x06003BB0 RID: 15280 RVA: 0x000E7875 File Offset: 0x000E5A75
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

		// Token: 0x17001379 RID: 4985
		// (get) Token: 0x06003BB1 RID: 15281 RVA: 0x000E788C File Offset: 0x000E5A8C
		// (set) Token: 0x06003BB2 RID: 15282 RVA: 0x000E78A9 File Offset: 0x000E5AA9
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

		// Token: 0x1700137A RID: 4986
		// (get) Token: 0x06003BB3 RID: 15283 RVA: 0x000E78BC File Offset: 0x000E5ABC
		// (set) Token: 0x06003BB4 RID: 15284 RVA: 0x000E78D9 File Offset: 0x000E5AD9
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

		// Token: 0x1700137B RID: 4987
		// (get) Token: 0x06003BB5 RID: 15285 RVA: 0x000E78EC File Offset: 0x000E5AEC
		// (set) Token: 0x06003BB6 RID: 15286 RVA: 0x000E7909 File Offset: 0x000E5B09
		[XmlAttribute("SoQdinhthau")]
		[Bindable(true)]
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

		// Token: 0x06003BB7 RID: 15287 RVA: 0x000E791C File Offset: 0x000E5B1C
		public static void Insert(int varIdKho, int varIdThuoc, DateTime varNgayHethan, decimal varGiaNhap, decimal varGiaBan, int varSoLuong, decimal varVat, string varSoLo, string varMaNhacungcap, int? varSttBan, long? varIdChuyen, DateTime? varNgayNhap, decimal? varGiaBhyt, decimal? varPhuthuDungtuyen, decimal? varPhuthuTraituyen, byte? varChophepKetutruc, byte? varChophepKedon, string varKieuThuocvattu, string varSoDky, string varSoQdinhthau)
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

		// Token: 0x06003BB8 RID: 15288 RVA: 0x000E7A20 File Offset: 0x000E5C20
		public static void Update(long varIdThuockho, int varIdKho, int varIdThuoc, DateTime varNgayHethan, decimal varGiaNhap, decimal varGiaBan, int varSoLuong, decimal varVat, string varSoLo, string varMaNhacungcap, int? varSttBan, long? varIdChuyen, DateTime? varNgayNhap, decimal? varGiaBhyt, decimal? varPhuthuDungtuyen, decimal? varPhuthuTraituyen, byte? varChophepKetutruc, byte? varChophepKedon, string varKieuThuocvattu, string varSoDky, string varSoQdinhthau)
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

		// Token: 0x1700137C RID: 4988
		// (get) Token: 0x06003BB9 RID: 15289 RVA: 0x000E7B34 File Offset: 0x000E5D34
		public static TableSchema.TableColumn IdThuockhoColumn
		{
			get
			{
				return TThuockho.Schema.Columns[0];
			}
		}

		// Token: 0x1700137D RID: 4989
		// (get) Token: 0x06003BBA RID: 15290 RVA: 0x000E7B58 File Offset: 0x000E5D58
		public static TableSchema.TableColumn IdKhoColumn
		{
			get
			{
				return TThuockho.Schema.Columns[1];
			}
		}

		// Token: 0x1700137E RID: 4990
		// (get) Token: 0x06003BBB RID: 15291 RVA: 0x000E7B7C File Offset: 0x000E5D7C
		public static TableSchema.TableColumn IdThuocColumn
		{
			get
			{
				return TThuockho.Schema.Columns[2];
			}
		}

		// Token: 0x1700137F RID: 4991
		// (get) Token: 0x06003BBC RID: 15292 RVA: 0x000E7BA0 File Offset: 0x000E5DA0
		public static TableSchema.TableColumn NgayHethanColumn
		{
			get
			{
				return TThuockho.Schema.Columns[3];
			}
		}

		// Token: 0x17001380 RID: 4992
		// (get) Token: 0x06003BBD RID: 15293 RVA: 0x000E7BC4 File Offset: 0x000E5DC4
		public static TableSchema.TableColumn GiaNhapColumn
		{
			get
			{
				return TThuockho.Schema.Columns[4];
			}
		}

		// Token: 0x17001381 RID: 4993
		// (get) Token: 0x06003BBE RID: 15294 RVA: 0x000E7BE8 File Offset: 0x000E5DE8
		public static TableSchema.TableColumn GiaBanColumn
		{
			get
			{
				return TThuockho.Schema.Columns[5];
			}
		}

		// Token: 0x17001382 RID: 4994
		// (get) Token: 0x06003BBF RID: 15295 RVA: 0x000E7C0C File Offset: 0x000E5E0C
		public static TableSchema.TableColumn SoLuongColumn
		{
			get
			{
				return TThuockho.Schema.Columns[6];
			}
		}

		// Token: 0x17001383 RID: 4995
		// (get) Token: 0x06003BC0 RID: 15296 RVA: 0x000E7C30 File Offset: 0x000E5E30
		public static TableSchema.TableColumn VatColumn
		{
			get
			{
				return TThuockho.Schema.Columns[7];
			}
		}

		// Token: 0x17001384 RID: 4996
		// (get) Token: 0x06003BC1 RID: 15297 RVA: 0x000E7C54 File Offset: 0x000E5E54
		public static TableSchema.TableColumn SoLoColumn
		{
			get
			{
				return TThuockho.Schema.Columns[8];
			}
		}

		// Token: 0x17001385 RID: 4997
		// (get) Token: 0x06003BC2 RID: 15298 RVA: 0x000E7C78 File Offset: 0x000E5E78
		public static TableSchema.TableColumn MaNhacungcapColumn
		{
			get
			{
				return TThuockho.Schema.Columns[9];
			}
		}

		// Token: 0x17001386 RID: 4998
		// (get) Token: 0x06003BC3 RID: 15299 RVA: 0x000E7C9C File Offset: 0x000E5E9C
		public static TableSchema.TableColumn SttBanColumn
		{
			get
			{
				return TThuockho.Schema.Columns[10];
			}
		}

		// Token: 0x17001387 RID: 4999
		// (get) Token: 0x06003BC4 RID: 15300 RVA: 0x000E7CC0 File Offset: 0x000E5EC0
		public static TableSchema.TableColumn IdChuyenColumn
		{
			get
			{
				return TThuockho.Schema.Columns[11];
			}
		}

		// Token: 0x17001388 RID: 5000
		// (get) Token: 0x06003BC5 RID: 15301 RVA: 0x000E7CE4 File Offset: 0x000E5EE4
		public static TableSchema.TableColumn NgayNhapColumn
		{
			get
			{
				return TThuockho.Schema.Columns[12];
			}
		}

		// Token: 0x17001389 RID: 5001
		// (get) Token: 0x06003BC6 RID: 15302 RVA: 0x000E7D08 File Offset: 0x000E5F08
		public static TableSchema.TableColumn GiaBhytColumn
		{
			get
			{
				return TThuockho.Schema.Columns[13];
			}
		}

		// Token: 0x1700138A RID: 5002
		// (get) Token: 0x06003BC7 RID: 15303 RVA: 0x000E7D2C File Offset: 0x000E5F2C
		public static TableSchema.TableColumn PhuthuDungtuyenColumn
		{
			get
			{
				return TThuockho.Schema.Columns[14];
			}
		}

		// Token: 0x1700138B RID: 5003
		// (get) Token: 0x06003BC8 RID: 15304 RVA: 0x000E7D50 File Offset: 0x000E5F50
		public static TableSchema.TableColumn PhuthuTraituyenColumn
		{
			get
			{
				return TThuockho.Schema.Columns[15];
			}
		}

		// Token: 0x1700138C RID: 5004
		// (get) Token: 0x06003BC9 RID: 15305 RVA: 0x000E7D74 File Offset: 0x000E5F74
		public static TableSchema.TableColumn ChophepKetutrucColumn
		{
			get
			{
				return TThuockho.Schema.Columns[16];
			}
		}

		// Token: 0x1700138D RID: 5005
		// (get) Token: 0x06003BCA RID: 15306 RVA: 0x000E7D98 File Offset: 0x000E5F98
		public static TableSchema.TableColumn ChophepKedonColumn
		{
			get
			{
				return TThuockho.Schema.Columns[17];
			}
		}

		// Token: 0x1700138E RID: 5006
		// (get) Token: 0x06003BCB RID: 15307 RVA: 0x000E7DBC File Offset: 0x000E5FBC
		public static TableSchema.TableColumn KieuThuocvattuColumn
		{
			get
			{
				return TThuockho.Schema.Columns[18];
			}
		}

		// Token: 0x1700138F RID: 5007
		// (get) Token: 0x06003BCC RID: 15308 RVA: 0x000E7DE0 File Offset: 0x000E5FE0
		public static TableSchema.TableColumn SoDkyColumn
		{
			get
			{
				return TThuockho.Schema.Columns[19];
			}
		}

		// Token: 0x17001390 RID: 5008
		// (get) Token: 0x06003BCD RID: 15309 RVA: 0x000E7E04 File Offset: 0x000E6004
		public static TableSchema.TableColumn SoQdinhthauColumn
		{
			get
			{
				return TThuockho.Schema.Columns[20];
			}
		}

		// Token: 0x06003BCE RID: 15310 RVA: 0x000E7E28 File Offset: 0x000E6028
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06003BCF RID: 15311 RVA: 0x000E7E40 File Offset: 0x000E6040
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06003BD0 RID: 15312 RVA: 0x000E7E58 File Offset: 0x000E6058
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06003BD1 RID: 15313 RVA: 0x000E7E60 File Offset: 0x000E6060
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003BD2 RID: 15314 RVA: 0x000E7E69 File Offset: 0x000E6069
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003BD3 RID: 15315 RVA: 0x000E7E72 File Offset: 0x000E6072
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003BD4 RID: 15316 RVA: 0x000E7E7C File Offset: 0x000E607C
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06003BD5 RID: 15317 RVA: 0x000E7E94 File Offset: 0x000E6094
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06003BD6 RID: 15318 RVA: 0x000E7EAC File Offset: 0x000E60AC
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06003BD7 RID: 15319 RVA: 0x000E7EC4 File Offset: 0x000E60C4
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06003BD8 RID: 15320 RVA: 0x000E7EDC File Offset: 0x000E60DC
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06003BD9 RID: 15321 RVA: 0x000E7EF4 File Offset: 0x000E60F4
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06003BDA RID: 15322 RVA: 0x000E7F0B File Offset: 0x000E610B
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06003BDB RID: 15323 RVA: 0x000E7F13 File Offset: 0x000E6113
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06003BDC RID: 15324 RVA: 0x000E7F1B File Offset: 0x000E611B
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06003BDD RID: 15325 RVA: 0x000E7F24 File Offset: 0x000E6124
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06003BDE RID: 15326 RVA: 0x000E7F3C File Offset: 0x000E613C
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06003BDF RID: 15327 RVA: 0x000E7F54 File Offset: 0x000E6154
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06003BE0 RID: 15328 RVA: 0x000E7F6C File Offset: 0x000E616C
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06003BE1 RID: 15329 RVA: 0x000E7F83 File Offset: 0x000E6183
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06003BE2 RID: 15330 RVA: 0x000E7F90 File Offset: 0x000E6190
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06003BE3 RID: 15331 RVA: 0x000E7FA8 File Offset: 0x000E61A8
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06003BE4 RID: 15332 RVA: 0x000E7FC0 File Offset: 0x000E61C0
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06003BE5 RID: 15333 RVA: 0x000E7FD8 File Offset: 0x000E61D8
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06003BE6 RID: 15334 RVA: 0x000E7FF0 File Offset: 0x000E61F0
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06003BE7 RID: 15335 RVA: 0x000E8008 File Offset: 0x000E6208
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06003BE8 RID: 15336 RVA: 0x000E8014 File Offset: 0x000E6214
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06003BE9 RID: 15337 RVA: 0x000E802B File Offset: 0x000E622B
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06003BEA RID: 15338 RVA: 0x000E8034 File Offset: 0x000E6234
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06003BEB RID: 15339 RVA: 0x000E8040 File Offset: 0x000E6240
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06003BEC RID: 15340 RVA: 0x000E8057 File Offset: 0x000E6257
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06003BED RID: 15341 RVA: 0x000E805F File Offset: 0x000E625F
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06003BEE RID: 15342 RVA: 0x000E8067 File Offset: 0x000E6267
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06003BEF RID: 15343 RVA: 0x000E8070 File Offset: 0x000E6270
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06003BF0 RID: 15344 RVA: 0x000E8087 File Offset: 0x000E6287
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06003BF1 RID: 15345 RVA: 0x000E8090 File Offset: 0x000E6290
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06003BF2 RID: 15346 RVA: 0x000E80A7 File Offset: 0x000E62A7
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06003BF3 RID: 15347 RVA: 0x000E80B0 File Offset: 0x000E62B0
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06003BF4 RID: 15348 RVA: 0x000E80C8 File Offset: 0x000E62C8
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06003BF5 RID: 15349 RVA: 0x000E80E0 File Offset: 0x000E62E0
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020001F9 RID: 505
		public struct Columns
		{
			// Token: 0x04000A8F RID: 2703
			public static string IdThuockho = "id_thuockho";

			// Token: 0x04000A90 RID: 2704
			public static string IdKho = "id_kho";

			// Token: 0x04000A91 RID: 2705
			public static string IdThuoc = "id_thuoc";

			// Token: 0x04000A92 RID: 2706
			public static string NgayHethan = "ngay_hethan";

			// Token: 0x04000A93 RID: 2707
			public static string GiaNhap = "gia_nhap";

			// Token: 0x04000A94 RID: 2708
			public static string GiaBan = "gia_ban";

			// Token: 0x04000A95 RID: 2709
			public static string SoLuong = "so_luong";

			// Token: 0x04000A96 RID: 2710
			public static string Vat = "vat";

			// Token: 0x04000A97 RID: 2711
			public static string SoLo = "so_lo";

			// Token: 0x04000A98 RID: 2712
			public static string MaNhacungcap = "ma_nhacungcap";

			// Token: 0x04000A99 RID: 2713
			public static string SttBan = "stt_ban";

			// Token: 0x04000A9A RID: 2714
			public static string IdChuyen = "id_chuyen";

			// Token: 0x04000A9B RID: 2715
			public static string NgayNhap = "ngay_nhap";

			// Token: 0x04000A9C RID: 2716
			public static string GiaBhyt = "gia_bhyt";

			// Token: 0x04000A9D RID: 2717
			public static string PhuthuDungtuyen = "phuthu_dungtuyen";

			// Token: 0x04000A9E RID: 2718
			public static string PhuthuTraituyen = "phuthu_traituyen";

			// Token: 0x04000A9F RID: 2719
			public static string ChophepKetutruc = "chophep_ketutruc";

			// Token: 0x04000AA0 RID: 2720
			public static string ChophepKedon = "chophep_kedon";

			// Token: 0x04000AA1 RID: 2721
			public static string KieuThuocvattu = "kieu_thuocvattu";

			// Token: 0x04000AA2 RID: 2722
			public static string SoDky = "so_dky";

			// Token: 0x04000AA3 RID: 2723
			public static string SoQdinhthau = "so_qdinhthau";
		}
	}
}
