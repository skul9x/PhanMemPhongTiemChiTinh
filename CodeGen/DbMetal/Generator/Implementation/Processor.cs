using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using DbLinq.Factory;
using DbLinq.Logging;
using DbLinq.Schema;
using DbLinq.Schema.Dbml;
using DbLinq.Util;
using DbLinq.Vendor;
using DbMetal.Schema;

namespace DbMetal.Generator.Implementation
{
	// Token: 0x0200000C RID: 12
	public class Processor : IProcessor
	{
		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000078 RID: 120 RVA: 0x0000805C File Offset: 0x0000625C
		// (set) Token: 0x06000079 RID: 121 RVA: 0x00008073 File Offset: 0x00006273
		public ILogger Logger { get; set; }

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600007A RID: 122 RVA: 0x0000807C File Offset: 0x0000627C
		// (set) Token: 0x0600007B RID: 123 RVA: 0x00008093 File Offset: 0x00006293
		public ISchemaLoaderFactory SchemaLoaderFactory { get; set; }

		// Token: 0x0600007C RID: 124 RVA: 0x0000809C File Offset: 0x0000629C
		public Processor()
		{
			this.Logger = ObjectFactory.Get<ILogger>();
			this.SchemaLoaderFactory = ObjectFactory.Get<ISchemaLoaderFactory>();
		}

		// Token: 0x0600007D RID: 125 RVA: 0x000080C0 File Offset: 0x000062C0
		public void Process(string[] args)
		{
			Parameters parameters = new Parameters();
			if (args.Length == 0)
			{
				this.PrintUsage(parameters);
			}
			else
			{
				bool flag = false;
				parameters.WriteHeader();
				try
				{
					foreach (Parameters parameters2 in parameters.GetBatch(args))
					{
						this.ProcessSchema(parameters2);
						if (parameters2.ReadLineAtExit)
						{
							flag = true;
						}
					}
				}
				catch (ArgumentException ex)
				{
					this.Logger.Write(3, ex.Message);
					this.PrintUsage(parameters);
					return;
				}
				if (flag)
				{
					Console.ReadKey();
				}
			}
			this.Logger.Write(1, "");
		}

