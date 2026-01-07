using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200006F RID: 111
	[Serializable]
	public class DynamicFieldUserCustomSize : ActiveRecord<DynamicFieldUserCustomSize>, IActiveRecord, IRecordBase
	{
		// Token: 0x06000AB0 RID: 2736 RVA: 0x000242E8 File Offset: 0x000224E8
		public DynamicFieldUserCustomSize()
		{
			DynamicFieldUserCustomSize.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06000AB1 RID: 2737 RVA: 0x00024307 File Offset: 0x00022507
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06000AB2 RID: 2738 RVA: 0x00024314 File Offset: 0x00022514
		public DynamicFieldUserCustomSize(bool useDatabaseDefaults)
		{
			DynamicFieldUserCustomSize.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06000AB3 RID: 2739 RVA: 0x00024346 File Offset: 0x00022546
		public DynamicFieldUserCustomSize(object keyID)
		{
			DynamicFieldUserCustomSize.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06000AB4 RID: 2740 RVA: 0x00024366 File Offset: 0x00022566
		public DynamicFieldUserCustomSize(string columnName, object columnValue)
		{
			DynamicFieldUserCustomSize.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06000AB5 RID: 2741 RVA: 0x00024387 File Offset: 0x00022587
		protected static void SetSQLProps()
		{
			DynamicFieldUserCustomSize.GetTableSchema();
		}

		// Token: 0x06000AB6 RID: 2742 RVA: 0x00024390 File Offset: 0x00022590
		public static Query CreateQuery()
		{
			return new Query(DynamicFieldUserCustomSize.Schema);
		}

		// Token: 0x1700035A RID: 858
		// (get) Token: 0x06000AB7 RID: 2743 RVA: 0x000243AC File Offset: 0x000225AC
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<DynamicFieldUserCustomSize>.BaseSchema == null)
				{
					DynamicFieldUserCustomSize.SetSQLProps();
				}
				return RecordBase<DynamicFieldUserCustomSize>.BaseSchema;
			}
		}

		// Token: 0x06000AB8 RID: 2744 RVA: 0x000243D8 File Offset: 0x000225D8
		private static void GetTableSchema()
		{
			if (!RecordBase<DynamicFieldUserCustomSize>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("DynamicFieldUserCustomSize", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "Id";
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
				tableColumn2.ColumnName = "UID";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 30;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = true;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "txtW";
				tableColumn3.DataType = DbType.Int16;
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
				tableColumn4.ColumnName = "txtH";
				tableColumn4.DataType = DbType.Int16;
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
				tableColumn5.ColumnName = "lblW";
				tableColumn5.DataType = DbType.Int16;
				tableColumn5.MaxLength = 0;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = true;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "lblH";
				tableColumn6.DataType = DbType.Int16;
				tableColumn6.MaxLength = 0;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = true;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "W";
				tableColumn7.DataType = DbType.Int16;
				tableColumn7.MaxLength = 0;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "H";
				tableColumn8.DataType = DbType.Int16;
				tableColumn8.MaxLength = 0;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = true;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				RecordBase<DynamicFieldUserCustomSize>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("DynamicFieldUserCustomSize", table);
			}
		}

		// Token: 0x1700035B RID: 859
		// (get) Token: 0x06000AB9 RID: 2745 RVA: 0x0002480C File Offset: 0x00022A0C
		// (set) Token: 0x06000ABA RID: 2746 RVA: 0x00024829 File Offset: 0x00022A29
		[XmlAttribute("Id")]
		[Bindable(true)]
		public int Id
		{
			get
			{
				return base.GetColumnValue<int>(DynamicFieldUserCustomSize.Columns.Id);
			}
			set
			{
				base.SetColumnValue(DynamicFieldUserCustomSize.Columns.Id, value);
			}
		}

		// Token: 0x1700035C RID: 860
		// (get) Token: 0x06000ABB RID: 2747 RVA: 0x00024840 File Offset: 0x00022A40
		// (set) Token: 0x06000ABC RID: 2748 RVA: 0x0002485D File Offset: 0x00022A5D
		[Bindable(true)]
		[XmlAttribute("Uid")]
		public string Uid
		{
			get
			{
				return base.GetColumnValue<string>(DynamicFieldUserCustomSize.Columns.Uid);
			}
			set
			{
				base.SetColumnValue(DynamicFieldUserCustomSize.Columns.Uid, value);
			}
		}

		// Token: 0x1700035D RID: 861
		// (get) Token: 0x06000ABD RID: 2749 RVA: 0x00024870 File Offset: 0x00022A70
		// (set) Token: 0x06000ABE RID: 2750 RVA: 0x0002488D File Offset: 0x00022A8D
		[Bindable(true)]
		[XmlAttribute("TxtW")]
		public short? TxtW
		{
			get
			{
				return base.GetColumnValue<short?>(DynamicFieldUserCustomSize.Columns.TxtW);
			}
			set
			{
				base.SetColumnValue(DynamicFieldUserCustomSize.Columns.TxtW, value);
			}
		}

		// Token: 0x1700035E RID: 862
		// (get) Token: 0x06000ABF RID: 2751 RVA: 0x000248A4 File Offset: 0x00022AA4
		// (set) Token: 0x06000AC0 RID: 2752 RVA: 0x000248C1 File Offset: 0x00022AC1
		[Bindable(true)]
		[XmlAttribute("TxtH")]
		public short? TxtH
		{
			get
			{
				return base.GetColumnValue<short?>(DynamicFieldUserCustomSize.Columns.TxtH);
			}
			set
			{
				base.SetColumnValue(DynamicFieldUserCustomSize.Columns.TxtH, value);
			}
		}

		// Token: 0x1700035F RID: 863
		// (get) Token: 0x06000AC1 RID: 2753 RVA: 0x000248D8 File Offset: 0x00022AD8
		// (set) Token: 0x06000AC2 RID: 2754 RVA: 0x000248F5 File Offset: 0x00022AF5
		[XmlAttribute("LblW")]
		[Bindable(true)]
		public short? LblW
		{
			get
			{
				return base.GetColumnValue<short?>(DynamicFieldUserCustomSize.Columns.LblW);
			}
			set
			{
				base.SetColumnValue(DynamicFieldUserCustomSize.Columns.LblW, value);
			}
		}

		// Token: 0x17000360 RID: 864
		// (get) Token: 0x06000AC3 RID: 2755 RVA: 0x0002490C File Offset: 0x00022B0C
		// (set) Token: 0x06000AC4 RID: 2756 RVA: 0x00024929 File Offset: 0x00022B29
		[Bindable(true)]
		[XmlAttribute("LblH")]
		public short? LblH
		{
			get
			{
				return base.GetColumnValue<short?>(DynamicFieldUserCustomSize.Columns.LblH);
			}
			set
			{
				base.SetColumnValue(DynamicFieldUserCustomSize.Columns.LblH, value);
			}
		}

		// Token: 0x17000361 RID: 865
		// (get) Token: 0x06000AC5 RID: 2757 RVA: 0x00024940 File Offset: 0x00022B40
		// (set) Token: 0x06000AC6 RID: 2758 RVA: 0x0002495D File Offset: 0x00022B5D
		[XmlAttribute("W")]
		[Bindable(true)]
		public short? W
		{
			get
			{
				return base.GetColumnValue<short?>(DynamicFieldUserCustomSize.Columns.W);
			}
			set
			{
				base.SetColumnValue(DynamicFieldUserCustomSize.Columns.W, value);
			}
		}

		// Token: 0x17000362 RID: 866
		// (get) Token: 0x06000AC7 RID: 2759 RVA: 0x00024974 File Offset: 0x00022B74
		// (set) Token: 0x06000AC8 RID: 2760 RVA: 0x00024991 File Offset: 0x00022B91
		[XmlAttribute("H")]
		[Bindable(true)]
		public short? H
		{
			get
			{
				return base.GetColumnValue<short?>(DynamicFieldUserCustomSize.Columns.H);
			}
			set
			{
				base.SetColumnValue(DynamicFieldUserCustomSize.Columns.H, value);
			}
		}

		// Token: 0x06000AC9 RID: 2761 RVA: 0x000249A8 File Offset: 0x00022BA8
		public static void Insert(int varId, string varUid, short? varTxtW, short? varTxtH, short? varLblW, short? varLblH, short? varW, short? varH)
		{
			DynamicFieldUserCustomSize dynamicFieldUserCustomSize = new DynamicFieldUserCustomSize();
			dynamicFieldUserCustomSize.Id = varId;
			dynamicFieldUserCustomSize.Uid = varUid;
			dynamicFieldUserCustomSize.TxtW = varTxtW;
			dynamicFieldUserCustomSize.TxtH = varTxtH;
			dynamicFieldUserCustomSize.LblW = varLblW;
			dynamicFieldUserCustomSize.LblH = varLblH;
			dynamicFieldUserCustomSize.W = varW;
			dynamicFieldUserCustomSize.H = varH;
			if (HttpContext.Current != null)
			{
				dynamicFieldUserCustomSize.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dynamicFieldUserCustomSize.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06000ACA RID: 2762 RVA: 0x00024A40 File Offset: 0x00022C40
		public static void Update(int varId, string varUid, short? varTxtW, short? varTxtH, short? varLblW, short? varLblH, short? varW, short? varH)
		{
			DynamicFieldUserCustomSize dynamicFieldUserCustomSize = new DynamicFieldUserCustomSize();
			dynamicFieldUserCustomSize.Id = varId;
			dynamicFieldUserCustomSize.Uid = varUid;
			dynamicFieldUserCustomSize.TxtW = varTxtW;
			dynamicFieldUserCustomSize.TxtH = varTxtH;
			dynamicFieldUserCustomSize.LblW = varLblW;
			dynamicFieldUserCustomSize.LblH = varLblH;
			dynamicFieldUserCustomSize.W = varW;
			dynamicFieldUserCustomSize.H = varH;
			dynamicFieldUserCustomSize.IsNew = false;
			if (HttpContext.Current != null)
			{
				dynamicFieldUserCustomSize.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dynamicFieldUserCustomSize.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000363 RID: 867
		// (get) Token: 0x06000ACB RID: 2763 RVA: 0x00024AE0 File Offset: 0x00022CE0
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return DynamicFieldUserCustomSize.Schema.Columns[0];
			}
		}

		// Token: 0x17000364 RID: 868
		// (get) Token: 0x06000ACC RID: 2764 RVA: 0x00024B04 File Offset: 0x00022D04
		public static TableSchema.TableColumn UidColumn
		{
			get
			{
				return DynamicFieldUserCustomSize.Schema.Columns[1];
			}
		}

		// Token: 0x17000365 RID: 869
		// (get) Token: 0x06000ACD RID: 2765 RVA: 0x00024B28 File Offset: 0x00022D28
		public static TableSchema.TableColumn TxtWColumn
		{
			get
			{
				return DynamicFieldUserCustomSize.Schema.Columns[2];
			}
		}

		// Token: 0x17000366 RID: 870
		// (get) Token: 0x06000ACE RID: 2766 RVA: 0x00024B4C File Offset: 0x00022D4C
		public static TableSchema.TableColumn TxtHColumn
		{
			get
			{
				return DynamicFieldUserCustomSize.Schema.Columns[3];
			}
		}

		// Token: 0x17000367 RID: 871
		// (get) Token: 0x06000ACF RID: 2767 RVA: 0x00024B70 File Offset: 0x00022D70
		public static TableSchema.TableColumn LblWColumn
		{
			get
			{
				return DynamicFieldUserCustomSize.Schema.Columns[4];
			}
		}

		// Token: 0x17000368 RID: 872
		// (get) Token: 0x06000AD0 RID: 2768 RVA: 0x00024B94 File Offset: 0x00022D94
		public static TableSchema.TableColumn LblHColumn
		{
			get
			{
				return DynamicFieldUserCustomSize.Schema.Columns[5];
			}
		}

		// Token: 0x17000369 RID: 873
		// (get) Token: 0x06000AD1 RID: 2769 RVA: 0x00024BB8 File Offset: 0x00022DB8
		public static TableSchema.TableColumn WColumn
		{
			get
			{
				return DynamicFieldUserCustomSize.Schema.Columns[6];
			}
		}

		// Token: 0x1700036A RID: 874
		// (get) Token: 0x06000AD2 RID: 2770 RVA: 0x00024BDC File Offset: 0x00022DDC
		public static TableSchema.TableColumn HColumn
		{
			get
			{
				return DynamicFieldUserCustomSize.Schema.Columns[7];
			}
		}

		// Token: 0x06000AD3 RID: 2771 RVA: 0x00024C00 File Offset: 0x00022E00
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06000AD4 RID: 2772 RVA: 0x00024C18 File Offset: 0x00022E18
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06000AD5 RID: 2773 RVA: 0x00024C30 File Offset: 0x00022E30
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06000AD6 RID: 2774 RVA: 0x00024C38 File Offset: 0x00022E38
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000AD7 RID: 2775 RVA: 0x00024C41 File Offset: 0x00022E41
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000AD8 RID: 2776 RVA: 0x00024C4A File Offset: 0x00022E4A
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000AD9 RID: 2777 RVA: 0x00024C54 File Offset: 0x00022E54
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06000ADA RID: 2778 RVA: 0x00024C6C File Offset: 0x00022E6C
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06000ADB RID: 2779 RVA: 0x00024C84 File Offset: 0x00022E84
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06000ADC RID: 2780 RVA: 0x00024C9C File Offset: 0x00022E9C
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06000ADD RID: 2781 RVA: 0x00024CB4 File Offset: 0x00022EB4
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06000ADE RID: 2782 RVA: 0x00024CCC File Offset: 0x00022ECC
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06000ADF RID: 2783 RVA: 0x00024CE3 File Offset: 0x00022EE3
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06000AE0 RID: 2784 RVA: 0x00024CEB File Offset: 0x00022EEB
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06000AE1 RID: 2785 RVA: 0x00024CF3 File Offset: 0x00022EF3
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06000AE2 RID: 2786 RVA: 0x00024CFC File Offset: 0x00022EFC
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06000AE3 RID: 2787 RVA: 0x00024D14 File Offset: 0x00022F14
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06000AE4 RID: 2788 RVA: 0x00024D2C File Offset: 0x00022F2C
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06000AE5 RID: 2789 RVA: 0x00024D44 File Offset: 0x00022F44
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06000AE6 RID: 2790 RVA: 0x00024D5B File Offset: 0x00022F5B
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06000AE7 RID: 2791 RVA: 0x00024D68 File Offset: 0x00022F68
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06000AE8 RID: 2792 RVA: 0x00024D80 File Offset: 0x00022F80
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06000AE9 RID: 2793 RVA: 0x00024D98 File Offset: 0x00022F98
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06000AEA RID: 2794 RVA: 0x00024DB0 File Offset: 0x00022FB0
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06000AEB RID: 2795 RVA: 0x00024DC8 File Offset: 0x00022FC8
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06000AEC RID: 2796 RVA: 0x00024DE0 File Offset: 0x00022FE0
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06000AED RID: 2797 RVA: 0x00024DEC File Offset: 0x00022FEC
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06000AEE RID: 2798 RVA: 0x00024E03 File Offset: 0x00023003
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06000AEF RID: 2799 RVA: 0x00024E0C File Offset: 0x0002300C
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06000AF0 RID: 2800 RVA: 0x00024E18 File Offset: 0x00023018
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06000AF1 RID: 2801 RVA: 0x00024E2F File Offset: 0x0002302F
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06000AF2 RID: 2802 RVA: 0x00024E37 File Offset: 0x00023037
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06000AF3 RID: 2803 RVA: 0x00024E3F File Offset: 0x0002303F
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06000AF4 RID: 2804 RVA: 0x00024E48 File Offset: 0x00023048
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06000AF5 RID: 2805 RVA: 0x00024E5F File Offset: 0x0002305F
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06000AF6 RID: 2806 RVA: 0x00024E68 File Offset: 0x00023068
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06000AF7 RID: 2807 RVA: 0x00024E7F File Offset: 0x0002307F
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06000AF8 RID: 2808 RVA: 0x00024E88 File Offset: 0x00023088
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06000AF9 RID: 2809 RVA: 0x00024EA0 File Offset: 0x000230A0
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06000AFA RID: 2810 RVA: 0x00024EB8 File Offset: 0x000230B8
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000070 RID: 112
		public struct Columns
		{
			// Token: 0x04000227 RID: 551
			public static string Id = "Id";

			// Token: 0x04000228 RID: 552
			public static string Uid = "UID";

			// Token: 0x04000229 RID: 553
			public static string TxtW = "txtW";

			// Token: 0x0400022A RID: 554
			public static string TxtH = "txtH";

			// Token: 0x0400022B RID: 555
			public static string LblW = "lblW";

			// Token: 0x0400022C RID: 556
			public static string LblH = "lblH";

			// Token: 0x0400022D RID: 557
			public static string W = "W";

			// Token: 0x0400022E RID: 558
			public static string H = "H";
		}
	}
}
