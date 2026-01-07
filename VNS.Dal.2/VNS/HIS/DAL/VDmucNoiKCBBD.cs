using System;
using System.ComponentModel;
using System.Data;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020002B8 RID: 696
	[Serializable]
	public class VDmucNoiKCBBD : ReadOnlyRecord<VDmucNoiKCBBD>, IReadOnlyRecord
	{
		// Token: 0x06005504 RID: 21764 RVA: 0x0015270E File Offset: 0x0015090E
		protected static void SetSQLProps()
		{
			VDmucNoiKCBBD.GetTableSchema();
		}

		// Token: 0x17001D04 RID: 7428
		// (get) Token: 0x06005505 RID: 21765 RVA: 0x00152718 File Offset: 0x00150918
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

		// Token: 0x06005506 RID: 21766 RVA: 0x00152748 File Offset: 0x00150948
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

		// Token: 0x06005507 RID: 21767 RVA: 0x00152B1C File Offset: 0x00150D1C
		public static Query CreateQuery()
		{
			return new Query(VDmucNoiKCBBD.Schema);
		}

		// Token: 0x06005508 RID: 21768 RVA: 0x00152B38 File Offset: 0x00150D38
		public VDmucNoiKCBBD()
		{
			VDmucNoiKCBBD.SetSQLProps();
			this.SetDefaults();
			base.MarkNew();
		}

		// Token: 0x06005509 RID: 21769 RVA: 0x00152B58 File Offset: 0x00150D58
		public VDmucNoiKCBBD(bool useDatabaseDefaults)
		{
			VDmucNoiKCBBD.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x0600550A RID: 21770 RVA: 0x00152B8C File Offset: 0x00150D8C
		public VDmucNoiKCBBD(object keyID)
		{
			VDmucNoiKCBBD.SetSQLProps();
			base.LoadByKey(keyID);
		}

		// Token: 0x0600550B RID: 21771 RVA: 0x00152BA5 File Offset: 0x00150DA5
		public VDmucNoiKCBBD(string columnName, object columnValue)
		{
			VDmucNoiKCBBD.SetSQLProps();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x17001D05 RID: 7429
		// (get) Token: 0x0600550C RID: 21772 RVA: 0x00152BC0 File Offset: 0x00150DC0
		// (set) Token: 0x0600550D RID: 21773 RVA: 0x00152BDD File Offset: 0x00150DDD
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

		// Token: 0x17001D06 RID: 7430
		// (get) Token: 0x0600550E RID: 21774 RVA: 0x00152BF4 File Offset: 0x00150DF4
		// (set) Token: 0x0600550F RID: 21775 RVA: 0x00152C11 File Offset: 0x00150E11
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

		// Token: 0x17001D07 RID: 7431
		// (get) Token: 0x06005510 RID: 21776 RVA: 0x00152C24 File Offset: 0x00150E24
		// (set) Token: 0x06005511 RID: 21777 RVA: 0x00152C41 File Offset: 0x00150E41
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

		// Token: 0x17001D08 RID: 7432
		// (get) Token: 0x06005512 RID: 21778 RVA: 0x00152C54 File Offset: 0x00150E54
		// (set) Token: 0x06005513 RID: 21779 RVA: 0x00152C71 File Offset: 0x00150E71
		[XmlAttribute("TenKcbbd")]
		[Bindable(true)]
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

		// Token: 0x17001D09 RID: 7433
		// (get) Token: 0x06005514 RID: 21780 RVA: 0x00152C84 File Offset: 0x00150E84
		// (set) Token: 0x06005515 RID: 21781 RVA: 0x00152CA1 File Offset: 0x00150EA1
		[Bindable(true)]
		[XmlAttribute("SttHthi")]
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

		// Token: 0x17001D0A RID: 7434
		// (get) Token: 0x06005516 RID: 21782 RVA: 0x00152CB8 File Offset: 0x00150EB8
		// (set) Token: 0x06005517 RID: 21783 RVA: 0x00152CD5 File Offset: 0x00150ED5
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

		// Token: 0x17001D0B RID: 7435
		// (get) Token: 0x06005518 RID: 21784 RVA: 0x00152CE8 File Offset: 0x00150EE8
		// (set) Token: 0x06005519 RID: 21785 RVA: 0x00152D05 File Offset: 0x00150F05
		[XmlAttribute("DiaChi")]
		[Bindable(true)]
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

		// Token: 0x17001D0C RID: 7436
		// (get) Token: 0x0600551A RID: 21786 RVA: 0x00152D18 File Offset: 0x00150F18
		// (set) Token: 0x0600551B RID: 21787 RVA: 0x00152D35 File Offset: 0x00150F35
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

		// Token: 0x17001D0D RID: 7437
		// (get) Token: 0x0600551C RID: 21788 RVA: 0x00152D48 File Offset: 0x00150F48
		// (set) Token: 0x0600551D RID: 21789 RVA: 0x00152D65 File Offset: 0x00150F65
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

		// Token: 0x0600551E RID: 21790 RVA: 0x00152D7C File Offset: 0x00150F7C
		public new CT GetColumnValue<CT>(string columnName)
		{
			return base.GetColumnValue<CT>(columnName);
		}

		// Token: 0x0600551F RID: 21791 RVA: 0x00152D98 File Offset: 0x00150F98
		public object GetColumnValue(string columnName)
		{
			return base.GetColumnValue<object>(columnName);
		}

		// Token: 0x020002B9 RID: 697
		public struct Columns
		{
			// Token: 0x04001015 RID: 4117
			public static string IdKcbbd = "id_kcbbd";

			// Token: 0x04001016 RID: 4118
			public static string MaDiachinh = "ma_diachinh";

			// Token: 0x04001017 RID: 4119
			public static string MaKcbbd = "ma_kcbbd";

			// Token: 0x04001018 RID: 4120
			public static string TenKcbbd = "ten_kcbbd";

			// Token: 0x04001019 RID: 4121
			public static string SttHthi = "stt_hthi";

			// Token: 0x0400101A RID: 4122
			public static string MotaThem = "mota_them";

			// Token: 0x0400101B RID: 4123
			public static string DiaChi = "dia_chi";

			// Token: 0x0400101C RID: 4124
			public static string TenDiachinh = "ten_diachinh";

			// Token: 0x0400101D RID: 4125
			public static string LoaiDiachinh = "loai_diachinh";
		}
	}
}
