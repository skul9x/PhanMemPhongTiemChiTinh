using System;
using System.ComponentModel;
using System.IO;
using System.Security;

namespace Microsoft.VisualBasic.CompilerServices
{
	// Token: 0x020000C5 RID: 197
	[EditorBrowsable(EditorBrowsableState.Never)]
	internal class VB6OutputFile : VB6File
	{
		// Token: 0x06000737 RID: 1847 RVA: 0x00036550 File Offset: 0x00035550
		public VB6OutputFile()
		{
		}

		// Token: 0x06000738 RID: 1848 RVA: 0x00036558 File Offset: 0x00035558
		public VB6OutputFile(string FileName, OpenShare share, bool fAppend) : base(FileName, OpenAccess.Write, share, -1)
		{
			this.m_fAppend = fAppend;
		}

		// Token: 0x06000739 RID: 1849 RVA: 0x0003656C File Offset: 0x0003556C
		internal override void OpenFile()
		{
			try
			{
				if (this.m_fAppend)
				{
					if (File.Exists(this.m_sFullPath))
					{
						this.m_file = new FileStream(this.m_sFullPath, FileMode.Open, (FileAccess)this.m_access, (FileShare)this.m_share);
					}
					else
					{
						this.m_file = new FileStream(this.m_sFullPath, FileMode.Create, (FileAccess)this.m_access, (FileShare)this.m_share);
					}
				}
				else
				{
					this.m_file = new FileStream(this.m_sFullPath, FileMode.Create, (FileAccess)this.m_access, (FileShare)this.m_share);
				}
			}
			catch (FileNotFoundException ex)
			{
				throw ExceptionUtils.VbMakeException(ex, 53);
			}
			catch (SecurityException ex2)
			{
				throw ExceptionUtils.VbMakeException(ex2, 53);
			}
			catch (DirectoryNotFoundException ex3)
			{
				throw ExceptionUtils.VbMakeException(ex3, 76);
			}
			catch (IOException ex4)
			{
				throw ExceptionUtils.VbMakeException(ex4, 75);
			}
			this.m_Encoding = Utils.GetFileIOEncoding();
			this.m_sw = new StreamWriter(this.m_file, this.m_Encoding);
			this.m_sw.AutoFlush = true;
			if (this.m_fAppend)
			{
				long length = this.m_file.Length;
				this.m_file.Position = length;
				this.m_position = length;
			}
		}

		// Token: 0x0600073A RID: 1850 RVA: 0x000366A4 File Offset: 0x000356A4
		internal override void WriteLine(string s)
		{
			checked
			{
				if (s == null)
				{
					this.m_sw.WriteLine();
					this.m_position += 2L;
				}
				else
				{
					if (this.m_bPrint && this.m_lWidth != 0 && this.m_lCurrentColumn >= this.m_lWidth)
					{
						this.m_sw.WriteLine();
						this.m_position += 2L;
					}
					this.m_sw.WriteLine(s);
					this.m_position += unchecked((long)(checked(this.m_Encoding.GetByteCount(s) + 2)));
				}
				this.m_lCurrentColumn = 0;
			}
		}

		// Token: 0x0600073B RID: 1851 RVA: 0x00036738 File Offset: 0x00035738
		internal override void WriteString(string s)
		{
			checked
			{
				if (s != null)
				{
					if (s.Length == 0)
					{
						return;
					}
					if (this.m_bPrint && this.m_lWidth != 0 && (this.m_lCurrentColumn >= this.m_lWidth || (this.m_lCurrentColumn != 0 && this.m_lCurrentColumn + s.Length > this.m_lWidth)))
					{
						this.m_sw.WriteLine();
						this.m_position += 2L;
						this.m_lCurrentColumn = 0;
					}
					this.m_sw.Write(s);
					int byteCount = this.m_Encoding.GetByteCount(s);
					this.m_position += unchecked((long)byteCount);
					this.m_lCurrentColumn += s.Length;
				}
			}
		}

		// Token: 0x0600073C RID: 1852 RVA: 0x000367F0 File Offset: 0x000357F0
		internal override bool CanWrite()
		{
			return true;
		}

		// Token: 0x0600073D RID: 1853 RVA: 0x00036800 File Offset: 0x00035800
		public override OpenMode GetMode()
		{
			OpenMode result;
			if (this.m_fAppend)
			{
				result = OpenMode.Append;
			}
			else
			{
				result = OpenMode.Output;
			}
			return result;
		}

		// Token: 0x0600073E RID: 1854 RVA: 0x0003681C File Offset: 0x0003581C
		internal override bool EOF()
		{
			return true;
		}

		// Token: 0x0600073F RID: 1855 RVA: 0x0003682C File Offset: 0x0003582C
		internal override long LOC()
		{
			return checked(this.m_position + 127L) / 128L;
		}
	}
}
