using System;
using System.Diagnostics;
using Aspose.ReSharperValueAnalysis;
using Aspose.Words.NS076;

namespace Aspose.Words.NS013
{
	// Token: 0x020001CD RID: 461
	internal class c000305
	{
		// Token: 0x06001162 RID: 4450 RVA: 0x00041164 File Offset: 0x0003F364
		private c000305()
		{
		}

		// Token: 0x06001163 RID: 4451 RVA: 0x0004116C File Offset: 0x0003F36C
		[Conditional("DEBUG")]
		[DebuggerStepThrough]
		[Conditional("TEST")]
		public static void m0009b6(bool p0)
		{
			DefaultTraceListener defaultTraceListener = c000305.p00025e["Default"] as DefaultTraceListener;
			if (defaultTraceListener != null)
			{
				defaultTraceListener.AssertUiEnabled = p0;
			}
		}

		// Token: 0x06001164 RID: 4452 RVA: 0x00041198 File Offset: 0x0003F398
		[DebuggerStepThrough]
		[Conditional("DEBUG")]
		[Conditional("TEST")]
		public static void m0009b7(bool p0)
		{
			c000305.f000fba = p0;
		}

		// Token: 0x06001165 RID: 4453 RVA: 0x000411A0 File Offset: 0x0003F3A0
		[Conditional("TEST")]
		[DebuggerStepThrough]
		[Conditional("DEBUG")]
		public static void m0009b8(bool p0)
		{
			c000305.f000fbb = p0;
		}

		// Token: 0x06001166 RID: 4454 RVA: 0x000411A8 File Offset: 0x0003F3A8
		[Conditional("TEST")]
		[DebuggerStepThrough]
		[Conditional("DEBUG")]
		public static void m0009b9()
		{
		}

		// Token: 0x06001167 RID: 4455 RVA: 0x000411AC File Offset: 0x0003F3AC
		[Conditional("DEBUG")]
		[AssertionMethod]
		[Conditional("TEST")]
		[DebuggerStepThrough]
		public static void m0009ba([AssertionCondition(enum000694.f001dc0)] bool p0)
		{
		}

		// Token: 0x06001168 RID: 4456 RVA: 0x000411B0 File Offset: 0x0003F3B0
		[Conditional("TEST")]
		[AssertionMethod]
		[Conditional("DEBUG")]
		[DebuggerStepThrough]
		public static void m0009ba([AssertionCondition(enum000694.f001dc0)] bool p0, string p1)
		{
		}

		// Token: 0x06001169 RID: 4457 RVA: 0x000411B4 File Offset: 0x0003F3B4
		[Conditional("TEST")]
		[Conditional("DEBUG")]
		[AssertionMethod]
		[DebuggerStepThrough]
		public static void m0009ba([AssertionCondition(enum000694.f001dc0)] bool p0, string p1, string p2)
		{
			if (!p0)
			{
				if (c000305.f000fbb)
				{
					throw new InvalidOperationException(new StackTrace(0, true).ToString());
				}
				if (c000305.f000fba)
				{
					Debugger.Break();
				}
			}
		}

		// Token: 0x0600116A RID: 4458 RVA: 0x000411E0 File Offset: 0x0003F3E0
		[DebuggerStepThrough]
		[Conditional("TEST")]
		[Conditional("DEBUG")]
		public static void m0009bb(string p0)
		{
		}

		// Token: 0x0600116B RID: 4459 RVA: 0x000411E4 File Offset: 0x0003F3E4
		[Conditional("DEBUG")]
		[Conditional("TEST")]
		[DebuggerStepThrough]
		public static void m0009bb(string p0, string p1)
		{
		}

		// Token: 0x0600116C RID: 4460 RVA: 0x000411E8 File Offset: 0x0003F3E8
		[DebuggerStepThrough]
		[Conditional("TEST")]
		[Conditional("DEBUG")]
		public static void m000006(string p0)
		{
		}

		// Token: 0x0600116D RID: 4461 RVA: 0x000411EC File Offset: 0x0003F3EC
		[Conditional("TEST")]
		[Conditional("DEBUG")]
		[DebuggerStepThrough]
		public static void m000006(object p0)
		{
		}

		// Token: 0x0600116E RID: 4462 RVA: 0x000411F0 File Offset: 0x0003F3F0
		[DebuggerStepThrough]
		[Conditional("TEST")]
		[Conditional("DEBUG")]
		public static void m000006(string p0, string p1)
		{
		}

		// Token: 0x0600116F RID: 4463 RVA: 0x000411F4 File Offset: 0x0003F3F4
		[Conditional("TEST")]
		[Conditional("DEBUG")]
		[DebuggerStepThrough]
		public static void m000006(object p0, string p1)
		{
		}

		// Token: 0x06001170 RID: 4464 RVA: 0x000411F8 File Offset: 0x0003F3F8
		[Conditional("DEBUG")]
		[Conditional("TEST")]
		[DebuggerStepThrough]
		public static void m0009bc(bool p0, string p1)
		{
		}

		// Token: 0x06001171 RID: 4465 RVA: 0x000411FC File Offset: 0x0003F3FC
		[DebuggerStepThrough]
		[Conditional("TEST")]
		[Conditional("DEBUG")]
		public static void m0009bc(bool p0, object p1)
		{
		}

		// Token: 0x06001172 RID: 4466 RVA: 0x00041200 File Offset: 0x0003F400
		[Conditional("TEST")]
		[Conditional("DEBUG")]
		[DebuggerStepThrough]
		public static void m0009bc(bool p0, string p1, string p2)
		{
		}

