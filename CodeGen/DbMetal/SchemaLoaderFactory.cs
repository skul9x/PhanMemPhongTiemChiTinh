using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Reflection;
using DbLinq.Vendor;
using DbMetal.Configuration;
using DbMetal.Generator;

namespace DbMetal
{
	// Token: 0x02000011 RID: 17
	public class SchemaLoaderFactory : ISchemaLoaderFactory
	{
		// Token: 0x0600009C RID: 156 RVA: 0x00008C74 File Offset: 0x00006E74
		public ISchemaLoader Load(Parameters parameters)
		{
			string text;
			string databaseConnectionTypeName;
			this.GetLoaderAndConnection(out text, out databaseConnectionTypeName, parameters);
			if (text == null)
			{
				throw new ApplicationException("Please provide -Provider=MySql (or Oracle, OracleODP, PostgreSql, Sqlite - see app.config for provider listing)");
			}
			return this.Load(parameters, text, databaseConnectionTypeName);
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00008CB4 File Offset: 0x00006EB4
		public ISchemaLoader Load(string provider)
		{
			string text;
			string databaseConnectionTypeName;
			this.GetLoaderAndConnection(out text, out databaseConnectionTypeName, provider);
			ISchemaLoader result;
			if (text == null)
			{
				result = null;
			}
			else
			{
				result = this.Load(null, text, databaseConnectionTypeName);
			}
			return result;
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00008CEC File Offset: 0x00006EEC
		public ISchemaLoader Load(Parameters parameters, Type dbLinqSchemaLoaderType, Type databaseConnectionType)
		{
			if (dbLinqSchemaLoaderType == null)
			{
				throw new ArgumentNullException("Null dbLinqSchemaLoaderType");
			}
			if (databaseConnectionType == null)
			{
				throw new ArgumentNullException("Null databaseConnectionType");
			}
			string text = "";
			ISchemaLoader result;
			try
			{
				text = "Failed on Activator.CreateInstance(" + dbLinqSchemaLoaderType.Name + ")";
				ISchemaLoader schemaLoader = (ISchemaLoader)Activator.CreateInstance(dbLinqSchemaLoaderType);
				text = "Failed on Activator.CreateInstance(" + databaseConnectionType.Name + ")";
				IDbConnection dbConnection = (IDbConnection)Activator.CreateInstance(databaseConnectionType);
				if (parameters != null)
				{
					string text2 = parameters.Conn;
					if (string.IsNullOrEmpty(text2))
					{
						text2 = CodeGenerator.ConnStr;
					}
					text = "Failed on setting ConnectionString=" + text2;
					dbConnection.ConnectionString = text2;
				}
				text = "";
				schemaLoader.Connection = dbConnection;
				result = schemaLoader;
			}
			catch (Exception ex)
			{
				Console.Error.WriteLine(string.Concat(new string[]
				{
					"LoaderFactory.Load(schemaType=",
					dbLinqSchemaLoaderType.Name,
					", dbConnType=",
					databaseConnectionType.Name,
					")"
				}));
				if (text != "")
				{
					Console.Error.WriteLine(text);
				}
				Console.Error.WriteLine("LoaderFactory.Load() failed: " + ex.Message);
				throw ex;
			}
			return result;
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00008E68 File Offset: 0x00007068
		public ISchemaLoader Load(Parameters parameters, string dbLinqSchemaLoaderTypeName, string databaseConnectionTypeName)
		{
			AppDomain.CurrentDomain.AssemblyResolve += this.CurrentDomain_AssemblyResolve;
			Type type = Type.GetType(dbLinqSchemaLoaderTypeName);
			Type type2 = Type.GetType(databaseConnectionTypeName);
			if (type == null)
			{
				throw new ArgumentException("Unable to resolve dbLinqSchemaLoaderType: " + dbLinqSchemaLoaderTypeName);
			}
			if (type2 == null)
			{
				throw new ArgumentException("Unable to resolve databaseConnectionType: " + databaseConnectionTypeName);
			}
			ISchemaLoader result = this.Load(parameters, type, type2);
			AppDomain.CurrentDomain.AssemblyResolve -= this.CurrentDomain_AssemblyResolve;
			return result;
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00008F00 File Offset: 0x00007100
		private Assembly LoadAssembly(string path)
		{
			Assembly result;
			if (File.Exists(path))
			{
				result = Assembly.LoadFile(path);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00008F2C File Offset: 0x0000712C
		private Assembly LoadAssembly(string baseName, string path)
		{
			string str = Path.Combine(path, baseName);
			Assembly assembly = this.LoadAssembly(str + ".dll");
			if (assembly == null)
			{
				assembly = this.LoadAssembly(str + ".exe");
			}
			return assembly;
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00008F78 File Offset: 0x00007178
		private Assembly LocalLoadAssembly(string baseName)
		{
			Assembly assembly = this.LoadAssembly(baseName, Directory.GetCurrentDirectory());
			if (assembly == null)
			{
				assembly = this.LoadAssembly(baseName, new Uri(Path.GetDirectoryName(Assembly.GetEntryAssembly().CodeBase)).LocalPath);
			}
			return assembly;
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00008FC4 File Offset: 0x000071C4
		private Assembly CurrentDomain_AssemblyResolve(object sender, ResolveEventArgs args)
		{
			IList<Assembly> assemblies = AppDomain.CurrentDomain.GetAssemblies();
			foreach (Assembly assembly in assemblies)
			{
				if (assembly.GetName().Name == args.Name)
				{
					return assembly;
				}
			}
			Assembly assembly2 = this.LocalLoadAssembly(args.Name);
			if (assembly2 == null)
			{
				assembly2 = this.GacLoadAssembly(args.Name);
			}
			return assembly2;
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00009078 File Offset: 0x00007278
		private Assembly GacLoadAssembly(string shortName)
		{
			string path = Path.Combine(Environment.GetEnvironmentVariable("SystemRoot"), "Assembly");
			Assembly assembly = this.GacLoadAssembly(shortName, Path.Combine(path, "GAC_MSIL"));
			Assembly result;
			if (assembly == null)
			{
				result = this.GacLoadAssembly(shortName, Path.Combine(path, "GAC_32"));
			}
			else if (assembly == null)
			{
				result = this.GacLoadAssembly(shortName, Path.Combine(path, "GAC"));
			}
			else
			{
				result = assembly;
			}
			return result;
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x000090F4 File Offset: 0x000072F4
		private Assembly GacLoadAssembly(string shortName, string directory)
		{
			string path = Path.Combine(directory, shortName);
			if (Directory.Exists(path))
			{
				Version version = null;
				string text = null;
				foreach (string text2 in Directory.GetDirectories(path))
				{
					Version version2 = new Version(Path.GetFileName(text2).Split(new char[]
					{
						'_'
					})[0]);
					if (version == null || version2.CompareTo(version) > 0)
					{
						version = version2;
						text = text2;
					}
				}
				if (text != null)
				{
					string path2 = Path.Combine(text, shortName + ".dll");
					if (File.Exists(path2))
					{
						return Assembly.LoadFile(path2);
					}
				}
			}
			return null;
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x000091D8 File Offset: 0x000073D8
		protected void GetLoaderAndConnection(out string dbLinqSchemaLoaderType, out string databaseConnectionType, string provider)
		{
			ProvidersSection providersSection = (ProvidersSection)ConfigurationManager.GetSection("providers");
			ProvidersSection.ProviderElement provider2 = providersSection.Providers.GetProvider(provider);
			dbLinqSchemaLoaderType = provider2.DbLinqSchemaLoader;
			databaseConnectionType = provider2.DatabaseConnection;
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00009214 File Offset: 0x00007414
		protected void GetLoaderAndConnection(out string dbLinqSchemaLoaderType, out string databaseConnectionType, Parameters parameters)
		{
			if (!string.IsNullOrEmpty(parameters.Provider))
			{
				this.GetLoaderAndConnection(out dbLinqSchemaLoaderType, out databaseConnectionType, parameters.Provider);
			}
			else
			{
				dbLinqSchemaLoaderType = parameters.DbLinqSchemaLoaderProvider;
				databaseConnectionType = parameters.DatabaseConnectionProvider;
			}
		}
	}
}
