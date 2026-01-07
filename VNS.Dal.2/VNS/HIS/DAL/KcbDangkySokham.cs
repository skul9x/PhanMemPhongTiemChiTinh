using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000C7 RID: 199
	[Serializable]
	public class KcbDangkySokham : ActiveRecord<KcbDangkySokham>, IActiveRecord, IRecordBase
	{
		// Token: 0x06001A1B RID: 6683 RVA: 0x0006370C File Offset: 0x0006190C
		public KcbDangkySokham()
		{
			KcbDangkySokham.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06001A1C RID: 6684 RVA: 0x0006372B File Offset: 0x0006192B
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06001A1D RID: 6685 RVA: 0x00063738 File Offset: 0x00061938
		public KcbDangkySokham(bool useDatabaseDefaults)
		{
			KcbDangkySokham.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06001A1E RID: 6686 RVA: 0x0006376A File Offset: 0x0006196A
		public KcbDangkySokham(object keyID)
		{
			KcbDangkySokham.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06001A1F RID: 6687 RVA: 0x0006378A File Offset: 0x0006198A
		public KcbDangkySokham(string columnName, object columnValue)
		{
			KcbDangkySokham.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06001A20 RID: 6688 RVA: 0x000637AB File Offset: 0x000619AB
		protected static void SetSQLProps()
		{
			KcbDangkySokham.GetTableSchema();
		}

		// Token: 0x06001A21 RID: 6689 RVA: 0x000637B4 File Offset: 0x000619B4
		public static Query CreateQuery()
		{
			return new Query(KcbDangkySokham.Schema);
		}

		// Token: 0x17000A43 RID: 2627
		// (get) Token: 0x06001A22 RID: 6690 RVA: 0x000637D0 File Offset: 0x000619D0
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<KcbDangkySokham>.BaseSchema == null)
				{
					KcbDangkySokham.SetSQLProps();
				}
				return RecordBase<KcbDangkySokham>.BaseSchema;
			}
		}

		// Token: 0x06001A23 RID: 6691 RVA: 0x000637FC File Offset: 0x000619FC
		private static void GetTableSchema()
		{
			if (!RecordBase<KcbDangkySokham>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("kcb_dangky_sokham", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_sokcb";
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
				tableColumn2.ColumnName = "id_benhnhan";
				tableColumn2.DataType = DbType.Int64;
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
				tableColumn3.ColumnName = "ma_luotkham";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 10;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "ma_sokcb";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 20;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "don_gia";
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
				tableColumn6.ColumnName = "bhyt_chitra";
				tableColumn6.DataType = DbType.Decimal;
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
				tableColumn7.ColumnName = "bnhan_chitra";
				tableColumn7.DataType = DbType.Decimal;
				tableColumn7.MaxLength = 0;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = false;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "ptram_bhyt_goc";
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
				tableColumn9.ColumnName = "ptram_bhyt";
				tableColumn9.DataType = DbType.Decimal;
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
				tableColumn10.ColumnName = "phu_thu";
				tableColumn10.DataType = DbType.Decimal;
				tableColumn10.MaxLength = 0;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = false;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "trangthai_thanhtoan";
				tableColumn11.DataType = DbType.Byte;
				tableColumn11.MaxLength = 0;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = false;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "id_thanhtoan";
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
				tableColumn13.ColumnName = "ngay_thanhtoan";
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
				tableColumn14.ColumnName = "nguoi_thanhtoan";
				tableColumn14.DataType = DbType.String;
				tableColumn14.MaxLength = 30;
				tableColumn14.AutoIncrement = false;
				tableColumn14.IsNullable = true;
				tableColumn14.IsPrimaryKey = false;
				tableColumn14.IsForeignKey = false;
				tableColumn14.IsReadOnly = false;
				tableColumn14.DefaultSetting = "";
				tableColumn14.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn14);
				TableSchema.TableColumn tableColumn15 = new TableSchema.TableColumn(table);
				tableColumn15.ColumnName = "tu_tuc";
				tableColumn15.DataType = DbType.Byte;
				tableColumn15.MaxLength = 0;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = false;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				tableColumn15.DefaultSetting = "";
				tableColumn15.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn15);
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "ma_doituongkcb";
				tableColumn16.DataType = DbType.String;
				tableColumn16.MaxLength = 10;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = false;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				tableColumn16.DefaultSetting = "";
				tableColumn16.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "id_doituongkcb";
				tableColumn17.DataType = DbType.Int16;
				tableColumn17.MaxLength = 0;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = false;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				tableColumn17.DefaultSetting = "";
				tableColumn17.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "id_loaidoituongkcb";
				tableColumn18.DataType = DbType.Byte;
				tableColumn18.MaxLength = 0;
				tableColumn18.AutoIncrement = false;
				tableColumn18.IsNullable = false;
				tableColumn18.IsPrimaryKey = false;
				tableColumn18.IsForeignKey = false;
				tableColumn18.IsReadOnly = false;
				tableColumn18.DefaultSetting = "";
				tableColumn18.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn18);
				TableSchema.TableColumn tableColumn19 = new TableSchema.TableColumn(table);
				tableColumn19.ColumnName = "id_khoakcb";
				tableColumn19.DataType = DbType.Int16;
				tableColumn19.MaxLength = 0;
				tableColumn19.AutoIncrement = false;
				tableColumn19.IsNullable = false;
				tableColumn19.IsPrimaryKey = false;
				tableColumn19.IsForeignKey = false;
				tableColumn19.IsReadOnly = false;
				tableColumn19.DefaultSetting = "";
				tableColumn19.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn19);
				TableSchema.TableColumn tableColumn20 = new TableSchema.TableColumn(table);
				tableColumn20.ColumnName = "id_nhanvien";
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
				tableColumn21.ColumnName = "id_goi";
				tableColumn21.DataType = DbType.Int32;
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
				tableColumn22.ColumnName = "trong_goi";
				tableColumn22.DataType = DbType.Byte;
				tableColumn22.MaxLength = 0;
				tableColumn22.AutoIncrement = false;
				tableColumn22.IsNullable = true;
				tableColumn22.IsPrimaryKey = false;
				tableColumn22.IsForeignKey = false;
				tableColumn22.IsReadOnly = false;
				tableColumn22.DefaultSetting = "";
				tableColumn22.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn22);
				TableSchema.TableColumn tableColumn23 = new TableSchema.TableColumn(table);
				tableColumn23.ColumnName = "nguon_thanhtoan";
				tableColumn23.DataType = DbType.Byte;
				tableColumn23.MaxLength = 0;
				tableColumn23.AutoIncrement = false;
				tableColumn23.IsNullable = true;
				tableColumn23.IsPrimaryKey = false;
				tableColumn23.IsForeignKey = false;
				tableColumn23.IsReadOnly = false;
				tableColumn23.DefaultSetting = "";
				tableColumn23.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn23);
				TableSchema.TableColumn tableColumn24 = new TableSchema.TableColumn(table);
				tableColumn24.ColumnName = "noitru";
				tableColumn24.DataType = DbType.Byte;
				tableColumn24.MaxLength = 0;
				tableColumn24.AutoIncrement = false;
				tableColumn24.IsNullable = true;
				tableColumn24.IsPrimaryKey = false;
				tableColumn24.IsForeignKey = false;
				tableColumn24.IsReadOnly = false;
				tableColumn24.DefaultSetting = "";
				tableColumn24.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn24);
				TableSchema.TableColumn tableColumn25 = new TableSchema.TableColumn(table);
				tableColumn25.ColumnName = "id_lichsu_doituong_Kcb";
				tableColumn25.DataType = DbType.Int64;
				tableColumn25.MaxLength = 0;
				tableColumn25.AutoIncrement = false;
				tableColumn25.IsNullable = true;
				tableColumn25.IsPrimaryKey = false;
				tableColumn25.IsForeignKey = false;
				tableColumn25.IsReadOnly = false;
				tableColumn25.DefaultSetting = "";
				tableColumn25.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn25);
				TableSchema.TableColumn tableColumn26 = new TableSchema.TableColumn(table);
				tableColumn26.ColumnName = "mathe_bhyt";
				tableColumn26.DataType = DbType.String;
				tableColumn26.MaxLength = 30;
				tableColumn26.AutoIncrement = false;
				tableColumn26.IsNullable = true;
				tableColumn26.IsPrimaryKey = false;
				tableColumn26.IsForeignKey = false;
				tableColumn26.IsReadOnly = false;
				tableColumn26.DefaultSetting = "";
				tableColumn26.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn26);
				TableSchema.TableColumn tableColumn27 = new TableSchema.TableColumn(table);
				tableColumn27.ColumnName = "ngay_tao";
				tableColumn27.DataType = DbType.DateTime;
				tableColumn27.MaxLength = 0;
				tableColumn27.AutoIncrement = false;
				tableColumn27.IsNullable = false;
				tableColumn27.IsPrimaryKey = false;
				tableColumn27.IsForeignKey = false;
				tableColumn27.IsReadOnly = false;
				tableColumn27.DefaultSetting = "";
				tableColumn27.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn27);
				TableSchema.TableColumn tableColumn28 = new TableSchema.TableColumn(table);
				tableColumn28.ColumnName = "nguoi_tao";
				tableColumn28.DataType = DbType.String;
				tableColumn28.MaxLength = 30;
				tableColumn28.AutoIncrement = false;
				tableColumn28.IsNullable = false;
				tableColumn28.IsPrimaryKey = false;
				tableColumn28.IsForeignKey = false;
				tableColumn28.IsReadOnly = false;
				tableColumn28.DefaultSetting = "";
				tableColumn28.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn28);
				TableSchema.TableColumn tableColumn29 = new TableSchema.TableColumn(table);
				tableColumn29.ColumnName = "ngay_sua";
				tableColumn29.DataType = DbType.DateTime;
				tableColumn29.MaxLength = 0;
				tableColumn29.AutoIncrement = false;
				tableColumn29.IsNullable = true;
				tableColumn29.IsPrimaryKey = false;
				tableColumn29.IsForeignKey = false;
				tableColumn29.IsReadOnly = false;
				tableColumn29.DefaultSetting = "";
				tableColumn29.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn29);
				TableSchema.TableColumn tableColumn30 = new TableSchema.TableColumn(table);
				tableColumn30.ColumnName = "nguoi_sua";
				tableColumn30.DataType = DbType.String;
				tableColumn30.MaxLength = 30;
				tableColumn30.AutoIncrement = false;
				tableColumn30.IsNullable = true;
				tableColumn30.IsPrimaryKey = false;
				tableColumn30.IsForeignKey = false;
				tableColumn30.IsReadOnly = false;
				tableColumn30.DefaultSetting = "";
				tableColumn30.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn30);
				RecordBase<KcbDangkySokham>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("kcb_dangky_sokham", table);
			}
		}

		// Token: 0x17000A44 RID: 2628
		// (get) Token: 0x06001A24 RID: 6692 RVA: 0x000646E4 File Offset: 0x000628E4
		// (set) Token: 0x06001A25 RID: 6693 RVA: 0x00064701 File Offset: 0x00062901
		[XmlAttribute("IdSokcb")]
		[Bindable(true)]
		public long IdSokcb
		{
			get
			{
				return base.GetColumnValue<long>(KcbDangkySokham.Columns.IdSokcb);
			}
			set
			{
				base.SetColumnValue(KcbDangkySokham.Columns.IdSokcb, value);
			}
		}

		// Token: 0x17000A45 RID: 2629
		// (get) Token: 0x06001A26 RID: 6694 RVA: 0x00064718 File Offset: 0x00062918
		// (set) Token: 0x06001A27 RID: 6695 RVA: 0x00064735 File Offset: 0x00062935
		[XmlAttribute("IdBenhnhan")]
		[Bindable(true)]
		public long IdBenhnhan
		{
			get
			{
				return base.GetColumnValue<long>(KcbDangkySokham.Columns.IdBenhnhan);
			}
			set
			{
				base.SetColumnValue(KcbDangkySokham.Columns.IdBenhnhan, value);
			}
		}

		// Token: 0x17000A46 RID: 2630
		// (get) Token: 0x06001A28 RID: 6696 RVA: 0x0006474C File Offset: 0x0006294C
		// (set) Token: 0x06001A29 RID: 6697 RVA: 0x00064769 File Offset: 0x00062969
		[XmlAttribute("MaLuotkham")]
		[Bindable(true)]
		public string MaLuotkham
		{
			get
			{
				return base.GetColumnValue<string>(KcbDangkySokham.Columns.MaLuotkham);
			}
			set
			{
				base.SetColumnValue(KcbDangkySokham.Columns.MaLuotkham, value);
			}
		}

		// Token: 0x17000A47 RID: 2631
		// (get) Token: 0x06001A2A RID: 6698 RVA: 0x0006477C File Offset: 0x0006297C
		// (set) Token: 0x06001A2B RID: 6699 RVA: 0x00064799 File Offset: 0x00062999
		[Bindable(true)]
		[XmlAttribute("MaSokcb")]
		public string MaSokcb
		{
			get
			{
				return base.GetColumnValue<string>(KcbDangkySokham.Columns.MaSokcb);
			}
			set
			{
				base.SetColumnValue(KcbDangkySokham.Columns.MaSokcb, value);
			}
		}

		// Token: 0x17000A48 RID: 2632
		// (get) Token: 0x06001A2C RID: 6700 RVA: 0x000647AC File Offset: 0x000629AC
		// (set) Token: 0x06001A2D RID: 6701 RVA: 0x000647C9 File Offset: 0x000629C9
		[XmlAttribute("DonGia")]
		[Bindable(true)]
		public decimal DonGia
		{
			get
			{
				return base.GetColumnValue<decimal>(KcbDangkySokham.Columns.DonGia);
			}
			set
			{
				base.SetColumnValue(KcbDangkySokham.Columns.DonGia, value);
			}
		}

		// Token: 0x17000A49 RID: 2633
		// (get) Token: 0x06001A2E RID: 6702 RVA: 0x000647E0 File Offset: 0x000629E0
		// (set) Token: 0x06001A2F RID: 6703 RVA: 0x000647FD File Offset: 0x000629FD
		[XmlAttribute("BhytChitra")]
		[Bindable(true)]
		public decimal BhytChitra
		{
			get
			{
				return base.GetColumnValue<decimal>(KcbDangkySokham.Columns.BhytChitra);
			}
			set
			{
				base.SetColumnValue(KcbDangkySokham.Columns.BhytChitra, value);
			}
		}

		// Token: 0x17000A4A RID: 2634
		// (get) Token: 0x06001A30 RID: 6704 RVA: 0x00064814 File Offset: 0x00062A14
		// (set) Token: 0x06001A31 RID: 6705 RVA: 0x00064831 File Offset: 0x00062A31
		[Bindable(true)]
		[XmlAttribute("BnhanChitra")]
		public decimal BnhanChitra
		{
			get
			{
				return base.GetColumnValue<decimal>(KcbDangkySokham.Columns.BnhanChitra);
			}
			set
			{
				base.SetColumnValue(KcbDangkySokham.Columns.BnhanChitra, value);
			}
		}

		// Token: 0x17000A4B RID: 2635
		// (get) Token: 0x06001A32 RID: 6706 RVA: 0x00064848 File Offset: 0x00062A48
		// (set) Token: 0x06001A33 RID: 6707 RVA: 0x00064865 File Offset: 0x00062A65
		[XmlAttribute("PtramBhytGoc")]
		[Bindable(true)]
		public decimal PtramBhytGoc
		{
			get
			{
				return base.GetColumnValue<decimal>(KcbDangkySokham.Columns.PtramBhytGoc);
			}
			set
			{
				base.SetColumnValue(KcbDangkySokham.Columns.PtramBhytGoc, value);
			}
		}

		// Token: 0x17000A4C RID: 2636
		// (get) Token: 0x06001A34 RID: 6708 RVA: 0x0006487C File Offset: 0x00062A7C
		// (set) Token: 0x06001A35 RID: 6709 RVA: 0x00064899 File Offset: 0x00062A99
		[XmlAttribute("PtramBhyt")]
		[Bindable(true)]
		public decimal PtramBhyt
		{
			get
			{
				return base.GetColumnValue<decimal>(KcbDangkySokham.Columns.PtramBhyt);
			}
			set
			{
				base.SetColumnValue(KcbDangkySokham.Columns.PtramBhyt, value);
			}
		}

		// Token: 0x17000A4D RID: 2637
		// (get) Token: 0x06001A36 RID: 6710 RVA: 0x000648B0 File Offset: 0x00062AB0
		// (set) Token: 0x06001A37 RID: 6711 RVA: 0x000648CD File Offset: 0x00062ACD
		[Bindable(true)]
		[XmlAttribute("PhuThu")]
		public decimal PhuThu
		{
			get
			{
				return base.GetColumnValue<decimal>(KcbDangkySokham.Columns.PhuThu);
			}
			set
			{
				base.SetColumnValue(KcbDangkySokham.Columns.PhuThu, value);
			}
		}

		// Token: 0x17000A4E RID: 2638
		// (get) Token: 0x06001A38 RID: 6712 RVA: 0x000648E4 File Offset: 0x00062AE4
		// (set) Token: 0x06001A39 RID: 6713 RVA: 0x00064901 File Offset: 0x00062B01
		[XmlAttribute("TrangthaiThanhtoan")]
		[Bindable(true)]
		public byte TrangthaiThanhtoan
		{
			get
			{
				return base.GetColumnValue<byte>(KcbDangkySokham.Columns.TrangthaiThanhtoan);
			}
			set
			{
				base.SetColumnValue(KcbDangkySokham.Columns.TrangthaiThanhtoan, value);
			}
		}

		// Token: 0x17000A4F RID: 2639
		// (get) Token: 0x06001A3A RID: 6714 RVA: 0x00064918 File Offset: 0x00062B18
		// (set) Token: 0x06001A3B RID: 6715 RVA: 0x00064935 File Offset: 0x00062B35
		[Bindable(true)]
		[XmlAttribute("IdThanhtoan")]
		public long? IdThanhtoan
		{
			get
			{
				return base.GetColumnValue<long?>(KcbDangkySokham.Columns.IdThanhtoan);
			}
			set
			{
				base.SetColumnValue(KcbDangkySokham.Columns.IdThanhtoan, value);
			}
		}

		// Token: 0x17000A50 RID: 2640
		// (get) Token: 0x06001A3C RID: 6716 RVA: 0x0006494C File Offset: 0x00062B4C
		// (set) Token: 0x06001A3D RID: 6717 RVA: 0x00064969 File Offset: 0x00062B69
		[XmlAttribute("NgayThanhtoan")]
		[Bindable(true)]
		public DateTime? NgayThanhtoan
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbDangkySokham.Columns.NgayThanhtoan);
			}
			set
			{
				base.SetColumnValue(KcbDangkySokham.Columns.NgayThanhtoan, value);
			}
		}

		// Token: 0x17000A51 RID: 2641
		// (get) Token: 0x06001A3E RID: 6718 RVA: 0x00064980 File Offset: 0x00062B80
		// (set) Token: 0x06001A3F RID: 6719 RVA: 0x0006499D File Offset: 0x00062B9D
		[Bindable(true)]
		[XmlAttribute("NguoiThanhtoan")]
		public string NguoiThanhtoan
		{
			get
			{
				return base.GetColumnValue<string>(KcbDangkySokham.Columns.NguoiThanhtoan);
			}
			set
			{
				base.SetColumnValue(KcbDangkySokham.Columns.NguoiThanhtoan, value);
			}
		}

		// Token: 0x17000A52 RID: 2642
		// (get) Token: 0x06001A40 RID: 6720 RVA: 0x000649B0 File Offset: 0x00062BB0
		// (set) Token: 0x06001A41 RID: 6721 RVA: 0x000649CD File Offset: 0x00062BCD
		[XmlAttribute("TuTuc")]
		[Bindable(true)]
		public byte TuTuc
		{
			get
			{
				return base.GetColumnValue<byte>(KcbDangkySokham.Columns.TuTuc);
			}
			set
			{
				base.SetColumnValue(KcbDangkySokham.Columns.TuTuc, value);
			}
		}

		// Token: 0x17000A53 RID: 2643
		// (get) Token: 0x06001A42 RID: 6722 RVA: 0x000649E4 File Offset: 0x00062BE4
		// (set) Token: 0x06001A43 RID: 6723 RVA: 0x00064A01 File Offset: 0x00062C01
		[Bindable(true)]
		[XmlAttribute("MaDoituongkcb")]
		public string MaDoituongkcb
		{
			get
			{
				return base.GetColumnValue<string>(KcbDangkySokham.Columns.MaDoituongkcb);
			}
			set
			{
				base.SetColumnValue(KcbDangkySokham.Columns.MaDoituongkcb, value);
			}
		}

		// Token: 0x17000A54 RID: 2644
		// (get) Token: 0x06001A44 RID: 6724 RVA: 0x00064A14 File Offset: 0x00062C14
		// (set) Token: 0x06001A45 RID: 6725 RVA: 0x00064A31 File Offset: 0x00062C31
		[Bindable(true)]
		[XmlAttribute("IdDoituongkcb")]
		public short IdDoituongkcb
		{
			get
			{
				return base.GetColumnValue<short>(KcbDangkySokham.Columns.IdDoituongkcb);
			}
			set
			{
				base.SetColumnValue(KcbDangkySokham.Columns.IdDoituongkcb, value);
			}
		}

		// Token: 0x17000A55 RID: 2645
		// (get) Token: 0x06001A46 RID: 6726 RVA: 0x00064A48 File Offset: 0x00062C48
		// (set) Token: 0x06001A47 RID: 6727 RVA: 0x00064A65 File Offset: 0x00062C65
		[XmlAttribute("IdLoaidoituongkcb")]
		[Bindable(true)]
		public byte IdLoaidoituongkcb
		{
			get
			{
				return base.GetColumnValue<byte>(KcbDangkySokham.Columns.IdLoaidoituongkcb);
			}
			set
			{
				base.SetColumnValue(KcbDangkySokham.Columns.IdLoaidoituongkcb, value);
			}
		}

		// Token: 0x17000A56 RID: 2646
		// (get) Token: 0x06001A48 RID: 6728 RVA: 0x00064A7C File Offset: 0x00062C7C
		// (set) Token: 0x06001A49 RID: 6729 RVA: 0x00064A99 File Offset: 0x00062C99
		[Bindable(true)]
		[XmlAttribute("IdKhoakcb")]
		public short IdKhoakcb
		{
			get
			{
				return base.GetColumnValue<short>(KcbDangkySokham.Columns.IdKhoakcb);
			}
			set
			{
				base.SetColumnValue(KcbDangkySokham.Columns.IdKhoakcb, value);
			}
		}

		// Token: 0x17000A57 RID: 2647
		// (get) Token: 0x06001A4A RID: 6730 RVA: 0x00064AB0 File Offset: 0x00062CB0
		// (set) Token: 0x06001A4B RID: 6731 RVA: 0x00064ACD File Offset: 0x00062CCD
		[XmlAttribute("IdNhanvien")]
		[Bindable(true)]
		public short? IdNhanvien
		{
			get
			{
				return base.GetColumnValue<short?>(KcbDangkySokham.Columns.IdNhanvien);
			}
			set
			{
				base.SetColumnValue(KcbDangkySokham.Columns.IdNhanvien, value);
			}
		}

		// Token: 0x17000A58 RID: 2648
		// (get) Token: 0x06001A4C RID: 6732 RVA: 0x00064AE4 File Offset: 0x00062CE4
		// (set) Token: 0x06001A4D RID: 6733 RVA: 0x00064B01 File Offset: 0x00062D01
		[Bindable(true)]
		[XmlAttribute("IdGoi")]
		public int? IdGoi
		{
			get
			{
				return base.GetColumnValue<int?>(KcbDangkySokham.Columns.IdGoi);
			}
			set
			{
				base.SetColumnValue(KcbDangkySokham.Columns.IdGoi, value);
			}
		}

		// Token: 0x17000A59 RID: 2649
		// (get) Token: 0x06001A4E RID: 6734 RVA: 0x00064B18 File Offset: 0x00062D18
		// (set) Token: 0x06001A4F RID: 6735 RVA: 0x00064B35 File Offset: 0x00062D35
		[Bindable(true)]
		[XmlAttribute("TrongGoi")]
		public byte? TrongGoi
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbDangkySokham.Columns.TrongGoi);
			}
			set
			{
				base.SetColumnValue(KcbDangkySokham.Columns.TrongGoi, value);
			}
		}

		// Token: 0x17000A5A RID: 2650
		// (get) Token: 0x06001A50 RID: 6736 RVA: 0x00064B4C File Offset: 0x00062D4C
		// (set) Token: 0x06001A51 RID: 6737 RVA: 0x00064B69 File Offset: 0x00062D69
		[XmlAttribute("NguonThanhtoan")]
		[Bindable(true)]
		public byte? NguonThanhtoan
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbDangkySokham.Columns.NguonThanhtoan);
			}
			set
			{
				base.SetColumnValue(KcbDangkySokham.Columns.NguonThanhtoan, value);
			}
		}

		// Token: 0x17000A5B RID: 2651
		// (get) Token: 0x06001A52 RID: 6738 RVA: 0x00064B80 File Offset: 0x00062D80
		// (set) Token: 0x06001A53 RID: 6739 RVA: 0x00064B9D File Offset: 0x00062D9D
		[XmlAttribute("Noitru")]
		[Bindable(true)]
		public byte? Noitru
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbDangkySokham.Columns.Noitru);
			}
			set
			{
				base.SetColumnValue(KcbDangkySokham.Columns.Noitru, value);
			}
		}

		// Token: 0x17000A5C RID: 2652
		// (get) Token: 0x06001A54 RID: 6740 RVA: 0x00064BB4 File Offset: 0x00062DB4
		// (set) Token: 0x06001A55 RID: 6741 RVA: 0x00064BD1 File Offset: 0x00062DD1
		[Bindable(true)]
		[XmlAttribute("IdLichsuDoituongKcb")]
		public long? IdLichsuDoituongKcb
		{
			get
			{
				return base.GetColumnValue<long?>(KcbDangkySokham.Columns.IdLichsuDoituongKcb);
			}
			set
			{
				base.SetColumnValue(KcbDangkySokham.Columns.IdLichsuDoituongKcb, value);
			}
		}

		// Token: 0x17000A5D RID: 2653
		// (get) Token: 0x06001A56 RID: 6742 RVA: 0x00064BE8 File Offset: 0x00062DE8
		// (set) Token: 0x06001A57 RID: 6743 RVA: 0x00064C05 File Offset: 0x00062E05
		[Bindable(true)]
		[XmlAttribute("MatheBhyt")]
		public string MatheBhyt
		{
			get
			{
				return base.GetColumnValue<string>(KcbDangkySokham.Columns.MatheBhyt);
			}
			set
			{
				base.SetColumnValue(KcbDangkySokham.Columns.MatheBhyt, value);
			}
		}

		// Token: 0x17000A5E RID: 2654
		// (get) Token: 0x06001A58 RID: 6744 RVA: 0x00064C18 File Offset: 0x00062E18
		// (set) Token: 0x06001A59 RID: 6745 RVA: 0x00064C35 File Offset: 0x00062E35
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
		public DateTime NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime>(KcbDangkySokham.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(KcbDangkySokham.Columns.NgayTao, value);
			}
		}

		// Token: 0x17000A5F RID: 2655
		// (get) Token: 0x06001A5A RID: 6746 RVA: 0x00064C4C File Offset: 0x00062E4C
		// (set) Token: 0x06001A5B RID: 6747 RVA: 0x00064C69 File Offset: 0x00062E69
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(KcbDangkySokham.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(KcbDangkySokham.Columns.NguoiTao, value);
			}
		}

		// Token: 0x17000A60 RID: 2656
		// (get) Token: 0x06001A5C RID: 6748 RVA: 0x00064C7C File Offset: 0x00062E7C
		// (set) Token: 0x06001A5D RID: 6749 RVA: 0x00064C99 File Offset: 0x00062E99
		[Bindable(true)]
		[XmlAttribute("NgaySua")]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbDangkySokham.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(KcbDangkySokham.Columns.NgaySua, value);
			}
		}

		// Token: 0x17000A61 RID: 2657
		// (get) Token: 0x06001A5E RID: 6750 RVA: 0x00064CB0 File Offset: 0x00062EB0
		// (set) Token: 0x06001A5F RID: 6751 RVA: 0x00064CCD File Offset: 0x00062ECD
		[Bindable(true)]
		[XmlAttribute("NguoiSua")]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(KcbDangkySokham.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(KcbDangkySokham.Columns.NguoiSua, value);
			}
		}

		// Token: 0x06001A60 RID: 6752 RVA: 0x00064CE0 File Offset: 0x00062EE0
		public static void Insert(long varIdBenhnhan, string varMaLuotkham, string varMaSokcb, decimal varDonGia, decimal varBhytChitra, decimal varBnhanChitra, decimal varPtramBhytGoc, decimal varPtramBhyt, decimal varPhuThu, byte varTrangthaiThanhtoan, long? varIdThanhtoan, DateTime? varNgayThanhtoan, string varNguoiThanhtoan, byte varTuTuc, string varMaDoituongkcb, short varIdDoituongkcb, byte varIdLoaidoituongkcb, short varIdKhoakcb, short? varIdNhanvien, int? varIdGoi, byte? varTrongGoi, byte? varNguonThanhtoan, byte? varNoitru, long? varIdLichsuDoituongKcb, string varMatheBhyt, DateTime varNgayTao, string varNguoiTao, DateTime? varNgaySua, string varNguoiSua)
		{
			KcbDangkySokham kcbDangkySokham = new KcbDangkySokham();
			kcbDangkySokham.IdBenhnhan = varIdBenhnhan;
			kcbDangkySokham.MaLuotkham = varMaLuotkham;
			kcbDangkySokham.MaSokcb = varMaSokcb;
			kcbDangkySokham.DonGia = varDonGia;
			kcbDangkySokham.BhytChitra = varBhytChitra;
			kcbDangkySokham.BnhanChitra = varBnhanChitra;
			kcbDangkySokham.PtramBhytGoc = varPtramBhytGoc;
			kcbDangkySokham.PtramBhyt = varPtramBhyt;
			kcbDangkySokham.PhuThu = varPhuThu;
			kcbDangkySokham.TrangthaiThanhtoan = varTrangthaiThanhtoan;
			kcbDangkySokham.IdThanhtoan = varIdThanhtoan;
			kcbDangkySokham.NgayThanhtoan = varNgayThanhtoan;
			kcbDangkySokham.NguoiThanhtoan = varNguoiThanhtoan;
			kcbDangkySokham.TuTuc = varTuTuc;
			kcbDangkySokham.MaDoituongkcb = varMaDoituongkcb;
			kcbDangkySokham.IdDoituongkcb = varIdDoituongkcb;
			kcbDangkySokham.IdLoaidoituongkcb = varIdLoaidoituongkcb;
			kcbDangkySokham.IdKhoakcb = varIdKhoakcb;
			kcbDangkySokham.IdNhanvien = varIdNhanvien;
			kcbDangkySokham.IdGoi = varIdGoi;
			kcbDangkySokham.TrongGoi = varTrongGoi;
			kcbDangkySokham.NguonThanhtoan = varNguonThanhtoan;
			kcbDangkySokham.Noitru = varNoitru;
			kcbDangkySokham.IdLichsuDoituongKcb = varIdLichsuDoituongKcb;
			kcbDangkySokham.MatheBhyt = varMatheBhyt;
			kcbDangkySokham.NgayTao = varNgayTao;
			kcbDangkySokham.NguoiTao = varNguoiTao;
			kcbDangkySokham.NgaySua = varNgaySua;
			kcbDangkySokham.NguoiSua = varNguoiSua;
			if (HttpContext.Current != null)
			{
				kcbDangkySokham.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbDangkySokham.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06001A61 RID: 6753 RVA: 0x00064E34 File Offset: 0x00063034
		public static void Update(long varIdSokcb, long varIdBenhnhan, string varMaLuotkham, string varMaSokcb, decimal varDonGia, decimal varBhytChitra, decimal varBnhanChitra, decimal varPtramBhytGoc, decimal varPtramBhyt, decimal varPhuThu, byte varTrangthaiThanhtoan, long? varIdThanhtoan, DateTime? varNgayThanhtoan, string varNguoiThanhtoan, byte varTuTuc, string varMaDoituongkcb, short varIdDoituongkcb, byte varIdLoaidoituongkcb, short varIdKhoakcb, short? varIdNhanvien, int? varIdGoi, byte? varTrongGoi, byte? varNguonThanhtoan, byte? varNoitru, long? varIdLichsuDoituongKcb, string varMatheBhyt, DateTime varNgayTao, string varNguoiTao, DateTime? varNgaySua, string varNguoiSua)
		{
			KcbDangkySokham kcbDangkySokham = new KcbDangkySokham();
			kcbDangkySokham.IdSokcb = varIdSokcb;
			kcbDangkySokham.IdBenhnhan = varIdBenhnhan;
			kcbDangkySokham.MaLuotkham = varMaLuotkham;
			kcbDangkySokham.MaSokcb = varMaSokcb;
			kcbDangkySokham.DonGia = varDonGia;
			kcbDangkySokham.BhytChitra = varBhytChitra;
			kcbDangkySokham.BnhanChitra = varBnhanChitra;
			kcbDangkySokham.PtramBhytGoc = varPtramBhytGoc;
			kcbDangkySokham.PtramBhyt = varPtramBhyt;
			kcbDangkySokham.PhuThu = varPhuThu;
			kcbDangkySokham.TrangthaiThanhtoan = varTrangthaiThanhtoan;
			kcbDangkySokham.IdThanhtoan = varIdThanhtoan;
			kcbDangkySokham.NgayThanhtoan = varNgayThanhtoan;
			kcbDangkySokham.NguoiThanhtoan = varNguoiThanhtoan;
			kcbDangkySokham.TuTuc = varTuTuc;
			kcbDangkySokham.MaDoituongkcb = varMaDoituongkcb;
			kcbDangkySokham.IdDoituongkcb = varIdDoituongkcb;
			kcbDangkySokham.IdLoaidoituongkcb = varIdLoaidoituongkcb;
			kcbDangkySokham.IdKhoakcb = varIdKhoakcb;
			kcbDangkySokham.IdNhanvien = varIdNhanvien;
			kcbDangkySokham.IdGoi = varIdGoi;
			kcbDangkySokham.TrongGoi = varTrongGoi;
			kcbDangkySokham.NguonThanhtoan = varNguonThanhtoan;
			kcbDangkySokham.Noitru = varNoitru;
			kcbDangkySokham.IdLichsuDoituongKcb = varIdLichsuDoituongKcb;
			kcbDangkySokham.MatheBhyt = varMatheBhyt;
			kcbDangkySokham.NgayTao = varNgayTao;
			kcbDangkySokham.NguoiTao = varNguoiTao;
			kcbDangkySokham.NgaySua = varNgaySua;
			kcbDangkySokham.NguoiSua = varNguoiSua;
			kcbDangkySokham.IsNew = false;
			if (HttpContext.Current != null)
			{
				kcbDangkySokham.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbDangkySokham.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000A62 RID: 2658
		// (get) Token: 0x06001A62 RID: 6754 RVA: 0x00064F9C File Offset: 0x0006319C
		public static TableSchema.TableColumn IdSokcbColumn
		{
			get
			{
				return KcbDangkySokham.Schema.Columns[0];
			}
		}

		// Token: 0x17000A63 RID: 2659
		// (get) Token: 0x06001A63 RID: 6755 RVA: 0x00064FC0 File Offset: 0x000631C0
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return KcbDangkySokham.Schema.Columns[1];
			}
		}

		// Token: 0x17000A64 RID: 2660
		// (get) Token: 0x06001A64 RID: 6756 RVA: 0x00064FE4 File Offset: 0x000631E4
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return KcbDangkySokham.Schema.Columns[2];
			}
		}

		// Token: 0x17000A65 RID: 2661
		// (get) Token: 0x06001A65 RID: 6757 RVA: 0x00065008 File Offset: 0x00063208
		public static TableSchema.TableColumn MaSokcbColumn
		{
			get
			{
				return KcbDangkySokham.Schema.Columns[3];
			}
		}

		// Token: 0x17000A66 RID: 2662
		// (get) Token: 0x06001A66 RID: 6758 RVA: 0x0006502C File Offset: 0x0006322C
		public static TableSchema.TableColumn DonGiaColumn
		{
			get
			{
				return KcbDangkySokham.Schema.Columns[4];
			}
		}

		// Token: 0x17000A67 RID: 2663
		// (get) Token: 0x06001A67 RID: 6759 RVA: 0x00065050 File Offset: 0x00063250
		public static TableSchema.TableColumn BhytChitraColumn
		{
			get
			{
				return KcbDangkySokham.Schema.Columns[5];
			}
		}

		// Token: 0x17000A68 RID: 2664
		// (get) Token: 0x06001A68 RID: 6760 RVA: 0x00065074 File Offset: 0x00063274
		public static TableSchema.TableColumn BnhanChitraColumn
		{
			get
			{
				return KcbDangkySokham.Schema.Columns[6];
			}
		}

		// Token: 0x17000A69 RID: 2665
		// (get) Token: 0x06001A69 RID: 6761 RVA: 0x00065098 File Offset: 0x00063298
		public static TableSchema.TableColumn PtramBhytGocColumn
		{
			get
			{
				return KcbDangkySokham.Schema.Columns[7];
			}
		}

		// Token: 0x17000A6A RID: 2666
		// (get) Token: 0x06001A6A RID: 6762 RVA: 0x000650BC File Offset: 0x000632BC
		public static TableSchema.TableColumn PtramBhytColumn
		{
			get
			{
				return KcbDangkySokham.Schema.Columns[8];
			}
		}

		// Token: 0x17000A6B RID: 2667
		// (get) Token: 0x06001A6B RID: 6763 RVA: 0x000650E0 File Offset: 0x000632E0
		public static TableSchema.TableColumn PhuThuColumn
		{
			get
			{
				return KcbDangkySokham.Schema.Columns[9];
			}
		}

		// Token: 0x17000A6C RID: 2668
		// (get) Token: 0x06001A6C RID: 6764 RVA: 0x00065104 File Offset: 0x00063304
		public static TableSchema.TableColumn TrangthaiThanhtoanColumn
		{
			get
			{
				return KcbDangkySokham.Schema.Columns[10];
			}
		}

		// Token: 0x17000A6D RID: 2669
		// (get) Token: 0x06001A6D RID: 6765 RVA: 0x00065128 File Offset: 0x00063328
		public static TableSchema.TableColumn IdThanhtoanColumn
		{
			get
			{
				return KcbDangkySokham.Schema.Columns[11];
			}
		}

		// Token: 0x17000A6E RID: 2670
		// (get) Token: 0x06001A6E RID: 6766 RVA: 0x0006514C File Offset: 0x0006334C
		public static TableSchema.TableColumn NgayThanhtoanColumn
		{
			get
			{
				return KcbDangkySokham.Schema.Columns[12];
			}
		}

		// Token: 0x17000A6F RID: 2671
		// (get) Token: 0x06001A6F RID: 6767 RVA: 0x00065170 File Offset: 0x00063370
		public static TableSchema.TableColumn NguoiThanhtoanColumn
		{
			get
			{
				return KcbDangkySokham.Schema.Columns[13];
			}
		}

		// Token: 0x17000A70 RID: 2672
		// (get) Token: 0x06001A70 RID: 6768 RVA: 0x00065194 File Offset: 0x00063394
		public static TableSchema.TableColumn TuTucColumn
		{
			get
			{
				return KcbDangkySokham.Schema.Columns[14];
			}
		}

		// Token: 0x17000A71 RID: 2673
		// (get) Token: 0x06001A71 RID: 6769 RVA: 0x000651B8 File Offset: 0x000633B8
		public static TableSchema.TableColumn MaDoituongkcbColumn
		{
			get
			{
				return KcbDangkySokham.Schema.Columns[15];
			}
		}

		// Token: 0x17000A72 RID: 2674
		// (get) Token: 0x06001A72 RID: 6770 RVA: 0x000651DC File Offset: 0x000633DC
		public static TableSchema.TableColumn IdDoituongkcbColumn
		{
			get
			{
				return KcbDangkySokham.Schema.Columns[16];
			}
		}

		// Token: 0x17000A73 RID: 2675
		// (get) Token: 0x06001A73 RID: 6771 RVA: 0x00065200 File Offset: 0x00063400
		public static TableSchema.TableColumn IdLoaidoituongkcbColumn
		{
			get
			{
				return KcbDangkySokham.Schema.Columns[17];
			}
		}

		// Token: 0x17000A74 RID: 2676
		// (get) Token: 0x06001A74 RID: 6772 RVA: 0x00065224 File Offset: 0x00063424
		public static TableSchema.TableColumn IdKhoakcbColumn
		{
			get
			{
				return KcbDangkySokham.Schema.Columns[18];
			}
		}

		// Token: 0x17000A75 RID: 2677
		// (get) Token: 0x06001A75 RID: 6773 RVA: 0x00065248 File Offset: 0x00063448
		public static TableSchema.TableColumn IdNhanvienColumn
		{
			get
			{
				return KcbDangkySokham.Schema.Columns[19];
			}
		}

		// Token: 0x17000A76 RID: 2678
		// (get) Token: 0x06001A76 RID: 6774 RVA: 0x0006526C File Offset: 0x0006346C
		public static TableSchema.TableColumn IdGoiColumn
		{
			get
			{
				return KcbDangkySokham.Schema.Columns[20];
			}
		}

		// Token: 0x17000A77 RID: 2679
		// (get) Token: 0x06001A77 RID: 6775 RVA: 0x00065290 File Offset: 0x00063490
		public static TableSchema.TableColumn TrongGoiColumn
		{
			get
			{
				return KcbDangkySokham.Schema.Columns[21];
			}
		}

		// Token: 0x17000A78 RID: 2680
		// (get) Token: 0x06001A78 RID: 6776 RVA: 0x000652B4 File Offset: 0x000634B4
		public static TableSchema.TableColumn NguonThanhtoanColumn
		{
			get
			{
				return KcbDangkySokham.Schema.Columns[22];
			}
		}

		// Token: 0x17000A79 RID: 2681
		// (get) Token: 0x06001A79 RID: 6777 RVA: 0x000652D8 File Offset: 0x000634D8
		public static TableSchema.TableColumn NoitruColumn
		{
			get
			{
				return KcbDangkySokham.Schema.Columns[23];
			}
		}

		// Token: 0x17000A7A RID: 2682
		// (get) Token: 0x06001A7A RID: 6778 RVA: 0x000652FC File Offset: 0x000634FC
		public static TableSchema.TableColumn IdLichsuDoituongKcbColumn
		{
			get
			{
				return KcbDangkySokham.Schema.Columns[24];
			}
		}

		// Token: 0x17000A7B RID: 2683
		// (get) Token: 0x06001A7B RID: 6779 RVA: 0x00065320 File Offset: 0x00063520
		public static TableSchema.TableColumn MatheBhytColumn
		{
			get
			{
				return KcbDangkySokham.Schema.Columns[25];
			}
		}

		// Token: 0x17000A7C RID: 2684
		// (get) Token: 0x06001A7C RID: 6780 RVA: 0x00065344 File Offset: 0x00063544
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return KcbDangkySokham.Schema.Columns[26];
			}
		}

		// Token: 0x17000A7D RID: 2685
		// (get) Token: 0x06001A7D RID: 6781 RVA: 0x00065368 File Offset: 0x00063568
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return KcbDangkySokham.Schema.Columns[27];
			}
		}

		// Token: 0x17000A7E RID: 2686
		// (get) Token: 0x06001A7E RID: 6782 RVA: 0x0006538C File Offset: 0x0006358C
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return KcbDangkySokham.Schema.Columns[28];
			}
		}

		// Token: 0x17000A7F RID: 2687
		// (get) Token: 0x06001A7F RID: 6783 RVA: 0x000653B0 File Offset: 0x000635B0
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return KcbDangkySokham.Schema.Columns[29];
			}
		}

		// Token: 0x06001A80 RID: 6784 RVA: 0x000653D4 File Offset: 0x000635D4
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06001A81 RID: 6785 RVA: 0x000653EC File Offset: 0x000635EC
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06001A82 RID: 6786 RVA: 0x00065404 File Offset: 0x00063604
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06001A83 RID: 6787 RVA: 0x0006540C File Offset: 0x0006360C
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001A84 RID: 6788 RVA: 0x00065415 File Offset: 0x00063615
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001A85 RID: 6789 RVA: 0x0006541E File Offset: 0x0006361E
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001A86 RID: 6790 RVA: 0x00065428 File Offset: 0x00063628
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06001A87 RID: 6791 RVA: 0x00065440 File Offset: 0x00063640
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06001A88 RID: 6792 RVA: 0x00065458 File Offset: 0x00063658
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06001A89 RID: 6793 RVA: 0x00065470 File Offset: 0x00063670
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06001A8A RID: 6794 RVA: 0x00065488 File Offset: 0x00063688
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06001A8B RID: 6795 RVA: 0x000654A0 File Offset: 0x000636A0
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06001A8C RID: 6796 RVA: 0x000654B7 File Offset: 0x000636B7
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06001A8D RID: 6797 RVA: 0x000654BF File Offset: 0x000636BF
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06001A8E RID: 6798 RVA: 0x000654C7 File Offset: 0x000636C7
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06001A8F RID: 6799 RVA: 0x000654D0 File Offset: 0x000636D0
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06001A90 RID: 6800 RVA: 0x000654E8 File Offset: 0x000636E8
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06001A91 RID: 6801 RVA: 0x00065500 File Offset: 0x00063700
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06001A92 RID: 6802 RVA: 0x00065518 File Offset: 0x00063718
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06001A93 RID: 6803 RVA: 0x0006552F File Offset: 0x0006372F
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06001A94 RID: 6804 RVA: 0x0006553C File Offset: 0x0006373C
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06001A95 RID: 6805 RVA: 0x00065554 File Offset: 0x00063754
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06001A96 RID: 6806 RVA: 0x0006556C File Offset: 0x0006376C
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06001A97 RID: 6807 RVA: 0x00065584 File Offset: 0x00063784
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06001A98 RID: 6808 RVA: 0x0006559C File Offset: 0x0006379C
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06001A99 RID: 6809 RVA: 0x000655B4 File Offset: 0x000637B4
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06001A9A RID: 6810 RVA: 0x000655C0 File Offset: 0x000637C0
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06001A9B RID: 6811 RVA: 0x000655D7 File Offset: 0x000637D7
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06001A9C RID: 6812 RVA: 0x000655E0 File Offset: 0x000637E0
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06001A9D RID: 6813 RVA: 0x000655EC File Offset: 0x000637EC
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06001A9E RID: 6814 RVA: 0x00065603 File Offset: 0x00063803
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06001A9F RID: 6815 RVA: 0x0006560B File Offset: 0x0006380B
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06001AA0 RID: 6816 RVA: 0x00065613 File Offset: 0x00063813
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06001AA1 RID: 6817 RVA: 0x0006561C File Offset: 0x0006381C
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06001AA2 RID: 6818 RVA: 0x00065633 File Offset: 0x00063833
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06001AA3 RID: 6819 RVA: 0x0006563C File Offset: 0x0006383C
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06001AA4 RID: 6820 RVA: 0x00065653 File Offset: 0x00063853
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06001AA5 RID: 6821 RVA: 0x0006565C File Offset: 0x0006385C
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06001AA6 RID: 6822 RVA: 0x00065674 File Offset: 0x00063874
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06001AA7 RID: 6823 RVA: 0x0006568C File Offset: 0x0006388C
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020000C8 RID: 200
		public struct Columns
		{
			// Token: 0x040005CE RID: 1486
			public static string IdSokcb = "id_sokcb";

			// Token: 0x040005CF RID: 1487
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x040005D0 RID: 1488
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x040005D1 RID: 1489
			public static string MaSokcb = "ma_sokcb";

			// Token: 0x040005D2 RID: 1490
			public static string DonGia = "don_gia";

			// Token: 0x040005D3 RID: 1491
			public static string BhytChitra = "bhyt_chitra";

			// Token: 0x040005D4 RID: 1492
			public static string BnhanChitra = "bnhan_chitra";

			// Token: 0x040005D5 RID: 1493
			public static string PtramBhytGoc = "ptram_bhyt_goc";

			// Token: 0x040005D6 RID: 1494
			public static string PtramBhyt = "ptram_bhyt";

			// Token: 0x040005D7 RID: 1495
			public static string PhuThu = "phu_thu";

			// Token: 0x040005D8 RID: 1496
			public static string TrangthaiThanhtoan = "trangthai_thanhtoan";

			// Token: 0x040005D9 RID: 1497
			public static string IdThanhtoan = "id_thanhtoan";

			// Token: 0x040005DA RID: 1498
			public static string NgayThanhtoan = "ngay_thanhtoan";

			// Token: 0x040005DB RID: 1499
			public static string NguoiThanhtoan = "nguoi_thanhtoan";

			// Token: 0x040005DC RID: 1500
			public static string TuTuc = "tu_tuc";

			// Token: 0x040005DD RID: 1501
			public static string MaDoituongkcb = "ma_doituongkcb";

			// Token: 0x040005DE RID: 1502
			public static string IdDoituongkcb = "id_doituongkcb";

			// Token: 0x040005DF RID: 1503
			public static string IdLoaidoituongkcb = "id_loaidoituongkcb";

			// Token: 0x040005E0 RID: 1504
			public static string IdKhoakcb = "id_khoakcb";

			// Token: 0x040005E1 RID: 1505
			public static string IdNhanvien = "id_nhanvien";

			// Token: 0x040005E2 RID: 1506
			public static string IdGoi = "id_goi";

			// Token: 0x040005E3 RID: 1507
			public static string TrongGoi = "trong_goi";

			// Token: 0x040005E4 RID: 1508
			public static string NguonThanhtoan = "nguon_thanhtoan";

			// Token: 0x040005E5 RID: 1509
			public static string Noitru = "noitru";

			// Token: 0x040005E6 RID: 1510
			public static string IdLichsuDoituongKcb = "id_lichsu_doituong_Kcb";

			// Token: 0x040005E7 RID: 1511
			public static string MatheBhyt = "mathe_bhyt";

			// Token: 0x040005E8 RID: 1512
			public static string NgayTao = "ngay_tao";

			// Token: 0x040005E9 RID: 1513
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x040005EA RID: 1514
			public static string NgaySua = "ngay_sua";

			// Token: 0x040005EB RID: 1515
			public static string NguoiSua = "nguoi_sua";
		}
	}
}
