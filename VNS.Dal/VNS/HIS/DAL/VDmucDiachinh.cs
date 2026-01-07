using System;
using System.ComponentModel;
using System.Data;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200020B RID: 523
	[Serializable]
	public class VDmucDiachinh : ReadOnlyRecord<VDmucDiachinh>, IReadOnlyRecord
	{
		// Token: 0x06003D8A RID: 15754 RVA: 0x000EDCCA File Offset: 0x000EBECA
		protected static void SetSQLProps()
		{
			VDmucDiachinh.GetTableSchema();
		}

		// Token: 0x17001416 RID: 5142
		// (get) Token: 0x06003D8B RID: 15755 RVA: 0x000EDCD4 File Offset: 0x000EBED4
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

		// Token: 0x06003D8C RID: 15756 RVA: 0x000EDD04 File Offset: 0x000EBF04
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

		// Token: 0x06003D8D RID: 15757 RVA: 0x000EE074 File Offset: 0x000EC274
		public static Query CreateQuery()
		{
			return new Query(VDmucDiachinh.Schema);
		}

		// Token: 0x06003D8E RID: 15758 RVA: 0x000EE090 File Offset: 0x000EC290
		public VDmucDiachinh()
		{
			VDmucDiachinh.SetSQLProps();
			this.SetDefaults();
			base.MarkNew();
		}

		// Token: 0x06003D8F RID: 15759 RVA: 0x000EE0B0 File Offset: 0x000EC2B0
		public VDmucDiachinh(bool useDatabaseDefaults)
		{
			VDmucDiachinh.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06003D90 RID: 15760 RVA: 0x000EE0E4 File Offset: 0x000EC2E4
		public VDmucDiachinh(object keyID)
		{
			VDmucDiachinh.SetSQLProps();
			base.LoadByKey(keyID);
		}

		// Token: 0x06003D91 RID: 15761 RVA: 0x000EE0FD File Offset: 0x000EC2FD
		public VDmucDiachinh(string columnName, object columnValue)
		{
			VDmucDiachinh.SetSQLProps();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x17001417 RID: 5143
		// (get) Token: 0x06003D92 RID: 15762 RVA: 0x000EE118 File Offset: 0x000EC318
		// (set) Token: 0x06003D93 RID: 15763 RVA: 0x000EE135 File Offset: 0x000EC335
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

		// Token: 0x17001418 RID: 5144
		// (get) Token: 0x06003D94 RID: 15764 RVA: 0x000EE148 File Offset: 0x000EC348
		// (set) Token: 0x06003D95 RID: 15765 RVA: 0x000EE165 File Offset: 0x000EC365
		[Bindable(true)]
		[XmlAttribute("TenDiachinh")]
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

		// Token: 0x17001419 RID: 5145
		// (get) Token: 0x06003D96 RID: 15766 RVA: 0x000EE178 File Offset: 0x000EC378
		// (set) Token: 0x06003D97 RID: 15767 RVA: 0x000EE195 File Offset: 0x000EC395
		[Bindable(true)]
		[XmlAttribute("MaCha")]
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

		// Token: 0x1700141A RID: 5146
		// (get) Token: 0x06003D98 RID: 15768 RVA: 0x000EE1A8 File Offset: 0x000EC3A8
		// (set) Token: 0x06003D99 RID: 15769 RVA: 0x000EE1C5 File Offset: 0x000EC3C5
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

		// Token: 0x1700141B RID: 5147
		// (get) Token: 0x06003D9A RID: 15770 RVA: 0x000EE1DC File Offset: 0x000EC3DC
		// (set) Token: 0x06003D9B RID: 15771 RVA: 0x000EE1F9 File Offset: 0x000EC3F9
		[XmlAttribute("LoaiDiachinh")]
		[Bindable(true)]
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

		// Token: 0x1700141C RID: 5148
		// (get) Token: 0x06003D9C RID: 15772 RVA: 0x000EE210 File Offset: 0x000EC410
		// (set) Token: 0x06003D9D RID: 15773 RVA: 0x000EE22D File Offset: 0x000EC42D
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

		// Token: 0x1700141D RID: 5149
		// (get) Token: 0x06003D9E RID: 15774 RVA: 0x000EE240 File Offset: 0x000EC440
		// (set) Token: 0x06003D9F RID: 15775 RVA: 0x000EE25D File Offset: 0x000EC45D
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

		// Token: 0x1700141E RID: 5150
		// (get) Token: 0x06003DA0 RID: 15776 RVA: 0x000EE270 File Offset: 0x000EC470
		// (set) Token: 0x06003DA1 RID: 15777 RVA: 0x000EE28D File Offset: 0x000EC48D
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

		// Token: 0x06003DA2 RID: 15778 RVA: 0x000EE2A0 File Offset: 0x000EC4A0
		public new CT GetColumnValue<CT>(string columnName)
		{
			return base.GetColumnValue<CT>(columnName);
		}

		// Token: 0x06003DA3 RID: 15779 RVA: 0x000EE2BC File Offset: 0x000EC4BC
		public object GetColumnValue(string columnName)
		{
			return base.GetColumnValue<object>(columnName);
		}

		// Token: 0x0200020C RID: 524
		public struct Columns
		{
			// Token: 0x04000AEE RID: 2798
			public static string MaDiachinh = "ma_diachinh";

			// Token: 0x04000AEF RID: 2799
			public static string TenDiachinh = "ten_diachinh";

			// Token: 0x04000AF0 RID: 2800
			public static string MaCha = "ma_cha";

			// Token: 0x04000AF1 RID: 2801
			public static string SttHthi = "stt_hthi";

			// Token: 0x04000AF2 RID: 2802
			public static string LoaiDiachinh = "loai_diachinh";

			// Token: 0x04000AF3 RID: 2803
			public static string MotaThem = "mota_them";

			// Token: 0x04000AF4 RID: 2804
			public static string TenDiachinhCaptren = "ten_diachinh_captren";

			// Token: 0x04000AF5 RID: 2805
			public static string TenLoaidiachinh = "ten_loaidiachinh";
		}
	}
}
