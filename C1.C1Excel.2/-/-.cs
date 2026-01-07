using System;
using System.Collections;
using System.Globalization;
using System.IO;

namespace \u0080\u0083\u0002
{
	// Token: 0x020000B2 RID: 178
	internal class \u0082\u0083\u0002 : IEnumerable, ICollection
	{
		// Token: 0x06000714 RID: 1812 RVA: 0x00037918 File Offset: 0x00034118
		internal \u0082\u0083\u0002(\u0083\u0083\u0002 owner)
		{
			this.\u0001 = owner;
		}

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x06000715 RID: 1813 RVA: 0x00037928 File Offset: 0x00034128
		bool ICollection.IsSynchronized
		{
			get
			{
				return this.\u0001.\u0016.IsSynchronized;
			}
		}

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x06000716 RID: 1814 RVA: 0x0003793C File Offset: 0x0003413C
		object ICollection.SyncRoot
		{
			get
			{
				return this.\u0001.\u0016.SyncRoot;
			}
		}

		// Token: 0x06000717 RID: 1815 RVA: 0x00037950 File Offset: 0x00034150
		void ICollection.\u001D\u008C(Array array, int index)
		{
			this.\u0001.\u0016.CopyTo(array, index);
		}

		// Token: 0x06000718 RID: 1816 RVA: 0x00037964 File Offset: 0x00034164
		IEnumerator IEnumerable.\u000E\u0016()
		{
			return this.\u0001.\u0016.GetEnumerator();
		}

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x06000719 RID: 1817 RVA: 0x00037978 File Offset: 0x00034178
		public int Count
		{
			get
			{
				return this.\u0001.\u0016.Count;
			}
		}

		// Token: 0x17000204 RID: 516
		public \u0081\u0083\u0002 this[int index]
		{
			get
			{
				return (\u0081\u0083\u0002)this.\u0001.\u0016[index];
			}
		}

		// Token: 0x17000205 RID: 517
		public \u0081\u0083\u0002 this[string name]
		{
			get
			{
				int num = this.IndexOf(name);
				if (num >= 0)
				{
					return this[num];
				}
				return null;
			}
		}

		// Token: 0x0600071C RID: 1820 RVA: 0x000379C8 File Offset: 0x000341C8
		public bool Contains(string name)
		{
			return this.IndexOf(name) >= 0;
		}

