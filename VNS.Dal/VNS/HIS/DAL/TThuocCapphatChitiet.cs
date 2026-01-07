using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001F4 RID: 500
	[Serializable]
	public class TThuocCapphatChitiet : ActiveRecord<TThuocCapphatChitiet>, IActiveRecord, IRecordBase
	{
		// Token: 0x06003B39 RID: 15161 RVA: 0x000E5E1C File Offset: 0x000E401C
		public TThuocCapphatChitiet()
		{
			TThuocCapphatChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06003B3A RID: 15162 RVA: 0x000E5E3B File Offset: 0x000E403B
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06003B3B RID: 15163 RVA: 0x000E5E48 File Offset: 0x000E4048
		public TThuocCapphatChitiet(bool useDatabaseDefaults)
		{
			TThuocCapphatChitiet.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06003B3C RID: 15164 RVA: 0x000E5E7A File Offset: 0x000E407A
		public TThuocCapphatChitiet(object keyID)
		{
			TThuocCapphatChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06003B3D RID: 15165 RVA: 0x000E5E9A File Offset: 0x000E409A
		public TThuocCapphatChitiet(string columnName, object columnValue)
		{
			TThuocCapphatChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06003B3E RID: 15166 RVA: 0x000E5EBB File Offset: 0x000E40BB
		protected static void SetSQLProps()
		{
			TThuocCapphatChitiet.GetTableSchema();
		}

		// Token: 0x06003B3F RID: 15167 RVA: 0x000E5EC4 File Offset: 0x000E40C4
		public static Query CreateQuery()
		{
			return new Query(TThuocCapphatChitiet.Schema);
		}

		// Token: 0x1700135C RID: 4956
		// (get) Token: 0x06003B40 RID: 15168 RVA: 0x000E5EE0 File Offset: 0x000E40E0
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<TThuocCapphatChitiet>.BaseSchema == null)
				{
					TThuocCapphatChitiet.SetSQLProps();
				}
				return RecordBase<TThuocCapphatChitiet>.BaseSchema;
			}
		}

		// Token: 0x06003B41 RID: 15169 RVA: 0x000E5F0C File Offset: 0x000E410C
		private static void GetTableSchema()
		{
			if (!RecordBase<TThuocCapphatChitiet>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("t_thuoc_capphat_chitiet", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_ctiet";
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
				tableColumn2.ColumnName = "id_capphat";
				tableColumn2.DataType = DbType.Int64;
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
				tableColumn3.ColumnName = "id_thuoc";
				tableColumn3.DataType = DbType.Int32;
				tableColumn3.MaxLength = 0;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "so_luong";
				tableColumn4.DataType = DbType.Int32;
				tableColumn4.MaxLength = 0;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				RecordBase<TThuocCapphatChitiet>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("t_thuoc_capphat_chitiet", table);
			}
		}

		// Token: 0x1700135D RID: 4957
		// (get) Token: 0x06003B42 RID: 15170 RVA: 0x000E614C File Offset: 0x000E434C
		// (set) Token: 0x06003B43 RID: 15171 RVA: 0x000E6169 File Offset: 0x000E4369
		[XmlAttribute("IdCtiet")]
		[Bindable(true)]
		public long IdCtiet
		{
			get
			{
				return base.GetColumnValue<long>(TThuocCapphatChitiet.Columns.IdCtiet);
			}
			set
			{
				base.SetColumnValue(TThuocCapphatChitiet.Columns.IdCtiet, value);
			}
		}

		// Token: 0x1700135E RID: 4958
		// (get) Token: 0x06003B44 RID: 15172 RVA: 0x000E6180 File Offset: 0x000E4380
		// (set) Token: 0x06003B45 RID: 15173 RVA: 0x000E619D File Offset: 0x000E439D
		[XmlAttribute("IdCapphat")]
		[Bindable(true)]
		public long IdCapphat
		{
			get
			{
				return base.GetColumnValue<long>(TThuocCapphatChitiet.Columns.IdCapphat);
			}
			set
			{
				base.SetColumnValue(TThuocCapphatChitiet.Columns.IdCapphat, value);
			}
		}

		// Token: 0x1700135F RID: 4959
		// (get) Token: 0x06003B46 RID: 15174 RVA: 0x000E61B4 File Offset: 0x000E43B4
		// (set) Token: 0x06003B47 RID: 15175 RVA: 0x000E61D1 File Offset: 0x000E43D1
		[XmlAttribute("IdThuoc")]
		[Bindable(true)]
		public int IdThuoc
		{
			get
			{
				return base.GetColumnValue<int>(TThuocCapphatChitiet.Columns.IdThuoc);
			}
			set
			{
				base.SetColumnValue(TThuocCapphatChitiet.Columns.IdThuoc, value);
			}
		}

		// Token: 0x17001360 RID: 4960
		// (get) Token: 0x06003B48 RID: 15176 RVA: 0x000E61E8 File Offset: 0x000E43E8
		// (set) Token: 0x06003B49 RID: 15177 RVA: 0x000E6205 File Offset: 0x000E4405
		[Bindable(true)]
		[XmlAttribute("SoLuong")]
		public int SoLuong
		{
			get
			{
				return base.GetColumnValue<int>(TThuocCapphatChitiet.Columns.SoLuong);
			}
			set
			{
				base.SetColumnValue(TThuocCapphatChitiet.Columns.SoLuong, value);
			}
		}

		// Token: 0x06003B4A RID: 15178 RVA: 0x000E621C File Offset: 0x000E441C
		public static void Insert(long varIdCapphat, int varIdThuoc, int varSoLuong)
		{
			TThuocCapphatChitiet tthuocCapphatChitiet = new TThuocCapphatChitiet();
			tthuocCapphatChitiet.IdCapphat = varIdCapphat;
			tthuocCapphatChitiet.IdThuoc = varIdThuoc;
			tthuocCapphatChitiet.SoLuong = varSoLuong;
			if (HttpContext.Current != null)
			{
				tthuocCapphatChitiet.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tthuocCapphatChitiet.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06003B4B RID: 15179 RVA: 0x000E6288 File Offset: 0x000E4488
		public static void Update(long varIdCtiet, long varIdCapphat, int varIdThuoc, int varSoLuong)
		{
			TThuocCapphatChitiet tthuocCapphatChitiet = new TThuocCapphatChitiet();
			tthuocCapphatChitiet.IdCtiet = varIdCtiet;
			tthuocCapphatChitiet.IdCapphat = varIdCapphat;
			tthuocCapphatChitiet.IdThuoc = varIdThuoc;
			tthuocCapphatChitiet.SoLuong = varSoLuong;
			tthuocCapphatChitiet.IsNew = false;
			if (HttpContext.Current != null)
			{
				tthuocCapphatChitiet.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tthuocCapphatChitiet.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17001361 RID: 4961
		// (get) Token: 0x06003B4C RID: 15180 RVA: 0x000E6304 File Offset: 0x000E4504
		public static TableSchema.TableColumn IdCtietColumn
		{
			get
			{
				return TThuocCapphatChitiet.Schema.Columns[0];
			}
		}

		// Token: 0x17001362 RID: 4962
		// (get) Token: 0x06003B4D RID: 15181 RVA: 0x000E6328 File Offset: 0x000E4528
		public static TableSchema.TableColumn IdCapphatColumn
		{
			get
			{
				return TThuocCapphatChitiet.Schema.Columns[1];
			}
		}

		// Token: 0x17001363 RID: 4963
		// (get) Token: 0x06003B4E RID: 15182 RVA: 0x000E634C File Offset: 0x000E454C
		public static TableSchema.TableColumn IdThuocColumn
		{
			get
			{
				return TThuocCapphatChitiet.Schema.Columns[2];
			}
		}

		// Token: 0x17001364 RID: 4964
		// (get) Token: 0x06003B4F RID: 15183 RVA: 0x000E6370 File Offset: 0x000E4570
		public static TableSchema.TableColumn SoLuongColumn
		{
			get
			{
				return TThuocCapphatChitiet.Schema.Columns[3];
			}
		}

		// Token: 0x06003B50 RID: 15184 RVA: 0x000E6394 File Offset: 0x000E4594
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06003B51 RID: 15185 RVA: 0x000E63AC File Offset: 0x000E45AC
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06003B52 RID: 15186 RVA: 0x000E63C4 File Offset: 0x000E45C4
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06003B53 RID: 15187 RVA: 0x000E63CC File Offset: 0x000E45CC
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003B54 RID: 15188 RVA: 0x000E63D5 File Offset: 0x000E45D5
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003B55 RID: 15189 RVA: 0x000E63DE File Offset: 0x000E45DE
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003B56 RID: 15190 RVA: 0x000E63E8 File Offset: 0x000E45E8
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06003B57 RID: 15191 RVA: 0x000E6400 File Offset: 0x000E4600
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06003B58 RID: 15192 RVA: 0x000E6418 File Offset: 0x000E4618
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06003B59 RID: 15193 RVA: 0x000E6430 File Offset: 0x000E4630
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06003B5A RID: 15194 RVA: 0x000E6448 File Offset: 0x000E4648
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06003B5B RID: 15195 RVA: 0x000E6460 File Offset: 0x000E4660
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06003B5C RID: 15196 RVA: 0x000E6477 File Offset: 0x000E4677
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06003B5D RID: 15197 RVA: 0x000E647F File Offset: 0x000E467F
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06003B5E RID: 15198 RVA: 0x000E6487 File Offset: 0x000E4687
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06003B5F RID: 15199 RVA: 0x000E6490 File Offset: 0x000E4690
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06003B60 RID: 15200 RVA: 0x000E64A8 File Offset: 0x000E46A8
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06003B61 RID: 15201 RVA: 0x000E64C0 File Offset: 0x000E46C0
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06003B62 RID: 15202 RVA: 0x000E64D8 File Offset: 0x000E46D8
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06003B63 RID: 15203 RVA: 0x000E64EF File Offset: 0x000E46EF
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06003B64 RID: 15204 RVA: 0x000E64FC File Offset: 0x000E46FC
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06003B65 RID: 15205 RVA: 0x000E6514 File Offset: 0x000E4714
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06003B66 RID: 15206 RVA: 0x000E652C File Offset: 0x000E472C
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06003B67 RID: 15207 RVA: 0x000E6544 File Offset: 0x000E4744
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06003B68 RID: 15208 RVA: 0x000E655C File Offset: 0x000E475C
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06003B69 RID: 15209 RVA: 0x000E6574 File Offset: 0x000E4774
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06003B6A RID: 15210 RVA: 0x000E6580 File Offset: 0x000E4780
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06003B6B RID: 15211 RVA: 0x000E6597 File Offset: 0x000E4797
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06003B6C RID: 15212 RVA: 0x000E65A0 File Offset: 0x000E47A0
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06003B6D RID: 15213 RVA: 0x000E65AC File Offset: 0x000E47AC
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06003B6E RID: 15214 RVA: 0x000E65C3 File Offset: 0x000E47C3
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06003B6F RID: 15215 RVA: 0x000E65CB File Offset: 0x000E47CB
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06003B70 RID: 15216 RVA: 0x000E65D3 File Offset: 0x000E47D3
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06003B71 RID: 15217 RVA: 0x000E65DC File Offset: 0x000E47DC
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06003B72 RID: 15218 RVA: 0x000E65F3 File Offset: 0x000E47F3
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06003B73 RID: 15219 RVA: 0x000E65FC File Offset: 0x000E47FC
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06003B74 RID: 15220 RVA: 0x000E6613 File Offset: 0x000E4813
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06003B75 RID: 15221 RVA: 0x000E661C File Offset: 0x000E481C
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06003B76 RID: 15222 RVA: 0x000E6634 File Offset: 0x000E4834
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06003B77 RID: 15223 RVA: 0x000E664C File Offset: 0x000E484C
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020001F5 RID: 501
		public struct Columns
		{
			// Token: 0x04000A89 RID: 2697
			public static string IdCtiet = "id_ctiet";

			// Token: 0x04000A8A RID: 2698
			public static string IdCapphat = "id_capphat";

			// Token: 0x04000A8B RID: 2699
			public static string IdThuoc = "id_thuoc";

			// Token: 0x04000A8C RID: 2700
			public static string SoLuong = "so_luong";
		}
	}
}
