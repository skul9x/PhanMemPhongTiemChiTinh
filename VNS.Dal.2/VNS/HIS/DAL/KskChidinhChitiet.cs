using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000133 RID: 307
	[Serializable]
	public class KskChidinhChitiet : ActiveRecord<KskChidinhChitiet>, IActiveRecord, IRecordBase
	{
		// Token: 0x0600299C RID: 10652 RVA: 0x0009F460 File Offset: 0x0009D660
		public KskChidinhChitiet()
		{
			KskChidinhChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x0600299D RID: 10653 RVA: 0x0009F47F File Offset: 0x0009D67F
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x0600299E RID: 10654 RVA: 0x0009F48C File Offset: 0x0009D68C
		public KskChidinhChitiet(bool useDatabaseDefaults)
		{
			KskChidinhChitiet.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x0600299F RID: 10655 RVA: 0x0009F4BE File Offset: 0x0009D6BE
		public KskChidinhChitiet(object keyID)
		{
			KskChidinhChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060029A0 RID: 10656 RVA: 0x0009F4DE File Offset: 0x0009D6DE
		public KskChidinhChitiet(string columnName, object columnValue)
		{
			KskChidinhChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060029A1 RID: 10657 RVA: 0x0009F4FF File Offset: 0x0009D6FF
		protected static void SetSQLProps()
		{
			KskChidinhChitiet.GetTableSchema();
		}

		// Token: 0x060029A2 RID: 10658 RVA: 0x0009F508 File Offset: 0x0009D708
		public static Query CreateQuery()
		{
			return new Query(KskChidinhChitiet.Schema);
		}

		// Token: 0x1700105C RID: 4188
		// (get) Token: 0x060029A3 RID: 10659 RVA: 0x0009F524 File Offset: 0x0009D724
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<KskChidinhChitiet>.BaseSchema == null)
				{
					KskChidinhChitiet.SetSQLProps();
				}
				return RecordBase<KskChidinhChitiet>.BaseSchema;
			}
		}

		// Token: 0x060029A4 RID: 10660 RVA: 0x0009F550 File Offset: 0x0009D750
		private static void GetTableSchema()
		{
			if (!RecordBase<KskChidinhChitiet>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("ksk_chidinh_chitiet", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "IdChiDinhCT";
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
				tableColumn2.ColumnName = "IdChiDinh";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 10;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = true;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				RecordBase<KskChidinhChitiet>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("ksk_chidinh_chitiet", table);
			}
		}

		// Token: 0x1700105D RID: 4189
		// (get) Token: 0x060029A5 RID: 10661 RVA: 0x0009F6A0 File Offset: 0x0009D8A0
		// (set) Token: 0x060029A6 RID: 10662 RVA: 0x0009F6BD File Offset: 0x0009D8BD
		[XmlAttribute("IdChiDinhCT")]
		[Bindable(true)]
		public long IdChiDinhCT
		{
			get
			{
				return base.GetColumnValue<long>(KskChidinhChitiet.Columns.IdChiDinhCT);
			}
			set
			{
				base.SetColumnValue(KskChidinhChitiet.Columns.IdChiDinhCT, value);
			}
		}

		// Token: 0x1700105E RID: 4190
		// (get) Token: 0x060029A7 RID: 10663 RVA: 0x0009F6D4 File Offset: 0x0009D8D4
		// (set) Token: 0x060029A8 RID: 10664 RVA: 0x0009F6F1 File Offset: 0x0009D8F1
		[Bindable(true)]
		[XmlAttribute("IdChiDinh")]
		public string IdChiDinh
		{
			get
			{
				return base.GetColumnValue<string>(KskChidinhChitiet.Columns.IdChiDinh);
			}
			set
			{
				base.SetColumnValue(KskChidinhChitiet.Columns.IdChiDinh, value);
			}
		}

		// Token: 0x060029A9 RID: 10665 RVA: 0x0009F704 File Offset: 0x0009D904
		public static void Insert(string varIdChiDinh)
		{
			KskChidinhChitiet kskChidinhChitiet = new KskChidinhChitiet();
			kskChidinhChitiet.IdChiDinh = varIdChiDinh;
			if (HttpContext.Current != null)
			{
				kskChidinhChitiet.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kskChidinhChitiet.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x060029AA RID: 10666 RVA: 0x0009F760 File Offset: 0x0009D960
		public static void Update(long varIdChiDinhCT, string varIdChiDinh)
		{
			KskChidinhChitiet kskChidinhChitiet = new KskChidinhChitiet();
			kskChidinhChitiet.IdChiDinhCT = varIdChiDinhCT;
			kskChidinhChitiet.IdChiDinh = varIdChiDinh;
			kskChidinhChitiet.IsNew = false;
			if (HttpContext.Current != null)
			{
				kskChidinhChitiet.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kskChidinhChitiet.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x1700105F RID: 4191
		// (get) Token: 0x060029AB RID: 10667 RVA: 0x0009F7CC File Offset: 0x0009D9CC
		public static TableSchema.TableColumn IdChiDinhCTColumn
		{
			get
			{
				return KskChidinhChitiet.Schema.Columns[0];
			}
		}

		// Token: 0x17001060 RID: 4192
		// (get) Token: 0x060029AC RID: 10668 RVA: 0x0009F7F0 File Offset: 0x0009D9F0
		public static TableSchema.TableColumn IdChiDinhColumn
		{
			get
			{
				return KskChidinhChitiet.Schema.Columns[1];
			}
		}

		// Token: 0x060029AD RID: 10669 RVA: 0x0009F814 File Offset: 0x0009DA14
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060029AE RID: 10670 RVA: 0x0009F82C File Offset: 0x0009DA2C
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060029AF RID: 10671 RVA: 0x0009F844 File Offset: 0x0009DA44
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060029B0 RID: 10672 RVA: 0x0009F84C File Offset: 0x0009DA4C
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060029B1 RID: 10673 RVA: 0x0009F855 File Offset: 0x0009DA55
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060029B2 RID: 10674 RVA: 0x0009F85E File Offset: 0x0009DA5E
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060029B3 RID: 10675 RVA: 0x0009F868 File Offset: 0x0009DA68
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060029B4 RID: 10676 RVA: 0x0009F880 File Offset: 0x0009DA80
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060029B5 RID: 10677 RVA: 0x0009F898 File Offset: 0x0009DA98
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060029B6 RID: 10678 RVA: 0x0009F8B0 File Offset: 0x0009DAB0
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060029B7 RID: 10679 RVA: 0x0009F8C8 File Offset: 0x0009DAC8
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060029B8 RID: 10680 RVA: 0x0009F8E0 File Offset: 0x0009DAE0
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060029B9 RID: 10681 RVA: 0x0009F8F7 File Offset: 0x0009DAF7
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060029BA RID: 10682 RVA: 0x0009F8FF File Offset: 0x0009DAFF
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060029BB RID: 10683 RVA: 0x0009F907 File Offset: 0x0009DB07
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060029BC RID: 10684 RVA: 0x0009F910 File Offset: 0x0009DB10
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060029BD RID: 10685 RVA: 0x0009F928 File Offset: 0x0009DB28
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060029BE RID: 10686 RVA: 0x0009F940 File Offset: 0x0009DB40
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060029BF RID: 10687 RVA: 0x0009F958 File Offset: 0x0009DB58
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060029C0 RID: 10688 RVA: 0x0009F96F File Offset: 0x0009DB6F
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060029C1 RID: 10689 RVA: 0x0009F97C File Offset: 0x0009DB7C
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060029C2 RID: 10690 RVA: 0x0009F994 File Offset: 0x0009DB94
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060029C3 RID: 10691 RVA: 0x0009F9AC File Offset: 0x0009DBAC
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060029C4 RID: 10692 RVA: 0x0009F9C4 File Offset: 0x0009DBC4
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060029C5 RID: 10693 RVA: 0x0009F9DC File Offset: 0x0009DBDC
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060029C6 RID: 10694 RVA: 0x0009F9F4 File Offset: 0x0009DBF4
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060029C7 RID: 10695 RVA: 0x0009FA00 File Offset: 0x0009DC00
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060029C8 RID: 10696 RVA: 0x0009FA17 File Offset: 0x0009DC17
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060029C9 RID: 10697 RVA: 0x0009FA20 File Offset: 0x0009DC20
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060029CA RID: 10698 RVA: 0x0009FA2C File Offset: 0x0009DC2C
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060029CB RID: 10699 RVA: 0x0009FA43 File Offset: 0x0009DC43
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060029CC RID: 10700 RVA: 0x0009FA4B File Offset: 0x0009DC4B
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060029CD RID: 10701 RVA: 0x0009FA53 File Offset: 0x0009DC53
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060029CE RID: 10702 RVA: 0x0009FA5C File Offset: 0x0009DC5C
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060029CF RID: 10703 RVA: 0x0009FA73 File Offset: 0x0009DC73
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x060029D0 RID: 10704 RVA: 0x0009FA7C File Offset: 0x0009DC7C
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060029D1 RID: 10705 RVA: 0x0009FA93 File Offset: 0x0009DC93
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x060029D2 RID: 10706 RVA: 0x0009FA9C File Offset: 0x0009DC9C
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060029D3 RID: 10707 RVA: 0x0009FAB4 File Offset: 0x0009DCB4
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060029D4 RID: 10708 RVA: 0x0009FACC File Offset: 0x0009DCCC
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000134 RID: 308
		public struct Columns
		{
			// Token: 0x040008F5 RID: 2293
			public static string IdChiDinhCT = "IdChiDinhCT";

			// Token: 0x040008F6 RID: 2294
			public static string IdChiDinh = "IdChiDinh";
		}
	}
}
