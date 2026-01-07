using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace DbMetal
{
	// Token: 0x0200001B RID: 27
	[DebuggerDisplay("Parameters from {Provider}, server={Server}")]
	public class Parameters : AbstractParameters
	{
		// Token: 0x17000020 RID: 32
		// (get) Token: 0x060000FD RID: 253 RVA: 0x0000B644 File Offset: 0x00009844
		// (set) Token: 0x060000FE RID: 254 RVA: 0x0000B65B File Offset: 0x0000985B
		[AbstractParameters.OptionAttribute("Login user ID.", ValueName = "name", Group = 1)]
		public string User { get; set; }

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060000FF RID: 255 RVA: 0x0000B664 File Offset: 0x00009864
		// (set) Token: 0x06000100 RID: 256 RVA: 0x0000B67B File Offset: 0x0000987B
		[AbstractParameters.OptionAttribute("Login password.", ValueName = "password", Group = 1)]
		public string Password { get; set; }

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000101 RID: 257 RVA: 0x0000B684 File Offset: 0x00009884
		// (set) Token: 0x06000102 RID: 258 RVA: 0x0000B69B File Offset: 0x0000989B
		[AbstractParameters.OptionAttribute("Database server name.", ValueName = "name", Group = 1)]
		public string Server { get; set; }

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000103 RID: 259 RVA: 0x0000B6A4 File Offset: 0x000098A4
		// (set) Token: 0x06000104 RID: 260 RVA: 0x0000B6BB File Offset: 0x000098BB
		[AbstractParameters.OptionAttribute("Database catalog on server.", ValueName = "name", Group = 1)]
		public string Database { get; set; }

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000105 RID: 261 RVA: 0x0000B6C4 File Offset: 0x000098C4
		// (set) Token: 0x06000106 RID: 262 RVA: 0x0000B6DB File Offset: 0x000098DB
		[AbstractParameters.OptionAttribute("Database connection string. Cannot be used with /server, /user or /password options.", ValueName = "connection string", Group = 1)]
		public string Conn { get; set; }

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000107 RID: 263 RVA: 0x0000B6E4 File Offset: 0x000098E4
		// (set) Token: 0x06000108 RID: 264 RVA: 0x0000B6FB File Offset: 0x000098FB
		[AbstractParameters.OptionAttribute("Namespace of generated code (default: no namespace).", ValueName = "name", Group = 4)]
		public string Namespace { get; set; }

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000109 RID: 265 RVA: 0x0000B704 File Offset: 0x00009904
		// (set) Token: 0x0600010A RID: 266 RVA: 0x0000B71B File Offset: 0x0000991B
		[AbstractParameters.OptionAttribute("Language for source code: C#, C#2 or VB (default: derived from extension on code file name).", ValueName = "name", Group = 4)]
		public string Language { get; set; }

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x0600010B RID: 267 RVA: 0x0000B724 File Offset: 0x00009924
		// (set) Token: 0x0600010C RID: 268 RVA: 0x0000B73B File Offset: 0x0000993B
		[AbstractParameters.OptionAttribute("Output as source code. Cannot be used with /dbml option.", ValueName = "file", Group = 3)]
		public string Code { get; set; }

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600010D RID: 269 RVA: 0x0000B744 File Offset: 0x00009944
		// (set) Token: 0x0600010E RID: 270 RVA: 0x0000B75B File Offset: 0x0000995B
		[AbstractParameters.OptionAttribute("Output as dbml. Cannot be used with /map option.", ValueName = "file", Group = 3)]
		public string Dbml { get; set; }

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x0600010F RID: 271 RVA: 0x0000B764 File Offset: 0x00009964
		// (set) Token: 0x06000110 RID: 272 RVA: 0x0000B77B File Offset: 0x0000997B
		[AbstractParameters.OptionAttribute("Automatically pluralize or singularize class and member names using specified culture rules.", Group = 4)]
		public bool Pluralize { get; set; }

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000111 RID: 273 RVA: 0x0000B784 File Offset: 0x00009984
		// (set) Token: 0x06000112 RID: 274 RVA: 0x0000B79B File Offset: 0x0000999B
		[AbstractParameters.OptionAttribute("Specify culture for word recognition and pluralization (default=\"en\").", Group = 4)]
		public string Culture { get; set; }

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000113 RID: 275 RVA: 0x0000B7A4 File Offset: 0x000099A4
		// (set) Token: 0x06000114 RID: 276 RVA: 0x0000B7BB File Offset: 0x000099BB
		[AbstractParameters.OptionAttribute("Use mapping file.", ValueName = "file", Group = 3)]
		[AbstractParameters.AlternateAttribute("renamesFile")]
		public string Aliases { get; set; }

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000115 RID: 277 RVA: 0x0000B7C4 File Offset: 0x000099C4
		[AbstractParameters.FileAttribute("input file", "DBML input file.")]
		public string SchemaXmlFile
		{
			get
			{
				return (this.Extra.Count > 0) ? this.Extra[0] : null;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000116 RID: 278 RVA: 0x0000B7F4 File Offset: 0x000099F4
		// (set) Token: 0x06000117 RID: 279 RVA: 0x0000B80B File Offset: 0x00009A0B
		[AbstractParameters.OptionAttribute("Generate schema in code files (default='true').", Group = 4)]
		public bool Schema { get; set; }

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000118 RID: 280 RVA: 0x0000B814 File Offset: 0x00009A14
		// (set) Token: 0x06000119 RID: 281 RVA: 0x0000B82B File Offset: 0x00009A2B
		[AbstractParameters.OptionAttribute("Base class of entity classes in the generated code (default: entities have no base class).", ValueName = "type", Group = 4)]
		public string EntityBase { get; set; }

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x0600011A RID: 282 RVA: 0x0000B834 File Offset: 0x00009A34
		// (set) Token: 0x0600011B RID: 283 RVA: 0x0000B84B File Offset: 0x00009A4B
		[AbstractParameters.OptionAttribute("Comma separated base interfaces of entity classes in the generated code (default: entities implement INotifyPropertyChanged).", ValueName = "interface(s)", Group = 4)]
		public string EntityInterfaces { get; set; }

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x0600011C RID: 284 RVA: 0x0000B854 File Offset: 0x00009A54
		public string[] EntityImplementedInterfaces
		{
			get
			{
				return base.GetArray(this.EntityInterfaces);
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x0600011D RID: 285 RVA: 0x0000B874 File Offset: 0x00009A74
		// (set) Token: 0x0600011E RID: 286 RVA: 0x0000B88B File Offset: 0x00009A8B
		[AbstractParameters.OptionAttribute("Comma separated attributes of entity classes in the generated code.", ValueName = "attribute(s)", Group = 4)]
		public string EntityAttributes { get; set; }

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600011F RID: 287 RVA: 0x0000B894 File Offset: 0x00009A94
		public string[] EntityExposedAttributes
		{
			get
			{
				return base.GetArray(this.EntityAttributes);
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000120 RID: 288 RVA: 0x0000B8B4 File Offset: 0x00009AB4
		// (set) Token: 0x06000121 RID: 289 RVA: 0x0000B8CB File Offset: 0x00009ACB
		[AbstractParameters.OptionAttribute("Comma separated attributes of entity members in the generated code.", ValueName = "attribute(s)", Group = 4)]
		public string MemberAttributes { get; set; }

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000122 RID: 290 RVA: 0x0000B8D4 File Offset: 0x00009AD4
		public string[] MemberExposedAttributes
		{
			get
			{
				return base.GetArray(this.MemberAttributes);
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000123 RID: 291 RVA: 0x0000B8F4 File Offset: 0x00009AF4
		// (set) Token: 0x06000124 RID: 292 RVA: 0x0000B90B File Offset: 0x00009B0B
		[AbstractParameters.OptionAttribute("Generates overrides for Equals() and GetHashCode() methods.", Group = 4)]
		public bool GenerateEqualsAndHash { get; set; }

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000125 RID: 293 RVA: 0x0000B914 File Offset: 0x00009B14
		// (set) Token: 0x06000126 RID: 294 RVA: 0x0000B92B File Offset: 0x00009B2B
		[AbstractParameters.OptionAttribute("Extract stored procedures.", Group = 2)]
		public bool Sprocs { get; set; }

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000127 RID: 295 RVA: 0x0000B934 File Offset: 0x00009B34
		// (set) Token: 0x06000128 RID: 296 RVA: 0x0000B94B File Offset: 0x00009B4B
		public bool VerboseForeignKeys { get; set; }

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000129 RID: 297 RVA: 0x0000B954 File Offset: 0x00009B54
		// (set) Token: 0x0600012A RID: 298 RVA: 0x0000B96C File Offset: 0x00009B6C
		public bool UseDomainTypes
		{
			get
			{
				return this.useDomainTypes;
			}
			set
			{
				this.useDomainTypes = value;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x0600012B RID: 299 RVA: 0x0000B978 File Offset: 0x00009B78
		// (set) Token: 0x0600012C RID: 300 RVA: 0x0000B98F File Offset: 0x00009B8F
		[AbstractParameters.OptionAttribute("Wait for a key to be pressed after processing.", Group = 4)]
		public bool ReadLineAtExit { get; set; }

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x0600012D RID: 301 RVA: 0x0000B998 File Offset: 0x00009B98
		// (set) Token: 0x0600012E RID: 302 RVA: 0x0000B9AF File Offset: 0x00009BAF
		[AbstractParameters.OptionAttribute("Specify provider. May be Ingres, MySql, Oracle, OracleODP, PostgreSql or Sqlite.", ValueName = "provider", Group = 1)]
		public string Provider { get; set; }

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x0600012F RID: 303 RVA: 0x0000B9B8 File Offset: 0x00009BB8
		// (set) Token: 0x06000130 RID: 304 RVA: 0x0000B9CF File Offset: 0x00009BCF
		[AbstractParameters.OptionAttribute("Specify a custom ISchemaLoader implementation type.", ValueName = "type", Group = 1)]
		public string DbLinqSchemaLoaderProvider { get; set; }

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000131 RID: 305 RVA: 0x0000B9D8 File Offset: 0x00009BD8
		// (set) Token: 0x06000132 RID: 306 RVA: 0x0000B9EF File Offset: 0x00009BEF
		[AbstractParameters.OptionAttribute("Specify a custom IDbConnection implementation type.", ValueName = "type", Group = 1)]
		public string DatabaseConnectionProvider { get; set; }

		// Token: 0x06000133 RID: 307 RVA: 0x0000B9F8 File Offset: 0x00009BF8
		public Parameters()
		{
			this.Schema = true;
			this.Culture = "en";
			this.EntityInterfaces = "INotifyPropertyChanged";
		}

		// Token: 0x06000134 RID: 308 RVA: 0x0000BA2C File Offset: 0x00009C2C
		public IEnumerable<Parameters> GetBatch(IList<string> args)
		{
			return base.GetParameterBatch<Parameters>(args);
		}

		// Token: 0x06000135 RID: 309 RVA: 0x0000BA48 File Offset: 0x00009C48
		protected override void WriteHeaderContents()
		{
			base.Write("DbLinq Database mapping generator 2008 version {0}", new object[]
			{
				base.ApplicationVersion
			});
			base.Write("for Microsoft (R) .NET Framework version 3.5", new object[0]);
			base.Write("Distributed under the MIT licence (http://linq.to/db/license)", new object[0]);
		}

		// Token: 0x06000136 RID: 310 RVA: 0x0000BA98 File Offset: 0x00009C98
		public override void WriteSummary()
		{
			base.Write("  Generates code and mapping for DbLinq. SqlMetal can:", new object[0]);
			base.Write("  - Generate source code and mapping attributes or a mapping file from a database.", new object[0]);
			base.Write("  - Generate an intermediate dbml file for customization from the database.", new object[0]);
			base.Write("  - Generate code and mapping attributes or mapping file from a dbml file.", new object[0]);
		}

		// Token: 0x0400004A RID: 74
		private bool useDomainTypes = true;
	}
}
