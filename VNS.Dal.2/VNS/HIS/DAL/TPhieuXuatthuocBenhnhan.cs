using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000278 RID: 632
	[Serializable]
	public class TPhieuXuatthuocBenhnhan : ActiveRecord<TPhieuXuatthuocBenhnhan>, IActiveRecord, IRecordBase
	{
		// Token: 0x06004DFE RID: 19966 RVA: 0x0013755C File Offset: 0x0013575C
		public TPhieuXuatthuocBenhnhan()
		{
			TPhieuXuatthuocBenhnhan.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06004DFF RID: 19967 RVA: 0x0013757B File Offset: 0x0013577B
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06004E00 RID: 19968 RVA: 0x00137588 File Offset: 0x00135788
		public TPhieuXuatthuocBenhnhan(bool useDatabaseDefaults)
		{
			TPhieuXuatthuocBenhnhan.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06004E01 RID: 19969 RVA: 0x001375BA File Offset: 0x001357BA
		public TPhieuXuatthuocBenhnhan(object keyID)
		{
			TPhieuXuatthuocBenhnhan.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06004E02 RID: 19970 RVA: 0x001375DA File Offset: 0x001357DA
		public TPhieuXuatthuocBenhnhan(string columnName, object columnValue)
		{
			TPhieuXuatthuocBenhnhan.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06004E03 RID: 19971 RVA: 0x001375FB File Offset: 0x001357FB
		protected static void SetSQLProps()
		{
			TPhieuXuatthuocBenhnhan.GetTableSchema();
		}

		// Token: 0x06004E04 RID: 19972 RVA: 0x00137604 File Offset: 0x00135804
		public static Query CreateQuery()
		{
			return new Query(TPhieuXuatthuocBenhnhan.Schema);
		}

		// Token: 0x17001A6C RID: 6764
		// (get) Token: 0x06004E05 RID: 19973 RVA: 0x00137620 File Offset: 0x00135820
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<TPhieuXuatthuocBenhnhan>.BaseSchema == null)
				{
					TPhieuXuatthuocBenhnhan.SetSQLProps();
				}
				return RecordBase<TPhieuXuatthuocBenhnhan>.BaseSchema;
			}
		}

		// Token: 0x06004E06 RID: 19974 RVA: 0x0013764C File Offset: 0x0013584C
		private static void GetTableSchema()
		{
			if (!RecordBase<TPhieuXuatthuocBenhnhan>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("t_phieu_xuatthuoc_benhnhan", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_phieu";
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
				tableColumn2.ColumnName = "id_donthuoc";
				tableColumn2.DataType = DbType.Int64;
				tableColumn2.MaxLength = 0;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = true;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "id_benhnhan";
				tableColumn3.DataType = DbType.Int64;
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
				tableColumn4.ColumnName = "ma_luotkham";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 10;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = true;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "ma_phieu";
				tableColumn5.DataType = DbType.String;
				tableColumn5.MaxLength = 50;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = true;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "ngay_xacnhan";
				tableColumn6.DataType = DbType.DateTime;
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
				tableColumn7.ColumnName = "ngay_chot";
				tableColumn7.DataType = DbType.DateTime;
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
				tableColumn8.ColumnName = "id_chot";
				tableColumn8.DataType = DbType.Int64;
				tableColumn8.MaxLength = 0;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = true;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "((0))";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "ngay_huychot";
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
				tableColumn10.ColumnName = "nguoi_huychot";
				tableColumn10.DataType = DbType.String;
				tableColumn10.MaxLength = 30;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "lydo_huychot";
				tableColumn11.DataType = DbType.String;
				tableColumn11.MaxLength = 255;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "ngay_kedon";
				tableColumn12.DataType = DbType.DateTime;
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
				tableColumn13.ColumnName = "ten_benhnhan";
				tableColumn13.DataType = DbType.String;
				tableColumn13.MaxLength = 100;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = true;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				tableColumn13.DefaultSetting = "";
				tableColumn13.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "ten_khongdau";
				tableColumn14.DataType = DbType.String;
				tableColumn14.MaxLength = 100;
				tableColumn14.AutoIncrement = false;
				tableColumn14.IsNullable = true;
				tableColumn14.IsPrimaryKey = false;
				tableColumn14.IsForeignKey = false;
				tableColumn14.IsReadOnly = false;
				tableColumn14.DefaultSetting = "";
				tableColumn14.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn14);
				TableSchema.TableColumn tableColumn15 = new TableSchema.TableColumn(table);
				tableColumn15.ColumnName = "gioi_tinh";
				tableColumn15.DataType = DbType.String;
				tableColumn15.MaxLength = 5;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = true;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				tableColumn15.DefaultSetting = "";
				tableColumn15.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn15);
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "chan_doan";
				tableColumn16.DataType = DbType.String;
				tableColumn16.MaxLength = 200;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = true;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				tableColumn16.DefaultSetting = "";
				tableColumn16.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "mabenh_chinh";
				tableColumn17.DataType = DbType.String;
				tableColumn17.MaxLength = 50;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = true;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				tableColumn17.DefaultSetting = "";
				tableColumn17.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "dia_chi";
				tableColumn18.DataType = DbType.String;
				tableColumn18.MaxLength = 200;
				tableColumn18.AutoIncrement = false;
				tableColumn18.IsNullable = true;
				tableColumn18.IsPrimaryKey = false;
				tableColumn18.IsForeignKey = false;
				tableColumn18.IsReadOnly = false;
				tableColumn18.DefaultSetting = "";
				tableColumn18.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn18);
				TableSchema.TableColumn tableColumn19 = new TableSchema.TableColumn(table);
				tableColumn19.ColumnName = "nam_sinh";
				tableColumn19.DataType = DbType.Int32;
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
				tableColumn20.ColumnName = "mathe_bhyt";
				tableColumn20.DataType = DbType.String;
				tableColumn20.MaxLength = 50;
				tableColumn20.AutoIncrement = false;
				tableColumn20.IsNullable = true;
				tableColumn20.IsPrimaryKey = false;
				tableColumn20.IsForeignKey = false;
				tableColumn20.IsReadOnly = false;
				tableColumn20.DefaultSetting = "";
				tableColumn20.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn20);
				TableSchema.TableColumn tableColumn21 = new TableSchema.TableColumn(table);
				tableColumn21.ColumnName = "id_doituong_kcb";
				tableColumn21.DataType = DbType.Int16;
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
				tableColumn22.ColumnName = "ma_doituong_kcb";
				tableColumn22.DataType = DbType.String;
				tableColumn22.MaxLength = 5;
				tableColumn22.AutoIncrement = false;
				tableColumn22.IsNullable = true;
				tableColumn22.IsPrimaryKey = false;
				tableColumn22.IsForeignKey = false;
				tableColumn22.IsReadOnly = false;
				tableColumn22.DefaultSetting = "";
				tableColumn22.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn22);
				TableSchema.TableColumn tableColumn23 = new TableSchema.TableColumn(table);
				tableColumn23.ColumnName = "id_capphat";
				tableColumn23.DataType = DbType.Int32;
				tableColumn23.MaxLength = 0;
				tableColumn23.AutoIncrement = false;
				tableColumn23.IsNullable = true;
				tableColumn23.IsPrimaryKey = false;
				tableColumn23.IsForeignKey = false;
				tableColumn23.IsReadOnly = false;
				tableColumn23.DefaultSetting = "((-1))";
				tableColumn23.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn23);
				TableSchema.TableColumn tableColumn24 = new TableSchema.TableColumn(table);
				tableColumn24.ColumnName = "id_nhanvien";
				tableColumn24.DataType = DbType.Int16;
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
				tableColumn25.ColumnName = "id_khoa_chidinh";
				tableColumn25.DataType = DbType.Int16;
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
				tableColumn26.ColumnName = "id_phong_chidinh";
				tableColumn26.DataType = DbType.Int16;
				tableColumn26.MaxLength = 0;
				tableColumn26.AutoIncrement = false;
				tableColumn26.IsNullable = true;
				tableColumn26.IsPrimaryKey = false;
				tableColumn26.IsForeignKey = false;
				tableColumn26.IsReadOnly = false;
				tableColumn26.DefaultSetting = "";
				tableColumn26.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn26);
				TableSchema.TableColumn tableColumn27 = new TableSchema.TableColumn(table);
				tableColumn27.ColumnName = "id_bacsi_kedon";
				tableColumn27.DataType = DbType.Int16;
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
				tableColumn28.ColumnName = "id_kho";
				tableColumn28.DataType = DbType.Int16;
				tableColumn28.MaxLength = 0;
				tableColumn28.AutoIncrement = false;
				tableColumn28.IsNullable = true;
				tableColumn28.IsPrimaryKey = false;
				tableColumn28.IsForeignKey = false;
				tableColumn28.IsReadOnly = false;
				tableColumn28.DefaultSetting = "";
				tableColumn28.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn28);
				TableSchema.TableColumn tableColumn29 = new TableSchema.TableColumn(table);
				tableColumn29.ColumnName = "noitru";
				tableColumn29.DataType = DbType.Byte;
				tableColumn29.MaxLength = 0;
				tableColumn29.AutoIncrement = false;
				tableColumn29.IsNullable = true;
				tableColumn29.IsPrimaryKey = false;
				tableColumn29.IsForeignKey = false;
				tableColumn29.IsReadOnly = false;
				tableColumn29.DefaultSetting = "((0))";
				tableColumn29.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn29);
				TableSchema.TableColumn tableColumn30 = new TableSchema.TableColumn(table);
				tableColumn30.ColumnName = "nguoi_phatthuoc";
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
				tableColumn33.ColumnName = "loai_phieu";
				tableColumn33.DataType = DbType.Byte;
				tableColumn33.MaxLength = 0;
				tableColumn33.AutoIncrement = false;
				tableColumn33.IsNullable = true;
				tableColumn33.IsPrimaryKey = false;
				tableColumn33.IsForeignKey = false;
				tableColumn33.IsReadOnly = false;
				tableColumn33.DefaultSetting = "";
				tableColumn33.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn33);
				TableSchema.TableColumn tableColumn34 = new TableSchema.TableColumn(table);
				tableColumn34.ColumnName = "ten_loaiphieu";
				tableColumn34.DataType = DbType.String;
				tableColumn34.MaxLength = 20;
				tableColumn34.AutoIncrement = false;
				tableColumn34.IsNullable = true;
				tableColumn34.IsPrimaryKey = false;
				tableColumn34.IsForeignKey = false;
				tableColumn34.IsReadOnly = false;
				tableColumn34.DefaultSetting = "";
				tableColumn34.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn34);
				TableSchema.TableColumn tableColumn35 = new TableSchema.TableColumn(table);
				tableColumn35.ColumnName = "quay_thuoc";
				tableColumn35.DataType = DbType.Byte;
				tableColumn35.MaxLength = 0;
				tableColumn35.AutoIncrement = false;
				tableColumn35.IsNullable = true;
				tableColumn35.IsPrimaryKey = false;
				tableColumn35.IsForeignKey = false;
				tableColumn35.IsReadOnly = false;
				tableColumn35.DefaultSetting = "";
				tableColumn35.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn35);
				TableSchema.TableColumn tableColumn36 = new TableSchema.TableColumn(table);
				tableColumn36.ColumnName = "kieu_thuocvattu";
				tableColumn36.DataType = DbType.String;
				tableColumn36.MaxLength = 10;
				tableColumn36.AutoIncrement = false;
				tableColumn36.IsNullable = true;
				tableColumn36.IsPrimaryKey = false;
				tableColumn36.IsForeignKey = false;
				tableColumn36.IsReadOnly = false;
				tableColumn36.DefaultSetting = "";
				tableColumn36.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn36);
				RecordBase<TPhieuXuatthuocBenhnhan>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("t_phieu_xuatthuoc_benhnhan", table);
			}
		}

		// Token: 0x17001A6D RID: 6765
		// (get) Token: 0x06004E07 RID: 19975 RVA: 0x0013883C File Offset: 0x00136A3C
		// (set) Token: 0x06004E08 RID: 19976 RVA: 0x00138859 File Offset: 0x00136A59
		[XmlAttribute("IdPhieu")]
		[Bindable(true)]
		public long IdPhieu
		{
			get
			{
				return base.GetColumnValue<long>(TPhieuXuatthuocBenhnhan.Columns.IdPhieu);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhan.Columns.IdPhieu, value);
			}
		}

		// Token: 0x17001A6E RID: 6766
		// (get) Token: 0x06004E09 RID: 19977 RVA: 0x00138870 File Offset: 0x00136A70
		// (set) Token: 0x06004E0A RID: 19978 RVA: 0x0013888D File Offset: 0x00136A8D
		[XmlAttribute("IdDonthuoc")]
		[Bindable(true)]
		public long? IdDonthuoc
		{
			get
			{
				return base.GetColumnValue<long?>(TPhieuXuatthuocBenhnhan.Columns.IdDonthuoc);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhan.Columns.IdDonthuoc, value);
			}
		}

		// Token: 0x17001A6F RID: 6767
		// (get) Token: 0x06004E0B RID: 19979 RVA: 0x001388A4 File Offset: 0x00136AA4
		// (set) Token: 0x06004E0C RID: 19980 RVA: 0x001388C1 File Offset: 0x00136AC1
		[XmlAttribute("IdBenhnhan")]
		[Bindable(true)]
		public long? IdBenhnhan
		{
			get
			{
				return base.GetColumnValue<long?>(TPhieuXuatthuocBenhnhan.Columns.IdBenhnhan);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhan.Columns.IdBenhnhan, value);
			}
		}

		// Token: 0x17001A70 RID: 6768
		// (get) Token: 0x06004E0D RID: 19981 RVA: 0x001388D8 File Offset: 0x00136AD8
		// (set) Token: 0x06004E0E RID: 19982 RVA: 0x001388F5 File Offset: 0x00136AF5
		[Bindable(true)]
		[XmlAttribute("MaLuotkham")]
		public string MaLuotkham
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuXuatthuocBenhnhan.Columns.MaLuotkham);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhan.Columns.MaLuotkham, value);
			}
		}

		// Token: 0x17001A71 RID: 6769
		// (get) Token: 0x06004E0F RID: 19983 RVA: 0x00138908 File Offset: 0x00136B08
		// (set) Token: 0x06004E10 RID: 19984 RVA: 0x00138925 File Offset: 0x00136B25
		[Bindable(true)]
		[XmlAttribute("MaPhieu")]
		public string MaPhieu
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuXuatthuocBenhnhan.Columns.MaPhieu);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhan.Columns.MaPhieu, value);
			}
		}

		// Token: 0x17001A72 RID: 6770
		// (get) Token: 0x06004E11 RID: 19985 RVA: 0x00138938 File Offset: 0x00136B38
		// (set) Token: 0x06004E12 RID: 19986 RVA: 0x00138955 File Offset: 0x00136B55
		[XmlAttribute("NgayXacnhan")]
		[Bindable(true)]
		public DateTime? NgayXacnhan
		{
			get
			{
				return base.GetColumnValue<DateTime?>(TPhieuXuatthuocBenhnhan.Columns.NgayXacnhan);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhan.Columns.NgayXacnhan, value);
			}
		}

		// Token: 0x17001A73 RID: 6771
		// (get) Token: 0x06004E13 RID: 19987 RVA: 0x0013896C File Offset: 0x00136B6C
		// (set) Token: 0x06004E14 RID: 19988 RVA: 0x00138989 File Offset: 0x00136B89
		[XmlAttribute("NgayChot")]
		[Bindable(true)]
		public DateTime? NgayChot
		{
			get
			{
				return base.GetColumnValue<DateTime?>(TPhieuXuatthuocBenhnhan.Columns.NgayChot);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhan.Columns.NgayChot, value);
			}
		}

		// Token: 0x17001A74 RID: 6772
		// (get) Token: 0x06004E15 RID: 19989 RVA: 0x001389A0 File Offset: 0x00136BA0
		// (set) Token: 0x06004E16 RID: 19990 RVA: 0x001389BD File Offset: 0x00136BBD
		[XmlAttribute("IdChot")]
		[Bindable(true)]
		public long? IdChot
		{
			get
			{
				return base.GetColumnValue<long?>(TPhieuXuatthuocBenhnhan.Columns.IdChot);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhan.Columns.IdChot, value);
			}
		}

		// Token: 0x17001A75 RID: 6773
		// (get) Token: 0x06004E17 RID: 19991 RVA: 0x001389D4 File Offset: 0x00136BD4
		// (set) Token: 0x06004E18 RID: 19992 RVA: 0x001389F1 File Offset: 0x00136BF1
		[XmlAttribute("NgayHuychot")]
		[Bindable(true)]
		public DateTime? NgayHuychot
		{
			get
			{
				return base.GetColumnValue<DateTime?>(TPhieuXuatthuocBenhnhan.Columns.NgayHuychot);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhan.Columns.NgayHuychot, value);
			}
		}

		// Token: 0x17001A76 RID: 6774
		// (get) Token: 0x06004E19 RID: 19993 RVA: 0x00138A08 File Offset: 0x00136C08
		// (set) Token: 0x06004E1A RID: 19994 RVA: 0x00138A25 File Offset: 0x00136C25
		[XmlAttribute("NguoiHuychot")]
		[Bindable(true)]
		public string NguoiHuychot
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuXuatthuocBenhnhan.Columns.NguoiHuychot);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhan.Columns.NguoiHuychot, value);
			}
		}

		// Token: 0x17001A77 RID: 6775
		// (get) Token: 0x06004E1B RID: 19995 RVA: 0x00138A38 File Offset: 0x00136C38
		// (set) Token: 0x06004E1C RID: 19996 RVA: 0x00138A55 File Offset: 0x00136C55
		[XmlAttribute("LydoHuychot")]
		[Bindable(true)]
		public string LydoHuychot
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuXuatthuocBenhnhan.Columns.LydoHuychot);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhan.Columns.LydoHuychot, value);
			}
		}

		// Token: 0x17001A78 RID: 6776
		// (get) Token: 0x06004E1D RID: 19997 RVA: 0x00138A68 File Offset: 0x00136C68
		// (set) Token: 0x06004E1E RID: 19998 RVA: 0x00138A85 File Offset: 0x00136C85
		[XmlAttribute("NgayKedon")]
		[Bindable(true)]
		public DateTime? NgayKedon
		{
			get
			{
				return base.GetColumnValue<DateTime?>(TPhieuXuatthuocBenhnhan.Columns.NgayKedon);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhan.Columns.NgayKedon, value);
			}
		}

		// Token: 0x17001A79 RID: 6777
		// (get) Token: 0x06004E1F RID: 19999 RVA: 0x00138A9C File Offset: 0x00136C9C
		// (set) Token: 0x06004E20 RID: 20000 RVA: 0x00138AB9 File Offset: 0x00136CB9
		[XmlAttribute("TenBenhnhan")]
		[Bindable(true)]
		public string TenBenhnhan
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuXuatthuocBenhnhan.Columns.TenBenhnhan);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhan.Columns.TenBenhnhan, value);
			}
		}

		// Token: 0x17001A7A RID: 6778
		// (get) Token: 0x06004E21 RID: 20001 RVA: 0x00138ACC File Offset: 0x00136CCC
		// (set) Token: 0x06004E22 RID: 20002 RVA: 0x00138AE9 File Offset: 0x00136CE9
		[Bindable(true)]
		[XmlAttribute("TenKhongdau")]
		public string TenKhongdau
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuXuatthuocBenhnhan.Columns.TenKhongdau);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhan.Columns.TenKhongdau, value);
			}
		}

		// Token: 0x17001A7B RID: 6779
		// (get) Token: 0x06004E23 RID: 20003 RVA: 0x00138AFC File Offset: 0x00136CFC
		// (set) Token: 0x06004E24 RID: 20004 RVA: 0x00138B19 File Offset: 0x00136D19
		[XmlAttribute("GioiTinh")]
		[Bindable(true)]
		public string GioiTinh
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuXuatthuocBenhnhan.Columns.GioiTinh);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhan.Columns.GioiTinh, value);
			}
		}

		// Token: 0x17001A7C RID: 6780
		// (get) Token: 0x06004E25 RID: 20005 RVA: 0x00138B2C File Offset: 0x00136D2C
		// (set) Token: 0x06004E26 RID: 20006 RVA: 0x00138B49 File Offset: 0x00136D49
		[Bindable(true)]
		[XmlAttribute("ChanDoan")]
		public string ChanDoan
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuXuatthuocBenhnhan.Columns.ChanDoan);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhan.Columns.ChanDoan, value);
			}
		}

		// Token: 0x17001A7D RID: 6781
		// (get) Token: 0x06004E27 RID: 20007 RVA: 0x00138B5C File Offset: 0x00136D5C
		// (set) Token: 0x06004E28 RID: 20008 RVA: 0x00138B79 File Offset: 0x00136D79
		[XmlAttribute("MabenhChinh")]
		[Bindable(true)]
		public string MabenhChinh
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuXuatthuocBenhnhan.Columns.MabenhChinh);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhan.Columns.MabenhChinh, value);
			}
		}

		// Token: 0x17001A7E RID: 6782
		// (get) Token: 0x06004E29 RID: 20009 RVA: 0x00138B8C File Offset: 0x00136D8C
		// (set) Token: 0x06004E2A RID: 20010 RVA: 0x00138BA9 File Offset: 0x00136DA9
		[Bindable(true)]
		[XmlAttribute("DiaChi")]
		public string DiaChi
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuXuatthuocBenhnhan.Columns.DiaChi);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhan.Columns.DiaChi, value);
			}
		}

		// Token: 0x17001A7F RID: 6783
		// (get) Token: 0x06004E2B RID: 20011 RVA: 0x00138BBC File Offset: 0x00136DBC
		// (set) Token: 0x06004E2C RID: 20012 RVA: 0x00138BD9 File Offset: 0x00136DD9
		[XmlAttribute("NamSinh")]
		[Bindable(true)]
		public int? NamSinh
		{
			get
			{
				return base.GetColumnValue<int?>(TPhieuXuatthuocBenhnhan.Columns.NamSinh);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhan.Columns.NamSinh, value);
			}
		}

		// Token: 0x17001A80 RID: 6784
		// (get) Token: 0x06004E2D RID: 20013 RVA: 0x00138BF0 File Offset: 0x00136DF0
		// (set) Token: 0x06004E2E RID: 20014 RVA: 0x00138C0D File Offset: 0x00136E0D
		[XmlAttribute("MatheBhyt")]
		[Bindable(true)]
		public string MatheBhyt
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuXuatthuocBenhnhan.Columns.MatheBhyt);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhan.Columns.MatheBhyt, value);
			}
		}

		// Token: 0x17001A81 RID: 6785
		// (get) Token: 0x06004E2F RID: 20015 RVA: 0x00138C20 File Offset: 0x00136E20
		// (set) Token: 0x06004E30 RID: 20016 RVA: 0x00138C3D File Offset: 0x00136E3D
		[Bindable(true)]
		[XmlAttribute("IdDoituongKcb")]
		public short? IdDoituongKcb
		{
			get
			{
				return base.GetColumnValue<short?>(TPhieuXuatthuocBenhnhan.Columns.IdDoituongKcb);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhan.Columns.IdDoituongKcb, value);
			}
		}

		// Token: 0x17001A82 RID: 6786
		// (get) Token: 0x06004E31 RID: 20017 RVA: 0x00138C54 File Offset: 0x00136E54
		// (set) Token: 0x06004E32 RID: 20018 RVA: 0x00138C71 File Offset: 0x00136E71
		[Bindable(true)]
		[XmlAttribute("MaDoituongKcb")]
		public string MaDoituongKcb
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuXuatthuocBenhnhan.Columns.MaDoituongKcb);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhan.Columns.MaDoituongKcb, value);
			}
		}

		// Token: 0x17001A83 RID: 6787
		// (get) Token: 0x06004E33 RID: 20019 RVA: 0x00138C84 File Offset: 0x00136E84
		// (set) Token: 0x06004E34 RID: 20020 RVA: 0x00138CA1 File Offset: 0x00136EA1
		[Bindable(true)]
		[XmlAttribute("IdCapphat")]
		public int? IdCapphat
		{
			get
			{
				return base.GetColumnValue<int?>(TPhieuXuatthuocBenhnhan.Columns.IdCapphat);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhan.Columns.IdCapphat, value);
			}
		}

		// Token: 0x17001A84 RID: 6788
		// (get) Token: 0x06004E35 RID: 20021 RVA: 0x00138CB8 File Offset: 0x00136EB8
		// (set) Token: 0x06004E36 RID: 20022 RVA: 0x00138CD5 File Offset: 0x00136ED5
		[Bindable(true)]
		[XmlAttribute("IdNhanvien")]
		public short? IdNhanvien
		{
			get
			{
				return base.GetColumnValue<short?>(TPhieuXuatthuocBenhnhan.Columns.IdNhanvien);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhan.Columns.IdNhanvien, value);
			}
		}

		// Token: 0x17001A85 RID: 6789
		// (get) Token: 0x06004E37 RID: 20023 RVA: 0x00138CEC File Offset: 0x00136EEC
		// (set) Token: 0x06004E38 RID: 20024 RVA: 0x00138D09 File Offset: 0x00136F09
		[Bindable(true)]
		[XmlAttribute("IdKhoaChidinh")]
		public short? IdKhoaChidinh
		{
			get
			{
				return base.GetColumnValue<short?>(TPhieuXuatthuocBenhnhan.Columns.IdKhoaChidinh);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhan.Columns.IdKhoaChidinh, value);
			}
		}

		// Token: 0x17001A86 RID: 6790
		// (get) Token: 0x06004E39 RID: 20025 RVA: 0x00138D20 File Offset: 0x00136F20
		// (set) Token: 0x06004E3A RID: 20026 RVA: 0x00138D3D File Offset: 0x00136F3D
		[XmlAttribute("IdPhongChidinh")]
		[Bindable(true)]
		public short? IdPhongChidinh
		{
			get
			{
				return base.GetColumnValue<short?>(TPhieuXuatthuocBenhnhan.Columns.IdPhongChidinh);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhan.Columns.IdPhongChidinh, value);
			}
		}

		// Token: 0x17001A87 RID: 6791
		// (get) Token: 0x06004E3B RID: 20027 RVA: 0x00138D54 File Offset: 0x00136F54
		// (set) Token: 0x06004E3C RID: 20028 RVA: 0x00138D71 File Offset: 0x00136F71
		[Bindable(true)]
		[XmlAttribute("IdBacsiKedon")]
		public short? IdBacsiKedon
		{
			get
			{
				return base.GetColumnValue<short?>(TPhieuXuatthuocBenhnhan.Columns.IdBacsiKedon);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhan.Columns.IdBacsiKedon, value);
			}
		}

		// Token: 0x17001A88 RID: 6792
		// (get) Token: 0x06004E3D RID: 20029 RVA: 0x00138D88 File Offset: 0x00136F88
		// (set) Token: 0x06004E3E RID: 20030 RVA: 0x00138DA5 File Offset: 0x00136FA5
		[XmlAttribute("IdKho")]
		[Bindable(true)]
		public short? IdKho
		{
			get
			{
				return base.GetColumnValue<short?>(TPhieuXuatthuocBenhnhan.Columns.IdKho);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhan.Columns.IdKho, value);
			}
		}

		// Token: 0x17001A89 RID: 6793
		// (get) Token: 0x06004E3F RID: 20031 RVA: 0x00138DBC File Offset: 0x00136FBC
		// (set) Token: 0x06004E40 RID: 20032 RVA: 0x00138DD9 File Offset: 0x00136FD9
		[XmlAttribute("Noitru")]
		[Bindable(true)]
		public byte? Noitru
		{
			get
			{
				return base.GetColumnValue<byte?>(TPhieuXuatthuocBenhnhan.Columns.Noitru);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhan.Columns.Noitru, value);
			}
		}

		// Token: 0x17001A8A RID: 6794
		// (get) Token: 0x06004E41 RID: 20033 RVA: 0x00138DF0 File Offset: 0x00136FF0
		// (set) Token: 0x06004E42 RID: 20034 RVA: 0x00138E0D File Offset: 0x0013700D
		[Bindable(true)]
		[XmlAttribute("NguoiPhatthuoc")]
		public string NguoiPhatthuoc
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuXuatthuocBenhnhan.Columns.NguoiPhatthuoc);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhan.Columns.NguoiPhatthuoc, value);
			}
		}

		// Token: 0x17001A8B RID: 6795
		// (get) Token: 0x06004E43 RID: 20035 RVA: 0x00138E20 File Offset: 0x00137020
		// (set) Token: 0x06004E44 RID: 20036 RVA: 0x00138E3D File Offset: 0x0013703D
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuXuatthuocBenhnhan.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhan.Columns.NguoiTao, value);
			}
		}

		// Token: 0x17001A8C RID: 6796
		// (get) Token: 0x06004E45 RID: 20037 RVA: 0x00138E50 File Offset: 0x00137050
		// (set) Token: 0x06004E46 RID: 20038 RVA: 0x00138E6D File Offset: 0x0013706D
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
		public DateTime? NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(TPhieuXuatthuocBenhnhan.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhan.Columns.NgayTao, value);
			}
		}

		// Token: 0x17001A8D RID: 6797
		// (get) Token: 0x06004E47 RID: 20039 RVA: 0x00138E84 File Offset: 0x00137084
		// (set) Token: 0x06004E48 RID: 20040 RVA: 0x00138EA1 File Offset: 0x001370A1
		[XmlAttribute("LoaiPhieu")]
		[Bindable(true)]
		public byte? LoaiPhieu
		{
			get
			{
				return base.GetColumnValue<byte?>(TPhieuXuatthuocBenhnhan.Columns.LoaiPhieu);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhan.Columns.LoaiPhieu, value);
			}
		}

		// Token: 0x17001A8E RID: 6798
		// (get) Token: 0x06004E49 RID: 20041 RVA: 0x00138EB8 File Offset: 0x001370B8
		// (set) Token: 0x06004E4A RID: 20042 RVA: 0x00138ED5 File Offset: 0x001370D5
		[XmlAttribute("TenLoaiphieu")]
		[Bindable(true)]
		public string TenLoaiphieu
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuXuatthuocBenhnhan.Columns.TenLoaiphieu);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhan.Columns.TenLoaiphieu, value);
			}
		}

		// Token: 0x17001A8F RID: 6799
		// (get) Token: 0x06004E4B RID: 20043 RVA: 0x00138EE8 File Offset: 0x001370E8
		// (set) Token: 0x06004E4C RID: 20044 RVA: 0x00138F05 File Offset: 0x00137105
		[Bindable(true)]
		[XmlAttribute("QuayThuoc")]
		public byte? QuayThuoc
		{
			get
			{
				return base.GetColumnValue<byte?>(TPhieuXuatthuocBenhnhan.Columns.QuayThuoc);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhan.Columns.QuayThuoc, value);
			}
		}

		// Token: 0x17001A90 RID: 6800
		// (get) Token: 0x06004E4D RID: 20045 RVA: 0x00138F1C File Offset: 0x0013711C
		// (set) Token: 0x06004E4E RID: 20046 RVA: 0x00138F39 File Offset: 0x00137139
		[XmlAttribute("KieuThuocvattu")]
		[Bindable(true)]
		public string KieuThuocvattu
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuXuatthuocBenhnhan.Columns.KieuThuocvattu);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhan.Columns.KieuThuocvattu, value);
			}
		}

		// Token: 0x06004E4F RID: 20047 RVA: 0x00138F4C File Offset: 0x0013714C
		public static void Insert(long? varIdDonthuoc, long? varIdBenhnhan, string varMaLuotkham, string varMaPhieu, DateTime? varNgayXacnhan, DateTime? varNgayChot, long? varIdChot, DateTime? varNgayHuychot, string varNguoiHuychot, string varLydoHuychot, DateTime? varNgayKedon, string varTenBenhnhan, string varTenKhongdau, string varGioiTinh, string varChanDoan, string varMabenhChinh, string varDiaChi, int? varNamSinh, string varMatheBhyt, short? varIdDoituongKcb, string varMaDoituongKcb, int? varIdCapphat, short? varIdNhanvien, short? varIdKhoaChidinh, short? varIdPhongChidinh, short? varIdBacsiKedon, short? varIdKho, byte? varNoitru, string varNguoiPhatthuoc, string varNguoiTao, DateTime? varNgayTao, byte? varLoaiPhieu, string varTenLoaiphieu, byte? varQuayThuoc, string varKieuThuocvattu)
		{
			TPhieuXuatthuocBenhnhan tphieuXuatthuocBenhnhan = new TPhieuXuatthuocBenhnhan();
			tphieuXuatthuocBenhnhan.IdDonthuoc = varIdDonthuoc;
			tphieuXuatthuocBenhnhan.IdBenhnhan = varIdBenhnhan;
			tphieuXuatthuocBenhnhan.MaLuotkham = varMaLuotkham;
			tphieuXuatthuocBenhnhan.MaPhieu = varMaPhieu;
			tphieuXuatthuocBenhnhan.NgayXacnhan = varNgayXacnhan;
			tphieuXuatthuocBenhnhan.NgayChot = varNgayChot;
			tphieuXuatthuocBenhnhan.IdChot = varIdChot;
			tphieuXuatthuocBenhnhan.NgayHuychot = varNgayHuychot;
			tphieuXuatthuocBenhnhan.NguoiHuychot = varNguoiHuychot;
			tphieuXuatthuocBenhnhan.LydoHuychot = varLydoHuychot;
			tphieuXuatthuocBenhnhan.NgayKedon = varNgayKedon;
			tphieuXuatthuocBenhnhan.TenBenhnhan = varTenBenhnhan;
			tphieuXuatthuocBenhnhan.TenKhongdau = varTenKhongdau;
			tphieuXuatthuocBenhnhan.GioiTinh = varGioiTinh;
			tphieuXuatthuocBenhnhan.ChanDoan = varChanDoan;
			tphieuXuatthuocBenhnhan.MabenhChinh = varMabenhChinh;
			tphieuXuatthuocBenhnhan.DiaChi = varDiaChi;
			tphieuXuatthuocBenhnhan.NamSinh = varNamSinh;
			tphieuXuatthuocBenhnhan.MatheBhyt = varMatheBhyt;
			tphieuXuatthuocBenhnhan.IdDoituongKcb = varIdDoituongKcb;
			tphieuXuatthuocBenhnhan.MaDoituongKcb = varMaDoituongKcb;
			tphieuXuatthuocBenhnhan.IdCapphat = varIdCapphat;
			tphieuXuatthuocBenhnhan.IdNhanvien = varIdNhanvien;
			tphieuXuatthuocBenhnhan.IdKhoaChidinh = varIdKhoaChidinh;
			tphieuXuatthuocBenhnhan.IdPhongChidinh = varIdPhongChidinh;
			tphieuXuatthuocBenhnhan.IdBacsiKedon = varIdBacsiKedon;
			tphieuXuatthuocBenhnhan.IdKho = varIdKho;
			tphieuXuatthuocBenhnhan.Noitru = varNoitru;
			tphieuXuatthuocBenhnhan.NguoiPhatthuoc = varNguoiPhatthuoc;
			tphieuXuatthuocBenhnhan.NguoiTao = varNguoiTao;
			tphieuXuatthuocBenhnhan.NgayTao = varNgayTao;
			tphieuXuatthuocBenhnhan.LoaiPhieu = varLoaiPhieu;
			tphieuXuatthuocBenhnhan.TenLoaiphieu = varTenLoaiphieu;
			tphieuXuatthuocBenhnhan.QuayThuoc = varQuayThuoc;
			tphieuXuatthuocBenhnhan.KieuThuocvattu = varKieuThuocvattu;
			if (HttpContext.Current != null)
			{
				tphieuXuatthuocBenhnhan.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tphieuXuatthuocBenhnhan.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06004E50 RID: 20048 RVA: 0x001390D8 File Offset: 0x001372D8
		public static void Update(long varIdPhieu, long? varIdDonthuoc, long? varIdBenhnhan, string varMaLuotkham, string varMaPhieu, DateTime? varNgayXacnhan, DateTime? varNgayChot, long? varIdChot, DateTime? varNgayHuychot, string varNguoiHuychot, string varLydoHuychot, DateTime? varNgayKedon, string varTenBenhnhan, string varTenKhongdau, string varGioiTinh, string varChanDoan, string varMabenhChinh, string varDiaChi, int? varNamSinh, string varMatheBhyt, short? varIdDoituongKcb, string varMaDoituongKcb, int? varIdCapphat, short? varIdNhanvien, short? varIdKhoaChidinh, short? varIdPhongChidinh, short? varIdBacsiKedon, short? varIdKho, byte? varNoitru, string varNguoiPhatthuoc, string varNguoiTao, DateTime? varNgayTao, byte? varLoaiPhieu, string varTenLoaiphieu, byte? varQuayThuoc, string varKieuThuocvattu)
		{
			TPhieuXuatthuocBenhnhan tphieuXuatthuocBenhnhan = new TPhieuXuatthuocBenhnhan();
			tphieuXuatthuocBenhnhan.IdPhieu = varIdPhieu;
			tphieuXuatthuocBenhnhan.IdDonthuoc = varIdDonthuoc;
			tphieuXuatthuocBenhnhan.IdBenhnhan = varIdBenhnhan;
			tphieuXuatthuocBenhnhan.MaLuotkham = varMaLuotkham;
			tphieuXuatthuocBenhnhan.MaPhieu = varMaPhieu;
			tphieuXuatthuocBenhnhan.NgayXacnhan = varNgayXacnhan;
			tphieuXuatthuocBenhnhan.NgayChot = varNgayChot;
			tphieuXuatthuocBenhnhan.IdChot = varIdChot;
			tphieuXuatthuocBenhnhan.NgayHuychot = varNgayHuychot;
			tphieuXuatthuocBenhnhan.NguoiHuychot = varNguoiHuychot;
			tphieuXuatthuocBenhnhan.LydoHuychot = varLydoHuychot;
			tphieuXuatthuocBenhnhan.NgayKedon = varNgayKedon;
			tphieuXuatthuocBenhnhan.TenBenhnhan = varTenBenhnhan;
			tphieuXuatthuocBenhnhan.TenKhongdau = varTenKhongdau;
			tphieuXuatthuocBenhnhan.GioiTinh = varGioiTinh;
			tphieuXuatthuocBenhnhan.ChanDoan = varChanDoan;
			tphieuXuatthuocBenhnhan.MabenhChinh = varMabenhChinh;
			tphieuXuatthuocBenhnhan.DiaChi = varDiaChi;
			tphieuXuatthuocBenhnhan.NamSinh = varNamSinh;
			tphieuXuatthuocBenhnhan.MatheBhyt = varMatheBhyt;
			tphieuXuatthuocBenhnhan.IdDoituongKcb = varIdDoituongKcb;
			tphieuXuatthuocBenhnhan.MaDoituongKcb = varMaDoituongKcb;
			tphieuXuatthuocBenhnhan.IdCapphat = varIdCapphat;
			tphieuXuatthuocBenhnhan.IdNhanvien = varIdNhanvien;
			tphieuXuatthuocBenhnhan.IdKhoaChidinh = varIdKhoaChidinh;
			tphieuXuatthuocBenhnhan.IdPhongChidinh = varIdPhongChidinh;
			tphieuXuatthuocBenhnhan.IdBacsiKedon = varIdBacsiKedon;
			tphieuXuatthuocBenhnhan.IdKho = varIdKho;
			tphieuXuatthuocBenhnhan.Noitru = varNoitru;
			tphieuXuatthuocBenhnhan.NguoiPhatthuoc = varNguoiPhatthuoc;
			tphieuXuatthuocBenhnhan.NguoiTao = varNguoiTao;
			tphieuXuatthuocBenhnhan.NgayTao = varNgayTao;
			tphieuXuatthuocBenhnhan.LoaiPhieu = varLoaiPhieu;
			tphieuXuatthuocBenhnhan.TenLoaiphieu = varTenLoaiphieu;
			tphieuXuatthuocBenhnhan.QuayThuoc = varQuayThuoc;
			tphieuXuatthuocBenhnhan.KieuThuocvattu = varKieuThuocvattu;
			tphieuXuatthuocBenhnhan.IsNew = false;
			if (HttpContext.Current != null)
			{
				tphieuXuatthuocBenhnhan.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tphieuXuatthuocBenhnhan.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17001A91 RID: 6801
		// (get) Token: 0x06004E51 RID: 20049 RVA: 0x00139274 File Offset: 0x00137474
		public static TableSchema.TableColumn IdPhieuColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[0];
			}
		}

		// Token: 0x17001A92 RID: 6802
		// (get) Token: 0x06004E52 RID: 20050 RVA: 0x00139298 File Offset: 0x00137498
		public static TableSchema.TableColumn IdDonthuocColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[1];
			}
		}

		// Token: 0x17001A93 RID: 6803
		// (get) Token: 0x06004E53 RID: 20051 RVA: 0x001392BC File Offset: 0x001374BC
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[2];
			}
		}

		// Token: 0x17001A94 RID: 6804
		// (get) Token: 0x06004E54 RID: 20052 RVA: 0x001392E0 File Offset: 0x001374E0
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[3];
			}
		}

		// Token: 0x17001A95 RID: 6805
		// (get) Token: 0x06004E55 RID: 20053 RVA: 0x00139304 File Offset: 0x00137504
		public static TableSchema.TableColumn MaPhieuColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[4];
			}
		}

		// Token: 0x17001A96 RID: 6806
		// (get) Token: 0x06004E56 RID: 20054 RVA: 0x00139328 File Offset: 0x00137528
		public static TableSchema.TableColumn NgayXacnhanColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[5];
			}
		}

		// Token: 0x17001A97 RID: 6807
		// (get) Token: 0x06004E57 RID: 20055 RVA: 0x0013934C File Offset: 0x0013754C
		public static TableSchema.TableColumn NgayChotColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[6];
			}
		}

		// Token: 0x17001A98 RID: 6808
		// (get) Token: 0x06004E58 RID: 20056 RVA: 0x00139370 File Offset: 0x00137570
		public static TableSchema.TableColumn IdChotColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[7];
			}
		}

		// Token: 0x17001A99 RID: 6809
		// (get) Token: 0x06004E59 RID: 20057 RVA: 0x00139394 File Offset: 0x00137594
		public static TableSchema.TableColumn NgayHuychotColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[8];
			}
		}

		// Token: 0x17001A9A RID: 6810
		// (get) Token: 0x06004E5A RID: 20058 RVA: 0x001393B8 File Offset: 0x001375B8
		public static TableSchema.TableColumn NguoiHuychotColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[9];
			}
		}

		// Token: 0x17001A9B RID: 6811
		// (get) Token: 0x06004E5B RID: 20059 RVA: 0x001393DC File Offset: 0x001375DC
		public static TableSchema.TableColumn LydoHuychotColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[10];
			}
		}

		// Token: 0x17001A9C RID: 6812
		// (get) Token: 0x06004E5C RID: 20060 RVA: 0x00139400 File Offset: 0x00137600
		public static TableSchema.TableColumn NgayKedonColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[11];
			}
		}

		// Token: 0x17001A9D RID: 6813
		// (get) Token: 0x06004E5D RID: 20061 RVA: 0x00139424 File Offset: 0x00137624
		public static TableSchema.TableColumn TenBenhnhanColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[12];
			}
		}

		// Token: 0x17001A9E RID: 6814
		// (get) Token: 0x06004E5E RID: 20062 RVA: 0x00139448 File Offset: 0x00137648
		public static TableSchema.TableColumn TenKhongdauColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[13];
			}
		}

		// Token: 0x17001A9F RID: 6815
		// (get) Token: 0x06004E5F RID: 20063 RVA: 0x0013946C File Offset: 0x0013766C
		public static TableSchema.TableColumn GioiTinhColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[14];
			}
		}

		// Token: 0x17001AA0 RID: 6816
		// (get) Token: 0x06004E60 RID: 20064 RVA: 0x00139490 File Offset: 0x00137690
		public static TableSchema.TableColumn ChanDoanColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[15];
			}
		}

		// Token: 0x17001AA1 RID: 6817
		// (get) Token: 0x06004E61 RID: 20065 RVA: 0x001394B4 File Offset: 0x001376B4
		public static TableSchema.TableColumn MabenhChinhColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[16];
			}
		}

		// Token: 0x17001AA2 RID: 6818
		// (get) Token: 0x06004E62 RID: 20066 RVA: 0x001394D8 File Offset: 0x001376D8
		public static TableSchema.TableColumn DiaChiColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[17];
			}
		}

		// Token: 0x17001AA3 RID: 6819
		// (get) Token: 0x06004E63 RID: 20067 RVA: 0x001394FC File Offset: 0x001376FC
		public static TableSchema.TableColumn NamSinhColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[18];
			}
		}

		// Token: 0x17001AA4 RID: 6820
		// (get) Token: 0x06004E64 RID: 20068 RVA: 0x00139520 File Offset: 0x00137720
		public static TableSchema.TableColumn MatheBhytColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[19];
			}
		}

		// Token: 0x17001AA5 RID: 6821
		// (get) Token: 0x06004E65 RID: 20069 RVA: 0x00139544 File Offset: 0x00137744
		public static TableSchema.TableColumn IdDoituongKcbColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[20];
			}
		}

		// Token: 0x17001AA6 RID: 6822
		// (get) Token: 0x06004E66 RID: 20070 RVA: 0x00139568 File Offset: 0x00137768
		public static TableSchema.TableColumn MaDoituongKcbColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[21];
			}
		}

		// Token: 0x17001AA7 RID: 6823
		// (get) Token: 0x06004E67 RID: 20071 RVA: 0x0013958C File Offset: 0x0013778C
		public static TableSchema.TableColumn IdCapphatColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[22];
			}
		}

		// Token: 0x17001AA8 RID: 6824
		// (get) Token: 0x06004E68 RID: 20072 RVA: 0x001395B0 File Offset: 0x001377B0
		public static TableSchema.TableColumn IdNhanvienColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[23];
			}
		}

		// Token: 0x17001AA9 RID: 6825
		// (get) Token: 0x06004E69 RID: 20073 RVA: 0x001395D4 File Offset: 0x001377D4
		public static TableSchema.TableColumn IdKhoaChidinhColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[24];
			}
		}

		// Token: 0x17001AAA RID: 6826
		// (get) Token: 0x06004E6A RID: 20074 RVA: 0x001395F8 File Offset: 0x001377F8
		public static TableSchema.TableColumn IdPhongChidinhColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[25];
			}
		}

		// Token: 0x17001AAB RID: 6827
		// (get) Token: 0x06004E6B RID: 20075 RVA: 0x0013961C File Offset: 0x0013781C
		public static TableSchema.TableColumn IdBacsiKedonColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[26];
			}
		}

		// Token: 0x17001AAC RID: 6828
		// (get) Token: 0x06004E6C RID: 20076 RVA: 0x00139640 File Offset: 0x00137840
		public static TableSchema.TableColumn IdKhoColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[27];
			}
		}

		// Token: 0x17001AAD RID: 6829
		// (get) Token: 0x06004E6D RID: 20077 RVA: 0x00139664 File Offset: 0x00137864
		public static TableSchema.TableColumn NoitruColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[28];
			}
		}

		// Token: 0x17001AAE RID: 6830
		// (get) Token: 0x06004E6E RID: 20078 RVA: 0x00139688 File Offset: 0x00137888
		public static TableSchema.TableColumn NguoiPhatthuocColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[29];
			}
		}

		// Token: 0x17001AAF RID: 6831
		// (get) Token: 0x06004E6F RID: 20079 RVA: 0x001396AC File Offset: 0x001378AC
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[30];
			}
		}

		// Token: 0x17001AB0 RID: 6832
		// (get) Token: 0x06004E70 RID: 20080 RVA: 0x001396D0 File Offset: 0x001378D0
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[31];
			}
		}

		// Token: 0x17001AB1 RID: 6833
		// (get) Token: 0x06004E71 RID: 20081 RVA: 0x001396F4 File Offset: 0x001378F4
		public static TableSchema.TableColumn LoaiPhieuColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[32];
			}
		}

		// Token: 0x17001AB2 RID: 6834
		// (get) Token: 0x06004E72 RID: 20082 RVA: 0x00139718 File Offset: 0x00137918
		public static TableSchema.TableColumn TenLoaiphieuColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[33];
			}
		}

		// Token: 0x17001AB3 RID: 6835
		// (get) Token: 0x06004E73 RID: 20083 RVA: 0x0013973C File Offset: 0x0013793C
		public static TableSchema.TableColumn QuayThuocColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[34];
			}
		}

		// Token: 0x17001AB4 RID: 6836
		// (get) Token: 0x06004E74 RID: 20084 RVA: 0x00139760 File Offset: 0x00137960
		public static TableSchema.TableColumn KieuThuocvattuColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[35];
			}
		}

		// Token: 0x06004E75 RID: 20085 RVA: 0x00139784 File Offset: 0x00137984
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06004E76 RID: 20086 RVA: 0x0013979C File Offset: 0x0013799C
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06004E77 RID: 20087 RVA: 0x001397B4 File Offset: 0x001379B4
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06004E78 RID: 20088 RVA: 0x001397BC File Offset: 0x001379BC
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06004E79 RID: 20089 RVA: 0x001397C5 File Offset: 0x001379C5
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06004E7A RID: 20090 RVA: 0x001397CE File Offset: 0x001379CE
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06004E7B RID: 20091 RVA: 0x001397D8 File Offset: 0x001379D8
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06004E7C RID: 20092 RVA: 0x001397F0 File Offset: 0x001379F0
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06004E7D RID: 20093 RVA: 0x00139808 File Offset: 0x00137A08
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06004E7E RID: 20094 RVA: 0x00139820 File Offset: 0x00137A20
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06004E7F RID: 20095 RVA: 0x00139838 File Offset: 0x00137A38
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06004E80 RID: 20096 RVA: 0x00139850 File Offset: 0x00137A50
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06004E81 RID: 20097 RVA: 0x00139867 File Offset: 0x00137A67
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06004E82 RID: 20098 RVA: 0x0013986F File Offset: 0x00137A6F
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06004E83 RID: 20099 RVA: 0x00139877 File Offset: 0x00137A77
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06004E84 RID: 20100 RVA: 0x00139880 File Offset: 0x00137A80
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06004E85 RID: 20101 RVA: 0x00139898 File Offset: 0x00137A98
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06004E86 RID: 20102 RVA: 0x001398B0 File Offset: 0x00137AB0
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06004E87 RID: 20103 RVA: 0x001398C8 File Offset: 0x00137AC8
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06004E88 RID: 20104 RVA: 0x001398DF File Offset: 0x00137ADF
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06004E89 RID: 20105 RVA: 0x001398EC File Offset: 0x00137AEC
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06004E8A RID: 20106 RVA: 0x00139904 File Offset: 0x00137B04
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06004E8B RID: 20107 RVA: 0x0013991C File Offset: 0x00137B1C
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06004E8C RID: 20108 RVA: 0x00139934 File Offset: 0x00137B34
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06004E8D RID: 20109 RVA: 0x0013994C File Offset: 0x00137B4C
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06004E8E RID: 20110 RVA: 0x00139964 File Offset: 0x00137B64
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06004E8F RID: 20111 RVA: 0x00139970 File Offset: 0x00137B70
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06004E90 RID: 20112 RVA: 0x00139987 File Offset: 0x00137B87
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06004E91 RID: 20113 RVA: 0x00139990 File Offset: 0x00137B90
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06004E92 RID: 20114 RVA: 0x0013999C File Offset: 0x00137B9C
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06004E93 RID: 20115 RVA: 0x001399B3 File Offset: 0x00137BB3
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06004E94 RID: 20116 RVA: 0x001399BB File Offset: 0x00137BBB
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06004E95 RID: 20117 RVA: 0x001399C3 File Offset: 0x00137BC3
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06004E96 RID: 20118 RVA: 0x001399CC File Offset: 0x00137BCC
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06004E97 RID: 20119 RVA: 0x001399E3 File Offset: 0x00137BE3
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06004E98 RID: 20120 RVA: 0x001399EC File Offset: 0x00137BEC
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06004E99 RID: 20121 RVA: 0x00139A03 File Offset: 0x00137C03
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06004E9A RID: 20122 RVA: 0x00139A0C File Offset: 0x00137C0C
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06004E9B RID: 20123 RVA: 0x00139A24 File Offset: 0x00137C24
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06004E9C RID: 20124 RVA: 0x00139A3C File Offset: 0x00137C3C
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000279 RID: 633
		public struct Columns
		{
			// Token: 0x04000E4E RID: 3662
			public static string IdPhieu = "id_phieu";

			// Token: 0x04000E4F RID: 3663
			public static string IdDonthuoc = "id_donthuoc";

			// Token: 0x04000E50 RID: 3664
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x04000E51 RID: 3665
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x04000E52 RID: 3666
			public static string MaPhieu = "ma_phieu";

			// Token: 0x04000E53 RID: 3667
			public static string NgayXacnhan = "ngay_xacnhan";

			// Token: 0x04000E54 RID: 3668
			public static string NgayChot = "ngay_chot";

			// Token: 0x04000E55 RID: 3669
			public static string IdChot = "id_chot";

			// Token: 0x04000E56 RID: 3670
			public static string NgayHuychot = "ngay_huychot";

			// Token: 0x04000E57 RID: 3671
			public static string NguoiHuychot = "nguoi_huychot";

			// Token: 0x04000E58 RID: 3672
			public static string LydoHuychot = "lydo_huychot";

			// Token: 0x04000E59 RID: 3673
			public static string NgayKedon = "ngay_kedon";

			// Token: 0x04000E5A RID: 3674
			public static string TenBenhnhan = "ten_benhnhan";

			// Token: 0x04000E5B RID: 3675
			public static string TenKhongdau = "ten_khongdau";

			// Token: 0x04000E5C RID: 3676
			public static string GioiTinh = "gioi_tinh";

			// Token: 0x04000E5D RID: 3677
			public static string ChanDoan = "chan_doan";

			// Token: 0x04000E5E RID: 3678
			public static string MabenhChinh = "mabenh_chinh";

			// Token: 0x04000E5F RID: 3679
			public static string DiaChi = "dia_chi";

			// Token: 0x04000E60 RID: 3680
			public static string NamSinh = "nam_sinh";

			// Token: 0x04000E61 RID: 3681
			public static string MatheBhyt = "mathe_bhyt";

			// Token: 0x04000E62 RID: 3682
			public static string IdDoituongKcb = "id_doituong_kcb";

			// Token: 0x04000E63 RID: 3683
			public static string MaDoituongKcb = "ma_doituong_kcb";

			// Token: 0x04000E64 RID: 3684
			public static string IdCapphat = "id_capphat";

			// Token: 0x04000E65 RID: 3685
			public static string IdNhanvien = "id_nhanvien";

			// Token: 0x04000E66 RID: 3686
			public static string IdKhoaChidinh = "id_khoa_chidinh";

			// Token: 0x04000E67 RID: 3687
			public static string IdPhongChidinh = "id_phong_chidinh";

			// Token: 0x04000E68 RID: 3688
			public static string IdBacsiKedon = "id_bacsi_kedon";

			// Token: 0x04000E69 RID: 3689
			public static string IdKho = "id_kho";

			// Token: 0x04000E6A RID: 3690
			public static string Noitru = "noitru";

			// Token: 0x04000E6B RID: 3691
			public static string NguoiPhatthuoc = "nguoi_phatthuoc";

			// Token: 0x04000E6C RID: 3692
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000E6D RID: 3693
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000E6E RID: 3694
			public static string LoaiPhieu = "loai_phieu";

			// Token: 0x04000E6F RID: 3695
			public static string TenLoaiphieu = "ten_loaiphieu";

			// Token: 0x04000E70 RID: 3696
			public static string QuayThuoc = "quay_thuoc";

			// Token: 0x04000E71 RID: 3697
			public static string KieuThuocvattu = "kieu_thuocvattu";
		}
	}
}
