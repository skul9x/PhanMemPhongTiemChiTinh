using System;
using System.Data;
using System.Xml.Serialization;

namespace SubSonic
{
	/// <summary>
	///
	/// </summary>
	// Token: 0x0200006C RID: 108
	public interface IRecordBase
	{
		/// <summary>
		/// Gets or sets a value indicating whether this instance is loaded.
		/// </summary>
		/// <value><c>true</c> if this instance is loaded; otherwise, <c>false</c>.</value>
		// Token: 0x1700010B RID: 267
		// (get) Token: 0x06000597 RID: 1431
		// (set) Token: 0x06000598 RID: 1432
		[XmlIgnore]
		[HiddenForDataBinding(true)]
		bool IsLoaded { get; set; }

		/// <summary>
		/// True if data in the object needs to be saved
		/// </summary>
		/// <value><c>true</c> if this instance is new; otherwise, <c>false</c>.</value>
		// Token: 0x1700010C RID: 268
		// (get) Token: 0x06000599 RID: 1433
		// (set) Token: 0x0600059A RID: 1434
		[XmlIgnore]
		[HiddenForDataBinding(true)]
		bool IsNew { get; set; }

		/// <summary>
		/// True if data in the object has been changed and differs from DB.
		/// </summary>
		/// <value><c>true</c> if this instance is dirty; otherwise, <c>false</c>.</value>
		// Token: 0x1700010D RID: 269
		// (get) Token: 0x0600059B RID: 1435
		[XmlIgnore]
		[HiddenForDataBinding(true)]
		bool IsDirty { get; }

		/// <summary>
		/// Name of the table
		/// </summary>
		/// <value>The name of the table.</value>
		// Token: 0x1700010E RID: 270
		// (get) Token: 0x0600059C RID: 1436
		[XmlIgnore]
		[HiddenForDataBinding(true)]
		string TableName { get; }

		/// <summary>
		/// Gets the name of the provider.
		/// </summary>
		/// <value>The name of the provider.</value>
		// Token: 0x1700010F RID: 271
		// (get) Token: 0x0600059D RID: 1437
		[XmlIgnore]
		[HiddenForDataBinding(true)]
		string ProviderName { get; }

		/// <summary>
		/// Automatically called upon object creation. Sets IsNew to true;
		/// </summary>
		// Token: 0x0600059E RID: 1438
		void MarkNew();

		/// <summary>
		/// Called after any property is set. Sets IsDirty to True.
		/// </summary>
		// Token: 0x0600059F RID: 1439
		void MarkClean();

		/// <summary>
		/// Marks the old.
		/// </summary>
		// Token: 0x060005A0 RID: 1440
		void MarkOld();

		/// <summary>
		/// Inspects this instance.
		/// </summary>
		/// <returns></returns>
		// Token: 0x060005A1 RID: 1441
		string Inspect();

		/// <summary>
		/// Inspects the specified use HTML.
		/// </summary>
		/// <param name="useHtml">if set to <c>true</c> [use HTML].</param>
		/// <returns></returns>
		// Token: 0x060005A2 RID: 1442
		string Inspect(bool useHtml);

		/// <summary>
		/// Convert the record to a string.
		/// </summary>
		/// <returns></returns>
		// Token: 0x060005A3 RID: 1443
		string ToString();

		/// <summary>
		/// Gets the type of the DB.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <returns></returns>
		// Token: 0x060005A4 RID: 1444
		DbType GetDBType(string columnName);

		/// <summary>
		/// Returns the current value of the primary key
		/// </summary>
		/// <returns></returns>
		// Token: 0x060005A5 RID: 1445
		object GetPrimaryKeyValue();

		/// <summary>
		/// Sets the column value.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <param name="oValue">The o value.</param>
		// Token: 0x060005A6 RID: 1446
		void SetColumnValue(string columnName, object oValue);

		/// <summary>
		/// Returns the current value of a column.
		/// </summary>
		/// <typeparam name="CT">The type of the T.</typeparam>
		/// <param name="columnName">Name of the column.</param>
		/// <returns></returns>
		// Token: 0x060005A7 RID: 1447
		CT GetColumnValue<CT>(string columnName);

		/// <summary>
		/// Gets the column value.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <returns></returns>
		// Token: 0x060005A8 RID: 1448
		object GetColumnValue(string columnName);

		/// <summary>
		/// Gets the schema.
		/// </summary>
		/// <returns></returns>
		// Token: 0x060005A9 RID: 1449
		TableSchema.Table GetSchema();

		/// <summary>
		/// Converts the record to XML.
		/// </summary>
		/// <returns></returns>
		// Token: 0x060005AA RID: 1450
		string ToXML();

		/// <summary>
		/// Returns an object based on the passed-in XML.
		/// </summary>
		/// <param name="xml">The XML.</param>
		/// <returns></returns>
		// Token: 0x060005AB RID: 1451
		object NewFromXML(string xml);

		/// <summary>
		/// Loads the object with the current reader's values. Assumes the reader is already moved to
		/// first position in recordset (aka has been "Read()")
		/// </summary>
		/// <param name="dataReader">The data reader.</param>
		// Token: 0x060005AC RID: 1452
		void Load(IDataReader dataReader);

		/// <summary>
		/// Loads the object with the current reader's values. Assumes the reader is already moved to
		/// first position in recordset (aka has been "Read()")
		/// </summary>
		/// <param name="dataTable">The data table.</param>
		// Token: 0x060005AD RID: 1453
		void Load(DataTable dataTable);

		/// <summary>
		/// Loads the object with the current DataRow's values.
		/// </summary>
		/// <param name="dataRow">The data row.</param>
		// Token: 0x060005AE RID: 1454
		void Load(DataRow dataRow);

		/// <summary>
		/// Opens the IDataReader, loads the object and closes the IDataReader. Unlike AbstractList.LoadAndCloseReader,
		/// this method does not assume that reader is open and in the first position!
		/// </summary>
		/// <param name="dataReader">The data reader.</param>
		// Token: 0x060005AF RID: 1455
		void LoadAndCloseReader(IDataReader dataReader);

		/// <summary>
		/// Gets the column settings.
		/// </summary>
		/// <returns></returns>
		// Token: 0x060005B0 RID: 1456
		TableSchema.TableColumnSettingCollection GetColumnSettings();

		/// <summary>
		/// Adds a new row to a Datatable with this record
		/// You must be sure the column names are the same
		/// </summary>
		/// <param name="dataTable">The data table.</param>
		// Token: 0x060005B1 RID: 1457
		void CopyTo(DataTable dataTable);

		/// <summary>
		/// Copies a record from a DataTable to this instance. Column names must match.
		/// </summary>
		/// <param name="row">The row.</param>
		// Token: 0x060005B2 RID: 1458
		void CopyFrom(DataRow row);

		/// <summary>
		/// Determines whether this instance has errors.
		/// </summary>
		/// <returns>
		/// 	<c>true</c> if this instance has errors; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x060005B3 RID: 1459
		bool HasErrors();

		/// <summary>
		/// Loops the underlying settings collection to validate type, nullability, and length
		/// </summary>
		// Token: 0x060005B4 RID: 1460
		void ValidateColumnSettings();

		/// <summary>
		/// Loads your object from a form postback
		/// </summary>
		// Token: 0x060005B5 RID: 1461
		void LoadFromPost();

		/// <summary>
		/// Loads your object from a form postback
		/// </summary>
		/// <param name="validatePost">Set this to false to skip validation</param>
		// Token: 0x060005B6 RID: 1462
		void LoadFromPost(bool validatePost);
	}
}
