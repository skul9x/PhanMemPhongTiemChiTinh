using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

namespace \u009C\u008E\u0004
{
	// Token: 0x0200003A RID: 58
	internal class \u0086\u008F\u0004 : \u0084\u008F\u0004
	{
		// Token: 0x0600029A RID: 666 RVA: 0x000126F8 File Offset: 0x0000EEF8
		internal \u0086\u008F\u0004(Stream stream)
		{
			this.\u0001 = stream;
		}

		// Token: 0x0600029B RID: 667 RVA: 0x00012708 File Offset: 0x0000EF08
		void \u0084\u008F\u0004.\u0090\u009A\u0004(long ulOffset, IntPtr pv, int cb, out int pcbRead)
		{
			this.\u0001.Position = ulOffset;
			byte[] array = new byte[cb];
			pcbRead = this.\u0001.Read(array, 0, cb);
			Marshal.Copy(array, 0, pv, pcbRead);
		}

		// Token: 0x0600029C RID: 668 RVA: 0x00012744 File Offset: 0x0000EF44
		void \u0084\u008F\u0004.\u0091\u009A\u0004(long ulOffset, IntPtr pv, int cb, out int pcbWritten)
		{
			this.\u0001.Position = ulOffset;
			byte[] array = new byte[cb];
			Marshal.Copy(pv, array, 0, cb);
			this.\u0001.Write(array, 0, cb);
			pcbWritten = cb;
		}

		// Token: 0x0600029D RID: 669 RVA: 0x00012780 File Offset: 0x0000EF80
		void \u0084\u008F\u0004.\u0092\u009A\u0004()
		{
			this.\u0001.Flush();
		}

		// Token: 0x0600029E RID: 670 RVA: 0x00012790 File Offset: 0x0000EF90
		void \u0084\u008F\u0004.\u0093\u009A\u0004(long cb)
		{
			this.\u0001.SetLength(cb);
		}

		// Token: 0x0600029F RID: 671 RVA: 0x000127A0 File Offset: 0x0000EFA0
		void \u0084\u008F\u0004.\u0094\u009A\u0004(long libOffset, long cb, int dwLockType)
		{
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x000127A4 File Offset: 0x0000EFA4
		void \u0084\u008F\u0004.\u0095\u009A\u0004(long libOffset, long cb, int dwLockType)
		{
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x000127A8 File Offset: 0x0000EFA8
		void \u0084\u008F\u0004.\u0096\u009A\u0004(out System.Runtime.InteropServices.ComTypes.STATSTG statstg, int grfStatFlag)
		{
			statstg = default(System.Runtime.InteropServices.ComTypes.STATSTG);
			statstg.cbSize = (long)Marshal.SizeOf(statstg);
		}

		// Token: 0x040002D0 RID: 720
		private Stream \u0001;
	}
}
