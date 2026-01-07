using System;
using System.Drawing;

namespace Crownwood.Magic.Win32
{
	// Token: 0x020000A8 RID: 168
	public struct PAINTSTRUCT
	{
		// Token: 0x0400066E RID: 1646
		public IntPtr hdc;

		// Token: 0x0400066F RID: 1647
		public int fErase;

		// Token: 0x04000670 RID: 1648
		public Rectangle rcPaint;

		// Token: 0x04000671 RID: 1649
		public int fRestore;

		// Token: 0x04000672 RID: 1650
		public int fIncUpdate;

		// Token: 0x04000673 RID: 1651
		public int Reserved1;

		// Token: 0x04000674 RID: 1652
		public int Reserved2;

		// Token: 0x04000675 RID: 1653
		public int Reserved3;

		// Token: 0x04000676 RID: 1654
		public int Reserved4;

		// Token: 0x04000677 RID: 1655
		public int Reserved5;

		// Token: 0x04000678 RID: 1656
		public int Reserved6;

		// Token: 0x04000679 RID: 1657
		public int Reserved7;

		// Token: 0x0400067A RID: 1658
		public int Reserved8;
	}
}
