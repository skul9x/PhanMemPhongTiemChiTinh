using System;
using System.Globalization;

namespace System.Windows.Forms
{
	// Token: 0x020003E3 RID: 995
	internal class MergeHistoryItem
	{
		// Token: 0x060043C9 RID: 17353 RVA: 0x0011EC4F File Offset: 0x0011CE4F
		public MergeHistoryItem(MergeAction mergeAction)
		{
			this.mergeAction = mergeAction;
		}

		// Token: 0x1700108B RID: 4235
		// (get) Token: 0x060043CA RID: 17354 RVA: 0x0011EC6C File Offset: 0x0011CE6C
		public MergeAction MergeAction
		{
			get
			{
				return this.mergeAction;
			}
		}

		// Token: 0x1700108C RID: 4236
		// (get) Token: 0x060043CB RID: 17355 RVA: 0x0011EC74 File Offset: 0x0011CE74
		// (set) Token: 0x060043CC RID: 17356 RVA: 0x0011EC7C File Offset: 0x0011CE7C
		public ToolStripItem TargetItem
		{
			get
			{
				return this.targetItem;
			}
			set
			{
				this.targetItem = value;
			}
		}

		// Token: 0x1700108D RID: 4237
		// (get) Token: 0x060043CD RID: 17357 RVA: 0x0011EC85 File Offset: 0x0011CE85
		// (set) Token: 0x060043CE RID: 17358 RVA: 0x0011EC8D File Offset: 0x0011CE8D
		public int Index
		{
			get
			{
				return this.index;
			}
			set
			{
				this.index = value;
			}
		}

		// Token: 0x1700108E RID: 4238
		// (get) Token: 0x060043CF RID: 17359 RVA: 0x0011EC96 File Offset: 0x0011CE96
		// (set) Token: 0x060043D0 RID: 17360 RVA: 0x0011EC9E File Offset: 0x0011CE9E
		public int PreviousIndex
		{
			get
			{
				return this.previousIndex;
			}
			set
			{
				this.previousIndex = value;
			}
		}

		// Token: 0x1700108F RID: 4239
		// (get) Token: 0x060043D1 RID: 17361 RVA: 0x0011ECA7 File Offset: 0x0011CEA7
		// (set) Token: 0x060043D2 RID: 17362 RVA: 0x0011ECAF File Offset: 0x0011CEAF
		public ToolStripItemCollection PreviousIndexCollection
		{
			get
			{
				return this.previousIndexCollection;
			}
			set
			{
				this.previousIndexCollection = value;
			}
		}

		// Token: 0x17001090 RID: 4240
		// (get) Token: 0x060043D3 RID: 17363 RVA: 0x0011ECB8 File Offset: 0x0011CEB8
		// (set) Token: 0x060043D4 RID: 17364 RVA: 0x0011ECC0 File Offset: 0x0011CEC0
		public ToolStripItemCollection IndexCollection
		{
			get
			{
				return this.indexCollection;
			}
			set
			{
				this.indexCollection = value;
			}
		}

		// Token: 0x060043D5 RID: 17365 RVA: 0x0011ECCC File Offset: 0x0011CECC
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"MergeAction: ",
				this.mergeAction.ToString(),
				" | TargetItem: ",
				(this.TargetItem == null) ? "null" : this.TargetItem.Text,
				" Index: ",
				this.index.ToString(CultureInfo.CurrentCulture)
			});
		}

		// Token: 0x040025E9 RID: 9705
		private MergeAction mergeAction;

		// Token: 0x040025EA RID: 9706
		private ToolStripItem targetItem;

		// Token: 0x040025EB RID: 9707
		private int index = -1;

		// Token: 0x040025EC RID: 9708
		private int previousIndex = -1;

		// Token: 0x040025ED RID: 9709
		private ToolStripItemCollection previousIndexCollection;

		// Token: 0x040025EE RID: 9710
		private ToolStripItemCollection indexCollection;
	}
}
