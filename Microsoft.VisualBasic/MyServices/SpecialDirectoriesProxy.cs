using System;
using System.ComponentModel;
using System.Security.Permissions;
using Microsoft.VisualBasic.FileIO;

namespace Microsoft.VisualBasic.MyServices
{
	/// <summary>
	///               Provides properties for accessing commonly referenced directories.
	///           </summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x020000E3 RID: 227
	[EditorBrowsable(EditorBrowsableState.Never)]
	[HostProtection(SecurityAction.LinkDemand, Resources = HostProtectionResource.ExternalProcessMgmt)]
	public class SpecialDirectoriesProxy
	{
		/// <summary>
		///               Gets a path name pointing to the MyDocuments directory.
		///           </summary>
		/// <returns>String.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x060008B8 RID: 2232 RVA: 0x0003EC20 File Offset: 0x0003DC20
		public string MyDocuments
		{
			get
			{
				return SpecialDirectories.MyDocuments;
			}
		}

		/// <summary>
		///               Gets a path name pointing to the My Music directory.
		///           </summary>
		/// <returns>String.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x060008B9 RID: 2233 RVA: 0x0003EC34 File Offset: 0x0003DC34
		public string MyMusic
		{
			get
			{
				return SpecialDirectories.MyMusic;
			}
		}

		/// <summary>
		///               Gets a path name pointing to the My Pictures directory.
		///           </summary>
		/// <returns>String.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x170000EA RID: 234
		// (get) Token: 0x060008BA RID: 2234 RVA: 0x0003EC48 File Offset: 0x0003DC48
		public string MyPictures
		{
			get
			{
				return SpecialDirectories.MyPictures;
			}
		}

		/// <summary>
		///               Gets a path name pointing to the Desktop directory.
		///           </summary>
		/// <returns>String.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x170000EB RID: 235
		// (get) Token: 0x060008BB RID: 2235 RVA: 0x0003EC5C File Offset: 0x0003DC5C
		public string Desktop
		{
			get
			{
				return SpecialDirectories.Desktop;
			}
		}

		/// <summary>
		///               Gets a path name pointing to the Programs directory.
		///           </summary>
		/// <returns>String.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x170000EC RID: 236
		// (get) Token: 0x060008BC RID: 2236 RVA: 0x0003EC70 File Offset: 0x0003DC70
		public string Programs
		{
			get
			{
				return SpecialDirectories.Programs;
			}
		}

		/// <summary>
		///               Gets a path pointing to the Program Files directory.
		///           </summary>
		/// <returns>String.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x170000ED RID: 237
		// (get) Token: 0x060008BD RID: 2237 RVA: 0x0003EC84 File Offset: 0x0003DC84
		public string ProgramFiles
		{
			get
			{
				return SpecialDirectories.ProgramFiles;
			}
		}

		/// <summary>
		///               Gets a path name pointing to the Temp directory.
		///           </summary>
		/// <returns>String.</returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x170000EE RID: 238
		// (get) Token: 0x060008BE RID: 2238 RVA: 0x0003EC98 File Offset: 0x0003DC98
		public string Temp
		{
			get
			{
				return SpecialDirectories.Temp;
			}
		}

		/// <summary>
		///               Gets a path name pointing to the CurrentApplicationData directory.
		///           </summary>
		/// <returns>String.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x170000EF RID: 239
		// (get) Token: 0x060008BF RID: 2239 RVA: 0x0003ECAC File Offset: 0x0003DCAC
		public string CurrentUserApplicationData
		{
			get
			{
				return SpecialDirectories.CurrentUserApplicationData;
			}
		}

		/// <summary>
		///               Gets a path name pointing to the application's data in the \Documents and Setting\All Users\ApplicationData directory.
		///           </summary>
		/// <returns>String.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x060008C0 RID: 2240 RVA: 0x0003ECC0 File Offset: 0x0003DCC0
		public string AllUsersApplicationData
		{
			get
			{
				return SpecialDirectories.AllUsersApplicationData;
			}
		}

		// Token: 0x060008C1 RID: 2241 RVA: 0x0003ECD4 File Offset: 0x0003DCD4
		internal SpecialDirectoriesProxy()
		{
		}
	}
}
