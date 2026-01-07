using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200009F RID: 159
	[Serializable]
	public class KcbBaCaytranhthai : ActiveRecord<KcbBaCaytranhthai>, IActiveRecord, IRecordBase
	{
		// Token: 0x06000F77 RID: 3959 RVA: 0x00032E88 File Offset: 0x00031088
		public KcbBaCaytranhthai()
		{
			KcbBaCaytranhthai.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06000F78 RID: 3960 RVA: 0x00032EA7 File Offset: 0x000310A7
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06000F79 RID: 3961 RVA: 0x00032EB4 File Offset: 0x000310B4
		public KcbBaCaytranhthai(bool useDatabaseDefaults)
		{
			KcbBaCaytranhthai.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06000F7A RID: 3962 RVA: 0x00032EE6 File Offset: 0x000310E6
		public KcbBaCaytranhthai(object keyID)
		{
			KcbBaCaytranhthai.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06000F7B RID: 3963 RVA: 0x00032F06 File Offset: 0x00031106
		public KcbBaCaytranhthai(string columnName, object columnValue)
		{
			KcbBaCaytranhthai.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06000F7C RID: 3964 RVA: 0x00032F27 File Offset: 0x00031127
		protected static void SetSQLProps()
		{
			KcbBaCaytranhthai.GetTableSchema();
		}

		// Token: 0x06000F7D RID: 3965 RVA: 0x00032F30 File Offset: 0x00031130
		public static Query CreateQuery()
		{
			return new Query(KcbBaCaytranhthai.Schema);
		}

		// Token: 0x170004BB RID: 1211
		// (get) Token: 0x06000F7E RID: 3966 RVA: 0x00032F4C File Offset: 0x0003114C
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<KcbBaCaytranhthai>.BaseSchema == null)
				{
					KcbBaCaytranhthai.SetSQLProps();
				}
				return RecordBase<KcbBaCaytranhthai>.BaseSchema;
			}
		}

		// Token: 0x06000F7F RID: 3967 RVA: 0x00032F78 File Offset: 0x00031178
		private static void GetTableSchema()
		{
			if (!RecordBase<KcbBaCaytranhthai>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("kcb_ba_caytranhthai", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "Id";
				tableColumn.DataType = DbType.Int64;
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
				tableColumn2.ColumnName = "id_benhnhan";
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
				tableColumn3.ColumnName = "ma_luotkham";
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
				tableColumn4.ColumnName = "ten_benhnhan";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 50;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "so_benh_an";
				tableColumn5.DataType = DbType.String;
				tableColumn5.MaxLength = 50;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = false;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "loai_benh_an";
				tableColumn6.DataType = DbType.String;
				tableColumn6.MaxLength = 50;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = false;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "id_bacsykham";
				tableColumn7.DataType = DbType.Int32;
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
				tableColumn8.ColumnName = "ngay_thuchien";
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
				tableColumn9.ColumnName = "ngay_tao";
				tableColumn9.DataType = DbType.DateTime;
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
				tableColumn10.ColumnName = "nguoi_tao";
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
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "ngay_sua";
				tableColumn11.DataType = DbType.DateTime;
				tableColumn11.MaxLength = 0;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "nguoi_sua";
				tableColumn12.DataType = DbType.String;
				tableColumn12.MaxLength = 20;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = true;
				tableColumn12.IsPrimaryKey = false;
				tableColumn12.IsForeignKey = false;
				tableColumn12.IsReadOnly = false;
				tableColumn12.DefaultSetting = "";
				tableColumn12.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn12);
				TableSchema.TableColumn tableColumn13 = new TableSchema.TableColumn(table);
				tableColumn13.ColumnName = "ip_mactao";
				tableColumn13.DataType = DbType.String;
				tableColumn13.MaxLength = 20;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = true;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				tableColumn13.DefaultSetting = "";
				tableColumn13.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "ip_macsua";
				tableColumn14.DataType = DbType.String;
				tableColumn14.MaxLength = 20;
				tableColumn14.AutoIncrement = false;
				tableColumn14.IsNullable = true;
				tableColumn14.IsPrimaryKey = false;
				tableColumn14.IsForeignKey = false;
				tableColumn14.IsReadOnly = false;
				tableColumn14.DefaultSetting = "";
				tableColumn14.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn14);
				TableSchema.TableColumn tableColumn15 = new TableSchema.TableColumn(table);
				tableColumn15.ColumnName = "ngay_kham";
				tableColumn15.DataType = DbType.DateTime;
				tableColumn15.MaxLength = 0;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = true;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				tableColumn15.DefaultSetting = "";
				tableColumn15.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn15);
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "van_hoa";
				tableColumn16.DataType = DbType.String;
				tableColumn16.MaxLength = 50;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = true;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				tableColumn16.DefaultSetting = "";
				tableColumn16.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "nghe_nghiep";
				tableColumn17.DataType = DbType.String;
				tableColumn17.MaxLength = 50;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = true;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				tableColumn17.DefaultSetting = "";
				tableColumn17.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "dien_thoai";
				tableColumn18.DataType = DbType.String;
				tableColumn18.MaxLength = 50;
				tableColumn18.AutoIncrement = false;
				tableColumn18.IsNullable = true;
				tableColumn18.IsPrimaryKey = false;
				tableColumn18.IsForeignKey = false;
				tableColumn18.IsReadOnly = false;
				tableColumn18.DefaultSetting = "";
				tableColumn18.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn18);
				TableSchema.TableColumn tableColumn19 = new TableSchema.TableColumn(table);
				tableColumn19.ColumnName = "dia_chi";
				tableColumn19.DataType = DbType.String;
				tableColumn19.MaxLength = 255;
				tableColumn19.AutoIncrement = false;
				tableColumn19.IsNullable = true;
				tableColumn19.IsPrimaryKey = false;
				tableColumn19.IsForeignKey = false;
				tableColumn19.IsReadOnly = false;
				tableColumn19.DefaultSetting = "";
				tableColumn19.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn19);
				TableSchema.TableColumn tableColumn20 = new TableSchema.TableColumn(table);
				tableColumn20.ColumnName = "chong_hovaten";
				tableColumn20.DataType = DbType.String;
				tableColumn20.MaxLength = 50;
				tableColumn20.AutoIncrement = false;
				tableColumn20.IsNullable = true;
				tableColumn20.IsPrimaryKey = false;
				tableColumn20.IsForeignKey = false;
				tableColumn20.IsReadOnly = false;
				tableColumn20.DefaultSetting = "";
				tableColumn20.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn20);
				TableSchema.TableColumn tableColumn21 = new TableSchema.TableColumn(table);
				tableColumn21.ColumnName = "chong_diachi";
				tableColumn21.DataType = DbType.String;
				tableColumn21.MaxLength = 255;
				tableColumn21.AutoIncrement = false;
				tableColumn21.IsNullable = true;
				tableColumn21.IsPrimaryKey = false;
				tableColumn21.IsForeignKey = false;
				tableColumn21.IsReadOnly = false;
				tableColumn21.DefaultSetting = "";
				tableColumn21.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn21);
				TableSchema.TableColumn tableColumn22 = new TableSchema.TableColumn(table);
				tableColumn22.ColumnName = "chong_vanhoa";
				tableColumn22.DataType = DbType.String;
				tableColumn22.MaxLength = 50;
				tableColumn22.AutoIncrement = false;
				tableColumn22.IsNullable = true;
				tableColumn22.IsPrimaryKey = false;
				tableColumn22.IsForeignKey = false;
				tableColumn22.IsReadOnly = false;
				tableColumn22.DefaultSetting = "";
				tableColumn22.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn22);
				TableSchema.TableColumn tableColumn23 = new TableSchema.TableColumn(table);
				tableColumn23.ColumnName = "chong_nghenghiep";
				tableColumn23.DataType = DbType.String;
				tableColumn23.MaxLength = 50;
				tableColumn23.AutoIncrement = false;
				tableColumn23.IsNullable = true;
				tableColumn23.IsPrimaryKey = false;
				tableColumn23.IsForeignKey = false;
				tableColumn23.IsReadOnly = false;
				tableColumn23.DefaultSetting = "";
				tableColumn23.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn23);
				TableSchema.TableColumn tableColumn24 = new TableSchema.TableColumn(table);
				tableColumn24.ColumnName = "sk_solanmangthai";
				tableColumn24.DataType = DbType.String;
				tableColumn24.MaxLength = 20;
				tableColumn24.AutoIncrement = false;
				tableColumn24.IsNullable = true;
				tableColumn24.IsPrimaryKey = false;
				tableColumn24.IsForeignKey = false;
				tableColumn24.IsReadOnly = false;
				tableColumn24.DefaultSetting = "";
				tableColumn24.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn24);
				TableSchema.TableColumn tableColumn25 = new TableSchema.TableColumn(table);
				tableColumn25.ColumnName = "sk_solansaythai";
				tableColumn25.DataType = DbType.String;
				tableColumn25.MaxLength = 20;
				tableColumn25.AutoIncrement = false;
				tableColumn25.IsNullable = true;
				tableColumn25.IsPrimaryKey = false;
				tableColumn25.IsForeignKey = false;
				tableColumn25.IsReadOnly = false;
				tableColumn25.DefaultSetting = "";
				tableColumn25.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn25);
				TableSchema.TableColumn tableColumn26 = new TableSchema.TableColumn(table);
				tableColumn26.ColumnName = "sk_solannaohut";
				tableColumn26.DataType = DbType.String;
				tableColumn26.MaxLength = 20;
				tableColumn26.AutoIncrement = false;
				tableColumn26.IsNullable = true;
				tableColumn26.IsPrimaryKey = false;
				tableColumn26.IsForeignKey = false;
				tableColumn26.IsReadOnly = false;
				tableColumn26.DefaultSetting = "";
				tableColumn26.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn26);
				TableSchema.TableColumn tableColumn27 = new TableSchema.TableColumn(table);
				tableColumn27.ColumnName = "sk_solande";
				tableColumn27.DataType = DbType.String;
				tableColumn27.MaxLength = 20;
				tableColumn27.AutoIncrement = false;
				tableColumn27.IsNullable = true;
				tableColumn27.IsPrimaryKey = false;
				tableColumn27.IsForeignKey = false;
				tableColumn27.IsReadOnly = false;
				tableColumn27.DefaultSetting = "";
				tableColumn27.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn27);
				TableSchema.TableColumn tableColumn28 = new TableSchema.TableColumn(table);
				tableColumn28.ColumnName = "sk_socontrai";
				tableColumn28.DataType = DbType.String;
				tableColumn28.MaxLength = 20;
				tableColumn28.AutoIncrement = false;
				tableColumn28.IsNullable = true;
				tableColumn28.IsPrimaryKey = false;
				tableColumn28.IsForeignKey = false;
				tableColumn28.IsReadOnly = false;
				tableColumn28.DefaultSetting = "";
				tableColumn28.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn28);
				TableSchema.TableColumn tableColumn29 = new TableSchema.TableColumn(table);
				tableColumn29.ColumnName = "sk_socongai";
				tableColumn29.DataType = DbType.String;
				tableColumn29.MaxLength = 20;
				tableColumn29.AutoIncrement = false;
				tableColumn29.IsNullable = true;
				tableColumn29.IsPrimaryKey = false;
				tableColumn29.IsForeignKey = false;
				tableColumn29.IsReadOnly = false;
				tableColumn29.DefaultSetting = "";
				tableColumn29.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn29);
				TableSchema.TableColumn tableColumn30 = new TableSchema.TableColumn(table);
				tableColumn30.ColumnName = "sk_lancothaigannhat";
				tableColumn30.DataType = DbType.String;
				tableColumn30.MaxLength = 20;
				tableColumn30.AutoIncrement = false;
				tableColumn30.IsNullable = true;
				tableColumn30.IsPrimaryKey = false;
				tableColumn30.IsForeignKey = false;
				tableColumn30.IsReadOnly = false;
				tableColumn30.DefaultSetting = "";
				tableColumn30.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn30);
				TableSchema.TableColumn tableColumn31 = new TableSchema.TableColumn(table);
				tableColumn31.ColumnName = "pk_ngaykkc";
				tableColumn31.DataType = DbType.String;
				tableColumn31.MaxLength = 20;
				tableColumn31.AutoIncrement = false;
				tableColumn31.IsNullable = true;
				tableColumn31.IsPrimaryKey = false;
				tableColumn31.IsForeignKey = false;
				tableColumn31.IsReadOnly = false;
				tableColumn31.DefaultSetting = "";
				tableColumn31.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn31);
				TableSchema.TableColumn tableColumn32 = new TableSchema.TableColumn(table);
				tableColumn32.ColumnName = "pk_tinhtrangkinh";
				tableColumn32.DataType = DbType.String;
				tableColumn32.MaxLength = 50;
				tableColumn32.AutoIncrement = false;
				tableColumn32.IsNullable = true;
				tableColumn32.IsPrimaryKey = false;
				tableColumn32.IsForeignKey = false;
				tableColumn32.IsReadOnly = false;
				tableColumn32.DefaultSetting = "";
				tableColumn32.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn32);
				TableSchema.TableColumn tableColumn33 = new TableSchema.TableColumn(table);
				tableColumn33.ColumnName = "pk_benhphukhoakhac";
				tableColumn33.DataType = DbType.String;
				tableColumn33.MaxLength = 255;
				tableColumn33.AutoIncrement = false;
				tableColumn33.IsNullable = true;
				tableColumn33.IsPrimaryKey = false;
				tableColumn33.IsForeignKey = false;
				tableColumn33.IsReadOnly = false;
				tableColumn33.DefaultSetting = "";
				tableColumn33.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn33);
				TableSchema.TableColumn tableColumn34 = new TableSchema.TableColumn(table);
				tableColumn34.ColumnName = "bt_benhphukhoa";
				tableColumn34.DataType = DbType.String;
				tableColumn34.MaxLength = 255;
				tableColumn34.AutoIncrement = false;
				tableColumn34.IsNullable = true;
				tableColumn34.IsPrimaryKey = false;
				tableColumn34.IsForeignKey = false;
				tableColumn34.IsReadOnly = false;
				tableColumn34.DefaultSetting = "";
				tableColumn34.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn34);
				TableSchema.TableColumn tableColumn35 = new TableSchema.TableColumn(table);
				tableColumn35.ColumnName = "bt_thuocdadtribenh";
				tableColumn35.DataType = DbType.String;
				tableColumn35.MaxLength = 255;
				tableColumn35.AutoIncrement = false;
				tableColumn35.IsNullable = true;
				tableColumn35.IsPrimaryKey = false;
				tableColumn35.IsForeignKey = false;
				tableColumn35.IsReadOnly = false;
				tableColumn35.DefaultSetting = "";
				tableColumn35.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn35);
				TableSchema.TableColumn tableColumn36 = new TableSchema.TableColumn(table);
				tableColumn36.ColumnName = "bt_diungthuoc";
				tableColumn36.DataType = DbType.String;
				tableColumn36.MaxLength = 255;
				tableColumn36.AutoIncrement = false;
				tableColumn36.IsNullable = true;
				tableColumn36.IsPrimaryKey = false;
				tableColumn36.IsForeignKey = false;
				tableColumn36.IsReadOnly = false;
				tableColumn36.DefaultSetting = "";
				tableColumn36.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn36);
				TableSchema.TableColumn tableColumn37 = new TableSchema.TableColumn(table);
				tableColumn37.ColumnName = "bt_thuocdadtridiung";
				tableColumn37.DataType = DbType.String;
				tableColumn37.MaxLength = 255;
				tableColumn37.AutoIncrement = false;
				tableColumn37.IsNullable = true;
				tableColumn37.IsPrimaryKey = false;
				tableColumn37.IsForeignKey = false;
				tableColumn37.IsReadOnly = false;
				tableColumn37.DefaultSetting = "";
				tableColumn37.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn37);
				TableSchema.TableColumn tableColumn38 = new TableSchema.TableColumn(table);
				tableColumn38.ColumnName = "bt_benhnoikhoa";
				tableColumn38.DataType = DbType.String;
				tableColumn38.MaxLength = 255;
				tableColumn38.AutoIncrement = false;
				tableColumn38.IsNullable = true;
				tableColumn38.IsPrimaryKey = false;
				tableColumn38.IsForeignKey = false;
				tableColumn38.IsReadOnly = false;
				tableColumn38.DefaultSetting = "";
				tableColumn38.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn38);
				TableSchema.TableColumn tableColumn39 = new TableSchema.TableColumn(table);
				tableColumn39.ColumnName = "ktt_huyetap";
				tableColumn39.DataType = DbType.String;
				tableColumn39.MaxLength = 20;
				tableColumn39.AutoIncrement = false;
				tableColumn39.IsNullable = true;
				tableColumn39.IsPrimaryKey = false;
				tableColumn39.IsForeignKey = false;
				tableColumn39.IsReadOnly = false;
				tableColumn39.DefaultSetting = "";
				tableColumn39.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn39);
				TableSchema.TableColumn tableColumn40 = new TableSchema.TableColumn(table);
				tableColumn40.ColumnName = "ktt_cannang";
				tableColumn40.DataType = DbType.String;
				tableColumn40.MaxLength = 20;
				tableColumn40.AutoIncrement = false;
				tableColumn40.IsNullable = true;
				tableColumn40.IsPrimaryKey = false;
				tableColumn40.IsForeignKey = false;
				tableColumn40.IsReadOnly = false;
				tableColumn40.DefaultSetting = "";
				tableColumn40.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn40);
				TableSchema.TableColumn tableColumn41 = new TableSchema.TableColumn(table);
				tableColumn41.ColumnName = "ktt_tim";
				tableColumn41.DataType = DbType.String;
				tableColumn41.MaxLength = 255;
				tableColumn41.AutoIncrement = false;
				tableColumn41.IsNullable = true;
				tableColumn41.IsPrimaryKey = false;
				tableColumn41.IsForeignKey = false;
				tableColumn41.IsReadOnly = false;
				tableColumn41.DefaultSetting = "";
				tableColumn41.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn41);
				TableSchema.TableColumn tableColumn42 = new TableSchema.TableColumn(table);
				tableColumn42.ColumnName = "ktt_phoi";
				tableColumn42.DataType = DbType.String;
				tableColumn42.MaxLength = 255;
				tableColumn42.AutoIncrement = false;
				tableColumn42.IsNullable = true;
				tableColumn42.IsPrimaryKey = false;
				tableColumn42.IsForeignKey = false;
				tableColumn42.IsReadOnly = false;
				tableColumn42.DefaultSetting = "";
				tableColumn42.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn42);
				TableSchema.TableColumn tableColumn43 = new TableSchema.TableColumn(table);
				tableColumn43.ColumnName = "ktt_tieuhoa";
				tableColumn43.DataType = DbType.String;
				tableColumn43.MaxLength = 255;
				tableColumn43.AutoIncrement = false;
				tableColumn43.IsNullable = true;
				tableColumn43.IsPrimaryKey = false;
				tableColumn43.IsForeignKey = false;
				tableColumn43.IsReadOnly = false;
				tableColumn43.DefaultSetting = "";
				tableColumn43.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn43);
				TableSchema.TableColumn tableColumn44 = new TableSchema.TableColumn(table);
				tableColumn44.ColumnName = "xn_hcg";
				tableColumn44.DataType = DbType.String;
				tableColumn44.MaxLength = 255;
				tableColumn44.AutoIncrement = false;
				tableColumn44.IsNullable = true;
				tableColumn44.IsPrimaryKey = false;
				tableColumn44.IsForeignKey = false;
				tableColumn44.IsReadOnly = false;
				tableColumn44.DefaultSetting = "";
				tableColumn44.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn44);
				TableSchema.TableColumn tableColumn45 = new TableSchema.TableColumn(table);
				tableColumn45.ColumnName = "xn_sieuam";
				tableColumn45.DataType = DbType.String;
				tableColumn45.MaxLength = 255;
				tableColumn45.AutoIncrement = false;
				tableColumn45.IsNullable = true;
				tableColumn45.IsPrimaryKey = false;
				tableColumn45.IsForeignKey = false;
				tableColumn45.IsReadOnly = false;
				tableColumn45.DefaultSetting = "";
				tableColumn45.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn45);
				TableSchema.TableColumn tableColumn46 = new TableSchema.TableColumn(table);
				tableColumn46.ColumnName = "tc_amhobt";
				tableColumn46.DataType = DbType.String;
				tableColumn46.MaxLength = 20;
				tableColumn46.AutoIncrement = false;
				tableColumn46.IsNullable = true;
				tableColumn46.IsPrimaryKey = false;
				tableColumn46.IsForeignKey = false;
				tableColumn46.IsReadOnly = false;
				tableColumn46.DefaultSetting = "";
				tableColumn46.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn46);
				TableSchema.TableColumn tableColumn47 = new TableSchema.TableColumn(table);
				tableColumn47.ColumnName = "tc_amhoviem";
				tableColumn47.DataType = DbType.String;
				tableColumn47.MaxLength = 20;
				tableColumn47.AutoIncrement = false;
				tableColumn47.IsNullable = true;
				tableColumn47.IsPrimaryKey = false;
				tableColumn47.IsForeignKey = false;
				tableColumn47.IsReadOnly = false;
				tableColumn47.DefaultSetting = "";
				tableColumn47.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn47);
				TableSchema.TableColumn tableColumn48 = new TableSchema.TableColumn(table);
				tableColumn48.ColumnName = "tc_amhovettrang";
				tableColumn48.DataType = DbType.String;
				tableColumn48.MaxLength = 20;
				tableColumn48.AutoIncrement = false;
				tableColumn48.IsNullable = true;
				tableColumn48.IsPrimaryKey = false;
				tableColumn48.IsForeignKey = false;
				tableColumn48.IsReadOnly = false;
				tableColumn48.DefaultSetting = "";
				tableColumn48.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn48);
				TableSchema.TableColumn tableColumn49 = new TableSchema.TableColumn(table);
				tableColumn49.ColumnName = "tc_amhosui";
				tableColumn49.DataType = DbType.String;
				tableColumn49.MaxLength = 20;
				tableColumn49.AutoIncrement = false;
				tableColumn49.IsNullable = true;
				tableColumn49.IsPrimaryKey = false;
				tableColumn49.IsForeignKey = false;
				tableColumn49.IsReadOnly = false;
				tableColumn49.DefaultSetting = "";
				tableColumn49.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn49);
				TableSchema.TableColumn tableColumn50 = new TableSchema.TableColumn(table);
				tableColumn50.ColumnName = "tc_amdaobt";
				tableColumn50.DataType = DbType.String;
				tableColumn50.MaxLength = 20;
				tableColumn50.AutoIncrement = false;
				tableColumn50.IsNullable = true;
				tableColumn50.IsPrimaryKey = false;
				tableColumn50.IsForeignKey = false;
				tableColumn50.IsReadOnly = false;
				tableColumn50.DefaultSetting = "";
				tableColumn50.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn50);
				TableSchema.TableColumn tableColumn51 = new TableSchema.TableColumn(table);
				tableColumn51.ColumnName = "tc_amdaoviem";
				tableColumn51.DataType = DbType.String;
				tableColumn51.MaxLength = 20;
				tableColumn51.AutoIncrement = false;
				tableColumn51.IsNullable = true;
				tableColumn51.IsPrimaryKey = false;
				tableColumn51.IsForeignKey = false;
				tableColumn51.IsReadOnly = false;
				tableColumn51.DefaultSetting = "";
				tableColumn51.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn51);
				TableSchema.TableColumn tableColumn52 = new TableSchema.TableColumn(table);
				tableColumn52.ColumnName = "tc_amdaosui";
				tableColumn52.DataType = DbType.String;
				tableColumn52.MaxLength = 20;
				tableColumn52.AutoIncrement = false;
				tableColumn52.IsNullable = true;
				tableColumn52.IsPrimaryKey = false;
				tableColumn52.IsForeignKey = false;
				tableColumn52.IsReadOnly = false;
				tableColumn52.DefaultSetting = "";
				tableColumn52.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn52);
				TableSchema.TableColumn tableColumn53 = new TableSchema.TableColumn(table);
				tableColumn53.ColumnName = "tc_cotucungbt";
				tableColumn53.DataType = DbType.String;
				tableColumn53.MaxLength = 20;
				tableColumn53.AutoIncrement = false;
				tableColumn53.IsNullable = true;
				tableColumn53.IsPrimaryKey = false;
				tableColumn53.IsForeignKey = false;
				tableColumn53.IsReadOnly = false;
				tableColumn53.DefaultSetting = "";
				tableColumn53.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn53);
				TableSchema.TableColumn tableColumn54 = new TableSchema.TableColumn(table);
				tableColumn54.ColumnName = "tc_cotucunglotuyen";
				tableColumn54.DataType = DbType.String;
				tableColumn54.MaxLength = 20;
				tableColumn54.AutoIncrement = false;
				tableColumn54.IsNullable = true;
				tableColumn54.IsPrimaryKey = false;
				tableColumn54.IsForeignKey = false;
				tableColumn54.IsReadOnly = false;
				tableColumn54.DefaultSetting = "";
				tableColumn54.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn54);
				TableSchema.TableColumn tableColumn55 = new TableSchema.TableColumn(table);
				tableColumn55.ColumnName = "tc_cotucungloet";
				tableColumn55.DataType = DbType.String;
				tableColumn55.MaxLength = 20;
				tableColumn55.AutoIncrement = false;
				tableColumn55.IsNullable = true;
				tableColumn55.IsPrimaryKey = false;
				tableColumn55.IsForeignKey = false;
				tableColumn55.IsReadOnly = false;
				tableColumn55.DefaultSetting = "";
				tableColumn55.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn55);
				TableSchema.TableColumn tableColumn56 = new TableSchema.TableColumn(table);
				tableColumn56.ColumnName = "tc_cotucungtrot";
				tableColumn56.DataType = DbType.String;
				tableColumn56.MaxLength = 20;
				tableColumn56.AutoIncrement = false;
				tableColumn56.IsNullable = true;
				tableColumn56.IsPrimaryKey = false;
				tableColumn56.IsForeignKey = false;
				tableColumn56.IsReadOnly = false;
				tableColumn56.DefaultSetting = "";
				tableColumn56.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn56);
				TableSchema.TableColumn tableColumn57 = new TableSchema.TableColumn(table);
				tableColumn57.ColumnName = "tc_tucungbt";
				tableColumn57.DataType = DbType.String;
				tableColumn57.MaxLength = 20;
				tableColumn57.AutoIncrement = false;
				tableColumn57.IsNullable = true;
				tableColumn57.IsPrimaryKey = false;
				tableColumn57.IsForeignKey = false;
				tableColumn57.IsReadOnly = false;
				tableColumn57.DefaultSetting = "";
				tableColumn57.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn57);
				TableSchema.TableColumn tableColumn58 = new TableSchema.TableColumn(table);
				tableColumn58.ColumnName = "tc_tucungto";
				tableColumn58.DataType = DbType.String;
				tableColumn58.MaxLength = 20;
				tableColumn58.AutoIncrement = false;
				tableColumn58.IsNullable = true;
				tableColumn58.IsPrimaryKey = false;
				tableColumn58.IsForeignKey = false;
				tableColumn58.IsReadOnly = false;
				tableColumn58.DefaultSetting = "";
				tableColumn58.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn58);
				TableSchema.TableColumn tableColumn59 = new TableSchema.TableColumn(table);
				tableColumn59.ColumnName = "tc_pptraibt";
				tableColumn59.DataType = DbType.String;
				tableColumn59.MaxLength = 20;
				tableColumn59.AutoIncrement = false;
				tableColumn59.IsNullable = true;
				tableColumn59.IsPrimaryKey = false;
				tableColumn59.IsForeignKey = false;
				tableColumn59.IsReadOnly = false;
				tableColumn59.DefaultSetting = "";
				tableColumn59.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn59);
				TableSchema.TableColumn tableColumn60 = new TableSchema.TableColumn(table);
				tableColumn60.ColumnName = "tc_pptraine";
				tableColumn60.DataType = DbType.String;
				tableColumn60.MaxLength = 20;
				tableColumn60.AutoIncrement = false;
				tableColumn60.IsNullable = true;
				tableColumn60.IsPrimaryKey = false;
				tableColumn60.IsForeignKey = false;
				tableColumn60.IsReadOnly = false;
				tableColumn60.DefaultSetting = "";
				tableColumn60.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn60);
				TableSchema.TableColumn tableColumn61 = new TableSchema.TableColumn(table);
				tableColumn61.ColumnName = "tc_pptraidau";
				tableColumn61.DataType = DbType.String;
				tableColumn61.MaxLength = 20;
				tableColumn61.AutoIncrement = false;
				tableColumn61.IsNullable = true;
				tableColumn61.IsPrimaryKey = false;
				tableColumn61.IsForeignKey = false;
				tableColumn61.IsReadOnly = false;
				tableColumn61.DefaultSetting = "";
				tableColumn61.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn61);
				TableSchema.TableColumn tableColumn62 = new TableSchema.TableColumn(table);
				tableColumn62.ColumnName = "tc_pptraito";
				tableColumn62.DataType = DbType.String;
				tableColumn62.MaxLength = 20;
				tableColumn62.AutoIncrement = false;
				tableColumn62.IsNullable = true;
				tableColumn62.IsPrimaryKey = false;
				tableColumn62.IsForeignKey = false;
				tableColumn62.IsReadOnly = false;
				tableColumn62.DefaultSetting = "";
				tableColumn62.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn62);
				TableSchema.TableColumn tableColumn63 = new TableSchema.TableColumn(table);
				tableColumn63.ColumnName = "tc_ppphaibt";
				tableColumn63.DataType = DbType.String;
				tableColumn63.MaxLength = 20;
				tableColumn63.AutoIncrement = false;
				tableColumn63.IsNullable = true;
				tableColumn63.IsPrimaryKey = false;
				tableColumn63.IsForeignKey = false;
				tableColumn63.IsReadOnly = false;
				tableColumn63.DefaultSetting = "";
				tableColumn63.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn63);
				TableSchema.TableColumn tableColumn64 = new TableSchema.TableColumn(table);
				tableColumn64.ColumnName = "tc_ppphaine";
				tableColumn64.DataType = DbType.String;
				tableColumn64.MaxLength = 20;
				tableColumn64.AutoIncrement = false;
				tableColumn64.IsNullable = true;
				tableColumn64.IsPrimaryKey = false;
				tableColumn64.IsForeignKey = false;
				tableColumn64.IsReadOnly = false;
				tableColumn64.DefaultSetting = "";
				tableColumn64.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn64);
				TableSchema.TableColumn tableColumn65 = new TableSchema.TableColumn(table);
				tableColumn65.ColumnName = "tc_ppphaidau";
				tableColumn65.DataType = DbType.String;
				tableColumn65.MaxLength = 20;
				tableColumn65.AutoIncrement = false;
				tableColumn65.IsNullable = true;
				tableColumn65.IsPrimaryKey = false;
				tableColumn65.IsForeignKey = false;
				tableColumn65.IsReadOnly = false;
				tableColumn65.DefaultSetting = "";
				tableColumn65.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn65);
				TableSchema.TableColumn tableColumn66 = new TableSchema.TableColumn(table);
				tableColumn66.ColumnName = "tc_ppphaito";
				tableColumn66.DataType = DbType.String;
				tableColumn66.MaxLength = 20;
				tableColumn66.AutoIncrement = false;
				tableColumn66.IsNullable = true;
				tableColumn66.IsPrimaryKey = false;
				tableColumn66.IsForeignKey = false;
				tableColumn66.IsReadOnly = false;
				tableColumn66.DefaultSetting = "";
				tableColumn66.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn66);
				TableSchema.TableColumn tableColumn67 = new TableSchema.TableColumn(table);
				tableColumn67.ColumnName = "sl_saukinh";
				tableColumn67.DataType = DbType.String;
				tableColumn67.MaxLength = 255;
				tableColumn67.AutoIncrement = false;
				tableColumn67.IsNullable = true;
				tableColumn67.IsPrimaryKey = false;
				tableColumn67.IsForeignKey = false;
				tableColumn67.IsReadOnly = false;
				tableColumn67.DefaultSetting = "";
				tableColumn67.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn67);
				TableSchema.TableColumn tableColumn68 = new TableSchema.TableColumn(table);
				tableColumn68.ColumnName = "sl_sauxaythaitunhien";
				tableColumn68.DataType = DbType.String;
				tableColumn68.MaxLength = 255;
				tableColumn68.AutoIncrement = false;
				tableColumn68.IsNullable = true;
				tableColumn68.IsPrimaryKey = false;
				tableColumn68.IsForeignKey = false;
				tableColumn68.IsReadOnly = false;
				tableColumn68.DefaultSetting = "";
				tableColumn68.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn68);
				TableSchema.TableColumn tableColumn69 = new TableSchema.TableColumn(table);
				tableColumn69.ColumnName = "sl_sauphathai";
				tableColumn69.DataType = DbType.String;
				tableColumn69.MaxLength = 20;
				tableColumn69.AutoIncrement = false;
				tableColumn69.IsNullable = true;
				tableColumn69.IsPrimaryKey = false;
				tableColumn69.IsForeignKey = false;
				tableColumn69.IsReadOnly = false;
				tableColumn69.DefaultSetting = "";
				tableColumn69.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn69);
				TableSchema.TableColumn tableColumn70 = new TableSchema.TableColumn(table);
				tableColumn70.ColumnName = "sl_saude";
				tableColumn70.DataType = DbType.String;
				tableColumn70.MaxLength = 20;
				tableColumn70.AutoIncrement = false;
				tableColumn70.IsNullable = true;
				tableColumn70.IsPrimaryKey = false;
				tableColumn70.IsForeignKey = false;
				tableColumn70.IsReadOnly = false;
				tableColumn70.DefaultSetting = "";
				tableColumn70.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn70);
				TableSchema.TableColumn tableColumn71 = new TableSchema.TableColumn(table);
				tableColumn71.ColumnName = "sl_dangchoconbu";
				tableColumn71.DataType = DbType.String;
				tableColumn71.MaxLength = 20;
				tableColumn71.AutoIncrement = false;
				tableColumn71.IsNullable = true;
				tableColumn71.IsPrimaryKey = false;
				tableColumn71.IsForeignKey = false;
				tableColumn71.IsReadOnly = false;
				tableColumn71.DefaultSetting = "";
				tableColumn71.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn71);
				TableSchema.TableColumn tableColumn72 = new TableSchema.TableColumn(table);
				tableColumn72.ColumnName = "ketluan";
				tableColumn72.DataType = DbType.String;
				tableColumn72.MaxLength = 255;
				tableColumn72.AutoIncrement = false;
				tableColumn72.IsNullable = true;
				tableColumn72.IsPrimaryKey = false;
				tableColumn72.IsForeignKey = false;
				tableColumn72.IsReadOnly = false;
				tableColumn72.DefaultSetting = "";
				tableColumn72.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn72);
				TableSchema.TableColumn tableColumn73 = new TableSchema.TableColumn(table);
				tableColumn73.ColumnName = "quatrinh_cay";
				tableColumn73.DataType = DbType.String;
				tableColumn73.MaxLength = 255;
				tableColumn73.AutoIncrement = false;
				tableColumn73.IsNullable = true;
				tableColumn73.IsPrimaryKey = false;
				tableColumn73.IsForeignKey = false;
				tableColumn73.IsReadOnly = false;
				tableColumn73.DefaultSetting = "";
				tableColumn73.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn73);
				TableSchema.TableColumn tableColumn74 = new TableSchema.TableColumn(table);
				tableColumn74.ColumnName = "xutri";
				tableColumn74.DataType = DbType.String;
				tableColumn74.MaxLength = 255;
				tableColumn74.AutoIncrement = false;
				tableColumn74.IsNullable = true;
				tableColumn74.IsPrimaryKey = false;
				tableColumn74.IsForeignKey = false;
				tableColumn74.IsReadOnly = false;
				tableColumn74.DefaultSetting = "";
				tableColumn74.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn74);
				TableSchema.TableColumn tableColumn75 = new TableSchema.TableColumn(table);
				tableColumn75.ColumnName = "tinhtrangsaucay";
				tableColumn75.DataType = DbType.String;
				tableColumn75.MaxLength = 255;
				tableColumn75.AutoIncrement = false;
				tableColumn75.IsNullable = true;
				tableColumn75.IsPrimaryKey = false;
				tableColumn75.IsForeignKey = false;
				tableColumn75.IsReadOnly = false;
				tableColumn75.DefaultSetting = "";
				tableColumn75.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn75);
				TableSchema.TableColumn tableColumn76 = new TableSchema.TableColumn(table);
				tableColumn76.ColumnName = "id_dienbiencay";
				tableColumn76.DataType = DbType.Int32;
				tableColumn76.MaxLength = 0;
				tableColumn76.AutoIncrement = false;
				tableColumn76.IsNullable = true;
				tableColumn76.IsPrimaryKey = false;
				tableColumn76.IsForeignKey = false;
				tableColumn76.IsReadOnly = false;
				tableColumn76.DefaultSetting = "";
				tableColumn76.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn76);
				TableSchema.TableColumn tableColumn77 = new TableSchema.TableColumn(table);
				tableColumn77.ColumnName = "bp_dadung";
				tableColumn77.DataType = DbType.String;
				tableColumn77.MaxLength = 100;
				tableColumn77.AutoIncrement = false;
				tableColumn77.IsNullable = true;
				tableColumn77.IsPrimaryKey = false;
				tableColumn77.IsForeignKey = false;
				tableColumn77.IsReadOnly = false;
				tableColumn77.DefaultSetting = "";
				tableColumn77.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn77);
				TableSchema.TableColumn tableColumn78 = new TableSchema.TableColumn(table);
				tableColumn78.ColumnName = "bp_dangdung";
				tableColumn78.DataType = DbType.String;
				tableColumn78.MaxLength = 100;
				tableColumn78.AutoIncrement = false;
				tableColumn78.IsNullable = true;
				tableColumn78.IsPrimaryKey = false;
				tableColumn78.IsForeignKey = false;
				tableColumn78.IsReadOnly = false;
				tableColumn78.DefaultSetting = "";
				tableColumn78.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn78);
				TableSchema.TableColumn tableColumn79 = new TableSchema.TableColumn(table);
				tableColumn79.ColumnName = "ktt_mach";
				tableColumn79.DataType = DbType.String;
				tableColumn79.MaxLength = 100;
				tableColumn79.AutoIncrement = false;
				tableColumn79.IsNullable = true;
				tableColumn79.IsPrimaryKey = false;
				tableColumn79.IsForeignKey = false;
				tableColumn79.IsReadOnly = false;
				tableColumn79.DefaultSetting = "";
				tableColumn79.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn79);
				TableSchema.TableColumn tableColumn80 = new TableSchema.TableColumn(table);
				tableColumn80.ColumnName = "tc_cotucungviem";
				tableColumn80.DataType = DbType.String;
				tableColumn80.MaxLength = 100;
				tableColumn80.AutoIncrement = false;
				tableColumn80.IsNullable = true;
				tableColumn80.IsPrimaryKey = false;
				tableColumn80.IsForeignKey = false;
				tableColumn80.IsReadOnly = false;
				tableColumn80.DefaultSetting = "";
				tableColumn80.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn80);
				TableSchema.TableColumn tableColumn81 = new TableSchema.TableColumn(table);
				tableColumn81.ColumnName = "solan_in";
				tableColumn81.DataType = DbType.Int32;
				tableColumn81.MaxLength = 0;
				tableColumn81.AutoIncrement = false;
				tableColumn81.IsNullable = true;
				tableColumn81.IsPrimaryKey = false;
				tableColumn81.IsForeignKey = false;
				tableColumn81.IsReadOnly = false;
				tableColumn81.DefaultSetting = "((0))";
				tableColumn81.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn81);
				TableSchema.TableColumn tableColumn82 = new TableSchema.TableColumn(table);
				tableColumn82.ColumnName = "nguoi_in";
				tableColumn82.DataType = DbType.String;
				tableColumn82.MaxLength = 20;
				tableColumn82.AutoIncrement = false;
				tableColumn82.IsNullable = true;
				tableColumn82.IsPrimaryKey = false;
				tableColumn82.IsForeignKey = false;
				tableColumn82.IsReadOnly = false;
				tableColumn82.DefaultSetting = "";
				tableColumn82.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn82);
				TableSchema.TableColumn tableColumn83 = new TableSchema.TableColumn(table);
				tableColumn83.ColumnName = "ngay_in";
				tableColumn83.DataType = DbType.DateTime;
				tableColumn83.MaxLength = 0;
				tableColumn83.AutoIncrement = false;
				tableColumn83.IsNullable = true;
				tableColumn83.IsPrimaryKey = false;
				tableColumn83.IsForeignKey = false;
				tableColumn83.IsReadOnly = false;
				tableColumn83.DefaultSetting = "";
				tableColumn83.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn83);
				RecordBase<KcbBaCaytranhthai>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("kcb_ba_caytranhthai", table);
			}
		}

		// Token: 0x170004BC RID: 1212
		// (get) Token: 0x06000F80 RID: 3968 RVA: 0x000358C8 File Offset: 0x00033AC8
		// (set) Token: 0x06000F81 RID: 3969 RVA: 0x000358E5 File Offset: 0x00033AE5
		[Bindable(true)]
		[XmlAttribute("Id")]
		public long Id
		{
			get
			{
				return base.GetColumnValue<long>(KcbBaCaytranhthai.Columns.Id);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.Id, value);
			}
		}

		// Token: 0x170004BD RID: 1213
		// (get) Token: 0x06000F82 RID: 3970 RVA: 0x000358FC File Offset: 0x00033AFC
		// (set) Token: 0x06000F83 RID: 3971 RVA: 0x00035919 File Offset: 0x00033B19
		[Bindable(true)]
		[XmlAttribute("IdBenhnhan")]
		public long IdBenhnhan
		{
			get
			{
				return base.GetColumnValue<long>(KcbBaCaytranhthai.Columns.IdBenhnhan);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.IdBenhnhan, value);
			}
		}

		// Token: 0x170004BE RID: 1214
		// (get) Token: 0x06000F84 RID: 3972 RVA: 0x00035930 File Offset: 0x00033B30
		// (set) Token: 0x06000F85 RID: 3973 RVA: 0x0003594D File Offset: 0x00033B4D
		[XmlAttribute("MaLuotkham")]
		[Bindable(true)]
		public string MaLuotkham
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.MaLuotkham);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.MaLuotkham, value);
			}
		}

		// Token: 0x170004BF RID: 1215
		// (get) Token: 0x06000F86 RID: 3974 RVA: 0x00035960 File Offset: 0x00033B60
		// (set) Token: 0x06000F87 RID: 3975 RVA: 0x0003597D File Offset: 0x00033B7D
		[Bindable(true)]
		[XmlAttribute("TenBenhnhan")]
		public string TenBenhnhan
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.TenBenhnhan);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.TenBenhnhan, value);
			}
		}

		// Token: 0x170004C0 RID: 1216
		// (get) Token: 0x06000F88 RID: 3976 RVA: 0x00035990 File Offset: 0x00033B90
		// (set) Token: 0x06000F89 RID: 3977 RVA: 0x000359AD File Offset: 0x00033BAD
		[Bindable(true)]
		[XmlAttribute("SoBenhAn")]
		public string SoBenhAn
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.SoBenhAn);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.SoBenhAn, value);
			}
		}

		// Token: 0x170004C1 RID: 1217
		// (get) Token: 0x06000F8A RID: 3978 RVA: 0x000359C0 File Offset: 0x00033BC0
		// (set) Token: 0x06000F8B RID: 3979 RVA: 0x000359DD File Offset: 0x00033BDD
		[Bindable(true)]
		[XmlAttribute("LoaiBenhAn")]
		public string LoaiBenhAn
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.LoaiBenhAn);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.LoaiBenhAn, value);
			}
		}

		// Token: 0x170004C2 RID: 1218
		// (get) Token: 0x06000F8C RID: 3980 RVA: 0x000359F0 File Offset: 0x00033BF0
		// (set) Token: 0x06000F8D RID: 3981 RVA: 0x00035A0D File Offset: 0x00033C0D
		[XmlAttribute("IdBacsykham")]
		[Bindable(true)]
		public int? IdBacsykham
		{
			get
			{
				return base.GetColumnValue<int?>(KcbBaCaytranhthai.Columns.IdBacsykham);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.IdBacsykham, value);
			}
		}

		// Token: 0x170004C3 RID: 1219
		// (get) Token: 0x06000F8E RID: 3982 RVA: 0x00035A24 File Offset: 0x00033C24
		// (set) Token: 0x06000F8F RID: 3983 RVA: 0x00035A41 File Offset: 0x00033C41
		[Bindable(true)]
		[XmlAttribute("NgayThuchien")]
		public DateTime? NgayThuchien
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbBaCaytranhthai.Columns.NgayThuchien);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.NgayThuchien, value);
			}
		}

		// Token: 0x170004C4 RID: 1220
		// (get) Token: 0x06000F90 RID: 3984 RVA: 0x00035A58 File Offset: 0x00033C58
		// (set) Token: 0x06000F91 RID: 3985 RVA: 0x00035A75 File Offset: 0x00033C75
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
		public DateTime? NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbBaCaytranhthai.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.NgayTao, value);
			}
		}

		// Token: 0x170004C5 RID: 1221
		// (get) Token: 0x06000F92 RID: 3986 RVA: 0x00035A8C File Offset: 0x00033C8C
		// (set) Token: 0x06000F93 RID: 3987 RVA: 0x00035AA9 File Offset: 0x00033CA9
		[Bindable(true)]
		[XmlAttribute("NguoiTao")]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.NguoiTao, value);
			}
		}

		// Token: 0x170004C6 RID: 1222
		// (get) Token: 0x06000F94 RID: 3988 RVA: 0x00035ABC File Offset: 0x00033CBC
		// (set) Token: 0x06000F95 RID: 3989 RVA: 0x00035AD9 File Offset: 0x00033CD9
		[XmlAttribute("NgaySua")]
		[Bindable(true)]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbBaCaytranhthai.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.NgaySua, value);
			}
		}

		// Token: 0x170004C7 RID: 1223
		// (get) Token: 0x06000F96 RID: 3990 RVA: 0x00035AF0 File Offset: 0x00033CF0
		// (set) Token: 0x06000F97 RID: 3991 RVA: 0x00035B0D File Offset: 0x00033D0D
		[Bindable(true)]
		[XmlAttribute("NguoiSua")]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.NguoiSua, value);
			}
		}

		// Token: 0x170004C8 RID: 1224
		// (get) Token: 0x06000F98 RID: 3992 RVA: 0x00035B20 File Offset: 0x00033D20
		// (set) Token: 0x06000F99 RID: 3993 RVA: 0x00035B3D File Offset: 0x00033D3D
		[XmlAttribute("IpMactao")]
		[Bindable(true)]
		public string IpMactao
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.IpMactao);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.IpMactao, value);
			}
		}

		// Token: 0x170004C9 RID: 1225
		// (get) Token: 0x06000F9A RID: 3994 RVA: 0x00035B50 File Offset: 0x00033D50
		// (set) Token: 0x06000F9B RID: 3995 RVA: 0x00035B6D File Offset: 0x00033D6D
		[XmlAttribute("IpMacsua")]
		[Bindable(true)]
		public string IpMacsua
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.IpMacsua);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.IpMacsua, value);
			}
		}

		// Token: 0x170004CA RID: 1226
		// (get) Token: 0x06000F9C RID: 3996 RVA: 0x00035B80 File Offset: 0x00033D80
		// (set) Token: 0x06000F9D RID: 3997 RVA: 0x00035B9D File Offset: 0x00033D9D
		[XmlAttribute("NgayKham")]
		[Bindable(true)]
		public DateTime? NgayKham
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbBaCaytranhthai.Columns.NgayKham);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.NgayKham, value);
			}
		}

		// Token: 0x170004CB RID: 1227
		// (get) Token: 0x06000F9E RID: 3998 RVA: 0x00035BB4 File Offset: 0x00033DB4
		// (set) Token: 0x06000F9F RID: 3999 RVA: 0x00035BD1 File Offset: 0x00033DD1
		[Bindable(true)]
		[XmlAttribute("VanHoa")]
		public string VanHoa
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.VanHoa);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.VanHoa, value);
			}
		}

		// Token: 0x170004CC RID: 1228
		// (get) Token: 0x06000FA0 RID: 4000 RVA: 0x00035BE4 File Offset: 0x00033DE4
		// (set) Token: 0x06000FA1 RID: 4001 RVA: 0x00035C01 File Offset: 0x00033E01
		[XmlAttribute("NgheNghiep")]
		[Bindable(true)]
		public string NgheNghiep
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.NgheNghiep);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.NgheNghiep, value);
			}
		}

		// Token: 0x170004CD RID: 1229
		// (get) Token: 0x06000FA2 RID: 4002 RVA: 0x00035C14 File Offset: 0x00033E14
		// (set) Token: 0x06000FA3 RID: 4003 RVA: 0x00035C31 File Offset: 0x00033E31
		[XmlAttribute("DienThoai")]
		[Bindable(true)]
		public string DienThoai
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.DienThoai);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.DienThoai, value);
			}
		}

		// Token: 0x170004CE RID: 1230
		// (get) Token: 0x06000FA4 RID: 4004 RVA: 0x00035C44 File Offset: 0x00033E44
		// (set) Token: 0x06000FA5 RID: 4005 RVA: 0x00035C61 File Offset: 0x00033E61
		[Bindable(true)]
		[XmlAttribute("DiaChi")]
		public string DiaChi
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.DiaChi);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.DiaChi, value);
			}
		}

		// Token: 0x170004CF RID: 1231
		// (get) Token: 0x06000FA6 RID: 4006 RVA: 0x00035C74 File Offset: 0x00033E74
		// (set) Token: 0x06000FA7 RID: 4007 RVA: 0x00035C91 File Offset: 0x00033E91
		[XmlAttribute("ChongHovaten")]
		[Bindable(true)]
		public string ChongHovaten
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.ChongHovaten);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.ChongHovaten, value);
			}
		}

		// Token: 0x170004D0 RID: 1232
		// (get) Token: 0x06000FA8 RID: 4008 RVA: 0x00035CA4 File Offset: 0x00033EA4
		// (set) Token: 0x06000FA9 RID: 4009 RVA: 0x00035CC1 File Offset: 0x00033EC1
		[Bindable(true)]
		[XmlAttribute("ChongDiachi")]
		public string ChongDiachi
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.ChongDiachi);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.ChongDiachi, value);
			}
		}

		// Token: 0x170004D1 RID: 1233
		// (get) Token: 0x06000FAA RID: 4010 RVA: 0x00035CD4 File Offset: 0x00033ED4
		// (set) Token: 0x06000FAB RID: 4011 RVA: 0x00035CF1 File Offset: 0x00033EF1
		[XmlAttribute("ChongVanhoa")]
		[Bindable(true)]
		public string ChongVanhoa
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.ChongVanhoa);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.ChongVanhoa, value);
			}
		}

		// Token: 0x170004D2 RID: 1234
		// (get) Token: 0x06000FAC RID: 4012 RVA: 0x00035D04 File Offset: 0x00033F04
		// (set) Token: 0x06000FAD RID: 4013 RVA: 0x00035D21 File Offset: 0x00033F21
		[Bindable(true)]
		[XmlAttribute("ChongNghenghiep")]
		public string ChongNghenghiep
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.ChongNghenghiep);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.ChongNghenghiep, value);
			}
		}

		// Token: 0x170004D3 RID: 1235
		// (get) Token: 0x06000FAE RID: 4014 RVA: 0x00035D34 File Offset: 0x00033F34
		// (set) Token: 0x06000FAF RID: 4015 RVA: 0x00035D51 File Offset: 0x00033F51
		[Bindable(true)]
		[XmlAttribute("SkSolanmangthai")]
		public string SkSolanmangthai
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.SkSolanmangthai);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.SkSolanmangthai, value);
			}
		}

		// Token: 0x170004D4 RID: 1236
		// (get) Token: 0x06000FB0 RID: 4016 RVA: 0x00035D64 File Offset: 0x00033F64
		// (set) Token: 0x06000FB1 RID: 4017 RVA: 0x00035D81 File Offset: 0x00033F81
		[Bindable(true)]
		[XmlAttribute("SkSolansaythai")]
		public string SkSolansaythai
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.SkSolansaythai);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.SkSolansaythai, value);
			}
		}

		// Token: 0x170004D5 RID: 1237
		// (get) Token: 0x06000FB2 RID: 4018 RVA: 0x00035D94 File Offset: 0x00033F94
		// (set) Token: 0x06000FB3 RID: 4019 RVA: 0x00035DB1 File Offset: 0x00033FB1
		[XmlAttribute("SkSolannaohut")]
		[Bindable(true)]
		public string SkSolannaohut
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.SkSolannaohut);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.SkSolannaohut, value);
			}
		}

		// Token: 0x170004D6 RID: 1238
		// (get) Token: 0x06000FB4 RID: 4020 RVA: 0x00035DC4 File Offset: 0x00033FC4
		// (set) Token: 0x06000FB5 RID: 4021 RVA: 0x00035DE1 File Offset: 0x00033FE1
		[Bindable(true)]
		[XmlAttribute("SkSolande")]
		public string SkSolande
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.SkSolande);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.SkSolande, value);
			}
		}

		// Token: 0x170004D7 RID: 1239
		// (get) Token: 0x06000FB6 RID: 4022 RVA: 0x00035DF4 File Offset: 0x00033FF4
		// (set) Token: 0x06000FB7 RID: 4023 RVA: 0x00035E11 File Offset: 0x00034011
		[XmlAttribute("SkSocontrai")]
		[Bindable(true)]
		public string SkSocontrai
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.SkSocontrai);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.SkSocontrai, value);
			}
		}

		// Token: 0x170004D8 RID: 1240
		// (get) Token: 0x06000FB8 RID: 4024 RVA: 0x00035E24 File Offset: 0x00034024
		// (set) Token: 0x06000FB9 RID: 4025 RVA: 0x00035E41 File Offset: 0x00034041
		[Bindable(true)]
		[XmlAttribute("SkSocongai")]
		public string SkSocongai
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.SkSocongai);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.SkSocongai, value);
			}
		}

		// Token: 0x170004D9 RID: 1241
		// (get) Token: 0x06000FBA RID: 4026 RVA: 0x00035E54 File Offset: 0x00034054
		// (set) Token: 0x06000FBB RID: 4027 RVA: 0x00035E71 File Offset: 0x00034071
		[XmlAttribute("SkLancothaigannhat")]
		[Bindable(true)]
		public string SkLancothaigannhat
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.SkLancothaigannhat);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.SkLancothaigannhat, value);
			}
		}

		// Token: 0x170004DA RID: 1242
		// (get) Token: 0x06000FBC RID: 4028 RVA: 0x00035E84 File Offset: 0x00034084
		// (set) Token: 0x06000FBD RID: 4029 RVA: 0x00035EA1 File Offset: 0x000340A1
		[XmlAttribute("PkNgaykkc")]
		[Bindable(true)]
		public string PkNgaykkc
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.PkNgaykkc);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.PkNgaykkc, value);
			}
		}

		// Token: 0x170004DB RID: 1243
		// (get) Token: 0x06000FBE RID: 4030 RVA: 0x00035EB4 File Offset: 0x000340B4
		// (set) Token: 0x06000FBF RID: 4031 RVA: 0x00035ED1 File Offset: 0x000340D1
		[Bindable(true)]
		[XmlAttribute("PkTinhtrangkinh")]
		public string PkTinhtrangkinh
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.PkTinhtrangkinh);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.PkTinhtrangkinh, value);
			}
		}

		// Token: 0x170004DC RID: 1244
		// (get) Token: 0x06000FC0 RID: 4032 RVA: 0x00035EE4 File Offset: 0x000340E4
		// (set) Token: 0x06000FC1 RID: 4033 RVA: 0x00035F01 File Offset: 0x00034101
		[XmlAttribute("PkBenhphukhoakhac")]
		[Bindable(true)]
		public string PkBenhphukhoakhac
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.PkBenhphukhoakhac);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.PkBenhphukhoakhac, value);
			}
		}

		// Token: 0x170004DD RID: 1245
		// (get) Token: 0x06000FC2 RID: 4034 RVA: 0x00035F14 File Offset: 0x00034114
		// (set) Token: 0x06000FC3 RID: 4035 RVA: 0x00035F31 File Offset: 0x00034131
		[XmlAttribute("BtBenhphukhoa")]
		[Bindable(true)]
		public string BtBenhphukhoa
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.BtBenhphukhoa);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.BtBenhphukhoa, value);
			}
		}

		// Token: 0x170004DE RID: 1246
		// (get) Token: 0x06000FC4 RID: 4036 RVA: 0x00035F44 File Offset: 0x00034144
		// (set) Token: 0x06000FC5 RID: 4037 RVA: 0x00035F61 File Offset: 0x00034161
		[Bindable(true)]
		[XmlAttribute("BtThuocdadtribenh")]
		public string BtThuocdadtribenh
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.BtThuocdadtribenh);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.BtThuocdadtribenh, value);
			}
		}

		// Token: 0x170004DF RID: 1247
		// (get) Token: 0x06000FC6 RID: 4038 RVA: 0x00035F74 File Offset: 0x00034174
		// (set) Token: 0x06000FC7 RID: 4039 RVA: 0x00035F91 File Offset: 0x00034191
		[Bindable(true)]
		[XmlAttribute("BtDiungthuoc")]
		public string BtDiungthuoc
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.BtDiungthuoc);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.BtDiungthuoc, value);
			}
		}

		// Token: 0x170004E0 RID: 1248
		// (get) Token: 0x06000FC8 RID: 4040 RVA: 0x00035FA4 File Offset: 0x000341A4
		// (set) Token: 0x06000FC9 RID: 4041 RVA: 0x00035FC1 File Offset: 0x000341C1
		[Bindable(true)]
		[XmlAttribute("BtThuocdadtridiung")]
		public string BtThuocdadtridiung
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.BtThuocdadtridiung);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.BtThuocdadtridiung, value);
			}
		}

		// Token: 0x170004E1 RID: 1249
		// (get) Token: 0x06000FCA RID: 4042 RVA: 0x00035FD4 File Offset: 0x000341D4
		// (set) Token: 0x06000FCB RID: 4043 RVA: 0x00035FF1 File Offset: 0x000341F1
		[XmlAttribute("BtBenhnoikhoa")]
		[Bindable(true)]
		public string BtBenhnoikhoa
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.BtBenhnoikhoa);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.BtBenhnoikhoa, value);
			}
		}

		// Token: 0x170004E2 RID: 1250
		// (get) Token: 0x06000FCC RID: 4044 RVA: 0x00036004 File Offset: 0x00034204
		// (set) Token: 0x06000FCD RID: 4045 RVA: 0x00036021 File Offset: 0x00034221
		[XmlAttribute("KttHuyetap")]
		[Bindable(true)]
		public string KttHuyetap
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.KttHuyetap);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.KttHuyetap, value);
			}
		}

		// Token: 0x170004E3 RID: 1251
		// (get) Token: 0x06000FCE RID: 4046 RVA: 0x00036034 File Offset: 0x00034234
		// (set) Token: 0x06000FCF RID: 4047 RVA: 0x00036051 File Offset: 0x00034251
		[Bindable(true)]
		[XmlAttribute("KttCannang")]
		public string KttCannang
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.KttCannang);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.KttCannang, value);
			}
		}

		// Token: 0x170004E4 RID: 1252
		// (get) Token: 0x06000FD0 RID: 4048 RVA: 0x00036064 File Offset: 0x00034264
		// (set) Token: 0x06000FD1 RID: 4049 RVA: 0x00036081 File Offset: 0x00034281
		[XmlAttribute("KttTim")]
		[Bindable(true)]
		public string KttTim
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.KttTim);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.KttTim, value);
			}
		}

		// Token: 0x170004E5 RID: 1253
		// (get) Token: 0x06000FD2 RID: 4050 RVA: 0x00036094 File Offset: 0x00034294
		// (set) Token: 0x06000FD3 RID: 4051 RVA: 0x000360B1 File Offset: 0x000342B1
		[Bindable(true)]
		[XmlAttribute("KttPhoi")]
		public string KttPhoi
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.KttPhoi);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.KttPhoi, value);
			}
		}

		// Token: 0x170004E6 RID: 1254
		// (get) Token: 0x06000FD4 RID: 4052 RVA: 0x000360C4 File Offset: 0x000342C4
		// (set) Token: 0x06000FD5 RID: 4053 RVA: 0x000360E1 File Offset: 0x000342E1
		[Bindable(true)]
		[XmlAttribute("KttTieuhoa")]
		public string KttTieuhoa
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.KttTieuhoa);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.KttTieuhoa, value);
			}
		}

		// Token: 0x170004E7 RID: 1255
		// (get) Token: 0x06000FD6 RID: 4054 RVA: 0x000360F4 File Offset: 0x000342F4
		// (set) Token: 0x06000FD7 RID: 4055 RVA: 0x00036111 File Offset: 0x00034311
		[Bindable(true)]
		[XmlAttribute("XnHcg")]
		public string XnHcg
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.XnHcg);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.XnHcg, value);
			}
		}

		// Token: 0x170004E8 RID: 1256
		// (get) Token: 0x06000FD8 RID: 4056 RVA: 0x00036124 File Offset: 0x00034324
		// (set) Token: 0x06000FD9 RID: 4057 RVA: 0x00036141 File Offset: 0x00034341
		[XmlAttribute("XnSieuam")]
		[Bindable(true)]
		public string XnSieuam
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.XnSieuam);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.XnSieuam, value);
			}
		}

		// Token: 0x170004E9 RID: 1257
		// (get) Token: 0x06000FDA RID: 4058 RVA: 0x00036154 File Offset: 0x00034354
		// (set) Token: 0x06000FDB RID: 4059 RVA: 0x00036171 File Offset: 0x00034371
		[Bindable(true)]
		[XmlAttribute("TcAmhobt")]
		public string TcAmhobt
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.TcAmhobt);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.TcAmhobt, value);
			}
		}

		// Token: 0x170004EA RID: 1258
		// (get) Token: 0x06000FDC RID: 4060 RVA: 0x00036184 File Offset: 0x00034384
		// (set) Token: 0x06000FDD RID: 4061 RVA: 0x000361A1 File Offset: 0x000343A1
		[XmlAttribute("TcAmhoviem")]
		[Bindable(true)]
		public string TcAmhoviem
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.TcAmhoviem);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.TcAmhoviem, value);
			}
		}

		// Token: 0x170004EB RID: 1259
		// (get) Token: 0x06000FDE RID: 4062 RVA: 0x000361B4 File Offset: 0x000343B4
		// (set) Token: 0x06000FDF RID: 4063 RVA: 0x000361D1 File Offset: 0x000343D1
		[Bindable(true)]
		[XmlAttribute("TcAmhovettrang")]
		public string TcAmhovettrang
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.TcAmhovettrang);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.TcAmhovettrang, value);
			}
		}

		// Token: 0x170004EC RID: 1260
		// (get) Token: 0x06000FE0 RID: 4064 RVA: 0x000361E4 File Offset: 0x000343E4
		// (set) Token: 0x06000FE1 RID: 4065 RVA: 0x00036201 File Offset: 0x00034401
		[XmlAttribute("TcAmhosui")]
		[Bindable(true)]
		public string TcAmhosui
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.TcAmhosui);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.TcAmhosui, value);
			}
		}

		// Token: 0x170004ED RID: 1261
		// (get) Token: 0x06000FE2 RID: 4066 RVA: 0x00036214 File Offset: 0x00034414
		// (set) Token: 0x06000FE3 RID: 4067 RVA: 0x00036231 File Offset: 0x00034431
		[Bindable(true)]
		[XmlAttribute("TcAmdaobt")]
		public string TcAmdaobt
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.TcAmdaobt);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.TcAmdaobt, value);
			}
		}

		// Token: 0x170004EE RID: 1262
		// (get) Token: 0x06000FE4 RID: 4068 RVA: 0x00036244 File Offset: 0x00034444
		// (set) Token: 0x06000FE5 RID: 4069 RVA: 0x00036261 File Offset: 0x00034461
		[XmlAttribute("TcAmdaoviem")]
		[Bindable(true)]
		public string TcAmdaoviem
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.TcAmdaoviem);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.TcAmdaoviem, value);
			}
		}

		// Token: 0x170004EF RID: 1263
		// (get) Token: 0x06000FE6 RID: 4070 RVA: 0x00036274 File Offset: 0x00034474
		// (set) Token: 0x06000FE7 RID: 4071 RVA: 0x00036291 File Offset: 0x00034491
		[XmlAttribute("TcAmdaosui")]
		[Bindable(true)]
		public string TcAmdaosui
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.TcAmdaosui);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.TcAmdaosui, value);
			}
		}

		// Token: 0x170004F0 RID: 1264
		// (get) Token: 0x06000FE8 RID: 4072 RVA: 0x000362A4 File Offset: 0x000344A4
		// (set) Token: 0x06000FE9 RID: 4073 RVA: 0x000362C1 File Offset: 0x000344C1
		[Bindable(true)]
		[XmlAttribute("TcCotucungbt")]
		public string TcCotucungbt
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.TcCotucungbt);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.TcCotucungbt, value);
			}
		}

		// Token: 0x170004F1 RID: 1265
		// (get) Token: 0x06000FEA RID: 4074 RVA: 0x000362D4 File Offset: 0x000344D4
		// (set) Token: 0x06000FEB RID: 4075 RVA: 0x000362F1 File Offset: 0x000344F1
		[Bindable(true)]
		[XmlAttribute("TcCotucunglotuyen")]
		public string TcCotucunglotuyen
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.TcCotucunglotuyen);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.TcCotucunglotuyen, value);
			}
		}

		// Token: 0x170004F2 RID: 1266
		// (get) Token: 0x06000FEC RID: 4076 RVA: 0x00036304 File Offset: 0x00034504
		// (set) Token: 0x06000FED RID: 4077 RVA: 0x00036321 File Offset: 0x00034521
		[XmlAttribute("TcCotucungloet")]
		[Bindable(true)]
		public string TcCotucungloet
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.TcCotucungloet);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.TcCotucungloet, value);
			}
		}

		// Token: 0x170004F3 RID: 1267
		// (get) Token: 0x06000FEE RID: 4078 RVA: 0x00036334 File Offset: 0x00034534
		// (set) Token: 0x06000FEF RID: 4079 RVA: 0x00036351 File Offset: 0x00034551
		[Bindable(true)]
		[XmlAttribute("TcCotucungtrot")]
		public string TcCotucungtrot
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.TcCotucungtrot);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.TcCotucungtrot, value);
			}
		}

		// Token: 0x170004F4 RID: 1268
		// (get) Token: 0x06000FF0 RID: 4080 RVA: 0x00036364 File Offset: 0x00034564
		// (set) Token: 0x06000FF1 RID: 4081 RVA: 0x00036381 File Offset: 0x00034581
		[Bindable(true)]
		[XmlAttribute("TcTucungbt")]
		public string TcTucungbt
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.TcTucungbt);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.TcTucungbt, value);
			}
		}

		// Token: 0x170004F5 RID: 1269
		// (get) Token: 0x06000FF2 RID: 4082 RVA: 0x00036394 File Offset: 0x00034594
		// (set) Token: 0x06000FF3 RID: 4083 RVA: 0x000363B1 File Offset: 0x000345B1
		[XmlAttribute("TcTucungto")]
		[Bindable(true)]
		public string TcTucungto
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.TcTucungto);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.TcTucungto, value);
			}
		}

		// Token: 0x170004F6 RID: 1270
		// (get) Token: 0x06000FF4 RID: 4084 RVA: 0x000363C4 File Offset: 0x000345C4
		// (set) Token: 0x06000FF5 RID: 4085 RVA: 0x000363E1 File Offset: 0x000345E1
		[Bindable(true)]
		[XmlAttribute("TcPptraibt")]
		public string TcPptraibt
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.TcPptraibt);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.TcPptraibt, value);
			}
		}

		// Token: 0x170004F7 RID: 1271
		// (get) Token: 0x06000FF6 RID: 4086 RVA: 0x000363F4 File Offset: 0x000345F4
		// (set) Token: 0x06000FF7 RID: 4087 RVA: 0x00036411 File Offset: 0x00034611
		[XmlAttribute("TcPptraine")]
		[Bindable(true)]
		public string TcPptraine
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.TcPptraine);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.TcPptraine, value);
			}
		}

		// Token: 0x170004F8 RID: 1272
		// (get) Token: 0x06000FF8 RID: 4088 RVA: 0x00036424 File Offset: 0x00034624
		// (set) Token: 0x06000FF9 RID: 4089 RVA: 0x00036441 File Offset: 0x00034641
		[Bindable(true)]
		[XmlAttribute("TcPptraidau")]
		public string TcPptraidau
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.TcPptraidau);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.TcPptraidau, value);
			}
		}

		// Token: 0x170004F9 RID: 1273
		// (get) Token: 0x06000FFA RID: 4090 RVA: 0x00036454 File Offset: 0x00034654
		// (set) Token: 0x06000FFB RID: 4091 RVA: 0x00036471 File Offset: 0x00034671
		[XmlAttribute("TcPptraito")]
		[Bindable(true)]
		public string TcPptraito
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.TcPptraito);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.TcPptraito, value);
			}
		}

		// Token: 0x170004FA RID: 1274
		// (get) Token: 0x06000FFC RID: 4092 RVA: 0x00036484 File Offset: 0x00034684
		// (set) Token: 0x06000FFD RID: 4093 RVA: 0x000364A1 File Offset: 0x000346A1
		[Bindable(true)]
		[XmlAttribute("TcPpphaibt")]
		public string TcPpphaibt
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.TcPpphaibt);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.TcPpphaibt, value);
			}
		}

		// Token: 0x170004FB RID: 1275
		// (get) Token: 0x06000FFE RID: 4094 RVA: 0x000364B4 File Offset: 0x000346B4
		// (set) Token: 0x06000FFF RID: 4095 RVA: 0x000364D1 File Offset: 0x000346D1
		[XmlAttribute("TcPpphaine")]
		[Bindable(true)]
		public string TcPpphaine
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.TcPpphaine);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.TcPpphaine, value);
			}
		}

		// Token: 0x170004FC RID: 1276
		// (get) Token: 0x06001000 RID: 4096 RVA: 0x000364E4 File Offset: 0x000346E4
		// (set) Token: 0x06001001 RID: 4097 RVA: 0x00036501 File Offset: 0x00034701
		[Bindable(true)]
		[XmlAttribute("TcPpphaidau")]
		public string TcPpphaidau
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.TcPpphaidau);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.TcPpphaidau, value);
			}
		}

		// Token: 0x170004FD RID: 1277
		// (get) Token: 0x06001002 RID: 4098 RVA: 0x00036514 File Offset: 0x00034714
		// (set) Token: 0x06001003 RID: 4099 RVA: 0x00036531 File Offset: 0x00034731
		[XmlAttribute("TcPpphaito")]
		[Bindable(true)]
		public string TcPpphaito
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.TcPpphaito);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.TcPpphaito, value);
			}
		}

		// Token: 0x170004FE RID: 1278
		// (get) Token: 0x06001004 RID: 4100 RVA: 0x00036544 File Offset: 0x00034744
		// (set) Token: 0x06001005 RID: 4101 RVA: 0x00036561 File Offset: 0x00034761
		[Bindable(true)]
		[XmlAttribute("SlSaukinh")]
		public string SlSaukinh
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.SlSaukinh);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.SlSaukinh, value);
			}
		}

		// Token: 0x170004FF RID: 1279
		// (get) Token: 0x06001006 RID: 4102 RVA: 0x00036574 File Offset: 0x00034774
		// (set) Token: 0x06001007 RID: 4103 RVA: 0x00036591 File Offset: 0x00034791
		[Bindable(true)]
		[XmlAttribute("SlSauxaythaitunhien")]
		public string SlSauxaythaitunhien
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.SlSauxaythaitunhien);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.SlSauxaythaitunhien, value);
			}
		}

		// Token: 0x17000500 RID: 1280
		// (get) Token: 0x06001008 RID: 4104 RVA: 0x000365A4 File Offset: 0x000347A4
		// (set) Token: 0x06001009 RID: 4105 RVA: 0x000365C1 File Offset: 0x000347C1
		[Bindable(true)]
		[XmlAttribute("SlSauphathai")]
		public string SlSauphathai
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.SlSauphathai);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.SlSauphathai, value);
			}
		}

		// Token: 0x17000501 RID: 1281
		// (get) Token: 0x0600100A RID: 4106 RVA: 0x000365D4 File Offset: 0x000347D4
		// (set) Token: 0x0600100B RID: 4107 RVA: 0x000365F1 File Offset: 0x000347F1
		[XmlAttribute("SlSaude")]
		[Bindable(true)]
		public string SlSaude
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.SlSaude);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.SlSaude, value);
			}
		}

		// Token: 0x17000502 RID: 1282
		// (get) Token: 0x0600100C RID: 4108 RVA: 0x00036604 File Offset: 0x00034804
		// (set) Token: 0x0600100D RID: 4109 RVA: 0x00036621 File Offset: 0x00034821
		[Bindable(true)]
		[XmlAttribute("SlDangchoconbu")]
		public string SlDangchoconbu
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.SlDangchoconbu);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.SlDangchoconbu, value);
			}
		}

		// Token: 0x17000503 RID: 1283
		// (get) Token: 0x0600100E RID: 4110 RVA: 0x00036634 File Offset: 0x00034834
		// (set) Token: 0x0600100F RID: 4111 RVA: 0x00036651 File Offset: 0x00034851
		[Bindable(true)]
		[XmlAttribute("Ketluan")]
		public string Ketluan
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.Ketluan);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.Ketluan, value);
			}
		}

		// Token: 0x17000504 RID: 1284
		// (get) Token: 0x06001010 RID: 4112 RVA: 0x00036664 File Offset: 0x00034864
		// (set) Token: 0x06001011 RID: 4113 RVA: 0x00036681 File Offset: 0x00034881
		[XmlAttribute("QuatrinhCay")]
		[Bindable(true)]
		public string QuatrinhCay
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.QuatrinhCay);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.QuatrinhCay, value);
			}
		}

		// Token: 0x17000505 RID: 1285
		// (get) Token: 0x06001012 RID: 4114 RVA: 0x00036694 File Offset: 0x00034894
		// (set) Token: 0x06001013 RID: 4115 RVA: 0x000366B1 File Offset: 0x000348B1
		[XmlAttribute("Xutri")]
		[Bindable(true)]
		public string Xutri
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.Xutri);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.Xutri, value);
			}
		}

		// Token: 0x17000506 RID: 1286
		// (get) Token: 0x06001014 RID: 4116 RVA: 0x000366C4 File Offset: 0x000348C4
		// (set) Token: 0x06001015 RID: 4117 RVA: 0x000366E1 File Offset: 0x000348E1
		[Bindable(true)]
		[XmlAttribute("Tinhtrangsaucay")]
		public string Tinhtrangsaucay
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.Tinhtrangsaucay);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.Tinhtrangsaucay, value);
			}
		}

		// Token: 0x17000507 RID: 1287
		// (get) Token: 0x06001016 RID: 4118 RVA: 0x000366F4 File Offset: 0x000348F4
		// (set) Token: 0x06001017 RID: 4119 RVA: 0x00036711 File Offset: 0x00034911
		[XmlAttribute("IdDienbiencay")]
		[Bindable(true)]
		public int? IdDienbiencay
		{
			get
			{
				return base.GetColumnValue<int?>(KcbBaCaytranhthai.Columns.IdDienbiencay);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.IdDienbiencay, value);
			}
		}

		// Token: 0x17000508 RID: 1288
		// (get) Token: 0x06001018 RID: 4120 RVA: 0x00036728 File Offset: 0x00034928
		// (set) Token: 0x06001019 RID: 4121 RVA: 0x00036745 File Offset: 0x00034945
		[Bindable(true)]
		[XmlAttribute("BpDadung")]
		public string BpDadung
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.BpDadung);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.BpDadung, value);
			}
		}

		// Token: 0x17000509 RID: 1289
		// (get) Token: 0x0600101A RID: 4122 RVA: 0x00036758 File Offset: 0x00034958
		// (set) Token: 0x0600101B RID: 4123 RVA: 0x00036775 File Offset: 0x00034975
		[XmlAttribute("BpDangdung")]
		[Bindable(true)]
		public string BpDangdung
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.BpDangdung);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.BpDangdung, value);
			}
		}

		// Token: 0x1700050A RID: 1290
		// (get) Token: 0x0600101C RID: 4124 RVA: 0x00036788 File Offset: 0x00034988
		// (set) Token: 0x0600101D RID: 4125 RVA: 0x000367A5 File Offset: 0x000349A5
		[Bindable(true)]
		[XmlAttribute("KttMach")]
		public string KttMach
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.KttMach);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.KttMach, value);
			}
		}

		// Token: 0x1700050B RID: 1291
		// (get) Token: 0x0600101E RID: 4126 RVA: 0x000367B8 File Offset: 0x000349B8
		// (set) Token: 0x0600101F RID: 4127 RVA: 0x000367D5 File Offset: 0x000349D5
		[XmlAttribute("TcCotucungviem")]
		[Bindable(true)]
		public string TcCotucungviem
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.TcCotucungviem);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.TcCotucungviem, value);
			}
		}

		// Token: 0x1700050C RID: 1292
		// (get) Token: 0x06001020 RID: 4128 RVA: 0x000367E8 File Offset: 0x000349E8
		// (set) Token: 0x06001021 RID: 4129 RVA: 0x00036805 File Offset: 0x00034A05
		[XmlAttribute("SolanIn")]
		[Bindable(true)]
		public int? SolanIn
		{
			get
			{
				return base.GetColumnValue<int?>(KcbBaCaytranhthai.Columns.SolanIn);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.SolanIn, value);
			}
		}

		// Token: 0x1700050D RID: 1293
		// (get) Token: 0x06001022 RID: 4130 RVA: 0x0003681C File Offset: 0x00034A1C
		// (set) Token: 0x06001023 RID: 4131 RVA: 0x00036839 File Offset: 0x00034A39
		[Bindable(true)]
		[XmlAttribute("NguoiIn")]
		public string NguoiIn
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaCaytranhthai.Columns.NguoiIn);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.NguoiIn, value);
			}
		}

		// Token: 0x1700050E RID: 1294
		// (get) Token: 0x06001024 RID: 4132 RVA: 0x0003684C File Offset: 0x00034A4C
		// (set) Token: 0x06001025 RID: 4133 RVA: 0x00036869 File Offset: 0x00034A69
		[XmlAttribute("NgayIn")]
		[Bindable(true)]
		public DateTime? NgayIn
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbBaCaytranhthai.Columns.NgayIn);
			}
			set
			{
				base.SetColumnValue(KcbBaCaytranhthai.Columns.NgayIn, value);
			}
		}

		// Token: 0x06001026 RID: 4134 RVA: 0x00036880 File Offset: 0x00034A80
		public static void Insert(long varIdBenhnhan, string varMaLuotkham, string varTenBenhnhan, string varSoBenhAn, string varLoaiBenhAn, int? varIdBacsykham, DateTime? varNgayThuchien, DateTime? varNgayTao, string varNguoiTao, DateTime? varNgaySua, string varNguoiSua, string varIpMactao, string varIpMacsua, DateTime? varNgayKham, string varVanHoa, string varNgheNghiep, string varDienThoai, string varDiaChi, string varChongHovaten, string varChongDiachi, string varChongVanhoa, string varChongNghenghiep, string varSkSolanmangthai, string varSkSolansaythai, string varSkSolannaohut, string varSkSolande, string varSkSocontrai, string varSkSocongai, string varSkLancothaigannhat, string varPkNgaykkc, string varPkTinhtrangkinh, string varPkBenhphukhoakhac, string varBtBenhphukhoa, string varBtThuocdadtribenh, string varBtDiungthuoc, string varBtThuocdadtridiung, string varBtBenhnoikhoa, string varKttHuyetap, string varKttCannang, string varKttTim, string varKttPhoi, string varKttTieuhoa, string varXnHcg, string varXnSieuam, string varTcAmhobt, string varTcAmhoviem, string varTcAmhovettrang, string varTcAmhosui, string varTcAmdaobt, string varTcAmdaoviem, string varTcAmdaosui, string varTcCotucungbt, string varTcCotucunglotuyen, string varTcCotucungloet, string varTcCotucungtrot, string varTcTucungbt, string varTcTucungto, string varTcPptraibt, string varTcPptraine, string varTcPptraidau, string varTcPptraito, string varTcPpphaibt, string varTcPpphaine, string varTcPpphaidau, string varTcPpphaito, string varSlSaukinh, string varSlSauxaythaitunhien, string varSlSauphathai, string varSlSaude, string varSlDangchoconbu, string varKetluan, string varQuatrinhCay, string varXutri, string varTinhtrangsaucay, int? varIdDienbiencay, string varBpDadung, string varBpDangdung, string varKttMach, string varTcCotucungviem, int? varSolanIn, string varNguoiIn, DateTime? varNgayIn)
		{
			KcbBaCaytranhthai kcbBaCaytranhthai = new KcbBaCaytranhthai();
			kcbBaCaytranhthai.IdBenhnhan = varIdBenhnhan;
			kcbBaCaytranhthai.MaLuotkham = varMaLuotkham;
			kcbBaCaytranhthai.TenBenhnhan = varTenBenhnhan;
			kcbBaCaytranhthai.SoBenhAn = varSoBenhAn;
			kcbBaCaytranhthai.LoaiBenhAn = varLoaiBenhAn;
			kcbBaCaytranhthai.IdBacsykham = varIdBacsykham;
			kcbBaCaytranhthai.NgayThuchien = varNgayThuchien;
			kcbBaCaytranhthai.NgayTao = varNgayTao;
			kcbBaCaytranhthai.NguoiTao = varNguoiTao;
			kcbBaCaytranhthai.NgaySua = varNgaySua;
			kcbBaCaytranhthai.NguoiSua = varNguoiSua;
			kcbBaCaytranhthai.IpMactao = varIpMactao;
			kcbBaCaytranhthai.IpMacsua = varIpMacsua;
			kcbBaCaytranhthai.NgayKham = varNgayKham;
			kcbBaCaytranhthai.VanHoa = varVanHoa;
			kcbBaCaytranhthai.NgheNghiep = varNgheNghiep;
			kcbBaCaytranhthai.DienThoai = varDienThoai;
			kcbBaCaytranhthai.DiaChi = varDiaChi;
			kcbBaCaytranhthai.ChongHovaten = varChongHovaten;
			kcbBaCaytranhthai.ChongDiachi = varChongDiachi;
			kcbBaCaytranhthai.ChongVanhoa = varChongVanhoa;
			kcbBaCaytranhthai.ChongNghenghiep = varChongNghenghiep;
			kcbBaCaytranhthai.SkSolanmangthai = varSkSolanmangthai;
			kcbBaCaytranhthai.SkSolansaythai = varSkSolansaythai;
			kcbBaCaytranhthai.SkSolannaohut = varSkSolannaohut;
			kcbBaCaytranhthai.SkSolande = varSkSolande;
			kcbBaCaytranhthai.SkSocontrai = varSkSocontrai;
			kcbBaCaytranhthai.SkSocongai = varSkSocongai;
			kcbBaCaytranhthai.SkLancothaigannhat = varSkLancothaigannhat;
			kcbBaCaytranhthai.PkNgaykkc = varPkNgaykkc;
			kcbBaCaytranhthai.PkTinhtrangkinh = varPkTinhtrangkinh;
			kcbBaCaytranhthai.PkBenhphukhoakhac = varPkBenhphukhoakhac;
			kcbBaCaytranhthai.BtBenhphukhoa = varBtBenhphukhoa;
			kcbBaCaytranhthai.BtThuocdadtribenh = varBtThuocdadtribenh;
			kcbBaCaytranhthai.BtDiungthuoc = varBtDiungthuoc;
			kcbBaCaytranhthai.BtThuocdadtridiung = varBtThuocdadtridiung;
			kcbBaCaytranhthai.BtBenhnoikhoa = varBtBenhnoikhoa;
			kcbBaCaytranhthai.KttHuyetap = varKttHuyetap;
			kcbBaCaytranhthai.KttCannang = varKttCannang;
			kcbBaCaytranhthai.KttTim = varKttTim;
			kcbBaCaytranhthai.KttPhoi = varKttPhoi;
			kcbBaCaytranhthai.KttTieuhoa = varKttTieuhoa;
			kcbBaCaytranhthai.XnHcg = varXnHcg;
			kcbBaCaytranhthai.XnSieuam = varXnSieuam;
			kcbBaCaytranhthai.TcAmhobt = varTcAmhobt;
			kcbBaCaytranhthai.TcAmhoviem = varTcAmhoviem;
			kcbBaCaytranhthai.TcAmhovettrang = varTcAmhovettrang;
			kcbBaCaytranhthai.TcAmhosui = varTcAmhosui;
			kcbBaCaytranhthai.TcAmdaobt = varTcAmdaobt;
			kcbBaCaytranhthai.TcAmdaoviem = varTcAmdaoviem;
			kcbBaCaytranhthai.TcAmdaosui = varTcAmdaosui;
			kcbBaCaytranhthai.TcCotucungbt = varTcCotucungbt;
			kcbBaCaytranhthai.TcCotucunglotuyen = varTcCotucunglotuyen;
			kcbBaCaytranhthai.TcCotucungloet = varTcCotucungloet;
			kcbBaCaytranhthai.TcCotucungtrot = varTcCotucungtrot;
			kcbBaCaytranhthai.TcTucungbt = varTcTucungbt;
			kcbBaCaytranhthai.TcTucungto = varTcTucungto;
			kcbBaCaytranhthai.TcPptraibt = varTcPptraibt;
			kcbBaCaytranhthai.TcPptraine = varTcPptraine;
			kcbBaCaytranhthai.TcPptraidau = varTcPptraidau;
			kcbBaCaytranhthai.TcPptraito = varTcPptraito;
			kcbBaCaytranhthai.TcPpphaibt = varTcPpphaibt;
			kcbBaCaytranhthai.TcPpphaine = varTcPpphaine;
			kcbBaCaytranhthai.TcPpphaidau = varTcPpphaidau;
			kcbBaCaytranhthai.TcPpphaito = varTcPpphaito;
			kcbBaCaytranhthai.SlSaukinh = varSlSaukinh;
			kcbBaCaytranhthai.SlSauxaythaitunhien = varSlSauxaythaitunhien;
			kcbBaCaytranhthai.SlSauphathai = varSlSauphathai;
			kcbBaCaytranhthai.SlSaude = varSlSaude;
			kcbBaCaytranhthai.SlDangchoconbu = varSlDangchoconbu;
			kcbBaCaytranhthai.Ketluan = varKetluan;
			kcbBaCaytranhthai.QuatrinhCay = varQuatrinhCay;
			kcbBaCaytranhthai.Xutri = varXutri;
			kcbBaCaytranhthai.Tinhtrangsaucay = varTinhtrangsaucay;
			kcbBaCaytranhthai.IdDienbiencay = varIdDienbiencay;
			kcbBaCaytranhthai.BpDadung = varBpDadung;
			kcbBaCaytranhthai.BpDangdung = varBpDangdung;
			kcbBaCaytranhthai.KttMach = varKttMach;
			kcbBaCaytranhthai.TcCotucungviem = varTcCotucungviem;
			kcbBaCaytranhthai.SolanIn = varSolanIn;
			kcbBaCaytranhthai.NguoiIn = varNguoiIn;
			kcbBaCaytranhthai.NgayIn = varNgayIn;
			if (HttpContext.Current != null)
			{
				kcbBaCaytranhthai.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbBaCaytranhthai.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06001027 RID: 4135 RVA: 0x00036BB4 File Offset: 0x00034DB4
		public static void Update(long varId, long varIdBenhnhan, string varMaLuotkham, string varTenBenhnhan, string varSoBenhAn, string varLoaiBenhAn, int? varIdBacsykham, DateTime? varNgayThuchien, DateTime? varNgayTao, string varNguoiTao, DateTime? varNgaySua, string varNguoiSua, string varIpMactao, string varIpMacsua, DateTime? varNgayKham, string varVanHoa, string varNgheNghiep, string varDienThoai, string varDiaChi, string varChongHovaten, string varChongDiachi, string varChongVanhoa, string varChongNghenghiep, string varSkSolanmangthai, string varSkSolansaythai, string varSkSolannaohut, string varSkSolande, string varSkSocontrai, string varSkSocongai, string varSkLancothaigannhat, string varPkNgaykkc, string varPkTinhtrangkinh, string varPkBenhphukhoakhac, string varBtBenhphukhoa, string varBtThuocdadtribenh, string varBtDiungthuoc, string varBtThuocdadtridiung, string varBtBenhnoikhoa, string varKttHuyetap, string varKttCannang, string varKttTim, string varKttPhoi, string varKttTieuhoa, string varXnHcg, string varXnSieuam, string varTcAmhobt, string varTcAmhoviem, string varTcAmhovettrang, string varTcAmhosui, string varTcAmdaobt, string varTcAmdaoviem, string varTcAmdaosui, string varTcCotucungbt, string varTcCotucunglotuyen, string varTcCotucungloet, string varTcCotucungtrot, string varTcTucungbt, string varTcTucungto, string varTcPptraibt, string varTcPptraine, string varTcPptraidau, string varTcPptraito, string varTcPpphaibt, string varTcPpphaine, string varTcPpphaidau, string varTcPpphaito, string varSlSaukinh, string varSlSauxaythaitunhien, string varSlSauphathai, string varSlSaude, string varSlDangchoconbu, string varKetluan, string varQuatrinhCay, string varXutri, string varTinhtrangsaucay, int? varIdDienbiencay, string varBpDadung, string varBpDangdung, string varKttMach, string varTcCotucungviem, int? varSolanIn, string varNguoiIn, DateTime? varNgayIn)
		{
			KcbBaCaytranhthai kcbBaCaytranhthai = new KcbBaCaytranhthai();
			kcbBaCaytranhthai.Id = varId;
			kcbBaCaytranhthai.IdBenhnhan = varIdBenhnhan;
			kcbBaCaytranhthai.MaLuotkham = varMaLuotkham;
			kcbBaCaytranhthai.TenBenhnhan = varTenBenhnhan;
			kcbBaCaytranhthai.SoBenhAn = varSoBenhAn;
			kcbBaCaytranhthai.LoaiBenhAn = varLoaiBenhAn;
			kcbBaCaytranhthai.IdBacsykham = varIdBacsykham;
			kcbBaCaytranhthai.NgayThuchien = varNgayThuchien;
			kcbBaCaytranhthai.NgayTao = varNgayTao;
			kcbBaCaytranhthai.NguoiTao = varNguoiTao;
			kcbBaCaytranhthai.NgaySua = varNgaySua;
			kcbBaCaytranhthai.NguoiSua = varNguoiSua;
			kcbBaCaytranhthai.IpMactao = varIpMactao;
			kcbBaCaytranhthai.IpMacsua = varIpMacsua;
			kcbBaCaytranhthai.NgayKham = varNgayKham;
			kcbBaCaytranhthai.VanHoa = varVanHoa;
			kcbBaCaytranhthai.NgheNghiep = varNgheNghiep;
			kcbBaCaytranhthai.DienThoai = varDienThoai;
			kcbBaCaytranhthai.DiaChi = varDiaChi;
			kcbBaCaytranhthai.ChongHovaten = varChongHovaten;
			kcbBaCaytranhthai.ChongDiachi = varChongDiachi;
			kcbBaCaytranhthai.ChongVanhoa = varChongVanhoa;
			kcbBaCaytranhthai.ChongNghenghiep = varChongNghenghiep;
			kcbBaCaytranhthai.SkSolanmangthai = varSkSolanmangthai;
			kcbBaCaytranhthai.SkSolansaythai = varSkSolansaythai;
			kcbBaCaytranhthai.SkSolannaohut = varSkSolannaohut;
			kcbBaCaytranhthai.SkSolande = varSkSolande;
			kcbBaCaytranhthai.SkSocontrai = varSkSocontrai;
			kcbBaCaytranhthai.SkSocongai = varSkSocongai;
			kcbBaCaytranhthai.SkLancothaigannhat = varSkLancothaigannhat;
			kcbBaCaytranhthai.PkNgaykkc = varPkNgaykkc;
			kcbBaCaytranhthai.PkTinhtrangkinh = varPkTinhtrangkinh;
			kcbBaCaytranhthai.PkBenhphukhoakhac = varPkBenhphukhoakhac;
			kcbBaCaytranhthai.BtBenhphukhoa = varBtBenhphukhoa;
			kcbBaCaytranhthai.BtThuocdadtribenh = varBtThuocdadtribenh;
			kcbBaCaytranhthai.BtDiungthuoc = varBtDiungthuoc;
			kcbBaCaytranhthai.BtThuocdadtridiung = varBtThuocdadtridiung;
			kcbBaCaytranhthai.BtBenhnoikhoa = varBtBenhnoikhoa;
			kcbBaCaytranhthai.KttHuyetap = varKttHuyetap;
			kcbBaCaytranhthai.KttCannang = varKttCannang;
			kcbBaCaytranhthai.KttTim = varKttTim;
			kcbBaCaytranhthai.KttPhoi = varKttPhoi;
			kcbBaCaytranhthai.KttTieuhoa = varKttTieuhoa;
			kcbBaCaytranhthai.XnHcg = varXnHcg;
			kcbBaCaytranhthai.XnSieuam = varXnSieuam;
			kcbBaCaytranhthai.TcAmhobt = varTcAmhobt;
			kcbBaCaytranhthai.TcAmhoviem = varTcAmhoviem;
			kcbBaCaytranhthai.TcAmhovettrang = varTcAmhovettrang;
			kcbBaCaytranhthai.TcAmhosui = varTcAmhosui;
			kcbBaCaytranhthai.TcAmdaobt = varTcAmdaobt;
			kcbBaCaytranhthai.TcAmdaoviem = varTcAmdaoviem;
			kcbBaCaytranhthai.TcAmdaosui = varTcAmdaosui;
			kcbBaCaytranhthai.TcCotucungbt = varTcCotucungbt;
			kcbBaCaytranhthai.TcCotucunglotuyen = varTcCotucunglotuyen;
			kcbBaCaytranhthai.TcCotucungloet = varTcCotucungloet;
			kcbBaCaytranhthai.TcCotucungtrot = varTcCotucungtrot;
			kcbBaCaytranhthai.TcTucungbt = varTcTucungbt;
			kcbBaCaytranhthai.TcTucungto = varTcTucungto;
			kcbBaCaytranhthai.TcPptraibt = varTcPptraibt;
			kcbBaCaytranhthai.TcPptraine = varTcPptraine;
			kcbBaCaytranhthai.TcPptraidau = varTcPptraidau;
			kcbBaCaytranhthai.TcPptraito = varTcPptraito;
			kcbBaCaytranhthai.TcPpphaibt = varTcPpphaibt;
			kcbBaCaytranhthai.TcPpphaine = varTcPpphaine;
			kcbBaCaytranhthai.TcPpphaidau = varTcPpphaidau;
			kcbBaCaytranhthai.TcPpphaito = varTcPpphaito;
			kcbBaCaytranhthai.SlSaukinh = varSlSaukinh;
			kcbBaCaytranhthai.SlSauxaythaitunhien = varSlSauxaythaitunhien;
			kcbBaCaytranhthai.SlSauphathai = varSlSauphathai;
			kcbBaCaytranhthai.SlSaude = varSlSaude;
			kcbBaCaytranhthai.SlDangchoconbu = varSlDangchoconbu;
			kcbBaCaytranhthai.Ketluan = varKetluan;
			kcbBaCaytranhthai.QuatrinhCay = varQuatrinhCay;
			kcbBaCaytranhthai.Xutri = varXutri;
			kcbBaCaytranhthai.Tinhtrangsaucay = varTinhtrangsaucay;
			kcbBaCaytranhthai.IdDienbiencay = varIdDienbiencay;
			kcbBaCaytranhthai.BpDadung = varBpDadung;
			kcbBaCaytranhthai.BpDangdung = varBpDangdung;
			kcbBaCaytranhthai.KttMach = varKttMach;
			kcbBaCaytranhthai.TcCotucungviem = varTcCotucungviem;
			kcbBaCaytranhthai.SolanIn = varSolanIn;
			kcbBaCaytranhthai.NguoiIn = varNguoiIn;
			kcbBaCaytranhthai.NgayIn = varNgayIn;
			kcbBaCaytranhthai.IsNew = false;
			if (HttpContext.Current != null)
			{
				kcbBaCaytranhthai.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbBaCaytranhthai.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x1700050F RID: 1295
		// (get) Token: 0x06001028 RID: 4136 RVA: 0x00036EF8 File Offset: 0x000350F8
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[0];
			}
		}

		// Token: 0x17000510 RID: 1296
		// (get) Token: 0x06001029 RID: 4137 RVA: 0x00036F1C File Offset: 0x0003511C
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[1];
			}
		}

		// Token: 0x17000511 RID: 1297
		// (get) Token: 0x0600102A RID: 4138 RVA: 0x00036F40 File Offset: 0x00035140
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[2];
			}
		}

		// Token: 0x17000512 RID: 1298
		// (get) Token: 0x0600102B RID: 4139 RVA: 0x00036F64 File Offset: 0x00035164
		public static TableSchema.TableColumn TenBenhnhanColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[3];
			}
		}

		// Token: 0x17000513 RID: 1299
		// (get) Token: 0x0600102C RID: 4140 RVA: 0x00036F88 File Offset: 0x00035188
		public static TableSchema.TableColumn SoBenhAnColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[4];
			}
		}

		// Token: 0x17000514 RID: 1300
		// (get) Token: 0x0600102D RID: 4141 RVA: 0x00036FAC File Offset: 0x000351AC
		public static TableSchema.TableColumn LoaiBenhAnColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[5];
			}
		}

		// Token: 0x17000515 RID: 1301
		// (get) Token: 0x0600102E RID: 4142 RVA: 0x00036FD0 File Offset: 0x000351D0
		public static TableSchema.TableColumn IdBacsykhamColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[6];
			}
		}

		// Token: 0x17000516 RID: 1302
		// (get) Token: 0x0600102F RID: 4143 RVA: 0x00036FF4 File Offset: 0x000351F4
		public static TableSchema.TableColumn NgayThuchienColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[7];
			}
		}

		// Token: 0x17000517 RID: 1303
		// (get) Token: 0x06001030 RID: 4144 RVA: 0x00037018 File Offset: 0x00035218
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[8];
			}
		}

		// Token: 0x17000518 RID: 1304
		// (get) Token: 0x06001031 RID: 4145 RVA: 0x0003703C File Offset: 0x0003523C
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[9];
			}
		}

		// Token: 0x17000519 RID: 1305
		// (get) Token: 0x06001032 RID: 4146 RVA: 0x00037060 File Offset: 0x00035260
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[10];
			}
		}

		// Token: 0x1700051A RID: 1306
		// (get) Token: 0x06001033 RID: 4147 RVA: 0x00037084 File Offset: 0x00035284
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[11];
			}
		}

		// Token: 0x1700051B RID: 1307
		// (get) Token: 0x06001034 RID: 4148 RVA: 0x000370A8 File Offset: 0x000352A8
		public static TableSchema.TableColumn IpMactaoColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[12];
			}
		}

		// Token: 0x1700051C RID: 1308
		// (get) Token: 0x06001035 RID: 4149 RVA: 0x000370CC File Offset: 0x000352CC
		public static TableSchema.TableColumn IpMacsuaColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[13];
			}
		}

		// Token: 0x1700051D RID: 1309
		// (get) Token: 0x06001036 RID: 4150 RVA: 0x000370F0 File Offset: 0x000352F0
		public static TableSchema.TableColumn NgayKhamColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[14];
			}
		}

		// Token: 0x1700051E RID: 1310
		// (get) Token: 0x06001037 RID: 4151 RVA: 0x00037114 File Offset: 0x00035314
		public static TableSchema.TableColumn VanHoaColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[15];
			}
		}

		// Token: 0x1700051F RID: 1311
		// (get) Token: 0x06001038 RID: 4152 RVA: 0x00037138 File Offset: 0x00035338
		public static TableSchema.TableColumn NgheNghiepColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[16];
			}
		}

		// Token: 0x17000520 RID: 1312
		// (get) Token: 0x06001039 RID: 4153 RVA: 0x0003715C File Offset: 0x0003535C
		public static TableSchema.TableColumn DienThoaiColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[17];
			}
		}

		// Token: 0x17000521 RID: 1313
		// (get) Token: 0x0600103A RID: 4154 RVA: 0x00037180 File Offset: 0x00035380
		public static TableSchema.TableColumn DiaChiColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[18];
			}
		}

		// Token: 0x17000522 RID: 1314
		// (get) Token: 0x0600103B RID: 4155 RVA: 0x000371A4 File Offset: 0x000353A4
		public static TableSchema.TableColumn ChongHovatenColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[19];
			}
		}

		// Token: 0x17000523 RID: 1315
		// (get) Token: 0x0600103C RID: 4156 RVA: 0x000371C8 File Offset: 0x000353C8
		public static TableSchema.TableColumn ChongDiachiColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[20];
			}
		}

		// Token: 0x17000524 RID: 1316
		// (get) Token: 0x0600103D RID: 4157 RVA: 0x000371EC File Offset: 0x000353EC
		public static TableSchema.TableColumn ChongVanhoaColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[21];
			}
		}

		// Token: 0x17000525 RID: 1317
		// (get) Token: 0x0600103E RID: 4158 RVA: 0x00037210 File Offset: 0x00035410
		public static TableSchema.TableColumn ChongNghenghiepColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[22];
			}
		}

		// Token: 0x17000526 RID: 1318
		// (get) Token: 0x0600103F RID: 4159 RVA: 0x00037234 File Offset: 0x00035434
		public static TableSchema.TableColumn SkSolanmangthaiColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[23];
			}
		}

		// Token: 0x17000527 RID: 1319
		// (get) Token: 0x06001040 RID: 4160 RVA: 0x00037258 File Offset: 0x00035458
		public static TableSchema.TableColumn SkSolansaythaiColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[24];
			}
		}

		// Token: 0x17000528 RID: 1320
		// (get) Token: 0x06001041 RID: 4161 RVA: 0x0003727C File Offset: 0x0003547C
		public static TableSchema.TableColumn SkSolannaohutColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[25];
			}
		}

		// Token: 0x17000529 RID: 1321
		// (get) Token: 0x06001042 RID: 4162 RVA: 0x000372A0 File Offset: 0x000354A0
		public static TableSchema.TableColumn SkSolandeColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[26];
			}
		}

		// Token: 0x1700052A RID: 1322
		// (get) Token: 0x06001043 RID: 4163 RVA: 0x000372C4 File Offset: 0x000354C4
		public static TableSchema.TableColumn SkSocontraiColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[27];
			}
		}

		// Token: 0x1700052B RID: 1323
		// (get) Token: 0x06001044 RID: 4164 RVA: 0x000372E8 File Offset: 0x000354E8
		public static TableSchema.TableColumn SkSocongaiColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[28];
			}
		}

		// Token: 0x1700052C RID: 1324
		// (get) Token: 0x06001045 RID: 4165 RVA: 0x0003730C File Offset: 0x0003550C
		public static TableSchema.TableColumn SkLancothaigannhatColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[29];
			}
		}

		// Token: 0x1700052D RID: 1325
		// (get) Token: 0x06001046 RID: 4166 RVA: 0x00037330 File Offset: 0x00035530
		public static TableSchema.TableColumn PkNgaykkcColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[30];
			}
		}

		// Token: 0x1700052E RID: 1326
		// (get) Token: 0x06001047 RID: 4167 RVA: 0x00037354 File Offset: 0x00035554
		public static TableSchema.TableColumn PkTinhtrangkinhColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[31];
			}
		}

		// Token: 0x1700052F RID: 1327
		// (get) Token: 0x06001048 RID: 4168 RVA: 0x00037378 File Offset: 0x00035578
		public static TableSchema.TableColumn PkBenhphukhoakhacColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[32];
			}
		}

		// Token: 0x17000530 RID: 1328
		// (get) Token: 0x06001049 RID: 4169 RVA: 0x0003739C File Offset: 0x0003559C
		public static TableSchema.TableColumn BtBenhphukhoaColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[33];
			}
		}

		// Token: 0x17000531 RID: 1329
		// (get) Token: 0x0600104A RID: 4170 RVA: 0x000373C0 File Offset: 0x000355C0
		public static TableSchema.TableColumn BtThuocdadtribenhColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[34];
			}
		}

		// Token: 0x17000532 RID: 1330
		// (get) Token: 0x0600104B RID: 4171 RVA: 0x000373E4 File Offset: 0x000355E4
		public static TableSchema.TableColumn BtDiungthuocColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[35];
			}
		}

		// Token: 0x17000533 RID: 1331
		// (get) Token: 0x0600104C RID: 4172 RVA: 0x00037408 File Offset: 0x00035608
		public static TableSchema.TableColumn BtThuocdadtridiungColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[36];
			}
		}

		// Token: 0x17000534 RID: 1332
		// (get) Token: 0x0600104D RID: 4173 RVA: 0x0003742C File Offset: 0x0003562C
		public static TableSchema.TableColumn BtBenhnoikhoaColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[37];
			}
		}

		// Token: 0x17000535 RID: 1333
		// (get) Token: 0x0600104E RID: 4174 RVA: 0x00037450 File Offset: 0x00035650
		public static TableSchema.TableColumn KttHuyetapColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[38];
			}
		}

		// Token: 0x17000536 RID: 1334
		// (get) Token: 0x0600104F RID: 4175 RVA: 0x00037474 File Offset: 0x00035674
		public static TableSchema.TableColumn KttCannangColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[39];
			}
		}

		// Token: 0x17000537 RID: 1335
		// (get) Token: 0x06001050 RID: 4176 RVA: 0x00037498 File Offset: 0x00035698
		public static TableSchema.TableColumn KttTimColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[40];
			}
		}

		// Token: 0x17000538 RID: 1336
		// (get) Token: 0x06001051 RID: 4177 RVA: 0x000374BC File Offset: 0x000356BC
		public static TableSchema.TableColumn KttPhoiColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[41];
			}
		}

		// Token: 0x17000539 RID: 1337
		// (get) Token: 0x06001052 RID: 4178 RVA: 0x000374E0 File Offset: 0x000356E0
		public static TableSchema.TableColumn KttTieuhoaColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[42];
			}
		}

		// Token: 0x1700053A RID: 1338
		// (get) Token: 0x06001053 RID: 4179 RVA: 0x00037504 File Offset: 0x00035704
		public static TableSchema.TableColumn XnHcgColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[43];
			}
		}

		// Token: 0x1700053B RID: 1339
		// (get) Token: 0x06001054 RID: 4180 RVA: 0x00037528 File Offset: 0x00035728
		public static TableSchema.TableColumn XnSieuamColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[44];
			}
		}

		// Token: 0x1700053C RID: 1340
		// (get) Token: 0x06001055 RID: 4181 RVA: 0x0003754C File Offset: 0x0003574C
		public static TableSchema.TableColumn TcAmhobtColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[45];
			}
		}

		// Token: 0x1700053D RID: 1341
		// (get) Token: 0x06001056 RID: 4182 RVA: 0x00037570 File Offset: 0x00035770
		public static TableSchema.TableColumn TcAmhoviemColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[46];
			}
		}

		// Token: 0x1700053E RID: 1342
		// (get) Token: 0x06001057 RID: 4183 RVA: 0x00037594 File Offset: 0x00035794
		public static TableSchema.TableColumn TcAmhovettrangColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[47];
			}
		}

		// Token: 0x1700053F RID: 1343
		// (get) Token: 0x06001058 RID: 4184 RVA: 0x000375B8 File Offset: 0x000357B8
		public static TableSchema.TableColumn TcAmhosuiColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[48];
			}
		}

		// Token: 0x17000540 RID: 1344
		// (get) Token: 0x06001059 RID: 4185 RVA: 0x000375DC File Offset: 0x000357DC
		public static TableSchema.TableColumn TcAmdaobtColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[49];
			}
		}

		// Token: 0x17000541 RID: 1345
		// (get) Token: 0x0600105A RID: 4186 RVA: 0x00037600 File Offset: 0x00035800
		public static TableSchema.TableColumn TcAmdaoviemColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[50];
			}
		}

		// Token: 0x17000542 RID: 1346
		// (get) Token: 0x0600105B RID: 4187 RVA: 0x00037624 File Offset: 0x00035824
		public static TableSchema.TableColumn TcAmdaosuiColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[51];
			}
		}

		// Token: 0x17000543 RID: 1347
		// (get) Token: 0x0600105C RID: 4188 RVA: 0x00037648 File Offset: 0x00035848
		public static TableSchema.TableColumn TcCotucungbtColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[52];
			}
		}

		// Token: 0x17000544 RID: 1348
		// (get) Token: 0x0600105D RID: 4189 RVA: 0x0003766C File Offset: 0x0003586C
		public static TableSchema.TableColumn TcCotucunglotuyenColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[53];
			}
		}

		// Token: 0x17000545 RID: 1349
		// (get) Token: 0x0600105E RID: 4190 RVA: 0x00037690 File Offset: 0x00035890
		public static TableSchema.TableColumn TcCotucungloetColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[54];
			}
		}

		// Token: 0x17000546 RID: 1350
		// (get) Token: 0x0600105F RID: 4191 RVA: 0x000376B4 File Offset: 0x000358B4
		public static TableSchema.TableColumn TcCotucungtrotColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[55];
			}
		}

		// Token: 0x17000547 RID: 1351
		// (get) Token: 0x06001060 RID: 4192 RVA: 0x000376D8 File Offset: 0x000358D8
		public static TableSchema.TableColumn TcTucungbtColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[56];
			}
		}

		// Token: 0x17000548 RID: 1352
		// (get) Token: 0x06001061 RID: 4193 RVA: 0x000376FC File Offset: 0x000358FC
		public static TableSchema.TableColumn TcTucungtoColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[57];
			}
		}

		// Token: 0x17000549 RID: 1353
		// (get) Token: 0x06001062 RID: 4194 RVA: 0x00037720 File Offset: 0x00035920
		public static TableSchema.TableColumn TcPptraibtColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[58];
			}
		}

		// Token: 0x1700054A RID: 1354
		// (get) Token: 0x06001063 RID: 4195 RVA: 0x00037744 File Offset: 0x00035944
		public static TableSchema.TableColumn TcPptraineColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[59];
			}
		}

		// Token: 0x1700054B RID: 1355
		// (get) Token: 0x06001064 RID: 4196 RVA: 0x00037768 File Offset: 0x00035968
		public static TableSchema.TableColumn TcPptraidauColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[60];
			}
		}

		// Token: 0x1700054C RID: 1356
		// (get) Token: 0x06001065 RID: 4197 RVA: 0x0003778C File Offset: 0x0003598C
		public static TableSchema.TableColumn TcPptraitoColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[61];
			}
		}

		// Token: 0x1700054D RID: 1357
		// (get) Token: 0x06001066 RID: 4198 RVA: 0x000377B0 File Offset: 0x000359B0
		public static TableSchema.TableColumn TcPpphaibtColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[62];
			}
		}

		// Token: 0x1700054E RID: 1358
		// (get) Token: 0x06001067 RID: 4199 RVA: 0x000377D4 File Offset: 0x000359D4
		public static TableSchema.TableColumn TcPpphaineColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[63];
			}
		}

		// Token: 0x1700054F RID: 1359
		// (get) Token: 0x06001068 RID: 4200 RVA: 0x000377F8 File Offset: 0x000359F8
		public static TableSchema.TableColumn TcPpphaidauColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[64];
			}
		}

		// Token: 0x17000550 RID: 1360
		// (get) Token: 0x06001069 RID: 4201 RVA: 0x0003781C File Offset: 0x00035A1C
		public static TableSchema.TableColumn TcPpphaitoColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[65];
			}
		}

		// Token: 0x17000551 RID: 1361
		// (get) Token: 0x0600106A RID: 4202 RVA: 0x00037840 File Offset: 0x00035A40
		public static TableSchema.TableColumn SlSaukinhColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[66];
			}
		}

		// Token: 0x17000552 RID: 1362
		// (get) Token: 0x0600106B RID: 4203 RVA: 0x00037864 File Offset: 0x00035A64
		public static TableSchema.TableColumn SlSauxaythaitunhienColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[67];
			}
		}

		// Token: 0x17000553 RID: 1363
		// (get) Token: 0x0600106C RID: 4204 RVA: 0x00037888 File Offset: 0x00035A88
		public static TableSchema.TableColumn SlSauphathaiColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[68];
			}
		}

		// Token: 0x17000554 RID: 1364
		// (get) Token: 0x0600106D RID: 4205 RVA: 0x000378AC File Offset: 0x00035AAC
		public static TableSchema.TableColumn SlSaudeColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[69];
			}
		}

		// Token: 0x17000555 RID: 1365
		// (get) Token: 0x0600106E RID: 4206 RVA: 0x000378D0 File Offset: 0x00035AD0
		public static TableSchema.TableColumn SlDangchoconbuColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[70];
			}
		}

		// Token: 0x17000556 RID: 1366
		// (get) Token: 0x0600106F RID: 4207 RVA: 0x000378F4 File Offset: 0x00035AF4
		public static TableSchema.TableColumn KetluanColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[71];
			}
		}

		// Token: 0x17000557 RID: 1367
		// (get) Token: 0x06001070 RID: 4208 RVA: 0x00037918 File Offset: 0x00035B18
		public static TableSchema.TableColumn QuatrinhCayColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[72];
			}
		}

		// Token: 0x17000558 RID: 1368
		// (get) Token: 0x06001071 RID: 4209 RVA: 0x0003793C File Offset: 0x00035B3C
		public static TableSchema.TableColumn XutriColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[73];
			}
		}

		// Token: 0x17000559 RID: 1369
		// (get) Token: 0x06001072 RID: 4210 RVA: 0x00037960 File Offset: 0x00035B60
		public static TableSchema.TableColumn TinhtrangsaucayColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[74];
			}
		}

		// Token: 0x1700055A RID: 1370
		// (get) Token: 0x06001073 RID: 4211 RVA: 0x00037984 File Offset: 0x00035B84
		public static TableSchema.TableColumn IdDienbiencayColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[75];
			}
		}

		// Token: 0x1700055B RID: 1371
		// (get) Token: 0x06001074 RID: 4212 RVA: 0x000379A8 File Offset: 0x00035BA8
		public static TableSchema.TableColumn BpDadungColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[76];
			}
		}

		// Token: 0x1700055C RID: 1372
		// (get) Token: 0x06001075 RID: 4213 RVA: 0x000379CC File Offset: 0x00035BCC
		public static TableSchema.TableColumn BpDangdungColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[77];
			}
		}

		// Token: 0x1700055D RID: 1373
		// (get) Token: 0x06001076 RID: 4214 RVA: 0x000379F0 File Offset: 0x00035BF0
		public static TableSchema.TableColumn KttMachColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[78];
			}
		}

		// Token: 0x1700055E RID: 1374
		// (get) Token: 0x06001077 RID: 4215 RVA: 0x00037A14 File Offset: 0x00035C14
		public static TableSchema.TableColumn TcCotucungviemColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[79];
			}
		}

		// Token: 0x1700055F RID: 1375
		// (get) Token: 0x06001078 RID: 4216 RVA: 0x00037A38 File Offset: 0x00035C38
		public static TableSchema.TableColumn SolanInColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[80];
			}
		}

		// Token: 0x17000560 RID: 1376
		// (get) Token: 0x06001079 RID: 4217 RVA: 0x00037A5C File Offset: 0x00035C5C
		public static TableSchema.TableColumn NguoiInColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[81];
			}
		}

		// Token: 0x17000561 RID: 1377
		// (get) Token: 0x0600107A RID: 4218 RVA: 0x00037A80 File Offset: 0x00035C80
		public static TableSchema.TableColumn NgayInColumn
		{
			get
			{
				return KcbBaCaytranhthai.Schema.Columns[82];
			}
		}

		// Token: 0x0600107B RID: 4219 RVA: 0x00037AA4 File Offset: 0x00035CA4
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x0600107C RID: 4220 RVA: 0x00037ABC File Offset: 0x00035CBC
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x0600107D RID: 4221 RVA: 0x00037AD4 File Offset: 0x00035CD4
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x0600107E RID: 4222 RVA: 0x00037ADC File Offset: 0x00035CDC
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600107F RID: 4223 RVA: 0x00037AE5 File Offset: 0x00035CE5
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001080 RID: 4224 RVA: 0x00037AEE File Offset: 0x00035CEE
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001081 RID: 4225 RVA: 0x00037AF8 File Offset: 0x00035CF8
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06001082 RID: 4226 RVA: 0x00037B10 File Offset: 0x00035D10
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06001083 RID: 4227 RVA: 0x00037B28 File Offset: 0x00035D28
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06001084 RID: 4228 RVA: 0x00037B40 File Offset: 0x00035D40
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06001085 RID: 4229 RVA: 0x00037B58 File Offset: 0x00035D58
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06001086 RID: 4230 RVA: 0x00037B70 File Offset: 0x00035D70
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06001087 RID: 4231 RVA: 0x00037B87 File Offset: 0x00035D87
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06001088 RID: 4232 RVA: 0x00037B8F File Offset: 0x00035D8F
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06001089 RID: 4233 RVA: 0x00037B97 File Offset: 0x00035D97
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x0600108A RID: 4234 RVA: 0x00037BA0 File Offset: 0x00035DA0
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x0600108B RID: 4235 RVA: 0x00037BB8 File Offset: 0x00035DB8
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x0600108C RID: 4236 RVA: 0x00037BD0 File Offset: 0x00035DD0
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x0600108D RID: 4237 RVA: 0x00037BE8 File Offset: 0x00035DE8
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x0600108E RID: 4238 RVA: 0x00037BFF File Offset: 0x00035DFF
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x0600108F RID: 4239 RVA: 0x00037C0C File Offset: 0x00035E0C
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06001090 RID: 4240 RVA: 0x00037C24 File Offset: 0x00035E24
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06001091 RID: 4241 RVA: 0x00037C3C File Offset: 0x00035E3C
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06001092 RID: 4242 RVA: 0x00037C54 File Offset: 0x00035E54
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06001093 RID: 4243 RVA: 0x00037C6C File Offset: 0x00035E6C
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06001094 RID: 4244 RVA: 0x00037C84 File Offset: 0x00035E84
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06001095 RID: 4245 RVA: 0x00037C90 File Offset: 0x00035E90
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06001096 RID: 4246 RVA: 0x00037CA7 File Offset: 0x00035EA7
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06001097 RID: 4247 RVA: 0x00037CB0 File Offset: 0x00035EB0
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06001098 RID: 4248 RVA: 0x00037CBC File Offset: 0x00035EBC
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06001099 RID: 4249 RVA: 0x00037CD3 File Offset: 0x00035ED3
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x0600109A RID: 4250 RVA: 0x00037CDB File Offset: 0x00035EDB
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x0600109B RID: 4251 RVA: 0x00037CE3 File Offset: 0x00035EE3
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x0600109C RID: 4252 RVA: 0x00037CEC File Offset: 0x00035EEC
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x0600109D RID: 4253 RVA: 0x00037D03 File Offset: 0x00035F03
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x0600109E RID: 4254 RVA: 0x00037D0C File Offset: 0x00035F0C
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x0600109F RID: 4255 RVA: 0x00037D23 File Offset: 0x00035F23
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x060010A0 RID: 4256 RVA: 0x00037D2C File Offset: 0x00035F2C
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060010A1 RID: 4257 RVA: 0x00037D44 File Offset: 0x00035F44
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060010A2 RID: 4258 RVA: 0x00037D5C File Offset: 0x00035F5C
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020000A0 RID: 160
		public struct Columns
		{
			// Token: 0x04000300 RID: 768
			public static string Id = "Id";

			// Token: 0x04000301 RID: 769
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x04000302 RID: 770
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x04000303 RID: 771
			public static string TenBenhnhan = "ten_benhnhan";

			// Token: 0x04000304 RID: 772
			public static string SoBenhAn = "so_benh_an";

			// Token: 0x04000305 RID: 773
			public static string LoaiBenhAn = "loai_benh_an";

			// Token: 0x04000306 RID: 774
			public static string IdBacsykham = "id_bacsykham";

			// Token: 0x04000307 RID: 775
			public static string NgayThuchien = "ngay_thuchien";

			// Token: 0x04000308 RID: 776
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000309 RID: 777
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x0400030A RID: 778
			public static string NgaySua = "ngay_sua";

			// Token: 0x0400030B RID: 779
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x0400030C RID: 780
			public static string IpMactao = "ip_mactao";

			// Token: 0x0400030D RID: 781
			public static string IpMacsua = "ip_macsua";

			// Token: 0x0400030E RID: 782
			public static string NgayKham = "ngay_kham";

			// Token: 0x0400030F RID: 783
			public static string VanHoa = "van_hoa";

			// Token: 0x04000310 RID: 784
			public static string NgheNghiep = "nghe_nghiep";

			// Token: 0x04000311 RID: 785
			public static string DienThoai = "dien_thoai";

			// Token: 0x04000312 RID: 786
			public static string DiaChi = "dia_chi";

			// Token: 0x04000313 RID: 787
			public static string ChongHovaten = "chong_hovaten";

			// Token: 0x04000314 RID: 788
			public static string ChongDiachi = "chong_diachi";

			// Token: 0x04000315 RID: 789
			public static string ChongVanhoa = "chong_vanhoa";

			// Token: 0x04000316 RID: 790
			public static string ChongNghenghiep = "chong_nghenghiep";

			// Token: 0x04000317 RID: 791
			public static string SkSolanmangthai = "sk_solanmangthai";

			// Token: 0x04000318 RID: 792
			public static string SkSolansaythai = "sk_solansaythai";

			// Token: 0x04000319 RID: 793
			public static string SkSolannaohut = "sk_solannaohut";

			// Token: 0x0400031A RID: 794
			public static string SkSolande = "sk_solande";

			// Token: 0x0400031B RID: 795
			public static string SkSocontrai = "sk_socontrai";

			// Token: 0x0400031C RID: 796
			public static string SkSocongai = "sk_socongai";

			// Token: 0x0400031D RID: 797
			public static string SkLancothaigannhat = "sk_lancothaigannhat";

			// Token: 0x0400031E RID: 798
			public static string PkNgaykkc = "pk_ngaykkc";

			// Token: 0x0400031F RID: 799
			public static string PkTinhtrangkinh = "pk_tinhtrangkinh";

			// Token: 0x04000320 RID: 800
			public static string PkBenhphukhoakhac = "pk_benhphukhoakhac";

			// Token: 0x04000321 RID: 801
			public static string BtBenhphukhoa = "bt_benhphukhoa";

			// Token: 0x04000322 RID: 802
			public static string BtThuocdadtribenh = "bt_thuocdadtribenh";

			// Token: 0x04000323 RID: 803
			public static string BtDiungthuoc = "bt_diungthuoc";

			// Token: 0x04000324 RID: 804
			public static string BtThuocdadtridiung = "bt_thuocdadtridiung";

			// Token: 0x04000325 RID: 805
			public static string BtBenhnoikhoa = "bt_benhnoikhoa";

			// Token: 0x04000326 RID: 806
			public static string KttHuyetap = "ktt_huyetap";

			// Token: 0x04000327 RID: 807
			public static string KttCannang = "ktt_cannang";

			// Token: 0x04000328 RID: 808
			public static string KttTim = "ktt_tim";

			// Token: 0x04000329 RID: 809
			public static string KttPhoi = "ktt_phoi";

			// Token: 0x0400032A RID: 810
			public static string KttTieuhoa = "ktt_tieuhoa";

			// Token: 0x0400032B RID: 811
			public static string XnHcg = "xn_hcg";

			// Token: 0x0400032C RID: 812
			public static string XnSieuam = "xn_sieuam";

			// Token: 0x0400032D RID: 813
			public static string TcAmhobt = "tc_amhobt";

			// Token: 0x0400032E RID: 814
			public static string TcAmhoviem = "tc_amhoviem";

			// Token: 0x0400032F RID: 815
			public static string TcAmhovettrang = "tc_amhovettrang";

			// Token: 0x04000330 RID: 816
			public static string TcAmhosui = "tc_amhosui";

			// Token: 0x04000331 RID: 817
			public static string TcAmdaobt = "tc_amdaobt";

			// Token: 0x04000332 RID: 818
			public static string TcAmdaoviem = "tc_amdaoviem";

			// Token: 0x04000333 RID: 819
			public static string TcAmdaosui = "tc_amdaosui";

			// Token: 0x04000334 RID: 820
			public static string TcCotucungbt = "tc_cotucungbt";

			// Token: 0x04000335 RID: 821
			public static string TcCotucunglotuyen = "tc_cotucunglotuyen";

			// Token: 0x04000336 RID: 822
			public static string TcCotucungloet = "tc_cotucungloet";

			// Token: 0x04000337 RID: 823
			public static string TcCotucungtrot = "tc_cotucungtrot";

			// Token: 0x04000338 RID: 824
			public static string TcTucungbt = "tc_tucungbt";

			// Token: 0x04000339 RID: 825
			public static string TcTucungto = "tc_tucungto";

			// Token: 0x0400033A RID: 826
			public static string TcPptraibt = "tc_pptraibt";

			// Token: 0x0400033B RID: 827
			public static string TcPptraine = "tc_pptraine";

			// Token: 0x0400033C RID: 828
			public static string TcPptraidau = "tc_pptraidau";

			// Token: 0x0400033D RID: 829
			public static string TcPptraito = "tc_pptraito";

			// Token: 0x0400033E RID: 830
			public static string TcPpphaibt = "tc_ppphaibt";

			// Token: 0x0400033F RID: 831
			public static string TcPpphaine = "tc_ppphaine";

			// Token: 0x04000340 RID: 832
			public static string TcPpphaidau = "tc_ppphaidau";

			// Token: 0x04000341 RID: 833
			public static string TcPpphaito = "tc_ppphaito";

			// Token: 0x04000342 RID: 834
			public static string SlSaukinh = "sl_saukinh";

			// Token: 0x04000343 RID: 835
			public static string SlSauxaythaitunhien = "sl_sauxaythaitunhien";

			// Token: 0x04000344 RID: 836
			public static string SlSauphathai = "sl_sauphathai";

			// Token: 0x04000345 RID: 837
			public static string SlSaude = "sl_saude";

			// Token: 0x04000346 RID: 838
			public static string SlDangchoconbu = "sl_dangchoconbu";

			// Token: 0x04000347 RID: 839
			public static string Ketluan = "ketluan";

			// Token: 0x04000348 RID: 840
			public static string QuatrinhCay = "quatrinh_cay";

			// Token: 0x04000349 RID: 841
			public static string Xutri = "xutri";

			// Token: 0x0400034A RID: 842
			public static string Tinhtrangsaucay = "tinhtrangsaucay";

			// Token: 0x0400034B RID: 843
			public static string IdDienbiencay = "id_dienbiencay";

			// Token: 0x0400034C RID: 844
			public static string BpDadung = "bp_dadung";

			// Token: 0x0400034D RID: 845
			public static string BpDangdung = "bp_dangdung";

			// Token: 0x0400034E RID: 846
			public static string KttMach = "ktt_mach";

			// Token: 0x0400034F RID: 847
			public static string TcCotucungviem = "tc_cotucungviem";

			// Token: 0x04000350 RID: 848
			public static string SolanIn = "solan_in";

			// Token: 0x04000351 RID: 849
			public static string NguoiIn = "nguoi_in";

			// Token: 0x04000352 RID: 850
			public static string NgayIn = "ngay_in";
		}
	}
}
