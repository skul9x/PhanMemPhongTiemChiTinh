using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Security;
using System.Windows.Forms;

namespace Janus.Windows.Ribbon
{
	// Token: 0x02000023 RID: 35
	[SuppressUnmanagedCodeSecurity]
	internal class JNSAU
	{
		// Token: 0x060005C5 RID: 1477
		[DllImport("User32.dll", EntryPoint = "BeginPaint")]
		public static extern IntPtr a(IntPtr A_0, ref JNSAU.a A_1);

		// Token: 0x060005C6 RID: 1478
		[DllImport("User32.dll", EntryPoint = "EndPaint")]
		public static extern bool a(IntPtr A_0, ref JNSAU.a A_1);

		// Token: 0x060005C7 RID: 1479
		[DllImport("user32.dll", EntryPoint = "GetIconInfo")]
		public static extern bool a(IntPtr A_0, out JNSAU.g A_1);

		// Token: 0x060005C8 RID: 1480
		[DllImport("Gdi32.dll", EntryPoint = "GetDeviceCaps")]
		public static extern IntPtr a(IntPtr A_0, int A_1);

		// Token: 0x060005C9 RID: 1481
		[DllImport("Gdi32.dll", EntryPoint = "DeleteObject")]
		public static extern IntPtr a(IntPtr A_0);

		// Token: 0x060005CA RID: 1482
		[DllImport("Gdi32", EntryPoint = "DeleteDC")]
		public static extern bool a(IntPtr A_0);

		// Token: 0x060005CB RID: 1483
		[DllImport("Gdi32.dll", EntryPoint = "SelectObject")]
		public static extern IntPtr a(IntPtr A_0, IntPtr A_1);

		// Token: 0x060005CC RID: 1484
		[DllImport("Gdi32.dll", EntryPoint = "CreateCompatibleDC")]
		public static extern IntPtr b(IntPtr A_0);

		// Token: 0x060005CD RID: 1485
		[DllImport("Gdi32.dll", EntryPoint = "CreateCompatibleBitmap")]
		public static extern IntPtr a(IntPtr A_0, int A_1, int A_2);

		// Token: 0x060005CE RID: 1486
		[DllImport("User32.dll", EntryPoint = "PeekMessage")]
		public static extern bool a(ref JNSAU.k A_0, IntPtr A_1, uint A_2, uint A_3, uint A_4);

		// Token: 0x060005CF RID: 1487
		[DllImport("User32.dll", EntryPoint = "TranslateMessage")]
		public static extern bool a(ref JNSAU.k A_0);

		// Token: 0x060005D0 RID: 1488
		[DllImport("User32.dll", EntryPoint = "WaitMessage")]
		public static extern bool a();

		// Token: 0x060005D1 RID: 1489
		[DllImport("User32.dll", EntryPoint = "GetMessage")]
		public static extern bool a(ref JNSAU.k A_0, IntPtr A_1, uint A_2, uint A_3);

		// Token: 0x060005D2 RID: 1490
		[DllImport("User32.dll", EntryPoint = "DispatchMessage")]
		public static extern bool b(ref JNSAU.k A_0);

		// Token: 0x060005D3 RID: 1491
		[DllImport("User32.dll", EntryPoint = "ReleaseCapture")]
		public static extern bool b();

		// Token: 0x060005D4 RID: 1492
		[DllImport("User32.dll", EntryPoint = "ShowWindow")]
		public static extern int a(IntPtr A_0, int A_1);

		// Token: 0x060005D5 RID: 1493
		[DllImport("User32.dll", EntryPoint = "BringWindowToTop")]
		public static extern bool b(IntPtr A_0);

		// Token: 0x060005D6 RID: 1494
		[DllImport("User32.dll", EntryPoint = "IsChild")]
		public static extern bool a(IntPtr A_0, IntPtr A_1);

		// Token: 0x060005D7 RID: 1495
		[DllImport("User32.dll", EntryPoint = "SetWindowLong")]
		public static extern IntPtr a(IntPtr A_0, int A_1, JNSAU.q A_2);

		// Token: 0x060005D8 RID: 1496
		[DllImport("User32.dll", EntryPoint = "SetWindowLong")]
		public static extern IntPtr a(IntPtr A_0, int A_1, IntPtr A_2);

		// Token: 0x060005D9 RID: 1497
		[DllImport("User32.dll", EntryPoint = "CallWindowProc")]
		public static extern IntPtr a(IntPtr A_0, IntPtr A_1, int A_2, IntPtr A_3, IntPtr A_4);

		// Token: 0x060005DA RID: 1498
		[DllImport("user32.dll", EntryPoint = "GetWindowLong")]
		public static extern int b(IntPtr A_0, int A_1);

		// Token: 0x060005DB RID: 1499
		[DllImport("user32.dll", EntryPoint = "GetDC")]
		public static extern IntPtr c(IntPtr A_0);

		// Token: 0x060005DC RID: 1500
		[DllImport("user32.dll", EntryPoint = "GetWindowDC")]
		public static extern IntPtr d(IntPtr A_0);

		// Token: 0x060005DD RID: 1501
		[DllImport("user32.dll", EntryPoint = "GetDCEx")]
		public static extern IntPtr a(IntPtr A_0, IntPtr A_1, uint A_2);

		// Token: 0x060005DE RID: 1502
		[DllImport("User32.dll", EntryPoint = "SetCursor")]
		public static extern IntPtr e(IntPtr A_0);

		// Token: 0x060005DF RID: 1503
		[DllImport("User32.dll", EntryPoint = "LoadCursor")]
		internal static extern IntPtr a(IntPtr A_0, uint A_1);

		// Token: 0x060005E0 RID: 1504
		[DllImport("User32", EntryPoint = "ReleaseDC")]
		public static extern int a(IntPtr A_0, IntPtr A_1);

