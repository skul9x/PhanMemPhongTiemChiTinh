using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200000B RID: 11
	[Serializable]
	public class DmucBenh : ActiveRecord<DmucBenh>, IActiveRecord, IRecordBase
	{
		// Token: 0x060000A8 RID: 168 RVA: 0x00003E2C File Offset: 0x0000202C
		public DmucBenh()
		{
			DmucBenh.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00003E4B File Offset: 0x0000204B
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00003E58 File Offset: 0x00002058
		public DmucBenh(bool useDatabaseDefaults)
		{
			DmucBenh.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00003E8A File Offset: 0x0000208A
		public DmucBenh(object keyID)
		{
			DmucBenh.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00003EAA File Offset: 0x000020AA
		public DmucBenh(string columnName, object columnValue)
		{
			DmucBenh.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00003ECB File Offset: 0x000020CB
		protected static void SetSQLProps()
		{
			DmucBenh.GetTableSchema();
		}

		// Token: 0x060000AE RID: 174 RVA: 0x00003ED4 File Offset: 0x000020D4
		public static Query CreateQuery()
		{
			return new Query(DmucBenh.Schema);
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x060000AF RID: 175 RVA: 0x00003EF0 File Offset: 0x000020F0
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<DmucBenh>.BaseSchema == null)
				{
					DmucBenh.SetSQLProps();
				}
				return RecordBase<DmucBenh>.BaseSchema;
			}
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00003F1C File Offset: 0x0000211C
		private static void GetTableSchema()
		{
			if (!RecordBase<DmucBenh>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("dmuc_benh", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_benh";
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
				tableColumn2.ColumnName = "ma_benh";
				tableColumn2.DataType = DbType.AnsiString;
				tableColumn2.MaxLength = 20;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "ma_loaibenh";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 20;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "ten_benh";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 300;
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
				tableColumn6.ColumnName = "viettat";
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
				RecordBase<DmucBenh>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("dmuc_benh", table);
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x060000B1 RID: 177 RVA: 0x00004260 File Offset: 0x00002460
		// (set) Token: 0x060000B2 RID: 178 RVA: 0x0000427D File Offset: 0x0000247D
		[Bindable(true)]
		[XmlAttribute("IdBenh")]
		public short IdBenh
		{
			get
			{
				return base.GetColumnValue<short>(DmucBenh.Columns.IdBenh);
			}
			set
			{
				base.SetColumnValue(DmucBenh.Columns.IdBenh, value);
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x060000B3 RID: 179 RVA: 0x00004294 File Offset: 0x00002494
		// (set) Token: 0x060000B4 RID: 180 RVA: 0x000042B1 File Offset: 0x000024B1
		[XmlAttribute("MaBenh")]
		[Bindable(true)]
		public string MaBenh
		{
			get
			{
				return base.GetColumnValue<string>(DmucBenh.Columns.MaBenh);
			}
			set
			{
				base.SetColumnValue(DmucBenh.Columns.MaBenh, value);
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x060000B5 RID: 181 RVA: 0x000042C4 File Offset: 0x000024C4
		// (set) Token: 0x060000B6 RID: 182 RVA: 0x000042E1 File Offset: 0x000024E1
		[Bindable(true)]
		[XmlAttribute("MaLoaibenh")]
		public string MaLoaibenh
		{
			get
			{
				return base.GetColumnValue<string>(DmucBenh.Columns.MaLoaibenh);
			}
			set
			{
				base.SetColumnValue(DmucBenh.Columns.MaLoaibenh, value);
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x060000B7 RID: 183 RVA: 0x000042F4 File Offset: 0x000024F4
		// (set) Token: 0x060000B8 RID: 184 RVA: 0x00004311 File Offset: 0x00002511
		[Bindable(true)]
		[XmlAttribute("TenBenh")]
		public string TenBenh
		{
			get
			{
				return base.GetColumnValue<string>(DmucBenh.Columns.TenBenh);
			}
			set
			{
				base.SetColumnValue(DmucBenh.Columns.TenBenh, value);
			}
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x060000B9 RID: 185 RVA: 0x00004324 File Offset: 0x00002524
		// (set) Token: 0x060000BA RID: 186 RVA: 0x00004341 File Offset: 0x00002541
		[XmlAttribute("MotaThem")]
		[Bindable(true)]
		public string MotaThem
		{
			get
			{
				return base.GetColumnValue<string>(DmucBenh.Columns.MotaThem);
			}
			set
			{
				base.SetColumnValue(DmucBenh.Columns.MotaThem, value);
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x060000BB RID: 187 RVA: 0x00004354 File Offset: 0x00002554
		// (set) Token: 0x060000BC RID: 188 RVA: 0x00004371 File Offset: 0x00002571
		[Bindable(true)]
		[XmlAttribute("Viettat")]
		public string Viettat
		{
			get
			{
				return base.GetColumnValue<string>(DmucBenh.Columns.Viettat);
			}
			set
			{
				base.SetColumnValue(DmucBenh.Columns.Viettat, value);
			}
		}

		// Token: 0x060000BD RID: 189 RVA: 0x00004384 File Offset: 0x00002584
		public static void Insert(string varMaBenh, string varMaLoaibenh, string varTenBenh, string varMotaThem, string varViettat)
		{
			DmucBenh dmucBenh = new DmucBenh();
			dmucBenh.MaBenh = varMaBenh;
			dmucBenh.MaLoaibenh = varMaLoaibenh;
			dmucBenh.TenBenh = varTenBenh;
			dmucBenh.MotaThem = varMotaThem;
			dmucBenh.Viettat = varViettat;
			if (HttpContext.Current != null)
			{
				dmucBenh.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucBenh.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x060000BE RID: 190 RVA: 0x00004400 File Offset: 0x00002600
		public static void Update(short varIdBenh, string varMaBenh, string varMaLoaibenh, string varTenBenh, string varMotaThem, string varViettat)
		{
			DmucBenh dmucBenh = new DmucBenh();
			dmucBenh.IdBenh = varIdBenh;
			dmucBenh.MaBenh = varMaBenh;
			dmucBenh.MaLoaibenh = varMaLoaibenh;
			dmucBenh.TenBenh = varTenBenh;
			dmucBenh.MotaThem = varMotaThem;
			dmucBenh.Viettat = varViettat;
			dmucBenh.IsNew = false;
			if (HttpContext.Current != null)
			{
				dmucBenh.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucBenh.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x060000BF RID: 191 RVA: 0x00004490 File Offset: 0x00002690
		public static TableSchema.TableColumn IdBenhColumn
		{
			get
			{
				return DmucBenh.Schema.Columns[0];
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x060000C0 RID: 192 RVA: 0x000044B4 File Offset: 0x000026B4
		public static TableSchema.TableColumn MaBenhColumn
		{
			get
			{
				return DmucBenh.Schema.Columns[1];
			}
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x060000C1 RID: 193 RVA: 0x000044D8 File Offset: 0x000026D8
		public static TableSchema.TableColumn MaLoaibenhColumn
		{
			get
			{
				return DmucBenh.Schema.Columns[2];
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x060000C2 RID: 194 RVA: 0x000044FC File Offset: 0x000026FC
		public static TableSchema.TableColumn TenBenhColumn
		{
			get
			{
				return DmucBenh.Schema.Columns[3];
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x00004520 File Offset: 0x00002720
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return DmucBenh.Schema.Columns[4];
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x060000C4 RID: 196 RVA: 0x00004544 File Offset: 0x00002744
		public static TableSchema.TableColumn ViettatColumn
		{
			get
			{
				return DmucBenh.Schema.Columns[5];
			}
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x00004568 File Offset: 0x00002768
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x00004580 File Offset: 0x00002780
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x00004598 File Offset: 0x00002798
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x000045A0 File Offset: 0x000027A0
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x000045A9 File Offset: 0x000027A9
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060000CA RID: 202 RVA: 0x000045B2 File Offset: 0x000027B2
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060000CB RID: 203 RVA: 0x000045BC File Offset: 0x000027BC
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060000CC RID: 204 RVA: 0x000045D4 File Offset: 0x000027D4
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060000CD RID: 205 RVA: 0x000045EC File Offset: 0x000027EC
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00004604 File Offset: 0x00002804
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060000CF RID: 207 RVA: 0x0000461C File Offset: 0x0000281C
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x00004634 File Offset: 0x00002834
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x0000464B File Offset: 0x0000284B
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00004653 File Offset: 0x00002853
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x0000465B File Offset: 0x0000285B
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x00004664 File Offset: 0x00002864
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x0000467C File Offset: 0x0000287C
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00004694 File Offset: 0x00002894
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x000046AC File Offset: 0x000028AC
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x000046C3 File Offset: 0x000028C3
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x000046D0 File Offset: 0x000028D0
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060000DA RID: 218 RVA: 0x000046E8 File Offset: 0x000028E8
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060000DB RID: 219 RVA: 0x00004700 File Offset: 0x00002900
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00004718 File Offset: 0x00002918
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00004730 File Offset: 0x00002930
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00004748 File Offset: 0x00002948
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00004754 File Offset: 0x00002954
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x0000476B File Offset: 0x0000296B
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x00004774 File Offset: 0x00002974
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00004780 File Offset: 0x00002980
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00004797 File Offset: 0x00002997
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x0000479F File Offset: 0x0000299F
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x000047A7 File Offset: 0x000029A7
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x000047B0 File Offset: 0x000029B0
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x000047C7 File Offset: 0x000029C7
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x000047D0 File Offset: 0x000029D0
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x000047E7 File Offset: 0x000029E7
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x060000EA RID: 234 RVA: 0x000047F0 File Offset: 0x000029F0
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060000EB RID: 235 RVA: 0x00004808 File Offset: 0x00002A08
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060000EC RID: 236 RVA: 0x00004820 File Offset: 0x00002A20
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x0200000C RID: 12
		public struct Columns
		{
			// Token: 0x040000AB RID: 171
			public static string IdBenh = "id_benh";

			// Token: 0x040000AC RID: 172
			public static string MaBenh = "ma_benh";

			// Token: 0x040000AD RID: 173
			public static string MaLoaibenh = "ma_loaibenh";

			// Token: 0x040000AE RID: 174
			public static string TenBenh = "ten_benh";

			// Token: 0x040000AF RID: 175
			public static string MotaThem = "mota_them";

			// Token: 0x040000B0 RID: 176
			public static string Viettat = "viettat";
		}
	}
}
