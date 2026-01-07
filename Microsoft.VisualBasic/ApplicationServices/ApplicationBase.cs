using System;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using System.Threading;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.VisualBasic.Logging;

namespace Microsoft.VisualBasic.ApplicationServices
{
	/// <summary>
	///               Provides properties, methods, and events related to the current application.
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x02000002 RID: 2
	[HostProtection(SecurityAction.LinkDemand, Resources = HostProtectionResource.ExternalProcessMgmt)]
	public class ApplicationBase
	{
		/// <summary>
		///               Returns the value of the specified environment variable.
		///           </summary>
		/// <returns>
		///               A String containing the value of the environment variable with the name <paramref name="name" />.
		///           </returns>
		/// <param name="name">
		///               A String containing the name of the environment variable.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x06000002 RID: 2 RVA: 0x00002058 File Offset: 0x00001058
		public string GetEnvironmentVariable(string name)
		{
			string environmentVariable = Environment.GetEnvironmentVariable(name);
			if (environmentVariable == null)
			{
				throw ExceptionUtils.GetArgumentExceptionWithArgName("name", "EnvVarNotFound_Name", new string[]
				{
					name
				});
			}
			return environmentVariable;
		}

		/// <summary>
		///               Gets an object that provides properties and methods for writing event and exception information to the application's log listeners. 
		///           </summary>
		/// <returns>
		///               This property returns the My.Application.Log object for the current application.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000003 RID: 3 RVA: 0x0000208C File Offset: 0x0000108C
		public Log Log
		{
			get
			{
				if (this.m_Log == null)
				{
					this.m_Log = new Log();
				}
				return this.m_Log;
			}
		}

		/// <summary>
		///               Gets an object that provides properties for getting information about the application's assembly, such as the version number, description, and so on. 
		///           </summary>
		/// <returns>
		///               This property returns the My.Application.Info object for the current application.
		///           </returns>
		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000004 RID: 4 RVA: 0x000020B4 File Offset: 0x000010B4
		public AssemblyInfo Info
		{
			[HostProtection(SecurityAction.LinkDemand, Resources = HostProtectionResource.ExternalProcessMgmt)]
			get
			{
				if (this.m_Info == null)
				{
					Assembly assembly = Assembly.GetEntryAssembly();
					if (assembly == null)
					{
						assembly = Assembly.GetCallingAssembly();
					}
					this.m_Info = new AssemblyInfo(assembly);
				}
				return this.m_Info;
			}
		}

		/// <summary>
		///               Gets the culture that the current thread uses for string manipulation and string formatting.
		///           </summary>
		/// <returns>
		///               Returns a <see cref="T:System.Globalization.CultureInfo" /> object that represents the culture the current thread uses for string manipulation and string formatting.
		///           </returns>
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000005 RID: 5 RVA: 0x000020EC File Offset: 0x000010EC
		public CultureInfo Culture
		{
			get
			{
				return Thread.CurrentThread.CurrentCulture;
			}
		}

		/// <summary>
		///               Gets the culture that the current thread uses for retrieving culture-specific resources.
		///           </summary>
		/// <returns>
		///               Returns a <see cref="T:System.Globalization.CultureInfo" /> object that represents the culture that the current thread uses for retrieving culture-specific resources.
		///           </returns>
		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000006 RID: 6 RVA: 0x00002104 File Offset: 0x00001104
		public CultureInfo UICulture
		{
			get
			{
				return Thread.CurrentThread.CurrentUICulture;
			}
		}

		/// <summary>
		///               Changes the culture used by the current thread for string manipulation and for string formatting.
		///           </summary>
		/// <param name="cultureName">String. Name of the culture as a string. For a list of possible names, see <see cref="T:System.Globalization.CultureInfo" />.
		///           </param>
		// Token: 0x06000007 RID: 7 RVA: 0x0000211C File Offset: 0x0000111C
		[HostProtection(SecurityAction.LinkDemand, Resources = HostProtectionResource.ExternalProcessMgmt)]
		public void ChangeCulture(string cultureName)
		{
			Thread.CurrentThread.CurrentCulture = new CultureInfo(cultureName);
		}

		/// <summary>
		///               Changes the culture that the current thread uses for retrieving culture-specific resources.
		///           </summary>
		/// <param name="cultureName">String. Name of the culture as a string. For a list of possible names, see <see cref="T:System.Globalization.CultureInfo" />.
		///           </param>
		// Token: 0x06000008 RID: 8 RVA: 0x00002130 File Offset: 0x00001130
		public void ChangeUICulture(string cultureName)
		{
			Thread.CurrentThread.CurrentUICulture = new CultureInfo(cultureName);
		}

		// Token: 0x04000001 RID: 1
		private Log m_Log;

		// Token: 0x04000002 RID: 2
		private AssemblyInfo m_Info;
	}
}