		// Token: 0x060005E1 RID: 1505
		[DllImport("User32", EntryPoint = "GetWindowRect")]
		public static extern bool a(IntPtr A_0, ref JNSAU.f A_1);

		// Token: 0x060005E2 RID: 1506
		[DllImport("User32.dll", EntryPoint = "SendMessage")]
		public static extern IntPtr a(IntPtr A_0, int A_1, IntPtr A_2, IntPtr A_3);

		// Token: 0x060005E3 RID: 1507
		[DllImport("Gdi32", EntryPoint = "BitBlt")]
		public static extern bool a(IntPtr A_0, int A_1, int A_2, int A_3, int A_4, IntPtr A_5, int A_6, int A_7, int A_8);

		// Token: 0x060005E4 RID: 1508
		[DllImport("User32.dll", EntryPoint = "RedrawWindow")]
		public static extern IntPtr a(IntPtr A_0, IntPtr A_1, IntPtr A_2, int A_3);

		// Token: 0x060005E5 RID: 1509
		[DllImport("User32.dll", EntryPoint = "SetWindowPos")]
		public static extern int a(IntPtr A_0, IntPtr A_1, int A_2, int A_3, int A_4, int A_5, uint A_6);

		// Token: 0x060005E6 RID: 1510
		[DllImport("User32", EntryPoint = "SetParent")]
		public static extern IntPtr b(IntPtr A_0, IntPtr A_1);

		// Token: 0x060005E7 RID: 1511
		[DllImport("User32.dll", EntryPoint = "UpdateLayeredWindow")]
		public static extern bool a(IntPtr A_0, IntPtr A_1, ref JNSAU.j A_2, ref JNSAU.e A_3, IntPtr A_4, ref JNSAU.j A_5, int A_6, ref JNSAU.d A_7, int A_8);

		// Token: 0x060005E8 RID: 1512
		[DllImport("User32.dll", EntryPoint = "LockWindowUpdate")]
		public static extern bool c(IntPtr A_0);

		// Token: 0x060005E9 RID: 1513
		[DllImport("User32.dll", EntryPoint = "SetForegroundWindow")]
		public static extern IntPtr f(IntPtr A_0);

		// Token: 0x060005EA RID: 1514
		[DllImport("User32.dll", EntryPoint = "TrackMouseEvent")]
		public static extern bool a([MarshalAs(UnmanagedType.Struct)] [In] [Out] ref JNSAU.c A_0);

		// Token: 0x060005EB RID: 1515
		[DllImport("User32.dll", EntryPoint = "AnimateWindow")]
		public static extern bool a(IntPtr A_0, uint A_1, uint A_2);

		// Token: 0x060005EC RID: 1516
		[DllImport("User32.dll", EntryPoint = "GetCaretPos")]
		public static extern bool a(ref JNSAU.j A_0);

		// Token: 0x060005ED RID: 1517
		[DllImport("UxTheme.dll", EntryPoint = "DrawThemeTextEx")]
		public static extern int a(IntPtr A_0, IntPtr A_1, int A_2, int A_3, IntPtr A_4, int A_5, int A_6, ref JNSAU.f A_7, ref JNSAU.m A_8);

		// Token: 0x060005EE RID: 1518
		[DllImport("Gdi32.dll", EntryPoint = "CreateDIBSection")]
		public static extern IntPtr a(IntPtr A_0, ref JNSAU.n A_1, uint A_2, int A_3, IntPtr A_4, uint A_5);

		// Token: 0x060005EF RID: 1519
		[DllImport("Gdi32.dll", EntryPoint = "SaveDC")]
		public static extern int a(IntPtr A_0);

		// Token: 0x060005F0 RID: 1520
		[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "SetPropW", ExactSpelling = true)]
		internal static extern IntPtr a(IntPtr A_0, string A_1, IntPtr A_2);

