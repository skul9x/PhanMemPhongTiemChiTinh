using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.IO;
using System.Text;
using System.Web;
using System.Xml.Serialization;
using SubSonic.Utilities;

namespace SubSonic
{
	/// <summary>
	///
	/// </summary>
	/// <typeparam name="T"></typeparam>
	// Token: 0x0200003D RID: 61
	[Serializable]
	public class RecordBase<T> where T : RecordBase<T>, new()
	{
		/// <summary>
		/// Gets or sets a value indicating whether [validate when saving].
		/// </summary>
		/// <value><c>true</c> if [validate when saving]; otherwise, <c>false</c>.</value>
		// Token: 0x17000099 RID: 153
		// (get) Token: 0x060002B3 RID: 691 RVA: 0x0000BC04 File Offset: 0x00009E04
		// (set) Token: 0x060002B4 RID: 692 RVA: 0x0000BC0C File Offset: 0x00009E0C
		[HiddenForDataBinding(true)]
		[XmlIgnore]
		public bool ValidateWhenSaving
		{
			get
			{
				return this._validateWhenSaving;
			}
			set
			{
				this._validateWhenSaving = value;
			}
		}

		/// <summary>
		/// A collection of column's who's values have been changed during instance scope. Used
		/// for Update commands.
		/// </summary>
		// Token: 0x1700009A RID: 154
		// (get) Token: 0x060002B5 RID: 693 RVA: 0x0000BC15 File Offset: 0x00009E15
		// (set) Token: 0x060002B6 RID: 694 RVA: 0x0000BC1D File Offset: 0x00009E1D
		[XmlIgnore]
		[HiddenForDataBinding(true)]
		public TableSchema.TableColumnCollection DirtyColumns
		{
			get
			{
				return this._dirtyColumns;
			}
			set
			{
				this._dirtyColumns = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether this instance is loaded.
		/// </summary>
		/// <value><c>true</c> if this instance is loaded; otherwise, <c>false</c>.</value>
		// Token: 0x1700009B RID: 155
		// (get) Token: 0x060002B7 RID: 695 RVA: 0x0000BC26 File Offset: 0x00009E26
		// (set) Token: 0x060002B8 RID: 696 RVA: 0x0000BC2E File Offset: 0x00009E2E
		[HiddenForDataBinding(true)]
		[XmlIgnore]
		public bool IsLoaded
		{
			get
			{
				return this._isLoaded;
			}
			set
			{
				this._isLoaded = value;
			}
		}

		/// <summary>
		/// Whether or not this is a new record. The value is <c>true</c> if this object
		/// has yet to be persisted to a database, otherwise it's <c>false</c>.
		/// </summary>
		/// <value><c>true</c> if this instance is new; otherwise, <c>false</c>.</value>
		// Token: 0x1700009C RID: 156
		// (get) Token: 0x060002B9 RID: 697 RVA: 0x0000BC37 File Offset: 0x00009E37
		// (set) Token: 0x060002BA RID: 698 RVA: 0x0000BC3F File Offset: 0x00009E3F
		[XmlIgnore]
		[HiddenForDataBinding(true)]
		public bool IsNew
		{
			get
			{
				return this._isNew;
			}
			set
			{
				this._isNew = value;
			}
		}

		/// <summary>
		/// Whether or not the value of this object differs from that of the persisted
		/// database. This value is <c>true</c>if data has been changed and differs from DB,
		/// otherwise it is <c>false</c>.
		/// </summary>
		/// <value><c>true</c> if this instance is dirty; otherwise, <c>false</c>.</value>
		// Token: 0x1700009D RID: 157
		// (get) Token: 0x060002BB RID: 699 RVA: 0x0000BC48 File Offset: 0x00009E48
		[HiddenForDataBinding(true)]
		[XmlIgnore]
		public bool IsDirty
		{
			get
			{
				return this.columnSettings.IsDirty;
			}
		}

		/// <summary>
		/// Name of the table in the database that contains persisted data for this type
		/// </summary>
		/// <value>The name of the table.</value>
		// Token: 0x1700009E RID: 158
		// (get) Token: 0x060002BC RID: 700 RVA: 0x0000BC55 File Offset: 0x00009E55
		[XmlIgnore]
		[HiddenForDataBinding(true)]
		public string TableName
		{
			get
			{
				return RecordBase<T>.BaseSchema.TableName;
			}
		}

		/// <summary>
		/// Empty virtual method that may be overridden in user code to perform operations
		/// at the conclusion of SetDefaults() invocation
		/// </summary>
		// Token: 0x060002BD RID: 701 RVA: 0x0000BC61 File Offset: 0x00009E61
		public virtual void Initialize()
		{
		}

		/// <summary>
		/// Empty virtual method that may be overridden in user code to perform operations
		/// at the conclusion of Load() invocation
		/// </summary>
		// Token: 0x060002BE RID: 702 RVA: 0x0000BC63 File Offset: 0x00009E63
		protected virtual void Loaded()
		{
		}

		/// <summary>
		/// Automatically called upon object creation. Sets IsNew to <c>true</c>;
		/// </summary>
		// Token: 0x060002BF RID: 703 RVA: 0x0000BC65 File Offset: 0x00009E65
		public void MarkNew()
		{
			this._isNew = true;
		}

		/// <summary>
		/// Called after any property is set. Sets IsDirty to <c>true</c>.
		/// </summary>
		// Token: 0x060002C0 RID: 704 RVA: 0x0000BC70 File Offset: 0x00009E70
		public void MarkClean()
		{
			foreach (TableSchema.TableColumnSetting tableColumnSetting in this.columnSettings)
			{
				tableColumnSetting.IsDirty = false;
			}
			this.DirtyColumns.Clear();
		}

		/// <summary>
		/// Called after Update() invokation. Sets IsNew to <c>false</c>.
		/// </summary>
		// Token: 0x060002C1 RID: 705 RVA: 0x0000BCC8 File Offset: 0x00009EC8
		public void MarkOld()
		{
			this.IsLoaded = true;
			this._isNew = false;
		}

		/// <summary>
		/// Creates a HTML formatted text represententation of the contents of the current record
		/// </summary>
		/// <returns></returns>
		// Token: 0x060002C2 RID: 706 RVA: 0x0000BCD8 File Offset: 0x00009ED8
		public string Inspect()
		{
			return this.Inspect(true);
		}

		/// <summary>
		/// Creates a formatted text represententation of the contents of the current record
		/// </summary>
		/// <param name="useHtml">Whether or not the results should be formatted using HTML</param>
		/// <returns></returns>
		// Token: 0x060002C3 RID: 707 RVA: 0x0000BCE4 File Offset: 0x00009EE4
		public string Inspect(bool useHtml)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string result;
			if (useHtml)
			{
				stringBuilder.Append(string.Format("<table><tr><td colspan=2><h3>{0} Inspection</h3></td></tr>", RecordBase<T>.BaseSchema.Name));
				foreach (TableSchema.TableColumn tableColumn in RecordBase<T>.BaseSchema.Columns)
				{
					stringBuilder.AppendFormat("<tr><td><span style=\"font-weight:bold\">{0}</span></td><td>{1}</td></tr>", tableColumn.ColumnName, this.GetColumnValue<object>(tableColumn.ColumnName));
				}
				stringBuilder.Append("</table>");
				result = stringBuilder.ToString();
			}
			else
			{
				stringBuilder.AppendLine(string.Format("#################{0} Inspection ####################", RecordBase<T>.BaseSchema.Name));
				foreach (TableSchema.TableColumn tableColumn2 in RecordBase<T>.BaseSchema.Columns)
				{
					stringBuilder.AppendLine(tableColumn2.ColumnName + ": " + this.GetColumnValue<object>(tableColumn2.ColumnName));
				}
				stringBuilder.AppendLine("#############################################################################");
				result = stringBuilder.ToString();
			}
			return result;
		}

		/// <summary>
		/// Returns the simple string representation of the current record. By convention, this is the "descriptor" column (#2)
		/// </summary>
		/// <returns></returns>
		// Token: 0x060002C4 RID: 708 RVA: 0x0000BE24 File Offset: 0x0000A024
		public override string ToString()
		{
			return this.GetColumnValue<string>(this.GetSchema().Descriptor.ColumnName);
		}

		/// <summary>
		/// The base static class that holds all schema info for the table.
		/// The class must be instanced at least once to populate this table.
		/// </summary>
		// Token: 0x1700009F RID: 159
		// (get) Token: 0x060002C5 RID: 709 RVA: 0x0000BE3C File Offset: 0x0000A03C
		// (set) Token: 0x060002C6 RID: 710 RVA: 0x0000BE88 File Offset: 0x0000A088
		protected static TableSchema.Table BaseSchema
		{
			get
			{
				if (RecordBase<T>.table == null)
				{
					lock (RecordBase<T>._lockBaseSchema)
					{
						if (RecordBase<T>.table == null)
						{
							Activator.CreateInstance<T>();
						}
					}
				}
				return RecordBase<T>.table;
			}
			set
			{
				RecordBase<T>.table = value;
			}
		}

		/// <summary>
		/// Gets a value indicating whether this instance is schema initialized.
		/// The schema is considered initialized if the underlying TableSchema.Table
		/// object is not null, and column collection has been loaded with one or more columns
		/// </summary>
		/// <value>
		/// 	<c>true</c> if this instance is schema initialized; otherwise, <c>false</c>.
		/// </value>
		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x060002C7 RID: 711 RVA: 0x0000BE90 File Offset: 0x0000A090
		protected static bool IsSchemaInitialized
		{
			get
			{
				return RecordBase<T>.table != null && RecordBase<T>.table.Columns != null && RecordBase<T>.table.Columns.Count > 0;
			}
		}

		/// <summary>
		/// Gets or sets the name of the provider.
		/// </summary>
		/// <value>The name of the provider.</value>
		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x060002C8 RID: 712 RVA: 0x0000BEB9 File Offset: 0x0000A0B9
		// (set) Token: 0x060002C9 RID: 713 RVA: 0x0000BEC1 File Offset: 0x0000A0C1
		[XmlIgnore]
		[HiddenForDataBinding(true)]
		public string ProviderName
		{
			get
			{
				return this._providerName;
			}
			protected set
			{
				this._providerName = value;
			}
		}

		/// <summary>
		/// Returns a default setting per data type
		/// </summary>
		/// <param name="column">The column.</param>
		/// <returns></returns>
		// Token: 0x060002CA RID: 714 RVA: 0x0000BECA File Offset: 0x0000A0CA
		protected static object GetDefaultSetting(TableSchema.TableColumn column)
		{
			return Utility.GetDefaultSetting(column);
		}

		/// <summary>
		/// Return the underlying DbType for a column
		/// </summary>
		/// <param name="columnName">The name of the column whose type is to be returned</param>
		/// <returns></returns>
		// Token: 0x060002CB RID: 715 RVA: 0x0000BED4 File Offset: 0x0000A0D4
		public DbType GetDBType(string columnName)
		{
			TableSchema.TableColumn column = RecordBase<T>.BaseSchema.GetColumn(columnName);
			return column.DataType;
		}

		/// <summary>
		/// Sets the Primary Key of the object
		/// </summary>
		/// <param name="oValue">The o value.</param>
		// Token: 0x060002CC RID: 716 RVA: 0x0000BEF3 File Offset: 0x0000A0F3
		protected virtual void SetPrimaryKey(object oValue)
		{
			this.columnSettings.SetValue(RecordBase<T>.BaseSchema.PrimaryKey.ColumnName, oValue);
		}

		/// <summary>
		/// Returns the current value of the primary key
		/// </summary>
		/// <returns></returns>
		// Token: 0x060002CD RID: 717 RVA: 0x0000BF10 File Offset: 0x0000A110
		public object GetPrimaryKeyValue()
		{
			return this.columnSettings.GetValue<object>(RecordBase<T>.BaseSchema.PrimaryKey.ColumnName);
		}

		/// <summary>
		/// Sets a value for a particular column in the record
		/// </summary>
		/// <param name="columnName">Name of the column, as defined in the database</param>
		/// <param name="oValue">The value to set the type to</param>
		// Token: 0x060002CE RID: 718 RVA: 0x0000BF2C File Offset: 0x0000A12C
		public void SetColumnValue(string columnName, object oValue)
		{
			if (oValue == DBNull.Value)
			{
				oValue = null;
			}
			this.columnSettings = (this.columnSettings ?? new TableSchema.TableColumnSettingCollection());
			if (this.IsLoaded && !this.IsNew)
			{
				TableSchema.Table schema = this.GetSchema();
				object obj = null;
				string arg = "NULL";
				string arg2 = "NULL";
				bool flag = false;
				try
				{
					obj = this.columnSettings.GetValue(columnName);
				}
				catch
				{
				}
				if (obj == null && oValue == null)
				{
					flag = true;
				}
				else
				{
					if (obj != null)
					{
						arg = obj.ToString();
						flag = obj.Equals(oValue);
					}
					if (oValue != null)
					{
						arg2 = oValue.ToString();
					}
				}
				TableSchema.TableColumn column = schema.GetColumn(columnName);
				if (column != null && !flag)
				{
					string text = string.Format("Value changed from {0} to {1}{2}", arg, arg2, Environment.NewLine);
					TableSchema.TableColumn column2 = this.DirtyColumns.GetColumn(columnName);
					if (column2 != null)
					{
						this.DirtyColumns.Remove(column2);
						text = column.AuditMessage + text;
					}
					column.AuditMessage = text;
					this.DirtyColumns.Add(column);
				}
			}
			this.columnSettings.SetValue(columnName, oValue);
		}

		/// <summary>
		/// Returns the current value of a column.
		/// </summary>
		/// <typeparam name="CT">The type of the T.</typeparam>
		/// <param name="columnName">Name of the column, as defined in the database</param>
		/// <returns></returns>
		// Token: 0x060002CF RID: 719 RVA: 0x0000C048 File Offset: 0x0000A248
		public CT GetColumnValue<CT>(string columnName)
		{
			CT result = default(CT);
			if (this.columnSettings != null)
			{
				result = this.columnSettings.GetValue<CT>(columnName);
			}
			return result;
		}

		/// <summary>
		/// Returns the underly TableSchema.Table object for the given record
		/// </summary>
		/// <returns></returns>
		// Token: 0x060002D0 RID: 720 RVA: 0x0000C073 File Offset: 0x0000A273
		public TableSchema.Table GetSchema()
		{
			return RecordBase<T>.BaseSchema;
		}

		/// <summary>
		/// Gets or sets the exception message thrown for non-null conversion errors performed during record validation.
		/// </summary>
		/// <value>The null exception message.</value>
		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x060002D1 RID: 721 RVA: 0x0000C07A File Offset: 0x0000A27A
		// (set) Token: 0x060002D2 RID: 722 RVA: 0x0000C082 File Offset: 0x0000A282
		[HiddenForDataBinding(true)]
		[XmlIgnore]
		public string NullExceptionMessage
		{
			get
			{
				return this.nullExceptionMessage;
			}
			protected set
			{
				this.nullExceptionMessage = value;
			}
		}

		/// <summary>
		/// Gets or sets the exception message thrown for type conversion errors performed during record validation.
		/// </summary>
		/// <value>The invalid type exception message.</value>
		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x060002D3 RID: 723 RVA: 0x0000C08B File Offset: 0x0000A28B
		// (set) Token: 0x060002D4 RID: 724 RVA: 0x0000C093 File Offset: 0x0000A293
		[HiddenForDataBinding(true)]
		[XmlIgnore]
		public string InvalidTypeExceptionMessage
		{
			get
			{
				return this.invalidTypeExceptionMessage;
			}
			protected set
			{
				this.invalidTypeExceptionMessage = value;
			}
		}

		/// <summary>
		/// Gets or sets the exception message thrown for value length conversion errors performed during record validation.
		/// </summary>
		/// <value>The length exception message.</value>
		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x060002D5 RID: 725 RVA: 0x0000C09C File Offset: 0x0000A29C
		// (set) Token: 0x060002D6 RID: 726 RVA: 0x0000C0A4 File Offset: 0x0000A2A4
		[XmlIgnore]
		[HiddenForDataBinding(true)]
		public string LengthExceptionMessage
		{
			get
			{
				return this.lengthExceptionMessage;
			}
			protected set
			{
				this.lengthExceptionMessage = value;
			}
		}

		/// <summary>
		/// Gets the collection of error messages for the record.
		/// </summary>
		/// <value></value>
		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x060002D7 RID: 727 RVA: 0x0000C0AD File Offset: 0x0000A2AD
		[HiddenForDataBinding(true)]
		public List<string> Errors
		{
			get
			{
				return this.errorList;
			}
		}

		/// <summary>
		/// Determines whether this instance has errors.
		/// </summary>
		/// <returns>
		/// 	<c>true</c> if this instance has errors; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x060002D8 RID: 728 RVA: 0x0000C0B5 File Offset: 0x0000A2B5
		public bool HasErrors()
		{
			return this.errorList.Count > 0;
		}

		/// <summary>
		/// Returns the list of error messages for the record.
		/// </summary>
		/// <returns></returns>
		// Token: 0x060002D9 RID: 729 RVA: 0x0000C0C5 File Offset: 0x0000A2C5
		public List<string> GetErrors()
		{
			return this.errorList;
		}

		/// <summary>
		/// Loops the underlying settings collection to validate type, nullability, and length
		/// </summary>
		// Token: 0x060002DA RID: 730 RVA: 0x0000C0D0 File Offset: 0x0000A2D0
		public void ValidateColumnSettings()
		{
			foreach (TableSchema.TableColumnSetting tableColumnSetting in this.GetColumnSettings())
			{
				Utility.WriteTrace(string.Format("Validating {0}", tableColumnSetting.ColumnName));
				object currentValue = tableColumnSetting.CurrentValue;
				bool flag = currentValue == null || currentValue == DBNull.Value;
				TableSchema.TableColumn column = RecordBase<T>.table.GetColumn(tableColumnSetting.ColumnName);
				if (!column.IsReadOnly)
				{
					string arg = Utility.ParseCamelToProper(column.ColumnName);
					Type propertyType = column.GetPropertyType();
					if (!column.IsNullable && !flag)
					{
						try
						{
							if (column.DataType != DbType.Guid)
							{
								Convert.ChangeType(currentValue, propertyType);
							}
						}
						catch
						{
							if (column.IsNumeric)
							{
								this.errorList.Add(string.Format(this.InvalidTypeExceptionMessage, arg, "number"));
							}
							else if (column.IsDateTime)
							{
								this.errorList.Add(string.Format(this.InvalidTypeExceptionMessage, arg, "date"));
							}
							else
							{
								this.errorList.Add(string.Format(this.InvalidTypeExceptionMessage, arg, "value"));
							}
						}
					}
					bool flag2 = Utility.IsAuditField(column.ColumnName) && !string.IsNullOrEmpty(column.DefaultSetting);
					Utility.WriteTrace(string.Format("Testing nullability of {0}", tableColumnSetting.ColumnName));
					if (!column.IsNullable && flag && !flag2)
					{
						Utility.WriteTrace(string.Format("Null Error Caught {0}", tableColumnSetting.ColumnName));
						this.errorList.Add(string.Format(this.NullExceptionMessage, arg));
					}
					Utility.WriteTrace(string.Format("Testing Max Length of {0}", tableColumnSetting.ColumnName));
					if (!flag && column.MaxLength > 0 && column.DataType != DbType.Boolean && currentValue.ToString().Length > column.MaxLength)
					{
						Utility.WriteTrace(string.Format("Max Length Exceeded {0} (can't exceed {1}); current value is set to {2}", column.ColumnName, column.MaxLength, currentValue.ToString().Length));
						this.errorList.Add(string.Format(this.LengthExceptionMessage, arg, column.MaxLength));
					}
				}
			}
		}

		/// <summary>
		/// Loads your object from an ASP.NET form postback
		/// </summary>
		// Token: 0x060002DB RID: 731 RVA: 0x0000C338 File Offset: 0x0000A538
		public void LoadFromPost()
		{
			this.LoadFromPost(true);
		}

		/// <summary>
		/// Loads your object from an ASP.NET form postback
		/// </summary>
		/// <param name="validatePost">Set this to false to skip validation</param>
		// Token: 0x060002DC RID: 732 RVA: 0x0000C344 File Offset: 0x0000A544
		public void LoadFromPost(bool validatePost)
		{
			if (HttpContext.Current != null)
			{
				NameValueCollection form = HttpContext.Current.Request.Form;
				TableSchema.TableColumnSettingCollection tableColumnSettingCollection = this.GetColumnSettings();
				if (form != null && tableColumnSettingCollection != null)
				{
					foreach (string text in form.AllKeys)
					{
						Utility.WriteTrace(string.Format("Looking at form field {0}", text));
						foreach (TableSchema.TableColumnSetting tableColumnSetting in tableColumnSettingCollection)
						{
							if (text.EndsWith("_" + tableColumnSetting.ColumnName, StringComparison.InvariantCultureIgnoreCase) || text.EndsWith("$" + tableColumnSetting.ColumnName, StringComparison.InvariantCultureIgnoreCase) || Utility.IsMatch(text, tableColumnSetting.ColumnName))
							{
								this.SetColumnValue(tableColumnSetting.ColumnName, form[text]);
								Utility.WriteTrace(string.Format("Matched {0} to {1}", text, tableColumnSetting.ColumnName));
							}
						}
					}
				}
				if (validatePost)
				{
					this.ValidateColumnSettings();
					if (this.errorList.Count > 0)
					{
						if (HttpContext.Current != null)
						{
							StringBuilder stringBuilder = new StringBuilder("<b>Validation Error:</b><ul>");
							foreach (string arg in this.errorList)
							{
								stringBuilder.AppendFormat("<li><em>{0}</em></li>", arg);
							}
							stringBuilder.Append("</ul>");
							throw new Exception(stringBuilder.ToString());
						}
						throw new Exception("Validation error - catch this and check the ExceptionList property to review the exceptions. You can change the output message as needed by accessing the ExceptionMessage properties of this object");
					}
				}
			}
		}

		/// <summary>
		/// Returns and XML representation of the given record
		/// </summary>
		/// <returns></returns>
		// Token: 0x060002DD RID: 733 RVA: 0x0000C4F8 File Offset: 0x0000A6F8
		public string ToXML()
		{
			Type typeFromHandle = typeof(T);
			XmlSerializer xmlSerializer = new XmlSerializer(typeFromHandle);
			string result;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				xmlSerializer.Serialize(memoryStream, this);
				memoryStream.Position = 0L;
				using (StreamReader streamReader = new StreamReader(memoryStream))
				{
					string text = streamReader.ReadToEnd();
					result = text;
				}
			}
			return result;
		}

