using System;

namespace CrystalDecisions.Web.HtmlReportRender
{
	// Token: 0x02000203 RID: 515
	public class BeforeRenderObjectEvent : RenderEventArgsBase
	{
		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x06000B1A RID: 2842 RVA: 0x000290B0 File Offset: 0x000280B0
		// (set) Token: 0x06000B1B RID: 2843 RVA: 0x000290C8 File Offset: 0x000280C8
		public virtual object Object
		{
			get
			{
				return this.m_oObject;
			}
			set
			{
				this.m_oObject = value;
			}
		}

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x06000B1C RID: 2844 RVA: 0x000290D4 File Offset: 0x000280D4
		// (set) Token: 0x06000B1D RID: 2845 RVA: 0x000290EC File Offset: 0x000280EC
		public virtual string Attribute
		{
			get
			{
				return this.m_strAttribute;
			}
			set
			{
				this.m_strAttribute = value;
			}
		}

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x06000B1E RID: 2846 RVA: 0x000290F8 File Offset: 0x000280F8
		// (set) Token: 0x06000B1F RID: 2847 RVA: 0x00029110 File Offset: 0x00028110
		public virtual string OnClickHandler
		{
			get
			{
				return this.m_strOnClickHandler;
			}
			set
			{
				this.m_strOnClickHandler = value;
			}
		}

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x06000B20 RID: 2848 RVA: 0x0002911C File Offset: 0x0002811C
		// (set) Token: 0x06000B21 RID: 2849 RVA: 0x00029134 File Offset: 0x00028134
		public virtual string OnDBClickHandler
		{
			get
			{
				return this.m_strOnDBClickHandler;
			}
			set
			{
				this.m_strOnDBClickHandler = value;
			}
		}

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x06000B22 RID: 2850 RVA: 0x00029140 File Offset: 0x00028140
		// (set) Token: 0x06000B23 RID: 2851 RVA: 0x00029158 File Offset: 0x00028158
		public virtual string OnContextMenuHandler
		{
			get
			{
				return this.m_strOnContextMenuHandler;
			}
			set
			{
				this.m_strOnContextMenuHandler = value;
			}
		}

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x06000B24 RID: 2852 RVA: 0x00029164 File Offset: 0x00028164
		// (set) Token: 0x06000B25 RID: 2853 RVA: 0x0002917C File Offset: 0x0002817C
		public virtual string OnMouseDownHandler
		{
			get
			{
				return this.m_strOnMouseDownHandler;
			}
			set
			{
				this.m_strOnMouseDownHandler = value;
			}
		}

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x06000B26 RID: 2854 RVA: 0x00029188 File Offset: 0x00028188
		// (set) Token: 0x06000B27 RID: 2855 RVA: 0x000291A0 File Offset: 0x000281A0
		public virtual string OnMouseEnterHandler
		{
			get
			{
				return this.m_strOnMouseEnterHandler;
			}
			set
			{
				this.m_strOnMouseEnterHandler = value;
			}
		}

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x06000B28 RID: 2856 RVA: 0x000291AC File Offset: 0x000281AC
		// (set) Token: 0x06000B29 RID: 2857 RVA: 0x000291C4 File Offset: 0x000281C4
		public virtual string OnMouseLeaveHandler
		{
			get
			{
				return this.m_strOnMouseLeaveHandler;
			}
			set
			{
				this.m_strOnMouseLeaveHandler = value;
			}
		}

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x06000B2A RID: 2858 RVA: 0x000291D0 File Offset: 0x000281D0
		// (set) Token: 0x06000B2B RID: 2859 RVA: 0x000291E8 File Offset: 0x000281E8
		public virtual string OnMouseMoveHandler
		{
			get
			{
				return this.m_strOnMouseMoveHandler;
			}
			set
			{
				this.m_strOnMouseMoveHandler = value;
			}
		}

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x06000B2C RID: 2860 RVA: 0x000291F4 File Offset: 0x000281F4
		// (set) Token: 0x06000B2D RID: 2861 RVA: 0x0002920C File Offset: 0x0002820C
		public virtual string OnMouseOutHandler
		{
			get
			{
				return this.m_strOnMouseOutHandler;
			}
			set
			{
				this.m_strOnMouseOutHandler = value;
			}
		}

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x06000B2E RID: 2862 RVA: 0x00029218 File Offset: 0x00028218
		// (set) Token: 0x06000B2F RID: 2863 RVA: 0x00029230 File Offset: 0x00028230
		public virtual string OnMouseOverHandler
		{
			get
			{
				return this.m_strOnMouseOverHandler;
			}
			set
			{
				this.m_strOnMouseOverHandler = value;
			}
		}

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x06000B30 RID: 2864 RVA: 0x0002923C File Offset: 0x0002823C
		// (set) Token: 0x06000B31 RID: 2865 RVA: 0x00029254 File Offset: 0x00028254
		public virtual string OnMouseUpHandler
		{
			get
			{
				return this.m_strOnMouseUpHandler;
			}
			set
			{
				this.m_strOnMouseUpHandler = value;
			}
		}

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x06000B32 RID: 2866 RVA: 0x00029260 File Offset: 0x00028260
		// (set) Token: 0x06000B33 RID: 2867 RVA: 0x00029278 File Offset: 0x00028278
		public virtual string OnSelectHandler
		{
			get
			{
				return this.m_strOnSelectHandler;
			}
			set
			{
				this.m_strOnSelectHandler = value;
			}
		}

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x06000B34 RID: 2868 RVA: 0x00029284 File Offset: 0x00028284
		// (set) Token: 0x06000B35 RID: 2869 RVA: 0x0002929C File Offset: 0x0002829C
		public virtual string OnSelectionChangeHandler
		{
			get
			{
				return this.m_strOnSelectionChangeHandler;
			}
			set
			{
				this.m_strOnSelectionChangeHandler = value;
			}
		}

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x06000B36 RID: 2870 RVA: 0x000292A8 File Offset: 0x000282A8
		// (set) Token: 0x06000B37 RID: 2871 RVA: 0x000292C0 File Offset: 0x000282C0
		public virtual string OnSelectStartHandler
		{
			get
			{
				return this.m_strOnSelectStartHandler;
			}
			set
			{
				this.m_strOnSelectStartHandler = value;
			}
		}

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x06000B38 RID: 2872 RVA: 0x000292CC File Offset: 0x000282CC
		// (set) Token: 0x06000B39 RID: 2873 RVA: 0x000292E4 File Offset: 0x000282E4
		public virtual string OnDragHandler
		{
			get
			{
				return this.m_strOnDragHandler;
			}
			set
			{
				this.m_strOnDragHandler = value;
			}
		}

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x06000B3A RID: 2874 RVA: 0x000292F0 File Offset: 0x000282F0
		// (set) Token: 0x06000B3B RID: 2875 RVA: 0x00029308 File Offset: 0x00028308
		public virtual string OnDragStartHandler
		{
			get
			{
				return this.m_strOnDragStartHandler;
			}
			set
			{
				this.m_strOnDragStartHandler = value;
			}
		}

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x06000B3C RID: 2876 RVA: 0x00029314 File Offset: 0x00028314
		// (set) Token: 0x06000B3D RID: 2877 RVA: 0x0002932C File Offset: 0x0002832C
		public virtual string OnDragEndHandler
		{
			get
			{
				return this.m_strOnDragEndHandler;
			}
			set
			{
				this.m_strOnDragEndHandler = value;
			}
		}

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x06000B3E RID: 2878 RVA: 0x00029338 File Offset: 0x00028338
		// (set) Token: 0x06000B3F RID: 2879 RVA: 0x00029350 File Offset: 0x00028350
		public virtual string OnDragEnterHandler
		{
			get
			{
				return this.m_strOnDragEnterHandler;
			}
			set
			{
				this.m_strOnDragEnterHandler = value;
			}
		}

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x06000B40 RID: 2880 RVA: 0x0002935C File Offset: 0x0002835C
		// (set) Token: 0x06000B41 RID: 2881 RVA: 0x00029374 File Offset: 0x00028374
		public virtual string OnDragLeaveHandler
		{
			get
			{
				return this.m_strOnDragLeaveHandler;
			}
			set
			{
				this.m_strOnDragLeaveHandler = value;
			}
		}

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x06000B42 RID: 2882 RVA: 0x00029380 File Offset: 0x00028380
		// (set) Token: 0x06000B43 RID: 2883 RVA: 0x00029398 File Offset: 0x00028398
		public virtual string OnDragOverHandler
		{
			get
			{
				return this.m_strOnDragOverHandler;
			}
			set
			{
				this.m_strOnDragOverHandler = value;
			}
		}

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x06000B44 RID: 2884 RVA: 0x000293A4 File Offset: 0x000283A4
		// (set) Token: 0x06000B45 RID: 2885 RVA: 0x000293BC File Offset: 0x000283BC
		public virtual string OnKeyDownHandler
		{
			get
			{
				return this.m_strOnKeyDownHandler;
			}
			set
			{
				this.m_strOnKeyDownHandler = value;
			}
		}

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x06000B46 RID: 2886 RVA: 0x000293C8 File Offset: 0x000283C8
		// (set) Token: 0x06000B47 RID: 2887 RVA: 0x000293E0 File Offset: 0x000283E0
		public virtual string OnKeyUpHandler
		{
			get
			{
				return this.m_strOnKeyUpHandler;
			}
			set
			{
				this.m_strOnKeyUpHandler = value;
			}
		}

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x06000B48 RID: 2888 RVA: 0x000293EC File Offset: 0x000283EC
		// (set) Token: 0x06000B49 RID: 2889 RVA: 0x00029404 File Offset: 0x00028404
		public virtual string OnKeyPressHandler
		{
			get
			{
				return this.m_strOnKeyPressHandler;
			}
			set
			{
				this.m_strOnKeyPressHandler = value;
			}
		}

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x06000B4A RID: 2890 RVA: 0x00029410 File Offset: 0x00028410
		// (set) Token: 0x06000B4B RID: 2891 RVA: 0x00029428 File Offset: 0x00028428
		public virtual string OnDropHandler
		{
			get
			{
				return this.m_strOnDropHandler;
			}
			set
			{
				this.m_strOnDropHandler = value;
			}
		}

