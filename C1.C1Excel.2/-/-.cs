using System;
using System.IO;

namespace \u0080\u0083\u0002
{
	// Token: 0x020000BA RID: 186
	internal class \u008A\u0083\u0002 : \u0089\u0083\u0002
	{
		// Token: 0x060007AE RID: 1966 RVA: 0x00039BC0 File Offset: 0x000363C0
		internal \u008A\u0083\u0002(\u0083\u0083\u0002 zipFile, string fileName, string entryName, bool memory)
		{
			Stream baseStream;
			if (memory)
			{
				this.\u0003 = null;
				baseStream = new MemoryStream();
			}
			else
			{
				this.\u0003 = zipFile.\u001F;
				if (this.\u0003 == null || this.\u0003.Length == 0)
				{
					this.\u0003 = Path.GetTempFileName();
				}
				baseStream = new FileStream(this.\u0003, FileMode.Create, FileAccess.ReadWrite, FileShare.None);
			}
			this.\u0001 = zipFile;
			this.\u0002 = entryName;
			this.\u0004 = fileName;
			this.\u0005 = false;
			base.\u008B\u0093\u0002(baseStream, zipFile.CompressionLevel, false, true);
			base.OwnsBaseStream = false;
		}

		// Token: 0x060007AF RID: 1967 RVA: 0x00039C54 File Offset: 0x00036454
		public void \u0090\u0093\u0002()
		{
			this.\u0005 = true;
		}

		// Token: 0x060007B0 RID: 1968 RVA: 0x00039C60 File Offset: 0x00036460
		public override void Close()
		{
			base.Close();
			try
			{
				if (!this.\u0005)
				{
					base.BaseStream.Position = 0L;
					this.\u0091\u0093\u0002();
				}
			}
			finally
			{
				base.BaseStream.Close();
				Stream stream = base.BaseStream as FileStream;
				if (stream != null)
				{
					File.Delete(this.\u0003);
				}
			}
		}

		// Token: 0x060007B1 RID: 1969 RVA: 0x00039CC8 File Offset: 0x000364C8
		private void \u0091\u0093\u0002()
		{
			\u0081\u0083\u0002 u0081_u0083_u = new \u0081\u0083\u0002(this.\u0001);
			u0081_u0083_u.\u009A\u0092\u0002(this.\u0004, this.\u0002);
			int num = this.\u0001.Entries.IndexOf(u0081_u0083_u.FileName);
			if (num >= 0)
			{
				this.\u0001.Remove(num);
			}
			if (this.\u0001.Entries.Count >= 65535)
			{
				string msg = \u0088\u0004\u0002.\u0086\u0005\u0002("Zip files cannot contain more than 65,535 entries.");
				throw new \u0086\u0083\u0002(msg, this.\u0001.FileName);
			}
			Stream stream = null;
			try
			{
				stream = this.\u0001.\u001C\u0093\u0002(this.\u0001.FileName);
				this.\u0001.\u0016.Add(u0081_u0083_u);
				u0081_u0083_u.\u001A = this.\u0001.\u0011 + this.\u0001.\u0010;
				stream.SetLength((long)((ulong)u0081_u0083_u.\u001A));
				stream.Position = (long)((ulong)u0081_u0083_u.\u001A);
				u0081_u0083_u.\u0099\u0092\u0002(stream);
				Stream stream2 = base.BaseStream;
				stream2.Position = 0L;
				if (u0081_u0083_u.IsEncrypted)
				{
					\u007F\u0083\u0002 u007F_u0083_u = new \u007F\u0083\u0002(u0081_u0083_u, stream);
					byte[] array = new byte[12];
					long crc = (long)((long)u0081_u0083_u.\u000F << 16);
					u007F_u0083_u.\u0084\u0092\u0002(crc, array);
					stream.Write(array, 0, array.Length);
					\u0083\u0083\u0002.\u001F\u0093\u0002(u007F_u0083_u, stream2, (uint)stream2.Length);
					u0081_u0083_u.\u0012 = base.SizeCompressed + 12;
				}
				else
				{
					\u0083\u0083\u0002.\u001F\u0093\u0002(stream, stream2, (uint)stream2.Length);
					u0081_u0083_u.\u0012 = base.SizeCompressed;
				}
				u0081_u0083_u.\u0013 = base.SizeUncompressed;
				u0081_u0083_u.\u0011 = base.Checksum;
				stream.Position = (long)((ulong)u0081_u0083_u.\u001A);
				u0081_u0083_u.\u0099\u0092\u0002(stream);
				stream.Position = stream.Length;
				this.\u0001.\u0010 = (uint)stream.Position;
				this.\u0001.\u001E\u0093\u0002(stream);
			}
			finally
			{
				this.\u0001.\u001D\u0093\u0002(stream);
			}
		}

		// Token: 0x0400069E RID: 1694
		private \u0083\u0083\u0002 \u0001;

		// Token: 0x0400069F RID: 1695
		private string \u0002;

		// Token: 0x040006A0 RID: 1696
		private string \u0003;

		// Token: 0x040006A1 RID: 1697
		private string \u0004;

		// Token: 0x040006A2 RID: 1698
		private bool \u0005;
	}
}
