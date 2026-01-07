using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200001B RID: 27
	[Serializable]
	public class DmucCanhbao : ActiveRecord<DmucCanhbao>, IActiveRecord, IRecordBase
	{
		// Token: 0x06000232 RID: 562 RVA: 0x00008264 File Offset: 0x00006464
		public DmucCanhbao()
		{
			DmucCanhbao.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06000233 RID: 563 RVA: 0x00008283 File Offset: 0x00006483
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06000234 RID: 564 RVA: 0x00008290 File Offset: 0x00006490
		public DmucCanhbao(bool useDatabaseDefaults)
		{
			DmucCanhbao.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06000235 RID: 565 RVA: 0x000082C2 File Offset: 0x000064C2
		public DmucCanhbao(object keyID)
		{
			DmucCanhbao.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06000236 RID: 566 RVA: 0x000082E2 File Offset: 0x000064E2
		public DmucCanhbao(string columnName, object columnValue)
		{
			DmucCanhbao.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06000237 RID: 567 RVA: 0x00008303 File Offset: 0x00006503
		protected static void SetSQLProps()
		{
			DmucCanhbao.GetTableSchema();
		}

		// Token: 0x06000238 RID: 568 RVA: 0x0000830C File Offset: 0x0000650C
		public static Query CreateQuery()
		{
			return new Query(DmucCanhbao.Schema);
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x06000239 RID: 569 RVA: 0x00008328 File Offset: 0x00006528
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<DmucCanhbao>.BaseSchema == null)
				{
					DmucCanhbao.SetSQLProps();
				}
				return RecordBase<DmucCanhbao>.BaseSchema;
			}
		}

		// Token: 0x0600023A RID: 570 RVA: 0x00008354 File Offset: 0x00006554
		private static void GetTableSchema()
		{
			if (!RecordBase<DmucCanhbao>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("dmuc_canhbao", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "MA_BN";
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
				tableColumn2.ColumnName = "CANH_BAO";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 2500;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "NGUOI_TAO";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 30;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "NGAY_TAO";
				tableColumn4.DataType = DbType.DateTime;
				tableColumn4.MaxLength = 0;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "NGUOI_SUA";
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
				tableColumn6.ColumnName = "NGAY_SUA";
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
				RecordBase<DmucCanhbao>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("dmuc_canhbao", table);
			}
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x0600023B RID: 571 RVA: 0x00008690 File Offset: 0x00006890
		// (set) Token: 0x0600023C RID: 572 RVA: 0x000086AD File Offset: 0x000068AD
		[Bindable(true)]
		[XmlAttribute("MaBn")]
		public int MaBn
		{
			get
			{
				return base.GetColumnValue<int>(DmucCanhbao.Columns.MaBn);
			}
			set
			{
				base.SetColumnValue(DmucCanhbao.Columns.MaBn, value);
			}
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x0600023D RID: 573 RVA: 0x000086C4 File Offset: 0x000068C4
		// (set) Token: 0x0600023E RID: 574 RVA: 0x000086E1 File Offset: 0x000068E1
		[Bindable(true)]
		[XmlAttribute("CanhBao")]
		public string CanhBao
		{
			get
			{
				return base.GetColumnValue<string>(DmucCanhbao.Columns.CanhBao);
			}
			set
			{
				base.SetColumnValue(DmucCanhbao.Columns.CanhBao, value);
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x0600023F RID: 575 RVA: 0x000086F4 File Offset: 0x000068F4
		// (set) Token: 0x06000240 RID: 576 RVA: 0x00008711 File Offset: 0x00006911
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(DmucCanhbao.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(DmucCanhbao.Columns.NguoiTao, value);
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x06000241 RID: 577 RVA: 0x00008724 File Offset: 0x00006924
		// (set) Token: 0x06000242 RID: 578 RVA: 0x00008741 File Offset: 0x00006941
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
		public DateTime NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime>(DmucCanhbao.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(DmucCanhbao.Columns.NgayTao, value);
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x06000243 RID: 579 RVA: 0x00008758 File Offset: 0x00006958
		// (set) Token: 0x06000244 RID: 580 RVA: 0x00008775 File Offset: 0x00006975
		[XmlAttribute("NguoiSua")]
		[Bindable(true)]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(DmucCanhbao.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(DmucCanhbao.Columns.NguoiSua, value);
			}
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x06000245 RID: 581 RVA: 0x00008788 File Offset: 0x00006988
		// (set) Token: 0x06000246 RID: 582 RVA: 0x000087A5 File Offset: 0x000069A5
		[XmlAttribute("NgaySua")]
		[Bindable(true)]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(DmucCanhbao.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(DmucCanhbao.Columns.NgaySua, value);
			}
		}

		// Token: 0x06000247 RID: 583 RVA: 0x000087BC File Offset: 0x000069BC
		public static void Insert(int varMaBn, string varCanhBao, string varNguoiTao, DateTime varNgayTao, string varNguoiSua, DateTime? varNgaySua)
		{
			DmucCanhbao dmucCanhbao = new DmucCanhbao();
			dmucCanhbao.MaBn = varMaBn;
			dmucCanhbao.CanhBao = varCanhBao;
			dmucCanhbao.NguoiTao = varNguoiTao;
			dmucCanhbao.NgayTao = varNgayTao;
			dmucCanhbao.NguoiSua = varNguoiSua;
			dmucCanhbao.NgaySua = varNgaySua;
			if (HttpContext.Current != null)
			{
				dmucCanhbao.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucCanhbao.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06000248 RID: 584 RVA: 0x00008844 File Offset: 0x00006A44
		public static void Update(int varMaBn, string varCanhBao, string varNguoiTao, DateTime varNgayTao, string varNguoiSua, DateTime? varNgaySua)
		{
			DmucCanhbao dmucCanhbao = new DmucCanhbao();
			dmucCanhbao.MaBn = varMaBn;
			dmucCanhbao.CanhBao = varCanhBao;
			dmucCanhbao.NguoiTao = varNguoiTao;
			dmucCanhbao.NgayTao = varNgayTao;
			dmucCanhbao.NguoiSua = varNguoiSua;
			dmucCanhbao.NgaySua = varNgaySua;
			dmucCanhbao.IsNew = false;
			if (HttpContext.Current != null)
			{
				dmucCanhbao.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucCanhbao.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x06000249 RID: 585 RVA: 0x000088D4 File Offset: 0x00006AD4
		public static TableSchema.TableColumn MaBnColumn
		{
			get
			{
				return DmucCanhbao.Schema.Columns[0];
			}
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x0600024A RID: 586 RVA: 0x000088F8 File Offset: 0x00006AF8
		public static TableSchema.TableColumn CanhBaoColumn
		{
			get
			{
				return DmucCanhbao.Schema.Columns[1];
			}
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x0600024B RID: 587 RVA: 0x0000891C File Offset: 0x00006B1C
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return DmucCanhbao.Schema.Columns[2];
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x0600024C RID: 588 RVA: 0x00008940 File Offset: 0x00006B40
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return DmucCanhbao.Schema.Columns[3];
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x0600024D RID: 589 RVA: 0x00008964 File Offset: 0x00006B64
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return DmucCanhbao.Schema.Columns[4];
			}
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x0600024E RID: 590 RVA: 0x00008988 File Offset: 0x00006B88
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return DmucCanhbao.Schema.Columns[5];
			}
		}

		// Token: 0x0600024F RID: 591 RVA: 0x000089AC File Offset: 0x00006BAC
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06000250 RID: 592 RVA: 0x000089C4 File Offset: 0x00006BC4
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06000251 RID: 593 RVA: 0x000089DC File Offset: 0x00006BDC
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06000252 RID: 594 RVA: 0x000089E4 File Offset: 0x00006BE4
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000253 RID: 595 RVA: 0x000089ED File Offset: 0x00006BED
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000254 RID: 596 RVA: 0x000089F6 File Offset: 0x00006BF6
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000255 RID: 597 RVA: 0x00008A00 File Offset: 0x00006C00
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06000256 RID: 598 RVA: 0x00008A18 File Offset: 0x00006C18
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06000257 RID: 599 RVA: 0x00008A30 File Offset: 0x00006C30
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06000258 RID: 600 RVA: 0x00008A48 File Offset: 0x00006C48
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06000259 RID: 601 RVA: 0x00008A60 File Offset: 0x00006C60
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x0600025A RID: 602 RVA: 0x00008A78 File Offset: 0x00006C78
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x0600025B RID: 603 RVA: 0x00008A8F File Offset: 0x00006C8F
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x0600025C RID: 604 RVA: 0x00008A97 File Offset: 0x00006C97
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x0600025D RID: 605 RVA: 0x00008A9F File Offset: 0x00006C9F
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x0600025E RID: 606 RVA: 0x00008AA8 File Offset: 0x00006CA8
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x0600025F RID: 607 RVA: 0x00008AC0 File Offset: 0x00006CC0
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06000260 RID: 608 RVA: 0x00008AD8 File Offset: 0x00006CD8
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06000261 RID: 609 RVA: 0x00008AF0 File Offset: 0x00006CF0
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06000262 RID: 610 RVA: 0x00008B07 File Offset: 0x00006D07
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06000263 RID: 611 RVA: 0x00008B14 File Offset: 0x00006D14
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06000264 RID: 612 RVA: 0x00008B2C File Offset: 0x00006D2C
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06000265 RID: 613 RVA: 0x00008B44 File Offset: 0x00006D44
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06000266 RID: 614 RVA: 0x00008B5C File Offset: 0x00006D5C
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06000267 RID: 615 RVA: 0x00008B74 File Offset: 0x00006D74
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06000268 RID: 616 RVA: 0x00008B8C File Offset: 0x00006D8C
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06000269 RID: 617 RVA: 0x00008B98 File Offset: 0x00006D98
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x0600026A RID: 618 RVA: 0x00008BAF File Offset: 0x00006DAF
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x0600026B RID: 619 RVA: 0x00008BB8 File Offset: 0x00006DB8
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x0600026C RID: 620 RVA: 0x00008BC4 File Offset: 0x00006DC4
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x0600026D RID: 621 RVA: 0x00008BDB File Offset: 0x00006DDB
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x0600026E RID: 622 RVA: 0x00008BE3 File Offset: 0x00006DE3
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x0600026F RID: 623 RVA: 0x00008BEB File Offset: 0x00006DEB
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06000270 RID: 624 RVA: 0x00008BF4 File Offset: 0x00006DF4
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06000271 RID: 625 RVA: 0x00008C0B File Offset: 0x00006E0B
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06000272 RID: 626 RVA: 0x00008C14 File Offset: 0x00006E14
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06000273 RID: 627 RVA: 0x00008C2B File Offset: 0x00006E2B
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06000274 RID: 628 RVA: 0x00008C34 File Offset: 0x00006E34
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06000275 RID: 629 RVA: 0x00008C4C File Offset: 0x00006E4C
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06000276 RID: 630 RVA: 0x00008C64 File Offset: 0x00006E64
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x0200001C RID: 28
		public struct Columns
		{
			// Token: 0x04000108 RID: 264
			public static string MaBn = "MA_BN";

			// Token: 0x04000109 RID: 265
			public static string CanhBao = "CANH_BAO";

			// Token: 0x0400010A RID: 266
			public static string NguoiTao = "NGUOI_TAO";

			// Token: 0x0400010B RID: 267
			public static string NgayTao = "NGAY_TAO";

			// Token: 0x0400010C RID: 268
			public static string NguoiSua = "NGUOI_SUA";

			// Token: 0x0400010D RID: 269
			public static string NgaySua = "NGAY_SUA";
		}
	}
}
