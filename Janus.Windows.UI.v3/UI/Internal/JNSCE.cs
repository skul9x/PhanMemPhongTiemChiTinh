using System;
using System.Collections;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
using Janus.Windows.UI.CommandBars;
using Janus.Windows.UI.Tab;

namespace Janus.Windows.UI.Internal
{
	// Token: 0x02000034 RID: 52
	[DefaultMember("Item")]
	internal class JNSCE : CollectionBase
	{
		// Token: 0x06000A98 RID: 2712 RVA: 0x00035679 File Offset: 0x00033879
		internal JNSCE(Control parent)
		{
			this.a = parent;
		}

		// Token: 0x06000A99 RID: 2713 RVA: 0x00035688 File Offset: 0x00033888
		internal void a(Rectangle A_1)
		{
			this.a.Invalidate(A_1, true);
		}

		// Token: 0x06000A9A RID: 2714 RVA: 0x00035697 File Offset: 0x00033897
		public void a(JNSD A_1)
		{
			A_1.a = this;
			A_1.a = base.List.Count;
			base.List.Add(A_1);
		}

		// Token: 0x06000A9B RID: 2715 RVA: 0x000356BE File Offset: 0x000338BE
		public void a(int A_1, JNSD A_2)
		{
			if (A_1 > base.List.Count)
			{
				A_1 = base.List.Count;
			}
			A_2.a = this;
			base.List.Insert(A_1, A_2);
			this.a();
		}

		// Token: 0x06000A9C RID: 2716 RVA: 0x000356F5 File Offset: 0x000338F5
		public int a(JNSD A_1)
		{
			return base.List.IndexOf(A_1);
		}

		// Token: 0x06000A9D RID: 2717 RVA: 0x00035703 File Offset: 0x00033903
		public void b(JNSD A_1)
		{
			if (base.List.Contains(A_1))
			{
				A_1.a = null;
				A_1.a = -1;
				base.List.Remove(A_1);
			}
		}

		// Token: 0x06000A9E RID: 2718 RVA: 0x0003572D File Offset: 0x0003392D
		protected override void OnRemoveComplete(int index, object value)
		{
			this.a();
		}

		// Token: 0x06000A9F RID: 2719 RVA: 0x00035738 File Offset: 0x00033938
		private void a()
		{
			for (int i = 0; i < base.Count; i++)
			{
				((JNSD)base.InnerList[i]).a = i;
			}
		}

		// Token: 0x06000AA0 RID: 2720 RVA: 0x0003576D File Offset: 0x0003396D
		public JNSE a(int A_1)
		{
			return (JNSE)base.List[A_1];
		}

		// Token: 0x06000AA1 RID: 2721 RVA: 0x00035780 File Offset: 0x00033980
		public JNSE a(UICommand A_1)
		{
			foreach (object obj in base.List)
			{
				JNSE jnse = (JNSE)obj;
				if (jnse.a.Equals(A_1))
				{
					return jnse;
				}
			}
			return null;
		}

		// Token: 0x06000AA2 RID: 2722 RVA: 0x000357E8 File Offset: 0x000339E8
		public JNSCD a(UITabPage A_1)
		{
			foreach (object obj in base.List)
			{
				JNSCD jnscd = (JNSCD)obj;
				if (jnscd.a().Equals(A_1))
				{
					return jnscd;
				}
			}
			return null;
		}

		// Token: 0x06000AA3 RID: 2723 RVA: 0x00035850 File Offset: 0x00033A50
		public JNSD a(int A_1)
		{
			foreach (object obj in base.List)
			{
				JNSD jnsd = (JNSD)obj;
				if (jnsd.a == A_1)
				{
					return jnsd;
				}
			}
			return (JNSD)base.List[A_1];
		}

		// Token: 0x06000AA4 RID: 2724 RVA: 0x000358C4 File Offset: 0x00033AC4
		public bool a(JNSD A_1)
		{
			return base.List.Contains(A_1);
		}

		// Token: 0x040002F8 RID: 760
		internal Control a;
	}
}