		// Token: 0x170002EF RID: 751
		// (get) Token: 0x06000B4C RID: 2892 RVA: 0x00029434 File Offset: 0x00028434
		// (set) Token: 0x06000B4D RID: 2893 RVA: 0x0002944C File Offset: 0x0002844C
		public virtual string OnFocusHandler
		{
			get
			{
				return this.m_strOnFocusHandler;
			}
			set
			{
				this.m_strOnFocusHandler = value;
			}
		}

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x06000B4E RID: 2894 RVA: 0x00029458 File Offset: 0x00028458
		// (set) Token: 0x06000B4F RID: 2895 RVA: 0x00029470 File Offset: 0x00028470
		public virtual string OnFocusInHandler
		{
			get
			{
				return this.m_strOnFocusInHandler;
			}
			set
			{
				this.m_strOnFocusInHandler = value;
			}
		}

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x06000B50 RID: 2896 RVA: 0x0002947C File Offset: 0x0002847C
		// (set) Token: 0x06000B51 RID: 2897 RVA: 0x00029494 File Offset: 0x00028494
		public virtual string OnFocusOutHandler
		{
			get
			{
				return this.m_strOnFocusOutHandler;
			}
			set
			{
				this.m_strOnFocusOutHandler = value;
			}
		}

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x06000B52 RID: 2898 RVA: 0x000294A0 File Offset: 0x000284A0
		// (set) Token: 0x06000B53 RID: 2899 RVA: 0x000294B8 File Offset: 0x000284B8
		public virtual string OnStopHandler
		{
			get
			{
				return this.m_strOnStopHandler;
			}
			set
			{
				this.m_strOnStopHandler = value;
			}
		}

		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x06000B54 RID: 2900 RVA: 0x000294C4 File Offset: 0x000284C4
		// (set) Token: 0x06000B55 RID: 2901 RVA: 0x000294DC File Offset: 0x000284DC
		public virtual string OnBlurHandler
		{
			get
			{
				return this.m_strOnBlurHandler;
			}
			set
			{
				this.m_strOnBlurHandler = value;
			}
		}

