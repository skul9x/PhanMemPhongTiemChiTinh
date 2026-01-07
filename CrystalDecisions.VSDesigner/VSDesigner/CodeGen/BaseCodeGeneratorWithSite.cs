using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Runtime.InteropServices;
using CrystalDecisions.Shared;
using EnvDTE;
using Microsoft.VisualStudio.Designer.Interfaces;
using Microsoft.VisualStudio.OLE.Interop;
using Microsoft.Win32;
using VSLangProj;

namespace CrystalDecisions.VSDesigner.CodeGen
{
	// Token: 0x02000008 RID: 8
	public abstract class BaseCodeGeneratorWithSite : BaseCodeGenerator, IObjectWithSite
	{
		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000036 RID: 54 RVA: 0x0000302C File Offset: 0x0000202C
		// (set) Token: 0x06000037 RID: 55 RVA: 0x00003084 File Offset: 0x00002084
		public virtual CodeDomProvider CodeProvider
		{
			get
			{
				if (this.codeDomProvider == null)
				{
					IVSMDCodeDomProvider ivsmdcodeDomProvider = (IVSMDCodeDomProvider)this.GetService(BaseCodeGeneratorWithSite.CodeDomServiceGuid);
					if (ivsmdcodeDomProvider != null)
					{
						this.codeDomProvider = (CodeDomProvider)ivsmdcodeDomProvider.CodeDomProvider;
					}
				}
				return this.codeDomProvider;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException();
				}
				this.codeDomProvider = value;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000038 RID: 56 RVA: 0x000030AC File Offset: 0x000020AC
		private ServiceProvider SiteServiceProvider
		{
			get
			{
				if (this.serviceProvider == null)
				{
					IServiceProvider sp = this.site as IServiceProvider;
					this.serviceProvider = new ServiceProvider(sp);
				}
				return this.serviceProvider;
			}
		}

		// Token: 0x06000039 RID: 57 RVA: 0x000030F0 File Offset: 0x000020F0
		public object GetService(Guid serviceGuid)
		{
			return this.SiteServiceProvider.GetService(serviceGuid);
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00003110 File Offset: 0x00002110
		public object GetService(Type serviceType)
		{
			return this.SiteServiceProvider.GetService(serviceType);
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00003130 File Offset: 0x00002130
		public override string GetDefaultExtension()
		{
			CodeDomProvider codeProvider = this.CodeProvider;
			string text = codeProvider.FileExtension;
			if (text != null && text.Length > 0)
			{
				if (text[0] != '.')
				{
					text = "." + text;
				}
			}
			return text;
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00003188 File Offset: 0x00002188
		public virtual ICodeGenerator GetCodeWriter()
		{
			CodeDomProvider codeProvider = this.CodeProvider;
			if (codeProvider == null)
			{
				throw new CrystalReportsException("Unable to get CodeDOMProvider from Service Provider.");
			}
			return codeProvider.CreateGenerator();
		}

		// Token: 0x0600003D RID: 61 RVA: 0x000031C0 File Offset: 0x000021C0
		public virtual void SetSite(object pUnkSite)
		{
			try
			{
				if (this.site != null && Marshal.IsComObject(this.site))
				{
					Marshal.ReleaseComObject(this.site);
				}
			}
			catch (Exception ex)
			{
			}
			this.site = pUnkSite;
			this.codeDomProvider = null;
			this.serviceProvider = null;
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00003228 File Offset: 0x00002228
		private string GetDLLNames(string[] DLLToAdd)
		{
			string result;
			if (DLLToAdd == null || DLLToAdd.Length == 0)
			{
				result = string.Empty;
			}
			else
			{
				string text = DLLToAdd[0];
				for (int i = 1; i < DLLToAdd.Length; i++)
				{
					text = VSShellSys.GetString("CombineTwoItems", new object[]
					{
						text,
						DLLToAdd[i]
					});
				}
				result = text;
			}
			return result;
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00003290 File Offset: 0x00002290
		public void AddReferenceDLLToProject(string[] referenceDLL)
		{
			if (referenceDLL.Length != 0)
			{
				object service = this.GetService(typeof(ProjectItem));
				if (service == null)
				{
					string @string = VSShellSys.GetString("CG_AddDLLFailed", new object[]
					{
						this.GetDLLNames(referenceDLL)
					});
					this.GeneratorErrorCallback(false, 1, @string, 0, 0);
				}
				else
				{
					Project containingProject = ((ProjectItem)service).ContainingProject;
					if (containingProject == null)
					{
						string @string = VSShellSys.GetString("CG_AddDLLFailed", new object[]
						{
							this.GetDLLNames(referenceDLL)
						});
						this.GeneratorErrorCallback(false, 1, @string, 0, 0);
					}
					else
					{
						VSProject vsproject = containingProject.Object as VSProject;
						if (vsproject == null)
						{
							string @string = VSShellSys.GetString("CG_AddDLLFailed", new object[]
							{
								this.GetDLLNames(referenceDLL)
							});
							this.GeneratorErrorCallback(false, 1, @string, 0, 0);
						}
						else
						{
							this.EnsureCorrectManagedDirInRefPath(containingProject);
							try
							{
								for (int i = 0; i < referenceDLL.Length; i++)
								{
									vsproject.References.Add(referenceDLL[i]);
								}
							}
							catch (Exception ex)
							{
								string @string = VSShellSys.GetString("CG_AddDLLFailed_Exception", new object[]
								{
									this.GetDLLNames(referenceDLL),
									ex.Message
								});
								this.GeneratorErrorCallback(false, 1, @string, 0, 0);
							}
							catch
							{
								string @string = VSShellSys.GetString("CG_AddDLLFailed_Exception", new object[]
								{
									this.GetDLLNames(referenceDLL),
									"Non-CLS Exception"
								});
								this.GeneratorErrorCallback(false, 1, @string, 0, 0);
							}
						}
					}
				}
			}
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00003464 File Offset: 0x00002464
		private void EnsureCorrectManagedDirInRefPath(Project proj)
		{
			try
			{
				RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("Software\\Microsoft\\VisualStudio\\9.0");
				string str = (string)registryKey.GetValue("CLR Version");
				string name = "Software\\Microsoft\\.NETFramework\\" + str + "\\AssemblyFoldersEx\\Crystal2007.NET";
				RegistryKey registryKey2 = Registry.LocalMachine.OpenSubKey(name);
				string text = (string)registryKey2.GetValue("");
				string text2 = (string)proj.Properties.Item("ReferencePath").Value;
				if (text2.ToLower().IndexOf(text.ToLower()) < 0)
				{
					text2 = text + text2;
					proj.Properties.Item("ReferencePath").Value = text2;
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000041 RID: 65 RVA: 0x0000353C File Offset: 0x0000253C
		public void GetSite(ref Guid riid, out IntPtr ppvSite)
		{
			if (this.site == null)
			{
				throw new Win32Exception(-2147467259);
			}
			IntPtr iunknownForObject = Marshal.GetIUnknownForObject(this.site);
			ppvSite = IntPtr.Zero;
			Marshal.QueryInterface(iunknownForObject, ref riid, out ppvSite);
			if (ppvSite == IntPtr.Zero)
			{
				throw new Win32Exception(-2147467262);
			}
		}

		// Token: 0x040000DE RID: 222
		private object site = null;

		// Token: 0x040000DF RID: 223
		private CodeDomProvider codeDomProvider = null;

		// Token: 0x040000E0 RID: 224
		private static Guid CodeDomInterfaceGuid = new Guid("{73E59688-C7C4-4a85-AF64-A538754784C5}");

		// Token: 0x040000E1 RID: 225
		private static Guid CodeDomServiceGuid = BaseCodeGeneratorWithSite.CodeDomInterfaceGuid;

		// Token: 0x040000E2 RID: 226
		private ServiceProvider serviceProvider = null;
	}
}
