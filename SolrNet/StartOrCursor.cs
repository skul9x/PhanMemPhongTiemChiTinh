using System;

namespace SolrNet
{
	// Token: 0x0200013E RID: 318
	[Serializable]
	public abstract class StartOrCursor : IEquatable<StartOrCursor>
	{
		// Token: 0x060006DE RID: 1758 RVA: 0x0001D717 File Offset: 0x0001B917
		private StartOrCursor()
		{
		}

		// Token: 0x060006DF RID: 1759
		public abstract T Switch<T>(Func<StartOrCursor.Start, T> start, Func<StartOrCursor.Cursor, T> cursor);

		// Token: 0x060006E0 RID: 1760 RVA: 0x0001D83C File Offset: 0x0001BA3C
		public bool Equals(StartOrCursor other)
		{
			return other != null && other.Switch<bool>((StartOrCursor.Start startOther) => this.Switch<bool>((StartOrCursor.Start startThis) => startThis.Equals(startOther), (StartOrCursor.Cursor _) => false), (StartOrCursor.Cursor cursorOther) => this.Switch<bool>((StartOrCursor.Start _) => false, (StartOrCursor.Cursor cursorThis) => cursorThis.Equals(cursorOther)));
		}

		// Token: 0x0200013F RID: 319
		[Serializable]
		public sealed class Start : StartOrCursor, IEquatable<StartOrCursor.Start>
		{
			// Token: 0x1700018A RID: 394
			// (get) Token: 0x060006E5 RID: 1765 RVA: 0x0001D87C File Offset: 0x0001BA7C
			public int Row
			{
				get
				{
					return this.row;
				}
			}

			// Token: 0x060006E6 RID: 1766 RVA: 0x0001D894 File Offset: 0x0001BA94
			public Start(int row)
			{
				this.row = row;
			}

			// Token: 0x060006E7 RID: 1767 RVA: 0x0001D8A8 File Offset: 0x0001BAA8
			public override T Switch<T>(Func<StartOrCursor.Start, T> start, Func<StartOrCursor.Cursor, T> cursor)
			{
				return start(this);
			}

			// Token: 0x060006E8 RID: 1768 RVA: 0x0001D8C4 File Offset: 0x0001BAC4
			public bool Equals(StartOrCursor.Start other)
			{
				return other != null && other.Row == this.Row;
			}

			// Token: 0x060006E9 RID: 1769 RVA: 0x0001D8F4 File Offset: 0x0001BAF4
			public override bool Equals(object obj)
			{
				return this.Equals(obj as StartOrCursor.Start);
			}

			// Token: 0x060006EA RID: 1770 RVA: 0x0001D914 File Offset: 0x0001BB14
			public override int GetHashCode()
			{
				return this.row.GetHashCode();
			}

			// Token: 0x04000286 RID: 646
			private readonly int row;
		}

		// Token: 0x02000140 RID: 320
		[Serializable]
		public sealed class Cursor : StartOrCursor, IEquatable<StartOrCursor.Cursor>
		{
			// Token: 0x1700018B RID: 395
			// (get) Token: 0x060006EB RID: 1771 RVA: 0x0001D934 File Offset: 0x0001BB34
			public string Mark
			{
				get
				{
					return this.mark;
				}
			}

			// Token: 0x060006EC RID: 1772 RVA: 0x0001D94C File Offset: 0x0001BB4C
			public Cursor(string mark)
			{
				if (mark == null)
				{
					throw new ArgumentNullException("mark");
				}
				this.mark = mark;
			}

			// Token: 0x060006ED RID: 1773 RVA: 0x0001D980 File Offset: 0x0001BB80
			public override T Switch<T>(Func<StartOrCursor.Start, T> start, Func<StartOrCursor.Cursor, T> cursor)
			{
				return cursor(this);
			}

			// Token: 0x060006EE RID: 1774 RVA: 0x0001D99C File Offset: 0x0001BB9C
			public bool Equals(StartOrCursor.Cursor other)
			{
				return other != null && other.mark.Equals(this.mark);
			}

			// Token: 0x060006EF RID: 1775 RVA: 0x0001D9D0 File Offset: 0x0001BBD0
			public override bool Equals(object obj)
			{
				return this.Equals(obj as StartOrCursor.Cursor);
			}

			// Token: 0x060006F0 RID: 1776 RVA: 0x0001D9F0 File Offset: 0x0001BBF0
			public override int GetHashCode()
			{
				return this.mark.GetHashCode();
			}

			// Token: 0x060006F1 RID: 1777 RVA: 0x0001DA10 File Offset: 0x0001BC10
			public override string ToString()
			{
				return this.mark;
			}

			// Token: 0x04000287 RID: 647
			private readonly string mark;

			// Token: 0x04000288 RID: 648
			public new static readonly StartOrCursor.Cursor Start = new StartOrCursor.Cursor("*");
		}
	}
}
