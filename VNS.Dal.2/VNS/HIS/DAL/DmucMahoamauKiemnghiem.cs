using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000067 RID: 103
	[Serializable]
	public class DmucMahoamauKiemnghiem : ActiveRecord<DmucMahoamauKiemnghiem>, IActiveRecord, IRecordBase
	{
		// Token: 0x06000A16 RID: 2582 RVA: 0x000221D4 File Offset: 0x000203D4
		public DmucMahoamauKiemnghiem()
		{
			DmucMahoamauKiemnghiem.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06000A17 RID: 2583 RVA: 0x000221F3 File Offset: 0x000203F3
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06000A18 RID: 2584 RVA: 0x00022200 File Offset: 0x00020400
		public DmucMahoamauKiemnghiem(bool useDatabaseDefaults)
		{
			DmucMahoamauKiemnghiem.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06000A19 RID: 2585 RVA: 0x00022232 File Offset: 0x00020432
		public DmucMahoamauKiemnghiem(object keyID)
		{
			DmucMahoamauKiemnghiem.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06000A1A RID: 2586 RVA: 0x00022252 File Offset: 0x00020452
		public DmucMahoamauKiemnghiem(string columnName, object columnValue)
		{
			DmucMahoamauKiemnghiem.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06000A1B RID: 2587 RVA: 0x00022273 File Offset: 0x00020473
		protected static void SetSQLProps()
		{
			DmucMahoamauKiemnghiem.GetTableSchema();
		}

		// Token: 0x06000A1C RID: 2588 RVA: 0x0002227C File Offset: 0x0002047C
		public static Query CreateQuery()
		{
			return new Query(DmucMahoamauKiemnghiem.Schema);
		}

		// Token: 0x17000357 RID: 855
		// (get) Token: 0x06000A1D RID: 2589 RVA: 0x00022298 File Offset: 0x00020498
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<DmucMahoamauKiemnghiem>.BaseSchema == null)
				{
					DmucMahoamauKiemnghiem.SetSQLProps();
				}
				return RecordBase<DmucMahoamauKiemnghiem>.BaseSchema;
			}
		}

		// Token: 0x06000A1E RID: 2590 RVA: 0x000222C4 File Offset: 0x000204C4
		private static void GetTableSchema()
		{
			if (!RecordBase<DmucMahoamauKiemnghiem>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("dmuc_mahoamau_kiemnghiem", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id";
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
				tableColumn2.ColumnName = "ma_dichvu";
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
				tableColumn3.ColumnName = "Nam";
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
				tableColumn4.ColumnName = "STT";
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
				RecordBase<DmucMahoamauKiemnghiem>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("dmuc_mahoamau_kiemnghiem", table);
			}
		}

		// Token: 0x17000358 RID: 856
		// (get) Token: 0x06000A1F RID: 2591 RVA: 0x00022504 File Offset: 0x00020704
		// (set) Token: 0x06000A20 RID: 2592 RVA: 0x00022521 File Offset: 0x00020721
		[Bindable(true)]
		[XmlAttribute("Id")]
		public long Id
		{
			get
			{
				return base.GetColumnValue<long>(DmucMahoamauKiemnghiem.Columns.Id);
			}
			set
			{
				base.SetColumnValue(DmucMahoamauKiemnghiem.Columns.Id, value);
			}
		}

		// Token: 0x17000359 RID: 857
		// (get) Token: 0x06000A21 RID: 2593 RVA: 0x00022538 File Offset: 0x00020738
		// (set) Token: 0x06000A22 RID: 2594 RVA: 0x00022555 File Offset: 0x00020755
		[Bindable(true)]
		[XmlAttribute("MaDichvu")]
		public string MaDichvu
		{
			get
			{
				return base.GetColumnValue<string>(DmucMahoamauKiemnghiem.Columns.MaDichvu);
			}
			set
			{
				base.SetColumnValue(DmucMahoamauKiemnghiem.Columns.MaDichvu, value);
			}
		}

		// Token: 0x1700035A RID: 858
		// (get) Token: 0x06000A23 RID: 2595 RVA: 0x00022568 File Offset: 0x00020768
		// (set) Token: 0x06000A24 RID: 2596 RVA: 0x00022585 File Offset: 0x00020785
		[XmlAttribute("Nam")]
		[Bindable(true)]
		public int Nam
		{
			get
			{
				return base.GetColumnValue<int>(DmucMahoamauKiemnghiem.Columns.Nam);
			}
			set
			{
				base.SetColumnValue(DmucMahoamauKiemnghiem.Columns.Nam, value);
			}
		}

		// Token: 0x1700035B RID: 859
		// (get) Token: 0x06000A25 RID: 2597 RVA: 0x0002259C File Offset: 0x0002079C
		// (set) Token: 0x06000A26 RID: 2598 RVA: 0x000225B9 File Offset: 0x000207B9
		[Bindable(true)]
		[XmlAttribute("Stt")]
		public int Stt
		{
			get
			{
				return base.GetColumnValue<int>(DmucMahoamauKiemnghiem.Columns.Stt);
			}
			set
			{
				base.SetColumnValue(DmucMahoamauKiemnghiem.Columns.Stt, value);
			}
		}

		// Token: 0x06000A27 RID: 2599 RVA: 0x000225D0 File Offset: 0x000207D0
		public static void Insert(string varMaDichvu, int varNam, int varStt)
		{
			DmucMahoamauKiemnghiem dmucMahoamauKiemnghiem = new DmucMahoamauKiemnghiem();
			dmucMahoamauKiemnghiem.MaDichvu = varMaDichvu;
			dmucMahoamauKiemnghiem.Nam = varNam;
			dmucMahoamauKiemnghiem.Stt = varStt;
			if (HttpContext.Current != null)
			{
				dmucMahoamauKiemnghiem.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucMahoamauKiemnghiem.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06000A28 RID: 2600 RVA: 0x0002263C File Offset: 0x0002083C
		public static void Update(long varId, string varMaDichvu, int varNam, int varStt)
		{
			DmucMahoamauKiemnghiem dmucMahoamauKiemnghiem = new DmucMahoamauKiemnghiem();
			dmucMahoamauKiemnghiem.Id = varId;
			dmucMahoamauKiemnghiem.MaDichvu = varMaDichvu;
			dmucMahoamauKiemnghiem.Nam = varNam;
			dmucMahoamauKiemnghiem.Stt = varStt;
			dmucMahoamauKiemnghiem.IsNew = false;
			if (HttpContext.Current != null)
			{
				dmucMahoamauKiemnghiem.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucMahoamauKiemnghiem.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x1700035C RID: 860
		// (get) Token: 0x06000A29 RID: 2601 RVA: 0x000226B8 File Offset: 0x000208B8
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return DmucMahoamauKiemnghiem.Schema.Columns[0];
			}
		}

		// Token: 0x1700035D RID: 861
		// (get) Token: 0x06000A2A RID: 2602 RVA: 0x000226DC File Offset: 0x000208DC
		public static TableSchema.TableColumn MaDichvuColumn
		{
			get
			{
				return DmucMahoamauKiemnghiem.Schema.Columns[1];
			}
		}

		// Token: 0x1700035E RID: 862
		// (get) Token: 0x06000A2B RID: 2603 RVA: 0x00022700 File Offset: 0x00020900
		public static TableSchema.TableColumn NamColumn
		{
			get
			{
				return DmucMahoamauKiemnghiem.Schema.Columns[2];
			}
		}

		// Token: 0x1700035F RID: 863
		// (get) Token: 0x06000A2C RID: 2604 RVA: 0x00022724 File Offset: 0x00020924
		public static TableSchema.TableColumn SttColumn
		{
			get
			{
				return DmucMahoamauKiemnghiem.Schema.Columns[3];
			}
		}

		// Token: 0x06000A2D RID: 2605 RVA: 0x00022748 File Offset: 0x00020948
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06000A2E RID: 2606 RVA: 0x00022760 File Offset: 0x00020960
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06000A2F RID: 2607 RVA: 0x00022778 File Offset: 0x00020978
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06000A30 RID: 2608 RVA: 0x00022780 File Offset: 0x00020980
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000A31 RID: 2609 RVA: 0x00022789 File Offset: 0x00020989
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000A32 RID: 2610 RVA: 0x00022792 File Offset: 0x00020992
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000A33 RID: 2611 RVA: 0x0002279C File Offset: 0x0002099C
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06000A34 RID: 2612 RVA: 0x000227B4 File Offset: 0x000209B4
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06000A35 RID: 2613 RVA: 0x000227CC File Offset: 0x000209CC
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06000A36 RID: 2614 RVA: 0x000227E4 File Offset: 0x000209E4
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06000A37 RID: 2615 RVA: 0x000227FC File Offset: 0x000209FC
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06000A38 RID: 2616 RVA: 0x00022814 File Offset: 0x00020A14
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06000A39 RID: 2617 RVA: 0x0002282B File Offset: 0x00020A2B
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06000A3A RID: 2618 RVA: 0x00022833 File Offset: 0x00020A33
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06000A3B RID: 2619 RVA: 0x0002283B File Offset: 0x00020A3B
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06000A3C RID: 2620 RVA: 0x00022844 File Offset: 0x00020A44
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06000A3D RID: 2621 RVA: 0x0002285C File Offset: 0x00020A5C
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06000A3E RID: 2622 RVA: 0x00022874 File Offset: 0x00020A74
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06000A3F RID: 2623 RVA: 0x0002288C File Offset: 0x00020A8C
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06000A40 RID: 2624 RVA: 0x000228A3 File Offset: 0x00020AA3
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06000A41 RID: 2625 RVA: 0x000228B0 File Offset: 0x00020AB0
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06000A42 RID: 2626 RVA: 0x000228C8 File Offset: 0x00020AC8
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06000A43 RID: 2627 RVA: 0x000228E0 File Offset: 0x00020AE0
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06000A44 RID: 2628 RVA: 0x000228F8 File Offset: 0x00020AF8
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06000A45 RID: 2629 RVA: 0x00022910 File Offset: 0x00020B10
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06000A46 RID: 2630 RVA: 0x00022928 File Offset: 0x00020B28
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06000A47 RID: 2631 RVA: 0x00022934 File Offset: 0x00020B34
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06000A48 RID: 2632 RVA: 0x0002294B File Offset: 0x00020B4B
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06000A49 RID: 2633 RVA: 0x00022954 File Offset: 0x00020B54
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06000A4A RID: 2634 RVA: 0x00022960 File Offset: 0x00020B60
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06000A4B RID: 2635 RVA: 0x00022977 File Offset: 0x00020B77
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06000A4C RID: 2636 RVA: 0x0002297F File Offset: 0x00020B7F
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06000A4D RID: 2637 RVA: 0x00022987 File Offset: 0x00020B87
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06000A4E RID: 2638 RVA: 0x00022990 File Offset: 0x00020B90
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06000A4F RID: 2639 RVA: 0x000229A7 File Offset: 0x00020BA7
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06000A50 RID: 2640 RVA: 0x000229B0 File Offset: 0x00020BB0
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06000A51 RID: 2641 RVA: 0x000229C7 File Offset: 0x00020BC7
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06000A52 RID: 2642 RVA: 0x000229D0 File Offset: 0x00020BD0
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06000A53 RID: 2643 RVA: 0x000229E8 File Offset: 0x00020BE8
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06000A54 RID: 2644 RVA: 0x00022A00 File Offset: 0x00020C00
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000068 RID: 104
		public struct Columns
		{
			// Token: 0x04000240 RID: 576
			public static string Id = "id";

			// Token: 0x04000241 RID: 577
			public static string MaDichvu = "ma_dichvu";

			// Token: 0x04000242 RID: 578
			public static string Nam = "Nam";

			// Token: 0x04000243 RID: 579
			public static string Stt = "STT";
		}
	}
}