		/// <summary>
		/// Returns an object based on the passed-in XML.
		/// </summary>
		/// <param name="xml">The XML.</param>
		/// <returns></returns>
		// Token: 0x060002DE RID: 734 RVA: 0x0000C574 File Offset: 0x0000A774
		public object NewFromXML(string xml)
		{
			object result = null;
			Type typeFromHandle = typeof(T);
			if (xml.Length > 0)
			{
				XmlSerializer xmlSerializer = new XmlSerializer(typeFromHandle);
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(xml);
				using (StringReader stringReader = new StringReader(xml))
				{
					result = xmlSerializer.Deserialize(stringReader);
					stringReader.Close();
				}
			}
			return result;
		}

		/// <summary>
		/// Returns the current collection of column settings for the given record.
		/// </summary>
		/// <returns></returns>
		// Token: 0x060002DF RID: 735 RVA: 0x0000C5E4 File Offset: 0x0000A7E4
		public TableSchema.TableColumnSettingCollection GetColumnSettings()
		{
			this.GetSchema();
			return this.columnSettings;
		}

		/// <summary>
		/// Copies the current instance to a new instance
		/// </summary>
		/// <returns>New instance of current object</returns>
		// Token: 0x060002E0 RID: 736 RVA: 0x0000C5F4 File Offset: 0x0000A7F4
		public T Clone()
		{
			T result = Activator.CreateInstance<T>();
			foreach (TableSchema.TableColumnSetting tableColumnSetting in this.columnSettings)
			{
				result.SetColumnValue(tableColumnSetting.ColumnName, tableColumnSetting.CurrentValue);
			}
			return result;
		}

