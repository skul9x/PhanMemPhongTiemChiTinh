using System;
using System.Diagnostics;
using System.Globalization;
using System.Management;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.VisualBasic.CompilerServices;

namespace Microsoft.VisualBasic.Devices
{
	/// <summary>
	///               Provides properties for getting information about the computer's memory, loaded assemblies, name, and operating system.
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x02000025 RID: 37
	[DebuggerTypeProxy(typeof(ComputerInfo.ComputerInfoDebugView))]
	[HostProtection(SecurityAction.LinkDemand, Resources = HostProtectionResource.ExternalProcessMgmt)]
	public class ComputerInfo
	{
		/// <summary>
		///               Initializes a new instance of the <see cref="T:Microsoft.VisualBasic.Devices.ComputerInfo" /> class. 
		///           </summary>
		// Token: 0x06000134 RID: 308 RVA: 0x00006F6C File Offset: 0x00005F6C
		public ComputerInfo()
		{
			this.m_OSManagementObject = null;
			this.m_InternalMemoryStatus = null;
		}

		/// <summary>
		///               Gets the total amount of physical memory for the computer.
		///           </summary>
		/// <returns>
		///               A ULong containing the number of bytes of physical memory for the computer.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000135 RID: 309 RVA: 0x00006F84 File Offset: 0x00005F84
		[CLSCompliant(false)]
		public ulong TotalPhysicalMemory
		{
			get
			{
				return this.MemoryStatus.TotalPhysicalMemory;
			}
		}

		/// <summary>
		///               Gets the total amount of free physical memory for the computer.
		///           </summary>
		/// <returns>
		///               A ULong containing the number of bytes of free physical memory for the computer.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000136 RID: 310 RVA: 0x00006F9C File Offset: 0x00005F9C
		[CLSCompliant(false)]
		public ulong AvailablePhysicalMemory
		{
			get
			{
				return this.MemoryStatus.AvailablePhysicalMemory;
			}
		}

		/// <summary>
		///               Gets the total amount of virtual address space available for the computer.
		///           </summary>
		/// <returns>
		///               A ULong containing the number of bytes of virtual address space available for the computer.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000137 RID: 311 RVA: 0x00006FB4 File Offset: 0x00005FB4
		[CLSCompliant(false)]
		public ulong TotalVirtualMemory
		{
			get
			{
				return this.MemoryStatus.TotalVirtualMemory;
			}
		}

		/// <summary>
		///               Gets the total amount of the computer's free virtual address space.
		///           </summary>
		/// <returns>
		///               A ULong containing the number of bytes of the computer's free virtual address space.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000138 RID: 312 RVA: 0x00006FCC File Offset: 0x00005FCC
		[CLSCompliant(false)]
		public ulong AvailableVirtualMemory
		{
			get
			{
				return this.MemoryStatus.AvailableVirtualMemory;
			}
		}

		/// <summary>
		///               Gets the current UI culture installed with the operating system.
		///           </summary>
		/// <returns>
		///               A <see cref="T:System.Globalization.CultureInfo" /> object represents the UI culture installed on the computer.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000139 RID: 313 RVA: 0x00006FE4 File Offset: 0x00005FE4
		public CultureInfo InstalledUICulture
		{
			get
			{
				return CultureInfo.InstalledUICulture;
			}
		}

		/// <summary>
		///               Gets the full operating system name. 
		///           </summary>
		/// <returns>
		///               A String containing the operating-system name.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" PathDiscovery="*AllFiles*" />
		///   <IPermission class="System.Security.Permissions.RegistryPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x1700004D RID: 77
		// (get) Token: 0x0600013A RID: 314 RVA: 0x00006FF8 File Offset: 0x00005FF8
		public string OSFullName
		{
			get
			{
				string result;
				try
				{
					string propertyName = "Name";
					char value = '|';
					string text = Conversions.ToString(this.OSManagementBaseObject.Properties[propertyName].Value);
					if (text.Contains(Conversions.ToString(value)))
					{
						result = text.Substring(0, text.IndexOf(value));
					}
					else
					{
						result = text;
					}
				}
				catch (COMException ex)
				{
					result = this.OSPlatform;
				}
				return result;
			}
		}