		// Token: 0x040011AB RID: 4523
		private object m_oObject;

		// Token: 0x040011AC RID: 4524
		private string m_strAttribute;

		// Token: 0x040011AD RID: 4525
		private string m_strOnClickHandler;

		// Token: 0x040011AE RID: 4526
		private string m_strOnDBClickHandler;

		// Token: 0x040011AF RID: 4527
		private string m_strOnContextMenuHandler;

		// Token: 0x040011B0 RID: 4528
		private string m_strOnMouseDownHandler;

		// Token: 0x040011B1 RID: 4529
		private string m_strOnMouseEnterHandler;

		// Token: 0x040011B2 RID: 4530
		private string m_strOnMouseLeaveHandler;

		// Token: 0x040011B3 RID: 4531
		private string m_strOnMouseMoveHandler;

		// Token: 0x040011B4 RID: 4532
		private string m_strOnMouseOutHandler;

		// Token: 0x040011B5 RID: 4533
		private string m_strOnMouseOverHandler;

		// Token: 0x040011B6 RID: 4534
		private string m_strOnMouseUpHandler;

		// Token: 0x040011B7 RID: 4535
		private string m_strOnSelectHandler;

		// Token: 0x040011B8 RID: 4536
		private string m_strOnSelectionChangeHandler;

		// Token: 0x040011B9 RID: 4537
		private string m_strOnSelectStartHandler;

		// Token: 0x040011BA RID: 4538
		private string m_strOnDragHandler;

		// Token: 0x040011BB RID: 4539
		private string m_strOnDragStartHandler;

		// Token: 0x040011BC RID: 4540
		private string m_strOnDragEndHandler;

		// Token: 0x040011BD RID: 4541
		private string m_strOnDragEnterHandler;

		// Token: 0x040011BE RID: 4542
		private string m_strOnDragLeaveHandler;

		// Token: 0x040011BF RID: 4543
		private string m_strOnDragOverHandler;

		// Token: 0x040011C0 RID: 4544
		private string m_strOnDropHandler;

		// Token: 0x040011C1 RID: 4545
		private string m_strOnFocusHandler;

		// Token: 0x040011C2 RID: 4546
		private string m_strOnFocusInHandler;

		// Token: 0x040011C3 RID: 4547
		private string m_strOnFocusOutHandler;

		// Token: 0x040011C4 RID: 4548
		private string m_strOnKeyDownHandler;

		// Token: 0x040011C5 RID: 4549
		private string m_strOnKeyUpHandler;

		// Token: 0x040011C6 RID: 4550
		private string m_strOnKeyPressHandler;

		// Token: 0x040011C7 RID: 4551
		private string m_strOnStopHandler;

		// Token: 0x040011C8 RID: 4552
		private string m_strOnBlurHandler;
	}
}
