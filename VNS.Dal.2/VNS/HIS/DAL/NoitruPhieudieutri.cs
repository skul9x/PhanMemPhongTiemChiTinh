using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200018B RID: 395
	[Serializable]
	public class NoitruPhieudieutri : ActiveRecord<NoitruPhieudieutri>, IActiveRecord, IRecordBase
	{
		// Token: 0x06003591 RID: 13713 RVA: 0x000CC7A0 File Offset: 0x000CA9A0
		public NoitruPhieudieutri()
		{
			NoitruPhieudieutri.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06003592 RID: 13714 RVA: 0x000CC7BF File Offset: 0x000CA9BF
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06003593 RID: 13715 RVA: 0x000CC7CC File Offset: 0x000CA9CC
		public NoitruPhieudieutri(bool useDatabaseDefaults)
		{
			NoitruPhieudieutri.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06003594 RID: 13716 RVA: 0x000CC7FE File Offset: 0x000CA9FE
		public NoitruPhieudieutri(object keyID)
		{
			NoitruPhieudieutri.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06003595 RID: 13717 RVA: 0x000CC81E File Offset: 0x000CAA1E
		public NoitruPhieudieutri(string columnName, object columnValue)
		{
			NoitruPhieudieutri.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06003596 RID: 13718 RVA: 0x000CC83F File Offset: 0x000CAA3F
		protected static void SetSQLProps()
		{
			NoitruPhieudieutri.GetTableSchema();
		}

		// Token: 0x06003597 RID: 13719 RVA: 0x000CC848 File Offset: 0x000CAA48
		public static Query CreateQuery()
		{
			return new Query(NoitruPhieudieutri.Schema);
		}

		// Token: 0x170014E4 RID: 5348
		// (get) Token: 0x06003598 RID: 13720 RVA: 0x000CC864 File Offset: 0x000CAA64
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<NoitruPhieudieutri>.BaseSchema == null)
				{
					NoitruPhieudieutri.SetSQLProps();
				}
				return RecordBase<NoitruPhieudieutri>.BaseSchema;
			}
		}

		// Token: 0x06003599 RID: 13721 RVA: 0x000CC890 File Offset: 0x000CAA90
		private static void GetTableSchema()
		{
			if (!RecordBase<NoitruPhieudieutri>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("noitru_phieudieutri", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_phieudieutri";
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
				tableColumn2.ColumnName = "ma_luotkham";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 50;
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
				tableColumn4.ColumnName = "id_bacsi";
				tableColumn4.DataType = DbType.Int16;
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
				tableColumn5.ColumnName = "id_buong_giuong";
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
				tableColumn6.ColumnName = "id_buong";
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
				tableColumn7.ColumnName = "id_giuong";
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
				tableColumn8.ColumnName = "id_khoanoitru";
				tableColumn8.DataType = DbType.Int16;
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
				tableColumn9.ColumnName = "thu";
				tableColumn9.DataType = DbType.String;
				tableColumn9.MaxLength = 20;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "thongtin_theodoi";
				tableColumn10.DataType = DbType.String;
				tableColumn10.MaxLength = 1000;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "thongtin_dieutri";
				tableColumn11.DataType = DbType.String;
				tableColumn11.MaxLength = 1000;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "ngay_dieutri";
				tableColumn12.DataType = DbType.DateTime;
				tableColumn12.MaxLength = 0;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = true;
				tableColumn12.IsPrimaryKey = false;
				tableColumn12.IsForeignKey = false;
				tableColumn12.IsReadOnly = false;
				tableColumn12.DefaultSetting = "(getdate())";
				tableColumn12.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn12);
				TableSchema.TableColumn tableColumn13 = new TableSchema.TableColumn(table);
				tableColumn13.ColumnName = "gio_dieutri";
				tableColumn13.DataType = DbType.String;
				tableColumn13.MaxLength = 10;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = true;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				tableColumn13.DefaultSetting = "";
				tableColumn13.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "tthai_bosung";
				tableColumn14.DataType = DbType.Byte;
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
				tableColumn15.ColumnName = "tthai_in";
				tableColumn15.DataType = DbType.Byte;
				tableColumn15.MaxLength = 0;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = true;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				tableColumn15.DefaultSetting = "((0))";
				tableColumn15.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn15);
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "trang_thai";
				tableColumn16.DataType = DbType.Byte;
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
				tableColumn17.ColumnName = "id_goi";
				tableColumn17.DataType = DbType.Int32;
				tableColumn17.MaxLength = 0;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = true;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				tableColumn17.DefaultSetting = "";
				tableColumn17.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "trong_goi";
				tableColumn18.DataType = DbType.Byte;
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
				tableColumn19.ColumnName = "ngay_tao";
				tableColumn19.DataType = DbType.DateTime;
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
				tableColumn20.ColumnName = "nguoi_tao";
				tableColumn20.DataType = DbType.String;
				tableColumn20.MaxLength = 30;
				tableColumn20.AutoIncrement = false;
				tableColumn20.IsNullable = true;
				tableColumn20.IsPrimaryKey = false;
				tableColumn20.IsForeignKey = false;
				tableColumn20.IsReadOnly = false;
				tableColumn20.DefaultSetting = "";
				tableColumn20.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn20);
				TableSchema.TableColumn tableColumn21 = new TableSchema.TableColumn(table);
				tableColumn21.ColumnName = "ngay_sua";
				tableColumn21.DataType = DbType.DateTime;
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
				tableColumn22.ColumnName = "nguoi_sua";
				tableColumn22.DataType = DbType.String;
				tableColumn22.MaxLength = 30;
				tableColumn22.AutoIncrement = false;
				tableColumn22.IsNullable = true;
				tableColumn22.IsPrimaryKey = false;
				tableColumn22.IsForeignKey = false;
				tableColumn22.IsReadOnly = false;
				tableColumn22.DefaultSetting = "";
				tableColumn22.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn22);
				TableSchema.TableColumn tableColumn23 = new TableSchema.TableColumn(table);
				tableColumn23.ColumnName = "ip_maytao";
				tableColumn23.DataType = DbType.String;
				tableColumn23.MaxLength = 30;
				tableColumn23.AutoIncrement = false;
				tableColumn23.IsNullable = true;
				tableColumn23.IsPrimaryKey = false;
				tableColumn23.IsForeignKey = false;
				tableColumn23.IsReadOnly = false;
				tableColumn23.DefaultSetting = "";
				tableColumn23.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn23);
				TableSchema.TableColumn tableColumn24 = new TableSchema.TableColumn(table);
				tableColumn24.ColumnName = "ip_maysua";
				tableColumn24.DataType = DbType.String;
				tableColumn24.MaxLength = 30;
				tableColumn24.AutoIncrement = false;
				tableColumn24.IsNullable = true;
				tableColumn24.IsPrimaryKey = false;
				tableColumn24.IsForeignKey = false;
				tableColumn24.IsReadOnly = false;
				tableColumn24.DefaultSetting = "";
				tableColumn24.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn24);
				TableSchema.TableColumn tableColumn25 = new TableSchema.TableColumn(table);
				tableColumn25.ColumnName = "ten_maytao";
				tableColumn25.DataType = DbType.String;
				tableColumn25.MaxLength = 100;
				tableColumn25.AutoIncrement = false;
				tableColumn25.IsNullable = true;
				tableColumn25.IsPrimaryKey = false;
				tableColumn25.IsForeignKey = false;
				tableColumn25.IsReadOnly = false;
				tableColumn25.DefaultSetting = "";
				tableColumn25.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn25);
				TableSchema.TableColumn tableColumn26 = new TableSchema.TableColumn(table);
				tableColumn26.ColumnName = "ten_maysua";
				tableColumn26.DataType = DbType.String;
				tableColumn26.MaxLength = 100;
				tableColumn26.AutoIncrement = false;
				tableColumn26.IsNullable = true;
				tableColumn26.IsPrimaryKey = false;
				tableColumn26.IsForeignKey = false;
				tableColumn26.IsReadOnly = false;
				tableColumn26.DefaultSetting = "";
				tableColumn26.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn26);
				RecordBase<NoitruPhieudieutri>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("noitru_phieudieutri", table);
			}
		}

		// Token: 0x170014E5 RID: 5349
		// (get) Token: 0x0600359A RID: 13722 RVA: 0x000CD598 File Offset: 0x000CB798
		// (set) Token: 0x0600359B RID: 13723 RVA: 0x000CD5B5 File Offset: 0x000CB7B5
		[Bindable(true)]
		[XmlAttribute("IdPhieudieutri")]
		public long IdPhieudieutri
		{
			get
			{
				return base.GetColumnValue<long>(NoitruPhieudieutri.Columns.IdPhieudieutri);
			}
			set
			{
				base.SetColumnValue(NoitruPhieudieutri.Columns.IdPhieudieutri, value);
			}
		}

		// Token: 0x170014E6 RID: 5350
		// (get) Token: 0x0600359C RID: 13724 RVA: 0x000CD5CC File Offset: 0x000CB7CC
		// (set) Token: 0x0600359D RID: 13725 RVA: 0x000CD5E9 File Offset: 0x000CB7E9
		[XmlAttribute("MaLuotkham")]
		[Bindable(true)]
		public string MaLuotkham
		{
			get
			{
				return base.GetColumnValue<string>(NoitruPhieudieutri.Columns.MaLuotkham);
			}
			set
			{
				base.SetColumnValue(NoitruPhieudieutri.Columns.MaLuotkham, value);
			}
		}

		// Token: 0x170014E7 RID: 5351
		// (get) Token: 0x0600359E RID: 13726 RVA: 0x000CD5FC File Offset: 0x000CB7FC
		// (set) Token: 0x0600359F RID: 13727 RVA: 0x000CD619 File Offset: 0x000CB819
		[Bindable(true)]
		[XmlAttribute("IdBenhnhan")]
		public long? IdBenhnhan
		{
			get
			{
				return base.GetColumnValue<long?>(NoitruPhieudieutri.Columns.IdBenhnhan);
			}
			set
			{
				base.SetColumnValue(NoitruPhieudieutri.Columns.IdBenhnhan, value);
			}
		}

		// Token: 0x170014E8 RID: 5352
		// (get) Token: 0x060035A0 RID: 13728 RVA: 0x000CD630 File Offset: 0x000CB830
		// (set) Token: 0x060035A1 RID: 13729 RVA: 0x000CD64D File Offset: 0x000CB84D
		[XmlAttribute("IdBacsi")]
		[Bindable(true)]
		public short? IdBacsi
		{
			get
			{
				return base.GetColumnValue<short?>(NoitruPhieudieutri.Columns.IdBacsi);
			}
			set
			{
				base.SetColumnValue(NoitruPhieudieutri.Columns.IdBacsi, value);
			}
		}

		// Token: 0x170014E9 RID: 5353
		// (get) Token: 0x060035A2 RID: 13730 RVA: 0x000CD664 File Offset: 0x000CB864
		// (set) Token: 0x060035A3 RID: 13731 RVA: 0x000CD681 File Offset: 0x000CB881
		[Bindable(true)]
		[XmlAttribute("IdBuongGiuong")]
		public long? IdBuongGiuong
		{
			get
			{
				return base.GetColumnValue<long?>(NoitruPhieudieutri.Columns.IdBuongGiuong);
			}
			set
			{
				base.SetColumnValue(NoitruPhieudieutri.Columns.IdBuongGiuong, value);
			}
		}

		// Token: 0x170014EA RID: 5354
		// (get) Token: 0x060035A4 RID: 13732 RVA: 0x000CD698 File Offset: 0x000CB898
		// (set) Token: 0x060035A5 RID: 13733 RVA: 0x000CD6B5 File Offset: 0x000CB8B5
		[XmlAttribute("IdBuong")]
		[Bindable(true)]
		public int? IdBuong
		{
			get
			{
				return base.GetColumnValue<int?>(NoitruPhieudieutri.Columns.IdBuong);
			}
			set
			{
				base.SetColumnValue(NoitruPhieudieutri.Columns.IdBuong, value);
			}
		}

		// Token: 0x170014EB RID: 5355
		// (get) Token: 0x060035A6 RID: 13734 RVA: 0x000CD6CC File Offset: 0x000CB8CC
		// (set) Token: 0x060035A7 RID: 13735 RVA: 0x000CD6E9 File Offset: 0x000CB8E9
		[Bindable(true)]
		[XmlAttribute("IdGiuong")]
		public int? IdGiuong
		{
			get
			{
				return base.GetColumnValue<int?>(NoitruPhieudieutri.Columns.IdGiuong);
			}
			set
			{
				base.SetColumnValue(NoitruPhieudieutri.Columns.IdGiuong, value);
			}
		}

		// Token: 0x170014EC RID: 5356
		// (get) Token: 0x060035A8 RID: 13736 RVA: 0x000CD700 File Offset: 0x000CB900
		// (set) Token: 0x060035A9 RID: 13737 RVA: 0x000CD71D File Offset: 0x000CB91D
		[Bindable(true)]
		[XmlAttribute("IdKhoanoitru")]
		public short? IdKhoanoitru
		{
			get
			{
				return base.GetColumnValue<short?>(NoitruPhieudieutri.Columns.IdKhoanoitru);
			}
			set
			{
				base.SetColumnValue(NoitruPhieudieutri.Columns.IdKhoanoitru, value);
			}
		}

		// Token: 0x170014ED RID: 5357
		// (get) Token: 0x060035AA RID: 13738 RVA: 0x000CD734 File Offset: 0x000CB934
		// (set) Token: 0x060035AB RID: 13739 RVA: 0x000CD751 File Offset: 0x000CB951
		[Bindable(true)]
		[XmlAttribute("Thu")]
		public string Thu
		{
			get
			{
				return base.GetColumnValue<string>(NoitruPhieudieutri.Columns.Thu);
			}
			set
			{
				base.SetColumnValue(NoitruPhieudieutri.Columns.Thu, value);
			}
		}

		// Token: 0x170014EE RID: 5358
		// (get) Token: 0x060035AC RID: 13740 RVA: 0x000CD764 File Offset: 0x000CB964
		// (set) Token: 0x060035AD RID: 13741 RVA: 0x000CD781 File Offset: 0x000CB981
		[XmlAttribute("ThongtinTheodoi")]
		[Bindable(true)]
		public string ThongtinTheodoi
		{
			get
			{
				return base.GetColumnValue<string>(NoitruPhieudieutri.Columns.ThongtinTheodoi);
			}
			set
			{
				base.SetColumnValue(NoitruPhieudieutri.Columns.ThongtinTheodoi, value);
			}
		}

		// Token: 0x170014EF RID: 5359
		// (get) Token: 0x060035AE RID: 13742 RVA: 0x000CD794 File Offset: 0x000CB994
		// (set) Token: 0x060035AF RID: 13743 RVA: 0x000CD7B1 File Offset: 0x000CB9B1
		[Bindable(true)]
		[XmlAttribute("ThongtinDieutri")]
		public string ThongtinDieutri
		{
			get
			{
				return base.GetColumnValue<string>(NoitruPhieudieutri.Columns.ThongtinDieutri);
			}
			set
			{
				base.SetColumnValue(NoitruPhieudieutri.Columns.ThongtinDieutri, value);
			}
		}

		// Token: 0x170014F0 RID: 5360
		// (get) Token: 0x060035B0 RID: 13744 RVA: 0x000CD7C4 File Offset: 0x000CB9C4
		// (set) Token: 0x060035B1 RID: 13745 RVA: 0x000CD7E1 File Offset: 0x000CB9E1
		[Bindable(true)]
		[XmlAttribute("NgayDieutri")]
		public DateTime? NgayDieutri
		{
			get
			{
				return base.GetColumnValue<DateTime?>(NoitruPhieudieutri.Columns.NgayDieutri);
			}
			set
			{
				base.SetColumnValue(NoitruPhieudieutri.Columns.NgayDieutri, value);
			}
		}

		// Token: 0x170014F1 RID: 5361
		// (get) Token: 0x060035B2 RID: 13746 RVA: 0x000CD7F8 File Offset: 0x000CB9F8
		// (set) Token: 0x060035B3 RID: 13747 RVA: 0x000CD815 File Offset: 0x000CBA15
		[Bindable(true)]
		[XmlAttribute("GioDieutri")]
		public string GioDieutri
		{
			get
			{
				return base.GetColumnValue<string>(NoitruPhieudieutri.Columns.GioDieutri);
			}
			set
			{
				base.SetColumnValue(NoitruPhieudieutri.Columns.GioDieutri, value);
			}
		}

		// Token: 0x170014F2 RID: 5362
		// (get) Token: 0x060035B4 RID: 13748 RVA: 0x000CD828 File Offset: 0x000CBA28
		// (set) Token: 0x060035B5 RID: 13749 RVA: 0x000CD845 File Offset: 0x000CBA45
		[XmlAttribute("TthaiBosung")]
		[Bindable(true)]
		public byte? TthaiBosung
		{
			get
			{
				return base.GetColumnValue<byte?>(NoitruPhieudieutri.Columns.TthaiBosung);
			}
			set
			{
				base.SetColumnValue(NoitruPhieudieutri.Columns.TthaiBosung, value);
			}
		}

		// Token: 0x170014F3 RID: 5363
		// (get) Token: 0x060035B6 RID: 13750 RVA: 0x000CD85C File Offset: 0x000CBA5C
		// (set) Token: 0x060035B7 RID: 13751 RVA: 0x000CD879 File Offset: 0x000CBA79
		[Bindable(true)]
		[XmlAttribute("TthaiIn")]
		public byte? TthaiIn
		{
			get
			{
				return base.GetColumnValue<byte?>(NoitruPhieudieutri.Columns.TthaiIn);
			}
			set
			{
				base.SetColumnValue(NoitruPhieudieutri.Columns.TthaiIn, value);
			}
		}

		// Token: 0x170014F4 RID: 5364
		// (get) Token: 0x060035B8 RID: 13752 RVA: 0x000CD890 File Offset: 0x000CBA90
		// (set) Token: 0x060035B9 RID: 13753 RVA: 0x000CD8AD File Offset: 0x000CBAAD
		[XmlAttribute("TrangThai")]
		[Bindable(true)]
		public byte? TrangThai
		{
			get
			{
				return base.GetColumnValue<byte?>(NoitruPhieudieutri.Columns.TrangThai);
			}
			set
			{
				base.SetColumnValue(NoitruPhieudieutri.Columns.TrangThai, value);
			}
		}

		// Token: 0x170014F5 RID: 5365
		// (get) Token: 0x060035BA RID: 13754 RVA: 0x000CD8C4 File Offset: 0x000CBAC4
		// (set) Token: 0x060035BB RID: 13755 RVA: 0x000CD8E1 File Offset: 0x000CBAE1
		[XmlAttribute("IdGoi")]
		[Bindable(true)]
		public int? IdGoi
		{
			get
			{
				return base.GetColumnValue<int?>(NoitruPhieudieutri.Columns.IdGoi);
			}
			set
			{
				base.SetColumnValue(NoitruPhieudieutri.Columns.IdGoi, value);
			}
		}

		// Token: 0x170014F6 RID: 5366
		// (get) Token: 0x060035BC RID: 13756 RVA: 0x000CD8F8 File Offset: 0x000CBAF8
		// (set) Token: 0x060035BD RID: 13757 RVA: 0x000CD915 File Offset: 0x000CBB15
		[XmlAttribute("TrongGoi")]
		[Bindable(true)]
		public byte? TrongGoi
		{
			get
			{
				return base.GetColumnValue<byte?>(NoitruPhieudieutri.Columns.TrongGoi);
			}
			set
			{
				base.SetColumnValue(NoitruPhieudieutri.Columns.TrongGoi, value);
			}
		}

		// Token: 0x170014F7 RID: 5367
		// (get) Token: 0x060035BE RID: 13758 RVA: 0x000CD92C File Offset: 0x000CBB2C
		// (set) Token: 0x060035BF RID: 13759 RVA: 0x000CD949 File Offset: 0x000CBB49
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
		public DateTime? NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(NoitruPhieudieutri.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(NoitruPhieudieutri.Columns.NgayTao, value);
			}
		}

		// Token: 0x170014F8 RID: 5368
		// (get) Token: 0x060035C0 RID: 13760 RVA: 0x000CD960 File Offset: 0x000CBB60
		// (set) Token: 0x060035C1 RID: 13761 RVA: 0x000CD97D File Offset: 0x000CBB7D
		[Bindable(true)]
		[XmlAttribute("NguoiTao")]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(NoitruPhieudieutri.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(NoitruPhieudieutri.Columns.NguoiTao, value);
			}
		}

		// Token: 0x170014F9 RID: 5369
		// (get) Token: 0x060035C2 RID: 13762 RVA: 0x000CD990 File Offset: 0x000CBB90
		// (set) Token: 0x060035C3 RID: 13763 RVA: 0x000CD9AD File Offset: 0x000CBBAD
		[Bindable(true)]
		[XmlAttribute("NgaySua")]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(NoitruPhieudieutri.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(NoitruPhieudieutri.Columns.NgaySua, value);
			}
		}

		// Token: 0x170014FA RID: 5370
		// (get) Token: 0x060035C4 RID: 13764 RVA: 0x000CD9C4 File Offset: 0x000CBBC4
		// (set) Token: 0x060035C5 RID: 13765 RVA: 0x000CD9E1 File Offset: 0x000CBBE1
		[XmlAttribute("NguoiSua")]
		[Bindable(true)]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(NoitruPhieudieutri.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(NoitruPhieudieutri.Columns.NguoiSua, value);
			}
		}

		// Token: 0x170014FB RID: 5371
		// (get) Token: 0x060035C6 RID: 13766 RVA: 0x000CD9F4 File Offset: 0x000CBBF4
		// (set) Token: 0x060035C7 RID: 13767 RVA: 0x000CDA11 File Offset: 0x000CBC11
		[Bindable(true)]
		[XmlAttribute("IpMaytao")]
		public string IpMaytao
		{
			get
			{
				return base.GetColumnValue<string>(NoitruPhieudieutri.Columns.IpMaytao);
			}
			set
			{
				base.SetColumnValue(NoitruPhieudieutri.Columns.IpMaytao, value);
			}
		}

		// Token: 0x170014FC RID: 5372
		// (get) Token: 0x060035C8 RID: 13768 RVA: 0x000CDA24 File Offset: 0x000CBC24
		// (set) Token: 0x060035C9 RID: 13769 RVA: 0x000CDA41 File Offset: 0x000CBC41
		[XmlAttribute("IpMaysua")]
		[Bindable(true)]
		public string IpMaysua
		{
			get
			{
				return base.GetColumnValue<string>(NoitruPhieudieutri.Columns.IpMaysua);
			}
			set
			{
				base.SetColumnValue(NoitruPhieudieutri.Columns.IpMaysua, value);
			}
		}

		// Token: 0x170014FD RID: 5373
		// (get) Token: 0x060035CA RID: 13770 RVA: 0x000CDA54 File Offset: 0x000CBC54
		// (set) Token: 0x060035CB RID: 13771 RVA: 0x000CDA71 File Offset: 0x000CBC71
		[XmlAttribute("TenMaytao")]
		[Bindable(true)]
		public string TenMaytao
		{
			get
			{
				return base.GetColumnValue<string>(NoitruPhieudieutri.Columns.TenMaytao);
			}
			set
			{
				base.SetColumnValue(NoitruPhieudieutri.Columns.TenMaytao, value);
			}
		}

		// Token: 0x170014FE RID: 5374
		// (get) Token: 0x060035CC RID: 13772 RVA: 0x000CDA84 File Offset: 0x000CBC84
		// (set) Token: 0x060035CD RID: 13773 RVA: 0x000CDAA1 File Offset: 0x000CBCA1
		[XmlAttribute("TenMaysua")]
		[Bindable(true)]
		public string TenMaysua
		{
			get
			{
				return base.GetColumnValue<string>(NoitruPhieudieutri.Columns.TenMaysua);
			}
			set
			{
				base.SetColumnValue(NoitruPhieudieutri.Columns.TenMaysua, value);
			}
		}

		// Token: 0x060035CE RID: 13774 RVA: 0x000CDAB4 File Offset: 0x000CBCB4
		public static void Insert(string varMaLuotkham, long? varIdBenhnhan, short? varIdBacsi, long? varIdBuongGiuong, int? varIdBuong, int? varIdGiuong, short? varIdKhoanoitru, string varThu, string varThongtinTheodoi, string varThongtinDieutri, DateTime? varNgayDieutri, string varGioDieutri, byte? varTthaiBosung, byte? varTthaiIn, byte? varTrangThai, int? varIdGoi, byte? varTrongGoi, DateTime? varNgayTao, string varNguoiTao, DateTime? varNgaySua, string varNguoiSua, string varIpMaytao, string varIpMaysua, string varTenMaytao, string varTenMaysua)
		{
			NoitruPhieudieutri noitruPhieudieutri = new NoitruPhieudieutri();
			noitruPhieudieutri.MaLuotkham = varMaLuotkham;
			noitruPhieudieutri.IdBenhnhan = varIdBenhnhan;
			noitruPhieudieutri.IdBacsi = varIdBacsi;
			noitruPhieudieutri.IdBuongGiuong = varIdBuongGiuong;
			noitruPhieudieutri.IdBuong = varIdBuong;
			noitruPhieudieutri.IdGiuong = varIdGiuong;
			noitruPhieudieutri.IdKhoanoitru = varIdKhoanoitru;
			noitruPhieudieutri.Thu = varThu;
			noitruPhieudieutri.ThongtinTheodoi = varThongtinTheodoi;
			noitruPhieudieutri.ThongtinDieutri = varThongtinDieutri;
			noitruPhieudieutri.NgayDieutri = varNgayDieutri;
			noitruPhieudieutri.GioDieutri = varGioDieutri;
			noitruPhieudieutri.TthaiBosung = varTthaiBosung;
			noitruPhieudieutri.TthaiIn = varTthaiIn;
			noitruPhieudieutri.TrangThai = varTrangThai;
			noitruPhieudieutri.IdGoi = varIdGoi;
			noitruPhieudieutri.TrongGoi = varTrongGoi;
			noitruPhieudieutri.NgayTao = varNgayTao;
			noitruPhieudieutri.NguoiTao = varNguoiTao;
			noitruPhieudieutri.NgaySua = varNgaySua;
			noitruPhieudieutri.NguoiSua = varNguoiSua;
			noitruPhieudieutri.IpMaytao = varIpMaytao;
			noitruPhieudieutri.IpMaysua = varIpMaysua;
			noitruPhieudieutri.TenMaytao = varTenMaytao;
			noitruPhieudieutri.TenMaysua = varTenMaysua;
			if (HttpContext.Current != null)
			{
				noitruPhieudieutri.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				noitruPhieudieutri.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x060035CF RID: 13775 RVA: 0x000CDBE4 File Offset: 0x000CBDE4
		public static void Update(long varIdPhieudieutri, string varMaLuotkham, long? varIdBenhnhan, short? varIdBacsi, long? varIdBuongGiuong, int? varIdBuong, int? varIdGiuong, short? varIdKhoanoitru, string varThu, string varThongtinTheodoi, string varThongtinDieutri, DateTime? varNgayDieutri, string varGioDieutri, byte? varTthaiBosung, byte? varTthaiIn, byte? varTrangThai, int? varIdGoi, byte? varTrongGoi, DateTime? varNgayTao, string varNguoiTao, DateTime? varNgaySua, string varNguoiSua, string varIpMaytao, string varIpMaysua, string varTenMaytao, string varTenMaysua)
		{
			NoitruPhieudieutri noitruPhieudieutri = new NoitruPhieudieutri();
			noitruPhieudieutri.IdPhieudieutri = varIdPhieudieutri;
			noitruPhieudieutri.MaLuotkham = varMaLuotkham;
			noitruPhieudieutri.IdBenhnhan = varIdBenhnhan;
			noitruPhieudieutri.IdBacsi = varIdBacsi;
			noitruPhieudieutri.IdBuongGiuong = varIdBuongGiuong;
			noitruPhieudieutri.IdBuong = varIdBuong;
			noitruPhieudieutri.IdGiuong = varIdGiuong;
			noitruPhieudieutri.IdKhoanoitru = varIdKhoanoitru;
			noitruPhieudieutri.Thu = varThu;
			noitruPhieudieutri.ThongtinTheodoi = varThongtinTheodoi;
			noitruPhieudieutri.ThongtinDieutri = varThongtinDieutri;
			noitruPhieudieutri.NgayDieutri = varNgayDieutri;
			noitruPhieudieutri.GioDieutri = varGioDieutri;
			noitruPhieudieutri.TthaiBosung = varTthaiBosung;
			noitruPhieudieutri.TthaiIn = varTthaiIn;
			noitruPhieudieutri.TrangThai = varTrangThai;
			noitruPhieudieutri.IdGoi = varIdGoi;
			noitruPhieudieutri.TrongGoi = varTrongGoi;
			noitruPhieudieutri.NgayTao = varNgayTao;
			noitruPhieudieutri.NguoiTao = varNguoiTao;
			noitruPhieudieutri.NgaySua = varNgaySua;
			noitruPhieudieutri.NguoiSua = varNguoiSua;
			noitruPhieudieutri.IpMaytao = varIpMaytao;
			noitruPhieudieutri.IpMaysua = varIpMaysua;
			noitruPhieudieutri.TenMaytao = varTenMaytao;
			noitruPhieudieutri.TenMaysua = varTenMaysua;
			noitruPhieudieutri.IsNew = false;
			if (HttpContext.Current != null)
			{
				noitruPhieudieutri.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				noitruPhieudieutri.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x170014FF RID: 5375
		// (get) Token: 0x060035D0 RID: 13776 RVA: 0x000CDD28 File Offset: 0x000CBF28
		public static TableSchema.TableColumn IdPhieudieutriColumn
		{
			get
			{
				return NoitruPhieudieutri.Schema.Columns[0];
			}
		}

		// Token: 0x17001500 RID: 5376
		// (get) Token: 0x060035D1 RID: 13777 RVA: 0x000CDD4C File Offset: 0x000CBF4C
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return NoitruPhieudieutri.Schema.Columns[1];
			}
		}

		// Token: 0x17001501 RID: 5377
		// (get) Token: 0x060035D2 RID: 13778 RVA: 0x000CDD70 File Offset: 0x000CBF70
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return NoitruPhieudieutri.Schema.Columns[2];
			}
		}

		// Token: 0x17001502 RID: 5378
		// (get) Token: 0x060035D3 RID: 13779 RVA: 0x000CDD94 File Offset: 0x000CBF94
		public static TableSchema.TableColumn IdBacsiColumn
		{
			get
			{
				return NoitruPhieudieutri.Schema.Columns[3];
			}
		}

		// Token: 0x17001503 RID: 5379
		// (get) Token: 0x060035D4 RID: 13780 RVA: 0x000CDDB8 File Offset: 0x000CBFB8
		public static TableSchema.TableColumn IdBuongGiuongColumn
		{
			get
			{
				return NoitruPhieudieutri.Schema.Columns[4];
			}
		}

		// Token: 0x17001504 RID: 5380
		// (get) Token: 0x060035D5 RID: 13781 RVA: 0x000CDDDC File Offset: 0x000CBFDC
		public static TableSchema.TableColumn IdBuongColumn
		{
			get
			{
				return NoitruPhieudieutri.Schema.Columns[5];
			}
		}

		// Token: 0x17001505 RID: 5381
		// (get) Token: 0x060035D6 RID: 13782 RVA: 0x000CDE00 File Offset: 0x000CC000
		public static TableSchema.TableColumn IdGiuongColumn
		{
			get
			{
				return NoitruPhieudieutri.Schema.Columns[6];
			}
		}

		// Token: 0x17001506 RID: 5382
		// (get) Token: 0x060035D7 RID: 13783 RVA: 0x000CDE24 File Offset: 0x000CC024
		public static TableSchema.TableColumn IdKhoanoitruColumn
		{
			get
			{
				return NoitruPhieudieutri.Schema.Columns[7];
			}
		}

		// Token: 0x17001507 RID: 5383
		// (get) Token: 0x060035D8 RID: 13784 RVA: 0x000CDE48 File Offset: 0x000CC048
		public static TableSchema.TableColumn ThuColumn
		{
			get
			{
				return NoitruPhieudieutri.Schema.Columns[8];
			}
		}

		// Token: 0x17001508 RID: 5384
		// (get) Token: 0x060035D9 RID: 13785 RVA: 0x000CDE6C File Offset: 0x000CC06C
		public static TableSchema.TableColumn ThongtinTheodoiColumn
		{
			get
			{
				return NoitruPhieudieutri.Schema.Columns[9];
			}
		}

		// Token: 0x17001509 RID: 5385
		// (get) Token: 0x060035DA RID: 13786 RVA: 0x000CDE90 File Offset: 0x000CC090
		public static TableSchema.TableColumn ThongtinDieutriColumn
		{
			get
			{
				return NoitruPhieudieutri.Schema.Columns[10];
			}
		}

		// Token: 0x1700150A RID: 5386
		// (get) Token: 0x060035DB RID: 13787 RVA: 0x000CDEB4 File Offset: 0x000CC0B4
		public static TableSchema.TableColumn NgayDieutriColumn
		{
			get
			{
				return NoitruPhieudieutri.Schema.Columns[11];
			}
		}

		// Token: 0x1700150B RID: 5387
		// (get) Token: 0x060035DC RID: 13788 RVA: 0x000CDED8 File Offset: 0x000CC0D8
		public static TableSchema.TableColumn GioDieutriColumn
		{
			get
			{
				return NoitruPhieudieutri.Schema.Columns[12];
			}
		}

		// Token: 0x1700150C RID: 5388
		// (get) Token: 0x060035DD RID: 13789 RVA: 0x000CDEFC File Offset: 0x000CC0FC
		public static TableSchema.TableColumn TthaiBosungColumn
		{
			get
			{
				return NoitruPhieudieutri.Schema.Columns[13];
			}
		}

		// Token: 0x1700150D RID: 5389
		// (get) Token: 0x060035DE RID: 13790 RVA: 0x000CDF20 File Offset: 0x000CC120
		public static TableSchema.TableColumn TthaiInColumn
		{
			get
			{
				return NoitruPhieudieutri.Schema.Columns[14];
			}
		}

		// Token: 0x1700150E RID: 5390
		// (get) Token: 0x060035DF RID: 13791 RVA: 0x000CDF44 File Offset: 0x000CC144
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return NoitruPhieudieutri.Schema.Columns[15];
			}
		}

		// Token: 0x1700150F RID: 5391
		// (get) Token: 0x060035E0 RID: 13792 RVA: 0x000CDF68 File Offset: 0x000CC168
		public static TableSchema.TableColumn IdGoiColumn
		{
			get
			{
				return NoitruPhieudieutri.Schema.Columns[16];
			}
		}

		// Token: 0x17001510 RID: 5392
		// (get) Token: 0x060035E1 RID: 13793 RVA: 0x000CDF8C File Offset: 0x000CC18C
		public static TableSchema.TableColumn TrongGoiColumn
		{
			get
			{
				return NoitruPhieudieutri.Schema.Columns[17];
			}
		}

		// Token: 0x17001511 RID: 5393
		// (get) Token: 0x060035E2 RID: 13794 RVA: 0x000CDFB0 File Offset: 0x000CC1B0
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return NoitruPhieudieutri.Schema.Columns[18];
			}
		}

		// Token: 0x17001512 RID: 5394
		// (get) Token: 0x060035E3 RID: 13795 RVA: 0x000CDFD4 File Offset: 0x000CC1D4
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return NoitruPhieudieutri.Schema.Columns[19];
			}
		}

		// Token: 0x17001513 RID: 5395
		// (get) Token: 0x060035E4 RID: 13796 RVA: 0x000CDFF8 File Offset: 0x000CC1F8
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return NoitruPhieudieutri.Schema.Columns[20];
			}
		}

		// Token: 0x17001514 RID: 5396
		// (get) Token: 0x060035E5 RID: 13797 RVA: 0x000CE01C File Offset: 0x000CC21C
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return NoitruPhieudieutri.Schema.Columns[21];
			}
		}

		// Token: 0x17001515 RID: 5397
		// (get) Token: 0x060035E6 RID: 13798 RVA: 0x000CE040 File Offset: 0x000CC240
		public static TableSchema.TableColumn IpMaytaoColumn
		{
			get
			{
				return NoitruPhieudieutri.Schema.Columns[22];
			}
		}

		// Token: 0x17001516 RID: 5398
		// (get) Token: 0x060035E7 RID: 13799 RVA: 0x000CE064 File Offset: 0x000CC264
		public static TableSchema.TableColumn IpMaysuaColumn
		{
			get
			{
				return NoitruPhieudieutri.Schema.Columns[23];
			}
		}

		// Token: 0x17001517 RID: 5399
		// (get) Token: 0x060035E8 RID: 13800 RVA: 0x000CE088 File Offset: 0x000CC288
		public static TableSchema.TableColumn TenMaytaoColumn
		{
			get
			{
				return NoitruPhieudieutri.Schema.Columns[24];
			}
		}

		// Token: 0x17001518 RID: 5400
		// (get) Token: 0x060035E9 RID: 13801 RVA: 0x000CE0AC File Offset: 0x000CC2AC
		public static TableSchema.TableColumn TenMaysuaColumn
		{
			get
			{
				return NoitruPhieudieutri.Schema.Columns[25];
			}
		}

		// Token: 0x060035EA RID: 13802 RVA: 0x000CE0D0 File Offset: 0x000CC2D0
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060035EB RID: 13803 RVA: 0x000CE0E8 File Offset: 0x000CC2E8
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060035EC RID: 13804 RVA: 0x000CE100 File Offset: 0x000CC300
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060035ED RID: 13805 RVA: 0x000CE108 File Offset: 0x000CC308
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060035EE RID: 13806 RVA: 0x000CE111 File Offset: 0x000CC311
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060035EF RID: 13807 RVA: 0x000CE11A File Offset: 0x000CC31A
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060035F0 RID: 13808 RVA: 0x000CE124 File Offset: 0x000CC324
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060035F1 RID: 13809 RVA: 0x000CE13C File Offset: 0x000CC33C
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060035F2 RID: 13810 RVA: 0x000CE154 File Offset: 0x000CC354
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060035F3 RID: 13811 RVA: 0x000CE16C File Offset: 0x000CC36C
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060035F4 RID: 13812 RVA: 0x000CE184 File Offset: 0x000CC384
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060035F5 RID: 13813 RVA: 0x000CE19C File Offset: 0x000CC39C
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060035F6 RID: 13814 RVA: 0x000CE1B3 File Offset: 0x000CC3B3
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060035F7 RID: 13815 RVA: 0x000CE1BB File Offset: 0x000CC3BB
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060035F8 RID: 13816 RVA: 0x000CE1C3 File Offset: 0x000CC3C3
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060035F9 RID: 13817 RVA: 0x000CE1CC File Offset: 0x000CC3CC
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060035FA RID: 13818 RVA: 0x000CE1E4 File Offset: 0x000CC3E4
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060035FB RID: 13819 RVA: 0x000CE1FC File Offset: 0x000CC3FC
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060035FC RID: 13820 RVA: 0x000CE214 File Offset: 0x000CC414
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060035FD RID: 13821 RVA: 0x000CE22B File Offset: 0x000CC42B
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060035FE RID: 13822 RVA: 0x000CE238 File Offset: 0x000CC438
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060035FF RID: 13823 RVA: 0x000CE250 File Offset: 0x000CC450
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06003600 RID: 13824 RVA: 0x000CE268 File Offset: 0x000CC468
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06003601 RID: 13825 RVA: 0x000CE280 File Offset: 0x000CC480
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06003602 RID: 13826 RVA: 0x000CE298 File Offset: 0x000CC498
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06003603 RID: 13827 RVA: 0x000CE2B0 File Offset: 0x000CC4B0
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06003604 RID: 13828 RVA: 0x000CE2BC File Offset: 0x000CC4BC
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06003605 RID: 13829 RVA: 0x000CE2D3 File Offset: 0x000CC4D3
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06003606 RID: 13830 RVA: 0x000CE2DC File Offset: 0x000CC4DC
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06003607 RID: 13831 RVA: 0x000CE2E8 File Offset: 0x000CC4E8
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06003608 RID: 13832 RVA: 0x000CE2FF File Offset: 0x000CC4FF
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06003609 RID: 13833 RVA: 0x000CE307 File Offset: 0x000CC507
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x0600360A RID: 13834 RVA: 0x000CE30F File Offset: 0x000CC50F
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x0600360B RID: 13835 RVA: 0x000CE318 File Offset: 0x000CC518
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x0600360C RID: 13836 RVA: 0x000CE32F File Offset: 0x000CC52F
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x0600360D RID: 13837 RVA: 0x000CE338 File Offset: 0x000CC538
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x0600360E RID: 13838 RVA: 0x000CE34F File Offset: 0x000CC54F
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x0600360F RID: 13839 RVA: 0x000CE358 File Offset: 0x000CC558
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06003610 RID: 13840 RVA: 0x000CE370 File Offset: 0x000CC570
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06003611 RID: 13841 RVA: 0x000CE388 File Offset: 0x000CC588
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x0200018C RID: 396
		public struct Columns
		{
			// Token: 0x04000B4F RID: 2895
			public static string IdPhieudieutri = "id_phieudieutri";

			// Token: 0x04000B50 RID: 2896
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x04000B51 RID: 2897
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x04000B52 RID: 2898
			public static string IdBacsi = "id_bacsi";

			// Token: 0x04000B53 RID: 2899
			public static string IdBuongGiuong = "id_buong_giuong";

			// Token: 0x04000B54 RID: 2900
			public static string IdBuong = "id_buong";

			// Token: 0x04000B55 RID: 2901
			public static string IdGiuong = "id_giuong";

			// Token: 0x04000B56 RID: 2902
			public static string IdKhoanoitru = "id_khoanoitru";

			// Token: 0x04000B57 RID: 2903
			public static string Thu = "thu";

			// Token: 0x04000B58 RID: 2904
			public static string ThongtinTheodoi = "thongtin_theodoi";

			// Token: 0x04000B59 RID: 2905
			public static string ThongtinDieutri = "thongtin_dieutri";

			// Token: 0x04000B5A RID: 2906
			public static string NgayDieutri = "ngay_dieutri";

			// Token: 0x04000B5B RID: 2907
			public static string GioDieutri = "gio_dieutri";

			// Token: 0x04000B5C RID: 2908
			public static string TthaiBosung = "tthai_bosung";

			// Token: 0x04000B5D RID: 2909
			public static string TthaiIn = "tthai_in";

			// Token: 0x04000B5E RID: 2910
			public static string TrangThai = "trang_thai";

			// Token: 0x04000B5F RID: 2911
			public static string IdGoi = "id_goi";

			// Token: 0x04000B60 RID: 2912
			public static string TrongGoi = "trong_goi";

			// Token: 0x04000B61 RID: 2913
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000B62 RID: 2914
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000B63 RID: 2915
			public static string NgaySua = "ngay_sua";

			// Token: 0x04000B64 RID: 2916
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000B65 RID: 2917
			public static string IpMaytao = "ip_maytao";

			// Token: 0x04000B66 RID: 2918
			public static string IpMaysua = "ip_maysua";

			// Token: 0x04000B67 RID: 2919
			public static string TenMaytao = "ten_maytao";

			// Token: 0x04000B68 RID: 2920
			public static string TenMaysua = "ten_maysua";
		}
	}
}