		// Token: 0x060005F1 RID: 1521
		[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "GetPropW", ExactSpelling = true)]
		internal static extern IntPtr a(IntPtr A_0, string A_1);

		// Token: 0x060005F2 RID: 1522
		[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "RemovePropW", ExactSpelling = true)]
		internal static extern IntPtr b(IntPtr A_0, string A_1);

		// Token: 0x060005F3 RID: 1523
		[DllImport("dwmapi.dll", EntryPoint = "DwmDefWindowProc")]
		public static extern long a(IntPtr A_0, int A_1, IntPtr A_2, IntPtr A_3, ref IntPtr A_4);

		// Token: 0x060005F4 RID: 1524
		[DllImport("dwmapi.dll", EntryPoint = "DwmIsCompositionEnabled")]
		public static extern void a(ref bool A_0);

		// Token: 0x060005F5 RID: 1525
		[DllImport("dwmapi.dll", EntryPoint = "DwmExtendFrameIntoClientArea")]
		public static extern void a(IntPtr A_0, ref JNSAU.b A_1);

		// Token: 0x060005F6 RID: 1526
		[DllImport("dwmapi.dll", EntryPoint = "DwmSetWindowAttribute")]
		public static extern IntPtr a(IntPtr A_0, int A_1, int A_2, int A_3);

		// Token: 0x060005F7 RID: 1527
		[DllImport("dwmapi.dll", EntryPoint = "DwmGetWindowAttribute")]
		public static extern IntPtr a(IntPtr A_0, IntPtr A_1, ref IntPtr A_2, int A_3);

		// Token: 0x040002F3 RID: 755
		internal const int _Deleted;

		// Token: 0x040002F4 RID: 756
		internal const int $FD$2B9;

		// Token: 0x040002F5 RID: 757
		internal const int $FD$2BA;

		// Token: 0x040002F6 RID: 758
		internal const int $FD$2BB;

		// Token: 0x040002F7 RID: 759
		internal const int $FD$2BC;

		// Token: 0x040002F8 RID: 760
		internal const int $FD$2BD;

		// Token: 0x040002F9 RID: 761
		internal const int $FD$2BE;

		// Token: 0x040002FA RID: 762
		internal const int $FD$2BF;

		// Token: 0x040002FB RID: 763
		internal const int $FD$2C0;

		// Token: 0x040002FC RID: 764
		internal const int $FD$2C1;

		// Token: 0x040002FD RID: 765
		internal const int $FD$2C2;

		// Token: 0x040002FE RID: 766
		internal const int $FD$2C3;

		// Token: 0x040002FF RID: 767
		internal const int $FD$2C4;

		// Token: 0x04000300 RID: 768
		internal const int $FD$2C5;

		// Token: 0x04000301 RID: 769
		internal const int $FD$2C6;

		// Token: 0x04000302 RID: 770
		internal const int $FD$2C7;

		// Token: 0x04000303 RID: 771
		internal const int $FD$2C8;

		// Token: 0x04000304 RID: 772
		internal const int $FD$2C9;

		// Token: 0x04000305 RID: 773
		internal const int $FD$2CA;

		// Token: 0x04000306 RID: 774
		internal const int $FD$2CB;

		// Token: 0x04000307 RID: 775
		internal const int $FD$2CC;

		// Token: 0x04000308 RID: 776
		internal const int $FD$2CD;

		// Token: 0x04000309 RID: 777
		internal const int $FD$2CE;

		// Token: 0x0400030A RID: 778
		internal const int $FD$2CF;

		// Token: 0x0400030B RID: 779
		internal const int $FD$2D0;

		// Token: 0x0400030C RID: 780
		internal const int $FD$2D1;

		// Token: 0x0400030D RID: 781
		internal const int $FD$2D2;

		// Token: 0x0400030E RID: 782
		internal const int $FD$2D3;

		// Token: 0x0400030F RID: 783
		internal const int $FD$2D4;

		// Token: 0x04000310 RID: 784
		internal const int $FD$2D5;

		// Token: 0x04000311 RID: 785
		internal const int $FD$2D6;

		// Token: 0x04000312 RID: 786
		internal const int $FD$2D7;

		// Token: 0x04000313 RID: 787
		internal const int $FD$2D8;

		// Token: 0x04000314 RID: 788
		internal const int $FD$2D9;

		// Token: 0x04000315 RID: 789
		internal const int $FD$2DA;

		// Token: 0x04000316 RID: 790
		internal const int $FD$2DB;

		// Token: 0x04000317 RID: 791
		internal const int $FD$2DC;

		// Token: 0x04000318 RID: 792
		internal const int $FD$2DD;

		// Token: 0x04000319 RID: 793
		internal const int $FD$2DE;

		// Token: 0x0400031A RID: 794
		internal const int $FD$2DF;

		// Token: 0x0400031B RID: 795
		internal const int $FD$2E0;

		// Token: 0x0400031C RID: 796
		internal const int $FD$2E1;

		// Token: 0x0400031D RID: 797
		internal const int $FD$2E2;

		// Token: 0x0400031E RID: 798
		internal const int $FD$2E3;

		// Token: 0x0400031F RID: 799
		internal const int $FD$2E4;

		// Token: 0x04000320 RID: 800
		internal const int $FD$2E5;

		// Token: 0x04000321 RID: 801
		internal const int $FD$2E6;

		// Token: 0x04000322 RID: 802
		internal const int $FD$2E7;

		// Token: 0x04000323 RID: 803
		internal const int $FD$2E8;

		// Token: 0x04000324 RID: 804
		internal const int $FD$2E9;

		// Token: 0x04000325 RID: 805
		internal const int $FD$2EA;

		// Token: 0x04000326 RID: 806
		internal const int $FD$2EB;

		// Token: 0x04000327 RID: 807
		internal const int $FD$2EC;

		// Token: 0x04000328 RID: 808
		internal const int $FD$2ED;

		// Token: 0x04000329 RID: 809
		internal const int $FD$2EE;

		// Token: 0x0400032A RID: 810
		internal const int $FD$2EF;

		// Token: 0x0400032B RID: 811
		internal const int $FD$2F0;

		// Token: 0x0400032C RID: 812
		internal const int $FD$2F1;

		// Token: 0x0400032D RID: 813
		internal const int $FD$2F2;

		// Token: 0x0400032E RID: 814
		internal const int $FD$2F3;

		// Token: 0x0400032F RID: 815
		internal const int $FD$2F4;

		// Token: 0x04000330 RID: 816
		internal const int $FD$2F5;

		// Token: 0x04000331 RID: 817
		internal const int $FD$2F6;

		// Token: 0x04000332 RID: 818
		internal const int $FD$2F7;

		// Token: 0x04000333 RID: 819
		internal const int $FD$2F8;

		// Token: 0x04000334 RID: 820
		internal const int $FD$2F9;

		// Token: 0x04000335 RID: 821
		internal const int $FD$2FA;

		// Token: 0x04000336 RID: 822
		internal const int $FD$2FB;

		// Token: 0x04000337 RID: 823
		internal const int $FD$2FC;

		// Token: 0x04000338 RID: 824
		internal const int $FD$2FD;

		// Token: 0x04000339 RID: 825
		internal const int $FD$2FE;

		// Token: 0x0400033A RID: 826
		internal const int $FD$2FF;

		// Token: 0x0400033B RID: 827
		internal const int $FD$300;

		// Token: 0x0400033C RID: 828
		internal const int $FD$301;

		// Token: 0x0400033D RID: 829
		internal const int $FD$302;

		// Token: 0x0400033E RID: 830
		internal const int $FD$303;

		// Token: 0x0400033F RID: 831
		internal const int $FD$304;

		// Token: 0x04000340 RID: 832
		internal const int $FD$305;

		// Token: 0x04000341 RID: 833
		internal const int $FD$306;

		// Token: 0x04000342 RID: 834
		internal const int $FD$307;

		// Token: 0x04000343 RID: 835
		internal const int $FD$308;

		// Token: 0x04000344 RID: 836
		internal const int $FD$309;

		// Token: 0x04000345 RID: 837
		internal const int $FD$30A;

		// Token: 0x04000346 RID: 838
		internal const int $FD$30B;

		// Token: 0x04000347 RID: 839
		internal const int $FD$30C;

		// Token: 0x04000348 RID: 840
		internal const int $FD$30D;

		// Token: 0x04000349 RID: 841
		internal const int $FD$30E;

		// Token: 0x0400034A RID: 842
		internal const int $FD$30F;

		// Token: 0x0400034B RID: 843
		internal const int $FD$310;

		// Token: 0x0400034C RID: 844
		internal const int $FD$311;

		// Token: 0x0400034D RID: 845
		internal const int $FD$312;

		// Token: 0x0400034E RID: 846
		internal const int $FD$313;

		// Token: 0x0400034F RID: 847
		internal const int $FD$314;

		// Token: 0x04000350 RID: 848
		internal const int $FD$315;

		// Token: 0x04000351 RID: 849
		internal const int $FD$316;

		// Token: 0x04000352 RID: 850
		internal const int $FD$317;

		// Token: 0x04000353 RID: 851
		internal const int $FD$318;

		// Token: 0x04000354 RID: 852
		internal const int $FD$319;

		// Token: 0x04000355 RID: 853
		internal const int $FD$31A;

		// Token: 0x04000356 RID: 854
		internal const int $FD$31B;

		// Token: 0x04000357 RID: 855
		internal const int $FD$31C;

		// Token: 0x04000358 RID: 856
		internal const int $FD$31D;

		// Token: 0x04000359 RID: 857
		internal const int $FD$31E;

		// Token: 0x0400035A RID: 858
		internal const int $FD$31F;

		// Token: 0x0400035B RID: 859
		internal const int $FD$320;

		// Token: 0x0400035C RID: 860
		internal const int $FD$321;

		// Token: 0x0400035D RID: 861
		internal const int $FD$322;

		// Token: 0x0400035E RID: 862
		internal const int $FD$323;

		// Token: 0x0400035F RID: 863
		internal const int $FD$324;

		// Token: 0x04000360 RID: 864
		internal const int $FD$325;

		// Token: 0x04000361 RID: 865
		internal const int $FD$326;

		// Token: 0x04000362 RID: 866
		internal const int $FD$327;

		// Token: 0x04000363 RID: 867
		internal const int $FD$328;

		// Token: 0x04000364 RID: 868
		internal const int $FD$329;

		// Token: 0x04000365 RID: 869
		internal const int $FD$32A;

		// Token: 0x04000366 RID: 870
		internal const int $FD$32B;

		// Token: 0x04000367 RID: 871
		internal const int $FD$32C;

		// Token: 0x04000368 RID: 872
		internal const int $FD$32D;

		// Token: 0x04000369 RID: 873
		internal const int $FD$32E;

		// Token: 0x0400036A RID: 874
		internal const int $FD$32F;

		// Token: 0x0400036B RID: 875
		internal const int $FD$330;

		// Token: 0x0400036C RID: 876
		internal const int $FD$331;

		// Token: 0x0400036D RID: 877
		internal const int $FD$332;

		// Token: 0x0400036E RID: 878
		internal const int $FD$333;

		// Token: 0x0400036F RID: 879
		internal const int $FD$334;

		// Token: 0x04000370 RID: 880
		internal const int $FD$335;

		// Token: 0x04000371 RID: 881
		internal const int $FD$336;

		// Token: 0x04000372 RID: 882
		internal const int $FD$337;

		// Token: 0x04000373 RID: 883
		internal const int $FD$338;

		// Token: 0x04000374 RID: 884
		internal const int $FD$339;

		// Token: 0x04000375 RID: 885
		internal const int $FD$33A;

		// Token: 0x04000376 RID: 886
		internal const int $FD$33B;

		// Token: 0x04000377 RID: 887
		internal const int $FD$33C;

		// Token: 0x04000378 RID: 888
		internal const int $FD$33D;

		// Token: 0x04000379 RID: 889
		internal const int $FD$33E;

		// Token: 0x0400037A RID: 890
		internal const int $FD$33F;

		// Token: 0x0400037B RID: 891
		internal const int $FD$340;

		// Token: 0x0400037C RID: 892
		internal const int $FD$341;

		// Token: 0x0400037D RID: 893
		internal const int $FD$342;

		// Token: 0x0400037E RID: 894
		internal const int $FD$343;

		// Token: 0x0400037F RID: 895
		internal const int $FD$344;

		// Token: 0x04000380 RID: 896
		internal const int $FD$345;

		// Token: 0x04000381 RID: 897
		internal const int $FD$346;

		// Token: 0x04000382 RID: 898
		internal const int $FD$347;

		// Token: 0x04000383 RID: 899
		internal const int $FD$348;

		// Token: 0x04000384 RID: 900
		internal const int $FD$349;

		// Token: 0x04000385 RID: 901
		internal const int $FD$34A;

		// Token: 0x04000386 RID: 902
		internal const int $FD$34B;

		// Token: 0x04000387 RID: 903
		internal const int $FD$34C;

		// Token: 0x04000388 RID: 904
		internal const int $FD$34D;

		// Token: 0x04000389 RID: 905
		internal const int $FD$34E;

		// Token: 0x0400038A RID: 906
		internal const int $FD$34F;

		// Token: 0x0400038B RID: 907
		internal const int $FD$350;

		// Token: 0x0400038C RID: 908
		internal const int $FD$351;

		// Token: 0x0400038D RID: 909
		internal const int $FD$352;

		// Token: 0x0400038E RID: 910
		internal const int $FD$353;

		// Token: 0x0400038F RID: 911
		internal const int $FD$354;

		// Token: 0x04000390 RID: 912
		internal const int $FD$355;

		// Token: 0x04000391 RID: 913
		internal const int $FD$356;

		// Token: 0x04000392 RID: 914
		internal const int $FD$357;

		// Token: 0x04000393 RID: 915
		internal const int $FD$358;

		// Token: 0x04000394 RID: 916
		internal const int $FD$359;

		// Token: 0x04000395 RID: 917
		internal const int $FD$35A;

		// Token: 0x04000396 RID: 918
		internal const int $FD$35B;

		// Token: 0x04000397 RID: 919
		internal const int $FD$35C;

		// Token: 0x04000398 RID: 920
		internal const int $FD$35D;

		// Token: 0x04000399 RID: 921
		internal const int $FD$35E;

		// Token: 0x0400039A RID: 922
		internal const int $FD$35F;

		// Token: 0x0400039B RID: 923
		internal const int $FD$360;

		// Token: 0x0400039C RID: 924
		internal const int $FD$361;

		// Token: 0x0400039D RID: 925
		internal const int $FD$362;

		// Token: 0x0400039E RID: 926
		internal const int $FD$363;

		// Token: 0x0400039F RID: 927
		internal const int $FD$364;

		// Token: 0x040003A0 RID: 928
		internal const uint _Deleted;

		// Token: 0x040003A1 RID: 929
		internal const uint $FD$366;

		// Token: 0x040003A2 RID: 930
		internal const uint $FD$367;

		// Token: 0x040003A3 RID: 931
		internal const uint $FD$368;

		// Token: 0x040003A4 RID: 932
		internal const uint $FD$369;

		// Token: 0x040003A5 RID: 933
		internal const uint $FD$36A;

		// Token: 0x040003A6 RID: 934
		internal const uint $FD$36B;

		// Token: 0x040003A7 RID: 935
		internal const int $FD$36C;

		// Token: 0x040003A8 RID: 936
		internal const int $FD$36D;

		// Token: 0x040003A9 RID: 937
		internal const int $FD$36E;

		// Token: 0x040003AA RID: 938
		internal const uint $FD$36F;

		// Token: 0x040003AB RID: 939
		internal const uint $FD$370;

		// Token: 0x040003AC RID: 940
		internal const uint $FD$371;

		// Token: 0x040003AD RID: 941
		internal const uint $FD$372;

		// Token: 0x040003AE RID: 942
		internal const uint $FD$373;

		// Token: 0x040003AF RID: 943
		internal const uint $FD$374;

		// Token: 0x040003B0 RID: 944
		internal const uint $FD$375;

		// Token: 0x040003B1 RID: 945
		internal const int $FD$376;

		// Token: 0x040003B2 RID: 946
		internal const int $FD$377;

		// Token: 0x040003B3 RID: 947
		internal const int $FD$378;

		// Token: 0x040003B4 RID: 948
		internal const int $FD$379;

		// Token: 0x040003B5 RID: 949
		internal const int $FD$37A;

		// Token: 0x040003B6 RID: 950
		internal const int $FD$37B;

		// Token: 0x040003B7 RID: 951
		internal const int $FD$37C;

		// Token: 0x040003B8 RID: 952
		internal const uint $FD$37D;

		// Token: 0x040003B9 RID: 953
		internal const uint $FD$37E;

		// Token: 0x040003BA RID: 954
		internal const uint $FD$37F;

		// Token: 0x040003BB RID: 955
		internal const uint $FD$380;

		// Token: 0x040003BC RID: 956
		internal const uint $FD$381;

		// Token: 0x040003BD RID: 957
		internal const uint $FD$382;

		// Token: 0x040003BE RID: 958
		internal const uint $FD$383;

		// Token: 0x040003BF RID: 959
		internal const uint $FD$384;

		// Token: 0x040003C0 RID: 960
		internal const uint $FD$385;

		// Token: 0x040003C1 RID: 961
		internal const uint $FD$386;

		// Token: 0x040003C2 RID: 962
		internal const uint $FD$387;

		// Token: 0x040003C3 RID: 963
		internal const uint $FD$388;

		// Token: 0x040003C4 RID: 964
		internal const uint $FD$389;

		// Token: 0x040003C5 RID: 965
		internal const uint $FD$38A;

		// Token: 0x040003C6 RID: 966
		internal const uint $FD$38B;

		// Token: 0x040003C7 RID: 967
		internal const uint $FD$38C;

		// Token: 0x040003C8 RID: 968
		internal const uint $FD$38D;

		// Token: 0x040003C9 RID: 969
		internal const uint $FD$38E;

		// Token: 0x040003CA RID: 970
		internal const uint $FD$38F;

		// Token: 0x040003CB RID: 971
		internal const int $FD$390;

		// Token: 0x040003CC RID: 972
		internal const byte _Deleted;

		// Token: 0x040003CD RID: 973
		internal const byte $FD$392;

		// Token: 0x040003CE RID: 974
		internal const int $FD$393;

		// Token: 0x040003CF RID: 975
		internal const int $FD$394;

		// Token: 0x040003D0 RID: 976
		internal const int $FD$395;

		// Token: 0x040003D1 RID: 977
		internal const int $FD$396;

		// Token: 0x040003D2 RID: 978
		internal const int $FD$397;

		// Token: 0x040003D3 RID: 979
		internal const int $FD$398;

		// Token: 0x040003D4 RID: 980
		internal const int $FD$399;

		// Token: 0x040003D5 RID: 981
		internal const int $FD$39A;

		// Token: 0x040003D6 RID: 982
		internal const int $FD$39B;

		// Token: 0x040003D7 RID: 983
		internal const int $FD$39C;

		// Token: 0x040003D8 RID: 984
		internal const int $FD$39D;

		// Token: 0x040003D9 RID: 985
		internal const int $FD$39E;

		// Token: 0x040003DA RID: 986
		internal const int $FD$39F;

		// Token: 0x040003DB RID: 987
		internal const int $FD$3A0;

		// Token: 0x040003DC RID: 988
		internal const int $FD$3A1;

		// Token: 0x040003DD RID: 989
		internal const int $FD$3A2;

		// Token: 0x040003DE RID: 990
		internal const int $FD$3A3;

		// Token: 0x040003DF RID: 991
		internal const int $FD$3A4;

		// Token: 0x040003E0 RID: 992
		internal const int $FD$3A5;

		// Token: 0x040003E1 RID: 993
		internal const int $FD$3A6;

		// Token: 0x040003E2 RID: 994
		internal const int $FD$3A7;

		// Token: 0x040003E3 RID: 995
		internal const int $FD$3A8;

		// Token: 0x040003E4 RID: 996
		internal const int $FD$3A9;

		// Token: 0x040003E5 RID: 997
		internal const int $FD$3AA;

		// Token: 0x040003E6 RID: 998
		internal const int $FD$3AB;

		// Token: 0x040003E7 RID: 999
		internal const int $FD$3AC;

		// Token: 0x040003E8 RID: 1000
		internal const int $FD$3AD;

		// Token: 0x040003E9 RID: 1001
		internal const int $FD$3AE;

		// Token: 0x040003EA RID: 1002
		internal const int $FD$3AF;

		// Token: 0x040003EB RID: 1003
		internal const int $FD$3B0;

		// Token: 0x040003EC RID: 1004
		internal const int $FD$3B1;

		// Token: 0x040003ED RID: 1005
		internal const int $FD$3B2;

		// Token: 0x040003EE RID: 1006
		internal const int $FD$3B3;

		// Token: 0x040003EF RID: 1007
		internal const int $FD$3B4;

		// Token: 0x040003F0 RID: 1008
		internal const int $FD$3B5;

		// Token: 0x040003F1 RID: 1009
		internal const int $FD$3B6;

		// Token: 0x040003F2 RID: 1010
		internal const int $FD$3B7;

		// Token: 0x040003F3 RID: 1011
		internal const int $FD$3B8;

		// Token: 0x040003F4 RID: 1012
		internal const int $FD$3B9;

		// Token: 0x040003F5 RID: 1013
		internal const int $FD$3BA;

		// Token: 0x040003F6 RID: 1014
		internal const int $FD$3BB;

		// Token: 0x040003F7 RID: 1015
		internal const int $FD$3BC;

		// Token: 0x040003F8 RID: 1016
		internal const int $FD$3BD;

		// Token: 0x040003F9 RID: 1017
		internal const int $FD$3BE;

		// Token: 0x02000024 RID: 36
		internal struct j
		{
			// Token: 0x040003FA RID: 1018
			public int a;

			// Token: 0x040003FB RID: 1019
			public int b;
		}

		// Token: 0x02000025 RID: 37
		internal struct e
		{
			// Token: 0x040003FC RID: 1020
			public int a;

			// Token: 0x040003FD RID: 1021
			public int b;
		}

		// Token: 0x02000026 RID: 38
		[StructLayout(LayoutKind.Sequential, Pack = 1)]
		public struct d
		{
			// Token: 0x040003FE RID: 1022
			public byte a;

			// Token: 0x040003FF RID: 1023
			public byte b;

			// Token: 0x04000400 RID: 1024
			public byte c;

			// Token: 0x04000401 RID: 1025
			public byte d;
		}

		// Token: 0x02000027 RID: 39
		internal struct a
		{
			// Token: 0x04000402 RID: 1026
			public IntPtr a;

			// Token: 0x04000403 RID: 1027
			public int a;

			// Token: 0x04000404 RID: 1028
			public Rectangle a;

			// Token: 0x04000405 RID: 1029
			public int b;

			// Token: 0x04000406 RID: 1030
			public int c;

			// Token: 0x04000407 RID: 1031
			public int d;

			// Token: 0x04000408 RID: 1032
			public int e;

			// Token: 0x04000409 RID: 1033
			public int f;

			// Token: 0x0400040A RID: 1034
			public int g;

			// Token: 0x0400040B RID: 1035
			public int h;

			// Token: 0x0400040C RID: 1036
			public int i;

			// Token: 0x0400040D RID: 1037
			public int j;

			// Token: 0x0400040E RID: 1038
			public int k;
		}

		// Token: 0x02000028 RID: 40
		internal struct f
		{
			// Token: 0x0400040F RID: 1039
			public int a;

			// Token: 0x04000410 RID: 1040
			public int b;

			// Token: 0x04000411 RID: 1041
			public int c;

			// Token: 0x04000412 RID: 1042
			public int d;
		}

		// Token: 0x02000050 RID: 80
		public struct c
		{
			// Token: 0x0400051E RID: 1310
			[MarshalAs(UnmanagedType.U4)]
			public int a;

			// Token: 0x0400051F RID: 1311
			[MarshalAs(UnmanagedType.U4)]
			public int b;

			// Token: 0x04000520 RID: 1312
			public IntPtr a;

			// Token: 0x04000521 RID: 1313
			[MarshalAs(UnmanagedType.U4)]
			public int c;
		}

		// Token: 0x02000055 RID: 85
		public struct i
		{
			// Token: 0x04000544 RID: 1348
			public JNSAU.f a;

			// Token: 0x04000545 RID: 1349
			public JNSAU.f b;

			// Token: 0x04000546 RID: 1350
			public JNSAU.f c;

			// Token: 0x04000547 RID: 1351
			public JNSAU.h a;
		}

		// Token: 0x02000056 RID: 86
		public struct b
		{
			// Token: 0x06000917 RID: 2327 RVA: 0x0003E6AB File Offset: 0x0003C8AB
			public b(Padding padding)
			{
				this.a = padding.Left;
				this.b = padding.Right;
				this.c = padding.Top;
				this.d = padding.Bottom;
			}

			// Token: 0x04000548 RID: 1352
			public int a;

			// Token: 0x04000549 RID: 1353
			public int b;

			// Token: 0x0400054A RID: 1354
			public int c;

			// Token: 0x0400054B RID: 1355
			public int d;
		}

		// Token: 0x0200009F RID: 159
		internal struct k
		{
			// Token: 0x040006F0 RID: 1776
			public IntPtr a;

			// Token: 0x040006F1 RID: 1777
			public int a;

			// Token: 0x040006F2 RID: 1778
			public IntPtr b;

			// Token: 0x040006F3 RID: 1779
			public IntPtr c;

			// Token: 0x040006F4 RID: 1780
			public int b;

			// Token: 0x040006F5 RID: 1781
			public int c;

			// Token: 0x040006F6 RID: 1782
			public int d;
		}

		// Token: 0x020000B9 RID: 185
		public struct g
		{
			// Token: 0x04000754 RID: 1876
			public bool a;

			// Token: 0x04000755 RID: 1877
			public int a;

			// Token: 0x04000756 RID: 1878
			public int b;

			// Token: 0x04000757 RID: 1879
			public IntPtr a;

			// Token: 0x04000758 RID: 1880
			public IntPtr b;
		}

		// Token: 0x020000BA RID: 186
		internal struct h
		{
			// Token: 0x04000759 RID: 1881
			internal IntPtr a;

			// Token: 0x0400075A RID: 1882
			internal IntPtr b;

			// Token: 0x0400075B RID: 1883
			internal int a;

			// Token: 0x0400075C RID: 1884
			internal int b;

			// Token: 0x0400075D RID: 1885
			internal int c;

			// Token: 0x0400075E RID: 1886
			internal int d;

			// Token: 0x0400075F RID: 1887
			internal uint a;
		}

		// Token: 0x020000BB RID: 187
		internal struct l
		{
			// Token: 0x04000760 RID: 1888
			public int a;

			// Token: 0x04000761 RID: 1889
			public int b;
		}

		// Token: 0x020000BC RID: 188
		internal struct m
		{
			// Token: 0x04000762 RID: 1890
			public uint a;

			// Token: 0x04000763 RID: 1891
			public uint b;

			// Token: 0x04000764 RID: 1892
			public uint c;

			// Token: 0x04000765 RID: 1893
			public uint d;

			// Token: 0x04000766 RID: 1894
			public uint e;

			// Token: 0x04000767 RID: 1895
			public int a;

			// Token: 0x04000768 RID: 1896
			public JNSAU.l a;

			// Token: 0x04000769 RID: 1897
			public int b;

			// Token: 0x0400076A RID: 1898
			public int c;

			// Token: 0x0400076B RID: 1899
			public int d;

			// Token: 0x0400076C RID: 1900
			public int e;

			// Token: 0x0400076D RID: 1901
			public int f;

			// Token: 0x0400076E RID: 1902
			public int g;

			// Token: 0x0400076F RID: 1903
			public IntPtr a;

			// Token: 0x04000770 RID: 1904
			public int h;
		}

		// Token: 0x020000BD RID: 189
		internal struct n
		{
			// Token: 0x04000771 RID: 1905
			public JNSAU.o a;

			// Token: 0x04000772 RID: 1906
			public JNSAU.p a;
		}

		// Token: 0x020000BE RID: 190
		internal struct o
		{
			// Token: 0x04000773 RID: 1907
			public int a;

			// Token: 0x04000774 RID: 1908
			public int b;

			// Token: 0x04000775 RID: 1909
			public int c;

			// Token: 0x04000776 RID: 1910
			public short a;

			// Token: 0x04000777 RID: 1911
			public short b;

			// Token: 0x04000778 RID: 1912
			public int d;

			// Token: 0x04000779 RID: 1913
			public int e;

			// Token: 0x0400077A RID: 1914
			public int f;

			// Token: 0x0400077B RID: 1915
			public int g;

			// Token: 0x0400077C RID: 1916
			public int h;

			// Token: 0x0400077D RID: 1917
			public int i;
		}

		// Token: 0x020000BF RID: 191
		internal struct p
		{
			// Token: 0x0400077E RID: 1918
			public byte a;

			// Token: 0x0400077F RID: 1919
			public byte b;

			// Token: 0x04000780 RID: 1920
			public byte c;

			// Token: 0x04000781 RID: 1921
			public byte d;
		}

		// Token: 0x020000C0 RID: 192
		public enum SYSCOMMANDS
		{
			// Token: 0x04000783 RID: 1923
			SC_MINIMIZE = 61472,
			// Token: 0x04000784 RID: 1924
			SC_MAXIMIZE = 61488,
			// Token: 0x04000785 RID: 1925
			SC_MAXIMIZE2 = 61490,
			// Token: 0x04000786 RID: 1926
			SC_CLOSE = 61536,
			// Token: 0x04000787 RID: 1927
			SC_RESTORE = 61728,
			// Token: 0x04000788 RID: 1928
			SC_RESTORE2 = 61730,
			// Token: 0x04000789 RID: 1929
			SC_TASKLIST = 61744,
			// Token: 0x0400078A RID: 1930
			SC_SCREENSAVE = 61760,
			// Token: 0x0400078B RID: 1931
			SC_HOTKEY = 61776,
			// Token: 0x0400078C RID: 1932
			SC_DEFAULT = 61792,
			// Token: 0x0400078D RID: 1933
			SC_CONTEXTHELP = 61824
		}

		// Token: 0x020000C1 RID: 193
		[Flags]
		internal enum DCX
		{
			// Token: 0x0400078F RID: 1935
			DCX_CACHE = 2,
			// Token: 0x04000790 RID: 1936
			DCX_CLIPCHILDREN = 8,
			// Token: 0x04000791 RID: 1937
			DCX_CLIPSIBLINGS = 16,
			// Token: 0x04000792 RID: 1938
			DCX_EXCLUDERGN = 64,
			// Token: 0x04000793 RID: 1939
			DCX_EXCLUDEUPDATE = 256,
			// Token: 0x04000794 RID: 1940
			DCX_INTERSECTRGN = 128,
			// Token: 0x04000795 RID: 1941
			DCX_INTERSECTUPDATE = 512,
			// Token: 0x04000796 RID: 1942
			DCX_LOCKWINDOWUPDATE = 1024,
			// Token: 0x04000797 RID: 1943
			DCX_NORECOMPUTE = 1048576,
			// Token: 0x04000798 RID: 1944
			DCX_NORESETATTRS = 4,
			// Token: 0x04000799 RID: 1945
			DCX_PARENTCLIP = 32,
			// Token: 0x0400079A RID: 1946
			DCX_VALIDATE = 2097152,
			// Token: 0x0400079B RID: 1947
			DCX_WINDOW = 1
		}

		// Token: 0x020000C2 RID: 194
		public enum DWMNCRENDERINGPOLICY
		{
			// Token: 0x0400079D RID: 1949
			DWMNCRP_USEWINDOWSTYLE,
			// Token: 0x0400079E RID: 1950
			DWMNCRP_DISABLED,
			// Token: 0x0400079F RID: 1951
			DWMNCRP_ENABLED,
			// Token: 0x040007A0 RID: 1952
			DWMNCRP_LAST
		}

		// Token: 0x020000C3 RID: 195
		public enum DWMWINDOWATTRIBUTE
		{
			// Token: 0x040007A2 RID: 1954
			DWMWA_NCRENDERING_ENABLED = 1,
			// Token: 0x040007A3 RID: 1955
			DWMWA_NCRENDERING_POLICY,
			// Token: 0x040007A4 RID: 1956
			DWMWA_TRANSITIONS_FORCEDISABLED,
			// Token: 0x040007A5 RID: 1957
			DWMWA_ALLOW_NCPAINT,
			// Token: 0x040007A6 RID: 1958
			DWMWA_CAPTION_BUTTON_BOUNDS,
			// Token: 0x040007A7 RID: 1959
			DWMWA_NONCLIENT_RTL_LAYOUT,
			// Token: 0x040007A8 RID: 1960
			DWMWA_FORCE_ICONIC_REPRESENTATION,
			// Token: 0x040007A9 RID: 1961
			DWMWA_FLIP3D_POLICY,
			// Token: 0x040007AA RID: 1962
			DWMWA_EXTENDED_FRAME_BOUNDS,
			// Token: 0x040007AB RID: 1963
			DWMWA_LAST
		}

		// Token: 0x020000C4 RID: 196
		public enum NCHITTEST
		{
			// Token: 0x040007AD RID: 1965
			HTERROR = -2,
			// Token: 0x040007AE RID: 1966
			HTTRANSPARENT,
			// Token: 0x040007AF RID: 1967
			HTNOWHERE,
			// Token: 0x040007B0 RID: 1968
			HTCLIENT,
			// Token: 0x040007B1 RID: 1969
			HTCAPTION,
			// Token: 0x040007B2 RID: 1970
			HTSYSMENU,
			// Token: 0x040007B3 RID: 1971
			HTGROWBOX,
			// Token: 0x040007B4 RID: 1972
			HTMENU,
			// Token: 0x040007B5 RID: 1973
			HTHSCROLL,
			// Token: 0x040007B6 RID: 1974
			HTVSCROLL,
			// Token: 0x040007B7 RID: 1975
			HTMINBUTTON,
			// Token: 0x040007B8 RID: 1976
			HTMAXBUTTON,
			// Token: 0x040007B9 RID: 1977
			HTLEFT,
			// Token: 0x040007BA RID: 1978
			HTRIGHT,
			// Token: 0x040007BB RID: 1979
			HTTOP,
			// Token: 0x040007BC RID: 1980
			HTTOPLEFT,
			// Token: 0x040007BD RID: 1981
			HTTOPRIGHT,
			// Token: 0x040007BE RID: 1982
			HTBOTTOM,
			// Token: 0x040007BF RID: 1983
			HTBOTTOMLEFT,
			// Token: 0x040007C0 RID: 1984
			HTBOTTOMRIGHT,
			// Token: 0x040007C1 RID: 1985
			HTBORDER,
			// Token: 0x040007C2 RID: 1986
			HTOBJECT,
			// Token: 0x040007C3 RID: 1987
			HTCLOSE,
			// Token: 0x040007C4 RID: 1988
			HTHELP
		}

		// Token: 0x020000C5 RID: 197
		// (Invoke) Token: 0x06000EA6 RID: 3750
		internal delegate IntPtr q(IntPtr hwnd, int Msg, IntPtr wParam, IntPtr lParam);
	}
}
