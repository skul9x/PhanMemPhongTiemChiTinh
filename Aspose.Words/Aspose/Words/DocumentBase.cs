using System;
using System.Runtime.CompilerServices;
using Aspose.Words.Drawing;
using Aspose.Words.Fonts;
using Aspose.Words.Lists;
using Aspose.Words.NS012;

namespace Aspose.Words
{
	// Token: 0x02000023 RID: 35
	public abstract class DocumentBase : CompositeNode
	{
		// Token: 0x06000204 RID: 516 RVA: 0x000063D4 File Offset: 0x000045D4
		protected DocumentBase()
		{
			this.f001efd = new c0001cc(this);
			this.f001eff = 10000;
			this.f000b89 = new FontInfoCollection();
			this.f000545 = new StyleCollection(this);
			this.f000b85 = new ListCollection(this);
			this.f0015f7 = new c0001d1();
			this.f001f00 = new VariableCollection();
			this.f001f01 = new c0000ab();
		}

		// Token: 0x06000205 RID: 517 RVA: 0x00006444 File Offset: 0x00004644
		public override Node Clone(bool isCloneChildren)
		{
			DocumentBase documentBase = (DocumentBase)base.Clone(isCloneChildren);
			documentBase.f001efd = new c0001cc(documentBase);
			documentBase.f001efa = null;
			documentBase.f001ef9 = null;
			documentBase.f001efc = null;
			documentBase.f001efb = null;
			documentBase.f000b89 = this.f000b89.m0000f3();
			documentBase.f000545 = this.f000545.m0000f3(documentBase);
			documentBase.f000b85 = this.f000b85.m0000f3(documentBase);
			documentBase.f0015f7 = this.f0015f7.m0000f3();
			documentBase.f001f00 = this.f001f00.m0000f3();
			documentBase.f001f01 = this.f001f01.m0000f3(documentBase);
			if (this.f0000d3 != null)
			{
				documentBase.f0000d3 = (Shape)documentBase.ImportNode(this.f0000d3, true);
			}
			return documentBase;
		}

		// Token: 0x06000206 RID: 518 RVA: 0x00006510 File Offset: 0x00004710
		public Node ImportNode(Node srcNode, bool isImportChildren)
		{
			return this.ImportNode(srcNode, isImportChildren, ImportFormatMode.UseDestinationStyles);
		}

		// Token: 0x06000207 RID: 519 RVA: 0x0000651C File Offset: 0x0000471C
		public Node ImportNode(Node srcNode, bool isImportChildren, ImportFormatMode importFormatMode)
		{
			NodeImporter nodeImporter = new NodeImporter(srcNode.Document, this, importFormatMode);
			return nodeImporter.ImportNode(srcNode, isImportChildren);
		}

		// Token: 0x06000208 RID: 520 RVA: 0x00006540 File Offset: 0x00004740
		internal NodeChangedEventArgs m001373(Node p0, Node p1, Node p2, NodeChangedAction p3)
		{
			this.f001efe++;
			if ((p3 == NodeChangedAction.Insert && (this.f001ef9 != null || this.f001efa != null)) || (p3 == NodeChangedAction.Remove && (this.f001efb != null || this.f001efc != null)))
			{
				return new NodeChangedEventArgs(p0, p1, p2, p3);
			}
			return null;
		}

		// Token: 0x06000209 RID: 521 RVA: 0x00006590 File Offset: 0x00004790
		internal void m001374(NodeChangedEventArgs p0)
		{
			switch (p0.Action)
			{
			case NodeChangedAction.Insert:
				if (this.f001ef9 != null)
				{
					this.f001ef9(this, p0);
					return;
				}
				break;
			case NodeChangedAction.Remove:
				if (this.f001efb != null)
				{
					this.f001efb(this, p0);
					return;
				}
				break;
			default:
				throw new InvalidOperationException(string.Intern("Unknown node changed action."));
			}
		}

