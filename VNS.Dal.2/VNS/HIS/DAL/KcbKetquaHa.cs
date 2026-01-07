using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000DF RID: 223
	[Serializable]
	public class KcbKetquaHa : ActiveRecord<KcbKetquaHa>, IActiveRecord, IRecordBase
	{
		// Token: 0x06001E78 RID: 7800 RVA: 0x0007597C File Offset: 0x00073B7C
		public KcbKetquaHa()
		{
			KcbKetquaHa.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06001E79 RID: 7801 RVA: 0x0007599B File Offset: 0x00073B9B
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06001E7A RID: 7802 RVA: 0x000759A8 File Offset: 0x00073BA8
		public KcbKetquaHa(bool useDatabaseDefaults)
		{
			KcbKetquaHa.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06001E7B RID: 7803 RVA: 0x000759DA File Offset: 0x00073BDA
		public KcbKetquaHa(object keyID)
		{
			KcbKetquaHa.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06001E7C RID: 7804 RVA: 0x000759FA File Offset: 0x00073BFA
		public KcbKetquaHa(string columnName, object columnValue)
		{
			KcbKetquaHa.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06001E7D RID: 7805 RVA: 0x00075A1B File Offset: 0x00073C1B
		protected static void SetSQLProps()
		{
			KcbKetquaHa.GetTableSchema();
		}

		// Token: 0x06001E7E RID: 7806 RVA: 0x00075A24 File Offset: 0x00073C24
		public static Query CreateQuery()
		{
			return new Query(KcbKetquaHa.Schema);
		}

		// Token: 0x17000C38 RID: 3128
		// (get) Token: 0x06001E7F RID: 7807 RVA: 0x00075A40 File Offset: 0x00073C40
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<KcbKetquaHa>.BaseSchema == null)
				{
					KcbKetquaHa.SetSQLProps();
				}
				return RecordBase<KcbKetquaHa>.BaseSchema;
			}
		}

		// Token: 0x06001E80 RID: 7808 RVA: 0x00075A6C File Offset: 0x00073C6C
		private static void GetTableSchema()
		{
			if (!RecordBase<KcbKetquaHa>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("kcb_ketqua_ha", TableType.Table, DataService.GetInstance("ORM"));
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
				tableColumn2.ColumnName = "NameFile";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 100;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = true;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "DisplayName";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 100;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = true;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "FileData";
				tableColumn4.DataType = DbType.Binary;
				tableColumn4.MaxLength = -1;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = true;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "FileSize";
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
				tableColumn6.ColumnName = "UploadDate";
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
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "MaLanKham";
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
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "IdChiTietChiDinh";
				tableColumn8.DataType = DbType.Int64;
				tableColumn8.MaxLength = 0;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = true;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				RecordBase<KcbKetquaHa>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("kcb_ketqua_ha", table);
			}
		}

		// Token: 0x17000C39 RID: 3129
		// (get) Token: 0x06001E81 RID: 7809 RVA: 0x00075EA0 File Offset: 0x000740A0
		// (set) Token: 0x06001E82 RID: 7810 RVA: 0x00075EBD File Offset: 0x000740BD
		[Bindable(true)]
		[XmlAttribute("Id")]
		public long Id
		{
			get
			{
				return base.GetColumnValue<long>(KcbKetquaHa.Columns.Id);
			}
			set
			{
				base.SetColumnValue(KcbKetquaHa.Columns.Id, value);
			}
		}

		// Token: 0x17000C3A RID: 3130
		// (get) Token: 0x06001E83 RID: 7811 RVA: 0x00075ED4 File Offset: 0x000740D4
		// (set) Token: 0x06001E84 RID: 7812 RVA: 0x00075EF1 File Offset: 0x000740F1
		[XmlAttribute("NameFile")]
		[Bindable(true)]
		public string NameFile
		{
			get
			{
				return base.GetColumnValue<string>(KcbKetquaHa.Columns.NameFile);
			}
			set
			{
				base.SetColumnValue(KcbKetquaHa.Columns.NameFile, value);
			}
		}

		// Token: 0x17000C3B RID: 3131
		// (get) Token: 0x06001E85 RID: 7813 RVA: 0x00075F04 File Offset: 0x00074104
		// (set) Token: 0x06001E86 RID: 7814 RVA: 0x00075F21 File Offset: 0x00074121
		[XmlAttribute("DisplayName")]
		[Bindable(true)]
		public string DisplayName
		{
			get
			{
				return base.GetColumnValue<string>(KcbKetquaHa.Columns.DisplayName);
			}
			set
			{
				base.SetColumnValue(KcbKetquaHa.Columns.DisplayName, value);
			}
		}

		// Token: 0x17000C3C RID: 3132
		// (get) Token: 0x06001E87 RID: 7815 RVA: 0x00075F34 File Offset: 0x00074134
		// (set) Token: 0x06001E88 RID: 7816 RVA: 0x00075F51 File Offset: 0x00074151
		[Bindable(true)]
		[XmlAttribute("FileData")]
		public byte[] FileData
		{
			get
			{
				return base.GetColumnValue<byte[]>(KcbKetquaHa.Columns.FileData);
			}
			set
			{
				base.SetColumnValue(KcbKetquaHa.Columns.FileData, value);
			}
		}

		// Token: 0x17000C3D RID: 3133
		// (get) Token: 0x06001E89 RID: 7817 RVA: 0x00075F64 File Offset: 0x00074164
		// (set) Token: 0x06001E8A RID: 7818 RVA: 0x00075F81 File Offset: 0x00074181
		[Bindable(true)]
		[XmlAttribute("FileSize")]
		public long? FileSize
		{
			get
			{
				return base.GetColumnValue<long?>(KcbKetquaHa.Columns.FileSize);
			}
			set
			{
				base.SetColumnValue(KcbKetquaHa.Columns.FileSize, value);
			}
		}

		// Token: 0x17000C3E RID: 3134
		// (get) Token: 0x06001E8B RID: 7819 RVA: 0x00075F98 File Offset: 0x00074198
		// (set) Token: 0x06001E8C RID: 7820 RVA: 0x00075FB5 File Offset: 0x000741B5
		[XmlAttribute("UploadDate")]
		[Bindable(true)]
		public DateTime? UploadDate
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbKetquaHa.Columns.UploadDate);
			}
			set
			{
				base.SetColumnValue(KcbKetquaHa.Columns.UploadDate, value);
			}
		}

		// Token: 0x17000C3F RID: 3135
		// (get) Token: 0x06001E8D RID: 7821 RVA: 0x00075FCC File Offset: 0x000741CC
		// (set) Token: 0x06001E8E RID: 7822 RVA: 0x00075FE9 File Offset: 0x000741E9
		[XmlAttribute("MaLanKham")]
		[Bindable(true)]
		public string MaLanKham
		{
			get
			{
				return base.GetColumnValue<string>(KcbKetquaHa.Columns.MaLanKham);
			}
			set
			{
				base.SetColumnValue(KcbKetquaHa.Columns.MaLanKham, value);
			}
		}

		// Token: 0x17000C40 RID: 3136
		// (get) Token: 0x06001E8F RID: 7823 RVA: 0x00075FFC File Offset: 0x000741FC
		// (set) Token: 0x06001E90 RID: 7824 RVA: 0x00076019 File Offset: 0x00074219
		[XmlAttribute("IdChiTietChiDinh")]
		[Bindable(true)]
		public long? IdChiTietChiDinh
		{
			get
			{
				return base.GetColumnValue<long?>(KcbKetquaHa.Columns.IdChiTietChiDinh);
			}
			set
			{
				base.SetColumnValue(KcbKetquaHa.Columns.IdChiTietChiDinh, value);
			}
		}

		// Token: 0x06001E91 RID: 7825 RVA: 0x00076030 File Offset: 0x00074230
		public static void Insert(string varNameFile, string varDisplayName, byte[] varFileData, long? varFileSize, DateTime? varUploadDate, string varMaLanKham, long? varIdChiTietChiDinh)
		{
			KcbKetquaHa kcbKetquaHa = new KcbKetquaHa();
			kcbKetquaHa.NameFile = varNameFile;
			kcbKetquaHa.DisplayName = varDisplayName;
			kcbKetquaHa.FileData = varFileData;
			kcbKetquaHa.FileSize = varFileSize;
			kcbKetquaHa.UploadDate = varUploadDate;
			kcbKetquaHa.MaLanKham = varMaLanKham;
			kcbKetquaHa.IdChiTietChiDinh = varIdChiTietChiDinh;
			if (HttpContext.Current != null)
			{
				kcbKetquaHa.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbKetquaHa.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06001E92 RID: 7826 RVA: 0x000760C0 File Offset: 0x000742C0
		public static void Update(long varId, string varNameFile, string varDisplayName, byte[] varFileData, long? varFileSize, DateTime? varUploadDate, string varMaLanKham, long? varIdChiTietChiDinh)
		{
			KcbKetquaHa kcbKetquaHa = new KcbKetquaHa();
			kcbKetquaHa.Id = varId;
			kcbKetquaHa.NameFile = varNameFile;
			kcbKetquaHa.DisplayName = varDisplayName;
			kcbKetquaHa.FileData = varFileData;
			kcbKetquaHa.FileSize = varFileSize;
			kcbKetquaHa.UploadDate = varUploadDate;
			kcbKetquaHa.MaLanKham = varMaLanKham;
			kcbKetquaHa.IdChiTietChiDinh = varIdChiTietChiDinh;
			kcbKetquaHa.IsNew = false;
			if (HttpContext.Current != null)
			{
				kcbKetquaHa.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbKetquaHa.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000C41 RID: 3137
		// (get) Token: 0x06001E93 RID: 7827 RVA: 0x00076160 File Offset: 0x00074360
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return KcbKetquaHa.Schema.Columns[0];
			}
		}

		// Token: 0x17000C42 RID: 3138
		// (get) Token: 0x06001E94 RID: 7828 RVA: 0x00076184 File Offset: 0x00074384
		public static TableSchema.TableColumn NameFileColumn
		{
			get
			{
				return KcbKetquaHa.Schema.Columns[1];
			}
		}

		// Token: 0x17000C43 RID: 3139
		// (get) Token: 0x06001E95 RID: 7829 RVA: 0x000761A8 File Offset: 0x000743A8
		public static TableSchema.TableColumn DisplayNameColumn
		{
			get
			{
				return KcbKetquaHa.Schema.Columns[2];
			}
		}

		// Token: 0x17000C44 RID: 3140
		// (get) Token: 0x06001E96 RID: 7830 RVA: 0x000761CC File Offset: 0x000743CC
		public static TableSchema.TableColumn FileDataColumn
		{
			get
			{
				return KcbKetquaHa.Schema.Columns[3];
			}
		}

		// Token: 0x17000C45 RID: 3141
		// (get) Token: 0x06001E97 RID: 7831 RVA: 0x000761F0 File Offset: 0x000743F0
		public static TableSchema.TableColumn FileSizeColumn
		{
			get
			{
				return KcbKetquaHa.Schema.Columns[4];
			}
		}

		// Token: 0x17000C46 RID: 3142
		// (get) Token: 0x06001E98 RID: 7832 RVA: 0x00076214 File Offset: 0x00074414
		public static TableSchema.TableColumn UploadDateColumn
		{
			get
			{
				return KcbKetquaHa.Schema.Columns[5];
			}
		}

		// Token: 0x17000C47 RID: 3143
		// (get) Token: 0x06001E99 RID: 7833 RVA: 0x00076238 File Offset: 0x00074438
		public static TableSchema.TableColumn MaLanKhamColumn
		{
			get
			{
				return KcbKetquaHa.Schema.Columns[6];
			}
		}

		// Token: 0x17000C48 RID: 3144
		// (get) Token: 0x06001E9A RID: 7834 RVA: 0x0007625C File Offset: 0x0007445C
		public static TableSchema.TableColumn IdChiTietChiDinhColumn
		{
			get
			{
				return KcbKetquaHa.Schema.Columns[7];
			}
		}

		// Token: 0x06001E9B RID: 7835 RVA: 0x00076280 File Offset: 0x00074480
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06001E9C RID: 7836 RVA: 0x00076298 File Offset: 0x00074498
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06001E9D RID: 7837 RVA: 0x000762B0 File Offset: 0x000744B0
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06001E9E RID: 7838 RVA: 0x000762B8 File Offset: 0x000744B8
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001E9F RID: 7839 RVA: 0x000762C1 File Offset: 0x000744C1
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001EA0 RID: 7840 RVA: 0x000762CA File Offset: 0x000744CA
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001EA1 RID: 7841 RVA: 0x000762D4 File Offset: 0x000744D4
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06001EA2 RID: 7842 RVA: 0x000762EC File Offset: 0x000744EC
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06001EA3 RID: 7843 RVA: 0x00076304 File Offset: 0x00074504
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06001EA4 RID: 7844 RVA: 0x0007631C File Offset: 0x0007451C
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06001EA5 RID: 7845 RVA: 0x00076334 File Offset: 0x00074534
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06001EA6 RID: 7846 RVA: 0x0007634C File Offset: 0x0007454C
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06001EA7 RID: 7847 RVA: 0x00076363 File Offset: 0x00074563
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06001EA8 RID: 7848 RVA: 0x0007636B File Offset: 0x0007456B
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06001EA9 RID: 7849 RVA: 0x00076373 File Offset: 0x00074573
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06001EAA RID: 7850 RVA: 0x0007637C File Offset: 0x0007457C
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06001EAB RID: 7851 RVA: 0x00076394 File Offset: 0x00074594
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06001EAC RID: 7852 RVA: 0x000763AC File Offset: 0x000745AC
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06001EAD RID: 7853 RVA: 0x000763C4 File Offset: 0x000745C4
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06001EAE RID: 7854 RVA: 0x000763DB File Offset: 0x000745DB
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06001EAF RID: 7855 RVA: 0x000763E8 File Offset: 0x000745E8
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06001EB0 RID: 7856 RVA: 0x00076400 File Offset: 0x00074600
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06001EB1 RID: 7857 RVA: 0x00076418 File Offset: 0x00074618
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06001EB2 RID: 7858 RVA: 0x00076430 File Offset: 0x00074630
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06001EB3 RID: 7859 RVA: 0x00076448 File Offset: 0x00074648
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06001EB4 RID: 7860 RVA: 0x00076460 File Offset: 0x00074660
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06001EB5 RID: 7861 RVA: 0x0007646C File Offset: 0x0007466C
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06001EB6 RID: 7862 RVA: 0x00076483 File Offset: 0x00074683
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06001EB7 RID: 7863 RVA: 0x0007648C File Offset: 0x0007468C
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06001EB8 RID: 7864 RVA: 0x00076498 File Offset: 0x00074698
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06001EB9 RID: 7865 RVA: 0x000764AF File Offset: 0x000746AF
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06001EBA RID: 7866 RVA: 0x000764B7 File Offset: 0x000746B7
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06001EBB RID: 7867 RVA: 0x000764BF File Offset: 0x000746BF
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06001EBC RID: 7868 RVA: 0x000764C8 File Offset: 0x000746C8
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06001EBD RID: 7869 RVA: 0x000764DF File Offset: 0x000746DF
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06001EBE RID: 7870 RVA: 0x000764E8 File Offset: 0x000746E8
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06001EBF RID: 7871 RVA: 0x000764FF File Offset: 0x000746FF
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06001EC0 RID: 7872 RVA: 0x00076508 File Offset: 0x00074708
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06001EC1 RID: 7873 RVA: 0x00076520 File Offset: 0x00074720
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06001EC2 RID: 7874 RVA: 0x00076538 File Offset: 0x00074738
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020000E0 RID: 224
		public struct Columns
		{
			// Token: 0x040006CE RID: 1742
			public static string Id = "Id";

			// Token: 0x040006CF RID: 1743
			public static string NameFile = "NameFile";

			// Token: 0x040006D0 RID: 1744
			public static string DisplayName = "DisplayName";

			// Token: 0x040006D1 RID: 1745
			public static string FileData = "FileData";

			// Token: 0x040006D2 RID: 1746
			public static string FileSize = "FileSize";

			// Token: 0x040006D3 RID: 1747
			public static string UploadDate = "UploadDate";

			// Token: 0x040006D4 RID: 1748
			public static string MaLanKham = "MaLanKham";

			// Token: 0x040006D5 RID: 1749
			public static string IdChiTietChiDinh = "IdChiTietChiDinh";
		}
	}
}
