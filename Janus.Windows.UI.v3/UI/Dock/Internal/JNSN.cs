using System;
using System.Drawing;

namespace Janus.Windows.UI.Dock.Internal
{
	// Token: 0x02000099 RID: 153
	internal class JNSN
	{
		// Token: 0x06001199 RID: 4505 RVA: 0x00069358 File Offset: 0x00067558
		public static void a(Rectangle A_0, int A_1)
		{
			IntPtr intPtr = JNSBD.a(A_0, A_1);
			IntPtr intPtr2 = JNSBI.b(IntPtr.Zero);
			JNSBI.a(intPtr2, intPtr);
			JNSBI.h h = default(JNSBI.h);
			JNSBI.a(intPtr2, ref h);
			IntPtr intPtr3 = JNSBD.a();
			IntPtr a_ = JNSBI.a(intPtr2, intPtr3);
			JNSBI.a(intPtr2, h.a, h.b, h.c - h.a, h.d - h.b, 5898313U);
			JNSBI.a(intPtr2, a_);
			JNSBI.a(intPtr2, IntPtr.Zero);
			JNSBI.a(intPtr);
			JNSBI.a(intPtr3);
			JNSBI.b(IntPtr.Zero, intPtr2);
		}

		// Token: 0x0600119A RID: 4506 RVA: 0x00069408 File Offset: 0x00067608
		internal static void a(Graphics A_0, Pen A_1, Rectangle A_2, BorderEdges A_3)
		{
			if ((A_3 & BorderEdges.Left) == BorderEdges.Left)
			{
				A_0.DrawLine(A_1, A_2.Left, A_2.Bottom - 1, A_2.Left, A_2.Top);
			}
			if ((A_3 & BorderEdges.Top) == BorderEdges.Top)
			{
				A_0.DrawLine(A_1, A_2.Left, A_2.Top, A_2.Right - 1, A_2.Top);
			}
			if ((A_3 & BorderEdges.Bottom) == BorderEdges.Bottom)
			{
				A_0.DrawLine(A_1, A_2.Left, A_2.Bottom - 1, A_2.Right - 1, A_2.Bottom - 1);
			}
			if ((A_3 & BorderEdges.Right) == BorderEdges.Right)
			{
				A_0.DrawLine(A_1, A_2.Right - 1, A_2.Top, A_2.Right - 1, A_2.Bottom - 1);
			}
		}
	}
}
