using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000244 RID: 580
	[Serializable]
	public class TDmucKho : ActiveRecord<TDmucKho>, IActiveRecord, IRecordBase
	{
		// Token: 0x0600483B RID: 18491 RVA: 0x001239C0 File Offset: 0x00121BC0
		public TDmucKho()
		{
			TDmucKho.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x0600483C RID: 18492 RVA: 0x001239DF File Offset: 0x00121BDF
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x0600483D RID: 18493 RVA: 0x001239EC File Offset: 0x00121BEC
		public TDmucKho(bool useDatabaseDefaults)
		{
			TDmucKho.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x0600483E RID: 18494 RVA: 0x00123A1E File Offset: 0x00121C1E
		public TDmucKho(object keyID)
		{
			TDmucKho.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x0600483F RID: 18495 RVA: 0x00123A3E File Offset: 0x00121C3E
		public TDmucKho(string columnName, object columnValue)
		{
			TDmucKho.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06004840 RID: 18496 RVA: 0x00123A5F File Offset: 0x00121C5F
		protected static void SetSQLProps()
		{
			TDmucKho.GetTableSchema();
		}

		// Token: 0x06004841 RID: 18497 RVA: 0x00123A68 File Offset: 0x00121C68
		public static Query CreateQuery()
		{
			return new Query(TDmucKho.Schema);
		}

		// Token: 0x1700189E RID: 6302
		// (get) Token: 0x06004842 RID: 18498 RVA: 0x00123A84 File Offset: 0x00121C84
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<TDmucKho>.BaseSchema == null)
				{
					TDmucKho.SetSQLProps();
				}
				return RecordBase<TDmucKho>.BaseSchema;
			}
		}

		// Token: 0x06004843 RID: 18499 RVA: 0x00123AB0 File Offset: 0x00121CB0
		private static void GetTableSchema()
		{
			if (!RecordBase<TDmucKho>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("t_dmuc_kho", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_kho";
				tableColumn.DataType = DbType.Int32;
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
				tableColumn2.ColumnName = "ma_kho";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 50;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "ten_kho";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 100;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = true;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "stt_hthi";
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
				tableColumn5.ColumnName = "kieu_kho";
				tableColumn5.DataType = DbType.String;
				tableColumn5.MaxLength = 10;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = true;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "((0))";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "kho_thuoc_vt";
				tableColumn6.DataType = DbType.String;
				tableColumn6.MaxLength = 50;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = true;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "(N'THUOC')";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "id_khoaphong";
				tableColumn7.DataType = DbType.Int16;
				tableColumn7.MaxLength = 0;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = false;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "((0))";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "mota_them";
				tableColumn8.DataType = DbType.String;
				tableColumn8.MaxLength = 255;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = true;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "la_quaythuoc";
				tableColumn9.DataType = DbType.Byte;
				tableColumn9.MaxLength = 0;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "((0))";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "ktra_ton";
				tableColumn10.DataType = DbType.Byte;
				tableColumn10.MaxLength = 0;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "((0))";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "ngay_sua";
				tableColumn11.DataType = DbType.DateTime;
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
				tableColumn12.ColumnName = "ngay_tao";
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
				tableColumn13.ColumnName = "nguoi_sua";
				tableColumn13.DataType = DbType.String;
				tableColumn13.MaxLength = 50;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = true;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				tableColumn13.DefaultSetting = "";
				tableColumn13.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "nguoi_tao";
				tableColumn14.DataType = DbType.String;
				tableColumn14.MaxLength = 50;
				tableColumn14.AutoIncrement = false;
				tableColumn14.IsNullable = true;
				tableColumn14.IsPrimaryKey = false;
				tableColumn14.IsForeignKey = false;
				tableColumn14.IsReadOnly = false;
				tableColumn14.DefaultSetting = "";
				tableColumn14.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn14);
				TableSchema.TableColumn tableColumn15 = new TableSchema.TableColumn(table);
				tableColumn15.ColumnName = "la_tuthuoc";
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
				tableColumn16.ColumnName = "loai_bnhan";
				tableColumn16.DataType = DbType.String;
				tableColumn16.MaxLength = 10;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = true;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				tableColumn16.DefaultSetting = "(N'TATCA')";
				tableColumn16.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "trang_thai";
				tableColumn17.DataType = DbType.Byte;
				tableColumn17.MaxLength = 0;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = true;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				tableColumn17.DefaultSetting = "((1))";
				tableColumn17.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "tu_tuc";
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
				tableColumn19.ColumnName = "chophep_chongia";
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
				tableColumn20.ColumnName = "kieu_biendong";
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
				tableColumn21.ColumnName = "loai_kho";
				tableColumn21.DataType = DbType.Byte;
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
				tableColumn22.ColumnName = "chophep_kedon";
				tableColumn22.DataType = DbType.Byte;
				tableColumn22.MaxLength = 0;
				tableColumn22.AutoIncrement = false;
				tableColumn22.IsNullable = true;
				tableColumn22.IsPrimaryKey = false;
				tableColumn22.IsForeignKey = false;
				tableColumn22.IsReadOnly = false;
				tableColumn22.DefaultSetting = "((1))";
				tableColumn22.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn22);
				RecordBase<TDmucKho>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("t_dmuc_kho", table);
			}
		}

		// Token: 0x1700189F RID: 6303
		// (get) Token: 0x06004844 RID: 18500 RVA: 0x001245BC File Offset: 0x001227BC
		// (set) Token: 0x06004845 RID: 18501 RVA: 0x001245D9 File Offset: 0x001227D9
		[XmlAttribute("IdKho")]
		[Bindable(true)]
		public int IdKho
		{
			get
			{
				return base.GetColumnValue<int>(TDmucKho.Columns.IdKho);
			}
			set
			{
				base.SetColumnValue(TDmucKho.Columns.IdKho, value);
			}
		}

		// Token: 0x170018A0 RID: 6304
		// (get) Token: 0x06004846 RID: 18502 RVA: 0x001245F0 File Offset: 0x001227F0
		// (set) Token: 0x06004847 RID: 18503 RVA: 0x0012460D File Offset: 0x0012280D
		[XmlAttribute("MaKho")]
		[Bindable(true)]
		public string MaKho
		{
			get
			{
				return base.GetColumnValue<string>(TDmucKho.Columns.MaKho);
			}
			set
			{
				base.SetColumnValue(TDmucKho.Columns.MaKho, value);
			}
		}

		// Token: 0x170018A1 RID: 6305
		// (get) Token: 0x06004848 RID: 18504 RVA: 0x00124620 File Offset: 0x00122820
		// (set) Token: 0x06004849 RID: 18505 RVA: 0x0012463D File Offset: 0x0012283D
		[Bindable(true)]
		[XmlAttribute("TenKho")]
		public string TenKho
		{
			get
			{
				return base.GetColumnValue<string>(TDmucKho.Columns.TenKho);
			}
			set
			{
				base.SetColumnValue(TDmucKho.Columns.TenKho, value);
			}
		}

		// Token: 0x170018A2 RID: 6306
		// (get) Token: 0x0600484A RID: 18506 RVA: 0x00124650 File Offset: 0x00122850
		// (set) Token: 0x0600484B RID: 18507 RVA: 0x0012466D File Offset: 0x0012286D
		[Bindable(true)]
		[XmlAttribute("SttHthi")]
		public int? SttHthi
		{
			get
			{
				return base.GetColumnValue<int?>(TDmucKho.Columns.SttHthi);
			}
			set
			{
				base.SetColumnValue(TDmucKho.Columns.SttHthi, value);
			}
		}

		// Token: 0x170018A3 RID: 6307
		// (get) Token: 0x0600484C RID: 18508 RVA: 0x00124684 File Offset: 0x00122884
		// (set) Token: 0x0600484D RID: 18509 RVA: 0x001246A1 File Offset: 0x001228A1
		[XmlAttribute("KieuKho")]
		[Bindable(true)]
		public string KieuKho
		{
			get
			{
				return base.GetColumnValue<string>(TDmucKho.Columns.KieuKho);
			}
			set
			{
				base.SetColumnValue(TDmucKho.Columns.KieuKho, value);
			}
		}

		// Token: 0x170018A4 RID: 6308
		// (get) Token: 0x0600484E RID: 18510 RVA: 0x001246B4 File Offset: 0x001228B4
		// (set) Token: 0x0600484F RID: 18511 RVA: 0x001246D1 File Offset: 0x001228D1
		[XmlAttribute("KhoThuocVt")]
		[Bindable(true)]
		public string KhoThuocVt
		{
			get
			{
				return base.GetColumnValue<string>(TDmucKho.Columns.KhoThuocVt);
			}
			set
			{
				base.SetColumnValue(TDmucKho.Columns.KhoThuocVt, value);
			}
		}

		// Token: 0x170018A5 RID: 6309
		// (get) Token: 0x06004850 RID: 18512 RVA: 0x001246E4 File Offset: 0x001228E4
		// (set) Token: 0x06004851 RID: 18513 RVA: 0x00124701 File Offset: 0x00122901
		[XmlAttribute("IdKhoaphong")]
		[Bindable(true)]
		public short IdKhoaphong
		{
			get
			{
				return base.GetColumnValue<short>(TDmucKho.Columns.IdKhoaphong);
			}
			set
			{
				base.SetColumnValue(TDmucKho.Columns.IdKhoaphong, value);
			}
		}

		// Token: 0x170018A6 RID: 6310
		// (get) Token: 0x06004852 RID: 18514 RVA: 0x00124718 File Offset: 0x00122918
		// (set) Token: 0x06004853 RID: 18515 RVA: 0x00124735 File Offset: 0x00122935
		[Bindable(true)]
		[XmlAttribute("MotaThem")]
		public string MotaThem
		{
			get
			{
				return base.GetColumnValue<string>(TDmucKho.Columns.MotaThem);
			}
			set
			{
				base.SetColumnValue(TDmucKho.Columns.MotaThem, value);
			}
		}

		// Token: 0x170018A7 RID: 6311
		// (get) Token: 0x06004854 RID: 18516 RVA: 0x00124748 File Offset: 0x00122948
		// (set) Token: 0x06004855 RID: 18517 RVA: 0x00124765 File Offset: 0x00122965
		[Bindable(true)]
		[XmlAttribute("LaQuaythuoc")]
		public byte? LaQuaythuoc
		{
			get
			{
				return base.GetColumnValue<byte?>(TDmucKho.Columns.LaQuaythuoc);
			}
			set
			{
				base.SetColumnValue(TDmucKho.Columns.LaQuaythuoc, value);
			}
		}

		// Token: 0x170018A8 RID: 6312
		// (get) Token: 0x06004856 RID: 18518 RVA: 0x0012477C File Offset: 0x0012297C
		// (set) Token: 0x06004857 RID: 18519 RVA: 0x00124799 File Offset: 0x00122999
		[XmlAttribute("KtraTon")]
		[Bindable(true)]
		public byte? KtraTon
		{
			get
			{
				return base.GetColumnValue<byte?>(TDmucKho.Columns.KtraTon);
			}
			set
			{
				base.SetColumnValue(TDmucKho.Columns.KtraTon, value);
			}
		}

		// Token: 0x170018A9 RID: 6313
		// (get) Token: 0x06004858 RID: 18520 RVA: 0x001247B0 File Offset: 0x001229B0
		// (set) Token: 0x06004859 RID: 18521 RVA: 0x001247CD File Offset: 0x001229CD
		[XmlAttribute("NgaySua")]
		[Bindable(true)]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(TDmucKho.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(TDmucKho.Columns.NgaySua, value);
			}
		}

		// Token: 0x170018AA RID: 6314
		// (get) Token: 0x0600485A RID: 18522 RVA: 0x001247E4 File Offset: 0x001229E4
		// (set) Token: 0x0600485B RID: 18523 RVA: 0x00124801 File Offset: 0x00122A01
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
		public DateTime? NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(TDmucKho.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(TDmucKho.Columns.NgayTao, value);
			}
		}

		// Token: 0x170018AB RID: 6315
		// (get) Token: 0x0600485C RID: 18524 RVA: 0x00124818 File Offset: 0x00122A18
		// (set) Token: 0x0600485D RID: 18525 RVA: 0x00124835 File Offset: 0x00122A35
		[XmlAttribute("NguoiSua")]
		[Bindable(true)]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(TDmucKho.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(TDmucKho.Columns.NguoiSua, value);
			}
		}

		// Token: 0x170018AC RID: 6316
		// (get) Token: 0x0600485E RID: 18526 RVA: 0x00124848 File Offset: 0x00122A48
		// (set) Token: 0x0600485F RID: 18527 RVA: 0x00124865 File Offset: 0x00122A65
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(TDmucKho.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(TDmucKho.Columns.NguoiTao, value);
			}
		}

		// Token: 0x170018AD RID: 6317
		// (get) Token: 0x06004860 RID: 18528 RVA: 0x00124878 File Offset: 0x00122A78
		// (set) Token: 0x06004861 RID: 18529 RVA: 0x00124895 File Offset: 0x00122A95
		[XmlAttribute("LaTuthuoc")]
		[Bindable(true)]
		public byte? LaTuthuoc
		{
			get
			{
				return base.GetColumnValue<byte?>(TDmucKho.Columns.LaTuthuoc);
			}
			set
			{
				base.SetColumnValue(TDmucKho.Columns.LaTuthuoc, value);
			}
		}

		// Token: 0x170018AE RID: 6318
		// (get) Token: 0x06004862 RID: 18530 RVA: 0x001248AC File Offset: 0x00122AAC
		// (set) Token: 0x06004863 RID: 18531 RVA: 0x001248C9 File Offset: 0x00122AC9
		[XmlAttribute("LoaiBnhan")]
		[Bindable(true)]
		public string LoaiBnhan
		{
			get
			{
				return base.GetColumnValue<string>(TDmucKho.Columns.LoaiBnhan);
			}
			set
			{
				base.SetColumnValue(TDmucKho.Columns.LoaiBnhan, value);
			}
		}

		// Token: 0x170018AF RID: 6319
		// (get) Token: 0x06004864 RID: 18532 RVA: 0x001248DC File Offset: 0x00122ADC
		// (set) Token: 0x06004865 RID: 18533 RVA: 0x001248F9 File Offset: 0x00122AF9
		[XmlAttribute("TrangThai")]
		[Bindable(true)]
		public byte? TrangThai
		{
			get
			{
				return base.GetColumnValue<byte?>(TDmucKho.Columns.TrangThai);
			}
			set
			{
				base.SetColumnValue(TDmucKho.Columns.TrangThai, value);
			}
		}

		// Token: 0x170018B0 RID: 6320
		// (get) Token: 0x06004866 RID: 18534 RVA: 0x00124910 File Offset: 0x00122B10
		// (set) Token: 0x06004867 RID: 18535 RVA: 0x0012492D File Offset: 0x00122B2D
		[Bindable(true)]
		[XmlAttribute("TuTuc")]
		public byte? TuTuc
		{
			get
			{
				return base.GetColumnValue<byte?>(TDmucKho.Columns.TuTuc);
			}
			set
			{
				base.SetColumnValue(TDmucKho.Columns.TuTuc, value);
			}
		}

		// Token: 0x170018B1 RID: 6321
		// (get) Token: 0x06004868 RID: 18536 RVA: 0x00124944 File Offset: 0x00122B44
		// (set) Token: 0x06004869 RID: 18537 RVA: 0x00124961 File Offset: 0x00122B61
		[XmlAttribute("ChophepChongia")]
		[Bindable(true)]
		public byte? ChophepChongia
		{
			get
			{
				return base.GetColumnValue<byte?>(TDmucKho.Columns.ChophepChongia);
			}
			set
			{
				base.SetColumnValue(TDmucKho.Columns.ChophepChongia, value);
			}
		}

		// Token: 0x170018B2 RID: 6322
		// (get) Token: 0x0600486A RID: 18538 RVA: 0x00124978 File Offset: 0x00122B78
		// (set) Token: 0x0600486B RID: 18539 RVA: 0x00124995 File Offset: 0x00122B95
		[Bindable(true)]
		[XmlAttribute("KieuBiendong")]
		public string KieuBiendong
		{
			get
			{
				return base.GetColumnValue<string>(TDmucKho.Columns.KieuBiendong);
			}
			set
			{
				base.SetColumnValue(TDmucKho.Columns.KieuBiendong, value);
			}
		}

		// Token: 0x170018B3 RID: 6323
		// (get) Token: 0x0600486C RID: 18540 RVA: 0x001249A8 File Offset: 0x00122BA8
		// (set) Token: 0x0600486D RID: 18541 RVA: 0x001249C5 File Offset: 0x00122BC5
		[XmlAttribute("LoaiKho")]
		[Bindable(true)]
		public byte? LoaiKho
		{
			get
			{
				return base.GetColumnValue<byte?>(TDmucKho.Columns.LoaiKho);
			}
			set
			{
				base.SetColumnValue(TDmucKho.Columns.LoaiKho, value);
			}
		}

		// Token: 0x170018B4 RID: 6324
		// (get) Token: 0x0600486E RID: 18542 RVA: 0x001249DC File Offset: 0x00122BDC
		// (set) Token: 0x0600486F RID: 18543 RVA: 0x001249F9 File Offset: 0x00122BF9
		[Bindable(true)]
		[XmlAttribute("ChophepKedon")]
		public byte? ChophepKedon
		{
			get
			{
				return base.GetColumnValue<byte?>(TDmucKho.Columns.ChophepKedon);
			}
			set
			{
				base.SetColumnValue(TDmucKho.Columns.ChophepKedon, value);
			}
		}

		// Token: 0x06004870 RID: 18544 RVA: 0x00124A10 File Offset: 0x00122C10
		public static void Insert(string varMaKho, string varTenKho, int? varSttHthi, string varKieuKho, string varKhoThuocVt, short varIdKhoaphong, string varMotaThem, byte? varLaQuaythuoc, byte? varKtraTon, DateTime? varNgaySua, DateTime? varNgayTao, string varNguoiSua, string varNguoiTao, byte? varLaTuthuoc, string varLoaiBnhan, byte? varTrangThai, byte? varTuTuc, byte? varChophepChongia, string varKieuBiendong, byte? varLoaiKho, byte? varChophepKedon)
		{
			TDmucKho tdmucKho = new TDmucKho();
			tdmucKho.MaKho = varMaKho;
			tdmucKho.TenKho = varTenKho;
			tdmucKho.SttHthi = varSttHthi;
			tdmucKho.KieuKho = varKieuKho;
			tdmucKho.KhoThuocVt = varKhoThuocVt;
			tdmucKho.IdKhoaphong = varIdKhoaphong;
			tdmucKho.MotaThem = varMotaThem;
			tdmucKho.LaQuaythuoc = varLaQuaythuoc;
			tdmucKho.KtraTon = varKtraTon;
			tdmucKho.NgaySua = varNgaySua;
			tdmucKho.NgayTao = varNgayTao;
			tdmucKho.NguoiSua = varNguoiSua;
			tdmucKho.NguoiTao = varNguoiTao;
			tdmucKho.LaTuthuoc = varLaTuthuoc;
			tdmucKho.LoaiBnhan = varLoaiBnhan;
			tdmucKho.TrangThai = varTrangThai;
			tdmucKho.TuTuc = varTuTuc;
			tdmucKho.ChophepChongia = varChophepChongia;
			tdmucKho.KieuBiendong = varKieuBiendong;
			tdmucKho.LoaiKho = varLoaiKho;
			tdmucKho.ChophepKedon = varChophepKedon;
			if (HttpContext.Current != null)
			{
				tdmucKho.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tdmucKho.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06004871 RID: 18545 RVA: 0x00124B1C File Offset: 0x00122D1C
		public static void Update(int varIdKho, string varMaKho, string varTenKho, int? varSttHthi, string varKieuKho, string varKhoThuocVt, short varIdKhoaphong, string varMotaThem, byte? varLaQuaythuoc, byte? varKtraTon, DateTime? varNgaySua, DateTime? varNgayTao, string varNguoiSua, string varNguoiTao, byte? varLaTuthuoc, string varLoaiBnhan, byte? varTrangThai, byte? varTuTuc, byte? varChophepChongia, string varKieuBiendong, byte? varLoaiKho, byte? varChophepKedon)
		{
			TDmucKho tdmucKho = new TDmucKho();
			tdmucKho.IdKho = varIdKho;
			tdmucKho.MaKho = varMaKho;
			tdmucKho.TenKho = varTenKho;
			tdmucKho.SttHthi = varSttHthi;
			tdmucKho.KieuKho = varKieuKho;
			tdmucKho.KhoThuocVt = varKhoThuocVt;
			tdmucKho.IdKhoaphong = varIdKhoaphong;
			tdmucKho.MotaThem = varMotaThem;
			tdmucKho.LaQuaythuoc = varLaQuaythuoc;
			tdmucKho.KtraTon = varKtraTon;
			tdmucKho.NgaySua = varNgaySua;
			tdmucKho.NgayTao = varNgayTao;
			tdmucKho.NguoiSua = varNguoiSua;
			tdmucKho.NguoiTao = varNguoiTao;
			tdmucKho.LaTuthuoc = varLaTuthuoc;
			tdmucKho.LoaiBnhan = varLoaiBnhan;
			tdmucKho.TrangThai = varTrangThai;
			tdmucKho.TuTuc = varTuTuc;
			tdmucKho.ChophepChongia = varChophepChongia;
			tdmucKho.KieuBiendong = varKieuBiendong;
			tdmucKho.LoaiKho = varLoaiKho;
			tdmucKho.ChophepKedon = varChophepKedon;
			tdmucKho.IsNew = false;
			if (HttpContext.Current != null)
			{
				tdmucKho.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tdmucKho.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x170018B5 RID: 6325
		// (get) Token: 0x06004872 RID: 18546 RVA: 0x00124C3C File Offset: 0x00122E3C
		public static TableSchema.TableColumn IdKhoColumn
		{
			get
			{
				return TDmucKho.Schema.Columns[0];
			}
		}

		// Token: 0x170018B6 RID: 6326
		// (get) Token: 0x06004873 RID: 18547 RVA: 0x00124C60 File Offset: 0x00122E60
		public static TableSchema.TableColumn MaKhoColumn
		{
			get
			{
				return TDmucKho.Schema.Columns[1];
			}
		}

		// Token: 0x170018B7 RID: 6327
		// (get) Token: 0x06004874 RID: 18548 RVA: 0x00124C84 File Offset: 0x00122E84
		public static TableSchema.TableColumn TenKhoColumn
		{
			get
			{
				return TDmucKho.Schema.Columns[2];
			}
		}

		// Token: 0x170018B8 RID: 6328
		// (get) Token: 0x06004875 RID: 18549 RVA: 0x00124CA8 File Offset: 0x00122EA8
		public static TableSchema.TableColumn SttHthiColumn
		{
			get
			{
				return TDmucKho.Schema.Columns[3];
			}
		}

		// Token: 0x170018B9 RID: 6329
		// (get) Token: 0x06004876 RID: 18550 RVA: 0x00124CCC File Offset: 0x00122ECC
		public static TableSchema.TableColumn KieuKhoColumn
		{
			get
			{
				return TDmucKho.Schema.Columns[4];
			}
		}

		// Token: 0x170018BA RID: 6330
		// (get) Token: 0x06004877 RID: 18551 RVA: 0x00124CF0 File Offset: 0x00122EF0
		public static TableSchema.TableColumn KhoThuocVtColumn
		{
			get
			{
				return TDmucKho.Schema.Columns[5];
			}
		}

		// Token: 0x170018BB RID: 6331
		// (get) Token: 0x06004878 RID: 18552 RVA: 0x00124D14 File Offset: 0x00122F14
		public static TableSchema.TableColumn IdKhoaphongColumn
		{
			get
			{
				return TDmucKho.Schema.Columns[6];
			}
		}

		// Token: 0x170018BC RID: 6332
		// (get) Token: 0x06004879 RID: 18553 RVA: 0x00124D38 File Offset: 0x00122F38
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return TDmucKho.Schema.Columns[7];
			}
		}

		// Token: 0x170018BD RID: 6333
		// (get) Token: 0x0600487A RID: 18554 RVA: 0x00124D5C File Offset: 0x00122F5C
		public static TableSchema.TableColumn LaQuaythuocColumn
		{
			get
			{
				return TDmucKho.Schema.Columns[8];
			}
		}

		// Token: 0x170018BE RID: 6334
		// (get) Token: 0x0600487B RID: 18555 RVA: 0x00124D80 File Offset: 0x00122F80
		public static TableSchema.TableColumn KtraTonColumn
		{
			get
			{
				return TDmucKho.Schema.Columns[9];
			}
		}

		// Token: 0x170018BF RID: 6335
		// (get) Token: 0x0600487C RID: 18556 RVA: 0x00124DA4 File Offset: 0x00122FA4
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return TDmucKho.Schema.Columns[10];
			}
		}

		// Token: 0x170018C0 RID: 6336
		// (get) Token: 0x0600487D RID: 18557 RVA: 0x00124DC8 File Offset: 0x00122FC8
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return TDmucKho.Schema.Columns[11];
			}
		}

		// Token: 0x170018C1 RID: 6337
		// (get) Token: 0x0600487E RID: 18558 RVA: 0x00124DEC File Offset: 0x00122FEC
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return TDmucKho.Schema.Columns[12];
			}
		}

		// Token: 0x170018C2 RID: 6338
		// (get) Token: 0x0600487F RID: 18559 RVA: 0x00124E10 File Offset: 0x00123010
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return TDmucKho.Schema.Columns[13];
			}
		}

		// Token: 0x170018C3 RID: 6339
		// (get) Token: 0x06004880 RID: 18560 RVA: 0x00124E34 File Offset: 0x00123034
		public static TableSchema.TableColumn LaTuthuocColumn
		{
			get
			{
				return TDmucKho.Schema.Columns[14];
			}
		}

		// Token: 0x170018C4 RID: 6340
		// (get) Token: 0x06004881 RID: 18561 RVA: 0x00124E58 File Offset: 0x00123058
		public static TableSchema.TableColumn LoaiBnhanColumn
		{
			get
			{
				return TDmucKho.Schema.Columns[15];
			}
		}

		// Token: 0x170018C5 RID: 6341
		// (get) Token: 0x06004882 RID: 18562 RVA: 0x00124E7C File Offset: 0x0012307C
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return TDmucKho.Schema.Columns[16];
			}
		}

		// Token: 0x170018C6 RID: 6342
		// (get) Token: 0x06004883 RID: 18563 RVA: 0x00124EA0 File Offset: 0x001230A0
		public static TableSchema.TableColumn TuTucColumn
		{
			get
			{
				return TDmucKho.Schema.Columns[17];
			}
		}

		// Token: 0x170018C7 RID: 6343
		// (get) Token: 0x06004884 RID: 18564 RVA: 0x00124EC4 File Offset: 0x001230C4
		public static TableSchema.TableColumn ChophepChongiaColumn
		{
			get
			{
				return TDmucKho.Schema.Columns[18];
			}
		}

		// Token: 0x170018C8 RID: 6344
		// (get) Token: 0x06004885 RID: 18565 RVA: 0x00124EE8 File Offset: 0x001230E8
		public static TableSchema.TableColumn KieuBiendongColumn
		{
			get
			{
				return TDmucKho.Schema.Columns[19];
			}
		}

		// Token: 0x170018C9 RID: 6345
		// (get) Token: 0x06004886 RID: 18566 RVA: 0x00124F0C File Offset: 0x0012310C
		public static TableSchema.TableColumn LoaiKhoColumn
		{
			get
			{
				return TDmucKho.Schema.Columns[20];
			}
		}

		// Token: 0x170018CA RID: 6346
		// (get) Token: 0x06004887 RID: 18567 RVA: 0x00124F30 File Offset: 0x00123130
		public static TableSchema.TableColumn ChophepKedonColumn
		{
			get
			{
				return TDmucKho.Schema.Columns[21];
			}
		}

		// Token: 0x06004888 RID: 18568 RVA: 0x00124F54 File Offset: 0x00123154
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06004889 RID: 18569 RVA: 0x00124F6C File Offset: 0x0012316C
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x0600488A RID: 18570 RVA: 0x00124F84 File Offset: 0x00123184
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x0600488B RID: 18571 RVA: 0x00124F8C File Offset: 0x0012318C
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600488C RID: 18572 RVA: 0x00124F95 File Offset: 0x00123195
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600488D RID: 18573 RVA: 0x00124F9E File Offset: 0x0012319E
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600488E RID: 18574 RVA: 0x00124FA8 File Offset: 0x001231A8
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x0600488F RID: 18575 RVA: 0x00124FC0 File Offset: 0x001231C0
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06004890 RID: 18576 RVA: 0x00124FD8 File Offset: 0x001231D8
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06004891 RID: 18577 RVA: 0x00124FF0 File Offset: 0x001231F0
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06004892 RID: 18578 RVA: 0x00125008 File Offset: 0x00123208
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06004893 RID: 18579 RVA: 0x00125020 File Offset: 0x00123220
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06004894 RID: 18580 RVA: 0x00125037 File Offset: 0x00123237
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06004895 RID: 18581 RVA: 0x0012503F File Offset: 0x0012323F
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06004896 RID: 18582 RVA: 0x00125047 File Offset: 0x00123247
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06004897 RID: 18583 RVA: 0x00125050 File Offset: 0x00123250
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06004898 RID: 18584 RVA: 0x00125068 File Offset: 0x00123268
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06004899 RID: 18585 RVA: 0x00125080 File Offset: 0x00123280
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x0600489A RID: 18586 RVA: 0x00125098 File Offset: 0x00123298
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x0600489B RID: 18587 RVA: 0x001250AF File Offset: 0x001232AF
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x0600489C RID: 18588 RVA: 0x001250BC File Offset: 0x001232BC
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x0600489D RID: 18589 RVA: 0x001250D4 File Offset: 0x001232D4
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x0600489E RID: 18590 RVA: 0x001250EC File Offset: 0x001232EC
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x0600489F RID: 18591 RVA: 0x00125104 File Offset: 0x00123304
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060048A0 RID: 18592 RVA: 0x0012511C File Offset: 0x0012331C
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060048A1 RID: 18593 RVA: 0x00125134 File Offset: 0x00123334
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060048A2 RID: 18594 RVA: 0x00125140 File Offset: 0x00123340
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060048A3 RID: 18595 RVA: 0x00125157 File Offset: 0x00123357
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060048A4 RID: 18596 RVA: 0x00125160 File Offset: 0x00123360
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060048A5 RID: 18597 RVA: 0x0012516C File Offset: 0x0012336C
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060048A6 RID: 18598 RVA: 0x00125183 File Offset: 0x00123383
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060048A7 RID: 18599 RVA: 0x0012518B File Offset: 0x0012338B
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060048A8 RID: 18600 RVA: 0x00125193 File Offset: 0x00123393
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060048A9 RID: 18601 RVA: 0x0012519C File Offset: 0x0012339C
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060048AA RID: 18602 RVA: 0x001251B3 File Offset: 0x001233B3
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x060048AB RID: 18603 RVA: 0x001251BC File Offset: 0x001233BC
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060048AC RID: 18604 RVA: 0x001251D3 File Offset: 0x001233D3
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x060048AD RID: 18605 RVA: 0x001251DC File Offset: 0x001233DC
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060048AE RID: 18606 RVA: 0x001251F4 File Offset: 0x001233F4
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060048AF RID: 18607 RVA: 0x0012520C File Offset: 0x0012340C
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000245 RID: 581
		public struct Columns
		{
			// Token: 0x04000D5A RID: 3418
			public static string IdKho = "id_kho";

			// Token: 0x04000D5B RID: 3419
			public static string MaKho = "ma_kho";

			// Token: 0x04000D5C RID: 3420
			public static string TenKho = "ten_kho";

			// Token: 0x04000D5D RID: 3421
			public static string SttHthi = "stt_hthi";

			// Token: 0x04000D5E RID: 3422
			public static string KieuKho = "kieu_kho";

			// Token: 0x04000D5F RID: 3423
			public static string KhoThuocVt = "kho_thuoc_vt";

			// Token: 0x04000D60 RID: 3424
			public static string IdKhoaphong = "id_khoaphong";

			// Token: 0x04000D61 RID: 3425
			public static string MotaThem = "mota_them";

			// Token: 0x04000D62 RID: 3426
			public static string LaQuaythuoc = "la_quaythuoc";

			// Token: 0x04000D63 RID: 3427
			public static string KtraTon = "ktra_ton";

			// Token: 0x04000D64 RID: 3428
			public static string NgaySua = "ngay_sua";

			// Token: 0x04000D65 RID: 3429
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000D66 RID: 3430
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000D67 RID: 3431
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000D68 RID: 3432
			public static string LaTuthuoc = "la_tuthuoc";

			// Token: 0x04000D69 RID: 3433
			public static string LoaiBnhan = "loai_bnhan";

			// Token: 0x04000D6A RID: 3434
			public static string TrangThai = "trang_thai";

			// Token: 0x04000D6B RID: 3435
			public static string TuTuc = "tu_tuc";

			// Token: 0x04000D6C RID: 3436
			public static string ChophepChongia = "chophep_chongia";

			// Token: 0x04000D6D RID: 3437
			public static string KieuBiendong = "kieu_biendong";

			// Token: 0x04000D6E RID: 3438
			public static string LoaiKho = "loai_kho";

			// Token: 0x04000D6F RID: 3439
			public static string ChophepKedon = "chophep_kedon";
		}
	}
}
