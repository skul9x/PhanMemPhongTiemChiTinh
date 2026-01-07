using System;
using System.ComponentModel;
using System.Data;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000208 RID: 520
	[Serializable]
	public class VDanhmucbenh : ReadOnlyRecord<VDanhmucbenh>, IReadOnlyRecord
	{
		// Token: 0x06003D70 RID: 15728 RVA: 0x000ED6ED File Offset: 0x000EB8ED
		protected static void SetSQLProps()
		{
			VDanhmucbenh.GetTableSchema();
		}

		// Token: 0x1700140E RID: 5134
		// (get) Token: 0x06003D71 RID: 15729 RVA: 0x000ED6F8 File Offset: 0x000EB8F8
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

		// Token: 0x06003D72 RID: 15730 RVA: 0x000ED728 File Offset: 0x000EB928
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
				tableColumn6.MaxLength = 255;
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

		// Token: 0x06003D73 RID: 15731 RVA: 0x000EDA3C File Offset: 0x000EBC3C
		public static Query CreateQuery()
		{
			return new Query(VDanhmucbenh.Schema);
		}

		// Token: 0x06003D74 RID: 15732 RVA: 0x000EDA58 File Offset: 0x000EBC58
		public VDanhmucbenh()
		{
			VDanhmucbenh.SetSQLProps();
			this.SetDefaults();
			base.MarkNew();
		}

		// Token: 0x06003D75 RID: 15733 RVA: 0x000EDA78 File Offset: 0x000EBC78
		public VDanhmucbenh(bool useDatabaseDefaults)
		{
			VDanhmucbenh.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06003D76 RID: 15734 RVA: 0x000EDAAC File Offset: 0x000EBCAC
		public VDanhmucbenh(object keyID)
		{
			VDanhmucbenh.SetSQLProps();
			base.LoadByKey(keyID);
		}

		// Token: 0x06003D77 RID: 15735 RVA: 0x000EDAC5 File Offset: 0x000EBCC5
		public VDanhmucbenh(string columnName, object columnValue)
		{
			VDanhmucbenh.SetSQLProps();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x1700140F RID: 5135
		// (get) Token: 0x06003D78 RID: 15736 RVA: 0x000EDAE0 File Offset: 0x000EBCE0
		// (set) Token: 0x06003D79 RID: 15737 RVA: 0x000EDAFD File Offset: 0x000EBCFD
		[Bindable(true)]
		[XmlAttribute("IdBenh")]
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

		// Token: 0x17001410 RID: 5136
		// (get) Token: 0x06003D7A RID: 15738 RVA: 0x000EDB14 File Offset: 0x000EBD14
		// (set) Token: 0x06003D7B RID: 15739 RVA: 0x000EDB31 File Offset: 0x000EBD31
		[Bindable(true)]
		[XmlAttribute("MaBenh")]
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

		// Token: 0x17001411 RID: 5137
		// (get) Token: 0x06003D7C RID: 15740 RVA: 0x000EDB44 File Offset: 0x000EBD44
		// (set) Token: 0x06003D7D RID: 15741 RVA: 0x000EDB61 File Offset: 0x000EBD61
		[Bindable(true)]
		[XmlAttribute("MotaThem")]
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

		// Token: 0x17001412 RID: 5138
		// (get) Token: 0x06003D7E RID: 15742 RVA: 0x000EDB74 File Offset: 0x000EBD74
		// (set) Token: 0x06003D7F RID: 15743 RVA: 0x000EDB91 File Offset: 0x000EBD91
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

		// Token: 0x17001413 RID: 5139
		// (get) Token: 0x06003D80 RID: 15744 RVA: 0x000EDBA4 File Offset: 0x000EBDA4
		// (set) Token: 0x06003D81 RID: 15745 RVA: 0x000EDBC1 File Offset: 0x000EBDC1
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

		// Token: 0x17001414 RID: 5140
		// (get) Token: 0x06003D82 RID: 15746 RVA: 0x000EDBD4 File Offset: 0x000EBDD4
		// (set) Token: 0x06003D83 RID: 15747 RVA: 0x000EDBF1 File Offset: 0x000EBDF1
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

		// Token: 0x17001415 RID: 5141
		// (get) Token: 0x06003D84 RID: 15748 RVA: 0x000EDC04 File Offset: 0x000EBE04
		// (set) Token: 0x06003D85 RID: 15749 RVA: 0x000EDC21 File Offset: 0x000EBE21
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

		// Token: 0x06003D86 RID: 15750 RVA: 0x000EDC34 File Offset: 0x000EBE34
		public new CT GetColumnValue<CT>(string columnName)
		{
			return base.GetColumnValue<CT>(columnName);
		}

		// Token: 0x06003D87 RID: 15751 RVA: 0x000EDC50 File Offset: 0x000EBE50
		public object GetColumnValue(string columnName)
		{
			return base.GetColumnValue<object>(columnName);
		}

		// Token: 0x02000209 RID: 521
		public struct Columns
		{
			// Token: 0x04000AE7 RID: 2791
			public static string IdBenh = "id_benh";

			// Token: 0x04000AE8 RID: 2792
			public static string MaBenh = "ma_benh";

			// Token: 0x04000AE9 RID: 2793
			public static string MotaThem = "mota_them";

			// Token: 0x04000AEA RID: 2794
			public static string TenBenh = "ten_benh";

			// Token: 0x04000AEB RID: 2795
			public static string Viettat = "viettat";

			// Token: 0x04000AEC RID: 2796
			public static string TenLoaibenh = "ten_loaibenh";

			// Token: 0x04000AED RID: 2797
			public static string MaLoaibenh = "ma_loaibenh";
		}
	}
}
