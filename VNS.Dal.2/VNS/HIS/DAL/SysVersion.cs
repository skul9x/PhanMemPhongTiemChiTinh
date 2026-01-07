using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000234 RID: 564
	[Serializable]
	public class SysVersion : ActiveRecord<SysVersion>, IActiveRecord, IRecordBase
	{
		// Token: 0x06004666 RID: 18022 RVA: 0x0011D388 File Offset: 0x0011B588
		public SysVersion()
		{
			SysVersion.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06004667 RID: 18023 RVA: 0x0011D3A7 File Offset: 0x0011B5A7
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06004668 RID: 18024 RVA: 0x0011D3B4 File Offset: 0x0011B5B4
		public SysVersion(bool useDatabaseDefaults)
		{
			SysVersion.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06004669 RID: 18025 RVA: 0x0011D3E6 File Offset: 0x0011B5E6
		public SysVersion(object keyID)
		{
			SysVersion.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x0600466A RID: 18026 RVA: 0x0011D406 File Offset: 0x0011B606
		public SysVersion(string columnName, object columnValue)
		{
			SysVersion.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x0600466B RID: 18027 RVA: 0x0011D427 File Offset: 0x0011B627
		protected static void SetSQLProps()
		{
			SysVersion.GetTableSchema();
		}

		// Token: 0x0600466C RID: 18028 RVA: 0x0011D430 File Offset: 0x0011B630
		public static Query CreateQuery()
		{
			return new Query(SysVersion.Schema);
		}

		// Token: 0x17001806 RID: 6150
		// (get) Token: 0x0600466D RID: 18029 RVA: 0x0011D44C File Offset: 0x0011B64C
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<SysVersion>.BaseSchema == null)
				{
					SysVersion.SetSQLProps();
				}
				return RecordBase<SysVersion>.BaseSchema;
			}
		}

		// Token: 0x0600466E RID: 18030 RVA: 0x0011D478 File Offset: 0x0011B678
		private static void GetTableSchema()
		{
			if (!RecordBase<SysVersion>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("Sys_Version", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "PK_intID";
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
				tableColumn2.ColumnName = "sFileName";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 50;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "sRarFileName";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 50;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = true;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "objData";
				tableColumn4.DataType = DbType.Binary;
				tableColumn4.MaxLength = int.MaxValue;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "sVersion";
				tableColumn5.DataType = DbType.String;
				tableColumn5.MaxLength = 30;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = true;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "intRar";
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
				tableColumn7.ColumnName = "intPatch";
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
				tableColumn8.ColumnName = "tUpdatedDate";
				tableColumn8.DataType = DbType.DateTime;
				tableColumn8.MaxLength = 0;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = true;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "dblCapacity";
				tableColumn9.DataType = DbType.Int32;
				tableColumn9.MaxLength = 0;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "sDesc";
				tableColumn10.DataType = DbType.String;
				tableColumn10.MaxLength = 255;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "isUpdate";
				tableColumn11.DataType = DbType.Byte;
				tableColumn11.MaxLength = 0;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "((0))";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "sFolder";
				tableColumn12.DataType = DbType.String;
				tableColumn12.MaxLength = 255;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = true;
				tableColumn12.IsPrimaryKey = false;
				tableColumn12.IsForeignKey = false;
				tableColumn12.IsReadOnly = false;
				tableColumn12.DefaultSetting = "";
				tableColumn12.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn12);
				TableSchema.TableColumn tableColumn13 = new TableSchema.TableColumn(table);
				tableColumn13.ColumnName = "bytConfirmed";
				tableColumn13.DataType = DbType.Byte;
				tableColumn13.MaxLength = 0;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = true;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				tableColumn13.DefaultSetting = "";
				tableColumn13.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "tick";
				tableColumn14.DataType = DbType.Int64;
				tableColumn14.MaxLength = 0;
				tableColumn14.AutoIncrement = false;
				tableColumn14.IsNullable = true;
				tableColumn14.IsPrimaryKey = false;
				tableColumn14.IsForeignKey = false;
				tableColumn14.IsReadOnly = false;
				tableColumn14.DefaultSetting = "";
				tableColumn14.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn14);
				RecordBase<SysVersion>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("Sys_Version", table);
			}
		}

		// Token: 0x17001807 RID: 6151
		// (get) Token: 0x0600466F RID: 18031 RVA: 0x0011DBA4 File Offset: 0x0011BDA4
		// (set) Token: 0x06004670 RID: 18032 RVA: 0x0011DBC1 File Offset: 0x0011BDC1
		[XmlAttribute("PkIntID")]
		[Bindable(true)]
		public int PkIntID
		{
			get
			{
				return base.GetColumnValue<int>(SysVersion.Columns.PkIntID);
			}
			set
			{
				base.SetColumnValue(SysVersion.Columns.PkIntID, value);
			}
		}

		// Token: 0x17001808 RID: 6152
		// (get) Token: 0x06004671 RID: 18033 RVA: 0x0011DBD8 File Offset: 0x0011BDD8
		// (set) Token: 0x06004672 RID: 18034 RVA: 0x0011DBF5 File Offset: 0x0011BDF5
		[XmlAttribute("SFileName")]
		[Bindable(true)]
		public string SFileName
		{
			get
			{
				return base.GetColumnValue<string>(SysVersion.Columns.SFileName);
			}
			set
			{
				base.SetColumnValue(SysVersion.Columns.SFileName, value);
			}
		}

		// Token: 0x17001809 RID: 6153
		// (get) Token: 0x06004673 RID: 18035 RVA: 0x0011DC08 File Offset: 0x0011BE08
		// (set) Token: 0x06004674 RID: 18036 RVA: 0x0011DC25 File Offset: 0x0011BE25
		[Bindable(true)]
		[XmlAttribute("SRarFileName")]
		public string SRarFileName
		{
			get
			{
				return base.GetColumnValue<string>(SysVersion.Columns.SRarFileName);
			}
			set
			{
				base.SetColumnValue(SysVersion.Columns.SRarFileName, value);
			}
		}

		// Token: 0x1700180A RID: 6154
		// (get) Token: 0x06004675 RID: 18037 RVA: 0x0011DC38 File Offset: 0x0011BE38
		// (set) Token: 0x06004676 RID: 18038 RVA: 0x0011DC55 File Offset: 0x0011BE55
		[Bindable(true)]
		[XmlAttribute("ObjData")]
		public byte[] ObjData
		{
			get
			{
				return base.GetColumnValue<byte[]>(SysVersion.Columns.ObjData);
			}
			set
			{
				base.SetColumnValue(SysVersion.Columns.ObjData, value);
			}
		}

		// Token: 0x1700180B RID: 6155
		// (get) Token: 0x06004677 RID: 18039 RVA: 0x0011DC68 File Offset: 0x0011BE68
		// (set) Token: 0x06004678 RID: 18040 RVA: 0x0011DC85 File Offset: 0x0011BE85
		[Bindable(true)]
		[XmlAttribute("SVersion")]
		public string SVersion
		{
			get
			{
				return base.GetColumnValue<string>(SysVersion.Columns.SVersion);
			}
			set
			{
				base.SetColumnValue(SysVersion.Columns.SVersion, value);
			}
		}

		// Token: 0x1700180C RID: 6156
		// (get) Token: 0x06004679 RID: 18041 RVA: 0x0011DC98 File Offset: 0x0011BE98
		// (set) Token: 0x0600467A RID: 18042 RVA: 0x0011DCB5 File Offset: 0x0011BEB5
		[Bindable(true)]
		[XmlAttribute("IntRar")]
		public short? IntRar
		{
			get
			{
				return base.GetColumnValue<short?>(SysVersion.Columns.IntRar);
			}
			set
			{
				base.SetColumnValue(SysVersion.Columns.IntRar, value);
			}
		}

		// Token: 0x1700180D RID: 6157
		// (get) Token: 0x0600467B RID: 18043 RVA: 0x0011DCCC File Offset: 0x0011BECC
		// (set) Token: 0x0600467C RID: 18044 RVA: 0x0011DCE9 File Offset: 0x0011BEE9
		[Bindable(true)]
		[XmlAttribute("IntPatch")]
		public short? IntPatch
		{
			get
			{
				return base.GetColumnValue<short?>(SysVersion.Columns.IntPatch);
			}
			set
			{
				base.SetColumnValue(SysVersion.Columns.IntPatch, value);
			}
		}

		// Token: 0x1700180E RID: 6158
		// (get) Token: 0x0600467D RID: 18045 RVA: 0x0011DD00 File Offset: 0x0011BF00
		// (set) Token: 0x0600467E RID: 18046 RVA: 0x0011DD1D File Offset: 0x0011BF1D
		[XmlAttribute("TUpdatedDate")]
		[Bindable(true)]
		public DateTime? TUpdatedDate
		{
			get
			{
				return base.GetColumnValue<DateTime?>(SysVersion.Columns.TUpdatedDate);
			}
			set
			{
				base.SetColumnValue(SysVersion.Columns.TUpdatedDate, value);
			}
		}

		// Token: 0x1700180F RID: 6159
		// (get) Token: 0x0600467F RID: 18047 RVA: 0x0011DD34 File Offset: 0x0011BF34
		// (set) Token: 0x06004680 RID: 18048 RVA: 0x0011DD51 File Offset: 0x0011BF51
		[Bindable(true)]
		[XmlAttribute("DblCapacity")]
		public int? DblCapacity
		{
			get
			{
				return base.GetColumnValue<int?>(SysVersion.Columns.DblCapacity);
			}
			set
			{
				base.SetColumnValue(SysVersion.Columns.DblCapacity, value);
			}
		}

		// Token: 0x17001810 RID: 6160
		// (get) Token: 0x06004681 RID: 18049 RVA: 0x0011DD68 File Offset: 0x0011BF68
		// (set) Token: 0x06004682 RID: 18050 RVA: 0x0011DD85 File Offset: 0x0011BF85
		[XmlAttribute("SDesc")]
		[Bindable(true)]
		public string SDesc
		{
			get
			{
				return base.GetColumnValue<string>(SysVersion.Columns.SDesc);
			}
			set
			{
				base.SetColumnValue(SysVersion.Columns.SDesc, value);
			}
		}

		// Token: 0x17001811 RID: 6161
		// (get) Token: 0x06004683 RID: 18051 RVA: 0x0011DD98 File Offset: 0x0011BF98
		// (set) Token: 0x06004684 RID: 18052 RVA: 0x0011DDB5 File Offset: 0x0011BFB5
		[XmlAttribute("IsUpdate")]
		[Bindable(true)]
		public byte? IsUpdate
		{
			get
			{
				return base.GetColumnValue<byte?>(SysVersion.Columns.IsUpdate);
			}
			set
			{
				base.SetColumnValue(SysVersion.Columns.IsUpdate, value);
			}
		}

		// Token: 0x17001812 RID: 6162
		// (get) Token: 0x06004685 RID: 18053 RVA: 0x0011DDCC File Offset: 0x0011BFCC
		// (set) Token: 0x06004686 RID: 18054 RVA: 0x0011DDE9 File Offset: 0x0011BFE9
		[Bindable(true)]
		[XmlAttribute("SFolder")]
		public string SFolder
		{
			get
			{
				return base.GetColumnValue<string>(SysVersion.Columns.SFolder);
			}
			set
			{
				base.SetColumnValue(SysVersion.Columns.SFolder, value);
			}
		}

		// Token: 0x17001813 RID: 6163
		// (get) Token: 0x06004687 RID: 18055 RVA: 0x0011DDFC File Offset: 0x0011BFFC
		// (set) Token: 0x06004688 RID: 18056 RVA: 0x0011DE19 File Offset: 0x0011C019
		[XmlAttribute("BytConfirmed")]
		[Bindable(true)]
		public byte? BytConfirmed
		{
			get
			{
				return base.GetColumnValue<byte?>(SysVersion.Columns.BytConfirmed);
			}
			set
			{
				base.SetColumnValue(SysVersion.Columns.BytConfirmed, value);
			}
		}

		// Token: 0x17001814 RID: 6164
		// (get) Token: 0x06004689 RID: 18057 RVA: 0x0011DE30 File Offset: 0x0011C030
		// (set) Token: 0x0600468A RID: 18058 RVA: 0x0011DE4D File Offset: 0x0011C04D
		[Bindable(true)]
		[XmlAttribute("Tick")]
		public long? Tick
		{
			get
			{
				return base.GetColumnValue<long?>(SysVersion.Columns.Tick);
			}
			set
			{
				base.SetColumnValue(SysVersion.Columns.Tick, value);
			}
		}

		// Token: 0x0600468B RID: 18059 RVA: 0x0011DE64 File Offset: 0x0011C064
		public static void Insert(string varSFileName, string varSRarFileName, byte[] varObjData, string varSVersion, short? varIntRar, short? varIntPatch, DateTime? varTUpdatedDate, int? varDblCapacity, string varSDesc, byte? varIsUpdate, string varSFolder, byte? varBytConfirmed, long? varTick)
		{
			SysVersion sysVersion = new SysVersion();
			sysVersion.SFileName = varSFileName;
			sysVersion.SRarFileName = varSRarFileName;
			sysVersion.ObjData = varObjData;
			sysVersion.SVersion = varSVersion;
			sysVersion.IntRar = varIntRar;
			sysVersion.IntPatch = varIntPatch;
			sysVersion.TUpdatedDate = varTUpdatedDate;
			sysVersion.DblCapacity = varDblCapacity;
			sysVersion.SDesc = varSDesc;
			sysVersion.IsUpdate = varIsUpdate;
			sysVersion.SFolder = varSFolder;
			sysVersion.BytConfirmed = varBytConfirmed;
			sysVersion.Tick = varTick;
			if (HttpContext.Current != null)
			{
				sysVersion.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				sysVersion.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x0600468C RID: 18060 RVA: 0x0011DF28 File Offset: 0x0011C128
		public static void Update(int varPkIntID, string varSFileName, string varSRarFileName, byte[] varObjData, string varSVersion, short? varIntRar, short? varIntPatch, DateTime? varTUpdatedDate, int? varDblCapacity, string varSDesc, byte? varIsUpdate, string varSFolder, byte? varBytConfirmed, long? varTick)
		{
			SysVersion sysVersion = new SysVersion();
			sysVersion.PkIntID = varPkIntID;
			sysVersion.SFileName = varSFileName;
			sysVersion.SRarFileName = varSRarFileName;
			sysVersion.ObjData = varObjData;
			sysVersion.SVersion = varSVersion;
			sysVersion.IntRar = varIntRar;
			sysVersion.IntPatch = varIntPatch;
			sysVersion.TUpdatedDate = varTUpdatedDate;
			sysVersion.DblCapacity = varDblCapacity;
			sysVersion.SDesc = varSDesc;
			sysVersion.IsUpdate = varIsUpdate;
			sysVersion.SFolder = varSFolder;
			sysVersion.BytConfirmed = varBytConfirmed;
			sysVersion.Tick = varTick;
			sysVersion.IsNew = false;
			if (HttpContext.Current != null)
			{
				sysVersion.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				sysVersion.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17001815 RID: 6165
		// (get) Token: 0x0600468D RID: 18061 RVA: 0x0011E000 File Offset: 0x0011C200
		public static TableSchema.TableColumn PkIntIDColumn
		{
			get
			{
				return SysVersion.Schema.Columns[0];
			}
		}

		// Token: 0x17001816 RID: 6166
		// (get) Token: 0x0600468E RID: 18062 RVA: 0x0011E024 File Offset: 0x0011C224
		public static TableSchema.TableColumn SFileNameColumn
		{
			get
			{
				return SysVersion.Schema.Columns[1];
			}
		}

		// Token: 0x17001817 RID: 6167
		// (get) Token: 0x0600468F RID: 18063 RVA: 0x0011E048 File Offset: 0x0011C248
		public static TableSchema.TableColumn SRarFileNameColumn
		{
			get
			{
				return SysVersion.Schema.Columns[2];
			}
		}

		// Token: 0x17001818 RID: 6168
		// (get) Token: 0x06004690 RID: 18064 RVA: 0x0011E06C File Offset: 0x0011C26C
		public static TableSchema.TableColumn ObjDataColumn
		{
			get
			{
				return SysVersion.Schema.Columns[3];
			}
		}

		// Token: 0x17001819 RID: 6169
		// (get) Token: 0x06004691 RID: 18065 RVA: 0x0011E090 File Offset: 0x0011C290
		public static TableSchema.TableColumn SVersionColumn
		{
			get
			{
				return SysVersion.Schema.Columns[4];
			}
		}

		// Token: 0x1700181A RID: 6170
		// (get) Token: 0x06004692 RID: 18066 RVA: 0x0011E0B4 File Offset: 0x0011C2B4
		public static TableSchema.TableColumn IntRarColumn
		{
			get
			{
				return SysVersion.Schema.Columns[5];
			}
		}

		// Token: 0x1700181B RID: 6171
		// (get) Token: 0x06004693 RID: 18067 RVA: 0x0011E0D8 File Offset: 0x0011C2D8
		public static TableSchema.TableColumn IntPatchColumn
		{
			get
			{
				return SysVersion.Schema.Columns[6];
			}
		}

		// Token: 0x1700181C RID: 6172
		// (get) Token: 0x06004694 RID: 18068 RVA: 0x0011E0FC File Offset: 0x0011C2FC
		public static TableSchema.TableColumn TUpdatedDateColumn
		{
			get
			{
				return SysVersion.Schema.Columns[7];
			}
		}

		// Token: 0x1700181D RID: 6173
		// (get) Token: 0x06004695 RID: 18069 RVA: 0x0011E120 File Offset: 0x0011C320
		public static TableSchema.TableColumn DblCapacityColumn
		{
			get
			{
				return SysVersion.Schema.Columns[8];
			}
		}

		// Token: 0x1700181E RID: 6174
		// (get) Token: 0x06004696 RID: 18070 RVA: 0x0011E144 File Offset: 0x0011C344
		public static TableSchema.TableColumn SDescColumn
		{
			get
			{
				return SysVersion.Schema.Columns[9];
			}
		}

		// Token: 0x1700181F RID: 6175
		// (get) Token: 0x06004697 RID: 18071 RVA: 0x0011E168 File Offset: 0x0011C368
		public static TableSchema.TableColumn IsUpdateColumn
		{
			get
			{
				return SysVersion.Schema.Columns[10];
			}
		}

		// Token: 0x17001820 RID: 6176
		// (get) Token: 0x06004698 RID: 18072 RVA: 0x0011E18C File Offset: 0x0011C38C
		public static TableSchema.TableColumn SFolderColumn
		{
			get
			{
				return SysVersion.Schema.Columns[11];
			}
		}

		// Token: 0x17001821 RID: 6177
		// (get) Token: 0x06004699 RID: 18073 RVA: 0x0011E1B0 File Offset: 0x0011C3B0
		public static TableSchema.TableColumn BytConfirmedColumn
		{
			get
			{
				return SysVersion.Schema.Columns[12];
			}
		}

		// Token: 0x17001822 RID: 6178
		// (get) Token: 0x0600469A RID: 18074 RVA: 0x0011E1D4 File Offset: 0x0011C3D4
		public static TableSchema.TableColumn TickColumn
		{
			get
			{
				return SysVersion.Schema.Columns[13];
			}
		}

		// Token: 0x0600469B RID: 18075 RVA: 0x0011E1F8 File Offset: 0x0011C3F8
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x0600469C RID: 18076 RVA: 0x0011E210 File Offset: 0x0011C410
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x0600469D RID: 18077 RVA: 0x0011E228 File Offset: 0x0011C428
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x0600469E RID: 18078 RVA: 0x0011E230 File Offset: 0x0011C430
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600469F RID: 18079 RVA: 0x0011E239 File Offset: 0x0011C439
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060046A0 RID: 18080 RVA: 0x0011E242 File Offset: 0x0011C442
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060046A1 RID: 18081 RVA: 0x0011E24C File Offset: 0x0011C44C
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060046A2 RID: 18082 RVA: 0x0011E264 File Offset: 0x0011C464
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060046A3 RID: 18083 RVA: 0x0011E27C File Offset: 0x0011C47C
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060046A4 RID: 18084 RVA: 0x0011E294 File Offset: 0x0011C494
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060046A5 RID: 18085 RVA: 0x0011E2AC File Offset: 0x0011C4AC
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060046A6 RID: 18086 RVA: 0x0011E2C4 File Offset: 0x0011C4C4
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060046A7 RID: 18087 RVA: 0x0011E2DB File Offset: 0x0011C4DB
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060046A8 RID: 18088 RVA: 0x0011E2E3 File Offset: 0x0011C4E3
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060046A9 RID: 18089 RVA: 0x0011E2EB File Offset: 0x0011C4EB
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060046AA RID: 18090 RVA: 0x0011E2F4 File Offset: 0x0011C4F4
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060046AB RID: 18091 RVA: 0x0011E30C File Offset: 0x0011C50C
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060046AC RID: 18092 RVA: 0x0011E324 File Offset: 0x0011C524
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060046AD RID: 18093 RVA: 0x0011E33C File Offset: 0x0011C53C
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060046AE RID: 18094 RVA: 0x0011E353 File Offset: 0x0011C553
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060046AF RID: 18095 RVA: 0x0011E360 File Offset: 0x0011C560
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060046B0 RID: 18096 RVA: 0x0011E378 File Offset: 0x0011C578
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060046B1 RID: 18097 RVA: 0x0011E390 File Offset: 0x0011C590
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060046B2 RID: 18098 RVA: 0x0011E3A8 File Offset: 0x0011C5A8
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060046B3 RID: 18099 RVA: 0x0011E3C0 File Offset: 0x0011C5C0
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060046B4 RID: 18100 RVA: 0x0011E3D8 File Offset: 0x0011C5D8
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060046B5 RID: 18101 RVA: 0x0011E3E4 File Offset: 0x0011C5E4
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060046B6 RID: 18102 RVA: 0x0011E3FB File Offset: 0x0011C5FB
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060046B7 RID: 18103 RVA: 0x0011E404 File Offset: 0x0011C604
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060046B8 RID: 18104 RVA: 0x0011E410 File Offset: 0x0011C610
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060046B9 RID: 18105 RVA: 0x0011E427 File Offset: 0x0011C627
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060046BA RID: 18106 RVA: 0x0011E42F File Offset: 0x0011C62F
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060046BB RID: 18107 RVA: 0x0011E437 File Offset: 0x0011C637
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060046BC RID: 18108 RVA: 0x0011E440 File Offset: 0x0011C640
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060046BD RID: 18109 RVA: 0x0011E457 File Offset: 0x0011C657
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x060046BE RID: 18110 RVA: 0x0011E460 File Offset: 0x0011C660
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060046BF RID: 18111 RVA: 0x0011E477 File Offset: 0x0011C677
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x060046C0 RID: 18112 RVA: 0x0011E480 File Offset: 0x0011C680
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060046C1 RID: 18113 RVA: 0x0011E498 File Offset: 0x0011C698
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060046C2 RID: 18114 RVA: 0x0011E4B0 File Offset: 0x0011C6B0
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000235 RID: 565
		public struct Columns
		{
			// Token: 0x04000D0A RID: 3338
			public static string PkIntID = "PK_intID";

			// Token: 0x04000D0B RID: 3339
			public static string SFileName = "sFileName";

			// Token: 0x04000D0C RID: 3340
			public static string SRarFileName = "sRarFileName";

			// Token: 0x04000D0D RID: 3341
			public static string ObjData = "objData";

			// Token: 0x04000D0E RID: 3342
			public static string SVersion = "sVersion";

			// Token: 0x04000D0F RID: 3343
			public static string IntRar = "intRar";

			// Token: 0x04000D10 RID: 3344
			public static string IntPatch = "intPatch";

			// Token: 0x04000D11 RID: 3345
			public static string TUpdatedDate = "tUpdatedDate";

			// Token: 0x04000D12 RID: 3346
			public static string DblCapacity = "dblCapacity";

			// Token: 0x04000D13 RID: 3347
			public static string SDesc = "sDesc";

			// Token: 0x04000D14 RID: 3348
			public static string IsUpdate = "isUpdate";

			// Token: 0x04000D15 RID: 3349
			public static string SFolder = "sFolder";

			// Token: 0x04000D16 RID: 3350
			public static string BytConfirmed = "bytConfirmed";

			// Token: 0x04000D17 RID: 3351
			public static string Tick = "tick";
		}
	}
}
