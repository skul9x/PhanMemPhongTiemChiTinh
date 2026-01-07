using System;

namespace Castle.MicroKernel.SubSystems.Naming
{
	// Token: 0x02000085 RID: 133
	[Serializable]
	public class NamingPartsSubSystem : DefaultNamingSubSystem
	{
		// Token: 0x060002B5 RID: 693 RVA: 0x0000A364 File Offset: 0x00009364
		public NamingPartsSubSystem()
		{
			this.tree = new BinaryTreeComponentName();
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x0000A377 File Offset: 0x00009377
		private ComponentName ToComponentName(string key)
		{
			return new ComponentName(key);
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x0000A37F File Offset: 0x0000937F
		public override bool Contains(string key)
		{
			return this.tree.Contains(this.ToComponentName(key));
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x0000A393 File Offset: 0x00009393
		public override void UnRegister(string key)
		{
			this.tree.Remove(this.ToComponentName(key));
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x0000A3A7 File Offset: 0x000093A7
		public override IHandler GetHandler(string key)
		{
			return this.tree.GetHandler(this.ToComponentName(key));
		}

		// Token: 0x060002BA RID: 698 RVA: 0x0000A3BB File Offset: 0x000093BB
		public override IHandler[] GetHandlers(string query)
		{
			return this.tree.GetHandlers(this.ToComponentName(query));
		}

		// Token: 0x060002BB RID: 699 RVA: 0x0000A3CF File Offset: 0x000093CF
		public override IHandler[] GetHandlers()
		{
			return this.tree.Handlers;
		}

		// Token: 0x17000050 RID: 80
		public override IHandler this[string key]
		{
			set
			{
				this.tree.Add(this.ToComponentName(key), value);
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060002BD RID: 701 RVA: 0x0000A3F1 File Offset: 0x000093F1
		public override int ComponentCount
		{
			get
			{
				return this.tree.Count;
			}
		}

		// Token: 0x04000099 RID: 153
		private BinaryTreeComponentName tree;
	}
}
