using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Excel.Core.BinaryFormat
{
	// Token: 0x0200002B RID: 43
	internal class XlsRootDirectory
	{
		// Token: 0x060000AE RID: 174 RVA: 0x00003944 File Offset: 0x00001B44
		public XlsRootDirectory(XlsHeader hdr)
		{
			XlsStream xlsStream = new XlsStream(hdr, hdr.RootDirectoryEntryStart, false, null);
			byte[] array = xlsStream.ReadStream();
			List<XlsDirectoryEntry> list = new List<XlsDirectoryEntry>();
			for (int i = 0; i < array.Length; i += 128)
			{
				byte[] array2 = new byte[128];
				Buffer.BlockCopy(array, i, array2, 0, array2.Length);
				list.Add(new XlsDirectoryEntry(array2, hdr));
			}
			this.m_entries = list;
			for (int j = 0; j < list.Count; j++)
			{
				XlsDirectoryEntry xlsDirectoryEntry = list[j];
				if (this.m_root == null && xlsDirectoryEntry.EntryType == STGTY.STGTY_ROOT)
				{
					this.m_root = xlsDirectoryEntry;
				}
				if (xlsDirectoryEntry.ChildSid != 4294967295U)
				{
					xlsDirectoryEntry.Child = list[(int)xlsDirectoryEntry.ChildSid];
				}
				if (xlsDirectoryEntry.LeftSiblingSid != 4294967295U)
				{
					xlsDirectoryEntry.LeftSibling = list[(int)xlsDirectoryEntry.LeftSiblingSid];
				}
				if (xlsDirectoryEntry.RightSiblingSid != 4294967295U)
				{
					xlsDirectoryEntry.RightSibling = list[(int)xlsDirectoryEntry.RightSiblingSid];
				}
			}
			xlsStream.CalculateMiniFat(this);
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060000AF RID: 175 RVA: 0x00003A4E File Offset: 0x00001C4E
		public ReadOnlyCollection<XlsDirectoryEntry> Entries
		{
			get
			{
				return this.m_entries.AsReadOnly();
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060000B0 RID: 176 RVA: 0x00003A5B File Offset: 0x00001C5B
		public XlsDirectoryEntry RootEntry
		{
			get
			{
				return this.m_root;
			}
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00003A64 File Offset: 0x00001C64
		public XlsDirectoryEntry FindEntry(string EntryName)
		{
			foreach (XlsDirectoryEntry xlsDirectoryEntry in this.m_entries)
			{
				if (string.Equals(xlsDirectoryEntry.EntryName, EntryName, StringComparison.CurrentCultureIgnoreCase))
				{
					return xlsDirectoryEntry;
				}
			}
			return null;
		}

		// Token: 0x040000D5 RID: 213
		private readonly List<XlsDirectoryEntry> m_entries;

		// Token: 0x040000D6 RID: 214
		private readonly XlsDirectoryEntry m_root;
	}
}
