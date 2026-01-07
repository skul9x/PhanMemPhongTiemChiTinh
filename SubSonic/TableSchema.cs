using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Text;
using SubSonic.Sugar;
using SubSonic.Utilities;

namespace SubSonic
{
	/// <summary>
	/// Summary for the TableSchema class
	/// </summary>
	// Token: 0x0200000E RID: 14
	[Serializable]
	public class TableSchema
	{
		/// <summary>
		/// Summary for the AbstractTableSchema class
		/// </summary>
		// Token: 0x0200000F RID: 15
		[Serializable]
		public abstract class AbstractTableSchema
		{
			/// <summary>
			/// SQL-qualified name of this table - e.g. "[dbo].[Products]"
			/// </summary>
			// Token: 0x17000047 RID: 71
			// (get) Token: 0x0600019A RID: 410 RVA: 0x00009836 File Offset: 0x00007A36
			public string QualifiedName
			{
				get
				{
					return Utility.QualifyTableName(this.SchemaName, this.Name, this.Provider);
				}
			}

			/// <summary>
			/// Gets or sets the provider.
			/// </summary>
			/// <value>The provider.</value>
			// Token: 0x17000048 RID: 72
			// (get) Token: 0x0600019B RID: 411 RVA: 0x0000984F File Offset: 0x00007A4F
			// (set) Token: 0x0600019C RID: 412 RVA: 0x00009857 File Offset: 0x00007A57
			public DataProvider Provider
			{
				get
				{
					return this.provider;
				}
				protected set
				{
					this.provider = value;
				}
			}

			/// <summary>
			/// Gets or sets the name of the table.
			/// </summary>
			/// <value>The name of the table.</value>
			// Token: 0x17000049 RID: 73
			// (get) Token: 0x0600019D RID: 413 RVA: 0x00009860 File Offset: 0x00007A60
			// (set) Token: 0x0600019E RID: 414 RVA: 0x00009868 File Offset: 0x00007A68
			public string TableName
			{
				get
				{
					return this._tableName;
				}
				set
				{
					this._tableName = value;
					this.className = TableSchema.AbstractTableSchema.TransformClassName(this.Name, false, this.tableType, this.Provider);
					this.classNamePlural = TableSchema.AbstractTableSchema.TransformClassName(this.Name, true, this.tableType, this.Provider);
					this.displayName = Utility.ParseCamelToProper(this.ClassName);
				}
			}

			/// <summary>
			/// Gets or sets the type of the table.
			/// </summary>
			/// <value>The type of the table.</value>
			// Token: 0x1700004A RID: 74
			// (get) Token: 0x0600019F RID: 415 RVA: 0x000098C9 File Offset: 0x00007AC9
			// (set) Token: 0x060001A0 RID: 416 RVA: 0x000098D1 File Offset: 0x00007AD1
			public TableType TableType
			{
				get
				{
					return this.tableType;
				}
				set
				{
					this.tableType = value;
				}
			}

			/// <summary>
			/// Gets or sets the name.
			/// </summary>
			/// <value>The name.</value>
			// Token: 0x1700004B RID: 75
			// (get) Token: 0x060001A1 RID: 417 RVA: 0x000098DA File Offset: 0x00007ADA
			// (set) Token: 0x060001A2 RID: 418 RVA: 0x000098E2 File Offset: 0x00007AE2
			public string Name
			{
				get
				{
					return this._tableName;
				}
				set
				{
					this.TableName = value;
				}
			}

			/// <summary>
			/// Gets or sets the name of the class.
			/// </summary>
			/// <value>The name of the class.</value>
			// Token: 0x1700004C RID: 76
			// (get) Token: 0x060001A3 RID: 419 RVA: 0x000098EB File Offset: 0x00007AEB
			// (set) Token: 0x060001A4 RID: 420 RVA: 0x000098F3 File Offset: 0x00007AF3
			public string ClassName
			{
				get
				{
					return this.className;
				}
				protected set
				{
					this.className = value;
				}
			}

			/// <summary>
			/// Gets or sets the class name plural.
			/// </summary>
			/// <value>The class name plural.</value>
			// Token: 0x1700004D RID: 77
			// (get) Token: 0x060001A5 RID: 421 RVA: 0x000098FC File Offset: 0x00007AFC
			// (set) Token: 0x060001A6 RID: 422 RVA: 0x00009904 File Offset: 0x00007B04
			public string ClassNamePlural
			{
				get
				{
					return this.classNamePlural;
				}
				protected set
				{
					this.classNamePlural = value;
				}
			}

			/// <summary>
			/// Gets or sets the name of the property.
			/// </summary>
			/// <value>The name of the property.</value>
			// Token: 0x1700004E RID: 78
			// (get) Token: 0x060001A7 RID: 423 RVA: 0x0000990D File Offset: 0x00007B0D
			// (set) Token: 0x060001A8 RID: 424 RVA: 0x00009915 File Offset: 0x00007B15
			public string PropertyName
			{
				get
				{
					return this.propertyName;
				}
				protected set
				{
					this.propertyName = value;
				}
			}

			/// <summary>
			/// Gets or sets the display name.
			/// </summary>
			/// <value>The display name.</value>
			// Token: 0x1700004F RID: 79
			// (get) Token: 0x060001A9 RID: 425 RVA: 0x0000991E File Offset: 0x00007B1E
			// (set) Token: 0x060001AA RID: 426 RVA: 0x00009926 File Offset: 0x00007B26
			public string DisplayName
			{
				get
				{
					return this.displayName;
				}
				protected set
				{
					this.displayName = value;
				}
			}

			/// <summary>
			/// Gets or sets the name of the schema.
			/// </summary>
			/// <value>The name of the schema.</value>
			// Token: 0x17000050 RID: 80
			// (get) Token: 0x060001AB RID: 427 RVA: 0x0000992F File Offset: 0x00007B2F
			// (set) Token: 0x060001AC RID: 428 RVA: 0x00009937 File Offset: 0x00007B37
			public string SchemaName
			{
				get
				{
					return this.schemaName;
				}
				set
				{
					this.schemaName = value;
				}
			}

			/// <summary>
			/// Gets or sets the extended properties.
			/// </summary>
			/// <value>The extended properties.</value>
			// Token: 0x17000051 RID: 81
			// (get) Token: 0x060001AD RID: 429 RVA: 0x00009940 File Offset: 0x00007B40
			// (set) Token: 0x060001AE RID: 430 RVA: 0x00009948 File Offset: 0x00007B48
			public TableSchema.ExtendedPropertyCollection ExtendedProperties
			{
				get
				{
					return this.extendedProperties;
				}
				set
				{
					this.extendedProperties = value;
				}
			}

			/// <summary>
			/// Override of ToString() returns the table name
			/// </summary>
			/// <returns></returns>
			// Token: 0x060001AF RID: 431 RVA: 0x00009951 File Offset: 0x00007B51
			public override string ToString()
			{
				return this.QualifiedName;
			}

			/// <summary>
			/// Transforms the name of the class.
			/// </summary>
			/// <param name="name">The name.</param>
			/// <param name="isPlural">if set to <c>true</c> [is plural].</param>
			/// <param name="tableType">Type of the table.</param>
			/// <param name="provider">The provider.</param>
			/// <returns></returns>
			// Token: 0x060001B0 RID: 432 RVA: 0x0000995C File Offset: 0x00007B5C
			public static string TransformClassName(string name, bool isPlural, TableType tableType, DataProvider provider)
			{
				if (string.IsNullOrEmpty(name))
				{
					return string.Empty;
				}
				string text = name;
				if (tableType == TableType.Table)
				{
					text = Utility.StripText(text, provider.StripTableText);
				}
				else if (tableType == TableType.View)
				{
					text = Utility.StripText(text, provider.StripViewText);
				}
				text = Utility.RegexTransform(text, provider);
				text = Utility.GetProperName(text, provider);
				text = (Utility.IsStringNumeric(text) ? ("_" + text) : text);
				text = Utility.StripNonAlphaNumeric(text);
				text = text.Trim();
				if (!isPlural)
				{
					text = (provider.FixPluralClassNames ? Utility.PluralToSingular(text) : text);
				}
				return Utility.KeyWordCheck(text, string.Empty, provider);
			}

			/// <summary>
			/// Applies the extended properties.
			/// </summary>
			// Token: 0x060001B1 RID: 433 RVA: 0x000099F4 File Offset: 0x00007BF4
			public void ApplyExtendedProperties()
			{
				TableSchema.ExtendedProperty extendedProperty = TableSchema.ExtendedProperty.GetExtendedProperty(this.ExtendedProperties, "SSX_TABLE_CLASS_NAME_SINGULAR");
				TableSchema.ExtendedProperty extendedProperty2 = TableSchema.ExtendedProperty.GetExtendedProperty(this.ExtendedProperties, "SSX_TABLE_CLASS_NAME_PLURAL");
				TableSchema.ExtendedProperty extendedProperty3 = TableSchema.ExtendedProperty.GetExtendedProperty(this.ExtendedProperties, "SSX_TABLE_DISPLAY_NAME");
				if (extendedProperty != null)
				{
					this.className = extendedProperty.PropertyValue;
				}
				if (extendedProperty2 != null)
				{
					this.classNamePlural = extendedProperty2.PropertyValue;
				}
				if (extendedProperty3 != null)
				{
					this.displayName = extendedProperty3.PropertyValue;
				}
			}

			// Token: 0x0400006E RID: 110
			private string _tableName;

