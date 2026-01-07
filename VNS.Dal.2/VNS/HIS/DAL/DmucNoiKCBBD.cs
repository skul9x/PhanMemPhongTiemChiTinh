using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000077 RID: 119
	[Serializable]
	public class DmucNoiKCBBD : ActiveRecord<DmucNoiKCBBD>, IActiveRecord, IRecordBase
	{
		// Token: 0x06000B7E RID: 2942 RVA: 0x00026354 File Offset: 0x00024554
		public DmucNoiKCBBD()
		{
			DmucNoiKCBBD.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06000B7F RID: 2943 RVA: 0x00026373 File Offset: 0x00024573
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06000B80 RID: 2944 RVA: 0x00026380 File Offset: 0x00024580
		public DmucNoiKCBBD(bool useDatabaseDefaults)
		{
			DmucNoiKCBBD.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06000B81 RID: 2945 RVA: 0x000263B2 File Offset: 0x000245B2
		public DmucNoiKCBBD(object keyID)
		{
			DmucNoiKCBBD.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06000B82 RID: 2946 RVA: 0x000263D2 File Offset: 0x000245D2
		public DmucNoiKCBBD(string columnName, object columnValue)
		{
			DmucNoiKCBBD.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06000B83 RID: 2947 RVA: 0x000263F3 File Offset: 0x000245F3
		protected static void SetSQLProps()
		{
			DmucNoiKCBBD.GetTableSchema();
		}

		// Token: 0x06000B84 RID: 2948 RVA: 0x000263FC File Offset: 0x000245FC
		public static Query CreateQuery()
		{
			return new Query(DmucNoiKCBBD.Schema);
		}

		// Token: 0x170003A7 RID: 935
		// (get) Token: 0x06000B85 RID: 2949 RVA: 0x00026418 File Offset: 0x00024618
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<DmucNoiKCBBD>.BaseSchema == null)
				{
					DmucNoiKCBBD.SetSQLProps();
				}
				return RecordBase<DmucNoiKCBBD>.BaseSchema;
			}
		}

		// Token: 0x06000B86 RID: 2950 RVA: 0x00026444 File Offset: 0x00024644
		private static void GetTableSchema()
		{
			if (!RecordBase<DmucNoiKCBBD>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("dmuc_noiKCBBD", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_kcbbd";
				tableColumn.DataType = DbType.Int32;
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
				tableColumn2.ColumnName = "ma_diachinh";
				tableColumn2.DataType = DbType.AnsiString;
				tableColumn2.MaxLength = 10;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = true;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "ma_kcbbd";
				tableColumn3.DataType = DbType.AnsiString;
				tableColumn3.MaxLength = 5;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "ten_kcbbd";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 254;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "stt_hthi";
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
				tableColumn6.ColumnName = "mota_them";
				tableColumn6.DataType = DbType.String;
				tableColumn6.MaxLength = 200;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = true;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "dia_chi";
				tableColumn7.DataType = DbType.String;
				tableColumn7.MaxLength = 254;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				RecordBase<DmucNoiKCBBD>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("dmuc_noiKCBBD", table);
			}
		}

		// Token: 0x170003A8 RID: 936
		// (get) Token: 0x06000B87 RID: 2951 RVA: 0x00026804 File Offset: 0x00024A04
		// (set) Token: 0x06000B88 RID: 2952 RVA: 0x00026821 File Offset: 0x00024A21
		[XmlAttribute("IdKcbbd")]
		[Bindable(true)]
		public int IdKcbbd
		{
			get
			{
				return base.GetColumnValue<int>(DmucNoiKCBBD.Columns.IdKcbbd);
			}
			set
			{
				base.SetColumnValue(DmucNoiKCBBD.Columns.IdKcbbd, value);
			}
		}

		// Token: 0x170003A9 RID: 937
		// (get) Token: 0x06000B89 RID: 2953 RVA: 0x00026838 File Offset: 0x00024A38
		// (set) Token: 0x06000B8A RID: 2954 RVA: 0x00026855 File Offset: 0x00024A55
		[XmlAttribute("MaDiachinh")]
		[Bindable(true)]
		public string MaDiachinh
		{
			get
			{
				return base.GetColumnValue<string>(DmucNoiKCBBD.Columns.MaDiachinh);
			}
			set
			{
				base.SetColumnValue(DmucNoiKCBBD.Columns.MaDiachinh, value);
			}
		}

		// Token: 0x170003AA RID: 938
		// (get) Token: 0x06000B8B RID: 2955 RVA: 0x00026868 File Offset: 0x00024A68
		// (set) Token: 0x06000B8C RID: 2956 RVA: 0x00026885 File Offset: 0x00024A85
		[XmlAttribute("MaKcbbd")]
		[Bindable(true)]
		public string MaKcbbd
		{
			get
			{
				return base.GetColumnValue<string>(DmucNoiKCBBD.Columns.MaKcbbd);
			}
			set
			{
				base.SetColumnValue(DmucNoiKCBBD.Columns.MaKcbbd, value);
			}
		}

		// Token: 0x170003AB RID: 939
		// (get) Token: 0x06000B8D RID: 2957 RVA: 0x00026898 File Offset: 0x00024A98
		// (set) Token: 0x06000B8E RID: 2958 RVA: 0x000268B5 File Offset: 0x00024AB5
		[Bindable(true)]
		[XmlAttribute("TenKcbbd")]
		public string TenKcbbd
		{
			get
			{
				return base.GetColumnValue<string>(DmucNoiKCBBD.Columns.TenKcbbd);
			}
			set
			{
				base.SetColumnValue(DmucNoiKCBBD.Columns.TenKcbbd, value);
			}
		}

		// Token: 0x170003AC RID: 940
		// (get) Token: 0x06000B8F RID: 2959 RVA: 0x000268C8 File Offset: 0x00024AC8
		// (set) Token: 0x06000B90 RID: 2960 RVA: 0x000268E5 File Offset: 0x00024AE5
		[XmlAttribute("SttHthi")]
		[Bindable(true)]
		public short? SttHthi
		{
			get
			{
				return base.GetColumnValue<short?>(DmucNoiKCBBD.Columns.SttHthi);
			}
			set
			{
				base.SetColumnValue(DmucNoiKCBBD.Columns.SttHthi, value);
			}
		}

		// Token: 0x170003AD RID: 941
		// (get) Token: 0x06000B91 RID: 2961 RVA: 0x000268FC File Offset: 0x00024AFC
		// (set) Token: 0x06000B92 RID: 2962 RVA: 0x00026919 File Offset: 0x00024B19
		[XmlAttribute("MotaThem")]
		[Bindable(true)]
		public string MotaThem
		{
			get
			{
				return base.GetColumnValue<string>(DmucNoiKCBBD.Columns.MotaThem);
			}
			set
			{
				base.SetColumnValue(DmucNoiKCBBD.Columns.MotaThem, value);
			}
		}

		// Token: 0x170003AE RID: 942
		// (get) Token: 0x06000B93 RID: 2963 RVA: 0x0002692C File Offset: 0x00024B2C
		// (set) Token: 0x06000B94 RID: 2964 RVA: 0x00026949 File Offset: 0x00024B49
		[Bindable(true)]
		[XmlAttribute("DiaChi")]
		public string DiaChi
		{
			get
			{
				return base.GetColumnValue<string>(DmucNoiKCBBD.Columns.DiaChi);
			}
			set
			{
				base.SetColumnValue(DmucNoiKCBBD.Columns.DiaChi, value);
			}
		}

		// Token: 0x06000B95 RID: 2965 RVA: 0x0002695C File Offset: 0x00024B5C
		public static void Insert(string varMaDiachinh, string varMaKcbbd, string varTenKcbbd, short? varSttHthi, string varMotaThem, string varDiaChi)
		{
			DmucNoiKCBBD dmucNoiKCBBD = new DmucNoiKCBBD();
			dmucNoiKCBBD.MaDiachinh = varMaDiachinh;
			dmucNoiKCBBD.MaKcbbd = varMaKcbbd;
			dmucNoiKCBBD.TenKcbbd = varTenKcbbd;
			dmucNoiKCBBD.SttHthi = varSttHthi;
			dmucNoiKCBBD.MotaThem = varMotaThem;
			dmucNoiKCBBD.DiaChi = varDiaChi;
			if (HttpContext.Current != null)
			{
				dmucNoiKCBBD.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucNoiKCBBD.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06000B96 RID: 2966 RVA: 0x000269E4 File Offset: 0x00024BE4
		public static void Update(int varIdKcbbd, string varMaDiachinh, string varMaKcbbd, string varTenKcbbd, short? varSttHthi, string varMotaThem, string varDiaChi)
		{
			DmucNoiKCBBD dmucNoiKCBBD = new DmucNoiKCBBD();
			dmucNoiKCBBD.IdKcbbd = varIdKcbbd;
			dmucNoiKCBBD.MaDiachinh = varMaDiachinh;
			dmucNoiKCBBD.MaKcbbd = varMaKcbbd;
			dmucNoiKCBBD.TenKcbbd = varTenKcbbd;
			dmucNoiKCBBD.SttHthi = varSttHthi;
			dmucNoiKCBBD.MotaThem = varMotaThem;
			dmucNoiKCBBD.DiaChi = varDiaChi;
			dmucNoiKCBBD.IsNew = false;
			if (HttpContext.Current != null)
			{
				dmucNoiKCBBD.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucNoiKCBBD.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x170003AF RID: 943
		// (get) Token: 0x06000B97 RID: 2967 RVA: 0x00026A7C File Offset: 0x00024C7C
		public static TableSchema.TableColumn IdKcbbdColumn
		{
			get
			{
				return DmucNoiKCBBD.Schema.Columns[0];
			}
		}

		// Token: 0x170003B0 RID: 944
		// (get) Token: 0x06000B98 RID: 2968 RVA: 0x00026AA0 File Offset: 0x00024CA0
		public static TableSchema.TableColumn MaDiachinhColumn
		{
			get
			{
				return DmucNoiKCBBD.Schema.Columns[1];
			}
		}

		// Token: 0x170003B1 RID: 945
		// (get) Token: 0x06000B99 RID: 2969 RVA: 0x00026AC4 File Offset: 0x00024CC4
		public static TableSchema.TableColumn MaKcbbdColumn
		{
			get
			{
				return DmucNoiKCBBD.Schema.Columns[2];
			}
		}

		// Token: 0x170003B2 RID: 946
		// (get) Token: 0x06000B9A RID: 2970 RVA: 0x00026AE8 File Offset: 0x00024CE8
		public static TableSchema.TableColumn TenKcbbdColumn
		{
			get
			{
				return DmucNoiKCBBD.Schema.Columns[3];
			}
		}

		// Token: 0x170003B3 RID: 947
		// (get) Token: 0x06000B9B RID: 2971 RVA: 0x00026B0C File Offset: 0x00024D0C
		public static TableSchema.TableColumn SttHthiColumn
		{
			get
			{
				return DmucNoiKCBBD.Schema.Columns[4];
			}
		}

		// Token: 0x170003B4 RID: 948
		// (get) Token: 0x06000B9C RID: 2972 RVA: 0x00026B30 File Offset: 0x00024D30
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return DmucNoiKCBBD.Schema.Columns[5];
			}
		}

		// Token: 0x170003B5 RID: 949
		// (get) Token: 0x06000B9D RID: 2973 RVA: 0x00026B54 File Offset: 0x00024D54
		public static TableSchema.TableColumn DiaChiColumn
		{
			get
			{
				return DmucNoiKCBBD.Schema.Columns[6];
			}
		}

		// Token: 0x06000B9E RID: 2974 RVA: 0x00026B78 File Offset: 0x00024D78
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06000B9F RID: 2975 RVA: 0x00026B90 File Offset: 0x00024D90
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06000BA0 RID: 2976 RVA: 0x00026BA8 File Offset: 0x00024DA8
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06000BA1 RID: 2977 RVA: 0x00026BB0 File Offset: 0x00024DB0
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000BA2 RID: 2978 RVA: 0x00026BB9 File Offset: 0x00024DB9
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000BA3 RID: 2979 RVA: 0x00026BC2 File Offset: 0x00024DC2
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000BA4 RID: 2980 RVA: 0x00026BCC File Offset: 0x00024DCC
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06000BA5 RID: 2981 RVA: 0x00026BE4 File Offset: 0x00024DE4
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06000BA6 RID: 2982 RVA: 0x00026BFC File Offset: 0x00024DFC
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06000BA7 RID: 2983 RVA: 0x00026C14 File Offset: 0x00024E14
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06000BA8 RID: 2984 RVA: 0x00026C2C File Offset: 0x00024E2C
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06000BA9 RID: 2985 RVA: 0x00026C44 File Offset: 0x00024E44
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06000BAA RID: 2986 RVA: 0x00026C5B File Offset: 0x00024E5B
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06000BAB RID: 2987 RVA: 0x00026C63 File Offset: 0x00024E63
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06000BAC RID: 2988 RVA: 0x00026C6B File Offset: 0x00024E6B
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06000BAD RID: 2989 RVA: 0x00026C74 File Offset: 0x00024E74
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06000BAE RID: 2990 RVA: 0x00026C8C File Offset: 0x00024E8C
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06000BAF RID: 2991 RVA: 0x00026CA4 File Offset: 0x00024EA4
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06000BB0 RID: 2992 RVA: 0x00026CBC File Offset: 0x00024EBC
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06000BB1 RID: 2993 RVA: 0x00026CD3 File Offset: 0x00024ED3
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06000BB2 RID: 2994 RVA: 0x00026CE0 File Offset: 0x00024EE0
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06000BB3 RID: 2995 RVA: 0x00026CF8 File Offset: 0x00024EF8
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06000BB4 RID: 2996 RVA: 0x00026D10 File Offset: 0x00024F10
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06000BB5 RID: 2997 RVA: 0x00026D28 File Offset: 0x00024F28
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06000BB6 RID: 2998 RVA: 0x00026D40 File Offset: 0x00024F40
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06000BB7 RID: 2999 RVA: 0x00026D58 File Offset: 0x00024F58
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06000BB8 RID: 3000 RVA: 0x00026D64 File Offset: 0x00024F64
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06000BB9 RID: 3001 RVA: 0x00026D7B File Offset: 0x00024F7B
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06000BBA RID: 3002 RVA: 0x00026D84 File Offset: 0x00024F84
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06000BBB RID: 3003 RVA: 0x00026D90 File Offset: 0x00024F90
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06000BBC RID: 3004 RVA: 0x00026DA7 File Offset: 0x00024FA7
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06000BBD RID: 3005 RVA: 0x00026DAF File Offset: 0x00024FAF
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06000BBE RID: 3006 RVA: 0x00026DB7 File Offset: 0x00024FB7
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06000BBF RID: 3007 RVA: 0x00026DC0 File Offset: 0x00024FC0
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06000BC0 RID: 3008 RVA: 0x00026DD7 File Offset: 0x00024FD7
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06000BC1 RID: 3009 RVA: 0x00026DE0 File Offset: 0x00024FE0
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06000BC2 RID: 3010 RVA: 0x00026DF7 File Offset: 0x00024FF7
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06000BC3 RID: 3011 RVA: 0x00026E00 File Offset: 0x00025000
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06000BC4 RID: 3012 RVA: 0x00026E18 File Offset: 0x00025018
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06000BC5 RID: 3013 RVA: 0x00026E30 File Offset: 0x00025030
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000078 RID: 120
		public struct Columns
		{
			// Token: 0x0400026C RID: 620
			public static string IdKcbbd = "id_kcbbd";

			// Token: 0x0400026D RID: 621
			public static string MaDiachinh = "ma_diachinh";

			// Token: 0x0400026E RID: 622
			public static string MaKcbbd = "ma_kcbbd";

			// Token: 0x0400026F RID: 623
			public static string TenKcbbd = "ten_kcbbd";

			// Token: 0x04000270 RID: 624
			public static string SttHthi = "stt_hthi";

			// Token: 0x04000271 RID: 625
			public static string MotaThem = "mota_them";

			// Token: 0x04000272 RID: 626
			public static string DiaChi = "dia_chi";
		}
	}
}
