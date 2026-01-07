using System;
using Aspose.Words.Lists;
using Aspose.Words.NS012;

namespace Aspose.Words
{
	// Token: 0x02000067 RID: 103
	public class ListFormat
	{
		// Token: 0x060005CE RID: 1486 RVA: 0x0000DCDC File Offset: 0x0000BEDC
		internal ListFormat(i0001dc parent, ListCollection lists)
		{
			this.f000a4c = parent;
			this.f000b85 = lists;
		}

		// Token: 0x060005CF RID: 1487 RVA: 0x0000DCF4 File Offset: 0x0000BEF4
		public void ApplyBulletDefault()
		{
			this.p0002f2 = this.f000b85.Add(ListTemplate.BulletDefault).ListId;
			this.ListLevelNumber = 0;
		}

		// Token: 0x060005D0 RID: 1488 RVA: 0x0000DD14 File Offset: 0x0000BF14
		public void ApplyNumberDefault()
		{
			this.p0002f2 = this.f000b85.Add(ListTemplate.NumberDefault).ListId;
			this.ListLevelNumber = 0;
		}

		// Token: 0x060005D1 RID: 1489 RVA: 0x0000DD34 File Offset: 0x0000BF34
		public void RemoveNumbers()
		{
			this.List = null;
		}

		// Token: 0x060005D2 RID: 1490 RVA: 0x0000DD40 File Offset: 0x0000BF40
		public void ListIndent()
		{
			if (this.ListLevelNumber < 8)
			{
				this.ListLevelNumber++;
			}
		}

		// Token: 0x060005D3 RID: 1491 RVA: 0x0000DD5C File Offset: 0x0000BF5C
		public void ListOutdent()
		{
			if (this.ListLevelNumber > 0)
			{
				this.ListLevelNumber--;
			}
		}

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x060005D4 RID: 1492 RVA: 0x0000DD78 File Offset: 0x0000BF78
		// (set) Token: 0x060005D5 RID: 1493 RVA: 0x0000DD90 File Offset: 0x0000BF90
		public int ListLevelNumber
		{
			get
			{
				return (int)this.f000a4c.m0006a6(1110);
			}
			set
			{
				this.f000a4c.m0006a7(1110, value);
			}
		}

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x060005D6 RID: 1494 RVA: 0x0000DDA8 File Offset: 0x0000BFA8
		public bool IsListItem
		{
			get
			{
				return this.p0002f2 != 0;
			}
		}

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x060005D7 RID: 1495 RVA: 0x0000DDB8 File Offset: 0x0000BFB8
		// (set) Token: 0x060005D8 RID: 1496 RVA: 0x0000DDD8 File Offset: 0x0000BFD8
		public List List
		{
			get
			{
				if (!this.IsListItem)
				{
					return null;
				}
				return this.f000b85.m000c14(this.p0002f2);
			}
			set
			{
				if (value == null)
				{
					this.p0002f2 = 0;
					this.ListLevelNumber = 0;
					return;
				}
				if (value.Document != this.f000b85.Document)
				{
					throw new ArgumentException(string.Intern("The list belongs to a different document."));
				}
				if (value.IsListStyleDefinition)
				{
					throw new ArgumentException(string.Intern("The list is a definition of a list style."));
				}
				this.p0002f2 = value.ListId;
			}
		}

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x060005D9 RID: 1497 RVA: 0x0000DE44 File Offset: 0x0000C044
		public ListLevel ListLevel
		{
			get
			{
				if (!this.IsListItem)
				{
					return null;
				}
				return this.List.m000c13(this.ListLevelNumber);
			}
		}

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x060005DA RID: 1498 RVA: 0x0000DE64 File Offset: 0x0000C064
		// (set) Token: 0x060005DB RID: 1499 RVA: 0x0000DE7C File Offset: 0x0000C07C
		internal int p0002f2
		{
			get
			{
				return (int)this.f000a4c.m0006a6(1120);
			}
			set
			{
				this.f000a4c.m0006a7(1120, value);
			}
		}

		// Token: 0x0400037B RID: 891
		private readonly i0001dc f000a4c;

		// Token: 0x0400037C RID: 892
		private readonly ListCollection f000b85;
	}
}
