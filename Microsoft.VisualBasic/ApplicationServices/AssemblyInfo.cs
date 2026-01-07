using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.VisualBasic.CompilerServices;

namespace Microsoft.VisualBasic.ApplicationServices
{
	/// <summary>
	///               Provides properties for getting the information about the application, such as the version number, description, loaded assemblies, and so on.
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x02000003 RID: 3
	[HostProtection(SecurityAction.LinkDemand, Resources = HostProtectionResource.ExternalProcessMgmt)]
	public class AssemblyInfo
	{
		/// <summary>
		///               Initializes a new instance of the <see cref="T:Microsoft.VisualBasic.ApplicationServices.AssemblyInfo" /> class with the specified assembly information. 
		///           </summary>
		/// <param name="currentAssembly">
		///   <see cref="T:System.Reflection.Assembly" />. The assembly for which to obtain the information.
		///           </param>
		// Token: 0x06000009 RID: 9 RVA: 0x00002144 File Offset: 0x00001144
		public AssemblyInfo(Assembly currentAssembly)
		{
			this.m_Description = null;
			this.m_Title = null;
			this.m_ProductName = null;
			this.m_CompanyName = null;
			this.m_Trademark = null;
			this.m_Copyright = null;
			if (currentAssembly == null)
			{
				throw ExceptionUtils.GetArgumentNullException("CurrentAssembly");
			}
			this.m_Assembly = currentAssembly;
		}

		/// <summary>
		///               Gets the description associated with the application.
		///           </summary>
		/// <returns>
		///               A String containing the description associated with the application.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600000A RID: 10 RVA: 0x00002198 File Offset: 0x00001198
		public string Description
		{
			get
			{
				if (this.m_Description == null)
				{
					AssemblyDescriptionAttribute assemblyDescriptionAttribute = (AssemblyDescriptionAttribute)this.GetAttribute(typeof(AssemblyDescriptionAttribute));
					if (assemblyDescriptionAttribute == null)
					{
						this.m_Description = "";
					}
					else
					{
						this.m_Description = assemblyDescriptionAttribute.Description;
					}
				}
				return this.m_Description;
			}
		}

		/// <summary>
		///               Gets the company name associated with the application.
		///           </summary>
		/// <returns>
		///               A String that contains the company name associated with the application.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600000B RID: 11 RVA: 0x000021E8 File Offset: 0x000011E8
		public string CompanyName
		{
			get
			{
				if (this.m_CompanyName == null)
				{
					AssemblyCompanyAttribute assemblyCompanyAttribute = (AssemblyCompanyAttribute)this.GetAttribute(typeof(AssemblyCompanyAttribute));
					if (assemblyCompanyAttribute == null)
					{
						this.m_CompanyName = "";
					}
					else
					{
						this.m_CompanyName = assemblyCompanyAttribute.Company;
					}
				}
				return this.m_CompanyName;
			}
		}

		/// <summary>
		///               Gets the title associated with the application.
		///           </summary>
		/// <returns>
		///               A String containing the <see cref="T:System.Reflection.AssemblyTitleAttribute" /> associated with the application.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600000C RID: 12 RVA: 0x00002238 File Offset: 0x00001238
		public string Title
		{
			get
			{
				if (this.m_Title == null)
				{
					AssemblyTitleAttribute assemblyTitleAttribute = (AssemblyTitleAttribute)this.GetAttribute(typeof(AssemblyTitleAttribute));
					if (assemblyTitleAttribute == null)
					{
						this.m_Title = "";
					}
					else
					{
						this.m_Title = assemblyTitleAttribute.Title;
					}
				}
				return this.m_Title;
			}
		}

		/// <summary>
		///               Gets the copyright notice associated with the application.
		///           </summary>
		/// <returns>
		///               A String containing the copyright notice associated with the application.
		///           </returns>
		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600000D RID: 13 RVA: 0x00002288 File Offset: 0x00001288
		public string Copyright
		{
			get
			{
				if (this.m_Copyright == null)
				{
					AssemblyCopyrightAttribute assemblyCopyrightAttribute = (AssemblyCopyrightAttribute)this.GetAttribute(typeof(AssemblyCopyrightAttribute));
					if (assemblyCopyrightAttribute == null)
					{
						this.m_Copyright = "";
					}
					else
					{
						this.m_Copyright = assemblyCopyrightAttribute.Copyright;
					}
				}
				return this.m_Copyright;
			}
		}

