using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using \u0017\u0004\u0002;

namespace \u009C\u008E\u0004
{
	// Token: 0x02000038 RID: 56
	internal class \u0083\u008F\u0004 : Stream, IDisposable
	{
		// Token: 0x06000284 RID: 644 RVA: 0x00012564 File Offset: 0x0000ED64
		internal \u0083\u008F\u0004(IStream stream)
		{
			this.\u0004 = stream;
		}

		// Token: 0x06000285 RID: 645 RVA: 0x00012574 File Offset: 0x0000ED74
		public new void Dispose()
		{
			base.Dispose();
			Marshal.FinalReleaseComObject(this.\u0004);
			this.\u0004 = null;
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000286 RID: 646 RVA: 0x00012590 File Offset: 0x0000ED90
		public override bool CanRead
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000287 RID: 647 RVA: 0x00012594 File Offset: 0x0000ED94
		public override bool CanWrite
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x06000288 RID: 648 RVA: 0x00012598 File Offset: 0x0000ED98
		public override bool CanSeek
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000289 RID: 649 RVA: 0x0001259C File Offset: 0x0000ED9C
		public override void Flush()
		{
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x0600028A RID: 650 RVA: 0x000125A0 File Offset: 0x0000EDA0
		public override long Length
		{
			get
			{
				return -1L;
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x0600028B RID: 651 RVA: 0x000125A4 File Offset: 0x0000EDA4
		// (set) Token: 0x0600028C RID: 652 RVA: 0x000125AC File Offset: 0x0000EDAC
		public override long Position
		{
			get
			{
				return this.\u0005;
			}
			set
			{
				this.\u0005 = value;
				this.\u0004.Seek(this.\u0005, 0, IntPtr.Zero);
			}
		}

		// Token: 0x0600028D RID: 653 RVA: 0x000125CC File Offset: 0x0000EDCC
		public override int Read(byte[] buf, int offset, int count)
		{
			if (offset == 0)
			{
				this.Read(buf, count);
				return count;
			}
			byte[] array = new byte[count];
			this.Read(array, count);
			for (int i = 0; i < count; i++)
			{
				buf[i + offset] = array[i];
			}
			return count;
		}

		// Token: 0x0600028E RID: 654 RVA: 0x0001260C File Offset: 0x0000EE0C
		public override void Write(byte[] buf, int offset, int count)
		{
			if (offset == 0)
			{
				this.Write(buf, count);
				return;
			}
			byte[] array = new byte[count];
			for (int i = 0; i < count; i++)
			{
				array[i] = array[i + offset];
			}
			this.Write(array, count);
		}

		// Token: 0x0600028F RID: 655 RVA: 0x00012648 File Offset: 0x0000EE48
		public override long Seek(long offset, SeekOrigin origin)
		{
			switch (origin)
			{
			case SeekOrigin.Begin:
				this.Position = offset;
				break;
			case SeekOrigin.Current:
				this.Position += offset;
				break;
			case SeekOrigin.End:
				throw new NotSupportedException(\u0019\u0004\u0002.\u0086\u0005\u0002("Cannot seek to end of stream."));
			}
			return this.Position;
		}

		// Token: 0x06000290 RID: 656 RVA: 0x0001269C File Offset: 0x0000EE9C
		public override void SetLength(long value)
		{
			throw new NotSupportedException(\u0019\u0004\u0002.\u0086\u0005\u0002("Cannot set stream length."));
		}

		// Token: 0x06000291 RID: 657 RVA: 0x000126B0 File Offset: 0x0000EEB0
		internal void Read(byte[] buf, int count)
		{
			this.\u0004.Read(buf, count, IntPtr.Zero);
			this.\u0005 += (long)count;
		}

		// Token: 0x06000292 RID: 658 RVA: 0x000126D4 File Offset: 0x0000EED4
		internal void Write(byte[] buf, int count)
		{
			this.\u0004.Write(buf, count, IntPtr.Zero);
			this.\u0005 += (long)count;
		}

		// Token: 0x040002CB RID: 715
		private const int \u0001 = 0;

		// Token: 0x040002CC RID: 716
		private const int \u0002 = 1;

		// Token: 0x040002CD RID: 717
		private const int \u0003 = 2;

		// Token: 0x040002CE RID: 718
		private IStream \u0004;

		// Token: 0x040002CF RID: 719
		private long \u0005;
	}
}
