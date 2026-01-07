using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000280 RID: 640
	[Serializable]
	public class TThanhphanKiemke : ActiveRecord<TThanhphanKiemke>, IActiveRecord, IRecordBase
	{
		// Token: 0x06004F2A RID: 20266 RVA: 0x0013BE70 File Offset: 0x0013A070
		public TThanhphanKiemke()
		{
			TThanhphanKiemke.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06004F2B RID: 20267 RVA: 0x0013BE8F File Offset: 0x0013A08F
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06004F2C RID: 20268 RVA: 0x0013BE9C File Offset: 0x0013A09C
		public TThanhphanKiemke(bool useDatabaseDefaults)
		{
			TThanhphanKiemke.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06004F2D RID: 20269 RVA: 0x0013BECE File Offset: 0x0013A0CE
		public TThanhphanKiemke(object keyID)
		{
			TThanhphanKiemke.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06004F2E RID: 20270 RVA: 0x0013BEEE File Offset: 0x0013A0EE
		public TThanhphanKiemke(string columnName, object columnValue)
		{
			TThanhphanKiemke.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06004F2F RID: 20271 RVA: 0x0013BF0F File Offset: 0x0013A10F
		protected static void SetSQLProps()
		{
			TThanhphanKiemke.GetTableSchema();
		}

		// Token: 0x06004F30 RID: 20272 RVA: 0x0013BF18 File Offset: 0x0013A118
		public static Query CreateQuery()
		{
			return new Query(TThanhphanKiemke.Schema);
		}

		// Token: 0x17001AE4 RID: 6884
		// (get) Token: 0x06004F31 RID: 20273 RVA: 0x0013BF34 File Offset: 0x0013A134
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<TThanhphanKiemke>.BaseSchema == null)
				{
					TThanhphanKiemke.SetSQLProps();
				}
				return RecordBase<TThanhphanKiemke>.BaseSchema;
			}
		}

		// Token: 0x06004F32 RID: 20274 RVA: 0x0013BF60 File Offset: 0x0013A160
		private static void GetTableSchema()
		{
			if (!RecordBase<TThanhphanKiemke>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("t_thanhphan_kiemke", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id";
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
				tableColumn2.ColumnName = "id_kho";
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
				tableColumn3.ColumnName = "thanh_phan";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 1073741823;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = true;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "mota";
				tableColumn4.DataType = DbType.AnsiString;
				tableColumn4.MaxLength = 50;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = true;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				RecordBase<TThanhphanKiemke>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("t_thanhphan_kiemke", table);
			}
		}

		// Token: 0x17001AE5 RID: 6885
		// (get) Token: 0x06004F33 RID: 20275 RVA: 0x0013C1A4 File Offset: 0x0013A3A4
		// (set) Token: 0x06004F34 RID: 20276 RVA: 0x0013C1C1 File Offset: 0x0013A3C1
		[Bindable(true)]
		[XmlAttribute("Id")]
		public int Id
		{
			get
			{
				return base.GetColumnValue<int>(TThanhphanKiemke.Columns.Id);
			}
			set
			{
				base.SetColumnValue(TThanhphanKiemke.Columns.Id, value);
			}
		}

		// Token: 0x17001AE6 RID: 6886
		// (get) Token: 0x06004F35 RID: 20277 RVA: 0x0013C1D8 File Offset: 0x0013A3D8
		// (set) Token: 0x06004F36 RID: 20278 RVA: 0x0013C1F5 File Offset: 0x0013A3F5
		[Bindable(true)]
		[XmlAttribute("IdKho")]
		public int? IdKho
		{
			get
			{
				return base.GetColumnValue<int?>(TThanhphanKiemke.Columns.IdKho);
			}
			set
			{
				base.SetColumnValue(TThanhphanKiemke.Columns.IdKho, value);
			}
		}

		// Token: 0x17001AE7 RID: 6887
		// (get) Token: 0x06004F37 RID: 20279 RVA: 0x0013C20C File Offset: 0x0013A40C
		// (set) Token: 0x06004F38 RID: 20280 RVA: 0x0013C229 File Offset: 0x0013A429
		[Bindable(true)]
		[XmlAttribute("ThanhPhan")]
		public string ThanhPhan
		{
			get
			{
				return base.GetColumnValue<string>(TThanhphanKiemke.Columns.ThanhPhan);
			}
			set
			{
				base.SetColumnValue(TThanhphanKiemke.Columns.ThanhPhan, value);
			}
		}

		// Token: 0x17001AE8 RID: 6888
		// (get) Token: 0x06004F39 RID: 20281 RVA: 0x0013C23C File Offset: 0x0013A43C
		// (set) Token: 0x06004F3A RID: 20282 RVA: 0x0013C259 File Offset: 0x0013A459
		[XmlAttribute("Mota")]
		[Bindable(true)]
		public string Mota
		{
			get
			{
				return base.GetColumnValue<string>(TThanhphanKiemke.Columns.Mota);
			}
			set
			{
				base.SetColumnValue(TThanhphanKiemke.Columns.Mota, value);
			}
		}

		// Token: 0x06004F3B RID: 20283 RVA: 0x0013C26C File Offset: 0x0013A46C
		public static void Insert(int? varIdKho, string varThanhPhan, string varMota)
		{
			TThanhphanKiemke tthanhphanKiemke = new TThanhphanKiemke();
			tthanhphanKiemke.IdKho = varIdKho;
			tthanhphanKiemke.ThanhPhan = varThanhPhan;
			tthanhphanKiemke.Mota = varMota;
			if (HttpContext.Current != null)
			{
				tthanhphanKiemke.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tthanhphanKiemke.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06004F3C RID: 20284 RVA: 0x0013C2D8 File Offset: 0x0013A4D8
		public static void Update(int varId, int? varIdKho, string varThanhPhan, string varMota)
		{
			TThanhphanKiemke tthanhphanKiemke = new TThanhphanKiemke();
			tthanhphanKiemke.Id = varId;
			tthanhphanKiemke.IdKho = varIdKho;
			tthanhphanKiemke.ThanhPhan = varThanhPhan;
			tthanhphanKiemke.Mota = varMota;
			tthanhphanKiemke.IsNew = false;
			if (HttpContext.Current != null)
			{
				tthanhphanKiemke.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tthanhphanKiemke.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17001AE9 RID: 6889
		// (get) Token: 0x06004F3D RID: 20285 RVA: 0x0013C354 File Offset: 0x0013A554
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return TThanhphanKiemke.Schema.Columns[0];
			}
		}

		// Token: 0x17001AEA RID: 6890
		// (get) Token: 0x06004F3E RID: 20286 RVA: 0x0013C378 File Offset: 0x0013A578
		public static TableSchema.TableColumn IdKhoColumn
		{
			get
			{
				return TThanhphanKiemke.Schema.Columns[1];
			}
		}

		// Token: 0x17001AEB RID: 6891
		// (get) Token: 0x06004F3F RID: 20287 RVA: 0x0013C39C File Offset: 0x0013A59C
		public static TableSchema.TableColumn ThanhPhanColumn
		{
			get
			{
				return TThanhphanKiemke.Schema.Columns[2];
			}
		}

		// Token: 0x17001AEC RID: 6892
		// (get) Token: 0x06004F40 RID: 20288 RVA: 0x0013C3C0 File Offset: 0x0013A5C0
		public static TableSchema.TableColumn MotaColumn
		{
			get
			{
				return TThanhphanKiemke.Schema.Columns[3];
			}
		}

		// Token: 0x06004F41 RID: 20289 RVA: 0x0013C3E4 File Offset: 0x0013A5E4
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06004F42 RID: 20290 RVA: 0x0013C3FC File Offset: 0x0013A5FC
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06004F43 RID: 20291 RVA: 0x0013C414 File Offset: 0x0013A614
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06004F44 RID: 20292 RVA: 0x0013C41C File Offset: 0x0013A61C
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06004F45 RID: 20293 RVA: 0x0013C425 File Offset: 0x0013A625
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06004F46 RID: 20294 RVA: 0x0013C42E File Offset: 0x0013A62E
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06004F47 RID: 20295 RVA: 0x0013C438 File Offset: 0x0013A638
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06004F48 RID: 20296 RVA: 0x0013C450 File Offset: 0x0013A650
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06004F49 RID: 20297 RVA: 0x0013C468 File Offset: 0x0013A668
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06004F4A RID: 20298 RVA: 0x0013C480 File Offset: 0x0013A680
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06004F4B RID: 20299 RVA: 0x0013C498 File Offset: 0x0013A698
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06004F4C RID: 20300 RVA: 0x0013C4B0 File Offset: 0x0013A6B0
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06004F4D RID: 20301 RVA: 0x0013C4C7 File Offset: 0x0013A6C7
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06004F4E RID: 20302 RVA: 0x0013C4CF File Offset: 0x0013A6CF
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06004F4F RID: 20303 RVA: 0x0013C4D7 File Offset: 0x0013A6D7
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06004F50 RID: 20304 RVA: 0x0013C4E0 File Offset: 0x0013A6E0
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06004F51 RID: 20305 RVA: 0x0013C4F8 File Offset: 0x0013A6F8
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06004F52 RID: 20306 RVA: 0x0013C510 File Offset: 0x0013A710
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06004F53 RID: 20307 RVA: 0x0013C528 File Offset: 0x0013A728
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06004F54 RID: 20308 RVA: 0x0013C53F File Offset: 0x0013A73F
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06004F55 RID: 20309 RVA: 0x0013C54C File Offset: 0x0013A74C
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06004F56 RID: 20310 RVA: 0x0013C564 File Offset: 0x0013A764
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06004F57 RID: 20311 RVA: 0x0013C57C File Offset: 0x0013A77C
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06004F58 RID: 20312 RVA: 0x0013C594 File Offset: 0x0013A794
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06004F59 RID: 20313 RVA: 0x0013C5AC File Offset: 0x0013A7AC
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06004F5A RID: 20314 RVA: 0x0013C5C4 File Offset: 0x0013A7C4
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06004F5B RID: 20315 RVA: 0x0013C5D0 File Offset: 0x0013A7D0
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06004F5C RID: 20316 RVA: 0x0013C5E7 File Offset: 0x0013A7E7
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06004F5D RID: 20317 RVA: 0x0013C5F0 File Offset: 0x0013A7F0
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06004F5E RID: 20318 RVA: 0x0013C5FC File Offset: 0x0013A7FC
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06004F5F RID: 20319 RVA: 0x0013C613 File Offset: 0x0013A813
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06004F60 RID: 20320 RVA: 0x0013C61B File Offset: 0x0013A81B
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06004F61 RID: 20321 RVA: 0x0013C623 File Offset: 0x0013A823
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06004F62 RID: 20322 RVA: 0x0013C62C File Offset: 0x0013A82C
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06004F63 RID: 20323 RVA: 0x0013C643 File Offset: 0x0013A843
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06004F64 RID: 20324 RVA: 0x0013C64C File Offset: 0x0013A84C
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06004F65 RID: 20325 RVA: 0x0013C663 File Offset: 0x0013A863
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06004F66 RID: 20326 RVA: 0x0013C66C File Offset: 0x0013A86C
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06004F67 RID: 20327 RVA: 0x0013C684 File Offset: 0x0013A884
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06004F68 RID: 20328 RVA: 0x0013C69C File Offset: 0x0013A89C
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000281 RID: 641
		public struct Columns
		{
			// Token: 0x04000E8C RID: 3724
			public static string Id = "id";

			// Token: 0x04000E8D RID: 3725
			public static string IdKho = "id_kho";

			// Token: 0x04000E8E RID: 3726
			public static string ThanhPhan = "thanh_phan";

			// Token: 0x04000E8F RID: 3727
			public static string Mota = "mota";
		}
	}
}