		// Token: 0x06001173 RID: 4467 RVA: 0x00041204 File Offset: 0x0003F404
		[Conditional("DEBUG")]
		[Conditional("TEST")]
		[DebuggerStepThrough]
		public static void m0009bc(bool p0, object p1, string p2)
		{
		}

		// Token: 0x06001174 RID: 4468 RVA: 0x00041208 File Offset: 0x0003F408
		[Conditional("TEST")]
		[DebuggerStepThrough]
		[Conditional("DEBUG")]
		public static void m0007c7(string p0)
		{
		}

		// Token: 0x06001175 RID: 4469 RVA: 0x0004120C File Offset: 0x0003F40C
		[Conditional("TEST")]
		[Conditional("DEBUG")]
		[DebuggerStepThrough]
		public static void m0007c7(object p0)
		{
		}

		// Token: 0x06001176 RID: 4470 RVA: 0x00041210 File Offset: 0x0003F410
		[Conditional("TEST")]
		[Conditional("DEBUG")]
		[DebuggerStepThrough]
		public static void m0007c7(string p0, string p1)
		{
		}

		// Token: 0x06001177 RID: 4471 RVA: 0x00041214 File Offset: 0x0003F414
		[Conditional("TEST")]
		[Conditional("DEBUG")]
		[DebuggerStepThrough]
		public static void m0007c7(object p0, string p1)
		{
		}

		// Token: 0x06001178 RID: 4472 RVA: 0x00041218 File Offset: 0x0003F418
		[Conditional("TEST")]
		[Conditional("DEBUG")]
		[DebuggerStepThrough]
		public static void m0009bd(bool p0, string p1)
		{
		}

		// Token: 0x06001179 RID: 4473 RVA: 0x0004121C File Offset: 0x0003F41C
		[Conditional("DEBUG")]
		[Conditional("TEST")]
		[DebuggerStepThrough]
		public static void m0009bd(bool p0, object p1)
		{
		}

		// Token: 0x0600117A RID: 4474 RVA: 0x00041220 File Offset: 0x0003F420
		[Conditional("TEST")]
		[DebuggerStepThrough]
		[Conditional("DEBUG")]
		public static void m0009bd(bool p0, string p1, string p2)
		{
		}

		// Token: 0x0600117B RID: 4475 RVA: 0x00041224 File Offset: 0x0003F424
		[DebuggerStepThrough]
		[Conditional("TEST")]
		[Conditional("DEBUG")]
		public static void m0009bd(bool p0, object p1, string p2)
		{
		}

		// Token: 0x0600117C RID: 4476 RVA: 0x00041228 File Offset: 0x0003F428
		[DebuggerStepThrough]
		[Conditional("TEST")]
		[Conditional("DEBUG")]
		public static void m000011()
		{
		}

		// Token: 0x0600117D RID: 4477 RVA: 0x0004122C File Offset: 0x0003F42C
		[Conditional("DEBUG")]
		[DebuggerStepThrough]
		[Conditional("TEST")]
		public static void m00019d()
		{
		}

		// Token: 0x0600117E RID: 4478 RVA: 0x00041230 File Offset: 0x0003F430
		[Conditional("DEBUG")]
		[Conditional("TEST")]
		[DebuggerStepThrough]
		public static void m0009be()
		{
		}

		// Token: 0x0600117F RID: 4479 RVA: 0x00041234 File Offset: 0x0003F434
		[Conditional("DEBUG")]
		[DebuggerStepThrough]
		[Conditional("TEST")]
		public static void m0009bf()
		{
		}

		// Token: 0x170004B0 RID: 1200
		// (get) Token: 0x06001180 RID: 4480 RVA: 0x00041238 File Offset: 0x0003F438
		// (set) Token: 0x06001181 RID: 4481 RVA: 0x00041240 File Offset: 0x0003F440
		public static int p00025c
		{
			[DebuggerStepThrough]
			get
			{
				return Debug.IndentLevel;
			}
			[DebuggerStepThrough]
			set
			{
				Debug.IndentLevel = value;
			}
		}

		// Token: 0x170004B1 RID: 1201
		// (get) Token: 0x06001182 RID: 4482 RVA: 0x00041248 File Offset: 0x0003F448
		// (set) Token: 0x06001183 RID: 4483 RVA: 0x00041250 File Offset: 0x0003F450
		public static int p00025d
		{
			[DebuggerStepThrough]
			get
			{
				return Debug.IndentSize;
			}
			[DebuggerStepThrough]
			set
			{
				Debug.IndentSize = value;
			}
		}

		// Token: 0x170004B2 RID: 1202
		// (get) Token: 0x06001184 RID: 4484 RVA: 0x00041258 File Offset: 0x0003F458
		public static TraceListenerCollection p00025e
		{
			[DebuggerStepThrough]
			get
			{
				return Debug.Listeners;
			}
		}

		// Token: 0x170004B3 RID: 1203
		// (get) Token: 0x06001185 RID: 4485 RVA: 0x00041260 File Offset: 0x0003F460
		// (set) Token: 0x06001186 RID: 4486 RVA: 0x00041268 File Offset: 0x0003F468
		public static bool p00025f
		{
			[DebuggerStepThrough]
			get
			{
				return Debug.AutoFlush;
			}
			[DebuggerStepThrough]
			set
			{
				Debug.AutoFlush = value;
			}
		}

		// Token: 0x06001187 RID: 4487 RVA: 0x00041270 File Offset: 0x0003F470
		[Conditional("DEBUG")]
		[Conditional("TEST")]
		[DebuggerStepThrough]
		public static void m0009c0()
		{
			Debugger.Break();
		}

		// Token: 0x04000F61 RID: 3937
		private static bool f000fba;

		// Token: 0x04000F62 RID: 3938
		private static bool f000fbb;
	}
}
