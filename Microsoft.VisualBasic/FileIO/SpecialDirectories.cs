using System;
using System.IO;
using System.Security.Permissions;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Microsoft.VisualBasic.FileIO
{
	/// <summary>
	///               Provides properties for accessing commonly referenced directories.
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x0200003D RID: 61
	[HostProtection(SecurityAction.LinkDemand, Resources = HostProtectionResource.ExternalProcessMgmt)]
	public class SpecialDirectories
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
		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000220 RID: 544 RVA: 0x0000A9E8 File Offset: 0x000099E8
		public static string MyDocuments
		{
			get
			{
				return SpecialDirectories.GetDirectoryPath(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "IO_SpecialDirectory_MyDocuments");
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
		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000221 RID: 545 RVA: 0x0000AA08 File Offset: 0x00009A08
		public static string MyMusic
		{
			get
			{
				return SpecialDirectories.GetDirectoryPath(Environment.GetFolderPath(Environment.SpecialFolder.MyMusic), "IO_SpecialDirectory_MyMusic");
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
		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000222 RID: 546 RVA: 0x0000AA28 File Offset: 0x00009A28
		public static string MyPictures
		{
			get
			{
				return SpecialDirectories.GetDirectoryPath(Environment.GetFolderPath(Environment.SpecialFolder.MyPictures), "IO_SpecialDirectory_MyPictures");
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
		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000223 RID: 547 RVA: 0x0000AA48 File Offset: 0x00009A48
		public static string Desktop
		{
			get
			{
				return SpecialDirectories.GetDirectoryPath(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "IO_SpecialDirectory_Desktop");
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
		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000224 RID: 548 RVA: 0x0000AA68 File Offset: 0x00009A68
		public static string Programs
		{
			get
			{
				return SpecialDirectories.GetDirectoryPath(Environment.GetFolderPath(Environment.SpecialFolder.Programs), "IO_SpecialDirectory_Programs");
			}
		}

		/// <summary>
		///               Gets a path pointing to the Program Files directory.
		///           </summary>
		/// <returns>String.
		///           </returns>
		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000225 RID: 549 RVA: 0x0000AA88 File Offset: 0x00009A88
		public static string ProgramFiles
		{
			get
			{
				return SpecialDirectories.GetDirectoryPath(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "IO_SpecialDirectory_ProgramFiles");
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
		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000226 RID: 550 RVA: 0x0000AAA8 File Offset: 0x00009AA8
		public static string Temp
		{
			get
			{
				return SpecialDirectories.GetDirectoryPath(Path.GetTempPath(), "IO_SpecialDirectory_Temp");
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
		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000227 RID: 551 RVA: 0x0000AAC4 File Offset: 0x00009AC4
		public static string CurrentUserApplicationData
		{
			get
			{
				return SpecialDirectories.GetDirectoryPath(Application.UserAppDataPath, "IO_SpecialDirectory_UserAppData");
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
		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000228 RID: 552 RVA: 0x0000AAE0 File Offset: 0x00009AE0
		public static string AllUsersApplicationData
		{
			get
			{
				return SpecialDirectories.GetDirectoryPath(Application.CommonAppDataPath, "IO_SpecialDirectory_AllUserAppData");
			}
		}

		// Token: 0x06000229 RID: 553 RVA: 0x0000AAFC File Offset: 0x00009AFC
		private static string GetDirectoryPath(string Directory, string DirectoryNameResID)
		{
			if (Operators.CompareString(Directory, "", false) == 0)
			{
				throw ExceptionUtils.GetDirectoryNotFoundException("IO_SpecialDirectoryNotExist", new string[]
				{
					Utils.GetResourceString(DirectoryNameResID)
				});
			}
			return FileSystem.NormalizePath(Directory);
		}
	}
}