		// Token: 0x0600020A RID: 522 RVA: 0x000065F4 File Offset: 0x000047F4
		internal void m001375(NodeChangedEventArgs p0)
		{
			switch (p0.Action)
			{
			case NodeChangedAction.Insert:
				if (this.f001efa != null)
				{
					this.f001efa(this, p0);
					return;
				}
				break;
			case NodeChangedAction.Remove:
				if (this.f001efc != null)
				{
					this.f001efc(this, p0);
					return;
				}
				break;
			default:
				throw new InvalidOperationException(string.Intern("Unknown node changed action."));
			}
		}

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x0600020B RID: 523 RVA: 0x00006658 File Offset: 0x00004858
		// (remove) Token: 0x0600020C RID: 524 RVA: 0x00006674 File Offset: 0x00004874
		public event NodeChangedEventHandler NodeInserting
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				this.f001ef9 = (NodeChangedEventHandler)Delegate.Combine(this.f001ef9, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				this.f001ef9 = (NodeChangedEventHandler)Delegate.Remove(this.f001ef9, value);
			}
		}

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x0600020D RID: 525 RVA: 0x00006690 File Offset: 0x00004890
		// (remove) Token: 0x0600020E RID: 526 RVA: 0x000066AC File Offset: 0x000048AC
		public event NodeChangedEventHandler NodeInserted
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				this.f001efa = (NodeChangedEventHandler)Delegate.Combine(this.f001efa, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				this.f001efa = (NodeChangedEventHandler)Delegate.Remove(this.f001efa, value);
			}
		}

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x0600020F RID: 527 RVA: 0x000066C8 File Offset: 0x000048C8
		// (remove) Token: 0x06000210 RID: 528 RVA: 0x000066E4 File Offset: 0x000048E4
		public event NodeChangedEventHandler NodeRemoving
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				this.f001efb = (NodeChangedEventHandler)Delegate.Combine(this.f001efb, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				this.f001efb = (NodeChangedEventHandler)Delegate.Remove(this.f001efb, value);
			}
		}

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x06000211 RID: 529 RVA: 0x00006700 File Offset: 0x00004900
		// (remove) Token: 0x06000212 RID: 530 RVA: 0x0000671C File Offset: 0x0000491C
		public event NodeChangedEventHandler NodeRemoved
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				this.f001efc = (NodeChangedEventHandler)Delegate.Combine(this.f001efc, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				this.f001efc = (NodeChangedEventHandler)Delegate.Remove(this.f001efc, value);
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000213 RID: 531 RVA: 0x00006738 File Offset: 0x00004938
		internal int p000617
		{
			get
			{
				return this.f001efe;
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000214 RID: 532 RVA: 0x00006740 File Offset: 0x00004940
		internal Node p000618
		{
			get
			{
				return this.f001efd;
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x06000215 RID: 533 RVA: 0x00006748 File Offset: 0x00004948
		public FontInfoCollection FontInfos
		{
			get
			{
				return this.f000b89;
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x06000216 RID: 534 RVA: 0x00006750 File Offset: 0x00004950
		public StyleCollection Styles
		{
			get
			{
				return this.f000545;
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000217 RID: 535 RVA: 0x00006758 File Offset: 0x00004958
		public ListCollection Lists
		{
			get
			{
				return this.f000b85;
			}
		}

		// Token: 0x06000218 RID: 536 RVA: 0x00006760 File Offset: 0x00004960
		internal int m001376()
		{
			return this.f001eff++;
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x06000219 RID: 537 RVA: 0x00006780 File Offset: 0x00004980
		internal c0001d1 p000619
		{
			get
			{
				return this.f0015f7;
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x0600021A RID: 538 RVA: 0x00006788 File Offset: 0x00004988
		internal ViewOptions p00061a
		{
			get
			{
				return this.f0015f7.f0009f3;
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x0600021B RID: 539 RVA: 0x00006798 File Offset: 0x00004998
		internal VariableCollection p00061b
		{
			get
			{
				return this.f001f00;
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x0600021C RID: 540 RVA: 0x000067A0 File Offset: 0x000049A0
		internal c0000ab p00061c
		{
			get
			{
				return this.f001f01;
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x0600021D RID: 541 RVA: 0x000067A8 File Offset: 0x000049A8
		// (set) Token: 0x0600021E RID: 542 RVA: 0x000067B0 File Offset: 0x000049B0
		internal Shape p00001e
		{
			get
			{
				return this.f0000d3;
			}
			set
			{
				this.f0000d3 = value;
			}
		}

		// Token: 0x0600021F RID: 543 RVA: 0x000067BC File Offset: 0x000049BC
		internal Shape m001377()
		{
			this.f0000d3 = new Shape(this, ShapeType.Rectangle);
			this.f0000d3.m0006c5(1025);
			this.f0000d3.m000558(443, true);
			this.f0000d3.m000558(459, 0);
			this.f0000d3.m000558(508, false);
			this.f0000d3.m000558(4096, FlipOrientation.None);
			return this.f0000d3;
		}

		// Token: 0x04000116 RID: 278
		private NodeChangedEventHandler f001ef9;

		// Token: 0x04000117 RID: 279
		private NodeChangedEventHandler f001efa;

		// Token: 0x04000118 RID: 280
		private NodeChangedEventHandler f001efb;

		// Token: 0x04000119 RID: 281
		private NodeChangedEventHandler f001efc;

		// Token: 0x0400011A RID: 282
		private Node f001efd;

		// Token: 0x0400011B RID: 283
		private int f001efe;

		// Token: 0x0400011C RID: 284
		private int f001eff;

		// Token: 0x0400011D RID: 285
		private FontInfoCollection f000b89;

		// Token: 0x0400011E RID: 286
		private StyleCollection f000545;

		// Token: 0x0400011F RID: 287
		private ListCollection f000b85;

		// Token: 0x04000120 RID: 288
		private c0001d1 f0015f7;

		// Token: 0x04000121 RID: 289
		private VariableCollection f001f00;

		// Token: 0x04000122 RID: 290
		private c0000ab f001f01;

		// Token: 0x04000123 RID: 291
		private Shape f0000d3;
	}
}
