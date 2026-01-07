using System;
using System.Security.Permissions;
using Microsoft.VisualBasic.MyServices;

namespace Microsoft.VisualBasic.Devices
{
	/// <summary>
	///               Provides properties for manipulating computer components such as audio, the clock, the keyboard, the file system, and so on.
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x0200002F RID: 47
	[HostProtection(SecurityAction.LinkDemand, Resources = HostProtectionResource.ExternalProcessMgmt)]
	public class ServerComputer
	{
		/// <summary>
		///               Gets an object that provides properties for accessing the current local time and Universal Coordinated Time (the equivalent to Greenwich Mean Time) from the system clock.
		///           </summary>
		/// <returns>
		///               This property returns the My.Computer.Clock object for the computer.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x1700006C RID: 108
		// (get) Token: 0x0600018F RID: 399 RVA: 0x00007F94 File Offset: 0x00006F94
		public Clock Clock
		{
			get
			{
				if (ServerComputer.m_Clock != null)
				{
					return ServerComputer.m_Clock;
				}
				ServerComputer.m_Clock = new Clock();
				return ServerComputer.m_Clock;
			}
		}

		/// <summary>
		///               Gets an object that provides properties and methods for working with drives, files, and directories.
		///           </summary>
		/// <returns>
		///               This property returns the My.Computer.FileSystem Object for the computer.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000190 RID: 400 RVA: 0x00007FC0 File Offset: 0x00006FC0
		public FileSystemProxy FileSystem
		{
			get
			{
				if (this.m_FileIO == null)
				{
					this.m_FileIO = new FileSystemProxy();
				}
				return this.m_FileIO;
			}
		}

		/// <summary>
		///               Gets an object that provides properties for getting information about the computer's memory, loaded assemblies, name, and operating system.
		///           </summary>
		/// <returns>
		///               This property returns the My.Computer.Info object for the computer.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x1700006E RID: 110
		// (get) Token: 0x06000191 RID: 401 RVA: 0x00007FE8 File Offset: 0x00006FE8
		public ComputerInfo Info
		{
			get
			{
				if (this.m_ComputerInfo == null)
				{
					this.m_ComputerInfo = new ComputerInfo();
				}
				return this.m_ComputerInfo;
			}
		}

		/// <summary>
		///               Gets an object that provides a property and methods for interacting with the network to which the computer is connected.
		///           </summary>
		/// <returns>
		///               This property returns the My.Computer.Network Object for the computer.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" PathDiscovery="*AllFiles*" />
		///   <IPermission class="System.Security.Permissions.RegistryPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		///   <IPermission class="System.Net.NetworkInformation.NetworkInformationPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Access="Read" />
		/// </PermissionSet>
		// Token: 0x1700006F RID: 111
		// (get) Token: 0x06000192 RID: 402 RVA: 0x00008010 File Offset: 0x00007010
		public Network Network
		{
			get
			{
				if (this.m_Network != null)
				{
					return this.m_Network;
				}
				this.m_Network = new Network();
				return this.m_Network;
			}
		}

		/// <summary>
		///               Gets the computer name.
		///           </summary>
		/// <returns>
		///               A String containing the name of the computer.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Read="COMPUTERNAME" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000193 RID: 403 RVA: 0x00008040 File Offset: 0x00007040
		public string Name
		{
			get
			{
				return Environment.MachineName;
			}
		}

		/// <summary>
		///               Gets an object that provides properties and methods for manipulating the registry.
		///           </summary>
		/// <returns>
		///               This property returns the My.Computer.Registry Object for the computer.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000194 RID: 404 RVA: 0x00008054 File Offset: 0x00007054
		public RegistryProxy Registry
		{
			get
			{
				if (this.m_RegistryInstance != null)
				{
					return this.m_RegistryInstance;
				}
				this.m_RegistryInstance = new RegistryProxy();
				return this.m_RegistryInstance;
			}
		}

		// Token: 0x04000110 RID: 272
		private ComputerInfo m_ComputerInfo;

		// Token: 0x04000111 RID: 273
		private FileSystemProxy m_FileIO;

		// Token: 0x04000112 RID: 274
		private Network m_Network;

		// Token: 0x04000113 RID: 275
		private RegistryProxy m_RegistryInstance;

		// Token: 0x04000114 RID: 276
		private static Clock m_Clock;
	}
}