		/// <summary>
		/// Copies current instance to the passed in instance
		/// </summary>
		/// <param name="copyInstance">The copy instance.</param>
		// Token: 0x060002E1 RID: 737 RVA: 0x0000C65C File Offset: 0x0000A85C
		public void CopyTo(T copyInstance)
		{
			if (copyInstance == null)
			{
				copyInstance = Activator.CreateInstance<T>();
			}
			foreach (TableSchema.TableColumnSetting tableColumnSetting in this.columnSettings)
			{
				copyInstance.SetColumnValue(tableColumnSetting.ColumnName, tableColumnSetting.CurrentValue);
			}
		}

		/// <summary>
		/// Adds a new row to a Datatable with this record.
		/// Column names must match for this to work properly.
		/// </summary>
		/// <param name="dataTable">The data table.</param>
		// Token: 0x060002E2 RID: 738 RVA: 0x0000C6CC File Offset: 0x0000A8CC
		public void CopyTo(DataTable dataTable)
		{
			DataRow dataRow = dataTable.NewRow();
			foreach (TableSchema.TableColumnSetting tableColumnSetting in this.columnSettings)
			{
				try
				{
					dataRow[tableColumnSetting.ColumnName] = tableColumnSetting.CurrentValue;
				}
				catch
				{
				}
			}
			dataTable.Rows.Add(dataRow);
		}