			// Token: 0x0400006F RID: 111
			private string className;

			// Token: 0x04000070 RID: 112
			private string classNamePlural;

			// Token: 0x04000071 RID: 113
			private string displayName;

			// Token: 0x04000072 RID: 114
			private TableSchema.ExtendedPropertyCollection extendedProperties = new TableSchema.ExtendedPropertyCollection();

			// Token: 0x04000073 RID: 115
			private string propertyName;

			// Token: 0x04000074 RID: 116
			[NonSerialized]
			private DataProvider provider;

			// Token: 0x04000075 RID: 117
			private string schemaName;

			// Token: 0x04000076 RID: 118
			private TableType tableType;
		}

		/// <summary>
		/// Summary for the ExtendedProperty class
		/// </summary>
		// Token: 0x02000010 RID: 16
		[Serializable]
		public class ExtendedProperty
		{
			/// <summary>
			/// Initializes a new instance of the <see cref="T:SubSonic.TableSchema.ExtendedProperty" /> class.
			/// </summary>
			/// <param name="name">The name.</param>
			/// <param name="value">The value.</param>
			// Token: 0x060001B3 RID: 435 RVA: 0x00009A74 File Offset: 0x00007C74
			public ExtendedProperty(string name, string value)
			{
				this.propertyName = name;
				this.propertyValue = value;
			}

			/// <summary>
			/// Gets or sets the name of the property.
			/// </summary>
			/// <value>The name of the property.</value>
			// Token: 0x17000052 RID: 82
			// (get) Token: 0x060001B4 RID: 436 RVA: 0x00009A8A File Offset: 0x00007C8A
			// (set) Token: 0x060001B5 RID: 437 RVA: 0x00009A92 File Offset: 0x00007C92
			public string PropertyName
			{
				get
				{
					return this.propertyName;
				}
				set
				{
					this.propertyName = value;
				}
			}

			/// <summary>
			/// Gets or sets the property value.
			/// </summary>
			/// <value>The property value.</value>
			// Token: 0x17000053 RID: 83
			// (get) Token: 0x060001B6 RID: 438 RVA: 0x00009A9B File Offset: 0x00007C9B
			// (set) Token: 0x060001B7 RID: 439 RVA: 0x00009AA3 File Offset: 0x00007CA3
			public string PropertyValue
			{
				get
				{
					return this.propertyValue;
				}
				set
				{
					this.propertyValue = value;
				}
			}

			/// <summary>
			/// Gets the extended property.
			/// </summary>
			/// <param name="exPropCol">The ex prop col.</param>
			/// <param name="extendedPropertyName">Name of the extended property.</param>
			/// <returns></returns>
			// Token: 0x060001B8 RID: 440 RVA: 0x00009AAC File Offset: 0x00007CAC
			public static TableSchema.ExtendedProperty GetExtendedProperty(TableSchema.ExtendedPropertyCollection exPropCol, string extendedPropertyName)
			{
				TableSchema.ExtendedProperty extendedProperty = null;
				if (exPropCol.Contains(extendedPropertyName))
				{
					extendedProperty = exPropCol[extendedPropertyName];
					if (string.IsNullOrEmpty(extendedProperty.PropertyValue))
					{
						extendedProperty = null;
					}
				}
				return extendedProperty;
			}

			// Token: 0x04000077 RID: 119
			private string propertyName;

			// Token: 0x04000078 RID: 120
			private string propertyValue;
		}

		/// <summary>
		/// Summary for the ExtendedPropertyCollection class
		/// </summary>
		// Token: 0x02000011 RID: 17
		[Serializable]
		public class ExtendedPropertyCollection : KeyedCollection<string, TableSchema.ExtendedProperty>
		{
			/// <summary>
			/// Gets the key for item.
			/// </summary>
			/// <param name="extendedProperty">The extended property.</param>
			/// <returns></returns>
			// Token: 0x060001B9 RID: 441 RVA: 0x00009ADC File Offset: 0x00007CDC
			protected override string GetKeyForItem(TableSchema.ExtendedProperty extendedProperty)
			{
				return extendedProperty.PropertyName;
			}
		}

		/// <summary>
		/// Summary for the ForeignKeyTable class
		/// </summary>
		// Token: 0x02000012 RID: 18
		[Serializable]
		public class ForeignKeyTable : TableSchema.AbstractTableSchema
		{
			/// <summary>
			/// Initializes a new instance of the <see cref="T:SubSonic.TableSchema.ForeignKeyTable" /> class.
			/// </summary>
			/// <param name="dataProvider">The data provider.</param>
			// Token: 0x060001BB RID: 443 RVA: 0x00009AEC File Offset: 0x00007CEC
			public ForeignKeyTable(DataProvider dataProvider)
			{
				base.Provider = dataProvider;
			}

			/// <summary>
			/// The PK on the Primary table - CategoryID in Categories.
			/// </summary>
			// Token: 0x17000054 RID: 84
			// (get) Token: 0x060001BC RID: 444 RVA: 0x00009AFB File Offset: 0x00007CFB
			// (set) Token: 0x060001BD RID: 445 RVA: 0x00009B03 File Offset: 0x00007D03
			public string PrimaryColumnName
			{
				get
				{
					return this._primaryColumnName;
				}
				set
				{
					this._primaryColumnName = value;
				}
			}

			/// <summary>
			/// The foreign key column on the foreign table - CategoryID in Products for instance
			/// </summary>
			// Token: 0x17000055 RID: 85
			// (get) Token: 0x060001BE RID: 446 RVA: 0x00009B0C File Offset: 0x00007D0C
			// (set) Token: 0x060001BF RID: 447 RVA: 0x00009B14 File Offset: 0x00007D14
			public string ForeignColumnName
			{
				get
				{
					return this._foreignColumnName;
				}
				set
				{
					this._foreignColumnName = value;
				}
			}

			/// <summary>
			/// Gets or sets the name of the column.
			/// </summary>
			/// <value>The name of the column.</value>
			// Token: 0x17000056 RID: 86
			// (get) Token: 0x060001C0 RID: 448 RVA: 0x00009B1D File Offset: 0x00007D1D
			// (set) Token: 0x060001C1 RID: 449 RVA: 0x00009B25 File Offset: 0x00007D25
			public string ColumnName
			{
				get
				{
					return this._columnName;
				}
				set
				{
					this._columnName = value;
					base.PropertyName = TableSchema.TableColumn.TransformPropertyName(this._columnName, base.TableName, base.Provider);
				}
			}

			// Token: 0x04000079 RID: 121
			private string _columnName;

			// Token: 0x0400007A RID: 122
			private string _foreignColumnName;

			// Token: 0x0400007B RID: 123
			private string _primaryColumnName;
		}

		/// <summary>
		/// Summary for the ForeignKeyTableCollection class
		/// </summary>
		// Token: 0x02000013 RID: 19
		[Serializable]
		public class ForeignKeyTableCollection : List<TableSchema.ForeignKeyTable>
		{
		}

		/// <summary>
		/// Summary for the ManyToManyDetails class
		/// </summary>
		// Token: 0x02000014 RID: 20
		[Serializable]
		public class ManyToManyDetails
		{
			/// <summary>
			/// Gets or sets the links to table.
			/// </summary>
			/// <value>The links to table.</value>
			// Token: 0x17000057 RID: 87
			// (get) Token: 0x060001C3 RID: 451 RVA: 0x00009B53 File Offset: 0x00007D53
			// (set) Token: 0x060001C4 RID: 452 RVA: 0x00009B5B File Offset: 0x00007D5B
			public string LinksToTable
			{
				get
				{
					return this.linksToTable;
				}
				set
				{
					this.linksToTable = value;
				}
			}

			/// <summary>
			/// Gets or sets the links to column.
			/// </summary>
			/// <value>The links to column.</value>
			// Token: 0x17000058 RID: 88
			// (get) Token: 0x060001C5 RID: 453 RVA: 0x00009B64 File Offset: 0x00007D64
			// (set) Token: 0x060001C6 RID: 454 RVA: 0x00009B6C File Offset: 0x00007D6C
			public string LinksToColumn
			{
				get
				{
					return this.linksToColum;
				}
				set
				{
					this.linksToColum = value;
				}
			}

			/// <summary>
			/// Gets or sets the name of the map table.
			/// </summary>
			/// <value>The name of the map table.</value>
			// Token: 0x17000059 RID: 89
			// (get) Token: 0x060001C7 RID: 455 RVA: 0x00009B75 File Offset: 0x00007D75
			// (set) Token: 0x060001C8 RID: 456 RVA: 0x00009B7D File Offset: 0x00007D7D
			public string MapTableName
			{
				get
				{
					return this.mapTableName;
				}
				set
				{
					this.mapTableName = value;
				}
			}

			// Token: 0x0400007C RID: 124
			private string linksToColum;

			// Token: 0x0400007D RID: 125
			private string linksToTable;

			// Token: 0x0400007E RID: 126
			private string mapTableName;
		}

		/// <summary>
		/// Summary for the ManyToManyDetailsCollection class
		/// </summary>
		// Token: 0x02000015 RID: 21
		[Serializable]
		public class ManyToManyDetailsCollection : List<TableSchema.ManyToManyDetails>
		{
		}

