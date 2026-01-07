using System;

namespace System.Windows.Forms
{
	// Token: 0x020002B9 RID: 697
	internal class LabelImageIndexer : ImageList.Indexer
	{
		// Token: 0x06002B10 RID: 11024 RVA: 0x000C1FBC File Offset: 0x000C01BC
		public LabelImageIndexer(Label owner)
		{
			this.owner = owner;
		}

		// Token: 0x17000A18 RID: 2584
		// (get) Token: 0x06002B11 RID: 11025 RVA: 0x000C1FD2 File Offset: 0x000C01D2
		// (set) Token: 0x06002B12 RID: 11026 RVA: 0x000070A6 File Offset: 0x000052A6
		public override ImageList ImageList
		{
			get
			{
				if (this.owner != null)
				{
					return this.owner.ImageList;
				}
				return null;
			}
			set
			{
			}
		}

		// Token: 0x17000A19 RID: 2585
		// (get) Token: 0x06002B13 RID: 11027 RVA: 0x000C1FE9 File Offset: 0x000C01E9
		// (set) Token: 0x06002B14 RID: 11028 RVA: 0x000C1FF1 File Offset: 0x000C01F1
		public override string Key
		{
			get
			{
				return base.Key;
			}
			set
			{
				base.Key = value;
				this.useIntegerIndex = false;
			}
		}

		// Token: 0x17000A1A RID: 2586
		// (get) Token: 0x06002B15 RID: 11029 RVA: 0x000C2001 File Offset: 0x000C0201
		// (set) Token: 0x06002B16 RID: 11030 RVA: 0x000C2009 File Offset: 0x000C0209
		public override int Index
		{
			get
			{
				return base.Index;
			}
			set
			{
				base.Index = value;
				this.useIntegerIndex = true;
			}
		}

		// Token: 0x17000A1B RID: 2587
		// (get) Token: 0x06002B17 RID: 11031 RVA: 0x000C201C File Offset: 0x000C021C
		public override int ActualIndex
		{
			get
			{
				if (this.useIntegerIndex)
				{
					if (this.Index >= this.ImageList.Images.Count)
					{
						return this.ImageList.Images.Count - 1;
					}
					return this.Index;
				}
				else
				{
					if (this.ImageList != null)
					{
						return this.ImageList.Images.IndexOfKey(this.Key);
					}
					return -1;
				}
			}
		}

		// Token: 0x04001217 RID: 4631
		private Label owner;

		// Token: 0x04001218 RID: 4632
		private bool useIntegerIndex = true;
	}
}