		/// <summary>
		/// Copies a record from a DataTable to this instance. Column names must match.
		/// </summary>
		/// <param name="row">The row.</param>
		// Token: 0x060002E3 RID: 739 RVA: 0x0000C748 File Offset: 0x0000A948
		public void CopyFrom(DataRow row)
		{
			foreach (TableSchema.TableColumnSetting tableColumnSetting in this.columnSettings)
			{
				try
				{
					tableColumnSetting.CurrentValue = row[tableColumnSetting.ColumnName];
				}
				catch
				{
				}
			}
		}

		/// <summary>
		/// Copies the passed-in instance settings to this instance
		/// </summary>
		/// <param name="copyInstance">The copy instance.</param>
		// Token: 0x060002E4 RID: 740 RVA: 0x0000C7B4 File Offset: 0x0000A9B4
		public void CopyFrom(T copyInstance)
		{
			if (copyInstance == null)
			{
				throw new ArgumentNullException("copyInstance");
			}
			foreach (TableSchema.TableColumnSetting tableColumnSetting in copyInstance.columnSettings)
			{
				this.SetColumnValue(tableColumnSetting.ColumnName, tableColumnSetting.CurrentValue);
			}
		}

		/// <summary>
		/// Initializes the object using the default values for the underlying column data types.
		/// </summary>
		// Token: 0x060002E5 RID: 741 RVA: 0x0000C824 File Offset: 0x0000AA24
		protected virtual void SetDefaults()
		{
			bool flag = true;
			bool setPropertyDefaultsFromDatabase = DataService.GetInstance(this.ProviderName).SetPropertyDefaultsFromDatabase;
			if (DataService.GetInstance(this.ProviderName).CurrentSharedConnection != null)
			{
				flag = (DataService.GetInstance(this.ProviderName).CurrentSharedConnection.State == ConnectionState.Closed);
			}
			foreach (TableSchema.TableColumn tableColumn in RecordBase<T>.BaseSchema.Columns)
			{
				if (setPropertyDefaultsFromDatabase && !string.IsNullOrEmpty(tableColumn.DefaultSetting) && flag)
				{
					if (!Utility.IsMatch(tableColumn.DefaultSetting, "DEFAULT"))
					{
						QueryCommand cmd = new QueryCommand("SELECT " + tableColumn.DefaultSetting, tableColumn.Table.Provider.Name);
						this.SetColumnValue(tableColumn.ColumnName, DataService.ExecuteScalar(cmd));
					}
				}
				else
				{
					this.SetColumnValue(tableColumn.ColumnName, Utility.GetDefaultSetting(tableColumn));
				}
			}
			this.Initialize();
		}