		/// <summary>
		/// Summary for the ManyToManyRelationship class
		/// </summary>
		// Token: 0x02000016 RID: 22
		[Serializable]
		public class ManyToManyRelationship : TableSchema.AbstractTableSchema
		{
			/// <summary>
			/// Initializes a new instance of the <see cref="T:SubSonic.TableSchema.ManyToManyRelationship" /> class.
			/// </summary>
			/// <param name="tableName">Name of the table.</param>
			/// <param name="dataProvider">The data provider.</param>
			// Token: 0x060001CB RID: 459 RVA: 0x00009B98 File Offset: 0x00007D98
			public ManyToManyRelationship(string tableName, DataProvider dataProvider)
			{
				base.Provider = dataProvider;
				this.mapTableName = tableName;
				base.Name = this.mapTableName;
				base.ClassName = TableSchema.AbstractTableSchema.TransformClassName(base.Name, false, base.TableType, base.Provider);
				base.ClassNamePlural = TableSchema.AbstractTableSchema.TransformClassName(base.Name, false, base.TableType, base.Provider);
				base.DisplayName = Utility.ParseCamelToProper(base.ClassName);
				base.PropertyName = TableSchema.AbstractTableSchema.TransformClassName(base.Name, false, base.TableType, base.Provider);
			}

			/// <summary>
			/// Gets the name of the map table.
			/// </summary>
			/// <value>The name of the map table.</value>
			// Token: 0x1700005A RID: 90
			// (get) Token: 0x060001CC RID: 460 RVA: 0x00009C30 File Offset: 0x00007E30
			public string MapTableName
			{
				get
				{
					return this.mapTableName;
				}
			}

			/// <summary>
			/// Gets or sets the map table local table key column.
			/// </summary>
			/// <value>The map table local table key column.</value>
			// Token: 0x1700005B RID: 91
			// (get) Token: 0x060001CD RID: 461 RVA: 0x00009C38 File Offset: 0x00007E38
			// (set) Token: 0x060001CE RID: 462 RVA: 0x00009C40 File Offset: 0x00007E40
			public string MapTableLocalTableKeyColumn
			{
				get
				{
					return this.mapTableLocalTableKeyColumn;
				}
				set
				{
					this.mapTableLocalTableKeyColumn = value;
				}
			}

			/// <summary>
			/// Gets or sets the map table foreign table key column.
			/// </summary>
			/// <value>The map table foreign table key column.</value>
			// Token: 0x1700005C RID: 92
			// (get) Token: 0x060001CF RID: 463 RVA: 0x00009C49 File Offset: 0x00007E49
			// (set) Token: 0x060001D0 RID: 464 RVA: 0x00009C51 File Offset: 0x00007E51
			public string MapTableForeignTableKeyColumn
			{
				get
				{
					return this.mapTableForeignTableKeyColumn;
				}
				set
				{
					this.mapTableForeignTableKeyColumn = value;
				}
			}

			/// <summary>
			/// Gets or sets the foreign primary key.
			/// </summary>
			/// <value>The foreign primary key.</value>
			// Token: 0x1700005D RID: 93
			// (get) Token: 0x060001D1 RID: 465 RVA: 0x00009C5A File Offset: 0x00007E5A
			// (set) Token: 0x060001D2 RID: 466 RVA: 0x00009C62 File Offset: 0x00007E62
			public string ForeignPrimaryKey
			{
				get
				{
					return this.foreignPrimaryKey;
				}
				set
				{
					this.foreignPrimaryKey = value;
				}
			}

			/// <summary>
			/// Gets or sets the name of the foreign table.
			/// </summary>
			/// <value>The name of the foreign table.</value>
			// Token: 0x1700005E RID: 94
			// (get) Token: 0x060001D3 RID: 467 RVA: 0x00009C6B File Offset: 0x00007E6B
			// (set) Token: 0x060001D4 RID: 468 RVA: 0x00009C73 File Offset: 0x00007E73
			public string ForeignTableName
			{
				get
				{
					return this.foreignTableName;
				}
				set
				{
					this.foreignTableName = value;
				}
			}

			// Token: 0x0400007F RID: 127
			private readonly string mapTableName;

			// Token: 0x04000080 RID: 128
			private string foreignPrimaryKey;

			// Token: 0x04000081 RID: 129
			private string foreignTableName;

			// Token: 0x04000082 RID: 130
			private string mapTableForeignTableKeyColumn;

			// Token: 0x04000083 RID: 131
			private string mapTableLocalTableKeyColumn;
		}

		/// <summary>
		/// Summary for the ManyToManyRelationshipCollection class
		/// </summary>
		// Token: 0x02000017 RID: 23
		[Serializable]
		public class ManyToManyRelationshipCollection : List<TableSchema.ManyToManyRelationship>
		{
		}

		/// <summary>
		/// Summary for the PrimaryKeyTable class
		/// </summary>
		// Token: 0x02000018 RID: 24
		[Serializable]
		public class PrimaryKeyTable : TableSchema.AbstractTableSchema
		{
			/// <summary>
			/// Initializes a new instance of the <see cref="T:SubSonic.TableSchema.PrimaryKeyTable" /> class.
			/// </summary>
			/// <param name="dataProvider">The data provider.</param>
			// Token: 0x060001D6 RID: 470 RVA: 0x00009C84 File Offset: 0x00007E84
			public PrimaryKeyTable(DataProvider dataProvider)
			{
				base.Provider = dataProvider;
			}

			/// <summary>
			/// Gets or sets the name of the column.
			/// </summary>
			/// <value>The name of the column.</value>
			// Token: 0x1700005F RID: 95
			// (get) Token: 0x060001D7 RID: 471 RVA: 0x00009C93 File Offset: 0x00007E93
			// (set) Token: 0x060001D8 RID: 472 RVA: 0x00009C9B File Offset: 0x00007E9B
			public string ColumnName
			{
				get
				{
					return this._columnName;
				}
				set
				{
					this._columnName = value;
					base.PropertyName = TableSchema.TableColumn.TransformPropertyName(this._columnName, base.TableName, base.Provider);
				}
			}

			// Token: 0x04000084 RID: 132
			private string _columnName;
		}

		/// <summary>
		/// Summary for the PrimaryKeyTableCollection class
		/// </summary>
		// Token: 0x02000019 RID: 25
		[Serializable]
		public class PrimaryKeyTableCollection : List<TableSchema.PrimaryKeyTable>
		{
		}

		/// <summary>
		/// Holds information about the base table - this class should be
		/// static for each object
		/// </summary>
		// Token: 0x0200001A RID: 26
		[Serializable]
		public class Table : TableSchema.AbstractTableSchema
		{
			/// <summary>
			/// Initializes a new instance of the <see cref="T:SubSonic.TableSchema.Table" /> class.
			/// </summary>
			/// <param name="dataProvider">The data provider.</param>
			// Token: 0x060001DA RID: 474 RVA: 0x00009CC9 File Offset: 0x00007EC9
			public Table(DataProvider dataProvider)
			{
				base.Provider = dataProvider;
			}

			/// <summary>
			/// Initializes a new instance of the <see cref="T:SubSonic.TableSchema.Table" /> class.
			/// </summary>
			/// <param name="providerName">Name of the provider.</param>
			/// <param name="tableName">Name of the table.</param>
			// Token: 0x060001DB RID: 475 RVA: 0x00009CFC File Offset: 0x00007EFC
			public Table(string providerName, string tableName)
			{
				base.Provider = DataService.Providers[providerName];
				base.Name = tableName;
			}

			/// <summary>
			/// Initializes a new instance of the <see cref="T:SubSonic.TableSchema.Table" /> class.
			/// </summary>
			/// <param name="tableName">Name of the table.</param>
			// Token: 0x060001DC RID: 476 RVA: 0x00009D48 File Offset: 0x00007F48
			public Table(string tableName)
			{
				base.Provider = DataService.Provider;
				base.Name = tableName;
			}

			/// <summary>
			/// Initializes a new instance of the <see cref="T:SubSonic.TableSchema.Table" /> class.
			/// </summary>
			/// <param name="tableName">Name of the table.</param>
			/// <param name="tableType">Type of the table.</param>
			/// <param name="dataProvider">The data provider.</param>
			// Token: 0x060001DD RID: 477 RVA: 0x00009D83 File Offset: 0x00007F83
			public Table(string tableName, TableType tableType, DataProvider dataProvider)
			{
				base.Provider = dataProvider;
				base.TableType = tableType;
				base.Name = tableName;
			}

			/// <summary>
			/// Gets or sets the many to manys.
			/// </summary>
			/// <value>The many to manys.</value>
			// Token: 0x17000060 RID: 96
			// (get) Token: 0x060001DE RID: 478 RVA: 0x00009DC1 File Offset: 0x00007FC1
			// (set) Token: 0x060001DF RID: 479 RVA: 0x00009DC9 File Offset: 0x00007FC9
			public TableSchema.ManyToManyRelationshipCollection ManyToManys
			{
				get
				{
					return this.manyToManys;
				}
				set
				{
					this.manyToManys = value;
				}
			}

			/// <summary>
			/// Gets or sets the primary key tables.
			/// </summary>
			/// <value>The primary key tables.</value>
			// Token: 0x17000061 RID: 97
			// (get) Token: 0x060001E0 RID: 480 RVA: 0x00009DD2 File Offset: 0x00007FD2
			// (set) Token: 0x060001E1 RID: 481 RVA: 0x00009DDA File Offset: 0x00007FDA
			public TableSchema.PrimaryKeyTableCollection PrimaryKeyTables
			{
				get
				{
					return this._primaryKeys;
				}
				set
				{
					this._primaryKeys = value;
				}
			}

