using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Security;

namespace Janus.Windows.ButtonBar
{
	// Token: 0x02000017 RID: 23
	[SuppressUnmanagedCodeSecurity]
	internal class JNSO
	{
		// Token: 0x06000339 RID: 825 RVA: 0x00018475 File Offset: 0x00016675
		internal JNSO()
		{
		}

		// Token: 0x0600033A RID: 826
		[DllImport("user32", EntryPoint = "InvertRect")]
		public static extern int a(IntPtr A_0, JNSO.g A_1);

		// Token: 0x0600033B RID: 827
		[DllImport("uxtheme.dll", EntryPoint = "IsAppThemed")]
		public static extern bool a();

		// Token: 0x0600033C RID: 828
		[DllImport("uxtheme.dll", EntryPoint = "GetThemeAppProperties")]
		public static extern int a();

		// Token: 0x0600033D RID: 829
		[DllImport("user32", EntryPoint = "GetWindowDC")]
		public static extern IntPtr a(IntPtr A_0);

		// Token: 0x0600033E RID: 830
		[DllImport("user32", EntryPoint = "GetDesktopWindow")]
		public static extern IntPtr a();

		// Token: 0x0600033F RID: 831
		[DllImport("user32", EntryPoint = "ReleaseDC")]
		public static extern int a(IntPtr A_0, IntPtr A_1);

		// Token: 0x06000340 RID: 832
		[DllImport("gdi32", EntryPoint = "BitBlt")]
		public static extern bool a(IntPtr A_0, int A_1, int A_2, int A_3, int A_4, IntPtr A_5, int A_6, int A_7, int A_8);

		// Token: 0x06000341 RID: 833
		[DllImport("user32.dll", EntryPoint = "GetIconInfo")]
		public static extern bool a(IntPtr A_0, out JNSO.f A_1);

		// Token: 0x06000342 RID: 834
		[DllImport("user32", EntryPoint = "DrawState")]
		public static extern int a(IntPtr A_0, IntPtr A_1, int A_2, IntPtr A_3, int A_4, int A_5, int A_6, int A_7, int A_8, int A_9);

		// Token: 0x06000343 RID: 835
		[DllImport("gdi32.dll", EntryPoint = "DeleteObject")]
		public static extern IntPtr b(IntPtr A_0);

		// Token: 0x06000344 RID: 836
		[DllImport("user32", EntryPoint = "DestroyIcon")]
		public static extern int a(IntPtr A_0);

		// Token: 0x06000345 RID: 837
		[DllImport("gdi32", EntryPoint = "DeleteDC")]
		public static extern bool a(IntPtr A_0);

		// Token: 0x06000346 RID: 838
		[DllImport("user32", EntryPoint = "SetParent")]
		public static extern IntPtr a(IntPtr A_0, IntPtr A_1);

		// Token: 0x06000347 RID: 839
		[DllImport("user32", EntryPoint = "GetWindowRect")]
		public static extern int a(IntPtr A_0, ref JNSO.c A_1);

		// Token: 0x06000348 RID: 840
		[DllImport("user32", EntryPoint = "SendMessage")]
		public static extern int a(IntPtr A_0, int A_1, IntPtr A_2, IntPtr A_3);

		// Token: 0x06000349 RID: 841
		[DllImport("uxtheme.dll", CharSet = CharSet.Unicode, EntryPoint = "OpenThemeData", ExactSpelling = true)]
		public static extern IntPtr a(IntPtr A_0, string A_1);

		// Token: 0x0600034A RID: 842
		[DllImport("uxtheme.dll", EntryPoint = "CloseThemeData")]
		public static extern IntPtr a(ref IntPtr A_0);

		// Token: 0x0600034B RID: 843
		[DllImport("uxtheme.dll", EntryPoint = "DrawThemeBackground")]
		public static extern IntPtr a(IntPtr A_0, IntPtr A_1, int A_2, int A_3, JNSO.g A_4, JNSO.g A_5);

		// Token: 0x0600034C RID: 844
		[DllImport("uxtheme.dll", CharSet = CharSet.Unicode, EntryPoint = "DrawThemeText")]
		public static extern IntPtr a(IntPtr A_0, IntPtr A_1, int A_2, int A_3, string A_4, int A_5, int A_6, int A_7, JNSO.g A_8);

		// Token: 0x0600034D RID: 845
		[DllImport("uxtheme.dll", EntryPoint = "DrawThemeEdge")]
		public static extern IntPtr a(IntPtr A_0, IntPtr A_1, int A_2, int A_3, JNSO.g A_4, int A_5, int A_6, JNSO.g A_7);

		// Token: 0x0600034E RID: 846
		[DllImport("gdi32.dll", EntryPoint = "SelectObject")]
		public static extern IntPtr b(IntPtr A_0, IntPtr A_1);

		// Token: 0x0600034F RID: 847
		[DllImport("uxtheme.dll", EntryPoint = "GetThemeBackgroundContentRect")]
		public static extern IntPtr b(IntPtr A_0, IntPtr A_1, int A_2, int A_3, JNSO.g A_4, JNSO.g A_5);

