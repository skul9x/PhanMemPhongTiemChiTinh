using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000EF RID: 239
	[Serializable]
	public class NoitruDmucBuong : ActiveRecord<NoitruDmucBuong>, IActiveRecord, IRecordBase
	{
		// Token: 0x06001F45 RID: 8005 RVA: 0x0007722C File Offset: 0x0007542C
		public NoitruDmucBuong()
		{
			NoitruDmucBuong.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06001F46 RID: 8006 RVA: 0x0007724B File Offset: 0x0007544B
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06001F47 RID: 8007 RVA: 0x00077258 File Offset: 0x00075458
		public NoitruDmucBuong(bool useDatabaseDefaults)
		{
			NoitruDmucBuong.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06001F48 RID: 8008 RVA: 0x0007728A File Offset: 0x0007548A
		public NoitruDmucBuong(object keyID)
		{
			NoitruDmucBuong.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06001F49 RID: 8009 RVA: 0x000772AA File Offset: 0x000754AA
		public NoitruDmucBuong(string columnName, object columnValue)
		{
			NoitruDmucBuong.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06001F4A RID: 8010 RVA: 0x000772CB File Offset: 0x000754CB
		protected static void SetSQLProps()
		{
			NoitruDmucBuong.GetTableSchema();
		}

		// Token: 0x06001F4B RID: 8011 RVA: 0x000772D4 File Offset: 0x000754D4
		public static Query CreateQuery()
		{
			return new Query(NoitruDmucBuong.Schema);
		}

		// Token: 0x17000C10 RID: 3088
		// (get) Token: 0x06001F4C RID: 8012 RVA: 0x000772F0 File Offset: 0x000754F0
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<NoitruDmucBuong>.BaseSchema == null)
				{
					NoitruDmucBuong.SetSQLProps();
				}
				return RecordBase<NoitruDmucBuong>.BaseSchema;
			}
		}

		// Token: 0x06001F4D RID: 8013 RVA: 0x0007731C File Offset: 0x0007551C
		private static void GetTableSchema()
		{
			if (!RecordBase<NoitruDmucBuong>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("noitru_dmuc_buong", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_buong";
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
				tableColumn2.ColumnName = "ma_buong";
				tableColumn2.DataType = DbType.String;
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
				tableColumn3.ColumnName = "ten_buong";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 50;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "id_khoanoitru";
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
				tableColumn5.ColumnName = "don_gia";
				tableColumn5.DataType = DbType.Int32;
				tableColumn5.MaxLength = 0;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = false;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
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
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "trang_thai";
				tableColumn7.DataType = DbType.Byte;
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
				tableColumn8.ColumnName = "stt_hthi";
				tableColumn8.DataType = DbType.Int16;
				tableColumn8.MaxLength = 0;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = true;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				RecordBase<NoitruDmucBuong>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("noitru_dmuc_buong", table);
			}
		}

		// Token: 0x17000C11 RID: 3089
		// (get) Token: 0x06001F4E RID: 8014 RVA: 0x00077754 File Offset: 0x00075954
		// (set) Token: 0x06001F4F RID: 8015 RVA: 0x00077771 File Offset: 0x00075971
		[XmlAttribute("IdBuong")]
		[Bindable(true)]
		public short IdBuong
		{
			get
			{
				return base.GetColumnValue<short>(NoitruDmucBuong.Columns.IdBuong);
			}
			set
			{
				base.SetColumnValue(NoitruDmucBuong.Columns.IdBuong, value);
			}
		}

		// Token: 0x17000C12 RID: 3090
		// (get) Token: 0x06001F50 RID: 8016 RVA: 0x00077788 File Offset: 0x00075988
		// (set) Token: 0x06001F51 RID: 8017 RVA: 0x000777A5 File Offset: 0x000759A5
		[XmlAttribute("MaBuong")]
		[Bindable(true)]
		public string MaBuong
		{
			get
			{
				return base.GetColumnValue<string>(NoitruDmucBuong.Columns.MaBuong);
			}
			set
			{
				base.SetColumnValue(NoitruDmucBuong.Columns.MaBuong, value);
			}
		}

		// Token: 0x17000C13 RID: 3091
		// (get) Token: 0x06001F52 RID: 8018 RVA: 0x000777B8 File Offset: 0x000759B8
		// (set) Token: 0x06001F53 RID: 8019 RVA: 0x000777D5 File Offset: 0x000759D5
		[XmlAttribute("TenBuong")]
		[Bindable(true)]
		public string TenBuong
		{
			get
			{
				return base.GetColumnValue<string>(NoitruDmucBuong.Columns.TenBuong);
			}
			set
			{
				base.SetColumnValue(NoitruDmucBuong.Columns.TenBuong, value);
			}
		}

		// Token: 0x17000C14 RID: 3092
		// (get) Token: 0x06001F54 RID: 8020 RVA: 0x000777E8 File Offset: 0x000759E8
		// (set) Token: 0x06001F55 RID: 8021 RVA: 0x00077805 File Offset: 0x00075A05
		[XmlAttribute("IdKhoanoitru")]
		[Bindable(true)]
		public short IdKhoanoitru
		{
			get
			{
				return base.GetColumnValue<short>(NoitruDmucBuong.Columns.IdKhoanoitru);
			}
			set
			{
				base.SetColumnValue(NoitruDmucBuong.Columns.IdKhoanoitru, value);
			}
		}

		// Token: 0x17000C15 RID: 3093
		// (get) Token: 0x06001F56 RID: 8022 RVA: 0x0007781C File Offset: 0x00075A1C
		// (set) Token: 0x06001F57 RID: 8023 RVA: 0x00077839 File Offset: 0x00075A39
		[XmlAttribute("DonGia")]
		[Bindable(true)]
		public int DonGia
		{
			get
			{
				return base.GetColumnValue<int>(NoitruDmucBuong.Columns.DonGia);
			}
			set
			{
				base.SetColumnValue(NoitruDmucBuong.Columns.DonGia, value);
			}
		}

		// Token: 0x17000C16 RID: 3094
		// (get) Token: 0x06001F58 RID: 8024 RVA: 0x00077850 File Offset: 0x00075A50
		// (set) Token: 0x06001F59 RID: 8025 RVA: 0x0007786D File Offset: 0x00075A6D
		[XmlAttribute("MotaThem")]
		[Bindable(true)]
		public string MotaThem
		{
			get
			{
				return base.GetColumnValue<string>(NoitruDmucBuong.Columns.MotaThem);
			}
			set
			{
				base.SetColumnValue(NoitruDmucBuong.Columns.MotaThem, value);
			}
		}

		// Token: 0x17000C17 RID: 3095
		// (get) Token: 0x06001F5A RID: 8026 RVA: 0x00077880 File Offset: 0x00075A80
		// (set) Token: 0x06001F5B RID: 8027 RVA: 0x0007789D File Offset: 0x00075A9D
		[XmlAttribute("TrangThai")]
		[Bindable(true)]
		public byte? TrangThai
		{
			get
			{
				return base.GetColumnValue<byte?>(NoitruDmucBuong.Columns.TrangThai);
			}
			set
			{
				base.SetColumnValue(NoitruDmucBuong.Columns.TrangThai, value);
			}
		}

		// Token: 0x17000C18 RID: 3096
		// (get) Token: 0x06001F5C RID: 8028 RVA: 0x000778B4 File Offset: 0x00075AB4
		// (set) Token: 0x06001F5D RID: 8029 RVA: 0x000778D1 File Offset: 0x00075AD1
		[XmlAttribute("SttHthi")]
		[Bindable(true)]
		public short? SttHthi
		{
			get
			{
				return base.GetColumnValue<short?>(NoitruDmucBuong.Columns.SttHthi);
			}
			set
			{
				base.SetColumnValue(NoitruDmucBuong.Columns.SttHthi, value);
			}
		}

		// Token: 0x06001F5E RID: 8030 RVA: 0x000778E8 File Offset: 0x00075AE8
		public static void Insert(string varMaBuong, string varTenBuong, short varIdKhoanoitru, int varDonGia, string varMotaThem, byte? varTrangThai, short? varSttHthi)
		{
			NoitruDmucBuong noitruDmucBuong = new NoitruDmucBuong();
			noitruDmucBuong.MaBuong = varMaBuong;
			noitruDmucBuong.TenBuong = varTenBuong;
			noitruDmucBuong.IdKhoanoitru = varIdKhoanoitru;
			noitruDmucBuong.DonGia = varDonGia;
			noitruDmucBuong.MotaThem = varMotaThem;
			noitruDmucBuong.TrangThai = varTrangThai;
			noitruDmucBuong.SttHthi = varSttHthi;
			if (HttpContext.Current != null)
			{
				noitruDmucBuong.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				noitruDmucBuong.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06001F5F RID: 8031 RVA: 0x00077978 File Offset: 0x00075B78
		public static void Update(short varIdBuong, string varMaBuong, string varTenBuong, short varIdKhoanoitru, int varDonGia, string varMotaThem, byte? varTrangThai, short? varSttHthi)
		{
			NoitruDmucBuong noitruDmucBuong = new NoitruDmucBuong();
			noitruDmucBuong.IdBuong = varIdBuong;
			noitruDmucBuong.MaBuong = varMaBuong;
			noitruDmucBuong.TenBuong = varTenBuong;
			noitruDmucBuong.IdKhoanoitru = varIdKhoanoitru;
			noitruDmucBuong.DonGia = varDonGia;
			noitruDmucBuong.MotaThem = varMotaThem;
			noitruDmucBuong.TrangThai = varTrangThai;
			noitruDmucBuong.SttHthi = varSttHthi;
			noitruDmucBuong.IsNew = false;
			if (HttpContext.Current != null)
			{
				noitruDmucBuong.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				noitruDmucBuong.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000C19 RID: 3097
		// (get) Token: 0x06001F60 RID: 8032 RVA: 0x00077A18 File Offset: 0x00075C18
		public static TableSchema.TableColumn IdBuongColumn
		{
			get
			{
				return NoitruDmucBuong.Schema.Columns[0];
			}
		}

		// Token: 0x17000C1A RID: 3098
		// (get) Token: 0x06001F61 RID: 8033 RVA: 0x00077A3C File Offset: 0x00075C3C
		public static TableSchema.TableColumn MaBuongColumn
		{
			get
			{
				return NoitruDmucBuong.Schema.Columns[1];
			}
		}

		// Token: 0x17000C1B RID: 3099
		// (get) Token: 0x06001F62 RID: 8034 RVA: 0x00077A60 File Offset: 0x00075C60
		public static TableSchema.TableColumn TenBuongColumn
		{
			get
			{
				return NoitruDmucBuong.Schema.Columns[2];
			}
		}

		// Token: 0x17000C1C RID: 3100
		// (get) Token: 0x06001F63 RID: 8035 RVA: 0x00077A84 File Offset: 0x00075C84
		public static TableSchema.TableColumn IdKhoanoitruColumn
		{
			get
			{
				return NoitruDmucBuong.Schema.Columns[3];
			}
		}

		// Token: 0x17000C1D RID: 3101
		// (get) Token: 0x06001F64 RID: 8036 RVA: 0x00077AA8 File Offset: 0x00075CA8
		public static TableSchema.TableColumn DonGiaColumn
		{
			get
			{
				return NoitruDmucBuong.Schema.Columns[4];
			}
		}

		// Token: 0x17000C1E RID: 3102
		// (get) Token: 0x06001F65 RID: 8037 RVA: 0x00077ACC File Offset: 0x00075CCC
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return NoitruDmucBuong.Schema.Columns[5];
			}
		}

		// Token: 0x17000C1F RID: 3103
		// (get) Token: 0x06001F66 RID: 8038 RVA: 0x00077AF0 File Offset: 0x00075CF0
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return NoitruDmucBuong.Schema.Columns[6];
			}
		}

		// Token: 0x17000C20 RID: 3104
		// (get) Token: 0x06001F67 RID: 8039 RVA: 0x00077B14 File Offset: 0x00075D14
		public static TableSchema.TableColumn SttHthiColumn
		{
			get
			{
				return NoitruDmucBuong.Schema.Columns[7];
			}
		}

		// Token: 0x06001F68 RID: 8040 RVA: 0x00077B38 File Offset: 0x00075D38
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06001F69 RID: 8041 RVA: 0x00077B50 File Offset: 0x00075D50
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06001F6A RID: 8042 RVA: 0x00077B68 File Offset: 0x00075D68
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06001F6B RID: 8043 RVA: 0x00077B70 File Offset: 0x00075D70
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001F6C RID: 8044 RVA: 0x00077B79 File Offset: 0x00075D79
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001F6D RID: 8045 RVA: 0x00077B82 File Offset: 0x00075D82
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001F6E RID: 8046 RVA: 0x00077B8C File Offset: 0x00075D8C
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06001F6F RID: 8047 RVA: 0x00077BA4 File Offset: 0x00075DA4
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06001F70 RID: 8048 RVA: 0x00077BBC File Offset: 0x00075DBC
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06001F71 RID: 8049 RVA: 0x00077BD4 File Offset: 0x00075DD4
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06001F72 RID: 8050 RVA: 0x00077BEC File Offset: 0x00075DEC
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06001F73 RID: 8051 RVA: 0x00077C04 File Offset: 0x00075E04
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06001F74 RID: 8052 RVA: 0x00077C1B File Offset: 0x00075E1B
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06001F75 RID: 8053 RVA: 0x00077C23 File Offset: 0x00075E23
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06001F76 RID: 8054 RVA: 0x00077C2B File Offset: 0x00075E2B
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06001F77 RID: 8055 RVA: 0x00077C34 File Offset: 0x00075E34
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06001F78 RID: 8056 RVA: 0x00077C4C File Offset: 0x00075E4C
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06001F79 RID: 8057 RVA: 0x00077C64 File Offset: 0x00075E64
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06001F7A RID: 8058 RVA: 0x00077C7C File Offset: 0x00075E7C
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06001F7B RID: 8059 RVA: 0x00077C93 File Offset: 0x00075E93
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06001F7C RID: 8060 RVA: 0x00077CA0 File Offset: 0x00075EA0
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06001F7D RID: 8061 RVA: 0x00077CB8 File Offset: 0x00075EB8
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06001F7E RID: 8062 RVA: 0x00077CD0 File Offset: 0x00075ED0
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06001F7F RID: 8063 RVA: 0x00077CE8 File Offset: 0x00075EE8
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06001F80 RID: 8064 RVA: 0x00077D00 File Offset: 0x00075F00
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06001F81 RID: 8065 RVA: 0x00077D18 File Offset: 0x00075F18
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06001F82 RID: 8066 RVA: 0x00077D24 File Offset: 0x00075F24
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06001F83 RID: 8067 RVA: 0x00077D3B File Offset: 0x00075F3B
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06001F84 RID: 8068 RVA: 0x00077D44 File Offset: 0x00075F44
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06001F85 RID: 8069 RVA: 0x00077D50 File Offset: 0x00075F50
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06001F86 RID: 8070 RVA: 0x00077D67 File Offset: 0x00075F67
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06001F87 RID: 8071 RVA: 0x00077D6F File Offset: 0x00075F6F
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06001F88 RID: 8072 RVA: 0x00077D77 File Offset: 0x00075F77
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06001F89 RID: 8073 RVA: 0x00077D80 File Offset: 0x00075F80
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06001F8A RID: 8074 RVA: 0x00077D97 File Offset: 0x00075F97
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06001F8B RID: 8075 RVA: 0x00077DA0 File Offset: 0x00075FA0
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06001F8C RID: 8076 RVA: 0x00077DB7 File Offset: 0x00075FB7
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06001F8D RID: 8077 RVA: 0x00077DC0 File Offset: 0x00075FC0
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06001F8E RID: 8078 RVA: 0x00077DD8 File Offset: 0x00075FD8
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06001F8F RID: 8079 RVA: 0x00077DF0 File Offset: 0x00075FF0
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020000F0 RID: 240
		public struct Columns
		{
			// Token: 0x040006A2 RID: 1698
			public static string IdBuong = "id_buong";

			// Token: 0x040006A3 RID: 1699
			public static string MaBuong = "ma_buong";

			// Token: 0x040006A4 RID: 1700
			public static string TenBuong = "ten_buong";

			// Token: 0x040006A5 RID: 1701
			public static string IdKhoanoitru = "id_khoanoitru";

			// Token: 0x040006A6 RID: 1702
			public static string DonGia = "don_gia";

			// Token: 0x040006A7 RID: 1703
			public static string MotaThem = "mota_them";

			// Token: 0x040006A8 RID: 1704
			public static string TrangThai = "trang_thai";

			// Token: 0x040006A9 RID: 1705
			public static string SttHthi = "stt_hthi";
		}
	}
}
