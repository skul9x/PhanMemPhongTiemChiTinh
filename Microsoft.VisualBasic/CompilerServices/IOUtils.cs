using System;
using System.ComponentModel;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;
using System.Threading;

namespace Microsoft.VisualBasic.CompilerServices
{
	// Token: 0x0200007E RID: 126
	[EditorBrowsable(EditorBrowsableState.Never)]
	internal class IOUtils
	{
		// Token: 0x060003D6 RID: 982 RVA: 0x0001781C File Offset: 0x0001681C
		private IOUtils()
		{
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x00017824 File Offset: 0x00016824
		internal static string FindFirstFile(Assembly assem, string PathName, FileAttributes Attributes)
		{
			string text = null;
			checked
			{
				string text2;
				if (PathName.Length > 0 && PathName[PathName.Length - 1] == Path.DirectorySeparatorChar)
				{
					text = Path.GetFullPath(PathName);
					text2 = "*.*";
				}
				else
				{
					if (PathName.Length == 0)
					{
						text2 = "*.*";
					}
					else
					{
						text2 = Path.GetFileName(PathName);
						text = Path.GetDirectoryName(PathName);
						if (text2 == null || text2.Length == 0 || Operators.CompareString(text2, ".", false) == 0)
						{
							text2 = "*.*";
						}
					}
					if (text == null || text.Length == 0)
					{
						if (Path.IsPathRooted(PathName))
						{
							text = Path.GetPathRoot(PathName);
						}
						else
						{
							text = Environment.CurrentDirectory;
							if (text[text.Length - 1] != Path.DirectorySeparatorChar)
							{
								text += Conversions.ToString(Path.DirectorySeparatorChar);
							}
						}
					}
					else if (text[text.Length - 1] != Path.DirectorySeparatorChar)
					{
						text += Conversions.ToString(Path.DirectorySeparatorChar);
					}
					if (Operators.CompareString(text2, "..", false) == 0)
					{
						text += "..\\";
						text2 = "*.*";
					}
				}
				FileSystemInfo[] fileSystemInfos;
				try
				{
					DirectoryInfo parent = Directory.GetParent(text + text2);
					fileSystemInfos = parent.GetFileSystemInfos(text2);
				}
				catch (SecurityException ex)
				{
					throw ex;
				}
				catch (IOException e) when (Marshal.GetHRForException(e) == -2147024875)
				{
					throw ExceptionUtils.VbMakeException(52);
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
				catch (Exception)
				{
					return "";
				}
				AssemblyData assemblyData = ProjectData.GetProjectData().GetAssemblyData(assem);
				assemblyData.m_DirFiles = fileSystemInfos;
				assemblyData.m_DirNextFileIndex = 0;
				assemblyData.m_DirAttributes = Attributes;
				if (fileSystemInfos == null || fileSystemInfos.Length == 0)
				{
					return "";
				}
				return IOUtils.FindFileFilter(assemblyData);
			}
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x00017A20 File Offset: 0x00016A20
		internal static string FindNextFile(Assembly assem)
		{
			AssemblyData assemblyData = ProjectData.GetProjectData().GetAssemblyData(assem);
			if (assemblyData.m_DirFiles == null)
			{
				throw new ArgumentException(Utils.GetResourceString("DIR_IllegalCall"));
			}
			if (assemblyData.m_DirNextFileIndex > assemblyData.m_DirFiles.GetUpperBound(0))
			{
				assemblyData.m_DirFiles = null;
				assemblyData.m_DirNextFileIndex = 0;
				return null;
			}
			return IOUtils.FindFileFilter(assemblyData);
		}

		// Token: 0x060003D9 RID: 985 RVA: 0x00017A7C File Offset: 0x00016A7C
		private static string FindFileFilter(AssemblyData oAssemblyData)
		{
			FileSystemInfo[] dirFiles = oAssemblyData.m_DirFiles;
			checked
			{
				for (int i = oAssemblyData.m_DirNextFileIndex; i <= dirFiles.GetUpperBound(0); i++)
				{
					FileSystemInfo fileSystemInfo = dirFiles[i];
					if ((fileSystemInfo.Attributes & (FileAttributes.Hidden | FileAttributes.System | FileAttributes.Directory)) == (FileAttributes)0 || (fileSystemInfo.Attributes & oAssemblyData.m_DirAttributes) != (FileAttributes)0)
					{
						oAssemblyData.m_DirNextFileIndex = i + 1;
						return dirFiles[i].Name;
					}
				}
				oAssemblyData.m_DirFiles = null;
				oAssemblyData.m_DirNextFileIndex = 0;
				return null;
			}
		}
	}
}
