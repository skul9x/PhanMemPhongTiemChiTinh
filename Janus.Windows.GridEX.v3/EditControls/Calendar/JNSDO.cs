using System;

namespace Janus.Windows.GridEX.EditControls.Calendar
{
	// Token: 0x020001BB RID: 443
	internal struct JNSDO
	{
		// Token: 0x06001C54 RID: 7252 RVA: 0x000A9A9E File Offset: 0x000A7C9E
		public JNSDO(object Start, object End)
		{
			this.a = Start;
			this.b = End;
		}

		// Token: 0x06001C55 RID: 7253 RVA: 0x000A9AAE File Offset: 0x000A7CAE
		public object a()
		{
			return this.a;
		}

		// Token: 0x06001C56 RID: 7254 RVA: 0x000A9AB6 File Offset: 0x000A7CB6
		public void a(object A_1)
		{
			if (A_1 != null && !(A_1 is DateTime))
			{
				throw new ArgumentException();
			}
			this.a = A_1;
		}

		// Token: 0x06001C57 RID: 7255 RVA: 0x000A9AD0 File Offset: 0x000A7CD0
		public object b()
		{
			return this.b;
		}

		// Token: 0x06001C58 RID: 7256 RVA: 0x000A9AD8 File Offset: 0x000A7CD8
		public void b(object A_1)
		{
			if (A_1 != null && !(A_1 is DateTime))
			{
				throw new ArgumentException();
			}
			this.b = A_1;
		}

		// Token: 0x04000C4F RID: 3151
		private object a;

		// Token: 0x04000C50 RID: 3152
		private object b;
	}
}
