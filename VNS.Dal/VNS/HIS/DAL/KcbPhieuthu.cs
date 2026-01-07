using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000D3 RID: 211
	[Serializable]
	public class KcbPhieuthu : ActiveRecord<KcbPhieuthu>, IActiveRecord, IRecordBase
	{
		// Token: 0x06001B8A RID: 7050 RVA: 0x00069258 File Offset: 0x00067458
		public KcbPhieuthu()
		{
			KcbPhieuthu.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06001B8B RID: 7051 RVA: 0x00069277 File Offset: 0x00067477
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06001B8C RID: 7052 RVA: 0x00069284 File Offset: 0x00067484
		public KcbPhieuthu(bool useDatabaseDefaults)
		{
			KcbPhieuthu.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06001B8D RID: 7053 RVA: 0x000692B6 File Offset: 0x000674B6
		public KcbPhieuthu(object keyID)
		{
			KcbPhieuthu.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06001B8E RID: 7054 RVA: 0x000692D6 File Offset: 0x000674D6
		public KcbPhieuthu(string columnName, object columnValue)
		{
			KcbPhieuthu.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06001B8F RID: 7055 RVA: 0x000692F7 File Offset: 0x000674F7
		protected static void SetSQLProps()
		{
			KcbPhieuthu.GetTableSchema();
		}

		// Token: 0x06001B90 RID: 7056 RVA: 0x00069300 File Offset: 0x00067500
		public static Query CreateQuery()
		{
			return new Query(KcbPhieuthu.Schema);
		}

		// Token: 0x17000AAC RID: 2732
		// (get) Token: 0x06001B91 RID: 7057 RVA: 0x0006931C File Offset: 0x0006751C
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<KcbPhieuthu>.BaseSchema == null)
				{
					KcbPhieuthu.SetSQLProps();
				}
				return RecordBase<KcbPhieuthu>.BaseSchema;
			}
		}

		// Token: 0x06001B92 RID: 7058 RVA: 0x00069348 File Offset: 0x00067548
		private static void GetTableSchema()
		{
			if (!RecordBase<KcbPhieuthu>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("kcb_phieuthu", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_phieuthu";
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
				tableColumn2.ColumnName = "ma_phieuthu";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 50;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "id_thanhtoan";
				tableColumn3.DataType = DbType.Int64;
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
				tableColumn4.ColumnName = "id_benhnhan";
				tableColumn4.DataType = DbType.Int64;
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
				tableColumn5.ColumnName = "ma_luotkham";
				tableColumn5.DataType = DbType.String;
				tableColumn5.MaxLength = 10;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = true;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "ngay_thuchien";
				tableColumn6.DataType = DbType.DateTime;
				tableColumn6.MaxLength = 0;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = false;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "nguoi_nop";
				tableColumn7.DataType = DbType.String;
				tableColumn7.MaxLength = 100;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = false;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "lydo_nop";
				tableColumn8.DataType = DbType.String;
				tableColumn8.MaxLength = 500;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = false;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "so_tien";
				tableColumn9.DataType = DbType.Currency;
				tableColumn9.MaxLength = 0;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = false;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "sotien_goc";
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
				tableColumn11.ColumnName = "ma_lydo_chietkhau";
				tableColumn11.DataType = DbType.String;
				tableColumn11.MaxLength = 20;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "tien_chietkhauchitiet";
				tableColumn12.DataType = DbType.Decimal;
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
				tableColumn13.ColumnName = "tien_chietkhau";
				tableColumn13.DataType = DbType.Decimal;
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
				tableColumn14.ColumnName = "tien_chietkhauhoadon";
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
				tableColumn15.ColumnName = "soluong_chungtugoc";
				tableColumn15.DataType = DbType.Int16;
				tableColumn15.MaxLength = 0;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = true;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				tableColumn15.DefaultSetting = "((1))";
				tableColumn15.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn15);
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "taikhoan_no";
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
				tableColumn17.ColumnName = "taikhoan_co";
				tableColumn17.DataType = DbType.String;
				tableColumn17.MaxLength = 10;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = true;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				tableColumn17.DefaultSetting = "";
				tableColumn17.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "loai_phieuthu";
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
				tableColumn19.ColumnName = "id_nhanvien";
				tableColumn19.DataType = DbType.Int16;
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
				tableColumn20.ColumnName = "id_khoa_thuchien";
				tableColumn20.DataType = DbType.Int16;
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
				tableColumn21.ColumnName = "noi_tru";
				tableColumn21.DataType = DbType.Byte;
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
				tableColumn22.ColumnName = "noi_dung";
				tableColumn22.DataType = DbType.String;
				tableColumn22.MaxLength = 1000;
				tableColumn22.AutoIncrement = false;
				tableColumn22.IsNullable = true;
				tableColumn22.IsPrimaryKey = false;
				tableColumn22.IsForeignKey = false;
				tableColumn22.IsReadOnly = false;
				tableColumn22.DefaultSetting = "";
				tableColumn22.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn22);
				TableSchema.TableColumn tableColumn23 = new TableSchema.TableColumn(table);
				tableColumn23.ColumnName = "nguoi_tao";
				tableColumn23.DataType = DbType.String;
				tableColumn23.MaxLength = 50;
				tableColumn23.AutoIncrement = false;
				tableColumn23.IsNullable = false;
				tableColumn23.IsPrimaryKey = false;
				tableColumn23.IsForeignKey = false;
				tableColumn23.IsReadOnly = false;
				tableColumn23.DefaultSetting = "";
				tableColumn23.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn23);
				TableSchema.TableColumn tableColumn24 = new TableSchema.TableColumn(table);
				tableColumn24.ColumnName = "ngay_tao";
				tableColumn24.DataType = DbType.DateTime;
				tableColumn24.MaxLength = 0;
				tableColumn24.AutoIncrement = false;
				tableColumn24.IsNullable = false;
				tableColumn24.IsPrimaryKey = false;
				tableColumn24.IsForeignKey = false;
				tableColumn24.IsReadOnly = false;
				tableColumn24.DefaultSetting = "";
				tableColumn24.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn24);
				TableSchema.TableColumn tableColumn25 = new TableSchema.TableColumn(table);
				tableColumn25.ColumnName = "nguoi_sua";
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
				tableColumn26.ColumnName = "ngay_sua";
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
				RecordBase<KcbPhieuthu>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("kcb_phieuthu", table);
			}
		}

		// Token: 0x17000AAD RID: 2733
		// (get) Token: 0x06001B93 RID: 7059 RVA: 0x0006A04C File Offset: 0x0006824C
		// (set) Token: 0x06001B94 RID: 7060 RVA: 0x0006A069 File Offset: 0x00068269
		[Bindable(true)]
		[XmlAttribute("IdPhieuthu")]
		public long IdPhieuthu
		{
			get
			{
				return base.GetColumnValue<long>(KcbPhieuthu.Columns.IdPhieuthu);
			}
			set
			{
				base.SetColumnValue(KcbPhieuthu.Columns.IdPhieuthu, value);
			}
		}

		// Token: 0x17000AAE RID: 2734
		// (get) Token: 0x06001B95 RID: 7061 RVA: 0x0006A080 File Offset: 0x00068280
		// (set) Token: 0x06001B96 RID: 7062 RVA: 0x0006A09D File Offset: 0x0006829D
		[Bindable(true)]
		[XmlAttribute("MaPhieuthu")]
		public string MaPhieuthu
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuthu.Columns.MaPhieuthu);
			}
			set
			{
				base.SetColumnValue(KcbPhieuthu.Columns.MaPhieuthu, value);
			}
		}

		// Token: 0x17000AAF RID: 2735
		// (get) Token: 0x06001B97 RID: 7063 RVA: 0x0006A0B0 File Offset: 0x000682B0
		// (set) Token: 0x06001B98 RID: 7064 RVA: 0x0006A0CD File Offset: 0x000682CD
		[XmlAttribute("IdThanhtoan")]
		[Bindable(true)]
		public long IdThanhtoan
		{
			get
			{
				return base.GetColumnValue<long>(KcbPhieuthu.Columns.IdThanhtoan);
			}
			set
			{
				base.SetColumnValue(KcbPhieuthu.Columns.IdThanhtoan, value);
			}
		}

		// Token: 0x17000AB0 RID: 2736
		// (get) Token: 0x06001B99 RID: 7065 RVA: 0x0006A0E4 File Offset: 0x000682E4
		// (set) Token: 0x06001B9A RID: 7066 RVA: 0x0006A101 File Offset: 0x00068301
		[Bindable(true)]
		[XmlAttribute("IdBenhnhan")]
		public long? IdBenhnhan
		{
			get
			{
				return base.GetColumnValue<long?>(KcbPhieuthu.Columns.IdBenhnhan);
			}
			set
			{
				base.SetColumnValue(KcbPhieuthu.Columns.IdBenhnhan, value);
			}
		}

		// Token: 0x17000AB1 RID: 2737
		// (get) Token: 0x06001B9B RID: 7067 RVA: 0x0006A118 File Offset: 0x00068318
		// (set) Token: 0x06001B9C RID: 7068 RVA: 0x0006A135 File Offset: 0x00068335
		[Bindable(true)]
		[XmlAttribute("MaLuotkham")]
		public string MaLuotkham
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuthu.Columns.MaLuotkham);
			}
			set
			{
				base.SetColumnValue(KcbPhieuthu.Columns.MaLuotkham, value);
			}
		}

		// Token: 0x17000AB2 RID: 2738
		// (get) Token: 0x06001B9D RID: 7069 RVA: 0x0006A148 File Offset: 0x00068348
		// (set) Token: 0x06001B9E RID: 7070 RVA: 0x0006A165 File Offset: 0x00068365
		[XmlAttribute("NgayThuchien")]
		[Bindable(true)]
		public DateTime NgayThuchien
		{
			get
			{
				return base.GetColumnValue<DateTime>(KcbPhieuthu.Columns.NgayThuchien);
			}
			set
			{
				base.SetColumnValue(KcbPhieuthu.Columns.NgayThuchien, value);
			}
		}

		// Token: 0x17000AB3 RID: 2739
		// (get) Token: 0x06001B9F RID: 7071 RVA: 0x0006A17C File Offset: 0x0006837C
		// (set) Token: 0x06001BA0 RID: 7072 RVA: 0x0006A199 File Offset: 0x00068399
		[XmlAttribute("NguoiNop")]
		[Bindable(true)]
		public string NguoiNop
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuthu.Columns.NguoiNop);
			}
			set
			{
				base.SetColumnValue(KcbPhieuthu.Columns.NguoiNop, value);
			}
		}

		// Token: 0x17000AB4 RID: 2740
		// (get) Token: 0x06001BA1 RID: 7073 RVA: 0x0006A1AC File Offset: 0x000683AC
		// (set) Token: 0x06001BA2 RID: 7074 RVA: 0x0006A1C9 File Offset: 0x000683C9
		[Bindable(true)]
		[XmlAttribute("LydoNop")]
		public string LydoNop
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuthu.Columns.LydoNop);
			}
			set
			{
				base.SetColumnValue(KcbPhieuthu.Columns.LydoNop, value);
			}
		}

		// Token: 0x17000AB5 RID: 2741
		// (get) Token: 0x06001BA3 RID: 7075 RVA: 0x0006A1DC File Offset: 0x000683DC
		// (set) Token: 0x06001BA4 RID: 7076 RVA: 0x0006A1F9 File Offset: 0x000683F9
		[Bindable(true)]
		[XmlAttribute("SoTien")]
		public decimal SoTien
		{
			get
			{
				return base.GetColumnValue<decimal>(KcbPhieuthu.Columns.SoTien);
			}
			set
			{
				base.SetColumnValue(KcbPhieuthu.Columns.SoTien, value);
			}
		}

		// Token: 0x17000AB6 RID: 2742
		// (get) Token: 0x06001BA5 RID: 7077 RVA: 0x0006A210 File Offset: 0x00068410
		// (set) Token: 0x06001BA6 RID: 7078 RVA: 0x0006A22D File Offset: 0x0006842D
		[XmlAttribute("SotienGoc")]
		[Bindable(true)]
		public decimal? SotienGoc
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbPhieuthu.Columns.SotienGoc);
			}
			set
			{
				base.SetColumnValue(KcbPhieuthu.Columns.SotienGoc, value);
			}
		}

		// Token: 0x17000AB7 RID: 2743
		// (get) Token: 0x06001BA7 RID: 7079 RVA: 0x0006A244 File Offset: 0x00068444
		// (set) Token: 0x06001BA8 RID: 7080 RVA: 0x0006A261 File Offset: 0x00068461
		[Bindable(true)]
		[XmlAttribute("MaLydoChietkhau")]
		public string MaLydoChietkhau
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuthu.Columns.MaLydoChietkhau);
			}
			set
			{
				base.SetColumnValue(KcbPhieuthu.Columns.MaLydoChietkhau, value);
			}
		}

		// Token: 0x17000AB8 RID: 2744
		// (get) Token: 0x06001BA9 RID: 7081 RVA: 0x0006A274 File Offset: 0x00068474
		// (set) Token: 0x06001BAA RID: 7082 RVA: 0x0006A291 File Offset: 0x00068491
		[Bindable(true)]
		[XmlAttribute("TienChietkhauchitiet")]
		public decimal? TienChietkhauchitiet
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbPhieuthu.Columns.TienChietkhauchitiet);
			}
			set
			{
				base.SetColumnValue(KcbPhieuthu.Columns.TienChietkhauchitiet, value);
			}
		}

		// Token: 0x17000AB9 RID: 2745
		// (get) Token: 0x06001BAB RID: 7083 RVA: 0x0006A2A8 File Offset: 0x000684A8
		// (set) Token: 0x06001BAC RID: 7084 RVA: 0x0006A2C5 File Offset: 0x000684C5
		[Bindable(true)]
		[XmlAttribute("TienChietkhau")]
		public decimal? TienChietkhau
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbPhieuthu.Columns.TienChietkhau);
			}
			set
			{
				base.SetColumnValue(KcbPhieuthu.Columns.TienChietkhau, value);
			}
		}

		// Token: 0x17000ABA RID: 2746
		// (get) Token: 0x06001BAD RID: 7085 RVA: 0x0006A2DC File Offset: 0x000684DC
		// (set) Token: 0x06001BAE RID: 7086 RVA: 0x0006A2F9 File Offset: 0x000684F9
		[Bindable(true)]
		[XmlAttribute("TienChietkhauhoadon")]
		public decimal? TienChietkhauhoadon
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbPhieuthu.Columns.TienChietkhauhoadon);
			}
			set
			{
				base.SetColumnValue(KcbPhieuthu.Columns.TienChietkhauhoadon, value);
			}
		}

		// Token: 0x17000ABB RID: 2747
		// (get) Token: 0x06001BAF RID: 7087 RVA: 0x0006A310 File Offset: 0x00068510
		// (set) Token: 0x06001BB0 RID: 7088 RVA: 0x0006A32D File Offset: 0x0006852D
		[Bindable(true)]
		[XmlAttribute("SoluongChungtugoc")]
		public short? SoluongChungtugoc
		{
			get
			{
				return base.GetColumnValue<short?>(KcbPhieuthu.Columns.SoluongChungtugoc);
			}
			set
			{
				base.SetColumnValue(KcbPhieuthu.Columns.SoluongChungtugoc, value);
			}
		}

		// Token: 0x17000ABC RID: 2748
		// (get) Token: 0x06001BB1 RID: 7089 RVA: 0x0006A344 File Offset: 0x00068544
		// (set) Token: 0x06001BB2 RID: 7090 RVA: 0x0006A361 File Offset: 0x00068561
		[XmlAttribute("TaikhoanNo")]
		[Bindable(true)]
		public string TaikhoanNo
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuthu.Columns.TaikhoanNo);
			}
			set
			{
				base.SetColumnValue(KcbPhieuthu.Columns.TaikhoanNo, value);
			}
		}

		// Token: 0x17000ABD RID: 2749
		// (get) Token: 0x06001BB3 RID: 7091 RVA: 0x0006A374 File Offset: 0x00068574
		// (set) Token: 0x06001BB4 RID: 7092 RVA: 0x0006A391 File Offset: 0x00068591
		[Bindable(true)]
		[XmlAttribute("TaikhoanCo")]
		public string TaikhoanCo
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuthu.Columns.TaikhoanCo);
			}
			set
			{
				base.SetColumnValue(KcbPhieuthu.Columns.TaikhoanCo, value);
			}
		}

		// Token: 0x17000ABE RID: 2750
		// (get) Token: 0x06001BB5 RID: 7093 RVA: 0x0006A3A4 File Offset: 0x000685A4
		// (set) Token: 0x06001BB6 RID: 7094 RVA: 0x0006A3C1 File Offset: 0x000685C1
		[XmlAttribute("LoaiPhieuthu")]
		[Bindable(true)]
		public byte? LoaiPhieuthu
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbPhieuthu.Columns.LoaiPhieuthu);
			}
			set
			{
				base.SetColumnValue(KcbPhieuthu.Columns.LoaiPhieuthu, value);
			}
		}

		// Token: 0x17000ABF RID: 2751
		// (get) Token: 0x06001BB7 RID: 7095 RVA: 0x0006A3D8 File Offset: 0x000685D8
		// (set) Token: 0x06001BB8 RID: 7096 RVA: 0x0006A3F5 File Offset: 0x000685F5
		[XmlAttribute("IdNhanvien")]
		[Bindable(true)]
		public short? IdNhanvien
		{
			get
			{
				return base.GetColumnValue<short?>(KcbPhieuthu.Columns.IdNhanvien);
			}
			set
			{
				base.SetColumnValue(KcbPhieuthu.Columns.IdNhanvien, value);
			}
		}

		// Token: 0x17000AC0 RID: 2752
		// (get) Token: 0x06001BB9 RID: 7097 RVA: 0x0006A40C File Offset: 0x0006860C
		// (set) Token: 0x06001BBA RID: 7098 RVA: 0x0006A429 File Offset: 0x00068629
		[XmlAttribute("IdKhoaThuchien")]
		[Bindable(true)]
		public short? IdKhoaThuchien
		{
			get
			{
				return base.GetColumnValue<short?>(KcbPhieuthu.Columns.IdKhoaThuchien);
			}
			set
			{
				base.SetColumnValue(KcbPhieuthu.Columns.IdKhoaThuchien, value);
			}
		}

		// Token: 0x17000AC1 RID: 2753
		// (get) Token: 0x06001BBB RID: 7099 RVA: 0x0006A440 File Offset: 0x00068640
		// (set) Token: 0x06001BBC RID: 7100 RVA: 0x0006A45D File Offset: 0x0006865D
		[XmlAttribute("NoiTru")]
		[Bindable(true)]
		public byte? NoiTru
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbPhieuthu.Columns.NoiTru);
			}
			set
			{
				base.SetColumnValue(KcbPhieuthu.Columns.NoiTru, value);
			}
		}

		// Token: 0x17000AC2 RID: 2754
		// (get) Token: 0x06001BBD RID: 7101 RVA: 0x0006A474 File Offset: 0x00068674
		// (set) Token: 0x06001BBE RID: 7102 RVA: 0x0006A491 File Offset: 0x00068691
		[Bindable(true)]
		[XmlAttribute("NoiDung")]
		public string NoiDung
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuthu.Columns.NoiDung);
			}
			set
			{
				base.SetColumnValue(KcbPhieuthu.Columns.NoiDung, value);
			}
		}

		// Token: 0x17000AC3 RID: 2755
		// (get) Token: 0x06001BBF RID: 7103 RVA: 0x0006A4A4 File Offset: 0x000686A4
		// (set) Token: 0x06001BC0 RID: 7104 RVA: 0x0006A4C1 File Offset: 0x000686C1
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuthu.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(KcbPhieuthu.Columns.NguoiTao, value);
			}
		}

		// Token: 0x17000AC4 RID: 2756
		// (get) Token: 0x06001BC1 RID: 7105 RVA: 0x0006A4D4 File Offset: 0x000686D4
		// (set) Token: 0x06001BC2 RID: 7106 RVA: 0x0006A4F1 File Offset: 0x000686F1
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
		public DateTime NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime>(KcbPhieuthu.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(KcbPhieuthu.Columns.NgayTao, value);
			}
		}

		// Token: 0x17000AC5 RID: 2757
		// (get) Token: 0x06001BC3 RID: 7107 RVA: 0x0006A508 File Offset: 0x00068708
		// (set) Token: 0x06001BC4 RID: 7108 RVA: 0x0006A525 File Offset: 0x00068725
		[XmlAttribute("NguoiSua")]
		[Bindable(true)]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuthu.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(KcbPhieuthu.Columns.NguoiSua, value);
			}
		}

		// Token: 0x17000AC6 RID: 2758
		// (get) Token: 0x06001BC5 RID: 7109 RVA: 0x0006A538 File Offset: 0x00068738
		// (set) Token: 0x06001BC6 RID: 7110 RVA: 0x0006A555 File Offset: 0x00068755
		[XmlAttribute("NgaySua")]
		[Bindable(true)]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbPhieuthu.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(KcbPhieuthu.Columns.NgaySua, value);
			}
		}

		// Token: 0x06001BC7 RID: 7111 RVA: 0x0006A56C File Offset: 0x0006876C
		public static void Insert(string varMaPhieuthu, long varIdThanhtoan, long? varIdBenhnhan, string varMaLuotkham, DateTime varNgayThuchien, string varNguoiNop, string varLydoNop, decimal varSoTien, decimal? varSotienGoc, string varMaLydoChietkhau, decimal? varTienChietkhauchitiet, decimal? varTienChietkhau, decimal? varTienChietkhauhoadon, short? varSoluongChungtugoc, string varTaikhoanNo, string varTaikhoanCo, byte? varLoaiPhieuthu, short? varIdNhanvien, short? varIdKhoaThuchien, byte? varNoiTru, string varNoiDung, string varNguoiTao, DateTime varNgayTao, string varNguoiSua, DateTime? varNgaySua)
		{
			KcbPhieuthu kcbPhieuthu = new KcbPhieuthu();
			kcbPhieuthu.MaPhieuthu = varMaPhieuthu;
			kcbPhieuthu.IdThanhtoan = varIdThanhtoan;
			kcbPhieuthu.IdBenhnhan = varIdBenhnhan;
			kcbPhieuthu.MaLuotkham = varMaLuotkham;
			kcbPhieuthu.NgayThuchien = varNgayThuchien;
			kcbPhieuthu.NguoiNop = varNguoiNop;
			kcbPhieuthu.LydoNop = varLydoNop;
			kcbPhieuthu.SoTien = varSoTien;
			kcbPhieuthu.SotienGoc = varSotienGoc;
			kcbPhieuthu.MaLydoChietkhau = varMaLydoChietkhau;
			kcbPhieuthu.TienChietkhauchitiet = varTienChietkhauchitiet;
			kcbPhieuthu.TienChietkhau = varTienChietkhau;
			kcbPhieuthu.TienChietkhauhoadon = varTienChietkhauhoadon;
			kcbPhieuthu.SoluongChungtugoc = varSoluongChungtugoc;
			kcbPhieuthu.TaikhoanNo = varTaikhoanNo;
			kcbPhieuthu.TaikhoanCo = varTaikhoanCo;
			kcbPhieuthu.LoaiPhieuthu = varLoaiPhieuthu;
			kcbPhieuthu.IdNhanvien = varIdNhanvien;
			kcbPhieuthu.IdKhoaThuchien = varIdKhoaThuchien;
			kcbPhieuthu.NoiTru = varNoiTru;
			kcbPhieuthu.NoiDung = varNoiDung;
			kcbPhieuthu.NguoiTao = varNguoiTao;
			kcbPhieuthu.NgayTao = varNgayTao;
			kcbPhieuthu.NguoiSua = varNguoiSua;
			kcbPhieuthu.NgaySua = varNgaySua;
			if (HttpContext.Current != null)
			{
				kcbPhieuthu.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbPhieuthu.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06001BC8 RID: 7112 RVA: 0x0006A69C File Offset: 0x0006889C
		public static void Update(long varIdPhieuthu, string varMaPhieuthu, long varIdThanhtoan, long? varIdBenhnhan, string varMaLuotkham, DateTime varNgayThuchien, string varNguoiNop, string varLydoNop, decimal varSoTien, decimal? varSotienGoc, string varMaLydoChietkhau, decimal? varTienChietkhauchitiet, decimal? varTienChietkhau, decimal? varTienChietkhauhoadon, short? varSoluongChungtugoc, string varTaikhoanNo, string varTaikhoanCo, byte? varLoaiPhieuthu, short? varIdNhanvien, short? varIdKhoaThuchien, byte? varNoiTru, string varNoiDung, string varNguoiTao, DateTime varNgayTao, string varNguoiSua, DateTime? varNgaySua)
		{
			KcbPhieuthu kcbPhieuthu = new KcbPhieuthu();
			kcbPhieuthu.IdPhieuthu = varIdPhieuthu;
			kcbPhieuthu.MaPhieuthu = varMaPhieuthu;
			kcbPhieuthu.IdThanhtoan = varIdThanhtoan;
			kcbPhieuthu.IdBenhnhan = varIdBenhnhan;
			kcbPhieuthu.MaLuotkham = varMaLuotkham;
			kcbPhieuthu.NgayThuchien = varNgayThuchien;
			kcbPhieuthu.NguoiNop = varNguoiNop;
			kcbPhieuthu.LydoNop = varLydoNop;
			kcbPhieuthu.SoTien = varSoTien;
			kcbPhieuthu.SotienGoc = varSotienGoc;
			kcbPhieuthu.MaLydoChietkhau = varMaLydoChietkhau;
			kcbPhieuthu.TienChietkhauchitiet = varTienChietkhauchitiet;
			kcbPhieuthu.TienChietkhau = varTienChietkhau;
			kcbPhieuthu.TienChietkhauhoadon = varTienChietkhauhoadon;
			kcbPhieuthu.SoluongChungtugoc = varSoluongChungtugoc;
			kcbPhieuthu.TaikhoanNo = varTaikhoanNo;
			kcbPhieuthu.TaikhoanCo = varTaikhoanCo;
			kcbPhieuthu.LoaiPhieuthu = varLoaiPhieuthu;
			kcbPhieuthu.IdNhanvien = varIdNhanvien;
			kcbPhieuthu.IdKhoaThuchien = varIdKhoaThuchien;
			kcbPhieuthu.NoiTru = varNoiTru;
			kcbPhieuthu.NoiDung = varNoiDung;
			kcbPhieuthu.NguoiTao = varNguoiTao;
			kcbPhieuthu.NgayTao = varNgayTao;
			kcbPhieuthu.NguoiSua = varNguoiSua;
			kcbPhieuthu.NgaySua = varNgaySua;
			kcbPhieuthu.IsNew = false;
			if (HttpContext.Current != null)
			{
				kcbPhieuthu.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbPhieuthu.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000AC7 RID: 2759
		// (get) Token: 0x06001BC9 RID: 7113 RVA: 0x0006A7E0 File Offset: 0x000689E0
		public static TableSchema.TableColumn IdPhieuthuColumn
		{
			get
			{
				return KcbPhieuthu.Schema.Columns[0];
			}
		}

		// Token: 0x17000AC8 RID: 2760
		// (get) Token: 0x06001BCA RID: 7114 RVA: 0x0006A804 File Offset: 0x00068A04
		public static TableSchema.TableColumn MaPhieuthuColumn
		{
			get
			{
				return KcbPhieuthu.Schema.Columns[1];
			}
		}

		// Token: 0x17000AC9 RID: 2761
		// (get) Token: 0x06001BCB RID: 7115 RVA: 0x0006A828 File Offset: 0x00068A28
		public static TableSchema.TableColumn IdThanhtoanColumn
		{
			get
			{
				return KcbPhieuthu.Schema.Columns[2];
			}
		}

		// Token: 0x17000ACA RID: 2762
		// (get) Token: 0x06001BCC RID: 7116 RVA: 0x0006A84C File Offset: 0x00068A4C
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return KcbPhieuthu.Schema.Columns[3];
			}
		}

		// Token: 0x17000ACB RID: 2763
		// (get) Token: 0x06001BCD RID: 7117 RVA: 0x0006A870 File Offset: 0x00068A70
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return KcbPhieuthu.Schema.Columns[4];
			}
		}

		// Token: 0x17000ACC RID: 2764
		// (get) Token: 0x06001BCE RID: 7118 RVA: 0x0006A894 File Offset: 0x00068A94
		public static TableSchema.TableColumn NgayThuchienColumn
		{
			get
			{
				return KcbPhieuthu.Schema.Columns[5];
			}
		}

		// Token: 0x17000ACD RID: 2765
		// (get) Token: 0x06001BCF RID: 7119 RVA: 0x0006A8B8 File Offset: 0x00068AB8
		public static TableSchema.TableColumn NguoiNopColumn
		{
			get
			{
				return KcbPhieuthu.Schema.Columns[6];
			}
		}

		// Token: 0x17000ACE RID: 2766
		// (get) Token: 0x06001BD0 RID: 7120 RVA: 0x0006A8DC File Offset: 0x00068ADC
		public static TableSchema.TableColumn LydoNopColumn
		{
			get
			{
				return KcbPhieuthu.Schema.Columns[7];
			}
		}

		// Token: 0x17000ACF RID: 2767
		// (get) Token: 0x06001BD1 RID: 7121 RVA: 0x0006A900 File Offset: 0x00068B00
		public static TableSchema.TableColumn SoTienColumn
		{
			get
			{
				return KcbPhieuthu.Schema.Columns[8];
			}
		}

		// Token: 0x17000AD0 RID: 2768
		// (get) Token: 0x06001BD2 RID: 7122 RVA: 0x0006A924 File Offset: 0x00068B24
		public static TableSchema.TableColumn SotienGocColumn
		{
			get
			{
				return KcbPhieuthu.Schema.Columns[9];
			}
		}

		// Token: 0x17000AD1 RID: 2769
		// (get) Token: 0x06001BD3 RID: 7123 RVA: 0x0006A948 File Offset: 0x00068B48
		public static TableSchema.TableColumn MaLydoChietkhauColumn
		{
			get
			{
				return KcbPhieuthu.Schema.Columns[10];
			}
		}

		// Token: 0x17000AD2 RID: 2770
		// (get) Token: 0x06001BD4 RID: 7124 RVA: 0x0006A96C File Offset: 0x00068B6C
		public static TableSchema.TableColumn TienChietkhauchitietColumn
		{
			get
			{
				return KcbPhieuthu.Schema.Columns[11];
			}
		}

		// Token: 0x17000AD3 RID: 2771
		// (get) Token: 0x06001BD5 RID: 7125 RVA: 0x0006A990 File Offset: 0x00068B90
		public static TableSchema.TableColumn TienChietkhauColumn
		{
			get
			{
				return KcbPhieuthu.Schema.Columns[12];
			}
		}

		// Token: 0x17000AD4 RID: 2772
		// (get) Token: 0x06001BD6 RID: 7126 RVA: 0x0006A9B4 File Offset: 0x00068BB4
		public static TableSchema.TableColumn TienChietkhauhoadonColumn
		{
			get
			{
				return KcbPhieuthu.Schema.Columns[13];
			}
		}

		// Token: 0x17000AD5 RID: 2773
		// (get) Token: 0x06001BD7 RID: 7127 RVA: 0x0006A9D8 File Offset: 0x00068BD8
		public static TableSchema.TableColumn SoluongChungtugocColumn
		{
			get
			{
				return KcbPhieuthu.Schema.Columns[14];
			}
		}

		// Token: 0x17000AD6 RID: 2774
		// (get) Token: 0x06001BD8 RID: 7128 RVA: 0x0006A9FC File Offset: 0x00068BFC
		public static TableSchema.TableColumn TaikhoanNoColumn
		{
			get
			{
				return KcbPhieuthu.Schema.Columns[15];
			}
		}

		// Token: 0x17000AD7 RID: 2775
		// (get) Token: 0x06001BD9 RID: 7129 RVA: 0x0006AA20 File Offset: 0x00068C20
		public static TableSchema.TableColumn TaikhoanCoColumn
		{
			get
			{
				return KcbPhieuthu.Schema.Columns[16];
			}
		}

		// Token: 0x17000AD8 RID: 2776
		// (get) Token: 0x06001BDA RID: 7130 RVA: 0x0006AA44 File Offset: 0x00068C44
		public static TableSchema.TableColumn LoaiPhieuthuColumn
		{
			get
			{
				return KcbPhieuthu.Schema.Columns[17];
			}
		}

		// Token: 0x17000AD9 RID: 2777
		// (get) Token: 0x06001BDB RID: 7131 RVA: 0x0006AA68 File Offset: 0x00068C68
		public static TableSchema.TableColumn IdNhanvienColumn
		{
			get
			{
				return KcbPhieuthu.Schema.Columns[18];
			}
		}

		// Token: 0x17000ADA RID: 2778
		// (get) Token: 0x06001BDC RID: 7132 RVA: 0x0006AA8C File Offset: 0x00068C8C
		public static TableSchema.TableColumn IdKhoaThuchienColumn
		{
			get
			{
				return KcbPhieuthu.Schema.Columns[19];
			}
		}

		// Token: 0x17000ADB RID: 2779
		// (get) Token: 0x06001BDD RID: 7133 RVA: 0x0006AAB0 File Offset: 0x00068CB0
		public static TableSchema.TableColumn NoiTruColumn
		{
			get
			{
				return KcbPhieuthu.Schema.Columns[20];
			}
		}

		// Token: 0x17000ADC RID: 2780
		// (get) Token: 0x06001BDE RID: 7134 RVA: 0x0006AAD4 File Offset: 0x00068CD4
		public static TableSchema.TableColumn NoiDungColumn
		{
			get
			{
				return KcbPhieuthu.Schema.Columns[21];
			}
		}

		// Token: 0x17000ADD RID: 2781
		// (get) Token: 0x06001BDF RID: 7135 RVA: 0x0006AAF8 File Offset: 0x00068CF8
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return KcbPhieuthu.Schema.Columns[22];
			}
		}

		// Token: 0x17000ADE RID: 2782
		// (get) Token: 0x06001BE0 RID: 7136 RVA: 0x0006AB1C File Offset: 0x00068D1C
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return KcbPhieuthu.Schema.Columns[23];
			}
		}

		// Token: 0x17000ADF RID: 2783
		// (get) Token: 0x06001BE1 RID: 7137 RVA: 0x0006AB40 File Offset: 0x00068D40
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return KcbPhieuthu.Schema.Columns[24];
			}
		}

		// Token: 0x17000AE0 RID: 2784
		// (get) Token: 0x06001BE2 RID: 7138 RVA: 0x0006AB64 File Offset: 0x00068D64
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return KcbPhieuthu.Schema.Columns[25];
			}
		}

		// Token: 0x06001BE3 RID: 7139 RVA: 0x0006AB88 File Offset: 0x00068D88
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06001BE4 RID: 7140 RVA: 0x0006ABA0 File Offset: 0x00068DA0
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06001BE5 RID: 7141 RVA: 0x0006ABB8 File Offset: 0x00068DB8
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06001BE6 RID: 7142 RVA: 0x0006ABC0 File Offset: 0x00068DC0
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001BE7 RID: 7143 RVA: 0x0006ABC9 File Offset: 0x00068DC9
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001BE8 RID: 7144 RVA: 0x0006ABD2 File Offset: 0x00068DD2
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001BE9 RID: 7145 RVA: 0x0006ABDC File Offset: 0x00068DDC
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06001BEA RID: 7146 RVA: 0x0006ABF4 File Offset: 0x00068DF4
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06001BEB RID: 7147 RVA: 0x0006AC0C File Offset: 0x00068E0C
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06001BEC RID: 7148 RVA: 0x0006AC24 File Offset: 0x00068E24
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06001BED RID: 7149 RVA: 0x0006AC3C File Offset: 0x00068E3C
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06001BEE RID: 7150 RVA: 0x0006AC54 File Offset: 0x00068E54
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06001BEF RID: 7151 RVA: 0x0006AC6B File Offset: 0x00068E6B
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06001BF0 RID: 7152 RVA: 0x0006AC73 File Offset: 0x00068E73
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06001BF1 RID: 7153 RVA: 0x0006AC7B File Offset: 0x00068E7B
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06001BF2 RID: 7154 RVA: 0x0006AC84 File Offset: 0x00068E84
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06001BF3 RID: 7155 RVA: 0x0006AC9C File Offset: 0x00068E9C
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06001BF4 RID: 7156 RVA: 0x0006ACB4 File Offset: 0x00068EB4
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06001BF5 RID: 7157 RVA: 0x0006ACCC File Offset: 0x00068ECC
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06001BF6 RID: 7158 RVA: 0x0006ACE3 File Offset: 0x00068EE3
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06001BF7 RID: 7159 RVA: 0x0006ACF0 File Offset: 0x00068EF0
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06001BF8 RID: 7160 RVA: 0x0006AD08 File Offset: 0x00068F08
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06001BF9 RID: 7161 RVA: 0x0006AD20 File Offset: 0x00068F20
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06001BFA RID: 7162 RVA: 0x0006AD38 File Offset: 0x00068F38
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06001BFB RID: 7163 RVA: 0x0006AD50 File Offset: 0x00068F50
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06001BFC RID: 7164 RVA: 0x0006AD68 File Offset: 0x00068F68
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06001BFD RID: 7165 RVA: 0x0006AD74 File Offset: 0x00068F74
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06001BFE RID: 7166 RVA: 0x0006AD8B File Offset: 0x00068F8B
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06001BFF RID: 7167 RVA: 0x0006AD94 File Offset: 0x00068F94
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06001C00 RID: 7168 RVA: 0x0006ADA0 File Offset: 0x00068FA0
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06001C01 RID: 7169 RVA: 0x0006ADB7 File Offset: 0x00068FB7
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06001C02 RID: 7170 RVA: 0x0006ADBF File Offset: 0x00068FBF
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06001C03 RID: 7171 RVA: 0x0006ADC7 File Offset: 0x00068FC7
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06001C04 RID: 7172 RVA: 0x0006ADD0 File Offset: 0x00068FD0
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06001C05 RID: 7173 RVA: 0x0006ADE7 File Offset: 0x00068FE7
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06001C06 RID: 7174 RVA: 0x0006ADF0 File Offset: 0x00068FF0
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06001C07 RID: 7175 RVA: 0x0006AE07 File Offset: 0x00069007
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06001C08 RID: 7176 RVA: 0x0006AE10 File Offset: 0x00069010
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06001C09 RID: 7177 RVA: 0x0006AE28 File Offset: 0x00069028
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06001C0A RID: 7178 RVA: 0x0006AE40 File Offset: 0x00069040
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020000D4 RID: 212
		public struct Columns
		{
			// Token: 0x040005E9 RID: 1513
			public static string IdPhieuthu = "id_phieuthu";

			// Token: 0x040005EA RID: 1514
			public static string MaPhieuthu = "ma_phieuthu";

			// Token: 0x040005EB RID: 1515
			public static string IdThanhtoan = "id_thanhtoan";

			// Token: 0x040005EC RID: 1516
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x040005ED RID: 1517
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x040005EE RID: 1518
			public static string NgayThuchien = "ngay_thuchien";

			// Token: 0x040005EF RID: 1519
			public static string NguoiNop = "nguoi_nop";

			// Token: 0x040005F0 RID: 1520
			public static string LydoNop = "lydo_nop";

			// Token: 0x040005F1 RID: 1521
			public static string SoTien = "so_tien";

			// Token: 0x040005F2 RID: 1522
			public static string SotienGoc = "sotien_goc";

			// Token: 0x040005F3 RID: 1523
			public static string MaLydoChietkhau = "ma_lydo_chietkhau";

			// Token: 0x040005F4 RID: 1524
			public static string TienChietkhauchitiet = "tien_chietkhauchitiet";

			// Token: 0x040005F5 RID: 1525
			public static string TienChietkhau = "tien_chietkhau";

			// Token: 0x040005F6 RID: 1526
			public static string TienChietkhauhoadon = "tien_chietkhauhoadon";

			// Token: 0x040005F7 RID: 1527
			public static string SoluongChungtugoc = "soluong_chungtugoc";

			// Token: 0x040005F8 RID: 1528
			public static string TaikhoanNo = "taikhoan_no";

			// Token: 0x040005F9 RID: 1529
			public static string TaikhoanCo = "taikhoan_co";

			// Token: 0x040005FA RID: 1530
			public static string LoaiPhieuthu = "loai_phieuthu";

			// Token: 0x040005FB RID: 1531
			public static string IdNhanvien = "id_nhanvien";

			// Token: 0x040005FC RID: 1532
			public static string IdKhoaThuchien = "id_khoa_thuchien";

			// Token: 0x040005FD RID: 1533
			public static string NoiTru = "noi_tru";

			// Token: 0x040005FE RID: 1534
			public static string NoiDung = "noi_dung";

			// Token: 0x040005FF RID: 1535
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000600 RID: 1536
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000601 RID: 1537
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000602 RID: 1538
			public static string NgaySua = "ngay_sua";
		}
	}
}
