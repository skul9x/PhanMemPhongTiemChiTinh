using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using Microsoft.VisualBasic.CompilerServices;

namespace Microsoft.VisualBasic
{
	/// <summary>
	///               The FileSystem module contains the procedures that are used to perform file, directory or folder, and system operations. The My feature gives you better productivity and performance in file I/O operations than using the FileSystem module. For more information, see My.Computer.FileSystem Object.
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x02000042 RID: 66
	[StandardModule]
	[SecurityPermission(SecurityAction.LinkDemand, Unrestricted = true)]
	[HostProtection(SecurityAction.LinkDemand, Resources = HostProtectionResource.ExternalProcessMgmt)]
	public sealed class FileSystem
	{
		// Token: 0x06000276 RID: 630 RVA: 0x0000CE78 File Offset: 0x0000BE78
		private static DateTimeFormatInfo InitializeWriteDateFormatInfo()
		{
			return new DateTimeFormatInfo
			{
				DateSeparator = "-",
				ShortDatePattern = "\\#yyyy-MM-dd\\#",
				LongTimePattern = "\\#HH:mm:ss\\#",
				FullDateTimePattern = "\\#yyyy-MM-dd HH:mm:ss\\#"
			};
		}

		/// <summary>
		///               Changes the current directory or folder. The My feature gives you better productivity and performance in file I/O operations than the ChDir function. For more information, see My.Computer.FileSystem.CurrentDirectory Property.
		///           </summary>
		/// <param name="Path">
		///               Required. A String expression that identifies which directory or folder becomes the new default directory or folder. <paramref name="Path" /> may include the drive. If no drive is specified, ChDir changes the default directory or folder on the current drive. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x06000277 RID: 631 RVA: 0x0000CEB8 File Offset: 0x0000BEB8
		public static void ChDir(string Path)
		{
			Path = Strings.RTrim(Path);
			if (Path == null || Path.Length == 0)
			{
				throw ExceptionUtils.VbMakeException(new ArgumentException(Utils.GetResourceString("Argument_PathNullOrEmpty")), 52);
			}
			if (Operators.CompareString(Path, "\\", false) == 0)
			{
				Path = Directory.GetDirectoryRoot(Directory.GetCurrentDirectory());
			}
			try
			{
				Directory.SetCurrentDirectory(Path);
			}
			catch (FileNotFoundException ex)
			{
				throw ExceptionUtils.VbMakeException(new FileNotFoundException(Utils.GetResourceString("FileSystem_PathNotFound1", new string[]
				{
					Path
				})), 76);
			}
		}

