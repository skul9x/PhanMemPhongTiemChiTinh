using System;
using System.Collections;
using System.ComponentModel;
using System.IO;

namespace Microsoft.VisualBasic.CompilerServices
{
	// Token: 0x020000A3 RID: 163
	[EditorBrowsable(EditorBrowsableState.Never)]
	internal sealed class AssemblyData
	{
		// Token: 0x0600057B RID: 1403 RVA: 0x0002DC38 File Offset: 0x0002CC38
		public AssemblyData()
		{
			ArrayList arrayList = new ArrayList(256);
			object value = null;
			int num = 0;
			checked
			{
				do
				{
					arrayList.Add(value);
					num++;
				}
				while (num <= 255);
				this.m_Files = arrayList;
			}
		}

		// Token: 0x0600057C RID: 1404 RVA: 0x0002DC78 File Offset: 0x0002CC78
		internal VB6File GetChannelObj(int lChannel)
		{
			object obj;
			if (lChannel < this.m_Files.Count)
			{
				obj = this.m_Files[lChannel];
			}
			else
			{
				obj = null;
			}
			return (VB6File)obj;
		}

		// Token: 0x0600057D RID: 1405 RVA: 0x0002DCAC File Offset: 0x0002CCAC
		internal void SetChannelObj(int lChannel, VB6File oFile)
		{
			if (this.m_Files == null)
			{
				this.m_Files = new ArrayList(256);
			}
			if (oFile == null)
			{
				VB6File vb6File = (VB6File)this.m_Files[lChannel];
				if (vb6File != null)
				{
					vb6File.CloseFile();
				}
				this.m_Files[lChannel] = null;
			}
			else
			{
				this.m_Files[lChannel] = oFile;
			}
		}

		// Token: 0x0400043E RID: 1086
		public ArrayList m_Files;

		// Token: 0x0400043F RID: 1087
		internal FileSystemInfo[] m_DirFiles;

		// Token: 0x04000440 RID: 1088
		internal int m_DirNextFileIndex;

		// Token: 0x04000441 RID: 1089
		internal FileAttributes m_DirAttributes;
	}
}
