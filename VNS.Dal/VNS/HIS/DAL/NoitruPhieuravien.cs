using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200010B RID: 267
	[Serializable]
	public class NoitruPhieuravien : ActiveRecord<NoitruPhieuravien>, IActiveRecord, IRecordBase
	{
		// Token: 0x060022E7 RID: 8935 RVA: 0x000849D0 File Offset: 0x00082BD0
		public NoitruPhieuravien()
		{
			NoitruPhieuravien.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060022E8 RID: 8936 RVA: 0x000849EF File Offset: 0x00082BEF
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060022E9 RID: 8937 RVA: 0x000849FC File Offset: 0x00082BFC
		public NoitruPhieuravien(bool useDatabaseDefaults)
		{
			NoitruPhieuravien.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060022EA RID: 8938 RVA: 0x00084A2E File Offset: 0x00082C2E
		public NoitruPhieuravien(object keyID)
		{
			NoitruPhieuravien.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060022EB RID: 8939 RVA: 0x00084A4E File Offset: 0x00082C4E
		public NoitruPhieuravien(string columnName, object columnValue)
		{
			NoitruPhieuravien.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060022EC RID: 8940 RVA: 0x00084A6F File Offset: 0x00082C6F
		protected static void SetSQLProps()
		{
			NoitruPhieuravien.GetTableSchema();
		}

		// Token: 0x060022ED RID: 8941 RVA: 0x00084A78 File Offset: 0x00082C78
		public static Query CreateQuery()
		{
			return new Query(NoitruPhieuravien.Schema);
		}

		// Token: 0x17000D64 RID: 3428
		// (get) Token: 0x060022EE RID: 8942 RVA: 0x00084A94 File Offset: 0x00082C94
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

		// Token: 0x060022EF RID: 8943 RVA: 0x00084AC0 File Offset: 0x00082CC0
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
				RecordBase<NoitruPhieuravien>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("noitru_phieuravien", table);
			}
		}

		// Token: 0x17000D65 RID: 3429
		// (get) Token: 0x060022F0 RID: 8944 RVA: 0x00085B38 File Offset: 0x00083D38
		// (set) Token: 0x060022F1 RID: 8945 RVA: 0x00085B55 File Offset: 0x00083D55
		[Bindable(true)]
		[XmlAttribute("IdRavien")]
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

		// Token: 0x17000D66 RID: 3430
		// (get) Token: 0x060022F2 RID: 8946 RVA: 0x00085B6C File Offset: 0x00083D6C
		// (set) Token: 0x060022F3 RID: 8947 RVA: 0x00085B89 File Offset: 0x00083D89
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

		// Token: 0x17000D67 RID: 3431
		// (get) Token: 0x060022F4 RID: 8948 RVA: 0x00085B9C File Offset: 0x00083D9C
		// (set) Token: 0x060022F5 RID: 8949 RVA: 0x00085BB9 File Offset: 0x00083DB9
		[XmlAttribute("IdBenhnhan")]
		[Bindable(true)]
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

		// Token: 0x17000D68 RID: 3432
		// (get) Token: 0x060022F6 RID: 8950 RVA: 0x00085BD0 File Offset: 0x00083DD0
		// (set) Token: 0x060022F7 RID: 8951 RVA: 0x00085BED File Offset: 0x00083DED
		[Bindable(true)]
		[XmlAttribute("MaLuotkham")]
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

		// Token: 0x17000D69 RID: 3433
		// (get) Token: 0x060022F8 RID: 8952 RVA: 0x00085C00 File Offset: 0x00083E00
		// (set) Token: 0x060022F9 RID: 8953 RVA: 0x00085C1D File Offset: 0x00083E1D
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

		// Token: 0x17000D6A RID: 3434
		// (get) Token: 0x060022FA RID: 8954 RVA: 0x00085C34 File Offset: 0x00083E34
		// (set) Token: 0x060022FB RID: 8955 RVA: 0x00085C51 File Offset: 0x00083E51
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

		// Token: 0x17000D6B RID: 3435
		// (get) Token: 0x060022FC RID: 8956 RVA: 0x00085C68 File Offset: 0x00083E68
		// (set) Token: 0x060022FD RID: 8957 RVA: 0x00085C85 File Offset: 0x00083E85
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

		// Token: 0x17000D6C RID: 3436
		// (get) Token: 0x060022FE RID: 8958 RVA: 0x00085C9C File Offset: 0x00083E9C
		// (set) Token: 0x060022FF RID: 8959 RVA: 0x00085CB9 File Offset: 0x00083EB9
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

		// Token: 0x17000D6D RID: 3437
		// (get) Token: 0x06002300 RID: 8960 RVA: 0x00085CD0 File Offset: 0x00083ED0
		// (set) Token: 0x06002301 RID: 8961 RVA: 0x00085CED File Offset: 0x00083EED
		[Bindable(true)]
		[XmlAttribute("TongsongayDieutri")]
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

		// Token: 0x17000D6E RID: 3438
		// (get) Token: 0x06002302 RID: 8962 RVA: 0x00085D04 File Offset: 0x00083F04
		// (set) Token: 0x06002303 RID: 8963 RVA: 0x00085D21 File Offset: 0x00083F21
		[XmlAttribute("PhuongphapDieutri")]
		[Bindable(true)]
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

		// Token: 0x17000D6F RID: 3439
		// (get) Token: 0x06002304 RID: 8964 RVA: 0x00085D34 File Offset: 0x00083F34
		// (set) Token: 0x06002305 RID: 8965 RVA: 0x00085D51 File Offset: 0x00083F51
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

		// Token: 0x17000D70 RID: 3440
		// (get) Token: 0x06002306 RID: 8966 RVA: 0x00085D64 File Offset: 0x00083F64
		// (set) Token: 0x06002307 RID: 8967 RVA: 0x00085D81 File Offset: 0x00083F81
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

		// Token: 0x17000D71 RID: 3441
		// (get) Token: 0x06002308 RID: 8968 RVA: 0x00085D94 File Offset: 0x00083F94
		// (set) Token: 0x06002309 RID: 8969 RVA: 0x00085DB1 File Offset: 0x00083FB1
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

		// Token: 0x17000D72 RID: 3442
		// (get) Token: 0x0600230A RID: 8970 RVA: 0x00085DC4 File Offset: 0x00083FC4
		// (set) Token: 0x0600230B RID: 8971 RVA: 0x00085DE1 File Offset: 0x00083FE1
		[Bindable(true)]
		[XmlAttribute("MaKieuchuyenvien")]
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

		// Token: 0x17000D73 RID: 3443
		// (get) Token: 0x0600230C RID: 8972 RVA: 0x00085DF4 File Offset: 0x00083FF4
		// (set) Token: 0x0600230D RID: 8973 RVA: 0x00085E11 File Offset: 0x00084011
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

		// Token: 0x17000D74 RID: 3444
		// (get) Token: 0x0600230E RID: 8974 RVA: 0x00085E24 File Offset: 0x00084024
		// (set) Token: 0x0600230F RID: 8975 RVA: 0x00085E41 File Offset: 0x00084041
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

		// Token: 0x17000D75 RID: 3445
		// (get) Token: 0x06002310 RID: 8976 RVA: 0x00085E58 File Offset: 0x00084058
		// (set) Token: 0x06002311 RID: 8977 RVA: 0x00085E75 File Offset: 0x00084075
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

		// Token: 0x17000D76 RID: 3446
		// (get) Token: 0x06002312 RID: 8978 RVA: 0x00085E8C File Offset: 0x0008408C
		// (set) Token: 0x06002313 RID: 8979 RVA: 0x00085EA9 File Offset: 0x000840A9
		[XmlAttribute("IdBacsiChuyenvien")]
		[Bindable(true)]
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

		// Token: 0x17000D77 RID: 3447
		// (get) Token: 0x06002314 RID: 8980 RVA: 0x00085EC0 File Offset: 0x000840C0
		// (set) Token: 0x06002315 RID: 8981 RVA: 0x00085EDD File Offset: 0x000840DD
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

		// Token: 0x17000D78 RID: 3448
		// (get) Token: 0x06002316 RID: 8982 RVA: 0x00085EF0 File Offset: 0x000840F0
		// (set) Token: 0x06002317 RID: 8983 RVA: 0x00085F0D File Offset: 0x0008410D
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

		// Token: 0x17000D79 RID: 3449
		// (get) Token: 0x06002318 RID: 8984 RVA: 0x00085F20 File Offset: 0x00084120
		// (set) Token: 0x06002319 RID: 8985 RVA: 0x00085F3D File Offset: 0x0008413D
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

		// Token: 0x17000D7A RID: 3450
		// (get) Token: 0x0600231A RID: 8986 RVA: 0x00085F50 File Offset: 0x00084150
		// (set) Token: 0x0600231B RID: 8987 RVA: 0x00085F6D File Offset: 0x0008416D
		[Bindable(true)]
		[XmlAttribute("MabenhNguyennhan")]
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

		// Token: 0x17000D7B RID: 3451
		// (get) Token: 0x0600231C RID: 8988 RVA: 0x00085F80 File Offset: 0x00084180
		// (set) Token: 0x0600231D RID: 8989 RVA: 0x00085F9D File Offset: 0x0008419D
		[Bindable(true)]
		[XmlAttribute("MabenhGiaiphau")]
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

		// Token: 0x17000D7C RID: 3452
		// (get) Token: 0x0600231E RID: 8990 RVA: 0x00085FB0 File Offset: 0x000841B0
		// (set) Token: 0x0600231F RID: 8991 RVA: 0x00085FCD File Offset: 0x000841CD
		[XmlAttribute("PhuhopChandoanlamsang")]
		[Bindable(true)]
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

		// Token: 0x17000D7D RID: 3453
		// (get) Token: 0x06002320 RID: 8992 RVA: 0x00085FE4 File Offset: 0x000841E4
		// (set) Token: 0x06002321 RID: 8993 RVA: 0x00086001 File Offset: 0x00084201
		[Bindable(true)]
		[XmlAttribute("TthaiIn")]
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

		// Token: 0x17000D7E RID: 3454
		// (get) Token: 0x06002322 RID: 8994 RVA: 0x00086018 File Offset: 0x00084218
		// (set) Token: 0x06002323 RID: 8995 RVA: 0x00086035 File Offset: 0x00084235
		[XmlAttribute("NgayCapgiayravien")]
		[Bindable(true)]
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

		// Token: 0x17000D7F RID: 3455
		// (get) Token: 0x06002324 RID: 8996 RVA: 0x0008604C File Offset: 0x0008424C
		// (set) Token: 0x06002325 RID: 8997 RVA: 0x00086069 File Offset: 0x00084269
		[Bindable(true)]
		[XmlAttribute("NgayTronvien")]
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

		// Token: 0x17000D80 RID: 3456
		// (get) Token: 0x06002326 RID: 8998 RVA: 0x00086080 File Offset: 0x00084280
		// (set) Token: 0x06002327 RID: 8999 RVA: 0x0008609D File Offset: 0x0008429D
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

		// Token: 0x17000D81 RID: 3457
		// (get) Token: 0x06002328 RID: 9000 RVA: 0x000860B0 File Offset: 0x000842B0
		// (set) Token: 0x06002329 RID: 9001 RVA: 0x000860CD File Offset: 0x000842CD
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

		// Token: 0x17000D82 RID: 3458
		// (get) Token: 0x0600232A RID: 9002 RVA: 0x000860E4 File Offset: 0x000842E4
		// (set) Token: 0x0600232B RID: 9003 RVA: 0x00086101 File Offset: 0x00084301
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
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

		// Token: 0x17000D83 RID: 3459
		// (get) Token: 0x0600232C RID: 9004 RVA: 0x00086114 File Offset: 0x00084314
		// (set) Token: 0x0600232D RID: 9005 RVA: 0x00086131 File Offset: 0x00084331
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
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

		// Token: 0x17000D84 RID: 3460
		// (get) Token: 0x0600232E RID: 9006 RVA: 0x00086148 File Offset: 0x00084348
		// (set) Token: 0x0600232F RID: 9007 RVA: 0x00086165 File Offset: 0x00084365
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

		// Token: 0x17000D85 RID: 3461
		// (get) Token: 0x06002330 RID: 9008 RVA: 0x0008617C File Offset: 0x0008437C
		// (set) Token: 0x06002331 RID: 9009 RVA: 0x00086199 File Offset: 0x00084399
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

		// Token: 0x06002332 RID: 9010 RVA: 0x000861AC File Offset: 0x000843AC
		public static void Insert(string varSophieuRavien, long? varIdBenhnhan, string varMaLuotkham, int? varSoBenhAn, int? varIdKhoaravien, int? varIdKhoanoitru, byte? varTrangThai, int varTongsongayDieutri, string varPhuongphapDieutri, string varYkienDexuat, string varLoidanBacsi, string varMaKquaDieutri, string varMaKieuchuyenvien, string varMaTinhtrangravien, short? varIdBenhvienDi, byte varTrangthaiChuyenvien, short? varIdBacsiChuyenvien, string varMabenhChinh, string varMabenhPhu, string varMabenhBienchung, string varMabenhNguyennhan, string varMabenhGiaiphau, byte varPhuhopChandoanlamsang, byte? varTthaiIn, DateTime? varNgayCapgiayravien, DateTime? varNgayTronvien, string varMaLydotronvien, DateTime varNgayRavien, string varNguoiTao, DateTime varNgayTao, DateTime? varNgaySua, string varNguoiSua)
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
			if (HttpContext.Current != null)
			{
				noitruPhieuravien.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				noitruPhieuravien.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06002333 RID: 9011 RVA: 0x0008631C File Offset: 0x0008451C
		public static void Update(long varIdRavien, string varSophieuRavien, long? varIdBenhnhan, string varMaLuotkham, int? varSoBenhAn, int? varIdKhoaravien, int? varIdKhoanoitru, byte? varTrangThai, int varTongsongayDieutri, string varPhuongphapDieutri, string varYkienDexuat, string varLoidanBacsi, string varMaKquaDieutri, string varMaKieuchuyenvien, string varMaTinhtrangravien, short? varIdBenhvienDi, byte varTrangthaiChuyenvien, short? varIdBacsiChuyenvien, string varMabenhChinh, string varMabenhPhu, string varMabenhBienchung, string varMabenhNguyennhan, string varMabenhGiaiphau, byte varPhuhopChandoanlamsang, byte? varTthaiIn, DateTime? varNgayCapgiayravien, DateTime? varNgayTronvien, string varMaLydotronvien, DateTime varNgayRavien, string varNguoiTao, DateTime varNgayTao, DateTime? varNgaySua, string varNguoiSua)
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

		// Token: 0x17000D86 RID: 3462
		// (get) Token: 0x06002334 RID: 9012 RVA: 0x0008649C File Offset: 0x0008469C
		public static TableSchema.TableColumn IdRavienColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[0];
			}
		}

		// Token: 0x17000D87 RID: 3463
		// (get) Token: 0x06002335 RID: 9013 RVA: 0x000864C0 File Offset: 0x000846C0
		public static TableSchema.TableColumn SophieuRavienColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[1];
			}
		}

		// Token: 0x17000D88 RID: 3464
		// (get) Token: 0x06002336 RID: 9014 RVA: 0x000864E4 File Offset: 0x000846E4
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[2];
			}
		}

		// Token: 0x17000D89 RID: 3465
		// (get) Token: 0x06002337 RID: 9015 RVA: 0x00086508 File Offset: 0x00084708
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[3];
			}
		}

		// Token: 0x17000D8A RID: 3466
		// (get) Token: 0x06002338 RID: 9016 RVA: 0x0008652C File Offset: 0x0008472C
		public static TableSchema.TableColumn SoBenhAnColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[4];
			}
		}

		// Token: 0x17000D8B RID: 3467
		// (get) Token: 0x06002339 RID: 9017 RVA: 0x00086550 File Offset: 0x00084750
		public static TableSchema.TableColumn IdKhoaravienColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[5];
			}
		}

		// Token: 0x17000D8C RID: 3468
		// (get) Token: 0x0600233A RID: 9018 RVA: 0x00086574 File Offset: 0x00084774
		public static TableSchema.TableColumn IdKhoanoitruColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[6];
			}
		}

		// Token: 0x17000D8D RID: 3469
		// (get) Token: 0x0600233B RID: 9019 RVA: 0x00086598 File Offset: 0x00084798
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[7];
			}
		}

		// Token: 0x17000D8E RID: 3470
		// (get) Token: 0x0600233C RID: 9020 RVA: 0x000865BC File Offset: 0x000847BC
		public static TableSchema.TableColumn TongsongayDieutriColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[8];
			}
		}

		// Token: 0x17000D8F RID: 3471
		// (get) Token: 0x0600233D RID: 9021 RVA: 0x000865E0 File Offset: 0x000847E0
		public static TableSchema.TableColumn PhuongphapDieutriColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[9];
			}
		}

		// Token: 0x17000D90 RID: 3472
		// (get) Token: 0x0600233E RID: 9022 RVA: 0x00086604 File Offset: 0x00084804
		public static TableSchema.TableColumn YkienDexuatColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[10];
			}
		}

		// Token: 0x17000D91 RID: 3473
		// (get) Token: 0x0600233F RID: 9023 RVA: 0x00086628 File Offset: 0x00084828
		public static TableSchema.TableColumn LoidanBacsiColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[11];
			}
		}

		// Token: 0x17000D92 RID: 3474
		// (get) Token: 0x06002340 RID: 9024 RVA: 0x0008664C File Offset: 0x0008484C
		public static TableSchema.TableColumn MaKquaDieutriColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[12];
			}
		}

		// Token: 0x17000D93 RID: 3475
		// (get) Token: 0x06002341 RID: 9025 RVA: 0x00086670 File Offset: 0x00084870
		public static TableSchema.TableColumn MaKieuchuyenvienColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[13];
			}
		}

		// Token: 0x17000D94 RID: 3476
		// (get) Token: 0x06002342 RID: 9026 RVA: 0x00086694 File Offset: 0x00084894
		public static TableSchema.TableColumn MaTinhtrangravienColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[14];
			}
		}

		// Token: 0x17000D95 RID: 3477
		// (get) Token: 0x06002343 RID: 9027 RVA: 0x000866B8 File Offset: 0x000848B8
		public static TableSchema.TableColumn IdBenhvienDiColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[15];
			}
		}

		// Token: 0x17000D96 RID: 3478
		// (get) Token: 0x06002344 RID: 9028 RVA: 0x000866DC File Offset: 0x000848DC
		public static TableSchema.TableColumn TrangthaiChuyenvienColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[16];
			}
		}

		// Token: 0x17000D97 RID: 3479
		// (get) Token: 0x06002345 RID: 9029 RVA: 0x00086700 File Offset: 0x00084900
		public static TableSchema.TableColumn IdBacsiChuyenvienColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[17];
			}
		}

		// Token: 0x17000D98 RID: 3480
		// (get) Token: 0x06002346 RID: 9030 RVA: 0x00086724 File Offset: 0x00084924
		public static TableSchema.TableColumn MabenhChinhColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[18];
			}
		}

		// Token: 0x17000D99 RID: 3481
		// (get) Token: 0x06002347 RID: 9031 RVA: 0x00086748 File Offset: 0x00084948
		public static TableSchema.TableColumn MabenhPhuColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[19];
			}
		}

		// Token: 0x17000D9A RID: 3482
		// (get) Token: 0x06002348 RID: 9032 RVA: 0x0008676C File Offset: 0x0008496C
		public static TableSchema.TableColumn MabenhBienchungColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[20];
			}
		}

		// Token: 0x17000D9B RID: 3483
		// (get) Token: 0x06002349 RID: 9033 RVA: 0x00086790 File Offset: 0x00084990
		public static TableSchema.TableColumn MabenhNguyennhanColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[21];
			}
		}

		// Token: 0x17000D9C RID: 3484
		// (get) Token: 0x0600234A RID: 9034 RVA: 0x000867B4 File Offset: 0x000849B4
		public static TableSchema.TableColumn MabenhGiaiphauColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[22];
			}
		}

		// Token: 0x17000D9D RID: 3485
		// (get) Token: 0x0600234B RID: 9035 RVA: 0x000867D8 File Offset: 0x000849D8
		public static TableSchema.TableColumn PhuhopChandoanlamsangColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[23];
			}
		}

		// Token: 0x17000D9E RID: 3486
		// (get) Token: 0x0600234C RID: 9036 RVA: 0x000867FC File Offset: 0x000849FC
		public static TableSchema.TableColumn TthaiInColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[24];
			}
		}

		// Token: 0x17000D9F RID: 3487
		// (get) Token: 0x0600234D RID: 9037 RVA: 0x00086820 File Offset: 0x00084A20
		public static TableSchema.TableColumn NgayCapgiayravienColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[25];
			}
		}

		// Token: 0x17000DA0 RID: 3488
		// (get) Token: 0x0600234E RID: 9038 RVA: 0x00086844 File Offset: 0x00084A44
		public static TableSchema.TableColumn NgayTronvienColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[26];
			}
		}

		// Token: 0x17000DA1 RID: 3489
		// (get) Token: 0x0600234F RID: 9039 RVA: 0x00086868 File Offset: 0x00084A68
		public static TableSchema.TableColumn MaLydotronvienColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[27];
			}
		}

		// Token: 0x17000DA2 RID: 3490
		// (get) Token: 0x06002350 RID: 9040 RVA: 0x0008688C File Offset: 0x00084A8C
		public static TableSchema.TableColumn NgayRavienColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[28];
			}
		}

		// Token: 0x17000DA3 RID: 3491
		// (get) Token: 0x06002351 RID: 9041 RVA: 0x000868B0 File Offset: 0x00084AB0
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[29];
			}
		}

		// Token: 0x17000DA4 RID: 3492
		// (get) Token: 0x06002352 RID: 9042 RVA: 0x000868D4 File Offset: 0x00084AD4
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[30];
			}
		}

		// Token: 0x17000DA5 RID: 3493
		// (get) Token: 0x06002353 RID: 9043 RVA: 0x000868F8 File Offset: 0x00084AF8
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[31];
			}
		}

		// Token: 0x17000DA6 RID: 3494
		// (get) Token: 0x06002354 RID: 9044 RVA: 0x0008691C File Offset: 0x00084B1C
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return NoitruPhieuravien.Schema.Columns[32];
			}
		}

		// Token: 0x06002355 RID: 9045 RVA: 0x00086940 File Offset: 0x00084B40
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06002356 RID: 9046 RVA: 0x00086958 File Offset: 0x00084B58
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06002357 RID: 9047 RVA: 0x00086970 File Offset: 0x00084B70
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06002358 RID: 9048 RVA: 0x00086978 File Offset: 0x00084B78
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002359 RID: 9049 RVA: 0x00086981 File Offset: 0x00084B81
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600235A RID: 9050 RVA: 0x0008698A File Offset: 0x00084B8A
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600235B RID: 9051 RVA: 0x00086994 File Offset: 0x00084B94
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x0600235C RID: 9052 RVA: 0x000869AC File Offset: 0x00084BAC
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x0600235D RID: 9053 RVA: 0x000869C4 File Offset: 0x00084BC4
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x0600235E RID: 9054 RVA: 0x000869DC File Offset: 0x00084BDC
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x0600235F RID: 9055 RVA: 0x000869F4 File Offset: 0x00084BF4
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06002360 RID: 9056 RVA: 0x00086A0C File Offset: 0x00084C0C
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06002361 RID: 9057 RVA: 0x00086A23 File Offset: 0x00084C23
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06002362 RID: 9058 RVA: 0x00086A2B File Offset: 0x00084C2B
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06002363 RID: 9059 RVA: 0x00086A33 File Offset: 0x00084C33
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06002364 RID: 9060 RVA: 0x00086A3C File Offset: 0x00084C3C
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06002365 RID: 9061 RVA: 0x00086A54 File Offset: 0x00084C54
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06002366 RID: 9062 RVA: 0x00086A6C File Offset: 0x00084C6C
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06002367 RID: 9063 RVA: 0x00086A84 File Offset: 0x00084C84
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06002368 RID: 9064 RVA: 0x00086A9B File Offset: 0x00084C9B
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06002369 RID: 9065 RVA: 0x00086AA8 File Offset: 0x00084CA8
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x0600236A RID: 9066 RVA: 0x00086AC0 File Offset: 0x00084CC0
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x0600236B RID: 9067 RVA: 0x00086AD8 File Offset: 0x00084CD8
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x0600236C RID: 9068 RVA: 0x00086AF0 File Offset: 0x00084CF0
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x0600236D RID: 9069 RVA: 0x00086B08 File Offset: 0x00084D08
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x0600236E RID: 9070 RVA: 0x00086B20 File Offset: 0x00084D20
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x0600236F RID: 9071 RVA: 0x00086B2C File Offset: 0x00084D2C
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06002370 RID: 9072 RVA: 0x00086B43 File Offset: 0x00084D43
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06002371 RID: 9073 RVA: 0x00086B4C File Offset: 0x00084D4C
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06002372 RID: 9074 RVA: 0x00086B58 File Offset: 0x00084D58
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06002373 RID: 9075 RVA: 0x00086B6F File Offset: 0x00084D6F
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06002374 RID: 9076 RVA: 0x00086B77 File Offset: 0x00084D77
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06002375 RID: 9077 RVA: 0x00086B7F File Offset: 0x00084D7F
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06002376 RID: 9078 RVA: 0x00086B88 File Offset: 0x00084D88
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06002377 RID: 9079 RVA: 0x00086B9F File Offset: 0x00084D9F
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06002378 RID: 9080 RVA: 0x00086BA8 File Offset: 0x00084DA8
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06002379 RID: 9081 RVA: 0x00086BBF File Offset: 0x00084DBF
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x0600237A RID: 9082 RVA: 0x00086BC8 File Offset: 0x00084DC8
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x0600237B RID: 9083 RVA: 0x00086BE0 File Offset: 0x00084DE0
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x0600237C RID: 9084 RVA: 0x00086BF8 File Offset: 0x00084DF8
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x0200010C RID: 268
		public struct Columns
		{
			// Token: 0x04000753 RID: 1875
			public static string IdRavien = "id_ravien";

			// Token: 0x04000754 RID: 1876
			public static string SophieuRavien = "sophieu_ravien";

			// Token: 0x04000755 RID: 1877
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x04000756 RID: 1878
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x04000757 RID: 1879
			public static string SoBenhAn = "so_benh_an";

			// Token: 0x04000758 RID: 1880
			public static string IdKhoaravien = "id_khoaravien";

			// Token: 0x04000759 RID: 1881
			public static string IdKhoanoitru = "id_khoanoitru";

			// Token: 0x0400075A RID: 1882
			public static string TrangThai = "trang_thai";

			// Token: 0x0400075B RID: 1883
			public static string TongsongayDieutri = "tongsongay_dieutri";

			// Token: 0x0400075C RID: 1884
			public static string PhuongphapDieutri = "phuongphap_dieutri";

			// Token: 0x0400075D RID: 1885
			public static string YkienDexuat = "ykien_dexuat";

			// Token: 0x0400075E RID: 1886
			public static string LoidanBacsi = "loidan_bacsi";

			// Token: 0x0400075F RID: 1887
			public static string MaKquaDieutri = "ma_kqua_dieutri";

			// Token: 0x04000760 RID: 1888
			public static string MaKieuchuyenvien = "ma_kieuchuyenvien";

			// Token: 0x04000761 RID: 1889
			public static string MaTinhtrangravien = "ma_tinhtrangravien";

			// Token: 0x04000762 RID: 1890
			public static string IdBenhvienDi = "id_benhvien_di";

			// Token: 0x04000763 RID: 1891
			public static string TrangthaiChuyenvien = "trangthai_chuyenvien";

			// Token: 0x04000764 RID: 1892
			public static string IdBacsiChuyenvien = "id_bacsi_chuyenvien";

			// Token: 0x04000765 RID: 1893
			public static string MabenhChinh = "mabenh_chinh";

			// Token: 0x04000766 RID: 1894
			public static string MabenhPhu = "mabenh_phu";

			// Token: 0x04000767 RID: 1895
			public static string MabenhBienchung = "mabenh_bienchung";

			// Token: 0x04000768 RID: 1896
			public static string MabenhNguyennhan = "mabenh_nguyennhan";

			// Token: 0x04000769 RID: 1897
			public static string MabenhGiaiphau = "mabenh_giaiphau";

			// Token: 0x0400076A RID: 1898
			public static string PhuhopChandoanlamsang = "phuhop_chandoanlamsang";

			// Token: 0x0400076B RID: 1899
			public static string TthaiIn = "tthai_in";

			// Token: 0x0400076C RID: 1900
			public static string NgayCapgiayravien = "ngay_capgiayravien";

			// Token: 0x0400076D RID: 1901
			public static string NgayTronvien = "ngay_tronvien";

			// Token: 0x0400076E RID: 1902
			public static string MaLydotronvien = "ma_lydotronvien";

			// Token: 0x0400076F RID: 1903
			public static string NgayRavien = "ngay_ravien";

			// Token: 0x04000770 RID: 1904
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000771 RID: 1905
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000772 RID: 1906
			public static string NgaySua = "ngay_sua";

			// Token: 0x04000773 RID: 1907
			public static string NguoiSua = "nguoi_sua";
		}
	}
}
