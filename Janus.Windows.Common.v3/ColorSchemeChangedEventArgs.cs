using System;

namespace Janus.Windows.Common
{
	// Token: 0x0200003D RID: 61
	public class ColorSchemeChangedEventArgs : EventArgs
	{
		// Token: 0x060002B6 RID: 694 RVA: 0x0001C98B File Offset: 0x0001B98B
		internal ColorSchemeChangedEventArgs(JanusColorScheme colorScheme)
		{
			this.a = colorScheme;
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060002B7 RID: 695 RVA: 0x0001C99A File Offset: 0x0001B99A
		public JanusColorScheme ColorScheme
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x040002B5 RID: 693
		private readonly JanusColorScheme a;
	}
}
