using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Security;

namespace Janus.Windows.Common
{
	// Token: 0x0200002A RID: 42
	[SuppressUnmanagedCodeSecurity]
	internal class JNSH
	{
		// Token: 0x06000252 RID: 594
		[DllImport("User32", EntryPoint = "GetWindowRect")]
		public static extern bool a(IntPtr A_0, ref JNSH.e A_1);

		// Token: 0x06000253 RID: 595
		[DllImport("user32.dll", EntryPoint = "GetDC")]
		public static extern IntPtr a(IntPtr A_0);

		// Token: 0x06000254 RID: 596
		[DllImport("Gdi32.dll", EntryPoint = "CreateCompatibleDC")]
		public static extern IntPtr b(IntPtr A_0);

		// Token: 0x06000255 RID: 597
		[DllImport("Gdi32.dll", EntryPoint = "SelectObject")]
		public static extern IntPtr a(IntPtr A_0, IntPtr A_1);

		// Token: 0x06000256 RID: 598
		[DllImport("User32.dll", EntryPoint = "UpdateLayeredWindow")]
		public static extern bool a(IntPtr A_0, IntPtr A_1, ref JNSH.a A_2, ref JNSH.b A_3, IntPtr A_4, ref JNSH.a A_5, int A_6, ref JNSH.c A_7, int A_8);

		// Token: 0x06000257 RID: 599
		[DllImport("User32", EntryPoint = "ReleaseDC")]
		public static extern int a(IntPtr A_0, IntPtr A_1);

		// Token: 0x06000258 RID: 600
		[DllImport("Gdi32.dll", EntryPoint = "GetDeviceCaps")]
		public static extern IntPtr a(IntPtr A_0, int A_1);

		// Token: 0x06000259 RID: 601
		[DllImport("User32.dll", EntryPoint = "ShowWindow")]
		public static extern int a(IntPtr A_0, int A_1);

		// Token: 0x0600025A RID: 602
		[DllImport("User32.dll", EntryPoint = "SetCursor")]
		public static extern IntPtr c(IntPtr A_0);

		// Token: 0x0600025B RID: 603
		[DllImport("User32.dll", EntryPoint = "LoadCursor")]
		internal static extern IntPtr a(IntPtr A_0, uint A_1);

		// Token: 0x0600025C RID: 604
		[DllImport("User32.dll", EntryPoint = "SetWindowPos")]
		public static extern int a(IntPtr A_0, IntPtr A_1, int A_2, int A_3, int A_4, int A_5, uint A_6);

		// Token: 0x0600025D RID: 605
		[DllImport("Gdi32", EntryPoint = "DeleteDC")]
		public static extern bool a(IntPtr A_0);

		// Token: 0x0600025E RID: 606
		[DllImport("Gdi32.dll", EntryPoint = "DeleteObject")]
		public static extern IntPtr d(IntPtr A_0);

		// Token: 0x0600025F RID: 607
		[DllImport("User32.dll", EntryPoint = "BeginPaint")]
		public static extern IntPtr a(IntPtr A_0, ref JNSH.d A_1);

		// Token: 0x06000260 RID: 608
		[DllImport("User32.dll", EntryPoint = "EndPaint")]
		public static extern bool a(IntPtr A_0, ref JNSH.d A_1);

		// Token: 0x06000261 RID: 609
		[DllImport("User32", EntryPoint = "SetParent")]
		public static extern IntPtr b(IntPtr A_0, IntPtr A_1);

		// Token: 0x0400023D RID: 573
		internal const uint _Deleted;

		// Token: 0x0400023E RID: 574
		internal const int _Deleted;

		// Token: 0x0400023F RID: 575
		internal const int $FD$172;

		// Token: 0x04000240 RID: 576
		internal const int $FD$173;

		// Token: 0x04000241 RID: 577
		internal const int $FD$174;

		// Token: 0x04000242 RID: 578
		internal const int $FD$175;

		// Token: 0x04000243 RID: 579
		internal const uint $FD$176;

		// Token: 0x04000244 RID: 580
		internal const int $FD$177;

		// Token: 0x04000245 RID: 581
		internal const int $FD$178;

		// Token: 0x04000246 RID: 582
		internal const uint $FD$179;

		// Token: 0x04000247 RID: 583
		internal const uint $FD$17A;

		// Token: 0x04000248 RID: 584
		internal const uint $FD$17B;

		// Token: 0x04000249 RID: 585
		internal const uint $FD$17C;

		// Token: 0x0400024A RID: 586
		internal const uint $FD$17D;

