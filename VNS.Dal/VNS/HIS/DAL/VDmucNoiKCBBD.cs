using System;
using System.ComponentModel;
using System.Data;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000220 RID: 544
	[Serializable]
	public class VDmucNoiKCBBD : ReadOnlyRecord<VDmucNoiKCBBD>, IReadOnlyRecord
	{
		// Token: 0x06003F86 RID: 16262 RVA: 0x000F6B64 File Offset: 0x000F4D64
		protected static void SetSQLProps()
		{
			VDmucNoiKCBBD.GetTableSchema();
		}

		// Token: 0x170014F1 RID: 5361
		// (get) Token: 0x06003F87 RID: 16263 RVA: 0x000F6B70 File Offset: 0x000F4D70
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<VDmucNoiKCBBD>.BaseSchema == null)
				{
					VDmucNoiKCBBD.SetSQLProps();
				}
				return RecordBase<VDmucNoiKCBBD>.BaseSchema;
			}
		}

		// Token: 0x06003F88 RID: 16264 RVA: 0x000F6BA0 File Offset: 0x000F4DA0
		private static void GetTableSchema()
		{
			if (!RecordBase<VDmucNoiKCBBD>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("v_dmuc_noiKCBBD", TableType.View, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_kcbbd";
				tableColumn.DataType = DbType.Int32;
				tableColumn.MaxLength = 0;
				tableColumn.AutoIncrement = false;
				tableColumn.IsNullable = false;
				tableColumn.IsPrimaryKey = false;
				tableColumn.IsForeignKey = false;
				tableColumn.IsReadOnly = false;
				table.Columns.Add(tableColumn);
				TableSchema.TableColumn tableColumn2 = new TableSchema.TableColumn(table);
				tableColumn2.ColumnName = "ma_diachinh";
				tableColumn2.DataType = DbType.AnsiString;
				tableColumn2.MaxLength = 10;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = true;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "ma_kcbbd";
				tableColumn3.DataType = DbType.AnsiString;
				tableColumn3.MaxLength = 5;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "ten_kcbbd";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 100;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "stt_hthi";
				tableColumn5.DataType = DbType.Int16;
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
				tableColumn6.MaxLength = 200;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = true;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "dia_chi";
				tableColumn7.DataType = DbType.String;
				tableColumn7.MaxLength = 200;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "ten_diachinh";
				tableColumn8.DataType = DbType.String;
				tableColumn8.MaxLength = 100;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = false;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "loai_diachinh";
				tableColumn9.DataType = DbType.Byte;
				tableColumn9.MaxLength = 0;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				table.Columns.Add(tableColumn9);
				RecordBase<VDmucNoiKCBBD>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("v_dmuc_noiKCBBD", table);
			}
		}

		// Token: 0x06003F89 RID: 16265 RVA: 0x000F6F74 File Offset: 0x000F5174
		public static Query CreateQuery()
		{
			return new Query(VDmucNoiKCBBD.Schema);
		}

		// Token: 0x06003F8A RID: 16266 RVA: 0x000F6F90 File Offset: 0x000F5190
		public VDmucNoiKCBBD()
		{
			VDmucNoiKCBBD.SetSQLProps();
			this.SetDefaults();
			base.MarkNew();
		}

		// Token: 0x06003F8B RID: 16267 RVA: 0x000F6FB0 File Offset: 0x000F51B0
		public VDmucNoiKCBBD(bool useDatabaseDefaults)
		{
			VDmucNoiKCBBD.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06003F8C RID: 16268 RVA: 0x000F6FE4 File Offset: 0x000F51E4
		public VDmucNoiKCBBD(object keyID)
		{
			VDmucNoiKCBBD.SetSQLProps();
			base.LoadByKey(keyID);
		}

		// Token: 0x06003F8D RID: 16269 RVA: 0x000F6FFD File Offset: 0x000F51FD
		public VDmucNoiKCBBD(string columnName, object columnValue)
		{
			VDmucNoiKCBBD.SetSQLProps();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x170014F2 RID: 5362
		// (get) Token: 0x06003F8E RID: 16270 RVA: 0x000F7018 File Offset: 0x000F5218
		// (set) Token: 0x06003F8F RID: 16271 RVA: 0x000F7035 File Offset: 0x000F5235
		[XmlAttribute("IdKcbbd")]
		[Bindable(true)]
		public int IdKcbbd
		{
			get
			{
				return this.GetColumnValue<int>("id_kcbbd");
			}
			set
			{
				base.SetColumnValue("id_kcbbd", value);
			}
		}

		// Token: 0x170014F3 RID: 5363
		// (get) Token: 0x06003F90 RID: 16272 RVA: 0x000F704C File Offset: 0x000F524C
		// (set) Token: 0x06003F91 RID: 16273 RVA: 0x000F7069 File Offset: 0x000F5269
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

		// Token: 0x170014F4 RID: 5364
		// (get) Token: 0x06003F92 RID: 16274 RVA: 0x000F707C File Offset: 0x000F527C
		// (set) Token: 0x06003F93 RID: 16275 RVA: 0x000F7099 File Offset: 0x000F5299
		[Bindable(true)]
		[XmlAttribute("MaKcbbd")]
		public string MaKcbbd
		{
			get
			{
				return this.GetColumnValue<string>("ma_kcbbd");
			}
			set
			{
				base.SetColumnValue("ma_kcbbd", value);
			}
		}

		// Token: 0x170014F5 RID: 5365
		// (get) Token: 0x06003F94 RID: 16276 RVA: 0x000F70AC File Offset: 0x000F52AC
		// (set) Token: 0x06003F95 RID: 16277 RVA: 0x000F70C9 File Offset: 0x000F52C9
		[Bindable(true)]
		[XmlAttribute("TenKcbbd")]
		public string TenKcbbd
		{
			get
			{
				return this.GetColumnValue<string>("ten_kcbbd");
			}
			set
			{
				base.SetColumnValue("ten_kcbbd", value);
			}
		}

		// Token: 0x170014F6 RID: 5366
		// (get) Token: 0x06003F96 RID: 16278 RVA: 0x000F70DC File Offset: 0x000F52DC
		// (set) Token: 0x06003F97 RID: 16279 RVA: 0x000F70F9 File Offset: 0x000F52F9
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

		// Token: 0x170014F7 RID: 5367
		// (get) Token: 0x06003F98 RID: 16280 RVA: 0x000F7110 File Offset: 0x000F5310
		// (set) Token: 0x06003F99 RID: 16281 RVA: 0x000F712D File Offset: 0x000F532D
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

		// Token: 0x170014F8 RID: 5368
		// (get) Token: 0x06003F9A RID: 16282 RVA: 0x000F7140 File Offset: 0x000F5340
		// (set) Token: 0x06003F9B RID: 16283 RVA: 0x000F715D File Offset: 0x000F535D
		[Bindable(true)]
		[XmlAttribute("DiaChi")]
		public string DiaChi
		{
			get
			{
				return this.GetColumnValue<string>("dia_chi");
			}
			set
			{
				base.SetColumnValue("dia_chi", value);
			}
		}

		// Token: 0x170014F9 RID: 5369
		// (get) Token: 0x06003F9C RID: 16284 RVA: 0x000F7170 File Offset: 0x000F5370
		// (set) Token: 0x06003F9D RID: 16285 RVA: 0x000F718D File Offset: 0x000F538D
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

		// Token: 0x170014FA RID: 5370
		// (get) Token: 0x06003F9E RID: 16286 RVA: 0x000F71A0 File Offset: 0x000F53A0
		// (set) Token: 0x06003F9F RID: 16287 RVA: 0x000F71BD File Offset: 0x000F53BD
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

		// Token: 0x06003FA0 RID: 16288 RVA: 0x000F71D4 File Offset: 0x000F53D4
		public new CT GetColumnValue<CT>(string columnName)
		{
			return base.GetColumnValue<CT>(columnName);
		}

		// Token: 0x06003FA1 RID: 16289 RVA: 0x000F71F0 File Offset: 0x000F53F0
		public object GetColumnValue(string columnName)
		{
			return base.GetColumnValue<object>(columnName);
		}

		// Token: 0x02000221 RID: 545
		public struct Columns
		{
			// Token: 0x04000BC2 RID: 3010
			public static string IdKcbbd = "id_kcbbd";

			// Token: 0x04000BC3 RID: 3011
			public static string MaDiachinh = "ma_diachinh";

			// Token: 0x04000BC4 RID: 3012
			public static string MaKcbbd = "ma_kcbbd";

			// Token: 0x04000BC5 RID: 3013
			public static string TenKcbbd = "ten_kcbbd";

			// Token: 0x04000BC6 RID: 3014
			public static string SttHthi = "stt_hthi";

			// Token: 0x04000BC7 RID: 3015
			public static string MotaThem = "mota_them";

			// Token: 0x04000BC8 RID: 3016
			public static string DiaChi = "dia_chi";

			// Token: 0x04000BC9 RID: 3017
			public static string TenDiachinh = "ten_diachinh";

			// Token: 0x04000BCA RID: 3018
			public static string LoaiDiachinh = "loai_diachinh";
		}
	}
}
