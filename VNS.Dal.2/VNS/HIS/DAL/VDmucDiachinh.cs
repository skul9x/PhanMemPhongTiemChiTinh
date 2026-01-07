using System;
using System.ComponentModel;
using System.Data;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020002A3 RID: 675
	[Serializable]
	public class VDmucDiachinh : ReadOnlyRecord<VDmucDiachinh>, IReadOnlyRecord
	{
		// Token: 0x060052EA RID: 21226 RVA: 0x00148F26 File Offset: 0x00147126
		protected static void SetSQLProps()
		{
			VDmucDiachinh.GetTableSchema();
		}

		// Token: 0x17001C1A RID: 7194
		// (get) Token: 0x060052EB RID: 21227 RVA: 0x00148F30 File Offset: 0x00147130
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<VDmucDiachinh>.BaseSchema == null)
				{
					VDmucDiachinh.SetSQLProps();
				}
				return RecordBase<VDmucDiachinh>.BaseSchema;
			}
		}

		// Token: 0x060052EC RID: 21228 RVA: 0x00148F60 File Offset: 0x00147160
		private static void GetTableSchema()
		{
			if (!RecordBase<VDmucDiachinh>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("v_dmuc_diachinh", TableType.View, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "ma_diachinh";
				tableColumn.DataType = DbType.AnsiString;
				tableColumn.MaxLength = 10;
				tableColumn.AutoIncrement = false;
				tableColumn.IsNullable = false;
				tableColumn.IsPrimaryKey = false;
				tableColumn.IsForeignKey = false;
				tableColumn.IsReadOnly = false;
				table.Columns.Add(tableColumn);
				TableSchema.TableColumn tableColumn2 = new TableSchema.TableColumn(table);
				tableColumn2.ColumnName = "ten_diachinh";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 100;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "ma_cha";
				tableColumn3.DataType = DbType.AnsiString;
				tableColumn3.MaxLength = 10;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = true;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "stt_hthi";
				tableColumn4.DataType = DbType.Int16;
				tableColumn4.MaxLength = 0;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = true;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "loai_diachinh";
				tableColumn5.DataType = DbType.Byte;
				tableColumn5.MaxLength = 0;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = true;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "mota_them";
				tableColumn6.DataType = DbType.String;
				tableColumn6.MaxLength = 255;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = true;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "ten_diachinh_captren";
				tableColumn7.DataType = DbType.String;
				tableColumn7.MaxLength = 100;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = false;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "ten_loaidiachinh";
				tableColumn8.DataType = DbType.String;
				tableColumn8.MaxLength = 10;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = false;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				table.Columns.Add(tableColumn8);
				RecordBase<VDmucDiachinh>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("v_dmuc_diachinh", table);
			}
		}

		// Token: 0x060052ED RID: 21229 RVA: 0x001492D0 File Offset: 0x001474D0
		public static Query CreateQuery()
		{
			return new Query(VDmucDiachinh.Schema);
		}

		// Token: 0x060052EE RID: 21230 RVA: 0x001492EC File Offset: 0x001474EC
		public VDmucDiachinh()
		{
			VDmucDiachinh.SetSQLProps();
			this.SetDefaults();
			base.MarkNew();
		}

		// Token: 0x060052EF RID: 21231 RVA: 0x0014930C File Offset: 0x0014750C
		public VDmucDiachinh(bool useDatabaseDefaults)
		{
			VDmucDiachinh.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060052F0 RID: 21232 RVA: 0x00149340 File Offset: 0x00147540
		public VDmucDiachinh(object keyID)
		{
			VDmucDiachinh.SetSQLProps();
			base.LoadByKey(keyID);
		}

		// Token: 0x060052F1 RID: 21233 RVA: 0x00149359 File Offset: 0x00147559
		public VDmucDiachinh(string columnName, object columnValue)
		{
			VDmucDiachinh.SetSQLProps();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x17001C1B RID: 7195
		// (get) Token: 0x060052F2 RID: 21234 RVA: 0x00149374 File Offset: 0x00147574
		// (set) Token: 0x060052F3 RID: 21235 RVA: 0x00149391 File Offset: 0x00147591
		[Bindable(true)]
		[XmlAttribute("MaDiachinh")]
		public string MaDiachinh
		{
			get
			{
				return this.GetColumnValue<string>("ma_diachinh");
			}
			set
			{
				base.SetColumnValue("ma_diachinh", value);
			}
		}

		// Token: 0x17001C1C RID: 7196
		// (get) Token: 0x060052F4 RID: 21236 RVA: 0x001493A4 File Offset: 0x001475A4
		// (set) Token: 0x060052F5 RID: 21237 RVA: 0x001493C1 File Offset: 0x001475C1
		[XmlAttribute("TenDiachinh")]
		[Bindable(true)]
		public string TenDiachinh
		{
			get
			{
				return this.GetColumnValue<string>("ten_diachinh");
			}
			set
			{
				base.SetColumnValue("ten_diachinh", value);
			}
		}

		// Token: 0x17001C1D RID: 7197
		// (get) Token: 0x060052F6 RID: 21238 RVA: 0x001493D4 File Offset: 0x001475D4
		// (set) Token: 0x060052F7 RID: 21239 RVA: 0x001493F1 File Offset: 0x001475F1
		[XmlAttribute("MaCha")]
		[Bindable(true)]
		public string MaCha
		{
			get
			{
				return this.GetColumnValue<string>("ma_cha");
			}
			set
			{
				base.SetColumnValue("ma_cha", value);
			}
		}

		// Token: 0x17001C1E RID: 7198
		// (get) Token: 0x060052F8 RID: 21240 RVA: 0x00149404 File Offset: 0x00147604
		// (set) Token: 0x060052F9 RID: 21241 RVA: 0x00149421 File Offset: 0x00147621
		[XmlAttribute("SttHthi")]
		[Bindable(true)]
		public short? SttHthi
		{
			get
			{
				return this.GetColumnValue<short?>("stt_hthi");
			}
			set
			{
				base.SetColumnValue("stt_hthi", value);
			}
		}

		// Token: 0x17001C1F RID: 7199
		// (get) Token: 0x060052FA RID: 21242 RVA: 0x00149438 File Offset: 0x00147638
		// (set) Token: 0x060052FB RID: 21243 RVA: 0x00149455 File Offset: 0x00147655
		[Bindable(true)]
		[XmlAttribute("LoaiDiachinh")]
		public byte? LoaiDiachinh
		{
			get
			{
				return this.GetColumnValue<byte?>("loai_diachinh");
			}
			set
			{
				base.SetColumnValue("loai_diachinh", value);
			}
		}

		// Token: 0x17001C20 RID: 7200
		// (get) Token: 0x060052FC RID: 21244 RVA: 0x0014946C File Offset: 0x0014766C
		// (set) Token: 0x060052FD RID: 21245 RVA: 0x00149489 File Offset: 0x00147689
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

		// Token: 0x17001C21 RID: 7201
		// (get) Token: 0x060052FE RID: 21246 RVA: 0x0014949C File Offset: 0x0014769C
		// (set) Token: 0x060052FF RID: 21247 RVA: 0x001494B9 File Offset: 0x001476B9
		[XmlAttribute("TenDiachinhCaptren")]
		[Bindable(true)]
		public string TenDiachinhCaptren
		{
			get
			{
				return this.GetColumnValue<string>("ten_diachinh_captren");
			}
			set
			{
				base.SetColumnValue("ten_diachinh_captren", value);
			}
		}

		// Token: 0x17001C22 RID: 7202
		// (get) Token: 0x06005300 RID: 21248 RVA: 0x001494CC File Offset: 0x001476CC
		// (set) Token: 0x06005301 RID: 21249 RVA: 0x001494E9 File Offset: 0x001476E9
		[XmlAttribute("TenLoaidiachinh")]
		[Bindable(true)]
		public string TenLoaidiachinh
		{
			get
			{
				return this.GetColumnValue<string>("ten_loaidiachinh");
			}
			set
			{
				base.SetColumnValue("ten_loaidiachinh", value);
			}
		}

		// Token: 0x06005302 RID: 21250 RVA: 0x001494FC File Offset: 0x001476FC
		public new CT GetColumnValue<CT>(string columnName)
		{
			return base.GetColumnValue<CT>(columnName);
		}

		// Token: 0x06005303 RID: 21251 RVA: 0x00149518 File Offset: 0x00147718
		public object GetColumnValue(string columnName)
		{
			return base.GetColumnValue<object>(columnName);
		}

		// Token: 0x020002A4 RID: 676
		public struct Columns
		{
			// Token: 0x04000F32 RID: 3890
			public static string MaDiachinh = "ma_diachinh";

			// Token: 0x04000F33 RID: 3891
			public static string TenDiachinh = "ten_diachinh";

			// Token: 0x04000F34 RID: 3892
			public static string MaCha = "ma_cha";

			// Token: 0x04000F35 RID: 3893
			public static string SttHthi = "stt_hthi";

			// Token: 0x04000F36 RID: 3894
			public static string LoaiDiachinh = "loai_diachinh";

			// Token: 0x04000F37 RID: 3895
			public static string MotaThem = "mota_them";

			// Token: 0x04000F38 RID: 3896
			public static string TenDiachinhCaptren = "ten_diachinh_captren";

			// Token: 0x04000F39 RID: 3897
			public static string TenLoaidiachinh = "ten_loaidiachinh";
		}
	}
}