		/// <summary>
		/// Forces object properties to be initialized using the defaults specified in the database schema.
		/// This method is called only if the provider level setting "useDatabaseDefaults" is set to <c>true</c>
		/// </summary>
		// Token: 0x060002E6 RID: 742 RVA: 0x0000C930 File Offset: 0x0000AB30
		protected void ForceDefaults()
		{
			foreach (TableSchema.TableColumn tableColumn in RecordBase<T>.BaseSchema.Columns)
			{
				if (!string.IsNullOrEmpty(tableColumn.DefaultSetting))
				{
					if (!Utility.IsMatch(tableColumn.DefaultSetting, "DEFAULT"))
					{
						QueryCommand cmd = new QueryCommand("SELECT " + tableColumn.DefaultSetting, tableColumn.Table.Provider.Name);
						this.SetColumnValue(tableColumn.ColumnName, DataService.ExecuteScalar(cmd));
					}
				}
				else
				{
					this.SetColumnValue(tableColumn.ColumnName, Utility.GetDefaultSetting(tableColumn));
				}
			}
		}

		/// <summary>
		/// Sets initial record states when a record is loaded.
		/// </summary>
		// Token: 0x060002E7 RID: 743 RVA: 0x0000C9EC File Offset: 0x0000ABEC
		protected void SetLoadState()
		{
			this.IsLoaded = true;
			this.IsNew = false;
			this.Loaded();
		}

