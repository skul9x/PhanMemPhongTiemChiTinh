using System;
using System.Collections;
using System.IO;
using System.Reflection;
using System.Reflection.Emit;
using System.Resources;
using System.Threading;
using Castle.DynamicProxy.Generators;

namespace Castle.DynamicProxy
{
	// Token: 0x02000054 RID: 84
	public class ModuleScope
	{
		// Token: 0x060001D5 RID: 469 RVA: 0x00009611 File Offset: 0x00008611
		public ModuleScope() : this(false)
		{
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x0000961A File Offset: 0x0000861A
		public ModuleScope(bool savePhysicalAssembly) : this(savePhysicalAssembly, ModuleScope.DEFAULT_ASSEMBLY_NAME, ModuleScope.DEFAULT_FILE_NAME, ModuleScope.DEFAULT_ASSEMBLY_NAME, ModuleScope.DEFAULT_FILE_NAME)
		{
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x00009638 File Offset: 0x00008638
		public ModuleScope(bool savePhysicalAssembly, string strongAssemblyName, string strongModulePath, string weakAssemblyName, string weakModulePath)
		{
			this.savePhysicalAssembly = savePhysicalAssembly;
			this.strongAssemblyName = strongAssemblyName;
			this.strongModulePath = strongModulePath;
			this.weakAssemblyName = weakAssemblyName;
			this.weakModulePath = weakModulePath;
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060001D8 RID: 472 RVA: 0x00009696 File Offset: 0x00008696
		public ReaderWriterLock RWLock
		{
			get
			{
				return this.readerWriterLock;
			}
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x0000969E File Offset: 0x0000869E
		public Type GetFromCache(CacheKey key)
		{
			return (Type)this.typeCache[key];
		}

		// Token: 0x060001DA RID: 474 RVA: 0x000096B1 File Offset: 0x000086B1
		public void RegisterInCache(CacheKey key, Type type)
		{
			this.typeCache[key] = type;
		}

		// Token: 0x060001DB RID: 475 RVA: 0x000096C0 File Offset: 0x000086C0
		public static byte[] GetKeyPair()
		{
			byte[] array;
			using (Stream manifestResourceStream = Assembly.GetExecutingAssembly().GetManifestResourceStream("Castle.DynamicProxy.DynProxy.snk"))
			{
				if (manifestResourceStream == null)
				{
					throw new MissingManifestResourceException("Should have a Castle.DynamicProxy.DynProxy.snk as an embedded resource, so Dynamic Proxy could sign generated assembly");
				}
				int num = (int)manifestResourceStream.Length;
				array = new byte[num];
				manifestResourceStream.Read(array, 0, num);
			}
			return array;
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060001DC RID: 476 RVA: 0x00009724 File Offset: 0x00008724
		public ModuleBuilder StrongNamedModule
		{
			get
			{
				ModuleBuilder result;
				lock (this._lockobj)
				{
					result = this.moduleBuilderWithStrongName;
				}
				return result;
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060001DD RID: 477 RVA: 0x00009760 File Offset: 0x00008760
		public string StrongNamedModuleName
		{
			get
			{
				return Path.GetFileName(this.strongModulePath);
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060001DE RID: 478 RVA: 0x00009770 File Offset: 0x00008770
		public string StrongNamedModuleDirectory
		{
			get
			{
				string directoryName = Path.GetDirectoryName(this.strongModulePath);
				if (directoryName == "")
				{
					return null;
				}
				return directoryName;
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060001DF RID: 479 RVA: 0x0000979C File Offset: 0x0000879C
		public ModuleBuilder WeakNamedModule
		{
			get
			{
				ModuleBuilder result;
				lock (this._lockobj)
				{
					result = this.moduleBuilder;
				}
				return result;
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060001E0 RID: 480 RVA: 0x000097D8 File Offset: 0x000087D8
		public string WeakNamedModuleName
		{
			get
			{
				return Path.GetFileName(this.weakModulePath);
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060001E1 RID: 481 RVA: 0x000097E8 File Offset: 0x000087E8
		public string WeakNamedModuleDirectory
		{
			get
			{
				string directoryName = Path.GetDirectoryName(this.weakModulePath);
				if (directoryName == "")
				{
					return null;
				}
				return directoryName;
			}
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x00009814 File Offset: 0x00008814
		public ModuleBuilder ObtainDynamicModule(bool isStrongNamed)
		{
			ModuleBuilder result;
			lock (this._lockobj)
			{
				if (isStrongNamed)
				{
					result = this.ObtainDynamicModuleWithStrongName();
				}
				else
				{
					result = this.ObtainDynamicModuleWithWeakName();
				}
			}
			return result;
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x0000985C File Offset: 0x0000885C
		public ModuleBuilder ObtainDynamicModuleWithStrongName()
		{
			ModuleBuilder result;
			lock (this._lockobj)
			{
				if (this.moduleBuilderWithStrongName == null)
				{
					this.moduleBuilderWithStrongName = this.CreateModule(true);
				}
				result = this.moduleBuilderWithStrongName;
			}
			return result;
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x000098AC File Offset: 0x000088AC
		public ModuleBuilder ObtainDynamicModuleWithWeakName()
		{
			ModuleBuilder result;
			lock (this._lockobj)
			{
				if (this.moduleBuilder == null)
				{
					this.moduleBuilder = this.CreateModule(false);
				}
				result = this.moduleBuilder;
			}
			return result;
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x000098FC File Offset: 0x000088FC
		private ModuleBuilder CreateModule(bool signStrongName)
		{
			AssemblyName assemblyName = this.GetAssemblyName(signStrongName);
			string text = signStrongName ? this.StrongNamedModuleName : this.WeakNamedModuleName;
			string dir = signStrongName ? this.StrongNamedModuleDirectory : this.WeakNamedModuleDirectory;
			if (this.savePhysicalAssembly)
			{
				AssemblyBuilder assemblyBuilder = AppDomain.CurrentDomain.DefineDynamicAssembly(assemblyName, AssemblyBuilderAccess.RunAndSave, dir);
				return assemblyBuilder.DefineDynamicModule(text, text, true);
			}
			AssemblyBuilder assemblyBuilder2 = AppDomain.CurrentDomain.DefineDynamicAssembly(assemblyName, AssemblyBuilderAccess.Run);
			return assemblyBuilder2.DefineDynamicModule(text, true);
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x0000996C File Offset: 0x0000896C
		private AssemblyName GetAssemblyName(bool signStrongName)
		{
			AssemblyName assemblyName = new AssemblyName();
			assemblyName.Name = (signStrongName ? this.strongAssemblyName : this.weakAssemblyName);
			if (signStrongName)
			{
				byte[] keyPair = ModuleScope.GetKeyPair();
				if (keyPair != null)
				{
					assemblyName.KeyPair = new StrongNameKeyPair(keyPair);
				}
			}
			return assemblyName;
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x000099B0 File Offset: 0x000089B0
		public void SaveAssembly()
		{
			if (!this.savePhysicalAssembly)
			{
				return;
			}
			if (this.StrongNamedModule != null && this.WeakNamedModule != null)
			{
				throw new InvalidOperationException("Both a strong-named and a weak-named assembly have been generated.");
			}
			if (this.StrongNamedModule != null)
			{
				this.SaveAssembly(true);
				return;
			}
			if (this.WeakNamedModule != null)
			{
				this.SaveAssembly(false);
				return;
			}
			throw new InvalidOperationException("No assembly has been generated.");
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x00009A0C File Offset: 0x00008A0C
		public void SaveAssembly(bool strongNamed)
		{
			if (!this.savePhysicalAssembly)
			{
				return;
			}
			AssemblyBuilder assemblyBuilder;
			string assemblyFileName;
			string fullyQualifiedName;
			if (strongNamed)
			{
				if (this.StrongNamedModule == null)
				{
					throw new InvalidOperationException("No strong-named assembly has been generated.");
				}
				assemblyBuilder = (AssemblyBuilder)this.StrongNamedModule.Assembly;
				assemblyFileName = this.StrongNamedModuleName;
				fullyQualifiedName = this.StrongNamedModule.FullyQualifiedName;
			}
			else
			{
				if (this.WeakNamedModule == null)
				{
					throw new InvalidOperationException("No weak-named assembly has been generated.");
				}
				assemblyBuilder = (AssemblyBuilder)this.WeakNamedModule.Assembly;
				assemblyFileName = this.WeakNamedModuleName;
				fullyQualifiedName = this.WeakNamedModule.FullyQualifiedName;
			}
			if (File.Exists(fullyQualifiedName))
			{
				File.Delete(fullyQualifiedName);
			}
			assemblyBuilder.Save(assemblyFileName);
		}

		// Token: 0x040000A0 RID: 160
		public static readonly string DEFAULT_FILE_NAME = "CastleDynProxy2.dll";

		// Token: 0x040000A1 RID: 161
		public static readonly string DEFAULT_ASSEMBLY_NAME = "DynamicProxyGenAssembly2";

		// Token: 0x040000A2 RID: 162
		private ModuleBuilder moduleBuilderWithStrongName;

		// Token: 0x040000A3 RID: 163
		private ModuleBuilder moduleBuilder;

		// Token: 0x040000A4 RID: 164
		private string strongAssemblyName;

		// Token: 0x040000A5 RID: 165
		private string weakAssemblyName;

		// Token: 0x040000A6 RID: 166
		private string strongModulePath;

		// Token: 0x040000A7 RID: 167
		private string weakModulePath;

		// Token: 0x040000A8 RID: 168
		private Hashtable typeCache = Hashtable.Synchronized(new Hashtable());

		// Token: 0x040000A9 RID: 169
		private ReaderWriterLock readerWriterLock = new ReaderWriterLock();

		// Token: 0x040000AA RID: 170
		private object _lockobj = new object();

		// Token: 0x040000AB RID: 171
		private bool savePhysicalAssembly;
	}
}