		// Token: 0x0600071D RID: 1821 RVA: 0x000379D8 File Offset: 0x000341D8
		public int IndexOf(string name)
		{
			for (int i = 0; i < this.Count; i++)
			{
				string fileName = this[i].FileName;
				if (string.Compare(name, fileName, true, CultureInfo.InvariantCulture) == 0)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x0600071E RID: 1822 RVA: 0x00037A18 File Offset: 0x00034218
		public void Add(string fileName)
		{
			this.Add(fileName, 0);
		}

		// Token: 0x0600071F RID: 1823 RVA: 0x00037A24 File Offset: 0x00034224
		public void Add(string[] fileNames)
		{
			foreach (string fileName in fileNames)
			{
				this.Add(fileName, 0);
			}
		}

		// Token: 0x06000720 RID: 1824 RVA: 0x00037A50 File Offset: 0x00034250
		public void Add(string fileName, int pathLevels)
		{
			string entryName = \u0082\u0083\u0002.\u0004\u0093\u0002(fileName, pathLevels);
			this.Add(fileName, entryName);
		}

		// Token: 0x06000721 RID: 1825 RVA: 0x00037A70 File Offset: 0x00034270
		public void Add(string fileName, string entryName)
		{
			if (string.Compare(fileName, this.\u0001.FileName, true, CultureInfo.InvariantCulture) == 0)
			{
				string message = \u0088\u0004\u0002.\u0086\u0005\u0002("Can't add a zip file to itself.");
				throw new ArgumentException(message);
			}
			bool flag = File.Exists(fileName);
			bool flag2 = !flag && Directory.Exists(fileName);
			if (!flag && !flag2)
			{
				string text = \u0088\u0004\u0002.\u0086\u0005\u0002("File not found: '{0}'.");
				text = string.Format(text, fileName);
				throw new FileNotFoundException(text);
			}
			this.\u0001.Add(fileName, entryName);
		}

		// Token: 0x06000722 RID: 1826 RVA: 0x00037AEC File Offset: 0x000342EC
		public void Add(Stream stream, string entryName)
		{
			this.\u0001.Add(stream, entryName);
		}

		// Token: 0x06000723 RID: 1827 RVA: 0x00037AFC File Offset: 0x000342FC
		public void \u0001\u0093\u0002(string path)
		{
			this.\u0001\u0093\u0002(path, "*.*", true, 0);
		}

		// Token: 0x06000724 RID: 1828 RVA: 0x00037B0C File Offset: 0x0003430C
		public void \u0001\u0093\u0002(string path, string searchPattern)
		{
			this.\u0001\u0093\u0002(path, searchPattern, true, 0);
		}

		// Token: 0x06000725 RID: 1829 RVA: 0x00037B18 File Offset: 0x00034318
		public void \u0001\u0093\u0002(string path, string searchPattern, bool includeSubfolders)
		{
			this.\u0001\u0093\u0002(path, searchPattern, includeSubfolders, 0);
		}

		// Token: 0x06000726 RID: 1830 RVA: 0x00037B24 File Offset: 0x00034324
		private void \u0001\u0093\u0002(string path, string searchPattern, bool includeSubfolders, int level)
		{
			string[] files = Directory.GetFiles(path, searchPattern);
			string[] directories = Directory.GetDirectories(path);
			if (files.Length == 0 && directories.Length == 0 && level > 0)
			{
				this.Add(path, level - 1);
			}
			foreach (string fileName in files)
			{
				this.Add(fileName, level);
			}
			if (includeSubfolders)
			{
				foreach (string path2 in directories)
				{
					this.\u0001\u0093\u0002(path2, searchPattern, true, level + 1);
				}
			}
		}

		// Token: 0x06000727 RID: 1831 RVA: 0x00037BAC File Offset: 0x000343AC
		public void \u0002\u0093\u0002(string path)
		{
			foreach (object obj in ((IEnumerable)this))
			{
				\u0081\u0083\u0002 u0081_u0083_u = (\u0081\u0083\u0002)obj;
				string fileName = u0081_u0083_u.FileName;
				string text = Path.Combine(path, Path.GetDirectoryName(fileName));
				string fileName2 = Path.GetFileName(fileName);
				if (!Directory.Exists(text))
				{
					Directory.CreateDirectory(text);
				}
				this.\u0003\u0088(u0081_u0083_u.FileName, Path.Combine(text, fileName2));
			}
		}

		// Token: 0x06000728 RID: 1832 RVA: 0x00037C40 File Offset: 0x00034440
		public void Remove(int index)
		{
			this.\u0001.Remove(index);
		}

		// Token: 0x06000729 RID: 1833 RVA: 0x00037C50 File Offset: 0x00034450
		public void Remove(string fileName)
		{
			this.Remove(this.IndexOf(fileName));
		}

		// Token: 0x0600072A RID: 1834 RVA: 0x00037C60 File Offset: 0x00034460
		public void Remove(int[] indices)
		{
			this.\u0001.Remove(indices);
		}

		// Token: 0x0600072B RID: 1835 RVA: 0x00037C70 File Offset: 0x00034470
		public void Remove(string[] entryNames)
		{
			int[] array = new int[entryNames.Length];
			for (int i = 0; i < entryNames.Length; i++)
			{
				array[i] = this.IndexOf(entryNames[i]);
			}
			this.Remove(array);
		}

		// Token: 0x0600072C RID: 1836 RVA: 0x00037CA8 File Offset: 0x000344A8
		public void \u0003\u0088(int index, string destFileName)
		{
			if (string.Compare(destFileName, this.\u0001.FileName, true, CultureInfo.InvariantCulture) == 0)
			{
				string message = \u0088\u0004\u0002.\u0086\u0005\u0002("Can't extract entry over parent zip file.");
				throw new ArgumentException(message, destFileName);
			}
			if (index < 0 || index >= this.Count)
			{
				string message2 = \u0088\u0004\u0002.\u0086\u0005\u0002("Invalid index or entry name.");
				throw new IndexOutOfRangeException(message2);
			}
			this.\u0001.\u0003\u0088(index, destFileName);
		}

		// Token: 0x0600072D RID: 1837 RVA: 0x00037D10 File Offset: 0x00034510
		public void \u0003\u0088(string entryName, string destFileName)
		{
			this.\u0003\u0088(this.IndexOf(entryName), destFileName);
		}

		// Token: 0x0600072E RID: 1838 RVA: 0x00037D20 File Offset: 0x00034520
		public void \u0003\u0088(int index)
		{
			string text = (this.\u0001.FileName.Length > 0) ? Path.GetDirectoryName(this.\u0001.FileName) : string.Empty;
			if (text.Length > 0)
			{
				text += Path.DirectorySeparatorChar;
			}
			text += Path.GetFileName(this.\u0001.Entries[index].FileName);
			this.\u0003\u0088(index, text);
		}

		// Token: 0x0600072F RID: 1839 RVA: 0x00037D9C File Offset: 0x0003459C
		public void \u0003\u0088(string entryName)
		{
			this.\u0003\u0088(this.IndexOf(entryName));
		}

		// Token: 0x06000730 RID: 1840 RVA: 0x00037DAC File Offset: 0x000345AC
		public Stream \u0003\u0093\u0002(string entryName, bool useMemory)
		{
			return this.\u0001.\u0003\u0093\u0002(entryName, useMemory);
		}

		// Token: 0x06000731 RID: 1841 RVA: 0x00037DBC File Offset: 0x000345BC
		internal static string \u0004\u0093\u0002(string fileName, int pathLevels)
		{
			string text = Path.GetFileName(fileName);
			DirectoryInfo directoryInfo = new DirectoryInfo(fileName);
			for (int i = 0; i < pathLevels; i++)
			{
				text = string.Format("{0}{1}{2}", directoryInfo.Parent.Name, Path.DirectorySeparatorChar, text);
				directoryInfo = directoryInfo.Parent;
			}
			return text;
		}

		// Token: 0x0400066C RID: 1644
		private \u0083\u0083\u0002 \u0001;
	}
}
