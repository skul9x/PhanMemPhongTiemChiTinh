using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000107 RID: 263
	[Serializable]
	public class NoitruPhieudinhduong : ActiveRecord<NoitruPhieudinhduong>, IActiveRecord, IRecordBase
	{
		// Token: 0x06002293 RID: 8851 RVA: 0x00083B70 File Offset: 0x00081D70
		public NoitruPhieudinhduong()
		{
			NoitruPhieudinhduong.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06002294 RID: 8852 RVA: 0x00083B8F File Offset: 0x00081D8F
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06002295 RID: 8853 RVA: 0x00083B9C File Offset: 0x00081D9C
		public NoitruPhieudinhduong(bool useDatabaseDefaults)
		{
			NoitruPhieudinhduong.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06002296 RID: 8854 RVA: 0x00083BCE File Offset: 0x00081DCE
		public NoitruPhieudinhduong(object keyID)
		{
			NoitruPhieudinhduong.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06002297 RID: 8855 RVA: 0x00083BEE File Offset: 0x00081DEE
		public NoitruPhieudinhduong(string columnName, object columnValue)
		{
			NoitruPhieudinhduong.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06002298 RID: 8856 RVA: 0x00083C0F File Offset: 0x00081E0F
		protected static void SetSQLProps()
		{
			NoitruPhieudinhduong.GetTableSchema();
		}

		// Token: 0x06002299 RID: 8857 RVA: 0x00083C18 File Offset: 0x00081E18
		public static Query CreateQuery()
		{
			return new Query(NoitruPhieudinhduong.Schema);
		}

		// Token: 0x17000D54 RID: 3412
		// (get) Token: 0x0600229A RID: 8858 RVA: 0x00083C34 File Offset: 0x00081E34
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<NoitruPhieudinhduong>.BaseSchema == null)
				{
					NoitruPhieudinhduong.SetSQLProps();
				}
				return RecordBase<NoitruPhieudinhduong>.BaseSchema;
			}
		}

		// Token: 0x0600229B RID: 8859 RVA: 0x00083C60 File Offset: 0x00081E60
		private static void GetTableSchema()
		{
			if (!RecordBase<NoitruPhieudinhduong>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("noitru_phieudinhduong", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "Id";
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
				tableColumn2.ColumnName = "Ngay_Lap";
				tableColumn2.DataType = DbType.DateTime;
				tableColumn2.MaxLength = 0;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "Id_Phieudieutri";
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
				tableColumn4.ColumnName = "Ma_Holy";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 20;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "Ma_Dinhduong";
				tableColumn5.DataType = DbType.String;
				tableColumn5.MaxLength = 20;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = false;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "Ngay_tao";
				tableColumn6.DataType = DbType.DateTime;
				tableColumn6.MaxLength = 0;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = false;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "Nguoi_tao";
				tableColumn7.DataType = DbType.String;
				tableColumn7.MaxLength = 30;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = false;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				RecordBase<NoitruPhieudinhduong>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("noitru_phieudinhduong", table);
			}
		}

		// Token: 0x17000D55 RID: 3413
		// (get) Token: 0x0600229C RID: 8860 RVA: 0x00084018 File Offset: 0x00082218
		// (set) Token: 0x0600229D RID: 8861 RVA: 0x00084035 File Offset: 0x00082235
		[Bindable(true)]
		[XmlAttribute("Id")]
		public long Id
		{
			get
			{
				return base.GetColumnValue<long>(NoitruPhieudinhduong.Columns.Id);
			}
			set
			{
				base.SetColumnValue(NoitruPhieudinhduong.Columns.Id, value);
			}
		}

		// Token: 0x17000D56 RID: 3414
		// (get) Token: 0x0600229E RID: 8862 RVA: 0x0008404C File Offset: 0x0008224C
		// (set) Token: 0x0600229F RID: 8863 RVA: 0x00084069 File Offset: 0x00082269
		[Bindable(true)]
		[XmlAttribute("NgayLap")]
		public DateTime NgayLap
		{
			get
			{
				return base.GetColumnValue<DateTime>(NoitruPhieudinhduong.Columns.NgayLap);
			}
			set
			{
				base.SetColumnValue(NoitruPhieudinhduong.Columns.NgayLap, value);
			}
		}

		// Token: 0x17000D57 RID: 3415
		// (get) Token: 0x060022A0 RID: 8864 RVA: 0x00084080 File Offset: 0x00082280
		// (set) Token: 0x060022A1 RID: 8865 RVA: 0x0008409D File Offset: 0x0008229D
		[XmlAttribute("IdPhieudieutri")]
		[Bindable(true)]
		public long? IdPhieudieutri
		{
			get
			{
				return base.GetColumnValue<long?>(NoitruPhieudinhduong.Columns.IdPhieudieutri);
			}
			set
			{
				base.SetColumnValue(NoitruPhieudinhduong.Columns.IdPhieudieutri, value);
			}
		}

		// Token: 0x17000D58 RID: 3416
		// (get) Token: 0x060022A2 RID: 8866 RVA: 0x000840B4 File Offset: 0x000822B4
		// (set) Token: 0x060022A3 RID: 8867 RVA: 0x000840D1 File Offset: 0x000822D1
		[XmlAttribute("MaHoly")]
		[Bindable(true)]
		public string MaHoly
		{
			get
			{
				return base.GetColumnValue<string>(NoitruPhieudinhduong.Columns.MaHoly);
			}
			set
			{
				base.SetColumnValue(NoitruPhieudinhduong.Columns.MaHoly, value);
			}
		}

		// Token: 0x17000D59 RID: 3417
		// (get) Token: 0x060022A4 RID: 8868 RVA: 0x000840E4 File Offset: 0x000822E4
		// (set) Token: 0x060022A5 RID: 8869 RVA: 0x00084101 File Offset: 0x00082301
		[Bindable(true)]
		[XmlAttribute("MaDinhduong")]
		public string MaDinhduong
		{
			get
			{
				return base.GetColumnValue<string>(NoitruPhieudinhduong.Columns.MaDinhduong);
			}
			set
			{
				base.SetColumnValue(NoitruPhieudinhduong.Columns.MaDinhduong, value);
			}
		}

		// Token: 0x17000D5A RID: 3418
		// (get) Token: 0x060022A6 RID: 8870 RVA: 0x00084114 File Offset: 0x00082314
		// (set) Token: 0x060022A7 RID: 8871 RVA: 0x00084131 File Offset: 0x00082331
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
		public DateTime NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime>(NoitruPhieudinhduong.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(NoitruPhieudinhduong.Columns.NgayTao, value);
			}
		}

		// Token: 0x17000D5B RID: 3419
		// (get) Token: 0x060022A8 RID: 8872 RVA: 0x00084148 File Offset: 0x00082348
		// (set) Token: 0x060022A9 RID: 8873 RVA: 0x00084165 File Offset: 0x00082365
		[Bindable(true)]
		[XmlAttribute("NguoiTao")]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(NoitruPhieudinhduong.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(NoitruPhieudinhduong.Columns.NguoiTao, value);
			}
		}

		// Token: 0x060022AA RID: 8874 RVA: 0x00084178 File Offset: 0x00082378
		public static void Insert(DateTime varNgayLap, long? varIdPhieudieutri, string varMaHoly, string varMaDinhduong, DateTime varNgayTao, string varNguoiTao)
		{
			NoitruPhieudinhduong noitruPhieudinhduong = new NoitruPhieudinhduong();
			noitruPhieudinhduong.NgayLap = varNgayLap;
			noitruPhieudinhduong.IdPhieudieutri = varIdPhieudieutri;
			noitruPhieudinhduong.MaHoly = varMaHoly;
			noitruPhieudinhduong.MaDinhduong = varMaDinhduong;
			noitruPhieudinhduong.NgayTao = varNgayTao;
			noitruPhieudinhduong.NguoiTao = varNguoiTao;
			if (HttpContext.Current != null)
			{
				noitruPhieudinhduong.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				noitruPhieudinhduong.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x060022AB RID: 8875 RVA: 0x00084200 File Offset: 0x00082400
		public static void Update(long varId, DateTime varNgayLap, long? varIdPhieudieutri, string varMaHoly, string varMaDinhduong, DateTime varNgayTao, string varNguoiTao)
		{
			NoitruPhieudinhduong noitruPhieudinhduong = new NoitruPhieudinhduong();
			noitruPhieudinhduong.Id = varId;
			noitruPhieudinhduong.NgayLap = varNgayLap;
			noitruPhieudinhduong.IdPhieudieutri = varIdPhieudieutri;
			noitruPhieudinhduong.MaHoly = varMaHoly;
			noitruPhieudinhduong.MaDinhduong = varMaDinhduong;
			noitruPhieudinhduong.NgayTao = varNgayTao;
			noitruPhieudinhduong.NguoiTao = varNguoiTao;
			noitruPhieudinhduong.IsNew = false;
			if (HttpContext.Current != null)
			{
				noitruPhieudinhduong.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				noitruPhieudinhduong.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000D5C RID: 3420
		// (get) Token: 0x060022AC RID: 8876 RVA: 0x00084298 File Offset: 0x00082498
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return NoitruPhieudinhduong.Schema.Columns[0];
			}
		}

		// Token: 0x17000D5D RID: 3421
		// (get) Token: 0x060022AD RID: 8877 RVA: 0x000842BC File Offset: 0x000824BC
		public static TableSchema.TableColumn NgayLapColumn
		{
			get
			{
				return NoitruPhieudinhduong.Schema.Columns[1];
			}
		}

		// Token: 0x17000D5E RID: 3422
		// (get) Token: 0x060022AE RID: 8878 RVA: 0x000842E0 File Offset: 0x000824E0
		public static TableSchema.TableColumn IdPhieudieutriColumn
		{
			get
			{
				return NoitruPhieudinhduong.Schema.Columns[2];
			}
		}

		// Token: 0x17000D5F RID: 3423
		// (get) Token: 0x060022AF RID: 8879 RVA: 0x00084304 File Offset: 0x00082504
		public static TableSchema.TableColumn MaHolyColumn
		{
			get
			{
				return NoitruPhieudinhduong.Schema.Columns[3];
			}
		}

		// Token: 0x17000D60 RID: 3424
		// (get) Token: 0x060022B0 RID: 8880 RVA: 0x00084328 File Offset: 0x00082528
		public static TableSchema.TableColumn MaDinhduongColumn
		{
			get
			{
				return NoitruPhieudinhduong.Schema.Columns[4];
			}
		}

		// Token: 0x17000D61 RID: 3425
		// (get) Token: 0x060022B1 RID: 8881 RVA: 0x0008434C File Offset: 0x0008254C
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return NoitruPhieudinhduong.Schema.Columns[5];
			}
		}

		// Token: 0x17000D62 RID: 3426
		// (get) Token: 0x060022B2 RID: 8882 RVA: 0x00084370 File Offset: 0x00082570
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return NoitruPhieudinhduong.Schema.Columns[6];
			}
		}

		// Token: 0x060022B3 RID: 8883 RVA: 0x00084394 File Offset: 0x00082594
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060022B4 RID: 8884 RVA: 0x000843AC File Offset: 0x000825AC
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060022B5 RID: 8885 RVA: 0x000843C4 File Offset: 0x000825C4
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060022B6 RID: 8886 RVA: 0x000843CC File Offset: 0x000825CC
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060022B7 RID: 8887 RVA: 0x000843D5 File Offset: 0x000825D5
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060022B8 RID: 8888 RVA: 0x000843DE File Offset: 0x000825DE
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060022B9 RID: 8889 RVA: 0x000843E8 File Offset: 0x000825E8
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060022BA RID: 8890 RVA: 0x00084400 File Offset: 0x00082600
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060022BB RID: 8891 RVA: 0x00084418 File Offset: 0x00082618
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060022BC RID: 8892 RVA: 0x00084430 File Offset: 0x00082630
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060022BD RID: 8893 RVA: 0x00084448 File Offset: 0x00082648
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060022BE RID: 8894 RVA: 0x00084460 File Offset: 0x00082660
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060022BF RID: 8895 RVA: 0x00084477 File Offset: 0x00082677
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060022C0 RID: 8896 RVA: 0x0008447F File Offset: 0x0008267F
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060022C1 RID: 8897 RVA: 0x00084487 File Offset: 0x00082687
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060022C2 RID: 8898 RVA: 0x00084490 File Offset: 0x00082690
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060022C3 RID: 8899 RVA: 0x000844A8 File Offset: 0x000826A8
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060022C4 RID: 8900 RVA: 0x000844C0 File Offset: 0x000826C0
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060022C5 RID: 8901 RVA: 0x000844D8 File Offset: 0x000826D8
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060022C6 RID: 8902 RVA: 0x000844EF File Offset: 0x000826EF
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060022C7 RID: 8903 RVA: 0x000844FC File Offset: 0x000826FC
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060022C8 RID: 8904 RVA: 0x00084514 File Offset: 0x00082714
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060022C9 RID: 8905 RVA: 0x0008452C File Offset: 0x0008272C
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060022CA RID: 8906 RVA: 0x00084544 File Offset: 0x00082744
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060022CB RID: 8907 RVA: 0x0008455C File Offset: 0x0008275C
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060022CC RID: 8908 RVA: 0x00084574 File Offset: 0x00082774
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060022CD RID: 8909 RVA: 0x00084580 File Offset: 0x00082780
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060022CE RID: 8910 RVA: 0x00084597 File Offset: 0x00082797
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060022CF RID: 8911 RVA: 0x000845A0 File Offset: 0x000827A0
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060022D0 RID: 8912 RVA: 0x000845AC File Offset: 0x000827AC
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060022D1 RID: 8913 RVA: 0x000845C3 File Offset: 0x000827C3
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060022D2 RID: 8914 RVA: 0x000845CB File Offset: 0x000827CB
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060022D3 RID: 8915 RVA: 0x000845D3 File Offset: 0x000827D3
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060022D4 RID: 8916 RVA: 0x000845DC File Offset: 0x000827DC
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060022D5 RID: 8917 RVA: 0x000845F3 File Offset: 0x000827F3
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x060022D6 RID: 8918 RVA: 0x000845FC File Offset: 0x000827FC
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060022D7 RID: 8919 RVA: 0x00084613 File Offset: 0x00082813
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x060022D8 RID: 8920 RVA: 0x0008461C File Offset: 0x0008281C
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060022D9 RID: 8921 RVA: 0x00084634 File Offset: 0x00082834
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060022DA RID: 8922 RVA: 0x0008464C File Offset: 0x0008284C
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000108 RID: 264
		public struct Columns
		{
			// Token: 0x0400074A RID: 1866
			public static string Id = "Id";

			// Token: 0x0400074B RID: 1867
			public static string NgayLap = "Ngay_Lap";

			// Token: 0x0400074C RID: 1868
			public static string IdPhieudieutri = "Id_Phieudieutri";

			// Token: 0x0400074D RID: 1869
			public static string MaHoly = "Ma_Holy";

			// Token: 0x0400074E RID: 1870
			public static string MaDinhduong = "Ma_Dinhduong";

			// Token: 0x0400074F RID: 1871
			public static string NgayTao = "Ngay_tao";

			// Token: 0x04000750 RID: 1872
			public static string NguoiTao = "Nguoi_tao";
		}
	}
}
