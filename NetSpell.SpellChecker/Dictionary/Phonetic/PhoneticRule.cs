using System;

namespace NetSpell.SpellChecker.Dictionary.Phonetic
{
	// Token: 0x02000019 RID: 25
	public class PhoneticRule
	{
		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000130 RID: 304 RVA: 0x0000735C File Offset: 0x0000635C
		// (set) Token: 0x06000131 RID: 305 RVA: 0x00007370 File Offset: 0x00006370
		public bool BeginningOnly
		{
			get
			{
				return this._BeginningOnly;
			}
			set
			{
				this._BeginningOnly = value;
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000132 RID: 306 RVA: 0x00007384 File Offset: 0x00006384
		public int[] Condition
		{
			get
			{
				return this._Condition;
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000133 RID: 307 RVA: 0x00007398 File Offset: 0x00006398
		// (set) Token: 0x06000134 RID: 308 RVA: 0x000073AC File Offset: 0x000063AC
		public int ConditionCount
		{
			get
			{
				return this._ConditionCount;
			}
			set
			{
				this._ConditionCount = value;
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000135 RID: 309 RVA: 0x000073C0 File Offset: 0x000063C0
		// (set) Token: 0x06000136 RID: 310 RVA: 0x000073D4 File Offset: 0x000063D4
		public int ConsumeCount
		{
			get
			{
				return this._ConsumeCount;
			}
			set
			{
				this._ConsumeCount = value;
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000137 RID: 311 RVA: 0x000073E8 File Offset: 0x000063E8
		// (set) Token: 0x06000138 RID: 312 RVA: 0x000073FC File Offset: 0x000063FC
		public bool EndOnly
		{
			get
			{
				return this._EndOnly;
			}
			set
			{
				this._EndOnly = value;
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000139 RID: 313 RVA: 0x00007410 File Offset: 0x00006410
		// (set) Token: 0x0600013A RID: 314 RVA: 0x00007424 File Offset: 0x00006424
		public int Priority
		{
			get
			{
				return this._Priority;
			}
			set
			{
				this._Priority = value;
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x0600013B RID: 315 RVA: 0x00007438 File Offset: 0x00006438
		// (set) Token: 0x0600013C RID: 316 RVA: 0x0000744C File Offset: 0x0000644C
		public bool ReplaceMode
		{
			get
			{
				return this._ReplaceMode;
			}
			set
			{
				this._ReplaceMode = value;
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x0600013D RID: 317 RVA: 0x00007460 File Offset: 0x00006460
		// (set) Token: 0x0600013E RID: 318 RVA: 0x00007474 File Offset: 0x00006474
		public string ReplaceString
		{
			get
			{
				return this._ReplaceString;
			}
			set
			{
				this._ReplaceString = value;
			}
		}

		// Token: 0x04000059 RID: 89
		private bool _BeginningOnly;

		// Token: 0x0400005A RID: 90
		private int[] _Condition = new int[256];

		// Token: 0x0400005B RID: 91
		private int _ConditionCount = 0;

		// Token: 0x0400005C RID: 92
		private int _ConsumeCount;

		// Token: 0x0400005D RID: 93
		private bool _EndOnly;

		// Token: 0x0400005E RID: 94
		private int _Priority;

		// Token: 0x0400005F RID: 95
		private bool _ReplaceMode = false;

		// Token: 0x04000060 RID: 96
		private string _ReplaceString;
	}
}
