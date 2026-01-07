using System;
using System.ComponentModel;
using System.Data;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020002A0 RID: 672
	[Serializable]
	public class VDanhmucbenh : ReadOnlyRecord<VDanhmucbenh>, IReadOnlyRecord
	{
		// Token: 0x060052D0 RID: 21200 RVA: 0x00148949 File Offset: 0x00146B49
		protected static void SetSQLProps()
		{
			VDanhmucbenh.GetTableSchema();
		}

		// Token: 0x17001C12 RID: 7186
		// (get) Token: 0x060052D1 RID: 21201 RVA: 0x00148954 File Offset: 0x00146B54
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<VDanhmucbenh>.BaseSchema == null)
				{
					VDanhmucbenh.SetSQLProps();
				}
				return RecordBase<VDanhmucbenh>.BaseSchema;
			}
		}

		// Token: 0x060052D2 RID: 21202 RVA: 0x00148984 File Offset: 0x00146B84
		private static void GetTableSchema()
		{
			if (!RecordBase<VDanhmucbenh>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("v_danhmucbenh", TableType.View, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_benh";
				tableColumn.DataType = DbType.Int16;
				tableColumn.MaxLength = 0;
				tableColumn.AutoIncrement = false;
				tableColumn.IsNullable = false;
				tableColumn.IsPrimaryKey = false;
				tableColumn.IsForeignKey = false;
				tableColumn.IsReadOnly = false;
				table.Columns.Add(tableColumn);
				TableSchema.TableColumn tableColumn2 = new TableSchema.TableColumn(table);
				tableColumn2.ColumnName = "ma_benh";
				tableColumn2.DataType = DbType.AnsiString;
				tableColumn2.MaxLength = 20;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "mota_them";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 255;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = true;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "ten_benh";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 300;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "viettat";
				tableColumn5.DataType = DbType.String;
				tableColumn5.MaxLength = 50;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = true;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "ten_loaibenh";
				tableColumn6.DataType = DbType.String;
				tableColumn6.MaxLength = 1000;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = false;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "ma_loaibenh";
				tableColumn7.DataType = DbType.String;
				tableColumn7.MaxLength = 20;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = false;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				table.Columns.Add(tableColumn7);
				RecordBase<VDanhmucbenh>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("v_danhmucbenh", table);
			}
		}

		// Token: 0x060052D3 RID: 21203 RVA: 0x00148C98 File Offset: 0x00146E98
		public static Query CreateQuery()
		{
			return new Query(VDanhmucbenh.Schema);
		}

		// Token: 0x060052D4 RID: 21204 RVA: 0x00148CB4 File Offset: 0x00146EB4
		public VDanhmucbenh()
		{
			VDanhmucbenh.SetSQLProps();
			this.SetDefaults();
			base.MarkNew();
		}

		// Token: 0x060052D5 RID: 21205 RVA: 0x00148CD4 File Offset: 0x00146ED4
		public VDanhmucbenh(bool useDatabaseDefaults)
		{
			VDanhmucbenh.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060052D6 RID: 21206 RVA: 0x00148D08 File Offset: 0x00146F08
		public VDanhmucbenh(object keyID)
		{
			VDanhmucbenh.SetSQLProps();
			base.LoadByKey(keyID);
		}

		// Token: 0x060052D7 RID: 21207 RVA: 0x00148D21 File Offset: 0x00146F21
		public VDanhmucbenh(string columnName, object columnValue)
		{
			VDanhmucbenh.SetSQLProps();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x17001C13 RID: 7187
		// (get) Token: 0x060052D8 RID: 21208 RVA: 0x00148D3C File Offset: 0x00146F3C
		// (set) Token: 0x060052D9 RID: 21209 RVA: 0x00148D59 File Offset: 0x00146F59
		[XmlAttribute("IdBenh")]
		[Bindable(true)]
		public short IdBenh
		{
			get
			{
				return this.GetColumnValue<short>("id_benh");
			}
			set
			{
				base.SetColumnValue("id_benh", value);
			}
		}

		// Token: 0x17001C14 RID: 7188
		// (get) Token: 0x060052DA RID: 21210 RVA: 0x00148D70 File Offset: 0x00146F70
		// (set) Token: 0x060052DB RID: 21211 RVA: 0x00148D8D File Offset: 0x00146F8D
		[XmlAttribute("MaBenh")]
		[Bindable(true)]
		public string MaBenh
		{
			get
			{
				return this.GetColumnValue<string>("ma_benh");
			}
			set
			{
				base.SetColumnValue("ma_benh", value);
			}
		}

		// Token: 0x17001C15 RID: 7189
		// (get) Token: 0x060052DC RID: 21212 RVA: 0x00148DA0 File Offset: 0x00146FA0
		// (set) Token: 0x060052DD RID: 21213 RVA: 0x00148DBD File Offset: 0x00146FBD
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

		// Token: 0x17001C16 RID: 7190
		// (get) Token: 0x060052DE RID: 21214 RVA: 0x00148DD0 File Offset: 0x00146FD0
		// (set) Token: 0x060052DF RID: 21215 RVA: 0x00148DED File Offset: 0x00146FED
		[XmlAttribute("TenBenh")]
		[Bindable(true)]
		public string TenBenh
		{
			get
			{
				return this.GetColumnValue<string>("ten_benh");
			}
			set
			{
				base.SetColumnValue("ten_benh", value);
			}
		}

		// Token: 0x17001C17 RID: 7191
		// (get) Token: 0x060052E0 RID: 21216 RVA: 0x00148E00 File Offset: 0x00147000
		// (set) Token: 0x060052E1 RID: 21217 RVA: 0x00148E1D File Offset: 0x0014701D
		[XmlAttribute("Viettat")]
		[Bindable(true)]
		public string Viettat
		{
			get
			{
				return this.GetColumnValue<string>("viettat");
			}
			set
			{
				base.SetColumnValue("viettat", value);
			}
		}

		// Token: 0x17001C18 RID: 7192
		// (get) Token: 0x060052E2 RID: 21218 RVA: 0x00148E30 File Offset: 0x00147030
		// (set) Token: 0x060052E3 RID: 21219 RVA: 0x00148E4D File Offset: 0x0014704D
		[Bindable(true)]
		[XmlAttribute("TenLoaibenh")]
		public string TenLoaibenh
		{
			get
			{
				return this.GetColumnValue<string>("ten_loaibenh");
			}
			set
			{
				base.SetColumnValue("ten_loaibenh", value);
			}
		}

		// Token: 0x17001C19 RID: 7193
		// (get) Token: 0x060052E4 RID: 21220 RVA: 0x00148E60 File Offset: 0x00147060
		// (set) Token: 0x060052E5 RID: 21221 RVA: 0x00148E7D File Offset: 0x0014707D
		[XmlAttribute("MaLoaibenh")]
		[Bindable(true)]
		public string MaLoaibenh
		{
			get
			{
				return this.GetColumnValue<string>("ma_loaibenh");
			}
			set
			{
				base.SetColumnValue("ma_loaibenh", value);
			}
		}

		// Token: 0x060052E6 RID: 21222 RVA: 0x00148E90 File Offset: 0x00147090
		public new CT GetColumnValue<CT>(string columnName)
		{
			return base.GetColumnValue<CT>(columnName);
		}

		// Token: 0x060052E7 RID: 21223 RVA: 0x00148EAC File Offset: 0x001470AC
		public object GetColumnValue(string columnName)
		{
			return base.GetColumnValue<object>(columnName);
		}

		// Token: 0x020002A1 RID: 673
		public struct Columns
		{
			// Token: 0x04000F2B RID: 3883
			public static string IdBenh = "id_benh";

			// Token: 0x04000F2C RID: 3884
			public static string MaBenh = "ma_benh";

			// Token: 0x04000F2D RID: 3885
			public static string MotaThem = "mota_them";

			// Token: 0x04000F2E RID: 3886
			public static string TenBenh = "ten_benh";

			// Token: 0x04000F2F RID: 3887
			public static string Viettat = "viettat";

			// Token: 0x04000F30 RID: 3888
			public static string TenLoaibenh = "ten_loaibenh";

			// Token: 0x04000F31 RID: 3889
			public static string MaLoaibenh = "ma_loaibenh";
		}
	}
}
