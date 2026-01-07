using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000294 RID: 660
	[Serializable]
	public class TThuocThua : ActiveRecord<TThuocThua>, IActiveRecord, IRecordBase
	{
		// Token: 0x06005162 RID: 20834 RVA: 0x00143848 File Offset: 0x00141A48
		public TThuocThua()
		{
			TThuocThua.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06005163 RID: 20835 RVA: 0x00143867 File Offset: 0x00141A67
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06005164 RID: 20836 RVA: 0x00143874 File Offset: 0x00141A74
		public TThuocThua(bool useDatabaseDefaults)
		{
			TThuocThua.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06005165 RID: 20837 RVA: 0x001438A6 File Offset: 0x00141AA6
		public TThuocThua(object keyID)
		{
			TThuocThua.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06005166 RID: 20838 RVA: 0x001438C6 File Offset: 0x00141AC6
		public TThuocThua(string columnName, object columnValue)
		{
			TThuocThua.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06005167 RID: 20839 RVA: 0x001438E7 File Offset: 0x00141AE7
		protected static void SetSQLProps()
		{
			TThuocThua.GetTableSchema();
		}

		// Token: 0x06005168 RID: 20840 RVA: 0x001438F0 File Offset: 0x00141AF0
		public static Query CreateQuery()
		{
			return new Query(TThuocThua.Schema);
		}

		// Token: 0x17001B96 RID: 7062
		// (get) Token: 0x06005169 RID: 20841 RVA: 0x0014390C File Offset: 0x00141B0C
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<TThuocThua>.BaseSchema == null)
				{
					TThuocThua.SetSQLProps();
				}
				return RecordBase<TThuocThua>.BaseSchema;
			}
		}

		// Token: 0x0600516A RID: 20842 RVA: 0x00143938 File Offset: 0x00141B38
		private static void GetTableSchema()
		{
			if (!RecordBase<TThuocThua>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("t_thuoc_thua", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_kho";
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
				tableColumn2.ColumnName = "id_thuoc";
				tableColumn2.DataType = DbType.Int32;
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
				tableColumn3.ColumnName = "id_donthuoc";
				tableColumn3.DataType = DbType.Int64;
				tableColumn3.MaxLength = 0;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = true;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "id_chitiet_donthuoc";
				tableColumn4.DataType = DbType.Int64;
				tableColumn4.MaxLength = 0;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = true;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "soluong_thua";
				tableColumn5.DataType = DbType.Int32;
				tableColumn5.MaxLength = 0;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = false;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "((0))";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				RecordBase<TThuocThua>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("t_thuoc_thua", table);
			}
		}

		// Token: 0x17001B97 RID: 7063
		// (get) Token: 0x0600516B RID: 20843 RVA: 0x00143BF4 File Offset: 0x00141DF4
		// (set) Token: 0x0600516C RID: 20844 RVA: 0x00143C11 File Offset: 0x00141E11
		[XmlAttribute("IdKho")]
		[Bindable(true)]
		public int IdKho
		{
			get
			{
				return base.GetColumnValue<int>(TThuocThua.Columns.IdKho);
			}
			set
			{
				base.SetColumnValue(TThuocThua.Columns.IdKho, value);
			}
		}

		// Token: 0x17001B98 RID: 7064
		// (get) Token: 0x0600516D RID: 20845 RVA: 0x00143C28 File Offset: 0x00141E28
		// (set) Token: 0x0600516E RID: 20846 RVA: 0x00143C45 File Offset: 0x00141E45
		[XmlAttribute("IdThuoc")]
		[Bindable(true)]
		public int IdThuoc
		{
			get
			{
				return base.GetColumnValue<int>(TThuocThua.Columns.IdThuoc);
			}
			set
			{
				base.SetColumnValue(TThuocThua.Columns.IdThuoc, value);
			}
		}

		// Token: 0x17001B99 RID: 7065
		// (get) Token: 0x0600516F RID: 20847 RVA: 0x00143C5C File Offset: 0x00141E5C
		// (set) Token: 0x06005170 RID: 20848 RVA: 0x00143C79 File Offset: 0x00141E79
		[XmlAttribute("IdDonthuoc")]
		[Bindable(true)]
		public long IdDonthuoc
		{
			get
			{
				return base.GetColumnValue<long>(TThuocThua.Columns.IdDonthuoc);
			}
			set
			{
				base.SetColumnValue(TThuocThua.Columns.IdDonthuoc, value);
			}
		}

		// Token: 0x17001B9A RID: 7066
		// (get) Token: 0x06005171 RID: 20849 RVA: 0x00143C90 File Offset: 0x00141E90
		// (set) Token: 0x06005172 RID: 20850 RVA: 0x00143CAD File Offset: 0x00141EAD
		[XmlAttribute("IdChitietDonthuoc")]
		[Bindable(true)]
		public long IdChitietDonthuoc
		{
			get
			{
				return base.GetColumnValue<long>(TThuocThua.Columns.IdChitietDonthuoc);
			}
			set
			{
				base.SetColumnValue(TThuocThua.Columns.IdChitietDonthuoc, value);
			}
		}

		// Token: 0x17001B9B RID: 7067
		// (get) Token: 0x06005173 RID: 20851 RVA: 0x00143CC4 File Offset: 0x00141EC4
		// (set) Token: 0x06005174 RID: 20852 RVA: 0x00143CE1 File Offset: 0x00141EE1
		[XmlAttribute("SoluongThua")]
		[Bindable(true)]
		public int SoluongThua
		{
			get
			{
				return base.GetColumnValue<int>(TThuocThua.Columns.SoluongThua);
			}
			set
			{
				base.SetColumnValue(TThuocThua.Columns.SoluongThua, value);
			}
		}

		// Token: 0x06005175 RID: 20853 RVA: 0x00143CF8 File Offset: 0x00141EF8
		public static void Insert(int varIdKho, int varIdThuoc, long varIdDonthuoc, long varIdChitietDonthuoc, int varSoluongThua)
		{
			TThuocThua tthuocThua = new TThuocThua();
			tthuocThua.IdKho = varIdKho;
			tthuocThua.IdThuoc = varIdThuoc;
			tthuocThua.IdDonthuoc = varIdDonthuoc;
			tthuocThua.IdChitietDonthuoc = varIdChitietDonthuoc;
			tthuocThua.SoluongThua = varSoluongThua;
			if (HttpContext.Current != null)
			{
				tthuocThua.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tthuocThua.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06005176 RID: 20854 RVA: 0x00143D74 File Offset: 0x00141F74
		public static void Update(int varIdKho, int varIdThuoc, long varIdDonthuoc, long varIdChitietDonthuoc, int varSoluongThua)
		{
			TThuocThua tthuocThua = new TThuocThua();
			tthuocThua.IdKho = varIdKho;
			tthuocThua.IdThuoc = varIdThuoc;
			tthuocThua.IdDonthuoc = varIdDonthuoc;
			tthuocThua.IdChitietDonthuoc = varIdChitietDonthuoc;
			tthuocThua.SoluongThua = varSoluongThua;
			tthuocThua.IsNew = false;
			if (HttpContext.Current != null)
			{
				tthuocThua.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tthuocThua.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17001B9C RID: 7068
		// (get) Token: 0x06005177 RID: 20855 RVA: 0x00143DF8 File Offset: 0x00141FF8
		public static TableSchema.TableColumn IdKhoColumn
		{
			get
			{
				return TThuocThua.Schema.Columns[0];
			}
		}

		// Token: 0x17001B9D RID: 7069
		// (get) Token: 0x06005178 RID: 20856 RVA: 0x00143E1C File Offset: 0x0014201C
		public static TableSchema.TableColumn IdThuocColumn
		{
			get
			{
				return TThuocThua.Schema.Columns[1];
			}
		}

		// Token: 0x17001B9E RID: 7070
		// (get) Token: 0x06005179 RID: 20857 RVA: 0x00143E40 File Offset: 0x00142040
		public static TableSchema.TableColumn IdDonthuocColumn
		{
			get
			{
				return TThuocThua.Schema.Columns[2];
			}
		}

		// Token: 0x17001B9F RID: 7071
		// (get) Token: 0x0600517A RID: 20858 RVA: 0x00143E64 File Offset: 0x00142064
		public static TableSchema.TableColumn IdChitietDonthuocColumn
		{
			get
			{
				return TThuocThua.Schema.Columns[3];
			}
		}

		// Token: 0x17001BA0 RID: 7072
		// (get) Token: 0x0600517B RID: 20859 RVA: 0x00143E88 File Offset: 0x00142088
		public static TableSchema.TableColumn SoluongThuaColumn
		{
			get
			{
				return TThuocThua.Schema.Columns[4];
			}
		}

		// Token: 0x0600517C RID: 20860 RVA: 0x00143EAC File Offset: 0x001420AC
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x0600517D RID: 20861 RVA: 0x00143EC4 File Offset: 0x001420C4
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x0600517E RID: 20862 RVA: 0x00143EDC File Offset: 0x001420DC
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x0600517F RID: 20863 RVA: 0x00143EE4 File Offset: 0x001420E4
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06005180 RID: 20864 RVA: 0x00143EED File Offset: 0x001420ED
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06005181 RID: 20865 RVA: 0x00143EF6 File Offset: 0x001420F6
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06005182 RID: 20866 RVA: 0x00143F00 File Offset: 0x00142100
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06005183 RID: 20867 RVA: 0x00143F18 File Offset: 0x00142118
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06005184 RID: 20868 RVA: 0x00143F30 File Offset: 0x00142130
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06005185 RID: 20869 RVA: 0x00143F48 File Offset: 0x00142148
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06005186 RID: 20870 RVA: 0x00143F60 File Offset: 0x00142160
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06005187 RID: 20871 RVA: 0x00143F78 File Offset: 0x00142178
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06005188 RID: 20872 RVA: 0x00143F8F File Offset: 0x0014218F
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06005189 RID: 20873 RVA: 0x00143F97 File Offset: 0x00142197
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x0600518A RID: 20874 RVA: 0x00143F9F File Offset: 0x0014219F
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x0600518B RID: 20875 RVA: 0x00143FA8 File Offset: 0x001421A8
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x0600518C RID: 20876 RVA: 0x00143FC0 File Offset: 0x001421C0
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x0600518D RID: 20877 RVA: 0x00143FD8 File Offset: 0x001421D8
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x0600518E RID: 20878 RVA: 0x00143FF0 File Offset: 0x001421F0
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x0600518F RID: 20879 RVA: 0x00144007 File Offset: 0x00142207
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06005190 RID: 20880 RVA: 0x00144014 File Offset: 0x00142214
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06005191 RID: 20881 RVA: 0x0014402C File Offset: 0x0014222C
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06005192 RID: 20882 RVA: 0x00144044 File Offset: 0x00142244
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06005193 RID: 20883 RVA: 0x0014405C File Offset: 0x0014225C
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06005194 RID: 20884 RVA: 0x00144074 File Offset: 0x00142274
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06005195 RID: 20885 RVA: 0x0014408C File Offset: 0x0014228C
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06005196 RID: 20886 RVA: 0x00144098 File Offset: 0x00142298
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06005197 RID: 20887 RVA: 0x001440AF File Offset: 0x001422AF
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06005198 RID: 20888 RVA: 0x001440B8 File Offset: 0x001422B8
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06005199 RID: 20889 RVA: 0x001440C4 File Offset: 0x001422C4
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x0600519A RID: 20890 RVA: 0x001440DB File Offset: 0x001422DB
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x0600519B RID: 20891 RVA: 0x001440E3 File Offset: 0x001422E3
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x0600519C RID: 20892 RVA: 0x001440EB File Offset: 0x001422EB
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x0600519D RID: 20893 RVA: 0x001440F4 File Offset: 0x001422F4
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x0600519E RID: 20894 RVA: 0x0014410B File Offset: 0x0014230B
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x0600519F RID: 20895 RVA: 0x00144114 File Offset: 0x00142314
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060051A0 RID: 20896 RVA: 0x0014412B File Offset: 0x0014232B
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x060051A1 RID: 20897 RVA: 0x00144134 File Offset: 0x00142334
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060051A2 RID: 20898 RVA: 0x0014414C File Offset: 0x0014234C
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060051A3 RID: 20899 RVA: 0x00144164 File Offset: 0x00142364
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000295 RID: 661
		public struct Columns
		{
			// Token: 0x04000EEA RID: 3818
			public static string IdKho = "id_kho";

			// Token: 0x04000EEB RID: 3819
			public static string IdThuoc = "id_thuoc";

			// Token: 0x04000EEC RID: 3820
			public static string IdDonthuoc = "id_donthuoc";

			// Token: 0x04000EED RID: 3821
			public static string IdChitietDonthuoc = "id_chitiet_donthuoc";

			// Token: 0x04000EEE RID: 3822
			public static string SoluongThua = "soluong_thua";
		}
	}
}
