using System;
using System.IO;
using System.Runtime.Remoting;
using System.Text;

namespace Castle.Core.Resource
{
	// Token: 0x02000052 RID: 82
	public abstract class AbstractStreamResource : AbstractResource
	{
		// Token: 0x0600020A RID: 522 RVA: 0x0000430C File Offset: 0x0000330C
		public AbstractStreamResource()
		{
		}

		// Token: 0x0600020B RID: 523 RVA: 0x00004314 File Offset: 0x00003314
		~AbstractStreamResource()
		{
			this.Dispose(false);
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x0600020C RID: 524
		protected abstract Stream Stream { get; }

		// Token: 0x0600020D RID: 525 RVA: 0x00004344 File Offset: 0x00003344
		public override TextReader GetStreamReader()
		{
			return new StreamReader(new AbstractStreamResource.StreamHideCloseDelegate(this.Stream));
		}

		// Token: 0x0600020E RID: 526 RVA: 0x00004356 File Offset: 0x00003356
		public override TextReader GetStreamReader(Encoding encoding)
		{
			return new StreamReader(new AbstractStreamResource.StreamHideCloseDelegate(this.Stream), encoding);
		}

		// Token: 0x0600020F RID: 527 RVA: 0x00004369 File Offset: 0x00003369
		public override void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x06000210 RID: 528 RVA: 0x00004372 File Offset: 0x00003372
		protected void Dispose(bool disposing)
		{
			if (disposing)
			{
				GC.SuppressFinalize(this);
			}
			if (this.Stream != null)
			{
				this.Stream.Close();
			}
		}

		// Token: 0x02000053 RID: 83
		public class StreamHideCloseDelegate : Stream, IDisposable
		{
			// Token: 0x06000211 RID: 529 RVA: 0x00004390 File Offset: 0x00003390
			public StreamHideCloseDelegate(Stream inner)
			{
				this.inner = inner;
			}

			// Token: 0x17000085 RID: 133
			// (get) Token: 0x06000212 RID: 530 RVA: 0x0000439F File Offset: 0x0000339F
			public override bool CanRead
			{
				get
				{
					return this.inner.CanRead;
				}
			}

			// Token: 0x17000086 RID: 134
			// (get) Token: 0x06000213 RID: 531 RVA: 0x000043AC File Offset: 0x000033AC
			public override bool CanSeek
			{
				get
				{
					return this.inner.CanSeek;
				}
			}

			// Token: 0x17000087 RID: 135
			// (get) Token: 0x06000214 RID: 532 RVA: 0x000043B9 File Offset: 0x000033B9
			public override bool CanWrite
			{
				get
				{
					return this.inner.CanWrite;
				}
			}

			// Token: 0x17000088 RID: 136
			// (get) Token: 0x06000215 RID: 533 RVA: 0x000043C6 File Offset: 0x000033C6
			public override long Length
			{
				get
				{
					return this.inner.Length;
				}
			}

			// Token: 0x17000089 RID: 137
			// (get) Token: 0x06000216 RID: 534 RVA: 0x000043D3 File Offset: 0x000033D3
			// (set) Token: 0x06000217 RID: 535 RVA: 0x000043E0 File Offset: 0x000033E0
			public override long Position
			{
				get
				{
					return this.inner.Position;
				}
				set
				{
					this.inner.Position = value;
				}
			}

			// Token: 0x06000218 RID: 536 RVA: 0x000043EE File Offset: 0x000033EE
			public override void Flush()
			{
				this.inner.Flush();
			}

			// Token: 0x06000219 RID: 537 RVA: 0x000043FB File Offset: 0x000033FB
			public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
			{
				return this.inner.BeginRead(buffer, offset, count, callback, state);
			}

			// Token: 0x0600021A RID: 538 RVA: 0x0000440F File Offset: 0x0000340F
			public override int EndRead(IAsyncResult asyncResult)
			{
				return this.inner.EndRead(asyncResult);
			}

			// Token: 0x0600021B RID: 539 RVA: 0x0000441D File Offset: 0x0000341D
			public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
			{
				return this.inner.BeginWrite(buffer, offset, count, callback, state);
			}

			// Token: 0x0600021C RID: 540 RVA: 0x00004431 File Offset: 0x00003431
			public override void EndWrite(IAsyncResult asyncResult)
			{
				this.inner.EndWrite(asyncResult);
			}

			// Token: 0x0600021D RID: 541 RVA: 0x0000443F File Offset: 0x0000343F
			public override long Seek(long offset, SeekOrigin origin)
			{
				return this.inner.Seek(offset, origin);
			}

			// Token: 0x0600021E RID: 542 RVA: 0x0000444E File Offset: 0x0000344E
			public override void SetLength(long value)
			{
				this.inner.SetLength(value);
			}

			// Token: 0x0600021F RID: 543 RVA: 0x0000445C File Offset: 0x0000345C
			public override int Read(byte[] buffer, int offset, int count)
			{
				return this.inner.Read(buffer, offset, count);
			}

			// Token: 0x06000220 RID: 544 RVA: 0x0000446C File Offset: 0x0000346C
			public override int ReadByte()
			{
				return this.inner.ReadByte();
			}

			// Token: 0x06000221 RID: 545 RVA: 0x00004479 File Offset: 0x00003479
			public override void Write(byte[] buffer, int offset, int count)
			{
				this.inner.Write(buffer, offset, count);
			}

			// Token: 0x06000222 RID: 546 RVA: 0x00004489 File Offset: 0x00003489
			public override void WriteByte(byte value)
			{
				this.inner.WriteByte(value);
			}

			// Token: 0x06000223 RID: 547 RVA: 0x00004497 File Offset: 0x00003497
			public override object InitializeLifetimeService()
			{
				return this.inner.InitializeLifetimeService();
			}

			// Token: 0x06000224 RID: 548 RVA: 0x000044A4 File Offset: 0x000034A4
			public override ObjRef CreateObjRef(Type requestedType)
			{
				return this.inner.CreateObjRef(requestedType);
			}

			// Token: 0x06000225 RID: 549 RVA: 0x000044B2 File Offset: 0x000034B2
			public override void Close()
			{
			}

			// Token: 0x04000073 RID: 115
			private readonly Stream inner;
		}
	}
}
