using System;
using NLog.Config;
using NLog.Layouts;

namespace NLog.Targets
{
	/// <summary>
	/// Represents target that supports string formatting using layouts.
	/// </summary>
	// Token: 0x020000FE RID: 254
	public abstract class TargetWithLayoutHeaderAndFooter : TargetWithLayout
	{
		/// <summary>
		/// Gets or sets the text to be rendered.
		/// </summary>
		/// <docgen category="Layout Options" order="1" />
		// Token: 0x1700016C RID: 364
		// (get) Token: 0x060007D0 RID: 2000 RVA: 0x000158D7 File Offset: 0x00013AD7
		// (set) Token: 0x060007D1 RID: 2001 RVA: 0x000158E4 File Offset: 0x00013AE4
		[RequiredParameter]
		public override Layout Layout
		{
			get
			{
				return this.LHF.Layout;
			}
			set
			{
				if (value is LayoutWithHeaderAndFooter)
				{
					base.Layout = value;
					return;
				}
				if (this.LHF == null)
				{
					this.LHF = new LayoutWithHeaderAndFooter
					{
						Layout = value
					};
					return;
				}
				this.LHF.Layout = value;
			}
		}

		/// <summary>
		/// Gets or sets the footer.
		/// </summary>
		/// <docgen category="Layout Options" order="3" />
		// Token: 0x1700016D RID: 365
		// (get) Token: 0x060007D2 RID: 2002 RVA: 0x0001592A File Offset: 0x00013B2A
		// (set) Token: 0x060007D3 RID: 2003 RVA: 0x00015937 File Offset: 0x00013B37
		public Layout Footer
		{
			get
			{
				return this.LHF.Footer;
			}
			set
			{
				this.LHF.Footer = value;
			}
		}

		/// <summary>
		/// Gets or sets the header.
		/// </summary>
		/// <docgen category="Layout Options" order="2" />
		// Token: 0x1700016E RID: 366
		// (get) Token: 0x060007D4 RID: 2004 RVA: 0x00015945 File Offset: 0x00013B45
		// (set) Token: 0x060007D5 RID: 2005 RVA: 0x00015952 File Offset: 0x00013B52
		public Layout Header
		{
			get
			{
				return this.LHF.Header;
			}
			set
			{
				this.LHF.Header = value;
			}
		}

		/// <summary>
		/// Gets or sets the layout with header and footer.
		/// </summary>
		/// <value>The layout with header and footer.</value>
		// Token: 0x1700016F RID: 367
		// (get) Token: 0x060007D6 RID: 2006 RVA: 0x00015960 File Offset: 0x00013B60
		// (set) Token: 0x060007D7 RID: 2007 RVA: 0x0001596D File Offset: 0x00013B6D
		private LayoutWithHeaderAndFooter LHF
		{
			get
			{
				return (LayoutWithHeaderAndFooter)base.Layout;
			}
			set
			{
				base.Layout = value;
			}
		}
	}
}
