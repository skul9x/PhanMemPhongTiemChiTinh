using System;
using System.Threading;

namespace log4net.Util
{
	// Token: 0x02000007 RID: 7
	public sealed class ReaderWriterLock
	{
		// Token: 0x06000013 RID: 19 RVA: 0x00002335 File Offset: 0x00001335
		public ReaderWriterLock()
		{
			this.m_lock = new ReaderWriterLock();
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002348 File Offset: 0x00001348
		public void AcquireReaderLock()
		{
			this.m_lock.AcquireReaderLock(-1);
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002356 File Offset: 0x00001356
		public void ReleaseReaderLock()
		{
			this.m_lock.ReleaseReaderLock();
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002363 File Offset: 0x00001363
		public void AcquireWriterLock()
		{
			this.m_lock.AcquireWriterLock(-1);
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002371 File Offset: 0x00001371
		public void ReleaseWriterLock()
		{
			this.m_lock.ReleaseWriterLock();
		}

		// Token: 0x04000008 RID: 8
		private ReaderWriterLock m_lock;
	}
}