		// Token: 0x0600007E RID: 126 RVA: 0x000081B8 File Offset: 0x000063B8
		private void ProcessSchema(Parameters parameters)
		{
			try
			{
				ISchemaLoader schemaLoader;
				Database dbSchema = this.ReadSchema(parameters, out schemaLoader);
				this.WriteSchema(dbSchema, schemaLoader, parameters);
			}
			catch (Exception arg)
			{
				string name = Assembly.GetExecutingAssembly().GetName().Name;
				this.Logger.Write(3, name + " failed:" + arg);
			}
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00008220 File Offset: 0x00006420
		protected void WriteSchema(Database dbSchema, ISchemaLoader schemaLoader, Parameters parameters)
		{
			if (parameters.Dbml != null)
			{
				parameters.Write("<<< Writing file '{0}'", new object[]
				{
					parameters.Dbml
				});
				using (Stream stream = File.Create(parameters.Dbml))
				{
					DbmlSerializer.Write(stream, dbSchema);
				}
			}
			else
			{
				if (!parameters.Schema)
				{
					this.RemoveSchemaFromTables(dbSchema);
				}
				string text = parameters.Code;
				if (string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(parameters.Database))
				{
					text = parameters.Database.Replace("\"", "");
				}
				if (string.IsNullOrEmpty(text))
				{
					text = dbSchema.Name;
				}
				parameters.Write("<<< writing C# classes in file '{0}'", new object[]
				{
					text
				});
				this.GenerateCode(parameters, dbSchema, schemaLoader, text);
			}
		}

		// Token: 0x06000080 RID: 128 RVA: 0x0000831C File Offset: 0x0000651C
		protected void RemoveSchemaFromTables(Database schema)
		{
			foreach (Table table2 in schema.Table)
			{
				string[] array = table2.Name.Split(new char[]
				{
					'.'
				});
				table2.Name = array[array.Length - 1];
			}
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00008590 File Offset: 0x00006790
		public virtual IEnumerable<ICodeGenerator> EnumerateCodeGenerators()
		{
			foreach (Type codeGeneratorType in ObjectFactory.Current.GetImplementations(typeof(ICodeGenerator)))
			{
				yield return (ICodeGenerator)ObjectFactory.Current.GetInstance(codeGeneratorType, false);
			}
			yield break;
		}

		// Token: 0x06000082 RID: 130 RVA: 0x000085E0 File Offset: 0x000067E0
		protected virtual ICodeGenerator FindCodeGeneratorByLanguage(string languageCode)
		{
			return (from codeGenerator in this.EnumerateCodeGenerators()
			where codeGenerator.LanguageCode == languageCode
			select codeGenerator).SingleOrDefault<ICodeGenerator>();
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00008648 File Offset: 0x00006848
		protected virtual ICodeGenerator FindCodeGeneratorByExtension(string extension)
		{
			return (from codeGenerator in this.EnumerateCodeGenerators()
			where codeGenerator.Extension == extension
			select codeGenerator).SingleOrDefault<ICodeGenerator>();
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00008684 File Offset: 0x00006884
		public virtual ICodeGenerator FindCodeGenerator(Parameters parameters, string filename)
		{
			ICodeGenerator result;
			if (!string.IsNullOrEmpty(parameters.Language))
			{
				result = this.FindCodeGeneratorByLanguage(parameters.Language);
			}
			else
			{
				result = this.FindCodeGeneratorByExtension(Path.GetExtension(filename));
			}
			return result;
		}

		// Token: 0x06000085 RID: 133 RVA: 0x000086C0 File Offset: 0x000068C0
		public void GenerateCode(Parameters parameters, Database dbSchema, ISchemaLoader schemaLoader, string filename)
		{
			ICodeGenerator codeGenerator = this.FindCodeGenerator(parameters, filename);
			if (codeGenerator == null)
			{
				throw new ArgumentException("Please specify either a /language or a /code file");
			}
			if (string.IsNullOrEmpty(filename))
			{
				filename = dbSchema.Class;
			}
			if (string.IsNullOrEmpty(Path.GetExtension(filename)))
			{
				filename += codeGenerator.Extension;
			}
			GenerationContext context = new GenerationContext(parameters, schemaLoader);
			codeGenerator.Write(dbSchema, context);
		}

		// Token: 0x06000086 RID: 134 RVA: 0x000087AC File Offset: 0x000069AC
		public Database ReadSchema(Parameters parameters, out ISchemaLoader schemaLoader)
		{
			INameAliases nameAliases = NameAliasesLoader.Load(parameters.Aliases);
			Database database;
			if (parameters.SchemaXmlFile == null)
			{
				schemaLoader = this.SchemaLoaderFactory.Load(parameters);
				parameters.Write(">>> Reading schema from {0} database", new object[]
				{
					schemaLoader.VendorName
				});
				parameters.Language = "C#";
				parameters.Sprocs = true;
				database = schemaLoader.Load("1", nameAliases, new NameFormat(parameters.Pluralize, 2, new CultureInfo(parameters.Culture)), parameters.Sprocs, parameters.Namespace, parameters.Namespace, "");
				database.Provider = parameters.Provider;
				database.Tables.Sort(new LambdaComparer<Table>((Table x, Table y) => x.Type.Name.CompareTo(y.Type.Name)));
				foreach (Table table in database.Tables)
				{
					table.Type.Columns.Sort(new LambdaComparer<Column>((Column x, Column y) => x.Member.CompareTo(y.Member)));
				}
				database.Functions.Sort(new LambdaComparer<Function>((Function x, Function y) => x.Method.CompareTo(y.Method)));
				SchemaPostprocess.PostProcess_DB(database);
			}
			else
			{
				database = this.ReadSchema(parameters, parameters.SchemaXmlFile);
				schemaLoader = this.SchemaLoaderFactory.Load(database.Provider);
			}
			if (schemaLoader == null)
			{
				throw new ApplicationException("Please provide -Provider=MySql (or Oracle, OracleODP, PostgreSql, Sqlite - see app.config for provider listing)");
			}
			return database;
		}

		// Token: 0x06000087 RID: 135 RVA: 0x00008994 File Offset: 0x00006B94
		public Database ReadSchema(Parameters parameters, string filename)
		{
			parameters.Write(">>> Reading schema from DBML file '{0}'", new object[]
			{
				filename
			});
			Database result;
			using (Stream stream = File.OpenRead(filename))
			{
				result = DbmlSerializer.Read(stream);
			}
			return result;
		}

		// Token: 0x06000088 RID: 136 RVA: 0x000089F0 File Offset: 0x00006BF0
		private void PrintUsage(Parameters parameters)
		{
			parameters.WriteHelp();
		}
	}
}
