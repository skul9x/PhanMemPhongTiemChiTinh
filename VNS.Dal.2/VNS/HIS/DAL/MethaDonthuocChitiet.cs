using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000156 RID: 342
	[Serializable]
	public class MethaDonthuocChitiet : ActiveRecord<MethaDonthuocChitiet>, IActiveRecord, IRecordBase
	{
		// Token: 0x06002E5E RID: 11870 RVA: 0x000B0F64 File Offset: 0x000AF164
		public MethaDonthuocChitiet()
		{
			MethaDonthuocChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06002E5F RID: 11871 RVA: 0x000B0F83 File Offset: 0x000AF183
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06002E60 RID: 11872 RVA: 0x000B0F90 File Offset: 0x000AF190
		public MethaDonthuocChitiet(bool useDatabaseDefaults)
		{
			MethaDonthuocChitiet.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06002E61 RID: 11873 RVA: 0x000B0FC2 File Offset: 0x000AF1C2
		public MethaDonthuocChitiet(object keyID)
		{
			MethaDonthuocChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06002E62 RID: 11874 RVA: 0x000B0FE2 File Offset: 0x000AF1E2
		public MethaDonthuocChitiet(string columnName, object columnValue)
		{
			MethaDonthuocChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06002E63 RID: 11875 RVA: 0x000B1003 File Offset: 0x000AF203
		protected static void SetSQLProps()
		{
			MethaDonthuocChitiet.GetTableSchema();
		}

		// Token: 0x06002E64 RID: 11876 RVA: 0x000B100C File Offset: 0x000AF20C
		public static Query CreateQuery()
		{
			return new Query(MethaDonthuocChitiet.Schema);
		}

		// Token: 0x17001225 RID: 4645
		// (get) Token: 0x06002E65 RID: 11877 RVA: 0x000B1028 File Offset: 0x000AF228
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<MethaDonthuocChitiet>.BaseSchema == null)
				{
					MethaDonthuocChitiet.SetSQLProps();
				}
				return RecordBase<MethaDonthuocChitiet>.BaseSchema;
			}
		}

		// Token: 0x06002E66 RID: 11878 RVA: 0x000B1054 File Offset: 0x000AF254
		private static void GetTableSchema()
		{
			if (!RecordBase<MethaDonthuocChitiet>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("metha_donthuoc_chitiet", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_donthuoc_chitiet";
				tableColumn.DataType = DbType.Int64;
				tableColumn.MaxLength = 0;
				tableColumn.AutoIncrement = false;
				tableColumn.IsNullable = false;
				tableColumn.IsPrimaryKey = true;
				tableColumn.IsForeignKey = false;
				tableColumn.IsReadOnly = false;
				tableColumn.DefaultSetting = "";
				tableColumn.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn);
				TableSchema.TableColumn tableColumn2 = new TableSchema.TableColumn(table);
				tableColumn2.ColumnName = "id_donthuoc";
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
				tableColumn3.ColumnName = "ngay_kedon";
				tableColumn3.DataType = DbType.DateTime;
				tableColumn3.MaxLength = 0;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = true;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "id_thuoc";
				tableColumn4.DataType = DbType.Int32;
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
				tableColumn5.ColumnName = "id_thuockho";
				tableColumn5.DataType = DbType.Int64;
				tableColumn5.MaxLength = 0;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = true;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "id_kho";
				tableColumn6.DataType = DbType.Int32;
				tableColumn6.MaxLength = 0;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = true;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "id_loaithuoc";
				tableColumn7.DataType = DbType.Int32;
				tableColumn7.MaxLength = 0;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "so_luong";
				tableColumn8.DataType = DbType.Decimal;
				tableColumn8.MaxLength = 0;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = true;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "ngay_hethan";
				tableColumn9.DataType = DbType.DateTime;
				tableColumn9.MaxLength = 0;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "soluong_sua";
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
				tableColumn11.ColumnName = "soluong_linh";
				tableColumn11.DataType = DbType.Decimal;
				tableColumn11.MaxLength = 0;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "don_gia";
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
				tableColumn13.ColumnName = "ngay_nhap";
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
				tableColumn14.ColumnName = "gia_nhap";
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
				tableColumn15.ColumnName = "gia_ban";
				tableColumn15.DataType = DbType.Decimal;
				tableColumn15.MaxLength = 0;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = true;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				tableColumn15.DefaultSetting = "";
				tableColumn15.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn15);
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "gia_bhyt";
				tableColumn16.DataType = DbType.Decimal;
				tableColumn16.MaxLength = 0;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = true;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				tableColumn16.DefaultSetting = "";
				tableColumn16.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "so_lo";
				tableColumn17.DataType = DbType.String;
				tableColumn17.MaxLength = 30;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = true;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				tableColumn17.DefaultSetting = "";
				tableColumn17.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "vat";
				tableColumn18.DataType = DbType.Decimal;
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
				tableColumn19.ColumnName = "tu_tuc";
				tableColumn19.DataType = DbType.Byte;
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
				tableColumn20.ColumnName = "phuthu";
				tableColumn20.DataType = DbType.Decimal;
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
				tableColumn21.ColumnName = "phuthu_dungtuyen";
				tableColumn21.DataType = DbType.Decimal;
				tableColumn21.MaxLength = 0;
				tableColumn21.AutoIncrement = false;
				tableColumn21.IsNullable = true;
				tableColumn21.IsPrimaryKey = false;
				tableColumn21.IsForeignKey = false;
				tableColumn21.IsReadOnly = false;
				tableColumn21.DefaultSetting = "((0))";
				tableColumn21.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn21);
				TableSchema.TableColumn tableColumn22 = new TableSchema.TableColumn(table);
				tableColumn22.ColumnName = "phuthu_traituyen";
				tableColumn22.DataType = DbType.Decimal;
				tableColumn22.MaxLength = 0;
				tableColumn22.AutoIncrement = false;
				tableColumn22.IsNullable = true;
				tableColumn22.IsPrimaryKey = false;
				tableColumn22.IsForeignKey = false;
				tableColumn22.IsReadOnly = false;
				tableColumn22.DefaultSetting = "((0))";
				tableColumn22.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn22);
				TableSchema.TableColumn tableColumn23 = new TableSchema.TableColumn(table);
				tableColumn23.ColumnName = "trang_thai";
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
				tableColumn24.ColumnName = "da_dung";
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
				tableColumn25.ColumnName = "huy_thuoc";
				tableColumn25.DataType = DbType.Byte;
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
				tableColumn26.ColumnName = "nguoi_huy";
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
				tableColumn27.ColumnName = "ngay_huy";
				tableColumn27.DataType = DbType.DateTime;
				tableColumn27.MaxLength = 0;
				tableColumn27.AutoIncrement = false;
				tableColumn27.IsNullable = true;
				tableColumn27.IsPrimaryKey = false;
				tableColumn27.IsForeignKey = false;
				tableColumn27.IsReadOnly = false;
				tableColumn27.DefaultSetting = "";
				tableColumn27.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn27);
				TableSchema.TableColumn tableColumn28 = new TableSchema.TableColumn(table);
				tableColumn28.ColumnName = "lydo_huy";
				tableColumn28.DataType = DbType.String;
				tableColumn28.MaxLength = 255;
				tableColumn28.AutoIncrement = false;
				tableColumn28.IsNullable = true;
				tableColumn28.IsPrimaryKey = false;
				tableColumn28.IsForeignKey = false;
				tableColumn28.IsReadOnly = false;
				tableColumn28.DefaultSetting = "";
				tableColumn28.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn28);
				TableSchema.TableColumn tableColumn29 = new TableSchema.TableColumn(table);
				tableColumn29.ColumnName = "id_hoadon";
				tableColumn29.DataType = DbType.Int64;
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
				tableColumn30.ColumnName = "trangthai_thanhtoan";
				tableColumn30.DataType = DbType.Byte;
				tableColumn30.MaxLength = 0;
				tableColumn30.AutoIncrement = false;
				tableColumn30.IsNullable = true;
				tableColumn30.IsPrimaryKey = false;
				tableColumn30.IsForeignKey = false;
				tableColumn30.IsReadOnly = false;
				tableColumn30.DefaultSetting = "";
				tableColumn30.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn30);
				TableSchema.TableColumn tableColumn31 = new TableSchema.TableColumn(table);
				tableColumn31.ColumnName = "nguoi_tao";
				tableColumn31.DataType = DbType.String;
				tableColumn31.MaxLength = 30;
				tableColumn31.AutoIncrement = false;
				tableColumn31.IsNullable = true;
				tableColumn31.IsPrimaryKey = false;
				tableColumn31.IsForeignKey = false;
				tableColumn31.IsReadOnly = false;
				tableColumn31.DefaultSetting = "";
				tableColumn31.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn31);
				TableSchema.TableColumn tableColumn32 = new TableSchema.TableColumn(table);
				tableColumn32.ColumnName = "ngay_tao";
				tableColumn32.DataType = DbType.DateTime;
				tableColumn32.MaxLength = 0;
				tableColumn32.AutoIncrement = false;
				tableColumn32.IsNullable = true;
				tableColumn32.IsPrimaryKey = false;
				tableColumn32.IsForeignKey = false;
				tableColumn32.IsReadOnly = false;
				tableColumn32.DefaultSetting = "";
				tableColumn32.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn32);
				TableSchema.TableColumn tableColumn33 = new TableSchema.TableColumn(table);
				tableColumn33.ColumnName = "nguoi_sua";
				tableColumn33.DataType = DbType.String;
				tableColumn33.MaxLength = 30;
				tableColumn33.AutoIncrement = false;
				tableColumn33.IsNullable = true;
				tableColumn33.IsPrimaryKey = false;
				tableColumn33.IsForeignKey = false;
				tableColumn33.IsReadOnly = false;
				tableColumn33.DefaultSetting = "";
				tableColumn33.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn33);
				TableSchema.TableColumn tableColumn34 = new TableSchema.TableColumn(table);
				tableColumn34.ColumnName = "ngay_sua";
				tableColumn34.DataType = DbType.DateTime;
				tableColumn34.MaxLength = 0;
				tableColumn34.AutoIncrement = false;
				tableColumn34.IsNullable = true;
				tableColumn34.IsPrimaryKey = false;
				tableColumn34.IsForeignKey = false;
				tableColumn34.IsReadOnly = false;
				tableColumn34.DefaultSetting = "";
				tableColumn34.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn34);
				TableSchema.TableColumn tableColumn35 = new TableSchema.TableColumn(table);
				tableColumn35.ColumnName = "last_action";
				tableColumn35.DataType = DbType.String;
				tableColumn35.MaxLength = 30;
				tableColumn35.AutoIncrement = false;
				tableColumn35.IsNullable = true;
				tableColumn35.IsPrimaryKey = false;
				tableColumn35.IsForeignKey = false;
				tableColumn35.IsReadOnly = false;
				tableColumn35.DefaultSetting = "";
				tableColumn35.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn35);
				RecordBase<MethaDonthuocChitiet>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("metha_donthuoc_chitiet", table);
			}
		}

		// Token: 0x17001226 RID: 4646
		// (get) Token: 0x06002E67 RID: 11879 RVA: 0x000B21A8 File Offset: 0x000B03A8
		// (set) Token: 0x06002E68 RID: 11880 RVA: 0x000B21C5 File Offset: 0x000B03C5
		[Bindable(true)]
		[XmlAttribute("IdDonthuocChitiet")]
		public long IdDonthuocChitiet
		{
			get
			{
				return base.GetColumnValue<long>(MethaDonthuocChitiet.Columns.IdDonthuocChitiet);
			}
			set
			{
				base.SetColumnValue(MethaDonthuocChitiet.Columns.IdDonthuocChitiet, value);
			}
		}

		// Token: 0x17001227 RID: 4647
		// (get) Token: 0x06002E69 RID: 11881 RVA: 0x000B21DC File Offset: 0x000B03DC
		// (set) Token: 0x06002E6A RID: 11882 RVA: 0x000B21F9 File Offset: 0x000B03F9
		[Bindable(true)]
		[XmlAttribute("IdDonthuoc")]
		public long IdDonthuoc
		{
			get
			{
				return base.GetColumnValue<long>(MethaDonthuocChitiet.Columns.IdDonthuoc);
			}
			set
			{
				base.SetColumnValue(MethaDonthuocChitiet.Columns.IdDonthuoc, value);
			}
		}

		// Token: 0x17001228 RID: 4648
		// (get) Token: 0x06002E6B RID: 11883 RVA: 0x000B2210 File Offset: 0x000B0410
		// (set) Token: 0x06002E6C RID: 11884 RVA: 0x000B222D File Offset: 0x000B042D
		[Bindable(true)]
		[XmlAttribute("NgayKedon")]
		public DateTime? NgayKedon
		{
			get
			{
				return base.GetColumnValue<DateTime?>(MethaDonthuocChitiet.Columns.NgayKedon);
			}
			set
			{
				base.SetColumnValue(MethaDonthuocChitiet.Columns.NgayKedon, value);
			}
		}

		// Token: 0x17001229 RID: 4649
		// (get) Token: 0x06002E6D RID: 11885 RVA: 0x000B2244 File Offset: 0x000B0444
		// (set) Token: 0x06002E6E RID: 11886 RVA: 0x000B2261 File Offset: 0x000B0461
		[XmlAttribute("IdThuoc")]
		[Bindable(true)]
		public int? IdThuoc
		{
			get
			{
				return base.GetColumnValue<int?>(MethaDonthuocChitiet.Columns.IdThuoc);
			}
			set
			{
				base.SetColumnValue(MethaDonthuocChitiet.Columns.IdThuoc, value);
			}
		}

		// Token: 0x1700122A RID: 4650
		// (get) Token: 0x06002E6F RID: 11887 RVA: 0x000B2278 File Offset: 0x000B0478
		// (set) Token: 0x06002E70 RID: 11888 RVA: 0x000B2295 File Offset: 0x000B0495
		[XmlAttribute("IdThuockho")]
		[Bindable(true)]
		public long? IdThuockho
		{
			get
			{
				return base.GetColumnValue<long?>(MethaDonthuocChitiet.Columns.IdThuockho);
			}
			set
			{
				base.SetColumnValue(MethaDonthuocChitiet.Columns.IdThuockho, value);
			}
		}

		// Token: 0x1700122B RID: 4651
		// (get) Token: 0x06002E71 RID: 11889 RVA: 0x000B22AC File Offset: 0x000B04AC
		// (set) Token: 0x06002E72 RID: 11890 RVA: 0x000B22C9 File Offset: 0x000B04C9
		[Bindable(true)]
		[XmlAttribute("IdKho")]
		public int? IdKho
		{
			get
			{
				return base.GetColumnValue<int?>(MethaDonthuocChitiet.Columns.IdKho);
			}
			set
			{
				base.SetColumnValue(MethaDonthuocChitiet.Columns.IdKho, value);
			}
		}

		// Token: 0x1700122C RID: 4652
		// (get) Token: 0x06002E73 RID: 11891 RVA: 0x000B22E0 File Offset: 0x000B04E0
		// (set) Token: 0x06002E74 RID: 11892 RVA: 0x000B22FD File Offset: 0x000B04FD
		[XmlAttribute("IdLoaithuoc")]
		[Bindable(true)]
		public int? IdLoaithuoc
		{
			get
			{
				return base.GetColumnValue<int?>(MethaDonthuocChitiet.Columns.IdLoaithuoc);
			}
			set
			{
				base.SetColumnValue(MethaDonthuocChitiet.Columns.IdLoaithuoc, value);
			}
		}

		// Token: 0x1700122D RID: 4653
		// (get) Token: 0x06002E75 RID: 11893 RVA: 0x000B2314 File Offset: 0x000B0514
		// (set) Token: 0x06002E76 RID: 11894 RVA: 0x000B2331 File Offset: 0x000B0531
		[Bindable(true)]
		[XmlAttribute("SoLuong")]
		public decimal? SoLuong
		{
			get
			{
				return base.GetColumnValue<decimal?>(MethaDonthuocChitiet.Columns.SoLuong);
			}
			set
			{
				base.SetColumnValue(MethaDonthuocChitiet.Columns.SoLuong, value);
			}
		}

		// Token: 0x1700122E RID: 4654
		// (get) Token: 0x06002E77 RID: 11895 RVA: 0x000B2348 File Offset: 0x000B0548
		// (set) Token: 0x06002E78 RID: 11896 RVA: 0x000B2365 File Offset: 0x000B0565
		[Bindable(true)]
		[XmlAttribute("NgayHethan")]
		public DateTime? NgayHethan
		{
			get
			{
				return base.GetColumnValue<DateTime?>(MethaDonthuocChitiet.Columns.NgayHethan);
			}
			set
			{
				base.SetColumnValue(MethaDonthuocChitiet.Columns.NgayHethan, value);
			}
		}

		// Token: 0x1700122F RID: 4655
		// (get) Token: 0x06002E79 RID: 11897 RVA: 0x000B237C File Offset: 0x000B057C
		// (set) Token: 0x06002E7A RID: 11898 RVA: 0x000B2399 File Offset: 0x000B0599
		[XmlAttribute("SoluongSua")]
		[Bindable(true)]
		public decimal? SoluongSua
		{
			get
			{
				return base.GetColumnValue<decimal?>(MethaDonthuocChitiet.Columns.SoluongSua);
			}
			set
			{
				base.SetColumnValue(MethaDonthuocChitiet.Columns.SoluongSua, value);
			}
		}

		// Token: 0x17001230 RID: 4656
		// (get) Token: 0x06002E7B RID: 11899 RVA: 0x000B23B0 File Offset: 0x000B05B0
		// (set) Token: 0x06002E7C RID: 11900 RVA: 0x000B23CD File Offset: 0x000B05CD
		[XmlAttribute("SoluongLinh")]
		[Bindable(true)]
		public decimal? SoluongLinh
		{
			get
			{
				return base.GetColumnValue<decimal?>(MethaDonthuocChitiet.Columns.SoluongLinh);
			}
			set
			{
				base.SetColumnValue(MethaDonthuocChitiet.Columns.SoluongLinh, value);
			}
		}

		// Token: 0x17001231 RID: 4657
		// (get) Token: 0x06002E7D RID: 11901 RVA: 0x000B23E4 File Offset: 0x000B05E4
		// (set) Token: 0x06002E7E RID: 11902 RVA: 0x000B2401 File Offset: 0x000B0601
		[Bindable(true)]
		[XmlAttribute("DonGia")]
		public decimal? DonGia
		{
			get
			{
				return base.GetColumnValue<decimal?>(MethaDonthuocChitiet.Columns.DonGia);
			}
			set
			{
				base.SetColumnValue(MethaDonthuocChitiet.Columns.DonGia, value);
			}
		}

		// Token: 0x17001232 RID: 4658
		// (get) Token: 0x06002E7F RID: 11903 RVA: 0x000B2418 File Offset: 0x000B0618
		// (set) Token: 0x06002E80 RID: 11904 RVA: 0x000B2435 File Offset: 0x000B0635
		[XmlAttribute("NgayNhap")]
		[Bindable(true)]
		public DateTime? NgayNhap
		{
			get
			{
				return base.GetColumnValue<DateTime?>(MethaDonthuocChitiet.Columns.NgayNhap);
			}
			set
			{
				base.SetColumnValue(MethaDonthuocChitiet.Columns.NgayNhap, value);
			}
		}

		// Token: 0x17001233 RID: 4659
		// (get) Token: 0x06002E81 RID: 11905 RVA: 0x000B244C File Offset: 0x000B064C
		// (set) Token: 0x06002E82 RID: 11906 RVA: 0x000B2469 File Offset: 0x000B0669
		[XmlAttribute("GiaNhap")]
		[Bindable(true)]
		public decimal? GiaNhap
		{
			get
			{
				return base.GetColumnValue<decimal?>(MethaDonthuocChitiet.Columns.GiaNhap);
			}
			set
			{
				base.SetColumnValue(MethaDonthuocChitiet.Columns.GiaNhap, value);
			}
		}

		// Token: 0x17001234 RID: 4660
		// (get) Token: 0x06002E83 RID: 11907 RVA: 0x000B2480 File Offset: 0x000B0680
		// (set) Token: 0x06002E84 RID: 11908 RVA: 0x000B249D File Offset: 0x000B069D
		[XmlAttribute("GiaBan")]
		[Bindable(true)]
		public decimal? GiaBan
		{
			get
			{
				return base.GetColumnValue<decimal?>(MethaDonthuocChitiet.Columns.GiaBan);
			}
			set
			{
				base.SetColumnValue(MethaDonthuocChitiet.Columns.GiaBan, value);
			}
		}

		// Token: 0x17001235 RID: 4661
		// (get) Token: 0x06002E85 RID: 11909 RVA: 0x000B24B4 File Offset: 0x000B06B4
		// (set) Token: 0x06002E86 RID: 11910 RVA: 0x000B24D1 File Offset: 0x000B06D1
		[XmlAttribute("GiaBhyt")]
		[Bindable(true)]
		public decimal? GiaBhyt
		{
			get
			{
				return base.GetColumnValue<decimal?>(MethaDonthuocChitiet.Columns.GiaBhyt);
			}
			set
			{
				base.SetColumnValue(MethaDonthuocChitiet.Columns.GiaBhyt, value);
			}
		}

		// Token: 0x17001236 RID: 4662
		// (get) Token: 0x06002E87 RID: 11911 RVA: 0x000B24E8 File Offset: 0x000B06E8
		// (set) Token: 0x06002E88 RID: 11912 RVA: 0x000B2505 File Offset: 0x000B0705
		[Bindable(true)]
		[XmlAttribute("SoLo")]
		public string SoLo
		{
			get
			{
				return base.GetColumnValue<string>(MethaDonthuocChitiet.Columns.SoLo);
			}
			set
			{
				base.SetColumnValue(MethaDonthuocChitiet.Columns.SoLo, value);
			}
		}

		// Token: 0x17001237 RID: 4663
		// (get) Token: 0x06002E89 RID: 11913 RVA: 0x000B2518 File Offset: 0x000B0718
		// (set) Token: 0x06002E8A RID: 11914 RVA: 0x000B2535 File Offset: 0x000B0735
		[Bindable(true)]
		[XmlAttribute("Vat")]
		public decimal? Vat
		{
			get
			{
				return base.GetColumnValue<decimal?>(MethaDonthuocChitiet.Columns.Vat);
			}
			set
			{
				base.SetColumnValue(MethaDonthuocChitiet.Columns.Vat, value);
			}
		}

		// Token: 0x17001238 RID: 4664
		// (get) Token: 0x06002E8B RID: 11915 RVA: 0x000B254C File Offset: 0x000B074C
		// (set) Token: 0x06002E8C RID: 11916 RVA: 0x000B2569 File Offset: 0x000B0769
		[XmlAttribute("TuTuc")]
		[Bindable(true)]
		public byte? TuTuc
		{
			get
			{
				return base.GetColumnValue<byte?>(MethaDonthuocChitiet.Columns.TuTuc);
			}
			set
			{
				base.SetColumnValue(MethaDonthuocChitiet.Columns.TuTuc, value);
			}
		}

		// Token: 0x17001239 RID: 4665
		// (get) Token: 0x06002E8D RID: 11917 RVA: 0x000B2580 File Offset: 0x000B0780
		// (set) Token: 0x06002E8E RID: 11918 RVA: 0x000B259D File Offset: 0x000B079D
		[XmlAttribute("Phuthu")]
		[Bindable(true)]
		public decimal? Phuthu
		{
			get
			{
				return base.GetColumnValue<decimal?>(MethaDonthuocChitiet.Columns.Phuthu);
			}
			set
			{
				base.SetColumnValue(MethaDonthuocChitiet.Columns.Phuthu, value);
			}
		}

		// Token: 0x1700123A RID: 4666
		// (get) Token: 0x06002E8F RID: 11919 RVA: 0x000B25B4 File Offset: 0x000B07B4
		// (set) Token: 0x06002E90 RID: 11920 RVA: 0x000B25D1 File Offset: 0x000B07D1
		[Bindable(true)]
		[XmlAttribute("PhuthuDungtuyen")]
		public decimal? PhuthuDungtuyen
		{
			get
			{
				return base.GetColumnValue<decimal?>(MethaDonthuocChitiet.Columns.PhuthuDungtuyen);
			}
			set
			{
				base.SetColumnValue(MethaDonthuocChitiet.Columns.PhuthuDungtuyen, value);
			}
		}

		// Token: 0x1700123B RID: 4667
		// (get) Token: 0x06002E91 RID: 11921 RVA: 0x000B25E8 File Offset: 0x000B07E8
		// (set) Token: 0x06002E92 RID: 11922 RVA: 0x000B2605 File Offset: 0x000B0805
		[XmlAttribute("PhuthuTraituyen")]
		[Bindable(true)]
		public decimal? PhuthuTraituyen
		{
			get
			{
				return base.GetColumnValue<decimal?>(MethaDonthuocChitiet.Columns.PhuthuTraituyen);
			}
			set
			{
				base.SetColumnValue(MethaDonthuocChitiet.Columns.PhuthuTraituyen, value);
			}
		}

		// Token: 0x1700123C RID: 4668
		// (get) Token: 0x06002E93 RID: 11923 RVA: 0x000B261C File Offset: 0x000B081C
		// (set) Token: 0x06002E94 RID: 11924 RVA: 0x000B2639 File Offset: 0x000B0839
		[XmlAttribute("TrangThai")]
		[Bindable(true)]
		public byte? TrangThai
		{
			get
			{
				return base.GetColumnValue<byte?>(MethaDonthuocChitiet.Columns.TrangThai);
			}
			set
			{
				base.SetColumnValue(MethaDonthuocChitiet.Columns.TrangThai, value);
			}
		}

		// Token: 0x1700123D RID: 4669
		// (get) Token: 0x06002E95 RID: 11925 RVA: 0x000B2650 File Offset: 0x000B0850
		// (set) Token: 0x06002E96 RID: 11926 RVA: 0x000B266D File Offset: 0x000B086D
		[Bindable(true)]
		[XmlAttribute("DaDung")]
		public byte? DaDung
		{
			get
			{
				return base.GetColumnValue<byte?>(MethaDonthuocChitiet.Columns.DaDung);
			}
			set
			{
				base.SetColumnValue(MethaDonthuocChitiet.Columns.DaDung, value);
			}
		}

		// Token: 0x1700123E RID: 4670
		// (get) Token: 0x06002E97 RID: 11927 RVA: 0x000B2684 File Offset: 0x000B0884
		// (set) Token: 0x06002E98 RID: 11928 RVA: 0x000B26A1 File Offset: 0x000B08A1
		[XmlAttribute("HuyThuoc")]
		[Bindable(true)]
		public byte? HuyThuoc
		{
			get
			{
				return base.GetColumnValue<byte?>(MethaDonthuocChitiet.Columns.HuyThuoc);
			}
			set
			{
				base.SetColumnValue(MethaDonthuocChitiet.Columns.HuyThuoc, value);
			}
		}

		// Token: 0x1700123F RID: 4671
		// (get) Token: 0x06002E99 RID: 11929 RVA: 0x000B26B8 File Offset: 0x000B08B8
		// (set) Token: 0x06002E9A RID: 11930 RVA: 0x000B26D5 File Offset: 0x000B08D5
		[Bindable(true)]
		[XmlAttribute("NguoiHuy")]
		public string NguoiHuy
		{
			get
			{
				return base.GetColumnValue<string>(MethaDonthuocChitiet.Columns.NguoiHuy);
			}
			set
			{
				base.SetColumnValue(MethaDonthuocChitiet.Columns.NguoiHuy, value);
			}
		}

		// Token: 0x17001240 RID: 4672
		// (get) Token: 0x06002E9B RID: 11931 RVA: 0x000B26E8 File Offset: 0x000B08E8
		// (set) Token: 0x06002E9C RID: 11932 RVA: 0x000B2705 File Offset: 0x000B0905
		[XmlAttribute("NgayHuy")]
		[Bindable(true)]
		public DateTime? NgayHuy
		{
			get
			{
				return base.GetColumnValue<DateTime?>(MethaDonthuocChitiet.Columns.NgayHuy);
			}
			set
			{
				base.SetColumnValue(MethaDonthuocChitiet.Columns.NgayHuy, value);
			}
		}

		// Token: 0x17001241 RID: 4673
		// (get) Token: 0x06002E9D RID: 11933 RVA: 0x000B271C File Offset: 0x000B091C
		// (set) Token: 0x06002E9E RID: 11934 RVA: 0x000B2739 File Offset: 0x000B0939
		[XmlAttribute("LydoHuy")]
		[Bindable(true)]
		public string LydoHuy
		{
			get
			{
				return base.GetColumnValue<string>(MethaDonthuocChitiet.Columns.LydoHuy);
			}
			set
			{
				base.SetColumnValue(MethaDonthuocChitiet.Columns.LydoHuy, value);
			}
		}

		// Token: 0x17001242 RID: 4674
		// (get) Token: 0x06002E9F RID: 11935 RVA: 0x000B274C File Offset: 0x000B094C
		// (set) Token: 0x06002EA0 RID: 11936 RVA: 0x000B2769 File Offset: 0x000B0969
		[XmlAttribute("IdHoadon")]
		[Bindable(true)]
		public long? IdHoadon
		{
			get
			{
				return base.GetColumnValue<long?>(MethaDonthuocChitiet.Columns.IdHoadon);
			}
			set
			{
				base.SetColumnValue(MethaDonthuocChitiet.Columns.IdHoadon, value);
			}
		}

		// Token: 0x17001243 RID: 4675
		// (get) Token: 0x06002EA1 RID: 11937 RVA: 0x000B2780 File Offset: 0x000B0980
		// (set) Token: 0x06002EA2 RID: 11938 RVA: 0x000B279D File Offset: 0x000B099D
		[XmlAttribute("TrangthaiThanhtoan")]
		[Bindable(true)]
		public byte? TrangthaiThanhtoan
		{
			get
			{
				return base.GetColumnValue<byte?>(MethaDonthuocChitiet.Columns.TrangthaiThanhtoan);
			}
			set
			{
				base.SetColumnValue(MethaDonthuocChitiet.Columns.TrangthaiThanhtoan, value);
			}
		}

		// Token: 0x17001244 RID: 4676
		// (get) Token: 0x06002EA3 RID: 11939 RVA: 0x000B27B4 File Offset: 0x000B09B4
		// (set) Token: 0x06002EA4 RID: 11940 RVA: 0x000B27D1 File Offset: 0x000B09D1
		[Bindable(true)]
		[XmlAttribute("NguoiTao")]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(MethaDonthuocChitiet.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(MethaDonthuocChitiet.Columns.NguoiTao, value);
			}
		}

		// Token: 0x17001245 RID: 4677
		// (get) Token: 0x06002EA5 RID: 11941 RVA: 0x000B27E4 File Offset: 0x000B09E4
		// (set) Token: 0x06002EA6 RID: 11942 RVA: 0x000B2801 File Offset: 0x000B0A01
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
		public DateTime? NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(MethaDonthuocChitiet.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(MethaDonthuocChitiet.Columns.NgayTao, value);
			}
		}

		// Token: 0x17001246 RID: 4678
		// (get) Token: 0x06002EA7 RID: 11943 RVA: 0x000B2818 File Offset: 0x000B0A18
		// (set) Token: 0x06002EA8 RID: 11944 RVA: 0x000B2835 File Offset: 0x000B0A35
		[XmlAttribute("NguoiSua")]
		[Bindable(true)]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(MethaDonthuocChitiet.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(MethaDonthuocChitiet.Columns.NguoiSua, value);
			}
		}

		// Token: 0x17001247 RID: 4679
		// (get) Token: 0x06002EA9 RID: 11945 RVA: 0x000B2848 File Offset: 0x000B0A48
		// (set) Token: 0x06002EAA RID: 11946 RVA: 0x000B2865 File Offset: 0x000B0A65
		[Bindable(true)]
		[XmlAttribute("NgaySua")]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(MethaDonthuocChitiet.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(MethaDonthuocChitiet.Columns.NgaySua, value);
			}
		}

		// Token: 0x17001248 RID: 4680
		// (get) Token: 0x06002EAB RID: 11947 RVA: 0x000B287C File Offset: 0x000B0A7C
		// (set) Token: 0x06002EAC RID: 11948 RVA: 0x000B2899 File Offset: 0x000B0A99
		[Bindable(true)]
		[XmlAttribute("LastAction")]
		public string LastAction
		{
			get
			{
				return base.GetColumnValue<string>(MethaDonthuocChitiet.Columns.LastAction);
			}
			set
			{
				base.SetColumnValue(MethaDonthuocChitiet.Columns.LastAction, value);
			}
		}

		// Token: 0x06002EAD RID: 11949 RVA: 0x000B28AC File Offset: 0x000B0AAC
		public static void Insert(long varIdDonthuocChitiet, long varIdDonthuoc, DateTime? varNgayKedon, int? varIdThuoc, long? varIdThuockho, int? varIdKho, int? varIdLoaithuoc, decimal? varSoLuong, DateTime? varNgayHethan, decimal? varSoluongSua, decimal? varSoluongLinh, decimal? varDonGia, DateTime? varNgayNhap, decimal? varGiaNhap, decimal? varGiaBan, decimal? varGiaBhyt, string varSoLo, decimal? varVat, byte? varTuTuc, decimal? varPhuthu, decimal? varPhuthuDungtuyen, decimal? varPhuthuTraituyen, byte? varTrangThai, byte? varDaDung, byte? varHuyThuoc, string varNguoiHuy, DateTime? varNgayHuy, string varLydoHuy, long? varIdHoadon, byte? varTrangthaiThanhtoan, string varNguoiTao, DateTime? varNgayTao, string varNguoiSua, DateTime? varNgaySua, string varLastAction)
		{
			MethaDonthuocChitiet methaDonthuocChitiet = new MethaDonthuocChitiet();
			methaDonthuocChitiet.IdDonthuocChitiet = varIdDonthuocChitiet;
			methaDonthuocChitiet.IdDonthuoc = varIdDonthuoc;
			methaDonthuocChitiet.NgayKedon = varNgayKedon;
			methaDonthuocChitiet.IdThuoc = varIdThuoc;
			methaDonthuocChitiet.IdThuockho = varIdThuockho;
			methaDonthuocChitiet.IdKho = varIdKho;
			methaDonthuocChitiet.IdLoaithuoc = varIdLoaithuoc;
			methaDonthuocChitiet.SoLuong = varSoLuong;
			methaDonthuocChitiet.NgayHethan = varNgayHethan;
			methaDonthuocChitiet.SoluongSua = varSoluongSua;
			methaDonthuocChitiet.SoluongLinh = varSoluongLinh;
			methaDonthuocChitiet.DonGia = varDonGia;
			methaDonthuocChitiet.NgayNhap = varNgayNhap;
			methaDonthuocChitiet.GiaNhap = varGiaNhap;
			methaDonthuocChitiet.GiaBan = varGiaBan;
			methaDonthuocChitiet.GiaBhyt = varGiaBhyt;
			methaDonthuocChitiet.SoLo = varSoLo;
			methaDonthuocChitiet.Vat = varVat;
			methaDonthuocChitiet.TuTuc = varTuTuc;
			methaDonthuocChitiet.Phuthu = varPhuthu;
			methaDonthuocChitiet.PhuthuDungtuyen = varPhuthuDungtuyen;
			methaDonthuocChitiet.PhuthuTraituyen = varPhuthuTraituyen;
			methaDonthuocChitiet.TrangThai = varTrangThai;
			methaDonthuocChitiet.DaDung = varDaDung;
			methaDonthuocChitiet.HuyThuoc = varHuyThuoc;
			methaDonthuocChitiet.NguoiHuy = varNguoiHuy;
			methaDonthuocChitiet.NgayHuy = varNgayHuy;
			methaDonthuocChitiet.LydoHuy = varLydoHuy;
			methaDonthuocChitiet.IdHoadon = varIdHoadon;
			methaDonthuocChitiet.TrangthaiThanhtoan = varTrangthaiThanhtoan;
			methaDonthuocChitiet.NguoiTao = varNguoiTao;
			methaDonthuocChitiet.NgayTao = varNgayTao;
			methaDonthuocChitiet.NguoiSua = varNguoiSua;
			methaDonthuocChitiet.NgaySua = varNgaySua;
			methaDonthuocChitiet.LastAction = varLastAction;
			if (HttpContext.Current != null)
			{
				methaDonthuocChitiet.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				methaDonthuocChitiet.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06002EAE RID: 11950 RVA: 0x000B2A38 File Offset: 0x000B0C38
		public static void Update(long varIdDonthuocChitiet, long varIdDonthuoc, DateTime? varNgayKedon, int? varIdThuoc, long? varIdThuockho, int? varIdKho, int? varIdLoaithuoc, decimal? varSoLuong, DateTime? varNgayHethan, decimal? varSoluongSua, decimal? varSoluongLinh, decimal? varDonGia, DateTime? varNgayNhap, decimal? varGiaNhap, decimal? varGiaBan, decimal? varGiaBhyt, string varSoLo, decimal? varVat, byte? varTuTuc, decimal? varPhuthu, decimal? varPhuthuDungtuyen, decimal? varPhuthuTraituyen, byte? varTrangThai, byte? varDaDung, byte? varHuyThuoc, string varNguoiHuy, DateTime? varNgayHuy, string varLydoHuy, long? varIdHoadon, byte? varTrangthaiThanhtoan, string varNguoiTao, DateTime? varNgayTao, string varNguoiSua, DateTime? varNgaySua, string varLastAction)
		{
			MethaDonthuocChitiet methaDonthuocChitiet = new MethaDonthuocChitiet();
			methaDonthuocChitiet.IdDonthuocChitiet = varIdDonthuocChitiet;
			methaDonthuocChitiet.IdDonthuoc = varIdDonthuoc;
			methaDonthuocChitiet.NgayKedon = varNgayKedon;
			methaDonthuocChitiet.IdThuoc = varIdThuoc;
			methaDonthuocChitiet.IdThuockho = varIdThuockho;
			methaDonthuocChitiet.IdKho = varIdKho;
			methaDonthuocChitiet.IdLoaithuoc = varIdLoaithuoc;
			methaDonthuocChitiet.SoLuong = varSoLuong;
			methaDonthuocChitiet.NgayHethan = varNgayHethan;
			methaDonthuocChitiet.SoluongSua = varSoluongSua;
			methaDonthuocChitiet.SoluongLinh = varSoluongLinh;
			methaDonthuocChitiet.DonGia = varDonGia;
			methaDonthuocChitiet.NgayNhap = varNgayNhap;
			methaDonthuocChitiet.GiaNhap = varGiaNhap;
			methaDonthuocChitiet.GiaBan = varGiaBan;
			methaDonthuocChitiet.GiaBhyt = varGiaBhyt;
			methaDonthuocChitiet.SoLo = varSoLo;
			methaDonthuocChitiet.Vat = varVat;
			methaDonthuocChitiet.TuTuc = varTuTuc;
			methaDonthuocChitiet.Phuthu = varPhuthu;
			methaDonthuocChitiet.PhuthuDungtuyen = varPhuthuDungtuyen;
			methaDonthuocChitiet.PhuthuTraituyen = varPhuthuTraituyen;
			methaDonthuocChitiet.TrangThai = varTrangThai;
			methaDonthuocChitiet.DaDung = varDaDung;
			methaDonthuocChitiet.HuyThuoc = varHuyThuoc;
			methaDonthuocChitiet.NguoiHuy = varNguoiHuy;
			methaDonthuocChitiet.NgayHuy = varNgayHuy;
			methaDonthuocChitiet.LydoHuy = varLydoHuy;
			methaDonthuocChitiet.IdHoadon = varIdHoadon;
			methaDonthuocChitiet.TrangthaiThanhtoan = varTrangthaiThanhtoan;
			methaDonthuocChitiet.NguoiTao = varNguoiTao;
			methaDonthuocChitiet.NgayTao = varNgayTao;
			methaDonthuocChitiet.NguoiSua = varNguoiSua;
			methaDonthuocChitiet.NgaySua = varNgaySua;
			methaDonthuocChitiet.LastAction = varLastAction;
			methaDonthuocChitiet.IsNew = false;
			if (HttpContext.Current != null)
			{
				methaDonthuocChitiet.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				methaDonthuocChitiet.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17001249 RID: 4681
		// (get) Token: 0x06002EAF RID: 11951 RVA: 0x000B2BCC File Offset: 0x000B0DCC
		public static TableSchema.TableColumn IdDonthuocChitietColumn
		{
			get
			{
				return MethaDonthuocChitiet.Schema.Columns[0];
			}
		}

		// Token: 0x1700124A RID: 4682
		// (get) Token: 0x06002EB0 RID: 11952 RVA: 0x000B2BF0 File Offset: 0x000B0DF0
		public static TableSchema.TableColumn IdDonthuocColumn
		{
			get
			{
				return MethaDonthuocChitiet.Schema.Columns[1];
			}
		}

		// Token: 0x1700124B RID: 4683
		// (get) Token: 0x06002EB1 RID: 11953 RVA: 0x000B2C14 File Offset: 0x000B0E14
		public static TableSchema.TableColumn NgayKedonColumn
		{
			get
			{
				return MethaDonthuocChitiet.Schema.Columns[2];
			}
		}

		// Token: 0x1700124C RID: 4684
		// (get) Token: 0x06002EB2 RID: 11954 RVA: 0x000B2C38 File Offset: 0x000B0E38
		public static TableSchema.TableColumn IdThuocColumn
		{
			get
			{
				return MethaDonthuocChitiet.Schema.Columns[3];
			}
		}

		// Token: 0x1700124D RID: 4685
		// (get) Token: 0x06002EB3 RID: 11955 RVA: 0x000B2C5C File Offset: 0x000B0E5C
		public static TableSchema.TableColumn IdThuockhoColumn
		{
			get
			{
				return MethaDonthuocChitiet.Schema.Columns[4];
			}
		}

		// Token: 0x1700124E RID: 4686
		// (get) Token: 0x06002EB4 RID: 11956 RVA: 0x000B2C80 File Offset: 0x000B0E80
		public static TableSchema.TableColumn IdKhoColumn
		{
			get
			{
				return MethaDonthuocChitiet.Schema.Columns[5];
			}
		}

		// Token: 0x1700124F RID: 4687
		// (get) Token: 0x06002EB5 RID: 11957 RVA: 0x000B2CA4 File Offset: 0x000B0EA4
		public static TableSchema.TableColumn IdLoaithuocColumn
		{
			get
			{
				return MethaDonthuocChitiet.Schema.Columns[6];
			}
		}

		// Token: 0x17001250 RID: 4688
		// (get) Token: 0x06002EB6 RID: 11958 RVA: 0x000B2CC8 File Offset: 0x000B0EC8
		public static TableSchema.TableColumn SoLuongColumn
		{
			get
			{
				return MethaDonthuocChitiet.Schema.Columns[7];
			}
		}

		// Token: 0x17001251 RID: 4689
		// (get) Token: 0x06002EB7 RID: 11959 RVA: 0x000B2CEC File Offset: 0x000B0EEC
		public static TableSchema.TableColumn NgayHethanColumn
		{
			get
			{
				return MethaDonthuocChitiet.Schema.Columns[8];
			}
		}

		// Token: 0x17001252 RID: 4690
		// (get) Token: 0x06002EB8 RID: 11960 RVA: 0x000B2D10 File Offset: 0x000B0F10
		public static TableSchema.TableColumn SoluongSuaColumn
		{
			get
			{
				return MethaDonthuocChitiet.Schema.Columns[9];
			}
		}

		// Token: 0x17001253 RID: 4691
		// (get) Token: 0x06002EB9 RID: 11961 RVA: 0x000B2D34 File Offset: 0x000B0F34
		public static TableSchema.TableColumn SoluongLinhColumn
		{
			get
			{
				return MethaDonthuocChitiet.Schema.Columns[10];
			}
		}

		// Token: 0x17001254 RID: 4692
		// (get) Token: 0x06002EBA RID: 11962 RVA: 0x000B2D58 File Offset: 0x000B0F58
		public static TableSchema.TableColumn DonGiaColumn
		{
			get
			{
				return MethaDonthuocChitiet.Schema.Columns[11];
			}
		}

		// Token: 0x17001255 RID: 4693
		// (get) Token: 0x06002EBB RID: 11963 RVA: 0x000B2D7C File Offset: 0x000B0F7C
		public static TableSchema.TableColumn NgayNhapColumn
		{
			get
			{
				return MethaDonthuocChitiet.Schema.Columns[12];
			}
		}

		// Token: 0x17001256 RID: 4694
		// (get) Token: 0x06002EBC RID: 11964 RVA: 0x000B2DA0 File Offset: 0x000B0FA0
		public static TableSchema.TableColumn GiaNhapColumn
		{
			get
			{
				return MethaDonthuocChitiet.Schema.Columns[13];
			}
		}

		// Token: 0x17001257 RID: 4695
		// (get) Token: 0x06002EBD RID: 11965 RVA: 0x000B2DC4 File Offset: 0x000B0FC4
		public static TableSchema.TableColumn GiaBanColumn
		{
			get
			{
				return MethaDonthuocChitiet.Schema.Columns[14];
			}
		}

		// Token: 0x17001258 RID: 4696
		// (get) Token: 0x06002EBE RID: 11966 RVA: 0x000B2DE8 File Offset: 0x000B0FE8
		public static TableSchema.TableColumn GiaBhytColumn
		{
			get
			{
				return MethaDonthuocChitiet.Schema.Columns[15];
			}
		}

		// Token: 0x17001259 RID: 4697
		// (get) Token: 0x06002EBF RID: 11967 RVA: 0x000B2E0C File Offset: 0x000B100C
		public static TableSchema.TableColumn SoLoColumn
		{
			get
			{
				return MethaDonthuocChitiet.Schema.Columns[16];
			}
		}

		// Token: 0x1700125A RID: 4698
		// (get) Token: 0x06002EC0 RID: 11968 RVA: 0x000B2E30 File Offset: 0x000B1030
		public static TableSchema.TableColumn VatColumn
		{
			get
			{
				return MethaDonthuocChitiet.Schema.Columns[17];
			}
		}

		// Token: 0x1700125B RID: 4699
		// (get) Token: 0x06002EC1 RID: 11969 RVA: 0x000B2E54 File Offset: 0x000B1054
		public static TableSchema.TableColumn TuTucColumn
		{
			get
			{
				return MethaDonthuocChitiet.Schema.Columns[18];
			}
		}

		// Token: 0x1700125C RID: 4700
		// (get) Token: 0x06002EC2 RID: 11970 RVA: 0x000B2E78 File Offset: 0x000B1078
		public static TableSchema.TableColumn PhuthuColumn
		{
			get
			{
				return MethaDonthuocChitiet.Schema.Columns[19];
			}
		}

		// Token: 0x1700125D RID: 4701
		// (get) Token: 0x06002EC3 RID: 11971 RVA: 0x000B2E9C File Offset: 0x000B109C
		public static TableSchema.TableColumn PhuthuDungtuyenColumn
		{
			get
			{
				return MethaDonthuocChitiet.Schema.Columns[20];
			}
		}

		// Token: 0x1700125E RID: 4702
		// (get) Token: 0x06002EC4 RID: 11972 RVA: 0x000B2EC0 File Offset: 0x000B10C0
		public static TableSchema.TableColumn PhuthuTraituyenColumn
		{
			get
			{
				return MethaDonthuocChitiet.Schema.Columns[21];
			}
		}

		// Token: 0x1700125F RID: 4703
		// (get) Token: 0x06002EC5 RID: 11973 RVA: 0x000B2EE4 File Offset: 0x000B10E4
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return MethaDonthuocChitiet.Schema.Columns[22];
			}
		}

		// Token: 0x17001260 RID: 4704
		// (get) Token: 0x06002EC6 RID: 11974 RVA: 0x000B2F08 File Offset: 0x000B1108
		public static TableSchema.TableColumn DaDungColumn
		{
			get
			{
				return MethaDonthuocChitiet.Schema.Columns[23];
			}
		}

		// Token: 0x17001261 RID: 4705
		// (get) Token: 0x06002EC7 RID: 11975 RVA: 0x000B2F2C File Offset: 0x000B112C
		public static TableSchema.TableColumn HuyThuocColumn
		{
			get
			{
				return MethaDonthuocChitiet.Schema.Columns[24];
			}
		}

		// Token: 0x17001262 RID: 4706
		// (get) Token: 0x06002EC8 RID: 11976 RVA: 0x000B2F50 File Offset: 0x000B1150
		public static TableSchema.TableColumn NguoiHuyColumn
		{
			get
			{
				return MethaDonthuocChitiet.Schema.Columns[25];
			}
		}

		// Token: 0x17001263 RID: 4707
		// (get) Token: 0x06002EC9 RID: 11977 RVA: 0x000B2F74 File Offset: 0x000B1174
		public static TableSchema.TableColumn NgayHuyColumn
		{
			get
			{
				return MethaDonthuocChitiet.Schema.Columns[26];
			}
		}

		// Token: 0x17001264 RID: 4708
		// (get) Token: 0x06002ECA RID: 11978 RVA: 0x000B2F98 File Offset: 0x000B1198
		public static TableSchema.TableColumn LydoHuyColumn
		{
			get
			{
				return MethaDonthuocChitiet.Schema.Columns[27];
			}
		}

		// Token: 0x17001265 RID: 4709
		// (get) Token: 0x06002ECB RID: 11979 RVA: 0x000B2FBC File Offset: 0x000B11BC
		public static TableSchema.TableColumn IdHoadonColumn
		{
			get
			{
				return MethaDonthuocChitiet.Schema.Columns[28];
			}
		}

		// Token: 0x17001266 RID: 4710
		// (get) Token: 0x06002ECC RID: 11980 RVA: 0x000B2FE0 File Offset: 0x000B11E0
		public static TableSchema.TableColumn TrangthaiThanhtoanColumn
		{
			get
			{
				return MethaDonthuocChitiet.Schema.Columns[29];
			}
		}

		// Token: 0x17001267 RID: 4711
		// (get) Token: 0x06002ECD RID: 11981 RVA: 0x000B3004 File Offset: 0x000B1204
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return MethaDonthuocChitiet.Schema.Columns[30];
			}
		}

		// Token: 0x17001268 RID: 4712
		// (get) Token: 0x06002ECE RID: 11982 RVA: 0x000B3028 File Offset: 0x000B1228
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return MethaDonthuocChitiet.Schema.Columns[31];
			}
		}

		// Token: 0x17001269 RID: 4713
		// (get) Token: 0x06002ECF RID: 11983 RVA: 0x000B304C File Offset: 0x000B124C
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return MethaDonthuocChitiet.Schema.Columns[32];
			}
		}

		// Token: 0x1700126A RID: 4714
		// (get) Token: 0x06002ED0 RID: 11984 RVA: 0x000B3070 File Offset: 0x000B1270
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return MethaDonthuocChitiet.Schema.Columns[33];
			}
		}

		// Token: 0x1700126B RID: 4715
		// (get) Token: 0x06002ED1 RID: 11985 RVA: 0x000B3094 File Offset: 0x000B1294
		public static TableSchema.TableColumn LastActionColumn
		{
			get
			{
				return MethaDonthuocChitiet.Schema.Columns[34];
			}
		}

		// Token: 0x06002ED2 RID: 11986 RVA: 0x000B30B8 File Offset: 0x000B12B8
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06002ED3 RID: 11987 RVA: 0x000B30D0 File Offset: 0x000B12D0
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06002ED4 RID: 11988 RVA: 0x000B30E8 File Offset: 0x000B12E8
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06002ED5 RID: 11989 RVA: 0x000B30F0 File Offset: 0x000B12F0
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002ED6 RID: 11990 RVA: 0x000B30F9 File Offset: 0x000B12F9
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002ED7 RID: 11991 RVA: 0x000B3102 File Offset: 0x000B1302
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002ED8 RID: 11992 RVA: 0x000B310C File Offset: 0x000B130C
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06002ED9 RID: 11993 RVA: 0x000B3124 File Offset: 0x000B1324
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06002EDA RID: 11994 RVA: 0x000B313C File Offset: 0x000B133C
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06002EDB RID: 11995 RVA: 0x000B3154 File Offset: 0x000B1354
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06002EDC RID: 11996 RVA: 0x000B316C File Offset: 0x000B136C
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06002EDD RID: 11997 RVA: 0x000B3184 File Offset: 0x000B1384
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06002EDE RID: 11998 RVA: 0x000B319B File Offset: 0x000B139B
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06002EDF RID: 11999 RVA: 0x000B31A3 File Offset: 0x000B13A3
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06002EE0 RID: 12000 RVA: 0x000B31AB File Offset: 0x000B13AB
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06002EE1 RID: 12001 RVA: 0x000B31B4 File Offset: 0x000B13B4
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06002EE2 RID: 12002 RVA: 0x000B31CC File Offset: 0x000B13CC
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06002EE3 RID: 12003 RVA: 0x000B31E4 File Offset: 0x000B13E4
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06002EE4 RID: 12004 RVA: 0x000B31FC File Offset: 0x000B13FC
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06002EE5 RID: 12005 RVA: 0x000B3213 File Offset: 0x000B1413
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06002EE6 RID: 12006 RVA: 0x000B3220 File Offset: 0x000B1420
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06002EE7 RID: 12007 RVA: 0x000B3238 File Offset: 0x000B1438
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06002EE8 RID: 12008 RVA: 0x000B3250 File Offset: 0x000B1450
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06002EE9 RID: 12009 RVA: 0x000B3268 File Offset: 0x000B1468
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06002EEA RID: 12010 RVA: 0x000B3280 File Offset: 0x000B1480
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06002EEB RID: 12011 RVA: 0x000B3298 File Offset: 0x000B1498
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06002EEC RID: 12012 RVA: 0x000B32A4 File Offset: 0x000B14A4
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06002EED RID: 12013 RVA: 0x000B32BB File Offset: 0x000B14BB
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06002EEE RID: 12014 RVA: 0x000B32C4 File Offset: 0x000B14C4
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06002EEF RID: 12015 RVA: 0x000B32D0 File Offset: 0x000B14D0
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06002EF0 RID: 12016 RVA: 0x000B32E7 File Offset: 0x000B14E7
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06002EF1 RID: 12017 RVA: 0x000B32EF File Offset: 0x000B14EF
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06002EF2 RID: 12018 RVA: 0x000B32F7 File Offset: 0x000B14F7
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06002EF3 RID: 12019 RVA: 0x000B3300 File Offset: 0x000B1500
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06002EF4 RID: 12020 RVA: 0x000B3317 File Offset: 0x000B1517
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06002EF5 RID: 12021 RVA: 0x000B3320 File Offset: 0x000B1520
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06002EF6 RID: 12022 RVA: 0x000B3337 File Offset: 0x000B1537
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06002EF7 RID: 12023 RVA: 0x000B3340 File Offset: 0x000B1540
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06002EF8 RID: 12024 RVA: 0x000B3358 File Offset: 0x000B1558
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06002EF9 RID: 12025 RVA: 0x000B3370 File Offset: 0x000B1570
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000157 RID: 343
		public struct Columns
		{
			// Token: 0x040009E1 RID: 2529
			public static string IdDonthuocChitiet = "id_donthuoc_chitiet";

			// Token: 0x040009E2 RID: 2530
			public static string IdDonthuoc = "id_donthuoc";

			// Token: 0x040009E3 RID: 2531
			public static string NgayKedon = "ngay_kedon";

			// Token: 0x040009E4 RID: 2532
			public static string IdThuoc = "id_thuoc";

			// Token: 0x040009E5 RID: 2533
			public static string IdThuockho = "id_thuockho";

			// Token: 0x040009E6 RID: 2534
			public static string IdKho = "id_kho";

			// Token: 0x040009E7 RID: 2535
			public static string IdLoaithuoc = "id_loaithuoc";

			// Token: 0x040009E8 RID: 2536
			public static string SoLuong = "so_luong";

			// Token: 0x040009E9 RID: 2537
			public static string NgayHethan = "ngay_hethan";

			// Token: 0x040009EA RID: 2538
			public static string SoluongSua = "soluong_sua";

			// Token: 0x040009EB RID: 2539
			public static string SoluongLinh = "soluong_linh";

			// Token: 0x040009EC RID: 2540
			public static string DonGia = "don_gia";

			// Token: 0x040009ED RID: 2541
			public static string NgayNhap = "ngay_nhap";

			// Token: 0x040009EE RID: 2542
			public static string GiaNhap = "gia_nhap";

			// Token: 0x040009EF RID: 2543
			public static string GiaBan = "gia_ban";

			// Token: 0x040009F0 RID: 2544
			public static string GiaBhyt = "gia_bhyt";

			// Token: 0x040009F1 RID: 2545
			public static string SoLo = "so_lo";

			// Token: 0x040009F2 RID: 2546
			public static string Vat = "vat";

			// Token: 0x040009F3 RID: 2547
			public static string TuTuc = "tu_tuc";

			// Token: 0x040009F4 RID: 2548
			public static string Phuthu = "phuthu";

			// Token: 0x040009F5 RID: 2549
			public static string PhuthuDungtuyen = "phuthu_dungtuyen";

			// Token: 0x040009F6 RID: 2550
			public static string PhuthuTraituyen = "phuthu_traituyen";

			// Token: 0x040009F7 RID: 2551
			public static string TrangThai = "trang_thai";

			// Token: 0x040009F8 RID: 2552
			public static string DaDung = "da_dung";

			// Token: 0x040009F9 RID: 2553
			public static string HuyThuoc = "huy_thuoc";

			// Token: 0x040009FA RID: 2554
			public static string NguoiHuy = "nguoi_huy";

			// Token: 0x040009FB RID: 2555
			public static string NgayHuy = "ngay_huy";

			// Token: 0x040009FC RID: 2556
			public static string LydoHuy = "lydo_huy";

			// Token: 0x040009FD RID: 2557
			public static string IdHoadon = "id_hoadon";

			// Token: 0x040009FE RID: 2558
			public static string TrangthaiThanhtoan = "trangthai_thanhtoan";

			// Token: 0x040009FF RID: 2559
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000A00 RID: 2560
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000A01 RID: 2561
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000A02 RID: 2562
			public static string NgaySua = "ngay_sua";

			// Token: 0x04000A03 RID: 2563
			public static string LastAction = "last_action";
		}
	}
}