		// Token: 0x06000350 RID: 848
		[DllImport("uxtheme.dll", EntryPoint = "DrawThemeIcon")]
		public static extern IntPtr a(IntPtr A_0, IntPtr A_1, int A_2, int A_3, JNSO.g A_4, IntPtr A_5, int A_6);

		// Token: 0x06000351 RID: 849
		[DllImport("uxtheme.dll", EntryPoint = "GetThemeColor")]
		public static extern IntPtr a(IntPtr A_0, int A_1, int A_2, int A_3, ref int A_4);

		// Token: 0x06000352 RID: 850
		[DllImport("uxtheme.dll", EntryPoint = "GetThemeSysColor")]
		public static extern int a(IntPtr A_0, int A_1);

		// Token: 0x06000353 RID: 851
		[DllImport("uxtheme.dll", EntryPoint = "IsThemeActive")]
		public static extern bool b();

		// Token: 0x06000354 RID: 852
		[DllImport("gdi32.dll", EntryPoint = "CreateRectRgn")]
		public static extern IntPtr a(int A_0, int A_1, int A_2, int A_3);

		// Token: 0x06000355 RID: 853
		[DllImport("gdi32.dll", EntryPoint = "SelectClipRgn")]
		public static extern IntPtr c(IntPtr A_0, IntPtr A_1);

		// Token: 0x06000356 RID: 854
		[DllImport("user32.dll", CharSet = CharSet.Auto, EntryPoint = "GetDC")]
		public static extern IntPtr c(IntPtr A_0);

		// Token: 0x06000357 RID: 855
		[DllImport("User32.dll", CharSet = CharSet.Auto, EntryPoint = "ShowWindow")]
		public static extern int a(IntPtr A_0, short A_1);

		// Token: 0x06000358 RID: 856
		[DllImport("User32.dll", CharSet = CharSet.Auto, EntryPoint = "SetCursor")]
		public static extern IntPtr d(IntPtr A_0);

		// Token: 0x06000359 RID: 857
		[DllImport("user32", EntryPoint = "SetWindowPos")]
		public static extern IntPtr a(IntPtr A_0, IntPtr A_1, int A_2, int A_3, int A_4, int A_5, int A_6);

		// Token: 0x0600035A RID: 858
		[DllImport("gdi32.dll", CharSet = CharSet.Auto, EntryPoint = "CreateCompatibleDC")]
		public static extern IntPtr e(IntPtr A_0);

		// Token: 0x0600035B RID: 859
		[DllImport("User32.dll", CharSet = CharSet.Auto, EntryPoint = "LoadCursor")]
		internal static extern IntPtr a(IntPtr A_0, uint A_1);

		// Token: 0x0600035C RID: 860
		[DllImport("User32.dll", CharSet = CharSet.Auto, EntryPoint = "BeginPaint")]
		public static extern IntPtr a(IntPtr A_0, ref JNSO.d A_1);

		// Token: 0x0600035D RID: 861
		[DllImport("User32.dll", CharSet = CharSet.Auto, EntryPoint = "EndPaint")]
		public static extern bool a(IntPtr A_0, ref JNSO.d A_1);

		// Token: 0x0600035E RID: 862
		[DllImport("User32.dll", CharSet = CharSet.Auto, EntryPoint = "UpdateLayeredWindow")]
		public static extern bool a(IntPtr A_0, IntPtr A_1, ref JNSO.a A_2, ref JNSO.b A_3, IntPtr A_4, ref JNSO.a A_5, int A_6, ref JNSO.e A_7, int A_8);

		// Token: 0x04000148 RID: 328
		internal const uint _Deleted;

		// Token: 0x04000149 RID: 329
		internal const uint $FD$1A1;

		// Token: 0x0400014A RID: 330
		internal const uint $FD$1A2;

		// Token: 0x0400014B RID: 331
		internal const uint $FD$1A3;

		// Token: 0x0400014C RID: 332
		internal const uint $FD$1A4;

		// Token: 0x0400014D RID: 333
		internal const uint $FD$1A5;

		// Token: 0x0400014E RID: 334
		internal const int _Deleted;

		// Token: 0x0400014F RID: 335
		internal const int $FD$1A7;

		// Token: 0x04000150 RID: 336
		internal const int $FD$1A8;

		// Token: 0x04000151 RID: 337
		internal const int $FD$1A9;

		// Token: 0x04000152 RID: 338
		internal const int $FD$1AA;

		// Token: 0x04000153 RID: 339
		internal const int $FD$1AB;

		// Token: 0x04000154 RID: 340
		internal const int $FD$1AC;

		// Token: 0x04000155 RID: 341
		internal const int $FD$1AD;

		// Token: 0x04000156 RID: 342
		internal const int $FD$1AE;

		// Token: 0x04000157 RID: 343
		internal const int $FD$1AF;

		// Token: 0x04000158 RID: 344
		internal const int $FD$1B0;

