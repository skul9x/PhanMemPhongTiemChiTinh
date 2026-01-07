using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Security.Permissions;
using System.Text;
using Microsoft.VisualBasic.FileIO;

namespace Microsoft.VisualBasic.MyServices
{
	/// <summary>
	///               Provides properties and methods for working with drives, files, and directories.
	///           </summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x020000DC RID: 220
	[EditorBrowsable(EditorBrowsableState.Never)]
	[HostProtection(SecurityAction.LinkDemand, Resources = HostProtectionResource.ExternalProcessMgmt)]
	public class FileSystemProxy
	{
		/// <summary>
		///               Returns a read-only collection of all available drive names.
		///           </summary>
		/// <returns>System.Collections.ObjectModel.ReadOnlyCollection (of System.IO.DriveInfo)
		///           </returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06000842 RID: 2114 RVA: 0x0003DEA0 File Offset: 0x0003CEA0
		public ReadOnlyCollection<DriveInfo> Drives
		{
			get
			{
				return FileSystem.Drives;
			}
		}

		/// <summary>
		///               Gets an object that provides properties for accessing commonly referenced directories.
		///           </summary>
		/// <returns>
		///               This property returns the My.Computer.FileSystem.SpecialDirectories Object for the computer.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06000843 RID: 2115 RVA: 0x0003DEB4 File Offset: 0x0003CEB4
		public SpecialDirectoriesProxy SpecialDirectories
		{
			get
			{
				if (this.m_SpecialDirectoriesProxy == null)
				{
					this.m_SpecialDirectoriesProxy = new SpecialDirectoriesProxy();
				}
				return this.m_SpecialDirectoriesProxy;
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
		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x06000844 RID: 2116 RVA: 0x0003DEDC File Offset: 0x0003CEDC
		// (set) Token: 0x06000845 RID: 2117 RVA: 0x0003DEF0 File Offset: 0x0003CEF0
		public string CurrentDirectory
		{
			get
			{
				return FileSystem.CurrentDirectory;
			}
			set
			{
				FileSystem.CurrentDirectory = value;
			}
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
		// Token: 0x06000846 RID: 2118 RVA: 0x0003DEF8 File Offset: 0x0003CEF8
		public bool DirectoryExists(string directory)
		{
			return FileSystem.DirectoryExists(directory);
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
		// Token: 0x06000847 RID: 2119 RVA: 0x0003DF0C File Offset: 0x0003CF0C
		public bool FileExists(string file)
		{
			return FileSystem.FileExists(file);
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
		// Token: 0x06000848 RID: 2120 RVA: 0x0003DF20 File Offset: 0x0003CF20
		public void CreateDirectory(string directory)
		{
			FileSystem.CreateDirectory(directory);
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
		// Token: 0x06000849 RID: 2121 RVA: 0x0003DF28 File Offset: 0x0003CF28
		public DirectoryInfo GetDirectoryInfo(string directory)
		{
			return FileSystem.GetDirectoryInfo(directory);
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
		// Token: 0x0600084A RID: 2122 RVA: 0x0003DF3C File Offset: 0x0003CF3C
		public FileInfo GetFileInfo(string file)
		{
			return FileSystem.GetFileInfo(file);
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
		// Token: 0x0600084B RID: 2123 RVA: 0x0003DF50 File Offset: 0x0003CF50
		public DriveInfo GetDriveInfo(string drive)
		{
			return FileSystem.GetDriveInfo(drive);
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
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x0600084C RID: 2124 RVA: 0x0003DF64 File Offset: 0x0003CF64
		public ReadOnlyCollection<string> GetFiles(string directory)
		{
			return FileSystem.GetFiles(directory);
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
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x0600084D RID: 2125 RVA: 0x0003DF78 File Offset: 0x0003CF78
		public ReadOnlyCollection<string> GetFiles(string directory, Microsoft.VisualBasic.FileIO.SearchOption searchType, params string[] wildcards)
		{
			return FileSystem.GetFiles(directory, searchType, wildcards);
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
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x0600084E RID: 2126 RVA: 0x0003DF90 File Offset: 0x0003CF90
		public ReadOnlyCollection<string> GetDirectories(string directory)
		{
			return FileSystem.GetDirectories(directory);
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
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x0600084F RID: 2127 RVA: 0x0003DFA4 File Offset: 0x0003CFA4
		public ReadOnlyCollection<string> GetDirectories(string directory, Microsoft.VisualBasic.FileIO.SearchOption searchType, params string[] wildcards)
		{
			return FileSystem.GetDirectories(directory, searchType, wildcards);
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
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06000850 RID: 2128 RVA: 0x0003DFBC File Offset: 0x0003CFBC
		public ReadOnlyCollection<string> FindInFiles(string directory, string containsText, bool ignoreCase, Microsoft.VisualBasic.FileIO.SearchOption searchType)
		{
			return FileSystem.FindInFiles(directory, containsText, ignoreCase, searchType);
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
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06000851 RID: 2129 RVA: 0x0003DFD4 File Offset: 0x0003CFD4
		public ReadOnlyCollection<string> FindInFiles(string directory, string containsText, bool ignoreCase, Microsoft.VisualBasic.FileIO.SearchOption searchType, params string[] fileWildcards)
		{
			return FileSystem.FindInFiles(directory, containsText, ignoreCase, searchType, fileWildcards);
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
		// Token: 0x06000852 RID: 2130 RVA: 0x0003DFF0 File Offset: 0x0003CFF0
		public string GetParentPath(string path)
		{
			return FileSystem.GetParentPath(path);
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
		// Token: 0x06000853 RID: 2131 RVA: 0x0003E004 File Offset: 0x0003D004
		public string CombinePath(string baseDirectory, string relativePath)
		{
			return FileSystem.CombinePath(baseDirectory, relativePath);
		}

		/// <summary>
		///               Parses the file name out of the path provided.
		///           </summary>
		/// <returns>String.
		///           </returns>
		/// <param name="path">
		///               Required. Path to be parsed. String.
		///           </param>
		// Token: 0x06000854 RID: 2132 RVA: 0x0003E018 File Offset: 0x0003D018
		public string GetName(string path)
		{
			return FileSystem.GetName(path);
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
		// Token: 0x06000855 RID: 2133 RVA: 0x0003E02C File Offset: 0x0003D02C
		public string GetTempFileName()
		{
			return FileSystem.GetTempFileName();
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
		// Token: 0x06000856 RID: 2134 RVA: 0x0003E040 File Offset: 0x0003D040
		public string ReadAllText(string file)
		{
			return FileSystem.ReadAllText(file);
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
		// Token: 0x06000857 RID: 2135 RVA: 0x0003E054 File Offset: 0x0003D054
		public string ReadAllText(string file, Encoding encoding)
		{
			return FileSystem.ReadAllText(file, encoding);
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
		// Token: 0x06000858 RID: 2136 RVA: 0x0003E068 File Offset: 0x0003D068
		public byte[] ReadAllBytes(string file)
		{
			return FileSystem.ReadAllBytes(file);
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
		// Token: 0x06000859 RID: 2137 RVA: 0x0003E07C File Offset: 0x0003D07C
		public void WriteAllText(string file, string text, bool append)
		{
			FileSystem.WriteAllText(file, text, append);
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
		// Token: 0x0600085A RID: 2138 RVA: 0x0003E088 File Offset: 0x0003D088
		public void WriteAllText(string file, string text, bool append, Encoding encoding)
		{
			FileSystem.WriteAllText(file, text, append, encoding);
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
		// Token: 0x0600085B RID: 2139 RVA: 0x0003E094 File Offset: 0x0003D094
		public void WriteAllBytes(string file, byte[] data, bool append)
		{
			FileSystem.WriteAllBytes(file, data, append);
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
		// Token: 0x0600085C RID: 2140 RVA: 0x0003E0A0 File Offset: 0x0003D0A0
		public void CopyFile(string sourceFileName, string destinationFileName)
		{
			FileSystem.CopyFile(sourceFileName, destinationFileName);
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
		// Token: 0x0600085D RID: 2141 RVA: 0x0003E0AC File Offset: 0x0003D0AC
		public void CopyFile(string sourceFileName, string destinationFileName, bool overwrite)
		{
			FileSystem.CopyFile(sourceFileName, destinationFileName, overwrite);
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
		// Token: 0x0600085E RID: 2142 RVA: 0x0003E0B8 File Offset: 0x0003D0B8
		public void CopyFile(string sourceFileName, string destinationFileName, UIOption showUI)
		{
			FileSystem.CopyFile(sourceFileName, destinationFileName, showUI);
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
		// Token: 0x0600085F RID: 2143 RVA: 0x0003E0C4 File Offset: 0x0003D0C4
		public void CopyFile(string sourceFileName, string destinationFileName, UIOption showUI, UICancelOption onUserCancel)
		{
			FileSystem.CopyFile(sourceFileName, destinationFileName, showUI, onUserCancel);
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
		// Token: 0x06000860 RID: 2144 RVA: 0x0003E0D0 File Offset: 0x0003D0D0
		public void MoveFile(string sourceFileName, string destinationFileName)
		{
			FileSystem.MoveFile(sourceFileName, destinationFileName);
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
		// Token: 0x06000861 RID: 2145 RVA: 0x0003E0DC File Offset: 0x0003D0DC
		public void MoveFile(string sourceFileName, string destinationFileName, bool overwrite)
		{
			FileSystem.MoveFile(sourceFileName, destinationFileName, overwrite);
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
		// Token: 0x06000862 RID: 2146 RVA: 0x0003E0E8 File Offset: 0x0003D0E8
		public void MoveFile(string sourceFileName, string destinationFileName, UIOption showUI)
		{
			FileSystem.MoveFile(sourceFileName, destinationFileName, showUI);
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
		// Token: 0x06000863 RID: 2147 RVA: 0x0003E0F4 File Offset: 0x0003D0F4
		public void MoveFile(string sourceFileName, string destinationFileName, UIOption showUI, UICancelOption onUserCancel)
		{
			FileSystem.MoveFile(sourceFileName, destinationFileName, showUI, onUserCancel);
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
		// Token: 0x06000864 RID: 2148 RVA: 0x0003E100 File Offset: 0x0003D100
		public void CopyDirectory(string sourceDirectoryName, string destinationDirectoryName)
		{
			FileSystem.CopyDirectory(sourceDirectoryName, destinationDirectoryName);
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
		// Token: 0x06000865 RID: 2149 RVA: 0x0003E10C File Offset: 0x0003D10C
		public void CopyDirectory(string sourceDirectoryName, string destinationDirectoryName, bool overwrite)
		{
			FileSystem.CopyDirectory(sourceDirectoryName, destinationDirectoryName, overwrite);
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
		// Token: 0x06000866 RID: 2150 RVA: 0x0003E118 File Offset: 0x0003D118
		public void CopyDirectory(string sourceDirectoryName, string destinationDirectoryName, UIOption showUI)
		{
			FileSystem.CopyDirectory(sourceDirectoryName, destinationDirectoryName, showUI);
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
		// Token: 0x06000867 RID: 2151 RVA: 0x0003E124 File Offset: 0x0003D124
		public void CopyDirectory(string sourceDirectoryName, string destinationDirectoryName, UIOption showUI, UICancelOption onUserCancel)
		{
			FileSystem.CopyDirectory(sourceDirectoryName, destinationDirectoryName, showUI, onUserCancel);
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
		// Token: 0x06000868 RID: 2152 RVA: 0x0003E130 File Offset: 0x0003D130
		public void MoveDirectory(string sourceDirectoryName, string destinationDirectoryName)
		{
			FileSystem.MoveDirectory(sourceDirectoryName, destinationDirectoryName);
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
		// Token: 0x06000869 RID: 2153 RVA: 0x0003E13C File Offset: 0x0003D13C
		public void MoveDirectory(string sourceDirectoryName, string destinationDirectoryName, bool overwrite)
		{
			FileSystem.MoveDirectory(sourceDirectoryName, destinationDirectoryName, overwrite);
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
		// Token: 0x0600086A RID: 2154 RVA: 0x0003E148 File Offset: 0x0003D148
		public void MoveDirectory(string sourceDirectoryName, string destinationDirectoryName, UIOption showUI)
		{
			FileSystem.MoveDirectory(sourceDirectoryName, destinationDirectoryName, showUI);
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
		// Token: 0x0600086B RID: 2155 RVA: 0x0003E154 File Offset: 0x0003D154
		public void MoveDirectory(string sourceDirectoryName, string destinationDirectoryName, UIOption showUI, UICancelOption onUserCancel)
		{
			FileSystem.MoveDirectory(sourceDirectoryName, destinationDirectoryName, showUI, onUserCancel);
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
		// Token: 0x0600086C RID: 2156 RVA: 0x0003E160 File Offset: 0x0003D160
		public void DeleteFile(string file)
		{
			FileSystem.DeleteFile(file);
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
		// Token: 0x0600086D RID: 2157 RVA: 0x0003E168 File Offset: 0x0003D168
		public void DeleteFile(string file, UIOption showUI, RecycleOption recycle)
		{
			FileSystem.DeleteFile(file, showUI, recycle);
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
		// Token: 0x0600086E RID: 2158 RVA: 0x0003E174 File Offset: 0x0003D174
		public void DeleteFile(string file, UIOption showUI, RecycleOption recycle, UICancelOption onUserCancel)
		{
			FileSystem.DeleteFile(file, showUI, recycle, onUserCancel);
		}

		/// <summary>
		///               Deletes a directory.
		///           </summary>
		/// <param name="directory">String. Directory to be deleted. Required. 
		///           </param>
		/// <param name="onDirectoryNotEmpty">DeleteDirectoryOption Enumeration. Specifies what should be done when a directory that is to be deleted contains files or directories. Default is DeleteDirectoryOption.DeleteAllContents.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.UIPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Window="SafeSubWindows" />
		/// </PermissionSet>
		// Token: 0x0600086F RID: 2159 RVA: 0x0003E180 File Offset: 0x0003D180
		public void DeleteDirectory(string directory, DeleteDirectoryOption onDirectoryNotEmpty)
		{
			FileSystem.DeleteDirectory(directory, onDirectoryNotEmpty);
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
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.UIPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Window="SafeSubWindows" />
		/// </PermissionSet>
		// Token: 0x06000870 RID: 2160 RVA: 0x0003E18C File Offset: 0x0003D18C
		public void DeleteDirectory(string directory, UIOption showUI, RecycleOption recycle)
		{
			FileSystem.DeleteDirectory(directory, showUI, recycle);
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
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.UIPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Window="SafeSubWindows" />
		/// </PermissionSet>
		// Token: 0x06000871 RID: 2161 RVA: 0x0003E198 File Offset: 0x0003D198
		public void DeleteDirectory(string directory, UIOption showUI, RecycleOption recycle, UICancelOption onUserCancel)
		{
			FileSystem.DeleteDirectory(directory, showUI, recycle, onUserCancel);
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
		// Token: 0x06000872 RID: 2162 RVA: 0x0003E1A4 File Offset: 0x0003D1A4
		public void RenameFile(string file, string newName)
		{
			FileSystem.RenameFile(file, newName);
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
		// Token: 0x06000873 RID: 2163 RVA: 0x0003E1B0 File Offset: 0x0003D1B0
		public void RenameDirectory(string directory, string newName)
		{
			FileSystem.RenameDirectory(directory, newName);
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
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="ControlEvidence" />
		/// </PermissionSet>
		// Token: 0x06000874 RID: 2164 RVA: 0x0003E1BC File Offset: 0x0003D1BC
		public TextFieldParser OpenTextFieldParser(string file)
		{
			return FileSystem.OpenTextFieldParser(file);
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
		// Token: 0x06000875 RID: 2165 RVA: 0x0003E1D0 File Offset: 0x0003D1D0
		public TextFieldParser OpenTextFieldParser(string file, params string[] delimiters)
		{
			return FileSystem.OpenTextFieldParser(file, delimiters);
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
		// Token: 0x06000876 RID: 2166 RVA: 0x0003E1E4 File Offset: 0x0003D1E4
		public TextFieldParser OpenTextFieldParser(string file, params int[] fieldWidths)
		{
			return FileSystem.OpenTextFieldParser(file, fieldWidths);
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
		// Token: 0x06000877 RID: 2167 RVA: 0x0003E1F8 File Offset: 0x0003D1F8
		public StreamReader OpenTextFileReader(string file)
		{
			return FileSystem.OpenTextFileReader(file);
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
		// Token: 0x06000878 RID: 2168 RVA: 0x0003E20C File Offset: 0x0003D20C
		public StreamReader OpenTextFileReader(string file, Encoding encoding)
		{
			return FileSystem.OpenTextFileReader(file, encoding);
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
		// Token: 0x06000879 RID: 2169 RVA: 0x0003E220 File Offset: 0x0003D220
		public StreamWriter OpenTextFileWriter(string file, bool append)
		{
			return FileSystem.OpenTextFileWriter(file, append);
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
		// Token: 0x0600087A RID: 2170 RVA: 0x0003E234 File Offset: 0x0003D234
		public StreamWriter OpenTextFileWriter(string file, bool append, Encoding encoding)
		{
			return FileSystem.OpenTextFileWriter(file, append, encoding);
		}

		// Token: 0x0600087B RID: 2171 RVA: 0x0003E24C File Offset: 0x0003D24C
		internal FileSystemProxy()
		{
			this.m_SpecialDirectoriesProxy = null;
		}

		// Token: 0x0400067E RID: 1662
		private SpecialDirectoriesProxy m_SpecialDirectoriesProxy;
	}
}
