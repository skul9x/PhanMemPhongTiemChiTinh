using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Deployment.Application;
using System.Security.Permissions;

namespace Microsoft.VisualBasic.ApplicationServices
{
	/// <summary>
	///               Provides properties, methods, and events related to the current application.
	///           </summary>
	// Token: 0x02000004 RID: 4
	[HostProtection(SecurityAction.LinkDemand, Resources = HostProtectionResource.ExternalProcessMgmt)]
	public class ConsoleApplicationBase : ApplicationBase
	{
		/// <summary>
		///               Gets a collection containing the command-line arguments as strings for the current application.
		///           </summary>
		/// <returns>
		///               A <see cref="T:System.Collections.ObjectModel.ReadOnlyCollection`1" /> of String, containing the command-line arguments as strings for the current application.
		///           </returns>
		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000018 RID: 24 RVA: 0x00002470 File Offset: 0x00001470
		public ReadOnlyCollection<string> CommandLineArgs
		{
			get
			{
				checked
				{
					if (this.m_CommandLineArgs == null)
					{
						string[] commandLineArgs = Environment.GetCommandLineArgs();
						if (commandLineArgs.GetLength(0) >= 2)
						{
							string[] array = new string[commandLineArgs.GetLength(0) - 2 + 1];
							Array.Copy(commandLineArgs, 1, array, 0, commandLineArgs.GetLength(0) - 1);
							this.m_CommandLineArgs = new ReadOnlyCollection<string>(array);
						}
						else
						{
							this.m_CommandLineArgs = new ReadOnlyCollection<string>(new string[0]);
						}
					}
					return this.m_CommandLineArgs;
				}
			}
		}

		/// <summary>
		///               Gets the current application's ClickOnce deployment object, which provides support for updating the current deployment programmatically and support for the on-demand download of files.
		///           </summary>
		/// <returns>
		///               Returns the <see cref="T:System.Deployment.Application.ApplicationDeployment" /> object for the application's ClickOnce deployment.
		///           </returns>
		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000019 RID: 25 RVA: 0x000024E0 File Offset: 0x000014E0
		public ApplicationDeployment Deployment
		{
			get
			{
				return ApplicationDeployment.CurrentDeployment;
			}
		}

		/// <summary>
		///               Gets a Boolean that represents whether the application was deployed from a network using ClickOnce.
		///           </summary>
		/// <returns>
		///               A Boolean that represents whether the application was deployed from a network. The value is True if the current application was deployed from a network; otherwise the value is False.
		///           </returns>
		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600001A RID: 26 RVA: 0x000024F4 File Offset: 0x000014F4
		public bool IsNetworkDeployed
		{
			get
			{
				return ApplicationDeployment.IsNetworkDeployed;
			}
		}

		/// <summary>
		///               Sets the values to use as the current application's command-line arguments.
		///           </summary>
		/// <returns>
		///               A <see cref="T:System.Collections.ObjectModel.ReadOnlyCollection`1" /> of String, containing the strings to use as the command-line arguments for the current application.
		///           </returns>
		// Token: 0x17000014 RID: 20
		// (set) Token: 0x0600001B RID: 27 RVA: 0x00002508 File Offset: 0x00001508
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected ReadOnlyCollection<string> InternalCommandLine
		{
			set
			{
				this.m_CommandLineArgs = value;
			}
		}

		// Token: 0x0400000A RID: 10
		private ReadOnlyCollection<string> m_CommandLineArgs;
	}
}
