using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000248 RID: 584
	[Serializable]
	public class TDutruThuoc : ActiveRecord<TDutruThuoc>, IActiveRecord, IRecordBase
	{
		// Token: 0x060048BC RID: 18620 RVA: 0x00125738 File Offset: 0x00123938
		public TDutruThuoc()
		{
			TDutruThuoc.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060048BD RID: 18621 RVA: 0x00125757 File Offset: 0x00123957
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060048BE RID: 18622 RVA: 0x00125764 File Offset: 0x00123964
		public TDutruThuoc(bool useDatabaseDefaults)
		{
			TDutruThuoc.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060048BF RID: 18623 RVA: 0x00125796 File Offset: 0x00123996
		public TDutruThuoc(object keyID)
		{
			TDutruThuoc.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060048C0 RID: 18624 RVA: 0x001257B6 File Offset: 0x001239B6
		public TDutruThuoc(string columnName, object columnValue)
		{
			TDutruThuoc.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060048C1 RID: 18625 RVA: 0x001257D7 File Offset: 0x001239D7
		protected static void SetSQLProps()
		{
			TDutruThuoc.GetTableSchema();
		}

		// Token: 0x060048C2 RID: 18626 RVA: 0x001257E0 File Offset: 0x001239E0
		public static Query CreateQuery()
		{
			return new Query(TDutruThuoc.Schema);
		}

		// Token: 0x170018CC RID: 6348
		// (get) Token: 0x060048C3 RID: 18627 RVA: 0x001257FC File Offset: 0x001239FC
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<TDutruThuoc>.BaseSchema == null)
				{
					TDutruThuoc.SetSQLProps();
				}
				return RecordBase<TDutruThuoc>.BaseSchema;
			}
		}

		// Token: 0x060048C4 RID: 18628 RVA: 0x00125828 File Offset: 0x00123A28
		private static void GetTableSchema()
		{
			if (!RecordBase<TDutruThuoc>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("t_dutru_thuoc", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_thuoc";
				tableColumn.DataType = DbType.Int32;
				tableColumn.MaxLength = 0;
				tableColumn.AutoIncrement = false;
				tableColumn.IsNullable = false;
				tableColumn.IsPrimaryKey = true;
				tableColumn.IsForeignKey = false;
				tableColumn.IsReadOnly = false;
				tableColumn.DefaultSetting = "";
				tableColumn.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn);
				TableSchema.TableColumn tableColumn2 = new TableSchema.TableColumn(table);
				tableColumn2.ColumnName = "id_kho";
				tableColumn2.DataType = DbType.Int16;
				tableColumn2.MaxLength = 0;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = true;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "kieu_thuoc_vt";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 10;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = true;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "soluong_dutru";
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
				tableColumn5.ColumnName = "id_khonhan";
				tableColumn5.DataType = DbType.Int16;
				tableColumn5.MaxLength = 0;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = false;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "id_thuockho";
				tableColumn6.DataType = DbType.Int32;
				tableColumn6.MaxLength = 0;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = false;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				RecordBase<TDutruThuoc>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("t_dutru_thuoc", table);
			}
		}

		// Token: 0x170018CD RID: 6349
		// (get) Token: 0x060048C5 RID: 18629 RVA: 0x00125B64 File Offset: 0x00123D64
		// (set) Token: 0x060048C6 RID: 18630 RVA: 0x00125B81 File Offset: 0x00123D81
		[XmlAttribute("IdThuoc")]
		[Bindable(true)]
		public int IdThuoc
		{
			get
			{
				return base.GetColumnValue<int>(TDutruThuoc.Columns.IdThuoc);
			}
			set
			{
				base.SetColumnValue(TDutruThuoc.Columns.IdThuoc, value);
			}
		}

		// Token: 0x170018CE RID: 6350
		// (get) Token: 0x060048C7 RID: 18631 RVA: 0x00125B98 File Offset: 0x00123D98
		// (set) Token: 0x060048C8 RID: 18632 RVA: 0x00125BB5 File Offset: 0x00123DB5
		[XmlAttribute("IdKho")]
		[Bindable(true)]
		public short IdKho
		{
			get
			{
				return base.GetColumnValue<short>(TDutruThuoc.Columns.IdKho);
			}
			set
			{
				base.SetColumnValue(TDutruThuoc.Columns.IdKho, value);
			}
		}

		// Token: 0x170018CF RID: 6351
		// (get) Token: 0x060048C9 RID: 18633 RVA: 0x00125BCC File Offset: 0x00123DCC
		// (set) Token: 0x060048CA RID: 18634 RVA: 0x00125BE9 File Offset: 0x00123DE9
		[Bindable(true)]
		[XmlAttribute("KieuThuocVt")]
		public string KieuThuocVt
		{
			get
			{
				return base.GetColumnValue<string>(TDutruThuoc.Columns.KieuThuocVt);
			}
			set
			{
				base.SetColumnValue(TDutruThuoc.Columns.KieuThuocVt, value);
			}
		}

		// Token: 0x170018D0 RID: 6352
		// (get) Token: 0x060048CB RID: 18635 RVA: 0x00125BFC File Offset: 0x00123DFC
		// (set) Token: 0x060048CC RID: 18636 RVA: 0x00125C19 File Offset: 0x00123E19
		[Bindable(true)]
		[XmlAttribute("SoluongDutru")]
		public int? SoluongDutru
		{
			get
			{
				return base.GetColumnValue<int?>(TDutruThuoc.Columns.SoluongDutru);
			}
			set
			{
				base.SetColumnValue(TDutruThuoc.Columns.SoluongDutru, value);
			}
		}

		// Token: 0x170018D1 RID: 6353
		// (get) Token: 0x060048CD RID: 18637 RVA: 0x00125C30 File Offset: 0x00123E30
		// (set) Token: 0x060048CE RID: 18638 RVA: 0x00125C4D File Offset: 0x00123E4D
		[Bindable(true)]
		[XmlAttribute("IdKhonhan")]
		public short IdKhonhan
		{
			get
			{
				return base.GetColumnValue<short>(TDutruThuoc.Columns.IdKhonhan);
			}
			set
			{
				base.SetColumnValue(TDutruThuoc.Columns.IdKhonhan, value);
			}
		}

		// Token: 0x170018D2 RID: 6354
		// (get) Token: 0x060048CF RID: 18639 RVA: 0x00125C64 File Offset: 0x00123E64
		// (set) Token: 0x060048D0 RID: 18640 RVA: 0x00125C81 File Offset: 0x00123E81
		[Bindable(true)]
		[XmlAttribute("IdThuockho")]
		public int IdThuockho
		{
			get
			{
				return base.GetColumnValue<int>(TDutruThuoc.Columns.IdThuockho);
			}
			set
			{
				base.SetColumnValue(TDutruThuoc.Columns.IdThuockho, value);
			}
		}

		// Token: 0x060048D1 RID: 18641 RVA: 0x00125C98 File Offset: 0x00123E98
		public static void Insert(int varIdThuoc, short varIdKho, string varKieuThuocVt, int? varSoluongDutru, short varIdKhonhan, int varIdThuockho)
		{
			TDutruThuoc tdutruThuoc = new TDutruThuoc();
			tdutruThuoc.IdThuoc = varIdThuoc;
			tdutruThuoc.IdKho = varIdKho;
			tdutruThuoc.KieuThuocVt = varKieuThuocVt;
			tdutruThuoc.SoluongDutru = varSoluongDutru;
			tdutruThuoc.IdKhonhan = varIdKhonhan;
			tdutruThuoc.IdThuockho = varIdThuockho;
			if (HttpContext.Current != null)
			{
				tdutruThuoc.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tdutruThuoc.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x060048D2 RID: 18642 RVA: 0x00125D20 File Offset: 0x00123F20
		public static void Update(int varIdThuoc, short varIdKho, string varKieuThuocVt, int? varSoluongDutru, short varIdKhonhan, int varIdThuockho)
		{
			TDutruThuoc tdutruThuoc = new TDutruThuoc();
			tdutruThuoc.IdThuoc = varIdThuoc;
			tdutruThuoc.IdKho = varIdKho;
			tdutruThuoc.KieuThuocVt = varKieuThuocVt;
			tdutruThuoc.SoluongDutru = varSoluongDutru;
			tdutruThuoc.IdKhonhan = varIdKhonhan;
			tdutruThuoc.IdThuockho = varIdThuockho;
			tdutruThuoc.IsNew = false;
			if (HttpContext.Current != null)
			{
				tdutruThuoc.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tdutruThuoc.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x170018D3 RID: 6355
		// (get) Token: 0x060048D3 RID: 18643 RVA: 0x00125DB0 File Offset: 0x00123FB0
		public static TableSchema.TableColumn IdThuocColumn
		{
			get
			{
				return TDutruThuoc.Schema.Columns[0];
			}
		}

		// Token: 0x170018D4 RID: 6356
		// (get) Token: 0x060048D4 RID: 18644 RVA: 0x00125DD4 File Offset: 0x00123FD4
		public static TableSchema.TableColumn IdKhoColumn
		{
			get
			{
				return TDutruThuoc.Schema.Columns[1];
			}
		}

		// Token: 0x170018D5 RID: 6357
		// (get) Token: 0x060048D5 RID: 18645 RVA: 0x00125DF8 File Offset: 0x00123FF8
		public static TableSchema.TableColumn KieuThuocVtColumn
		{
			get
			{
				return TDutruThuoc.Schema.Columns[2];
			}
		}

		// Token: 0x170018D6 RID: 6358
		// (get) Token: 0x060048D6 RID: 18646 RVA: 0x00125E1C File Offset: 0x0012401C
		public static TableSchema.TableColumn SoluongDutruColumn
		{
			get
			{
				return TDutruThuoc.Schema.Columns[3];
			}
		}

		// Token: 0x170018D7 RID: 6359
		// (get) Token: 0x060048D7 RID: 18647 RVA: 0x00125E40 File Offset: 0x00124040
		public static TableSchema.TableColumn IdKhonhanColumn
		{
			get
			{
				return TDutruThuoc.Schema.Columns[4];
			}
		}

		// Token: 0x170018D8 RID: 6360
		// (get) Token: 0x060048D8 RID: 18648 RVA: 0x00125E64 File Offset: 0x00124064
		public static TableSchema.TableColumn IdThuockhoColumn
		{
			get
			{
				return TDutruThuoc.Schema.Columns[5];
			}
		}

		// Token: 0x060048D9 RID: 18649 RVA: 0x00125E88 File Offset: 0x00124088
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060048DA RID: 18650 RVA: 0x00125EA0 File Offset: 0x001240A0
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060048DB RID: 18651 RVA: 0x00125EB8 File Offset: 0x001240B8
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060048DC RID: 18652 RVA: 0x00125EC0 File Offset: 0x001240C0
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060048DD RID: 18653 RVA: 0x00125EC9 File Offset: 0x001240C9
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060048DE RID: 18654 RVA: 0x00125ED2 File Offset: 0x001240D2
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060048DF RID: 18655 RVA: 0x00125EDC File Offset: 0x001240DC
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060048E0 RID: 18656 RVA: 0x00125EF4 File Offset: 0x001240F4
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060048E1 RID: 18657 RVA: 0x00125F0C File Offset: 0x0012410C
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060048E2 RID: 18658 RVA: 0x00125F24 File Offset: 0x00124124
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060048E3 RID: 18659 RVA: 0x00125F3C File Offset: 0x0012413C
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060048E4 RID: 18660 RVA: 0x00125F54 File Offset: 0x00124154
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060048E5 RID: 18661 RVA: 0x00125F6B File Offset: 0x0012416B
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060048E6 RID: 18662 RVA: 0x00125F73 File Offset: 0x00124173
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060048E7 RID: 18663 RVA: 0x00125F7B File Offset: 0x0012417B
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060048E8 RID: 18664 RVA: 0x00125F84 File Offset: 0x00124184
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060048E9 RID: 18665 RVA: 0x00125F9C File Offset: 0x0012419C
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060048EA RID: 18666 RVA: 0x00125FB4 File Offset: 0x001241B4
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060048EB RID: 18667 RVA: 0x00125FCC File Offset: 0x001241CC
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060048EC RID: 18668 RVA: 0x00125FE3 File Offset: 0x001241E3
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060048ED RID: 18669 RVA: 0x00125FF0 File Offset: 0x001241F0
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060048EE RID: 18670 RVA: 0x00126008 File Offset: 0x00124208
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060048EF RID: 18671 RVA: 0x00126020 File Offset: 0x00124220
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060048F0 RID: 18672 RVA: 0x00126038 File Offset: 0x00124238
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060048F1 RID: 18673 RVA: 0x00126050 File Offset: 0x00124250
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060048F2 RID: 18674 RVA: 0x00126068 File Offset: 0x00124268
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060048F3 RID: 18675 RVA: 0x00126074 File Offset: 0x00124274
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060048F4 RID: 18676 RVA: 0x0012608B File Offset: 0x0012428B
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060048F5 RID: 18677 RVA: 0x00126094 File Offset: 0x00124294
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060048F6 RID: 18678 RVA: 0x001260A0 File Offset: 0x001242A0
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060048F7 RID: 18679 RVA: 0x001260B7 File Offset: 0x001242B7
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060048F8 RID: 18680 RVA: 0x001260BF File Offset: 0x001242BF
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060048F9 RID: 18681 RVA: 0x001260C7 File Offset: 0x001242C7
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060048FA RID: 18682 RVA: 0x001260D0 File Offset: 0x001242D0
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060048FB RID: 18683 RVA: 0x001260E7 File Offset: 0x001242E7
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x060048FC RID: 18684 RVA: 0x001260F0 File Offset: 0x001242F0
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060048FD RID: 18685 RVA: 0x00126107 File Offset: 0x00124307
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x060048FE RID: 18686 RVA: 0x00126110 File Offset: 0x00124310
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060048FF RID: 18687 RVA: 0x00126128 File Offset: 0x00124328
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06004900 RID: 18688 RVA: 0x00126140 File Offset: 0x00124340
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000249 RID: 585
		public struct Columns
		{
			// Token: 0x04000D72 RID: 3442
			public static string IdThuoc = "id_thuoc";

			// Token: 0x04000D73 RID: 3443
			public static string IdKho = "id_kho";

			// Token: 0x04000D74 RID: 3444
			public static string KieuThuocVt = "kieu_thuoc_vt";

			// Token: 0x04000D75 RID: 3445
			public static string SoluongDutru = "soluong_dutru";

			// Token: 0x04000D76 RID: 3446
			public static string IdKhonhan = "id_khonhan";

			// Token: 0x04000D77 RID: 3447
			public static string IdThuockho = "id_thuockho";
		}
	}
}