		/// <summary>
		/// Loads the object with the current reader's values. Assumes the reader is already moved to
		/// first position in recordset (aka has been "Read()")
		/// </summary>
		/// <param name="dataReader">The data reader.</param>
		// Token: 0x060002E8 RID: 744 RVA: 0x0000CA04 File Offset: 0x0000AC04
		public virtual void Load(IDataReader dataReader)
		{
			foreach (TableSchema.TableColumn tableColumn in RecordBase<T>.BaseSchema.Columns)
			{
				try
				{
					this.SetColumnValue(tableColumn.ColumnName, dataReader[tableColumn.ColumnName]);
				}
				catch (Exception)
				{
				}
			}
			this.SetLoadState();
			this.MarkClean();
		}

		/// <summary>
		/// Loads the object with the current reader's values. Assumes the reader is already moved to
		/// first position in recordset (aka has been "Read()")
		/// </summary>
		/// <param name="dataTable">The data table.</param>
		// Token: 0x060002E9 RID: 745 RVA: 0x0000CA8C File Offset: 0x0000AC8C
		public virtual void Load(DataTable dataTable)
		{
			if (dataTable.Rows.Count > 0)
			{
				DataRow dr = dataTable.Rows[0];
				this.Load(dr);
			}
		}

		/// <summary>
		/// Loads the object with the current DataRow's values.
		/// </summary>
		/// <param name="dr">The dr.</param>
		// Token: 0x060002EA RID: 746 RVA: 0x0000CABC File Offset: 0x0000ACBC
		public virtual void Load(DataRow dr)
		{
			foreach (TableSchema.TableColumn tableColumn in RecordBase<T>.BaseSchema.Columns)
			{
				try
				{
					this.SetColumnValue(tableColumn.ColumnName, dr[tableColumn.ColumnName]);
				}
				catch (Exception)
				{
				}
			}
			this.SetLoadState();
		}