		/// <summary>
		///               Gets the platform identifier for the operating system of the computer.
		///           </summary>
		/// <returns>
		///               A String containing the platform identifier for the operating system of the computer, chosen from the member names of the <see cref="T:System.PlatformID" /> enumeration.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x1700004E RID: 78
		// (get) Token: 0x0600013B RID: 315 RVA: 0x0000706C File Offset: 0x0000606C
		public string OSPlatform
		{
			get
			{
				return Environment.OSVersion.Platform.ToString();
			}
		}

		/// <summary>
		///               Gets the version of the computer's operating system.
		///           </summary>
		/// <returns>
		///               A String containing the current version number of the operating system.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x1700004F RID: 79
		// (get) Token: 0x0600013C RID: 316 RVA: 0x00007090 File Offset: 0x00006090
		public string OSVersion
		{
			get
			{
				return Environment.OSVersion.Version.ToString();
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x0600013D RID: 317 RVA: 0x000070AC File Offset: 0x000060AC
		private ComputerInfo.InternalMemoryStatus MemoryStatus
		{
			get
			{
				if (this.m_InternalMemoryStatus == null)
				{
					this.m_InternalMemoryStatus = new ComputerInfo.InternalMemoryStatus();
				}
				return this.m_InternalMemoryStatus;
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x0600013E RID: 318 RVA: 0x000070D4 File Offset: 0x000060D4
		private ManagementBaseObject OSManagementBaseObject
		{
			get
			{
				string queryOrClassName = "Win32_OperatingSystem";
				if (this.m_OSManagementObject == null)
				{
					SelectQuery query = new SelectQuery(queryOrClassName);
					ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher(query);
					ManagementObjectCollection managementObjectCollection = managementObjectSearcher.Get();
					if (managementObjectCollection.Count <= 0)
					{
						throw ExceptionUtils.GetInvalidOperationException("DiagnosticInfo_FullOSName", new string[0]);
					}
					ManagementObjectCollection.ManagementObjectEnumerator enumerator = managementObjectCollection.GetEnumerator();
					enumerator.MoveNext();
					this.m_OSManagementObject = enumerator.Current;
				}
				return this.m_OSManagementObject;
			}
		}

		// Token: 0x040000FC RID: 252
		private ManagementBaseObject m_OSManagementObject;

		// Token: 0x040000FD RID: 253
		private ComputerInfo.InternalMemoryStatus m_InternalMemoryStatus;

		// Token: 0x02000026 RID: 38
		internal sealed class ComputerInfoDebugView
		{
			// Token: 0x0600013F RID: 319 RVA: 0x00007148 File Offset: 0x00006148
			public ComputerInfoDebugView(ComputerInfo RealClass)
			{
				this.m_InstanceBeingWatched = RealClass;
			}

			// Token: 0x17000052 RID: 82
			// (get) Token: 0x06000140 RID: 320 RVA: 0x00007158 File Offset: 0x00006158
			[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
			public ulong TotalPhysicalMemory
			{
				get
				{
					return this.m_InstanceBeingWatched.TotalPhysicalMemory;
				}
			}

			// Token: 0x17000053 RID: 83
			// (get) Token: 0x06000141 RID: 321 RVA: 0x00007170 File Offset: 0x00006170
			[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
			public ulong AvailablePhysicalMemory
			{
				get
				{
					return this.m_InstanceBeingWatched.AvailablePhysicalMemory;
				}
			}

			// Token: 0x17000054 RID: 84
			// (get) Token: 0x06000142 RID: 322 RVA: 0x00007188 File Offset: 0x00006188
			[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
			public ulong TotalVirtualMemory
			{
				get
				{
					return this.m_InstanceBeingWatched.TotalVirtualMemory;
				}
			}

			// Token: 0x17000055 RID: 85
			// (get) Token: 0x06000143 RID: 323 RVA: 0x000071A0 File Offset: 0x000061A0
			[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
			public ulong AvailableVirtualMemory
			{
				get
				{
					return this.m_InstanceBeingWatched.AvailableVirtualMemory;
				}
			}

			// Token: 0x17000056 RID: 86
			// (get) Token: 0x06000144 RID: 324 RVA: 0x000071B8 File Offset: 0x000061B8
			[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
			public CultureInfo InstalledUICulture
			{
				get
				{
					return this.m_InstanceBeingWatched.InstalledUICulture;
				}
			}

			// Token: 0x17000057 RID: 87
			// (get) Token: 0x06000145 RID: 325 RVA: 0x000071D0 File Offset: 0x000061D0
			[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
			public string OSPlatform
			{
				get
				{
					return this.m_InstanceBeingWatched.OSPlatform;
				}
			}

			// Token: 0x17000058 RID: 88
			// (get) Token: 0x06000146 RID: 326 RVA: 0x000071E8 File Offset: 0x000061E8
			[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
			public string OSVersion
			{
				get
				{
					return this.m_InstanceBeingWatched.OSVersion;
				}
			}

			// Token: 0x040000FE RID: 254
			[DebuggerBrowsable(DebuggerBrowsableState.Never)]
			private ComputerInfo m_InstanceBeingWatched;
		}

		// Token: 0x02000027 RID: 39
		private class InternalMemoryStatus
		{
			// Token: 0x06000147 RID: 327 RVA: 0x00007200 File Offset: 0x00006200
			public InternalMemoryStatus()
			{
				this.m_IsOldOS = (Environment.OSVersion.Version.Major < 5);
			}

			// Token: 0x17000059 RID: 89
			// (get) Token: 0x06000148 RID: 328 RVA: 0x00007220 File Offset: 0x00006220
			internal ulong TotalPhysicalMemory
			{
				get
				{
					this.Refresh();
					if (this.m_IsOldOS)
					{
						return (ulong)this.m_MemoryStatus.dwTotalPhys;
					}
					return this.m_MemoryStatusEx.ullTotalPhys;
				}
			}

			// Token: 0x1700005A RID: 90
			// (get) Token: 0x06000149 RID: 329 RVA: 0x00007254 File Offset: 0x00006254
			internal ulong AvailablePhysicalMemory
			{
				get
				{
					this.Refresh();
					if (this.m_IsOldOS)
					{
						return (ulong)this.m_MemoryStatus.dwAvailPhys;
					}
					return this.m_MemoryStatusEx.ullAvailPhys;
				}
			}

			// Token: 0x1700005B RID: 91
			// (get) Token: 0x0600014A RID: 330 RVA: 0x00007288 File Offset: 0x00006288
			internal ulong TotalVirtualMemory
			{
				get
				{
					this.Refresh();
					if (this.m_IsOldOS)
					{
						return (ulong)this.m_MemoryStatus.dwTotalVirtual;
					}
					return this.m_MemoryStatusEx.ullTotalVirtual;
				}
			}

			// Token: 0x1700005C RID: 92
			// (get) Token: 0x0600014B RID: 331 RVA: 0x000072BC File Offset: 0x000062BC
			internal ulong AvailableVirtualMemory
			{
				get
				{
					this.Refresh();
					if (this.m_IsOldOS)
					{
						return (ulong)this.m_MemoryStatus.dwAvailVirtual;
					}
					return this.m_MemoryStatusEx.ullAvailVirtual;
				}
			}

			// Token: 0x0600014C RID: 332 RVA: 0x000072F0 File Offset: 0x000062F0
			private void Refresh()
			{
				if (this.m_IsOldOS)
				{
					this.m_MemoryStatus = default(NativeMethods.MEMORYSTATUS);
					NativeMethods.GlobalMemoryStatus(ref this.m_MemoryStatus);
				}
				else
				{
					this.m_MemoryStatusEx = default(NativeMethods.MEMORYSTATUSEX);
					this.m_MemoryStatusEx.Init();
					if (!NativeMethods.GlobalMemoryStatusEx(ref this.m_MemoryStatusEx))
					{
						throw ExceptionUtils.GetWin32Exception("DiagnosticInfo_Memory", new string[0]);
					}
				}
			}

			// Token: 0x040000FF RID: 255
			private bool m_IsOldOS;

			// Token: 0x04000100 RID: 256
			private NativeMethods.MEMORYSTATUS m_MemoryStatus;

			// Token: 0x04000101 RID: 257
			private NativeMethods.MEMORYSTATUSEX m_MemoryStatusEx;
		}
	}
}