			/// <summary>
			/// Gets or sets the foreign keys.
			/// </summary>
			/// <value>The foreign keys.</value>
			// Token: 0x17000062 RID: 98
			// (get) Token: 0x060001E2 RID: 482 RVA: 0x00009DE3 File Offset: 0x00007FE3
			// (set) Token: 0x060001E3 RID: 483 RVA: 0x00009DEB File Offset: 0x00007FEB
			public TableSchema.ForeignKeyTableCollection ForeignKeys
			{
				get
				{
					return this._foreignKeys;
				}
				set
				{
					this._foreignKeys = value;
				}
			}

			/// <summary>
			/// Gets or sets a value indicating whether this instance has many to many.
			/// </summary>
			/// <value>
			/// 	<c>true</c> if this instance has many to many; otherwise, <c>false</c>.
			/// </value>
			// Token: 0x17000063 RID: 99
			// (get) Token: 0x060001E4 RID: 484 RVA: 0x00009DF4 File Offset: 0x00007FF4
			// (set) Token: 0x060001E5 RID: 485 RVA: 0x00009DFC File Offset: 0x00007FFC
			public bool HasManyToMany
			{
				get
				{
					return this._hasManyToMany;
				}
				set
				{
					this._hasManyToMany = value;
				}
			}

			/// <summary>
			/// Gets or sets the columns.
			/// </summary>
			/// <value>The columns.</value>
			// Token: 0x17000064 RID: 100
			// (get) Token: 0x060001E6 RID: 486 RVA: 0x00009E05 File Offset: 0x00008005
			// (set) Token: 0x060001E7 RID: 487 RVA: 0x00009E0D File Offset: 0x0000800D
			public TableSchema.TableColumnCollection Columns
			{
				get
				{
					return this.columns;
				}
				set
				{
					this.columns = value;
				}
			}

			/// <summary>
			/// Gets the primary key.
			/// </summary>
			/// <value>The primary key.</value>
			// Token: 0x17000065 RID: 101
			// (get) Token: 0x060001E8 RID: 488 RVA: 0x00009E16 File Offset: 0x00008016
			public TableSchema.TableColumn PrimaryKey
			{
				get
				{
					if (this.columns != null)
					{
						this.primaryKey = this.columns.GetPrimaryKey();
					}
					return this.primaryKey;
				}
			}

			/// <summary>
			/// A descriptive column for this schema. An example would be "ProductName" for Northwind products
			/// </summary>
			// Token: 0x17000066 RID: 102
			// (get) Token: 0x060001E9 RID: 489 RVA: 0x00009E38 File Offset: 0x00008038
			public TableSchema.TableColumn Descriptor
			{
				get
				{
					TableSchema.TableColumn tableColumn = null;
					foreach (TableSchema.TableColumn tableColumn2 in this.columns)
					{
						if (tableColumn2.IsString && !tableColumn2.IsPrimaryKey && !tableColumn2.IsForeignKey)
						{
							tableColumn = tableColumn2;
							break;
						}
					}
					if (tableColumn == null)
					{
						tableColumn = this.PrimaryKey;
					}
					return tableColumn;
				}
			}

			/// <summary>
			/// Gets the primary keys.
			/// </summary>
			/// <value>The primary keys.</value>
			// Token: 0x17000067 RID: 103
			// (get) Token: 0x060001EA RID: 490 RVA: 0x00009EB0 File Offset: 0x000080B0
			public TableSchema.TableColumn[] PrimaryKeys
			{
				get
				{
					if (this.columns != null)
					{
						this.primaryKeys = this.columns.GetPrimaryKeys();
					}
					return this.primaryKeys;
				}
			}

			/// <summary>
			/// Gets a value indicating whether this instance has a primary key.
			/// </summary>
			/// <value>
			/// 	<c>true</c> if this instance has primary key; otherwise, <c>false</c>.
			/// </value>
			// Token: 0x17000068 RID: 104
			// (get) Token: 0x060001EB RID: 491 RVA: 0x00009ED1 File Offset: 0x000080D1
			public bool HasPrimaryKey
			{
				get
				{
					return this.PrimaryKeys.Length > 0;
				}
			}

			/// <summary>
			/// Determines whether [has foreign keys].
			/// </summary>
			/// <returns>
			/// 	<c>true</c> if [has foreign keys]; otherwise, <c>false</c>.
			/// </returns>
			// Token: 0x17000069 RID: 105
			// (get) Token: 0x060001EC RID: 492 RVA: 0x00009EDE File Offset: 0x000080DE
			public bool HasForeignKeys
			{
				get
				{
					return this.ForeignKeys.Count > 0;
				}
			}

			/// <summary>
			/// Returns a delimited string list of each column
			/// </summary>
			/// <param name="delim">The delim.</param>
			/// <param name="useQualified">if set to <c>true</c> [use qualified].</param>
			/// <param name="omitPrimaryKey">if set to <c>true</c> [omit primary key].</param>
			/// <returns></returns>
			// Token: 0x060001ED RID: 493 RVA: 0x00009EF0 File Offset: 0x000080F0
			public string GetDelimitedColumnList(string delim, bool useQualified, bool omitPrimaryKey)
			{
				bool flag = true;
				StringBuilder stringBuilder = new StringBuilder();
				foreach (TableSchema.TableColumn tableColumn in this.columns)
				{
					bool flag2 = true;
					if (tableColumn.IsPrimaryKey && omitPrimaryKey)
					{
						flag2 = false;
					}
					if (flag2)
					{
						if (!flag)
						{
							stringBuilder.Append(delim);
						}
						if (useQualified)
						{
							stringBuilder.Append(tableColumn.QualifiedName);
						}
						else
						{
							stringBuilder.Append(tableColumn.ColumnName);
						}
						flag = false;
					}
				}
				return stringBuilder.ToString();
			}

			/// <summary>
			/// Override Equals() to test and see if the table name is the same, and the column
			/// names are the same
			/// </summary>
			/// <param name="obj"></param>
			/// <returns></returns>
			// Token: 0x060001EE RID: 494 RVA: 0x00009F8C File Offset: 0x0000818C
			public override bool Equals(object obj)
			{
				bool flag = false;
				if (obj is TableSchema.Table)
				{
					TableSchema.Table table = (TableSchema.Table)obj;
					flag = (table.Name == base.Name);
					if (flag)
					{
						flag = (this.columns.Count == table.columns.Count);
					}
					if (flag)
					{
						foreach (TableSchema.TableColumn tableColumn in this.columns)
						{
							if (!table.columns.Contains(tableColumn.ColumnName))
							{
								flag = false;
								break;
							}
						}
					}
				}
				return flag;
			}

			/// <summary>
			/// Serves as a hash function for a particular type.
			/// </summary>
			/// <returns>
			/// A hash code for the current <see cref="T:System.Object" />.
			/// </returns>
			// Token: 0x060001EF RID: 495 RVA: 0x0000A034 File Offset: 0x00008234
			[EditorBrowsable(EditorBrowsableState.Never)]
			public override int GetHashCode()
			{
				return base.GetHashCode();
			}

			/// <summary>
			/// Adds the column.
			/// </summary>
			/// <param name="tableColumn">The table column.</param>
			// Token: 0x060001F0 RID: 496 RVA: 0x0000A03C File Offset: 0x0000823C
			public void AddColumn(TableSchema.TableColumn tableColumn)
			{
				if (this.Columns == null)
				{
					this.Columns = new TableSchema.TableColumnCollection();
				}
				if (tableColumn.IsPrimaryKey)
				{
					if (this.PrimaryKey == null)
					{
						this.columns.Insert(0, tableColumn);
						return;
					}
					throw new Exception("This schema already has a primary key");
				}
				else
				{
					if (!this.Columns.Contains(tableColumn.ColumnName))
					{
						this.columns.Add(tableColumn);
						return;
					}
					throw new Exception("Column '" + tableColumn.ColumnName + "' defined twice");
				}
			}

			/// <summary>
			/// Adds the long text.
			/// </summary>
			/// <param name="columnName">Name of the column.</param>
			/// <param name="nullable">if set to <c>true</c> [nullable].</param>
			/// <param name="defaultValue">The default value.</param>
			// Token: 0x060001F1 RID: 497 RVA: 0x0000A0BF File Offset: 0x000082BF
			public void AddLongText(string columnName, bool nullable, string defaultValue)
			{
				this.AddColumn(columnName, DbType.String, 9000, nullable, defaultValue);
			}

			/// <summary>
			/// Adds the column.
			/// </summary>
			/// <param name="columnName">Name of the column.</param>
			// Token: 0x060001F2 RID: 498 RVA: 0x0000A0D1 File Offset: 0x000082D1
			public void AddColumn(string columnName)
			{
				this.AddColumn(columnName, DbType.String, 64, true, string.Empty);
			}

			/// <summary>
			/// Adds the column.
			/// </summary>
			/// <param name="columnName">Name of the column.</param>
			/// <param name="dbType">Type of the db.</param>
			// Token: 0x060001F3 RID: 499 RVA: 0x0000A0E4 File Offset: 0x000082E4
			public void AddColumn(string columnName, DbType dbType)
			{
				int length = 0;
				if (dbType == DbType.String)
				{
					length = 64;
				}
				this.AddColumn(columnName, dbType, length, true, string.Empty);
			}

			/// <summary>
			/// Adds the column.
			/// </summary>
			/// <param name="columnName">Name of the column.</param>
			/// <param name="dbType">Type of the db.</param>
			/// <param name="length">The length.</param>
			// Token: 0x060001F4 RID: 500 RVA: 0x0000A10A File Offset: 0x0000830A
			public void AddColumn(string columnName, DbType dbType, int length)
			{
				this.AddColumn(columnName, dbType, length, true, string.Empty);
			}

