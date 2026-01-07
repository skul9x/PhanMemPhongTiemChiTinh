using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000027 RID: 39
	[Serializable]
	public class DmucDiachinh : ActiveRecord<DmucDiachinh>, IActiveRecord, IRecordBase
	{
		// Token: 0x0600033E RID: 830 RVA: 0x0000B2F4 File Offset: 0x000094F4
		public DmucDiachinh()
		{
			DmucDiachinh.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x0600033F RID: 831 RVA: 0x0000B313 File Offset: 0x00009513
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06000340 RID: 832 RVA: 0x0000B320 File Offset: 0x00009520
		public DmucDiachinh(bool useDatabaseDefaults)
		{
			DmucDiachinh.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06000341 RID: 833 RVA: 0x0000B352 File Offset: 0x00009552
		public DmucDiachinh(object keyID)
		{
			DmucDiachinh.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06000342 RID: 834 RVA: 0x0000B372 File Offset: 0x00009572
		public DmucDiachinh(string columnName, object columnValue)
		{
			DmucDiachinh.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06000343 RID: 835 RVA: 0x0000B393 File Offset: 0x00009593
		protected static void SetSQLProps()
		{
			DmucDiachinh.GetTableSchema();
		}

		// Token: 0x06000344 RID: 836 RVA: 0x0000B39C File Offset: 0x0000959C
		public static Query CreateQuery()
		{
			return new Query(DmucDiachinh.Schema);
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x06000345 RID: 837 RVA: 0x0000B3B8 File Offset: 0x000095B8
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<DmucDiachinh>.BaseSchema == null)
				{
					DmucDiachinh.SetSQLProps();
				}
				return RecordBase<DmucDiachinh>.BaseSchema;
			}
		}

		// Token: 0x06000346 RID: 838 RVA: 0x0000B3E4 File Offset: 0x000095E4
		private static void GetTableSchema()
		{
			if (!RecordBase<DmucDiachinh>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("dmuc_diachinh", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "ma_diachinh";
				tableColumn.DataType = DbType.AnsiString;
				tableColumn.MaxLength = 10;
				tableColumn.AutoIncrement = false;
				tableColumn.IsNullable = false;
				tableColumn.IsPrimaryKey = true;
				tableColumn.IsForeignKey = false;
				tableColumn.IsReadOnly = false;
				tableColumn.DefaultSetting = "";
				tableColumn.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn);
				TableSchema.TableColumn tableColumn2 = new TableSchema.TableColumn(table);
				tableColumn2.ColumnName = "ten_diachinh";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 100;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "ma_cha";
				tableColumn3.DataType = DbType.AnsiString;
				tableColumn3.MaxLength = 10;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = true;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "stt_hthi";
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
				tableColumn5.ColumnName = "loai_diachinh";
				tableColumn5.DataType = DbType.Byte;
				tableColumn5.MaxLength = 0;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = true;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "((0))";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "mota_them";
				tableColumn6.DataType = DbType.String;
				tableColumn6.MaxLength = 255;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = true;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				RecordBase<DmucDiachinh>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("dmuc_diachinh", table);
			}
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x06000347 RID: 839 RVA: 0x0000B720 File Offset: 0x00009920
		// (set) Token: 0x06000348 RID: 840 RVA: 0x0000B73D File Offset: 0x0000993D
		[Bindable(true)]
		[XmlAttribute("MaDiachinh")]
		public string MaDiachinh
		{
			get
			{
				return base.GetColumnValue<string>(DmucDiachinh.Columns.MaDiachinh);
			}
			set
			{
				base.SetColumnValue(DmucDiachinh.Columns.MaDiachinh, value);
			}
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x06000349 RID: 841 RVA: 0x0000B750 File Offset: 0x00009950
		// (set) Token: 0x0600034A RID: 842 RVA: 0x0000B76D File Offset: 0x0000996D
		[XmlAttribute("TenDiachinh")]
		[Bindable(true)]
		public string TenDiachinh
		{
			get
			{
				return base.GetColumnValue<string>(DmucDiachinh.Columns.TenDiachinh);
			}
			set
			{
				base.SetColumnValue(DmucDiachinh.Columns.TenDiachinh, value);
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x0600034B RID: 843 RVA: 0x0000B780 File Offset: 0x00009980
		// (set) Token: 0x0600034C RID: 844 RVA: 0x0000B79D File Offset: 0x0000999D
		[XmlAttribute("MaCha")]
		[Bindable(true)]
		public string MaCha
		{
			get
			{
				return base.GetColumnValue<string>(DmucDiachinh.Columns.MaCha);
			}
			set
			{
				base.SetColumnValue(DmucDiachinh.Columns.MaCha, value);
			}
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x0600034D RID: 845 RVA: 0x0000B7B0 File Offset: 0x000099B0
		// (set) Token: 0x0600034E RID: 846 RVA: 0x0000B7CD File Offset: 0x000099CD
		[XmlAttribute("SttHthi")]
		[Bindable(true)]
		public short? SttHthi
		{
			get
			{
				return base.GetColumnValue<short?>(DmucDiachinh.Columns.SttHthi);
			}
			set
			{
				base.SetColumnValue(DmucDiachinh.Columns.SttHthi, value);
			}
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x0600034F RID: 847 RVA: 0x0000B7E4 File Offset: 0x000099E4
		// (set) Token: 0x06000350 RID: 848 RVA: 0x0000B801 File Offset: 0x00009A01
		[XmlAttribute("LoaiDiachinh")]
		[Bindable(true)]
		public byte? LoaiDiachinh
		{
			get
			{
				return base.GetColumnValue<byte?>(DmucDiachinh.Columns.LoaiDiachinh);
			}
			set
			{
				base.SetColumnValue(DmucDiachinh.Columns.LoaiDiachinh, value);
			}
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x06000351 RID: 849 RVA: 0x0000B818 File Offset: 0x00009A18
		// (set) Token: 0x06000352 RID: 850 RVA: 0x0000B835 File Offset: 0x00009A35
		[Bindable(true)]
		[XmlAttribute("MotaThem")]
		public string MotaThem
		{
			get
			{
				return base.GetColumnValue<string>(DmucDiachinh.Columns.MotaThem);
			}
			set
			{
				base.SetColumnValue(DmucDiachinh.Columns.MotaThem, value);
			}
		}

		// Token: 0x06000353 RID: 851 RVA: 0x0000B848 File Offset: 0x00009A48
		public static void Insert(string varMaDiachinh, string varTenDiachinh, string varMaCha, short? varSttHthi, byte? varLoaiDiachinh, string varMotaThem)
		{
			DmucDiachinh dmucDiachinh = new DmucDiachinh();
			dmucDiachinh.MaDiachinh = varMaDiachinh;
			dmucDiachinh.TenDiachinh = varTenDiachinh;
			dmucDiachinh.MaCha = varMaCha;
			dmucDiachinh.SttHthi = varSttHthi;
			dmucDiachinh.LoaiDiachinh = varLoaiDiachinh;
			dmucDiachinh.MotaThem = varMotaThem;
			if (HttpContext.Current != null)
			{
				dmucDiachinh.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucDiachinh.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06000354 RID: 852 RVA: 0x0000B8D0 File Offset: 0x00009AD0
		public static void Update(string varMaDiachinh, string varTenDiachinh, string varMaCha, short? varSttHthi, byte? varLoaiDiachinh, string varMotaThem)
		{
			DmucDiachinh dmucDiachinh = new DmucDiachinh();
			dmucDiachinh.MaDiachinh = varMaDiachinh;
			dmucDiachinh.TenDiachinh = varTenDiachinh;
			dmucDiachinh.MaCha = varMaCha;
			dmucDiachinh.SttHthi = varSttHthi;
			dmucDiachinh.LoaiDiachinh = varLoaiDiachinh;
			dmucDiachinh.MotaThem = varMotaThem;
			dmucDiachinh.IsNew = false;
			if (HttpContext.Current != null)
			{
				dmucDiachinh.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucDiachinh.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x06000355 RID: 853 RVA: 0x0000B960 File Offset: 0x00009B60
		public static TableSchema.TableColumn MaDiachinhColumn
		{
			get
			{
				return DmucDiachinh.Schema.Columns[0];
			}
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x06000356 RID: 854 RVA: 0x0000B984 File Offset: 0x00009B84
		public static TableSchema.TableColumn TenDiachinhColumn
		{
			get
			{
				return DmucDiachinh.Schema.Columns[1];
			}
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x06000357 RID: 855 RVA: 0x0000B9A8 File Offset: 0x00009BA8
		public static TableSchema.TableColumn MaChaColumn
		{
			get
			{
				return DmucDiachinh.Schema.Columns[2];
			}
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x06000358 RID: 856 RVA: 0x0000B9CC File Offset: 0x00009BCC
		public static TableSchema.TableColumn SttHthiColumn
		{
			get
			{
				return DmucDiachinh.Schema.Columns[3];
			}
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x06000359 RID: 857 RVA: 0x0000B9F0 File Offset: 0x00009BF0
		public static TableSchema.TableColumn LoaiDiachinhColumn
		{
			get
			{
				return DmucDiachinh.Schema.Columns[4];
			}
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x0600035A RID: 858 RVA: 0x0000BA14 File Offset: 0x00009C14
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return DmucDiachinh.Schema.Columns[5];
			}
		}

		// Token: 0x0600035B RID: 859 RVA: 0x0000BA38 File Offset: 0x00009C38
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x0600035C RID: 860 RVA: 0x0000BA50 File Offset: 0x00009C50
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x0600035D RID: 861 RVA: 0x0000BA68 File Offset: 0x00009C68
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x0600035E RID: 862 RVA: 0x0000BA70 File Offset: 0x00009C70
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600035F RID: 863 RVA: 0x0000BA79 File Offset: 0x00009C79
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000360 RID: 864 RVA: 0x0000BA82 File Offset: 0x00009C82
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000361 RID: 865 RVA: 0x0000BA8C File Offset: 0x00009C8C
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06000362 RID: 866 RVA: 0x0000BAA4 File Offset: 0x00009CA4
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06000363 RID: 867 RVA: 0x0000BABC File Offset: 0x00009CBC
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06000364 RID: 868 RVA: 0x0000BAD4 File Offset: 0x00009CD4
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06000365 RID: 869 RVA: 0x0000BAEC File Offset: 0x00009CEC
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06000366 RID: 870 RVA: 0x0000BB04 File Offset: 0x00009D04
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06000367 RID: 871 RVA: 0x0000BB1B File Offset: 0x00009D1B
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06000368 RID: 872 RVA: 0x0000BB23 File Offset: 0x00009D23
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06000369 RID: 873 RVA: 0x0000BB2B File Offset: 0x00009D2B
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x0600036A RID: 874 RVA: 0x0000BB34 File Offset: 0x00009D34
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x0600036B RID: 875 RVA: 0x0000BB4C File Offset: 0x00009D4C
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x0600036C RID: 876 RVA: 0x0000BB64 File Offset: 0x00009D64
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x0600036D RID: 877 RVA: 0x0000BB7C File Offset: 0x00009D7C
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x0600036E RID: 878 RVA: 0x0000BB93 File Offset: 0x00009D93
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x0600036F RID: 879 RVA: 0x0000BBA0 File Offset: 0x00009DA0
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06000370 RID: 880 RVA: 0x0000BBB8 File Offset: 0x00009DB8
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06000371 RID: 881 RVA: 0x0000BBD0 File Offset: 0x00009DD0
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06000372 RID: 882 RVA: 0x0000BBE8 File Offset: 0x00009DE8
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06000373 RID: 883 RVA: 0x0000BC00 File Offset: 0x00009E00
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06000374 RID: 884 RVA: 0x0000BC18 File Offset: 0x00009E18
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06000375 RID: 885 RVA: 0x0000BC24 File Offset: 0x00009E24
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06000376 RID: 886 RVA: 0x0000BC3B File Offset: 0x00009E3B
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06000377 RID: 887 RVA: 0x0000BC44 File Offset: 0x00009E44
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06000378 RID: 888 RVA: 0x0000BC50 File Offset: 0x00009E50
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06000379 RID: 889 RVA: 0x0000BC67 File Offset: 0x00009E67
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x0600037A RID: 890 RVA: 0x0000BC6F File Offset: 0x00009E6F
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x0600037B RID: 891 RVA: 0x0000BC77 File Offset: 0x00009E77
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x0600037C RID: 892 RVA: 0x0000BC80 File Offset: 0x00009E80
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x0600037D RID: 893 RVA: 0x0000BC97 File Offset: 0x00009E97
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x0600037E RID: 894 RVA: 0x0000BCA0 File Offset: 0x00009EA0
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x0600037F RID: 895 RVA: 0x0000BCB7 File Offset: 0x00009EB7
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06000380 RID: 896 RVA: 0x0000BCC0 File Offset: 0x00009EC0
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06000381 RID: 897 RVA: 0x0000BCD8 File Offset: 0x00009ED8
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06000382 RID: 898 RVA: 0x0000BCF0 File Offset: 0x00009EF0
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000028 RID: 40
		public struct Columns
		{
			// Token: 0x04000128 RID: 296
			public static string MaDiachinh = "ma_diachinh";

			// Token: 0x04000129 RID: 297
			public static string TenDiachinh = "ten_diachinh";

			// Token: 0x0400012A RID: 298
			public static string MaCha = "ma_cha";

			// Token: 0x0400012B RID: 299
			public static string SttHthi = "stt_hthi";

			// Token: 0x0400012C RID: 300
			public static string LoaiDiachinh = "loai_diachinh";

			// Token: 0x0400012D RID: 301
			public static string MotaThem = "mota_them";
		}
	}
}
