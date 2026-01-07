using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000072 RID: 114
	[Serializable]
	public class DmucNhomcanlamsangChitiet : ActiveRecord<DmucNhomcanlamsangChitiet>, IActiveRecord, IRecordBase
	{
		// Token: 0x06000B21 RID: 2849 RVA: 0x000252A4 File Offset: 0x000234A4
		public DmucNhomcanlamsangChitiet()
		{
			DmucNhomcanlamsangChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06000B22 RID: 2850 RVA: 0x000252C3 File Offset: 0x000234C3
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06000B23 RID: 2851 RVA: 0x000252D0 File Offset: 0x000234D0
		public DmucNhomcanlamsangChitiet(bool useDatabaseDefaults)
		{
			DmucNhomcanlamsangChitiet.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06000B24 RID: 2852 RVA: 0x00025302 File Offset: 0x00023502
		public DmucNhomcanlamsangChitiet(object keyID)
		{
			DmucNhomcanlamsangChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06000B25 RID: 2853 RVA: 0x00025322 File Offset: 0x00023522
		public DmucNhomcanlamsangChitiet(string columnName, object columnValue)
		{
			DmucNhomcanlamsangChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06000B26 RID: 2854 RVA: 0x00025343 File Offset: 0x00023543
		protected static void SetSQLProps()
		{
			DmucNhomcanlamsangChitiet.GetTableSchema();
		}

		// Token: 0x06000B27 RID: 2855 RVA: 0x0002534C File Offset: 0x0002354C
		public static Query CreateQuery()
		{
			return new Query(DmucNhomcanlamsangChitiet.Schema);
		}

		// Token: 0x17000396 RID: 918
		// (get) Token: 0x06000B28 RID: 2856 RVA: 0x00025368 File Offset: 0x00023568
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<DmucNhomcanlamsangChitiet>.BaseSchema == null)
				{
					DmucNhomcanlamsangChitiet.SetSQLProps();
				}
				return RecordBase<DmucNhomcanlamsangChitiet>.BaseSchema;
			}
		}

		// Token: 0x06000B29 RID: 2857 RVA: 0x00025394 File Offset: 0x00023594
		private static void GetTableSchema()
		{
			if (!RecordBase<DmucNhomcanlamsangChitiet>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("dmuc_nhomcanlamsang_chitiet", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_chitiet";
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
				tableColumn2.ColumnName = "id_nhom";
				tableColumn2.DataType = DbType.Int16;
				tableColumn2.MaxLength = 0;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "id_dichvu";
				tableColumn3.DataType = DbType.Int32;
				tableColumn3.MaxLength = 0;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "id_chitietdichvu";
				tableColumn4.DataType = DbType.Int32;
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
				tableColumn5.ColumnName = "so_luong";
				tableColumn5.DataType = DbType.Int32;
				tableColumn5.MaxLength = 0;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = false;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "((1))";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "nguoi_tao";
				tableColumn6.DataType = DbType.String;
				tableColumn6.MaxLength = 30;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = false;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "ngay_tao";
				tableColumn7.DataType = DbType.DateTime;
				tableColumn7.MaxLength = 0;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = false;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				RecordBase<DmucNhomcanlamsangChitiet>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("dmuc_nhomcanlamsang_chitiet", table);
			}
		}

		// Token: 0x17000397 RID: 919
		// (get) Token: 0x06000B2A RID: 2858 RVA: 0x0002574C File Offset: 0x0002394C
		// (set) Token: 0x06000B2B RID: 2859 RVA: 0x00025769 File Offset: 0x00023969
		[XmlAttribute("IdChitiet")]
		[Bindable(true)]
		public int IdChitiet
		{
			get
			{
				return base.GetColumnValue<int>(DmucNhomcanlamsangChitiet.Columns.IdChitiet);
			}
			set
			{
				base.SetColumnValue(DmucNhomcanlamsangChitiet.Columns.IdChitiet, value);
			}
		}

		// Token: 0x17000398 RID: 920
		// (get) Token: 0x06000B2C RID: 2860 RVA: 0x00025780 File Offset: 0x00023980
		// (set) Token: 0x06000B2D RID: 2861 RVA: 0x0002579D File Offset: 0x0002399D
		[Bindable(true)]
		[XmlAttribute("IdNhom")]
		public short IdNhom
		{
			get
			{
				return base.GetColumnValue<short>(DmucNhomcanlamsangChitiet.Columns.IdNhom);
			}
			set
			{
				base.SetColumnValue(DmucNhomcanlamsangChitiet.Columns.IdNhom, value);
			}
		}

		// Token: 0x17000399 RID: 921
		// (get) Token: 0x06000B2E RID: 2862 RVA: 0x000257B4 File Offset: 0x000239B4
		// (set) Token: 0x06000B2F RID: 2863 RVA: 0x000257D1 File Offset: 0x000239D1
		[XmlAttribute("IdDichvu")]
		[Bindable(true)]
		public int IdDichvu
		{
			get
			{
				return base.GetColumnValue<int>(DmucNhomcanlamsangChitiet.Columns.IdDichvu);
			}
			set
			{
				base.SetColumnValue(DmucNhomcanlamsangChitiet.Columns.IdDichvu, value);
			}
		}

		// Token: 0x1700039A RID: 922
		// (get) Token: 0x06000B30 RID: 2864 RVA: 0x000257E8 File Offset: 0x000239E8
		// (set) Token: 0x06000B31 RID: 2865 RVA: 0x00025805 File Offset: 0x00023A05
		[XmlAttribute("IdChitietdichvu")]
		[Bindable(true)]
		public int IdChitietdichvu
		{
			get
			{
				return base.GetColumnValue<int>(DmucNhomcanlamsangChitiet.Columns.IdChitietdichvu);
			}
			set
			{
				base.SetColumnValue(DmucNhomcanlamsangChitiet.Columns.IdChitietdichvu, value);
			}
		}

		// Token: 0x1700039B RID: 923
		// (get) Token: 0x06000B32 RID: 2866 RVA: 0x0002581C File Offset: 0x00023A1C
		// (set) Token: 0x06000B33 RID: 2867 RVA: 0x00025839 File Offset: 0x00023A39
		[Bindable(true)]
		[XmlAttribute("SoLuong")]
		public int SoLuong
		{
			get
			{
				return base.GetColumnValue<int>(DmucNhomcanlamsangChitiet.Columns.SoLuong);
			}
			set
			{
				base.SetColumnValue(DmucNhomcanlamsangChitiet.Columns.SoLuong, value);
			}
		}

		// Token: 0x1700039C RID: 924
		// (get) Token: 0x06000B34 RID: 2868 RVA: 0x00025850 File Offset: 0x00023A50
		// (set) Token: 0x06000B35 RID: 2869 RVA: 0x0002586D File Offset: 0x00023A6D
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(DmucNhomcanlamsangChitiet.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(DmucNhomcanlamsangChitiet.Columns.NguoiTao, value);
			}
		}

		// Token: 0x1700039D RID: 925
		// (get) Token: 0x06000B36 RID: 2870 RVA: 0x00025880 File Offset: 0x00023A80
		// (set) Token: 0x06000B37 RID: 2871 RVA: 0x0002589D File Offset: 0x00023A9D
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
		public DateTime NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime>(DmucNhomcanlamsangChitiet.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(DmucNhomcanlamsangChitiet.Columns.NgayTao, value);
			}
		}

		// Token: 0x06000B38 RID: 2872 RVA: 0x000258B4 File Offset: 0x00023AB4
		public static void Insert(short varIdNhom, int varIdDichvu, int varIdChitietdichvu, int varSoLuong, string varNguoiTao, DateTime varNgayTao)
		{
			DmucNhomcanlamsangChitiet dmucNhomcanlamsangChitiet = new DmucNhomcanlamsangChitiet();
			dmucNhomcanlamsangChitiet.IdNhom = varIdNhom;
			dmucNhomcanlamsangChitiet.IdDichvu = varIdDichvu;
			dmucNhomcanlamsangChitiet.IdChitietdichvu = varIdChitietdichvu;
			dmucNhomcanlamsangChitiet.SoLuong = varSoLuong;
			dmucNhomcanlamsangChitiet.NguoiTao = varNguoiTao;
			dmucNhomcanlamsangChitiet.NgayTao = varNgayTao;
			if (HttpContext.Current != null)
			{
				dmucNhomcanlamsangChitiet.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucNhomcanlamsangChitiet.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06000B39 RID: 2873 RVA: 0x0002593C File Offset: 0x00023B3C
		public static void Update(int varIdChitiet, short varIdNhom, int varIdDichvu, int varIdChitietdichvu, int varSoLuong, string varNguoiTao, DateTime varNgayTao)
		{
			DmucNhomcanlamsangChitiet dmucNhomcanlamsangChitiet = new DmucNhomcanlamsangChitiet();
			dmucNhomcanlamsangChitiet.IdChitiet = varIdChitiet;
			dmucNhomcanlamsangChitiet.IdNhom = varIdNhom;
			dmucNhomcanlamsangChitiet.IdDichvu = varIdDichvu;
			dmucNhomcanlamsangChitiet.IdChitietdichvu = varIdChitietdichvu;
			dmucNhomcanlamsangChitiet.SoLuong = varSoLuong;
			dmucNhomcanlamsangChitiet.NguoiTao = varNguoiTao;
			dmucNhomcanlamsangChitiet.NgayTao = varNgayTao;
			dmucNhomcanlamsangChitiet.IsNew = false;
			if (HttpContext.Current != null)
			{
				dmucNhomcanlamsangChitiet.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucNhomcanlamsangChitiet.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x1700039E RID: 926
		// (get) Token: 0x06000B3A RID: 2874 RVA: 0x000259D4 File Offset: 0x00023BD4
		public static TableSchema.TableColumn IdChitietColumn
		{
			get
			{
				return DmucNhomcanlamsangChitiet.Schema.Columns[0];
			}
		}

		// Token: 0x1700039F RID: 927
		// (get) Token: 0x06000B3B RID: 2875 RVA: 0x000259F8 File Offset: 0x00023BF8
		public static TableSchema.TableColumn IdNhomColumn
		{
			get
			{
				return DmucNhomcanlamsangChitiet.Schema.Columns[1];
			}
		}

		// Token: 0x170003A0 RID: 928
		// (get) Token: 0x06000B3C RID: 2876 RVA: 0x00025A1C File Offset: 0x00023C1C
		public static TableSchema.TableColumn IdDichvuColumn
		{
			get
			{
				return DmucNhomcanlamsangChitiet.Schema.Columns[2];
			}
		}

		// Token: 0x170003A1 RID: 929
		// (get) Token: 0x06000B3D RID: 2877 RVA: 0x00025A40 File Offset: 0x00023C40
		public static TableSchema.TableColumn IdChitietdichvuColumn
		{
			get
			{
				return DmucNhomcanlamsangChitiet.Schema.Columns[3];
			}
		}

		// Token: 0x170003A2 RID: 930
		// (get) Token: 0x06000B3E RID: 2878 RVA: 0x00025A64 File Offset: 0x00023C64
		public static TableSchema.TableColumn SoLuongColumn
		{
			get
			{
				return DmucNhomcanlamsangChitiet.Schema.Columns[4];
			}
		}

		// Token: 0x170003A3 RID: 931
		// (get) Token: 0x06000B3F RID: 2879 RVA: 0x00025A88 File Offset: 0x00023C88
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return DmucNhomcanlamsangChitiet.Schema.Columns[5];
			}
		}

		// Token: 0x170003A4 RID: 932
		// (get) Token: 0x06000B40 RID: 2880 RVA: 0x00025AAC File Offset: 0x00023CAC
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return DmucNhomcanlamsangChitiet.Schema.Columns[6];
			}
		}

		// Token: 0x06000B41 RID: 2881 RVA: 0x00025AD0 File Offset: 0x00023CD0
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06000B42 RID: 2882 RVA: 0x00025AE8 File Offset: 0x00023CE8
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06000B43 RID: 2883 RVA: 0x00025B00 File Offset: 0x00023D00
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06000B44 RID: 2884 RVA: 0x00025B08 File Offset: 0x00023D08
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000B45 RID: 2885 RVA: 0x00025B11 File Offset: 0x00023D11
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000B46 RID: 2886 RVA: 0x00025B1A File Offset: 0x00023D1A
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000B47 RID: 2887 RVA: 0x00025B24 File Offset: 0x00023D24
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06000B48 RID: 2888 RVA: 0x00025B3C File Offset: 0x00023D3C
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06000B49 RID: 2889 RVA: 0x00025B54 File Offset: 0x00023D54
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06000B4A RID: 2890 RVA: 0x00025B6C File Offset: 0x00023D6C
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06000B4B RID: 2891 RVA: 0x00025B84 File Offset: 0x00023D84
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06000B4C RID: 2892 RVA: 0x00025B9C File Offset: 0x00023D9C
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06000B4D RID: 2893 RVA: 0x00025BB3 File Offset: 0x00023DB3
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06000B4E RID: 2894 RVA: 0x00025BBB File Offset: 0x00023DBB
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06000B4F RID: 2895 RVA: 0x00025BC3 File Offset: 0x00023DC3
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06000B50 RID: 2896 RVA: 0x00025BCC File Offset: 0x00023DCC
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06000B51 RID: 2897 RVA: 0x00025BE4 File Offset: 0x00023DE4
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06000B52 RID: 2898 RVA: 0x00025BFC File Offset: 0x00023DFC
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06000B53 RID: 2899 RVA: 0x00025C14 File Offset: 0x00023E14
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06000B54 RID: 2900 RVA: 0x00025C2B File Offset: 0x00023E2B
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06000B55 RID: 2901 RVA: 0x00025C38 File Offset: 0x00023E38
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06000B56 RID: 2902 RVA: 0x00025C50 File Offset: 0x00023E50
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06000B57 RID: 2903 RVA: 0x00025C68 File Offset: 0x00023E68
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06000B58 RID: 2904 RVA: 0x00025C80 File Offset: 0x00023E80
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06000B59 RID: 2905 RVA: 0x00025C98 File Offset: 0x00023E98
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06000B5A RID: 2906 RVA: 0x00025CB0 File Offset: 0x00023EB0
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06000B5B RID: 2907 RVA: 0x00025CBC File Offset: 0x00023EBC
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06000B5C RID: 2908 RVA: 0x00025CD3 File Offset: 0x00023ED3
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06000B5D RID: 2909 RVA: 0x00025CDC File Offset: 0x00023EDC
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06000B5E RID: 2910 RVA: 0x00025CE8 File Offset: 0x00023EE8
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06000B5F RID: 2911 RVA: 0x00025CFF File Offset: 0x00023EFF
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06000B60 RID: 2912 RVA: 0x00025D07 File Offset: 0x00023F07
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06000B61 RID: 2913 RVA: 0x00025D0F File Offset: 0x00023F0F
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06000B62 RID: 2914 RVA: 0x00025D18 File Offset: 0x00023F18
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06000B63 RID: 2915 RVA: 0x00025D2F File Offset: 0x00023F2F
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06000B64 RID: 2916 RVA: 0x00025D38 File Offset: 0x00023F38
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06000B65 RID: 2917 RVA: 0x00025D4F File Offset: 0x00023F4F
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06000B66 RID: 2918 RVA: 0x00025D58 File Offset: 0x00023F58
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06000B67 RID: 2919 RVA: 0x00025D70 File Offset: 0x00023F70
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06000B68 RID: 2920 RVA: 0x00025D88 File Offset: 0x00023F88
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000073 RID: 115
		public struct Columns
		{
			// Token: 0x04000261 RID: 609
			public static string IdChitiet = "id_chitiet";

			// Token: 0x04000262 RID: 610
			public static string IdNhom = "id_nhom";

			// Token: 0x04000263 RID: 611
			public static string IdDichvu = "id_dichvu";

			// Token: 0x04000264 RID: 612
			public static string IdChitietdichvu = "id_chitietdichvu";

			// Token: 0x04000265 RID: 613
			public static string SoLuong = "so_luong";

			// Token: 0x04000266 RID: 614
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000267 RID: 615
			public static string NgayTao = "ngay_tao";
		}
	}
}
