using System;
using System.Collections;

namespace log4net.Util
{
	// Token: 0x020000EB RID: 235
	public sealed class NullDictionaryEnumerator : IDictionaryEnumerator, IEnumerator
	{
		// Token: 0x060006C8 RID: 1736 RVA: 0x00014AFA File Offset: 0x00013AFA
		private NullDictionaryEnumerator()
		{
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x060006C9 RID: 1737 RVA: 0x00014B02 File Offset: 0x00013B02
		public static NullDictionaryEnumerator Instance
		{
			get
			{
				return NullDictionaryEnumerator.s_instance;
			}
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x060006CA RID: 1738 RVA: 0x00014B09 File Offset: 0x00013B09
		public object Current
		{
			get
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x060006CB RID: 1739 RVA: 0x00014B10 File Offset: 0x00013B10
		public bool MoveNext()
		{
			return false;
		}

		// Token: 0x060006CC RID: 1740 RVA: 0x00014B13 File Offset: 0x00013B13
		public void Reset()
		{
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x060006CD RID: 1741 RVA: 0x00014B15 File Offset: 0x00013B15
		public object Key
		{
			get
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x060006CE RID: 1742 RVA: 0x00014B1C File Offset: 0x00013B1C
		public object Value
		{
			get
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x060006CF RID: 1743 RVA: 0x00014B23 File Offset: 0x00013B23
		public DictionaryEntry Entry
		{
			get
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x04000271 RID: 625
		private static readonly NullDictionaryEnumerator s_instance = new NullDictionaryEnumerator();
	}
}
