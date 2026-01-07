using System;
using System.Collections;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000023 RID: 35
	internal abstract class Message
	{
		// Token: 0x1700007D RID: 125
		// (get) Token: 0x060000F2 RID: 242 RVA: 0x0000480C File Offset: 0x0000380C
		protected virtual ArrayList Attachments
		{
			get
			{
				return this.m_Attachments;
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x060000F3 RID: 243 RVA: 0x00004824 File Offset: 0x00003824
		protected virtual ArrayList AttachmentNames
		{
			get
			{
				return this.m_AttachmentNames;
			}
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x0000483C File Offset: 0x0000383C
		public virtual void AddAttachment(string path, string name)
		{
			if (!File.Exists(path))
			{
				throw new FileNotFoundException();
			}
			this.m_Attachments.Add(path);
			this.m_AttachmentNames.Add(name);
		}

		// Token: 0x060000F5 RID: 245
		protected abstract IntPtr CreateDestinationOptions();

		// Token: 0x060000F6 RID: 246
		protected abstract void DestroyDestinationOptions(IntPtr options);

		// Token: 0x060000F7 RID: 247 RVA: 0x00004878 File Offset: 0x00003878
		protected virtual UXDFormatInfo CreateFormatInfo()
		{
			int count = this.AttachmentNames.Count;
			UXDFormatInfo result = default(UXDFormatInfo);
			result.nFiles = (ushort)count;
			if (count > 0)
			{
				int cb = Marshal.SizeOf(typeof(UXDFileInfo));
				IntPtr[] array = new IntPtr[count];
				for (int i = 0; i < count; i++)
				{
					UXDFileInfo uxdfileInfo = default(UXDFileInfo);
					uxdfileInfo.defaultFileName = (string)this.AttachmentNames[i];
					array[i] = Marshal.AllocCoTaskMem(cb);
					Marshal.StructureToPtr(uxdfileInfo, array[i], false);
				}
				result.files = Message.IntPtrArrayToIntPtr(array);
			}
			return result;
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00004947 File Offset: 0x00003947
		protected virtual void DestroyFormatInfo(UXDFormatInfo formatInfo)
		{
			Message.FreeIntPtrArray(formatInfo.files, (int)formatInfo.nFiles);
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00004960 File Offset: 0x00003960
		protected virtual UXDJobInfo CreateJobInfo()
		{
			int count = this.Attachments.Count;
			UXDJobInfo result = default(UXDJobInfo);
			result.nFiles = (ushort)count;
			if (count > 0)
			{
				IntPtr[] array = new IntPtr[count];
				for (int i = 0; i < count; i++)
				{
					array[i] = Marshal.StringToCoTaskMemAnsi((string)this.Attachments[i]);
				}
				result.intermediateFilePaths = Message.IntPtrArrayToIntPtr(array);
			}
			return result;
		}

		// Token: 0x060000FA RID: 250 RVA: 0x000049EB File Offset: 0x000039EB
		protected virtual void DestroyJobInfo(UXDJobInfo jobInfo)
		{
			Message.FreeIntPtrArray(jobInfo.intermediateFilePaths, (int)jobInfo.nFiles);
		}

		// Token: 0x060000FB RID: 251
		public abstract void Send();

		// Token: 0x060000FC RID: 252 RVA: 0x00004A04 File Offset: 0x00003A04
		protected static string GetDLLPath()
		{
			RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Business Objects\\10.5\\Crystal Reports");
			string result;
			if (registryKey == null)
			{
				result = string.Empty;
			}
			else
			{
				string text = (string)registryKey.GetValue("CommonFiles");
				if (text == null)
				{
					result = string.Empty;
				}
				else
				{
					result = text;
				}
			}
			return result;
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00004A60 File Offset: 0x00003A60
		protected static IntPtr IntPtrArrayToIntPtr(IntPtr[] array)
		{
			int num = Marshal.SizeOf(typeof(IntPtr));
			IntPtr intPtr = Marshal.AllocCoTaskMem(num * array.Length);
			for (int i = 0; i < array.Length; i++)
			{
				Marshal.WriteIntPtr(intPtr, num * i, array[i]);
			}
			return intPtr;
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00004ABC File Offset: 0x00003ABC
		protected static void FreeIntPtrArray(IntPtr array, int len)
		{
			int num = Marshal.SizeOf(typeof(IntPtr));
			if (array != IntPtr.Zero)
			{
				for (int i = 0; i < len; i++)
				{
					Marshal.FreeCoTaskMem(Marshal.ReadIntPtr(array, num * i));
				}
				Marshal.FreeCoTaskMem(array);
			}
		}

		// Token: 0x060000FF RID: 255
		[DllImport("kernel32.dll", BestFitMapping = false, CharSet = CharSet.Auto, SetLastError = true)]
		protected static extern IntPtr LoadLibrary(string filename);

		// Token: 0x04000022 RID: 34
		private const string CR_REGKEY = "SOFTWARE\\Business Objects\\10.5\\Crystal Reports";

		// Token: 0x04000023 RID: 35
		private const string CR_COMMON_FILES = "CommonFiles";

		// Token: 0x04000024 RID: 36
		private ArrayList m_Attachments = new ArrayList();

		// Token: 0x04000025 RID: 37
		private ArrayList m_AttachmentNames = new ArrayList();

		// Token: 0x02000024 RID: 36
		protected enum UXError
		{
			// Token: 0x04000027 RID: 39
			UXDLLError = -1,
			// Token: 0x04000028 RID: 40
			UXNoError,
			// Token: 0x04000029 RID: 41
			UXNotImplemented,
			// Token: 0x0400002A RID: 42
			UXMemoryFull,
			// Token: 0x0400002B RID: 43
			UXDiskFull,
			// Token: 0x0400002C RID: 44
			UXInvalidSeekAddress,
			// Token: 0x0400002D RID: 45
			UXBadArguments,
			// Token: 0x0400002E RID: 46
			UXUserCancelled,
			// Token: 0x0400002F RID: 47
			UXNotAvailable
		}
	}
}