		// Token: 0x0400024B RID: 587
		internal const uint $FD$17E;

		// Token: 0x0400024C RID: 588
		internal const int $FD$17F;

		// Token: 0x0400024D RID: 589
		internal const int $FD$180;

		// Token: 0x0400024E RID: 590
		internal const int $FD$181;

		// Token: 0x0400024F RID: 591
		internal const int $FD$182;

		// Token: 0x04000250 RID: 592
		internal const int $FD$183;

		// Token: 0x04000251 RID: 593
		internal const int $FD$184;

		// Token: 0x04000252 RID: 594
		internal const int $FD$185;

		// Token: 0x04000253 RID: 595
		internal const int $FD$186;

		// Token: 0x04000254 RID: 596
		internal const int $FD$187;

		// Token: 0x04000255 RID: 597
		internal const int $FD$188;

		// Token: 0x04000256 RID: 598
		internal const int $FD$189;

		// Token: 0x04000257 RID: 599
		internal const int $FD$18A;

		// Token: 0x04000258 RID: 600
		internal const int $FD$18B;

		// Token: 0x04000259 RID: 601
		internal const int $FD$18C;

		// Token: 0x0400025A RID: 602
		internal const int $FD$18D;

		// Token: 0x0400025B RID: 603
		internal const int $FD$18E;

		// Token: 0x0400025C RID: 604
		internal const int $FD$18F;

		// Token: 0x0400025D RID: 605
		internal const int $FD$190;

		// Token: 0x0400025E RID: 606
		internal const int $FD$191;

		// Token: 0x0400025F RID: 607
		internal const int $FD$192;

		// Token: 0x04000260 RID: 608
		internal const int $FD$193;

		// Token: 0x04000261 RID: 609
		internal const int $FD$194;

		// Token: 0x04000262 RID: 610
		internal const int $FD$195;

		// Token: 0x04000263 RID: 611
		internal const int $FD$196;

		// Token: 0x04000264 RID: 612
		internal const int $FD$197;

		// Token: 0x04000265 RID: 613
		internal const int $FD$198;

		// Token: 0x04000266 RID: 614
		internal const byte _Deleted;

		// Token: 0x04000267 RID: 615
		internal const byte $FD$19A;

		// Token: 0x04000268 RID: 616
		internal const int $FD$19B;

		// Token: 0x04000269 RID: 617
		internal const int $FD$19C;

		// Token: 0x0400026A RID: 618
		internal const int $FD$19D;

		// Token: 0x0200002B RID: 43
		internal struct a
		{
			// Token: 0x0400026B RID: 619
			public int a;

			// Token: 0x0400026C RID: 620
			public int b;
		}

		// Token: 0x0200002C RID: 44
		internal struct b
		{
			// Token: 0x0400026D RID: 621
			public int a;

			// Token: 0x0400026E RID: 622
			public int b;
		}

		// Token: 0x0200002D RID: 45
		[StructLayout(LayoutKind.Sequential, Pack = 1)]
		public struct c
		{
			// Token: 0x0400026F RID: 623
			public byte a;

			// Token: 0x04000270 RID: 624
			public byte b;

			// Token: 0x04000271 RID: 625
			public byte c;

			// Token: 0x04000272 RID: 626
			public byte d;
		}

		// Token: 0x0200002E RID: 46
		internal struct d
		{
			// Token: 0x04000273 RID: 627
			public IntPtr a;

			// Token: 0x04000274 RID: 628
			public int a;

			// Token: 0x04000275 RID: 629
			public Rectangle a;

			// Token: 0x04000276 RID: 630
			public int b;

			// Token: 0x04000277 RID: 631
			public int c;

			// Token: 0x04000278 RID: 632
			public int d;

			// Token: 0x04000279 RID: 633
			public int e;

			// Token: 0x0400027A RID: 634
			public int f;

			// Token: 0x0400027B RID: 635
			public int g;

			// Token: 0x0400027C RID: 636
			public int h;

			// Token: 0x0400027D RID: 637
			public int i;

			// Token: 0x0400027E RID: 638
			public int j;

			// Token: 0x0400027F RID: 639
			public int k;
		}

		// Token: 0x0200002F RID: 47
		internal struct e
		{
			// Token: 0x04000280 RID: 640
			public int a;

			// Token: 0x04000281 RID: 641
			public int b;

			// Token: 0x04000282 RID: 642
			public int c;

			// Token: 0x04000283 RID: 643
			public int d;
		}
	}
}
