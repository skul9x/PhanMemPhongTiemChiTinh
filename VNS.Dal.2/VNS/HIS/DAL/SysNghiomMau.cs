using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000204 RID: 516
	[Serializable]
	public class SysNghiomMau : ActiveRecord<SysNghiomMau>, IActiveRecord, IRecordBase
	{
		// Token: 0x06004257 RID: 16983 RVA: 0x00111C4C File Offset: 0x0010FE4C
		public SysNghiomMau()
		{
			SysNghiomMau.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06004258 RID: 16984 RVA: 0x00111C6B File Offset: 0x0010FE6B
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06004259 RID: 16985 RVA: 0x00111C78 File Offset: 0x0010FE78
		public SysNghiomMau(bool useDatabaseDefaults)
		{
			SysNghiomMau.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x0600425A RID: 16986 RVA: 0x00111CAA File Offset: 0x0010FEAA
		public SysNghiomMau(object keyID)
		{
			SysNghiomMau.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x0600425B RID: 16987 RVA: 0x00111CCA File Offset: 0x0010FECA
		public SysNghiomMau(string columnName, object columnValue)
		{
			SysNghiomMau.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x0600425C RID: 16988 RVA: 0x00111CEB File Offset: 0x0010FEEB
		protected static void SetSQLProps()
		{
			SysNghiomMau.GetTableSchema();
		}

		// Token: 0x0600425D RID: 16989 RVA: 0x00111CF4 File Offset: 0x0010FEF4
		public static Query CreateQuery()
		{
			return new Query(SysNghiomMau.Schema);
		}

		// Token: 0x17001734 RID: 5940
		// (get) Token: 0x0600425E RID: 16990 RVA: 0x00111D10 File Offset: 0x0010FF10
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<SysNghiomMau>.BaseSchema == null)
				{
					SysNghiomMau.SetSQLProps();
				}
				return RecordBase<SysNghiomMau>.BaseSchema;
			}
		}

		// Token: 0x0600425F RID: 16991 RVA: 0x00111D3C File Offset: 0x0010FF3C
		private static void GetTableSchema()
		{
			if (!RecordBase<SysNghiomMau>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("sys_nghiom_mau", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id";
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
				tableColumn2.ColumnName = "mau_nghiom";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 15;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = true;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "ki_hieu";
				tableColumn3.DataType = DbType.String;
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
				tableColumn4.ColumnName = "ma_quyen";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 15;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = true;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "serie_hientai";
				tableColumn5.DataType = DbType.String;
				tableColumn5.MaxLength = 10;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = true;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "ma_coso";
				tableColumn6.DataType = DbType.String;
				tableColumn6.MaxLength = 10;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = true;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "khoa_lai";
				tableColumn7.DataType = DbType.Boolean;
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
				tableColumn8.ColumnName = "id_mau";
				tableColumn8.DataType = DbType.Int64;
				tableColumn8.MaxLength = 0;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = true;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "((0))";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				RecordBase<SysNghiomMau>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("sys_nghiom_mau", table);
			}
		}

		// Token: 0x17001735 RID: 5941
		// (get) Token: 0x06004260 RID: 16992 RVA: 0x00112174 File Offset: 0x00110374
		// (set) Token: 0x06004261 RID: 16993 RVA: 0x00112191 File Offset: 0x00110391
		[Bindable(true)]
		[XmlAttribute("Id")]
		public int Id
		{
			get
			{
				return base.GetColumnValue<int>(SysNghiomMau.Columns.Id);
			}
			set
			{
				base.SetColumnValue(SysNghiomMau.Columns.Id, value);
			}
		}

		// Token: 0x17001736 RID: 5942
		// (get) Token: 0x06004262 RID: 16994 RVA: 0x001121A8 File Offset: 0x001103A8
		// (set) Token: 0x06004263 RID: 16995 RVA: 0x001121C5 File Offset: 0x001103C5
		[XmlAttribute("MauNghiom")]
		[Bindable(true)]
		public string MauNghiom
		{
			get
			{
				return base.GetColumnValue<string>(SysNghiomMau.Columns.MauNghiom);
			}
			set
			{
				base.SetColumnValue(SysNghiomMau.Columns.MauNghiom, value);
			}
		}

		// Token: 0x17001737 RID: 5943
		// (get) Token: 0x06004264 RID: 16996 RVA: 0x001121D8 File Offset: 0x001103D8
		// (set) Token: 0x06004265 RID: 16997 RVA: 0x001121F5 File Offset: 0x001103F5
		[Bindable(true)]
		[XmlAttribute("KiHieu")]
		public string KiHieu
		{
			get
			{
				return base.GetColumnValue<string>(SysNghiomMau.Columns.KiHieu);
			}
			set
			{
				base.SetColumnValue(SysNghiomMau.Columns.KiHieu, value);
			}
		}

		// Token: 0x17001738 RID: 5944
		// (get) Token: 0x06004266 RID: 16998 RVA: 0x00112208 File Offset: 0x00110408
		// (set) Token: 0x06004267 RID: 16999 RVA: 0x00112225 File Offset: 0x00110425
		[Bindable(true)]
		[XmlAttribute("MaQuyen")]
		public string MaQuyen
		{
			get
			{
				return base.GetColumnValue<string>(SysNghiomMau.Columns.MaQuyen);
			}
			set
			{
				base.SetColumnValue(SysNghiomMau.Columns.MaQuyen, value);
			}
		}

		// Token: 0x17001739 RID: 5945
		// (get) Token: 0x06004268 RID: 17000 RVA: 0x00112238 File Offset: 0x00110438
		// (set) Token: 0x06004269 RID: 17001 RVA: 0x00112255 File Offset: 0x00110455
		[Bindable(true)]
		[XmlAttribute("SerieHientai")]
		public string SerieHientai
		{
			get
			{
				return base.GetColumnValue<string>(SysNghiomMau.Columns.SerieHientai);
			}
			set
			{
				base.SetColumnValue(SysNghiomMau.Columns.SerieHientai, value);
			}
		}

		// Token: 0x1700173A RID: 5946
		// (get) Token: 0x0600426A RID: 17002 RVA: 0x00112268 File Offset: 0x00110468
		// (set) Token: 0x0600426B RID: 17003 RVA: 0x00112285 File Offset: 0x00110485
		[XmlAttribute("MaCoso")]
		[Bindable(true)]
		public string MaCoso
		{
			get
			{
				return base.GetColumnValue<string>(SysNghiomMau.Columns.MaCoso);
			}
			set
			{
				base.SetColumnValue(SysNghiomMau.Columns.MaCoso, value);
			}
		}

		// Token: 0x1700173B RID: 5947
		// (get) Token: 0x0600426C RID: 17004 RVA: 0x00112298 File Offset: 0x00110498
		// (set) Token: 0x0600426D RID: 17005 RVA: 0x001122B5 File Offset: 0x001104B5
		[Bindable(true)]
		[XmlAttribute("KhoaLai")]
		public bool? KhoaLai
		{
			get
			{
				return base.GetColumnValue<bool?>(SysNghiomMau.Columns.KhoaLai);
			}
			set
			{
				base.SetColumnValue(SysNghiomMau.Columns.KhoaLai, value);
			}
		}

		// Token: 0x1700173C RID: 5948
		// (get) Token: 0x0600426E RID: 17006 RVA: 0x001122CC File Offset: 0x001104CC
		// (set) Token: 0x0600426F RID: 17007 RVA: 0x001122E9 File Offset: 0x001104E9
		[XmlAttribute("IdMau")]
		[Bindable(true)]
		public long? IdMau
		{
			get
			{
				return base.GetColumnValue<long?>(SysNghiomMau.Columns.IdMau);
			}
			set
			{
				base.SetColumnValue(SysNghiomMau.Columns.IdMau, value);
			}
		}

		// Token: 0x06004270 RID: 17008 RVA: 0x00112300 File Offset: 0x00110500
		public static void Insert(string varMauNghiom, string varKiHieu, string varMaQuyen, string varSerieHientai, string varMaCoso, bool? varKhoaLai, long? varIdMau)
		{
			SysNghiomMau sysNghiomMau = new SysNghiomMau();
			sysNghiomMau.MauNghiom = varMauNghiom;
			sysNghiomMau.KiHieu = varKiHieu;
			sysNghiomMau.MaQuyen = varMaQuyen;
			sysNghiomMau.SerieHientai = varSerieHientai;
			sysNghiomMau.MaCoso = varMaCoso;
			sysNghiomMau.KhoaLai = varKhoaLai;
			sysNghiomMau.IdMau = varIdMau;
			if (HttpContext.Current != null)
			{
				sysNghiomMau.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				sysNghiomMau.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06004271 RID: 17009 RVA: 0x00112390 File Offset: 0x00110590
		public static void Update(int varId, string varMauNghiom, string varKiHieu, string varMaQuyen, string varSerieHientai, string varMaCoso, bool? varKhoaLai, long? varIdMau)
		{
			SysNghiomMau sysNghiomMau = new SysNghiomMau();
			sysNghiomMau.Id = varId;
			sysNghiomMau.MauNghiom = varMauNghiom;
			sysNghiomMau.KiHieu = varKiHieu;
			sysNghiomMau.MaQuyen = varMaQuyen;
			sysNghiomMau.SerieHientai = varSerieHientai;
			sysNghiomMau.MaCoso = varMaCoso;
			sysNghiomMau.KhoaLai = varKhoaLai;
			sysNghiomMau.IdMau = varIdMau;
			sysNghiomMau.IsNew = false;
			if (HttpContext.Current != null)
			{
				sysNghiomMau.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				sysNghiomMau.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x1700173D RID: 5949
		// (get) Token: 0x06004272 RID: 17010 RVA: 0x00112430 File Offset: 0x00110630
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return SysNghiomMau.Schema.Columns[0];
			}
		}

		// Token: 0x1700173E RID: 5950
		// (get) Token: 0x06004273 RID: 17011 RVA: 0x00112454 File Offset: 0x00110654
		public static TableSchema.TableColumn MauNghiomColumn
		{
			get
			{
				return SysNghiomMau.Schema.Columns[1];
			}
		}

		// Token: 0x1700173F RID: 5951
		// (get) Token: 0x06004274 RID: 17012 RVA: 0x00112478 File Offset: 0x00110678
		public static TableSchema.TableColumn KiHieuColumn
		{
			get
			{
				return SysNghiomMau.Schema.Columns[2];
			}
		}

		// Token: 0x17001740 RID: 5952
		// (get) Token: 0x06004275 RID: 17013 RVA: 0x0011249C File Offset: 0x0011069C
		public static TableSchema.TableColumn MaQuyenColumn
		{
			get
			{
				return SysNghiomMau.Schema.Columns[3];
			}
		}

		// Token: 0x17001741 RID: 5953
		// (get) Token: 0x06004276 RID: 17014 RVA: 0x001124C0 File Offset: 0x001106C0
		public static TableSchema.TableColumn SerieHientaiColumn
		{
			get
			{
				return SysNghiomMau.Schema.Columns[4];
			}
		}

		// Token: 0x17001742 RID: 5954
		// (get) Token: 0x06004277 RID: 17015 RVA: 0x001124E4 File Offset: 0x001106E4
		public static TableSchema.TableColumn MaCosoColumn
		{
			get
			{
				return SysNghiomMau.Schema.Columns[5];
			}
		}

		// Token: 0x17001743 RID: 5955
		// (get) Token: 0x06004278 RID: 17016 RVA: 0x00112508 File Offset: 0x00110708
		public static TableSchema.TableColumn KhoaLaiColumn
		{
			get
			{
				return SysNghiomMau.Schema.Columns[6];
			}
		}

		// Token: 0x17001744 RID: 5956
		// (get) Token: 0x06004279 RID: 17017 RVA: 0x0011252C File Offset: 0x0011072C
		public static TableSchema.TableColumn IdMauColumn
		{
			get
			{
				return SysNghiomMau.Schema.Columns[7];
			}
		}

		// Token: 0x0600427A RID: 17018 RVA: 0x00112550 File Offset: 0x00110750
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x0600427B RID: 17019 RVA: 0x00112568 File Offset: 0x00110768
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x0600427C RID: 17020 RVA: 0x00112580 File Offset: 0x00110780
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x0600427D RID: 17021 RVA: 0x00112588 File Offset: 0x00110788
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600427E RID: 17022 RVA: 0x00112591 File Offset: 0x00110791
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600427F RID: 17023 RVA: 0x0011259A File Offset: 0x0011079A
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06004280 RID: 17024 RVA: 0x001125A4 File Offset: 0x001107A4
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06004281 RID: 17025 RVA: 0x001125BC File Offset: 0x001107BC
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06004282 RID: 17026 RVA: 0x001125D4 File Offset: 0x001107D4
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06004283 RID: 17027 RVA: 0x001125EC File Offset: 0x001107EC
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06004284 RID: 17028 RVA: 0x00112604 File Offset: 0x00110804
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06004285 RID: 17029 RVA: 0x0011261C File Offset: 0x0011081C
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06004286 RID: 17030 RVA: 0x00112633 File Offset: 0x00110833
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06004287 RID: 17031 RVA: 0x0011263B File Offset: 0x0011083B
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06004288 RID: 17032 RVA: 0x00112643 File Offset: 0x00110843
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06004289 RID: 17033 RVA: 0x0011264C File Offset: 0x0011084C
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x0600428A RID: 17034 RVA: 0x00112664 File Offset: 0x00110864
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x0600428B RID: 17035 RVA: 0x0011267C File Offset: 0x0011087C
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x0600428C RID: 17036 RVA: 0x00112694 File Offset: 0x00110894
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x0600428D RID: 17037 RVA: 0x001126AB File Offset: 0x001108AB
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x0600428E RID: 17038 RVA: 0x001126B8 File Offset: 0x001108B8
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x0600428F RID: 17039 RVA: 0x001126D0 File Offset: 0x001108D0
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06004290 RID: 17040 RVA: 0x001126E8 File Offset: 0x001108E8
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06004291 RID: 17041 RVA: 0x00112700 File Offset: 0x00110900
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06004292 RID: 17042 RVA: 0x00112718 File Offset: 0x00110918
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06004293 RID: 17043 RVA: 0x00112730 File Offset: 0x00110930
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06004294 RID: 17044 RVA: 0x0011273C File Offset: 0x0011093C
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06004295 RID: 17045 RVA: 0x00112753 File Offset: 0x00110953
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06004296 RID: 17046 RVA: 0x0011275C File Offset: 0x0011095C
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06004297 RID: 17047 RVA: 0x00112768 File Offset: 0x00110968
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06004298 RID: 17048 RVA: 0x0011277F File Offset: 0x0011097F
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06004299 RID: 17049 RVA: 0x00112787 File Offset: 0x00110987
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x0600429A RID: 17050 RVA: 0x0011278F File Offset: 0x0011098F
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x0600429B RID: 17051 RVA: 0x00112798 File Offset: 0x00110998
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x0600429C RID: 17052 RVA: 0x001127AF File Offset: 0x001109AF
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x0600429D RID: 17053 RVA: 0x001127B8 File Offset: 0x001109B8
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x0600429E RID: 17054 RVA: 0x001127CF File Offset: 0x001109CF
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x0600429F RID: 17055 RVA: 0x001127D8 File Offset: 0x001109D8
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060042A0 RID: 17056 RVA: 0x001127F0 File Offset: 0x001109F0
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060042A1 RID: 17057 RVA: 0x00112808 File Offset: 0x00110A08
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000205 RID: 517
		public struct Columns
		{
			// Token: 0x04000C95 RID: 3221
			public static string Id = "id";

			// Token: 0x04000C96 RID: 3222
			public static string MauNghiom = "mau_nghiom";

			// Token: 0x04000C97 RID: 3223
			public static string KiHieu = "ki_hieu";

			// Token: 0x04000C98 RID: 3224
			public static string MaQuyen = "ma_quyen";

			// Token: 0x04000C99 RID: 3225
			public static string SerieHientai = "serie_hientai";

			// Token: 0x04000C9A RID: 3226
			public static string MaCoso = "ma_coso";

			// Token: 0x04000C9B RID: 3227
			public static string KhoaLai = "khoa_lai";

			// Token: 0x04000C9C RID: 3228
			public static string IdMau = "id_mau";
		}
	}
}
