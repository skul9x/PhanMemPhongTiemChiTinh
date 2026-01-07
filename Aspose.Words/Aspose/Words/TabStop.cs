using System;
using System.Diagnostics;
using Aspose.Words.NS013;

namespace Aspose.Words
{
	// Token: 0x02000670 RID: 1648
	[Serializable]
	public class TabStop
	{
		// Token: 0x06003FD2 RID: 16338 RVA: 0x00147BB8 File Offset: 0x00145DB8
		internal TabStop()
		{
		}

		// Token: 0x06003FD3 RID: 16339 RVA: 0x00147BC0 File Offset: 0x00145DC0
		public TabStop(double position) : this(position, TabAlignment.Left, TabLeader.None)
		{
		}

		// Token: 0x06003FD4 RID: 16340 RVA: 0x00147BCC File Offset: 0x00145DCC
		public TabStop(double position, TabAlignment alignment, TabLeader leader) : this(c00026e.m00040b(position), alignment, leader)
		{
		}

		// Token: 0x06003FD5 RID: 16341 RVA: 0x00147BDC File Offset: 0x00145DDC
		internal TabStop(int positionTwips, TabAlignment alignment, TabLeader leader)
		{
			this.mPositionTwips = positionTwips;
			this.mAlignment = alignment;
			this.mLeader = leader;
		}

		// Token: 0x06003FD6 RID: 16342 RVA: 0x00147BFC File Offset: 0x00145DFC
		internal TabStop Clone()
		{
			return (TabStop)base.MemberwiseClone();
		}

		// Token: 0x06003FD7 RID: 16343 RVA: 0x00147C0C File Offset: 0x00145E0C
		internal bool Equals(TabStop rhs)
		{
			return this.mPositionTwips == rhs.mPositionTwips && this.mAlignment == rhs.mAlignment && this.mLeader == rhs.mLeader && this.mToleranceTwips == rhs.mToleranceTwips && this.mUndocumented40 == rhs.mUndocumented40;
		}

		// Token: 0x17000F3B RID: 3899
		// (get) Token: 0x06003FD8 RID: 16344 RVA: 0x00147C64 File Offset: 0x00145E64
		public double Position
		{
			get
			{
				return c00026e.m000806(this.mPositionTwips);
			}
		}

		// Token: 0x17000F3C RID: 3900
		// (get) Token: 0x06003FD9 RID: 16345 RVA: 0x00147C74 File Offset: 0x00145E74
		// (set) Token: 0x06003FDA RID: 16346 RVA: 0x00147C7C File Offset: 0x00145E7C
		public TabAlignment Alignment
		{
			get
			{
				return this.mAlignment;
			}
			set
			{
				this.mAlignment = value;
			}
		}

		// Token: 0x17000F3D RID: 3901
		// (get) Token: 0x06003FDB RID: 16347 RVA: 0x00147C88 File Offset: 0x00145E88
		// (set) Token: 0x06003FDC RID: 16348 RVA: 0x00147C90 File Offset: 0x00145E90
		public TabLeader Leader
		{
			get
			{
				return this.mLeader;
			}
			set
			{
				this.mLeader = value;
			}
		}

		// Token: 0x17000F3E RID: 3902
		// (get) Token: 0x06003FDD RID: 16349 RVA: 0x00147C9C File Offset: 0x00145E9C
		public bool IsClear
		{
			get
			{
				return this.mAlignment == TabAlignment.Clear;
			}
		}

		// Token: 0x17000F3F RID: 3903
		// (get) Token: 0x06003FDE RID: 16350 RVA: 0x00147CA8 File Offset: 0x00145EA8
		// (set) Token: 0x06003FDF RID: 16351 RVA: 0x00147CB0 File Offset: 0x00145EB0
		internal int PositionTwips
		{
			get
			{
				return this.mPositionTwips;
			}
			set
			{
				this.mPositionTwips = value;
			}
		}

		// Token: 0x17000F40 RID: 3904
		// (get) Token: 0x06003FE0 RID: 16352 RVA: 0x00147CBC File Offset: 0x00145EBC
		// (set) Token: 0x06003FE1 RID: 16353 RVA: 0x00147CC4 File Offset: 0x00145EC4
		internal int ToleranceTwips
		{
			get
			{
				return this.mToleranceTwips;
			}
			set
			{
				this.mToleranceTwips = value;
			}
		}

		// Token: 0x17000F41 RID: 3905
		// (get) Token: 0x06003FE2 RID: 16354 RVA: 0x00147CD0 File Offset: 0x00145ED0
		// (set) Token: 0x06003FE3 RID: 16355 RVA: 0x00147CD8 File Offset: 0x00145ED8
		internal bool Undocumented40
		{
			get
			{
				return this.mUndocumented40;
			}
			set
			{
				this.mUndocumented40 = value;
			}
		}

		// Token: 0x06003FE4 RID: 16356 RVA: 0x00147CE4 File Offset: 0x00145EE4
		[Conditional("ASPOSE_EDITOR")]
		private void edSet(bool isNotify, params object[] args)
		{
		}

		// Token: 0x04002E4F RID: 11855
		private int mPositionTwips;

		// Token: 0x04002E50 RID: 11856
		private TabAlignment mAlignment;

		// Token: 0x04002E51 RID: 11857
		private TabLeader mLeader;

		// Token: 0x04002E52 RID: 11858
		private int mToleranceTwips;

		// Token: 0x04002E53 RID: 11859
		private bool mUndocumented40;
	}
}