			/// <summary>
			/// Adds the column.
			/// </summary>
			/// <param name="columnName">Name of the column.</param>
			/// <param name="dbType">Type of the db.</param>
			/// <param name="length">The length.</param>
			/// <param name="nullable">if set to <c>true</c> [nullable].</param>
			// Token: 0x060001F5 RID: 501 RVA: 0x0000A11B File Offset: 0x0000831B
			public void AddColumn(string columnName, DbType dbType, int length, bool nullable)
			{
				this.AddColumn(columnName, dbType, length, nullable, string.Empty);
			}

			/// <summary>
			/// Adds the column.
			/// </summary>
			/// <param name="columnName">Name of the column.</param>
			/// <param name="dbType">Type of the db.</param>
			/// <param name="length">The length.</param>
			/// <param name="nullable">if set to <c>true</c> [nullable].</param>
			/// <param name="defaultValue">The default value.</param>
			// Token: 0x060001F6 RID: 502 RVA: 0x0000A130 File Offset: 0x00008330
			public void AddColumn(string columnName, DbType dbType, int length, bool nullable, string defaultValue)
			{
				this.AddColumn(new TableSchema.TableColumn(this)
				{
					ColumnName = columnName,
					MaxLength = length,
					DataType = dbType,
					IsNullable = nullable,
					DefaultSetting = defaultValue
				});
			}

			/// <summary>
			/// Removes the column.
			/// </summary>
			/// <param name="columnName">Name of the column.</param>
			// Token: 0x060001F7 RID: 503 RVA: 0x0000A170 File Offset: 0x00008370
			public void RemoveColumn(string columnName)
			{
				TableSchema.TableColumn column = this.GetColumn(columnName);
				if (column != null)
				{
					column.Deleted = true;
				}
			}

			/// <summary>
			/// Adds the primary key column.
			/// </summary>
			// Token: 0x060001F8 RID: 504 RVA: 0x0000A18F File Offset: 0x0000838F
			public void AddPrimaryKeyColumn()
			{
				this.AddPrimaryKeyColumn(base.Name + "Id");
			}

			/// <summary>
			/// Adds the primary key column.
			/// </summary>
			/// <param name="columnName">Name of the column.</param>
			// Token: 0x060001F9 RID: 505 RVA: 0x0000A1A8 File Offset: 0x000083A8
			public void AddPrimaryKeyColumn(string columnName)
			{
				this.AddColumn(new TableSchema.TableColumn(this)
				{
					ColumnName = columnName,
					AutoIncrement = true,
					DataType = DbType.Int32,
					IsPrimaryKey = true
				});
			}

			/// <summary>
			/// Gets the column.
			/// </summary>
			/// <param name="columnName">Name of the column.</param>
			/// <returns></returns>
			// Token: 0x060001FA RID: 506 RVA: 0x0000A1E0 File Offset: 0x000083E0
			public TableSchema.TableColumn GetColumn(string columnName)
			{
				TableSchema.TableColumn result = null;
				foreach (TableSchema.TableColumn tableColumn in this.Columns)
				{
					if (Utility.IsMatch(tableColumn.ColumnName.Trim(), columnName.Trim()))
					{
						result = tableColumn;
						break;
					}
				}
				return result;
			}

			// Token: 0x04000085 RID: 133
			private TableSchema.ForeignKeyTableCollection _foreignKeys = new TableSchema.ForeignKeyTableCollection();

			// Token: 0x04000086 RID: 134
			private bool _hasManyToMany;

			// Token: 0x04000087 RID: 135
			private TableSchema.PrimaryKeyTableCollection _primaryKeys = new TableSchema.PrimaryKeyTableCollection();

			// Token: 0x04000088 RID: 136
			private TableSchema.TableColumnCollection columns;

			// Token: 0x04000089 RID: 137
			private TableSchema.ManyToManyRelationshipCollection manyToManys = new TableSchema.ManyToManyRelationshipCollection();

			// Token: 0x0400008A RID: 138
			private TableSchema.TableColumn primaryKey;

			// Token: 0x0400008B RID: 139
			private TableSchema.TableColumn[] primaryKeys;
		}

		/// <summary>
		/// Summary for the TableCollection class
		/// </summary>
		// Token: 0x0200001B RID: 27
		[Serializable]
		public class TableCollection : List<TableSchema.Table>
		{
			/// <summary>
			/// Gets or sets the <see cref="T:SubSonic.TableSchema.Table" /> with the specified table name.
			/// </summary>
			/// <value></value>
			// Token: 0x1700006A RID: 106
			public TableSchema.Table this[string tableName]
			{
				get
				{
					TableSchema.Table result = null;
					foreach (TableSchema.Table table in this)
					{
						if (Utility.IsMatch(table.Name, tableName))
						{
							result = table;
							break;
						}
					}
					return result;
				}
				set
				{
					int num = 0;
					foreach (TableSchema.Table table in this)
					{
						if (Utility.IsMatch(table.Name, tableName))
						{
							base[num] = value;
							break;
						}
						num++;
					}
				}
			}
		}

		/// <summary>
		/// A helper class to help define the columns in an underlying table
		/// </summary>
		// Token: 0x0200001C RID: 28
		[Serializable]
		public class TableColumn
		{
			/// <summary>
			/// Initializes a new instance of the <see cref="T:SubSonic.TableSchema.TableColumn" /> class.
			/// </summary>
			/// <param name="tableSchema">The table schema.</param>
			// Token: 0x060001FE RID: 510 RVA: 0x0000A318 File Offset: 0x00008518
			public TableColumn(TableSchema.Table tableSchema)
			{
				this.table = tableSchema;
			}

			/// <summary>
			/// Gets or sets the audit message.
			/// </summary>
			/// <value>The audit message.</value>
			// Token: 0x1700006B RID: 107
			// (get) Token: 0x060001FF RID: 511 RVA: 0x0000A332 File Offset: 0x00008532
			// (set) Token: 0x06000200 RID: 512 RVA: 0x0000A33A File Offset: 0x0000853A
			public string AuditMessage
			{
				get
				{
					return this._auditMessage;
				}
				set
				{
					this._auditMessage = value;
				}
			}

			/// <summary>
			/// Gets the name of the column in delimited format, based on the provider.
			/// </summary>
			/// <value>The delimited name of the column</value>
			// Token: 0x1700006C RID: 108
			// (get) Token: 0x06000201 RID: 513 RVA: 0x0000A343 File Offset: 0x00008543
			public string DelimitedName
			{
				get
				{
					return this.Table.Provider.DelimitDbName(this.columnName);
				}
			}

			/// <summary>
			/// Gets the name of column in fully qualified format, based on the provider.
			/// </summary>
			/// <value>The fully qualified name of the column.</value>
			// Token: 0x1700006D RID: 109
			// (get) Token: 0x06000202 RID: 514 RVA: 0x0000A35C File Offset: 0x0000855C
			public string QualifiedName
			{
				get
				{
					string str = string.IsNullOrEmpty(this.Table.SchemaName) ? string.Empty : (this.Table.Provider.DelimitDbName(this.Table.SchemaName) + ".");
					return str + Utility.QualifyColumnName(this.Table.Name, this.ColumnName, this.Table.Provider);
				}
			}

			/// <summary>
			/// Gets or sets a value indicating whether this <see cref="T:SubSonic.TableSchema.TableColumn" /> is deleted.
			/// </summary>
			/// <value><c>true</c> if deleted; otherwise, <c>false</c>.</value>
			// Token: 0x1700006E RID: 110
			// (get) Token: 0x06000203 RID: 515 RVA: 0x0000A3CF File Offset: 0x000085CF
			// (set) Token: 0x06000204 RID: 516 RVA: 0x0000A3D7 File Offset: 0x000085D7
			public bool Deleted
			{
				get
				{
					return this._deleted;
				}
				set
				{
					this._deleted = value;
				}
			}

			/// <summary>
			/// Gets or sets a value indicating whether this <see cref="T:SubSonic.TableSchema.TableColumn" /> is altered.
			/// </summary>
			/// <value><c>true</c> if altered; otherwise, <c>false</c>.</value>
			// Token: 0x1700006F RID: 111
			// (get) Token: 0x06000205 RID: 517 RVA: 0x0000A3E0 File Offset: 0x000085E0
			// (set) Token: 0x06000206 RID: 518 RVA: 0x0000A3E8 File Offset: 0x000085E8
			public bool Altered
			{
				get
				{
					return this._altered;
				}
				set
				{
					this._altered = value;
				}
			}

			/// <summary>
			/// Gets or sets the default setting.
			/// </summary>
			/// <value>The default setting.</value>
			// Token: 0x17000070 RID: 112
			// (get) Token: 0x06000207 RID: 519 RVA: 0x0000A3F1 File Offset: 0x000085F1
			// (set) Token: 0x06000208 RID: 520 RVA: 0x0000A3F9 File Offset: 0x000085F9
			public string DefaultSetting
			{
				get
				{
					return this.defaultSetting;
				}
				set
				{
					this.defaultSetting = value;
				}
			}