		/// <summary>
		///               Gets the trademark notice associated with the application.
		///           </summary>
		/// <returns>
		///               A String containing the trademark notice associated with the application.
		///           </returns>
		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600000E RID: 14 RVA: 0x000022D8 File Offset: 0x000012D8
		public string Trademark
		{
			get
			{
				if (this.m_Trademark == null)
				{
					AssemblyTrademarkAttribute assemblyTrademarkAttribute = (AssemblyTrademarkAttribute)this.GetAttribute(typeof(AssemblyTrademarkAttribute));
					if (assemblyTrademarkAttribute == null)
					{
						this.m_Trademark = "";
					}
					else
					{
						this.m_Trademark = assemblyTrademarkAttribute.Trademark;
					}
				}
				return this.m_Trademark;
			}
		}

		/// <summary>
		///               Gets the product name associated with the application.
		///           </summary>
		/// <returns>
		///               A String containing the product name associated with the application.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600000F RID: 15 RVA: 0x00002328 File Offset: 0x00001328
		public string ProductName
		{
			get
			{
				if (this.m_ProductName == null)
				{
					AssemblyProductAttribute assemblyProductAttribute = (AssemblyProductAttribute)this.GetAttribute(typeof(AssemblyProductAttribute));
					if (assemblyProductAttribute == null)
					{
						this.m_ProductName = "";
					}
					else
					{
						this.m_ProductName = assemblyProductAttribute.Product;
					}
				}
				return this.m_ProductName;
			}
		}

		/// <summary>
		///               Gets the version number of the application.
		///           </summary>
		/// <returns>
		///               A <see cref="T:System.Version" /> object containing the version number of the application.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000010 RID: 16 RVA: 0x00002378 File Offset: 0x00001378
		public Version Version
		{
			get
			{
				return this.m_Assembly.GetName().Version;
			}
		}

		/// <summary>
		///               Gets the name, without the extension, of the assembly file for the application.
		///           </summary>
		/// <returns>
		///               A String containing the file name.
		///           </returns>
		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000011 RID: 17 RVA: 0x00002398 File Offset: 0x00001398
		public string AssemblyName
		{
			get
			{
				return this.m_Assembly.GetName().Name;
			}
		}

		/// <summary>
		///               Gets the directory where the application is stored.
		///           </summary>
		/// <returns>
		///               A String that contains the directory where the application is stored.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000012 RID: 18 RVA: 0x000023B8 File Offset: 0x000013B8
		public string DirectoryPath
		{
			get
			{
				return Path.GetDirectoryName(this.m_Assembly.Location);
			}
		}

		/// <summary>
		///               Gets a collection of all assemblies loaded by the application.
		///           </summary>
		/// <returns>
		///               A <see cref="T:System.Collections.ObjectModel.ReadOnlyCollection`1" /> of <see cref="T:System.Reflection.Assembly" /> containing all the assemblies loaded by the application.
		///           </returns>
		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000013 RID: 19 RVA: 0x000023D8 File Offset: 0x000013D8
		public ReadOnlyCollection<Assembly> LoadedAssemblies
		{
			get
			{
				Collection<Assembly> collection = new Collection<Assembly>();
				foreach (Assembly item in AppDomain.CurrentDomain.GetAssemblies())
				{
					collection.Add(item);
				}
				return new ReadOnlyCollection<Assembly>(collection);
			}
		}

		/// <summary>
		///               Gets the current stack-trace information.
		///           </summary>
		/// <returns>
		///               A String containing the current stack-trace information. The return value can be <see cref="F:System.String.Empty" />.
		///           </returns>
		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000014 RID: 20 RVA: 0x00002418 File Offset: 0x00001418
		public string StackTrace
		{
			get
			{
				return Environment.StackTrace;
			}
		}

		/// <summary>
		///               Gets the amount of physical memory mapped to the process context.
		///           </summary>
		/// <returns>
		///               A Long containing the number of bytes of physical memory mapped to the process context.
		///           </returns>
		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000015 RID: 21 RVA: 0x0000242C File Offset: 0x0000142C
		public long WorkingSet
		{
			get
			{
				return Environment.WorkingSet;
			}
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002440 File Offset: 0x00001440
		private object GetAttribute(Type AttributeType)
		{
			object[] customAttributes = this.m_Assembly.GetCustomAttributes(AttributeType, true);
			if (customAttributes.Length == 0)
			{
				return null;
			}
			return customAttributes[0];
		}

		// Token: 0x04000003 RID: 3
		private Assembly m_Assembly;

		// Token: 0x04000004 RID: 4
		private string m_Description;

		// Token: 0x04000005 RID: 5
		private string m_Title;

		// Token: 0x04000006 RID: 6
		private string m_ProductName;

		// Token: 0x04000007 RID: 7
		private string m_CompanyName;

		// Token: 0x04000008 RID: 8
		private string m_Trademark;

		// Token: 0x04000009 RID: 9
		private string m_Copyright;
	}
}
