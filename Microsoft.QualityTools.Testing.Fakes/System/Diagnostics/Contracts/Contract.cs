using System;

namespace System.Diagnostics.Contracts
{
	// Token: 0x02000005 RID: 5
	internal static class Contract
	{
		// Token: 0x06000004 RID: 4 RVA: 0x000020E8 File Offset: 0x000002E8
		[Conditional("DEBUG")]
		public static void EndContractBlock()
		{
		}

		// Token: 0x06000005 RID: 5 RVA: 0x000020EA File Offset: 0x000002EA
		[Conditional("DEBUG")]
		public static void Requires(bool condition)
		{
			if (!condition)
			{
				throw new Contract.ContractException();
			}
		}

		// Token: 0x06000006 RID: 6 RVA: 0x000020F5 File Offset: 0x000002F5
		[Conditional("DEBUG")]
		private static void Break()
		{
			if (!Debugger.IsAttached)
			{
				Debugger.Launch();
			}
			Debugger.Break();
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002109 File Offset: 0x00000309
		[Conditional("DEBUG")]
		public static void Requires(bool condition, string message)
		{
			if (!condition)
			{
				throw new Contract.ContractException(message);
			}
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002115 File Offset: 0x00000315
		[Conditional("DEBUG")]
		public static void Assert(bool condition)
		{
			if (!condition)
			{
				throw new Contract.ContractException();
			}
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002120 File Offset: 0x00000320
		[Conditional("DEBUG")]
		public static void Assert(bool condition, string message)
		{
			if (!condition)
			{
				throw new Contract.ContractException(message);
			}
		}

		// Token: 0x02000006 RID: 6
		[Serializable]
		private class ContractException : Exception
		{
			// Token: 0x0600000A RID: 10 RVA: 0x0000212C File Offset: 0x0000032C
			public ContractException()
			{
			}

			// Token: 0x0600000B RID: 11 RVA: 0x00002134 File Offset: 0x00000334
			public ContractException(string message) : base(message)
			{
			}
		}
	}
}
