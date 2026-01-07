using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000023 RID: 35
	[Serializable]
	public class DmucDiachinh : ActiveRecord<DmucDiachinh>, IActiveRecord, IRecordBase
	{
		// Token: 0x060002AB RID: 683 RVA: 0x00009850 File Offset: 0x00007A50
		public DmucDiachinh()
		{
			DmucDiachinh.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060002AC RID: 684 RVA: 0x0000986F File Offset: 0x00007A6F
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060002AD RID: 685 RVA: 0x0000987C File Offset: 0x00007A7C
		public DmucDiachinh(bool useDatabaseDefaults)
		{
			DmucDiachinh.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060002AE RID: 686 RVA: 0x000098AE File Offset: 0x00007AAE
		public DmucDiachinh(object keyID)
		{
			DmucDiachinh.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060002AF RID: 687 RVA: 0x000098CE File Offset: 0x00007ACE
		public DmucDiachinh(string columnName, object columnValue)
		{
			DmucDiachinh.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x000098EF File Offset: 0x00007AEF
		protected static void SetSQLProps()
		{
			DmucDiachinh.GetTableSchema();
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x000098F8 File Offset: 0x00007AF8
		public static Query CreateQuery()
		{
			return new Query(DmucDiachinh.Schema);
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x060002B2 RID: 690 RVA: 0x00009914 File Offset: 0x00007B14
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

		// Token: 0x060002B3 RID: 691 RVA: 0x00009940 File Offset: 0x00007B40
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

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x060002B4 RID: 692 RVA: 0x00009C7C File Offset: 0x00007E7C
		// (set) Token: 0x060002B5 RID: 693 RVA: 0x00009C99 File Offset: 0x00007E99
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

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x060002B6 RID: 694 RVA: 0x00009CAC File Offset: 0x00007EAC
		// (set) Token: 0x060002B7 RID: 695 RVA: 0x00009CC9 File Offset: 0x00007EC9
		[Bindable(true)]
		[XmlAttribute("TenDiachinh")]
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

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x060002B8 RID: 696 RVA: 0x00009CDC File Offset: 0x00007EDC
		// (set) Token: 0x060002B9 RID: 697 RVA: 0x00009CF9 File Offset: 0x00007EF9
		[Bindable(true)]
		[XmlAttribute("MaCha")]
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

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x060002BA RID: 698 RVA: 0x00009D0C File Offset: 0x00007F0C
		// (set) Token: 0x060002BB RID: 699 RVA: 0x00009D29 File Offset: 0x00007F29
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

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x060002BC RID: 700 RVA: 0x00009D40 File Offset: 0x00007F40
		// (set) Token: 0x060002BD RID: 701 RVA: 0x00009D5D File Offset: 0x00007F5D
		[Bindable(true)]
		[XmlAttribute("LoaiDiachinh")]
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

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x060002BE RID: 702 RVA: 0x00009D74 File Offset: 0x00007F74
		// (set) Token: 0x060002BF RID: 703 RVA: 0x00009D91 File Offset: 0x00007F91
		[XmlAttribute("MotaThem")]
		[Bindable(true)]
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

		// Token: 0x060002C0 RID: 704 RVA: 0x00009DA4 File Offset: 0x00007FA4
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

		// Token: 0x060002C1 RID: 705 RVA: 0x00009E2C File Offset: 0x0000802C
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

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x060002C2 RID: 706 RVA: 0x00009EBC File Offset: 0x000080BC
		public static TableSchema.TableColumn MaDiachinhColumn
		{
			get
			{
				return DmucDiachinh.Schema.Columns[0];
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x060002C3 RID: 707 RVA: 0x00009EE0 File Offset: 0x000080E0
		public static TableSchema.TableColumn TenDiachinhColumn
		{
			get
			{
				return DmucDiachinh.Schema.Columns[1];
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x060002C4 RID: 708 RVA: 0x00009F04 File Offset: 0x00008104
		public static TableSchema.TableColumn MaChaColumn
		{
			get
			{
				return DmucDiachinh.Schema.Columns[2];
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x060002C5 RID: 709 RVA: 0x00009F28 File Offset: 0x00008128
		public static TableSchema.TableColumn SttHthiColumn
		{
			get
			{
				return DmucDiachinh.Schema.Columns[3];
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x060002C6 RID: 710 RVA: 0x00009F4C File Offset: 0x0000814C
		public static TableSchema.TableColumn LoaiDiachinhColumn
		{
			get
			{
				return DmucDiachinh.Schema.Columns[4];
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x060002C7 RID: 711 RVA: 0x00009F70 File Offset: 0x00008170
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return DmucDiachinh.Schema.Columns[5];
			}
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x00009F94 File Offset: 0x00008194
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x00009FAC File Offset: 0x000081AC
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060002CA RID: 714 RVA: 0x00009FC4 File Offset: 0x000081C4
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060002CB RID: 715 RVA: 0x00009FCC File Offset: 0x000081CC
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060002CC RID: 716 RVA: 0x00009FD5 File Offset: 0x000081D5
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060002CD RID: 717 RVA: 0x00009FDE File Offset: 0x000081DE
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060002CE RID: 718 RVA: 0x00009FE8 File Offset: 0x000081E8
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060002CF RID: 719 RVA: 0x0000A000 File Offset: 0x00008200
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x0000A018 File Offset: 0x00008218
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x0000A030 File Offset: 0x00008230
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x0000A048 File Offset: 0x00008248
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x0000A060 File Offset: 0x00008260
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x0000A077 File Offset: 0x00008277
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x0000A07F File Offset: 0x0000827F
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x0000A087 File Offset: 0x00008287
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x0000A090 File Offset: 0x00008290
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x0000A0A8 File Offset: 0x000082A8
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x0000A0C0 File Offset: 0x000082C0
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060002DA RID: 730 RVA: 0x0000A0D8 File Offset: 0x000082D8
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060002DB RID: 731 RVA: 0x0000A0EF File Offset: 0x000082EF
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060002DC RID: 732 RVA: 0x0000A0FC File Offset: 0x000082FC
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060002DD RID: 733 RVA: 0x0000A114 File Offset: 0x00008314
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060002DE RID: 734 RVA: 0x0000A12C File Offset: 0x0000832C
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060002DF RID: 735 RVA: 0x0000A144 File Offset: 0x00008344
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x0000A15C File Offset: 0x0000835C
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x0000A174 File Offset: 0x00008374
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x0000A180 File Offset: 0x00008380
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060002E3 RID: 739 RVA: 0x0000A197 File Offset: 0x00008397
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x0000A1A0 File Offset: 0x000083A0
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x0000A1AC File Offset: 0x000083AC
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x0000A1C3 File Offset: 0x000083C3
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x0000A1CB File Offset: 0x000083CB
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x0000A1D3 File Offset: 0x000083D3
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x0000A1DC File Offset: 0x000083DC
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060002EA RID: 746 RVA: 0x0000A1F3 File Offset: 0x000083F3
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x060002EB RID: 747 RVA: 0x0000A1FC File Offset: 0x000083FC
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060002EC RID: 748 RVA: 0x0000A213 File Offset: 0x00008413
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x060002ED RID: 749 RVA: 0x0000A21C File Offset: 0x0000841C
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060002EE RID: 750 RVA: 0x0000A234 File Offset: 0x00008434
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060002EF RID: 751 RVA: 0x0000A24C File Offset: 0x0000844C
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000024 RID: 36
		public struct Columns
		{
			// Token: 0x040000E4 RID: 228
			public static string MaDiachinh = "ma_diachinh";

			// Token: 0x040000E5 RID: 229
			public static string TenDiachinh = "ten_diachinh";

			// Token: 0x040000E6 RID: 230
			public static string MaCha = "ma_cha";

			// Token: 0x040000E7 RID: 231
			public static string SttHthi = "stt_hthi";

			// Token: 0x040000E8 RID: 232
			public static string LoaiDiachinh = "loai_diachinh";

			// Token: 0x040000E9 RID: 233
			public static string MotaThem = "mota_them";
		}
	}
}