			/// <summary>
			/// Gets or sets the table.
			/// </summary>
			/// <value>The table.</value>
			// Token: 0x17000071 RID: 113
			// (get) Token: 0x06000209 RID: 521 RVA: 0x0000A402 File Offset: 0x00008602
			// (set) Token: 0x0600020A RID: 522 RVA: 0x0000A40A File Offset: 0x0000860A
			public TableSchema.Table Table
			{
				get
				{
					return this.table;
				}
				set
				{
					this.table = value;
				}
			}

			/// <summary>
			/// Gets or sets a value indicating whether this instance is foreign key.
			/// </summary>
			/// <value>
			/// 	<c>true</c> if this instance is foreign key; otherwise, <c>false</c>.
			/// </value>
			// Token: 0x17000072 RID: 114
			// (get) Token: 0x0600020B RID: 523 RVA: 0x0000A413 File Offset: 0x00008613
			// (set) Token: 0x0600020C RID: 524 RVA: 0x0000A41B File Offset: 0x0000861B
			public bool IsForeignKey
			{
				get
				{
					return this.isForeignKey;
				}
				set
				{
					this.isForeignKey = value;
				}
			}

			/// <summary>
			/// Gets or sets the name of the foreign key table.
			/// </summary>
			/// <value>The name of the foreign key table.</value>
			// Token: 0x17000073 RID: 115
			// (get) Token: 0x0600020D RID: 525 RVA: 0x0000A424 File Offset: 0x00008624
			// (set) Token: 0x0600020E RID: 526 RVA: 0x0000A473 File Offset: 0x00008673
			public string ForeignKeyTableName
			{
				get
				{
					if (this.IsForeignKey && this.foreignKeyTableName == null)
					{
						this.foreignKeyTableName = DataService.GetForeignKeyTableName(this.ColumnName, this.Table.Name, this.Table.Provider.Name);
					}
					return this.foreignKeyTableName;
				}
				set
				{
					this.foreignKeyTableName = value;
				}
			}

			/// <summary>
			/// Gets or sets the name of the schema.
			/// </summary>
			/// <value>The name of the schema.</value>
			// Token: 0x17000074 RID: 116
			// (get) Token: 0x0600020F RID: 527 RVA: 0x0000A47C File Offset: 0x0000867C
			// (set) Token: 0x06000210 RID: 528 RVA: 0x0000A484 File Offset: 0x00008684
			public string SchemaName
			{
				get
				{
					return this.schemaName;
				}
				set
				{
					this.schemaName = value;
				}
			}

			/// <summary>
			/// Gets or sets a value indicating whether this instance is primary key.
			/// </summary>
			/// <value>
			/// 	<c>true</c> if this instance is primary key; otherwise, <c>false</c>.
			/// </value>
			// Token: 0x17000075 RID: 117
			// (get) Token: 0x06000211 RID: 529 RVA: 0x0000A48D File Offset: 0x0000868D
			// (set) Token: 0x06000212 RID: 530 RVA: 0x0000A495 File Offset: 0x00008695
			public bool IsPrimaryKey
			{
				get
				{
					return this.isPrimaryKey;
				}
				set
				{
					this.isPrimaryKey = value;
				}
			}

			/// <summary>
			/// Gets or sets a value indicating whether this instance is nullable.
			/// </summary>
			/// <value>
			/// 	<c>true</c> if this instance is nullable; otherwise, <c>false</c>.
			/// </value>
			// Token: 0x17000076 RID: 118
			// (get) Token: 0x06000213 RID: 531 RVA: 0x0000A49E File Offset: 0x0000869E
			// (set) Token: 0x06000214 RID: 532 RVA: 0x0000A4A6 File Offset: 0x000086A6
			public bool IsNullable
			{
				get
				{
					return this.isNullable;
				}
				set
				{
					this.isNullable = value;
				}
			}

			/// <summary>
			/// Gets or sets a value indicating whether this instance is read only.
			/// </summary>
			/// <value>
			/// 	<c>true</c> if this instance is read only; otherwise, <c>false</c>.
			/// </value>
			// Token: 0x17000077 RID: 119
			// (get) Token: 0x06000215 RID: 533 RVA: 0x0000A4AF File Offset: 0x000086AF
			// (set) Token: 0x06000216 RID: 534 RVA: 0x0000A4B7 File Offset: 0x000086B7
			public bool IsReadOnly
			{
				get
				{
					return this.isReadOnly;
				}
				set
				{
					this.isReadOnly = value;
				}
			}

			/// <summary>
			/// Gets or sets the type of the data.
			/// </summary>
			/// <value>The type of the data.</value>
			// Token: 0x17000078 RID: 120
			// (get) Token: 0x06000217 RID: 535 RVA: 0x0000A4C0 File Offset: 0x000086C0
			// (set) Token: 0x06000218 RID: 536 RVA: 0x0000A4C8 File Offset: 0x000086C8
			public DbType DataType
			{
				get
				{
					return this.dbType;
				}
				set
				{
					this.dbType = value;
				}
			}

			/// <summary>
			/// Gets or sets the length of the max.
			/// </summary>
			/// <value>The length of the max.</value>
			// Token: 0x17000079 RID: 121
			// (get) Token: 0x06000219 RID: 537 RVA: 0x0000A4D1 File Offset: 0x000086D1
			// (set) Token: 0x0600021A RID: 538 RVA: 0x0000A4D9 File Offset: 0x000086D9
			public int MaxLength
			{
				get
				{
					return this.maxLength;
				}
				set
				{
					this.maxLength = value;
				}
			}

			/// <summary>
			/// Gets or sets the name of the column.
			/// </summary>
			/// <value>The name of the column.</value>
			// Token: 0x1700007A RID: 122
			// (get) Token: 0x0600021B RID: 539 RVA: 0x0000A4E2 File Offset: 0x000086E2
			// (set) Token: 0x0600021C RID: 540 RVA: 0x0000A4EC File Offset: 0x000086EC
			public string ColumnName
			{
				get
				{
					return this.columnName;
				}
				set
				{
					this.columnName = value;
					string name = this.columnName;
					this.propertyName = TableSchema.TableColumn.TransformPropertyName(name, this.Table.ClassName, this.table.Provider);
					this.displayName = TableSchema.TableColumn.TransformPropertyName(name, this.Table.ClassName, this.table.Provider);
					this.displayName = Utility.ParseCamelToProper(this.displayName);
					if (!Validation.IsUpperCase(this.displayName) && (this.IsPrimaryKey || this.IsForeignKey) && this.displayName.Length > 1)
					{
						string text = this.displayName.Substring(this.displayName.Length - 2, 2);
						if (Utility.IsMatch(text, "id") && text[0].ToString() == "I")
						{
							this.displayName = this.displayName.Substring(0, this.displayName.Length - 2);
						}
					}
					this.parameterName = Utility.PrefixParameter(Utility.StripNonAlphaNumeric(this.columnName), this.Table.Provider);
					this.argumentName = "var" + this.propertyName;
				}
			}

			/// <summary>
			/// Gets the name of the parameter.
			/// </summary>
			/// <value>The name of the parameter.</value>
			// Token: 0x1700007B RID: 123
			// (get) Token: 0x0600021D RID: 541 RVA: 0x0000A61F File Offset: 0x0000881F
			public string ParameterName
			{
				get
				{
					return this.parameterName;
				}
			}

			/// <summary>
			/// Gets the name of the property.
			/// </summary>
			/// <value>The name of the property.</value>
			// Token: 0x1700007C RID: 124
			// (get) Token: 0x0600021E RID: 542 RVA: 0x0000A627 File Offset: 0x00008827
			public string PropertyName
			{
				get
				{
					return this.propertyName;
				}
			}

			/// <summary>
			/// Gets the display name.
			/// </summary>
			/// <value>The display name.</value>
			// Token: 0x1700007D RID: 125
			// (get) Token: 0x0600021F RID: 543 RVA: 0x0000A62F File Offset: 0x0000882F
			public string DisplayName
			{
				get
				{
					return this.displayName;
				}
			}

			/// <summary>
			/// Gets the name of the argument.
			/// </summary>
			/// <value>The name of the argument.</value>
			// Token: 0x1700007E RID: 126
			// (get) Token: 0x06000220 RID: 544 RVA: 0x0000A637 File Offset: 0x00008837
			public string ArgumentName
			{
				get
				{
					return this.argumentName;
				}
			}

			/// <summary>
			/// Gets or sets a value indicating whether [auto increment].
			/// </summary>
			/// <value><c>true</c> if [auto increment]; otherwise, <c>false</c>.</value>
			// Token: 0x1700007F RID: 127
			// (get) Token: 0x06000221 RID: 545 RVA: 0x0000A63F File Offset: 0x0000883F
			// (set) Token: 0x06000222 RID: 546 RVA: 0x0000A647 File Offset: 0x00008847
			public bool AutoIncrement
			{
				get
				{
					return this.autoIncrement;
				}
				set
				{
					this.autoIncrement = value;
				}
			}

			/// <summary>
			/// Gets or sets the number scale.
			/// </summary>
			/// <value>The number scale.</value>
			// Token: 0x17000080 RID: 128
			// (get) Token: 0x06000223 RID: 547 RVA: 0x0000A650 File Offset: 0x00008850
			// (set) Token: 0x06000224 RID: 548 RVA: 0x0000A658 File Offset: 0x00008858
			public int NumberScale
			{
				get
				{
					return this.numberScale;
				}
				set
				{
					this.numberScale = value;
				}
			}

