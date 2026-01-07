using System;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000022 RID: 34
	[CLSCompliant(true)]
	public class EPFPageOptions : EngineObjectBase
	{
		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060000EC RID: 236 RVA: 0x000047C0 File Offset: 0x000037C0
		// (set) Token: 0x060000ED RID: 237 RVA: 0x000047D7 File Offset: 0x000037D7
		public virtual ImageFormat ImageFormat
		{
			get
			{
				return (ImageFormat)257;
			}
			set
			{
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060000EE RID: 238 RVA: 0x000047DC File Offset: 0x000037DC
		// (set) Token: 0x060000EF RID: 239 RVA: 0x000047EF File Offset: 0x000037EF
		public virtual PlaceHolderType PlaceHolderType
		{
			get
			{
				return (PlaceHolderType)0;
			}
			set
			{
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x060000F0 RID: 240 RVA: 0x000047F4 File Offset: 0x000037F4
		// (set) Token: 0x060000F1 RID: 241 RVA: 0x00004807 File Offset: 0x00003807
		public virtual ValueOptions ValueOptions
		{
			get
			{
				return (ValueOptions)0;
			}
			set
			{
			}
		}
	}
}
