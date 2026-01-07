using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200006B RID: 107
	[Serializable]
	public class DynamicField : ActiveRecord<DynamicField>, IActiveRecord, IRecordBase
	{
		// Token: 0x06000A53 RID: 2643 RVA: 0x0002317C File Offset: 0x0002137C
		public DynamicField()
		{
			DynamicField.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06000A54 RID: 2644 RVA: 0x0002319B File Offset: 0x0002139B
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06000A55 RID: 2645 RVA: 0x000231A8 File Offset: 0x000213A8
		public DynamicField(bool useDatabaseDefaults)
		{
			DynamicField.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06000A56 RID: 2646 RVA: 0x000231DA File Offset: 0x000213DA
		public DynamicField(object keyID)
		{
			DynamicField.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06000A57 RID: 2647 RVA: 0x000231FA File Offset: 0x000213FA
		public DynamicField(string columnName, object columnValue)
		{
			DynamicField.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06000A58 RID: 2648 RVA: 0x0002321B File Offset: 0x0002141B
		protected static void SetSQLProps()
		{
			DynamicField.GetTableSchema();
		}

		// Token: 0x06000A59 RID: 2649 RVA: 0x00023224 File Offset: 0x00021424
		public static Query CreateQuery()
		{
			return new Query(DynamicField.Schema);
		}

		// Token: 0x17000344 RID: 836
		// (get) Token: 0x06000A5A RID: 2650 RVA: 0x00023240 File Offset: 0x00021440
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<DynamicField>.BaseSchema == null)
				{
					DynamicField.SetSQLProps();
				}
				return RecordBase<DynamicField>.BaseSchema;
			}
		}

		// Token: 0x06000A5B RID: 2651 RVA: 0x0002326C File Offset: 0x0002146C
		private static void GetTableSchema()
		{
			if (!RecordBase<DynamicField>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("DynamicFields", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "Id";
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
				tableColumn2.ColumnName = "Ma";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 150;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = true;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "mota";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 150;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = true;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "stt";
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
				tableColumn5.ColumnName = "id_dichvuchitiet";
				tableColumn5.DataType = DbType.Int32;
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
				tableColumn6.ColumnName = "bodypart";
				tableColumn6.DataType = DbType.String;
				tableColumn6.MaxLength = 50;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = true;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "viewposition";
				tableColumn7.DataType = DbType.String;
				tableColumn7.MaxLength = 50;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "Rtxt";
				tableColumn8.DataType = DbType.Byte;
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
				tableColumn9.ColumnName = "topLabel";
				tableColumn9.DataType = DbType.Byte;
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
				tableColumn10.ColumnName = "ma_doc";
				tableColumn10.DataType = DbType.String;
				tableColumn10.MaxLength = 20;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				RecordBase<DynamicField>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("DynamicFields", table);
			}
		}

		// Token: 0x17000345 RID: 837
		// (get) Token: 0x06000A5C RID: 2652 RVA: 0x000237A4 File Offset: 0x000219A4
		// (set) Token: 0x06000A5D RID: 2653 RVA: 0x000237C1 File Offset: 0x000219C1
		[Bindable(true)]
		[XmlAttribute("Id")]
		public int Id
		{
			get
			{
				return base.GetColumnValue<int>(DynamicField.Columns.Id);
			}
			set
			{
				base.SetColumnValue(DynamicField.Columns.Id, value);
			}
		}

		// Token: 0x17000346 RID: 838
		// (get) Token: 0x06000A5E RID: 2654 RVA: 0x000237D8 File Offset: 0x000219D8
		// (set) Token: 0x06000A5F RID: 2655 RVA: 0x000237F5 File Offset: 0x000219F5
		[Bindable(true)]
		[XmlAttribute("Ma")]
		public string Ma
		{
			get
			{
				return base.GetColumnValue<string>(DynamicField.Columns.Ma);
			}
			set
			{
				base.SetColumnValue(DynamicField.Columns.Ma, value);
			}
		}

		// Token: 0x17000347 RID: 839
		// (get) Token: 0x06000A60 RID: 2656 RVA: 0x00023808 File Offset: 0x00021A08
		// (set) Token: 0x06000A61 RID: 2657 RVA: 0x00023825 File Offset: 0x00021A25
		[Bindable(true)]
		[XmlAttribute("Mota")]
		public string Mota
		{
			get
			{
				return base.GetColumnValue<string>(DynamicField.Columns.Mota);
			}
			set
			{
				base.SetColumnValue(DynamicField.Columns.Mota, value);
			}
		}

		// Token: 0x17000348 RID: 840
		// (get) Token: 0x06000A62 RID: 2658 RVA: 0x00023838 File Offset: 0x00021A38
		// (set) Token: 0x06000A63 RID: 2659 RVA: 0x00023855 File Offset: 0x00021A55
		[Bindable(true)]
		[XmlAttribute("Stt")]
		public short? Stt
		{
			get
			{
				return base.GetColumnValue<short?>(DynamicField.Columns.Stt);
			}
			set
			{
				base.SetColumnValue(DynamicField.Columns.Stt, value);
			}
		}

		// Token: 0x17000349 RID: 841
		// (get) Token: 0x06000A64 RID: 2660 RVA: 0x0002386C File Offset: 0x00021A6C
		// (set) Token: 0x06000A65 RID: 2661 RVA: 0x00023889 File Offset: 0x00021A89
		[XmlAttribute("IdDichvuchitiet")]
		[Bindable(true)]
		public int? IdDichvuchitiet
		{
			get
			{
				return base.GetColumnValue<int?>(DynamicField.Columns.IdDichvuchitiet);
			}
			set
			{
				base.SetColumnValue(DynamicField.Columns.IdDichvuchitiet, value);
			}
		}

		// Token: 0x1700034A RID: 842
		// (get) Token: 0x06000A66 RID: 2662 RVA: 0x000238A0 File Offset: 0x00021AA0
		// (set) Token: 0x06000A67 RID: 2663 RVA: 0x000238BD File Offset: 0x00021ABD
		[Bindable(true)]
		[XmlAttribute("Bodypart")]
		public string Bodypart
		{
			get
			{
				return base.GetColumnValue<string>(DynamicField.Columns.Bodypart);
			}
			set
			{
				base.SetColumnValue(DynamicField.Columns.Bodypart, value);
			}
		}

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x06000A68 RID: 2664 RVA: 0x000238D0 File Offset: 0x00021AD0
		// (set) Token: 0x06000A69 RID: 2665 RVA: 0x000238ED File Offset: 0x00021AED
		[XmlAttribute("Viewposition")]
		[Bindable(true)]
		public string Viewposition
		{
			get
			{
				return base.GetColumnValue<string>(DynamicField.Columns.Viewposition);
			}
			set
			{
				base.SetColumnValue(DynamicField.Columns.Viewposition, value);
			}
		}

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x06000A6A RID: 2666 RVA: 0x00023900 File Offset: 0x00021B00
		// (set) Token: 0x06000A6B RID: 2667 RVA: 0x0002391D File Offset: 0x00021B1D
		[XmlAttribute("Rtxt")]
		[Bindable(true)]
		public byte? Rtxt
		{
			get
			{
				return base.GetColumnValue<byte?>(DynamicField.Columns.Rtxt);
			}
			set
			{
				base.SetColumnValue(DynamicField.Columns.Rtxt, value);
			}
		}

		// Token: 0x1700034D RID: 845
		// (get) Token: 0x06000A6C RID: 2668 RVA: 0x00023934 File Offset: 0x00021B34
		// (set) Token: 0x06000A6D RID: 2669 RVA: 0x00023951 File Offset: 0x00021B51
		[Bindable(true)]
		[XmlAttribute("TopLabel")]
		public byte? TopLabel
		{
			get
			{
				return base.GetColumnValue<byte?>(DynamicField.Columns.TopLabel);
			}
			set
			{
				base.SetColumnValue(DynamicField.Columns.TopLabel, value);
			}
		}

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x06000A6E RID: 2670 RVA: 0x00023968 File Offset: 0x00021B68
		// (set) Token: 0x06000A6F RID: 2671 RVA: 0x00023985 File Offset: 0x00021B85
		[Bindable(true)]
		[XmlAttribute("MaDoc")]
		public string MaDoc
		{
			get
			{
				return base.GetColumnValue<string>(DynamicField.Columns.MaDoc);
			}
			set
			{
				base.SetColumnValue(DynamicField.Columns.MaDoc, value);
			}
		}

		// Token: 0x06000A70 RID: 2672 RVA: 0x00023998 File Offset: 0x00021B98
		public static void Insert(string varMa, string varMota, short? varStt, int? varIdDichvuchitiet, string varBodypart, string varViewposition, byte? varRtxt, byte? varTopLabel, string varMaDoc)
		{
			DynamicField dynamicField = new DynamicField();
			dynamicField.Ma = varMa;
			dynamicField.Mota = varMota;
			dynamicField.Stt = varStt;
			dynamicField.IdDichvuchitiet = varIdDichvuchitiet;
			dynamicField.Bodypart = varBodypart;
			dynamicField.Viewposition = varViewposition;
			dynamicField.Rtxt = varRtxt;
			dynamicField.TopLabel = varTopLabel;
			dynamicField.MaDoc = varMaDoc;
			if (HttpContext.Current != null)
			{
				dynamicField.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dynamicField.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06000A71 RID: 2673 RVA: 0x00023A38 File Offset: 0x00021C38
		public static void Update(int varId, string varMa, string varMota, short? varStt, int? varIdDichvuchitiet, string varBodypart, string varViewposition, byte? varRtxt, byte? varTopLabel, string varMaDoc)
		{
			DynamicField dynamicField = new DynamicField();
			dynamicField.Id = varId;
			dynamicField.Ma = varMa;
			dynamicField.Mota = varMota;
			dynamicField.Stt = varStt;
			dynamicField.IdDichvuchitiet = varIdDichvuchitiet;
			dynamicField.Bodypart = varBodypart;
			dynamicField.Viewposition = varViewposition;
			dynamicField.Rtxt = varRtxt;
			dynamicField.TopLabel = varTopLabel;
			dynamicField.MaDoc = varMaDoc;
			dynamicField.IsNew = false;
			if (HttpContext.Current != null)
			{
				dynamicField.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dynamicField.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x1700034F RID: 847
		// (get) Token: 0x06000A72 RID: 2674 RVA: 0x00023AEC File Offset: 0x00021CEC
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return DynamicField.Schema.Columns[0];
			}
		}

		// Token: 0x17000350 RID: 848
		// (get) Token: 0x06000A73 RID: 2675 RVA: 0x00023B10 File Offset: 0x00021D10
		public static TableSchema.TableColumn MaColumn
		{
			get
			{
				return DynamicField.Schema.Columns[1];
			}
		}

		// Token: 0x17000351 RID: 849
		// (get) Token: 0x06000A74 RID: 2676 RVA: 0x00023B34 File Offset: 0x00021D34
		public static TableSchema.TableColumn MotaColumn
		{
			get
			{
				return DynamicField.Schema.Columns[2];
			}
		}

		// Token: 0x17000352 RID: 850
		// (get) Token: 0x06000A75 RID: 2677 RVA: 0x00023B58 File Offset: 0x00021D58
		public static TableSchema.TableColumn SttColumn
		{
			get
			{
				return DynamicField.Schema.Columns[3];
			}
		}

		// Token: 0x17000353 RID: 851
		// (get) Token: 0x06000A76 RID: 2678 RVA: 0x00023B7C File Offset: 0x00021D7C
		public static TableSchema.TableColumn IdDichvuchitietColumn
		{
			get
			{
				return DynamicField.Schema.Columns[4];
			}
		}

		// Token: 0x17000354 RID: 852
		// (get) Token: 0x06000A77 RID: 2679 RVA: 0x00023BA0 File Offset: 0x00021DA0
		public static TableSchema.TableColumn BodypartColumn
		{
			get
			{
				return DynamicField.Schema.Columns[5];
			}
		}

		// Token: 0x17000355 RID: 853
		// (get) Token: 0x06000A78 RID: 2680 RVA: 0x00023BC4 File Offset: 0x00021DC4
		public static TableSchema.TableColumn ViewpositionColumn
		{
			get
			{
				return DynamicField.Schema.Columns[6];
			}
		}

		// Token: 0x17000356 RID: 854
		// (get) Token: 0x06000A79 RID: 2681 RVA: 0x00023BE8 File Offset: 0x00021DE8
		public static TableSchema.TableColumn RtxtColumn
		{
			get
			{
				return DynamicField.Schema.Columns[7];
			}
		}

		// Token: 0x17000357 RID: 855
		// (get) Token: 0x06000A7A RID: 2682 RVA: 0x00023C0C File Offset: 0x00021E0C
		public static TableSchema.TableColumn TopLabelColumn
		{
			get
			{
				return DynamicField.Schema.Columns[8];
			}
		}

		// Token: 0x17000358 RID: 856
		// (get) Token: 0x06000A7B RID: 2683 RVA: 0x00023C30 File Offset: 0x00021E30
		public static TableSchema.TableColumn MaDocColumn
		{
			get
			{
				return DynamicField.Schema.Columns[9];
			}
		}

		// Token: 0x06000A7C RID: 2684 RVA: 0x00023C54 File Offset: 0x00021E54
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06000A7D RID: 2685 RVA: 0x00023C6C File Offset: 0x00021E6C
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06000A7E RID: 2686 RVA: 0x00023C84 File Offset: 0x00021E84
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06000A7F RID: 2687 RVA: 0x00023C8C File Offset: 0x00021E8C
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000A80 RID: 2688 RVA: 0x00023C95 File Offset: 0x00021E95
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000A81 RID: 2689 RVA: 0x00023C9E File Offset: 0x00021E9E
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000A82 RID: 2690 RVA: 0x00023CA8 File Offset: 0x00021EA8
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06000A83 RID: 2691 RVA: 0x00023CC0 File Offset: 0x00021EC0
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06000A84 RID: 2692 RVA: 0x00023CD8 File Offset: 0x00021ED8
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06000A85 RID: 2693 RVA: 0x00023CF0 File Offset: 0x00021EF0
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06000A86 RID: 2694 RVA: 0x00023D08 File Offset: 0x00021F08
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06000A87 RID: 2695 RVA: 0x00023D20 File Offset: 0x00021F20
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06000A88 RID: 2696 RVA: 0x00023D37 File Offset: 0x00021F37
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06000A89 RID: 2697 RVA: 0x00023D3F File Offset: 0x00021F3F
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06000A8A RID: 2698 RVA: 0x00023D47 File Offset: 0x00021F47
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06000A8B RID: 2699 RVA: 0x00023D50 File Offset: 0x00021F50
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06000A8C RID: 2700 RVA: 0x00023D68 File Offset: 0x00021F68
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06000A8D RID: 2701 RVA: 0x00023D80 File Offset: 0x00021F80
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06000A8E RID: 2702 RVA: 0x00023D98 File Offset: 0x00021F98
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06000A8F RID: 2703 RVA: 0x00023DAF File Offset: 0x00021FAF
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06000A90 RID: 2704 RVA: 0x00023DBC File Offset: 0x00021FBC
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06000A91 RID: 2705 RVA: 0x00023DD4 File Offset: 0x00021FD4
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06000A92 RID: 2706 RVA: 0x00023DEC File Offset: 0x00021FEC
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06000A93 RID: 2707 RVA: 0x00023E04 File Offset: 0x00022004
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06000A94 RID: 2708 RVA: 0x00023E1C File Offset: 0x0002201C
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06000A95 RID: 2709 RVA: 0x00023E34 File Offset: 0x00022034
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06000A96 RID: 2710 RVA: 0x00023E40 File Offset: 0x00022040
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06000A97 RID: 2711 RVA: 0x00023E57 File Offset: 0x00022057
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06000A98 RID: 2712 RVA: 0x00023E60 File Offset: 0x00022060
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06000A99 RID: 2713 RVA: 0x00023E6C File Offset: 0x0002206C
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06000A9A RID: 2714 RVA: 0x00023E83 File Offset: 0x00022083
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06000A9B RID: 2715 RVA: 0x00023E8B File Offset: 0x0002208B
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06000A9C RID: 2716 RVA: 0x00023E93 File Offset: 0x00022093
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06000A9D RID: 2717 RVA: 0x00023E9C File Offset: 0x0002209C
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06000A9E RID: 2718 RVA: 0x00023EB3 File Offset: 0x000220B3
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06000A9F RID: 2719 RVA: 0x00023EBC File Offset: 0x000220BC
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06000AA0 RID: 2720 RVA: 0x00023ED3 File Offset: 0x000220D3
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06000AA1 RID: 2721 RVA: 0x00023EDC File Offset: 0x000220DC
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06000AA2 RID: 2722 RVA: 0x00023EF4 File Offset: 0x000220F4
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06000AA3 RID: 2723 RVA: 0x00023F0C File Offset: 0x0002210C
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x0200006C RID: 108
		public struct Columns
		{
			// Token: 0x0400021B RID: 539
			public static string Id = "Id";

			// Token: 0x0400021C RID: 540
			public static string Ma = "Ma";

			// Token: 0x0400021D RID: 541
			public static string Mota = "mota";

			// Token: 0x0400021E RID: 542
			public static string Stt = "stt";

			// Token: 0x0400021F RID: 543
			public static string IdDichvuchitiet = "id_dichvuchitiet";

			// Token: 0x04000220 RID: 544
			public static string Bodypart = "bodypart";

			// Token: 0x04000221 RID: 545
			public static string Viewposition = "viewposition";

			// Token: 0x04000222 RID: 546
			public static string Rtxt = "Rtxt";

			// Token: 0x04000223 RID: 547
			public static string TopLabel = "topLabel";

			// Token: 0x04000224 RID: 548
			public static string MaDoc = "ma_doc";
		}
	}
}
