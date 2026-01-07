using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200014B RID: 331
	[Serializable]
	public class LDulieuDk : ActiveRecord<LDulieuDk>, IActiveRecord, IRecordBase
	{
		// Token: 0x06002C87 RID: 11399 RVA: 0x000A9C00 File Offset: 0x000A7E00
		public LDulieuDk()
		{
			LDulieuDk.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06002C88 RID: 11400 RVA: 0x000A9C1F File Offset: 0x000A7E1F
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06002C89 RID: 11401 RVA: 0x000A9C2C File Offset: 0x000A7E2C
		public LDulieuDk(bool useDatabaseDefaults)
		{
			LDulieuDk.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06002C8A RID: 11402 RVA: 0x000A9C5E File Offset: 0x000A7E5E
		public LDulieuDk(object keyID)
		{
			LDulieuDk.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06002C8B RID: 11403 RVA: 0x000A9C7E File Offset: 0x000A7E7E
		public LDulieuDk(string columnName, object columnValue)
		{
			LDulieuDk.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06002C8C RID: 11404 RVA: 0x000A9C9F File Offset: 0x000A7E9F
		protected static void SetSQLProps()
		{
			LDulieuDk.GetTableSchema();
		}

		// Token: 0x06002C8D RID: 11405 RVA: 0x000A9CA8 File Offset: 0x000A7EA8
		public static Query CreateQuery()
		{
			return new Query(LDulieuDk.Schema);
		}

		// Token: 0x1700115E RID: 4446
		// (get) Token: 0x06002C8E RID: 11406 RVA: 0x000A9CC4 File Offset: 0x000A7EC4
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<LDulieuDk>.BaseSchema == null)
				{
					LDulieuDk.SetSQLProps();
				}
				return RecordBase<LDulieuDk>.BaseSchema;
			}
		}

		// Token: 0x06002C8F RID: 11407 RVA: 0x000A9CF0 File Offset: 0x000A7EF0
		private static void GetTableSchema()
		{
			if (!RecordBase<LDulieuDk>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("L_DULIEU_DK", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "ID_DuLieu_DK";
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
				tableColumn2.ColumnName = "Thu_Tu_In";
				tableColumn2.DataType = DbType.Int32;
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
				tableColumn3.ColumnName = "Ten_KQ";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 50;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "Ten_Thong_So";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 50;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = true;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "Don_Vi";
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
				tableColumn6.ColumnName = "TB_Nam";
				tableColumn6.DataType = DbType.String;
				tableColumn6.MaxLength = 100;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = true;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "TB_Nu";
				tableColumn7.DataType = DbType.String;
				tableColumn7.MaxLength = 100;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "Cho_Phep_Hien_Thi";
				tableColumn8.DataType = DbType.Int32;
				tableColumn8.MaxLength = 0;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = true;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "((1))";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "Cho_Phep_In";
				tableColumn9.DataType = DbType.Int32;
				tableColumn9.MaxLength = 0;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "((1))";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "Ghi_Chu";
				tableColumn10.DataType = DbType.String;
				tableColumn10.MaxLength = 200;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "ID_LOAI_XN";
				tableColumn11.DataType = DbType.Int32;
				tableColumn11.MaxLength = 0;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				RecordBase<LDulieuDk>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("L_DULIEU_DK", table);
			}
		}

		// Token: 0x1700115F RID: 4447
		// (get) Token: 0x06002C90 RID: 11408 RVA: 0x000AA2A4 File Offset: 0x000A84A4
		// (set) Token: 0x06002C91 RID: 11409 RVA: 0x000AA2C1 File Offset: 0x000A84C1
		[Bindable(true)]
		[XmlAttribute("IdDuLieuDk")]
		public int IdDuLieuDk
		{
			get
			{
				return base.GetColumnValue<int>(LDulieuDk.Columns.IdDuLieuDk);
			}
			set
			{
				base.SetColumnValue(LDulieuDk.Columns.IdDuLieuDk, value);
			}
		}

		// Token: 0x17001160 RID: 4448
		// (get) Token: 0x06002C92 RID: 11410 RVA: 0x000AA2D8 File Offset: 0x000A84D8
		// (set) Token: 0x06002C93 RID: 11411 RVA: 0x000AA2F5 File Offset: 0x000A84F5
		[XmlAttribute("ThuTuIn")]
		[Bindable(true)]
		public int? ThuTuIn
		{
			get
			{
				return base.GetColumnValue<int?>(LDulieuDk.Columns.ThuTuIn);
			}
			set
			{
				base.SetColumnValue(LDulieuDk.Columns.ThuTuIn, value);
			}
		}

		// Token: 0x17001161 RID: 4449
		// (get) Token: 0x06002C94 RID: 11412 RVA: 0x000AA30C File Offset: 0x000A850C
		// (set) Token: 0x06002C95 RID: 11413 RVA: 0x000AA329 File Offset: 0x000A8529
		[Bindable(true)]
		[XmlAttribute("TenKq")]
		public string TenKq
		{
			get
			{
				return base.GetColumnValue<string>(LDulieuDk.Columns.TenKq);
			}
			set
			{
				base.SetColumnValue(LDulieuDk.Columns.TenKq, value);
			}
		}

		// Token: 0x17001162 RID: 4450
		// (get) Token: 0x06002C96 RID: 11414 RVA: 0x000AA33C File Offset: 0x000A853C
		// (set) Token: 0x06002C97 RID: 11415 RVA: 0x000AA359 File Offset: 0x000A8559
		[XmlAttribute("TenThongSo")]
		[Bindable(true)]
		public string TenThongSo
		{
			get
			{
				return base.GetColumnValue<string>(LDulieuDk.Columns.TenThongSo);
			}
			set
			{
				base.SetColumnValue(LDulieuDk.Columns.TenThongSo, value);
			}
		}

		// Token: 0x17001163 RID: 4451
		// (get) Token: 0x06002C98 RID: 11416 RVA: 0x000AA36C File Offset: 0x000A856C
		// (set) Token: 0x06002C99 RID: 11417 RVA: 0x000AA389 File Offset: 0x000A8589
		[Bindable(true)]
		[XmlAttribute("DonVi")]
		public string DonVi
		{
			get
			{
				return base.GetColumnValue<string>(LDulieuDk.Columns.DonVi);
			}
			set
			{
				base.SetColumnValue(LDulieuDk.Columns.DonVi, value);
			}
		}

		// Token: 0x17001164 RID: 4452
		// (get) Token: 0x06002C9A RID: 11418 RVA: 0x000AA39C File Offset: 0x000A859C
		// (set) Token: 0x06002C9B RID: 11419 RVA: 0x000AA3B9 File Offset: 0x000A85B9
		[XmlAttribute("TbNam")]
		[Bindable(true)]
		public string TbNam
		{
			get
			{
				return base.GetColumnValue<string>(LDulieuDk.Columns.TbNam);
			}
			set
			{
				base.SetColumnValue(LDulieuDk.Columns.TbNam, value);
			}
		}

		// Token: 0x17001165 RID: 4453
		// (get) Token: 0x06002C9C RID: 11420 RVA: 0x000AA3CC File Offset: 0x000A85CC
		// (set) Token: 0x06002C9D RID: 11421 RVA: 0x000AA3E9 File Offset: 0x000A85E9
		[Bindable(true)]
		[XmlAttribute("TbNu")]
		public string TbNu
		{
			get
			{
				return base.GetColumnValue<string>(LDulieuDk.Columns.TbNu);
			}
			set
			{
				base.SetColumnValue(LDulieuDk.Columns.TbNu, value);
			}
		}

		// Token: 0x17001166 RID: 4454
		// (get) Token: 0x06002C9E RID: 11422 RVA: 0x000AA3FC File Offset: 0x000A85FC
		// (set) Token: 0x06002C9F RID: 11423 RVA: 0x000AA419 File Offset: 0x000A8619
		[XmlAttribute("ChoPhepHienThi")]
		[Bindable(true)]
		public int? ChoPhepHienThi
		{
			get
			{
				return base.GetColumnValue<int?>(LDulieuDk.Columns.ChoPhepHienThi);
			}
			set
			{
				base.SetColumnValue(LDulieuDk.Columns.ChoPhepHienThi, value);
			}
		}

		// Token: 0x17001167 RID: 4455
		// (get) Token: 0x06002CA0 RID: 11424 RVA: 0x000AA430 File Offset: 0x000A8630
		// (set) Token: 0x06002CA1 RID: 11425 RVA: 0x000AA44D File Offset: 0x000A864D
		[XmlAttribute("ChoPhepIn")]
		[Bindable(true)]
		public int? ChoPhepIn
		{
			get
			{
				return base.GetColumnValue<int?>(LDulieuDk.Columns.ChoPhepIn);
			}
			set
			{
				base.SetColumnValue(LDulieuDk.Columns.ChoPhepIn, value);
			}
		}

		// Token: 0x17001168 RID: 4456
		// (get) Token: 0x06002CA2 RID: 11426 RVA: 0x000AA464 File Offset: 0x000A8664
		// (set) Token: 0x06002CA3 RID: 11427 RVA: 0x000AA481 File Offset: 0x000A8681
		[Bindable(true)]
		[XmlAttribute("GhiChu")]
		public string GhiChu
		{
			get
			{
				return base.GetColumnValue<string>(LDulieuDk.Columns.GhiChu);
			}
			set
			{
				base.SetColumnValue(LDulieuDk.Columns.GhiChu, value);
			}
		}

		// Token: 0x17001169 RID: 4457
		// (get) Token: 0x06002CA4 RID: 11428 RVA: 0x000AA494 File Offset: 0x000A8694
		// (set) Token: 0x06002CA5 RID: 11429 RVA: 0x000AA4B1 File Offset: 0x000A86B1
		[Bindable(true)]
		[XmlAttribute("IdLoaiXn")]
		public int? IdLoaiXn
		{
			get
			{
				return base.GetColumnValue<int?>(LDulieuDk.Columns.IdLoaiXn);
			}
			set
			{
				base.SetColumnValue(LDulieuDk.Columns.IdLoaiXn, value);
			}
		}

		// Token: 0x06002CA6 RID: 11430 RVA: 0x000AA4C8 File Offset: 0x000A86C8
		public static void Insert(int? varThuTuIn, string varTenKq, string varTenThongSo, string varDonVi, string varTbNam, string varTbNu, int? varChoPhepHienThi, int? varChoPhepIn, string varGhiChu, int? varIdLoaiXn)
		{
			LDulieuDk ldulieuDk = new LDulieuDk();
			ldulieuDk.ThuTuIn = varThuTuIn;
			ldulieuDk.TenKq = varTenKq;
			ldulieuDk.TenThongSo = varTenThongSo;
			ldulieuDk.DonVi = varDonVi;
			ldulieuDk.TbNam = varTbNam;
			ldulieuDk.TbNu = varTbNu;
			ldulieuDk.ChoPhepHienThi = varChoPhepHienThi;
			ldulieuDk.ChoPhepIn = varChoPhepIn;
			ldulieuDk.GhiChu = varGhiChu;
			ldulieuDk.IdLoaiXn = varIdLoaiXn;
			if (HttpContext.Current != null)
			{
				ldulieuDk.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				ldulieuDk.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06002CA7 RID: 11431 RVA: 0x000AA574 File Offset: 0x000A8774
		public static void Update(int varIdDuLieuDk, int? varThuTuIn, string varTenKq, string varTenThongSo, string varDonVi, string varTbNam, string varTbNu, int? varChoPhepHienThi, int? varChoPhepIn, string varGhiChu, int? varIdLoaiXn)
		{
			LDulieuDk ldulieuDk = new LDulieuDk();
			ldulieuDk.IdDuLieuDk = varIdDuLieuDk;
			ldulieuDk.ThuTuIn = varThuTuIn;
			ldulieuDk.TenKq = varTenKq;
			ldulieuDk.TenThongSo = varTenThongSo;
			ldulieuDk.DonVi = varDonVi;
			ldulieuDk.TbNam = varTbNam;
			ldulieuDk.TbNu = varTbNu;
			ldulieuDk.ChoPhepHienThi = varChoPhepHienThi;
			ldulieuDk.ChoPhepIn = varChoPhepIn;
			ldulieuDk.GhiChu = varGhiChu;
			ldulieuDk.IdLoaiXn = varIdLoaiXn;
			ldulieuDk.IsNew = false;
			if (HttpContext.Current != null)
			{
				ldulieuDk.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				ldulieuDk.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x1700116A RID: 4458
		// (get) Token: 0x06002CA8 RID: 11432 RVA: 0x000AA630 File Offset: 0x000A8830
		public static TableSchema.TableColumn IdDuLieuDkColumn
		{
			get
			{
				return LDulieuDk.Schema.Columns[0];
			}
		}

		// Token: 0x1700116B RID: 4459
		// (get) Token: 0x06002CA9 RID: 11433 RVA: 0x000AA654 File Offset: 0x000A8854
		public static TableSchema.TableColumn ThuTuInColumn
		{
			get
			{
				return LDulieuDk.Schema.Columns[1];
			}
		}

		// Token: 0x1700116C RID: 4460
		// (get) Token: 0x06002CAA RID: 11434 RVA: 0x000AA678 File Offset: 0x000A8878
		public static TableSchema.TableColumn TenKqColumn
		{
			get
			{
				return LDulieuDk.Schema.Columns[2];
			}
		}

		// Token: 0x1700116D RID: 4461
		// (get) Token: 0x06002CAB RID: 11435 RVA: 0x000AA69C File Offset: 0x000A889C
		public static TableSchema.TableColumn TenThongSoColumn
		{
			get
			{
				return LDulieuDk.Schema.Columns[3];
			}
		}

		// Token: 0x1700116E RID: 4462
		// (get) Token: 0x06002CAC RID: 11436 RVA: 0x000AA6C0 File Offset: 0x000A88C0
		public static TableSchema.TableColumn DonViColumn
		{
			get
			{
				return LDulieuDk.Schema.Columns[4];
			}
		}

		// Token: 0x1700116F RID: 4463
		// (get) Token: 0x06002CAD RID: 11437 RVA: 0x000AA6E4 File Offset: 0x000A88E4
		public static TableSchema.TableColumn TbNamColumn
		{
			get
			{
				return LDulieuDk.Schema.Columns[5];
			}
		}

		// Token: 0x17001170 RID: 4464
		// (get) Token: 0x06002CAE RID: 11438 RVA: 0x000AA708 File Offset: 0x000A8908
		public static TableSchema.TableColumn TbNuColumn
		{
			get
			{
				return LDulieuDk.Schema.Columns[6];
			}
		}

		// Token: 0x17001171 RID: 4465
		// (get) Token: 0x06002CAF RID: 11439 RVA: 0x000AA72C File Offset: 0x000A892C
		public static TableSchema.TableColumn ChoPhepHienThiColumn
		{
			get
			{
				return LDulieuDk.Schema.Columns[7];
			}
		}

		// Token: 0x17001172 RID: 4466
		// (get) Token: 0x06002CB0 RID: 11440 RVA: 0x000AA750 File Offset: 0x000A8950
		public static TableSchema.TableColumn ChoPhepInColumn
		{
			get
			{
				return LDulieuDk.Schema.Columns[8];
			}
		}

		// Token: 0x17001173 RID: 4467
		// (get) Token: 0x06002CB1 RID: 11441 RVA: 0x000AA774 File Offset: 0x000A8974
		public static TableSchema.TableColumn GhiChuColumn
		{
			get
			{
				return LDulieuDk.Schema.Columns[9];
			}
		}

		// Token: 0x17001174 RID: 4468
		// (get) Token: 0x06002CB2 RID: 11442 RVA: 0x000AA798 File Offset: 0x000A8998
		public static TableSchema.TableColumn IdLoaiXnColumn
		{
			get
			{
				return LDulieuDk.Schema.Columns[10];
			}
		}

		// Token: 0x06002CB3 RID: 11443 RVA: 0x000AA7BC File Offset: 0x000A89BC
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06002CB4 RID: 11444 RVA: 0x000AA7D4 File Offset: 0x000A89D4
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06002CB5 RID: 11445 RVA: 0x000AA7EC File Offset: 0x000A89EC
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06002CB6 RID: 11446 RVA: 0x000AA7F4 File Offset: 0x000A89F4
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002CB7 RID: 11447 RVA: 0x000AA7FD File Offset: 0x000A89FD
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002CB8 RID: 11448 RVA: 0x000AA806 File Offset: 0x000A8A06
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002CB9 RID: 11449 RVA: 0x000AA810 File Offset: 0x000A8A10
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06002CBA RID: 11450 RVA: 0x000AA828 File Offset: 0x000A8A28
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06002CBB RID: 11451 RVA: 0x000AA840 File Offset: 0x000A8A40
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06002CBC RID: 11452 RVA: 0x000AA858 File Offset: 0x000A8A58
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06002CBD RID: 11453 RVA: 0x000AA870 File Offset: 0x000A8A70
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06002CBE RID: 11454 RVA: 0x000AA888 File Offset: 0x000A8A88
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06002CBF RID: 11455 RVA: 0x000AA89F File Offset: 0x000A8A9F
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06002CC0 RID: 11456 RVA: 0x000AA8A7 File Offset: 0x000A8AA7
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06002CC1 RID: 11457 RVA: 0x000AA8AF File Offset: 0x000A8AAF
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06002CC2 RID: 11458 RVA: 0x000AA8B8 File Offset: 0x000A8AB8
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06002CC3 RID: 11459 RVA: 0x000AA8D0 File Offset: 0x000A8AD0
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06002CC4 RID: 11460 RVA: 0x000AA8E8 File Offset: 0x000A8AE8
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06002CC5 RID: 11461 RVA: 0x000AA900 File Offset: 0x000A8B00
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06002CC6 RID: 11462 RVA: 0x000AA917 File Offset: 0x000A8B17
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06002CC7 RID: 11463 RVA: 0x000AA924 File Offset: 0x000A8B24
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06002CC8 RID: 11464 RVA: 0x000AA93C File Offset: 0x000A8B3C
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06002CC9 RID: 11465 RVA: 0x000AA954 File Offset: 0x000A8B54
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06002CCA RID: 11466 RVA: 0x000AA96C File Offset: 0x000A8B6C
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06002CCB RID: 11467 RVA: 0x000AA984 File Offset: 0x000A8B84
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06002CCC RID: 11468 RVA: 0x000AA99C File Offset: 0x000A8B9C
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06002CCD RID: 11469 RVA: 0x000AA9A8 File Offset: 0x000A8BA8
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06002CCE RID: 11470 RVA: 0x000AA9BF File Offset: 0x000A8BBF
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06002CCF RID: 11471 RVA: 0x000AA9C8 File Offset: 0x000A8BC8
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06002CD0 RID: 11472 RVA: 0x000AA9D4 File Offset: 0x000A8BD4
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06002CD1 RID: 11473 RVA: 0x000AA9EB File Offset: 0x000A8BEB
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06002CD2 RID: 11474 RVA: 0x000AA9F3 File Offset: 0x000A8BF3
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06002CD3 RID: 11475 RVA: 0x000AA9FB File Offset: 0x000A8BFB
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06002CD4 RID: 11476 RVA: 0x000AAA04 File Offset: 0x000A8C04
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06002CD5 RID: 11477 RVA: 0x000AAA1B File Offset: 0x000A8C1B
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06002CD6 RID: 11478 RVA: 0x000AAA24 File Offset: 0x000A8C24
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06002CD7 RID: 11479 RVA: 0x000AAA3B File Offset: 0x000A8C3B
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06002CD8 RID: 11480 RVA: 0x000AAA44 File Offset: 0x000A8C44
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06002CD9 RID: 11481 RVA: 0x000AAA5C File Offset: 0x000A8C5C
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06002CDA RID: 11482 RVA: 0x000AAA74 File Offset: 0x000A8C74
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x0200014C RID: 332
		public struct Columns
		{
			// Token: 0x0400097C RID: 2428
			public static string IdDuLieuDk = "ID_DuLieu_DK";

			// Token: 0x0400097D RID: 2429
			public static string ThuTuIn = "Thu_Tu_In";

			// Token: 0x0400097E RID: 2430
			public static string TenKq = "Ten_KQ";

			// Token: 0x0400097F RID: 2431
			public static string TenThongSo = "Ten_Thong_So";

			// Token: 0x04000980 RID: 2432
			public static string DonVi = "Don_Vi";

			// Token: 0x04000981 RID: 2433
			public static string TbNam = "TB_Nam";

			// Token: 0x04000982 RID: 2434
			public static string TbNu = "TB_Nu";

			// Token: 0x04000983 RID: 2435
			public static string ChoPhepHienThi = "Cho_Phep_Hien_Thi";

			// Token: 0x04000984 RID: 2436
			public static string ChoPhepIn = "Cho_Phep_In";

			// Token: 0x04000985 RID: 2437
			public static string GhiChu = "Ghi_Chu";

			// Token: 0x04000986 RID: 2438
			public static string IdLoaiXn = "ID_LOAI_XN";
		}
	}
}