		/// <summary>
		/// Opens the IDataReader, loads the object and closes the IDataReader. Unlike AbstractList.LoadAndCloseReader,
		/// this method does not assume that reader is open and in the first position!
		/// </summary>
		/// <param name="dataReader">The data reader.</param>
		// Token: 0x060002EB RID: 747 RVA: 0x0000CB3C File Offset: 0x0000AD3C
		public void LoadAndCloseReader(IDataReader dataReader)
		{
			try
			{
				if (dataReader.Read())
				{
					this.Load(dataReader);
				}
				if (!dataReader.IsClosed)
				{
					dataReader.Close();
				}
			}
			finally
			{
				if (dataReader != null)
				{
					dataReader.Dispose();
				}
			}
		}

		// Token: 0x040001DF RID: 479
		private static readonly object _lockBaseSchema = new object();

		// Token: 0x040001E0 RID: 480
		private TableSchema.TableColumnCollection _dirtyColumns = new TableSchema.TableColumnCollection();

		// Token: 0x040001E1 RID: 481
		private bool _isLoaded;

		// Token: 0x040001E2 RID: 482
		internal bool _isNew = true;

		// Token: 0x040001E3 RID: 483
		private bool _validateWhenSaving = true;

		/// <summary>
		///
		/// </summary>
		// Token: 0x040001E4 RID: 484
		protected static TableSchema.Table table;

		// Token: 0x040001E5 RID: 485
		private string _providerName;

		/// <summary>
		/// The column settings hold the current values of the object in a collection
		/// so that reflection is not needed in the base class to fill out the commands
		/// </summary>
		// Token: 0x040001E6 RID: 486
		private TableSchema.TableColumnSettingCollection columnSettings;

		// Token: 0x040001E7 RID: 487
		private readonly List<string> errorList = new List<string>();

		// Token: 0x040001E8 RID: 488
		private string invalidTypeExceptionMessage = "{0} is not a valid {1}";

		// Token: 0x040001E9 RID: 489
		private string lengthExceptionMessage = "{0} exceeds the maximum length of {1}";

		// Token: 0x040001EA RID: 490
		private string nullExceptionMessage = "{0} requires a value";
	}
}
