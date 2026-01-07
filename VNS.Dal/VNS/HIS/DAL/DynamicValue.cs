using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000073 RID: 115
	[Serializable]
	public class DynamicValue : ActiveRecord<DynamicValue>, IActiveRecord, IRecordBase
	{
		// Token: 0x06000B08 RID: 2824 RVA: 0x000252B0 File Offset: 0x000234B0
		public DynamicValue()
		{
			DynamicValue.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06000B09 RID: 2825 RVA: 0x000252CF File Offset: 0x000234CF
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06000B0A RID: 2826 RVA: 0x000252DC File Offset: 0x000234DC
		public DynamicValue(bool useDatabaseDefaults)
		{
			DynamicValue.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06000B0B RID: 2827 RVA: 0x0002530E File Offset: 0x0002350E
		public DynamicValue(object keyID)
		{
			DynamicValue.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06000B0C RID: 2828 RVA: 0x0002532E File Offset: 0x0002352E
		public DynamicValue(string columnName, object columnValue)
		{
			DynamicValue.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06000B0D RID: 2829 RVA: 0x0002534F File Offset: 0x0002354F
		protected static void SetSQLProps()
		{
			DynamicValue.GetTableSchema();
		}

		// Token: 0x06000B0E RID: 2830 RVA: 0x00025358 File Offset: 0x00023558
		public static Query CreateQuery()
		{
			return new Query(DynamicValue.Schema);
		}

		// Token: 0x1700036C RID: 876
		// (get) Token: 0x06000B0F RID: 2831 RVA: 0x00025374 File Offset: 0x00023574
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<DynamicValue>.BaseSchema == null)
				{
					DynamicValue.SetSQLProps();
				}
				return RecordBase<DynamicValue>.BaseSchema;
			}
		}

		// Token: 0x06000B10 RID: 2832 RVA: 0x000253A0 File Offset: 0x000235A0
		private static void GetTableSchema()
		{
			if (!RecordBase<DynamicValue>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("DynamicValues", TableType.Table, DataService.GetInstance("ORM"));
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
				tableColumn2.ColumnName = "Ma";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 50;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = true;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "Giatri";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 255;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = true;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "rtf";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 1073741823;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = true;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "Id_chidinhchitiet";
				tableColumn5.DataType = DbType.Int64;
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
				tableColumn6.ColumnName = "ImageId";
				tableColumn6.DataType = DbType.Int64;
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
				tableColumn7.ColumnName = "ma_doc";
				tableColumn7.DataType = DbType.String;
				tableColumn7.MaxLength = 20;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				RecordBase<DynamicValue>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("DynamicValues", table);
			}
		}

		// Token: 0x1700036D RID: 877
		// (get) Token: 0x06000B11 RID: 2833 RVA: 0x00025760 File Offset: 0x00023960
		// (set) Token: 0x06000B12 RID: 2834 RVA: 0x0002577D File Offset: 0x0002397D
		[Bindable(true)]
		[XmlAttribute("Id")]
		public long Id
		{
			get
			{
				return base.GetColumnValue<long>(DynamicValue.Columns.Id);
			}
			set
			{
				base.SetColumnValue(DynamicValue.Columns.Id, value);
			}
		}

		// Token: 0x1700036E RID: 878
		// (get) Token: 0x06000B13 RID: 2835 RVA: 0x00025794 File Offset: 0x00023994
		// (set) Token: 0x06000B14 RID: 2836 RVA: 0x000257B1 File Offset: 0x000239B1
		[Bindable(true)]
		[XmlAttribute("Ma")]
		public string Ma
		{
			get
			{
				return base.GetColumnValue<string>(DynamicValue.Columns.Ma);
			}
			set
			{
				base.SetColumnValue(DynamicValue.Columns.Ma, value);
			}
		}

		// Token: 0x1700036F RID: 879
		// (get) Token: 0x06000B15 RID: 2837 RVA: 0x000257C4 File Offset: 0x000239C4
		// (set) Token: 0x06000B16 RID: 2838 RVA: 0x000257E1 File Offset: 0x000239E1
		[XmlAttribute("Giatri")]
		[Bindable(true)]
		public string Giatri
		{
			get
			{
				return base.GetColumnValue<string>(DynamicValue.Columns.Giatri);
			}
			set
			{
				base.SetColumnValue(DynamicValue.Columns.Giatri, value);
			}
		}

		// Token: 0x17000370 RID: 880
		// (get) Token: 0x06000B17 RID: 2839 RVA: 0x000257F4 File Offset: 0x000239F4
		// (set) Token: 0x06000B18 RID: 2840 RVA: 0x00025811 File Offset: 0x00023A11
		[Bindable(true)]
		[XmlAttribute("Rtf")]
		public string Rtf
		{
			get
			{
				return base.GetColumnValue<string>(DynamicValue.Columns.Rtf);
			}
			set
			{
				base.SetColumnValue(DynamicValue.Columns.Rtf, value);
			}
		}

		// Token: 0x17000371 RID: 881
		// (get) Token: 0x06000B19 RID: 2841 RVA: 0x00025824 File Offset: 0x00023A24
		// (set) Token: 0x06000B1A RID: 2842 RVA: 0x00025841 File Offset: 0x00023A41
		[XmlAttribute("IdChidinhchitiet")]
		[Bindable(true)]
		public long? IdChidinhchitiet
		{
			get
			{
				return base.GetColumnValue<long?>(DynamicValue.Columns.IdChidinhchitiet);
			}
			set
			{
				base.SetColumnValue(DynamicValue.Columns.IdChidinhchitiet, value);
			}
		}

		// Token: 0x17000372 RID: 882
		// (get) Token: 0x06000B1B RID: 2843 RVA: 0x00025858 File Offset: 0x00023A58
		// (set) Token: 0x06000B1C RID: 2844 RVA: 0x00025875 File Offset: 0x00023A75
		[Bindable(true)]
		[XmlAttribute("ImageId")]
		public long? ImageId
		{
			get
			{
				return base.GetColumnValue<long?>(DynamicValue.Columns.ImageId);
			}
			set
			{
				base.SetColumnValue(DynamicValue.Columns.ImageId, value);
			}
		}

		// Token: 0x17000373 RID: 883
		// (get) Token: 0x06000B1D RID: 2845 RVA: 0x0002588C File Offset: 0x00023A8C
		// (set) Token: 0x06000B1E RID: 2846 RVA: 0x000258A9 File Offset: 0x00023AA9
		[XmlAttribute("MaDoc")]
		[Bindable(true)]
		public string MaDoc
		{
			get
			{
				return base.GetColumnValue<string>(DynamicValue.Columns.MaDoc);
			}
			set
			{
				base.SetColumnValue(DynamicValue.Columns.MaDoc, value);
			}
		}

		// Token: 0x06000B1F RID: 2847 RVA: 0x000258BC File Offset: 0x00023ABC
		public static void Insert(string varMa, string varGiatri, string varRtf, long? varIdChidinhchitiet, long? varImageId, string varMaDoc)
		{
			DynamicValue dynamicValue = new DynamicValue();
			dynamicValue.Ma = varMa;
			dynamicValue.Giatri = varGiatri;
			dynamicValue.Rtf = varRtf;
			dynamicValue.IdChidinhchitiet = varIdChidinhchitiet;
			dynamicValue.ImageId = varImageId;
			dynamicValue.MaDoc = varMaDoc;
			if (HttpContext.Current != null)
			{
				dynamicValue.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dynamicValue.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06000B20 RID: 2848 RVA: 0x00025944 File Offset: 0x00023B44
		public static void Update(long varId, string varMa, string varGiatri, string varRtf, long? varIdChidinhchitiet, long? varImageId, string varMaDoc)
		{
			DynamicValue dynamicValue = new DynamicValue();
			dynamicValue.Id = varId;
			dynamicValue.Ma = varMa;
			dynamicValue.Giatri = varGiatri;
			dynamicValue.Rtf = varRtf;
			dynamicValue.IdChidinhchitiet = varIdChidinhchitiet;
			dynamicValue.ImageId = varImageId;
			dynamicValue.MaDoc = varMaDoc;
			dynamicValue.IsNew = false;
			if (HttpContext.Current != null)
			{
				dynamicValue.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dynamicValue.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000374 RID: 884
		// (get) Token: 0x06000B21 RID: 2849 RVA: 0x000259DC File Offset: 0x00023BDC
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return DynamicValue.Schema.Columns[0];
			}
		}

		// Token: 0x17000375 RID: 885
		// (get) Token: 0x06000B22 RID: 2850 RVA: 0x00025A00 File Offset: 0x00023C00
		public static TableSchema.TableColumn MaColumn
		{
			get
			{
				return DynamicValue.Schema.Columns[1];
			}
		}

		// Token: 0x17000376 RID: 886
		// (get) Token: 0x06000B23 RID: 2851 RVA: 0x00025A24 File Offset: 0x00023C24
		public static TableSchema.TableColumn GiatriColumn
		{
			get
			{
				return DynamicValue.Schema.Columns[2];
			}
		}

		// Token: 0x17000377 RID: 887
		// (get) Token: 0x06000B24 RID: 2852 RVA: 0x00025A48 File Offset: 0x00023C48
		public static TableSchema.TableColumn RtfColumn
		{
			get
			{
				return DynamicValue.Schema.Columns[3];
			}
		}

		// Token: 0x17000378 RID: 888
		// (get) Token: 0x06000B25 RID: 2853 RVA: 0x00025A6C File Offset: 0x00023C6C
		public static TableSchema.TableColumn IdChidinhchitietColumn
		{
			get
			{
				return DynamicValue.Schema.Columns[4];
			}
		}

		// Token: 0x17000379 RID: 889
		// (get) Token: 0x06000B26 RID: 2854 RVA: 0x00025A90 File Offset: 0x00023C90
		public static TableSchema.TableColumn ImageIdColumn
		{
			get
			{
				return DynamicValue.Schema.Columns[5];
			}
		}

		// Token: 0x1700037A RID: 890
		// (get) Token: 0x06000B27 RID: 2855 RVA: 0x00025AB4 File Offset: 0x00023CB4
		public static TableSchema.TableColumn MaDocColumn
		{
			get
			{
				return DynamicValue.Schema.Columns[6];
			}
		}

		// Token: 0x06000B28 RID: 2856 RVA: 0x00025AD8 File Offset: 0x00023CD8
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06000B29 RID: 2857 RVA: 0x00025AF0 File Offset: 0x00023CF0
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06000B2A RID: 2858 RVA: 0x00025B08 File Offset: 0x00023D08
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06000B2B RID: 2859 RVA: 0x00025B10 File Offset: 0x00023D10
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000B2C RID: 2860 RVA: 0x00025B19 File Offset: 0x00023D19
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000B2D RID: 2861 RVA: 0x00025B22 File Offset: 0x00023D22
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000B2E RID: 2862 RVA: 0x00025B2C File Offset: 0x00023D2C
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06000B2F RID: 2863 RVA: 0x00025B44 File Offset: 0x00023D44
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06000B30 RID: 2864 RVA: 0x00025B5C File Offset: 0x00023D5C
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06000B31 RID: 2865 RVA: 0x00025B74 File Offset: 0x00023D74
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06000B32 RID: 2866 RVA: 0x00025B8C File Offset: 0x00023D8C
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06000B33 RID: 2867 RVA: 0x00025BA4 File Offset: 0x00023DA4
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06000B34 RID: 2868 RVA: 0x00025BBB File Offset: 0x00023DBB
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06000B35 RID: 2869 RVA: 0x00025BC3 File Offset: 0x00023DC3
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06000B36 RID: 2870 RVA: 0x00025BCB File Offset: 0x00023DCB
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06000B37 RID: 2871 RVA: 0x00025BD4 File Offset: 0x00023DD4
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06000B38 RID: 2872 RVA: 0x00025BEC File Offset: 0x00023DEC
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06000B39 RID: 2873 RVA: 0x00025C04 File Offset: 0x00023E04
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06000B3A RID: 2874 RVA: 0x00025C1C File Offset: 0x00023E1C
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06000B3B RID: 2875 RVA: 0x00025C33 File Offset: 0x00023E33
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06000B3C RID: 2876 RVA: 0x00025C40 File Offset: 0x00023E40
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06000B3D RID: 2877 RVA: 0x00025C58 File Offset: 0x00023E58
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06000B3E RID: 2878 RVA: 0x00025C70 File Offset: 0x00023E70
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06000B3F RID: 2879 RVA: 0x00025C88 File Offset: 0x00023E88
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06000B40 RID: 2880 RVA: 0x00025CA0 File Offset: 0x00023EA0
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06000B41 RID: 2881 RVA: 0x00025CB8 File Offset: 0x00023EB8
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06000B42 RID: 2882 RVA: 0x00025CC4 File Offset: 0x00023EC4
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06000B43 RID: 2883 RVA: 0x00025CDB File Offset: 0x00023EDB
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06000B44 RID: 2884 RVA: 0x00025CE4 File Offset: 0x00023EE4
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06000B45 RID: 2885 RVA: 0x00025CF0 File Offset: 0x00023EF0
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06000B46 RID: 2886 RVA: 0x00025D07 File Offset: 0x00023F07
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06000B47 RID: 2887 RVA: 0x00025D0F File Offset: 0x00023F0F
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06000B48 RID: 2888 RVA: 0x00025D17 File Offset: 0x00023F17
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06000B49 RID: 2889 RVA: 0x00025D20 File Offset: 0x00023F20
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06000B4A RID: 2890 RVA: 0x00025D37 File Offset: 0x00023F37
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06000B4B RID: 2891 RVA: 0x00025D40 File Offset: 0x00023F40
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06000B4C RID: 2892 RVA: 0x00025D57 File Offset: 0x00023F57
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06000B4D RID: 2893 RVA: 0x00025D60 File Offset: 0x00023F60
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06000B4E RID: 2894 RVA: 0x00025D78 File Offset: 0x00023F78
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06000B4F RID: 2895 RVA: 0x00025D90 File Offset: 0x00023F90
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000074 RID: 116
		public struct Columns
		{
			// Token: 0x04000231 RID: 561
			public static string Id = "Id";

			// Token: 0x04000232 RID: 562
			public static string Ma = "Ma";

			// Token: 0x04000233 RID: 563
			public static string Giatri = "Giatri";

			// Token: 0x04000234 RID: 564
			public static string Rtf = "rtf";

			// Token: 0x04000235 RID: 565
			public static string IdChidinhchitiet = "Id_chidinhchitiet";

			// Token: 0x04000236 RID: 566
			public static string ImageId = "ImageId";

			// Token: 0x04000237 RID: 567
			public static string MaDoc = "ma_doc";
		}
	}
}