		// Token: 0x04000159 RID: 345
		internal const int $FD$1B1;

		// Token: 0x0400015A RID: 346
		internal const int $FD$1B2;

		// Token: 0x0400015B RID: 347
		internal const int $FD$1B3;

		// Token: 0x0400015C RID: 348
		internal const uint $FD$1B4;

		// Token: 0x0400015D RID: 349
		internal const uint $FD$1B5;

		// Token: 0x0400015E RID: 350
		internal const uint $FD$1B6;

		// Token: 0x0400015F RID: 351
		internal const uint $FD$1B7;

		// Token: 0x04000160 RID: 352
		internal const short _Deleted;

		// Token: 0x04000161 RID: 353
		internal const short $FD$1B9;

		// Token: 0x04000162 RID: 354
		internal const uint $FD$1BA;

		// Token: 0x04000163 RID: 355
		internal const int $FD$1BB;

		// Token: 0x04000164 RID: 356
		internal const byte _Deleted;

		// Token: 0x04000165 RID: 357
		internal const byte $FD$1BD;

		// Token: 0x04000166 RID: 358
		internal const int $FD$1BE;

		// Token: 0x02000018 RID: 24
		public struct a
		{
			// Token: 0x04000167 RID: 359
			public int a;

			// Token: 0x04000168 RID: 360
			public int b;
		}

		// Token: 0x02000019 RID: 25
		public struct b
		{
			// Token: 0x04000169 RID: 361
			public int a;

			// Token: 0x0400016A RID: 362
			public int b;
		}

		// Token: 0x0200001A RID: 26
		[StructLayout(LayoutKind.Sequential, Pack = 1)]
		public struct e
		{
			// Token: 0x0400016B RID: 363
			public byte a;

			// Token: 0x0400016C RID: 364
			public byte b;

			// Token: 0x0400016D RID: 365
			public byte c;

			// Token: 0x0400016E RID: 366
			public byte d;
		}

		// Token: 0x0200001B RID: 27
		public struct d
		{
			// Token: 0x0400016F RID: 367
			public IntPtr a;

			// Token: 0x04000170 RID: 368
			public int a;

			// Token: 0x04000171 RID: 369
			public Rectangle a;

			// Token: 0x04000172 RID: 370
			public int b;

			// Token: 0x04000173 RID: 371
			public int c;

			// Token: 0x04000174 RID: 372
			public int d;

			// Token: 0x04000175 RID: 373
			public int e;

			// Token: 0x04000176 RID: 374
			public int f;

			// Token: 0x04000177 RID: 375
			public int g;

			// Token: 0x04000178 RID: 376
			public int h;

			// Token: 0x04000179 RID: 377
			public int i;

			// Token: 0x0400017A RID: 378
			public int j;

			// Token: 0x0400017B RID: 379
			public int k;
		}

		// Token: 0x0200001C RID: 28
		public struct c
		{
			// Token: 0x0400017C RID: 380
			public int a;

			// Token: 0x0400017D RID: 381
			public int b;

			// Token: 0x0400017E RID: 382
			public int c;

			// Token: 0x0400017F RID: 383
			public int d;
		}

		// Token: 0x0200002A RID: 42
		public struct f
		{
			// Token: 0x040001CD RID: 461
			public bool a;

			// Token: 0x040001CE RID: 462
			public int a;

			// Token: 0x040001CF RID: 463
			public int b;

			// Token: 0x040001D0 RID: 464
			public IntPtr a;

			// Token: 0x040001D1 RID: 465
			public IntPtr b;
		}

		// Token: 0x02000058 RID: 88
		[StructLayout(LayoutKind.Sequential)]
		public class g
		{
			// Token: 0x060004DB RID: 1243 RVA: 0x000232A3 File Offset: 0x000214A3
			internal static JNSO.g a(Rectangle A_0)
			{
				return new JNSO.g(A_0.Left, A_0.Top, A_0.Right, A_0.Bottom);
			}

			// Token: 0x060004DC RID: 1244 RVA: 0x000232C6 File Offset: 0x000214C6
			internal static JNSO.g a(RectangleF A_0)
			{
				return new JNSO.g((int)A_0.Left, (int)A_0.Top, (int)A_0.Right, (int)A_0.Bottom);
			}

			// Token: 0x060004DD RID: 1245 RVA: 0x000232ED File Offset: 0x000214ED
			internal g(int left, int top, int right, int bottom)
			{
				this.a = left;
				this.b = top;
				this.c = right;
				this.d = bottom;
			}

			// Token: 0x040002D1 RID: 721
			public int a;

			// Token: 0x040002D2 RID: 722
			public int b;

			// Token: 0x040002D3 RID: 723
			public int c;

			// Token: 0x040002D4 RID: 724
			public int d;
		}

		// Token: 0x02000059 RID: 89
		[StructLayout(LayoutKind.Sequential)]
		internal class h
		{
			// Token: 0x040002D5 RID: 725
			public int a;

			// Token: 0x040002D6 RID: 726
			public int b;
		}
	}
}
