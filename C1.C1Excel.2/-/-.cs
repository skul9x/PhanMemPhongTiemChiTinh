using System;
using System.Collections;
using System.IO;
using System.Text;

namespace \u0080\u0083\u0002
{
	// Token: 0x020000B3 RID: 179
	internal class \u0083\u0083\u0002 : IDisposable
	{
		// Token: 0x06000732 RID: 1842 RVA: 0x00037E0C File Offset: 0x0003460C
		public \u0083\u0083\u0002()
		{
			this.\u001A = \u0088\u0083\u0002.\u0004;
			this.\u0013 = string.Empty;
			this.\u0014 = string.Empty;
			this.\u0015 = string.Empty;
			this.\u0016 = new ArrayList();
			this.\u001B = new \u0082\u0083\u0002(this);
			this.\u001E = 524288;
			this.\u001F = null;
			this.\u001D = null;
		}

		// Token: 0x06000733 RID: 1843 RVA: 0x00037E88 File Offset: 0x00034688
		public \u0083\u0083\u0002(string fileName, bool create) : this()
		{
			if (create)
			{
				this.\u0002\u001B(fileName);
				return;
			}
			this.\u0005\u0093\u0002(fileName);
		}

		// Token: 0x06000734 RID: 1844 RVA: 0x00037EA4 File Offset: 0x000346A4
		public \u0083\u0083\u0002(string fileName) : this(fileName, false)
		{
		}

		// Token: 0x06000735 RID: 1845 RVA: 0x00037EB0 File Offset: 0x000346B0
		public \u0083\u0083\u0002(Stream stream, bool create) : this()
		{
			if (create)
			{
				this.\u0002\u001B(stream);
				return;
			}
			this.\u0005\u0093\u0002(stream);
		}

		// Token: 0x06000736 RID: 1846 RVA: 0x00037ECC File Offset: 0x000346CC
		public \u0083\u0083\u0002(Stream stream) : this(stream, false)
		{
		}

		// Token: 0x06000737 RID: 1847 RVA: 0x00037ED8 File Offset: 0x000346D8
		void IDisposable.\u008E\u0019()
		{
			this.\u0016\u0093\u0002();
		}

		// Token: 0x06000738 RID: 1848 RVA: 0x00037EE0 File Offset: 0x000346E0
		public void \u0005\u0093\u0002(string fileName)
		{
			if (!File.Exists(fileName))
			{
				this.\u0002\u001B(fileName);
				return;
			}
			Stream s = null;
			try
			{
				s = this.\u001C\u0093\u0002(fileName, true, true);
			}
			finally
			{
				this.\u001D\u0093\u0002(s);
			}
		}

		// Token: 0x06000739 RID: 1849 RVA: 0x00037F24 File Offset: 0x00034724
		public void \u0002\u001B(string fileName)
		{
			this.Close();
			using (FileStream fileStream = new FileStream(fileName, FileMode.Create))
			{
				this.\u001E\u0093\u0002(fileStream);
			}
			this.\u0013 = fileName;
		}

		// Token: 0x0600073A RID: 1850 RVA: 0x00037F6C File Offset: 0x0003476C
		public void \u0005\u0093\u0002(Stream stream)
		{
			this.Close();
			this.\u0016\u0093\u0002();
			this.\u001C\u0093\u0002(stream, true);
			this.\u001D = stream;
		}

		// Token: 0x0600073B RID: 1851 RVA: 0x00037F8C File Offset: 0x0003478C
		public void \u0002\u001B(Stream stream)
		{
			this.Close();
			this.\u0016\u0093\u0002();
			this.\u001E\u0093\u0002(stream);
			this.\u001D = stream;
		}

		// Token: 0x0600073C RID: 1852 RVA: 0x00037FA8 File Offset: 0x000347A8
		public void Close()
		{
			this.\u0006 = 0;
			this.\u0007 = 0;
			this.\u0008 = 0;
			this.\u000E = 0;
			this.\u000F = 0U;
			this.\u0010 = 0U;
			this.\u0011 = 0U;
			this.\u0012 = 0;
			this.\u0013 = string.Empty;
			this.\u0014 = string.Empty;
			this.\u0015 = string.Empty;
			this.\u0016.Clear();
		}

