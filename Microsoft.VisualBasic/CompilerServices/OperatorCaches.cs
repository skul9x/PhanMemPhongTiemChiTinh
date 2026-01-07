using System;

namespace Microsoft.VisualBasic.CompilerServices
{
	// Token: 0x02000068 RID: 104
	internal class OperatorCaches
	{
		// Token: 0x0600032E RID: 814 RVA: 0x00011DB0 File Offset: 0x00010DB0
		private OperatorCaches()
		{
		}

		// Token: 0x04000234 RID: 564
		internal static readonly OperatorCaches.FixedList ConversionCache = new OperatorCaches.FixedList();

		// Token: 0x04000235 RID: 565
		internal static readonly OperatorCaches.FixedExistanceList UnconvertibleTypeCache = new OperatorCaches.FixedExistanceList();

		// Token: 0x0200006A RID: 106
		internal sealed class FixedList
		{
			// Token: 0x06000330 RID: 816 RVA: 0x00011DD0 File Offset: 0x00010DD0
			internal FixedList() : this(50)
			{
			}

			// Token: 0x06000331 RID: 817 RVA: 0x00011DDC File Offset: 0x00010DDC
			internal FixedList(int Size)
			{
				this.m_Size = Size;
				checked
				{
					this.m_List = new OperatorCaches.FixedList.Entry[this.m_Size - 1 + 1];
					int num = 0;
					int num2 = this.m_Size - 2;
					for (int i = num; i <= num2; i++)
					{
						this.m_List[i].Next = i + 1;
					}
					for (int j = this.m_Size - 1; j >= 1; j += -1)
					{
						this.m_List[j].Previous = j - 1;
					}
					this.m_List[0].Previous = this.m_Size - 1;
					this.m_Last = this.m_Size - 1;
				}
			}

			// Token: 0x06000332 RID: 818 RVA: 0x00011E84 File Offset: 0x00010E84
			private void MoveToFront(int Item)
			{
				if (Item == this.m_First)
				{
					return;
				}
				int next = this.m_List[Item].Next;
				int previous = this.m_List[Item].Previous;
				this.m_List[previous].Next = next;
				this.m_List[next].Previous = previous;
				this.m_List[this.m_First].Previous = Item;
				this.m_List[this.m_Last].Next = Item;
				this.m_List[Item].Next = this.m_First;
				this.m_List[Item].Previous = this.m_Last;
				this.m_First = Item;
			}

			// Token: 0x06000333 RID: 819 RVA: 0x00011F48 File Offset: 0x00010F48
			internal void Insert(Type TargetType, Type SourceType, ConversionResolution.ConversionClass Classification, Symbols.Method OperatorMethod)
			{
				checked
				{
					if (this.m_Count < this.m_Size)
					{
						this.m_Count++;
					}
					int last = this.m_Last;
					this.m_First = last;
					this.m_Last = this.m_List[this.m_Last].Previous;
					this.m_List[last].TargetType = TargetType;
					this.m_List[last].SourceType = SourceType;
					this.m_List[last].Classification = Classification;
					this.m_List[last].OperatorMethod = OperatorMethod;
				}
			}

			// Token: 0x06000334 RID: 820 RVA: 0x00011FE4 File Offset: 0x00010FE4
			internal bool Lookup(Type TargetType, Type SourceType, ref ConversionResolution.ConversionClass Classification, ref Symbols.Method OperatorMethod)
			{
				int num = this.m_First;
				checked
				{
					for (int i = 0; i < this.m_Count; i++)
					{
						if (TargetType == this.m_List[num].TargetType && SourceType == this.m_List[num].SourceType)
						{
							Classification = this.m_List[num].Classification;
							OperatorMethod = this.m_List[num].OperatorMethod;
							this.MoveToFront(num);
							return true;
						}
						num = this.m_List[num].Next;
					}
					Classification = ConversionResolution.ConversionClass.Bad;
					OperatorMethod = null;
					return false;
				}
			}

			// Token: 0x0400023D RID: 573
			private readonly OperatorCaches.FixedList.Entry[] m_List;

			// Token: 0x0400023E RID: 574
			private readonly int m_Size;

