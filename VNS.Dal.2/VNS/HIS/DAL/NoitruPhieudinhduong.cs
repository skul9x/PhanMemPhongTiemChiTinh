using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200018F RID: 399
	[Serializable]
	public class NoitruPhieudinhduong : ActiveRecord<NoitruPhieudinhduong>, IActiveRecord, IRecordBase
	{
		// Token: 0x0600361E RID: 13854 RVA: 0x000CE924 File Offset: 0x000CCB24
		public NoitruPhieudinhduong()
		{
			NoitruPhieudinhduong.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x0600361F RID: 13855 RVA: 0x000CE943 File Offset: 0x000CCB43
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06003620 RID: 13856 RVA: 0x000CE950 File Offset: 0x000CCB50
		public NoitruPhieudinhduong(bool useDatabaseDefaults)
		{
			NoitruPhieudinhduong.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06003621 RID: 13857 RVA: 0x000CE982 File Offset: 0x000CCB82
		public NoitruPhieudinhduong(object keyID)
		{
			NoitruPhieudinhduong.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06003622 RID: 13858 RVA: 0x000CE9A2 File Offset: 0x000CCBA2
		public NoitruPhieudinhduong(string columnName, object columnValue)
		{
			NoitruPhieudinhduong.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06003623 RID: 13859 RVA: 0x000CE9C3 File Offset: 0x000CCBC3
		protected static void SetSQLProps()
		{
			NoitruPhieudinhduong.GetTableSchema();
		}

		// Token: 0x06003624 RID: 13860 RVA: 0x000CE9CC File Offset: 0x000CCBCC
		public static Query CreateQuery()
		{
			return new Query(NoitruPhieudinhduong.Schema);
		}

		// Token: 0x1700151A RID: 5402
		// (get) Token: 0x06003625 RID: 13861 RVA: 0x000CE9E8 File Offset: 0x000CCBE8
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

		// Token: 0x06003626 RID: 13862 RVA: 0x000CEA14 File Offset: 0x000CCC14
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

		// Token: 0x1700151B RID: 5403
		// (get) Token: 0x06003627 RID: 13863 RVA: 0x000CEDCC File Offset: 0x000CCFCC
		// (set) Token: 0x06003628 RID: 13864 RVA: 0x000CEDE9 File Offset: 0x000CCFE9
		[XmlAttribute("Id")]
		[Bindable(true)]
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

		// Token: 0x1700151C RID: 5404
		// (get) Token: 0x06003629 RID: 13865 RVA: 0x000CEE00 File Offset: 0x000CD000
		// (set) Token: 0x0600362A RID: 13866 RVA: 0x000CEE1D File Offset: 0x000CD01D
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

		// Token: 0x1700151D RID: 5405
		// (get) Token: 0x0600362B RID: 13867 RVA: 0x000CEE34 File Offset: 0x000CD034
		// (set) Token: 0x0600362C RID: 13868 RVA: 0x000CEE51 File Offset: 0x000CD051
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

		// Token: 0x1700151E RID: 5406
		// (get) Token: 0x0600362D RID: 13869 RVA: 0x000CEE68 File Offset: 0x000CD068
		// (set) Token: 0x0600362E RID: 13870 RVA: 0x000CEE85 File Offset: 0x000CD085
		[Bindable(true)]
		[XmlAttribute("MaHoly")]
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

		// Token: 0x1700151F RID: 5407
		// (get) Token: 0x0600362F RID: 13871 RVA: 0x000CEE98 File Offset: 0x000CD098
		// (set) Token: 0x06003630 RID: 13872 RVA: 0x000CEEB5 File Offset: 0x000CD0B5
		[XmlAttribute("MaDinhduong")]
		[Bindable(true)]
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

		// Token: 0x17001520 RID: 5408
		// (get) Token: 0x06003631 RID: 13873 RVA: 0x000CEEC8 File Offset: 0x000CD0C8
		// (set) Token: 0x06003632 RID: 13874 RVA: 0x000CEEE5 File Offset: 0x000CD0E5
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

		// Token: 0x17001521 RID: 5409
		// (get) Token: 0x06003633 RID: 13875 RVA: 0x000CEEFC File Offset: 0x000CD0FC
		// (set) Token: 0x06003634 RID: 13876 RVA: 0x000CEF19 File Offset: 0x000CD119
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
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

		// Token: 0x06003635 RID: 13877 RVA: 0x000CEF2C File Offset: 0x000CD12C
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

		// Token: 0x06003636 RID: 13878 RVA: 0x000CEFB4 File Offset: 0x000CD1B4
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

		// Token: 0x17001522 RID: 5410
		// (get) Token: 0x06003637 RID: 13879 RVA: 0x000CF04C File Offset: 0x000CD24C
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return NoitruPhieudinhduong.Schema.Columns[0];
			}
		}

		// Token: 0x17001523 RID: 5411
		// (get) Token: 0x06003638 RID: 13880 RVA: 0x000CF070 File Offset: 0x000CD270
		public static TableSchema.TableColumn NgayLapColumn
		{
			get
			{
				return NoitruPhieudinhduong.Schema.Columns[1];
			}
		}

		// Token: 0x17001524 RID: 5412
		// (get) Token: 0x06003639 RID: 13881 RVA: 0x000CF094 File Offset: 0x000CD294
		public static TableSchema.TableColumn IdPhieudieutriColumn
		{
			get
			{
				return NoitruPhieudinhduong.Schema.Columns[2];
			}
		}

		// Token: 0x17001525 RID: 5413
		// (get) Token: 0x0600363A RID: 13882 RVA: 0x000CF0B8 File Offset: 0x000CD2B8
		public static TableSchema.TableColumn MaHolyColumn
		{
			get
			{
				return NoitruPhieudinhduong.Schema.Columns[3];
			}
		}

		// Token: 0x17001526 RID: 5414
		// (get) Token: 0x0600363B RID: 13883 RVA: 0x000CF0DC File Offset: 0x000CD2DC
		public static TableSchema.TableColumn MaDinhduongColumn
		{
			get
			{
				return NoitruPhieudinhduong.Schema.Columns[4];
			}
		}

		// Token: 0x17001527 RID: 5415
		// (get) Token: 0x0600363C RID: 13884 RVA: 0x000CF100 File Offset: 0x000CD300
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return NoitruPhieudinhduong.Schema.Columns[5];
			}
		}

		// Token: 0x17001528 RID: 5416
		// (get) Token: 0x0600363D RID: 13885 RVA: 0x000CF124 File Offset: 0x000CD324
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return NoitruPhieudinhduong.Schema.Columns[6];
			}
		}

		// Token: 0x0600363E RID: 13886 RVA: 0x000CF148 File Offset: 0x000CD348
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x0600363F RID: 13887 RVA: 0x000CF160 File Offset: 0x000CD360
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06003640 RID: 13888 RVA: 0x000CF178 File Offset: 0x000CD378
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06003641 RID: 13889 RVA: 0x000CF180 File Offset: 0x000CD380
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003642 RID: 13890 RVA: 0x000CF189 File Offset: 0x000CD389
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003643 RID: 13891 RVA: 0x000CF192 File Offset: 0x000CD392
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003644 RID: 13892 RVA: 0x000CF19C File Offset: 0x000CD39C
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06003645 RID: 13893 RVA: 0x000CF1B4 File Offset: 0x000CD3B4
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06003646 RID: 13894 RVA: 0x000CF1CC File Offset: 0x000CD3CC
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06003647 RID: 13895 RVA: 0x000CF1E4 File Offset: 0x000CD3E4
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06003648 RID: 13896 RVA: 0x000CF1FC File Offset: 0x000CD3FC
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06003649 RID: 13897 RVA: 0x000CF214 File Offset: 0x000CD414
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x0600364A RID: 13898 RVA: 0x000CF22B File Offset: 0x000CD42B
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x0600364B RID: 13899 RVA: 0x000CF233 File Offset: 0x000CD433
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x0600364C RID: 13900 RVA: 0x000CF23B File Offset: 0x000CD43B
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x0600364D RID: 13901 RVA: 0x000CF244 File Offset: 0x000CD444
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x0600364E RID: 13902 RVA: 0x000CF25C File Offset: 0x000CD45C
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x0600364F RID: 13903 RVA: 0x000CF274 File Offset: 0x000CD474
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06003650 RID: 13904 RVA: 0x000CF28C File Offset: 0x000CD48C
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06003651 RID: 13905 RVA: 0x000CF2A3 File Offset: 0x000CD4A3
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06003652 RID: 13906 RVA: 0x000CF2B0 File Offset: 0x000CD4B0
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06003653 RID: 13907 RVA: 0x000CF2C8 File Offset: 0x000CD4C8
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06003654 RID: 13908 RVA: 0x000CF2E0 File Offset: 0x000CD4E0
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06003655 RID: 13909 RVA: 0x000CF2F8 File Offset: 0x000CD4F8
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06003656 RID: 13910 RVA: 0x000CF310 File Offset: 0x000CD510
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06003657 RID: 13911 RVA: 0x000CF328 File Offset: 0x000CD528
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06003658 RID: 13912 RVA: 0x000CF334 File Offset: 0x000CD534
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06003659 RID: 13913 RVA: 0x000CF34B File Offset: 0x000CD54B
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x0600365A RID: 13914 RVA: 0x000CF354 File Offset: 0x000CD554
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x0600365B RID: 13915 RVA: 0x000CF360 File Offset: 0x000CD560
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x0600365C RID: 13916 RVA: 0x000CF377 File Offset: 0x000CD577
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x0600365D RID: 13917 RVA: 0x000CF37F File Offset: 0x000CD57F
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x0600365E RID: 13918 RVA: 0x000CF387 File Offset: 0x000CD587
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x0600365F RID: 13919 RVA: 0x000CF390 File Offset: 0x000CD590
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06003660 RID: 13920 RVA: 0x000CF3A7 File Offset: 0x000CD5A7
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06003661 RID: 13921 RVA: 0x000CF3B0 File Offset: 0x000CD5B0
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06003662 RID: 13922 RVA: 0x000CF3C7 File Offset: 0x000CD5C7
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06003663 RID: 13923 RVA: 0x000CF3D0 File Offset: 0x000CD5D0
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06003664 RID: 13924 RVA: 0x000CF3E8 File Offset: 0x000CD5E8
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06003665 RID: 13925 RVA: 0x000CF400 File Offset: 0x000CD600
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000190 RID: 400
		public struct Columns
		{
			// Token: 0x04000B6B RID: 2923
			public static string Id = "Id";

			// Token: 0x04000B6C RID: 2924
			public static string NgayLap = "Ngay_Lap";

			// Token: 0x04000B6D RID: 2925
			public static string IdPhieudieutri = "Id_Phieudieutri";

			// Token: 0x04000B6E RID: 2926
			public static string MaHoly = "Ma_Holy";

			// Token: 0x04000B6F RID: 2927
			public static string MaDinhduong = "Ma_Dinhduong";

			// Token: 0x04000B70 RID: 2928
			public static string NgayTao = "Ngay_tao";

			// Token: 0x04000B71 RID: 2929
			public static string NguoiTao = "Nguoi_tao";
		}
	}
}
