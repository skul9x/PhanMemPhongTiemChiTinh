using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200012F RID: 303
	[Serializable]
	public class QheDoituongKho : ActiveRecord<QheDoituongKho>, IActiveRecord, IRecordBase
	{
		// Token: 0x06002669 RID: 9833 RVA: 0x0008FB18 File Offset: 0x0008DD18
		public QheDoituongKho()
		{
			QheDoituongKho.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x0600266A RID: 9834 RVA: 0x0008FB37 File Offset: 0x0008DD37
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x0600266B RID: 9835 RVA: 0x0008FB44 File Offset: 0x0008DD44
		public QheDoituongKho(bool useDatabaseDefaults)
		{
			QheDoituongKho.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x0600266C RID: 9836 RVA: 0x0008FB76 File Offset: 0x0008DD76
		public QheDoituongKho(object keyID)
		{
			QheDoituongKho.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x0600266D RID: 9837 RVA: 0x0008FB96 File Offset: 0x0008DD96
		public QheDoituongKho(string columnName, object columnValue)
		{
			QheDoituongKho.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x0600266E RID: 9838 RVA: 0x0008FBB7 File Offset: 0x0008DDB7
		protected static void SetSQLProps()
		{
			QheDoituongKho.GetTableSchema();
		}

		// Token: 0x0600266F RID: 9839 RVA: 0x0008FBC0 File Offset: 0x0008DDC0
		public static Query CreateQuery()
		{
			return new Query(QheDoituongKho.Schema);
		}

		// Token: 0x17000E50 RID: 3664
		// (get) Token: 0x06002670 RID: 9840 RVA: 0x0008FBDC File Offset: 0x0008DDDC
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

		// Token: 0x06002671 RID: 9841 RVA: 0x0008FC08 File Offset: 0x0008DE08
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

		// Token: 0x17000E51 RID: 3665
		// (get) Token: 0x06002672 RID: 9842 RVA: 0x0008FDCC File Offset: 0x0008DFCC
		// (set) Token: 0x06002673 RID: 9843 RVA: 0x0008FDE9 File Offset: 0x0008DFE9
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

		// Token: 0x17000E52 RID: 3666
		// (get) Token: 0x06002674 RID: 9844 RVA: 0x0008FDFC File Offset: 0x0008DFFC
		// (set) Token: 0x06002675 RID: 9845 RVA: 0x0008FE19 File Offset: 0x0008E019
		[Bindable(true)]
		[XmlAttribute("IdKho")]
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

		// Token: 0x17000E53 RID: 3667
		// (get) Token: 0x06002676 RID: 9846 RVA: 0x0008FE30 File Offset: 0x0008E030
		// (set) Token: 0x06002677 RID: 9847 RVA: 0x0008FE4D File Offset: 0x0008E04D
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

		// Token: 0x06002678 RID: 9848 RVA: 0x0008FE64 File Offset: 0x0008E064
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

		// Token: 0x06002679 RID: 9849 RVA: 0x0008FED0 File Offset: 0x0008E0D0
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

		// Token: 0x17000E54 RID: 3668
		// (get) Token: 0x0600267A RID: 9850 RVA: 0x0008FF44 File Offset: 0x0008E144
		public static TableSchema.TableColumn MaDoituongKcbColumn
		{
			get
			{
				return QheDoituongKho.Schema.Columns[0];
			}
		}

		// Token: 0x17000E55 RID: 3669
		// (get) Token: 0x0600267B RID: 9851 RVA: 0x0008FF68 File Offset: 0x0008E168
		public static TableSchema.TableColumn IdKhoColumn
		{
			get
			{
				return QheDoituongKho.Schema.Columns[1];
			}
		}

		// Token: 0x17000E56 RID: 3670
		// (get) Token: 0x0600267C RID: 9852 RVA: 0x0008FF8C File Offset: 0x0008E18C
		public static TableSchema.TableColumn SttHthiColumn
		{
			get
			{
				return QheDoituongKho.Schema.Columns[2];
			}
		}

		// Token: 0x0600267D RID: 9853 RVA: 0x0008FFB0 File Offset: 0x0008E1B0
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x0600267E RID: 9854 RVA: 0x0008FFC8 File Offset: 0x0008E1C8
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x0600267F RID: 9855 RVA: 0x0008FFE0 File Offset: 0x0008E1E0
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06002680 RID: 9856 RVA: 0x0008FFE8 File Offset: 0x0008E1E8
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002681 RID: 9857 RVA: 0x0008FFF1 File Offset: 0x0008E1F1
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002682 RID: 9858 RVA: 0x0008FFFA File Offset: 0x0008E1FA
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002683 RID: 9859 RVA: 0x00090004 File Offset: 0x0008E204
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06002684 RID: 9860 RVA: 0x0009001C File Offset: 0x0008E21C
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06002685 RID: 9861 RVA: 0x00090034 File Offset: 0x0008E234
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06002686 RID: 9862 RVA: 0x0009004C File Offset: 0x0008E24C
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06002687 RID: 9863 RVA: 0x00090064 File Offset: 0x0008E264
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06002688 RID: 9864 RVA: 0x0009007C File Offset: 0x0008E27C
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06002689 RID: 9865 RVA: 0x00090093 File Offset: 0x0008E293
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x0600268A RID: 9866 RVA: 0x0009009B File Offset: 0x0008E29B
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x0600268B RID: 9867 RVA: 0x000900A3 File Offset: 0x0008E2A3
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x0600268C RID: 9868 RVA: 0x000900AC File Offset: 0x0008E2AC
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x0600268D RID: 9869 RVA: 0x000900C4 File Offset: 0x0008E2C4
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x0600268E RID: 9870 RVA: 0x000900DC File Offset: 0x0008E2DC
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x0600268F RID: 9871 RVA: 0x000900F4 File Offset: 0x0008E2F4
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06002690 RID: 9872 RVA: 0x0009010B File Offset: 0x0008E30B
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06002691 RID: 9873 RVA: 0x00090118 File Offset: 0x0008E318
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06002692 RID: 9874 RVA: 0x00090130 File Offset: 0x0008E330
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06002693 RID: 9875 RVA: 0x00090148 File Offset: 0x0008E348
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06002694 RID: 9876 RVA: 0x00090160 File Offset: 0x0008E360
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06002695 RID: 9877 RVA: 0x00090178 File Offset: 0x0008E378
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06002696 RID: 9878 RVA: 0x00090190 File Offset: 0x0008E390
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06002697 RID: 9879 RVA: 0x0009019C File Offset: 0x0008E39C
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06002698 RID: 9880 RVA: 0x000901B3 File Offset: 0x0008E3B3
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06002699 RID: 9881 RVA: 0x000901BC File Offset: 0x0008E3BC
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x0600269A RID: 9882 RVA: 0x000901C8 File Offset: 0x0008E3C8
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x0600269B RID: 9883 RVA: 0x000901DF File Offset: 0x0008E3DF
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x0600269C RID: 9884 RVA: 0x000901E7 File Offset: 0x0008E3E7
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x0600269D RID: 9885 RVA: 0x000901EF File Offset: 0x0008E3EF
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x0600269E RID: 9886 RVA: 0x000901F8 File Offset: 0x0008E3F8
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x0600269F RID: 9887 RVA: 0x0009020F File Offset: 0x0008E40F
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x060026A0 RID: 9888 RVA: 0x00090218 File Offset: 0x0008E418
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060026A1 RID: 9889 RVA: 0x0009022F File Offset: 0x0008E42F
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x060026A2 RID: 9890 RVA: 0x00090238 File Offset: 0x0008E438
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060026A3 RID: 9891 RVA: 0x00090250 File Offset: 0x0008E450
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060026A4 RID: 9892 RVA: 0x00090268 File Offset: 0x0008E468
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000130 RID: 304
		public struct Columns
		{
			// Token: 0x040007D2 RID: 2002
			public static string MaDoituongKcb = "ma_doituong_kcb";

			// Token: 0x040007D3 RID: 2003
			public static string IdKho = "id_kho";

			// Token: 0x040007D4 RID: 2004
			public static string SttHthi = "stt_hthi";
		}
	}
}
