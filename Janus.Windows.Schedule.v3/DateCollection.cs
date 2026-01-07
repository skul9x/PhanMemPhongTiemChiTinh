using System;
using System.Collections;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.Schedule
{
	// Token: 0x02000019 RID: 25
	public class DateCollection : CollectionBase, IJanusXmlLayoutsSupport
	{
		// Token: 0x17000101 RID: 257
		// (get) Token: 0x060005AF RID: 1455 RVA: 0x000344F4 File Offset: 0x000326F4
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x060005B0 RID: 1456 RVA: 0x000344F7 File Offset: 0x000326F7
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060005B1 RID: 1457 RVA: 0x000344FC File Offset: 0x000326FC
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			int num = 0;
			for (PropertyValue propertyValue = info[global::a.a("ᒭᓊᓝᓎ") + num]; propertyValue != null; propertyValue = info[global::a.a("ᒭᓊᓝᓎ") + num])
			{
				DateTime date = (DateTime)propertyValue.GetValue(typeof(DateTime));
				this.Add(date);
				num++;
			}
		}

		// Token: 0x060005B2 RID: 1458 RVA: 0x0003456C File Offset: 0x0003276C
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			int num = 0;
			foreach (object obj in this)
			{
				DateTime dateTime = (DateTime)obj;
				info.AddValue(global::a.a("ᒭᓊᓝᓎ") + num, dateTime);
				num++;
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x060005B3 RID: 1459 RVA: 0x000345E0 File Offset: 0x000327E0
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return global::a.a("ᒭᓊᓝᓎ");
			}
		}

		// Token: 0x060005B4 RID: 1460 RVA: 0x000345EC File Offset: 0x000327EC
		internal DateCollection(Schedule schedule)
		{
			this.a = schedule;
		}

		// Token: 0x060005B5 RID: 1461 RVA: 0x00034610 File Offset: 0x00032810
		protected override void OnClearComplete()
		{
			if (this.c)
			{
				this.b();
				this.c();
			}
		}

		// Token: 0x060005B6 RID: 1462 RVA: 0x00034626 File Offset: 0x00032826
		protected override void OnRemoveComplete(int index, object value)
		{
			if (this.b)
			{
				this.b();
				this.c();
			}
		}

		// Token: 0x060005B7 RID: 1463 RVA: 0x0003463C File Offset: 0x0003283C
		protected override void OnInsertComplete(int index, object value)
		{
			if (this.a)
			{
				this.b();
				this.c();
			}
		}

		// Token: 0x060005B8 RID: 1464 RVA: 0x00034652 File Offset: 0x00032852
		internal void a()
		{
			this.c = false;
			base.Clear();
			this.c = true;
		}

		// Token: 0x060005B9 RID: 1465 RVA: 0x00034668 File Offset: 0x00032868
		internal void b()
		{
			if (this.a != null)
			{
				this.a.n = true;
				this.a.@as();
			}
		}

		// Token: 0x060005BA RID: 1466 RVA: 0x00034689 File Offset: 0x00032889
		internal void a(int A_1)
		{
			this.b = false;
			base.InnerList.RemoveAt(A_1);
			this.b = true;
		}

		// Token: 0x060005BB RID: 1467 RVA: 0x000346A8 File Offset: 0x000328A8
		public void Add(DateTime date)
		{
			date = date.Date;
			if (!base.InnerList.Contains(date))
			{
				base.InnerList.Add(date);
				base.InnerList.Sort();
				this.b();
				this.c();
			}
		}

		// Token: 0x060005BC RID: 1468 RVA: 0x000346FC File Offset: 0x000328FC
		internal void a(DateTime A_1)
		{
			A_1 = A_1.Date;
			if (!base.InnerList.Contains(A_1))
			{
				this.a = false;
				base.InnerList.Add(A_1);
				base.InnerList.Sort();
				this.a = true;
			}
		}

		// Token: 0x17000104 RID: 260
		public DateTime this[int index]
		{
			get
			{
				return (DateTime)base.InnerList[index];
			}
		}

		// Token: 0x060005BE RID: 1470 RVA: 0x00034763 File Offset: 0x00032963
		public bool Contains(DateTime date)
		{
			return base.InnerList.Contains(date);
		}

		// Token: 0x060005BF RID: 1471 RVA: 0x00034776 File Offset: 0x00032976
		private void c()
		{
			if (this.a != null)
			{
				this.a.aR();
			}
		}

		// Token: 0x0400023C RID: 572
		internal Schedule a;

		// Token: 0x0400023D RID: 573
		private bool a = true;

		// Token: 0x0400023E RID: 574
		private bool b = true;

		// Token: 0x0400023F RID: 575
		private bool c = true;
	}
}
