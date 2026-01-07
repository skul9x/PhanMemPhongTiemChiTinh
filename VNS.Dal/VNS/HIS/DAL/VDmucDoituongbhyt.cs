using System;
using System.ComponentModel;
using System.Data;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000217 RID: 535
	[Serializable]
	public class VDmucDoituongbhyt : ReadOnlyRecord<VDmucDoituongbhyt>, IReadOnlyRecord
	{
		// Token: 0x06003EF2 RID: 16114 RVA: 0x000F4406 File Offset: 0x000F2606
		protected static void SetSQLProps()
		{
			VDmucDoituongbhyt.GetTableSchema();
		}

		// Token: 0x170014B6 RID: 5302
		// (get) Token: 0x06003EF3 RID: 16115 RVA: 0x000F4410 File Offset: 0x000F2610
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<VDmucDoituongbhyt>.BaseSchema == null)
				{
					VDmucDoituongbhyt.SetSQLProps();
				}
				return RecordBase<VDmucDoituongbhyt>.BaseSchema;
			}
		}

		// Token: 0x06003EF4 RID: 16116 RVA: 0x000F4440 File Offset: 0x000F2640
		private static void GetTableSchema()
		{
			if (!RecordBase<VDmucDoituongbhyt>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("v_dmuc_doituongbhyt", TableType.View, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_doituongbhyt";
				tableColumn.DataType = DbType.Int16;
				tableColumn.MaxLength = 0;
				tableColumn.AutoIncrement = false;
				tableColumn.IsNullable = false;
				tableColumn.IsPrimaryKey = false;
				tableColumn.IsForeignKey = false;
				tableColumn.IsReadOnly = false;
				table.Columns.Add(tableColumn);
				TableSchema.TableColumn tableColumn2 = new TableSchema.TableColumn(table);
				tableColumn2.ColumnName = "ma_doituongbhyt";
				tableColumn2.DataType = DbType.AnsiString;
				tableColumn2.MaxLength = 50;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = true;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "ten_doituongbhyt";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 100;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = true;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "ma_nhombhyt";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 20;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = true;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "id_doituong_kcb";
				tableColumn5.DataType = DbType.Int16;
				tableColumn5.MaxLength = 0;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = true;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "phantram_bhyt";
				tableColumn6.DataType = DbType.Decimal;
				tableColumn6.MaxLength = 0;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = true;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "laygia_chung";
				tableColumn7.DataType = DbType.Byte;
				tableColumn7.MaxLength = 0;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "stt_hthi";
				tableColumn8.DataType = DbType.Int16;
				tableColumn8.MaxLength = 0;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = false;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "mota_them";
				tableColumn9.DataType = DbType.String;
				tableColumn9.MaxLength = 255;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "danhsach_quyenloi";
				tableColumn10.DataType = DbType.String;
				tableColumn10.MaxLength = 100;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "ten_nhombhyt";
				tableColumn11.DataType = DbType.String;
				tableColumn11.MaxLength = 255;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = false;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "ten_doituong_kcb";
				tableColumn12.DataType = DbType.String;
				tableColumn12.MaxLength = 100;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = true;
				tableColumn12.IsPrimaryKey = false;
				tableColumn12.IsForeignKey = false;
				tableColumn12.IsReadOnly = false;
				table.Columns.Add(tableColumn12);
				TableSchema.TableColumn tableColumn13 = new TableSchema.TableColumn(table);
				tableColumn13.ColumnName = "ma_doituong_kcb";
				tableColumn13.DataType = DbType.String;
				tableColumn13.MaxLength = 20;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = true;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "id_loaidoituong_kcb";
				tableColumn14.DataType = DbType.Byte;
				tableColumn14.MaxLength = 0;
				tableColumn14.AutoIncrement = false;
				tableColumn14.IsNullable = true;
				tableColumn14.IsPrimaryKey = false;
				tableColumn14.IsForeignKey = false;
				tableColumn14.IsReadOnly = false;
				table.Columns.Add(tableColumn14);
				RecordBase<VDmucDoituongbhyt>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("v_dmuc_doituongbhyt", table);
			}
		}

		// Token: 0x06003EF5 RID: 16117 RVA: 0x000F4A04 File Offset: 0x000F2C04
		public static Query CreateQuery()
		{
			return new Query(VDmucDoituongbhyt.Schema);
		}

		// Token: 0x06003EF6 RID: 16118 RVA: 0x000F4A20 File Offset: 0x000F2C20
		public VDmucDoituongbhyt()
		{
			VDmucDoituongbhyt.SetSQLProps();
			this.SetDefaults();
			base.MarkNew();
		}

		// Token: 0x06003EF7 RID: 16119 RVA: 0x000F4A40 File Offset: 0x000F2C40
		public VDmucDoituongbhyt(bool useDatabaseDefaults)
		{
			VDmucDoituongbhyt.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06003EF8 RID: 16120 RVA: 0x000F4A74 File Offset: 0x000F2C74
		public VDmucDoituongbhyt(object keyID)
		{
			VDmucDoituongbhyt.SetSQLProps();
			base.LoadByKey(keyID);
		}

		// Token: 0x06003EF9 RID: 16121 RVA: 0x000F4A8D File Offset: 0x000F2C8D
		public VDmucDoituongbhyt(string columnName, object columnValue)
		{
			VDmucDoituongbhyt.SetSQLProps();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x170014B7 RID: 5303
		// (get) Token: 0x06003EFA RID: 16122 RVA: 0x000F4AA8 File Offset: 0x000F2CA8
		// (set) Token: 0x06003EFB RID: 16123 RVA: 0x000F4AC5 File Offset: 0x000F2CC5
		[Bindable(true)]
		[XmlAttribute("IdDoituongbhyt")]
		public short IdDoituongbhyt
		{
			get
			{
				return this.GetColumnValue<short>("id_doituongbhyt");
			}
			set
			{
				base.SetColumnValue("id_doituongbhyt", value);
			}
		}

		// Token: 0x170014B8 RID: 5304
		// (get) Token: 0x06003EFC RID: 16124 RVA: 0x000F4ADC File Offset: 0x000F2CDC
		// (set) Token: 0x06003EFD RID: 16125 RVA: 0x000F4AF9 File Offset: 0x000F2CF9
		[XmlAttribute("MaDoituongbhyt")]
		[Bindable(true)]
		public string MaDoituongbhyt
		{
			get
			{
				return this.GetColumnValue<string>("ma_doituongbhyt");
			}
			set
			{
				base.SetColumnValue("ma_doituongbhyt", value);
			}
		}

		// Token: 0x170014B9 RID: 5305
		// (get) Token: 0x06003EFE RID: 16126 RVA: 0x000F4B0C File Offset: 0x000F2D0C
		// (set) Token: 0x06003EFF RID: 16127 RVA: 0x000F4B29 File Offset: 0x000F2D29
		[XmlAttribute("TenDoituongbhyt")]
		[Bindable(true)]
		public string TenDoituongbhyt
		{
			get
			{
				return this.GetColumnValue<string>("ten_doituongbhyt");
			}
			set
			{
				base.SetColumnValue("ten_doituongbhyt", value);
			}
		}

		// Token: 0x170014BA RID: 5306
		// (get) Token: 0x06003F00 RID: 16128 RVA: 0x000F4B3C File Offset: 0x000F2D3C
		// (set) Token: 0x06003F01 RID: 16129 RVA: 0x000F4B59 File Offset: 0x000F2D59
		[XmlAttribute("MaNhombhyt")]
		[Bindable(true)]
		public string MaNhombhyt
		{
			get
			{
				return this.GetColumnValue<string>("ma_nhombhyt");
			}
			set
			{
				base.SetColumnValue("ma_nhombhyt", value);
			}
		}

		// Token: 0x170014BB RID: 5307
		// (get) Token: 0x06003F02 RID: 16130 RVA: 0x000F4B6C File Offset: 0x000F2D6C
		// (set) Token: 0x06003F03 RID: 16131 RVA: 0x000F4B89 File Offset: 0x000F2D89
		[XmlAttribute("IdDoituongKcb")]
		[Bindable(true)]
		public short? IdDoituongKcb
		{
			get
			{
				return this.GetColumnValue<short?>("id_doituong_kcb");
			}
			set
			{
				base.SetColumnValue("id_doituong_kcb", value);
			}
		}

		// Token: 0x170014BC RID: 5308
		// (get) Token: 0x06003F04 RID: 16132 RVA: 0x000F4BA0 File Offset: 0x000F2DA0
		// (set) Token: 0x06003F05 RID: 16133 RVA: 0x000F4BBD File Offset: 0x000F2DBD
		[Bindable(true)]
		[XmlAttribute("PhantramBhyt")]
		public decimal? PhantramBhyt
		{
			get
			{
				return this.GetColumnValue<decimal?>("phantram_bhyt");
			}
			set
			{
				base.SetColumnValue("phantram_bhyt", value);
			}
		}

		// Token: 0x170014BD RID: 5309
		// (get) Token: 0x06003F06 RID: 16134 RVA: 0x000F4BD4 File Offset: 0x000F2DD4
		// (set) Token: 0x06003F07 RID: 16135 RVA: 0x000F4BF1 File Offset: 0x000F2DF1
		[Bindable(true)]
		[XmlAttribute("LaygiaChung")]
		public byte? LaygiaChung
		{
			get
			{
				return this.GetColumnValue<byte?>("laygia_chung");
			}
			set
			{
				base.SetColumnValue("laygia_chung", value);
			}
		}

		// Token: 0x170014BE RID: 5310
		// (get) Token: 0x06003F08 RID: 16136 RVA: 0x000F4C08 File Offset: 0x000F2E08
		// (set) Token: 0x06003F09 RID: 16137 RVA: 0x000F4C25 File Offset: 0x000F2E25
		[Bindable(true)]
		[XmlAttribute("SttHthi")]
		public short SttHthi
		{
			get
			{
				return this.GetColumnValue<short>("stt_hthi");
			}
			set
			{
				base.SetColumnValue("stt_hthi", value);
			}
		}

		// Token: 0x170014BF RID: 5311
		// (get) Token: 0x06003F0A RID: 16138 RVA: 0x000F4C3C File Offset: 0x000F2E3C
		// (set) Token: 0x06003F0B RID: 16139 RVA: 0x000F4C59 File Offset: 0x000F2E59
		[XmlAttribute("MotaThem")]
		[Bindable(true)]
		public string MotaThem
		{
			get
			{
				return this.GetColumnValue<string>("mota_them");
			}
			set
			{
				base.SetColumnValue("mota_them", value);
			}
		}

		// Token: 0x170014C0 RID: 5312
		// (get) Token: 0x06003F0C RID: 16140 RVA: 0x000F4C6C File Offset: 0x000F2E6C
		// (set) Token: 0x06003F0D RID: 16141 RVA: 0x000F4C89 File Offset: 0x000F2E89
		[Bindable(true)]
		[XmlAttribute("DanhsachQuyenloi")]
		public string DanhsachQuyenloi
		{
			get
			{
				return this.GetColumnValue<string>("danhsach_quyenloi");
			}
			set
			{
				base.SetColumnValue("danhsach_quyenloi", value);
			}
		}

		// Token: 0x170014C1 RID: 5313
		// (get) Token: 0x06003F0E RID: 16142 RVA: 0x000F4C9C File Offset: 0x000F2E9C
		// (set) Token: 0x06003F0F RID: 16143 RVA: 0x000F4CB9 File Offset: 0x000F2EB9
		[XmlAttribute("TenNhombhyt")]
		[Bindable(true)]
		public string TenNhombhyt
		{
			get
			{
				return this.GetColumnValue<string>("ten_nhombhyt");
			}
			set
			{
				base.SetColumnValue("ten_nhombhyt", value);
			}
		}

		// Token: 0x170014C2 RID: 5314
		// (get) Token: 0x06003F10 RID: 16144 RVA: 0x000F4CCC File Offset: 0x000F2ECC
		// (set) Token: 0x06003F11 RID: 16145 RVA: 0x000F4CE9 File Offset: 0x000F2EE9
		[XmlAttribute("TenDoituongKcb")]
		[Bindable(true)]
		public string TenDoituongKcb
		{
			get
			{
				return this.GetColumnValue<string>("ten_doituong_kcb");
			}
			set
			{
				base.SetColumnValue("ten_doituong_kcb", value);
			}
		}

		// Token: 0x170014C3 RID: 5315
		// (get) Token: 0x06003F12 RID: 16146 RVA: 0x000F4CFC File Offset: 0x000F2EFC
		// (set) Token: 0x06003F13 RID: 16147 RVA: 0x000F4D19 File Offset: 0x000F2F19
		[Bindable(true)]
		[XmlAttribute("MaDoituongKcb")]
		public string MaDoituongKcb
		{
			get
			{
				return this.GetColumnValue<string>("ma_doituong_kcb");
			}
			set
			{
				base.SetColumnValue("ma_doituong_kcb", value);
			}
		}

		// Token: 0x170014C4 RID: 5316
		// (get) Token: 0x06003F14 RID: 16148 RVA: 0x000F4D2C File Offset: 0x000F2F2C
		// (set) Token: 0x06003F15 RID: 16149 RVA: 0x000F4D49 File Offset: 0x000F2F49
		[XmlAttribute("IdLoaidoituongKcb")]
		[Bindable(true)]
		public byte? IdLoaidoituongKcb
		{
			get
			{
				return this.GetColumnValue<byte?>("id_loaidoituong_kcb");
			}
			set
			{
				base.SetColumnValue("id_loaidoituong_kcb", value);
			}
		}

		// Token: 0x06003F16 RID: 16150 RVA: 0x000F4D60 File Offset: 0x000F2F60
		public new CT GetColumnValue<CT>(string columnName)
		{
			return base.GetColumnValue<CT>(columnName);
		}

		// Token: 0x06003F17 RID: 16151 RVA: 0x000F4D7C File Offset: 0x000F2F7C
		public object GetColumnValue(string columnName)
		{
			return base.GetColumnValue<object>(columnName);
		}

		// Token: 0x02000218 RID: 536
		public struct Columns
		{
			// Token: 0x04000B8A RID: 2954
			public static string IdDoituongbhyt = "id_doituongbhyt";

			// Token: 0x04000B8B RID: 2955
			public static string MaDoituongbhyt = "ma_doituongbhyt";

			// Token: 0x04000B8C RID: 2956
			public static string TenDoituongbhyt = "ten_doituongbhyt";

			// Token: 0x04000B8D RID: 2957
			public static string MaNhombhyt = "ma_nhombhyt";

			// Token: 0x04000B8E RID: 2958
			public static string IdDoituongKcb = "id_doituong_kcb";

			// Token: 0x04000B8F RID: 2959
			public static string PhantramBhyt = "phantram_bhyt";

			// Token: 0x04000B90 RID: 2960
			public static string LaygiaChung = "laygia_chung";

			// Token: 0x04000B91 RID: 2961
			public static string SttHthi = "stt_hthi";

			// Token: 0x04000B92 RID: 2962
			public static string MotaThem = "mota_them";

			// Token: 0x04000B93 RID: 2963
			public static string DanhsachQuyenloi = "danhsach_quyenloi";

			// Token: 0x04000B94 RID: 2964
			public static string TenNhombhyt = "ten_nhombhyt";

			// Token: 0x04000B95 RID: 2965
			public static string TenDoituongKcb = "ten_doituong_kcb";

			// Token: 0x04000B96 RID: 2966
			public static string MaDoituongKcb = "ma_doituong_kcb";

			// Token: 0x04000B97 RID: 2967
			public static string IdLoaidoituongKcb = "id_loaidoituong_kcb";
		}
	}
}