		// Token: 0x0600073D RID: 1853 RVA: 0x0003801C File Offset: 0x0003481C
		public void \u008F\u001C\u0002()
		{
			this.\u0005\u0093\u0002(this.\u0013);
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x0600073E RID: 1854 RVA: 0x0003802C File Offset: 0x0003482C
		public string FileName
		{
			get
			{
				return this.\u0013;
			}
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x0600073F RID: 1855 RVA: 0x00038034 File Offset: 0x00034834
		// (set) Token: 0x06000740 RID: 1856 RVA: 0x0003803C File Offset: 0x0003483C
		public string Password
		{
			get
			{
				return this.\u0015;
			}
			set
			{
				this.\u0015 = ((value != null) ? value : string.Empty);
			}
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x06000741 RID: 1857 RVA: 0x00038050 File Offset: 0x00034850
		// (set) Token: 0x06000742 RID: 1858 RVA: 0x00038058 File Offset: 0x00034858
		public string Comment
		{
			get
			{
				return this.\u0014;
			}
			set
			{
				Stream stream = null;
				try
				{
					stream = this.\u001C\u0093\u0002(this.FileName);
					stream.SetLength((long)((ulong)(this.\u0011 + this.\u0010)));
					if (value == null)
					{
						value = string.Empty;
					}
					this.\u0014 = value;
					this.\u0012 = (short)this.\u0014.Length;
					this.\u001E\u0093\u0002(stream);
				}
				finally
				{
					this.\u001D\u0093\u0002(stream);
				}
			}
		}

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x06000743 RID: 1859 RVA: 0x000380CC File Offset: 0x000348CC
		// (set) Token: 0x06000744 RID: 1860 RVA: 0x000380D4 File Offset: 0x000348D4
		public \u0088\u0083\u0002 CompressionLevel
		{
			get
			{
				return this.\u001A;
			}
			set
			{
				this.\u001A = value;
			}
		}

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x06000745 RID: 1861 RVA: 0x000380E0 File Offset: 0x000348E0
		public \u0082\u0083\u0002 Entries
		{
			get
			{
				return this.\u001B;
			}
		}

		// Token: 0x06000746 RID: 1862 RVA: 0x000380E8 File Offset: 0x000348E8
		public static bool \u000E\u0093\u0002(string fileName)
		{
			if (!File.Exists(fileName))
			{
				return false;
			}
			bool result;
			try
			{
				\u0083\u0083\u0002 u0083_u0083_u = new \u0083\u0083\u0002();
				u0083_u0083_u.\u0005\u0093\u0002(fileName);
				result = true;
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000747 RID: 1863 RVA: 0x00038128 File Offset: 0x00034928
		public static bool \u000E\u0093\u0002(Stream stream)
		{
			if (stream == null || stream.Length < 22L)
			{
				return false;
			}
			long position = stream.Position;
			bool result;
			try
			{
				\u0083\u0083\u0002 u0083_u0083_u = new \u0083\u0083\u0002();
				u0083_u0083_u.\u0005\u0093\u0002(stream);
				result = true;
			}
			catch
			{
				result = false;
			}
			finally
			{
				stream.Position = position;
			}
			return result;
		}

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x06000748 RID: 1864 RVA: 0x00038188 File Offset: 0x00034988
		// (set) Token: 0x06000749 RID: 1865 RVA: 0x00038190 File Offset: 0x00034990
		public bool OverwriteReadOnly
		{
			get
			{
				return this.\u0017;
			}
			set
			{
				this.\u0017 = value;
			}
		}

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x0600074A RID: 1866 RVA: 0x0003819C File Offset: 0x0003499C
		// (set) Token: 0x0600074B RID: 1867 RVA: 0x000381A4 File Offset: 0x000349A4
		public bool OverwriteHidden
		{
			get
			{
				return this.\u0018;
			}
			set
			{
				this.\u0018 = value;
			}
		}

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x0600074C RID: 1868 RVA: 0x000381B0 File Offset: 0x000349B0
		// (set) Token: 0x0600074D RID: 1869 RVA: 0x000381B8 File Offset: 0x000349B8
		public bool OverwriteSystem
		{
			get
			{
				return this.\u0019;
			}
			set
			{
				this.\u0019 = value;
			}
		}

		// Token: 0x0600074E RID: 1870 RVA: 0x000381C4 File Offset: 0x000349C4
		public void \u0015\u0093\u0002()
		{
			this.\u0016\u0093\u0002();
			this.\u001D = this.\u001C\u0093\u0002(this.FileName);
		}

		// Token: 0x0600074F RID: 1871 RVA: 0x000381E0 File Offset: 0x000349E0
		public void \u0016\u0093\u0002()
		{
			if (this.\u001D != null)
			{
				this.\u001D.Close();
				this.\u001D = null;
			}
		}

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x06000750 RID: 1872 RVA: 0x000381FC File Offset: 0x000349FC
		// (set) Token: 0x06000751 RID: 1873 RVA: 0x00038204 File Offset: 0x00034A04
		public int MemoryThreshold
		{
			get
			{
				return this.\u001E;
			}
			set
			{
				this.\u001E = value;
			}
		}

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x06000752 RID: 1874 RVA: 0x00038210 File Offset: 0x00034A10
		// (set) Token: 0x06000753 RID: 1875 RVA: 0x00038218 File Offset: 0x00034A18
		public string TempFileName
		{
			get
			{
				return this.\u001F;
			}
			set
			{
				this.\u001F = value;
			}
		}

		// Token: 0x06000754 RID: 1876 RVA: 0x00038224 File Offset: 0x00034A24
		internal void Add(string fileName, string entryName)
		{
			if (File.Exists(fileName))
			{
				using (FileStream fileStream = new FileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
				{
					this.Add(fileStream, entryName);
					return;
				}
			}
			if (Directory.Exists(fileName))
			{
				Stream stream = this.\u0003\u0093\u0002(fileName, entryName, true);
				stream.Close();
				return;
			}
			string text = \u0088\u0004\u0002.\u0086\u0005\u0002("File not found: '{0}'.");
			text = string.Format(text, fileName);
			throw new FileNotFoundException(text);
		}

		// Token: 0x06000755 RID: 1877 RVA: 0x0003829C File Offset: 0x00034A9C
		internal void Add(Stream srcStream, string entryName)
		{
			if ((this.FileName == null || this.FileName.Length == 0) && this.\u001D == null)
			{
				string message = \u0088\u0004\u0002.\u0086\u0005\u0002("Zip file is not open.");
				throw new ArgumentException(message);
			}
			string fileName = null;
			FileStream fileStream = srcStream as FileStream;
			if (fileStream != null)
			{
				fileName = fileStream.Name;
			}
			bool memory = srcStream.Length < (long)this.\u001E;
			Stream stream = this.\u0003\u0093\u0002(fileName, entryName, memory);
			long num = srcStream.Length - srcStream.Position;
			if (!this.\u001F\u0093\u0002(stream, srcStream, (uint)num, entryName))
			{
				\u008A\u0083\u0002 u008A_u0083_u = stream as \u008A\u0083\u0002;
				u008A_u0083_u.\u0090\u0093\u0002();
			}
			stream.Close();
		}

		// Token: 0x06000756 RID: 1878 RVA: 0x00038340 File Offset: 0x00034B40
		internal void Remove(int index)
		{
			if ((this.FileName == null || this.FileName.Length == 0) && this.\u001D == null)
			{
				string message = \u0088\u0004\u0002.\u0086\u0005\u0002("Zip file is not open.");
				throw new ArgumentException(message);
			}
			if (index < 0 || index >= this.Entries.Count)
			{
				string message2 = \u0088\u0004\u0002.\u0086\u0005\u0002("Invalid index or entry name.");
				throw new IndexOutOfRangeException(message2);
			}
			Stream stream = null;
			try
			{
				stream = this.\u001C\u0093\u0002(this.FileName);
				stream.SetLength((long)((ulong)(this.\u0011 + this.\u0010)));
				int num = this.\u0082\u0093\u0002(stream, index);
				this.\u0016.RemoveAt(index);
				\u0082\u0083\u0002 u0082_u0083_u = this.Entries;
				for (int i = index; i < u0082_u0083_u.Count; i++)
				{
					u0082_u0083_u[i].\u001A -= (uint)num;
				}
				this.\u001E\u0093\u0002(stream);
			}
			finally
			{
				this.\u001D\u0093\u0002(stream);
			}
		}

		// Token: 0x06000757 RID: 1879 RVA: 0x00038430 File Offset: 0x00034C30
		internal void Remove(int[] indices)
		{
			int[] array = (int[])indices.Clone();
			Array.Sort<int>(array);
			Stream stream = null;
			try
			{
				stream = this.\u001C\u0093\u0002(this.FileName);
				stream.SetLength((long)((ulong)(this.\u0011 + this.\u0010)));
				int num = -1;
				\u0082\u0083\u0002 u0082_u0083_u = this.Entries;
				for (int i = array.Length - 1; i >= 0; i--)
				{
					int num2 = array[i];
					if (num2 >= 0 && num2 < u0082_u0083_u.Count && num2 != num)
					{
						num = num2;
						int num3 = this.\u0082\u0093\u0002(stream, num2);
						this.\u0016.RemoveAt(num2);
						for (int j = num2; j < u0082_u0083_u.Count; j++)
						{
							u0082_u0083_u[j].\u001A -= (uint)num3;
						}
					}
				}
				this.\u001E\u0093\u0002(stream);
			}
			finally
			{
				this.\u001D\u0093\u0002(stream);
			}
		}

		// Token: 0x06000758 RID: 1880 RVA: 0x00038514 File Offset: 0x00034D14
		internal void \u0003\u0088(int index, string dstFileName)
		{
			string directoryName = Path.GetDirectoryName(dstFileName);
			if (directoryName.Length > 0 && !Directory.Exists(directoryName))
			{
				string message = \u0088\u0004\u0002.\u0086\u0005\u0002("Invalid destination folder: ") + directoryName;
				throw new DirectoryNotFoundException(message);
			}
			\u0081\u0083\u0002 u0081_u0083_u = this.Entries[index];
			if ((u0081_u0083_u.\u0019 & 16) != 0)
			{
				return;
			}
			string fileName = Path.GetFileName(dstFileName);
			if (fileName.Length == 0)
			{
				dstFileName = directoryName;
				if (dstFileName.Length > 0)
				{
					dstFileName += Path.DirectorySeparatorChar;
				}
				dstFileName += Path.GetFileName(u0081_u0083_u.FileName);
			}
			if (File.Exists(dstFileName))
			{
				FileInfo fileInfo = new FileInfo(dstFileName);
				FileAttributes fileAttributes = fileInfo.Attributes;
				bool flag = (fileAttributes & FileAttributes.ReadOnly) != (FileAttributes)0;
				bool flag2 = (fileAttributes & FileAttributes.Hidden) != (FileAttributes)0;
				bool flag3 = (fileAttributes & FileAttributes.System) != (FileAttributes)0;
				if (flag && !this.OverwriteReadOnly)
				{
					string message2 = \u0088\u0004\u0002.\u0086\u0005\u0002("Cannot overwrite read-only file.");
					throw new UnauthorizedAccessException(message2);
				}
				if (flag2 && !this.OverwriteHidden)
				{
					string message3 = \u0088\u0004\u0002.\u0086\u0005\u0002("Cannot overwrite hidden file.");
					throw new UnauthorizedAccessException(message3);
				}
				if (flag3 && !this.OverwriteSystem)
				{
					string message4 = \u0088\u0004\u0002.\u0086\u0005\u0002("Cannot overwrite system file.");
					throw new UnauthorizedAccessException(message4);
				}
				if (flag)
				{
					fileAttributes &= ~FileAttributes.ReadOnly;
				}
				if (flag2)
				{
					fileAttributes &= ~FileAttributes.Hidden;
				}
				if (flag3)
				{
					fileAttributes &= ~FileAttributes.System;
				}
				if (fileInfo.Attributes != fileAttributes)
				{
					try
					{
						fileInfo.Attributes = fileAttributes;
					}
					catch
					{
					}
				}
			}
			Stream stream = null;
			Stream stream2 = null;
			try
			{
				stream = new FileStream(dstFileName, FileMode.Create, FileAccess.Write);
				stream2 = this.\u0095\u0092\u0002(u0081_u0083_u);
				if (!this.\u001F\u0093\u0002(stream, stream2, (uint)u0081_u0083_u.SizeUncompressed, dstFileName))
				{
					stream.Close();
					File.Delete(dstFileName);
				}
			}
			finally
			{
				if (stream2 != null)
				{
					stream2.Close();
				}
				if (stream != null)
				{
					stream.Close();
				}
			}
			if (File.Exists(dstFileName))
			{
				FileInfo fileInfo2 = new FileInfo(dstFileName);
				if (u0081_u0083_u.Date != DateTime.MinValue)
				{
					try
					{
						fileInfo2.LastWriteTime = u0081_u0083_u.Date;
					}
					catch
					{
					}
				}
				if (fileInfo2.Attributes != u0081_u0083_u.Attributes)
				{
					try
					{
						fileInfo2.Attributes = u0081_u0083_u.Attributes;
					}
					catch
					{
					}
				}
			}
		}

		// Token: 0x06000759 RID: 1881 RVA: 0x00038764 File Offset: 0x00034F64
		internal void \u001A\u0093\u0002(string entryName, string comment)
		{
			if (comment == null)
			{
				comment = string.Empty;
			}
			Stream stream = null;
			try
			{
				stream = this.\u001C\u0093\u0002(this.FileName);
				\u0081\u0083\u0002 u0081_u0083_u = this.Entries[entryName];
				if (u0081_u0083_u == null)
				{
					string text = \u0088\u0004\u0002.\u0086\u0005\u0002("Cannot find entry '{0}'.");
					text = string.Format(text, entryName);
					throw new IndexOutOfRangeException(text);
				}
				u0081_u0083_u.\u001D = comment;
				u0081_u0083_u.\u0016 = (short)comment.Length;
				stream.SetLength((long)((ulong)(this.\u0011 + this.\u0010)));
				this.\u001E\u0093\u0002(stream);
			}
			finally
			{
				this.\u001D\u0093\u0002(stream);
			}
		}

		// Token: 0x0600075A RID: 1882 RVA: 0x00038800 File Offset: 0x00035000
		internal Stream \u0003\u0093\u0002(string entryName, bool memory)
		{
			return this.\u0003\u0093\u0002(null, entryName, memory);
		}

		// Token: 0x0600075B RID: 1883 RVA: 0x0003880C File Offset: 0x0003500C
		internal Stream \u0003\u0093\u0002(string fileName, string entryName, bool memory)
		{
			return new \u008A\u0083\u0002(this, fileName, entryName, memory);
		}

		// Token: 0x0600075C RID: 1884 RVA: 0x00038818 File Offset: 0x00035018
		internal static bool \u001B\u0093\u0002(byte[] buf, byte[] find, int offset)
		{
			for (int i = 0; i < find.Length; i++)
			{
				if (buf[offset + i] != find[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600075D RID: 1885 RVA: 0x00038840 File Offset: 0x00035040
		internal Stream \u001C\u0093\u0002(string fileName)
		{
			return this.\u001C\u0093\u0002(fileName, false, true);
		}

		// Token: 0x0600075E RID: 1886 RVA: 0x0003884C File Offset: 0x0003504C
		internal Stream \u001C\u0093\u0002(string fileName, bool readOnly, bool readEntries)
		{
			if (this.\u001D != null)
			{
				return this.\u001D;
			}
			Stream stream = null;
			if (!readOnly)
			{
				try
				{
					stream = new FileStream(fileName, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
				}
				catch
				{
				}
			}
			if (stream == null)
			{
				try
				{
					stream = new FileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.Read);
				}
				catch
				{
					stream = new FileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
				}
			}
			this.\u001C\u0093\u0002(stream, readEntries);
			this.\u0013 = fileName;
			return stream;
		}

		// Token: 0x0600075F RID: 1887 RVA: 0x000388C8 File Offset: 0x000350C8
		internal Stream \u001C\u0093\u0002(Stream fs, bool readEntries)
		{
			long num = \u0083\u0083\u0002.\u0083\u0093\u0002(fs);
			fs.Seek(num, SeekOrigin.Begin);
			BinaryReader binaryReader = new BinaryReader(fs);
			byte[] array = binaryReader.ReadBytes(\u0083\u0083\u0002.\u0005.Length);
			if (array.Length != \u0083\u0083\u0002.\u0005.Length || !\u0083\u0083\u0002.\u001B\u0093\u0002(array, \u0083\u0083\u0002.\u0005, 0))
			{
				string msg = \u0088\u0004\u0002.\u0086\u0005\u0002("This is not a Zip file (wrong signature).");
				throw new \u0086\u0083\u0002(msg, this.FileName);
			}
			this.\u0006 = binaryReader.ReadUInt16();
			this.\u0007 = binaryReader.ReadUInt16();
			this.\u0008 = binaryReader.ReadUInt16();
			this.\u000E = binaryReader.ReadUInt16();
			this.\u000F = binaryReader.ReadUInt32();
			this.\u0010 = binaryReader.ReadUInt32();
			this.\u0012 = binaryReader.ReadInt16();
			Encoding encoding = \u0084\u0083\u0002.Encoding;
			this.\u0014 = string.Empty;
			if (this.\u0012 > 0)
			{
				byte[] array2 = binaryReader.ReadBytes((int)this.\u0012);
				if (array2.Length != (int)this.\u0012)
				{
					string msg2 = \u0088\u0004\u0002.\u0086\u0005\u0002("Zip file is corrupted (wrong comment size).");
					throw new \u0086\u0083\u0002(msg2, this.FileName);
				}
				this.\u0014 = encoding.GetString(array2, 0, array2.Length);
			}
			if (this.\u0006 != 0 || this.\u0007 != 0 || this.\u0008 != this.\u000E)
			{
				string message = \u0088\u0004\u0002.\u0086\u0005\u0002("Disk spanning not supported.");
				throw new NotSupportedException(message);
			}
			if ((ulong)this.\u000F < (ulong)((long)(this.\u000E * 46)))
			{
				string msg3 = \u0088\u0004\u0002.\u0086\u0005\u0002("Zip file is corrupted (wrong header size).");
				throw new \u0086\u0083\u0002(msg3, this.FileName);
			}
			this.\u0011 = (uint)(num - (long)((ulong)this.\u000F) - (long)((ulong)this.\u0010));
			if (this.\u0011 != 0U)
			{
				string msg4 = \u0088\u0004\u0002.\u0086\u0005\u0002("Zip file format unrecognized (bytesBeforeZip != 0).");
				throw new \u0086\u0083\u0002(msg4, this.FileName);
			}
			if (readEntries)
			{
				this.\u007F\u0093\u0002(fs);
			}
			return fs;
		}

		// Token: 0x06000760 RID: 1888 RVA: 0x00038A88 File Offset: 0x00035288
		internal void \u001D\u0093\u0002(Stream s)
		{
			if (this.\u001D == null)
			{
				s.Close();
			}
		}

		// Token: 0x06000761 RID: 1889 RVA: 0x00038A98 File Offset: 0x00035298
		internal void \u001E\u0093\u0002(Stream fs)
		{
			this.\u0080\u0093\u0002(fs);
			this.\u0081\u0093\u0002(fs);
		}

		// Token: 0x06000762 RID: 1890 RVA: 0x00038AA8 File Offset: 0x000352A8
		internal bool \u001F\u0093\u0002(Stream dstStream, Stream srcStream, uint len, string streamName)
		{
			while (len > 0U)
			{
				int count = (int)Math.Min((long)this.\u001C.Length, (long)((ulong)len));
				int num = srcStream.Read(this.\u001C, 0, count);
				if (num == 0)
				{
					break;
				}
				dstStream.Write(this.\u001C, 0, num);
				len -= (uint)num;
			}
			dstStream.Flush();
			return true;
		}

		// Token: 0x06000763 RID: 1891 RVA: 0x00038AFC File Offset: 0x000352FC
		internal static void \u001F\u0093\u0002(Stream dstStream, Stream srcStream, uint len)
		{
			byte[] array = new byte[32768];
			while (len > 0U)
			{
				int count = (int)Math.Min((long)array.Length, (long)((ulong)len));
				int num = srcStream.Read(array, 0, count);
				if (num == 0)
				{
					break;
				}
				dstStream.Write(array, 0, num);
				len -= (uint)num;
			}
			dstStream.Flush();
		}

		// Token: 0x06000764 RID: 1892 RVA: 0x00038B48 File Offset: 0x00035348
		internal Stream \u0095\u0092\u0002(\u0081\u0083\u0002 ze)
		{
			\u0087\u0083\u0002 u0087_u0083_u = null;
			Stream stream = null;
			try
			{
				stream = this.\u001C\u0093\u0002(this.FileName, true, false);
				ze.\u0096\u0092\u0002(stream);
				stream.Position = (long)((ulong)(this.\u0011 + ze.\u001A + 30U) + (ulong)((long)ze.\u0014) + (ulong)((long)ze.\u0015));
				if (ze.IsEncrypted)
				{
					if (this.\u0015 == null || this.\u0015.Length == 0)
					{
						string msg = \u0088\u0004\u0002.\u0086\u0005\u0002("Password not set: can't decrypt data.");
						throw new \u0086\u0083\u0002(msg);
					}
					\u007F\u0083\u0002 u007F_u0083_u = new \u007F\u0083\u0002(ze, stream);
					if (!u007F_u0083_u.\u0080\u0092\u0002())
					{
						string msg2 = \u0088\u0004\u0002.\u0086\u0005\u0002("Invalid password: can't decrypt data.");
						throw new \u0086\u0083\u0002(msg2);
					}
					int sizeCompressed = ze.SizeCompressed - 12;
					u0087_u0083_u = new \u0087\u0083\u0002(u007F_u0083_u, true, sizeCompressed, (int)ze.\u000E);
				}
				else
				{
					u0087_u0083_u = new \u0087\u0083\u0002(stream, true, ze.SizeCompressed, (int)ze.\u000E);
				}
			}
			catch (Exception innerException)
			{
				this.\u001D\u0093\u0002(stream);
				if (u0087_u0083_u != null)
				{
					u0087_u0083_u.Close();
				}
				string msg3 = \u0088\u0004\u0002.\u0086\u0005\u0002("Error extracting entry from Zip file.");
				throw new \u0086\u0083\u0002(msg3, ze.FileName, innerException);
			}
			if (u0087_u0083_u != null && this.\u001D == null)
			{
				u0087_u0083_u.OwnsBaseStream = true;
			}
			return u0087_u0083_u;
		}

		// Token: 0x06000765 RID: 1893 RVA: 0x00038C70 File Offset: 0x00035470
		internal bool \u0094\u0092\u0002(\u0081\u0083\u0002 ze)
		{
			if (!ze.IsEncrypted)
			{
				return true;
			}
			bool result = true;
			\u0087\u0083\u0002 u0087_u0083_u = null;
			Stream stream = null;
			try
			{
				stream = this.\u001C\u0093\u0002(this.FileName, true, false);
				ze.\u0096\u0092\u0002(stream);
				stream.Position = (long)((ulong)(this.\u0011 + ze.\u001A + 30U) + (ulong)((long)ze.\u0014) + (ulong)((long)ze.\u0015));
				\u007F\u0083\u0002 u007F_u0083_u = new \u007F\u0083\u0002(ze, stream);
				result = u007F_u0083_u.\u0080\u0092\u0002();
			}
			finally
			{
				this.\u001D\u0093\u0002(stream);
				if (u0087_u0083_u != null)
				{
					u0087_u0083_u.Close();
				}
			}
			return result;
		}

		// Token: 0x06000766 RID: 1894 RVA: 0x00038D00 File Offset: 0x00035500
		private void \u007F\u0093\u0002(Stream fs)
		{
			this.\u0016.Clear();
			fs.Seek((long)((ulong)(this.\u0010 + this.\u0011)), SeekOrigin.Begin);
			for (int i = 0; i < (int)this.\u000E; i++)
			{
				\u0081\u0083\u0002 u0081_u0083_u = new \u0081\u0083\u0002(this);
				if (!u0081_u0083_u.\u0097\u0092\u0002(fs))
				{
					string msg = \u0088\u0004\u0002.\u0086\u0005\u0002("Zip file is corrupted (wrong entry headers).");
					throw new \u0086\u0083\u0002(msg, this.FileName);
				}
				this.\u0016.Add(u0081_u0083_u);
			}
		}

		// Token: 0x06000767 RID: 1895 RVA: 0x00038D74 File Offset: 0x00035574
		private void \u0080\u0093\u0002(Stream fs)
		{
			\u0082\u0083\u0002 u0082_u0083_u = this.Entries;
			this.\u000E = (ushort)u0082_u0083_u.Count;
			this.\u0008 = this.\u000E;
			this.\u0010 = (uint)(fs.Position - (long)((ulong)this.\u0011));
			this.\u000F = 0U;
			if (this.\u000E == 0)
			{
				return;
			}
			for (int i = 0; i < u0082_u0083_u.Count; i++)
			{
				this.\u000F += (uint)u0082_u0083_u[i].\u0098\u0092\u0002(fs);
			}
		}

		// Token: 0x06000768 RID: 1896 RVA: 0x00038DF4 File Offset: 0x000355F4
		private void \u0081\u0093\u0002(Stream fs)
		{
			Encoding encoding = \u0084\u0083\u0002.Encoding;
			byte[] bytes = encoding.GetBytes(this.\u0014);
			BinaryWriter binaryWriter = new BinaryWriter(fs);
			binaryWriter.Write(\u0083\u0083\u0002.\u0005);
			binaryWriter.Write(this.\u0006);
			binaryWriter.Write(this.\u0007);
			binaryWriter.Write(this.\u0008);
			binaryWriter.Write(this.\u000E);
			binaryWriter.Write(this.\u000F);
			binaryWriter.Write(this.\u0010);
			binaryWriter.Write((short)bytes.Length);
			binaryWriter.Write(bytes);
		}

		// Token: 0x06000769 RID: 1897 RVA: 0x00038E80 File Offset: 0x00035680
		private int \u0082\u0093\u0002(Stream fs, int index)
		{
			\u0082\u0083\u0002 u0082_u0083_u = this.Entries;
			if (index == u0082_u0083_u.Count - 1)
			{
				long length = (long)((ulong)(u0082_u0083_u[index].\u001A + this.\u0011));
				fs.SetLength(length);
				return 0;
			}
			long num = (long)((ulong)(u0082_u0083_u[index].\u001A + this.\u0011));
			long num2 = (long)((ulong)(u0082_u0083_u[index + 1].\u001A + this.\u0011));
			long num3 = fs.Length - num2;
			long num4 = num3;
			long num5 = 0L;
			byte[] u001C = this.\u001C;
			if (num3 > (long)u001C.Length)
			{
				num3 = (long)u001C.Length;
			}
			int num6;
			do
			{
				fs.Seek(num2 + num5, SeekOrigin.Begin);
				num6 = fs.Read(u001C, 0, (int)num3);
				if (num6 > 0)
				{
					fs.Seek(num + num5, SeekOrigin.Begin);
					fs.Write(u001C, 0, num6);
				}
				num5 += (long)num6;
			}
			while ((long)num6 == num3);
			if (num4 != num5)
			{
				string message = \u0088\u0004\u0002.\u0086\u0005\u0002("Error writing data to Zip file (file may be corrupted).");
				throw new IOException(message);
			}
			uint num7 = (uint)(num2 - num);
			fs.SetLength(fs.Length - (long)((ulong)num7));
			return (int)num7;
		}

		// Token: 0x0600076A RID: 1898 RVA: 0x00038F90 File Offset: 0x00035790
		private static long \u0083\u0093\u0002(Stream fs)
		{
			long num = 65557L;
			long length = fs.Length;
			if (num > length)
			{
				num = length;
			}
			long num2 = 0L;
			long num3 = 0L;
			byte[] array = new byte[32768];
			while (num2 < num)
			{
				num2 = num3 + 32768L;
				if (num2 > num)
				{
					num2 = num;
				}
				int num4 = (int)(num2 - num3);
				fs.Seek(-num2, SeekOrigin.End);
				int num5 = fs.Read(array, 0, num4);
				if (num5 != num4)
				{
					string message = \u0088\u0004\u0002.\u0086\u0005\u0002("Error reading data from Zip file (file may be corrupted).");
					throw new IOException(message);
				}
				for (int i = num4 - 4; i >= 0; i--)
				{
					if (\u0083\u0083\u0002.\u001B\u0093\u0002(array, \u0083\u0083\u0002.\u0005, i))
					{
						return length - (num2 - (long)i);
					}
				}
				num3 += (long)(num4 - 3);
			}
			string msg = \u0088\u0004\u0002.\u0086\u0005\u0002("Central dir not found.");
			throw new \u0086\u0083\u0002(msg);
		}

		// Token: 0x0400066D RID: 1645
		internal const int \u0001 = 32768;

		// Token: 0x0400066E RID: 1646
		internal const int \u0002 = 22;

		// Token: 0x0400066F RID: 1647
		internal const int \u0003 = 20;

		// Token: 0x04000670 RID: 1648
		internal const char \u0004 = '/';

		// Token: 0x04000671 RID: 1649
		internal static byte[] \u0005 = new byte[]
		{
			80,
			75,
			5,
			6
		};

		// Token: 0x04000672 RID: 1650
		internal ushort \u0006;

		// Token: 0x04000673 RID: 1651
		internal ushort \u0007;

		// Token: 0x04000674 RID: 1652
		internal ushort \u0008;

		// Token: 0x04000675 RID: 1653
		internal ushort \u000E;

		// Token: 0x04000676 RID: 1654
		internal uint \u000F;

		// Token: 0x04000677 RID: 1655
		internal uint \u0010;

		// Token: 0x04000678 RID: 1656
		internal uint \u0011;

		// Token: 0x04000679 RID: 1657
		internal short \u0012;

		// Token: 0x0400067A RID: 1658
		internal string \u0013;

		// Token: 0x0400067B RID: 1659
		internal string \u0014;

		// Token: 0x0400067C RID: 1660
		internal string \u0015;

		// Token: 0x0400067D RID: 1661
		internal ArrayList \u0016;

		// Token: 0x0400067E RID: 1662
		internal bool \u0017;

		// Token: 0x0400067F RID: 1663
		internal bool \u0018;

		// Token: 0x04000680 RID: 1664
		internal bool \u0019;

		// Token: 0x04000681 RID: 1665
		internal \u0088\u0083\u0002 \u001A;

		// Token: 0x04000682 RID: 1666
		internal \u0082\u0083\u0002 \u001B;

		// Token: 0x04000683 RID: 1667
		internal byte[] \u001C = new byte[32768];

		// Token: 0x04000684 RID: 1668
		internal Stream \u001D;

		// Token: 0x04000685 RID: 1669
		internal int \u001E;

		// Token: 0x04000686 RID: 1670
		internal string \u001F;
	}
}