		/// <summary>
		///               Changes the current drive.
		///           </summary>
		/// <param name="Drive">
		///               Required. String expression that specifies an existing drive. If you supply a zero-length string (""), the current drive does not change. If the <paramref name="Drive" /> argument is a multiple-character string, ChDrive uses only the first letter.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x06000278 RID: 632 RVA: 0x0000CF48 File Offset: 0x0000BF48
		public static void ChDrive(char Drive)
		{
			Drive = char.ToUpper(Drive, CultureInfo.InvariantCulture);
			if (Drive < 'A' || Drive > 'Z')
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
				{
					"Drive"
				}));
			}
			if (!FileSystem.UnsafeValidDrive(Drive))
			{
				throw ExceptionUtils.VbMakeException(new IOException(Utils.GetResourceString("FileSystem_DriveNotFound1", new string[]
				{
					Conversions.ToString(Drive)
				})), 68);
			}
			Directory.SetCurrentDirectory(Conversions.ToString(Drive) + Conversions.ToString(Path.VolumeSeparatorChar));
		}

		/// <summary>
		///               Changes the current drive.
		///           </summary>
		/// <param name="Drive">
		///               Required. String expression that specifies an existing drive. If you supply a zero-length string (""), the current drive does not change. If the <paramref name="Drive" /> argument is a multiple-character string, ChDrive uses only the first letter.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x06000279 RID: 633 RVA: 0x0000CFD8 File Offset: 0x0000BFD8
		public static void ChDrive(string Drive)
		{
			if (Drive != null)
			{
				if (Drive.Length == 0)
				{
					return;
				}
				FileSystem.ChDrive(Drive[0]);
			}
		}

		/// <summary>
		///               Returns a string representing the current path. The My.Computer.FileSystem Object gives you better productivity and performance in file I/O operations than CurDir. For more information, see My.Computer.FileSystem.CurrentDirectory Property.
		///           </summary>
		/// <returns>
		///               Returns a string representing the current path. The My.Computer.FileSystem Object gives you better productivity and performance in file I/O operations than CurDir. For more information, see My.Computer.FileSystem.CurrentDirectory Property.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x0600027A RID: 634 RVA: 0x0000CFF4 File Offset: 0x0000BFF4
		public static string CurDir()
		{
			return Directory.GetCurrentDirectory();
		}

		/// <summary>
		///               Returns a string representing the current path. The My.Computer.FileSystem Object gives you better productivity and performance in file I/O operations than CurDir. For more information, see My.Computer.FileSystem.CurrentDirectory Property.
		///           </summary>
		/// <returns>
		///               Returns a string representing the current path. The My.Computer.FileSystem Object gives you better productivity and performance in file I/O operations than CurDir. For more information, see My.Computer.FileSystem.CurrentDirectory Property.
		///           </returns>
		/// <param name="Drive">
		///               Optional. Char expression that specifies an existing drive. If no drive is specified, or if <paramref name="Drive" /> is a zero-length string (""), CurDir returns the path for the current drive.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x0600027B RID: 635 RVA: 0x0000D008 File Offset: 0x0000C008
		public static string CurDir(char Drive)
		{
			Drive = char.ToUpper(Drive, CultureInfo.InvariantCulture);
			if (Drive < 'A' || Drive > 'Z')
			{
				throw ExceptionUtils.VbMakeException(new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
				{
					"Drive"
				})), 68);
			}
			string fullPath = Path.GetFullPath(Conversions.ToString(Drive) + Conversions.ToString(Path.VolumeSeparatorChar) + ".");
			if (!FileSystem.UnsafeValidDrive(Drive))
			{
				throw ExceptionUtils.VbMakeException(new IOException(Utils.GetResourceString("FileSystem_DriveNotFound1", new string[]
				{
					Conversions.ToString(Drive)
				})), 68);
			}
			return fullPath;
		}

		/// <summary>
		///               Returns a string representing the name of a file, directory, or folder that matches a specified pattern or file attribute, or the volume label of a drive. The My.Computer.FileSystem Object gives you better productivity and performance in file I/O operations than the Dir function. See My.Computer.FileSystem.GetDirectoryInfo Method for more information.
		///           </summary>
		/// <returns>
		///               Returns a string representing the name of a file, directory, or folder that matches a specified pattern or file attribute, or the volume label of a drive. The My.Computer.FileSystem Object gives you better productivity and performance in file I/O operations than the Dir function. See My.Computer.FileSystem.GetDirectoryInfo Method for more information.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x0600027C RID: 636 RVA: 0x0000D0A4 File Offset: 0x0000C0A4
		public static string Dir()
		{
			return IOUtils.FindNextFile(Assembly.GetCallingAssembly());
		}

		/// <summary>
		///               Returns a string representing the name of a file, directory, or folder that matches a specified pattern or file attribute, or the volume label of a drive. The My.Computer.FileSystem Object gives you better productivity and performance in file I/O operations than the Dir function. See My.Computer.FileSystem.GetDirectoryInfo Method for more information.
		///           </summary>
		/// <returns>
		///               Returns a string representing the name of a file, directory, or folder that matches a specified pattern or file attribute, or the volume label of a drive. The My.Computer.FileSystem Object gives you better productivity and performance in file I/O operations than the Dir function. See My.Computer.FileSystem.GetDirectoryInfo Method for more information.
		///           </returns>
		/// <param name="PathName">
		///               Optional. String expression that specifies a file name, directory or folder name, or drive volume label. A zero-length string ("") is returned if <paramref name="PathName" /> is not found. 
		///           </param>
		/// <param name="Attributes">
		///               Optional. Enumeration or numeric expression whose value specifies file attributes. If omitted, Dir returns files that match <paramref name="PathName" /> but have no attributes.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x0600027D RID: 637 RVA: 0x0000D0BC File Offset: 0x0000C0BC
		public static string Dir(string PathName, FileAttribute Attributes = FileAttribute.Normal)
		{
			if (Attributes != FileAttribute.Volume)
			{
				FileAttributes attributes = (FileAttributes)(Attributes | (FileAttribute)128);
				return IOUtils.FindFirstFile(Assembly.GetCallingAssembly(), PathName, attributes);
			}
			StringBuilder stringBuilder = new StringBuilder(256);
			string text = null;
			if (PathName.Length > 0)
			{
				text = Path.GetPathRoot(PathName);
				if (text[checked(text.Length - 1)] != Path.DirectorySeparatorChar)
				{
					text += Conversions.ToString(Path.DirectorySeparatorChar);
				}
			}
			string lpRootPathName = text;
			StringBuilder lpVolumeNameBuffer = stringBuilder;
			int nVolumeNameSize = 256;
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			IntPtr lpFileSystemNameBuffer;
			int volumeInformation = NativeMethods.GetVolumeInformation(lpRootPathName, lpVolumeNameBuffer, nVolumeNameSize, ref num, ref num2, ref num3, lpFileSystemNameBuffer, 0);
			if (volumeInformation != 0)
			{
				return stringBuilder.ToString();
			}
			return "";
		}

		/// <summary>
		///               Creates a new directory. The My feature gives you better productivity and performance in file I/O operations than MkDir. For more information, see My.Computer.FileSystem.CreateDirectory Method.
		///           </summary>
		/// <param name="Path">
		///               Required. String expression that identifies the directory to be created. The <paramref name="Path" /> may include the drive. If no drive is specified, MkDir creates the new directory on the current drive.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x0600027E RID: 638 RVA: 0x0000D158 File Offset: 0x0000C158
		public static void MkDir(string Path)
		{
			if (Path == null || Path.Length == 0)
			{
				throw ExceptionUtils.VbMakeException(new ArgumentException(Utils.GetResourceString("Argument_PathNullOrEmpty")), 52);
			}
			if (Directory.Exists(Path))
			{
				throw ExceptionUtils.VbMakeException(75);
			}
			Directory.CreateDirectory(Path);
		}

		/// <summary>
		///               Removes an existing directory. The My feature gives you better productivity and performance in file I/O operations than RmDir. For more information, see My.Computer.FileSystem.DeleteDirectory Method.
		///           </summary>
		/// <param name="Path">
		///               Required. String expression that identifies the directory or folder to be removed. <paramref name="Path" /> can include the drive. If no drive is specified, RmDir removes the directory on the current drive.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x0600027F RID: 639 RVA: 0x0000D194 File Offset: 0x0000C194
		public static void RmDir(string Path)
		{
			if (Path == null || Path.Length == 0)
			{
				throw ExceptionUtils.VbMakeException(new ArgumentException(Utils.GetResourceString("Argument_PathNullOrEmpty")), 52);
			}
			try
			{
				Directory.Delete(Path);
			}
			catch (DirectoryNotFoundException ex)
			{
				throw ExceptionUtils.VbMakeException(ex, 76);
			}
			catch (StackOverflowException ex2)
			{
				throw ex2;
			}
			catch (OutOfMemoryException ex3)
			{
				throw ex3;
			}
			catch (ThreadAbortException ex4)
			{
				throw ex4;
			}
			catch (Exception ex5)
			{
				throw ExceptionUtils.VbMakeException(ex5, 75);
			}
		}

		// Token: 0x06000280 RID: 640 RVA: 0x0000D22C File Offset: 0x0000C22C
		private static bool PathContainsWildcards(string Path)
		{
			return Path != null && (Path.IndexOf('*') != -1 || Path.IndexOf('?') != -1);
		}

		/// <summary>
		///               Copies a file. The My.Computer.FileSystem Object gives you better productivity and performance in file I/O operations than FileCopy. See My.Computer.FileSystem.CopyFile Method for more information.
		///           </summary>
		/// <param name="Source">
		///               Required. String expression that specifies the name of the file to be copied. <paramref name="Source" /> may include the directory or folder, and drive, of the source file.
		///           </param>
		/// <param name="Destination">
		///               Required. String expression that specifies the destination file name. <paramref name="Destination" /> may include the directory or folder, and drive, of the destination file.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x06000281 RID: 641 RVA: 0x0000D25C File Offset: 0x0000C25C
		public static void FileCopy(string Source, string Destination)
		{
			if (Source == null || Source.Length == 0)
			{
				throw ExceptionUtils.VbMakeException(new ArgumentException(Utils.GetResourceString("Argument_PathNullOrEmpty1", new string[]
				{
					"Source"
				})), 52);
			}
			if (Destination == null || Destination.Length == 0)
			{
				throw ExceptionUtils.VbMakeException(new ArgumentException(Utils.GetResourceString("Argument_PathNullOrEmpty1", new string[]
				{
					"Destination"
				})), 52);
			}
			if (FileSystem.PathContainsWildcards(Source))
			{
				throw ExceptionUtils.VbMakeException(new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
				{
					"Source"
				})), 52);
			}
			if (FileSystem.PathContainsWildcards(Destination))
			{
				throw ExceptionUtils.VbMakeException(new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
				{
					"Destination"
				})), 52);
			}
			AssemblyData assemblyData = ProjectData.GetProjectData().GetAssemblyData(Assembly.GetCallingAssembly());
			if (FileSystem.CheckFileOpen(assemblyData, Destination, OpenModeTypes.Output))
			{
				throw ExceptionUtils.VbMakeException(new IOException(Utils.GetResourceString("FileSystem_FileAlreadyOpen1", new string[]
				{
					Destination
				})), 55);
			}
			if (FileSystem.CheckFileOpen(assemblyData, Source, OpenModeTypes.Input))
			{
				throw ExceptionUtils.VbMakeException(new IOException(Utils.GetResourceString("FileSystem_FileAlreadyOpen1", new string[]
				{
					Source
				})), 55);
			}
			try
			{
				File.Copy(Source, Destination, true);
				File.SetAttributes(Destination, FileAttributes.Archive);
			}
			catch (FileNotFoundException ex)
			{
				throw ExceptionUtils.VbMakeException(ex, 53);
			}
			catch (IOException ex2)
			{
				throw ExceptionUtils.VbMakeException(ex2, 55);
			}
			catch (Exception ex3)
			{
				throw ex3;
			}
		}

		/// <summary>
		///               Returns a Date value that indicates the date and time a file was created or last modified. The My feature gives you better productivity and performance in file I/O operations than FileDateTime. For more information, see My.Computer.FileSystem.GetFileInfo Method.
		///           </summary>
		/// <returns>
		///               Returns a Date value that indicates the date and time a file was created or last modified. The My feature gives you better productivity and performance in file I/O operations than FileDateTime. For more information, see My.Computer.FileSystem.GetFileInfo Method.
		///           </returns>
		/// <param name="PathName">
		///               Required. String expression that specifies a file name. <paramref name="PathName" /> may include the directory or folder, and the drive.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x06000282 RID: 642 RVA: 0x0000D3FC File Offset: 0x0000C3FC
		public static DateTime FileDateTime(string PathName)
		{
			if (FileSystem.PathContainsWildcards(PathName))
			{
				throw ExceptionUtils.VbMakeException(new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
				{
					"PathName"
				})), 52);
			}
			if (File.Exists(PathName))
			{
				return new FileInfo(PathName).LastWriteTime;
			}
			throw new FileNotFoundException(Utils.GetResourceString("FileSystem_FileNotFound1", new string[]
			{
				PathName
			}));
		}

		/// <summary>
		///               Returns a Long value that specifies the length of a file in bytes. The My feature gives you better productivity and performance in file I/O operations than FileLen. For more information, see My.Computer.FileSystem.GetFileInfo Method.
		///           </summary>
		/// <returns>
		///               Returns a Long value that specifies the length of a file in bytes. The My feature gives you better productivity and performance in file I/O operations than FileLen. For more information, see My.Computer.FileSystem.GetFileInfo Method.
		///           </returns>
		/// <param name="PathName">
		///               Required. String expression that specifies a file. <paramref name="PathName" /> may include the directory or folder, and the drive.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x06000283 RID: 643 RVA: 0x0000D468 File Offset: 0x0000C468
		public static long FileLen(string PathName)
		{
			if (File.Exists(PathName))
			{
				return new FileInfo(PathName).Length;
			}
			throw new FileNotFoundException(Utils.GetResourceString("FileSystem_FileNotFound1", new string[]
			{
				PathName
			}));
		}

		/// <summary>
		///               Returns a FileAttribute value that represents the attributes of a file, directory, or folder. The My feature gives you better productivity and performance in file I/O operations than FileAttribute. For more information, see My.Computer.FileSystem Object.
		///           </summary>
		/// <returns>
		///               Value Normal, Constant vbNormal, Description normal. Value ReadOnly, Constant vbReadOnly, Description read-only. Value Hidden, Constant vbHidden, Description hidden. Value System, Constant vbSystem, Description system file. Value Directory, Constant vbDirectory, Description directory or folder. Value Archive, Constant vbArchive, Description file has changed since last backup. Value Alias, Constant vbAlias, Description file has a different name.
		///           </returns>
		/// <param name="PathName">
		///               Required. String expression that specifies a file, directory, or folder name. <paramref name="PathName" /> can include the directory or folder, and the drive.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x06000284 RID: 644 RVA: 0x0000D4A4 File Offset: 0x0000C4A4
		public static FileAttribute GetAttr(string PathName)
		{
			char[] anyOf = new char[]
			{
				'*',
				'?'
			};
			if (PathName.IndexOfAny(anyOf) >= 0)
			{
				throw ExceptionUtils.VbMakeException(52);
			}
			FileInfo fileInfo = new FileInfo(PathName);
			if (fileInfo.Exists)
			{
				return (FileAttribute)(fileInfo.Attributes & (FileAttributes)63);
			}
			DirectoryInfo directoryInfo = new DirectoryInfo(PathName);
			if (directoryInfo.Exists)
			{
				return (FileAttribute)(directoryInfo.Attributes & (FileAttributes)63);
			}
			if (Path.GetFileName(PathName).Length == 0)
			{
				throw ExceptionUtils.VbMakeException(52);
			}
			throw new FileNotFoundException(Utils.GetResourceString("FileSystem_FileNotFound1", new string[]
			{
				PathName
			}));
		}

		/// <summary>
		///               Deletes files from a disk. The My feature gives you better productivity and performance in file I/O operations than Kill. For more information, see My.Computer.FileSystem Object.
		///           </summary>
		/// <param name="PathName">
		///               Required. String expression that specifies one or more file names to be deleted. <paramref name="PathName" /> can include the directory or folder, and the drive.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x06000285 RID: 645 RVA: 0x0000D540 File Offset: 0x0000C540
		public static void Kill(string PathName)
		{
			string text = Path.GetDirectoryName(PathName);
			string text2;
			if (text == null || text.Length == 0)
			{
				text = Environment.CurrentDirectory;
				text2 = PathName;
			}
			else
			{
				text2 = Path.GetFileName(PathName);
			}
			DirectoryInfo directoryInfo = new DirectoryInfo(text);
			FileInfo[] files = directoryInfo.GetFiles(text2);
			text += Conversions.ToString(Path.PathSeparator);
			checked
			{
				int num2;
				if (files != null)
				{
					int num = 0;
					int upperBound = files.GetUpperBound(0);
					for (int i = num; i <= upperBound; i++)
					{
						FileInfo fileInfo = files[i];
						if ((fileInfo.Attributes & (FileAttributes.Hidden | FileAttributes.System)) == (FileAttributes)0)
						{
							text2 = fileInfo.FullName;
							AssemblyData assemblyData = ProjectData.GetProjectData().GetAssemblyData(Assembly.GetCallingAssembly());
							if (FileSystem.CheckFileOpen(assemblyData, text2, OpenModeTypes.Any))
							{
								throw ExceptionUtils.VbMakeException(new IOException(Utils.GetResourceString("FileSystem_FileAlreadyOpen1", new string[]
								{
									text2
								})), 55);
							}
							try
							{
								File.Delete(text2);
								num2++;
							}
							catch (IOException ex)
							{
								throw ExceptionUtils.VbMakeException(ex, 55);
							}
							catch (Exception ex2)
							{
								throw ex2;
							}
						}
					}
				}
				if (num2 == 0)
				{
					throw new FileNotFoundException(Utils.GetResourceString("KILL_NoFilesFound1", new string[]
					{
						PathName
					}));
				}
			}
		}

		/// <summary>
		///               Sets attribute information for a file. The My feature gives you better productivity and performance in file I/O operations than SetAttr. For more information, see My.Computer.FileSystem Object.
		///           </summary>
		/// <param name="PathName">
		///               Required. String expression that specifies a file name. <paramref name="PathName" /> can include directory or folder, and drive.
		///           </param>
		/// <param name="Attributes">
		///               Required. Constant or numeric expression, whose sum specifies file attributes.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x06000286 RID: 646 RVA: 0x0000D678 File Offset: 0x0000C678
		public static void SetAttr(string PathName, FileAttribute Attributes)
		{
			if (PathName == null || PathName.Length == 0)
			{
				throw ExceptionUtils.VbMakeException(new ArgumentException(Utils.GetResourceString("Argument_PathNullOrEmpty")), 52);
			}
			Assembly callingAssembly = Assembly.GetCallingAssembly();
			AssemblyData assemblyData = ProjectData.GetProjectData().GetAssemblyData(callingAssembly);
			FileSystem.VB6CheckPathname(assemblyData, PathName, OpenMode.Input);
			if ((Attributes | (FileAttribute.ReadOnly | FileAttribute.Hidden | FileAttribute.System | FileAttribute.Archive)) != (FileAttribute.ReadOnly | FileAttribute.Hidden | FileAttribute.System | FileAttribute.Archive))
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
				{
					"Attributes"
				}));
			}
			File.SetAttributes(PathName, (FileAttributes)Attributes);
		}

		// Token: 0x06000287 RID: 647 RVA: 0x0000D6F4 File Offset: 0x0000C6F4
		private static bool UnsafeValidDrive(char cDrive)
		{
			int num = (int)(checked(cDrive - 'A'));
			return ((long)UnsafeNativeMethods.GetLogicalDrives() & checked((long)Math.Round(Math.Pow(2.0, (double)num)))) != 0L;
		}

		// Token: 0x06000288 RID: 648 RVA: 0x0000D72C File Offset: 0x0000C72C
		private static void ValidateAccess(OpenAccess Access)
		{
			if (Access != OpenAccess.Default && Access != OpenAccess.Read && Access != OpenAccess.ReadWrite && Access != OpenAccess.Write)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
				{
					"Access"
				}));
			}
		}

		// Token: 0x06000289 RID: 649 RVA: 0x0000D76C File Offset: 0x0000C76C
		private static void ValidateShare(OpenShare Share)
		{
			if (Share != OpenShare.Default && Share != OpenShare.Shared && Share != OpenShare.LockRead && Share != OpenShare.LockReadWrite && Share != OpenShare.LockWrite)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
				{
					"Share"
				}));
			}
		}

		// Token: 0x0600028A RID: 650 RVA: 0x0000D7B0 File Offset: 0x0000C7B0
		private static void ValidateMode(OpenMode Mode)
		{
			if (Mode != OpenMode.Input && Mode != OpenMode.Output && Mode != OpenMode.Random && Mode != OpenMode.Append && Mode != OpenMode.Binary)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
				{
					"Mode"
				}));
			}
		}

		/// <summary>
		///               Opens a file for input or output. The My feature gives you better productivity and performance in file I/O operations than FileOpen. For more information, see My.Computer.FileSystem Object. 
		///           </summary>
		/// <param name="FileNumber">
		///               Required. Any valid file number. Use the FreeFile function to obtain the next available file number.
		///           </param>
		/// <param name="FileName">
		///               Required. String expression that specifies a file name—may include directory or folder, and drive.
		///           </param>
		/// <param name="Mode">
		///               Required. Enumeration specifying the file mode: Append, Binary, Input, Output, or Random. (For more information, see OpenMode Enumeration.)
		///           </param>
		/// <param name="Access">
		///               Optional. Enumeration specifying the operations permitted on the open file: Read, Write, or ReadWrite. Defaults to ReadWrite. (For more information, see OpenAccess Enumeration.)
		///           </param>
		/// <param name="Share">
		///               Optional. Enumeration specifying the operations not permitted on the open file by other processes: Shared, Lock Read, Lock Write, and Lock Read Write. Defaults to Lock Read Write. (For more information, see OpenShare Enumeration.)
		///           </param>
		/// <param name="RecordLength">
		///               Optional. Number less than or equal to 32,767 (bytes). For files opened for random access, this value is the record length. For sequential files, this value is the number of characters buffered.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x0600028B RID: 651 RVA: 0x0000D7F4 File Offset: 0x0000C7F4
		public static void FileOpen(int FileNumber, string FileName, OpenMode Mode, OpenAccess Access = OpenAccess.Default, OpenShare Share = OpenShare.Default, int RecordLength = -1)
		{
			try
			{
				FileSystem.ValidateMode(Mode);
				FileSystem.ValidateAccess(Access);
				FileSystem.ValidateShare(Share);
				if (FileNumber < 1 || FileNumber > 255)
				{
					throw ExceptionUtils.VbMakeException(52);
				}
				Assembly callingAssembly = Assembly.GetCallingAssembly();
				FileSystem.vbIOOpenFile(callingAssembly, FileNumber, FileName, Mode, Access, Share, RecordLength);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		///               Concludes input/output (I/O) to a file opened using the FileOpen function. My gives you better productivity and performance in file I/O operations. See My.Computer.FileSystem Object for more information.
		///           </summary>
		/// <param name="FileNumbers">
		///               Optional. Parameter array of 0 or more channels to be closed. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" PathDiscovery="*AllFiles*" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x0600028C RID: 652 RVA: 0x0000D854 File Offset: 0x0000C854
		public static void FileClose(params int[] FileNumbers)
		{
			checked
			{
				try
				{
					Assembly callingAssembly = Assembly.GetCallingAssembly();
					AssemblyData assemblyData = ProjectData.GetProjectData().GetAssemblyData(callingAssembly);
					if (FileNumbers == null || FileNumbers.Length == 0)
					{
						FileSystem.CloseAllFiles(assemblyData);
					}
					else
					{
						int num = 0;
						int upperBound = FileNumbers.GetUpperBound(0);
						for (int i = num; i <= upperBound; i++)
						{
							FileSystem.InternalCloseFile(assemblyData, FileNumbers[i]);
						}
					}
				}
				catch (Exception ex)
				{
					throw ex;
				}
			}
		}

		// Token: 0x0600028D RID: 653 RVA: 0x0000D8B8 File Offset: 0x0000C8B8
		private static void ValidateGetPutRecordNumber(long RecordNumber)
		{
			if (RecordNumber < 1L && RecordNumber != -1L)
			{
				throw ExceptionUtils.VbMakeException(new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
				{
					"RecordNumber"
				})), 63);
			}
		}

		/// <summary>
		///               Reads data from an open disk file into a variable.  The My feature gives you better productivity and performance in file I/O operations than FileGetObject. For more information, see My.Computer.FileSystem Object.
		///           </summary>
		/// <param name="FileNumber">
		///               Required. Any valid file number.
		///           </param>
		/// <param name="Value">
		///               Required. Valid variable name into which data is read.
		///           </param>
		/// <param name="RecordNumber">
		///               Optional. Record number (Random mode files) or byte number (Binary mode files) at which reading starts.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x0600028E RID: 654 RVA: 0x0000D8F8 File Offset: 0x0000C8F8
		public static void FileGetObject(int FileNumber, ref object Value, long RecordNumber = -1L)
		{
			try
			{
				FileSystem.ValidateGetPutRecordNumber(RecordNumber);
				Assembly callingAssembly = Assembly.GetCallingAssembly();
				FileSystem.GetStream(callingAssembly, FileNumber).GetObject(ref Value, RecordNumber, true);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		///               Reads data from an open disk file into a variable. The My feature gives you better productivity and performance in file I/O operations than FileGet. For more information, see My.Computer.FileSystem Object.
		///           </summary>
		/// <param name="FileNumber">
		///               Required. Any valid file number.
		///           </param>
		/// <param name="Value">
		///               Required. Valid variable name into which data is read.
		///           </param>
		/// <param name="RecordNumber">
		///               Optional. Record number (Random mode files) or byte number (Binary mode files) at which reading starts.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x0600028F RID: 655 RVA: 0x0000D938 File Offset: 0x0000C938
		public static void FileGet(int FileNumber, ref ValueType Value, long RecordNumber = -1L)
		{
			try
			{
				FileSystem.ValidateGetPutRecordNumber(RecordNumber);
				Assembly callingAssembly = Assembly.GetCallingAssembly();
				FileSystem.GetStream(callingAssembly, FileNumber).Get(ref Value, RecordNumber);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		///               Reads data from an open disk file into a variable. The My feature gives you better productivity and performance in file I/O operations than FileGet. For more information, see My.Computer.FileSystem Object.
		///           </summary>
		/// <param name="FileNumber">
		///               Required. Any valid file number.
		///           </param>
		/// <param name="Value">
		///               Required. Valid variable name into which data is read.
		///           </param>
		/// <param name="RecordNumber">
		///               Optional. Record number (Random mode files) or byte number (Binary mode files) at which reading starts.
		///           </param>
		/// <param name="ArrayIsDynamic">
		///               Optional. Applies only when writing an array. Specifies whether the array is to be treated as dynamic and whether an array descriptor describing the size and bounds of the array is necessary.
		///           </param>
		/// <param name="StringIsFixedLength">
		///               Optional. Applies only when writing a string. Specifies whether to write a two-byte descriptor for the string that describes the length. The default is False.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x06000290 RID: 656 RVA: 0x0000D974 File Offset: 0x0000C974
		public static void FileGet(int FileNumber, ref Array Value, long RecordNumber = -1L, bool ArrayIsDynamic = false, bool StringIsFixedLength = false)
		{
			try
			{
				FileSystem.ValidateGetPutRecordNumber(RecordNumber);
				Assembly callingAssembly = Assembly.GetCallingAssembly();
				FileSystem.GetStream(callingAssembly, FileNumber).Get(ref Value, RecordNumber, ArrayIsDynamic, StringIsFixedLength);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		///               Reads data from an open disk file into a variable. The My feature gives you better productivity and performance in file I/O operations than FileGet. For more information, see My.Computer.FileSystem Object.
		///           </summary>
		/// <param name="FileNumber">
		///               Required. Any valid file number.
		///           </param>
		/// <param name="Value">
		///               Required. Valid variable name into which data is read.
		///           </param>
		/// <param name="RecordNumber">
		///               Optional. Record number (Random mode files) or byte number (Binary mode files) at which reading starts.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x06000291 RID: 657 RVA: 0x0000D9B4 File Offset: 0x0000C9B4
		public static void FileGet(int FileNumber, ref bool Value, long RecordNumber = -1L)
		{
			try
			{
				FileSystem.ValidateGetPutRecordNumber(RecordNumber);
				Assembly callingAssembly = Assembly.GetCallingAssembly();
				FileSystem.GetStream(callingAssembly, FileNumber).Get(ref Value, RecordNumber);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		///               Reads data from an open disk file into a variable. The My feature gives you better productivity and performance in file I/O operations than FileGet. For more information, see My.Computer.FileSystem Object.
		///           </summary>
		/// <param name="FileNumber">
		///               Required. Any valid file number.
		///           </param>
		/// <param name="Value">
		///               Required. Valid variable name into which data is read.
		///           </param>
		/// <param name="RecordNumber">
		///               Optional. Record number (Random mode files) or byte number (Binary mode files) at which reading starts.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x06000292 RID: 658 RVA: 0x0000D9F0 File Offset: 0x0000C9F0
		public static void FileGet(int FileNumber, ref byte Value, long RecordNumber = -1L)
		{
			try
			{
				FileSystem.ValidateGetPutRecordNumber(RecordNumber);
				Assembly callingAssembly = Assembly.GetCallingAssembly();
				FileSystem.GetStream(callingAssembly, FileNumber).Get(ref Value, RecordNumber);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		///               Reads data from an open disk file into a variable. The My feature gives you better productivity and performance in file I/O operations than FileGet. For more information, see My.Computer.FileSystem Object.
		///           </summary>
		/// <param name="FileNumber">
		///               Required. Any valid file number.
		///           </param>
		/// <param name="Value">
		///               Required. Valid variable name into which data is read.
		///           </param>
		/// <param name="RecordNumber">
		///               Optional. Record number (Random mode files) or byte number (Binary mode files) at which reading starts.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x06000293 RID: 659 RVA: 0x0000DA2C File Offset: 0x0000CA2C
		public static void FileGet(int FileNumber, ref short Value, long RecordNumber = -1L)
		{
			try
			{
				FileSystem.ValidateGetPutRecordNumber(RecordNumber);
				Assembly callingAssembly = Assembly.GetCallingAssembly();
				FileSystem.GetStream(callingAssembly, FileNumber).Get(ref Value, RecordNumber);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		///               Reads data from an open disk file into a variable. The My feature gives you better productivity and performance in file I/O operations than FileGet. For more information, see My.Computer.FileSystem Object.
		///           </summary>
		/// <param name="FileNumber">
		///               Required. Any valid file number.
		///           </param>
		/// <param name="Value">
		///               Required. Valid variable name into which data is read.
		///           </param>
		/// <param name="RecordNumber">
		///               Optional. Record number (Random mode files) or byte number (Binary mode files) at which reading starts.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x06000294 RID: 660 RVA: 0x0000DA68 File Offset: 0x0000CA68
		public static void FileGet(int FileNumber, ref int Value, long RecordNumber = -1L)
		{
			try
			{
				FileSystem.ValidateGetPutRecordNumber(RecordNumber);
				Assembly callingAssembly = Assembly.GetCallingAssembly();
				FileSystem.GetStream(callingAssembly, FileNumber).Get(ref Value, RecordNumber);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		///               Reads data from an open disk file into a variable. The My feature gives you better productivity and performance in file I/O operations than FileGet. For more information, see My.Computer.FileSystem Object.
		///           </summary>
		/// <param name="FileNumber">
		///               Required. Any valid file number.
		///           </param>
		/// <param name="Value">
		///               Required. Valid variable name into which data is read.
		///           </param>
		/// <param name="RecordNumber">
		///               Optional. Record number (Random mode files) or byte number (Binary mode files) at which reading starts.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x06000295 RID: 661 RVA: 0x0000DAA4 File Offset: 0x0000CAA4
		public static void FileGet(int FileNumber, ref long Value, long RecordNumber = -1L)
		{
			try
			{
				FileSystem.ValidateGetPutRecordNumber(RecordNumber);
				Assembly callingAssembly = Assembly.GetCallingAssembly();
				FileSystem.GetStream(callingAssembly, FileNumber).Get(ref Value, RecordNumber);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		///               Reads data from an open disk file into a variable. The My feature gives you better productivity and performance in file I/O operations than FileGet. For more information, see My.Computer.FileSystem Object.
		///           </summary>
		/// <param name="FileNumber">
		///               Required. Any valid file number.
		///           </param>
		/// <param name="Value">
		///               Required. Valid variable name into which data is read.
		///           </param>
		/// <param name="RecordNumber">
		///               Optional. Record number (Random mode files) or byte number (Binary mode files) at which reading starts.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x06000296 RID: 662 RVA: 0x0000DAE0 File Offset: 0x0000CAE0
		public static void FileGet(int FileNumber, ref char Value, long RecordNumber = -1L)
		{
			try
			{
				FileSystem.ValidateGetPutRecordNumber(RecordNumber);
				Assembly callingAssembly = Assembly.GetCallingAssembly();
				FileSystem.GetStream(callingAssembly, FileNumber).Get(ref Value, RecordNumber);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		///               Reads data from an open disk file into a variable. The My feature gives you better productivity and performance in file I/O operations than FileGet. For more information, see My.Computer.FileSystem Object.
		///           </summary>
		/// <param name="FileNumber">
		///               Required. Any valid file number.
		///           </param>
		/// <param name="Value">
		///               Required. Valid variable name into which data is read.
		///           </param>
		/// <param name="RecordNumber">
		///               Optional. Record number (Random mode files) or byte number (Binary mode files) at which reading starts.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x06000297 RID: 663 RVA: 0x0000DB1C File Offset: 0x0000CB1C
		public static void FileGet(int FileNumber, ref float Value, long RecordNumber = -1L)
		{
			try
			{
				FileSystem.ValidateGetPutRecordNumber(RecordNumber);
				Assembly callingAssembly = Assembly.GetCallingAssembly();
				FileSystem.GetStream(callingAssembly, FileNumber).Get(ref Value, RecordNumber);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		///               Reads data from an open disk file into a variable. The My feature gives you better productivity and performance in file I/O operations than FileGet. For more information, see My.Computer.FileSystem Object.
		///           </summary>
		/// <param name="FileNumber">
		///               Required. Any valid file number.
		///           </param>
		/// <param name="Value">
		///               Required. Valid variable name into which data is read.
		///           </param>
		/// <param name="RecordNumber">
		///               Optional. Record number (Random mode files) or byte number (Binary mode files) at which reading starts.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x06000298 RID: 664 RVA: 0x0000DB58 File Offset: 0x0000CB58
		public static void FileGet(int FileNumber, ref double Value, long RecordNumber = -1L)
		{
			try
			{
				FileSystem.ValidateGetPutRecordNumber(RecordNumber);
				Assembly callingAssembly = Assembly.GetCallingAssembly();
				FileSystem.GetStream(callingAssembly, FileNumber).Get(ref Value, RecordNumber);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		///               Reads data from an open disk file into a variable. The My feature gives you better productivity and performance in file I/O operations than FileGet. For more information, see My.Computer.FileSystem Object.
		///           </summary>
		/// <param name="FileNumber">
		///               Required. Any valid file number.
		///           </param>
		/// <param name="Value">
		///               Required. Valid variable name into which data is read.
		///           </param>
		/// <param name="RecordNumber">
		///               Optional. Record number (Random mode files) or byte number (Binary mode files) at which reading starts.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x06000299 RID: 665 RVA: 0x0000DB94 File Offset: 0x0000CB94
		public static void FileGet(int FileNumber, ref decimal Value, long RecordNumber = -1L)
		{
			try
			{
				FileSystem.ValidateGetPutRecordNumber(RecordNumber);
				Assembly callingAssembly = Assembly.GetCallingAssembly();
				FileSystem.GetStream(callingAssembly, FileNumber).Get(ref Value, RecordNumber);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		///               Reads data from an open disk file into a variable. The My feature gives you better productivity and performance in file I/O operations than FileGet. For more information, see My.Computer.FileSystem Object.
		///           </summary>
		/// <param name="FileNumber">
		///               Required. Any valid file number.
		///           </param>
		/// <param name="Value">
		///               Required. Valid variable name into which data is read.
		///           </param>
		/// <param name="RecordNumber">
		///               Optional. Record number (Random mode files) or byte number (Binary mode files) at which reading starts.
		///           </param>
		/// <param name="StringIsFixedLength">
		///               Optional. Applies only when writing a string. Specifies whether to write a two-byte descriptor for the string that describes the length. The default is False.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x0600029A RID: 666 RVA: 0x0000DBD0 File Offset: 0x0000CBD0
		public static void FileGet(int FileNumber, ref string Value, long RecordNumber = -1L, bool StringIsFixedLength = false)
		{
			try
			{
				FileSystem.ValidateGetPutRecordNumber(RecordNumber);
				Assembly callingAssembly = Assembly.GetCallingAssembly();
				FileSystem.GetStream(callingAssembly, FileNumber).Get(ref Value, RecordNumber, StringIsFixedLength);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		///               Reads data from an open disk file into a variable. The My feature gives you better productivity and performance in file I/O operations than FileGet. For more information, see My.Computer.FileSystem Object.
		///           </summary>
		/// <param name="FileNumber">
		///               Required. Any valid file number.
		///           </param>
		/// <param name="Value">
		///               Required. Valid variable name into which data is read.
		///           </param>
		/// <param name="RecordNumber">
		///               Optional. Record number (Random mode files) or byte number (Binary mode files) at which reading starts.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x0600029B RID: 667 RVA: 0x0000DC10 File Offset: 0x0000CC10
		public static void FileGet(int FileNumber, ref DateTime Value, long RecordNumber = -1L)
		{
			try
			{
				FileSystem.ValidateGetPutRecordNumber(RecordNumber);
				Assembly callingAssembly = Assembly.GetCallingAssembly();
				FileSystem.GetStream(callingAssembly, FileNumber).Get(ref Value, RecordNumber);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		///               Writes data from a variable to a disk file.  The My feature gives you better productivity and performance in file I/O operations than FilePutObject. For more information, see My.Computer.FileSystem Object.
		///           </summary>
		/// <param name="FileNumber">
		///               Required. Any valid file number.
		///           </param>
		/// <param name="Value">
		///               Required. Valid variable name that contains data written to disk.
		///           </param>
		/// <param name="RecordNumber">
		///               Optional. Record number (Random mode files) or byte number (Binary mode files) at which writing starts.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x0600029C RID: 668 RVA: 0x0000DC4C File Offset: 0x0000CC4C
		public static void FilePutObject(int FileNumber, object Value, long RecordNumber = -1L)
		{
			try
			{
				FileSystem.ValidateGetPutRecordNumber(RecordNumber);
				Assembly callingAssembly = Assembly.GetCallingAssembly();
				FileSystem.GetStream(callingAssembly, FileNumber, (OpenModeTypes)36).PutObject(Value, RecordNumber, true);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		///               Writes data from a variable to a disk file. The My feature gives you better productivity and performance in file I/O operations than FilePut. For more information, see My.Computer.FileSystem Object.
		///           </summary>
		/// <param name="FileNumber">
		///               Required. Any valid file number.
		///           </param>
		/// <param name="Value">
		///               Required. Valid variable name that contains data written to disk.
		///           </param>
		/// <param name="RecordNumber">
		///               Optional. Record number (Random mode files) or byte number (Binary mode files) at which writing starts.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x0600029D RID: 669 RVA: 0x0000DC8C File Offset: 0x0000CC8C
		[Obsolete("This member has been deprecated. Please use FilePutObject to write Object types, or coerce FileNumber and RecordNumber to Integer for writing non-Object types. http://go.microsoft.com/fwlink/?linkid=14202")]
		public static void FilePut(object FileNumber, object Value, object RecordNumber = -1)
		{
			throw new ArgumentException(Utils.GetResourceString("UseFilePutObject"));
		}

		/// <summary>
		///               Writes data from a variable to a disk file. The My feature gives you better productivity and performance in file I/O operations than FilePut. For more information, see My.Computer.FileSystem Object.
		///           </summary>
		/// <param name="FileNumber">
		///               Required. Any valid file number.
		///           </param>
		/// <param name="Value">
		///               Required. Valid variable name that contains data written to disk.
		///           </param>
		/// <param name="RecordNumber">
		///               Optional. Record number (Random mode files) or byte number (Binary mode files) at which writing starts.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x0600029E RID: 670 RVA: 0x0000DCA0 File Offset: 0x0000CCA0
		public static void FilePut(int FileNumber, ValueType Value, long RecordNumber = -1L)
		{
			try
			{
				FileSystem.ValidateGetPutRecordNumber(RecordNumber);
				Assembly callingAssembly = Assembly.GetCallingAssembly();
				FileSystem.GetStream(callingAssembly, FileNumber, (OpenModeTypes)36).Put(Value, RecordNumber);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		///               Writes data from a variable to a disk file. The My feature gives you better productivity and performance in file I/O operations than FilePut. For more information, see My.Computer.FileSystem Object.
		///           </summary>
		/// <param name="FileNumber">
		///               Required. Any valid file number.
		///           </param>
		/// <param name="Value">
		///               Required. Valid variable name that contains data written to disk.
		///           </param>
		/// <param name="RecordNumber">
		///               Optional. Record number (Random mode files) or byte number (Binary mode files) at which writing starts.
		///           </param>
		/// <param name="ArrayIsDynamic">
		///               Optional. Applies only when writing an array. Specifies whether the array is to be treated as dynamic, and whether to write an array descriptor for the string that describes the length. 
		///           </param>
		/// <param name="StringIsFixedLength">
		///               Optional. Applies only when writing a string. Specifies whether to write a two-byte string length descriptor for the string to the file. The default is False.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x0600029F RID: 671 RVA: 0x0000DCE0 File Offset: 0x0000CCE0
		public static void FilePut(int FileNumber, Array Value, long RecordNumber = -1L, bool ArrayIsDynamic = false, bool StringIsFixedLength = false)
		{
			try
			{
				FileSystem.ValidateGetPutRecordNumber(RecordNumber);
				Assembly callingAssembly = Assembly.GetCallingAssembly();
				FileSystem.GetStream(callingAssembly, FileNumber, (OpenModeTypes)36).Put(Value, RecordNumber, ArrayIsDynamic, StringIsFixedLength);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		///               Writes data from a variable to a disk file. The My feature gives you better productivity and performance in file I/O operations than FilePut. For more information, see My.Computer.FileSystem Object.
		///           </summary>
		/// <param name="FileNumber">
		///               Required. Any valid file number.
		///           </param>
		/// <param name="Value">
		///               Required. Valid variable name that contains data written to disk.
		///           </param>
		/// <param name="RecordNumber">
		///               Optional. Record number (Random mode files) or byte number (Binary mode files) at which writing starts.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060002A0 RID: 672 RVA: 0x0000DD24 File Offset: 0x0000CD24
		public static void FilePut(int FileNumber, bool Value, long RecordNumber = -1L)
		{
			try
			{
				FileSystem.ValidateGetPutRecordNumber(RecordNumber);
				Assembly callingAssembly = Assembly.GetCallingAssembly();
				FileSystem.GetStream(callingAssembly, FileNumber, (OpenModeTypes)36).Put(Value, RecordNumber);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		///               Writes data from a variable to a disk file. The My feature gives you better productivity and performance in file I/O operations than FilePut. For more information, see My.Computer.FileSystem Object.
		///           </summary>
		/// <param name="FileNumber">
		///               Required. Any valid file number.
		///           </param>
		/// <param name="Value">
		///               Required. Valid variable name that contains data written to disk.
		///           </param>
		/// <param name="RecordNumber">
		///               Optional. Record number (Random mode files) or byte number (Binary mode files) at which writing starts.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060002A1 RID: 673 RVA: 0x0000DD64 File Offset: 0x0000CD64
		public static void FilePut(int FileNumber, byte Value, long RecordNumber = -1L)
		{
			try
			{
				FileSystem.ValidateGetPutRecordNumber(RecordNumber);
				Assembly callingAssembly = Assembly.GetCallingAssembly();
				FileSystem.GetStream(callingAssembly, FileNumber, (OpenModeTypes)36).Put(Value, RecordNumber);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		///               Writes data from a variable to a disk file. The My feature gives you better productivity and performance in file I/O operations than FilePut. For more information, see My.Computer.FileSystem Object.
		///           </summary>
		/// <param name="FileNumber">
		///               Required. Any valid file number.
		///           </param>
		/// <param name="Value">
		///               Required. Valid variable name that contains data written to disk.
		///           </param>
		/// <param name="RecordNumber">
		///               Optional. Record number (Random mode files) or byte number (Binary mode files) at which writing starts.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060002A2 RID: 674 RVA: 0x0000DDA4 File Offset: 0x0000CDA4
		public static void FilePut(int FileNumber, short Value, long RecordNumber = -1L)
		{
			try
			{
				FileSystem.ValidateGetPutRecordNumber(RecordNumber);
				Assembly callingAssembly = Assembly.GetCallingAssembly();
				FileSystem.GetStream(callingAssembly, FileNumber, (OpenModeTypes)36).Put(Value, RecordNumber);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		///               Writes data from a variable to a disk file. The My feature gives you better productivity and performance in file I/O operations than FilePut. For more information, see My.Computer.FileSystem Object.
		///           </summary>
		/// <param name="FileNumber">
		///               Required. Any valid file number.
		///           </param>
		/// <param name="Value">
		///               Required. Valid variable name that contains data written to disk.
		///           </param>
		/// <param name="RecordNumber">
		///               Optional. Record number (Random mode files) or byte number (Binary mode files) at which writing starts.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060002A3 RID: 675 RVA: 0x0000DDE4 File Offset: 0x0000CDE4
		public static void FilePut(int FileNumber, int Value, long RecordNumber = -1L)
		{
			try
			{
				FileSystem.ValidateGetPutRecordNumber(RecordNumber);
				Assembly callingAssembly = Assembly.GetCallingAssembly();
				FileSystem.GetStream(callingAssembly, FileNumber, (OpenModeTypes)36).Put(Value, RecordNumber);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		///               Writes data from a variable to a disk file. The My feature gives you better productivity and performance in file I/O operations than FilePut. For more information, see My.Computer.FileSystem Object.
		///           </summary>
		/// <param name="FileNumber">
		///               Required. Any valid file number.
		///           </param>
		/// <param name="Value">
		///               Required. Valid variable name that contains data written to disk.
		///           </param>
		/// <param name="RecordNumber">
		///               Optional. Record number (Random mode files) or byte number (Binary mode files) at which writing starts.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060002A4 RID: 676 RVA: 0x0000DE24 File Offset: 0x0000CE24
		public static void FilePut(int FileNumber, long Value, long RecordNumber = -1L)
		{
			try
			{
				FileSystem.ValidateGetPutRecordNumber(RecordNumber);
				Assembly callingAssembly = Assembly.GetCallingAssembly();
				FileSystem.GetStream(callingAssembly, FileNumber, (OpenModeTypes)36).Put(Value, RecordNumber);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		///               Writes data from a variable to a disk file. The My feature gives you better productivity and performance in file I/O operations than FilePut. For more information, see My.Computer.FileSystem Object.
		///           </summary>
		/// <param name="FileNumber">
		///               Required. Any valid file number.
		///           </param>
		/// <param name="Value">
		///               Required. Valid variable name that contains data written to disk.
		///           </param>
		/// <param name="RecordNumber">
		///               Optional. Record number (Random mode files) or byte number (Binary mode files) at which writing starts.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060002A5 RID: 677 RVA: 0x0000DE64 File Offset: 0x0000CE64
		public static void FilePut(int FileNumber, char Value, long RecordNumber = -1L)
		{
			try
			{
				FileSystem.ValidateGetPutRecordNumber(RecordNumber);
				Assembly callingAssembly = Assembly.GetCallingAssembly();
				FileSystem.GetStream(callingAssembly, FileNumber, (OpenModeTypes)36).Put(Value, RecordNumber);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		///               Writes data from a variable to a disk file. The My feature gives you better productivity and performance in file I/O operations than FilePut. For more information, see My.Computer.FileSystem Object.
		///           </summary>
		/// <param name="FileNumber">
		///               Required. Any valid file number.
		///           </param>
		/// <param name="Value">
		///               Required. Valid variable name that contains data written to disk.
		///           </param>
		/// <param name="RecordNumber">
		///               Optional. Record number (Random mode files) or byte number (Binary mode files) at which writing starts.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060002A6 RID: 678 RVA: 0x0000DEA4 File Offset: 0x0000CEA4
		public static void FilePut(int FileNumber, float Value, long RecordNumber = -1L)
		{
			try
			{
				FileSystem.ValidateGetPutRecordNumber(RecordNumber);
				Assembly callingAssembly = Assembly.GetCallingAssembly();
				FileSystem.GetStream(callingAssembly, FileNumber, (OpenModeTypes)36).Put(Value, RecordNumber);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		///               Writes data from a variable to a disk file. The My feature gives you better productivity and performance in file I/O operations than FilePut. For more information, see My.Computer.FileSystem Object.
		///           </summary>
		/// <param name="FileNumber">
		///               Required. Any valid file number.
		///           </param>
		/// <param name="Value">
		///               Required. Valid variable name that contains data written to disk.
		///           </param>
		/// <param name="RecordNumber">
		///               Optional. Record number (Random mode files) or byte number (Binary mode files) at which writing starts.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060002A7 RID: 679 RVA: 0x0000DEE4 File Offset: 0x0000CEE4
		public static void FilePut(int FileNumber, double Value, long RecordNumber = -1L)
		{
			try
			{
				FileSystem.ValidateGetPutRecordNumber(RecordNumber);
				Assembly callingAssembly = Assembly.GetCallingAssembly();
				FileSystem.GetStream(callingAssembly, FileNumber, (OpenModeTypes)36).Put(Value, RecordNumber);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		///               Writes data from a variable to a disk file. The My feature gives you better productivity and performance in file I/O operations than FilePut. For more information, see My.Computer.FileSystem Object.
		///           </summary>
		/// <param name="FileNumber">
		///               Required. Any valid file number.
		///           </param>
		/// <param name="Value">
		///               Required. Valid variable name that contains data written to disk.
		///           </param>
		/// <param name="RecordNumber">
		///               Optional. Record number (Random mode files) or byte number (Binary mode files) at which writing starts.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060002A8 RID: 680 RVA: 0x0000DF24 File Offset: 0x0000CF24
		public static void FilePut(int FileNumber, decimal Value, long RecordNumber = -1L)
		{
			try
			{
				FileSystem.ValidateGetPutRecordNumber(RecordNumber);
				Assembly callingAssembly = Assembly.GetCallingAssembly();
				FileSystem.GetStream(callingAssembly, FileNumber, (OpenModeTypes)36).Put(Value, RecordNumber);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		///               Writes data from a variable to a disk file. The My feature gives you better productivity and performance in file I/O operations than FilePut. For more information, see My.Computer.FileSystem Object.
		///           </summary>
		/// <param name="FileNumber">
		///               Required. Any valid file number.
		///           </param>
		/// <param name="Value">
		///               Required. Valid variable name that contains data written to disk.
		///           </param>
		/// <param name="RecordNumber">
		///               Optional. Record number (Random mode files) or byte number (Binary mode files) at which writing starts.
		///           </param>
		/// <param name="StringIsFixedLength">
		///               Optional. Applies only when writing a string. Specifies whether to write a two-byte string length descriptor for the string to the file. The default is False.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060002A9 RID: 681 RVA: 0x0000DF64 File Offset: 0x0000CF64
		public static void FilePut(int FileNumber, string Value, long RecordNumber = -1L, bool StringIsFixedLength = false)
		{
			try
			{
				FileSystem.ValidateGetPutRecordNumber(RecordNumber);
				Assembly callingAssembly = Assembly.GetCallingAssembly();
				FileSystem.GetStream(callingAssembly, FileNumber, (OpenModeTypes)36).Put(Value, RecordNumber, StringIsFixedLength);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		///               Writes data from a variable to a disk file. The My feature gives you better productivity and performance in file I/O operations than FilePut. For more information, see My.Computer.FileSystem Object.
		///           </summary>
		/// <param name="FileNumber">
		///               Required. Any valid file number.
		///           </param>
		/// <param name="Value">
		///               Required. Valid variable name that contains data written to disk.
		///           </param>
		/// <param name="RecordNumber">
		///               Optional. Record number (Random mode files) or byte number (Binary mode files) at which writing starts.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060002AA RID: 682 RVA: 0x0000DFA4 File Offset: 0x0000CFA4
		public static void FilePut(int FileNumber, DateTime Value, long RecordNumber = -1L)
		{
			try
			{
				FileSystem.ValidateGetPutRecordNumber(RecordNumber);
				Assembly callingAssembly = Assembly.GetCallingAssembly();
				FileSystem.GetStream(callingAssembly, FileNumber, (OpenModeTypes)36).Put(Value, RecordNumber);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		///               Writes display-formatted data to a sequential file.
		///           </summary>
		/// <param name="FileNumber">
		///               Required. Any valid file number.
		///           </param>
		/// <param name="Output">
		///               Optional. Zero or more comma-delimited expressions to write to a file.
		///
		///               The <paramref name="Output" /> argument settings are: 
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060002AB RID: 683 RVA: 0x0000DFE4 File Offset: 0x0000CFE4
		public static void Print(int FileNumber, params object[] Output)
		{
			try
			{
				Assembly callingAssembly = Assembly.GetCallingAssembly();
				FileSystem.GetStream(callingAssembly, FileNumber).Print(Output);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		///               Writes display-formatted data to a sequential file.
		///           </summary>
		/// <param name="FileNumber">
		///               Required. Any valid file number.
		///           </param>
		/// <param name="Output">
		///               Optional. Zero or more comma-delimited expressions to write to a file.
		///
		///               The <paramref name="Output" /> argument settings are: 
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060002AC RID: 684 RVA: 0x0000E01C File Offset: 0x0000D01C
		public static void PrintLine(int FileNumber, params object[] Output)
		{
			try
			{
				Assembly callingAssembly = Assembly.GetCallingAssembly();
				FileSystem.GetStream(callingAssembly, FileNumber).PrintLine(Output);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		///               Reads data from an open sequential file and assigns the data to variables.
		///           </summary>
		/// <param name="FileNumber">
		///               Required. Any valid file number.
		///           </param>
		/// <param name="Value">
		///               Required. Variable that is assigned the values read from the file—cannot be an array or object variable.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060002AD RID: 685 RVA: 0x0000E054 File Offset: 0x0000D054
		public static void Input(int FileNumber, ref object Value)
		{
			try
			{
				Assembly callingAssembly = Assembly.GetCallingAssembly();
				FileSystem.GetStream(callingAssembly, FileNumber).Input(ref Value);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		///               Reads data from an open sequential file and assigns the data to variables.
		///           </summary>
		/// <param name="FileNumber">
		///               Required. Any valid file number.
		///           </param>
		/// <param name="Value">
		///               Required. Variable that is assigned the values read from the file—cannot be an array or object variable.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060002AE RID: 686 RVA: 0x0000E08C File Offset: 0x0000D08C
		public static void Input(int FileNumber, ref bool Value)
		{
			try
			{
				Assembly callingAssembly = Assembly.GetCallingAssembly();
				FileSystem.GetStream(callingAssembly, FileNumber).Input(ref Value);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		///               Reads data from an open sequential file and assigns the data to variables.
		///           </summary>
		/// <param name="FileNumber">
		///               Required. Any valid file number.
		///           </param>
		/// <param name="Value">
		///               Required. Variable that is assigned the values read from the file—cannot be an array or object variable.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060002AF RID: 687 RVA: 0x0000E0C4 File Offset: 0x0000D0C4
		public static void Input(int FileNumber, ref byte Value)
		{
			try
			{
				Assembly callingAssembly = Assembly.GetCallingAssembly();
				FileSystem.GetStream(callingAssembly, FileNumber).Input(ref Value);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		///               Reads data from an open sequential file and assigns the data to variables.
		///           </summary>
		/// <param name="FileNumber">
		///               Required. Any valid file number.
		///           </param>
		/// <param name="Value">
		///               Required. Variable that is assigned the values read from the file—cannot be an array or object variable.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060002B0 RID: 688 RVA: 0x0000E0FC File Offset: 0x0000D0FC
		public static void Input(int FileNumber, ref short Value)
		{
			try
			{
				Assembly callingAssembly = Assembly.GetCallingAssembly();
				FileSystem.GetStream(callingAssembly, FileNumber).Input(ref Value);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		///               Reads data from an open sequential file and assigns the data to variables.
		///           </summary>
		/// <param name="FileNumber">
		///               Required. Any valid file number.
		///           </param>
		/// <param name="Value">
		///               Required. Variable that is assigned the values read from the file—cannot be an array or object variable.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060002B1 RID: 689 RVA: 0x0000E134 File Offset: 0x0000D134
		public static void Input(int FileNumber, ref int Value)
		{
			try
			{
				Assembly callingAssembly = Assembly.GetCallingAssembly();
				FileSystem.GetStream(callingAssembly, FileNumber).Input(ref Value);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		///               Reads data from an open sequential file and assigns the data to variables.
		///           </summary>
		/// <param name="FileNumber">
		///               Required. Any valid file number.
		///           </param>
		/// <param name="Value">
		///               Required. Variable that is assigned the values read from the file—cannot be an array or object variable.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060002B2 RID: 690 RVA: 0x0000E16C File Offset: 0x0000D16C
		public static void Input(int FileNumber, ref long Value)
		{
			try
			{
				Assembly callingAssembly = Assembly.GetCallingAssembly();
				FileSystem.GetStream(callingAssembly, FileNumber).Input(ref Value);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		///               Reads data from an open sequential file and assigns the data to variables.
		///           </summary>
		/// <param name="FileNumber">
		///               Required. Any valid file number.
		///           </param>
		/// <param name="Value">
		///               Required. Variable that is assigned the values read from the file—cannot be an array or object variable.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060002B3 RID: 691 RVA: 0x0000E1A4 File Offset: 0x0000D1A4
		public static void Input(int FileNumber, ref char Value)
		{
			try
			{
				Assembly callingAssembly = Assembly.GetCallingAssembly();
				FileSystem.GetStream(callingAssembly, FileNumber).Input(ref Value);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		///               Reads data from an open sequential file and assigns the data to variables.
		///           </summary>
		/// <param name="FileNumber">
		///               Required. Any valid file number.
		///           </param>
		/// <param name="Value">
		///               Required. Variable that is assigned the values read from the file—cannot be an array or object variable.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060002B4 RID: 692 RVA: 0x0000E1DC File Offset: 0x0000D1DC
		public static void Input(int FileNumber, ref float Value)
		{
			try
			{
				Assembly callingAssembly = Assembly.GetCallingAssembly();
				FileSystem.GetStream(callingAssembly, FileNumber).Input(ref Value);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		///               Reads data from an open sequential file and assigns the data to variables.
		///           </summary>
		/// <param name="FileNumber">
		///               Required. Any valid file number.
		///           </param>
		/// <param name="Value">
		///               Required. Variable that is assigned the values read from the file—cannot be an array or object variable.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060002B5 RID: 693 RVA: 0x0000E214 File Offset: 0x0000D214
		public static void Input(int FileNumber, ref double Value)
		{
			try
			{
				Assembly callingAssembly = Assembly.GetCallingAssembly();
				FileSystem.GetStream(callingAssembly, FileNumber).Input(ref Value);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		///               Reads data from an open sequential file and assigns the data to variables.
		///           </summary>
		/// <param name="FileNumber">
		///               Required. Any valid file number.
		///           </param>
		/// <param name="Value">
		///               Required. Variable that is assigned the values read from the file—cannot be an array or object variable.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060002B6 RID: 694 RVA: 0x0000E24C File Offset: 0x0000D24C
		public static void Input(int FileNumber, ref decimal Value)
		{
			try
			{
				Assembly callingAssembly = Assembly.GetCallingAssembly();
				FileSystem.GetStream(callingAssembly, FileNumber).Input(ref Value);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		///               Reads data from an open sequential file and assigns the data to variables.
		///           </summary>
		/// <param name="FileNumber">
		///               Required. Any valid file number.
		///           </param>
		/// <param name="Value">
		///               Required. Variable that is assigned the values read from the file—cannot be an array or object variable.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060002B7 RID: 695 RVA: 0x0000E284 File Offset: 0x0000D284
		public static void Input(int FileNumber, ref string Value)
		{
			try
			{
				Assembly callingAssembly = Assembly.GetCallingAssembly();
				FileSystem.GetStream(callingAssembly, FileNumber).Input(ref Value);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		///               Reads data from an open sequential file and assigns the data to variables.
		///           </summary>
		/// <param name="FileNumber">
		///               Required. Any valid file number.
		///           </param>
		/// <param name="Value">
		///               Required. Variable that is assigned the values read from the file—cannot be an array or object variable.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060002B8 RID: 696 RVA: 0x0000E2BC File Offset: 0x0000D2BC
		public static void Input(int FileNumber, ref DateTime Value)
		{
			try
			{
				Assembly callingAssembly = Assembly.GetCallingAssembly();
				FileSystem.GetStream(callingAssembly, FileNumber).Input(ref Value);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		///               Writes data to a sequential file. Data written with Write is usually read from a file by using Input.
		///           </summary>
		/// <param name="FileNumber">
		///               Required. An Integer expression that contains any valid file number.
		///           </param>
		/// <param name="Output">
		///               Optional. One or more comma-delimited expressions to write to a file.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060002B9 RID: 697 RVA: 0x0000E2F4 File Offset: 0x0000D2F4
		public static void Write(int FileNumber, params object[] Output)
		{
			try
			{
				Assembly callingAssembly = Assembly.GetCallingAssembly();
				FileSystem.GetStream(callingAssembly, FileNumber).WriteHelper(Output);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		///               Writes data to a sequential file. Data written with Write is usually read from a file by using Input.
		///           </summary>
		/// <param name="FileNumber">
		///               Required. An Integer expression that contains any valid file number.
		///           </param>
		/// <param name="Output">
		///               Optional. One or more comma-delimited expressions to write to a file.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060002BA RID: 698 RVA: 0x0000E32C File Offset: 0x0000D32C
		public static void WriteLine(int FileNumber, params object[] Output)
		{
			try
			{
				Assembly callingAssembly = Assembly.GetCallingAssembly();
				FileSystem.GetStream(callingAssembly, FileNumber).WriteLineHelper(Output);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		///               Returns String value that contains characters from a file opened in Input or Binary mode. The My feature gives you better productivity and performance in file I/O operations than InputString. For more information, see My.Computer.FileSystem Object.
		///           </summary>
		/// <returns>
		///               Returns String value that contains characters from a file opened in Input or Binary mode. The My feature gives you better productivity and performance in file I/O operations than InputString. For more information, see My.Computer.FileSystem Object.
		///           </returns>
		/// <param name="FileNumber">
		///               Required. Any valid file number.
		///           </param>
		/// <param name="CharCount">
		///               Required. Any valid numeric expression specifying the number of characters to read.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060002BB RID: 699 RVA: 0x0000E364 File Offset: 0x0000D364
		public static string InputString(int FileNumber, int CharCount)
		{
			string result;
			try
			{
				if (CharCount < 0 || (double)CharCount > 1073741823.5)
				{
					throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
					{
						"CharCount"
					}));
				}
				Assembly callingAssembly = Assembly.GetCallingAssembly();
				VB6File channelObj = FileSystem.GetChannelObj(callingAssembly, FileNumber);
				channelObj.Lock();
				try
				{
					result = channelObj.InputString(CharCount);
				}
				finally
				{
					channelObj.Unlock();
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
			return result;
		}

		/// <summary>
		///               Reads a single line from an open sequential file and assigns it to a String variable.
		///           </summary>
		/// <returns>
		///               Reads a single line from an open sequential file and assigns it to a String variable.
		///           </returns>
		/// <param name="FileNumber">
		///               Required. Any valid file number.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060002BC RID: 700 RVA: 0x0000E3EC File Offset: 0x0000D3EC
		public static string LineInput(int FileNumber)
		{
			Assembly callingAssembly = Assembly.GetCallingAssembly();
			VB6File stream = FileSystem.GetStream(callingAssembly, FileNumber);
			FileSystem.CheckInputCapable(stream);
			if (stream.EOF())
			{
				throw ExceptionUtils.VbMakeException(62);
			}
			return stream.LineInput();
		}

		/// <summary>
		///               Controls access by other processes to all or part of a file opened by using the Open function. The My feature gives you better productivity and performance in file I/O operations than Lock and Unlock. For more information, see My.Computer.FileSystem Object.
		///           </summary>
		/// <param name="FileNumber">
		///               Required. Any valid file number.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060002BD RID: 701 RVA: 0x0000E424 File Offset: 0x0000D424
		public static void Lock(int FileNumber)
		{
			Assembly callingAssembly = Assembly.GetCallingAssembly();
			FileSystem.GetStream(callingAssembly, FileNumber).Lock();
		}

		/// <summary>
		///               Controls access by other processes to all or part of a file opened by using the Open function. The My feature gives you better productivity and performance in file I/O operations than Lock and Unlock. For more information, see My.Computer.FileSystem Object.
		///           </summary>
		/// <param name="FileNumber">
		///               Required. Any valid file number.
		///           </param>
		/// <param name="Record">
		///               Optional. Number of the only record or byte to lock or unlock
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060002BE RID: 702 RVA: 0x0000E444 File Offset: 0x0000D444
		public static void Lock(int FileNumber, long Record)
		{
			Assembly callingAssembly = Assembly.GetCallingAssembly();
			FileSystem.GetStream(callingAssembly, FileNumber).Lock(Record);
		}

		/// <summary>
		///               Controls access by other processes to all or part of a file opened by using the Open function. The My feature gives you better productivity and performance in file I/O operations than Lock and Unlock. For more information, see My.Computer.FileSystem Object.
		///           </summary>
		/// <param name="FileNumber">
		///               Required. Any valid file number.
		///           </param>
		/// <param name="FromRecord">
		///               Optional. Number of the first record or byte to lock or unlock.
		///           </param>
		/// <param name="ToRecord">
		///               Optional. Number of the last record or byte to lock or unlock.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060002BF RID: 703 RVA: 0x0000E464 File Offset: 0x0000D464
		public static void Lock(int FileNumber, long FromRecord, long ToRecord)
		{
			Assembly callingAssembly = Assembly.GetCallingAssembly();
			FileSystem.GetStream(callingAssembly, FileNumber).Lock(FromRecord, ToRecord);
		}

		/// <summary>
		///               Controls access by other processes to all or part of a file opened by using the Open function. The My feature gives you better productivity and performance in file I/O operations than Lock and Unlock. For more information, see My.Computer.FileSystem Object.
		///           </summary>
		/// <param name="FileNumber">
		///               Required. Any valid file number.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060002C0 RID: 704 RVA: 0x0000E488 File Offset: 0x0000D488
		public static void Unlock(int FileNumber)
		{
			Assembly callingAssembly = Assembly.GetCallingAssembly();
			FileSystem.GetStream(callingAssembly, FileNumber).Unlock();
		}

		/// <summary>
		///               Controls access by other processes to all or part of a file opened by using the Open function. The My feature gives you better productivity and performance in file I/O operations than Lock and Unlock. For more information, see My.Computer.FileSystem Object.
		///           </summary>
		/// <param name="FileNumber">
		///               Required. Any valid file number.
		///           </param>
		/// <param name="Record">
		///               Optional. Number of the only record or byte to lock or unlock
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060002C1 RID: 705 RVA: 0x0000E4A8 File Offset: 0x0000D4A8
		public static void Unlock(int FileNumber, long Record)
		{
			Assembly callingAssembly = Assembly.GetCallingAssembly();
			FileSystem.GetStream(callingAssembly, FileNumber).Unlock(Record);
		}

		/// <summary>
		///               Controls access by other processes to all or part of a file opened by using the Open function. The My feature gives you better productivity and performance in file I/O operations than Lock and Unlock. For more information, see My.Computer.FileSystem Object.
		///           </summary>
		/// <param name="FileNumber">
		///               Required. Any valid file number.
		///           </param>
		/// <param name="FromRecord">
		///               Optional. Number of the first record or byte to lock or unlock.
		///           </param>
		/// <param name="ToRecord">
		///               Optional. Number of the last record or byte to lock or unlock.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060002C2 RID: 706 RVA: 0x0000E4C8 File Offset: 0x0000D4C8
		public static void Unlock(int FileNumber, long FromRecord, long ToRecord)
		{
			Assembly callingAssembly = Assembly.GetCallingAssembly();
			FileSystem.GetStream(callingAssembly, FileNumber).Unlock(FromRecord, ToRecord);
		}

		/// <summary>
		///               Assigns an output line width to a file opened by using the FileOpen function.
		///           </summary>
		/// <param name="FileNumber">
		///               Required. Any valid file number.
		///           </param>
		/// <param name="RecordWidth">
		///               Required. Numeric expression in the range 0–255, inclusive, which indicates how many characters appear on a line before a new line is started. If <paramref name="RecordWidth" /> equals 0, there is no limit to the length of a line. The default value for <paramref name="RecordWidth" /> is 0.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060002C3 RID: 707 RVA: 0x0000E4EC File Offset: 0x0000D4EC
		public static void FileWidth(int FileNumber, int RecordWidth)
		{
			Assembly callingAssembly = Assembly.GetCallingAssembly();
			FileSystem.GetStream(callingAssembly, FileNumber).SetWidth(RecordWidth);
		}

		/// <summary>
		///               Returns an Integer value that represents the next file number available for use by the FileOpen function.
		///           </summary>
		/// <returns>
		///               Returns an Integer value that represents the next file number available for use by the FileOpen function.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060002C4 RID: 708 RVA: 0x0000E50C File Offset: 0x0000D50C
		public static int FreeFile()
		{
			Assembly callingAssembly = Assembly.GetCallingAssembly();
			AssemblyData assemblyData = ProjectData.GetProjectData().GetAssemblyData(callingAssembly);
			int num = 1;
			checked
			{
				while (assemblyData.GetChannelObj(num) != null)
				{
					num++;
					if (num > 255)
					{
						throw ExceptionUtils.VbMakeException(67);
					}
				}
				return num;
			}
		}

		/// <summary>
		///               Returns a Long specifying the current read/write position in a file opened by using the FileOpen function, or sets the position for the next read/write operation in a file opened by using the FileOpen function. The My feature gives you better productivity and performance in file I/O operations than Seek. For more information, see My.Computer.FileSystem Object.
		///           </summary>
		/// <param name="FileNumber">
		///               Required. An Integer that contains a valid file number.
		///           </param>
		/// <param name="Position">
		///               Required. Number in the range 1–2,147,483,647, inclusive, that indicates where the next read/write operation should occur.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060002C5 RID: 709 RVA: 0x0000E550 File Offset: 0x0000D550
		public static void Seek(int FileNumber, long Position)
		{
			Assembly callingAssembly = Assembly.GetCallingAssembly();
			FileSystem.GetStream(callingAssembly, FileNumber).Seek(Position);
		}

		/// <summary>
		///               Returns a Long specifying the current read/write position in a file opened by using the FileOpen function, or sets the position for the next read/write operation in a file opened by using the FileOpen function. The My feature gives you better productivity and performance in file I/O operations than Seek. For more information, see My.Computer.FileSystem Object.
		///           </summary>
		/// <returns>
		///               Returns a Long specifying the current read/write position in a file opened by using the FileOpen function, or sets the position for the next read/write operation in a file opened by using the FileOpen function. The My feature gives you better productivity and performance in file I/O operations than Seek. For more information, see My.Computer.FileSystem Object.
		///           </returns>
		/// <param name="FileNumber">
		///               Required. An Integer that contains a valid file number.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060002C6 RID: 710 RVA: 0x0000E570 File Offset: 0x0000D570
		public static long Seek(int FileNumber)
		{
			Assembly callingAssembly = Assembly.GetCallingAssembly();
			return FileSystem.GetStream(callingAssembly, FileNumber).Seek();
		}

		/// <summary>
		///               Returns a Boolean value True when the end of a file opened for Random or sequential Input has been reached.
		///           </summary>
		/// <returns>
		///               Returns a Boolean value True when the end of a file opened for Random or sequential Input has been reached.
		///           </returns>
		/// <param name="FileNumber">
		///               Required. An Integer that contains any valid file number.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060002C7 RID: 711 RVA: 0x0000E590 File Offset: 0x0000D590
		public static bool EOF(int FileNumber)
		{
			Assembly callingAssembly = Assembly.GetCallingAssembly();
			return FileSystem.GetStream(callingAssembly, FileNumber).EOF();
		}

		/// <summary>
		///               Returns a Long value that specifies the current read/write position in an open file.
		///           </summary>
		/// <returns>
		///               Returns a Long value that specifies the current read/write position in an open file.
		///           </returns>
		/// <param name="FileNumber">
		///               Required. Any valid Integer file number.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060002C8 RID: 712 RVA: 0x0000E5B0 File Offset: 0x0000D5B0
		public static long Loc(int FileNumber)
		{
			Assembly callingAssembly = Assembly.GetCallingAssembly();
			return FileSystem.GetStream(callingAssembly, FileNumber).LOC();
		}

		/// <summary>
		///               Returns a Long representing the size, in bytes, of a file opened by using the FileOpen function. The My feature gives you better productivity and performance in file I/O operations than LOF. For more information, see My.Computer.FileSystem Object.
		///           </summary>
		/// <returns>
		///               Returns a Long representing the size, in bytes, of a file opened by using the FileOpen function. The My feature gives you better productivity and performance in file I/O operations than LOF. For more information, see My.Computer.FileSystem Object.
		///           </returns>
		/// <param name="FileNumber">
		///               Required. An Integer that contains a valid file number.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060002C9 RID: 713 RVA: 0x0000E5D0 File Offset: 0x0000D5D0
		public static long LOF(int FileNumber)
		{
			Assembly callingAssembly = Assembly.GetCallingAssembly();
			return FileSystem.GetStream(callingAssembly, FileNumber).LOF();
		}

		/// <summary>
		///               Used with the Print or PrintLine functions to position output.
		///           </summary>
		/// <returns>
		///               Used with the Print or PrintLine functions to position output.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060002CA RID: 714 RVA: 0x0000E5F0 File Offset: 0x0000D5F0
		public static TabInfo TAB()
		{
			TabInfo result;
			result.Column = -1;
			return result;
		}

		/// <summary>
		///               Used with the Print or PrintLine functions to position output.
		///           </summary>
		/// <returns>
		///               Used with the Print or PrintLine functions to position output.
		///           </returns>
		/// <param name="Column">
		///               Optional. The column number moved to before displaying or printing the next expression in a list. If omitted, TAB moves the insertion point to the start of the next print zone. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060002CB RID: 715 RVA: 0x0000E608 File Offset: 0x0000D608
		public static TabInfo TAB(short Column)
		{
			if (Column < 1)
			{
				Column = 1;
			}
			TabInfo result;
			result.Column = Column;
			return result;
		}

		/// <summary>
		///               Used with the Print or PrintLine function to position output.
		///           </summary>
		/// <returns>
		///               Used with the Print or PrintLine function to position output.
		///           </returns>
		/// <param name="Count">
		///               Required. The number of spaces to insert before displaying or printing the next expression in a list.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060002CC RID: 716 RVA: 0x0000E628 File Offset: 0x0000D628
		public static SpcInfo SPC(short Count)
		{
			if (Count < 1)
			{
				Count = 0;
			}
			SpcInfo result;
			result.Count = Count;
			return result;
		}

		/// <summary>
		///               Returns an enumeration representing the file mode for files opened using the FileOpen function. The My.Computer.FileSystem Object gives you better productivity and performance in file I/O operations than the FileAttr function. See My.Computer.FileSystem.GetFileInfo Method for more information.
		///           </summary>
		/// <returns>
		///               Value 1, Mode OpenMode.Input. Value 2, Mode OpenMode.Output. Value 4, Mode OpenMode.Random. Value 8, Mode OpenMode.Append. Value 32, Mode OpenMode.Binary. </returns>
		/// <param name="FileNumber">
		///               Required. Integer. Any valid file number.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060002CD RID: 717 RVA: 0x0000E648 File Offset: 0x0000D648
		public static OpenMode FileAttr(int FileNumber)
		{
			Assembly callingAssembly = Assembly.GetCallingAssembly();
			return FileSystem.GetStream(callingAssembly, FileNumber).GetMode();
		}

		/// <summary>
		///               Closes all disk files opened by using the FileOpen function. The My feature gives you better productivity and performance in file I/O operations than Reset. For more information, see My.Computer.FileSystem Object.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" PathDiscovery="*AllFiles*" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060002CE RID: 718 RVA: 0x0000E668 File Offset: 0x0000D668
		public static void Reset()
		{
			FileSystem.CloseAllFiles(Assembly.GetCallingAssembly());
		}

		/// <summary>
		///               Renames a disk file or directory. The My feature gives you better productivity and performance in file I/O operations than Rename. For more information, see My.Computer.FileSystem Object.
		///           </summary>
		/// <param name="OldPath">
		///               Required. String expression that specifies the existing file name and location. <paramref name="OldPath" /> may include the directory, and drive, of the file.
		///           </param>
		/// <param name="NewPath">
		///               Required. String expression that specifies the new file name and location. <paramref name="NewPath" /> may include directory and drive of the destination location. The file name specified by <paramref name="NewPath" /> cannot already exist.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060002CF RID: 719 RVA: 0x0000E674 File Offset: 0x0000D674
		public static void Rename(string OldPath, string NewPath)
		{
			AssemblyData assemblyData = ProjectData.GetProjectData().GetAssemblyData(Assembly.GetCallingAssembly());
			OldPath = FileSystem.VB6CheckPathname(assemblyData, OldPath, (OpenMode)(-1));
			NewPath = FileSystem.VB6CheckPathname(assemblyData, NewPath, (OpenMode)(-1));
			new FileIOPermission(FileIOPermissionAccess.Read | FileIOPermissionAccess.Write, OldPath).Demand();
			new FileIOPermission(FileIOPermissionAccess.Write, NewPath).Demand();
			int num = UnsafeNativeMethods.MoveFile(OldPath, NewPath);
			if (num != 0)
			{
				return;
			}
			int lastWin32Error = Marshal.GetLastWin32Error();
			int num2 = lastWin32Error;
			if (num2 == 2)
			{
				throw ExceptionUtils.VbMakeException(53);
			}
			if (num2 == 80 || num2 == 183)
			{
				throw ExceptionUtils.VbMakeException(58);
			}
			if (num2 == 12)
			{
				throw ExceptionUtils.VbMakeException(75);
			}
			if (num2 == 17)
			{
				throw ExceptionUtils.VbMakeException(74);
			}
			throw ExceptionUtils.VbMakeException(5);
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x0000E714 File Offset: 0x0000D714
		private static VB6File GetStream(Assembly assem, int FileNumber)
		{
			return FileSystem.GetStream(assem, FileNumber, (OpenModeTypes)47);
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x0000E72C File Offset: 0x0000D72C
		private static VB6File GetStream(Assembly assem, int FileNumber, OpenModeTypes mode)
		{
			if (FileNumber < 1 || FileNumber > 255)
			{
				throw ExceptionUtils.VbMakeException(52);
			}
			VB6File channelObj = FileSystem.GetChannelObj(assem, FileNumber);
			if ((FileSystem.OpenModeTypesFromOpenMode(channelObj.GetMode()) | mode) == (OpenModeTypes)0)
			{
				throw ExceptionUtils.VbMakeException(54);
			}
			return channelObj;
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x0000E770 File Offset: 0x0000D770
		private static OpenModeTypes OpenModeTypesFromOpenMode(OpenMode om)
		{
			if (om == OpenMode.Input)
			{
				return OpenModeTypes.Input;
			}
			if (om == OpenMode.Output)
			{
				return OpenModeTypes.Output;
			}
			if (om == OpenMode.Append)
			{
				return OpenModeTypes.Append;
			}
			if (om == OpenMode.Binary)
			{
				return OpenModeTypes.Binary;
			}
			if (om == OpenMode.Random)
			{
				return OpenModeTypes.Random;
			}
			if (om == (OpenMode)(-1))
			{
				return OpenModeTypes.Any;
			}
			throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue"), "om");
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x0000E7B8 File Offset: 0x0000D7B8
		internal static void CloseAllFiles(Assembly assem)
		{
			FileSystem.CloseAllFiles(ProjectData.GetProjectData().GetAssemblyData(assem));
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x0000E7CC File Offset: 0x0000D7CC
		internal static void CloseAllFiles(AssemblyData oAssemblyData)
		{
			int num = 1;
			checked
			{
				do
				{
					FileSystem.InternalCloseFile(oAssemblyData, num);
					num++;
				}
				while (num <= 255);
			}
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x0000E7F0 File Offset: 0x0000D7F0
		private static void InternalCloseFile(AssemblyData oAssemblyData, int FileNumber)
		{
			if (FileNumber == 0)
			{
				FileSystem.CloseAllFiles(oAssemblyData);
				return;
			}
			VB6File channelOrNull = FileSystem.GetChannelOrNull(oAssemblyData, FileNumber);
			if (channelOrNull != null)
			{
				oAssemblyData.SetChannelObj(FileNumber, null);
				if (channelOrNull != null)
				{
					channelOrNull.CloseFile();
				}
			}
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x0000E828 File Offset: 0x0000D828
		internal static string VB6CheckPathname(AssemblyData oAssemblyData, string sPath, OpenMode mode)
		{
			if (sPath.IndexOf('?') != -1 || sPath.IndexOf('*') != -1)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_InvalidPathChars1", new string[]
				{
					sPath
				}));
			}
			string fullName = new FileInfo(sPath).FullName;
			if (FileSystem.CheckFileOpen(oAssemblyData, fullName, FileSystem.OpenModeTypesFromOpenMode(mode)))
			{
				throw ExceptionUtils.VbMakeException(55);
			}
			return fullName;
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x0000E88C File Offset: 0x0000D88C
		internal static bool CheckFileOpen(AssemblyData oAssemblyData, string sPath, OpenModeTypes NewFileMode)
		{
			int num = 255;
			int num2 = 1;
			int num3 = num;
			checked
			{
				for (int i = num2; i <= num3; i++)
				{
					VB6File channelOrNull = FileSystem.GetChannelOrNull(oAssemblyData, i);
					if (channelOrNull != null)
					{
						OpenMode mode = channelOrNull.GetMode();
						if (string.Compare(sPath, channelOrNull.GetAbsolutePath(), StringComparison.OrdinalIgnoreCase) == 0)
						{
							if (NewFileMode == OpenModeTypes.Any)
							{
								return true;
							}
							if ((NewFileMode | (OpenModeTypes)mode) != OpenModeTypes.Input && (NewFileMode | (OpenModeTypes)mode | OpenModeTypes.Binary | OpenModeTypes.Random) != (OpenModeTypes)36)
							{
								return true;
							}
						}
					}
				}
				return false;
			}
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x0000E8F4 File Offset: 0x0000D8F4
		private static void vbIOOpenFile(Assembly assem, int FileNumber, string FileName, OpenMode Mode, OpenAccess Access, OpenShare Share, int RecordLength)
		{
			AssemblyData assemblyData = ProjectData.GetProjectData().GetAssemblyData(assem);
			if (FileSystem.GetChannelOrNull(assemblyData, FileNumber) != null)
			{
				throw ExceptionUtils.VbMakeException(55);
			}
			if (FileName == null || FileName.Length == 0)
			{
				throw ExceptionUtils.VbMakeException(75);
			}
			FileName = new FileInfo(FileName).FullName;
			if (FileSystem.CheckFileOpen(assemblyData, FileName, FileSystem.OpenModeTypesFromOpenMode(Mode)))
			{
				throw ExceptionUtils.VbMakeException(55);
			}
			if (RecordLength != -1 && RecordLength <= 0)
			{
				throw ExceptionUtils.VbMakeException(5);
			}
			if (Mode == OpenMode.Binary)
			{
				RecordLength = 1;
			}
			else if (RecordLength == -1)
			{
				if (Mode == OpenMode.Random)
				{
					RecordLength = 128;
				}
				else
				{
					RecordLength = 512;
				}
			}
			if (Share == OpenShare.Default)
			{
				Share = OpenShare.LockReadWrite;
			}
			VB6File oFile;
			if (Mode == OpenMode.Input)
			{
				if (Access != OpenAccess.Read && Access != OpenAccess.Default)
				{
					throw new ArgumentException(Utils.GetResourceString("FileSystem_IllegalInputAccess"));
				}
				oFile = new VB6InputFile(FileName, Share);
			}
			else if (Mode == OpenMode.Output)
			{
				if (Access != OpenAccess.Write && Access != OpenAccess.Default)
				{
					throw new ArgumentException(Utils.GetResourceString("FileSystem_IllegalOutputAccess"));
				}
				oFile = new VB6OutputFile(FileName, Share, false);
			}
			else if (Mode == OpenMode.Random)
			{
				if (Access == OpenAccess.Default)
				{
					Access = OpenAccess.ReadWrite;
				}
				oFile = new VB6RandomFile(FileName, Access, Share, RecordLength);
			}
			else if (Mode == OpenMode.Append)
			{
				if (Access != OpenAccess.Write && Access != OpenAccess.ReadWrite && Access != OpenAccess.Default)
				{
					throw new ArgumentException(Utils.GetResourceString("FileSystem_IllegalAppendAccess"));
				}
				oFile = new VB6OutputFile(FileName, Share, true);
			}
			else
			{
				if (Mode != OpenMode.Binary)
				{
					throw ExceptionUtils.VbMakeException(51);
				}
				if (Access == OpenAccess.Default)
				{
					Access = OpenAccess.ReadWrite;
				}
				oFile = new VB6BinaryFile(FileName, Access, Share);
			}
			FileSystem.AddFileToList(assemblyData, FileNumber, oFile);
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x0000EA60 File Offset: 0x0000DA60
		private static void AddFileToList(AssemblyData oAssemblyData, int FileNumber, VB6File oFile)
		{
			if (oFile == null)
			{
				throw ExceptionUtils.VbMakeException(51);
			}
			oFile.OpenFile();
			oAssemblyData.SetChannelObj(FileNumber, oFile);
		}

		// Token: 0x060002DA RID: 730 RVA: 0x0000EA7C File Offset: 0x0000DA7C
		internal static VB6File GetChannelObj(Assembly assem, int FileNumber)
		{
			VB6File channelOrNull = FileSystem.GetChannelOrNull(ProjectData.GetProjectData().GetAssemblyData(assem), FileNumber);
			if (channelOrNull == null)
			{
				throw ExceptionUtils.VbMakeException(52);
			}
			return channelOrNull;
		}

		// Token: 0x060002DB RID: 731 RVA: 0x0000EAA8 File Offset: 0x0000DAA8
		private static VB6File GetChannelOrNull(AssemblyData oAssemblyData, int FileNumber)
		{
			return oAssemblyData.GetChannelObj(FileNumber);
		}

		// Token: 0x060002DC RID: 732 RVA: 0x0000EABC File Offset: 0x0000DABC
		private static void CheckInputCapable(VB6File oFile)
		{
			if (!oFile.CanInput())
			{
				throw ExceptionUtils.VbMakeException(54);
			}
		}

		// Token: 0x04000176 RID: 374
		private const int ERROR_ACCESS_DENIED = 5;

		// Token: 0x04000177 RID: 375
		private const int ERROR_FILE_NOT_FOUND = 2;

		// Token: 0x04000178 RID: 376
		private const int ERROR_BAD_NETPATH = 53;

		// Token: 0x04000179 RID: 377
		private const int ERROR_INVALID_PARAMETER = 87;

		// Token: 0x0400017A RID: 378
		private const int ERROR_WRITE_PROTECT = 19;

		// Token: 0x0400017B RID: 379
		private const int ERROR_FILE_EXISTS = 80;

		// Token: 0x0400017C RID: 380
		private const int ERROR_ALREADY_EXISTS = 183;

		// Token: 0x0400017D RID: 381
		private const int ERROR_INVALID_ACCESS = 12;

		// Token: 0x0400017E RID: 382
		private const int ERROR_NOT_SAME_DEVICE = 17;

		// Token: 0x0400017F RID: 383
		internal const int FIRST_LOCAL_CHANNEL = 1;

		// Token: 0x04000180 RID: 384
		internal const int LAST_LOCAL_CHANNEL = 255;

		// Token: 0x04000181 RID: 385
		private const int A_NORMAL = 0;

		// Token: 0x04000182 RID: 386
		private const int A_RDONLY = 1;

		// Token: 0x04000183 RID: 387
		private const int A_HIDDEN = 2;

		// Token: 0x04000184 RID: 388
		private const int A_SYSTEM = 4;

		// Token: 0x04000185 RID: 389
		private const int A_VOLID = 8;

		// Token: 0x04000186 RID: 390
		private const int A_SUBDIR = 16;

		// Token: 0x04000187 RID: 391
		private const int A_ARCH = 32;

		// Token: 0x04000188 RID: 392
		private const int A_ALLBITS = 63;

		// Token: 0x04000189 RID: 393
		internal const string sTimeFormat = "T";

		// Token: 0x0400018A RID: 394
		internal const string sDateFormat = "d";

		// Token: 0x0400018B RID: 395
		internal const string sDateTimeFormat = "F";

		// Token: 0x0400018C RID: 396
		internal static readonly DateTimeFormatInfo m_WriteDateFormatInfo = FileSystem.InitializeWriteDateFormatInfo();

		// Token: 0x02000043 RID: 67
		internal enum vbFileType
		{
			// Token: 0x0400018E RID: 398
			vbPrintFile,
			// Token: 0x0400018F RID: 399
			vbWriteFile
		}
	}
}
