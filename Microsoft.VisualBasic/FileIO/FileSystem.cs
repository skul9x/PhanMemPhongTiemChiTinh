using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Microsoft.VisualBasic.FileIO
{
	/// <summary>
	///               Provides properties and methods for working with drives, files, and directories.
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x02000031 RID: 49
	[HostProtection(SecurityAction.LinkDemand, Resources = HostProtectionResource.ExternalProcessMgmt)]
	public class FileSystem
	{
		/// <summary>
		///               Returns a read-only collection of all available drive names.
		///           </summary>
		/// <returns>System.Collections.ObjectModel.ReadOnlyCollection (of System.IO.DriveInfo)
		///           </returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission version="1" class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" Unrestricted="true" />
		///   <IPermission version="1" class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" Unrestricted="true" />
		///   <IPermission version="1" class="System.Security.Permissions.RegistryPermission, mscorlib, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" Unrestricted="true" />
		///   <IPermission version="1" class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060001B1 RID: 433 RVA: 0x00008D0C File Offset: 0x00007D0C
		public static ReadOnlyCollection<DriveInfo> Drives
		{
			get
			{
				Collection<DriveInfo> collection = new Collection<DriveInfo>();
				foreach (DriveInfo item in DriveInfo.GetDrives())
				{
					collection.Add(item);
				}
				return new ReadOnlyCollection<DriveInfo>(collection);
			}
		}

		/// <summary>
		///               Gets or sets the current directory.
		///           </summary>
		/// <returns>String.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060001B2 RID: 434 RVA: 0x00008D48 File Offset: 0x00007D48
		// (set) Token: 0x060001B3 RID: 435 RVA: 0x00008D60 File Offset: 0x00007D60
		public static string CurrentDirectory
		{
			get
			{
				return FileSystem.NormalizePath(Directory.GetCurrentDirectory());
			}
			set
			{
				Directory.SetCurrentDirectory(value);
			}
		}

		/// <summary>
		///               Combines two paths and returns a properly formatted path.
		///           </summary>
		/// <returns>String.
		///           </returns>
		/// <param name="baseDirectory">String. First path to be combined. Required. 
		///           </param>
		/// <param name="relativePath">String. Second path to be combined. Required. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060001B4 RID: 436 RVA: 0x00008D68 File Offset: 0x00007D68
		public static string CombinePath(string baseDirectory, string relativePath)
		{
			if (Operators.CompareString(baseDirectory, "", false) == 0)
			{
				throw ExceptionUtils.GetArgumentNullException("baseDirectory", "General_ArgumentEmptyOrNothing_Name", new string[]
				{
					"baseDirectory"
				});
			}
			if (Operators.CompareString(relativePath, "", false) == 0)
			{
				return baseDirectory;
			}
			baseDirectory = Path.GetFullPath(baseDirectory);
			return FileSystem.NormalizePath(Path.Combine(baseDirectory, relativePath));
		}

		/// <summary>
		///               Returns a Boolean indicating whether the specified directory exists.
		///           </summary>
		/// <returns>True if the directory exists; otherwise False.
		///           </returns>
		/// <param name="directory">String. Path of the directory. Required. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060001B5 RID: 437 RVA: 0x00008DCC File Offset: 0x00007DCC
		public static bool DirectoryExists(string directory)
		{
			return Directory.Exists(directory);
		}

		/// <summary>
		///               Returns a Boolean indicating whether the specified file exists.
		///           </summary>
		/// <returns>
		///               Returns True if the file exists; otherwise this method returns False.
		///           </returns>
		/// <param name="file">String. Name and path of the file. Required. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060001B6 RID: 438 RVA: 0x00008DE0 File Offset: 0x00007DE0
		public static bool FileExists(string file)
		{
			return (string.IsNullOrEmpty(file) || !(file.EndsWith(Conversions.ToString(Path.DirectorySeparatorChar), StringComparison.OrdinalIgnoreCase) | file.EndsWith(Conversions.ToString(Path.AltDirectorySeparatorChar), StringComparison.OrdinalIgnoreCase))) && File.Exists(file);
		}

		/// <summary>
		///               Returns a read-only collection of strings representing the names of files containing the specified text.
		///           </summary>
		/// <returns>
		///               Read-only collection of type String.
		///           </returns>
		/// <param name="directory">String. The directory to be searched. Required.
		///           </param>
		/// <param name="containsText">String. The search text. Required.
		///           </param>
		/// <param name="ignoreCase">Boolean. Whether the search should be case-sensitive or not. Default is True. Required.
		///           </param>
		/// <param name="searchType">SearchOption Enumeration. Whether to include subfolders. Default is SearchOption.SearchTopLevelOnly. Required. 
		///           </param>
		// Token: 0x060001B7 RID: 439 RVA: 0x00008E24 File Offset: 0x00007E24
		public static ReadOnlyCollection<string> FindInFiles(string directory, string containsText, bool ignoreCase, SearchOption searchType)
		{
			return FileSystem.FindInFiles(directory, containsText, ignoreCase, searchType, null);
		}

		/// <summary>
		///               Returns a read-only collection of strings representing the names of files containing the specified text.
		///           </summary>
		/// <returns>
		///               Read-only collection of type String.
		///           </returns>
		/// <param name="directory">String. The directory to be searched. Required.
		///           </param>
		/// <param name="containsText">String. The search text. Required.
		///           </param>
		/// <param name="ignoreCase">Boolean. Whether the search should be case-sensitive or not. Default is True. Required.
		///           </param>
		/// <param name="searchType">SearchOption Enumeration. Whether to include subfolders. Default is SearchOption.SearchTopLevelOnly. Required. 
		///           </param>
		/// <param name="fileWildcards">
		///               Array of type String. Pattern to be matched. Required.
		///           </param>
		// Token: 0x060001B8 RID: 440 RVA: 0x00008E3C File Offset: 0x00007E3C
		public static ReadOnlyCollection<string> FindInFiles(string directory, string containsText, bool ignoreCase, SearchOption searchType, params string[] fileWildcards)
		{
			ReadOnlyCollection<string> readOnlyCollection = FileSystem.FindFilesOrDirectories(FileSystem.FileOrDirectory.File, directory, searchType, fileWildcards);
			if (Operators.CompareString(containsText, "", false) != 0)
			{
				Collection<string> collection = new Collection<string>();
				try
				{
					foreach (string text in readOnlyCollection)
					{
						if (FileSystem.FileContainsText(text, containsText, ignoreCase))
						{
							collection.Add(text);
						}
					}
				}
				finally
				{
					IEnumerator<string> enumerator;
					if (enumerator != null)
					{
						enumerator.Dispose();
					}
				}
				return new ReadOnlyCollection<string>(collection);
			}
			return readOnlyCollection;
		}

		/// <summary>
		///               Returns a collection of strings representing the path names of subdirectories within a directory.
		///           </summary>
		/// <returns>
		///               Read-only collection of String.
		///           </returns>
		/// <param name="directory">String. Name and path of directory. Required. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission version="1" class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" Unrestricted="true" />
		///   <IPermission version="1" class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" Unrestricted="true" />
		///   <IPermission version="1" class="System.Security.Permissions.RegistryPermission, mscorlib, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" Unrestricted="true" />
		///   <IPermission version="1" class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060001B9 RID: 441 RVA: 0x00008EBC File Offset: 0x00007EBC
		public static ReadOnlyCollection<string> GetDirectories(string directory)
		{
			return FileSystem.FindFilesOrDirectories(FileSystem.FileOrDirectory.Directory, directory, SearchOption.SearchTopLevelOnly, null);
		}

		/// <summary>
		///               Returns a collection of strings representing the path names of subdirectories within a directory.
		///           </summary>
		/// <returns>
		///               Read-only collection of String.
		///           </returns>
		/// <param name="directory">String. Name and path of directory. Required. 
		///           </param>
		/// <param name="searchType">SearchOption Enumeration. Whether to include subfolders. Default is SearchOption.SearchTopLevelOnly. Required. 
		///           </param>
		/// <param name="wildcards">String. Pattern to match names. Required. 
		///           </param>
		// Token: 0x060001BA RID: 442 RVA: 0x00008ED4 File Offset: 0x00007ED4
		public static ReadOnlyCollection<string> GetDirectories(string directory, SearchOption searchType, params string[] wildcards)
		{
			return FileSystem.FindFilesOrDirectories(FileSystem.FileOrDirectory.Directory, directory, searchType, wildcards);
		}

		/// <summary>
		///               Returns a <see cref="T:System.IO.DirectoryInfo" /> object for the specified path.
		///           </summary>
		/// <returns>
		///   <see cref="T:System.IO.DirectoryInfo" />
		/// </returns>
		/// <param name="directory">String. Path of directory. Required. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060001BB RID: 443 RVA: 0x00008EEC File Offset: 0x00007EEC
		public static DirectoryInfo GetDirectoryInfo(string directory)
		{
			return new DirectoryInfo(directory);
		}

		/// <summary>
		///               Returns a <see cref="T:System.IO.DriveInfo" /> object for the specified drive.
		///           </summary>
		/// <returns>
		///   <see cref="T:System.IO.DriveInfo" />
		/// </returns>
		/// <param name="drive">String. Drive to be examined. Required. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060001BC RID: 444 RVA: 0x00008F00 File Offset: 0x00007F00
		public static DriveInfo GetDriveInfo(string drive)
		{
			return new DriveInfo(drive);
		}

		/// <summary>
		///               Returns a <see cref="T:System.IO.FileInfo" /> object for the specified file.
		///           </summary>
		/// <returns>
		///   <see cref="T:System.IO.FileInfo" />
		/// </returns>
		/// <param name="file">String. Name and path of the file. Required. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060001BD RID: 445 RVA: 0x00008F14 File Offset: 0x00007F14
		public static FileInfo GetFileInfo(string file)
		{
			file = FileSystem.NormalizeFilePath(file, "file");
			return new FileInfo(file);
		}

		/// <summary>
		///               Returns a read-only collection of strings representing the names of files within a directory.
		///           </summary>
		/// <returns>
		///               Read-only collection of strings.
		///           </returns>
		/// <param name="directory">String. Directory to be searched. Required. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission version="1" class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" Unrestricted="true" />
		///   <IPermission version="1" class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" Unrestricted="true" />
		///   <IPermission version="1" class="System.Security.Permissions.RegistryPermission, mscorlib, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" Unrestricted="true" />
		///   <IPermission version="1" class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060001BE RID: 446 RVA: 0x00008F34 File Offset: 0x00007F34
		public static ReadOnlyCollection<string> GetFiles(string directory)
		{
			return FileSystem.FindFilesOrDirectories(FileSystem.FileOrDirectory.File, directory, SearchOption.SearchTopLevelOnly, null);
		}

		/// <summary>
		///               Returns a read-only collection of strings representing the names of files within a directory.
		///           </summary>
		/// <returns>
		///               Read-only collection of strings.
		///           </returns>
		/// <param name="directory">String. Directory to be searched. Required. 
		///           </param>
		/// <param name="searchType">SearchOption Enumeration. Whether to include subfolders. Default is SearchOption.SearchTopLevelOnly. Required. 
		///           </param>
		/// <param name="wildcards">String. Pattern to be matched. Required. 
		///           </param>
		// Token: 0x060001BF RID: 447 RVA: 0x00008F4C File Offset: 0x00007F4C
		public static ReadOnlyCollection<string> GetFiles(string directory, SearchOption searchType, params string[] wildcards)
		{
			return FileSystem.FindFilesOrDirectories(FileSystem.FileOrDirectory.File, directory, searchType, wildcards);
		}

		/// <summary>
		///               Parses the file name out of the path provided.
		///           </summary>
		/// <returns>String.
		///           </returns>
		/// <param name="path">
		///               Required. Path to be parsed. String.
		///           </param>
		// Token: 0x060001C0 RID: 448 RVA: 0x00008F64 File Offset: 0x00007F64
		public static string GetName(string path)
		{
			return Path.GetFileName(path);
		}

		/// <summary>
		///               Returns the parent path of the provided path.
		///           </summary>
		/// <returns>String.
		///           </returns>
		/// <param name="path">String. Path to be examined. Required. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060001C1 RID: 449 RVA: 0x00008F78 File Offset: 0x00007F78
		public static string GetParentPath(string path)
		{
			Path.GetFullPath(path);
			if (FileSystem.IsRoot(path))
			{
				throw ExceptionUtils.GetArgumentExceptionWithArgName("path", "IO_GetParentPathIsRoot_Path", new string[]
				{
					path
				});
			}
			return Path.GetDirectoryName(path.TrimEnd(new char[]
			{
				Path.DirectorySeparatorChar,
				Path.AltDirectorySeparatorChar
			}));
		}

		/// <summary>
		///               Creates a uniquely named zero-byte temporary file on disk and returns the full path of that file.
		///           </summary>
		/// <returns>String containing the full path of the temporary file.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060001C2 RID: 450 RVA: 0x00008FD4 File Offset: 0x00007FD4
		public static string GetTempFileName()
		{
			return Path.GetTempFileName();
		}

		/// <summary>
		///               The OpenTextFieldParser method allows you to create a TextFieldParser Object, which provides a way to easily and efficiently parse structured text files, such as logs. The TextFieldParser object can be used to read both delimited and fixed-width files.
		///           </summary>
		/// <returns>
		///   <see cref="T:Microsoft.VisualBasic.FileIO.TextFieldParser" />
		/// </returns>
		/// <param name="file">String. The file to be opened with the TextFieldParser. Required.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060001C3 RID: 451 RVA: 0x00008FE8 File Offset: 0x00007FE8
		public static TextFieldParser OpenTextFieldParser(string file)
		{
			return new TextFieldParser(file);
		}

		/// <summary>
		///               The OpenTextFieldParser method allows you to create a TextFieldParser Object, which provides a way to easily and efficiently parse structured text files, such as logs. The TextFieldParser object can be used to read both delimited and fixed-width files.
		///           </summary>
		/// <returns>
		///   <see cref="T:Microsoft.VisualBasic.FileIO.TextFieldParser" />
		/// </returns>
		/// <param name="file">String. The file to be opened with the TextFieldParser. Required.
		///           </param>
		/// <param name="delimiters">String(). Delimiters for the fields. Required.
		///           </param>
		// Token: 0x060001C4 RID: 452 RVA: 0x00008FFC File Offset: 0x00007FFC
		public static TextFieldParser OpenTextFieldParser(string file, params string[] delimiters)
		{
			TextFieldParser textFieldParser = new TextFieldParser(file);
			textFieldParser.SetDelimiters(delimiters);
			textFieldParser.TextFieldType = FieldType.Delimited;
			return textFieldParser;
		}

		/// <summary>
		///               The OpenTextFieldParser method allows you to create a TextFieldParser Object, which provides a way to easily and efficiently parse structured text files, such as logs. The TextFieldParser object can be used to read both delimited and fixed-width files.
		///           </summary>
		/// <returns>
		///   <see cref="T:Microsoft.VisualBasic.FileIO.TextFieldParser" />
		/// </returns>
		/// <param name="file">String. The file to be opened with the TextFieldParser. Required.
		///           </param>
		/// <param name="fieldWidths">Integer(). Widths of the fields. Required.
		///           </param>
		// Token: 0x060001C5 RID: 453 RVA: 0x00009020 File Offset: 0x00008020
		public static TextFieldParser OpenTextFieldParser(string file, params int[] fieldWidths)
		{
			TextFieldParser textFieldParser = new TextFieldParser(file);
			textFieldParser.SetFieldWidths(fieldWidths);
			textFieldParser.TextFieldType = FieldType.FixedWidth;
			return textFieldParser;
		}

		/// <summary>
		///               Opens a <see cref="T:System.IO.StreamReader" />.
		///           </summary>
		/// <returns>
		///   <see cref="T:System.IO.StreamReader" />
		/// </returns>
		/// <param name="file">String. File to be read. Required. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060001C6 RID: 454 RVA: 0x00009044 File Offset: 0x00008044
		public static StreamReader OpenTextFileReader(string file)
		{
			return FileSystem.OpenTextFileReader(file, Encoding.UTF8);
		}

		/// <summary>
		///               Opens a <see cref="T:System.IO.StreamReader" />.
		///           </summary>
		/// <returns>
		///   <see cref="T:System.IO.StreamReader" />
		/// </returns>
		/// <param name="file">String. File to be read. Required. 
		///           </param>
		/// <param name="encoding">
		///   <see cref="T:System.Text.Encoding" />. Default is ASCII. Required. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060001C7 RID: 455 RVA: 0x0000905C File Offset: 0x0000805C
		public static StreamReader OpenTextFileReader(string file, Encoding encoding)
		{
			file = FileSystem.NormalizeFilePath(file, "file");
			return new StreamReader(file, encoding, true);
		}

		/// <summary>
		///               Opens a <see cref="T:System.IO.StreamWriter" />.
		///           </summary>
		/// <returns>
		///   <see cref="T:System.IO.StreamWriter" />
		/// </returns>
		/// <param name="file">String. File to be written to. Required. 
		///           </param>
		/// <param name="append">Boolean. Specifies whether to append to or overwrite information in the file. Default is False. Required. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060001C8 RID: 456 RVA: 0x00009080 File Offset: 0x00008080
		public static StreamWriter OpenTextFileWriter(string file, bool append)
		{
			return FileSystem.OpenTextFileWriter(file, append, Encoding.UTF8);
		}

		/// <summary>
		///               Opens a <see cref="T:System.IO.StreamWriter" />.
		///           </summary>
		/// <returns>
		///   <see cref="T:System.IO.StreamWriter" />
		/// </returns>
		/// <param name="file">String. File to be written to. Required. 
		///           </param>
		/// <param name="append">Boolean. Specifies whether to append to or overwrite information in the file. Default is False. Required. 
		///           </param>
		/// <param name="encoding">
		///   <see cref="T:System.Text.Encoding" />. Encoding to be used in writing to the file. Default is ASCII. Required. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060001C9 RID: 457 RVA: 0x0000909C File Offset: 0x0000809C
		public static StreamWriter OpenTextFileWriter(string file, bool append, Encoding encoding)
		{
			file = FileSystem.NormalizeFilePath(file, "file");
			return new StreamWriter(file, append, encoding);
		}

		/// <summary>
		///               Returns the contents of a file as a byte array.
		///           </summary>
		/// <returns>Byte array containing the contents of the file.
		///           </returns>
		/// <param name="file">String. File to be read. Required. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060001CA RID: 458 RVA: 0x000090C0 File Offset: 0x000080C0
		public static byte[] ReadAllBytes(string file)
		{
			return File.ReadAllBytes(file);
		}

		/// <summary>
		///               Returns the contents of a text file as a String.
		///           </summary>
		/// <returns>String containing the contents of the file.
		///           </returns>
		/// <param name="file">String. Name and path of the file to read. Required. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060001CB RID: 459 RVA: 0x000090D4 File Offset: 0x000080D4
		public static string ReadAllText(string file)
		{
			return File.ReadAllText(file);
		}

		/// <summary>
		///               Returns the contents of a text file as a String.
		///           </summary>
		/// <returns>String containing the contents of the file.
		///           </returns>
		/// <param name="file">String. Name and path of the file to read. Required. 
		///           </param>
		/// <param name="encoding">
		///   <see cref="T:System.Text.Encoding" />. Character encoding to use in reading the file. Required. Default is UTF-8.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060001CC RID: 460 RVA: 0x000090E8 File Offset: 0x000080E8
		public static string ReadAllText(string file, Encoding encoding)
		{
			return File.ReadAllText(file, encoding);
		}

		/// <summary>
		///               Copies a directory to another directory.
		///           </summary>
		/// <param name="sourceDirectoryName">String. The directory to be copied. Required.
		///           </param>
		/// <param name="destinationDirectoryName">String. The location to which the directory should be copied. Required.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.UIPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Window="SafeSubWindows" />
		/// </PermissionSet>
		// Token: 0x060001CD RID: 461 RVA: 0x000090FC File Offset: 0x000080FC
		public static void CopyDirectory(string sourceDirectoryName, string destinationDirectoryName)
		{
			FileSystem.CopyOrMoveDirectory(FileSystem.CopyOrMove.Copy, sourceDirectoryName, destinationDirectoryName, false, FileSystem.UIOptionInternal.NoUI, UICancelOption.ThrowException);
		}

		/// <summary>
		///               Copies a directory to another directory.
		///           </summary>
		/// <param name="sourceDirectoryName">String. The directory to be copied. Required.
		///           </param>
		/// <param name="destinationDirectoryName">String. The location to which the directory should be copied. Required.
		///           </param>
		/// <param name="overwrite">Boolean. Whether or not existing files should be overwritten. Default is False. Required.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.UIPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Window="SafeSubWindows" />
		/// </PermissionSet>
		// Token: 0x060001CE RID: 462 RVA: 0x0000910C File Offset: 0x0000810C
		public static void CopyDirectory(string sourceDirectoryName, string destinationDirectoryName, bool overwrite)
		{
			FileSystem.CopyOrMoveDirectory(FileSystem.CopyOrMove.Copy, sourceDirectoryName, destinationDirectoryName, overwrite, FileSystem.UIOptionInternal.NoUI, UICancelOption.ThrowException);
		}

		/// <summary>
		///               Copies a directory to another directory.
		///           </summary>
		/// <param name="sourceDirectoryName">String. The directory to be copied. Required.
		///           </param>
		/// <param name="destinationDirectoryName">String. The location to which the directory should be copied. Required.
		///           </param>
		/// <param name="showUI">
		///   <see cref="T:Microsoft.VisualBasic.FileIO.UIOption" />. Whether to visually track the operation's progress. Default is UIOption.OnlyErrorDialogs. Required.
		///           </param>
		// Token: 0x060001CF RID: 463 RVA: 0x0000911C File Offset: 0x0000811C
		public static void CopyDirectory(string sourceDirectoryName, string destinationDirectoryName, UIOption showUI)
		{
			FileSystem.CopyOrMoveDirectory(FileSystem.CopyOrMove.Copy, sourceDirectoryName, destinationDirectoryName, false, FileSystem.ToUIOptionInternal(showUI), UICancelOption.ThrowException);
		}

		/// <summary>
		///               Copies a directory to another directory.
		///           </summary>
		/// <param name="sourceDirectoryName">String. The directory to be copied. Required.
		///           </param>
		/// <param name="destinationDirectoryName">String. The location to which the directory should be copied. Required.
		///           </param>
		/// <param name="showUI">
		///   <see cref="T:Microsoft.VisualBasic.FileIO.UIOption" />. Whether to visually track the operation's progress. Default is UIOption.OnlyErrorDialogs. Required.
		///           </param>
		/// <param name="onUserCancel">
		///   <see cref="T:Microsoft.VisualBasic.FileIO.UICancelOption" />. Specifies what should be done if the user clicks Cancel during the operation. Default is <see cref="F:Microsoft.VisualBasic.FileIO.UICancelOption.ThrowException" />. Required.
		///           </param>
		// Token: 0x060001D0 RID: 464 RVA: 0x00009130 File Offset: 0x00008130
		public static void CopyDirectory(string sourceDirectoryName, string destinationDirectoryName, UIOption showUI, UICancelOption onUserCancel)
		{
			FileSystem.CopyOrMoveDirectory(FileSystem.CopyOrMove.Copy, sourceDirectoryName, destinationDirectoryName, false, FileSystem.ToUIOptionInternal(showUI), onUserCancel);
		}

		/// <summary>
		///               Copies a file to a new location.
		///           </summary>
		/// <param name="sourceFileName">String. The file to be copied. Required. 
		///           </param>
		/// <param name="destinationFileName">String. The location to which the file should be copied. Required. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.UIPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Window="SafeSubWindows" />
		/// </PermissionSet>
		// Token: 0x060001D1 RID: 465 RVA: 0x00009144 File Offset: 0x00008144
		public static void CopyFile(string sourceFileName, string destinationFileName)
		{
			FileSystem.CopyOrMoveFile(FileSystem.CopyOrMove.Copy, sourceFileName, destinationFileName, false, FileSystem.UIOptionInternal.NoUI, UICancelOption.ThrowException);
		}

		/// <summary>
		///               Copies a file to a new location.
		///           </summary>
		/// <param name="sourceFileName">String. The file to be copied. Required. 
		///           </param>
		/// <param name="destinationFileName">String. The location to which the file should be copied. Required. 
		///           </param>
		/// <param name="overwrite">Boolean. Whether existing files should be overwritten. Default is False. Required. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.UIPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Window="SafeSubWindows" />
		/// </PermissionSet>
		// Token: 0x060001D2 RID: 466 RVA: 0x00009154 File Offset: 0x00008154
		public static void CopyFile(string sourceFileName, string destinationFileName, bool overwrite)
		{
			FileSystem.CopyOrMoveFile(FileSystem.CopyOrMove.Copy, sourceFileName, destinationFileName, overwrite, FileSystem.UIOptionInternal.NoUI, UICancelOption.ThrowException);
		}

		/// <summary>
		///               Copies a file to a new location.
		///           </summary>
		/// <param name="sourceFileName">String. The file to be copied. Required. 
		///           </param>
		/// <param name="destinationFileName">String. The location to which the file should be copied. Required. 
		///           </param>
		/// <param name="showUI">
		///   <see cref="T:Microsoft.VisualBasic.FileIO.UIOption" />. Whether to visually track the operation's progress. Default is UIOption.OnlyErrorDialogs. Required.
		///           </param>
		// Token: 0x060001D3 RID: 467 RVA: 0x00009164 File Offset: 0x00008164
		public static void CopyFile(string sourceFileName, string destinationFileName, UIOption showUI)
		{
			FileSystem.CopyOrMoveFile(FileSystem.CopyOrMove.Copy, sourceFileName, destinationFileName, false, FileSystem.ToUIOptionInternal(showUI), UICancelOption.ThrowException);
		}

		/// <summary>
		///               Copies a file to a new location.
		///           </summary>
		/// <param name="sourceFileName">String. The file to be copied. Required. 
		///           </param>
		/// <param name="destinationFileName">String. The location to which the file should be copied. Required. 
		///           </param>
		/// <param name="showUI">
		///   <see cref="T:Microsoft.VisualBasic.FileIO.UIOption" />. Whether to visually track the operation's progress. Default is UIOption.OnlyErrorDialogs. Required.
		///           </param>
		/// <param name="onUserCancel">
		///   <see cref="T:Microsoft.VisualBasic.FileIO.UICancelOption" />. Specifies what should be done if the user clicks Cancel during the operation. Default is <see cref="F:Microsoft.VisualBasic.FileIO.UICancelOption.ThrowException" />. Required. 
		///           </param>
		// Token: 0x060001D4 RID: 468 RVA: 0x00009178 File Offset: 0x00008178
		public static void CopyFile(string sourceFileName, string destinationFileName, UIOption showUI, UICancelOption onUserCancel)
		{
			FileSystem.CopyOrMoveFile(FileSystem.CopyOrMove.Copy, sourceFileName, destinationFileName, false, FileSystem.ToUIOptionInternal(showUI), onUserCancel);
		}

		/// <summary>
		///               Creates a directory.
		///           </summary>
		/// <param name="directory">String. Name and location of the directory. Required. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060001D5 RID: 469 RVA: 0x0000918C File Offset: 0x0000818C
		public static void CreateDirectory(string directory)
		{
			directory = Path.GetFullPath(directory);
			if (File.Exists(directory))
			{
				throw ExceptionUtils.GetIOException("IO_FileExists_Path", new string[]
				{
					directory
				});
			}
			Directory.CreateDirectory(directory);
		}

		/// <summary>
		///               Deletes a directory.
		///           </summary>
		/// <param name="directory">String. Directory to be deleted. Required. 
		///           </param>
		/// <param name="onDirectoryNotEmpty">DeleteDirectoryOption Enumeration. Specifies what should be done when a directory that is to be deleted contains files or directories. Default is DeleteDirectoryOption.DeleteAllContents.
		///           </param>
		// Token: 0x060001D6 RID: 470 RVA: 0x000091C8 File Offset: 0x000081C8
		public static void DeleteDirectory(string directory, DeleteDirectoryOption onDirectoryNotEmpty)
		{
			FileSystem.DeleteDirectoryInternal(directory, onDirectoryNotEmpty, FileSystem.UIOptionInternal.NoUI, RecycleOption.DeletePermanently, UICancelOption.ThrowException);
		}

		/// <summary>
		///               Deletes a directory.
		///           </summary>
		/// <param name="directory">String. Directory to be deleted. Required. 
		///           </param>
		/// <param name="showUI">UIOption Enumeration. Specifies whether to visually track the operation's progress. Default is UIOption.OnlyErrorDialogs. Required. 
		///           </param>
		/// <param name="recycle">RecycleOption Enumeration. Specifies whether or not the deleted file should be sent to the Recycle Bin. Default is RecycleOption.DeletePermanently. 
		///           </param>
		// Token: 0x060001D7 RID: 471 RVA: 0x000091D4 File Offset: 0x000081D4
		public static void DeleteDirectory(string directory, UIOption showUI, RecycleOption recycle)
		{
			FileSystem.DeleteDirectoryInternal(directory, DeleteDirectoryOption.DeleteAllContents, FileSystem.ToUIOptionInternal(showUI), recycle, UICancelOption.ThrowException);
		}

		/// <summary>
		///               Deletes a directory.
		///           </summary>
		/// <param name="directory">String. Directory to be deleted. Required. 
		///           </param>
		/// <param name="showUI">UIOption Enumeration. Specifies whether to visually track the operation's progress. Default is UIOption.OnlyErrorDialogs. Required. 
		///           </param>
		/// <param name="recycle">RecycleOption Enumeration. Specifies whether or not the deleted file should be sent to the Recycle Bin. Default is RecycleOption.DeletePermanently. 
		///           </param>
		/// <param name="onUserCancel">UICancelOption Enumeration. Specifies whether to throw an exception if the user clicks Cancel. Required. 
		///           </param>
		// Token: 0x060001D8 RID: 472 RVA: 0x000091E8 File Offset: 0x000081E8
		public static void DeleteDirectory(string directory, UIOption showUI, RecycleOption recycle, UICancelOption onUserCancel)
		{
			FileSystem.DeleteDirectoryInternal(directory, DeleteDirectoryOption.DeleteAllContents, FileSystem.ToUIOptionInternal(showUI), recycle, onUserCancel);
		}

		/// <summary>
		///               Deletes a file.
		///           </summary>
		/// <param name="file">String. Name and path of the file to be deleted. Required. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.UIPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Window="SafeSubWindows" />
		/// </PermissionSet>
		// Token: 0x060001D9 RID: 473 RVA: 0x000091FC File Offset: 0x000081FC
		public static void DeleteFile(string file)
		{
			FileSystem.DeleteFileInternal(file, FileSystem.UIOptionInternal.NoUI, RecycleOption.DeletePermanently, UICancelOption.ThrowException);
		}

		/// <summary>
		///               Deletes a file.
		///           </summary>
		/// <param name="file">String. Name and path of the file to be deleted. Required. 
		///           </param>
		/// <param name="showUI">UIOption. Whether to visually track the operation's progress. Default is UIOption.OnlyErrorDialogs. Required. 
		///           </param>
		/// <param name="recycle">RecycleOption. Whether or not the deleted file should be sent to the Recycle Bin. Default is RecycleOption.DeletePermanently. Required. 
		///           </param>
		// Token: 0x060001DA RID: 474 RVA: 0x00009208 File Offset: 0x00008208
		public static void DeleteFile(string file, UIOption showUI, RecycleOption recycle)
		{
			FileSystem.DeleteFileInternal(file, FileSystem.ToUIOptionInternal(showUI), recycle, UICancelOption.ThrowException);
		}

		/// <summary>
		///               Deletes a file.
		///           </summary>
		/// <param name="file">String. Name and path of the file to be deleted. Required. 
		///           </param>
		/// <param name="showUI">UIOption. Whether to visually track the operation's progress. Default is UIOption.OnlyErrorDialogs. Required. 
		///           </param>
		/// <param name="recycle">RecycleOption. Whether or not the deleted file should be sent to the Recycle Bin. Default is RecycleOption.DeletePermanently. Required. 
		///           </param>
		/// <param name="onUserCancel">UICancelOption. Specifies whether or not an exception is thrown when the user cancels the operation. Default is UICancelOption.ThrowException. Required. 
		///           </param>
		// Token: 0x060001DB RID: 475 RVA: 0x00009218 File Offset: 0x00008218
		public static void DeleteFile(string file, UIOption showUI, RecycleOption recycle, UICancelOption onUserCancel)
		{
			FileSystem.DeleteFileInternal(file, FileSystem.ToUIOptionInternal(showUI), recycle, onUserCancel);
		}

		/// <summary>
		///               Moves a directory from one location to another.
		///           </summary>
		/// <param name="sourceDirectoryName">String. Path of the directory to be moved. Required. 
		///           </param>
		/// <param name="destinationDirectoryName">String. Path of the directory to which the source directory is being moved. Required. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.UIPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Window="SafeSubWindows" />
		/// </PermissionSet>
		// Token: 0x060001DC RID: 476 RVA: 0x00009228 File Offset: 0x00008228
		public static void MoveDirectory(string sourceDirectoryName, string destinationDirectoryName)
		{
			FileSystem.CopyOrMoveDirectory(FileSystem.CopyOrMove.Move, sourceDirectoryName, destinationDirectoryName, false, FileSystem.UIOptionInternal.NoUI, UICancelOption.ThrowException);
		}

		/// <summary>
		///               Moves a directory from one location to another.
		///           </summary>
		/// <param name="sourceDirectoryName">String. Path of the directory to be moved. Required. 
		///           </param>
		/// <param name="destinationDirectoryName">String. Path of the directory to which the source directory is being moved. Required. 
		///           </param>
		/// <param name="overwrite">Boolean. Specifies whether existing directories should be overwritten. Default is False. Required. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.UIPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Window="SafeSubWindows" />
		/// </PermissionSet>
		// Token: 0x060001DD RID: 477 RVA: 0x00009238 File Offset: 0x00008238
		public static void MoveDirectory(string sourceDirectoryName, string destinationDirectoryName, bool overwrite)
		{
			FileSystem.CopyOrMoveDirectory(FileSystem.CopyOrMove.Move, sourceDirectoryName, destinationDirectoryName, overwrite, FileSystem.UIOptionInternal.NoUI, UICancelOption.ThrowException);
		}

		/// <summary>
		///               Moves a directory from one location to another.
		///           </summary>
		/// <param name="sourceDirectoryName">String. Path of the directory to be moved. Required. 
		///           </param>
		/// <param name="destinationDirectoryName">String. Path of the directory to which the source directory is being moved. Required. 
		///           </param>
		/// <param name="showUI">
		///   <see cref="T:Microsoft.VisualBasic.FileIO.UIOption" />. Specifies whether to visually track the operation's progress. Default is UIOption.OnlyErrorDialogs. Required. 
		///           </param>
		// Token: 0x060001DE RID: 478 RVA: 0x00009248 File Offset: 0x00008248
		public static void MoveDirectory(string sourceDirectoryName, string destinationDirectoryName, UIOption showUI)
		{
			FileSystem.CopyOrMoveDirectory(FileSystem.CopyOrMove.Move, sourceDirectoryName, destinationDirectoryName, false, FileSystem.ToUIOptionInternal(showUI), UICancelOption.ThrowException);
		}

		/// <summary>
		///               Moves a directory from one location to another.
		///           </summary>
		/// <param name="sourceDirectoryName">String. Path of the directory to be moved. Required. 
		///           </param>
		/// <param name="destinationDirectoryName">String. Path of the directory to which the source directory is being moved. Required. 
		///           </param>
		/// <param name="showUI">
		///   <see cref="T:Microsoft.VisualBasic.FileIO.UIOption" />. Specifies whether to visually track the operation's progress. Default is UIOption.OnlyErrorDialogs. Required. 
		///           </param>
		/// <param name="onUserCancel">UICancelOption Enumeration. Specifies whether or not an exception is thrown when the user cancels the operation. Default is UICancelOption.ThrowException. Required. 
		///           </param>
		// Token: 0x060001DF RID: 479 RVA: 0x0000925C File Offset: 0x0000825C
		public static void MoveDirectory(string sourceDirectoryName, string destinationDirectoryName, UIOption showUI, UICancelOption onUserCancel)
		{
			FileSystem.CopyOrMoveDirectory(FileSystem.CopyOrMove.Move, sourceDirectoryName, destinationDirectoryName, false, FileSystem.ToUIOptionInternal(showUI), onUserCancel);
		}

		/// <summary>
		///               Moves a file to a new location.
		///           </summary>
		/// <param name="sourceFileName">String. Path of the file to be moved. Required. 
		///           </param>
		/// <param name="destinationFileName">String. Path of the directory into which the file should be moved. Required. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.UIPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Window="SafeSubWindows" />
		/// </PermissionSet>
		// Token: 0x060001E0 RID: 480 RVA: 0x00009270 File Offset: 0x00008270
		public static void MoveFile(string sourceFileName, string destinationFileName)
		{
			FileSystem.CopyOrMoveFile(FileSystem.CopyOrMove.Move, sourceFileName, destinationFileName, false, FileSystem.UIOptionInternal.NoUI, UICancelOption.ThrowException);
		}

		/// <summary>
		///               Moves a file to a new location.
		///           </summary>
		/// <param name="sourceFileName">String. Path of the file to be moved. Required. 
		///           </param>
		/// <param name="destinationFileName">String. Path of the directory into which the file should be moved. Required. 
		///           </param>
		/// <param name="overwrite">Boolean. Specifies whether to overwrite existing files. Default is False. Required. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.UIPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Window="SafeSubWindows" />
		/// </PermissionSet>
		// Token: 0x060001E1 RID: 481 RVA: 0x00009280 File Offset: 0x00008280
		public static void MoveFile(string sourceFileName, string destinationFileName, bool overwrite)
		{
			FileSystem.CopyOrMoveFile(FileSystem.CopyOrMove.Move, sourceFileName, destinationFileName, overwrite, FileSystem.UIOptionInternal.NoUI, UICancelOption.ThrowException);
		}

		/// <summary>
		///               Moves a file to a new location.
		///           </summary>
		/// <param name="sourceFileName">String. Path of the file to be moved. Required. 
		///           </param>
		/// <param name="destinationFileName">String. Path of the directory into which the file should be moved. Required. 
		///           </param>
		/// <param name="showUI">UIOption Enumeration. Specifies whether to visually track the operation's progress. Default is UIOption.OnlyErrorDialogs. Required. 
		///           </param>
		// Token: 0x060001E2 RID: 482 RVA: 0x00009290 File Offset: 0x00008290
		public static void MoveFile(string sourceFileName, string destinationFileName, UIOption showUI)
		{
			FileSystem.CopyOrMoveFile(FileSystem.CopyOrMove.Move, sourceFileName, destinationFileName, false, FileSystem.ToUIOptionInternal(showUI), UICancelOption.ThrowException);
		}

		/// <summary>
		///               Moves a file to a new location.
		///           </summary>
		/// <param name="sourceFileName">String. Path of the file to be moved. Required. 
		///           </param>
		/// <param name="destinationFileName">String. Path of the directory into which the file should be moved. Required. 
		///           </param>
		/// <param name="showUI">UIOption Enumeration. Specifies whether to visually track the operation's progress. Default is UIOption.OnlyErrorDialogs. Required. 
		///           </param>
		/// <param name="onUserCancel">UICancelOption Enumeration. Specifies whether or not an exception is thrown when the user cancels the operation. Default is UICancelOption.ThrowException. Required. 
		///           </param>
		// Token: 0x060001E3 RID: 483 RVA: 0x000092A4 File Offset: 0x000082A4
		public static void MoveFile(string sourceFileName, string destinationFileName, UIOption showUI, UICancelOption onUserCancel)
		{
			FileSystem.CopyOrMoveFile(FileSystem.CopyOrMove.Move, sourceFileName, destinationFileName, false, FileSystem.ToUIOptionInternal(showUI), onUserCancel);
		}

		/// <summary>
		///               Renames a directory.
		///           </summary>
		/// <param name="directory">String. Path and name of directory to be renamed. Required. 
		///           </param>
		/// <param name="newName">String. New name for directory. Required. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060001E4 RID: 484 RVA: 0x000092B8 File Offset: 0x000082B8
		public static void RenameDirectory(string directory, string newName)
		{
			directory = Path.GetFullPath(directory);
			FileSystem.ThrowIfDevicePath(directory);
			if (FileSystem.IsRoot(directory))
			{
				throw ExceptionUtils.GetIOException("IO_DirectoryIsRoot_Path", new string[]
				{
					directory
				});
			}
			if (!Directory.Exists(directory))
			{
				throw ExceptionUtils.GetDirectoryNotFoundException("IO_DirectoryNotFound_Path", new string[]
				{
					directory
				});
			}
			if (Operators.CompareString(newName, "", false) == 0)
			{
				throw ExceptionUtils.GetArgumentNullException("newName", "General_ArgumentEmptyOrNothing_Name", new string[]
				{
					"newName"
				});
			}
			string fullPathFromNewName = FileSystem.GetFullPathFromNewName(FileSystem.GetParentPath(directory), newName, "newName");
			FileSystem.EnsurePathNotExist(fullPathFromNewName);
			Directory.Move(directory, fullPathFromNewName);
		}

		/// <summary>
		///               Renames a file.
		///           </summary>
		/// <param name="file">String. File to be renamed. Required. 
		///           </param>
		/// <param name="newName">String. New name of file. Required. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060001E5 RID: 485 RVA: 0x00009360 File Offset: 0x00008360
		public static void RenameFile(string file, string newName)
		{
			file = FileSystem.NormalizeFilePath(file, "file");
			FileSystem.ThrowIfDevicePath(file);
			if (!File.Exists(file))
			{
				throw ExceptionUtils.GetFileNotFoundException(file, "IO_FileNotFound_Path", new string[]
				{
					file
				});
			}
			if (Operators.CompareString(newName, "", false) == 0)
			{
				throw ExceptionUtils.GetArgumentNullException("newName", "General_ArgumentEmptyOrNothing_Name", new string[]
				{
					"newName"
				});
			}
			string fullPathFromNewName = FileSystem.GetFullPathFromNewName(FileSystem.GetParentPath(file), newName, "newName");
			FileSystem.EnsurePathNotExist(fullPathFromNewName);
			File.Move(file, fullPathFromNewName);
		}

		/// <summary>
		///               Writes data to a binary file.
		///           </summary>
		/// <param name="file">String. Path and name of the file to be written to. Required. 
		///           </param>
		/// <param name="data">Byte. Data to be written to the file. Required. 
		///           </param>
		/// <param name="append">Boolean. Whether to append or overwrite data. Default is False. Required. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060001E6 RID: 486 RVA: 0x000093F0 File Offset: 0x000083F0
		public static void WriteAllBytes(string file, byte[] data, bool append)
		{
			FileSystem.CheckFilePathTrailingSeparator(file, "file");
			FileStream fileStream = null;
			try
			{
				FileMode mode;
				if (append)
				{
					mode = FileMode.Append;
				}
				else
				{
					mode = FileMode.Create;
				}
				fileStream = new FileStream(file, mode, FileAccess.Write, FileShare.Read);
				fileStream.Write(data, 0, data.Length);
			}
			finally
			{
				if (fileStream != null)
				{
					fileStream.Close();
				}
			}
		}

		/// <summary>
		///               Writes text to a file.
		///           </summary>
		/// <param name="file">String. File to be written to. Required. 
		///           </param>
		/// <param name="text">String. Text to be written to file. Required. 
		///           </param>
		/// <param name="append">Boolean. Whether to append text or overwrite existing text. Default is False. Required. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060001E7 RID: 487 RVA: 0x00009444 File Offset: 0x00008444
		public static void WriteAllText(string file, string text, bool append)
		{
			FileSystem.WriteAllText(file, text, append, Encoding.UTF8);
		}

		/// <summary>
		///               Writes text to a file.
		///           </summary>
		/// <param name="file">String. File to be written to. Required. 
		///           </param>
		/// <param name="text">String. Text to be written to file. Required. 
		///           </param>
		/// <param name="append">Boolean. Whether to append text or overwrite existing text. Default is False. Required. 
		///           </param>
		/// <param name="encoding">
		///   <see cref="T:System.Text.Encoding" />. What encoding to use when writing to file. Required. Default is UTF-8.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060001E8 RID: 488 RVA: 0x00009454 File Offset: 0x00008454
		public static void WriteAllText(string file, string text, bool append, Encoding encoding)
		{
			FileSystem.CheckFilePathTrailingSeparator(file, "file");
			StreamWriter streamWriter = null;
			try
			{
				if (append && File.Exists(file))
				{
					StreamReader streamReader = null;
					try
					{
						streamReader = new StreamReader(file, encoding, true);
						char[] buffer = new char[10];
						streamReader.Read(buffer, 0, 10);
						encoding = streamReader.CurrentEncoding;
					}
					catch (IOException ex)
					{
					}
					finally
					{
						if (streamReader != null)
						{
							streamReader.Close();
						}
					}
				}
				streamWriter = new StreamWriter(file, append, encoding);
				streamWriter.Write(text);
			}
			finally
			{
				if (streamWriter != null)
				{
					streamWriter.Close();
				}
			}
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x000094F4 File Offset: 0x000084F4
		internal static string NormalizeFilePath(string Path, string ParamName)
		{
			FileSystem.CheckFilePathTrailingSeparator(Path, ParamName);
			return FileSystem.NormalizePath(Path);
		}

		// Token: 0x060001EA RID: 490 RVA: 0x00009510 File Offset: 0x00008510
		internal static string NormalizePath(string Path)
		{
			return FileSystem.GetLongPath(FileSystem.RemoveEndingSeparator(Path.GetFullPath(Path)));
		}

		// Token: 0x060001EB RID: 491 RVA: 0x00009530 File Offset: 0x00008530
		internal static void CheckFilePathTrailingSeparator(string path, string paramName)
		{
			if (Operators.CompareString(path, "", false) == 0)
			{
				throw ExceptionUtils.GetArgumentNullException(paramName);
			}
			if (path.EndsWith(Conversions.ToString(Path.DirectorySeparatorChar), StringComparison.Ordinal) | path.EndsWith(Conversions.ToString(Path.AltDirectorySeparatorChar), StringComparison.Ordinal))
			{
				throw ExceptionUtils.GetArgumentExceptionWithArgName(paramName, "IO_FilePathException", new string[0]);
			}
		}

		// Token: 0x060001EC RID: 492 RVA: 0x0000958C File Offset: 0x0000858C
		private static void AddToStringCollection(Collection<string> StrCollection, string[] StrArray)
		{
			if (StrArray != null)
			{
				foreach (string item in StrArray)
				{
					if (!StrCollection.Contains(item))
					{
						StrCollection.Add(item);
					}
				}
			}
		}

		// Token: 0x060001ED RID: 493 RVA: 0x000095C0 File Offset: 0x000085C0
		private static void CopyOrMoveDirectory(FileSystem.CopyOrMove operation, string sourceDirectoryName, string destinationDirectoryName, bool overwrite, FileSystem.UIOptionInternal showUI, UICancelOption onUserCancel)
		{
			FileSystem.VerifyUICancelOption("onUserCancel", onUserCancel);
			string text = FileSystem.NormalizePath(sourceDirectoryName);
			string text2 = FileSystem.NormalizePath(destinationDirectoryName);
			FileIOPermissionAccess fileIOPermissionAccess = FileIOPermissionAccess.Read;
			if (operation == FileSystem.CopyOrMove.Move)
			{
				fileIOPermissionAccess |= FileIOPermissionAccess.Write;
			}
			FileSystem.DemandDirectoryPermission(text, fileIOPermissionAccess);
			FileSystem.DemandDirectoryPermission(text2, FileIOPermissionAccess.Read | FileIOPermissionAccess.Write);
			FileSystem.ThrowIfDevicePath(text);
			FileSystem.ThrowIfDevicePath(text2);
			if (!Directory.Exists(text))
			{
				throw ExceptionUtils.GetDirectoryNotFoundException("IO_DirectoryNotFound_Path", new string[]
				{
					sourceDirectoryName
				});
			}
			if (FileSystem.IsRoot(text))
			{
				throw ExceptionUtils.GetIOException("IO_DirectoryIsRoot_Path", new string[]
				{
					sourceDirectoryName
				});
			}
			if (File.Exists(text2))
			{
				throw ExceptionUtils.GetIOException("IO_FileExists_Path", new string[]
				{
					destinationDirectoryName
				});
			}
			if (text2.Equals(text, StringComparison.OrdinalIgnoreCase))
			{
				throw ExceptionUtils.GetIOException("IO_SourceEqualsTargetDirectory", new string[0]);
			}
			if (text2.Length > text.Length && text2.Substring(0, text.Length).Equals(text, StringComparison.OrdinalIgnoreCase) && text2[text.Length] == Path.DirectorySeparatorChar)
			{
				throw ExceptionUtils.GetInvalidOperationException("IO_CyclicOperation", new string[0]);
			}
			if (showUI != FileSystem.UIOptionInternal.NoUI && Environment.UserInteractive)
			{
				FileSystem.ShellCopyOrMove(operation, FileSystem.FileOrDirectory.Directory, text, text2, showUI, onUserCancel);
			}
			else
			{
				FileSystem.FxCopyOrMoveDirectory(operation, text, text2, overwrite);
			}
		}

		// Token: 0x060001EE RID: 494 RVA: 0x000096F0 File Offset: 0x000086F0
		private static void FxCopyOrMoveDirectory(FileSystem.CopyOrMove operation, string sourceDirectoryPath, string targetDirectoryPath, bool overwrite)
		{
			if (operation == FileSystem.CopyOrMove.Move & !Directory.Exists(targetDirectoryPath) & FileSystem.IsOnSameDrive(sourceDirectoryPath, targetDirectoryPath))
			{
				Directory.CreateDirectory(FileSystem.GetParentPath(targetDirectoryPath));
				try
				{
					Directory.Move(sourceDirectoryPath, targetDirectoryPath);
					return;
				}
				catch (IOException ex)
				{
				}
				catch (UnauthorizedAccessException ex2)
				{
				}
			}
			Directory.CreateDirectory(targetDirectoryPath);
			FileSystem.DirectoryNode sourceDirectoryNode = new FileSystem.DirectoryNode(sourceDirectoryPath, targetDirectoryPath);
			ListDictionary listDictionary = new ListDictionary();
			FileSystem.CopyOrMoveDirectoryNode(operation, sourceDirectoryNode, overwrite, listDictionary);
			if (listDictionary.Count > 0)
			{
				IOException ex3 = new IOException(Utils.GetResourceString("IO_CopyMoveRecursive"));
				foreach (object obj in listDictionary)
				{
					DictionaryEntry dictionaryEntry2;
					DictionaryEntry dictionaryEntry = (obj != null) ? ((DictionaryEntry)obj) : dictionaryEntry2;
					ex3.Data.Add(dictionaryEntry.Key, dictionaryEntry.Value);
				}
				throw ex3;
			}
		}

		// Token: 0x060001EF RID: 495 RVA: 0x000097D4 File Offset: 0x000087D4
		private static void CopyOrMoveDirectoryNode(FileSystem.CopyOrMove Operation, FileSystem.DirectoryNode SourceDirectoryNode, bool Overwrite, ListDictionary Exceptions)
		{
			try
			{
				if (!Directory.Exists(SourceDirectoryNode.TargetPath))
				{
					Directory.CreateDirectory(SourceDirectoryNode.TargetPath);
				}
			}
			catch (Exception ex)
			{
				if (!(ex is IOException))
				{
					if (!(ex is UnauthorizedAccessException))
					{
						if (!(ex is DirectoryNotFoundException))
						{
							if (!(ex is NotSupportedException))
							{
								if (!(ex is SecurityException))
								{
									throw;
								}
							}
						}
					}
				}
				Exceptions.Add(SourceDirectoryNode.Path, ex.Message);
				return;
			}
			if (!Directory.Exists(SourceDirectoryNode.TargetPath))
			{
				Exceptions.Add(SourceDirectoryNode.TargetPath, ExceptionUtils.GetDirectoryNotFoundException("IO_DirectoryNotFound_Path", new string[]
				{
					SourceDirectoryNode.TargetPath
				}));
				return;
			}
			foreach (string text in Directory.GetFiles(SourceDirectoryNode.Path))
			{
				try
				{
					FileSystem.CopyOrMoveFile(Operation, text, Path.Combine(SourceDirectoryNode.TargetPath, Path.GetFileName(text)), Overwrite, FileSystem.UIOptionInternal.NoUI, UICancelOption.ThrowException);
				}
				catch (Exception ex2)
				{
					if (!(ex2 is IOException))
					{
						if (!(ex2 is UnauthorizedAccessException))
						{
							if (!(ex2 is SecurityException))
							{
								if (!(ex2 is NotSupportedException))
								{
									throw;
								}
							}
						}
					}
					Exceptions.Add(text, ex2.Message);
				}
			}
			try
			{
				foreach (FileSystem.DirectoryNode sourceDirectoryNode in SourceDirectoryNode.SubDirs)
				{
					FileSystem.CopyOrMoveDirectoryNode(Operation, sourceDirectoryNode, Overwrite, Exceptions);
				}
			}
			finally
			{
				IEnumerator<FileSystem.DirectoryNode> enumerator;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
			}
			if (Operation == FileSystem.CopyOrMove.Move)
			{
				try
				{
					Directory.Delete(SourceDirectoryNode.Path, false);
				}
				catch (Exception ex3)
				{
					if (!(ex3 is IOException))
					{
						if (!(ex3 is UnauthorizedAccessException))
						{
							if (!(ex3 is SecurityException))
							{
								if (!(ex3 is DirectoryNotFoundException))
								{
									throw;
								}
							}
						}
					}
					Exceptions.Add(SourceDirectoryNode.Path, ex3.Message);
				}
			}
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x000099B4 File Offset: 0x000089B4
		private static void CopyOrMoveFile(FileSystem.CopyOrMove operation, string sourceFileName, string destinationFileName, bool overwrite, FileSystem.UIOptionInternal showUI, UICancelOption onUserCancel)
		{
			FileSystem.VerifyUICancelOption("onUserCancel", onUserCancel);
			string text = FileSystem.NormalizeFilePath(sourceFileName, "sourceFileName");
			string text2 = FileSystem.NormalizeFilePath(destinationFileName, "destinationFileName");
			FileIOPermissionAccess fileIOPermissionAccess = FileIOPermissionAccess.Read;
			if (operation == FileSystem.CopyOrMove.Move)
			{
				fileIOPermissionAccess |= FileIOPermissionAccess.Write;
			}
			new FileIOPermission(fileIOPermissionAccess, text).Demand();
			new FileIOPermission(FileIOPermissionAccess.Write, text2).Demand();
			FileSystem.ThrowIfDevicePath(text);
			FileSystem.ThrowIfDevicePath(text2);
			if (!File.Exists(text))
			{
				throw ExceptionUtils.GetFileNotFoundException(sourceFileName, "IO_FileNotFound_Path", new string[]
				{
					sourceFileName
				});
			}
			if (Directory.Exists(text2))
			{
				throw ExceptionUtils.GetIOException("IO_DirectoryExists_Path", new string[]
				{
					destinationFileName
				});
			}
			Directory.CreateDirectory(FileSystem.GetParentPath(text2));
			if (showUI != FileSystem.UIOptionInternal.NoUI && Environment.UserInteractive)
			{
				FileSystem.ShellCopyOrMove(operation, FileSystem.FileOrDirectory.File, text, text2, showUI, onUserCancel);
				return;
			}
			if (operation == FileSystem.CopyOrMove.Copy || text.Equals(text2, StringComparison.OrdinalIgnoreCase))
			{
				File.Copy(text, text2, overwrite);
			}
			else if (overwrite)
			{
				if (Environment.OSVersion.Platform == PlatformID.Win32NT)
				{
					new SecurityPermission(SecurityPermissionFlag.UnmanagedCode).Assert();
					try
					{
						if (!NativeMethods.MoveFileEx(text, text2, 11))
						{
							FileSystem.ThrowWinIOError(Marshal.GetLastWin32Error());
						}
						return;
					}
					catch (Exception)
					{
						throw;
					}
					finally
					{
						CodeAccessPermission.RevertAssert();
					}
				}
				File.Delete(text2);
				File.Move(text, text2);
			}
			else
			{
				File.Move(text, text2);
			}
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x00009B08 File Offset: 0x00008B08
		private static void DeleteDirectoryInternal(string directory, DeleteDirectoryOption onDirectoryNotEmpty, FileSystem.UIOptionInternal showUI, RecycleOption recycle, UICancelOption onUserCancel)
		{
			FileSystem.VerifyDeleteDirectoryOption("onDirectoryNotEmpty", onDirectoryNotEmpty);
			FileSystem.VerifyRecycleOption("recycle", recycle);
			FileSystem.VerifyUICancelOption("onUserCancel", onUserCancel);
			string fullPath = Path.GetFullPath(directory);
			FileSystem.DemandDirectoryPermission(fullPath, FileIOPermissionAccess.Write);
			FileSystem.ThrowIfDevicePath(fullPath);
			if (!Directory.Exists(fullPath))
			{
				throw ExceptionUtils.GetDirectoryNotFoundException("IO_DirectoryNotFound_Path", new string[]
				{
					directory
				});
			}
			if (FileSystem.IsRoot(fullPath))
			{
				throw ExceptionUtils.GetIOException("IO_DirectoryIsRoot_Path", new string[]
				{
					directory
				});
			}
			if (showUI != FileSystem.UIOptionInternal.NoUI && Environment.UserInteractive)
			{
				FileSystem.ShellDelete(fullPath, showUI, recycle, onUserCancel, FileSystem.FileOrDirectory.Directory);
				return;
			}
			Directory.Delete(fullPath, onDirectoryNotEmpty == DeleteDirectoryOption.DeleteAllContents);
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x00009BAC File Offset: 0x00008BAC
		private static void DeleteFileInternal(string file, FileSystem.UIOptionInternal showUI, RecycleOption recycle, UICancelOption onUserCancel)
		{
			FileSystem.VerifyRecycleOption("recycle", recycle);
			FileSystem.VerifyUICancelOption("onUserCancel", onUserCancel);
			string text = FileSystem.NormalizeFilePath(file, "file");
			new FileIOPermission(FileIOPermissionAccess.Write, text).Demand();
			FileSystem.ThrowIfDevicePath(text);
			if (!File.Exists(text))
			{
				throw ExceptionUtils.GetFileNotFoundException(file, "IO_FileNotFound_Path", new string[]
				{
					file
				});
			}
			if (showUI != FileSystem.UIOptionInternal.NoUI && Environment.UserInteractive)
			{
				FileSystem.ShellDelete(text, showUI, recycle, onUserCancel, FileSystem.FileOrDirectory.File);
				return;
			}
			File.Delete(text);
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x00009C2C File Offset: 0x00008C2C
		private static void DemandDirectoryPermission(string fullDirectoryPath, FileIOPermissionAccess access)
		{
			if (!(fullDirectoryPath.EndsWith(Conversions.ToString(Path.DirectorySeparatorChar), StringComparison.Ordinal) | fullDirectoryPath.EndsWith(Conversions.ToString(Path.AltDirectorySeparatorChar), StringComparison.Ordinal)))
			{
				fullDirectoryPath += Conversions.ToString(Path.DirectorySeparatorChar);
			}
			FileIOPermission fileIOPermission = new FileIOPermission(access, fullDirectoryPath);
			fileIOPermission.Demand();
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x00009C80 File Offset: 0x00008C80
		private static void EnsurePathNotExist(string Path)
		{
			if (File.Exists(Path))
			{
				throw ExceptionUtils.GetIOException("IO_FileExists_Path", new string[]
				{
					Path
				});
			}
			if (Directory.Exists(Path))
			{
				throw ExceptionUtils.GetIOException("IO_DirectoryExists_Path", new string[]
				{
					Path
				});
			}
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x00009CCC File Offset: 0x00008CCC
		private static bool FileContainsText(string FilePath, string Text, bool IgnoreCase)
		{
			int num = 1024;
			FileStream fileStream = null;
			checked
			{
				bool result;
				try
				{
					fileStream = new FileStream(FilePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
					Encoding encoding = Encoding.Default;
					byte[] array = new byte[num - 1 + 1];
					int num2 = fileStream.Read(array, 0, array.Length);
					if (num2 > 0)
					{
						MemoryStream stream = new MemoryStream(array, 0, num2);
						StreamReader streamReader = new StreamReader(stream, encoding, true);
						streamReader.ReadLine();
						encoding = streamReader.CurrentEncoding;
					}
					int maxByteCount = encoding.GetMaxByteCount(Text.Length);
					int num3 = Math.Max(maxByteCount, num);
					FileSystem.TextSearchHelper textSearchHelper = new FileSystem.TextSearchHelper(encoding, Text, IgnoreCase);
					if (num3 > num)
					{
						array = (byte[])Utils.CopyArray((Array)array, new byte[num3 - 1 + 1]);
						int num4 = fileStream.Read(array, num2, array.Length - num2);
						num2 += num4;
					}
					while (num2 <= 0 || !textSearchHelper.IsTextFound(array, num2))
					{
						num2 = fileStream.Read(array, 0, array.Length);
						if (num2 <= 0)
						{
							return false;
						}
					}
					result = true;
				}
				catch (Exception ex)
				{
					if (!(ex is IOException | ex is NotSupportedException | ex is SecurityException | ex is UnauthorizedAccessException))
					{
						throw;
					}
					result = false;
				}
				finally
				{
					if (fileStream != null)
					{
						fileStream.Close();
					}
				}
				return result;
			}
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x00009E40 File Offset: 0x00008E40
		private static ReadOnlyCollection<string> FindFilesOrDirectories(FileSystem.FileOrDirectory FileOrDirectory, string directory, SearchOption searchType, string[] wildcards)
		{
			Collection<string> collection = new Collection<string>();
			FileSystem.FindFilesOrDirectories(FileOrDirectory, directory, searchType, wildcards, collection);
			return new ReadOnlyCollection<string>(collection);
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x00009E64 File Offset: 0x00008E64
		private static void FindFilesOrDirectories(FileSystem.FileOrDirectory FileOrDirectory, string directory, SearchOption searchType, string[] wildcards, Collection<string> Results)
		{
			FileSystem.VerifySearchOption("searchType", searchType);
			directory = FileSystem.NormalizePath(directory);
			if (wildcards != null)
			{
				foreach (string text in wildcards)
				{
					if (Operators.CompareString(text.TrimEnd(new char[0]), "", false) == 0)
					{
						throw ExceptionUtils.GetArgumentNullException("wildcards", "IO_GetFiles_NullPattern", new string[0]);
					}
				}
			}
			if (wildcards == null || wildcards.Length == 0)
			{
				FileSystem.AddToStringCollection(Results, FileSystem.FindPaths(FileOrDirectory, directory, null));
			}
			else
			{
				foreach (string wildCard in wildcards)
				{
					FileSystem.AddToStringCollection(Results, FileSystem.FindPaths(FileOrDirectory, directory, wildCard));
				}
			}
			if (searchType == SearchOption.SearchAllSubDirectories)
			{
				foreach (string directory2 in Directory.GetDirectories(directory))
				{
					FileSystem.FindFilesOrDirectories(FileOrDirectory, directory2, searchType, wildcards, Results);
				}
			}
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x00009F44 File Offset: 0x00008F44
		private static string[] FindPaths(FileSystem.FileOrDirectory FileOrDirectory, string directory, string wildCard)
		{
			if (FileOrDirectory == FileSystem.FileOrDirectory.Directory)
			{
				if (Operators.CompareString(wildCard, "", false) == 0)
				{
					return Directory.GetDirectories(directory);
				}
				return Directory.GetDirectories(directory, wildCard);
			}
			else
			{
				if (Operators.CompareString(wildCard, "", false) == 0)
				{
					return Directory.GetFiles(directory);
				}
				return Directory.GetFiles(directory, wildCard);
			}
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x00009F90 File Offset: 0x00008F90
		private static string GetFullPathFromNewName(string Path, string NewName, string ArgumentName)
		{
			if (NewName.IndexOfAny(FileSystem.m_SeparatorChars) >= 0)
			{
				throw ExceptionUtils.GetArgumentExceptionWithArgName(ArgumentName, "IO_ArgumentIsPath_Name_Path", new string[]
				{
					ArgumentName,
					NewName
				});
			}
			string text = FileSystem.RemoveEndingSeparator(Path.GetFullPath(Path.Combine(Path, NewName)));
			if (!FileSystem.GetParentPath(text).Equals(Path, StringComparison.OrdinalIgnoreCase))
			{
				throw ExceptionUtils.GetArgumentExceptionWithArgName(ArgumentName, "IO_ArgumentIsPath_Name_Path", new string[]
				{
					ArgumentName,
					NewName
				});
			}
			return text;
		}

		// Token: 0x060001FA RID: 506 RVA: 0x0000A008 File Offset: 0x00009008
		private static string GetLongPath(string FullPath)
		{
			string result;
			try
			{
				if (FileSystem.IsRoot(FullPath))
				{
					result = FullPath;
				}
				else
				{
					DirectoryInfo directoryInfo = new DirectoryInfo(FileSystem.GetParentPath(FullPath));
					if (File.Exists(FullPath))
					{
						result = directoryInfo.GetFiles(Path.GetFileName(FullPath))[0].FullName;
					}
					else if (Directory.Exists(FullPath))
					{
						result = directoryInfo.GetDirectories(Path.GetFileName(FullPath))[0].FullName;
					}
					else
					{
						result = FullPath;
					}
				}
			}
			catch (Exception ex)
			{
				if (!(ex is ArgumentException))
				{
					if (!(ex is ArgumentNullException))
					{
						if (!(ex is PathTooLongException))
						{
							if (!(ex is NotSupportedException))
							{
								if (!(ex is DirectoryNotFoundException))
								{
									if (!(ex is SecurityException))
									{
										if (!(ex is UnauthorizedAccessException))
										{
											throw;
										}
									}
								}
							}
						}
					}
				}
				result = FullPath;
			}
			return result;
		}

		// Token: 0x060001FB RID: 507 RVA: 0x0000A0CC File Offset: 0x000090CC
		private static bool IsOnSameDrive(string Path1, string Path2)
		{
			Path1 = Path1.TrimEnd(new char[]
			{
				Path.DirectorySeparatorChar,
				Path.AltDirectorySeparatorChar
			});
			Path2 = Path2.TrimEnd(new char[]
			{
				Path.DirectorySeparatorChar,
				Path.AltDirectorySeparatorChar
			});
			return string.Compare(Path.GetPathRoot(Path1), Path.GetPathRoot(Path2), StringComparison.OrdinalIgnoreCase) == 0;
		}

		// Token: 0x060001FC RID: 508 RVA: 0x0000A130 File Offset: 0x00009130
		private static bool IsRoot(string Path)
		{
			if (!Path.IsPathRooted(Path))
			{
				return false;
			}
			Path = Path.TrimEnd(new char[]
			{
				Path.DirectorySeparatorChar,
				Path.AltDirectorySeparatorChar
			});
			return string.Compare(Path, Path.GetPathRoot(Path), StringComparison.OrdinalIgnoreCase) == 0;
		}

		// Token: 0x060001FD RID: 509 RVA: 0x0000A178 File Offset: 0x00009178
		private static string RemoveEndingSeparator(string Path)
		{
			if (Path.IsPathRooted(Path) && Path.Equals(Path.GetPathRoot(Path), StringComparison.OrdinalIgnoreCase))
			{
				return Path;
			}
			return Path.TrimEnd(new char[]
			{
				Path.DirectorySeparatorChar,
				Path.AltDirectorySeparatorChar
			});
		}

		// Token: 0x060001FE RID: 510 RVA: 0x0000A1BC File Offset: 0x000091BC
		private static void ShellCopyOrMove(FileSystem.CopyOrMove Operation, FileSystem.FileOrDirectory TargetType, string FullSourcePath, string FullTargetPath, FileSystem.UIOptionInternal ShowUI, UICancelOption OnUserCancel)
		{
			NativeMethods.SHFileOperationType operationType;
			if (Operation == FileSystem.CopyOrMove.Copy)
			{
				operationType = NativeMethods.SHFileOperationType.FO_COPY;
			}
			else
			{
				operationType = NativeMethods.SHFileOperationType.FO_MOVE;
			}
			NativeMethods.ShFileOperationFlags operationFlags = FileSystem.GetOperationFlags(ShowUI);
			string fullSource = FullSourcePath;
			if (TargetType == FileSystem.FileOrDirectory.Directory)
			{
				if (Directory.Exists(FullTargetPath))
				{
					fullSource = Path.Combine(FullSourcePath, "*");
				}
				else
				{
					Directory.CreateDirectory(FileSystem.GetParentPath(FullTargetPath));
				}
			}
			FileSystem.ShellFileOperation(operationType, operationFlags, fullSource, FullTargetPath, OnUserCancel, TargetType);
			if ((Operation == FileSystem.CopyOrMove.Move & TargetType == FileSystem.FileOrDirectory.Directory) && Directory.Exists(FullSourcePath) && Directory.GetDirectories(FullSourcePath).Length == 0 && Directory.GetFiles(FullSourcePath).Length == 0)
			{
				Directory.Delete(FullSourcePath, false);
			}
		}

		// Token: 0x060001FF RID: 511 RVA: 0x0000A240 File Offset: 0x00009240
		private static void ShellDelete(string FullPath, FileSystem.UIOptionInternal ShowUI, RecycleOption recycle, UICancelOption OnUserCancel, FileSystem.FileOrDirectory FileOrDirectory)
		{
			NativeMethods.ShFileOperationFlags shFileOperationFlags = FileSystem.GetOperationFlags(ShowUI);
			if (recycle == RecycleOption.SendToRecycleBin)
			{
				shFileOperationFlags |= NativeMethods.ShFileOperationFlags.FOF_ALLOWUNDO;
			}
			FileSystem.ShellFileOperation(NativeMethods.SHFileOperationType.FO_DELETE, shFileOperationFlags, FullPath, null, OnUserCancel, FileOrDirectory);
		}

		// Token: 0x06000200 RID: 512 RVA: 0x0000A26C File Offset: 0x0000926C
		[HostProtection(SecurityAction.LinkDemand, Resources = HostProtectionResource.ExternalProcessMgmt, UI = true)]
		private static void ShellFileOperation(NativeMethods.SHFileOperationType OperationType, NativeMethods.ShFileOperationFlags OperationFlags, string FullSource, string FullTarget, UICancelOption OnUserCancel, FileSystem.FileOrDirectory FileOrDirectory)
		{
			UIPermission uipermission = new UIPermission(UIPermissionWindow.SafeSubWindows);
			uipermission.Demand();
			FileIOPermissionAccess access = FileIOPermissionAccess.NoAccess;
			if (OperationType == NativeMethods.SHFileOperationType.FO_COPY)
			{
				access = FileIOPermissionAccess.Read;
			}
			else if (OperationType == NativeMethods.SHFileOperationType.FO_MOVE)
			{
				access = (FileIOPermissionAccess.Read | FileIOPermissionAccess.Write);
			}
			else if (OperationType == NativeMethods.SHFileOperationType.FO_DELETE)
			{
				access = FileIOPermissionAccess.Write;
			}
			string text = FullSource;
			if ((OperationType == NativeMethods.SHFileOperationType.FO_COPY || OperationType == NativeMethods.SHFileOperationType.FO_MOVE) && text.EndsWith("*", StringComparison.Ordinal))
			{
				text = FileSystem.RemoveEndingSeparator(FullSource.TrimEnd(new char[]
				{
					'*'
				}));
			}
			if (FileOrDirectory == FileSystem.FileOrDirectory.Directory)
			{
				FileSystem.DemandDirectoryPermission(text, access);
			}
			else
			{
				new FileIOPermission(access, text).Demand();
			}
			if (OperationType != NativeMethods.SHFileOperationType.FO_DELETE)
			{
				if (FileOrDirectory == FileSystem.FileOrDirectory.Directory)
				{
					FileSystem.DemandDirectoryPermission(FullTarget, FileIOPermissionAccess.Write);
				}
				else
				{
					new FileIOPermission(FileIOPermissionAccess.Write, FullTarget).Demand();
				}
			}
			NativeMethods.SHFILEOPSTRUCT shellOperationInfo = FileSystem.GetShellOperationInfo(OperationType, OperationFlags, FullSource, FullTarget);
			new SecurityPermission(SecurityPermissionFlag.UnmanagedCode).Assert();
			int num;
			try
			{
				num = NativeMethods.SHFileOperation(ref shellOperationInfo);
				NativeMethods.SHChangeNotify(145439U, 3U, IntPtr.Zero, IntPtr.Zero);
			}
			catch (Exception)
			{
				throw;
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			if (shellOperationInfo.fAnyOperationsAborted)
			{
				if (OnUserCancel == UICancelOption.ThrowException)
				{
					throw new OperationCanceledException();
				}
			}
			else if (num != 0)
			{
				FileSystem.ThrowWinIOError(num);
			}
		}

		// Token: 0x06000201 RID: 513 RVA: 0x0000A384 File Offset: 0x00009384
		private static NativeMethods.SHFILEOPSTRUCT GetShellOperationInfo(NativeMethods.SHFileOperationType OperationType, NativeMethods.ShFileOperationFlags OperationFlags, string SourcePath, string TargetPath = null)
		{
			return FileSystem.GetShellOperationInfo(OperationType, OperationFlags, new string[]
			{
				SourcePath
			}, TargetPath);
		}

		// Token: 0x06000202 RID: 514 RVA: 0x0000A3A8 File Offset: 0x000093A8
		private static NativeMethods.SHFILEOPSTRUCT GetShellOperationInfo(NativeMethods.SHFileOperationType OperationType, NativeMethods.ShFileOperationFlags OperationFlags, string[] SourcePaths, string TargetPath = null)
		{
			NativeMethods.SHFILEOPSTRUCT result;
			result.wFunc = (uint)OperationType;
			result.fFlags = (ushort)OperationFlags;
			result.pFrom = FileSystem.GetShellPath(SourcePaths);
			if (TargetPath == null)
			{
				result.pTo = null;
			}
			else
			{
				result.pTo = FileSystem.GetShellPath(TargetPath);
			}
			result.hNameMappings = IntPtr.Zero;
			try
			{
				result.hwnd = Process.GetCurrentProcess().MainWindowHandle;
			}
			catch (Exception ex)
			{
				if (!(ex is SecurityException))
				{
					if (!(ex is InvalidOperationException))
					{
						if (!(ex is NotSupportedException))
						{
							throw;
						}
					}
				}
				result.hwnd = IntPtr.Zero;
			}
			result.lpszProgressTitle = string.Empty;
			return result;
		}

		// Token: 0x06000203 RID: 515 RVA: 0x0000A454 File Offset: 0x00009454
		private static NativeMethods.ShFileOperationFlags GetOperationFlags(FileSystem.UIOptionInternal ShowUI)
		{
			NativeMethods.ShFileOperationFlags shFileOperationFlags = NativeMethods.ShFileOperationFlags.FOF_NOCONFIRMMKDIR | NativeMethods.ShFileOperationFlags.FOF_NO_CONNECTED_ELEMENTS;
			if (ShowUI == FileSystem.UIOptionInternal.OnlyErrorDialogs)
			{
				shFileOperationFlags |= (NativeMethods.ShFileOperationFlags.FOF_SILENT | NativeMethods.ShFileOperationFlags.FOF_NOCONFIRMATION);
			}
			return shFileOperationFlags;
		}

		// Token: 0x06000204 RID: 516 RVA: 0x0000A474 File Offset: 0x00009474
		private static string GetShellPath(string FullPath)
		{
			return FileSystem.GetShellPath(new string[]
			{
				FullPath
			});
		}

		// Token: 0x06000205 RID: 517 RVA: 0x0000A494 File Offset: 0x00009494
		private static string GetShellPath(string[] FullPaths)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string str in FullPaths)
			{
				stringBuilder.Append(str + "\0");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000206 RID: 518 RVA: 0x0000A4D8 File Offset: 0x000094D8
		private static void ThrowIfDevicePath(string path)
		{
			if (path.StartsWith("\\\\.\\", StringComparison.Ordinal))
			{
				throw ExceptionUtils.GetArgumentExceptionWithArgName("path", "IO_DevicePath", new string[0]);
			}
		}

		// Token: 0x06000207 RID: 519 RVA: 0x0000A500 File Offset: 0x00009500
		private static void ThrowWinIOError(int errorCode)
		{
			if (errorCode == 2)
			{
				throw new FileNotFoundException();
			}
			if (errorCode == 3)
			{
				throw new DirectoryNotFoundException();
			}
			if (errorCode == 5)
			{
				throw new UnauthorizedAccessException();
			}
			if (errorCode == 206)
			{
				throw new PathTooLongException();
			}
			if (errorCode == 15)
			{
				throw new DriveNotFoundException();
			}
			if (errorCode == 995 || errorCode == 1223)
			{
				throw new OperationCanceledException();
			}
			throw new IOException(new Win32Exception(errorCode).Message, Marshal.GetHRForLastWin32Error());
		}

		// Token: 0x06000208 RID: 520 RVA: 0x0000A574 File Offset: 0x00009574
		private static FileSystem.UIOptionInternal ToUIOptionInternal(UIOption showUI)
		{
			switch (showUI)
			{
			case UIOption.OnlyErrorDialogs:
				return FileSystem.UIOptionInternal.OnlyErrorDialogs;
			case UIOption.AllDialogs:
				return FileSystem.UIOptionInternal.AllDialogs;
			default:
				throw new InvalidEnumArgumentException("showUI", (int)showUI, typeof(UIOption));
			}
		}

		// Token: 0x06000209 RID: 521 RVA: 0x0000A5AC File Offset: 0x000095AC
		private static void VerifyDeleteDirectoryOption(string argName, DeleteDirectoryOption argValue)
		{
			if (argValue == DeleteDirectoryOption.DeleteAllContents)
			{
				return;
			}
			if (argValue == DeleteDirectoryOption.ThrowIfDirectoryNonEmpty)
			{
				return;
			}
			throw new InvalidEnumArgumentException(argName, (int)argValue, typeof(DeleteDirectoryOption));
		}

		// Token: 0x0600020A RID: 522 RVA: 0x0000A5CC File Offset: 0x000095CC
		private static void VerifyRecycleOption(string argName, RecycleOption argValue)
		{
			if (argValue == RecycleOption.DeletePermanently)
			{
				return;
			}
			if (argValue == RecycleOption.SendToRecycleBin)
			{
				return;
			}
			throw new InvalidEnumArgumentException(argName, (int)argValue, typeof(RecycleOption));
		}

		// Token: 0x0600020B RID: 523 RVA: 0x0000A5EC File Offset: 0x000095EC
		private static void VerifySearchOption(string argName, SearchOption argValue)
		{
			if (argValue == SearchOption.SearchAllSubDirectories)
			{
				return;
			}
			if (argValue == SearchOption.SearchTopLevelOnly)
			{
				return;
			}
			throw new InvalidEnumArgumentException(argName, (int)argValue, typeof(SearchOption));
		}

		// Token: 0x0600020C RID: 524 RVA: 0x0000A60C File Offset: 0x0000960C
		private static void VerifyUICancelOption(string argName, UICancelOption argValue)
		{
			if (argValue == UICancelOption.DoNothing)
			{
				return;
			}
			if (argValue == UICancelOption.ThrowException)
			{
				return;
			}
			throw new InvalidEnumArgumentException(argName, (int)argValue, typeof(UICancelOption));
		}

		// Token: 0x04000122 RID: 290
		private const NativeMethods.ShFileOperationFlags m_SHELL_OPERATION_FLAGS_BASE = NativeMethods.ShFileOperationFlags.FOF_NOCONFIRMMKDIR | NativeMethods.ShFileOperationFlags.FOF_NO_CONNECTED_ELEMENTS;

		// Token: 0x04000123 RID: 291
		private const NativeMethods.ShFileOperationFlags m_SHELL_OPERATION_FLAGS_HIDE_UI = NativeMethods.ShFileOperationFlags.FOF_SILENT | NativeMethods.ShFileOperationFlags.FOF_NOCONFIRMATION;

		// Token: 0x04000124 RID: 292
		private const int m_MOVEFILEEX_FLAGS = 11;

		// Token: 0x04000125 RID: 293
		private static readonly char[] m_SeparatorChars = new char[]
		{
			Path.DirectorySeparatorChar,
			Path.AltDirectorySeparatorChar,
			Path.VolumeSeparatorChar,
			Path.PathSeparator
		};

		// Token: 0x02000037 RID: 55
		private enum CopyOrMove
		{
			// Token: 0x04000136 RID: 310
			Copy,
			// Token: 0x04000137 RID: 311
			Move
		}

		// Token: 0x02000038 RID: 56
		private enum FileOrDirectory
		{
			// Token: 0x04000139 RID: 313
			File,
			// Token: 0x0400013A RID: 314
			Directory
		}

		// Token: 0x02000039 RID: 57
		private enum UIOptionInternal
		{
			// Token: 0x0400013C RID: 316
			OnlyErrorDialogs = 2,
			// Token: 0x0400013D RID: 317
			AllDialogs,
			// Token: 0x0400013E RID: 318
			NoUI
		}

		// Token: 0x0200003A RID: 58
		private class DirectoryNode
		{
			// Token: 0x0600020D RID: 525 RVA: 0x0000A62C File Offset: 0x0000962C
			internal DirectoryNode(string DirectoryPath, string TargetDirectoryPath)
			{
				this.m_Path = DirectoryPath;
				this.m_TargetPath = TargetDirectoryPath;
				this.m_SubDirs = new Collection<FileSystem.DirectoryNode>();
				foreach (string text in Directory.GetDirectories(this.m_Path))
				{
					string targetDirectoryPath = System.IO.Path.Combine(this.m_TargetPath, System.IO.Path.GetFileName(text));
					this.m_SubDirs.Add(new FileSystem.DirectoryNode(text, targetDirectoryPath));
				}
			}

			// Token: 0x1700007B RID: 123
			// (get) Token: 0x0600020E RID: 526 RVA: 0x0000A69C File Offset: 0x0000969C
			internal string Path
			{
				get
				{
					return this.m_Path;
				}
			}

			// Token: 0x1700007C RID: 124
			// (get) Token: 0x0600020F RID: 527 RVA: 0x0000A6B0 File Offset: 0x000096B0
			internal string TargetPath
			{
				get
				{
					return this.m_TargetPath;
				}
			}

			// Token: 0x1700007D RID: 125
			// (get) Token: 0x06000210 RID: 528 RVA: 0x0000A6C4 File Offset: 0x000096C4
			internal Collection<FileSystem.DirectoryNode> SubDirs
			{
				get
				{
					return this.m_SubDirs;
				}
			}

			// Token: 0x0400013F RID: 319
			private string m_Path;

			// Token: 0x04000140 RID: 320
			private string m_TargetPath;

			// Token: 0x04000141 RID: 321
			private Collection<FileSystem.DirectoryNode> m_SubDirs;
		}

		// Token: 0x0200003B RID: 59
		private class TextSearchHelper
		{
			// Token: 0x06000211 RID: 529 RVA: 0x0000A6D8 File Offset: 0x000096D8
			internal TextSearchHelper(Encoding Encoding, string Text, bool IgnoreCase)
			{
				this.m_PreviousCharBuffer = new char[0];
				this.m_CheckPreamble = true;
				this.m_Decoder = Encoding.GetDecoder();
				this.m_Preamble = Encoding.GetPreamble();
				this.m_IgnoreCase = IgnoreCase;
				if (this.m_IgnoreCase)
				{
					this.m_SearchText = Text.ToUpper(CultureInfo.CurrentCulture);
				}
				else
				{
					this.m_SearchText = Text;
				}
			}

			// Token: 0x06000212 RID: 530 RVA: 0x0000A740 File Offset: 0x00009740
			internal bool IsTextFound(byte[] ByteBuffer, int Count)
			{
				int num = 0;
				checked
				{
					if (this.m_CheckPreamble)
					{
						if (FileSystem.TextSearchHelper.BytesMatch(ByteBuffer, this.m_Preamble))
						{
							num = this.m_Preamble.Length;
							Count -= this.m_Preamble.Length;
						}
						this.m_CheckPreamble = false;
						if (Count <= 0)
						{
							return false;
						}
					}
					int charCount = this.m_Decoder.GetCharCount(ByteBuffer, num, Count);
					char[] array = new char[this.m_PreviousCharBuffer.Length + charCount - 1 + 1];
					Array.Copy(this.m_PreviousCharBuffer, 0, array, 0, this.m_PreviousCharBuffer.Length);
					int chars = this.m_Decoder.GetChars(ByteBuffer, num, Count, array, this.m_PreviousCharBuffer.Length);
					if (array.Length > this.m_SearchText.Length)
					{
						if (this.m_PreviousCharBuffer.Length != this.m_SearchText.Length)
						{
							this.m_PreviousCharBuffer = new char[this.m_SearchText.Length - 1 + 1];
						}
						Array.Copy(array, array.Length - this.m_SearchText.Length, this.m_PreviousCharBuffer, 0, this.m_SearchText.Length);
					}
					else
					{
						this.m_PreviousCharBuffer = array;
					}
					if (this.m_IgnoreCase)
					{
						return new string(array).ToUpper(CultureInfo.CurrentCulture).Contains(this.m_SearchText);
					}
					return new string(array).Contains(this.m_SearchText);
				}
			}

			// Token: 0x06000213 RID: 531 RVA: 0x0000A87C File Offset: 0x0000987C
			private TextSearchHelper()
			{
				this.m_PreviousCharBuffer = new char[0];
				this.m_CheckPreamble = true;
			}

			// Token: 0x06000214 RID: 532 RVA: 0x0000A898 File Offset: 0x00009898
			private static bool BytesMatch(byte[] BigBuffer, byte[] SmallBuffer)
			{
				if (BigBuffer.Length < SmallBuffer.Length | SmallBuffer.Length == 0)
				{
					return false;
				}
				int num = 0;
				checked
				{
					int num2 = SmallBuffer.Length - 1;
					for (int i = num; i <= num2; i++)
					{
						if (BigBuffer[i] != SmallBuffer[i])
						{
							return false;
						}
					}
					return true;
				}
			}

			// Token: 0x04000142 RID: 322
			private string m_SearchText;

			// Token: 0x04000143 RID: 323
			private bool m_IgnoreCase;

			// Token: 0x04000144 RID: 324
			private Decoder m_Decoder;

			// Token: 0x04000145 RID: 325
			private char[] m_PreviousCharBuffer;

			// Token: 0x04000146 RID: 326
			private bool m_CheckPreamble;

			// Token: 0x04000147 RID: 327
			private byte[] m_Preamble;
		}
	}
}
