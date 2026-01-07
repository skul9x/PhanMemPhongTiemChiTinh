using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200004F RID: 79
	[Serializable]
	public class DmucLoaithuoc : ActiveRecord<DmucLoaithuoc>, IActiveRecord, IRecordBase
	{
		// Token: 0x0600078B RID: 1931 RVA: 0x0001A330 File Offset: 0x00018530
		public DmucLoaithuoc()
		{
			DmucLoaithuoc.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x0600078C RID: 1932 RVA: 0x0001A34F File Offset: 0x0001854F
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x0600078D RID: 1933 RVA: 0x0001A35C File Offset: 0x0001855C
		public DmucLoaithuoc(bool useDatabaseDefaults)
		{
			DmucLoaithuoc.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x0600078E RID: 1934 RVA: 0x0001A38E File Offset: 0x0001858E
		public DmucLoaithuoc(object keyID)
		{
			DmucLoaithuoc.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x0600078F RID: 1935 RVA: 0x0001A3AE File Offset: 0x000185AE
		public DmucLoaithuoc(string columnName, object columnValue)
		{
			DmucLoaithuoc.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06000790 RID: 1936 RVA: 0x0001A3CF File Offset: 0x000185CF
		protected static void SetSQLProps()
		{
			DmucLoaithuoc.GetTableSchema();
		}

		// Token: 0x06000791 RID: 1937 RVA: 0x0001A3D8 File Offset: 0x000185D8
		public static Query CreateQuery()
		{
			return new Query(DmucLoaithuoc.Schema);
		}

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x06000792 RID: 1938 RVA: 0x0001A3F4 File Offset: 0x000185F4
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<DmucLoaithuoc>.BaseSchema == null)
				{
					DmucLoaithuoc.SetSQLProps();
				}
				return RecordBase<DmucLoaithuoc>.BaseSchema;
			}
		}

		// Token: 0x06000793 RID: 1939 RVA: 0x0001A420 File Offset: 0x00018620
		private static void GetTableSchema()
		{
			if (!RecordBase<DmucLoaithuoc>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("dmuc_loaithuoc", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_loaithuoc";
				tableColumn.DataType = DbType.Int16;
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
				tableColumn2.ColumnName = "ma_loaithuoc";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 20;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "(N'THUOC')";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "ten_loaithuoc";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 255;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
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
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "mota_them";
				tableColumn5.DataType = DbType.String;
				tableColumn5.MaxLength = 255;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = true;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "ma_nhomthuoc";
				tableColumn6.DataType = DbType.String;
				tableColumn6.MaxLength = 20;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = true;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "in_rieng";
				tableColumn7.DataType = DbType.Int16;
				tableColumn7.MaxLength = 0;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "((0))";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "kieu_thuocvattu";
				tableColumn8.DataType = DbType.String;
				tableColumn8.MaxLength = 10;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = true;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				RecordBase<DmucLoaithuoc>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("dmuc_loaithuoc", table);
			}
		}

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x06000794 RID: 1940 RVA: 0x0001A860 File Offset: 0x00018A60
		// (set) Token: 0x06000795 RID: 1941 RVA: 0x0001A87D File Offset: 0x00018A7D
		[XmlAttribute("IdLoaithuoc")]
		[Bindable(true)]
		public short IdLoaithuoc
		{
			get
			{
				return base.GetColumnValue<short>(DmucLoaithuoc.Columns.IdLoaithuoc);
			}
			set
			{
				base.SetColumnValue(DmucLoaithuoc.Columns.IdLoaithuoc, value);
			}
		}

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x06000796 RID: 1942 RVA: 0x0001A894 File Offset: 0x00018A94
		// (set) Token: 0x06000797 RID: 1943 RVA: 0x0001A8B1 File Offset: 0x00018AB1
		[Bindable(true)]
		[XmlAttribute("MaLoaithuoc")]
		public string MaLoaithuoc
		{
			get
			{
				return base.GetColumnValue<string>(DmucLoaithuoc.Columns.MaLoaithuoc);
			}
			set
			{
				base.SetColumnValue(DmucLoaithuoc.Columns.MaLoaithuoc, value);
			}
		}

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x06000798 RID: 1944 RVA: 0x0001A8C4 File Offset: 0x00018AC4
		// (set) Token: 0x06000799 RID: 1945 RVA: 0x0001A8E1 File Offset: 0x00018AE1
		[Bindable(true)]
		[XmlAttribute("TenLoaithuoc")]
		public string TenLoaithuoc
		{
			get
			{
				return base.GetColumnValue<string>(DmucLoaithuoc.Columns.TenLoaithuoc);
			}
			set
			{
				base.SetColumnValue(DmucLoaithuoc.Columns.TenLoaithuoc, value);
			}
		}

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x0600079A RID: 1946 RVA: 0x0001A8F4 File Offset: 0x00018AF4
		// (set) Token: 0x0600079B RID: 1947 RVA: 0x0001A911 File Offset: 0x00018B11
		[Bindable(true)]
		[XmlAttribute("SttHthi")]
		public short SttHthi
		{
			get
			{
				return base.GetColumnValue<short>(DmucLoaithuoc.Columns.SttHthi);
			}
			set
			{
				base.SetColumnValue(DmucLoaithuoc.Columns.SttHthi, value);
			}
		}

		// Token: 0x17000287 RID: 647
		// (get) Token: 0x0600079C RID: 1948 RVA: 0x0001A928 File Offset: 0x00018B28
		// (set) Token: 0x0600079D RID: 1949 RVA: 0x0001A945 File Offset: 0x00018B45
		[XmlAttribute("MotaThem")]
		[Bindable(true)]
		public string MotaThem
		{
			get
			{
				return base.GetColumnValue<string>(DmucLoaithuoc.Columns.MotaThem);
			}
			set
			{
				base.SetColumnValue(DmucLoaithuoc.Columns.MotaThem, value);
			}
		}

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x0600079E RID: 1950 RVA: 0x0001A958 File Offset: 0x00018B58
		// (set) Token: 0x0600079F RID: 1951 RVA: 0x0001A975 File Offset: 0x00018B75
		[XmlAttribute("MaNhomthuoc")]
		[Bindable(true)]
		public string MaNhomthuoc
		{
			get
			{
				return base.GetColumnValue<string>(DmucLoaithuoc.Columns.MaNhomthuoc);
			}
			set
			{
				base.SetColumnValue(DmucLoaithuoc.Columns.MaNhomthuoc, value);
			}
		}

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x060007A0 RID: 1952 RVA: 0x0001A988 File Offset: 0x00018B88
		// (set) Token: 0x060007A1 RID: 1953 RVA: 0x0001A9A5 File Offset: 0x00018BA5
		[Bindable(true)]
		[XmlAttribute("InRieng")]
		public short? InRieng
		{
			get
			{
				return base.GetColumnValue<short?>(DmucLoaithuoc.Columns.InRieng);
			}
			set
			{
				base.SetColumnValue(DmucLoaithuoc.Columns.InRieng, value);
			}
		}

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x060007A2 RID: 1954 RVA: 0x0001A9BC File Offset: 0x00018BBC
		// (set) Token: 0x060007A3 RID: 1955 RVA: 0x0001A9D9 File Offset: 0x00018BD9
		[XmlAttribute("KieuThuocvattu")]
		[Bindable(true)]
		public string KieuThuocvattu
		{
			get
			{
				return base.GetColumnValue<string>(DmucLoaithuoc.Columns.KieuThuocvattu);
			}
			set
			{
				base.SetColumnValue(DmucLoaithuoc.Columns.KieuThuocvattu, value);
			}
		}

		// Token: 0x060007A4 RID: 1956 RVA: 0x0001A9EC File Offset: 0x00018BEC
		public static void Insert(string varMaLoaithuoc, string varTenLoaithuoc, short varSttHthi, string varMotaThem, string varMaNhomthuoc, short? varInRieng, string varKieuThuocvattu)
		{
			DmucLoaithuoc dmucLoaithuoc = new DmucLoaithuoc();
			dmucLoaithuoc.MaLoaithuoc = varMaLoaithuoc;
			dmucLoaithuoc.TenLoaithuoc = varTenLoaithuoc;
			dmucLoaithuoc.SttHthi = varSttHthi;
			dmucLoaithuoc.MotaThem = varMotaThem;
			dmucLoaithuoc.MaNhomthuoc = varMaNhomthuoc;
			dmucLoaithuoc.InRieng = varInRieng;
			dmucLoaithuoc.KieuThuocvattu = varKieuThuocvattu;
			if (HttpContext.Current != null)
			{
				dmucLoaithuoc.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucLoaithuoc.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x060007A5 RID: 1957 RVA: 0x0001AA7C File Offset: 0x00018C7C
		public static void Update(short varIdLoaithuoc, string varMaLoaithuoc, string varTenLoaithuoc, short varSttHthi, string varMotaThem, string varMaNhomthuoc, short? varInRieng, string varKieuThuocvattu)
		{
			DmucLoaithuoc dmucLoaithuoc = new DmucLoaithuoc();
			dmucLoaithuoc.IdLoaithuoc = varIdLoaithuoc;
			dmucLoaithuoc.MaLoaithuoc = varMaLoaithuoc;
			dmucLoaithuoc.TenLoaithuoc = varTenLoaithuoc;
			dmucLoaithuoc.SttHthi = varSttHthi;
			dmucLoaithuoc.MotaThem = varMotaThem;
			dmucLoaithuoc.MaNhomthuoc = varMaNhomthuoc;
			dmucLoaithuoc.InRieng = varInRieng;
			dmucLoaithuoc.KieuThuocvattu = varKieuThuocvattu;
			dmucLoaithuoc.IsNew = false;
			if (HttpContext.Current != null)
			{
				dmucLoaithuoc.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucLoaithuoc.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x060007A6 RID: 1958 RVA: 0x0001AB1C File Offset: 0x00018D1C
		public static TableSchema.TableColumn IdLoaithuocColumn
		{
			get
			{
				return DmucLoaithuoc.Schema.Columns[0];
			}
		}

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x060007A7 RID: 1959 RVA: 0x0001AB40 File Offset: 0x00018D40
		public static TableSchema.TableColumn MaLoaithuocColumn
		{
			get
			{
				return DmucLoaithuoc.Schema.Columns[1];
			}
		}

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x060007A8 RID: 1960 RVA: 0x0001AB64 File Offset: 0x00018D64
		public static TableSchema.TableColumn TenLoaithuocColumn
		{
			get
			{
				return DmucLoaithuoc.Schema.Columns[2];
			}
		}

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x060007A9 RID: 1961 RVA: 0x0001AB88 File Offset: 0x00018D88
		public static TableSchema.TableColumn SttHthiColumn
		{
			get
			{
				return DmucLoaithuoc.Schema.Columns[3];
			}
		}

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x060007AA RID: 1962 RVA: 0x0001ABAC File Offset: 0x00018DAC
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return DmucLoaithuoc.Schema.Columns[4];
			}
		}

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x060007AB RID: 1963 RVA: 0x0001ABD0 File Offset: 0x00018DD0
		public static TableSchema.TableColumn MaNhomthuocColumn
		{
			get
			{
				return DmucLoaithuoc.Schema.Columns[5];
			}
		}

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x060007AC RID: 1964 RVA: 0x0001ABF4 File Offset: 0x00018DF4
		public static TableSchema.TableColumn InRiengColumn
		{
			get
			{
				return DmucLoaithuoc.Schema.Columns[6];
			}
		}

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x060007AD RID: 1965 RVA: 0x0001AC18 File Offset: 0x00018E18
		public static TableSchema.TableColumn KieuThuocvattuColumn
		{
			get
			{
				return DmucLoaithuoc.Schema.Columns[7];
			}
		}

		// Token: 0x060007AE RID: 1966 RVA: 0x0001AC3C File Offset: 0x00018E3C
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060007AF RID: 1967 RVA: 0x0001AC54 File Offset: 0x00018E54
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060007B0 RID: 1968 RVA: 0x0001AC6C File Offset: 0x00018E6C
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060007B1 RID: 1969 RVA: 0x0001AC74 File Offset: 0x00018E74
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060007B2 RID: 1970 RVA: 0x0001AC7D File Offset: 0x00018E7D
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060007B3 RID: 1971 RVA: 0x0001AC86 File Offset: 0x00018E86
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060007B4 RID: 1972 RVA: 0x0001AC90 File Offset: 0x00018E90
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060007B5 RID: 1973 RVA: 0x0001ACA8 File Offset: 0x00018EA8
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060007B6 RID: 1974 RVA: 0x0001ACC0 File Offset: 0x00018EC0
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060007B7 RID: 1975 RVA: 0x0001ACD8 File Offset: 0x00018ED8
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060007B8 RID: 1976 RVA: 0x0001ACF0 File Offset: 0x00018EF0
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060007B9 RID: 1977 RVA: 0x0001AD08 File Offset: 0x00018F08
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060007BA RID: 1978 RVA: 0x0001AD1F File Offset: 0x00018F1F
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060007BB RID: 1979 RVA: 0x0001AD27 File Offset: 0x00018F27
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060007BC RID: 1980 RVA: 0x0001AD2F File Offset: 0x00018F2F
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060007BD RID: 1981 RVA: 0x0001AD38 File Offset: 0x00018F38
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060007BE RID: 1982 RVA: 0x0001AD50 File Offset: 0x00018F50
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060007BF RID: 1983 RVA: 0x0001AD68 File Offset: 0x00018F68
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060007C0 RID: 1984 RVA: 0x0001AD80 File Offset: 0x00018F80
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060007C1 RID: 1985 RVA: 0x0001AD97 File Offset: 0x00018F97
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060007C2 RID: 1986 RVA: 0x0001ADA4 File Offset: 0x00018FA4
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060007C3 RID: 1987 RVA: 0x0001ADBC File Offset: 0x00018FBC
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060007C4 RID: 1988 RVA: 0x0001ADD4 File Offset: 0x00018FD4
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060007C5 RID: 1989 RVA: 0x0001ADEC File Offset: 0x00018FEC
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060007C6 RID: 1990 RVA: 0x0001AE04 File Offset: 0x00019004
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060007C7 RID: 1991 RVA: 0x0001AE1C File Offset: 0x0001901C
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060007C8 RID: 1992 RVA: 0x0001AE28 File Offset: 0x00019028
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060007C9 RID: 1993 RVA: 0x0001AE3F File Offset: 0x0001903F
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060007CA RID: 1994 RVA: 0x0001AE48 File Offset: 0x00019048
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060007CB RID: 1995 RVA: 0x0001AE54 File Offset: 0x00019054
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060007CC RID: 1996 RVA: 0x0001AE6B File Offset: 0x0001906B
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060007CD RID: 1997 RVA: 0x0001AE73 File Offset: 0x00019073
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060007CE RID: 1998 RVA: 0x0001AE7B File Offset: 0x0001907B
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060007CF RID: 1999 RVA: 0x0001AE84 File Offset: 0x00019084
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060007D0 RID: 2000 RVA: 0x0001AE9B File Offset: 0x0001909B
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x060007D1 RID: 2001 RVA: 0x0001AEA4 File Offset: 0x000190A4
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060007D2 RID: 2002 RVA: 0x0001AEBB File Offset: 0x000190BB
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x060007D3 RID: 2003 RVA: 0x0001AEC4 File Offset: 0x000190C4
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060007D4 RID: 2004 RVA: 0x0001AEDC File Offset: 0x000190DC
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060007D5 RID: 2005 RVA: 0x0001AEF4 File Offset: 0x000190F4
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000050 RID: 80
		public struct Columns
		{
			// Token: 0x040001B3 RID: 435
			public static string IdLoaithuoc = "id_loaithuoc";

			// Token: 0x040001B4 RID: 436
			public static string MaLoaithuoc = "ma_loaithuoc";

			// Token: 0x040001B5 RID: 437
			public static string TenLoaithuoc = "ten_loaithuoc";

			// Token: 0x040001B6 RID: 438
			public static string SttHthi = "stt_hthi";

			// Token: 0x040001B7 RID: 439
			public static string MotaThem = "mota_them";

			// Token: 0x040001B8 RID: 440
			public static string MaNhomthuoc = "ma_nhomthuoc";

			// Token: 0x040001B9 RID: 441
			public static string InRieng = "in_rieng";

			// Token: 0x040001BA RID: 442
			public static string KieuThuocvattu = "kieu_thuocvattu";
		}
	}
}
