using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000E7 RID: 231
	[Serializable]
	public class LDulieuDk : ActiveRecord<LDulieuDk>, IActiveRecord, IRecordBase
	{
		// Token: 0x06001E79 RID: 7801 RVA: 0x00074954 File Offset: 0x00072B54
		public LDulieuDk()
		{
			LDulieuDk.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06001E7A RID: 7802 RVA: 0x00074973 File Offset: 0x00072B73
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06001E7B RID: 7803 RVA: 0x00074980 File Offset: 0x00072B80
		public LDulieuDk(bool useDatabaseDefaults)
		{
			LDulieuDk.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06001E7C RID: 7804 RVA: 0x000749B2 File Offset: 0x00072BB2
		public LDulieuDk(object keyID)
		{
			LDulieuDk.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06001E7D RID: 7805 RVA: 0x000749D2 File Offset: 0x00072BD2
		public LDulieuDk(string columnName, object columnValue)
		{
			LDulieuDk.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06001E7E RID: 7806 RVA: 0x000749F3 File Offset: 0x00072BF3
		protected static void SetSQLProps()
		{
			LDulieuDk.GetTableSchema();
		}

		// Token: 0x06001E7F RID: 7807 RVA: 0x000749FC File Offset: 0x00072BFC
		public static Query CreateQuery()
		{
			return new Query(LDulieuDk.Schema);
		}

		// Token: 0x17000BD8 RID: 3032
		// (get) Token: 0x06001E80 RID: 7808 RVA: 0x00074A18 File Offset: 0x00072C18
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

		// Token: 0x06001E81 RID: 7809 RVA: 0x00074A44 File Offset: 0x00072C44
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

		// Token: 0x17000BD9 RID: 3033
		// (get) Token: 0x06001E82 RID: 7810 RVA: 0x00074FF8 File Offset: 0x000731F8
		// (set) Token: 0x06001E83 RID: 7811 RVA: 0x00075015 File Offset: 0x00073215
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

		// Token: 0x17000BDA RID: 3034
		// (get) Token: 0x06001E84 RID: 7812 RVA: 0x0007502C File Offset: 0x0007322C
		// (set) Token: 0x06001E85 RID: 7813 RVA: 0x00075049 File Offset: 0x00073249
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

		// Token: 0x17000BDB RID: 3035
		// (get) Token: 0x06001E86 RID: 7814 RVA: 0x00075060 File Offset: 0x00073260
		// (set) Token: 0x06001E87 RID: 7815 RVA: 0x0007507D File Offset: 0x0007327D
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

		// Token: 0x17000BDC RID: 3036
		// (get) Token: 0x06001E88 RID: 7816 RVA: 0x00075090 File Offset: 0x00073290
		// (set) Token: 0x06001E89 RID: 7817 RVA: 0x000750AD File Offset: 0x000732AD
		[Bindable(true)]
		[XmlAttribute("TenThongSo")]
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

		// Token: 0x17000BDD RID: 3037
		// (get) Token: 0x06001E8A RID: 7818 RVA: 0x000750C0 File Offset: 0x000732C0
		// (set) Token: 0x06001E8B RID: 7819 RVA: 0x000750DD File Offset: 0x000732DD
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

		// Token: 0x17000BDE RID: 3038
		// (get) Token: 0x06001E8C RID: 7820 RVA: 0x000750F0 File Offset: 0x000732F0
		// (set) Token: 0x06001E8D RID: 7821 RVA: 0x0007510D File Offset: 0x0007330D
		[Bindable(true)]
		[XmlAttribute("TbNam")]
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

		// Token: 0x17000BDF RID: 3039
		// (get) Token: 0x06001E8E RID: 7822 RVA: 0x00075120 File Offset: 0x00073320
		// (set) Token: 0x06001E8F RID: 7823 RVA: 0x0007513D File Offset: 0x0007333D
		[XmlAttribute("TbNu")]
		[Bindable(true)]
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

		// Token: 0x17000BE0 RID: 3040
		// (get) Token: 0x06001E90 RID: 7824 RVA: 0x00075150 File Offset: 0x00073350
		// (set) Token: 0x06001E91 RID: 7825 RVA: 0x0007516D File Offset: 0x0007336D
		[Bindable(true)]
		[XmlAttribute("ChoPhepHienThi")]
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

		// Token: 0x17000BE1 RID: 3041
		// (get) Token: 0x06001E92 RID: 7826 RVA: 0x00075184 File Offset: 0x00073384
		// (set) Token: 0x06001E93 RID: 7827 RVA: 0x000751A1 File Offset: 0x000733A1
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

		// Token: 0x17000BE2 RID: 3042
		// (get) Token: 0x06001E94 RID: 7828 RVA: 0x000751B8 File Offset: 0x000733B8
		// (set) Token: 0x06001E95 RID: 7829 RVA: 0x000751D5 File Offset: 0x000733D5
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

		// Token: 0x17000BE3 RID: 3043
		// (get) Token: 0x06001E96 RID: 7830 RVA: 0x000751E8 File Offset: 0x000733E8
		// (set) Token: 0x06001E97 RID: 7831 RVA: 0x00075205 File Offset: 0x00073405
		[XmlAttribute("IdLoaiXn")]
		[Bindable(true)]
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

		// Token: 0x06001E98 RID: 7832 RVA: 0x0007521C File Offset: 0x0007341C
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

		// Token: 0x06001E99 RID: 7833 RVA: 0x000752C8 File Offset: 0x000734C8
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

		// Token: 0x17000BE4 RID: 3044
		// (get) Token: 0x06001E9A RID: 7834 RVA: 0x00075384 File Offset: 0x00073584
		public static TableSchema.TableColumn IdDuLieuDkColumn
		{
			get
			{
				return LDulieuDk.Schema.Columns[0];
			}
		}

		// Token: 0x17000BE5 RID: 3045
		// (get) Token: 0x06001E9B RID: 7835 RVA: 0x000753A8 File Offset: 0x000735A8
		public static TableSchema.TableColumn ThuTuInColumn
		{
			get
			{
				return LDulieuDk.Schema.Columns[1];
			}
		}

		// Token: 0x17000BE6 RID: 3046
		// (get) Token: 0x06001E9C RID: 7836 RVA: 0x000753CC File Offset: 0x000735CC
		public static TableSchema.TableColumn TenKqColumn
		{
			get
			{
				return LDulieuDk.Schema.Columns[2];
			}
		}

		// Token: 0x17000BE7 RID: 3047
		// (get) Token: 0x06001E9D RID: 7837 RVA: 0x000753F0 File Offset: 0x000735F0
		public static TableSchema.TableColumn TenThongSoColumn
		{
			get
			{
				return LDulieuDk.Schema.Columns[3];
			}
		}

		// Token: 0x17000BE8 RID: 3048
		// (get) Token: 0x06001E9E RID: 7838 RVA: 0x00075414 File Offset: 0x00073614
		public static TableSchema.TableColumn DonViColumn
		{
			get
			{
				return LDulieuDk.Schema.Columns[4];
			}
		}

		// Token: 0x17000BE9 RID: 3049
		// (get) Token: 0x06001E9F RID: 7839 RVA: 0x00075438 File Offset: 0x00073638
		public static TableSchema.TableColumn TbNamColumn
		{
			get
			{
				return LDulieuDk.Schema.Columns[5];
			}
		}

		// Token: 0x17000BEA RID: 3050
		// (get) Token: 0x06001EA0 RID: 7840 RVA: 0x0007545C File Offset: 0x0007365C
		public static TableSchema.TableColumn TbNuColumn
		{
			get
			{
				return LDulieuDk.Schema.Columns[6];
			}
		}

		// Token: 0x17000BEB RID: 3051
		// (get) Token: 0x06001EA1 RID: 7841 RVA: 0x00075480 File Offset: 0x00073680
		public static TableSchema.TableColumn ChoPhepHienThiColumn
		{
			get
			{
				return LDulieuDk.Schema.Columns[7];
			}
		}

		// Token: 0x17000BEC RID: 3052
		// (get) Token: 0x06001EA2 RID: 7842 RVA: 0x000754A4 File Offset: 0x000736A4
		public static TableSchema.TableColumn ChoPhepInColumn
		{
			get
			{
				return LDulieuDk.Schema.Columns[8];
			}
		}

		// Token: 0x17000BED RID: 3053
		// (get) Token: 0x06001EA3 RID: 7843 RVA: 0x000754C8 File Offset: 0x000736C8
		public static TableSchema.TableColumn GhiChuColumn
		{
			get
			{
				return LDulieuDk.Schema.Columns[9];
			}
		}

		// Token: 0x17000BEE RID: 3054
		// (get) Token: 0x06001EA4 RID: 7844 RVA: 0x000754EC File Offset: 0x000736EC
		public static TableSchema.TableColumn IdLoaiXnColumn
		{
			get
			{
				return LDulieuDk.Schema.Columns[10];
			}
		}

		// Token: 0x06001EA5 RID: 7845 RVA: 0x00075510 File Offset: 0x00073710
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06001EA6 RID: 7846 RVA: 0x00075528 File Offset: 0x00073728
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06001EA7 RID: 7847 RVA: 0x00075540 File Offset: 0x00073740
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06001EA8 RID: 7848 RVA: 0x00075548 File Offset: 0x00073748
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001EA9 RID: 7849 RVA: 0x00075551 File Offset: 0x00073751
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001EAA RID: 7850 RVA: 0x0007555A File Offset: 0x0007375A
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001EAB RID: 7851 RVA: 0x00075564 File Offset: 0x00073764
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06001EAC RID: 7852 RVA: 0x0007557C File Offset: 0x0007377C
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06001EAD RID: 7853 RVA: 0x00075594 File Offset: 0x00073794
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06001EAE RID: 7854 RVA: 0x000755AC File Offset: 0x000737AC
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06001EAF RID: 7855 RVA: 0x000755C4 File Offset: 0x000737C4
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06001EB0 RID: 7856 RVA: 0x000755DC File Offset: 0x000737DC
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06001EB1 RID: 7857 RVA: 0x000755F3 File Offset: 0x000737F3
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06001EB2 RID: 7858 RVA: 0x000755FB File Offset: 0x000737FB
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06001EB3 RID: 7859 RVA: 0x00075603 File Offset: 0x00073803
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06001EB4 RID: 7860 RVA: 0x0007560C File Offset: 0x0007380C
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06001EB5 RID: 7861 RVA: 0x00075624 File Offset: 0x00073824
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06001EB6 RID: 7862 RVA: 0x0007563C File Offset: 0x0007383C
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06001EB7 RID: 7863 RVA: 0x00075654 File Offset: 0x00073854
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06001EB8 RID: 7864 RVA: 0x0007566B File Offset: 0x0007386B
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06001EB9 RID: 7865 RVA: 0x00075678 File Offset: 0x00073878
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06001EBA RID: 7866 RVA: 0x00075690 File Offset: 0x00073890
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06001EBB RID: 7867 RVA: 0x000756A8 File Offset: 0x000738A8
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06001EBC RID: 7868 RVA: 0x000756C0 File Offset: 0x000738C0
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06001EBD RID: 7869 RVA: 0x000756D8 File Offset: 0x000738D8
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06001EBE RID: 7870 RVA: 0x000756F0 File Offset: 0x000738F0
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06001EBF RID: 7871 RVA: 0x000756FC File Offset: 0x000738FC
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06001EC0 RID: 7872 RVA: 0x00075713 File Offset: 0x00073913
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06001EC1 RID: 7873 RVA: 0x0007571C File Offset: 0x0007391C
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06001EC2 RID: 7874 RVA: 0x00075728 File Offset: 0x00073928
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06001EC3 RID: 7875 RVA: 0x0007573F File Offset: 0x0007393F
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06001EC4 RID: 7876 RVA: 0x00075747 File Offset: 0x00073947
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06001EC5 RID: 7877 RVA: 0x0007574F File Offset: 0x0007394F
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06001EC6 RID: 7878 RVA: 0x00075758 File Offset: 0x00073958
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06001EC7 RID: 7879 RVA: 0x0007576F File Offset: 0x0007396F
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06001EC8 RID: 7880 RVA: 0x00075778 File Offset: 0x00073978
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06001EC9 RID: 7881 RVA: 0x0007578F File Offset: 0x0007398F
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06001ECA RID: 7882 RVA: 0x00075798 File Offset: 0x00073998
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06001ECB RID: 7883 RVA: 0x000757B0 File Offset: 0x000739B0
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06001ECC RID: 7884 RVA: 0x000757C8 File Offset: 0x000739C8
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020000E8 RID: 232
		public struct Columns
		{
			// Token: 0x04000684 RID: 1668
			public static string IdDuLieuDk = "ID_DuLieu_DK";

			// Token: 0x04000685 RID: 1669
			public static string ThuTuIn = "Thu_Tu_In";

			// Token: 0x04000686 RID: 1670
			public static string TenKq = "Ten_KQ";

			// Token: 0x04000687 RID: 1671
			public static string TenThongSo = "Ten_Thong_So";

			// Token: 0x04000688 RID: 1672
			public static string DonVi = "Don_Vi";

			// Token: 0x04000689 RID: 1673
			public static string TbNam = "TB_Nam";

			// Token: 0x0400068A RID: 1674
			public static string TbNu = "TB_Nu";

			// Token: 0x0400068B RID: 1675
			public static string ChoPhepHienThi = "Cho_Phep_Hien_Thi";

			// Token: 0x0400068C RID: 1676
			public static string ChoPhepIn = "Cho_Phep_In";

			// Token: 0x0400068D RID: 1677
			public static string GhiChu = "Ghi_Chu";

			// Token: 0x0400068E RID: 1678
			public static string IdLoaiXn = "ID_LOAI_XN";
		}
	}
}
