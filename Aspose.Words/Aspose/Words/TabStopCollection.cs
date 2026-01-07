using System;
using System.Diagnostics;
using Aspose.Words.NS012;
using Aspose.Words.NS013;

namespace Aspose.Words
{
	// Token: 0x02000671 RID: 1649
	[Serializable]
	public class TabStopCollection : i00026f, i000271, i000273
	{
		// Token: 0x06003FE5 RID: 16357 RVA: 0x00147CE8 File Offset: 0x00145EE8
		internal TabStopCollection()
		{
		}

		// Token: 0x06003FE6 RID: 16358 RVA: 0x00147CFC File Offset: 0x00145EFC
		bool i000273.Equals(i000273 rhs)
		{
			return this.Equals((TabStopCollection)rhs);
		}

		// Token: 0x06003FE7 RID: 16359 RVA: 0x00147D0C File Offset: 0x00145F0C
		internal bool Equals(TabStopCollection rhs)
		{
			if (this.mHasTolerances != rhs.mHasTolerances)
			{
				return false;
			}
			if (this.Count != rhs.Count)
			{
				return false;
			}
			for (int i = 0; i < this.Count; i++)
			{
				if (!this[i].Equals(rhs[i]))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x17000F42 RID: 3906
		// (get) Token: 0x06003FE8 RID: 16360 RVA: 0x00147D64 File Offset: 0x00145F64
		public int Count
		{
			get
			{
				return this.mItems.p000006;
			}
		}

		// Token: 0x17000F43 RID: 3907
		// (get) Token: 0x06003FE9 RID: 16361 RVA: 0x00147D74 File Offset: 0x00145F74
		// (set) Token: 0x06003FEA RID: 16362 RVA: 0x00147DB0 File Offset: 0x00145FB0
		internal bool HasTolerances
		{
			get
			{
				if (this.mHasTolerances)
				{
					return true;
				}
				for (int i = 0; i < this.Count; i++)
				{
					if (this[i].ToleranceTwips != 0)
					{
						return true;
					}
				}
				return false;
			}
			set
			{
				this.mHasTolerances = value;
			}
		}

		// Token: 0x17000F44 RID: 3908
		public TabStop this[int index]
		{
			get
			{
				return (TabStop)this.mItems.m00006b(index);
			}
		}

		// Token: 0x17000F45 RID: 3909
		public TabStop this[double position]
		{
			get
			{
				return this.GetByPositionTwips(c00026e.m00040b(position));
			}
		}

		// Token: 0x06003FED RID: 16365 RVA: 0x00147DE0 File Offset: 0x00145FE0
		internal TabStop GetByPositionTwips(int positionTwips)
		{
			return (TabStop)this.mItems.get_p000013(positionTwips);
		}

		// Token: 0x06003FEE RID: 16366 RVA: 0x00147DF4 File Offset: 0x00145FF4
		public void Clear()
		{
			this.mItems.m000064();
		}

		// Token: 0x06003FEF RID: 16367 RVA: 0x00147E04 File Offset: 0x00146004
		public double GetPositionByIndex(int index)
		{
			return c00026e.m000806(this.GetPositionTwipsByIndex(index));
		}

		// Token: 0x06003FF0 RID: 16368 RVA: 0x00147E14 File Offset: 0x00146014
		internal int GetPositionTwipsByIndex(int index)
		{
			return this.mItems.m00006c(index);
		}

		// Token: 0x06003FF1 RID: 16369 RVA: 0x00147E24 File Offset: 0x00146024
		public int GetIndexByPosition(double position)
		{
			return this.GetIndexByPositionTwips(c00026e.m00040b(position));
		}

		// Token: 0x06003FF2 RID: 16370 RVA: 0x00147E34 File Offset: 0x00146034
		internal int GetIndexByPositionTwips(int positionTwips)
		{
			return this.mItems.m00006d(positionTwips);
		}

		// Token: 0x06003FF3 RID: 16371 RVA: 0x00147E44 File Offset: 0x00146044
		public void Add(TabStop tabStop)
		{
			if (tabStop == null)
			{
				throw new ArgumentNullException("tabStop");
			}
			this.mItems.set_p000013(tabStop.PositionTwips, tabStop);
		}

		// Token: 0x06003FF4 RID: 16372 RVA: 0x00147E68 File Offset: 0x00146068
		public void Add(double position, TabAlignment alignment, TabLeader leader)
		{
			this.Add(new TabStop(position, alignment, leader));
		}

		// Token: 0x06003FF5 RID: 16373 RVA: 0x00147E78 File Offset: 0x00146078
		public void RemoveByPosition(double position)
		{
			this.RemoveByPositionTwips(c00026e.m00040b(position));
		}

		// Token: 0x06003FF6 RID: 16374 RVA: 0x00147E88 File Offset: 0x00146088
		internal void RemoveByPositionTwips(int positionTwips)
		{
			this.mItems.m000071(positionTwips);
		}

		// Token: 0x06003FF7 RID: 16375 RVA: 0x00147E98 File Offset: 0x00146098
		public void RemoveByIndex(int index)
		{
			this.mItems.m000070(index);
		}

		// Token: 0x06003FF8 RID: 16376 RVA: 0x00147EA8 File Offset: 0x001460A8
		public TabStop After(double position)
		{
			int num = c00026e.m00040b(position);
			for (int i = 0; i < this.Count; i++)
			{
				if (this.GetPositionTwipsByIndex(i) > num)
				{
					TabStop tabStop = this[i];
					if (tabStop.Alignment != TabAlignment.Bar)
					{
						return tabStop;
					}
				}
			}
			return null;
		}

		// Token: 0x06003FF9 RID: 16377 RVA: 0x00147EEC File Offset: 0x001460EC
		public TabStop Before(double position)
		{
			int num = c00026e.m00040b(position);
			for (int i = this.Count - 1; i >= 0; i--)
			{
				if (this.GetPositionTwipsByIndex(i) < num)
				{
					TabStop tabStop = this[i];
					if (tabStop.Alignment != TabAlignment.Bar)
					{
						return tabStop;
					}
				}
			}
			return null;
		}

		// Token: 0x06003FFA RID: 16378 RVA: 0x00147F34 File Offset: 0x00146134
		internal float[] GetBarTabPositions()
		{
			int num = 0;
			for (int i = 0; i < this.Count; i++)
			{
				if (this[i].Alignment == TabAlignment.Bar)
				{
					num++;
				}
			}
			float[] array = new float[num];
			int num2 = 0;
			for (int j = 0; j < this.Count; j++)
			{
				if (this[j].Alignment == TabAlignment.Bar)
				{
					array[num2] = (float)this[j].Position;
					num2++;
				}
			}
			return array;
		}

		// Token: 0x06003FFB RID: 16379 RVA: 0x00147FAC File Offset: 0x001461AC
		bool i00026f.m000813()
		{
			return false;
		}

		// Token: 0x06003FFC RID: 16380 RVA: 0x00147FB0 File Offset: 0x001461B0
		i00026f i00026f.m0000f3()
		{
			TabStopCollection tabStopCollection = (TabStopCollection)base.MemberwiseClone();
			tabStopCollection.mItems = new c00002f();
			for (int i = 0; i < this.Count; i++)
			{
				tabStopCollection.mItems.m000063(this.GetPositionTwipsByIndex(i), this[i].Clone());
			}
			return tabStopCollection;
		}

		// Token: 0x06003FFD RID: 16381 RVA: 0x00148004 File Offset: 0x00146204
		i000271 i000271.m000814(i000271 parentAttr)
		{
			TabStopCollection tabStopCollection;
			if (parentAttr != null)
			{
				tabStopCollection = (TabStopCollection)parentAttr.m0000f3();
			}
			else
			{
				tabStopCollection = new TabStopCollection();
			}
			for (int i = 0; i < this.Count; i++)
			{
				TabStop tabStop = this[i];
				int positionTwipsByIndex = this.GetPositionTwipsByIndex(i);
				if (tabStop.IsClear)
				{
					tabStopCollection.RemoveByPositionTwips(positionTwipsByIndex);
				}
				else
				{
					tabStopCollection.Add(tabStop.Clone());
				}
			}
			return tabStopCollection;
		}

		// Token: 0x06003FFE RID: 16382 RVA: 0x00148068 File Offset: 0x00146268
		void i000271.m0006f0(i000271 parentAttr)
		{
			TabStopCollection tabStopCollection = (TabStopCollection)parentAttr;
			for (int i = 0; i < tabStopCollection.Count; i++)
			{
				TabStop tabStop = tabStopCollection[i];
				int indexByPosition = this.GetIndexByPosition(tabStop.Position);
				if (indexByPosition >= 0)
				{
					TabStop tabStop2 = this[indexByPosition];
					if (tabStop2.Equals(tabStop))
					{
						this.RemoveByIndex(indexByPosition);
					}
				}
				else
				{
					this.Add(tabStop.Position, TabAlignment.Clear, TabLeader.None);
				}
			}
		}

		// Token: 0x06003FFF RID: 16383 RVA: 0x001480D0 File Offset: 0x001462D0
		[Conditional("ASPOSE_EDITOR")]
		private void edSet(bool isNotify, params object[] args)
		{
		}

		// Token: 0x04002E54 RID: 11860
		private c00002f mItems = new c00002f();

		// Token: 0x04002E55 RID: 11861
		private bool mHasTolerances;
	}
}