			/// <summary>
			/// Gets or sets the number precision.
			/// </summary>
			/// <value>The number precision.</value>
			// Token: 0x17000081 RID: 129
			// (get) Token: 0x06000225 RID: 549 RVA: 0x0000A661 File Offset: 0x00008861
			// (set) Token: 0x06000226 RID: 550 RVA: 0x0000A669 File Offset: 0x00008869
			public int NumberPrecision
			{
				get
				{
					return this.numberPrecision;
				}
				set
				{
					this.numberPrecision = value;
				}
			}

			/// <summary>
			/// Gets a value indicating whether this instance is a reserved column (CreatedOn, ModifiedOn, etc).
			/// </summary>
			/// <value>
			/// 	<c>true</c> if this instance is reserved; otherwise, <c>false</c>.
			/// </value>
			// Token: 0x17000082 RID: 130
			// (get) Token: 0x06000227 RID: 551 RVA: 0x0000A674 File Offset: 0x00008874
			public bool IsReservedColumn
			{
				get
				{
					return Utility.IsMatch(this.ColumnName, "CreatedBy") || Utility.IsMatch(this.ColumnName, "ModifiedBy") || Utility.IsMatch(this.ColumnName, "ModifiedOn") || Utility.IsMatch(this.ColumnName, "CreatedOn") || Utility.IsMatch(this.ColumnName, "Deleted") || Utility.IsMatch(this.ColumnName, "IsActive") || Utility.IsMatch(this.ColumnName, "IsDeleted");
				}
			}

			/// <summary>
			/// Gets a value indicating whether this instance is numeric.
			/// </summary>
			/// <value>
			/// 	<c>true</c> if this instance is numeric; otherwise, <c>false</c>.
			/// </value>
			// Token: 0x17000083 RID: 131
			// (get) Token: 0x06000228 RID: 552 RVA: 0x0000A704 File Offset: 0x00008904
			public bool IsNumeric
			{
				get
				{
					return this.DataType == DbType.Currency || this.DataType == DbType.Decimal || this.DataType == DbType.Double || this.DataType == DbType.Int16 || this.DataType == DbType.Int32 || this.DataType == DbType.Int64 || this.DataType == DbType.Single || this.DataType == DbType.UInt16 || this.DataType == DbType.UInt32 || this.DataType == DbType.UInt64 || this.DataType == DbType.VarNumeric;
				}
			}

			/// <summary>
			/// Gets a value indicating whether this instance is date time.
			/// </summary>
			/// <value>
			/// 	<c>true</c> if this instance is date time; otherwise, <c>false</c>.
			/// </value>
			// Token: 0x17000084 RID: 132
			// (get) Token: 0x06000229 RID: 553 RVA: 0x0000A77E File Offset: 0x0000897E
			public bool IsDateTime
			{
				get
				{
					return this.DataType == DbType.DateTime || this.DataType == DbType.Time || this.DataType == DbType.Date;
				}
			}

			/// <summary>
			/// Gets a value indicating whether this instance is string.
			/// </summary>
			/// <value><c>true</c> if this instance is string; otherwise, <c>false</c>.</value>
			// Token: 0x17000085 RID: 133
			// (get) Token: 0x0600022A RID: 554 RVA: 0x0000A79E File Offset: 0x0000899E
			public bool IsString
			{
				get
				{
					return this.DataType == DbType.AnsiString || this.DataType == DbType.AnsiStringFixedLength || this.DataType == DbType.String || this.DataType == DbType.StringFixedLength;
				}
			}

			/// <summary>
			/// Gets or sets the extended properties.
			/// </summary>
			/// <value>The extended properties.</value>
			// Token: 0x17000086 RID: 134
			// (get) Token: 0x0600022B RID: 555 RVA: 0x0000A7C8 File Offset: 0x000089C8
			// (set) Token: 0x0600022C RID: 556 RVA: 0x0000A7D0 File Offset: 0x000089D0
			public TableSchema.ExtendedPropertyCollection ExtendedProperties
			{
				get
				{
					return this.extendedProperties;
				}
				set
				{
					this.extendedProperties = value;
				}
			}

			/// <summary>
			/// Gets the type of the property.
			/// </summary>
			/// <returns></returns>
			// Token: 0x0600022D RID: 557 RVA: 0x0000A7DC File Offset: 0x000089DC
			public Type GetPropertyType()
			{
				string systemType = Utility.GetSystemType(this.dbType);
				return Type.GetType(systemType);
			}

			/// <summary>
			/// Transforms the name of the property.
			/// </summary>
			/// <param name="name">The name.</param>
			/// <param name="table">The table.</param>
			/// <param name="provider">The provider.</param>
			/// <returns></returns>
			// Token: 0x0600022E RID: 558 RVA: 0x0000A800 File Offset: 0x00008A00
			public static string TransformPropertyName(string name, string table, DataProvider provider)
			{
				if (string.IsNullOrEmpty(name))
				{
					return string.Empty;
				}
				string text = Utility.StripText(name, provider.StripColumnText);
				text = Utility.RegexTransform(text, provider);
				text = Utility.GetProperName(text, provider);
				text = (Utility.IsStringNumeric(text) ? ("_" + text) : text);
				text = Utility.StripNonAlphaNumeric(text);
				text = text.Trim();
				return Utility.KeyWordCheck(text, table, provider);
			}

			/// <summary>
			/// Applies the extended properties.
			/// </summary>
			// Token: 0x0600022F RID: 559 RVA: 0x0000A868 File Offset: 0x00008A68
			public void ApplyExtendedProperties()
			{
				TableSchema.ExtendedProperty extendedProperty = TableSchema.ExtendedProperty.GetExtendedProperty(this.ExtendedProperties, "SSX_COLUMN_PROPERTY_NAME");
				TableSchema.ExtendedProperty extendedProperty2 = TableSchema.ExtendedProperty.GetExtendedProperty(this.ExtendedProperties, "SSX_COLUMN_DISPLAY_NAME");
				if (extendedProperty != null)
				{
					this.propertyName = extendedProperty.PropertyValue;
				}
				if (extendedProperty2 != null)
				{
					this.displayName = extendedProperty2.PropertyValue;
				}
			}

			/// <summary>
			/// Returns a <see cref="T:System.String" /> that represents the current <see cref="T:System.Object" />.
			/// </summary>
			/// <returns>
			/// A <see cref="T:System.String" /> that represents the current <see cref="T:System.Object" />.
			/// </returns>
			// Token: 0x06000230 RID: 560 RVA: 0x0000A8B5 File Offset: 0x00008AB5
			public override string ToString()
			{
				return this.ColumnName;
			}

			// Token: 0x0400008C RID: 140
			private bool _altered;

			// Token: 0x0400008D RID: 141
			private string _auditMessage;

			// Token: 0x0400008E RID: 142
			private bool _deleted;

			// Token: 0x0400008F RID: 143
			private string argumentName;

			// Token: 0x04000090 RID: 144
			private bool autoIncrement;

			// Token: 0x04000091 RID: 145
			private string columnName;

			// Token: 0x04000092 RID: 146
			private DbType dbType;

			// Token: 0x04000093 RID: 147
			private string defaultSetting;

			// Token: 0x04000094 RID: 148
			private string displayName;

			// Token: 0x04000095 RID: 149
			private TableSchema.ExtendedPropertyCollection extendedProperties = new TableSchema.ExtendedPropertyCollection();

			// Token: 0x04000096 RID: 150
			private string foreignKeyTableName;

			// Token: 0x04000097 RID: 151
			private bool isForeignKey;

			// Token: 0x04000098 RID: 152
			private bool isNullable;

			// Token: 0x04000099 RID: 153
			private bool isPrimaryKey;

			// Token: 0x0400009A RID: 154
			private bool isReadOnly;

			// Token: 0x0400009B RID: 155
			private int maxLength;

			// Token: 0x0400009C RID: 156
			private int numberPrecision;

			// Token: 0x0400009D RID: 157
			private int numberScale;

			// Token: 0x0400009E RID: 158
			private string parameterName;

			// Token: 0x0400009F RID: 159
			private string propertyName;

			// Token: 0x040000A0 RID: 160
			private string schemaName;

			// Token: 0x040000A1 RID: 161
			private TableSchema.Table table;
		}

		/// <summary>
		/// Summary for the TableColumnCollection class
		/// </summary>
		// Token: 0x0200001D RID: 29
		[Serializable]
		public class TableColumnCollection : List<TableSchema.TableColumn>
		{
			/// <summary>
			/// Determines whether [contains] [the specified column name].
			/// </summary>
			/// <param name="columnName">Name of the column.</param>
			/// <returns>
			/// 	<c>true</c> if [contains] [the specified column name]; otherwise, <c>false</c>.
			/// </returns>
			// Token: 0x06000231 RID: 561 RVA: 0x0000A8C0 File Offset: 0x00008AC0
			public bool Contains(string columnName)
			{
				bool result = false;
				foreach (TableSchema.TableColumn tableColumn in this)
				{
					if (Utility.IsMatch(tableColumn.ColumnName, columnName))
					{
						result = true;
						break;
					}
				}
				return result;
			}

			/// <summary>
			/// Adds the specified TBL.
			/// </summary>
			/// <param name="tableSchema">The table schema.</param>
			/// <param name="name">The name.</param>
			/// <param name="dbType">Type of the db.</param>
			/// <param name="isNullable">if set to <c>true</c> [is nullable].</param>
			/// <param name="isPrimaryKey">if set to <c>true</c> [is primary key].</param>
			/// <param name="isForeignKey">if set to <c>true</c> [is foreign key].</param>
			// Token: 0x06000232 RID: 562 RVA: 0x0000A91C File Offset: 0x00008B1C
			public void Add(TableSchema.Table tableSchema, string name, DbType dbType, bool isNullable, bool isPrimaryKey, bool isForeignKey)
			{
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(tableSchema);
				tableColumn.IsPrimaryKey = isPrimaryKey;
				tableColumn.IsForeignKey = isForeignKey;
				tableColumn.IsNullable = isNullable;
				tableColumn.DataType = dbType;
				tableColumn.ColumnName = name;
				if (!this.Contains(name))
				{
					base.Add(tableColumn);
				}
			}

