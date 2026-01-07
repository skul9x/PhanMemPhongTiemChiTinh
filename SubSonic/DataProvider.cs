using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration.Provider;
using System.Data;
using System.Data.Common;
using System.Text;
using System.Web.Configuration;
using SubSonic.Utilities;

namespace SubSonic
{
	/// <summary>
	/// Summary for the DataProvider class
	/// </summary>
	// Token: 0x02000003 RID: 3
	public abstract class DataProvider : ProviderBase
	{
		/// <summary>
		/// Gets the type of the named provider.
		/// </summary>
		/// <value>The type of the named provider.</value>
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000018 RID: 24
		public abstract string NamedProviderType { get; }

		/// <summary>
		/// Gets or sets the table base class.
		/// </summary>
		/// <value>The table base class.</value>
		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000019 RID: 25 RVA: 0x000020D0 File Offset: 0x000002D0
		// (set) Token: 0x0600001A RID: 26 RVA: 0x000020D8 File Offset: 0x000002D8
		public string TableBaseClass
		{
			get
			{
				return this.tableBaseClass;
			}
			set
			{
				this.tableBaseClass = value;
			}
		}

		/// <summary>
		/// Gets or sets the view base class.
		/// </summary>
		/// <value>The view base class.</value>
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600001B RID: 27 RVA: 0x000020E1 File Offset: 0x000002E1
		// (set) Token: 0x0600001C RID: 28 RVA: 0x000020E9 File Offset: 0x000002E9
		public string ViewBaseClass
		{
			get
			{
				return this.viewBaseClass;
			}
			set
			{
				this.viewBaseClass = value;
			}
		}

		/// <summary>
		/// Gets or sets the stored procedure base class.
		/// </summary>
		/// <value>The stored procedure base class.</value>
		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600001D RID: 29 RVA: 0x000020F2 File Offset: 0x000002F2
		// (set) Token: 0x0600001E RID: 30 RVA: 0x000020FA File Offset: 0x000002FA
		public string StoredProcedureBaseClass
		{
			get
			{
				return this.spBaseClass;
			}
			set
			{
				this.spBaseClass = value;
			}
		}

		/// <summary>
		/// Gets or sets the view names.
		/// </summary>
		/// <value>The view names.</value>
		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600001F RID: 31 RVA: 0x00002103 File Offset: 0x00000303
		// (set) Token: 0x06000020 RID: 32 RVA: 0x0000210B File Offset: 0x0000030B
		protected string[] ViewNames
		{
			get
			{
				return this.viewNames;
			}
			set
			{
				this.viewNames = value;
			}
		}

		/// <summary>
		/// Gets or sets the table names.
		/// </summary>
		/// <value>The table names.</value>
		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000021 RID: 33 RVA: 0x00002114 File Offset: 0x00000314
		// (set) Token: 0x06000022 RID: 34 RVA: 0x0000211C File Offset: 0x0000031C
		protected string[] TableNames
		{
			get
			{
				return this.tableNames;
			}
			set
			{
				this.tableNames = value;
			}
		}

		/// <summary>
		/// Gets or sets the default connection string.
		/// </summary>
		/// <value>The default connection string.</value>
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000023 RID: 35 RVA: 0x00002128 File Offset: 0x00000328
		// (set) Token: 0x06000024 RID: 36 RVA: 0x00002190 File Offset: 0x00000390
		public string DefaultConnectionString
		{
			get
			{
				if (string.IsNullOrEmpty(this._defaultConnectionString) && !string.IsNullOrEmpty(this.connectionStringName))
				{
					try
					{
						this._defaultConnectionString = WebConfigurationManager.ConnectionStrings[this.connectionStringName].ConnectionString;
					}
					catch
					{
						this._defaultConnectionString = "NOT SET";
					}
				}
				return this._defaultConnectionString;
			}
			set
			{
				this._defaultConnectionString = value;
			}
		}

		/// <summary>
		/// Gets the database version.
		/// </summary>
		/// <value>The database version.</value>
		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000025 RID: 37 RVA: 0x00002199 File Offset: 0x00000399
		public string DatabaseVersion
		{
			get
			{
				if (string.IsNullOrEmpty(this._databaseVersion))
				{
					this._databaseVersion = this.GetDatabaseVersion(this.Name);
				}
				return this._databaseVersion;
			}
		}

		/// <summary>
		/// A comma-separated list of additional namespaces that will be included in the "using" section of generated classes
		/// </summary>
		/// <value>The list of namespaces, i.e. My.Namespace1,My.Namespace2</value>
		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000026 RID: 38 RVA: 0x000021C0 File Offset: 0x000003C0
		public string[] AdditionalNamespaces
		{
			get
			{
				string[] result = new string[0];
				if (!string.IsNullOrEmpty(this.additionalNamespaces))
				{
					result = this.additionalNamespaces.Split(new char[]
					{
						','
					}, StringSplitOptions.RemoveEmptyEntries);
				}
				return result;
			}
		}

		/// <summary>
		/// Gets or sets the default value to append to SubSonic generated objects when the default transformations
		/// would result in a keyword conflicts.
		/// </summary>
		/// <value>The string that will be appended</value>
		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000027 RID: 39 RVA: 0x000021FC File Offset: 0x000003FC
		// (set) Token: 0x06000028 RID: 40 RVA: 0x00002204 File Offset: 0x00000404
		public string AppendWith
		{
			get
			{
				return this.appendWith;
			}
			set
			{
				this.appendWith = value;
			}
		}

		/// <summary>
		/// Gets or sets the name of the connection string.
		/// </summary>
		/// <value>The name of the connection string.</value>
		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000029 RID: 41 RVA: 0x0000220D File Offset: 0x0000040D
		// (set) Token: 0x0600002A RID: 42 RVA: 0x00002215 File Offset: 0x00000415
		public string ConnectionStringName
		{
			get
			{
				return this.connectionStringName;
			}
			set
			{
				this.connectionStringName = value;
			}
		}

		/// <summary>
		/// Gets the exclude procedures.
		/// </summary>
		/// <value>The exclude procedures.</value>
		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600002B RID: 43 RVA: 0x00002220 File Offset: 0x00000420
		public string[] ExcludeProcedures
		{
			get
			{
				string[] result = new string[0];
				if (!string.IsNullOrEmpty(this.excludeProcedureList))
				{
					result = this.excludeProcedureList.Split(new char[]
					{
						','
					}, StringSplitOptions.RemoveEmptyEntries);
				}
				return result;
			}
		}

