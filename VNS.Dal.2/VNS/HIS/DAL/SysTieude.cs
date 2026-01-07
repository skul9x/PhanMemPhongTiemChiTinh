using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000220 RID: 544
	[Serializable]
	public class SysTieude : ActiveRecord<SysTieude>, IActiveRecord, IRecordBase
	{
		// Token: 0x060044B4 RID: 17588 RVA: 0x001186CC File Offset: 0x001168CC
		public SysTieude()
		{
			SysTieude.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060044B5 RID: 17589 RVA: 0x001186EB File Offset: 0x001168EB
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060044B6 RID: 17590 RVA: 0x001186F8 File Offset: 0x001168F8
		public SysTieude(bool useDatabaseDefaults)
		{
			SysTieude.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060044B7 RID: 17591 RVA: 0x0011872A File Offset: 0x0011692A
		public SysTieude(object keyID)
		{
			SysTieude.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060044B8 RID: 17592 RVA: 0x0011874A File Offset: 0x0011694A
		public SysTieude(string columnName, object columnValue)
		{
			SysTieude.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060044B9 RID: 17593 RVA: 0x0011876B File Offset: 0x0011696B
		protected static void SetSQLProps()
		{
			SysTieude.GetTableSchema();
		}

		// Token: 0x060044BA RID: 17594 RVA: 0x00118774 File Offset: 0x00116974
		public static Query CreateQuery()
		{
			return new Query(SysTieude.Schema);
		}

		// Token: 0x170017AE RID: 6062
		// (get) Token: 0x060044BB RID: 17595 RVA: 0x00118790 File Offset: 0x00116990
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<SysTieude>.BaseSchema == null)
				{
					SysTieude.SetSQLProps();
				}
				return RecordBase<SysTieude>.BaseSchema;
			}
		}

		// Token: 0x060044BC RID: 17596 RVA: 0x001187BC File Offset: 0x001169BC
		private static void GetTableSchema()
		{
			if (!RecordBase<SysTieude>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("sys_Tieude", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "ma_tieude";
				tableColumn.DataType = DbType.String;
				tableColumn.MaxLength = 50;
				tableColumn.AutoIncrement = false;
				tableColumn.IsNullable = false;
				tableColumn.IsPrimaryKey = true;
				tableColumn.IsForeignKey = false;
				tableColumn.IsReadOnly = false;
				tableColumn.DefaultSetting = "";
				tableColumn.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn);
				TableSchema.TableColumn tableColumn2 = new TableSchema.TableColumn(table);
				tableColumn2.ColumnName = "noi_dung";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 255;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "nguoi_tao";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 30;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = true;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "ngay_tao";
				tableColumn4.DataType = DbType.DateTime;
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
				tableColumn5.ColumnName = "nguoi_sua";
				tableColumn5.DataType = DbType.String;
				tableColumn5.MaxLength = 30;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = true;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "ngay_sua";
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
				RecordBase<SysTieude>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("sys_Tieude", table);
			}
		}

		// Token: 0x170017AF RID: 6063
		// (get) Token: 0x060044BD RID: 17597 RVA: 0x00118AFC File Offset: 0x00116CFC
		// (set) Token: 0x060044BE RID: 17598 RVA: 0x00118B19 File Offset: 0x00116D19
		[XmlAttribute("MaTieude")]
		[Bindable(true)]
		public string MaTieude
		{
			get
			{
				return base.GetColumnValue<string>(SysTieude.Columns.MaTieude);
			}
			set
			{
				base.SetColumnValue(SysTieude.Columns.MaTieude, value);
			}
		}

		// Token: 0x170017B0 RID: 6064
		// (get) Token: 0x060044BF RID: 17599 RVA: 0x00118B2C File Offset: 0x00116D2C
		// (set) Token: 0x060044C0 RID: 17600 RVA: 0x00118B49 File Offset: 0x00116D49
		[XmlAttribute("NoiDung")]
		[Bindable(true)]
		public string NoiDung
		{
			get
			{
				return base.GetColumnValue<string>(SysTieude.Columns.NoiDung);
			}
			set
			{
				base.SetColumnValue(SysTieude.Columns.NoiDung, value);
			}
		}

		// Token: 0x170017B1 RID: 6065
		// (get) Token: 0x060044C1 RID: 17601 RVA: 0x00118B5C File Offset: 0x00116D5C
		// (set) Token: 0x060044C2 RID: 17602 RVA: 0x00118B79 File Offset: 0x00116D79
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(SysTieude.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(SysTieude.Columns.NguoiTao, value);
			}
		}

		// Token: 0x170017B2 RID: 6066
		// (get) Token: 0x060044C3 RID: 17603 RVA: 0x00118B8C File Offset: 0x00116D8C
		// (set) Token: 0x060044C4 RID: 17604 RVA: 0x00118BA9 File Offset: 0x00116DA9
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
		public DateTime? NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(SysTieude.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(SysTieude.Columns.NgayTao, value);
			}
		}

		// Token: 0x170017B3 RID: 6067
		// (get) Token: 0x060044C5 RID: 17605 RVA: 0x00118BC0 File Offset: 0x00116DC0
		// (set) Token: 0x060044C6 RID: 17606 RVA: 0x00118BDD File Offset: 0x00116DDD
		[XmlAttribute("NguoiSua")]
		[Bindable(true)]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(SysTieude.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(SysTieude.Columns.NguoiSua, value);
			}
		}

		// Token: 0x170017B4 RID: 6068
		// (get) Token: 0x060044C7 RID: 17607 RVA: 0x00118BF0 File Offset: 0x00116DF0
		// (set) Token: 0x060044C8 RID: 17608 RVA: 0x00118C0D File Offset: 0x00116E0D
		[XmlAttribute("NgaySua")]
		[Bindable(true)]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(SysTieude.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(SysTieude.Columns.NgaySua, value);
			}
		}

		// Token: 0x060044C9 RID: 17609 RVA: 0x00118C24 File Offset: 0x00116E24
		public static void Insert(string varMaTieude, string varNoiDung, string varNguoiTao, DateTime? varNgayTao, string varNguoiSua, DateTime? varNgaySua)
		{
			SysTieude sysTieude = new SysTieude();
			sysTieude.MaTieude = varMaTieude;
			sysTieude.NoiDung = varNoiDung;
			sysTieude.NguoiTao = varNguoiTao;
			sysTieude.NgayTao = varNgayTao;
			sysTieude.NguoiSua = varNguoiSua;
			sysTieude.NgaySua = varNgaySua;
			if (HttpContext.Current != null)
			{
				sysTieude.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				sysTieude.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x060044CA RID: 17610 RVA: 0x00118CAC File Offset: 0x00116EAC
		public static void Update(string varMaTieude, string varNoiDung, string varNguoiTao, DateTime? varNgayTao, string varNguoiSua, DateTime? varNgaySua)
		{
			SysTieude sysTieude = new SysTieude();
			sysTieude.MaTieude = varMaTieude;
			sysTieude.NoiDung = varNoiDung;
			sysTieude.NguoiTao = varNguoiTao;
			sysTieude.NgayTao = varNgayTao;
			sysTieude.NguoiSua = varNguoiSua;
			sysTieude.NgaySua = varNgaySua;
			sysTieude.IsNew = false;
			if (HttpContext.Current != null)
			{
				sysTieude.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				sysTieude.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x170017B5 RID: 6069
		// (get) Token: 0x060044CB RID: 17611 RVA: 0x00118D3C File Offset: 0x00116F3C
		public static TableSchema.TableColumn MaTieudeColumn
		{
			get
			{
				return SysTieude.Schema.Columns[0];
			}
		}

		// Token: 0x170017B6 RID: 6070
		// (get) Token: 0x060044CC RID: 17612 RVA: 0x00118D60 File Offset: 0x00116F60
		public static TableSchema.TableColumn NoiDungColumn
		{
			get
			{
				return SysTieude.Schema.Columns[1];
			}
		}

		// Token: 0x170017B7 RID: 6071
		// (get) Token: 0x060044CD RID: 17613 RVA: 0x00118D84 File Offset: 0x00116F84
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return SysTieude.Schema.Columns[2];
			}
		}

		// Token: 0x170017B8 RID: 6072
		// (get) Token: 0x060044CE RID: 17614 RVA: 0x00118DA8 File Offset: 0x00116FA8
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return SysTieude.Schema.Columns[3];
			}
		}

		// Token: 0x170017B9 RID: 6073
		// (get) Token: 0x060044CF RID: 17615 RVA: 0x00118DCC File Offset: 0x00116FCC
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return SysTieude.Schema.Columns[4];
			}
		}

		// Token: 0x170017BA RID: 6074
		// (get) Token: 0x060044D0 RID: 17616 RVA: 0x00118DF0 File Offset: 0x00116FF0
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return SysTieude.Schema.Columns[5];
			}
		}

		// Token: 0x060044D1 RID: 17617 RVA: 0x00118E14 File Offset: 0x00117014
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060044D2 RID: 17618 RVA: 0x00118E2C File Offset: 0x0011702C
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060044D3 RID: 17619 RVA: 0x00118E44 File Offset: 0x00117044
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060044D4 RID: 17620 RVA: 0x00118E4C File Offset: 0x0011704C
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060044D5 RID: 17621 RVA: 0x00118E55 File Offset: 0x00117055
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060044D6 RID: 17622 RVA: 0x00118E5E File Offset: 0x0011705E
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060044D7 RID: 17623 RVA: 0x00118E68 File Offset: 0x00117068
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060044D8 RID: 17624 RVA: 0x00118E80 File Offset: 0x00117080
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060044D9 RID: 17625 RVA: 0x00118E98 File Offset: 0x00117098
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060044DA RID: 17626 RVA: 0x00118EB0 File Offset: 0x001170B0
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060044DB RID: 17627 RVA: 0x00118EC8 File Offset: 0x001170C8
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060044DC RID: 17628 RVA: 0x00118EE0 File Offset: 0x001170E0
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060044DD RID: 17629 RVA: 0x00118EF7 File Offset: 0x001170F7
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060044DE RID: 17630 RVA: 0x00118EFF File Offset: 0x001170FF
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060044DF RID: 17631 RVA: 0x00118F07 File Offset: 0x00117107
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060044E0 RID: 17632 RVA: 0x00118F10 File Offset: 0x00117110
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060044E1 RID: 17633 RVA: 0x00118F28 File Offset: 0x00117128
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060044E2 RID: 17634 RVA: 0x00118F40 File Offset: 0x00117140
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060044E3 RID: 17635 RVA: 0x00118F58 File Offset: 0x00117158
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060044E4 RID: 17636 RVA: 0x00118F6F File Offset: 0x0011716F
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060044E5 RID: 17637 RVA: 0x00118F7C File Offset: 0x0011717C
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060044E6 RID: 17638 RVA: 0x00118F94 File Offset: 0x00117194
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060044E7 RID: 17639 RVA: 0x00118FAC File Offset: 0x001171AC
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060044E8 RID: 17640 RVA: 0x00118FC4 File Offset: 0x001171C4
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060044E9 RID: 17641 RVA: 0x00118FDC File Offset: 0x001171DC
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060044EA RID: 17642 RVA: 0x00118FF4 File Offset: 0x001171F4
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060044EB RID: 17643 RVA: 0x00119000 File Offset: 0x00117200
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060044EC RID: 17644 RVA: 0x00119017 File Offset: 0x00117217
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060044ED RID: 17645 RVA: 0x00119020 File Offset: 0x00117220
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060044EE RID: 17646 RVA: 0x0011902C File Offset: 0x0011722C
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060044EF RID: 17647 RVA: 0x00119043 File Offset: 0x00117243
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060044F0 RID: 17648 RVA: 0x0011904B File Offset: 0x0011724B
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060044F1 RID: 17649 RVA: 0x00119053 File Offset: 0x00117253
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060044F2 RID: 17650 RVA: 0x0011905C File Offset: 0x0011725C
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060044F3 RID: 17651 RVA: 0x00119073 File Offset: 0x00117273
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x060044F4 RID: 17652 RVA: 0x0011907C File Offset: 0x0011727C
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060044F5 RID: 17653 RVA: 0x00119093 File Offset: 0x00117293
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x060044F6 RID: 17654 RVA: 0x0011909C File Offset: 0x0011729C
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060044F7 RID: 17655 RVA: 0x001190B4 File Offset: 0x001172B4
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060044F8 RID: 17656 RVA: 0x001190CC File Offset: 0x001172CC
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000221 RID: 545
		public struct Columns
		{
			// Token: 0x04000CD9 RID: 3289
			public static string MaTieude = "ma_tieude";

			// Token: 0x04000CDA RID: 3290
			public static string NoiDung = "noi_dung";

			// Token: 0x04000CDB RID: 3291
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000CDC RID: 3292
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000CDD RID: 3293
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000CDE RID: 3294
			public static string NgaySua = "ngay_sua";
		}
	}
}
