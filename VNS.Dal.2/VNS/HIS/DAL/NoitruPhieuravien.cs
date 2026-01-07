using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000193 RID: 403
	[Serializable]
	public class NoitruPhieuravien : ActiveRecord<NoitruPhieuravien>, IActiveRecord, IRecordBase
	{
		// Token: 0x06003672 RID: 13938 RVA: 0x000CF784 File Offset: 0x000CD984
		public NoitruPhieuravien()
		{
			NoitruPhieuravien.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06003673 RID: 13939 RVA: 0x000CF7A3 File Offset: 0x000CD9A3
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06003674 RID: 13940 RVA: 0x000CF7B0 File Offset: 0x000CD9B0
		public NoitruPhieuravien(bool useDatabaseDefaults)
		{
			NoitruPhieuravien.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06003675 RID: 13941 RVA: 0x000CF7E2 File Offset: 0x000CD9E2
		public NoitruPhieuravien(object keyID)
		{
			NoitruPhieuravien.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06003676 RID: 13942 RVA: 0x000CF802 File Offset: 0x000CDA02
		public NoitruPhieuravien(string columnName, object columnValue)
		{
			NoitruPhieuravien.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06003677 RID: 13943 RVA: 0x000CF823 File Offset: 0x000CDA23
		protected static void SetSQLProps()
		{
			NoitruPhieuravien.GetTableSchema();
		}

		// Token: 0x06003678 RID: 13944 RVA: 0x000CF82C File Offset: 0x000CDA2C
		public static Query CreateQuery()
		{
			return new Query(NoitruPhieuravien.Schema);
		}

		// Token: 0x1700152A RID: 5418
		// (get) Token: 0x06003679 RID: 13945 RVA: 0x000CF848 File Offset: 0x000CDA48
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<NoitruPhieuravien>.BaseSchema == null)
				{
					NoitruPhieuravien.SetSQLProps();
				}
				return RecordBase<NoitruPhieuravien>.BaseSchema;
			}
		}

		// Token: 0x0600367A RID: 13946 RVA: 0x000CF874 File Offset: 0x000CDA74
		private static void GetTableSchema()
		{
			if (!RecordBase<NoitruPhieuravien>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("noitru_phieuravien", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_ravien";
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
				tableColumn2.ColumnName = "sophieu_ravien";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 15;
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
				tableColumn5.ColumnName = "so_benh_an";
				tableColumn5.DataType = DbType.Int32;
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
				tableColumn6.ColumnName = "id_khoaravien";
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
				tableColumn7.ColumnName = "id_khoanoitru";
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
				tableColumn8.ColumnName = "trang_thai";
				tableColumn8.DataType = DbType.Byte;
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
				tableColumn9.ColumnName = "tongsongay_dieutri";
				tableColumn9.DataType = DbType.Int32;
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
				tableColumn10.ColumnName = "phuongphap_dieutri";
				tableColumn10.DataType = DbType.String;
				tableColumn10.MaxLength = 500;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "ykien_dexuat";
				tableColumn11.DataType = DbType.String;
				tableColumn11.MaxLength = 500;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "loidan_bacsi";
				tableColumn12.DataType = DbType.String;
				tableColumn12.MaxLength = 500;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = true;
				tableColumn12.IsPrimaryKey = false;
				tableColumn12.IsForeignKey = false;
				tableColumn12.IsReadOnly = false;
				tableColumn12.DefaultSetting = "";
				tableColumn12.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn12);
				TableSchema.TableColumn tableColumn13 = new TableSchema.TableColumn(table);
				tableColumn13.ColumnName = "ma_kqua_dieutri";
				tableColumn13.DataType = DbType.String;
				tableColumn13.MaxLength = 20;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = true;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				tableColumn13.DefaultSetting = "";
				tableColumn13.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "ma_kieuchuyenvien";
				tableColumn14.DataType = DbType.String;
				tableColumn14.MaxLength = 20;
				tableColumn14.AutoIncrement = false;
				tableColumn14.IsNullable = true;
				tableColumn14.IsPrimaryKey = false;
				tableColumn14.IsForeignKey = false;
				tableColumn14.IsReadOnly = false;
				tableColumn14.DefaultSetting = "";
				tableColumn14.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn14);
				TableSchema.TableColumn tableColumn15 = new TableSchema.TableColumn(table);
				tableColumn15.ColumnName = "ma_tinhtrangravien";
				tableColumn15.DataType = DbType.String;
				tableColumn15.MaxLength = 20;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = true;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				tableColumn15.DefaultSetting = "";
				tableColumn15.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn15);
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "id_benhvien_di";
				tableColumn16.DataType = DbType.Int16;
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
				tableColumn17.ColumnName = "trangthai_chuyenvien";
				tableColumn17.DataType = DbType.Byte;
				tableColumn17.MaxLength = 0;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = false;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				tableColumn17.DefaultSetting = "((0))";
				tableColumn17.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "id_bacsi_chuyenvien";
				tableColumn18.DataType = DbType.Int16;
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
				tableColumn19.ColumnName = "mabenh_chinh";
				tableColumn19.DataType = DbType.String;
				tableColumn19.MaxLength = 20;
				tableColumn19.AutoIncrement = false;
				tableColumn19.IsNullable = true;
				tableColumn19.IsPrimaryKey = false;
				tableColumn19.IsForeignKey = false;
				tableColumn19.IsReadOnly = false;
				tableColumn19.DefaultSetting = "";
				tableColumn19.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn19);
				TableSchema.TableColumn tableColumn20 = new TableSchema.TableColumn(table);
				tableColumn20.ColumnName = "mabenh_phu";
				tableColumn20.DataType = DbType.String;
				tableColumn20.MaxLength = 100;
				tableColumn20.AutoIncrement = false;
				tableColumn20.IsNullable = true;
				tableColumn20.IsPrimaryKey = false;
				tableColumn20.IsForeignKey = false;
				tableColumn20.IsReadOnly = false;
				tableColumn20.DefaultSetting = "";
				tableColumn20.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn20);
				TableSchema.TableColumn tableColumn21 = new TableSchema.TableColumn(table);
				tableColumn21.ColumnName = "mabenh_bienchung";
				tableColumn21.DataType = DbType.String;
				tableColumn21.MaxLength = 20;
				tableColumn21.AutoIncrement = false;
				tableColumn21.IsNullable = true;
				tableColumn21.IsPrimaryKey = false;
				tableColumn21.IsForeignKey = false;
				tableColumn21.IsReadOnly = false;
				tableColumn21.DefaultSetting = "";
				tableColumn21.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn21);
				TableSchema.TableColumn tableColumn22 = new TableSchema.TableColumn(table);
				tableColumn22.ColumnName = "mabenh_nguyennhan";
				tableColumn22.DataType = DbType.String;
				tableColumn22.MaxLength = 20;
				tableColumn22.AutoIncrement = false;
				tableColumn22.IsNullable = true;
				tableColumn22.IsPrimaryKey = false;
				tableColumn22.IsForeignKey = false;
				tableColumn22.IsReadOnly = false;
				tableColumn22.DefaultSetting = "";
				tableColumn22.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn22);
				TableSchema.TableColumn tableColumn23 = new TableSchema.TableColumn(table);
				tableColumn23.ColumnName = "mabenh_giaiphau";
				tableColumn23.DataType = DbType.String;
				tableColumn23.MaxLength = 20;
				tableColumn23.AutoIncrement = false;
				tableColumn23.IsNullable = true;
				tableColumn23.IsPrimaryKey = false;
				tableColumn23.IsForeignKey = false;
				tableColumn23.IsReadOnly = false;
				tableColumn23.DefaultSetting = "";
				tableColumn23.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn23);
				TableSchema.TableColumn tableColumn24 = new TableSchema.TableColumn(table);
				tableColumn24.ColumnName = "phuhop_chandoanlamsang";
				tableColumn24.DataType = DbType.Byte;
				tableColumn24.MaxLength = 0;
				tableColumn24.AutoIncrement = false;
				tableColumn24.IsNullable = false;
				tableColumn24.IsPrimaryKey = false;
				tableColumn24.IsForeignKey = false;
				tableColumn24.IsReadOnly = false;
				tableColumn24.DefaultSetting = "((0))";
				tableColumn24.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn24);
				TableSchema.TableColumn tableColumn25 = new TableSchema.TableColumn(table);
				tableColumn25.ColumnName = "tthai_in";
				tableColumn25.DataType = DbType.Byte;
				tableColumn25.MaxLength = 0;
				tableColumn25.AutoIncrement = false;
				tableColumn25.IsNullable = true;
				tableColumn25.IsPrimaryKey = false;
				tableColumn25.IsForeignKey = false;
				tableColumn25.IsReadOnly = false;
				tableColumn25.DefaultSetting = "((0))";
				tableColumn25.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn25);
				TableSchema.TableColumn tableColumn26 = new TableSchema.TableColumn(table);
				tableColumn26.ColumnName = "ngay_capgiayravien";
				tableColumn26.DataType = DbType.DateTime;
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
				tableColumn27.ColumnName = "ngay_tronvien";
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
				tableColumn28.ColumnName = "ma_lydotronvien";
				tableColumn28.DataType = DbType.String;
				tableColumn28.MaxLength = 20;
				tableColumn28.AutoIncrement = false;
				tableColumn28.IsNullable = true;
				tableColumn28.IsPrimaryKey = false;
				tableColumn28.IsForeignKey = false;
				tableColumn28.IsReadOnly = false;
				tableColumn28.DefaultSetting = "";
				tableColumn28.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn28);
				TableSchema.TableColumn tableColumn29 = new TableSchema.TableColumn(table);
				tableColumn29.ColumnName = "ngay_ravien";
				tableColumn29.DataType = DbType.DateTime;
				tableColumn29.MaxLength = 0;
				tableColumn29.AutoIncrement = false;
				tableColumn29.IsNullable = false;
				tableColumn29.IsPrimaryKey = false;
				tableColumn29.IsForeignKey = false;
				tableColumn29.IsReadOnly = false;
				tableColumn29.DefaultSetting = "";
				tableColumn29.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn29);
				TableSchema.TableColumn tableColumn30 = new TableSchema.TableColumn(table);
				tableColumn30.ColumnName = "nguoi_tao";
				tableColumn30.DataType = DbType.String;
				tableColumn30.MaxLength = 30;
				tableColumn30.AutoIncrement = false;
				tableColumn30.IsNullable = false;
				tableColumn30.IsPrimaryKey = false;
				tableColumn30.IsForeignKey = false;
				tableColumn30.IsReadOnly = false;
				tableColumn30.DefaultSetting = "";
				tableColumn30.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn30);
				TableSchema.TableColumn tableColumn31 = new TableSchema.TableColumn(table);
				tableColumn31.ColumnName = "ngay_tao";
				tableColumn31.DataType = DbType.DateTime;
				tableColumn31.MaxLength = 0;
				tableColumn31.AutoIncrement = false;
				tableColumn31.IsNullable = false;
				tableColumn31.IsPrimaryKey = false;
				tableColumn31.IsForeignKey = false;
				tableColumn31.IsReadOnly = false;
				tableColumn31.DefaultSetting = "";
				tableColumn31.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn31);
				TableSchema.TableColumn tableColumn32 = new TableSchema.TableColumn(table);
				tableColumn32.ColumnName = "ngay_sua";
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
				tableColumn34.ColumnName = "mota_benhchinh";
				tableColumn34.DataType = DbType.String;
				tableColumn34.MaxLength = 150;
				tableColumn34.AutoIncrement = false;
				tableColumn34.IsNullable = true;
				tableColumn34.IsPrimaryKey = false;
				tableColumn34.IsForeignKey = false;
				tableColumn34.IsReadOnly = false;
				tableColumn34.DefaultSetting = "";
				tableColumn34.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn34);
				RecordBase<NoitruPhieuravien>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("noitru_phieuravien", table);
			}
		}

		// Token: 0x1700152B RID: 5419
		// (get) Token: 0x0600367B RID: 13947 RVA: 0x000D096C File Offset: 0x000CEB6C
		// (set) Token: 0x0600367C RID: 13948 RVA: 0x000D0989 File Offset: 0x000CEB89
		[XmlAttribute("IdRavien")]
		[Bindable(true)]
		public long IdRavien
		{
			get
			{
				return base.GetColumnValue<long>(NoitruPhieuravien.Columns.IdRavien);
			}
			set
			{
				base.SetColumnValue(NoitruPhieuravien.Columns.IdRavien, value);
			}
		}

		// Token: 0x1700152C RID: 5420
		// (get) Token: 0x0600367D RID: 13949 RVA: 0x000D09A0 File Offset: 0x000CEBA0
		// (set) Token: 0x0600367E RID: 13950 RVA: 0x000D09BD File Offset: 0x000CEBBD
		[XmlAttribute("SophieuRavien")]
		[Bindable(true)]
		public string SophieuRavien
		{
			get
			{
				return base.GetColumnValue<string>(NoitruPhieuravien.Columns.SophieuRavien);
			}
			set
			{
				base.SetColumnValue(NoitruPhieuravien.Columns.SophieuRavien, value);
			}
		}

		// Token: 0x1700152D RID: 5421
		// (get) Token: 0x0600367F RID: 13951 RVA: 0x000D09D0 File Offset: 0x000CEBD0
		// (set) Token: 0x06003680 RID: 13952 RVA: 0x000D09ED File Offset: 0x000CEBED
		[Bindable(true)]
		[XmlAttribute("IdBenhnhan")]
		public long? IdBenhnhan
		{
			get
			{
				return base.GetColumnValue<long?>(NoitruPhieuravien.Columns.IdBenhnhan);
			}
			set
			{
				base.SetColumnValue(NoitruPhieuravien.Columns.IdBenhnhan, value);
			}
		}

		// Token: 0x1700152E RID: 5422
		// (get) Token: 0x06003681 RID: 13953 RVA: 0x000D0A04 File Offset: 0x000CEC04
		// (set) Token: 0x06003682 RID: 13954 RVA: 0x000D0A21 File Offset: 0x000CEC21
		[XmlAttribute("MaLuotkham")]
		[Bindable(true)]
		public string MaLuotkham
		{
			get
			{
				return base.GetColumnValue<string>(NoitruPhieuravien.Columns.MaLuotkham);
			}
			set
			{
				base.SetColumnValue(NoitruPhieuravien.Columns.MaLuotkham, value);
			}
		}

		// Token: 0x1700152F RID: 5423
		// (get) Token: 0x06003683 RID: 13955 RVA: 0x000D0A34 File Offset: 0x000CEC34
		// (set) Token: 0x06003684 RID: 13956 RVA: 0x000D0A51 File Offset: 0x000CEC51
		[Bindable(true)]
		[XmlAttribute("SoBenhAn")]
		public int? SoBenhAn
		{
			get
			{
				return base.GetColumnValue<int?>(NoitruPhieuravien.Columns.SoBenhAn);
			}
			set
			{
				base.SetColumnValue(NoitruPhieuravien.Columns.SoBenhAn, value);
			}
		}

		// Token: 0x17001530 RID: 5424
		// (get) Token: 0x06003685 RID: 13957 RVA: 0x000D0A68 File Offset: 0x000CEC68
		// (set) Token: 0x06003686 RID: 13958 RVA: 0x000D0A85 File Offset: 0x000CEC85
		[XmlAttribute("IdKhoaravien")]
		[Bindable(true)]
		public int? IdKhoaravien
		{
			get
			{
				return base.GetColumnValue<int?>(NoitruPhieuravien.Columns.IdKhoaravien);
			}
			set
			{
				base.SetColumnValue(NoitruPhieuravien.Columns.IdKhoaravien, value);
			}
		}

		// Token: 0x17001531 RID: 5425
		// (get) Token: 0x06003687 RID: 13959 RVA: 0x000D0A9C File Offset: 0x000CEC9C
		// (set) Token: 0x06003688 RID: 13960 RVA: 0x000D0AB9 File Offset: 0x000CECB9
		[Bindable(true)]
		[XmlAttribute("IdKhoanoitru")]
		public int? IdKhoanoitru
		{
			get
			{
				return base.GetColumnValue<int?>(NoitruPhieuravien.Columns.IdKhoanoitru);
			}
			set
			{
				base.SetColumnValue(NoitruPhieuravien.Columns.IdKhoanoitru, value);
			}
		}

		// Token: 0x17001532 RID: 5426
		// (get) Token: 0x06003689 RID: 13961 RVA: 0x000D0AD0 File Offset: 0x000CECD0
		// (set) Token: 0x0600368A RID: 13962 RVA: 0x000D0AED File Offset: 0x000CECED
		[XmlAttribute("TrangThai")]
		[Bindable(true)]
		public byte? TrangThai
		{
			get
			{
				return base.GetColumnValue<byte?>(NoitruPhieuravien.Columns.TrangThai);
			}
			set
			{
				base.SetColumnValue(NoitruPhieuravien.Columns.TrangThai, value);
			}
		}

		// Token: 0x17001533 RID: 5427
		// (get) Token: 0x0600368B RID: 13963 RVA: 0x000D0B04 File Offset: 0x000CED04
		// (set) Token: 0x0600368C RID: 13964 RVA: 0x000D0B21 File Offset: 0x000CED21
		[XmlAttribute("TongsongayDieutri")]
		[Bindable(true)]
		public int TongsongayDieutri
		{
			get
			{
				return base.GetColumnValue<int>(NoitruPhieuravien.Columns.TongsongayDieutri);
			}
			set
			{
				base.SetColumnValue(NoitruPhieuravien.Columns.TongsongayDieutri, value);
			}
		}

		// Token: 0x17001534 RID: 5428
		// (get) Token: 0x0600368D RID: 13965 RVA: 0x000D0B38 File Offset: 0x000CED38
		// (set) Token: 0x0600368E RID: 13966 RVA: 0x000D0B55 File Offset: 0x000CED55
		[Bindable(true)]
		[XmlAttribute("PhuongphapDieutri")]
		public string PhuongphapDieutri
		{
			get
			{
				return base.GetColumnValue<string>(NoitruPhieuravien.Columns.PhuongphapDieutri);
			}
			set
			{
				base.SetColumnValue(NoitruPhieuravien.Columns.PhuongphapDieutri, value);
			}
		}

		// Token: 0x17001535 RID: 5429
		// (get) Token: 0x0600368F RID: 13967 RVA: 0x000D0B68 File Offset: 0x000CED68
		// (set) Token: 0x06003690 RID: 13968 RVA: 0x000D0B85 File Offset: 0x000CED85
		[Bindable(true)]
		[XmlAttribute("YkienDexuat")]
		public string YkienDexuat
		{
			get
			{
				return base.GetColumnValue<string>(NoitruPhieuravien.Columns.YkienDexuat);
			}
			set
			{
				base.SetColumnValue(NoitruPhieuravien.Columns.YkienDexuat, value);
			}
		}

		// Token: 0x17001536 RID: 5430
		// (get) Token: 0x06003691 RID: 13969 RVA: 0x000D0B98 File Offset: 0x000CED98
		// (set) Token: 0x06003692 RID: 13970 RVA: 0x000D0BB5 File Offset: 0x000CEDB5
		[XmlAttribute("LoidanBacsi")]
		[Bindable(true)]
		public string LoidanBacsi
		{
			get
			{
				return base.GetColumnValue<string>(NoitruPhieuravien.Columns.LoidanBacsi);
			}
			set
			{
				base.SetColumnValue(NoitruPhieuravien.Columns.LoidanBacsi, value);
			}
		}

		// Token: 0x17001537 RID: 5431
		// (get) Token: 0x06003693 RID: 13971 RVA: 0x000D0BC8 File Offset: 0x000CEDC8
		// (set) Token: 0x06003694 RID: 13972 RVA: 0x000D0BE5 File Offset: 0x000CEDE5
		[XmlAttribute("MaKquaDieutri")]
		[Bindable(true)]
		public string MaKquaDieutri
		{
			get
			{
				return base.GetColumnValue<string>(NoitruPhieuravien.Columns.MaKquaDieutri);
			}
			set
			{
				base.SetColumnValue(NoitruPhieuravien.Columns.MaKquaDieutri, value);
			}
		}

		// Token: 0x17001538 RID: 5432
		// (get) Token: 0x06003695 RID: 13973 RVA: 0x000D0BF8 File Offset: 0x000CEDF8
		// (set) Token: 0x06003696 RID: 13974 RVA: 0x000D0C15 File Offset: 0x000CEE15
		[XmlAttribute("MaKieuchuyenvien")]
		[Bindable(true)]
		public string MaKieuchuyenvien
		{
			get
			{
				return base.GetColumnValue<string>(NoitruPhieuravien.Columns.MaKieuchuyenvien);
			}
			set
			{
				base.SetColumnValue(NoitruPhieuravien.Columns.MaKieuchuyenvien, value);
			}
		}

		// Token: 0x17001539 RID: 5433
		// (get) Token: 0x06003697 RID: 13975 RVA: 0x000D0C28 File Offset: 0x000CEE28
		// (set) Token: 0x06003698 RID: 13976 RVA: 0x000D0C45 File Offset: 0x000CEE45
		[Bindable(true)]
		[XmlAttribute("MaTinhtrangravien")]
		public string MaTinhtrangravien
		{
			get
			{
				return base.GetColumnValue<string>(NoitruPhieuravien.Columns.MaTinhtrangravien);
			}
			set
			{
				base.SetColumnValue(NoitruPhieuravien.Columns.MaTinhtrangravien, value);
			}
		}

		// Token: 0x1700153A RID: 5434
		// (get) Token: 0x06003699 RID: 13977 RVA: 0x000D0C58 File Offset: 0x000CEE58
		// (set) Token: 0x0600369A RID: 13978 RVA: 0x000D0C75 File Offset: 0x000CEE75
		[XmlAttribute("IdBenhvienDi")]
		[Bindable(true)]
		public short? IdBenhvienDi
		{
			get
			{
				return base.GetColumnValue<short?>(NoitruPhieuravien.Columns.IdBenhvienDi);
			}
			set
			{
				base.SetColumnValue(NoitruPhieuravien.Columns.IdBenhvienDi, value);
			}
		}

		// Token: 0x1700153B RID: 5435
		// (get) Token: 0x0600369B RID: 13979 RVA: 0x000D0C8C File Offset: 0x000CEE8C
		// (set) Token: 0x0600369C RID: 13980 RVA: 0x000D0CA9 File Offset: 0x000CEEA9
		[Bindable(true)]
		[XmlAttribute("TrangthaiChuyenvien")]
		public byte TrangthaiChuyenvien
		{
			get
			{
				return base.GetColumnValue<byte>(NoitruPhieuravien.Columns.TrangthaiChuyenvien);
			}
			set
			{
				base.SetColumnValue(NoitruPhieuravien.Columns.TrangthaiChuyenvien, value);
			}
		}

		// Token: 0x1700153C RID: 5436
		// (get) Token: 0x0600369D RID: 13981 RVA: 0x000D0CC0 File Offset: 0x000CEEC0
		// (set) Token: 0x0600369E RID: 13982 RVA: 0x000D0CDD File Offset: 0x000CEEDD
		[Bindable(true)]
		[XmlAttribute("IdBacsiChuyenvien")]
		public short? IdBacsiChuyenvien
		{
			get
			{
				return base.GetColumnValue<short?>(NoitruPhieuravien.Columns.IdBacsiChuyenvien);
			}
			set
			{
				base.SetColumnValue(NoitruPhieuravien.Columns.IdBacsiChuyenvien, value);
			}
		}

		// Token: 0x1700153D RID: 5437
		// (get) Token: 0x0600369F RID: 13983 RVA: 0x000D0CF4 File Offset: 0x000CEEF4
		// (set) Token: 0x060036A0 RID: 13984 RVA: 0x000D0D11 File Offset: 0x000CEF11
		[Bindable(true)]
		[XmlAttribute("MabenhChinh")]
		public string MabenhChinh
		{
			get
			{
				return base.GetColumnValue<string>(NoitruPhieuravien.Columns.MabenhChinh);
			}
			set
			{
				base.SetColumnValue(NoitruPhieuravien.Columns.MabenhChinh, value);
			}
		}

		// Token: 0x1700153E RID: 5438
		// (get) Token: 0x060036A1 RID: 13985 RVA: 0x000D0D24 File Offset: 0x000CEF24
		// (set) Token: 0x060036A2 RID: 13986 RVA: 0x000D0D41 File Offset: 0x000CEF41
		[XmlAttribute("MabenhPhu")]
		[Bindable(true)]
		public string MabenhPhu
		{
			get
			{
				return base.GetColumnValue<string>(NoitruPhieuravien.Columns.MabenhPhu);
			}
			set
			{
				base.SetColumnValue(NoitruPhieuravien.Columns.MabenhPhu, value);
			}
		}

		// Token: 0x1700153F RID: 5439
		// (get) Token: 0x060036A3 RID: 13987 RVA: 0x000D0D54 File Offset: 0x000CEF54
		// (set) Token: 0x060036A4 RID: 13988 RVA: 0x000D0D71 File Offset: 0x000CEF71
		[Bindable(true)]
		[XmlAttribute("MabenhBienchung")]
		public string MabenhBienchung
		{
			get
			{
				return base.GetColumnValue<string>(NoitruPhieuravien.Columns.MabenhBienchung);
			}
			set
			{
				base.SetColumnValue(NoitruPhieuravien.Columns.MabenhBienchung, value);
			}
		}

		// Token: 0x17001540 RID: 5440
		// (get) Token: 0x060036A5 RID: 13989 RVA: 0x000D0D84 File Offset: 0x000CEF84
		// (set) Token: 0x060036A6 RID: 13990 RVA: 0x000D0DA1 File Offset: 0x000CEFA1
		[XmlAttribute("MabenhNguyennhan")]
		[Bindable(true)]
		public string MabenhNguyennhan
		{
			get
			{
				return base.GetColumnValue<string>(NoitruPhieuravien.Columns.MabenhNguyennhan);
			}
			set
			{
				base.SetColumnValue(NoitruPhieuravien.Columns.MabenhNguyennhan, value);
			}
		}

		// Token: 0x17001541 RID: 5441
		// (get) Token: 0x060036A7 RID: 13991 RVA: 0x000D0DB4 File Offset: 0x000CEFB4
		// (set) Token: 0x060036A8 RID: 13992 RVA: 0x000D0DD1 File Offset: 0x000CEFD1
		[XmlAttribute("MabenhGiaiphau")]
		[Bindable(true)]
		public string MabenhGiaiphau
		{
			get
			{
				return base.GetColumnValue<string>(NoitruPhieuravien.Columns.MabenhGiaiphau);
			}
			set
			{
				base.SetColumnValue(NoitruPhieuravien.Columns.MabenhGiaiphau, value);
			}
		}

		// Token: 0x17001542 RID: 5442
		// (get) Token: 0x060036A9 RID: 13993 RVA: 0x000D0DE4 File Offset: 0x000CEFE4
		// (set) Token: 0x060036AA RID: 13994 RVA: 0x000D0E01 File Offset: 0x000CF001
		[Bindable(true)]
		[XmlAttribute("PhuhopChandoanlamsang")]
		public byte PhuhopChandoanlamsang
		{
			get
			{
				return base.GetColumnValue<byte>(NoitruPhieuravien.Columns.PhuhopChandoanlamsang);
			}
			set
			{
				base.SetColumnValue(NoitruPhieuravien.Columns.PhuhopChandoanlamsang, value);
			}
		}

		// Token: 0x17001543 RID: 5443
		// (get) Token: 0x060036AB RID: 13995 RVA: 0x000D0E18 File Offset: 0x000CF018
		// (set) Token: 0x060036AC RID: 13996 RVA: 0x000D0E35 File Offset: 0x000CF035
		[XmlAttribute("TthaiIn")]
		[Bindable(true)]
		public byte? TthaiIn
		{
			get
			{
				return base.GetColumnValue<byte?>(NoitruPhieuravien.Columns.TthaiIn);
			}
			set
			{
				base.SetColumnValue(NoitruPhieuravien.Columns.TthaiIn, value);
			}
		}

		// Token: 0x17001544 RID: 5444
		// (get) Token: 0x060036AD RID: 13997 RVA: 0x000D0E4C File Offset: 0x000CF04C
		// (set) Token: 0x060036AE RID: 13998 RVA: 0x000D0E69 File Offset: 0x000CF069
		[Bindable(true)]
		[XmlAttribute("NgayCapgiayravien")]
		public DateTime? NgayCapgiayravien
		{
			get
			{
				return base.GetColumnValue<DateTime?>(NoitruPhieuravien.Columns.NgayCapgiayravien);
			}
			set
			{
				base.SetColumnValue(NoitruPhieuravien.Columns.NgayCapgiayravien, value);
			}
		}

		// Token: 0x17001545 RID: 5445
		// (get) Token: 0x060036AF RID: 13999 RVA: 0x000D0E80 File Offset: 0x000CF080
		// (set) Token: 0x060036B0 RID: 14000 RVA: 0x000D0E9D File Offset: 0x000CF09D
		[XmlAttribute("NgayTronvien")]
		[Bindable(true)]
		public DateTime? NgayTronvien
		{
			get
			{
				return base.GetColumnValue<DateTime?>(NoitruPhieuravien.Columns.NgayTronvien);
			}
			set
			{
				base.SetColumnValue(NoitruPhieuravien.Columns.NgayTronvien, value);
			}
		}

		// Token: 0x17001546 RID: 5446
		// (get) Token: 0x060036B1 RID: 14001 RVA: 0x000D0EB4 File Offset: 0x000CF0B4
		// (set) Token: 0x060036B2 RID: 14002 RVA: 0x000D0ED1 File Offset: 0x000CF0D1
		[Bindable(true)]
		[XmlAttribute("MaLydotronvien")]
		public string MaLydotronvien
		{
			get
			{
				return base.GetColumnValue<string>(NoitruPhieuravien.Columns.MaLydotronvien);
			}
			set
			{
				base.SetColumnValue(NoitruPhieuravien.Columns.MaLydotronvien, value);
			}
		}

		// Token: 0x17001547 RID: 5447
		// (get) Token: 0x060036B3 RID: 14003 RVA: 0x000D0EE4 File Offset: 0x000CF0E4
		// (set) Token: 0x060036B4 RID: 14004 RVA: 0x000D0F01 File Offset: 0x000CF101
		[Bindable(true)]
		[XmlAttribute("NgayRavien")]
		public DateTime NgayRavien
		{
			get
			{
				return base.GetColumnValue<DateTime>(NoitruPhieuravien.Columns.NgayRavien);
			}
			set
			{
				base.SetColumnValue(NoitruPhieuravien.Columns.NgayRavien, value);
			}
		}

		// Token: 0x17001548 RID: 5448
		// (get) Token: 0x060036B5 RID: 14005 RVA: 0x000D0F18 File Offset: 0x000CF118
		// (set) Token: 0x060036B6 RID: 14006 RVA: 0x000D0F35 File Offset: 0x000CF135
		[Bindable(true)]
		[XmlAttribute("NguoiTao")]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(NoitruPhieuravien.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(NoitruPhieuravien.Columns.NguoiTao, value);
			}
		}

		// Token: 0x17001549 RID: 5449
		// (get) Token: 0x060036B7 RID: 14007 RVA: 0x000D0F48 File Offset: 0x000CF148
		// (set) Token: 0x060036B8 RID: 14008 RVA: 0x000D0F65 File Offset: 0x000CF165
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
		public DateTime NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime>(NoitruPhieuravien.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(NoitruPhieuravien.Columns.NgayTao, value);
			}
		}

		// Token: 0x1700154A RID: 5450
		// (get) Token: 0x060036B9 RID: 14009 RVA: 0x000D0F7C File Offset: 0x000CF17C
		// (set) Token: 0x060036BA RID: 14010 RVA: 0x000D0F99 File Offset: 0x000CF199
		[Bindable(true)]
		[XmlAttribute("NgaySua")]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(NoitruPhieuravien.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(NoitruPhieuravien.Columns.NgaySua, value);
			}
		}

		// Token: 0x1700154B RID: 5451
		// (get) Token: 0x060036BB RID: 14011 RVA: 0x000D0FB0 File Offset: 0x000CF1B0
		// (set) Token: 0x060036BC RID: 14012 RVA: 0x000D0FCD File Offset: 0x000CF1CD
		[XmlAttribute("NguoiSua")]
		[Bindable(true)]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(NoitruPhieuravien.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(NoitruPhieuravien.Columns.NguoiSua, value);
			}
		}

		// Token: 0x1700154C RID: 5452
		// (get) Token: 0x060036BD RID: 14013 RVA: 0x000D0FE0 File Offset: 0x000CF1E0
		// (set) Token: 0x060036BE RID: 14014 RVA: 0x000D0FFD File Offset: 0x000CF1FD
		[XmlAttribute("MotaBenhchinh")]
		[Bindable(true)]
		public string MotaBenhchinh
		{
			get
			{
				return base.GetColumnValue<string>(NoitruPhieuravien.Columns.MotaBenhchinh);
			}
			set
			{
				base.SetColumnValue(NoitruPhieuravien.Columns.MotaBenhchinh, value);
			}
		}

		// Token: 0x060036BF RID: 14015 RVA: 0x000D1010 File Offset: 0x000CF210
		public static void Insert(string varSophieuRavien, long? varIdBenhnhan, string varMaLuotkham, int? varSoBenhAn, int? varIdKhoaravien, int? varIdKhoanoitru, byte? varTrangThai, int varTongsongayDieutri, string varPhuongphapDieutri, string varYkienDexuat, string varLoidanBacsi, string varMaKquaDieutri, string varMaKieuchuyenvien, string varMaTinhtrangravien, short? varIdBenhvienDi, byte varTrangthaiChuyenvien, short? varIdBacsiChuyenvien, string varMabenhChinh, string varMabenhPhu, string varMabenhBienchung, string varMabenhNguyennhan, string varMabenhGiaiphau, byte varPhuhopChandoanlamsang, byte? varTthaiIn, DateTime? varNgayCapgiayravien, DateTime? varNgayTronvien, string varMaLydotronvien, DateTime varNgayRavien, string varNguoiTao, DateTime varNgayTao, DateTime? varNgaySua, string varNguoiSua, string varMotaBenhchinh)
		{
			NoitruPhieuravien noitruPhieuravien = new NoitruPhieuravien();
			noitruPhieuravien.SophieuRavien = varSophieuRavien;
			noitruPhieuravien.IdBenhnhan = varIdBenhnhan;
			noitruPhieuravien.MaLuotkham = varMaLuotkham;
			noitruPhieuravien.SoBenhAn = varSoBenhAn;
			noitruPhieuravien.IdKhoaravien = varIdKhoaravien;
			noitruPhieuravien.IdKhoanoitru = varIdKhoanoitru;
			noitruPhieuravien.TrangThai = varTrangThai;
			noitruPhieuravien.TongsongayDieutri = varTongsongayDieutri;
			noitruPhieuravien.PhuongphapDieutri = varPhuongphapDieutri;
			noitruPhieuravien.YkienDexuat = varYkienDexuat;
			noitruPhieuravien.LoidanBacsi = varLoidanBacsi;
			noitruPhieuravien.MaKquaDieutri = varMaKquaDieutri;
			noitruPhieuravien.MaKieuchuyenvien = varMaKieuchuyenvien;
			noitruPhieuravien.MaTinhtrangravien = varMaTinhtrangravien;
			noitruPhieuravien.IdBenhvienDi = varIdBenhvienDi;
			noitruPhieuravien.TrangthaiChuyenvien = varTrangthaiChuyenvien;
			noitruPhieuravien.IdBacsiChuyenvien = varIdBacsiChuyenvien;
			noitruPhieuravien.MabenhChinh = varMabenhChinh;
			noitruPhieuravien.MabenhPhu = varMabenhPhu;
			noitruPhieuravien.MabenhBienchung = varMabenhBienchung;
			noitruPhieuravien.MabenhNguyennhan = varMabenhNguyennhan;
			noitruPhieuravien.MabenhGiaiphau = varMabenhGiaiphau;
			noitruPhieuravien.PhuhopChandoanlamsang = varPhuhopChandoanlamsang;
			noitruPhieuravien.TthaiIn = varTthaiIn;
			noitruPhieuravien.NgayCapgiayravien = varNgayCapgiayravien;
			noitruPhieuravien.NgayTronvien = varNgayTronvien;
			noitruPhieuravien.MaLydotronvien = varMaLydotronvien;
			noitruPhieuravien.NgayRavien = varNgayRavien;
			noitruPhieuravien.NguoiTao = varNguoiTao;
			noitruPhieuravien.NgayTao = varNgayTao;
			noitruPhieuravien.NgaySua = varNgaySua;
			noitruPhieuravien.NguoiSua = varNguoiSua;
			noitruPhieuravien.MotaBenhchinh = varMotaBenhchinh;
			if (HttpContext.Current != null)
			{
				noitruPhieuravien.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				noitruPhieuravien.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x060036C0 RID: 14016 RVA: 0x000D1188 File Offset: 0x000CF388
		public static void Update(long varIdRavien, string varSophieuRavien, long? varIdBenhnhan, string varMaLuotkham, int? varSoBenhAn, int? varIdKhoaravien, int? varIdKhoanoitru, byte? varTrangThai, int varTongsongayDieutri, string varPhuongphapDieutri, string varYkienDexuat, string varLoidanBacsi, string varMaKquaDieutri, string varMaKieuchuyenvien, string varMaTinhtrangravien, short? varIdBenhvienDi, byte varTrangthaiChuyenvien, short? varIdBacsiChuyenvien, string varMabenhChinh, string varMabenhPhu, string varMabenhBienchung, string varMabenhNguyennhan, string varMabenhGiaiphau, byte varPhuhopChandoanlamsang, byte? varTthaiIn, DateTime? varNgayCapgiayravien, DateTime? varNgayTronvien, string varMaLydotronvien, DateTime varNgayRavien, string varNguoiTao, DateTime varNgayTao, DateTime? varNgaySua, string varNguoiSua, string varMotaBenhchinh)
		{
			NoitruPhieuravien noitruPhieuravien = new NoitruPhieuravien();
			noitruPhieuravien.IdRavien = varIdRavien;
			noitruPhieuravien.SophieuRavien = varSophieuRavien;
			noitruPhieuravien.IdBenhnhan = varIdBenhnhan;
			noitruPhieuravien.MaLuotkham = varMaLuotkham;
			noitruPhieuravien.SoBenhAn = varSoBenhAn;
			noitruPhieuravien.IdKhoaravien = varIdKhoaravien;
			noitruPhieuravien.IdKhoanoitru = varIdKhoanoitru;
			noitruPhieuravien.TrangThai = varTrangThai;
			noitruPhieuravien.TongsongayDieutri = varTongsongayDieutri;
			noitruPhieuravien.PhuongphapDieutri = varPhuongphapDieutri;
			noitruPhieuravien.YkienDexuat = varYkienDexuat;
			noitruPhieuravien.LoidanBacsi = varLoidanBacsi;
			noitruPhieuravien.MaKquaDieutri = varMaKquaDieutri;
			noitruPhieuravien.MaKieuchuyenvien = varMaKieuchuyenvien;
			noitruPhieuravien.MaTinhtrangravien = varMaTinhtrangravien;
			noitruPhieuravien.IdBenhvienDi = varIdBenhvienDi;
			noitruPhieuravien.TrangthaiChuyenvien = varTrangthaiChuyenvien;
			noitruPhieuravien.IdBacsiChuyenvien = varIdBacsiChuyenvien;
			noitruPhieuravien.MabenhChinh = varMabenhChinh;
			noitruPhieuravien.MabenhPhu = varMabenhPhu;
			noitruPhieuravien.MabenhBienchung = varMabenhBienchung;
			noitruPhieuravien.MabenhNguyennhan = varMabenhNguyennhan;
			noitruPhieuravien.MabenhGiaiphau = varMabenhGiaiphau;
			noitruPhieuravien.PhuhopChandoanlamsang = varPhuhopChandoanlamsang;
			noitruPhieuravien.TthaiIn = varTthaiIn;
			noitruPhieuravien.NgayCapgiayravien = varNgayCapgiayravien;
			noitruPhieuravien.NgayTronvien = varNgayTronvien;
			noitruPhieuravien.MaLydotronvien = varMaLydotronvien;
			noitruPhieuravien.NgayRavien = varNgayRavien;
			noitruPhieuravien.NguoiTao = varNguoiTao;
			noitruPhieuravien.NgayTao = varNgayTao;
			noitruPhieuravien.NgaySua = varNgaySua;
			noitruPhieuravien.NguoiSua = varNguoiSua;
			noitruPhieuravien.MotaBenhchinh = varMotaBenhchinh;
			noitruPhieuravien.IsNew = false;
			if (HttpContext.Current != null)
			{
				noitruPhieuravien.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				noitruPhieuravien.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x1700154D RID: 5453
		// (get) Token: 0x060036C1 RID: 14017 RVA: 0x000D1314 File Offset: 0x000CF514
		public static TableSchema.TableColumn IdRavienColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[0];
			}
		}

		// Token: 0x1700154E RID: 5454
		// (get) Token: 0x060036C2 RID: 14018 RVA: 0x000D1338 File Offset: 0x000CF538
		public static TableSchema.TableColumn SophieuRavienColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[1];
			}
		}

		// Token: 0x1700154F RID: 5455
		// (get) Token: 0x060036C3 RID: 14019 RVA: 0x000D135C File Offset: 0x000CF55C
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[2];
			}
		}

		// Token: 0x17001550 RID: 5456
		// (get) Token: 0x060036C4 RID: 14020 RVA: 0x000D1380 File Offset: 0x000CF580
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[3];
			}
		}

		// Token: 0x17001551 RID: 5457
		// (get) Token: 0x060036C5 RID: 14021 RVA: 0x000D13A4 File Offset: 0x000CF5A4
		public static TableSchema.TableColumn SoBenhAnColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[4];
			}
		}

		// Token: 0x17001552 RID: 5458
		// (get) Token: 0x060036C6 RID: 14022 RVA: 0x000D13C8 File Offset: 0x000CF5C8
		public static TableSchema.TableColumn IdKhoaravienColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[5];
			}
		}

		// Token: 0x17001553 RID: 5459
		// (get) Token: 0x060036C7 RID: 14023 RVA: 0x000D13EC File Offset: 0x000CF5EC
		public static TableSchema.TableColumn IdKhoanoitruColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[6];
			}
		}

		// Token: 0x17001554 RID: 5460
		// (get) Token: 0x060036C8 RID: 14024 RVA: 0x000D1410 File Offset: 0x000CF610
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[7];
			}
		}

		// Token: 0x17001555 RID: 5461
		// (get) Token: 0x060036C9 RID: 14025 RVA: 0x000D1434 File Offset: 0x000CF634
		public static TableSchema.TableColumn TongsongayDieutriColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[8];
			}
		}

		// Token: 0x17001556 RID: 5462
		// (get) Token: 0x060036CA RID: 14026 RVA: 0x000D1458 File Offset: 0x000CF658
		public static TableSchema.TableColumn PhuongphapDieutriColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[9];
			}
		}

		// Token: 0x17001557 RID: 5463
		// (get) Token: 0x060036CB RID: 14027 RVA: 0x000D147C File Offset: 0x000CF67C
		public static TableSchema.TableColumn YkienDexuatColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[10];
			}
		}

		// Token: 0x17001558 RID: 5464
		// (get) Token: 0x060036CC RID: 14028 RVA: 0x000D14A0 File Offset: 0x000CF6A0
		public static TableSchema.TableColumn LoidanBacsiColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[11];
			}
		}

		// Token: 0x17001559 RID: 5465
		// (get) Token: 0x060036CD RID: 14029 RVA: 0x000D14C4 File Offset: 0x000CF6C4
		public static TableSchema.TableColumn MaKquaDieutriColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[12];
			}
		}

		// Token: 0x1700155A RID: 5466
		// (get) Token: 0x060036CE RID: 14030 RVA: 0x000D14E8 File Offset: 0x000CF6E8
		public static TableSchema.TableColumn MaKieuchuyenvienColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[13];
			}
		}

		// Token: 0x1700155B RID: 5467
		// (get) Token: 0x060036CF RID: 14031 RVA: 0x000D150C File Offset: 0x000CF70C
		public static TableSchema.TableColumn MaTinhtrangravienColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[14];
			}
		}

		// Token: 0x1700155C RID: 5468
		// (get) Token: 0x060036D0 RID: 14032 RVA: 0x000D1530 File Offset: 0x000CF730
		public static TableSchema.TableColumn IdBenhvienDiColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[15];
			}
		}

		// Token: 0x1700155D RID: 5469
		// (get) Token: 0x060036D1 RID: 14033 RVA: 0x000D1554 File Offset: 0x000CF754
		public static TableSchema.TableColumn TrangthaiChuyenvienColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[16];
			}
		}

		// Token: 0x1700155E RID: 5470
		// (get) Token: 0x060036D2 RID: 14034 RVA: 0x000D1578 File Offset: 0x000CF778
		public static TableSchema.TableColumn IdBacsiChuyenvienColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[17];
			}
		}

		// Token: 0x1700155F RID: 5471
		// (get) Token: 0x060036D3 RID: 14035 RVA: 0x000D159C File Offset: 0x000CF79C
		public static TableSchema.TableColumn MabenhChinhColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[18];
			}
		}

		// Token: 0x17001560 RID: 5472
		// (get) Token: 0x060036D4 RID: 14036 RVA: 0x000D15C0 File Offset: 0x000CF7C0
		public static TableSchema.TableColumn MabenhPhuColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[19];
			}
		}

		// Token: 0x17001561 RID: 5473
		// (get) Token: 0x060036D5 RID: 14037 RVA: 0x000D15E4 File Offset: 0x000CF7E4
		public static TableSchema.TableColumn MabenhBienchungColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[20];
			}
		}

		// Token: 0x17001562 RID: 5474
		// (get) Token: 0x060036D6 RID: 14038 RVA: 0x000D1608 File Offset: 0x000CF808
		public static TableSchema.TableColumn MabenhNguyennhanColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[21];
			}
		}

		// Token: 0x17001563 RID: 5475
		// (get) Token: 0x060036D7 RID: 14039 RVA: 0x000D162C File Offset: 0x000CF82C
		public static TableSchema.TableColumn MabenhGiaiphauColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[22];
			}
		}

		// Token: 0x17001564 RID: 5476
		// (get) Token: 0x060036D8 RID: 14040 RVA: 0x000D1650 File Offset: 0x000CF850
		public static TableSchema.TableColumn PhuhopChandoanlamsangColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[23];
			}
		}

		// Token: 0x17001565 RID: 5477
		// (get) Token: 0x060036D9 RID: 14041 RVA: 0x000D1674 File Offset: 0x000CF874
		public static TableSchema.TableColumn TthaiInColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[24];
			}
		}

		// Token: 0x17001566 RID: 5478
		// (get) Token: 0x060036DA RID: 14042 RVA: 0x000D1698 File Offset: 0x000CF898
		public static TableSchema.TableColumn NgayCapgiayravienColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[25];
			}
		}

		// Token: 0x17001567 RID: 5479
		// (get) Token: 0x060036DB RID: 14043 RVA: 0x000D16BC File Offset: 0x000CF8BC
		public static TableSchema.TableColumn NgayTronvienColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[26];
			}
		}

		// Token: 0x17001568 RID: 5480
		// (get) Token: 0x060036DC RID: 14044 RVA: 0x000D16E0 File Offset: 0x000CF8E0
		public static TableSchema.TableColumn MaLydotronvienColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[27];
			}
		}

		// Token: 0x17001569 RID: 5481
		// (get) Token: 0x060036DD RID: 14045 RVA: 0x000D1704 File Offset: 0x000CF904
		public static TableSchema.TableColumn NgayRavienColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[28];
			}
		}

		// Token: 0x1700156A RID: 5482
		// (get) Token: 0x060036DE RID: 14046 RVA: 0x000D1728 File Offset: 0x000CF928
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[29];
			}
		}

		// Token: 0x1700156B RID: 5483
		// (get) Token: 0x060036DF RID: 14047 RVA: 0x000D174C File Offset: 0x000CF94C
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[30];
			}
		}

		// Token: 0x1700156C RID: 5484
		// (get) Token: 0x060036E0 RID: 14048 RVA: 0x000D1770 File Offset: 0x000CF970
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[31];
			}
		}

		// Token: 0x1700156D RID: 5485
		// (get) Token: 0x060036E1 RID: 14049 RVA: 0x000D1794 File Offset: 0x000CF994
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[32];
			}
		}

		// Token: 0x1700156E RID: 5486
		// (get) Token: 0x060036E2 RID: 14050 RVA: 0x000D17B8 File Offset: 0x000CF9B8
		public static TableSchema.TableColumn MotaBenhchinhColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[33];
			}
		}

		// Token: 0x060036E3 RID: 14051 RVA: 0x000D17DC File Offset: 0x000CF9DC
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060036E4 RID: 14052 RVA: 0x000D17F4 File Offset: 0x000CF9F4
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060036E5 RID: 14053 RVA: 0x000D180C File Offset: 0x000CFA0C
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060036E6 RID: 14054 RVA: 0x000D1814 File Offset: 0x000CFA14
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060036E7 RID: 14055 RVA: 0x000D181D File Offset: 0x000CFA1D
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060036E8 RID: 14056 RVA: 0x000D1826 File Offset: 0x000CFA26
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060036E9 RID: 14057 RVA: 0x000D1830 File Offset: 0x000CFA30
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060036EA RID: 14058 RVA: 0x000D1848 File Offset: 0x000CFA48
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060036EB RID: 14059 RVA: 0x000D1860 File Offset: 0x000CFA60
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060036EC RID: 14060 RVA: 0x000D1878 File Offset: 0x000CFA78
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060036ED RID: 14061 RVA: 0x000D1890 File Offset: 0x000CFA90
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060036EE RID: 14062 RVA: 0x000D18A8 File Offset: 0x000CFAA8
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060036EF RID: 14063 RVA: 0x000D18BF File Offset: 0x000CFABF
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060036F0 RID: 14064 RVA: 0x000D18C7 File Offset: 0x000CFAC7
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060036F1 RID: 14065 RVA: 0x000D18CF File Offset: 0x000CFACF
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060036F2 RID: 14066 RVA: 0x000D18D8 File Offset: 0x000CFAD8
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060036F3 RID: 14067 RVA: 0x000D18F0 File Offset: 0x000CFAF0
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060036F4 RID: 14068 RVA: 0x000D1908 File Offset: 0x000CFB08
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060036F5 RID: 14069 RVA: 0x000D1920 File Offset: 0x000CFB20
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060036F6 RID: 14070 RVA: 0x000D1937 File Offset: 0x000CFB37
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060036F7 RID: 14071 RVA: 0x000D1944 File Offset: 0x000CFB44
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060036F8 RID: 14072 RVA: 0x000D195C File Offset: 0x000CFB5C
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060036F9 RID: 14073 RVA: 0x000D1974 File Offset: 0x000CFB74
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060036FA RID: 14074 RVA: 0x000D198C File Offset: 0x000CFB8C
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060036FB RID: 14075 RVA: 0x000D19A4 File Offset: 0x000CFBA4
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060036FC RID: 14076 RVA: 0x000D19BC File Offset: 0x000CFBBC
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060036FD RID: 14077 RVA: 0x000D19C8 File Offset: 0x000CFBC8
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060036FE RID: 14078 RVA: 0x000D19DF File Offset: 0x000CFBDF
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060036FF RID: 14079 RVA: 0x000D19E8 File Offset: 0x000CFBE8
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06003700 RID: 14080 RVA: 0x000D19F4 File Offset: 0x000CFBF4
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06003701 RID: 14081 RVA: 0x000D1A0B File Offset: 0x000CFC0B
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06003702 RID: 14082 RVA: 0x000D1A13 File Offset: 0x000CFC13
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06003703 RID: 14083 RVA: 0x000D1A1B File Offset: 0x000CFC1B
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06003704 RID: 14084 RVA: 0x000D1A24 File Offset: 0x000CFC24
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06003705 RID: 14085 RVA: 0x000D1A3B File Offset: 0x000CFC3B
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06003706 RID: 14086 RVA: 0x000D1A44 File Offset: 0x000CFC44
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06003707 RID: 14087 RVA: 0x000D1A5B File Offset: 0x000CFC5B
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06003708 RID: 14088 RVA: 0x000D1A64 File Offset: 0x000CFC64
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06003709 RID: 14089 RVA: 0x000D1A7C File Offset: 0x000CFC7C
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x0600370A RID: 14090 RVA: 0x000D1A94 File Offset: 0x000CFC94
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000194 RID: 404
		public struct Columns
		{
			// Token: 0x04000B74 RID: 2932
			public static string IdRavien = "id_ravien";

			// Token: 0x04000B75 RID: 2933
			public static string SophieuRavien = "sophieu_ravien";

			// Token: 0x04000B76 RID: 2934
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x04000B77 RID: 2935
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x04000B78 RID: 2936
			public static string SoBenhAn = "so_benh_an";

			// Token: 0x04000B79 RID: 2937
			public static string IdKhoaravien = "id_khoaravien";

			// Token: 0x04000B7A RID: 2938
			public static string IdKhoanoitru = "id_khoanoitru";

			// Token: 0x04000B7B RID: 2939
			public static string TrangThai = "trang_thai";

			// Token: 0x04000B7C RID: 2940
			public static string TongsongayDieutri = "tongsongay_dieutri";

			// Token: 0x04000B7D RID: 2941
			public static string PhuongphapDieutri = "phuongphap_dieutri";

			// Token: 0x04000B7E RID: 2942
			public static string YkienDexuat = "ykien_dexuat";

			// Token: 0x04000B7F RID: 2943
			public static string LoidanBacsi = "loidan_bacsi";

			// Token: 0x04000B80 RID: 2944
			public static string MaKquaDieutri = "ma_kqua_dieutri";

			// Token: 0x04000B81 RID: 2945
			public static string MaKieuchuyenvien = "ma_kieuchuyenvien";

			// Token: 0x04000B82 RID: 2946
			public static string MaTinhtrangravien = "ma_tinhtrangravien";

			// Token: 0x04000B83 RID: 2947
			public static string IdBenhvienDi = "id_benhvien_di";

			// Token: 0x04000B84 RID: 2948
			public static string TrangthaiChuyenvien = "trangthai_chuyenvien";

			// Token: 0x04000B85 RID: 2949
			public static string IdBacsiChuyenvien = "id_bacsi_chuyenvien";

			// Token: 0x04000B86 RID: 2950
			public static string MabenhChinh = "mabenh_chinh";

			// Token: 0x04000B87 RID: 2951
			public static string MabenhPhu = "mabenh_phu";

			// Token: 0x04000B88 RID: 2952
			public static string MabenhBienchung = "mabenh_bienchung";

			// Token: 0x04000B89 RID: 2953
			public static string MabenhNguyennhan = "mabenh_nguyennhan";

			// Token: 0x04000B8A RID: 2954
			public static string MabenhGiaiphau = "mabenh_giaiphau";

			// Token: 0x04000B8B RID: 2955
			public static string PhuhopChandoanlamsang = "phuhop_chandoanlamsang";

			// Token: 0x04000B8C RID: 2956
			public static string TthaiIn = "tthai_in";

			// Token: 0x04000B8D RID: 2957
			public static string NgayCapgiayravien = "ngay_capgiayravien";

			// Token: 0x04000B8E RID: 2958
			public static string NgayTronvien = "ngay_tronvien";

			// Token: 0x04000B8F RID: 2959
			public static string MaLydotronvien = "ma_lydotronvien";

			// Token: 0x04000B90 RID: 2960
			public static string NgayRavien = "ngay_ravien";

			// Token: 0x04000B91 RID: 2961
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000B92 RID: 2962
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000B93 RID: 2963
			public static string NgaySua = "ngay_sua";

			// Token: 0x04000B94 RID: 2964
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000B95 RID: 2965
			public static string MotaBenhchinh = "mota_benhchinh";
		}
	}
}