			// Token: 0x0400023F RID: 575
			private int m_First;

			// Token: 0x04000240 RID: 576
			private int m_Last;

			// Token: 0x04000241 RID: 577
			private int m_Count;

			// Token: 0x04000242 RID: 578
			private const int DefaultSize = 50;

			// Token: 0x0200006C RID: 108
			private struct Entry
			{
				// Token: 0x04000249 RID: 585
				internal Type TargetType;

				// Token: 0x0400024A RID: 586
				internal Type SourceType;

				// Token: 0x0400024B RID: 587
				internal ConversionResolution.ConversionClass Classification;

				// Token: 0x0400024C RID: 588
				internal Symbols.Method OperatorMethod;

				// Token: 0x0400024D RID: 589
				internal int Next;

				// Token: 0x0400024E RID: 590
				internal int Previous;
			}
		}

		// Token: 0x0200006B RID: 107
		internal sealed class FixedExistanceList
		{
			// Token: 0x06000335 RID: 821 RVA: 0x0001207C File Offset: 0x0001107C
			internal FixedExistanceList() : this(50)
			{
			}

			// Token: 0x06000336 RID: 822 RVA: 0x00012088 File Offset: 0x00011088
			internal FixedExistanceList(int Size)
			{
				this.m_Size = Size;
				checked
				{
					this.m_List = new OperatorCaches.FixedExistanceList.Entry[this.m_Size - 1 + 1];
					int num = 0;
					int num2 = this.m_Size - 2;
					for (int i = num; i <= num2; i++)
					{
						this.m_List[i].Next = i + 1;
					}
					for (int j = this.m_Size - 1; j >= 1; j += -1)
					{
						this.m_List[j].Previous = j - 1;
					}
					this.m_List[0].Previous = this.m_Size - 1;
					this.m_Last = this.m_Size - 1;
				}
			}

			// Token: 0x06000337 RID: 823 RVA: 0x00012130 File Offset: 0x00011130
			private void MoveToFront(int Item)
			{
				if (Item == this.m_First)
				{
					return;
				}
				int next = this.m_List[Item].Next;
				int previous = this.m_List[Item].Previous;
				this.m_List[previous].Next = next;
				this.m_List[next].Previous = previous;
				this.m_List[this.m_First].Previous = Item;
				this.m_List[this.m_Last].Next = Item;
				this.m_List[Item].Next = this.m_First;
				this.m_List[Item].Previous = this.m_Last;
				this.m_First = Item;
			}

			// Token: 0x06000338 RID: 824 RVA: 0x000121F4 File Offset: 0x000111F4
			internal void Insert(Type Type)
			{
				checked
				{
					if (this.m_Count < this.m_Size)
					{
						this.m_Count++;
					}
					int last = this.m_Last;
					this.m_First = last;
					this.m_Last = this.m_List[this.m_Last].Previous;
					this.m_List[last].Type = Type;
				}
			}

			// Token: 0x06000339 RID: 825 RVA: 0x0001225C File Offset: 0x0001125C
			internal bool Lookup(Type Type)
			{
				int num = this.m_First;
				checked
				{
					for (int i = 0; i < this.m_Count; i++)
					{
						if (Type == this.m_List[num].Type)
						{
							this.MoveToFront(num);
							return true;
						}
						num = this.m_List[num].Next;
					}
					return false;
				}
			}

			// Token: 0x04000243 RID: 579
			private readonly OperatorCaches.FixedExistanceList.Entry[] m_List;

			// Token: 0x04000244 RID: 580
			private readonly int m_Size;

			// Token: 0x04000245 RID: 581
			private int m_First;

			// Token: 0x04000246 RID: 582
			private int m_Last;

			// Token: 0x04000247 RID: 583
			private int m_Count;

			// Token: 0x04000248 RID: 584
			private const int DefaultSize = 50;

			// Token: 0x0200006D RID: 109
			private struct Entry
			{
				// Token: 0x0400024F RID: 591
				internal Type Type;

				// Token: 0x04000250 RID: 592
				internal int Next;

				// Token: 0x04000251 RID: 593
				internal int Previous;
			}
		}
	}
}