			/// <summary>
			/// Adds the specified TBL.
			/// </summary>
			/// <param name="tableSchema">The table schema.</param>
			/// <param name="name">The name.</param>
			/// <param name="dbType">Type of the db.</param>
			/// <param name="isNullable">if set to <c>true</c> [is nullable].</param>
			// Token: 0x06000233 RID: 563 RVA: 0x0000A966 File Offset: 0x00008B66
			public void Add(TableSchema.Table tableSchema, string name, DbType dbType, bool isNullable)
			{
				this.Add(tableSchema, name, dbType, isNullable, false, false);
			}

			/// <summary>
			/// Gets the column.
			/// </summary>
			/// <param name="columnName">Name of the column.</param>
			/// <returns></returns>
			// Token: 0x06000234 RID: 564 RVA: 0x0000A978 File Offset: 0x00008B78
			public TableSchema.TableColumn GetColumn(string columnName)
			{
				TableSchema.TableColumn result = null;
				foreach (TableSchema.TableColumn tableColumn in this)
				{
					if (Utility.IsMatch(tableColumn.ColumnName, columnName))
					{
						result = tableColumn;
						break;
					}
				}
				return result;
			}

			/// <summary>
			/// Gets the primary key.
			/// </summary>
			/// <returns></returns>
			// Token: 0x06000235 RID: 565 RVA: 0x0000A9D4 File Offset: 0x00008BD4
			public TableSchema.TableColumn GetPrimaryKey()
			{
				TableSchema.TableColumn result = null;
				foreach (TableSchema.TableColumn tableColumn in this)
				{
					if (tableColumn.IsPrimaryKey)
					{
						result = tableColumn;
						break;
					}
				}
				return result;
			}

			/// <summary>
			/// Gets the primary keys.
			/// </summary>
			/// <returns></returns>
			// Token: 0x06000236 RID: 566 RVA: 0x0000AA2C File Offset: 0x00008C2C
			public TableSchema.TableColumn[] GetPrimaryKeys()
			{
				List<TableSchema.TableColumn> list = new List<TableSchema.TableColumn>();
				foreach (TableSchema.TableColumn tableColumn in this)
				{
					if (tableColumn.IsPrimaryKey)
					{
						list.Add(tableColumn);
					}
				}
				return list.ToArray();
			}
		}

		/// <summary>
		/// This is an intermediary class that holds the current value of a table column
		/// for each object instance.
		/// </summary>
		// Token: 0x0200001E RID: 30
		[Serializable]
		public class TableColumnSetting
		{
			/// <summary>
			/// Initializes a new instance of the <see cref="T:SubSonic.TableSchema.TableColumnSetting" /> class.
			/// </summary>
			/// <param name="columnName">Name of the column.</param>
			/// <param name="currentValue">The current value.</param>
			// Token: 0x06000238 RID: 568 RVA: 0x0000AA98 File Offset: 0x00008C98
			public TableColumnSetting(string columnName, object currentValue)
			{
				this._columnName = columnName;
				this._currentValue = currentValue;
			}

			/// <summary>
			/// Gets the name of the column.
			/// </summary>
			/// <value>The name of the column.</value>
			// Token: 0x17000087 RID: 135
			// (get) Token: 0x06000239 RID: 569 RVA: 0x0000AAAE File Offset: 0x00008CAE
			public string ColumnName
			{
				get
				{
					return this._columnName;
				}
			}

			/// <summary>
			/// Gets or sets the current value.
			/// </summary>
			/// <value>The current value.</value>
			// Token: 0x17000088 RID: 136
			// (get) Token: 0x0600023A RID: 570 RVA: 0x0000AAB6 File Offset: 0x00008CB6
			// (set) Token: 0x0600023B RID: 571 RVA: 0x0000AABE File Offset: 0x00008CBE
			public object CurrentValue
			{
				get
				{
					return this._currentValue;
				}
				set
				{
					if (value == null && this._currentValue == null)
					{
						return;
					}
					if (value != null && value.Equals(this._currentValue))
					{
						return;
					}
					this._currentValue = value;
					this._isDirty = true;
				}
			}

			/// <summary>
			/// Gets or sets a value indicating whether this instance is dirty.
			/// </summary>
			/// <value><c>true</c> if this instance is dirty; otherwise, <c>false</c>.</value>
			// Token: 0x17000089 RID: 137
			// (get) Token: 0x0600023C RID: 572 RVA: 0x0000AAEC File Offset: 0x00008CEC
			// (set) Token: 0x0600023D RID: 573 RVA: 0x0000AAF4 File Offset: 0x00008CF4
			public bool IsDirty
			{
				get
				{
					return this._isDirty;
				}
				set
				{
					this._isDirty = value;
				}
			}

			// Token: 0x040000A2 RID: 162
			private readonly string _columnName;

			// Token: 0x040000A3 RID: 163
			private object _currentValue;

			// Token: 0x040000A4 RID: 164
			private bool _isDirty;
		}

		/// <summary>
		/// Summary for the TableColumnSettingCollection class
		/// </summary>
		// Token: 0x0200001F RID: 31
		[Serializable]
		public class TableColumnSettingCollection : KeyedCollection<string, TableSchema.TableColumnSetting>
		{
			/// <summary>
			/// Gets or sets a value indicating whether this instance is dirty.
			/// </summary>
			/// <value><c>true</c> if this instance is dirty; otherwise, <c>false</c>.</value>
			// Token: 0x1700008A RID: 138
			// (get) Token: 0x0600023E RID: 574 RVA: 0x0000AB00 File Offset: 0x00008D00
			public bool IsDirty
			{
				get
				{
					foreach (TableSchema.TableColumnSetting tableColumnSetting in this)
					{
						if (tableColumnSetting.IsDirty)
						{
							return true;
						}
					}
					return false;
				}
			}

			/// <summary>
			/// When implemented in a derived class, extracts the key from the specified element.
			/// </summary>
			/// <param name="item">The element from which to extract the key.</param>
			/// <returns>The key for the specified element.</returns>
			// Token: 0x0600023F RID: 575 RVA: 0x0000AB50 File Offset: 0x00008D50
			protected override string GetKeyForItem(TableSchema.TableColumnSetting item)
			{
				return item.ColumnName;
			}

			/// <summary>
			/// Gets the value.
			/// </summary>
			/// <param name="columnName">Name of the column.</param>
			/// <returns></returns>
			// Token: 0x06000240 RID: 576 RVA: 0x0000AB58 File Offset: 0x00008D58
			public object GetValue(string columnName)
			{
				return base[columnName.ToLower()].CurrentValue;
			}

			/// <summary>
			/// Gets the value.
			/// </summary>
			/// <typeparam name="T"></typeparam>
			/// <param name="columnName">Name of the column.</param>
			/// <returns></returns>
			// Token: 0x06000241 RID: 577 RVA: 0x0000AB6C File Offset: 0x00008D6C
			public T GetValue<T>(string columnName)
			{
				columnName = columnName.ToLowerInvariant();
				object currentValue;
				try
				{
					currentValue = base[columnName].CurrentValue;
				}
				catch
				{
					throw new ArgumentException("There's no column called '" + columnName + "' for this object", "columnName");
				}
				if (currentValue == null || currentValue == DBNull.Value)
				{
					return default(T);
				}
				Type type = typeof(T);
				if (type == typeof(object))
				{
					return (T)((object)currentValue);
				}
				if (TableSchema.TableColumnSettingCollection.IsNullable(type))
				{
					NullableConverter nullableConverter = new NullableConverter(type);
					type = nullableConverter.UnderlyingType;
				}
				Type type2 = currentValue.GetType();
				if (type2 == typeof(byte[]))
				{
					return (T)((object)Convert.ChangeType(currentValue, type2));
				}
				return (T)((object)Convert.ChangeType(currentValue, type));
			}

			/// <summary>
			/// Determines whether the specified obj type is nullable.
			/// </summary>
			/// <param name="objType">Type of the obj.</param>
			/// <returns>
			/// 	<c>true</c> if the specified obj type is nullable; otherwise, <c>false</c>.
			/// </returns>
			// Token: 0x06000242 RID: 578 RVA: 0x0000AC34 File Offset: 0x00008E34
			public static bool IsNullable(Type objType)
			{
				return objType.IsGenericType && objType.GetGenericTypeDefinition().Equals(typeof(Nullable<>));
			}

			/// <summary>
			/// Sets the value.
			/// </summary>
			/// <param name="columnName">Name of the column.</param>
			/// <param name="oVal">The o val.</param>
			// Token: 0x06000243 RID: 579 RVA: 0x0000AC55 File Offset: 0x00008E55
			public void SetValue(string columnName, object oVal)
			{
				columnName = columnName.ToLowerInvariant();
				if (!base.Contains(columnName))
				{
					base.Add(new TableSchema.TableColumnSetting(columnName, oVal));
					return;
				}
				base[columnName].CurrentValue = oVal;
			}
		}
	}
}
