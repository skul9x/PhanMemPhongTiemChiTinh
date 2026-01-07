using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000250 RID: 592
	[Serializable]
	public class TLichsuHieuchinhDonthuoc : ActiveRecord<TLichsuHieuchinhDonthuoc>, IActiveRecord, IRecordBase
	{
		// Token: 0x06004959 RID: 18777 RVA: 0x00127058 File Offset: 0x00125258
		public TLichsuHieuchinhDonthuoc()
		{
			TLichsuHieuchinhDonthuoc.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x0600495A RID: 18778 RVA: 0x00127077 File Offset: 0x00125277
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x0600495B RID: 18779 RVA: 0x00127084 File Offset: 0x00125284
		public TLichsuHieuchinhDonthuoc(bool useDatabaseDefaults)
		{
			TLichsuHieuchinhDonthuoc.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x0600495C RID: 18780 RVA: 0x001270B6 File Offset: 0x001252B6
		public TLichsuHieuchinhDonthuoc(object keyID)
		{
			TLichsuHieuchinhDonthuoc.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x0600495D RID: 18781 RVA: 0x001270D6 File Offset: 0x001252D6
		public TLichsuHieuchinhDonthuoc(string columnName, object columnValue)
		{
			TLichsuHieuchinhDonthuoc.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x0600495E RID: 18782 RVA: 0x001270F7 File Offset: 0x001252F7
		protected static void SetSQLProps()
		{
			TLichsuHieuchinhDonthuoc.GetTableSchema();
		}

		// Token: 0x0600495F RID: 18783 RVA: 0x00127100 File Offset: 0x00125300
		public static Query CreateQuery()
		{
			return new Query(TLichsuHieuchinhDonthuoc.Schema);
		}

		// Token: 0x170018E4 RID: 6372
		// (get) Token: 0x06004960 RID: 18784 RVA: 0x0012711C File Offset: 0x0012531C
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<TLichsuHieuchinhDonthuoc>.BaseSchema == null)
				{
					TLichsuHieuchinhDonthuoc.SetSQLProps();
				}
				return RecordBase<TLichsuHieuchinhDonthuoc>.BaseSchema;
			}
		}

		// Token: 0x06004961 RID: 18785 RVA: 0x00127148 File Offset: 0x00125348
		private static void GetTableSchema()
		{
			if (!RecordBase<TLichsuHieuchinhDonthuoc>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("t_lichsu_hieuchinh_donthuoc", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_hieuchinh";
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
				tableColumn2.ColumnName = "nguoi_tao";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 30;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "ngay_tao";
				tableColumn3.DataType = DbType.DateTime;
				tableColumn3.MaxLength = 0;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				RecordBase<TLichsuHieuchinhDonthuoc>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("t_lichsu_hieuchinh_donthuoc", table);
			}
		}

		// Token: 0x170018E5 RID: 6373
		// (get) Token: 0x06004962 RID: 18786 RVA: 0x0012730C File Offset: 0x0012550C
		// (set) Token: 0x06004963 RID: 18787 RVA: 0x00127329 File Offset: 0x00125529
		[XmlAttribute("IdHieuchinh")]
		[Bindable(true)]
		public long IdHieuchinh
		{
			get
			{
				return base.GetColumnValue<long>(TLichsuHieuchinhDonthuoc.Columns.IdHieuchinh);
			}
			set
			{
				base.SetColumnValue(TLichsuHieuchinhDonthuoc.Columns.IdHieuchinh, value);
			}
		}

		// Token: 0x170018E6 RID: 6374
		// (get) Token: 0x06004964 RID: 18788 RVA: 0x00127340 File Offset: 0x00125540
		// (set) Token: 0x06004965 RID: 18789 RVA: 0x0012735D File Offset: 0x0012555D
		[Bindable(true)]
		[XmlAttribute("NguoiTao")]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(TLichsuHieuchinhDonthuoc.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(TLichsuHieuchinhDonthuoc.Columns.NguoiTao, value);
			}
		}

		// Token: 0x170018E7 RID: 6375
		// (get) Token: 0x06004966 RID: 18790 RVA: 0x00127370 File Offset: 0x00125570
		// (set) Token: 0x06004967 RID: 18791 RVA: 0x0012738D File Offset: 0x0012558D
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
		public DateTime NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime>(TLichsuHieuchinhDonthuoc.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(TLichsuHieuchinhDonthuoc.Columns.NgayTao, value);
			}
		}

		// Token: 0x06004968 RID: 18792 RVA: 0x001273A4 File Offset: 0x001255A4
		public static void Insert(string varNguoiTao, DateTime varNgayTao)
		{
			TLichsuHieuchinhDonthuoc tlichsuHieuchinhDonthuoc = new TLichsuHieuchinhDonthuoc();
			tlichsuHieuchinhDonthuoc.NguoiTao = varNguoiTao;
			tlichsuHieuchinhDonthuoc.NgayTao = varNgayTao;
			if (HttpContext.Current != null)
			{
				tlichsuHieuchinhDonthuoc.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tlichsuHieuchinhDonthuoc.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06004969 RID: 18793 RVA: 0x00127408 File Offset: 0x00125608
		public static void Update(long varIdHieuchinh, string varNguoiTao, DateTime varNgayTao)
		{
			TLichsuHieuchinhDonthuoc tlichsuHieuchinhDonthuoc = new TLichsuHieuchinhDonthuoc();
			tlichsuHieuchinhDonthuoc.IdHieuchinh = varIdHieuchinh;
			tlichsuHieuchinhDonthuoc.NguoiTao = varNguoiTao;
			tlichsuHieuchinhDonthuoc.NgayTao = varNgayTao;
			tlichsuHieuchinhDonthuoc.IsNew = false;
			if (HttpContext.Current != null)
			{
				tlichsuHieuchinhDonthuoc.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tlichsuHieuchinhDonthuoc.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x170018E8 RID: 6376
		// (get) Token: 0x0600496A RID: 18794 RVA: 0x0012747C File Offset: 0x0012567C
		public static TableSchema.TableColumn IdHieuchinhColumn
		{
			get
			{
				return TLichsuHieuchinhDonthuoc.Schema.Columns[0];
			}
		}

		// Token: 0x170018E9 RID: 6377
		// (get) Token: 0x0600496B RID: 18795 RVA: 0x001274A0 File Offset: 0x001256A0
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return TLichsuHieuchinhDonthuoc.Schema.Columns[1];
			}
		}

		// Token: 0x170018EA RID: 6378
		// (get) Token: 0x0600496C RID: 18796 RVA: 0x001274C4 File Offset: 0x001256C4
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return TLichsuHieuchinhDonthuoc.Schema.Columns[2];
			}
		}

		// Token: 0x0600496D RID: 18797 RVA: 0x001274E8 File Offset: 0x001256E8
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x0600496E RID: 18798 RVA: 0x00127500 File Offset: 0x00125700
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x0600496F RID: 18799 RVA: 0x00127518 File Offset: 0x00125718
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06004970 RID: 18800 RVA: 0x00127520 File Offset: 0x00125720
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06004971 RID: 18801 RVA: 0x00127529 File Offset: 0x00125729
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06004972 RID: 18802 RVA: 0x00127532 File Offset: 0x00125732
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06004973 RID: 18803 RVA: 0x0012753C File Offset: 0x0012573C
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06004974 RID: 18804 RVA: 0x00127554 File Offset: 0x00125754
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06004975 RID: 18805 RVA: 0x0012756C File Offset: 0x0012576C
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06004976 RID: 18806 RVA: 0x00127584 File Offset: 0x00125784
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06004977 RID: 18807 RVA: 0x0012759C File Offset: 0x0012579C
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06004978 RID: 18808 RVA: 0x001275B4 File Offset: 0x001257B4
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06004979 RID: 18809 RVA: 0x001275CB File Offset: 0x001257CB
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x0600497A RID: 18810 RVA: 0x001275D3 File Offset: 0x001257D3
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x0600497B RID: 18811 RVA: 0x001275DB File Offset: 0x001257DB
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x0600497C RID: 18812 RVA: 0x001275E4 File Offset: 0x001257E4
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x0600497D RID: 18813 RVA: 0x001275FC File Offset: 0x001257FC
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x0600497E RID: 18814 RVA: 0x00127614 File Offset: 0x00125814
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x0600497F RID: 18815 RVA: 0x0012762C File Offset: 0x0012582C
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06004980 RID: 18816 RVA: 0x00127643 File Offset: 0x00125843
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06004981 RID: 18817 RVA: 0x00127650 File Offset: 0x00125850
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06004982 RID: 18818 RVA: 0x00127668 File Offset: 0x00125868
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06004983 RID: 18819 RVA: 0x00127680 File Offset: 0x00125880
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06004984 RID: 18820 RVA: 0x00127698 File Offset: 0x00125898
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06004985 RID: 18821 RVA: 0x001276B0 File Offset: 0x001258B0
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06004986 RID: 18822 RVA: 0x001276C8 File Offset: 0x001258C8
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06004987 RID: 18823 RVA: 0x001276D4 File Offset: 0x001258D4
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06004988 RID: 18824 RVA: 0x001276EB File Offset: 0x001258EB
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06004989 RID: 18825 RVA: 0x001276F4 File Offset: 0x001258F4
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x0600498A RID: 18826 RVA: 0x00127700 File Offset: 0x00125900
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x0600498B RID: 18827 RVA: 0x00127717 File Offset: 0x00125917
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x0600498C RID: 18828 RVA: 0x0012771F File Offset: 0x0012591F
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x0600498D RID: 18829 RVA: 0x00127727 File Offset: 0x00125927
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x0600498E RID: 18830 RVA: 0x00127730 File Offset: 0x00125930
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x0600498F RID: 18831 RVA: 0x00127747 File Offset: 0x00125947
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06004990 RID: 18832 RVA: 0x00127750 File Offset: 0x00125950
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06004991 RID: 18833 RVA: 0x00127767 File Offset: 0x00125967
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06004992 RID: 18834 RVA: 0x00127770 File Offset: 0x00125970
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06004993 RID: 18835 RVA: 0x00127788 File Offset: 0x00125988
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06004994 RID: 18836 RVA: 0x001277A0 File Offset: 0x001259A0
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000251 RID: 593
		public struct Columns
		{
			// Token: 0x04000D80 RID: 3456
			public static string IdHieuchinh = "id_hieuchinh";

			// Token: 0x04000D81 RID: 3457
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000D82 RID: 3458
			public static string NgayTao = "ngay_tao";
		}
	}
}
