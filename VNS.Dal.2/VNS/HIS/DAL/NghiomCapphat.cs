using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000163 RID: 355
	[Serializable]
	public class NghiomCapphat : ActiveRecord<NghiomCapphat>, IActiveRecord, IRecordBase
	{
		// Token: 0x06003081 RID: 12417 RVA: 0x000B9EB4 File Offset: 0x000B80B4
		public NghiomCapphat()
		{
			NghiomCapphat.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06003082 RID: 12418 RVA: 0x000B9ED3 File Offset: 0x000B80D3
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06003083 RID: 12419 RVA: 0x000B9EE0 File Offset: 0x000B80E0
		public NghiomCapphat(bool useDatabaseDefaults)
		{
			NghiomCapphat.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06003084 RID: 12420 RVA: 0x000B9F12 File Offset: 0x000B8112
		public NghiomCapphat(object keyID)
		{
			NghiomCapphat.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06003085 RID: 12421 RVA: 0x000B9F32 File Offset: 0x000B8132
		public NghiomCapphat(string columnName, object columnValue)
		{
			NghiomCapphat.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06003086 RID: 12422 RVA: 0x000B9F53 File Offset: 0x000B8153
		protected static void SetSQLProps()
		{
			NghiomCapphat.GetTableSchema();
		}

		// Token: 0x06003087 RID: 12423 RVA: 0x000B9F5C File Offset: 0x000B815C
		public static Query CreateQuery()
		{
			return new Query(NghiomCapphat.Schema);
		}

		// Token: 0x17001314 RID: 4884
		// (get) Token: 0x06003088 RID: 12424 RVA: 0x000B9F78 File Offset: 0x000B8178
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<NghiomCapphat>.BaseSchema == null)
				{
					NghiomCapphat.SetSQLProps();
				}
				return RecordBase<NghiomCapphat>.BaseSchema;
			}
		}

		// Token: 0x06003089 RID: 12425 RVA: 0x000B9FA4 File Offset: 0x000B81A4
		private static void GetTableSchema()
		{
			if (!RecordBase<NghiomCapphat>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("nghiom_capphat", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_capphat";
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
				tableColumn2.ColumnName = "id_mau";
				tableColumn2.DataType = DbType.Int64;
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
				tableColumn3.ColumnName = "ma_nhanvien";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 30;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "mau_nghiom";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 15;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "ki_hieu";
				tableColumn5.DataType = DbType.String;
				tableColumn5.MaxLength = 10;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = false;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "ma_quyen";
				tableColumn6.DataType = DbType.String;
				tableColumn6.MaxLength = 15;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = false;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "serie_dau";
				tableColumn7.DataType = DbType.String;
				tableColumn7.MaxLength = 10;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = false;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "serie_cuoi";
				tableColumn8.DataType = DbType.String;
				tableColumn8.MaxLength = 10;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = false;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "serie_hientai";
				tableColumn9.DataType = DbType.String;
				tableColumn9.MaxLength = 10;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = false;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "ngay_capphat";
				tableColumn10.DataType = DbType.DateTime;
				tableColumn10.MaxLength = 0;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = false;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "trang_thai";
				tableColumn11.DataType = DbType.Int16;
				tableColumn11.MaxLength = 0;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = false;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				RecordBase<NghiomCapphat>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("nghiom_capphat", table);
			}
		}

		// Token: 0x17001315 RID: 4885
		// (get) Token: 0x0600308A RID: 12426 RVA: 0x000BA554 File Offset: 0x000B8754
		// (set) Token: 0x0600308B RID: 12427 RVA: 0x000BA571 File Offset: 0x000B8771
		[Bindable(true)]
		[XmlAttribute("IdCapphat")]
		public int IdCapphat
		{
			get
			{
				return base.GetColumnValue<int>(NghiomCapphat.Columns.IdCapphat);
			}
			set
			{
				base.SetColumnValue(NghiomCapphat.Columns.IdCapphat, value);
			}
		}

		// Token: 0x17001316 RID: 4886
		// (get) Token: 0x0600308C RID: 12428 RVA: 0x000BA588 File Offset: 0x000B8788
		// (set) Token: 0x0600308D RID: 12429 RVA: 0x000BA5A5 File Offset: 0x000B87A5
		[XmlAttribute("IdMau")]
		[Bindable(true)]
		public long IdMau
		{
			get
			{
				return base.GetColumnValue<long>(NghiomCapphat.Columns.IdMau);
			}
			set
			{
				base.SetColumnValue(NghiomCapphat.Columns.IdMau, value);
			}
		}

		// Token: 0x17001317 RID: 4887
		// (get) Token: 0x0600308E RID: 12430 RVA: 0x000BA5BC File Offset: 0x000B87BC
		// (set) Token: 0x0600308F RID: 12431 RVA: 0x000BA5D9 File Offset: 0x000B87D9
		[Bindable(true)]
		[XmlAttribute("MaNhanvien")]
		public string MaNhanvien
		{
			get
			{
				return base.GetColumnValue<string>(NghiomCapphat.Columns.MaNhanvien);
			}
			set
			{
				base.SetColumnValue(NghiomCapphat.Columns.MaNhanvien, value);
			}
		}

		// Token: 0x17001318 RID: 4888
		// (get) Token: 0x06003090 RID: 12432 RVA: 0x000BA5EC File Offset: 0x000B87EC
		// (set) Token: 0x06003091 RID: 12433 RVA: 0x000BA609 File Offset: 0x000B8809
		[Bindable(true)]
		[XmlAttribute("MauNghiom")]
		public string MauNghiom
		{
			get
			{
				return base.GetColumnValue<string>(NghiomCapphat.Columns.MauNghiom);
			}
			set
			{
				base.SetColumnValue(NghiomCapphat.Columns.MauNghiom, value);
			}
		}

		// Token: 0x17001319 RID: 4889
		// (get) Token: 0x06003092 RID: 12434 RVA: 0x000BA61C File Offset: 0x000B881C
		// (set) Token: 0x06003093 RID: 12435 RVA: 0x000BA639 File Offset: 0x000B8839
		[Bindable(true)]
		[XmlAttribute("KiHieu")]
		public string KiHieu
		{
			get
			{
				return base.GetColumnValue<string>(NghiomCapphat.Columns.KiHieu);
			}
			set
			{
				base.SetColumnValue(NghiomCapphat.Columns.KiHieu, value);
			}
		}

		// Token: 0x1700131A RID: 4890
		// (get) Token: 0x06003094 RID: 12436 RVA: 0x000BA64C File Offset: 0x000B884C
		// (set) Token: 0x06003095 RID: 12437 RVA: 0x000BA669 File Offset: 0x000B8869
		[XmlAttribute("MaQuyen")]
		[Bindable(true)]
		public string MaQuyen
		{
			get
			{
				return base.GetColumnValue<string>(NghiomCapphat.Columns.MaQuyen);
			}
			set
			{
				base.SetColumnValue(NghiomCapphat.Columns.MaQuyen, value);
			}
		}

		// Token: 0x1700131B RID: 4891
		// (get) Token: 0x06003096 RID: 12438 RVA: 0x000BA67C File Offset: 0x000B887C
		// (set) Token: 0x06003097 RID: 12439 RVA: 0x000BA699 File Offset: 0x000B8899
		[XmlAttribute("SerieDau")]
		[Bindable(true)]
		public string SerieDau
		{
			get
			{
				return base.GetColumnValue<string>(NghiomCapphat.Columns.SerieDau);
			}
			set
			{
				base.SetColumnValue(NghiomCapphat.Columns.SerieDau, value);
			}
		}

		// Token: 0x1700131C RID: 4892
		// (get) Token: 0x06003098 RID: 12440 RVA: 0x000BA6AC File Offset: 0x000B88AC
		// (set) Token: 0x06003099 RID: 12441 RVA: 0x000BA6C9 File Offset: 0x000B88C9
		[Bindable(true)]
		[XmlAttribute("SerieCuoi")]
		public string SerieCuoi
		{
			get
			{
				return base.GetColumnValue<string>(NghiomCapphat.Columns.SerieCuoi);
			}
			set
			{
				base.SetColumnValue(NghiomCapphat.Columns.SerieCuoi, value);
			}
		}

		// Token: 0x1700131D RID: 4893
		// (get) Token: 0x0600309A RID: 12442 RVA: 0x000BA6DC File Offset: 0x000B88DC
		// (set) Token: 0x0600309B RID: 12443 RVA: 0x000BA6F9 File Offset: 0x000B88F9
		[XmlAttribute("SerieHientai")]
		[Bindable(true)]
		public string SerieHientai
		{
			get
			{
				return base.GetColumnValue<string>(NghiomCapphat.Columns.SerieHientai);
			}
			set
			{
				base.SetColumnValue(NghiomCapphat.Columns.SerieHientai, value);
			}
		}

		// Token: 0x1700131E RID: 4894
		// (get) Token: 0x0600309C RID: 12444 RVA: 0x000BA70C File Offset: 0x000B890C
		// (set) Token: 0x0600309D RID: 12445 RVA: 0x000BA729 File Offset: 0x000B8929
		[Bindable(true)]
		[XmlAttribute("NgayCapphat")]
		public DateTime NgayCapphat
		{
			get
			{
				return base.GetColumnValue<DateTime>(NghiomCapphat.Columns.NgayCapphat);
			}
			set
			{
				base.SetColumnValue(NghiomCapphat.Columns.NgayCapphat, value);
			}
		}

		// Token: 0x1700131F RID: 4895
		// (get) Token: 0x0600309E RID: 12446 RVA: 0x000BA740 File Offset: 0x000B8940
		// (set) Token: 0x0600309F RID: 12447 RVA: 0x000BA75D File Offset: 0x000B895D
		[Bindable(true)]
		[XmlAttribute("TrangThai")]
		public short TrangThai
		{
			get
			{
				return base.GetColumnValue<short>(NghiomCapphat.Columns.TrangThai);
			}
			set
			{
				base.SetColumnValue(NghiomCapphat.Columns.TrangThai, value);
			}
		}

		// Token: 0x060030A0 RID: 12448 RVA: 0x000BA774 File Offset: 0x000B8974
		public static void Insert(long varIdMau, string varMaNhanvien, string varMauNghiom, string varKiHieu, string varMaQuyen, string varSerieDau, string varSerieCuoi, string varSerieHientai, DateTime varNgayCapphat, short varTrangThai)
		{
			NghiomCapphat nghiomCapphat = new NghiomCapphat();
			nghiomCapphat.IdMau = varIdMau;
			nghiomCapphat.MaNhanvien = varMaNhanvien;
			nghiomCapphat.MauNghiom = varMauNghiom;
			nghiomCapphat.KiHieu = varKiHieu;
			nghiomCapphat.MaQuyen = varMaQuyen;
			nghiomCapphat.SerieDau = varSerieDau;
			nghiomCapphat.SerieCuoi = varSerieCuoi;
			nghiomCapphat.SerieHientai = varSerieHientai;
			nghiomCapphat.NgayCapphat = varNgayCapphat;
			nghiomCapphat.TrangThai = varTrangThai;
			if (HttpContext.Current != null)
			{
				nghiomCapphat.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				nghiomCapphat.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x060030A1 RID: 12449 RVA: 0x000BA820 File Offset: 0x000B8A20
		public static void Update(int varIdCapphat, long varIdMau, string varMaNhanvien, string varMauNghiom, string varKiHieu, string varMaQuyen, string varSerieDau, string varSerieCuoi, string varSerieHientai, DateTime varNgayCapphat, short varTrangThai)
		{
			NghiomCapphat nghiomCapphat = new NghiomCapphat();
			nghiomCapphat.IdCapphat = varIdCapphat;
			nghiomCapphat.IdMau = varIdMau;
			nghiomCapphat.MaNhanvien = varMaNhanvien;
			nghiomCapphat.MauNghiom = varMauNghiom;
			nghiomCapphat.KiHieu = varKiHieu;
			nghiomCapphat.MaQuyen = varMaQuyen;
			nghiomCapphat.SerieDau = varSerieDau;
			nghiomCapphat.SerieCuoi = varSerieCuoi;
			nghiomCapphat.SerieHientai = varSerieHientai;
			nghiomCapphat.NgayCapphat = varNgayCapphat;
			nghiomCapphat.TrangThai = varTrangThai;
			nghiomCapphat.IsNew = false;
			if (HttpContext.Current != null)
			{
				nghiomCapphat.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				nghiomCapphat.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17001320 RID: 4896
		// (get) Token: 0x060030A2 RID: 12450 RVA: 0x000BA8DC File Offset: 0x000B8ADC
		public static TableSchema.TableColumn IdCapphatColumn
		{
			get
			{
				return NghiomCapphat.Schema.Columns[0];
			}
		}

		// Token: 0x17001321 RID: 4897
		// (get) Token: 0x060030A3 RID: 12451 RVA: 0x000BA900 File Offset: 0x000B8B00
		public static TableSchema.TableColumn IdMauColumn
		{
			get
			{
				return NghiomCapphat.Schema.Columns[1];
			}
		}

		// Token: 0x17001322 RID: 4898
		// (get) Token: 0x060030A4 RID: 12452 RVA: 0x000BA924 File Offset: 0x000B8B24
		public static TableSchema.TableColumn MaNhanvienColumn
		{
			get
			{
				return NghiomCapphat.Schema.Columns[2];
			}
		}

		// Token: 0x17001323 RID: 4899
		// (get) Token: 0x060030A5 RID: 12453 RVA: 0x000BA948 File Offset: 0x000B8B48
		public static TableSchema.TableColumn MauNghiomColumn
		{
			get
			{
				return NghiomCapphat.Schema.Columns[3];
			}
		}

		// Token: 0x17001324 RID: 4900
		// (get) Token: 0x060030A6 RID: 12454 RVA: 0x000BA96C File Offset: 0x000B8B6C
		public static TableSchema.TableColumn KiHieuColumn
		{
			get
			{
				return NghiomCapphat.Schema.Columns[4];
			}
		}

		// Token: 0x17001325 RID: 4901
		// (get) Token: 0x060030A7 RID: 12455 RVA: 0x000BA990 File Offset: 0x000B8B90
		public static TableSchema.TableColumn MaQuyenColumn
		{
			get
			{
				return NghiomCapphat.Schema.Columns[5];
			}
		}

		// Token: 0x17001326 RID: 4902
		// (get) Token: 0x060030A8 RID: 12456 RVA: 0x000BA9B4 File Offset: 0x000B8BB4
		public static TableSchema.TableColumn SerieDauColumn
		{
			get
			{
				return NghiomCapphat.Schema.Columns[6];
			}
		}

		// Token: 0x17001327 RID: 4903
		// (get) Token: 0x060030A9 RID: 12457 RVA: 0x000BA9D8 File Offset: 0x000B8BD8
		public static TableSchema.TableColumn SerieCuoiColumn
		{
			get
			{
				return NghiomCapphat.Schema.Columns[7];
			}
		}

		// Token: 0x17001328 RID: 4904
		// (get) Token: 0x060030AA RID: 12458 RVA: 0x000BA9FC File Offset: 0x000B8BFC
		public static TableSchema.TableColumn SerieHientaiColumn
		{
			get
			{
				return NghiomCapphat.Schema.Columns[8];
			}
		}

		// Token: 0x17001329 RID: 4905
		// (get) Token: 0x060030AB RID: 12459 RVA: 0x000BAA20 File Offset: 0x000B8C20
		public static TableSchema.TableColumn NgayCapphatColumn
		{
			get
			{
				return NghiomCapphat.Schema.Columns[9];
			}
		}

		// Token: 0x1700132A RID: 4906
		// (get) Token: 0x060030AC RID: 12460 RVA: 0x000BAA44 File Offset: 0x000B8C44
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return NghiomCapphat.Schema.Columns[10];
			}
		}

		// Token: 0x060030AD RID: 12461 RVA: 0x000BAA68 File Offset: 0x000B8C68
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060030AE RID: 12462 RVA: 0x000BAA80 File Offset: 0x000B8C80
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060030AF RID: 12463 RVA: 0x000BAA98 File Offset: 0x000B8C98
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060030B0 RID: 12464 RVA: 0x000BAAA0 File Offset: 0x000B8CA0
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060030B1 RID: 12465 RVA: 0x000BAAA9 File Offset: 0x000B8CA9
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060030B2 RID: 12466 RVA: 0x000BAAB2 File Offset: 0x000B8CB2
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060030B3 RID: 12467 RVA: 0x000BAABC File Offset: 0x000B8CBC
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060030B4 RID: 12468 RVA: 0x000BAAD4 File Offset: 0x000B8CD4
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060030B5 RID: 12469 RVA: 0x000BAAEC File Offset: 0x000B8CEC
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060030B6 RID: 12470 RVA: 0x000BAB04 File Offset: 0x000B8D04
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060030B7 RID: 12471 RVA: 0x000BAB1C File Offset: 0x000B8D1C
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060030B8 RID: 12472 RVA: 0x000BAB34 File Offset: 0x000B8D34
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060030B9 RID: 12473 RVA: 0x000BAB4B File Offset: 0x000B8D4B
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060030BA RID: 12474 RVA: 0x000BAB53 File Offset: 0x000B8D53
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060030BB RID: 12475 RVA: 0x000BAB5B File Offset: 0x000B8D5B
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060030BC RID: 12476 RVA: 0x000BAB64 File Offset: 0x000B8D64
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060030BD RID: 12477 RVA: 0x000BAB7C File Offset: 0x000B8D7C
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060030BE RID: 12478 RVA: 0x000BAB94 File Offset: 0x000B8D94
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060030BF RID: 12479 RVA: 0x000BABAC File Offset: 0x000B8DAC
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060030C0 RID: 12480 RVA: 0x000BABC3 File Offset: 0x000B8DC3
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060030C1 RID: 12481 RVA: 0x000BABD0 File Offset: 0x000B8DD0
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060030C2 RID: 12482 RVA: 0x000BABE8 File Offset: 0x000B8DE8
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060030C3 RID: 12483 RVA: 0x000BAC00 File Offset: 0x000B8E00
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060030C4 RID: 12484 RVA: 0x000BAC18 File Offset: 0x000B8E18
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060030C5 RID: 12485 RVA: 0x000BAC30 File Offset: 0x000B8E30
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060030C6 RID: 12486 RVA: 0x000BAC48 File Offset: 0x000B8E48
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060030C7 RID: 12487 RVA: 0x000BAC54 File Offset: 0x000B8E54
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060030C8 RID: 12488 RVA: 0x000BAC6B File Offset: 0x000B8E6B
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060030C9 RID: 12489 RVA: 0x000BAC74 File Offset: 0x000B8E74
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060030CA RID: 12490 RVA: 0x000BAC80 File Offset: 0x000B8E80
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060030CB RID: 12491 RVA: 0x000BAC97 File Offset: 0x000B8E97
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060030CC RID: 12492 RVA: 0x000BAC9F File Offset: 0x000B8E9F
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060030CD RID: 12493 RVA: 0x000BACA7 File Offset: 0x000B8EA7
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060030CE RID: 12494 RVA: 0x000BACB0 File Offset: 0x000B8EB0
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060030CF RID: 12495 RVA: 0x000BACC7 File Offset: 0x000B8EC7
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x060030D0 RID: 12496 RVA: 0x000BACD0 File Offset: 0x000B8ED0
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060030D1 RID: 12497 RVA: 0x000BACE7 File Offset: 0x000B8EE7
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x060030D2 RID: 12498 RVA: 0x000BACF0 File Offset: 0x000B8EF0
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060030D3 RID: 12499 RVA: 0x000BAD08 File Offset: 0x000B8F08
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060030D4 RID: 12500 RVA: 0x000BAD20 File Offset: 0x000B8F20
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000164 RID: 356
		public struct Columns
		{
			// Token: 0x04000A5D RID: 2653
			public static string IdCapphat = "id_capphat";

			// Token: 0x04000A5E RID: 2654
			public static string IdMau = "id_mau";

			// Token: 0x04000A5F RID: 2655
			public static string MaNhanvien = "ma_nhanvien";

			// Token: 0x04000A60 RID: 2656
			public static string MauNghiom = "mau_nghiom";

			// Token: 0x04000A61 RID: 2657
			public static string KiHieu = "ki_hieu";

			// Token: 0x04000A62 RID: 2658
			public static string MaQuyen = "ma_quyen";

			// Token: 0x04000A63 RID: 2659
			public static string SerieDau = "serie_dau";

			// Token: 0x04000A64 RID: 2660
			public static string SerieCuoi = "serie_cuoi";

			// Token: 0x04000A65 RID: 2661
			public static string SerieHientai = "serie_hientai";

			// Token: 0x04000A66 RID: 2662
			public static string NgayCapphat = "ngay_capphat";

			// Token: 0x04000A67 RID: 2663
			public static string TrangThai = "trang_thai";
		}
	}
}
