using System;
using System.Collections;
using log4net.Util;

namespace log4net
{
	// Token: 0x02000041 RID: 65
	public sealed class NDC
	{
		// Token: 0x0600019E RID: 414 RVA: 0x000050A0 File Offset: 0x000040A0
		private NDC()
		{
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x0600019F RID: 415 RVA: 0x000050A8 File Offset: 0x000040A8
		public static int Depth
		{
			get
			{
				return ThreadContext.Stacks["NDC"].Count;
			}
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x000050BE File Offset: 0x000040BE
		public static void Clear()
		{
			ThreadContext.Stacks["NDC"].Clear();
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x000050D4 File Offset: 0x000040D4
		public static Stack CloneStack()
		{
			return ThreadContext.Stacks["NDC"].InternalStack;
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x000050EA File Offset: 0x000040EA
		public static void Inherit(Stack stack)
		{
			ThreadContext.Stacks["NDC"].InternalStack = stack;
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x00005101 File Offset: 0x00004101
		public static string Pop()
		{
			return ThreadContext.Stacks["NDC"].Pop();
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x00005117 File Offset: 0x00004117
		public static IDisposable Push(string message)
		{
			return ThreadContext.Stacks["NDC"].Push(message);
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x0000512E File Offset: 0x0000412E
		public static void Remove()
		{
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x00005130 File Offset: 0x00004130
		public static void SetMaxDepth(int maxDepth)
		{
			if (maxDepth >= 0)
			{
				ThreadContextStack threadContextStack = ThreadContext.Stacks["NDC"];
				if (maxDepth == 0)
				{
					threadContextStack.Clear();
					return;
				}
				while (threadContextStack.Count > maxDepth)
				{
					threadContextStack.Pop();
				}
			}
		}
	}
}
