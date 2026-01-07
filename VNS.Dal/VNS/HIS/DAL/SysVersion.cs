using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001A4 RID: 420
	[Serializable]
	public class SysVersion : ActiveRecord<SysVersion>, IActiveRecord, IRecordBase
	{
		// Token: 0x060031A0 RID: 12704 RVA: 0x000C3920 File Offset: 0x000C1B20
		public SysVersion()
		{
			SysVersion.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060031A1 RID: 12705 RVA: 0x000C393F File Offset: 0x000C1B3F
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060031A2 RID: 12706 RVA: 0x000C394C File Offset: 0x000C1B4C
		public SysVersion(bool useDatabaseDefaults)
		{
			SysVersion.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060031A3 RID: 12707 RVA: 0x000C397E File Offset: 0x000C1B7E
		public SysVersion(object keyID)
		{
			SysVersion.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060031A4 RID: 12708 RVA: 0x000C399E File Offset: 0x000C1B9E
		public SysVersion(string columnName, object columnValue)
		{
			SysVersion.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060031A5 RID: 12709 RVA: 0x000C39BF File Offset: 0x000C1BBF
		protected static void SetSQLProps()
		{
			SysVersion.GetTableSchema();
		}

		// Token: 0x060031A6 RID: 12710 RVA: 0x000C39C8 File Offset: 0x000C1BC8
		public static Query CreateQuery()
		{
			return new Query(SysVersion.Schema);
		}

		// Token: 0x17001018 RID: 4120
		// (get) Token: 0x060031A7 RID: 12711 RVA: 0x000C39E4 File Offset: 0x000C1BE4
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

		// Token: 0x060031A8 RID: 12712 RVA: 0x000C3A10 File Offset: 0x000C1C10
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

		// Token: 0x17001019 RID: 4121
		// (get) Token: 0x060031A9 RID: 12713 RVA: 0x000C413C File Offset: 0x000C233C
		// (set) Token: 0x060031AA RID: 12714 RVA: 0x000C4159 File Offset: 0x000C2359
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

		// Token: 0x1700101A RID: 4122
		// (get) Token: 0x060031AB RID: 12715 RVA: 0x000C4170 File Offset: 0x000C2370
		// (set) Token: 0x060031AC RID: 12716 RVA: 0x000C418D File Offset: 0x000C238D
		[Bindable(true)]
		[XmlAttribute("SFileName")]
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

		// Token: 0x1700101B RID: 4123
		// (get) Token: 0x060031AD RID: 12717 RVA: 0x000C41A0 File Offset: 0x000C23A0
		// (set) Token: 0x060031AE RID: 12718 RVA: 0x000C41BD File Offset: 0x000C23BD
		[XmlAttribute("SRarFileName")]
		[Bindable(true)]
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

		// Token: 0x1700101C RID: 4124
		// (get) Token: 0x060031AF RID: 12719 RVA: 0x000C41D0 File Offset: 0x000C23D0
		// (set) Token: 0x060031B0 RID: 12720 RVA: 0x000C41ED File Offset: 0x000C23ED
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

		// Token: 0x1700101D RID: 4125
		// (get) Token: 0x060031B1 RID: 12721 RVA: 0x000C4200 File Offset: 0x000C2400
		// (set) Token: 0x060031B2 RID: 12722 RVA: 0x000C421D File Offset: 0x000C241D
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

		// Token: 0x1700101E RID: 4126
		// (get) Token: 0x060031B3 RID: 12723 RVA: 0x000C4230 File Offset: 0x000C2430
		// (set) Token: 0x060031B4 RID: 12724 RVA: 0x000C424D File Offset: 0x000C244D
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

		// Token: 0x1700101F RID: 4127
		// (get) Token: 0x060031B5 RID: 12725 RVA: 0x000C4264 File Offset: 0x000C2464
		// (set) Token: 0x060031B6 RID: 12726 RVA: 0x000C4281 File Offset: 0x000C2481
		[XmlAttribute("IntPatch")]
		[Bindable(true)]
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

		// Token: 0x17001020 RID: 4128
		// (get) Token: 0x060031B7 RID: 12727 RVA: 0x000C4298 File Offset: 0x000C2498
		// (set) Token: 0x060031B8 RID: 12728 RVA: 0x000C42B5 File Offset: 0x000C24B5
		[Bindable(true)]
		[XmlAttribute("TUpdatedDate")]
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

		// Token: 0x17001021 RID: 4129
		// (get) Token: 0x060031B9 RID: 12729 RVA: 0x000C42CC File Offset: 0x000C24CC
		// (set) Token: 0x060031BA RID: 12730 RVA: 0x000C42E9 File Offset: 0x000C24E9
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

		// Token: 0x17001022 RID: 4130
		// (get) Token: 0x060031BB RID: 12731 RVA: 0x000C4300 File Offset: 0x000C2500
		// (set) Token: 0x060031BC RID: 12732 RVA: 0x000C431D File Offset: 0x000C251D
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

		// Token: 0x17001023 RID: 4131
		// (get) Token: 0x060031BD RID: 12733 RVA: 0x000C4330 File Offset: 0x000C2530
		// (set) Token: 0x060031BE RID: 12734 RVA: 0x000C434D File Offset: 0x000C254D
		[Bindable(true)]
		[XmlAttribute("IsUpdate")]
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

		// Token: 0x17001024 RID: 4132
		// (get) Token: 0x060031BF RID: 12735 RVA: 0x000C4364 File Offset: 0x000C2564
		// (set) Token: 0x060031C0 RID: 12736 RVA: 0x000C4381 File Offset: 0x000C2581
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

		// Token: 0x17001025 RID: 4133
		// (get) Token: 0x060031C1 RID: 12737 RVA: 0x000C4394 File Offset: 0x000C2594
		// (set) Token: 0x060031C2 RID: 12738 RVA: 0x000C43B1 File Offset: 0x000C25B1
		[Bindable(true)]
		[XmlAttribute("BytConfirmed")]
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

		// Token: 0x17001026 RID: 4134
		// (get) Token: 0x060031C3 RID: 12739 RVA: 0x000C43C8 File Offset: 0x000C25C8
		// (set) Token: 0x060031C4 RID: 12740 RVA: 0x000C43E5 File Offset: 0x000C25E5
		[XmlAttribute("Tick")]
		[Bindable(true)]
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

		// Token: 0x060031C5 RID: 12741 RVA: 0x000C43FC File Offset: 0x000C25FC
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

		// Token: 0x060031C6 RID: 12742 RVA: 0x000C44C0 File Offset: 0x000C26C0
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

		// Token: 0x17001027 RID: 4135
		// (get) Token: 0x060031C7 RID: 12743 RVA: 0x000C4598 File Offset: 0x000C2798
		public static TableSchema.TableColumn PkIntIDColumn
		{
			get
			{
				return SysVersion.Schema.Columns[0];
			}
		}

		// Token: 0x17001028 RID: 4136
		// (get) Token: 0x060031C8 RID: 12744 RVA: 0x000C45BC File Offset: 0x000C27BC
		public static TableSchema.TableColumn SFileNameColumn
		{
			get
			{
				return SysVersion.Schema.Columns[1];
			}
		}

		// Token: 0x17001029 RID: 4137
		// (get) Token: 0x060031C9 RID: 12745 RVA: 0x000C45E0 File Offset: 0x000C27E0
		public static TableSchema.TableColumn SRarFileNameColumn
		{
			get
			{
				return SysVersion.Schema.Columns[2];
			}
		}

		// Token: 0x1700102A RID: 4138
		// (get) Token: 0x060031CA RID: 12746 RVA: 0x000C4604 File Offset: 0x000C2804
		public static TableSchema.TableColumn ObjDataColumn
		{
			get
			{
				return SysVersion.Schema.Columns[3];
			}
		}

		// Token: 0x1700102B RID: 4139
		// (get) Token: 0x060031CB RID: 12747 RVA: 0x000C4628 File Offset: 0x000C2828
		public static TableSchema.TableColumn SVersionColumn
		{
			get
			{
				return SysVersion.Schema.Columns[4];
			}
		}

		// Token: 0x1700102C RID: 4140
		// (get) Token: 0x060031CC RID: 12748 RVA: 0x000C464C File Offset: 0x000C284C
		public static TableSchema.TableColumn IntRarColumn
		{
			get
			{
				return SysVersion.Schema.Columns[5];
			}
		}

		// Token: 0x1700102D RID: 4141
		// (get) Token: 0x060031CD RID: 12749 RVA: 0x000C4670 File Offset: 0x000C2870
		public static TableSchema.TableColumn IntPatchColumn
		{
			get
			{
				return SysVersion.Schema.Columns[6];
			}
		}

		// Token: 0x1700102E RID: 4142
		// (get) Token: 0x060031CE RID: 12750 RVA: 0x000C4694 File Offset: 0x000C2894
		public static TableSchema.TableColumn TUpdatedDateColumn
		{
			get
			{
				return SysVersion.Schema.Columns[7];
			}
		}

		// Token: 0x1700102F RID: 4143
		// (get) Token: 0x060031CF RID: 12751 RVA: 0x000C46B8 File Offset: 0x000C28B8
		public static TableSchema.TableColumn DblCapacityColumn
		{
			get
			{
				return SysVersion.Schema.Columns[8];
			}
		}

		// Token: 0x17001030 RID: 4144
		// (get) Token: 0x060031D0 RID: 12752 RVA: 0x000C46DC File Offset: 0x000C28DC
		public static TableSchema.TableColumn SDescColumn
		{
			get
			{
				return SysVersion.Schema.Columns[9];
			}
		}

		// Token: 0x17001031 RID: 4145
		// (get) Token: 0x060031D1 RID: 12753 RVA: 0x000C4700 File Offset: 0x000C2900
		public static TableSchema.TableColumn IsUpdateColumn
		{
			get
			{
				return SysVersion.Schema.Columns[10];
			}
		}

		// Token: 0x17001032 RID: 4146
		// (get) Token: 0x060031D2 RID: 12754 RVA: 0x000C4724 File Offset: 0x000C2924
		public static TableSchema.TableColumn SFolderColumn
		{
			get
			{
				return SysVersion.Schema.Columns[11];
			}
		}

		// Token: 0x17001033 RID: 4147
		// (get) Token: 0x060031D3 RID: 12755 RVA: 0x000C4748 File Offset: 0x000C2948
		public static TableSchema.TableColumn BytConfirmedColumn
		{
			get
			{
				return SysVersion.Schema.Columns[12];
			}
		}

		// Token: 0x17001034 RID: 4148
		// (get) Token: 0x060031D4 RID: 12756 RVA: 0x000C476C File Offset: 0x000C296C
		public static TableSchema.TableColumn TickColumn
		{
			get
			{
				return SysVersion.Schema.Columns[13];
			}
		}

		// Token: 0x060031D5 RID: 12757 RVA: 0x000C4790 File Offset: 0x000C2990
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060031D6 RID: 12758 RVA: 0x000C47A8 File Offset: 0x000C29A8
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060031D7 RID: 12759 RVA: 0x000C47C0 File Offset: 0x000C29C0
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060031D8 RID: 12760 RVA: 0x000C47C8 File Offset: 0x000C29C8
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060031D9 RID: 12761 RVA: 0x000C47D1 File Offset: 0x000C29D1
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060031DA RID: 12762 RVA: 0x000C47DA File Offset: 0x000C29DA
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060031DB RID: 12763 RVA: 0x000C47E4 File Offset: 0x000C29E4
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060031DC RID: 12764 RVA: 0x000C47FC File Offset: 0x000C29FC
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060031DD RID: 12765 RVA: 0x000C4814 File Offset: 0x000C2A14
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060031DE RID: 12766 RVA: 0x000C482C File Offset: 0x000C2A2C
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060031DF RID: 12767 RVA: 0x000C4844 File Offset: 0x000C2A44
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060031E0 RID: 12768 RVA: 0x000C485C File Offset: 0x000C2A5C
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060031E1 RID: 12769 RVA: 0x000C4873 File Offset: 0x000C2A73
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060031E2 RID: 12770 RVA: 0x000C487B File Offset: 0x000C2A7B
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060031E3 RID: 12771 RVA: 0x000C4883 File Offset: 0x000C2A83
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060031E4 RID: 12772 RVA: 0x000C488C File Offset: 0x000C2A8C
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060031E5 RID: 12773 RVA: 0x000C48A4 File Offset: 0x000C2AA4
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060031E6 RID: 12774 RVA: 0x000C48BC File Offset: 0x000C2ABC
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060031E7 RID: 12775 RVA: 0x000C48D4 File Offset: 0x000C2AD4
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060031E8 RID: 12776 RVA: 0x000C48EB File Offset: 0x000C2AEB
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060031E9 RID: 12777 RVA: 0x000C48F8 File Offset: 0x000C2AF8
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060031EA RID: 12778 RVA: 0x000C4910 File Offset: 0x000C2B10
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060031EB RID: 12779 RVA: 0x000C4928 File Offset: 0x000C2B28
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060031EC RID: 12780 RVA: 0x000C4940 File Offset: 0x000C2B40
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060031ED RID: 12781 RVA: 0x000C4958 File Offset: 0x000C2B58
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060031EE RID: 12782 RVA: 0x000C4970 File Offset: 0x000C2B70
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060031EF RID: 12783 RVA: 0x000C497C File Offset: 0x000C2B7C
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060031F0 RID: 12784 RVA: 0x000C4993 File Offset: 0x000C2B93
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060031F1 RID: 12785 RVA: 0x000C499C File Offset: 0x000C2B9C
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060031F2 RID: 12786 RVA: 0x000C49A8 File Offset: 0x000C2BA8
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060031F3 RID: 12787 RVA: 0x000C49BF File Offset: 0x000C2BBF
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060031F4 RID: 12788 RVA: 0x000C49C7 File Offset: 0x000C2BC7
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060031F5 RID: 12789 RVA: 0x000C49CF File Offset: 0x000C2BCF
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060031F6 RID: 12790 RVA: 0x000C49D8 File Offset: 0x000C2BD8
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060031F7 RID: 12791 RVA: 0x000C49EF File Offset: 0x000C2BEF
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x060031F8 RID: 12792 RVA: 0x000C49F8 File Offset: 0x000C2BF8
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060031F9 RID: 12793 RVA: 0x000C4A0F File Offset: 0x000C2C0F
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x060031FA RID: 12794 RVA: 0x000C4A18 File Offset: 0x000C2C18
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060031FB RID: 12795 RVA: 0x000C4A30 File Offset: 0x000C2C30
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060031FC RID: 12796 RVA: 0x000C4A48 File Offset: 0x000C2C48
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020001A5 RID: 421
		public struct Columns
		{
			// Token: 0x040008D3 RID: 2259
			public static string PkIntID = "PK_intID";

			// Token: 0x040008D4 RID: 2260
			public static string SFileName = "sFileName";

			// Token: 0x040008D5 RID: 2261
			public static string SRarFileName = "sRarFileName";

			// Token: 0x040008D6 RID: 2262
			public static string ObjData = "objData";

			// Token: 0x040008D7 RID: 2263
			public static string SVersion = "sVersion";

			// Token: 0x040008D8 RID: 2264
			public static string IntRar = "intRar";

			// Token: 0x040008D9 RID: 2265
			public static string IntPatch = "intPatch";

			// Token: 0x040008DA RID: 2266
			public static string TUpdatedDate = "tUpdatedDate";

			// Token: 0x040008DB RID: 2267
			public static string DblCapacity = "dblCapacity";

			// Token: 0x040008DC RID: 2268
			public static string SDesc = "sDesc";

			// Token: 0x040008DD RID: 2269
			public static string IsUpdate = "isUpdate";

			// Token: 0x040008DE RID: 2270
			public static string SFolder = "sFolder";

			// Token: 0x040008DF RID: 2271
			public static string BytConfirmed = "bytConfirmed";

			// Token: 0x040008E0 RID: 2272
			public static string Tick = "tick";
		}
	}
}
