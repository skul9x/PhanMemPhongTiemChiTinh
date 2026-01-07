using System;
using System.ComponentModel;
using System.Data;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020002AF RID: 687
	[Serializable]
	public class VDmucDoituongbhyt : ReadOnlyRecord<VDmucDoituongbhyt>, IReadOnlyRecord
	{
		// Token: 0x0600546E RID: 21614 RVA: 0x0014FF10 File Offset: 0x0014E110
		protected static void SetSQLProps()
		{
			VDmucDoituongbhyt.GetTableSchema();
		}

		// Token: 0x17001CC8 RID: 7368
		// (get) Token: 0x0600546F RID: 21615 RVA: 0x0014FF1C File Offset: 0x0014E11C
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

		// Token: 0x06005470 RID: 21616 RVA: 0x0014FF4C File Offset: 0x0014E14C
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

		// Token: 0x06005471 RID: 21617 RVA: 0x00150510 File Offset: 0x0014E710
		public static Query CreateQuery()
		{
			return new Query(VDmucDoituongbhyt.Schema);
		}

		// Token: 0x06005472 RID: 21618 RVA: 0x0015052C File Offset: 0x0014E72C
		public VDmucDoituongbhyt()
		{
			VDmucDoituongbhyt.SetSQLProps();
			this.SetDefaults();
			base.MarkNew();
		}

		// Token: 0x06005473 RID: 21619 RVA: 0x0015054C File Offset: 0x0014E74C
		public VDmucDoituongbhyt(bool useDatabaseDefaults)
		{
			VDmucDoituongbhyt.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06005474 RID: 21620 RVA: 0x00150580 File Offset: 0x0014E780
		public VDmucDoituongbhyt(object keyID)
		{
			VDmucDoituongbhyt.SetSQLProps();
			base.LoadByKey(keyID);
		}

		// Token: 0x06005475 RID: 21621 RVA: 0x00150599 File Offset: 0x0014E799
		public VDmucDoituongbhyt(string columnName, object columnValue)
		{
			VDmucDoituongbhyt.SetSQLProps();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x17001CC9 RID: 7369
		// (get) Token: 0x06005476 RID: 21622 RVA: 0x001505B4 File Offset: 0x0014E7B4
		// (set) Token: 0x06005477 RID: 21623 RVA: 0x001505D1 File Offset: 0x0014E7D1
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

		// Token: 0x17001CCA RID: 7370
		// (get) Token: 0x06005478 RID: 21624 RVA: 0x001505E8 File Offset: 0x0014E7E8
		// (set) Token: 0x06005479 RID: 21625 RVA: 0x00150605 File Offset: 0x0014E805
		[Bindable(true)]
		[XmlAttribute("MaDoituongbhyt")]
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

		// Token: 0x17001CCB RID: 7371
		// (get) Token: 0x0600547A RID: 21626 RVA: 0x00150618 File Offset: 0x0014E818
		// (set) Token: 0x0600547B RID: 21627 RVA: 0x00150635 File Offset: 0x0014E835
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

		// Token: 0x17001CCC RID: 7372
		// (get) Token: 0x0600547C RID: 21628 RVA: 0x00150648 File Offset: 0x0014E848
		// (set) Token: 0x0600547D RID: 21629 RVA: 0x00150665 File Offset: 0x0014E865
		[Bindable(true)]
		[XmlAttribute("MaNhombhyt")]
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

		// Token: 0x17001CCD RID: 7373
		// (get) Token: 0x0600547E RID: 21630 RVA: 0x00150678 File Offset: 0x0014E878
		// (set) Token: 0x0600547F RID: 21631 RVA: 0x00150695 File Offset: 0x0014E895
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

		// Token: 0x17001CCE RID: 7374
		// (get) Token: 0x06005480 RID: 21632 RVA: 0x001506AC File Offset: 0x0014E8AC
		// (set) Token: 0x06005481 RID: 21633 RVA: 0x001506C9 File Offset: 0x0014E8C9
		[XmlAttribute("PhantramBhyt")]
		[Bindable(true)]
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

		// Token: 0x17001CCF RID: 7375
		// (get) Token: 0x06005482 RID: 21634 RVA: 0x001506E0 File Offset: 0x0014E8E0
		// (set) Token: 0x06005483 RID: 21635 RVA: 0x001506FD File Offset: 0x0014E8FD
		[XmlAttribute("LaygiaChung")]
		[Bindable(true)]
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

		// Token: 0x17001CD0 RID: 7376
		// (get) Token: 0x06005484 RID: 21636 RVA: 0x00150714 File Offset: 0x0014E914
		// (set) Token: 0x06005485 RID: 21637 RVA: 0x00150731 File Offset: 0x0014E931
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

		// Token: 0x17001CD1 RID: 7377
		// (get) Token: 0x06005486 RID: 21638 RVA: 0x00150748 File Offset: 0x0014E948
		// (set) Token: 0x06005487 RID: 21639 RVA: 0x00150765 File Offset: 0x0014E965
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

		// Token: 0x17001CD2 RID: 7378
		// (get) Token: 0x06005488 RID: 21640 RVA: 0x00150778 File Offset: 0x0014E978
		// (set) Token: 0x06005489 RID: 21641 RVA: 0x00150795 File Offset: 0x0014E995
		[XmlAttribute("DanhsachQuyenloi")]
		[Bindable(true)]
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

		// Token: 0x17001CD3 RID: 7379
		// (get) Token: 0x0600548A RID: 21642 RVA: 0x001507A8 File Offset: 0x0014E9A8
		// (set) Token: 0x0600548B RID: 21643 RVA: 0x001507C5 File Offset: 0x0014E9C5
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

		// Token: 0x17001CD4 RID: 7380
		// (get) Token: 0x0600548C RID: 21644 RVA: 0x001507D8 File Offset: 0x0014E9D8
		// (set) Token: 0x0600548D RID: 21645 RVA: 0x001507F5 File Offset: 0x0014E9F5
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

		// Token: 0x17001CD5 RID: 7381
		// (get) Token: 0x0600548E RID: 21646 RVA: 0x00150808 File Offset: 0x0014EA08
		// (set) Token: 0x0600548F RID: 21647 RVA: 0x00150825 File Offset: 0x0014EA25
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

		// Token: 0x17001CD6 RID: 7382
		// (get) Token: 0x06005490 RID: 21648 RVA: 0x00150838 File Offset: 0x0014EA38
		// (set) Token: 0x06005491 RID: 21649 RVA: 0x00150855 File Offset: 0x0014EA55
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

		// Token: 0x06005492 RID: 21650 RVA: 0x0015086C File Offset: 0x0014EA6C
		public new CT GetColumnValue<CT>(string columnName)
		{
			return base.GetColumnValue<CT>(columnName);
		}

		// Token: 0x06005493 RID: 21651 RVA: 0x00150888 File Offset: 0x0014EA88
		public object GetColumnValue(string columnName)
		{
			return base.GetColumnValue<object>(columnName);
		}

		// Token: 0x020002B0 RID: 688
		public struct Columns
		{
			// Token: 0x04000FDC RID: 4060
			public static string IdDoituongbhyt = "id_doituongbhyt";

			// Token: 0x04000FDD RID: 4061
			public static string MaDoituongbhyt = "ma_doituongbhyt";

			// Token: 0x04000FDE RID: 4062
			public static string TenDoituongbhyt = "ten_doituongbhyt";

			// Token: 0x04000FDF RID: 4063
			public static string MaNhombhyt = "ma_nhombhyt";

			// Token: 0x04000FE0 RID: 4064
			public static string IdDoituongKcb = "id_doituong_kcb";

			// Token: 0x04000FE1 RID: 4065
			public static string PhantramBhyt = "phantram_bhyt";

			// Token: 0x04000FE2 RID: 4066
			public static string LaygiaChung = "laygia_chung";

			// Token: 0x04000FE3 RID: 4067
			public static string SttHthi = "stt_hthi";

			// Token: 0x04000FE4 RID: 4068
			public static string MotaThem = "mota_them";

			// Token: 0x04000FE5 RID: 4069
			public static string DanhsachQuyenloi = "danhsach_quyenloi";

			// Token: 0x04000FE6 RID: 4070
			public static string TenNhombhyt = "ten_nhombhyt";

			// Token: 0x04000FE7 RID: 4071
			public static string TenDoituongKcb = "ten_doituong_kcb";

			// Token: 0x04000FE8 RID: 4072
			public static string MaDoituongKcb = "ma_doituong_kcb";

			// Token: 0x04000FE9 RID: 4073
			public static string IdLoaidoituongKcb = "id_loaidoituong_kcb";
		}
	}
}
