using System;
using System.ComponentModel;
using System.Security.Permissions;
using Microsoft.Win32;

namespace Microsoft.VisualBasic.MyServices
{
	/// <summary>
	///               Provides properties and methods for manipulating the registry.
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x020000E2 RID: 226
	[EditorBrowsable(EditorBrowsableState.Never)]
	[HostProtection(SecurityAction.LinkDemand, Resources = HostProtectionResource.ExternalProcessMgmt)]
	public class RegistryProxy
	{
		/// <summary>
		///               Returns a <see cref="T:Microsoft.Win32.RegistryKey" /> type which provides access to HKEY_CURRENT_USER.
		///           </summary>
		/// <returns>
		///   <see cref="T:Microsoft.Win32.RegistryKey" />
		/// </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x060008AD RID: 2221 RVA: 0x0003EB5C File Offset: 0x0003DB5C
		public RegistryKey CurrentUser
		{
			get
			{
				return Registry.CurrentUser;
			}
		}

		/// <summary>
		///               Returns a <see cref="T:Microsoft.Win32.RegistryKey" /> type, which provides access to HKEY_LOCAL_MACHINE.
		///           </summary>
		/// <returns>
		///   <see cref="T:Microsoft.Win32.RegistryKey" />
		/// </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x060008AE RID: 2222 RVA: 0x0003EB70 File Offset: 0x0003DB70
		public RegistryKey LocalMachine
		{
			get
			{
				return Registry.LocalMachine;
			}
		}

		/// <summary>
		///               Returns a <see cref="T:Microsoft.Win32.RegistryKey" /> type which provides access to HKEY_CLASSES_ROOT.
		///           </summary>
		/// <returns>
		///   <see cref="T:Microsoft.Win32.RegistryKey" />
		/// </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x060008AF RID: 2223 RVA: 0x0003EB84 File Offset: 0x0003DB84
		public RegistryKey ClassesRoot
		{
			get
			{
				return Registry.ClassesRoot;
			}
		}

		/// <summary>
		///               Returns a <see cref="T:Microsoft.Win32.RegistryKey" /> type, which provides access to HKEY_USERS.
		///           </summary>
		/// <returns>
		///   <see cref="T:Microsoft.Win32.RegistryKey" />
		/// </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x060008B0 RID: 2224 RVA: 0x0003EB98 File Offset: 0x0003DB98
		public RegistryKey Users
		{
			get
			{
				return Registry.Users;
			}
		}

		/// <summary>
		///               Returns a <see cref="T:Microsoft.Win32.RegistryKey" /> type, which provides access to HKEY_PERFORMANCE_DATA.
		///           </summary>
		/// <returns>
		///   <see cref="T:Microsoft.Win32.RegistryKey" />
		/// </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x060008B1 RID: 2225 RVA: 0x0003EBAC File Offset: 0x0003DBAC
		public RegistryKey PerformanceData
		{
			get
			{
				return Registry.PerformanceData;
			}
		}

		/// <summary>
		///               Returns a <see cref="T:Microsoft.Win32.RegistryKey" /> type which provides access to HKEY_CURRENT_CONFIG.
		///           </summary>
		/// <returns>
		///   <see cref="T:Microsoft.Win32.RegistryKey" />
		/// </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x060008B2 RID: 2226 RVA: 0x0003EBC0 File Offset: 0x0003DBC0
		public RegistryKey CurrentConfig
		{
			get
			{
				return Registry.CurrentConfig;
			}
		}

		/// <summary>
		///               Returns a <see cref="T:Microsoft.Win32.RegistryKey" /> type, which provides access to HKEY_DYNDATA.
		///           </summary>
		/// <returns>
		///   <see cref="T:Microsoft.Win32.RegistryKey" />
		/// </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x060008B3 RID: 2227 RVA: 0x0003EBD4 File Offset: 0x0003DBD4
		public RegistryKey DynData
		{
			get
			{
				return Registry.DynData;
			}
		}

		/// <summary>
		///               Gets a value from a registry key.
		///           </summary>
		/// <returns>
		///               Gets a value from a registry key.
		///           </returns>
		/// <param name="keyName">String. Key from which the value is to be retrieved. Required. 
		///           </param>
		/// <param name="valueName">String. Value to be retrieved. Required. 
		///           </param>
		/// <param name="defaultValue">Object. Default value to be supplied if the value does not exist. Required. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" PathDiscovery="*AllFiles*" />
		///   <IPermission class="System.Security.Permissions.RegistryPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060008B4 RID: 2228 RVA: 0x0003EBE8 File Offset: 0x0003DBE8
		public object GetValue(string keyName, string valueName, object defaultValue)
		{
			return Registry.GetValue(keyName, valueName, defaultValue);
		}

		/// <summary>
		///               Writes a value to a registry key.
		///           </summary>
		/// <param name="keyName">String. Name of the key to be written to. Required. 
		///           </param>
		/// <param name="valueName">String. Name of the value to be written. Required. 
		///           </param>
		/// <param name="value">Object. Value to be written. Required. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" PathDiscovery="*AllFiles*" />
		///   <IPermission class="System.Security.Permissions.RegistryPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060008B5 RID: 2229 RVA: 0x0003EC00 File Offset: 0x0003DC00
		public void SetValue(string keyName, string valueName, object value)
		{
			Registry.SetValue(keyName, valueName, value);
		}

		/// <summary>
		///               Writes a value to a registry key.
		///           </summary>
		/// <param name="keyName">String. Name of the key to be written to. Required. 
		///           </param>
		/// <param name="valueName">String. Name of the value to be written. Required. 
		///           </param>
		/// <param name="value">Object. Value to be written. Required. 
		///           </param>
		/// <param name="valueKind">
		///   <see cref="T:Microsoft.Win32.RegistryValueKind" />. Required. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" PathDiscovery="*AllFiles*" />
		///   <IPermission class="System.Security.Permissions.RegistryPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060008B6 RID: 2230 RVA: 0x0003EC0C File Offset: 0x0003DC0C
		public void SetValue(string keyName, string valueName, object value, RegistryValueKind valueKind)
		{
			Registry.SetValue(keyName, valueName, value, valueKind);
		}

		// Token: 0x060008B7 RID: 2231 RVA: 0x0003EC18 File Offset: 0x0003DC18
		internal RegistryProxy()
		{
		}
	}
}
