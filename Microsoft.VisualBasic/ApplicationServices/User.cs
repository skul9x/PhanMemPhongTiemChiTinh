using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Security.Principal;
using System.Threading;

namespace Microsoft.VisualBasic.ApplicationServices
{
	/// <summary>
	///               Provides access to the information about the current user.
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x02000005 RID: 5
	[HostProtection(SecurityAction.LinkDemand, Resources = HostProtectionResource.ExternalProcessMgmt)]
	public class User
	{
		/// <summary>
		///               Gets the name of the current user. 
		///           </summary>
		/// <returns>String. The name of the current user.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" PathDiscovery="*AllFiles*" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="ControlPrincipal" />
		/// </PermissionSet>
		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600001D RID: 29 RVA: 0x0000251C File Offset: 0x0000151C
		public string Name
		{
			get
			{
				return this.InternalPrincipal.Identity.Name;
			}
		}

		/// <summary>
		///               Gets or sets the current principal (for role-based security).
		///           </summary>
		/// <returns>
		///               A <see cref="T:System.Security.Principal.IPrincipal" /> value representing the security context.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" PathDiscovery="*AllFiles*" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="ControlPrincipal" />
		/// </PermissionSet>
		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600001E RID: 30 RVA: 0x0000253C File Offset: 0x0000153C
		// (set) Token: 0x0600001F RID: 31 RVA: 0x00002550 File Offset: 0x00001550
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public IPrincipal CurrentPrincipal
		{
			get
			{
				return this.InternalPrincipal;
			}
			set
			{
				this.InternalPrincipal = value;
			}
		}

		/// <summary>
		///               Sets the thread's current principal to the Windows user that started the application.
		///           </summary>
		// Token: 0x06000020 RID: 32 RVA: 0x0000255C File Offset: 0x0000155C
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public void InitializeWithWindowsUser()
		{
			Thread.CurrentPrincipal = new WindowsPrincipal(WindowsIdentity.GetCurrent());
		}

		/// <summary>
		///               Gets a value that indicates whether the user has been authenticated.
		///           </summary>
		/// <returns>True if the user was authenticated; otherwise, False.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" PathDiscovery="*AllFiles*" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="ControlPrincipal" />
		/// </PermissionSet>
		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000021 RID: 33 RVA: 0x00002570 File Offset: 0x00001570
		public bool IsAuthenticated
		{
			get
			{
				return this.InternalPrincipal.Identity.IsAuthenticated;
			}
		}

		/// <summary>
		///               Determines whether the current user belongs to the specified role. 
		///           </summary>
		/// <returns>True if the current user is a member of the specified role; otherwise, False.
		///           </returns>
		/// <param name="role">String or BuiltInRole Enumeration. The role for which to check membership. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" PathDiscovery="*AllFiles*" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="ControlPrincipal" />
		/// </PermissionSet>
		// Token: 0x06000022 RID: 34 RVA: 0x00002590 File Offset: 0x00001590
		public bool IsInRole(string role)
		{
			return this.InternalPrincipal.IsInRole(role);
		}

		/// <summary>
		///               Determines whether the current user belongs to the specified role. 
		///           </summary>
		/// <returns>True if the current user is a member of the specified role; otherwise, False.
		///           </returns>
		/// <param name="role">String or BuiltInRole Enumeration. The role for which to check membership. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" PathDiscovery="*AllFiles*" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="ControlPrincipal" />
		/// </PermissionSet>
		// Token: 0x06000023 RID: 35 RVA: 0x000025AC File Offset: 0x000015AC
		public bool IsInRole(BuiltInRole role)
		{
			User.ValidateBuiltInRoleEnumValue(role, "role");
			TypeConverter converter = TypeDescriptor.GetConverter(typeof(BuiltInRole));
			if (this.IsWindowsPrincipal())
			{
				WindowsBuiltInRole role2 = (WindowsBuiltInRole)converter.ConvertTo(role, typeof(WindowsBuiltInRole));
				return ((WindowsPrincipal)this.InternalPrincipal).IsInRole(role2);
			}
			return this.InternalPrincipal.IsInRole(converter.ConvertToString(role));
		}

		/// <summary>
		///               Gets or sets the principal object representing the current user.
		///           </summary>
		/// <returns>
		///               An <see cref="T:System.Security.Principal.IPrincipal" /> object representing the current user.
		///           </returns>
		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000024 RID: 36 RVA: 0x00002628 File Offset: 0x00001628
		// (set) Token: 0x06000025 RID: 37 RVA: 0x0000263C File Offset: 0x0000163C
		protected virtual IPrincipal InternalPrincipal
		{
			get
			{
				return Thread.CurrentPrincipal;
			}
			set
			{
				Thread.CurrentPrincipal = value;
			}
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00002644 File Offset: 0x00001644
		private bool IsWindowsPrincipal()
		{
			return this.InternalPrincipal is WindowsPrincipal;
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002660 File Offset: 0x00001660
		internal static void ValidateBuiltInRoleEnumValue(BuiltInRole testMe, string parameterName)
		{
			if (testMe == BuiltInRole.AccountOperator)
			{
				return;
			}
			if (testMe == BuiltInRole.Administrator)
			{
				return;
			}
			if (testMe == BuiltInRole.BackupOperator)
			{
				return;
			}
			if (testMe == BuiltInRole.Guest)
			{
				return;
			}
			if (testMe == BuiltInRole.PowerUser)
			{
				return;
			}
			if (testMe == BuiltInRole.PrintOperator)
			{
				return;
			}
			if (testMe == BuiltInRole.Replicator)
			{
				return;
			}
			if (testMe == BuiltInRole.SystemOperator)
			{
				return;
			}
			if (testMe == BuiltInRole.User)
			{
				return;
			}
			throw new InvalidEnumArgumentException(parameterName, (int)testMe, typeof(BuiltInRole));
		}
	}
}
