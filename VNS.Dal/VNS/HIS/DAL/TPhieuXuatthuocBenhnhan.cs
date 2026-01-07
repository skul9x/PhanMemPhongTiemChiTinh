using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001E4 RID: 484
	[Serializable]
	public class TPhieuXuatthuocBenhnhan : ActiveRecord<TPhieuXuatthuocBenhnhan>, IActiveRecord, IRecordBase
	{
		// Token: 0x060038E9 RID: 14569 RVA: 0x000DCE54 File Offset: 0x000DB054
		public TPhieuXuatthuocBenhnhan()
		{
			TPhieuXuatthuocBenhnhan.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060038EA RID: 14570 RVA: 0x000DCE73 File Offset: 0x000DB073
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060038EB RID: 14571 RVA: 0x000DCE80 File Offset: 0x000DB080
		public TPhieuXuatthuocBenhnhan(bool useDatabaseDefaults)
		{
			TPhieuXuatthuocBenhnhan.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060038EC RID: 14572 RVA: 0x000DCEB2 File Offset: 0x000DB0B2
		public TPhieuXuatthuocBenhnhan(object keyID)
		{
			TPhieuXuatthuocBenhnhan.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060038ED RID: 14573 RVA: 0x000DCED2 File Offset: 0x000DB0D2
		public TPhieuXuatthuocBenhnhan(string columnName, object columnValue)
		{
			TPhieuXuatthuocBenhnhan.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060038EE RID: 14574 RVA: 0x000DCEF3 File Offset: 0x000DB0F3
		protected static void SetSQLProps()
		{
			TPhieuXuatthuocBenhnhan.GetTableSchema();
		}

		// Token: 0x060038EF RID: 14575 RVA: 0x000DCEFC File Offset: 0x000DB0FC
		public static Query CreateQuery()
		{
			return new Query(TPhieuXuatthuocBenhnhan.Schema);
		}

		// Token: 0x17001272 RID: 4722
		// (get) Token: 0x060038F0 RID: 14576 RVA: 0x000DCF18 File Offset: 0x000DB118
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

		// Token: 0x060038F1 RID: 14577 RVA: 0x000DCF44 File Offset: 0x000DB144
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

		// Token: 0x17001273 RID: 4723
		// (get) Token: 0x060038F2 RID: 14578 RVA: 0x000DE134 File Offset: 0x000DC334
		// (set) Token: 0x060038F3 RID: 14579 RVA: 0x000DE151 File Offset: 0x000DC351
		[Bindable(true)]
		[XmlAttribute("IdPhieu")]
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

		// Token: 0x17001274 RID: 4724
		// (get) Token: 0x060038F4 RID: 14580 RVA: 0x000DE168 File Offset: 0x000DC368
		// (set) Token: 0x060038F5 RID: 14581 RVA: 0x000DE185 File Offset: 0x000DC385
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

		// Token: 0x17001275 RID: 4725
		// (get) Token: 0x060038F6 RID: 14582 RVA: 0x000DE19C File Offset: 0x000DC39C
		// (set) Token: 0x060038F7 RID: 14583 RVA: 0x000DE1B9 File Offset: 0x000DC3B9
		[Bindable(true)]
		[XmlAttribute("IdBenhnhan")]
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

		// Token: 0x17001276 RID: 4726
		// (get) Token: 0x060038F8 RID: 14584 RVA: 0x000DE1D0 File Offset: 0x000DC3D0
		// (set) Token: 0x060038F9 RID: 14585 RVA: 0x000DE1ED File Offset: 0x000DC3ED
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

		// Token: 0x17001277 RID: 4727
		// (get) Token: 0x060038FA RID: 14586 RVA: 0x000DE200 File Offset: 0x000DC400
		// (set) Token: 0x060038FB RID: 14587 RVA: 0x000DE21D File Offset: 0x000DC41D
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

		// Token: 0x17001278 RID: 4728
		// (get) Token: 0x060038FC RID: 14588 RVA: 0x000DE230 File Offset: 0x000DC430
		// (set) Token: 0x060038FD RID: 14589 RVA: 0x000DE24D File Offset: 0x000DC44D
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

		// Token: 0x17001279 RID: 4729
		// (get) Token: 0x060038FE RID: 14590 RVA: 0x000DE264 File Offset: 0x000DC464
		// (set) Token: 0x060038FF RID: 14591 RVA: 0x000DE281 File Offset: 0x000DC481
		[Bindable(true)]
		[XmlAttribute("NgayChot")]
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

		// Token: 0x1700127A RID: 4730
		// (get) Token: 0x06003900 RID: 14592 RVA: 0x000DE298 File Offset: 0x000DC498
		// (set) Token: 0x06003901 RID: 14593 RVA: 0x000DE2B5 File Offset: 0x000DC4B5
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

		// Token: 0x1700127B RID: 4731
		// (get) Token: 0x06003902 RID: 14594 RVA: 0x000DE2CC File Offset: 0x000DC4CC
		// (set) Token: 0x06003903 RID: 14595 RVA: 0x000DE2E9 File Offset: 0x000DC4E9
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

		// Token: 0x1700127C RID: 4732
		// (get) Token: 0x06003904 RID: 14596 RVA: 0x000DE300 File Offset: 0x000DC500
		// (set) Token: 0x06003905 RID: 14597 RVA: 0x000DE31D File Offset: 0x000DC51D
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

		// Token: 0x1700127D RID: 4733
		// (get) Token: 0x06003906 RID: 14598 RVA: 0x000DE330 File Offset: 0x000DC530
		// (set) Token: 0x06003907 RID: 14599 RVA: 0x000DE34D File Offset: 0x000DC54D
		[Bindable(true)]
		[XmlAttribute("LydoHuychot")]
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

		// Token: 0x1700127E RID: 4734
		// (get) Token: 0x06003908 RID: 14600 RVA: 0x000DE360 File Offset: 0x000DC560
		// (set) Token: 0x06003909 RID: 14601 RVA: 0x000DE37D File Offset: 0x000DC57D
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

		// Token: 0x1700127F RID: 4735
		// (get) Token: 0x0600390A RID: 14602 RVA: 0x000DE394 File Offset: 0x000DC594
		// (set) Token: 0x0600390B RID: 14603 RVA: 0x000DE3B1 File Offset: 0x000DC5B1
		[Bindable(true)]
		[XmlAttribute("TenBenhnhan")]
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

		// Token: 0x17001280 RID: 4736
		// (get) Token: 0x0600390C RID: 14604 RVA: 0x000DE3C4 File Offset: 0x000DC5C4
		// (set) Token: 0x0600390D RID: 14605 RVA: 0x000DE3E1 File Offset: 0x000DC5E1
		[XmlAttribute("TenKhongdau")]
		[Bindable(true)]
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

		// Token: 0x17001281 RID: 4737
		// (get) Token: 0x0600390E RID: 14606 RVA: 0x000DE3F4 File Offset: 0x000DC5F4
		// (set) Token: 0x0600390F RID: 14607 RVA: 0x000DE411 File Offset: 0x000DC611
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

		// Token: 0x17001282 RID: 4738
		// (get) Token: 0x06003910 RID: 14608 RVA: 0x000DE424 File Offset: 0x000DC624
		// (set) Token: 0x06003911 RID: 14609 RVA: 0x000DE441 File Offset: 0x000DC641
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

		// Token: 0x17001283 RID: 4739
		// (get) Token: 0x06003912 RID: 14610 RVA: 0x000DE454 File Offset: 0x000DC654
		// (set) Token: 0x06003913 RID: 14611 RVA: 0x000DE471 File Offset: 0x000DC671
		[Bindable(true)]
		[XmlAttribute("MabenhChinh")]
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

		// Token: 0x17001284 RID: 4740
		// (get) Token: 0x06003914 RID: 14612 RVA: 0x000DE484 File Offset: 0x000DC684
		// (set) Token: 0x06003915 RID: 14613 RVA: 0x000DE4A1 File Offset: 0x000DC6A1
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

		// Token: 0x17001285 RID: 4741
		// (get) Token: 0x06003916 RID: 14614 RVA: 0x000DE4B4 File Offset: 0x000DC6B4
		// (set) Token: 0x06003917 RID: 14615 RVA: 0x000DE4D1 File Offset: 0x000DC6D1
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

		// Token: 0x17001286 RID: 4742
		// (get) Token: 0x06003918 RID: 14616 RVA: 0x000DE4E8 File Offset: 0x000DC6E8
		// (set) Token: 0x06003919 RID: 14617 RVA: 0x000DE505 File Offset: 0x000DC705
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

		// Token: 0x17001287 RID: 4743
		// (get) Token: 0x0600391A RID: 14618 RVA: 0x000DE518 File Offset: 0x000DC718
		// (set) Token: 0x0600391B RID: 14619 RVA: 0x000DE535 File Offset: 0x000DC735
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

		// Token: 0x17001288 RID: 4744
		// (get) Token: 0x0600391C RID: 14620 RVA: 0x000DE54C File Offset: 0x000DC74C
		// (set) Token: 0x0600391D RID: 14621 RVA: 0x000DE569 File Offset: 0x000DC769
		[XmlAttribute("MaDoituongKcb")]
		[Bindable(true)]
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

		// Token: 0x17001289 RID: 4745
		// (get) Token: 0x0600391E RID: 14622 RVA: 0x000DE57C File Offset: 0x000DC77C
		// (set) Token: 0x0600391F RID: 14623 RVA: 0x000DE599 File Offset: 0x000DC799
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

		// Token: 0x1700128A RID: 4746
		// (get) Token: 0x06003920 RID: 14624 RVA: 0x000DE5B0 File Offset: 0x000DC7B0
		// (set) Token: 0x06003921 RID: 14625 RVA: 0x000DE5CD File Offset: 0x000DC7CD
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

		// Token: 0x1700128B RID: 4747
		// (get) Token: 0x06003922 RID: 14626 RVA: 0x000DE5E4 File Offset: 0x000DC7E4
		// (set) Token: 0x06003923 RID: 14627 RVA: 0x000DE601 File Offset: 0x000DC801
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

		// Token: 0x1700128C RID: 4748
		// (get) Token: 0x06003924 RID: 14628 RVA: 0x000DE618 File Offset: 0x000DC818
		// (set) Token: 0x06003925 RID: 14629 RVA: 0x000DE635 File Offset: 0x000DC835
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

		// Token: 0x1700128D RID: 4749
		// (get) Token: 0x06003926 RID: 14630 RVA: 0x000DE64C File Offset: 0x000DC84C
		// (set) Token: 0x06003927 RID: 14631 RVA: 0x000DE669 File Offset: 0x000DC869
		[XmlAttribute("IdBacsiKedon")]
		[Bindable(true)]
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

		// Token: 0x1700128E RID: 4750
		// (get) Token: 0x06003928 RID: 14632 RVA: 0x000DE680 File Offset: 0x000DC880
		// (set) Token: 0x06003929 RID: 14633 RVA: 0x000DE69D File Offset: 0x000DC89D
		[Bindable(true)]
		[XmlAttribute("IdKho")]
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

		// Token: 0x1700128F RID: 4751
		// (get) Token: 0x0600392A RID: 14634 RVA: 0x000DE6B4 File Offset: 0x000DC8B4
		// (set) Token: 0x0600392B RID: 14635 RVA: 0x000DE6D1 File Offset: 0x000DC8D1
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

		// Token: 0x17001290 RID: 4752
		// (get) Token: 0x0600392C RID: 14636 RVA: 0x000DE6E8 File Offset: 0x000DC8E8
		// (set) Token: 0x0600392D RID: 14637 RVA: 0x000DE705 File Offset: 0x000DC905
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

		// Token: 0x17001291 RID: 4753
		// (get) Token: 0x0600392E RID: 14638 RVA: 0x000DE718 File Offset: 0x000DC918
		// (set) Token: 0x0600392F RID: 14639 RVA: 0x000DE735 File Offset: 0x000DC935
		[Bindable(true)]
		[XmlAttribute("NguoiTao")]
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

		// Token: 0x17001292 RID: 4754
		// (get) Token: 0x06003930 RID: 14640 RVA: 0x000DE748 File Offset: 0x000DC948
		// (set) Token: 0x06003931 RID: 14641 RVA: 0x000DE765 File Offset: 0x000DC965
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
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

		// Token: 0x17001293 RID: 4755
		// (get) Token: 0x06003932 RID: 14642 RVA: 0x000DE77C File Offset: 0x000DC97C
		// (set) Token: 0x06003933 RID: 14643 RVA: 0x000DE799 File Offset: 0x000DC999
		[Bindable(true)]
		[XmlAttribute("LoaiPhieu")]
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

		// Token: 0x17001294 RID: 4756
		// (get) Token: 0x06003934 RID: 14644 RVA: 0x000DE7B0 File Offset: 0x000DC9B0
		// (set) Token: 0x06003935 RID: 14645 RVA: 0x000DE7CD File Offset: 0x000DC9CD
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

		// Token: 0x17001295 RID: 4757
		// (get) Token: 0x06003936 RID: 14646 RVA: 0x000DE7E0 File Offset: 0x000DC9E0
		// (set) Token: 0x06003937 RID: 14647 RVA: 0x000DE7FD File Offset: 0x000DC9FD
		[XmlAttribute("QuayThuoc")]
		[Bindable(true)]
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

		// Token: 0x17001296 RID: 4758
		// (get) Token: 0x06003938 RID: 14648 RVA: 0x000DE814 File Offset: 0x000DCA14
		// (set) Token: 0x06003939 RID: 14649 RVA: 0x000DE831 File Offset: 0x000DCA31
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

		// Token: 0x0600393A RID: 14650 RVA: 0x000DE844 File Offset: 0x000DCA44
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

		// Token: 0x0600393B RID: 14651 RVA: 0x000DE9D0 File Offset: 0x000DCBD0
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

		// Token: 0x17001297 RID: 4759
		// (get) Token: 0x0600393C RID: 14652 RVA: 0x000DEB6C File Offset: 0x000DCD6C
		public static TableSchema.TableColumn IdPhieuColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[0];
			}
		}

		// Token: 0x17001298 RID: 4760
		// (get) Token: 0x0600393D RID: 14653 RVA: 0x000DEB90 File Offset: 0x000DCD90
		public static TableSchema.TableColumn IdDonthuocColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[1];
			}
		}

		// Token: 0x17001299 RID: 4761
		// (get) Token: 0x0600393E RID: 14654 RVA: 0x000DEBB4 File Offset: 0x000DCDB4
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[2];
			}
		}

		// Token: 0x1700129A RID: 4762
		// (get) Token: 0x0600393F RID: 14655 RVA: 0x000DEBD8 File Offset: 0x000DCDD8
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[3];
			}
		}

		// Token: 0x1700129B RID: 4763
		// (get) Token: 0x06003940 RID: 14656 RVA: 0x000DEBFC File Offset: 0x000DCDFC
		public static TableSchema.TableColumn MaPhieuColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[4];
			}
		}

		// Token: 0x1700129C RID: 4764
		// (get) Token: 0x06003941 RID: 14657 RVA: 0x000DEC20 File Offset: 0x000DCE20
		public static TableSchema.TableColumn NgayXacnhanColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[5];
			}
		}

		// Token: 0x1700129D RID: 4765
		// (get) Token: 0x06003942 RID: 14658 RVA: 0x000DEC44 File Offset: 0x000DCE44
		public static TableSchema.TableColumn NgayChotColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[6];
			}
		}

		// Token: 0x1700129E RID: 4766
		// (get) Token: 0x06003943 RID: 14659 RVA: 0x000DEC68 File Offset: 0x000DCE68
		public static TableSchema.TableColumn IdChotColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[7];
			}
		}

		// Token: 0x1700129F RID: 4767
		// (get) Token: 0x06003944 RID: 14660 RVA: 0x000DEC8C File Offset: 0x000DCE8C
		public static TableSchema.TableColumn NgayHuychotColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[8];
			}
		}

		// Token: 0x170012A0 RID: 4768
		// (get) Token: 0x06003945 RID: 14661 RVA: 0x000DECB0 File Offset: 0x000DCEB0
		public static TableSchema.TableColumn NguoiHuychotColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[9];
			}
		}

		// Token: 0x170012A1 RID: 4769
		// (get) Token: 0x06003946 RID: 14662 RVA: 0x000DECD4 File Offset: 0x000DCED4
		public static TableSchema.TableColumn LydoHuychotColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[10];
			}
		}

		// Token: 0x170012A2 RID: 4770
		// (get) Token: 0x06003947 RID: 14663 RVA: 0x000DECF8 File Offset: 0x000DCEF8
		public static TableSchema.TableColumn NgayKedonColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[11];
			}
		}

		// Token: 0x170012A3 RID: 4771
		// (get) Token: 0x06003948 RID: 14664 RVA: 0x000DED1C File Offset: 0x000DCF1C
		public static TableSchema.TableColumn TenBenhnhanColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[12];
			}
		}

		// Token: 0x170012A4 RID: 4772
		// (get) Token: 0x06003949 RID: 14665 RVA: 0x000DED40 File Offset: 0x000DCF40
		public static TableSchema.TableColumn TenKhongdauColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[13];
			}
		}

		// Token: 0x170012A5 RID: 4773
		// (get) Token: 0x0600394A RID: 14666 RVA: 0x000DED64 File Offset: 0x000DCF64
		public static TableSchema.TableColumn GioiTinhColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[14];
			}
		}

		// Token: 0x170012A6 RID: 4774
		// (get) Token: 0x0600394B RID: 14667 RVA: 0x000DED88 File Offset: 0x000DCF88
		public static TableSchema.TableColumn ChanDoanColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[15];
			}
		}

		// Token: 0x170012A7 RID: 4775
		// (get) Token: 0x0600394C RID: 14668 RVA: 0x000DEDAC File Offset: 0x000DCFAC
		public static TableSchema.TableColumn MabenhChinhColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[16];
			}
		}

		// Token: 0x170012A8 RID: 4776
		// (get) Token: 0x0600394D RID: 14669 RVA: 0x000DEDD0 File Offset: 0x000DCFD0
		public static TableSchema.TableColumn DiaChiColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[17];
			}
		}

		// Token: 0x170012A9 RID: 4777
		// (get) Token: 0x0600394E RID: 14670 RVA: 0x000DEDF4 File Offset: 0x000DCFF4
		public static TableSchema.TableColumn NamSinhColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[18];
			}
		}

		// Token: 0x170012AA RID: 4778
		// (get) Token: 0x0600394F RID: 14671 RVA: 0x000DEE18 File Offset: 0x000DD018
		public static TableSchema.TableColumn MatheBhytColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[19];
			}
		}

		// Token: 0x170012AB RID: 4779
		// (get) Token: 0x06003950 RID: 14672 RVA: 0x000DEE3C File Offset: 0x000DD03C
		public static TableSchema.TableColumn IdDoituongKcbColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[20];
			}
		}

		// Token: 0x170012AC RID: 4780
		// (get) Token: 0x06003951 RID: 14673 RVA: 0x000DEE60 File Offset: 0x000DD060
		public static TableSchema.TableColumn MaDoituongKcbColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[21];
			}
		}

		// Token: 0x170012AD RID: 4781
		// (get) Token: 0x06003952 RID: 14674 RVA: 0x000DEE84 File Offset: 0x000DD084
		public static TableSchema.TableColumn IdCapphatColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[22];
			}
		}

		// Token: 0x170012AE RID: 4782
		// (get) Token: 0x06003953 RID: 14675 RVA: 0x000DEEA8 File Offset: 0x000DD0A8
		public static TableSchema.TableColumn IdNhanvienColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[23];
			}
		}

		// Token: 0x170012AF RID: 4783
		// (get) Token: 0x06003954 RID: 14676 RVA: 0x000DEECC File Offset: 0x000DD0CC
		public static TableSchema.TableColumn IdKhoaChidinhColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[24];
			}
		}

		// Token: 0x170012B0 RID: 4784
		// (get) Token: 0x06003955 RID: 14677 RVA: 0x000DEEF0 File Offset: 0x000DD0F0
		public static TableSchema.TableColumn IdPhongChidinhColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[25];
			}
		}

		// Token: 0x170012B1 RID: 4785
		// (get) Token: 0x06003956 RID: 14678 RVA: 0x000DEF14 File Offset: 0x000DD114
		public static TableSchema.TableColumn IdBacsiKedonColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[26];
			}
		}

		// Token: 0x170012B2 RID: 4786
		// (get) Token: 0x06003957 RID: 14679 RVA: 0x000DEF38 File Offset: 0x000DD138
		public static TableSchema.TableColumn IdKhoColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[27];
			}
		}

		// Token: 0x170012B3 RID: 4787
		// (get) Token: 0x06003958 RID: 14680 RVA: 0x000DEF5C File Offset: 0x000DD15C
		public static TableSchema.TableColumn NoitruColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[28];
			}
		}

		// Token: 0x170012B4 RID: 4788
		// (get) Token: 0x06003959 RID: 14681 RVA: 0x000DEF80 File Offset: 0x000DD180
		public static TableSchema.TableColumn NguoiPhatthuocColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[29];
			}
		}

		// Token: 0x170012B5 RID: 4789
		// (get) Token: 0x0600395A RID: 14682 RVA: 0x000DEFA4 File Offset: 0x000DD1A4
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[30];
			}
		}

		// Token: 0x170012B6 RID: 4790
		// (get) Token: 0x0600395B RID: 14683 RVA: 0x000DEFC8 File Offset: 0x000DD1C8
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[31];
			}
		}

		// Token: 0x170012B7 RID: 4791
		// (get) Token: 0x0600395C RID: 14684 RVA: 0x000DEFEC File Offset: 0x000DD1EC
		public static TableSchema.TableColumn LoaiPhieuColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[32];
			}
		}

		// Token: 0x170012B8 RID: 4792
		// (get) Token: 0x0600395D RID: 14685 RVA: 0x000DF010 File Offset: 0x000DD210
		public static TableSchema.TableColumn TenLoaiphieuColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[33];
			}
		}

		// Token: 0x170012B9 RID: 4793
		// (get) Token: 0x0600395E RID: 14686 RVA: 0x000DF034 File Offset: 0x000DD234
		public static TableSchema.TableColumn QuayThuocColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[34];
			}
		}

		// Token: 0x170012BA RID: 4794
		// (get) Token: 0x0600395F RID: 14687 RVA: 0x000DF058 File Offset: 0x000DD258
		public static TableSchema.TableColumn KieuThuocvattuColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhan.Schema.Columns[35];
			}
		}

		// Token: 0x06003960 RID: 14688 RVA: 0x000DF07C File Offset: 0x000DD27C
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06003961 RID: 14689 RVA: 0x000DF094 File Offset: 0x000DD294
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06003962 RID: 14690 RVA: 0x000DF0AC File Offset: 0x000DD2AC
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06003963 RID: 14691 RVA: 0x000DF0B4 File Offset: 0x000DD2B4
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003964 RID: 14692 RVA: 0x000DF0BD File Offset: 0x000DD2BD
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003965 RID: 14693 RVA: 0x000DF0C6 File Offset: 0x000DD2C6
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003966 RID: 14694 RVA: 0x000DF0D0 File Offset: 0x000DD2D0
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06003967 RID: 14695 RVA: 0x000DF0E8 File Offset: 0x000DD2E8
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06003968 RID: 14696 RVA: 0x000DF100 File Offset: 0x000DD300
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06003969 RID: 14697 RVA: 0x000DF118 File Offset: 0x000DD318
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x0600396A RID: 14698 RVA: 0x000DF130 File Offset: 0x000DD330
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x0600396B RID: 14699 RVA: 0x000DF148 File Offset: 0x000DD348
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x0600396C RID: 14700 RVA: 0x000DF15F File Offset: 0x000DD35F
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x0600396D RID: 14701 RVA: 0x000DF167 File Offset: 0x000DD367
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x0600396E RID: 14702 RVA: 0x000DF16F File Offset: 0x000DD36F
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x0600396F RID: 14703 RVA: 0x000DF178 File Offset: 0x000DD378
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06003970 RID: 14704 RVA: 0x000DF190 File Offset: 0x000DD390
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06003971 RID: 14705 RVA: 0x000DF1A8 File Offset: 0x000DD3A8
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06003972 RID: 14706 RVA: 0x000DF1C0 File Offset: 0x000DD3C0
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06003973 RID: 14707 RVA: 0x000DF1D7 File Offset: 0x000DD3D7
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06003974 RID: 14708 RVA: 0x000DF1E4 File Offset: 0x000DD3E4
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06003975 RID: 14709 RVA: 0x000DF1FC File Offset: 0x000DD3FC
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06003976 RID: 14710 RVA: 0x000DF214 File Offset: 0x000DD414
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06003977 RID: 14711 RVA: 0x000DF22C File Offset: 0x000DD42C
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06003978 RID: 14712 RVA: 0x000DF244 File Offset: 0x000DD444
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06003979 RID: 14713 RVA: 0x000DF25C File Offset: 0x000DD45C
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x0600397A RID: 14714 RVA: 0x000DF268 File Offset: 0x000DD468
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x0600397B RID: 14715 RVA: 0x000DF27F File Offset: 0x000DD47F
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x0600397C RID: 14716 RVA: 0x000DF288 File Offset: 0x000DD488
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x0600397D RID: 14717 RVA: 0x000DF294 File Offset: 0x000DD494
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x0600397E RID: 14718 RVA: 0x000DF2AB File Offset: 0x000DD4AB
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x0600397F RID: 14719 RVA: 0x000DF2B3 File Offset: 0x000DD4B3
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06003980 RID: 14720 RVA: 0x000DF2BB File Offset: 0x000DD4BB
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06003981 RID: 14721 RVA: 0x000DF2C4 File Offset: 0x000DD4C4
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06003982 RID: 14722 RVA: 0x000DF2DB File Offset: 0x000DD4DB
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06003983 RID: 14723 RVA: 0x000DF2E4 File Offset: 0x000DD4E4
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06003984 RID: 14724 RVA: 0x000DF2FB File Offset: 0x000DD4FB
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06003985 RID: 14725 RVA: 0x000DF304 File Offset: 0x000DD504
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06003986 RID: 14726 RVA: 0x000DF31C File Offset: 0x000DD51C
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06003987 RID: 14727 RVA: 0x000DF334 File Offset: 0x000DD534
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020001E5 RID: 485
		public struct Columns
		{
			// Token: 0x04000A10 RID: 2576
			public static string IdPhieu = "id_phieu";

			// Token: 0x04000A11 RID: 2577
			public static string IdDonthuoc = "id_donthuoc";

			// Token: 0x04000A12 RID: 2578
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x04000A13 RID: 2579
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x04000A14 RID: 2580
			public static string MaPhieu = "ma_phieu";

			// Token: 0x04000A15 RID: 2581
			public static string NgayXacnhan = "ngay_xacnhan";

			// Token: 0x04000A16 RID: 2582
			public static string NgayChot = "ngay_chot";

			// Token: 0x04000A17 RID: 2583
			public static string IdChot = "id_chot";

			// Token: 0x04000A18 RID: 2584
			public static string NgayHuychot = "ngay_huychot";

			// Token: 0x04000A19 RID: 2585
			public static string NguoiHuychot = "nguoi_huychot";

			// Token: 0x04000A1A RID: 2586
			public static string LydoHuychot = "lydo_huychot";

			// Token: 0x04000A1B RID: 2587
			public static string NgayKedon = "ngay_kedon";

			// Token: 0x04000A1C RID: 2588
			public static string TenBenhnhan = "ten_benhnhan";

			// Token: 0x04000A1D RID: 2589
			public static string TenKhongdau = "ten_khongdau";

			// Token: 0x04000A1E RID: 2590
			public static string GioiTinh = "gioi_tinh";

			// Token: 0x04000A1F RID: 2591
			public static string ChanDoan = "chan_doan";

			// Token: 0x04000A20 RID: 2592
			public static string MabenhChinh = "mabenh_chinh";

			// Token: 0x04000A21 RID: 2593
			public static string DiaChi = "dia_chi";

			// Token: 0x04000A22 RID: 2594
			public static string NamSinh = "nam_sinh";

			// Token: 0x04000A23 RID: 2595
			public static string MatheBhyt = "mathe_bhyt";

			// Token: 0x04000A24 RID: 2596
			public static string IdDoituongKcb = "id_doituong_kcb";

			// Token: 0x04000A25 RID: 2597
			public static string MaDoituongKcb = "ma_doituong_kcb";

			// Token: 0x04000A26 RID: 2598
			public static string IdCapphat = "id_capphat";

			// Token: 0x04000A27 RID: 2599
			public static string IdNhanvien = "id_nhanvien";

			// Token: 0x04000A28 RID: 2600
			public static string IdKhoaChidinh = "id_khoa_chidinh";

			// Token: 0x04000A29 RID: 2601
			public static string IdPhongChidinh = "id_phong_chidinh";

			// Token: 0x04000A2A RID: 2602
			public static string IdBacsiKedon = "id_bacsi_kedon";

			// Token: 0x04000A2B RID: 2603
			public static string IdKho = "id_kho";

			// Token: 0x04000A2C RID: 2604
			public static string Noitru = "noitru";

			// Token: 0x04000A2D RID: 2605
			public static string NguoiPhatthuoc = "nguoi_phatthuoc";

			// Token: 0x04000A2E RID: 2606
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000A2F RID: 2607
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000A30 RID: 2608
			public static string LoaiPhieu = "loai_phieu";

			// Token: 0x04000A31 RID: 2609
			public static string TenLoaiphieu = "ten_loaiphieu";

			// Token: 0x04000A32 RID: 2610
			public static string QuayThuoc = "quay_thuoc";

			// Token: 0x04000A33 RID: 2611
			public static string KieuThuocvattu = "kieu_thuocvattu";
		}
	}
}
