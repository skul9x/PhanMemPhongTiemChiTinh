using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000017 RID: 23
	[Serializable]
	public class DmucCanhbao : ActiveRecord<DmucCanhbao>, IActiveRecord, IRecordBase
	{
		// Token: 0x0600019F RID: 415 RVA: 0x000067C0 File Offset: 0x000049C0
		public DmucCanhbao()
		{
			DmucCanhbao.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x000067DF File Offset: 0x000049DF
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x000067EC File Offset: 0x000049EC
		public DmucCanhbao(bool useDatabaseDefaults)
		{
			DmucCanhbao.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x0000681E File Offset: 0x00004A1E
		public DmucCanhbao(object keyID)
		{
			DmucCanhbao.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x0000683E File Offset: 0x00004A3E
		public DmucCanhbao(string columnName, object columnValue)
		{
			DmucCanhbao.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x0000685F File Offset: 0x00004A5F
		protected static void SetSQLProps()
		{
			DmucCanhbao.GetTableSchema();
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x00006868 File Offset: 0x00004A68
		public static Query CreateQuery()
		{
			return new Query(DmucCanhbao.Schema);
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x060001A6 RID: 422 RVA: 0x00006884 File Offset: 0x00004A84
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

		// Token: 0x060001A7 RID: 423 RVA: 0x000068B0 File Offset: 0x00004AB0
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

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x060001A8 RID: 424 RVA: 0x00006BEC File Offset: 0x00004DEC
		// (set) Token: 0x060001A9 RID: 425 RVA: 0x00006C09 File Offset: 0x00004E09
		[XmlAttribute("MaBn")]
		[Bindable(true)]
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

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x060001AA RID: 426 RVA: 0x00006C20 File Offset: 0x00004E20
		// (set) Token: 0x060001AB RID: 427 RVA: 0x00006C3D File Offset: 0x00004E3D
		[XmlAttribute("CanhBao")]
		[Bindable(true)]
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

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x060001AC RID: 428 RVA: 0x00006C50 File Offset: 0x00004E50
		// (set) Token: 0x060001AD RID: 429 RVA: 0x00006C6D File Offset: 0x00004E6D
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

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x060001AE RID: 430 RVA: 0x00006C80 File Offset: 0x00004E80
		// (set) Token: 0x060001AF RID: 431 RVA: 0x00006C9D File Offset: 0x00004E9D
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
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

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x060001B0 RID: 432 RVA: 0x00006CB4 File Offset: 0x00004EB4
		// (set) Token: 0x060001B1 RID: 433 RVA: 0x00006CD1 File Offset: 0x00004ED1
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

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x060001B2 RID: 434 RVA: 0x00006CE4 File Offset: 0x00004EE4
		// (set) Token: 0x060001B3 RID: 435 RVA: 0x00006D01 File Offset: 0x00004F01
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

		// Token: 0x060001B4 RID: 436 RVA: 0x00006D18 File Offset: 0x00004F18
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

		// Token: 0x060001B5 RID: 437 RVA: 0x00006DA0 File Offset: 0x00004FA0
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

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x060001B6 RID: 438 RVA: 0x00006E30 File Offset: 0x00005030
		public static TableSchema.TableColumn MaBnColumn
		{
			get
			{
				return DmucCanhbao.Schema.Columns[0];
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x060001B7 RID: 439 RVA: 0x00006E54 File Offset: 0x00005054
		public static TableSchema.TableColumn CanhBaoColumn
		{
			get
			{
				return DmucCanhbao.Schema.Columns[1];
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x060001B8 RID: 440 RVA: 0x00006E78 File Offset: 0x00005078
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return DmucCanhbao.Schema.Columns[2];
			}
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x060001B9 RID: 441 RVA: 0x00006E9C File Offset: 0x0000509C
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return DmucCanhbao.Schema.Columns[3];
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x060001BA RID: 442 RVA: 0x00006EC0 File Offset: 0x000050C0
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return DmucCanhbao.Schema.Columns[4];
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x060001BB RID: 443 RVA: 0x00006EE4 File Offset: 0x000050E4
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return DmucCanhbao.Schema.Columns[5];
			}
		}

		// Token: 0x060001BC RID: 444 RVA: 0x00006F08 File Offset: 0x00005108
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060001BD RID: 445 RVA: 0x00006F20 File Offset: 0x00005120
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060001BE RID: 446 RVA: 0x00006F38 File Offset: 0x00005138
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060001BF RID: 447 RVA: 0x00006F40 File Offset: 0x00005140
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x00006F49 File Offset: 0x00005149
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x00006F52 File Offset: 0x00005152
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x00006F5C File Offset: 0x0000515C
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x00006F74 File Offset: 0x00005174
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x00006F8C File Offset: 0x0000518C
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x00006FA4 File Offset: 0x000051A4
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x00006FBC File Offset: 0x000051BC
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x00006FD4 File Offset: 0x000051D4
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x00006FEB File Offset: 0x000051EB
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x00006FF3 File Offset: 0x000051F3
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060001CA RID: 458 RVA: 0x00006FFB File Offset: 0x000051FB
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060001CB RID: 459 RVA: 0x00007004 File Offset: 0x00005204
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060001CC RID: 460 RVA: 0x0000701C File Offset: 0x0000521C
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060001CD RID: 461 RVA: 0x00007034 File Offset: 0x00005234
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060001CE RID: 462 RVA: 0x0000704C File Offset: 0x0000524C
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060001CF RID: 463 RVA: 0x00007063 File Offset: 0x00005263
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x00007070 File Offset: 0x00005270
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x00007088 File Offset: 0x00005288
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x000070A0 File Offset: 0x000052A0
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x000070B8 File Offset: 0x000052B8
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x000070D0 File Offset: 0x000052D0
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x000070E8 File Offset: 0x000052E8
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x000070F4 File Offset: 0x000052F4
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x0000710B File Offset: 0x0000530B
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x00007114 File Offset: 0x00005314
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x00007120 File Offset: 0x00005320
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060001DA RID: 474 RVA: 0x00007137 File Offset: 0x00005337
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060001DB RID: 475 RVA: 0x0000713F File Offset: 0x0000533F
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060001DC RID: 476 RVA: 0x00007147 File Offset: 0x00005347
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060001DD RID: 477 RVA: 0x00007150 File Offset: 0x00005350
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060001DE RID: 478 RVA: 0x00007167 File Offset: 0x00005367
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x060001DF RID: 479 RVA: 0x00007170 File Offset: 0x00005370
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x00007187 File Offset: 0x00005387
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x00007190 File Offset: 0x00005390
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x000071A8 File Offset: 0x000053A8
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x000071C0 File Offset: 0x000053C0
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000018 RID: 24
		public struct Columns
		{
			// Token: 0x040000C4 RID: 196
			public static string MaBn = "MA_BN";

			// Token: 0x040000C5 RID: 197
			public static string CanhBao = "CANH_BAO";

			// Token: 0x040000C6 RID: 198
			public static string NguoiTao = "NGUOI_TAO";

			// Token: 0x040000C7 RID: 199
			public static string NgayTao = "NGAY_TAO";

			// Token: 0x040000C8 RID: 200
			public static string NguoiSua = "NGUOI_SUA";

			// Token: 0x040000C9 RID: 201
			public static string NgaySua = "NGAY_SUA";
		}
	}
}