		/// <summary>
		/// Gets the exclude tables.
		/// </summary>
		/// <value>The exclude tables.</value>
		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600002C RID: 44 RVA: 0x0000225C File Offset: 0x0000045C
		public string[] ExcludeTables
		{
			get
			{
				string[] result = new string[0];
				if (!string.IsNullOrEmpty(this.excludeTableList))
				{
					result = this.excludeTableList.Split(new char[]
					{
						','
					}, StringSplitOptions.RemoveEmptyEntries);
				}
				return result;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether [extract class name from SP name].
		/// </summary>
		/// <value>
		/// 	<c>true</c> if [extract class name from SP name]; otherwise, <c>false</c>.
		/// </value>
		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600002D RID: 45 RVA: 0x00002298 File Offset: 0x00000498
		// (set) Token: 0x0600002E RID: 46 RVA: 0x000022A0 File Offset: 0x000004A0
		public bool ExtractClassNameFromSPName
		{
			get
			{
				return this.extractClassNameFromSPName;
			}
			set
			{
				this.extractClassNameFromSPName = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether [fix plural class names].
		/// </summary>
		/// <value>
		/// 	<c>true</c> if [fix plural class names]; otherwise, <c>false</c>.
		/// </value>
		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600002F RID: 47 RVA: 0x000022A9 File Offset: 0x000004A9
		// (set) Token: 0x06000030 RID: 48 RVA: 0x000022B1 File Offset: 0x000004B1
		public bool FixPluralClassNames
		{
			get
			{
				return this.fixPluralClassNames;
			}
			set
			{
				this.fixPluralClassNames = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether [fix database object casing].
		/// </summary>
		/// <value>
		/// 	<c>true</c> if [fix database object casing]; otherwise, <c>false</c>.
		/// </value>
		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000031 RID: 49 RVA: 0x000022BA File Offset: 0x000004BA
		// (set) Token: 0x06000032 RID: 50 RVA: 0x000022C2 File Offset: 0x000004C2
		public bool FixDatabaseObjectCasing
		{
			get
			{
				return this.fixDatabaseObjectCasing;
			}
			set
			{
				this.fixDatabaseObjectCasing = value;
			}
		}

		/// <summary>
		/// Gets or sets the generated namespace.
		/// </summary>
		/// <value>The generated namespace.</value>
		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000033 RID: 51 RVA: 0x000022CB File Offset: 0x000004CB
		// (set) Token: 0x06000034 RID: 52 RVA: 0x000022D3 File Offset: 0x000004D3
		public string GeneratedNamespace
		{
			get
			{
				return this.generatedNamespace;
			}
			set
			{
				this.generatedNamespace = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether [generate lazy loads].
		/// </summary>
		/// <value><c>true</c> if [generate lazy loads]; otherwise, <c>false</c>.</value>
		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000035 RID: 53 RVA: 0x000022DC File Offset: 0x000004DC
		// (set) Token: 0x06000036 RID: 54 RVA: 0x000022E4 File Offset: 0x000004E4
		public bool GenerateLazyLoads
		{
			get
			{
				return this.generateLazyLoads;
			}
			set
			{
				this.generateLazyLoads = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether [generate nullable properties].
		/// </summary>
		/// <value>
		/// 	<c>true</c> if [generate nullable properties]; otherwise, <c>false</c>.
		/// </value>
		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000037 RID: 55 RVA: 0x000022ED File Offset: 0x000004ED
		// (set) Token: 0x06000038 RID: 56 RVA: 0x000022F5 File Offset: 0x000004F5
		public bool GenerateNullableProperties
		{
			get
			{
				return this.generateNullableProperties;
			}
			set
			{
				this.generateNullableProperties = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether [generate ODS controllers].
		/// </summary>
		/// <value>
		/// 	<c>true</c> if [generate ODS controllers]; otherwise, <c>false</c>.
		/// </value>
		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000039 RID: 57 RVA: 0x000022FE File Offset: 0x000004FE
		// (set) Token: 0x0600003A RID: 58 RVA: 0x00002306 File Offset: 0x00000506
		public bool GenerateODSControllers
		{
			get
			{
				return this.generateODSControllers;
			}
			set
			{
				this.generateODSControllers = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether [generate related tables as properties].
		/// </summary>
		/// <value>
		/// 	<c>true</c> if [generate related tables as properties]; otherwise, <c>false</c>.
		/// </value>
		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600003B RID: 59 RVA: 0x0000230F File Offset: 0x0000050F
		// (set) Token: 0x0600003C RID: 60 RVA: 0x00002317 File Offset: 0x00000517
		public bool GenerateRelatedTablesAsProperties
		{
			get
			{
				return this.generateRelatedTablesAsProperties;
			}
			set
			{
				this.generateRelatedTablesAsProperties = value;
			}
		}

		/// <summary>
		/// Gets the include procedures.
		/// </summary>
		/// <value>The include procedures.</value>
		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600003D RID: 61 RVA: 0x00002320 File Offset: 0x00000520
		public string[] IncludeProcedures
		{
			get
			{
				string[] result = new string[0];
				if (!string.IsNullOrEmpty(this.includeProcedureList))
				{
					result = this.includeProcedureList.Split(new char[]
					{
						','
					}, StringSplitOptions.RemoveEmptyEntries);
				}
				return result;
			}
		}

		/// <summary>
		/// Gets the include tables.
		/// </summary>
		/// <value>The include tables.</value>
		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600003E RID: 62 RVA: 0x0000235C File Offset: 0x0000055C
		public string[] IncludeTables
		{
			get
			{
				string[] result = new string[0];
				if (!string.IsNullOrEmpty(this.includeTableList))
				{
					result = this.includeTableList.Split(new char[]
					{
						','
					}, StringSplitOptions.RemoveEmptyEntries);
				}
				return result;
			}
		}

		/// <summary>
		/// Gets or sets the many to many suffix.
		/// </summary>
		/// <value>The many to many suffix.</value>
		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600003F RID: 63 RVA: 0x00002398 File Offset: 0x00000598
		// (set) Token: 0x06000040 RID: 64 RVA: 0x000023A0 File Offset: 0x000005A0
		public string ManyToManySuffix
		{
			get
			{
				return this.manyToManySuffix;
			}
			set
			{
				this.manyToManySuffix = value;
			}
		}

		/// <summary>
		/// Gets or sets the regex dictionary replace.
		/// </summary>
		/// <value>The regex dictionary replace.</value>
		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000041 RID: 65 RVA: 0x000023A9 File Offset: 0x000005A9
		// (set) Token: 0x06000042 RID: 66 RVA: 0x000023B1 File Offset: 0x000005B1
		public string RegexDictionaryReplace
		{
			get
			{
				return this.regexDictionaryReplace;
			}
			set
			{
				this.regexDictionaryReplace = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether [regex ignore case].
		/// </summary>
		/// <value><c>true</c> if [regex ignore case]; otherwise, <c>false</c>.</value>
		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000043 RID: 67 RVA: 0x000023BA File Offset: 0x000005BA
		// (set) Token: 0x06000044 RID: 68 RVA: 0x000023C2 File Offset: 0x000005C2
		public bool RegexIgnoreCase
		{
			get
			{
				return this.regexIgnoreCase;
			}
			set
			{
				this.regexIgnoreCase = value;
			}
		}

		/// <summary>
		/// Gets or sets the regex match expression.
		/// </summary>
		/// <value>The regex match expression.</value>
		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000045 RID: 69 RVA: 0x000023CB File Offset: 0x000005CB
		// (set) Token: 0x06000046 RID: 70 RVA: 0x000023D3 File Offset: 0x000005D3
		public string RegexMatchExpression
		{
			get
			{
				return this.regexMatchExpression;
			}
			set
			{
				this.regexMatchExpression = value;
			}
		}

		/// <summary>
		/// Gets or sets the regex replace expression.
		/// </summary>
		/// <value>The regex replace expression.</value>
		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000047 RID: 71 RVA: 0x000023DC File Offset: 0x000005DC
		// (set) Token: 0x06000048 RID: 72 RVA: 0x000023E4 File Offset: 0x000005E4
		public string RegexReplaceExpression
		{
			get
			{
				return this.regexReplaceExpression;
			}
			set
			{
				this.regexReplaceExpression = value;
			}
		}

		/// <summary>
		/// Gets or sets the related table load prefix.
		/// </summary>
		/// <value>The related table load prefix.</value>
		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000049 RID: 73 RVA: 0x000023ED File Offset: 0x000005ED
		// (set) Token: 0x0600004A RID: 74 RVA: 0x000023F5 File Offset: 0x000005F5
		public string RelatedTableLoadPrefix
		{
			get
			{
				return this.relatedTableLoadPrefix;
			}
			set
			{
				this.relatedTableLoadPrefix = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether [remove underscores].
		/// </summary>
		/// <value><c>true</c> if [remove underscores]; otherwise, <c>false</c>.</value>
		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600004B RID: 75 RVA: 0x000023FE File Offset: 0x000005FE
		// (set) Token: 0x0600004C RID: 76 RVA: 0x00002406 File Offset: 0x00000606
		public bool RemoveUnderscores
		{
			get
			{
				return this.removeUnderscores;
			}
			set
			{
				this.removeUnderscores = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether [set property defaults from database].
		/// </summary>
		/// <value>
		/// 	<c>true</c> if [set property defaults from database]; otherwise, <c>false</c>.
		/// </value>
		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600004D RID: 77 RVA: 0x0000240F File Offset: 0x0000060F
		// (set) Token: 0x0600004E RID: 78 RVA: 0x00002417 File Offset: 0x00000617
		public bool SetPropertyDefaultsFromDatabase
		{
			get
			{
				return this.setPropertyDefaultsFromDatabase;
			}
			set
			{
				this.setPropertyDefaultsFromDatabase = value;
			}
		}

		/// <summary>
		/// Gets or sets the name of the SP class.
		/// </summary>
		/// <value>The name of the SP class.</value>
		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600004F RID: 79 RVA: 0x00002420 File Offset: 0x00000620
		// (set) Token: 0x06000050 RID: 80 RVA: 0x00002428 File Offset: 0x00000628
		public string SPClassName
		{
			get
			{
				return this.spClassName;
			}
			set
			{
				this.spClassName = value;
			}
		}

		/// <summary>
		/// Gets or sets the SP starts with.
		/// </summary>
		/// <value>The SP starts with.</value>
		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000051 RID: 81 RVA: 0x00002431 File Offset: 0x00000631
		// (set) Token: 0x06000052 RID: 82 RVA: 0x00002439 File Offset: 0x00000639
		public string SPStartsWith
		{
			get
			{
				return this.spStartsWith;
			}
			set
			{
				this.spStartsWith = value;
			}
		}

		/// <summary>
		/// Gets or sets the strip column text.
		/// </summary>
		/// <value>The strip column text.</value>
		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000053 RID: 83 RVA: 0x00002442 File Offset: 0x00000642
		// (set) Token: 0x06000054 RID: 84 RVA: 0x0000244A File Offset: 0x0000064A
		public string StripColumnText
		{
			get
			{
				return this.stripColumnText;
			}
			set
			{
				this.stripColumnText = value;
			}
		}

		/// <summary>
		/// Gets or sets the strip param text.
		/// </summary>
		/// <value>The strip param text.</value>
		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000055 RID: 85 RVA: 0x00002453 File Offset: 0x00000653
		// (set) Token: 0x06000056 RID: 86 RVA: 0x0000245B File Offset: 0x0000065B
		public string StripParamText
		{
			get
			{
				return this.stripParamText;
			}
			set
			{
				this.stripParamText = value;
			}
		}

		/// <summary>
		/// Gets or sets the strip SP text.
		/// </summary>
		/// <value>The strip SP text.</value>
		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000057 RID: 87 RVA: 0x00002464 File Offset: 0x00000664
		// (set) Token: 0x06000058 RID: 88 RVA: 0x0000246C File Offset: 0x0000066C
		public string StripSPText
		{
			get
			{
				return this.stripSPText;
			}
			set
			{
				this.stripSPText = value;
			}
		}

		/// <summary>
		/// Gets or sets the strip view text.
		/// </summary>
		/// <value>The strip view text.</value>
		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000059 RID: 89 RVA: 0x00002475 File Offset: 0x00000675
		// (set) Token: 0x0600005A RID: 90 RVA: 0x0000247D File Offset: 0x0000067D
		public string StripViewText
		{
			get
			{
				return this.stripViewText;
			}
			set
			{
				this.stripViewText = value;
			}
		}

		/// <summary>
		/// Gets or sets the strip table text.
		/// </summary>
		/// <value>The strip table text.</value>
		// Token: 0x17000026 RID: 38
		// (get) Token: 0x0600005B RID: 91 RVA: 0x00002486 File Offset: 0x00000686
		// (set) Token: 0x0600005C RID: 92 RVA: 0x0000248E File Offset: 0x0000068E
		public string StripTableText
		{
			get
			{
				return this.stripTableText;
			}
			set
			{
				this.stripTableText = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether [use extended properties].
		/// </summary>
		/// <value>
		/// 	<c>true</c> if [use extended properties]; otherwise, <c>false</c>.
		/// </value>
		// Token: 0x17000027 RID: 39
		// (get) Token: 0x0600005D RID: 93 RVA: 0x00002497 File Offset: 0x00000697
		// (set) Token: 0x0600005E RID: 94 RVA: 0x0000249F File Offset: 0x0000069F
		public bool UseExtendedProperties
		{
			get
			{
				return this.useExtendedProperties;
			}
			set
			{
				this.useExtendedProperties = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether [use S ps].
		/// </summary>
		/// <value><c>true</c> if [use S ps]; otherwise, <c>false</c>.</value>
		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600005F RID: 95 RVA: 0x000024A8 File Offset: 0x000006A8
		// (set) Token: 0x06000060 RID: 96 RVA: 0x000024B0 File Offset: 0x000006B0
		public bool UseSPs
		{
			get
			{
				return this.useSPs;
			}
			set
			{
				this.useSPs = value;
			}
		}

		/// <summary>
		/// Gets or sets the view starts with.
		/// </summary>
		/// <value>The view starts with.</value>
		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000061 RID: 97 RVA: 0x000024B9 File Offset: 0x000006B9
		// (set) Token: 0x06000062 RID: 98 RVA: 0x000024C1 File Offset: 0x000006C1
		public string ViewStartsWith
		{
			get
			{
				return this.viewStartsWith;
			}
			set
			{
				this.viewStartsWith = value;
			}
		}

		/// <summary>
		/// Sets the default connection string.
		/// </summary>
		/// <param name="defaultConnectionString">The default connection string.</param>
		// Token: 0x06000063 RID: 99 RVA: 0x000024CA File Offset: 0x000006CA
		public void SetDefaultConnectionString(string defaultConnectionString)
		{
			this._defaultConnectionString = defaultConnectionString;
		}

		/// <summary>
		/// Adds the schema.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <param name="schema">The schema.</param>
		// Token: 0x06000064 RID: 100 RVA: 0x000024D4 File Offset: 0x000006D4
		public void AddSchema(string tableName, TableSchema.Table schema)
		{
			if (!this.schemaCollection.ContainsKey(tableName))
			{
				lock (this._lockSchemaCollection)
				{
					if (!this.schemaCollection.ContainsKey(tableName))
					{
						this.schemaCollection.Add(tableName, schema);
					}
				}
			}
		}

		/// <summary>
		/// Gets or sets the current shared connection.
		/// </summary>
		/// <value>The current shared connection.</value>
		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000065 RID: 101 RVA: 0x00002530 File Offset: 0x00000730
		// (set) Token: 0x06000066 RID: 102 RVA: 0x00002537 File Offset: 0x00000737
		public DbConnection CurrentSharedConnection
		{
			get
			{
				return DataProvider.__sharedConnection;
			}
			protected set
			{
				if (value == null)
				{
					DataProvider.__sharedConnection.Dispose();
					DataProvider.__sharedConnection = null;
					return;
				}
				DataProvider.__sharedConnection = value;
				DataProvider.__sharedConnection.Disposed += DataProvider.__sharedConnection_Disposed;
			}
		}

		/// <summary>
		/// Gets a value indicating whether [current connection string is default].
		/// </summary>
		/// <value>
		/// 	<c>true</c> if [current connection string is default]; otherwise, <c>false</c>.
		/// </value>
		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000067 RID: 103 RVA: 0x00002569 File Offset: 0x00000769
		public bool CurrentConnectionStringIsDefault
		{
			get
			{
				return this.CurrentSharedConnection == null || !(this.CurrentSharedConnection.ConnectionString != this.DefaultConnectionString);
			}
		}

		/// <summary>
		/// Gets a value indicating whether [use regex replace].
		/// </summary>
		/// <value><c>true</c> if [use regex replace]; otherwise, <c>false</c>.</value>
		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000068 RID: 104 RVA: 0x0000258E File Offset: 0x0000078E
		public bool UseRegexReplace
		{
			get
			{
				return !string.IsNullOrEmpty(this.RegexMatchExpression) || !string.IsNullOrEmpty(this.RegexDictionaryReplace);
			}
		}

		/// <summary>
		/// Gets a value indicating whether [use UTC timestamps].
		/// </summary>
		/// <value><c>true</c> if [use UTC timestamps]; otherwise, <c>false</c>.</value>
		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000069 RID: 105 RVA: 0x000025AD File Offset: 0x000007AD
		// (set) Token: 0x0600006A RID: 106 RVA: 0x000025B5 File Offset: 0x000007B5
		public bool UseUtc
		{
			get
			{
				return this.useUtc;
			}
			set
			{
				this.useUtc = value;
			}
		}

		/// <summary>
		/// Gets a DateTime object that is set to the current date and time on this computer,
		/// expressed either as the Coordinated Universal Time (UTC) when <see cref="P:SubSonic.DataProvider.UseUtc" /> = true,
		/// or the local time when <see cref="P:SubSonic.DataProvider.UseUtc" /> = false.
		/// </summary>
		/// <value><c>DateTime.UtcNow</c> if <see cref="P:SubSonic.DataProvider.UseUtc" /> = true; otherwise, <c>DateTime.Now</c>.</value>
		// Token: 0x1700002E RID: 46
		// (get) Token: 0x0600006B RID: 107 RVA: 0x000025BE File Offset: 0x000007BE
		public DateTime Now
		{
			get
			{
				if (!this.UseUtc)
				{
					return DateTime.Now;
				}
				return DateTime.UtcNow;
			}
		}

		/// <summary>
		/// Gets the database version.
		/// </summary>
		/// <param name="providerName">Name of the provider.</param>
		/// <returns></returns>
		// Token: 0x0600006C RID: 108
		protected abstract string GetDatabaseVersion(string providerName);

		/// <summary>
		/// Makes the param.
		/// </summary>
		/// <param name="paramName">Name of the param.</param>
		/// <returns></returns>
		// Token: 0x0600006D RID: 109 RVA: 0x000025D3 File Offset: 0x000007D3
		public virtual string MakeParam(string paramName)
		{
			return Utility.PrefixParameter(paramName, this);
		}

		/// <summary>
		/// Returns a SQL Wildcard character
		/// </summary>
		/// <returns>System.String</returns>
		// Token: 0x0600006E RID: 110 RVA: 0x000025DC File Offset: 0x000007DC
		public virtual string GetWildCard()
		{
			return "%";
		}

		/// <summary>
		/// Gets the reader.
		/// </summary>
		/// <param name="cmd">The CMD.</param>
		/// <returns></returns>
		// Token: 0x0600006F RID: 111
		public abstract IDataReader GetReader(QueryCommand cmd);

		/// <summary>
		/// Gets the single record reader.
		/// </summary>
		/// <param name="cmd">The CMD.</param>
		/// <returns></returns>
		// Token: 0x06000070 RID: 112
		public abstract IDataReader GetSingleRecordReader(QueryCommand cmd);

		/// <summary>
		/// Gets the data set.
		/// </summary>
		/// <param name="cmd">The CMD.</param>
		/// <returns></returns>
		// Token: 0x06000071 RID: 113 RVA: 0x000025E3 File Offset: 0x000007E3
		public virtual DataSet GetDataSet(QueryCommand cmd)
		{
			return this.GetDataSet<DataSet>(cmd);
		}

		/// <summary>
		/// Gets the data set.
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x06000072 RID: 114
		public abstract T GetDataSet<T>(QueryCommand qry) where T : DataSet, new();

		/// <summary>
		/// Executes the scalar.
		/// </summary>
		/// <param name="cmd">The CMD.</param>
		/// <returns></returns>
		// Token: 0x06000073 RID: 115
		public abstract object ExecuteScalar(QueryCommand cmd);

		/// <summary>
		/// Executes the query.
		/// </summary>
		/// <param name="cmd">The CMD.</param>
		/// <returns></returns>
		// Token: 0x06000074 RID: 116
		public abstract int ExecuteQuery(QueryCommand cmd);

		/// <summary>
		/// Gets the table schema.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <param name="tableType">Type of the table.</param>
		/// <returns></returns>
		// Token: 0x06000075 RID: 117
		public abstract TableSchema.Table GetTableSchema(string tableName, TableType tableType);

		/// <summary>
		/// Gets the SP list.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000076 RID: 118
		public abstract string[] GetSPList();

		/// <summary>
		/// Gets the table name list.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000077 RID: 119
		public abstract string[] GetTableNameList();

		/// <summary>
		/// Gets the view name list.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000078 RID: 120
		public abstract string[] GetViewNameList();

		/// <summary>
		/// Gets the SP params.
		/// </summary>
		/// <param name="spName">Name of the sp.</param>
		/// <returns></returns>
		// Token: 0x06000079 RID: 121
		public abstract IDataReader GetSPParams(string spName);

		/// <summary>
		/// Gets the foreign key tables.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <returns></returns>
		// Token: 0x0600007A RID: 122
		public abstract string[] GetForeignKeyTables(string tableName);

		/// <summary>
		/// Gets the table name by primary key.
		/// </summary>
		/// <param name="pkName">Name of the pk.</param>
		/// <param name="providerName">Name of the provider.</param>
		/// <returns></returns>
		// Token: 0x0600007B RID: 123
		public abstract string GetTableNameByPrimaryKey(string pkName, string providerName);

		/// <summary>
		/// Gets the primary key table names.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <returns></returns>
		// Token: 0x0600007C RID: 124
		public abstract ArrayList GetPrimaryKeyTableNames(string tableName);

		/// <summary>
		/// Gets the primary key tables.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <returns></returns>
		// Token: 0x0600007D RID: 125
		public abstract TableSchema.Table[] GetPrimaryKeyTables(string tableName);

		/// <summary>
		/// Gets the name of the foreign key table.
		/// </summary>
		/// <param name="fkColumnName">Name of the fk column.</param>
		/// <returns></returns>
		// Token: 0x0600007E RID: 126
		public abstract string GetForeignKeyTableName(string fkColumnName);

		/// <summary>
		/// Gets the name of the foreign key table.
		/// </summary>
		/// <param name="fkColumnName">Name of the fk column.</param>
		/// <param name="tableName">Name of the table.</param>
		/// <returns></returns>
		// Token: 0x0600007F RID: 127
		public abstract string GetForeignKeyTableName(string fkColumnName, string tableName);

		/// <summary>
		/// Gets the foreign key table.
		/// </summary>
		/// <param name="fkColumn">The fk column.</param>
		/// <param name="table">The table.</param>
		/// <returns></returns>
		// Token: 0x06000080 RID: 128 RVA: 0x000025EC File Offset: 0x000007EC
		public TableSchema.Table GetForeignKeyTable(TableSchema.TableColumn fkColumn, TableSchema.Table table)
		{
			string foreignKeyTableName = this.GetForeignKeyTableName(fkColumn.ColumnName, table.Name);
			if (!string.IsNullOrEmpty(foreignKeyTableName))
			{
				return DataService.GetSchema(foreignKeyTableName, this.Name, table.TableType);
			}
			return null;
		}

		/// <summary>
		/// Gets the type of the db.
		/// </summary>
		/// <param name="dataType">Type of the data.</param>
		/// <returns></returns>
		// Token: 0x06000081 RID: 129
		public abstract DbType GetDbType(string dataType);

		/// <summary>
		/// Gets the command.
		/// </summary>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x06000082 RID: 130
		public abstract IDbCommand GetCommand(QueryCommand qry);

		/// <summary>
		/// Gets the db command.
		/// </summary>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x06000083 RID: 131 RVA: 0x00002628 File Offset: 0x00000828
		public virtual DbCommand GetDbCommand(QueryCommand qry)
		{
			AutomaticConnectionScope automaticConnectionScope = new AutomaticConnectionScope(this);
			DbCommand dbCommand = automaticConnectionScope.Connection.CreateCommand();
			dbCommand.CommandText = qry.CommandSql;
			dbCommand.CommandType = qry.CommandType;
			foreach (QueryParameter queryParameter in qry.Parameters)
			{
				DbParameter dbParameter = dbCommand.CreateParameter();
				dbParameter.Direction = queryParameter.Mode;
				dbParameter.ParameterName = queryParameter.ParameterName;
				dbParameter.Value = queryParameter.ParameterValue;
				dbParameter.Size = queryParameter.Size;
				dbParameter.DbType = queryParameter.DataType;
				dbCommand.Parameters.Add(dbParameter);
			}
			return dbCommand;
		}

		/// <summary>
		/// Creates the connection.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000084 RID: 132
		public abstract DbConnection CreateConnection();

		/// <summary>
		/// Creates the connection.
		/// </summary>
		/// <param name="connectionString">The connection string.</param>
		/// <returns></returns>
		// Token: 0x06000085 RID: 133
		public abstract DbConnection CreateConnection(string connectionString);

		/// <summary>
		/// Handles the Disposed event of the __sharedConnection control.
		/// </summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">The <see cref="T:System.EventArgs" /> instance containing the event data.</param>
		// Token: 0x06000086 RID: 134 RVA: 0x000026F4 File Offset: 0x000008F4
		private static void __sharedConnection_Disposed(object sender, EventArgs e)
		{
			DataProvider.__sharedConnection = null;
		}

		/// <summary>
		/// Initializes the shared connection.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000087 RID: 135 RVA: 0x000026FC File Offset: 0x000008FC
		internal DbConnection InitializeSharedConnection()
		{
			if (this.CurrentSharedConnection == null)
			{
				this.CurrentSharedConnection = this.CreateConnection();
			}
			return this.CurrentSharedConnection;
		}

		/// <summary>
		/// Initializes the shared connection.
		/// </summary>
		/// <param name="sharedConnectionString">The shared connection string.</param>
		/// <returns></returns>
		// Token: 0x06000088 RID: 136 RVA: 0x00002718 File Offset: 0x00000918
		internal DbConnection InitializeSharedConnection(string sharedConnectionString)
		{
			if (this.CurrentSharedConnection == null)
			{
				this.CurrentSharedConnection = this.CreateConnection(sharedConnectionString);
			}
			return this.CurrentSharedConnection;
		}

		/// <summary>
		/// Resets the shared connection.
		/// </summary>
		// Token: 0x06000089 RID: 137 RVA: 0x00002735 File Offset: 0x00000935
		internal void ResetSharedConnection()
		{
			this.CurrentSharedConnection = null;
		}

		/// <summary>
		/// Gets the record count.
		/// </summary>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x0600008A RID: 138 RVA: 0x00002740 File Offset: 0x00000940
		public virtual int GetRecordCount(Query qry)
		{
			string str = "SELECT " + "COUNT(1) FROM ";
			if (qry.IsDistinct && !string.IsNullOrEmpty(qry.SelectList))
			{
				string[] array = qry.SelectList.Split(new char[]
				{
					','
				});
				str = "SELECT " + "COUNT(DISTINCT " + array[0] + ") FROM ";
			}
			QueryCommand queryCommand = DataProvider.BuildSelectCommand(str + qry.Schema.QualifiedName + DataProvider.BuildWhere(qry), qry);
			queryCommand.CommandType = CommandType.Text;
			object obj = this.ExecuteScalar(queryCommand);
			int result = -1;
			if (obj != null)
			{
				string s = obj.ToString();
				int.TryParse(s, out result);
			}
			return result;
		}

		/// <summary>
		/// Builds the select command.
		/// </summary>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x0600008B RID: 139 RVA: 0x000027F0 File Offset: 0x000009F0
		public QueryCommand BuildSelectCommand(Query qry)
		{
			string sql = this.GetSql(qry);
			return DataProvider.BuildSelectCommand(sql, qry);
		}

		/// <summary>
		/// Adds the where parameters.
		/// </summary>
		/// <param name="cmd">The CMD.</param>
		/// <param name="qry">The qry.</param>
		// Token: 0x0600008C RID: 140 RVA: 0x0000280C File Offset: 0x00000A0C
		public static void AddWhereParameters(QueryCommand cmd, Query qry)
		{
			foreach (Where where in qry.wheres)
			{
				if (where.ParameterValue != null && where.ParameterValue != DBNull.Value)
				{
					cmd.AddParameter(where.ParameterName, where.ParameterValue, where.DbType);
				}
			}
			foreach (BetweenAnd betweenAnd in qry.betweens)
			{
				cmd.AddParameter(betweenAnd.StartParameterName, betweenAnd.StartDate, DbType.DateTime);
				cmd.AddParameter(betweenAnd.EndParameterName, betweenAnd.EndDate, DbType.DateTime);
			}
			if (qry.inList != null && qry.inList.Length > 0)
			{
				int num = 1;
				foreach (object parameterValue in qry.inList)
				{
					cmd.AddParameter("in" + num, parameterValue, DbType.AnsiString);
					num++;
				}
			}
			if (qry.notInList != null && qry.notInList.Length > 0)
			{
				int num2 = 1;
				foreach (object parameterValue2 in qry.notInList)
				{
					cmd.AddParameter("notIn" + num2, parameterValue2, DbType.AnsiString);
					num2++;
				}
			}
		}

		/// <summary>
		/// Builds the select command.
		/// </summary>
		/// <param name="sql">The SQL.</param>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x0600008D RID: 141 RVA: 0x0000299C File Offset: 0x00000B9C
		public static QueryCommand BuildSelectCommand(string sql, Query qry)
		{
			QueryCommand queryCommand = new QueryCommand(sql, qry.ProviderName);
			DataProvider.AddWhereParameters(queryCommand, qry);
			return queryCommand;
		}

		/// <summary>
		/// Gets the update SQL.
		/// </summary>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x0600008E RID: 142 RVA: 0x000029BE File Offset: 0x00000BBE
		public string GetUpdateSql(Query qry)
		{
			return this.GetUpdateSql(qry, qry.Schema.Columns);
		}

		/// <summary>
		/// Gets the update SQL.
		/// </summary>
		/// <param name="query">The query.</param>
		/// <param name="dirtyColumns">The dirty columns.</param>
		/// <returns></returns>
		// Token: 0x0600008F RID: 143 RVA: 0x000029D4 File Offset: 0x00000BD4
		public string GetUpdateSql(Query query, TableSchema.TableColumnCollection dirtyColumns)
		{
			TableSchema.Table schema = query.Schema;
			StringBuilder stringBuilder = new StringBuilder("UPDATE ");
			stringBuilder.Append(schema.QualifiedName);
			stringBuilder.Append(" SET ");
			StringBuilder stringBuilder2 = new StringBuilder();
			bool flag = false;
			bool flag2 = false;
			bool flag3 = true;
			foreach (TableSchema.TableColumn tableColumn in dirtyColumns)
			{
				string columnName = tableColumn.ColumnName;
				if (Utility.IsWritableColumn(tableColumn))
				{
					if (!flag3)
					{
						stringBuilder2.Append(", ");
					}
					flag3 = false;
					if (tableColumn.IsReservedColumn && Utility.IsAuditField(tableColumn.ColumnName))
					{
						if (Utility.IsMatch(tableColumn.ColumnName, "ModifiedOn"))
						{
							flag2 = true;
						}
						else if (Utility.IsMatch(tableColumn.ColumnName, "ModifiedBy"))
						{
							flag = true;
						}
					}
					stringBuilder2.Append(Utility.MakeParameterAssignment(columnName, columnName, query.Provider));
				}
			}
			if (schema.Columns.Contains("ModifiedOn") && !flag2)
			{
				if (!flag3)
				{
					stringBuilder2.Append(", ");
				}
				stringBuilder2.Append(Utility.MakeParameterAssignment("ModifiedOn", "ModifiedOn", query.Provider));
				flag3 = false;
			}
			if (schema.Columns.Contains("ModifiedBy") && !flag)
			{
				stringBuilder2.Append(flag3 ? string.Empty : ", ");
				stringBuilder2.Append(Utility.MakeParameterAssignment("ModifiedBy", "ModifiedBy", query.Provider));
			}
			stringBuilder.Append(stringBuilder2);
			if (query.wheres.Count == 0)
			{
				TableSchema.TableColumn[] primaryKeys = schema.PrimaryKeys;
				stringBuilder.Append(" WHERE ");
				for (int i = 0; i < primaryKeys.Length; i++)
				{
					stringBuilder.Append(Utility.MakeParameterAssignment(primaryKeys[i].ColumnName, primaryKeys[i].ColumnName, query.Provider));
					if (i + 1 != primaryKeys.Length)
					{
						stringBuilder.Append(" AND ");
					}
				}
				return this.AdjustUpdateSql(query, schema, stringBuilder.ToString());
			}
			return stringBuilder.Append(DataProvider.BuildWhere(query)).ToString();
		}

		/// <summary>
		/// Adjusts the update SQL.
		/// </summary>
		/// <param name="qry">The qry.</param>
		/// <param name="table">The table.</param>
		/// <param name="updateSql">The update SQL.</param>
		/// <returns></returns>
		// Token: 0x06000090 RID: 144 RVA: 0x00002C00 File Offset: 0x00000E00
		protected virtual string AdjustUpdateSql(Query qry, TableSchema.Table table, string updateSql)
		{
			return string.Concat(new string[]
			{
				updateSql,
				"; ",
				"SELECT ",
				table.PrimaryKey.ParameterName,
				" AS ",
				"id"
			});
		}

		/// <summary>
		/// Builds the update command.
		/// </summary>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x06000091 RID: 145 RVA: 0x00002C4C File Offset: 0x00000E4C
		public QueryCommand BuildUpdateCommand(Query qry)
		{
			TableSchema.Table schema = qry.Schema;
			if (qry.UpdateSettings == null)
			{
				throw new InvalidOperationException("No update settings have been set. Use Query.AddUpdateSetting to add some in");
			}
			StringBuilder stringBuilder = new StringBuilder("UPDATE ");
			stringBuilder.Append(qry.Provider.DelimitDbName(schema.Name));
			QueryCommand queryCommand = new QueryCommand(stringBuilder.ToString(), qry.ProviderName);
			IDictionaryEnumerator enumerator = qry.UpdateSettings.GetEnumerator();
			string value = " SET ";
			bool flag = true;
			while (enumerator.MoveNext())
			{
				TableSchema.TableColumn column = schema.GetColumn(enumerator.Key.ToString());
				if (column == null)
				{
					throw new Exception(string.Concat(new object[]
					{
						"There is no column in ",
						schema.Name,
						" called ",
						enumerator.Key
					}));
				}
				if (!flag)
				{
					stringBuilder.Append(",");
				}
				else
				{
					flag = false;
					stringBuilder.Append(value);
					value = string.Empty;
				}
				stringBuilder.Append(Utility.MakeParameterAssignment(enumerator.Key.ToString(), enumerator.Key.ToString(), qry.Provider));
				queryCommand.AddParameter(enumerator.Key.ToString(), enumerator.Value, column.DataType);
			}
			stringBuilder.Append(DataProvider.BuildWhere(qry));
			DataProvider.AddWhereParameters(queryCommand, qry);
			queryCommand.CommandSql = stringBuilder.ToString();
			return queryCommand;
		}

		/// <summary>
		/// Builds the delete command.
		/// </summary>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x06000092 RID: 146 RVA: 0x00002DB0 File Offset: 0x00000FB0
		public QueryCommand BuildDeleteCommand(Query qry)
		{
			StringBuilder stringBuilder = new StringBuilder("DELETE FROM ");
			stringBuilder.Append(qry.Schema.QualifiedName);
			QueryCommand queryCommand = new QueryCommand(stringBuilder.ToString(), qry.ProviderName);
			if (qry.UpdateSettings != null)
			{
				IDictionaryEnumerator enumerator = qry.UpdateSettings.GetEnumerator();
				while (enumerator.MoveNext())
				{
					string text = enumerator.Key.ToString();
					TableSchema.TableColumn column = qry.Schema.GetColumn(text);
					if (column != null)
					{
						queryCommand.AddParameter(text, enumerator.Value, column.DataType);
					}
				}
			}
			stringBuilder.Append(DataProvider.BuildWhere(qry));
			DataProvider.AddWhereParameters(queryCommand, qry);
			queryCommand.CommandSql = stringBuilder.ToString();
			return queryCommand;
		}

		/// <summary>
		/// Gets the delete SQL.
		/// </summary>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x06000093 RID: 147 RVA: 0x00002E60 File Offset: 0x00001060
		public static string GetDeleteSql(Query qry)
		{
			TableSchema.Table schema = qry.Schema;
			StringBuilder stringBuilder = new StringBuilder("DELETE FROM ");
			stringBuilder.Append(schema.QualifiedName);
			if (qry.wheres.Count == 0)
			{
				TableSchema.TableColumn[] primaryKeys = schema.PrimaryKeys;
				for (int i = 0; i < primaryKeys.Length; i++)
				{
					stringBuilder.Append(" WHERE ");
					stringBuilder.Append(Utility.MakeParameterAssignment(primaryKeys[i].ColumnName, primaryKeys[i].ColumnName, qry.Provider));
					if (i + 1 != primaryKeys.Length)
					{
						stringBuilder.Append(" AND ");
					}
				}
			}
			else
			{
				stringBuilder.Append(DataProvider.BuildWhere(qry));
			}
			return stringBuilder.ToString();
		}

		/// <summary>
		/// Builds the where.
		/// </summary>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x06000094 RID: 148 RVA: 0x00002F08 File Offset: 0x00001108
		public static string BuildWhere(Query qry)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string value = " WHERE ";
			bool flag = true;
			List<Where> list = new List<Where>();
			foreach (Where where in qry.wheres)
			{
				if (where.Comparison != Comparison.In && where.Comparison != Comparison.NotIn)
				{
					value = (flag ? " WHERE " : (" " + Enum.GetName(typeof(Where.WhereCondition), where.Condition) + " "));
					stringBuilder.Append(value);
					if (!string.IsNullOrEmpty(qry.Schema.SchemaName))
					{
						stringBuilder.AppendFormat("{0}.", qry.Provider.DelimitDbName(qry.Schema.SchemaName));
					}
					stringBuilder.Append(Utility.QualifyColumnName(where.TableName, where.ColumnName, qry.Provider));
					stringBuilder.Append(Where.GetComparisonOperator(where.Comparison));
					if (where.ParameterValue != DBNull.Value && where.ParameterValue != null)
					{
						stringBuilder.Append(Utility.PrefixParameter(where.ParameterName, qry.Provider));
					}
					else
					{
						stringBuilder.Append(" NULL");
					}
					flag = false;
				}
				else
				{
					if (where.Comparison == Comparison.In)
					{
						qry.inColumn = where.ColumnName;
					}
					else
					{
						qry.notInColumn = where.ColumnName;
					}
					IEnumerable enumerable = where.ParameterValue as IEnumerable;
					object[] array;
					if (enumerable == null)
					{
						array = new object[]
						{
							where.ParameterValue
						};
					}
					else
					{
						List<object> list2 = new List<object>();
						foreach (object item in enumerable)
						{
							list2.Add(item);
						}
						array = list2.ToArray();
					}
					if (where.Comparison == Comparison.In)
					{
						qry.inList = array;
						qry.inColumn = where.ColumnName;
					}
					else
					{
						qry.notInList = array;
						qry.notInColumn = where.ColumnName;
					}
					list.Add(where);
				}
			}
			foreach (Where item2 in list)
			{
				qry.wheres.Remove(item2);
			}
			foreach (BetweenAnd betweenAnd in qry.betweens)
			{
				if (qry.wheres.Count == 0 && flag)
				{
					value = " WHERE ";
				}
				else
				{
					value = (flag ? " WHERE " : (" " + Enum.GetName(typeof(Where.WhereCondition), betweenAnd.Condition) + " "));
				}
				stringBuilder.Append(value);
				stringBuilder.Append(Utility.QualifyColumnName(betweenAnd.TableName, betweenAnd.ColumnName, qry.Provider));
				stringBuilder.Append(" BETWEEN ");
				stringBuilder.Append(Utility.PrefixParameter(betweenAnd.StartParameterName, qry.Provider));
				stringBuilder.Append(" AND ");
				stringBuilder.Append(Utility.PrefixParameter(betweenAnd.EndParameterName, qry.Provider));
				flag = false;
			}
			for (int i = qry.wheres.Count - 1; i >= 0; i--)
			{
				if (qry.wheres[i].ParameterValue == DBNull.Value)
				{
					qry.wheres.RemoveAt(i);
				}
			}
			if (qry.inList != null && qry.inList.Length > 0)
			{
				if (flag)
				{
					stringBuilder.Append(value);
				}
				else
				{
					stringBuilder.Append(" AND ");
				}
				stringBuilder.Append(qry.Provider.DelimitDbName(qry.inColumn));
				stringBuilder.Append(" IN ");
				stringBuilder.Append("(");
				bool flag2 = true;
				for (int j = 1; j <= qry.inList.Length; j++)
				{
					if (!flag2)
					{
						stringBuilder.Append(", ");
					}
					flag2 = false;
					stringBuilder.Append(Utility.PrefixParameter("in" + j, qry.Provider));
				}
				stringBuilder.Append(")");
			}
			if (qry.notInList != null && qry.notInList.Length > 0)
			{
				if (flag)
				{
					stringBuilder.Append(value);
				}
				else
				{
					stringBuilder.Append(" AND ");
				}
				stringBuilder.Append(qry.Provider.DelimitDbName(qry.notInColumn));
				stringBuilder.Append(" NOT IN ");
				stringBuilder.Append("(");
				bool flag3 = true;
				for (int k = 1; k <= qry.notInList.Length; k++)
				{
					if (!flag3)
					{
						stringBuilder.Append(", ");
					}
					flag3 = false;
					stringBuilder.Append(Utility.PrefixParameter("notIn" + k, qry.Provider));
				}
				stringBuilder.Append(")");
			}
			if (!string.IsNullOrEmpty(qry.LogicalDeleteColumn))
			{
				string value2 = (qry.wheres.Count > 0 || qry.betweens.Count > 0) ? " AND " : " WHERE ";
				stringBuilder.Append(value2);
				stringBuilder.Append("(");
				stringBuilder.Append(qry.LogicalDeleteColumn);
				stringBuilder.Append(" IS NULL OR ");
				stringBuilder.Append(qry.LogicalDeleteColumn);
				stringBuilder.Append(" = 0)");
			}
			return stringBuilder.ToString();
		}

		/// <summary>
		/// Sets the parameter.
		/// </summary>
		/// <param name="dataReader">The data reader.</param>
		/// <param name="parameter">The parameter.</param>
		// Token: 0x06000095 RID: 149
		public abstract void SetParameter(IDataReader dataReader, StoredProcedure.Parameter parameter);

		/// <summary>
		/// Gets the parameter prefix.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000096 RID: 150
		public abstract string GetParameterPrefix();

		/// <summary>
		/// Delimits the name of the db.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <returns></returns>
		// Token: 0x06000097 RID: 151 RVA: 0x000034E8 File Offset: 0x000016E8
		public virtual string DelimitDbName(string columnName)
		{
			return columnName;
		}

		/// <summary>
		/// Executes the transaction.
		/// </summary>
		/// <param name="commands">The commands.</param>
		// Token: 0x06000098 RID: 152
		public abstract void ExecuteTransaction(QueryCommandCollection commands);

		/// <summary>
		/// Gets the SQL.
		/// </summary>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x06000099 RID: 153 RVA: 0x000034EC File Offset: 0x000016EC
		public string GetSql(Query qry)
		{
			string result = string.Empty;
			switch (qry.QueryType)
			{
			case QueryType.Select:
				result = this.GetSelectSql(qry);
				break;
			case QueryType.Update:
				result = this.GetUpdateSql(qry);
				break;
			case QueryType.Insert:
				result = this.GetInsertSql(qry);
				break;
			case QueryType.Delete:
				result = DataProvider.GetDeleteSql(qry);
				break;
			}
			return result;
		}

		/// <summary>
		/// Gets the insert SQL.
		/// </summary>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x0600009A RID: 154
		public abstract string GetInsertSql(Query qry);

		/// <summary>
		/// Gets the select SQL.
		/// </summary>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x0600009B RID: 155
		public abstract string GetSelectSql(Query qry);

		/// <summary>
		/// Builds the command.
		/// </summary>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x0600009C RID: 156 RVA: 0x00003544 File Offset: 0x00001744
		public QueryCommand BuildCommand(Query qry)
		{
			QueryCommand result;
			switch (qry.QueryType)
			{
			case QueryType.Select:
				result = this.BuildSelectCommand(qry);
				break;
			case QueryType.Update:
				result = this.BuildUpdateCommand(qry);
				break;
			case QueryType.Insert:
				result = null;
				break;
			case QueryType.Delete:
				result = this.BuildDeleteCommand(qry);
				break;
			default:
				result = null;
				break;
			}
			return result;
		}

		/// <summary>
		/// Scripts the data.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <returns></returns>
		// Token: 0x0600009D RID: 157 RVA: 0x00003595 File Offset: 0x00001795
		public string ScriptData(string tableName)
		{
			return this.ScriptData(tableName, DataService.Provider.Name);
		}

		/// <summary>
		/// Scripts the data.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <param name="providerName">Name of the provider.</param>
		/// <returns></returns>
		// Token: 0x0600009E RID: 158
		public abstract string ScriptData(string tableName, string providerName);

		/// <summary>
		/// Initializes the provider.
		/// </summary>
		/// <param name="name">The friendly name of the provider.</param>
		/// <param name="config">A collection of the name/value pairs representing the provider-specific attributes specified in the configuration for this provider.</param>
		/// <exception cref="T:System.ArgumentNullException">The name of the provider is null.</exception>
		/// <exception cref="T:System.ArgumentException">The name of the provider has a length of zero.</exception>
		/// <exception cref="T:System.InvalidOperationException">An attempt is made to call <see cref="M:System.Configuration.Provider.ProviderBase.Initialize(System.String,System.Collections.Specialized.NameValueCollection)" /> on a provider after the provider has already been initialized.</exception>
		// Token: 0x0600009F RID: 159 RVA: 0x000035A8 File Offset: 0x000017A8
		public override void Initialize(string name, NameValueCollection config)
		{
			base.Initialize(name, config);
			this.connectionStringName = config["connectionStringName"];
			this.additionalNamespaces = Utility.StripWhitespace(this.additionalNamespaces);
			this.excludeProcedureList = Utility.StripWhitespace(this.excludeProcedureList);
			this.excludeTableList = Utility.StripWhitespace(this.excludeTableList);
			this.includeProcedureList = Utility.StripWhitespace(this.includeProcedureList);
			this.includeTableList = Utility.StripWhitespace(this.includeTableList);
			DataProvider.ApplyConfig(config, ref this.appendWith, "appendWith");
			DataProvider.ApplyConfig(config, ref this.additionalNamespaces, "additionalNamespaces");
			DataProvider.ApplyConfig(config, ref this.connectionStringName, "connectionStringName");
			DataProvider.ApplyConfig(config, ref this.excludeProcedureList, "excludeProcedureList");
			DataProvider.ApplyConfig(config, ref this.excludeTableList, "excludeTableList");
			DataProvider.ApplyConfig(config, ref this.extractClassNameFromSPName, "extractClassNameFromSPName");
			DataProvider.ApplyConfig(config, ref this.fixDatabaseObjectCasing, "fixDatabaseObjectCasing");
			DataProvider.ApplyConfig(config, ref this.fixPluralClassNames, "fixPluralClassNames");
			DataProvider.ApplyConfig(config, ref this.generateLazyLoads, "generateLazyLoads");
			DataProvider.ApplyConfig(config, ref this.generateNullableProperties, "generateNullableProperties");
			DataProvider.ApplyConfig(config, ref this.generateODSControllers, "generateODSControllers");
			DataProvider.ApplyConfig(config, ref this.generateRelatedTablesAsProperties, "generateRelatedTablesAsProperties");
			DataProvider.ApplyConfig(config, ref this.generatedNamespace, "generatedNamespace");
			DataProvider.ApplyConfig(config, ref this.includeProcedureList, "includeProcedureList");
			DataProvider.ApplyConfig(config, ref this.includeTableList, "includeTableList");
			DataProvider.ApplyConfig(config, ref this.manyToManySuffix, "manyToManySuffix");
			DataProvider.ApplyConfig(config, ref this.regexDictionaryReplace, "regexDictionaryReplace");
			DataProvider.ApplyConfig(config, ref this.regexIgnoreCase, "regexIgnoreCase");
			DataProvider.ApplyConfig(config, ref this.regexMatchExpression, "regexMatchExpression");
			DataProvider.ApplyConfig(config, ref this.regexReplaceExpression, "regexReplaceExpression");
			DataProvider.ApplyConfig(config, ref this.relatedTableLoadPrefix, "relatedTableLoadPrefix");
			DataProvider.ApplyConfig(config, ref this.removeUnderscores, "removeUnderscores");
			DataProvider.ApplyConfig(config, ref this.setPropertyDefaultsFromDatabase, "setPropertyDefaultsFromDatabase");
			DataProvider.ApplyConfig(config, ref this.spClassName, "spClassName");
			DataProvider.ApplyConfig(config, ref this.spStartsWith, "spStartsWith");
			DataProvider.ApplyConfig(config, ref this.stripColumnText, "stripColumnText");
			DataProvider.ApplyConfig(config, ref this.stripParamText, "stripParamText");
			DataProvider.ApplyConfig(config, ref this.stripSPText, "stripSPText");
			DataProvider.ApplyConfig(config, ref this.stripTableText, "stripTableText");
			DataProvider.ApplyConfig(config, ref this.stripViewText, "stripViewText");
			DataProvider.ApplyConfig(config, ref this.useExtendedProperties, "useExtendedProperties");
			DataProvider.ApplyConfig(config, ref this.useSPs, "useSPs");
			DataProvider.ApplyConfig(config, ref this.useUtc, "useUtc");
			DataProvider.ApplyConfig(config, ref this.viewStartsWith, "viewStartsWith");
			DataProvider.ApplyConfig(config, ref this.tableBaseClass, "tableBaseClass");
			DataProvider.ApplyConfig(config, ref this.viewBaseClass, "viewBaseClass");
			DataProvider.ApplyConfig(config, ref this.spBaseClass, "spBaseClass");
		}

		/// <summary>
		/// Applies the config.
		/// </summary>
		/// <param name="config">The config.</param>
		/// <param name="parameterValue">The parameter value.</param>
		/// <param name="configName">Name of the config.</param>
		// Token: 0x060000A0 RID: 160 RVA: 0x00003898 File Offset: 0x00001A98
		private static void ApplyConfig(NameValueCollection config, ref string parameterValue, string configName)
		{
			if (config[configName] != null)
			{
				parameterValue = config[configName];
			}
		}

		/// <summary>
		/// Applies the config.
		/// </summary>
		/// <param name="config">The config.</param>
		/// <param name="parameterValue">if set to <c>true</c> [parameter value].</param>
		/// <param name="configName">Name of the config.</param>
		// Token: 0x060000A1 RID: 161 RVA: 0x000038AC File Offset: 0x00001AAC
		private static void ApplyConfig(NameValueCollection config, ref bool parameterValue, string configName)
		{
			if (config[configName] != null)
			{
				parameterValue = Convert.ToBoolean(config[configName]);
			}
		}

		/// <summary>
		/// DataSet helper class used to get the names of the tables in the DataSet.
		/// </summary>
		/// <param name="ds">The DataSet to get the names for.</param>
		/// <returns>The names of the tables in the DataSet.</returns>
		// Token: 0x060000A2 RID: 162 RVA: 0x000038C8 File Offset: 0x00001AC8
		protected static string[] GetTableNames(DataSet ds)
		{
			int count = ds.Tables.Count;
			string[] array = new string[count];
			for (int i = 0; i < count; i++)
			{
				array[i] = ds.Tables[i].TableName;
			}
			return array;
		}

		/// <summary>
		/// DataSet helper class used to add table mappings to a DataAdapter.
		/// </summary>
		/// <remarks>
		/// TableMappings keep the table names during a Fill operation.
		/// </remarks>
		/// <param name="da">The DataAdapter to add the mappings to.</param>
		/// <param name="ds">The DataSet containing the tables to map.</param>
		// Token: 0x060000A3 RID: 163 RVA: 0x0000390C File Offset: 0x00001B0C
		protected static void AddTableMappings(DataAdapter da, DataSet ds)
		{
			string[] array = DataProvider.GetTableNames(ds);
			for (int i = 0; i < array.Length; i++)
			{
				string sourceTable = (i == 0) ? "Table" : ("Table" + i);
				da.TableMappings.Add(sourceTable, array[i]);
			}
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00003959 File Offset: 0x00001B59
		public virtual ISqlGenerator GetSqlGenerator(SqlQuery sqlQuery)
		{
			return new ANSISqlGenerator(sqlQuery);
		}

		/// <summary>
		/// Force-reloads a provider's schema
		/// </summary>
		// Token: 0x060000A5 RID: 165
		public abstract void ReloadSchema();

		// Token: 0x04000001 RID: 1
		private readonly object _lockSchemaCollection = new object();

		// Token: 0x04000002 RID: 2
		private string _databaseVersion;

		// Token: 0x04000003 RID: 3
		private string _defaultConnectionString;

		// Token: 0x04000004 RID: 4
		private string additionalNamespaces = string.Empty;

		// Token: 0x04000005 RID: 5
		private string appendWith = string.Empty;

		// Token: 0x04000006 RID: 6
		private string connectionStringName;

		// Token: 0x04000007 RID: 7
		private string excludeProcedureList = string.Empty;

		// Token: 0x04000008 RID: 8
		private string excludeTableList = string.Empty;

		// Token: 0x04000009 RID: 9
		private bool extractClassNameFromSPName;

		// Token: 0x0400000A RID: 10
		private bool fixDatabaseObjectCasing = true;

		// Token: 0x0400000B RID: 11
		private bool fixPluralClassNames = true;

		// Token: 0x0400000C RID: 12
		private string generatedNamespace = "SubSonic.Generated";

		// Token: 0x0400000D RID: 13
		private bool generateLazyLoads;

		// Token: 0x0400000E RID: 14
		private bool generateNullableProperties = true;

		// Token: 0x0400000F RID: 15
		private bool generateODSControllers = true;

		// Token: 0x04000010 RID: 16
		private bool generateRelatedTablesAsProperties;

		// Token: 0x04000011 RID: 17
		private string includeProcedureList = "*";

		// Token: 0x04000012 RID: 18
		private string includeTableList = "*";

		// Token: 0x04000013 RID: 19
		private string manyToManySuffix = "_Map";

		// Token: 0x04000014 RID: 20
		private string regexDictionaryReplace = string.Empty;

		// Token: 0x04000015 RID: 21
		private bool regexIgnoreCase;

		// Token: 0x04000016 RID: 22
		private string regexMatchExpression = string.Empty;

		// Token: 0x04000017 RID: 23
		private string regexReplaceExpression = string.Empty;

		// Token: 0x04000018 RID: 24
		private string relatedTableLoadPrefix = string.Empty;

		// Token: 0x04000019 RID: 25
		private bool removeUnderscores = true;

		// Token: 0x0400001A RID: 26
		internal SortedList<string, TableSchema.Table> schemaCollection = new SortedList<string, TableSchema.Table>();

		// Token: 0x0400001B RID: 27
		private bool setPropertyDefaultsFromDatabase;

		// Token: 0x0400001C RID: 28
		private string spBaseClass = "StoredProcedure";

		// Token: 0x0400001D RID: 29
		private string spClassName = "SPs";

		// Token: 0x0400001E RID: 30
		private string spStartsWith = string.Empty;

		// Token: 0x0400001F RID: 31
		private string stripColumnText = string.Empty;

		// Token: 0x04000020 RID: 32
		private string stripParamText = string.Empty;

		// Token: 0x04000021 RID: 33
		private string stripSPText = string.Empty;

		// Token: 0x04000022 RID: 34
		private string stripTableText = string.Empty;

		// Token: 0x04000023 RID: 35
		private string stripViewText = string.Empty;

		// Token: 0x04000024 RID: 36
		private string tableBaseClass = "ActiveRecord";

		// Token: 0x04000025 RID: 37
		private string[] tableNames;

		// Token: 0x04000026 RID: 38
		private bool useExtendedProperties;

		// Token: 0x04000027 RID: 39
		private bool useSPs = true;

		// Token: 0x04000028 RID: 40
		private bool useUtc;

		// Token: 0x04000029 RID: 41
		private string viewBaseClass = "ReadOnlyRecord";

		// Token: 0x0400002A RID: 42
		private string[] viewNames;

		// Token: 0x0400002B RID: 43
		private string viewStartsWith = string.Empty;

		// Token: 0x0400002C RID: 44
		[ThreadStatic]
		private static DbConnection __sharedConnection;
	}
}
