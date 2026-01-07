using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000103 RID: 259
	[Serializable]
	public class NoitruPhieudieutri : ActiveRecord<NoitruPhieudieutri>, IActiveRecord, IRecordBase
	{
		// Token: 0x06002206 RID: 8710 RVA: 0x000819EC File Offset: 0x0007FBEC
		public NoitruPhieudieutri()
		{
			NoitruPhieudieutri.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06002207 RID: 8711 RVA: 0x00081A0B File Offset: 0x0007FC0B
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06002208 RID: 8712 RVA: 0x00081A18 File Offset: 0x0007FC18
		public NoitruPhieudieutri(bool useDatabaseDefaults)
		{
			NoitruPhieudieutri.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06002209 RID: 8713 RVA: 0x00081A4A File Offset: 0x0007FC4A
		public NoitruPhieudieutri(object keyID)
		{
			NoitruPhieudieutri.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x0600220A RID: 8714 RVA: 0x00081A6A File Offset: 0x0007FC6A
		public NoitruPhieudieutri(string columnName, object columnValue)
		{
			NoitruPhieudieutri.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x0600220B RID: 8715 RVA: 0x00081A8B File Offset: 0x0007FC8B
		protected static void SetSQLProps()
		{
			NoitruPhieudieutri.GetTableSchema();
		}

		// Token: 0x0600220C RID: 8716 RVA: 0x00081A94 File Offset: 0x0007FC94
		public static Query CreateQuery()
		{
			return new Query(NoitruPhieudieutri.Schema);
		}

		// Token: 0x17000D1E RID: 3358
		// (get) Token: 0x0600220D RID: 8717 RVA: 0x00081AB0 File Offset: 0x0007FCB0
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

		// Token: 0x0600220E RID: 8718 RVA: 0x00081ADC File Offset: 0x0007FCDC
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

		// Token: 0x17000D1F RID: 3359
		// (get) Token: 0x0600220F RID: 8719 RVA: 0x000827E4 File Offset: 0x000809E4
		// (set) Token: 0x06002210 RID: 8720 RVA: 0x00082801 File Offset: 0x00080A01
		[XmlAttribute("IdPhieudieutri")]
		[Bindable(true)]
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

		// Token: 0x17000D20 RID: 3360
		// (get) Token: 0x06002211 RID: 8721 RVA: 0x00082818 File Offset: 0x00080A18
		// (set) Token: 0x06002212 RID: 8722 RVA: 0x00082835 File Offset: 0x00080A35
		[Bindable(true)]
		[XmlAttribute("MaLuotkham")]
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

		// Token: 0x17000D21 RID: 3361
		// (get) Token: 0x06002213 RID: 8723 RVA: 0x00082848 File Offset: 0x00080A48
		// (set) Token: 0x06002214 RID: 8724 RVA: 0x00082865 File Offset: 0x00080A65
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

		// Token: 0x17000D22 RID: 3362
		// (get) Token: 0x06002215 RID: 8725 RVA: 0x0008287C File Offset: 0x00080A7C
		// (set) Token: 0x06002216 RID: 8726 RVA: 0x00082899 File Offset: 0x00080A99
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

		// Token: 0x17000D23 RID: 3363
		// (get) Token: 0x06002217 RID: 8727 RVA: 0x000828B0 File Offset: 0x00080AB0
		// (set) Token: 0x06002218 RID: 8728 RVA: 0x000828CD File Offset: 0x00080ACD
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

		// Token: 0x17000D24 RID: 3364
		// (get) Token: 0x06002219 RID: 8729 RVA: 0x000828E4 File Offset: 0x00080AE4
		// (set) Token: 0x0600221A RID: 8730 RVA: 0x00082901 File Offset: 0x00080B01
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

		// Token: 0x17000D25 RID: 3365
		// (get) Token: 0x0600221B RID: 8731 RVA: 0x00082918 File Offset: 0x00080B18
		// (set) Token: 0x0600221C RID: 8732 RVA: 0x00082935 File Offset: 0x00080B35
		[XmlAttribute("IdGiuong")]
		[Bindable(true)]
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

		// Token: 0x17000D26 RID: 3366
		// (get) Token: 0x0600221D RID: 8733 RVA: 0x0008294C File Offset: 0x00080B4C
		// (set) Token: 0x0600221E RID: 8734 RVA: 0x00082969 File Offset: 0x00080B69
		[XmlAttribute("IdKhoanoitru")]
		[Bindable(true)]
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

		// Token: 0x17000D27 RID: 3367
		// (get) Token: 0x0600221F RID: 8735 RVA: 0x00082980 File Offset: 0x00080B80
		// (set) Token: 0x06002220 RID: 8736 RVA: 0x0008299D File Offset: 0x00080B9D
		[XmlAttribute("Thu")]
		[Bindable(true)]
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

		// Token: 0x17000D28 RID: 3368
		// (get) Token: 0x06002221 RID: 8737 RVA: 0x000829B0 File Offset: 0x00080BB0
		// (set) Token: 0x06002222 RID: 8738 RVA: 0x000829CD File Offset: 0x00080BCD
		[Bindable(true)]
		[XmlAttribute("ThongtinTheodoi")]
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

		// Token: 0x17000D29 RID: 3369
		// (get) Token: 0x06002223 RID: 8739 RVA: 0x000829E0 File Offset: 0x00080BE0
		// (set) Token: 0x06002224 RID: 8740 RVA: 0x000829FD File Offset: 0x00080BFD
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

		// Token: 0x17000D2A RID: 3370
		// (get) Token: 0x06002225 RID: 8741 RVA: 0x00082A10 File Offset: 0x00080C10
		// (set) Token: 0x06002226 RID: 8742 RVA: 0x00082A2D File Offset: 0x00080C2D
		[XmlAttribute("NgayDieutri")]
		[Bindable(true)]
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

		// Token: 0x17000D2B RID: 3371
		// (get) Token: 0x06002227 RID: 8743 RVA: 0x00082A44 File Offset: 0x00080C44
		// (set) Token: 0x06002228 RID: 8744 RVA: 0x00082A61 File Offset: 0x00080C61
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

		// Token: 0x17000D2C RID: 3372
		// (get) Token: 0x06002229 RID: 8745 RVA: 0x00082A74 File Offset: 0x00080C74
		// (set) Token: 0x0600222A RID: 8746 RVA: 0x00082A91 File Offset: 0x00080C91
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

		// Token: 0x17000D2D RID: 3373
		// (get) Token: 0x0600222B RID: 8747 RVA: 0x00082AA8 File Offset: 0x00080CA8
		// (set) Token: 0x0600222C RID: 8748 RVA: 0x00082AC5 File Offset: 0x00080CC5
		[XmlAttribute("TthaiIn")]
		[Bindable(true)]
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

		// Token: 0x17000D2E RID: 3374
		// (get) Token: 0x0600222D RID: 8749 RVA: 0x00082ADC File Offset: 0x00080CDC
		// (set) Token: 0x0600222E RID: 8750 RVA: 0x00082AF9 File Offset: 0x00080CF9
		[Bindable(true)]
		[XmlAttribute("TrangThai")]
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

		// Token: 0x17000D2F RID: 3375
		// (get) Token: 0x0600222F RID: 8751 RVA: 0x00082B10 File Offset: 0x00080D10
		// (set) Token: 0x06002230 RID: 8752 RVA: 0x00082B2D File Offset: 0x00080D2D
		[Bindable(true)]
		[XmlAttribute("IdGoi")]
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

		// Token: 0x17000D30 RID: 3376
		// (get) Token: 0x06002231 RID: 8753 RVA: 0x00082B44 File Offset: 0x00080D44
		// (set) Token: 0x06002232 RID: 8754 RVA: 0x00082B61 File Offset: 0x00080D61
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

		// Token: 0x17000D31 RID: 3377
		// (get) Token: 0x06002233 RID: 8755 RVA: 0x00082B78 File Offset: 0x00080D78
		// (set) Token: 0x06002234 RID: 8756 RVA: 0x00082B95 File Offset: 0x00080D95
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

		// Token: 0x17000D32 RID: 3378
		// (get) Token: 0x06002235 RID: 8757 RVA: 0x00082BAC File Offset: 0x00080DAC
		// (set) Token: 0x06002236 RID: 8758 RVA: 0x00082BC9 File Offset: 0x00080DC9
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

		// Token: 0x17000D33 RID: 3379
		// (get) Token: 0x06002237 RID: 8759 RVA: 0x00082BDC File Offset: 0x00080DDC
		// (set) Token: 0x06002238 RID: 8760 RVA: 0x00082BF9 File Offset: 0x00080DF9
		[XmlAttribute("NgaySua")]
		[Bindable(true)]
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

		// Token: 0x17000D34 RID: 3380
		// (get) Token: 0x06002239 RID: 8761 RVA: 0x00082C10 File Offset: 0x00080E10
		// (set) Token: 0x0600223A RID: 8762 RVA: 0x00082C2D File Offset: 0x00080E2D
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

		// Token: 0x17000D35 RID: 3381
		// (get) Token: 0x0600223B RID: 8763 RVA: 0x00082C40 File Offset: 0x00080E40
		// (set) Token: 0x0600223C RID: 8764 RVA: 0x00082C5D File Offset: 0x00080E5D
		[XmlAttribute("IpMaytao")]
		[Bindable(true)]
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

		// Token: 0x17000D36 RID: 3382
		// (get) Token: 0x0600223D RID: 8765 RVA: 0x00082C70 File Offset: 0x00080E70
		// (set) Token: 0x0600223E RID: 8766 RVA: 0x00082C8D File Offset: 0x00080E8D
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

		// Token: 0x17000D37 RID: 3383
		// (get) Token: 0x0600223F RID: 8767 RVA: 0x00082CA0 File Offset: 0x00080EA0
		// (set) Token: 0x06002240 RID: 8768 RVA: 0x00082CBD File Offset: 0x00080EBD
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

		// Token: 0x17000D38 RID: 3384
		// (get) Token: 0x06002241 RID: 8769 RVA: 0x00082CD0 File Offset: 0x00080ED0
		// (set) Token: 0x06002242 RID: 8770 RVA: 0x00082CED File Offset: 0x00080EED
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

		// Token: 0x06002243 RID: 8771 RVA: 0x00082D00 File Offset: 0x00080F00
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

		// Token: 0x06002244 RID: 8772 RVA: 0x00082E30 File Offset: 0x00081030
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

		// Token: 0x17000D39 RID: 3385
		// (get) Token: 0x06002245 RID: 8773 RVA: 0x00082F74 File Offset: 0x00081174
		public static TableSchema.TableColumn IdPhieudieutriColumn
		{
			get
			{
				return NoitruPhieudieutri.Schema.Columns[0];
			}
		}

		// Token: 0x17000D3A RID: 3386
		// (get) Token: 0x06002246 RID: 8774 RVA: 0x00082F98 File Offset: 0x00081198
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return NoitruPhieudieutri.Schema.Columns[1];
			}
		}

		// Token: 0x17000D3B RID: 3387
		// (get) Token: 0x06002247 RID: 8775 RVA: 0x00082FBC File Offset: 0x000811BC
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return NoitruPhieudieutri.Schema.Columns[2];
			}
		}

		// Token: 0x17000D3C RID: 3388
		// (get) Token: 0x06002248 RID: 8776 RVA: 0x00082FE0 File Offset: 0x000811E0
		public static TableSchema.TableColumn IdBacsiColumn
		{
			get
			{
				return NoitruPhieudieutri.Schema.Columns[3];
			}
		}

		// Token: 0x17000D3D RID: 3389
		// (get) Token: 0x06002249 RID: 8777 RVA: 0x00083004 File Offset: 0x00081204
		public static TableSchema.TableColumn IdBuongGiuongColumn
		{
			get
			{
				return NoitruPhieudieutri.Schema.Columns[4];
			}
		}

		// Token: 0x17000D3E RID: 3390
		// (get) Token: 0x0600224A RID: 8778 RVA: 0x00083028 File Offset: 0x00081228
		public static TableSchema.TableColumn IdBuongColumn
		{
			get
			{
				return NoitruPhieudieutri.Schema.Columns[5];
			}
		}

		// Token: 0x17000D3F RID: 3391
		// (get) Token: 0x0600224B RID: 8779 RVA: 0x0008304C File Offset: 0x0008124C
		public static TableSchema.TableColumn IdGiuongColumn
		{
			get
			{
				return NoitruPhieudieutri.Schema.Columns[6];
			}
		}

		// Token: 0x17000D40 RID: 3392
		// (get) Token: 0x0600224C RID: 8780 RVA: 0x00083070 File Offset: 0x00081270
		public static TableSchema.TableColumn IdKhoanoitruColumn
		{
			get
			{
				return NoitruPhieudieutri.Schema.Columns[7];
			}
		}

		// Token: 0x17000D41 RID: 3393
		// (get) Token: 0x0600224D RID: 8781 RVA: 0x00083094 File Offset: 0x00081294
		public static TableSchema.TableColumn ThuColumn
		{
			get
			{
				return NoitruPhieudieutri.Schema.Columns[8];
			}
		}

		// Token: 0x17000D42 RID: 3394
		// (get) Token: 0x0600224E RID: 8782 RVA: 0x000830B8 File Offset: 0x000812B8
		public static TableSchema.TableColumn ThongtinTheodoiColumn
		{
			get
			{
				return NoitruPhieudieutri.Schema.Columns[9];
			}
		}

		// Token: 0x17000D43 RID: 3395
		// (get) Token: 0x0600224F RID: 8783 RVA: 0x000830DC File Offset: 0x000812DC
		public static TableSchema.TableColumn ThongtinDieutriColumn
		{
			get
			{
				return NoitruPhieudieutri.Schema.Columns[10];
			}
		}

		// Token: 0x17000D44 RID: 3396
		// (get) Token: 0x06002250 RID: 8784 RVA: 0x00083100 File Offset: 0x00081300
		public static TableSchema.TableColumn NgayDieutriColumn
		{
			get
			{
				return NoitruPhieudieutri.Schema.Columns[11];
			}
		}

		// Token: 0x17000D45 RID: 3397
		// (get) Token: 0x06002251 RID: 8785 RVA: 0x00083124 File Offset: 0x00081324
		public static TableSchema.TableColumn GioDieutriColumn
		{
			get
			{
				return NoitruPhieudieutri.Schema.Columns[12];
			}
		}

		// Token: 0x17000D46 RID: 3398
		// (get) Token: 0x06002252 RID: 8786 RVA: 0x00083148 File Offset: 0x00081348
		public static TableSchema.TableColumn TthaiBosungColumn
		{
			get
			{
				return NoitruPhieudieutri.Schema.Columns[13];
			}
		}

		// Token: 0x17000D47 RID: 3399
		// (get) Token: 0x06002253 RID: 8787 RVA: 0x0008316C File Offset: 0x0008136C
		public static TableSchema.TableColumn TthaiInColumn
		{
			get
			{
				return NoitruPhieudieutri.Schema.Columns[14];
			}
		}

		// Token: 0x17000D48 RID: 3400
		// (get) Token: 0x06002254 RID: 8788 RVA: 0x00083190 File Offset: 0x00081390
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return NoitruPhieudieutri.Schema.Columns[15];
			}
		}

		// Token: 0x17000D49 RID: 3401
		// (get) Token: 0x06002255 RID: 8789 RVA: 0x000831B4 File Offset: 0x000813B4
		public static TableSchema.TableColumn IdGoiColumn
		{
			get
			{
				return NoitruPhieudieutri.Schema.Columns[16];
			}
		}

		// Token: 0x17000D4A RID: 3402
		// (get) Token: 0x06002256 RID: 8790 RVA: 0x000831D8 File Offset: 0x000813D8
		public static TableSchema.TableColumn TrongGoiColumn
		{
			get
			{
				return NoitruPhieudieutri.Schema.Columns[17];
			}
		}

		// Token: 0x17000D4B RID: 3403
		// (get) Token: 0x06002257 RID: 8791 RVA: 0x000831FC File Offset: 0x000813FC
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return NoitruPhieudieutri.Schema.Columns[18];
			}
		}

		// Token: 0x17000D4C RID: 3404
		// (get) Token: 0x06002258 RID: 8792 RVA: 0x00083220 File Offset: 0x00081420
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return NoitruPhieudieutri.Schema.Columns[19];
			}
		}

		// Token: 0x17000D4D RID: 3405
		// (get) Token: 0x06002259 RID: 8793 RVA: 0x00083244 File Offset: 0x00081444
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return NoitruPhieudieutri.Schema.Columns[20];
			}
		}

		// Token: 0x17000D4E RID: 3406
		// (get) Token: 0x0600225A RID: 8794 RVA: 0x00083268 File Offset: 0x00081468
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return NoitruPhieudieutri.Schema.Columns[21];
			}
		}

		// Token: 0x17000D4F RID: 3407
		// (get) Token: 0x0600225B RID: 8795 RVA: 0x0008328C File Offset: 0x0008148C
		public static TableSchema.TableColumn IpMaytaoColumn
		{
			get
			{
				return NoitruPhieudieutri.Schema.Columns[22];
			}
		}

		// Token: 0x17000D50 RID: 3408
		// (get) Token: 0x0600225C RID: 8796 RVA: 0x000832B0 File Offset: 0x000814B0
		public static TableSchema.TableColumn IpMaysuaColumn
		{
			get
			{
				return NoitruPhieudieutri.Schema.Columns[23];
			}
		}

		// Token: 0x17000D51 RID: 3409
		// (get) Token: 0x0600225D RID: 8797 RVA: 0x000832D4 File Offset: 0x000814D4
		public static TableSchema.TableColumn TenMaytaoColumn
		{
			get
			{
				return NoitruPhieudieutri.Schema.Columns[24];
			}
		}

		// Token: 0x17000D52 RID: 3410
		// (get) Token: 0x0600225E RID: 8798 RVA: 0x000832F8 File Offset: 0x000814F8
		public static TableSchema.TableColumn TenMaysuaColumn
		{
			get
			{
				return NoitruPhieudieutri.Schema.Columns[25];
			}
		}

		// Token: 0x0600225F RID: 8799 RVA: 0x0008331C File Offset: 0x0008151C
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06002260 RID: 8800 RVA: 0x00083334 File Offset: 0x00081534
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06002261 RID: 8801 RVA: 0x0008334C File Offset: 0x0008154C
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06002262 RID: 8802 RVA: 0x00083354 File Offset: 0x00081554
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002263 RID: 8803 RVA: 0x0008335D File Offset: 0x0008155D
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002264 RID: 8804 RVA: 0x00083366 File Offset: 0x00081566
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002265 RID: 8805 RVA: 0x00083370 File Offset: 0x00081570
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06002266 RID: 8806 RVA: 0x00083388 File Offset: 0x00081588
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06002267 RID: 8807 RVA: 0x000833A0 File Offset: 0x000815A0
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06002268 RID: 8808 RVA: 0x000833B8 File Offset: 0x000815B8
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06002269 RID: 8809 RVA: 0x000833D0 File Offset: 0x000815D0
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x0600226A RID: 8810 RVA: 0x000833E8 File Offset: 0x000815E8
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x0600226B RID: 8811 RVA: 0x000833FF File Offset: 0x000815FF
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x0600226C RID: 8812 RVA: 0x00083407 File Offset: 0x00081607
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x0600226D RID: 8813 RVA: 0x0008340F File Offset: 0x0008160F
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x0600226E RID: 8814 RVA: 0x00083418 File Offset: 0x00081618
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x0600226F RID: 8815 RVA: 0x00083430 File Offset: 0x00081630
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06002270 RID: 8816 RVA: 0x00083448 File Offset: 0x00081648
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06002271 RID: 8817 RVA: 0x00083460 File Offset: 0x00081660
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06002272 RID: 8818 RVA: 0x00083477 File Offset: 0x00081677
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06002273 RID: 8819 RVA: 0x00083484 File Offset: 0x00081684
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06002274 RID: 8820 RVA: 0x0008349C File Offset: 0x0008169C
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06002275 RID: 8821 RVA: 0x000834B4 File Offset: 0x000816B4
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06002276 RID: 8822 RVA: 0x000834CC File Offset: 0x000816CC
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06002277 RID: 8823 RVA: 0x000834E4 File Offset: 0x000816E4
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06002278 RID: 8824 RVA: 0x000834FC File Offset: 0x000816FC
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06002279 RID: 8825 RVA: 0x00083508 File Offset: 0x00081708
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x0600227A RID: 8826 RVA: 0x0008351F File Offset: 0x0008171F
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x0600227B RID: 8827 RVA: 0x00083528 File Offset: 0x00081728
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x0600227C RID: 8828 RVA: 0x00083534 File Offset: 0x00081734
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x0600227D RID: 8829 RVA: 0x0008354B File Offset: 0x0008174B
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x0600227E RID: 8830 RVA: 0x00083553 File Offset: 0x00081753
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x0600227F RID: 8831 RVA: 0x0008355B File Offset: 0x0008175B
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06002280 RID: 8832 RVA: 0x00083564 File Offset: 0x00081764
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06002281 RID: 8833 RVA: 0x0008357B File Offset: 0x0008177B
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06002282 RID: 8834 RVA: 0x00083584 File Offset: 0x00081784
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06002283 RID: 8835 RVA: 0x0008359B File Offset: 0x0008179B
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06002284 RID: 8836 RVA: 0x000835A4 File Offset: 0x000817A4
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06002285 RID: 8837 RVA: 0x000835BC File Offset: 0x000817BC
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06002286 RID: 8838 RVA: 0x000835D4 File Offset: 0x000817D4
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000104 RID: 260
		public struct Columns
		{
			// Token: 0x0400072E RID: 1838
			public static string IdPhieudieutri = "id_phieudieutri";

			// Token: 0x0400072F RID: 1839
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x04000730 RID: 1840
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x04000731 RID: 1841
			public static string IdBacsi = "id_bacsi";

			// Token: 0x04000732 RID: 1842
			public static string IdBuongGiuong = "id_buong_giuong";

			// Token: 0x04000733 RID: 1843
			public static string IdBuong = "id_buong";

			// Token: 0x04000734 RID: 1844
			public static string IdGiuong = "id_giuong";

			// Token: 0x04000735 RID: 1845
			public static string IdKhoanoitru = "id_khoanoitru";

			// Token: 0x04000736 RID: 1846
			public static string Thu = "thu";

			// Token: 0x04000737 RID: 1847
			public static string ThongtinTheodoi = "thongtin_theodoi";

			// Token: 0x04000738 RID: 1848
			public static string ThongtinDieutri = "thongtin_dieutri";

			// Token: 0x04000739 RID: 1849
			public static string NgayDieutri = "ngay_dieutri";

			// Token: 0x0400073A RID: 1850
			public static string GioDieutri = "gio_dieutri";

			// Token: 0x0400073B RID: 1851
			public static string TthaiBosung = "tthai_bosung";

			// Token: 0x0400073C RID: 1852
			public static string TthaiIn = "tthai_in";

			// Token: 0x0400073D RID: 1853
			public static string TrangThai = "trang_thai";

			// Token: 0x0400073E RID: 1854
			public static string IdGoi = "id_goi";

			// Token: 0x0400073F RID: 1855
			public static string TrongGoi = "trong_goi";

			// Token: 0x04000740 RID: 1856
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000741 RID: 1857
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000742 RID: 1858
			public static string NgaySua = "ngay_sua";

			// Token: 0x04000743 RID: 1859
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000744 RID: 1860
			public static string IpMaytao = "ip_maytao";

			// Token: 0x04000745 RID: 1861
			public static string IpMaysua = "ip_maysua";

			// Token: 0x04000746 RID: 1862
			public static string TenMaytao = "ten_maytao";

			// Token: 0x04000747 RID: 1863
			public static string TenMaysua = "ten_maysua";
		}
	}
}
