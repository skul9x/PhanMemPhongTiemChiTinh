using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001B7 RID: 439
	[Serializable]
	public class QheDoituongKho : ActiveRecord<QheDoituongKho>, IActiveRecord, IRecordBase
	{
		// Token: 0x060039FA RID: 14842 RVA: 0x000DAADC File Offset: 0x000D8CDC
		public QheDoituongKho()
		{
			QheDoituongKho.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060039FB RID: 14843 RVA: 0x000DAAFB File Offset: 0x000D8CFB
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060039FC RID: 14844 RVA: 0x000DAB08 File Offset: 0x000D8D08
		public QheDoituongKho(bool useDatabaseDefaults)
		{
			QheDoituongKho.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060039FD RID: 14845 RVA: 0x000DAB3A File Offset: 0x000D8D3A
		public QheDoituongKho(object keyID)
		{
			QheDoituongKho.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060039FE RID: 14846 RVA: 0x000DAB5A File Offset: 0x000D8D5A
		public QheDoituongKho(string columnName, object columnValue)
		{
			QheDoituongKho.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060039FF RID: 14847 RVA: 0x000DAB7B File Offset: 0x000D8D7B
		protected static void SetSQLProps()
		{
			QheDoituongKho.GetTableSchema();
		}

		// Token: 0x06003A00 RID: 14848 RVA: 0x000DAB84 File Offset: 0x000D8D84
		public static Query CreateQuery()
		{
			return new Query(QheDoituongKho.Schema);
		}

		// Token: 0x1700161A RID: 5658
		// (get) Token: 0x06003A01 RID: 14849 RVA: 0x000DABA0 File Offset: 0x000D8DA0
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<QheDoituongKho>.BaseSchema == null)
				{
					QheDoituongKho.SetSQLProps();
				}
				return RecordBase<QheDoituongKho>.BaseSchema;
			}
		}

		// Token: 0x06003A02 RID: 14850 RVA: 0x000DABCC File Offset: 0x000D8DCC
		private static void GetTableSchema()
		{
			if (!RecordBase<QheDoituongKho>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("qhe_doituong_kho", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "ma_doituong_kcb";
				tableColumn.DataType = DbType.String;
				tableColumn.MaxLength = 50;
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
				tableColumn3.ColumnName = "stt_hthi";
				tableColumn3.DataType = DbType.Int32;
				tableColumn3.MaxLength = 0;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = true;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				RecordBase<QheDoituongKho>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("qhe_doituong_kho", table);
			}
		}

		// Token: 0x1700161B RID: 5659
		// (get) Token: 0x06003A03 RID: 14851 RVA: 0x000DAD90 File Offset: 0x000D8F90
		// (set) Token: 0x06003A04 RID: 14852 RVA: 0x000DADAD File Offset: 0x000D8FAD
		[XmlAttribute("MaDoituongKcb")]
		[Bindable(true)]
		public string MaDoituongKcb
		{
			get
			{
				return base.GetColumnValue<string>(QheDoituongKho.Columns.MaDoituongKcb);
			}
			set
			{
				base.SetColumnValue(QheDoituongKho.Columns.MaDoituongKcb, value);
			}
		}

		// Token: 0x1700161C RID: 5660
		// (get) Token: 0x06003A05 RID: 14853 RVA: 0x000DADC0 File Offset: 0x000D8FC0
		// (set) Token: 0x06003A06 RID: 14854 RVA: 0x000DADDD File Offset: 0x000D8FDD
		[XmlAttribute("IdKho")]
		[Bindable(true)]
		public int IdKho
		{
			get
			{
				return base.GetColumnValue<int>(QheDoituongKho.Columns.IdKho);
			}
			set
			{
				base.SetColumnValue(QheDoituongKho.Columns.IdKho, value);
			}
		}

		// Token: 0x1700161D RID: 5661
		// (get) Token: 0x06003A07 RID: 14855 RVA: 0x000DADF4 File Offset: 0x000D8FF4
		// (set) Token: 0x06003A08 RID: 14856 RVA: 0x000DAE11 File Offset: 0x000D9011
		[XmlAttribute("SttHthi")]
		[Bindable(true)]
		public int? SttHthi
		{
			get
			{
				return base.GetColumnValue<int?>(QheDoituongKho.Columns.SttHthi);
			}
			set
			{
				base.SetColumnValue(QheDoituongKho.Columns.SttHthi, value);
			}
		}

		// Token: 0x06003A09 RID: 14857 RVA: 0x000DAE28 File Offset: 0x000D9028
		public static void Insert(string varMaDoituongKcb, int varIdKho, int? varSttHthi)
		{
			QheDoituongKho qheDoituongKho = new QheDoituongKho();
			qheDoituongKho.MaDoituongKcb = varMaDoituongKcb;
			qheDoituongKho.IdKho = varIdKho;
			qheDoituongKho.SttHthi = varSttHthi;
			if (HttpContext.Current != null)
			{
				qheDoituongKho.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				qheDoituongKho.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06003A0A RID: 14858 RVA: 0x000DAE94 File Offset: 0x000D9094
		public static void Update(string varMaDoituongKcb, int varIdKho, int? varSttHthi)
		{
			QheDoituongKho qheDoituongKho = new QheDoituongKho();
			qheDoituongKho.MaDoituongKcb = varMaDoituongKcb;
			qheDoituongKho.IdKho = varIdKho;
			qheDoituongKho.SttHthi = varSttHthi;
			qheDoituongKho.IsNew = false;
			if (HttpContext.Current != null)
			{
				qheDoituongKho.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				qheDoituongKho.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x1700161E RID: 5662
		// (get) Token: 0x06003A0B RID: 14859 RVA: 0x000DAF08 File Offset: 0x000D9108
		public static TableSchema.TableColumn MaDoituongKcbColumn
		{
			get
			{
				return QheDoituongKho.Schema.Columns[0];
			}
		}

		// Token: 0x1700161F RID: 5663
		// (get) Token: 0x06003A0C RID: 14860 RVA: 0x000DAF2C File Offset: 0x000D912C
		public static TableSchema.TableColumn IdKhoColumn
		{
			get
			{
				return QheDoituongKho.Schema.Columns[1];
			}
		}

		// Token: 0x17001620 RID: 5664
		// (get) Token: 0x06003A0D RID: 14861 RVA: 0x000DAF50 File Offset: 0x000D9150
		public static TableSchema.TableColumn SttHthiColumn
		{
			get
			{
				return QheDoituongKho.Schema.Columns[2];
			}
		}

		// Token: 0x06003A0E RID: 14862 RVA: 0x000DAF74 File Offset: 0x000D9174
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06003A0F RID: 14863 RVA: 0x000DAF8C File Offset: 0x000D918C
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06003A10 RID: 14864 RVA: 0x000DAFA4 File Offset: 0x000D91A4
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06003A11 RID: 14865 RVA: 0x000DAFAC File Offset: 0x000D91AC
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003A12 RID: 14866 RVA: 0x000DAFB5 File Offset: 0x000D91B5
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003A13 RID: 14867 RVA: 0x000DAFBE File Offset: 0x000D91BE
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003A14 RID: 14868 RVA: 0x000DAFC8 File Offset: 0x000D91C8
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06003A15 RID: 14869 RVA: 0x000DAFE0 File Offset: 0x000D91E0
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06003A16 RID: 14870 RVA: 0x000DAFF8 File Offset: 0x000D91F8
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06003A17 RID: 14871 RVA: 0x000DB010 File Offset: 0x000D9210
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06003A18 RID: 14872 RVA: 0x000DB028 File Offset: 0x000D9228
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06003A19 RID: 14873 RVA: 0x000DB040 File Offset: 0x000D9240
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06003A1A RID: 14874 RVA: 0x000DB057 File Offset: 0x000D9257
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06003A1B RID: 14875 RVA: 0x000DB05F File Offset: 0x000D925F
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06003A1C RID: 14876 RVA: 0x000DB067 File Offset: 0x000D9267
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06003A1D RID: 14877 RVA: 0x000DB070 File Offset: 0x000D9270
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06003A1E RID: 14878 RVA: 0x000DB088 File Offset: 0x000D9288
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06003A1F RID: 14879 RVA: 0x000DB0A0 File Offset: 0x000D92A0
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06003A20 RID: 14880 RVA: 0x000DB0B8 File Offset: 0x000D92B8
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06003A21 RID: 14881 RVA: 0x000DB0CF File Offset: 0x000D92CF
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06003A22 RID: 14882 RVA: 0x000DB0DC File Offset: 0x000D92DC
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06003A23 RID: 14883 RVA: 0x000DB0F4 File Offset: 0x000D92F4
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06003A24 RID: 14884 RVA: 0x000DB10C File Offset: 0x000D930C
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06003A25 RID: 14885 RVA: 0x000DB124 File Offset: 0x000D9324
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06003A26 RID: 14886 RVA: 0x000DB13C File Offset: 0x000D933C
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06003A27 RID: 14887 RVA: 0x000DB154 File Offset: 0x000D9354
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06003A28 RID: 14888 RVA: 0x000DB160 File Offset: 0x000D9360
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06003A29 RID: 14889 RVA: 0x000DB177 File Offset: 0x000D9377
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06003A2A RID: 14890 RVA: 0x000DB180 File Offset: 0x000D9380
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06003A2B RID: 14891 RVA: 0x000DB18C File Offset: 0x000D938C
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06003A2C RID: 14892 RVA: 0x000DB1A3 File Offset: 0x000D93A3
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06003A2D RID: 14893 RVA: 0x000DB1AB File Offset: 0x000D93AB
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06003A2E RID: 14894 RVA: 0x000DB1B3 File Offset: 0x000D93B3
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06003A2F RID: 14895 RVA: 0x000DB1BC File Offset: 0x000D93BC
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06003A30 RID: 14896 RVA: 0x000DB1D3 File Offset: 0x000D93D3
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06003A31 RID: 14897 RVA: 0x000DB1DC File Offset: 0x000D93DC
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06003A32 RID: 14898 RVA: 0x000DB1F3 File Offset: 0x000D93F3
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06003A33 RID: 14899 RVA: 0x000DB1FC File Offset: 0x000D93FC
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06003A34 RID: 14900 RVA: 0x000DB214 File Offset: 0x000D9414
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06003A35 RID: 14901 RVA: 0x000DB22C File Offset: 0x000D942C
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020001B8 RID: 440
		public struct Columns
		{
			// Token: 0x04000BF5 RID: 3061
			public static string MaDoituongKcb = "ma_doituong_kcb";

			// Token: 0x04000BF6 RID: 3062
			public static string IdKho = "id_kho";

			// Token: 0x04000BF7 RID: 3063
			public static string SttHthi = "stt_hthi";
		}
	}
}
